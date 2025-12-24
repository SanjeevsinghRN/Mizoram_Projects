using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

public partial class CGHS_HealthCampAttendeePrint : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    HCAttendeeBAL objHCAttendeeBAL = null;
    HelperDateUI objHelperDateUI =null;
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        DataTable HCDetailsdt = null;
        string entitycode = "";
        string entitytype = "";
        string refno = Convert.ToString(Request.QueryString["refno"]);
        string attendeeId = Convert.ToString(Request.QueryString["attendeeid"]);
        try
        {
            Page.EnableViewState = false;
            if (!IsPostBack)
            {
                objHCAttendeeBAL = new HCAttendeeBAL();
                HCDetailsdt = new DataTable();
                if (!string.IsNullOrEmpty(refno) && !string.IsNullOrEmpty(attendeeId))
                {
                    if (!IsCampIdValid(refno))
                    {                        
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Invalid Ref No !!');window.close();", true);
                    }
                    else
                    {
                        if (refno.Length > 3 && attendeeId.Length > 3)
                        {
                            entitycode = Convert.ToString(Session["entitycode"]);
                            entitytype = Convert.ToString(Session["entitytype"]);                            
                            HCDetailsdt = objHCAttendeeBAL.GetHealthCampDetails(entitytype,entitycode, refno);
                            if (HCDetailsdt.Rows.Count > 0)
                            {
                                FillHCDetails(HCDetailsdt);                                
                            }
                            if (!string.IsNullOrEmpty(attendeeId))
                            {
                                if (attendeeId.Length > 3)
                                {
                                    FillAttendeeDetails(refno, attendeeId);
                                }
                            }
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Invalid Ref No or Attendee Id!!');window.close();", true);

                        }
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Invalid Ref No. or History Id !!');window.close();", true);
                }
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('There seems to be an Exception.  !!');window.close();", true);
            throw ex;
        }
    }
    #endregion

    #region PRIVATE METHODS
    private bool IsCampIdValid(string refno)
    {
        bool flag = false;
        string entitytype = Convert.ToString(Session["entitytype"]);
        string entitycode = Convert.ToString(Session["entitycode"]);
        objHCAttendeeBAL = new HCAttendeeBAL();
        try
        {
            flag = objHCAttendeeBAL.IsCampIdValid(refno, entitytype, entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return flag;
    }

    private void FillHCDetails(DataTable dt)
    {
        lblCampId.Text = Convert.ToString(dt.Rows[0]["REFNO"]);
        //hidParticipatingHospCode.Value = Convert.ToString(dt.Rows[0]["HOSPCODE"]);
        lblParticipatingHospital.Text = Convert.ToString(dt.Rows[0]["HOSPNAME"]);
        lblDateFrom.Text = Convert.ToString(dt.Rows[0]["DATEFROM"]);
        lblDateTo.Text = Convert.ToString(dt.Rows[0]["DATETO"]);
        lblHospAddress.Text = Convert.ToString(dt.Rows[0]["HOSPADDRESS"]);
        lblCampType.Text = Convert.ToString(dt.Rows[0]["CAMPTYPE"]);
        lblCampAddress.Text = Convert.ToString(dt.Rows[0]["HCADDRESS"]);
        lblContactNo.Text = Convert.ToString(dt.Rows[0]["HOSPCONTACT"]);
        lblCoordinatorName.Text = Convert.ToString(dt.Rows[0]["HCCOORDINATOR"]);
        lblCampDoctorName.Text = Convert.ToString(dt.Rows[0]["HCDOCNAME"]);
        foreach (DataRow dr in dt.Rows)
        {
            lblSpecialitiesCovered.Text += Convert.ToString(dr["SPECIALITIES"]) + "</br>";
        }
    }
    
    private void FillAttendeeDetails(string refno, string attendeeid)
    {
        objHCAttendeeBAL = new HCAttendeeBAL();
        //string attendeeId = Convert.ToString(Request.QueryString["attendeeid"]);

        DataTable AttendeeDetailsdt = new DataTable();
        AttendeeDetailsdt = objHCAttendeeBAL.FillAttendeeDetails(attendeeid);
        DataTable TestInvestdt = new DataTable();
        TestInvestdt = objHCAttendeeBAL.FillTestsInvestDetails(attendeeid);
        DataTable DrugDetailsdt = new DataTable();
        DrugDetailsdt = objHCAttendeeBAL.FillDrugDetails(attendeeid);
        DataTable ProvDiagdt = new DataTable();
        ProvDiagdt = objHCAttendeeBAL.FillProvDiagDetails(attendeeid);

        DataRow AttendeeRow = AttendeeDetailsdt.Rows[0];
        lblAttendeeName.Text = Convert.ToString(AttendeeRow["ATTENDEE"]);
        lblAttendeeAddress.Text = Convert.ToString(AttendeeRow["ADDRESS"]);
        lblCardType.Text = Convert.ToString(AttendeeRow["CARD_TYPE"]);        
        lblCardNo.Text = Convert.ToString(AttendeeRow["CARD_NO"]);
        lblFamilyHeadName.Text = Convert.ToString(AttendeeRow["FAMILY_HEAD_NAME"]);
        lblCaste.Text = Convert.ToString(AttendeeRow["CASTE"]);
        lblRelationship.Text = Convert.ToString(AttendeeRow["RELATIONSHIP_WITH_MAIN_MEMB"]);
        lblOccupation.Text = Convert.ToString(AttendeeRow["OCCUPATION"]);
        objHelperDateUI = new HelperDateUI();
        lblVisitDate.Text = objHelperDateUI.USToindia(Convert.ToDateTime(AttendeeRow["PATIENT_VISIT_DATE"]));
        if (DrugDetailsdt.Rows.Count > 0)
        {
            gdDrugPrescribed.DataSource = DrugDetailsdt;
            gdDrugPrescribed.DataBind();
            //ViewState["DrugDetailsPrescribedDt"] = DrugDetailsdt;
        }
        lblSmartCardNo.Text = Convert.ToString(AttendeeRow["SMART_CARD_NO"]);
        lblVillage.Text = Convert.ToString(AttendeeRow["VILLAGE"]);       
        lblContact.Text = Convert.ToString(AttendeeRow["CONTACT_NO"]);
        lblDOB.Text = objHelperDateUI.USToindia(Convert.ToDateTime(AttendeeRow["DATE_OF_BIRTH"]));
        if (Convert.ToString(AttendeeRow["SEX"]) == "M")
        {
            lblSex.Text = "Male";
        }
        else
        {
            lblSex.Text = "Female";
        }
        lblTaluk.Text = Convert.ToString(AttendeeRow["TALUK"]);
        lblDistrict.Text = Convert.ToString(AttendeeRow["DISTRICT"]);        
        lblChiefComplaint.Text = Convert.ToString(AttendeeRow["CHIEF_COMPLAINT"]);        
        if (TestInvestdt.Rows.Count > 0)
        {
            gdTestsAndInvestigations.DataSource = TestInvestdt;
            gdTestsAndInvestigations.DataBind();
            //ViewState["TestsInvestigationsDt"] = TestInvestdt;
        }
        lblSignsAndSymptoms.Text = Convert.ToString(AttendeeRow["SIGNS_AND_SYMPTOMS"]);        

        if (AttendeeRow["PATIENT_TYPE"].ToString() == "IP")
        {
            lblPatientType.Text = "InPatient";            
        }
        else if (AttendeeRow["PATIENT_TYPE"].ToString() == "OP")
        {
            lblPatientType.Text = "OutPatient";
        }
        if (ProvDiagdt.Rows.Count > 0)
        {
            gdProvisionalDiagnosis.DataSource = ProvDiagdt;
            gdProvisionalDiagnosis.DataBind();
            //ViewState["ProvisionalDiagDt"] = ProvDiagdt;
        }
        lblOpProcedure.Text = Convert.ToString(AttendeeRow["NAME_OF_OP_PROCEDURE"]);                
        lblFinalDiagnosis.Text = Convert.ToString(AttendeeRow["FINAL_DIAG_ICD_CODE"]);
        lblScreeningDoctor.Text = Convert.ToString(AttendeeRow["SCREENING_DOCTOR_NAME"]);
        lblReferredHospName.Text = Convert.ToString(AttendeeRow["REFERED_HOSP_NAME"]);
        lblSpeciality.Text = Convert.ToString(AttendeeRow["REFERED_HOSP_CODE"]);
        lblReportingDate.Text = objHelperDateUI.USToindia(Convert.ToDateTime(AttendeeRow["REPORTING_DATE"])) +" " + Convert.ToDateTime(AttendeeRow["REPORTING_DATE"]).ToShortTimeString();        
        lblRefHospAddress.Text = Convert.ToString(AttendeeRow["HOSP_REF_ADDRESS"]);
        lblSpeciality.Text = Convert.ToString(AttendeeRow["SPECIALITYNAME"]);
        lblSpecialist.Text = Convert.ToString(AttendeeRow["SPECIALIST_NAME"].ToString());
        lblRefHospContact.Text = Convert.ToString(AttendeeRow["HOSP_REF_CONTACT_NO"]);
    }

    private string GetPayerCode()
    {
        string refno = Convert.ToString(Request.QueryString["refno"]);
        string payercode = "";
        objHCAttendeeBAL = new HCAttendeeBAL();
        if (ViewState["PayerCode"] == null)
        {
            if (!string.IsNullOrEmpty(refno))
            {
                payercode = objHCAttendeeBAL.GetPayerCode(refno);
                ViewState["PayerCode"] = payercode;                
            }
        }
        payercode = (string)ViewState["PayerCode"];
        return payercode;
    }
    #endregion
}
