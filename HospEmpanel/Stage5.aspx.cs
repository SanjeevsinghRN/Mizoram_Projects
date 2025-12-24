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
using System.Globalization;
using System.Text;
using RN.CLAIM_MODEL;
using System.Collections.Generic;
using System.IO;

public partial class HospEmpanel_Stage5 : BasePage
{
    #region PRIVATE FIELDS
    //HelperBAL objHelperBAL = new HelperBAL();
    HEM_Model objMedicalInfrastructure = new HEM_Model();

    BanksBAL objBanksBAL = null;
    PackageBAL objPackageBAL = null;
    //HospEmpanelOtherStaffDetailsBO objEmpStaffDetailBO = new HospEmpanelOtherStaffDetailsBO();
    //HospEmpanelSpecialistsDetailBO objEmpanelSpecialistsDetailBO = null;

    string status = string.Empty;
    string userRole = string.Empty;
    int cachexp = 5;
    #endregion


    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["refno"] != null)
                {
                    userRole = Session["userRole"] != null ? Session["userRole"].ToString() : string.Empty;
                    string strRefno = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"].ToString());
                    strRefno = strRefno.Trim('\"').ToString();
                    string strHid = string.Empty;
                    if (objMedicalInfrastructure.CheckBlackList(strRefno) != true)
                    {
                        ViewState["REFNO"] = strRefno;
                        if (Request.QueryString["HID"] != null)
                        {
                            strHid = QueryStringModule.DecryptParam("HID", Request.QueryString["HID"].ToString()); //Request.QueryString["HID"].ToString();
                            strHid = strHid.Trim('\"').ToString();
                        }
                        else
                        {
                            //objHospitalEmpanelmentBAL = new HospitalEmpanelmentBAL();
                            strHid = objMedicalInfrastructure.GetHidwithdraft(strRefno);
                            strHid = strHid.Trim('\"').ToString();
                        }
                        ViewState["HID"] = Convert.ToString(strHid.Trim('\"'));

                        //string cachkey = "EmpanelProviderStatus_" + strRefno + "_" + strHid;
                        //GetCurrentStatus(strRefno, strHid);
                        ////if (Cache[cachkey] == null)
                        ////{
                        ////    GetCurrentStatus(strRefno, strHid);
                        ////}
                        //string strCurrentStatus = (String)Cache[cachkey];
                        //if (!strCurrentStatus.Equals("DRAFT"))
                        //{
                        //    BtnInfraFacilities.Visible = false;
                        //}

                        GetEmpanelmentData(strRefno, strHid);
                        //getCriterion(strRefno, strHid, Convert.ToString(ViewState["PROVIDER_TYPE"]), Convert.ToString(ViewState["PAYER_CODE"]));
                        getCriterion(strRefno, strHid, Convert.ToString(ViewState["PROVIDER_TYPE"]), Convert.ToString(ViewState["PAYER_CODE"]));
                    }
                    else
                    {
                        //divmessage.Attributes.Add("class", "alert alert-danger");
                        //LblInfrafacilities.Text = "Invalid Ref Id.";
                        ShowMessage_DOM("", "", "Invalid Ref Id.", "" );

                    }
                }
                else
                {
                    Response.Redirect(QueryStringModule.Encrypt("Stage1.aspx?payercode=T_18193&payerschemecode=116935"));
                }
            }
        }
        catch (Exception ex)
        {
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
        }
       
    }

    private void GetEmpanelmentData(String strRefId, String strHid)
    {
        DataTable dtTable = null;
        dtTable = new DataTable();
        try
        {

        }
        catch (Exception ex)
        {
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
        }

        dtTable = objMedicalInfrastructure.GetEmpanelmentData(strRefId, strHid);
        if (dtTable.Rows.Count > 0)
        {
            DataRow dr = dtTable.Rows[0];
            refno.InnerText = strRefId;

            ViewState["REFNO"] = Convert.ToString(strRefId);
            ViewState["HID"] = Convert.ToString(strHid);
            ViewState["HOSP_SPECIALITY"] = dr["HOSP_SPECIALITY"].ToString();

            ViewState["PAYER_CODE"] = dr["PAYER_CODE"].ToString();
            ViewState["HOSP_TYPE"] = dr["HOSP_TYPE"].ToString();

            if (dr["PROVIDER_TYPE"].ToString().ToUpper() == "HOSPITAL")
            {
                ViewState["PROVIDER_TYPE"] = "H";
            }
            else if (dr["PROVIDER_TYPE"].ToString().ToUpper() == "DIAGNOSTIC CENTER")
            {
                ViewState["PROVIDER_TYPE"] = "D";
            }
            else if (dr["PROVIDER_TYPE"].ToString().ToUpper() == "AUTISM TREATING CENTER")
            {
                ViewState["PROVIDER_TYPE"] = "A";
            }

            if (ViewState["HOSP_TYPE"].ToString().ToLower() == "medical college hospital")
            {
                ViewState["DESG_TYPE"] = "UMD";
            }
            else
            {
                ViewState["DESG_TYPE"] = "UOD";
            }
             status = dr["CURRENT_STATUS"].ToString().Trim();
            //if (status.Equals("SUBMITTED", StringComparison.OrdinalIgnoreCase))
            // if (status.Equals("SUBMITTED", StringComparison.OrdinalIgnoreCase) || status.Equals("UPGRADE", StringComparison.OrdinalIgnoreCase) || status.Equals("INFO SUBMITTED", StringComparison.OrdinalIgnoreCase))
            if (!string.IsNullOrEmpty(status) && (status != "DRAFT"))
            {
                ControlHelper.DisableControls(Page.Controls);
            }
            if (userRole.Contains("DVC") || userRole.Contains("SVC"))
            {
                ControlHelper.DisableControls(Page.Controls);
            }
        }
    }

    protected void GVAccess_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (!IsCallback)
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    CheckBox chkProc = (CheckBox)e.Row.FindControl("checkAvailable");
                    TextBox txtRemarks = (TextBox)e.Row.FindControl("txtRemarks");
                    FileUpload fbDoc = (FileUpload)e.Row.FindControl("fbDocument1");
                    Button btnUpload = (Button)e.Row.FindControl("btnUpload");

                    if (chkProc.ToolTip.ToString().Equals("1"))
                        chkProc.Checked = true;
                    else
                        chkProc.Checked = false;

                    if (btnUpload != null)
                    {
                        btnUpload.Visible = false;
                    }
                    if (status == "SUBMITTED" || status == "UPGRADE" || status == "INFO SUBMITTED")
                    {
                        if (chkProc != null)
                        {
                            chkProc.Enabled = false;
                            chkProc.CssClass += " disabled-checkbox";
                        }
                        if (txtRemarks != null)
                        {
                            txtRemarks.Enabled = false;
                            txtRemarks.Attributes["style"] = "background-color:#f5f5f5;";
                        }
                        if (fbDoc != null)
                        {
                            fbDoc.Enabled = false;
                            fbDoc.Attributes["style"] = "pointer-events: none; opacity: 0.6; background-color: #eee;";
                            fbDoc.Attributes["onfocus"] = "this.blur();";
                        }
                    }
                }

                // if (userRole.ToUpper() != "HOSPITAL EMPANELMENT OFFICER")
                if (userRole.ToUpper() != "HOSPITAL EMPANELMENT OFFICER" || (!string.IsNullOrEmpty(status) && (status != "DRAFT")))
                {
                    ControlHelper.DisableGridViewControls(GVAccess);
                    ControlHelper.DisableGridViewControls(GVRamp);
                    ControlHelper.DisableGridViewControls(GVLift);
                    ControlHelper.DisableGridViewControls(GV_Maintanance);
                    ControlHelper.DisableGridViewControls(GV_FireSafety);
                    ControlHelper.DisableGridViewControls(GV_Ambulance);
                    ControlHelper.DisableGridViewControls(GV_Imaging);
                    ControlHelper.DisableGridViewControls(GV_Pharmacy);
                    ControlHelper.DisableGridViewControls(GV_Laboratory);
                    ControlHelper.DisableGridViewControls(GV_BMW);
                    ControlHelper.DisableGridViewControls(GV_IMS);


                    ControlHelper.DisableGridViewControls(GV_MRD);
                    ControlHelper.DisableGridViewControls(GV_HIC);
                    ControlHelper.DisableGridViewControls(GV_Operating_Theatre);
                    ControlHelper.DisableGridViewControls(GV_Ward);
                    ControlHelper.DisableGridViewControls(GV_BloodBank);
                    ControlHelper.DisableGridViewControls(GV_Certificates);
                    ControlHelper.DisableGridViewControls(GV_Toilet);
                    ControlHelper.DisableGridViewControls(GV_Water);


                    ControlHelper.DisableGridViewControls(GV_HR);
                    ControlHelper.DisableGridViewControls(GV_NursingStaff);
                    ControlHelper.DisableGridViewControls(GV_LaboratoryC);
                    ControlHelper.DisableGridViewControls(GV_MaintananceC);
                    ControlHelper.DisableGridViewControls(GV_Radiology);
                    ControlHelper.DisableGridViewControls(GV_ICU);
                    ControlHelper.DisableGridViewControls(GV_Accident);
                }

            }
        }
        catch (HttpException ex)
        {
            ShowMessage_DOM("", "", "", "There seems to be network exception. Please inform the IT team.");
        }
        catch (Exception ex)
        {
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
        }
    }


    private void getCriterion(string REFNO, string HID, string entitytype, string entitycode)
    {
        DataTable dtTable = null;
        try
        {
            if (entitytype == "A")
            {
                tr_Criteria_Speciality.Visible = false;
            }
            else
            {
                tr_Criteria_Speciality.Visible = true;
                entitytype = "H";
            }


            //Autism
            dtTable = new DataTable();
            //dtTable = objHospitalEmpanelmentBAL.GetCriterion(REFNO, HID, entitytype, entitycode, "EAC");
            dtTable = objMedicalInfrastructure.getCriterion(REFNO, HID, entitytype, entitycode, "EAC");
            GV_Certificates.DataSource = dtTable;
            GV_Certificates.DataBind();

            dtTable = new DataTable();
            //dtTable = objHospitalEmpanelmentBAL.getCriterion(REFNO, HID, entitytype, entitycode, "ETI");
            dtTable = objMedicalInfrastructure.getCriterion(REFNO, HID, entitytype, entitycode, "ETI");
            GV_Toilet.DataSource = dtTable;
            GV_Toilet.DataBind();

            dtTable = new DataTable();
            //dtTable = objHospitalEmpanelmentBAL.getCriterion(REFNO, HID, entitytype, entitycode, "EWA");
            dtTable = objMedicalInfrastructure.getCriterion(REFNO, HID, entitytype, entitycode, "EWA");
            GV_Water.DataSource = dtTable;
            GV_Water.DataBind();

            dtTable = new DataTable();
            //dtTable = objHospitalEmpanelmentBAL.getCriterion(REFNO, HID, entitytype, entitycode, "EAS");
            dtTable = objMedicalInfrastructure.getCriterion(REFNO, HID, entitytype, entitycode, "EAS");
            GVAccess.DataSource = dtTable;
            GVAccess.DataBind();

            dtTable = new DataTable();
            //dtTable = objHospitalEmpanelmentBAL.getCriterion(REFNO, HID, entitytype, entitycode, "ERP");
            dtTable = objMedicalInfrastructure.getCriterion(REFNO, HID, entitytype, entitycode, "ERP");
            GVRamp.DataSource = dtTable;
            GVRamp.DataBind();

            dtTable = new DataTable();
            //dtTable = objHospitalEmpanelmentBAL.getCriterion(REFNO, HID, entitytype, entitycode, "ELT");
            dtTable = objMedicalInfrastructure.getCriterion(REFNO, HID, entitytype, entitycode, "ELT");
            GVLift.DataSource = dtTable;
            GVLift.DataBind();

            dtTable = new DataTable();
            //dtTable = objHospitalEmpanelmentBAL.getCriterion(REFNO, HID, entitytype, entitycode, "EMN");
            dtTable = objMedicalInfrastructure.getCriterion(REFNO, HID, entitytype, entitycode, "EMN");
            GV_Maintanance.DataSource = dtTable;
            GV_Maintanance.DataBind();

            dtTable = new DataTable();
            //dtTable = objHospitalEmpanelmentBAL.getCriterion(REFNO, HID, entitytype, entitycode, "EFS");
            dtTable = objMedicalInfrastructure.getCriterion(REFNO, HID, entitytype, entitycode, "EFS");
            GV_FireSafety.DataSource = dtTable;
            GV_FireSafety.DataBind();

            dtTable = new DataTable();
            //dtTable = objHospitalEmpanelmentBAL.getCriterion(REFNO, HID, entitytype, entitycode, "EIM");
            dtTable = objMedicalInfrastructure.getCriterion(REFNO, HID, entitytype, entitycode, "EIM");
            GV_IMS.DataSource = dtTable;
            GV_IMS.DataBind();

            dtTable = new DataTable();
            //dtTable = objHospitalEmpanelmentBAL.getCriterion(REFNO, HID, entitytype, entitycode, "EBM");
            dtTable = objMedicalInfrastructure.getCriterion(REFNO, HID, entitytype, entitycode, "EBM");
            GV_BMW.DataSource = dtTable;
            GV_BMW.DataBind();

            dtTable = new DataTable();
            //dtTable = objHospitalEmpanelmentBAL.getCriterion(REFNO, HID, entitytype, entitycode, "ELA");
            dtTable = objMedicalInfrastructure.getCriterion(REFNO, HID, entitytype, entitycode, "ELA");

            GV_Laboratory.DataSource = dtTable;
            GV_Laboratory.DataBind();

            dtTable = new DataTable();
            //dtTable = objHospitalEmpanelmentBAL.getCriterion(REFNO, HID, entitytype, entitycode, "EIG");
            dtTable = objMedicalInfrastructure.getCriterion(REFNO, HID, entitytype, entitycode, "EIG");
            GV_Imaging.DataSource = dtTable;
            GV_Imaging.DataBind();

            dtTable = new DataTable();
            //dtTable = objHospitalEmpanelmentBAL.getCriterion(REFNO, HID, entitytype, entitycode, "EPH");
            dtTable = objMedicalInfrastructure.getCriterion(REFNO, HID, entitytype, entitycode, "EPH");
            GV_Pharmacy.DataSource = dtTable;
            GV_Pharmacy.DataBind();

            dtTable = new DataTable();
            //dtTable = objHospitalEmpanelmentBAL.getCriterion(REFNO, HID, entitytype, entitycode, "EAM");
            dtTable = objMedicalInfrastructure.getCriterion(REFNO, HID, entitytype, entitycode, "EAM");
            GV_Ambulance.DataSource = dtTable;
            GV_Ambulance.DataBind();

            dtTable = new DataTable();
            //dtTable = objHospitalEmpanelmentBAL.getCriterion(REFNO, HID, entitytype, entitycode, "MRD");
            dtTable = objMedicalInfrastructure.getCriterion(REFNO, HID, entitytype, entitycode, "MRD");
            GV_MRD.DataSource = dtTable;
            GV_MRD.DataBind();

            dtTable = new DataTable();
            //dtTable = objHospitalEmpanelmentBAL.getCriterion(REFNO, HID, entitytype, entitycode, "HIC");
            dtTable = objMedicalInfrastructure.getCriterion(REFNO, HID, entitytype, entitycode, "HIC");
            GV_HIC.DataSource = dtTable;
            GV_HIC.DataBind();

            dtTable = new DataTable();
            //dtTable = objHospitalEmpanelmentBAL.getCriterion(REFNO, HID, entitytype, entitycode, "EOT");
            dtTable = objMedicalInfrastructure.getCriterion(REFNO, HID, entitytype, entitycode, "EOT");
            GV_Operating_Theatre.DataSource = dtTable;
            GV_Operating_Theatre.DataBind();

            dtTable = new DataTable();
            //dtTable = objHospitalEmpanelmentBAL.getCriterion(REFNO, HID, entitytype, entitycode, "EWD");
            dtTable = objMedicalInfrastructure.getCriterion(REFNO, HID, entitytype, entitycode, "EWD");
            GV_Ward.DataSource = dtTable;
            GV_Ward.DataBind();

            dtTable = new DataTable();
            //dtTable = objHospitalEmpanelmentBAL.getCriterion(REFNO, HID, entitytype, entitycode, "EBB");
            dtTable = objMedicalInfrastructure.getCriterion(REFNO, HID, entitytype, entitycode, "EBB");
            GV_BloodBank.DataSource = dtTable;
            GV_BloodBank.DataBind();

            //Common for all specialities
            dtTable = new DataTable();
            //dtTable = objHospitalEmpanelmentBAL.getCriterion(REFNO, HID, entitytype, entitycode, "CHR");
            dtTable = objMedicalInfrastructure.getCriterion(REFNO, HID, entitytype, entitycode, "CHR");
            GV_HR.DataSource = dtTable;
            GV_HR.DataBind();

            dtTable = new DataTable();
            //dtTable = objHospitalEmpanelmentBAL.getCriterion(REFNO, HID, entitytype, entitycode, "CNS");
            dtTable = objMedicalInfrastructure.getCriterion(REFNO, HID, entitytype, entitycode, "CNS");
            GV_NursingStaff.DataSource = dtTable;
            GV_NursingStaff.DataBind();

            dtTable = new DataTable();
            //dtTable = objHospitalEmpanelmentBAL.getCriterion(REFNO, HID, entitytype, entitycode, "CLA");
            dtTable = objMedicalInfrastructure.getCriterion(REFNO, HID, entitytype, entitycode, "CLA");
            GV_LaboratoryC.DataSource = dtTable;
            GV_LaboratoryC.DataBind();

            dtTable = new DataTable();
            // dtTable = objHospitalEmpanelmentBAL.getCriterion(REFNO, HID, entitytype, entitycode, "CMA");
            dtTable = objMedicalInfrastructure.getCriterion(REFNO, HID, entitytype, entitycode, "CMA");
            GV_MaintananceC.DataSource = dtTable;
            GV_MaintananceC.DataBind();

            dtTable = new DataTable();
            //dtTable = objHospitalEmpanelmentBAL.getCriterion(REFNO, HID, entitytype, entitycode, "CRA");
            dtTable = objMedicalInfrastructure.getCriterion(REFNO, HID, entitytype, entitycode, "CRA");
            GV_Radiology.DataSource = dtTable;
            GV_Radiology.DataBind();

            dtTable = new DataTable();
            //dtTable = objHospitalEmpanelmentBAL.getCriterion(REFNO, HID, entitytype, entitycode, "CIC");
            dtTable = objMedicalInfrastructure.getCriterion(REFNO, HID, entitytype, entitycode, "CIC");
            GV_ICU.DataSource = dtTable;
            GV_ICU.DataBind();

            dtTable = new DataTable();
            //dtTable = objHospitalEmpanelmentBAL.getCriterion(REFNO, HID, entitytype, entitycode, "CAC");
            dtTable = objMedicalInfrastructure.getCriterion(REFNO, HID, entitytype, entitycode, "CAC");
            GV_Accident.DataSource = dtTable;
            GV_Accident.DataBind();

        }
        catch (HttpException ex)
        {
            ShowMessage_DOM("", "", "", "There seems to be network exception. Please inform the IT team.");
        }
        catch (Exception ex)
        {
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
        }
        finally
        {
            if (dtTable != null) dtTable.Dispose();
        }
    }

    public void GetCurrentStatus(String strRefId, string strHid)
    {
        try
        {
            objMedicalInfrastructure.GetCurrentStatus(strRefId, strHid);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public Boolean ValidateInfraFacilities()
    {
        string specialCharError = objMedicalInfrastructure.SpecialCharacterErrorMsg();
        Boolean Validate = true;
        try
        {
            if (ViewState["REFNO"] == null || ViewState["REFNO"].ToString().Length < 2)
            {
                //divmessage.Attributes.Add("class", "alert alert-danger");
                ShowMessage_DOM("", "", "Please Insert Hospital Empanelment Request First.", "");
                //LblInfrafacilities.Text = "Please Insert Hospital Empanelment Request First.";
                return false;
            }

            GridView[] gvViews = new GridView[] { GVAccess, GVRamp, GVLift, GV_Maintanance, GV_FireSafety, GV_IMS, GV_BMW, GV_Laboratory, GV_Imaging, GV_Pharmacy, GV_Ambulance, GV_MRD, GV_HIC, GV_Operating_Theatre, GV_Ward, GV_BloodBank, GV_HR, GV_NursingStaff, GV_LaboratoryC, GV_MaintananceC, GV_Radiology, GV_ICU, GV_Accident, GV_Certificates, GV_Toilet, GV_Water };
            string[] gvViewsText = new string[] { "Access", "Ramp", "Lift", "Maintanance", "Fire Safety", "IMS", "BMW", "Laboratory", "Imaging", "Pharmacy", "Ambulance", "MRD", "HIC", "Operating Theatre", "Ward", "BloodBank", "HR", "NursingStaff", "Common Criteria - Laboratory", "Common Criteria - Maintanance", "Radiology", "ICU", "Accident", "Certificates", "Toilet", "Water" };
            for (int i = 0; i < gvViews.Length; i++)
            {
                int gViewsRow = 1;
                foreach (GridViewRow row in gvViews[i].Rows)
                {
                    TextBox TxtRem = ((TextBox)row.FindControl("txtRemarks"));

                    if (TxtRem.Text.Trim().Length > 0)
                    {
                        if (!objMedicalInfrastructure.checkSpecialChar(TxtRem.Text.Trim()))
                        {
                            //divmessage.Attributes.Add("class", "alert alert-danger");
                            ShowMessage_DOM("", "", specialCharError + " in Remarks" + gViewsRow + " " + gvViewsText[i] + ".", "");
                            //LblInfrafacilities.Text = specialCharError + " in Remarks" + gViewsRow + " " + gvViewsText[i] + ".";
                            return false;
                        }
                    }

                    gViewsRow++;
                }
            }

            if (ValidateGridViewFiles("ECRDF", GVAccess) == false)
            {
                return false;
            }
            if (ValidateGridViewFiles("ECRDF", GVRamp) == false)
            {
                return false;
            }
            if (ValidateGridViewFiles("ECRDF", GVLift) == false)
            {
                return false;
            }
            if (ValidateGridViewFiles("ECRDF", GV_Maintanance) == false)
            {
                return false;
            }
            if (ValidateGridViewFiles("ECRDF", GV_FireSafety) == false)
            {
                return false;
            }
            if (ValidateGridViewFiles("ECRDF", GV_IMS) == false)
            {
                return false;
            }
            if (ValidateGridViewFiles("ECRDF", GV_BMW) == false)
            {
                return false;
            }
            if (ValidateGridViewFiles("ECRDF", GV_Laboratory) == false)
            {
                return false;
            }
            if (ValidateGridViewFiles("ECRDF", GV_Imaging) == false)
            {
                return false;
            }
            if (ValidateGridViewFiles("ECRDF", GV_Pharmacy) == false)
            {
                return false;
            }
            if (ValidateGridViewFiles("ECRDF", GV_Ambulance) == false)
            {
                return false;
            }
            if (ValidateGridViewFiles("ECRDF", GV_MRD) == false)
            {
                return false;
            }
            if (ValidateGridViewFiles("ECRDF", GV_HIC) == false)
            {
                return false;
            }
            if (ValidateGridViewFiles("ECRDF", GV_Operating_Theatre) == false)
            {
                return false;
            }
            if (ValidateGridViewFiles("ECRDF", GV_Ward) == false)
            {
                return false;
            }
            if (ValidateGridViewFiles("ECRDF", GV_BloodBank) == false)
            {
                return false;
            }
            if (ValidateGridViewFiles("ECRDF", GV_HR) == false)
            {
                return false;
            }
            if (ValidateGridViewFiles("ECRDF", GV_NursingStaff) == false)
            {
                return false;
            }
            if (ValidateGridViewFiles("ECRDF", GV_LaboratoryC) == false)
            {
                return false;
            }
            if (ValidateGridViewFiles("ECRDF", GV_MaintananceC) == false)
            {
                return false;
            }
            if (ValidateGridViewFiles("ECRDF", GV_Radiology) == false)
            {
                return false;
            }
            if (ValidateGridViewFiles("ECRDF", GV_ICU) == false)
            {
                return false;
            }
            if (ValidateGridViewFiles("ECRDF", GV_Accident) == false)
            {
                return false;
            }
            if (ValidateGridViewFiles("ECRDF", GV_Certificates) == false)
            {
                return false;
            }
            if (ValidateGridViewFiles("ECRDF", GV_Toilet) == false)
            {
                return false;
            }
            if (ValidateGridViewFiles("ECRDF", GV_Water) == false)
            {
                return false;
            }

            //if (ValidateGridViewFiles("ECRAC", GV_Certificates) == false)
            //{
            //    return false;
            //}
            //if (ValidateGridViewFiles("ECRTI", GV_Toilet) == false)
            //{
            //    return false;
            //}
            //if (ValidateGridViewFiles("ECRWA", GV_Water) == false)
            //{
            //    return false;
            //}

        }
        catch (HttpException ex)
        {
            ShowMessage_DOM("", "", "", "There seems to be network exception. Please inform the IT team.");
        }
        catch (Exception ex)
        {
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
        }           
        return Validate;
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
            //SaveLocationDir = ConfigurationManager.AppSettings["EmpanelmentDoc"] + "\\";
            SaveLocationDir = ConfigurationManager.AppSettings["EmpanelmentDoc"];
            if ((File.PostedFile != null) && (File.PostedFile.ContentLength > 0))
            {
                //strFilename = File.FileName;
                //if (strFilename.Contains("&"))
                //{
                //    strFilename = strFilename.Replace("&", "_");
                //}
                //if (strFilename.Contains(" "))
                //{
                //    strFilename = strFilename.Replace(" ", "_");
                //}
                //if (strFilename.Contains("'"))
                //{
                //    strFilename = strFilename.Replace("'", "_");
                //}
                string strDate = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss");
                strDate = strDate.Replace(":", "_");
                strDate = strDate.Replace(" ", "_");
                strFileId = strFileId + strDate + "_" + ArrLabelNames[count];

                strFilename = strFileId;
                //strFilename = strFileId + strFilename;
                if (strFilename.Length > 200)
                {
                    strFilename = strFilename.Substring(0, 196);
                    strFilename = strFilename + "...";
                }

                FileExt = System.IO.Path.GetExtension(File.PostedFile.FileName);
                //SaveLocationDir = SaveLocationDir + strFilename + FileExt;
                // SaveLocationDir = SaveLocationDir + strFilename;
                if (!Directory.Exists(SaveLocationDir))
                {
                    Directory.CreateDirectory(SaveLocationDir);
                }
                // SaveLocationDir = SaveLocationDir + strFilename;
                string finalFilePath = Path.Combine(SaveLocationDir, strFilename + FileExt);
                File.SaveAs(finalFilePath);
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

    protected void BtnInfraFacilities_Click(object sender, EventArgs e)
    {
        string strCurrentStatus = string.Empty;

        string strRefNo = Convert.ToString(ViewState["REFNO"]);
        string strHid = Convert.ToString(ViewState["HID"]);
        try
        {
            if (ValidateInfraFacilities())
            {
                string cachkey = "EmpanelProviderStatus_" + strRefNo + "_" + strHid;
                if (Cache[cachkey] == null)
                {
                    GetCurrentStatus(strRefNo, strHid);
                }

                strCurrentStatus = (String)Cache[cachkey];
                strCurrentStatus = strCurrentStatus.Replace("\\", "").Trim('"');

                int hid = 0;
                DataTable dtCategories = null;
                //-----------------------------CRITERION--------------------
                dtCategories = new DataTable();
                dtCategories.Columns.Add("CRITERION_TYPE");
                dtCategories.Columns.Add("CRITERION_TYPE_ID");
                dtCategories.Columns.Add("AVAILABLE");
                dtCategories.Columns.Add("REMARKS");
                dtCategories.Columns.Add("DOCUMENT1");
                List<Criterion> lstCriterion = new List<Criterion>();
                //HospitalEmpanelmentDataBO objHospitalEmpanelmentDataBO = new HospitalEmpanelmentDataBO();
                //if (int.TryParse(ViewState["HID"].ToString(), out hid))
                //{
                //}
                //objHospitalEmpanelmentDataBO.REFNO = strRefNo;
                //objHospitalEmpanelmentDataBO.HID = Convert.ToInt64(strHid);

                foreach (GridViewRow row in GVAccess.Rows)
                {
                    CheckBox chkAvail = ((CheckBox)row.FindControl("checkAvailable"));
                    TextBox TxtRem = ((TextBox)row.FindControl("txtRemarks"));
                    //DataRow dr = dtCategories.NewRow();
                    //dr["CRITERION_TYPE"] = "EAS";
                    //dr["CRITERION_TYPE_ID"] = GVAccess.DataKeys[row.RowIndex].Value.ToString();                      
                    //if (chkAvail.Checked == true)
                    //    dr["AVAILABLE"] = "1";
                    //else
                    //    dr["AVAILABLE"] = "0";
                    //dr["REMARKS"] = TxtRem.Text;
                    Criterion criterion = new Criterion();
                    criterion.CriterionType = "EAS";
                    criterion.CriterionTypeId = GVAccess.DataKeys[row.RowIndex].Value.ToString();
                    if (chkAvail.Checked == true)
                        criterion.Available = "1";
                    else
                        criterion.Available = "0";
                    criterion.Remark = TxtRem.Text;
                    string[] ArrFileNames = new string[1];
                    string[] ArrLabelNames = new string[1];
                    ArrLabelNames[0] = "FileEAS_" + (row.RowIndex + 1);

                    LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
                    FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
                    FileUpload[] files = new FileUpload[1] { file };

                    ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, strRefNo, strHid);
                    if (file.PostedFile.FileName.Length > 1)
                    {
                        //dr["DOCUMENT1"] = ArrFileNames[0].ToString();
                        criterion.Documnet = ArrFileNames[0].ToString();
                    }
                    else
                    {
                        //dr["DOCUMENT1"] = lblfile.Text;
                        criterion.Documnet = lblfile.Text;
                    }

                    //dtCategories.Rows.Add(dr);
                    lstCriterion.Add(criterion);
                }

                foreach (GridViewRow row in GVRamp.Rows)
                {
                    CheckBox chkAvail = ((CheckBox)row.FindControl("checkAvailable"));
                    TextBox TxtRem = ((TextBox)row.FindControl("txtRemarks"));

                    //DataRow dr = dtCategories.NewRow();
                    //dr["CRITERION_TYPE"] = "ERP";
                    //dr["CRITERION_TYPE_ID"] = GVRamp.DataKeys[row.RowIndex].Value.ToString();

                    //if (chkAvail.Checked == true)
                    //    dr["AVAILABLE"] = "1";
                    //else
                    //    dr["AVAILABLE"] = "0";

                    //dr["REMARKS"] = TxtRem.Text;
                    Criterion criterion = new Criterion();
                    criterion.CriterionType = "ERP";
                    criterion.CriterionTypeId = GVRamp.DataKeys[row.RowIndex].Value.ToString();
                    if (chkAvail.Checked == true)
                        criterion.Available = "1";
                    else
                        criterion.Available = "0";
                    criterion.Remark = TxtRem.Text;
                    string[] ArrFileNames = new string[1];
                    string[] ArrLabelNames = new string[1];
                    ArrLabelNames[0] = "FileERP_" + (row.RowIndex + 1);

                    LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
                    FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
                    FileUpload[] files = new FileUpload[1] { file };

                    ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, strRefNo, strHid);
                    if (file.PostedFile.FileName.Length > 1)
                    {
                        //dr["DOCUMENT1"] = ArrFileNames[0].ToString();
                        criterion.Documnet = ArrFileNames[0].ToString();
                    }
                    else
                    {
                        //dr["DOCUMENT1"] = lblfile.Text;
                        criterion.Documnet = lblfile.Text;
                    }

                    //dtCategories.Rows.Add(dr);
                    lstCriterion.Add(criterion);
                }

                foreach (GridViewRow row in GVLift.Rows)
                {
                    CheckBox chkAvail = ((CheckBox)row.FindControl("checkAvailable"));
                    TextBox TxtRem = ((TextBox)row.FindControl("txtRemarks"));

                    //DataRow dr = dtCategories.NewRow();
                    //dr["CRITERION_TYPE"] = "ELT";
                    //dr["CRITERION_TYPE_ID"] = GVLift.DataKeys[row.RowIndex].Value.ToString();

                    //if (chkAvail.Checked == true)
                    //    dr["AVAILABLE"] = "1";
                    //else
                    //    dr["AVAILABLE"] = "0";

                    //dr["REMARKS"] = TxtRem.Text;
                    Criterion criterion = new Criterion();
                    criterion.CriterionType = "ELT";
                    criterion.CriterionTypeId = GVLift.DataKeys[row.RowIndex].Value.ToString();
                    if (chkAvail.Checked == true)
                        criterion.Available = "1";
                    else
                        criterion.Available = "0";
                    criterion.Remark = TxtRem.Text;
                    string[] ArrFileNames = new string[1];
                    string[] ArrLabelNames = new string[1];
                    ArrLabelNames[0] = "FileELT_" + (row.RowIndex + 1);

                    LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
                    FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
                    FileUpload[] files = new FileUpload[1] { file };

                    ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, strRefNo, strHid);
                    if (file.PostedFile.FileName.Length > 1)
                    {
                        //dr["DOCUMENT1"] = ArrFileNames[0].ToString();
                        criterion.Documnet = ArrFileNames[0].ToString();
                    }
                    else
                    {
                        //dr["DOCUMENT1"] = lblfile.Text;
                        criterion.Documnet = lblfile.Text;
                    }

                    //dtCategories.Rows.Add(dr);
                    lstCriterion.Add(criterion);
                }

                foreach (GridViewRow row in GV_Maintanance.Rows)
                {
                    CheckBox chkAvail = ((CheckBox)row.FindControl("checkAvailable"));
                    TextBox TxtRem = ((TextBox)row.FindControl("txtRemarks"));

                    //DataRow dr = dtCategories.NewRow();
                    //dr["CRITERION_TYPE"] = "EMN";
                    //dr["CRITERION_TYPE_ID"] = GV_Maintanance.DataKeys[row.RowIndex].Value.ToString();

                    //if (chkAvail.Checked == true)
                    //    dr["AVAILABLE"] = "1";
                    //else
                    //    dr["AVAILABLE"] = "0";

                    //dr["REMARKS"] = TxtRem.Text;
                    // criterion.Documnet= ArrFileNames[0].ToString();
                    //criterion.Documnet = lblfile.Text;
                    Criterion criterion = new Criterion();
                    criterion.CriterionType = "EMN";
                    criterion.CriterionTypeId = GV_Maintanance.DataKeys[row.RowIndex].Value.ToString();
                    if (chkAvail.Checked == true)
                        criterion.Available = "1";
                    else
                        criterion.Available = "0";
                    criterion.Remark = TxtRem.Text;
                    string[] ArrFileNames = new string[1];
                    string[] ArrLabelNames = new string[1];
                    ArrLabelNames[0] = "FileEMN_" + (row.RowIndex + 1);

                    LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
                    FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
                    FileUpload[] files = new FileUpload[1] { file };

                    ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, strRefNo, strHid);
                    if (file.PostedFile.FileName.Length > 1)
                    {
                        //dr["DOCUMENT1"] = ArrFileNames[0].ToString();
                        criterion.Documnet = ArrFileNames[0].ToString();
                    }
                    else
                    {
                        //dr["DOCUMENT1"] = lblfile.Text;
                        criterion.Documnet = lblfile.Text;
                    }

                    //dtCategories.Rows.Add(dr);
                    lstCriterion.Add(criterion);
                }

                foreach (GridViewRow row in GV_FireSafety.Rows)
                {
                    CheckBox chkAvail = ((CheckBox)row.FindControl("checkAvailable"));
                    TextBox TxtRem = ((TextBox)row.FindControl("txtRemarks"));

                    //DataRow dr = dtCategories.NewRow();
                    //dr["CRITERION_TYPE"] = "EFS";
                    //dr["CRITERION_TYPE_ID"] = GV_FireSafety.DataKeys[row.RowIndex].Value.ToString();

                    //if (chkAvail.Checked == true)
                    //    dr["AVAILABLE"] = "1";
                    //else
                    //    dr["AVAILABLE"] = "0";

                    //dr["REMARKS"] = TxtRem.Text;
                    // criterion.Documnet= ArrFileNames[0].ToString();
                    //criterion.Documnet = lblfile.Text;
                    Criterion criterion = new Criterion();
                    criterion.CriterionType = "EFS";
                    criterion.CriterionTypeId = GV_FireSafety.DataKeys[row.RowIndex].Value.ToString();
                    if (chkAvail.Checked == true)
                        criterion.Available = "1";
                    else
                        criterion.Available = "0";
                    criterion.Remark = TxtRem.Text;

                    string[] ArrFileNames = new string[1];
                    string[] ArrLabelNames = new string[1];
                    ArrLabelNames[0] = "FileEFS_" + (row.RowIndex + 1);

                    LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
                    FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
                    FileUpload[] files = new FileUpload[1] { file };

                    ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, strRefNo, strHid);
                    if (file.PostedFile.FileName.Length > 1)
                    {
                        //dr["DOCUMENT1"] = ArrFileNames[0].ToString();
                        criterion.Documnet = ArrFileNames[0].ToString();
                    }
                    else
                    {
                        //dr["DOCUMENT1"] = lblfile.Text;
                        criterion.Documnet = lblfile.Text;
                    }

                    //dtCategories.Rows.Add(dr);
                    lstCriterion.Add(criterion);
                }

                foreach (GridViewRow row in GV_IMS.Rows)
                {
                    CheckBox chkAvail = ((CheckBox)row.FindControl("checkAvailable"));
                    TextBox TxtRem = ((TextBox)row.FindControl("txtRemarks"));

                    //DataRow dr = dtCategories.NewRow();
                    //dr["CRITERION_TYPE"] = "EIM";
                    //dr["CRITERION_TYPE_ID"] = GV_IMS.DataKeys[row.RowIndex].Value.ToString();

                    //if (chkAvail.Checked == true)
                    //    dr["AVAILABLE"] = "1";
                    //else
                    //    dr["AVAILABLE"] = "0";

                    //dr["REMARKS"] = TxtRem.Text;
                    // criterion.Documnet= ArrFileNames[0].ToString();
                    //criterion.Documnet = lblfile.Text;
                    Criterion criterion = new Criterion();
                    criterion.CriterionType = "EIM";
                    criterion.CriterionTypeId = GV_IMS.DataKeys[row.RowIndex].Value.ToString();
                    if (chkAvail.Checked == true)
                        criterion.Available = "1";
                    else
                        criterion.Available = "0";
                    criterion.Remark = TxtRem.Text;
                    string[] ArrFileNames = new string[1];
                    string[] ArrLabelNames = new string[1];
                    ArrLabelNames[0] = "FileIMS_" + (row.RowIndex + 1);

                    LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
                    FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
                    FileUpload[] files = new FileUpload[1] { file };

                    ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, strRefNo, strHid);
                    if (file.PostedFile.FileName.Length > 1)
                    {
                        //dr["DOCUMENT1"] = ArrFileNames[0].ToString();
                        criterion.Documnet = ArrFileNames[0].ToString();
                    }
                    else
                    {
                        //dr["DOCUMENT1"] = lblfile.Text;
                        criterion.Documnet = lblfile.Text;
                    }

                    //dtCategories.Rows.Add(dr);
                    lstCriterion.Add(criterion);
                }

                foreach (GridViewRow row in GV_BMW.Rows)
                {
                    CheckBox chkAvail = ((CheckBox)row.FindControl("checkAvailable"));
                    TextBox TxtRem = ((TextBox)row.FindControl("txtRemarks"));

                    //DataRow dr = dtCategories.NewRow();
                    //dr["CRITERION_TYPE"] = "EBM";
                    //dr["CRITERION_TYPE_ID"] = GV_BMW.DataKeys[row.RowIndex].Value.ToString();

                    //if (chkAvail.Checked == true)
                    //    dr["AVAILABLE"] = "1";
                    //else
                    //    dr["AVAILABLE"] = "0";

                    //dr["REMARKS"] = TxtRem.Text;
                    // criterion.Documnet= ArrFileNames[0].ToString();
                    //criterion.Documnet = lblfile.Text;
                    Criterion criterion = new Criterion();
                    criterion.CriterionType = "EBM";
                    criterion.CriterionTypeId = GV_BMW.DataKeys[row.RowIndex].Value.ToString();
                    if (chkAvail.Checked == true)
                        criterion.Available = "1";
                    else
                        criterion.Available = "0";
                    criterion.Remark = TxtRem.Text;
                    string[] ArrFileNames = new string[1];
                    string[] ArrLabelNames = new string[1];
                    ArrLabelNames[0] = "FileBMW_" + (row.RowIndex + 1);

                    LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
                    FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
                    FileUpload[] files = new FileUpload[1] { file };

                    ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, strRefNo, strHid);
                    if (file.PostedFile.FileName.Length > 1)
                    {
                        //dr["DOCUMENT1"] = ArrFileNames[0].ToString();
                        criterion.Documnet = ArrFileNames[0].ToString();
                    }
                    else
                    {
                        //dr["DOCUMENT1"] = lblfile.Text;
                        criterion.Documnet = lblfile.Text;
                    }

                    //dtCategories.Rows.Add(dr);
                    lstCriterion.Add(criterion);
                }

                foreach (GridViewRow row in GV_Laboratory.Rows)
                {
                    CheckBox chkAvail = ((CheckBox)row.FindControl("checkAvailable"));
                    TextBox TxtRem = ((TextBox)row.FindControl("txtRemarks"));

                    //DataRow dr = dtCategories.NewRow();
                    //dr["CRITERION_TYPE"] = "ELA";
                    //dr["CRITERION_TYPE_ID"] = GV_Laboratory.DataKeys[row.RowIndex].Value.ToString();

                    //if (chkAvail.Checked == true)
                    //    dr["AVAILABLE"] = "1";
                    //else
                    //    dr["AVAILABLE"] = "0";

                    //dr["REMARKS"] = TxtRem.Text;
                    // criterion.Documnet= ArrFileNames[0].ToString();
                    //criterion.Documnet = lblfile.Text;
                    Criterion criterion = new Criterion();
                    criterion.CriterionType = "ELA";
                    criterion.CriterionTypeId = GV_Laboratory.DataKeys[row.RowIndex].Value.ToString();
                    if (chkAvail.Checked == true)
                        criterion.Available = "1";
                    else
                        criterion.Available = "0";
                    criterion.Remark = TxtRem.Text;
                    string[] ArrFileNames = new string[1];
                    string[] ArrLabelNames = new string[1];
                    ArrLabelNames[0] = "FileELA_" + (row.RowIndex + 1);

                    LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
                    FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
                    FileUpload[] files = new FileUpload[1] { file };

                    ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, strRefNo, strHid);
                    if (file.PostedFile.FileName.Length > 1)
                    {
                        //dr["DOCUMENT1"] = ArrFileNames[0].ToString();
                        criterion.Documnet = ArrFileNames[0].ToString();
                    }
                    else
                    {
                        //dr["DOCUMENT1"] = lblfile.Text;
                        criterion.Documnet = lblfile.Text;
                    }

                    //dtCategories.Rows.Add(dr);
                    lstCriterion.Add(criterion);
                }

                foreach (GridViewRow row in GV_Imaging.Rows)
                {
                    CheckBox chkAvail = ((CheckBox)row.FindControl("checkAvailable"));
                    TextBox TxtRem = ((TextBox)row.FindControl("txtRemarks"));

                    //DataRow dr = dtCategories.NewRow();
                    //dr["CRITERION_TYPE"] = "EIG";
                    //dr["CRITERION_TYPE_ID"] = GV_Imaging.DataKeys[row.RowIndex].Value.ToString();

                    //if (chkAvail.Checked == true)
                    //    dr["AVAILABLE"] = "1";
                    //else
                    //    dr["AVAILABLE"] = "0";

                    //dr["REMARKS"] = TxtRem.Text;
                    // criterion.Documnet= ArrFileNames[0].ToString();
                    //criterion.Documnet = lblfile.Text;
                    Criterion criterion = new Criterion();
                    criterion.CriterionType = "EIG";
                    criterion.CriterionTypeId = GV_Imaging.DataKeys[row.RowIndex].Value.ToString();
                    if (chkAvail.Checked == true)
                        criterion.Available = "1";
                    else
                        criterion.Available = "0";
                    criterion.Remark = TxtRem.Text;
                    string[] ArrFileNames = new string[1];
                    string[] ArrLabelNames = new string[1];
                    ArrLabelNames[0] = "FileEIG_" + (row.RowIndex + 1);

                    LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
                    FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
                    FileUpload[] files = new FileUpload[1] { file };

                    ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, strRefNo, strHid);
                    if (file.PostedFile.FileName.Length > 1)
                    {
                        //dr["DOCUMENT1"] = ArrFileNames[0].ToString();
                        criterion.Documnet = ArrFileNames[0].ToString();
                    }
                    else
                    {
                        //dr["DOCUMENT1"] = lblfile.Text;
                        criterion.Documnet = lblfile.Text;
                    }

                    //dtCategories.Rows.Add(dr);
                    lstCriterion.Add(criterion);
                }

                foreach (GridViewRow row in GV_Pharmacy.Rows)
                {
                    CheckBox chkAvail = ((CheckBox)row.FindControl("checkAvailable"));
                    TextBox TxtRem = ((TextBox)row.FindControl("txtRemarks"));

                    //DataRow dr = dtCategories.NewRow();
                    //dr["CRITERION_TYPE"] = "EPH";
                    //dr["CRITERION_TYPE_ID"] = GV_Pharmacy.DataKeys[row.RowIndex].Value.ToString();

                    //if (chkAvail.Checked == true)
                    //    dr["AVAILABLE"] = "1";
                    //else
                    //    dr["AVAILABLE"] = "0";

                    //dr["REMARKS"] = TxtRem.Text;
                    // criterion.Documnet= ArrFileNames[0].ToString();
                    //criterion.Documnet = lblfile.Text;
                    Criterion criterion = new Criterion();
                    criterion.CriterionType = "EPH";
                    criterion.CriterionTypeId = GV_Pharmacy.DataKeys[row.RowIndex].Value.ToString();
                    if (chkAvail.Checked == true)
                        criterion.Available = "1";
                    else
                        criterion.Available = "0";
                    criterion.Remark = TxtRem.Text;
                    string[] ArrFileNames = new string[1];
                    string[] ArrLabelNames = new string[1];
                    ArrLabelNames[0] = "FileEPH_" + (row.RowIndex + 1);

                    LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
                    FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
                    FileUpload[] files = new FileUpload[1] { file };

                    ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, strRefNo, strHid);
                    if (file.PostedFile.FileName.Length > 1)
                    {
                        //dr["DOCUMENT1"] = ArrFileNames[0].ToString();
                        criterion.Documnet = ArrFileNames[0].ToString();
                    }
                    else
                    {
                        //dr["DOCUMENT1"] = lblfile.Text;
                        criterion.Documnet = lblfile.Text;
                    }

                    //dtCategories.Rows.Add(dr);
                    lstCriterion.Add(criterion);
                }

                foreach (GridViewRow row in GV_Ambulance.Rows)
                {
                    CheckBox chkAvail = ((CheckBox)row.FindControl("checkAvailable"));
                    TextBox TxtRem = ((TextBox)row.FindControl("txtRemarks"));

                    //DataRow dr = dtCategories.NewRow();
                    //dr["CRITERION_TYPE"] = "EAM";
                    //dr["CRITERION_TYPE_ID"] = GV_Ambulance.DataKeys[row.RowIndex].Value.ToString();

                    //if (chkAvail.Checked == true)
                    //    dr["AVAILABLE"] = "1";
                    //else
                    //    dr["AVAILABLE"] = "0";

                    //dr["REMARKS"] = TxtRem.Text;
                    // criterion.Documnet= ArrFileNames[0].ToString();
                    //criterion.Documnet = lblfile.Text;
                    Criterion criterion = new Criterion();
                    criterion.CriterionType = "EAM";
                    criterion.CriterionTypeId = GV_Ambulance.DataKeys[row.RowIndex].Value.ToString();
                    if (chkAvail.Checked == true)
                        criterion.Available = "1";
                    else
                        criterion.Available = "0";
                    criterion.Remark = TxtRem.Text;
                    string[] ArrFileNames = new string[1];
                    string[] ArrLabelNames = new string[1];
                    ArrLabelNames[0] = "FileEAM_" + (row.RowIndex + 1);

                    LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
                    FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
                    FileUpload[] files = new FileUpload[1] { file };

                    ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, strRefNo, strHid);
                    if (file.PostedFile.FileName.Length > 1)
                    {
                        //dr["DOCUMENT1"] = ArrFileNames[0].ToString();
                        criterion.Documnet = ArrFileNames[0].ToString();
                    }
                    else
                    {
                        //dr["DOCUMENT1"] = lblfile.Text;
                        criterion.Documnet = lblfile.Text;
                    }

                    //dtCategories.Rows.Add(dr);
                    lstCriterion.Add(criterion);
                }

                foreach (GridViewRow row in GV_MRD.Rows)
                {
                    CheckBox chkAvail = ((CheckBox)row.FindControl("checkAvailable"));
                    TextBox TxtRem = ((TextBox)row.FindControl("txtRemarks"));

                    //DataRow dr = dtCategories.NewRow();
                    //dr["CRITERION_TYPE"] = "MRD";
                    //dr["CRITERION_TYPE_ID"] = GV_MRD.DataKeys[row.RowIndex].Value.ToString();

                    //if (chkAvail.Checked == true)
                    //    dr["AVAILABLE"] = "1";
                    //else
                    //    dr["AVAILABLE"] = "0";

                    //dr["REMARKS"] = TxtRem.Text;
                    // criterion.Documnet= ArrFileNames[0].ToString();
                    //criterion.Documnet = lblfile.Text;
                    Criterion criterion = new Criterion();
                    criterion.CriterionType = "MRD";
                    criterion.CriterionTypeId = GV_MRD.DataKeys[row.RowIndex].Value.ToString();
                    if (chkAvail.Checked == true)
                        criterion.Available = "1";
                    else
                        criterion.Available = "0";
                    criterion.Remark = TxtRem.Text;
                    string[] ArrFileNames = new string[1];
                    string[] ArrLabelNames = new string[1];
                    ArrLabelNames[0] = "FileMRD_" + (row.RowIndex + 1);

                    LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
                    FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
                    FileUpload[] files = new FileUpload[1] { file };

                    ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, strRefNo, strHid);
                    if (file.PostedFile.FileName.Length > 1)
                    {
                        //dr["DOCUMENT1"] = ArrFileNames[0].ToString();
                        criterion.Documnet = ArrFileNames[0].ToString();
                    }
                    else
                    {
                        //dr["DOCUMENT1"] = lblfile.Text;
                        criterion.Documnet = lblfile.Text;
                    }

                    //dtCategories.Rows.Add(dr);
                    lstCriterion.Add(criterion);
                }

                foreach (GridViewRow row in GV_HIC.Rows)
                {
                    CheckBox chkAvail = ((CheckBox)row.FindControl("checkAvailable"));
                    TextBox TxtRem = ((TextBox)row.FindControl("txtRemarks"));

                    //DataRow dr = dtCategories.NewRow();
                    //dr["CRITERION_TYPE"] = "HIC";
                    //dr["CRITERION_TYPE_ID"] = GV_HIC.DataKeys[row.RowIndex].Value.ToString();

                    //if (chkAvail.Checked == true)
                    //    dr["AVAILABLE"] = "1";
                    //else
                    //    dr["AVAILABLE"] = "0";

                    //dr["REMARKS"] = TxtRem.Text;
                    // criterion.Documnet= ArrFileNames[0].ToString();
                    //criterion.Documnet = lblfile.Text;
                    Criterion criterion = new Criterion();
                    criterion.CriterionType = "HIC";
                    criterion.CriterionTypeId = GV_HIC.DataKeys[row.RowIndex].Value.ToString();
                    if (chkAvail.Checked == true)
                        criterion.Available = "1";
                    else
                        criterion.Available = "0";
                    criterion.Remark = TxtRem.Text;
                    string[] ArrFileNames = new string[1];
                    string[] ArrLabelNames = new string[1];
                    ArrLabelNames[0] = "FileHIC_" + (row.RowIndex + 1);

                    LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
                    FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
                    FileUpload[] files = new FileUpload[1] { file };

                    ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, strRefNo, strHid);
                    if (file.PostedFile.FileName.Length > 1)
                    {
                        //dr["DOCUMENT1"] = ArrFileNames[0].ToString();
                        criterion.Documnet = ArrFileNames[0].ToString();
                    }
                    else
                    {
                        //dr["DOCUMENT1"] = lblfile.Text;
                        criterion.Documnet = lblfile.Text;
                    }

                    //dtCategories.Rows.Add(dr);
                    lstCriterion.Add(criterion);
                }

                foreach (GridViewRow row in GV_Operating_Theatre.Rows)
                {
                    CheckBox chkAvail = ((CheckBox)row.FindControl("checkAvailable"));
                    TextBox TxtRem = ((TextBox)row.FindControl("txtRemarks"));

                    //DataRow dr = dtCategories.NewRow();
                    //dr["CRITERION_TYPE"] = "EOT";
                    //dr["CRITERION_TYPE_ID"] = GV_Operating_Theatre.DataKeys[row.RowIndex].Value.ToString();

                    //if (chkAvail.Checked == true)
                    //    dr["AVAILABLE"] = "1";
                    //else
                    //    dr["AVAILABLE"] = "0";

                    //dr["REMARKS"] = TxtRem.Text;
                    // criterion.Documnet= ArrFileNames[0].ToString();
                    //criterion.Documnet = lblfile.Text;
                    Criterion criterion = new Criterion();
                    criterion.CriterionType = "EOT";
                    criterion.CriterionTypeId = GV_Operating_Theatre.DataKeys[row.RowIndex].Value.ToString();
                    if (chkAvail.Checked == true)
                        criterion.Available = "1";
                    else
                        criterion.Available = "0";
                    criterion.Remark = TxtRem.Text;
                    string[] ArrFileNames = new string[1];
                    string[] ArrLabelNames = new string[1];
                    ArrLabelNames[0] = "FileEOT_" + (row.RowIndex + 1);

                    LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
                    FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
                    FileUpload[] files = new FileUpload[1] { file };

                    ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, strRefNo, strHid);
                    if (file.PostedFile.FileName.Length > 1)
                    {
                        //dr["DOCUMENT1"] = ArrFileNames[0].ToString();
                        criterion.Documnet = ArrFileNames[0].ToString();
                    }
                    else
                    {
                        //dr["DOCUMENT1"] = lblfile.Text;
                        criterion.Documnet = lblfile.Text;
                    }

                    // dtCategories.Rows.Add(dr);
                    lstCriterion.Add(criterion);
                }


                foreach (GridViewRow row in GV_Ward.Rows)
                {
                    CheckBox chkAvail = ((CheckBox)row.FindControl("checkAvailable"));
                    TextBox TxtRem = ((TextBox)row.FindControl("txtRemarks"));

                    //DataRow dr = dtCategories.NewRow();
                    //dr["CRITERION_TYPE"] = "EWD";
                    //dr["CRITERION_TYPE_ID"] = GV_Ward.DataKeys[row.RowIndex].Value.ToString();

                    //if (chkAvail.Checked == true)
                    //    dr["AVAILABLE"] = "1";
                    //else
                    //    dr["AVAILABLE"] = "0";

                    //dr["REMARKS"] = TxtRem.Text;
                    // criterion.Documnet= ArrFileNames[0].ToString();
                    //criterion.Documnet = lblfile.Text;
                    Criterion criterion = new Criterion();
                    criterion.CriterionType = "EWD";
                    criterion.CriterionTypeId = GV_Ward.DataKeys[row.RowIndex].Value.ToString();
                    if (chkAvail.Checked == true)
                        criterion.Available = "1";
                    else
                        criterion.Available = "0";
                    criterion.Remark = TxtRem.Text;
                    string[] ArrFileNames = new string[1];
                    string[] ArrLabelNames = new string[1];
                    ArrLabelNames[0] = "FileEWD_" + (row.RowIndex + 1);

                    LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
                    FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
                    FileUpload[] files = new FileUpload[1] { file };

                    ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, strRefNo, strHid);
                    if (file.PostedFile.FileName.Length > 1)
                    {
                        //dr["DOCUMENT1"] = ArrFileNames[0].ToString();
                        criterion.Documnet = ArrFileNames[0].ToString();
                    }
                    else
                    {
                        criterion.Documnet = lblfile.Text;
                        //dr["DOCUMENT1"] = lblfile.Text;
                    }

                    //dtCategories.Rows.Add(dr);
                    lstCriterion.Add(criterion);
                }

                foreach (GridViewRow row in GV_BloodBank.Rows)
                {
                    CheckBox chkAvail = ((CheckBox)row.FindControl("checkAvailable"));
                    TextBox TxtRem = ((TextBox)row.FindControl("txtRemarks"));

                    //DataRow dr = dtCategories.NewRow();
                    //dr["CRITERION_TYPE"] = "EBB";
                    //dr["CRITERION_TYPE_ID"] = GV_BloodBank.DataKeys[row.RowIndex].Value.ToString();

                    //if (chkAvail.Checked == true)
                    //    dr["AVAILABLE"] = "1";
                    //else
                    //    dr["AVAILABLE"] = "0";

                    //dr["REMARKS"] = TxtRem.Text;
                    // criterion.Documnet= ArrFileNames[0].ToString();
                    //criterion.Documnet = lblfile.Text;
                    Criterion criterion = new Criterion();
                    criterion.CriterionType = "EBB";
                    criterion.CriterionTypeId = GV_BloodBank.DataKeys[row.RowIndex].Value.ToString();
                    if (chkAvail.Checked == true)
                        criterion.Available = "1";
                    else
                        criterion.Available = "0";
                    criterion.Remark = TxtRem.Text;
                    string[] ArrFileNames = new string[1];
                    string[] ArrLabelNames = new string[1];
                    ArrLabelNames[0] = "FileEBB_" + (row.RowIndex + 1);

                    LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
                    FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
                    FileUpload[] files = new FileUpload[1] { file };

                    ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, strRefNo, strHid);
                    if (file.PostedFile.FileName.Length > 1)
                    {
                        //dr["DOCUMENT1"] = ArrFileNames[0].ToString();
                        criterion.Documnet = ArrFileNames[0].ToString();
                    }
                    else
                    {
                        //dr["DOCUMENT1"] = lblfile.Text;
                        criterion.Documnet = lblfile.Text;
                    }

                    //dtCategories.Rows.Add(dr);
                    lstCriterion.Add(criterion);
                }

                //Common for all specialities

                foreach (GridViewRow row in GV_HR.Rows)
                {
                    CheckBox chkAvail = ((CheckBox)row.FindControl("checkAvailable"));
                    TextBox TxtRem = ((TextBox)row.FindControl("txtRemarks"));

                    //DataRow dr = dtCategories.NewRow();
                    //dr["CRITERION_TYPE"] = "CHR";
                    //dr["CRITERION_TYPE_ID"] = GV_HR.DataKeys[row.RowIndex].Value.ToString();

                    //if (chkAvail.Checked == true)
                    //    dr["AVAILABLE"] = "1";
                    //else
                    //    dr["AVAILABLE"] = "0";

                    //dr["REMARKS"] = TxtRem.Text;
                    // criterion.Documnet= ArrFileNames[0].ToString();
                    //criterion.Documnet = lblfile.Text;
                    Criterion criterion = new Criterion();
                    criterion.CriterionType = "CHR";
                    criterion.CriterionTypeId = GV_HR.DataKeys[row.RowIndex].Value.ToString();
                    if (chkAvail.Checked == true)
                        criterion.Available = "1";
                    else
                        criterion.Available = "0";
                    criterion.Remark = TxtRem.Text;
                    string[] ArrFileNames = new string[1];
                    string[] ArrLabelNames = new string[1];
                    ArrLabelNames[0] = "FileCHR_" + (row.RowIndex + 1);

                    LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
                    FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
                    FileUpload[] files = new FileUpload[1] { file };

                    ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, strRefNo, strHid);
                    if (file.PostedFile.FileName.Length > 1)
                    {
                        //dr["DOCUMENT1"] = ArrFileNames[0].ToString();
                        criterion.Documnet = ArrFileNames[0].ToString();
                    }
                    else
                    {
                        //dr["DOCUMENT1"] = lblfile.Text;
                        criterion.Documnet = lblfile.Text;
                    }

                    //dtCategories.Rows.Add(dr);
                    lstCriterion.Add(criterion);
                }

                foreach (GridViewRow row in GV_NursingStaff.Rows)
                {
                    CheckBox chkAvail = ((CheckBox)row.FindControl("checkAvailable"));
                    TextBox TxtRem = ((TextBox)row.FindControl("txtRemarks"));

                    //DataRow dr = dtCategories.NewRow();
                    //dr["CRITERION_TYPE"] = "CNS";
                    //dr["CRITERION_TYPE_ID"] = GV_NursingStaff.DataKeys[row.RowIndex].Value.ToString();

                    //if (chkAvail.Checked == true)
                    //    dr["AVAILABLE"] = "1";
                    //else
                    //    dr["AVAILABLE"] = "0";

                    //dr["REMARKS"] = TxtRem.Text;
                    // criterion.Documnet= ArrFileNames[0].ToString();
                    //criterion.Documnet = lblfile.Text;
                    Criterion criterion = new Criterion();
                    criterion.CriterionType = "CNS";
                    criterion.CriterionTypeId = GV_NursingStaff.DataKeys[row.RowIndex].Value.ToString();
                    if (chkAvail.Checked == true)
                        criterion.Available = "1";
                    else
                        criterion.Available = "0";
                    criterion.Remark = TxtRem.Text;
                    string[] ArrFileNames = new string[1];
                    string[] ArrLabelNames = new string[1];
                    ArrLabelNames[0] = "FileCNS_" + (row.RowIndex + 1);

                    LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
                    FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
                    FileUpload[] files = new FileUpload[1] { file };

                    ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, strRefNo, strHid);
                    if (file.PostedFile.FileName.Length > 1)
                    {
                        //dr["DOCUMENT1"] = ArrFileNames[0].ToString();
                        criterion.Documnet = ArrFileNames[0].ToString();
                    }
                    else
                    {
                        //dr["DOCUMENT1"] = lblfile.Text;
                        criterion.Documnet = lblfile.Text;
                    }

                    //dtCategories.Rows.Add(dr);
                    lstCriterion.Add(criterion);
                }

                foreach (GridViewRow row in GV_LaboratoryC.Rows)
                {
                    CheckBox chkAvail = ((CheckBox)row.FindControl("checkAvailable"));
                    TextBox TxtRem = ((TextBox)row.FindControl("txtRemarks"));

                    //DataRow dr = dtCategories.NewRow();
                    //dr["CRITERION_TYPE"] = "CLA";
                    //dr["CRITERION_TYPE_ID"] = GV_LaboratoryC.DataKeys[row.RowIndex].Value.ToString();

                    //if (chkAvail.Checked == true)
                    //    dr["AVAILABLE"] = "1";
                    //else
                    //    dr["AVAILABLE"] = "0";

                    //dr["REMARKS"] = TxtRem.Text;
                    // criterion.Documnet= ArrFileNames[0].ToString();
                    //criterion.Documnet = lblfile.Text;
                    Criterion criterion = new Criterion();
                    criterion.CriterionType = "CLA";
                    criterion.CriterionTypeId = GV_LaboratoryC.DataKeys[row.RowIndex].Value.ToString();
                    if (chkAvail.Checked == true)
                        criterion.Available = "1";
                    else
                        criterion.Available = "0";
                    criterion.Remark = TxtRem.Text;
                    string[] ArrFileNames = new string[1];
                    string[] ArrLabelNames = new string[1];
                    ArrLabelNames[0] = "FileCLA_" + (row.RowIndex + 1);

                    LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
                    FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
                    FileUpload[] files = new FileUpload[1] { file };

                    ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, strRefNo, strHid);
                    if (file.PostedFile.FileName.Length > 1)
                    {
                        //dr["DOCUMENT1"] = ArrFileNames[0].ToString();
                        criterion.Documnet = ArrFileNames[0].ToString();
                    }
                    else
                    {
                        //dr["DOCUMENT1"] = lblfile.Text;
                        criterion.Documnet = lblfile.Text;
                    }

                    //dtCategories.Rows.Add(dr);
                    lstCriterion.Add(criterion);
                }

                foreach (GridViewRow row in GV_MaintananceC.Rows)
                {
                    CheckBox chkAvail = ((CheckBox)row.FindControl("checkAvailable"));
                    TextBox TxtRem = ((TextBox)row.FindControl("txtRemarks"));

                    //DataRow dr = dtCategories.NewRow();
                    //dr["CRITERION_TYPE"] = "CMA";
                    //dr["CRITERION_TYPE_ID"] = GV_MaintananceC.DataKeys[row.RowIndex].Value.ToString();

                    //if (chkAvail.Checked == true)
                    //    dr["AVAILABLE"] = "1";
                    //else
                    //    dr["AVAILABLE"] = "0";

                    //dr["REMARKS"] = TxtRem.Text;
                    // criterion.Documnet= ArrFileNames[0].ToString();
                    //criterion.Documnet = lblfile.Text;
                    Criterion criterion = new Criterion();
                    criterion.CriterionType = "CMA";
                    criterion.CriterionTypeId = GV_MaintananceC.DataKeys[row.RowIndex].Value.ToString();
                    if (chkAvail.Checked == true)
                        criterion.Available = "1";
                    else
                        criterion.Available = "0";
                    criterion.Remark = TxtRem.Text;
                    string[] ArrFileNames = new string[1];
                    string[] ArrLabelNames = new string[1];
                    ArrLabelNames[0] = "FileCMA_" + (row.RowIndex + 1);

                    LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
                    FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
                    FileUpload[] files = new FileUpload[1] { file };

                    ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, strRefNo, strHid);
                    if (file.PostedFile.FileName.Length > 1)
                    {
                        //dr["DOCUMENT1"] = ArrFileNames[0].ToString();
                        criterion.Documnet = ArrFileNames[0].ToString();
                    }
                    else
                    {
                        //dr["DOCUMENT1"] = lblfile.Text;
                        criterion.Documnet = lblfile.Text;
                    }

                    //dtCategories.Rows.Add(dr);
                    lstCriterion.Add(criterion);
                }

                foreach (GridViewRow row in GV_Radiology.Rows)
                {
                    CheckBox chkAvail = ((CheckBox)row.FindControl("checkAvailable"));
                    TextBox TxtRem = ((TextBox)row.FindControl("txtRemarks"));

                    //DataRow dr = dtCategories.NewRow();
                    //dr["CRITERION_TYPE"] = "CRA";
                    //dr["CRITERION_TYPE_ID"] = GV_Radiology.DataKeys[row.RowIndex].Value.ToString();

                    //if (chkAvail.Checked == true)
                    //    dr["AVAILABLE"] = "1";
                    //else
                    //    dr["AVAILABLE"] = "0";

                    //dr["REMARKS"] = TxtRem.Text;
                    // criterion.Documnet= ArrFileNames[0].ToString();
                    //criterion.Documnet = lblfile.Text;
                    Criterion criterion = new Criterion();
                    criterion.CriterionType = "CRA";
                    criterion.CriterionTypeId = GV_Radiology.DataKeys[row.RowIndex].Value.ToString();
                    if (chkAvail.Checked == true)
                        criterion.Available = "1";
                    else
                        criterion.Available = "0";
                    criterion.Remark = TxtRem.Text;
                    string[] ArrFileNames = new string[1];
                    string[] ArrLabelNames = new string[1];
                    ArrLabelNames[0] = "FileCRA_" + (row.RowIndex + 1);

                    LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
                    FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
                    FileUpload[] files = new FileUpload[1] { file };

                    ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, strRefNo, strHid);
                    if (file.PostedFile.FileName.Length > 1)
                    {
                        //dr["DOCUMENT1"] = ArrFileNames[0].ToString();
                        criterion.Documnet = ArrFileNames[0].ToString();
                    }
                    else
                    {
                        //dr["DOCUMENT1"] = lblfile.Text;
                        criterion.Documnet = lblfile.Text;
                    }

                    //dtCategories.Rows.Add(dr);
                    lstCriterion.Add(criterion);
                }

                foreach (GridViewRow row in GV_ICU.Rows)
                {
                    CheckBox chkAvail = ((CheckBox)row.FindControl("checkAvailable"));
                    TextBox TxtRem = ((TextBox)row.FindControl("txtRemarks"));

                    //DataRow dr = dtCategories.NewRow();
                    //dr["CRITERION_TYPE"] = "CIC";
                    //dr["CRITERION_TYPE_ID"] = GV_ICU.DataKeys[row.RowIndex].Value.ToString();

                    //if (chkAvail.Checked == true)
                    //    dr["AVAILABLE"] = "1";
                    //else
                    //    dr["AVAILABLE"] = "0";

                    //dr["REMARKS"] = TxtRem.Text;
                    // criterion.Documnet= ArrFileNames[0].ToString();
                    //criterion.Documnet = lblfile.Text;
                    Criterion criterion = new Criterion();
                    criterion.CriterionType = "CIC";
                    criterion.CriterionTypeId = GV_ICU.DataKeys[row.RowIndex].Value.ToString();
                    if (chkAvail.Checked == true)
                        criterion.Available = "1";
                    else
                        criterion.Available = "0";
                    criterion.Remark = TxtRem.Text;
                    string[] ArrFileNames = new string[1];
                    string[] ArrLabelNames = new string[1];
                    ArrLabelNames[0] = "FileCICU_" + (row.RowIndex + 1);

                    LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
                    FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
                    FileUpload[] files = new FileUpload[1] { file };

                    ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, strRefNo, strHid);
                    if (file.PostedFile.FileName.Length > 1)
                    {
                        //dr["DOCUMENT1"] = ArrFileNames[0].ToString();
                        criterion.Documnet = ArrFileNames[0].ToString();
                    }
                    else
                    {
                        //dr["DOCUMENT1"] = lblfile.Text;
                        criterion.Documnet = lblfile.Text;
                    }

                    //dtCategories.Rows.Add(dr);
                    lstCriterion.Add(criterion);
                }


                foreach (GridViewRow row in GV_Accident.Rows)
                {
                    CheckBox chkAvail = ((CheckBox)row.FindControl("checkAvailable"));
                    TextBox TxtRem = ((TextBox)row.FindControl("txtRemarks"));

                    //DataRow dr = dtCategories.NewRow();
                    //dr["CRITERION_TYPE"] = "CAC";
                    //dr["CRITERION_TYPE_ID"] = GV_Accident.DataKeys[row.RowIndex].Value.ToString();

                    //if (chkAvail.Checked == true)
                    //    dr["AVAILABLE"] = "1";
                    //else
                    //    dr["AVAILABLE"] = "0";

                    //dr["REMARKS"] = TxtRem.Text;
                    // criterion.Documnet= ArrFileNames[0].ToString();
                    //criterion.Documnet = lblfile.Text;
                    Criterion criterion = new Criterion();
                    criterion.CriterionType = "CAC";
                    criterion.CriterionTypeId = GV_Accident.DataKeys[row.RowIndex].Value.ToString();
                    if (chkAvail.Checked == true)
                        criterion.Available = "1";
                    else
                        criterion.Available = "0";
                    criterion.Remark = TxtRem.Text;
                    string[] ArrFileNames = new string[1];
                    string[] ArrLabelNames = new string[1];
                    ArrLabelNames[0] = "FileCACC_" + (row.RowIndex + 1);

                    LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
                    FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
                    FileUpload[] files = new FileUpload[1] { file };

                    ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, strRefNo, strHid);
                    if (file.PostedFile.FileName.Length > 1)
                    {
                        //dr["DOCUMENT1"] = ArrFileNames[0].ToString();
                        criterion.Documnet = ArrFileNames[0].ToString();
                    }
                    else
                    {
                        //dr["DOCUMENT1"] = lblfile.Text;
                        criterion.Documnet = lblfile.Text;
                    }

                    //dtCategories.Rows.Add(dr);
                    lstCriterion.Add(criterion);
                }

                foreach (GridViewRow row in GV_Certificates.Rows)
                {
                    CheckBox chkAvail = ((CheckBox)row.FindControl("checkAvailable"));
                    TextBox TxtRem = ((TextBox)row.FindControl("txtRemarks"));

                    //DataRow dr = dtCategories.NewRow();
                    //dr["CRITERION_TYPE"] = "EAC";
                    //dr["CRITERION_TYPE_ID"] = GV_Certificates.DataKeys[row.RowIndex].Value.ToString();

                    //if (chkAvail.Checked == true)
                    //    dr["AVAILABLE"] = "1";
                    //else
                    //    dr["AVAILABLE"] = "0";

                    //dr["REMARKS"] = TxtRem.Text;
                    // criterion.Documnet= ArrFileNames[0].ToString();
                    //criterion.Documnet = lblfile.Text;
                    Criterion criterion = new Criterion();
                    criterion.CriterionType = "EAC";
                    criterion.CriterionTypeId = GV_Certificates.DataKeys[row.RowIndex].Value.ToString();
                    if (chkAvail.Checked == true)
                        criterion.Available = "1";
                    else
                        criterion.Available = "0";
                    criterion.Remark = TxtRem.Text;
                    string[] ArrFileNames = new string[1];
                    string[] ArrLabelNames = new string[1];
                    ArrLabelNames[0] = "FileEAC_" + (row.RowIndex + 1);

                    LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
                    FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
                    FileUpload[] files = new FileUpload[1] { file };

                    ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, strRefNo, strHid);
                    if (file.PostedFile.FileName.Length > 1)
                    {
                        //dr["DOCUMENT1"] = ArrFileNames[0].ToString();
                        criterion.Documnet = ArrFileNames[0].ToString();
                    }
                    else
                    {
                        //dr["DOCUMENT1"] = lblfile.Text;
                        criterion.Documnet = lblfile.Text;
                    }

                    //dtCategories.Rows.Add(dr);
                    lstCriterion.Add(criterion);
                }

                foreach (GridViewRow row in GV_Toilet.Rows)
                {
                    CheckBox chkAvail = ((CheckBox)row.FindControl("checkAvailable"));
                    TextBox TxtRem = ((TextBox)row.FindControl("txtRemarks"));

                    //DataRow dr = dtCategories.NewRow();
                    //dr["CRITERION_TYPE"] = "ETI";
                    //dr["CRITERION_TYPE_ID"] = GV_Toilet.DataKeys[row.RowIndex].Value.ToString();

                    //if (chkAvail.Checked == true)
                    //    dr["AVAILABLE"] = "1";
                    //else
                    //    dr["AVAILABLE"] = "0";

                    //dr["REMARKS"] = TxtRem.Text;
                    // criterion.Documnet= ArrFileNames[0].ToString();
                    //criterion.Documnet = lblfile.Text;
                    Criterion criterion = new Criterion();
                    criterion.CriterionType = "ETI";
                    criterion.CriterionTypeId = GV_Toilet.DataKeys[row.RowIndex].Value.ToString();
                    if (chkAvail.Checked == true)
                        criterion.Available = "1";
                    else
                        criterion.Available = "0";
                    criterion.Remark = TxtRem.Text;
                    string[] ArrFileNames = new string[1];
                    string[] ArrLabelNames = new string[1];
                    ArrLabelNames[0] = "FileETI_" + (row.RowIndex + 1);

                    LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
                    FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
                    FileUpload[] files = new FileUpload[1] { file };

                    ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, strRefNo, strHid);
                    if (file.PostedFile.FileName.Length > 1)
                    {
                        //dr["DOCUMENT1"] = ArrFileNames[0].ToString();
                        criterion.Documnet = ArrFileNames[0].ToString();
                    }
                    else
                    {
                        //dr["DOCUMENT1"] = lblfile.Text;
                        criterion.Documnet = lblfile.Text;
                    }

                    //dtCategories.Rows.Add(dr);
                    lstCriterion.Add(criterion);
                }

                foreach (GridViewRow row in GV_Water.Rows)
                {
                    CheckBox chkAvail = ((CheckBox)row.FindControl("checkAvailable"));
                    TextBox TxtRem = ((TextBox)row.FindControl("txtRemarks"));

                    //DataRow dr = dtCategories.NewRow();
                    //dr["CRITERION_TYPE"] = "EWA";
                    //dr["CRITERION_TYPE_ID"] = GV_Water.DataKeys[row.RowIndex].Value.ToString();

                    //if (chkAvail.Checked == true)
                    //    dr["AVAILABLE"] = "1";
                    //else
                    //    dr["AVAILABLE"] = "0";

                    //dr["REMARKS"] = TxtRem.Text;
                    // criterion.Documnet= ArrFileNames[0].ToString();
                    //criterion.Documnet = lblfile.Text;
                    Criterion criterion = new Criterion();
                    criterion.CriterionType = "EWA";
                    criterion.CriterionTypeId = GV_Water.DataKeys[row.RowIndex].Value.ToString();
                    if (chkAvail.Checked == true)
                        criterion.Available = "1";
                    else
                        criterion.Available = "0";
                    criterion.Remark = TxtRem.Text;
                    string[] ArrFileNames = new string[1];
                    string[] ArrLabelNames = new string[1];
                    ArrLabelNames[0] = "FileEWA_" + (row.RowIndex + 1);

                    LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
                    FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
                    FileUpload[] files = new FileUpload[1] { file };

                    ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, strRefNo, strHid);
                    if (file.PostedFile.FileName.Length > 1)
                    {
                        //dr["DOCUMENT1"] = ArrFileNames[0].ToString();
                        criterion.Documnet = ArrFileNames[0].ToString();
                    }
                    else
                    {
                        //dr["DOCUMENT1"] = lblfile.Text;
                        criterion.Documnet = lblfile.Text;
                    }

                    //dtCategories.Rows.Add(dr);
                    lstCriterion.Add(criterion);
                }
                EmpanelCriterion empanelCriterion = new EmpanelCriterion();
                empanelCriterion.listCritera = lstCriterion;
                empanelCriterion.RefNo = strRefNo;
                empanelCriterion.HID = strHid;

                string empanelmentcachkey = "EmpanelData_" + strRefNo + "_" + strHid;
                string approverstatus = string.Empty;
                string verifierstatus = string.Empty;
                string validatorstatus = string.Empty;
                if (HttpRuntime.Cache[empanelmentcachkey] != null)
                {
                    dynamic cachedData = HttpRuntime.Cache[empanelmentcachkey];

                    if (cachedData != null)
                    {
                        var columnValues = cachedData.GetType().GetProperty("columnValues").GetValue(cachedData, null);

                        List<Dictionary<string, string>> columnValuesList = columnValues as List<Dictionary<string, string>>;

                        if (columnValuesList != null)
                        {
                            foreach (var rowValues in columnValuesList)
                            {
                                approverstatus = rowValues["APPROVE_STATUS"];
                                verifierstatus = rowValues["VERIFIER_STATUS"];
                                validatorstatus = rowValues["VALIDATOR_STATUS"];
                            }
                        }
                    }

                }

                if (strCurrentStatus.Equals("NEED MORE INFO") || strCurrentStatus.Equals("DENIED") || (strCurrentStatus.Equals("APPROVED") && approverstatus.Equals("APPROVED") && verifierstatus.Equals("VERIFIED")) || (validatorstatus.Equals("VALIDATED") || string.IsNullOrEmpty(validatorstatus)))
                {
                    if (!strCurrentStatus.Equals("DRAFT"))
                    {
                        DataTable dtTableMed = new DataTable();
                        DataTable dtTableFunct = new DataTable();
                        DataTable dtTableSpec = new DataTable();
                        DataTable dtCritical = new DataTable();
                        DataTable dtEquipment = new DataTable();
                        DataTable dtTablePast = new DataTable();
                        DataTable dtSpecialists = new DataTable();
                        DataTable dtOtStaff = new DataTable();
                        NewHistoryDetails newHistoryDetails = new NewHistoryDetails();
                        newHistoryDetails.objEmpanelCriterionData = empanelCriterion;
                        objMedicalInfrastructure.InsertEmpanelCriterion(empanelCriterion);
                        //objMedicalInfrastructure.Create_NewHistory_Id(newHistoryDetails, dtTableMed, dtTableFunct, dtTableSpec, dtCategories, dtCritical, dtEquipment, dtTablePast, dtSpecialists, dtOtStaff);

                        ViewState["GeneralInfra"] = hidGeneralInfo.Value = strRefNo;
                        //divmessage.Attributes.Add("class", "alert alert-success");                        
                        //LblInfrafacilities.Text = "Medical Infrastructure Details Have Saved For RefNo: " + strRefNo;
                        // ClientScript.RegisterStartupScript(GetType(), "Load", "<script type='text/javascript'>window.parent.location.href ='" + (QueryStringModule.Encrypt("Stage1.aspx?refno=" + ViewState["REFNO"].ToString()) + "&page=7") + "'; </script>");
                        string url = "Stage1.aspx?refno=" + strRefNo + "&HID=" + strHid;
                        string encryptedUrl = QueryStringModule.Encrypt(url);
                        encryptedUrl = encryptedUrl + "&page=7";
                        //ClientScript.RegisterStartupScript(GetType(), "Load", "<script type='text/javascript'>window.parent.location.href ='" + encryptedUrl + "';</script>");
                        ShowMessage_DOM("Medical Infrastructure Details Have Saved For RefNo: " + strRefNo, "", "",  "", "window.parent.location.href ='" + encryptedUrl + "';");

                    }
                    else
                    {
                        objMedicalInfrastructure.InsertEmpanelCriterion(empanelCriterion);
                        ViewState["GeneralInfra"] = hidGeneralInfo.Value = strRefNo;
                        //divmessage.Attributes.Add("class", "alert alert-success");                        
                       // LblInfrafacilities.Text = "Medical Infrastructure Details Have Saved For RefNo: " + strRefNo;
                        //  ClientScript.RegisterStartupScript(GetType(), "Load", "<script type='text/javascript'>window.parent.location.href ='" + (QueryStringModule.Encrypt("Stage1.aspx?refno=" + ViewState["REFNO"].ToString()) + "&page=7") + "'; </script>");
                        string url = "Stage1.aspx?refno=" + strRefNo + "&HID=" + strHid;
                        string encryptedUrl = QueryStringModule.Encrypt(url);
                        encryptedUrl = encryptedUrl + "&page=7";
                        //ClientScript.RegisterStartupScript(GetType(), "Load", "<script type='text/javascript'>window.parent.location.href ='" + encryptedUrl + "';</script>");
                        ShowMessage_DOM("Medical Infrastructure Details Have Saved For RefNo: " + strRefNo,"", "", "", "window.parent.location.href ='" + encryptedUrl + "';");
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            //divmessage.Attributes.Add("class", "alert alert-danger");
            ShowMessage_DOM("", "", "", "There seems to be network exception. Please inform the IT team.");
            //LblInfrafacilities.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            //divmessage.Attributes.Add("class", "alert alert-danger");
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
            //LblInfrafacilities.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team.";
        }
    }


    protected void btnBack_Click(object sender, EventArgs e)
    {
        //Response.Redirect(QueryStringModule.Encrypt("Stage4.aspx?refno=" + ViewState["REFNO"].ToString()));
        ClientScript.RegisterStartupScript(GetType(), "Load", "<script type='text/javascript'>window.parent.location.href ='" + (QueryStringModule.Encrypt("Stage1.aspx?refno=" + ViewState["REFNO"].ToString() + "&HID="+ ViewState["HID"].ToString()) + "&page=5") + "'; </script>");
    }

    protected void LbDocumentDownload_Click(object sender, EventArgs e)
    {
        try
        {
            LinkButton btn = (LinkButton)sender;
            string filename = btn.Text.ToString();
            LinkDownload_Click(filename);
        }
        catch (HttpException ex)
        {
            //divmessage.Attributes.Add("class", "alert alert-danger");
            ShowMessage_DOM("", "", "", "There seems to be network exception. Please inform the IT team.");
            //LblInfrafacilities.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            //divmessage.Attributes.Add("class", "alert alert-danger");
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
            //LblInfrafacilities.Text = "There seems to be an Exception." + ex.ToString();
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
            //HttpContext.Current.ApplicationInstance.CompleteRequest();
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.alert('This file does not exist.');", true);
        }
    }

    public bool ValidateGridViewFiles(string mastertypecode, GridView gv)
    {
        //File Validation
        MasterTypeBAL objMasterTypeBAL = new MasterTypeBAL();
        UnZipFile objUnZipFile = new UnZipFile();
        int upload_filelength = Convert.ToInt32(ConfigurationManager.AppSettings["upload_filelength"]);
        int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);
        int Uploadinmb = ((UploadFileMaxSize / 1024) / 1024);

        string mastertypeEntitycode = "T_18193";
        // DataTable dt = objMasterTypeBAL.GetMasterTypeData(mastertypecode, mastertypeEntitycode);
        DataTable dt = objMedicalInfrastructure.GetMasterTypeData(mastertypecode, mastertypeEntitycode);
        if (dt.Rows.Count > 0)
        {
            UploadFileMaxSize = Convert.ToInt32(dt.Rows[0]["MASTER_DATA"].ToString());
            Uploadinmb = ((UploadFileMaxSize / 1024) / 1024);
        }

        foreach (GridViewRow row in gv.Rows)
        {
            FileUpload fileDoc = ((FileUpload)row.FindControl("fbDocument1"));
            FileUpload[] FileMedicalDoc = new FileUpload[1] { fileDoc };

            foreach (FileUpload File in FileMedicalDoc)
            {
                if ((File.PostedFile != null) && (File.PostedFile.ContentLength > 0))
                {
                    if (File.PostedFile.FileName.Length > upload_filelength)
                    {
                        //divmessage.Attributes.Add("class", "alert alert-danger");
                        ShowMessage_DOM("", "", "The fileName " + File.PostedFile.FileName + " length should be less than or equal to " + upload_filelength + ". Please rename and upload...", "");
                        //LblInfrafacilities.Text = "The fileName " + File.PostedFile.FileName + " length should be less than or equal to " + upload_filelength + ". Please rename and upload...";
                        return false;
                    }
                    if ((File.PostedFile.ContentLength > 0) && (File.PostedFile.ContentLength < UploadFileMaxSize))
                    {
                        //string fileExt = System.IO.Path.GetExtension(File.PostedFile.FileName);
                        if (objUnZipFile.CheckFileExtension(File) == false)
                        {
                            //divmessage.Attributes.Add("class", "alert alert-danger");
                            ShowMessage_DOM("", "", "Only pdf, jpeg, jpg and gif File Format is Allowed.", ""); 
                            //LblInfrafacilities.Text = "Only pdf, jpeg, jpg and gif File Format is Allowed.";
                            return false;
                        }
                    }
                    else
                    {
                        //divmessage.Attributes.Add("class", "alert alert-danger");
                        ShowMessage_DOM("", "", "File cannot be uploaded...Size should be less than " + Uploadinmb + " MB.", ""); 
                       // LblInfrafacilities.Text = "File cannot be uploaded...Size should be less than " + Uploadinmb + " MB.";
                        return false;
                    }
                }
            }
        }

        return true;
    }

    protected void btnUpload_Click(object sender, EventArgs e)
    {
        try
        {
            //GridView gv = GVAccess;
            //string CommandName = "EAC";

            //string[] ArrFileNames = new string[1];
            //string[] ArrLabelNames = new string[1];
            //ArrLabelNames[0] = "FileEAS_" + (row.RowIndex + 1);

            //LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
            //FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
            //FileUpload[] files = new FileUpload[1] { file };                     

            //if (ValidateGridViewFiles("ESUNF", gv) == true)
            //{
            //    ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, Convert.ToString(ViewState["REFNO"]), Convert.ToString(ViewState["HID"]));
            //}
        }
        catch (HttpException ex)
        {
            //divmessage.Attributes.Add("class", "alert alert-danger");
            ShowMessage_DOM("", "", "", "There seems to be network exception. Please inform the IT team.");
            //LblInfrafacilities.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            //divmessage.Attributes.Add("class", "alert alert-danger");
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
            //LblInfrafacilities.Text = "There seems to be an Exception." + ex.ToString();
        }
    }

    protected void GV_Upload_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        GridViewRow gRow = (GridViewRow)((Control)e.CommandSource).NamingContainer;
        string[] command = e.CommandName.ToString().Split('_');
        //int index = Convert.ToInt32(e.CommandArgument);
        try
        {
            if (command[0].Equals("Upload"))
            {
                string REFNO = Convert.ToString(ViewState["REFNO"]).Trim();
                string strHid = Convert.ToString(ViewState["HID"]);

                LinkButton lblfile = ((LinkButton)gRow.FindControl("lblDocument1"));
                FileUpload File = ((FileUpload)gRow.FindControl("fbDocument1"));
                FileUpload[] files = new FileUpload[1] { File };

                string[] ArrFileNames = new string[1];
                string[] ArrLabelNames = new string[1];
                ArrLabelNames[0] = "File" + command[1] + "_" + (gRow.RowIndex + 1);

                if (ValidateRowFile(command[1], gRow) == true)
                {
                    ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, Convert.ToString(ViewState["REFNO"]), Convert.ToString(ViewState["HID"]));
                    lblfile.Text = ArrFileNames[0].ToString();
                }

            }
        }
        catch (HttpException ex)
        {
            //divmessage.Attributes.Add("class", "alert alert-danger");
            ShowMessage_DOM("", "", "", "There seems to be network exception. Please inform the IT team.");
            //LblInfrafacilities.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            //divmessage.Attributes.Add("class", "alert alert-danger");
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message); 
            //LblInfrafacilities.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team.";
        }
    }

    private bool ValidateRowFile(string mastertypecode, GridViewRow gRow)
    {
        UnZipFile objUnZipFile = new UnZipFile();
        int upload_filelength = Convert.ToInt32(ConfigurationManager.AppSettings["upload_filelength"]);
        int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);
        int Uploadinmb = ((UploadFileMaxSize / 1024) / 1024);

        string mastertypeEntitycode = Convert.ToString(ViewState["PAYER_CODE"]);
        //DataTable dt = objMasterTypeBAL.GetMasterTypeData(mastertypecode, mastertypeEntitycode);
        DataTable dt = objMedicalInfrastructure.GetMasterTypeData(mastertypecode, mastertypeEntitycode);
        if (dt.Rows.Count > 0)
        {
            UploadFileMaxSize = Convert.ToInt32(dt.Rows[0]["MASTER_DATA"].ToString());
            Uploadinmb = ((UploadFileMaxSize / 1024) / 1024);
        }

        LinkButton lblfile = ((LinkButton)gRow.FindControl("lblDocument1"));
        FileUpload File = ((FileUpload)gRow.FindControl("fbDocument1"));

        if ((File.PostedFile != null) && (File.PostedFile.ContentLength > 0))
        {
            if (File.PostedFile.FileName.Length > upload_filelength)
            {
                lblfile.Text = "The fileName " + File.PostedFile.FileName + " length should be less than or equal to " + upload_filelength + ". Please rename and upload...";
                return false;
            }
            if ((File.PostedFile.ContentLength > 0) && (File.PostedFile.ContentLength < UploadFileMaxSize))
            {
                //string fileExt = System.IO.Path.GetExtension(File.PostedFile.FileName);
                if (objUnZipFile.CheckFileExtension(File) == false)
                {
                    lblfile.Text = "Only pdf, jpeg, jpg and gif File Format is Allowed.";
                    return false;
                }
            }
            else
            {
                lblfile.Text = "File cannot be uploaded...Size should be less than " + Uploadinmb + " MB.";
                return false;
            }
        }
        return true;
    }
}

