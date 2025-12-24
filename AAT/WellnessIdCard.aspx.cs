using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class AAT_WellnessIdCard : System.Web.UI.Page
{
    WellnessBAL objWellnessBAL = new WellnessBAL();
    protected void Page_Load(object sender, EventArgs e)
    {
        DataSet wellnessData = null;
        wellnessData = new DataSet();
        DataTable wellnessDT = null;
        if (Request.QueryString["REFNO"] != null && Request.QueryString["REPORTREFNO"] != null)
        {
            //ddlCancerCervix.Items.AddRange(objWellnessBAL.GetAllCancerCervix());
            //ddlCancerBreast.Items.AddRange(objWellnessBAL.GetAllCancerBreast());
            //ddlCancerOral.Items.AddRange(objWellnessBAL.GetAllCancerOral());
            //ddlBloodGrouping.Items.AddRange(objWellnessBAL.GetAllBloodGroupingTyping());
            //ddlUrineAlbumin.Items.AddRange(objWellnessBAL.GetAllUrineAlbumin());
            //ddlUrineSugar.Items.AddRange(objWellnessBAL.GetAllUrineSugar());
            //ddlEyeScreening.Items.AddRange(objWellnessBAL.GetAllEyeScreening());
            //ddlSkinScreening.Items.AddRange(objWellnessBAL.GetAllSkinScreening());
            //ddlUSG.Items.AddRange(objWellnessBAL.GetAllUSG());
            //ddlECG.Items.AddRange(objWellnessBAL.GetAllECG());
            //ddlXRAY.Items.AddRange(objWellnessBAL.GetAllXRAY());
            UserGroupAAtHospDetails();
            if (lblUserGroup.Text.Trim().Equals("DMS"))
            {
                lblBlocktext.Visible = true;
                lblBlock.Visible = true; 
                DMS1.Visible = true;
                DMS2.Visible = true;
            }
            wellnessData = objWellnessBAL.GetWellnessrDisplay(Request.QueryString["REFNO"], Request.QueryString["REPORTREFNO"].ToString(), lblUserGroup.Text.Trim());

            wellnessDT = wellnessData.Tables[0];
            if (wellnessDT.Rows.Count > 0)
            {
                DataRow wellnessinfo = wellnessDT.Rows[0];
                lblPin.Text = wellnessinfo["refno"].ToString();
                lblReportRefno.Text = wellnessinfo["REPORTREFNO"].ToString();
                lblPatientName.Text = wellnessinfo["PATIENT_NAME"].ToString();
                lblDateOfBirth.Text = wellnessinfo["DATE_OF_BIRTH1"].ToString();
                //lblAge.Text = wellnessinfo["AGE"].ToString() + " " + wellnessinfo["AGE_TIME"].ToString();
                if (wellnessinfo["GENDER"].ToString().Equals("M"))
                {
                    lblGender.Text = "Male";
                }
                else if(wellnessinfo["GENDER"].ToString().Equals("F"))
                {
                    lblGender.Text = "Female";
                }
                else
                {
                    lblGender.Text = "Transgender";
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
                //if (DdlProvider.Items.FindByValue(wellnessinfo["TPA_CODE"].ToString()) != null)
                //{
                //    DdlProvider.ClearSelection();
                //    DdlProvider.Items.FindByValue(wellnessinfo["TPA_CODE"].ToString()).Selected = true;
                //}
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
                //lblPHC.Text = wellnessinfo["PHC_UHP_NAME"].ToString();
                //lblHsc.Text = wellnessinfo["HSC_NAME"].ToString();
                //lblBlock.Text = wellnessinfo["BLOCK_NAME"].ToString();
                //txtVHN.Text = wellnessinfo["VHN"].ToString();
                if (lblUserGroup.Text.Trim().Equals("DMS"))
                {
                    lblPHC.Text = wellnessinfo["PHC_UHP_NAME"].ToString();
                    lblHsc.Text = wellnessinfo["HSC_NAME"].ToString();
                    lblBlock.Text = wellnessinfo["BLOCK_NAME"].ToString();
                    lblVHN.Text = wellnessinfo["VHN"].ToString();
                }
              
                 
                lblHeight.Text = wellnessinfo["HEIGHTS"].ToString();
                lblWeight.Text = wellnessinfo["WEIGHTS"].ToString();
                lblBMI.Text = wellnessinfo["BMI"].ToString();
                if (wellnessinfo["BP"].ToString().Length > 0 && wellnessinfo["BP1"].ToString().Length > 0)
                {
                    lblBP.Text = wellnessinfo["BP"].ToString() + " / ";
                    lblBP1.Text = wellnessinfo["BP1"].ToString();
                }
                lblPR.Text = wellnessinfo["PR"].ToString();
                lblRBS.Text = wellnessinfo["RBS"].ToString();
                lblCancerCervix.Text = wellnessinfo["CANCER_CERVIX"].ToString();
                //if (ddlCancerCervix.Items.FindByText(wellnessinfo["CANCER_CERVIX"].ToString()) != null)
                //{
                //    ddlCancerCervix.Items.FindByText(wellnessinfo["CANCER_CERVIX"].ToString()).Selected = true;
                //    lblCancerCervix.Text = ddlCancerCervix.SelectedItem.Text;
                //}
                lblCancerBreast.Text = wellnessinfo["CANCER_BREAST"].ToString();
                //if (ddlCancerBreast.Items.FindByText(wellnessinfo["CANCER_BREAST"].ToString()) != null)
                //{
                //    ddlCancerBreast.Items.FindByText(wellnessinfo["CANCER_BREAST"].ToString()).Selected = true;
                //    lblCancerBreast.Text = ddlCancerBreast.SelectedItem.Text;
                //}
                lblCancerOral.Text = wellnessinfo["CANCER_ORAL"].ToString();
                //if (ddlCancerOral.Items.FindByText(wellnessinfo["CANCER_ORAL"].ToString()) != null)
                //{
                //    ddlCancerOral.Items.FindByText(wellnessinfo["CANCER_ORAL"].ToString()).Selected = true;
                //    lblCancerOral.Text = ddlCancerOral.SelectedItem.Text;
                //}
                lblEyeAcuityVision.Text = wellnessinfo["EYE_ACUITYVISION"].ToString();
                lblEyeScreening.Text = wellnessinfo["EYE_SCREENING_TYPE"].ToString();
                //if (wellnessinfo["EYE_SCREENING"].ToString().Equals("Y"))
                //{
                //    if (ddlEyeScreening.Items.FindByText(wellnessinfo["EYE_SCREENING_TYPE"].ToString()) != null)
                //    {
                //        ddlEyeScreening.Items.FindByText(wellnessinfo["EYE_SCREENING_TYPE"].ToString()).Selected = true;
                //        lblEyeScreening.Text = ddlEyeScreening.SelectedItem.Text;
                //    }
                //} 
                lblSkinScreening.Text = wellnessinfo["SKIN_SCREENING_TYPE"].ToString();
                //if (wellnessinfo["SKIN_SCREENING"].ToString().Equals("Y"))
                //{
                //    if (ddlSkinScreening.Items.FindByText(wellnessinfo["SKIN_SCREENING_TYPE"].ToString()) != null)
                //    {
                //        ddlSkinScreening.Items.FindByText(wellnessinfo["SKIN_SCREENING_TYPE"].ToString()).Selected = true;
                //        lblSkinScreening.Text = ddlSkinScreening.SelectedItem.Text;
                //    }
                //}
                lblUSG.Text = wellnessinfo["USG_ABDOMEN_TYPE"].ToString();
                //if (wellnessinfo["USG_ABDOMEN"].ToString().Equals("Y"))
                //{
                //    if (ddlUSG.Items.FindByText(wellnessinfo["USG_ABDOMEN_TYPE"].ToString()) != null)
                //    {
                //        ddlUSG.Items.FindByText(wellnessinfo["USG_ABDOMEN_TYPE"].ToString()).Selected = true;
                //        lblUSG.Text = ddlUSG.SelectedItem.Text;
                //    }
                //}                
                lblECG.Text = wellnessinfo["ECG_TYPE"].ToString();
                //if (wellnessinfo["ECG"].ToString().Equals("Y"))
                //{
                //    if (ddlECG.Items.FindByText(wellnessinfo["ECG_TYPE"].ToString()) != null)
                //    {
                //        ddlECG.Items.FindByText(wellnessinfo["ECG_TYPE"].ToString()).Selected = true;
                //    }
                //    lblECG.Text = ddlECG.SelectedItem.Text;
                //} 
                lblOthers.Text = wellnessinfo["OTHERS"].ToString();
                lblDateofVisit.Text = wellnessinfo["DATEOFVISIT1"].ToString();
                lblBloodCount.Text = wellnessinfo["BLOOD_COUNT"].ToString();
                lblCount_N.Text = wellnessinfo["DIFFERENTIAL_COUNT_N"].ToString();
                lblCount_E.Text = wellnessinfo["DIFFERENTIAL_COUNT_E"].ToString();
                lblCount_L.Text = wellnessinfo["DIFFERENTIAL_COUNT_L"].ToString();
                lblCount_M.Text = wellnessinfo["DIFFERENTIAL_COUNT_M"].ToString();
                lblCount_B.Text = wellnessinfo["DIFFERENTIAL_COUNT_B"].ToString();
                lblHemoglobin.Text = wellnessinfo["HEMOGLOBIN"].ToString();
                lblBloodCholesterol.Text = wellnessinfo["BLOOD_CHOLESTEROL"].ToString();
                lblBloodCreatinine.Text = wellnessinfo["BLOOD_CREATININE"].ToString();
                lblBloodGrouping.Text = wellnessinfo["BLOOD_GROUPING_AND_TYPING"].ToString();
                //if (ddlBloodGrouping.Items.FindByText(wellnessinfo["BLOOD_GROUPING_AND_TYPING"].ToString()) != null)
                //{
                //    ddlBloodGrouping.Items.FindByText(wellnessinfo["BLOOD_GROUPING_AND_TYPING"].ToString()).Selected = true;
                //    lblBloodGrouping.Text = ddlBloodGrouping.SelectedItem.Text;
                //}
                lblPeripheralSmear.Text = wellnessinfo["PERIPHERAL_SMEAR"].ToString();
                lblSputumMicroscopy.Text = wellnessinfo["SPUTUM_MICROSCOPY"].ToString();
                lblUrineAlbumin.Text = wellnessinfo["URINE_ALBUMIN"].ToString();
                //if (ddlUrineAlbumin.Items.FindByText(wellnessinfo["URINE_ALBUMIN"].ToString()) != null)
                //{
                //    ddlUrineAlbumin.Items.FindByText(wellnessinfo["URINE_ALBUMIN"].ToString()).Selected = true;
                //    lblUrineAlbumin.Text = ddlUrineAlbumin.SelectedItem.Text;
                //}
                lblUrineSugar.Text = wellnessinfo["URINE_SUGAR"].ToString();
                //if (ddlUrineSugar.Items.FindByText(wellnessinfo["URINE_SUGAR"].ToString()) != null)
                //{
                //    ddlUrineSugar.Items.FindByText(wellnessinfo["URINE_SUGAR"].ToString()).Selected = true;
                //    lblUrineSugar.Text = ddlUrineSugar.SelectedItem.Text;
                //}
                lblUrineDeposits.Text = wellnessinfo["URINE_DEPOSITS"].ToString();
                lblXray.Text = wellnessinfo["X_RAY_TYPE"].ToString();
                //if (wellnessinfo["X_RAY"].ToString().Equals("Y"))
                //{
                //    if (ddlXRAY.Items.FindByText(wellnessinfo["X_RAY_TYPE"].ToString()) != null)
                //    {
                //        ddlXRAY.Items.FindByText(wellnessinfo["X_RAY_TYPE"].ToString()).Selected = true;
                //        lblXray.Text = ddlXRAY.SelectedItem.Text;
                //    }
                //}  
                lblGeneralExamination.Text = wellnessinfo["GENERAL_EXAMINATION"].ToString();
                lblReviewDate.Text = wellnessinfo["REVIEW_DATE1"].ToString();

            }
            
        }
    }

    protected void UserGroupAAtHospDetails()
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