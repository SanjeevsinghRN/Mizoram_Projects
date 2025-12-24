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
using System.IO;

public partial class LabSync_HospitalEmpanelmentReqPrint : System.Web.UI.Page
{
    #region PRIVATE FIELDS

    HospitalEmpanelmentBAL objHospitalEmpanelmentBAL = null;
    HelperBAL objHelperBAL = null;
    PreauthClaimsBAL objPreAuthClaims = new PreauthClaimsBAL();
    BanksBAL objBanksBAL = null;
    string defaultlogo = "../images_hcon/tamilnadu5.gif";
    string defaultStyle = "../stylesync.css";
    int w0 = 150;
    UploadLogoStyleBAL objUploadLogo = new UploadLogoStyleBAL();

    #endregion

    #region PRIVATE METHODS
 
    private void displayAccreditationhistoryGV(string Reffno, string Hid,string entitytype,string entitycode )
    {
        DataTable dt = null;
        objHospitalEmpanelmentBAL = new HospitalEmpanelmentBAL();
        try
        {
            string cachkey = "EmpanelAccreditationhistory_" + Reffno + "_" + Hid;
            dt = new DataTable();
            //if (Cache[cachkey] == null)
            //{
            objHospitalEmpanelmentBAL.displayAccreditationhistoryGV(Reffno, Hid, entitytype, entitycode);
            //}
            dt = (DataTable)Cache[cachkey];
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
        objHospitalEmpanelmentBAL = new HospitalEmpanelmentBAL();
        try
        {
            dt = new DataTable();
            dt = objHospitalEmpanelmentBAL.DisplayRequestTextFields(reffno, Hid);
            if (dt.Rows.Count > 0)
            {
                DataRow EmpRequestInfo = dt.Rows[0];
                LblRfno.Text = reffno;
                txtPayerName.Text = EmpRequestInfo["PAYER_ENTITYNAME"].ToString();
                TxtPayerScheme.Text = EmpRequestInfo["PAYER_SCHEME"].ToString();
                TxtEntityname.Text = EmpRequestInfo["provider_entity_name"].ToString();
                DdlProvOwnership.Text = EmpRequestInfo["provider_ownership"].ToString();
                DdlHospitalNew.Text = EmpRequestInfo["IS_PROVIDER_NEW1"].ToString();
                DdlHospitaltype.Text = EmpRequestInfo["PROVIDER_TYPE"].ToString();
                TxtAddress.Text = EmpRequestInfo["ADDRESS"].ToString();
                TxtCity.Text = EmpRequestInfo["CITY"].ToString();
                TxtDistrict.Text = EmpRequestInfo["DISTRICT"].ToString();
                Txtpincode.Text = EmpRequestInfo["PINCODE"].ToString();
                TxtLandmark.Text = EmpRequestInfo["LANDMARK"].ToString();
                Txtstate.Text = EmpRequestInfo["STATE"].ToString();
                Txtcountry.Text = EmpRequestInfo["COUNTRY"].ToString();
                TxtEntityphone.Text = EmpRequestInfo["TELEPHONE"].ToString();
                TxtEntitymobile.Text = EmpRequestInfo["MOBILE"].ToString();
                TxtEntityfax.Text = EmpRequestInfo["FAX"].ToString();
                TxtEntityemail.Text = EmpRequestInfo["EMAIL"].ToString();
                TxtAltContactno.Text = EmpRequestInfo["ALTERNATE_CONTACT_NO"].ToString();
                TxtAltEmail.Text = EmpRequestInfo["ALTERNATE_EMAIL"].ToString();
                TxtAltAddress.Text = EmpRequestInfo["ALTERNATE_COM_ADDRESS"].ToString();
                TxtWeb.Text = EmpRequestInfo["WEB_ADDRESS"].ToString();
                TxtMDName.Text = EmpRequestInfo["MD_NAME"].ToString();
                TxtMobileMD.Text = EmpRequestInfo["MD_MOBILE"].ToString();
                TxtMDEmail.Text = EmpRequestInfo["MD_EMAIL"].ToString();
                TxtMDFax.Text = EmpRequestInfo["MD_FAX"].ToString();
                TxtHospRegNo.Text = EmpRequestInfo["REGISTRATION_NO"].ToString();
                TxtRegDate.Text = EmpRequestInfo["REGISTRATION_DATE1"].ToString();
                TxtRegExpiryDate.Text = EmpRequestInfo["EXPIRY_DATE1"].ToString();
                FileRegDoc.Text = EmpRequestInfo["REGISTRATION_DOC"].ToString();
                FileDeclarationForm.Text = EmpRequestInfo["DECLERATION_FORM"].ToString();
                FileHospitalPhoto.Text = EmpRequestInfo["HOSPITAL_PHOTO"].ToString();

                //TAX & PAN Card Details
                DdlPanType.Text = EmpRequestInfo["PAN_TYPE"].ToString();
                TxtPan.Text = EmpRequestInfo["PAN_NO"].ToString();
                TxtTan.Text = EmpRequestInfo["TAN_NO"].ToString();
                TxtServiceNo.Text = EmpRequestInfo["SERVICE_TAX_REG_NO"].ToString();
                TxtNamePAN.Text = EmpRequestInfo["NAME_ON_PAN_CARD"].ToString();
                TxtFather.Text = EmpRequestInfo["FATHER_PROMOTER_NAME"].ToString();
                TxtDob1.Text = EmpRequestInfo["DATE_OF_INCORPORATION1"].ToString();


                File1.Text = EmpRequestInfo["SCANNED_FILE"].ToString();
                RdTaxExempt.Text = EmpRequestInfo["TAX_EXEMPT"].ToString();
                TxtTDS.Text = EmpRequestInfo["TDS_PERCENT"].ToString();
                txtFromDate.Text = EmpRequestInfo["EXEMPT_FROM_DATE1"].ToString();
                txtToDate.Text = EmpRequestInfo["EXEMPT_TO_DATE1"].ToString();
                TxtRemExempt.Text = EmpRequestInfo["TAX_EXEMPT_REASON"].ToString();
                TxtSTFrom.Text = EmpRequestInfo["SERVICE_TAX_REG_FROM1"].ToString();
                TxtSTTo.Text = EmpRequestInfo["SERVICE_TAX_REG_TO1"].ToString();
                FileTaxExempt.Text = EmpRequestInfo["TAX_EXEMPT_CERT"].ToString();
                FileTAN.Text = EmpRequestInfo["TAN_CERTIFICATE"].ToString();
                FileServiceTax.Text = EmpRequestInfo["SERVICE_TAX_CERT"].ToString();

                //Provider Bank A/C Details
                DdlBank1.Text = EmpRequestInfo["PROVIDER_BANK"].ToString();
                TxtBankBranch.Text = EmpRequestInfo["PROVIDER_BANK_BRANCH"].ToString();
                TxtIFSC1.Text = EmpRequestInfo["PROVIDER_IFSC_CODE"].ToString();
                DdlAccType1.Text = EmpRequestInfo["PROVIDER_ACCOUNT_TYPE"].ToString();
                TxtAccNo.Text = EmpRequestInfo["PROVIDER_ACCOUNT_NO"].ToString();
                TxtBeneHospital.Text = EmpRequestInfo["PROVIDER_BEN_NAME"].ToString();

                //General Infrastructure
                TxtTotalBedNo.Text = EmpRequestInfo["PROVIDER_BED_STRENGTH"].ToString();
                txtGenbedstotal.Text = EmpRequestInfo["GENERAL_WARD_BEDS"].ToString();
                txtbedsmale.Text = EmpRequestInfo["NO_OF_BEDS_MALE"].ToString();
                txtbedsfemale.Text = EmpRequestInfo["NO_OF_BEDS_FEMALE"].ToString();

                //THEATRES  Infrastructure
                TxtGenOTNo.Text = EmpRequestInfo["GENERAL_WARD_THEATRES_NO"].ToString();
                TxtICUbeds.Text = EmpRequestInfo["ICU_FACILITY_NO_BEDS"].ToString();
                TxtPostOpBeds.Text = EmpRequestInfo["POST_OP_FACILITY_NO_BEDS"].ToString();
                TxtStepDownBeds.Text = EmpRequestInfo["STEP_DOWN_FACILITY_NO_BEDS"].ToString();

                //Diagnostic facilities available: (in house)
                TxtBasicDiag.Text = EmpRequestInfo["BASIC_DIAGNOSTIC_DETAILS"].ToString();
                FilePathology.Text = EmpRequestInfo["PATHOLOGY_BIOCHEMISTRY"].ToString();
                FileECG.Text = EmpRequestInfo["ECG"].ToString();
                FileXRay.Text = EmpRequestInfo["XRAY"].ToString();
                rbadvdiag.Text = EmpRequestInfo["ADVANCED_DIAG_FACILITY_AVAIL"].ToString();
                TxtAdvancedDiagnosticDetails.Text = EmpRequestInfo["ADVANCED_DIAG_FACILITY_DETAIL"].ToString();
                FileAdvanceDiagDoc.Text = EmpRequestInfo["ADVANCED_DIAG_FACILITY_DOC"].ToString();
                TxtTieUpFacilityName.Text = EmpRequestInfo["TIEDUP_FACILITY"].ToString();
                TxtTieUpFacilityDistance.Text = EmpRequestInfo["DIST_OF_TIEDUP_FACILITY"].ToString();
                FileTieUpMoU.Text = EmpRequestInfo["MOU_DOCUMENT"].ToString();

                //Anesthetist Details 
                rbanesthetist.Text = EmpRequestInfo["ROUND_CLOCK_ANES_FAC_AVAIL"].ToString();
                TxtAnesthetists.Text = EmpRequestInfo["ANESTHETIST"].ToString();
                TxtAnesthMobile.Text = EmpRequestInfo["ANESTH_MOBILE"].ToString();
                TxtAnesthEmail.Text = EmpRequestInfo["ANESTH_EMAIL"].ToString();
                TxtAnesthRegNo.Text = EmpRequestInfo["ANESTH_REGISTRATION_NO"].ToString();
                TxtAnesthEdu.Text = EmpRequestInfo["ANESTH_QUALIFICATION"].ToString();
                TxtAnesthUniv.Text = EmpRequestInfo["ANESTH_COLLEGE_UNIVERSITY"].ToString();
                TxtAnesthExperience.Text = EmpRequestInfo["ANESTH_YEARS_OF_EXP"].ToString();

                TxtCasesOP1.Text = EmpRequestInfo["OUT_PATIENTS_CASES_CURR_YEAR"].ToString();
                TxtCasesOP2.Text = EmpRequestInfo["OUT_PATIENTS_CASES_PREV_YEAR"].ToString();
                TxtCasesOP3.Text = EmpRequestInfo["OUT_PATIENTS_CASES_TWO_YEARS_PAST"].ToString();
                TxtCasesIP1.Text = EmpRequestInfo["IN_PATIENTS_CASES_CURR_YEAR"].ToString();
                TxtCasesIP2.Text = EmpRequestInfo["IN_PATIENTS_CASES_PREV_YEAR"].ToString();
                TxtCasesIP3.Text = EmpRequestInfo["IN_PATIENTS_CASES_TWO_YEARS_PAST"].ToString();

                TxtFutureExpansionPlan.Text = EmpRequestInfo["FUTURE_EXPANSION_PLANS"].ToString();
                DdlApplicantDepartment.Text = EmpRequestInfo["APPLICANT_DEPARTMENT"].ToString();
                TxtApplicantName.Text = EmpRequestInfo["APPLICANT_NAME"].ToString();
                TxtApplicantJobRole.Text = EmpRequestInfo["APPLICANT_JOB_ROLE"].ToString();
                TxtApplicantEmail.Text = EmpRequestInfo["APPLICANT_EMAIL_ID"].ToString();
                TxtApplicantTelephone.Text = EmpRequestInfo["APPLICANT_TELEPHONE_NO"].ToString();
                TxtApplicantFax.Text = EmpRequestInfo["APPLICANT_FAX_NO"].ToString();
                TxtApplicantMobile.Text = EmpRequestInfo["APPLICANT_MOBILE_NO"].ToString();

               
            }
        }
        finally
        {
            objHospitalEmpanelmentBAL = null;
            if (dt!=null)
            {
                dt.Dispose();
            }
            
        }
    }

    private void DisplayFunctionaryGV(string reffno, string Hid, string entitytype,string entitycode )
    {
        DataTable dt = null;
        objHospitalEmpanelmentBAL = new HospitalEmpanelmentBAL();
        try
        {
            dt = new DataTable();
            string cachkey = "EmpanelFunctionary_" + reffno + "_" + Hid;
            //if (Cache[cachkey] == null)
            //{
                objHospitalEmpanelmentBAL.DisplayFunctionaryGV(reffno, Hid,entitytype,entitycode);
            //}
            dt = (DataTable)Cache[cachkey];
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

    private void DisplaySpecialityInfraDetailsGV(string reffno, string Hid)
    {
        DataTable dt = null;
        objHospitalEmpanelmentBAL = new HospitalEmpanelmentBAL();
        try
        {
            dt = new DataTable();
            string cachkey = "EmpanelSpecialityInfraDetails_" + reffno + "_" + Hid;
            //if (Cache[cachkey] == null)
            //{
                objHospitalEmpanelmentBAL.DisplaySpecialityInfraDetailsGV(reffno, Hid);
            //}
            dt = (DataTable)Cache[cachkey];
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

    private void DisplaycategoryBedInfraDetailsGV(string reffno, string Hid, string entitytype, string entitycode)
    {
        DataTable dt = null;
        objHospitalEmpanelmentBAL = new HospitalEmpanelmentBAL();
        try
        {
            dt = new DataTable();
            string cachkey = "EmpanelcategoryBedInfraDetails_" + reffno + "_" + Hid;
            //if (Cache[cachkey] == null)
            //{
            objHospitalEmpanelmentBAL.DisplaycategoryBedInfraDetailsGV(reffno, Hid, entitytype, entitycode);
            //}
            dt = (DataTable)Cache[cachkey];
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

    private void DisplayCriticalFacilitiesDetailsGV(string reffno, string Hid, string entitytype,string entitycode)
    {
        DataTable dt = null;
        objHospitalEmpanelmentBAL = new HospitalEmpanelmentBAL();
        try
        {
            dt = new DataTable();
            string cachkey = "EmpanelCriticalFacilities_" + reffno + "_" + Hid;
            //if (Cache[cachkey] == null)
            //{
            objHospitalEmpanelmentBAL.DisplayCriticalFacilitiesDetailsGV(reffno, Hid, entitytype, entitycode);
            //}
            dt = (DataTable)Cache[cachkey];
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

    private void DisplayEquipmentDetailsGV(string reffno, string Hid, string entitytype,string entitycode)
    {
        DataTable dt = null;
        objHospitalEmpanelmentBAL = new HospitalEmpanelmentBAL();
        try
        {
            dt = new DataTable();
            string cachkey = "EmpanelEquipmentDetails_" + reffno + "_" + Hid;
            //if (Cache[cachkey] == null)
            //{
            objHospitalEmpanelmentBAL.DisplayEquipmentDetailsGV(reffno, Hid, entitytype, entitycode);
            //}
            dt = (DataTable)Cache[cachkey];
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

    private void DisplaySpecialityPerformanceGV(string reffno, string Hid)
    {
        DataTable dt = null;
        objHospitalEmpanelmentBAL = new HospitalEmpanelmentBAL();
        try
        {
            dt = new DataTable();
            string cachkey = "EmpanelSpecialityPerformance_" + reffno + "_" + Hid;
            if (Cache[cachkey] == null)
            {
                objHospitalEmpanelmentBAL.DisplaySpecialityPerformanceGV(reffno, Hid);
            }
            dt = (DataTable)Cache[cachkey];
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

    private void DisplaySpecialistsDetailsGV(string reffno, string Hid)
    {
        DataTable dt = null;
        objHospitalEmpanelmentBAL = new HospitalEmpanelmentBAL();
        try
        {
            dt = new DataTable();
            string cachkey = "EmpanelSpecialistsDetails_" + reffno + "_" + Hid;
            if (Cache[cachkey] == null)
            {
                objHospitalEmpanelmentBAL.DisplaySpecialistsDetailsGV(reffno, Hid);
            }
            dt = (DataTable)Cache[cachkey];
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

    private void DisplayOtherStaffDetailsGV(string reffno, string Hid)
    {
        DataTable dt = null;
        objHospitalEmpanelmentBAL = new HospitalEmpanelmentBAL();
        try
        {
            dt = new DataTable();
            string cachkey = "EmpanelOtherStaffDetails_" + reffno + "_" + Hid;
            if (Cache[cachkey] == null)
            {
                objHospitalEmpanelmentBAL.DisplayOtherStaffDetailsGV(reffno, Hid);
            }
            dt = (DataTable)Cache[cachkey];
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
    #endregion

    #region EVENT METHODS

    protected void Page_Load(object sender, EventArgs e)
    {
        objHelperBAL = new HelperBAL();
        objBanksBAL = new BanksBAL();
        objHospitalEmpanelmentBAL=new HospitalEmpanelmentBAL();
        string payer = string.Empty;
        string payerScheme = string.Empty;
        string strRefno = string.Empty;
        string strHid = string.Empty;
        string entitytype= string.Empty;
        DataTable dt=null;

        if (!IsPostBack)
        {
           
            if (Request.QueryString["refno"] != null)
            {
                strRefno = Convert.ToString(Request.QueryString["refno"]);
            }
            if (Request.QueryString["hid"] != null)
            {
                strHid = Convert.ToString(Request.QueryString["hid"]);
            }
            if (Request.QueryString["entitytype"] != null)
            {
                entitytype = Convert.ToString(Request.QueryString["entitytype"]);
            }
            ViewState["REFNO"] = strRefno;
            ViewState["HID"] = strHid;
            

            //ViewState["BANKNAME"] = "";
            //ViewState["Functionary"] = "";
            //ViewState["Speciality"] = "";

            //if (Request.QueryString["payer"] != null)
            //{
            //    payer = Request.QueryString["payer"];
            //    txtPayerName.Text = payer;
            //    txtPayerName.Enabled = false;
            //    if (Request.QueryString["payerScheme"] != null)
            //    {
            //        payerScheme = Request.QueryString["payerScheme"];
            //        TxtPayerScheme.Text = payerScheme;
            //        TxtPayerScheme.Enabled = false;
            //    }
            //    else
            //    {
            //        TxtPayerScheme.Enabled = false;
            //    }
            //}
            //else
            //{
            //    txtPayerName.Enabled = true;
            //}

            //if (Request.QueryString["refno"] != null)
            //{
            //    ViewState["REFNO"] = Request.QueryString["refno"].ToString();
            //    if (Request.QueryString["HID"] != null)
            //    {
            //        ViewState["HID"] = Request.QueryString["HID"].ToString(); ;
            //    }
            //    else
            //    {
            //        ViewState["HID"] = 0;
            //    }

            //}

            string Reffno = Convert.ToString(ViewState["REFNO"]);
            string hid = Convert.ToString(ViewState["HID"]);
            dt = objHospitalEmpanelmentBAL.SelectPayerProviderCode1(Reffno);
            string payercode="";
            if (dt.Rows.Count > 0)
            {
                payercode = dt.Rows[0]["Payer_code"].ToString();
                
            }
            


            displayAccreditationhistoryGV(Reffno, hid, entitytype, payercode);
            DisplayRequestTextFields(Reffno, hid);
            DisplayFunctionaryGV(Reffno, hid, entitytype, payercode);
            DisplaySpecialityInfraDetailsGV(Reffno, hid);
            DisplaycategoryBedInfraDetailsGV(Reffno, hid, entitytype, payercode);
            DisplayCriticalFacilitiesDetailsGV(Reffno, hid, entitytype, payercode);
            DisplayEquipmentDetailsGV(Reffno, hid, entitytype, payercode);
            DisplaySpecialistsDetailsGV(Reffno, hid);
            DisplayOtherStaffDetailsGV(Reffno, hid);
            NewEntityBAL objnewentityBAL = new NewEntityBAL();
            PowerEntityViewBO objPowerEntityViewBO = new PowerEntityViewBO();
            string etype="T";
            objPowerEntityViewBO = objnewentityBAL.RetrivePowerEntity(payercode, etype);
            lblPayerName.Text = objPowerEntityViewBO.ENTITYNAME.ToString().Trim();
            LblPayerAddress.Text = objPowerEntityViewBO.ADDRESS.ToString().Trim();
            LblCityStatePin.Text = objPowerEntityViewBO.CITY.ToString().Trim() + ',' + objPowerEntityViewBO.STATE.ToString().Trim() + ',' + objPowerEntityViewBO.PINCODE.ToString().Trim();
            #region LOGO
            if (Session["logo"] == null)
            {
                objUploadLogo.GetEntityLogoAndStyle(payercode);
            }

            if (Session["logo"].ToString().Length > 3)
            {
                string imageloc = Server.MapPath("~/images_hcon") + "/" + Session["logo"].ToString();
                if (File.Exists(imageloc))
                {
                    payerlogo.Src = "../images_hcon/" + Session["logo"].ToString();
                    System.Drawing.Image Image1 = System.Drawing.Image.FromFile(imageloc);

                    double h1 = Image1.PhysicalDimension.Height;
                    double w1 = Image1.PhysicalDimension.Width;

                    double ratio = h1 / w1;

                    if (w1 > w0)
                    {
                        w1 = w0;
                        h1 = ratio * w0;
                    }
                    if (h1 > w0)
                    {
                        h1 = w0;
                        w1 = 1 / ratio * w0;
                    }

                    payerlogo.Width = Convert.ToInt32(w1);
                    payerlogo.Height = Convert.ToInt32(h1);
                }
                else
                {
                    payerlogo.Src = defaultlogo;
                }

            }
            else
            {
                payerlogo.Src = defaultlogo;
            }

            if (Session["style"].ToString().Length > 3)
            {
                if (File.Exists(Server.MapPath("~/") + Session["style"].ToString()))
                {
                    hConStyle.Href = "../" + Session["style"].ToString();
                }
                else
                {
                    hConStyle.Href = defaultStyle;
                }
            }
            else
            {
                hConStyle.Href = defaultStyle;
            }
            #endregion
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.print();", true);

        }
    }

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

    protected void GridAff_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        string userrole = Convert.ToString(Session["userRole"]);
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {

                if (e.Row.Cells[2].Text.Equals("True"))
                {
                    e.Row.Cells[2].Text = "Y";
                }
                else
                {
                    e.Row.Cells[2].Text = "N";
                }

                if (e.Row.Cells[3].Text.Equals("True"))
                {
                    e.Row.Cells[3].Text = "Y";
                }
                else
                {
                    e.Row.Cells[3].Text = "N";
                }

                if (e.Row.Cells[4].Text.Equals("True"))
                {
                    e.Row.Cells[4].Text = "Y";
                }
                else
                {
                    e.Row.Cells[4].Text = "N";
                }

                if (e.Row.Cells[5].Text.Equals("True"))
                {
                    e.Row.Cells[5].Text = "Y";
                }
                else
                {
                    e.Row.Cells[5].Text = "N";
                }

                if (e.Row.Cells[6].Text.Equals("True"))
                {
                    e.Row.Cells[6].Text = "Y";
                }
                else
                {
                    e.Row.Cells[6].Text = "N";
                }
            }
            if (userrole.Contains("Power User") || userrole.Contains("Super") || userrole.Contains("Admin") || userrole.Contains("Empanel"))
            {
                foreach (GridViewRow gvr in GridAff.Rows)
                {
                    ((CheckBox)gvr.FindControl("chkSelect1")).Enabled = false;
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

    protected void LBDownloadRegDoc_Click(object sender, EventArgs e)
    {
        try
        {
            string filename = FileRegDoc.Text.ToString();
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
            string filename = FileDeclarationForm.Text.ToString();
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
            string filename = FileHospitalPhoto.Text.ToString();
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
            string filename = File1.Text.ToString();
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
            string filename = FileTaxExempt.Text.ToString();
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
            string filename = FileTAN.Text.ToString();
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
            string filename = FileServiceTax.Text.ToString();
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
            string filename = FilePathology.Text.ToString();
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
            string filename = FileECG.Text.ToString();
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
            string filename = FileXRay.Text.ToString();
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
            string filename = FileAdvanceDiagDoc.Text.ToString();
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
            string filename = FileTieUpMoU.Text.ToString();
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

    #endregion

    protected void GVcategoryDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        CheckBox ckbx = e.Row.FindControl("chkValidator") as CheckBox;
        CheckBox ckbx1 = e.Row.FindControl("chkApprover") as CheckBox;
        string validator = string.Empty;
        string approver = string.Empty;

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            validator = ckbx.ToolTip.ToString();
            approver = ckbx1.ToolTip.ToString();

            if (validator.Equals("1"))
            {
                ckbx.Checked = true;
            }
            if (approver.Equals("1"))
            {
                ckbx1.Checked = true;
            }
        }
    }
}
