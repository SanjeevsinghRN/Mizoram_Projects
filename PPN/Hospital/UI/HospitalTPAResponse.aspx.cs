using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using System.Runtime;
using System.Reflection;
using PDFCreatorPilot3Lib;
using stdole;
using System.IO;
//using com.healthsprint.hsint;
using System.Xml.Serialization;
using System.Configuration;
using System.Web.UI.HtmlControls;
using System.Threading;
using System.Globalization;
using RN.CLAIM_MODEL;

public partial class UI_Default : BasePage
{
    #region PRIVATE FIELSD
    PreAuthBAL ObjPreAuthBAL = null;
    HelperBAL ObjHealperBAL = null;
    WebFormMasterBAL objWebFormMasterBAL = null;
    LabelTextMasterBAL objLabelTextMasterBAL = null;
    MasterTypeBAL objMasterTypeBAL = null;
    int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);
    UnZipFile objUnZipFile = new UnZipFile(); // Modified by Karthi download / upload on  23-04-2014
    DownloadBAL fBAL = new DownloadBAL(); //added by Karthick on 15-12-2014 - file upload download
    //Added by Karthick Hiding error log from user on 16/03/2016
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    EmergencyPreauthDraftBAL objEmergencyPreauthDraftBAL = new EmergencyPreauthDraftBAL();
    string decrefno = null;
    int Uploadinmb = 0;
    int upload_filelength = Convert.ToInt32(ConfigurationManager.AppSettings["upload_filelength"]); // Added by karthi 04/05/2016
    TMS_Preauth_Model objTMS_Member = new TMS_Preauth_Model();
    Common_Model objModel_Common = new Common_Model();
    RN.CLAIM_COMMON.Common objCommon = new RN.CLAIM_COMMON.Common();
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        ObjHealperBAL = new HelperBAL();
        ViewState["upload_size"] = UploadFileMaxSize.ToString();
        ViewState["upload_filelength"] = upload_filelength.ToString();
        Uploadinmb = ((UploadFileMaxSize / 1024) / 1024);
        try
        {
            if (Session["userid"] == null || Session["AuthToken"] == null || Request.Cookies["AuthToken"] == null)
            {
                //Response.Redirect(logoutUrlSession);
            }
            else if (Session["AuthToken"] != null && Request.Cookies["AuthToken"] != null && !Session["AuthToken"].ToString().Equals(Request.Cookies["AuthToken"].Value))
            {
               // Response.Redirect(logoutUrlSession);
            }
            else if (!objUserBAL.isPageExits(Session["entitytype"].ToString(), Session["userrole"].ToString(), System.IO.Path.GetFileName(Request.Path)))
            {
               // Response.Redirect(logoutUrl);
            }
            else
            {
                if (Request.QueryString["refno"] != null)
                {
                    decrefno = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"]);
                } 
                Session["msg"] = "";
                if (!IsPostBack)
                {
                    string userrole = Convert.ToString(Session["userRole"]);
                    if (userrole.Contains("PreAuthorizer") || userrole.Contains("Manager") || userrole.Contains("Claims"))
                    {                        
                    }
                    else
                    {
                        btnedit.Visible = false;
                        BtnCancel.Visible = false;
                    }
                    if (decrefno != null)
                    {
                        string refno = decrefno.ToString();
                        if ((refno.Length > 3) && (refno.Length < 25))
                        {
                            if (ObjHealperBAL.CheckBlackList(refno))
                            {
                                Session["msg"] = "Invalid Ref No.";
                                Server.Transfer("HospitalPreauthInbox.aspx", false);
                            }
                            else
                            {
                                display();
                                FillCancelDdl();
                            }
                            /*-------------------Claims Head Lock (CMCHISTN)----------------------------*/
                            string ID = "";
                            string locked = "";
                            PreAuthBAL objpreAuth = new PreAuthBAL();
                            DataTable dtref = new DataTable();
                            dtref = objpreAuth.RefNoExists(refno);
                            if (dtref.Rows.Count > 0)
                            {
                                ID = dtref.Rows[0]["REFNO"].ToString();
                                locked = dtref.Rows[0]["LOCKEDBY"].ToString();
                            }
                            if (ID.Length > 3)
                            {
                                BtnCancel.Visible = false;
                                btnedit.Visible = false;
                              
                                LblLockedBy.Text = " Case Withheld " ;
                                //if (userrole.Contains("PayerCoordinator"))
                                //{
                                //    btnCaseWithHeld.Visible = true;
                                //}
                            }
                            string CaseRefno = "";
                            DataTable dtCaseHist = new DataTable();
                            dtCaseHist = objpreAuth.CaseWithHeldExists(refno);
                            if (dtCaseHist.Rows.Count > 0)
                            {
                                CaseRefno = dtCaseHist.Rows[0]["REFNO"].ToString();
                            }
                            if (CaseRefno.Length > 3)
                            {
                                btnCaseWithHeld.Visible = true;
                            }
                            if (userrole.Contains("PayerCoordinator"))
                            {
                                btnCaseWithHeld.Visible = true;
                            }
                            else
                            {
                                btnCaseWithHeld.Visible = false;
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
                    ManageControlVisible();

                    td_ProcessedbyHead.Visible = false;
                    td_ProcessedbyValue.Visible = false;

                    try
                    {
                        
                        int govhosp = objEmergencyPreauthDraftBAL.checkgovhosp(Convert.ToString(Session["entitycode"]));
                        if (govhosp > 0)
                        {
                            GetHISPatientDetails(Convert.ToString(decrefno));
                        }
                        
                    }
                    catch (Exception ex)
                    { }
                }

                //Added by Nithya on 15/5/2015 - Freeze Buttons
                if (decrefno != null)
                {
                    freezeButtons(decrefno.ToString());
                }
            }
        }
        catch (ThreadAbortException ex)
        {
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
        finally
        {
            ObjHealperBAL = null;
        }
    }
    private void GetHISPatientDetails(string refno)
    {
        try
        {
            ObjPreAuthBAL = new PreAuthBAL();
            DataTable dt = ObjPreAuthBAL.GetHISPatientDetails(refno);            
            string hisfilename = ObjPreAuthBAL.GetHISfilename(refno);
            ViewState["refno"] = hisfilename;
            DataTable dt1 = ObjPreAuthBAL.HISINFOSUBMITTEDDATA(refno);
            if (!string.IsNullOrEmpty(hisfilename))
            {
                linkhisfile.Text = hisfilename;
                linkhisfile.Visible = true;
            }
            if (dt != null)
            {
                if (dt.Rows.Count > 0)
                {
                    trhispatientdetails.Visible = true;
                    trhispatientdetailsgrid.Visible = true;
                    grid_hispatientdetails.DataSource = dt;
                    grid_hispatientdetails.DataBind();
                }
            }
            if (dt1 != null)
            {
                if (dt1.Rows.Count > 0)
                {
                    trnmidetails.Visible = true;
                    trgridtrnmidetails.Visible = true;
                    gredhisnmi.DataSource = dt1;
                    gredhisnmi.DataBind();

                }
            }
        }
        catch (Exception ex)
        {
            appErr.Err_Log_Write("GetHISPatientDetails ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }

    }
    protected void lnkUploadFile_Command(object sender, CommandEventArgs e)
    {
        try
        {
            string filename = string.Empty;
            string cmd = e.CommandArgument.ToString();
            if (cmd == "Hisfile")
            {
                filename = linkhisfile.Text.Trim();
                Download_Click(filename);
            }
        }        
        catch (Exception ex)
        {           
            appErr.Err_Log_Write("lnkUploadFileImplants_Command ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team");
        }
    }
    private void freezeButtons(string freeze_refno)
    {
        if (freeze_refno.Length > 0)
        {
            string freeze_setting = string.Empty;
            string mastertypeEntitycode = "HSPRINT";
            string mastertypecode = "FZREF";
            objMasterTypeBAL = new MasterTypeBAL();
            DataTable dt = objMasterTypeBAL.GetMasterTypeData(mastertypecode, mastertypeEntitycode);
            if (dt.Rows.Count > 0)
            {
                freeze_setting = dt.Rows[0]["MASTER_DATA"].ToString(); //"h,eh,dh,3";

                string[] freeze = freeze_setting.Split(',');
                foreach (string s in freeze)
                {
                    if (freeze_refno.StartsWith(s))
                    {
                        btnedit.Visible = false;
                        BtnCancel.Visible = false;
                        return;
                    }
                }
            }
        }
    }

    protected void btnedit_Click(object sender, EventArgs e)
    {
        try
        {
            string qs = Convert.ToString(decrefno);
            if (qs.Contains("T") == true)
            {
                string passurl = QueryStringModule.Encrypt("../../../CGHS/TAPreAuthReqY.aspx?refno=" + qs + "&reqtype=rerequest");
                Response.Redirect(passurl, false);
            }
            else
            {
                string passurl = QueryStringModule.Encrypt("../../../CGHS/PreAuthReqY.aspx?refno=" + qs + "&reqtype=rerequest");
                //Response.Redirect(passurl, false);
                string script = "window.open('"+passurl+"', '_blank');";
                // Register the script to be executed when the page loads
                ClientScript.RegisterStartupScript(this.GetType(), "OpenNewTab", script, true);
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("btnedit_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("btnedit_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    protected void Button1_ServerClick1(object sender, EventArgs e)
    {
        try
        {
            Server.Transfer("../UI/HospitalPreauthInbox.aspx");
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("Button1_ServerClick1 ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("Button1_ServerClick1 ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    protected void LBApprovalLetter_Click(object sender, EventArgs e)
    {
        string historyId = ((LinkButton)sender).CommandArgument;
        string refno = Convert.ToString(decrefno);
        ObjPreAuthBAL = new PreAuthBAL();
        ObjHealperBAL = new HelperBAL();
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
                if (tparesponse.Length < 3)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('TPA has not responded yet !!')", true);
                }
                else
                {
                    string TPAResponseLetter = ObjHealperBAL.GetApprovalForm(tpacode, tparesponse);
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.open('" + TPAResponseLetter + "?refno=" + QueryStringModule.EncryptParam("refno", refno) + "&historyid=" + QueryStringModule.EncryptParam("historyid", historyId) + "','Form','menubar=1,scrollbars=1,resizable=1,height=800,width=900');", true);
                }
            }
        }
        catch (ThreadAbortException ex)
        {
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
                dt.Dispose();
            ObjPreAuthBAL = null;
            ObjHealperBAL = null;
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
                refhid.NavigateUrl = "HospitalHistoryView.aspx?refno=" + refno + "&historyid=" + refhid.Text.Trim();
                refhid.NavigateUrl = QueryStringModule.Encrypt(refhid.NavigateUrl);

                string buff = (string)DataBinder.Eval(e.Row.DataItem, "HISTORYID");
                ((LinkButton)e.Row.FindControl("LBApprovalLetter")).CommandArgument = buff;
            }
        }
        catch (ThreadAbortException ex)
        {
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
        catch (ThreadAbortException ex)
        {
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
        catch (ThreadAbortException ex)
        {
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

    protected void grid_hispatientdetails_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            HMISDownloadvideos_Click();
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("grid_hispatientdetails_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("grid_hispatientdetails_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    protected void BtnAdmitCGHS_Click(object sender, EventArgs e)
    {
        string isexist = Convert.ToString(ViewState["isvalidexist"]).Trim();
        ObjPreAuthBAL = new PreAuthBAL();
        string userid = Session["userid"].ToString();
        string hid = "1";
        string refno = LBLRefId.Text.Trim();
        try
        {
            ObjPreAuthBAL.CGHSAdmitIntimation(isexist, userid, hid, refno);
            BtnAdmitCGHS.Visible = false;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Admit Intimation for " + lblpname.Text + " has been sent to " + lbltpa.Text + " !!')", true);
        }
        finally
        {
            ObjPreAuthBAL = null;
        }
    }

    protected void BtnCancelPreauth_Click(object sender, EventArgs e)
    {
        string pmjayDateFormat = "yyyy-MM-dd HH:mm:ss";
        string trnDate = DateTime.Now.ToString(pmjayDateFormat);
        bool emailsend = false;
        decimal appamt = 0;
        string userid = Convert.ToString(Session["userid"]).Trim();
        ObjPreAuthBAL = new PreAuthBAL();
        string msg = "";
        string refno = decrefno.ToString();
        string cancellationtype = "";
        string SaveLocationDir = fBAL.getUploadPath("PREAUTH"); //added by Karthick on 15-12-2014 - file upload download
       // SaveLocationDir = "D:\\Application\\Testing\\MIZORAM\\CMCHISTN_App\\Backup\\PREAUTH";
        string SaveLocation = "";
        NewEntityBAL entityBAL = new NewEntityBAL();
        try
        {
            ObjPreAuthBAL = new PreAuthBAL();
            string preauthStatus = "";
            DataTable dt = ObjPreAuthBAL.GetPreAuthResponseAmount(decrefno.ToString());
            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                preauthStatus = row["PREAUTHSTATUS"].ToString();
            }
            if (preauthStatus == "CANCEL" || preauthStatus == "VALIDATED")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Request has already been processed !!');", true);
            }
            else
            {

                ObjHealperBAL = new HelperBAL();
                string specialCharError = ObjHealperBAL.SpecialCharacterErrorMsg();
                if (TxtCancelRemarks.Text.Trim().Length <2 )
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please enter the Cancellation Remarks.');", true);
                    return;
                }
                if (TxtCancelRemarks.Text.Trim().Length > 0 && !ObjHealperBAL.checkSpecialChar(TxtCancelRemarks.Text.Trim()))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert(' " + specialCharError + " in Cancellation Remarks.');", true);
                    return ;
                }
                if (DdlCancelType.SelectedIndex == 0)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select Cancellation Type.');", true);
                    return ;
                }

                if (File1.PostedFile.FileName.Length > upload_filelength)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The fileName " + File1.PostedFile.FileName + " length should be less than or equal to " + upload_filelength + ". Please rename and upload... ');", true);
                    return;
                }
                if ((File1.PostedFile.ContentLength > 0) && (File1.PostedFile.ContentLength < UploadFileMaxSize))
                {
                    //string fileExt = System.IO.Path.GetExtension(File1.PostedFile.FileName);
                    if (objUnZipFile.CheckFileExtension(File1) == false)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Only pdf, jpg and jpeg File Format is Allowed. Please check file " + File1.PostedFile.FileName + ".');", true);
                        return;
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('File cannot be uploaded...Size should be less than " + Uploadinmb + " MB ');", true);
                    return;
                }




                if (DdlCancelType.SelectedIndex > 0)
                {
                    cancellationtype = DdlCancelType.SelectedItem.Text;
                }

                string remarks = TxtCancelRemarks.Text.Trim();
                if (remarks.Length > 1000)
                {
                    remarks = remarks.Substring(0, 1000);
                }
                // added on 10/06/2013 for cancel file upload
                String strCancelFile = "";
                if (File1.HasFile)
                {
                    strCancelFile = refno + "-" + System.IO.Path.GetFileName(File1.PostedFile.FileName);
                    strCancelFile = objUnZipFile.ReplaceSpecialCharacters(strCancelFile);
                    if ((File1.PostedFile.ContentLength > 0) && (File1.PostedFile.ContentLength < UploadFileMaxSize))
                    {
                        SaveLocation = SaveLocationDir + strCancelFile;
                        File1.PostedFile.SaveAs(SaveLocation);
                    }
                }
                // until here


                #region PmJay Transaction
                string payer_tpacode=  ViewState["tpacode"] != null ? ViewState["tpacode"].ToString() : string.Empty;
                string jsonPmjay = string.Empty;
                string jsonPmjayNew = string.Empty;
                PmJayBAL ObjPmJayBAL = new PmJayBAL();
                PmJayTransactionBO PmJayTranBO = new PmJayTransactionBO();
                string[] strFirstSubmitDate = lblFirstSubmitTime.Text.Split(' ');
                DateTime fDate;
                string fPreauthDate = strFirstSubmitDate[0];
                if (DateTime.TryParseExact(fPreauthDate, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out fDate))
                {
                }
                if (PmJayBAL.PREAUTH_FIRSTSUBMIT_DATE_ENABLE.Equals("Y") && fDate >= PmJayBAL.PREAUTH_FIRSTSUBMIT_DATE)
                {
                    PmJayTranBO.stateLgdCode = PmJayBAL.stateLgdCode;
                    PmJayTranBO.stateTrnId = refno;
                    PmJayTranBO.hospitalId = ViewState["HOSPCODE"] != null ? ViewState["HOSPCODE"].ToString() : Convert.ToString(Session["entitycode"]); 
                    PmJayTranBO.nhpmBeneficiaryId = lbltpaid.Text.Trim();
                    PmJayTranBO.nhpmBeneficiarySrcId = lblpolno.Text.Trim();
                    PmJayTranBO.nhpmSchemeRenewalId = lbltpaid.Text.Trim();
                    PmJayTranBO.nhpmBeneficiaryFamilyId = lbltpaid.Text.Trim();
                    PmJayTranBO.nhpmPatientName = lblpname.Text.Trim();
                    PmJayTranBO.nhpmPatientAge = lblage.Text.Trim();
                    PmJayTranBO.nhpmPatientGender = lblsex.Text.Trim();
                    PmJayTranBO.nhpmDiagnosisCode = string.Empty;
                    PmJayTranBO.nhpmDiagnosisName = lblprodiag.Text.Trim();

                    string format = "dd/MM/yyyy h:m tt";
                    DateTime aDate;
                    string addate = lbladate.Text;
                    if (DateTime.TryParseExact(addate, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out aDate))
                    {
                    }
                    PmJayTranBO.admissionDate = aDate.ToString(pmjayDateFormat);

                    DateTime tDate;
                    string tddate = lbladate.Text;
                    if (DateTime.TryParseExact(tddate, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out tDate))
                    {
                    }
                    PmJayTranBO.treatmentDate = tDate.ToString(pmjayDateFormat);

                    DateTime dDate;
                    string dcdate = lblddate.Text.Trim();
                    if (DateTime.TryParseExact(dcdate, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out dDate))
                    {
                    }
                    PmJayTranBO.dischargeDate = dDate.ToString(pmjayDateFormat);

                    PmJayTranBO.treatingDoctorRegNo = lblregistrationno.Text.Trim();
                    PmJayTranBO.treatingDoctorName = lbldoctor.Text.Trim();
                    PmJayTranBO.treatingDoctorQualification = lblDocDesign.Text.Trim();
                    PmJayTranBO.trnAmount = "0";
                    PmJayTranBO.trnStatus = ObjPmJayBAL.getPmJayTransactionStatus("PREAUTH", "CANCEL");
                    PmJayTranBO.trnEventDate = trnDate;
                    PmJayTranBO.trnDetails = "no";
                    PmJayTranBO.aadharVerifiedYN = hidAadhaarSeeding.Value.Trim();

                    string pmjayTotalAppAmount = ViewState["totalAppAmt"] != null ? ViewState["totalAppAmt"].ToString() : "0";
                    double TotalAppAmount = 0;
                    Double.TryParse(pmjayTotalAppAmount, out TotalAppAmount);
                    PmJayTranBO.enhancementFlag = TotalAppAmount > 0 ? "Y" : "N";

                    PmJayTranBO.PACKAGE_PRO = ViewState["PACKAGE_PRO"] != null ? ViewState["PACKAGE_PRO"].ToString() : string.Empty;
                    PmJayTranBO.PACKAGE_RATE = ViewState["PACKAGE_RATE"] != null ? ViewState["PACKAGE_RATE"].ToString() : "0";
                    PmJayTranBO.PACKAGE_PROC2 = ViewState["PACKAGE_PROC2"] != null ? ViewState["PACKAGE_PROC2"].ToString() : string.Empty;
                    PmJayTranBO.PACKAGE_RATE2 = ViewState["PACKAGE_RATE2"] != null ? ViewState["PACKAGE_RATE2"].ToString() : "0";
                    PmJayTranBO.PACKAGE_PROC3 = ViewState["PACKAGE_PROC3"] != null ? ViewState["PACKAGE_PROC3"].ToString() : string.Empty;
                    PmJayTranBO.PACKAGE_RATE3 = ViewState["PACKAGE_RATE3"] != null ? ViewState["PACKAGE_RATE3"].ToString() : "0";
                    PmJayTranBO.PACKAGE_PROC4 = ViewState["PACKAGE_PROC4"] != null ? ViewState["PACKAGE_PROC4"].ToString() : string.Empty;
                    PmJayTranBO.PACKAGE_RATE4 = ViewState["PACKAGE_RATE4"] != null ? ViewState["PACKAGE_RATE4"].ToString() : "0";
                    PmJayTranBO.PACKAGE_PROC5 = ViewState["PACKAGE_PROC5"] != null ? ViewState["PACKAGE_PROC5"].ToString() : string.Empty;
                    PmJayTranBO.PACKAGE_RATE5 = ViewState["PACKAGE_RATE5"] != null ? ViewState["PACKAGE_RATE5"].ToString() : "0";

                    PmJayTranBO.tpaCode = payer_tpacode;
                    PmJayTranBO.userId = userid;
                    PmJayTranBO.cmchistnStatus = "CANCEL";

                    jsonPmjay = ObjPmJayBAL.getTransactionJson(PmJayTranBO);

                    #region "PMJAY New API"
                    PmJayTransactionNewBO PmJayTranNewBO = new PmJayTransactionNewBO();
                    PmJayTranNewBO.stateTrnId = refno;
                    PmJayTranNewBO.patientName = lblpname.Text.Trim();

                    string gender = string.Empty;
                    if (!String.IsNullOrEmpty(lblsex.Text.Trim()))
                    {
                        if (lblsex.Text.Trim().ToLower().Equals("male"))
                        {
                            gender = "M";
                        }
                        else if (lblsex.Text.Trim().ToLower().Equals("female"))
                        {
                            gender = "F";
                        }
                        else if (lblsex.Text.Trim().ToLower().Equals("transgender"))
                        {
                            gender = "O";
                        }
                    }
                    PmJayTranNewBO.patientGender = gender;
                    PmJayTranNewBO.patientAge = !String.IsNullOrEmpty(lblage.Text.Trim()) ? lblage.Text.Trim() : "0";

                    if (!String.IsNullOrEmpty(lblDateOfBirth.Text.Trim()))
                    {
                        DateTime dobDate;
                        if (DateTime.TryParseExact(lblDateOfBirth.Text.Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out dobDate))
                        {
                        }
                        PmJayTranNewBO.patientBirthYear = dobDate.Year.ToString();
                    }
                    else
                    {
                        PmJayTranNewBO.patientBirthYear = string.Empty;
                    }

                    PmJayTranNewBO.patientContact = !String.IsNullOrEmpty(lblmobile.Text.Trim()) ? lblmobile.Text.Trim() : string.Empty;
                    PmJayTranNewBO.stateLgdCode = PmJayBAL.stateLgdCode;

                    string TPAZONE = !String.IsNullOrEmpty(LblPayerZone.Text.Trim()) ? LblPayerZone.Text.Trim() : string.Empty;
                    string districtLgdCode = string.Empty;
                    if (!String.IsNullOrEmpty(TPAZONE))
                    {
                        DataTable dtLgd = entityBAL.getLgdDistrict(PmJayBAL.stateLgdCode, TPAZONE);
                        if (dtLgd.Rows.Count > 0)
                        {
                            districtLgdCode = dtLgd.Rows[0]["District_Code"].ToString();
                        }
                    }
                    PmJayTranNewBO.districtLgdCode = districtLgdCode;

                    PmJayTranNewBO.patientAddress = !String.IsNullOrEmpty(lbladdr.Text.Trim()) ? lbladdr.Text.Trim() : string.Empty;
                    PmJayTranNewBO.patientBlock = String.Empty;
                    PmJayTranNewBO.patientVillage = !String.IsNullOrEmpty(LblVillage.Text.Trim()) ? LblVillage.Text.Trim() : string.Empty;
                    PmJayTranNewBO.patientBlockorULB = String.Empty;
                    PmJayTranNewBO.patientCityortown = !String.IsNullOrEmpty(LblCity.Text.Trim()) ? LblCity.Text.Trim() : string.Empty;
                    PmJayTranNewBO.memberType = String.Empty;
                    PmJayTranNewBO.pincode = !String.IsNullOrEmpty(LblPostalCode.Text.Trim()) ? LblPostalCode.Text.Trim() : string.Empty;
                    PmJayTranNewBO.dateOfRegistration = String.Empty;

                    DateTime adDate;
                    if (DateTime.TryParseExact(addate, "dd/MM/yyyy h:m tt", CultureInfo.InvariantCulture, DateTimeStyles.None, out adDate))
                    {
                    }
                    PmJayTranNewBO.admissionDate = adDate.ToString(pmjayDateFormat);

                    if (lblExpectedDateOfSurgery.Text.Trim() != "" && lblExpectedDateOfSurgery.Text.Trim().Length == 10)
                    {
                        DateTime sDate;
                        string sddate = lblExpectedDateOfSurgery.Text.Trim();
                        if (DateTime.TryParseExact(tddate, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out sDate))
                        {
                        }
                        PmJayTranNewBO.treatmentOrSurgeryDate = sDate.ToString(pmjayDateFormat);
                    }
                    else
                    {
                        PmJayTranNewBO.treatmentOrSurgeryDate = adDate.ToString(pmjayDateFormat);
                    }

                    PmJayTranNewBO.surgeryStartTime = String.Empty;
                    PmJayTranNewBO.surgeryEndTime = String.Empty;

                    PmJayTranNewBO.deathDate = String.Empty;
                    PmJayTranNewBO.billAmount = "0";
                    PmJayTranNewBO.billDate = String.Empty;
                    PmJayTranNewBO.totalClaimAmount = "0";
                    PmJayTranNewBO.insuranceApprovedAmount = TotalAppAmount.ToString();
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

                    Label[] dr_name = new Label[] { lbldoctor, lbldoctor2, lbldoctor3 };
                    Label[] dr_designation = new Label[] { lblDocDesign, lblDocDesign2, lblDocDesign3 };
                    Label[] dr_regno = new Label[] { lblregistrationno, lblregistrationno2, lblregistrationno3 };
                    Label[] dr_phone = new Label[] { lbldphone, lbldphone2, lbldphone3 };

                    int clinicalCnt = 0;
                    for (int i = 0; i < dr_name.Length; i++)
                    {
                        if (dr_name[i].Text.Trim().Length > 0)
                        {
                            clinicalCnt = clinicalCnt + 1;
                        }
                    }

                    PmJayTransactionNewClinicalNotesBO[] arr_PmJayTranNewClinicalNotesBO = null;
                    if (clinicalCnt > 0)
                    {
                        arr_PmJayTranNewClinicalNotesBO = new PmJayTransactionNewClinicalNotesBO[clinicalCnt];
                        for (int i = 0; i < clinicalCnt; i++)
                        {
                            if (dr_name[i].Text.Trim().Length > 0)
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
                                PmJayTranNewClinicalNotesBO.treatingDoctor = dr_name[i].Text.Trim();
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

                                arr_PmJayTranNewClinicalNotesBO[i] = PmJayTranNewClinicalNotesBO;
                            }
                        }
                    }
                    PmJayTranNewBO.clinicalNotes = arr_PmJayTranNewClinicalNotesBO;
                    jsonPmjayNew = ObjPmJayBAL.getTransactionNewJson(PmJayTranNewBO);
                    #endregion
                }
                #endregion
                //ObjPreAuthBAL.CancelPreauth(refno, appamt, userid, remarks);              //changed on 10/06/2013 santhosh
                string pmjay_reff_no = ObjPreAuthBAL.CancelPreauth(refno, appamt, userid, remarks, strCancelFile, cancellationtype, payer_tpacode, jsonPmjay, trnDate, jsonPmjayNew);
                if (pmjay_reff_no.Length > 0)
                {
                    ObjPmJayBAL.testTransactionService("PREAUTH", PmJayTranBO, pmjay_reff_no);
                }
                emailsend = true;
                msg = "Preauth Cancel Request for " + lblpname.Text + " with refno " + refno + " has been submitted !!";
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("BtnCancelPreauth_Click ->  " + refno + " - " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("BtnCancelPreauth_Click ->  " + refno + " - " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {
            if (emailsend)
            {
                Session["msg"] = msg;
                Response.Redirect("HospitalPreauthInbox.aspx");
            }
            ObjPreAuthBAL = null;
            entityBAL = null;
        }
    }

    protected void btnCaseWithHeld_Click(object sender, EventArgs e)
    {
        string refno = "";
        try
        {
            if (decrefno != null)
            {
                refno = Convert.ToString(decrefno);
                //string path = Server.MapPath("../PPN/TPA/UI/CaseWithHeldHistory.aspx");
                string passurl = QueryStringModule.Encrypt("../../../PPN/TPA/UI/CaseWithHeldHistory.aspx?REFNO=" + refno);
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.open('" + passurl + "'); ", true);
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("btnCaseWithHeld_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("btnCaseWithHeld_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    protected void lnkCancelfile_Click(object sender, EventArgs e)
    {
        try
        {
            string filename = lnkCancelfile.Text.Trim();
            Download_Click(filename);
        }
        catch (ThreadAbortException ex)
        {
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
    private string GetIncompName(string inscompcode)
    {
        NewEntityBAL ObjEntityBAL = new NewEntityBAL();
        DataTable entityDT = null;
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
            return inscompname;
        }
        finally
        {
            if (entityDT != null)
            {
                entityDT.Dispose();
            }
            ObjEntityBAL = null;
        }
    }

    public void display()
    {
        DataTable dt = null;
        DataTable dt1 = null;
        DataTable dt2 = null;
		DataTable dtpackage = null;
        ObjHealperBAL = new HelperBAL();
        ObjPreAuthBAL = new PreAuthBAL();
        try
        {
            CBLIllnessReasons.Items.AddRange(ObjHealperBAL.GetPresentIllnessCause());
            CBLAnesthesiaType.Items.AddRange(ObjHealperBAL.GetTypeofAnesthesia());
            string entitycode = Convert.ToString(Session["entitycode"]);
            string refno = decrefno.ToString();
            dt = new DataTable();
            string json = objTMS_Member.GetPreAuthDisplay(entitycode, refno);
            dt = objCommon.ConvertJsonToDataTable(json);
            //GetPackageProcDetails(refno);
           
            //dt = ObjPreAuthBAL.PreAuthDisplay(entitycode, refno);
            if (dt.Rows.Count > 0)
            {
                DataRow drpatientinfo = dt.Rows[0];
                LBLRefId.Text = refno.ToString();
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
                lblDateOfBirth.Text = drpatientinfo["DATE_OF_BIRTH1"].ToString();
                //PMJAY
                ViewState["HOSPCODE"] = drpatientinfo["HOSPCODE"].ToString();
                ViewState["totalAppAmt"] = drpatientinfo["TOTALAPPAMOUNT"].ToString();
                lblFirstSubmitTime.Text = drpatientinfo["FirstPreAuthSubmit1"].ToString();

                //Added by Nithya on 21/11/2014 - enrolment type
                if (!String.IsNullOrEmpty(drpatientinfo["EnrolmentType"].ToString()))
                {
                    lblEnrolmentType.Text = drpatientinfo["VALUE_DESC"].ToString();
                }
                else
                {
                    lblEnrolmentType.Text = "None";
                }
                //Added by Karthick Aadhar Card No on 19/01/2015
                //LblAadharCardNo.Text = drpatientinfo["AADHAR_CARD_NO"].ToString();
                //Added by Nithya on 10/01/2018 - Aadhaar Seeding
                lblAadhaarSeeding.Text = drpatientinfo["AADHAARSEEDING"].ToString();
                hidAadhaarSeeding.Value = Convert.ToString(drpatientinfo["AADHAARSEEDING"]).Trim();

                ViewState["tpazone"] = drpatientinfo["TPAZONE"].ToString();

                string claims_statuis = drpatientinfo["claimstatus"].ToString();
                if (claims_statuis != "UNSUBMITTED")
                {
                    BtnCancel.Visible = false;
                    btnedit.Visible = false;
                    HLinkClaim.Visible = true;
                    string passurl = "~/CGHS/ClaimHistory.aspx?refno=" + refno;
                    HLinkClaim.NavigateUrl = QueryStringModule.Encrypt(passurl); 
                }

                lblDateOfReportingNWH.Text = drpatientinfo["DATE_REPORTING_NWH1"].ToString();
                lblMaritalStatus.Text = drpatientinfo["MARITAL_STATUS"].ToString();
                if (drpatientinfo["IS_CHILD"].ToString().Equals("1") || drpatientinfo["IS_CHILD"].ToString().Equals("True"))
                    lblChildYesNo.Text = "Yes";
                else
                    lblChildYesNo.Text = "No";

                //Added By Nithya on 22-04-2014 : Health Camp
                PreauthDraftBAL objPreauthDraftBAL = new PreauthDraftBAL();
                DataTable HCdt = new DataTable();
                HCdt = objPreauthDraftBAL.FillDraftDetails(refno, entitycode);
                if (HCdt.Rows.Count > 0)
                {
                    DataRow drow = HCdt.Rows[0];
                    if (!drpatientinfo["REFERAL_TYPE"].ToString().Equals("Select Referrer Type"))
                        lblReferalType.Text = Convert.ToString(drow["REFERAL_TYPE"]);
                    //lblDateOfReferal.Text = Convert.ToString(drow["DATE_OF_REFERAL1"]);
                    DateTime dateOfReferral;
                    if (DateTime.TryParse(drow["DATE_OF_REFERAL1"].ToString(), out dateOfReferral) && dateOfReferral != new DateTime(1900, 1, 1))
                    {
                        lblDateOfReferal.Text = dateOfReferral.ToString("dd/MM/yyyy");
                    }
                    else
                    {
                        lblDateOfReferal.Text = string.Empty;
                    }
                    lblReferalID.Text = Convert.ToString(drow["REFERAL_ID"]);
                    lblReferalRemarks.Text = Convert.ToString(drow["REFERRER_REMARKS"]);
                    lblAttendeeName.Text = Convert.ToString(drow["ATTENDEENAME"]);
                    lblReferredPatientVillage.Text = Convert.ToString(drow["ATTENDEEVILAGE"]);
                    lblReferredHospital.Text = Convert.ToString(drow["ATTENDEEHOSP"]);
                }
                //End

                lblTreatmentType.Text = drpatientinfo["TREATMENT_TYPE"].ToString();
                lblExpectedDateOfSurgery.Text = drpatientinfo["EXPECTED_DATE_SURGERY1"].ToString();
                lblCounselingDoctorRemarks.Text = drpatientinfo["COUNSELING_DOCTOR_REMARKS"].ToString();


                string entitycodeY = drpatientinfo["TPACODE"].ToString();
                ViewState["tpacode"] = entitycodeY;
                CustomizeLabelHeader(entitycodeY);
                CustomizeLabelText(entitycodeY);
                ViewState["Totalappamnt"] = drpatientinfo["TOTALAPPAMOUNT"].ToString();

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
                lbldoctorsfee.Text = drpatientinfo["DOCTORFEE"].ToString();//chk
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
                    ViewState["PACKAGE_PRO"] = drpatientinfo["PACKAGE_PRO"].ToString();
                    ViewState["PACKAGE_RATE"] = drpatientinfo["PACKAGE_RATE"].ToString();
                    pkgrate += drpatientinfo["PACKAGE_PRO"].ToString() + " : " + drpatientinfo["PACKAGE_RATE"].ToString() + " : " + drpatientinfo["PACKAGE_PRO_NOOFSTAY"].ToString() + " : " + drpatientinfo["PACKAGE_PRO_SUB_TOTAL"].ToString();

                    TxtPackage.Text = drpatientinfo["PACKAGE_PRO"].ToString();
                    TxtSelrate.Text = drpatientinfo["PACKAGE_RATE"].ToString();
                    txtPackage_Count.Text = drpatientinfo["PACKAGE_PRO_NOOFSTAY"].ToString();
                    lblPackage_SubTotal.Text = drpatientinfo["PACKAGE_PRO_SUB_TOTAL"].ToString();
                }
                if (drpatientinfo["PACKAGE_PROC2"].ToString().Length > 2)
                {
                    ViewState["PACKAGE_PROC2"] = drpatientinfo["PACKAGE_PROC2"].ToString();
                    ViewState["PACKAGE_RATE2"] = drpatientinfo["PACKAGE_RATE2"].ToString();
                    pkgrate += "<br />" + drpatientinfo["PACKAGE_PROC2"].ToString() + " : " + drpatientinfo["PACKAGE_RATE2"].ToString() + " : " + drpatientinfo["PACKAGE_PROC2_NOOFSTAY"].ToString() + " : " + drpatientinfo["PACKAGE_PROC2_SUB_TOTAL"].ToString();

                    TR_Package2.Visible = true;
                    TxtPackage1.Text = drpatientinfo["PACKAGE_PROC2"].ToString();
                    TxtSelrate1.Text = drpatientinfo["PACKAGE_RATE2"].ToString();
                    txtPackage1_Count.Text = drpatientinfo["PACKAGE_PROC2_NOOFSTAY"].ToString();
                    lblPackage1_SubTotal.Text = drpatientinfo["PACKAGE_PROC2_SUB_TOTAL"].ToString();
                }
                if (drpatientinfo["PACKAGE_PROC3"].ToString().Length > 2)
                {
                    ViewState["PACKAGE_PROC3"] = drpatientinfo["PACKAGE_PROC3"].ToString();
                    ViewState["PACKAGE_RATE3"] = drpatientinfo["PACKAGE_RATE3"].ToString();
                    pkgrate += "<br />" + drpatientinfo["PACKAGE_PROC3"].ToString() + " : " + drpatientinfo["PACKAGE_RATE3"].ToString() + " : " + drpatientinfo["PACKAGE_PROC3_NOOFSTAY"].ToString() + " : " + drpatientinfo["PACKAGE_PROC3_SUB_TOTAL"].ToString();

                    TR_Package3.Visible = true;
                    TxtPackage2.Text = drpatientinfo["PACKAGE_PROC3"].ToString();
                    TxtSelrate2.Text = drpatientinfo["PACKAGE_RATE3"].ToString();
                    txtPackage2_Count.Text = drpatientinfo["PACKAGE_PROC3_NOOFSTAY"].ToString();
                    lblPackage2_SubTotal.Text = drpatientinfo["PACKAGE_PROC3_SUB_TOTAL"].ToString();
                }
                if (drpatientinfo["PACKAGE_PROC4"].ToString().Length > 2)
                {
                    ViewState["PACKAGE_PROC4"] = drpatientinfo["PACKAGE_PROC4"].ToString();
                    ViewState["PACKAGE_RATE4"] = drpatientinfo["PACKAGE_RATE4"].ToString();
                    pkgrate += "<br />" + drpatientinfo["PACKAGE_PROC4"].ToString() + " : " + drpatientinfo["PACKAGE_RATE4"].ToString() + " : " + drpatientinfo["PACKAGE_PROC4_NOOFSTAY"].ToString() + " : " + drpatientinfo["PACKAGE_PROC4_SUB_TOTAL"].ToString();

                    TR_Package4.Visible = true;
                    TxtPackage3.Text = drpatientinfo["PACKAGE_PROC4"].ToString();
                    TxtSelrate3.Text = drpatientinfo["PACKAGE_RATE4"].ToString();
                    txtPackage3_Count.Text = drpatientinfo["PACKAGE_PROC4_NOOFSTAY"].ToString();
                    lblPackage3_SubTotal.Text = drpatientinfo["PACKAGE_PROC4_SUB_TOTAL"].ToString();
                }
                if (drpatientinfo["PACKAGE_PROC5"].ToString().Length > 2)
                {
                    ViewState["PACKAGE_PROC5"] = drpatientinfo["PACKAGE_PROC5"].ToString();
                    ViewState["PACKAGE_RATE5"] = drpatientinfo["PACKAGE_RATE5"].ToString();
                    pkgrate += "<br />" + drpatientinfo["PACKAGE_PROC5"].ToString() + " : " + drpatientinfo["PACKAGE_PROC5_NOOFSTAY"].ToString() + " : " + drpatientinfo["PACKAGE_PROC5_SUB_TOTAL"].ToString() + " : " + drpatientinfo["PACKAGE_RATE"].ToString();

                    TR_Package5.Visible = true;
                    TxtPackage4.Text = drpatientinfo["PACKAGE_PROC5"].ToString();
                    TxtSelrate4.Text = drpatientinfo["PACKAGE_RATE5"].ToString();
                    txtPackage4_Count.Text = drpatientinfo["PACKAGE_PROC5_NOOFSTAY"].ToString();
                    lblPackage4_SubTotal.Text = drpatientinfo["PACKAGE_PROC5_SUB_TOTAL"].ToString();
                }
                if (drpatientinfo["PACKAGE_PROC6"].ToString().Length > 2)
                {
                    ViewState["PACKAGE_PROC6"] = drpatientinfo["PACKAGE_PROC6"].ToString();
                    ViewState["PACKAGE_RATE6"] = drpatientinfo["PACKAGE_RATE6"].ToString();

                    pkgrate += "<br />" + drpatientinfo["PKG_CATEGORY6"].ToString() + "-" + drpatientinfo["PACKAGE_PROC6"].ToString() + " : " + drpatientinfo["PACKAGE_RATE6"].ToString() + " : " + drpatientinfo["PACKAGE_PROC6_NOOFSTAY"].ToString() + " : " + drpatientinfo["PACKAGE_PROC6_SUB_TOTAL"].ToString();

                    TR_Package6.Visible = true;
                    TxtPackage5.Text = drpatientinfo["PACKAGE_PROC6"].ToString();
                    TxtSelrate5.Text = drpatientinfo["PACKAGE_RATE6"].ToString();
                    txtPackage5_Count.Text = drpatientinfo["PACKAGE_PROC6_NOOFSTAY"].ToString();
                    lblPackage5_SubTotal.Text = drpatientinfo["PACKAGE_PROC6_SUB_TOTAL"].ToString();
                }
                if (drpatientinfo["PACKAGE_PROC7"].ToString().Length > 2)
                {
                    ViewState["PACKAGE_PROC7"] = drpatientinfo["PACKAGE_PROC7"].ToString();
                    ViewState["PACKAGE_RATE7"] = drpatientinfo["PACKAGE_RATE7"].ToString();

                    pkgrate += "<br />" + drpatientinfo["PKG_CATEGORY7"].ToString() + "-" + drpatientinfo["PACKAGE_PROC7"].ToString() + " : " + drpatientinfo["PACKAGE_RATE7"].ToString() + " : " + drpatientinfo["PACKAGE_PROC7_NOOFSTAY"].ToString() + " : " + drpatientinfo["PACKAGE_PROC7_SUB_TOTAL"].ToString();

                    TR_Package7.Visible = true;
                    TxtPackage6.Text = drpatientinfo["PACKAGE_PROC7"].ToString();
                    TxtSelrate6.Text = drpatientinfo["PACKAGE_RATE7"].ToString();
                    txtPackage6_Count.Text = drpatientinfo["PACKAGE_PROC7_NOOFSTAY"].ToString();
                    lblPackage6_SubTotal.Text = drpatientinfo["PACKAGE_PROC7_SUB_TOTAL"].ToString();
                }
                if (drpatientinfo["PACKAGE_PROC8"].ToString().Length > 2)
                {
                    ViewState["PACKAGE_PROC8"] = drpatientinfo["PACKAGE_PROC8"].ToString();
                    ViewState["PACKAGE_RATE8"] = drpatientinfo["PACKAGE_RATE8"].ToString();

                    pkgrate += "<br />" + drpatientinfo["PKG_CATEGORY8"].ToString() + "-" + drpatientinfo["PACKAGE_PROC8"].ToString() + " : " + drpatientinfo["PACKAGE_RATE8"].ToString() + " : " + drpatientinfo["PACKAGE_PROC8_NOOFSTAY"].ToString() + " : " + drpatientinfo["PACKAGE_PROC8_SUB_TOTAL"].ToString();

                    TR_Package8.Visible = true;
                    TxtPackage7.Text = drpatientinfo["PACKAGE_PROC8"].ToString();
                    TxtSelrate7.Text = drpatientinfo["PACKAGE_RATE8"].ToString();
                    txtPackage7_Count.Text = drpatientinfo["PACKAGE_PROC8_NOOFSTAY"].ToString();
                    lblPackage7_SubTotal.Text = drpatientinfo["PACKAGE_PROC8_SUB_TOTAL"].ToString();
                }
                if (drpatientinfo["PACKAGE_PROC9"].ToString().Length > 2)
                {
                    ViewState["PACKAGE_PROC9"] = drpatientinfo["PACKAGE_PROC9"].ToString();
                    ViewState["PACKAGE_RATE9"] = drpatientinfo["PACKAGE_RATE9"].ToString();

                    pkgrate += "<br />" + drpatientinfo["PKG_CATEGORY9"].ToString() + "-" + drpatientinfo["PACKAGE_PROC9"].ToString() + " : " + drpatientinfo["PACKAGE_RATE9"].ToString() + " : " + drpatientinfo["PACKAGE_PROC9_NOOFSTAY"].ToString() + " : " + drpatientinfo["PACKAGE_PROC9_SUB_TOTAL"].ToString();

                    TR_Package9.Visible = true;
                    TxtPackage8.Text = drpatientinfo["PACKAGE_PROC9"].ToString();
                    TxtSelrate8.Text = drpatientinfo["PACKAGE_RATE9"].ToString();
                    txtPackage8_Count.Text = drpatientinfo["PACKAGE_PROC9_NOOFSTAY"].ToString();
                    lblPackage8_SubTotal.Text = drpatientinfo["PACKAGE_PROC9_SUB_TOTAL"].ToString();
                }
                if (drpatientinfo["PACKAGE_PROC10"].ToString().Length > 2)
                {
                    ViewState["PACKAGE_PROC10"] = drpatientinfo["PACKAGE_PROC10"].ToString();
                    ViewState["PACKAGE_RATE10"] = drpatientinfo["PACKAGE_RATE10"].ToString();

                    pkgrate += "<br />" + drpatientinfo["PKG_CATEGORY10"].ToString() + "-" + drpatientinfo["PACKAGE_PROC10"].ToString() + " : " + drpatientinfo["PACKAGE_RATE10"].ToString() + " : " + drpatientinfo["PACKAGE_PROC10_NOOFSTAY"].ToString() + " : " + drpatientinfo["PACKAGE_PROC10_SUB_TOTAL"].ToString();

                    TR_Package10.Visible = true;
                    TxtPackage9.Text = drpatientinfo["PACKAGE_PROC10"].ToString();
                    TxtSelrate9.Text = drpatientinfo["PACKAGE_RATE10"].ToString();
                    txtPackage9_Count.Text = drpatientinfo["PACKAGE_PROC10_NOOFSTAY"].ToString();
                    lblPackage9_SubTotal.Text = drpatientinfo["PACKAGE_PROC10_SUB_TOTAL"].ToString();
                }
                if (drpatientinfo["PACKAGE_PROC11"].ToString().Length > 2)
                {
                    ViewState["PACKAGE_PROC11"] = drpatientinfo["PACKAGE_PROC11"].ToString();
                    ViewState["PACKAGE_RATE11"] = drpatientinfo["PACKAGE_RATE11"].ToString();

                    pkgrate += "<br />" + drpatientinfo["PKG_CATEGORY11"].ToString() + "-" + drpatientinfo["PACKAGE_PROC11"].ToString() + " : " + drpatientinfo["PACKAGE_RATE11"].ToString() + " : " + drpatientinfo["PACKAGE_PROC11_NOOFSTAY"].ToString() + " : " + drpatientinfo["PACKAGE_PROC11_SUB_TOTAL"].ToString();

                    TR_Package11.Visible = true;
                    TxtPackage10.Text = drpatientinfo["PACKAGE_PROC11"].ToString();
                    TxtSelrate10.Text = drpatientinfo["PACKAGE_RATE11"].ToString();
                    txtPackage10_Count.Text = drpatientinfo["PACKAGE_PROC11_NOOFSTAY"].ToString();
                    lblPackage10_SubTotal.Text = drpatientinfo["PACKAGE_PROC11_SUB_TOTAL"].ToString();
                }
                if (drpatientinfo["PACKAGE_PROC12"].ToString().Length > 2)
                {
                    ViewState["PACKAGE_PROC12"] = drpatientinfo["PACKAGE_PROC12"].ToString();
                    ViewState["PACKAGE_RATE12"] = drpatientinfo["PACKAGE_RATE12"].ToString();

                    pkgrate += "<br />" + drpatientinfo["PKG_CATEGORY12"].ToString() + "-" + drpatientinfo["PACKAGE_PROC12"].ToString() + " : " + drpatientinfo["PACKAGE_RATE12"].ToString() + " : " + drpatientinfo["PACKAGE_PROC12_NOOFSTAY"].ToString() + " : " + drpatientinfo["PACKAGE_PROC12_SUB_TOTAL"].ToString();

                    TR_Package12.Visible = true;
                    TxtPackage11.Text = drpatientinfo["PACKAGE_PROC12"].ToString();
                    TxtSelrate11.Text = drpatientinfo["PACKAGE_RATE12"].ToString();
                    txtPackage11_Count.Text = drpatientinfo["PACKAGE_PROC12_NOOFSTAY"].ToString();
                    lblPackage11_SubTotal.Text = drpatientinfo["PACKAGE_PROC12_SUB_TOTAL"].ToString();
                }
                if (drpatientinfo["PACKAGE_PROC13"].ToString().Length > 2)
                {
                    ViewState["PACKAGE_PROC13"] = drpatientinfo["PACKAGE_PROC13"].ToString();
                    ViewState["PACKAGE_RATE13"] = drpatientinfo["PACKAGE_RATE13"].ToString();

                    pkgrate += "<br />" + drpatientinfo["PKG_CATEGORY13"].ToString() + "-" + drpatientinfo["PACKAGE_PROC13"].ToString() + " : " + drpatientinfo["PACKAGE_RATE13"].ToString() + " : " + drpatientinfo["PACKAGE_PROC13_NOOFSTAY"].ToString() + " : " + drpatientinfo["PACKAGE_PROC13_SUB_TOTAL"].ToString();

                    TR_Package13.Visible = true;
                    TxtPackage12.Text = drpatientinfo["PACKAGE_PROC13"].ToString();
                    TxtSelrate12.Text = drpatientinfo["PACKAGE_RATE13"].ToString();
                    txtPackage12_Count.Text = drpatientinfo["PACKAGE_PROC13_NOOFSTAY"].ToString();
                    lblPackage12_SubTotal.Text = drpatientinfo["PACKAGE_PROC13_SUB_TOTAL"].ToString();
                }
                if (drpatientinfo["PACKAGE_PROC14"].ToString().Length > 2)
                {
                    ViewState["PACKAGE_PROC14"] = drpatientinfo["PACKAGE_PROC14"].ToString();
                    ViewState["PACKAGE_RATE14"] = drpatientinfo["PACKAGE_RATE14"].ToString();

                    pkgrate += "<br />" + drpatientinfo["PKG_CATEGORY14"].ToString() + "-" + drpatientinfo["PACKAGE_PROC14"].ToString() + " : " + drpatientinfo["PACKAGE_RATE14"].ToString() + " : " + drpatientinfo["PACKAGE_PROC14_NOOFSTAY"].ToString() + " : " + drpatientinfo["PACKAGE_PROC14_SUB_TOTAL"].ToString();

                    TR_Package14.Visible = true;
                    TxtPackage13.Text = drpatientinfo["PACKAGE_PROC14"].ToString();
                    TxtSelrate13.Text = drpatientinfo["PACKAGE_RATE14"].ToString();
                    txtPackage13_Count.Text = drpatientinfo["PACKAGE_PROC14_NOOFSTAY"].ToString();
                    lblPackage13_SubTotal.Text = drpatientinfo["PACKAGE_PROC14_SUB_TOTAL"].ToString();
                }
                if (drpatientinfo["PACKAGE_PROC15"].ToString().Length > 2)
                {
                    ViewState["PACKAGE_PROC15"] = drpatientinfo["PACKAGE_PROC15"].ToString();
                    ViewState["PACKAGE_RATE15"] = drpatientinfo["PACKAGE_RATE15"].ToString();

                    pkgrate += "<br />" + drpatientinfo["PKG_CATEGORY15"].ToString() + "-" + drpatientinfo["PACKAGE_PROC15"].ToString() + " : " + drpatientinfo["PACKAGE_RATE15"].ToString() + " : " + drpatientinfo["PACKAGE_PROC15_NOOFSTAY"].ToString() + " : " + drpatientinfo["PACKAGE_PROC15_SUB_TOTAL"].ToString();

                    TR_Package15.Visible = true;
                    TxtPackage14.Text = drpatientinfo["PACKAGE_PROC15"].ToString();
                    TxtSelrate14.Text = drpatientinfo["PACKAGE_RATE15"].ToString();
                    txtPackage14_Count.Text = drpatientinfo["PACKAGE_PROC15_NOOFSTAY"].ToString();
                    lblPackage14_SubTotal.Text = drpatientinfo["PACKAGE_PROC15_SUB_TOTAL"].ToString();
                }
                if (drpatientinfo["PACKAGE_PROC16"].ToString().Length > 2)
                {
                    ViewState["PACKAGE_PROC16"] = drpatientinfo["PACKAGE_PROC16"].ToString();
                    ViewState["PACKAGE_RATE16"] = drpatientinfo["PACKAGE_RATE16"].ToString();

                    pkgrate += "<br />" + drpatientinfo["PKG_CATEGORY16"].ToString() + "-" + drpatientinfo["PACKAGE_PROC16"].ToString() + " : " + drpatientinfo["PACKAGE_RATE16"].ToString() + " : " + drpatientinfo["PACKAGE_PROC16_NOOFSTAY"].ToString() + " : " + drpatientinfo["PACKAGE_PROC16_SUB_TOTAL"].ToString();

                    TR_Package16.Visible = true;
                    TxtPackage15.Text = drpatientinfo["PACKAGE_PROC16"].ToString();
                    TxtSelrate15.Text = drpatientinfo["PACKAGE_RATE16"].ToString();
                    txtPackage15_Count.Text = drpatientinfo["PACKAGE_PROC16_NOOFSTAY"].ToString();
                    lblPackage15_SubTotal.Text = drpatientinfo["PACKAGE_PROC16_SUB_TOTAL"].ToString();
                }
                if (drpatientinfo["PACKAGE_PROC17"].ToString().Length > 2)
                {
                    ViewState["PACKAGE_PROC17"] = drpatientinfo["PACKAGE_PROC17"].ToString();
                    ViewState["PACKAGE_RATE17"] = drpatientinfo["PACKAGE_RATE17"].ToString();

                    pkgrate += "<br />" + drpatientinfo["PKG_CATEGORY17"].ToString() + "-" + drpatientinfo["PACKAGE_PROC17"].ToString() + " : " + drpatientinfo["PACKAGE_RATE17"].ToString() + " : " + drpatientinfo["PACKAGE_PROC17_NOOFSTAY"].ToString() + " : " + drpatientinfo["PACKAGE_PROC17_SUB_TOTAL"].ToString();

                    TR_Package17.Visible = true;
                    TxtPackage16.Text = drpatientinfo["PACKAGE_PROC17"].ToString();
                    TxtSelrate16.Text = drpatientinfo["PACKAGE_RATE17"].ToString();
                    txtPackage16_Count.Text = drpatientinfo["PACKAGE_PROC17_NOOFSTAY"].ToString();
                    lblPackage16_SubTotal.Text = drpatientinfo["PACKAGE_PROC17_SUB_TOTAL"].ToString();
                }
                if (drpatientinfo["PACKAGE_PROC18"].ToString().Length > 2)
                {
                    ViewState["PACKAGE_PROC18"] = drpatientinfo["PACKAGE_PROC18"].ToString();
                    ViewState["PACKAGE_RATE18"] = drpatientinfo["PACKAGE_RATE18"].ToString();

                    pkgrate += "<br />" + drpatientinfo["PKG_CATEGORY18"].ToString() + "-" + drpatientinfo["PACKAGE_PROC18"].ToString() + " : " + drpatientinfo["PACKAGE_RATE18"].ToString() + " : " + drpatientinfo["PACKAGE_PROC18_NOOFSTAY"].ToString() + " : " + drpatientinfo["PACKAGE_PROC18_SUB_TOTAL"].ToString();

                    TR_Package18.Visible = true;
                    TxtPackage17.Text = drpatientinfo["PACKAGE_PROC18"].ToString();
                    TxtSelrate17.Text = drpatientinfo["PACKAGE_RATE18"].ToString();
                    txtPackage17_Count.Text = drpatientinfo["PACKAGE_PROC18_NOOFSTAY"].ToString();
                    lblPackage17_SubTotal.Text = drpatientinfo["PACKAGE_PROC18_SUB_TOTAL"].ToString();
                }
                if (drpatientinfo["PACKAGE_PROC19"].ToString().Length > 2)
                {
                    ViewState["PACKAGE_PROC19"] = drpatientinfo["PACKAGE_PROC19"].ToString();
                    ViewState["PACKAGE_RATE19"] = drpatientinfo["PACKAGE_RATE19"].ToString();

                    pkgrate += "<br />" + drpatientinfo["PKG_CATEGORY19"].ToString() + "-" + drpatientinfo["PACKAGE_PROC19"].ToString() + " : " + drpatientinfo["PACKAGE_RATE19"].ToString() + " : " + drpatientinfo["PACKAGE_PROC19_NOOFSTAY"].ToString() + " : " + drpatientinfo["PACKAGE_PROC19_SUB_TOTAL"].ToString();

                    TR_Package19.Visible = true;
                    TxtPackage18.Text = drpatientinfo["PACKAGE_PROC19"].ToString();
                    TxtSelrate18.Text = drpatientinfo["PACKAGE_RATE19"].ToString();
                    txtPackage18_Count.Text = drpatientinfo["PACKAGE_PROC19_NOOFSTAY"].ToString();
                    lblPackage18_SubTotal.Text = drpatientinfo["PACKAGE_PROC19_SUB_TOTAL"].ToString();
                }
                if (drpatientinfo["PACKAGE_PROC20"].ToString().Length > 2)
                {
                    ViewState["PACKAGE_PROC20"] = drpatientinfo["PACKAGE_PROC20"].ToString();
                    ViewState["PACKAGE_RATE20"] = drpatientinfo["PACKAGE_RATE20"].ToString();

                    pkgrate += "<br />" + drpatientinfo["PKG_CATEGORY20"].ToString() + "-" + drpatientinfo["PACKAGE_PROC20"].ToString() + " : " + drpatientinfo["PACKAGE_RATE20"].ToString() + " : " + drpatientinfo["PACKAGE_PROC20_NOOFSTAY"].ToString() + " : " + drpatientinfo["PACKAGE_PROC20_SUB_TOTAL"].ToString();

                    TR_Package20.Visible = true;
                    TxtPackage19.Text = drpatientinfo["PACKAGE_PROC20"].ToString();
                    TxtSelrate19.Text = drpatientinfo["PACKAGE_RATE20"].ToString();
                    txtPackage19_Count.Text = drpatientinfo["PACKAGE_PROC20_NOOFSTAY"].ToString();
                    lblPackage19_SubTotal.Text = drpatientinfo["PACKAGE_PROC20_SUB_TOTAL"].ToString();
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


                string[] Relation = drpatientinfo["RELATION"].ToString().Split('|');
                if (Relation.Length == 2)
                {
                    lblrelation.Text = Relation[1];
                }
                else
                {
                    lblrelation.Text = drpatientinfo["RELATION"].ToString(); ;
                }

                if (drpatientinfo["PR_INSCOMP"].ToString().Length > 3)
                {
                    LblInscompname.Text = GetIncompName(drpatientinfo["PR_INSCOMP"].ToString());
                }
                //Second Part

                lblaail.Text = drpatientinfo["ADAILMENT"].ToString();
                lblinjurycategory.Text = drpatientinfo["INJURYCATEGORY"].ToString();
                lbldurpail.Text = drpatientinfo["DURADALIMENT"].ToString();
                lblehpail.Text = drpatientinfo["EARHISOFAILMENT"].ToString();
                lblrcf.Text = drpatientinfo["RELAVENTCLINFIND"].ToString();
                lblpay.Text = drpatientinfo["ANYPREDIS"].ToString();
                lblbp.Text = drpatientinfo["BP"].ToString();
                lblcsv.Text = drpatientinfo["CSV"].ToString();
                lblrs.Text = drpatientinfo["RS"].ToString();
                lblpa.Text = drpatientinfo["PA"].ToString();
                lblprodiag.Text = drpatientinfo["PDIAGNOSIS1"].ToString();
                lblTemperature.Text = drpatientinfo["TEMPERATURE"].ToString();
                lblicd.Text = drpatientinfo["ICD1"].ToString();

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
                lblpltreat.Text = drpatientinfo["INVESTIGATION"].ToString();
                lblcpt.Text = drpatientinfo["CPTCODE1"].ToString();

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


                lbldiabet.Text = drpatientinfo["DIABETICS"].ToString();
                lblhyper.Text = drpatientinfo["HYPERTENSION"].ToString();
                lblheart.Text = drpatientinfo["HEARTDISEASE"].ToString();
                lblastama.Text = drpatientinfo["ASTHMA"].ToString();
                lblstd.Text = drpatientinfo["STD"].ToString();
                lblcopd.Text = drpatientinfo["copd"].ToString();
                lblothers.Text = drpatientinfo["preothers"].ToString();
                lblhosinfoothers.Text = drpatientinfo["othershosp"].ToString();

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


                CauseOfInjuryLBL.Text = drpatientinfo["CAUSEOFINJURY"].ToString();
                DateOfAccidentLBL.Text = drpatientinfo["DATEOFINJURY"].ToString();
                LblMLC.Text = drpatientinfo["MLC_NONMLC"].ToString();
                if (drpatientinfo["FIR"].ToString().ToLower() == "no")
                {
                    FIRLBL.Text = "No";
                }
                else
                {
                    FIRLBL.Text = "Yes";
                }

                AlcoholLBL.Text = drpatientinfo["ALCOHOL_DRUGS"].ToString();

                LBLIPNo.Text = drpatientinfo["IP_OPNO"].ToString();
                lbladate.Text = drpatientinfo["admdate"].ToString();
                lblddate.Text = drpatientinfo["ddate"].ToString();
                lblddate_lo.Text = drpatientinfo["ddate_lo"].ToString();
                lblFollowupDate.Text = drpatientinfo["followupdate"].ToString();
                lbldurstay.Text = drpatientinfo["durstay"].ToString();
                lblrtype.Text = drpatientinfo["roomtype"].ToString();
                lblmedicine.Text = drpatientinfo["medicine"].ToString();
                lblexpen.Text = drpatientinfo["serexpencies"].ToString();
                lbldoctor.Text = drpatientinfo["treatdoctor"].ToString();
                lblDocDesign.Text = drpatientinfo["treatdoctor_design"].ToString();
                lbldphone.Text = drpatientinfo["docphnno"].ToString();
                lbldfee.Text = drpatientinfo["DOCFEES"].ToString();
                lblicharge.Text = drpatientinfo["invcharges"].ToString();
                lbltcost.Text = drpatientinfo["treatmentcost"].ToString();
                lblcinwords.Text = drpatientinfo["TCInwords"].ToString();
                lblrqsttype.Text = drpatientinfo["hosprequest"].ToString();
                lblregistrationno.Text = drpatientinfo["patientid"].ToString();
                lbldoctor2.Text = drpatientinfo["treatdoctor2"].ToString();
                lblDocDesign2.Text = drpatientinfo["treatdoctor_design2"].ToString();
                lblregistrationno2.Text = drpatientinfo["DOCREGNO2"].ToString();
                lbldphone2.Text = drpatientinfo["docphnno2"].ToString();
                lbldoctor3.Text = drpatientinfo["treatdoctor3"].ToString();
                lblDocDesign3.Text = drpatientinfo["treatdoctor_design3"].ToString();
                lblregistrationno3.Text = drpatientinfo["DOCREGNO3"].ToString();
                lbldphone3.Text = drpatientinfo["docphnno3"].ToString();
                lblIcuDuration.Text = drpatientinfo["DURATION_STAY_ICU"].ToString();
                lblRoomDuration.Text = drpatientinfo["DURATION_STAY_ROOM"].ToString();

                LblPrmNumData.Text = drpatientinfo["PREM_RECIEPTNO"].ToString();
                LblMainMemberOccupation.Text = drpatientinfo["EMP_OCCUPATION"].ToString();
                LblPatOccupation.Text = drpatientinfo["PATIENT_OCCUPATION"].ToString();
                LblTelephone.Text = drpatientinfo["PATIENT_PHONE"].ToString();
                LblMainMemberIncomeData.Text = drpatientinfo["EMP_ANNUALINCOME"].ToString();

                LblPostalCode.Text = drpatientinfo["POSTCODE"].ToString();
                LblCity.Text = drpatientinfo["CITY"].ToString();
                ///LblMembCategory.Text = drpatientinfo["MEMBCATEGORY"].ToString();
                LblEmployerVillageData.Text = drpatientinfo["EMPLOYER_VILLAGE"].ToString();
                LblEmployerTalukData.Text = drpatientinfo["EMPLOYER_TALUK"].ToString();
                LblEmpDistrictData.Text = drpatientinfo["EMPLOYER_DISTRICT"].ToString();
                DateTime dTOKEN_VAL= DateTime.Now;
                if (DateTime.TryParseExact(drpatientinfo["TOKEN_VAL"].ToString(), "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out dTOKEN_VAL))
                {
                    LblTokenValData.Text = dTOKEN_VAL.ToString("dd/MM/yyyy");
                }
                else
                {
                    LblTokenValData.Text = drpatientinfo["TOKEN_VAL"].ToString();
                }

                    lblcasheet.Text = drpatientinfo["casesheet"].ToString();
                lblremarks.Text = drpatientinfo["casesheet"].ToString();
                lblrrent.Text = drpatientinfo["ROOMRENT"].ToString();
                lblsubmittime.Text = drpatientinfo["datetime2"].ToString();
                lblauthtime.Text = drpatientinfo["AUTHORIZEDTIME1"].ToString();
                NK48RefNo.Text = drpatientinfo["NK48BeneficiaryRefNo"].ToString();
                //lblPackageRate.Text = drpatientinfo["PACKAGE_PRO"].ToString() + " : " + drpatientinfo["PACKAGE_RATE"].ToString();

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

                //added on 11/06/2013 for cancel file upload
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

                if (drpatientinfo["preauthstatus"].ToString() == "VALIDATED")
                {
                    BtnCancel.Visible = false;
                    btnedit.Visible = false;
                }

                //Added by Nithya on 12/03/2014 - preAuth & claim validation - added EMERGENCY & RECONSIDER on 25/3/2014
                if (drpatientinfo["preauthstatus"].ToString() == "SUBMITTED" || drpatientinfo["preauthstatus"].ToString() == "ENHANCE" || drpatientinfo["preauthstatus"].ToString() == "INFO SUBMITTED" || drpatientinfo["preauthstatus"].ToString() == "EMERGENCY" || drpatientinfo["preauthstatus"].ToString() == "RECONSIDER")
                {
                    btnedit.Visible = false;
                }

                //until here
                ViewState["Packagename"] = drpatientinfo["PACKAGE_PRO"].ToString();
                ViewState["PackageRate"] = drpatientinfo["PACKAGE_RATE"].ToString();
                ViewState["historyid"] = drpatientinfo["HIST_TABLE_SIZE"].ToString();

                lblImplantName.Text = drpatientinfo["IMPLANTNAME"].ToString();

                string tpa = drpatientinfo["tpacode"].ToString().Trim();
                if (drpatientinfo["tparesponse"].ToString().Length > 3)
                {
                    lblapproovedamt.Text = drpatientinfo["APPAMOUNT"].ToString();
                    lblamtinwords.Text = drpatientinfo["APPAMOUNTWORDS"].ToString();
                    lblapproved.Text = drpatientinfo["APPROVEDBY"].ToString();
                    lblroomrent.Text = drpatientinfo["ROOMRENT_CAP"].ToString();
                    lblotherstp.Text = drpatientinfo["OTHERSTPA"].ToString();
                    lbltpaapproved.Text = drpatientinfo["tparesponse"].ToString();
                    //Commented and added By Raj Sharma on 27-12-2013: As Payer remarks was binding in High end consent remarks instead of remarks field.
                    //lblremarks.Text = drpatientinfo["REMARKSP"].ToString();
                    LblRemarks2.Text = drpatientinfo["REMARKSP"].ToString();
                    //End
                    lblauthorisation.Text = drpatientinfo["AUTHRIZATIONNO"].ToString();
                    lbldoctorsfee.Text = drpatientinfo["doctorfee"].ToString();

                    LblClaimno.Text = drpatientinfo["CLAIMNO"].ToString();
                    Lblfileno.Text = drpatientinfo["TPA_FILENO"].ToString();
                    LblICUCap.Text = drpatientinfo["ICUCAP"].ToString();

                    if (drpatientinfo["tparesponse"].ToString() == "CANCELLED")
                    {
                        BtnCancel.Visible = false;
                        btnedit.Visible = false;
                    }
                }
                else
                {
                    HelperBAL objhelperBal1 = new HelperBAL();
                    string[] tpaArray = new string[3];
                    tpaArray = objhelperBal1.GetPPNInt();
                    for (int i = 0; i < tpaArray.Length; i++)
                    {
                        if (tpa.Equals(tpaArray[i].Trim()))
                        {
                            btnedit.Visible = false;
                            BtnCancel.Visible = false;
                            break;
                        }
                    }


                    if (drpatientinfo["preauthstatus"].ToString() == "CANCEL")
                    {
                        BtnCancel.Visible = false;
                        btnedit.Visible = false;
                    }
                }
                string histid = histid = drpatientinfo["HIST_TABLE_SIZE"].ToString();
                //string tpa = drpatientinfo["pr_tpa"].ToString();
                if ((tpa.Contains("CGHS")) || (tpa.Contains("ECHS")))
                {
                    TRCGHS_RoomType.Visible = true;
                    TRCGHS1.Visible = true;
                    TRCGHS2.Visible = true;
                    LblTokenValid.Text = drpatientinfo["TOKEN_VAL"].ToString();
                    if (tpa.Contains("CGHS"))
                    {
                        LblTpaIDH.Text = "MUHCS ID";
                        LblDispClncH.Text = "CGHS Dispensary/Zonal Office";
                    }
                    else
                    {
                        LblTpaIDH.Text = "MUHCS ID";
                        LblDispClncH.Text = "ECHS Polyclinics";
                    }
                    LblAdvBy.Text = drpatientinfo["ADVISEDBY"].ToString();
                    if (drpatientinfo["PREAUTHSTATUS"].ToString().Trim().Equals("ACKNOWLEDGED"))
                    {
                        lbltpaapproved.Text = drpatientinfo["PREAUTHSTATUS"].ToString();
                    }

                    if (Cache["AllCGHSData"] == null)
                    {
                        ObjHealperBAL.GetCGHSECHSData();
                    }
                    DataTable Dispdt = (DataTable)Cache["AllCGHSData"];
                    foreach (DataRow dr in Dispdt.Rows)
                    {
                        if (dr["CGHSCODE"].ToString().Equals(drpatientinfo["DISP_CLINICS"].ToString()))
                        {
                            LblDispClnc.Text = dr["ADDRESS"].ToString();
                        }
                    }

                     //histid = drpatientinfo["HIST_TABLE_SIZE"].ToString();

                    ViewState["isvalidexist"] = "no";

                    dt1 = new DataTable();
                    dt1 = ObjPreAuthBAL.PreAuthValid(refno, histid);
                    if (dt1.Rows.Count > 0)
                    {
                        drpatientinfo = null;
                        drpatientinfo = dt1.Rows[0];
                        lblHigherRoomtype.Text = drpatientinfo["HIGH_ENTITLEMENT"].ToString();
                        string MemConReason = drpatientinfo["MEM_CONSENT"].ToString();
                        if (drpatientinfo["CONSENT_REASON"].ToString().Length > 2)
                        {
                            MemConReason = MemConReason + "-" + drpatientinfo["CONSENT_REASON"].ToString();
                        }
                        lblMemberConsentReason.Text = MemConReason;
                        ViewState["isvalidexist"] = "yes";
                        if (histid == "1")
                        {
                            if (drpatientinfo["ADMT_INTTIME"].ToString().Length > 5)
                            {
                                BtnAdmitCGHS.Visible = false;
                            }
                        }
                        else
                        {
                            BtnAdmitCGHS.Visible = false;
                        }
                    }
                    if (lblrqsttype.Text.Length > 3)
                    {
                        BtnAdmitCGHS.Visible = false;
                    }
                }
                else
                {
                    if (refno.Contains("T") == true) 
                    {
                        LblTpaIDH.Text = "MUHCS ID";
                    }
                    else
                    {
                        LblTpaIDH.Text = "MUHCS ID";
                    }
                }

                //=======Get the data from history table
                dt2 = new DataTable();
                dt2 = ObjPreAuthBAL.PreAuthHistoryData(refno);
                HistoryGridView.DataSource = dt2;
                HistoryGridView.DataBind();
                //====================================

                // FillHistoryGridView();
                if (lbltpaapproved.Text.Equals("REJECT", StringComparison.OrdinalIgnoreCase))
                {
                    string ISREVOKE = drpatientinfo["ISREVOKE"].ToString();
                    if (ISREVOKE == "1")
                    {
                        btnedit.Visible = false;
                    }
                    else
                        btnedit.Visible = true;
                }


                GetPackageProcDetails(refno, histid);
                //FillReportVediosGridView();
            }
            else
            {
                Session["msg"] = "Invalid Ref No.";
                Server.Transfer("HospitalPreauthInbox.aspx", false);
            }

            
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("display ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        finally
        {
            if (dt != null)
                dt.Dispose();
            if (dt1 != null)
                dt1.Dispose();
            if (dt1 != null)
                dt1.Dispose();

            ObjPreAuthBAL = null;
            ObjHealperBAL = null;
        }
    }

    protected void Download_Click()
    {
        byte[] returnFile = fBAL.downloadFiles("PREAUTH", GridViewShowUploadedFiles.SelectedRow.Cells[2].Text);   //added by Karthick on 15-12-2014 - file upload download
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
                Response.AddHeader("Content-Disposition", "attachment; filename=" + GridViewShowUploadedFiles.SelectedRow.Cells[2].Text);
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

    private void Downloadvedios_Click()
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

    private void HMISDownloadvideos_Click()
    {
        byte[] returnFile = fBAL.downloadFiles("PREAUTH", ViewState["refno"].ToString());   //added by Karthick on 15-12-2014 - file upload download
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
                Response.AddHeader("Content-Disposition", "attachment; filename=" + ViewState["refno"]);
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

    protected void FillHistoryGridView()
    {
        DataTable gridDt = new DataTable();
        DataTable dt = new DataTable();
        string refno = Convert.ToString(decrefno);
        gridDt.Columns.Add("uploadedfiles");
        gridDt.Columns.Add("remarks");
        dt = ObjPreAuthBAL.FillHistoryGridView(refno);

        //     if (dt.Rows.Count > 0)
        //     {
        //         DataRow Odr = dt.Rows[0];
        //         string[] FileUpload = new string[20];
        //         string[] remarksArr = new string[20];

        //         for (int i = 1; i < 21; i++)
        //         {
        //             string buff = Odr[i].ToString();
        //             int last = buff.LastIndexOf(@"\");
        //             int length = buff.Length;
        //             FileUpload[i - 1] = buff.Substring(last + 1, (length - last) - 1);
        //         }
        //         for (int i = 21; i <= 40; i++)
        //         {
        //             remarksArr[i - 21] = Odr[i].ToString();
        //         }
        //         for (int i = 0; i < FileUpload.Length; i++)
        //         {
        //             if (!((FileUpload[i] == null) || (FileUpload[i] == "")))
        //             {
        //                 string[] tempArr =  { FileUpload[i], remarksArr[i] };
        //                 gridDt.LoadDataRow(tempArr, true);
        //             }
        //         }
        //         GridViewShowUploadedFiles.DataSource = gridDt;
        //         GridViewShowUploadedFiles.DataBind();
        //FillReportVediosGridView(dt); //Added by Nithya on 28/3/2014 - upload video files
        //  }
        GridViewShowUploadedFiles.DataSource = dt;
        GridViewShowUploadedFiles.DataBind();

        if (dt.Rows.Count > 1)
        {
            //LbDownloadAll.Visible = true;
        }
    }

    protected void FillReportVediosGridView(DataTable dt)
    {
        DataTable gridDt = new DataTable();
        //DataTable dt = new DataTable(); //commented by Nithya on 28/3/2014 - upload video files
        string refno = Convert.ToString(decrefno);
        gridDt.Columns.Add("uploadedvediosfiles");
        gridDt.Columns.Add("remarks");
        //dt = ObjPreAuthBAL.FillHistoryGridView(refno); //commented by Nithya on 28/3/2014 - upload video files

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

    //private void postPreAuth_ReRequest(string requestDT)
    //{
    //    String progID;
    //    com.healthsprint.hsint.WebCOM iweb;
    //    StringWriter writer;
    //    XmlSerializer ser;
    //    string Userid = Session["userid"].ToString();
    //    string[] fnArr = new string[20];
    //    for (int i = 0; i < 20; i++)
    //    {
    //        fnArr[i] = "";
    //    }


    //    PreAuth pAuth = new PreAuth();
    //    string refNo = Convert.ToString(decrefno).Trim();
    //    try
    //    {

    //        string TPACode = Convert.ToString(ViewState["tpacode"]);
    //        pAuth.InstrumentType = "REREQUEST";

    //        pAuth.REFNO_Var = refNo;
    //        pAuth.PR_NAME_Var = lblpname.Text;
    //        pAuth.PR_AGE_Var = lblage.Text;

    //        pAuth.TPAZONE_Var = Convert.ToString(ViewState["tpazone"]);
    //        pAuth.PR_SEX_Var = lblsex.Text;
    //        pAuth.PR_CORP_Var = lblcorporate.Text;
    //        pAuth.PR_CORPID_Var = lblcid.Text;
    //        pAuth.PR_TPA_Var = lbltpa.Text;
    //        pAuth.PR_TPAID_Var = lbltpaid.Text;
    //        pAuth.PR_MOBILE_Var = lblmobile.Text;
    //        pAuth.PR_POLTYPE_Var = lblpoltype.Text;
    //        pAuth.PR_POLNO_Var = lblpolno.Text;
    //        pAuth.USERID_Var = Userid;
    //        pAuth.DATETIME_Var = requestDT;
    //        pAuth.PR_ADD_Var = lbladdr.Text;
    //        pAuth.PR_MAILID_Var = lblmail.Text;
    //        pAuth.EMPLOYEENAME_Var = lblempname.Text;
    //        string relation = lblrelation.Text;

    //        pAuth.RELATION_Var = relation;
    //        pAuth.TPACODE_Var = TPACode;

    //        pAuth.PR_CORPID_Var = lblcid.Text;
    //        string inscompcode = "";



    //        pAuth.INSCOMPANY_Var = inscompcode; //Newly Added
    //        pAuth.PACKAGENAME_Var = Convert.ToString(ViewState["Packagename"]);
    //        pAuth.PACKAGERATE_Var = Convert.ToString(ViewState["PackageRate"]);
    //        pAuth.IMPLANTNAME_Var = lblImplantName.Text;
    //        pAuth.TOKEN_VAL_Var = ""; //For CGHS
    //        pAuth.HOSPCODE_Var = Convert.ToString(Session["entitycode"]);
    //        pAuth.HOSPNAME_Var = Convert.ToString(Session["entityname"]);
    //        pAuth.IP_OPNO_Var = LBLIPNo.Text;
    //        pAuth.ADAILMENT_Var = lblaail.Text;
    //        pAuth.DURADALIMENT_Var = lbldurpail.Text;
    //        pAuth.EARHISOFAILMENT_Var = lblehpail.Text;
    //        pAuth.RELAVENTCLINFIND_Var = lblrcf.Text;
    //        pAuth.ANYPREDIS_Var = lblpay.Text;
    //        pAuth.PDIAGNOSIS1_Var = lblprodiag.Text;
    //        pAuth.ICD1_Var = lblicd.Text;
    //        pAuth.PDIAGNOSIS2_Var = LBLPDIAGNOSIS2.Text;
    //        pAuth.ICD2_Var = LBLICD2.Text;
    //        pAuth.PDIAGNOSIS3_Var = "";
    //        pAuth.ICD3_Var = "";
    //        pAuth.PDIAGNOSIS4_Var = "";
    //        pAuth.ICD4_Var = "";
    //        pAuth.PDIAGNOSIS5_Var = "";
    //        pAuth.ICD5_Var = "";
    //        pAuth.INVESTIGATION_Var = lblpltreat.Text;

    //        pAuth.CPTCODE1_Var = lblcpt.Text;
    //        pAuth.INTENSIVECARE_Var = LBLINTENSIVECARE.Text;
    //        pAuth.CPTCODE2_Var = LBLCPTCODE2.Text;
    //        pAuth.MEDICALMANGEMENT_Var = LBLMEDICALMANGEMENT.Text;
    //        pAuth.CPTCODE3_Var = LBLCPTCODE3.Text;
    //        pAuth.SURGICALMANAGEMENT_Var = LBLSURGICALMANAGEMENT.Text;
    //        pAuth.CPTCODE4_Var = LBLCPTCODE4.Text;
    //        pAuth.PROPOSEDOTHERS_Var = LBLPROPOSEDOTHERS.Text;
    //        pAuth.CPTCODE5_Var = LBLCPTCODE5.Text;
    //        pAuth.BP_Var = lblbp.Text;
    //        pAuth.CSV_Var = lblcsv.Text;
    //        pAuth.PA_Var = lblpa.Text;
    //        pAuth.RS_Var = lblrs.Text;


    //        string hyperten = lblhyper.Text;
    //        if (hyperten.Length > 200)
    //        {
    //            hyperten = hyperten.Substring(0, 200);
    //        }
    //        string diabetics = lbldiabet.Text;
    //        string heart = lblheart.Text;
    //        string copd = lblcopd.Text;
    //        string asthma = lblastama.Text;
    //        string std = lblstd.Text;
    //        string others = lblothers.Text;
    //        if (others.Length > 100)
    //        {
    //            others = others.Substring(0, 100);
    //        }

    //        pAuth.HYPERTENSION_Var = hyperten;
    //        pAuth.DIABETICS_Var = diabetics;
    //        pAuth.HEARTDISEASE_Var = heart;
    //        pAuth.COPD_Var = copd;
    //        pAuth.ASTHMA_Var = asthma;
    //        pAuth.STD_Var = std;
    //        pAuth.PREOTHERS_Var = others;


    //        pAuth.CAUSEOFINJURY_Var = CauseOfInjuryLBL.Text;
    //        pAuth.DATEOFINJURY_Var = DateOfAccidentLBL.Text;
    //        pAuth.FIR_Var = FIRLBL.Text;
    //        pAuth.ALCOHOL_DRUGS_Var = AlcoholLBL.Text;
    //        pAuth.G_Var = LBLG.Text;
    //        pAuth.P_Var = LBLP.Text;
    //        pAuth.L_Var = LBLL.Text;
    //        pAuth.A_Var = LBLA.Text;
    //        pAuth.LMP_Var = LBLLMP.Text;
    //        pAuth.EDD_Var = LBLEDD.Text;
    //        pAuth.EXPECTED_Var = LBLExpected.Text;
    //        string addate = lbladate.Text;

    //        pAuth.ADATE_Var = addate;
    //        pAuth.DDATE_Var = lblddate.Text;
    //        pAuth.DURSTAY_Var = lbldurstay.Text;

    //        string[] RoomType = lblrtype.Text.Split('|');
    //        string roomtyp = "";
    //        if (RoomType.Length == 3)
    //        {
    //            if (RoomType[0] != null)
    //            {
    //                roomtyp = RoomType[0];
    //            }
    //        }
    //        else
    //        {
    //            roomtyp = lblrtype.Text;
    //        }
    //        pAuth.ROOMTYPE_Var = roomtyp;

    //        pAuth.ROOMRENT_Var = lblroomrent.Text;
    //        pAuth.MEDICINE_Var = lblmedicine.Text;
    //        pAuth.SEREXPENCIES_Var = lblexpen.Text;
    //        pAuth.TREATDOCTOR_Var = lbldoctor.Text;
    //        pAuth.DOCPHNNO_Var = lbldphone.Text;
    //        pAuth.HOSPREQUEST_Var = "CANCEL";
    //        pAuth.DOCFEES_Var = lbldoctorsfee.Text;
    //        pAuth.INVCHARGES_Var = lblicharge.Text;
    //        pAuth.OTHERS_Var = lblhosinfoothers.Text;
    //        pAuth.TREATMENTCOST_Var = lbltcost.Text;
    //        pAuth.TCINWORDS_Var = lblcinwords.Text;
    //        pAuth.CASESHEET_Var = lblcasheet.Text;
    //        pAuth.PATIENTID_Var = lblregistrationno.Text;
    //        int hsize = Convert.ToInt32(ViewState["historyid"]) + 1;
    //        pAuth.HIST_TABLE_SIZE_Var = Convert.ToString(hsize);

    //        pAuth.PREAUTHSTATUS_Var = "CANCEL"; //at hospital       
    //        pAuth.TPARESPONSE_Var = null;
    //        pAuth.AUTHORIZEDTIME_Var = null;

    //        pAuth.TIMEDIFF_Var = "";

    //        string updateQuery = "";
    //        pAuth.File_Query = updateQuery;

    //        pAuth.FILE1_Var = fnArr[0];
    //        pAuth.FILE2_Var = fnArr[1];
    //        pAuth.FILE3_Var = fnArr[2];
    //        pAuth.FILE4_Var = fnArr[3];
    //        pAuth.FILE5_Var = fnArr[4];
    //        pAuth.FILE6_Var = fnArr[5];
    //        pAuth.FILE7_Var = fnArr[6];
    //        pAuth.FILE8_Var = fnArr[7];
    //        pAuth.FILE9_Var = fnArr[8];
    //        pAuth.FILE10_Var = fnArr[9];
    //        pAuth.FILE11_Var = fnArr[10];
    //        pAuth.FILE12_Var = fnArr[11];
    //        pAuth.FILE13_Var = fnArr[12];
    //        pAuth.FILE14_Var = fnArr[13];
    //        pAuth.FILE15_Var = fnArr[14];
    //        pAuth.FILE16_Var = fnArr[15];
    //        pAuth.FILE17_Var = fnArr[16];
    //        pAuth.FILE18_Var = fnArr[17];
    //        pAuth.FILE19_Var = fnArr[18];
    //        pAuth.FILE20_Var = fnArr[19];

    //        //new add field for mediassist integration
    //        pAuth.REMARKS1_Var = "";
    //        pAuth.REMARKS2_Var = "";
    //        pAuth.REMARKS3_Var = "";
    //        pAuth.REMARKS4_Var = "";
    //        pAuth.REMARKS5_Var = "";
    //        pAuth.REMARKS6_Var = "";
    //        pAuth.REMARKS7_Var = "";
    //        pAuth.REMARKS8_Var = "";
    //        pAuth.REMARKS9_Var = "";
    //        pAuth.REMARKS10_Var = "";
    //        pAuth.REMARKS11_Var = "";
    //        pAuth.REMARKS12_Var = "";
    //        pAuth.REMARKS13_Var = "";
    //        pAuth.REMARKS14_Var = "";
    //        pAuth.REMARKS15_Var = "";
    //        pAuth.REMARKS16_Var = "";
    //        pAuth.REMARKS17_Var = "";
    //        pAuth.REMARKS18_Var = "";
    //        pAuth.REMARKS19_Var = "";
    //        pAuth.REMARKS20_Var = "";

    //        pAuth.AMOUNT_Var = Convert.ToString(ViewState["Totalappamnt"]);
    //        pAuth.ADVISEDBY_var = "0";

    //        writer = new StringWriter();
    //        ser = new XmlSerializer(pAuth.GetType());
    //        ser.Serialize(writer, pAuth);

    //        iweb = new com.healthsprint.hsint.WebCOM();
    //        iweb.postPreAuth(TPACode, writer.ToString());

            
    //    }
    //    catch (System.Exception ex)
    //    {
    //        throw (ex);
    //    }
    //}

    private void CustomizeLabelHeader(string TPACodeY)
    {
        ObjHealperBAL = new HelperBAL();
        try
        {
            if (ObjHealperBAL.GetYeshswiniTPACode(TPACodeY))
            {
                lblemployer.Text = "Cooperative Society Name";
                lblcardholder.Text = "Main Member Name";
                LblTokenVal.Text = "Membership Date";
                // LblFamilyType_H.Text = "Poverty Line";

                LblEmployerVillage.Text = "Cooperative Society Village";
                LblEmployerTaluk.Text = "Cooperative Society Taluk";
                LblEmployerDistrict.Text = "Cooperative Society District";
                lblapproved.Visible = false;

                //  LbltpaidH.Text = "MUHCS ID";

                // Relation with Primary Insured/Main Member

                //TR_Occupation.Visible = true;
                TR_PrmNum.Visible = true;
                //LblPrmNum.Visible = true;
                //TxtPrmNum.Visible = true;
                //  TR_AnnualIncome.Visible = true;

                TR_EmpVillage.Visible = true;
                // LblEmployerTaluk.Visible = true;
                TR_EmpDistrict.Visible = true;
                // LblEmployerDistrict.Visible = true;
                // TxtEmployerDistrict.Visible = true;
                TR_RelevantClinical.Visible = false;
                TR_PEDComplication.Visible = false;
                TR_dueAlcohol.Visible = false;
                TR_BP0.Visible = false;
                TR_BP1.Visible = false;
                TR_BP.Visible = false;
                TR_PED.Visible = false;
            }
        }
        finally
        {
            ObjHealperBAL = null;
        }
    }

    private void ManageControlVisible()
    {
        //TR_Occupation.Visible = false;
        TD_PolicyTypeLbl.Visible = false;
        TD_PolicyTypeVal.Visible = false;
        Td_PrmNum.Visible = false;

        TR_ConsulrDrchg.Visible = false;
        TR_DutyDrChg.Visible = false;
        TR_RoomChg.Visible = false;
        TR_medicineChg.Visible = false;

        TR_SurgeonChg.Visible = false;
        TR_AnethesiaChg.Visible = false;
        TR_ImplantName.Visible = false;
        TR_BedSideChg.Visible = false;

        TR_ConSumeChg.Visible = false;
        TD_EmpidLbl.Visible = false;
        TD_EmpidVal.Visible = false;
    }

    private void CustomizeLabelText(string TPACodeY)
    {
        objWebFormMasterBAL = new WebFormMasterBAL();
        objLabelTextMasterBAL = new LabelTextMasterBAL();
        string formid = objWebFormMasterBAL.GetFormID("HospitalTPAResponse.aspx", "ppn/Hospital/ui/");
        if (formid.Length > 3)
        {
            string cachkey = "LabelText_" + formid + "_" + TPACodeY;
            if (HttpRuntime.Cache[cachkey] == null)
            {
                objLabelTextMasterBAL.GetLabelTextCache(formid, TPACodeY);
            }
            DataTable dt = (DataTable)HttpRuntime.Cache[cachkey];
            if (dt.Rows.Count > 0)
            {

                foreach (Control ctrl1 in this.Page.Master.FindControl("ContentPlaceHolder1").Controls)
                {

                    if (ctrl1 is Label)
                    {
                        DataRow[] dr = dt.Select(" WEBCONTROLID = '" + ctrl1.ID + "'");
                        if (dr.Length > 0)
                        {
                            DataRow row = dr[0];
                            ((Label)(ctrl1)).Text = Convert.ToString(row["CONTROLIDTEXT"]);
                        }
                    }
                    else if (ctrl1 is HtmlTableRow)
                    {
                        foreach (Control ctrl2 in ctrl1.Controls)
                        {
                            if (ctrl2 is HtmlTableCell)
                            {
                                foreach (Control ctrl3 in ctrl2.Controls)
                                {
                                    if (ctrl3 is Label)
                                    {
                                        DataRow[] dr = dt.Select(" WEBCONTROLID = '" + ctrl3.ID + "'");
                                        if (dr.Length > 0)
                                        {
                                            DataRow row = dr[0];
                                            ((Label)(ctrl3)).Text = Convert.ToString(row["CONTROLIDTEXT"]);
                                        }
                                    }
                                }
                            }

                        }

                    }
                    else if (ctrl1 is UpdatePanel)
                    {
                        foreach (Control ctrl2 in ctrl1.Controls)
                        {
                            if (ctrl2 is Control)
                            {
                                foreach (Control ctrl3 in ctrl2.Controls)
                                {
                                    if (ctrl3 is HtmlTableRow)
                                    {
                                        foreach (Control ctrl4 in ctrl3.Controls)
                                        {
                                            if (ctrl4 is HtmlTableCell)
                                            {
                                                foreach (Control ctrl5 in ctrl4.Controls)
                                                {
                                                    if (ctrl5 is Label)
                                                    {
                                                        DataRow[] dr = dt.Select(" WEBCONTROLID = '" + ctrl5.ID + "'");
                                                        if (dr.Length > 0)
                                                        {
                                                            DataRow row = dr[0];
                                                            ((Label)(ctrl5)).Text = Convert.ToString(row["CONTROLIDTEXT"]);
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }

                    }

                }
            }
        }
    }
    
    private void Download_Click(string filename)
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
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.alert('This file does not exist. !!');", true);
        }
    }

    private void FillCancelDdl()
    {
        objMasterTypeBAL = new MasterTypeBAL();
        DataTable dt = new DataTable();
        string mastertypeEntitycode = "HSPRINT";
        string mastertypecode = "CANCE";
        try
        {
            dt = objMasterTypeBAL.GetMasterTypeData(mastertypecode,mastertypeEntitycode);
            if (dt.Rows.Count > 0)
            {
                DdlCancelType.DataSource = dt;
                DdlCancelType.DataTextField = Convert.ToString(dt.Columns["MASTER_DATA"]);
                DdlCancelType.DataValueField = Convert.ToString(dt.Columns["MASTER_TYPE_DATA_ID"]);
                DdlCancelType.DataBind();
                DdlCancelType.Items.Insert(0, "Select Cancellation Type");
                DdlCancelType.Items[0].Value = "0";
            }
            else
            {
                DdlCancelType.Items.Insert(0, "Select Cancellation Type");
                DdlCancelType.Items[0].Value = "0";
            }
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("FillCancelDdl ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        finally
        {
            
        }
    }
    #endregion

    private void GetPackageProcDetails(string refno,string histid)
    {
        DataSet ds = new DataSet();
        try
        {
            string hid = string.Empty;

            //if (string.IsNullOrEmpty(dechid))
            //{
            // hid = "1";
            //}
            //else
            //{
            //    hid = dechid;

            //}
            string json = objModel_Common.GetPackageProcDetails(refno, histid);


            if (!string.IsNullOrEmpty(json))
            {
                
                ds = objCommon.ConvertJsonToDataSet(json);
                if (ds.Tables[2].Rows.Count > 0)
                {
                    DataTable dtpackage = new DataTable();
                    dtpackage = ds.Tables[2];
                    GridViewPackageDetails.DataSource = dtpackage;
                    GridViewPackageDetails.DataBind();
                }

                if (ds.Tables[0].Rows.Count > 0)
                {
                    DataTable dtdoctor = new DataTable();
                    dtdoctor = ds.Tables[0];
                    GridViewDoctorDetails.DataSource = dtdoctor;
                    GridViewDoctorDetails.DataBind();
                }
                if (ds.Tables[3].Rows.Count > 0)
                {
                    DataTable dtattachment = new DataTable();
                    dtattachment = ds.Tables[3];
                    GridViewShowUploadedFiles.DataSource = dtattachment;
                    GridViewShowUploadedFiles.DataBind();
                }

                //GridViewShowUploadedFiles.DataSource = dt;
                //GridViewShowUploadedFiles.DataBind();

                bool showBtnEdit = btnedit.Visible;  

                if (lbltpaapproved.Text.Equals("APPROVED", StringComparison.OrdinalIgnoreCase))
                {
                    if (ds.Tables.Count > 2 && ds.Tables[2].Columns.Contains("EnhancementApplicable"))
                    {
                        foreach (DataRow row in ds.Tables[2].Rows)
                        {
                            if (row["EnhancementApplicable"] != DBNull.Value &&
                                row["EnhancementApplicable"].ToString().Equals("No", StringComparison.OrdinalIgnoreCase))
                            {
                                showBtnEdit = false; 
                                break;
                            }
                        }
                    }
                    btnedit.Visible = showBtnEdit;
                }

            }
        }
        catch (HttpException ex)
        {
            Err_Text = ex.ToString();
            ShowMessage("", "", "", Err_Text);
            appErr.Err_Log_Write(" Network Connectivity ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");

        }
        catch (System.Data.Common.DbException ex)
        {
            Err_Text = ex.ToString();
            ShowMessage("", "", "", Err_Text);
            appErr.Err_Log_Write(ex.ToString() + " There seems to be Database Exception problem. Please Inform the IT Team !!");
        }
        catch (Exception ex)
        {
            Err_Text = ex.ToString();
            ShowMessage("", "", "", Err_Text);
            appErr.Err_Log_Write(ex.ToString() + " There seems to be an Exception. Please Inform the IT Team  !!");
        }

    }
}
