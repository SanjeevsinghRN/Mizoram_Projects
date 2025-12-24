using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;


public partial class LabSync_ClaimsValidationScoreCard : System.Web.UI.Page
{
   
    #region PRIVATE FIELDS

    ClaimsBAL objClaimsBAL = null;
    ClaimsValidationRulesBAL objClaimsValidationRulesBAL = null;

    #endregion PRIVATE FIELDS

    #region EVENT METHODS

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["userid"] == null)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('LoginSync.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
            }
            else
            {
                if (!IsPostBack)
                {
                    if ((Request.QueryString["type"] != null) && (Request.QueryString["refno"] != null))
                    {
                        string refno = Convert.ToString(Request.QueryString["refno"]);
                        if (Convert.ToString(Request.QueryString["type"]) == "P")
                        {
                            LblPreAuthClaim.Text = "Preauth: " + refno;
                        }
                        else
                        {
                            LblPreAuthClaim.Text = "Claims: " + refno;
                        }
                        FillScoreCard();
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
        }
        
    }

    protected void BTNUpdate_Click(object sender, EventArgs e)
    {
        try
        {
            FillScoreCard();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
        }
        
    }

    #endregion EVENT METHODS

    #region PRIVATE METHODS

    private void FillScoreCard()
    {
        objClaimsBAL = new ClaimsBAL();
        objClaimsValidationRulesBAL = new ClaimsValidationRulesBAL();
        DataTable dt = null;

        try
        {
            dt = new DataTable();
            string refno = Convert.ToString(Request.QueryString["refno"]);
            LblMember_PolicyValid.Text = refno;
            string selectqry = "";

            double sumassured = 0;

            int redcount = 0;
            int greencount = 0;

            string type = Convert.ToString(Request.QueryString["type"]);

            dt = objClaimsBAL.fillClaimsScoreCard(refno, type);
            if (dt.Rows.Count > 0)
            {
                DataRow drow = dt.Rows[0];
                if (Convert.ToString(drow["memberid"]).Length > 3)
                {
                    DateTime subtime = new DateTime();
                    DateTime polstartdate = new DateTime();
                    DateTime polenddate = new DateTime();
                    DateTime admitime1 = new DateTime();

                    string admission_time = Convert.ToString(drow["adate"]);
                    DateTime.TryParse(Convert.ToString(drow["DATETIME1"]), out subtime);
                    DateTime.TryParse(Convert.ToString(drow["POLICY_SDATE"]), out polstartdate);
                    DateTime.TryParse(Convert.ToString(drow["POLICY_CLOSEDATE"]), out polenddate);

                    CultureInfo enGB = new CultureInfo("ru-RU");

                    // DateTime.TryParse(submission_time, out subtime);

                    admitime1 = Convert.ToDateTime(admission_time, enGB);

                    if (admitime1 >= polstartdate && admitime1 <= polenddate)
                    {
                        greencount++;
                        LblMember_PolicyValid.Text = "Yes" + " - " + "Live";
                        LblMember_PolicyValid.CssClass = "greencontent";
                    }
                    else
                    {
                        redcount++;
                        LblMember_PolicyValid.Text = "Yes" + " - " + "Expired(" + polenddate.ToString("dd/MM/yyyy") + ")";
                        LblMember_PolicyValid.CssClass = "red";
                    }
                }
                else
                {
                    redcount++;
                    LblMember_PolicyValid.Text = "No";
                    LblMember_PolicyValid.CssClass = "red";
                }
                double result = 0;
                double result1 = 0;
                double result2 = 0;
                double remAmt = 0;
                Double.TryParse(Convert.ToString(drow["REMAMT"]), out remAmt);
                LblRemainingSum.Text = Convert.ToString(drow["REMAMT"]) + "-" + Convert.ToString(drow["TREATMENTCOST"]);
                if (Double.TryParse(Convert.ToString(drow["REMRATIO"]), out result))
                {
                    if (result > 0)
                    {
                        greencount++;
                        LblRemainingSum.CssClass = "greencontent";
                    }
                    else
                    {
                        redcount++;
                        LblRemainingSum.CssClass = "red";
                    }
                }

                Double.TryParse(Convert.ToString(drow["SUMASSURED"]), out sumassured);
                LblPreAuth.Text = Convert.ToString(drow["TOTALPREAUTHOPEN"]);
                if (Double.TryParse(Convert.ToString(drow["TOTALPREAUTHOPEN"]), out result))
                {
                    if (result > 0)
                    {
                        greencount++;
                        LblPreAuth.CssClass = "red";
                    }
                    else
                    {
                        redcount++;
                        LblPreAuth.CssClass = "greencontent";
                    }
                }

                LblClaim.Text = Convert.ToString(drow["TOTALCLAIMOPEN"]);
                if (Double.TryParse(Convert.ToString(drow["TOTALCLAIMOPEN"]), out result))
                {
                    if (result > 0)
                    {
                        redcount++;
                        LblClaim.CssClass = "red";
                    }
                    else
                    {
                        greencount++;
                        LblClaim.CssClass = "greencontent";
                    }
                }

                double staydurmin = 0;
                double staydurmax = 0;
                double durstay = 0;
                Double.TryParse(Convert.ToString(drow["DURSTAY"]), out durstay);
                Double.TryParse(Convert.ToString(drow["STAYDURMIN"]), out staydurmin);
                Double.TryParse(Convert.ToString(drow["STAYDURMAX"]), out staydurmax);
                if (durstay >= staydurmin && durstay <= staydurmax)
                {
                    Lblstaydays.Text = Convert.ToString(drow["DURSTAY"]);
                    Lblstaydays.CssClass = "greencontent";
                }
                else
                {
                    Lblstaydays.Text = Convert.ToString(drow["DURSTAY"]);
                    Lblstaydays.CssClass = "red";
                }


                if (Double.TryParse(Convert.ToString(drow["PKG_GAMAX"]), out result) && Double.TryParse(Convert.ToString(drow["TREATMENTCOST"]), out result1))
                {
                    double pkgbilldiff = result - result1;
                    pkgbilldiff = Math.Round((pkgbilldiff * 100) / result, 2);
                    LblBillDiff.Text = Convert.ToString(pkgbilldiff).Replace("-", "") + "%";
                    if (pkgbilldiff < 20)
                    {
                        greencount++;
                        LblBillDiff.CssClass = "greencontent";
                    }
                    else
                    {
                        redcount++;
                        LblBillDiff.CssClass = "red";
                    }
                }

                double packagemin = 0;
                double packagemax = 0;
                Double.TryParse(Convert.ToString(drow["PKG_GAMIN"]), out packagemin);
                Double.TryParse(Convert.ToString(drow["PKG_GAMAX"]), out packagemax);


                double roomRent = 0;
                if (Double.TryParse(Convert.ToString(drow["ROOMRENT"]), out roomRent))
                {
                    LblRoomRent.Text = Convert.ToString(roomRent);
                }
                else
                {
                    LblRoomRent.Text = Convert.ToString(drow["ROOMRENT"]);
                }
                if (Double.TryParse(Convert.ToString(drow["ROOMRENT_MIN"]), out result) && Double.TryParse(Convert.ToString(drow["ROOMRENT_MAX"]), out result1))
                {
                    if (Double.TryParse(Convert.ToString(drow["ROOMRENT"]), out result2))
                    {
                        if (result2 >= result && result2 <= result1)
                        {
                            LblRoomRent.CssClass = "greencontent";
                            greencount++;
                        }
                        else
                        {
                            redcount++;
                            LblRoomRent.CssClass = "red";
                        }
                    }
                    else
                    {
                        LblRoomRent.CssClass = "orangecontent";
                    }
                }
                else
                {
                    LblRoomRent.CssClass = "orangecontent";
                }


                double icuBillAmt = 0;
                if (Double.TryParse(Convert.ToString(drow["ICU_BILLAMNT"]), out icuBillAmt))
                {
                    lblICUCharges1.Text = Convert.ToString(icuBillAmt);
                }
                else
                {
                    lblICUCharges1.Text = Convert.ToString(drow["ICU_BILLAMNT"]);
                }  
                if (Double.TryParse(Convert.ToString(drow["ICU_GAMIN"]), out result) && Double.TryParse(Convert.ToString(drow["ICU_GAMAX"]), out result1))
                {
                    if (Double.TryParse(Convert.ToString(drow["ICU_BILLAMNT"]), out result2))
                    {
                        if (result2 >= result && result2 <= result1)
                        {
                            lblICUCharges1.CssClass = "greencontent";
                            greencount++;
                        }
                        else
                        {
                            redcount++;
                            lblICUCharges1.CssClass = "red";
                        }
                    }
                    else
                    {
                        lblICUCharges1.CssClass = "orangecontent";
                    }
                }
                else
                {
                    lblICUCharges1.CssClass = "orangecontent";
                }

                double serExpense = 0;
                if (Double.TryParse(Convert.ToString(drow["SEREXPENCIES"]), out serExpense))
                {
                    LblSurgeonFees1.Text = Convert.ToString(serExpense);
                }
                else
                {
                    LblSurgeonFees1.Text = Convert.ToString(drow["SEREXPENCIES"]);
                }                
                if (Double.TryParse(Convert.ToString(drow["SURGEONFEE_GAMIN"]), out result) && Double.TryParse(Convert.ToString(drow["SURGEONFEE_GAMAX"]), out result1))
                {
                    if (Double.TryParse(Convert.ToString(drow["SEREXPENCIES"]), out result2))
                    {
                        if (result2 >= result && result2 <= result1)
                        {
                            LblSurgeonFees1.CssClass = "greencontent";
                            greencount++;
                        }
                        else
                        {
                            redcount++;
                            LblSurgeonFees1.CssClass = "red";
                        }
                    }
                    else
                    {
                        LblSurgeonFees1.CssClass = "orangecontent";
                    }
                }
                else
                {
                    LblSurgeonFees1.CssClass = "orangecontent";
                }

                double docFees = 0;
                if (Double.TryParse(Convert.ToString(drow["DOCFEES"]), out docFees))
                {
                    LblDocFees1.Text = Convert.ToString(docFees);
                }
                else
                {
                    LblDocFees1.Text = Convert.ToString(drow["DOCFEES"]);
                }                    
                if (Double.TryParse(Convert.ToString(drow["DOCFEE_GAMIN"]), out result) && Double.TryParse(Convert.ToString(drow["DOCFEE_GAMAX"]), out result1))
                {
                    if (Double.TryParse(Convert.ToString(drow["DOCFEES"]), out result2))
                    {
                        if (result2 >= result && result2 <= result1)
                        {
                            LblDocFees1.CssClass = "greencontent";
                            greencount++;
                        }
                        else
                        {
                            redcount++;
                            LblDocFees1.CssClass = "red";
                        }
                    }
                    else
                    {
                        LblDocFees1.CssClass = "orangecontent";
                    }
                }
                else
                {
                    LblDocFees1.CssClass = "orangecontent";
                }


                double nursingFee = 0;
                if (Double.TryParse(Convert.ToString(drow["NURSING_BILLAMNT"]), out nursingFee))
                {
                    LblNursingCharges1.Text = Convert.ToString(nursingFee);
                }
                else
                {
                    LblNursingCharges1.Text = Convert.ToString(drow["NURSING_BILLAMNT"]);
                }                   
                if (Double.TryParse(Convert.ToString(drow["NURSEFEE_GAMIN"]), out result) && Double.TryParse(Convert.ToString(drow["NURSEFEE_GAMAX"]), out result1))
                {
                    if (Double.TryParse(Convert.ToString(drow["NURSING_BILLAMNT"]), out result2))
                    {
                        if (result2 >= result && result2 <= result1)
                        {
                            LblNursingCharges1.CssClass = "greencontent";
                            greencount++;
                        }
                        else
                        {
                            redcount++;
                            LblNursingCharges1.CssClass = "red";
                        }
                    }
                    else
                    {
                        LblNursingCharges1.CssClass = "orangecontent";
                    }
                }
                else
                {
                    LblNursingCharges1.CssClass = "orangecontent";
                }

                double pharmaFee = 0;
                if (Double.TryParse(Convert.ToString(drow["NURSING_BILLAMNT"]), out pharmaFee))
                {
                    LblPharmacy1.Text = Convert.ToString(pharmaFee);
                }
                else
                {
                    LblPharmacy1.Text = Convert.ToString(drow["NURSING_BILLAMNT"]);
                }                 
                if (Double.TryParse(Convert.ToString(drow["PHARMA_GAMIN"]), out result) && Double.TryParse(Convert.ToString(drow["PHARMA_GAMAX"]), out result1))
                {
                    if (Double.TryParse(Convert.ToString(drow["NURSING_BILLAMNT"]), out result2))
                    {
                        if (result2 >= result && result2 <= result1)
                        {
                            LblPharmacy1.CssClass = "greencontent";
                            greencount++;
                        }
                        else
                        {
                            redcount++;
                            LblPharmacy1.CssClass = "red";
                        }
                    }
                    else
                    {
                        LblPharmacy1.CssClass = "orangecontent";
                    }
                }
                else
                {
                    LblPharmacy1.CssClass = "orangecontent";
                }


                LblInvestigation1.Text = Convert.ToString(drow["INVCHARGES"]);
                if (Double.TryParse(Convert.ToString(drow["LAB_GAMIN"]), out result) && Double.TryParse(Convert.ToString(drow["LAB_GAMAX"]), out result1))
                {
                    if (Double.TryParse(Convert.ToString(drow["INVCHARGES"]), out result2))
                    {
                        if (result2 >= result && result2 <= result1)
                        {
                            LblInvestigation1.CssClass = "greencontent";
                            greencount++;
                        }
                        else
                        {
                            redcount++;
                            LblInvestigation1.CssClass = "red";
                        }
                    }
                    else
                    {
                        LblInvestigation1.CssClass = "orangecontent";
                    }
                }
                else
                {
                    LblInvestigation1.CssClass = "orangecontent";
                }

                double implantBillAmt = 0;
                if (Double.TryParse(Convert.ToString(drow["IMPLANTS_BILLAMNT"]), out implantBillAmt))
                {
                    LblImplant1.Text = Convert.ToString(implantBillAmt);
                }
                else
                {
                    LblImplant1.Text = Convert.ToString(drow["IMPLANTS_BILLAMNT"]);
                }                
                if (Double.TryParse(Convert.ToString(drow["IMPLANT_GAMIN"]), out result) && Double.TryParse(Convert.ToString(drow["IMPLANT_GAMAX"]), out result1))
                {
                    if (Double.TryParse(Convert.ToString(drow["IMPLANTS_BILLAMNT"]), out result2))
                    {
                        if (result2 >= result && result2 <= result1)
                        {
                            LblImplant1.CssClass = "greencontent";
                            greencount++;
                        }
                        else
                        {
                            redcount++;
                            LblImplant1.CssClass = "red";
                        }
                    }
                    else
                    {
                        LblImplant1.CssClass = "orangecontent";
                    }
                }
                else
                {
                    LblImplant1.CssClass = "orangecontent";
                }

                double otchBillAmt = 0;
                if (Double.TryParse(Convert.ToString(drow["OTCH_BILLAMNT"]), out otchBillAmt))
                {
                    LblOT1.Text = Convert.ToString(otchBillAmt);
                }
                else
                {
                    LblOT1.Text = Convert.ToString(drow["OTCH_BILLAMNT"]);
                }                
                if (Double.TryParse(Convert.ToString(drow["OT_GAMIN"]), out result) && Double.TryParse(Convert.ToString(drow["OT_GAMAX"]), out result1))
                {
                    if (Double.TryParse(Convert.ToString(drow["OTCH_BILLAMNT"]), out result2))
                    {
                        if (result2 >= result && result2 <= result1)
                        {
                            LblOT1.CssClass = "greencontent";
                            greencount++;
                        }
                        else
                        {
                            redcount++;
                            LblOT1.CssClass = "red";
                        }
                    }
                    else
                    {
                        LblOT1.CssClass = "orangecontent";
                    }
                }
                else
                {
                    LblOT1.CssClass = "orangecontent";
                }

                double dialysisBillAmt = 0;
                //if (Double.TryParse(Convert.ToString(drow["DIALYSIS_BILLAMNT"]), out dialysisBillAmt))
                //{
                 //   LblDialysis1.Text = Convert.ToString(dialysisBillAmt);
                //}
                //else
                //{
               //     LblDialysis1.Text = Convert.ToString(drow["DIALYSIS_BILLAMNT"]);
               // } 
                LblDialysis1.Text = Convert.ToString(drow["DIALYSIS_BILLAMNT"]);               
                if (Double.TryParse(Convert.ToString(drow["DIALYSIS_GAMIN"]), out result) && Double.TryParse(Convert.ToString(drow["DIALYSIS_GAMAX"]), out result1))
                {
                    if (Double.TryParse(Convert.ToString(drow["DIALYSIS_BILLAMNT"]), out result2))
                    {
                        if (result2 >= result && result2 <= result1)
                        {
                            LblDialysis1.CssClass = "greencontent";
                            greencount++;
                        }
                        else
                        {
                            redcount++;
                            LblDialysis1.CssClass = "red";
                        }
                    }
                    else
                    {
                        LblDialysis1.CssClass = "orangecontent";
                    }
                }
                else
                {
                    LblDialysis1.CssClass = "orangecontent";
                }



                string ht = Convert.ToString(drow["HYPERTENSION"]);
                string ht1 = Convert.ToString(drow["HT1"]);
                string[] temp = ht.Split('-');
                string[] temp1 = ht1.Split('-');
                LblHyper1.Text = ht;
                if (temp.Length > 0 && temp1.Length > 0)
                {
                    if (temp[0] == temp1[0])
                    {
                        if (temp[0] == "Yes")
                        {
                            greencount++;
                            LblHyper1.Text += " -Policy data match found";
                            LblHyper1.CssClass = "greencontent";
                        }
                        else
                        {
                            LblHyper1.Text += " -Policy data match found";
                            LblHyper1.CssClass = "greencontent";
                        }

                    }
                    else
                    {
                        redcount++;
                        LblHyper1.Text = "False-Policy data Mis match found";
                        LblHyper1.CssClass = "red";
                    }

                }

                ht = Convert.ToString(drow["DIABETICS"]);
                ht1 = Convert.ToString(drow["DIABETIC1"]);
                temp = ht.Split('-');
                temp1 = ht1.Split('-');
                LblDia1.Text = ht;
                if (temp.Length > 0 && temp1.Length > 0)
                {
                    if (temp[0] == temp1[0])
                    {
                        if (temp[0] == "Yes")
                        {
                            greencount++;
                            LblDia1.Text += " -Policy data match found";
                            LblDia1.CssClass = "greencontent";
                        }
                        else
                        {
                            greencount++;
                            LblDia1.Text += " -Policy data match found";
                            LblDia1.CssClass = "greencontent";
                        }

                    }
                    else
                    {
                        redcount++;
                        LblDia1.Text = "False-Policy data Mis match found";
                        LblDia1.CssClass = "red";
                    }
                }


                ht = Convert.ToString(drow["HEARTDISEASE"]);
                ht1 = Convert.ToString(drow["HEART1"]);
                temp = ht.Split('-');
                temp1 = ht1.Split('-');
                LblHeart1.Text = ht;
                if (temp.Length > 0 && temp1.Length > 0)
                {
                    if (temp[0] == temp1[0])
                    {
                        if (temp[0] == "Yes")
                        {
                            greencount++;
                            LblHeart1.Text += " -Policy data match found";
                            LblHeart1.CssClass = "greencontent";
                        }
                        else
                        {
                            greencount++;
                            LblHeart1.Text += " -Policy data match found";
                            LblHeart1.CssClass = "greencontent";
                        }

                    }
                    else
                    {
                        redcount++;
                        LblHeart1.Text = "False-Policy data Mis match found";
                        LblHeart1.CssClass = "red";
                    }
                }


                ht = Convert.ToString(drow["COPD"]);
                ht1 = Convert.ToString(drow["COPD1"]);
                temp = ht.Split('-');
                temp1 = ht1.Split('-');
                LblCOPD1.Text = ht;
                if (temp.Length > 0 && temp1.Length > 0)
                {
                    if (temp[0] == temp1[0])
                    {
                        if (temp[0] == "Yes")
                        {
                            greencount++;
                            LblCOPD1.Text += " -Policy data match found";
                            LblCOPD1.CssClass = "greencontent";
                        }
                        else
                        {
                            greencount++;
                            LblCOPD1.Text += " -Policy data match found";
                            LblCOPD1.CssClass = "greencontent";
                        }

                    }
                    else
                    {
                        redcount++;
                        LblCOPD1.Text = "False-Policy data Mis match found";
                        LblCOPD1.CssClass = "red";
                    }
                }

                ht = Convert.ToString(drow["STD"]);
                ht1 = Convert.ToString(drow["STD1"]);
                temp = ht.Split('-');
                temp1 = ht1.Split('-');
                LblSTD1.Text = ht;
                if (temp.Length > 0 && temp1.Length > 0)
                {
                    if (temp[0] == temp1[0])
                    {
                        if (temp[0] == "Yes")
                        {
                            greencount++;
                            LblSTD1.Text += " -Policy data match found";
                            LblSTD1.CssClass = "greencontent";
                        }
                        else
                        {
                            greencount++;
                            LblSTD1.Text += " -Policy data match found";
                            LblSTD1.CssClass = "greencontent";
                        }

                    }
                    else
                    {
                        redcount++;
                        LblSTD1.Text = "False-Policy data Mis match found";
                        LblSTD1.CssClass = "red";
                    }
                }

                ht = Convert.ToString(drow["ASTHMA"]);
                ht1 = Convert.ToString(drow["ASTHMA1"]);
                temp = ht.Split('-');
                temp1 = ht1.Split('-');
                LblAsthama1.Text = ht;
                if (temp.Length > 0 && temp1.Length > 0)
                {
                    if (temp[0] == temp1[0])
                    {
                        if (temp[0] == "Yes")
                        {
                            greencount++;
                            LblAsthama1.Text += " -Policy data match found";
                            LblAsthama1.CssClass = "greencontent";
                        }
                        else
                        {
                            greencount++;
                            LblAsthama1.Text += " -Policy data match found";
                            LblAsthama1.CssClass = "greencontent";
                        }

                    }
                    else
                    {
                        redcount++;
                        LblAsthama1.Text = "False-Policy data Mis match found";
                        LblAsthama1.CssClass = "red";
                    }
                }


                int overall = greencount - redcount;
                LblTotalScore.Text = Convert.ToString(overall) + "/24";
                // LblTotalScore.Text = Convert.ToString(greencount) + " " + Convert.ToString(redcount);
                if (overall > 20)
                {
                    LblTotalScore.CssClass = "greencontent";
                    LblAssessmentRemarks.Text = "Case Can be Approved.";
                    LblAssessmentRemarks.CssClass = "greencontent";
                }
                else if (overall > 16)
                {
                    LblTotalScore.CssClass = "orangecontent";
                    LblAssessmentRemarks.Text = "Case should send for Need More Info.";
                    LblAssessmentRemarks.CssClass = "orangecontent";
                }
                else
                {
                    LblTotalScore.CssClass = "red";
                    LblAssessmentRemarks.Text = "Case Should Deny.";
                    LblAssessmentRemarks.CssClass = "red";
                }
            }

            DataTable dt1 = new DataTable();
            dt1 = objClaimsValidationRulesBAL.GetClaimValidationPayerPolicyRules(refno);

            double absoluteval = 0;
            double percent = 0;
            foreach (DataRow drow in dt1.Rows)
            {
                Double.TryParse(Convert.ToString(drow["BVPERCENT"]), out percent);
                Double.TryParse(Convert.ToString(drow["BVABS"]), out absoluteval);

                if (Convert.ToString(drow["BVABS"]).Length > 0 && Convert.ToString(drow["BVPERCENT"]).Length > 0)
                {
                    drow["ASSESMENTREM"] = drow["COMPARERULE"] + " Min(" + Convert.ToString(sumassured * percent / 100) + "," + Convert.ToString(drow["BVABS"]) + ")";

                }
                else if (Convert.ToString(drow["BVPERCENT"]).Length > 0)
                {
                    drow["ASSESMENTREM"] = drow["COMPARERULE"] + " " + Convert.ToString(sumassured * percent / 100);
                }
                else
                {
                    drow["ASSESMENTREM"] = drow["COMPARERULE"] + " " + Convert.ToString(drow["BVABS"]);
                }

            }

            GVRules.DataSource = dt1;
            GVRules.DataBind();
        }
        finally
        {
            objClaimsBAL = null;
            objClaimsValidationRulesBAL = null;
            if (dt!=null)
            {
                dt.Dispose();
            }
            
        }
    }

    #endregion PRIVATE METHODS
}