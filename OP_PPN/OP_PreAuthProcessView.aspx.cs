using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ICSharpCode.SharpZipLib.Zip;
using System.Globalization;
using iTextSharp.text.pdf;
using iTextSharp.text;
using System.IO;
using System.Threading;

public partial class OP_PPN_OP_PreAuthProcessView : System.Web.UI.Page
{
    #region PRIVATE FIELDS

    OPPreAuthBAL objOPPreAuthBAL = null;
    HelperBAL objHelperBAL = null;
    MasterVillageBAL objMasterVillageBAL = null;
    PreauthClaimsBAL objPreauthClaimsBAL = null;
    EnablePayerValidatorRoleBAL objEnablePayerValidatorRole = null;
    MasterCardBAL objMasterCardBAL = null;
    NewEntityBAL objNewEntityBAL = null;
    SMSEmailFooterMsgBAL objSMSEmailFooter = null;
    RoleAppLimitBAL objRoleAppLimit = null;
    OPPackageBAL OPPackageBAL = null;
    DownloadBAL fBAL = new DownloadBAL(); //added by Karthick on 15-12-2014 - file upload download
    UnZipFile objUnZipFile = new UnZipFile();
    PreAuthBAL objPreAuthBAL = null;
    PolicyBAL objPolicyBAL = null;
    string cmchistnPolicyNo = "116935";
    String TNEntitycode = "T_18193";
    string DemocmchistnPolicyNo = "117670";
    String DemoTNEntitycode = "T_19671";
    int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);
    MasterTypeBAL objMasterTypeBAL = null;
    //Added by Karthick Hiding error log from user on 16/03/2016
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    string specialCharError = "";
    int Uploadinmb = 0;
    int upload_filelength = Convert.ToInt32(ConfigurationManager.AppSettings["upload_filelength"]); // Added by karthi 04/05/2016
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    string decrefno = null;
    string dechistoryid = null;
    string bsiStrDate = HelperBAL.bsiStrDate;
    double bsiPolicySum = HelperBAL.bsiPolicySum;
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        string historyid = "";
        string userId = "";
        string refno = "";
        try
        {
            objHelperBAL = new HelperBAL();
            objMasterVillageBAL = new MasterVillageBAL();
            objPreauthClaimsBAL = new PreauthClaimsBAL();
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
                ViewState["upload_size"] = UploadFileMaxSize.ToString();
                ViewState["upload_filelength"] = upload_filelength.ToString();
                // Added by Karthi  on  28-04-2014
                Uploadinmb = ((UploadFileMaxSize / 1024) / 1024); 
                string userID = Convert.ToString(Session["userid"]);
                string entitytype = Convert.ToString(Session["entitytype"]);
                string userrole = Convert.ToString(Session["userRole"]);
                string entitycode = Convert.ToString(Session["entitycode"]);
                specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
                txtappamount.Attributes.Add("OnPaste", "javascript:return false;");
                txtappamount.Attributes.Add("autocomplete", "off");
                if (!IsPostBack)
                {
                    txtappamount.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                    hidPrevPre.Value = "0";
                    historyid = Convert.ToString(dechistoryid);
                    refno = Convert.ToString(decrefno);
                    if (refno.Length > 3 && refno.Length < 31)
                    {
                        if (objHelperBAL.CheckBlackList(refno))
                        {
                            Session["msg"] = "Invalid Ref No.";
                            if (userrole.ToLower().Contains("rtpcr"))
                            {
                                Server.Transfer("OP_PreAuthInbox_RTPCR.aspx", false);
                            }
                            else
                            {
                                Server.Transfer("OP_PreAuthInbox.aspx", false);
                            }
                        }
                        else
                        {
                            objOPPreAuthBAL = new OPPreAuthBAL();
                            if (decrefno != null)
                            {                                                   //Preauth History and Process Information
                                if (entitytype.Equals("D") || entitytype.Equals("H"))
                                {
                                    ImageButton1.Visible = false;
                                    //Added by Nithya on 5/10/2015 - process button validation
                                    btnReRequest.Visible = false;
                                    if (userrole.ToLower().Contains("preauthorizer"))
                                    {
                                        btnReRequest.Visible = true;
                                    }
                                }
                                else if (entitytype.Equals("T"))
                                {
                                    if (userrole.ToLower().Contains("viewer"))
                                    {
                                        preDocument.Visible = true;
                                        claimDocument.Visible = true;
                                        ImageButton1.Visible = false;
                                        btnReRequest.Visible = false;
                                        BtnCancel.Visible = false;
                                    }
                                    else if (userrole.ToLower().Contains("data"))
                                    {
                                        ImageButton1.Visible = false;
                                        btnReRequest.Visible = false;
                                    }
                                    else if (userrole.ToLower().Contains("validator"))
                                    {
                                        btnReRequest.Visible = false;
                                        ImageButton1.Visible = false;
                                        BtnClaimRem.Visible = true;
                                        BtnUnlock.Visible = true;
                                        TxtValidation.ReadOnly = false;
                                        ddlstatus.Enabled = false;
                                        txtAppRemarks.Disabled = true;
                                        BtnCancel.Visible = false;
                                    }
                                    else if (userrole.ToLower().Contains("approver"))
                                    {
                                        btnReRequest.Visible = false;
                                        ImageButton1.Visible = true;
                                        BtnClaimRem.Visible = false;
                                        BtnUnlock.Visible = true;
                                        TxtValidation.ReadOnly = true;
                                        ddlstatus.Enabled = true;
                                        TxtValidation.Enabled = false;
                                    }

                                    //LOCK
                                    if (!userrole.Contains("Viewer"))
                                    {
                                        double lockval = 0;
                                        DataTable gdt = new DataTable();
                                        string cachkey = entitycode + "PrauthClaimLock";
                                        if (Cache[cachkey] == null)
                                        {
                                            objPreauthClaimsBAL.PreauthClaimLockCache(entitycode);
                                        }
                                        gdt = (DataTable)Cache[cachkey];
                                        if (gdt.Rows.Count > 0)
                                        {
                                            lockval = Convert.ToDouble(gdt.Rows[0].ItemArray.GetValue(0));
                                        }
                                        cachkey = "PREAUTH" + refno + userrole;

                                        userID = Convert.ToString(Session["userid"]);
                                        if (Cache[cachkey] == null)
                                        {
                                            Cache.Insert(cachkey, userID, null, DateTime.Now.AddMinutes(lockval), TimeSpan.Zero);
                                            BtnUnlock.Visible = true;
                                        }
                                        else
                                        {
                                            string lockedby = Convert.ToString(Cache[cachkey]);
                                            if (lockedby != userID)
                                            {
                                                BtnUnlock.Visible = false;
                                                ImageButton1.Visible = false;
                                                BtnClaimRem.Visible = false;
                                                btnReRequest.Visible = false;
                                                LblLockedBy.Text = "Locked By: " + lockedby;
                                            }
                                            else
                                            {
                                                BtnUnlock.Visible = true;
                                            }

                                            lockedby = null;
                                        }
                                        userID = null;
                                        cachkey = null;
                                    }
                                    //LOCK


                                }
                            }
                            if (dechistoryid == null)
                            {
                                string cachekey = entitycode + "EnablePayerVillage";
                                if (Cache[cachekey] == null)
                                {
                                    objMasterVillageBAL.GetPayerVillage(entitycode);
                                }
                                string villageenable = Convert.ToString(Cache[cachekey]);
                                if (villageenable == "Y")
                                {
                                    TR_Village.Visible = true;
                                }
                                villageenable = null;

                                LBLRefId.Text = refno;
                                GetPreauthHistoryGrid(refno);
                                FillCancelDdlByValidator();
                                display(refno);
                                FillCancelDdl();                                
                            }                            
                        }
                        if (decrefno != null && dechistoryid != null)
                        {                                                           //Preauth History Information both TPA and Hospital entities
                            LBLRefId.Visible = false;
                            HyperLinkRefNo.Visible = true;
                            LBLhistoryid.Visible = true;
                            HyperLinkRefNo.Text = refno.ToString();
                            HyperLinkRefNo.NavigateUrl = QueryStringModule.Encrypt("OP_PreAuthProcessView.aspx?refno=" + refno  );
                            historyid = Convert.ToString(dechistoryid);
                            LBLRefId.Text = refno;
                            LBLhistoryid.Text = "PreAuth History Id:" + historyid;
                            BtnClaimRem.Visible = false;
                            ImageButton1.Visible = false;
                            btnReRequest.Visible = false;
                            GetPreauthHistoryGrid(refno);
                            DisplayHistoryInformation(refno, historyid);
                        }
                        /*-------------------Claims Head Lock (CMCHISTN)----------------------------*/
                        string ID = "";
                        string locked = "";
                        objPreAuthBAL = new PreAuthBAL();
                        DataTable dtref = new DataTable();
                        dtref = objPreAuthBAL.RefNoExists(refno);
                        if (dtref.Rows.Count > 0)
                        {
                            ID = dtref.Rows[0]["REFNO"].ToString();
                            locked = dtref.Rows[0]["LOCKEDBY"].ToString();
                        }
                        if (ID.Length > 3)
                        {
                            btnCaseWithHeld.Visible = true;
                            BtnClaimRem.Visible = false;
                            ImageButton1.Visible = false;
                            btnReRequest.Visible = false;
                            BtnCancel.Visible = false;
                            LblLockedBy.Text = "Case Withheld by " + locked;
                        }
                        string CaseRefno = "";
                        DataTable dtCaseHist = new DataTable();
                        dtCaseHist = objPreAuthBAL.CaseWithHeldExists(refno);
                        if (dtCaseHist.Rows.Count > 0)
                        {
                            CaseRefno = dtCaseHist.Rows[0]["REFNO"].ToString();
                        }
                        if (CaseRefno.Length > 3)
                        {
                            btnCaseWithHeld.Visible = true;
                        }
                        /*-------------------Claims Head Lock (CMCHISTN)----------------------------*/
                        if (decrefno != null)
                        {
                            triggerValidation("pageload"); //Added by Nithya on 29/05/2017
                        }
                        if (userrole.ToLower().Equals("op payercoordinator") || userrole.ToLower().Equals("op preauthorizer"))
                        {
                            HistoryGridView.Columns[6].Visible = false;
                        }
                    }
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
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    private void triggerValidation(string triggerType)
    {
        string refno = LBLRefId.Text.ToString();
        try
        {
            if (Session["userrole"] == null)
            {
                Response.Redirect(logoutUrlSession);
            }           
            else
            {
                string userrole = Session["userrole"].ToString();
                string entitycode = Session["entitycode"].ToString();
                string package = ViewState["PACKAGE_PRO"].ToString();
                string urn = Label1.Text.Trim();
                string rationcard = Label2.Text.Trim();
                string hospCode = ViewState["DCCODE"].ToString();

                string triggerMsg = string.Empty;
                triggerMsg = new PreAuthBAL().Trigger_Validation(triggerType, "dc-preauth", userrole, entitycode, refno, package, urn, rationcard, hospCode);

                if (!String.IsNullOrEmpty(triggerMsg))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + triggerMsg + "');", true);
                }
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            appErr.Err_Log_Write("triggerValidation ->  " + refno + "-" + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            appErr.Err_Log_Write("triggerValidation ->  " + refno + "-" + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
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
                        btnReRequest.Visible = false;
                        BtnClaimRem.Visible = false;
                        ImageButton1.Visible = false;
                        BtnCancel.Visible = false;
                        return;
                    }
                }
            }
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
            MessageLBL.Text = Err_Text;
            appErr.Err_Log_Write("GridViewShowUploadedFiles_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            MessageLBL.Text = Err_Text;
            appErr.Err_Log_Write("GridViewShowUploadedFiles_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void Download_Click()
    {
        try
        {
            byte[] returnFile = fBAL.downloadFiles("OPPREAUTH", GridViewShowUploadedFiles.SelectedRow.Cells[0].Text);   //added by Karthick on 15-12-2014 - file upload download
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
                //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('This file does not exist in the Server!!');", true);
                byte[] returnFileC = fBAL.downloadFiles("OPCLAIMS", GridViewShowUploadedFiles.SelectedRow.Cells[0].Text);
                if (returnFileC != null)
                {
                    string result = System.Text.Encoding.ASCII.GetString(returnFileC);
                    if (result.Equals("FileServerDown"))
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The server is busy. Please download the file after sometime.');", true);
                    }
                    else
                    {
                        Response.Clear();
                        Response.AddHeader("Content-Disposition", "attachment; filename=" + GridViewShowUploadedFiles.SelectedRow.Cells[0].Text);
                        Response.AddHeader("Content-Length", returnFileC.Length.ToString());
                        Response.ContentType = "application/octet-stream";
                        Response.BinaryWrite(returnFileC);
                        Response.End();
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.alert('This file does not exist.');", true);
                }
            }
        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            MessageLBL.Text = Err_Text;
            appErr.Err_Log_Write("Download_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            MessageLBL.Text = Err_Text;
            appErr.Err_Log_Write("Download_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    private void Download_Click(string filename)
    {
        byte[] returnFile = fBAL.downloadFiles("OPPREAUTH", filename);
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
            //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.alert('This file does not exist. !!');", true);
            byte[] returnFileC = fBAL.downloadFiles("OPCLAIMS", filename);
            if (returnFileC != null)
            {
                string result = System.Text.Encoding.ASCII.GetString(returnFileC);
                if (result.Equals("FileServerDown"))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The server is busy. Please download the file after sometime.');", true);
                }
                else
                {
                    Response.Clear();
                    Response.AddHeader("Content-Disposition", "attachment; filename=" + filename);
                    Response.AddHeader("Content-Length", returnFileC.Length.ToString());
                    Response.ContentType = "application/octet-stream";
                    Response.BinaryWrite(returnFileC);
                    Response.End();
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.alert('This file does not exist.');", true);
            }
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
            appErr.Err_Log_Write("lnkCancelfile_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("lnkCancelfile_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void BtnSaveYes_Click(object sender, EventArgs e)
    {
        try
        {
            string userrole = Convert.ToString(Session["userRole"]);
             if (userrole.ToLower().Contains("validator"))
                saveDataByValidator();
            else if (userrole.ToLower().Contains("approver"))
                saveDataByApprover();
        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            MessageLBL.Text = Err_Text;
            appErr.Err_Log_Write("BtnSaveYes_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            MessageLBL.Text = Err_Text;
            appErr.Err_Log_Write("BtnSaveYes_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void BtnSaveNo_Click(object sender, EventArgs e)
    {
        try
        {
            //Response.Redirect("OP_PreAuthInbox.aspx");
            string userrole = Convert.ToString(Session["userRole"]);
            if (userrole.ToLower().Contains("rtpcr"))
            {
                Response.Redirect("OP_PreAuthInbox_RTPCR.aspx");
            }
            else
            {
                Response.Redirect("OP_PreAuthInbox.aspx");
            }
        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            MessageLBL.Text = Err_Text;
            appErr.Err_Log_Write("BtnSaveNo_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            MessageLBL.Text = Err_Text;
            appErr.Err_Log_Write("BtnSaveNo_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }
    private void FillCancelDdlByValidator()
    {
        objMasterTypeBAL = new MasterTypeBAL();
        DataTable dt = new DataTable();
        string mastertypeEntitycode = "HSPRINT";
        string mastertypecode = "DCVAL";
        try
        {
            dt = objMasterTypeBAL.GetMasterTypeData(mastertypecode, mastertypeEntitycode);
            if (dt.Rows.Count > 0)
            {
                DdlCancellationType.DataSource = dt;
                DdlCancellationType.DataTextField = Convert.ToString(dt.Columns["MASTER_DATA"]);
                DdlCancellationType.DataValueField = Convert.ToString(dt.Columns["MASTER_TYPE_DATA_ID"]);
                DdlCancellationType.DataBind();
                DdlCancellationType.Items.Insert(0, "Select Cancellation Type");
                DdlCancellationType.Items[0].Value = "0";
            }
            else
            {
                DdlCancellationType.Items.Insert(0, "Select Cancellation Type");
                DdlCancellationType.Items[0].Value = "0";
            }
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("FillCancelDdlByValidator ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
        finally
        {

        }
    }
    private void FillCancelDdl()
    {
        objMasterTypeBAL = new MasterTypeBAL();
        DataTable dt = new DataTable();
        string mastertypeEntitycode = "HSPRINT";
        string mastertypecode = "DCCAN";
        try
        {
            dt = objMasterTypeBAL.GetMasterTypeData(mastertypecode, mastertypeEntitycode);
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
            appErr.Err_Log_Write("FillCancelDdl ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
        finally
        {

        }
    }

    protected bool FinalValidationCancel()
    {
        if (DdlCancelType.SelectedIndex == 0)
        {
            MessageLBL.Text = "Please Select Cancellation Type.";
            return false;
        }
        else if (TxtCancelRemarks.Text.Length < 3)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter Remarks.');", true);
            return false;
        }
        else if (TxtCancelRemarks.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtCancelRemarks.Text.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Remarks.";
            return false;
        }
        if (File1.PostedFile == null)
        {
            MessageLBL.Text = "Please Upload Cancellation File.";
        }
        if (File1.PostedFile.FileName.Length > upload_filelength)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The fileName " + File1.PostedFile.FileName + " length should be less than or equal to " + upload_filelength + ". Please rename and upload... ');", true);
            return false;
        }
        if ((File1.PostedFile.ContentLength > 0) && (File1.PostedFile.ContentLength < UploadFileMaxSize))
        {
            //string fileExt = System.IO.Path.GetExtension(File1.PostedFile.FileName);
            if (objUnZipFile.CheckFileExtension(File1) == false)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Only pdf, jpg and jpeg File Format is Allowed. Please check file " + File1.PostedFile.FileName + ".');", true);
                return false;
            }
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('File cannot be uploaded...Size should be less than " + Uploadinmb + " MB.');", true);
            return false;
        }

        return true;
    }
    protected void BtnCancelPreauth_Click(object sender, EventArgs e)
    {
        if (!(FinalValidationCancel()))
        {
            return;
        }
        decimal appamt = 0;
        string userid = Convert.ToString(Session["userid"]).Trim();
        objOPPreAuthBAL = new OPPreAuthBAL();
        string msg = "";
        string refno = decrefno.ToString();
        string cancellationtype = "";
        string SaveLocationDir = fBAL.getUploadPath("OPPREAUTH"); //added by Karthick on 15-12-2014 - file upload download
        string SaveLocation = "";
        try
        {
            if (DdlCancelType.SelectedIndex > 0)
            {
                cancellationtype = DdlCancelType.SelectedItem.Text;
            }

            string remarks = TxtCancelRemarks.Text.Trim();
            if (remarks.Length > 1000)
            {
                remarks = remarks.Substring(0, 1000);
            }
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

            objOPPreAuthBAL.CancelPreauth(refno, appamt, userid, remarks, strCancelFile, cancellationtype);
            string packageall = string.Empty;
                                    if (!string.IsNullOrEmpty(ViewState["PACKAGE_PRO"].ToString()))
                                    {
                                        packageall = "'" + ViewState["PACKAGE_PRO"].ToString() + "'";
                                    }
                                    if (!string.IsNullOrEmpty(Convert.ToString(ViewState["PACKAGE_PROC2"])))
                                    {
                                        packageall += ",'" + ViewState["PACKAGE_PROC2"].ToString() + "'";
                                    }
                                    if (!string.IsNullOrEmpty(Convert.ToString(ViewState["PACKAGE_PROC3"])))
                                    {
                                        packageall += ",'" + ViewState["PACKAGE_PROC3"].ToString() + "'";
                                    }
                                    if (!string.IsNullOrEmpty(Convert.ToString(ViewState["PACKAGE_PROC4"])))
                                    {
                                        packageall += ",'" + ViewState["PACKAGE_PROC4"].ToString() + "'";
                                    }
                                    if (!string.IsNullOrEmpty(Convert.ToString(ViewState["PACKAGE_PROC5"])))
                                    {
                                        packageall += ",'" + ViewState["PACKAGE_PROC5"].ToString() + "'";
                                    }

                                    if (!string.IsNullOrEmpty(Convert.ToString(ViewState["PACKAGE_PROC6"])))
                                    {
                                        packageall += ",'" + ViewState["PACKAGE_PROC6"].ToString() + "'";
                                    }
                                    if (!string.IsNullOrEmpty(Convert.ToString(ViewState["PACKAGE_PROC7"])))
                                    {
                                        packageall += ",'" + ViewState["PACKAGE_PROC7"].ToString() + "'";
                                    }
                                    if (!string.IsNullOrEmpty(Convert.ToString(ViewState["PACKAGE_PROC8"])))
                                    {
                                        packageall += ",'" + ViewState["PACKAGE_PROC8"].ToString() + "'";
                                    }
                                    if (!string.IsNullOrEmpty(Convert.ToString(ViewState["PACKAGE_PROC9"])))
                                    {
                                        packageall += ",'" + ViewState["PACKAGE_PROC9"].ToString() + "'";
                                    }
                                    if (!string.IsNullOrEmpty(Convert.ToString(ViewState["PACKAGE_PROC10"])))
                                    {
                                        packageall += ",'" + ViewState["PACKAGE_PROC10"].ToString() + "'";
                                    }
            int flag = objOPPreAuthBAL.GetPackageForAutoApproval(packageall);
                                    //string[] strFirstSubmitDate = lblFirstSubmitTime.Text.Split(' ');
                                    DateTime fDate1;
                                    string fPreauthDate1 = ConfigurationManager.AppSettings["DCAUTOAPPROVEDDATE"].ToString();// "26/07/2021";
                                    if (DateTime.TryParseExact(fPreauthDate1, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out fDate1))
                                    {
                                    }
                                    if (flag > 0)
                                    {
                                        string isexist = "NO";
                                        int hsid = Convert.ToInt32(ViewState["hid"]);
                                        string hsid1 = Convert.ToString(hsid + 1);
                                        objOPPreAuthBAL.Preauth_SaveBy_Validator(refno, hsid1, "system", remarks, "VALIDATED", "", isexist);
                                       
                                    }
                                    msg = "Preauth Cancel Request for " + lblpname.Text + " with refno " + refno + " has been submitted.";
        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
        finally
        {
            Session["msg"] = msg;
            //Response.Redirect("OP_PreAuthInbox.aspx", false);

            string userrole = Convert.ToString(Session["userRole"]);
            if (userrole.ToLower().Contains("rtpcr"))
            {
                Response.Redirect("OP_PreAuthInbox_RTPCR.aspx", false);
            }
            else
            {
                Response.Redirect("OP_PreAuthInbox.aspx", false);
            }
        }
    }

    protected void BtnClaimRem_Click(object sender, EventArgs e)
    {
        bool isEnrolment = false;
        if (hidEnrolmentType.Value.ToString() == "0" || hidEnrolmentType.Value.ToString() == "6")
        {
            isEnrolment = true;
            ModalPopupSave.Show();
        }

        if (isEnrolment == false)
            saveDataByValidator();
    }

    protected bool FinalValidationValidator()
    {
        if (LBLauthNo.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(LBLauthNo.Text.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Authorization No.";
            return false;
        }
        else if (TxtClaimno.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtClaimno.Text.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Claim No.";
            return false;
        }
        else if (TxtFileNo.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtFileNo.Text.Trim()))
        {
            MessageLBL.Text = specialCharError + " in File No.";
            return false;
        }
        else if (txtappamount.Text.Trim().Length > 0 && !objHelperBAL.checkNumeric(txtappamount.Text.Trim()))
        {
            MessageLBL.Text = "Please Enter Approved Amount in Numbers.";
            return false;
        }
        else if (txtappinwords.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtappinwords.Value.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Approved Amount in words.";
            return false;
        }
        else if (TxtValidation.Text.Length < 5)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter Validation Remarks.');", true);
            return false;
        }
        else if (TxtValidation.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtValidation.Text.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Validation Remarks.";
            return false;
        }
        else if (hidPrevPre.Value.Equals("0"))
        {
            hidPrevPre.Value = "1";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Check for the \"Previous Claims\" link for previous related Claims.');", true);
            return false;
        }
        else if (ViewState["NOMSG"].Equals("N"))
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please read the intenal message then try to submit..');", true);
            return false;
        }
        return true;
    }

    protected void saveDataByValidator()
    {
        DataTable dt = null;
        string validatorid = "";
        string hid = Convert.ToString(ViewState["hid"]).Trim();
        string refno = LBLRefId.Text.Trim();
        string userrole = Convert.ToString(Session["userRole"]);
        string entitycode = Convert.ToString(Session["entitycode"]);
        string userid = Session["userid"].ToString();
        objOPPreAuthBAL = new OPPreAuthBAL();
        try
        {
            if (userrole.ToLower().Contains("validator") && FinalValidationValidator())
            {
                bool isupdate = false;
                string cancelType = DdlCancellationType.SelectedValue != "0" ? DdlCancellationType.SelectedItem.Text : "";
                string valRemarks = TxtValidation.Text.Trim();
                if (valRemarks.Length > 1000)
                {
                    valRemarks = valRemarks.Substring(0, 1000);
                }
                if (valRemarks.Length > 5)
                {
                    dt = objOPPreAuthBAL.GetRefNOValidatorID(refno, hid);
                    if (dt.Rows.Count > 0)
                    {
                        DataRow row = dt.Rows[0];
                        validatorid = row["VID"].ToString();
                    }
                    if (validatorid.Length > 2)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Validation Remarks has already been Updated.');", true);
                    }
                    else if (DdlCancellationType.SelectedValue == "0" && lblreqtypeh.Text == "CANCEL") //Added by Nithya on 4/11/2015
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select Cancellation Type.');", true);
                    }
                    else
                    {
                        string isexist = Convert.ToString(ViewState["isvalidexist"]);
                        string severity = RadSeverity.SelectedValue;
                        valRemarks = severity + ": " + valRemarks;
                        //objOPPreAuthBAL.UpdateInsertCGHSPreauthValidation(userid, valRemarks, refno, hid, isexist, cancelType);
                        string preauth_status = "";
                        if ((entitycode.Contains("CGHS")) || (entitycode.Contains("ECHS")))
                        {
                            preauth_status = "ACKNOWLEDGED";
                        }
                        else
                        {
                            preauth_status = "VALIDATED";
                        }

                        //objOPPreAuthBAL.UpdateInsertTPADetailsHistoryTable(preauth_status, refno, hid, cancelType);
                        objOPPreAuthBAL.Preauth_SaveBy_Validator(refno, hid, userid, valRemarks, preauth_status, cancelType, isexist);
                        isupdate = true;
                        if (isupdate)
                        {
                            ViewState["isvalidexist"] = "yes";
                            Session["msg"] = "Validation Remarks for " + lblpname.Text + " is Updated.";
                            //Response.Redirect("OP_PreAuthInbox.aspx", false);
                            if (userrole.ToLower().Contains("rtpcr"))
                            {
                                Response.Redirect("OP_PreAuthInbox_RTPCR.aspx", false);
                            }
                            else
                            {
                                Response.Redirect("OP_PreAuthInbox.aspx", false);
                            }
                        }
                        else
                        {
                            MessageLBL.Text = "Validation Remarks cannot be Updated...Please Check the data and try again.";
                        }


                    }
                }
                else
                {
                    MessageLBL.Text = "Please Enter Claims Validation Remarks.";
                }
            //}
            }


        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            MessageLBL.Text = Err_Text;
            appErr.Err_Log_Write("saveDataByValidator ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            MessageLBL.Text = Err_Text;
            appErr.Err_Log_Write("saveDataByValidator ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    protected void ImageButton1_Click(object sender, EventArgs e)
    {
        bool isEnrolment = false;
        if (hidEnrolmentType.Value.ToString() == "0" || hidEnrolmentType.Value.ToString() == "6")
        {
            isEnrolment = true;
            ModalPopupSave.Show();
        }

        if (isEnrolment == false)
            saveDataByApprover();
    }
    protected bool FinalValidationApprover()
    {

        //Payer sum 100000
        string format = "dd/MM/yyyy";
        DateTime fDate;
        string[] strFirstSubmitDate = lblFirstSubmitTime.Text.Split(' ');
        string fPreauthDate = strFirstSubmitDate[0];

        if (DateTime.TryParseExact(fPreauthDate, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out fDate))
        {
        }
        DateTime bsiDate;
        if (DateTime.TryParseExact(bsiStrDate, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out bsiDate))
        {
        }

        if (fDate < bsiDate)
        {
            double dblTotalClaimed = 0;
            double dblAppAmount = 0;
            double PackageBuffer = 0;
            double BalanceAmount = 0;

            if (Double.TryParse(hidPackageRateBuffer.Value.Trim().ToString(), out PackageBuffer))
            {
                PackageBuffer = Convert.ToDouble(hidPackageRateBuffer.Value.Trim().ToString());
            }
            if (Double.TryParse(hidTotalClaimed.Value.Trim().ToString(), out dblTotalClaimed))
            {
            }
            if (Double.TryParse(txtappamount.Text.ToString(), out dblAppAmount))
            {
            }

            if ((bsiPolicySum + PackageBuffer) < (dblTotalClaimed + dblAppAmount))
            {
                if (chkFirstSubmitTime.Checked == false)
                {
                    MessageLBL.Text = "Total Approved Amount is exceeding the basic sum assured " + bsiPolicySum + ". Kindly verify the preauth first submission date.";
                    return false;
                }
            }

        }
        ///////////////////

        if (LBLauthNo.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(LBLauthNo.Text.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Authorization No.";
            return false;
        }
        else if (TxtClaimno.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtClaimno.Text.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Claim No.";
            return false;
        }
        else if (TxtFileNo.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtFileNo.Text.Trim()))
        {
            MessageLBL.Text = specialCharError + " in File No.";
            return false;
        }
        else if (txtappamount.Text.Trim().Length > 0 && !objHelperBAL.checkNumeric(txtappamount.Text.Trim()))
        {
            MessageLBL.Text = "Please Enter Approved Amount in Numbers.";
            return false;
        }
        else if (txtappinwords.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtappinwords.Value.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Approved Amount in words.";
            return false;
        }
        else if (ddlstatus.SelectedIndex == 0)
        {
            MessageLBL.Text = "Please select a status type.";
            return false;
        }
        if ((ddlstatus.SelectedValue == "1") || (ddlstatus.SelectedValue == "3") || (ddlstatus.SelectedValue == "14"))
        {
            if (txtAppRemarks.Value.Length < 1)
            {
                MessageLBL.Text = "Please enter remarks.";
                return false;
            }
            if (txtAppRemarks.Value.Length > 1 && !objHelperBAL.checkSpecialChar(txtAppRemarks.Value.Trim()))
            {
                MessageLBL.Text = specialCharError + " in Approver Remarks.";
                return false;
            }
        }        
        if (txtAppRemarks.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtAppRemarks.Value.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Approver Remarks.";
            return false;
        }
        else if (hidPrevPre.Value.Equals("0"))
        {
            hidPrevPre.Value = "1";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Check for the \"Previous Claims\" link for previous related Claims.');", true);
            return false;
        }
        else if (ViewState["NOMSG"].Equals("N"))
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please read the intenal message then try to submit..');", true);
            return false;
        }
        return true;
    }

    protected void saveDataByApprover()
    {
        string pmjayDateFormat = "yyyy-MM-dd HH:mm:ss";
        string trnDate = DateTime.Now.ToString(pmjayDateFormat);
        DataTable dt = null;
        try
        {
            if (!(FinalValidationApprover()))
            {
                return;
            }
            objOPPreAuthBAL = new OPPreAuthBAL();
            objEnablePayerValidatorRole = new EnablePayerValidatorRoleBAL();
            objNewEntityBAL = new NewEntityBAL();
            objSMSEmailFooter = new SMSEmailFooterMsgBAL();
            string issms = "N";
            string pisEnable_flag = "N";
            string message = "";
            string refno = "";
            string subject = "";
            string tparesponse = "";
            string userID = "";
            string totalAppAmt = "";
            refno = decrefno;
            userID = Session["userid"].ToString();
            string entitycode = Session["entitycode"].ToString();
            string authno = LBLauthNo.Text.Trim();
            string Claimno = TxtClaimno.Text.ToString();
            string appinwords = "";
            string polno = "";
            string inscomp_code = "";
            //string cghszone = "";
            if (authno.Length > 25)
            {
                authno = authno.Substring(0, 25);
            }
            string payerremarks = txtAppRemarks.Value.Trim();
            if (payerremarks.Length > 4000)
            {
                payerremarks = payerremarks.Substring(0, 4000);
            }
            string patient_name = lblpname.Text.Trim();
            string hosp_name = Lblprovider.Text.Trim();
            string patient_TPA = Session["entityname"].ToString();
            dt = objOPPreAuthBAL.GetPreAuthResponseAmount(refno);
            string preauthstatus = string.Empty;           
            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                ViewState["totalAppAmt"] = row["totalappamount"].ToString();
                totalAppAmt = row["totalappamount"].ToString();
                tparesponse = row["tparesponse"].ToString();
                preauthstatus = row["PREAUTHSTATUS"].ToString();
            }
            if (tparesponse.Length == 0 && preauthstatus.ToUpper() != "VALIDATED")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Case is not Validated.');", true);
            }
            else if (tparesponse.Length > 3)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Request has already been processed.');", true);
            }
            #region
            else
            {
                bool execute = true;
                if (ddlstatus.SelectedIndex == 0)
                {
                    MessageLBL.Text = "Please select a status type.";
                    execute = false;
                }
                #region
                if ((ddlstatus.SelectedItem.Text.Trim() == "APPROVED") || (ddlstatus.SelectedItem.Text.Trim() == "ENHANCED") || (ddlstatus.SelectedItem.Text.Trim() == "EMERGENCY APPROVED"))
                {
                    decimal appamt = 0;
                    if (txtappamount.Text == "")
                    {
                        MessageLBL.Text = "Please enter approved/enhanced amount.";
                        execute = false;
                    }
                    else
                    {
                        long result1;
                        long balamt;
                        if (Int64.TryParse(txtappamount.Text.Trim(), out result1))
                        {
                            appamt = Convert.ToDecimal(txtappamount.Text);
                            decimal result;
                            if (appamt <= 0)
                            {
                                MessageLBL.Text = "Approved/Enhanced Amount should be greater than 0.";
                                execute = false;
                            }
                            else if (Decimal.TryParse(lbltcost.Text.Trim(), out result))
                            {
                                if (appamt > Convert.ToDecimal(lbltcost.Text.Trim()))
                                {
                                    MessageLBL.Text = "Approved/Enhanced Amount cannot Exceed the Requested Amount.";
                                    execute = false;
                                }
                            }
                            if (long.TryParse(lblPkgBuffer.Text.Trim(), out balamt)) //Added by Nithya on 21/09/2015 - Remaining Amount Validation
                            {
                                if (appamt > balamt)
                                {
                                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Approved Amount cannot Exceed the Remaining Amount.');", true);
                                    execute = false;
                                }
                            }

                            string cachekey = "PISEnable_" + entitycode;
                            if (Cache[cachekey] == null)
                            {
                                objEnablePayerValidatorRole.isPayerPlatformEnable(entitycode);
                            }
                            bool isPISEnable = (bool)Cache[cachekey];
                            if (isPISEnable)
                            {
                                pisEnable_flag = "Y";
                                string remamt = TxtHidRemAmt.Value.Trim();
                                string validMember_policy = LblMember_PolicyValid.Text.Trim();  
                                if (remamt.Length > 0)
                                {
                                    if (Decimal.TryParse(remamt, out result))
                                    {
                                        if (appamt > result)
                                        {
                                            MessageLBL.Text = "Approved/Enhanced Amount cannot Exceed the Remaining Amount.";
                                            execute = false;
                                        }
                                        else if ((validMember_policy.Contains("No")) || (validMember_policy.Contains("Expired")))
                                        {
                                            MessageLBL.Text = "You Cannot Approve This Case as Member is Invalid or Policy Expired.";
                                            execute = false;
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                            MessageLBL.Text = "Enter Approved/Enhanced Amount in Numbers.";
                            execute = false;
                        }
                    }
                }
                #endregion

                if ((ddlstatus.SelectedItem.Text.Trim() == "NEED MORE INFO") || (ddlstatus.SelectedItem.Text.Trim() == "ENHANCE-DENIED") || (ddlstatus.SelectedItem.Text.Trim() == "NOT ENTITLED") || (ddlstatus.SelectedItem.Text.Trim() == "CANCELLED") || (ddlstatus.SelectedItem.Text.Trim() == "DENIED"))
                {
                    txtappamount.Text = null;
                    txtappinwords.Value = "Zero Only";
                    //appAmt =  txtappamount.Text;
                    appinwords = txtappinwords.Value;
                }

                if (execute)
                {
                    if (CheckApprovalLimit())
                    {
                        bool emailSend = false;
                        #region
                        try
                        {
                            lblauthtime.Text = System.DateTime.Now.ToString();
                            //date();

                            string ddl = Convert.ToString(ddlstatus.SelectedItem);

                            Decimal appAmt = 0;
                            if (txtappamount.Text == "")
                            {
                                txtappinwords.Value = "Zero Only";
                            }
                            else if (txtappamount.Text != "")
                            {
                                appAmt = Convert.ToDecimal(txtappamount.Text);
                                appinwords = txtappinwords.Value.Trim();
                            }

                            Decimal totalAmt = Convert.ToDecimal(totalAppAmt);
                            totalAmt = (totalAmt + appAmt);
                            totalAppAmt = totalAmt.ToString();
                            if (ddlstatus.SelectedItem.Text.Trim() == "CANCELLED" || ddlstatus.SelectedItem.Text.Trim() == "DENIED")
                            {
                                totalAmt = 0;
                                totalAppAmt = "0";
                            }
                            string timeNow = DateTime.Now.ToString();
                            #region


                            #region PmJay Transaction
                            string jsonPmjay = string.Empty;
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
                                PmJayTranBO.hospitalId = ViewState["DCCODE"] != null ? ViewState["DCCODE"].ToString() : string.Empty;
                                PmJayTranBO.nhpmBeneficiaryId = Label1.Text.Trim();
                                PmJayTranBO.nhpmBeneficiarySrcId = Label2.Text.Trim();
                                PmJayTranBO.nhpmSchemeRenewalId = Label1.Text.Trim();
                                PmJayTranBO.nhpmBeneficiaryFamilyId = Label1.Text.Trim();
                                PmJayTranBO.nhpmPatientName = lblpname.Text.Trim();
                                PmJayTranBO.nhpmPatientAge = lblage.Text.Trim();
                                PmJayTranBO.nhpmPatientGender = lblsex.Text.Trim();
                                PmJayTranBO.nhpmDiagnosisCode = string.Empty;
                                PmJayTranBO.nhpmDiagnosisName = string.Empty; //lblprodiag.Text.Trim();

                                string format = "dd/MM/yyyy";
                                DateTime aDate;
                                string addate = lbladate.Text;
                                if (DateTime.TryParseExact(addate, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out aDate))
                                {
                                }
                                PmJayTranBO.admissionDate = aDate.ToString(pmjayDateFormat);
                                PmJayTranBO.treatmentDate = aDate.ToString(pmjayDateFormat);                               
                                PmJayTranBO.dischargeDate = aDate.ToString(pmjayDateFormat);

                                PmJayTranBO.treatingDoctorRegNo = lbltreatdcoregno.Text.Trim();
                                PmJayTranBO.treatingDoctorName = lbldoctor.Text.Trim();
                                PmJayTranBO.treatingDoctorQualification = string.Empty;
                                PmJayTranBO.trnAmount = txtappamount.Text.Trim();
                                PmJayTranBO.trnStatus = ObjPmJayBAL.getPmJayTransactionStatus("PREAUTH", ddl.Trim());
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

                                PmJayTranBO.PACKAGE_PROC6 = ViewState["PACKAGE_PROC6"] != null ? ViewState["PACKAGE_PROC6"].ToString() : string.Empty;
                                PmJayTranBO.PACKAGE_RATE6 = ViewState["PACKAGE_RATE6"] != null ? ViewState["PACKAGE_RATE6"].ToString() : "0";
                                PmJayTranBO.PACKAGE_PROC7 = ViewState["PACKAGE_PROC7"] != null ? ViewState["PACKAGE_PROC7"].ToString() : string.Empty;
                                PmJayTranBO.PACKAGE_RATE7 = ViewState["PACKAGE_RATE7"] != null ? ViewState["PACKAGE_RATE7"].ToString() : "0";
                                PmJayTranBO.PACKAGE_PROC8 = ViewState["PACKAGE_PROC8"] != null ? ViewState["PACKAGE_PROC8"].ToString() : string.Empty;
                                PmJayTranBO.PACKAGE_RATE8 = ViewState["PACKAGE_RATE8"] != null ? ViewState["PACKAGE_RATE8"].ToString() : "0";
                                PmJayTranBO.PACKAGE_PROC9 = ViewState["PACKAGE_PROC9"] != null ? ViewState["PACKAGE_PROC9"].ToString() : string.Empty;
                                PmJayTranBO.PACKAGE_RATE9 = ViewState["PACKAGE_RATE9"] != null ? ViewState["PACKAGE_RATE9"].ToString() : "0";
                                PmJayTranBO.PACKAGE_PROC10 = ViewState["PACKAGE_PROC10"] != null ? ViewState["PACKAGE_PROC10"].ToString() : string.Empty;
                                PmJayTranBO.PACKAGE_RATE10 = ViewState["PACKAGE_RATE10"] != null ? ViewState["PACKAGE_RATE10"].ToString() : "0";

                                PmJayTranBO.tpaCode = entitycode;
                                PmJayTranBO.userId = userID;
                                PmJayTranBO.cmchistnStatus = ddl.Trim();

                                jsonPmjay = ObjPmJayBAL.getTransactionJson(PmJayTranBO);
                            }
                            #endregion

                            try
                            {
                                string verifyFirstPreauthSubmit = chkFirstSubmitTime.Checked == true ? "Y" : "N";
                                string pmjay_reff_no = objOPPreAuthBAL.TPAResponseNew(entitycode, authno, payerremarks, ddl, appAmt.ToString(), appinwords, userID, totalAmt.ToString(), refno, polno, inscomp_code,Claimno, verifyFirstPreauthSubmit, PmJayTranBO, jsonPmjay, trnDate);
                                if (pmjay_reff_no.Length > 0)
                                {
                                    ObjPmJayBAL.testTransactionService("PREAUTH_DC", PmJayTranBO, pmjay_reff_no);
                                }
                                emailSend = true;
                                if (ddlstatus.SelectedItem.Text == "APPROVED")
                                {
                                    string packageall = string.Empty;
                                    if (!string.IsNullOrEmpty(ViewState["PACKAGE_PRO"].ToString()))
                                    {
                                        packageall = "'" + ViewState["PACKAGE_PRO"].ToString() + "'";
                                    }
                                    if (!string.IsNullOrEmpty(Convert.ToString(ViewState["PACKAGE_PROC2"])))
                                    {
                                        packageall += ",'" + ViewState["PACKAGE_PROC2"].ToString() + "'";
                                    }
                                    if (!string.IsNullOrEmpty(Convert.ToString(ViewState["PACKAGE_PROC3"])))
                                    {
                                        packageall += ",'" + ViewState["PACKAGE_PROC3"].ToString() + "'";
                                    }
                                    if (!string.IsNullOrEmpty(Convert.ToString(ViewState["PACKAGE_PROC4"])))
                                    {
                                        packageall += ",'" + ViewState["PACKAGE_PROC4"].ToString() + "'";
                                    }
                                    if (!string.IsNullOrEmpty(Convert.ToString(ViewState["PACKAGE_PROC5"])))
                                    {
                                        packageall += ",'" + ViewState["PACKAGE_PROC5"].ToString() + "'";
                                    }

                                    if (!string.IsNullOrEmpty(Convert.ToString(ViewState["PACKAGE_PROC6"])))
                                    {
                                        packageall += ",'" + ViewState["PACKAGE_PROC6"].ToString() + "'";
                                    }
                                    if (!string.IsNullOrEmpty(Convert.ToString(ViewState["PACKAGE_PROC7"])))
                                    {
                                        packageall += ",'" + ViewState["PACKAGE_PROC7"].ToString() + "'";
                                    }
                                    if (!string.IsNullOrEmpty(Convert.ToString(ViewState["PACKAGE_PROC8"])))
                                    {
                                        packageall += ",'" + ViewState["PACKAGE_PROC8"].ToString() + "'";
                                    }
                                    if (!string.IsNullOrEmpty(Convert.ToString(ViewState["PACKAGE_PROC9"])))
                                    {
                                        packageall += ",'" + ViewState["PACKAGE_PROC9"].ToString() + "'";
                                    }
                                    if (!string.IsNullOrEmpty(Convert.ToString(ViewState["PACKAGE_PROC10"])))
                                    {
                                        packageall += ",'" + ViewState["PACKAGE_PROC10"].ToString() + "'";
                                    }
                                    int flag = objOPPreAuthBAL.GetPackageForAutoApproval(packageall);
                                    ViewState["checkflag"]=flag;
                                    //string[] strFirstSubmitDate = lblFirstSubmitTime.Text.Split(' ');
                                    DateTime fDate1;
                                    string fPreauthDate1 = ConfigurationManager.AppSettings["DCAUTOAPPROVEDDATE"].ToString();// "26/07/2021";
                                    if (DateTime.TryParseExact(fPreauthDate1, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out fDate1))
                                    {
                                    }
                                    if (flag > 0 && fDate >= fDate1)
                                    {
                                        OPPatientInfoDetailsBO objPatientInfoDetailsBO = new OPPatientInfoDetailsBO();
                                        OP_ClaimsBrowserBO objClaimsBrowserBO = new OP_ClaimsBrowserBO();
                                        OP_TpaClaimInfoBO objTpaClaimInfoBO = new OP_TpaClaimInfoBO();
                                        OP_ExtendedClaimsBO objExtendedClaimsBO = new OP_ExtendedClaimsBO();
                                        OPHospitalDetailsBO objHospitalDetailsBO = new OPHospitalDetailsBO();
                                        OPClaimsBAL objClaimsBAL = new OPClaimsBAL();
                                        OPTPADetailsBO objTPADetailsBO = new OPTPADetailsBO();
                                        string FinalDiagnosis = lblprodiag.Text;
                                        if (FinalDiagnosis.Length > 2000)
                                        {
                                            FinalDiagnosis = FinalDiagnosis.Substring(0, 2000);
                                        }
                                        string ProcDesc = lbldurpail.Text.Trim();
                                        if (ProcDesc.Length > 1000)
                                        {
                                            ProcDesc = ProcDesc.Substring(0, 1000);
                                        }
                                        objPatientInfoDetailsBO.REFNO = refno;
                                        objPatientInfoDetailsBO.PR_NAME = lblpname.Text;
                                        objPatientInfoDetailsBO.PR_POLNO = Label1.Text;

                                        objTpaClaimInfoBO.PROCEDUREDESC = ProcDesc;
                                        objExtendedClaimsBO.FINALDIAG = FinalDiagnosis;
                                        objExtendedClaimsBO.BILLTOT = lbltcost.Text;
                                        DataTable dtfile = objOPPreAuthBAL.FillReportsGridAutomove(refno);
                                        DataTable gridDt = new DataTable();
                                        gridDt.Columns.Add("uploadedfiles");
                                        gridDt.Columns.Add("remarks");
                                        if (dtfile.Rows.Count > 0)
                                        {
                                            string[] FileUpload = new string[5];
                                            string[] remarksArr = new string[5];
                                            DataRow row = dtfile.Rows[0];
                                            for (int i = 0; i < 4; i++)
                                            {
                                                FileUpload[i] = row[i].ToString();
                                            }
                                            for (int i = 4; i <= 7; i++)
                                            {
                                                remarksArr[i - 4] = row[i].ToString();
                                            }
                                            for (int i = 0; i < FileUpload.Length; i++)
                                            {
                                                if (!((FileUpload[i] == null) || (FileUpload[i] == "")))
                                                {
                                                    string[] tempArr = { FileUpload[i], remarksArr[i] };
                                                    gridDt.LoadDataRow(tempArr, true);
                                                }
                                            }
                                            if (gridDt.Rows.Count > 0)
                                            {
                                                int count = gridDt.Rows.Count;
                                                for (int i = 0; i < count; i++)
                                                {
                                                    if (i == 0)
                                                    {
                                                        objClaimsBrowserBO.FILE3 = gridDt.Rows[0]["uploadedfiles"].ToString();
                                                        objClaimsBrowserBO.REMARKS3 = gridDt.Rows[0]["remarks"].ToString();
                                                    }
                                                    if (i == 1)
                                                    {
                                                        objClaimsBrowserBO.FILE4 = gridDt.Rows[1]["uploadedfiles"].ToString();
                                                        objClaimsBrowserBO.REMARKS4 = gridDt.Rows[1]["remarks"].ToString();
                                                    }
                                                    if (i == 2)
                                                    {
                                                        objClaimsBrowserBO.FILE5 = gridDt.Rows[2]["uploadedfiles"].ToString();
                                                        objClaimsBrowserBO.REMARKS5 = gridDt.Rows[2]["remarks"].ToString();
                                                    }
                                                    if (i == 3)
                                                    {
                                                        objClaimsBrowserBO.FILE6 = gridDt.Rows[3]["uploadedfiles"].ToString();
                                                        objClaimsBrowserBO.REMARKS6 = gridDt.Rows[3]["remarks"].ToString();
                                                    }
                                                }                                           
                                                //objClaimsBrowserBO.FILE10 = FileArr[4];
                                            }
                                        }

                                        
                                        //objClaimsBrowserBO.REMARKS20 = txtremark20.Value;
                                        string[] Pkg = new string[2]; 
                                        Pkg = lblPackageRate.Text.ToString().Split(':');
                                        if (Pkg != null)
                                        {
                                            objClaimsBrowserBO.PROCEDURECODE = Pkg[0].ToString().Trim();
                                            objClaimsBrowserBO.PROCEDUREDESC = Pkg[1].ToString().Trim();
                                        }
                                        objHospitalDetailsBO.ADATE = lbladate.Text;
                                        objTpaClaimInfoBO.CLAIMSUBMITBY = "system"; //Convert.ToString(Session["userid"]).ToString();
                                        //string status = "SUBMITTED"; //Convert.ToString(ViewState["status"]);
                                        objPatientInfoDetailsBO.TPACODE = Convert.ToString(Session["entitycode"]);
                                        objPatientInfoDetailsBO.trnEventDate = trnDate;
                                        string MemberID = ViewState["pr_tpaid"].ToString();
                                        objClaimsBAL.SaveClaimSubmissionDetails(refno, objClaimsBrowserBO, "Submitted", "SUBMITTED", lbladate.Text, lbltcost.Text, "system", Convert.ToString(Session["entitycode"]), trnDate, PmJayTranBO, jsonPmjay);
                                        //objClaimsBAL.InsertClaimsRerequest(objPatientInfoDetailsBO, objClaimsBrowserBO, objTpaClaimInfoBO, objExtendedClaimsBO, objHospitalDetailsBO, MemberID, "SUBMITTED", PmJayTranBO,jsonPmjay);
                                        objClaimsBAL.OPClaimUpdateInsertCGHSCLAIMVALID("No", "system", "Valideted", refno, 1);
                                        objTPADetailsBO.CLAIMRESPSTATUS = "APPROVED";
                                        objTPADetailsBO.CLAIMSTATUS = "APPROVED";
                                        //ObjOPTPADetailsBO.CLAIMNUM = txtClaimNo.Text.Trim();
                                        objTPADetailsBO.CLAIMNO = refno;
                                        objTPADetailsBO.CLAIMAPPAMTINWORDS = txtappinwords.Value.Trim();
                                        objTPADetailsBO.CLAIMAPPROVER = "system";
                                        string claimrem = "APPROVED";
                                        objTPADetailsBO.CLAIM_REMARKS = claimrem;
                                        objTPADetailsBO.CLAIMAPPAMOUNT = txtappamount.Text.Trim();
                                        objClaimsBAL.OPClaimTPAInsert(objTPADetailsBO, "APPROVED", refno, pisEnable_flag, Label1.Text, entitycode, "N", trnDate, PmJayTranBO, jsonPmjay);
                                        string SaveLocation = fBAL.getUploadPath("OPCLAIMS");
                                        string Source = fBAL.getUploadPath("OPPREAUTH");
                                        string Source_1 = string.Empty;//"Q:\\BACKUP_10H\\OPPREAUTH\\";
                                        DataTable dtfilepath = new DataTable();
                                        DataTable dts = fBAL.getAllDownloadPath();
                                        DataView dv = new DataView(dts);
                                        dv.Sort = "fileTypeId ";
                                        dv.RowFilter = " fileType='OPPREAUTH' and isActive='Y' ";
                                        dtfilepath = dv.ToTable();
                                        if (dtfilepath != null && dtfilepath.Rows.Count>0)
                                        {
                                            foreach (DataRow row in dtfilepath.Rows)
                                            {
                                                Source_1 = Convert.ToString(row["filePath"]);
                                                if (!string.IsNullOrEmpty(objClaimsBrowserBO.FILE3))
                                                {
                                                    string sourceFile = System.IO.Path.Combine(Source, objClaimsBrowserBO.FILE3);
                                                    if (!File.Exists(sourceFile))
                                                    {
                                                        sourceFile = System.IO.Path.Combine(Source_1, objClaimsBrowserBO.FILE3);
                                                    }
                                                    else if (File.Exists(sourceFile))
                                                    {

                                                        string destFile = System.IO.Path.Combine(SaveLocation, objClaimsBrowserBO.FILE3);
                                                        System.IO.File.Copy(sourceFile, destFile, true);
                                                    }
                                                }
                                                if (!string.IsNullOrEmpty(objClaimsBrowserBO.FILE4))
                                                {
                                                    string sourceFile = System.IO.Path.Combine(Source, objClaimsBrowserBO.FILE4);
                                                    if (!File.Exists(sourceFile))
                                                    {
                                                        sourceFile = System.IO.Path.Combine(Source_1, objClaimsBrowserBO.FILE4);
                                                    }
                                                    else if (File.Exists(sourceFile))
                                                    {
                                                        string destFile = System.IO.Path.Combine(SaveLocation, objClaimsBrowserBO.FILE4);
                                                        System.IO.File.Copy(sourceFile, destFile, true);
                                                    }
                                                }
                                                if (!string.IsNullOrEmpty(objClaimsBrowserBO.FILE5))
                                                {
                                                    string sourceFile = System.IO.Path.Combine(Source, objClaimsBrowserBO.FILE5);
                                                    if (!File.Exists(sourceFile))
                                                    {
                                                        sourceFile = System.IO.Path.Combine(Source_1, objClaimsBrowserBO.FILE5);
                                                    }
                                                    else if (File.Exists(sourceFile))
                                                    {
                                                        string destFile = System.IO.Path.Combine(SaveLocation, objClaimsBrowserBO.FILE5);
                                                        System.IO.File.Copy(sourceFile, destFile, true);
                                                    }
                                                }
                                                if (!string.IsNullOrEmpty(objClaimsBrowserBO.FILE6))
                                                {
                                                    string sourceFile = System.IO.Path.Combine(Source, objClaimsBrowserBO.FILE6);
                                                    if (!File.Exists(sourceFile))
                                                    {
                                                        sourceFile = System.IO.Path.Combine(Source_1, objClaimsBrowserBO.FILE6);
                                                    }
                                                    else if (File.Exists(sourceFile))
                                                    {
                                                        string destFile = System.IO.Path.Combine(SaveLocation, objClaimsBrowserBO.FILE6);
                                                        System.IO.File.Copy(sourceFile, destFile, true);
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                                string msg = "Response For  " + lblpname.Text + " Is Submitted To " + Lblprovider.Text + "";
                                Session.Add("msg", msg);

                               
                            }
							catch (ThreadAbortException ex)
							{
							}
                            catch (HttpException ex)
                            {
                                //Added by Karthick Hiding error log from user on 16/03/2016
                                MessageLBL.Text = Err_Text;
                                appErr.Err_Log_Write("saveDataByApprover ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
                            }
                            catch (Exception ex)
                            {
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "CounterStart=2;enablebutton();", true);
                                MessageLBL.Text = "Response cannot be submitted. Please check the  Data & Re-submit.";
                                appErr.Err_Log_Write("saveDataByApprover ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
                            }
                            finally
                            {
                                if (emailSend)
                                {
                                    string to = lblmail.Text.Trim();
                                    string tomobile = lblmobile.Text.Trim();
                                    subject = "Preauthorization Request Status";

                                    if (tomobile.Length > 9)
                                    {
                                        DataTable IsSMSGdt = (DataTable)Application["AllDCLabs"];
                                        string hospcode = Convert.ToString(ViewState["DCCODE"]);
                                        foreach (DataRow dr in IsSMSGdt.Rows)
                                        {
                                            if (dr["ENTITYCODE"].ToString().Equals(hospcode))
                                            {
                                                issms = dr["ISSMS"].ToString().ToUpper();
                                                break;
                                            }
                                        }
                                        if (issms.Equals("Y"))
                                        {
                                            string smsmessage = "PATIENT NAME: " + patient_name +
                                            "\nHOSPITAL: " + hosp_name +
                                            "\nPAYER: " + patient_TPA +
                                            "\nPAYER RESPONSE: " + ddl +
                                            "\nAPPROVED AMT: " + appAmt.ToString() +
                                            "\nPOWERED BY www.remedinet.com";
                                            // Helper.SMSGenerator(tomobile, smsmessage);
                                            string smssender = " ePreAuth";
                                            objSMSEmailFooter.SMSGen(tomobile, smsmessage, smssender);
                                        }
                                    }

                                    if (to.Length > 3)
                                    {
                                        string cc = "";

                                        message = "\n\t\tPATIENT NAME: " + patient_name +
                                        "\n\t\tDiagnostic Center/Provider: " + hosp_name +
                                        "\n\t\tPAYER: " + patient_TPA +
                                        "\n\t\tPAYER RESPONSE: " + ddl +
                                       "\n\t\tAPPROVED AMOUNT: " + appAmt.ToString() +
                                        "\n\t\tPAYER REMARKS: " + txtAppRemarks.Value.Trim() +
                                        "\n\t\tRESPONSE DATE TIME: " + timeNow +
                                        "\n\n\n-------------------------------------------------------------------------------------------------------------------------------------------------------------------\n" +
                                        "POWERED BY  www.remedinet.com .\n\n\n" +
                                        "DISCLAIMER: The information in this message is confidential and may be legally privileged. It is intended solely for the addressee. Access to this message by anyone else is unauthorized. If you are not the intended recipient, any disclosure, copying, or distribution of the message, or any action or omission taken by you in reliance on it, is prohibited and may be unlawful. Please immediately contact the sender if you have received this message in error. The organization is not responsible for any damage caused by a virus or alteration of the e-mail by a third  party or otherwise .The contents of this message may not necessarily represent the views or policies of Remedinet Technologies Private Limited. Thank you: Remedinet Technologies Private Limited.";

                                        //EmailGenerator(to, subject, message);
                                        objHelperBAL.EmailGenerator(to, cc, subject, message);
                                    }
                                }
                            }
                            #endregion
                            if (dt != null) dt.Dispose();
                            tparesponse = null;
                            totalAppAmt = null;
                            inscomp_code = null;
                        }
						catch (ThreadAbortException ex)
						{
						}
                        catch (HttpException ex)
                        {
                            //Added by Karthick Hiding error log from user on 16/03/2016
                            MessageLBL.Text = Err_Text;
                            appErr.Err_Log_Write("saveDataByApprover ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
                        }
                        catch (Exception ex)
                        {
                            //Added by Karthick Hiding error log from user on 16/03/2016
                            MessageLBL.Text = Err_Text;
                            appErr.Err_Log_Write("saveDataByApprover ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
                        }
                        finally
                        {

                            if (emailSend)
                            {
                                //Response.Redirect("OP_PreAuthInbox.aspx");
                                
                               
                                    string userrole = Convert.ToString(Session["userRole"]);
                                    if (userrole.ToLower().Contains("rtpcr") || Convert.ToInt32(ViewState["checkflag"])>0)
                                    {
                                        Response.Redirect("OP_PreAuthInbox_RTPCR.aspx");
                                    }
                                    else
                                    {
                                        Response.Redirect("OP_PreAuthInbox.aspx");
                                    }
                               
                            }
                        }
                        #endregion
                    } //app limit check
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "CounterStart=2;enablebutton();alert('You are Exceedinng Your Authorization Limit.');", true);
                    }
                }
            }
            #endregion
        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            MessageLBL.Text = Err_Text;
            appErr.Err_Log_Write("saveDataByApprover ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            MessageLBL.Text = Err_Text;
            appErr.Err_Log_Write("saveDataByApprover ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void btnReRequest_Click1(object sender, EventArgs e)
    {
        try
        {
            string qs = Convert.ToString(decrefno);
            Response.Redirect(QueryStringModule.Encrypt("../OP_CGHS/OP_PreAuthRequest.aspx?refno=" + qs + "&reqtype=rerequest"), false);
        }
	catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("btnReRequest_Click1 ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("btnReRequest_Click1 ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void LbDownloadAll_OnClick(object sender, EventArgs e)
    {
        DataTable dt = null;
        string refno = "";
	    refno = Convert.ToString(decrefno);
	    string TempPath = ConfigurationManager.AppSettings["TempFolder"];
            string sessionID = Path.Combine(TempPath, Session.SessionID);
            //TempPath = Path.Combine(sessionID, refno);
            string folderName = refno + "_" + DateTime.Now.ToString("MMddyyyyHHmmssfff");
            TempPath = Path.Combine(sessionID, folderName);
            if (!Directory.Exists(TempPath))
            {
                Directory.CreateDirectory(TempPath);
            }

        try
        {
            

            objOPPreAuthBAL = new OPPreAuthBAL();
            string[] fPath = new string[20];
            FileInfo filetotal, tempfile;
            string fext = "";
            bool flagcreate = false;
            bool isopen = true;
            string fixedpath = fBAL.getUploadPath("OPPREAUTH"); //added by Karthick on 15-12-2014 - file upload download
            refno = Convert.ToString(decrefno);

            string pdfFilePath = fixedpath + refno + "_" + Lblprovider.Text.Trim() + ".pdf";
            string zipFilePath = fixedpath + refno + "_" + Lblprovider.Text.Trim() +  ".zip";
            pdfFilePath = objUnZipFile.ReplaceSpecialCharacters(pdfFilePath);
            zipFilePath = objUnZipFile.ReplaceSpecialCharacters(zipFilePath);
            //string[] Sp_char = new string[] { "&", " ", "'", "*", "," };
            //for (int i = 0; i < Sp_char.Length; i++)
            //{
            //    if (pdfFilePath.Contains(Sp_char[i]))
            //    {
            //        pdfFilePath = pdfFilePath.Replace(Sp_char[i], "_");
            //    }
            //    if (zipFilePath.Contains(Sp_char[i]))
            //    {
            //        zipFilePath = zipFilePath.Replace(Sp_char[i], "_");
            //    }
            //}

            dt = objOPPreAuthBAL.GetBrowserFiles(refno);

            for (int i = 0; i < 10; i++)
            {
                if (dt.Rows[0].ItemArray.GetValue(i) != DBNull.Value)
                {
                    if (Convert.ToString(dt.Rows[0].ItemArray.GetValue(i)).Length > 4)
                    {
                        string outFile = fBAL.downloadConsolidatedFiles("OPPREAUTH", Convert.ToString(dt.Rows[0].ItemArray.GetValue(i)),TempPath);
                        if (string.IsNullOrEmpty(outFile))
                        {
                            outFile = fBAL.downloadConsolidatedFiles("OPCLAIMS", Convert.ToString(dt.Rows[0].ItemArray.GetValue(i)), TempPath);   //added by Karthick on 15-12-2014 - file upload download                       
                            fPath[i] = !(string.IsNullOrEmpty(outFile)) ? outFile.ToString() : null;
                        }
                        else
                        {
                            fPath[i] = !(string.IsNullOrEmpty(outFile)) ? outFile.ToString() : null;
                        }
                        if (outFile.ToString().Equals("FileServerDown"))
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The server is busy. Please download the file after sometime.');", true);
                            return;
                        }
                        ////fPath[i] = fixedpath + Convert.ToString(dt.Rows[0].ItemArray.GetValue(i));

                        //////If file doesn't exists... Check filename contains '&' then replace with '_'
                        ////if (!File.Exists(fPath[i]))
                        ////{
                        ////    fPath[i] = objUnZipFile.ReplaceSpecialCharacters(fPath[i]);
                        ////    //if (fPath[i].Contains("&"))
                        ////    //{
                        ////    //    fPath[i] = fPath[i].Replace("&", "_");
                        ////    //}
                        ////    //if (fPath[i].Contains(" "))
                        ////    //{
                        ////    //    fPath[i] = fPath[i].Replace(" ", "_");
                        ////    //}
                        ////    //if (fPath[i].Contains("'"))
                        ////    //{
                        ////    //    fPath[i] = fPath[i].Replace("'", "_");
                        ////    //}
                        ////}
                    }
                }
            }

            //Check for the newly uploaded files
            filetotal = new FileInfo(zipFilePath);
            if (filetotal.Exists)
            {
                for (int i = 0; i < 10; i++)
                {
                    if (fPath[i] != null)
                    {
                        if (!(fPath[i].ToString().Contains("http://")))
                        {
                            tempfile = new FileInfo(fPath[i]);
                            if (tempfile.Exists)
                            {
                                if (tempfile.LastWriteTime > filetotal.LastWriteTime)
                                {
                                    flagcreate = true;
                                    break;
                                }
                            }
                        }
                    }
                }
            }
            else
            {
                flagcreate = true;
            }

            if (flagcreate)
            {
                try
                {


                    string fname;
                    bool flag = true;
                    bool fileexists = false;
                    int count = 0;

                    for (int i = 0; i < 20; i++)
                    {
                        if (fPath[i] != null)
                        {
                            //if (File.Exists(fPath[i]))
                            //{
                                fileexists = true;
                                break;
                            //}
                        }
                    }

                    float ratio;
                    float w0;
                    float h0;
                    float w1;
                    float h1;


                    if (fileexists)
                    {
                        Document newDocument = new Document();
                        PdfWriter pdfWriter = PdfWriter.GetInstance(newDocument, new FileStream(pdfFilePath, FileMode.Create));
                        newDocument.Open();
                        PdfContentByte pdfContentByte = pdfWriter.DirectContent;
                        int currentPage = 1;
                        bool pdfNewPageFlag = true;
                        int pdfPageCount = 0;

                        PdfOutline root = pdfContentByte.RootOutline;
                        PdfOutline oline1 = new PdfOutline(root, PdfAction.GotoLocalPage(1, new PdfDestination(PdfDestination.XYZ, -1, 10000, 0), pdfWriter), "Table of Contents", true);

                        w0 = newDocument.PageSize.Width - 50;
                        h0 = newDocument.PageSize.Height - 10;


                        for (int i = 0; i < 10; i++)
                        {
                            if (fPath[i] != null)
                            {
                                //if (File.Exists(fPath[i]))
                                //{
                                    string filetotalext = fPath[i];
                                    if (i < 5)
                                    {
                                        fname = (filetotalext.Remove(0, fixedpath.Length + refno.Length - 1));
                                    }
                                    else
                                    {
                                        fname = (filetotalext.Remove(0, fixedpath.Length + refno.Length));
                                    }

                                    int pos = filetotalext.LastIndexOf(".");
                                    fext = filetotalext.Substring(pos, filetotalext.Length - pos);
                                    fext = fext.ToLower();
                                    if (fext == ".pdf")
                                    {
                                        PdfReader inputdoc = new PdfReader(fPath[i]);
                                        count = inputdoc.NumberOfPages;
                                        for (int page = 1; page <= count; page++)
                                        {
                                            newDocument.NewPage();
											newDocument.SetPageSize(new iTextSharp.text.Rectangle(PageSize.A3));
                                            pdfPageCount++;
                                            if (pdfNewPageFlag == true)
                                            {
                                                PdfOutline oline2 = new PdfOutline(oline1, PdfAction.GotoLocalPage(pdfPageCount, new PdfDestination(PdfDestination.XYZ, -1, 10000, 0), pdfWriter), fname);
                                                pdfNewPageFlag = false;

                                            }

                                            PdfImportedPage importedPage = pdfWriter.GetImportedPage(inputdoc, page);
                                            pdfContentByte.AddTemplate(importedPage, 0, 0);

                                        }
                                        flag = true;
                                        inputdoc.Close();
                                    }
                                    else if (fext == ".jpg" || fext == ".jpeg" || fext == ".gif" || fext == ".png" || fext == ".tif" || fext == ".tiff" || fext == ".bmp")
                                    {
                                        newDocument.NewPage();
                                        pdfPageCount++;
                                        iTextSharp.text.Image gif = iTextSharp.text.Image.GetInstance(fPath[i]);
                                        h1 = gif.Height;
                                        w1 = gif.Width;
                                        ratio = h1 / w1;

                                        if (w1 > w0)
                                        {
                                            w1 = w0;
                                            h1 = ratio * w0;
                                        }
                                        if (h1 > h0)
                                        {
                                            h1 = h0;
                                            w1 = 1 / ratio * h0;
                                        }

                                        gif.ScaleToFit(w1, h1);
                                        newDocument.Add(gif);
                                        PdfOutline oline2 = new PdfOutline(oline1, PdfAction.GotoLocalPage(pdfPageCount, new PdfDestination(PdfDestination.XYZ, -1, 10000, 0), pdfWriter), fname);
                                        pdfNewPageFlag = false;
                                    }
                                //}
                                pdfNewPageFlag = true;
                            }
                        }
                        newDocument.Close();
                    }
                    if (File.Exists(pdfFilePath))
                    {
                        //Zipping consolidated pdf file
                        ZipOutputStream zipOut = new ZipOutputStream(File.Create(zipFilePath));
                        ZipEntry entry;
                        FileStream sReader;
                        byte[] buff;

                        filetotal = new FileInfo(pdfFilePath);

                        entry = new ZipEntry(filetotal.Name);
                        sReader = File.OpenRead(pdfFilePath);
                        buff = new byte[Convert.ToInt32(sReader.Length)];
                        sReader.Read(buff, 0, (int)sReader.Length);
                        entry.DateTime = filetotal.LastWriteTime;
                        entry.Size = sReader.Length;
                        sReader.Close();
                        zipOut.PutNextEntry(entry);
                        zipOut.Write(buff, 0, buff.Length);

                        zipOut.Finish();
                        zipOut.Close();
                        //Remove consolidated pdf file
                        filetotal.Delete();
                    }
                }
		catch (ThreadAbortException ex)
        	{
        	}
                catch (Exception ex)
                {
                    isopen = false;
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Consolidated PDF file cannot be generated... Please download individual files.');", true);
                }
            }
            if (isopen)
            {
                //Transmit consolidated zip file
                filetotal = new FileInfo(zipFilePath);
                if (filetotal.Exists)
                {
                    Response.Clear();
                    Response.AddHeader("Content-Disposition", "attachment; filename=" + filetotal.Name);
                    Response.AddHeader("Content-Length", filetotal.Length.ToString());
                    Response.ContentType = "application/octet-stream";
                    //  Response.ContentType = "application/pdf";
                    Response.TransmitFile(filetotal.FullName);
                    Response.End();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Uploaded file(s) doesn\\'t exist.');", true);
                }
            }
        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            MessageLBL.Text = Err_Text;
            appErr.Err_Log_Write("LbDownloadAll_OnClick ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            MessageLBL.Text = Err_Text;
            appErr.Err_Log_Write("LbDownloadAll_OnClick ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
        finally
        {
            if (Directory.Exists(TempPath))
            {
                Directory.Delete(TempPath, true);
            }
        }
    }

    protected void BtnUnlock_Click(object sender, EventArgs e)
    {
        try
        {
            string userrole = Convert.ToString(Session["userRole"]);
            string refno = LBLRefId.Text.Trim();
            string cachkey = "PREAUTH" + refno + userrole;
            Cache.Remove(cachkey);
            Session["msg"] = "Preauth for Ref No: " + refno + " has been Unlocked. \n ";
            //Server.Transfer("OP_PreAuthInbox.aspx");
            if (userrole.ToLower().Contains("rtpcr"))
            {
                Server.Transfer("OP_PreAuthInbox_RTPCR.aspx", false);
            }
            else
            {
                Server.Transfer("OP_PreAuthInbox.aspx", false);
            }
        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            MessageLBL.Text = Err_Text;
            appErr.Err_Log_Write("BtnUnlock_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            MessageLBL.Text = Err_Text;
            appErr.Err_Log_Write("BtnUnlock_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void lnkMoUs_Click(object sender, EventArgs e)
    {
        //try
        //{
        //    string payercode = Session["entitycode"].ToString();
        //    string providercode = LblHospcode.Text;
        //    string providername = lblHospname.Text.Replace("'", " ");

        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.open(\"../OP_PPN/OP_HospTPAPackageInfo.aspx?entitycode=" + providercode + "&payercode=" + payercode + "\",'popup_window','width=1100,height=700,scrollbars=yes,resizable=yes','popup_window.focus()');", true);
        //}
        //catch (HttpException ex)
        //{
        //    LblMsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        //}
        //catch (Exception ex)
        //{
        //    LblMsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        //}
    }

    protected void View_PackageRate_Click(object sender, EventArgs e)
    {
        string entitytype = "";
        string providercode = "";
        string providername = "";
        string entitycode = "";
        string refno = "";
        try
        {
            objOPPreAuthBAL = new OPPreAuthBAL();
            refno = LBLRefId.Text;
            entitytype = Convert.ToString(Session["entitytype"]);
            providercode = objOPPreAuthBAL.GetDccode(refno);
            providername = Lblprovider.Text;
            if (entitytype.Equals("T"))
            {
                entitycode = Session["entitycode"].ToString();
            }
            if (Check_PackageRateAvailable(entitycode, providercode))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.open(\"../OP_PPN/OP_TpaHospPackageData.aspx?entitycode=" + QueryStringModule.EncryptParam("entitycode", entitycode) + "&Providercode=" + QueryStringModule.EncryptParam("Providercode", providercode) + "&Providername=" + QueryStringModule.EncryptParam("Providername", providername) + "\",'popup_window','width=1100,height=700,scrollbars=yes,resizable=yes','popup_window.focus()');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Package Rate for " + providername + " is Not Available.');", true);
            }
        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("View_PackageRate_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("View_PackageRate_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void HistoryGridView_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Object ob = DataBinder.Eval(e.Row.DataItem, "historyid");
                ((LinkButton)e.Row.FindControl("LBApprovalLetter")).CommandArgument = ob.ToString();

                HyperLink hyper = (HyperLink)e.Row.Cells[0].Controls[0];
                string url = hyper.NavigateUrl.ToString();
                hyper.NavigateUrl = QueryStringModule.Encrypt(url);
            }
        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("HistoryGridView_RowDataBound ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("HistoryGridView_RowDataBound ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }
    protected void GridCardData_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
               

                HyperLink hyper = (HyperLink)e.Row.Cells[0].Controls[0];
                string url = hyper.NavigateUrl.ToString();
                hyper.NavigateUrl = QueryStringModule.Encrypt(url);
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("GridCardData_RowDataBound ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("GridCardData_RowDataBound ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void LBApprovalLetter_Click(object sender, EventArgs e)
    {
        string historyId = ((LinkButton)sender).CommandArgument;
        string refno = Convert.ToString(decrefno);
        objOPPreAuthBAL = new OPPreAuthBAL();
        objHelperBAL = new HelperBAL();
        DataTable dt = null;

        try
        {
            dt = new DataTable();
            dt = objOPPreAuthBAL.ViewLBApprovalLetter(refno, historyId);
            DataRow rdr = null;

            if (dt.Rows.Count > 0)
            {
                rdr = dt.Rows[0];
                string tpacode = rdr["TPACODE"].ToString().Trim();
                string tparesponse = rdr["TPARESPONSE"].ToString().Trim();
                if (tparesponse.Length < 3)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('TPA has not responded yet.')", true);
                }
                else
                {
                    string TPAResponseLetter = objHelperBAL.GetOPApprovalForm(tpacode, tparesponse);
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
            appErr.Err_Log_Write("LBApprovalLetter_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("LBApprovalLetter_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
        finally
        {
            if (dt != null)
            dt.Dispose();
            objOPPreAuthBAL = null;
            objHelperBAL = null;
        }
    }

    #endregion

    #region PRIVATE METHODS
    private void display(string refno)
    {
        DataTable dt = null;
        string hid = "";
        string userrole = "";
        string entitycode = "";
        string approvedamount = "";
        string authorizationno = "";
        string cardno = "";
        string entitytype = Convert.ToString(Session["entitytype"]);
        try
        {
            objOPPreAuthBAL = new OPPreAuthBAL();
            objHelperBAL = new HelperBAL();
            objEnablePayerValidatorRole = new EnablePayerValidatorRoleBAL();
            objHelperBAL = new HelperBAL();
            objMasterCardBAL = new MasterCardBAL();
            string tparesponse = "";
            bool flag = true;
            string preauthstatusString = "";
            string claimstatus = "";
            string hosprequest = "";
            string tpaid = "";
            string adate = "";
            string cachekey = "";
            string dccode = "";
            string preauthstatus = "";
            userrole = Convert.ToString(Session["userRole"]);
            System.Web.UI.WebControls.ListItem[] Tpastatus = objHelperBAL.GetTpastatus();
            if (entitytype.Equals("D") || entitytype.Equals("H"))
            {
                entitycode = objOPPreAuthBAL.GetTpaCode(refno);
                a_ViewClaims.Visible = false;
                a_mailBox.Visible = false;
                a_intMessages.Visible = false;
                a_RelClaims.Visible = false;
                Tr_dcname.Visible = false;
                HLFindIdData.Visible = false;
                LBFindCardData.Visible = false;
                tdpackagerate.Visible = false;
                View_PackageRate.Visible = false;
            }
            else if (entitytype.Equals("T"))
            {
                a_mailBox.HRef = QueryStringModule.Encrypt("OP_MessageBox.aspx?refno=" + refno);
                entitycode = Convert.ToString(Session["entitycode"]);
                a_ViewClaims.Visible = true;
                a_RelClaims.Visible = true;
            }
            cachekey = "PISEnable_" + entitycode;
            if (Cache[cachekey] == null)
            {
                objEnablePayerValidatorRole.isPayerPlatformEnable(entitycode);
            }
            bool isPISEnable = (bool)Cache[cachekey];
            DataSet ds = new DataSet();
            DataTable MemberPolicyDt = new DataTable();
            ds = objOPPreAuthBAL.GetBalanceSumAssured(refno, entitycode, isPISEnable.ToString());
            MemberPolicyDt = ds.Tables[0];

            if (MemberPolicyDt.Rows.Count > 0)
            {
                DataRow dr = MemberPolicyDt.Rows[0];
                tpaid = dr["pr_tpaid"].ToString();
                ViewState["pr_tpaid"] = tpaid;
                cardno = dr["PR_POLNO"].ToString();
                preauthstatusString = dr["preauthstatus"].ToString();
                claimstatus = dr["CLAIMSTATUS"].ToString();
                hosprequest = dr["hosprequest"].ToString();
                string patient_name = dr["PR_NAME"].ToString();
                lblpname.Text = patient_name;                           // dr["PR_NAME"].ToString();
                lblage.Text = dr["PR_AGE"].ToString();
                lblsex.Text = dr["PR_SEX"].ToString();
                lblMembcast.Text = dr["MEMBCATEGORY"].ToString();
                lblDateOfBirth.Text = dr["DATE_OF_BIRTH1"].ToString();
                lbltpa.Text = dr["PR_TPA"].ToString();
                lblPayerZone.Text = dr["TPAZONE"].ToString();
                Label1.Text = dr["PR_TPAID"].ToString();
                Label2.Text = dr["PR_POLNO"].ToString();
                lblMaritalStatus.Text = dr["MARITAL_STATUS"].ToString();
                dccode = dr["DCCODE"].ToString();
                ViewState["DCCODE"] = dccode;

                //Added by Nithya on 19/11/2014 - enrolmentType
                if (!String.IsNullOrEmpty(dr["EnrolmentType"].ToString()))
                {
                    hidEnrolmentType.Value = dr["EnrolmentType"].ToString();
                    lblEnrolmentTypeDesc.Text = dr["EnrolementTypeDescDisp"].ToString();
                }
                else
                {
                    hidEnrolmentType.Value = "0";
                    lblEnrolmentTypeDesc.Text = "None";
                }
                //Added by Nithya on 10/01/2018 - Aadhaar Seeding
                lblAadhaarSeeding.Text = dr["AADHAARSEEDING"].ToString() == "Y" ? "Yes" : "No";
                hidAadhaarSeeding.Value = Convert.ToString(dr["AADHAARSEEDING"]).Trim();

                //Added by Karthick Aadhar Card No on 19/01/2015
                //LblAadharCardNo.Text = dr["AADHAR_CARD_NO"].ToString();
                string isChild = dr["IS_CHILD"].ToString();
                if (isChild.Equals("False"))
                {
                    lblChildYesNo.Text = "No";
                }
                else
                {
                    lblChildYesNo.Text = "Yes";
                }
                //new fileds added
                lblcardtype.Text = dr["FAMILYCARDTYPE"].ToString();
                lblfamilytype.Text = dr["FAMILYTYPE"].ToString();
                lblfamilyheadname.Text = dr["FAMILY_HEAD_NAME"].ToString();
                string relationwithhead = dr["RELATION"].ToString();
                if(relationwithhead.Length>3)
                {
                    string[] relation = relationwithhead.Split('|');       
                    if (relation[1].ToString().Length > 3)
                    {
                        lblrelationwithfamhead.Text = relation[1].ToString();
                    }
                }
                Lblprovider.Text = dr["DCNAME"].ToString();

                LblVillage.Text = dr["VILLAGE"].ToString();
                LblCity.Text = dr["CITY"].ToString();
                LblDistrict.Text = dr["DISTRICT"].ToString();
                LblPostalCode.Text = dr["POSTCODE"].ToString();
                lblState.Text = dr["STATE"].ToString();
                lblCountry.Text = dr["COUNTRY"].ToString();
                lbladdr.Text = dr["PR_ADD"].ToString();
                lblmail.Text = dr["PR_MAILID"].ToString();
                lblmobile.Text = dr["PR_MOBILE"].ToString();
                lbl0PNo.Text = dr["PATIENT_IP_NO"].ToString();
                LblInscompname.Text = dr["PR_INSCOMP"].ToString();
                adate = dr["ADATE1"].ToString();
                lblCardIssueDate.Text = dr["CARD_ISSUE_DATE1"].ToString();
                lblReportgDateHospital.Text = dr["DATE_REPORTING_NWH1"].ToString();                         //
                lblReferalType.Text = dr["REFERAL_TYPE"].ToString();
                lblDateOfReferal.Text = dr["DATE_OF_REFERAL1"].ToString();
                lblReferalID.Text = dr["REFERRER_ID"].ToString();
                lblReferalRemarks.Text = dr["REFERRER_REMARKS"].ToString();
                lblaail.Text = dr["ADAILMENT"].ToString();                              //Chief Complaints with Duration 
                lbldurpail.Text = dr["DURADALIMENT"].ToString();
                lblrcf.Text = dr["RELAVENTCLINFIND"].ToString();
                lblprodiag.Text = dr["EARHISOFAILMENT"].ToString();
                lblICD1.Text = dr["ICD1"].ToString();
                lblICD2.Text = dr["ICD2"].ToString();
                lblICD3.Text = dr["ICD3"].ToString();
                lblICD4.Text = dr["ICD4"].ToString();
                lbldoctor.Text = dr["REF_DOCTOR"].ToString();
                lbldoctorRegno.Text = dr["DOCTORREGNO"].ToString();
                lblDCName.Text = dr["REF_HOSPNAME"].ToString(); //objOPPreAuthBAL.GetHospitalName(dr["REF_HOSPCODE"].ToString());
                lblDCLocation.Text = dr["REF_HOSPCODE_LOC"].ToString();
                lblDCAddress.Text = dr["REF_HOSPCODE_ADD"].ToString();
                lblDCContactNo.Text = dr["REF_HOSPCODE_PHNO"].ToString();

                lbladate.Text = dr["ADATE1"].ToString();
                lbltreatingdoc.Text = dr["TREATDOCTOR"].ToString();
                lbltreatdcoregno.Text = dr["DOCTORREGNO1"].ToString();
                ViewState["PACKAGE_PRO"] = dr["PACKAGE_PRO"].ToString();
                string pkgrate = "";
                if (dr["PACKAGE_PRO"].ToString().Length > 2)
                {
                    ViewState["PACKAGE_RATE"] = dr["PACKAGE_RATE"].ToString();
                    pkgrate += dr["PACKAGE_PRO"].ToString() + " : " + dr["PACKAGE_RATE"].ToString();  
                }
                if (dr["PACKAGE_PROC2"].ToString().Length > 2)
                {
                    ViewState["PACKAGE_PROC2"] = dr["PACKAGE_PROC2"].ToString();
                    ViewState["PACKAGE_RATE2"] = dr["PACKAGE_RATE2"].ToString();
                    pkgrate += "<br />" + dr["PACKAGE_PROC2"].ToString() + " : " + dr["PACKAGE_RATE2"].ToString(); 
                }
                if (dr["PACKAGE_PROC3"].ToString().Length > 2)
                {
                    ViewState["PACKAGE_PROC3"] = dr["PACKAGE_PROC3"].ToString();
                    ViewState["PACKAGE_RATE3"] = dr["PACKAGE_RATE3"].ToString();
                    pkgrate += "<br />" + dr["PACKAGE_PROC3"].ToString() + " : " + dr["PACKAGE_RATE3"].ToString(); 
                }
                if (dr["PACKAGE_PROC4"].ToString().Length > 2)
                {
                    ViewState["PACKAGE_PROC4"] = dr["PACKAGE_PROC4"].ToString();
                    ViewState["PACKAGE_RATE4"] = dr["PACKAGE_RATE4"].ToString();
                    pkgrate += "<br />" + dr["PACKAGE_PROC4"].ToString() + " : " + dr["PACKAGE_RATE4"].ToString(); 
                }
                if (dr["PACKAGE_PROC5"].ToString().Length > 2)
                {
                    ViewState["PACKAGE_PROC5"] = dr["PACKAGE_PROC5"].ToString();
                    ViewState["PACKAGE_RATE5"] = dr["PACKAGE_RATE5"].ToString();
                    pkgrate += "<br />" + dr["PACKAGE_PROC5"].ToString() + " : " + dr["PACKAGE_RATE5"].ToString(); 
                }
                if (dr["PACKAGE_PROC6"].ToString().Length > 2)
                {
                    ViewState["PACKAGE_PROC6"] = dr["PACKAGE_PROC6"].ToString();
                    ViewState["PACKAGE_RATE6"] = dr["PACKAGE_RATE6"].ToString();
                    pkgrate += "<br />" + dr["PACKAGE_PROC6"].ToString() + " : " + dr["PACKAGE_RATE6"].ToString();
                }
                if (dr["PACKAGE_PROC7"].ToString().Length > 2)
                {
                    ViewState["PACKAGE_PROC7"] = dr["PACKAGE_PROC7"].ToString();
                    ViewState["PACKAGE_RATE7"] = dr["PACKAGE_RATE7"].ToString();
                    pkgrate += "<br />" + dr["PACKAGE_PROC7"].ToString() + " : " + dr["PACKAGE_RATE7"].ToString();
                }
                if (dr["PACKAGE_PROC8"].ToString().Length > 2)
                {
                    ViewState["PACKAGE_PROC8"] = dr["PACKAGE_PROC8"].ToString();
                    ViewState["PACKAGE_RATE8"] = dr["PACKAGE_RATE8"].ToString();
                    pkgrate += "<br />" + dr["PACKAGE_PROC8"].ToString() + " : " + dr["PACKAGE_RATE8"].ToString();
                }
                if (dr["PACKAGE_PROC9"].ToString().Length > 2)
                {
                    ViewState["PACKAGE_PROC9"] = dr["PACKAGE_PROC9"].ToString();
                    ViewState["PACKAGE_RATE9"] = dr["PACKAGE_RATE9"].ToString();
                    pkgrate += "<br />" + dr["PACKAGE_PROC9"].ToString() + " : " + dr["PACKAGE_RATE9"].ToString();
                }
                if (dr["PACKAGE_PROC10"].ToString().Length > 2)
                {
                    ViewState["PACKAGE_PROC10"] = dr["PACKAGE_PROC10"].ToString();
                    ViewState["PACKAGE_RATE10"] = dr["PACKAGE_RATE10"].ToString();
                    pkgrate += "<br />" + dr["PACKAGE_PROC10"].ToString() + " : " + dr["PACKAGE_RATE10"].ToString();
                }

                lblPackageRate.Text = pkgrate;
                lbltcost.Text = dr["TREATMENTCOST"].ToString();
                lblcinwords.Text = dr["TCINWORDS"].ToString();
                lblremarks.Text = dr["PROVIDER_REMARKS"].ToString();
                lblsubmittime.Text = dr["SUBMISSIONTIME1"].ToString();
                lblauthtime.Text = dr["authorizedtime1"].ToString();
                lblapproovedamt.Text = dr["APPAMOUNT"].ToString();
                lblamtinwords.Text = dr["APPAMOUNTWORDS"].ToString();
                tparesponse = dr["tparesponse"].ToString();
                hid = dr["HIST_TABLE_SIZE"].ToString();

                //Added by Nithya on 26/6/2019 - Draft Submit Time
                if (userrole.ToLower() != "viewer" && userrole.ToLower() != "op preauthorizer")
                {
                    lblDraftSubmitTimeHead.Visible = true;
                    lblDraftSubmitTime.Text = dr["DraftSubmit1"] != DBNull.Value ? dr["DraftSubmit1"].ToString() : string.Empty;
                }

                //Payer sum 100000
                chkFirstSubmitTime.Visible = false;
                if (dr["FirstPreAuthSubmit1"] != DBNull.Value)
                {
                    if (dr["Verify_FirstPreAuthSubmit"] != null && dr["Verify_FirstPreAuthSubmit"].ToString().Equals("Y"))
                    {
                        chkFirstSubmitTime.Checked = true;
                        chkFirstSubmitTime.Enabled = false;
                    }

                    lblFirstSubmitTime.Text = dr["FirstPreAuthSubmit1"].ToString();
                    string[] strFirstSubmitDate = lblFirstSubmitTime.Text.Split(' ');

                    string format = "dd/MM/yyyy";
                    DateTime fDate;
                    string fPreauthDate = strFirstSubmitDate[0];
                    if (DateTime.TryParseExact(fPreauthDate, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out fDate))
                    {
                    }

                    DateTime bsiDate;
                    if (DateTime.TryParseExact(bsiStrDate, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out bsiDate))
                    {
                    }

                    if (fDate < bsiDate)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Case submitted before " + bsiStrDate + "');", true);
                        lblFirstSubmitTime.ForeColor = System.Drawing.Color.Red;
                        lblFirstSubmitTime.Font.Bold = true;

                        if (userrole.ToLower().Contains("validator"))
                            chkFirstSubmitTime.Visible = false;
                        else
                            chkFirstSubmitTime.Visible = true;
                    }
                }

                string hospaddress = dr["HNO"].ToString() + "," + dr["LOC"].ToString() + System.Environment.NewLine + dr["STREET"].ToString() + "-" + dr["AREACODE"].ToString() + System.Environment.NewLine + dr["PHONE1"].ToString() + "," + dr["PHONE2"].ToString();
                Lblprovider.ToolTip = hospaddress;

                // new added
                if (claimstatus != "UNSUBMITTED")
                {
                    HLinkClaim.Visible = true;
                    claimDocument.Visible = true;
                    HLinkClaim.NavigateUrl = QueryStringModule.Encrypt("../OP_CGHS/OP_ClaimProcessView.aspx?refno=" + refno);
                    ImageButton1.Visible = false;
                    BtnClaimRem.Visible = false;
                    btnReRequest.Visible = false;
                    BtnCancel.Visible = false;
                }
                else
                {
                    claimDocument.Visible = false;
                    HLinkClaim.Visible = false;
                    if (userrole.Contains("Claims Head") || userrole.Contains("CMO"))
                    {
                        //BtnCancelPreauth.Visible = true;
                    }
                }
                //new added until here

                //a_intMessages.HRef = QueryStringModule.Encrypt("../OP_CGHS/OP_TPAInternalMail.aspx?refno=" + refno + "&patientname=" + patient_name + "&hid=" + hid);
                //string patient_name = dr["pr_name"].ToString();
               
                ViewState["MsgURL"] = "../OP_CGHS/OP_TPAInternalMail.aspx?refno=" + refno + "&patientname=" + patient_name + "&hid=" + hid + "&type=OPPREAUTH";
                #region MessageBox_InternalMsgBox
                string userID = Convert.ToString(Session["userid"]);
                // Message Box Image
                string lastpostedby = dr["lastpostedby"].ToString();
                string mailstatus = dr["mailstatus"].ToString();
                if (lastpostedby.Length > 2)
                {
                    if (lastpostedby == userID)
                    {
                        ImgMailBox.Src = "~/images/RepliedMail.gif";
                    }
                    else
                    {
                        if (mailstatus.Equals("new"))
                        {
                            ImgMailBox.Src = "~/images/UnreadMail.gif";
                        }
                        else
                        {
                            ImgMailBox.Src = "~/images/ReadMail.gif";
                        }
                    }
                }
                else
                {
                    ImgMailBox.Src = "~/images/ReadMail.gif";
                }

                // Internal Message Box Image  
                string intmsg_lastpostedby = dr["INT_MSG_LASTPOSTEDBY"].ToString();
                string intmsg_status = dr["INT_MSG_STATUS"].ToString();
                
                if (intmsg_lastpostedby.Length > 2)
                {
                    //txtintmsg.Text = "N";
                    ViewState["NOMSG"] = "N"; //added by  // Karthick changed on flagging 15-04-2014
                    if (intmsg_lastpostedby == userID)
                    {
                        ImgInternalmsg.Src = "~/images/RepliedMail.gif";
                    }
                    else
                    {
                        if (intmsg_status.Equals("Y"))
                        {
                            ImgInternalmsg.Src = "~/images/UnreadMail.gif";
                        }
                        else
                        {
                            ImgInternalmsg.Src = "~/images/ReadMail.gif";
                        }
                    }
                }
                else
                {
                    //txtintmsg.Text = "Y";
                    ViewState["NOMSG"] = "Y";  //added by  // Karthick changed on flagging 15-04-2014
                    ImgInternalmsg.Src = "~/images/ReadMail.gif";
                }
                if (userrole.Trim().Contains("Viewer")) // Karthick changed on flagging 15-04-2014
                {
                    lblinternalMsg.Visible = false; // Karthick changed on flagging 15-04-2014
                    ImgInternalmsg.Visible = false;
                    
                }

                lastpostedby = null;
                mailstatus = null;
                intmsg_lastpostedby = null;
                intmsg_status = null;

                #endregion MessageBox_InternalMsgBox

                lblreqtypeh.Text = dr["HOSPREQUEST"].ToString();
                ViewState["hid"] = hid;
                approvedamount = dr["TOTALAPPAMOUNT"].ToString();
                LBLauthNo.Text = refno + "-" + hid;
                TxtClaimno.Text = refno;

                //added on 4/11/2015 for cancel file upload
                if (lblreqtypeh.Text.Equals("CANCEL"))
                {
                    btnReRequest.Visible = false;
                    BtnCancel.Visible = false;
                    if (dr["CANCELLATIONTYPE"].ToString().Length > 3)
                    {
                        td_CancellationType.Visible = true;
                        LblCancellationType.Visible = true;
                        td_CancellationRemarks.Visible = true;
                        LblCancellationRemarks.Visible = true;
                        LblCancellationType.Text = dr["CANCELLATIONTYPE"].ToString();
                        LblCancellationRemarks.Text = dr["CANCELLATIONREMARKS"].ToString();
                    }
                    if (dr["HospCancelFile"].ToString().Length > 3)
                    {
                        td_lblcanelhead.Visible = true;
                        lnkCancelfile.Text = dr["HospCancelFile"].ToString();
                    }
                    DdlCancellationType.Enabled = true;

                    if (preauthstatusString.Contains("NEED MORE INFO"))
                    {
                        btnReRequest.Visible = true;
			            BtnCancel.Visible = true;
                    }
                }

                if (preauthstatusString.Equals("VALIDATED"))
                {
                    BtnCancel.Visible = false; 
                    if(userrole.ToLower().Contains("approver"))
                        BtnClaimRem.Visible = true;
                    else
                        BtnClaimRem.Visible = false;
                }

                if (preauthstatusString.Contains("APPROVED") || preauthstatusString.Contains("NEED MORE INFO") || preauthstatusString.Contains("DENIED") || preauthstatusString.Contains("ENHANCED") || preauthstatusString.Contains("ENHANCE-DENIED") || preauthstatusString.Contains("CANCELLED"))
                {
                    TR_AppAmt0.Visible = false;
                    TR_ProcessInfo1.Visible = true;
                    //lblapproovedamt.Text = approvedamount.Trim();
                    ddlstatus.Visible = false;
                    LblStatus.Visible = true;
                    LblStatus.Text = preauthstatusString;
                    ImageButton1.Visible = false;
                }
                if (entitytype.Equals("D") || entitytype.Equals("H"))
                {
                    if (preauthstatusString.Equals("EMERGENCY") || preauthstatusString.Equals("SUBMITTED") || preauthstatusString.Equals("INFO SUBMITTED") || preauthstatusString.Equals("CANCELLED") || preauthstatusString.Equals("RECONSIDER") || preauthstatusString.Equals("ENHANCE") || preauthstatusString.Equals("VALIDATED"))
                    {
                        btnReRequest.Visible = false;
                    }
                    if (preauthstatusString.Equals("ENHANCE") && (lblreqtypeh.Text.Equals("ENHANCE")))
                    {
                        btnReRequest.Visible = false;
                    }
                }
                txtAppRemarks.Value = dr["REMARKS"].ToString();
                lblauthtime.Text = dr["processtime"].ToString();
            }
            FillReportGridView();

            #region validationremarks

            DataTable tpaInfo = new DataTable();
            tpaInfo = ds.Tables[1];
            if (tpaInfo.Rows.Count > 0)
            {
                TR_Validator.Visible = true;
                BtnClaimRem.Visible = false;

                DataRow drtpaInfo = tpaInfo.Rows[0];
                string validatortime = "Validated By " + drtpaInfo["VID"].ToString();
                string vremarks = drtpaInfo["VREMARKS"].ToString();
                string[] severity = vremarks.Split(':');
                if ((severity[0].Trim().Equals("HIGH")) || (severity[0].Trim().Equals("MEDIUM")) || (severity[0].Trim().Equals("LOW")))
                {
                    validatortime = "Severity: " + severity[0].Trim() + "; " + validatortime;
                    string replacestr = severity[0].Trim() + ":";
                    vremarks = vremarks.Replace(replacestr, "");
                    if (RadSeverity.Items.FindByText(severity[0].Trim()) != null)
                    {
                        RadSeverity.ClearSelection();
                        RadSeverity.Items.FindByText(severity[0].Trim()).Selected = true;
                        RadSeverity.Enabled = false;
                    }
                    replacestr = null;
                }
                LblValidatorTime.Text = validatortime + " at Time: " + drtpaInfo["VTIME"].ToString();
                TxtValidation.Text = vremarks;                

                if (DdlCancellationType.Items.FindByText(drtpaInfo["VCancellationType"].ToString()) != null)
                {
                    DdlCancellationType.ClearSelection();
                    DdlCancellationType.Items.FindByText(drtpaInfo["VCancellationType"].ToString()).Selected = true;
                    DdlCancellationType.Enabled = false;
                }
                
            }
            else
            {
                string valcachekey = "VRoleEnable_" + entitycode;
                if (Cache[valcachekey] == null)
                {
                    objEnablePayerValidatorRole.isvroleEnable_Entity(entitycode);
                }
                bool isvalREnable = (bool)Cache[valcachekey];
                if (isvalREnable)
                {
                    if (userrole.ToLower().Contains("validator"))
                    {
                        ImageButton1.Visible = false;
                        TR_Validator.Visible = true;
                        TR_CGHS_ECHS.Visible = true;
                        if (claimstatus != "UNSUBMITTED") //added by Nithya on 20-11-2014
                            BtnClaimRem.Visible = false;
                        else
                            BtnClaimRem.Visible = true;
                    }
                    else
                    {
                        ImageButton1.Visible = false;
                    }
                }
                else
                {
                    if (claimstatus != "UNSUBMITTED") //added by Nithya on 20-11-2014
                        BtnClaimRem.Visible = false;
                    else
                        BtnClaimRem.Visible = true;
                }
                valcachekey = null;
            }

            DataTable appInfo = new DataTable();
            try
            {                
                appInfo = ds.Tables[2];
                if (appInfo.Rows.Count > 0 && appInfo.Rows[0]["authorizedtime"].ToString().Length > 6)
                {
                    LblApproverTime.Text = "Approved By - " + appInfo.Rows[0]["approvedby"].ToString() + " at Time: " + appInfo.Rows[0]["authorizedtime"].ToString();

                }
            }
            catch (Exception ex)
            { }
            finally
            {
                if (appInfo != null) appInfo.Dispose();               
            }
            #endregion validationremarks

            #region GetMembStatus_BalanceSum
            DataTable policyDt = new DataTable();
            if (isPISEnable)
            {
                policyDt = ds.Tables[5];
                TR_BalanceSumAssured.Visible = true;
                TR_BalanceSumAssured1.Visible = true;
                string preauthOpen = "";
                string claimsOpen = "";
                decimal Rem_Amt = 0;

                string isvalidmember = "No";

                if (policyDt != null)
                {
                    if (policyDt.Rows.Count > 0)
                    {
                        GridCardDatafill(policyDt);

                        DataRow policyRow = policyDt.Rows[0];
                        if (policyRow["UPDATETIME"] != DBNull.Value)
                        {
                            if (Convert.ToString(policyRow["UPDATETIME"]).Length > 3)
                            {
                                preauthOpen = Convert.ToString(policyRow["TOTALPREAUTHOPEN"]);
                                claimsOpen = Convert.ToString(policyRow["TOTALCLAIMOPEN"]);
                                string admission_time = adate;
                                string submission_time = policyRow["SUBMISSIONTIME"].ToString();
                                string policy_start = Convert.ToString(policyRow["POLICY_SDATE"]);
                                string policy_end = Convert.ToString(policyRow["POLICY_CLOSEDATE"]);
                                string status = Convert.ToString(policyRow["STATUS"]);
                                string[] memberlist = Convert.ToString(policyRow["MEMBERIDS"]).Split('|');

                                decimal.TryParse(Convert.ToString(policyRow["REMAMT"]), out Rem_Amt);

                                for (int i = 0; i < memberlist.Length; i++)
                                {
                                    //if (memberlist[i] == tpaid)
                                    //{
                                        if (status == "Active")
                                        {
                                            if (policy_start.Length > 2 && policy_end.Length > 2)
                                            {
                                                DateTime subtime = new DateTime();
                                                DateTime admitime1 = new DateTime();
                                                DateTime polstartdate = new DateTime();
                                                DateTime polenddate = new DateTime();
                                                CultureInfo enGB = new CultureInfo("ru-RU");

                                                DateTime.TryParse(submission_time, out subtime);

                                                admitime1 = Convert.ToDateTime(admission_time, enGB);
                                                DateTime admitime = new System.DateTime(admitime1.Year, admitime1.Month, admitime1.Day, admitime1.Hour, admitime1.Minute, admitime1.Second);
                                                DateTime.TryParse(policy_start, out polstartdate);
                                                DateTime.TryParse(policy_end, out polenddate);

                                                if (admitime >= polstartdate && admitime <= polenddate.AddDays(1))
                                                {
                                                    isvalidmember = "Yes" + " - " + "Live";
                                                }
                                                else
                                                {
                                                    isvalidmember = "Yes" + " - " + "Expired(" + polenddate.ToString("dd/MM/yyyy") + ")";
                                                }
                                            }
                                            else
                                            {
                                                isvalidmember = "Yes" + " - " + "Expired";
                                            }
                                        }
                                        break;
                                    //}
                                }

                                policy_start = null;
                                policy_end = null;
                                status = null;
                                memberlist = null;
                                LBLauthNo.Enabled = false;
                                TxtClaimno.Enabled = false;
                            }
                        }

                        if (cardno.Length < 3)
                        {
                            LBFindCardData.Visible = false;
                        }
                        if (tpaid.Length < 3)
                        {
                            HLFindIdData.Visible = false;
                        }
                        else
                        {
                            if ((objHelperBAL.CheckBlackList(tpaid)) || tpaid.Contains(":"))
                            {
                                HLFindIdData.Visible = false;
                            }
                            else
                            {
                                HLFindIdData.NavigateUrl = QueryStringModule.Encrypt("~/Payer/PayerMemberInfo.aspx?memberid=" + tpaid + "&sid=000&POLICYNO=" + cardno );
                            }
                        }
                    }
                }

                LblMember_PolicyValid.Text = isvalidmember;
                string approvedamount1 = Convert.ToString(Rem_Amt);
                lblRemAmt.Text = approvedamount1.Remove(approvedamount1.IndexOf('.'));
                TxtHidRemAmt.Value = approvedamount1.Remove(approvedamount1.IndexOf('.'));
                LblPreAuth.Text = preauthOpen;
                LblClaim.Text = claimsOpen;
                preauthOpen = null;
                claimsOpen = null;
                isvalidmember = null;
            }
            //else
            //{
            //    LBFindCardData.Visible = false;
            //    HLFindIdData.Visible = false;
            //}

            #endregion GetMembStatus_BalanceSum

            #region Previous Claims
            //new fields

            if (cardno.Length > 3 || tpaid.Length > 3)
            {
                string[] charArr = new string[] { "~", "!", "@", "#", "$", "%", "^", "&", "*", "(", ")", "_", "+", "}", "{", ":", "?", ">", "<", "`", "-", "=", "]", "[", "'", ";", "/", ".", ",", " " };
                for (int i = 0; i < charArr.Length; i++)
                {
                    if (cardno.Contains(charArr[i]))
                    {
                        cardno = cardno.Replace(charArr[i], "");
                    }
                    if (tpaid.Contains(charArr[i]))
                    {
                        tpaid = tpaid.Replace(charArr[i], "");
                    }
                }
                a_ViewClaims.HRef = QueryStringModule.Encrypt("~/OP_Payer/OP_PayerMemberPreauthClaimData.aspx?cardno=" + cardno + "&membid=" + tpaid);
                a_RelClaims.HRef = QueryStringModule.Encrypt("~/OP_CGHS/OP_PreathRelatedEarlierRefno.aspx?refno=" + refno);
            }
            #endregion

            #region CGHSData

            //CGHS/ECHS Data Bind
            ddlstatus.Items.Add("Select Status");
            if ((entitycode.Contains("CGHS")) || (entitycode.Contains("ECHS")))
            {
                if (tparesponse.Length > 3)
                {
                    flag = false;
                }
                else
                {
                    foreach (System.Web.UI.WebControls.ListItem item in Tpastatus)
                    {
                        if ((item.Value.Equals("1")) || (item.Value.Equals("5")) || (item.Value.Equals("6")) || (item.Value.Equals("8")))
                        {
                            ddlstatus.Items.Add(item);
                        }
                        if (lblreqtypeh.Text == "ENHANCE")
                        {
                            if (item.Value.Equals("14"))
                            {
                                ddlstatus.Items.Add(item);
                            }
                        }
                    }
                }
            }
            else
            {
                if (tparesponse.Length > 3)
                {
                    flag = false;
                    BtnClaimRem.Visible = false;
                    if (preauthstatusString.Contains("CANCELLED"))
                    {
                        //BtnCancelPreauth.Visible = false;
                    }
                }
                else
                {
                    double TotalAppAmount = 0;
                    if (Double.TryParse(approvedamount, out TotalAppAmount))
                    {
                        TotalAppAmount = Convert.ToDouble(approvedamount);
                    }
                    if ((hosprequest == "SUBMITTED") || (hosprequest == "INFO SUBMITTED") || (hosprequest == "EMERGENCY") || (hosprequest == "RECONSIDER") || (hosprequest == "ENHANCE") || (hosprequest == "EMERGENCY SUBMITTED"))
                    {
                        if (TotalAppAmount > 0)                        //
                        {
                            foreach (System.Web.UI.WebControls.ListItem item in Tpastatus)
                            {

                                if (lblreqtypeh.Text == "ENHANCE" && (item.Value.Equals("14")) || lblreqtypeh.Text == "RECONSIDER" && (item.Value.Equals("14")) || (item.Value.Equals("1")) || (item.Value.Equals("4")))
                                {
                                    ddlstatus.Items.Add(item);

                                }
                                else if ((item.Value.Equals("1")) || (item.Value.Equals("3")) || (item.Value.Equals("2")) || (item.Value.Equals("14")))
                                {
                                    if (lblreqtypeh.Text != "ENHANCE" && lblreqtypeh.Text != "RECONSIDER" && item.Value != "2" && item.Value != "3" && (item.Value.Equals("14")))
                                    {
                                        ddlstatus.Items.Add(item);
                                    }
                                }

                            }
                        }
                        else if (hosprequest == "EMERGENCY SUBMITTED")
                        {
                            foreach (System.Web.UI.WebControls.ListItem item in Tpastatus)
                            {
                                if ((item.Value.Equals("15")))
                                {
                                    ddlstatus.Items.Add(item);
                                }
                            }
                        }
                        else
                        {
                            if (!userrole.Equals("Senior Validator"))
                            {
                                foreach (System.Web.UI.WebControls.ListItem item in Tpastatus)
                                {
                                    if ((item.Value.Equals("1")) || (item.Value.Equals("2")) || (item.Value.Equals("3")))
                                    {
                                        ddlstatus.Items.Add(item);
                                    }
                                }
                            }

                        }
                    }
                    else if (hosprequest == "CANCEL")
                    {
                        foreach (System.Web.UI.WebControls.ListItem item in Tpastatus)
                        {
                            if (item.Value.Equals("11") || item.Value.Equals("1")) //Added by Nithya on 4/11/2015 - cancel with need more info
                            {
                                ddlstatus.Items.Add(item);
                            }
                        }
                    }
                    else
                    {
                        flag = false;
                    }
                    
                }
            }   //End of if CGHS/ECHS
            if (entitytype.Equals("D") || entitytype.Equals("H"))
            {
                TR_BalanceSumAssured.Visible = false;
                TR_BalanceSumAssured1.Visible = false;
                TR_AppAmt0.Visible = false;
                ddlstatus.Visible = false;
                LblStatus.Visible = true;
                TR_AppRemarks.Visible = false;
                TR_Validator.Visible = false;
                TR_CGHS_ECHS.Visible = false;
                TR_AppRemarks.Visible = true;
                txtAppRemarks.Disabled = true;
            }
            
            if (userrole.Equals("Claims Validator"))
            {
                txtAppRemarks.Value = "";
            }
            else if (userrole.Equals("Approver"))
            {
                if (tparesponse.Equals(""))
                {
                     txtAppRemarks.Value = "";
                }
            }

            //============BSI=============
            string strRcardno = Label2.Text;
            string strURN = Label1.Text;
            //DisplayBalanceSumInsured(entitycode, strRcardno, strURN);


            //=============================
            #endregion CGHSData

            #region "BSI"
            //Added by Nithya on 24/9/2015
            if (!userrole.ToLower().Contains("preauthorizer"))
            {
                if (entitycode == TNEntitycode || entitycode == DemoTNEntitycode)
                {
                    if (entitycode == DemoTNEntitycode)
                    {
                        cmchistnPolicyNo = DemocmchistnPolicyNo;
                        //----Live TN Scheme Balance Sum Testing-----
                    }
                    displayPolicyPackageBuffer(entitycode, refno, strRcardno, strURN, cmchistnPolicyNo, "N");
                }
                else
                {
                    string PolicyId = "";

                    string cachekey1 = "PISEnable_" + entitycode;
                    if (Cache[cachekey1] == null)
                    {
                        objEnablePayerValidatorRole.isPayerPlatformEnable(entitycode);
                    }

                    bool isPISEnabled = (bool)Cache[cachekey1];
                    if (isPISEnabled)
                    {
                        PolicyId = objPolicyBAL.GetMemberPolicyProductId(strRcardno, strURN, entitycode);
                        strURN = Label1.Text;
                        displayPolicyPackageBuffer(entitycode, refno, strRcardno, strURN, PolicyId, "Y");
                    }
                    TR_BalanceSumAssured.Visible = false;
                    TR_BalanceSumAssured1.Visible = false;
                }
            }
            else
            {
                TR_PackageBuffer.Visible = false;
            }
            #endregion
                             
        }
        catch (Exception Ex)
        {
            appErr.Err_Log_Write("display() ->  " + refno + "-" + Ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
            throw Ex;
        }
    }

    private void GetPreauthHistoryGrid(string refno)
    {
        DataTable dt = null;
        try
        {
            objOPPreAuthBAL = new OPPreAuthBAL();
            dt = objOPPreAuthBAL.FillHospitalTPAHistoryGrid(refno);
            if (dt.Rows.Count > 0)
            {
                HistoryGridView.DataSource = dt;
                HistoryGridView.DataBind();
            }
            else
            {
                dt = null;
                HistoryGridView.DataSource = dt;
                HistoryGridView.DataBind();
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    protected void FillReportGridView()
    {
        DataTable gridDt = new DataTable();
        DataTable filedt = new DataTable();
        gridDt.Columns.Add("uploadedfiles");
        gridDt.Columns.Add("remarks");
        string refno = Convert.ToString(decrefno);
        filedt = objOPPreAuthBAL.FillReportsGrid(refno);
        if (filedt.Rows.Count > 0)
        {
            LbDownloadAll.Visible = true;
            TR_Download.Visible = true;
            DataRow row = filedt.Rows[0];
            string[] FileUpload = new string[10];
            string[] remarksArr = new string[10];
            for (int i = 1; i < 11; i++)
            {
                FileUpload[i - 1] = row[i].ToString();
            }
            for (int i = 11; i <= 20; i++)
            {
                remarksArr[i - 11] = row[i].ToString();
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

    protected void FillHistoryReportGridView(string refno ,string historyid)
    {
        DataTable gridDt = new DataTable();
        DataTable filedt = new DataTable();
        gridDt.Columns.Add("uploadedfiles");
        gridDt.Columns.Add("remarks");

        filedt = objOPPreAuthBAL.FillHistoryReportGridView(refno, historyid);
        if (filedt.Rows.Count > 0)
        {
            DataRow row = filedt.Rows[0];
            string[] FileUpload = new string[10];
            string[] remarksArr = new string[10];
            for (int i = 1; i < 11; i++)
            {
                FileUpload[i - 1] = row[i].ToString();
            }
            for (int i = 11; i <= 20; i++)
            {
                remarksArr[i - 11] = row[i].ToString();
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

    protected void DisplayHistoryInformation(string refno, string historyid)
    {
        objOPPreAuthBAL = new OPPreAuthBAL();
        DataTable Histdt = null;
        string preauthstatusString = "";
        string claimstatus = "";
        string hosprequest = "";
        string tparesponse = "";
        string hid = "";
        string approvedamount = "";
        string entitytype = Convert.ToString(Session["entitytype"]);
        string userrole = Convert.ToString(Session["userRole"]);
        try
        {
            a_ViewClaims.Visible = false;
            a_mailBox.Visible = false;
            a_intMessages.Visible = false;
            a_RelClaims.Visible = false;
            LBFindCardData.Visible = false;
            HLFindIdData.Visible = false;
            HLFindIdData.Visible = false;
            View_PackageRate.Visible = false;
            Histdt = new DataTable();
            if (entitytype.Equals("D") || entitytype.Equals("H"))
            {
                TR_CGHS_ECHS.Visible = false;
                TR_Validator.Visible = false;
                TR_AppRemarks.Visible = true;
                ddlstatus.Visible = false;
                LblStatus.Visible = true;
                TR_AppAmt0.Visible = false;
                Tr_dcname.Visible = false;
            }
            else if (entitytype.Equals("T"))
            {
                TR_AppAmt0.Visible = false;
                ddlstatus.Visible = false;
                LblStatus.Visible = true;
            }
            FillHistoryReportGridView(refno, historyid);
            Histdt = objOPPreAuthBAL.GetHistoryInformation(refno, historyid);
            if (Histdt.Rows.Count > 0)
            {
                DataRow dr = Histdt.Rows[0];
                preauthstatusString = dr["preauthstatus"].ToString();
                hosprequest = dr["hosprequest"].ToString();
                lblpname.Text = dr["PR_NAME"].ToString();
                lblage.Text = dr["PR_AGE"].ToString();
                lblsex.Text = dr["PR_SEX"].ToString();
                lblMembcast.Text = dr["MEMBCATEGORY"].ToString();                        
                lblDateOfBirth.Text = dr["DATE_OF_BIRTH1"].ToString();
                lbltpa.Text = dr["PR_TPA"].ToString();
                lblPayerZone.Text = dr["TPAZONE"].ToString();
                Label1.Text = dr["PR_TPAID"].ToString();                         
                Label2.Text = dr["PR_POLNO"].ToString();                        
                lblMaritalStatus.Text = dr["MARITAL_STATUS"].ToString();

                //Added by Nithya on 19/11/2014 - enrolmentType
                if (!String.IsNullOrEmpty(dr["EnrolmentType"].ToString()))
                {
                    hidEnrolmentType.Value = dr["EnrolmentType"].ToString();
                    lblEnrolmentTypeDesc.Text = dr["EnrolementTypeDescDisp"].ToString();
                }
                else
                {
                    hidEnrolmentType.Value = "0";
                    lblEnrolmentTypeDesc.Text = "None";
                }
                //Added by Nithya on 10/01/2018 - Aadhaar Seeding
                lblAadhaarSeeding.Text = dr["AADHAARSEEDING"].ToString() == "Y" ? "Yes" : "No";
                hidAadhaarSeeding.Value = Convert.ToString(dr["AADHAARSEEDING"]).Trim();

                string isChild = dr["IS_CHILD"].ToString();
                if (isChild.Equals("False"))
                {
                    lblChildYesNo.Text = "No";
                }
                else
                {
                    lblChildYesNo.Text = "Yes";
                }
                //new fileds added

                lblcardtype.Text = dr["FAMILYCARDTYPE"].ToString();
                lblfamilytype.Text = dr["FAMILYTYPE"].ToString();
                lblfamilyheadname.Text = dr["FAMILY_HEAD_NAME"].ToString();
                string relationwithhead = dr["RELATION"].ToString();
                if (relationwithhead.Length > 3)
                {
                    string[] relation = relationwithhead.Split('|');
                    if (relation[1].ToString().Length > 3)
                    {
                        lblrelationwithfamhead.Text = relation[1].ToString();
                    }
                }
                Lblprovider.Text = dr["DCNAME"].ToString();
                LblVillage.Text = dr["VILLAGE"].ToString();
                LblCity.Text = dr["CITY"].ToString();                                        
                LblDistrict.Text = dr["DISTRICT"].ToString();
                LblPostalCode.Text = dr["POSTCODE"].ToString();
                lblState.Text = dr["STATE"].ToString();
                lblCountry.Text = dr["COUNTRY"].ToString();
                lbladdr.Text = dr["PR_ADD"].ToString();
                lblmail.Text = dr["PR_MAILID"].ToString();
                lblmobile.Text = dr["PR_MOBILE"].ToString();
                lbl0PNo.Text = dr["PATIENT_IP_NO"].ToString();
                LblInscompname.Text = dr["PR_INSCOMP"].ToString();
                lblCardIssueDate.Text = dr["CARD_ISSUE_DATE1"].ToString();
                lblReportgDateHospital.Text = dr["DATE_REPORTING_NWH1"].ToString();                        
                lblReferalType.Text = dr["REFERAL_TYPE"].ToString();
                lblDateOfReferal.Text = dr["DATE_OF_REFERAL1"].ToString();
                lblReferalID.Text = dr["REFERRER_ID"].ToString();
                lblReferalRemarks.Text = dr["REFERRER_REMARKS"].ToString();
                lblaail.Text = dr["ADAILMENT"].ToString();                              
                lbldurpail.Text = dr["DURADALIMENT"].ToString();
                lblrcf.Text = dr["RELAVENTCLINFIND"].ToString();
                lblprodiag.Text = dr["EARHISOFAILMENT"].ToString();
                lbldoctor.Text = dr["REF_DOCTOR"].ToString();
                lbldoctorRegno.Text = dr["DOCTORREGNO"].ToString();
                lblDCName.Text = dr["REF_HOSPNAME"].ToString(); //objOPPreAuthBAL.GetHospitalName(dr["REF_HOSPCODE"].ToString());
                lblDCLocation.Text = dr["REF_HOSPCODE_LOC"].ToString();
                lblDCAddress.Text = dr["REF_HOSPCODE_ADD"].ToString();
                lblDCContactNo.Text = dr["REF_HOSPCODE_PHNO"].ToString();
                lblICD1.Text = dr["ICD1"].ToString();
                lblICD2.Text = dr["ICD2"].ToString();
                lblICD3.Text = dr["ICD3"].ToString();
                lblICD4.Text = dr["ICD4"].ToString();
                lbladate.Text = dr["ADATE1"].ToString();
                lbltreatingdoc.Text = dr["TREATDOCTOR"].ToString();
                lbltreatdcoregno.Text = dr["DOCTORREGNO"].ToString();

                ViewState["DCCODE"] = dr["DCCODE"].ToString(); ;
                ViewState["PACKAGE_PRO"] = dr["PACKAGE_PRO"].ToString();

                string pkgrate = "";                
                if (dr["PACKAGE_PRO"].ToString().Length > 2)
                {
                    pkgrate += dr["PACKAGE_PRO"].ToString() + " : " + dr["PACKAGE_RATE"].ToString();
                }
                if (dr["PACKAGE_PROC2"].ToString().Length > 2)
                {
                    pkgrate += "<br />" + dr["PACKAGE_PROC2"].ToString() + " : " + dr["PACKAGE_RATE2"].ToString(); 
                }
                if (dr["PACKAGE_PROC3"].ToString().Length > 2)
                {
                    pkgrate += "<br />" + dr["PACKAGE_PROC3"].ToString() + " : " + dr["PACKAGE_RATE3"].ToString(); 
                }
                if (dr["PACKAGE_PROC4"].ToString().Length > 2)
                {
                    pkgrate += "<br />" + dr["PACKAGE_PROC4"].ToString() + " : " + dr["PACKAGE_RATE4"].ToString(); 
                }
                if (dr["PACKAGE_PROC5"].ToString().Length > 2)
                {
                    pkgrate += "<br />" + dr["PACKAGE_PROC5"].ToString() + " : " + dr["PACKAGE_RATE5"].ToString(); 
                }
                if (dr["PACKAGE_PROC6"].ToString().Length > 2)
                {
                    pkgrate += "<br />" + dr["PACKAGE_PROC6"].ToString() + " : " + dr["PACKAGE_RATE6"].ToString();
                }
                if (dr["PACKAGE_PROC7"].ToString().Length > 2)
                {
                    pkgrate += "<br />" + dr["PACKAGE_PROC7"].ToString() + " : " + dr["PACKAGE_RATE7"].ToString();
                }
                if (dr["PACKAGE_PROC8"].ToString().Length > 2)
                {
                    pkgrate += "<br />" + dr["PACKAGE_PROC8"].ToString() + " : " + dr["PACKAGE_RATE8"].ToString();
                }
                if (dr["PACKAGE_PROC9"].ToString().Length > 2)
                {
                    pkgrate += "<br />" + dr["PACKAGE_PROC9"].ToString() + " : " + dr["PACKAGE_RATE9"].ToString();
                }
                if (dr["PACKAGE_PROC10"].ToString().Length > 2)
                {
                    pkgrate += "<br />" + dr["PACKAGE_PROC10"].ToString() + " : " + dr["PACKAGE_RATE10"].ToString();
                }

                lblPackageRate.Text = pkgrate;

                //lblPackageRate.Text = dr["PACKAGE_PRO"].ToString();
                lbltcost.Text = dr["TREATMENTCOST"].ToString();
                lblcinwords.Text = dr["TCINWORDS"].ToString();
                lblremarks.Text = dr["PROVIDER_REMARKS"].ToString();
                lblsubmittime.Text = dr["SUBMISSIONTIME1"].ToString();
                lblauthtime.Text = dr["authorizedtime1"].ToString();
                //LblMember_PolicyValid.Text = dr[""].ToString();                        //                         
                //lblRemAmt.Text = dr[""].ToString();                                    //         
                lblapproovedamt.Text = dr["APPAMOUNT"].ToString();
                lblamtinwords.Text = dr["APPAMOUNTWORDS"].ToString();
                tparesponse = dr["tparesponse"].ToString();
                lblreqtypeh.Text = dr["HOSPREQUEST"].ToString();
                ViewState["hid"] = hid;
                approvedamount = dr["TOTALAPPAMOUNT"].ToString();
                //txtAppRemarks.Value = dr["REMARKS"].ToString();
                lblauthtime.Text = dr["processtime"].ToString();
                LBLauthNo.Text = dr["AUTHRIZATIONNO"].ToString();
                TxtClaimno.Text = dr["CLAIMNO"].ToString();
                LBLauthNo.Enabled = false;
                TxtClaimno.Enabled = false;
                if (userrole.Contains("Approver"))
                {
                    txtAppRemarks.Value = dr["REMARKS"].ToString();
                }
                if (userrole.Contains("Claims Validator"))
                {
                    LblStatus.Visible = true;
                    txtAppRemarks.Value = dr["REMARKS"].ToString();
                }
                TxtValidation.Text = dr["VREMARKS"].ToString();
                LblStatus.Text = dr["TPARESPONSE"].ToString();
                TR_ProcessInfo1.Visible = true;
                lblapproovedamt.Text = dr["APPAMOUNT"].ToString();
                lblamtinwords.Text = dr["APPAMOUNTWORDS"].ToString();
                txtAppRemarks.Value = dr["REMARKS"].ToString();

                //Added by Nithya on 26/6/2019 - Draft Submit Time
                if (userrole.ToLower() != "viewer" || userrole.ToLower() != "op preauthorizer")
                {
                    lblDraftSubmitTimeHead.Visible = true;
                    lblDraftSubmitTime.Text = dr["DraftSubmit1"] != DBNull.Value ? dr["DraftSubmit1"].ToString() : string.Empty;
                }
                if (dr["FirstPreAuthSubmit1"] != DBNull.Value)
                {
                    lblFirstSubmitTime.Text = dr["FirstPreAuthSubmit1"].ToString();
                }
                if (dr["Verify_FirstPreAuthSubmit"] != null && dr["Verify_FirstPreAuthSubmit"].ToString().Equals("Y"))
                {
                    chkFirstSubmitTime.Checked = true;
                }
                chkFirstSubmitTime.Enabled = false;

                #region "BSI"
                //Added by Nithya on 24/9/2015
                string entitycode = "";
                if (entitytype.Equals("D") || entitytype.Equals("H"))
                {
                    entitycode = objOPPreAuthBAL.GetTpaCode(refno);
                }
                else
                {
                    entitycode = Convert.ToString(Session["entitycode"]);
                }
                if (dr["processtime"].ToString().Length > 6)
                {
                    LblApproverTime.Text = "Approved By - " + dr["approvedby"].ToString() + " at Time: " + dr["processtime"].ToString();
                }
                if (dr["VTIME"].ToString().Length > 6)
                {
                    LblValidatorTime.Text = "Validated By " + dr["VID"].ToString() + " at Time: " + dr["VTIME"].ToString();
                }
                string strRcardno = Label2.Text;
                string strURN = Label1.Text;
                if (entitycode == TNEntitycode || entitycode == DemoTNEntitycode)
                {
                    if (entitycode == DemoTNEntitycode)
                    {
                        cmchistnPolicyNo = DemocmchistnPolicyNo;
                        //----Live TN Scheme Balance Sum Testing-----
                    }
                    displayPolicyPackageBuffer(entitycode, refno, strRcardno, strURN, cmchistnPolicyNo, "N");
                }
                else
                {
                    string PolicyId = "";

                    string cachekey1 = "PISEnable_" + entitycode;
                    if (Cache[cachekey1] == null)
                    {
                        objEnablePayerValidatorRole.isPayerPlatformEnable(entitycode);
                    }

                    bool isPISEnable = (bool)Cache[cachekey1];
                    if (isPISEnable)
                    {
                        PolicyId = objPolicyBAL.GetMemberPolicyProductId(strRcardno, strURN, entitycode);
                        strURN = Label1.Text;
                        displayPolicyPackageBuffer(entitycode, refno, strRcardno, strURN, PolicyId, "Y");
                    }
                    TR_BalanceSumAssured.Visible = false;
                    TR_BalanceSumAssured1.Visible = false;
                }
                #endregion

            }
        }
        catch (Exception Ex)
        {
            appErr.Err_Log_Write("DisplayHistoryInformation() ->  " + refno + "-" + historyid + "-" + Ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
            throw Ex;
        }
    }

    private void GridCardDatafill(DataTable memberDt)
    {
        string entitycode = Convert.ToString(Session["entitycode"]);
        string policy = Label2.Text.Trim();
        DataTable newdt = null;
        try
        {
            newdt = new DataTable();
            if (memberDt.Rows.Count > 0)
            {
                //for (int j = 0; j < memberDt.Rows.Count; j++)
                //{
                //    string memmberids = Convert.ToString(memberDt.Rows[j].ItemArray.GetValue(3));
                    string memmberids = Convert.ToString(memberDt.Rows[0].ItemArray.GetValue(3));
                    string[] memebridsArr = memmberids.Split('|');

                    newdt.Columns.Add("MEMBERID");
                    newdt.Columns.Add("POLICYNO");

                    for (int i = 0; i < memebridsArr.Length; i++)
                    {
                        string[] tempArr =  { memebridsArr[i], policy };
                        newdt.LoadDataRow(tempArr, true);
                    }
                //}

                GridCardData.DataSource = newdt;
                GridCardData.DataBind();
            }
            else
            {
                LblMsg.Text = "There is no Item to Show.";
            }
        }
        finally
        {
            if (newdt != null) newdt.Dispose();
            if (memberDt != null) memberDt.Dispose();
        }
    }

    private bool CheckApprovalLimit()
    {
        objRoleAppLimit = new RoleAppLimitBAL();
        string entitycode = Convert.ToString(Session["entitycode"]);
        string userrole = Convert.ToString(Session["userrole"]);
        string entitytype = Convert.ToString(Session["entitytype"]);
        bool retvalue = true;
        string cachkey = Convert.ToString(Session["entitycode"]) + "_" + Convert.ToString(Session["userRole"]) + "_limit";
        int appamnt = 0;
        if (txtappamount.Text.Trim().Length > 0)
        {
            appamnt = Convert.ToInt32(txtappamount.Text.Trim());
        }
        if (Cache[cachkey] == null)
        {
            objRoleAppLimit.GetApprovalLimit(entitycode, userrole, entitytype);
        }
        long result = 0;
        string applimit = Convert.ToString(Cache[cachkey]).Trim();
        if (applimit.Length > 0)
        {
            if (Int64.TryParse(applimit, out result))
            {
                if ((result > 0) && (appamnt > result))
                {
                    retvalue = false;
                }
            }
        }
        cachkey = null;
        applimit = null;

        return retvalue;
    }

    private bool Check_PackageRateAvailable(string payercode, string providercode)
    {
        OPPackageBAL = new OPPackageBAL();
        bool result = OPPackageBAL.Check_PackageRateAvailable(payercode, providercode);
        return result;
    }

    private void DisplayBalanceSumInsured(string entitycode, string strRcardno, string strURN)
    {
        objOPPreAuthBAL = new OPPreAuthBAL();
        try
        {
            strRcardno = Label2.Text;
            strURN = Label1.Text;
            //TR_BalanceSumAssured.Visible = true;
            TR_BalanceSumAssured1.Visible = true;
            string strRemAmt = objOPPreAuthBAL.DisplayBalanceSumInsured(entitycode, strRcardno, strURN);
            lblRemAmt.CssClass = "gridheader";
            lblRemAmt.Text = strRemAmt.ToString();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    private void displayPolicyPackageBuffer(string entitycode, string refno, string strRcardno, string strURN, string PolicyId, string isMemberEnabled)
    {
        try
        {
            objPreAuthBAL = new PreAuthBAL();
            DataTable dt = new DataTable();
            double TotalAppAmount = 0;
            double PolicySum = 0;
            double BalanceAmount = 0;
            double PackageBuffer = 0;
            string userrole = Session["userrole"].ToString();
            dt = objPreAuthBAL.BalanceSumInsuredWithBuffer(entitycode, refno, strRcardno, strURN, PolicyId, "OP-P", isMemberEnabled, userrole);
            if (dt.Rows.Count > 0)
            {
                lblIsPkgBuffer.Text = dt.Rows[0]["isPackageBuffer"].ToString();
                lblPolicySum.Text = dt.Rows[0]["PolicySumAssured"].ToString() + " / " + dt.Rows[0]["PackageRateBuffer"].ToString();
                lblTotalClaimed.Text = dt.Rows[0]["TotalClaimedAmount"].ToString() + " / " + lbltcost.Text;

                if (Double.TryParse(dt.Rows[0]["PolicySumAssured"].ToString(), out PolicySum))
                {
                    PolicySum = Convert.ToDouble(dt.Rows[0]["PolicySumAssured"].ToString());
                }
                if (Double.TryParse(dt.Rows[0]["TotalClaimedAmount"].ToString(), out TotalAppAmount))
                {
                    TotalAppAmount = Convert.ToDouble(dt.Rows[0]["TotalClaimedAmount"].ToString());
                }
                if (Double.TryParse(dt.Rows[0]["PackageRateBuffer"].ToString(), out PackageBuffer))
                {
                    PackageBuffer = Convert.ToDouble(dt.Rows[0]["PackageRateBuffer"].ToString());
                }

                hidTotalClaimed.Value = TotalAppAmount.ToString();
                hidPackageRateBuffer.Value = PackageBuffer.ToString();

                BalanceAmount = (PolicySum + PackageBuffer) - TotalAppAmount;
                lblPkgBuffer.Text = BalanceAmount.ToString();

                if (dt.Rows[0]["isCmoBuffer"].ToString().Equals("Yes"))
                {
                    lblCmoBuffer.Text = " / CMO Approval";
                    lblIsCmoBuffer.Text = " / " + dt.Rows[0]["isCmoBuffer"].ToString();
                }
                if (dt.Rows[0]["isCHBuffer"].ToString().Equals("Yes"))
                {
                    lblCHBuffer.Text = " / CH Approval";
                    lblIsCHBuffer.Text = " / " + dt.Rows[0]["isCHBuffer"].ToString();
                }
            }
            else
            {
                TR_PackageBuffer.Visible = false;
            }
        }
        catch (Exception Ex)
        {
            appErr.Err_Log_Write("displayPolicyPackageBuffer() ->  " + refno + "-" + Ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
            throw Ex;
        }
    }

    #endregion

 

    protected void preDocument_Click(object sender, EventArgs e)
    {
        DataTable dt = new DataTable();
        string refno = LBLRefId.Text.Trim();
        objOPPreAuthBAL = new OPPreAuthBAL();
        dt = objOPPreAuthBAL.GetDCPreauth_Documents(refno);
        if (dt.Rows.Count > 0)
        {
            DownloadCosolidatedFiles(dt, "OPPREAUTH", refno);
        }
    }
    protected void claimDocument_Click(object sender, EventArgs e)
    {
        DataTable dt = new DataTable();
        OPClaimsBAL objOPClaimBAL = new OPClaimsBAL();
        string refno = LBLRefId.Text.Trim();
        dt = objOPClaimBAL.GetDCClaims_Documents(refno);
        if (dt.Rows.Count > 0)
        {            
            DownloadCosolidatedFiles(dt, "OPCLAIMS",refno);
        }
    }
    protected void DownloadCosolidatedFiles(DataTable dt, string filetype, string refno)
    {
        bool filesfind = true;
	string TempPath = ConfigurationManager.AppSettings["TempFolder"];
            string sessionID = Path.Combine(TempPath, Session.SessionID);
            //TempPath = Path.Combine(sessionID, refno);
            string folderName = refno + "_" + DateTime.Now.ToString("MMddyyyyHHmmssfff");
            TempPath = Path.Combine(sessionID, folderName);
            if (!Directory.Exists(TempPath))
            {
                Directory.CreateDirectory(TempPath);
            }
        try
        {
            

            OPClaimsBAL objOPClaimBAL = new OPClaimsBAL();
            string[] fPath = new string[50];
            FileInfo filetotal, tempfile;
            string fext = "";
            bool flagcreate = false;
            bool isopen = true;
            string fixedpath = fBAL.getUploadPath(filetype); //added by Karthick on 15-12-2014 - file upload download

            //string refno = LBLRefId.Text.Trim();
            string dcfilename = "";
            if (filetype.Equals("OPPREAUTH"))
            {
                dcfilename = "DCPREAUTH";
            }
            else
            {
                dcfilename = "DCCLAIMS";
            }

            string pdfFilePath = fixedpath + refno + "_" + dcfilename + "_Document.pdf";
            string zipFilePath = fixedpath + refno + "_" + dcfilename + "_Document.zip";
            // Modified by Karthi download / upload on  23-04-2014
            pdfFilePath = objUnZipFile.ReplaceSpecialCharacters(pdfFilePath);
            zipFilePath = objUnZipFile.ReplaceSpecialCharacters(zipFilePath);
            int filesz = dt.Rows.Count;
            for (int i = 0; i < filesz; i++)
            {
                String getfiles = dt.Rows[i]["Files"].ToString();
                if (getfiles.Trim().Length > 7)
                {
                    // Modified by Karthi download / upload on  23-04-2014
                    string outFile = fBAL.downloadConsolidatedFiles(filetype, getfiles, TempPath);
                    fPath[i] = !(string.IsNullOrEmpty(outFile)) ? outFile.ToString() : null;
                    if (outFile == null && filesfind == true)
                    {
                        filesfind = false;
                    }
                    if (outFile.ToString().Equals("FileServerDown"))
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The server is busy. Please download the file after sometime.');", true);
                        MessageLBL.Text = "The server is busy. Please download the file after sometime.";
                        return;
                    }
                }
            }

            if (filesfind == false)
            {
                MessageLBL.Text = "Files Not Found to Download.";
                return;
            }

            //Check for the newly uploaded files
            filetotal = new FileInfo(zipFilePath);
            if (filetotal.Exists)
            {
                for (int i = 0; i < filesz; i++)
                {
                    if (fPath[i] != null)
                    {
                        if (!(fPath[i].ToString().Contains("http://")))
                        {
                            tempfile = new FileInfo(fPath[i]);
                            if (tempfile.Exists)
                            {
                                if (tempfile.LastWriteTime > filetotal.LastWriteTime)
                                {
                                    flagcreate = true;
                                    break;
                                }
                            }
                        }
                    }
                }
            }
            else
            {
                flagcreate = true;
            }

            if (flagcreate)
            {
                try
                {
                    Document newDocument = new Document();
                    PdfWriter pdfWriter = PdfWriter.GetInstance(newDocument, new FileStream(pdfFilePath, FileMode.Create));
                    newDocument.Open();
                    PdfContentByte pdfContentByte = pdfWriter.DirectContent;
                    int currentPage = 1;
                    bool pdfNewPageFlag = true;
                    int pdfPageCount = 0;
                    PdfOutline root = pdfContentByte.RootOutline;

                    float ratio;
                    float w0;
                    float h0;
                    float w1;
                    float h1;

                    string fname;
                    bool flag = true;
                    bool fileexists = false;
                    int count = 0;

                    for (int i = 0; i < filesz; i++)
                    {
                        if (fPath[i] != null)
                        {
                            //if (File.Exists(fPath[i]))
                            //{
                                fileexists = true;
                                break;
                            //}
                        }
                    }

                    if (fileexists)
                    {
                        w0 = newDocument.PageSize.Width - 50;
                        h0 = newDocument.PageSize.Height - 10;

                        PdfOutline oline1 = new PdfOutline(root, PdfAction.GotoLocalPage(1, new PdfDestination(PdfDestination.XYZ, -1, 10000, 0), pdfWriter), "Discharge Summary and Reports", true);

                        for (int i = 0; i < filesz; i++)
                        {
                            if (fPath[i] != null)
                            {
                                //if (File.Exists(fPath[i]))
                                //{
                                    string filetotalext = fPath[i];
                                    fname = (filetotalext.Remove(0, fixedpath.Length + refno.Length));
                                    int pos = filetotalext.LastIndexOf(".");
                                    fext = filetotalext.Substring(pos, filetotalext.Length - pos);
                                    fext = fext.ToLower();
                                    if (fext == ".pdf")
                                    {
                                        PdfReader inputdoc = new PdfReader(fPath[i]);
                                        count = inputdoc.NumberOfPages;
                                        for (int page = 1; page <= count; page++)
                                        {
                                            newDocument.NewPage();
											newDocument.SetPageSize(new iTextSharp.text.Rectangle(PageSize.A3));
                                            pdfPageCount++;
                                            if (pdfNewPageFlag == true)
                                            {
                                                PdfOutline oline11 = new PdfOutline(oline1, PdfAction.GotoLocalPage(pdfPageCount, new PdfDestination(PdfDestination.XYZ, -1, 10000, 0), pdfWriter), fname);
                                                pdfNewPageFlag = false;
                                            }

                                            PdfImportedPage importedPage = pdfWriter.GetImportedPage(inputdoc, page);
                                            pdfContentByte.AddTemplate(importedPage, 0, 0);
                                        }
                                        flag = true;
                                        inputdoc.Close();
                                    }
                                    else if (fext == ".jpg" || fext == ".jpeg" || fext == ".gif" || fext == ".png" || fext == ".tif" || fext == ".tiff" || fext == ".bmp")
                                    {
                                        newDocument.NewPage();
                                        pdfPageCount++;
                                        iTextSharp.text.Image gif = iTextSharp.text.Image.GetInstance(fPath[i]);
                                        h1 = gif.Height;
                                        w1 = gif.Width;
                                        ratio = h1 / w1;

                                        if (w1 > w0)
                                        {
                                            w1 = w0;
                                            h1 = ratio * w0;
                                        }
                                        if (h1 > h0)
                                        {
                                            h1 = h0;
                                            w1 = 1 / ratio * h0;
                                        }

                                        gif.ScaleToFit(w1, h1);
                                        newDocument.Add(gif);
                                        PdfOutline oline11 = new PdfOutline(oline1, PdfAction.GotoLocalPage(pdfPageCount, new PdfDestination(PdfDestination.XYZ, -1, 10000, 0), pdfWriter), fname);
                                        pdfNewPageFlag = false;
                                    }
                                //}
                                pdfNewPageFlag = true;
                            }
                        }
                    }



                    newDocument.Close();

                    if (File.Exists(pdfFilePath))
                    {
                        //Zipping consolidated pdf file
                        ZipOutputStream zipOut = new ZipOutputStream(File.Create(zipFilePath));
                        ZipEntry entry;
                        FileStream sReader;
                        byte[] buff;

                        filetotal = new FileInfo(pdfFilePath);

                        entry = new ZipEntry(filetotal.Name);
                        sReader = File.OpenRead(pdfFilePath);
                        buff = new byte[Convert.ToInt32(sReader.Length)];
                        sReader.Read(buff, 0, (int)sReader.Length);
                        entry.DateTime = filetotal.LastWriteTime;
                        entry.Size = sReader.Length;
                        sReader.Close();
                        zipOut.PutNextEntry(entry);
                        zipOut.Write(buff, 0, buff.Length);

                        zipOut.Finish();
                        zipOut.Close();
                        //Remove consolidated pdf file
						filetotal.Delete();
                    }
                }
                catch (Exception ex)
                {
                    isopen = false;
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Consolidated PDF file cannot be generated... Please download individual files.');", true);
                    //Added by Karthick Hiding error log from user on 16/03/2016
                    //LblMsg.Text = Err_Text;
                    //appErr.Err_Log_Write("LbDownloadAll_OnClick ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
                }
            }

            if (isopen)
            {
                //Transmit consolidated zip file
                filetotal = new FileInfo(zipFilePath);
                if (filetotal.Exists)
                {
                    Response.Clear();
                    Response.AddHeader("Content-Disposition", "attachment; filename=" + filetotal.Name);
                    Response.AddHeader("Content-Length", filetotal.Length.ToString());
                    Response.ContentType = "application/octet-stream";
                    //  Response.ContentType = "application/pdf";
                    Response.TransmitFile(filetotal.FullName);
                    Response.End();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Uploaded file(s) doesn\\'t exist.');", true);
                }
            }
        }
		catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            //LblMsg.Text = Err_Text;
            //appErr.Err_Log_Write("LbDownloadAll_OnClick ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            //LblMsg.Text = Err_Text;
            //appErr.Err_Log_Write("LbDownloadAll_OnClick ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {
            if (dt != null) dt.Dispose();
            if (Directory.Exists(TempPath))
            {
                Directory.Delete(TempPath, true);
            }
        }

    }

    protected void a_intMessages_Click(object sender, EventArgs e)
    {
        ViewState["NOMSG"] = "Y";
        //a_intMessages.HRef = ViewState["MsgURL"].ToString();
        string urlIntMsg = QueryStringModule.Encrypt(ViewState["MsgURL"].ToString());
        if (!ClientScript.IsClientScriptBlockRegistered(typeof(Page), "OpenWindow"))
            ClientScript.RegisterClientScriptBlock(typeof(Page), "OpenWindow", "window.open(\"" + urlIntMsg + "\",\"_blank\")", true);


        //Response.Redirect(ViewState["MsgURL"].ToString(),false);
    }

    protected void btnCaseWithHeld_Click(object sender, EventArgs e)
    {
        try
        {
            if (decrefno != null)
            {
                string refno = Convert.ToString(decrefno);
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.open('../PPN/TPA/UI/CaseWithHeldHistory.aspx?REFNO=" + QueryStringModule.EncryptParam("REFNO", refno) + "'); ", true);
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("btnCaseWithHeld_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("btnCaseWithHeld_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }
}
