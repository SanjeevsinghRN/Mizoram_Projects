using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;

public partial class LabSync_ClaimsValidationRules : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    ClaimsValidationRulesBAL BAL = null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["userid"] == null || Session["AuthToken"] == null || Request.Cookies["AuthToken"] == null)
            {
                Response.Redirect(logoutUrlSession);
            }
            else if (Session["AuthToken"] != null && Request.Cookies["AuthToken"] != null && !Session["AuthToken"].ToString().Equals(Request.Cookies["AuthToken"].Value))
            {
                Response.Redirect(logoutUrlSession);
            }
            else if (!objUserBAL.isPageExits(Session["entitytype"].ToString(), Session["userrole"].ToString(), System.IO.Path.GetFileName(Request.Path)))
            {
                Response.Redirect(logoutUrl);
            }
            else
            {
                Lblmsg.Text = "";
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "ValidationRules";
                GV1.DataSourceID = "ObjectDataSource1";
                if (!IsPostBack)
                {
                    Filltable();
                    string cachkey = "MasterPayerVRules";
                    if (Cache[cachkey] == null)
                    {
                        GetPayerValidationRules();
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception." + ex.ToString();
        }
    }

    protected void DdlexcelColumnNo_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            Fillfieldname();
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "setTimeout('onUpdated()',200);", true);
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception." + ex.ToString();
        }
    }

    protected void BTNUpdate_Click(object sender, EventArgs e)
    {
        if (FinalValidation())
        {
            string rulname = TxtRule.Text.Trim();
            string Description = TxtRuleDesc.Text.Trim();
            string tablename = Ddltabname.SelectedItem.Text.Trim();
            string fieldname = listfield.Text.Trim();
            string ruleID = Convert.ToString(ViewState["RULEID"]);
            string multifld = "";
            string flag = "";
            BAL = new ClaimsValidationRulesBAL();
            try
            {
                foreach (ListItem item in listfield.Items)
                {
                    if (item.Selected == true)
                    {
                        multifld += item.Text + "|";
                    }
                }
                multifld = multifld.TrimEnd('|');
                if (BTNUpdate.Text == "Save")
                {
                    flag = "Save";
                    BAL.UpdateInsertClaimsValidationRules(rulname, Description, tablename, multifld, ruleID, flag);
                    Lblmsg.Text = "Claims Validation Rule "  + rulname + " has been Created.";
                }
                else
                {
                    flag = "Update";
                    BAL.UpdateInsertClaimsValidationRules(rulname, Description, tablename, multifld, ruleID, flag);
                    Lblmsg.Text = "Claims Validation Rule " + rulname + " has been Updated.";
                    BTNUpdate.Text = "Save";
                }
            }
            catch (HttpException ex)
            {
                Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
            }
            catch (Exception ex)
            {
                Lblmsg.Text = "There seems to be an Exception." + ex.ToString();
            }
            TxtRule.Text = "";
            TxtRuleDesc.Text = "";
            Ddltabname.ClearSelection();
            Fillfieldname();
            listfield.Text = "";
            GetPayerValidationRules();
        }
    }

    protected void GV1_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            BTNUpdate.Text = "Update";
            ViewState["RULEID"] = GV1.SelectedDataKey.Value.ToString().Trim();
            string rulname = GV1.SelectedRow.Cells[1].Text;
            TxtRule.Text = rulname;
            string Description = GV1.SelectedRow.Cells[2].Text;
            TxtRuleDesc.Text = Description;
            string tabname = GV1.SelectedRow.Cells[4].Text;
            Ddltabname.ClearSelection();
            if (Ddltabname.Items.FindByText(tabname) != null)
            {
                Ddltabname.Items.FindByText(tabname).Selected = true;
            }
            Fillfieldname();

            string fieldname = GV1.SelectedRow.Cells[5].Text.Trim();
            string[] fieldArr = fieldname.Split(',');
            for (int i = 0; i < listfield.Items.Count; i++)
            {
                for (int j = 0; j < fieldArr.Length; j++)
                {
                    if (listfield.Items[i].Value == fieldArr[j])
                    {
                        listfield.Items[i].Selected = true;
                        break;
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception." + ex.ToString();
        }

    }
    
    protected void GV1_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string cachkey = "MasterPayerVRules";
            if (Cache[cachkey] == null)
            {
                GetPayerValidationRules();
            }
            DataTable dt = null;
            dt = (DataTable)Cache[cachkey];
            GV1.PageIndex = e.NewPageIndex;
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception." + ex.ToString();
        }
    }
    #endregion

    #region PRIVATE METHODS

    private void Filltable()
    {
        Ddltabname.DataSource=new HelperBAL().Filltable();
        Ddltabname.DataBind();
    }

    private void Fillfieldname()
    {
        string entitycode = Convert.ToString(Session["entitycode"]);
        string tablename = Ddltabname.SelectedItem.Text.Trim();
        DataTable dt = null;
        try
        {
            BAL = new ClaimsValidationRulesBAL();
            dt = BAL.Fillfieldname(tablename);
            listfield.DataSource = dt;
            listfield.DataTextField = Convert.ToString(dt.Columns[0]);
            listfield.DataValueField = Convert.ToString(dt.Columns[0]);
            listfield.DataBind();
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    private bool FinalValidation()
    {
        string specialCharError = "";
        HelperBAL objHelperBAL = new HelperBAL();
        specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
        if (TxtRule.Text.Length < 1)
        {
            Lblmsg.Text = "Please Enter Rule Name";
            return false;
        }
        if (TxtRule.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtRule.Text.Trim()))
        {
            Lblmsg.Text = specialCharError + " in Rule Name.";
            return false;
        }
        else if (TxtRuleDesc.Text.Length < 1)
        {
            Lblmsg.Text = "Please Enter Rule Description";
            return false;
        }
        if (TxtRuleDesc.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtRuleDesc.Text.Trim()))
        {
            Lblmsg.Text = specialCharError + " in Rule Description.";
            return false;
        }
        else if (Ddltabname.SelectedIndex < 1)
        {
            Lblmsg.Text = "Please Select a Table Name";
            return false;
        }
        else if (listfield.SelectedIndex < 1)
        {
            Lblmsg.Text = "Please Select a Field Name";
            return false;
        }
        return true;
    }

    private void GetPayerValidationRules()
    {
        BAL = new ClaimsValidationRulesBAL();
        BAL.GetPayerValidationRules();
    }

    #endregion
}
