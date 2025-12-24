using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class PMJAY_PMJAY_PAID : System.Web.UI.Page
{
    Err_Log appErr = new Err_Log();
    PmJayBAL ObjPmJayBAL = new PmJayBAL();
    string pmjayDateFormat = "yyyy-MM-dd HH:mm:ss";
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {                
                appErr.Err_Log_Write("PMJAY SERVICE START");

                if(Request.QueryString["module"] !=null)
                {
                    string module = Request.QueryString["module"].ToString();
                    if(module.ToLower()=="preauth")
                    {
                        PreathCases("PREAUTH");
                    }
                    else if (module.ToLower() == "claims")
                    {
                        ClaimCases("CLAIMS");
                    }                    
                    if (module.ToLower() == "preauth_dc")
                    {
                        PreathCases("PREAUTH_DC");
                    }
                    else if (module.ToLower() == "claims_dc")
                    {
                        ClaimCases("CLAIMS_DC");
                    }
                    else if (module.ToLower() == "paid")
                    {
                        PaidCases("EPAYMENT");
                    }
                    else if (module.ToLower() == "paid_dc")
                    {
                        PaidCases("EPAYMENT_DC");
                    }
                    else if (module.ToLower() == "all")
                    {
                        PreathCases("PREAUTH");
                        ClaimCases("CLAIMS");

                        PreathCases("PREAUTH_DC");
                        ClaimCases("CLAIMS_DC");

                        AttachmentFiles("CLAIMS");
                        AttachmentFiles("CLAIMS_DC");

                        PaidCases("EPAYMENT");
                        PaidCases("EPAYMENT_DC");
                    }
                    else if (module.ToLower() == "paid_new")
                    {
                        PaidCasesNew("EPAYMENT");
                    }
                    else if (module.ToLower() == "paid_dc_new")
                    {
                        PaidCasesNew("EPAYMENT_DC");
                    }
                    else if (module.ToLower() == "attachment")
                    {
                        AttachmentFiles("CLAIMS");
                    }
                    else if (module.ToLower() == "attachment_dc")
                    {
                        AttachmentFiles("CLAIMS_DC");
                    }
                    else if (module.ToLower() == "attachment_hospital")
                    {
                        AttachmentFiles_HospEmpanel("HOSPITAL");
                    }
                    else if (module.ToLower() == "hospital_addln")
                    {
                        HospitalAdditionalData("HOSPITAL");
                    }                    
                    else if (module.ToLower() == "hospital_infra")
                    {
                        HospitalEmpanelInfraData("HOSPITAL");
                    }
                }               
                
                appErr.Err_Log_Write("PMJAY SERVICE END");
            }
        }
        catch (HttpException ex)
        {
        }
        catch (Exception ex)
        {
        }
    }

    private void PreathCases(string module)
    {
        //Not in pmjay - preauth
        DataTable dt = new DataTable();
        dt = ObjPmJayBAL.getPreauthCasesNotinPmjay(module);
        appErr.Err_Log_Write(module + " : " + dt.Rows.Count);
        for (int i = 0; i < dt.Rows.Count; i++)
        {
            PmJayTransactionBO PmJayTranBO = new PmJayTransactionBO();

            PmJayTranBO.stateLgdCode = PmJayBAL.stateLgdCode;
            PmJayTranBO.stateTrnId = dt.Rows[i]["stateTrnId"].ToString();
            PmJayTranBO.hospitalId = dt.Rows[i]["hospitalId"].ToString();
            PmJayTranBO.nhpmBeneficiaryId = dt.Rows[i]["nhpmBeneficiaryId"].ToString();
            PmJayTranBO.nhpmBeneficiarySrcId = dt.Rows[i]["nhpmBeneficiarySrcId"].ToString();
            PmJayTranBO.nhpmSchemeRenewalId = dt.Rows[i]["nhpmSchemeRenewalId"].ToString();
            PmJayTranBO.nhpmBeneficiaryFamilyId = dt.Rows[i]["nhpmBeneficiaryFamilyId"].ToString();
            PmJayTranBO.nhpmPatientName = dt.Rows[i]["nhpmPatientName"].ToString();
            PmJayTranBO.nhpmPatientAge = dt.Rows[i]["nhpmPatientAge"].ToString();
            PmJayTranBO.nhpmPatientGender = dt.Rows[i]["nhpmPatientGender"].ToString();
            PmJayTranBO.nhpmDiagnosisCode = dt.Rows[i]["nhpmDiagnosisCode"].ToString();
            PmJayTranBO.nhpmDiagnosisName = dt.Rows[i]["nhpmDiagnosisName"].ToString();

            string admdate = dt.Rows[i]["admissionDate"].ToString();
            PmJayTranBO.admissionDate = Convert.ToDateTime(admdate).ToString(pmjayDateFormat);

            string tddate = dt.Rows[i]["treatmentDate"].ToString();
            PmJayTranBO.treatmentDate = Convert.ToDateTime(tddate).ToString(pmjayDateFormat);

            string dcdate = dt.Rows[i]["dischargeDate"].ToString();
            PmJayTranBO.dischargeDate = Convert.ToDateTime(dcdate).ToString(pmjayDateFormat);

            PmJayTranBO.treatingDoctorRegNo = dt.Rows[i]["treatingDoctorRegNo"].ToString();
            PmJayTranBO.treatingDoctorName = dt.Rows[i]["treatingDoctorName"].ToString();
            PmJayTranBO.treatingDoctorQualification = dt.Rows[i]["treatingDoctorQualification"].ToString();
            PmJayTranBO.trnAmount = dt.Rows[i]["trnAmount"].ToString();
            PmJayTranBO.trnStatus = ObjPmJayBAL.getPmJayTransactionStatus("PREAUTH", dt.Rows[i]["trnStatus"].ToString());

            string tDate = dt.Rows[i]["trnEventDate"].ToString();
            PmJayTranBO.trnEventDate = Convert.ToDateTime(tDate).ToString(pmjayDateFormat);

            PmJayTranBO.trnDetails = dt.Rows[i]["trnDetails"].ToString();
            PmJayTranBO.aadharVerifiedYN = dt.Rows[i]["aadharVerifiedYN"].ToString();
            //PmJayTranBO.enhancementFlag = dt.Rows[i]["enhancementFlag"].ToString();

            double TotalAppAmount = 0;
            DataTable dtTotApp = ObjPmJayBAL.getPreauthTotalAppAmount(module, dt.Rows[i]["stateTrnId"].ToString(), dt.Rows[i]["HISTORYID"].ToString());
            if (dtTotApp.Rows.Count > 0)
            {
                string pmjayTotalAppAmount = !String.IsNullOrEmpty(dtTotApp.Rows[0]["totalappamount"].ToString()) ? dtTotApp.Rows[0]["totalappamount"].ToString() : "0";
                Double.TryParse(pmjayTotalAppAmount, out TotalAppAmount);
            }
            PmJayTranBO.enhancementFlag = TotalAppAmount > 0 ? "Y" : "N";

            PmJayTranBO.PACKAGE_PRO = dt.Rows[i]["PACKAGE_PRO"].ToString();
            PmJayTranBO.PACKAGE_RATE = dt.Rows[i]["PACKAGE_RATE"].ToString();
            PmJayTranBO.PACKAGE_PROC2 = dt.Rows[i]["PACKAGE_PROC2"].ToString();
            PmJayTranBO.PACKAGE_RATE2 = dt.Rows[i]["PACKAGE_RATE2"].ToString();
            PmJayTranBO.PACKAGE_PROC3 = dt.Rows[i]["PACKAGE_PROC3"].ToString();
            PmJayTranBO.PACKAGE_RATE3 = dt.Rows[i]["PACKAGE_RATE3"].ToString();
            PmJayTranBO.PACKAGE_PROC4 = dt.Rows[i]["PACKAGE_PROC4"].ToString();
            PmJayTranBO.PACKAGE_RATE4 = dt.Rows[i]["PACKAGE_RATE4"].ToString();
            PmJayTranBO.PACKAGE_PROC5 = dt.Rows[i]["PACKAGE_PROC5"].ToString();
            PmJayTranBO.PACKAGE_RATE5 = dt.Rows[i]["PACKAGE_RATE5"].ToString();

            PmJayTranBO.tpaCode = dt.Rows[i]["tpaCode"].ToString();
            PmJayTranBO.userId = dt.Rows[i]["userId"].ToString();
            PmJayTranBO.cmchistnStatus = dt.Rows[i]["cmchistnStatus"].ToString();
            PmJayTranBO.RESET_REFNO = string.Empty;
            PmJayTranBO.HISTORYID = dt.Rows[i]["HISTORYID"].ToString();

            //appErr.Err_Log_Write("PREAUTH : " + PmJayTranBO.stateTrnId);

            ObjPmJayBAL.testTransactionService(module, PmJayTranBO, string.Empty);

        }
    }

    private void ClaimCases(string module)
    {
        //Not in pmjay - claims
        DataTable dt = new DataTable();
        dt = ObjPmJayBAL.getClaimCasesNotinPmjay(module);
        appErr.Err_Log_Write(module + " : " + dt.Rows.Count);
        for (int i = 0; i < dt.Rows.Count; i++)
        {
            PmJayTransactionBO PmJayTranBO = new PmJayTransactionBO();

            PmJayTranBO.stateLgdCode = PmJayBAL.stateLgdCode;
            PmJayTranBO.stateTrnId = dt.Rows[i]["stateTrnId"].ToString();
            PmJayTranBO.hospitalId = dt.Rows[i]["hospitalId"].ToString();
            PmJayTranBO.nhpmBeneficiaryId = dt.Rows[i]["nhpmBeneficiaryId"].ToString();
            PmJayTranBO.nhpmBeneficiarySrcId = dt.Rows[i]["nhpmBeneficiarySrcId"].ToString();
            PmJayTranBO.nhpmSchemeRenewalId = dt.Rows[i]["nhpmSchemeRenewalId"].ToString();
            PmJayTranBO.nhpmBeneficiaryFamilyId = dt.Rows[i]["nhpmBeneficiaryFamilyId"].ToString();
            PmJayTranBO.nhpmPatientName = dt.Rows[i]["nhpmPatientName"].ToString();
            PmJayTranBO.nhpmPatientAge = dt.Rows[i]["nhpmPatientAge"].ToString();
            PmJayTranBO.nhpmPatientGender = dt.Rows[i]["nhpmPatientGender"].ToString();
            PmJayTranBO.nhpmDiagnosisCode = dt.Rows[i]["nhpmDiagnosisCode"].ToString();
            PmJayTranBO.nhpmDiagnosisName = dt.Rows[i]["nhpmDiagnosisName"].ToString();

            string admdate = dt.Rows[i]["admissionDate"].ToString();
            PmJayTranBO.admissionDate = Convert.ToDateTime(admdate).ToString(pmjayDateFormat);

            string tddate = dt.Rows[i]["treatmentDate"].ToString();
            PmJayTranBO.treatmentDate = Convert.ToDateTime(tddate).ToString(pmjayDateFormat);

            string dcdate = dt.Rows[i]["dischargeDate"].ToString();
            PmJayTranBO.dischargeDate = Convert.ToDateTime(dcdate).ToString(pmjayDateFormat);

            PmJayTranBO.treatingDoctorRegNo = dt.Rows[i]["treatingDoctorRegNo"].ToString();
            PmJayTranBO.treatingDoctorName = dt.Rows[i]["treatingDoctorName"].ToString();
            PmJayTranBO.treatingDoctorQualification = dt.Rows[i]["treatingDoctorQualification"].ToString();
            PmJayTranBO.trnAmount = dt.Rows[i]["trnAmount"].ToString();
            PmJayTranBO.trnStatus = ObjPmJayBAL.getPmJayTransactionStatus("CLAIMS", dt.Rows[i]["trnStatus"].ToString());

            string tDate = dt.Rows[i]["trnEventDate"].ToString();
            PmJayTranBO.trnEventDate = Convert.ToDateTime(tDate).ToString(pmjayDateFormat);

            PmJayTranBO.trnDetails = dt.Rows[i]["trnDetails"].ToString();
            PmJayTranBO.aadharVerifiedYN = dt.Rows[i]["aadharVerifiedYN"].ToString();
            PmJayTranBO.enhancementFlag = dt.Rows[i]["enhancementFlag"].ToString();

            PmJayTranBO.PACKAGE_PRO = dt.Rows[i]["PACKAGE_PRO"].ToString();
            PmJayTranBO.PACKAGE_RATE = dt.Rows[i]["PACKAGE_RATE"].ToString();
            PmJayTranBO.PACKAGE_PROC2 = dt.Rows[i]["PACKAGE_PROC2"].ToString();
            PmJayTranBO.PACKAGE_RATE2 = dt.Rows[i]["PACKAGE_RATE2"].ToString();
            PmJayTranBO.PACKAGE_PROC3 = dt.Rows[i]["PACKAGE_PROC3"].ToString();
            PmJayTranBO.PACKAGE_RATE3 = dt.Rows[i]["PACKAGE_RATE3"].ToString();
            PmJayTranBO.PACKAGE_PROC4 = dt.Rows[i]["PACKAGE_PROC4"].ToString();
            PmJayTranBO.PACKAGE_RATE4 = dt.Rows[i]["PACKAGE_RATE4"].ToString();
            PmJayTranBO.PACKAGE_PROC5 = dt.Rows[i]["PACKAGE_PROC5"].ToString();
            PmJayTranBO.PACKAGE_RATE5 = dt.Rows[i]["PACKAGE_RATE5"].ToString();

            PmJayTranBO.tpaCode = dt.Rows[i]["tpaCode"].ToString();
            PmJayTranBO.userId = dt.Rows[i]["userId"].ToString();
            PmJayTranBO.cmchistnStatus = dt.Rows[i]["cmchistnStatus"].ToString();
            PmJayTranBO.RESET_REFNO = string.Empty;
            PmJayTranBO.HISTORYID = dt.Rows[i]["HISTORYID"].ToString();

            ObjPmJayBAL.testTransactionService(module, PmJayTranBO, string.Empty);

        }
    }

    private void PaidCases(string module)
    {
        try
        {
            //paid
            DataTable dt = new DataTable();
            dt = ObjPmJayBAL.getPaidCases(module);
            appErr.Err_Log_Write(module + " : " + dt.Rows.Count);
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                #region "PMJAY API"
                PmJayTransactionBO PmJayTranBO = new PmJayTransactionBO();

                PmJayTranBO.stateLgdCode = PmJayBAL.stateLgdCode;
                PmJayTranBO.stateTrnId = dt.Rows[i]["stateTrnId"].ToString();
                PmJayTranBO.hospitalId = dt.Rows[i]["hospitalId"].ToString();
                PmJayTranBO.nhpmBeneficiaryId = dt.Rows[i]["nhpmBeneficiaryId"].ToString();
                PmJayTranBO.nhpmBeneficiarySrcId = dt.Rows[i]["nhpmBeneficiarySrcId"].ToString();
                PmJayTranBO.nhpmSchemeRenewalId = dt.Rows[i]["nhpmSchemeRenewalId"].ToString();
                PmJayTranBO.nhpmBeneficiaryFamilyId = dt.Rows[i]["nhpmBeneficiaryFamilyId"].ToString();
                PmJayTranBO.nhpmPatientName = dt.Rows[i]["nhpmPatientName"].ToString();
                PmJayTranBO.nhpmPatientAge = dt.Rows[i]["nhpmPatientAge"].ToString();
                PmJayTranBO.nhpmPatientGender = dt.Rows[i]["nhpmPatientGender"].ToString();
                PmJayTranBO.nhpmDiagnosisCode = dt.Rows[i]["nhpmDiagnosisCode"].ToString();
                PmJayTranBO.nhpmDiagnosisName = dt.Rows[i]["nhpmDiagnosisName"].ToString();

                string admdate = dt.Rows[i]["admissionDate"].ToString();
                PmJayTranBO.admissionDate = Convert.ToDateTime(admdate).ToString(pmjayDateFormat);

                string tddate = dt.Rows[i]["treatmentDate"].ToString();
                PmJayTranBO.treatmentDate = Convert.ToDateTime(tddate).ToString(pmjayDateFormat);

                string dcdate = dt.Rows[i]["dischargeDate"].ToString();
                PmJayTranBO.dischargeDate = Convert.ToDateTime(dcdate).ToString(pmjayDateFormat);

                PmJayTranBO.treatingDoctorRegNo = dt.Rows[i]["treatingDoctorRegNo"].ToString();
                PmJayTranBO.treatingDoctorName = dt.Rows[i]["treatingDoctorName"].ToString();
                PmJayTranBO.treatingDoctorQualification = dt.Rows[i]["treatingDoctorQualification"].ToString();
                PmJayTranBO.trnAmount = dt.Rows[i]["trnAmount"].ToString();
                PmJayTranBO.trnStatus = dt.Rows[i]["trnStatus"].ToString();

                string tDate = dt.Rows[i]["trnEventDate"].ToString();
                PmJayTranBO.trnEventDate = Convert.ToDateTime(tDate).ToString(pmjayDateFormat);

                PmJayTranBO.trnDetails = dt.Rows[i]["trnDetails"].ToString();
                PmJayTranBO.aadharVerifiedYN = dt.Rows[i]["aadharVerifiedYN"].ToString();
                PmJayTranBO.enhancementFlag = dt.Rows[i]["enhancementFlag"].ToString();

                PmJayTranBO.PACKAGE_PRO = dt.Rows[i]["PACKAGE_PRO"].ToString();
                PmJayTranBO.PACKAGE_RATE = dt.Rows[i]["PACKAGE_RATE"].ToString();
                PmJayTranBO.PACKAGE_PROC2 = dt.Rows[i]["PACKAGE_PROC2"].ToString();
                PmJayTranBO.PACKAGE_RATE2 = dt.Rows[i]["PACKAGE_RATE2"].ToString();
                PmJayTranBO.PACKAGE_PROC3 = dt.Rows[i]["PACKAGE_PROC3"].ToString();
                PmJayTranBO.PACKAGE_RATE3 = dt.Rows[i]["PACKAGE_RATE3"].ToString();
                PmJayTranBO.PACKAGE_PROC4 = dt.Rows[i]["PACKAGE_PROC4"].ToString();
                PmJayTranBO.PACKAGE_RATE4 = dt.Rows[i]["PACKAGE_RATE4"].ToString();
                PmJayTranBO.PACKAGE_PROC5 = dt.Rows[i]["PACKAGE_PROC5"].ToString();
                PmJayTranBO.PACKAGE_RATE5 = dt.Rows[i]["PACKAGE_RATE5"].ToString();

                PmJayTranBO.tpaCode = dt.Rows[i]["tpaCode"].ToString();
                PmJayTranBO.userId = dt.Rows[i]["userId"].ToString();
                PmJayTranBO.cmchistnStatus = dt.Rows[i]["cmchistnStatus"].ToString();
                PmJayTranBO.RESET_REFNO = dt.Rows[i]["RESET_REFNO"].ToString();
                PmJayTranBO.HISTORYID = dt.Rows[i]["HISTORYID"].ToString();

                #endregion

                #region "PMJAY New API"
                PmJayTransactionNewBO PmJayTranNewBO = new PmJayTransactionNewBO();
                PmJayTranNewBO.stateTrnId = dt.Rows[i]["stateTrnId"].ToString();
                PmJayTranNewBO.patientName = dt.Rows[i]["nhpmPatientName"].ToString();

                string gender = string.Empty;
                if (!String.IsNullOrEmpty(dt.Rows[i]["nhpmPatientGender"].ToString()))
                {
                    if (dt.Rows[i]["nhpmPatientGender"].ToString().ToLower().Equals("male"))
                    {
                        gender = "M";
                    }
                    else if (dt.Rows[i]["nhpmPatientGender"].ToString().ToLower().Equals("female"))
                    {
                        gender = "F";
                    }
                    else if (dt.Rows[i]["nhpmPatientGender"].ToString().ToLower().Equals("transgender"))
                    {
                        gender = "O";
                    }
                }
                PmJayTranNewBO.patientGender = gender;
                PmJayTranNewBO.patientAge = !String.IsNullOrEmpty(dt.Rows[i]["nhpmPatientAge"].ToString()) ? dt.Rows[i]["nhpmPatientAge"].ToString() : "0";

                if (!String.IsNullOrEmpty(dt.Rows[i]["patientDateOfBirth"].ToString()))
                {
                    DateTime dobDate;
                    if (DateTime.TryParseExact(dt.Rows[i]["patientDateOfBirth"].ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out dobDate))
                    {
                    }
                    PmJayTranNewBO.patientBirthYear = dobDate.Year.ToString();
                }
                else
                {
                    PmJayTranNewBO.patientBirthYear = string.Empty;
                }

                PmJayTranNewBO.patientContact = !String.IsNullOrEmpty(dt.Rows[i]["patientContact"].ToString()) ? dt.Rows[i]["patientContact"].ToString() : string.Empty;
                PmJayTranNewBO.stateLgdCode = PmJayBAL.stateLgdCode;
                PmJayTranNewBO.districtLgdCode = !String.IsNullOrEmpty(dt.Rows[i]["districtLgdCode"].ToString()) ? dt.Rows[i]["districtLgdCode"].ToString() : string.Empty;

                PmJayTranNewBO.patientAddress = !String.IsNullOrEmpty(dt.Rows[i]["patientAddress"].ToString()) ? dt.Rows[i]["patientAddress"].ToString() : string.Empty;
                PmJayTranNewBO.patientBlock = String.Empty;
                PmJayTranNewBO.patientVillage = !String.IsNullOrEmpty(dt.Rows[i]["patientVillage"].ToString()) ? dt.Rows[i]["patientVillage"].ToString() : string.Empty;
                PmJayTranNewBO.patientBlockorULB = String.Empty;
                PmJayTranNewBO.patientCityortown = !String.IsNullOrEmpty(dt.Rows[i]["patientCityortown"].ToString()) ? dt.Rows[i]["patientCityortown"].ToString() : string.Empty;
                PmJayTranNewBO.memberType = String.Empty;
                PmJayTranNewBO.pincode = !String.IsNullOrEmpty(dt.Rows[i]["pincode"].ToString()) ? dt.Rows[i]["pincode"].ToString() : string.Empty;
                PmJayTranNewBO.dateOfRegistration = String.Empty;

                PmJayTranNewBO.admissionDate = Convert.ToDateTime(admdate).ToString(pmjayDateFormat);

                string surgdate = dt.Rows[i]["treatmentOrSurgeryDate"].ToString();
                if (!String.IsNullOrEmpty(surgdate))
                {
                    PmJayTranNewBO.treatmentOrSurgeryDate = Convert.ToDateTime(surgdate).ToString(pmjayDateFormat);
                }
                else
                {
                    PmJayTranNewBO.treatmentOrSurgeryDate = Convert.ToDateTime(admdate).ToString(pmjayDateFormat);
                }

                PmJayTranNewBO.surgeryStartTime = String.Empty;
                PmJayTranNewBO.surgeryEndTime = String.Empty;

                PmJayTranNewBO.deathDate = String.Empty;
                PmJayTranNewBO.billAmount = dt.Rows[i]["billAmount"].ToString();
                PmJayTranNewBO.billDate = String.Empty;
                PmJayTranNewBO.totalClaimAmount = dt.Rows[i]["totalClaimAmount"].ToString();
                PmJayTranNewBO.insuranceApprovedAmount = dt.Rows[i]["insuranceApprovedAmount"].ToString();
                PmJayTranNewBO.trustApprovedAmount = String.Empty;
                PmJayTranNewBO.penaltyAmount = String.Empty;
                PmJayTranNewBO.specialCase = String.Empty;
                PmJayTranNewBO.diagnosisSupportedEvidence = String.Empty;
                PmJayTranNewBO.casemanagementAtStandardtreatmentprotocols = String.Empty;
                PmJayTranNewBO.evidenceOfTherapy = String.Empty;
                PmJayTranNewBO.mandatoryReportsAttached = String.Empty;
                PmJayTranNewBO.doctorType = String.Empty;
                PmJayTranNewBO.docRegnNo = String.Empty;
                PmJayTranNewBO.docQualification = String.Empty;
                PmJayTranNewBO.docContact = String.Empty;
                PmJayTranNewBO.anesthetistName = String.Empty;
                PmJayTranNewBO.anesthetistRegNo = String.Empty;
                PmJayTranNewBO.anesthetistContact = String.Empty;
                PmJayTranNewBO.anesthesiaType = String.Empty;
                PmJayTranNewBO.paramedicName = String.Empty;
                PmJayTranNewBO.nurseName = String.Empty;
                PmJayTranNewBO.expectedHospStay = String.Empty;
                PmJayTranNewBO.incisionType = String.Empty;
                PmJayTranNewBO.opPhotosWebExTaken = String.Empty;
                PmJayTranNewBO.videoRecordingDone = String.Empty;
                PmJayTranNewBO.swabInstrumentsCount = String.Empty;
                PmJayTranNewBO.suturesLigatures = String.Empty;
                PmJayTranNewBO.specimenRemoved = String.Empty;
                PmJayTranNewBO.drainageCount = String.Empty;
                PmJayTranNewBO.bloodLoss = String.Empty;
                PmJayTranNewBO.postOperativeInstructions = String.Empty;
                PmJayTranNewBO.patientCondition = String.Empty;
                PmJayTranNewBO.complicationsRemarks = String.Empty;
                PmJayTranNewBO.treatmentGiven = String.Empty;
                PmJayTranNewBO.operativeFindings = String.Empty;
                PmJayTranNewBO.postOperativePeriod = String.Empty;
                PmJayTranNewBO.postSurgeryTherapySpecialInvestigationsGiven = String.Empty;
                PmJayTranNewBO.dischargeStatus = String.Empty;
                PmJayTranNewBO.dischargeReview = String.Empty;
                PmJayTranNewBO.dischargeAdvice = String.Empty;
                PmJayTranNewBO.causeOfDeath = String.Empty;
                PmJayTranNewBO.admissionType = String.Empty;
                PmJayTranNewBO.proposedSurgeryOrTreatmentDate = String.Empty;
                PmJayTranNewBO.remarks = String.Empty;
                PmJayTranNewBO.procedureConsent = String.Empty;
                PmJayTranNewBO.patientDiagnosedBy = String.Empty;
                PmJayTranNewBO.doctorName = String.Empty;
                PmJayTranNewBO.medcoLegalCase = String.Empty;

                string[] dr_name = new string[] { dt.Rows[i]["TREATDOCTOR1"].ToString(), dt.Rows[i]["TREATDOCTOR2"].ToString(), dt.Rows[i]["TREATDOCTOR3"].ToString() };
                string[] dr_designation = new string[] { dt.Rows[i]["TREATDOCTOR_DESIGN1"].ToString(), dt.Rows[i]["TREATDOCTOR_DESIGN2"].ToString(), dt.Rows[i]["TREATDOCTOR_DESIGN3"].ToString() };
                string[] dr_regno = new string[] { dt.Rows[i]["DOCREGNO1"].ToString(), dt.Rows[i]["DOCREGNO2"].ToString(), dt.Rows[i]["DOCREGNO3"].ToString() };
                string[] dr_phone = new string[] { dt.Rows[i]["DOCPHNNO1"].ToString(), dt.Rows[i]["DOCPHNNO2"].ToString(), dt.Rows[i]["DOCPHNNO3"].ToString() };

                int clinicalCnt = 0;
                for (int k = 0; k < dr_name.Length; k++)
                {
                    if (dr_name[k].Trim().Length > 0)
                    {
                        clinicalCnt = clinicalCnt + 1;
                    }
                }

                PmJayTransactionNewClinicalNotesBO[] arr_PmJayTranNewClinicalNotesBO = null;
                if (clinicalCnt > 0)
                {
                    arr_PmJayTranNewClinicalNotesBO = new PmJayTransactionNewClinicalNotesBO[clinicalCnt];
                    for (int j = 0; j < clinicalCnt; j++)
                    {
                        if (dr_name[j].Trim().Length > 0)
                        {
                            PmJayTransactionNewClinicalNotesBO PmJayTranNewClinicalNotesBO = new PmJayTransactionNewClinicalNotesBO();
                            PmJayTranNewClinicalNotesBO.clinicalDate = String.Empty;
                            PmJayTranNewClinicalNotesBO.height = String.Empty;
                            PmJayTranNewClinicalNotesBO.weight = String.Empty;
                            PmJayTranNewClinicalNotesBO.bmi = String.Empty;
                            PmJayTranNewClinicalNotesBO.pallor = String.Empty;
                            PmJayTranNewClinicalNotesBO.cyanosis = String.Empty;
                            PmJayTranNewClinicalNotesBO.clubbingOfFingersAndToes = String.Empty;
                            PmJayTranNewClinicalNotesBO.lymphadenopathy = String.Empty;
                            PmJayTranNewClinicalNotesBO.oedemaInFeet = String.Empty;
                            PmJayTranNewClinicalNotesBO.malnutrition = String.Empty;
                            PmJayTranNewClinicalNotesBO.dehydration = String.Empty;
                            PmJayTranNewClinicalNotesBO.bp77 = String.Empty;
                            PmJayTranNewClinicalNotesBO.pulseRate = String.Empty;
                            PmJayTranNewClinicalNotesBO.temperature = String.Empty;
                            PmJayTranNewClinicalNotesBO.wardType = String.Empty;
                            PmJayTranNewClinicalNotesBO.respiratoryRate = String.Empty;
                            PmJayTranNewClinicalNotesBO.heartSounds = String.Empty;
                            PmJayTranNewClinicalNotesBO.lungs = String.Empty;
                            PmJayTranNewClinicalNotesBO.fluidInput = String.Empty;
                            PmJayTranNewClinicalNotesBO.fluidOutput = String.Empty;
                            PmJayTranNewClinicalNotesBO.opNo = String.Empty;
                            PmJayTranNewClinicalNotesBO.ipNo = String.Empty;
                            PmJayTranNewClinicalNotesBO.remarks = String.Empty;
                            PmJayTranNewClinicalNotesBO.pulseRatePerMinute = String.Empty;
                            PmJayTranNewClinicalNotesBO.respirationRate = String.Empty;
                            PmJayTranNewClinicalNotesBO.bpltArm = String.Empty;
                            PmJayTranNewClinicalNotesBO.bprtArm = String.Empty;
                            PmJayTranNewClinicalNotesBO.appetite = String.Empty;
                            PmJayTranNewClinicalNotesBO.diet = String.Empty;
                            PmJayTranNewClinicalNotesBO.bowels = String.Empty;
                            PmJayTranNewClinicalNotesBO.nutrition = String.Empty;
                            PmJayTranNewClinicalNotesBO.knownAllergies = String.Empty;
                            PmJayTranNewClinicalNotesBO.habitsOrAddictions = String.Empty;
                            PmJayTranNewClinicalNotesBO.historyOfPastIllness = String.Empty;
                            PmJayTranNewClinicalNotesBO.familyHistory = String.Empty;
                            PmJayTranNewClinicalNotesBO.mainSymptomName = String.Empty;
                            PmJayTranNewClinicalNotesBO.subSymptomName = String.Empty;
                            PmJayTranNewClinicalNotesBO.symptomName = String.Empty;
                            PmJayTranNewClinicalNotesBO.investigationBlockName = String.Empty;
                            PmJayTranNewClinicalNotesBO.investigationName = String.Empty;
                            PmJayTranNewClinicalNotesBO.primaryDiagnosis = String.Empty;
                            PmJayTranNewClinicalNotesBO.category = String.Empty;
                            PmJayTranNewClinicalNotesBO.procedure = String.Empty;
                            PmJayTranNewClinicalNotesBO.treatingDoctor = dr_name[j].Trim();
                            PmJayTranNewClinicalNotesBO.investigations = String.Empty;
                            PmJayTranNewClinicalNotesBO.inestigationDoctorName = String.Empty;
                            PmJayTranNewClinicalNotesBO.doctorDailyNotes = String.Empty;
                            PmJayTranNewClinicalNotesBO.bbf = String.Empty;
                            PmJayTranNewClinicalNotesBO.bl = String.Empty;
                            PmJayTranNewClinicalNotesBO.bd = String.Empty;
                            PmJayTranNewClinicalNotesBO.mn = String.Empty;
                            PmJayTranNewClinicalNotesBO.insulinDosage = String.Empty;
                            PmJayTranNewClinicalNotesBO.mainGroupName = String.Empty;
                            PmJayTranNewClinicalNotesBO.therapeuticMainGroupName = String.Empty;
                            PmJayTranNewClinicalNotesBO.pharmacologicalSubGrpName = String.Empty;
                            PmJayTranNewClinicalNotesBO.chemicalSubGroupName = String.Empty;
                            PmJayTranNewClinicalNotesBO.chemicalSubstanceName = String.Empty;
                            PmJayTranNewClinicalNotesBO.routeType = String.Empty;
                            PmJayTranNewClinicalNotesBO.routeName = String.Empty;
                            PmJayTranNewClinicalNotesBO.strengthType = String.Empty;
                            PmJayTranNewClinicalNotesBO.strengthName = String.Empty;
                            PmJayTranNewClinicalNotesBO.dosagePerday = String.Empty;
                            PmJayTranNewClinicalNotesBO.medicationPeriod = String.Empty;

                            arr_PmJayTranNewClinicalNotesBO[j] = PmJayTranNewClinicalNotesBO;
                        }
                    }
                }
                PmJayTranNewBO.clinicalNotes = arr_PmJayTranNewClinicalNotesBO;   
                #endregion

                ObjPmJayBAL.testTransactionService(module, PmJayTranBO, string.Empty);
                ObjPmJayBAL.testTransactionNewService(module, PmJayTranBO, PmJayTranNewBO, string.Empty);
            }
        }
        catch (HttpException ex)
        {
            appErr.Err_Log_Write("PMJAY SERVICE ERROR :" + module + "-" + ex.ToString());
        }
        catch (Exception ex)
        {
            appErr.Err_Log_Write("PMJAY SERVICE ERROR :" + module + "-" + ex.ToString());
        }
    }

    private void PaidCases_DC()
    {
        //paid - dc
        DataTable dt = new DataTable();
        dt = ObjPmJayBAL.getPaidDcCases();
        appErr.Err_Log_Write("PAID DC : " + dt.Rows.Count);
        for (int i = 0; i < dt.Rows.Count; i++)
        {
            PmJayTransactionBO PmJayTranBO = new PmJayTransactionBO();

            PmJayTranBO.stateLgdCode = PmJayBAL.stateLgdCode;
            PmJayTranBO.stateTrnId = dt.Rows[i]["stateTrnId"].ToString();
            PmJayTranBO.hospitalId = dt.Rows[i]["hospitalId"].ToString();
            PmJayTranBO.nhpmBeneficiaryId = dt.Rows[i]["nhpmBeneficiaryId"].ToString();
            PmJayTranBO.nhpmBeneficiarySrcId = dt.Rows[i]["nhpmBeneficiarySrcId"].ToString();
            PmJayTranBO.nhpmSchemeRenewalId = dt.Rows[i]["nhpmSchemeRenewalId"].ToString();
            PmJayTranBO.nhpmBeneficiaryFamilyId = dt.Rows[i]["nhpmBeneficiaryFamilyId"].ToString();
            PmJayTranBO.nhpmPatientName = dt.Rows[i]["nhpmPatientName"].ToString();
            PmJayTranBO.nhpmPatientAge = dt.Rows[i]["nhpmPatientAge"].ToString();
            PmJayTranBO.nhpmPatientGender = dt.Rows[i]["nhpmPatientGender"].ToString();
            PmJayTranBO.nhpmDiagnosisCode = dt.Rows[i]["nhpmDiagnosisCode"].ToString();
            PmJayTranBO.nhpmDiagnosisName = dt.Rows[i]["nhpmDiagnosisName"].ToString();

            string admdate = dt.Rows[i]["admissionDate"].ToString();
            PmJayTranBO.admissionDate = Convert.ToDateTime(admdate).ToString(pmjayDateFormat);

            string tddate = dt.Rows[i]["treatmentDate"].ToString();
            PmJayTranBO.treatmentDate = Convert.ToDateTime(tddate).ToString(pmjayDateFormat);

            string dcdate = dt.Rows[i]["dischargeDate"].ToString();
            PmJayTranBO.dischargeDate = Convert.ToDateTime(dcdate).ToString(pmjayDateFormat);

            PmJayTranBO.treatingDoctorRegNo = dt.Rows[i]["treatingDoctorRegNo"].ToString();
            PmJayTranBO.treatingDoctorName = dt.Rows[i]["treatingDoctorName"].ToString();
            PmJayTranBO.treatingDoctorQualification = dt.Rows[i]["treatingDoctorQualification"].ToString();
            PmJayTranBO.trnAmount = dt.Rows[i]["trnAmount"].ToString();
            PmJayTranBO.trnStatus = dt.Rows[i]["trnStatus"].ToString();

            string tDate = dt.Rows[i]["trnEventDate"].ToString();
            PmJayTranBO.trnEventDate = Convert.ToDateTime(tDate).ToString(pmjayDateFormat);

            PmJayTranBO.trnDetails = dt.Rows[i]["trnDetails"].ToString();
            PmJayTranBO.aadharVerifiedYN = dt.Rows[i]["aadharVerifiedYN"].ToString();
            PmJayTranBO.enhancementFlag = dt.Rows[i]["enhancementFlag"].ToString();

            PmJayTranBO.PACKAGE_PRO = dt.Rows[i]["PACKAGE_PRO"].ToString();
            PmJayTranBO.PACKAGE_RATE = dt.Rows[i]["PACKAGE_RATE"].ToString();
            PmJayTranBO.PACKAGE_PROC2 = dt.Rows[i]["PACKAGE_PROC2"].ToString();
            PmJayTranBO.PACKAGE_RATE2 = dt.Rows[i]["PACKAGE_RATE2"].ToString();
            PmJayTranBO.PACKAGE_PROC3 = dt.Rows[i]["PACKAGE_PROC3"].ToString();
            PmJayTranBO.PACKAGE_RATE3 = dt.Rows[i]["PACKAGE_RATE3"].ToString();
            PmJayTranBO.PACKAGE_PROC4 = dt.Rows[i]["PACKAGE_PROC4"].ToString();
            PmJayTranBO.PACKAGE_RATE4 = dt.Rows[i]["PACKAGE_RATE4"].ToString();
            PmJayTranBO.PACKAGE_PROC5 = dt.Rows[i]["PACKAGE_PROC5"].ToString();
            PmJayTranBO.PACKAGE_RATE5 = dt.Rows[i]["PACKAGE_RATE5"].ToString();

            PmJayTranBO.tpaCode = dt.Rows[i]["tpaCode"].ToString();
            PmJayTranBO.userId = dt.Rows[i]["userId"].ToString();
            PmJayTranBO.cmchistnStatus = dt.Rows[i]["cmchistnStatus"].ToString();
            PmJayTranBO.RESET_REFNO = dt.Rows[i]["RESET_REFNO"].ToString();
            PmJayTranBO.HISTORYID = dt.Rows[i]["HISTORYID"].ToString();

            ObjPmJayBAL.testTransactionService("EPAYMENT_DC", PmJayTranBO, string.Empty);

        }
    }

    private void PaidCasesNew(string module)
    {
        try
        {
            //paid
            DataTable dt = new DataTable();
            dt = ObjPmJayBAL.getPaidCasesNew(module);
            appErr.Err_Log_Write(module + " : " + dt.Rows.Count);
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                #region "PMJAY API"
                PmJayTransactionBO PmJayTranBO = new PmJayTransactionBO();

                PmJayTranBO.stateLgdCode = PmJayBAL.stateLgdCode;
                PmJayTranBO.stateTrnId = dt.Rows[i]["stateTrnId"].ToString();
                PmJayTranBO.hospitalId = dt.Rows[i]["hospitalId"].ToString();
                PmJayTranBO.nhpmBeneficiaryId = dt.Rows[i]["nhpmBeneficiaryId"].ToString();
                PmJayTranBO.nhpmBeneficiarySrcId = dt.Rows[i]["nhpmBeneficiarySrcId"].ToString();
                PmJayTranBO.nhpmSchemeRenewalId = dt.Rows[i]["nhpmSchemeRenewalId"].ToString();
                PmJayTranBO.nhpmBeneficiaryFamilyId = dt.Rows[i]["nhpmBeneficiaryFamilyId"].ToString();
                PmJayTranBO.nhpmPatientName = dt.Rows[i]["nhpmPatientName"].ToString();
                PmJayTranBO.nhpmPatientAge = dt.Rows[i]["nhpmPatientAge"].ToString();
                PmJayTranBO.nhpmPatientGender = dt.Rows[i]["nhpmPatientGender"].ToString();
                PmJayTranBO.nhpmDiagnosisCode = dt.Rows[i]["nhpmDiagnosisCode"].ToString();
                PmJayTranBO.nhpmDiagnosisName = dt.Rows[i]["nhpmDiagnosisName"].ToString();

                string admdate = dt.Rows[i]["admissionDate"].ToString();
                PmJayTranBO.admissionDate = Convert.ToDateTime(admdate).ToString(pmjayDateFormat);

                string tddate = dt.Rows[i]["treatmentDate"].ToString();
                PmJayTranBO.treatmentDate = Convert.ToDateTime(tddate).ToString(pmjayDateFormat);

                string dcdate = dt.Rows[i]["dischargeDate"].ToString();
                PmJayTranBO.dischargeDate = Convert.ToDateTime(dcdate).ToString(pmjayDateFormat);

                PmJayTranBO.treatingDoctorRegNo = dt.Rows[i]["treatingDoctorRegNo"].ToString();
                PmJayTranBO.treatingDoctorName = dt.Rows[i]["treatingDoctorName"].ToString();
                PmJayTranBO.treatingDoctorQualification = dt.Rows[i]["treatingDoctorQualification"].ToString();
                PmJayTranBO.trnAmount = dt.Rows[i]["trnAmount"].ToString();
                PmJayTranBO.trnStatus = dt.Rows[i]["trnStatus"].ToString();

                string tDate = dt.Rows[i]["trnEventDate"].ToString();
                PmJayTranBO.trnEventDate = Convert.ToDateTime(tDate).ToString(pmjayDateFormat);

                PmJayTranBO.trnDetails = dt.Rows[i]["trnDetails"].ToString();
                PmJayTranBO.aadharVerifiedYN = dt.Rows[i]["aadharVerifiedYN"].ToString();
                PmJayTranBO.enhancementFlag = dt.Rows[i]["enhancementFlag"].ToString();

                PmJayTranBO.PACKAGE_PRO = dt.Rows[i]["PACKAGE_PRO"].ToString();
                PmJayTranBO.PACKAGE_RATE = dt.Rows[i]["PACKAGE_RATE"].ToString();
                PmJayTranBO.PACKAGE_PROC2 = dt.Rows[i]["PACKAGE_PROC2"].ToString();
                PmJayTranBO.PACKAGE_RATE2 = dt.Rows[i]["PACKAGE_RATE2"].ToString();
                PmJayTranBO.PACKAGE_PROC3 = dt.Rows[i]["PACKAGE_PROC3"].ToString();
                PmJayTranBO.PACKAGE_RATE3 = dt.Rows[i]["PACKAGE_RATE3"].ToString();
                PmJayTranBO.PACKAGE_PROC4 = dt.Rows[i]["PACKAGE_PROC4"].ToString();
                PmJayTranBO.PACKAGE_RATE4 = dt.Rows[i]["PACKAGE_RATE4"].ToString();
                PmJayTranBO.PACKAGE_PROC5 = dt.Rows[i]["PACKAGE_PROC5"].ToString();
                PmJayTranBO.PACKAGE_RATE5 = dt.Rows[i]["PACKAGE_RATE5"].ToString();

                PmJayTranBO.tpaCode = dt.Rows[i]["tpaCode"].ToString();
                PmJayTranBO.userId = dt.Rows[i]["userId"].ToString();
                PmJayTranBO.cmchistnStatus = dt.Rows[i]["cmchistnStatus"].ToString();
                PmJayTranBO.RESET_REFNO = dt.Rows[i]["RESET_REFNO"].ToString();
                PmJayTranBO.HISTORYID = dt.Rows[i]["HISTORYID"].ToString();

                #endregion

                #region "PMJAY New API"
                PmJayTransactionNewBO PmJayTranNewBO = new PmJayTransactionNewBO();
                PmJayTranNewBO.stateTrnId = dt.Rows[i]["stateTrnId"].ToString();
                PmJayTranNewBO.patientName = dt.Rows[i]["nhpmPatientName"].ToString();

                string gender = string.Empty;
                if (!String.IsNullOrEmpty(dt.Rows[i]["nhpmPatientGender"].ToString()))
                {
                    if (dt.Rows[i]["nhpmPatientGender"].ToString().ToLower().Equals("male"))
                    {
                        gender = "M";
                    }
                    else if (dt.Rows[i]["nhpmPatientGender"].ToString().ToLower().Equals("female"))
                    {
                        gender = "F";
                    }
                    else if (dt.Rows[i]["nhpmPatientGender"].ToString().ToLower().Equals("transgender"))
                    {
                        gender = "O";
                    }
                }
                PmJayTranNewBO.patientGender = gender;
                PmJayTranNewBO.patientAge = !String.IsNullOrEmpty(dt.Rows[i]["nhpmPatientAge"].ToString()) ? dt.Rows[i]["nhpmPatientAge"].ToString() : "0";

                if (!String.IsNullOrEmpty(dt.Rows[i]["patientDateOfBirth"].ToString()))
                {
                    DateTime dobDate;
                    if (DateTime.TryParseExact(dt.Rows[i]["patientDateOfBirth"].ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out dobDate))
                    {
                    }
                    PmJayTranNewBO.patientBirthYear = dobDate.Year.ToString();
                }
                else
                {
                    PmJayTranNewBO.patientBirthYear = string.Empty;
                }

                PmJayTranNewBO.patientContact = !String.IsNullOrEmpty(dt.Rows[i]["patientContact"].ToString()) ? dt.Rows[i]["patientContact"].ToString() : string.Empty;
                PmJayTranNewBO.stateLgdCode = PmJayBAL.stateLgdCode;
                PmJayTranNewBO.districtLgdCode = !String.IsNullOrEmpty(dt.Rows[i]["districtLgdCode"].ToString()) ? dt.Rows[i]["districtLgdCode"].ToString() : string.Empty;

                PmJayTranNewBO.patientAddress = !String.IsNullOrEmpty(dt.Rows[i]["patientAddress"].ToString()) ? dt.Rows[i]["patientAddress"].ToString() : string.Empty;
                PmJayTranNewBO.patientBlock = String.Empty;
                PmJayTranNewBO.patientVillage = !String.IsNullOrEmpty(dt.Rows[i]["patientVillage"].ToString()) ? dt.Rows[i]["patientVillage"].ToString() : string.Empty;
                PmJayTranNewBO.patientBlockorULB = String.Empty;
                PmJayTranNewBO.patientCityortown = !String.IsNullOrEmpty(dt.Rows[i]["patientCityortown"].ToString()) ? dt.Rows[i]["patientCityortown"].ToString() : string.Empty;
                PmJayTranNewBO.memberType = String.Empty;
                PmJayTranNewBO.pincode = !String.IsNullOrEmpty(dt.Rows[i]["pincode"].ToString()) ? dt.Rows[i]["pincode"].ToString() : string.Empty;
                PmJayTranNewBO.dateOfRegistration = String.Empty;

                PmJayTranNewBO.admissionDate = Convert.ToDateTime(admdate).ToString(pmjayDateFormat);

                string surgdate = dt.Rows[i]["treatmentOrSurgeryDate"].ToString();
                if (!String.IsNullOrEmpty(surgdate))
                {
                    PmJayTranNewBO.treatmentOrSurgeryDate = Convert.ToDateTime(surgdate).ToString(pmjayDateFormat);
                }
                else
                {
                    PmJayTranNewBO.treatmentOrSurgeryDate = Convert.ToDateTime(admdate).ToString(pmjayDateFormat);
                }

                PmJayTranNewBO.surgeryStartTime = String.Empty;
                PmJayTranNewBO.surgeryEndTime = String.Empty;

                PmJayTranNewBO.deathDate = String.Empty;
                PmJayTranNewBO.billAmount = dt.Rows[i]["billAmount"].ToString();
                PmJayTranNewBO.billDate = String.Empty;
                PmJayTranNewBO.totalClaimAmount = dt.Rows[i]["totalClaimAmount"].ToString();
                PmJayTranNewBO.insuranceApprovedAmount = dt.Rows[i]["insuranceApprovedAmount"].ToString();
                PmJayTranNewBO.trustApprovedAmount = String.Empty;
                PmJayTranNewBO.penaltyAmount = String.Empty;
                PmJayTranNewBO.specialCase = String.Empty;
                PmJayTranNewBO.diagnosisSupportedEvidence = String.Empty;
                PmJayTranNewBO.casemanagementAtStandardtreatmentprotocols = String.Empty;
                PmJayTranNewBO.evidenceOfTherapy = String.Empty;
                PmJayTranNewBO.mandatoryReportsAttached = String.Empty;
                PmJayTranNewBO.doctorType = String.Empty;
                PmJayTranNewBO.docRegnNo = String.Empty;
                PmJayTranNewBO.docQualification = String.Empty;
                PmJayTranNewBO.docContact = String.Empty;
                PmJayTranNewBO.anesthetistName = String.Empty;
                PmJayTranNewBO.anesthetistRegNo = String.Empty;
                PmJayTranNewBO.anesthetistContact = String.Empty;
                PmJayTranNewBO.anesthesiaType = String.Empty;
                PmJayTranNewBO.paramedicName = String.Empty;
                PmJayTranNewBO.nurseName = String.Empty;
                PmJayTranNewBO.expectedHospStay = String.Empty;
                PmJayTranNewBO.incisionType = String.Empty;
                PmJayTranNewBO.opPhotosWebExTaken = String.Empty;
                PmJayTranNewBO.videoRecordingDone = String.Empty;
                PmJayTranNewBO.swabInstrumentsCount = String.Empty;
                PmJayTranNewBO.suturesLigatures = String.Empty;
                PmJayTranNewBO.specimenRemoved = String.Empty;
                PmJayTranNewBO.drainageCount = String.Empty;
                PmJayTranNewBO.bloodLoss = String.Empty;
                PmJayTranNewBO.postOperativeInstructions = String.Empty;
                PmJayTranNewBO.patientCondition = String.Empty;
                PmJayTranNewBO.complicationsRemarks = String.Empty;
                PmJayTranNewBO.treatmentGiven = String.Empty;
                PmJayTranNewBO.operativeFindings = String.Empty;
                PmJayTranNewBO.postOperativePeriod = String.Empty;
                PmJayTranNewBO.postSurgeryTherapySpecialInvestigationsGiven = String.Empty;
                PmJayTranNewBO.dischargeStatus = String.Empty;
                PmJayTranNewBO.dischargeReview = String.Empty;
                PmJayTranNewBO.dischargeAdvice = String.Empty;
                PmJayTranNewBO.causeOfDeath = String.Empty;
                PmJayTranNewBO.admissionType = String.Empty;
                PmJayTranNewBO.proposedSurgeryOrTreatmentDate = String.Empty;
                PmJayTranNewBO.remarks = String.Empty;
                PmJayTranNewBO.procedureConsent = String.Empty;
                PmJayTranNewBO.patientDiagnosedBy = String.Empty;
                PmJayTranNewBO.doctorName = String.Empty;
                PmJayTranNewBO.medcoLegalCase = String.Empty;

                string[] dr_name = new string[] { dt.Rows[i]["TREATDOCTOR1"].ToString(), dt.Rows[i]["TREATDOCTOR2"].ToString(), dt.Rows[i]["TREATDOCTOR3"].ToString() };
                string[] dr_designation = new string[] { dt.Rows[i]["TREATDOCTOR_DESIGN1"].ToString(), dt.Rows[i]["TREATDOCTOR_DESIGN2"].ToString(), dt.Rows[i]["TREATDOCTOR_DESIGN3"].ToString() };
                string[] dr_regno = new string[] { dt.Rows[i]["DOCREGNO1"].ToString(), dt.Rows[i]["DOCREGNO2"].ToString(), dt.Rows[i]["DOCREGNO3"].ToString() };
                string[] dr_phone = new string[] { dt.Rows[i]["DOCPHNNO1"].ToString(), dt.Rows[i]["DOCPHNNO2"].ToString(), dt.Rows[i]["DOCPHNNO3"].ToString() };

                int clinicalCnt = 0;
                for (int k = 0; k < dr_name.Length; k++)
                {
                    if (dr_name[k].Trim().Length > 0)
                    {
                        clinicalCnt = clinicalCnt + 1;
                    }
                }

                PmJayTransactionNewClinicalNotesBO[] arr_PmJayTranNewClinicalNotesBO = null;
                if (clinicalCnt > 0)
                {
                    arr_PmJayTranNewClinicalNotesBO = new PmJayTransactionNewClinicalNotesBO[clinicalCnt];
                    for (int j = 0; j < clinicalCnt; j++)
                    {
                        if (dr_name[j].Trim().Length > 0)
                        {
                            PmJayTransactionNewClinicalNotesBO PmJayTranNewClinicalNotesBO = new PmJayTransactionNewClinicalNotesBO();
                            PmJayTranNewClinicalNotesBO.clinicalDate = String.Empty;
                            PmJayTranNewClinicalNotesBO.height = String.Empty;
                            PmJayTranNewClinicalNotesBO.weight = String.Empty;
                            PmJayTranNewClinicalNotesBO.bmi = String.Empty;
                            PmJayTranNewClinicalNotesBO.pallor = String.Empty;
                            PmJayTranNewClinicalNotesBO.cyanosis = String.Empty;
                            PmJayTranNewClinicalNotesBO.clubbingOfFingersAndToes = String.Empty;
                            PmJayTranNewClinicalNotesBO.lymphadenopathy = String.Empty;
                            PmJayTranNewClinicalNotesBO.oedemaInFeet = String.Empty;
                            PmJayTranNewClinicalNotesBO.malnutrition = String.Empty;
                            PmJayTranNewClinicalNotesBO.dehydration = String.Empty;
                            PmJayTranNewClinicalNotesBO.bp77 = String.Empty;
                            PmJayTranNewClinicalNotesBO.pulseRate = String.Empty;
                            PmJayTranNewClinicalNotesBO.temperature = String.Empty;
                            PmJayTranNewClinicalNotesBO.wardType = String.Empty;
                            PmJayTranNewClinicalNotesBO.respiratoryRate = String.Empty;
                            PmJayTranNewClinicalNotesBO.heartSounds = String.Empty;
                            PmJayTranNewClinicalNotesBO.lungs = String.Empty;
                            PmJayTranNewClinicalNotesBO.fluidInput = String.Empty;
                            PmJayTranNewClinicalNotesBO.fluidOutput = String.Empty;
                            PmJayTranNewClinicalNotesBO.opNo = String.Empty;
                            PmJayTranNewClinicalNotesBO.ipNo = String.Empty;
                            PmJayTranNewClinicalNotesBO.remarks = String.Empty;
                            PmJayTranNewClinicalNotesBO.pulseRatePerMinute = String.Empty;
                            PmJayTranNewClinicalNotesBO.respirationRate = String.Empty;
                            PmJayTranNewClinicalNotesBO.bpltArm = String.Empty;
                            PmJayTranNewClinicalNotesBO.bprtArm = String.Empty;
                            PmJayTranNewClinicalNotesBO.appetite = String.Empty;
                            PmJayTranNewClinicalNotesBO.diet = String.Empty;
                            PmJayTranNewClinicalNotesBO.bowels = String.Empty;
                            PmJayTranNewClinicalNotesBO.nutrition = String.Empty;
                            PmJayTranNewClinicalNotesBO.knownAllergies = String.Empty;
                            PmJayTranNewClinicalNotesBO.habitsOrAddictions = String.Empty;
                            PmJayTranNewClinicalNotesBO.historyOfPastIllness = String.Empty;
                            PmJayTranNewClinicalNotesBO.familyHistory = String.Empty;
                            PmJayTranNewClinicalNotesBO.mainSymptomName = String.Empty;
                            PmJayTranNewClinicalNotesBO.subSymptomName = String.Empty;
                            PmJayTranNewClinicalNotesBO.symptomName = String.Empty;
                            PmJayTranNewClinicalNotesBO.investigationBlockName = String.Empty;
                            PmJayTranNewClinicalNotesBO.investigationName = String.Empty;
                            PmJayTranNewClinicalNotesBO.primaryDiagnosis = String.Empty;
                            PmJayTranNewClinicalNotesBO.category = String.Empty;
                            PmJayTranNewClinicalNotesBO.procedure = String.Empty;
                            PmJayTranNewClinicalNotesBO.treatingDoctor = dr_name[j].Trim();
                            PmJayTranNewClinicalNotesBO.investigations = String.Empty;
                            PmJayTranNewClinicalNotesBO.inestigationDoctorName = String.Empty;
                            PmJayTranNewClinicalNotesBO.doctorDailyNotes = String.Empty;
                            PmJayTranNewClinicalNotesBO.bbf = String.Empty;
                            PmJayTranNewClinicalNotesBO.bl = String.Empty;
                            PmJayTranNewClinicalNotesBO.bd = String.Empty;
                            PmJayTranNewClinicalNotesBO.mn = String.Empty;
                            PmJayTranNewClinicalNotesBO.insulinDosage = String.Empty;
                            PmJayTranNewClinicalNotesBO.mainGroupName = String.Empty;
                            PmJayTranNewClinicalNotesBO.therapeuticMainGroupName = String.Empty;
                            PmJayTranNewClinicalNotesBO.pharmacologicalSubGrpName = String.Empty;
                            PmJayTranNewClinicalNotesBO.chemicalSubGroupName = String.Empty;
                            PmJayTranNewClinicalNotesBO.chemicalSubstanceName = String.Empty;
                            PmJayTranNewClinicalNotesBO.routeType = String.Empty;
                            PmJayTranNewClinicalNotesBO.routeName = String.Empty;
                            PmJayTranNewClinicalNotesBO.strengthType = String.Empty;
                            PmJayTranNewClinicalNotesBO.strengthName = String.Empty;
                            PmJayTranNewClinicalNotesBO.dosagePerday = String.Empty;
                            PmJayTranNewClinicalNotesBO.medicationPeriod = String.Empty;

                            arr_PmJayTranNewClinicalNotesBO[j] = PmJayTranNewClinicalNotesBO;
                        }
                    }
                }
                PmJayTranNewBO.clinicalNotes = arr_PmJayTranNewClinicalNotesBO;
                #endregion

                ObjPmJayBAL.testTransactionNewService(module, PmJayTranBO, PmJayTranNewBO, string.Empty);
            }
        }
        catch (HttpException ex)
        {
            appErr.Err_Log_Write("PMJAY SERVICE ERROR (new) :" + module + "-" + ex.ToString());
        }
        catch (Exception ex)
        {
            appErr.Err_Log_Write("PMJAY SERVICE ERROR (new) :" + module + "-" + ex.ToString());
        }
    }


    private void AttachmentFiles(string module)
    {
        try
        {
            DataTable dt = new DataTable();
            dt = ObjPmJayBAL.getAttachments(module);
            appErr.Err_Log_Write(module + " : " + dt.Rows.Count);
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                #region "PMJAY New API"
                PmJayAttachmentBO PmJayAttachBO = new PmJayAttachmentBO();
                PmJayAttachBO.stateTrnId = dt.Rows[i]["stateTrnId"].ToString();
                PmJayAttachBO.stateLgdCode = PmJayBAL.stateLgdCode;

                PmJayAttachBO.tpaCode = dt.Rows[i]["tpaCode"].ToString();
                PmJayAttachBO.cmchistnStatus = dt.Rows[i]["cmchistnStatus"].ToString();
                PmJayAttachBO.userId = dt.Rows[i]["userId"].ToString();
                PmJayAttachBO.HISTORYID = dt.Rows[i]["HISTORYID"].ToString();
                PmJayAttachBO.trnEventDate = dt.Rows[i]["trnEventDate"].ToString();
                PmJayAttachBO.trnAmount = dt.Rows[i]["trnAmount"].ToString();

                string[] attachmentType = new string[] { "DOC1", "DOC2", "DOC3", "DOC4", "DOC5", "DOC6", "DOC7", "DOC8", "DOC9", "DOC10", "DOC11", "DOC12", "DOC13", "DOC14", "DOC15", "DOC16", "DOC17", "DOC18", "DOC19" };
                string[] filename = new string[] { dt.Rows[i]["DOC1"].ToString(), dt.Rows[i]["DOC2"].ToString(), dt.Rows[i]["DOC3"].ToString(), dt.Rows[i]["DOC4"].ToString(), dt.Rows[i]["DOC5"].ToString(), dt.Rows[i]["DOC6"].ToString(), dt.Rows[i]["DOC7"].ToString(), dt.Rows[i]["DOC8"].ToString(), dt.Rows[i]["DOC9"].ToString(), dt.Rows[i]["DOC10"].ToString(), dt.Rows[i]["DOC11"].ToString(), dt.Rows[i]["DOC12"].ToString(), dt.Rows[i]["DOC13"].ToString(), dt.Rows[i]["DOC14"].ToString(), dt.Rows[i]["DOC15"].ToString(), dt.Rows[i]["DOC16"].ToString(), dt.Rows[i]["DOC17"].ToString(), dt.Rows[i]["DOC18"].ToString(), dt.Rows[i]["DOC19"].ToString() };

                PmJayAttachmentDocBO[] arr_PmJayAttachmentDocBO = new PmJayAttachmentDocBO[attachmentType.Length];
                for (int j = 0; j < attachmentType.Length; j++)
                {
                    if (filename[j].ToString().Trim().Length > 0)
                    {
                        //string base64String = convertFileToBase64(attachmentType[j].ToString(), filename[j].ToString());

                        PmJayAttachmentDocBO PmJayAttachmentFileBO = new PmJayAttachmentDocBO();
                        PmJayAttachmentFileBO.attachment_type = attachmentType[j].ToString();
                        PmJayAttachmentFileBO.content_type = "application/octet-stream";
                        PmJayAttachmentFileBO.resource = "€" + attachmentType[j].ToString() + "€" + filename[j].ToString() + "€/" + attachmentType[j].ToString() + "€";

                        arr_PmJayAttachmentDocBO[j] = PmJayAttachmentFileBO;

                    }
                }
                
                PmJayAttachBO.attachments = arr_PmJayAttachmentDocBO;
                #endregion

                ObjPmJayBAL.testAttachmentService(module, PmJayAttachBO, string.Empty);
            }

            /*
            string jsonImg = "{\"state_trn_id\":\"7DEMOH01652998\",\"state_lgd_code\":\"33\",\"attachments\":[{\"attachment_type\":\"DOC1\",\"content-type\":\"application/octet-stream\",\"resource\":\"€DOC1€7DEMOH01652998_1_Create_Account.pdf€/DOC1€\"},{\"attachment_type\":\"DOC2\",\"content-type\":\"application/octet-stream\",\"resource\":\"€DOC2€7DEMOH01652998_2_sample.jpg€/DOC2€\"}]}";
            string pattern1 = "(€DOC1.*€)(.*)(€\\/DOC1€)";
            MatchCollection matches1 = Regex.Matches(jsonImg, pattern1);
            if (matches1.Count > 0)
            {
                foreach (Match m in matches1)
                {
                    //Response.Write(m.Groups[2]);

                    string replaceFilename = "€DOC1€" + m.Groups[2].ToString() + "€/DOC1€";
                    string filename = m.Groups[2].ToString();
                    string base64File = "data:application/.pdf;base64," + convertFileToBase64("DOC1", filename);
                    jsonImg = jsonImg.Replace(replaceFilename, base64File);
                }
            }

            string pattern2 = "(€DOC2.*€)(.*)(€\\/DOC2€)";
            MatchCollection matches2 = Regex.Matches(jsonImg, pattern2);
            if (matches2.Count > 0)
            {
                foreach (Match m in matches2)
                {
                    string replaceFilename = "€DOC2€" + m.Groups[2].ToString() + "€/DOC2€";
                    string filename = m.Groups[2].ToString();
                    string base64File = "data:image/.jpg;base64," + convertFileToBase64("DOC2", filename);
                    jsonImg = jsonImg.Replace(replaceFilename, base64File);  
                }
            }

            Response.Write(jsonImg);
           */
        }
        catch (HttpException ex)
        {
            appErr.Err_Log_Write("PMJAY SERVICE ERROR (new) :" + module + "-" + ex.ToString());
        }
        catch (Exception ex)
        {
            appErr.Err_Log_Write("PMJAY SERVICE ERROR (new) :" + module + "-" + ex.ToString());
        }

    }

    protected string convertFileToBase64(string attachmentType, string filename)
    {
        string base64String = string.Empty;
        DownloadBAL fBAL = new DownloadBAL();
        try
        {
            string module = string.Empty;
            if(attachmentType.Equals("DOC1") || attachmentType.Equals("DOC2"))
            {
                module = "PREAUTH";
            }
            else
            {
                module = "CLAIMS";
            }

            byte[] returnFile = fBAL.downloadFiles(module, filename);
            if (returnFile != null)
            {
                base64String = Convert.ToBase64String(returnFile, 0, returnFile.Length);
            }
        }
        catch (HttpException ex)
        {
            appErr.Err_Log_Write("PMJAY SERVICE ERROR (convertFileToBase64Format) :" + filename + "-" + ex.ToString());
        }
        catch (Exception ex)
        {
            appErr.Err_Log_Write("PMJAY SERVICE ERROR (convertFileToBase64Format) :" + filename + "-" + ex.ToString());
        }
        finally
        {
            fBAL = null;
        }
        return base64String;
    }

    private void HospitalAdditionalData(string module)
    {
        //Not in pmjay - preauth
        DataTable dt = new DataTable();
        dt = ObjPmJayBAL.getHospitalAdditionalData(module);
        appErr.Err_Log_Write(module + " : " + dt.Rows.Count);
        for (int i = 0; i < dt.Rows.Count; i++)
        {
            PmJayHospitalAdditionalBO PmJayHospBO = new PmJayHospitalAdditionalBO();

            PmJayHospBO.hospCode = dt.Rows[i]["hospCode"].ToString();
            PmJayHospBO.hospitalAddress = dt.Rows[i]["hospitalAddress"].ToString();
            PmJayHospBO.stateLgdCode = PmJayBAL.stateLgdCode;
            PmJayHospBO.districtLgdCode = dt.Rows[i]["districtLgdCode"].ToString();
            PmJayHospBO.blockOrULB = dt.Rows[i]["blockOrULB"].ToString();
            PmJayHospBO.block = dt.Rows[i]["block"].ToString();
            PmJayHospBO.village = dt.Rows[i]["village"].ToString();
            PmJayHospBO.cityOrTown = dt.Rows[i]["cityOrTown"].ToString();
            PmJayHospBO.hospitalPincode = dt.Rows[i]["hospitalPincode"].ToString();
            PmJayHospBO.geographicCodeLatitude = dt.Rows[i]["geographicCodeLatitude"].ToString();
            PmJayHospBO.geographicCodeLongitude = dt.Rows[i]["geographicCodeLongitude"].ToString();
            PmJayHospBO.hospitalSpecialtyType = dt.Rows[i]["hospitalSpecialtyType"].ToString();
            PmJayHospBO.establishmentYear = dt.Rows[i]["establishmentYear"].ToString();
            PmJayHospBO.panCardHolderName = dt.Rows[i]["panCardHolderName"].ToString();
            PmJayHospBO.legalEntityName = dt.Rows[i]["legalEntityName"].ToString();
            PmJayHospBO.hospitalOwnershipType = dt.Rows[i]["hospitalOwnershipType"].ToString();
            PmJayHospBO.legalEntityRegistrationNumber = dt.Rows[i]["legalEntityRegistrationNumber"].ToString();
            PmJayHospBO.legalEntityRegistrationDate = dt.Rows[i]["legalEntityRegistrationDate"].ToString();
            PmJayHospBO.hospitalSubType = dt.Rows[i]["hospitalSubType"].ToString();
            PmJayHospBO.organisationHeadName = dt.Rows[i]["organisationHeadName"].ToString();
            PmJayHospBO.idProofType = dt.Rows[i]["idProofType"].ToString();
            PmJayHospBO.organisationHeadIDProofNumber = dt.Rows[i]["organisationHeadIDProofNumber"].ToString();
            PmJayHospBO.organisationHeadContactNumber = dt.Rows[i]["organisationHeadContactNumber"].ToString();
            PmJayHospBO.organisationHeadFAXNumber = dt.Rows[i]["organisationHeadFAXNumber"].ToString();
            PmJayHospBO.organisationHeadEmailID = dt.Rows[i]["organisationHeadEmailID"].ToString();
            PmJayHospBO.contactPersonName = dt.Rows[i]["contactPersonName"].ToString();
            PmJayHospBO.contactPersonPhoneNumber = dt.Rows[i]["contactPersonPhoneNumber"].ToString();
            PmJayHospBO.contactPersonEmailID = dt.Rows[i]["contactPersonEmailID"].ToString();
            PmJayHospBO.nameOfAccreditationBoard = dt.Rows[i]["nameOfAccreditationBoard"].ToString();
            PmJayHospBO.validUpto = dt.Rows[i]["validUpto"].ToString();
            PmJayHospBO.accreditationLevel = dt.Rows[i]["accreditationLevel"].ToString();
            PmJayHospBO.accreditationIdentificationNumber = dt.Rows[i]["accreditationIdentificationNumber"].ToString();
            PmJayHospBO.delistedFromGovHealthSchemes = dt.Rows[i]["delistedFromGovHealthSchemes"].ToString();
            PmJayHospBO.reasonsForDeEmpanelmentFromGovSchemes = dt.Rows[i]["reasonsForDeEmpanelmentFromGovSchemes"].ToString();
            PmJayHospBO.empanelledWithOtherGovSchemes = dt.Rows[i]["empanelledWithOtherGovSchemes"].ToString();
            PmJayHospBO.cghsRegistrationNumber = dt.Rows[i]["cghsRegistrationNumber"].ToString();
            PmJayHospBO.rsbyRegistrationNumber = dt.Rows[i]["rsbyRegistrationNumber"].ToString();
            PmJayHospBO.esicRegistrationNumber = dt.Rows[i]["esicRegistrationNumber"].ToString();
            PmJayHospBO.otherSchemeRegistrationNumber = dt.Rows[i]["otherSchemeRegistrationNumber"].ToString();
            PmJayHospBO.nameOfTheAuthorizedSignatoryToTheHospitalBankAccount = dt.Rows[i]["nameOfTheAuthorizedSignatoryToTheHospitalBankAccount"].ToString();
            PmJayHospBO.nameOfTheBankAccountOfHospital = dt.Rows[i]["nameOfTheBankAccountOfHospital"].ToString();
            PmJayHospBO.hospitalAccountNumber = dt.Rows[i]["hospitalAccountNumber"].ToString();
            PmJayHospBO.ifscCode = dt.Rows[i]["ifscCode"].ToString();
            PmJayHospBO.bankName = dt.Rows[i]["bankName"].ToString();
            PmJayHospBO.branchName = dt.Rows[i]["branchName"].ToString();
            PmJayHospBO.tdsExemption = dt.Rows[i]["tdsExemption"].ToString();
            PmJayHospBO.cancelledCheque = dt.Rows[i]["cancelledCheque"].ToString();
            PmJayHospBO.buildingPlanApproval = dt.Rows[i]["buildingPlanApproval"].ToString();
            PmJayHospBO.fireDepartmentClearanceCertificate = dt.Rows[i]["fireDepartmentClearanceCertificate"].ToString();
            PmJayHospBO.pollutionControlBoardCertificate = dt.Rows[i]["pollutionControlBoardCertificate"].ToString();
            PmJayHospBO.liftLicence = dt.Rows[i]["liftLicence"].ToString();
            PmJayHospBO.occupancyCertificate = dt.Rows[i]["occupancyCertificate"].ToString();
            PmJayHospBO.opiumLicence = dt.Rows[i]["opiumLicence"].ToString();
            PmJayHospBO.hospitalRegistrationCertificate = dt.Rows[i]["hospitalRegistrationCertificate"].ToString();
            PmJayHospBO.stateMedicalCouncilOrAssociationRegistration = dt.Rows[i]["stateMedicalCouncilOrAssociationRegistration"].ToString();
            PmJayHospBO.morphineLicence = dt.Rows[i]["morphineLicence"].ToString();
            PmJayHospBO.pcpntdActRegistration = dt.Rows[i]["pcpntdActRegistration"].ToString();
            PmJayHospBO.surgicalSpiritLicence = dt.Rows[i]["surgicalSpiritLicence"].ToString();
            PmJayHospBO.bioMedicalWasteManagement = dt.Rows[i]["bioMedicalWasteManagement"].ToString();
            PmJayHospBO.aerb = dt.Rows[i]["aerb"].ToString();
            PmJayHospBO.tldBadge = dt.Rows[i]["tldBadge"].ToString();

            PmJayHospBO.tpaCode = dt.Rows[i]["tpaCode"].ToString();
            PmJayHospBO.hospStatus = dt.Rows[i]["hospStatus"].ToString();
            PmJayHospBO.userId = dt.Rows[i]["userId"].ToString();
            PmJayHospBO.tranDate = dt.Rows[i]["tranDate"].ToString();
            PmJayHospBO.historyId = dt.Rows[i]["historyId"].ToString();

            ObjPmJayBAL.testHospitalAdditionalService(module, PmJayHospBO);

        }
    }

    private void AttachmentFiles_HospEmpanel(string module)
    {
        try
        {
            DataTable dt = new DataTable();
            dt = ObjPmJayBAL.getAttachments(module);
            appErr.Err_Log_Write(module + " : " + dt.Rows.Count);
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                #region "PMJAY New API"
                PmJayAttachmentHospEmpanelBO PmJayAttachBO = new PmJayAttachmentHospEmpanelBO();
                PmJayAttachBO.hospCode = dt.Rows[i]["hospCode"].ToString();
                PmJayAttachBO.stateLgdCode = PmJayBAL.stateLgdCode;
                PmJayAttachBO.districtLgdCode = dt.Rows[i]["districtLgdCode"].ToString();

                PmJayAttachBO.tpaCode = dt.Rows[i]["tpaCode"].ToString();
                PmJayAttachBO.hospStatus = dt.Rows[i]["hospStatus"].ToString();
                PmJayAttachBO.userId = dt.Rows[i]["userId"].ToString();
                PmJayAttachBO.HISTORYID = dt.Rows[i]["historyId"].ToString();
                PmJayAttachBO.trnEventDate = dt.Rows[i]["tranDate"].ToString();
                PmJayAttachBO.trnAmount = string.Empty;
                PmJayAttachBO.empanelRefNo = dt.Rows[i]["empanelRefNo"].ToString();

                string[] attachmentType = new string[] { "DOC1", "DOC2", "DOC3", "DOC4" };
                string[] filename = new string[] { dt.Rows[i]["DOC1"].ToString(), dt.Rows[i]["DOC2"].ToString(), dt.Rows[i]["DOC3"].ToString(), dt.Rows[i]["DOC4"].ToString() };

                PmJayAttachmentDocBO[] arr_PmJayAttachmentDocBO = new PmJayAttachmentDocBO[attachmentType.Length];
                for (int j = 0; j < attachmentType.Length; j++)
                {
                    if (filename[j].ToString().Trim().Length > 0)
                    {
                        PmJayAttachmentDocBO PmJayAttachmentFileBO = new PmJayAttachmentDocBO();
                        PmJayAttachmentFileBO.attachment_type = attachmentType[j].ToString();
                        PmJayAttachmentFileBO.content_type = "application/octet-stream";
                        PmJayAttachmentFileBO.resource = "€" + attachmentType[j].ToString() + "€" + filename[j].ToString() + "€/" + attachmentType[j].ToString() + "€";

                        arr_PmJayAttachmentDocBO[j] = PmJayAttachmentFileBO;

                    }
                }

                PmJayAttachBO.attachments = arr_PmJayAttachmentDocBO;
                #endregion

                ObjPmJayBAL.testAttachmentService_HospEmpanel(module, PmJayAttachBO, string.Empty);
            }

        }
        catch (HttpException ex)
        {
            appErr.Err_Log_Write("PMJAY SERVICE ERROR (HOSPEMPANEL) :" + module + "-" + ex.ToString());
        }
        catch (Exception ex)
        {
            appErr.Err_Log_Write("PMJAY SERVICE ERROR (HOSPEMPANEL) :" + module + "-" + ex.ToString());
        }

    }


    private void HospitalEmpanelInfraData(string module)
    {
        //Not in pmjay - preauth
        DataTable dt = new DataTable();
        dt = ObjPmJayBAL.getHospitalEmpanelInfraData(module);
        appErr.Err_Log_Write(module + " : " + dt.Rows.Count);
        for (int i = 0; i < dt.Rows.Count; i++)
        {
            PmJayHospitalEmpanelBO PmJayHospBO = new PmJayHospitalEmpanelBO();

            PmJayHospBO.hospCode = dt.Rows[i]["hospCode"].ToString();
            PmJayHospBO.stateLgdCode = PmJayBAL.stateLgdCode;
            PmJayHospBO.districtLgdCode = dt.Rows[i]["districtLgdCode"].ToString();
            PmJayHospBO.standardisedArchitecturalDesign = dt.Rows[i]["standardisedArchitecturalDesign"].ToString();
            PmJayHospBO.fireFightingSystem = dt.Rows[i]["fireFightingSystem"].ToString();
            PmJayHospBO.bioMedicalWasteManagement = dt.Rows[i]["bioMedicalWasteManagement"].ToString();
            PmJayHospBO.dutyStaffRoom = dt.Rows[i]["dutyStaffRoom"].ToString();
            PmJayHospBO.cattleTrapAtEntranceAndExit = dt.Rows[i]["cattleTrapAtEntranceAndExit"].ToString();
            PmJayHospBO.areaOrBed = dt.Rows[i]["areaOrBed"].ToString();
            PmJayHospBO.backUpElectrcitySupply = dt.Rows[i]["backUpElectrcitySupply"].ToString();
            PmJayHospBO.numberofFloors = dt.Rows[i]["numberofFloors"].ToString();
            PmJayHospBO.liftProvision = dt.Rows[i]["liftProvision"].ToString();
            PmJayHospBO.rampProvision = dt.Rows[i]["rampProvision"].ToString();
            PmJayHospBO.totalBedStrength = dt.Rows[i]["totalBedStrength"].ToString();
            PmJayHospBO.numberofInPatientBeds = dt.Rows[i]["numberofInPatientBeds"].ToString();
            PmJayHospBO.fullyEquipedOperationTheatre = dt.Rows[i]["fullyEquipedOperationTheatre"].ToString();
            PmJayHospBO.opd = dt.Rows[i]["opd"].ToString();
            PmJayHospBO.hdu = dt.Rows[i]["hdu"].ToString();
            PmJayHospBO.generalWard = dt.Rows[i]["generalWard"].ToString();
            PmJayHospBO.existenceOfIcuWithAC = dt.Rows[i]["existenceOfIcuWithAC"].ToString();
            PmJayHospBO.casualty = dt.Rows[i]["casualty"].ToString();
            PmJayHospBO.labourRoom = dt.Rows[i]["labourRoom"].ToString();
            PmJayHospBO.bloodBank = dt.Rows[i]["bloodBank"].ToString();
            PmJayHospBO.cssd = dt.Rows[i]["cssd"].ToString();
            PmJayHospBO.linenAndLaundry = dt.Rows[i]["linenAndLaundry"].ToString();
            PmJayHospBO.stores = dt.Rows[i]["stores"].ToString();
            PmJayHospBO.medicalRecordsDepartment = dt.Rows[i]["medicalRecordsDepartment"].ToString();
            PmJayHospBO.ambulatoryService = dt.Rows[i]["ambulatoryService"].ToString();
            PmJayHospBO.patientAttendantFacility = dt.Rows[i]["patientAttendantFacility"].ToString();
            PmJayHospBO.diagnosticCentreRadiologyBasic = dt.Rows[i]["diagnosticCentreRadiologyBasic"].ToString();
            PmJayHospBO.diagnosticCentreRadiologyAdvanced = dt.Rows[i]["diagnosticCentreRadiologyAdvanced"].ToString();
            PmJayHospBO.diagnosticCentreClinicalLabAndDiagnostics = dt.Rows[i]["diagnosticCentreClinicalLabAndDiagnostics"].ToString();
            PmJayHospBO.ent = dt.Rows[i]["ent"].ToString();
            PmJayHospBO.generalMedicine = dt.Rows[i]["generalMedicine"].ToString();
            PmJayHospBO.ophthalmology = dt.Rows[i]["ophthalmology"].ToString();
            PmJayHospBO.obstetricsAndGynecology = dt.Rows[i]["obstetricsAndGynecology"].ToString();
            PmJayHospBO.chestDiseasesAndRespiratoryMedicine = dt.Rows[i]["chestDiseasesAndRespiratoryMedicine"].ToString();
            PmJayHospBO.radiationOncology = dt.Rows[i]["radiationOncology"].ToString();
            PmJayHospBO.surgicalOncology = dt.Rows[i]["surgicalOncology"].ToString();
            PmJayHospBO.medicalOncology = dt.Rows[i]["medicalOncology"].ToString();
            PmJayHospBO.cardiology = dt.Rows[i]["cardiology"].ToString();
            PmJayHospBO.nephrology = dt.Rows[i]["nephrology"].ToString();
            PmJayHospBO.nonatalogy = dt.Rows[i]["nonatalogy"].ToString();
            PmJayHospBO.neurology = dt.Rows[i]["neurology"].ToString();
            PmJayHospBO.generalSurgery = dt.Rows[i]["generalSurgery"].ToString();
            PmJayHospBO.cardioThoracicSurgery = dt.Rows[i]["cardioThoracicSurgery"].ToString();
            PmJayHospBO.paediatricSurgery = dt.Rows[i]["paediatricSurgery"].ToString();
            PmJayHospBO.genitourinarySurgery = dt.Rows[i]["genitourinarySurgery"].ToString();
            PmJayHospBO.neuroSurgery = dt.Rows[i]["neuroSurgery"].ToString();
            PmJayHospBO.burnsPlasticReconstructiveSurgery = dt.Rows[i]["burnsPlasticReconstructiveSurgery"].ToString();
            PmJayHospBO.dentalSurgery = dt.Rows[i]["dentalSurgery"].ToString();
            PmJayHospBO.polytrauma = dt.Rows[i]["polytrauma"].ToString();
            PmJayHospBO.medicalInfrastructure = dt.Rows[i]["medicalInfrastructure"].ToString();
            PmJayHospBO.itInfrastructure = dt.Rows[i]["itInfrastructure"].ToString();
            PmJayHospBO.operationTheatre = dt.Rows[i]["operationTheatre"].ToString();
            PmJayHospBO.emergencyOperatingTheatre = dt.Rows[i]["emergencyOperatingTheatre"].ToString();
            PmJayHospBO.intensiveCareUnit = dt.Rows[i]["intensiveCareUnit"].ToString();
            PmJayHospBO.medicalRecords = dt.Rows[i]["medicalRecords"].ToString();
            PmJayHospBO.receptionAndBillingTieup = dt.Rows[i]["receptionAndBillingTieup"].ToString();
            PmJayHospBO.laboratoryServicesTieup = dt.Rows[i]["laboratoryServicesTieup"].ToString();
            PmJayHospBO.storesTieup = dt.Rows[i]["storesTieup"].ToString();
            PmJayHospBO.wardsTieup = dt.Rows[i]["wardsTieup"].ToString();
            PmJayHospBO.diagnosticCentresRadiologyBasicTieup = dt.Rows[i]["diagnosticCentresRadiologyBasicTieup"].ToString();
            PmJayHospBO.environmentAndSanitationAndWaterSupplyTieup = dt.Rows[i]["environmentAndSanitationAndWaterSupplyTieup"].ToString();
            PmJayHospBO.sterilisationTieup = dt.Rows[i]["sterilisationTieup"].ToString();
            PmJayHospBO.emergencyFirstAidTieup = dt.Rows[i]["emergencyFirstAidTieup"].ToString();
            PmJayHospBO.dentalClinicTieup = dt.Rows[i]["dentalClinicTieup"].ToString();
            PmJayHospBO.linenAndLaundryTieup = dt.Rows[i]["linenAndLaundryTieup"].ToString();
            PmJayHospBO.physiotherapyTieup = dt.Rows[i]["physiotherapyTieup"].ToString();
            PmJayHospBO.bloodBankTieup = dt.Rows[i]["bloodBankTieup"].ToString();
            PmJayHospBO.patientAttendantFacilityTieup = dt.Rows[i]["patientAttendantFacilityTieup"].ToString();
            PmJayHospBO.dietAndKitchenFacilityTieup = dt.Rows[i]["dietAndKitchenFacilityTieup"].ToString();
            PmJayHospBO.dietAndKitchenFacility = dt.Rows[i]["dietAndKitchenFacility"].ToString();
            PmJayHospBO.pharmacyTieup = dt.Rows[i]["pharmacyTieup"].ToString();
            PmJayHospBO.ambulanceServicesTieup = dt.Rows[i]["ambulanceServicesTieup"].ToString();
            PmJayHospBO.medicalGasesAndManifoldRoomTieup = dt.Rows[i]["medicalGasesAndManifoldRoomTieup"].ToString();
            PmJayHospBO.powerBackUpTieup = dt.Rows[i]["powerBackUpTieup"].ToString();
            PmJayHospBO.airConditionSystemTieup = dt.Rows[i]["airConditionSystemTieup"].ToString();
            PmJayHospBO.basicSignagesTieup = dt.Rows[i]["basicSignagesTieup"].ToString();
            PmJayHospBO.waitingAreaWithPublicUtilitiesTieup = dt.Rows[i]["waitingAreaWithPublicUtilitiesTieup"].ToString();

            PmJayHospBO.tpaCode = dt.Rows[i]["tpaCode"].ToString();
            PmJayHospBO.hospStatus = dt.Rows[i]["hospStatus"].ToString();
            PmJayHospBO.userId = dt.Rows[i]["userId"].ToString();
            PmJayHospBO.tranDate = dt.Rows[i]["tranDate"].ToString();
            PmJayHospBO.historyId = dt.Rows[i]["historyId"].ToString();

            ObjPmJayBAL.testHospitalEmpanelInfraService(module, PmJayHospBO);

        }
    }
}