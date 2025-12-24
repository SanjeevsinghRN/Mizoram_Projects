using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Configuration;

public partial class LabSync_PEDMaster : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    PEDMasterBAL BAL = null;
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
                if (!IsPostBack)
                {
                    FillDdlClaimsFields();
                    FillDdlReImburseFields();
                    FillDdlMembershipFields();
                    FillPED();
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

    protected void BtnSave_Click(object sender, EventArgs e)
    {
        if (FinalValidation())
        {
            string Claimsddlvalue = "";
            string ReImburseddlvalue = "";
            string Memberddlvalue = "";
            string pedfield = "";
            string msg = "";
            string Flag = "";
            string PEDID=Convert.ToString(ViewState["pedid"]);
            try
            {
                BAL = new PEDMasterBAL();
                pedfield = TxtPED.Text.Trim().ToUpper();
                if (DdlClaimsField.SelectedIndex > 0)
                {
                    Claimsddlvalue = DdlClaimsField.SelectedItem.Text.Trim();
                }
                if (DdlReImburseField.SelectedIndex > 0)
                {
                    ReImburseddlvalue = DdlReImburseField.SelectedItem.Text.Trim();
                }
                if (DdlMemberField.SelectedIndex > 0)
                {
                    Memberddlvalue = DdlMemberField.SelectedItem.Text.Trim();
                }
                if (BtnSave.Text == "Update")
                {
                    Flag = "Update";
                    BAL.UpdateInsertTaxServiceTDS_Insurance(Claimsddlvalue, ReImburseddlvalue, Memberddlvalue, pedfield, PEDID, Flag);
                    msg = " PED : " + pedfield + " has been Updated.";
                    BtnSave.Text = "Save";
                }
                else
                {
                    Flag = "Save";
                    BAL.UpdateInsertTaxServiceTDS_Insurance(Claimsddlvalue, ReImburseddlvalue, Memberddlvalue, pedfield, PEDID, Flag);
                    msg = " New PED : " + pedfield + " has been Created.";
                }
                string cachkey = "PEDMASTER_" + Session.SessionID;
                Cache.Remove(cachkey);
                FillPED();
                Lblmsg.Text = msg;
                BAL.GetPEDMASTER();
            }
            catch (Exception ex)
            {
                Lblmsg.Text = "There seems to be an exception. " + ex.ToString();
            }
           
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "ClearTxtFields();", true);
        }
    }

    protected void GVPEDMaster_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            BtnSave.Text = "Update";
            ViewState["pedid"] = GVPEDMaster.SelectedDataKey.Values[0];
            TxtPED.Text = GVPEDMaster.SelectedRow.Cells[0].Text.Replace("&gt;", ">").Replace("&amp;", "&");
            if (DdlClaimsField.Items.FindByText(GVPEDMaster.SelectedRow.Cells[1].Text) != null)
            {
                DdlClaimsField.ClearSelection();
                DdlClaimsField.Items.FindByText(GVPEDMaster.SelectedRow.Cells[1].Text).Selected = true;
            }
            if (DdlReImburseField.Items.FindByText(GVPEDMaster.SelectedRow.Cells[2].Text) != null)
            {
                DdlReImburseField.ClearSelection();
                DdlReImburseField.Items.FindByText(GVPEDMaster.SelectedRow.Cells[2].Text).Selected = true;
            }
            if (DdlMemberField.Items.FindByText(GVPEDMaster.SelectedRow.Cells[3].Text) != null)
            {
                DdlMemberField.ClearSelection();
                DdlMemberField.Items.FindByText(GVPEDMaster.SelectedRow.Cells[3].Text).Selected = true;
            }
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an exception. " + ex.ToString();
        }
    }
    
    #endregion

    #region PRIVATE METHODS

    private void FillDdlClaimsFields()
    {
        DataTable dt = null;

        try
        {
            dt = new DataTable();
            string tablename = "PATIENTMEDIDETAIL";
            dt = new ClaimsValidationRulesBAL().Fillfieldname(tablename);
            DdlClaimsField.DataSource = dt;
            DdlClaimsField.DataTextField = Convert.ToString(dt.Columns[0]);
            DdlClaimsField.DataValueField = Convert.ToString(dt.Columns[0]);
            DdlClaimsField.DataBind();
            DdlClaimsField.Items.Insert(0, "Select Mapping Field");
            DdlClaimsField.Items[0].Value = "0";
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    private void FillDdlReImburseFields()
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            string tablename = "CLAIM_REIMBURSE";
            dt = new ClaimsValidationRulesBAL().Fillfieldname(tablename);
            DdlReImburseField.DataSource = dt;
            DdlReImburseField.DataTextField = Convert.ToString(dt.Columns[0]);
            DdlReImburseField.DataValueField = Convert.ToString(dt.Columns[0]);
            DdlReImburseField.DataBind();
            DdlReImburseField.Items.Insert(0, "Select Mapping Field");
            DdlReImburseField.Items[0].Value = "0";
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    private void FillDdlMembershipFields()
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            string tablename = "PAYER_MEMBMEDICAL";
            dt = new ClaimsValidationRulesBAL().Fillfieldname(tablename);
            DdlMemberField.DataSource = dt;
            DdlMemberField.DataTextField = Convert.ToString(dt.Columns[0]);
            DdlMemberField.DataValueField = Convert.ToString(dt.Columns[0]);
            DdlMemberField.DataBind();
            DdlMemberField.Items.Insert(0, "Select Mapping Field");
            DdlMemberField.Items[0].Value = "0";
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    private void FillPED()
    {
        DataTable dt = null;

        try
        {
            dt = new DataTable();
            BAL = new PEDMasterBAL();
            string cachkey = "PEDMASTER_" + Session.SessionID;
            BAL.FillPED();
            dt = (DataTable)Cache[cachkey];
            GVPEDMaster.DataSource = dt;
            GVPEDMaster.DataBind();
            if (dt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no Data to Show.";
            }
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    private bool FinalValidation()
    {
        DataTable dt = null;

        try
        {
            dt = new DataTable();
            string pedfield = TxtPED.Text.Trim().ToUpper();
            string cachkey = "PEDMASTER_" + Session.SessionID;
            if (Cache[cachkey] == null)
            {
                FillPED();
            }
            string specialCharError = "";
            HelperBAL objHelperBAL = new HelperBAL();
            specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
            dt = (DataTable)Cache[cachkey];
            bool flag = true;
            if (TxtPED.Text.Trim().Length < 1)
            {
                Lblmsg.Text = "Please Enter PED.";
                return false;
            }
            if (TxtPED.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtPED.Text.Trim()))
            {
                Lblmsg.Text = specialCharError + " in PED.";
                return false;
            }
            if ((DdlClaimsField.SelectedIndex < 1) && (DdlReImburseField.SelectedIndex < 1) && (DdlMemberField.SelectedIndex < 1))
            {
                Lblmsg.Text = "Please Select Atleast one Mapping Field.";
                return false;
            }
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    if (BtnSave.Text == "Save")
                    {
                        if (Convert.ToString(dr["PED"]) == pedfield)
                        {
                            Lblmsg.Text = "PED:" + pedfield + " already Added please update information.";
                            return false;
                        }
                    }
                }
            }
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
        return true;
    }
    #endregion
}
