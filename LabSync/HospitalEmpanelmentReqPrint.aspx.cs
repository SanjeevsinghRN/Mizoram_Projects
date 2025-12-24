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


public class MyTemplate : ITemplate
{
    #region ITemplate Members
    private string colname;
    public MyTemplate(string colname)
    {
        this.colname = colname;
    }

    public void InstantiateIn(Control container)
    {
        LinkButton lnkView = new LinkButton();
        lnkView.CommandName = "Download";
        lnkView.DataBinding += new EventHandler(this.OnDataBinding);
        container.Controls.Add(lnkView);
    }

    public void OnDataBinding(object sender, EventArgs e)
    {
        LinkButton lnkView = (LinkButton)sender;
        GridViewRow container = (GridViewRow)lnkView.NamingContainer;
        lnkView.Text = ((DataRowView)container.DataItem)[colname].ToString();
        lnkView.CommandArgument = lnkView.Text;
    }

    #endregion
}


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
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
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
                TxtPayerScheme.Text = EmpRequestInfo["HEALTHSCHEME"].ToString();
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

                //New fields added by Nithya on 24-01-2017
                lblHospSpeciality.Text = EmpRequestInfo["HOSP_SPECIALITY"].ToString();
                lblHospSubType.Text = EmpRequestInfo["HOSP_TYPE"].ToString();
                lblNABH_GOI_Standard.Text = EmpRequestInfo["NABH_GOI_STANDARD"].ToString() =="Y" ? "Yes" : "No";
                lblMD_CEO.Text = EmpRequestInfo["MD_CEO"].ToString();
                lblMDDepartment.Text = EmpRequestInfo["MD_DEPARTMENT"].ToString();   
                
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
            //if (Cache[cachkey] == null)
            //{
            objHospitalEmpanelmentBAL.DisplaySpecialistsDetailsGV(reffno, Hid);
            //}
            dt = (DataTable)Cache[cachkey];
            //GridView3.DataSource = dt;
            //GridView3.DataBind();

            //GV_Speciality.DataSource = dt;
            //GV_Speciality.DataBind();

            
            HtmlTable tblSpeciality = new HtmlTable();
            tblSpeciality.Width = "100%";

            foreach (DataRow dr in dt.Rows)
            {

                HtmlTableRow row = new HtmlTableRow();
                HtmlTableCell cell = new HtmlTableCell();
                //row.Attributes.Add("class", "card-header");
                cell.Width = "25%";

                Label lblSpecialityNameH = new Label();
                lblSpecialityNameH.Text = "Speciality";
                cell.Controls.Add(lblSpecialityNameH);
                row.Cells.Add(cell);
                tblSpeciality.Rows.Add(row);

                cell = new HtmlTableCell();
                cell.ColSpan = 3;
                cell.Width = "75%";
                string SpecialityId = dr["SPECIALITY_ID"].ToString();
                Label lblSpeciality = new Label();
                lblSpeciality.Text = dr["SPECIALITYNAME"].ToString();
                cell.Controls.Add(lblSpeciality);
                row.Cells.Add(cell);
                tblSpeciality.Rows.Add(row);

                /////////////


                if (lblHospSubType.Text.ToString().ToLower() == "medical college hospital")
                {
                    row = new HtmlTableRow();
                    cell = new HtmlTableCell();
                    row.Attributes.Add("class", "card-header");
                    cell.Width = "25%";

                    cell = new HtmlTableCell();
                    cell.Width = "25%";
                    Label lblHodNameH = new Label();
                    lblHodNameH.Text = "HOD Name";
                    cell.Controls.Add(lblHodNameH);
                    row.Cells.Add(cell);
                    tblSpeciality.Rows.Add(row);

                    cell = new HtmlTableCell();
                    cell.Width = "25%";
                    Label lblHodRegNoH = new Label();
                    lblHodRegNoH.Text = "HOD Reg No";
                    cell.Controls.Add(lblHodRegNoH);
                    row.Cells.Add(cell);
                    tblSpeciality.Rows.Add(row);

                    cell = new HtmlTableCell();
                    cell.Width = "25%";
                    Label lblHodQualiH = new Label();
                    lblHodQualiH.Text = "HOD Qualification";
                    cell.Controls.Add(lblHodQualiH);
                    row.Cells.Add(cell);
                    tblSpeciality.Rows.Add(row);

                    cell = new HtmlTableCell();
                    cell.Width = "25%";
                    cell.InnerHtml = "";
                    row.Cells.Add(cell);
                    tblSpeciality.Rows.Add(row);
                    //////////////////

                    row = new HtmlTableRow();
                    cell = new HtmlTableCell();
                    Label lblSpecialistName = new Label();
                    lblSpecialistName.Text = dr["SPECIALIST_NAME"].ToString();
                    cell.Controls.Add(lblSpecialistName);
                    row.Cells.Add(cell);
                    tblSpeciality.Rows.Add(row);

                    cell = new HtmlTableCell();
                    Label lblHodRegNo = new Label();
                    lblHodRegNo.Text = dr["REGISTRATION_NO"].ToString();
                    cell.Controls.Add(lblHodRegNo);
                    row.Cells.Add(cell);
                    tblSpeciality.Rows.Add(row);

                    cell = new HtmlTableCell();
                    Label lblHodQuali = new Label();
                    lblHodQuali.Text = dr["QUALIFICATION"].ToString();
                    cell.Controls.Add(lblHodQuali);
                    row.Cells.Add(cell);
                    tblSpeciality.Rows.Add(row);

                    cell = new HtmlTableCell();
                    cell.Width = "25%";
                    cell.InnerHtml = "";
                    row.Cells.Add(cell);
                    tblSpeciality.Rows.Add(row);
                    ////////////

                    row = new HtmlTableRow();
                    cell = new HtmlTableCell();
                    row.Attributes.Add("class", "card-header");
                    cell.Width = "25%";

                    Label lblYrsH = new Label();
                    lblYrsH.Text = "Experience Years";
                    cell.Controls.Add(lblYrsH);
                    row.Cells.Add(cell);
                    tblSpeciality.Rows.Add(row);

                    cell = new HtmlTableCell();
                    cell.Width = "25%";
                    Label lblCasesH = new Label();
                    lblCasesH.Text = "#Cases handled ";
                    cell.Controls.Add(lblCasesH);
                    row.Cells.Add(cell);
                    tblSpeciality.Rows.Add(row);

                    cell = new HtmlTableCell();
                    cell.Width = "25%";
                    Label lblHodContractTypeH = new Label();
                    lblHodContractTypeH.Text = "Contract Type";
                    cell.Controls.Add(lblHodContractTypeH);
                    row.Cells.Add(cell);
                    tblSpeciality.Rows.Add(row);

                    cell = new HtmlTableCell();
                    cell.Width = "25%";
                    Label lblHodMobileH = new Label();
                    lblHodMobileH.Text = "Mobile Number";
                    cell.Controls.Add(lblHodMobileH);
                    row.Cells.Add(cell);
                    tblSpeciality.Rows.Add(row);
                    //////////////////

                    row = new HtmlTableRow();
                    cell = new HtmlTableCell();
                    Label lblExp = new Label();
                    lblExp.Text = dr["EXPERIENCE"].ToString();
                    cell.Controls.Add(lblExp);
                    row.Cells.Add(cell);
                    tblSpeciality.Rows.Add(row);

                    cell = new HtmlTableCell();
                    Label lblCases = new Label();
                    lblCases.Text = dr["NO_CASES_HANDLED"].ToString();
                    cell.Controls.Add(lblCases);
                    row.Cells.Add(cell);
                    tblSpeciality.Rows.Add(row);

                    cell = new HtmlTableCell();
                    Label lblContractType = new Label();
                    lblContractType.Text = dr["CONTRACT_TYPE"].ToString();
                    cell.Controls.Add(lblContractType);
                    row.Cells.Add(cell);
                    tblSpeciality.Rows.Add(row);

                    cell = new HtmlTableCell();
                    Label lblHodMobile = new Label();
                    lblHodMobile.Text = dr["MOBILE_NO"].ToString();
                    cell.Controls.Add(lblHodMobile);
                    row.Cells.Add(cell);
                    tblSpeciality.Rows.Add(row);

                    //////////////////////

                    row = new HtmlTableRow();
                    cell = new HtmlTableCell();
                    row.Attributes.Add("class", "card-header");
                    cell.Width = "25%";

                    Label lblHodOphH = new Label();
                    lblHodOphH.Text = "Other practicing hospitals";
                    cell.Controls.Add(lblHodOphH);
                    row.Cells.Add(cell);
                    tblSpeciality.Rows.Add(row);

                    cell = new HtmlTableCell();
                    cell.Width = "25%";
                    Label lblHodCertiH = new Label();
                    lblHodCertiH.Text = "Registration/Speciality Certificate ";
                    cell.Controls.Add(lblHodCertiH);
                    row.Cells.Add(cell);
                    tblSpeciality.Rows.Add(row);

                    cell = new HtmlTableCell();
                    cell.Width = "25%";
                    cell.ColSpan = 2;
                    Label lblHodRemarksH = new Label();
                    lblHodRemarksH.Text = "Remarks";
                    cell.Controls.Add(lblHodRemarksH);
                    row.Cells.Add(cell);
                    tblSpeciality.Rows.Add(row);

                    //////////////////

                    row = new HtmlTableRow();
                    cell = new HtmlTableCell();
                    Label lblOtherHP = new Label();
                    lblOtherHP.Text = dr["SPECIALIST_OTHER_PRACTICING_HOSPITALS"].ToString();
                    cell.Controls.Add(lblOtherHP);
                    row.Cells.Add(cell);
                    tblSpeciality.Rows.Add(row);

                    cell = new HtmlTableCell();
                    LinkButton lblHodCerti = new LinkButton();
                    lblHodCerti.ID = "lb_" + SpecialityId;
                    lblHodCerti.Click += new EventHandler(LbSignedAppForm_Click);
                    lblHodCerti.Text = dr["SPECIALIST_CERTIFICATE"].ToString();
                    cell.Controls.Add(lblHodCerti);
                    row.Cells.Add(cell);
                    tblSpeciality.Rows.Add(row);

                    //ScriptManager.GetCurrent(Page).RegisterAsyncPostBackControl(lblHodCerti);
                    //UpdatePanelSpeciality.Update();

                    //AsyncPostBackTrigger trigger = new AsyncPostBackTrigger();
                    //trigger.ControlID = lblHodCerti.ID;
                    //trigger.EventName = "Click";
                    //UpdatePanelSpeciality.Triggers.Add(trigger);    


                    cell = new HtmlTableCell();
                    cell.ColSpan = 2;
                    Label lblHodRemarks = new Label();
                    lblHodRemarks.Text = dr["SPECIALIST_REMARKS"].ToString();
                    cell.Controls.Add(lblHodRemarks);
                    row.Cells.Add(cell);
                    tblSpeciality.Rows.Add(row);


                }

                row = new HtmlTableRow();
                cell = new HtmlTableCell();
                //row.Attributes.Add("class", "card-header");
                cell.Width = "25%";
                cell.ColSpan = 2;
                Label lblIcu = new Label();
                lblIcu.Text = "Intensive Care Unit Available (YES/NO)";
                cell.Controls.Add(lblIcu);
                row.Cells.Add(cell);
                tblSpeciality.Rows.Add(row);

                cell = new HtmlTableCell();
                cell.ColSpan = 2;
                Label lblHodIcu = new Label();
                lblHodIcu.Text = dr["ICU"].ToString() == "1" ? "Yes" : "No";
                cell.Controls.Add(lblHodIcu);
                row.Cells.Add(cell);
                tblSpeciality.Rows.Add(row);


                ///////////////////////

                Label lblCriteria = new Label();
                lblCriteria.Text = "Criteria Details of " + dr["SPECIALITYNAME"].ToString();
                row = new HtmlTableRow();
                cell = new HtmlTableCell();
                cell.ColSpan = 4;
                row.Attributes.Add("class", "card-header");
                cell.Controls.Add(lblCriteria);
                row.Cells.Add(cell);
                tblSpeciality.Rows.Add(row);


                DataTable dtCriteria = objHospitalEmpanelmentBAL.getSpecialityCriteria(reffno, Hid, SpecialityId);
                dtCriteria.Columns.Remove("CRITERIAID");
                dtCriteria.Columns.Remove("SPECIALITYID");
                dtCriteria.Columns.Remove("REFNO");
                dtCriteria.Columns.Remove("HID");

                GridView GV_SpecialityCriteria = new GridView();
                GV_SpecialityCriteria.Width = Unit.Percentage(100);
                GV_SpecialityCriteria.HeaderStyle.CssClass = "card-header";
                GV_SpecialityCriteria.AlternatingRowStyle.BackColor = System.Drawing.Color.GhostWhite;

                GV_SpecialityCriteria.DataSource = dtCriteria;
                GV_SpecialityCriteria.DataBind();

                row = new HtmlTableRow();
                cell = new HtmlTableCell();
                cell.ColSpan = 4;
                cell.Controls.Add(GV_SpecialityCriteria);
                row.Cells.Add(cell);
                tblSpeciality.Rows.Add(row);
                ///////////////////////////////////////////

                Label lblProc = new Label();
                lblProc.Text = "Procedure Details of " + dr["SPECIALITYNAME"].ToString();
                row = new HtmlTableRow();
                cell = new HtmlTableCell();
                cell.ColSpan = 4;
                row.Attributes.Add("class", "card-header");
                cell.Controls.Add(lblProc);
                row.Cells.Add(cell);
                tblSpeciality.Rows.Add(row);

                DataTable dtProc = objHospitalEmpanelmentBAL.getSpecialityProcedure(reffno, Hid, SpecialityId);
                dtProc.Columns.Remove("PROCEDUREID");
                dtProc.Columns.Remove("SPECIALITYID");
                dtProc.Columns.Remove("REFNO");
                dtProc.Columns.Remove("HID");

                GridView GV_SpecialityProc = new GridView();
                GV_SpecialityProc.Width = Unit.Percentage(100);
                GV_SpecialityProc.HeaderStyle.CssClass = "card-header";
                GV_SpecialityProc.AlternatingRowStyle.BackColor = System.Drawing.Color.GhostWhite;

                string strValue = "No";
                string expression = "AVAILABLE='" + strValue + "'";
                DataRow[] foundRows = dtProc.Select(expression);
                for (int i = 0; i < foundRows.Length; i++)
                {
                    foundRows[i].Delete();
                }
                dtProc.AcceptChanges();

                GV_SpecialityProc.DataSource = dtProc;
                GV_SpecialityProc.DataBind();
                row = new HtmlTableRow();
                cell = new HtmlTableCell();
                //row.Attributes.Add("class", "card-header");
                cell.ColSpan = 4;
                cell.Controls.Add(GV_SpecialityProc);
                row.Cells.Add(cell);
                tblSpeciality.Rows.Add(row);

                //////////////
                Label lblUnit1 = new Label();
                lblUnit1.Text = "Unit 1 Details of " + dr["SPECIALITYNAME"].ToString();
                row = new HtmlTableRow();
                cell = new HtmlTableCell();
                cell.ColSpan = 4;
                //cell.Attributes.Add("class", "card-header");
                cell.Controls.Add(lblUnit1);
                row.Cells.Add(cell);
                tblSpeciality.Rows.Add(row);

                DataTable dtUnit1 = objHospitalEmpanelmentBAL.getSpecialityUnit(reffno, Hid, SpecialityId, "Unit1");
                //strValue = "-1";
                //expression = "Column1='" + strValue + "'";
                //foundRows = dtUnit1.Select(expression);
                //for (int i = 0; i < foundRows.Length; i++)
                //{
                //    foundRows[i]["Column1"] = "";
                //}
                //dtUnit1.AcceptChanges();


                GridView GV_Unit1 = new GridView();
                GV_Unit1.Width = Unit.Percentage(100);
                GV_Unit1.HeaderStyle.CssClass = "card-header";
                GV_Unit1.AlternatingRowStyle.BackColor = System.Drawing.Color.GhostWhite;
                GV_Unit1.AutoGenerateColumns = false;
                GV_Unit1.RowCommand += new GridViewCommandEventHandler(Link_RowCommand);

                BoundField b = new BoundField();
                b.DataField = "DESIGNATION_NAME";
                b.HeaderText = @"Designation";
                GV_Unit1.Columns.Add(b);

                b = new BoundField();
                b.DataField = "Column2";
                b.HeaderText = @"Name";
                GV_Unit1.Columns.Add(b);

                b = new BoundField();
                b.DataField = "Column3";
                b.HeaderText = @"Registration Number";
                GV_Unit1.Columns.Add(b);

                b = new BoundField();
                b.DataField = "Column4";
                b.HeaderText = @"Qualification";
                GV_Unit1.Columns.Add(b);

                b = new BoundField();
                b.DataField = "Column5";
                b.HeaderText = @"Other practicing hospitals";
                GV_Unit1.Columns.Add(b);

                TemplateField tf = new TemplateField();
                tf.HeaderText = "Document";
                tf.ItemTemplate = new MyTemplate("Column6");
                GV_Unit1.Columns.Add(tf);

                GV_Unit1.DataSource = dtUnit1;
                GV_Unit1.DataBind();

                row = new HtmlTableRow();
                cell = new HtmlTableCell();
                cell.ColSpan = 4;
                cell.Controls.Add(GV_Unit1);
                row.Cells.Add(cell);
                tblSpeciality.Rows.Add(row);

                //////////////
                dtUnit1 = objHospitalEmpanelmentBAL.getSpecialityUnit(reffno, Hid, SpecialityId, "Unit2");
                if (dtUnit1.Rows.Count > 0)
                {
                    Label lblUnit2 = new Label();
                    lblUnit2.Text = "Unit 2 Details of " + dr["SPECIALITYNAME"].ToString();
                    row = new HtmlTableRow();
                    cell = new HtmlTableCell();
                    cell.ColSpan = 4;
                    cell.Attributes.Add("class", "card-header");
                    cell.Controls.Add(lblUnit2);
                    row.Cells.Add(cell);
                    tblSpeciality.Rows.Add(row);

                    GV_Unit1 = new GridView();
                    GV_Unit1.Width = Unit.Percentage(100);
                    GV_Unit1.HeaderStyle.CssClass = "card-header";
                    GV_Unit1.AlternatingRowStyle.BackColor = System.Drawing.Color.GhostWhite;
                    GV_Unit1.AutoGenerateColumns = false;
                    GV_Unit1.RowCommand += new GridViewCommandEventHandler(Link_RowCommand);

                    b = new BoundField();
                    b.DataField = "DESIGNATION_NAME";
                    b.HeaderText = @"Designation";
                    GV_Unit1.Columns.Add(b);

                    b = new BoundField();
                    b.DataField = "Column2";
                    b.HeaderText = @"Name";
                    GV_Unit1.Columns.Add(b);

                    b = new BoundField();
                    b.DataField = "Column3";
                    b.HeaderText = @"Registration Number";
                    GV_Unit1.Columns.Add(b);

                    b = new BoundField();
                    b.DataField = "Column4";
                    b.HeaderText = @"Qualification";
                    GV_Unit1.Columns.Add(b);

                    b = new BoundField();
                    b.DataField = "Column5";
                    b.HeaderText = @"Other practicing hospitals";
                    GV_Unit1.Columns.Add(b);

                    tf = new TemplateField();
                    tf.HeaderText = "Document";
                    tf.ItemTemplate = new MyTemplate("Column6");
                    GV_Unit1.Columns.Add(tf);

                    GV_Unit1.DataSource = dtUnit1;
                    GV_Unit1.DataBind();

                    row = new HtmlTableRow();
                    cell = new HtmlTableCell();
                    cell.ColSpan = 4;
                    cell.Controls.Add(GV_Unit1);
                    row.Cells.Add(cell);
                    tblSpeciality.Rows.Add(row);
                }

                dtUnit1 = objHospitalEmpanelmentBAL.getSpecialityUnit(reffno, Hid, SpecialityId, "Unit3");
                if (dtUnit1.Rows.Count > 0)
                {
                    Label lblUnit2 = new Label();
                    lblUnit2.Text = "Unit 3 Details of " + dr["SPECIALITYNAME"].ToString();
                    row = new HtmlTableRow();
                    cell = new HtmlTableCell();
                    cell.ColSpan = 4;
                    cell.Attributes.Add("class", "card-header");
                    cell.Controls.Add(lblUnit2);
                    row.Cells.Add(cell);
                    tblSpeciality.Rows.Add(row);

                    GV_Unit1 = new GridView();
                    GV_Unit1.Width = Unit.Percentage(100);
                    GV_Unit1.HeaderStyle.CssClass = "card-header";
                    GV_Unit1.AlternatingRowStyle.BackColor = System.Drawing.Color.GhostWhite;
                    GV_Unit1.AutoGenerateColumns = false;
                    GV_Unit1.RowCommand += new GridViewCommandEventHandler(Link_RowCommand);

                    b = new BoundField();
                    b.DataField = "DESIGNATION_NAME";
                    b.HeaderText = @"Designation";
                    GV_Unit1.Columns.Add(b);

                    b = new BoundField();
                    b.DataField = "Column2";
                    b.HeaderText = @"Name";
                    GV_Unit1.Columns.Add(b);

                    b = new BoundField();
                    b.DataField = "Column3";
                    b.HeaderText = @"Registration Number";
                    GV_Unit1.Columns.Add(b);

                    b = new BoundField();
                    b.DataField = "Column4";
                    b.HeaderText = @"Qualification";
                    GV_Unit1.Columns.Add(b);

                    b = new BoundField();
                    b.DataField = "Column5";
                    b.HeaderText = @"Other practicing hospitals";
                    GV_Unit1.Columns.Add(b);

                    tf = new TemplateField();
                    tf.HeaderText = "Document";
                    tf.ItemTemplate = new MyTemplate("Column6");
                    GV_Unit1.Columns.Add(tf);

                    GV_Unit1.DataSource = dtUnit1;
                    GV_Unit1.DataBind();

                    row = new HtmlTableRow();
                    cell = new HtmlTableCell();
                    cell.ColSpan = 4;
                    cell.Controls.Add(GV_Unit1);
                    row.Cells.Add(cell);
                    tblSpeciality.Rows.Add(row);
                }

                dtUnit1 = objHospitalEmpanelmentBAL.getSpecialityUnit(reffno, Hid, SpecialityId, "Unit4");
                if (dtUnit1.Rows.Count > 0)
                {
                    Label lblUnit2 = new Label();
                    lblUnit2.Text = "Unit 4 Details of " + dr["SPECIALITYNAME"].ToString();
                    row = new HtmlTableRow();
                    cell = new HtmlTableCell();
                    cell.ColSpan = 4;
                    cell.Attributes.Add("class", "card-header");
                    cell.Controls.Add(lblUnit2);
                    row.Cells.Add(cell);
                    tblSpeciality.Rows.Add(row);

                    GV_Unit1 = new GridView();
                    GV_Unit1.Width = Unit.Percentage(100);
                    GV_Unit1.HeaderStyle.CssClass = "card-header";
                    GV_Unit1.AlternatingRowStyle.BackColor = System.Drawing.Color.GhostWhite;
                    GV_Unit1.AutoGenerateColumns = false;
                    GV_Unit1.RowCommand += new GridViewCommandEventHandler(Link_RowCommand);

                    b = new BoundField();
                    b.DataField = "DESIGNATION_NAME";
                    b.HeaderText = @"Designation";
                    GV_Unit1.Columns.Add(b);

                    b = new BoundField();
                    b.DataField = "Column2";
                    b.HeaderText = @"Name";
                    GV_Unit1.Columns.Add(b);

                    b = new BoundField();
                    b.DataField = "Column3";
                    b.HeaderText = @"Registration Number";
                    GV_Unit1.Columns.Add(b);

                    b = new BoundField();
                    b.DataField = "Column4";
                    b.HeaderText = @"Qualification";
                    GV_Unit1.Columns.Add(b);

                    b = new BoundField();
                    b.DataField = "Column5";
                    b.HeaderText = @"Other practicing hospitals";
                    GV_Unit1.Columns.Add(b);

                    tf = new TemplateField();
                    tf.HeaderText = "Document";
                    tf.ItemTemplate = new MyTemplate("Column6");
                    GV_Unit1.Columns.Add(tf);

                    GV_Unit1.DataSource = dtUnit1;
                    GV_Unit1.DataBind();

                    row = new HtmlTableRow();
                    cell = new HtmlTableCell();
                    cell.ColSpan = 4;
                    cell.Controls.Add(GV_Unit1);
                    row.Cells.Add(cell);
                    tblSpeciality.Rows.Add(row);
                }

                dtUnit1 = objHospitalEmpanelmentBAL.getSpecialityUnit(reffno, Hid, SpecialityId, "Unit5");
                if (dtUnit1.Rows.Count > 0)
                {
                    Label lblUnit2 = new Label();
                    lblUnit2.Text = "Unit 5 Details of " + dr["SPECIALITYNAME"].ToString();
                    row = new HtmlTableRow();
                    cell = new HtmlTableCell();
                    cell.ColSpan = 4;
                    cell.Attributes.Add("class", "card-header");
                    cell.Controls.Add(lblUnit2);
                    row.Cells.Add(cell);
                    tblSpeciality.Rows.Add(row);

                    GV_Unit1 = new GridView();
                    GV_Unit1.Width = Unit.Percentage(100);
                    GV_Unit1.HeaderStyle.CssClass = "card-header";
                    GV_Unit1.AlternatingRowStyle.BackColor = System.Drawing.Color.GhostWhite;
                    GV_Unit1.AutoGenerateColumns = false;
                    GV_Unit1.RowCommand += new GridViewCommandEventHandler(Link_RowCommand);

                    b = new BoundField();
                    b.DataField = "DESIGNATION_NAME";
                    b.HeaderText = @"Designation";
                    GV_Unit1.Columns.Add(b);

                    b = new BoundField();
                    b.DataField = "Column2";
                    b.HeaderText = @"Name";
                    GV_Unit1.Columns.Add(b);

                    b = new BoundField();
                    b.DataField = "Column3";
                    b.HeaderText = @"Registration Number";
                    GV_Unit1.Columns.Add(b);

                    b = new BoundField();
                    b.DataField = "Column4";
                    b.HeaderText = @"Qualification";
                    GV_Unit1.Columns.Add(b);

                    b = new BoundField();
                    b.DataField = "Column5";
                    b.HeaderText = @"Other practicing hospitals";
                    GV_Unit1.Columns.Add(b);

                    tf = new TemplateField();
                    tf.HeaderText = "Document";
                    tf.ItemTemplate = new MyTemplate("Column6");
                    GV_Unit1.Columns.Add(tf);

                    GV_Unit1.DataSource = dtUnit1;
                    GV_Unit1.DataBind();

                    row = new HtmlTableRow();
                    cell = new HtmlTableCell();
                    cell.ColSpan = 4;
                    cell.Controls.Add(GV_Unit1);
                    row.Cells.Add(cell);
                    tblSpeciality.Rows.Add(row);
                }

                dtUnit1 = objHospitalEmpanelmentBAL.getSpecialityUnit(reffno, Hid, SpecialityId, "Unit6");
                if (dtUnit1.Rows.Count > 0)
                {
                    Label lblUnit2 = new Label();
                    lblUnit2.Text = "Unit 6 Details of " + dr["SPECIALITYNAME"].ToString();
                    row = new HtmlTableRow();
                    cell = new HtmlTableCell();
                    cell.ColSpan = 4;
                    cell.Attributes.Add("class", "card-header");
                    cell.Controls.Add(lblUnit2);
                    row.Cells.Add(cell);
                    tblSpeciality.Rows.Add(row);

                    GV_Unit1 = new GridView();
                    GV_Unit1.Width = Unit.Percentage(100);
                    GV_Unit1.HeaderStyle.CssClass = "card-header";
                    GV_Unit1.AlternatingRowStyle.BackColor = System.Drawing.Color.GhostWhite;
                    GV_Unit1.AutoGenerateColumns = false;
                    GV_Unit1.RowCommand += new GridViewCommandEventHandler(Link_RowCommand);

                    b = new BoundField();
                    b.DataField = "DESIGNATION_NAME";
                    b.HeaderText = @"Designation";
                    GV_Unit1.Columns.Add(b);

                    b = new BoundField();
                    b.DataField = "Column2";
                    b.HeaderText = @"Name";
                    GV_Unit1.Columns.Add(b);

                    b = new BoundField();
                    b.DataField = "Column3";
                    b.HeaderText = @"Registration Number";
                    GV_Unit1.Columns.Add(b);

                    b = new BoundField();
                    b.DataField = "Column4";
                    b.HeaderText = @"Qualification";
                    GV_Unit1.Columns.Add(b);

                    b = new BoundField();
                    b.DataField = "Column5";
                    b.HeaderText = @"Other practicing hospitals";
                    GV_Unit1.Columns.Add(b);

                    tf = new TemplateField();
                    tf.HeaderText = "Document";
                    tf.ItemTemplate = new MyTemplate("Column6");
                    GV_Unit1.Columns.Add(tf);

                    GV_Unit1.DataSource = dtUnit1;
                    GV_Unit1.DataBind();

                    row = new HtmlTableRow();
                    cell = new HtmlTableCell();
                    cell.ColSpan = 4;
                    cell.Controls.Add(GV_Unit1);
                    row.Cells.Add(cell);
                    tblSpeciality.Rows.Add(row);
                }

                dtUnit1 = objHospitalEmpanelmentBAL.getSpecialityUnit(reffno, Hid, SpecialityId, "Unit7");
                if (dtUnit1.Rows.Count > 0)
                {
                    Label lblUnit2 = new Label();
                    lblUnit2.Text = "Unit 7 Details of " + dr["SPECIALITYNAME"].ToString();
                    row = new HtmlTableRow();
                    cell = new HtmlTableCell();
                    cell.ColSpan = 4;
                    cell.Attributes.Add("class", "card-header");
                    cell.Controls.Add(lblUnit2);
                    row.Cells.Add(cell);
                    tblSpeciality.Rows.Add(row);

                    GV_Unit1 = new GridView();
                    GV_Unit1.Width = Unit.Percentage(100);
                    GV_Unit1.HeaderStyle.CssClass = "card-header";
                    GV_Unit1.AlternatingRowStyle.BackColor = System.Drawing.Color.GhostWhite;
                    GV_Unit1.AutoGenerateColumns = false;
                    GV_Unit1.RowCommand += new GridViewCommandEventHandler(Link_RowCommand);

                    b = new BoundField();
                    b.DataField = "DESIGNATION_NAME";
                    b.HeaderText = @"Designation";
                    GV_Unit1.Columns.Add(b);

                    b = new BoundField();
                    b.DataField = "Column2";
                    b.HeaderText = @"Name";
                    GV_Unit1.Columns.Add(b);

                    b = new BoundField();
                    b.DataField = "Column3";
                    b.HeaderText = @"Registration Number";
                    GV_Unit1.Columns.Add(b);

                    b = new BoundField();
                    b.DataField = "Column4";
                    b.HeaderText = @"Qualification";
                    GV_Unit1.Columns.Add(b);

                    b = new BoundField();
                    b.DataField = "Column5";
                    b.HeaderText = @"Other practicing hospitals";
                    GV_Unit1.Columns.Add(b);

                    tf = new TemplateField();
                    tf.HeaderText = "Document";
                    tf.ItemTemplate = new MyTemplate("Column6");
                    GV_Unit1.Columns.Add(tf);

                    GV_Unit1.DataSource = dtUnit1;
                    GV_Unit1.DataBind();

                    row = new HtmlTableRow();
                    cell = new HtmlTableCell();
                    cell.ColSpan = 4;
                    cell.Controls.Add(GV_Unit1);
                    row.Cells.Add(cell);
                    tblSpeciality.Rows.Add(row);
                }
                //////////////////
                DataTable dtIcu1 = objHospitalEmpanelmentBAL.getSpecialityICU(reffno, Hid, SpecialityId, "ICU", "ICU - Intensivist");
                if (dtIcu1.Rows.Count > 0)
                {
                    Label lblIcu1 = new Label();
                    lblIcu1.Text = "ICU - Intensivist Details of " + dr["SPECIALITYNAME"].ToString();
                    row = new HtmlTableRow();
                    cell = new HtmlTableCell();
                    cell.ColSpan = 4;
                    cell.Attributes.Add("class", "card-header");
                    cell.Controls.Add(lblIcu1);
                    row.Cells.Add(cell);
                    tblSpeciality.Rows.Add(row);

                    //dtIcu1.Columns.Remove("RowNumber");
                    //dtIcu1.Columns["Column1"].ColumnName = "Name";
                    //dtIcu1.Columns["Column2"].ColumnName = "Registration Number";
                    //dtIcu1.Columns["Column3"].ColumnName = "Qualification";
                    //dtIcu1.Columns["Column4"].ColumnName = "Other practicing hospitals";
                    //dtIcu1.Columns["Column5"].ColumnName = "Document";

                    //GridView GV_Icu1 = new GridView();
                    //GV_Icu1.Width = Unit.Percentage(100);
                    //GV_Icu1.HeaderStyle.CssClass = "card-header";
                    //GV_Icu1.AlternatingRowStyle.BackColor = System.Drawing.Color.GhostWhite;
                    //GV_Icu1.DataSource = dtIcu1;
                    //GV_Icu1.DataBind();
                    //row = new HtmlTableRow();
                    //cell = new HtmlTableCell();
                    //cell.ColSpan = 4;
                    //cell.Controls.Add(GV_Icu1);
                    //row.Cells.Add(cell);
                    //tblSpeciality.Rows.Add(row);

                    GV_Unit1 = new GridView();
                    GV_Unit1.Width = Unit.Percentage(100);
                    GV_Unit1.HeaderStyle.CssClass = "card-header";
                    GV_Unit1.AlternatingRowStyle.BackColor = System.Drawing.Color.GhostWhite;
                    GV_Unit1.AutoGenerateColumns = false;
                    GV_Unit1.RowCommand += new GridViewCommandEventHandler(Link_RowCommand);

                    b = new BoundField();
                    b.DataField = "Column1";
                    b.HeaderText = @"Name";
                    GV_Unit1.Columns.Add(b);

                    b = new BoundField();
                    b.DataField = "Column2";
                    b.HeaderText = @"Registration Number";
                    GV_Unit1.Columns.Add(b);

                    b = new BoundField();
                    b.DataField = "Column3";
                    b.HeaderText = @"Qualification";
                    GV_Unit1.Columns.Add(b);

                    b = new BoundField();
                    b.DataField = "Column4";
                    b.HeaderText = @"Other practicing hospitals";
                    GV_Unit1.Columns.Add(b);

                    tf = new TemplateField();
                    tf.HeaderText = "Document";
                    tf.ItemTemplate = new MyTemplate("Column5");
                    GV_Unit1.Columns.Add(tf);

                    GV_Unit1.DataSource = dtIcu1;
                    GV_Unit1.DataBind();

                    row = new HtmlTableRow();
                    cell = new HtmlTableCell();
                    cell.ColSpan = 4;
                    cell.Controls.Add(GV_Unit1);
                    row.Cells.Add(cell);
                    tblSpeciality.Rows.Add(row);
                }
                ////////////
                dtIcu1 = objHospitalEmpanelmentBAL.getSpecialityICU(reffno, Hid, SpecialityId, "ICU", "ICU - Staff");
                if (dtIcu1.Rows.Count > 0)
                {
                    Label lblIcu2 = new Label();
                    lblIcu2.Text = "ICU - Staff Details of " + dr["SPECIALITYNAME"].ToString();
                    row = new HtmlTableRow();
                    cell = new HtmlTableCell();
                    cell.ColSpan = 4;
                    cell.Attributes.Add("class", "card-header");
                    cell.Controls.Add(lblIcu2);
                    row.Cells.Add(cell);
                    tblSpeciality.Rows.Add(row);

                    GV_Unit1 = new GridView();
                    GV_Unit1.Width = Unit.Percentage(100);
                    GV_Unit1.HeaderStyle.CssClass = "card-header";
                    GV_Unit1.AlternatingRowStyle.BackColor = System.Drawing.Color.GhostWhite;
                    GV_Unit1.AutoGenerateColumns = false;
                    GV_Unit1.RowCommand += new GridViewCommandEventHandler(Link_RowCommand);

                    b = new BoundField();
                    b.DataField = "Column1";
                    b.HeaderText = @"Name";
                    GV_Unit1.Columns.Add(b);

                    b = new BoundField();
                    b.DataField = "Column2";
                    b.HeaderText = @"Registration Number";
                    GV_Unit1.Columns.Add(b);

                    b = new BoundField();
                    b.DataField = "Column3";
                    b.HeaderText = @"Qualification";
                    GV_Unit1.Columns.Add(b);

                    b = new BoundField();
                    b.DataField = "Column4";
                    b.HeaderText = @"Other practicing hospitals";
                    GV_Unit1.Columns.Add(b);

                    tf = new TemplateField();
                    tf.HeaderText = "Document";
                    tf.ItemTemplate = new MyTemplate("Column5");
                    GV_Unit1.Columns.Add(tf);

                    GV_Unit1.DataSource = dtIcu1;
                    GV_Unit1.DataBind();

                    row = new HtmlTableRow();
                    cell = new HtmlTableCell();
                    cell.ColSpan = 4;
                    cell.Controls.Add(GV_Unit1);
                    row.Cells.Add(cell);
                    tblSpeciality.Rows.Add(row);
                }

                ///Documents
                row = new HtmlTableRow();
                cell = new HtmlTableCell();
                row.Attributes.Add("class", "card-header");
                cell.Width = "25%";

                Label lbldocH = new Label();
                lbldocH.Text = "Document";
                cell.Controls.Add(lbldocH);
                row.Cells.Add(cell);
                tblSpeciality.Rows.Add(row);

                cell = new HtmlTableCell();
                cell.Width = "25%";
                Label lbldocNameH = new Label();
                lbldocNameH.Text = "File Name";
                cell.Controls.Add(lbldocNameH);
                row.Cells.Add(cell);
                tblSpeciality.Rows.Add(row);

                cell = new HtmlTableCell();
                cell.Width = "25%";
                cell.ColSpan = 2;
                Label lblDocRemarksH = new Label();
                lblDocRemarksH.Text = "Remarks";
                cell.Controls.Add(lblDocRemarksH);
                row.Cells.Add(cell);
                tblSpeciality.Rows.Add(row);

                //////////////////

                row = new HtmlTableRow();
                cell = new HtmlTableCell();
                Label lbldoc = new Label();
                lbldoc.Text = "Document 1";
                cell.Controls.Add(lbldoc);
                row.Cells.Add(cell);
                tblSpeciality.Rows.Add(row);

                cell = new HtmlTableCell();
                LinkButton lblDocFilename = new LinkButton();
                lblDocFilename.Click += LbSignedAppForm_Click;
                lblDocFilename.Text = dr["DOCUEMNT1"].ToString();
                cell.Controls.Add(lblDocFilename);
                row.Cells.Add(cell);
                tblSpeciality.Rows.Add(row);

                cell = new HtmlTableCell();
                cell.ColSpan = 2;
                Label lbldocRemarks = new Label();
                lbldocRemarks.Text = dr["DOCUEMNT1_REMARKS"].ToString();
                cell.Controls.Add(lbldocRemarks);
                row.Cells.Add(cell);
                tblSpeciality.Rows.Add(row);

                //////////////////

                row = new HtmlTableRow();
                cell = new HtmlTableCell();
                lbldoc = new Label();
                lbldoc.Text = "Document 2";
                cell.Controls.Add(lbldoc);
                row.Cells.Add(cell);
                tblSpeciality.Rows.Add(row);

                cell = new HtmlTableCell();
                lblDocFilename = new LinkButton();
                lblDocFilename.Click += LbSignedAppForm_Click;
                lblDocFilename.Text = dr["DOCUEMNT2"].ToString();
                cell.Controls.Add(lblDocFilename);
                row.Cells.Add(cell);
                tblSpeciality.Rows.Add(row);

                cell = new HtmlTableCell();
                cell.ColSpan = 2;
                lbldocRemarks = new Label();
                lbldocRemarks.Text = dr["DOCUEMNT2_REMARKS"].ToString();
                cell.Controls.Add(lbldocRemarks);
                row.Cells.Add(cell);
                tblSpeciality.Rows.Add(row);

                //////////////////

                row = new HtmlTableRow();
                cell = new HtmlTableCell();
                lbldoc = new Label();
                lbldoc.Text = "Document 3";
                cell.Controls.Add(lbldoc);
                row.Cells.Add(cell);
                tblSpeciality.Rows.Add(row);

                cell = new HtmlTableCell();
                lblDocFilename = new LinkButton();
                lblDocFilename.Click += LbSignedAppForm_Click;
                lblDocFilename.Text = dr["DOCUEMNT3"].ToString();
                cell.Controls.Add(lblDocFilename);
                row.Cells.Add(cell);
                tblSpeciality.Rows.Add(row);

                cell = new HtmlTableCell();
                cell.ColSpan = 2;
                lbldocRemarks = new Label();
                lbldocRemarks.Text = dr["DOCUEMNT3_REMARKS"].ToString();
                cell.Controls.Add(lbldocRemarks);
                row.Cells.Add(cell);
                tblSpeciality.Rows.Add(row);

                //////////////////

                row = new HtmlTableRow();
                cell = new HtmlTableCell();
                lbldoc = new Label();
                lbldoc.Text = "Document 4";
                cell.Controls.Add(lbldoc);
                row.Cells.Add(cell);
                tblSpeciality.Rows.Add(row);

                cell = new HtmlTableCell();
                lblDocFilename = new LinkButton();
                lblDocFilename.Click += LbSignedAppForm_Click;
                lblDocFilename.Text = dr["DOCUEMNT4"].ToString();
                cell.Controls.Add(lblDocFilename);
                row.Cells.Add(cell);
                tblSpeciality.Rows.Add(row);

                cell = new HtmlTableCell();
                cell.ColSpan = 2;
                lbldocRemarks = new Label();
                lbldocRemarks.Text = dr["DOCUEMNT4_REMARKS"].ToString();
                cell.Controls.Add(lbldocRemarks);
                row.Cells.Add(cell);
                tblSpeciality.Rows.Add(row);

                //////////////////

                row = new HtmlTableRow();
                cell = new HtmlTableCell();
                lbldoc = new Label();
                lbldoc.Text = "Document 5";
                cell.Controls.Add(lbldoc);
                row.Cells.Add(cell);
                tblSpeciality.Rows.Add(row);

                cell = new HtmlTableCell();
                lblDocFilename = new LinkButton();
                lblDocFilename.Click += LbSignedAppForm_Click;
                lblDocFilename.Text = dr["DOCUEMNT5"].ToString();
                cell.Controls.Add(lblDocFilename);
                row.Cells.Add(cell);
                tblSpeciality.Rows.Add(row);

                cell = new HtmlTableCell();
                cell.ColSpan = 2;
                lbldocRemarks = new Label();
                lbldocRemarks.Text = dr["DOCUEMNT5_REMARKS"].ToString();
                cell.Controls.Add(lbldocRemarks);
                row.Cells.Add(cell);
                tblSpeciality.Rows.Add(row);

            }
            panelSpeciality.Controls.Add(tblSpeciality);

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

    protected void LbSignedAppForm_Click(object sender, EventArgs e)
    {
        try
        {
            // string filename = LbSignedAppForm.Text.ToString();
            // LinkDownload_Click(filename);

            LinkButton btn = (LinkButton)sender;
            string filename = btn.Text.ToString();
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

    protected void Link_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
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

        /*if (Session["userid"] == null || Session["AuthToken"] == null || Request.Cookies["AuthToken"] == null)
        {
            Response.Redirect(logoutUrlSession);
        }
        else if (Session["AuthToken"] != null && Request.Cookies["AuthToken"] != null && !Session["AuthToken"].ToString().Equals(Request.Cookies["AuthToken"].Value))
        {
            Response.Redirect(logoutUrlSession);
        }
        else*/
        {

            if (IsPostBack)
            {
                if (Request.QueryString["refno"] != null)
                {
                    if (Request.QueryString["refno"] != null)
                    {
                        strRefno = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"].ToString()); //Convert.ToString(Request.QueryString["refno"]);
                    }
                    if (Request.QueryString["hid"] != null)
                    {
                        strHid = QueryStringModule.DecryptParam("hid", Request.QueryString["hid"].ToString()); //Convert.ToString(Request.QueryString["hid"]);
                    }
                    if (Request.QueryString["entitytype"] != null)
                    {
                        entitytype = QueryStringModule.DecryptParam("entitytype", Request.QueryString["entitytype"].ToString()); //Convert.ToString(Request.QueryString["entitytype"]);
                    }
                    DisplaySpecialistsDetailsGV(strRefno, strHid);
                }
            }

            if (!IsPostBack)
            {

                if (Request.QueryString["refno"] != null)
                {
                    strRefno = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"].ToString()); //Convert.ToString(Request.QueryString["refno"]);
                }
                if (Request.QueryString["hid"] != null)
                {
                    strHid = QueryStringModule.DecryptParam("hid", Request.QueryString["hid"].ToString()); //Convert.ToString(Request.QueryString["hid"]);
                }
                if (Request.QueryString["entitytype"] != null)
                {
                    entitytype = QueryStringModule.DecryptParam("entitytype", Request.QueryString["entitytype"].ToString()); //Convert.ToString(Request.QueryString["entitytype"]);
                }
                ViewState["REFNO"] = strRefno;
                ViewState["HID"] = strHid;


                if (entitytype == "A")
                {
                    tr_SpecialityDetails.Visible = false;
                    tr_AutismInfraDesignation.Visible = true;
                    tr_HospInfraDesignation.Visible = false;
                    tr_CommonSpecialities.Visible = false;
                }
                else
                {
                    tr_SpecialityDetails.Visible = true;
                    tr_AutismInfraDesignation.Visible = false;
                    tr_HospInfraDesignation.Visible = true;
                    tr_CommonSpecialities.Visible = true;
                }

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
                string payercode = "";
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

                //Added by Nithya on 24-01-2017
                DisplayEmployeeGV(strRefno, hid);
                DisplayInfraDesignationGV(strRefno, hid);
                getCriterion(strRefno, strHid, entitytype, payercode);

                NewEntityBAL objnewentityBAL = new NewEntityBAL();
                PowerEntityViewBO objPowerEntityViewBO = new PowerEntityViewBO();
                string etype = "T";
                objPowerEntityViewBO = objnewentityBAL.RetrivePowerEntity(payercode, etype,"0");
                lblPayerName.Text = objPowerEntityViewBO.ENTITYNAME.ToString().Trim();
                LblPayerAddress.Text = objPowerEntityViewBO.ADDRESS.ToString().Trim();
                LblCityStatePin.Text = objPowerEntityViewBO.CITY.ToString().Trim() + ' ' + objPowerEntityViewBO.STATE.ToString().Trim() + ' ' + objPowerEntityViewBO.PINCODE.ToString().Trim();


                #region LOGO
                try
                {
                    string cachekey = payercode + "LogoStyle";
                    if (Cache[cachekey] == null)
                    {
                        objUploadLogo.GetEntityLogoAndStyle(payercode);
                    }

                    ArrayList arylist = (ArrayList)Cache[cachekey];

                    string logostr = "";

                    if (arylist.Count != 0)
                    {
                        logostr = arylist[0].ToString();
                        if (logostr.Length > 3)
                        {
                            string imageloc = Server.MapPath("~/images_hcon") + "/" + logostr;
                            if (File.Exists(imageloc))
                            {
                                payerlogo.Src = "../images_hcon/" + logostr;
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
                                payerlogo.Visible = false;
                            }

                        }

                    }
                }
                finally
                {
                    if (dt != null) { dt.Dispose(); }
                }
                #endregion
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.print();", true);

            }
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
            //Hidden by Nithya on 28-10-2013
            /*if (e.Row.RowType == DataControlRowType.DataRow)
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
            }*/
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

        if (e.Row.RowType == DataControlRowType.Header)
        {
            e.Row.Cells[2].Text = DdlHospitaltype.Text.ToUpper().Trim() == "AUTISM TREATING CENTER" ? "Square Feet" : "Total Beds";
        }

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

    private void DisplayEmployeeGV(string reffno, string Hid)
    {
        DataTable dt = null;
        objHospitalEmpanelmentBAL = new HospitalEmpanelmentBAL();
        try
        {
            dt = new DataTable();
            dt = objHospitalEmpanelmentBAL.GetEmpanelmentData_Employee(reffno, Hid);
            GV_Employee.DataSource = dt;
            GV_Employee.DataBind();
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

    protected void GV_Speciality_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        string ckbx = e.Row.Cells[11].Text;

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[11].Text = ckbx.Equals("1") ? "Yes" : "No";
        }

        if (lblHospSubType.Text.ToString().ToLower() != "medical college hospital")
        {
            e.Row.Cells[1].Visible = false;
            e.Row.Cells[2].Visible = false;
            e.Row.Cells[3].Visible = false;
            e.Row.Cells[4].Visible = false;
            e.Row.Cells[5].Visible = false;
            e.Row.Cells[6].Visible = false;
            e.Row.Cells[7].Visible = false;
            e.Row.Cells[8].Visible = false;
            e.Row.Cells[9].Visible = false;
            e.Row.Cells[10].Visible = false;
        }
    }

    private void DisplayInfraDesignationGV(string reffno, string Hid)
    {
        DataTable dt = null;
        objHospitalEmpanelmentBAL = new HospitalEmpanelmentBAL();
        try
        {
            dt = new DataTable();
            dt = objHospitalEmpanelmentBAL.getInfraDesignation(reffno, Hid, "INFRA", "Radiologist");
            GV_Radiologist.DataSource = dt;
            GV_Radiologist.DataBind();

            dt = new DataTable();
            dt = objHospitalEmpanelmentBAL.getInfraDesignation(reffno, Hid, "INFRA", "Pathologist");
            GV_Pathologist.DataSource = dt;
            GV_Pathologist.DataBind();

            dt = new DataTable();
            dt = objHospitalEmpanelmentBAL.getInfraDesignation(reffno, Hid, "INFRA", "Sonologist");
            GV_Sonologist.DataSource = dt;
            GV_Sonologist.DataBind();

            dt = new DataTable();
            dt = objHospitalEmpanelmentBAL.getInfraDesignation(reffno, Hid, "INFRA", "DMO");
            GV_DMO.DataSource = dt;
            GV_DMO.DataBind();

            dt = new DataTable();
            dt = objHospitalEmpanelmentBAL.getInfraDesignation(reffno, Hid, "INFRA", "NursingStaff");
            GV_NursingStaff_Infra.DataSource = dt;
            GV_NursingStaff_Infra.DataBind();

            dt = new DataTable();
            dt = objHospitalEmpanelmentBAL.getInfraDesignation(reffno, Hid, "INFRA", "OtherTech");
            GV_OtherTech.DataSource = dt;
            GV_OtherTech.DataBind();

            dt = new DataTable();
            dt = objHospitalEmpanelmentBAL.getInfraDesignation(reffno, Hid, "INFRA", "Ambulance");
            GV_Ambulance.DataSource = dt;
            GV_Ambulance.DataBind();

            //Autism
            dt = new DataTable();
            dt = objHospitalEmpanelmentBAL.getInfraDesignation(reffno, Hid, "INFRA", "A_OccupationalTherapy");
            GVA_OccupationalTherapy.DataSource = dt;
            GVA_OccupationalTherapy.DataBind();

            dt = objHospitalEmpanelmentBAL.getInfraDesignation(reffno, Hid, "INFRA", "A_SpeechLanguageTherapy");
            GVA_SpeechLanguageTherapy.DataSource = dt;
            GVA_SpeechLanguageTherapy.DataBind();

            dt = objHospitalEmpanelmentBAL.getInfraDesignation(reffno, Hid, "INFRA", "A_DevelopmentalTherapy");
            GVA_DevelopmentalTherapy.DataSource = dt;
            GVA_DevelopmentalTherapy.DataBind();

            dt = objHospitalEmpanelmentBAL.getInfraDesignation(reffno, Hid, "INFRA", "A_PsychologicalServices");
            GVA_PsychologicalServices.DataSource = dt;
            GVA_PsychologicalServices.DataBind();

            dt = objHospitalEmpanelmentBAL.getInfraDesignation(reffno, Hid, "INFRA", "A_Physiotherapy");
            GVA_Physiotherapy.DataSource = dt;
            GVA_Physiotherapy.DataBind();

            dt = objHospitalEmpanelmentBAL.getInfraDesignation(reffno, Hid, "INFRA", "A_OtherTherapies");
            GVA_OtherTherapies.DataSource = dt;
            GVA_OtherTherapies.DataBind();

            dt = objHospitalEmpanelmentBAL.getInfraDesignation(reffno, Hid, "INFRA", "A_OtherSpecialists");
            GVA_OtherSpecialists.DataSource = dt;
            GVA_OtherSpecialists.DataBind();

            dt = objHospitalEmpanelmentBAL.getInfraDesignation(reffno, Hid, "INFRA", "A_AdditionalFacilities");
            GVA_AdditionalFacilities.DataSource = dt;
            GVA_AdditionalFacilities.DataBind();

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

    private void getCriterion(string REFNO, string HID, string entitytype, string entitycode)
    {
        DataTable dtTable = null;
        try
        {
            objHospitalEmpanelmentBAL = new HospitalEmpanelmentBAL();
            dtTable = new DataTable();
            dtTable = objHospitalEmpanelmentBAL.getCriterion(REFNO, HID, entitytype, entitycode, "EAS");
            GVAccess.DataSource = dtTable;
            GVAccess.DataBind();

            dtTable = new DataTable();
            dtTable = objHospitalEmpanelmentBAL.getCriterion(REFNO, HID, entitytype, entitycode, "ERP");
            GVRamp.DataSource = dtTable;
            GVRamp.DataBind();

            dtTable = new DataTable();
            dtTable = objHospitalEmpanelmentBAL.getCriterion(REFNO, HID, entitytype, entitycode, "ELT");
            GVLift.DataSource = dtTable;
            GVLift.DataBind();

            dtTable = new DataTable();
            dtTable = objHospitalEmpanelmentBAL.getCriterion(REFNO, HID, entitytype, entitycode, "EMN");
            GV_Maintanance.DataSource = dtTable;
            GV_Maintanance.DataBind();

            dtTable = new DataTable();
            dtTable = objHospitalEmpanelmentBAL.getCriterion(REFNO, HID, entitytype, entitycode, "EFS");
            GV_FireSafety.DataSource = dtTable;
            GV_FireSafety.DataBind();

            dtTable = new DataTable();
            dtTable = objHospitalEmpanelmentBAL.getCriterion(REFNO, HID, entitytype, entitycode, "EIM");
            GV_IMS.DataSource = dtTable;
            GV_IMS.DataBind();

            dtTable = new DataTable();
            dtTable = objHospitalEmpanelmentBAL.getCriterion(REFNO, HID, entitytype, entitycode, "EBM");
            GV_BMW.DataSource = dtTable;
            GV_BMW.DataBind();

            dtTable = new DataTable();
            dtTable = objHospitalEmpanelmentBAL.getCriterion(REFNO, HID, entitytype, entitycode, "ELA");
            GV_Laboratory.DataSource = dtTable;
            GV_Laboratory.DataBind();

            dtTable = new DataTable();
            dtTable = objHospitalEmpanelmentBAL.getCriterion(REFNO, HID, entitytype, entitycode, "EIG");
            GV_Imaging.DataSource = dtTable;
            GV_Imaging.DataBind();

            dtTable = new DataTable();
            dtTable = objHospitalEmpanelmentBAL.getCriterion(REFNO, HID, entitytype, entitycode, "EPH");
            GV_Pharmacy.DataSource = dtTable;
            GV_Pharmacy.DataBind();

            dtTable = new DataTable();
            dtTable = objHospitalEmpanelmentBAL.getCriterion(REFNO, HID, entitytype, entitycode, "EAM");
            GV_Ambulance_Criteria.DataSource = dtTable;
            GV_Ambulance_Criteria.DataBind();

            dtTable = new DataTable();
            dtTable = objHospitalEmpanelmentBAL.getCriterion(REFNO, HID, entitytype, entitycode, "MRD");
            GV_MRD.DataSource = dtTable;
            GV_MRD.DataBind();

            dtTable = new DataTable();
            dtTable = objHospitalEmpanelmentBAL.getCriterion(REFNO, HID, entitytype, entitycode, "HIC");
            GV_HIC.DataSource = dtTable;
            GV_HIC.DataBind();

            dtTable = new DataTable();
            dtTable = objHospitalEmpanelmentBAL.getCriterion(REFNO, HID, entitytype, entitycode, "EOT");
            GV_Operating_Theatre.DataSource = dtTable;
            GV_Operating_Theatre.DataBind();

            dtTable = new DataTable();
            dtTable = objHospitalEmpanelmentBAL.getCriterion(REFNO, HID, entitytype, entitycode, "EWD");
            GV_Ward.DataSource = dtTable;
            GV_Ward.DataBind();
            
            dtTable = new DataTable();
            dtTable = objHospitalEmpanelmentBAL.getCriterion(REFNO, HID, entitytype, entitycode, "EBB");
            GV_BloodBank.DataSource = dtTable;
            GV_BloodBank.DataBind();

            dtTable = new DataTable();
            dtTable = objHospitalEmpanelmentBAL.getCriterion(REFNO, HID, entitytype, entitycode, "CHR");
            GV_HR.DataSource = dtTable;
            GV_HR.DataBind();

            dtTable = new DataTable();
            dtTable = objHospitalEmpanelmentBAL.getCriterion(REFNO, HID, entitytype, entitycode, "CNS");
            GV_NursingStaff.DataSource = dtTable;
            GV_NursingStaff.DataBind();
            
            dtTable = new DataTable();
            dtTable = objHospitalEmpanelmentBAL.getCriterion(REFNO, HID, entitytype, entitycode, "CLA");
            GV_LaboratoryC.DataSource = dtTable;
            GV_LaboratoryC.DataBind();

            dtTable = new DataTable();
            dtTable = objHospitalEmpanelmentBAL.getCriterion(REFNO, HID, entitytype, entitycode, "CMA");
            GV_MaintananceC.DataSource = dtTable;
            GV_MaintananceC.DataBind();

            dtTable = new DataTable();
            dtTable = objHospitalEmpanelmentBAL.getCriterion(REFNO, HID, entitytype, entitycode, "CRA");
            GV_Radiology.DataSource = dtTable;
            GV_Radiology.DataBind();

            dtTable = new DataTable();
            dtTable = objHospitalEmpanelmentBAL.getCriterion(REFNO, HID, entitytype, entitycode, "CIC");
            GV_ICUC.DataSource = dtTable;
            GV_ICUC.DataBind();

            dtTable = new DataTable();
            dtTable = objHospitalEmpanelmentBAL.getCriterion(REFNO, HID, entitytype, entitycode, "CAC");
            GV_Accident.DataSource = dtTable;
            GV_Accident.DataBind();

            dtTable = new DataTable();
            dtTable = objHospitalEmpanelmentBAL.getCriterion(REFNO, HID, entitytype, entitycode, "EAC");
            GV_Certificates.DataSource = dtTable;
            GV_Certificates.DataBind();

            dtTable = new DataTable();
            dtTable = objHospitalEmpanelmentBAL.getCriterion(REFNO, HID, entitytype, entitycode, "ETI");
            GV_Toilet.DataSource = dtTable;
            GV_Toilet.DataBind();

            dtTable = new DataTable();
            dtTable = objHospitalEmpanelmentBAL.getCriterion(REFNO, HID, entitytype, entitycode, "EWA");
            GV_Water.DataSource = dtTable;
            GV_Water.DataBind();
        }
        finally
        {
            if (dtTable != null) dtTable.Dispose();
        }
    }

    protected void GVAccess_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        string ckbx = e.Row.Cells[1].Text;

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[1].Text = ckbx.Equals("1") ? "Yes" : "No";
        }
    }

}
