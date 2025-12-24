using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using System.Runtime;
using System.Reflection;
using PDFCreatorPilot3Lib;
using stdole;
using System.IO;
using System.Web.UI.HtmlControls;

public partial class PPN_Hospital_UI_HospitalHistoryView : System.Web.UI.Page
{
    #region PRIVATE FIELSD
    PreAuthBAL ObjPreAuthBAL = null;
    HelperBAL ObjHelperBAL = null;
	UnZipFile objUnZipFile = new UnZipFile(); // Added by Karthi download / upload on  23-04-2014
    DownloadBAL fBAL = new DownloadBAL(); //added by Karthick on 15-12-2014 - file upload download
    //Added by Karthick Hiding error log from user on 16/03/2016
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    string decrefno = null;
    string dechistoryid = null;
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        ObjHelperBAL = new HelperBAL();
        try
        {
            if (Session["userid"] == null || Session["AuthToken"] == null || Request.Cookies["AuthToken"] == null)
            {
                Response.Redirect(logoutUrlSession);
            }
            else if (Session["AuthToken"] != null && Request.Cookies["AuthToken"] != null && !Session["AuthToken"].ToString().Equals(Request.Cookies["AuthToken"].Value))
            {
                Response.Redirect(logoutUrlSession);
            }
            else if (!objUserBAL.isPageExits(Session["entitytype"].ToString(), Session["userrole"].ToString(), System.IO.Path.GetFileName(Request.Path)))
            {
                Response.Redirect(logoutUrl);
            }
            else
            {
                if (Request.QueryString["refno"] != null)
                {
                    decrefno = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"]);
                }
                if (Request.QueryString["historyid"] != null)
                {
                    dechistoryid = QueryStringModule.DecryptParam("historyid", Request.QueryString["historyid"]);
                } 
                Session["msg"] = "";
                if (!IsPostBack)
                {
                    if (decrefno != null)
                    {
                        ManageControlVisible();
                        string refno = decrefno.ToString();
                        if ((refno.Length > 3) && (refno.Length < 25))
                        {
                            if (ObjHelperBAL.CheckBlackList(refno))
                            {
                                Session["msg"] = "Invalid Ref No.";
                                Server.Transfer("HospitalPreauthInbox.aspx", false);
                            }
                            else
                            {
                                display();
                            }
                        }
                        else
                        {
                            Session["msg"] = "Invalid Ref No.";
                            Server.Transfer("HospitalPreauthInbox.aspx", false);
                        }
                    }
                    else
                    {
                        Session["msg"] = "Invalid Ref No.";
                        Server.Transfer("HospitalPreauthInbox.aspx", false);
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    protected void LBApprovalLetter_Click(object sender, EventArgs e)
    {
        string historyId = dechistoryid;//((LinkButton)sender).CommandArgument;
        string refno = Convert.ToString(decrefno);
        ObjPreAuthBAL = new PreAuthBAL();
        ObjHelperBAL = new HelperBAL();

        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjPreAuthBAL.ViewLBApprovalLetter(refno, historyId);
            DataRow rdr = null;

            if (dt.Rows.Count > 0)
            {
                rdr = dt.Rows[0];
                string tpacode = rdr["TPACODE"].ToString().Trim();
                string tparesponse = rdr["TPARESPONSE"].ToString().Trim();
                if (tparesponse == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('TPA has not responded yet !!')", true);
                }
                else
                {
                    string TPAResponseLetter = ObjHelperBAL.GetApprovalForm(tpacode, tparesponse);
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.open('" + TPAResponseLetter + "?refno=" + refno + "&historyid=" + historyId + "','Form','menubar=1,scrollbars=1,resizable=1,height=800,width=900');", true);
                }
            }
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("LBApprovalLetter_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("LBApprovalLetter_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            if (ObjPreAuthBAL != null)
            {
                ObjPreAuthBAL = null;
            }
            if (ObjHelperBAL != null)
            {
                ObjHelperBAL = null;
            }
        }
    }

    protected void HistoryGridView_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.DataItem != null)
            {
                HyperLink refhid = (HyperLink)e.Row.Cells[0].Controls[0];
                string refno = decrefno.ToString();
                //HospitalHistoryView.aspx?refno={1}&amp;historyid={0}
                refhid.NavigateUrl = "HospitalHistoryView.aspx?refno=" + refno + "&historyid=" + refhid.Text.Trim();
                refhid.NavigateUrl = QueryStringModule.Encrypt(refhid.NavigateUrl);

                string buff = (string)DataBinder.Eval(e.Row.DataItem, "HISTORYID");
                ((LinkButton)e.Row.FindControl("LBApprovalLetter")).CommandArgument = buff;
            }
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("HistoryGridView_RowDataBound ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("HistoryGridView_RowDataBound ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    protected void GridViewShowUploadedFiles_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            Download_Click();
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("GridViewShowUploadedFiles_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("GridViewShowUploadedFiles_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    protected void GridUploadVedio_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            Downloadvedios_Click();
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("GridUploadVedio_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("GridUploadVedio_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

   protected void lnkCancelfile_Click(object sender, EventArgs e)
    {
        try
        {
            string filename = lnkCancelfile.Text.Trim();
            Download_CancelFile_Click(filename);
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("lnkCancelfile_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("lnkCancelfile_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }
    #endregion

    #region PRIVATE METHODS

    protected void Download_Click()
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
                //HttpContext.Current.ApplicationInstance.CompleteRequest();
            }
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.alert('This file does not exist. !!');", true);
        }
    }

    protected void Downloadvedios_Click()
    {
        byte[] returnFile = fBAL.downloadFiles("PREAUTH", GridUploadVedio.SelectedRow.Cells[0].Text);   //added by Karthick on 15-12-2014 - file upload download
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
                Response.AddHeader("Content-Disposition", "attachment; filename=" + GridUploadVedio.SelectedRow.Cells[0].Text);
                Response.AddHeader("Content-Length", returnFile.Length.ToString());
                Response.ContentType = "application/octet-stream";
                Response.BinaryWrite(returnFile);
                Response.End();
            }
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.alert('This file does not exist. !!');", true);
        }
    }

    public void display()
    {
        DataTable dt = null;
        DataTable dt2 = null;
		DataTable dtpackage = null;
        ObjHelperBAL = new HelperBAL();
        ObjPreAuthBAL = new PreAuthBAL();
        try
        {
            CBLIllnessReasons.Items.AddRange(ObjHelperBAL.GetPresentIllnessCause());
            CBLAnesthesiaType.Items.AddRange(ObjHelperBAL.GetTypeofAnesthesia());
            string refno = Convert.ToString(decrefno);
            string historyid = Convert.ToString(dechistoryid);
            string userId = Convert.ToString(Session["userid"]);

            dt = new DataTable();
            dt = ObjPreAuthBAL.PreAuthHistoryDisplay(refno, historyid);
            if (dt.Rows.Count > 0)
            {
                DataRow drpatientinfo = dt.Rows[0];
                LBLHistoryId.Text = historyid.ToString();
                HyperLinkRefNo.Text = refno.ToString();
                HyperLinkRefNo.NavigateUrl = "HospitalTPAResponse.aspx?refno=" + refno + "";
                HyperLinkRefNo.NavigateUrl = QueryStringModule.Encrypt(HyperLinkRefNo.NavigateUrl);

                LBLIPNo.Text = drpatientinfo["IP_OPNO"].ToString();
                lblpname.Text = drpatientinfo["pr_name"].ToString();
                lblage.Text = drpatientinfo["pr_age"].ToString();
                lblsex.Text = drpatientinfo["pr_sex"].ToString();
                lblcorporate.Text = drpatientinfo["pr_corp"].ToString();
                lblcid.Text = drpatientinfo["pr_corpid"].ToString();
                lbltpa.Text = drpatientinfo["pr_tpa"].ToString();
                lbltpaid.Text = drpatientinfo["pr_tpaid"].ToString();
                lblpolno.Text = drpatientinfo["pr_polno"].ToString();
                lblpoltype.Text = drpatientinfo["pr_poltype"].ToString();
                lbladdr.Text = drpatientinfo["pr_add"].ToString();
                lblmobile.Text = drpatientinfo["pr_mobile"].ToString();
                lblmail.Text = drpatientinfo["pr_mailid"].ToString();
                lblempname.Text = drpatientinfo["EMPLOYEENAME"].ToString();
                //lblrelation.Text = drpatientinfo["RELATION"].ToString();
                //lblpreqno.Text = drpatientinfo["REFNO"].ToString();
                string[] Relation = drpatientinfo["RELATION"].ToString().Split('|');
                if (Relation.Length == 2)
                {
                    lblrelation.Text = Relation[1];
                }
                else
                {
                    lblrelation.Text = drpatientinfo["RELATION"].ToString(); ;
                }

                //Added by Nithya on 21/11/2014 - enrolment type
                lblEnrolmentType.Text = !String.IsNullOrEmpty(drpatientinfo["EnrolmentType"].ToString()) ? drpatientinfo["EnrolementTypeDescDisp"].ToString() : "None";
                //Added by Nithya on 10/01/2018 - Aadhaar Seeding
                lblAadhaarSeeding.Text = drpatientinfo["AADHAARSEEDING"].ToString() == "Y" ? "Yes" : "No";
                hidAadhaarSeeding.Value = Convert.ToString(drpatientinfo["AADHAARSEEDING"]).Trim();

                //Added by Karthick Aadhar Card No on 19/01/2015
                //LblAadharCardNo.Text = drpatientinfo["AADHAR_CARD_NO"].ToString();
                string entitycodeY = drpatientinfo["TPACODE"].ToString();
                if (ObjHelperBAL.GetYeshswiniTPACode(entitycodeY) || Session["userrole"].ToString().ToLower().Equals("preauthorizer"))
                {
                    lblApprovedBy.Visible = false;
                    lblapproved.Visible = false;
                }
                if (drpatientinfo["PR_INSCOMP"].ToString().Length > 3)
                {
                    LblInscompname.Text = GetIncompName(drpatientinfo["PR_INSCOMP"].ToString());
                }

                #region....NEW FIELDS ADDED FOR SKDRDP

                LblFamilyType.Text = drpatientinfo["FAMILYTYPE"].ToString();
                LblFamilyCardType.Text = drpatientinfo["FAMILYCARDTYPE"].ToString();
                LblVillage.Text = drpatientinfo["VILLAGE"].ToString();
                LblDistrict.Text = drpatientinfo["DISTRICT"].ToString();
                LblPayerZone.Text = drpatientinfo["TPAZONE"].ToString();
                LblPulse.Text = drpatientinfo["PULSE"].ToString();
                LblCNS.Text = drpatientinfo["CNS"].ToString();
                lblEpilepsy.Text = drpatientinfo["EPILEPSY"].ToString();
                LblCancer.Text = drpatientinfo["CANCER"].ToString();

                lblsmoking.Text = drpatientinfo["SMOKING"].ToString();
                lblarthiritis.Text = drpatientinfo["ARTHRITIS"].ToString();
                LblCongDisease.Text = drpatientinfo["CONGENT_DISEASE"].ToString();
                LblConsagMarriage.Text = drpatientinfo["CONSANG_MARRIAGE"].ToString();
                lbldutydoctor.Text = drpatientinfo["DUTYDOC_CHARGES"].ToString();
                lblnursingcharges.Text = drpatientinfo["NURSE_CHARGES"].ToString();
                lblicucharges.Text = drpatientinfo["ICU_CHARGES"].ToString();
                LblSurgeonCharges.Text = drpatientinfo["SURGEON_CHARGES"].ToString();
                LblAsstSurgeon.Text = drpatientinfo["ASSTSURGEON_CHARGES"].ToString();
                LblAnesthesia.Text = drpatientinfo["ANESTHESIA_CHARGES"].ToString();
                LblImplantCharges.Text = drpatientinfo["IMPLANT_CHARGES"].ToString();
                LblConsumables.Text = drpatientinfo["CONSUMABLES_CHARGES"].ToString();
                lblDiet.Text = drpatientinfo["DIET_CHARGES"].ToString();
                LblBedsidecharges.Text = drpatientinfo["BEDSIDE_CHARGES"].ToString();


                LblmedicineCAP.Text = drpatientinfo["MEDICINE_CAP"].ToString();
                LblInvestigationCAP.Text = drpatientinfo["INVESTIGATION_CAP"].ToString();
                LblsurgeonCAP.Text = drpatientinfo["SURGEON_CAP"].ToString();
                LblAsstSurgeonCAP.Text = drpatientinfo["ASSTSURGEON_CAP"].ToString();
                LblAnesthesiaCAP.Text = drpatientinfo["ANESTHESIA_CAP"].ToString();
                LblOTCAP.Text = drpatientinfo["OT_CAP"].ToString();
                //lbldoctorsfee.Text = drpatientinfo["DOCTORFEE"].ToString();//chk
                lblDurationCAP.Text = drpatientinfo["DUR_STAY_CAP"].ToString();
                lblOTPackageCAP.Text = drpatientinfo["OT_PACKAGECAP"].ToString();
                LblCopayment.Text = drpatientinfo["COPAYMENT"].ToString();
                lblCopayType.Text = drpatientinfo["COPAYMENT_TYPE"].ToString();
                lblCopayPercent.Text = drpatientinfo["COPAYMENT_PERC"].ToString();
                LblAbsValue.Text = drpatientinfo["COPAYMENT_AMT"].ToString();
                lblCoPayRemarks.Text = drpatientinfo["COPAYMENT_REMARKS"].ToString();
                string pkgrate = "";
                if (drpatientinfo["PACKAGE_PRO"].ToString().Length > 2)
                {
                    pkgrate += drpatientinfo["PACKAGE_PRO"].ToString() + " : " + drpatientinfo["PACKAGE_RATE"].ToString() + " : " + drpatientinfo["PACKAGE_PRO_NOOFSTAY"].ToString() + " : " + drpatientinfo["PACKAGE_PRO_SUB_TOTAL"].ToString();
                    TxtPackage.Text = drpatientinfo["PACKAGE_PRO"].ToString();
                    TxtSelrate.Text = drpatientinfo["PACKAGE_RATE"].ToString();
                    txtPackage_Count.Text = drpatientinfo["PACKAGE_PRO_NOOFSTAY"].ToString();
                    lblPackage_SubTotal.Text = drpatientinfo["PACKAGE_PRO_SUB_TOTAL"].ToString();
                }
                if (drpatientinfo["PACKAGE_PROC2"].ToString().Length > 2)
                {
                    pkgrate += "<br />" + drpatientinfo["PACKAGE_PROC2"].ToString() + " : " + drpatientinfo["PACKAGE_RATE2"].ToString() + " : " + drpatientinfo["PACKAGE_PROC2_NOOFSTAY"].ToString() + " : " + drpatientinfo["PACKAGE_PROC2_SUB_TOTAL"].ToString(); ;

                    TR_Package2.Visible = true;
                    TxtPackage1.Text = drpatientinfo["PACKAGE_PROC2"].ToString();
                    TxtSelrate1.Text = drpatientinfo["PACKAGE_RATE2"].ToString();
                    txtPackage1_Count.Text = drpatientinfo["PACKAGE_PROC2_NOOFSTAY"].ToString();
                    lblPackage1_SubTotal.Text = drpatientinfo["PACKAGE_PROC2_SUB_TOTAL"].ToString();
                }
                if (drpatientinfo["PACKAGE_PROC3"].ToString().Length > 2)
                {
                    pkgrate += "<br />" + drpatientinfo["PACKAGE_PROC3"].ToString() + " : " + drpatientinfo["PACKAGE_RATE3"].ToString() + " : " + drpatientinfo["PACKAGE_PROC3_NOOFSTAY"].ToString() + " : " + drpatientinfo["PACKAGE_PROC3_SUB_TOTAL"].ToString(); ;
                    TR_Package3.Visible = true;
                    TxtPackage2.Text = drpatientinfo["PACKAGE_PROC3"].ToString();
                    TxtSelrate2.Text = drpatientinfo["PACKAGE_RATE3"].ToString();
                    txtPackage2_Count.Text = drpatientinfo["PACKAGE_PROC3_NOOFSTAY"].ToString();
                    lblPackage2_SubTotal.Text = drpatientinfo["PACKAGE_PROC3_SUB_TOTAL"].ToString();
                }
                if (drpatientinfo["PACKAGE_PROC4"].ToString().Length > 2)
                {
                    pkgrate += "<br />" + drpatientinfo["PACKAGE_PROC4"].ToString() + " : " + drpatientinfo["PACKAGE_RATE4"].ToString() + " : " + drpatientinfo["PACKAGE_PROC4_NOOFSTAY"].ToString() + " : " + drpatientinfo["PACKAGE_PROC4_SUB_TOTAL"].ToString(); ;
                    TR_Package4.Visible = true;
                    TxtPackage3.Text = drpatientinfo["PACKAGE_PROC4"].ToString();
                    TxtSelrate3.Text = drpatientinfo["PACKAGE_RATE4"].ToString();
                    txtPackage3_Count.Text = drpatientinfo["PACKAGE_PROC4_NOOFSTAY"].ToString();
                    lblPackage3_SubTotal.Text = drpatientinfo["PACKAGE_PROC4_SUB_TOTAL"].ToString();
                }
                if (drpatientinfo["PACKAGE_PROC5"].ToString().Length > 2)
                {
                    pkgrate += "<br />" + drpatientinfo["PACKAGE_PROC5"].ToString() + " : " + drpatientinfo["PACKAGE_RATE5"].ToString() + " : " + drpatientinfo["PACKAGE_PROC5_NOOFSTAY"].ToString() + " : " + drpatientinfo["PACKAGE_PROC5_SUB_TOTAL"].ToString(); ;
                    TR_Package5.Visible = true;
                    TxtPackage4.Text = drpatientinfo["PACKAGE_PROC5"].ToString();
                    TxtSelrate4.Text = drpatientinfo["PACKAGE_RATE5"].ToString();
                    txtPackage4_Count.Text = drpatientinfo["PACKAGE_PROC5_NOOFSTAY"].ToString();
                    lblPackage4_SubTotal.Text = drpatientinfo["PACKAGE_PROC5_SUB_TOTAL"].ToString();
                }

                lblPackageRate.Text = pkgrate;

                string[] tpoanesthesia = drpatientinfo["TYPEOFANESTHESIA"].ToString().Split('|');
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

                string[] preillnessdueto = drpatientinfo["PRESENTILLNESSDUETO"].ToString().Split('|');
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

                #endregion

                //Second Part

                lblaail.Text = drpatientinfo["ADAILMENT"].ToString();
                lbldurpail.Text = drpatientinfo["DURADALIMENT"].ToString();
                lblehpail.Text = drpatientinfo["EARHISOFAILMENT"].ToString();
                lblrcf.Text = drpatientinfo["RELAVENTCLINFIND"].ToString();
                lblpay.Text = drpatientinfo["ANYPREDIS"].ToString();
                lblbp.Text = drpatientinfo["BP"].ToString();
                lblcsv.Text = drpatientinfo["CSV"].ToString();
                lblrs.Text = drpatientinfo["RS"].ToString();
                lblpa.Text = drpatientinfo["PA"].ToString();
                lblprodiag.Text = drpatientinfo["PDIAGNOSIS1"].ToString();
                lblicd.Text = drpatientinfo["ICD1"].ToString();
                lblInvest.Text = drpatientinfo["INVESTIGATION"].ToString();
                lblcpt.Text = drpatientinfo["CPTCODE1"].ToString();
                lbldiabet.Text = drpatientinfo["DIABETICS"].ToString();
                lblhyper.Text = drpatientinfo["HYPERTENSION"].ToString();
                lblheart.Text = drpatientinfo["HEARTDISEASE"].ToString();
                lblastama.Text = drpatientinfo["ASTHMA"].ToString();
                lblstd.Text = drpatientinfo["STD"].ToString();
                lblregistrationno.Text = drpatientinfo["PATIENTID"].ToString();

                if (drpatientinfo["PDIAGNOSIS2"].ToString().Length < 1)
                {
                    TRProviDiag2.Visible = false;
                }
                else
                {
                    LBLPDIAGNOSIS2.Text = drpatientinfo["PDIAGNOSIS2"].ToString();
                    LBLICD2.Text = drpatientinfo["ICD2"].ToString();
                }
                if (drpatientinfo["PDIAGNOSIS3"].ToString().Length < 1)
                {
                    TRProviDiag3.Visible = false;
                }
                else
                {
                    LBLPDIAGNOSIS3.Text = drpatientinfo["PDIAGNOSIS3"].ToString();
                    LBLICD3.Text = drpatientinfo["ICD3"].ToString();
                }
                if (drpatientinfo["PDIAGNOSIS4"].ToString().Length < 1)
                {
                    TRProviDiag4.Visible = false;
                }
                else
                {
                    LBLPDIAGNOSIS4.Text = drpatientinfo["PDIAGNOSIS4"].ToString();
                    LBLICD4.Text = drpatientinfo["ICD4"].ToString();
                }
                if (drpatientinfo["PDIAGNOSIS5"].ToString().Length < 1)
                {
                    TRProviDiag5.Visible = false;
                }
                else
                {
                    LBLPDIAGNOSIS5.Text = drpatientinfo["PDIAGNOSIS5"].ToString();
                    LBLICD5.Text = drpatientinfo["ICD5"].ToString();
                }

                //Proposed Line of Treatement
                if (drpatientinfo["INTENSIVECARE"].ToString().Length < 1)
                {
                    TRPLT2.Visible = false;
                }
                else
                {
                    LBLINTENSIVECARE.Text = drpatientinfo["INTENSIVECARE"].ToString();
                    LBLCPTCODE2.Text = drpatientinfo["CPTCODE2"].ToString();
                }

                if (drpatientinfo["MEDICALMANGEMENT"].ToString().Length < 1)
                {
                    TRPLT3.Visible = false;
                }
                else
                {
                    LBLMEDICALMANGEMENT.Text = drpatientinfo["MEDICALMANGEMENT"].ToString();
                    LBLCPTCODE3.Text = drpatientinfo["CPTCODE3"].ToString();
                }
                if (drpatientinfo["SURGICALMANAGEMENT"].ToString().Length < 1)
                {
                    TRPLT4.Visible = false;
                }
                else
                {
                    LBLSURGICALMANAGEMENT.Text = drpatientinfo["SURGICALMANAGEMENT"].ToString();
                    LBLCPTCODE4.Text = drpatientinfo["CPTCODE4"].ToString();
                }
                if (drpatientinfo["PROPOSEDOTHERS"].ToString().Length < 1)
                {
                    TRPLT5.Visible = false;
                }
                else
                {
                    LBLPROPOSEDOTHERS.Text = drpatientinfo["PROPOSEDOTHERS"].ToString();
                    LBLCPTCODE5.Text = drpatientinfo["CPTCODE5"].ToString();
                }



                lblcopd.Text = drpatientinfo["copd"].ToString();
                FIRLBL.Text = drpatientinfo["FIR"].ToString();
                AlcoholLBL.Text = drpatientinfo["ALCOHOL_DRUGS"].ToString();
                CauseOfInjuryLBL.Text = drpatientinfo["CAUSEOFINJURY"].ToString();
                DateOfAccidentLBL.Text = drpatientinfo["DATEOFINJURY"].ToString();

                //Maternity
                if (drpatientinfo["pr_sex"].ToString().ToLower() == "male")
                {
                    TABLEMaternity.Visible = false;
                }
                else
                {
                    if ((drpatientinfo["G"].ToString().Length < 1) && (drpatientinfo["P"].ToString().Length < 1) && (drpatientinfo["L"].ToString().Length < 1) && (drpatientinfo["A"].ToString().Length < 1) && (drpatientinfo["LMP"].ToString().Length < 1) && (drpatientinfo["EDD"].ToString().Length < 1) && (drpatientinfo["EXPECTED"].ToString().Length < 1))
                    {
                        TABLEMaternity.Visible = false;
                    }
                    else
                    {
                        LBLG.Text = drpatientinfo["G"].ToString();
                        LBLP.Text = drpatientinfo["P"].ToString();
                        LBLL.Text = drpatientinfo["L"].ToString();
                        LBLA.Text = drpatientinfo["A"].ToString();
                        LBLLMP.Text = drpatientinfo["LMP"].ToString();
                        LBLEDD.Text = drpatientinfo["EDD"].ToString();
                        LBLExpected.Text = drpatientinfo["EXPECTED"].ToString();
                    }
                }

                lbladate.Text = drpatientinfo["adate"].ToString();
                lblddate.Text = drpatientinfo["ddate"].ToString();
                lblFollowupDate.Text = drpatientinfo["followupdate"].ToString();
                lbldurstay.Text = drpatientinfo["durstay"].ToString();
                lblrtype.Text = drpatientinfo["roomtype"].ToString();
                lblmedicine.Text = drpatientinfo["medicine"].ToString();
                lblexpen.Text = drpatientinfo["serexpencies"].ToString();
                lbldoctor.Text = drpatientinfo["treatdoctor"].ToString();
                lblDocDesign.Text = drpatientinfo["treatdoctor_design"].ToString();
                lbldphone.Text = drpatientinfo["docphnno"].ToString();
                lbldoctor2.Text = drpatientinfo["treatdoctor2"].ToString();
                lblDocDesign2.Text = drpatientinfo["treatdoctor_design2"].ToString();
                lblregistrationno2.Text = drpatientinfo["DOCREGNO2"].ToString();
                lbldphone2.Text = drpatientinfo["docphnno2"].ToString();
                lbldoctor3.Text = drpatientinfo["treatdoctor3"].ToString();
                lblDocDesign3.Text = drpatientinfo["treatdoctor_design3"].ToString();
                lblregistrationno3.Text = drpatientinfo["DOCREGNO3"].ToString();
                lbldphone3.Text = drpatientinfo["docphnno3"].ToString();
                lbldfee.Text = drpatientinfo["DOCFEES"].ToString();
                lblicharge.Text = drpatientinfo["invcharges"].ToString();
                lbltcost.Text = drpatientinfo["treatmentcost"].ToString();
                lblcinwords.Text = drpatientinfo["TCInwords"].ToString();
                lblrqsttype.Text = drpatientinfo["hosprequest"].ToString();
                lblothers.Text = drpatientinfo["preothers"].ToString();
                lblcasheet.Text = drpatientinfo["casesheet"].ToString();
                lblrrent.Text = drpatientinfo["ROOMRENT"].ToString();
                lblhosinfoothers.Text = drpatientinfo["others"].ToString();
                //lblPackageRate.Text = drpatientinfo["PACKAGE_PRO"].ToString() + " : " + drpatientinfo["PACKAGE_RATE"].ToString();
                lblImplantName.Text = drpatientinfo["IMPLANTNAME"].ToString();

                //T.P.A Details   
                //if (dr.HasRows)
                // {
                lblsubmittime.Text = drpatientinfo["datetime2"].ToString();
                lblauthtime.Text = drpatientinfo["AUTHORIZEDTIME1"].ToString();
                //lblreqtypeh.Text = drpatientinfo["requesttype"].ToString();
                lblapproovedamt.Text = drpatientinfo["APPAMOUNT"].ToString();
                lblroomrent.Text = drpatientinfo["TPAROOMrent"].ToString();
                lblotherstp.Text = drpatientinfo["tpaothers"].ToString();
                lbltpaapproved.Text = drpatientinfo["tparesponse"].ToString();
                lblremarks.Text = drpatientinfo["REMARKS"].ToString();
                lblauthorisation.Text = drpatientinfo["AUTHRIZATIONNO"].ToString();
                LblClaimno.Text = drpatientinfo["CLAIMNO"].ToString();
                Lblfileno.Text = drpatientinfo["TPA_FILENO"].ToString();
                lblamtinwords.Text = drpatientinfo["APPAMOUNTWORDS"].ToString();
                lbldoctorsfee.Text = drpatientinfo["TPAdoctorfee"].ToString();
                lblapproved.Text = drpatientinfo["APPROVEDBY"].ToString();
                LblICUCap.Text = drpatientinfo["ICUCAP"].ToString();
                if ((drpatientinfo["pr_tpa"].ToString().Contains("CGHS")) || (drpatientinfo["pr_tpa"].ToString().Contains("ECHS")))
                {
                    TRCGHS1.Visible = true;
                    LblTokenValid.Text = drpatientinfo["TOKEN_VAL"].ToString();
                }
                else
                {
                    TRCGHS1.Visible = false;
                }

				//Added on 8/8/13 by Raj Sharma : Commettee Aprroval Amount for High end
                string cmtApr = string.Empty;
                
                cmtApr = ObjPreAuthBAL.getCommeteeApprvd(refno, entitycodeY);
                if (cmtApr.Length > 0)
                {
                    lblCmtAprAmt.Visible = true;
                    lblCmmtApprAmnt.Visible = true;
                    lblCmmtApprAmnt.Text = drpatientinfo["COMMTAPPAMOUNT"].ToString();
                }
                else
                {
                    lblCmtAprAmt.Visible = false;
                    lblCmmtApprAmnt.Visible = false;
                }
                //End
                //--------------------------Preauth Draft Info---------------------------
                LblMemberDOB.Text = drpatientinfo["DATE_OF_BIRTH"].ToString();
                LblMaritalStatus.Text = drpatientinfo["MARITAL_STATUS"].ToString();
                if (drpatientinfo["IS_CHILD"].ToString().Equals("0") || drpatientinfo["IS_CHILD"].ToString().Equals("False"))
                    LblIsChild.Text = "No";
                else
                    LblIsChild.Text = "Yes";
                LblDateOfNWH.Text = drpatientinfo["DATE_REPORTING_NWH"].ToString();

                /*LblReferalDate.Text = drpatientinfo["DATE_OF_REFERAL"].ToString();
                LblReferalId.Text = drpatientinfo["REFERAL_ID"].ToString();
                LblReferalType.Text = drpatientinfo["REFERAL_TYPE"].ToString();
                LblReferalRemark.Text = drpatientinfo["REFERRER_REMARKS"].ToString();*/
                
                //Added By Nithya on 22-04-2014 : Health Camp
                PreauthDraftBAL objPreauthDraftBAL = new PreauthDraftBAL();
                DataTable HCdt = new DataTable();
                string entitycode = Convert.ToString(Session["entitycode"]);
                HCdt = objPreauthDraftBAL.FillDraftDetails(refno, entitycode);
                if (HCdt.Rows.Count > 0)
                {
                    DataRow drow = HCdt.Rows[0];
                    if (!drpatientinfo["REFERAL_TYPE"].ToString().Equals("Select Referrer Type"))
                        LblReferalType.Text = Convert.ToString(drow["REFERAL_TYPE"]);
                    LblReferalDate.Text = Convert.ToString(drow["DATE_OF_REFERAL1"]);
                    LblReferalId.Text = Convert.ToString(drow["REFERAL_ID"]);
                    LblReferalRemark.Text = Convert.ToString(drow["REFERRER_REMARKS"]);
                    lblAttendeeName.Text = Convert.ToString(drow["ATTENDEENAME"]);
                    lblReferredPatientVillage.Text = Convert.ToString(drow["ATTENDEEVILAGE"]);
                    lblReferredHospital.Text = Convert.ToString(drow["ATTENDEEHOSP"]);
                }
                //End

                LblTreatmentType.Text = drpatientinfo["TREATMENT_TYPE"].ToString();
                LblTemperature.Text = drpatientinfo["TEMPERATURE"].ToString();
                LblExpDateOfSurgery.Text = drpatientinfo["EXPECTED_DATE_SURGERY1"].ToString();
                LblConstDrRemark.Text = drpatientinfo["COUNSELING_DOCTOR_REMARKS"].ToString();

                lblIcuDuration.Text = drpatientinfo["DURATION_STAY_ICU"].ToString();
                lblRoomDuration.Text = drpatientinfo["DURATION_STAY_ROOM"].ToString();
                if (lblrqsttype.Text.Equals("CANCEL"))
                {
                    if (drpatientinfo["CANCELLATIONTYPE"].ToString().Length > 3)
                    {
                        td_CancellationType.Visible = true;
                        LblCancellationType.Visible = true;
                        LblCancellationType.Text = drpatientinfo["CANCELLATIONTYPE"].ToString();
                    }
                    if (drpatientinfo["HospCancelFile"].ToString().Length > 3)
                    {
                        td_lblcanelhead.Visible = true;
                        lnkCancelfile.Text = drpatientinfo["HospCancelFile"].ToString();
                    }
                }
                //-----------------------------------------------------------------------
                ///=======Get the data from history table

                dt2 = new DataTable();
                dt2 = ObjPreAuthBAL.PreAuthHistoryData(refno);
                HistoryGridView.DataSource = dt2;
                HistoryGridView.DataBind();
                FillHistoryGridView();
            }
            else
            {
                Session["msg"] = "Invalid Ref No.";
                Server.Transfer("HospitalPreauthInbox.aspx", false);
            }
        }
        finally
        {
            if (dt != null)
                dt.Dispose();
            if (dt2 != null)
                dt2.Dispose();
            ObjPreAuthBAL = null;
            ObjHelperBAL = null;
        }
    }

    private string GetApprovalForm(string refNo)
    {
        string TPACode = "";
        ObjPreAuthBAL = new PreAuthBAL();
        string refno = Convert.ToString(decrefno);
        try
        {
            TPACode = ObjPreAuthBAL.GetApprovalForm(refno);
        }
        finally
        {
            ObjPreAuthBAL = null;
        }
        switch (TPACode)
        {
            case "TTKBNG":
            case "TTKCHE":
            case "TTK001":
                return "AuthorizationLetter_ttk.aspx";

            case "RAKSHA":
                return "AuthorizationLetter_Raksha.aspx";

            case "MEDSAVE":
                return "AuthorizationLetter_Medsave.aspx";

            case "GENINS":
                return "AuthorizationLetter_genins.aspx";

            case "BAJAJALLIANZ":
                return "AuthorizationLetter_BajajAllianj.aspx";

            case "MEDIBNG":
                return "AuthorizationLetter_Mediassist.aspx";
            case "UHCTPA":
                return "AuthorizationLetter_UHC.aspx";
                break;
            case "DHS":
                return "AuthorizationLetter_DHS.aspx";
                break;
            case "FHP001":
                return "AuthorizationLetter_FHPL.aspx";
                break;
            case "CGHS01":
                return "AuthLetter_CGHS.aspx";
                break;
            case "EMTS01":
                return "AuthLetter_emsl.aspx";
                break;
            case "VIPL01":
                return "AuthLetter_vipul.aspx";
                break;
            default:
                return "AuthorizationLetter.aspx";
        }
    }

    protected void FillHistoryGridView()
    {
        DataTable gridDt = new DataTable();
        gridDt.Columns.Add("uploadedfiles");
        gridDt.Columns.Add("remarks");
        string refno = Convert.ToString(decrefno);
        string historyid = Convert.ToString(dechistoryid);

        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjPreAuthBAL.FillHistoryGridView1(refno, historyid);
            if (dt.Rows.Count > 0)
            {
                DataRow Odr = dt.Rows[0];
                string[] FileUpload = new string[20];
                string[] remarksArr = new string[20];
                for (int i = 1; i < 21; i++)
                {
                    string buff = Odr[i].ToString();
                    int last = buff.LastIndexOf(@"\");
                    int length = buff.Length;
                    FileUpload[i - 1] = buff.Substring(last + 1, (length - last) - 1);
                }
                for (int i = 21; i <= 40; i++)
                {
                    remarksArr[i - 21] = Odr[i].ToString();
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
                FillVediosHistoryGridView(dt); //added by Nithya on 28/3/2014 - upload video files
            }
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
        }
    }

    protected void FillVediosHistoryGridView(DataTable dt)
    {
        DataTable gridDt = new DataTable();
        gridDt.Columns.Add("uploadedvediosfiles");
        gridDt.Columns.Add("remarks");
        string refno = Convert.ToString(decrefno);
        string historyid = Convert.ToString(dechistoryid);

        //DataTable dt = null;
        try
        {
            //dt = new DataTable();
            //dt = ObjPreAuthBAL.FillHistoryGridView1(refno, historyid); //commented by Nithya on 28/3/2014 - upload video files
            if (dt.Rows.Count > 0)
            {
                DataRow Odr = dt.Rows[0];
                string[] FileUpload = new string[5];
                string[] remarksArr = new string[5];
                int k = 0;
                int j = 0;
                for (int i = 41; i <= 45; i++)
                {
                    string buff = Odr[i].ToString();
                    int last = buff.LastIndexOf(@"\");
                    int length = buff.Length;
                    FileUpload[k] = buff.Substring(last + 1, (length - last) - 1);
                    k++;
                }
                for (int i = 46; i <= 50; i++)
                {
                    remarksArr[j] = Odr[i].ToString();
                    j++;
                }
                for (int i = 0; i < FileUpload.Length; i++)
                {
                    if (!((FileUpload[i] == null) || (FileUpload[i] == "")))
                    {
                        string[] tempArr =  { FileUpload[i], remarksArr[i] };
                        gridDt.LoadDataRow(tempArr, true);
                    }
                }
                GridUploadVedio.DataSource = gridDt;
                GridUploadVedio.DataBind();
            }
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
        }
    }

    private string GetIncompName(string inscompcode)
    {
        DataTable entityDT = null;
        NewEntityBAL ObjEntityBAL = new NewEntityBAL();
        string inscompname = "";
        try
        {
            if (Application["InsCompName"] == null)
            {
                Application["InsCompName"] = ObjEntityBAL.GetINSCompName();
            }
            entityDT = (DataTable)Application["InsCompName"];

            foreach (DataRow dr in entityDT.Rows)
            {
                if (dr[dr.Table.Columns[0]].ToString().Equals(inscompcode.Trim()))
                {
                    inscompname = dr[dr.Table.Columns[1]].ToString();
                    break;
                }
            }
        }
        finally
        {
            if (entityDT != null)
            {
                entityDT.Dispose();
            }
            ObjEntityBAL = null;
        }
        return inscompname;
    }

    private void ManageControlVisible()
    {
        TR_DutyDrChg.Visible = false;
        TD_ConsulrDrchgLbl.Visible = false;
        TD_ConsulrDrchgVal.Visible = false;
        TR_RoomChg.Visible = false;

        TR_medicineChg.Visible = false;
        TR_SurgeonChg.Visible = false;
        TR_AnethesiaChg.Visible = false;
        TR_ImplantName.Visible = false;

        TR_ConSumeChg.Visible = false;
        TR_BedSideChg.Visible = false;
        TD_CorporateLbl.Visible = false;
        TD_CorporateVal.Visible = false;

        TD_EmpidLbl.Visible = false;
        TD_EmpidVal.Visible = false;

    }
    
    private void Download_CancelFile_Click(string filename)
    {
        byte[] returnFile = fBAL.downloadFiles("PREAUTH", filename);   //added by Karthick on 15-12-2014 - file upload download        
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
                Response.AddHeader("Content-Disposition", "attachment; filename=" + filename);
                Response.AddHeader("Content-Length", returnFile.Length.ToString());
                Response.ContentType = "application/octet-stream";
                Response.BinaryWrite(returnFile);
                Response.End();
            }
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('This file does not exist in the Server!!');", true);
        }
    }    
#endregion

}
