using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


public partial class AAT_WellnessClinical : System.Web.UI.Page
{
    WellnessReportBO FitnessReportBO = new WellnessReportBO();
    WellnessBAL objWellnessBAL = new WellnessBAL();
    NewEntityBAL objNewEntityBAL = null;
    //string payercode = "T_18193"; 
    protected void Page_Load(object sender, EventArgs e)
    {
        
        if (Session["userid"] == null)
        {
            Response.Redirect("~/hConnect/LoginPPN.aspx");
        }
        string entityType = Session["entitytype"].ToString();
        if (entityType != "AT")
        {
            Response.Redirect("~/hConnect/Logout.aspx");
        }
        string dateofvisit = Request.Form["txtDateofVisit"];
        txtDateofVisit.Text = dateofvisit;
        string reviewdate = Request.Form["txtReviewDate"];
        txtReviewDate.Text = reviewdate;
        if (!IsPostBack)
        {
            txtHeights.Attributes.Add("onkeypress", "javascript:return allownumbers(event);");
            txtWeights.Attributes.Add("onkeypress", "javascript:return allownumbers(event);");
            txtBMI.Attributes.Add("onkeypress", "javascript:return allownumbers(event);");
            txtBP.Attributes.Add("onkeypress", "javascript:return allownumbers(event);");
            txtPR.Attributes.Add("onkeypress", "javascript:return allownumbers(event);");
            txtRBS.Attributes.Add("onkeypress", "javascript:return allownumbers(event);");
            txtBloodCount.Attributes.Add("onkeypress", "javascript:return allownumbers(event);");
            txtCount_N.Attributes.Add("onkeypress", "javascript:return allownumbers(event);");
            txtCount_E.Attributes.Add("onkeypress", "javascript:return allownumbers(event);");
            txtCount_L.Attributes.Add("onkeypress", "javascript:return allownumbers(event);");
            txtCount_M.Attributes.Add("onkeypress", "javascript:return allownumbers(event);");
            txtCount_B.Attributes.Add("onkeypress", "javascript:return allownumbers(event);");
            txtHemoglobin.Attributes.Add("onkeypress", "javascript:return allownumbers(event);");
            txtBloodCholesterol.Attributes.Add("onkeypress", "javascript:return allownumbers(event);");
            txtBloodCreatinine.Attributes.Add("onkeypress", "javascript:return allownumbers(event);");
            //txtAmount.Attributes.Add("onkeypress", "javascript:return isNumberKey(event);");
            //FillZone();
            GetAffiliatedProvider();
            UserGroupAAtHospDetails();
            ddlCancerCervix.Items.AddRange(objWellnessBAL.GetAllCancerCervix());
            ddlCancerBreast.Items.AddRange(objWellnessBAL.GetAllCancerBreast());
            ddlCancerOral.Items.AddRange(objWellnessBAL.GetAllCancerOral());
            ddlBloodGrouping.Items.AddRange(objWellnessBAL.GetAllBloodGroupingTyping());
            ddlUrineAlbumin.Items.AddRange(objWellnessBAL.GetAllUrineAlbumin());
            ddlUrineSugar.Items.AddRange(objWellnessBAL.GetAllUrineSugar());
            ddlEyeScreening.Items.AddRange(objWellnessBAL.GetAllEyeScreening());
            ddlSkinScreening.Items.AddRange(objWellnessBAL.GetAllSkinScreening());
            ddlUSG.Items.AddRange(objWellnessBAL.GetAllUSG());
            ddlECG.Items.AddRange(objWellnessBAL.GetAllECG());
            ddlXRAY.Items.AddRange(objWellnessBAL.GetAllXRAY());
            if (lblUserGroup.Text.Trim().Equals("DPH"))
            {
                DMS1.Visible = true;
                DMS2.Visible = true;
            }
            if (Request.QueryString["REFNO"] != null)
            {
                display(Request.QueryString["REFNO"].ToString());
            }
           

            if (Request.QueryString["Entry"] != null)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Patent Identification Number " + Request.QueryString["REFNO"].ToString() + "!!!');", true);
            }
        }

    }
    protected void UserGroupAAtHospDetails()
    {
        if (DdlProvider.SelectedIndex != 0)
        {
            DataTable dtHosp = objWellnessBAL.getUserGroupAAtHospDetails(Convert.ToString(Session["userid"]));
            if (dtHosp.Rows.Count > 0)
            {
                lblUserGroup.Text = dtHosp.Rows[0]["AAT_USER_GROUP"].ToString();
                //if (ddlEntityDistrict.Items.FindByText(dtHosp.Rows[0]["LOC"].ToString().ToUpper()) != null)
                //{
                //    ddlEntityDistrict.ClearSelection();
                //    ddlEntityDistrict.Items.FindByText(dtHosp.Rows[0]["LOC"].ToString().ToUpper()).Selected = true;
                //}
                //AATFillBlock(ddlEntityDistrict.SelectedValue);
                //ddlBlock.ClearSelection();
                //txtDistrict.Text = dtHosp.Rows[0]["LOC"].ToString();
                //txtService.Text = dtHosp.Rows[0]["HOSP_SERVICE"].ToString();
                //txtDepartment.Text = dtHosp.Rows[0]["HOSP_DEPARTMENT"].ToString();
            }
        }
    }
    private void GetAffiliatedProvider()
    {
        DataTable AffInsDT = null;
        DataTable getAffTPAdT = null;
        objNewEntityBAL = new NewEntityBAL();
        //string TPACodeY = "";
        try
        {

            string entitycode = Session["entitycode"].ToString();
            string keyEntityCodeCahe = entitycode + "_AFF";

            if (Cache[keyEntityCodeCahe] == null)
            {
                getAffTPAdT = objNewEntityBAL.getaffTPA(entitycode);
                Cache.Insert(keyEntityCodeCahe, getAffTPAdT, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
            }
            getAffTPAdT = new DataTable();
            getAffTPAdT = (DataTable)Cache[keyEntityCodeCahe];
            DdlProvider.DataSource = getAffTPAdT;
            DdlProvider.DataTextField = Convert.ToString(getAffTPAdT.Columns[1]);
            DdlProvider.DataValueField = Convert.ToString(getAffTPAdT.Columns[0]);
            DdlProvider.DataBind();
            DdlProvider.Items.Insert(0, "Select TPA");
            DdlProvider.Items[0].Value = "0";

            if (DdlProvider.Items.Count < 3)
            {
                DdlProvider.ClearSelection();
                DdlProvider.Enabled = false;
                DdlProvider.SelectedIndex = 1;
            }
            if (DdlProvider.Items.Count == 1)
            {
                ViewState["TPAPAYER"] = "Y";
            }

        }
        finally
        {
            if (getAffTPAdT != null) getAffTPAdT.Dispose();
            if (AffInsDT != null) AffInsDT.Dispose();
            objNewEntityBAL = null;
        }
    }
    //private void FillZone()
    //{
    //    ZoneBAL objZoneBAL = new ZoneBAL();
    //    DataTable zonedt = null;
    //    try
    //    {
    //        ddlDistrict.Items.Clear();
    //        if (Cache["AffZone"] == null)
    //        {
    //            objZoneBAL.GetAffZone();
    //        }
    //        zonedt = new DataTable();
    //        zonedt = (DataTable)Cache["AffZone"];
    //        int i = 0;
    //        ddlDistrict.Items.Insert(i, "Select District");
    //        ddlDistrict.Items[i].Value = "0";


    //        foreach (DataRow row in zonedt.Rows)
    //        {
    //            if (row["PAYERCODE"].ToString().Equals(payercode))
    //            {
    //                string[] Zonename = row["ZONENAME"].ToString().Split('|');
    //                for (i = 0; i < Zonename.Length; i++)
    //                {
    //                    ddlDistrict.Items.Insert(i + 1, Zonename[i]);
    //                    ddlDistrict.Items[i + 1].Value = Zonename[i];
    //                }
    //                break;
    //            }
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        throw ex;
    //    }
    //}
    //protected void PatientControls_NotEditable()
    //{
    //    txtPatientName.ReadOnly = true;
    //    txtDateOfBirth.ReadOnly = true;
    //    txtAge.ReadOnly = true;
    //    DDlage.Enabled = false;
    //    ddlGender.Enabled = false;
    //    txtMobileNo.ReadOnly = true;
    //    txtAddress.ReadOnly = true;
    //    //txtVillage.ReadOnly = true;
    //    txtTaluk.ReadOnly = true;
    //    //ddlDistrict.Enabled = false;
    //    txtState.ReadOnly = true;
    //    txtCountry.ReadOnly = true;
    //    txtPincode.ReadOnly = true;
    //    //ddlLocalityType.Enabled = false;
    //    txtAadhaarNo.ReadOnly = true;
    //    txtFamilyCardNo.ReadOnly = true;
    //    txtCmchistn.ReadOnly = true;
    //    //ddlPHC.Enabled = false;
    //    //ddlHSC.Enabled = false;
    //    txtVHN.ReadOnly = true;
    //    //DdlProvider.Enabled = false;
    //}
    //protected void PatientControls_Editable()
    //{
    //    txtPatientName.ReadOnly = false;
    //    txtDateOfBirth.ReadOnly = false;
    //    txtAge.ReadOnly = false;
    //    DDlage.Enabled = true;
    //    ddlGender.Enabled = true;
    //    txtMobileNo.ReadOnly = false;
    //    txtAddress.ReadOnly = false;
    //    //txtVillage.ReadOnly = false;
    //    txtTaluk.ReadOnly = false;
    //    //ddlDistrict.Enabled = true;
    //    txtState.ReadOnly = false;
    //    txtCountry.ReadOnly = false;
    //    txtPincode.ReadOnly = false;
    //    //ddlLocalityType.Enabled = true;
    //    txtAadhaarNo.ReadOnly = false;
    //    txtFamilyCardNo.ReadOnly = false;
    //    txtCmchistn.ReadOnly = false;
    //    //ddlPHC.Enabled = true;
    //    //ddlHSC.Enabled = true;
    //    txtVHN.ReadOnly = false;
    //    //DdlProvider.Enabled = true;
    //}
    protected void ReportControls_NotEditable()
    {
        txtHeights.ReadOnly = true;
        txtWeights.ReadOnly = true;
        txtBMI.ReadOnly = true;
        txtBP.ReadOnly = true;
        txtBP1.ReadOnly = true;
        txtPR.ReadOnly = true;
        txtRBS.ReadOnly = true;
        ddlCancerCervix.Enabled = false;
        ddlCancerBreast.Enabled = false;
        ddlCancerOral.Enabled = false;
        txtEyeAcuityVision.ReadOnly = true;
        //txtEyeScreening.ReadOnly = true;
        //txtSkinScreening.ReadOnly = true;
        chkEyeScreening.Enabled = false;
        ddlEyeScreening.Enabled = false;
        txtEyeScreening.ReadOnly = true;
        chkSkinScreening.Enabled = false;
        ddlSkinScreening.Enabled = false;
        txtSkinScreening.ReadOnly = true;
        chkUSG.Enabled = false;
        ddlUSG.Enabled = false;
        txtUSGRemarks.ReadOnly = true;
        chkECG.Enabled = false;
        ddlECG.Enabled = false;
        txtECGRemarks.ReadOnly = true;
        txtOthers.ReadOnly = true;
        //txtDateofVisit.ReadOnly = true;
        txtBloodCount.ReadOnly = true;
        txtCount_N.ReadOnly = true;
        txtCount_E.ReadOnly = true;
        txtCount_L.ReadOnly = true;
        txtCount_M.ReadOnly = true;
        txtCount_B.ReadOnly = true;
        txtHemoglobin.ReadOnly = true;
        txtBloodCholesterol.ReadOnly = true;
        txtBloodCreatinine.ReadOnly = true;
        ddlBloodGrouping.Enabled = false;
        txtPeripheralSmear.ReadOnly = true;
        txtSputumMicroscopy.ReadOnly = true;
        ddlUrineAlbumin.Enabled = false;
        ddlUrineSugar.Enabled = false;
        txtUrineDeposits.ReadOnly = true;
        chkXRAY.Enabled = false;
        ddlXRAY.Enabled = false;
        txtXRAYRemarks.ReadOnly = true;
        txtGeneralExamination.ReadOnly = true;
        txtReviewDate.ReadOnly = true;

    }
    protected void ReportControls_Editable()
    {
        txtHeights.ReadOnly = false;
        txtWeights.ReadOnly = false;
        txtBMI.ReadOnly = false;
        txtBP.ReadOnly = false;
        txtBP1.ReadOnly = false;
        txtPR.ReadOnly = false;
        txtRBS.ReadOnly = false;
        //ddlCancerCervix.Enabled = true;
        //ddlCancerBreast.Enabled = true;
        ddlCancerOral.Enabled = true;
        txtEyeAcuityVision.ReadOnly = false;
        //txtEyeScreening.ReadOnly = false;
        //txtSkinScreening.ReadOnly = false;
        chkEyeScreening.Enabled = true;
        ddlEyeScreening.Enabled = true;
        txtEyeScreening.ReadOnly = false;
        chkSkinScreening.Enabled = true;
        ddlSkinScreening.Enabled = true;
        txtSkinScreening.ReadOnly = false;
        chkUSG.Enabled = true;
        ddlUSG.Enabled = true;
        txtUSGRemarks.ReadOnly = false;
        chkECG.Enabled = true;
        ddlECG.Enabled = true;
        txtECGRemarks.ReadOnly = false;
        txtOthers.ReadOnly = false;
        //txtDateofVisit.ReadOnly = true;
        txtBloodCount.ReadOnly = false;
        txtCount_N.ReadOnly = false;
        txtCount_E.ReadOnly = false;
        txtCount_L.ReadOnly = false;
        txtCount_M.ReadOnly = false;
        txtCount_B.ReadOnly = false;
        txtHemoglobin.ReadOnly = false;
        txtBloodCholesterol.ReadOnly = false;
        txtBloodCreatinine.ReadOnly = false;
        ddlBloodGrouping.Enabled = true;
        txtPeripheralSmear.ReadOnly = false;
        txtSputumMicroscopy.ReadOnly = false;
        ddlUrineAlbumin.Enabled = true;
        ddlUrineSugar.Enabled = true;
        txtUrineDeposits.ReadOnly = false;
        chkXRAY.Enabled = true;
        ddlXRAY.Enabled = true;
        txtXRAYRemarks.ReadOnly = false;
        txtGeneralExamination.ReadOnly = false;
        txtReviewDate.ReadOnly = true;
    }

    public void display(string RefNo)
    {

        DataSet wellnessData = null;
        wellnessData = new DataSet();
        DataTable wellnessDT = null;
        //DataTable wellnessReportDT = null;
        bool checkupreport = false;
        //PatientControls_NotEditable();
        //string AAdhaar = "";
        if (Request.QueryString["REPORTREFNO"] != null)
        {
            wellnessData = objWellnessBAL.GetWellnessrDisplay(RefNo, Request.QueryString["REPORTREFNO"].ToString(), lblUserGroup.Text.Trim());
            lblReportRefno.Text = Request.QueryString["REPORTREFNO"].ToString();
            checkupreport = true;
        }
        else
        {
            wellnessData = objWellnessBAL.GetWellnessrDisplay(RefNo, "0", lblUserGroup.Text.Trim());
            checkupreport = false;
            CommonCheckBox();
        }
        wellnessDT = wellnessData.Tables[0];
        if (wellnessDT.Rows.Count > 0)
        {
            DataRow wellnessinfo = wellnessDT.Rows[0];
            lblPin.Text = wellnessinfo["refno"].ToString();
            lblPatientName.Text = wellnessinfo["PATIENT_NAME"].ToString();
            lblDateOfBirth.Text = wellnessinfo["DATE_OF_BIRTH1"].ToString();
            //lblAge.Text = wellnessinfo["AGE"].ToString() + " " + wellnessinfo["AGE_TIME"].ToString();
            if (wellnessinfo["GENDER"].ToString().Equals("M"))
            {
                lblGender.Text = "Male";
                ddlCancerCervix.Enabled = false;
                ddlCancerBreast.Enabled = false;
            }
            else
            {
                lblGender.Text = "Female";
                ddlCancerCervix.Enabled = true;
                ddlCancerBreast.Enabled = true;
            }
            if (wellnessinfo["AGE_TIME"].ToString().Equals("01"))
            {
                lblAge.Text = wellnessinfo["AGE"].ToString() + " Years";
            }
            if (wellnessinfo["AGE_TIME"].ToString().Equals("02"))
            {
                lblAge.Text = wellnessinfo["AGE"].ToString() + " Months";
            }
            if (wellnessinfo["AGE_TIME"].ToString().Equals("03"))
            {
                lblAge.Text = wellnessinfo["AGE"].ToString() + " Days";
            }
            
            lblHmisNo.Text = wellnessinfo["HMISNO"].ToString();
            if (DdlProvider.Items.FindByValue(wellnessinfo["TPA_CODE"].ToString()) != null)
            {
                DdlProvider.ClearSelection();
                DdlProvider.Items.FindByValue(wellnessinfo["TPA_CODE"].ToString()).Selected = true;
            }
            lblMobileNo.Text = wellnessinfo["MOBILE"].ToString();
            lblAddress.Text = wellnessinfo["ADDRESS"].ToString();
            lblVillage.Text = wellnessinfo["LOCALITY_NAME"].ToString();
            lblTaluk.Text = wellnessinfo["PATIENT_TALUK"].ToString();
            //if (ddlDistrict.Items.FindByText(wellnessinfo["PATIENT_DISTRICT"].ToString()) != null)
            //{
            //    ddlDistrict.ClearSelection();
            //    ddlDistrict.Items.FindByText(wellnessinfo["PATIENT_DISTRICT"].ToString()).Selected = true;
            //}
            lblDistrict.Text = wellnessinfo["DIST_NAME"].ToString();
            lblState.Text = wellnessinfo["PATIENT_STATE"].ToString();
            lblCountry.Text = wellnessinfo["PATIENT_COUNTRY"].ToString();
            lblPincode.Text = wellnessinfo["PINCODE"].ToString();
            //if (ddlLocalityType.Items.FindByText(wellnessinfo["LOCALITY_TYPE"].ToString()) != null)
            //{
            //    ddlLocalityType.Items.FindByText(wellnessinfo["LOCALITY_TYPE"].ToString()).Selected = true;
            //}
            lblLocalityType.Text = wellnessinfo["LOCALITY_TYPE"].ToString();
            lblHid.Text = wellnessinfo["HISTORYID"].ToString();
            lblAadhaarNo.Text = wellnessinfo["AADHAARNO"].ToString();
            lblFamilyCardNo.Text = wellnessinfo["FAMILY_CARD_NO"].ToString();
            lblUrnNo.Text = wellnessinfo["CMCHISTNNO"].ToString();
            //if (ddlPHC.Items.FindByText(wellnessinfo["PHC"].ToString()) != null)
            //{
            //    ddlPHC.ClearSelection();
            //    ddlPHC.Items.FindByText(wellnessinfo["PHC"].ToString()).Selected = true;
            //}
            //if (ddlHSC.Items.FindByText(wellnessinfo["HSC"].ToString()) != null)
            //{
            //    ddlHSC.ClearSelection();
            //    ddlHSC.Items.FindByText(wellnessinfo["HSC"].ToString()).Selected = true;
            //}
            if (lblUserGroup.Text.Trim().Equals("DMS"))
            {
                lblPHC.Text = wellnessinfo["PHC_UHP_NAME"].ToString();
                lblHsc.Text = wellnessinfo["HSC_NAME"].ToString();
                lblBlock.Text = wellnessinfo["BLOCK_NAME"].ToString();
                lblVHN.Text = wellnessinfo["VHN"].ToString();
            }

            if (checkupreport)
            {
                //wellnessReportDT = wellnessData.Tables[0];
                //if (wellnessReportDT.Rows.Count > 0)
                //{
                //    DataRow wellnessReportinfo = wellnessReportDT.Rows[0];
                //lblReportRefno.Text = wellnessReportinfo["REPORTREFNO"].ToString();
                    lblReportText.Text = "Report RefNo. ";
                    lblReportRefno.Text = wellnessinfo["REPORTREFNO"].ToString();
                    txtHeights.Text = wellnessinfo["HEIGHTS"].ToString();
                    txtWeights.Text = wellnessinfo["WEIGHTS"].ToString();
                    txtBMI.Text = wellnessinfo["BMI"].ToString();
                    txtBP.Text = wellnessinfo["BP"].ToString();
                    txtBP1.Text = wellnessinfo["BP1"].ToString();
                    txtPR.Text = wellnessinfo["PR"].ToString();
                    txtRBS.Text = wellnessinfo["RBS"].ToString();
                    if (ddlCancerCervix.Items.FindByText(wellnessinfo["CANCER_CERVIX"].ToString()) != null)
                    {
                        ddlCancerCervix.Items.FindByText(wellnessinfo["CANCER_CERVIX"].ToString()).Selected = true;
                    }
                    if (ddlCancerBreast.Items.FindByText(wellnessinfo["CANCER_BREAST"].ToString()) != null)
                    {
                        ddlCancerBreast.Items.FindByText(wellnessinfo["CANCER_BREAST"].ToString()).Selected = true;
                    }
                    if (ddlCancerOral.Items.FindByText(wellnessinfo["CANCER_ORAL"].ToString()) != null)
                    {
                        ddlCancerOral.Items.FindByText(wellnessinfo["CANCER_ORAL"].ToString()).Selected = true;
                    }
                    txtEyeAcuityVision.Text = wellnessinfo["EYE_ACUITYVISION"].ToString();
                    if (wellnessinfo["EYE_SCREENING"].ToString().Equals("Y"))
                    {
                        chkEyeScreening.Checked = true;
                    }
                    if (ddlEyeScreening.Items.FindByText(wellnessinfo["EYE_SCREENING_TYPE"].ToString()) != null)
                    {
                        ddlEyeScreening.Items.FindByText(wellnessinfo["EYE_SCREENING_TYPE"].ToString()).Selected = true;
                    }
                    txtEyeScreening.Text = wellnessinfo["EYE_SCREENING_REMARKS"].ToString();
                    if (wellnessinfo["SKIN_SCREENING"].ToString().Equals("Y"))
                    {
                        chkSkinScreening.Checked = true;
                    }
                    if (ddlSkinScreening.Items.FindByText(wellnessinfo["SKIN_SCREENING_TYPE"].ToString()) != null)
                    {
                        ddlSkinScreening.Items.FindByText(wellnessinfo["SKIN_SCREENING_TYPE"].ToString()).Selected = true;
                    }
                    txtSkinScreening.Text = wellnessinfo["SKIN_SCREENING_REMARKS"].ToString();
                    if (wellnessinfo["USG_ABDOMEN"].ToString().Equals("Y"))
                    {
                        chkUSG.Checked = true;
                    }
                    if (ddlUSG.Items.FindByText(wellnessinfo["USG_ABDOMEN_TYPE"].ToString()) != null)
                    {
                        ddlUSG.Items.FindByText(wellnessinfo["USG_ABDOMEN_TYPE"].ToString()).Selected = true;
                    }
                    txtUSGRemarks.Text = wellnessinfo["USG_ABDOMEN_REMARKS"].ToString();
                    if (wellnessinfo["ECG"].ToString().Equals("Y"))
                    {
                        chkECG.Checked = true;
                    }
                    if (ddlECG.Items.FindByText(wellnessinfo["ECG_TYPE"].ToString()) != null)
                    {
                        ddlECG.Items.FindByText(wellnessinfo["ECG_TYPE"].ToString()).Selected = true;
                    }
                    txtECGRemarks.Text = wellnessinfo["ECG_REMARKS"].ToString();
                    txtOthers.Text = wellnessinfo["OTHERS"].ToString();
                    txtDateofVisit.Text = wellnessinfo["DATEOFVISIT1"].ToString();
                    txtBloodCount.Text = wellnessinfo["BLOOD_COUNT"].ToString();
                    txtCount_N.Text = wellnessinfo["DIFFERENTIAL_COUNT_N"].ToString();
                    txtCount_E.Text = wellnessinfo["DIFFERENTIAL_COUNT_E"].ToString();
                    txtCount_L.Text = wellnessinfo["DIFFERENTIAL_COUNT_L"].ToString();
                    txtCount_M.Text = wellnessinfo["DIFFERENTIAL_COUNT_M"].ToString();
                    txtCount_B.Text = wellnessinfo["DIFFERENTIAL_COUNT_B"].ToString();
                    txtHemoglobin.Text = wellnessinfo["HEMOGLOBIN"].ToString();
                    txtBloodCholesterol.Text = wellnessinfo["BLOOD_CHOLESTEROL"].ToString();
                    txtBloodCreatinine.Text = wellnessinfo["BLOOD_CREATININE"].ToString();
                    if (ddlBloodGrouping.Items.FindByText(wellnessinfo["BLOOD_GROUPING_AND_TYPING"].ToString()) != null)
                    {
                        ddlBloodGrouping.Items.FindByText(wellnessinfo["BLOOD_GROUPING_AND_TYPING"].ToString()).Selected = true;
                    }
                    txtPeripheralSmear.Text = wellnessinfo["PERIPHERAL_SMEAR"].ToString();
                    txtSputumMicroscopy.Text = wellnessinfo["SPUTUM_MICROSCOPY"].ToString();
                    if (ddlUrineAlbumin.Items.FindByText(wellnessinfo["URINE_ALBUMIN"].ToString()) != null)
                    {
                        ddlUrineAlbumin.Items.FindByText(wellnessinfo["URINE_ALBUMIN"].ToString()).Selected = true;
                    }
                    if (ddlUrineSugar.Items.FindByText(wellnessinfo["URINE_SUGAR"].ToString()) != null)
                    {
                        ddlUrineSugar.Items.FindByText(wellnessinfo["URINE_SUGAR"].ToString()).Selected = true;
                    }
                    txtUrineDeposits.Text = wellnessinfo["URINE_DEPOSITS"].ToString();
                    if (wellnessinfo["X_RAY"].ToString().Equals("Y"))
                    {
                        chkXRAY.Checked = true;
                    }
                    if (ddlXRAY.Items.FindByText(wellnessinfo["X_RAY_TYPE"].ToString()) != null)
                    {
                        ddlXRAY.Items.FindByText(wellnessinfo["X_RAY_TYPE"].ToString()).Selected = true;
                    }
                    txtXRAYRemarks.Text = wellnessinfo["X_RAY_REMARKS"].ToString();
                    txtGeneralExamination.Text = wellnessinfo["GENERAL_EXAMINATION"].ToString();
                    txtReviewDate.Text = wellnessinfo["REVIEW_DATE1"].ToString();
                    lblStatus.Text = "Status : " + wellnessinfo["SUBMIT_STATUS"].ToString();
                    
                    if (wellnessinfo["SUBMIT_DATE1"].ToString().Length > 0)
                    {
                        lblSubmitby.Text = "Submitted by : " + wellnessinfo["SUBMIT_BY"].ToString();
                        lblSubmitDate.Text = "Submitted Date : " + wellnessinfo["SUBMIT_DATE1"].ToString();
                    }
                    if (wellnessinfo["SUBMIT_STATUS"].ToString().Equals("SUBMITTED"))
                    {
                        ReportControls_NotEditable();
                        btnSave.Enabled = false;
                        btnSaveSubmit.Enabled = false;
                    }
                    else
                    {                        
                        ReportControls_Editable();
                        CommonCheckBox();
                        btnSave.Enabled = true;
                        btnSaveSubmit.Enabled = true;
                    }

                //}
            }



        }
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        lblErrormsg.Text = "";
        if (!(FinalValidation("Partial")))
        {
            return;
        }
        string reportid = SaveCommon("PRE-SUBMITTED");
        lblReportText.Text = "Report RefNo. ";
        lblReportRefno.Text = reportid;
        lblErrormsg.Text = "Draft Saved Sucessfully. The Refno for Report  is " + reportid;
        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Draft Saved Sucessfully. The Refno for Report  is " + reportid + "!!!');", true);
    }
    protected void btnSaveSubmit_Click(object sender, EventArgs e)
    {
        lblErrormsg.Text = "";
        if (!(FinalValidation("Final")))
        {
            return;
        }
        string reportid = SaveCommon("SUBMITTED");
        lblReportText.Text = "Report RefNo. ";
        lblReportRefno.Text = reportid;
        btnSave.Enabled = false;
        btnSaveSubmit.Enabled = false;
        //Response.Redirect("WellnessIdCard.aspx?REFNO=" + lblPin.Text.Trim() + "&REPORTREFNO=" + reportid);
        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "popup", "window.open('" + "WellnessIdCard.aspx?REFNO=" + lblPin.Text.Trim() + "&REPORTREFNO=" + reportid + "','_blank')", true);
        //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "popup", "window.open('" + "WellnessIdCard.aspx?REFNO=" + lblPin.Text.Trim() + "&REPORTREFNO=" + reportid + "','_blank')", true);
        
        //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "popup", "window.open('" + "WellnessIdCard.aspx?REFNO=" + Refno + "&REPORTREFNO=" + reportRefno + "','_blank')", true);
        
    }


    protected string SaveCommon(string Status)
    {
        
        FitnessReportBO.REFNO = lblPin.Text.Trim();
        FitnessReportBO.REPORTREFNO = lblReportRefno.Text.Trim();
        FitnessReportBO.CHECKUP_HISTORYID = Convert.ToInt32(lblHid.Text.Trim());
        FitnessReportBO.HOSPCODE = Convert.ToString(Session["entitycode"]);
        FitnessReportBO.TPACODE = DdlProvider.SelectedValue.ToString().Trim();
        FitnessReportBO.HEIGHTS = txtHeights.Text.Trim();
        FitnessReportBO.WEIGHTS = txtWeights.Text.Trim();
        FitnessReportBO.BMI = txtBMI.Text.Trim();
        FitnessReportBO.BP = txtBP.Text.Trim();
        FitnessReportBO.BP1 = txtBP1.Text.Trim();
        FitnessReportBO.PR = txtPR.Text.Trim();
        FitnessReportBO.RBS = txtRBS.Text.Trim();
        if (ddlCancerCervix.SelectedIndex > 0)
        {
            FitnessReportBO.CANCER_CERVIX = ddlCancerCervix.SelectedItem.Text.ToString();
        }
        if (ddlCancerBreast.SelectedIndex > 0)
        {
            FitnessReportBO.CANCER_BREAST = ddlCancerBreast.SelectedItem.Text.ToString();
        }
        if (ddlCancerOral.SelectedIndex > 0)
        {
            FitnessReportBO.CANCER_ORAL = ddlCancerOral.SelectedItem.Text.ToString();
        }
        FitnessReportBO.EYE_ACUITYVISION = txtEyeAcuityVision.Text.Trim();
        if (chkEyeScreening.Checked)
        {
            FitnessReportBO.EYE_SCREENING = "Y";
        }
        else
        {
            FitnessReportBO.EYE_SCREENING = "";
        }
        if (ddlEyeScreening.SelectedIndex > 0)
        {
            FitnessReportBO.EYE_SCREENING_TYPE = ddlEyeScreening.SelectedItem.Text.ToString();
        }
        FitnessReportBO.EYE_SCREENING_REMARKS = txtEyeScreening.Text.Trim();
        if (chkSkinScreening.Checked)
        {
            FitnessReportBO.SKIN_SCREENING = "Y";
        }
        else
        {
            FitnessReportBO.SKIN_SCREENING = "";
        }
        if (ddlSkinScreening.SelectedIndex > 0)
        {
            FitnessReportBO.SKIN_SCREENING_TYPE = ddlSkinScreening.SelectedItem.Text.ToString();
        }
        FitnessReportBO.SKIN_SCREENING_REMARKS = txtSkinScreening.Text.Trim();
        if (chkUSG.Checked)
        {
            FitnessReportBO.USG = "Y";
        }
        else
        {
            FitnessReportBO.USG = "";
        }
        if (ddlUSG.SelectedIndex > 0)
        {
            FitnessReportBO.USG_TYPE = ddlUSG.SelectedItem.Text.ToString();
        }
        FitnessReportBO.USG_REMARKS = txtUSGRemarks.Text.Trim();
        if (chkECG.Checked)
        {
            FitnessReportBO.ECG = "Y";
        }
        else
        {
            FitnessReportBO.ECG = "";
        }
        if (ddlECG.SelectedIndex > 0)
        {
            FitnessReportBO.ECG_TYPE = ddlECG.SelectedItem.Text.ToString();
        }
        FitnessReportBO.ECG_REMARKS = txtECGRemarks.Text.Trim();
        FitnessReportBO.OTHERS = txtOthers.Text.Trim();
        if (txtDateofVisit.Text.Length > 0)
        {
            FitnessReportBO.DATEOFVISIT = Convert.ToString(txtDateofVisit.Text.Trim());
        }
        else
        {
            FitnessReportBO.DATEOFVISIT = "";
        }
        FitnessReportBO.BLOOD_COUNT = txtBloodCount.Text.Trim();
        FitnessReportBO.DIFFERENTIAL_COUNT_N = txtCount_N.Text.Trim();
        FitnessReportBO.DIFFERENTIAL_COUNT_E = txtCount_E.Text.Trim();
        FitnessReportBO.DIFFERENTIAL_COUNT_L = txtCount_L.Text.Trim();
        FitnessReportBO.DIFFERENTIAL_COUNT_M = txtCount_M.Text.Trim();
        FitnessReportBO.DIFFERENTIAL_COUNT_B = txtCount_B.Text.Trim();
        FitnessReportBO.HEMOGLOBIN = txtHemoglobin.Text.Trim();
        FitnessReportBO.BLOOD_CHOLESTEROL = txtBloodCholesterol.Text.Trim();
        FitnessReportBO.BLOOD_CREATININE = txtBloodCreatinine.Text.Trim();
        if (ddlBloodGrouping.SelectedIndex > 0)
        {
            FitnessReportBO.BLOOD_GROUPING_AND_TYPING = ddlBloodGrouping.SelectedItem.Text.ToString();
        }
        FitnessReportBO.PERIPHERAL_SMEAR = txtPeripheralSmear.Text.Trim();
        FitnessReportBO.SPUTUM_MICROSCOPY = txtSputumMicroscopy.Text.Trim();
        if (ddlUrineAlbumin.SelectedIndex > 0)
        {
            FitnessReportBO.URINE_ALBUMIN = ddlUrineAlbumin.SelectedItem.Text.ToString();
        }
        if (ddlUrineSugar.SelectedIndex > 0)
        {
            FitnessReportBO.URINE_SUGAR = ddlUrineSugar.SelectedItem.Text.ToString();
        }
        FitnessReportBO.URINE_DEPOSITS = txtUrineDeposits.Text.Trim();
        if (chkXRAY.Checked)
        {
            FitnessReportBO.X_RAY = "Y";
        }
        else
        {
            FitnessReportBO.X_RAY = "";
        }
        if (ddlXRAY.SelectedIndex > 0)
        {
            FitnessReportBO.X_RAY_TYPE = ddlXRAY.SelectedItem.Text.ToString();
        }
        FitnessReportBO.X_RAY_REMARKS = txtXRAYRemarks.Text.Trim();
        FitnessReportBO.GENERAL_EXAMINATION = txtGeneralExamination.Text.Trim();
        if (txtReviewDate.Text.Length > 0)
        {
            FitnessReportBO.REVIEW_DATE = Convert.ToString(txtReviewDate.Text.Trim());
        }
        else
        {
            FitnessReportBO.REVIEW_DATE = "";
        }
        FitnessReportBO.USERROLE = Convert.ToString(Session["userRole"]);
        if (Status.Equals("SUBMITTED"))
        {
            FitnessReportBO.SUBMIT_BY = Convert.ToString(Session["userid"]);
            DateTime chequedt;
            string dformat = "dd/MM/yyyy hh:mm:ss tt";
            string ddDate = DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss tt");
            if (DateTime.TryParseExact(ddDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out chequedt))
            {
            }

            FitnessReportBO.SUBMIT_DATE = chequedt.ToString();
        }
        FitnessReportBO.SUBMIT_STATUS = Status;
        string refnoprefix = "";
        string refid = objWellnessBAL.Wellness_ReportInsert(FitnessReportBO, refnoprefix);
        return refid;
    }
    protected void chkEyeScreening_CheckedChanged(object sender, EventArgs e)
    {
        CommonCheckBox();
        dateofvisitValidation();
    }
    protected void chkSkinScreening_CheckedChanged(object sender, EventArgs e)
    {
        CommonCheckBox();
        dateofvisitValidation();
    }
    protected void chkUSG_CheckedChanged(object sender, EventArgs e)
    {
        CommonCheckBox();
        dateofvisitValidation();
    }
    protected void chkECG_CheckedChanged(object sender, EventArgs e)
    {
        CommonCheckBox();
        dateofvisitValidation();
    }
    protected void chkXRAY_CheckedChanged(object sender, EventArgs e)
    {
        CommonCheckBox();
        dateofvisitValidation();
    }
    protected void CommonCheckBox()
    {
        if (chkEyeScreening.Checked == true)
        {
            ddlEyeScreening.Enabled = true;
            txtEyeScreening.Enabled = true;
        }
        else
        {
            ddlEyeScreening.SelectedIndex = 0;
            txtEyeScreening.Text = string.Empty;
            ddlEyeScreening.Enabled = false;
            txtEyeScreening.Enabled = false;
        }
        if (chkSkinScreening.Checked == true)
        {
            ddlSkinScreening.Enabled = true;
            txtSkinScreening.Enabled = true;
        }
        else
        {
            ddlSkinScreening.SelectedIndex = 0;
            txtSkinScreening.Text = string.Empty;
            ddlSkinScreening.Enabled = false;
            txtSkinScreening.Enabled = false;
        }
        if (chkUSG.Checked == true)
        {
            ddlUSG.Enabled = true;
            txtUSGRemarks.Enabled = true;
        }
        else
        {
            ddlUSG.SelectedIndex = 0;
            txtUSGRemarks.Text = string.Empty;
            ddlUSG.Enabled = false;
            txtUSGRemarks.Enabled = false;
        }
        if (chkECG.Checked == true)
        {
            ddlECG.Enabled = true;
            txtECGRemarks.Enabled = true;
        }
        else
        {
            ddlECG.SelectedIndex = 0;
            txtECGRemarks.Text = string.Empty;
            ddlECG.Enabled = false;
            txtECGRemarks.Enabled = false;
        }
        if (chkXRAY.Checked == true)
        {
            ddlXRAY.Enabled = true;
            txtXRAYRemarks.Enabled = true;
        }
        else
        {
            ddlXRAY.SelectedIndex = 0;
            txtXRAYRemarks.Text = string.Empty;
            ddlXRAY.Enabled = false;
            txtXRAYRemarks.Enabled = false;
        }
    }
    protected void txtHeights_TextChanged(object sender, EventArgs e)
    {
        if (txtHeights.Text.Length > 0 && txtWeights.Text.Length > 0)
        {
            double Heights = Convert.ToDouble(txtHeights.Text) / 100;
            double BPcalc = (Convert.ToDouble(txtWeights.Text) / (Heights * Heights));
            if (BPcalc.ToString().Length > 4)
            {
                txtBMI.Text = BPcalc.ToString().Substring(0, 4);
            }
             
        }
    }
    protected void txtWeights_TextChanged(object sender, EventArgs e)
    {
        if (txtHeights.Text.Length > 0 && txtWeights.Text.Length > 0)
        {
            double Heights = Convert.ToDouble(txtHeights.Text) / 100;
            double BPcalc = (Convert.ToDouble(txtWeights.Text) / (Heights * Heights));
            if (BPcalc.ToString().Length > 4)
            {
                txtBMI.Text = BPcalc.ToString().Substring(0, 4);
            }
        }
    }

    private bool FinalValidation(string saveType)
    {
        if (txtHeights.Text.Length > 0 && txtWeights.Text.Length < 1)
        {
            lblErrormsg.Text = "Please enter the weight !!!";
            return false;
        }
        else if (txtWeights.Text.Length > 0 && txtHeights.Text.Length < 1)
        {
            lblErrormsg.Text = "Please enter the height !!!";
            return false;
        }
        if (txtBP.Text.Length > 0 && txtBP1.Text.Length < 1)
        {
            lblErrormsg.Text = "Please enter the BP second value  !!!";
            return false;
        }
        else if (txtBP.Text.Length > 0 && txtBP1.Text.Length < 1)
        {
            lblErrormsg.Text = "Please enter the BP first value !!!";
            return false;
        }
        if (chkEyeScreening.Checked)
        {
            if (ddlEyeScreening.SelectedIndex == 0)
            {
                lblErrormsg.Text = "Please select the Eye screening type !!!";
                return false;
            }
            //if (txtEyeScreening.Text.Length  == 0)
            //{
            //    lblErrormsg.Text = "Please Enter the Eye screening Remarks !!!";
            //    return false;
            //}
        }
        if (chkSkinScreening.Checked)
        {
            if (ddlSkinScreening.SelectedIndex == 0)
            {
                lblErrormsg.Text = "Please select the Skin screening type !!!";
                return false;
            }
            //if (txtSkinScreening.Text.Length == 0)
            //{
            //    lblErrormsg.Text = "Please Enter the Skin screening Remarks !!!";
            //    return false;
            //}
        }
        if (chkUSG.Checked)
        {
            if (ddlUSG.SelectedIndex == 0)
            {
                lblErrormsg.Text = "Please select the USG type !!!";
                return false;
            }
            //if (txtUSGRemarks.Text.Length == 0)
            //{
            //    lblErrormsg.Text = "Please Enter the USG Remarks !!!";
            //    return false;
            //}
        }
        if (chkECG.Checked)
        {
            if (ddlECG.SelectedIndex == 0)
            {
                lblErrormsg.Text = "Please select the ECG type !!!";
                return false;
            }
            //if (txtECGRemarks.Text.Length == 0)
            //{
            //    lblErrormsg.Text = "Please Enter the ECG Remarks !!!";
            //    return false;
            //}
        }
        if (chkXRAY.Checked)
        {
            if (ddlXRAY.SelectedIndex == 0)
            {
                lblErrormsg.Text = "Please select the Xray type !!!";
                return false;
            }
            //if (txtXRAYRemarks.Text.Length == 0)
            //{
            //    lblErrormsg.Text = "Please Enter the Xray Remarks !!!";
            //    return false;
            //}
        }

        if (txtDateofVisit.Text.Trim().Length > 0)
        {
            DateTime selectedDate;
            string dformat = "dd/MM/yyyy";
            string ddDate = txtDateofVisit.Text.Trim();
            if (DateTime.TryParseExact(ddDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out selectedDate))
            {
            }
            DateTime curDate;
            string cDate = DateTime.Now.ToString(dformat);
            if (DateTime.TryParseExact(cDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out curDate))
            {
            }

            if (selectedDate > curDate)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Date of visit should be Less than or equal to current date !!!');", true);
                lblErrormsg.Text = "Date of visit should be Less than or equal to current date !!!";
                return false;
            }
        }
        
        //if (txtReviewDate.Text.Trim().Length > 0)
        //{
        //    DateTime selectedDate;
        //    string dformat = "dd/MM/yyyy";
        //    string ddDate = txtReviewDate.Text.Trim();
        //    if (DateTime.TryParseExact(ddDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out selectedDate))
        //    {
        //    }
        //    DateTime curDate;
        //    string cDate = DateTime.Now.ToString(dformat);
        //    if (DateTime.TryParseExact(cDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out curDate))
        //    {
        //    }

        //    if (selectedDate > curDate)
        //    {
        //        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Review date should be Less than or equal to current date !!!');", true);
        //        lblErrormsg.Text = "Review date should be Less than or equal to current date !!!";
        //        return false;
        //    }
        //}

        if (txtDateofVisit.Text.Trim().Length > 0 && txtReviewDate.Text.Trim().Length > 0)
        {
            DateTime visitDate;
            string dformat = "dd/MM/yyyy";
            string ddDate = txtDateofVisit.Text.Trim();
            if (DateTime.TryParseExact(ddDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out visitDate))
            {
            }

            DateTime reviewDate;
            string rdformat = "dd/MM/yyyy";
            string rdDate = txtReviewDate.Text.Trim();
            if (DateTime.TryParseExact(rdDate, rdformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out reviewDate))
            {
            }

            if (visitDate > reviewDate)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Visited date should be Less than or equal to Review date !!!');", true);
                lblErrormsg.Text = "Visited date should be Less than or equal to Review date !!!";
                return false;
            }

            if (reviewDate < visitDate)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Visited date should be Less than or equal to Review date !!!');", true);
                lblErrormsg.Text = "Review date should be Grater than or equal to Visited date !!!";
                return false;
            }
        }
        if (saveType.Equals("Final") && txtDateofVisit.Text.Trim().Length != 10)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select the Visited date !!!');", true);
            lblErrormsg.Text = "Please Select the Visited date !!!";
            return false;
        }



        return true;
    }

    protected void btnPrint_Click(object sender, EventArgs e)
    {
        string Refno =  lblPin.Text.Trim();
        string reportRefno = lblReportRefno.Text.Trim();
        //if (Refno.Length > 0 && reportRefno.Length > 0 && lblStatus.Text.Trim().Equals("Status : SUBMITTED"))
        if (Refno.Length > 0 && reportRefno.Length > 0)
        {
            //Response.Redirect("WellnessIdCard.aspx?REFNO=" + Refno + "&REPORTREFNO=" + reportRefno);
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "popup", "window.open('" + "WellnessIdCard.aspx?REFNO=" + Refno + "&REPORTREFNO=" + reportRefno + "','_blank')", true);
        }
        else
        {
            lblErrormsg.Text = "Please Submit the report and try";
        }
    }
    protected void txtDateofVisit_TextChanged(object sender, EventArgs e)
    {
        dateofvisitValidation();
    }
    protected void dateofvisitValidation()
    {
        if (txtDateofVisit.Text.Trim().Length > 0)
        {
            DateTime visitDate;
            string visitedDates = String.Empty;
            string dformat = "dd/MM/yyyy";
            string ddDate = txtDateofVisit.Text.Trim();
            if (DateTime.TryParseExact(ddDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out visitDate))
            {
                visitedDates = visitDate.AddYears(+1).ToString("dd/MM/yyyy");

            }
            if (lblGender.Text.Trim().Equals("Female"))
            {
                if (ddlCancerBreast.SelectedItem.Text.Trim().Equals("Normal") && ddlCancerOral.SelectedItem.Text.Trim().Equals("Normal") && (chkSkinScreening.Checked == false || (chkSkinScreening.Checked == true && ddlSkinScreening.SelectedItem.Text.Trim().Equals("Normal"))) && (chkUSG.Checked == false || (chkUSG.Checked == true && ddlUSG.SelectedItem.Text.Trim().Equals("Normal"))) && (chkECG.Checked == false || (chkECG.Checked == true && ddlECG.SelectedItem.Text.Trim().Equals("Normal"))) && (chkXRAY.Checked == false || (chkXRAY.Checked == true && ddlXRAY.SelectedItem.Text.Trim().Equals("Normal"))))
                {
                    txtReviewDate.Text = visitedDates;
                }
                else
                {
                    txtReviewDate.Text = "";
                }
            }
            else
            {
                if (ddlCancerOral.SelectedItem.Text.Trim().Equals("Normal") && (chkSkinScreening.Checked == false || (chkSkinScreening.Checked == true && ddlSkinScreening.SelectedItem.Text.Trim().Equals("Normal"))) && (chkUSG.Checked == false || (chkUSG.Checked == true && ddlUSG.SelectedItem.Text.Trim().Equals("Normal"))) && (chkECG.Checked == false || (chkECG.Checked == true && ddlECG.SelectedItem.Text.Trim().Equals("Normal"))) && (chkXRAY.Checked == false || (chkXRAY.Checked == true && ddlXRAY.SelectedItem.Text.Trim().Equals("Normal"))))
                {
                    txtReviewDate.Text = visitedDates;
                }
                else
                {
                    txtReviewDate.Text = "";
                }
            }

        }
    }
    
    protected void ddlSkinScreening_SelectedIndexChanged(object sender, EventArgs e)
    {
        dateofvisitValidation();
    }
    protected void ddlUSG_SelectedIndexChanged(object sender, EventArgs e)
    {
        dateofvisitValidation();
    }
    protected void ddlECG_SelectedIndexChanged(object sender, EventArgs e)
    {
        dateofvisitValidation();
    }
    protected void ddlXRAY_SelectedIndexChanged(object sender, EventArgs e)
    {
        dateofvisitValidation();
    }
    protected void ddlCancerOral_SelectedIndexChanged(object sender, EventArgs e)
    {
        dateofvisitValidation();
    }
    protected void ddlCancerBreast_SelectedIndexChanged(object sender, EventArgs e)
    {
        dateofvisitValidation();
    }
}
