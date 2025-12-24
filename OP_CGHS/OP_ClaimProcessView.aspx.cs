using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using ICSharpCode.SharpZipLib.Zip;
using System.Globalization;
using System.Threading;

public partial class OP_CGHS_OP_ClaimProcessView : System.Web.UI.Page
{
    #region PRIVATE FIELDS    
    OPClaimsBAL objClaimBAL = null;
    OP_ClaimsBrowserBO OPClaimsBrowserBO = null;
    HelperBAL objHelperBAL = null;
    OP_ExtendedClaimsBO OPExtendedClaimsBO = null;
    OPTPADetailsBO ObjOPTPADetailsBO = null;
    PreauthClaimsBAL objPreauthClaimsBAL = null;
    MasterTypeBAL objMasterTypeBAL = null;
    EnablePayerValidatorRoleBAL objEnablePayerValidatorRoleBAL = null;
    ClaimsBAL objIPClaimsBAL = null;
    PreAuthBAL objPreAuthBAL = null;
    string cmchistnPolicyNo = "116935";
    String TNEntitycode = "T_18193";
	string DemocmchistnPolicyNo = "117670";
    String DemoTNEntitycode = "T_19671";
    PolicyBAL objPolicyBAL = null;
    OPPreAuthBAL objOPPreAuthBAL = null;
    //Added by Nithya on 29/01/2014
    OPEPaymentBAL ObjOPEPaymentBAL = new OPEPaymentBAL();
    EnablePayerClaimsHeadPaymentBAL objEnablePayerClaimsHeadPaymentBAL = null;
    ClaimProcessFeesBAL objClaimProcess = new ClaimProcessFeesBAL();
    // Added by Karthi download / upload on  23-04-2014
    UnZipFile objUnZipFile = new UnZipFile();
    DownloadBAL fBAL = new DownloadBAL(); //added by Karthick on 15-12-2014 - file upload download
    // Added by karthi 30/10/2015
    int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);   
    int VideoUploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["VideoUploadFile_MaxSize"]);
    int Uploadinmb = 0;
    int VidUploadinmb = 0;
    //Added by Karthick Hiding error log from user on 16/03/2016
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
	int upload_filelength = Convert.ToInt32(ConfigurationManager.AppSettings["upload_filelength"]); // Added by karthi 04/05/2016
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    string bsiStrDate = HelperBAL.bsiStrDate;
    double bsiPolicySum = HelperBAL.bsiPolicySum;
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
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
            // Added by karthi 28/04/2014
            ViewState["upload_size"] = UploadFileMaxSize.ToString();
            ViewState["vid_upload_size"] = VideoUploadFileMaxSize.ToString();
			ViewState["upload_filelength"] = upload_filelength.ToString();
            Uploadinmb = ((UploadFileMaxSize / 1024) / 1024);
            VidUploadinmb = ((VideoUploadFileMaxSize / 1024) / 1024);
            lblupl_1.Text = "only in pdf, jpeg and jpg files, Size < " + Uploadinmb + " MB";
            lblvidupl_1.Text = "only in avi, flv, wmv, mp4, mkv, mpg and 3gp files, Size < " + VidUploadinmb + " MB";

            objHelperBAL = new HelperBAL();
            int HID = 0;
            lblmsg.Text = "";
            DataTable gdt = null;
            if (!IsPostBack)
            {
                string redirectURL = "../OP_PPN/OP_ClaimInbox.aspx";
                string userrole = Convert.ToString(Session["userrole"]);

                if (userrole.ToLower().Contains("rtpcr"))
                {
                    redirectURL= "../OP_PPN/OP_ClaimInbox_RTPCR.aspx";
                }

                string entitytype = Convert.ToString(Session["entitytype"]);
                string entitycode = Convert.ToString(Session["entitycode"]);
                if (Request.QueryString["refno"] != null)
                {
                    string refno = Request.QueryString["refno"].ToString();
                    ViewState["DP_refno"] = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"].ToString());
                    string DP_refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
                    //if (Request.QueryString["HID"] != null)
                    //{
                    //    HID = Convert.ToInt16(Request.QueryString["HID"].ToString());                       
                    //}
                    if ((DP_refno.Length > 3) && (DP_refno.Length <= 30))
                    {
                        if ((DP_refno.Contains("'")) || (DP_refno.Contains("--")) || (DP_refno.Contains(";")))
                        {
                            Session["msg"] = "Invalid Ref No.";
                            Response.Redirect(redirectURL);
                        }
                        else
                        {
                            txtTotCalimedAmt.Attributes.Add("OnKeyPress", "javascript:return allownumbers(event);");
                            txtTreatmentCost.Attributes.Add("OnKeyPress", "javascript:return allownumbers(event);");
                            txtappamount.Attributes.Add("OnKeyPress", "javascript:return allownumbers(event);");

                            if(userrole.ToLower().Contains("head"))
                            {
                                txtappamount.Attributes.Add("onblur", "javascript:return validateAmt(this);");
                            }
                            
                            txtTotCalimedAmt.Attributes.Add("OnPaste", "javascript:return false;");
                            txtTotCalimedAmt.Attributes.Add("autocomplete", "off");
                            txtTreatmentCost.Attributes.Add("OnPaste", "javascript:return false;");
                            txtTreatmentCost.Attributes.Add("autocomplete", "off");
                            txtappamount.Attributes.Add("OnPaste", "javascript:return false;");
                            txtappamount.Attributes.Add("autocomplete", "off");

                            objMasterTypeBAL = new MasterTypeBAL();
                            string mastertypecode = "DCPRE";
                            string masterentitycode = "HSPRINT";
                            objMasterTypeBAL = new MasterTypeBAL();
                            string IsDcPreauthEnable = objMasterTypeBAL.GetMasterTypeDataSet(mastertypecode, masterentitycode);
                            if (IsDcPreauthEnable.Equals("NO"))
                            {
                                HyperLinkOPRefId.Visible = false;
                                Tr_PreauthRemarks.Visible = false;
                                Tr_PreAppDetails.Visible = false;
                                Tr_AppAmt.Visible = false;
                                Tr_PreStatus.Visible = false;
                            }
                            else
                            {
                                HyperLinkOPRefId.NavigateUrl = QueryStringModule.Encrypt("~/OP_PPN/OP_PreAuthProcessView.aspx?refno=" + DP_refno);
                            }

                            //LBLHistoryId.Text = Convert.ToString(HID);
                            HyperLinkRefNo.Text = DP_refno;

                            if (Request.QueryString["refno"] != null && Request.QueryString["HID"] != null)
                            {
                                //refno = Convert.ToString(Request.QueryString["refno"]);
                                string strHid = QueryStringModule.DecryptParam("HID", Request.QueryString["HID"].ToString());
                                HID = Convert.ToInt16(strHid);
                                displayHistoryInfo(DP_refno, HID);
                                TR_HistoryHd.Visible = true;
                                LBLHistoryId.Visible = true;
                                btnProcess.Visible = false;
                                BtnClaimSubmit.Visible = false;
                                BtnReRequest.Visible = false;
                                LBLHistoryId.Text = "HID : " + Convert.ToString(HID);
                                HyperLinkRefNo.NavigateUrl = QueryStringModule.Encrypt("OP_ClaimProcessView.aspx?refno=" + DP_refno);
                            }
                            else
                            {
                                if (entitytype.Equals("T"))
                                {
                                    objEnablePayerValidatorRoleBAL = new EnablePayerValidatorRoleBAL();
                                    string cachekey = "VRoleEnable_" + entitycode;
                                    if (Cache[cachekey] == null)
                                    {
                                        objEnablePayerValidatorRoleBAL.isvroleEnable_Entity(entitycode);
                                    }
                                    bool isvalREnable = (bool)Cache[cachekey];

                                    TR_TreatmentCost.Visible = false;
                                    string strPayerDetailsHead = "Payer";
                                    txtFromDate.Disabled = true;
                                    txtTreatmentCost.Enabled = false;
                                    txtProviderRemarks.Enabled = false;
                                    if (userrole.ToLower().Contains("validator"))
                                    {
                                        //btnSaveYes.Attributes.Add("onclick", "javascript:return ValidatorField('Validate');");
                                        //BtnClaimSubmit.Attributes.Add("onclick", "javascript:return FinalValidationValidator();");
                                        displayClaimInfo(DP_refno);
                                        lblCurrentStatus.Visible = true;
                                        lblPayerProcessRemarks.Text = "Validator Remarks";
                                        if (isvalREnable)
                                        {
                                            BtnClaimSubmit.Visible = true;
                                        }
                                        else
                                        {
                                            BtnClaimSubmit.Visible = false;
                                        }
                                        if ((lblCurrentStatus.Text.Contains("PRE-VALIDATED")) || (lblCurrentStatus.Text.Contains("NEED MORE INFO")) || (lblCurrentStatus.Text.Contains("APPROVED")) || (lblCurrentStatus.Text.Contains("DENIED")))
                                        {
                                            TR_Validator.Visible = true;

                                            //TR_PayerProcess.Visible = false;
                                            Tr_LblHead.Visible = false;
                                            Tr_claimno.Visible = false;
                                            Tr_tot_ClmAmt.Visible = false;
                                            Tr_AppAmt1.Visible = false;
                                            Tr_status.Visible = false;

                                            btnProcess.Visible = false;
                                            BtnClaimSubmit.Visible = false;
                                            ddlstatus.Enabled = false;
                                        }
                                        if ((lblCurrentStatus.Text.Contains("SUBMITTED")) || (lblCurrentStatus.Text.Contains("RECONSIDER")))
                                        {
                                            lblPayerStatus.Text = "Validator Status";
                                            ddlstatus.Items.Insert(0, "select");
                                            ddlstatus.Items.Insert(1, "PRE-VALIDATED");
                                            ddlstatus.Enabled = false;
                                            ddlstatus.SelectedIndex = 1;
                                            btnProcess.Visible = false;
                                            BtnClaimSubmit.Visible = true;
                                            TR_PayerProcess.Visible = true;
                                            tr_remarks.Visible = true;
                                            //TR_ApproverHead.Visible = true;
                                            if (isvalREnable)
                                            {
                                                BtnClaimSubmit.Visible = true;
                                            }
                                            else
                                            {
                                                BtnClaimSubmit.Visible = false;
                                            }
                                        }
                                        BtnClaimSubmit.Text = "Validate";
                                        TR_BalanceSumAssured.Visible = false;
                                        TR_BalanceSumAssured1.Visible = false;
                                        //if (isvalREnable)
                                        //{
                                        //    BtnClaimSubmit.Visible = true;
                                        //}
                                        //else
                                        //{
                                        //    BtnClaimSubmit.Visible = false;
                                        //}
                                    }
                                    else if (userrole.ToLower().Contains("approver") || userrole.ToLower().Contains("finance"))
                                    {
                                        //btnSaveYes.Attributes.Add("onclick", "javascript:return ValidatorField('Process Claim');");
                                        //BtnClaimSubmit.Attributes.Add("onclick", "javascript:return FinalValidationApprover();");
                                        displayClaimInfo(DP_refno);
                                        lblCurrentStatus.Visible = true;
                                        strPayerDetailsHead = strPayerDetailsHead + "Approver Details";
                                        lblPayerStatus.Text = "Approver Status";
                                        td_CHDifference1.InnerHtml = "";
                                        lblPayerProcessRemarks.Text = "Approver Remarks";
                                        TR_Validator.Visible = true;
                                        lblApproverHead.Text = "Calim-Validator Details";
                                        TR_ApproverHead.Visible = true;
                                        TR_BalanceSumAssured.Visible = false;
                                        TR_BalanceSumAssured1.Visible = false;
                                        //if (Request.QueryString["HID"] != null)
                                        //{
                                            if (lblCurrentStatus.Text.Equals("APPROVED"))
                                            {
                                                lblTotCalimedAmt.Visible = true;
                                                ddlstatus.Visible = false;
                                                btnProcess.Visible = false;
                                                BtnClaimSubmit.Visible = false;

                                            }
                                            else if (lblCurrentStatus.Text.Contains("NEED MORE INFO") || lblCurrentStatus.Text.Equals("DENIED"))
                                            {
                                                btnProcess.Visible = false;
                                                BtnClaimSubmit.Visible = false;
                                                ddlstatus.Visible = false;
                                                lblCurrentStatus.Visible = true;
                                            }
                                            else
                                            {
                                                GetStatus();
                                                txtTotCalimedAmt.Visible = true;
                                                btnProcess.Visible = false;
                                            }
                                        //}
                                        BtnClaimSubmit.Text = "Process Claim";
                                        
                                        if (isvalREnable)
                                        {
                                            TR_ApproverHead.Visible = true;
                                            TR_Validator.Visible = true;
                                            if (lblCurrentStatus.Text.Contains("PRE-VALIDATED"))
                                            {
                                                BtnClaimSubmit.Visible = true;
                                            }
                                            else
                                            {
                                                BtnClaimSubmit.Visible = false;
                                            }
                                        }
                                        else
                                        {
                                            TR_ApproverHead.Visible = false;
                                            TR_Validator.Visible = false;
                                        }
                                    }
                                    else if (userrole.ToLower().Contains("cmo"))
                                    {
                                        //btnSaveYes.Attributes.Add("onclick", "javascript:return ValidatorField('Process Claim');");
                                        //BtnClaimSubmit.Attributes.Add("onclick", "javascript:return FinalValidationApprover();");
                                        btnProcess.Visible = false;
                                        //display(refno, HID);
                                        displayClaimInfo(DP_refno);
                                        lblCurrentStatus.Visible = true;
                                        GetStatus();
                                        strPayerDetailsHead = strPayerDetailsHead + "CMO Details";
                                        lblPayerStatus.Text = "CMO Status";
                                        td_CHDifference1.InnerHtml = "CMO Difference Amount";
                                        lblPayerProcessRemarks.Text = "CMO Remarks";
                                        //------check validator role is enabled or not------------
                                        TR_Validator.Visible = true;
                                        //--------------------------------------------------------
                                        TR_Approver.Visible = true;
                                        TR_ApproverHead.Visible = true;
                                        lblTotCalimedAmt.Visible = true;
                                        TR_ApproverHead.Visible = true;
                                        TR_BalanceSumAssured.Visible = false;
                                        TR_BalanceSumAssured1.Visible = false;
                                        if (lblCurrentStatus.Text.Equals("APPROVED"))
                                        {
                                            btnProcess.Visible = false;
                                        }
                                        if (lblCurrentStatus.Text.Equals("APPROVED-CMO"))
                                        {
                                            ddlstatus.Visible = false;
                                            btnProcess.Visible = false;
                                            BtnClaimSubmit.Visible = false;
                                            TR_PayerProcess.Visible = true;
                                            Tr_claimno.Visible = false;
                                            Tr_LblHead.Visible = false;
                                            Tr_tot_ClmAmt.Visible = false;
                                            Tr_AppAmt1.Visible = false;
                                            Tr_status.Visible = false;
                                            tr_remarks.Visible = false;
                                        }
                                        if (lblCurrentStatus.Text.Equals("NEED MORE INFO-CMO"))
                                        {
                                            ddlstatus.Visible = false;
                                            btnProcess.Visible = false;
                                            BtnClaimSubmit.Visible = false;
                                            TR_PayerProcess.Visible = true;
                                            Tr_claimno.Visible = false;
                                            Tr_LblHead.Visible = false;
                                            Tr_tot_ClmAmt.Visible = false;
                                            Tr_AppAmt1.Visible = false;
                                            Tr_status.Visible = false;
                                            tr_remarks.Visible = false;
                                        }
                                        if (lblCurrentStatus.Text.Contains("SUBMITTED") || lblCurrentStatus.Text.Contains("INFO SUBMITTED") || lblCurrentStatus.Text.Contains("RECONSIDER") || lblCurrentStatus.Text.Contains("PRE-VALIDATED"))
                                        {
                                            BtnClaimSubmit.Visible = false;
                                        }
                                        if (lblCurrentStatus.Text.Equals("NEED MORE INFO") || lblCurrentStatus.Text.Equals("APPROVED"))
                                        {
                                            BtnClaimSubmit.Visible = true;
                                        }
                                        BtnClaimSubmit.Text = "Process Claim";
                                        TR_PackageBuffer.Visible = true;
                                        TR72.Visible = true;
                                        if(isvalREnable)
                                        {
                                            Tr_ClaimVal.Visible =true;
                                            Tr_ClaimVal2.Visible = true;
                                        }
                                        else
                                        {
                                            Tr_ClaimVal.Visible = false;
                                            Tr_ClaimVal2.Visible = false;
                                        }
                                    }
                                    else if (userrole.ToLower().Contains("head"))
                                    {
                                        //btnSaveYes.Attributes.Add("onclick", "javascript:return ValidatorField('Process Claim');");
                                        //BtnClaimSubmit.Attributes.Add("onclick", "javascript:return FinalValidationApprover();");
                                        //display(refno, HID);
                                        displayClaimInfo(DP_refno);
                                        GetPreauthValidationFlag(DP_refno);
                                        lblCurrentStatus.Visible = true;
                                        GetStatus();                                   
                                        strPayerDetailsHead = strPayerDetailsHead + "Claims Head Details";
                                        lblPayerStatus.Text = "Claims Head Status";
                                        td_CHDifference1.InnerHtml = "Claims Head Difference Amount";
                                        lblPayerProcessRemarks.Text = "Claims Head Remarks";
                                        //------check validator role is enabled or not------------
                                        TR_Validator.Visible = true;
                                        //--------------------------------------------------------
                                        TR_Approver.Visible = true;
                                        TR_ApproverHead.Visible = true;
                                        lblTotCalimedAmt.Visible = true;
                                        TR_ApproverHead.Visible = true;
                                        btnProcess.Visible = false;
                                        if (lblCurrentStatus.Text.Equals("APPROVED"))
                                        {
                                            txtProviderRemarks.Text =string.Empty;
                                           
                                        }
                                        if (lblCurrentStatus.Text.Equals("APPROVED-CMO") || lblCurrentStatus.Text.Equals("NEED MORE INFO-CMO") || lblCurrentStatus.Text.Equals("DENIED-CMO"))
                                        {
                                            btnProcess.Visible = false;
                                        }
                                        if (lblCurrentStatus.Text.Equals("NEED MORE INFO-CLAIMS HEAD") || lblCurrentStatus.Text.Equals("APPROVED-CLAIMS HEAD") || lblCurrentStatus.Text.Equals("DENIED-CLAIMS HEAD")||lblCurrentStatus.Text.Contains("SUBMITTED") || lblCurrentStatus.Text.Contains("INFO SUBMITTED") || lblCurrentStatus.Text.Contains("RECONSIDER") || lblCurrentStatus.Text.Contains("PRE-VALIDATED"))
                                        {
                                            ddlstatus.Visible = false;
                                            btnProcess.Visible = false;
                                            BtnClaimSubmit.Visible = false;
                                        }
                                        if (lblCurrentStatus.Text.Equals("APPROVED-CLAIMS HEAD") || lblCurrentStatus.Text.Equals("NEED MORE INFO-CLAIMS HEAD") || lblCurrentStatus.Text.Equals("DENIED-CLAIMS HEAD"))
                                        {
                                            TR_PayerProcess.Visible = true;
                                            Tr_LblHead.Visible = false;
                                            Tr_claimno.Visible = false;
                                            Tr_tot_ClmAmt.Visible = false;
                                            Tr_AppAmt1.Visible = false;
                                            Tr_status.Visible = false;
                                            tr_remarks.Visible = false;
                                        }

                                        BtnClaimSubmit.Text = "Process Claim";

                                        if (isvalREnable)
                                        {
                                            Tr_ClaimVal.Visible = true;
                                            Tr_ClaimVal2.Visible = true;
                                        }
                                        else
                                        {
                                            Tr_ClaimVal.Visible = false;
                                            Tr_ClaimVal2.Visible = false;
                                        }

                                        //if (lblCmchisType.Text.ToUpper().Equals("NON CMCHIS"))
                                        //{
                                        //    BtnClaimSubmit.Visible = false;
                                        //}
                                    }
                                    else if (userrole.ToLower().Contains("viewer"))
                                    {
                                        displayClaimInfo(DP_refno);
                                        preDocument.Visible = true;
                                        claimDocument.Visible = true;
                                        TR_PayerProcess.Visible = false;
                                        btnProcess.Visible = false;
                                        BtnClaimSubmit.Visible = false;
                                        btnUnlock.Visible = false;
                                        if (isvalREnable)
                                        {
                                            TR_Validator.Visible = true;
                                        }
                                        else
                                        {
                                            Tr_ClaimVal.Visible = false;
                                            Tr_ClaimVal2.Visible = false;
                                        }
                                        TR_PayerProcess.Visible = true;
                                        Tr_LblHead.Visible = false;
                                        Tr_claimno.Visible = false;
                                        Tr_tot_ClmAmt.Visible = false;
                                        Tr_AppAmt1.Visible = false;
                                        Tr_status.Visible = false;
                                        tr_remarks.Visible = false;
                                        TR_PackageBuffer.Visible = true;
                                        TR72.Visible = true;
                                    }
                                    lblPayerProcessTdHD.Text = strPayerDetailsHead;
                                    TR_HistoryHd.Visible = true;
                                    TR_HistoryGrid.Visible = true;

                                    // lock functionality from here
                                    if (!userrole.Contains("Viewer"))
                                    {
                                        objPreauthClaimsBAL = new PreauthClaimsBAL();
                                        double lockval = 0;
                                        string cachkey = entitycode + "PrauthClaimLock";
                                        if (Cache[cachkey] == null)
                                        {
                                            objPreauthClaimsBAL.PreauthClaimLockCache(entitycode);
                                        }
                                        gdt = (DataTable)Cache[cachkey];
                                        if (gdt.Rows.Count > 0)
                                        {
                                            lockval = Convert.ToDouble(gdt.Rows[0].ItemArray.GetValue(1));
                                        }
                                        cachkey = "CLAIM" + DP_refno + userrole;
                                        string userID = Convert.ToString(Session["userid"]);
                                        if (Cache[cachkey] == null)
                                        {
                                            Cache.Insert(cachkey, userID, null, DateTime.Now.AddMinutes(lockval), TimeSpan.Zero);
                                            btnUnlock.Visible = true;
                                        }
                                        else
                                        {
                                            string lockedby = Convert.ToString(Cache[cachkey]);
                                            if (lockedby != userID)
                                            {
                                                btnProcess.Visible = false;
                                                BtnClaimSubmit.Visible = false;
                                                BtnReRequest.Visible = false;
                                                LblLockedBy.Text = "Locked By: " + lockedby;
                                            }
                                            else
                                            {
                                                btnUnlock.Visible = true;
                                            }
                                        }
                                    }
                                    lblCurrentStatus.Visible = false;             
                                    // lock till here

                                }
                                else if (entitytype.Equals("D") || entitytype.Equals("H"))
                                {
                                    Tr_dcname.Visible = false;
                                    intmsg.Visible = false;
                                    if (userrole.ToLower().Contains("preauth"))
                                    {
                                        displayClaimInfo(DP_refno);
                                        lblCurrentStatus.Visible = true;
                                        TR_HistoryGrid.Visible = true;
                                        if (lblCurrentStatus.Text.Equals("UNSUBMITTED"))
                                        {
                                            btnProcess.Visible = true;
                                            BtnClaimSubmit.Visible = false;
                                            TR_DcDocs.Visible = true;
                                            TR_PayerProcess.Visible = false;
                                            BtnReRequest.Visible = false;
                                            //Added by Nithya on 5/10/2015 - process button validation
                                            if (lblStatus.Text.ToUpper() == "APPROVED" || lblStatus.Text.ToUpper() == "ENHANCED" || lblStatus.Text.ToUpper() == "ENHANCE-DENIED")
                                            {
                                                btnProcess.Visible = true;                                               
                                            }
                                            else
                                            {
                                                btnProcess.Visible = false;
                                            }
                                        }
                                        else if (lblCurrentStatus.Text.Contains("APPROVED"))
                                        {
                                            lblPayerProcessRemarks.Text = "Approver Remarks";
                                            TR_Validator.Visible = true;
                                            TR_ApproverHead.Visible = true;
                                            ddlstatus.Visible = false;
                                            BtnClaimSubmit.Visible = false;
                                            btnProcess.Visible = false;
                                            //BtnReRequest.Visible = true;
                                        }
                                        else if (lblCurrentStatus.Text.Contains("NEED MORE INFO") || lblCurrentStatus.Text.Contains("DENIED") || lblCurrentStatus.Text.Contains("NEED MORE INFO-CMO") || lblCurrentStatus.Text.Contains("DENIED-CMO") || lblCurrentStatus.Text.Contains("NEED MORE INFO-CLAIMS HEAD") || lblCurrentStatus.Text.Contains("DENIED-CLAIMS HEAD"))
                                        {
                                            lblPayerProcessRemarks.Text = "Approver Remarks";
                                            ddlstatus.Visible = false;
                                            BtnClaimSubmit.Visible = false;
                                            btnProcess.Visible = false;
                                            BtnReRequest.Visible = true;
                                            TR_TreatmentCost.Visible = true;
                                        }
                                        else
                                        {
                                            TR_DcDocs.Visible = false;
                                            trUploadfilesgrid.Visible = true;
                                            TR_HistoryGrid.Visible = true;
                                            //TR_PayerProcess.Visible = false;
                                            BtnClaimSubmit.Visible = false;
                                            btnProcess.Visible = false;
                                            txtProviderRemarks.Enabled = false;
                                        }
                                        lblCurrentStatus.Visible = false;
                                    }
                                    else if (userrole.Equals("OP PayerCoordinator"))
                                    {
                                        displayClaimInfo(DP_refno);
                                        TR_HistoryGrid.Visible = true;
                                        btnProcess.Visible = false;
                                        BtnClaimSubmit.Visible = false;
                                        BtnReRequest.Visible = false;
                                    }
                                }
                            }
                            triggerValidation("pageload"); //Added by Nithya on 29/05/2017
                        }
                        /*-------------------Claims Head Lock (CMCHISTN)----------------------------*/
                        string ID = "";
                        string locked = "";
                        objPreAuthBAL = new PreAuthBAL();
                        DataTable dtref = new DataTable();
                        dtref = objPreAuthBAL.RefNoExists(QueryStringModule.DecryptParam("refno", Request.QueryString["refno"].ToString()));
                        if (dtref.Rows.Count > 0)
                        {
                            ID = dtref.Rows[0]["REFNO"].ToString();
                            locked = dtref.Rows[0]["LOCKEDBY"].ToString();
                        }
                        if (ID.Length > 3)
                        {
                            btnCaseWithHeld.Visible = true;
                            btnProcess.Visible = false;
                            BtnClaimSubmit.Visible = false;
                            BtnReRequest.Visible = false;
                            LblLockedBy.Text = "Case Withheld by " + locked;
                        }
                        string CaseRefno = "";
                        DataTable dtCaseHist = new DataTable();
                        dtCaseHist = objPreAuthBAL.CaseWithHeldExists(QueryStringModule.DecryptParam("refno", Request.QueryString["refno"].ToString()));
                        if (dtCaseHist.Rows.Count > 0)
                        {
                            CaseRefno = dtCaseHist.Rows[0]["REFNO"].ToString();
                        }
                        if (CaseRefno.Length > 3)
                        {
                            btnCaseWithHeld.Visible = true;
                        }
                        /*-------------------Claims Head Lock (CMCHISTN)----------------------------*/

                        if (userrole.ToLower().Equals("op payercoordinator") || userrole.ToLower().Equals("op preauthorizer"))
                        {
                            HistoryGridView.Columns[7].Visible = false;
                        }
                    }

                    freezeButtons(DP_refno); //Added by Nithya on 19/5/2015 - Freeze Buttons
                    //triggerValidation("pageload"); //Added by Nithya on 29/05/2017
                }
            }
        }
    }

    private void triggerValidation(string triggerType)
    {
        string refno = txtClaimNo.Text.ToString();
        try
        {
            if (Session["userrole"] == null)
            {
                Response.Redirect(logoutUrlSession);
            }
            else
            {
                string DP_refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;

                if (!String.IsNullOrEmpty(DP_refno))
                {
                    string userrole = Session["userrole"].ToString();
                    string entitycode = Session["entitycode"].ToString();                    
                    string package = ViewState["PACKAGE_PRO"].ToString();
                    string urn = lblURN.Text.Trim();
                    string rationcard = lblRationCardNo.Text.Trim();
                    string hospCode = ViewState["DCCODE"].ToString();

                    string triggerMsg = string.Empty;
                    triggerMsg = new PreAuthBAL().Trigger_Validation(triggerType, "dc-claims", userrole, entitycode, refno, package, urn, rationcard, hospCode);

                    if (!String.IsNullOrEmpty(triggerMsg))
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + triggerMsg + "');", true);
                    }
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
                        BtnClaimSubmit.Visible = false;
                        BtnReRequest.Visible = false;
                        return;
                    }
                }
            }
        }
    }

    protected void BtnSaveYes_Click(object sender, EventArgs e)
    {
        try
        {
            string userrole = Convert.ToString(Session["userrole"]).Trim();
            if (userrole.ToLower().Contains("preauth"))
            {
                saveData();
            }
            else
            {
                saveDataByCH();
            }
            /*else if (userrole.ToLower().Contains("Claims Head"))
            {
                saveDataByCH();
            }
            else if (userrole.ToLower().Contains("cmo"))
            {
                saveDataByCH();
            }
            else if (userrole.Contains("Claims Validator"))
            {
                saveDataByCH();
            }*/
        }
		catch (ThreadAbortException ex)
        {
        }   
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnSaveYes_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnSaveYes_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    protected void BtnSaveNo_Click(object sender, EventArgs e)
    {
        try
        {
            //Response.Redirect("~/OP_PPN/OP_ClaimInbox.aspx");
            string userrole = Convert.ToString(Session["userRole"]);
            if (userrole.ToLower().Contains("rtpcr"))
            {
                Response.Redirect("~/OP_PPN/OP_ClaimInbox_RTPCR.aspx");
            }
            else
            {
                Response.Redirect("~/OP_PPN/OP_ClaimInbox.aspx");
            }
        }
		catch (ThreadAbortException ex)
        {
        } 
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnSaveNo_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnSaveNo_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    protected void btnProcess_CLick(object sender, EventArgs e)
    {
        bool isEnrolment = false;
        if (hidEnrolmentType.Value.ToString() == "0" || hidEnrolmentType.Value.ToString() == "6")
        {
            isEnrolment = true;
            ModalPopupSave.Show();
        }

        if (isEnrolment == false)
            saveData();
    }

    protected bool FinalValidationDMO()
    {
        objHelperBAL = new HelperBAL();
        string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();

        //Added by karthi on 28/04/2014 - upload  files
        FileUpload[] fileControls = { File1, File2, File3 };
        string chkname = "";
        if (fileControls[0].PostedFile.FileName == "" && fileControls[1].PostedFile.FileName == "" && fileControls[2].PostedFile.FileName == "")
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Upload File(s) !!!');", true);
            return false;
        }
        for (int i = 0; i < 3; i++)
        {
            if (fileControls[i].PostedFile != null)
            {
                chkname = System.IO.Path.GetFileName(fileControls[i].PostedFile.FileName);
                if (chkname != "")
                {
                    //added by Karthick on 18-05-2015 - file upload validation same file name
                    for (int k = 0; k < 3; k++)
                    {
                        if (i != k && fileControls[k].PostedFile != null)
                        {
                            if (fileControls[i].PostedFile.FileName.ToLower().Equals(fileControls[k].PostedFile.FileName.ToLower()))
                            {
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The fileName contains dupliacte... !!!');", true);
                                return false;
                            }
                        }
                    }
                    if (fileControls[i].PostedFile.FileName.Length > upload_filelength)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The fileName " + fileControls[i].PostedFile.FileName + " length should be less than or equal to " + upload_filelength + ". Please rename and upload... !!!');", true);
                        return false;
                    }
                    if ((fileControls[i].PostedFile.ContentLength > 0) && (fileControls[i].PostedFile.ContentLength < UploadFileMaxSize))
                    {
                        string fileExt = System.IO.Path.GetExtension(fileControls[i].PostedFile.FileName);
                        if (objUnZipFile.CheckFileExtension(fileControls[i]) == false)
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Only pdf, jpeg, and jpg File Format is Allowed. Please check file " + fileControls[i].PostedFile.FileName + ".');", true);
                            return false;
                        }
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('File cannot be uploaded...Size should be less than " + Uploadinmb + " MB !!');", true);
                        return false;
                    }
                }
            }
        }
        //END

        //Added by karthi on 30/10/2015 - video  files
        FileUpload[] VideofileControls = { File4 };
        string vdchkname = "";
        for (int i = 0; i < 1; i++)
        {
            if (VideofileControls[i].PostedFile != null)
            {
                vdchkname = System.IO.Path.GetFileName(VideofileControls[i].PostedFile.FileName);
                if (vdchkname != "")
                {
                    if ((VideofileControls[i].PostedFile.ContentLength > 0) && (VideofileControls[i].PostedFile.ContentLength < VideoUploadFileMaxSize))
                    {
                        //string fileExt = System.IO.Path.GetExtension(VideofileControls[i].PostedFile.FileName);
                        if (objUnZipFile.CheckVideoExtension(VideofileControls[i]) == false)
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Upload Video File. Only avi, flv, wmv, mp4, mkv, mpg and 3gp File Format is Allowed. Please check file " + VideofileControls[i].PostedFile.FileName + ".');", true);
                            return false;
                        }
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('File cannot be uploaded...Size should be less than " + VidUploadinmb + " MB !!');", true);
                        return false;
                    }
                    if (VideofileControls[i].PostedFile.FileName.Length > upload_filelength)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The fileName " + VideofileControls[i].PostedFile.FileName + " length should be less than or equal to " + upload_filelength + ". Please rename and upload... !!!');", true);
                        return false;
                    }
                }
            }

        }


        if (txtTreatmentCost.Text.Length < 1)
        {
            lblmsg.Text = "Please Enter Claim Request Amount/Bill Amount.";
            return false;
        }
        if (IsNumeric(txtTreatmentCost.Text.Trim()) == false && txtTreatmentCost.Text.Length > 0)
        {
            lblmsg.Text = "Please Enter Claim Request Amount/Bill Amount in Numbers.";
            return false;
        }
        if (txtFromDate.Value.Length == 0)
        {
            lblmsg.Text = "Please Enter Admission Date.";
            return false;
        }
        if (txtFromDate.Value.Length > 0)
        {
            string format = "dd/MM/yyyy";
            DateTime aDate;
            string addate = txtFromDate.Value.Trim();
            if (DateTime.TryParseExact(addate, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out aDate))
            {
                if (lbladate.Text.Length > 0)
                {
                    DateTime preauth_aDate;
                    if (DateTime.TryParseExact(lbladate.Text, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out preauth_aDate))
                    {                      
                    }

                    if (aDate < preauth_aDate)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Claims Admission Date cannot be lesser than the Preauth Admission Date !!!');", true);
                        return false;
                    }
                }
            }
            else
            {
                lblmsg.Text = "Admission Date format is wrong !!!";
                return false;
            }
        }

        TextBox[] spRemarks = new TextBox[] { txtFileRemark1, txtFileRemark1, txtFileRemark1, txtFileRemark1, txtProviderRemarks };
        string[] spRemarksText = new string[] { "Upload Files Remarks1", "Upload Files Remarks2", "Upload Files Remarks3", "Upload Video Files Remarks", "Provider Remarks" };
        for (int i = 0; i < spRemarks.Length; i++)
        {
            if (spRemarks[i].Text.Trim().Length > 0)
            {
                if (!objHelperBAL.checkSpecialChar(spRemarks[i].Text.Trim()))
                {
                    lblmsg.Text = specialCharError + " in " + spRemarksText[i] + ".";
                    return false;
                }
            }
        }

        return true;
    }

    protected void saveData()
    {
        string pmjayDateFormat = "yyyy-MM-dd HH:mm:ss";
        string trnDate = DateTime.Now.ToString(pmjayDateFormat);
        string tpaCode = ViewState["TPACODE"] != null ? ViewState["TPACODE"].ToString() : string.Empty;
        string[] strFile = new string[4];
        string provoiderRemarks = "";
        OPClaimsBrowserBO = new OP_ClaimsBrowserBO();
        objClaimBAL = new OPClaimsBAL();
        //refno = Request.QueryString["refno"].ToString();
        string DP_refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
        string status = "";
        string entitytype = Convert.ToString(Session["entitytype"]);
         string[] Pkg=new string[2]; 
        string userid = Convert.ToString(Session["userid"].ToString());
        try
        {
            
            if(FinalValidationDMO())
            {
                Pkg=lblPackageRate.Text.ToString().Split(':');
                if (Pkg != null)
                {
                    OPClaimsBrowserBO.PROCEDURECODE = Pkg[0].ToString().Trim();
                    OPClaimsBrowserBO.PROCEDUREDESC = Pkg[1].ToString().Trim();
                }
                strFile = UploadFiles(DP_refno);
                if (strFile != null)
                {
                    //if (strFile[0] != null)
                    //{
                    //    OPClaimsBrowserBO.FILE3 = strFile[0].ToString();
                    //}
                    //if (strFile[2] != null)
                    //{
                    //    OPClaimsBrowserBO.FILE4 = strFile[2].ToString();
                    //}
                    //if (txtFileRemark1.Text.Trim().Length > 3)
                    //{
                    //    OPClaimsBrowserBO.REMARKS3 = strFile[1].ToString();
                    //}
                    //if (txtFileRemark2.Text.Trim().Length > 3)
                    //{
                    //    OPClaimsBrowserBO.REMARKS4 = strFile[3].ToString();
                    //}
                    //    OPClaimsBrowserBO.REMARKS3 = strFile[1].ToString();
                    if (Convert.ToString(strFile[0]) != null)
                        OPClaimsBrowserBO.FILE3 = strFile[0].ToString();

                    if (Convert.ToString(strFile[1]) != null)
                        OPClaimsBrowserBO.FILE4 = strFile[1].ToString();

                    if (Convert.ToString(strFile[2]) != null)
                        OPClaimsBrowserBO.FILE5 = strFile[2].ToString();

                    if (Convert.ToString(strFile[3]) != null)
                        OPClaimsBrowserBO.FILE6 = strFile[3].ToString();

                    OPClaimsBrowserBO.REMARKS3 = txtFileRemark1.Text.Trim();
                    OPClaimsBrowserBO.REMARKS4 = txtFileRemark2.Text.Trim();
                    OPClaimsBrowserBO.REMARKS5 = txtFileRemark3.Text.Trim();
                    OPClaimsBrowserBO.REMARKS6 = txtFileRemark4.Text.Trim();
                }
                provoiderRemarks = txtProviderRemarks.Text.Trim();
                status = lblStatus.Text.Trim();
                string adate = txtFromDate.Value;
                string CliamBillAmount = txtTreatmentCost.Text;
                //string treatmentcostwords=txtTreatmentcostinwords.Value;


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
                    PmJayTranBO.stateTrnId = DP_refno;
                    PmJayTranBO.hospitalId = Convert.ToString(Session["entitycode"]);
                    PmJayTranBO.nhpmBeneficiaryId = lblURN.Text.Trim();
                    PmJayTranBO.nhpmBeneficiarySrcId = lblRationCardNo.Text.Trim();
                    PmJayTranBO.nhpmSchemeRenewalId = lblURN.Text.Trim();
                    PmJayTranBO.nhpmBeneficiaryFamilyId = lblURN.Text.Trim();
                    PmJayTranBO.nhpmPatientName = lblpname.Text.Trim();
                    PmJayTranBO.nhpmPatientAge = lblage.Text.Trim().Length > 0 ? lblage.Text.Trim() : "0";
                    PmJayTranBO.nhpmPatientGender = lblsex.Text.Trim().Length > 0 ? lblsex.Text.Trim() : string.Empty;
                    PmJayTranBO.nhpmDiagnosisCode = string.Empty;
                    PmJayTranBO.nhpmDiagnosisName = string.Empty;

                    string format = "dd/MM/yyyy";
                    DateTime admDate;
                    string admdate = txtFromDate.Value;
                    if (DateTime.TryParseExact(admdate, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out admDate))
                    {
                    }
                    PmJayTranBO.admissionDate = admDate.ToString(pmjayDateFormat);
                    PmJayTranBO.treatmentDate = admDate.ToString(pmjayDateFormat);
                    PmJayTranBO.dischargeDate = admDate.ToString(pmjayDateFormat);

                    PmJayTranBO.treatingDoctorRegNo = ViewState["treatingDoctorRegNo"] != null ? ViewState["treatingDoctorRegNo"].ToString() : string.Empty;
                    PmJayTranBO.treatingDoctorName = ViewState["treatingDoctorName"] != null ? ViewState["treatingDoctorName"].ToString() : string.Empty;
                    PmJayTranBO.treatingDoctorQualification = string.Empty;
                    PmJayTranBO.trnAmount = CliamBillAmount;
                    PmJayTranBO.trnStatus = ObjPmJayBAL.getPmJayTransactionStatus("CLAIMS", "SUBMITTED");
                    PmJayTranBO.trnEventDate = trnDate;
                    PmJayTranBO.trnDetails = "no";
                    PmJayTranBO.aadharVerifiedYN = String.IsNullOrEmpty(hidAadhaarSeeding.Value.ToString().Trim()) ? "N" : hidAadhaarSeeding.Value.ToString().Trim();
                    PmJayTranBO.enhancementFlag = "N";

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

                    PmJayTranBO.tpaCode = ViewState["TPACODE"] != null ? ViewState["TPACODE"].ToString() : string.Empty;
                    PmJayTranBO.userId = Convert.ToString(Session["userid"]);
                    PmJayTranBO.cmchistnStatus = "SUBMITTED";

                    jsonPmjay = ObjPmJayBAL.getTransactionJson(PmJayTranBO);
                }
                #endregion
                

                DataTable getDT = new DataTable();
                getDT = objClaimBAL.GetTPADetails(DP_refno);
                if (getDT.Rows.Count > 0)
                {
                    DataRow odrtpa = getDT.Rows[0];
                    if (odrtpa["CLAIMSTATUS"].ToString().ToUpper() == "UNSUBMITTED")
                    {
                        string pmjay_reff_no = objClaimBAL.SaveClaimSubmissionDetails(DP_refno, OPClaimsBrowserBO, provoiderRemarks, status, adate, CliamBillAmount, userid, tpaCode, trnDate, PmJayTranBO, jsonPmjay);
                        if (pmjay_reff_no.Length > 0)
                        {
                            ObjPmJayBAL.testTransactionService("CLAIMS_DC", PmJayTranBO, pmjay_reff_no);
                        }
                        Session["msg"] = "Request for  " + lblpname.Text + " is Submitted to " + lbltpa.Text + "";
                        //Response.Redirect("../OP_PPN/OP_ClaimInbox.aspx");
                        string userrole = Convert.ToString(Session["userRole"]);
                        if (userrole.ToLower().Contains("rtpcr"))
                        {
                            Response.Redirect("../OP_PPN/OP_ClaimInbox_RTPCR.aspx");
                        }
                        else
                        {
                            Response.Redirect("../OP_PPN/OP_ClaimInbox.aspx");
                        }
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Request has already been processed');", true);
                    }
                }
 
            }
        }
		catch (ThreadAbortException ex)
        {
        } 
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("saveData ->  " + DP_refno + "-" + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("saveData ->  " + DP_refno + "-" + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    protected void BtnClaimSubmit_CLick(object sender, EventArgs e)
    {
        bool isEnrolment = false;
        if (hidEnrolmentType.Value.ToString() == "0" || hidEnrolmentType.Value.ToString() == "6")
        {
            isEnrolment = true;
            ModalPopupSave.Show();
        }

        if (isEnrolment == false)
            saveDataByCH();
    }

    protected void saveDataByCH()
    {
        string userrole = Convert.ToString(Session["userrole"]).Trim();
        bool flag = false;
        try
        {
            if (FinalValidation())
            {
              InsertValidatorRes();               
            }           
        }
		catch (ThreadAbortException ex)
        {
        } 
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("saveDataByCH ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("saveDataByCH ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {
           
        }
    }

    protected void HistoryGridView_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            try
            {

                HyperLink hyper = (HyperLink)e.Row.Cells[0].Controls[0];
                string url = hyper.NavigateUrl.ToString();
                hyper.NavigateUrl = QueryStringModule.Encrypt(url);

                //if (e.Row.Cells[4].Text!="APPROVED")
                if (e.Row.Cells[2].Text.Contains("APPROVED"))
                {
                    string[] appamount = e.Row.Cells[6].Text.Split('.');
                    e.Row.Cells[6].Text = appamount[0].ToString();
                }
                else
                {
                    e.Row.Cells[6].Text = "0";
                }

            }
			catch (ThreadAbortException ex)
			{
			} 
            catch (HttpException ex)
            {
                //Added by Karthick Hiding error log from user on 16/03/2016
                lblmsg.Text = Err_Text;
                appErr.Err_Log_Write("HistoryGridView_RowDataBound ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
            }
            catch (Exception ex)
            {
                //Added by Karthick Hiding error log from user on 16/03/2016
                lblmsg.Text = Err_Text;
                appErr.Err_Log_Write("HistoryGridView_RowDataBound ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
            }
        }
    }

    protected void BtnReRequest_CLick(object sender, EventArgs e)
    {
        try
        {
            if (Request.QueryString["refno"].ToString() != null)
            {
                string DP_refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
                string encUrl = QueryStringModule.Encrypt("~/OP_CGHS/OP_ClaimReRequest.aspx?refno=" + DP_refno);
                Response.Redirect(encUrl);
            }
        }
		catch (ThreadAbortException ex)
        {
        } 
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnReRequest_CLick ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnReRequest_CLick ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }

    }

    protected void txtappamount_TextChanged(object sender, EventArgs e)
    {
        Int64 AppAmtHist = 0;
        Int64 appamount = 0;
        try
        {
            if (txtappamount.Text.Length > 1)
            {
                double Num;
                bool isNum = double.TryParse(txtappamount.Text.Trim(), out Num);

                if (isNum)
                {
                    appamount = Convert.ToInt64(txtappamount.Text);
                    if (lblAppAmtHist.Text.Length > 1)
                    {
                        string[] str = lblAppAmtHist.Text.Split('.');

                        AppAmtHist = Convert.ToInt64(str[0].ToString());

                        LblCHDifference.Visible = true;
                        LblCHDifference.Text = Convert.ToString(appamount - AppAmtHist);
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter Approved Amount In Numbers Only !!');", true);
                }
            }
        }
		catch (ThreadAbortException ex)
        {
        } 
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("txtappamount_TextChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("txtappamount_TextChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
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
            lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("GridViewShowUploadedFiles_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("GridViewShowUploadedFiles_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    protected void Download_Click()
    {
        try
        {
            byte[] returnFile = fBAL.downloadFiles("OPCLAIMS", GridViewShowUploadedFiles.SelectedRow.Cells[0].Text);   //added by Karthick on 15-12-2014 - file upload download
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
                lblmsg.Text = "This file does not exist.";
            }
        }
		catch (ThreadAbortException ex)
        {
        } 
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("Download_Click ->  " + GridViewShowUploadedFiles.SelectedRow.Cells[0].Text + "-" + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("Download_Click ->  " + GridViewShowUploadedFiles.SelectedRow.Cells[0].Text + "-" + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    protected void LbDownloadAll_OnClick(object sender, EventArgs e)
    {
        objClaimBAL = new OPClaimsBAL();
        DataTable dt = null;
	string TempPath = ConfigurationManager.AppSettings["TempFolder"];
            string sessionID = Path.Combine(TempPath, Session.SessionID);
            //TempPath = Path.Combine(sessionID, refno);
            string DP_refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
            string folderName = DP_refno + "_" + DateTime.Now.ToString("MMddyyyyHHmmssfff");
            TempPath = Path.Combine(sessionID, folderName);
            if (!Directory.Exists(TempPath))
            {
                Directory.CreateDirectory(TempPath);
            }
        try
        {
            

            dt = new DataTable();
            //string[] fPath = new string[7];
            string[] fPath = new string[11];
            FileInfo filetotal, tempfile;
            string fext = "";
            bool flagcreate = false;
            bool isopen = true;
            string fixedpath = fBAL.getUploadPath("OPCLAIMS"); //added by Karthick on 15-12-2014 - file upload download
            //refno = Convert.ToString(Request.QueryString["refno"]);            
            string pdfFilePath = fixedpath + DP_refno + "_" + Lblprovider.Text.Trim() + ".pdf";
            string zipFilePath = fixedpath + DP_refno + "_" + Lblprovider.Text.Trim() + ".zip";
            // Modified by Karthi download / upload on  23-04-2014
            pdfFilePath = objUnZipFile.ReplaceSpecialCharacters(pdfFilePath);
            zipFilePath = objUnZipFile.ReplaceSpecialCharacters(zipFilePath);

            ////string[] Sp_char = new string[] { "&", " ", "'", "*", ",","/" };
            ////for (int i = 0; i < Sp_char.Length; i++)
            ////{
            ////    if (pdfFilePath.Contains(Sp_char[i]))
            ////    {
            ////        pdfFilePath = pdfFilePath.Replace(Sp_char[i], "_");
            ////    }
            ////    if (zipFilePath.Contains(Sp_char[i]))
            ////    {
            ////        zipFilePath = zipFilePath.Replace(Sp_char[i], "_");
            ////    }
            ////}

			if (File.Exists(zipFilePath))
            {
                File.Delete(zipFilePath);
            }

            dt = objClaimBAL.GetAllClaimsBrowserFile(DP_refno);

            //for (int i = 0; i <7; i++)
            for (int i = 1; i < 11; i++)
            {
                if (dt.Rows[0].ItemArray.GetValue(i) != DBNull.Value)
                {
                    if (Convert.ToString(dt.Rows[0].ItemArray.GetValue(i)).Length > 4)
                    {
                        string outFile = fBAL.downloadConsolidatedFiles("OPCLAIMS", Convert.ToString(dt.Rows[0].ItemArray.GetValue(i)), TempPath);   //added by Karthick on 15-12-2014 - file upload download
                        fPath[i] = !(string.IsNullOrEmpty(outFile)) ? outFile.ToString() : null;
                        if (outFile.ToString().Equals("FileServerDown"))
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The server is busy. Please download the file after sometime.');", true);
                            return;
                        }

                    }
                }
            }

            //Check for the newly uploaded files
            filetotal = new FileInfo(zipFilePath);
            if (filetotal.Exists)
            {
                //for (int i = 0; i < 7; i++)
                for (int i = 1; i < 11; i++)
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

                    for (int i = 1; i < 6; i++)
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


                        //for (int i = 0; i < 7; i++)
                        for (int i = 1; i < 11; i++)
                        {
                            if (fPath[i] != null)
                            {
                                //if (File.Exists(fPath[i]))
                                //{
                                    string filetotalext = fPath[i];

                                    //fname = (filetotal.FullName.Remove(0, fixedpath.Length + refno.Length));
                                    if (i < 6)
                                    {
                                        fname = (filetotalext.Remove(0, fixedpath.Length + DP_refno.Length - 1));
                                    }
                                    else
                                    {
                                        fname = (filetotalext.Remove(0, fixedpath.Length + DP_refno.Length));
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
		catch (ThreadAbortException ex)
        	{
        	} 
                catch (Exception ex)
                {
                    isopen = false;
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Consolidated PDF file cannot be generated... Please download individual files !!');", true);
                    appErr.Err_Log_Write("LbDownloadAll_OnClick ->  " + DP_refno + " - " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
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
                    //HttpContext.Current.ApplicationInstance.CompleteRequest();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Uploaded file(s) doesn\\'t exist !!');", true);
                }
            }
        }
		catch (ThreadAbortException ex)
        {
            //appErr.Err_Log_Write("LbDownloadAll_OnClick ->  " + DP_refno + " - " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        } 
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("LbDownloadAll_OnClick ->  " + DP_refno + " - " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("LbDownloadAll_OnClick ->  " + DP_refno + " - " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {
            //objOPClaimsBAL = null; 
            if (dt != null)
            {
                dt.Dispose();
            }
            if (Directory.Exists(TempPath))
            {
                Directory.Delete(TempPath, true);
            }
        }
    }

    protected void btnUnlock_Click(object sender, EventArgs e)
    {
        try
        {
            string userrole = Convert.ToString(Session["userRole"]);
            string DP_refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
            string cachkey = "CLAIM" + DP_refno + userrole;
            Cache.Remove(cachkey);
            Session["msg"] = "Claim for Ref No: " + DP_refno + " has been Unlocked !! ";
            //Response.Redirect("~/OP_PPN/OP_ClaimInbox.aspx");
            if (userrole.ToLower().Contains("rtpcr"))
            {
                Response.Redirect("~/OP_PPN/OP_ClaimInbox_RTPCR.aspx");
            }
            else
            {
                Response.Redirect("~/OP_PPN/OP_ClaimInbox.aspx");
            }
        }
		catch (ThreadAbortException ex)
        {
        } 
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("btnUnlock_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("btnUnlock_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }

    }
    #endregion

    #region PRIVATE METHODS
    public static bool IsNumeric(string checkvalue)
    {
        //foreach (char c in checkvalue)
        //{
        //    if (!char.IsDigit(c) && c != '.')
        //    {
        //        return false;
        //    }
        //}

        //return true;

        return System.Text.RegularExpressions.Regex.IsMatch(checkvalue, @"^[0-9]+$");
    }
    private bool FinalValidation()
    {
        objHelperBAL = new HelperBAL();
        string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();

        string userrole = Convert.ToString(Session["userrole"]);
        double result = 0;
        double preappamount = 0;
        double claimedamount = 0;

        //Added by Karthick on 14-05-2015 - DC Approved amount Validation
        Int32 status = Convert.ToInt32(ddlstatus.SelectedIndex);
        long resultchk;
        Int64 appamt_val=0, claimedAmt_val=0, rsa_val=0, trtcost_val=0;
        if (Int64.TryParse(txtappamount.Text.Trim(), out resultchk)) { appamt_val = Convert.ToInt64(txtappamount.Text); resultchk = 0; }
        if (Int64.TryParse(txtTreatmentCost.Text.Trim(), out resultchk)) { claimedAmt_val = Convert.ToInt64(txtTreatmentCost.Text); resultchk = 0; }
        if (Int64.TryParse(lblPkgBuffer.Text.Trim(), out resultchk)) { rsa_val = Convert.ToInt64(lblPkgBuffer.Text); resultchk = 0; }
        //if (Int64.TryParse(lblPreauthAppAmt.Text.Trim(), out resultchk)) { trtcost_val = Convert.ToInt64(lblPreauthAppAmt.Text); resultchk = 0; }
        double resultchk1 = 0; double trtcost_val1 = 0;
        if (Double.TryParse(lblPreauthAppAmt.Text.Trim(), out resultchk1)) { trtcost_val1 = Convert.ToDouble(lblPreauthAppAmt.Text); resultchk1 = 0; }

        double resultPkgRate = 0; double totPkgRate = 0;
        if (Double.TryParse(hidTotalPackageRate.Value.Trim(), out resultPkgRate)) { totPkgRate = Convert.ToDouble(hidTotalPackageRate.Value); resultPkgRate = 0; }
            
        //if (userrole.Contains("Claims Head") && lblCmchisType.Text.ToUpper().Equals("NON CMCHIS"))
        //{
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Not able to process NON CMCHIS cases.');", true);
        //    return false;
        //}

        if ((status == 2) || (status == 4) || (status == 15))
        {
            if (appamt_val > claimedAmt_val)
            {
                lblmsg.Text = "Approved Amount Cannot Exceed The Claim Requested Amount !!";
                return false;
            }
            if (appamt_val > rsa_val)
            {
                lblmsg.Text = "Approved Amount Cannot Exceed The Remaining Amount !!";
                return false;
            }
            if (appamt_val > trtcost_val1 && trtcost_val1 > 0 && hidPreauthValidation.Value.ToLower() == "yes")
            {
                lblmsg.Text = "Approved Amount Cannot Exceed The Preauth Requested Amount !!";
                return false;
            }
            if (appamt_val > totPkgRate)
            {
                lblmsg.Text = "Approved Amount Cannot Exceed The Total Package Rate !!";
                return false;
            }            
        }
        //END
        if (ViewState["NOMSG"].Equals("N"))
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please read the intenal message then try to submit..');", true);
            return false;
        }
        if (!userrole.Contains("Validator"))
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
                    bool boolChkFirstSubmit = false;
                    if (Session["userrole"].ToString().ToLower().Equals("approver"))
                    {
                        boolChkFirstSubmit = chkFirstSubmitTime_APVR.Checked;
                    }
                    else if (Session["userrole"].ToString().ToLower().Equals("cmo"))
                    {
                        boolChkFirstSubmit = chkFirstSubmitTime_CMO.Checked;
                    }
                    else if (Session["userrole"].ToString().Contains("Claims Head"))
                    {
                        boolChkFirstSubmit = chkFirstSubmitTime_CH.Checked;
                    }

                    if (boolChkFirstSubmit == false)
                    {
                        lblmsg.Text = "Total Approved Amount is exceeding the basic sum assured " + bsiPolicySum + " . Kindly verify the preauth first submission date.";
                        return false;
                    }
                }
            }
            ///////////////////

            if (ddlstatus.SelectedItem.Text.Equals("Select Status"))
            {
                lblmsg.Text = "Please Select Status!!";
                return false;
            }
            else if(ddlstatus.SelectedItem.Text.Equals("APPROVED"))
            {
                if (txtappamount.Text.Length < 1)
                {
                    lblmsg.Text = "Please Enter Amount!!";
                    return false;
                }
                else if (IsNumeric(txtappamount.Text.Trim()) == false && txtappamount.Text.Length > 0)
                {
                    lblmsg.Text = "Please Enter Approved Amount in Numbers !!";
                    return false;
                }
            }
            else if (ddlstatus.SelectedItem.Value.Equals("1") || ddlstatus.SelectedItem.Value.Equals("3") || ddlstatus.SelectedItem.Value.Equals("14"))
            {
                //if (lblPayerProcessRemarks.Text.Trim().Length < 3)
                if (TxtValidatorRemarks.Text.Trim().Length < 3)
                {
                    lblmsg.Text = "Please Enter Remarks!!";
                    return false;
                }
            }
            else if (ddlstatus.SelectedItem.Value.Equals("PRE-VALIDATED"))
            {
                if (TxtValidatorRemarks.Text.Trim().Length < 3)
                {
                    lblmsg.Text = "Please Enter Remarks!!";
                    return false;
                }
            }

            if (TxtValidatorRemarks.Text.Trim().Length > 0)
            {
                if (!objHelperBAL.checkSpecialChar(TxtValidatorRemarks.Text.Trim()))
                {
                    lblmsg.Text = specialCharError + " in Remarks.";
                    return false;
                }
            }

            ClaimsBAL objClaimBAL = new ClaimsBAL();
            if (userrole.Contains("Claims Head") && !objClaimBAL.isZoneGroupUser(Convert.ToString(Session["entitycode"]), lblPayerZone.Text.Trim(), Convert.ToString(Session["userid"])))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Zone Group User Affiliation is not done. Please check with IT Team.');", true);
                return false;
            }
        }
        else if (userrole.Contains("Validator"))
        {
            if (TxtValidatorRemarks.Text.Trim().Length < 3)
            {
                lblmsg.Text = "Please Enter Remarks!!";
                return false;
            }

            if (TxtValidatorRemarks.Text.Trim().Length > 0)
            {
                if (!objHelperBAL.checkSpecialChar(TxtValidatorRemarks.Text.Trim()))
                {
                    lblmsg.Text = specialCharError + " in Validation Remarks.";
                    return false;
                }
            }
        }
        else
        {
            return true;
        }
        return true;
    }

    private string[] UploadFiles(string refid)
    {
        //int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);
        FileUpload[] FileCtrl = new FileUpload[4] { File1, File2, File3, File4 };
        string SaveLocationDir = fBAL.getUploadPath("OPCLAIMS"); //added by Karthick on 15-12-2014 - file upload download 
        string[] filename = new string[4];
        string SaveLocation = "";
        string FileNameStr = "";
        string[] steFileArr = new string[4];
        try
        {
            for (int i = 0; i < 4; i++)
            {
                if (FileCtrl[i].HasFile)
                {
                    filename[i] = System.IO.Path.GetFileName(FileCtrl[i].PostedFile.FileName);
                    filename[i] = objUnZipFile.ReplaceSpecialCharacters(filename[i]);
                    filename[i] = refid + "_1_" + filename[i];
                    if ((FileCtrl[i].PostedFile.ContentLength > 0) && (FileCtrl[i].PostedFile.ContentLength < UploadFileMaxSize) && i != 3)
                    {
                        SaveLocation = SaveLocationDir + filename[i];
                        FileCtrl[i].PostedFile.SaveAs(SaveLocation);
                        steFileArr[i] = filename[i].ToString().Trim();
                        //if (i == 0)
                        //{
                        //    steFileArr[0] = filename[0].ToString().Trim();
                        //    steFileArr[1] = txtFileRemark1.Text.Trim();
                        //}
                        //else if (i == 1)
                        //{
                        //    steFileArr[2] = filename[1].ToString().Trim();
                        //    steFileArr[3] = txtFileRemark2.Text.Trim();
                        //}

                    }
                    else if (i == 3)
                    {
                        if ((FileCtrl[i].PostedFile.ContentLength > 0) && (FileCtrl[i].PostedFile.ContentLength < VideoUploadFileMaxSize))
                        {
                            SaveLocation = SaveLocationDir + filename[i];
                            FileCtrl[i].PostedFile.SaveAs(SaveLocation);
                            steFileArr[i] = filename[i].ToString().Trim();
                        }
                        else
                        {
                            filename[i] = "";
                            lblmsg.Text = " File " + FileCtrl[i].FileName + " At S.No. " + (i + 1) + " Cannot be Uploaded...Size Should be Less Than  " + VidUploadinmb + " MB !";
                        }
                    }
                    else
                    {
                        filename[i] = "";
                        lblmsg.Text = lblmsg.Text + " File " + FileCtrl[i].FileName + " At S.No. " + (i + 1) + " Cannot be Uploaded...Size Should be Less Than  " + Uploadinmb + " MB !";
                    }
                }
                else
                {
                    filename[i] = "";
                }
            }
        }
		catch (ThreadAbortException ex)
        {
        } 
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("UploadFiles ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("UploadFiles ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        return steFileArr;
    }

    public void displayHistoryInfo(string Refno,int hid)
    {
        objOPPreAuthBAL = new OPPreAuthBAL();
        string userrole = Convert.ToString(Session["userrole"]);
        string entitytype = Convert.ToString(Session["entitytype"]);
        string entitycode = Convert.ToString(Session["entitycode"]);
        objClaimBAL = new OPClaimsBAL();
        objPolicyBAL = new PolicyBAL();
        DataTable odt = null;
        if ((Refno.Length < 5) || (Refno.Length > 31))
        {
            Session["msg"] = "In-Valid Ref id !!";
        }
        else
        {
            try
            {
                odt = new DataTable();
                odt = objClaimBAL.getDisplayData(Refno, hid);

                string payercode = "";
                if (odt.Rows.Count > 0)
                {
                    /*Patient Information*/
                    lblCmchisType.Text = odt.Rows[0]["CMCHIS_TYPE"].ToString();
                    lblpname.Text = odt.Rows[0]["PR_NAME"].ToString();
                    lblage.Text = odt.Rows[0]["PR_AGE"].ToString();
                    lblsex.Text = odt.Rows[0]["PR_SEX"].ToString();
                    lblMembcast.Text = odt.Rows[0]["MEMBCATEGORY"].ToString();
                    lblDateOfBirth.Text = odt.Rows[0]["DATE_OF_BIRTH1"].ToString();
                    lbltpa.Text = odt.Rows[0]["PR_TPA"].ToString();
                    lblPayerZone.Text = odt.Rows[0]["TPAZONE"].ToString();
                    lblURN.Text = odt.Rows[0]["PR_TPAID"].ToString();
                    lblRationCardNo.Text = odt.Rows[0]["PR_POLNO"].ToString();
                    lblMaritalStatus.Text = odt.Rows[0]["MARITAL_STATUS"].ToString();

                    //Added by Nithya on 19/11/2014 - enrolmentType
                    if (!String.IsNullOrEmpty(odt.Rows[0]["EnrolmentType"].ToString()))
                    {
                        hidEnrolmentType.Value = odt.Rows[0]["EnrolmentType"].ToString();
                        lblEnrolmentTypeDesc.Text = odt.Rows[0]["EnrolementTypeDescDisp"].ToString();
                    }
                    else
                    {
                        hidEnrolmentType.Value = "0";
                        lblEnrolmentTypeDesc.Text = "None";
                    }
                    //Added by Nithya on 10/01/2018 - Aadhaar Seeding
                    lblAadhaarSeeding.Text = odt.Rows[0]["AADHAARSEEDING"].ToString() == "Y" ? "Yes" : "No";
                    hidAadhaarSeeding.Value = Convert.ToString(odt.Rows[0]["AadhaarSeeding"]).Trim();

					//Added by Karthick Aadhar Card No on 19/01/2015
					//LblAadharCardNo.Text = odt.Rows[0]["AADHAR_CARD_NO"].ToString();
                    string isChild = odt.Rows[0]["IS_CHILD"].ToString();
                    if (isChild.Equals("False"))
                    {
                        lblChildYesNo.Text = "No";
                    }
                    else
                    {
                        lblChildYesNo.Text = "Yes";
                    }
                    Lblprovider.Text = odt.Rows[0]["DCNAME"].ToString();
                    LblVillage.Text = odt.Rows[0]["VILLAGE"].ToString();
                    LblDistrict.Text = odt.Rows[0]["DISTRICT"].ToString();
                    LblCity.Text = odt.Rows[0]["CITY"].ToString();
                    LblPostalCode.Text = odt.Rows[0]["POSTCODE"].ToString();
                    lblState.Text = odt.Rows[0]["STATE"].ToString();
                    lblCountry.Text = odt.Rows[0]["COUNTRY"].ToString();
                    lbladdr.Text = odt.Rows[0]["PR_ADD"].ToString();
                    lblmail.Text = odt.Rows[0]["PR_MAILID"].ToString();
                    lblmobile.Text = odt.Rows[0]["PR_MOBILE"].ToString();
                    lbl0PNo.Text = odt.Rows[0]["PATIENT_IP_NO"].ToString();
                    LblInscompname.Text = odt.Rows[0]["PR_INSCOMP"].ToString();
                    lblCardIssueDate.Text = odt.Rows[0]["CARD_ISSUE_DATE1"].ToString();
                    lblReportgDateHospital.Text = odt.Rows[0]["DATE_REPORTING_NWH1"].ToString();                   
                    
                   /*Referral*/
                    lblReferalType.Text = odt.Rows[0]["REFERAL_TYPE"].ToString();
                    lblDateOfReferal.Text = odt.Rows[0]["DATE_OF_REFERAL1"].ToString();
                    lblReferalID.Text = odt.Rows[0]["REFERRER_ID"].ToString();
                    lblReferalRemarks.Text = odt.Rows[0]["REFERRER_REMARKS"].ToString();
                    lbldoctor.Text = odt.Rows[0]["REF_DOCTOR"].ToString();
                    lbldoctorRegno.Text = odt.Rows[0]["DOCTORREGNO"].ToString();
                    // OPPreAuthBAL objOPPreAuthBAL = new OPPreAuthBAL();
                    lblDCName.Text = odt.Rows[0]["REF_HOSPNAME"].ToString(); //objOPPreAuthBAL.GetHospitalName(odt.Rows[0]["REF_HOSPCODE"].ToString());
                    lblDCLocation.Text = odt.Rows[0]["REF_HOSPCODE_LOC"].ToString();
                    lblDCAddress.Text = odt.Rows[0]["REF_HOSPCODE_ADD"].ToString();
                    lblDCContactNo.Text = odt.Rows[0]["REF_HOSPCODE_PHNO"].ToString();


                    /*Patient Medical Details*/
                    lblaail.Text = odt.Rows[0]["ADAILMENT"].ToString();
                    lbldurpail.Text = odt.Rows[0]["DURADALIMENT"].ToString();
                    lblrcf.Text = odt.Rows[0]["RELAVENTCLINFIND"].ToString();

                    /*Diagnosis*/
                    lbltreatingdoc.Text = odt.Rows[0]["TREATDOCTOR"].ToString();
                    lbltreatdcoregno.Text = odt.Rows[0]["DOCTORREGNO1"].ToString();
                    lblprodiag.Text = odt.Rows[0]["EARHISOFAILMENT"].ToString();
                    lblICD4.Text = odt.Rows[0]["ICD4"].ToString();
                    /*Diagnostic Service Details*/
                    //lblDCName.Text = odt.Rows[0]["HOSPNAME"].ToString();
                    lblDCLocation.Text = odt.Rows[0]["REF_HOSPCODE_LOC"].ToString();
                    lblDCAddress.Text = odt.Rows[0]["REF_HOSPCODE_ADD"].ToString();
                    lblDCContactNo.Text = odt.Rows[0]["REF_HOSPCODE_PHNO"].ToString();
                    string pkgrate = "";
                    //Added by Nithya on 29/05/2017
                    ViewState["DCCODE"] = odt.Rows[0]["DCCODE"].ToString();
                    ViewState["PACKAGE_PRO"] = odt.Rows[0]["PACKAGE_PRO"].ToString();
                    if (odt.Rows[0]["PACKAGE_PRO"].ToString().Length > 2)
                    {
                        pkgrate += odt.Rows[0]["PACKAGE_PRO"].ToString() + " : " + odt.Rows[0]["PACKAGE_RATE"].ToString();
                    }
                    if (odt.Rows[0]["PACKAGE_PROC2"].ToString().Length > 2)
                    {
                        pkgrate += "<br />" + odt.Rows[0]["PACKAGE_PROC2"].ToString() + " : " + odt.Rows[0]["PACKAGE_RATE2"].ToString();
                    }
                    if (odt.Rows[0]["PACKAGE_PROC3"].ToString().Length > 2)
                    {
                        pkgrate += "<br />" + odt.Rows[0]["PACKAGE_PROC3"].ToString() + " : " + odt.Rows[0]["PACKAGE_RATE3"].ToString();
                    }
                    if (odt.Rows[0]["PACKAGE_PROC4"].ToString().Length > 2)
                    {
                        pkgrate += "<br />" + odt.Rows[0]["PACKAGE_PROC4"].ToString() + " : " + odt.Rows[0]["PACKAGE_RATE4"].ToString();
                    }
                    if (odt.Rows[0]["PACKAGE_PROC5"].ToString().Length > 2)
                    {
                        pkgrate += "<br />" + odt.Rows[0]["PACKAGE_PROC5"].ToString() + " : " + odt.Rows[0]["PACKAGE_RATE5"].ToString();
                    }
                    if (odt.Rows[0]["PACKAGE_PROC6"].ToString().Length > 2)
                    {
                        pkgrate += "<br />" + odt.Rows[0]["PACKAGE_PROC6"].ToString() + " : " + odt.Rows[0]["PACKAGE_RATE6"].ToString();
                    }
                    if (odt.Rows[0]["PACKAGE_PROC7"].ToString().Length > 2)
                    {
                        pkgrate += "<br />" + odt.Rows[0]["PACKAGE_PROC7"].ToString() + " : " + odt.Rows[0]["PACKAGE_RATE7"].ToString();
                    }
                    if (odt.Rows[0]["PACKAGE_PROC8"].ToString().Length > 2)
                    {
                        pkgrate += "<br />" + odt.Rows[0]["PACKAGE_PROC8"].ToString() + " : " + odt.Rows[0]["PACKAGE_RATE8"].ToString();
                    }
                    if (odt.Rows[0]["PACKAGE_PROC9"].ToString().Length > 2)
                    {
                        pkgrate += "<br />" + odt.Rows[0]["PACKAGE_PROC9"].ToString() + " : " + odt.Rows[0]["PACKAGE_RATE9"].ToString();
                    }
                    if (odt.Rows[0]["PACKAGE_PROC10"].ToString().Length > 2)
                    {
                        pkgrate += "<br />" + odt.Rows[0]["PACKAGE_PROC10"].ToString() + " : " + odt.Rows[0]["PACKAGE_RATE10"].ToString();
                    }

                    lblPackageRate.Text = pkgrate;
                    lbltcost.Text = odt.Rows[0]["TREATMENTCOST"].ToString();
                    lblcinwords.Text = odt.Rows[0]["TCINWORDS"].ToString();
                    lblremarks.Text = odt.Rows[0]["PROVIDER_REMARKS"].ToString();
                    txtTreatmentCost.Text = odt.Rows[0]["BILLTOT"].ToString();
                    txtTreatmentcostinwords.Value = odt.Rows[0]["TCINWORDS"].ToString();
                    /*PreAuth-Approval Details*/

                    lblPreauthAppAmt.Text = odt.Rows[0]["TOTALAPPAMOUNT"].ToString();
                    //lblPreauthAppAmtWords.Text = odt.Rows[0]["APPAMOUNTWORDS"].ToString();
                    lblStatus.Text = odt.Rows[0]["PREAUTHSTATUS"].ToString();
                   // lblApprovedBy.Text = odt.Rows[0]["APPROVEDBY"].ToString();
                    lblPayerRemarks.Text = odt.Rows[0]["REMARKS"].ToString();
                    //string AdmDate = odt.Rows[0]["ADATE1"].ToString();
                    string AdmDate = odt.Rows[0]["claimadmdate"].ToString();    // change on 08/02/2013
                    txtFromDate.Value = AdmDate;
                    lbladate.Text = AdmDate;
                    lblreqtypeh.Text = odt.Rows[0]["HOSPREQUEST"].ToString();
                    lbltreatingdoc.Text = odt.Rows[0]["TREATDOCTOR"].ToString();
                    lbltreatdcoregno.Text = odt.Rows[0]["DOCTORREGNO1"].ToString();            
                    
                    txtProviderRemarks.Text = odt.Rows[0]["PROVIDEREMARKS"].ToString();
                    ShowUploadedFiles(Refno);
                    TR_HistoryGrid.Visible = true;
                    DataTable HistoryGVDt = new DataTable();
                    HistoryGVDt = objClaimBAL.GetOPClaimHistory(Refno);
                    HistoryGridView.DataSource = HistoryGVDt;
                    HistoryGridView.DataBind();
                   
                    txtClaimNo.Text = Refno;
                    txtClaimNo.Enabled = false;
                    txtTotCalimedAmt.Text= odt.Rows[0]["APPAMOUNT"].ToString();

                    if (entitytype.Equals("D") || entitytype.Equals("H"))
                    {
                        btnProcess.Visible = false;
                        Tr_dcname.Visible = false;
                        BtnClaimSubmit.Visible = false;
                        BtnReRequest.Visible = false;
                        if (userrole.ToLower().Contains("preauth"))
                        {
                            
                            TR_ApproverHead.Visible = true;
                            TR_CMO.Visible = false;
                            TR_ClaimsHead.Visible = false;
                            TR_PayerProcess.Visible = false;
                            TR_Approver.Visible = true;
                            lblAppAmtHist.Text = odt.Rows[0]["CLAIMAPPAMOUNT2"].ToString();
                            lblAppAmtWordHist.Text = odt.Rows[0]["CLAIMAPPAMTINWORDS1"].ToString();
                            lblApproverStatus.Text = odt.Rows[0]["CLAIMSTATUS1"].ToString();
                            lblAppRemarkHist.Text = odt.Rows[0]["CLAIM_REMARKS1"].ToString();
                            lblApprovedOn.Text = "Approved By -" + odt.Rows[0]["CLAIMAPPROVER1"].ToString() + " on " + odt.Rows[0]["historyclaimprotime"].ToString();

                            if (lblApproverStatus.Text == "SUBMITTED")
                            {
                                TR_TreatmentCost.Visible = false;
                                TR_Approver.Visible = false;
                                TR_ApproverHead.Visible = false;
                                TR_ProviderRemarks.Visible = false;
                            }
                        }
                    }
                    else if (entitytype.Equals("T"))
                    {
                        btnProcess.Visible = false;
                        BtnClaimSubmit.Visible = false;
                        BtnReRequest.Visible = false;
                        if (userrole.ToLower().Contains("validator"))
                        {
                            TR_PayerProcess.Visible = false;
                            TR_ApproverHead.Visible = true;
                            TR_Validator.Visible = true;
                            if (odt.Rows[0]["claimvalremrks"].ToString().Length > 3)
                            {
                                lblValidatnRemark.Text = odt.Rows[0]["claimvalremrks"].ToString();
                                lblValidateOn.Text = " Validated By " + odt.Rows[0]["claimvalidatorid"].ToString() + " On Time: " + odt.Rows[0]["CLAIMvaltime"].ToString();
                            }                        
                            if (odt.Rows[0]["APVR_STATUS2"].ToString().Length > 3)
                            {
                                TR_Approver.Visible = true;
                                lblAppAmtHist.Text = odt.Rows[0]["APVR_AMT2"].ToString();
                                lblAppAmtWordHist.Text = odt.Rows[0]["APVR_AMTWORDS2"].ToString();
                                lblApproverStatus.Text = odt.Rows[0]["APVR_STATUS2"].ToString();
                                lblAppRemarkHist.Text = odt.Rows[0]["APVR_REMARKS2"].ToString();
                                llblappname.Visible = true;
                                llblappname.Text = "Processed By: " + odt.Rows[0]["APVR_BY2"].ToString() + " at Time : " + odt.Rows[0]["APVR_TIME2"].ToString();
                            }
                        }
                        if (userrole.ToLower().Contains("approver"))
                        {
                            TR_PayerProcess.Visible = false;
                            TR_ApproverHead.Visible = true;
                            TR_Approver.Visible = true;
                            lblAppAmtHist.Text = odt.Rows[0]["APVR_AMT2"].ToString();
                            lblAppAmtWordHist.Text = odt.Rows[0]["APVR_AMTWORDS2"].ToString();
                            lblApproverStatus.Text = odt.Rows[0]["APVR_STATUS2"].ToString();
                            lblAppRemarkHist.Text = odt.Rows[0]["APVR_REMARKS2"].ToString();
                            llblappname.Visible = true;
                            llblappname.Text = "Processed By: " + odt.Rows[0]["APVR_BY2"].ToString() + " at Time : " + odt.Rows[0]["APVR_TIME2"].ToString();
                            TR_Validator.Visible = true;
                            if (odt.Rows[0]["claimvalremrks"].ToString().Length > 3)
                            {
                                lblValidatnRemark.Text = odt.Rows[0]["claimvalremrks"].ToString();
                                lblValidateOn.Text = " Validated By " + odt.Rows[0]["claimvalidatorid"].ToString() + " On Time: " + odt.Rows[0]["CLAIMvaltime"].ToString();
                            }
                            if (odt.Rows[0]["CMO_STATUS2"].ToString().Length > 3)
                            {
                                TR_CMO.Visible = true;
                                lblCMOAppAmt.Text = odt.Rows[0]["CMO_AMT2"].ToString();
                                lblCMOAppAmtWords.Text = odt.Rows[0]["CMO_AMTWORDS2"].ToString();
                                lblstatuscmo.Text = odt.Rows[0]["CMO_STATUS2"].ToString();
                                //LBLCMODifference.Text = odt.Rows[0][""].ToString();
                                TxtCMORem.Text = odt.Rows[0]["CMO_REMARKS2"].ToString();
                                Td_CmoDiffAmt.Visible = false;
                                lblCmoBY.Visible = true;
                                lblCmoBY.Text = "Processed By: " + odt.Rows[0]["CMO_BY2"].ToString() + " at Time : " + odt.Rows[0]["CMO_TIME2"].ToString();
                            }
                            if (odt.Rows[0]["CLAIMHEAD_STATUS1"].ToString().Length > 3)
                            {
                                TR_ClaimsHead.Visible = true;
                                Td_CmoDiffAmt.Visible = false;
                                Td_ChDiffAmt.Visible = false;
                                lblClaimHeadAmt.Text = odt.Rows[0]["CLAIMHEAD_AMT1"].ToString();
                                lblClaimHeadWords.Text = odt.Rows[0]["CLAIMHEAD_AMTWORDS1"].ToString();
                                LBLClaimHeadStatus.Text = odt.Rows[0]["CLAIMHEAD_STATUS1"].ToString();
                                //lblClaimsheadRemamt.Text = odt.Rows[0]["CMO_REMARKS2"].ToString();
                                lblClaimHeadRem.Text = odt.Rows[0]["CLAIMHEAD_REMARKS1"].ToString();
                                lblChBy.Visible = true;
                                lblChBy.Text = "Processed By: " + odt.Rows[0]["CLAIMHEAD_BY1"].ToString() + " at Time : " + odt.Rows[0]["CLAIMHEAD_TIME1"].ToString();
                            }
                        }
                        if (userrole.ToLower().Contains("cmo"))
                        {
                            TR_PayerProcess.Visible = false;
                            TR_ApproverHead.Visible = true;
                            TR_Approver.Visible = true;
                            TR_Validator.Visible = true;
                            TR_CMO.Visible = true;
                            
                            lblAppAmtHist.Text = odt.Rows[0]["APVR_AMT2"].ToString();
                            lblAppAmtWordHist.Text = odt.Rows[0]["APVR_AMTWORDS2"].ToString();
                            lblApproverStatus.Text = odt.Rows[0]["APVR_STATUS2"].ToString();
                            lblAppRemarkHist.Text = odt.Rows[0]["APVR_REMARKS2"].ToString();
                            llblappname.Visible = true;
                            llblappname.Text = "Processed By: " + odt.Rows[0]["APVR_BY2"].ToString() + " at Time : " + odt.Rows[0]["APVR_TIME2"].ToString();

                            lblValidatnRemark.Text = odt.Rows[0]["claimvalremrks"].ToString();
                            lblValidateOn.Text = " Validated By " + odt.Rows[0]["claimvalidatorid"].ToString() + " On Time: " + odt.Rows[0]["CLAIMvaltime"].ToString();

                            lblCMOAppAmt.Text = odt.Rows[0]["CMO_AMT2"].ToString();
                            lblCMOAppAmtWords.Text = odt.Rows[0]["CMO_AMTWORDS2"].ToString();
                            lblstatuscmo.Text = odt.Rows[0]["CMO_STATUS2"].ToString();
                            //LBLCMODifference.Text = odt.Rows[0][""].ToString();
                            TxtCMORem.Text = odt.Rows[0]["CMO_REMARKS2"].ToString();
                            Td_CmoDiffAmt.Visible = false;
                            lblCmoBY.Visible = true;
                            lblCmoBY.Text = "Processed By: " + odt.Rows[0]["CMO_BY2"].ToString() + " at Time : " + odt.Rows[0]["CMO_TIME2"].ToString();
                        }
                        if (userrole.ToLower().Contains("head"))
                        {
                            TR_PayerProcess.Visible = false;
                            TR_ApproverHead.Visible = true;
                            TR_Approver.Visible = true;
                            TR_Validator.Visible = true;
                            TR_CMO.Visible = true;

                            lblAppAmtHist.Text = odt.Rows[0]["APVR_AMT2"].ToString();
                            lblAppAmtWordHist.Text = odt.Rows[0]["APVR_AMTWORDS2"].ToString();
                            lblApproverStatus.Text = odt.Rows[0]["APVR_STATUS2"].ToString();
                            lblAppRemarkHist.Text = odt.Rows[0]["APVR_REMARKS2"].ToString();
                            llblappname.Visible = true;
                            llblappname.Text = "Processed By: " + odt.Rows[0]["APVR_BY2"].ToString() + " at Time : " + odt.Rows[0]["APVR_TIME2"].ToString();

                            lblValidatnRemark.Text = odt.Rows[0]["claimvalremrks"].ToString();
                            lblValidateOn.Text = " Validated By " + odt.Rows[0]["claimvalidatorid"].ToString() + " On Time: " + odt.Rows[0]["CLAIMvaltime"].ToString();

                            lblCMOAppAmt.Text = odt.Rows[0]["CMO_AMT2"].ToString();
                            lblCMOAppAmtWords.Text = odt.Rows[0]["CMO_AMTWORDS2"].ToString();
                            lblstatuscmo.Text = odt.Rows[0]["CMO_STATUS2"].ToString();
                            //LBLCMODifference.Text = odt.Rows[0][""].ToString();
                            TxtCMORem.Text = odt.Rows[0]["CMO_REMARKS2"].ToString();
                            lblCmoBY.Visible = true;
                            lblCmoBY.Text = "Processed By: " + odt.Rows[0]["CMO_BY2"].ToString() + " at Time : " + odt.Rows[0]["CMO_TIME2"].ToString();

                            TR_ClaimsHead.Visible = true;
                            Td_CmoDiffAmt.Visible = false;
                            Td_ChDiffAmt.Visible = false;
                            lblClaimHeadAmt.Text = odt.Rows[0]["CLAIMHEAD_AMT1"].ToString();
                            lblClaimHeadWords.Text = odt.Rows[0]["CLAIMHEAD_AMTWORDS1"].ToString();
                            LBLClaimHeadStatus.Text = odt.Rows[0]["CLAIMHEAD_STATUS1"].ToString();
                            //lblClaimsheadRemamt.Text = odt.Rows[0]["CMO_REMARKS2"].ToString();
                            lblClaimHeadRem.Text = odt.Rows[0]["CLAIMHEAD_REMARKS1"].ToString();
                            lblChBy.Visible = true;
                            lblChBy.Text = "Processed By: " + odt.Rows[0]["CLAIMHEAD_BY1"].ToString() + " at Time : " + odt.Rows[0]["CLAIMHEAD_TIME1"].ToString();
                        }
                        else if (userrole.Equals("Viewer"))
                        {
                            TR_ApproverHead.Visible = true;
                            TR_Validator.Visible = true;

                            Tr_claimno.Visible = false;
                            TR_PackageBuffer.Visible = false;
                            TR72.Visible = false;
                            Tr_tot_ClmAmt.Visible = false;
                            Tr_AppAmt1.Visible = false;
                            Tr_status.Visible = false;
                            tr_remarks.Visible = false;

                            lblValidatnRemark.Text = odt.Rows[0]["claimvalremrks"].ToString();
                            lblValidateOn.Text = " Validated By " + odt.Rows[0]["claimvalidatorid"].ToString() + " On Time: " + odt.Rows[0]["CLAIMvaltime"].ToString();

                            txtappamount.Text = odt.Rows[0]["CLAIMAPPAMOUNT1"].ToString();
                            txtappinwords.Value = odt.Rows[0]["CLAIMAPPAMTINWORDS"].ToString();

                            //if (odt.Rows[0]["APVR_STATUS1"].ToString().Length > 3)
                            //{
                            //    TR_Approver.Visible = true;
                            //    lblAppAmtHist.Text = odt.Rows[0]["APVR_AMT1"].ToString();
                            //    lblAppAmtWordHist.Text = odt.Rows[0]["APVR_AMTWORDS1"].ToString();
                            //    HidTxtAmtWords.Value = odt.Rows[0]["APVR_AMTWORDS1"].ToString();
                            //    lblApproverStatus.Text = odt.Rows[0]["APVR_STATUS1"].ToString();
                            //    lblAppRemarkHist.Text = odt.Rows[0]["APVR_REMARKS1"].ToString();
                            //}
                            if (odt.Rows[0]["APVR_STATUS2"].ToString().Length > 3)
                            {
                                TR_Approver.Visible = true;
                                lblAppAmtHist.Text = odt.Rows[0]["APVR_AMT2"].ToString();
                                lblAppAmtWordHist.Text = odt.Rows[0]["APVR_AMTWORDS2"].ToString();
                                lblApproverStatus.Text = odt.Rows[0]["APVR_STATUS2"].ToString();
                                lblAppRemarkHist.Text = odt.Rows[0]["APVR_REMARKS2"].ToString();
                                llblappname.Visible = true;
                                llblappname.Text = "Processed By: " + odt.Rows[0]["APVR_BY2"].ToString() + " at Time : " + odt.Rows[0]["APVR_TIME2"].ToString();
                            }
                            if (odt.Rows[0]["CMO_STATUS1"].ToString().Length > 3)
                            {
                                TR_CMO.Visible = true;
                                lblCMOAppAmt.Text = odt.Rows[0]["CMO_AMT1"].ToString();
                                lblCMOAppAmtWords.Text = odt.Rows[0]["CMO_AMTWORDS1"].ToString();
                                lblstatuscmo.Text = odt.Rows[0]["CMO_STATUS1"].ToString();
                                TxtCMORem.Text = odt.Rows[0]["CMO_REMARKS1"].ToString();
                            }
                            if (odt.Rows[0]["CLAIMHEAD_STATUS"].ToString().Length > 3)
                            {
                                TR_ClaimsHead.Visible = true;
                                lblClaimHeadRem.Text = odt.Rows[0]["CLAIMHEAD_REMARKS"].ToString();
                                LBLClaimHeadStatus.Text = odt.Rows[0]["CLAIMHEAD_STATUS"].ToString();
                                lblClaimHeadAmt.Text = odt.Rows[0]["CLAIMHEAD_AMT"].ToString();
                                lblClaimHeadWords.Text = odt.Rows[0]["CLAIMHEAD_AMTWORDS"].ToString();
                            }
                        }

                        string strRcardno = lblRationCardNo.Text;
                        string strURN = lblURN.Text;
                        if (entitycode == TNEntitycode || entitycode == DemoTNEntitycode)
                        {
                            if (entitycode == DemoTNEntitycode)
                            {
                                cmchistnPolicyNo = DemocmchistnPolicyNo;
                                //----Live TN Scheme Balance Sum Testing-----
                            }
                            displayPolicyPackageBuffer(entitycode, Refno, strRcardno, strURN, cmchistnPolicyNo, "N");
                        }
                        else
                        {
                            string PolicyId = "";

                            string cachekey1 = "PISEnable_" + entitycode;
                            if (Cache[cachekey1] == null)
                            {
                                objEnablePayerValidatorRoleBAL.isPayerPlatformEnable(entitycode);
                            }

                            bool isPISEnable = (bool)Cache[cachekey1];
                            if (isPISEnable)
                            {
                                PolicyId = objPolicyBAL.GetMemberPolicyProductId(strRcardno, strURN, entitycode);
                                strURN = lblURN.Text;
                                displayPolicyPackageBuffer(entitycode, Refno, strRcardno, strURN, PolicyId, "Y");
                            }
                            TR_BalanceSumAssured.Visible = false;
                            TR_BalanceSumAssured1.Visible = false;
                        }
                    }
                }
            }
            finally
            {
                if (odt != null) odt.Dispose();
                objClaimBAL = null;
            }
        }

    }

    private void FillHistoryUploadFiles(string refno, int Hid)
    {

        DataTable uploadfilesdt = new DataTable();
        DataTable gridDt = new DataTable();       
        DataRow dr = null;
        gridDt.Columns.Add("REFNO");
        gridDt.Columns.Add("UPLOADEDFILES");
        gridDt.Columns.Add("REMARKS");
        try
        {
            int j = 0;
            uploadfilesdt = objClaimBAL.GetOPClaimSubmissionUploadFiles(refno);
            if (uploadfilesdt.Rows.Count > 0)
            {
                for (int i = 1; i < 3; i++)
                {
                    j++;
                    if (uploadfilesdt.Rows[0][i].ToString() != "")
                    {
                        dr = gridDt.NewRow();
                        dr["REFNO"] = uploadfilesdt.Rows[0]["REFNO"].ToString();
                        dr["UPLOADEDFILES"] = uploadfilesdt.Rows[0][i].ToString();
                        dr["REMARKS"] = uploadfilesdt.Rows[0][i +1].ToString();
                        gridDt.Rows.Add(dr);
                    }
                }
                GridViewShowUploadedFiles.DataSource = gridDt;
                GridViewShowUploadedFiles.DataBind();
                if (gridDt.Rows.Count <1)
                {
                    lblFileremarks.Visible = true;
                    lblFileremarks.Text = "There Is No upload Docs to show!!!!";
                }              
            }
        }
        finally
        { 
        
        }
    }

    private void InsertValidatorRes()
    {
        string pmjayDateFormat = "yyyy-MM-dd HH:mm:ss";
        string trnDate = DateTime.Now.ToString(pmjayDateFormat);
        ObjOPTPADetailsBO = new OPTPADetailsBO();
        OPExtendedClaimsBO = new OP_ExtendedClaimsBO();
        string userrole = Convert.ToString(Session["userrole"]);
        EnablePayerValidatorRoleBAL objEnablePayerValidatorRoleBAL = new EnablePayerValidatorRoleBAL();
        DataTable getDT = null;
        objClaimBAL = new OPClaimsBAL();
        //refno = Request.QueryString["refno"].ToString();
        string DP_refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
        //int hid = Convert.ToInt16(Request.QueryString["HID"].ToString());
        int hid = objClaimBAL.GetHid(DP_refno);
        string claimno =  txtClaimNo.Text.Trim() +"-hid";
         
        string entitycode = Convert.ToString(Session["entitycode"]);
        DataTable dt = new DataTable();
        string userid = Session["userid"].ToString();
        string ISExist = "no";
        bool flag = true;
        bool emailSend = false;
        bool isProcessed = false;
        string status = "";
        string pisEnable_flag = "N";
        string policyno = lblRationCardNo.Text.Trim();
        decimal appamt = 0;
        bool isValidated = false;
        try
        {
            if (ddlstatus.SelectedIndex > 0)
            {
                status = ddlstatus.SelectedItem.ToString();
            }
            if (userrole.ToLower().Contains("cmo") || userrole.ToLower().Contains("head"))
            {
                getDT = new DataTable();
                getDT = objClaimBAL.GetTPADetails(DP_refno);
                if (getDT.Rows.Count > 0)
                {
                    DataRow odrtpa = getDT.Rows[0];

                    if (odrtpa["CLAIMRESPSTATUS"].ToString().Length == 0 && odrtpa["CLAIMSTATUS"].ToString() != "PRE-VALIDATED")
                    {
                        isProcessed = true;
                        isValidated = true;
                    }
                    else if (odrtpa["CLAIMSTATUS"].ToString().Length > 3)
                    {
                        if (odrtpa["CLAIMSTATUS"].ToString().Contains("CLAIMS HEAD") && userrole.Contains("Claims Head"))
                        {
                            isProcessed = true;
                        }
                        else if (odrtpa["CLAIMSTATUS"].ToString().Contains("CMO") && userrole.Contains("CMO"))
                        {
                            isProcessed = true;
                        }
                    }
                    else
                    {
                        isProcessed = false;
                    }
                }
            }
            else if (userrole.ToLower().Contains("approver"))
            {
                getDT = new DataTable();
                getDT = objClaimBAL.GetTPADetails(DP_refno);
                if (getDT.Rows.Count > 0)
                {
                    DataRow odrtpa = getDT.Rows[0];
                    if (odrtpa["CLAIMRESPSTATUS"].ToString().Length == 0 && odrtpa["CLAIMSTATUS"].ToString() != "PRE-VALIDATED")
                    {
                        isProcessed = true;
                        isValidated = true;
                    }
                    else if (odrtpa["CLAIMRESPSTATUS"].ToString().Length > 3)
                    {
                        isProcessed = true;
                    }
                    else
                    {
                        isProcessed = false;
                    }
                }
            }

            if (isProcessed)
            {
                if (isValidated)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Case is not Validated.');", true);
                    flag = false;
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Request has already been processed.');", true);
                    flag = false;
                }
            }
            else
            {

                if (ddlstatus.SelectedIndex == 0)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please select a Claim Status !!');", true);
                    flag = false;
                }
                else
                {
                    if ((ddlstatus.SelectedItem.Text.Trim() == "NEED MORE INFO") || (ddlstatus.SelectedItem.Text.Trim() == "DENIED"))
                    {
                        txtappamount.Text = "0";
                        txtappinwords.Value = "Zero Only";
                    }
                    if ((ddlstatus.SelectedItem.Text.Trim() == "APPROVED"))
                    {

                        if (txtappamount.Text == "")
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter Approved/Enhanced Amount !!');", true);
                            flag = false;
                        }
                        else
                        {
                            long result;
                            if (Int64.TryParse(txtappamount.Text.Trim(), out result))
                            {
                                appamt = Convert.ToDecimal(txtappamount.Text);
                                if (appamt <= 0)
                                {
                                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Approved/Enhanced Amount should be greater than 0 !!');", true);
                                    flag = false;

                                }
                                //Added by Karthick on 24-07-2015 - DC Procedure Capping
                                //decimal trtpackageAmt = 0;
                                //trtpackageAmt = Convert.ToDecimal(lbltcost.Text);
                                //if (appamt > trtpackageAmt)
                                //{
                                //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Approved Amount Cannot Exceed The Teatment cost !!');", true);
                                //    flag = false;
                                //}
                                //bool isPISEnable = false;
                                //if (userrole.ToLower().Contains("cmo") || userrole.ToLower().Contains("head"))
                                //{
                                //    bool isPISEnable = false;
                                //}
                                //else
                                //{ 
                                string cachekey = "PISEnable_" + entitycode;
                                if (Cache[cachekey] == null)
                                {
                                    objEnablePayerValidatorRoleBAL.isPayerPlatformEnable(entitycode);
                                }
                                bool isPISEnable = (bool)Cache[cachekey];
                                // }
                                if (isPISEnable)
                                {
                                    pisEnable_flag = "Y";
                                    string remamt = TxtHidRemAmt.Value.Trim();
                                    string validMember_policy = LblMember_PolicyValid.Text.Trim();
                                    if (remamt.Length > 0)
                                    {
                                        decimal balanceamt = 0;
                                        if (Decimal.TryParse(remamt, out balanceamt))
                                        {
                                            if (appamt > balanceamt)
                                            {
                                                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Approved Amount cannot Exceed the Remaining Amount !!');", true);
                                                flag = false;
                                            }
                                            else if ((validMember_policy.Contains("No")) || (validMember_policy.Contains("Expired")))
                                            {
                                                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('You Cannot Approve This Case as Member is Invalid or Policy Expired !!');", true);
                                                flag = false;
                                            }
                                        }
                                    }
                                }
                            }
                            else
                            {
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter Approved/Enhanced Amount In Numbers !!');", true);
                                flag = false;
                            }
                            emailSend = true;
                        }
                    }

                    if (flag)
                    {
                        try
                        {
                            #region PmJay Transaction                                    
                            string jsonPmjay = string.Empty;
                            PmJayBAL ObjPmJayBAL = new PmJayBAL();
                            PmJayTransactionBO PmJayTranBO = new PmJayTransactionBO();

                            string pmjayStatus = status;
                            if (userrole.Contains("CMO"))
                            {
                                pmjayStatus = status + "-CMO";
                            }
                            else if (userrole.Contains("Head"))
                            {
                                pmjayStatus = status + "-CLAIMS HEAD";
                            }

                            if (userrole.Contains("Head") || (userrole.Contains("Approver") && !pmjayStatus.ToLower().Contains("approved")))
                            {
                                string[] strFirstSubmitDate = lblFirstSubmitTime.Text.Split(' ');
                                DateTime fDate;
                                string fPreauthDate = strFirstSubmitDate[0];
                                if (DateTime.TryParseExact(fPreauthDate, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out fDate))
                                {
                                }
                                if (PmJayBAL.PREAUTH_FIRSTSUBMIT_DATE_ENABLE.Equals("Y") && fDate >= PmJayBAL.PREAUTH_FIRSTSUBMIT_DATE)
                                {
                                    PmJayTranBO.stateLgdCode = PmJayBAL.stateLgdCode;
                                    PmJayTranBO.stateTrnId = DP_refno;
                                    PmJayTranBO.hospitalId = ViewState["DCCODE"] != null ? ViewState["DCCODE"].ToString() : string.Empty;
                                    PmJayTranBO.nhpmBeneficiaryId = lblURN.Text.Trim();
                                    PmJayTranBO.nhpmBeneficiarySrcId = lblRationCardNo.Text.Trim();
                                    PmJayTranBO.nhpmSchemeRenewalId = lblURN.Text.Trim();
                                    PmJayTranBO.nhpmBeneficiaryFamilyId = lblURN.Text.Trim();
                                    PmJayTranBO.nhpmPatientName = lblpname.Text.Trim();
                                    PmJayTranBO.nhpmPatientAge = lblage.Text.Trim().Length > 0 ? lblage.Text.Trim() : "0";
                                    PmJayTranBO.nhpmPatientGender = lblsex.Text.Trim().Length > 0 ? lblsex.Text.Trim() : string.Empty;
                                    PmJayTranBO.nhpmDiagnosisCode = string.Empty;
                                    PmJayTranBO.nhpmDiagnosisName = string.Empty;

                                    string format = "dd/MM/yyyy";
                                    DateTime aDate;
                                    string admdate = txtFromDate.Value;
                                    if (DateTime.TryParseExact(admdate, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out aDate))
                                    {
                                    }
                                    PmJayTranBO.admissionDate = aDate.ToString(pmjayDateFormat);
                                    PmJayTranBO.treatmentDate = aDate.ToString(pmjayDateFormat);
                                    PmJayTranBO.dischargeDate = aDate.ToString(pmjayDateFormat);

                                    PmJayTranBO.treatingDoctorRegNo = ViewState["treatingDoctorRegNo"] != null ? ViewState["treatingDoctorRegNo"].ToString() : string.Empty;
                                    PmJayTranBO.treatingDoctorName = ViewState["treatingDoctorName"] != null ? ViewState["treatingDoctorName"].ToString() : string.Empty;
                                    PmJayTranBO.treatingDoctorQualification = string.Empty;
                                    PmJayTranBO.trnAmount = txtappamount.Text.Trim();
                                    PmJayTranBO.trnStatus = ObjPmJayBAL.getPmJayTransactionStatus("CLAIMS", pmjayStatus);
                                    PmJayTranBO.trnEventDate = trnDate;
                                    PmJayTranBO.trnDetails = "no";
                                    PmJayTranBO.aadharVerifiedYN = hidAadhaarSeeding.Value;
                                    PmJayTranBO.enhancementFlag = "N";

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

                                    PmJayTranBO.tpaCode = ViewState["TPACODE"] != null ? ViewState["TPACODE"].ToString() : Convert.ToString(Session["entitycode"]);
                                    PmJayTranBO.userId = Convert.ToString(Session["userid"]);
                                    PmJayTranBO.cmchistnStatus = pmjayStatus;
                                    jsonPmjay = ObjPmJayBAL.getTransactionJson(PmJayTranBO);
                                }
                            }
                            #endregion

                            ObjOPTPADetailsBO.CLAIMAPPAMOUNT = txtappamount.Text.Trim();
                            if (userrole.Contains("Validator"))
                            {
                                string validatorid = "";
                                string valRemarks = TxtValidatorRemarks.Text.Trim();
                                dt = objClaimBAL.GetOPClaimTPACGHSCLAIMVALID(DP_refno, hid);
                                if (dt.Rows.Count > 0)
                                {
                                    DataRow row = dt.Rows[0];
                                    validatorid = row["VID"].ToString();
                                    ISExist = "yes";
                                }
                                if (validatorid.Length > 2)
                                {
                                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Validation Remarks has already been Updated.');", true);
                                    flag = false;
                                }
                                else
                                {
                                    if (valRemarks.Length > 1000)
                                    {
                                        valRemarks = valRemarks.Substring(0, 1000);
                                    }
                                    //string claimstatus = "PRE-VALIDATED";
                                    objClaimBAL.OPClaimUpdateInsertCGHSCLAIMVALID(ISExist, userid, valRemarks, DP_refno, hid);
                                    Session["msg"] = "Validation Remarks for " + DP_refno + " is Updated !!";
                                }

                            }
                            else if (userrole.Contains("Approver"))
                            {
                                ObjOPTPADetailsBO.CLAIMRESPSTATUS = status;
                                ObjOPTPADetailsBO.CLAIMSTATUS = status;
                                //ObjOPTPADetailsBO.CLAIMNUM = txtClaimNo.Text.Trim();
                                ObjOPTPADetailsBO.CLAIMNO = claimno.Trim();
                                ObjOPTPADetailsBO.CLAIMAPPAMTINWORDS = txtappinwords.Value.Trim();
                                ObjOPTPADetailsBO.CLAIMAPPROVER = userid;
                                string claimrem = TxtValidatorRemarks.Text.Trim();
                                if (claimrem.Length > 500)
                                {
                                    claimrem = claimrem.Substring(0, 500);
                                }
                                ObjOPTPADetailsBO.CLAIM_REMARKS = claimrem;

                                string CLAIMVAL_REMRKS = lblValidatnRemark.Text.Trim();
                                string Verify_FirstPreAuthSubmit_APVR = chkFirstSubmitTime_APVR.Checked == true ? "Y" : "N";

                                string pmjay_reff_no = objClaimBAL.OPClaimTPAInsert(ObjOPTPADetailsBO, CLAIMVAL_REMRKS, DP_refno, pisEnable_flag, policyno, entitycode, Verify_FirstPreAuthSubmit_APVR, trnDate, PmJayTranBO, jsonPmjay);
                                if (pmjay_reff_no.Length > 0)
                                {
                                    ObjPmJayBAL.testTransactionService("CLAIMS_DC", PmJayTranBO, pmjay_reff_no);
                                }
                                Session["msg"] = "Claim for " + lblpname.Text + " with refno " + DP_refno + " has been Processed by Approver !!";
                            }
                            else if (userrole.ToLower().Contains("cmo") || userrole.ToLower().Contains("head"))
                            {
                                string claimstatus = "";
                                string msg = "";
                                if (userrole.Contains("CMO"))
                                {
                                    claimstatus = status + "-CMO";
                                    msg = "Claim for " + lblpname.Text + " with refno " + DP_refno + " has been Processed by CMO !!";
                                }
                                else if (userrole.Contains("Head"))
                                {
                                    claimstatus = status + "-CLAIMS HEAD";
                                    msg = "Claim for " + lblpname.Text + " with refno " + DP_refno + " has been Processed by Claims Head !!";
                                }
                                string remarks = TxtValidatorRemarks.Text.Trim();
                                if (remarks.Length > 2000)
                                {
                                    remarks = remarks.Substring(0, 2000);
                                }
                                OPExtendedClaimsBO.REFNO = DP_refno;
                                ObjOPTPADetailsBO.CLAIMSTATUS = claimstatus;
                                if (claimstatus.ToLower().Contains("NEED MORE INFO") || claimstatus.ToLower().Contains("DENIED"))
                                {
                                    int approvedamount = 0;
                                    OPExtendedClaimsBO.CMO_AMT = Convert.ToDouble(approvedamount);
                                    OPExtendedClaimsBO.CMO_AMTWORDS = "ZERO ONLY";
                                }
                                else
                                {
                                    OPExtendedClaimsBO.CMO_AMT = Convert.ToDouble(appamt);
                                    OPExtendedClaimsBO.CMO_AMTWORDS = txtappinwords.Value.Trim();
                                }

                                ObjOPTPADetailsBO.CLAIMRESPSTATUS = claimstatus;
                                ObjOPTPADetailsBO.CLAIMAPPROVER = Convert.ToString(Session["userid"]);
                                ObjOPTPADetailsBO.CLAIM_REMARKS = remarks;

                                OP_TpaClaimInfoBO objTpaClaimInfoBO = new OP_TpaClaimInfoBO();
                                objTpaClaimInfoBO.Verify_FirstPreAuthSubmit_CMO = chkFirstSubmitTime_CMO.Checked == true ? "Y" : "N";
                                objTpaClaimInfoBO.Verify_FirstPreAuthSubmit_CH = chkFirstSubmitTime_CH.Checked == true ? "Y" : "N";
                                                               
                                string pmjay_reff_no = objClaimBAL.ClaimsCMOHeaderResponse(OPExtendedClaimsBO, ObjOPTPADetailsBO, objTpaClaimInfoBO, userrole, pisEnable_flag, lblRationCardNo.Text.ToString(), entitycode, trnDate, PmJayTranBO, jsonPmjay);
                                if (pmjay_reff_no.Length > 0)
                                {
                                    ObjPmJayBAL.testTransactionService("CLAIMS_DC", PmJayTranBO, pmjay_reff_no);
                                }
                                Session["msg"] = msg;
                                CheckSTTDSCalc(DP_refno); //added by Nithya on 29/01/2014
                            }
                        }
                        catch (Exception ex)
                        {
                            emailSend = false;
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Response cannot be submitted. Please check the  Data & Re-submit !!');", true);
                        }
                    }
                }
            }
        }
        finally
        {
            if (flag)
            {
                //Response.Redirect("../OP_PPN/OP_ClaimInbox.aspx");
                if (userrole.ToLower().Contains("rtpcr"))
                {
                    Response.Redirect("../OP_PPN/OP_ClaimInbox_RTPCR.aspx");
                }
                else
                {
                    Response.Redirect("../OP_PPN/OP_ClaimInbox.aspx");
                }
            }
        }
    }

    private void CheckSTTDSCalc(string refno)
    {
        objEnablePayerClaimsHeadPaymentBAL = new EnablePayerClaimsHeadPaymentBAL();
        string entitycode = Session["entitycode"].ToString();
        string cachkey1 = "PaymentClaimFeesType_" + entitycode;
        string cachkey2 = "PaymentClaimFeeValue_" + entitycode;
        string cachkey3 = "PaymentSTEnable_" + entitycode;
        string userid = Convert.ToString(Session["userid"]);
        bool flag = false;
        if (Cache[cachkey1] == null || Cache[cachkey2] == null || Cache[cachkey3] == null)
        {
            ClaimProcessFeesMaster(entitycode);
        }
        string feetype = (string)Cache[cachkey1];
        string feevalue = (string)Cache[cachkey2];
        double feevalue1 = Convert.ToDouble(feevalue);
        string STEnable = (string)Cache[cachkey3];
        string claimcachekey = "CLAIMSHEADEnable_" + entitycode;
        if (Cache[claimcachekey] == null)
        {
            objEnablePayerClaimsHeadPaymentBAL.ClaimsheadroleEnable_Entity(entitycode);
        }
        bool isClaimsHeadEnable = (bool)Cache[claimcachekey];
        if (isClaimsHeadEnable)
        {
            flag = ObjOPEPaymentBAL.CheckSTTDSCalcClaimsHeadEnableRefNo(entitycode, feetype, feevalue, feevalue1, STEnable, refno,userid);
        }
        else
        {
            // flag = ObjEPaymentBAL.CheckSTTDSCalc(entitycode, feetype, feevalue, feevalue1, STEnable);
        }
        //return flag;
    }

    public void ClaimProcessFeesMaster(string entitycode)
    {
        DataTable dt = null;
        string feetype = "N";
        string feevalue = "0";
        string STEnable = "N";
        string cachkey1 = "PaymentClaimFeesType_" + entitycode;
        string cachkey2 = "PaymentClaimFeeValue_" + entitycode;
        string cachkey3 = "PaymentSTEnable_" + entitycode;
        try
        {
            dt = objClaimProcess.display(entitycode);
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                feetype = Convert.ToString(dr["FEETYPE"]);
                feevalue = Convert.ToString(dr["FEEVALUE"]);
                STEnable = Convert.ToString(dr["SERVICETAXENABLE"]);
            }
            Cache.Insert(cachkey1, feetype, null, DateTime.MaxValue, TimeSpan.FromDays(1));
            Cache.Insert(cachkey2, feevalue, null, DateTime.MaxValue, TimeSpan.FromDays(1));
            Cache.Insert(cachkey3, STEnable, null, DateTime.MaxValue, TimeSpan.FromDays(1));

        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }
    
    private void GetStatus()
    {
        objHelperBAL = new HelperBAL();

        try
        {
            System.Web.UI.WebControls.ListItem[] Tpastatus = objHelperBAL.GetTpastatus();
            ddlstatus.Items.Insert(0, "Select Status");
            foreach (System.Web.UI.WebControls.ListItem item in Tpastatus)
            {
                if ((item.Value.Equals("1")) || (item.Value.Equals("2")) || (item.Value.Equals("3")))
                {
                    ddlstatus.Items.Add(item);
                }
            }
        }
        finally
        {
            objHelperBAL = null;
        }
    }

    public void GetPreauthValidationFlag(string refno)
    {        
        objIPClaimsBAL = new ClaimsBAL();
        DataTable dt = objIPClaimsBAL.GetNonPreauthValidationCases(refno);
        hidPreauthValidation.Value = "yes";
        if (dt.Rows.Count > 0)
        {
            hidPreauthValidation.Value = "no";
        }
    }

    private void displayClaimInfo(string Refno)
    {
        string userrole = Convert.ToString(Session["userrole"]);
        string entitytype = Convert.ToString(Session["entitytype"]);
        string entitycode = Convert.ToString(Session["entitycode"]);
        objClaimBAL = new OPClaimsBAL();
        objIPClaimsBAL = new ClaimsBAL();
        objPolicyBAL = new PolicyBAL();
        objMasterTypeBAL = new MasterTypeBAL();
        objOPPreAuthBAL = new OPPreAuthBAL();
        string mastertypecode = "DCPRE";
        string masterentitycode = "HSPRINT";
        string IsDcPreauthEnable = objMasterTypeBAL.GetMasterTypeDataSet(mastertypecode, masterentitycode);
             
        DataTable odt = null;
        if ((Refno.Length < 5) || (Refno.Length > 31))
        {
            Session["msg"] = "In-Valid Ref id !!";
        }
        else
        {
            try
            {
                odt = new DataTable();
                odt = objClaimBAL.getClaimInfo(Refno);
                ShowUploadedFiles(Refno);
                string payercode = "";
                if (odt.Rows.Count > 0)
                {
                    /*Patient Information*/
                    lblCmchisType.Text = odt.Rows[0]["CMCHIS_TYPE"].ToString();
                    lblpname.Text = odt.Rows[0]["PR_NAME"].ToString();
                    lblage.Text = odt.Rows[0]["PR_AGE"].ToString();
                    lblsex.Text = odt.Rows[0]["PR_SEX"].ToString();
                    lblMembcast.Text = odt.Rows[0]["MEMBCATEGORY"].ToString();
                    lblDateOfBirth.Text = odt.Rows[0]["DATE_OF_BIRTH1"].ToString();
                    lbltpa.Text = odt.Rows[0]["PR_TPA"].ToString();
                    lblPayerZone.Text = odt.Rows[0]["TPAZONE"].ToString();
                    lblURN.Text = odt.Rows[0]["PR_TPAID"].ToString();
                    lblRationCardNo.Text = odt.Rows[0]["PR_POLNO"].ToString();

                    //Added for pmjay
                    ViewState["TPACODE"] = odt.Rows[0]["TPACODE"].ToString();                   
                    ViewState["treatingDoctorRegNo"] = odt.Rows[0]["PATIENTID"].ToString();
                    ViewState["treatingDoctorName"] = odt.Rows[0]["TREATDOCTOR"].ToString();

                    //Added by Nithya on 19/11/2014 - enrolmentType
                    if (!String.IsNullOrEmpty(odt.Rows[0]["EnrolmentType"].ToString()))
                    {
                        hidEnrolmentType.Value = odt.Rows[0]["EnrolmentType"].ToString();
                        lblEnrolmentTypeDesc.Text = odt.Rows[0]["EnrolementTypeDescDisp"].ToString();
                    }
                    else
                    {
                        hidEnrolmentType.Value = "0";
                        lblEnrolmentTypeDesc.Text = "None";
                    }
                    //Added by Nithya on 10/01/2018 - Aadhaar Seeding
                    lblAadhaarSeeding.Text = odt.Rows[0]["AADHAARSEEDING"].ToString() == "Y" ? "Yes" : "No";
                    hidAadhaarSeeding.Value = Convert.ToString(odt.Rows[0]["AadhaarSeeding"]).Trim();
                    //Added by Karthick Aadhar Card No on 19/01/2015
                    LblAadharCardNo.Text = odt.Rows[0]["AADHAR_CARD_NO"].ToString();
                    // previous claims start.

                    string cardno = odt.Rows[0]["PR_POLNO"].ToString();
                    string tpaid = odt.Rows[0]["PR_TPAID"].ToString();
                    //if (cardno.Length > 3 || tpaid.Length > 3)
                    //{
                    //    a_ViewClaims.Visible = true;
                    //    string[] charArr = new string[] { "~", "!", "@", "#", "$", "%", "^", "&", "*", "(", ")", "_", "+", "}", "{", ":", "?", ">", "<", "`", "-", "=", "]", "[", "'", ";", "/", ".", ",", " " };
                    //    for (int i = 0; i < charArr.Length; i++)
                    //    {
                    //        if (cardno.Contains(charArr[i]))
                    //        {
                    //            cardno = cardno.Replace(charArr[i], "");
                    //        }
                    //        if (tpaid.Contains(charArr[i]))
                    //        {
                    //            tpaid = tpaid.Replace(charArr[i], "");
                    //        }
                    //    }
                    //    a_ViewClaims.HRef = "~/OP_Payer/OP_PayerMemberPreauthClaimData.aspx?cardno=" + cardno + "&membid=" + tpaid;
                    //}

                    // previous claims end.

                    // Internal Message Box Image  
                    string intmsg_lastpostedby = "";
                    string intmsg_status = "";
                    string hids = "";
                    string patient_name = "";
                    string userID = "";
                    intmsg_lastpostedby = odt.Rows[0]["INT_MSG_LASTPOSTEDBY"].ToString();
                    intmsg_status = odt.Rows[0]["INT_MSG_STATUS"].ToString();
                    hids = odt.Rows[0]["CLAIM_HIST_TABLE_SZ"].ToString();
                    patient_name = odt.Rows[0]["pr_name"].ToString();
                    userID = Convert.ToString(Session["userid"]);
                    //a_intMessages.HRef = "OP_TPAInternalMail.aspx?refno=" + QueryStringModule.EncryptParam("refno", Refno) + "&patientname=" + QueryStringModule.EncryptParam("patientname", patient_name) + "&hid=" + QueryStringModule.EncryptParam("hid", hids) + "&type=" + QueryStringModule.EncryptParam("type", "OPCLAIMS");
                    ViewState["MsgURL"] = "OP_TPAInternalMail.aspx?refno=" + QueryStringModule.EncryptParam("refno", Refno) + "&patientname=" + QueryStringModule.EncryptParam("patientname", patient_name) + "&hid=" + QueryStringModule.EncryptParam("hid", hids) + "&type=" + QueryStringModule.EncryptParam("type", "OPCLAIMS");

                    if (intmsg_lastpostedby.Length > 2)
                    {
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
                        ViewState["NOMSG"] = "N";
                    }
                    else
                    {
                        ViewState["NOMSG"] = "Y";
                        ImgInternalmsg.Src = "~/images/ReadMail.gif";
                    }
                    intmsg_lastpostedby = null;
                    intmsg_status = null;
                    if (userrole.Trim().Equals("Viewer") || userrole.Trim().Equals("PreAuthorizer")) // Karthick changed on flagging 15-04-2014
                    {
                        //a_intMessages.Visible = false; // Karthick changed on flagging 15-04-2014
                        ImgInternalmsg.Visible = false;
                    }




                    lblMaritalStatus.Text = odt.Rows[0]["MARITAL_STATUS"].ToString();
                    string isChild = odt.Rows[0]["IS_CHILD"].ToString();
                    if (isChild.Equals("False"))
                    {
                        lblChildYesNo.Text = "No";
                    }
                    else
                    {
                        lblChildYesNo.Text = "Yes";
                    }
                    Lblprovider.Text = odt.Rows[0]["DCNAME"].ToString();
                    string hospaddress = odt.Rows[0]["HNO"].ToString() + "," + odt.Rows[0]["LOC"].ToString() + System.Environment.NewLine + odt.Rows[0]["STREET"].ToString() + "-" + odt.Rows[0]["AREACODE"].ToString() + System.Environment.NewLine + odt.Rows[0]["PHONE1"].ToString() + "," + odt.Rows[0]["PHONE2"].ToString();
                    Lblprovider.ToolTip = hospaddress;
                    LblVillage.Text = odt.Rows[0]["VILLAGE"].ToString();
                    LblDistrict.Text = odt.Rows[0]["DISTRICT"].ToString();
                    LblCity.Text = odt.Rows[0]["CITY"].ToString();
                    LblPostalCode.Text = odt.Rows[0]["POSTCODE"].ToString();
                    lblState.Text = odt.Rows[0]["STATE"].ToString();
                    lblCountry.Text = odt.Rows[0]["COUNTRY"].ToString();
                    lbladdr.Text = odt.Rows[0]["PR_ADD"].ToString();
                    lblmail.Text = odt.Rows[0]["PR_MAILID"].ToString();
                    lblmobile.Text = odt.Rows[0]["PR_MOBILE"].ToString();
                    lbl0PNo.Text = odt.Rows[0]["PATIENT_IP_NO"].ToString();
                    LblInscompname.Text = odt.Rows[0]["PR_INSCOMP"].ToString();
                    lblCardIssueDate.Text = odt.Rows[0]["CARD_ISSUE_DATE1"].ToString();
                    lblReportgDateHospital.Text = odt.Rows[0]["DATE_REPORTING_NWH1"].ToString();

                    /*Referral*/
                    lblReferalType.Text = odt.Rows[0]["REFERAL_TYPE"].ToString();
                    lblDateOfReferal.Text = odt.Rows[0]["DATE_OF_REFERAL1"].ToString();
                    lblReferalID.Text = odt.Rows[0]["REFERRER_ID"].ToString();
                    lblReferalRemarks.Text = odt.Rows[0]["REFERRER_REMARKS"].ToString();
                    lbldoctor.Text = odt.Rows[0]["REF_DOCTOR"].ToString();
                    lbldoctorRegno.Text = odt.Rows[0]["DOCTORREGNO"].ToString();
                    // OPPreAuthBAL objOPPreAuthBAL = new OPPreAuthBAL();
                    lblDCName.Text = odt.Rows[0]["REF_HOSPNAME"].ToString(); //objOPPreAuthBAL.GetHospitalName(odt.Rows[0]["REF_HOSPCODE"].ToString());
                    lblDCLocation.Text = odt.Rows[0]["REF_HOSPCODE_LOC"].ToString();
                    lblDCAddress.Text = odt.Rows[0]["REF_HOSPCODE_ADD"].ToString();
                    lblDCContactNo.Text = odt.Rows[0]["REF_HOSPCODE_PHNO"].ToString();


                    /*Patient Medical Details*/
                    lblaail.Text = odt.Rows[0]["ADAILMENT"].ToString();
                    lbldurpail.Text = odt.Rows[0]["DURADALIMENT"].ToString();
                    lblrcf.Text = odt.Rows[0]["RELAVENTCLINFIND"].ToString();

                    /*Diagnosis*/
                    lbltreatingdoc.Text = odt.Rows[0]["TREATDOCTOR"].ToString();
                    lbltreatdcoregno.Text = odt.Rows[0]["DOCTORREGNO"].ToString();
                    lblprodiag.Text = odt.Rows[0]["EARHISOFAILMENT"].ToString();
                    lblICD4.Text = odt.Rows[0]["ICD4"].ToString();
                    /*Diagnostic Service Details*/
                    //lblDCName.Text = odt.Rows[0]["HOSPNAME"].ToString();
                    lblDCLocation.Text = odt.Rows[0]["REF_HOSPCODE_LOC"].ToString();
                    lblDCAddress.Text = odt.Rows[0]["REF_HOSPCODE_ADD"].ToString();
                    lblDCContactNo.Text = odt.Rows[0]["REF_HOSPCODE_PHNO"].ToString();
                    //Added by Nithya on 29/05/2017
                    ViewState["DCCODE"] = odt.Rows[0]["DCCODE"].ToString();
                    ViewState["PACKAGE_PRO"] = odt.Rows[0]["PACKAGE_PRO"].ToString();
                    string pkgrate = ""; double totalPackageRate = 0;
                    if (odt.Rows[0]["PACKAGE_PRO"].ToString().Length > 2)
                    {
                        ViewState["PACKAGE_RATE"] = odt.Rows[0]["PACKAGE_RATE"].ToString();
                        pkgrate += odt.Rows[0]["PACKAGE_PRO"].ToString() + " : " + odt.Rows[0]["PACKAGE_RATE"].ToString();
                        double resultRate = 0;
                        if (Double.TryParse(odt.Rows[0]["PACKAGE_RATE"].ToString(), out resultRate))
                        {
                            totalPackageRate = resultRate;
                        }
                    }
                    if (odt.Rows[0]["PACKAGE_PROC2"].ToString().Length > 2)
                    {
                        ViewState["PACKAGE_PROC2"] = odt.Rows[0]["PACKAGE_PROC2"].ToString();
                        ViewState["PACKAGE_RATE2"] = odt.Rows[0]["PACKAGE_RATE2"].ToString();
                        pkgrate += "<br />" + odt.Rows[0]["PACKAGE_PROC2"].ToString() + " : " + odt.Rows[0]["PACKAGE_RATE2"].ToString();
                        double resultRate = 0;
                        if (Double.TryParse(odt.Rows[0]["PACKAGE_RATE2"].ToString(), out resultRate))
                        {
                            totalPackageRate += resultRate;
                        }
                    }
                    if (odt.Rows[0]["PACKAGE_PROC3"].ToString().Length > 2)
                    {
                        ViewState["PACKAGE_PROC3"] = odt.Rows[0]["PACKAGE_PROC3"].ToString();
                        ViewState["PACKAGE_RATE3"] = odt.Rows[0]["PACKAGE_RATE3"].ToString();
                        pkgrate += "<br />" + odt.Rows[0]["PACKAGE_PROC3"].ToString() + " : " + odt.Rows[0]["PACKAGE_RATE3"].ToString();
                        double resultRate = 0;
                        if (Double.TryParse(odt.Rows[0]["PACKAGE_RATE3"].ToString(), out resultRate))
                        {
                            totalPackageRate += resultRate;
                        }
                    }
                    if (odt.Rows[0]["PACKAGE_PROC4"].ToString().Length > 2)
                    {
                        ViewState["PACKAGE_PROC4"] = odt.Rows[0]["PACKAGE_PROC4"].ToString();
                        ViewState["PACKAGE_RATE4"] = odt.Rows[0]["PACKAGE_RATE4"].ToString();
                        pkgrate += "<br />" + odt.Rows[0]["PACKAGE_PROC4"].ToString() + " : " + odt.Rows[0]["PACKAGE_RATE4"].ToString();
                        double resultRate = 0;
                        if (Double.TryParse(odt.Rows[0]["PACKAGE_RATE4"].ToString(), out resultRate))
                        {
                            totalPackageRate += resultRate;
                        }
                    }
                    if (odt.Rows[0]["PACKAGE_PROC5"].ToString().Length > 2)
                    {
                        ViewState["PACKAGE_PROC5"] = odt.Rows[0]["PACKAGE_PROC5"].ToString();
                        ViewState["PACKAGE_RATE5"] = odt.Rows[0]["PACKAGE_RATE5"].ToString();
                        pkgrate += "<br />" + odt.Rows[0]["PACKAGE_PROC5"].ToString() + " : " + odt.Rows[0]["PACKAGE_RATE5"].ToString();
                        double resultRate = 0;
                        if (Double.TryParse(odt.Rows[0]["PACKAGE_RATE5"].ToString(), out resultRate))
                        {
                            totalPackageRate += resultRate;
                        }
                    }
                    if (odt.Rows[0]["PACKAGE_PROC6"].ToString().Length > 2)
                    {
                        ViewState["PACKAGE_PROC6"] = odt.Rows[0]["PACKAGE_PROC6"].ToString();
                        ViewState["PACKAGE_RATE6"] = odt.Rows[0]["PACKAGE_RATE6"].ToString();
                        pkgrate += "<br />" + odt.Rows[0]["PACKAGE_PROC6"].ToString() + " : " + odt.Rows[0]["PACKAGE_RATE6"].ToString();
                        double resultRate = 0;
                        if (Double.TryParse(odt.Rows[0]["PACKAGE_RATE6"].ToString(), out resultRate))
                        {
                            totalPackageRate += resultRate;
                        }
                    }
                    if (odt.Rows[0]["PACKAGE_PROC7"].ToString().Length > 2)
                    {
                        ViewState["PACKAGE_PROC7"] = odt.Rows[0]["PACKAGE_PROC7"].ToString();
                        ViewState["PACKAGE_RATE7"] = odt.Rows[0]["PACKAGE_RATE7"].ToString();
                        pkgrate += "<br />" + odt.Rows[0]["PACKAGE_PROC7"].ToString() + " : " + odt.Rows[0]["PACKAGE_RATE7"].ToString();
                        double resultRate = 0;
                        if (Double.TryParse(odt.Rows[0]["PACKAGE_RATE7"].ToString(), out resultRate))
                        {
                            totalPackageRate += resultRate;
                        }
                    }
                    if (odt.Rows[0]["PACKAGE_PROC8"].ToString().Length > 2)
                    {
                        ViewState["PACKAGE_PROC8"] = odt.Rows[0]["PACKAGE_PROC8"].ToString();
                        ViewState["PACKAGE_RATE8"] = odt.Rows[0]["PACKAGE_RATE8"].ToString();
                        pkgrate += "<br />" + odt.Rows[0]["PACKAGE_PROC8"].ToString() + " : " + odt.Rows[0]["PACKAGE_RATE8"].ToString();
                        double resultRate = 0;
                        if (Double.TryParse(odt.Rows[0]["PACKAGE_RATE8"].ToString(), out resultRate))
                        {
                            totalPackageRate += resultRate;
                        }
                    }
                    if (odt.Rows[0]["PACKAGE_PROC9"].ToString().Length > 2)
                    {
                        ViewState["PACKAGE_PROC9"] = odt.Rows[0]["PACKAGE_PROC9"].ToString();
                        ViewState["PACKAGE_RATE9"] = odt.Rows[0]["PACKAGE_RATE9"].ToString();
                        pkgrate += "<br />" + odt.Rows[0]["PACKAGE_PROC9"].ToString() + " : " + odt.Rows[0]["PACKAGE_RATE9"].ToString();
                        double resultRate = 0;
                        if (Double.TryParse(odt.Rows[0]["PACKAGE_RATE9"].ToString(), out resultRate))
                        {
                            totalPackageRate += resultRate;
                        }
                    }
                    if (odt.Rows[0]["PACKAGE_PROC10"].ToString().Length > 2)
                    {
                        ViewState["PACKAGE_PROC10"] = odt.Rows[0]["PACKAGE_PROC10"].ToString();
                        ViewState["PACKAGE_RATE10"] = odt.Rows[0]["PACKAGE_RATE10"].ToString();
                        pkgrate += "<br />" + odt.Rows[0]["PACKAGE_PROC10"].ToString() + " : " + odt.Rows[0]["PACKAGE_RATE10"].ToString();
                        double resultRate = 0;
                        if (Double.TryParse(odt.Rows[0]["PACKAGE_RATE10"].ToString(), out resultRate))
                        {
                            totalPackageRate += resultRate;
                        }
                    }

                    hidTotalPackageRate.Value = totalPackageRate.ToString();
                    lblPackageRate.Text = pkgrate;
                    lbltcost.Text = odt.Rows[0]["TREATMENTCOST"].ToString();
                    lblcinwords.Text = odt.Rows[0]["TCINWORDS"].ToString();
                    lblremarks.Text = odt.Rows[0]["PROVIDER_REMARKS"].ToString();
                    txtTreatmentCost.Text = odt.Rows[0]["BILLTOT"].ToString();
                    txtTreatmentcostinwords.Value = odt.Rows[0]["TCINWORDS"].ToString();
                    /*PreAuth-Approval Details*/

                    lblPreauthAppAmt.Text = odt.Rows[0]["TOTALAPPAMOUNT"].ToString();
                    lblStatus.Text = odt.Rows[0]["PREAUTHSTATUS"].ToString();
                    lblPayerRemarks.Text = odt.Rows[0]["REMARKS"].ToString();
                    if (IsDcPreauthEnable.Equals("NO"))
                    {

                        //string AdmDate = odt.Rows[0]["ADATE1"].ToString();
                        if (odt.Columns.Contains("ClaimAdmissiondate"))
                        {
                            string AdmDate = odt.Rows[0]["ClaimAdmissiondate"].ToString();
                            txtFromDate.Value = AdmDate;
                            lbladate.Text = AdmDate;
                        }
                    }
                    else
                    {
                        string AdmDate = odt.Rows[0]["CLAIMADATE"].ToString();
                        txtFromDate.Value = AdmDate == "" ? odt.Rows[0]["ADATE1"].ToString() : "";
                        lbladate.Text = odt.Rows[0]["ADATE1"].ToString();
                    }
                    lblreqtypeh.Text = odt.Rows[0]["HOSPREQUEST"].ToString();
                    lbltreatingdoc.Text = odt.Rows[0]["TREATDOCTOR"].ToString();
                    lbltreatdcoregno.Text = odt.Rows[0]["DOCTORREGNO1"].ToString();
                    //if (hid > 0)
                    //{
                    txtProviderRemarks.Text = odt.Rows[0]["PROVIDEREMARKS"].ToString();
                
                    //FillHistoryUploadFiles(refno, hid);

                    DataTable HistoryGVDt = new DataTable();
                    HistoryGVDt = objClaimBAL.GetOPClaimHistory(Refno);
                    HistoryGridView.DataSource = HistoryGVDt;
                    HistoryGridView.DataBind();

                    txtClaimNo.Text = Refno;
                    txtClaimNo.Enabled = false;
                    //txtTotCalimedAmt.Text = odt.Rows[0]["APPAMOUNT"].ToString();

                    lblCurrentStatus.Text = odt.Rows[0]["CLAIMSTATUS"].ToString();

                    if (userrole.ToLower().Contains("preauth") && lblCurrentStatus.Text.Equals("SUBMITTED")) //added by nithya
                    {
                        TR_TreatmentCost.Visible = false;
                        TR_Approver.Visible = false;
                        TR_ApproverHead.Visible = false;
                        TR_ProviderRemarks.Visible = false;
                    }

                    //* added on 08/12/2012 
                    if (entitytype.Equals("D") || entitytype.Equals("H"))
                    {
                        TR_PackageBuffer.Visible = false;
                        TR72.Visible = false;
                        Tr_dcname.Visible = false;
                        TR_PayerProcess.Visible = true;
                        ddlstatus.Visible = false;
                        lblPayerProcessRemarks.Text = "Payer Remarks";
                        lblPayerProcessTdHD.Text = "Payer/TPA Approved Details";
                        if (odt.Rows[0]["FINALDIAG"].ToString().Length > 3)
                        {
                            Tr_finalDiagnosis.Visible = true;
                            TextFinalDiag.Text = odt.Rows[0]["FINALDIAG"].ToString();
                        }
                        if (odt.Rows[0]["APVR_STATUS1"].ToString().Length > 0)
                        {
                            //TR_PayerProcess.Visible = true;
                            //ddlstatus.Visible = false;
                            //lblPayerProcessRemarks.Text = "Payer Remarks";
                            //lblPayerProcessTdHD.Text = "Payer/TPA Approved Details";

                            txtappamount.Text = odt.Rows[0]["APVR_AMT1"].ToString();
                            txtappinwords.Value = odt.Rows[0]["APVR_AMTWORDS1"].ToString();
                            TxtValidatorRemarks.Text = odt.Rows[0]["APVR_REMARKS1"].ToString();
                            lblCurrentStatus.Text = odt.Rows[0]["APVR_STATUS1"].ToString();
                        }
                        if (odt.Rows[0]["CMO_STATUS1"].ToString().Length > 0)
                        {
                            //TR_PayerProcess.Visible = true;
                            //ddlstatus.Visible = false;
                            //lblPayerProcessRemarks.Text = "Payer Remarks";
                            //lblPayerProcessTdHD.Text = "Payer/TPA Approved Details";

                            txtappamount.Text = odt.Rows[0]["CMO_AMT1"].ToString();
                            txtappinwords.Value = odt.Rows[0]["CMO_AMTWORDS1"].ToString();
                            TxtValidatorRemarks.Text = odt.Rows[0]["CMO_REMARKS1"].ToString();
                            lblCurrentStatus.Text = odt.Rows[0]["CMO_STATUS1"].ToString();
                        }
                        if(odt.Rows[0]["CLAIMHEAD_AMT"].ToString().Length>0)
                        {
                            //TR_PayerProcess.Visible = true;
                            //ddlstatus.Visible = false;
                            //lblPayerProcessRemarks.Text = "Payer Remarks";
                            //lblPayerProcessTdHD.Text = "Payer/TPA Approved Details";

                            TxtValidatorRemarks.Text = odt.Rows[0]["CLAIMHEAD_REMARKS"].ToString();
                            txtappamount.Text = odt.Rows[0]["CLAIMHEAD_AMT"].ToString();
                            txtappinwords.Value = odt.Rows[0]["CLAIMHEAD_AMTWORDS"].ToString();
                            lblCurrentStatus.Text = odt.Rows[0]["CLAIMHEAD_STATUS"].ToString();
                        }
                    }
                    else if(entitytype.Equals("T"))
                    {
                        if (cardno.Length > 3 || tpaid.Length > 3)
                        {
                            a_ViewClaims.Visible = true;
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
                        }
                        TR_TreatmentCost.Visible = true;
                        if (IsDcPreauthEnable.Equals("NO"))
                        {
                            txtFromDate.Value = lbladate.Text.Trim();
                        }
                        else
                        {
                            txtFromDate.Value = odt.Rows[0]["CLAIMADATE"].ToString().Trim();
                        }
                        
                        txtTreatmentCost.Text = odt.Rows[0]["BILLTOT"].ToString();
                        txtTreatmentcostinwords.Value = odt.Rows[0]["TCINWORDS"].ToString();
                        if (odt.Rows[0]["FINALDIAG"].ToString().Length > 3)
                        {
                            Tr_finalDiagnosis.Visible = true;
                            TextFinalDiag.Text = odt.Rows[0]["FINALDIAG"].ToString();
                        }                        
                        if (userrole.ToLower().Contains("validator"))
                        {
                            
                            tr_remarks.Visible = true;
                            txtTotCalimedAmt.Visible = true;                                            // clarify     
                            //txtTotCalimedAmt.Text = odt.Rows[0]["APPAMOUNT"].ToString();                // clarify

                            if (odt.Rows[0]["CLAIMVAL_REMRKS"].ToString() != "")
                            {
                                TxtValidatorRemarks.Text = odt.Rows[0]["claimvalremrks"].ToString();
                            }

                            if (odt.Rows[0]["APVR_STATUS1"].ToString().Length > 3)
                            {
                                TR_Approver.Visible = true;
                                lblAppAmtHist.Text = odt.Rows[0]["APVR_AMT1"].ToString();
                                lblAppAmtWordHist.Text = odt.Rows[0]["APVR_AMTWORDS1"].ToString();
                                
                                lblApproverStatus.Text = odt.Rows[0]["APVR_STATUS1"].ToString();
                                lblAppRemarkHist.Text = odt.Rows[0]["APVR_REMARKS1"].ToString();
                                llblappname.Visible = true;
                                llblappname.Text = "Processed By: " + odt.Rows[0]["APVR_BY1"].ToString() + " at Time : " + odt.Rows[0]["APVR_TIME1"].ToString();
                            }
                            if (odt.Rows[0]["claimvalidatorid"].ToString() != "")
                            {
                                TR_Validator.Visible = true;
                                tr_remarks.Visible = false;
                                lblValidatnRemark.Text = odt.Rows[0]["claimvalremrks"].ToString();
                                lblValidateOn.Text = " Validated By " + odt.Rows[0]["claimvalidatorid"].ToString() + " On Time: " + odt.Rows[0]["CLAIMvaltime"].ToString();
                                BtnClaimSubmit.Visible = false;
                            }

                            objEnablePayerValidatorRoleBAL = new EnablePayerValidatorRoleBAL();
                            string cachekey = "VRoleEnable_" + entitycode;
                            if (Cache[cachekey] == null)
                            {
                                //PowerUser.isvroleEnable_Entity(entitycode);
                                objEnablePayerValidatorRoleBAL.isvroleEnable_Entity(entitycode);
                            }
                            bool isvalREnable = (bool)Cache[cachekey];
                            if (isvalREnable)
                            {
                                BtnClaimSubmit.Visible = true;
                            }
                            else
                            {
                                BtnClaimSubmit.Visible = false;
                            }
                        }
                        else if (userrole.Equals("Approver"))
                        {
                            TR_Validator.Visible = true;
                            lblValidatnRemark.Text = odt.Rows[0]["claimvalremrks"].ToString();
                            lblValidateOn.Text = " Validated By " + odt.Rows[0]["claimvalidatorid"].ToString() + " On Time: " + odt.Rows[0]["CLAIMvaltime"].ToString();

                            txtTotCalimedAmt.Visible = true;
                            //txtTotCalimedAmt.Text = odt.Rows[0]["APPAMOUNT"].ToString();               // clarify         
                            if (odt.Rows[0]["APVR_TIME1"].ToString().Length > 0)
                            {
                                BtnClaimSubmit.Visible = false;
                                txtappamount.Text = odt.Rows[0]["APVR_AMT1"].ToString();
                                txtappinwords.Value = odt.Rows[0]["APVR_AMTWORDS1"].ToString();

                                ddlstatus.Enabled = false;
                                lblCurrentStatus.Visible = true;
                                lblCurrentStatus.Text = odt.Rows[0]["APVR_STATUS1"].ToString();

                                TxtValidatorRemarks.Text = odt.Rows[0]["APVR_REMARKS1"].ToString();
                                lblCurrentStatus.Visible = true;
                            }
                            
                            
                            if (odt.Rows[0]["APVR_STATUS1"].ToString().Length > 3)
                            {
                                TR_Approver.Visible = true;
                                lblAppAmtHist.Text = odt.Rows[0]["APVR_AMT1"].ToString();
                                lblAppAmtWordHist.Text = odt.Rows[0]["APVR_AMTWORDS1"].ToString();
                                 
                                lblApproverStatus.Text = odt.Rows[0]["APVR_STATUS1"].ToString();
                                lblAppRemarkHist.Text = odt.Rows[0]["APVR_REMARKS1"].ToString();
                                llblappname.Visible = true;
                                llblappname.Text = "Processed By: " + odt.Rows[0]["APVR_BY1"].ToString() + " at Time : " + odt.Rows[0]["APVR_TIME1"].ToString();
                            }
                        }
                        else if (userrole.Equals("Claims Head RTPCR"))
                        {
                            lblValidatnRemark.Text = odt.Rows[0]["claimvalremrks"].ToString();
                            lblValidateOn.Text = " Validated By " + odt.Rows[0]["claimvalidatorid"].ToString() + " On Time: " + odt.Rows[0]["CLAIMvaltime"].ToString();
                            if (odt.Rows[0]["APVR_TIME1"].ToString().Length > 0)
                            {
                                lblAppAmtHist.Text = odt.Rows[0]["APVR_AMT1"].ToString();
                                lblAppAmtWordHist.Text = odt.Rows[0]["APVR_AMTWORDS1"].ToString();
                                lblApproverStatus.Text = odt.Rows[0]["APVR_STATUS1"].ToString();
                                lblAppRemarkHist.Text = odt.Rows[0]["APVR_REMARKS1"].ToString();
                            }
                        }
                        else if (userrole.Equals("CMO"))
                        {
                            lblValidatnRemark.Text = odt.Rows[0]["claimvalremrks"].ToString();
                            lblValidateOn.Text = " Validated By " + odt.Rows[0]["claimvalidatorid"].ToString() + " On Time: " + odt.Rows[0]["CLAIMvaltime"].ToString();


                            txtTotCalimedAmt.Visible = true;                                            // clarify     
                            //txtTotCalimedAmt.Text = odt.Rows[0]["APPAMOUNT"].ToString();                // clarify

                            lblAppAmtHist.Text = odt.Rows[0]["APVR_AMT1"].ToString();
                            lblAppAmtWordHist.Text = odt.Rows[0]["APVR_AMTWORDS1"].ToString();
                            HidTxtAmtWords.Value = odt.Rows[0]["APVR_AMTWORDS1"].ToString();
                            lblApproverStatus.Text = odt.Rows[0]["APVR_STATUS1"].ToString();
                            lblAppRemarkHist.Text = odt.Rows[0]["APVR_REMARKS1"].ToString();
                            if (odt.Rows[0]["APVR_STATUS1"].ToString().Length > 3)
                            {
                                BtnClaimSubmit.Visible = true;
                            }
                            else
                            {
                                BtnClaimSubmit.Visible = false;
                            }

                            llblappname.Visible = true;
                            llblappname.Text = "Processed By: " + odt.Rows[0]["APVR_BY1"].ToString() + " at Time : " + odt.Rows[0]["APVR_TIME1"].ToString();


                            if (odt.Rows[0]["CMO_TIME1"].ToString().Length > 3)
                            {
                                BtnClaimSubmit.Visible = false;
                                lblCurrentStatus.Visible = true;
                                lblCurrentStatus.Text = odt.Rows[0]["CMO_STATUS1"].ToString();
                                lblCMOAppAmt.Text = odt.Rows[0]["CMO_AMT1"].ToString();
                                lblCMOAppAmtWords.Text = odt.Rows[0]["CMO_AMTWORDS1"].ToString();
                                lblstatuscmo.Text = odt.Rows[0]["CMO_STATUS1"].ToString();
                                if (odt.Rows[0]["CMO_STATUS1"].ToString() != "")
                                {
                                    txtappamount.Text = odt.Rows[0]["CLAIMAPPAMOUNT1"].ToString();
                                    txtappinwords.Value = odt.Rows[0]["CLAIMAPPAMTINWORDS"].ToString();
                                }
                            }
                            else
                            {
                                txtappamount.Text = "";
                                txtappinwords.Value = "";
                            }

                            TxtValidatorRemarks.Text = odt.Rows[0]["CMO_REMARKS1"].ToString();

                            if (odt.Rows[0]["CMO_TIME1"].ToString() != "")
                            {
                                TR_CMO.Visible = false;
                            }
                            if (odt.Rows[0]["CMO_STATUS1"].ToString().Length > 3)
                            {
                                TR_CMO.Visible = true;
                                lblCMOAppAmt.Text = odt.Rows[0]["CMO_AMT1"].ToString();
                                lblCMOAppAmtWords.Text = odt.Rows[0]["CMO_AMTWORDS1"].ToString();
                                lblstatuscmo.Text = odt.Rows[0]["CMO_STATUS1"].ToString();
                                TxtCMORem.Text = odt.Rows[0]["CMO_REMARKS1"].ToString();
                                lblCmoBY.Visible = true;
                                lblCmoBY.Text = "Processed By: " + odt.Rows[0]["CMO_BY1"].ToString() + " at Time : " + odt.Rows[0]["CMO_TIME1"].ToString();
                            }
                            if (odt.Rows[0]["CLAIMHEAD_STATUS"].ToString().Length > 3)
                            {
                                BtnClaimSubmit.Visible = false;
                                TR_PayerProcess.Visible = false;

                                txtappamount.Text = odt.Rows[0]["CLAIMAPPAMOUNT1"].ToString();
                                txtappinwords.Value = odt.Rows[0]["CLAIMAPPAMTINWORDS"].ToString();

                                lblClaimHeadRem.Text = odt.Rows[0]["CLAIMHEAD_REMARKS"].ToString();
                                LBLClaimHeadStatus.Text = odt.Rows[0]["CLAIMHEAD_STATUS"].ToString();
                                lblClaimHeadAmt.Text = odt.Rows[0]["CLAIMHEAD_AMT"].ToString();
                                lblClaimHeadWords.Text = odt.Rows[0]["CLAIMHEAD_AMTWORDS"].ToString();
                                //  lblClaimsheadRemamt.Text = "";
                                if (odt.Rows[0]["CLAIMHEAD_TIME"].ToString() != "")
                                {
                                    TR_ClaimsHead.Visible = true;

                                }
                                lblChBy.Visible = true;
                                lblChBy.Text = "Processed By: " + odt.Rows[0]["CLAIMHEAD_BY"].ToString() + " at Time : " + odt.Rows[0]["CLAIMHEAD_TIME"].ToString();               
                            }
                            else
                            {
                                BtnClaimSubmit.Visible = true;
                            }

                        }
                        else if (userrole.Equals("Claims Head"))
                        {
                            

                            lblValidatnRemark.Text = odt.Rows[0]["claimvalremrks"].ToString();
                            lblValidateOn.Text = " Validated By " + odt.Rows[0]["claimvalidatorid"].ToString() + " On Time: " + odt.Rows[0]["CLAIMvaltime"].ToString();

                            //txtappamount.Text = odt.Rows[0]["CLAIMAPPAMOUNT1"].ToString();
                            //txtappinwords.Value = odt.Rows[0]["CLAIMAPPAMTINWORDS"].ToString();
                            txtTotCalimedAmt.Visible = true;                                           // clarify     
                            //txtTotCalimedAmt.Text = odt.Rows[0]["APPAMOUNT"].ToString();               // clarify         

                            lblAppAmtHist.Text = odt.Rows[0]["APVR_AMT1"].ToString();
                            lblAppAmtWordHist.Text = odt.Rows[0]["APVR_AMTWORDS1"].ToString();
                            HidTxtAmtWords.Value = odt.Rows[0]["APVR_AMTWORDS1"].ToString();
                            lblApproverStatus.Text = odt.Rows[0]["APVR_STATUS1"].ToString();
                            lblAppRemarkHist.Text = odt.Rows[0]["APVR_REMARKS1"].ToString();
                            llblappname.Visible = true;
                            llblappname.Text = "Processed By: " + odt.Rows[0]["APVR_BY1"].ToString() + " at Time : " + odt.Rows[0]["APVR_TIME1"].ToString();
                            
                            if (odt.Rows[0]["APVR_STATUS1"].ToString().Length > 3)
                            {
                                BtnClaimSubmit.Visible = true;
                            }
                            else
                            {
                                BtnClaimSubmit.Visible = false;
                            }

                            if (odt.Rows[0]["CMO_STATUS1"].ToString().Length > 3)
                            {
                                TR_CMO.Visible = true;
                                lblCMOAppAmt.Text = odt.Rows[0]["CMO_AMT1"].ToString();
                                lblCMOAppAmtWords.Text = odt.Rows[0]["CMO_AMTWORDS1"].ToString();
                                lblstatuscmo.Text = odt.Rows[0]["CMO_STATUS1"].ToString();
                                TxtCMORem.Text = odt.Rows[0]["CMO_REMARKS1"].ToString();
                                lblCmoBY.Visible = true;
                                lblCmoBY.Text = "Processed By: " + odt.Rows[0]["CMO_BY1"].ToString() + " at Time : " + odt.Rows[0]["CMO_TIME1"].ToString();
                            }
                            TxtValidatorRemarks.Text = odt.Rows[0]["CLAIMHEAD_REMARKS"].ToString();
                            if (odt.Rows[0]["CLAIMHEAD_STATUS"].ToString().Length > 3)
                            {
                                TR_PayerProcess.Visible = false;

                                txtappamount.Text = odt.Rows[0]["CLAIMAPPAMOUNT1"].ToString();
                                txtappinwords.Value = odt.Rows[0]["CLAIMAPPAMTINWORDS"].ToString();

                                lblClaimHeadRem.Text = odt.Rows[0]["CLAIMHEAD_REMARKS"].ToString();
                                LBLClaimHeadStatus.Text = odt.Rows[0]["CLAIMHEAD_STATUS"].ToString();
                                lblClaimHeadAmt.Text = odt.Rows[0]["CLAIMHEAD_AMT"].ToString();
                                lblClaimHeadWords.Text = odt.Rows[0]["CLAIMHEAD_AMTWORDS"].ToString();
                                //  lblClaimsheadRemamt.Text = "";
                                if (odt.Rows[0]["CLAIMHEAD_TIME"].ToString() != "")
                                {
                                    TR_ClaimsHead.Visible = true;

                                }
                                lblChBy.Visible = true;
                                lblChBy.Text = "Processed By: " + odt.Rows[0]["CLAIMHEAD_BY"].ToString() + " at Time : " + odt.Rows[0]["CLAIMHEAD_TIME"].ToString();               

                            }
                            else
                            {
                                txtappamount.Text = "";
                                txtappinwords.Value = "";
                            }

                            string cachekey = "CLAIMSHEADEnable_" + entitycode;
                            if (Cache[cachekey] == null)
                            {
                                objIPClaimsBAL.ClaimsHeadRoleEnable_Entity(entitycode);
                            }
                            bool isClaimsHeadEnable = (bool)Cache[cachekey];
                            if (isClaimsHeadEnable)
                            {
                                BtnClaimSubmit.Visible = true;
                                btnProcess.Visible = false;
                            }
                            else
                            {
                                BtnClaimSubmit.Visible = false;
                                btnProcess.Visible = false;
                            }
                        }
                        else if (userrole.Equals("Viewer"))
                        {
                            TR_ApproverHead.Visible = true;
                            llblappname.Visible = true;
                            llblappname.Text = "Processed By: " + odt.Rows[0]["APVR_BY1"].ToString() + " at Time : " + odt.Rows[0]["APVR_TIME1"].ToString();
                            lblValidatnRemark.Text = odt.Rows[0]["claimvalremrks"].ToString();
                            lblValidateOn.Text = " Validated By " + odt.Rows[0]["claimvalidatorid"].ToString() + " On Time: " + odt.Rows[0]["CLAIMvaltime"].ToString();

                            txtappamount.Text = odt.Rows[0]["CLAIMAPPAMOUNT1"].ToString();
                            txtappinwords.Value = odt.Rows[0]["CLAIMAPPAMTINWORDS"].ToString();

                            if (odt.Rows[0]["APVR_STATUS1"].ToString().Length>3)
                            {
                                TR_Approver.Visible = true;
                                lblAppAmtHist.Text = odt.Rows[0]["APVR_AMT1"].ToString();
                                lblAppAmtWordHist.Text = odt.Rows[0]["APVR_AMTWORDS1"].ToString();
                                HidTxtAmtWords.Value = odt.Rows[0]["APVR_AMTWORDS1"].ToString();
                                lblApproverStatus.Text = odt.Rows[0]["APVR_STATUS1"].ToString();
                                lblAppRemarkHist.Text = odt.Rows[0]["APVR_REMARKS1"].ToString();
                            }

                            if (odt.Rows[0]["CMO_STATUS1"].ToString().Length > 3)
                            {
                                TR_CMO.Visible = true;
                                lblCMOAppAmt.Text = odt.Rows[0]["CMO_AMT1"].ToString();
                                lblCMOAppAmtWords.Text = odt.Rows[0]["CMO_AMTWORDS1"].ToString();
                                lblstatuscmo.Text = odt.Rows[0]["CMO_STATUS1"].ToString();
                                TxtCMORem.Text = odt.Rows[0]["CMO_REMARKS1"].ToString();
                            }
                            if (odt.Rows[0]["CLAIMHEAD_STATUS"].ToString().Length > 3)
                            {
                                TR_ClaimsHead.Visible = true;
                                lblClaimHeadRem.Text = odt.Rows[0]["CLAIMHEAD_REMARKS"].ToString();
                                LBLClaimHeadStatus.Text = odt.Rows[0]["CLAIMHEAD_STATUS"].ToString();
                                lblClaimHeadAmt.Text = odt.Rows[0]["CLAIMHEAD_AMT"].ToString();
                                lblClaimHeadWords.Text = odt.Rows[0]["CLAIMHEAD_AMTWORDS"].ToString();
                            }
                        }
                        // * till here


                        //MemberBAL objMemberBAL = new MemberBAL();
                        //string[] Balance_SumAssured = objMemberBAL.CalculateSumAssured(lblRationCardNo.Text.ToString(), lblURN.Text.ToString(), odt.Rows[0]["TPACODE"].ToString(), odt.Rows[0]["ADATE"].ToString());
                        //LblMember_PolicyValid.Text = Balance_SumAssured[0];

                        //LblPreAuthCount.Text = Balance_SumAssured[4];
                        //LblClaim.Text = Balance_SumAssured[5];

                        //double claimappAmount = 0;
                        //double preauthAmount = 0;
                        //double balanceAmount = 0;
                        //if (double.TryParse(odt.Rows[0]["TOTALAPPAMOUNT"].ToString(), out preauthAmount))
                        //{ }
                        //if (double.TryParse(odt.Rows[0]["CLAIMAPPAMOUNT"].ToString(), out claimappAmount))
                        //{ }
                        //if (double.TryParse(Balance_SumAssured[3], out balanceAmount))
                        //{ }
                        //if (claimappAmount > 0)
                        //{
                        //    lblRemAmt.Text = Convert.ToString(balanceAmount + " + " + claimappAmount);
                        //    TxtHidRemAmt.Value = Convert.ToString(balanceAmount + claimappAmount);
                        //}
                        //else
                        //{
                        //    lblRemAmt.Text = Convert.ToString(balanceAmount + " + " + preauthAmount);
                        //    TxtHidRemAmt.Value = Convert.ToString(balanceAmount + preauthAmount);
                        //}

                        // Balance sum assured
                        string strRcardno = cardno;
                        string strURN = tpaid;
                        if (entitycode == TNEntitycode || entitycode == DemoTNEntitycode)
                        {
                            if (entitycode == DemoTNEntitycode)
                            {
                                cmchistnPolicyNo = DemocmchistnPolicyNo;
                                //----Live TN Scheme Balance Sum Testing-----
                            }
                            displayPolicyPackageBuffer(entitycode, Refno, strRcardno, strURN, cmchistnPolicyNo, "N");
                        }
                        else
                        {
                            string PolicyId = "";

                            string cachekey1 = "PISEnable_" + entitycode;
                            if (Cache[cachekey1] == null)
                            {
                                objEnablePayerValidatorRoleBAL.isPayerPlatformEnable(entitycode);
                            }

                            bool isPISEnable = (bool)Cache[cachekey1];
                            if (isPISEnable)
                            {
                                PolicyId = objPolicyBAL.GetMemberPolicyProductId(strRcardno, strURN, entitycode);
                                strURN = lblURN.Text;
                                displayPolicyPackageBuffer(entitycode, Refno, strRcardno, strURN, PolicyId, "Y");
                            }
                        }
                        // Balance sum assured till here
                    }

                    //Payer sum 100000

                    chkFirstSubmitTime_APVR.Checked = odt.Rows[0]["Verify_FirstPreAuthSubmit_APVR"].ToString().Equals("Y") ? true : false;
                    chkFirstSubmitTime_CMO.Checked = odt.Rows[0]["Verify_FirstPreAuthSubmit_CMO"].ToString().Equals("Y") ? true : false;
                    chkFirstSubmitTime_CH.Checked = odt.Rows[0]["Verify_FirstPreAuthSubmit_CH"].ToString().Equals("Y") ? true : false;

                    chkFirstSubmitTime_APVR.Visible = false;
                    chkFirstSubmitTime_CMO.Visible = false;
                    chkFirstSubmitTime_CH.Visible = false;
                    chkFirstSubmitTime_APVR.Enabled = false;
                    chkFirstSubmitTime_CMO.Enabled = false;
                    chkFirstSubmitTime_CH.Enabled = false;
                    if (odt.Rows[0]["FirstPreAuthSubmit1"] != DBNull.Value)
                    {
                        lblFirstSubmitTime.Text = odt.Rows[0]["FirstPreAuthSubmit1"].ToString();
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

                            chkFirstSubmitTime_APVR.Enabled = userrole.ToLower().Equals("approver") ? true : false;
                            chkFirstSubmitTime_CMO.Enabled = userrole.ToLower().Equals("cmo") ? true : false;
                            chkFirstSubmitTime_CH.Enabled = userrole.Contains("Claims Head") ? true : false;

                            chkFirstSubmitTime_APVR.Enabled = lblApproverStatus.Text.Trim().Length > 0 ? false : chkFirstSubmitTime_APVR.Enabled;
                            chkFirstSubmitTime_CMO.Enabled = lblstatuscmo.Text.Trim().Length > 0 || LBLClaimHeadStatus.Text.Trim().Length > 0 ? false : chkFirstSubmitTime_CMO.Enabled;
                            chkFirstSubmitTime_CH.Enabled = LBLClaimHeadStatus.Text.Trim().Length > 0 ? false : chkFirstSubmitTime_CH.Enabled;

                            if (userrole.ToLower().Equals("approver") || userrole.ToLower().Equals("cmo") || userrole.ToLower().Contains("claims head"))
                            {
                                chkFirstSubmitTime_APVR.Visible = true;
                                chkFirstSubmitTime_CMO.Visible = true;
                                chkFirstSubmitTime_CH.Visible = true;
                            }
                        }
                    }
                }
            }
            finally
            {
                if (odt != null) odt.Dispose();
                objClaimBAL = null;
            }
        }
    }

    private void ShowUploadedFiles(string refno)
    {
        DataTable uploadfilesdt = new DataTable();
        DataTable gridDt = new DataTable();
        DataRow dr = null;
        gridDt.Columns.Add("REFNO");
        gridDt.Columns.Add("UPLOADEDFILES");
        gridDt.Columns.Add("REMARKS");
        try
        {
            int j = 0;
            uploadfilesdt = objClaimBAL.GetOPClaimSubmissionUploadFiles(refno);
            if (uploadfilesdt.Rows.Count > 0)
            {
                for (int i = 1; i < 11; i++)
                {
                    j++;
                    if (uploadfilesdt.Rows[0][i].ToString() != "")
                    {
                        dr = gridDt.NewRow();
                        dr["REFNO"] = uploadfilesdt.Rows[0]["REFNO"].ToString();
                        dr["UPLOADEDFILES"] = uploadfilesdt.Rows[0][i].ToString();
                        dr["REMARKS"] = uploadfilesdt.Rows[0][i + 10].ToString();
                        gridDt.Rows.Add(dr);
                    }
                }
                if (gridDt.Rows.Count > 0)
                {
                    GridViewShowUploadedFiles.DataSource = gridDt;
                    GridViewShowUploadedFiles.DataBind();
                }
                else
                {
                    lblFileremarks.Visible = true;
                    lblFileremarks.Text = "There Is No upload Docs to show!!!!";
                }
                if (gridDt.Rows.Count > 1)
                {
                    TR_Download.Visible = true;
                    LbDownloadAll.Visible = true;
                }
            }
        }
        finally
        {
            if (uploadfilesdt != null)
                uploadfilesdt.Dispose();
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
            dt = objPreAuthBAL.BalanceSumInsuredWithBuffer(entitycode, refno, strRcardno, strURN, PolicyId, "OP-C", isMemberEnabled,userrole);
            if (dt.Rows.Count > 0)
            {
                lblIsPkgBuffer.Text = dt.Rows[0]["isPackageBuffer"].ToString();
                lblPolicySum.Text = dt.Rows[0]["PolicySumAssured"].ToString() + " / " + dt.Rows[0]["PackageRateBuffer"].ToString();
                lblTotalClaimed.Text = dt.Rows[0]["TotalClaimedAmount"].ToString() + " / " + txtTreatmentCost.Text.Trim();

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

                if (userrole.ToLower().Contains("approver"))
                {
                    BalanceAmount = (PolicySum + PackageBuffer) - TotalAppAmount;
                    lblPkgBuffer.Text = BalanceAmount.ToString();
                }
                else if (userrole.ToLower().Contains("cmo"))
                {
                    double appsum = 0;
                    double approverappamt = 0;
                    double cmosum = 0;
                    double cmoappamt = 0;
                    if (Double.TryParse(lblAppAmtHist.Text.Trim(), out appsum))
                    {
                        appsum = Convert.ToDouble(lblAppAmtHist.Text.Trim());
                    }

                    if (lblCurrentStatus.Text.Equals("APPROVED-CMO"))
                    {
                        BalanceAmount = (PolicySum + PackageBuffer) - TotalAppAmount;
                        lblPkgBuffer.Text = BalanceAmount.ToString();
                    }
                    else
                    {
                        BalanceAmount = ((PolicySum + PackageBuffer) - TotalAppAmount) + appsum;
                        lblPkgBuffer.Text = BalanceAmount.ToString();
                        double totclaimamt = 0;
                        if (Double.TryParse(dt.Rows[0]["TotalClaimedAmount"].ToString(), out totclaimamt))
                        {
                            totclaimamt = Convert.ToDouble(dt.Rows[0]["TotalClaimedAmount"].ToString());
                        }
                        totclaimamt = totclaimamt - appsum;
                        lblTotalClaimed.Text = totclaimamt + " / " + txtTreatmentCost.Text.Trim();
                    }
                }
                else if (userrole.ToLower().Contains("head"))
                {
                    double appsum = 0;
                    double approverappamt = 0;
                    double cmosum = 0;
                    double cmoappamt = 0;
                    double chdeduct = 0;
                    double totclaimamt = 0;
                    if (Double.TryParse(dt.Rows[0]["TotalClaimedAmount"].ToString(), out totclaimamt))
                    {
                        totclaimamt = Convert.ToDouble(dt.Rows[0]["TotalClaimedAmount"].ToString());
                    }

                    if (Double.TryParse(lblAppAmtHist.Text.Trim(), out appsum))
                    {
                        appsum = Convert.ToDouble(lblAppAmtHist.Text.Trim());
                    }

                    if (Double.TryParse(lblCMOAppAmt.Text.Trim(), out cmosum))
                    {
                        cmosum = Convert.ToDouble(lblCMOAppAmt.Text.Trim());
                    }

                    if (lblCurrentStatus.Text.Equals("APPROVED-CMO"))
                    {
                        chdeduct = cmosum;
                        lblTotalClaimed.Text = (totclaimamt - chdeduct) + " / " + txtTreatmentCost.Text.Trim();
                    }
                    else
                    {
                        chdeduct = appsum;
                        lblTotalClaimed.Text = (totclaimamt - chdeduct) + " / " + txtTreatmentCost.Text.Trim();
                    }

                    if (lblCurrentStatus.Text.Equals("APPROVED-CLAIMS HEAD") || lblCurrentStatus.Text.Equals("NEED MORE INFO-CLAIMS HEAD"))
                    {
                        BalanceAmount = (PolicySum + PackageBuffer) - TotalAppAmount;
                        lblPkgBuffer.Text = BalanceAmount.ToString();
                        lblTotalClaimed.Text = totclaimamt + " / " + txtTreatmentCost.Text.Trim();
                    }
                    else
                    {
                        BalanceAmount = ((PolicySum + PackageBuffer) - TotalAppAmount) + chdeduct;
                        lblPkgBuffer.Text = BalanceAmount.ToString();
                    }
                }
                else if (userrole.ToLower().Contains("viewer") || userrole.ToLower().Contains("validator"))
                {
                    BalanceAmount = (PolicySum + PackageBuffer) - TotalAppAmount;
                    lblPkgBuffer.Text = BalanceAmount.ToString();
                }
                //BalanceAmount = (PolicySum + PackageBuffer) - TotalAppAmount;
                //lblPkgBuffer.Text = BalanceAmount.ToString();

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
                //TR2.Visible = false;
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }


    protected void preDocument_Click(object sender, EventArgs e)
    {
        DataTable dt = new DataTable();
        objOPPreAuthBAL = new OPPreAuthBAL();
        string DP_refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
        dt = objOPPreAuthBAL.GetDCPreauth_Documents(DP_refno);
        if (dt.Rows.Count > 0)
        {
            DownloadCosolidatedFiles(dt, "OPPREAUTH", DP_refno);
        }
    }
    protected void claimDocument_Click(object sender, EventArgs e)
    {
        DataTable dt = new DataTable();
        OPClaimsBAL objOPClaimBAL = new OPClaimsBAL();
        string DP_refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
        dt = objOPClaimBAL.GetDCClaims_Documents(DP_refno);
        if (dt.Rows.Count > 0)
        {
            DownloadCosolidatedFiles(dt, "OPCLAIMS", DP_refno);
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
            
            objClaimBAL = new OPClaimsBAL();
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
                        lblmsg.Text = "The server is busy. Please download the file after sometime.";
                        return;
                    }
                }
            }

            if (filesfind == false)
            {
                lblmsg.Text = "Files Not Found to Download.";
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
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Consolidated PDF file cannot be generated... Please download individual files !!');", true);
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
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Uploaded file(s) doesn\\'t exist !!');", true);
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
    protected void btnSaveYes_AadhaarSeeding_Click(object sender, EventArgs e)
    {
        try
        {
            string userrole = Convert.ToString(Session["userrole"]).Trim();
            if (userrole.ToLower().Contains("preauth"))
            {
                saveData();
            }
            else
            {
                saveDataByCH();
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("btnSaveYes_AadhaarSeeding_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("btnSaveYes_AadhaarSeeding_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    protected void btnSaveNo_AadhaarSeeding_Click(object sender, EventArgs e)
    {
        try
        {
            //Response.Redirect("~/OP_PPN/OP_ClaimInbox.aspx");
            string userrole = Convert.ToString(Session["userRole"]);
            if (userrole.ToLower().Contains("rtpcr"))
            {
                Response.Redirect("~/OP_PPN/OP_ClaimInbox_RTPCR.aspx");
            }
            else
            {
                Response.Redirect("~/OP_PPN/OP_ClaimInbox.aspx");
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("btnSaveNo_AadhaarSeeding_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("btnSaveNo_AadhaarSeeding_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    protected void a_intMessages_Click(object sender, EventArgs e)
    {
        ViewState["NOMSG"] = "Y";
        //a_intMessages.HRef = ViewState["MsgURL"].ToString();
        string urlIntMsg = ViewState["MsgURL"].ToString();
        if (!ClientScript.IsClientScriptBlockRegistered(typeof(Page), "OpenWindow"))
            ClientScript.RegisterClientScriptBlock(typeof(Page), "OpenWindow", "window.open(\"" + urlIntMsg + "\",\"_blank\")", true);


        //Response.Redirect(ViewState["MsgURL"].ToString(),false);
    }
    protected void btnCaseWithHeld_Click(object sender, EventArgs e)
    {

        try
        {
            //ViewState["DP_refno"] = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"].ToString());
            string decrefno = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"].ToString());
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
            lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("btnCaseWithHeld_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            lblmsg.Text = Err_Text;
            appErr.Err_Log_Write("btnCaseWithHeld_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }
    #endregion
}
