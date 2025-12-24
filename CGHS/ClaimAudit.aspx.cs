using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CGHS_ClaimAudit : System.Web.UI.Page
{
   
    #region PRIVATE FIELDS

    ClaimsBAL objClaimsBAL = null;
    HelperBAL objHelperBAL = null;

   #endregion PRIVATE FIELDS

    #region EVENT METHODS

    protected void Page_Load(object sender, EventArgs e)
    {
        objClaimsBAL = new ClaimsBAL();
        objHelperBAL = new HelperBAL();

        DataTable dt = null ;

        try
        {
            dt = new DataTable();

            if (Session["userid"] == null)
            {
                Response.Redirect("~/hConnect/LoginPPN.aspx");
            }
            if (!IsPostBack)
            {

                RadSurgery0.Items[0].Attributes.Add("onclick", "javascript:return RdoSurgeryChanged();");
                RadSurgery0.Items[1].Attributes.Add("onclick", "javascript:return RdoSurgeryChanged();");
                TxtCostTest.Attributes.Add("OnKeyPress", "javascript:return FloatingPointNoValidate();");
                TxtCostCGHSTariff.Attributes.Add("OnKeyPress", "javascript:return FloatingPointNoValidate();");
                TxtCostNonMed.Attributes.Add("OnKeyPress", "javascript:return FloatingPointNoValidate();");
                TxtCostPres.Attributes.Add("OnKeyPress", "javascript:return FloatingPointNoValidate();");
                TxtCostProc.Attributes.Add("OnKeyPress", "javascript:return FloatingPointNoValidate();");
                TxtNumber.Attributes.Add("OnKeyPress", "javascript:return DigitValidate();");
                string userrole = Convert.ToString(Session["userRole"]);
                userrole = userrole.ToLower();
                if (userrole.Contains("validator"))
                {
                    BtnClaimRem.Visible = true;
                    TxtValidation.ReadOnly = false;
                    TextBox1.ReadOnly = true;
                    TextBox2.ReadOnly = true;
                    TextBox3.ReadOnly = true;
                    TextBox4.ReadOnly = true;
                    TextBox5.ReadOnly = true;
                    TextBox6.ReadOnly = true;
                    TextBox7.ReadOnly = true;
                    TextBox8.ReadOnly = true;
                    TextBox9.ReadOnly = true;
                    TextBox10.ReadOnly = true;
                    TextBox11.ReadOnly = true;
                    TextBox12.ReadOnly = true;
                    TextBox13.ReadOnly = true;
                    TextBox14.ReadOnly = true;
                    TextBox15.ReadOnly = true;
                    TextBox16.ReadOnly = true;
                    TextBox17.ReadOnly = true;
                    TextBox18.ReadOnly = true;

                }
                else if (userrole.Contains("approver"))
                {
                    BtnCGHSRem.Visible = true;
                    TxtCGHSRem.ReadOnly = false;

                    TxtValidDemograph.ReadOnly = true;
                    TxtRem2.ReadOnly = true;
                    TxtRem3.ReadOnly = true;
                    TxtRem4.ReadOnly = true;
                    TxtRem5.ReadOnly = true;
                    TxtRem6.ReadOnly = true;
                    TxtRem7.ReadOnly = true;
                    TxtRem8.ReadOnly = true;
                    TxtRem9.ReadOnly = true;
                    TxtRem10.ReadOnly = true;
                    TxtRem11.ReadOnly = true;
                    TxtIrProc.ReadOnly = true;
                    TxtRem12.ReadOnly = true;
                    TxtRem13.ReadOnly = true;
                    TxtRem14.ReadOnly = true;
                    TxtRem15.ReadOnly = true;
                    TxtRem16.ReadOnly = true;
                    TxtRem17.ReadOnly = true;
                    TxtRem16_1.ReadOnly = true;
                }

                string refno = Convert.ToString(Request.QueryString["refno"]);
                string hid = Convert.ToString(Request.QueryString["hid"]);

                if (Request.QueryString["history"] != null)
                {
                    if (Convert.ToString(Request.QueryString["history"]).Equals("yes"))
                    {
                        BtnClaimRem.Visible = false;
                    }
                }
                LBLRefId.Text = refno;
                LBLHistoryId.Text = hid;
                string entitycode = Session["entitycode"].ToString();
                if (entitycode.Contains("CGHS"))
                {
                    LblPayerDispensary.Text = "CGHS Dispensary";
                    DivRef.Visible = true;
                    UAuditor.Text = "Chief Auditor of UTITSL";
                    ProvidorAuth.Text = "CGHS Authority";

                }
                else if (entitycode.Contains("ECHS"))
                {
                    LblPayerDispensary.Text = "ECHS Polyclinics";
                    DivRef.Visible = true;
                    UAuditor.Text = "Chief Auditor of UTITSL";
                    ProvidorAuth.Text = "ECHS Authority";
                }
                else
                {
                    LblPayerDispensary.Text = "Hospital Name";
                    UAuditor.Text = "Chief Auditor/Authority";
                    ProvidorAuth.Text = "Payer Authority";
                    BtnCGHSRem.Text = "Update Remarks";

                }
                objClaimsBAL = new ClaimsBAL();

                dt = objClaimsBAL.GetCommonView(entitycode, refno);
                DataRow drpatientinfo = dt.Rows[0];
                lblpname.Text = drpatientinfo["pr_name"].ToString();
                lblage.Text = drpatientinfo["pr_age"].ToString();
                lblsex.Text = drpatientinfo["pr_sex"].ToString();
                lblcorporate.Text = drpatientinfo["pr_corp"].ToString();
                lblcid.Text = drpatientinfo["pr_corpid"].ToString();
                lblempname.Text = drpatientinfo["EMPLOYEENAME"].ToString();
                lbltpa.Text = drpatientinfo["pr_tpa"].ToString();
                lbltpaid.Text = drpatientinfo["pr_tpaid"].ToString();
                lblrelation.Text = drpatientinfo["RELATION"].ToString();
                lblpolno.Text = drpatientinfo["pr_polno"].ToString();
                lblpoltype.Text = drpatientinfo["pr_poltype"].ToString();
                lbladdr.Text = drpatientinfo["pr_add"].ToString();
                lblmobile.Text = drpatientinfo["pr_mobile"].ToString();
                lblmail.Text = drpatientinfo["pr_mailid"].ToString();
                LBLIPNo.Text = drpatientinfo["IP_OPNO"].ToString();
                LblPreAuth.Text = drpatientinfo["AUTHRIZATIONNO"].ToString();
                string advby = drpatientinfo["ADVISEDBY"].ToString();
                //lblentitle.Text = drpatientinfo["roomtype"].ToString();
                string[] RoomType = drpatientinfo["ROOMTYPE"].ToString().Split('|');
                string roomtyp = "";
                if (RoomType.Length == 3)
                {
                    if (RoomType[0] != null)
                    {
                        roomtyp = RoomType[0];
                    }
                    if (RoomType[1] != null)
                    {
                        if (RoomType[1].Length > 0)
                        {
                            roomtyp = roomtyp + ", Room No:" + RoomType[1];
                        }
                    }
                    if (RoomType[2] != null)
                    {
                        if (RoomType[2].Length > 0)
                        {
                            roomtyp = roomtyp + " and Bed No:" + RoomType[2];
                        }
                    }
                }
                else
                {
                    roomtyp = drpatientinfo["ROOMTYPE"].ToString();
                }
                lblentitle.Text = roomtyp;

                if (Cache["AllCGHSData"] == null)
                {
                    //Helper.GetCGHSECHSData();
                    objHelperBAL.GetCGHSECHSData();
                }
                dt = (DataTable)Cache["AllCGHSData"];
                foreach (DataRow row in dt.Rows)
                {
                    if (row["CGHSCODE"].ToString().Equals(drpatientinfo["DISP_CLINICS"].ToString()))
                    {
                        Lblcghsdisp1.Text = row["ADDRESS"].ToString();
                        break;
                    }

                }

                if ((drpatientinfo["HOSPREQUEST"].ToString().Length < 3) || (drpatientinfo["HOSPREQUEST"].ToString().Equals("REFERRAL")))
                {
                    RadAdtype.Items[0].Selected = true;
                    dt = new DataTable();
                    dt = objClaimsBAL.GethistorytableCGHSADDRESSDATA(refno);
                    if (dt.Rows.Count > 0)
                    {
                        drpatientinfo = dt.Rows[0];
                        LblCghsDisp.Text = drpatientinfo["ADDRESS"].ToString();
                        LblDateValidity.Text = drpatientinfo["DATETIME"].ToString() + " - 90 days";
                        LblprovDiag.Text = drpatientinfo["PDIAGNOSIS1"].ToString();
                        Lbladdate.Text = drpatientinfo["adate"].ToString();
                        LblRefHospital.Text = drpatientinfo["HOSPNAME"].ToString();
                        Lbladailment.Text = drpatientinfo["ADAILMENT"].ToString();
                        LblRefLetterNo.Text = LblPreAuth.Text;
                        LblDispCMO.Text = drpatientinfo["CMO"].ToString();
                        Lbladvisedby.Text = advby;
                    }
                }
                else
                {
                    RadAdtype.Items[1].Selected = true;
                }

                dt = new DataTable();
                dt = objClaimsBAL.GetCLAIMSHISTORYCGHSCLAIMVALIDDATA(refno, hid);
                if (dt.Rows.Count > 0)
                {
                    drpatientinfo = dt.Rows[0];

                    UHIDLB.Text = drpatientinfo["UHID"].ToString();
                    PhNameLB.Text = drpatientinfo["PH_NAME"].ToString();
                    PH_AddLB.Text = drpatientinfo["PH_ADD"].ToString();
                    PhoneLB.Text = drpatientinfo["PH_PHONE"].ToString();
                    CityLB.Text = drpatientinfo["PH_CITY"].ToString();
                    EmailLB.Text = drpatientinfo["PH_EMAIL"].ToString();

                    ConfirmAddmDateLB.Text = drpatientinfo["PH_DATE"].ToString();
                    ConfirmPatientStatusLB.Text = drpatientinfo["PATIENTSTATUS"].ToString();
                    ConfirmFODLB.Text = drpatientinfo["FO_DATE"].ToString();
                    ConfirmDischargeDate.Text = drpatientinfo["DISCHARGEDATE"].ToString();
                    double paidAmt = 0;
                    if (Double.TryParse(drpatientinfo["PR_PAIDAMOUNT"].ToString(), out paidAmt))
                    {
                        ConfirmPaidAmtLB.Text = Convert.ToString(paidAmt);
                    }
                    else
                    {
                        ConfirmPaidAmtLB.Text = drpatientinfo["PR_PAIDAMOUNT"].ToString();
                    }                         
                    ConfirmPatientStatusLB.Text = drpatientinfo["PATIENTSTATUS"].ToString();
                    ConfirmProcedureCodeLB.Text = drpatientinfo["PROCEDURECODE"].ToString();
                    ConfirmOthDiagnoLB.Text = drpatientinfo["OTHER_DIAGNOSIS"].ToString();
                    ConfirmPrincipleDiagnoLB.Text = drpatientinfo["PR_DIAGNOSIS"].ToString();

                    TxtValidDemograph.Text = drpatientinfo["DEMOGRAPH_REM"].ToString();
                    //admission type


                    ConfirmNotesLB.Text = drpatientinfo["NOTES"].ToString();
                    if (RadTreatNature.Items.FindByText(drpatientinfo["TREAT_NATURE"].ToString()) != null)
                    {
                        RadTreatNature.Items.FindByText(drpatientinfo["TREAT_NATURE"].ToString()).Selected = true;
                    }
                    TxtRem2.Text = drpatientinfo["TREAT_REMARKS"].ToString();
                    if (RadJustify.Items.FindByText(drpatientinfo["EMERG_JUSTFY"].ToString()) != null)
                    {
                        RadJustify.Items.FindByText(drpatientinfo["EMERG_JUSTFY"].ToString()).Selected = true;
                    }
                    TxtRem3.Text = drpatientinfo["EMERG_JUSTFY_REM"].ToString();
                    if (RadStay.Items.FindByText(drpatientinfo["PERIOD_REAS"].ToString()) != null)
                    {
                        RadStay.Items.FindByText(drpatientinfo["PERIOD_REAS"].ToString()).Selected = true;
                    }
                    TxtRem4.Text = drpatientinfo["PERIOD_REAS_REM"].ToString();
                    if (Radds.Items.FindByText(drpatientinfo["DIS_SUMM"].ToString()) != null)
                    {
                        Radds.Items.FindByText(drpatientinfo["DIS_SUMM"].ToString()).Selected = true;
                    }
                    TxtRem5.Text = drpatientinfo["DIS_SUMM_REM"].ToString();
                    if (Radbills.Items.FindByText(drpatientinfo["PRESC_BILL"].ToString()) != null)
                    {
                        Radbills.Items.FindByText(drpatientinfo["PRESC_BILL"].ToString()).Selected = true;
                    }
                    TxtRem6.Text = drpatientinfo["PRESC_BILL_REM"].ToString();
                    if (RadTest.Items.FindByText(drpatientinfo["INVEST_REPORT"].ToString()) != null)
                    {
                        RadTest.Items.FindByText(drpatientinfo["INVEST_REPORT"].ToString()).Selected = true;
                    }
                    TxtRem7.Text = drpatientinfo["INVEST_REPORT_REM"].ToString();

                    if (Radimplant.Items.FindByText(drpatientinfo["IMPLANT_BILLS"].ToString()) != null)
                    {
                        Radimplant.Items.FindByText(drpatientinfo["IMPLANT_BILLS"].ToString()).Selected = true;
                    }
                    TxtRem8.Text = drpatientinfo["IMPLANT_BILLS_REM"].ToString();

                    if (RadIllness.Items.FindByText(drpatientinfo["TREAT_PRESENT"].ToString()) != null)
                    {
                        RadIllness.Items.FindByText(drpatientinfo["TREAT_PRESENT"].ToString()).Selected = true;
                    }
                    TxtRem9.Text = drpatientinfo["TREAT_PRESENT_REM"].ToString();
                    if (RadIrelvInvst.Items.FindByText(drpatientinfo["INVEST_RELV"].ToString()) != null)
                    {
                        RadIrelvInvst.Items.FindByText(drpatientinfo["INVEST_RELV"].ToString()).Selected = true;
                    }
                    TxtRem10.Text = drpatientinfo["INVEST_RELV_REM"].ToString();
                    TxtCostTest.Text = drpatientinfo["COST_IRELVTEST"].ToString();
                    if (RadPres1.Items.FindByText(drpatientinfo["PRESC_IRELV"].ToString()) != null)
                    {
                        RadPres1.Items.FindByText(drpatientinfo["PRESC_IRELV"].ToString()).Selected = true;
                    }
                    TxtRem11.Text = drpatientinfo["PRESC_IRELV_REM"].ToString();
                    TxtCostPres.Text = drpatientinfo["COST_IRELVPRESC"].ToString();
                    if (RadNonMed.Items.FindByText(drpatientinfo["EXP_NONMED"].ToString()) != null)
                    {
                        RadNonMed.Items.FindByText(drpatientinfo["EXP_NONMED"].ToString()).Selected = true;
                    }
                    TxtRem12.Text = drpatientinfo["EXP_NONMED_REM"].ToString();
                    TxtCostNonMed.Text = drpatientinfo["COST_NONMED"].ToString();
                    if (RadCGHStariff.Items.FindByText(drpatientinfo["EXP_CGHS"].ToString()) != null)
                    {
                        RadCGHStariff.Items.FindByText(drpatientinfo["EXP_CGHS"].ToString()).Selected = true;
                    }
                    TxtRem13.Text = drpatientinfo["EXP_CGHS_REM"].ToString();
                    TxtCostCGHSTariff.Text = drpatientinfo["COST_EXP_CGHS"].ToString();
                    if (RadRent.Items.FindByText(drpatientinfo["PRATE_ROOMRENT"].ToString()) != null)
                    {
                        RadRent.Items.FindByText(drpatientinfo["PRATE_ROOMRENT"].ToString()).Selected = true;
                    }
                    TxtRem14.Text = drpatientinfo["PRATE_ROOMRENT_REM"].ToString();

                    if (Radinv.Items.FindByText(drpatientinfo["PRATE_INVST"].ToString()) != null)
                    {
                        Radinv.Items.FindByText(drpatientinfo["PRATE_INVST"].ToString()).Selected = true;
                    }
                    TxtRem15.Text = drpatientinfo["PRATE_INVST_REM"].ToString();

                    if (Radsurgery.Items.FindByText(drpatientinfo["PRATE_SURG"].ToString()) != null)
                    {
                        Radsurgery.Items.FindByText(drpatientinfo["PRATE_SURG"].ToString()).Selected = true;
                    }
                    TxtRem16.Text = drpatientinfo["PRATE_SURG_REM"].ToString();
                    if (RadConsum.Items.FindByText(drpatientinfo["PRATE_CONSUM"].ToString()) != null)
                    {
                        RadConsum.Items.FindByText(drpatientinfo["PRATE_CONSUM"].ToString()).Selected = true;
                    }
                    TxtRem17.Text = drpatientinfo["PRATE_CONSUM_REM"].ToString();
                    TxtNumber.Text = drpatientinfo["NUM_LIVE_CHILD"].ToString();
                    if (Radmaternity.Items.FindByText(drpatientinfo["LIMIT_GRAVIDA"].ToString()) != null)
                    {
                        Radmaternity.Items.FindByText(drpatientinfo["LIMIT_GRAVIDA"].ToString()).Selected = true;
                    }
                    TxtRem18.Text = drpatientinfo["LIMIT_GRAVIDA_REM"].ToString();
                    TxtValidation.Text = drpatientinfo["VREMARKS"].ToString();
                    if (drpatientinfo["VID"].ToString().Length > 3)
                    {
                        LblValidatorTime.Text = "Validated By " + drpatientinfo["VID"].ToString() + " On Time: " + drpatientinfo["VTIME"].ToString();

                    }

                    //additional fields
                    if (RadServRet.Items.FindByText(drpatientinfo["SERV_RET"].ToString()) != null)
                    {
                        RadServRet.Items.FindByText(drpatientinfo["SERV_RET"].ToString()).Selected = true;
                    }
                    if (RadEligibility.Items.FindByText(drpatientinfo["PROV_ELIGIBILITY"].ToString()) != null)
                    {
                        RadEligibility.Items.FindByText(drpatientinfo["PROV_ELIGIBILITY"].ToString()).Selected = true;
                    }
                    if (RadEntitlement.Items.FindByValue(drpatientinfo["ENTITLEMENT"].ToString()) != null)
                    {
                        RadEntitlement.Items.FindByValue(drpatientinfo["ENTITLEMENT"].ToString()).Selected = true;
                    }
                    if (RadDisccash.Items.FindByText(drpatientinfo["DISC_CASH"].ToString()) != null)
                    {
                        RadDisccash.Items.FindByText(drpatientinfo["DISC_CASH"].ToString()).Selected = true;
                    }
                    if (Radsurgery1.Items.FindByText(drpatientinfo["PRATE_SURG1"].ToString()) != null)
                    {
                        Radsurgery1.Items.FindByText(drpatientinfo["PRATE_SURG1"].ToString()).Selected = true;
                    }
                    TxtRem16_1.Text = drpatientinfo["PRATE_SURG1_REM"].ToString();
                    TxtCGHSRem.Text = drpatientinfo["PAYER_VREMARKS"].ToString();
                    if (drpatientinfo["PAYER_VID"].ToString().Length > 3)
                    {
                        LblCGHSValidator.Text = "Validated By " + drpatientinfo["PAYER_VID"].ToString() + " On Time: " + drpatientinfo["PAYER_VTIME"].ToString();

                    }
                    if (RadIrProc.Items.FindByValue(drpatientinfo["PROC_IRELV"].ToString()) != null)
                    {
                        RadIrProc.Items.FindByValue(drpatientinfo["PROC_IRELV"].ToString()).Selected = true;
                    }
                    TxtIrProc.Text = drpatientinfo["PROC_IRELV_REM"].ToString();
                    TxtCostProc.Text = drpatientinfo["COST_IRELV_PROC"].ToString();

                    if (RadSurgery0.Items.FindByValue(drpatientinfo["CLT_SURG"].ToString()) != null)
                    {
                        RadSurgery0.Items.FindByValue(drpatientinfo["CLT_SURG"].ToString()).Selected = true;
                    }

                    //New Payer Remarks Fields


                    TextBox1.Text = drpatientinfo["PAYERTREAT_REM"].ToString();
                    TextBox2.Text = drpatientinfo["PAYEREMERG_JUSTFY_REM"].ToString();
                    TextBox3.Text = drpatientinfo["PAYERPERIODREAS_REM"].ToString();
                    TextBox4.Text = drpatientinfo["PAYERDISSUMM_REM"].ToString();
                    TextBox5.Text = drpatientinfo["PAYERINVESTREPORT_REM"].ToString();
                    TextBox6.Text = drpatientinfo["PAYERPRESCBILL_REM"].ToString();
                    TextBox7.Text = drpatientinfo["IMPLANTBILLS_REM"].ToString();
                    TextBox8.Text = drpatientinfo["PAYERTREATPRESENT_REM"].ToString();
                    TextBox9.Text = drpatientinfo["PAYERINVESTRELV_REM"].ToString();
                    TextBox10.Text = drpatientinfo["PAYERPRESCIRELV_REM"].ToString();
                    TextBox11.Text = drpatientinfo["PAYERPROCIRELV_REM"].ToString();
                    TextBox12.Text = drpatientinfo["PAYEREXPNONMED_REM"].ToString();
                    TextBox13.Text = drpatientinfo["PAYEREXPCGHS_REM"].ToString();

                    TextBox14.Text = drpatientinfo["PAYERROOMRENT_REM"].ToString();
                    TextBox15.Text = drpatientinfo["PAYERINVST_REM"].ToString();
                    TextBox16.Text = drpatientinfo["PAYERCONS_REM"].ToString();
                    TextBox17.Text = drpatientinfo["PAYERCONSUM_REM"].ToString();
                    TextBox18.Text = drpatientinfo["PAYERSURG_REM"].ToString();

                }
            }
        }
        catch (HttpException ex)
        {
            LblCGHSValidator.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LblCGHSValidator.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
        }
        finally
        {
            objClaimsBAL = null;
            objHelperBAL = null;
            if (dt!=null)
            {
                dt.Dispose();
            }
        }
        
    }

    protected void BtnClaimRem_Click(object sender, EventArgs e)
    {
        CGHSClaimValidBO objCGHSClaimValidBO = null;
        objClaimsBAL = new ClaimsBAL();

        try
        {
            string userid = Session["userid"].ToString();
            string refno = LBLRefId.Text.Trim();
            string hid = LBLHistoryId.Text.Trim();
            string demographrem = TxtValidDemograph.Text.Trim();
            string treatnature = Convert.ToString(RadTreatNature.SelectedValue);
            string remarks2 = TxtRem2.Text.Trim();
            string justify = Convert.ToString(RadJustify.SelectedValue);
            string remarks3 = TxtRem3.Text.Trim();
            string stayreasonable = Convert.ToString(RadStay.SelectedValue);
            string remarks4 = TxtRem4.Text.Trim();
            string dissumm = Convert.ToString(Radds.SelectedValue);
            string remarks5 = TxtRem5.Text.Trim();
            string bills = Convert.ToString(Radbills.SelectedValue);
            string remarks6 = TxtRem6.Text.Trim();
            string invtest = Convert.ToString(RadTest.SelectedValue);
            string remarks7 = TxtRem7.Text.Trim();
            string implant = Convert.ToString(Radimplant.SelectedValue);
            string remarks8 = TxtRem8.Text.Trim();
            string presillness = Convert.ToString(RadIllness.SelectedValue);
            string remarks9 = TxtRem9.Text.Trim();
            string Irevinvst = Convert.ToString(RadIrelvInvst.SelectedValue);
            string remarks10 = TxtRem10.Text.Trim();
            string costtest = TxtCostTest.Text.Trim();
            string presc = Convert.ToString(RadPres1.SelectedValue);
            string remarks11 = TxtRem11.Text.Trim();
            string costpresc = TxtCostPres.Text.Trim();
            string nonmed = Convert.ToString(RadNonMed.SelectedValue);
            string remarks12 = TxtRem12.Text.Trim();
            string costnonmed = TxtCostNonMed.Text.Trim();
            string cghstarif = Convert.ToString(RadCGHStariff.SelectedValue);
            string remarks13 = TxtRem13.Text.Trim();
            string costtarif = TxtCostCGHSTariff.Text.Trim();

            string roomrent = Convert.ToString(RadRent.SelectedValue);
            string remarks14 = TxtRem14.Text.Trim();
            string investigation = Convert.ToString(Radinv.SelectedValue);
            string remarks15 = TxtRem15.Text.Trim();
            string surgeory = Convert.ToString(Radsurgery.SelectedValue);
            string remarks16 = TxtRem16.Text.Trim(); ;
            string consumables = Convert.ToString(RadConsum.SelectedValue);
            string remarks17 = TxtRem17.Text.Trim();
            string nochild = TxtNumber.Text.Trim();
            string maternity = Convert.ToString(Radmaternity.SelectedValue);
            string remarks18 = TxtRem18.Text.Trim();
            string finalremarks = TxtValidation.Text.Trim();
            if (finalremarks.Length > 1000)
            {
                finalremarks = finalremarks.Substring(0, 1000);
            }

            string serv_ret = Convert.ToString(RadServRet.SelectedValue);
            string prov_eligib = Convert.ToString(RadEligibility.SelectedValue);
            string entitlement = Convert.ToString(RadEntitlement.SelectedValue);
            string disconcash = Convert.ToString(RadDisccash.SelectedValue);
            string surgeory1 = Convert.ToString(Radsurgery1.SelectedValue);
            string surg1_remarks = TxtRem16_1.Text.Trim();

            string Irelvproc = Convert.ToString(RadIrProc.SelectedValue);
            string irlevProcrem = TxtIrProc.Text.Trim();
            string irelvproccost = TxtCostProc.Text.Trim();
            string clt_srg = Convert.ToString(RadSurgery0.SelectedValue);

            objCGHSClaimValidBO = new CGHSClaimValidBO();


            objCGHSClaimValidBO.VID = userid;
            objCGHSClaimValidBO.DEMOGRAPH_REM = demographrem;
            objCGHSClaimValidBO.TREAT_NATURE = treatnature;
            objCGHSClaimValidBO.TREAT_REMARKS = remarks2;
            objCGHSClaimValidBO.EMERG_JUSTFY = justify;
            objCGHSClaimValidBO.EMERG_JUSTFY_REM = remarks3;
            objCGHSClaimValidBO.PERIOD_REAS = stayreasonable;
            objCGHSClaimValidBO.PERIOD_REAS_REM = remarks4;
            objCGHSClaimValidBO.DIS_SUMM = dissumm;
            objCGHSClaimValidBO.DIS_SUMM_REM = remarks5;
            objCGHSClaimValidBO.PRESC_BILL = bills;
            objCGHSClaimValidBO.PRESC_BILL_REM = remarks6;
            objCGHSClaimValidBO.INVEST_REPORT = invtest;
            objCGHSClaimValidBO.INVEST_REPORT_REM = remarks7;
            objCGHSClaimValidBO.IMPLANT_BILLS = implant;
            objCGHSClaimValidBO.IMPLANT_BILLS_REM = remarks8;
            objCGHSClaimValidBO.TREAT_PRESENT = presillness;
            objCGHSClaimValidBO.TREAT_PRESENT_REM = remarks9;
            objCGHSClaimValidBO.INVEST_RELV = Irevinvst;
            objCGHSClaimValidBO.INVEST_RELV_REM = remarks10;
            if (IsDouble(costtest))
            {
                objCGHSClaimValidBO.COST_IRELVTEST = Convert.ToDouble(costtest);
            }
            else
            {
                objCGHSClaimValidBO.COST_IRELVTEST = 0;
            }
            objCGHSClaimValidBO.PRESC_IRELV = presc;
            objCGHSClaimValidBO.PRESC_IRELV_REM = remarks11;
            if (IsDouble(costpresc))
            {
                objCGHSClaimValidBO.COST_IRELVPRESC = Convert.ToDouble(costpresc);
            }
            else
            {
                objCGHSClaimValidBO.COST_IRELVPRESC = 0;
            }
            objCGHSClaimValidBO.EXP_NONMED = nonmed;
            objCGHSClaimValidBO.EXP_NONMED_REM = remarks12;
            if (IsDouble(costnonmed))
            {
                objCGHSClaimValidBO.COST_NONMED = Convert.ToDouble(costnonmed);
            }
            else
            {
                objCGHSClaimValidBO.COST_NONMED = 0;
            }

            objCGHSClaimValidBO.EXP_CGHS = cghstarif;
            objCGHSClaimValidBO.EXP_CGHS_REM = remarks13;
            if (IsDouble(costtarif))
            {
                objCGHSClaimValidBO.COST_EXP_CGHS = Convert.ToDouble(costtarif);
            }
            else
            {
                objCGHSClaimValidBO.COST_EXP_CGHS = 0;
            }

            objCGHSClaimValidBO.PRATE_ROOMRENT = roomrent;
            objCGHSClaimValidBO.PRATE_ROOMRENT_REM = remarks14;
            objCGHSClaimValidBO.PRATE_INVST = investigation;
            objCGHSClaimValidBO.PRATE_INVST_REM = remarks15;
            objCGHSClaimValidBO.PRATE_SURG = surgeory;
            objCGHSClaimValidBO.PRATE_SURG_REM = remarks16;
            objCGHSClaimValidBO.PRATE_CONSUM = consumables;
            objCGHSClaimValidBO.PRATE_CONSUM_REM = remarks17;
            if (IsDouble(costtarif))
            {
                objCGHSClaimValidBO.NUM_LIVE_CHILD = Convert.ToDouble(nochild);
            }
            else
            {
                objCGHSClaimValidBO.NUM_LIVE_CHILD = 0;
            }
            objCGHSClaimValidBO.LIMIT_GRAVIDA = maternity;
            objCGHSClaimValidBO.LIMIT_GRAVIDA_REM = remarks18;
            objCGHSClaimValidBO.VREMARKS = finalremarks;
            objCGHSClaimValidBO.REFNO = refno;
            objCGHSClaimValidBO.HID = hid;


            objCGHSClaimValidBO.SERV_RET = serv_ret;
            objCGHSClaimValidBO.PROV_ELIGIBILITY = prov_eligib;
            objCGHSClaimValidBO.ENTITLEMENT = entitlement;
            objCGHSClaimValidBO.DISC_CASH = disconcash;
            objCGHSClaimValidBO.PRATE_SURG1 = surgeory1;
            objCGHSClaimValidBO.PRATE_SURG1_REM = surg1_remarks;

            objCGHSClaimValidBO.PROC_IRELV = Irelvproc;
            objCGHSClaimValidBO.PROC_IRELV_REM = irlevProcrem;
            if (IsDouble(irelvproccost))
            {
                objCGHSClaimValidBO.COST_IRELV_PROC = Convert.ToDouble(irelvproccost);
            }
            else
            {
                objCGHSClaimValidBO.COST_IRELV_PROC = 0;
            }
            objCGHSClaimValidBO.CLT_SURG = clt_srg;


            objClaimsBAL.ClaimAuditInsert(objCGHSClaimValidBO);
            LblValidatorTime.Text = "Validated By " + userid + " On Time: " + DateTime.Now.ToString("dd-MMM-yyyy hh:mm:ss tt");

        }
        catch (HttpException ex)
        {
            LblCGHSValidator.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LblCGHSValidator.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
        }
        finally
        {
            objCGHSClaimValidBO = null;
            objClaimsBAL = null;
        }
        
   }

    protected void BtnCGHSRem_Click(object sender, EventArgs e)
    {
        objClaimsBAL = new ClaimsBAL();
        CGHSClaimValidBO objCGHSClaimValidBO = null;

        try
        {
            string userid = Session["userid"].ToString();
            string refno = LBLRefId.Text.Trim();
            string hid = LBLHistoryId.Text.Trim();

            string payerremarks = TxtCGHSRem.Text.Trim();
            if (payerremarks.Length > 1000)
            {
                payerremarks = payerremarks.Substring(0, 1000);
            }
            objCGHSClaimValidBO = new CGHSClaimValidBO();

            objCGHSClaimValidBO.REFNO = refno;
            objCGHSClaimValidBO.HID = hid;
            objCGHSClaimValidBO.VID = userid;
            objCGHSClaimValidBO.PAYERTREAT_REM = TextBox1.Text.Trim();
            objCGHSClaimValidBO.PAYEREMERG_JUSTFY_REM = TextBox2.Text.Trim();
            objCGHSClaimValidBO.PAYERPERIODREAS_REM = TextBox3.Text.Trim();
            objCGHSClaimValidBO.PAYERDISSUMM_REM = TextBox4.Text.Trim();
            objCGHSClaimValidBO.PAYERINVESTREPORT_REM = TextBox5.Text.Trim();
            objCGHSClaimValidBO.PAYERPRESCBILL_REM = TextBox6.Text.Trim();
            objCGHSClaimValidBO.IMPLANT_BILLS_REM = TextBox7.Text.Trim();
            objCGHSClaimValidBO.PAYERTREATPRESENT_REM = TextBox8.Text.Trim();
            objCGHSClaimValidBO.PAYERINVESTRELV_REM = TextBox9.Text.Trim();
            objCGHSClaimValidBO.PAYERPRESCIRELV_REM = TextBox10.Text.Trim();
            objCGHSClaimValidBO.PAYERPROCIRELV_REM = TextBox11.Text.Trim();
            objCGHSClaimValidBO.PAYEREXPNONMED_REM = TextBox12.Text.Trim();
            objCGHSClaimValidBO.PAYEREXPCGHS_REM = TextBox13.Text.Trim();
            objCGHSClaimValidBO.PAYERROOMRENT_REM = TextBox14.Text.Trim();
            objCGHSClaimValidBO.PAYERINVST_REM = TextBox15.Text.Trim();
            objCGHSClaimValidBO.PAYERCONS_REM = TextBox16.Text.Trim();
            objCGHSClaimValidBO.PAYERSURG_REM = TextBox18.Text.Trim();
            objCGHSClaimValidBO.PAYERCONSUM_REM = TextBox17.Text.Trim();
            objCGHSClaimValidBO.PAYER_VREMARKS = payerremarks;

            objClaimsBAL.ClaimAuditValidate(objCGHSClaimValidBO);
            LblCGHSValidator.Text = "Validated By " + userid + " On Time: " + DateTime.Now.ToString("dd-MMM-yyyy hh:mm:ss tt");
        }
        catch (HttpException ex)
        {
            LblCGHSValidator.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LblCGHSValidator.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
        }
        finally
        {
            objCGHSClaimValidBO = null;
            objClaimsBAL = null;
        }
    }

    protected void BtnPrint_Click(object sender, EventArgs e)
    {
        try
        {
            string refno = LBLRefId.Text.Trim();
            string hid = LBLHistoryId.Text.Trim();
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('ClaimAuditPrint.aspx?refno=" + refno + "&hid=" + hid + "','popup_window','menubar=0,scrollbars=1,resizable=1,height=700,width=850');popup_window.focus();", true);
        }
        catch (HttpException ex)
        {
            LblCGHSValidator.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LblCGHSValidator.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
        }
    }

    #endregion EVENT METHODS

    #region PRIVATE METHODS

    private bool IsDouble(String text)
    {

        double result;
        return (Double.TryParse(text, out result));
    } 

    #endregion PRIVATE METHODS
}
