using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

public partial class LabSync_HospitalEmpanelmentHistory : System.Web.UI.Page
{
    #region PRIVATE Data
    HospitalEmpanelmentBAL objHospitalEmpanelmentBAL = null;
    HelperBAL objHelperBAL = null;
    PreauthClaimsBAL objPreAuthClaims = new PreauthClaimsBAL();
    NewEntityBAL objNewEntityBAL = null;
    PowerEntityViewBO objPowerEntityViewBO = null;
    ManageAffBAL objManageAffBAL = null;
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        string refno = "";
        string Hid = "";
        objHelperBAL = new HelperBAL();
        objHospitalEmpanelmentBAL = new HospitalEmpanelmentBAL();
        DataTable gdt = null;
        DataTable dtProvideType = null;
        string entitytype = string.Empty;
        try
        {
            gdt = new DataTable();
            if (Request.QueryString["Userid"] != null)
            {
                Session["userid"] = "Hospital";
            }
            gdt = new DataTable();

            if (Session["userid"] == null)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('LoginSync.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
            }

            else
            {


                string userrole = Convert.ToString(Session["userRole"]);
                string userid = Convert.ToString(Session["userid"]);
                string entitycode = Convert.ToString(Session["entitycode"]);

                dtProvideType = new DataTable();

                if (!IsPostBack)
                {
                    string redirectURL = "~/LabSync/HospitalEmpanelmentInbox.aspx";
                    if (Request.UrlReferrer != null)
                    {
                        redirectURL = Request.UrlReferrer.AbsoluteUri;
                        a_ppnhome.HRef = redirectURL;
                    }
                    else
                    {
                        a_ppnhome.Visible = false;
                    }
                    if (Request.QueryString["refno"] != null)
                    {
                        refno = Convert.ToString(Request.QueryString["refno"]);

                        if (refno.Length > 3 && refno.Length < 31)
                        {
                            if (objHelperBAL.CheckBlackList(refno))
                            {
                                Session["msg"] = "Invalid Ref No.";
                                Server.Transfer("HospitalEmpanelmentInbox.aspx", false);
                            }
                            else
                            {
                                if (Convert.ToString(Request.QueryString["HID"]) != null)
                                {
                                    Hid = Convert.ToString(Request.QueryString["HID"]);
                                    if (objHelperBAL.CheckBlackList(Hid) || (Hid.Length < 0 && Hid.Length > 3))
                                    {
                                        Session["msg"] = "Invalid Hid No.";
                                        Server.Transfer("HospitalEmpanelmentInbox.aspx", false);
                                    }
                                }
                                else
                                {
                                    Hid = objHospitalEmpanelmentBAL.GetMaxHid(refno);
                                }
                                if (userrole.Contains("Empanel-Validator"))
                                {
                                    BtnHospSpecialityV.Visible = true;
                                    BtnCategoryV.Visible = true;
                                    GV_ValidationRemarks.Columns[3].Visible = true;
                                    GridView1.Columns[3].Visible = true;
                                    TxtValidationRemarks.Visible = true;
                                    DdlValidationStatus.Visible = true;

                                    BtnValidate.Visible = true;
                                }
                                else if (userrole.Contains("Power User") || userrole.Contains("Super") || userrole.Contains("Admin") || userrole.Equals("Empanel-Approver"))
                                {
                                    BtnHospSpecialityP.Visible = true;
                                    BtnCategoryP.Visible = true;
                                    GridView1.Columns[3].Visible = true;
                                    GV_ValidationRemarks.Columns[3].Visible = true;
                                    DdlStatusPayer.Visible = true;
                                    TxtpayerRemark.Visible = true;
                                    BtnPayerSubmit.Visible = true;
                                }

                                HyperLinkRefNo.Text = refno.ToString();
                                LBLHistoryId.Text = Hid.ToString();
                                displayhistoryGV(refno);
                                DisplayRequestTextFields(refno, Hid);
                                string cachkey1 = "EmpanelmentProviders";
                                if (Cache[cachkey1] == null)
                                {
                                    objHelperBAL = new HelperBAL();
                                    objHelperBAL.EmpanelmentProviders();
                                }
                                dtProvideType = (DataTable)Cache[cachkey1];
                                DataRow[] drProvideType = dtProvideType.Select("ENTITYTYPE_DISPLAY='" + LblProviderType.Text + "'");
                                if (drProvideType.Length >= 1)
                                {
                                    entitytype = Convert.ToString(drProvideType[0]["ENTITYTYPE"]);
                                }

                                displayAccreditationhistoryGV(refno, Hid, entitytype, entitycode);
                                DisplayFunctionaryGV(refno, Hid, entitytype, entitycode);
                                DisplaySpecialityInfraDetailsGV(refno, Hid);
                                DisplaycategoryBedInfraDetailsGV(refno, Hid, entitytype, entitycode);
                                DisplayCriticalFacilitiesDetailsGV(refno, Hid, entitytype, entitycode);
                                DisplayEquipmentDetailsGV(refno, Hid, entitytype, entitycode);
                                DisplayOtherStaffDetailsGV(refno, Hid);
                                DisplaySpecialistsDetailsGV(refno, Hid);
                                GetValidationType(refno, Hid, entitytype,entitycode);
                                GetAuthorizationType(refno, Hid, entitytype,entitycode);
                                //LOCK-UNLOCK
                                if (!userid.Contains("Hospital"))
                                {
                                    double lockval = 15;

                                    string cachkey = "HospEMPANEL_" + refno + userrole;

                                    userid = Convert.ToString(Session["userid"]);
                                    if (Cache[cachkey] == null)
                                    {
                                        Cache.Insert(cachkey, userid, null, DateTime.Now.AddMinutes(lockval), TimeSpan.Zero);
                                        BtnUnlock.Visible = true;
                                    }
                                    else
                                    {
                                        string lockedby = Convert.ToString(Cache[cachkey]);
                                        if (lockedby != userid)
                                        {

                                            BtnUnlock.Visible = false;
                                            BtnValidate.Visible = false;
                                            LblLockedBy.Text = "Locked By: " + lockedby;
                                        }
                                        else
                                        {
                                            BtnUnlock.Visible = true;
                                        }

                                        lockedby = null;
                                    }
                                    userid = null;
                                    cachkey = null;
                                }
                            }
                        }
                        else
                        {
                            Session["msg"] = "Invalid Ref No.";
                            Server.Transfer("HospitalEmpanelmentInbox.aspx", false);
                        }
                    }
                    else
                    {
                        Session["msg"] = "Invalid Ref No.";
                        Server.Transfer("HospitalEmpanelmentInbox.aspx", false);
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            LblMsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
        finally
        {
            if (gdt != null)
            {
                gdt.Dispose();
            }
        }
    }

    protected void BtnUnlock_Click(object sender, EventArgs e)
    {
        try
        {
            string userrole = Convert.ToString(Session["userRole"]);
            string refno = Convert.ToString(Request.QueryString["refno"]);
            string cachkey = "HospEMPANEL_" + refno + userrole;
            Cache.Remove(cachkey);
            Session["msg"] = "Empanelment for Ref No: " + refno + " has been Unlocked !! ";
            Response.Redirect("~/LabSync/HospitalEmpanelmentInbox.aspx");
        }
        catch (HttpException ex)
        {
            LblMsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LblMsg.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team !!";
        }
    }

    protected void LBDownloadRegDoc_Click(object sender, EventArgs e)
    {
        try
        {
            string filename = LBDownloadRegDoc.Text.ToString();
            LinkDownload_Click(filename);
            //LBDownloadRegDoc.Focus();
        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            LblMsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
    }

    protected void LBDeclarationDoc_Click(object sender, EventArgs e)
    {
        try
        {
            string filename = LBDeclarationDoc.Text.ToString();
            LinkDownload_Click(filename);
        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            LblMsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
    }

    protected void LBHospitalPhoto_Click(object sender, EventArgs e)
    {
        try
        {
            string filename = LBHospitalPhoto.Text.ToString();
            LinkDownload_Click(filename);
        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            LblMsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
    }

    protected void LBPANDoc_Click(object sender, EventArgs e)
    {
        try
        {
            string filename = LBPANDoc.Text.ToString();
            LinkDownload_Click(filename);
        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            LblMsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
    }

    protected void LbTaxExempt_Click(object sender, EventArgs e)
    {
        try
        {
            string filename = LbTaxExempt.Text.ToString();
            LinkDownload_Click(filename);
        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            LblMsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
    }

    protected void LbTANDoc_Click(object sender, EventArgs e)
    {
        try
        {
            string filename = LbTANDoc.Text.ToString();
            LinkDownload_Click(filename);
        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            LblMsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
    }

    protected void LbServiceTaxDoc_Click(object sender, EventArgs e)
    {
        try
        {
            string filename = LbServiceTaxDoc.Text.ToString();
            LinkDownload_Click(filename);
        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            LblMsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
    }

    protected void LbPathologyDoc_Click(object sender, EventArgs e)
    {
        try
        {
            string filename = LbPathologyDoc.Text.ToString();
            LinkDownload_Click(filename);
        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            LblMsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
    }

    protected void LbECGDoc_Click(object sender, EventArgs e)
    {
        try
        {
            string filename = LbECGDoc.Text.ToString();
            LinkDownload_Click(filename);
        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            LblMsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
    }

    protected void LbXRayDoc_Click(object sender, EventArgs e)
    {
        try
        {
            string filename = LbXRayDoc.Text.ToString();
            LinkDownload_Click(filename);
        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            LblMsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
    }

    protected void LbAdvanceDiagnosticDoc_Click(object sender, EventArgs e)
    {
        try
        {
            string filename = LbAdvanceDiagnosticDoc.Text.ToString();
            LinkDownload_Click(filename);
        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            LblMsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
    }

    protected void LbTieUpMoU_Click(object sender, EventArgs e)
    {
        try
        {
            string filename = LbTieUpMoU.Text.ToString();
            LinkDownload_Click(filename);
        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            LblMsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
    }

    protected void LbSignedPackageRate_Click(object sender, EventArgs e)
    {
        try
        {
            string filename = LbSignedPackageRate.Text.ToString();
            LinkDownload_Click(filename);
        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            LblMsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }

    }

    protected void LbPayerUploadedLetter_Click(object sender, EventArgs e)
    {
        try
        {
            string filename = LbPayerUploadedLetter.Text.ToString();
            LinkDownload_Click(filename);
        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            LblMsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
    }

    protected void LbDoc_StaffDoc_Click(object sender, EventArgs e)
    {
        try
        {
            string filename = LbDoc_StaffDoc.Text.ToString();
            LinkDownload_Click(filename);
        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            LblMsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }

    }

    protected void LbSignedAppForm_Click(object sender, EventArgs e)
    {
        try
        {
            string filename = LbSignedAppForm.Text.ToString();
            LinkDownload_Click(filename);
        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            LblMsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }

    }

    #region ACCREDITATIONS AND CERTIFICATIONS
    protected void GV_Accreditation_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            string command = e.CommandName.ToString();
            if (command.Equals("Download"))
            {
                string Filename = e.CommandArgument.ToString();
                LinkDownload_Click(Filename);
            }
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('There Seems to be an Network Exception');", true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('There Seems to be an Exception');", true);
        }
    }

    #endregion

    #region Categories wise Bed Infrastructure
    protected void GVcategoryDetails_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            string command = e.CommandName.ToString();
            if (command.Equals("Download"))
            {
                string Filename = e.CommandArgument.ToString();
                LinkDownload_Click(Filename);
            }
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('There Seems to be an Network Exception');", true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('There Seems to be an Exception');", true);
        }
    }

    protected void GVcategoryDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        string userrole = Convert.ToString(Session["userRole"]);
        try
        {
            CheckBox ckbx = e.Row.FindControl("chkApprover") as CheckBox;
            CheckBox ckbx1 = e.Row.FindControl("chkValidator") as CheckBox;
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if (userrole.Contains("Power User") || userrole.Contains("Super") || userrole.Contains("Admin") || userrole.Equals("Empanel-Approver"))
                {
                    ckbx.Enabled = true;
                }
                else if (userrole.Contains("Empanel-Validator"))
                {
                    ckbx1.Enabled = true;
                }
                if (ckbx.ToolTip.Equals("True"))
                {
                    ckbx.Checked = true;
                }
                if (ckbx1.ToolTip.Equals("True"))
                {
                    ckbx1.Checked = true;
                }
            }
        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            LblMsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
    }

    protected void BtnCategoryP_click(object sender, EventArgs e)
    {
        string Splcodechk = "";
        Boolean boolcheck = false;
        //string SplCodeUnChk = "";
        objHospitalEmpanelmentBAL = new HospitalEmpanelmentBAL();
        string refno = Convert.ToString(Request.QueryString["refno"]);
        string Hid = "";
        if (Convert.ToString(Request.QueryString["HID"]) != null)
        {
            Hid = Convert.ToString(Request.QueryString["HID"]);
        }
        else
        {
            Hid = objHospitalEmpanelmentBAL.GetMaxHid(refno);
        }
        try
        {
            for (int i = 0; i < GVcategoryDetails.Rows.Count; i++)
            {
                if (((CheckBox)GVcategoryDetails.Rows[i].FindControl("chkApprover")).Checked)
                {
                    string Gvsplcode = Convert.ToString(GVcategoryDetails.DataKeys[i].Value);
                    Splcodechk += Gvsplcode + ",";
                    boolcheck = true;
                }
            }
            if (boolcheck)
            {
                objHospitalEmpanelmentBAL.UpdateCatagVBedDetailsPayerApprove(Splcodechk.Trim(','), refno, Hid);
                LblCategoryInfo.Text = "Provider Categories wise Bed Infrastructure Details Are Approved !!";
            }
            else
            {
                LblCategoryInfo.Text = "Select Atleast One Category For Approvel !!";
            }
            string cachekey = "EmpanelcategoryBedInfraDetails_" + refno + "_" + Hid;
            if (Cache[cachekey] != null)
            {
                Cache.Remove(cachekey);
            }
        }
        catch (HttpException ex)
        {
            LblCategoryInfo.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            LblCategoryInfo.Text = "There seems to be an Exception.!!" + ex.ToString();
        }
    }

    protected void BtnCategoryV_click(object sender, EventArgs e)
    {
        string Splcodechk = "";
        Boolean boolcheck = false;
        //string SplCodeUnChk = "";
        objHospitalEmpanelmentBAL = new HospitalEmpanelmentBAL();
        string refno = Convert.ToString(Request.QueryString["refno"]);
        string Hid = "";
        if (Convert.ToString(Request.QueryString["HID"]) != null)
        {
            Hid = Convert.ToString(Request.QueryString["HID"]);
        }
        else
        {
            Hid = objHospitalEmpanelmentBAL.GetMaxHid(refno);
        }
        try
        {
            for (int i = 0; i < GVcategoryDetails.Rows.Count; i++)
            {
                if (((CheckBox)GVcategoryDetails.Rows[i].FindControl("chkValidator")).Checked)
                {
                    string Gvsplcode = Convert.ToString(GVcategoryDetails.DataKeys[i].Values[0]);
                    Splcodechk += Gvsplcode + ",";
                    boolcheck = true;
                }
            }
            if (boolcheck)
            {
                objHospitalEmpanelmentBAL.UpdateCatagVBedDetailsValidatorValidated(Splcodechk.Trim(','), refno, Hid);
                LblCategoryInfo.Text = "Provider Categories wise Bed Infrastructure Details Are Validated !!";
            }
            else
            {
                LblCategoryInfo.Text = "Select Atleast One Category For Validate !!";
            }
            string cachekey = "EmpanelcategoryBedInfraDetails_" + refno + "_" + Hid;
            if (Cache[cachekey] != null)
            {
                Cache.Remove(cachekey);
            }
        }
        catch (HttpException ex)
        {
            LblCategoryInfo.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            LblCategoryInfo.Text = "There seems to be an Exception.!!" + ex.ToString();
        }
    }
    #endregion

    #region  Critical Facilities Details
    protected void GridView2_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            string command = e.CommandName.ToString();
            if (command.Equals("Download"))
            {
                string Filename = e.CommandArgument.ToString();
                LinkDownload_Click(Filename);
            }
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('There Seems to be an Network Exception');", true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('There Seems to be an Exception');", true);
        }
    }
    #endregion

    #region Equipment Details
    protected void GVEquipment_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            string command = e.CommandName.ToString();
            if (command.Equals("Download"))
            {
                string Filename = e.CommandArgument.ToString();
                LinkDownload_Click(Filename);
            }
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('There Seems to be an Network Exception');", true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('There Seems to be an Exception');", true);
        }
    }
    #endregion

    #region Provider Speciality wise Infrastructure Details
    protected void GridAff_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        //e.Row.RowType=""
        //CheckBox ckbxfsf = e.Row.FindControl("chkSelect") as CheckBox;
        string userrole = Convert.ToString(Session["userRole"]);
        try
        {

            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                CheckBox ckbx = e.Row.FindControl("chkSelect") as CheckBox;
                CheckBox ckbx1 = e.Row.FindControl("chkSelect1") as CheckBox;
                if (userrole.Contains("Power User") || userrole.Contains("Super") || userrole.Contains("Admin") || userrole.Equals("Empanel-Approver"))
                {

                    ckbx.Enabled = true;
                }
                else if (userrole.Contains("Empanel-Validator"))
                {
                    ckbx1.Enabled = true;
                }

                if (ckbx.ToolTip.Equals("True"))
                {
                    ckbx.Checked = true;
                }
                if (ckbx1.ToolTip.Equals("True"))
                {
                    ckbx1.Checked = true;
                }
            }

        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            LblMsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
    }

    protected void BtnHospSpecialityP_click(object sender, EventArgs e)
    {
        string Splcodechk = "";
        Boolean boolcheck = false;
        //string SplCodeUnChk = "";
        objHospitalEmpanelmentBAL = new HospitalEmpanelmentBAL();
        string refno = Convert.ToString(Request.QueryString["refno"]);
        string Hid = "";
        if (Convert.ToString(Request.QueryString["HID"]) != null)
        {
            Hid = Convert.ToString(Request.QueryString["HID"]);
        }
        else
        {
            Hid = objHospitalEmpanelmentBAL.GetMaxHid(refno);
        }
        try
        {
            for (int i = 0; i < GridAff.Rows.Count; i++)
            {
                if (((CheckBox)GridAff.Rows[i].FindControl("chkSelect")).Checked)
                {
                    string Gvsplcode = Convert.ToString(GridAff.DataKeys[i].Values["SPECIALITYID"].ToString());
                    Splcodechk += "'" + Gvsplcode + "' ,";
                    boolcheck = true;
                }
            }
            if (boolcheck)
            {
                objHospitalEmpanelmentBAL.UpdateSplInfDetailsPayerApprove(Splcodechk.Trim(','), refno, Hid);
                lblspecialityinfo.Text = "Provider Speciality wise Infrastructure Details Are Approved !!";
            }
            else
            {
                lblspecialityinfo.Text = "Select Atleast One Speciality For Approval !!";
            }
            string cachekey = "EmpanelSpecialityInfraDetails_" + refno + "_" + Hid;
            if (Cache[cachekey] != null)
            {
                Cache.Remove(cachekey);
            }
        }
        catch (HttpException ex)
        {
            lblspecialityinfo.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            lblspecialityinfo.Text = "There seems to be an Exception.!!" + ex.ToString();
        }
    }

    protected void BtnHospSpecialityV_click(object sender, EventArgs e)
    {
        string Splcodechk = "";
        Boolean boolcheck = false;
        objHospitalEmpanelmentBAL = new HospitalEmpanelmentBAL();
        string refno = Convert.ToString(Request.QueryString["refno"]);
        string Hid = "";
        if (Convert.ToString(Request.QueryString["HID"]) != null)
        {
            Hid = Convert.ToString(Request.QueryString["HID"]);
        }
        else
        {
            Hid = objHospitalEmpanelmentBAL.GetMaxHid(refno);
        }
        try
        {

            for (int i = 0; i < GridAff.Rows.Count; i++)
            {
                if (((CheckBox)GridAff.Rows[i].FindControl("chkSelect1")).Checked)
                {
                    string Gvsplcode = Convert.ToString(GridAff.DataKeys[i].Values["SPECIALITYID"].ToString());
                    Splcodechk += "'" + Gvsplcode + "' ,";
                    boolcheck = true;
                }
            }
            if (boolcheck)
            {
                objHospitalEmpanelmentBAL.UpdateSplInfDetailsValidatorValidated(Splcodechk.Trim(','), refno, Hid);
                lblspecialityinfo.Text = "Provider Speciality wise Infrastructure Details Are Validated !!";
            }
            else
            {
                lblspecialityinfo.Text = "Select Atleast One Speciality For Validate !!";
            }
            string cachekey = "EmpanelSpecialityInfraDetails_" + refno + "_" + Hid;
            if (Cache[cachekey] != null)
            {
                Cache.Remove(cachekey);
            }
        }
        catch (HttpException ex)
        {
            lblspecialityinfo.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            lblspecialityinfo.Text = "There seems to be an Exception.!!" + ex.ToString();
        }
    }
    #endregion

    #region Empanelment Request Validation and Verification
    protected void GV_ValidationRemarks_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        string userrole = Convert.ToString(Session["userRole"]);
        try
        {
            if (userrole.Contains("Empanel-Validator"))
            {
                foreach (GridViewRow gvr in GV_ValidationRemarks.Rows)
                {
                    ((TextBox)gvr.FindControl("TxtVRemarksPayer")).Enabled = true;
                    ((TextBox)gvr.FindControl("TxtVRemarksHosp")).Enabled = true;
                }
            }
        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            LblMsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
    }

    protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        string userrole = Convert.ToString(Session["userRole"]);
        try
        {
            if (userrole.Contains("Power User") || userrole.Contains("Super") || userrole.Contains("Admin") || userrole.Equals("Empanel-Approver"))
            {
                foreach (GridViewRow gvr in GridView1.Rows)
                {
                    ((TextBox)gvr.FindControl("TxtVRemarksHosp")).Enabled = true;
                    ((TextBox)gvr.FindControl("TxtVRemarksPayer")).Enabled = true;
                }
            }
        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            LblMsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
    }

    protected void BtnValidate_Click(object sender, EventArgs e)
    {
        DataTable dtTable = null;
        string refno = Convert.ToString(Request.QueryString["refno"]);
        string Hid = "";
        string status = DdlValidationStatus.SelectedItem.Text.Trim();
        string Remark = TxtValidationRemarks.Text.Trim();
        string UpdateBy = Convert.ToString(Session["userid"]);
        if (Convert.ToString(Request.QueryString["HID"]) != null)
        {
            Hid = Convert.ToString(Request.QueryString["HID"]);
        }
        else
        {
            Hid = objHospitalEmpanelmentBAL.GetMaxHid(refno);
        }
        try
        {
            //if (CBDeclaration.Checked)
            //{
            dtTable = new DataTable();
            dtTable.Columns.Add("REFNO");
            dtTable.Columns.Add("HID");
            dtTable.Columns.Add("REMARKPROVIDER");
            dtTable.Columns.Add("REMARKPAYER");
            dtTable.Columns.Add("Validationcode");
            foreach (GridViewRow GRrow in GV_ValidationRemarks.Rows)
            {
                TextBox TxtRemarkProvider = (TextBox)GRrow.FindControl("TxtVRemarksHosp");
                TextBox TxtRemarkPayer = (TextBox)GRrow.FindControl("TxtVRemarksPayer");
                if (TxtRemarkProvider.Text.Length > 0)
                {
                    DataRow dr = dtTable.NewRow();
                    dr["REFNO"] = refno;
                    dr["HID"] = Convert.ToInt64(Hid.Trim());
                    dr["REMARKPROVIDER"] = TxtRemarkProvider.Text.Trim();
                    dr["REMARKPAYER"] = TxtRemarkPayer.Text.Trim();

                    dr["Validationcode"] = Convert.ToInt64(GV_ValidationRemarks.DataKeys[GRrow.RowIndex].Value);
                    dtTable.Rows.Add(dr);
                }
            }
            objHospitalEmpanelmentBAL.ValidateHospitalEmpRequest(dtTable, refno, Hid, status, Remark, UpdateBy);
            displayhistoryGV(refno);
            if (DdlValidationStatus.SelectedItem.Text == "VALIDATED")
            {
                Session["msg"] = "Ref ID " + refno + " Has Been Validated !!";
            }
            else
            {
                Session["msg"] = "Ref ID " + refno + " Updated For NEED MORE INFO !!";
            }

            string cachkey = "EmpanelRequesthistory_" + refno;
            if (Cache[cachkey] != null)
            {
                Cache.Remove(cachkey);
            }
            Response.Redirect("HospitalEmpanelmentInbox.aspx");

        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            LblMsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
    }

    protected void BtnPayerSubmit_Click(object sender, EventArgs e)
    {
        DataTable dtTable = null;
        DataTable dt = null;
        DataTable dt1 = null;
        string entitycode = Convert.ToString(Session["entitycode"]);
        string entitytype= Convert.ToString(Session["entitytype"]);
        string refno = Convert.ToString(Request.QueryString["refno"]);
        string Hid = "";
        string status = DdlStatusPayer.SelectedItem.Text.Trim();
        string Remark = TxtpayerRemark.Text.Trim();
        string UpdateBy = Convert.ToString(Session["userid"]);
        string hospcode = "";
        string tpacode = "";
        string[] ArrFileNames = new string[1];
        string[] ArrLabelNames = new string[1];

        FileUpload[] FilePayerLetterDoc = new FileUpload[1] { FilePayerLetter };

        Boolean boolIsAuto;
        if (Convert.ToString(Request.QueryString["HID"]) != null)
        {
            Hid = Convert.ToString(Request.QueryString["HID"]);
        }
        else
        {
            Hid = objHospitalEmpanelmentBAL.GetMaxHid(refno);
        }
        try
        {

            //if (CBDeclaration.Checked)
            //{
            dtTable = new DataTable();
            dtTable.Columns.Add("REFNO");
            dtTable.Columns.Add("HID");
            dtTable.Columns.Add("REMARKPROVIDER");
            dtTable.Columns.Add("REMARKPAYER");
            dtTable.Columns.Add("Validationcode");
            foreach (GridViewRow GRrow in GridView1.Rows)
            {
                TextBox TxtRemarksHosp = (TextBox)GRrow.FindControl("TxtVRemarksHosp");
                TextBox TxtRemarksPayer = (TextBox)GRrow.FindControl("TxtVRemarksPayer");
                if (TxtRemarksHosp.Text.Length > 0)
                {
                    DataRow dr = dtTable.NewRow();
                    dr["REFNO"] = refno;
                    dr["HID"] = Convert.ToInt64(Hid.Trim());
                    dr["REMARKPROVIDER"] = TxtRemarksHosp.Text.Trim();
                    dr["REMARKPAYER"] = TxtRemarksPayer.Text.Trim();
                    dr["Validationcode"] = Convert.ToInt64(GridView1.DataKeys[GRrow.RowIndex].Value);
                    dtTable.Rows.Add(dr);
                }
            }
            ArrLabelNames[0] = "PayerLetter";
            ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(FilePayerLetterDoc, ArrLabelNames, refno, Hid);
            objHospitalEmpanelmentBAL.ApproverHospitalEmpRequest(dtTable, refno, Hid, status, Remark, UpdateBy, ArrFileNames[0].ToString());

            if (status == "APPROVED")
            {
                objHospitalEmpanelmentBAL.CreateNewEntityEmpanalment(refno, Hid, UpdateBy);
                boolIsAuto = objHospitalEmpanelmentBAL.GetAutoAffiliation(entitycode);

                dt = new DataTable();
                dt = objHospitalEmpanelmentBAL.GetAllPayerEmpanalmentStatus(refno);
                if (dt.Rows.Count > 0)
                {
                    DataRow[] drStatusApp = dt.Select("PAYER_STATUS='APPROVED'");
                    if (drStatusApp.Length == 1)
                    {

                        CreateEntityAffiliation(refno);
                        if (boolIsAuto)
                        {
                            dt1 = new DataTable();
                            dt1 = objHospitalEmpanelmentBAL.SelectPayerProviderCode(refno);
                            if (dt.Rows.Count > 0)
                            {
                                hospcode = dt1.Rows[0]["provider_code"].ToString();
                                tpacode = dt1.Rows[0]["payer_code"].ToString();
                            }
                            objHospitalEmpanelmentBAL.InsertEmpanelmentEntityAffiliation(hospcode, tpacode, entitytype, refno);
                        }
                    }
                }
            }
            displayhistoryGV(refno);

            Session["msg"] = "Ref ID " + refno + " Has Been " + DdlStatusPayer.SelectedItem.Text + "!!";
            Session["msg"] = "Ref ID " + refno + " Has Been " + DdlStatusPayer.SelectedItem.Text + "!!";
            string cachkey = "EmpanelRequesthistory_" + refno;
            if (Cache[cachkey] != null)
            {
                Cache.Remove(cachkey);
            }
            Response.Redirect("HospitalEmpanelmentInbox.aspx", false);

        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            LblMsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            if (dt1 != null)
            {
                dt1.Dispose();
            }
        }
    }

    protected void BtnReRequest_Click(object sender, EventArgs e)
    {
        try
        {
            string refno = Convert.ToString(Request.QueryString["refno"]);
            string Hid = "";
            if (Convert.ToString(Request.QueryString["HID"]) != null)
            {
                Hid = Convert.ToString(Request.QueryString["HID"]);
            }
            else
            {
                Hid = objHospitalEmpanelmentBAL.GetMaxHid(refno);
            }
            //string providerstatus = Convert.ToString(ViewState["PROVIDER_STATUS"]);
            //string Validatorstatus = Convert.ToString(ViewState["PROVIDER_STATUS"]);
            //string Approverstatus = Convert.ToString(ViewState["PROVIDER_STATUS"]);
            //if (providerstatus != "" && Validatorstatus == "")
            //{
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Wait For Validator Responce !!');", true);
            //}
            //else if (Validatorstatus.Equals("VALIDATED") && Approverstatus == "")
            //{
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Wait For Approver Responce !!');", true);
            //}
            //else
            //{
            Response.Redirect("HospitalEmpanelmentReq.aspx?refno=" + refno + "&HID=" + Hid, false);
            // }

        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            LblMsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
    }

    protected void DdlValidationStatus_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string strstatus = DdlValidationStatus.SelectedItem.Text.ToString();
            HidValidationStatus.Value = strstatus;
        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            LblMsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }

    }

    protected void DdlStatusPayer_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string strstatus = DdlStatusPayer.SelectedItem.Text.ToString();
            hidStatusPayer.Value = strstatus;
        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            LblMsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }

    }
    #endregion

    protected void HistoryGridView_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            string statusFlag = "";
            int index;
            string historyId = "";
            string status = "";
            string refno = "";
            if (e.CommandName.ToString().Equals("AppDownload"))
            {
                index = Convert.ToInt32(e.CommandArgument);
                historyId = HistoryGridView.DataKeys[index].Values["HID"].ToString();
                status = HistoryGridView.Rows[index].Cells[3].Text;
                statusFlag = "APP";
                refno = HistoryGridView.DataKeys[index].Values["REFNO"].ToString();
            }

            if (e.CommandName.ToString().Equals("ValDownload"))
            {
                index = Convert.ToInt32(e.CommandArgument);
                historyId = HistoryGridView.DataKeys[index].Values["HID"].ToString();
                status = HistoryGridView.Rows[index].Cells[2].Text;
                refno = HistoryGridView.DataKeys[index].Values["REFNO"].ToString();
                statusFlag = "VAL";
            }

            if (status.Equals("NEED MORE INFO") || status.Equals("DENIED") || status.Equals("APPROVED") || status.Equals("VALIDATED") || status.Equals("CANCELLED"))
            {
                string TPAResponseLetter = "ProviderLetter.aspx";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.open('" + TPAResponseLetter + "?refno=" + refno + "&HID=" + historyId + "&status=" + statusFlag + "','Form','menubar=1,scrollbars=1,resizable=1,height=800,width=900');", true);
            }
            //else
            //{
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('TPA has not responded yet !!')", true);
            //}

        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            LblMsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
    }

    protected void HistoryGridView_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        string refno = string.Empty;
        string hid = string.Empty;

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            LinkButton LBAppLetter = (LinkButton)e.Row.FindControl("LBAppLetter");
            LBAppLetter.CommandArgument = e.Row.RowIndex.ToString();

            LinkButton LBValLetter = (LinkButton)e.Row.FindControl("LBValLetter");
            LBValLetter.CommandArgument = e.Row.RowIndex.ToString();

            string statusVal = e.Row.Cells[2].Text.Trim().Replace("&nbsp;", ""); ;
            string statusApp = e.Row.Cells[3].Text.Trim().Replace("&nbsp;", "");
            if (statusVal.ToString().Equals(""))
            {
                LBValLetter.Visible = false;
            }
            if (statusApp.ToString().Equals(""))
            {
                LBAppLetter.Visible = false;
            }

        }
    }
    #endregion

    #region PRIVATE METHODS
    private void displayhistoryGV(string Reffno)
    {
        DataTable dt = null;
        objHospitalEmpanelmentBAL = new HospitalEmpanelmentBAL();
        try
        {
            dt = new DataTable();
            string cachkey = "EmpanelRequesthistory_" + Reffno;
            if (Cache[cachkey] == null)
            {
                objHospitalEmpanelmentBAL.displayhistoryGV(Reffno);
            }
            dt = (DataTable)Cache[cachkey];
            HistoryGridView.DataSource = dt;
            HistoryGridView.DataBind();
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            objHospitalEmpanelmentBAL = null;
        }
    }

    private void displayAccreditationhistoryGV(string Reffno, string Hid, string entitytype,string entitycode)
    {
        DataTable dt = null;
        objHospitalEmpanelmentBAL = new HospitalEmpanelmentBAL();
        try
        {
            dt = new DataTable();
            string cachkey = "EmpanelAccreditationhistory_" + Reffno + "_" + Hid;
            if (Cache[cachkey] == null)
            {
                objHospitalEmpanelmentBAL.displayAccreditationhistoryGV(Reffno, Hid, entitytype, entitycode);
            }
            dt = (DataTable)Cache[cachkey];
            if (dt.Rows.Count < 1)
            {
                Lblaac1.Text = "There Is No Accreditations AND Certifications!!";
            }
            // dt = objHospitalEmpanelmentBAL.displayAccreditationhistoryGV(Reffno, Hid);
            GV_Accreditation.DataSource = dt;
            GV_Accreditation.DataBind();
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            objHospitalEmpanelmentBAL = null;
        }
    }

    private void DisplayRequestTextFields(string reffno, string Hid)
    {
        DataTable dt = null;
        DataTable dtstatus = null;
        string providerstatus = "";
        string Validatorstatus = "";
        string Approverstatus = "";
        objHospitalEmpanelmentBAL = new HospitalEmpanelmentBAL();
        string userrole = Convert.ToString(Session["userRole"]);
        string userid = Convert.ToString(Session["userid"]);
        try
        {
            dt = new DataTable();
            dt = objHospitalEmpanelmentBAL.DisplayRequestTextFields(reffno, Hid);
            if (dt.Rows.Count > 0)
            {
                DataRow EmpRequestInfo = dt.Rows[0];
                LblPayerName.Text = EmpRequestInfo["PAYER_ENTITYNAME"].ToString();
                LblPayerScheme.Text = EmpRequestInfo["PAYER_SCHEME"].ToString();
                LblEntityName.Text = EmpRequestInfo["PROVIDER_ENTITY_NAME"].ToString();
                LblProviderOwnership.Text = EmpRequestInfo["PROVIDER_OWNERSHIP"].ToString();
                LblProviderNew.Text = EmpRequestInfo["IS_PROVIDER_NEW1"].ToString();
                LblProviderType.Text = EmpRequestInfo["PROVIDER_TYPE"].ToString();
                LblAddress.Text = EmpRequestInfo["ADDRESS"].ToString();
                LblCity.Text = EmpRequestInfo["CITY"].ToString();
                LblPincode.Text = EmpRequestInfo["PINCODE"].ToString();
                LblDistrict.Text = EmpRequestInfo["DISTRICT"].ToString();
                LblLandmark.Text = EmpRequestInfo["LANDMARK"].ToString();
                LblState.Text = EmpRequestInfo["STATE"].ToString();
                LblCountry.Text = EmpRequestInfo["COUNTRY"].ToString();
                LblEntityTelephone.Text = EmpRequestInfo["TELEPHONE"].ToString();
                LblEntityMobile.Text = EmpRequestInfo["MOBILE"].ToString();
                LblEntityFax.Text = EmpRequestInfo["FAX"].ToString();
                LblEntityEmail.Text = EmpRequestInfo["EMAIL"].ToString();
                LblAlternateContactNo.Text = EmpRequestInfo["ALTERNATE_CONTACT_NO"].ToString();
                LblAlternateEmail.Text = EmpRequestInfo["ALTERNATE_EMAIL"].ToString();
                LblAlternateAddress.Text = EmpRequestInfo["ALTERNATE_COM_ADDRESS"].ToString();
                Lblweblink.Text = EmpRequestInfo["WEB_ADDRESS"].ToString();
                LblMDName.Text = EmpRequestInfo["MD_NAME"].ToString();
                LblMDMobile.Text = EmpRequestInfo["MD_MOBILE"].ToString();
                LblMDEmail.Text = EmpRequestInfo["MD_EMAIL"].ToString();
                LblMDFax.Text = EmpRequestInfo["MD_FAX"].ToString();

                LblHospRegNo.Text = EmpRequestInfo["REGISTRATION_NO"].ToString();
                LblRegDate.Text = EmpRequestInfo["REGISTRATION_DATE1"].ToString();
                LblExpiryDate.Text = EmpRequestInfo["EXPIRY_DATE1"].ToString();
                LBDownloadRegDoc.Text = EmpRequestInfo["REGISTRATION_DOC"].ToString();
                LBDeclarationDoc.Text = EmpRequestInfo["DECLERATION_FORM"].ToString();
                LBHospitalPhoto.Text = EmpRequestInfo["HOSPITAL_PHOTO"].ToString();

                LblPANType.Text = EmpRequestInfo["PAN_TYPE"].ToString();
                LblProviderPAN.Text = EmpRequestInfo["PAN_NO"].ToString();
                LblProviderTAN.Text = EmpRequestInfo["TAN_NO"].ToString();
                LblProviderServiceTax.Text = EmpRequestInfo["SERVICE_TAX_REG_NO"].ToString();
                LblProviderPANname.Text = EmpRequestInfo["NAME_ON_PAN_CARD"].ToString();
                LblFatherPromoter.Text = EmpRequestInfo["FATHER_PROMOTER_NAME"].ToString();
                LblDoB.Text = EmpRequestInfo["DATE_OF_INCORPORATION1"].ToString();
                LBPANDoc.Text = EmpRequestInfo["SCANNED_FILE"].ToString();
                string taxexept = EmpRequestInfo["TAX_EXEMPT"].ToString();
                if (taxexept.Equals("True"))
                {
                    LblTaxExempt.Text = "Yes";
                }
                else
                {
                    LblTaxExempt.Text = "No";
                }
                LblTDS.Text = EmpRequestInfo["TDS_PERCENT"].ToString();
                LblFromDateExempt.Text = EmpRequestInfo["EXEMPT_FROM_DATE1"].ToString();
                LblToDateExempt.Text = EmpRequestInfo["EXEMPT_TO_DATE1"].ToString();
                LblExemptReason.Text = EmpRequestInfo["TAX_EXEMPT_REASON"].ToString();
                LblServiceTaxFrom.Text = EmpRequestInfo["SERVICE_TAX_REG_FROM1"].ToString();
                LblServiceTaxTo.Text = EmpRequestInfo["SERVICE_TAX_REG_TO1"].ToString();
                LbTaxExempt.Text = EmpRequestInfo["TAX_EXEMPT_CERT"].ToString();
                LbTANDoc.Text = EmpRequestInfo["TAN_CERTIFICATE"].ToString();
                LbServiceTaxDoc.Text = EmpRequestInfo["SERVICE_TAX_CERT"].ToString();

                LblBank.Text = EmpRequestInfo["PROVIDER_BANK"].ToString();
                LblBankBranch.Text = EmpRequestInfo["PROVIDER_BANK_BRANCH"].ToString();
                LblBankIFSC.Text = EmpRequestInfo["PROVIDER_IFSC_CODE"].ToString();
                LblAccType.Text = EmpRequestInfo["PROVIDER_ACCOUNT_TYPE"].ToString();
                LblAccNo.Text = EmpRequestInfo["PROVIDER_ACCOUNT_NO"].ToString();
                LblAccBeneficiary.Text = EmpRequestInfo["PROVIDER_BEN_NAME"].ToString();

                LblTotalBeds.Text = EmpRequestInfo["PROVIDER_BED_STRENGTH"].ToString();
                LblTotalBedsGen.Text = EmpRequestInfo["GENERAL_WARD_BEDS"].ToString();
                LblBedsMale.Text = EmpRequestInfo["NO_OF_BEDS_MALE"].ToString();
                LblBedsFemale.Text = EmpRequestInfo["NO_OF_BEDS_FEMALE"].ToString();
                LblGeneralWardsTheatres.Text = EmpRequestInfo["GENERAL_WARD_THEATRES_NO"].ToString();
                LblICUBeds.Text = EmpRequestInfo["ICU_FACILITY_NO_BEDS"].ToString();
                LblPostOpBeds.Text = EmpRequestInfo["POST_OP_FACILITY_NO_BEDS"].ToString();
                LblStepDownBeds.Text = EmpRequestInfo["STEP_DOWN_FACILITY_NO_BEDS"].ToString();

                LblBasicDiagnosticData.Text = EmpRequestInfo["BASIC_DIAGNOSTIC_DETAILS"].ToString();
                LbPathologyDoc.Text = EmpRequestInfo["PATHOLOGY_BIOCHEMISTRY"].ToString();
                LbECGDoc.Text = EmpRequestInfo["ECG"].ToString();
                LbXRayDoc.Text = EmpRequestInfo["XRAY"].ToString();
                string DiagnosticAvailable = EmpRequestInfo["ADVANCED_DIAG_FACILITY_AVAIL"].ToString();
                if (DiagnosticAvailable.Equals("True"))
                {
                    LblAdvanceDiagnosticAvailable.Text = "Yes";
                }
                else
                {
                    LblAdvanceDiagnosticAvailable.Text = "No";
                }

                LblAdvanceDiagnosticDetails.Text = EmpRequestInfo["ADVANCED_DIAG_FACILITY_DETAIL"].ToString();
                LbAdvanceDiagnosticDoc.Text = EmpRequestInfo["ADVANCED_DIAG_FACILITY_DOC"].ToString();
                LblTieUpFacility.Text = EmpRequestInfo["TIEDUP_FACILITY"].ToString();
                LblTieUpdistance.Text = EmpRequestInfo["DIST_OF_TIEDUP_FACILITY"].ToString();
                LbTieUpMoU.Text = EmpRequestInfo["MOU_DOCUMENT"].ToString();
                LbDoc_StaffDoc.Text = EmpRequestInfo["DETAILS_FACULTY_FULL_TIME"].ToString();
                LbSignedAppForm.Text = EmpRequestInfo["SIGNED_SEALED_APP_FORM"].ToString();
                LbSignedPackageRate.Text = EmpRequestInfo["SIGNED_SELALED_PACK_RATE_LIST"].ToString();
                if (EmpRequestInfo["ROUND_CLOCK_ANES_FAC_AVAIL"].ToString().Equals("True"))
                {
                    LblAnesthetist24Hrs.Text = "Yes";
                }
                else
                {
                    LblAnesthetist24Hrs.Text = "No";
                }
                LblAnesthetists.Text = EmpRequestInfo["ANESTHETIST"].ToString();
                LblAnesthetistMobile.Text = EmpRequestInfo["ANESTH_MOBILE"].ToString();
                LblAnesthetistEmail.Text = EmpRequestInfo["ANESTH_EMAIL"].ToString();
                LblAnesthRegNo.Text = EmpRequestInfo["ANESTH_REGISTRATION_NO"].ToString();
                LblAnesthEdu.Text = EmpRequestInfo["ANESTH_QUALIFICATION"].ToString();
                LblAnesthUni.Text = EmpRequestInfo["ANESTH_COLLEGE_UNIVERSITY"].ToString();
                LblAnesthExp.Text = EmpRequestInfo["ANESTH_YEARS_OF_EXP"].ToString();

                LblCasesOP1.Text = EmpRequestInfo["OUT_PATIENTS_CASES_CURR_YEAR"].ToString();
                LblCasesOP2.Text = EmpRequestInfo["OUT_PATIENTS_CASES_PREV_YEAR"].ToString();
                LblCasesOP3.Text = EmpRequestInfo["OUT_PATIENTS_CASES_TWO_YEARS_PAST"].ToString();
                LblCasesIP1.Text = EmpRequestInfo["IN_PATIENTS_CASES_CURR_YEAR"].ToString();
                LblCasesIP2.Text = EmpRequestInfo["IN_PATIENTS_CASES_PREV_YEAR"].ToString();
                LblCasesIP3.Text = EmpRequestInfo["IN_PATIENTS_CASES_TWO_YEARS_PAST"].ToString();

                LblFutureExpansionPlan.Text = EmpRequestInfo["FUTURE_EXPANSION_PLANS"].ToString();
                LblDepartmentApplicant.Text = EmpRequestInfo["APPLICANT_DEPARTMENT"].ToString();
                LblApplicantName.Text = EmpRequestInfo["APPLICANT_NAME"].ToString();
                LblApplicantJobRole.Text = EmpRequestInfo["APPLICANT_JOB_ROLE"].ToString();
                LblApplicantEmail.Text = EmpRequestInfo["APPLICANT_EMAIL_ID"].ToString();
                LblApplicantTelephone.Text = EmpRequestInfo["APPLICANT_TELEPHONE_NO"].ToString();
                LblApplicantFax.Text = EmpRequestInfo["APPLICANT_FAX_NO"].ToString();
                LblApplicantMobile.Text = EmpRequestInfo["APPLICANT_MOBILE_NO"].ToString();
                LbPayerUploadedLetter.Text = EmpRequestInfo["SIGNED_SEALED_LATTER"].ToString();
                LblApplicationFormRemarks.Text = EmpRequestInfo["SIGNED_SEALED_APP_FORM_REMARKS"].ToString();
                LblPackageRateFileRemarks.Text = EmpRequestInfo["SIGNED_SELALED_PACK_RATE_LIST_REMARKS"].ToString();
                GetStatus(userrole);
                if (userrole.Contains("Empanel-Validator"))
                {

                    if (EmpRequestInfo["PROVIDER_STATUS"].Equals("CANCEL"))
                    {
                        DdlValidationStatus.Items.RemoveAt(1);
                    }
                }
                if (userrole.Equals("Empanel-Approver"))
                {
                    if (EmpRequestInfo["VALIDATOR_STATUS"].Equals("VALIDATED"))
                    {
                        if (EmpRequestInfo["PROVIDER_STATUS"].Equals("CANCEL"))
                        {
                            DdlStatusPayer.Items.RemoveAt(1);
                            DdlStatusPayer.Items.RemoveAt(2);
                            DdlStatusPayer.Items.RemoveAt(2);
                        }
                        else
                        {
                            //GetStatus(userrole);
                            DdlStatusPayer.Items.RemoveAt(2);
                        }
                    }
                }

                providerstatus = EmpRequestInfo["PROVIDER_STATUS"].ToString();
                if (EmpRequestInfo["VALIDATOR_STATUS"].ToString().Length > 0)
                {
                    LblValidationStatus.Text = EmpRequestInfo["VALIDATOR_STATUS"].ToString();
                    TxtValidationRemarks.Text = EmpRequestInfo["VALIDATOR_REMARKS"].ToString();
                    DdlValidationStatus.Visible = false;
                    BtnValidate.Visible = false;
                    BtnCategoryV.Visible = false;
                    BtnHospSpecialityV.Visible = false;
                    Validatorstatus = EmpRequestInfo["VALIDATOR_STATUS"].ToString();
                }

                string Mhid = objHospitalEmpanelmentBAL.GetMaxHid(EmpRequestInfo["refno"].ToString());
                string Chid = EmpRequestInfo["HID"].ToString();
                if (EmpRequestInfo["HID"].ToString() != objHospitalEmpanelmentBAL.GetMaxHid(EmpRequestInfo["refno"].ToString()) || EmpRequestInfo["APPROVE_STATUS"].ToString().Length > 0)
                {
                    LblStatusPayer.Text = EmpRequestInfo["APPROVE_STATUS"].ToString();
                    LblpayerRemark.Text = EmpRequestInfo["APPROVE_REMARKS"].ToString();
                    DdlStatusPayer.Visible = false;
                    TxtpayerRemark.Visible = false;
                    BtnPayerSubmit.Visible = false;
                    FilePayerLetter.Visible = false;
                    BtnCategoryP.Visible = false;
                    BtnHospSpecialityP.Visible = false;
                    Approverstatus = EmpRequestInfo["APPROVE_STATUS"].ToString();
                }
                if (userrole.Equals("Empanel-Approver") || EmpRequestInfo["APPROVE_STATUS"].ToString().Length > 0)
                {
                    TR_PayerApprover.Visible = true;
                }
                if (userid.Contains("Hospital"))
                {
                    if (EmpRequestInfo["HID"].ToString().Equals(objHospitalEmpanelmentBAL.GetHidwithdraft(EmpRequestInfo["refno"].ToString())))
                    {
                        if (providerstatus != "" && Validatorstatus.Equals("NEED MORE INFO"))
                        {
                            BtnReRequest.Visible = true;
                        }
                        else if (providerstatus != "" && Validatorstatus.Equals("VALIDATED") && Approverstatus != "" && providerstatus != "CANCEL")
                        {
                            BtnReRequest.Visible = true;
                        }
                    }
                }
                //  LblPackageRateFileRemarks.Text = EmpRequestInfo["PROVIDER_BEN_NAME"].ToString();
            }
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }

    private void DisplayFunctionaryGV(string Reffno, string Hid, string entitytype,string entitycode)
    {
        DataTable dt = null;
        objHospitalEmpanelmentBAL = new HospitalEmpanelmentBAL();
        try
        {
            dt = new DataTable();
            string cachkey = "EmpanelFunctionary_" + Reffno + "_" + Hid;
            if (Cache[cachkey] == null)
            {
                objHospitalEmpanelmentBAL.DisplayFunctionaryGV(Reffno, Hid, entitytype, entitycode);
            }
            dt = (DataTable)Cache[cachkey];
            if (dt.Rows.Count < 1)
            {
                Lblfun.Text = "There Is No Provider Functionaries/Users Details !!";
            }
            // dt = objHospitalEmpanelmentBAL.DisplayFunctionaryGV(reffno, Hid);
            GV_Functionary.DataSource = dt;
            GV_Functionary.DataBind();
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            objHospitalEmpanelmentBAL = null;
        }
    }

    private void DisplaySpecialityInfraDetailsGV(string Reffno, string Hid)
    {
        DataTable dt = null;
        objHospitalEmpanelmentBAL = new HospitalEmpanelmentBAL();
        try
        {
            dt = new DataTable();
            string cachkey = "EmpanelSpecialityInfraDetails_" + Reffno + "_" + Hid;
            if (Cache[cachkey] == null)
            {
                objHospitalEmpanelmentBAL.DisplaySpecialityInfraDetailsGV(Reffno, Hid);
            }
            dt = (DataTable)Cache[cachkey];
            if (dt.Rows.Count < 1)
            {
                BtnHospSpecialityV.Visible = false;
                BtnHospSpecialityP.Visible = false;
                lblspecialityinfo.Text = "There In No Speciality Infra Details !! ";
            }
            // dt = objHospitalEmpanelmentBAL.DisplaySpecialityInfraDetailsGV(reffno, Hid);
            GridAff.DataSource = dt;
            GridAff.DataBind();
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            objHospitalEmpanelmentBAL = null;
        }
    }

    private void DisplaycategoryBedInfraDetailsGV(string Reffno, string Hid, string entitytype, string entitycode)
    {
        DataTable dt = null;
        objHospitalEmpanelmentBAL = new HospitalEmpanelmentBAL();
        try
        {
            dt = new DataTable();
            string cachkey = "EmpanelcategoryBedInfraDetails_" + Reffno + "_" + Hid;
            if (Cache[cachkey] == null)
            {
                objHospitalEmpanelmentBAL.DisplaycategoryBedInfraDetailsGV(Reffno, Hid, entitytype, entitycode);
            }
            dt = (DataTable)Cache[cachkey];
            if (dt.Rows.Count < 1)
            {
                BtnCategoryV.Visible = false;
                BtnCategoryP.Visible = false;
                LblCategoryInfo.Text = "There Is No Category Bed Infra. Detail !!";
            }
            // dt = objHospitalEmpanelmentBAL.DisplaycategoryBedInfraDetailsGV(reffno, Hid);
            GVcategoryDetails.DataSource = dt;
            GVcategoryDetails.DataBind();
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            objHospitalEmpanelmentBAL = null;
        }
    }

    private void DisplayCriticalFacilitiesDetailsGV(string Reffno, string Hid, string entitytype,string entitycode)
    {
        DataTable dt = null;
        objHospitalEmpanelmentBAL = new HospitalEmpanelmentBAL();
        try
        {
            dt = new DataTable();
            string cachkey = "EmpanelCriticalFacilities_" + Reffno + "_" + Hid;
            if (Cache[cachkey] == null)
            {
                objHospitalEmpanelmentBAL.DisplayCriticalFacilitiesDetailsGV(Reffno, Hid, entitytype, entitycode);
            }
            dt = (DataTable)Cache[cachkey];
            if (dt.Rows.Count < 1)
            {
                LblCriFd.Text = "There Is No Critical Facilities Details !!";
            }
            //dt = objHospitalEmpanelmentBAL.DisplayCriticalFacilitiesDetailsGV(reffno, Hid);
            GridView2.DataSource = dt;
            GridView2.DataBind();
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            objHospitalEmpanelmentBAL = null;
        }
    }

    private void DisplayEquipmentDetailsGV(string Reffno, string Hid, string entitytype,string entitycode)
    {
        DataTable dt = null;
        objHospitalEmpanelmentBAL = new HospitalEmpanelmentBAL();
        try
        {
            dt = new DataTable();
            string cachkey = "EmpanelEquipmentDetails_" + Reffno + "_" + Hid;
            if (Cache[cachkey] == null)
            {
                objHospitalEmpanelmentBAL.DisplayEquipmentDetailsGV(Reffno, Hid, entitytype, entitycode);
            }
            dt = (DataTable)Cache[cachkey];
            if (dt.Rows.Count < 1)
            {
                Lblequp.Text = "There Is No Equipment Details !!";
            }
            //dt = objHospitalEmpanelmentBAL.DisplayEquipmentDetailsGV(reffno, Hid);
            GVEquipment.DataSource = dt;
            GVEquipment.DataBind();
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            objHospitalEmpanelmentBAL = null;
        }
    }

    private void DisplaySpecialityPerformanceGV(string Reffno, string Hid)
    {
        DataTable dt = null;
        objHospitalEmpanelmentBAL = new HospitalEmpanelmentBAL();
        try
        {
            dt = new DataTable();
            string cachkey = "EmpanelSpecialityPerformance_" + Reffno + "_" + Hid;
            if (Cache[cachkey] == null)
            {
                objHospitalEmpanelmentBAL.DisplaySpecialityPerformanceGV(Reffno, Hid);
            }
            dt = (DataTable)Cache[cachkey];
            // dt = objHospitalEmpanelmentBAL.DisplaySpecialityPerformanceGV(reffno, Hid);
            GVSpecialityPerformance.DataSource = dt;
            GVSpecialityPerformance.DataBind();
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            objHospitalEmpanelmentBAL = null;
        }
    }

    private void DisplaySpecialistsDetailsGV(string Reffno, string Hid)
    {
        DataTable dt = null;
        objHospitalEmpanelmentBAL = new HospitalEmpanelmentBAL();
        try
        {
            dt = new DataTable();
            string cachkey = "EmpanelSpecialistsDetails_" + Reffno + "_" + Hid;
            if (Cache[cachkey] == null)
            {
                objHospitalEmpanelmentBAL.DisplaySpecialistsDetailsGV(Reffno, Hid);
            }
            dt = (DataTable)Cache[cachkey];
            //dt = objHospitalEmpanelmentBAL.DisplaySpecialistsDetailsGV(reffno, Hid);
            GridView3.DataSource = dt;
            GridView3.DataBind();
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            objHospitalEmpanelmentBAL = null;
        }
    }

    private void DisplayOtherStaffDetailsGV(string Reffno, string Hid)
    {
        DataTable dt = null;
        objHospitalEmpanelmentBAL = new HospitalEmpanelmentBAL();
        try
        {
            dt = new DataTable();
            string cachkey = "EmpanelOtherStaffDetails_" + Reffno + "_" + Hid;
            if (Cache[cachkey] == null)
            {
                objHospitalEmpanelmentBAL.DisplayOtherStaffDetailsGV(Reffno, Hid);
            }
            dt = (DataTable)Cache[cachkey];
            //dt = objHospitalEmpanelmentBAL.DisplayOtherStaffDetailsGV(reffno, Hid);
            GridView4.DataSource = dt;
            GridView4.DataBind();
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            objHospitalEmpanelmentBAL = null;
        }
    }

    protected void LinkDownload_Click(string Filename)
    {
        string fixedpath = ConfigurationManager.AppSettings["EmpanelmentDoc"] + "\\";
        string buff = Filename.ToString();
        //  int buff1 = GridViewShowUploadedFiles.SelectedIndex;
        string path = fixedpath + buff;
        System.IO.FileInfo file = new System.IO.FileInfo(path);

        if (file.Exists)
        {
            Response.Clear();
            Response.AddHeader("Content-Disposition", "attachment; filename=" + file.Name);
            Response.AddHeader("Content-Length", file.Length.ToString());
            Response.ContentType = "application/octet-stream";
            Response.TransmitFile(file.FullName);
            Response.End();
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.alert('This file does not exist. !!');", true);
        }
    }

    private void GetValidationType(string Reffno, string Hid, string entitytype, string entitycode)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            objHospitalEmpanelmentBAL = new HospitalEmpanelmentBAL();
            dt = objHospitalEmpanelmentBAL.GetValidationType(Reffno, Hid, entitytype,entitycode);
            GV_ValidationRemarks.DataSource = dt;
            GV_ValidationRemarks.DataBind();
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }

    private void GetAuthorizationType(string Reffno, string Hid, string entitytype, string entitycode)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            objHospitalEmpanelmentBAL = new HospitalEmpanelmentBAL();
            dt = objHospitalEmpanelmentBAL.GetAuthorizationType(Reffno, Hid, entitytype, entitycode);
            GridView1.DataSource = dt;
            GridView1.DataBind();
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }

    private void GetStatus(string UserRole)
    {
        DataTable dt = null;
        objHelperBAL = new HelperBAL();
        try
        {
            dt = new DataTable();
            string cacheKey = "RequestStatus_" + UserRole;
            if (Cache[cacheKey] == null)
            {
                objHelperBAL.GetStatus(UserRole);
            }
            dt = (DataTable)Cache[cacheKey];
            //if (dt.Rows.Count > 0)
            //{
            if (UserRole.Equals("Empanel-Approver"))
            {
                DdlStatusPayer.DataSource = dt;
                DdlStatusPayer.DataValueField = Convert.ToString(dt.Columns[1]);
                DdlStatusPayer.DataTextField = Convert.ToString(dt.Columns[2]);
                DdlStatusPayer.DataBind();
            }
            else if (UserRole.Contains("Empanel-Validator"))
            {
                DdlValidationStatus.DataSource = dt;
                DdlValidationStatus.DataValueField = Convert.ToString(dt.Columns[1]);
                DdlValidationStatus.DataTextField = Convert.ToString(dt.Columns[2]);
                DdlValidationStatus.DataBind();
            }
            //  }
            DdlValidationStatus.Items.Insert(0, "select status");
            DdlStatusPayer.Items.Insert(0, "select status");
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }

    private string[] ValidateMedicalCareEstablishmentRegistrationDocs(FileUpload[] FileMedicalDoc, string[] ArrLabelNames, string Refno, string Hid)
    {
        int TotlalFiles;
        string[] ArrFileNames;
        string strFilename = string.Empty;
        string strFileId = "";
        string SaveLocationDir = "";
        int count = 0;
        string FileExt = "";

        TotlalFiles = FileMedicalDoc.Length;
        ArrFileNames = new string[TotlalFiles];

        foreach (FileUpload File in FileMedicalDoc)
        {
            strFileId = Refno + "_" + Hid + "_";
            SaveLocationDir = ConfigurationManager.AppSettings["EmpanelmentDoc"] + "\\";
            if ((File.PostedFile != null) && (File.PostedFile.ContentLength > 0))
            {
                strFileId = strFileId + ArrLabelNames[count];
                strFilename = strFileId;
                if (strFilename.Length > 200)
                {
                    strFilename = strFilename.Substring(0, 196);
                    strFilename = strFilename + "...";
                }

                FileExt = System.IO.Path.GetExtension(File.PostedFile.FileName);
                SaveLocationDir = SaveLocationDir + strFilename + FileExt;

                File.SaveAs(SaveLocationDir);
                ArrFileNames[count] = strFilename + FileExt;

                strFilename = "";
                strFileId = "";
            }
            else
            {
                ArrFileNames[count] = "";
            }
            count++;
        }

        return ArrFileNames;
    }

    private void CreateEntityAffiliation(string refno)
    {
        bool isupdate = false;

        DataTable dt = null;

        string userRole = "";
        string hospcode = string.Empty;
        string tpacode = string.Empty;
        string entitytype = string.Empty;
        try
        {
            objNewEntityBAL = new NewEntityBAL();
            objHelperBAL = new HelperBAL();
            objHospitalEmpanelmentBAL = new HospitalEmpanelmentBAL();
            objManageAffBAL = new ManageAffBAL();
            objPowerEntityViewBO = new PowerEntityViewBO();

            //------------------------Entity and User Creation-----------------------
            if (Application["EntityNames"] == null)
            {
                Application["EntityNames"] = new ManageAffBAL().GetEntityNames();
            }

            dt = new DataTable();
            dt = objHospitalEmpanelmentBAL.SelectPayerProviderCode(refno);
            hospcode = dt.Rows[0]["PROVIDER_CODE"].ToString();
            tpacode = dt.Rows[0]["PAYER_CODE"].ToString();

            DataTable hospDT = (DataTable)Application["EntityNames"];
            DataRow[] dr = hospDT.Select("ENTITYTYPE_DISPLAY='HOSPITAL'");
            objPowerEntityViewBO.ENTITYTYPE = "";
            objPowerEntityViewBO.SUBENTITYTYPE = Convert.ToString(dr[0]["ENTITYTYPE"]);
            objPowerEntityViewBO.ENTITYCODE = Convert.ToString(Session["entitycode"]);
            objPowerEntityViewBO.ENTITYNAME = LblEntityName.Text.Trim();
            objPowerEntityViewBO.ADDRESS = LblAddress.Text.Trim();
            objPowerEntityViewBO.LOC = LblCity.Text;
            objPowerEntityViewBO.PINCODE = Convert.ToInt64(LblPincode.Text.ToString());
            objPowerEntityViewBO.STATE = LblState.Text.Trim();
            objPowerEntityViewBO.COUNTRY = LblCountry.Text.Trim();
            objPowerEntityViewBO.PHONE1 = LblEntityTelephone.Text.Trim();
            objPowerEntityViewBO.MOBILE = LblEntityMobile.Text.Trim();
            objPowerEntityViewBO.FAX = LblEntityFax.Text.Trim();
            objPowerEntityViewBO.EMAIL = LblEntityEmail.Text.Trim();
            objPowerEntityViewBO.WEBADDRESS = Lblweblink.Text.Trim();
            objPowerEntityViewBO.Createdby = Convert.ToString(Session["userid"]);
            objPowerEntityViewBO.Creatorrole = Convert.ToString(Session["userrole"]);
            objPowerEntityViewBO.Industry = "";

            objPowerEntityViewBO.ENTITYCREATEDBY = Convert.ToString(Session["entitycode"]);
            string defaultrole = "Admin";
            userRole = Session["userrole"].ToString().Trim();
            if (userRole.Contains("LabSync Power User"))
            {
                objPowerEntityViewBO.ENTITYTYPE = Convert.ToString(Session["entitytype"]);
                if (objPowerEntityViewBO.SUBENTITYTYPE.Equals("L"))
                {
                    defaultrole = "Lab Admin";
                }
                else if (objPowerEntityViewBO.SUBENTITYTYPE.Equals("V"))
                {
                    defaultrole = "Vendor Admin";
                }
            }
            else
            {
                objPowerEntityViewBO.ENTITYTYPE = Convert.ToString(dr[0]["ENTITYTYPE"]);
            }
            objPowerEntityViewBO.userrole = defaultrole;
            objPowerEntityViewBO.TANNO = LblProviderTAN.Text.Trim();
            objPowerEntityViewBO.PANNO = LblProviderPAN.Text.Trim();
            objPowerEntityViewBO.TAXREGNO = LblProviderServiceTax.Text.Trim();
            objPowerEntityViewBO.ALTCONTACTNO = LblAlternateContactNo.Text.Trim();
            objPowerEntityViewBO.ALTADDRESS = LblAlternateAddress.Text.Trim();
            objPowerEntityViewBO.ALTEMAILID = LblAlternateEmail.Text.Trim();


            objPowerEntityViewBO.username = LblMDName.Text.Trim();
            objPowerEntityViewBO.Userid = "Admim_" + tpacode + "_" + hospcode;
            objPowerEntityViewBO.SecQuestion = "";
            objPowerEntityViewBO.SecAnswer = "";
            objPowerEntityViewBO.usermobile = LblMDMobile.Text.Trim();
            objPowerEntityViewBO.userPhone = LblEntityTelephone.Text.Trim();
            objPowerEntityViewBO.userFax = LblMDFax.Text.Trim();
            objPowerEntityViewBO.userEmail = LblMDEmail.Text.Trim();
            string DefaultPasswd = "hsprint";
            objPowerEntityViewBO.Password = objHelperBAL.EncryptPassword(DefaultPasswd);

            //objNewEntityBAL.InsertPowerEntity(objPowerEntityViewBO);
            objHospitalEmpanelmentBAL.Create_NewEntityWithLogin(refno, objPowerEntityViewBO);
            isupdate = true;

            if (isupdate)
            {
                if (userRole.Contains("LabSync Power User"))
                {
                    switch (objPowerEntityViewBO.SUBENTITYTYPE)
                    {
                        case "L":
                            objNewEntityBAL.GetALLLabsyncLabs();
                            break;
                        case "V":
                            objNewEntityBAL.GetALLLabsyncVendor();
                            break;
                    }
                }
                else
                {
                    switch (objPowerEntityViewBO.ENTITYTYPE)
                    {
                        case "H":
                            Application["AllHospitals"] = objNewEntityBAL.GetALLHospitals();
                            break;
                        case "T":
                            Application["AllTPA"] = objNewEntityBAL.GetALLTPA();
                            break;
                        case "I":
                            Application["AllInsuranceCompany"] = objNewEntityBAL.GetALLInsuranceCompany();
                            break;
                        case "D":
                            Application["AllDCLabs"] = objNewEntityBAL.GetALLDCLabs();
                            break;
                        case "C":
                            Application["AllCorporate"] = objNewEntityBAL.GetALLCorporate();
                            break;
                        case "P":
                            Application["AllPHARMACY"] = objNewEntityBAL.GetALLPharmacy();
                            break;
                        case "B":
                            Application["AllBloodbank"] = objNewEntityBAL.GetALLBloodBank();
                            break;
                    }
                }
                string cachkey = Session.SessionID + "_PowerEntityIbx";
                Cache.Remove(cachkey);

                // --------------------------Affiliation-----------------------------

               // entitytype = objPowerEntityViewBO.ENTITYTYPE;
                //DataTable table = new DataTable("temp");
                //DataColumn HOSPCODE = new DataColumn("HOSPCODE", System.Type.GetType("System.String"));
                //DataColumn TPACODE = new DataColumn("TPACODE", System.Type.GetType("System.String"));
                //table.Columns.Add(HOSPCODE);
                //table.Columns.Add(TPACODE);
                //DataRow drow = table.NewRow();
                //drow[0] = tpacode;
                //drow[1] = hospcode;
                //table.Rows.Add(drow);
                //objManageAffBAL.UpdateManageAffEntityNames(entitytype, table);
              //  objHospitalEmpanelmentBAL.InsertEmpanelmentEntityAffiliation(hospcode, tpacode, entitytype);
                SendEmailToUsersNewUserId(objPowerEntityViewBO.Userid, objPowerEntityViewBO.userrole);
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    private void SendEmailToUsersNewUserId(string strUserId, string userrole)
    {
        string to = LblMDEmail.Text.Trim();
        if (to.Length > 3)
        {
            string subject = "";
            string message = "";
            string entityname = "";
            string passmsg = "";
            string userRole = Convert.ToString(Session["userRole"]);
            if (userRole.Contains("Admin"))
            {
                entityname = LblEntityName.Text.Trim();
            }
            //Session.Add("msg", BO.USERNAME + " as " + BO.USERROLE.ToString() + " In " + BO.ENTITYTYPE + " Has been Created");
            subject = "Your User Id for " + LblProviderType.Text + " has been created";
            passmsg = "\n\t\tPassword: hsprint";


            string cc = "";
            string Role = "";
            message = "\n\t\tUser Id: " + strUserId + passmsg +
            "\n\t\tEntity: " + LblProviderType.Text +
            "\n\t\tRole: " + userrole +
            "\n\n\n-------------------------------------------------------------------------------------------------------------------------------------------------------------------\n" +
            "POWERED BY  www.remedinet.com .\n\n\n" +
            "DISCLAIMER: The information in this message is confidential and may be legally privileged. It is intended solely for the addressee. Access to this message by anyone else is unauthorized. If you are not the intended recipient, any disclosure, copying, or distribution of the message, or any action or omission taken by you in reliance on it, is prohibited and may be unlawful. Please immediately contact the sender if you have received this message in error. The organization is not responsible for any damage caused by a virus or alteration of the e-mail by a third  party or otherwise .The contents of this message may not necessarily represent the views or policies of Remedinet Technologies Private Limited. Thank you: Remedinet Technologies Private Limited.";
            //new HelperBAL().EmailGenerator(to, cc, subject, message);
            new HelperBAL().EmailGenerator_Platform(to, subject, message, "Empanelment");
            
        }

    }
    #endregion
}
