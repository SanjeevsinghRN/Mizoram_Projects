using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.OleDb;

public partial class LabSync_LabelTextMaster : System.Web.UI.Page
{
    #region Event Field
    LabelTextMasterBAL objLabelTextMasterBAL = null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region Event Methods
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
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "LabelMaster";
                GVControl.DataSourceID = "ObjectDataSource1";

                if (!IsPostBack)
                {
                    string userRole = Session["userrole"].ToString().Trim();
                    if (userRole.Contains("Power User") || userRole.Contains("Super") || userRole.Contains("Payer"))
                    {
                        FillGrid();
                        FillWebForm();
                        DdlLabelControl.Items.Insert(0, "Select Label ID");
                        DdlLabelControl.Items[0].Value = "0";
                    }
                    else
                    {
                        Response.Redirect(logoutUrl);
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be network problem.";
        }
        catch (Exception ex)
        {
            LblMsg.Text = "There seems to be an exception." + ex.ToString();
        }
    }

    protected void BtnUpdate_OnClick(object sender, EventArgs e)
    {
        string sql = "";
        string entitycode = Convert.ToString(Session["entitycode"]);
        string formid = "";
        string controlid = "";
        if (BtnUpdate.Text == "Save")
        {
            formid = DdlWebform.SelectedValue.ToString();
            controlid = DdlLabelControl.SelectedValue.ToString();
        }
        else
        {
            formid = Convert.ToString(ViewState["FORMID"]);
            controlid = Convert.ToString(ViewState["CONTROLID"]);
        }
        string labeltext = TxtControlID.Text.Trim();
        string userid = Convert.ToString(Session["userid"]);
        bool emailsend = false;

        MASTER_LABELTEXT label = new MASTER_LABELTEXT();
        label.CONTROLID = controlid;
        label.CONTROLIDTEXT = labeltext;
        label.ENTITYCODE = entitycode;
        label.ENTRYBY = userid;
        label.BtnType = BtnUpdate.Text;
        label.FORMID = formid;
        try
        {
            if (FinalValidate())
            {
                objLabelTextMasterBAL = new LabelTextMasterBAL();
                objLabelTextMasterBAL.SaveUpdate(label);
                emailsend = true;
                if (BtnUpdate.Text == "Save")
                {
                    LblMsg.Text = "Label Text Data: " + labeltext + " Has Been Saved.";
                }
                else
                {
                    LblMsg.Text = "Label Text Data: " + labeltext + " Has Been Updated.";
                }
                FillGrid();
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "ClearValues();", true);
                DdlLabelControl.Items.Clear();
                DdlLabelControl.Items.Insert(0, "Select Label ID");
                DdlWebform.Enabled = true;
                DdlLabelControl.Enabled = true;
                BtnUpdate.Text = "Save";
            }
        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be network problem." + ex.ToString();
        }
        catch (Exception ex)
        {
            LblMsg.Text = "There seems to be an exception." + ex.ToString();
        }
        finally
        {
            label = null;
            if (emailsend == true)
            {
                //PayerAgent.GetLabelTextCache(formid,entitycode);
                objLabelTextMasterBAL.GetLabelTextCache(formid, entitycode);
                if (objLabelTextMasterBAL != null) { objLabelTextMasterBAL = null; }
            }
        }
    }

    protected void DdlWebform_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (DdlWebform.SelectedIndex > 0)
            {
                string formid = DdlWebform.SelectedItem.Value;
                FillLabelID(formid);
                DdlWebform.Enabled = true;
                DdlLabelControl.Enabled = true;
                LblMsg.Text = "";
                BtnUpdate.Text = "Save";
            }
            else
            {
                DdlLabelControl.Items.Clear();
                DdlLabelControl.Items.Insert(0, "Select Label ID");
                DdlLabelControl.Items[0].Value = "0";
            }
        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be network problem.";
        }
        catch (Exception ex)
        {
            LblMsg.Text = "There seems to be an exception." + ex.ToString();
        }
    }

    protected void GVControl_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            BtnUpdate.Text = "Update";
            DdlLabelControl.Enabled = false;
            DdlWebform.Enabled = false;
            DdlWebform.Items.Clear();
            FillWebForm();
            DdlWebform.SelectedValue = Convert.ToString(GVControl.SelectedDataKey["FORMID"]);
            ViewState["FORMID"] = Convert.ToString(GVControl.SelectedDataKey["FORMID"]);
            ViewState["CONTROLID"] = Convert.ToString(GVControl.SelectedDataKey["CONTROLID"]);
            FillLabelID(ViewState["FORMID"].ToString());
            DdlLabelControl.SelectedValue = Convert.ToString(GVControl.SelectedDataKey["CONTROLID"]);
            TxtControlID.Text = GVControl.SelectedRow.Cells[2].Text.Trim();
        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be network problem.";
        }
        catch (Exception ex)
        {
            LblMsg.Text = "There seems to be an exception." + ex.ToString();
        }
    }
    #endregion

    #region Private Methods
    private bool FinalValidate()
    {
        string labeltext = TxtControlID.Text.Trim();
        string webform = DdlWebform.SelectedItem.Text;
        string cntrlid = DdlLabelControl.SelectedItem.Text;
        HelperBAL objHelperBAL = new HelperBAL();
        string specialCharError = "";
        specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
        if (webform == "Select WebForm")
        {
            LblMsg.Text = "Please Select Web Form.";
            return false;
        }
        else if (cntrlid == "Select Label ID")
        {
            LblMsg.Text = "Please Select Label ID.";
            return false;
        }
        else if (labeltext.Length < 3)
        {
            LblMsg.Text = "Please Enter Label Text.";
            return false;
        }
        else if (TxtControlID.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtControlID.Text.Trim()))
        {
            LblMsg.Text = specialCharError + " in Label Text.";
            return false;
        }
        else if (DdlWebform.SelectedIndex > 0 && DdlLabelControl.SelectedIndex > 0)
        {
            if (BtnUpdate.Text == "Save")
            {
                for (int i = 0; i < GVControl.Rows.Count; i++)
                {
                    if ((webform == GVControl.Rows[i].Cells[0].Text) && (cntrlid == GVControl.Rows[i].Cells[1].Text))
                    {
                        LblMsg.Text = "The " + webform + " and " + cntrlid + " already Exists.";
                        return false;
                        break;
                    }
                }
            }
            return true;
        }
        else
        {
            return true;
        }
    }

    private void FillGrid()
    {
        string entitycode = Convert.ToString(Session["entitycode"]);
        try
        {
            objLabelTextMasterBAL = new LabelTextMasterBAL();
            objLabelTextMasterBAL.FillGrid(entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }        
    }

    private void FillWebForm()
    {
        DataTable dt = null;
        try
        {
            string CacheKey = "HSPPN_WebForms";
            if (Cache[CacheKey] == null)
            {
                //Pharmacy.CreateWebFormsCache();
                objLabelTextMasterBAL = new LabelTextMasterBAL();
                objLabelTextMasterBAL.CreateWebFormsCache();
            }
            dt = (DataTable)Cache[CacheKey];

            if (dt.Rows.Count > 0)
            {
                DdlWebform.DataSource = dt;
                DdlWebform.DataValueField = Convert.ToString(dt.Columns["FORMID"]);
                DdlWebform.DataTextField = Convert.ToString(dt.Columns["FORMNAME"]);
                DdlWebform.DataBind();
            }
            DdlWebform.Items.Insert(0, "Select WebForm");
        }
        finally
        {
            if (dt != null) { dt.Dispose(); }
            if (objLabelTextMasterBAL != null) { objLabelTextMasterBAL = null; }
        }
    }

    private void FillLabelID(string formid)
    {
        DataTable dt = new DataTable();

        try
        {
            objLabelTextMasterBAL = new LabelTextMasterBAL();
            dt = objLabelTextMasterBAL.FillLabelID(formid);
            if (dt.Rows.Count > 0)
            {
                DdlLabelControl.DataSource = dt;
                DdlLabelControl.DataValueField = Convert.ToString(dt.Columns["CONTROLID"]);
                DdlLabelControl.DataTextField = Convert.ToString(dt.Columns["WEBCONTROLID"]);
                DdlLabelControl.DataBind();
            }
            else
            {
                DdlLabelControl.Items.Clear();
            }
            DdlLabelControl.Items.Insert(0, "Select Label ID");
        }
        finally
        {
           if (dt != null) { dt.Dispose(); }
           if (objLabelTextMasterBAL != null) { objLabelTextMasterBAL = null; }
        }
    }
    #endregion
}
