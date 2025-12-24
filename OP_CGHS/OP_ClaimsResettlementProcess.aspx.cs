using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Threading;
using System.Globalization;

public partial class OP_CGHS_OP_ClaimsResettlementProcess : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    HelperBAL objhelperBAL = null;
    OPClaimsBAL objClaimsBAL = null;
    OPClaimsResettlementsInfoBO objClaimsResettlementsInfoBO = null;
    //added by Nithya on 29/01/2014
    OPEPaymentBAL ObjEPaymentBAL = new OPEPaymentBAL();
    EnablePayerClaimsHeadPaymentBAL objEnablePayerClaimsHeadPaymentBAL = null;
    ClaimProcessFeesBAL objClaimProcess = new ClaimProcessFeesBAL();
    // Added by Karthi download / upload on  23-04-2014
    UnZipFile objUnZipFile = new UnZipFile();
    DownloadBAL fBAL = new DownloadBAL(); //added by Karthick on 15-12-2014 - file upload download
    int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);
    int Uploadinmb = 0;
    bool refreshState = false;
    bool isRefresh = false;

    string cmchistnPolicyNo = "116935";
    String TNEntitycode = "T_18193";
    string DemocmchistnPolicyNo = "117670";
    String DemoTNEntitycode = "T_19671";
    PreAuthBAL objPreAuthBAL = null;
    EnablePayerValidatorRoleBAL objEnablePayerValidatorRoleBAL = null;
    PolicyBAL objPolicyBAL = null;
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
            // Added by Karthi  on  28-04-2014
            Uploadinmb = ((UploadFileMaxSize / 1024) / 1024);
            ViewState["upload_size"] = UploadFileMaxSize.ToString();
            lblMsg.Text = "";
            if (!IsPostBack)
            {
                try
                {
                    txtResetAmt.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    btnProcess.Attributes.Add("onclick", "return FinalValidate();");
                    //Button1.Attributes.Add("onclick", "JavaScript:window.close(); return false;");
                    objhelperBAL = new HelperBAL();
                    string userRole = Convert.ToString(Session["userRole"]);
                    if (userRole.ToUpper().Contains("HEAD"))
                    {
                        btnProcess.Visible = true;
                    }
                    if (Request.QueryString["refno"] != null)
                    {
                        string refno = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"].ToString());
                        if (objhelperBAL.CheckBlackList(refno))
                        {
                            Session["msg"] = "Invalid Ref No.";
                            Server.Transfer("OP_ClaimsResettlement.aspx", false);
                        }
                        else
                        {
                            string entitycode = Convert.ToString(Session["entitycode"]);
                            GetPreauthValidationFlag(refno);
                            getClaimResettlementInfo(refno, entitycode);
                            FillResettlementProcessInfo(refno);                            
                        }

                        freezeButtons(refno); //Added by Nithya on 15/5/2015 - Freeze Buttons
                    }
                }
                catch (ThreadAbortException ex)
                {
                }
                catch (HttpException ex)
                {
                    lblMsg.Text = "There seems to be an Network exception. Please inform the IT Team !! ";
                }
                catch (Exception ex)
                {
                    lblMsg.Text = "There seems to be an exception. Please inform the IT Team !! " + ex.ToString();
                }
            }
        }
    }

    private void freezeButtons(string freeze_refno)
    {
        if (freeze_refno.Length > 0)
        {
            string freeze_setting = string.Empty;
            string mastertypeEntitycode = "HSPRINT";
            string mastertypecode = "FZREF";
            MasterTypeBAL objMasterTypeBAL = new MasterTypeBAL();
            DataTable dt = objMasterTypeBAL.GetMasterTypeData(mastertypecode, mastertypeEntitycode);
            if (dt.Rows.Count > 0)
            {
                freeze_setting = dt.Rows[0]["MASTER_DATA"].ToString(); //"h,eh,dh,3";

                string[] freeze = freeze_setting.Split(',');
                foreach (string s in freeze)
                {
                    if (freeze_refno.StartsWith(s))
                    {
                        btnProcess.Visible = false;
                        return;
                    }
                }
            }
        }
    }

    public void GetPreauthValidationFlag(string refno)
    {
        ClaimsBAL objIPClaimsBAL = new ClaimsBAL();
        DataTable dt = objIPClaimsBAL.GetNonPreauthValidationCases(refno);
        hidPreauthValidation.Value = "yes";
        if (dt.Rows.Count > 0)
        {
            hidPreauthValidation.Value = "no";
        }
    }

    protected override void LoadViewState(object savedState)
    {
        object[] AllStates = (object[])savedState;
        base.LoadViewState(AllStates[0]);
        refreshState = bool.Parse(AllStates[1].ToString());
        if (Session["ISREFRESH"].ToString() != null && !string.IsNullOrEmpty(Session["ISREFRESH"].ToString()))
        {
            isRefresh = (refreshState == Convert.ToBoolean(Session["ISREFRESH"]));
        }
    }

    protected override object SaveViewState()
    {
        Session["ISREFRESH"] = refreshState;
        object[] AllStates = new object[3];
        AllStates[0] = base.SaveViewState();
        AllStates[1] = !(refreshState);
        return AllStates;
    }
    protected void btnProcess_Click(object sender, EventArgs e)
    {
        try
        {
            string pmjayDateFormat = "yyyy-MM-dd HH:mm:ss";
            string trnDate = DateTime.Now.ToString(pmjayDateFormat);
            string SaveLocationDir = fBAL.getUploadPath("OPCLAIMS"); //added by Karthick on 15-12-2014 - file upload download
            objClaimsResettlementsInfoBO = new OPClaimsResettlementsInfoBO();
            objClaimsBAL = new OPClaimsBAL();
            Double dblResetAmt = 0;
            Double dblBalAmt = 0;
            string fileName = "";
            string strDate = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss");
            strDate = strDate.Replace(":", "_");
            strDate = strDate.Replace(" ", "_");
            if (FinalValidate())
            {
                if (isRefresh == false)
                {
                    if ((fileApprovedDocs.PostedFile != null) && (fileApprovedDocs.PostedFile.ContentLength > 0))
                    {
                        fileName = System.IO.Path.GetFileName(fileApprovedDocs.PostedFile.FileName);
                        string fext = System.IO.Path.GetExtension(fileApprovedDocs.PostedFile.FileName);
                        fileName = lblRefno.Text + "_" + strDate + "_ClaimResetAmt" + fext;
                        fileName = objUnZipFile.ReplaceSpecialCharacters(fileName);
                        string SaveLocation = SaveLocationDir + fileName;
                        fileApprovedDocs.PostedFile.SaveAs(SaveLocation);
                    }
                    Double.TryParse(txtResetAmt.Text, out dblResetAmt);
                    Double.TryParse(lblBalanceAmt.Text, out dblBalAmt);
                    objClaimsResettlementsInfoBO.REFNO = lblRefno.Text;
                    objClaimsResettlementsInfoBO.ENTITYCODE = Convert.ToString(Session["entitycode"]);
                    objClaimsResettlementsInfoBO.RESET_REFNO = Convert.ToString(ViewState["RESET_REFNO"]);
                    objClaimsResettlementsInfoBO.RESETTLEMENT_AMT = dblResetAmt;
                    objClaimsResettlementsInfoBO.RESETTLEMENT_FILE = fileName;
                    objClaimsResettlementsInfoBO.REMARKS = txtAppRemarks.Value;
                    objClaimsResettlementsInfoBO.BALANCEAMT = dblBalAmt;
                    objClaimsResettlementsInfoBO.CREATEDBY = Convert.ToString(Session["userid"]);
                    //objClaimsBAL.insertClaimResettlement(objClaimsResettlementsInfoBO);
                    //CheckSTTDSCalc(lblRefno.Text); //added by Nithya on 29/01/2014
                    //FillResettlementProcessInfo(lblRefno.Text);

                    objClaimsResettlementsInfoBO.Verify_FirstPreAuthSubmit_REST = chkFirstSubmitTime.Checked == true ? "Y" : "N";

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
                        PmJayTranBO.stateTrnId = lblRefno.Text;
                        PmJayTranBO.hospitalId = ViewState["hospcode"] != null ? ViewState["hospcode"].ToString() : string.Empty;
                        PmJayTranBO.nhpmBeneficiaryId = lblUrnNo.Text;
                        PmJayTranBO.nhpmBeneficiarySrcId = lblCardNo.Text;
                        PmJayTranBO.nhpmSchemeRenewalId = lblUrnNo.Text;
                        PmJayTranBO.nhpmBeneficiaryFamilyId = lblUrnNo.Text;
                        PmJayTranBO.nhpmPatientName = lblPatientName.Text;
                        PmJayTranBO.nhpmPatientAge = ViewState["PR_AGE"] != null ? ViewState["PR_AGE"].ToString() : "0";
                        PmJayTranBO.nhpmPatientGender = ViewState["PR_SEX"] != null ? ViewState["PR_SEX"].ToString() : string.Empty;
                        PmJayTranBO.nhpmDiagnosisCode = string.Empty;
                        PmJayTranBO.nhpmDiagnosisName = ViewState["PR_DIAGNOSIS"] != null ? ViewState["PR_DIAGNOSIS"].ToString() : string.Empty;

                        string format = "dd/MM/yyyy h:m tt";
                        DateTime aDate;
                        string admdate = ViewState["ADATE"] != null ? ViewState["ADATE"].ToString() : DateTime.Now.ToString();
                        if (DateTime.TryParseExact(admdate, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out aDate))
                        {
                        }
                        PmJayTranBO.admissionDate = aDate.ToString(pmjayDateFormat);

                        string lblSurgery = ViewState["SURGERYDATE"] != null ? ViewState["SURGERYDATE"].ToString() : string.Empty;
                        if (lblSurgery.Length > 0)
                        {
                            DateTime tDate;
                            string tddate = lblSurgery;
                            if (DateTime.TryParseExact(tddate, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out tDate))
                            {
                            }
                            PmJayTranBO.treatmentDate = tDate.ToString(pmjayDateFormat);
                        }
                        else
                        {
                            PmJayTranBO.treatmentDate = aDate.ToString(pmjayDateFormat);
                        }

                        DateTime dDate;
                        string dcdate = ViewState["DISCHARGEDATE"] != null ? ViewState["DISCHARGEDATE"].ToString() : DateTime.Now.ToString(format);
                        if (DateTime.TryParseExact(dcdate, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out dDate))
                        {
                        }
                        PmJayTranBO.dischargeDate = dDate.ToString(pmjayDateFormat);

                        PmJayTranBO.treatingDoctorRegNo = ViewState["treatingDoctorRegNo"] != null ? ViewState["treatingDoctorRegNo"].ToString() : string.Empty;
                        PmJayTranBO.treatingDoctorName = ViewState["treatingDoctorName"] != null ? ViewState["treatingDoctorName"].ToString() : string.Empty;
                        PmJayTranBO.treatingDoctorQualification = string.Empty;
                        PmJayTranBO.trnAmount = txtResetAmt.Text.Trim();
                        string claimStatus = ViewState["CLAIMSTATUS"] != null ? ViewState["CLAIMSTATUS"].ToString() : string.Empty;
                        PmJayTranBO.trnStatus = ObjPmJayBAL.getPmJayTransactionStatus("CLAIMS", claimStatus);
                        PmJayTranBO.trnEventDate = trnDate;
                        PmJayTranBO.trnDetails = "no";
                        PmJayTranBO.aadharVerifiedYN = ViewState["AadhaarSeeding"] != null ? ViewState["AadhaarSeeding"].ToString() : "N";
                        PmJayTranBO.enhancementFlag = "Y";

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

                        PmJayTranBO.tpaCode = ViewState["TPACODE"] != null ? ViewState["TPACODE"].ToString() : Convert.ToString(Session["entitycode"]);
                        PmJayTranBO.userId = Convert.ToString(Session["userid"]);

                        PmJayTranBO.cmchistnStatus = claimStatus;
                        jsonPmjay = ObjPmJayBAL.getTransactionJson(PmJayTranBO);
                    }
                    #endregion

                    //Added by Nithya on 17/9/2014 - incomplete refno
                    string refno = string.Empty;
                    string pmjay_reff_no = string.Empty;
                    DataTable dtRefNos = new DataTable();
                    dtRefNos = objClaimsBAL.insertClaimResettlement(objClaimsResettlementsInfoBO, PmJayTranBO, jsonPmjay, trnDate);
                    if (dtRefNos.Rows.Count > 0)
                    {
                        refno = dtRefNos.Rows[0][0].ToString();
                        pmjay_reff_no = dtRefNos.Rows[1][0].ToString();
                        if (pmjay_reff_no.Length > 0)
                        {
                            ObjPmJayBAL.testTransactionService("CLAIMS_DC", PmJayTranBO, pmjay_reff_no);
                        }
                    }

                    if (!String.IsNullOrEmpty(refno))
                    {
                        CheckSTTDSCalc(lblRefno.Text);
                        FillResettlementProcessInfo(lblRefno.Text);
                        lblMsg.Text = "Claims Resettlement Added Sucessfully " + refno;
                    }
                    else
                    {
                        lblMsg.Text = "Resettlement cannot be saved now, Please try after some time";
                    }

                    btnProcess.Visible = false;
                }
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMsg.Text = "There seems to be an Network exception. Please inform the IT Team !! ";
        }
        catch (Exception ex)
        {
            lblMsg.Text = "There seems to be an exception. Please inform the IT Team !! " + ex.ToString();
        }
    }

    private void CheckSTTDSCalc(string refNo)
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
            flag = ObjEPaymentBAL.ResettleCheckSTTDSCalcClaimsHeadEnableRefNo(entitycode, feetype, feevalue, feevalue1, STEnable, refNo, userid);//this function need to change
        }
        else
        {
            //flag = ObjEPaymentBAL.CheckSTTDSCalc(entitycode, feetype, feevalue, feevalue1, STEnable);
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
    
    protected void gdvResettlement_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            string command = e.CommandName.ToString();
            if (command.Equals("Download"))
            {
                string Filename = e.CommandArgument.ToString();
                LinkDownload_Click(Filename);
            }
        }
        catch (ThreadAbortException ex)
        {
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
    private bool FinalValidate()
    {
        try
        {
            objhelperBAL = new HelperBAL();
            string specialCharError = objhelperBAL.SpecialCharacterErrorMsg();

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
                if (Double.TryParse(txtResetAmt.Text, out dblAppAmount))
                {
                }

                if ((bsiPolicySum + PackageBuffer) < (dblTotalClaimed + dblAppAmount))
                {
                    if (chkFirstSubmitTime.Checked == false)
                    {
                        lblMsg.Text = "Total Approved Amount is exceeding the basic sum assured " + bsiPolicySum + ". Kindly verify the preauth first submission date";
                        return false;
                    }
                }

            }
            ///////////////////

            double dblRestAmt = 0;
            double dblBalAmount = 0;

            Double.TryParse(txtResetAmt.Text, out dblRestAmt);
            Double.TryParse(lblBalanceAmt.Text, out dblBalAmount);

            if (txtResetAmt.Text.Trim().Length < 1)
            {
                lblMsg.Text = "Resettlement amount should be Greater Than 1 !!";
                return false;
            }
            if (txtAppRemarks.Value.Trim().Length < 3)
            {
                lblMsg.Text = "Please Enter Remarks !!";
                return false;
            }
            if (txtAppRemarks.Value.Trim().Length > 0 && !objhelperBAL.checkSpecialChar(txtAppRemarks.Value.Trim()))
            {
                lblMsg.Text = specialCharError + " in Remarks.";
                return false;
            }
            if (dblRestAmt > dblBalAmount && hidPreauthValidation.Value.ToLower() == "yes")
            {
                lblMsg.Text = "Claim Resettlement Amount should be less than or equal to " + dblBalAmount + "!!";
                return false;
            }

            //BSI Validation
            if (txtResetAmt.Text.Trim().Length < 1)
            {
                lblMsg.Text = "Please Enter Claim Resettlement Amount !!!";
                return false;
            }
            else
            {

                long result1 = 0;
                decimal result = 0;
                decimal preauthamt = 0;
                decimal appAmt = 0;
                long balamt = 0;
                decimal dblClaimAppAmt = 0;
                Decimal.TryParse(lblClaimAppAmt.Text, out dblClaimAppAmt);

                if (Int64.TryParse(txtResetAmt.Text.Trim(), out result1))
                {
                    appAmt = result1;
                    if (appAmt <= 0)
                    {
                        lblMsg.Text = "Claim Resettlement Amount should be greater than 0 !!!";
                        return false;
                    }
                    else if (Decimal.TryParse(lblclaimBillAmt.Text.Trim(), out result))
                    {
                        if (appAmt+ dblClaimAppAmt > result)
                        {
                            lblMsg.Text = "Claim Resettlement Amount cannot Exceed the Requested Amount !!!";
                            return false;
                        }
                    }
                    if (long.TryParse(lblPkgBuffer.Text.Trim(), out balamt))
                    {
                        if (appAmt > balamt)
                        {
                            lblMsg.Text = "Claim Resettlement Amount cannot Exceed the Remaining Amount !!!";
                            return false;
                        }
                    }

                    if (Decimal.TryParse(lblPreauthAppAmt.Text.Trim(), out preauthamt))
                    {
                        if (preauthamt > 0 && appAmt > 0 && appAmt > preauthamt && hidPreauthValidation.Value.ToLower() == "yes")
                        {
                            lblMsg.Text = "Claim Resettlement Amount Cannot Exceed The Preauth Amount !!!";
                            return false;
                        }
                    }

                    decimal totPkgRate = 0;
                    if (Decimal.TryParse(hidTotalPackageRate.Text.Trim(), out totPkgRate))
                    {
                        if (appAmt+dblClaimAppAmt > totPkgRate)
                        {
                            lblMsg.Text = "Approved Amount Cannot Exceed The Total Package Rate !!";
                            return false;
                        }
                    }

                }
                else
                {
                    lblMsg.Text = "Please Enter Claim Resettlement Amount in Numbers !!!";
                    return false;
                }
            }
            
            if (fileApprovedDocs.HasFile)
            {
                //string fext = System.IO.Path.GetExtension(fileApprovedDocs.PostedFile.FileName);
                //string fext_Upper = fext.ToUpper();
                //Added by karthi on 28/04/2014 - upload video files
                if (objUnZipFile.CheckFileExtension(fileApprovedDocs) == false)
                {
                    lblMsg.Text = "Only Pdf, jpg and jpeg File Format is Allowed. Please check file " + fileApprovedDocs.PostedFile.FileName + ".";
                    return false;
                }
                if ((fileApprovedDocs.PostedFile.ContentLength > 0) && !(fileApprovedDocs.PostedFile.ContentLength < UploadFileMaxSize))
                {
                    lblMsg.Text = "File cannot be uploaded...Size should be less than " + Uploadinmb + " MB !!";
                    return false;
                }
                if (fileApprovedDocs.PostedFile.FileName.Length > upload_filelength)
                {
                    lblMsg.Text = "The fileName " + fileApprovedDocs.PostedFile.FileName + " length should be less than or equal to " + upload_filelength + ". Please rename and upload....";
                    return false;
                }
                //if (fext_Upper == ".JPG" || fext_Upper == ".JPEG" || fext_Upper == ".DOC" || fext_Upper == ".DOCX")
                //{
                //}
                //else
                //{
                //    lblMsg.Text = "Only Pdf, jpg, jpeg and gif image File Format is Allowed !!";
                //    return false;
                //}
            }
            else
            {
                lblMsg.Text = "Please Upload Resettlement Approved Document !!";
                return false;
            }

            ClaimsBAL objClaimBAL = new ClaimsBAL();
            string userrole = Convert.ToString(Session["userrole"]);
            if (userrole.Contains("Claims Head") && !objClaimBAL.isZoneGroupUser(Convert.ToString(Session["entitycode"]), lblZone.Text.Trim(), Convert.ToString(Session["userid"])))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Zone Group User Affiliation is not done. Please check with IT Team.');", true);
                return false;
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return true;
    }

    private void getClaimResettlementInfo(string refno, string entitycode)
    {
        try
        {
            lblRefno.Text = refno;
            objClaimsBAL = new OPClaimsBAL();
            DataTable dt = new DataTable();
            double dblPreauthAppAmt = 0;
            double dblClaimBillAmt = 0;
            double dblClaimAppAmt = 0;
            double dblRestAmt = 0;
            double dblAmount = 0;
            dt = objClaimsBAL.getClaimResettlementInfo(refno, entitycode);
            if (dt.Rows.Count > 0)
            {
                //Added for pmjay
                ViewState["TPACODE"] = dt.Rows[0]["TPACODE"].ToString();
                ViewState["hospcode"] = dt.Rows[0]["DCCODE"].ToString();
                ViewState["PR_AGE"] = dt.Rows[0]["pr_age"].ToString();
                ViewState["PR_SEX"] = dt.Rows[0]["pr_sex"].ToString();
                ViewState["treatingDoctorRegNo"] = dt.Rows[0]["PATIENTID"].ToString();
                ViewState["treatingDoctorName"] = dt.Rows[0]["TREATDOCTOR"].ToString();               
                ViewState["AadhaarSeeding"] = Convert.ToString(dt.Rows[0]["AadhaarSeeding"]).Trim();
                ViewState["ADATE"] = dt.Rows[0]["ADATE"].ToString();
                ViewState["CLAIMSTATUS"] = dt.Rows[0]["CLAIMSTATUS"].ToString();
                ViewState["HISTORYID"] = dt.Rows[0]["HID"].ToString();

                double totalPackageRate = 0;
                if (dt.Rows[0]["PACKAGE_PRO"].ToString().Length > 2)
                {
                    ViewState["PACKAGE_PRO"] = dt.Rows[0]["PACKAGE_PRO"].ToString();
                    ViewState["PACKAGE_RATE"] = dt.Rows[0]["PACKAGE_RATE"].ToString();
                    double resultRate = 0;
                    if (Double.TryParse(dt.Rows[0]["PACKAGE_RATE"].ToString(), out resultRate))
                    {
                        totalPackageRate = resultRate;
                    }
                }
                if (dt.Rows[0]["PACKAGE_PROC2"].ToString().Length > 2)
                {
                    ViewState["PACKAGE_PROC2"] = dt.Rows[0]["PACKAGE_PROC2"].ToString();
                    ViewState["PACKAGE_RATE2"] = dt.Rows[0]["PACKAGE_RATE2"].ToString();
                    double resultRate = 0;
                    if (Double.TryParse(dt.Rows[0]["PACKAGE_RATE2"].ToString(), out resultRate))
                    {
                        totalPackageRate += resultRate;
                    }
                }
                if (dt.Rows[0]["PACKAGE_PROC3"].ToString().Length > 2)
                {
                    ViewState["PACKAGE_PROC3"] = dt.Rows[0]["PACKAGE_PROC3"].ToString();
                    ViewState["PACKAGE_RATE3"] = dt.Rows[0]["PACKAGE_RATE3"].ToString();
                    double resultRate = 0;
                    if (Double.TryParse(dt.Rows[0]["PACKAGE_RATE3"].ToString(), out resultRate))
                    {
                        totalPackageRate += resultRate;
                    }
                }
                if (dt.Rows[0]["PACKAGE_PROC4"].ToString().Length > 2)
                {
                    ViewState["PACKAGE_PROC4"] = dt.Rows[0]["PACKAGE_PROC4"].ToString();
                    ViewState["PACKAGE_RATE4"] = dt.Rows[0]["PACKAGE_RATE4"].ToString();
                    double resultRate = 0;
                    if (Double.TryParse(dt.Rows[0]["PACKAGE_RATE4"].ToString(), out resultRate))
                    {
                        totalPackageRate += resultRate;
                    }
                }
                if (dt.Rows[0]["PACKAGE_PROC5"].ToString().Length > 2)
                {
                    ViewState["PACKAGE_PROC5"] = dt.Rows[0]["PACKAGE_PROC5"].ToString();
                    ViewState["PACKAGE_RATE5"] = dt.Rows[0]["PACKAGE_RATE5"].ToString();
                    double resultRate = 0;
                    if (Double.TryParse(dt.Rows[0]["PACKAGE_RATE5"].ToString(), out resultRate))
                    {
                        totalPackageRate += resultRate;
                    }
                }

                hidTotalPackageRate.Text = totalPackageRate.ToString();

                lblPatientName.Text = dt.Rows[0]["PR_NAME"].ToString();
                lblHospital.Text = dt.Rows[0]["HOSPNAME"].ToString();
                lblCardNo.Text = dt.Rows[0]["PR_POLNO"].ToString();
                lblZone.Text = dt.Rows[0]["TPAZONE"].ToString();
                lblPreauthAppAmt.Text = dt.Rows[0]["APPAMOUNT"].ToString();
                lblclaimBillAmt.Text = dt.Rows[0]["BILLTOT"].ToString();
                lblClaimAppAmt.Text = dt.Rows[0]["CLAIMAPPAMOUNT"].ToString();
                Double.TryParse(lblclaimBillAmt.Text, out dblClaimBillAmt);
                Double.TryParse(lblPreauthAppAmt.Text, out dblPreauthAppAmt);
                Double.TryParse(lblClaimAppAmt.Text, out dblClaimAppAmt);

                lblUrnNo.Text = dt.Rows[0]["PR_TPAID"].ToString();                
                /*
                Logic: Balance Amt =(min(PreAuth AppAmt, Claim Bill Amt))-Claim App Amt
                 */
                if (dblClaimBillAmt > dblPreauthAppAmt)
                {
                    dblAmount = dblPreauthAppAmt;
                }
                else
                {
                    dblAmount = dblClaimBillAmt;
                }
                dblRestAmt = dblAmount - dblClaimAppAmt;
                lblBalanceAmt.Text = Convert.ToString(dblRestAmt);
                if (dblRestAmt < 1)
                {  
                    btnProcess.Visible = false;
                    if (hidPreauthValidation.Value == "no")
                    {
                        btnProcess.Visible = true;
                    }
                    if (dt.Rows[0]["Verify_FirstPreAuthSubmit_RESET"] != null && dt.Rows[0]["Verify_FirstPreAuthSubmit_RESET"].ToString().Equals("Y"))
                    {
                        chkFirstSubmitTime.Checked = true;
                        chkFirstSubmitTime.Enabled = false;
                    }
                }

                chkFirstSubmitTime.Visible = false;
                if (dt.Rows[0]["FirstPreAuthSubmit1"] != DBNull.Value)
                {                   

                    lblFirstSubmitTime.Text = dt.Rows[0]["FirstPreAuthSubmit1"].ToString();
                    string[] strFirstSubmitDate = lblFirstSubmitTime.Text.Split(' ');

                    //Payer sum 100000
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
                        chkFirstSubmitTime.Visible = true;
                    }
                }
                ////////////
            }

            //urn bsi calculation 
            string strRcardno = lblCardNo.Text;
            string strURN = lblUrnNo.Text;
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

                string cachekey = "PISEnable_" + entitycode;
                if (Cache[cachekey] == null)
                {
                    objEnablePayerValidatorRoleBAL = new EnablePayerValidatorRoleBAL();
                    objEnablePayerValidatorRoleBAL.isPayerPlatformEnable(entitycode);
                }

                bool isPISEnable = (bool)Cache[cachekey];
                if (isPISEnable)
                {
                    PolicyId = objPolicyBAL.GetMemberPolicyProductId(strRcardno, strURN, entitycode);
                    strURN = lblCardNo.Text;
                    displayPolicyPackageBuffer(entitycode, refno, strRcardno, strURN, PolicyId, "Y");
                }
            }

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
            dt = objPreAuthBAL.BalanceSumInsuredWithBuffer(entitycode, refno, strRcardno, strURN, PolicyId, "OP-C", isMemberEnabled,userrole);
            if (dt.Rows.Count > 0)
            {
                lblIsPkgBuffer.Text = dt.Rows[0]["isPackageBuffer"].ToString();
                lblPolicySum.Text = dt.Rows[0]["PolicySumAssured"].ToString() + " / " + dt.Rows[0]["PackageRateBuffer"].ToString();
                lblTotalClaimed.Text = dt.Rows[0]["TotalClaimedAmount"].ToString() + " / " + lblclaimBillAmt.Text;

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
                //TR2.Visible = false;
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    private void FillResettlementProcessInfo(String refno)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objClaimsBAL.FillResettlementProcessInfo(refno);
            if (dt.Rows.Count > 0)
            {
                gdvResettlement.DataSource = dt;
                gdvResettlement.DataBind();
            }
            else
            {
                gdvResettlement.DataSource = "";
                gdvResettlement.DataBind();
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    protected void LinkDownload_Click(string Filename)
    {
        try
        {
            byte[] returnFile = fBAL.downloadFiles("OPCLAIMS", Filename);   //added by Karthick on 15-12-2014 - file upload download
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
                    Response.AddHeader("Content-Disposition", "attachment; filename=" + Filename);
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
        catch (Exception Ex)
        {
            throw Ex;
        }
    }
    #endregion

}
