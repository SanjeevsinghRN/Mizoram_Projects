using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using Oracle.ManagedDataAccess.Client;

public partial class CGHS_ClaimAudit : System.Web.UI.Page
{
    #region PRIVATE FIELDS

    ClaimsBAL objClaimsBAL = null;
    HelperBAL objHelperBAL = null;

    #endregion

    #region EVENT METHODS

    protected void Page_Load(object sender, EventArgs e)
    {
        objClaimsBAL = new ClaimsBAL();
        objHelperBAL = new HelperBAL();
        DataTable dt=null;

        if (Session["userid"] == null)
        {
            Response.Redirect("~/hConnect/LoginPPN.aspx");
        }

        try
        {
            if (!IsPostBack)
            {
                dt = new DataTable();
                string selectQuery="";
                string refno = Convert.ToString(Request.QueryString["refno"]);
                string hid = Convert.ToString(Request.QueryString["hid"]);

                LBLRefId.Text = refno;
                LBLHistoryId.Text = hid;
                string entitycode = Session["entitycode"].ToString();

                if (entitycode.Contains("CGHS"))
                {
                    LblPayerDispensary.Text = "CGHS Dispensary";
                }
                else if (entitycode.Contains("ECHS"))
                {
                    LblPayerDispensary.Text = "ECHS Polyclinics";
                }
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
                    LblAdtype.Text = "Referral";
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
                    LblAdtype.Text = "Emergency";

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
                    ConfirmPaidAmtLB.Text = drpatientinfo["PR_PAIDAMOUNT"].ToString();
                    ConfirmPatientStatusLB.Text = drpatientinfo["PATIENTSTATUS"].ToString();
                    ConfirmProcedureCodeLB.Text = drpatientinfo["PROCEDURECODE"].ToString();
                    ConfirmOthDiagnoLB.Text = drpatientinfo["OTHER_DIAGNOSIS"].ToString();
                    ConfirmPrincipleDiagnoLB.Text = drpatientinfo["PR_DIAGNOSIS"].ToString();

                    TxtValidDemograph.Text = drpatientinfo["DEMOGRAPH_REM"].ToString().Replace("\n", "<br/>");
                    //admission type

                    ConfirmNotesLB.Text = drpatientinfo["NOTES"].ToString();
                    LblTreatNature.Text = drpatientinfo["TREAT_NATURE"].ToString();
                    TxtRem2.Text = drpatientinfo["TREAT_REMARKS"].ToString().Replace("\n", "<br/>");

                    TxtRem3.Text = drpatientinfo["EMERG_JUSTFY"].ToString() + " - " + drpatientinfo["EMERG_JUSTFY_REM"].ToString();
                    TxtRem4.Text = drpatientinfo["PERIOD_REAS"].ToString() + " - " + drpatientinfo["PERIOD_REAS_REM"].ToString();
                    lblDisccash.Text = drpatientinfo["DISC_CASH"].ToString();

                    TxtRem5.Text = drpatientinfo["DIS_SUMM"].ToString() + "-" + drpatientinfo["DIS_SUMM_REM"].ToString();
                    TxtRem6.Text = drpatientinfo["PRESC_BILL"].ToString() + "-" + drpatientinfo["PRESC_BILL_REM"].ToString();
                    TxtRem7.Text = drpatientinfo["INVEST_REPORT"].ToString() + "-" + drpatientinfo["INVEST_REPORT_REM"].ToString();
                    TxtRem8.Text = drpatientinfo["IMPLANT_BILLS"].ToString() + "-" + drpatientinfo["IMPLANT_BILLS_REM"].ToString();
                    TxtRem9.Text = drpatientinfo["TREAT_PRESENT"].ToString() + "-" + drpatientinfo["TREAT_PRESENT_REM"].ToString();
                    TxtRem10.Text = drpatientinfo["INVEST_RELV"].ToString() + "-" + drpatientinfo["INVEST_RELV_REM"].ToString();
                    TxtCostTest.Text = drpatientinfo["COST_IRELVTEST"].ToString();
                    TxtRem11.Text = drpatientinfo["PRESC_IRELV"].ToString() + "-" + drpatientinfo["PRESC_IRELV_REM"].ToString();
                    TxtCostPres.Text = drpatientinfo["COST_IRELVPRESC"].ToString();
                    TxtRem12.Text = drpatientinfo["EXP_NONMED"].ToString() + "-" + drpatientinfo["EXP_NONMED_REM"].ToString();
                    TxtCostNonMed.Text = drpatientinfo["COST_NONMED"].ToString();
                    TxtRem13.Text = drpatientinfo["EXP_CGHS"].ToString() + "-" + drpatientinfo["EXP_CGHS_REM"].ToString();
                    TxtCostCGHSTariff.Text = drpatientinfo["COST_EXP_CGHS"].ToString();

                    TxtRem14.Text = drpatientinfo["PRATE_ROOMRENT"].ToString() + "-" + drpatientinfo["PRATE_ROOMRENT_REM"].ToString();
                    TxtRem15.Text = drpatientinfo["PRATE_INVST"].ToString() + "-" + drpatientinfo["PRATE_INVST_REM"].ToString();
                    TxtRem16.Text = drpatientinfo["PRATE_SURG"].ToString() + "-" + drpatientinfo["PRATE_SURG_REM"].ToString();
                    TxtRem17.Text = drpatientinfo["PRATE_CONSUM"].ToString() + "-" + drpatientinfo["PRATE_CONSUM_REM"].ToString();

                    TxtNumber.Text = drpatientinfo["NUM_LIVE_CHILD"].ToString();
                    TxtRem18.Text = drpatientinfo["LIMIT_GRAVIDA"].ToString() + "-" + drpatientinfo["LIMIT_GRAVIDA_REM"].ToString();
                    TxtValidation.Text = drpatientinfo["VREMARKS"].ToString().Replace("\n", "<br/>"); ;
                    if (drpatientinfo["VID"].ToString().Length > 3)
                    {
                        LblValidatorTime.Text = "Validated By " + drpatientinfo["VID"].ToString() + " On Time: " + drpatientinfo["VTIME"].ToString();
                    }

                    //additional fields

                    LblServRet.Text = drpatientinfo["SERV_RET"].ToString();
                    LblEligibility.Text = drpatientinfo["PROV_ELIGIBILITY"].ToString();
                    string roomentitlement = drpatientinfo["ENTITLEMENT"].ToString();
                    if (roomentitlement.Equals("0"))
                    {
                        LblEntitlement.Text = "General";
                    }
                    else if (roomentitlement.Equals("1"))
                    {
                        LblEntitlement.Text = "Semi-Private";
                    }
                    else
                    {
                        LblEntitlement.Text = "Private";
                    }

                    TxtCGHSRem.Text = drpatientinfo["PAYER_VREMARKS"].ToString().Replace("\n", "<br/>");
                    if (drpatientinfo["PAYER_VID"].ToString().Length > 3)
                    {
                        LblCGHSValidator.Text = "Validated By " + drpatientinfo["PAYER_VID"].ToString() + " On Time: " + drpatientinfo["PAYER_VTIME"].ToString();

                    }

                    TxtIrProc.Text = drpatientinfo["PROC_IRELV"].ToString() + "-" + drpatientinfo["PROC_IRELV_REM"].ToString();
                    TxtCostProc.Text = drpatientinfo["COST_IRELV_PROC"].ToString();

                    TextBox1.Text = drpatientinfo["PAYERTREAT_REM"].ToString().Replace("\n", "<br/>");
                    string rem_payer = "Payer Remarks:";
                    if (drpatientinfo["PAYEREMERG_JUSTFY_REM"].ToString().Length > 3)
                    {
                        TextBox2.Text = rem_payer + drpatientinfo["PAYEREMERG_JUSTFY_REM"].ToString();
                    }
                    if (drpatientinfo["PAYERPERIODREAS_REM"].ToString().Length > 3)
                    {
                        TextBox3.Text = rem_payer + drpatientinfo["PAYERPERIODREAS_REM"].ToString();
                    }
                    if (drpatientinfo["PAYERDISSUMM_REM"].ToString().Length > 3)
                    {
                        TextBox4.Text = rem_payer + drpatientinfo["PAYERDISSUMM_REM"].ToString();
                    }
                    if (drpatientinfo["PAYERINVESTREPORT_REM"].ToString().Length > 3)
                    {
                        TextBox5.Text = rem_payer + drpatientinfo["PAYERINVESTREPORT_REM"].ToString();
                    }
                    if (drpatientinfo["PAYERPRESCBILL_REM"].ToString().Length > 3)
                    {
                        TextBox6.Text = rem_payer + drpatientinfo["PAYERPRESCBILL_REM"].ToString();
                    }
                    if (drpatientinfo["IMPLANTBILLS_REM"].ToString().Length > 3)
                    {
                        TextBox7.Text = rem_payer + drpatientinfo["IMPLANTBILLS_REM"].ToString();
                    }
                    if (drpatientinfo["PAYERTREATPRESENT_REM"].ToString().Length > 3)
                    {
                        TextBox8.Text = rem_payer + drpatientinfo["PAYERTREATPRESENT_REM"].ToString();
                    }
                    if (drpatientinfo["PAYERINVESTRELV_REM"].ToString().Length > 3)
                    {
                        TextBox9.Text = rem_payer + drpatientinfo["PAYERINVESTRELV_REM"].ToString();
                    }
                    if (drpatientinfo["PAYERPRESCIRELV_REM"].ToString().Length > 3)
                    {
                        TextBox10.Text = rem_payer + drpatientinfo["PAYERPRESCIRELV_REM"].ToString();
                    }
                    if (drpatientinfo["PAYERPROCIRELV_REM"].ToString().Length > 3)
                    {
                        TextBox11.Text = rem_payer + drpatientinfo["PAYERPROCIRELV_REM"].ToString();
                    }
                    if (drpatientinfo["PAYEREXPNONMED_REM"].ToString().Length > 3)
                    {
                        TextBox12.Text = rem_payer + drpatientinfo["PAYEREXPNONMED_REM"].ToString();
                    }
                    if (drpatientinfo["PAYEREXPCGHS_REM"].ToString().Length > 3)
                    {
                        TextBox13.Text = rem_payer + drpatientinfo["PAYEREXPCGHS_REM"].ToString();
                    }

                    if (drpatientinfo["CLT_SURG"].ToString().Equals("0"))
                    {
                        Lblsurgeory0.Text = "Surgery";
                        TRSurgery.Visible = true;
                        TxtRem16_1.Text = drpatientinfo["PRATE_SURG1"].ToString() + "-" + drpatientinfo["PRATE_SURG1_REM"].ToString();
                        if (drpatientinfo["PAYERSURG_REM"].ToString().Length > 3)
                        {
                            TextBox18.Text = rem_payer + drpatientinfo["PAYERSURG_REM"].ToString();
                        }
                    }
                    else
                    {
                        TRRoomrent.Visible = true;
                        TRInvestigation.Visible = true;
                        TRConsultaion.Visible = true;
                        TRConsumables.Visible = true;
                        Lblsurgeory0.Text = "Conservative Line of Treatment";
                        if (drpatientinfo["PAYERROOMRENT_REM"].ToString().Length > 3)
                        {
                            TextBox14.Text = rem_payer + drpatientinfo["PAYERROOMRENT_REM"].ToString();
                        }
                        if (drpatientinfo["PAYERINVST_REM"].ToString().Length > 3)
                        {
                            TextBox15.Text = rem_payer + drpatientinfo["PAYERINVST_REM"].ToString();
                        }
                        if (drpatientinfo["PAYERCONS_REM"].ToString().Length > 3)
                        {
                            TextBox16.Text = rem_payer + drpatientinfo["PAYERCONS_REM"].ToString();
                        }
                        if (drpatientinfo["PAYERCONSUM_REM"].ToString().Length > 3)
                        {
                            TextBox17.Text = rem_payer + drpatientinfo["PAYERCONSUM_REM"].ToString();
                        }

                    }
                    //New Payer Remarks Fields

                    if (drpatientinfo["CLAIMRESPSTATUS"].ToString().Length > 3)
                    {
                        TRRespDetails.Visible = true;
                        lblSubtime.Text = drpatientinfo["CLAIMSUBTIME"].ToString();
                        lblauthtime.Text = drpatientinfo["CLAIMPROTIME"].ToString();
                        txtappamount.Text = drpatientinfo["CLAIMAPPAMOUNT"].ToString();
                        txtappinwords.Text = drpatientinfo["CLAIMAPPAMTINWORDS"].ToString();
                        txtrrent.Text = drpatientinfo["CLAIM_ROOMRENT"].ToString();
                        txtdfee.Text = drpatientinfo["CLAIM_CAPDOCFEE"].ToString();
                        txtothers.Text = drpatientinfo["CLAIM_OTHERS"].ToString();
                        LblStatus.Text = drpatientinfo["CLAIMSTATUS"].ToString();
                        lblappname.Text = drpatientinfo["CLAIMAPPROVER"].ToString();
                        txtaremarks.Text = drpatientinfo["CLAIM_REMARKS"].ToString();

                    }

                }
                selectQuery = "SELECT * FROM SERVICELINEDESC where refno='" + refno + "'";
                dt = objHelperBAL.GetDataTableGiveSql(selectQuery);
                ServiceLineInfoGridView.DataSource = dt;
                ServiceLineInfoGridView.DataBind();

                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.print();", true);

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
            if (dt != null)
            {
                dt.Dispose();
            }
        }
   }
    #endregion
}
    
