# region Using Directives
using System;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using ICSharpCode.SharpZipLib.Zip;
using System.Globalization;
using iTextSharp.text.pdf;
using iTextSharp.text;
using System.Web.UI.HtmlControls;
using System.Threading;
using System.Web.Script.Serialization;
using RN.CLAIM_MODEL;
using Newtonsoft.Json;
using RN.CLAIM_COMMON;
using System.Linq;
# endregion

public partial class UI_GenTPADetails : BasePage
{
    #region PRIVATE FIELDS
    private double policymebupdatedur = 10;
    private string userID;
    private string refno;
    private string main;
    PreAuthBAL objpreAuth = new PreAuthBAL();
    PreAuthBAL ObjPreAuthBAL = null;
    HelperBAL objhelperBAL = new HelperBAL();
    ClaimsBAL objClaimsBAL = new ClaimsBAL();
    MasterVillageBAL objMasterVillage = new MasterVillageBAL();
    FamilyMasterBAL objMasterFamily = new FamilyMasterBAL();
    MasterCardBAL objMasterCard = new MasterCardBAL();
    RoomTypeMasterBAL objRoomType = new RoomTypeMasterBAL();
    NewEntityBAL objNewEntity = new NewEntityBAL();
    FieldDoctorBAL objFieldDoctor = new FieldDoctorBAL();
    PreauthClaimsBAL objPreAuthClaims = new PreauthClaimsBAL();
    SMSEmailFooterMsgBAL objSMSEmailFooter = new SMSEmailFooterMsgBAL();
    PackageBAL objPackage = new PackageBAL();
    EmergencyPreauthDraftBAL objEmergencyPreauthDraftBAL = new EmergencyPreauthDraftBAL();
    MemberBAL objMember = new MemberBAL();
    RoleAppLimitBAL objRoleAppLimit = new RoleAppLimitBAL();
    EnablePayerValidatorRoleBAL objEnablePayerValidatorRole = new EnablePayerValidatorRoleBAL();
    WebFormMasterBAL objWebFormMasterBAL = null;
    LabelTextMasterBAL objLabelTextMasterBAL = null;
    PolicyBAL objPolicyBAL = null;
    MasterTypeBAL objMasterTypeBAL = null;
    string cmchistnPolicyNo = "116935";
    String TNEntitycode = "T_18193";
    string DemocmchistnPolicyNo = "117670";
    String DemoTNEntitycode = "T_19671";
    NewUserBAL objNewUserBAL = new NewUserBAL();
    SMSEmailFooterMsgBAL objSMSEmailFooterMsgBAL = null;
    UnZipFile objUnZipFile = new UnZipFile(); // Modified by Karthi download / upload on  23-04-2014
    DownloadBAL fBAL = new DownloadBAL(); //added by Karthick on 15-12-2014 - file upload download
    //Added by Karthick Hiding error log from user on 16/03/2016
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    //HelperBAL objHelperBAL = null;
    string deccommappfile = null;
    string decrefno = null;
    string specialCharError = "";
    string bsiStrDate = HelperBAL.bsiStrDate;
    double bsiPolicySum = HelperBAL.bsiPolicySum;
    TMS_Preauth_Model objTMS_Member = new TMS_Preauth_Model();
    Common_Model objModel_Common = new Common_Model();
    RN.CLAIM_COMMON.Common objCommon = new RN.CLAIM_COMMON.Common();
    PaymentModel objPaymentModel = new PaymentModel();
    FraudModel objFraudModel = new FraudModel();
    #endregion

    #region EVENT METHODS

    /* REG Added by Santhosh */
    protected void Page_PreInit(object sender, EventArgs e)
    {
        if (Request.QueryString["commappfile"] != null)
        {
            deccommappfile = QueryStringModule.DecryptParam("commappfile", Request.QueryString["commappfile"]);
        }
        string userrole = Convert.ToString(Session["userrole"]);
        if (userrole.Equals("Viewer"))
        {
            if (deccommappfile != null)
            {
                string commiteeappfile = Convert.ToString(deccommappfile);
                ViewState["commiteeappfile"] = commiteeappfile;
                Page.MasterPageFile = "../../MasterPages/TPA/HS_TPA_USER_Empty.master";
            }
        }
    }
    /* END REG */
    protected void Page_Load(object sender, EventArgs e)
    {
        DataTable dt = null;
        DataTable DocDt = null;
        DataTable gdt = null;
        bool IsSeniorValidatorRoleEnable = false;
        ObjPreAuthBAL = new PreAuthBAL();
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
                //ViewState["NOMSG"] = txtintmsg.Text;
                specialCharError = objhelperBAL.SpecialCharacterErrorMsg();
                if (Request.QueryString["refno"] != null)
                {
                    decrefno = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"]);
                }
                if (!IsPostBack)
                {
                    // Karthick changed on flagging updation 21-04-2014
                    if (Session["READMSG"] != null)
                    {
                        Session["READMSG"] = null;
                    }
                    BtnCancelPreauth.Visible = false;
                    ImageButton1.Attributes.Add("onclick", "return ValidateAuthAmnt();");
                    hidPrevPre.Value = "0";
                    string entitycode = Convert.ToString(Session["entitycode"]);
                    if (decrefno != null)
                    {
                        refno = Convert.ToString(decrefno);

                        if (refno.Length > 3 && refno.Length < 31)
                        {
                            if (objhelperBAL.CheckBlackList(refno))
                            {
                                appErr.Err_Log_Write("CheckBlackList -> Invalid Ref No " + refno);
                                Session["msg"] = "Invalid Ref No.";
                                Server.Transfer("TPAInbox.aspx", false);
                            }
                            else
                            {
                                txtappamount.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                                txtrrent.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                                TxtICUCap.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                                txtmedicine.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                                txticharge.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                                TxtSurgeonChargesCAP.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                                TxtAsstSurgeonCAP.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                                TxtAnesthesiaCAP.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                                txtexpenCAP.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                                txtdfee.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                                txtothers.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                                TxtDurationCAP.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                                TxtOTPackageCAP.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                                TxtCopayPercent.Attributes.Add("OnKeyPress", "javascript:return FloatValidate(event);");
                                //Added by Raj on 7-Aug-13
                                txtApprvedCommiteeAmnt.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                                //End

                                TxtCopayPercent.Attributes.Add("OnKeyUp", "javascript:return CalculateCopayAbsValue();");

                                txtappamount.Attributes.Add("OnPaste", "javascript:return false;");
                                txtappamount.Attributes.Add("autocomplete", "off");

                                txtApprvedCommiteeAmnt.Attributes.Add("OnPaste", "javascript:return false;");
                                txtApprvedCommiteeAmnt.Attributes.Add("autocomplete", "off");

                                txtrrent.Attributes.Add("onpaste", "javascript:return false;");
                                TxtICUCap.Attributes.Add("onpaste", "javascript:return false;");
                                txtmedicine.Attributes.Add("onpaste", "javascript:return false;");
                                txticharge.Attributes.Add("onpaste", "javascript:return false;");
                                TxtSurgeonChargesCAP.Attributes.Add("onpaste", "javascript:return false;");
                                TxtAsstSurgeonCAP.Attributes.Add("onpaste", "javascript:return false;");
                                TxtAnesthesiaCAP.Attributes.Add("onpaste", "javascript:return false;");
                                txtexpenCAP.Attributes.Add("onpaste", "javascript:return false;");
                                txtdfee.Attributes.Add("onpaste", "javascript:return false;");
                                txtothers.Attributes.Add("onpaste", "javascript:return false;");
                                TxtDurationCAP.Attributes.Add("onpaste", "javascript:return false;");
                                TxtOTPackageCAP.Attributes.Add("onpaste", "javascript:return false;");

                                CBLIllnessReasons.Items.AddRange(objhelperBAL.GetPresentIllnessCause());
                                CBLAnesthesiaType.Items.AddRange(objhelperBAL.GetTypeofAnesthesia());
                                //OnClientClick="return validateRemarks();"
                                BtnClaimRem.Attributes.Add("onClick", "javascript:return validateRemarks();");
                                //string entitycode = Convert.ToString(Session["entitycode"]);

                                string cachekey_vengine = entitycode + "_ClaimsAdjudicationEnable";
                                if (Cache[cachekey_vengine] == null)
                                {
                                    objClaimsBAL.CreateClaimsAdjudicationEnableCache(entitycode);
                                }
                                if (Convert.ToString(Cache[cachekey_vengine]) == "Y")
                                {
                                    a_scorecard.Visible = true;
                                }
                                cachekey_vengine = null;
                                //string entitycode = Convert.ToString(Session["entitycode"]);
                                objEnablePayerValidatorRole = new EnablePayerValidatorRoleBAL();
                                //IsSeniorValidatorRoleEnable = objEnablePayerValidatorRole.isSeniorRoleEnable(entitycode);
                                string userrole = Convert.ToString(Session["userRole"]);
                                if (userrole.ToLower().Contains("viewer"))
                                {
                                    ImageButton1.Visible = false;
                                    preDocument.Visible = true;
                                    claimDocument.Visible = true;
                                }
                                else if (userrole.ToLower().Contains("data"))
                                {
                                    ImageButton1.Visible = false;
                                }
                                else if (userrole.Equals("Senior Validator"))
                                {
                                    if (IsSeniorValidatorRoleEnable == true)
                                    {
                                        BtnClaimRem.Attributes.Add("onClick", "javascript:return ValidateSeRematks();");
                                        TR_CGHS_ECHS.Visible = false;
                                        //tr_SE_VALIDATOR.Visible = true;
                                        ddlstatus.Enabled = true;
                                        //txtSeValRemarks.ReadOnly = false;
                                    }
                                }
                                else if (userrole.ToLower().Contains("validator"))
                                {
                                    ImageButton1.Visible = false;
                                    //BtnClaimRem.Visible = true;
                                    TxtValidation.ReadOnly = false;
                                    txtaremarks.Disabled = true;
                                    ddlstatus.Enabled = false;
                                }



                                string cachekey = entitycode + "EnablePayerVillage";

                                if (Cache[cachekey] == null)
                                {
                                    objMasterVillage.GetPayerVillage(entitycode);
                                }
                                string villageenable = Convert.ToString(Cache[cachekey]);
                                if (villageenable == "Y")
                                {
                                    TR_Village.Visible = true;
                                }
                                villageenable = null;

                                cachekey = entitycode + "EnablePayerCardType";
                                if (Cache[cachekey] == null)
                                {
                                    objMasterCard.GetCardType(entitycode);
                                }
                                string cardtypeenable = Convert.ToString(Cache[cachekey]);
                                if (cardtypeenable == "Y")
                                {
                                    TR_familyType.Visible = true;
                                    LblFamilyCardType_H.Visible = true;
                                    LblFamilyCardType.Visible = true;
                                }

                                cachekey = entitycode + "EnablePayerFamilyType";
                                if (Cache[cachekey] == null)
                                {
                                    objMasterFamily.GetFamilyType(entitycode);
                                }
                                cardtypeenable = Convert.ToString(Cache[cachekey]);
                                if (cardtypeenable == "Y")
                                {
                                    TR_familyType.Visible = true;
                                    LblFamilyType_H.Visible = true;
                                    LblFamilyType.Visible = true;
                                }

                                cachekey = entitycode + "Enable_RoomtypeMaster";
                                if (Cache[cachekey] == null)
                                {
                                    objRoomType.CreateRoomTypeMasterCache(entitycode);
                                }
                                cardtypeenable = Convert.ToString(Cache[cachekey]);
                                if (cardtypeenable == "Y")
                                {
                                    cachekey = entitycode + "_RoomtypeMaster";
                                    if (Cache[cachekey] != null)
                                    {
                                        dt = null;
                                        dt = (DataTable)Cache[cachekey];
                                        DdlRoomType.DataSource = dt;
                                        DdlRoomType.DataTextField = dt.Columns[0].ToString();
                                        DdlRoomType.DataValueField = dt.Columns[0].ToString();
                                        DdlRoomType.DataBind();
                                    }
                                }
                                else
                                {
                                    DdlRoomType.Visible = false;
                                }
                                DdlRoomType.Items.Insert(0, "Select Room Type");
                                DdlRoomType.Items[0].Value = "0";

                                InsuranceCompany();
                                FillCancelDdl(); //Fill cancellatio type by Nithya on 22/4/2015 - cance with RAISE QUERY
                                display(); //Fill Preauth Data
                                displayEmergencyData(); //Added By Nithya on 01/12/2016
                                triggerValidation("pageload");//Added By Nithya on 09/06/2017

                                CustomizeLabelHeader(entitycode);
                                CustomizeLabelText(entitycode);

                                cachekey = entitycode + "EnablePayerFieldDoctor";
                                if (Cache[cachekey] == null)
                                {
                                    objFieldDoctor.GetEnablePayerFieldDoctor(entitycode); //move to FieldDoctorDAL
                                }
                                cardtypeenable = Convert.ToString(Cache[cachekey]);
                                if (cardtypeenable == "Y")
                                {
                                    if (LblReoprtTime.Text.Trim().Length < 5)
                                    {
                                        if (!LblStatus.Text.Contains("CANCELLED"))
                                        {
                                            BtnFieldVisit.Visible = true;
                                        }
                                    }

                                    string providercode = LblHospcode.Text.Trim();
                                    cachekey = entitycode + "_" + providercode + "_" + "FD";
                                    if (Cache[cachekey] == null)
                                    {
                                        objFieldDoctor.CreateFieldDoctor(entitycode, providercode);//move to FieldDoctorDAL
                                    }
                                    if (Cache[cachekey] != null)
                                    {
                                        DocDt = (DataTable)Cache[cachekey];
                                        if (DocDt.Rows.Count > 0)
                                        {
                                            DdlFieldDoc.DataSource = DocDt;
                                            DdlFieldDoc.DataTextField = Convert.ToString(DocDt.Columns[1]);
                                            DdlFieldDoc.DataValueField = Convert.ToString(DocDt.Columns[2]);
                                            DdlFieldDoc.DataBind();
                                            DocDt.Dispose();
                                        }
                                    }
                                    DdlFieldDoc.Items.Insert(0, "Select Field Doctor");
                                    providercode = null;
                                    cachekey = null;
                                }


                                //LOCK
                                if (!userrole.Contains("Viewer"))
                                {
                                    double lockval = 0;
                                    string cachkey = entitycode + "PrauthClaimLock";
                                    if (Cache[cachkey] == null)
                                    {
                                        objPreAuthClaims.PreauthClaimLockCache(entitycode);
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
                                            ImageButton1.Visible = false;
                                            BtnClaimRem.Visible = false;
                                            BtnFieldVisit.Visible = false;
                                            BtnCancelPreauth.Visible = false;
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

                                entitycode = null;
                                userrole = null;
                                cardtypeenable = null;
                            }

                            /*-------------------Claims Head Lock (CMCHISTN)----------------------------*/
                            string ID = "";
                            string locked = "";
                            objpreAuth = new PreAuthBAL();
                            DataTable dtref = new DataTable();
                            dtref = objpreAuth.RefNoExists(refno);
                            if (dtref.Rows.Count > 0)
                            {
                                ID = dtref.Rows[0]["REFNO"].ToString();
                                locked = dtref.Rows[0]["LOCKEDBY"].ToString();
                            }
                            if (ID.Length > 3)
                            {
                                btnCaseWithHeld.Visible = true;
                                ImageButton1.Visible = false;
                                BtnClaimRem.Visible = false;
                                BtnFieldVisit.Visible = false;
                                BtnCancelPreauth.Visible = false;
                                LblLockedBy.Text = "Case Withheld by " + locked;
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

                            try
                            {
                                int govhosp = objEmergencyPreauthDraftBAL.checkgovhosp(Convert.ToString(LblHospcode.Text.Trim()));
                                if (govhosp > 0)
                                {
                                    GetHISPatientDetails(Convert.ToString(refno));
                                }

                            }
                            catch (Exception ex)
                            { }
                        }
                        else
                        {
                            appErr.Err_Log_Write("refno.Length > 3 && refno.Length < 31 -> Invalid Ref No " + refno);
                            Session["msg"] = "Invalid Ref No.";
                            Server.Transfer("TPAInbox.aspx", false);
                        }
                    }
                    else
                    {
                        appErr.Err_Log_Write("decrefno != null -> Invalid Ref No " + refno);
                        Session["msg"] = "Invalid Ref No.";
                        Server.Transfer("TPAInbox.aspx", false);
                    }
                    ManageControlVisible();
                    string strRcardno = lblpolno.Text;
                    string strURN = lbltpaid.Text;
                    entitycode = Convert.ToString(Session["entitycode"]);
                    string entitytype = Convert.ToString(Session["entitytype"]);

                    //Added by Nithya on 15/5/2015 - Freeze Buttons
                    if (decrefno != null)
                    {
                        freezeButtons(decrefno.ToString());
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
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team");
        }
        finally
        {
            if (dt != null) dt.Dispose();
            if (DocDt != null) DocDt.Dispose();
            if (gdt != null) gdt.Dispose();
            if (Session["userrole"].ToString().ToLower() == "admin")
            {
                ImageButton1.Visible = false;
            }
            //else
            //    ImageButton1.Visible = true;
        }
    }
    private void GetHISPatientDetails(string refno)
    {
        try
        {
            ObjPreAuthBAL = new PreAuthBAL();
            DataTable dt = ObjPreAuthBAL.GetHISPatientDetails(refno);
            DataTable dt1 = ObjPreAuthBAL.HISINFOSUBMITTEDDATA(refno);
            string hisfilename = ObjPreAuthBAL.GetHISfilename(refno);
            ViewState["refno"] = hisfilename;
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
                    //trhispatientdetailsgrid.Visible = true;
                    grid_hispatientdetails.DataSource = dt;
                    grid_hispatientdetails.DataBind();
                }
            }
            if (dt1 != null)
            {
                if (dt1.Rows.Count > 0)
                {
                    trnmidetails.Visible = true;
                    //  trgridtrnmidetails.Visible = true;
                    gredhisnmi.DataSource = dt1;
                    gredhisnmi.DataBind();

                }
            }
        }
        catch (Exception ex)
        {
            appErr.Err_Log_Write("GetHISPatientDetails ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team");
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
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            MessageLBL.Text = Err_Text;
            ShowMessage_DOM("","", MessageLBL.Text, "");
            appErr.Err_Log_Write("lnkUploadFileImplants_Command ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            MessageLBL.Text = Err_Text;
            ShowMessage_DOM("", "", MessageLBL.Text, "");
            appErr.Err_Log_Write("lnkUploadFileImplants_Command ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team");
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

    private void triggerValidation(string triggerType)
    {
        string userrole = Session["userrole"].ToString();
        string entitycode = Session["entitycode"].ToString();
        string refno = LBLRefId.Text.ToString();
        string package = ViewState["PACKAGE_PRO"] != null ? ViewState["PACKAGE_PRO"].ToString() : string.Empty;
        string urn = lbltpaid.Text.Trim();
        string rationcard = lblpolno.Text.Trim();
        string hospCode = LblHospcode.Text.Trim();

        string triggerMsg = string.Empty;
        triggerMsg = objpreAuth.Trigger_Validation(triggerType, "preauth", userrole, entitycode, refno, package, urn, rationcard, hospCode);

        if (!String.IsNullOrEmpty(triggerMsg))
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + triggerMsg + "');", true);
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
                        BtnClaimRem.Visible = false;
                        BtnFieldVisit.Visible = false;
                        ImageButton1.Visible = false;
                        BtnCancelPreauth.Visible = false;
                        return;
                    }
                }
            }
        }
    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        try
        {
            refno = Convert.ToString(decrefno);
            Server.Transfer("../UI/Download.aspx?refno=" + refno, false);
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("Button1_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("Button1_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team");
        }
    }

    // Karthick changed on flagging start 15-04-2014
    private bool validateRemarks()
    {
        double cap_result = 0;

        HtmlInputText[] Cap_Amt = new HtmlInputText[]
        {
        TxtCopayPercent, txtrrent, txtdfee, TxtICUCap, txtmedicine, txticharge,
        TxtSurgeonChargesCAP, TxtAsstSurgeonCAP, TxtAnesthesiaCAP, txtexpenCAP,
        txtdfee, txtothers, TxtDurationCAP, TxtOTPackageCAP
        };

        for (int i = 0; i < Cap_Amt.Length; i++)
        {
            if (Cap_Amt[i].Value.Trim().Length > 0)
            {
                if (!double.TryParse(Cap_Amt[i].Value.Trim(), out cap_result))
                {
                    if (i == 0)
                    {
                        MessageLBL.Text = "Enter Co-Payment % in numbers.";
                        ShowMessage_DOM("", MessageLBL.Text, "", "");
                    }
                    else
                    {
                        MessageLBL.Text = "Enter CAP Details in numbers.";
                        ShowMessage_DOM("", MessageLBL.Text, "", "");
                    }
                    return false;
                }
            }
        }

        // Claim No validation
        if (TxtClaimno.Text.Trim().Length > 0 && !objhelperBAL.checkSpecialChar(TxtClaimno.Text.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Claim No.";
            ShowMessage_DOM("", MessageLBL.Text, "", "");
            return false;
        }

        // File No validation
        if (TxtFileNo.Text.Trim().Length > 0 && !objhelperBAL.checkSpecialChar(TxtFileNo.Text.Trim()))
        {
            MessageLBL.Text = specialCharError + " in File No.";
            ShowMessage_DOM("", MessageLBL.Text, "", "");
            return false;
        }

        // ICD10 / Procedure Code validation
        if (TxtICD10.Text.Trim().Length > 0 && !objhelperBAL.checkSpecialChar(TxtICD10.Text.Trim()))
        {
            MessageLBL.Text = specialCharError + " in ICD 10 / Procedure Code.";
            ShowMessage_DOM("", MessageLBL.Text, "", "");
            return false;
        }

        // Co-Payment Remarks validation
        if (TxtCoPayRemarks.Text.Trim().Length > 0 && !objhelperBAL.checkSpecialChar(TxtCoPayRemarks.Text.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Co-Payment Remarks.";
            ShowMessage_DOM("", MessageLBL.Text, "", "");
            return false;
        }

        // Approved Amount numeric validation
        if (txtappamount.Text.Trim().Length == 0 )
        {
            MessageLBL.Text = "Please Enter Approved Amount in Numbers.";
            ShowMessage_DOM("", MessageLBL.Text, "", "");
            return false;
        }

        // Approved Amount in words validation
        if (txtappinwords.Value.Trim().Length > 0 && !objhelperBAL.checkSpecialChar(txtappinwords.Value.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Approved Amount in words.";
            ShowMessage_DOM("", MessageLBL.Text, "", "");
            return false;
        }

        // Advised By validation
        if (TxtAdvisedBy.Text.Trim().Length > 0 && !objhelperBAL.checkSpecialChar(TxtAdvisedBy.Text.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Advised By.";
            ShowMessage_DOM("", MessageLBL.Text, "", "");
            return false;
        }

        // Validation Remarks length
        if (TxtValidation.Text.Length < 5)
        {
            MessageLBL.Text = "Please Enter Validation Remarks.";
            ShowMessage_DOM("", MessageLBL.Text, "", "");
            return false;
        }

        if (TxtValidation.Text.Trim().Length > 0 && !objhelperBAL.checkSpecialChar(TxtValidation.Text.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Validation Remarks.";
            ShowMessage_DOM("", MessageLBL.Text, "", "");
            return false;
        }

        // Cancellation Type check
        if (DdlCancellationType.SelectedValue == "0" && lblreqtypeh.Text == "CANCEL")
        {
            MessageLBL.Text = "Please Select Cancellation Type.";
            ShowMessage_DOM("", MessageLBL.Text, "", "");
            return false;
        }

        // Previous Claims check
        if (hidPrevPre.Value.Equals("0"))
        {
            hidPrevPre.Value = "1";
            MessageLBL.Text = "Please Check for the \"Previous Claims\" link for previous related Claims.";
            ShowMessage_DOM("", MessageLBL.Text, "", "");
            return false;
        }

        // Internal message read check
        if (Session["READMSG"] != null)
        {
            if (!Session["READMSG"].ToString().Trim().Equals(LBLRefId.Text.Trim()))
            {
                Session["READMSG"] = null;
                MessageLBL.Text = "Please read the internal message then try to submit.";
                ShowMessage_DOM("", MessageLBL.Text, "", "");
                return false;
            }
        }
        else if (ViewState["NOMSG"] != null && ViewState["NOMSG"].Equals("N"))
        {
            MessageLBL.Text = "Please read the internal message then try to submit.";
            ShowMessage_DOM("", MessageLBL.Text, "", "");
            return false;
        }

        // Clear session read message
        Session["READMSG"] = null;
        return true;
    }


    private Boolean validate()
    {
        //ddlstatus
        //txtaremarks - status 1, 3,14

        //if (lnkCommteAppFile.Text.Length > 3)
        //{
        //    if (hidCommteAppFile.Value == "0")
        //    {
        //        hidCommteAppFile.Value = "1";
        //        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please download Commite Approved File.');", true);
        //        return false;
        //    }
        //}
        //objhelperBAL = new HelperBAL();
        //if (txtinjuri.Value.Trim().Length > 0 && !objhelperBAL.checkSpecialChar(txtinjuri.Value.Trim()))
        //{
        //    MessageLBL.Text = specialCharError + " in Cause Of Injury.";
        //    return false;
        //}
        //if (txtinjurydate.Value.Length > 0 && !objhelperBAL.checkDate(txtinjurydate.Value.Trim()))
        //{
        //    MessageLBL.Text = "Date of Accident Date format is wrong.";
        //    return false;
        //}
        //if (casesheettb.Text.Trim().Length > 0 && !objhelperBAL.checkSpecialChar(casesheettb.Text.Trim()))
        //{
        //    MessageLBL.Text = specialCharError + " in High Risk Consent Remarks.";
        //    return false;
        //}
        //if (txtCounselingDoctorRemarks.Text.Trim().Length > 0 && !objhelperBAL.checkSpecialChar(txtCounselingDoctorRemarks.Text.Trim()))
        //{
        //    MessageLBL.Text = specialCharError + " in Counseling Doctor Remarks.";
        //    return false;
        //}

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
                    MessageLBL.Text = "Total Approved Amount is exceeding the basic sum assured " + bsiPolicySum + ". Kindly verify the preauth first submission date";
                    ShowMessage_DOM("", MessageLBL.Text, "", "");
                    return false;
                }
            }

        }
        ///////////////////
        double cap_result = 0;
        HtmlInputText[] Cap_Amt = new HtmlInputText[] { TxtCopayPercent, txtrrent, txtdfee, TxtICUCap, txtmedicine, txticharge, TxtSurgeonChargesCAP, TxtAsstSurgeonCAP, TxtAnesthesiaCAP, txtexpenCAP, txtdfee, txtothers, TxtDurationCAP, TxtOTPackageCAP };
        for (int i = 0; i < Cap_Amt.Length; i++)
        {
            if (Cap_Amt[i].Value.Trim().Length > 0)
            {
                if (!double.TryParse(Cap_Amt[i].Value.Trim(), out cap_result))
                {
                    if (i == 0)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Co-Payment % in numbers.');", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter CAP Details in numbers.');", true);

                    }
                    return false;
                }
            }
        }

        if (TxtClaimno.Text.Trim().Length > 0 && !objhelperBAL.checkSpecialChar(TxtClaimno.Text.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Claim No.";
            ShowMessage_DOM("",  MessageLBL.Text, "","");
            return false;
        }
        if (TxtFileNo.Text.Trim().Length > 0 && !objhelperBAL.checkSpecialChar(TxtFileNo.Text.Trim()))
        {
            MessageLBL.Text = specialCharError + " in File No.";
            ShowMessage_DOM("", MessageLBL.Text, "", "");
            return false;
        }
        if (TxtICD10.Text.Trim().Length > 0 && !objhelperBAL.checkSpecialChar(TxtICD10.Text.Trim()))
        {
            MessageLBL.Text = specialCharError + " in ICD 10 /Procedure Code.";
            ShowMessage_DOM("", MessageLBL.Text, "", "");
            return false;
        }
        //if (TxtCopayPercent.Value.Trim().Length > 0 && !objhelperBAL.checkNumeric(TxtCopayPercent.Value.Trim()))
        //{
        //    MessageLBL.Text = "Please Enter Co-Payment % / Absolute in Numbers.";
        //    return false;
        //}
        if (TxtCoPayRemarks.Text.Trim().Length > 0 && !objhelperBAL.checkSpecialChar(TxtCoPayRemarks.Text.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Co-Payment Remarks.";
            ShowMessage_DOM("", MessageLBL.Text, "", "");
            return false;
        }
        if (txtappamount.Text.Trim().Length == 0 )
        {
            MessageLBL.Text = "Please Enter Approved Amount in Numbers.";
            ShowMessage_DOM("", MessageLBL.Text, "", "");
            return false;
        }
        if (txtappinwords.Value.Trim().Length > 0 && !objhelperBAL.checkSpecialChar(txtappinwords.Value.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Approved Amount in words.";
            ShowMessage_DOM("", MessageLBL.Text, "", "");
            return false;
        }
        if (TxtAdvisedBy.Text.Trim().Length > 0 && !objhelperBAL.checkSpecialChar(TxtAdvisedBy.Text.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Advised By.";
            ShowMessage_DOM("", MessageLBL.Text, "", "");
            return false;
        }
        if (txtaremarks.Value.Trim().Length > 0 && !objhelperBAL.checkSpecialChar(txtaremarks.Value.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Remarks.";
            ShowMessage_DOM("", MessageLBL.Text, "", "");
            return false;
        }
        if (Session["READMSG"] != null)
        {
            if (!Session["READMSG"].ToString().Trim().Equals(LBLRefId.Text.Trim()))
            {
                Session["READMSG"] = null;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please read the intenal message then try to submit.');", true);
                return false;
            }
        }
        else if (ViewState["NOMSG"].Equals("N"))
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please read the intenal message then try to submit..');", true);
            return false;
        }
        Session["READMSG"] = null;
        return true;


    }
    // Karthick changed on flagging end 15-04-2014

    protected void saveDataByApprover()
    {
        string pmjayDateFormat = "yyyy-MM-dd HH:mm:ss";
        string trnDate = DateTime.Now.ToString(pmjayDateFormat);
        DataTable dt = null;
        DataTable dtMasterType = null;
        NewEntityBAL entityBAL = new NewEntityBAL();
        try
        {
            if (validate())   // Karthick changed on flagging 15-04-2014
            {
                string entitycode = Convert.ToString(Session["entitycode"]);
                string strMasterTypeData = "";
                objMasterTypeBAL = new MasterTypeBAL();
                //String cachekeyPCAP = entitycode + "_PCAP_MasterData";
                String cachekeyPCAP = "PCAP_MasterData";
                bool ispackageAllowProcess = true;
                bool isPISEnable = false;
                double dblAppAmount = 0;
                double dblBalAmount = 0;
                if (Cache[cachekeyPCAP] == null)
                {
                    dtMasterType = objMasterTypeBAL.GetMasterTypeData("PCAP", entitycode);
                    strMasterTypeData = Convert.ToString(dtMasterType.Rows[0]["MASTER_DATA"]);
                    Cache.Insert(cachekeyPCAP, strMasterTypeData, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
                }

                strMasterTypeData = (string)Cache[cachekeyPCAP];
                String cachekey = "PISEnable_" + entitycode;
                if (Cache[cachekey] == null)
                {
                    objEnablePayerValidatorRole.isPayerPlatformEnable(entitycode);
                }


                isPISEnable = (bool)Cache[cachekey];
                if (!isPISEnable)
                {
                    if (strMasterTypeData.Trim().ToLower().Equals("no"))
                    {
                        //dblBalAmount  lblPkgBuffer
                        if (Double.TryParse(lblPkgBuffer.Text.ToString(), out dblBalAmount))
                        {
                            if (dblBalAmount <= 0)
                            {
                                ispackageAllowProcess = false;
                            }
                            else if (Double.TryParse(txtappamount.Text.ToString(), out dblAppAmount))
                            {
                                if (dblBalAmount < dblAppAmount)
                                {
                                    ispackageAllowProcess = false;
                                    ispackageAllowProcess = false;
                                }
                            }
                        }
                        string SelectedTPAStatus = ddlstatus.SelectedItem.Text;
                        if (SelectedTPAStatus.Contains("REJECT") || SelectedTPAStatus.Contains("RAISE QUERY") || SelectedTPAStatus.Contains("CANCELLED"))
                        {
                            ispackageAllowProcess = true;
                        }
                    }
                }

                if (ispackageAllowProcess)
                {
                    string issms = "N";
                    string pisEnable_flag = "N";
                    string message = "";
                    string subject = "";
                    string tparesponse = "";
                    string totalAppAmt = "";
                    string caseAppAmt = "";
                    refno = decrefno;
                    userID = Session["userid"].ToString();
                    //string entitycode = Session["entitycode"].ToString();
                    string authno = LBLauthNo.Text.Trim();
                    string copaymenttype = "";
                    string appinwords = "";
                    string rrent = txtrrent.Value.ToString();
                    string dfee = txtdfee.Value.ToString();
                    string others = txtothers.Value.ToString();
                    string Dispensary = "";
                    string AdvisedBy = "";
                    string Claimno = TxtClaimno.Text.ToString();
                    string FileNo = TxtFileNo.Text.ToString();
                    string ICUCap = TxtICUCap.Value.ToString();
                    string AsstSurgeonCAP = TxtAsstSurgeonCAP.Value.ToString();
                    string AnesthesiaCAP = TxtAnesthesiaCAP.Value.ToString();
                    string expenCAP = txtexpenCAP.Value.ToString();
                    string medicine = txtmedicine.Value.ToString();
                    string icharge = txticharge.Value.ToString();
                    string SurgeonChargesCAP = TxtSurgeonChargesCAP.Value.ToString();
                    string OTPackageCAP = TxtOTPackageCAP.Value.ToString();
                    string DurationCAP = TxtDurationCAP.Value.ToString();
                    string CopayPercent = TxtCopayPercent.Value.ToString();
                    string HidAbsValue = txtHidAbsValue.Value.ToString();
                    string polno = "";
                    string treatmentplan = "";
                    string roomtype_tpa = "";
                    string icd10_tpa = "";
                    string inscomp_code = "";
                    string cghszone = "";
                    if (authno.Length > 25)
                    {
                        authno = authno.Substring(0, 25);
                    }
                    string payerremarks = txtaremarks.Value.Trim();
                    if (payerremarks.Length > 4000)
                    {
                        payerremarks = payerremarks.Substring(0, 4000);
                    }
                    string iscopayment = TxtHidCopayment.Value.Trim();
                    if (rbCopayType.SelectedIndex >= 0)
                    {
                        copaymenttype = rbCopayType.SelectedItem.Text;
                    }

                    string copayremarks = TxtCoPayRemarks.Text.Trim();
                    if (copayremarks.Length > 1000)
                    {
                        copayremarks = copayremarks.Substring(0, 1000);
                    }
                    icd10_tpa = TxtICD10.Text.Trim();
                    if (RbTreatmentPlan.SelectedIndex != -1)
                    {
                        treatmentplan = RbTreatmentPlan.SelectedItem.Text;
                    }
                    if (DdlRoomType.SelectedIndex > 0)
                    {
                        roomtype_tpa = DdlRoomType.SelectedItem.Text;
                    }
                    if (DdlInsComp.SelectedIndex > 0)
                    {
                        inscomp_code = DdlInsComp.SelectedValue;
                    }
                    string patient_name = lblpname.Text.Trim();
                    string hosp_name = lblHospname.Text.Trim();
                    string patient_TPA = Session["entityname"].ToString();
                    dt = objpreAuth.GetPreAuthResponseAmount(refno);
                    string preauthstatus = string.Empty;
                    string userrole = Session["userrole"].ToString().ToLower();
                    if (dt.Rows.Count > 0)
                    {
                        DataRow row = dt.Rows[0];
                        ViewState["totalAppAmt"] = row["totalappamount"].ToString();
                        caseAppAmt = row["APPAMOUNT"].ToString();
                        totalAppAmt = row["totalappamount"].ToString();
                        tparesponse = row["tparesponse"].ToString();
                        preauthstatus = row["PREAUTHSTATUS"].ToString();
                    }
                    //if (tparesponse.Length == 0 && preauthstatus != "VALIDATED")
                    //{
                    //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Case is not Validated.');", true);
                    //}
                    if (tparesponse.Length > 3 && userrole != "cmo")
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Request has already been processed.');", true);
                    }
                    else if (tparesponse.Length > 3 && (userrole == "cmo" && tparesponse.ToLower().Contains("cmo")))
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Request has already been processed.');", true);
                    }
                    #region
                    else
                    {
                        bool execute = true;
                        if (ddlstatus.SelectedIndex == 0)
                        {
                            MessageLBL.Text = "Please select a status type";
                            ShowMessage_DOM("", MessageLBL.Text, "", "");
                            execute = false;
                        }
                        double cap_result = 0;
                        HtmlInputText[] Cap_Amt = new HtmlInputText[] { TxtCopayPercent, txtrrent, txtdfee, TxtICUCap, txtmedicine, txticharge, TxtSurgeonChargesCAP, TxtAsstSurgeonCAP, TxtAnesthesiaCAP, txtexpenCAP, txtdfee, txtothers, TxtDurationCAP, TxtOTPackageCAP };
                        for (int i = 0; i < Cap_Amt.Length; i++)
                        {
                            if (Cap_Amt[i].Value.Trim().Length > 0)
                            {
                                if (!double.TryParse(Cap_Amt[i].Value.Trim(), out cap_result))
                                {
                                    if (i == 0)
                                    {
                                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Co-Payment % in numbers.');", true);
                                    }
                                    else
                                    {
                                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter CAP Details in numbers.');", true);

                                    }
                                    execute = false;
                                    break;
                                }
                            }
                        }
                        #region
                        if ((ddlstatus.SelectedItem.Text.Trim() == "APPROVED") || (ddlstatus.SelectedItem.Text.Trim() == "ENHANCED") || (ddlstatus.SelectedItem.Text.Trim() == "EMERGENCY APPROVED"))
                        {
                            decimal appamt = 0;
                            if (txtappamount.Text == "")
                            {
                                MessageLBL.Text = "Please enter approved/enhanced amount";
                                ShowMessage_DOM("", MessageLBL.Text, "", "");
                                execute = false;
                            }
                            else
                            {
                                long result1;
                                if (Int64.TryParse(txtappamount.Text.Trim(), out result1))
                                {
                                    appamt = Convert.ToDecimal(txtappamount.Text);
                                    decimal result;
                                    //if (appamt <= 0)
                                    //{
                                    //    MessageLBL.Text = "Approved/Enhanced Amount should be greater than 0";
                                    //    execute = false;
                                    //}
                                    //else if (Decimal.TryParse(lbltcost.Text.Trim(), out result))
                                    if (Decimal.TryParse(lbltcost.Text.Trim(), out result))
                                    {
                                        if (appamt > Convert.ToDecimal(lbltcost.Text.Trim()))
                                        {
                                            MessageLBL.Text = "Approved/Enhanced Amount cannot Exceed the Requested Amount.";
                                            ShowMessage_DOM("", MessageLBL.Text, "", "");
                                            execute = false;
                                        }
                                    }

                                    cachekey = "PISEnable_" + entitycode;
                                    if (Cache[cachekey] == null)
                                    {
                                        objEnablePayerValidatorRole.isPayerPlatformEnable(entitycode);
                                    }
                                    isPISEnable = (bool)Cache[cachekey];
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
                                                    ShowMessage_DOM("", MessageLBL.Text, "", "");
                                                    execute = false;
                                                }
                                                else if ((validMember_policy.Contains("No")) || (validMember_policy.Contains("Expired")))
                                                {
                                                    MessageLBL.Text = "You Cannot Approve This Case as Member is Invalid or Policy Expired.";
                                                    ShowMessage_DOM("", MessageLBL.Text, "", "");
                                                    execute = false;
                                                }
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    MessageLBL.Text = "Enter Approved/Enhanced Amount in Numbers.";
                                    ShowMessage_DOM("", MessageLBL.Text, "", "");
                                    execute = false;
                                }
                            }
                        }
                        #endregion

                        if ((ddlstatus.SelectedItem.Text.Trim().Contains("RAISE QUERY")) || (ddlstatus.SelectedItem.Text.Trim().Contains("ENHANCE-DENIED")) || (ddlstatus.SelectedItem.Text.Trim() == "NOT ENTITLED") || (ddlstatus.SelectedItem.Text.Trim().Contains("CANCELLED")) || (ddlstatus.SelectedItem.Text.Trim().Contains("REJECT")))
                        {
                            txtappamount.Text = null;
                            txtappinwords.Value = "Zero Only";
                            //appAmt =  txtappamount.Text;
                            appinwords = txtappinwords.Value;
                        }

                        string tpa = Session["entitycode"].ToString();
                        if ((tpa.Contains("CGHS")) || (tpa.Contains("ECHS")))
                        {
                            if (DdlDispensary.SelectedIndex < 1)
                            {
                                MessageLBL.Text = "Please Select CGHS/ECHS Dispensery.";
                                ShowMessage_DOM("", MessageLBL.Text, "", "");
                                execute = false;
                            }
                            else if (TxtAdvisedBy.Text.Trim().Length < 1)
                            {
                                MessageLBL.Text = "Please Enter Advised By.";
                                ShowMessage_DOM("", MessageLBL.Text, "", "");
                                execute = false;
                            }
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
                                    date();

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

                                    Decimal case_AppAmt = Decimal.TryParse(caseAppAmt, out case_AppAmt) ? Convert.ToDecimal(caseAppAmt) : 0;
                                    Decimal totalAmt = Convert.ToDecimal(totalAppAmt);
                                    totalAmt = (totalAmt + appAmt - case_AppAmt);
                                    totalAppAmt = totalAmt.ToString();
                                    if (ddlstatus.SelectedItem.Text.Trim() == "CANCELLED" || ddlstatus.SelectedItem.Text.Trim() == "REJECT")
                                    {
                                        totalAmt = 0;
                                        totalAppAmt = "0";
                                    }





                                    string timeNow = DateTime.Now.ToString();
                                    #region
                                    try
                                    {
                                        bool isfound = false;
                                        if ((entitycode.Contains("CGHS")) || (entitycode.Contains("ECHS")))
                                        {
                                            subject = "Cashless Hospitalization Intimation Status";
                                            if (Cache["AllCGHSData"] == null)
                                            {
                                                objhelperBAL.GetCGHSECHSData();
                                            }
                                            DataTable CghsDT = (DataTable)Cache["AllCGHSData"];

                                            Dispensary = DdlDispensary.SelectedValue.Trim();

                                            foreach (DataRow row in CghsDT.Rows)
                                            {
                                                if (row["CGHSCODE"].ToString().Trim().Equals(Dispensary))
                                                {
                                                    cghszone = row["ZONE"].ToString();
                                                    if (!Lblcghsdisp1.Text.Equals(cghszone))
                                                    {
                                                        isfound = true;
                                                    }
                                                    break;
                                                }
                                            }
                                        }
                                        else
                                        {
                                            subject = "Preauthorization Request Status";
                                        }
                                        string strIsPackageBuffer = lblIsPkgBuffer.Text.ToString();
                                        //Added by Raj on 7-Aug-13: Committee Approved Amount
                                        //To check whether the case is high-end or not and committee remark has calculated. : start
                                        double cmtApprAmt = 0;
                                        string cmtApr = string.Empty;
                                        string isvalidCmmtApr = "SUCCESS";

                                        if (ddl.Trim() == "APPROVED" || ddl.Trim() == "ENHANCED")
                                        {
                                            cmtApprAmt = Convert.ToDouble(txtApprvedCommiteeAmnt.Text.ToString());
                                            cmtApr = objpreAuth.getCommeteeApprvd(refno, entitycode);
                                            if (cmtApr.Length > 0)
                                            {
                                                ViewState["BTN_CMTAPPR"] = "CLICK";
                                                isvalidCmmtApr = ValidCommitteeAprAmnt();

                                            }
                                        }



                                        if (isvalidCmmtApr == "SUCCESS")
                                        {
                                            string pStatus = userrole.ToLower() == "cmo" ? ddl.ToUpper() + "-CMO" : ddl;
                                            string verifyFirstPreauthSubmit = chkFirstSubmitTime.Checked == true ? "Y" : "N";

                                            #region PmJay Transaction
                                            string jsonPmjay = string.Empty;
                                            string jsonPmjayNew = string.Empty;
                                            string HospGrupCode = string.Empty;
                                            DataTable dtGrpHopcode = new DataTable();

                                            PmJayBAL ObjPmJayHospGrupBAL = new PmJayBAL();
                                            dtGrpHopcode = ObjPmJayHospGrupBAL.getHospgrupcode(LblHospcode.Text.Trim());

                                            if (dtGrpHopcode.Rows.Count > 0)
                                            {
                                                DataRow row = dtGrpHopcode.Rows[0];
                                                HospGrupCode = Convert.ToString(row["MapperCode"].ToString());
                                            }
                                            else
                                            {
                                                HospGrupCode = LblHospcode.Text.Trim();
                                            }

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
                                                PmJayTranBO.hospitalId = HospGrupCode;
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
                                                string addate = ViewState["ADATE"] != null ? ViewState["ADATE"].ToString() : DateTime.Now.ToString(format);
                                                if (DateTime.TryParseExact(addate, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out aDate))
                                                {
                                                }
                                                PmJayTranBO.admissionDate = aDate.ToString(pmjayDateFormat);

                                                if (lblExpectedDateOfSurgery.Text.Trim() != "" && lblExpectedDateOfSurgery.Text.Trim().Length == 10)
                                                {
                                                    DateTime tDate;
                                                    string tddate = lblExpectedDateOfSurgery.Text.Trim();
                                                    if (DateTime.TryParseExact(tddate, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out tDate))
                                                    {
                                                    }
                                                    PmJayTranBO.treatmentDate = tDate.ToString(pmjayDateFormat);
                                                }
                                                else
                                                {
                                                    PmJayTranBO.treatmentDate = aDate.ToString(pmjayDateFormat);
                                                }

                                                DateTime dDate;
                                                string dcdate = lblddate.Text.Trim();
                                                if (DateTime.TryParseExact(dcdate, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out dDate))
                                                {
                                                }
                                                PmJayTranBO.dischargeDate = dDate.ToString(pmjayDateFormat);

                                                PmJayTranBO.treatingDoctorRegNo = lblregistrationno.Text.Trim();
                                                PmJayTranBO.treatingDoctorName = lbldoctor.Text.Trim();
                                                PmJayTranBO.treatingDoctorQualification = lblDocDesign.Text.Trim();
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

                                                PmJayTranBO.tpaCode = entitycode;
                                                PmJayTranBO.userId = userID;
                                                PmJayTranBO.cmchistnStatus = pStatus;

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
                                                    DateTime tDate;
                                                    string tddate = lblExpectedDateOfSurgery.Text.Trim();
                                                    if (DateTime.TryParseExact(tddate, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out tDate))
                                                    {
                                                    }
                                                    PmJayTranNewBO.treatmentOrSurgeryDate = tDate.ToString(pmjayDateFormat);
                                                }
                                                else
                                                {
                                                    PmJayTranNewBO.treatmentOrSurgeryDate = aDate.ToString(pmjayDateFormat);
                                                }

                                                PmJayTranNewBO.surgeryStartTime = String.Empty;
                                                PmJayTranNewBO.surgeryEndTime = String.Empty;

                                                PmJayTranNewBO.deathDate = String.Empty;
                                                PmJayTranNewBO.billAmount = "0";
                                                PmJayTranNewBO.billDate = String.Empty;
                                                PmJayTranNewBO.totalClaimAmount = "0";
                                                PmJayTranNewBO.insuranceApprovedAmount = txtappamount.Text.Trim();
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

                                            string pmjay_reff_no = objpreAuth.TPAResponseNew(entitycode, authno, payerremarks, iscopayment, copaymenttype, pStatus, appAmt.ToString(), appinwords, userID, rrent, dfee, others, main, totalAmt.ToString(), refno, Dispensary, AdvisedBy, Claimno, FileNo, ICUCap, AsstSurgeonCAP, AnesthesiaCAP, expenCAP, medicine, icharge, SurgeonChargesCAP, OTPackageCAP, DurationCAP, CopayPercent, HidAbsValue, copayremarks, pisEnable_flag, lblpolno.Text.Trim(), treatmentplan, roomtype_tpa, icd10_tpa, inscomp_code, cghszone, isfound, strIsPackageBuffer, cmtApprAmt, userrole, verifyFirstPreauthSubmit, PmJayTranBO, jsonPmjay, trnDate, jsonPmjayNew);
                                            if (pmjay_reff_no.Length > 0)
                                            {
                                                ObjPmJayBAL.testTransactionService("PREAUTH", PmJayTranBO, pmjay_reff_no);
                                            }
                                            int govhosp = objEmergencyPreauthDraftBAL.checkgovhosp(Convert.ToString(LblHospcode.Text.Trim()));
                                            int count = objpreAuth.GetUpdateRefNoHISCount(refno);
                                            if (govhosp > 0 && count > 0)
                                            {
                                                Pushstatus objip = new Pushstatus();
                                                PostResponse objpost = new PostResponse();
                                                objip.ref_no = refno;
                                                objip.history_id = Convert.ToInt32(ViewState["hid"]);
                                                objip.app_amt = appAmt.ToString();
                                                objip.app_amt_in_words = appinwords;
                                                objip.remarks = payerremarks;
                                                objip.validation_severity = RadSeverity.SelectedValue;
                                                objip.cancelletion_type = "";
                                                objip.validation_Remarks = "";
                                                objip.status = pStatus;
                                                JavaScriptSerializer js = new JavaScriptSerializer();
                                                string jsonData = js.Serialize(objip);
                                                string url = ConfigurationManager.AppSettings["OysisAdmissionInsurance"].ToString();
                                                string message1 = string.Empty;
                                                try
                                                {
                                                    message1 = objpost.PostRequest(url, jsonData);
                                                }
                                                catch (Exception ex)
                                                {
                                                    appErr.Err_Log_Write(url + " ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
                                                }
                                                objEmergencyPreauthDraftBAL.SaveRequest(refno, Convert.ToInt32(ViewState["hid"]), jsonData, message1, "", "OysisAdmissionInsurance");
                                                objpost = null;
                                                objpost = new PostResponse();
                                                pushstatusoys objips = new pushstatusoys();
                                                objips.adm_cas_code = LBLIPNo.Text;
                                                objips.cmchis_ref_no = refno;
                                                objips.cmchis_status = pStatus;
                                                string jsonData1 = js.Serialize(objips);
                                                string url1 = ConfigurationManager.AppSettings["updateStatusCmchis"].ToString();
                                                string message21 = string.Empty;
                                                try
                                                {
                                                    message21 = objpost.PostRequest(url1, jsonData1);
                                                }
                                                catch (Exception ex)
                                                {
                                                    appErr.Err_Log_Write(url1 + " ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
                                                }
                                                objEmergencyPreauthDraftBAL.SaveRequest(refno, Convert.ToInt32(ViewState["hid"]), jsonData, message21, "", "updateStatusCmchis");
                                            }
                                            //Added by Raj Sharma On  5-11-2013 : BSI issue
                                            string strRcardno = lblpolno.Text;
                                            string Cachekey = entitycode + strRcardno + "_BSIcache";
                                            int sessiontimeout = Session.Timeout;
                                            if (Cache[Cachekey] != null)
                                            {
                                                double BalanceAmount = (double)Cache[Cachekey];
                                                BalanceAmount = BalanceAmount - Convert.ToDouble(appAmt);
                                                HttpRuntime.Cache.Insert(Cachekey, BalanceAmount, null, DateTime.Now.AddMinutes(sessiontimeout), TimeSpan.Zero);
                                            }
                                            //End
                                            //End

                                            emailSend = true;
                                            string response = string.Empty;

                                            //SMS integration On 28-May-2013 (Raj Sharma)
                                            string mstpacode = string.Empty;
                                            string userid = Convert.ToString(Session["userid"]);
                                            objMasterTypeBAL = new MasterTypeBAL();
                                            DataTable smsContentDt = new DataTable();
                                            mstpacode = objMasterTypeBAL.GetMasterTypeDataSet("SMSE", "HSPRINT");
                                            string msg = ""; //added by Nithya on 31/7/2014 - show exception
                                                             //if (Convert.ToString(mstpacode).Equals(entitycode))
                                                             //{
                                            int smsLang = 0;
                                            objSMSEmailFooterMsgBAL = new SMSEmailFooterMsgBAL();
                                            if (ddl.Trim() == "APPROVED" || ddl.Trim() == "APPROVED-CMO")
                                            {
                                                smsContentDt = objSMSEmailFooterMsgBAL.getSMSContent(entitycode, "PREAUTH", "APPROVED");
                                            }
                                            else if (ddl.Trim() == "ENHANCED" || ddl.Trim() == "ENHANCED-CMO")
                                            {
                                                smsContentDt = objSMSEmailFooterMsgBAL.getSMSContent(entitycode, "PREAUTH", "ENHANCED");
                                            }
                                            if (smsContentDt.Rows.Count > 0)
                                            {
                                                if (smsContentDt.Rows[0][2] != null)
                                                {
                                                    //Added By Nithya on 31/7/2014 - - send mail to LO & DMO
                                                    try
                                                    {
                                                        SendMail(entitycode, userid, ddl, refno, Convert.ToString(lblpname.Text), Convert.ToString(lblmobile.Text), appAmt.ToString(), totalAppAmt, Convert.ToString(lblHospname.Text), Convert.ToString(LblHospcode.Text), Convert.ToString(lbltpaid.Text), "PREAUTH", Convert.ToString(smsContentDt.Rows[0][1]));
                                                    }
                                                    catch (ThreadAbortException ex)
                                                    {
                                                    }
                                                    catch (HttpException ex)
                                                    {
                                                        //Added by Karthick Hiding error log from user on 16/03/2016
                                                        MessageLBL.Text = Err_Text;
                                                        ShowMessage_DOM("", MessageLBL.Text, "", "");
                                                        appErr.Err_Log_Write("saveDataByApprover ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
                                                    }
                                                    catch (Exception ex)
                                                    {
                                                        //Added by Karthick Hiding error log from user on 16/03/2016
                                                        MessageLBL.Text = Err_Text;
                                                        ShowMessage_DOM("", MessageLBL.Text, "", "");
                                                        appErr.Err_Log_Write("saveDataByApprover ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
                                                    }
                                                    //END

                                                    smsLang = Convert.ToInt16(smsContentDt.Rows[0][2]);
                                                    switch (smsLang)
                                                    {
                                                        case 1:
                                                            SendSMS(entitycode, userid, ddl, refno, Convert.ToString(lblpname.Text), Convert.ToString(lblmobile.Text), appAmt.ToString(), totalAppAmt, Convert.ToString(lblHospname.Text), Convert.ToString(LblHospcode.Text), Convert.ToString(lbltpaid.Text), "PREAUTH", Convert.ToString(smsContentDt.Rows[0][1]), "ENGLISH");
                                                            break;
                                                        case 2:
                                                            SendSMS(entitycode, userid, ddl, refno, Convert.ToString(lblpname.Text), Convert.ToString(lblmobile.Text), appAmt.ToString(), totalAppAmt, Convert.ToString(lblHospname.Text), Convert.ToString(LblHospcode.Text), Convert.ToString(lbltpaid.Text), "PREAUTH", Convert.ToString(smsContentDt.Rows[0][0]), "OTHERS");
                                                            break;
                                                        case 3:
                                                            SendSMS(entitycode, userid, ddl, refno, Convert.ToString(lblpname.Text), Convert.ToString(lblmobile.Text), appAmt.ToString(), totalAppAmt, Convert.ToString(lblHospname.Text), Convert.ToString(LblHospcode.Text), Convert.ToString(lbltpaid.Text), "PREAUTH", Convert.ToString(smsContentDt.Rows[0][1]), "ENGLISH");
                                                            SendSMS(entitycode, userid, ddl, refno, Convert.ToString(lblpname.Text), Convert.ToString(lblmobile.Text), appAmt.ToString(), totalAppAmt, Convert.ToString(lblHospname.Text), Convert.ToString(LblHospcode.Text), Convert.ToString(lbltpaid.Text), "PREAUTH", Convert.ToString(smsContentDt.Rows[0][0]), "OTHERS");
                                                            break;
                                                        default:
                                                            break;

                                                    }
                                                }
                                            }

                                            //}
                                            //End 	
                                            msg += "Response For  " + lblpname.Text + " Is Submitted To " + lblHospname.Text + ""; //changes done by Nithya on 31/7/2014
                                            Session.Add("msg", msg);
                                             message = "Response For  " + lblpname.Text + " Is Submitted To " + lblHospname.Text + "";
                                            string script = "alert('" + message + "'); window.location='" + ResolveUrl("~/PPN/TPA/UI/TPAInbox.aspx") + "';";
                                            ScriptManager.RegisterStartupScript(this, this.GetType(), "preauthMsg", script, true);
                                        }
                                    }
                                    catch (ThreadAbortException ex)
                                    {
                                    }
                                    catch (HttpException ex)
                                    {
                                        //Added by Karthick Hiding error log from user on 16/03/2016
                                        MessageLBL.Text = Err_Text;
                                        ShowMessage_DOM("", MessageLBL.Text, "", "");
                                        appErr.Err_Log_Write("saveDataByApprover ->  " + refno + " - " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
                                    }
                                    catch (Exception ex)
                                    {
                                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "CounterStart=2;enablebutton();", true);
                                        //Added by Karthick Hiding error log from user on 16/03/2016
                                        MessageLBL.Text = "Response cannot be submitted. Please check the  Data & Re-submit.";
                                        ShowMessage_DOM("", MessageLBL.Text, "", "");
                                        appErr.Err_Log_Write("saveDataByApprover ->  " + refno + " - " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
                                    }
                                    finally
                                    {
                                        if (emailSend)
                                        {
                                            string to = lblmail.Text.Trim();
                                            string tomobile = lblmobile.Text.Trim();

                                            if (tomobile.Length > 9)
                                            {
                                                DataTable IsSMSGdt = (DataTable)Application["AllHospitals"];
                                                string hospcode = LblHospcode.Text;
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
                                                    //objSMSEmailFooter.SMSGen(tomobile, smsmessage, smssender);
                                                }
                                            }

                                            if (to.Length > 3)
                                            {
                                                string cc = "";

                                                message = "\n\t\tPATIENT NAME: " + patient_name +
                                                "\n\t\tHOSPITAL: " + hosp_name +
                                                "\n\t\tPAYER: " + patient_TPA +
                                                "\n\t\tPAYER RESPONSE: " + ddl +
                                               "\n\t\tAPPROVED AMOUNT: " + appAmt.ToString() +
                                                "\n\t\tPAYER REMARKS: " + txtaremarks.Value +
                                                "\n\t\tRESPONSE DATE TIME: " + timeNow +
                                                "\n\n\n-------------------------------------------------------------------------------------------------------------------------------------------------------------------\n" +
                                                "POWERED BY  www.remedinet.com .\n\n\n" +
                                                "DISCLAIMER: The information in this message is confidential and may be legally privileged. It is intended solely for the addressee. Access to this message by anyone else is unauthorized. If you are not the intended recipient, any disclosure, copying, or distribution of the message, or any action or omission taken by you in reliance on it, is prohibited and may be unlawful. Please immediately contact the sender if you have received this message in error. The organization is not responsible for any damage caused by a virus or alteration of the e-mail by a third  party or otherwise .The contents of this message may not necessarily represent the views or policies of Remedinet Technologies Private Limited. Thank you: Remedinet Technologies Private Limited.";

                                                //EmailGenerator(to, subject, message);
                                                //objhelperBAL.EmailGenerator(to, cc, subject, message);
                                            }
                                        }
                                    }
                                    #endregion
                                    issms = null;
                                    pisEnable_flag = null;
                                    subject = null;
                                    entitycode = null;
                                    //tparesponseQuery = null;
                                    if (dt != null) dt.Dispose();
                                    tparesponse = null;
                                    totalAppAmt = null;
                                    iscopayment = null;
                                    copaymenttype = null;
                                    copayremarks = null;
                                    treatmentplan = null;
                                    roomtype_tpa = null;
                                    icd10_tpa = null;
                                    inscomp_code = null;
                                }
                                catch (ThreadAbortException ex)
                                {
                                }
                                catch (HttpException ex)
                                {
                                    //Added by Karthick Hiding error log from user on 16/03/2016
                                    MessageLBL.Text = Err_Text;
                                    ShowMessage_DOM("", MessageLBL.Text, "", "");
                                    appErr.Err_Log_Write("saveDataByApprover ->  " + refno + " - " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
                                }
                                catch (Exception ex)
                                {
                                    //Added by Karthick Hiding error log from user on 16/03/2016
                                    MessageLBL.Text = Err_Text;
                                    ShowMessage_DOM("", MessageLBL.Text, "", "");
                                    appErr.Err_Log_Write("saveDataByApprover ->  " + refno + " - " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
                                }
                                finally
                                {

                                    if (emailSend)
                                    {
                                      //  Response.Redirect("TPAInbox.aspx");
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
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Approved Amount Cannot Exceed The Remaining Amount.');", true);
                }
            }
            else
            {
                ModalPopupSave.Hide();
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            MessageLBL.Text = Err_Text;
            ShowMessage_DOM("", MessageLBL.Text, "", "");
            appErr.Err_Log_Write("saveDataByApprover ->  " + refno + " - " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            MessageLBL.Text = Err_Text;
            ShowMessage_DOM("", MessageLBL.Text, "", "");
            appErr.Err_Log_Write("saveDataByApprover ->  " + refno + " - " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
        finally
        {
            entityBAL = null;
        }
        //IF ODRTPA>READ
    }

    ////private System.IO.FileInfo downloadFile(string fixedpath, string buff)
    ////{
    ////    //Added by Nithya on 28/02/2013 - implement secondarypath while downloading
    ////    if (buff.Contains("amp;"))
    ////    {
    ////        buff = buff.Replace("amp;", "");
    ////    }
    ////    string path = fixedpath + buff;
    ////    if (buff.Contains("&"))
    ////    {
    ////        buff = buff.Replace("&", "_");
    ////    }
    ////    if (buff.Contains(" "))
    ////    {
    ////        buff = buff.Replace(" ", "_");
    ////    }
    ////    if (buff.Contains("'"))
    ////    {
    ////        buff = buff.Replace("'", "_");
    ////    }
    ////    if (File.Exists(path) && !File.Exists(fixedpath + buff))
    ////    {
    ////        File.Move(path, fixedpath + buff);
    ////    }
    ////    path = fixedpath + buff;
    ////    System.IO.FileInfo file = new System.IO.FileInfo(path);

    ////    if (file.Exists)
    ////    {
    ////        return file;
    ////    }
    ////    else
    ////    {
    ////        UnZipFile objUnZipFile = new UnZipFile();
    ////        System.IO.FileInfo outFile = objUnZipFile.getZippedFile(file, "PREAUTH");
    ////        return outFile;
    ////    }
    ////}

    protected void Download_Click()
    {
        try
        {
            byte[] returnFile = fBAL.downloadFiles("PREAUTH", GridViewShowUploadedFiles.SelectedRow.Cells[2].Text);   //added by Karthick on 15-12-2014 - file upload download           
            if (returnFile != null)
            {
                string result = System.Text.Encoding.ASCII.GetString(returnFile);
                if (result.Equals("FileServerDown"))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The server is busy. Please download the file after sometime.');", true);
                    MessageLBL.Text = "The server is busy. Please download the file after sometime.";
                    ShowMessage_DOM("", MessageLBL.Text, "", "");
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
                MessageLBL.Text = "This file does not exist.";
                ShowMessage_DOM("", MessageLBL.Text, "", "");
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("Download_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("Download_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void Downloadvidos_Click()
    {
        try
        {
            byte[] returnFile = fBAL.downloadFiles("PREAUTH", GridUploadVedio.SelectedRow.Cells[0].Text);   //added by Karthick on 15-12-2014 - file upload download
            if (returnFile != null)
            {
                string result = System.Text.Encoding.ASCII.GetString(returnFile);
                if (result.Equals("FileServerDown"))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The server is busy. Please download the file after sometime.');", true);
                    MessageLBL.Text = "The server is busy. Please download the file after sometime.";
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
                MessageLBL.Text = "This file does not exist.";
                ShowMessage_DOM("", MessageLBL.Text, "", "");
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("Downloadvidos_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("Downloadvidos_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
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
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("GridViewShowUploadedFiles_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("GridViewShowUploadedFiles_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void GridUploadVedio_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            Downloadvidos_Click();
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("GridUploadVedio_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("GridUploadVedio_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void View_PackageRate_Click(object sender, EventArgs e)
    {
        try
        {
            string payercode = Session["entitycode"].ToString();
            string providercode = LblHospcode.Text;
            string providername = lblHospname.Text.Replace("'", " ");
            string packagegrade = objPackage.GetProviderPackageGrade(payercode, providercode);
            if (Check_PackageRateAvailable(payercode, providercode))
            {
                //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.open(\"TPAViewPackageRate.aspx?Providercode=" + providercode + "&Providername=" + providername + "\",'popup_window','width=1100,height=700,scrollbars=yes,resizable=yes','popup_window.focus()');", true);
                //string urlpath =QueryStringModule.Encrypt("TPAPackageFileData.aspx?Providercode=" + providercode + "&Providername=" + providername + "&Grade=" + packagegrade );
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.open(\"TPAPackageFileData.aspx?Providercode=" + QueryStringModule.EncryptParam("Providercode", providercode) + "&Providername=" + QueryStringModule.EncryptParam("Providername", providername) + "&Grade=" + QueryStringModule.EncryptParam("Grade", packagegrade) + "\",'popup_window','width=1100,height=700,scrollbars=yes,resizable=yes','popup_window.focus()');", true);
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

    protected void lnkMoUs_Click(object sender, EventArgs e)
    {
        try
        {
            string payercode = Session["entitycode"].ToString();
            string providercode = LblHospcode.Text;
            string providername = lblHospname.Text.Replace("'", " ");

            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.open(\"../../../LabSync/MoUDataEntity.aspx?entitycode=" + QueryStringModule.EncryptParam("entitycode", providercode) + "&ENTITYNAME=" + QueryStringModule.EncryptParam("ENTITYNAME", providername) + "\",'popup_window','width=1100,height=700,scrollbars=yes,resizable=yes','popup_window.focus()');", true);
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("lnkMoUs_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("lnkMoUs_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void BtnSaveYes_Click(object sender, EventArgs e)
    {
        try
        {
            string userrole = Convert.ToString(Session["userRole"]);
            if (userrole.ToLower() == "validator")
                saveDatabyValidator();
            else if (userrole.ToLower() == "approver" || userrole.Contains("CMO") || userrole.Contains("Claims Head"))
                saveDataByApprover();
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            MessageLBL.Text = Err_Text;
            ShowMessage_DOM("", MessageLBL.Text, "", "");
            appErr.Err_Log_Write("BtnSaveYes_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            MessageLBL.Text = Err_Text;
            ShowMessage_DOM("", MessageLBL.Text, "", "");
            appErr.Err_Log_Write("BtnSaveYes_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void BtnSaveNo_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Redirect("TPAInbox.aspx");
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


    protected void BtnClaimRem_Click(object sender, EventArgs e)
    {
        bool isEnrolment = false;
        if (hidEnrolmentType.Value.ToString() == "0" || hidEnrolmentType.Value.ToString() == "6")
        {
            isEnrolment = true;
            ModalPopupSave.Show();
        }

        if (isEnrolment == false)
            saveDatabyValidator();
    }
    //protected void InternalMessage_Click(object sender, EventArgs e)
    //{
    //    //ViewState["InternalMsg"].ToString();
    //    txtintmsg.Text = "Y";
    //    ViewState["NOMSG"] = "Y";
    //    Response.Redirect(QueryStringModule.Encrypt(ViewState["InternalMsg"].ToString()));
    //}

    protected void ImageButton1_Click(object sender, EventArgs e)
    {
        bool isEnrolment = false;
        if (hidEnrolmentType.Value.ToString() == "0" || hidEnrolmentType.Value.ToString() == "6")
        {
            isEnrolment = true;
            ModalPopupExtender1.Hide();
            ModalPopupExtender2.Hide();
            ModalPopupSave.Show();
        }

        if (isEnrolment == false)
            saveDataByApprover();
    }


    protected void saveDatabyValidator()
    {
        objEnablePayerValidatorRole = new EnablePayerValidatorRoleBAL();
        DataTable dt = null;
        string validatorid = "";
        string hid = Convert.ToString(ViewState["hid"]).Trim();
        refno = LBLRefId.Text.Trim();
        string userrole = Convert.ToString(Session["userRole"]);
        string entitycode = Convert.ToString(Session["entitycode"]);
        string userid = Session["userid"].ToString();
        bool IsSeniorValidatorRoleEnable = false;
        Pushstatus objip = new Pushstatus();
        PostResponse objpost = new PostResponse();
        int govhosp = objEmergencyPreauthDraftBAL.checkgovhosp(Convert.ToString(LblHospcode.Text.Trim()));
        int count = objpreAuth.GetUpdateRefNoHISCount(refno);
        try
        {
            if (validateRemarks())           // Karthick changed on flagging 15-04-2014
            {
                objEnablePayerValidatorRole = new EnablePayerValidatorRoleBAL();
                //IsSeniorValidatorRoleEnable = objEnablePayerValidatorRole.isSeniorRoleEnable(entitycode);
                if (userrole.Equals("Senior Validator"))
                {
                    if (IsSeniorValidatorRoleEnable == true)
                    {
                        if (ddlstatus.SelectedItem.Text.Length > 3)
                        {
                            string status = ddlstatus.SelectedItem.Text;
                            string SeniorvalRemarks = "";
                            //SeniorvalRemarks = txtSeValRemarks.Text.Trim();
                            if (SeniorvalRemarks.Length > 5)
                            {
                                string cancelType = DdlCancellationType.SelectedValue != "0" ? DdlCancellationType.SelectedItem.Text : ""; //Added by Nithya on 7/5/2015 - cancel with RAISE QUERY
                                objpreAuth.UpdateSeniorValidatorDetails(userid, SeniorvalRemarks, status, refno, hid, cancelType);
                                //objpreAuth.UpdateInsertTPADetailsHistoryTable(status, refno, hid);
                                objpreAuth.UpdateSeniorResponseValidatorDetails(status, userid, refno, hid);

                                if (govhosp > 0 && count > 0)
                                {
                                    objip.ref_no = refno;
                                    objip.history_id = Convert.ToInt32(hid);
                                    objip.app_amt = "0.0";
                                    objip.app_amt_in_words = "";
                                    objip.remarks = SeniorvalRemarks;
                                    objip.validation_severity = RadSeverity.SelectedValue;
                                    objip.cancelletion_type = cancelType;
                                    objip.validation_Remarks = SeniorvalRemarks;
                                    objip.status = status;
                                    JavaScriptSerializer js = new JavaScriptSerializer();
                                    string jsonData = js.Serialize(objip);
                                    string url = ConfigurationManager.AppSettings["OysisAdmissionInsurance"].ToString();
                                    string message = string.Empty;
                                    try
                                    {
                                        message = objpost.PostRequest(url, jsonData);
                                    }
                                    catch (Exception ex)
                                    {
                                        appErr.Err_Log_Write(url + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
                                    }

                                    objEmergencyPreauthDraftBAL.SaveRequest(refno, Convert.ToInt32(hid), jsonData, message, "", "OysisAdmissionInsurance");
                                }
                                Session["msg"] = "Senior Validation Remarks for " + lblpname.Text + " is Updated.";
                                Response.Redirect("TPAInbox.aspx", false);
                            }
                            else
                            {
                                MessageLBL.Text = "Please Enter Senior Validation Remarks.";
                                ShowMessage_DOM("", MessageLBL.Text, "", "");
                            }
                        }
                        else
                        {
                            MessageLBL.Text = "Please Select Status.";
                            ShowMessage_DOM("", MessageLBL.Text, "", "");
                        }
                    }
                }
                else
                {
                    string valRemarks = TxtValidation.Text.Trim();
                    if (valRemarks.Length > 5)
                    {


                        dt = objhelperBAL.GetRefNOValidatorID(refno, hid);


                        if (dt.Rows.Count > 0)
                        {
                            DataRow row = dt.Rows[0];
                            validatorid = row["VID"].ToString();
                        }

                        if (validatorid.Length > 2)
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Validation Remarks has already been Updated.');", true);
                        }
                        else
                        {
                            if (valRemarks.Length > 1000)
                            {
                                valRemarks = valRemarks.Substring(0, 1000);
                            }
                            string severity = RadSeverity.SelectedValue;
                            valRemarks = severity + ": " + valRemarks;
                            bool isupdate = false;
                            //  try
                            //  {
                            string isexist = Convert.ToString(ViewState["isvalidexist"]);
                            string cancelType = DdlCancellationType.SelectedValue != "0" ? DdlCancellationType.SelectedItem.Text : ""; //Added by Nithya on 7/5/2015 - cancel with RAISE QUERY
                            //objpreAuth.UpdateInsertCGHSPreauthValidation(userid, valRemarks, refno, hid, isexist, cancelType);

                            string preauth_status = "";
                            if ((entitycode.Contains("CGHS")) || (entitycode.Contains("ECHS")))
                            {
                                preauth_status = "ACKNOWLEDGED";
                            }
                            else
                            {
                                preauth_status = "VALIDATED";
                            }

                            //objpreAuth.UpdateInsertTPADetailsHistoryTable(preauth_status, refno, hid, cancelType);

                            objpreAuth.Preauth_SaveBy_Validator(refno, hid, userid, valRemarks, preauth_status, cancelType, isexist);
                            if (govhosp > 0 && count > 0)
                            {
                                objip.ref_no = refno;
                                objip.history_id = Convert.ToInt32(hid);
                                objip.app_amt = "0.0";
                                objip.app_amt_in_words = "";
                                objip.remarks = valRemarks;
                                objip.validation_severity = RadSeverity.SelectedValue;
                                objip.cancelletion_type = cancelType;
                                objip.validation_Remarks = valRemarks;
                                objip.status = preauth_status;
                                JavaScriptSerializer js = new JavaScriptSerializer();
                                string jsonData = js.Serialize(objip);
                                string url = ConfigurationManager.AppSettings["OysisAdmissionInsurance"].ToString();
                                string message = string.Empty;
                                try
                                {
                                    message = objpost.PostRequest(url, jsonData);
                                }
                                catch (Exception ex)
                                {
                                    appErr.Err_Log_Write(url + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
                                }
                                objEmergencyPreauthDraftBAL.SaveRequest(refno, Convert.ToInt32(hid), jsonData, message, "", "OysisAdmissionInsurance");
                            }
                            isupdate = true;
                            if (isupdate)
                            {
                                ViewState["isvalidexist"] = "yes";
                                Session["msg"] = "Validation Remarks for " + lblpname.Text + " is Updated.";
                                Response.Redirect("TPAInbox.aspx", false);
                            }
                            else
                            {
                                MessageLBL.Text = "Validation Remarks cannot be Updated...Please Check the data and try again.";
                                ShowMessage_DOM("", MessageLBL.Text, "", "");
                            }

                            // }
                        }
                    }
                    else
                    {
                        MessageLBL.Text = "Please Enter Claims Validation Remarks.";
                        ShowMessage_DOM("", MessageLBL.Text, "", "");
                    }
                }
            }
            else
            {
                ModalPopupSave.Hide();
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("saveDatabyValidator ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("saveDatabyValidator ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    protected void LBApprovalLetter_Click(object sender, EventArgs e)
    {
        try
        {
            string tpacode = Session["entitycode"].ToString();
            string historyId = ((LinkButton)sender).CommandArgument;
            refno = Convert.ToString(decrefno).Trim();
            string tparesponse = objpreAuth.GetTpaResponse(refno, historyId);
            if (tparesponse.Length < 3)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('TPA has not responded yet.')", true);
            }
            else
            {
                string TPAResponseLetter = objhelperBAL.GetApprovalForm(tpacode, tparesponse);
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.open('../../../PPN/Hospital/UI/" + TPAResponseLetter + "?refno=" + QueryStringModule.EncryptParam("refno", refno) + "&historyid=" + QueryStringModule.EncryptParam("historyid", historyId) + "','Form','menubar=1,scrollbars=1,resizable=1,height=800,width=900');", true);
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("LBApprovalLetter_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("LBApprovalLetter_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }
    protected void GridCardData_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (!IsCallback)
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    HyperLink hyper = (HyperLink)e.Row.Cells[0].Controls[0];
                    string url = hyper.NavigateUrl.ToString();
                    hyper.NavigateUrl = QueryStringModule.Encrypt(url);
                }
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("GridCardData_RowDataBound ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("GridCardData_RowDataBound ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }
    protected void HistoryGridView_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.DataItem != null)
            {
                string buff = (string)DataBinder.Eval(e.Row.DataItem, "historyid");
                ((LinkButton)e.Row.FindControl("LBApprovalLetter")).CommandArgument = buff;
            }
            if (!IsCallback)
            {
                string userrole = Convert.ToString(Session["userrole"]);

                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    string commappfile = Convert.ToString(ViewState["commiteeappfile"]);
                    HyperLink hplink = (HyperLink)e.Row.Cells[0].Controls[0];
                    string hid = hplink.Text;
                    hplink.NavigateUrl = QueryStringModule.Encrypt("TPAhistoryView.aspx?refno=" + refno + "&historyid=" + hid);
                    if (userrole.Equals("Viewer"))
                    {
                        if (commappfile.Length > 3)
                        {
                            hplink.NavigateUrl = QueryStringModule.Encrypt("TPAhistoryView.aspx?refno=" + refno + "&historyid=" + hid + "&commappfile=" + commappfile);
                        }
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
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("HistoryGridView_RowDataBound ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("HistoryGridView_RowDataBound ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void LbDownloadAll_OnClick(object sender, EventArgs e)
    {
        DataTable dt = null;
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



            string[] fPath = new string[20];
            FileInfo filetotal, tempfile;
            string fext = "";
            bool flagcreate = false;
            bool isopen = true;
            string fixedpath = "D:\\Application\\Testing\\MIZORAM\\CMCHISTN_App\\Backup\\PREAUTH\\"; //string fixedpath = fBAL.getUploadPath("PREAUTH"); //added by Karthick on 15-12-2014 - file upload download


            string pdfFilePath = fixedpath + refno + "_" + lblHospname.Text.Trim() + ".pdf";
            string zipFilePath = fixedpath + refno + "_" + lblHospname.Text.Trim() + ".zip";
            // Modified by Karthi download / upload on  23-04-2014
            pdfFilePath = objUnZipFile.ReplaceSpecialCharacters(pdfFilePath);
            zipFilePath = objUnZipFile.ReplaceSpecialCharacters(zipFilePath);
            dt = objpreAuth.GetBrowserFiles("13DEMOH01184");
            int index = 0;

            foreach (DataRow row in dt.Rows)
            {
                if (row[0] != DBNull.Value)
                {
                    string value = Convert.ToString(row[0]);

                    if (value.Length > 4)
                    {
                        string outFile = fBAL.downloadConsolidatedFiles("PREAUTH", value, TempPath);
                        fPath[index] = !string.IsNullOrEmpty(outFile) ? outFile : null;

                        if (outFile == "FileServerDown")
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The server is busy. Please download the file after sometime.');", true);
                            return;
                        }

                        index++;
                    }
                }
            }



            //Check for the newly uploaded files
            filetotal = new FileInfo(zipFilePath);
            if (filetotal.Exists)
            {
                for (int i = 0; i < 20; i++)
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


                        for (int i = 0; i < 20; i++)
                        {
                            if (fPath[i] != null)
                            {
                                //if (File.Exists(fPath[i]))
                                //{
                                string filetotalext = fPath[i];
                                if (i < 5)
                                {
                                    int len = filetotalext.LastIndexOf("\\") + refno.Length + 1;
                                    fname = (filetotalext.Remove(0, len));
                                }
                                else
                                {
                                    int len = filetotalext.LastIndexOf("\\") + refno.Length;
                                    fname = (filetotalext.Remove(0, fixedpath.Length + refno.Length));
                                }
                                int pos = filetotalext.LastIndexOf(".");
                                fext = filetotalext.Substring(pos, filetotalext.Length - pos);
                                fext = fext.ToLower();
                                if (fext == ".pdf")
                                {
                                    PdfReader.unethicalreading = true;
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
                    //LblMsg.Text = "Consolidated PDF file cannot be generated... Please download individual files " + ex.ToString();
                    //Added by Karthick Hiding error log from user on 16/03/2016
                    //MessageLBL.Text = Err_Text;
                    appErr.Err_Log_Write("LbDownloadAll_OnClick ->  " + refno + " - " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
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
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Uploaded file(s) doesn't exist.');", true);
                }
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("LbDownloadAll_OnClick ->  " + refno + " - " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("LbDownloadAll_OnClick ->  " + refno + " - " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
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

    protected void LBFieldReport_Click(object sender, EventArgs e)
    {
        try
        {
            byte[] returnFile = fBAL.downloadFiles("PREAUTH", LBFieldReport.Text.Trim());   //added by Karthick on 15-12-2014 - file upload download            
            if (returnFile != null)
            {
                string result = System.Text.Encoding.ASCII.GetString(returnFile);
                if (result.Equals("FileServerDown"))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The server is busy. Please download the file after sometime.');", true);
                    MessageLBL.Text = "The server is busy. Please download the file after sometime.";
                    ShowMessage_DOM("", MessageLBL.Text, "", "");
                }
                else
                {
                    Response.Clear();
                    Response.AddHeader("Content-Disposition", "attachment; filename=" + LBFieldReport.Text.Trim());
                    Response.AddHeader("Content-Length", returnFile.Length.ToString());
                    Response.ContentType = "application/octet-stream";
                    Response.BinaryWrite(returnFile);
                    Response.End();
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('This file does not exist in the Server.');", true);
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("LBFieldReport_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("LBFieldReport_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void BtnSubmitVisit_Click(object sender, EventArgs e)
    {
        try
        {
            refno = decrefno.ToString().Trim();
            string remarks = TxtFieldRemarks.Text.Trim();
            string userdata = DdlFieldDoc.SelectedValue.ToString();
            string DocId = "";
            string mobile = "";
            string email = "";
            string[] DocData = userdata.Split('|');
            if (DocData.Length == 3)
            {
                DocId = DocData[0].Trim();
                mobile = DocData[1].Trim();
                email = DocData[2].Trim();
            }
            if (DdlFieldDoc.SelectedIndex > 0)
            {
                if (remarks.Length > 2)
                {
                    if (remarks.Length > 0 && !objhelperBAL.checkSpecialChar(remarks))
                    {
                        MessageLBL.Text = specialCharError + " in Field Remarks.";
                        ShowMessage_DOM("", MessageLBL.Text, "", "");
                        return;
                    }

                    PPNPatientAdditionalInfoBO BO = new PPNPatientAdditionalInfoBO();
                    BO.ASSIGNED_DOCTORID = DocId;
                    BO.ASSIGNED_DOCTOR = DdlFieldDoc.SelectedItem.Text;
                    BO.ASSIGNED_REMARKS = remarks;
                    BO.ASSIGNEDBY = Convert.ToString(Session["userid"]);
                    BO.REFNO = refno;
                    string HID = Convert.ToString(ViewState["hid"]);
                    objpreAuth.UpdatePPNPatAddInfo(BO, HID);
                    bool emailsend = false;
                    try
                    {
                        emailsend = true;
                        ModalPopupExtender2.Hide();
                    }
                    catch (ThreadAbortException ex)
                    {
                    }
                    catch (Exception ex)
                    {
                        //MessageLBL.Text = "There seems to be an exception.";
                        //Added by Karthick Hiding error log from user on 16/03/2016
                        MessageLBL.Text = Err_Text;
                        ShowMessage_DOM("", MessageLBL.Text, "", "");
                        appErr.Err_Log_Write("BtnSubmitVisit_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
                    }
                    finally
                    {
                        try
                        {
                            if (emailsend)
                            {
                                if (mobile.Length > 9)
                                {
                                    string smsmessage = "Field Doctor Visit Required for the Preauth with REF ID: " + LBLRefId.Text +
                                        "\nPATIENT NAME: " + lblpname.Text +
                                    "\nHOSPITAL: " + lblHospname.Text +
                                    "\nPOWERED BY www.remedinet.com";
                                    string smssender = " ePreAuth";
                                    objSMSEmailFooter.SMSGen(mobile, smsmessage, smssender);

                                }

                                if (email.Length > 5)
                                {
                                    string cc = "";
                                    string subject = "Field doctor visit Required for the Preauth with REF ID: " + LBLRefId.Text;
                                    string message = "Dear " + DdlFieldDoc.SelectedItem.Text + ",\n\t Field doctor visit Required for the Preauth with REF ID :" + LBLRefId.Text +
                                     "\n\tPATIENT NAME: " + lblpname.Text +
                                     "\n\tHOSPITAL: " + lblHospname.Text +
                                     "\n\tREMARKS: " + TxtFieldRemarks.Text.Trim() +
                                     "\n\n\n-------------------------------------------------------------------------------------------------------------------------------------------------------------------\n" +
                                     "POWERED BY  www.remedinet.com .\n\n\n" +
                                     "DISCLAIMER: The information in this message is confidential and may be legally privileged. It is intended solely for the addressee. Access to this message by anyone else is unauthorized. If you are not the intended recipient, any disclosure, copying, or distribution of the message, or any action or omission taken by you in reliance on it, is prohibited and may be unlawful. Please immediately contact the sender if you have received this message in error. The organization is not responsible for any damage caused by a virus or alteration of the e-mail by a third  party or otherwise .The contents of this message may not necessarily represent the views or policies of Remedinet Technologies Private Limited. Thank you: Remedinet Technologies Private Limited.";
                                    objhelperBAL.EmailGenerator(email, cc, subject, message);
                                }
                            }
                        }
                        finally
                        {
                            if (emailsend)
                            {
                                Session["msg"] = "";
                                Session["msg"] = "Request for Field Visit report has been Assigned to " + DdlFieldDoc.SelectedItem.Text + " \n ";
                                Response.Redirect("TPAInbox.aspx");
                            }
                        }
                    }
                }
                else
                {
                    MessageLBL.Text = "Please Enter Remarks.";
                    ShowMessage_DOM("", MessageLBL.Text, "", "");
                }
            }
            else
            {
                MessageLBL.Text = "Please Select Assigned Doctor";
                ShowMessage_DOM("", MessageLBL.Text, "", "");
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnSubmitVisit_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnSubmitVisit_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void BtnCancelPreauth_Click(object sender, EventArgs e)
    {
        //NOT REQUIRED. IT'S CALLING STAR PROCEDURE
        NewEntityBAL entityBAL = new NewEntityBAL();
        bool emailsend = false;
        string msg = "";
        string pmjayDateFormat = "yyyy-MM-dd HH:mm:ss";
        string trnDate = DateTime.Now.ToString(pmjayDateFormat);
        try
        {
            if (TxtCancelRemarks.Text.Trim().Length < 2)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please enter the Cancellation Remarks.');", true);
                return;
            }
            if (TxtCancelRemarks.Text.Trim().Length > 0 && !objhelperBAL.checkSpecialChar(TxtCancelRemarks.Text.Trim()))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert(' " + specialCharError + " in Cancellation Remarks.');", true);
                return;
            }
            string userid = Convert.ToString(Session["userid"]);
            decimal appamt = 0;
            refno = decrefno.ToString();
            string remarks = TxtCancelRemarks.Text.Trim();
            if (remarks.Length > 4000)
            {
                remarks = remarks.Substring(0, 4000);
            }
            string preauthstatus = "";
            string userrole = Convert.ToString(Session["userRole"]);
            if (userrole.ToLower().Contains("cmo"))
            {
                preauthstatus = "CANCELLED-CMO";
            }
            else if (userrole.ToLower().Contains("claims head"))
            {
                preauthstatus = "CANCELLED-CLAIMS HEAD";
            }

            #region PmJay Transaction
            string entitycode = Convert.ToString(Session["entitycode"]);
            string jsonPmjay = string.Empty;
            string jsonPmjayNew = string.Empty;
            string HospGrupCode = string.Empty;
            DataTable dtGrpHopcode = new DataTable();

            PmJayBAL ObjPmJayHospGrupBAL = new PmJayBAL();
            dtGrpHopcode = ObjPmJayHospGrupBAL.getHospgrupcode(LblHospcode.Text.Trim());

            if (dtGrpHopcode.Rows.Count > 0)
            {
                DataRow row = dtGrpHopcode.Rows[0];
                HospGrupCode = Convert.ToString(row["MapperCode"].ToString());
            }
            else
            {
                HospGrupCode = LblHospcode.Text.Trim();
            }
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
                PmJayTranBO.hospitalId = HospGrupCode;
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
                string addate = ViewState["ADATE"] != null ? ViewState["ADATE"].ToString() : DateTime.Now.ToString(format);
                if (DateTime.TryParseExact(addate, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out aDate))
                {
                }
                PmJayTranBO.admissionDate = aDate.ToString(pmjayDateFormat);

                DateTime tDate;
                string tddate = ViewState["ADATE"] != null ? ViewState["ADATE"].ToString() : DateTime.Now.ToString(format);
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
                PmJayTranBO.trnStatus = ObjPmJayBAL.getPmJayTransactionStatus("PREAUTH", preauthstatus);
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

                PmJayTranBO.tpaCode = entitycode;
                PmJayTranBO.userId = userid;
                PmJayTranBO.cmchistnStatus = preauthstatus;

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

            string pmjay_reff_no = objpreAuth.CancelPreauthCMO(refno, appamt, userid, remarks, preauthstatus, entitycode, jsonPmjay, trnDate, jsonPmjayNew);
            if (pmjay_reff_no.Length > 0)
            {
                ObjPmJayBAL.testTransactionService("PREAUTH", PmJayTranBO, pmjay_reff_no);
            }

            emailsend = true;
            msg = "Preauth for " + lblpname.Text + " with refno " + refno + " has been Cancelled.";
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + Err_Text + ");", true);
            appErr.Err_Log_Write("BtnCancelPreauth_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        finally
        {
            if (emailsend)
            {
                Session["msg"] = msg;
                Response.Redirect("TPAInbox.aspx");
            }
            entityBAL = null;
        }
    }

    protected void BtnUnlock_Click(object sender, EventArgs e)
    {
        try
        {
            string userrole = Convert.ToString(Session["userRole"]);
            refno = LBLRefId.Text.Trim();
            string cachkey = "PREAUTH" + refno + userrole;
            Cache.Remove(cachkey);
            Session["msg"] = "Preauth for Ref No: " + refno + " has been Unlocked. \n ";
            Server.Transfer("TPAInbox.aspx");
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnUnlock_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnUnlock_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void btnCaseWithHeld_Click(object sender, EventArgs e)
    {

        try
        {
            if (decrefno != null)
            {
                refno = Convert.ToString(decrefno);
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.open('CaseWithHeldHistory.aspx?REFNO=" + QueryStringModule.EncryptParam("REFNO", refno) + "'); ", true);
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

    protected void lnkCommteAppFile_Click(object sender, EventArgs e)
    {
        try
        {
            string filename = lnkCommteAppFile.Text.Trim();
            Download_Click(filename);
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            MessageLBL.Text = Err_Text;
            appErr.Err_Log_Write("lnkCommteAppFile_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            MessageLBL.Text = Err_Text;
            appErr.Err_Log_Write("lnkCommteAppFile_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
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

    //Added by Raj on 7-Aug-13: Committee Approved Amount
    //To check whether the case is high-end or not and committee remark has calculated. : start
    protected void ddlstatus_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string status = ddlstatus.SelectedItem.Text.Trim().ToUpper();

            // Statuses that must set amount = 0
            bool shouldZero =
                status.Contains("RAISE QUERY") ||
                status.Contains("ENHANCE-DENIED") ||
                status == "NOT ENTITLED" ||
                status.Contains("CANCELLED") ||
                status.Contains("REJECT");

            if (shouldZero)
            {
                txtappamount.Text = "0";
                txtappinwords.Value = "Zero Only";
            }
            else
            {
                decimal treatmentCost = Convert.ToDecimal(ViewState["ApprovedAmount"]);
                
                    txtappamount.Text = Math.Round(treatmentCost, 0).ToString(); // Rounds to nearest integer
                    txtappinwords.Value = ConvertToWords(treatmentCost) + " Rupees Only";
                
            }

            // Existing code
            string entitycode = Convert.ToString(Session["entitycode"]);
            string refno = !string.IsNullOrEmpty(decrefno) ? Convert.ToString(decrefno) : string.Empty;

            string cmtApr = objpreAuth.getCommeteeApprvd(refno, entitycode);
            if (cmtApr.Length > 0)
            {
                ValidCommitteeAprAmnt();
            }
        }
        catch { }
    }

    //End

    #endregion

    #region PRIVATE METHODS

    private void FillCancelDdl()
    {
        objMasterTypeBAL = new MasterTypeBAL();
        DataTable dt = new DataTable();
        string mastertypeEntitycode = "HSPRINT";
        string mastertypecode = "CVAL";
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
            appErr.Err_Log_Write("FillCancelDdl ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        finally
        {

        }
    }

    //Added by Raj on 7-Aug-13: Committee Approved Amount
    //To check whether the case is high-end or not and committee remark has calculated. : start
    private string ValidCommitteeAprAmnt()
    {
        string isvalid = "Fail";
        try
        {

            double aprmt = 0;
            double cmmtiapramnt = 0;
            double diff;
            double bsa = 0;
            txtaremarks.Disabled = false;


            //bsa = Convert.ToDouble(lblPkgBuffer.Text);

            //    if (double.TryParse(lblPkgBuffer.Text.ToString(), out bsa))
            //    {
            //        bsa = bsa;

            //    }

            //cmmtiapramnt = Convert.ToDouble(txtApprvedCommiteeAmnt.Text);

            //            if (double.TryParse(txtApprvedCommiteeAmnt.Text.ToString(), out cmmtiapramnt))
            //            {

            //                cmmtiapramnt = cmmtiapramnt;

            //            }
            //aprmt = Convert.ToDouble(txtappamount.Text);

            //    if (double.TryParse(txtappamount.Text.ToString(), out aprmt))
            //    {
            //        aprmt = aprmt;

            //    }

            if (Double.TryParse(Convert.ToString(lblPkgBuffer.Text), out bsa))
            {
            }
            if (Double.TryParse(Convert.ToString(txtApprvedCommiteeAmnt.Text), out cmmtiapramnt))
            {
            }
            if (Double.TryParse(Convert.ToString(txtappamount.Text), out aprmt))
            {
            }

            if (cmmtiapramnt > 0)
            {

                if (ddlstatus.SelectedItem.Text == "APPROVED" || ddlstatus.SelectedItem.Text == "ENHANCED")
                {
                    //cmmtiapramnt > bsa commented by nithya on 07-01-2019
                    //if (cmmtiapramnt > bsa)
                    //{
                    //if (bsa.Equals(aprmt))
                    //{

                    //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('Checking Comittee Approved Amount');", true);
                    string entitycode = Convert.ToString(Session["entitycode"]);
                    refno = Convert.ToString(decrefno);
                    string highendProc = string.Empty;
                    //Added by Nithya on 05/02/2014
                    cmchistnPolicyNo = entitycode == DemoTNEntitycode ? DemocmchistnPolicyNo : cmchistnPolicyNo;
                    highendProc = objpreAuth.getHighEndPackage(entitycode, cmchistnPolicyNo, refno);
                    string highendProcWithCode = string.Empty;


                    if (ViewState["PACKAGE_PRO"] != null)
                    {

                        highendProcWithCode = Convert.ToString(ViewState["PACKAGE_PRO"]);


                        if (highendProcWithCode.Contains(highendProc))
                        {
                            highendProc = highendProcWithCode;
                        }
                    }


                    if (ViewState["PACKAGE_PROC2"] != null)
                    {
                        highendProcWithCode = Convert.ToString(ViewState["PACKAGE_PROC2"]);
                        if (highendProcWithCode.Contains(highendProc))
                        {
                            highendProc = highendProcWithCode;
                        }
                    }
                    if (ViewState["PACKAGE_PROC3"] != null)
                    {
                        highendProcWithCode = Convert.ToString(ViewState["PACKAGE_PROC3"]);
                        if (highendProcWithCode.Contains(highendProc))
                        {
                            highendProc = highendProcWithCode;
                        }
                    }
                    if (ViewState["PACKAGE_PROC4"] != null)
                    {
                        highendProcWithCode = Convert.ToString(ViewState["PACKAGE_PROC4"]);
                        if (highendProcWithCode.Contains(highendProc))
                        {
                            highendProc = highendProcWithCode;
                        }
                    }
                    if (ViewState["PACKAGE_PROC5"] != null)
                    {
                        highendProcWithCode = Convert.ToString(ViewState["PACKAGE_PROC5"]);
                        if (highendProcWithCode.Contains(highendProc))
                        {
                            highendProc = highendProcWithCode;
                        }
                    }


                    diff = cmmtiapramnt - aprmt;

                    //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(diff);", true);

                    txtaremarks.Value = "Total amount approved by expert committee for the high end procedure " + highendProc.Replace("<", "Less Than").Replace("--", "-")
                                        + " is Rs. " + cmmtiapramnt.ToString() + ". Out of this"
                                        + " Rs. " + aprmt.ToString() + " will be released by UIIC/Insurer"
                                        + " and  the Balance of Rs. " + diff.ToString() + " will be released by TNHSP.";

                    //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(txtaremarks.Value);", true);

                    isvalid = "SUCCESS";
                    if (ViewState["BTN_CMTAPPR"].ToString() == "CLICK" && txtappamount.ReadOnly == false && txtaremarks.Disabled == false)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('Please verify auto remarks.');", true);
                        ViewState.Remove("BTN_CMTAPPR");
                        isvalid = "Fail";
                    }
                    txtaremarks.Disabled = true;
                    txtApprvedCommiteeAmnt.ReadOnly = true;
                    txtappamount.ReadOnly = true;
                    txtappinwords.Disabled = true;

                    //}
                    //else
                    //{
                    //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('Approved amount should be equal to balance sum amount.');", true);

                    //}
                    //}
                    //else
                    //{
                    //    txtaremarks.Value = "";
                    //    txtaremarks.Disabled = false;

                    //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('Committee approved amount should be greater than balance sum amount.');", true);

                    //}
                }
                else
                {
                    txtaremarks.Value = "";
                    txtaremarks.Disabled = false;
                    txtApprvedCommiteeAmnt.ReadOnly = false;
                    txtappamount.ReadOnly = false;
                    txtappinwords.Disabled = false;
                    isvalid = "SUCCESS";
                }
            }
            else
            {
                txtaremarks.Value = "";
                txtaremarks.Disabled = false;

                txtApprvedCommiteeAmnt.ReadOnly = false;
                txtappamount.ReadOnly = false;
                txtappinwords.Disabled = false;
                isvalid = "SUCCESS";
            }
        }
        catch (Exception ex)
        {
            throw ex;

        }
        return isvalid;
    }
    //End

    private void SendMail(string entitycode, string userid, string ResTPAStatus, string refno, string pname, string pMobile, string appamnt, string totalappamnt, string hospname, string hospcode, string smrtCardNo, string trantype, string smsContent)
    {
        try
        {
            string enableStatus = "N";
            string tpacode = objMasterTypeBAL.GetMasterTypeDataSet("MAILE", "HSPRINT");
            if (Convert.ToString(tpacode).Equals(entitycode))
            {
                enableStatus = "Y";
            }

            DataTable dt = new DataTable();
            objNewUserBAL = new NewUserBAL();
            if (smrtCardNo.Length < 1)
            {
                smrtCardNo = "Not available";

            }
            System.Text.StringBuilder sb = new System.Text.StringBuilder(smsContent);

            sb.Replace("<APPAMT>", totalappamnt);
            sb.Replace("<PATNAME>", pname);
            sb.Replace("<REFNO>", refno);
            sb.Replace("<SCCARD>", smrtCardNo);
            sb.Replace("<HOSPNAME>", hospname);
            sb.Replace(@"\n", "");
            //Added by Nithya on 16/11/2015 - sms audit trail
            new HelperBAL().InsertEmailAuditTrail(entitycode, userid, hospcode, Convert.ToString(sb), refno, ResTPAStatus, trantype, enableStatus);
            //send mail to payer coordinator, preauthorizer
            //dt = objNewUserBAL.getHospitalMobileNo(Convert.ToString(hospcode));
            //if (dt.Rows.Count > 0)
            //{
            //    foreach (DataRow dr in dt.Select())
            //    {
            //        string to = Convert.ToString(dr["EMAIL"]);
            //        string cc = string.Empty;
            //        string subject = refno + " - " + ResTPAStatus;
            //        new HelperBAL().EmailGenerator(to, cc, subject, Convert.ToString(sb));
            //    }
            //}
        }
        catch (Exception ex)
        {
            throw ex;
        }

    }


    private void SendSMS(string entitycode, string userid, string ResTPAStatus, string refno, string pname, string pMobile, string appamnt, string totalappamnt, string hospname, string hospcode, string smrtCardNo, string trantype, string smsContent, string msgLang)
    {
        System.Text.StringBuilder sb = new System.Text.StringBuilder(smsContent);
        try
        {
            string enableStatus = "N";
            string tpacode = objMasterTypeBAL.GetMasterTypeDataSet("SMSE", "HSPRINT");
            if (Convert.ToString(tpacode).Equals(entitycode))
            {
                enableStatus = "Y";
            }

            DataTable dt = new DataTable();
            objNewUserBAL = new NewUserBAL();
            if (smrtCardNo.Length < 1)
            {
                smrtCardNo = "Not available";
            }

            objSMSEmailFooterMsgBAL = new SMSEmailFooterMsgBAL();
            string stauts = string.Empty;

            sb.Replace("<APPAMT>", totalappamnt);
            sb.Replace("<PATNAME>", pname);
            sb.Replace("<REFNO>", refno);
            sb.Replace("<SCCARD>", smrtCardNo);
            sb.Replace("<HOSPNAME>", hospname);
            //Added by Nithya on 16/11/2015 - sms audit trail

            objSMSEmailFooterMsgBAL.InsertSMSAuditTrail(entitycode, userid, pMobile, Convert.ToString(sb), refno, ResTPAStatus, trantype, enableStatus, msgLang);
            //SMS to Beneficiary
            //objSMSEmailFooterMsgBAL.SMSGen(entitycode, userid, pMobile, Convert.ToString(sb), refno, ResTPAStatus, trantype, out stauts);
        }
        catch (Exception ex)
        {
            appErr.Err_Log_Write("SendSMS ->  " + refno + " - " + pname + "-" + totalappamnt + "-" + smrtCardNo + "-" + hospname + " - " + userid + " - " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team");
            appErr.Err_Log_Write("SendSMS ->  " + refno + " - " + sb.ToString());
            throw ex;
        }

    }

    public void displayEmergencyData()
    {
        string refno = Convert.ToString(decrefno);
        DataTable dt = objpreAuth.GetEmergencyData(refno);

        if (dt.Rows.Count > 0)
        {
            lblEmergencySubmit_Text.Visible = true;
            lblEmergencySubmit_Time.Visible = true;
            lblEmergencySubmit_Text.Text = "Emergency Submit Time: ";
            lblEmergencySubmit_Time.Text = dt.Rows[0]["EMERGENCY_SUBMIT_DATE"].ToString();
        }
    }

    public void display()
    {
        objEnablePayerValidatorRole = new EnablePayerValidatorRoleBAL();
        objPolicyBAL = new PolicyBAL();
        DataSet preauthData = null;
        DataTable patDt = null;
        DataTable dt = null;
        DataTable policyDt = null;
        DataTable memberDt = null;
        DataTable dtpackage = null;
        //for Senior validator role
        string strRcardno = "";
        bool IsSeniorValidatorRoleEnable = false;
        try
        {
            //hidPrevPre.Value = "0";
            string entitycode = Convert.ToString(Session["entitycode"]);
            //IsSeniorValidatorRoleEnable = objEnablePayerValidatorRole.isSeniorRoleEnable(entitycode);
            refno = Convert.ToString(decrefno);
            LBLRefId.Text = refno;

            System.Web.UI.WebControls.ListItem[] Tpastatus = objhelperBAL.GetTpastatus();
            a_mailBox.HRef = QueryStringModule.Encrypt("MessageBox.aspx?refno=" + refno);

            //Check Payer Platform Enabled
            string cachekey = "PISEnable_" + entitycode;
            if (Cache[cachekey] == null)
            {
                objEnablePayerValidatorRole.isPayerPlatformEnable(entitycode);
            }
            bool isPISEnable = (bool)Cache[cachekey];

            string userrole = Convert.ToString(Session["userRole"]);
            preauthData = new DataSet();
            preauthData = objpreAuth.GetPreAuthData(refno, entitycode, isPISEnable.ToString());
            patDt = preauthData.Tables[0];

            dt = preauthData.Tables[2];
            bool isEnhance = false;

            if (dt != null && dt.Rows.Count > 0 && dt.Columns.Contains("HOSPREQUEST"))
            {
                isEnhance = dt.AsEnumerable()
                                 .Any(row => row["HOSPREQUEST"] != DBNull.Value &&
                                             row["HOSPREQUEST"].ToString().Trim().ToUpper().Contains("ENHANCE"));
            }
            #region
            if (patDt.Rows.Count > 0)
            {
                //string userrole = Convert.ToString(Session["userRole"]);
                DataRow drpatientinfo = patDt.Rows[0];
                double cmoapproved_amount = 0;
                if (Double.TryParse(Convert.ToString(drpatientinfo["CMO_AMT"].ToString()), out cmoapproved_amount))
                {
                }
                double dblAppAmount = 0;
                if (Double.TryParse(Convert.ToString(drpatientinfo["APPAMOUNT"].ToString()), out dblAppAmount))
                {
                }

                string preauthstatusString = drpatientinfo["preauthstatus"].ToString();
                string tparesponse = drpatientinfo["TPARESPONSE"].ToString();
                string claimstatus = drpatientinfo["CLAIMSTATUS"].ToString();
                string hosprequest = drpatientinfo["hosprequest"].ToString();
                string hid = drpatientinfo["HIST_TABLE_SIZE"].ToString();
                ViewState["hid"] = hid;
                userID = Convert.ToString(Session["userid"]);
                if (claimstatus != "UNSUBMITTED")
                {
                    HLinkClaim.NavigateUrl = QueryStringModule.Encrypt("~/CGHS/ClaimHistory.aspx?refno=" + refno);
                    ImageButton1.Visible = false;
                }
                else
                {
                    HLinkClaim.Visible = false;
                    claimDocument.Visible = false;
                    if (userrole.Contains("Claims Head") || userrole.Contains("CMO"))
                    {
                        BtnCancelPreauth.Visible = true;
                    }
                }

                string totalapamt = drpatientinfo["totalappamount"].ToString();
                double TotalAppAmount = 0;
                if (Double.TryParse(totalapamt, out TotalAppAmount))
                {
                    TotalAppAmount = Convert.ToDouble(totalapamt);
                }

                //First Part
                string patient_name = drpatientinfo["pr_name"].ToString();
                hid_pname.Value = patient_name;
                ViewState["MsgURL"] = "../../../CGHS/TPAInternalMail.aspx?refno=" + refno + "&patientname=" + patient_name.Replace("&", " ") + "&hid=" + hid + "&type=PREAUTH";

                string tpaid = drpatientinfo["pr_tpaid"].ToString();
                string cardno = drpatientinfo["pr_polno"].ToString();
                lbltpaid.Text = tpaid;
                lblpolno.Text = cardno;
                lblpname.Text = patient_name;
                //ViewState["PatientName"] = HttpUtility.UrlEncode(QueryStringModule.EncryptParam("Patientname",patient_name));
                //ViewState["refno"] = HttpUtility.UrlEncode(QueryStringModule.EncryptParam("refno", refno));
                lblage.Text = drpatientinfo["pr_age"].ToString();
                lblsex.Text = drpatientinfo["pr_sex"].ToString();
                lblcorporate.Text = drpatientinfo["pr_corp"].ToString();
                lblcid.Text = drpatientinfo["pr_corpid"].ToString();
                lbltpa.Text = drpatientinfo["pr_tpa"].ToString();

                //Added by Nithya on 19/11/2014 - enrolmentType
                if (!String.IsNullOrEmpty(drpatientinfo["EnrolmentType"].ToString()))
                {
                    hidEnrolmentType.Value = drpatientinfo["EnrolmentType"].ToString();
                    lblEnrolmentTypeDesc.Text = drpatientinfo["VALUE_DESC"].ToString();
                }
                else
                {
                    hidEnrolmentType.Value = "0";
                    lblEnrolmentTypeDesc.Text = "None";
                }

                //Added by Karthick Aadhar Card No on 19/01/2015
                //LblAadharCardNo.Text = drpatientinfo["AADHAR_CARD_NO"].ToString();
                //Added by Nithya on 10/01/2018 - Aadhaar Seeding
                lblAadhaarSeeding.Text = drpatientinfo["AADHAARSEEDING"].ToString() == "Y" ? "Yes" : "No";
                hidAadhaarSeeding.Value = Convert.ToString(drpatientinfo["AADHAARSEEDING"]).Trim();

                lblpoltype.Text = drpatientinfo["pr_poltype"].ToString();
                lbladdr.Text = drpatientinfo["pr_add"].ToString();
                lblmobile.Text = drpatientinfo["pr_mobile"].ToString();
                lblmail.Text = drpatientinfo["pr_mailid"].ToString();
                lblempname.Text = drpatientinfo["EMPLOYEENAME"].ToString();
                LblCity.Text = drpatientinfo["CITY"].ToString();
                string[] Relation = drpatientinfo["RELATION"].ToString().Split('|');
                if (Relation.Length == 2)
                {
                    lblrelation.Text = Relation[1];
                }
                else
                {
                    lblrelation.Text = drpatientinfo["RELATION"].ToString(); ;
                }
                LBLIPNo.Text = drpatientinfo["IP_OPNO"].ToString();

                if (drpatientinfo["PR_INSCOMP"].ToString().Length > 3)
                {
                    LblInscompname.Text = GetIncompName(drpatientinfo["PR_INSCOMP"].ToString());
                }

                lblDateOfReportingToNWH.Text = drpatientinfo["DATE_REPORTING_NWH1"].ToString();
                lblMaritalStatus.Text = drpatientinfo["MARITAL_STATUS"].ToString();
                string strIsChild = drpatientinfo["IS_CHILD"].ToString();
                if (strIsChild.Equals("True") || strIsChild.Equals("true"))
                {
                    lblChildYesNo.Text = "Yes";
                }
                else
                {
                    lblChildYesNo.Text = "No";
                }
                lblDateOfBirth.Text = drpatientinfo["DATE_OF_BIRTH1"].ToString();

                lblReferalType.Text = drpatientinfo["REFERAL_TYPE"].ToString();
               // lblDateOfReferal.Text = drpatientinfo["DATE_OF_REFERAL1"].ToString();
                lblReferalID.Text = drpatientinfo["REFERRER_ID"].ToString();
                lblReferalRemarks.Text = drpatientinfo["REFERRER_REMARKS"].ToString();

                lblTemperature.Text = drpatientinfo["TEMPERATURE"].ToString();
                lblTreatmentType.Text = drpatientinfo["TREATMENT_TYPE"].ToString();

                lblExpectedDateOfSurgery.Text = drpatientinfo["EXPECTED_DATE_SURGERY1"].ToString();
                txtCounselingDoctorRemarks.Text = drpatientinfo["COUNSELING_DOCTOR_REMARKS"].ToString();
                NK48RefNo.Text = drpatientinfo["NK48BeneficiaryRefNo"].ToString();
                LBLauthNo.Text = refno + "-" + hid;

                #region GetMembStatus_BalanceSum

                if (isPISEnable)
                {
                    policyDt = preauthData.Tables[5];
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
                            memberDt = preauthData.Tables[4];
                            GridCardDatafill(memberDt);

                            DataRow policyRow = policyDt.Rows[0];

                            // if (policyRow["UPDATETIME"] != DBNull.Value)
                            {
                                //if (Convert.ToString(policyRow["UPDATETIME"]).Length > 3)
                                {
                                    // preauthOpen = Convert.ToString(policyRow["TOTALPREAUTHOPEN"]);
                                    // claimsOpen = Convert.ToString(policyRow["TOTALCLAIMOPEN"]);

                                    string admission_time = Convert.ToString(drpatientinfo["adate"]);
                                    //string submission_time = policyRow["SUBMISSIONTIME"].ToString();
                                    string policy_start = Convert.ToString(policyRow["POLICY_SDATE"]);
                                    string policy_end = Convert.ToString(policyRow["POLICY_CLOSEDATE"]);
                                    string status = Convert.ToString(policyRow["STATUS"]);
                                    //string[] memberlist = Convert.ToString(policyRow["MEMBERIDS"]).Split('|');

                                    decimal.TryParse(Convert.ToString(policyRow["REMAMT"]), out Rem_Amt);
                                    LblMember_PolicyValid.Text = status;
                                    //for (int i = 0; i < memberlist.Length; i++)
                                    //{
                                    //    if (memberlist[i] == tpaid)
                                    //    {
                                    //        if (status == "Active")
                                    //        {
                                    //            if (policy_start.Length > 2 && policy_end.Length > 2)
                                    //            {
                                    //                //DateTime subtime = new DateTime();
                                    //                DateTime admitime1 = new DateTime();
                                    //                DateTime polstartdate = new DateTime();
                                    //                DateTime polenddate = new DateTime();
                                    //                CultureInfo enGB = new CultureInfo("ru-RU");

                                    //                // DateTime.TryParse(submission_time, out subtime);

                                    //                admitime1 = Convert.ToDateTime(admission_time, enGB);
                                    //                DateTime admitime = new System.DateTime(admitime1.Year, admitime1.Month, admitime1.Day, admitime1.Hour, admitime1.Minute, admitime1.Second);
                                    //                DateTime.TryParse(policy_start, out polstartdate);
                                    //                DateTime.TryParse(policy_end, out polenddate);

                                    //                //if (subtime >= polstartdate && subtime <= polenddate.AddDays(1))
                                    //                if (admitime >= polstartdate && admitime <= polenddate.AddDays(1))
                                    //                {
                                    //                    isvalidmember = "Yes" + " - " + "Live";
                                    //                }
                                    //                else
                                    //                {
                                    //                    isvalidmember = "Yes" + " - " + "Expired(" + polenddate.ToString("dd/MM/yyyy") + ")";
                                    //                }
                                    //            }
                                    //            else
                                    //            {
                                    //                isvalidmember = "Yes" + " - " + "Expired";
                                    //            }
                                    //        }
                                    //        break;
                                    //    }
                                    //}

                                    //submission_time = null;
                                    //policy_start = null;
                                    //policy_end = null;
                                    ////status = null;
                                    //memberlist = null;
                                }
                            }

                            if (cardno.Length < 3)
                            {
                                //LBFindCardData.Visible = false;
                            }
                            if (tpaid.Length < 3)
                            {
                                HLFindIdData.Visible = false;
                            }
                            else
                            {
                                if ((objhelperBAL.CheckBlackList(tpaid)) || tpaid.Contains(":"))
                                {
                                    HLFindIdData.Visible = false;
                                }
                                else
                                {
                                    HLFindIdData.NavigateUrl = QueryStringModule.Encrypt("~/Payer/PayerMemberInfo.aspx?memberid=" + tpaid + "&sid=000&POLICYNO=" + cardno);
                                }
                            }
                        }
                    }
                    string strPacakgeBuffer = "";
                    double dblPkgBuffer = 0;
                    strPacakgeBuffer = lblIsPkgBuffer.Text.Trim().ToString();
                    if (strPacakgeBuffer.Trim().ToString().ToLower().Equals("yes"))
                    {
                        if (Double.TryParse(lblPkgBuffer.Text.ToString(), out dblPkgBuffer))
                        {
                            Rem_Amt = Rem_Amt + Convert.ToDecimal(dblPkgBuffer);
                        }
                        //lblPolicySum pb
                        //lblRemAmt mb
                    }

                    //LblMember_PolicyValid.Text = isvalidmember;
                    lblRemAmt.Text = Convert.ToString(Rem_Amt);
                    TxtHidRemAmt.Value = Convert.ToString(Rem_Amt);
                    LblPreAuth.Text = preauthOpen;
                    LblClaim.Text = claimsOpen;
                    LBLauthNo.Text = refno + "-" + hid;
                    TxtClaimno.Text = refno;
                    LBLauthNo.Enabled = false;
                    TxtClaimno.Enabled = false;

                    preauthOpen = null;
                    claimsOpen = null;
                    isvalidmember = null;
                }
                else
                {
                    LBFindCardData.Visible = false;
                    HLFindIdData.Visible = false;
                }

                #endregion GetMembStatus_BalanceSum


                //new fields

                if (cardno.Length > 3 || tpaid.Length > 3)
                {
                    a_ViewClaims.Visible = true;
                    a_RelClaims.Visible = true;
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
                    a_ViewClaims.HRef = QueryStringModule.Encrypt("~/Payer/PayerMemberPreauthClaimData.aspx?cardno=" + cardno + "&membid=" + tpaid);
                    a_RelClaims.HRef = QueryStringModule.Encrypt("~/CGHS/PreathRelatedEarlierRefno.aspx?refno=" + refno);
                }

                string hospaddress = drpatientinfo["HNO"].ToString() + "," + drpatientinfo["LOC"].ToString() + System.Environment.NewLine + drpatientinfo["STREET"].ToString() + "-" + drpatientinfo["AREACODE"].ToString() + System.Environment.NewLine + drpatientinfo["PHONE1"].ToString() + "," + drpatientinfo["PHONE2"].ToString();
                lblHospname.ToolTip = hospaddress;

                #region MessageBox_InternalMsgBox

                // Message Box Image
                string lastpostedby = drpatientinfo["lastpostedby"].ToString();
                string mailstatus = drpatientinfo["mailstatus"].ToString();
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
                string intmsg_lastpostedby = drpatientinfo["INT_MSG_LASTPOSTEDBY"].ToString();
                string intmsg_status = drpatientinfo["INT_MSG_STATUS"].ToString();

                if (intmsg_lastpostedby.Length > 2)
                {
                    //txtintmsg.Text = "N";
                    ViewState["NOMSG"] = "N"; //added by  // Karthick changed on flagging 15-04-2014
                    if (intmsg_lastpostedby == userID)
                    {
                        ImgInternalmsg.ImageUrl = "~/images/RepliedMail.gif";
                    }
                    else
                    {
                        if (intmsg_status.Equals("Y"))
                        {
                            ImgInternalmsg.ImageUrl = "~/images/UnreadMail.gif";
                        }
                        else
                        {
                            ImgInternalmsg.ImageUrl = "~/images/ReadMail.gif";
                        }
                    }
                }
                else
                {
                    //txtintmsg.Text = "Y";
                    ViewState["NOMSG"] = "Y";  //added by  // Karthick changed on flagging 15-04-2014
                    ImgInternalmsg.ImageUrl = "~/images/ReadMail.gif";
                }
                if (userrole.Trim().Contains("Viewer")) // Karthick changed on flagging 15-04-2014
                {
                    lblinternalMsg.Visible = false; // Karthick changed on flagging 15-04-2014
                    ImgInternalmsg.Visible = false;
                    BtnFieldVisit.Visible = false;
                }

                lastpostedby = null;
                mailstatus = null;
                intmsg_lastpostedby = null;
                intmsg_status = null;

                #endregion MessageBox_InternalMsgBox

                LblFamilyType.Text = drpatientinfo["FAMILYTYPE"].ToString();
                LblFamilyCardType.Text = drpatientinfo["FAMILYCARDTYPE"].ToString();
                LblVillage.Text = drpatientinfo["VILLAGE"].ToString();
                LblDistrict.Text = drpatientinfo["DISTRICT"].ToString();
                LblPayerZone.Text = drpatientinfo["TPAZONE"].ToString();
                LblState.Text = drpatientinfo["STATE"].ToString();
                LblPulse.Text = drpatientinfo["PULSE"].ToString();
                LblCNS.Text = drpatientinfo["CNS"].ToString();
                lblEpilepsy.Text = drpatientinfo["EPILEPSY"].ToString();
                LblCancer.Text = drpatientinfo["CANCER"].ToString();
                LblPostalCode.Text = drpatientinfo["POSTCODE"].ToString();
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

                bool offline = Convert.ToBoolean(drpatientinfo["IS_OFFLINE"]);
                if (offline && drpatientinfo["UPLOAD_FILE1"].ToString() != null)
                {
                    tr_offline.Visible = true;
                    Chk_OfflineRegister.Checked = offline;
                    Chk_OfflineRegister.Enabled = false;
                    LB_DraftFile1.Text = drpatientinfo["UPLOAD_FILE1"].ToString();
                    txtUploadFilesRemarks1.Text = drpatientinfo["UPLOAD_FILE1_REMARKS"].ToString();
                }
                else
                {
                    tr_offline.Visible = false;
                }

                //New Field for Yeshswini
                LblPrmNumData.Text = drpatientinfo["PREM_RECIEPTNO"].ToString();
                LblMainMemberOccupation.Text = drpatientinfo["EMP_OCCUPATION"].ToString();
                LblPatOccupation.Text = drpatientinfo["PATIENT_OCCUPATION"].ToString();
                LblTelephone.Text = drpatientinfo["PATIENT_PHONE"].ToString();
                LblMainMemberIncomeData.Text = drpatientinfo["EMP_ANNUALINCOME"].ToString();
                LblMembCategory.Text = drpatientinfo["MEMBCATEGORY"].ToString();
                LblEmployerVillageData.Text = drpatientinfo["EMPLOYER_VILLAGE"].ToString();
                LblEmployerTalukData.Text = drpatientinfo["EMPLOYER_TALUK"].ToString();
                LblEmpDistrictData.Text = drpatientinfo["EMPLOYER_DISTRICT"].ToString();
                LblTokenValData.Text = drpatientinfo["TOKEN_VAL"].ToString();

                lblIcuDuration.Text = drpatientinfo["DURATION_STAY_ICU"].ToString();
                lblRoomDuration.Text = drpatientinfo["DURATION_STAY_ROOM"].ToString();

                string[] tpoanesthesia = drpatientinfo["TYPEOFANESTHESIA"].ToString().Split('|');
                for (int i = 0; i < tpoanesthesia.Length; i++)
                {
                    foreach (System.Web.UI.WebControls.ListItem item in CBLAnesthesiaType.Items)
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
                    foreach (System.Web.UI.WebControls.ListItem item in CBLIllnessReasons.Items)
                    {
                        if (item.Text.Equals(preillnessdueto[i]))
                        {
                            item.Selected = true;
                            break;
                        }
                    }
                }

                string pkgrate = "";
                if (drpatientinfo["PACKAGE_PRO"].ToString().Length > 2)
                {
                    //Added By Raj on 25-10-2013 : High end
                    ViewState["PACKAGE_PRO"] = drpatientinfo["PACKAGE_PRO"].ToString();
                    ViewState["PACKAGE_RATE"] = drpatientinfo["PACKAGE_RATE"].ToString();
                    //End
                    pkgrate += drpatientinfo["PKG_CATEGORY1"].ToString() + "-" + drpatientinfo["PACKAGE_PRO"].ToString() + " : " + drpatientinfo["PACKAGE_RATE"].ToString() + " : " + drpatientinfo["PACKAGE_PRO_NOOFSTAY"].ToString() + " : " + drpatientinfo["PACKAGE_PRO_SUB_TOTAL"].ToString();
                    TxtPackage.Text = drpatientinfo["PACKAGE_PRO"].ToString();
                    TxtSelrate.Text = drpatientinfo["PACKAGE_RATE"].ToString();
                    txtPackage_Count.Text = drpatientinfo["PACKAGE_PRO_NOOFSTAY"].ToString();
                    lblPackage_SubTotal.Text = drpatientinfo["PACKAGE_PRO_SUB_TOTAL"].ToString();
                }
                if (drpatientinfo["PACKAGE_PROC2"].ToString().Length > 2)
                {
                    //Added By Raj on 25-10-2013 : High end
                    ViewState["PACKAGE_PROC2"] = drpatientinfo["PACKAGE_PROC2"].ToString();
                    ViewState["PACKAGE_RATE2"] = drpatientinfo["PACKAGE_RATE2"].ToString();
                    //End
                    pkgrate += "<br />" + drpatientinfo["PKG_CATEGORY2"].ToString() + "-" + drpatientinfo["PACKAGE_PROC2"].ToString() + " : " + drpatientinfo["PACKAGE_RATE2"].ToString() + " : " + drpatientinfo["PACKAGE_PROC2_NOOFSTAY"].ToString() + " : " + drpatientinfo["PACKAGE_PROC2_SUB_TOTAL"].ToString();
                    TR_Package2.Visible = true;
                    TxtPackage1.Text = drpatientinfo["PACKAGE_PROC2"].ToString();
                    TxtSelrate1.Text = drpatientinfo["PACKAGE_RATE2"].ToString();
                    txtPackage1_Count.Text = drpatientinfo["PACKAGE_PROC2_NOOFSTAY"].ToString();
                    lblPackage1_SubTotal.Text = drpatientinfo["PACKAGE_PROC2_SUB_TOTAL"].ToString();
                }
                if (drpatientinfo["PACKAGE_PROC3"].ToString().Length > 2)
                {
                    //Added By Raj on 25-10-2013 : High end
                    ViewState["PACKAGE_PROC3"] = drpatientinfo["PACKAGE_PROC3"].ToString();
                    ViewState["PACKAGE_RATE3"] = drpatientinfo["PACKAGE_RATE3"].ToString();
                    //End
                    pkgrate += "<br />" + drpatientinfo["PKG_CATEGORY3"].ToString() + "-" + drpatientinfo["PACKAGE_PROC3"].ToString() + " : " + drpatientinfo["PACKAGE_RATE3"].ToString() + " : " + drpatientinfo["PACKAGE_PROC3_NOOFSTAY"].ToString() + " : " + drpatientinfo["PACKAGE_PROC3_SUB_TOTAL"].ToString();

                    TR_Package3.Visible = true;
                    TxtPackage2.Text = drpatientinfo["PACKAGE_PROC3"].ToString();
                    TxtSelrate2.Text = drpatientinfo["PACKAGE_RATE3"].ToString();
                    txtPackage2_Count.Text = drpatientinfo["PACKAGE_PROC3_NOOFSTAY"].ToString();
                    lblPackage2_SubTotal.Text = drpatientinfo["PACKAGE_PROC3_SUB_TOTAL"].ToString();
                }
                if (drpatientinfo["PACKAGE_PROC4"].ToString().Length > 2)
                {
                    //Added By Raj on 25-10-2013 : High end
                    ViewState["PACKAGE_PROC4"] = drpatientinfo["PACKAGE_PROC4"].ToString();
                    ViewState["PACKAGE_RATE4"] = drpatientinfo["PACKAGE_RATE4"].ToString();
                    //End
                    pkgrate += "<br />" + drpatientinfo["PKG_CATEGORY4"].ToString() + "-" + drpatientinfo["PACKAGE_PROC4"].ToString() + " : " + drpatientinfo["PACKAGE_RATE4"].ToString() + " : " + drpatientinfo["PACKAGE_PROC4_NOOFSTAY"].ToString() + " : " + drpatientinfo["PACKAGE_PROC4_SUB_TOTAL"].ToString();

                    TR_Package4.Visible = true;
                    TxtPackage3.Text = drpatientinfo["PACKAGE_PROC4"].ToString();
                    TxtSelrate3.Text = drpatientinfo["PACKAGE_RATE4"].ToString();
                    txtPackage3_Count.Text = drpatientinfo["PACKAGE_PROC4_NOOFSTAY"].ToString();
                    lblPackage3_SubTotal.Text = drpatientinfo["PACKAGE_PROC4_SUB_TOTAL"].ToString();
                }
                if (drpatientinfo["PACKAGE_PROC5"].ToString().Length > 2)
                {
                    //Added By Raj on 25-10-2013 : High end
                    ViewState["PACKAGE_PROC5"] = drpatientinfo["PACKAGE_PROC5"].ToString();
                    ViewState["PACKAGE_RATE5"] = drpatientinfo["PACKAGE_RATE5"].ToString();

                    pkgrate += "<br />" + drpatientinfo["PKG_CATEGORY5"].ToString() + "-" + drpatientinfo["PACKAGE_PROC5"].ToString() + " : " + drpatientinfo["PACKAGE_RATE5"].ToString() + " : " + drpatientinfo["PACKAGE_PROC5_NOOFSTAY"].ToString() + " : " + drpatientinfo["PACKAGE_PROC5_SUB_TOTAL"].ToString();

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
                    txtPackage5_Count.Text = drpatientinfo["PACKAGE_PROC6_NOOFSTAY_COUNT"].ToString();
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
                    txtPackage6_Count.Text = drpatientinfo["PACKAGE_PROC7_NOOFSTAY_COUNT"].ToString();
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
                    txtPackage7_Count.Text = drpatientinfo["PACKAGE_PROC8_NOOFSTAY_COUNT"].ToString();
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
                    txtPackage8_Count.Text = drpatientinfo["PACKAGE_PROC9_NOOFSTAY_COUNT"].ToString();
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
                    txtPackage9_Count.Text = drpatientinfo["PACKAGE_PROC10_NOOFSTAY_COUNT"].ToString();
                    lblPackage9_SubTotal.Text = drpatientinfo["PACKAGE_PROC10_SUB_TOTAL"].ToString();
                }

                lblPackageRate.Text = pkgrate;
                dtpackage = new DataTable();
                //dtpackage = objpreAuth.GetPrePostOperativeCharges(refno, hid);
                //if (dtpackage.Rows.Count > 0)
                //{
                //    GV_Packages.DataSource = dtpackage;
                //    GV_Packages.DataBind();
                //}


                //Second Part

                lblaail.Text = drpatientinfo["ADAILMENT"].ToString();
                lbldurpail.Text = drpatientinfo["DURADALIMENT"].ToString();
                lblehpail.Text = drpatientinfo["EARHISOFAILMENT"].ToString();
                lblrcf.Text = drpatientinfo["RELAVENTCLINFIND"].ToString();
                lblpay.Text = drpatientinfo["ANYPREDIS"].ToString();
                lblregistrationno.Text = drpatientinfo["PATIENTID"].ToString();


                lblbp.Text = drpatientinfo["BP"].ToString();
                lblcsv.Text = drpatientinfo["CSV"].ToString();
                lblrs.Text = drpatientinfo["RS"].ToString();
                lblpa.Text = drpatientinfo["PA"].ToString();
                lblprodiag.Text = drpatientinfo["PDIAGNOSIS1"].ToString();
                lblicd.Text = drpatientinfo["ICD1"].ToString();
                lblpltreat.Text = drpatientinfo["INVESTIGATION"].ToString();
                lblcpt.Text = drpatientinfo["CPTCODE1"].ToString();

                // NULL value allowed in Pre-existing disease
                lblcopd.Text = drpatientinfo["COPD"].ToString();
                lbldiabet.Text = drpatientinfo["DIABETICS"].ToString();
                lblhyper.Text = drpatientinfo["HYPERTENSION"].ToString();
                lblheart.Text = drpatientinfo["HEARTDISEASE"].ToString();
                lblastama.Text = drpatientinfo["ASTHMA"].ToString();
                lblstd.Text = drpatientinfo["STD"].ToString();
                lblothers.Text = drpatientinfo["PREOTHERS"].ToString();

                if (drpatientinfo["PDIAGNOSIS2"].ToString().Length < 1)
                {
                    ProvDiag1.Visible = false;
                }
                else
                {
                    LBLPDIAGNOSIS2.Text = drpatientinfo["PDIAGNOSIS2"].ToString();
                    LBLICD2.Text = drpatientinfo["ICD2"].ToString();
                }
                if (drpatientinfo["PDIAGNOSIS3"].ToString().Length < 1)
                {
                    ProvDiag2.Visible = false;
                }
                else
                {
                    LBLPDIAGNOSIS3.Text = drpatientinfo["PDIAGNOSIS3"].ToString();
                    LBLICD3.Text = drpatientinfo["ICD3"].ToString();
                }

                if (drpatientinfo["PDIAGNOSIS4"].ToString().Length < 1)
                {
                    ProvDiag3.Visible = false;
                }
                else
                {
                    LBLPDIAGNOSIS4.Text = drpatientinfo["PDIAGNOSIS4"].ToString();
                    LBLICD4.Text = drpatientinfo["ICD4"].ToString();
                }

                if (drpatientinfo["PDIAGNOSIS5"].ToString().Length < 1)
                {
                    ProvDiag4.Visible = false;
                }
                else
                {
                    LBLPDIAGNOSIS5.Text = drpatientinfo["PDIAGNOSIS5"].ToString();
                    LBLICD5.Text = drpatientinfo["ICD5"].ToString();
                }

                if (drpatientinfo["INTENSIVECARE"].ToString().Length < 1)
                {
                    PLTTable1.Visible = false;
                }
                else
                {
                    LBLINTENSIVECARE.Text = drpatientinfo["INTENSIVECARE"].ToString();
                    LBLCPTCODE2.Text = drpatientinfo["CPTCODE2"].ToString();
                }
                if (drpatientinfo["MEDICALMANGEMENT"].ToString().Length < 1)
                {
                    PLTTable2.Visible = false;
                }
                else
                {
                    LBLMEDICALMANGEMENT.Text = drpatientinfo["MEDICALMANGEMENT"].ToString();
                    LBLCPTCODE3.Text = drpatientinfo["CPTCODE3"].ToString();
                }

                if (drpatientinfo["SURGICALMANAGEMENT"].ToString().Length < 1)
                {
                    PLTTable3.Visible = false;
                }
                else
                {
                    LBLSURGICALMANAGEMENT.Text = drpatientinfo["SURGICALMANAGEMENT"].ToString();
                    LBLCPTCODE4.Text = drpatientinfo["CPTCODE4"].ToString();
                }
                if (drpatientinfo["PROPOSEDOTHERS"].ToString().Length < 1)
                {
                    PLTTable4.Visible = false;
                }
                else
                {
                    LBLPROPOSEDOTHERS.Text = drpatientinfo["PROPOSEDOTHERS"].ToString();
                    LBLCPTCODE5.Text = drpatientinfo["CPTCODE5"].ToString();
                }

                //Maternity Details
                if (drpatientinfo["pr_sex"].ToString().ToLower().Equals("male"))
                {
                    TR_Maternity.Visible = false;
                }
                else
                {
                    if ((drpatientinfo["G"].ToString() == "") && (drpatientinfo["P"].ToString() == "") && (drpatientinfo["L"].ToString() == "") && (drpatientinfo["A"].ToString() == "") && (drpatientinfo["LMP"].ToString() == "") && (drpatientinfo["EDD"].ToString() == "") && (drpatientinfo["EXPECTED"].ToString() == ""))
                    {
                        TR_Maternity.Visible = false;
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

                //Third Part
                if (drpatientinfo["AUTHORIZEDTIME1"] != DBNull.Value)
                {
                    lblauthtime.Text = drpatientinfo["AUTHORIZEDTIME1"].ToString();
                }
                else
                {
                    lblauthtime.Text = drpatientinfo["AUTHORIZEDTIME"].ToString();
                }
                DateTime adate;
                if (DateTime.TryParse(drpatientinfo["adate_new"].ToString(), out adate))
                {
                    lbladate.Text = adate.ToString("dd/MM/yyyy");
                }
                else
                {
                    lbladate.Text = "-";
                }

                ViewState["ADATE"] = drpatientinfo["adate"].ToString();
                lblddate_lo.Text = drpatientinfo["ddate_lo"].ToString();
                DateTime ddate;
                if (DateTime.TryParse(drpatientinfo["ddate"].ToString(), out ddate))
                {
                    lblddate.Text = ddate.ToString("dd/MM/yyyy");
                }
                else
                {
                    lblddate.Text = string.Empty;
                }
                //lblddate.Text = drpatientinfo["ddate"].ToString();
                //lblddate.NavigateUrl = "javascript:loadPreauthDischargdate('" + HttpUtility.UrlEncode(QueryStringModule.EncryptParam("refno", refno)) + "','" + HttpUtility.UrlEncode(QueryStringModule.EncryptParam("Patientname", patient_name)) + "')";

                string ISREVOKE = drpatientinfo["ISREVOKE"].ToString();
                if (Session["userrole"].ToString().ToLower() == "admin" && ISREVOKE == "1")
                {
                    btnrevoke.Visible = true;
                }
                else
                    btnrevoke.Visible = false;

                if (userrole.ToLower() == "validator")
                {
                    lnkSuspicious.Visible = false;
                }

                lnkSuspicious.NavigateUrl = "javascript:loadSuspicious('" + QueryStringModule.EncryptParam("refno", refno) + "','" + QueryStringModule.EncryptParam("Patientname", patient_name) + "')";
                //if (!String.IsNullOrEmpty(drpatientinfo["SUSPICIOUS_FLAG"].ToString()) && drpatientinfo["SUSPICIOUS_FLAG"].ToString() == "Y")
                //{
                //    lblSuspicious.Text = "This is Suspicious case.";
                //}
                lnk_OTNotes.NavigateUrl = "javascript:loadOTNotePreauth('" + HttpUtility.UrlEncode(QueryStringModule.EncryptParam("refno", refno)) + "','" + HttpUtility.UrlEncode(QueryStringModule.EncryptParam("Patientname", patient_name)) + "')";
                lblFollowupDate.Text = drpatientinfo["followupdate"].ToString();
                lbldurstay.Text = drpatientinfo["durstay"].ToString();
                // lblrtype.Text = drpatientinfo["roomtype"].ToString();
                string[] RoomType = drpatientinfo["ROOMTYPE"].ToString().Split('|');
                string roomtype = "";
                if (RoomType.Length == 3)
                {
                    if (RoomType[0] != null)
                    {
                        roomtype = RoomType[0];
                    }
                    if (RoomType[1] != null)
                    {
                        if (RoomType[1].Length > 0)
                        {
                            roomtype = roomtype + ", Room No:" + RoomType[1];
                        }
                    }
                    if (RoomType[2] != null)
                    {
                        if (RoomType[2].Length > 0)
                        {
                            roomtype = roomtype + " and Bed No:" + RoomType[2];
                        }
                    }
                }
                else
                {
                    roomtype = drpatientinfo["ROOMTYPE"].ToString();
                }
                lblrtype.Text = roomtype;

                lblmedicine.Text = drpatientinfo["medicine"].ToString();
                lblexpen.Text = drpatientinfo["serexpencies"].ToString();
                lbldoctor.Text = drpatientinfo["treatdoctor"].ToString();
                lblDocDesign.Text = drpatientinfo["treatdoctor_design"].ToString();

                lbldoctor2.Text = drpatientinfo["treatdoctor2"].ToString();
                lblDocDesign2.Text = drpatientinfo["treatdoctor_design2"].ToString();
                lblregistrationno2.Text = drpatientinfo["DOCREGNO2"].ToString();
                lbldphone2.Text = drpatientinfo["docphnno2"].ToString();

                lbldoctor3.Text = drpatientinfo["treatdoctor3"].ToString();
                lblDocDesign3.Text = drpatientinfo["treatdoctor_design3"].ToString();
                lblregistrationno3.Text = drpatientinfo["DOCREGNO3"].ToString();
                lbldphone3.Text = drpatientinfo["docphnno3"].ToString();

                lbldphone.Text = drpatientinfo["docphnno"].ToString();
                lbldfee.Text = drpatientinfo["docfees"].ToString();
                lblicharge.Text = drpatientinfo["invcharges"].ToString();
                lnkCommteAppFile.Text = drpatientinfo["CommiteAppFile"].ToString();
                if (lnkCommteAppFile.Text.Length > 3)
                {
                    TR_CommteAppFile.Visible = true;
                    hidCommteAppFile.Value = "0";
                }
                //lbltcost.Text = drpatientinfo["treatmentcost"].ToString();
                // Assuming drpatientinfo["treatmentcost"] is decimal or can be parsed
                decimal treatmentCost;
                if (decimal.TryParse(drpatientinfo["treatmentcost"].ToString(), out treatmentCost))
                {
                    decimal roundedAmount = Math.Round(treatmentCost, 0);

                    txtappamount.Text = roundedAmount.ToString();
                    txtappinwords.Value = ConvertToWords(roundedAmount) + " Rupees Only";
                    lbltcost.Text = roundedAmount.ToString();

                }
                else
                {
                    txtappamount.Text = "0";
                    lbltcost.Text =  "0";

                }

                ViewState["ApprovedAmount"] = txtappamount.Text;
                txtappamount.Enabled = false;

                if (string.IsNullOrEmpty(lbltcost.Text.Trim()))
                {
                    lbltcost.Text = "0";
                    txtappamount.Text = "0";
                    txtappamount.Enabled = true;
                    
                }
                // Safely convert TCInwords to a numeric value before rounding

                //if (drpatientinfo["treatmentcost"] != DBNull.Value)
                //{
                //    decimal tcInwordsValue = Convert.ToDecimal(drpatientinfo["treatmentcost"]);
                //    long rounded = Convert.ToInt64(Math.Round(tcInwordsValue, 0));

                //    string costWords = ConvertToWords(rounded) + " Rupees Only";
                //    lblcinwords.Text = costWords;
                //}
                //else
                //{
                //    lblcinwords.Text = "Zero Rupees Only";
                //}





                lblcinwords.Text = drpatientinfo["TCInwords"].ToString();
                //txtappinwords.Value = drpatientinfo["TCInwords"].ToString();
                lblreqtypeh.Text = drpatientinfo["hosprequest"].ToString();



                //casesheettb.Text = Convert.ToString(drpatientinfo["casesheet"]).Replace(Environment.NewLine, " ssssssssss ");
                casesheettb.Text = Convert.ToString(drpatientinfo["casesheet"]);
                lblrrent.Text = drpatientinfo["roomrent"].ToString();
                lblHospname.Text = drpatientinfo["hospname"].ToString();
                if (drpatientinfo["datetime1"] != DBNull.Value)
                {
                    lbluptime.Text = drpatientinfo["datetime3"].ToString();
                }

                //Added by Nithya on 26/6/2019 - Draft Submit Time
                if (userrole.ToLower() != "viewer" && userrole.ToLower() != "preauthorizer")
                {
                    lblDraftSubmitTimeHead.Visible = true;
                    lblDraftSubmitTime.Text = drpatientinfo["DraftSubmit1"] != DBNull.Value ? drpatientinfo["DraftSubmit1"].ToString() : string.Empty;
                }

                chkFirstSubmitTime.Visible = false;
                if (drpatientinfo["FirstPreAuthSubmit1"] != DBNull.Value)
                {
                    if (drpatientinfo["Verify_FirstPreAuthSubmit"] != null && drpatientinfo["Verify_FirstPreAuthSubmit"].ToString().Equals("Y"))
                    {
                        chkFirstSubmitTime.Checked = true;
                        chkFirstSubmitTime.Enabled = false;
                    }

                    lblFirstSubmitTime.Text = drpatientinfo["FirstPreAuthSubmit1"].ToString();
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

                        if (userrole.ToLower().Contains("validator"))
                            chkFirstSubmitTime.Visible = false;
                        else
                            chkFirstSubmitTime.Visible = true;
                    }
                }

                lblhosinfoothers.Text = drpatientinfo["othershosp"].ToString();
                lblregistrationno.Text = drpatientinfo["patientid"].ToString();
                LblHospcode.Text = drpatientinfo["hospcode"].ToString();
                string cghsdisp = drpatientinfo["DISP_CLINICS"].ToString();
                InsuranceCompany();
                string ins = GetIncompName(drpatientinfo["PR_INSCOMP"].ToString());
                if (ins != "")
                {
                    DdlInsComp.SelectedItem.Text = ins;

                }
                else
                {
                    DdlInsComp.Items[0].Value = "0";
                }


                string assinedtime = drpatientinfo["ASSIGNEDTIME"].ToString();
                if (assinedtime.Length > 3)
                {
                    LblAssignDocRem.Text = drpatientinfo["ASSIGNED_REMARKS"].ToString();
                    LblAssignedDoc.Text = drpatientinfo["ASSIGNED_DOCTOR"].ToString();
                    LblAssignedBy.Text = drpatientinfo["ASSIGNEDBY"].ToString();
                    LblAssignedOn.Text = assinedtime;
                }
                else
                {
                    TR_fieldDoc2.Visible = false;
                    TR_fieldDoc3.Visible = false;
                }

                string reporttime = drpatientinfo["REPORTTIME"].ToString();
                if (reporttime.Length > 3)
                {
                    LBFieldReport.Text = drpatientinfo["FIELD_REPORT"].ToString();
                    LblFieldRem.Text = drpatientinfo["Field_REMARKS"].ToString();
                    LblFieldDoctor.Text = drpatientinfo["FIELD_DOCTOR"].ToString();
                    LblReoprtTime.Text = reporttime;
                    BtnFieldVisit.Visible = false;
                }
                else
                {
                    TR_fieldDoc.Visible = false;
                    TR_fieldDoc1.Visible = false;
                }

                #region TPAResponse

                //TPA Response Data
                if (tparesponse.Length > 3)
                {
                    //Added by Raj on 7-Aug-13:high end
                    txtApprvedCommiteeAmnt.Text = drpatientinfo["COMMTAPPAMOUNT"].ToString();
                    //End
                    txtappamount.Text = drpatientinfo["APPAMOUNT"].ToString();
                    txtappinwords.Value = drpatientinfo["APPAMOUNTWORDS"].ToString();
                    txtrrent.Value = drpatientinfo["ROOMRENT_TPA"].ToString();
                    txtdfee.Value = drpatientinfo["DOCTORFEE"].ToString();
                    txtothers.Value = drpatientinfo["OTHERSTPA"].ToString();
                    txtaremarks.Value = drpatientinfo["REMARKSP"].ToString();
                    LBLauthNo.Text = drpatientinfo["AUTHRIZATIONNO"].ToString();

                    txtmedicine.Value = drpatientinfo["MEDICINE_CAP"].ToString();
                    txticharge.Value = drpatientinfo["INVESTIGATION_CAP"].ToString();
                    TxtSurgeonChargesCAP.Value = drpatientinfo["SURGEON_CAP"].ToString();
                    TxtAsstSurgeonCAP.Value = drpatientinfo["ASSTSURGEON_CAP"].ToString();

                    TxtAnesthesiaCAP.Value = drpatientinfo["ANESTHESIA_CAP"].ToString();
                    txtexpenCAP.Value = drpatientinfo["OT_CAP"].ToString();
                    TxtDurationCAP.Value = drpatientinfo["DUR_STAY_CAP"].ToString();
                    TxtOTPackageCAP.Value = drpatientinfo["OT_PACKAGECAP"].ToString();
                    TxtClaimno.Text = drpatientinfo["CLAIMNO"].ToString();
                    TxtFileNo.Text = drpatientinfo["TPA_FILENO"].ToString();
                    TxtICUCap.Value = drpatientinfo["ICUCAP"].ToString();
                    if (rbCopayment.Items.FindByText(drpatientinfo["COPAYMENT"].ToString()) != null)
                    {
                        rbCopayment.ClearSelection();
                        rbCopayment.Items.FindByText(drpatientinfo["COPAYMENT"].ToString()).Selected = true;
                    }
                    if (rbCopayType.Items.FindByText(drpatientinfo["COPAYMENT_TYPE"].ToString()) != null)
                    {
                        rbCopayType.ClearSelection();
                        rbCopayType.Items.FindByText(drpatientinfo["COPAYMENT_TYPE"].ToString()).Selected = true;
                    }
                    TxtCopayPercent.Value = drpatientinfo["COPAYMENT_PERC"].ToString();
                    LblAbsValue.Text = drpatientinfo["COPAYMENT_AMT"].ToString();
                    TxtCoPayRemarks.Text = drpatientinfo["COPAYMENT_REMARKS"].ToString();

                    rbCopayment.Enabled = false;
                    rbCopayType.Enabled = false;
                    TxtCopayPercent.Disabled = true;

                    //if (RbTreatmentPlan.Items.FindByText(drpatientinfo["TREATMENT_PLAN"].ToString()) != null)
                    //{
                    //    RbTreatmentPlan.ClearSelection();
                    //    RbTreatmentPlan.Items.FindByText(drpatientinfo["TREATMENT_PLAN"].ToString()).Selected = true;
                    //}
                    if (RbTreatmentPlan.Items.FindByText(drpatientinfo["TREATMENT_TYPE"].ToString()) != null)
                    {
                        RbTreatmentPlan.ClearSelection();
                        RbTreatmentPlan.Items.FindByText(drpatientinfo["TREATMENT_TYPE"].ToString()).Selected = true;
                    }
                    if (DdlRoomType.Items.FindByText(drpatientinfo["ROOMTYPE_TPA"].ToString()) != null)
                    {
                        DdlRoomType.ClearSelection();
                        DdlRoomType.Items.FindByText(drpatientinfo["ROOMTYPE_TPA"].ToString()).Selected = true;
                    }

                    TxtICD10.Text = drpatientinfo["ICD10_TPA"].ToString();
                }
                else
                {
                    // ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "showHideCoPayment('Yes');", true);
                }
                #endregion TPAResponse

                //IN CASE OF RTA CODE 
                txtinjuri.Value = drpatientinfo["CAUSEOFINJURY"].ToString();
                txtinjurydate.Value = drpatientinfo["DATEOFINJURY"].ToString();

                LblMLC.Text = drpatientinfo["MLC_NONMLC"].ToString();
                FIRLBL.Text = drpatientinfo["FIR"].ToString();
                AlcoholLBL.Text = drpatientinfo["ALCOHOL_DRUGS"].ToString();

                lblImplantName.Text = drpatientinfo["IMPLANTNAME"].ToString();
                LblCGHSValid.Text = drpatientinfo["TOKEN_VAL"].ToString();
                TxtAdvisedBy.Text = drpatientinfo["ADVISEDBY"].ToString();
                string zone2 = drpatientinfo["TPAZONE"].ToString().Trim();

                tpoanesthesia = null;
                preillnessdueto = null;
                pkgrate = null;
                RoomType = null;
                roomtype = null;
                assinedtime = null;
                reporttime = null;
                zone2 = null;

                ViewState["isvalidexist"] = "no";
                ViewState["hid"] = hid;
                bool flag = true;

                //added on 17/06/2013 cancel upload file
                if (hosprequest.Equals("CANCEL"))
                {
                    Tr_cancelfile.Visible = true;
                    if (drpatientinfo["CANCELLATIONTYPE"].ToString().Length > 3)
                    {
                        td_CancellationType.Visible = true;
                        LblCancellationType.Visible = true;
                        LblCancellationType.Text = drpatientinfo["CANCELLATIONTYPE"].ToString();
                    }
                    if (drpatientinfo["HospCancelFile"].ToString().Length > 3)
                    {
                        lnkCancelfile.Text = drpatientinfo["HospCancelFile"].ToString();
                    }

                    //Added by Nithya on 22/4/2015 - fill cancellation type
                    DdlCancellationType.Enabled = true;

                }
                // until here
                //Added by Raj Sharma on 1-Aug-2013 : Start
                //TNHSP Commetee Approved Amount 
                string cmtApr = string.Empty;
                cmtApr = objpreAuth.getCommeteeApprvd(refno, entitycode);
                if (cmtApr.Length > 0)
                {
                    lblApprvedCommiteeAmnt.Visible = true;
                    txtApprvedCommiteeAmnt.Visible = true;
                }
                else
                {
                    lblApprvedCommiteeAmnt.Visible = false;
                    txtApprvedCommiteeAmnt.Visible = false;
                }

                //End

                //added by Nithya on 18-04-2018 - approver detail
                if (userrole.ToLower().Equals("cmo") && tparesponse.Length > 3 && drpatientinfo["APVR_STATUS"].ToString().Length > 3)
                {
                    TR_APPROVER_INFO.Visible = true;
                    lblApproverRemarks.Text = drpatientinfo["APVR_REMARKS"].ToString();
                    lblApproverStatus.Text = "Status : " + drpatientinfo["APVR_STATUS"].ToString() + " Amount : " + drpatientinfo["APVR_AMT"].ToString();
                    lblApproverTime.Text = " Approved By " + drpatientinfo["APVR_BY"].ToString() + " at Time: " + drpatientinfo["APVR_TIME"].ToString();
                }

                #region ValidatorRemarks

                //Validator Remarks

                patDt = preauthData.Tables[1];

                if (patDt.Rows.Count > 0)
                {
                    drpatientinfo = patDt.Rows[0];
                    ViewState["isvalidexist"] = "yes";

                    //if (IsSeniorValidatorRoleEnable == true)
                    //{
                    //    string strSevStatus = drpatientinfo["SE_VSTATUS"].ToString();
                    //    if (!strSevStatus.Equals("VALIDATED"))
                    //    {
                    //        ImageButton1.Visible = false;
                    //    }
                    //}


                    lblHigherRoomtype.Text = drpatientinfo["HIGH_ENTITLEMENT"].ToString();
                    string MemConReason = drpatientinfo["MEM_CONSENT"].ToString();
                    if (drpatientinfo["CONSENT_REASON"].ToString().Length > 2)
                    {
                        MemConReason = MemConReason + "-" + drpatientinfo["CONSENT_REASON"].ToString();
                    }
                    lblMemberConsentReason.Text = MemConReason;
                    string vremarks = "";

                    if (drpatientinfo["VTIME"].ToString().Length > 3 && (!userrole.Equals("Senior Validator")))
                    {
                        TR_Validator.Visible = true;
                        TR_CGHS_ECHS.Visible = true;

                        vremarks = drpatientinfo["VREMARKS"].ToString();
                        string[] severity = vremarks.Split(':');
                        string validatortime = "Validated By " + drpatientinfo["VID"].ToString();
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
                        LblValidatorTime.Text = validatortime + " at Time: " + drpatientinfo["VTIME"].ToString();
                        TxtValidation.Text = vremarks;
                        BtnClaimRem.Visible = false;

                        severity = null;
                        validatortime = null;
                        //if (drpatientinfo["SE_VTIME"].ToString().Length > 3)
                        //{
                        //    txtSeValRemarks.Text = drpatientinfo["SE_VREMARKS"].ToString();
                        //    tr_SE_VALIDATOR.Visible = true;
                        //}

                        //Added by Nithya on 28/4/2015 - cancel with RAISE QUERY
                        if (DdlCancellationType.Items.FindByText(drpatientinfo["VCancellationType"].ToString()) != null)
                        {
                            DdlCancellationType.ClearSelection();
                            DdlCancellationType.Items.FindByText(drpatientinfo["VCancellationType"].ToString()).Selected = true;
                            DdlCancellationType.Enabled = false;
                        }
                    }
                    else
                    {
                        string strVremarks = "";
                        string[] arrVremarks;
                        if (drpatientinfo["VREMARKS"].ToString().Length > 3)
                        {
                            strVremarks = drpatientinfo["VREMARKS"].ToString();
                        }
                        if (strVremarks.Contains(":"))
                        {
                            arrVremarks = strVremarks.Split(':');
                            string replacestr = arrVremarks[0].Trim() + ":";
                            strVremarks = strVremarks.Replace(replacestr, "");
                            TxtValidation.Text = strVremarks;
                        }
                        ImageButton1.Visible = false;
                        //txtSeValRemarks.Text = drpatientinfo["SE_VREMARKS"].ToString();

                        //Added by Nithya on 28/4/2015 - cancel with RAISE QUERY
                        if (DdlCancellationType.Items.FindByText(drpatientinfo["VCancellationType"].ToString()) != null)
                        {
                            DdlCancellationType.ClearSelection();
                            DdlCancellationType.Items.FindByText(drpatientinfo["VCancellationType"].ToString()).Selected = true;
                            DdlCancellationType.Enabled = false;
                        }

                        if (userrole.Equals("Senior Validator"))
                        {
                            if (IsSeniorValidatorRoleEnable == true)
                            {
                                txtaremarks.Disabled = true;
                                BtnClaimRem.Visible = true;
                                TR_CGHS_ECHS.Visible = true;
                                //tr_SE_VALIDATOR.Visible = true;
                                //LblStatus.Text = drpatientinfo["SE_VSTATUS"].ToString();

                                if (LblStatus.Text == "VALIDATED" || LblStatus.Text.Contains("RAISE QUERY"))
                                {
                                    ddlstatus.Visible = false;
                                    LblStatus.Visible = true;
                                    BtnClaimRem.Visible = false;
                                    //txtSeValRemarks.Enabled = false;
                                }
                            }

                        }
                        else if (userrole.ToLower().Contains("validator"))
                        {
                            TR_Validator.Visible = true;
                        }

                    }
                    if (drpatientinfo["ADMT_INTTIME"].ToString().Length > 5)
                    {
                        LblAdmitTime.Text = "Admit Initimation Time: " + drpatientinfo["ADMT_INTTIME"].ToString();
                    }

                    MemConReason = null;
                    vremarks = null;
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
                        if (userrole.Equals("Senior Validator"))
                        {
                            ImageButton1.Visible = false;
                        }
                        else if (userrole.ToLower().Contains("validator"))
                        {
                            ImageButton1.Visible = false;
                            TR_Validator.Visible = true;
                            TR_CGHS_ECHS.Visible = true;
                            BtnClaimRem.Visible = true;
                        }
                        else
                        {
                            ImageButton1.Visible = false;
                        }
                    }


                    valcachekey = null;
                }

                #endregion ValidatorRemarks

                #region CGHSData

                //CGHS/ECHS Data Bind
                if ((entitycode.Contains("CGHS")) || (entitycode.Contains("ECHS")))
                {
                    lblemployer.Text = "Office in which Employed";
                    lblcardholder.Text = "Card Holder";
                    lblcardno.Text = "Family Card No";
                    lblcardtype.Text = "Card Type";
                    TR_Pre0.Visible = false;
                    TR_Pre1.Visible = false;
                    TR_Pre2.Visible = false;
                    TR_Pre3.Visible = false;
                    TR_Pre4.Visible = false;
                    TR_Pre5.Visible = false;
                    TR_Pre6.Visible = false;
                    TR_Pre7.Visible = false;
                    TR_Pre8.Visible = false;
                    TR_Pre9.Visible = false;
                    TR_Pre10.Visible = false;
                    TR_Pre11.Visible = false;
                    TR_Pre12.Visible = false;
                    TR_Pre13.Visible = false;

                    TR_Maternity.Visible = false;
                    TR_RTA0.Visible = false;
                    TR_RTA1.Visible = false;
                    // TR_AppAmt0.Visible = false;
                    TR_CAP0.Visible = false;
                    TR_CAP1.Visible = false;
                    TR_CAP2.Visible = false;
                    TR_CAP3.Visible = false;
                    TxtICUCap.Visible = false;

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

                    TDempId.Visible = false;
                    lblcid.Visible = false;
                    TDInscomp.Visible = false;
                    TRCGHS_RoomType.Visible = true; // New Row for Higher Entitlement Condition.
                    TR_CGHS_ECHS.Visible = true; // New Row for Claims Validation 
                    TRCGHS1.Visible = true;
                    TRCGHS2.Visible = true;
                    LblDispensry.Visible = true;
                    if ((entitycode.Contains("CGHS")))
                    {
                        DdlDispensary.Items.Insert(0, "Select CGHS Dispensary");
                        LbltpaidH.Text = "URN Number";
                        LblDispClincs.Text = "CGHS Dispensary/Zonal Office";
                        LblPayerDispensary.Text = "CGHS Dispensary";
                    }
                    else if (entitycode.Contains("ECHS"))
                    {
                        DdlDispensary.Items.Insert(0, "Select ECHS Polyclinics");
                        LbltpaidH.Text = "URN Number";
                        LblDispClincs.Text = "ECHS Polyclinics/Zonal Office";
                        LblPayerDispensary.Text = "ECHS Polyclinics";
                    }

                    DdlDispensary.Items[0].Value = "0";
                    if (Cache["AllCGHSData"] == null)
                    {
                        objhelperBAL.GetCGHSECHSData();
                    }
                    DataTable dispdT = (DataTable)Cache["AllCGHSData"];

                    int i = 0;
                    string cghscode1 = "";
                    string zone1 = "";

                    if (tparesponse.Length > 3)
                    {
                        DdlDispensary.Visible = false;
                        LblDispensry.Visible = true;
                        foreach (DataRow dr in dispdT.Rows)
                        {
                            cghscode1 = dr["CGHSCODE"].ToString().Trim();
                            if (cghscode1.Equals(cghsdisp))
                            {
                                LblDispensry.Text = dr["ZONE"].ToString();
                                Lblcghsdisp1.Text = dr["ZONE"].ToString().Trim();
                                break;
                            }
                        }
                    }
                    else
                    {
                        foreach (DataRow dr in dispdT.Rows)
                        {
                            if (dr["CGHSCODE"].ToString().Contains(entitycode))
                            {
                                i++;
                                DdlDispensary.Items.Insert(i, dr["ZONE"].ToString());
                                DdlDispensary.Items[i].Value = dr["CGHSCODE"].ToString();
                            }
                            zone1 = dr["ZONE"].ToString().Trim();
                            if (zone1.Equals(zone2))
                            {
                                cghscode1 = dr["CGHSCODE"].ToString().Trim();
                                Lblcghsdisp1.Text = dr["ZONE"].ToString().Trim();
                            }
                        }
                        if (DdlDispensary.Items.FindByValue(cghscode1) != null)
                        {
                            DdlDispensary.Items.FindByValue(cghscode1).Selected = true;
                        }
                    }
                    cghscode1 = null;
                    zone1 = null;

                    aIntimation.Visible = true;
                    aIntimation.HRef = QueryStringModule.Encrypt("~/CGHS/CGHSIntimationLetter.aspx?refno=" + refno + "&hid=" + hid);
                }
                else
                {
                    lblcardno.Text = "Family Card No.";
                    lblcardtype.Text = "Policy Type";
                    if (claimstatus != "UNSUBMITTED")
                    {
                        flag = false;
                        BtnClaimRem.Visible = false;
                        BtnCancelPreauth.Visible = false;
                    }
                    else if ((tparesponse.Length > 3 && userrole.ToLower() != "cmo") || (tparesponse.Length > 3 && preauthstatusString.Length > 3 && preauthstatusString.ToLower().Contains("cmo") && userrole.ToLower() == "cmo"))
                    {
                        flag = false;
                        BtnClaimRem.Visible = false;
                        if (preauthstatusString.Contains("CANCELLED"))
                        {
                            BtnCancelPreauth.Visible = false;
                        }
                    }
                    else if (userrole.Equals("Senior Validator"))
                    {
                        if (IsSeniorValidatorRoleEnable == true)
                        {
                            foreach (System.Web.UI.WebControls.ListItem item in Tpastatus)
                            {
                                if (item.Value.Equals("1") || item.Value.Equals("13"))
                                {
                                    ddlstatus.Items.Add(item);
                                }
                            }
                        }
                    }
                    else
                    {
                        if ((hosprequest == "SUBMITTED") || (hosprequest == "INFO SUBMITTED") || (hosprequest == "EMERGENCY") || (hosprequest == "RECONSIDER") || (hosprequest == "ENHANCE") || (hosprequest == "EMERGENCY SUBMITTED"))
                        {
                            if (isEnhance && ((hosprequest == "INFO SUBMITTED") || (hosprequest == "RECONSIDER")))
                            {
                                foreach (System.Web.UI.WebControls.ListItem item in Tpastatus)
                                {
                                    if ((item.Value.Equals("1")) || (item.Value.Equals("3")) || (item.Value.Equals("4")) || (item.Value.Equals("14")))
                                    {
                                        ddlstatus.Items.Add(item);
                                    }
                                }
                            }
                            else if (TotalAppAmount > 0 && userrole.ToLower() != "cmo")
                            {
                                foreach (System.Web.UI.WebControls.ListItem item in Tpastatus)
                                {

                                    if (lblreqtypeh.Text == "ENHANCE" && (item.Value.Equals("14")) || lblreqtypeh.Text == "RECONSIDER" && (item.Value.Equals("14")) || (item.Value.Equals("1")) || (item.Value.Equals("4")) || lblreqtypeh.Text == "ENHANCE" && (item.Value.Equals("3")))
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
                            else if (hosprequest == "ENHANCE")
                            {
                                foreach (System.Web.UI.WebControls.ListItem item in Tpastatus)
                                {
                                    if ((item.Value.Equals("1")) || (item.Value.Equals("3")) || (item.Value.Equals("4")) || (item.Value.Equals("14")))
                                    {
                                        ddlstatus.Items.Add(item);
                                    }
                                }
                            }
                            else
                            {
                                if (isEnhance && ((hosprequest == "INFO SUBMITTED")  || (hosprequest == "RECONSIDER") ))
                                {
                                    foreach (System.Web.UI.WebControls.ListItem item in Tpastatus)
                                    {
                                        if ((item.Value.Equals("1")) || (item.Value.Equals("3")) || (item.Value.Equals("4")) || (item.Value.Equals("14")))
                                        {
                                            ddlstatus.Items.Add(item);
                                        }
                                    }
                                }
                                else
                                {
                                    //if (!userrole.Equals("Senior Validator"))
                                    //{
                                    foreach (System.Web.UI.WebControls.ListItem item in Tpastatus)
                                    {
                                        if ((item.Value.Equals("1")) || (item.Value.Equals("2")) || (item.Value.Equals("3")))
                                        {
                                            ddlstatus.Items.Add(item);
                                        }
                                    }
                                }
                                // }

                            }
                        }
                        else if (hosprequest == "CANCEL")
                        {
                            foreach (System.Web.UI.WebControls.ListItem item in Tpastatus)
                            {
                                if (item.Value.Equals("11") || item.Value.Equals("1")) //Added by Nithya on 22/4/2015 - cancel with RAISE QUERY
                                {
                                    ddlstatus.Items.Add(item);
                                }
                            }
                        }
                        else
                        {
                            flag = false;
                        }
                        //if (userrole.Equals("Senior Validator"))
                        //{
                        //    if (IsSeniorValidatorRoleEnable == true)
                        //    {
                        //        foreach (System.Web.UI.WebControls.ListItem item in Tpastatus)
                        //        {
                        //            if (item.Value.Equals("1") || item.Value.Equals("13"))
                        //            {
                        //                ddlstatus.Items.Add(item);
                        //            }
                        //        }
                        //    }
                        //}


                    }
                }   //End of if CGHS/ECHS

                #endregion CGHSData

                if (flag)
                {
                    ddlstatus.Items.Insert(0, "select status");
                   // txtappamount.Text = "";
                    //txtappinwords.Value = "";
                    txtaremarks.InnerText = "";
                }
                else
                {
                    ImageButton1.Visible = false;
                    ddlstatus.Visible = false;
                    LblStatus.Visible = true;
                    LblStatus.Text = preauthstatusString;
                }

                //======= Display Preauth History Data 
                patDt = preauthData.Tables[2];

                HistoryGridView.DataSource = patDt;
                HistoryGridView.DataBind();

                


                //======= Display Uploaded Files
                //patDt = preauthData.Tables[3];

                //FillReportGridView(patDt);

                GetPackageProcDetails(refno, hid);
                //FillReportVidiosGridView(patDt); //Added by Nithya on 28/3/2014 - upload video files
                //============BSI=============
                strRcardno = lblpolno.Text;
                string strURN = lbltpaid.Text;
                //DisplayBalanceSumInsured(entitycode, strRcardno, strURN);
                if (entitycode == TNEntitycode || entitycode == DemoTNEntitycode)
                {
                    if (entitycode == DemoTNEntitycode)
                    {
                        cmchistnPolicyNo = DemocmchistnPolicyNo;
                        //----Live TN Scheme Balance Sum Testing-----
                    }
                    displayPolicyPackageBuffer(refno);

                    if (userrole.Contains("CMO") && claimstatus == "UNSUBMITTED")
                    {
                        String[] strArrTotalClaimd = lblTotalClaimed.Text.Split('/');
                        Double dblTotalClaimd = 0;
                        Double dblBalAmount = Double.TryParse(lblPkgBuffer.Text.Trim(), out dblBalAmount) ? Convert.ToDouble(lblPkgBuffer.Text.Trim()) : 0;

                        if (cmoapproved_amount == 0)
                        {
                            dblTotalClaimd = Convert.ToDouble(strArrTotalClaimd[0]) - dblAppAmount;
                            lblPkgBuffer.Text = Convert.ToString(TotalAppAmount + dblBalAmount);
                        }
                        else
                        {
                            dblTotalClaimd = Convert.ToDouble(strArrTotalClaimd[0]);
                        }
                        lblTotalClaimed.Text = dblTotalClaimd.ToString() + " / " + strArrTotalClaimd[1].ToString();
                    }
                }
                else
                {
                    string PolicyId = "";

                    cachekey = "PISEnable_" + entitycode;
                    if (Cache[cachekey] == null)
                    {
                        objEnablePayerValidatorRole.isPayerPlatformEnable(entitycode);
                    }

                    isPISEnable = (bool)Cache[cachekey];
                    if (isPISEnable)
                    {
                        //if (strRcardno.Trim().Length < 3)
                        //{
                        PolicyId = objPolicyBAL.GetMemberPolicyProductId(strRcardno, strURN, entitycode);
                        //}
                        //else
                        //{
                        strURN = lblpolno.Text;
                        //}
                        displayPolicyPackageBuffer(refno);
                    }

                    //displayPolicyPackageBuffer(entitycode, refno, strRcardno, strURN, cmchistnPolicyNo);
                }
                if (!String.IsNullOrEmpty(drpatientinfo["IS_SUSPICIOUS_CASE"].ToString()) && drpatientinfo["IS_SUSPICIOUS_CASE"].ToString() == "Y")
                {
                    lblSuspicious.InnerText = "This is Suspicious case.";
                    lblSuspicious.Visible = true;
                    ImageButton1.Visible = false;
                    btnSuspicious.Visible = false;
                    a_scorecard.Visible = false;
                }
                else
                {
                    if (userrole.Equals("Approver"))
                    {
                        ImageButton1.Visible = true;
                    }
                }
            }
            #endregion
            else
            {
                appErr.Err_Log_Write("display() --> patDt.Rows.Count -> Invalid Ref No " + refno);
                Session["msg"] = "Invalid Ref No.";
                Response.Redirect("TPAInbox.aspx", false);
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            MessageLBL.Text = Err_Text;
            appErr.Err_Log_Write("display ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            MessageLBL.Text = Err_Text;
            appErr.Err_Log_Write("display ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {
            if (preauthData != null) preauthData.Dispose();
            if (patDt != null) patDt.Dispose();
            if (policyDt != null) policyDt.Dispose();
            if (memberDt != null) memberDt.Dispose();

        }
    }

    private void CustomizeLabelHeader(string TPACodeY)
    {
        if (objhelperBAL.GetYeshswiniTPACode(TPACodeY)) //put to HelperBAL
        {
            LBLauthNo.Text = LBLRefId.Text;
            LBLauthNo.Enabled = false;

            lblemployer.Text = "Cooperative Society Name";
            lblcardholder.Text = "Main Member Name";
            LblTokenVal.Text = "Membership Date";
            LblFamilyType_H.Text = "Poverty Line";

            LblEmployerVillage.Text = "Cooperative Society Village";
            LblEmployerTaluk.Text = "Cooperative Society Taluk";
            LblEmployerDistrict.Text = "Cooperative Society District";
            lblcardno.Text = "Family Card No./MemberShip ID#";

            LbltpaidH.Visible = false;
            lbltpaid.Visible = false;
            HLFindIdData.Visible = false;

            // Relation with Primary Insured/Main Member
            Lblicd10Code.Text = "Procedure Code";
            TR_copayment1.Visible = false;
            TR_copayment2.Visible = false;
            a_aiims.Visible = false;
            TR_TPA_CAP.Visible = false;

            LblIcdCode_H.Visible = false;
            lblicd.Visible = false;
            LBLICD2.Visible = false;
            LBLICD3.Visible = false;
            LBLICD4.Visible = false;
            LBLICD5.Visible = false;
            LblICDPcsCode_H.Visible = false;
            lblcpt.Visible = false;
            LBLCPTCODE2.Visible = false;
            LBLCPTCODE3.Visible = false;
            LBLCPTCODE4.Visible = false;
            LBLCPTCODE5.Visible = false;

            TR_Occupation.Visible = true;
            TR_PrmNum.Visible = true;
            //LblPrmNum.Visible = true;
            //TxtPrmNum.Visible = true;
            TR_AnnualIncome.Visible = true;

            TR_EmpVillage.Visible = true;
            // LblEmployerTaluk.Visible = true;
            TR_EmpDistrict.Visible = true;
            // LblEmployerDistrict.Visible = true;
            // TxtEmployerDistrict.Visible = true;
            //TR_RelevantClinical.Visible = false;
            TR_PEDComplication.Visible = false;
            TR_dueAlcohol.Visible = false;
            TR_BP0.Visible = false;
            TR_BP1.Visible = false;
            TR_BP.Visible = false;
            TR_Pre0.Visible = false;
            TR_Pre1.Visible = false;
            TR_Pre2.Visible = false;
            TR_Pre3.Visible = false;
            TR_Pre4.Visible = false;
            TR_Pre5.Visible = false;
            TR_Pre6.Visible = false;
            TR_Pre7.Visible = false;
            TR_Pre8.Visible = false;
            TR_Pre9.Visible = false;
            TR_Pre10.Visible = false;
            TR_Pre11.Visible = false;
            TR_Pre12.Visible = false;
            TR_Pre13.Visible = false;
            TR_TypeofAnesthesia.Visible = false;
            TextBoxWatermarkExtender1.WatermarkText = " ";

            if (rbCopayment.Items.FindByValue("No") != null)
            {
                rbCopayment.ClearSelection();
                rbCopayment.Items.FindByValue("No").Selected = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", " showHideCoPayment('No');", true);
            }
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "showHideCoPayment('No');", true);
        }
    }

    public void date()
    {
        string sTime = lbluptime.Text;
        CultureInfo cul = new CultureInfo("ru-RU");
        DateTime subTime;
        if (DateTime.TryParse(sTime, cul, DateTimeStyles.None, out subTime))
        {
            main = Convert.ToString(DateTime.Now.Subtract(subTime));
            if (main.Contains("."))
            {
                main = main.Substring(0, main.LastIndexOf('.'));
            }
        }
        else
        {
            main = " ";
        }
    }

    private bool CheckApprovalLimit()
    {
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
    private void GetPackageProcDetails(string refno, string histid)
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

    protected void FillReportGridView(DataTable filedt)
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

    protected void FillReportVidiosGridView(DataTable filedt)
    {
        DataTable gridDt = new DataTable();
        gridDt.Columns.Add("uploadedvediosfiles");
        gridDt.Columns.Add("remarks");
        refno = decrefno;

        if (filedt.Rows.Count > 0)
        {
            DataRow row = filedt.Rows[0];
            string[] FileUpload = new string[5];
            string[] remarksArr = new string[5];
            int k = 0;
            int j = 0;
            for (int i = 41; i < 46; i++)
            {
                FileUpload[k] = row[i].ToString();
                k++;
            }
            for (int i = 46; i <= 50; i++)
            {
                remarksArr[j] = row[i].ToString();
                j++;
            }
            for (int i = 0; i < FileUpload.Length; i++)
            {
                if (!((FileUpload[i] == null) || (FileUpload[i] == "")))
                {
                    string[] tempArr = { FileUpload[i], remarksArr[i] };
                    gridDt.LoadDataRow(tempArr, true);
                }
            }
            GridUploadVedio.DataSource = gridDt;
            GridUploadVedio.DataBind();
        }
    }

    private string GetIncompName(string inscompcode)
    {
        DataTable entityDT = null;
        string inscompname = "";
        if (Application["InsCompName"] == null)
        {
            Application["InsCompName"] = objNewEntity.GetINSCompName();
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

    private void GridCardDatafill(DataTable memberDt)
    {
        string entitycode = Convert.ToString(Session["entitycode"]);
        string policy = lblpolno.Text.Trim();
        DataTable newdt = null;
        try
        {
            newdt = new DataTable();
            if (memberDt.Rows.Count > 0)
            {
                string memmberids = Convert.ToString(memberDt.Rows[0].ItemArray.GetValue(0));
                string[] memebridsArr = memmberids.Split('|');

                newdt.Columns.Add("MEMBERID");
                newdt.Columns.Add("POLICYNO");

                for (int i = 0; i < memebridsArr.Length; i++)
                {
                    string[] tempArr = { memebridsArr[i], policy };
                    newdt.LoadDataRow(tempArr, true);
                }

                GridCardData.DataSource = newdt;
                GridCardData.DataBind();
            }
            else
            {
                LblMsg.Text = "There is no Item to Show !!";
            }


        }

        finally
        {
            if (newdt != null) newdt.Dispose();
            if (memberDt != null) memberDt.Dispose();
        }
    }

    private bool Check_PackageRateAvailable(string payercode, string providercode)
    {
        bool result = objPackage.Check_PackageRateAvailable(payercode, providercode);
        return result;
    }

    public void InsuranceCompany()
    {
        DataTable dt = new DataTable();
        string entitycode = Convert.ToString(Session["entitycode"]);
        string cachekey = entitycode + "EnablePayerInsuranceAff";
        if (Cache[cachekey] == null)
        {
            objNewEntity.GetPayerInsuranceAff(entitycode);
        }
        string cardtypeenable = Convert.ToString(Cache[cachekey]);
        if (cardtypeenable == "Y")
        {
            cachekey = entitycode + "_PayerInsuranceAff";
            if (Cache[cachekey] != null)
            {
                dt = null;
                dt = (DataTable)Cache[cachekey];
                DdlInsComp.DataSource = dt;
                DdlInsComp.DataTextField = Convert.ToString(dt.Columns[1]);
                DdlInsComp.DataValueField = Convert.ToString(dt.Columns[0]);
                DdlInsComp.DataBind();
            }
        }
        else
        {
            if (Application["InsCompName"] == null)
            {
                Application["InsCompName"] = objNewEntity.GetINSCompName();
            }

            dt = (DataTable)Application["InsCompName"];
            DdlInsComp.DataSource = dt;
            DdlInsComp.DataTextField = dt.Columns[1].ToString();
            DdlInsComp.DataValueField = dt.Columns[0].ToString();
            DdlInsComp.DataBind();
            dt.Dispose();
        }
        DdlInsComp.Items.Insert(0, "Select Ins Comp.");
        DdlInsComp.Items[0].Value = "0";
    }

    private void ManageControlVisible()
    {
        TD_EmpidVal.Visible = false;
        TD_EmpidLbl.Visible = false;
        TDempId.Visible = false;
        TDempIdVal.Visible = false;

        TR_DutyDrChg.Visible = false;
        TR_ConsultDrChg.Visible = false;
        Tr_RoomChg.Visible = false;
        TR_medicineChg.Visible = false;

        TR_SurgeonChg.Visible = false;
        TR_AnethesiaChg.Visible = false;
        TR_ImplantName.Visible = false;
        TR_ConSumeChg.Visible = false;

        TR_BedSideChg.Visible = false;
    }

    private void CustomizeLabelText(string TPACodeY)
    {
        objWebFormMasterBAL = new WebFormMasterBAL();
        objLabelTextMasterBAL = new LabelTextMasterBAL();
        string formid = objWebFormMasterBAL.GetFormID("tpadetails.aspx", "ppn/tpa/ui/");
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

    private void DisplayBalanceSumInsured(string entitycode, string strRcardno, string strURN)
    {
        try
        {
            strRcardno = lblpolno.Text;
            strURN = lbltpaid.Text;
            //TR_BalanceSumAssured.Visible = true;
            TR_BalanceSumAssured1.Visible = true;
            string strRemAmt = objpreAuth.DisplayBalanceSumInsured(entitycode, strRcardno, strURN);
            lblRemAmt.CssClass = "gridheader";
            lblRemAmt.Text = strRemAmt.ToString();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }
    private void displayPolicyPackageBuffer(string refno)
    {
        try
        {
            DataTable dt = new DataTable();
            double TotalAppAmount = 0;
            double PolicySum = 0;
            double BalanceAmount = 0;
            double PackageBuffer = 0;
            double remamnt = 0;
            string userrole = Session["userrole"].ToString();
            string response = objTMS_Member.GetSumAssuredBalance(refno);
            //DataSet DsResNos = new DataSet();
            //DsResNos = objModel_Common.ConvertJsonToDataSet(response);
            dt = objCommon.ConvertJsonToDataTable(response);
            // dt = objpreAuth.BalanceSumInsuredWithBuffer(entitycode, refno, strRcardno, strURN, PolicyId, "P", isMemberEnabled, userrole);
            if (dt.Rows.Count > 0)
            {
                //TR_PackageBuffer.Visible = true;
                //TR2.Visible = true;
                lblIsPkgBuffer.Text = dt.Rows[0]["isPackageBuffer"].ToString();
                lblPolicySum.Text = dt.Rows[0]["PolicySumAssured"].ToString();// + " / " + dt.Rows[0]["PackageRateBuffer"].ToString();
                lblTotalClaimed.Text = dt.Rows[0]["TotalApprovedAmount"].ToString() + " / " + lbltcost.Text;

                if (Double.TryParse(dt.Rows[0]["PolicySumAssured"].ToString(), out PolicySum))
                {
                    PolicySum = Convert.ToDouble(dt.Rows[0]["PolicySumAssured"].ToString());
                }
                if (Double.TryParse(dt.Rows[0]["TotalApprovedAmount"].ToString(), out TotalAppAmount))
                {
                    TotalAppAmount = Convert.ToDouble(dt.Rows[0]["TotalApprovedAmount"].ToString());
                }
                if (Double.TryParse(dt.Rows[0]["PackageRateBuffer"].ToString(), out PackageBuffer))
                {
                    PackageBuffer = Convert.ToDouble(dt.Rows[0]["PackageRateBuffer"].ToString());
                }
                
                    remamnt = Convert.ToDouble(dt.Rows[0]["REMAMT"].ToString());
                lblRemAmt.Text = remamnt.ToString();
                TxtHidRemAmt.Value = remamnt.ToString();
               // TxtHidRemAmt.Value = Convert.ToDouble(dt.Rows[0]["PackageRateBuffer"].ToString());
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
                TR2.Visible = false;
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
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
                MessageLBL.Text = "The server is busy. Please download the file after sometime.";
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


    protected void preDocument_Click(object sender, EventArgs e)
    {
        DataTable dt = new DataTable();
        string refno = LBLRefId.Text.Trim();
        dt = objpreAuth.GetPreauth_Documents(refno);
        if (dt.Rows.Count > 0)
        {
            DownloadCosolidatedFiles(dt, "PREAUTH", refno);
        }
    }
    protected void claimDocument_Click(object sender, EventArgs e)
    {
        DataTable dt = new DataTable();
        string refno = LBLRefId.Text.Trim();
        dt = objClaimsBAL.GetClaims_Documents(refno);
        if (dt.Rows.Count > 0)
        {
            DownloadCosolidatedFiles(dt, "CLAIMS", refno);
        }
    }
    protected void DownloadCosolidatedFiles(DataTable dt, string filetype, string refno)
    {
        bool filesfind = true;

        string TempPath = ConfigurationManager.AppSettings["TempFolder"];
        string sessionID = Path.Combine(TempPath, Session.SessionID);
        string folderName = refno + "_" + DateTime.Now.ToString("MMddyyyyHHmmssfff");
        TempPath = Path.Combine(sessionID, folderName);

        if (!Directory.Exists(TempPath))
        {
            Directory.CreateDirectory(TempPath);
        }

        try
        {


            objClaimsBAL = new ClaimsBAL();
            string[] fPath = new string[50];
            FileInfo filetotal, tempfile;
            string fext = "";
            bool flagcreate = false;
            bool isopen = true;
            string fixedpath = fBAL.getUploadPath(filetype); //added by Karthick on 15-12-2014 - file upload download

            //string refno = LBLRefId.Text.Trim();
            string pdfFilePath = fixedpath + refno + "_" + filetype + "_Document.pdf";
            string zipFilePath = fixedpath + refno + "_" + filetype + "_Document.zip";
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
                                //fname = (filetotalext.Remove(0, fixedpath.Length + refno.Length));
                                int len = filetotalext.LastIndexOf("\\") + refno.Length + 1;
                                fname = (filetotalext.Remove(0, len));

                                int pos = filetotalext.LastIndexOf(".");
                                fext = filetotalext.Substring(pos, filetotalext.Length - pos);
                                fext = fext.ToLower();
                                if (fext == ".pdf")
                                {
                                    PdfReader.unethicalreading = true;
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
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Consolidated PDF file cannot be generated... Please download individual files.');", true);
                    //Added by Karthick Hiding error log from user on 16/03/2016
                    //LblMsg.Text = Err_Text;
                    //appErr.Err_Log_Write("LbDownloadAll_OnClick ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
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
            //appErr.Err_Log_Write("LbDownloadAll_OnClick ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            //LblMsg.Text = Err_Text;
            //appErr.Err_Log_Write("LbDownloadAll_OnClick ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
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
    protected void btnrevoke_Click(object sender, EventArgs e)
    {
        try
        {
            string refno = Convert.ToString(decrefno);
            string msg = "";
            string response = objTMS_Member.RevokeDeniedCase(refno);

            if (response == "Update successful")
            {
                msg = "Response For " + lblpname.Text + " Is Revoke To " + lblHospname.Text;
            }
            else
            {
                msg = "There seems to be an Exception. Please inform the IT Team";
            }

            // Escape the message to safely insert into JavaScript
            string escapedMsg = System.Web.HttpUtility.JavaScriptStringEncode(msg);

            string script = "<script type='text/javascript'>alert('" + escapedMsg + "'); window.open('', '_self'); window.close();</script>";

            ClientScript.RegisterStartupScript(this.GetType(), "CloseTab", script);
        }
        catch (HttpException ex)
        {
            appErr.Err_Log_Write("btnrevoke_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
    }

    private string ConvertToWords(decimal number)
    {
        if (number == 0) return "Zero";

        string[] a = { "", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine", "Ten",
                   "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen", "Seventeen",
                   "Eighteen", "Nineteen" };

        string[] b = { "", "", "Twenty", "Thirty", "Forty", "Fifty", "Sixty", "Seventy", "Eighty", "Ninety" };

        long num = (long)Math.Floor(number); // integer part only
        if (num > 999999999) return "Overflow";

        string str = "";
        string nStr = num.ToString().PadLeft(9, '0'); // pad to 9 digits
        int crore = int.Parse(nStr.Substring(0, 2));
        int lakh = int.Parse(nStr.Substring(2, 2));
        int thousand = int.Parse(nStr.Substring(4, 2));
        int hundred = int.Parse(nStr.Substring(6, 1));
        int lastTwo = int.Parse(nStr.Substring(7, 2));

        // Crores
        if (crore > 0)
        {
            str += (crore < 20 ? a[crore] : b[crore / 10] + " " + a[crore % 10]) + " Crore ";
        }

        // Lakhs
        if (lakh > 0)
        {
            str += (lakh < 20 ? a[lakh] : b[lakh / 10] + " " + a[lakh % 10]) + " Lakh ";
        }

        // Thousands
        if (thousand > 0)
        {
            str += (thousand < 20 ? a[thousand] : b[thousand / 10] + " " + a[thousand % 10]) + " Thousand ";
        }

        // Hundreds
        if (hundred > 0)
        {
            str += a[hundred] + " Hundred ";
        }

        // Last two digits
        if (lastTwo > 0)
        {
            str += (lastTwo < 20 ? a[lastTwo] : b[lastTwo / 10] + " " + a[lastTwo % 10]) + " ";
        }

        return str.Trim();
    }

    protected void btnSuspicious_Click(object sender, EventArgs e)
    {
        try
        {
            modalpop_Action.Show();
        }
        catch (Exception ex)
        {
            appErr.Err_Log_Write("Error in Submitting " + ex.ToString());
            ShowMessage_DOM("", "", "", "Something went wrong. Please try again.");
        }
    }

    protected void btnSubmitRemarks_Click(object sender, EventArgs e)
    {
        //string refNo = ViewState["DP_refno"].ToString();
        // string encryptedRefNo = QueryStringModule.EncryptParam("refno", refNo);
        try
        {
            SuspiciousData suspiciousData = new SuspiciousData
            {
                RefNo = LBLRefId.Text,
                HospCode = LblHospcode.Text,
                HID = ViewState["hid"].ToString(),
                Status = "SUBMIITED",
                Remarks = txtApprovalRemarks.Text.Trim(),
                ReportedUserRole = Session["userrole"].ToString(),
                ReportedBy = Session["userid"].ToString(),
                VerifiedUserRole = null,
                VerifiedBy = null,
                Module = "Preauth",
                ActionID = 0,
            };
            string eftPayload = JsonConvert.SerializeObject(suspiciousData);
            string response = objFraudModel.UpdateSuspiciousData(eftPayload);
            if (!string.IsNullOrEmpty(response))
            {
                ApiResponse result = JsonConvert.DeserializeObject<ApiResponse>(response);

                if (result != null && result.Message == "SUCCESS")
                {
                    string message = "Case is moved to AFO for verification";
                    string script = "alert('" + message + "'); window.location='" + ResolveUrl("~/PPN/TPA/UI/TPAInbox.aspx") + "';";
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "preauthMsg", script, true);

                    //Response.Redirect("~/PPN/TPA/UI/TPAInbox.aspx", false);
                    //ShowMessage_DOM("", "", "", "Case has been marked as Suspicious");
                }
            }
            else
            {
                ShowMessage_DOM("", "", "", "Something went wrong. Please try again.");
            }

        }
        catch (Exception ex)
        {
            appErr.Err_Log_Write("Error in Submitting " + ex.ToString());
            ShowMessage_DOM("", "", "", "Something went wrong. Please try again.");
        }

    }

    protected void LB_DraftFile1_Click(object sender, EventArgs e)
    {
        try
        {
            string filename = LB_DraftFile1.Text.Trim();
            DownloadOffline_Click(filename);
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            ShowMessage("", "", "", Err_Text);
            appErr.Err_Log_Write("LB_DraftFile1_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            ShowMessage("", "", "", Err_Text);
            appErr.Err_Log_Write("LB_DraftFile1_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    private void DownloadOffline_Click(string filename)
    {
        try
        {
            byte[] returnFile = fBAL.downloadFiles("PREAUTH", filename);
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
                    Response.ContentType = "application/octet-stream";
                    Response.AddHeader("Content-Disposition", "attachment; filename=" + filename);
                    Response.AddHeader("Content-Length", returnFile.Length.ToString());
                    Response.BinaryWrite(returnFile);
                    Response.Flush();
                    HttpContext.Current.ApplicationInstance.CompleteRequest();
                }
            }
            else
            {
                ShowMessage("", "This file does not exist.", "", "");
            }
        }
        catch (HttpException ex)
        {
            ShowMessage("", "", "", Err_Text);
            appErr.Err_Log_Write("DownloadOffline_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            ShowMessage("", "", "", Err_Text);
            appErr.Err_Log_Write("DownloadOffline_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

}