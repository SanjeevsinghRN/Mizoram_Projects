using System;
using System.ComponentModel;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.SessionState;
using System.Configuration;  

public partial class PPN_TPA_UI_TPAhistoryView : System.Web.UI.Page
{
    #region PRIVATE FIELSD
    HelperBAL ObjHelperBAL = null;
    PreAuthBAL ObjPreAuthBAL = null;
    DownloadBAL fBAL = new DownloadBAL(); //added by Karthick on 15-12-2014 - file upload download
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        ObjHelperBAL = new HelperBAL();
        try
        {
            if (Session["userid"] == null)
            {
                Response.Redirect("~/hConnect/LoginPPN.aspx");
            }
            else
            {
                if (!IsPostBack)
                {
                    CBLIllnessReasons.Items.AddRange(ObjHelperBAL.GetPresentIllnessCause());
                    CBLAnesthesiaType.Items.AddRange(ObjHelperBAL.GetTypeofAnesthesia());
                    display();
                }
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
        finally
        {
            ObjHelperBAL = null;
        }
    }

    protected void BTNAuthorization_Click(object sender, EventArgs e)
    {
        try
        {
            string refno = Request.QueryString["refno"].ToString();
            string historyid = Request.QueryString["historyid"].ToString();

            string reDirectURL = "AuthorizationLetter.aspx?refno=" + refno + "&historyid=" + historyid;
            Response.Redirect(reDirectURL);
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

    protected void GridViewShowUploadedFiles_SelectedIndexChanged(object sender, EventArgs e)
    {        
        try
        {
            byte[] returnFile = fBAL.downloadFiles("PREAUTH", GridViewShowUploadedFiles.SelectedRow.Cells[0].Text);   //added by Karthick on 15-12-2014 - file upload download
            if (returnFile != null)
            {
                string result = System.Text.Encoding.ASCII.GetString(returnFile);
                if (result.Equals("FileServerDown"))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The server is busy. Please download the file after sometime.');", true);
                }
                else
                {
                    Response.Clear();
                    Response.AddHeader("Content-Disposition", "attachment; filename=" + GridViewShowUploadedFiles.SelectedRow.Cells[0].Text);
                    Response.AddHeader("Content-Length", returnFile.Length.ToString());
                    Response.ContentType = "application/octet-stream";
                    Response.BinaryWrite(returnFile);
                    Response.End();
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('This file does not exist.');", true);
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
    #endregion

    #region PRIVATE METHODS
    protected void FillReportGridView()
    {
        string refno = Convert.ToString(Request.QueryString["refno"]);
        string historyid = Convert.ToString(Request.QueryString["historyid"]);
        DataTable gridDt = null;
        ObjPreAuthBAL = new PreAuthBAL();
        DataTable dt = null;
        try
        {
            gridDt = new DataTable();
            gridDt.Columns.Add("uploadedfiles");
            gridDt.Columns.Add("remarks");
            dt = new DataTable();
            dt = ObjPreAuthBAL.FillHSReportGridView(refno, historyid);
            if (dt.Rows.Count > 0)
            {
                DataRow Odr = dt.Rows[0];
                string[] FileUpload = new string[20];
                string[] remarksArr = new string[20];
                for (int i = 0; i < 20; i++)
                {
                    FileUpload[i] = Odr[i].ToString(); // buff.Substring(last + 1, (length - last) - 1);
                }
                for (int i = 20; i < 40; i++)
                {
                    remarksArr[i - 20] = Odr[i].ToString();
                }
                for (int i = 0; i < FileUpload.Length; i++)
                {
                    if (!((FileUpload[i] == null) || (FileUpload[i] == "")))
                    {
                        string[] tempArr =  { FileUpload[i], remarksArr[i] };
                        gridDt.LoadDataRow(tempArr, true);
                    }
                }
                GridViewShowUploadedFiles.DataSource = gridDt;
                GridViewShowUploadedFiles.DataBind();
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
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            if (gridDt != null)
            {
                gridDt.Dispose();
            }
            ObjPreAuthBAL = null;
        }
    }

    public void display()
    {
        string userid = Session["userid"].ToString();
        string historyid = Convert.ToString(Request.QueryString["historyid"]);
        string refno = Convert.ToString(Request.QueryString["refno"]);
        DataTable patDt = null;
        DataTable TPAhistoryDataTable=null;
        ObjPreAuthBAL = new PreAuthBAL();
        try
        {
            patDt = new DataTable();
            patDt = ObjPreAuthBAL.PreAuthHSDisplay(refno, historyid);
            //oadpt.Fill(patDt);
            if (patDt.Rows.Count > 0)
            {
                DataRow historyReader = patDt.Rows[0];

                LBLHistoryId.Text = historyid.ToString();
                LBLRefId.Text = refno.ToString();

                lblpname.Text = historyReader["pr_name"].ToString();
                lblage.Text = historyReader["pr_age"].ToString();
                lblsex.Text = historyReader["pr_sex"].ToString();
                lblcorporate.Text = historyReader["pr_corp"].ToString();
                lblcid.Text = historyReader["pr_corpid"].ToString();
                lbltpa.Text = historyReader["pr_tpa"].ToString();
                lbltpaid.Text = historyReader["pr_tpaid"].ToString();
                lblpolno.Text = historyReader["pr_polno"].ToString();
                lblpoltype.Text = historyReader["pr_poltype"].ToString();
                lbladdr.Text = historyReader["pr_add"].ToString();
                lblmobile.Text = historyReader["pr_mobile"].ToString();
                lblmail.Text = historyReader["pr_mailid"].ToString();
                lblempname.Text = historyReader["EMPLOYEENAME"].ToString();
                lblrelation.Text = historyReader["RELATION"].ToString();
                lblpreqno.Text = historyReader["REFNO"].ToString();
                LBLIPNo.Text = historyReader["IP_OPNO"].ToString();

                txtinjuri.Value = historyReader["CAUSEOFINJURY"].ToString();
                txtinjurydate.Text = historyReader["DATEOFINJURY"].ToString();
                lbldrugs.Text = historyReader["ALCOHOL_DRUGS"].ToString();
                lblfir.Text = historyReader["FIR"].ToString();
                lblcasesheet.Text = historyReader["CASESHEET"].ToString();

                //Second Part

                lblaail.Text = historyReader["ADAILMENT"].ToString();
                lbldurpail.Text = historyReader["DURADALIMENT"].ToString();
                lblehpail.Text = historyReader["EARHISOFAILMENT"].ToString();
                lblrcf.Text = historyReader["RELAVENTCLINFIND"].ToString();
                lblpay.Text = historyReader["ANYPREDIS"].ToString();
                lblbp.Text = historyReader["BP"].ToString();
                lblcsv.Text = historyReader["CSV"].ToString();
                lblrs.Text = historyReader["RS"].ToString();
                lblpa.Text = historyReader["PA"].ToString();
                lblprodiag.Text = historyReader["PDIAGNOSIS1"].ToString();
                lblicd.Text = historyReader["ICD1"].ToString();
                lblInvest.Text = historyReader["INVESTIGATION"].ToString();
                lblcpt.Text = historyReader["CPTCODE1"].ToString();
                lbldiabet.Text = historyReader["DIABETICS"].ToString();
                lblhyper.Text = historyReader["HYPERTENSION"].ToString();
                lblheart.Text = historyReader["HEARTDISEASE"].ToString();
                lblastama.Text = historyReader["ASTHMA"].ToString();
                lblstd.Text = historyReader["STD"].ToString();
                lblstd.Text = historyReader["PREOTHERS"].ToString();

                if (historyReader["PDIAGNOSIS2"].ToString().Length < 1)
                {
                    ProvDiag1.Visible = false;
                }
                else
                {
                    LBLPDIAGNOSIS2.Text = historyReader["PDIAGNOSIS2"].ToString();
                    LBLICD2.Text = historyReader["ICD2"].ToString();
                }

                if (historyReader["PDIAGNOSIS3"].ToString().Length < 1)
                {
                    ProvDiag2.Visible = false;
                }
                else
                {
                    LBLPDIAGNOSIS3.Text = historyReader["PDIAGNOSIS3"].ToString();
                    LBLICD3.Text = historyReader["ICD3"].ToString();
                }

                if (historyReader["PDIAGNOSIS4"].ToString().Length < 1)
                {
                    ProvDiag3.Visible = false;
                }
                else
                {
                    LBLPDIAGNOSIS4.Text = historyReader["PDIAGNOSIS4"].ToString();
                    LBLICD4.Text = historyReader["ICD4"].ToString();
                }

                if (historyReader["PDIAGNOSIS5"].ToString().Length < 1)
                {
                    ProvDiag4.Visible = false;
                }
                else
                {
                    LBLPDIAGNOSIS5.Text = historyReader["PDIAGNOSIS5"].ToString();
                    LBLICD5.Text = historyReader["ICD5"].ToString();
                }


                if (historyReader["INTENSIVECARE"].ToString().Length < 1)
                {
                    TRPLT1.Visible = false;
                }
                else
                {
                    LBLINTENSIVECARE.Text = historyReader["INTENSIVECARE"].ToString();
                    LBLCPTCODE2.Text = historyReader["CPTCODE2"].ToString();
                }

                if (historyReader["MEDICALMANGEMENT"].ToString().Length < 1)
                {
                    TRPLT2.Visible = false;
                }
                else
                {
                    LBLMEDICALMANGEMENT.Text = historyReader["MEDICALMANGEMENT"].ToString();
                    LBLCPTCODE3.Text = historyReader["CPTCODE3"].ToString();
                }
                if (historyReader["SURGICALMANAGEMENT"].ToString().Length < 1)
                {
                    TRPLT3.Visible = false;
                }
                else
                {
                    LBLSURGICALMANAGEMENT.Text = historyReader["SURGICALMANAGEMENT"].ToString();
                    LBLCPTCODE4.Text = historyReader["CPTCODE4"].ToString();
                }

                if (historyReader["PROPOSEDOTHERS"].ToString().Length < 1)
                {
                    TRPLT4.Visible = false;
                }
                else
                {
                    LBLPROPOSEDOTHERS.Text = historyReader["PROPOSEDOTHERS"].ToString();
                    LBLCPTCODE5.Text = historyReader["CPTCODE5"].ToString();
                }

                //maternity

                if (historyReader["pr_sex"].ToString().ToLower() == "male")
                {
                    TABLEMaternity.Visible = false;
                }
                else
                {
                    if ((historyReader["G"].ToString().Length < 1) && (historyReader["P"].ToString().Length < 1) && (historyReader["L"].ToString().Length < 1) && (historyReader["A"].ToString().Length < 1) && (historyReader["LMP"].ToString().Length < 1) && (historyReader["EDD"].ToString().Length < 1) && (historyReader["EXPECTED"].ToString().Length < 1))
                    {
                        TABLEMaternity.Visible = false;
                    }
                    else
                    {
                        LBLG.Text = historyReader["G"].ToString();
                        LBLP.Text = historyReader["P"].ToString();
                        LBLL.Text = historyReader["L"].ToString();
                        LBLA.Text = historyReader["A"].ToString();
                        LBLLMP.Text = historyReader["LMP"].ToString();
                        LBLEDD.Text = historyReader["EDD"].ToString();
                        LBLEXPECTED.Text = historyReader["EXPECTED"].ToString();
                    }
                }

                LblFamilyType.Text = historyReader["FAMILYTYPE"].ToString();
                LblFamilyCardType.Text = historyReader["FAMILYCARDTYPE"].ToString();
                LblVillage.Text = historyReader["VILLAGE"].ToString();
                //LblDistrict.Text = historyReader["DISTRICT"].ToString();
                LblPulse.Text = historyReader["PULSE"].ToString();
                LblCNS.Text = historyReader["CNS"].ToString();
                lblEpilepsy.Text = historyReader["EPILEPSY"].ToString();
                LblCancer.Text = historyReader["CANCER"].ToString();
                lblcopd.Text = historyReader["COPD"].ToString();

                lblsmoking.Text = historyReader["SMOKING"].ToString();
                lblarthiritis.Text = historyReader["ARTHRITIS"].ToString();
                LblCongDisease.Text = historyReader["CONGENT_DISEASE"].ToString();
                LblConsagMarriage.Text = historyReader["CONSANG_MARRIAGE"].ToString();
                // lbldutydoctor.Text = historyReader["DUTYDOC_CHARGES"].ToString();
                //  lblnursingcharges.Text = historyReader["NURSE_CHARGES"].ToString();
                //  lblicucharges.Text = historyReader["ICU_CHARGES"].ToString();
                LblSurgeonCharges.Text = historyReader["SURGEON_CHARGES"].ToString();
                LblAsstSurgeon.Text = historyReader["ASSTSURGEON_CHARGES"].ToString();
                LblAnesthesia.Text = historyReader["ANESTHESIA_CHARGES"].ToString();
                LblImplantCharges.Text = historyReader["IMPLANT_CHARGES"].ToString();
                LblConsumables.Text = historyReader["CONSUMABLES_CHARGES"].ToString();
                lblDiet.Text = historyReader["DIET_CHARGES"].ToString();
                LblBedsidecharges.Text = historyReader["BEDSIDE_CHARGES"].ToString();
                LblICUCap.Text = historyReader["ICUCAP"].ToString();
                LblClaimno.Text = historyReader["CLAIMNO"].ToString();
                Lblfileno.Text = historyReader["TPA_FILENO"].ToString();

                LblmedicineCAP.Text = historyReader["MEDICINE_CAP"].ToString();
                LblInvestigationCAP.Text = historyReader["INVESTIGATION_CAP"].ToString();
                LblsurgeonCAP.Text = historyReader["SURGEON_CAP"].ToString();
                LblAsstSurgeonCAP.Text = historyReader["ASSTSURGEON_CAP"].ToString();
                LblAnesthesiaCAP.Text = historyReader["ANESTHESIA_CAP"].ToString();
                LblOTCAP.Text = historyReader["OT_CAP"].ToString();
                lbldfee.Text = historyReader["DOCFEES"].ToString();//chk
                lblDurationCAP.Text = historyReader["DUR_STAY_CAP"].ToString();
                lblOTPackageCAP.Text = historyReader["OT_PACKAGECAP"].ToString();
                LblCopayment.Text = historyReader["COPAYMENT"].ToString();
                lblCopayType.Text = historyReader["COPAYMENT_TYPE"].ToString();
                lblCopayPercent.Text = historyReader["COPAYMENT_PERC"].ToString();
                LblAbsValue.Text = historyReader["COPAYMENT_AMT"].ToString();
                lblCoPayRemarks.Text = historyReader["COPAYMENT_REMARKS"].ToString();
                string pkgrate = "";
                if (historyReader["PACKAGE_PRO"].ToString().Length > 2)
                {
                    pkgrate += historyReader["PACKAGE_PRO"].ToString() + " : " + historyReader["PACKAGE_RATE"].ToString();
                }
                if (historyReader["PACKAGE_PROC2"].ToString().Length > 2)
                {
                    pkgrate += "<br />" + historyReader["PACKAGE_PROC2"].ToString() + " : " + historyReader["PACKAGE_RATE2"].ToString();
                }
                if (historyReader["PACKAGE_PROC3"].ToString().Length > 2)
                {
                    pkgrate += "<br />" + historyReader["PACKAGE_PROC3"].ToString() + " : " + historyReader["PACKAGE_RATE3"].ToString();
                }
                if (historyReader["PACKAGE_PROC4"].ToString().Length > 2)
                {
                    pkgrate += "<br />" + historyReader["PACKAGE_PROC4"].ToString() + " : " + historyReader["PACKAGE_RATE4"].ToString();
                }
                if (historyReader["PACKAGE_PROC5"].ToString().Length > 2)
                {
                    pkgrate += "<br />" + historyReader["PACKAGE_PROC5"].ToString() + " : " + historyReader["PACKAGE_RATE5"].ToString();
                }

                lblPackageRate.Text = pkgrate;

                string[] tpoanesthesia = historyReader["TYPEOFANESTHESIA"].ToString().Split('|');
                for (int i = 0; i < tpoanesthesia.Length; i++)
                {
                    foreach (ListItem item in CBLAnesthesiaType.Items)
                    {
                        if (item.Text.Equals(tpoanesthesia[i]))
                        {
                            item.Selected = true;
                            break;
                        }
                    }
                }

                string[] preillnessdueto = historyReader["PRESENTILLNESSDUETO"].ToString().Split('|');
                for (int i = 0; i < preillnessdueto.Length; i++)
                {
                    foreach (ListItem item in CBLIllnessReasons.Items)
                    {
                        if (item.Text.Equals(preillnessdueto[i]))
                        {
                            item.Selected = true;
                            break;
                        }
                    }
                }

                //Third Part

                lblauthtime.Text = historyReader["AUTHORIZEDTIME1"].ToString();
                lbladate.Text = historyReader["adate"].ToString();
                lblddate.Text = historyReader["ddate"].ToString();
                lbldurstay.Text = historyReader["durstay"].ToString();
                lblrtype.Text = historyReader["roomtype"].ToString();
                lblmedicine.Text = historyReader["medicine"].ToString();
                lblexpen.Text = historyReader["serexpencies"].ToString();
                lbldoctor.Text = historyReader["treatdoctor"].ToString();
                lbldphone.Text = historyReader["docphnno"].ToString();
                lbldfee.Text = historyReader["docfees"].ToString();
                lblicharge.Text = historyReader["invcharges"].ToString();
                lbltcost.Text = historyReader["treatmentcost"].ToString();
                lblcinwords.Text = historyReader["TCInwords"].ToString();
                lblreqtypeh.Text = historyReader["hosprequest"].ToString();
                lblImplantName.Text = historyReader["IMPLANTNAME"].ToString();
                lblhosinfoothers.Text = historyReader["others"].ToString();
                lblothers.Text = historyReader["PREOTHERS"].ToString();
                lblrrent.Text = historyReader["roomrent"].ToString();
                lbluptime.Text = historyReader["datetime2"].ToString();
                lblregistrationno.Text = historyReader["patientid"].ToString();
                // Last Part
                lblauthorisation.Text = historyReader["AUTHRIZATIONNO"].ToString();
                LBLstatus.Text = historyReader["PREAUTHSTATUS"].ToString();
                txtappamount.Text = historyReader["APPAMOUNT"].ToString();
                amountinwords.Text = historyReader["APPAMOUNTWORDS"].ToString();
                txtrrent.Text = historyReader["TPAROOMRENT"].ToString();
                txtdfee.Text = historyReader["TPADOCTORFEE"].ToString();
                txtothers.Text = historyReader["TPAOTHERS"].ToString();
                txtaremarks.Value = historyReader["REMARKS"].ToString();

                TPAhistoryDataTable = new DataTable();
                TPAhistoryDataTable = ObjPreAuthBAL.PreAuthHistoryData(refno);
                HistoryGridView.DataSource = TPAhistoryDataTable;
                HistoryGridView.DataBind();
                FillReportGridView();
            }
        }
        finally
        {
            if (TPAhistoryDataTable != null)
            {
                TPAhistoryDataTable.Dispose();
            }
            if (patDt != null)
            {
                patDt.Dispose();
            }
            ObjPreAuthBAL = null;
        }
    }
    #endregion
}
