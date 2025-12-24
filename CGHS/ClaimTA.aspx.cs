using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
//using com.healthsprint.hsint;
using System.EnterpriseServices;
using System.Runtime.InteropServices;
using System.Xml.Serialization;
using System.IO;
using System.Text;
using System.ComponentModel;
using ICSharpCode.SharpZipLib;
using ICSharpCode.SharpZipLib.Zip;
using System.Net;
using iTextSharp.text.pdf;
using iTextSharp.text;
using System.Configuration;
using System.Web.UI.HtmlControls;
using System.Threading;
using System.Globalization;

public partial class CGHS_ClaimTA : System.Web.UI.Page
{
    #region PRIVATE FIELDS

    ClaimsBAL objClaimsBAL = null;
    FieldDoctorBAL objFieldDoctorBAL = null;
    PreauthClaimsBAL objPreauthClaimsBAL = null;
    HelperBAL objHelperBAL = null;
    EnablePayerValidatorRoleBAL objEnablePayerValidatorRoleBAL = null;
    MemberBAL objMemberBAL = null;
    SMSEmailFooterMsgBAL objSMSEmailFooterMsgBAL = null;
    PackageBAL objPackageBaL = null;
    ExtendedClaimsBO objExtendedClaimsBO = null;
    TPADetailsBO objTPADetailsBO = null;
    WebFormMasterBAL objWebFormMasterBAL = null;
    LabelTextMasterBAL objLabelTextMasterBAL = null;
    PreAuthBAL objPreAuthBAL = null;
    PolicyBAL objPolicyBAL = null;
    MasterTypeBAL objMasterTypeBAL = null;
    string refno = "";

    string cmchistnPolicyNo = "116935";
    String TNEntitycode = "T_18193";
    string DemocmchistnPolicyNo = "117670";
    String DemoTNEntitycode = "T_19671";
    // Added by Karthi download / upload on  23-04-2014
    UnZipFile objUnZipFile = new UnZipFile();
    DownloadBAL fBAL = new DownloadBAL(); //added by Karthick on 15-12-2014 - file upload download
    //Added by Karthick Hiding error log from user on 16/03/2016
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    string bsiStrDate = HelperBAL.bsiStrDate;
    double bsiPolicySum = HelperBAL.bsiPolicySum;
    #endregion PRIVATE FIELDS

    #region EVENT METHODS

    protected void Page_Load(object sender, EventArgs e)
    {
        objClaimsBAL = new ClaimsBAL();
        objFieldDoctorBAL = new FieldDoctorBAL();
        objPreauthClaimsBAL = new PreauthClaimsBAL();
        DataTable DocDt = null;
        DataTable gdt = null;

        try
        {
            DocDt = new DataTable();
            gdt = new DataTable();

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
                if (!IsPostBack)
                {
                    // Karthick changed on flagging updation 21-04-2014
                    if (Session["READMSG"] != null)
                    {
                        Session["READMSG"] = null;
                    }
                    string redirectURL = "";
                    redirectURL = "~/PPN/TPA/UI/TaClaimInbox.aspx";

                    string entitytype = Convert.ToString(Session["entitytype"]);
                    if (entitytype.Equals("T"))
                    {
                        if (Request.QueryString["refno"] != null)
                        {
                            refno = Request.QueryString["refno"].ToString();
                            ViewState["DP_refno"] = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"].ToString());
                            string DP_refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
                            if ((DP_refno.Length > 3) && (DP_refno.Length < 31))
                            {
                                if ((DP_refno.Contains("'")) || (DP_refno.Contains("--")) || (DP_refno.Contains(";")))
                                {
                                    Session["msg"] = "Invalid Ref No.";
                                    Response.Redirect(redirectURL);
                                }
                                else
                                {

                                    TextBox[] txtPackage = new TextBox[] { TxtPackage_AP, TxtPackage1_AP, TxtPackage2_AP, TxtPackage3_AP, TxtPackage4_AP };//, TxtPackage5_AP, TxtPackage6_AP, TxtPackage7_AP, TxtPackage8_AP, TxtPackage9_AP, TxtPackage10_AP, TxtPackage11_AP, TxtPackage12_AP, TxtPackage13_AP, TxtPackage14_AP, TxtPackage15_AP, TxtPackage16_AP, TxtPackage17_AP, TxtPackage18_AP, TxtPackage19_AP };
                                    DropDownList[] ddlpackgeRate = new DropDownList[] { DdlPackageRate_AP, DdlPackageRat1_AP, DdlPackageRat2_AP, DdlPackageRat3_AP, DdlPackageRat4_AP };
                                    HtmlInputHidden[] txtHidRate = new HtmlInputHidden[] { TxtSelrate_AP, TxtSelrate1_AP, TxtSelrate2_AP, TxtSelrate3_AP, TxtSelrate4_AP };
                                    DropDownList[] txtPkgCnt = new DropDownList[] { txtPackage_Count_AP, txtPackage1_Count_AP, txtPackage2_Count_AP, txtPackage3_Count_AP, txtPackage4_Count_AP };
                                    TextBox[] PkgSubTotalCntrl = new TextBox[] { lblPackage_SubTotal_AP, lblPackage1_SubTotal_AP, lblPackage2_SubTotal_AP, lblPackage3_SubTotal_AP, lblPackage4_SubTotal_AP };
                                    HtmlInputHidden[] txtHidstayx = new HtmlInputHidden[] { txtHidstay, txtHidstay1, txtHidstay2, txtHidstay3, txtHidstay4 };
                                    HtmlInputHidden[] pkgNoofStayCountControl = new HtmlInputHidden[] { hidPackage_NoofStay_Count, hidPackage1_NoofStay_Count, hidPackage2_NoofStay_Count, hidPackage3_NoofStay_Count, hidPackage4_NoofStay_Count };
                                    objHelperBAL = new HelperBAL();
                                    for (int i = 0; i < txtPackage.Length; i++)
                                    {
                                        txtPackage[i].Attributes.Add("onkeyup", "javascript:ValidatePackageAval(" + txtPackage[i].ClientID + ",event);");
                                        txtPackage[i].Attributes.Add("onBlur", "javascript:ValidatePackagename(" + txtPackage[i].ClientID + "," + ddlpackgeRate[i].ClientID + "," + txtPkgCnt[i].ClientID + ");");
                                        ddlpackgeRate[i].Attributes.Add("onchange", "javascript:GetSelRate(" + ddlpackgeRate[i].ClientID + "," + txtHidRate[i].ClientID + ");");
                                        txtPkgCnt[i].Attributes.Add("onchange", "javascript:GetStaycount(" + txtPkgCnt[i].ClientID + "," + txtHidstayx[i].ClientID + ");");
                                        txtPackage[i].Attributes.Add("onpaste", "JavaScript:return false;");
                                        PkgSubTotalCntrl[i].Attributes.Add("readonly", "true");
                                        //txtPkgCnt[i].Items.AddRange(objHelperBAL.GetNoofStay());
                                        // txtPkgCnt[i].Attributes.Add("onchange", "javascript:CalculateTrCost();");
                                        txtPkgCnt[i].Enabled = false;

                                        //string[] noofstayhdn = pkgNoofStayCountControl[i].Value.Split('|');
                                        //txtPkgCnt[i].DataSource = noofstayhdn;
                                        //txtPkgCnt[i].DataBind();
                                        //if (txtPkgCnt[i].Items.FindByValue(txtHidstayx[i].Value.ToString()) != null)
                                        //{
                                        //    txtPkgCnt[i].Items.FindByValue(txtHidstayx[i].Value.ToString()).Selected = true;
                                        //}
                                        //ddlpackgeRate[i].DataSource = txtHidRate[i].Value;
                                        //ddlpackgeRate[i].DataBind();
                                        //if (ddlpackgeRate[i].Items.FindByValue(txtHidRate[i].Value.ToString()) != null)
                                        //{
                                        //    ddlpackgeRate[i].Items.FindByValue(txtHidRate[i].Value.ToString()).Selected = true;
                                        //}


                                    }
                                    txtHigenddrugApprovalamt.Attributes.Add("onkeyup", "javascript:CalculateTrCost();");
                                    txtInvestigationApprovalamt.Attributes.Add("onkeyup", "javascript:CalculateTrCost();");

                                    TextBox[] Payable = new TextBox[] { TextBox166, TextBox169, TextBox172, TextBox175, TextBox178, TextBox181, TextBox184, TextBox187, TextBox190, TextBox193, TextBox196, TextBox199, TextBox202, TextBox205, TextBox208, TextBox211, TextBox214, TextBox217, TextBox220, TextBox223, TextBox226, TextBox229, TextBox232, TextBox235, TextBox238, TextBox241, TextBox244, TextBox247, TextBox250, TextBox253, TextBox256, TextBox259, TextBox262, TextBox265, TextBox268, TextBox271, TextBox274, TextBox277, TextBox280, TextBox283, TextBox286, TextBox289, TextBox292, TextBox295, TextBox298, TextBox301, TextBox304, TextBox307, TextBox310, TextBox313, TextBox316, TextBox319, TextBox322, TextBox325, TextBox328, TextBox331, TextBox334, TextBox337, TextBox340, TextBox343, TextBox346, TextBox349, TextBox352, TextBox355, TextBox358, TextBox361, TextBox364, TextBox367, TextBox370, TextBox373, TextBox376 };
                                    TextBox[] NPayable = new TextBox[] { TextBox167, TextBox170, TextBox173, TextBox176, TextBox179, TextBox182, TextBox185, TextBox188, TextBox191, TextBox194, TextBox197, TextBox200, TextBox203, TextBox206, TextBox209, TextBox212, TextBox215, TextBox218, TextBox221, TextBox224, TextBox227, TextBox230, TextBox233, TextBox236, TextBox239, TextBox242, TextBox245, TextBox248, TextBox251, TextBox254, TextBox257, TextBox260, TextBox263, TextBox266, TextBox269, TextBox272, TextBox275, TextBox278, TextBox281, TextBox284, TextBox287, TextBox290, TextBox293, TextBox296, TextBox299, TextBox302, TextBox305, TextBox308, TextBox311, TextBox314, TextBox317, TextBox320, TextBox323, TextBox326, TextBox329, TextBox332, TextBox335, TextBox338, TextBox341, TextBox344, TextBox347, TextBox350, TextBox353, TextBox356, TextBox359, TextBox362, TextBox365, TextBox368, TextBox371, TextBox374, TextBox377 };
                                    for (int i = 0; i < 71; i++)
                                    {
                                        Payable[i].Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                                        NPayable[i].Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                                        Payable[i].Attributes.Add("OnChange", "javascript:return calculate();");
                                    }
                                    //BtnSubmit.Attributes.Add("onclick", "javascript:return validatePayable();");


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

                                    TxtCopayPercent.Attributes.Add("OnKeyUp", "javascript:return CalculateCopayAbsValue();");


                                    txtappamount.Attributes.Add("onpaste", "javascript:return false;");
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

                                    string entitycode = Convert.ToString(Session["entitycode"]);
                                    string cachekey = entitycode + "_ClaimsAdjudicationEnable";


                                    if (Cache[cachekey] == null)
                                    {
                                        objClaimsBAL.CreateClaimsAdjudicationEnableCache(entitycode);
                                    }
                                    if (Convert.ToString(Cache[cachekey]) == "Y")
                                    {
                                        a_scorecard.Visible = true;
                                        //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "loadValidationRule();", true);

                                    }
                                    string userrole = Convert.ToString(Session["userRole"]);
                                    if (userrole.ToLower().Contains("validator"))
                                    {
                                        if (userrole.ToLower().Contains("senior"))
                                        {
                                        }
                                        else
                                        {
                                            BtnSubmit.Visible = false;
                                            txtaremarks.Disabled = true;
                                            chkDischargeConfirm.Enabled = false;
                                            ddlstatus.Enabled = false;
                                        }
                                        BtnClaimRem.Visible = true;
                                        TxtValidation.ReadOnly = false;


                                    }
                                    else if (userrole.ToLower().Contains("viewer"))
                                    {
                                        BtnSubmit.Visible = false;
                                        preDocument.Visible = true;
                                        claimDocument.Visible = true;

                                    }
                                    else if (userrole.ToLower().Contains("data"))
                                    {
                                        BtnSubmit.Visible = false;
                                    }

                                    if (userrole.ToLower().Equals("cmo") || userrole.ToLower().Equals("approver"))
                                    {
                                        btnM_and_M.Visible = true;


                                    }
                                    HyperLinkRefId.NavigateUrl = QueryStringModule.Encrypt("~/PPN/TPA/UI/TPADetails.aspx?refno=" + DP_refno);
                                    display();
                                    displayEmergencyData(); //Added By Nithya on 01/12/2016
                                    triggerValidation("pageload");//Added By Nithya on 17/05/2017
                                    CustomizeLabelHeader(entitycode); // Customized Labels   
                                    CustomizeLabelText(entitycode);

                                    if (ViewState["DISCHARGE_FILE"] == null || ViewState["DISCHARGE_FILE"].ToString().Length == 0)
                                    {
                                        chkDischargeConfirm.Enabled = false;
                                    }

                                    cachekey = entitycode + "EnablePayerFieldDoctor";
                                    if (Cache[cachekey] == null)
                                    {
                                        objFieldDoctorBAL.GetEnablePayerFieldDoctor(entitycode);
                                    }

                                    if (Convert.ToString(Cache[cachekey]) == "Y")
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
                                            objFieldDoctorBAL.CreateFieldDoctor(entitycode, providercode);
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
                                            }
                                        }
                                        DdlFieldDoc.Items.Insert(0, "Select Field Doctor");
                                    }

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
                                            BtnUnlock.Visible = true;
                                        }
                                        else
                                        {
                                            string lockedby = Convert.ToString(Cache[cachkey]);
                                            if (lockedby != userID)
                                            {
                                                BtnSubmit.Visible = false;
                                                BtnClaimRem.Visible = false;
                                                BtnFieldVisit.Visible = false;
                                                LblLockedBy.Text = "Locked By: " + lockedby;
                                            }
                                            else
                                            {
                                                BtnUnlock.Visible = true;
                                            }
                                        }

                                    }

                                }
                                /*-------------------Claims Head Lock (CMCHISTN)----------------------------*/
                                string ID = "";
                                string locked = "";
                                PreAuthBAL objpreAuth = new PreAuthBAL();
                                DataTable dtref = new DataTable();
                                dtref = objpreAuth.RefNoExists(DP_refno);
                                if (dtref.Rows.Count > 0)
                                {
                                    ID = dtref.Rows[0]["REFNO"].ToString();
                                    locked = dtref.Rows[0]["LOCKEDBY"].ToString();
                                }
                                if (ID.Length > 3)
                                {
                                    BtnSubmit.Visible = false;
                                    BtnClaimRem.Visible = false;
                                    BtnFieldVisit.Visible = false;
                                    btnCaseWithHeld.Visible = true;
                                    LblLockedBy.Text = "Case Withheld by " + locked;
                                }
                                string CaseRefno = "";
                                DataTable dtCaseHist = new DataTable();
                                dtCaseHist = objpreAuth.CaseWithHeldExists(DP_refno);
                                if (dtCaseHist.Rows.Count > 0)
                                {
                                    CaseRefno = dtCaseHist.Rows[0]["REFNO"].ToString();
                                }
                                if (CaseRefno.Length > 3)
                                {
                                    btnCaseWithHeld.Visible = true;
                                }

                                freezeButtons(DP_refno); //Added by Nithya on 15/5/2015 - Freeze Buttons
                                //cmoPackageValidation();
                            }
                            else
                            {
                                Session["msg"] = "Invalid Ref No.";
                                Response.Redirect(redirectURL);
                            }
                        }
                        else
                        {
                            Session["msg"] = "Invalid Ref No.";
                            Response.Redirect(redirectURL);
                        }

                    }
                    else
                    {
                        Response.Redirect("~/hConnect/LoginPPN.aspx");

                    }
                }
            }
            Tr_Employer.Visible = false;
            TR_PolicyProduct.Visible = false;
            LblcardHolder1.Text = "Family Head Name";
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
        finally
        {
            objClaimsBAL = null;
            objFieldDoctorBAL = null;
            objPreauthClaimsBAL = null;
            if (DocDt != null)
            {
                DocDt.Dispose();
            }
            if (gdt != null)
            {
                gdt.Dispose();
            }

        }

    }

    private void cmoPackageValidation()
    {
        //cmo package validation
        string userrole = Session["userrole"].ToString();
        if (userrole.ToLower().Equals("approver"))
        {
            string PolicyProduct = "TNHSP-CMCHISTN";
            string entitycode = Session["entitycode"].ToString();
            if (entitycode == TNEntitycode || entitycode == DemoTNEntitycode)
            {
                if (entitycode == DemoTNEntitycode)
                {
                    PolicyProduct = "Demo UIIC";
                    cmchistnPolicyNo = DemocmchistnPolicyNo;
                }

                //get healthSchemeUId
                string healthSchemeUId = string.Empty;
                PolicyBAL objPolicyBAL = new PolicyBAL();
                DataTable dt = objPolicyBAL.GetPayerHealthScheme(entitycode, cmchistnPolicyNo);
                DataView dvH = new DataView(dt);
                string format = "dd/MM/yyyy h:m tt";
                DateTime aDate;
                string admdate = lbladmittime.Text;
                if (DateTime.TryParseExact(admdate, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out aDate))
                {
                    dvH.RowFilter = " FROMDATE >= '" + aDate.ToString("yyyy-MM-dd hh:mm:ss") + "' and TODATE<='" + aDate.ToString("yyyy-MM-dd hh:mm:ss") + "'";
                    if (dvH.Count > 0)
                    {
                        DataTable dtH = dvH.ToTable();
                        healthSchemeUId = dtH.Rows.Count > 0 ? dtH.Rows[0]["UID"].ToString() : string.Empty;
                    }
                }
                ////////////////////

                TPAPackageBufferBAL ObjTPAPackageBufferBAL = new TPAPackageBufferBAL();
                string cachekey = "BufferPolicyProduct_" + entitycode;
                DataTable dtBufferPkg = new DataTable();
                if (Cache["cachekey"] == null)
                {
                    dtBufferPkg = ObjTPAPackageBufferBAL.FillPayPkgBufferdetails(entitycode, PolicyProduct, healthSchemeUId);
                    Cache.Insert(cachekey, dtBufferPkg, null, DateTime.MaxValue, TimeSpan.FromDays(1));
                }
                dtBufferPkg = (DataTable)Cache[cachekey];

                if (dtBufferPkg.Rows.Count > 0)
                {
                    DataView dv = new DataView(dtBufferPkg);
                    dv.RowFilter = " isCmoApp =1 and (ProcedureName='" + hidPackage1.Value.Trim() + "' or ProcedureName='" + hidPackage2.Value.Trim() + "' or ProcedureName='" + hidPackage3.Value.Trim() + "' or ProcedureName='" + hidPackage4.Value.Trim() + "' or ProcedureName='" + hidPackage5.Value.Trim() + "')";
                    if (dv.Count > 0)
                    {
                        BtnSubmit.Visible = false;
                    }
                }
            }
        }
    }

    private void triggerValidation(string triggerType)
    {
        objPreAuthBAL = new PreAuthBAL();
        string userrole = Session["userrole"].ToString();
        string entitycode = Session["entitycode"].ToString();
        string refno = lblRefId.Text.ToString();
        string package = TextBox165.Text.ToString();
        string urn = TextBox2.Text.Trim();
        string rationcard = TextBox4.Text.Trim();
        string hospcode = LblHospcode.Text.Trim();

        string triggerMsg = string.Empty;
        triggerMsg = objPreAuthBAL.Trigger_Validation(triggerType, "claims", userrole, entitycode, refno, package, urn, rationcard, hospcode);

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
                        BtnSubmit.Visible = false;
                        return;
                    }
                }
            }
        }
    }

    protected void lnkUploadFileImplants_Command(object sender, CommandEventArgs e)
    {
        try
        {
            string filename = string.Empty;
            string cmd = e.CommandArgument.ToString();
            if (cmd == "lnkUploadFileImplants")
            {
                filename = lnkUploadFileImplants.Text.Trim();
                Download_Click(filename);
            }
            else if (cmd == "lnkUploadFileImplants2")
            {
                filename = lnkUploadFileImplants2.Text.Trim();
                Download_Click(filename);
            }
            else if (cmd == "lnkUploadFileImplants3")
            {
                filename = lnkUploadFileImplants3.Text.Trim();
                Download_Click(filename);
            }
            else if (cmd == "lnkUploadFileImplants4")
            {
                filename = lnkUploadFileImplants4.Text.Trim();
                Download_Click(filename);
            }
            else if (cmd == "lnkUploadFileImplants5")
            {
                filename = lnkUploadFileImplants5.Text.Trim();
                Download_Click(filename);
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("lnkUploadFileImplants_Command ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("lnkUploadFileImplants_Command ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    private Boolean validate()     // Karthick changed on flagging start 15-04-2014
    {
        refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
        objHelperBAL = new HelperBAL();
        string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();

        string userrole = Convert.ToString(Session["userRole"]);
        if (userrole.ToLower() == "validator")
        {
            if (TxtValidation.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtValidation.Text.Trim()))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + specialCharError + " in Validation Remarks.');", true);
                return false;
            }
        }

        if (ddlstatus.SelectedItem.Text.Trim() == "APPROVED" && ViewState["DISCHARGE_FILE"] != null && ViewState["DISCHARGE_FILE"].ToString().Length > 0)
        {
            if (!(chkDischargeConfirm.Checked))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Confirm the Checkbox of Discharge Summary.');", true);
                return false;
            }
        }

        if (Session["READMSG"] != null)
        {
            if (!Session["READMSG"].ToString().Trim().Equals(refno.Trim()))
            {
                Session["READMSG"] = null;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please read the intenal message then try to submit.');", true);
                return false;
            }
        }
        else if (ViewState["NOMSG"].Equals("N"))
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please read the intenal message then try to submit.');", true);
            return false;
        }
        Session["READMSG"] = null;
        return true;
    }    // Karthick changed on flagging end 15-04-2014

    protected void saveClaimsByValidator()
    {
        objClaimsBAL = new ClaimsBAL();
        DataTable dt = new DataTable();
        refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
        try
        {
            if (validate())  // Karthick changed on flagging 15-04-2014
            {
                string valRemarks = TxtValidation.Text.Trim();
                if (valRemarks.Length > 5)
                {
                    string hid = Convert.ToString(ViewState["hid"]).Trim();



                    //adpt.Fill(dt);
                    dt = objClaimsBAL.GetClaimTPACGHSCLAIMVALID(refno, hid);
                    string validatorid = "";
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
                        bool isupdate = false;
                        try
                        {
                            string isexist = Convert.ToString(ViewState["isvalidexist"]);
                            string userid = Session["userid"].ToString();
                            string claimstatus = "PRE-VALIDATED";
                            //objClaimsBAL.ClaimUpdateInsertCGHSCLAIMVALID(isexist, userid, valRemarks, refno, hid, claimstatus);
                            objClaimsBAL.Claim_SaveBy_Validator(refno, hid, userid, valRemarks, claimstatus, isexist);
                            isupdate = true;
                        }
                        finally
                        {

                            if (isupdate)
                            {
                                ViewState["isvalidexist"] = "yes";
                                Session["msg"] = "Validation Remarks for " + TextBox1.Text.Trim() + " is Updated.";

                                Response.Redirect("~/PPN/TPA/UI/TPAClaimInbox.aspx");
                            }
                            else
                            {
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Request Cannot be Submitted...Check the Data and Re-Submit.');", true);
                            }
                        }
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter Claims Validation Remarks.');", true);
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
            appErr.Err_Log_Write("saveClaimsByValidator ->  " + refno + " - " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("saveClaimsByValidator ->  " + refno + " - " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
        finally
        {
            objClaimsBAL = null;
            if (dt != null)
            {
                dt.Dispose();
            }

        }

    }

    protected void LbDownloadAll_OnClick(object sender, EventArgs e)
    {

        objClaimsBAL = new ClaimsBAL();
        DataTable dt = null;

        refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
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
            dt = new DataTable();
            string[] fPath = new string[20];
            FileInfo filetotal, tempfile;
            string fext = "";
            bool flagcreate = false;
            bool isopen = true;
            string fixedpath = fBAL.getUploadPath("CLAIMS"); //added by Karthick on 15-12-2014 - file upload download
            refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;

            string pdfFilePath = fixedpath + refno + "_" + LblHospital.Text.Trim() + ".pdf";
            string zipFilePath = fixedpath + refno + "_" + LblHospital.Text.Trim() + ".zip";
            // Modified by Karthi download / upload on  23-04-2014
            pdfFilePath = objUnZipFile.ReplaceSpecialCharacters(pdfFilePath);
            zipFilePath = objUnZipFile.ReplaceSpecialCharacters(zipFilePath);
            dt = objClaimsBAL.GetAllClaimsBrowserFile(refno);

            for (int i = 0; i < 20; i++)
            {
                if (dt.Rows[0].ItemArray.GetValue(i) != DBNull.Value)
                {
                    if (Convert.ToString(dt.Rows[0].ItemArray.GetValue(i)).Length > 4)
                    {
                        //fPath[i] = fixedpath + Convert.ToString(dt.Rows[0].ItemArray.GetValue(i));
                        string outFile = fBAL.downloadConsolidatedFiles("CLAIMS", Convert.ToString(dt.Rows[0].ItemArray.GetValue(i)), TempPath);   //added by Karthick on 15-12-2014 - file upload download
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

                    string disFile = string.Empty;
                    if (ViewState["DISCHARGE_FILE"] != null && ViewState["DISCHARGE_FILE"].ToString().Length > 0)
                    {
                        string outFile = fBAL.downloadConsolidatedFiles("CLAIMS", ViewState["DISCHARGE_FILE"].ToString(), TempPath);
                        disFile = !(string.IsNullOrEmpty(outFile)) ? outFile.ToString() : null;
                        if (outFile.ToString().Equals("FileServerDown"))
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The server is busy. Please download the file after sometime.');", true);
                            return;
                        }
                    }

                    if (disFile.Length > 0)
                    {
                        w0 = newDocument.PageSize.Width - 50;
                        h0 = newDocument.PageSize.Height - 10;
                        PdfOutline oline_discharge = new PdfOutline(root, PdfAction.GotoLocalPage(1, new PdfDestination(PdfDestination.XYZ, -1, 10000, 0), pdfWriter), "Discharge Summary", true);

                        if (File.Exists(disFile))
                        {
                            filetotal = new FileInfo(disFile);
                            fname = (filetotal.FullName.Remove(0, fixedpath.Length + refno.Length));
                            fext = filetotal.Extension.ToLower();
                            if (fext == ".pdf")
                            {
                                PdfReader inputdoc = new PdfReader(disFile);
                                count = inputdoc.NumberOfPages;
                                for (int page = 1; page <= count; page++)
                                {
                                    newDocument.NewPage();
                                    newDocument.SetPageSize(new iTextSharp.text.Rectangle(PageSize.A3));
                                    pdfPageCount++;
                                    if (pdfNewPageFlag == true)
                                    {
                                        PdfOutline oline_discharge1 = new PdfOutline(oline_discharge, PdfAction.GotoLocalPage(pdfPageCount, new PdfDestination(PdfDestination.XYZ, -1, 10000, 0), pdfWriter), fname);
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
                                iTextSharp.text.Image gif = iTextSharp.text.Image.GetInstance(disFile);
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
                                PdfOutline oline_discharge1 = new PdfOutline(oline_discharge, PdfAction.GotoLocalPage(pdfPageCount, new PdfDestination(PdfDestination.XYZ, -1, 10000, 0), pdfWriter), fname);
                                pdfNewPageFlag = false;
                            }
                        }
                        pdfNewPageFlag = true;
                    }


                    //////////////////////////////
                    for (int i = 0; i < 5; i++)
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


                        for (int i = 0; i < 5; i++)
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


                    fileexists = false;
                    for (int i = 5; i < 10; i++)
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
                        PdfOutline oline2 = new PdfOutline(root, PdfAction.GotoLocalPage(pdfPageCount + 1, new PdfDestination(PdfDestination.XYZ, -1, 10000, 0), pdfWriter), "Investigation Reports", true);
                        for (int i = 5; i < 10; i++)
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
                                            PdfOutline oline121 = new PdfOutline(oline2, PdfAction.GotoLocalPage(pdfPageCount, new PdfDestination(PdfDestination.XYZ, -1, 10000, 0), pdfWriter), fname);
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
                                    PdfOutline oline121 = new PdfOutline(oline2, PdfAction.GotoLocalPage(pdfPageCount, new PdfDestination(PdfDestination.XYZ, -1, 10000, 0), pdfWriter), fname);
                                    pdfNewPageFlag = false;
                                }
                                //}
                                pdfNewPageFlag = true;
                            }
                        }
                    }

                    fileexists = false;
                    for (int i = 10; i < 15; i++)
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
                        PdfOutline oline3 = new PdfOutline(root, PdfAction.GotoLocalPage(pdfPageCount + 1, new PdfDestination(PdfDestination.XYZ, -1, 10000, 0), pdfWriter), "Billing Information", true);
                        for (int i = 10; i < 15; i++)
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
                                    PdfReader inputdoc = new PdfReader(fPath[i]);
                                    count = inputdoc.NumberOfPages;
                                    for (int page = 1; page <= count; page++)
                                    {
                                        newDocument.NewPage();
                                        newDocument.SetPageSize(new iTextSharp.text.Rectangle(PageSize.A3));
                                        pdfPageCount++;
                                        if (pdfNewPageFlag == true)
                                        {
                                            PdfOutline oline131 = new PdfOutline(oline3, PdfAction.GotoLocalPage(pdfPageCount, new PdfDestination(PdfDestination.XYZ, -1, 10000, 0), pdfWriter), fname);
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
                                    PdfOutline oline131 = new PdfOutline(oline3, PdfAction.GotoLocalPage(pdfPageCount, new PdfDestination(PdfDestination.XYZ, -1, 10000, 0), pdfWriter), fname);
                                    pdfNewPageFlag = false;
                                }
                                //}
                                pdfNewPageFlag = true;
                            }
                        }
                    }

                    fileexists = false;
                    for (int i = 15; i < 20; i++)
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
                        PdfOutline oline4 = new PdfOutline(root, PdfAction.GotoLocalPage(pdfPageCount + 1, new PdfDestination(PdfDestination.XYZ, -1, 10000, 0), pdfWriter), "More Information Files", true);

                        for (int i = 15; i < 20; i++)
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
                                    PdfReader inputdoc = new PdfReader(fPath[i]);
                                    count = inputdoc.NumberOfPages;
                                    for (int page = 1; page <= count; page++)
                                    {
                                        newDocument.NewPage();
                                        newDocument.SetPageSize(new iTextSharp.text.Rectangle(PageSize.A3));
                                        pdfPageCount++;
                                        if (pdfNewPageFlag == true)
                                        {
                                            PdfOutline oline141 = new PdfOutline(oline4, PdfAction.GotoLocalPage(pdfPageCount, new PdfDestination(PdfDestination.XYZ, -1, 10000, 0), pdfWriter), fname);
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
                                    PdfOutline oline141 = new PdfOutline(oline4, PdfAction.GotoLocalPage(pdfPageCount, new PdfDestination(PdfDestination.XYZ, -1, 10000, 0), pdfWriter), fname);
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
                    appErr.Err_Log_Write("LbDownloadAll_OnClick ->  " + refno + "-" + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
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
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("LbDownloadAll_OnClick ->  " + refno + "-" + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("LbDownloadAll_OnClick ->  " + refno + "-" + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
        finally
        {
            objClaimsBAL = null;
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

    protected void BtnSaveYes_Click(object sender, EventArgs e)
    {
        try
        {
            string userrole = Convert.ToString(Session["userRole"]);
            if (userrole.ToLower() == "validator")
                saveClaimsByValidator();
            else
                saveClaimsByApprover();
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnSaveYes_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnSaveYes_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void BtnSaveNo_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Redirect("~/PPN/TPA/UI/TPAClaimInbox.aspx");
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnSaveNo_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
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
            saveClaimsByValidator();
    }

    protected void BtnSubmit_click(object sender, EventArgs e)
    {
        bool isEnrolment = false;
        if (hidEnrolmentType.Value.ToString() == "0" || hidEnrolmentType.Value.ToString() == "6")
        {
            isEnrolment = true;
            ModalPopupSave.Show();
        }

        if (isEnrolment == false)
            saveClaimsByApprover();
    }


    protected void saveClaimsByApprover()
    {
        try
        {
            if (validate())  // Karthick changed on flagging 15-04-2014
            {
                if (FinalValidation())
                {
                    bool ispackageAllowProcess = true;
                    string cachekeyPCAC = "PCAC_MasterData";
                    string strMasterTypeData = "";
                    string entitycode = Convert.ToString(Session["entitycode"]);
                    DataTable dtMasterType;
                    double dblBalAmount = 0;
                    double dblAppAmount = 0;
                    if (Cache[cachekeyPCAC] == null)
                    {
                        objMasterTypeBAL = new MasterTypeBAL();
                        dtMasterType = objMasterTypeBAL.GetMasterTypeData("PCAC", entitycode);
                        strMasterTypeData = Convert.ToString(dtMasterType.Rows[0]["MASTER_DATA"]);
                        Cache.Insert(cachekeyPCAC, strMasterTypeData, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
                    }
                    strMasterTypeData = (string)Cache[cachekeyPCAC];
                    if (strMasterTypeData.Trim().ToLower().Equals("no"))
                    {
                        if (Double.TryParse(lblPkgBuffer.Text.ToString(), out dblBalAmount))
                        {
                            if (dblBalAmount < 0)
                            {
                                ispackageAllowProcess = false;
                            }
                            //else if (Double.TryParse(txtappamount.Text.ToString(), out dblAppAmount))
                            //{
                            //    if (dblBalAmount < dblAppAmount)
                            //    {
                            //        ispackageAllowProcess = false;
                            //    }
                            //}
                            string SelectedTPAStatus = ddlstatus.SelectedItem.Text;
                            if (SelectedTPAStatus.Contains("DENIED") || SelectedTPAStatus.Equals("NEED MORE INFO"))
                            {
                                ispackageAllowProcess = true;
                            }
                        }
                    }

                    if (ispackageAllowProcess)
                    {
                        insertresponsedetails();
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Approved Amount Cannot Exceed The Remaining Amount.');", true);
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
            appErr.Err_Log_Write("saveClaimsByApprover ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("saveClaimsByApprover ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }

    }


    protected void Download_Click(string filename)
    {
        try
        {
            byte[] returnFile = fBAL.downloadFiles("CLAIMS", filename);   //added by Karthick on 15-12-2014 - file upload download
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
            appErr.Err_Log_Write("Download_Click ->  " + filename + "-" + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("Download_Click ->  " + filename + "-" + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }

    }

    protected void Downloadvedios_Click(string filename)
    {
        try
        {
            byte[] returnFile = fBAL.downloadFiles("CLAIMS", filename);   //added by Karthick on 15-12-2014 - file upload download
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
            appErr.Err_Log_Write("Downloadvedios_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("Downloadvedios_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void GridViewShowUploadedFiles5_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string filename = GridViewShowUploadedFiles5.SelectedRow.Cells[0].Text;
            Download_Click(filename);
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("GridViewShowUploadedFiles5_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("GridViewShowUploadedFiles5_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }

    }

    protected void GridViewShowUploadedFiles_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string filename = GridViewShowUploadedFiles1.SelectedRow.Cells[0].Text;
            Download_Click(filename);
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

    protected void GridViewShowUploadedFiles2_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string filename = GridViewShowUploadedFiles2.SelectedRow.Cells[0].Text;
            Download_Click(filename);
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("GridViewShowUploadedFiles2_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("GridViewShowUploadedFiles2_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }

    }

    protected void GridViewShowUploadedFiles3_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string filename = GridViewShowUploadedFiles3.SelectedRow.Cells[0].Text;
            Download_Click(filename);
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("GridViewShowUploadedFiles3_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("GridViewShowUploadedFiles3_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }

    }

    protected void GridViewShowUploadedFiles4_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string filename = GridViewShowUploadedFiles4.SelectedRow.Cells[0].Text;
            Download_Click(filename);
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("GridViewShowUploadedFiles4_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("GridViewShowUploadedFiles4_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }

    }

    protected void GridUploadVedio_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string filename = GridUploadVedio.SelectedRow.Cells[0].Text;
            Downloadvedios_Click(filename);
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
            string providername = LblHospital.Text;
            objPackageBaL = new PackageBAL();
            string packagegrade = objPackageBaL.GetProviderPackageGrade(payercode, providercode);
            if (Check_PackageRateAvailable(payercode, providercode))
            {
                //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.open(\"TPAViewPackageRate.aspx?Providercode=" + providercode + "&Providername=" + providername + "\",'popup_window','width=1100,height=700,scrollbars=yes,resizable=yes','popup_window.focus()');", true);
                //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.open(\"../PPN/TPA/UI/TPAPackageFileData.aspx?Providercode=" + providercode + "&Providername=" + providername + "&Grade=" + packagegrade + "\",'popup_window','width=1100,height=700,scrollbars=yes,resizable=yes','popup_window.focus()');", true);
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.open(\"../PPN/TPA/UI/TPAPackageFileData.aspx?Providercode=" + QueryStringModule.EncryptParam("Providercode", providercode) + "&Providername=" + QueryStringModule.EncryptParam("Providername", providername) + "&Grade=" + QueryStringModule.EncryptParam("Grade", packagegrade) + "\",'popup_window','width=1100,height=700,scrollbars=yes,resizable=yes','popup_window.focus()');", true);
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
            string providername = LblHospital.Text.Replace("'", " ");

            string MouPath = QueryStringModule.Encrypt("../LabSync/MoUDataEntity.aspx?entitycode=" + providercode + "&ENTITYNAME=" + providername);

            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.open(\"" + MouPath + "\",'popup_window','width=1100,height=700,scrollbars=yes,resizable=yes','popup_window.focus()');", true);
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

    protected void BtnP400_Click(object sender, EventArgs e)
    {
        //LBLauthNo.Text = GenerateP400ClaimNumber();       
    }

    protected bool ValidateFieldDoc()
    {
        objHelperBAL = new HelperBAL();
        string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();

        string remarks = TxtFieldRemarks.Text.Trim();
        string userdata = DdlFieldDoc.SelectedValue.ToString();

        if (DdlFieldDoc.SelectedIndex == 0)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select Assigned Doctor.');onUpdated();", true);
            return false;
        }
        if (remarks.Length < 3)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter Remarks.');onUpdated();", true);
            return false;
        }
        if (remarks.Length > 0)
        {
            if (!objHelperBAL.checkSpecialChar(remarks))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + specialCharError + " in Remarks.');", true);
                return false;
            }
        }

        return true;
    }
    protected void BtnSubmitVisit_Click(object sender, EventArgs e)
    {

        objClaimsBAL = new ClaimsBAL();
        objHelperBAL = new HelperBAL();
        objSMSEmailFooterMsgBAL = new SMSEmailFooterMsgBAL();


        refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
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
        if (ValidateFieldDoc())
        {
            string fieldDoctor = DdlFieldDoc.SelectedItem.Text.ToString();
            string userid = Convert.ToString(Session["userid"]);
            string hid = Convert.ToString(ViewState["hid"]);
            objClaimsBAL.ClaimsAssignedDoctor(DocId, fieldDoctor, remarks, userid, refno, hid);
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
                //Added by Karthick Hiding error log from user on 16/03/2016
                LblMsg.Text = Err_Text;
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
                            string smsmessage = "Field Doctor Visit Required for the Claim with REF ID: " + refno +
                                "\nPATIENT NAME: " + TextBox1.Text +
                            "\nHOSPITAL: " + LblHospital.Text +
                            "\nPAYER: " + Convert.ToString(Session["entityname"]) +
                            "\nPOWERED BY www.remedinet.com";
                            string smssender = " ePreAuth";
                            //Helper.SMSGen(mobile, smsmessage, smssender);
                            objSMSEmailFooterMsgBAL.SMSGen(mobile, smsmessage, smssender);

                        }

                        if (email.Length > 3)
                        {
                            string cc = "";
                            string subject = "Field doctor visit Required for the Claim with REF ID: " + refno;
                            string message = "Dear " + DdlFieldDoc.SelectedItem.Text + ",\n\t Field doctor visit Required for the Claim with REF ID :" + refno +
                             "\n\tPATIENT NAME: " + TextBox1.Text +
                             "\n\tHOSPITAL: " + LblHospital.Text +
                             "\n\tPAYER: " + Convert.ToString(Session["entityname"]) +
                             "\n\tREMARKS: " + TxtFieldRemarks.Text.Trim() +
                             "\n\n\n-------------------------------------------------------------------------------------------------------------------------------------------------------------------\n" +
                             "POWERED BY  www.remedinet.com .\n\n\n" +
                             "DISCLAIMER: The information in this message is confidential and may be legally privileged. It is intended solely for the addressee. Access to this message by anyone else is unauthorized. If you are not the intended recipient, any disclosure, copying, or distribution of the message, or any action or omission taken by you in reliance on it, is prohibited and may be unlawful. Please immediately contact the sender if you have received this message in error. The organization is not responsible for any damage caused by a virus or alteration of the e-mail by a third  party or otherwise .The contents of this message may not necessarily represent the views or policies of Remedinet Technologies Private Limited. Thank you: Remedinet Technologies Private Limited.";

                            objHelperBAL.EmailGenerator(email, cc, subject, message);
                        }
                    }

                }
                finally
                {
                    objClaimsBAL = null;
                    objHelperBAL = null;
                    objSMSEmailFooterMsgBAL = null;
                    if (emailsend)
                    {
                        Session["msg"] = "Request for Field Visit report for the Claim with refno:" + refno + " has been Assigned to " + DdlFieldDoc.SelectedItem.Text;
                        Response.Redirect("~/PPN/TPA/UI/TPAClaimInbox.aspx");
                    }
                }

            }
        }
    }

    protected void LBFieldReport_Click(object sender, EventArgs e)
    {
        try
        {
            string filename = Convert.ToString(ViewState["FIELD_REPORT"]);
            Download_Click(filename);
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

    protected void BtnUnlock_Click(object sender, EventArgs e)
    {
        try
        {
            string userrole = Convert.ToString(Session["userRole"]);
            refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
            string cachkey = "CLAIM" + refno + userrole;
            Cache.Remove(cachkey);
            Session["msg"] = "Claim for Ref No: " + refno + " has been Unlocked.";
            Response.Redirect("~/PPN/TPA/UI/TPAClaimInbox.aspx");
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
            if (Request.QueryString["refno"] != null)
            {
                refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
                //string path = Server.MapPath("../PPN/TPA/UI/CaseWithHeldHistory.aspx");
                //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.open('../PPN/TPA/UI/CaseWithHeldHistory.aspx?REFNO=" + refno + "'); ", true);
                string pagurl = QueryStringModule.Encrypt("../PPN/TPA/UI/CaseWithHeldHistory.aspx?REFNO=" + refno);
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.open('" + pagurl + "'); ", true);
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
            DownloadPreauth_Click(filename);
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("lnkCommteAppFile_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("lnkCommteAppFile_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }
    #endregion EVENT METHODS

    #region PRIVATE METHOS

    private void DownloadPreauth_Click(string filename)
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
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('This file does not exist.');", true);
        }
    }
    private void CustomizeLabelHeader(string TPACodeY)
    {
        objHelperBAL = new HelperBAL();

        try
        {
            if (objHelperBAL.GetYeshswiniTPACode(TPACodeY))
            {
                lblemployer.Text = "Cooperative Society Name";

                // LblEmployee.Text = "Main Member Name";
                lblcardholder.Text = "Main Member Name";
                LblcardHolder1.Text = "Main Member Name";
                TR_Diff1.Visible = false;
                Lblempid.Visible = false;
                TR_PolicyProduct.Visible = false;

                TR_copayment1.Visible = false;
                TR_copayment2.Visible = false;
                //TR_Surgery_MiscCharges.Visible = false;
                LblTPAIdH.Visible = false;
                TextBox2.Visible = false;
                HLFindIdData.Visible = false;
            }
        }
        finally
        {
            objHelperBAL = null;
        }

    }

    public void displayEmergencyData()
    {
        string refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
        DataTable dt = objPreAuthBAL.GetEmergencyData(refno);

        lblRefId.Text = refno;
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
        TpaClaimInfoBO objTpaClaimInfoBO = null;
        objClaimsBAL = new ClaimsBAL();
        objHelperBAL = new HelperBAL();
        objEnablePayerValidatorRoleBAL = new EnablePayerValidatorRoleBAL();
        objPolicyBAL = new PolicyBAL();
        DataTable commonviewdt = null;
        DataTable TPAhistoryDataTable = null;
        DataTable cghsdt = null;
        DataTable getdt = null;

        refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
        try
        {
            commonviewdt = new DataTable();
            TPAhistoryDataTable = new DataTable();
            cghsdt = new DataTable();
            getdt = new DataTable();

            string entitycode = Convert.ToString(Session["entitycode"]);
            string userid = Session["userid"].ToString();
            string userrole = Convert.ToString(Session["userRole"]);

            commonviewdt = objClaimsBAL.GetCommonView(entitycode, refno);

            if (commonviewdt.Rows.Count > 0)
            {
                // Karthick changed on flagging start 15-04-2014
                DataSet preauthDatas = null;
                DataTable patDts = null;
                objPreAuthBAL = new PreAuthBAL();
                string intmsg_lastpostedby = "";
                string intmsg_status = "";
                string hids = "";
                string patient_name = "";
                string userID = "";
                //Check Payer Platform Enabled
                string cachekey = "PISEnable_" + entitycode;
                if (Cache[cachekey] == null)
                {
                    objEnablePayerValidatorRoleBAL.isPayerPlatformEnable(entitycode);
                }
                bool isPISEnable = (bool)Cache[cachekey];
                preauthDatas = new DataSet();
                preauthDatas = objPreAuthBAL.GetPreAuthData(refno, entitycode, isPISEnable.ToString());
                patDts = preauthDatas.Tables[0];
                if (patDts.Rows.Count > 0)
                {
                    DataRow drpatientinfos = patDts.Rows[0];
                    // Internal Message Box Image  
                    intmsg_lastpostedby = drpatientinfos["INT_MSG_LASTPOSTEDBY"].ToString();
                    intmsg_status = drpatientinfos["INT_MSG_STATUS"].ToString();
                    hids = drpatientinfos["HIST_TABLE_SIZE"].ToString();
                    patient_name = drpatientinfos["pr_name"].ToString();
                    userID = Convert.ToString(Session["userid"]);
                    //lblhighendrefid.Text = drpatientinfos["HIGHEND_REFNO"].ToString();

                    //Added By Pmjay - 16/11/2020
                    lblDateOfBirth.Text = drpatientinfos["date_of_birth1"].ToString();
                    LblVillage.Text = drpatientinfos["VILLAGE"].ToString();
                    LblDistrict.Text = drpatientinfos["DISTRICT"].ToString();
                    LblCity.Text = drpatientinfos["CITY"].ToString();
                    LblPostalCode.Text = drpatientinfos["POSTCODE"].ToString();

                    //Payer sum 100000
                    chkFirstSubmitTime_APVR.Visible = false;
                    chkFirstSubmitTime_CMO.Visible = false;
                    chkFirstSubmitTime_CH.Visible = false;
                    chkFirstSubmitTime_APVR.Enabled = false;
                    chkFirstSubmitTime_CMO.Enabled = false;
                    chkFirstSubmitTime_CH.Enabled = false;
                    if (drpatientinfos["FirstPreAuthSubmit1"] != DBNull.Value)
                    {
                        lblFirstSubmitTime.Text = drpatientinfos["FirstPreAuthSubmit1"].ToString();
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

                            if (userrole.ToLower().Equals("approver") || userrole.ToLower().Equals("cmo") || userrole.ToLower().Contains("claims head"))
                                chkFirstSubmitTime_APVR.Enabled = true;
                            else
                                chkFirstSubmitTime_APVR.Enabled = false;

                            chkFirstSubmitTime_CMO.Enabled = false;
                            chkFirstSubmitTime_CH.Enabled = false;

                            if (userrole.ToLower().Equals("validator"))
                            {
                                chkFirstSubmitTime_APVR.Visible = false;
                                chkFirstSubmitTime_CMO.Visible = false;
                                chkFirstSubmitTime_CH.Visible = false;
                            }
                            else
                            {
                                chkFirstSubmitTime_APVR.Visible = true;
                                chkFirstSubmitTime_CMO.Visible = true;
                                chkFirstSubmitTime_CH.Visible = true;
                            }
                        }
                    }
                }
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
                a_intMessages.HRef = QueryStringModule.Encrypt("~/CGHS/TPAInternalMail.aspx?refno=" + refno + "&hid=" + hids + "&type=CLAIMS");
                intmsg_lastpostedby = null;
                intmsg_status = null;
                if (userrole.Trim().Equals("Viewer")) // Karthick changed on flagging 15-04-2014
                {
                    a_intMessages.Visible = false; // Karthick changed on flagging 15-04-2014
                    ImgInternalmsg.Visible = false;
                }
                // Karthick changed on flagging end 15-04-2014 


                //Fill sattus
                //drpatientinfo;
                DataRow drpatientinfo = commonviewdt.Rows[0];
                bool isProcessed = false;
                //System.Web.UI.WebControls.ListItem[] Tpastatus = Helper.GetTpastatus();
                System.Web.UI.WebControls.ListItem[] Tpastatus = objHelperBAL.GetTpastatus();
                string statusString = drpatientinfo["CLAIMSTATUS"].ToString();
                if ((statusString == "SUBMITTED") || (statusString == "INFO SUBMITTED") || (statusString == "RECONSIDER") || (statusString == "PRE-VALIDATED") || (statusString == "WAIT FOR PAYER APPROVAL"))
                {
                    if (userrole.ToLower().Contains("senior"))
                    {
                        foreach (System.Web.UI.WebControls.ListItem item in Tpastatus)
                        {
                            if ((item.Value.Equals("1")) || (item.Value.Equals("12")))
                            {
                                ddlstatus.Items.Add(item);
                            }
                        }
                    }
                    else
                    {
                        foreach (System.Web.UI.WebControls.ListItem item in Tpastatus)
                        {
                            //if ((item.Value.Equals("1")) || (item.Value.Equals("2")) || (item.Value.Equals("3")) || (item.Value.Equals("13")))
                            if ((item.Value.Equals("1")) || (item.Value.Equals("2")) || (item.Value.Equals("3")))
                            {
                                ddlstatus.Items.Add(item);
                            }

                        }
                    }
                }
                else
                {
                    isProcessed = true;
                }
                if (isProcessed)
                {
                    ddlstatus.Visible = false;
                    LblStatus.Visible = true;
                    LblStatus.Text = statusString;
                    BtnSubmit.Visible = false;
                }
                else
                {
                    ddlstatus.Items.Insert(0, "Select Status");
                    if (statusString == "WAIT FOR PAYER APPROVAL")
                    {
                        txtaremarks.Value = "Validator Response: WAIT FOR PAYER APPROVAL and Remarks: " + drpatientinfo["CLAIM_REMARKS"].ToString();
                        llblappname.Text = drpatientinfo["CLAIMAPPROVER"].ToString();
                    }
                }

                string tpaid = drpatientinfo["pr_tpaid"].ToString();
                string cardno = drpatientinfo["pr_polno"].ToString();

                //Added for pmjay
                ViewState["TPACODE"] = drpatientinfo["TPACODE"].ToString();
                ViewState["treatingDoctorRegNo"] = drpatientinfo["PATIENTID"].ToString();
                ViewState["treatingDoctorName"] = drpatientinfo["TREATDOCTOR"].ToString();
                ViewState["treatingDoctorQualification"] = drpatientinfo["TREATDOCTOR_DESIGN"].ToString();

                lblage.Text = drpatientinfo["pr_age"].ToString();
                lblsex.Text = drpatientinfo["pr_sex"].ToString();
                lbladdr.Text = drpatientinfo["pr_add"].ToString();
                lblmobile.Text = drpatientinfo["PR_MOBILE"].ToString();
                hidTotalClaimAmount.Value = drpatientinfo["CLAIMAPPAMOUNT"].ToString();

                LblHospcode.Text = drpatientinfo["HOSPCODE"].ToString();
                //status Filled    
                TextBox1.Text = drpatientinfo["PR_Name"].ToString();
                TextBox2.Text = tpaid;
                TextBox3.Text = drpatientinfo["EMPLOYEENAME"].ToString();
                TextBox4.Text = cardno;
                TextBox5.Text = drpatientinfo["IP_OPNO"].ToString();
                LblHospital.Text = drpatientinfo["HOSPNAME"].ToString();
                //Added by Karthick Aadhar Card No on 19/01/2015
                //LblAadharCardNo.Text = drpatientinfo["AADHAR_CARD_NO"].ToString();
                TextBox7.Text = drpatientinfo["pr_corp"].ToString();
                TextBox8.Text = drpatientinfo["pr_corpid"].ToString();
                lblempname.Text = drpatientinfo["employeename"].ToString();
                string hospcode = drpatientinfo["HOSPCODE"].ToString();
                lblpoltype.Text = drpatientinfo["pr_poltype"].ToString();
                Label9.Text = drpatientinfo["AUTHRIZATIONNO"].ToString();
                lblpreauth.Text = drpatientinfo["preauthstatus"].ToString();
                double preauthamt = 0;
                if (double.TryParse(drpatientinfo["TOTALAPPAMOUNT"].ToString(), out preauthamt))
                {
                    lblpreauthamt.Text = Convert.ToString(preauthamt.ToString());
                }
                else
                {
                    lblpreauthamt.Text = drpatientinfo["TOTALAPPAMOUNT"].ToString();
                }
                lbladmittime.Text = drpatientinfo["ADATE"].ToString();
                lnkCommteAppFile.Text = drpatientinfo["CommiteAppFile"].ToString();
                if (lnkCommteAppFile.Text.Length > 3)
                {
                    TR_CommteAppFile.Visible = true;
                    hidCommteAppFile.Value = "0";
                }

                //Added by Nithya on 24/11/2014 - enrolment type
                if (!String.IsNullOrEmpty(drpatientinfo["EnrolmentType"].ToString()))
                {
                    lblEnrolmentTypeDesc.Text = Convert.ToString(drpatientinfo["EnrolementTypeDescDisp"]).Trim();
                    hidEnrolmentType.Value = Convert.ToString(drpatientinfo["EnrolmentType"]).Trim();
                }
                else
                {
                    lblEnrolmentTypeDesc.Text = "None";
                    hidEnrolmentType.Value = "0";
                }
                //Added by Nithya on 10/01/2018 - Aadhaar Seeding
                lblAadhaarSeeding.Text = drpatientinfo["AADHAARSEEDING"].ToString() == "Y" ? "Yes" : "No";
                hidAadhaarSeeding.Value = Convert.ToString(drpatientinfo["AADHAARSEEDING"]).Trim();

                LblPayerZone.Text = drpatientinfo["TPAZONE"].ToString();
                //string cachekey = "PISEnable_" + entitycode;
                cachekey = "PISEnable_" + entitycode; // Karthick changed on flagging 15-04-2014
                if (Cache[cachekey] == null)
                {
                    objEnablePayerValidatorRoleBAL.isPayerPlatformEnable(entitycode);
                }
                //bool isPISEnable = (bool)Cache[cachekey];
                isPISEnable = (bool)Cache[cachekey]; // Karthick changed on flagging 15-04-2014
                if (isPISEnable)
                {
                    LBLauthNo.Text = refno;
                    LBLauthNo.Enabled = false;
                    GridCardDatafill();
                    TR_BalanceSumAssured.Visible = true;
                    TR_BalanceSumAssured1.Visible = true;
                    objMemberBAL = new MemberBAL();
                    string submission_time = drpatientinfo["SUBMISSIONTIME"].ToString();

                    string[] Balance_SumAssured = objMemberBAL.CalculateSumAssured(cardno, tpaid, entitycode, submission_time);

                    LblMember_PolicyValid.Text = Balance_SumAssured[0];

                    double preauthAmount = 0;
                    double balanceAmount = 0;
                    if (double.TryParse(drpatientinfo["TOTALAPPAMOUNT"].ToString(), out preauthAmount))
                    { }

                    if (double.TryParse(Balance_SumAssured[3], out balanceAmount))
                    { }

                    lblRemAmt.Text = Convert.ToString(balanceAmount + " + " + preauthAmount);
                    TxtHidRemAmt.Value = Convert.ToString(balanceAmount + preauthAmount);
                    LblPreAuthCount.Text = Balance_SumAssured[4];
                    LblClaim.Text = Balance_SumAssured[5];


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
                            HLFindIdData.NavigateUrl = QueryStringModule.Encrypt("~/Payer/PayerMemberInfo.aspx?memberid=" + tpaid + "&sid=000&POLICYNO=" + cardno);
                        }
                    }
                }
                else
                {
                    LBFindCardData.Visible = false;
                    HLFindIdData.Visible = false;
                }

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
                    a_ViewClaims.HRef = QueryStringModule.Encrypt("~/Payer/PayerMemberPreauthClaimData.aspx?cardno=" + cardno + "&membid=" + tpaid);
                }


                string cghsdisp = drpatientinfo["DISP_CLINICS"].ToString();


                TPAhistoryDataTable = objClaimsBAL.GetClaimHistoryData(refno);
                HistoryGridView.DataSource = TPAhistoryDataTable;
                HistoryGridView.DataBind();



                objTpaClaimInfoBO = new TpaClaimInfoBO();
                objTpaClaimInfoBO = objClaimsBAL.GetTpaClaimDetails(refno);

                //chkFirstSubmitTime_APVR.Enabled = userrole.ToLower().Equals("approver") ? true : false;
                //chkFirstSubmitTime_CMO.Enabled = userrole.ToLower().Equals("cmo") ? true : false; ;
                //chkFirstSubmitTime_CH.Enabled = userrole.Contains("Claims Head") ? true : false;
                chkFirstSubmitTime_APVR.Checked = objTpaClaimInfoBO.Verify_FirstPreAuthSubmit_APVR.ToString().Equals("Y") ? true : false;
                chkFirstSubmitTime_CMO.Checked = objTpaClaimInfoBO.Verify_FirstPreAuthSubmit_CMO.ToString().Equals("Y") ? true : false;
                chkFirstSubmitTime_CH.Checked = objTpaClaimInfoBO.Verify_FirstPreAuthSubmit_CH.ToString().Equals("Y") ? true : false;

                FODateTB.Text = objTpaClaimInfoBO.FO_DATE;
                TextBox9.Text = objTpaClaimInfoBO.PATIENTSTATUS;

                string principal_diag = objTpaClaimInfoBO.PR_DIAGNOSIS;
                string differ_diag = objTpaClaimInfoBO.OTHER_DIAGNOSIS;

                TextBox13.Text = objTpaClaimInfoBO.PROCEDURECODE;
                TextBox15.Text = objTpaClaimInfoBO.PROCEDUREDESC;
                TextBox14.Text = Convert.ToString(objTpaClaimInfoBO.PR_PAIDAMOUNT);

                Label1.Text = objTpaClaimInfoBO.DISCHARGEDATE;
                lblFollowupDate.Text = objTpaClaimInfoBO.FOLLOWUPDATE;
                lblTreatmentType.Text = objTpaClaimInfoBO.TREATMENT_TYPE;
                lblSurgeryDate.Text = objTpaClaimInfoBO.SURGERYDATE;

                //This code Checking for validator Role Enable
                if ((entitycode.Contains("CGHS")) || (entitycode.Contains("ECHS")))
                {
                    HyperLinkRefId.Text = "Referral/Intimation Information";
                    if (entitycode.Contains("CGHS"))
                    {
                        LblPayerDispensary.Text = "CGHS Dispensary";
                    }
                    else if (entitycode.Contains("ECHS"))
                    {
                        LblPayerDispensary.Text = "ECHS Polyclinics";
                    }
                    lblemployer.Text = "Office in which Employed";
                    lblcardholder.Text = "Card Holder";
                    lblcardno.Text = "Card No.";
                    lblcardtype.Text = "Card Type";
                    LblcardHolder1.Text = "Card Holder";



                    aValidation.Visible = true;
                    if (Cache["AllCGHSData"] == null)
                    {
                        //Helper.GetCGHSECHSData();
                        objHelperBAL.GetCGHSECHSData();
                    }
                    cghsdt = (DataTable)Cache["AllCGHSData"];
                    foreach (DataRow row in cghsdt.Rows)
                    {
                        if (row["CGHSCODE"].ToString().Equals(cghsdisp))
                        {
                            Lblcghsdisp1.Text = row["ZONE"].ToString();
                            break;
                        }
                    }
                }
                else
                {
                    lblemployer.Text = "Employer";
                    lblcardholder.Text = "Employee/Main Member Name";
                    lblcardno.Text = "Policy No./Family Card No.";
                    lblcardtype.Text = "Policy Type";
                    LblcardHolder1.Text = "Policy Holder";
                }

                objEnablePayerValidatorRoleBAL = new EnablePayerValidatorRoleBAL();
                cachekey = "VRoleEnable_" + entitycode;
                if (Cache[cachekey] == null)
                {
                    //PowerUser.isvroleEnable_Entity(entitycode);
                    objEnablePayerValidatorRoleBAL.isvroleEnable_Entity(entitycode);
                }
                bool isvalREnable = (bool)Cache[cachekey];

                string hid = drpatientinfo["CLAIM_HIST_TABLE_SZ"].ToString();
                ViewState["hid"] = hid;
                // Code to be generalized on the basis of Enable payer Validated role
                if (isvalREnable)
                {
                    TR_CGHS_ECHS.Visible = true;
                    ViewState["isvalidexist"] = "no";

                    aValidation.HRef = QueryStringModule.Encrypt("~/CGHS/ClaimAudit.aspx?refno=" + refno + "&hid=" + hid);


                    string[] ClaimValid = new string[3];
                    ClaimValid = objClaimsBAL.GetClaimValidation(refno, hid);

                    if (ClaimValid != null)
                    {
                        userrole = Convert.ToString(Session["userRole"]);

                        ViewState["isvalidexist"] = "yes";

                        if (ClaimValid[1].ToString().Length > 5)
                        {
                            LblValidatorTime.Text = "Validated By " + ClaimValid[0].ToString() + " On Time: " + ClaimValid[1].ToString();
                        }
                        else
                        {
                            BtnSubmit.Visible = false;
                            txtaremarks.Disabled = true;
                            chkDischargeConfirm.Enabled = false;
                            ddlstatus.Enabled = false;
                        }
                        if (ClaimValid[2].ToString().Length > 5)
                        {
                            TxtValidation.Text = ClaimValid[2].ToString();
                            BtnClaimRem.Visible = false;
                            TxtValidation.ReadOnly = true;
                        }

                    }
                    else
                    {
                        BtnSubmit.Visible = false;
                        txtaremarks.Disabled = true;
                        chkDischargeConfirm.Enabled = false;
                        ddlstatus.Enabled = false;
                    }
                }
                else
                {
                    BtnClaimRem.Visible = false;
                }

                //extended claims  

                HtmlTableRow[] trow = new HtmlTableRow[] { TR1, TR2, TR3, TR4, TR5, TR6, TR7, TR8, TR9, TR10, TR11, TR12, TR13, TR14, TR15, TR16, TR17, TR18, TR19, TR20, TR21, TR22, TR23, TR24, TR25, TR26, TR27, TR28, TR29, TR30, TR31, TR32, TR33, TR34, TR35, TR36, TR37, TR38, TR39, TR40, TR41, TR42, TR43, TR44, TR45, TR46, TR47, TR48, TR49, TR50, TR51, TR52, TR53, TR54, TR55, TR56, TR57, TR58, TR59, TR60, TR61, TR62, TR63, TR64, TR65, TR66, TR67, TR68, TR69, TR70, TR71 };
                Label[] Details = new Label[] { Details1, Details2, Details3, Details4, Details5, Details6, Details7, Details8, Details9, Details10, Details11, Details12, Details13, Details14, Details15, Details16, Details17, Details18, Details19, Details20, Details21, Details22, Details23, Details24, Details25, Details26, Details27, Details28, Details29, Details30, Details31, Details32, Details33, Details34, Details35, Details36, Details37, Details38, Details39, Details40, Details41, Details42, Details43, Details44, Details45, Details46, Details47, Details48, Details49, Details50, Details51, Details52, Details53, Details54, Details55, Details56, Details57, Details58, Details59, Details60, Details61, Details62, Details63, Details64, Details65, Details66, Details67, Details68, Details69, Details70, Details71 };
                Label[] BillAmnt = new Label[] { BillAmnt1, BillAmnt2, BillAmnt3, BillAmnt4, BillAmnt5, BillAmnt6, BillAmnt7, BillAmnt8, BillAmnt9, BillAmnt10, BillAmnt11, BillAmnt12, BillAmnt13, BillAmnt14, BillAmnt15, BillAmnt16, BillAmnt17, BillAmnt18, BillAmnt19, BillAmnt20, BillAmnt21, BillAmnt22, BillAmnt23, BillAmnt24, BillAmnt25, BillAmnt26, BillAmnt27, BillAmnt28, BillAmnt29, BillAmnt30, BillAmnt31, BillAmnt32, BillAmnt33, BillAmnt34, BillAmnt35, BillAmnt36, BillAmnt37, BillAmnt38, BillAmnt39, BillAmnt40, BillAmnt41, BillAmnt42, BillAmnt43, BillAmnt44, BillAmnt45, BillAmnt46, BillAmnt47, BillAmnt48, BillAmnt49, BillAmnt50, BillAmnt51, BillAmnt52, BillAmnt53, BillAmnt54, BillAmnt55, BillAmnt56, BillAmnt57, BillAmnt58, BillAmnt59, BillAmnt60, BillAmnt61, BillAmnt62, BillAmnt63, BillAmnt64, BillAmnt65, BillAmnt66, BillAmnt67, BillAmnt68, BillAmnt69, BillAmnt70, BillAmnt71 };
                Label[] iSPackage = new Label[] { Rbl1, Rbl2, Rbl3, Rbl4, Rbl5, Rbl6, Rbl7, Rbl8, Rbl9, Rbl10, Rbl11, Rbl12, Rbl13, Rbl14, Rbl15, Rbl16, Rbl17, Rbl18, Rbl19, Rbl20, Rbl21, Rbl22, Rbl23, Rbl24, Rbl25, Rbl26, Rbl27, Rbl28, Rbl29, Rbl30, Rbl31, Rbl32, Rbl33, Rbl34, Rbl35, Rbl36, Rbl37, Rbl38, Rbl39, Rbl40, Rbl41, Rbl42, Rbl43, Rbl44, Rbl45, Rbl46, Rbl47, Rbl48, Rbl49, Rbl50, Rbl51, Rbl52, Rbl53, Rbl54, Rbl55, Rbl56, Rbl57, Rbl58, Rbl59, Rbl60, Rbl61, Rbl62, Rbl63, Rbl64, Rbl65, Rbl66, Rbl67, Rbl68, Rbl69, Rbl70, Rbl71 };
                Label[] BillTot = new Label[] { Label2, Label3, Label4, Label5, Label6, Label7, Label8 };
                HtmlTableRow[] totrow = new HtmlTableRow[] { TRow2, TRow3, TRow4, TRow5, TRow6, TRow7, TRow8 };
                HtmlTableRow[] headerrow = new HtmlTableRow[] { header1, header2, header3, header4, header5, header6, header7 };
                double[] sum = new double[7];

                getdt = objClaimsBAL.GetExtendedClaims_RTA(refno);
                DataRow odr = null;
                if (getdt.Rows.Count > 0)
                {
                    odr = getdt.Rows[0];
                    Add1.Text = Convert.ToString(odr["ADDITIONAL1_DESC"]);
                    Add2.Text = Convert.ToString(odr["ADDITIONAL2_DESC"]);
                    Add3.Text = Convert.ToString(odr["ADDITIONAL3_DESC"]);
                    Add4.Text = Convert.ToString(odr["ADDITIONAL4_DESC"]);
                    Add5.Text = Convert.ToString(odr["ADDITIONAL5_DESC"]);

                    TextBox163.Text = Convert.ToString(odr["BILLTOT"]);
                    TextBox12.Text = Convert.ToString(odr["Finaldiag"]);
                    TextBox165.Text = Convert.ToString(odr["pkgname_code"]);
                    TxtBox166.Text = Convert.ToString(odr["provider_remrks"]);
                    TextBox164.Text = Convert.ToString(odr["TOTALPKG"]);

                    principal_diag += Convert.ToString(odr["PRINCIPAL_DIAG"]);
                    differ_diag += Convert.ToString(odr["DIFFERENTIAL_DIAG"]);

                    TextBox10.Text = principal_diag;
                    TextBox11.Text = differ_diag;

                    //Added by Nithya on 25/3/2014 - Implants Used
                    lblImplantsOption.Text = string.Empty;
                    lblNoOfStendUsed.Text = string.Empty;
                    lblImplantsType.Text = string.Empty;
                    lblImplantsName.Text = string.Empty;
                    lblImplantsBarCodeNo.Text = string.Empty;
                    lblImplantsExpiryDate.Text = string.Empty;
                    lblImplantsBarCodeNo.Text = string.Empty;
                    lblImplantsType2.Text = string.Empty;
                    lblImplantsName2.Text = string.Empty;
                    lblImplantsBarCodeNo2.Text = string.Empty;
                    lblImplantsExpiryDate2.Text = string.Empty;
                    lblImplantsBarCodeNo2.Text = string.Empty;
                    lblImplantsType3.Text = string.Empty;
                    lblImplantsName3.Text = string.Empty;
                    lblImplantsBarCodeNo3.Text = string.Empty;
                    lblImplantsExpiryDate3.Text = string.Empty;
                    lblImplantsBarCodeNo3.Text = string.Empty;
                    lblImplantsType4.Text = string.Empty;
                    lblImplantsName4.Text = string.Empty;
                    lblImplantsBarCodeNo4.Text = string.Empty;
                    lblImplantsExpiryDate4.Text = string.Empty;
                    lblImplantsBarCodeNo4.Text = string.Empty;

                    tr_Implants.Visible = false;
                    lblImplantsOption_hdr.Visible = false;
                    lblImplantsOption.Visible = false;
                    lblNoOfStendUsed_hdr.Visible = false;
                    lblNoOfStendUsed.Visible = false;
                    tr_implants_hdr.Visible = false;
                    tr_implants1.Visible = false;
                    tr_implants2.Visible = false;
                    tr_implants3.Visible = false;
                    tr_implants4.Visible = false;
                    tr_implants5.Visible = false;


                    if (odr["IMPLANTSUSED"].ToString() == "Y")
                    {
                        lblImplantsUsed.Text = "Yes";
                        tr_Implants.Visible = true;
                        lblImplantsOption_hdr.Visible = true;
                        lblImplantsOption.Visible = true;

                        lblImplantsOption.Text = Convert.ToString(odr["IMPLANTSOPTION"]);
                        lblNoOfStendUsed.Text = Convert.ToString(odr["IMPLANTSCOUNT"]);

                        lblImplantsType.Text = Convert.ToString(odr["IMPLANTSTYPE"]);
                        lblImplantsName.Text = Convert.ToString(odr["IMPLANTSNAME"]);
                        lblImplantsBarCodeNo.Text = Convert.ToString(odr["IMPLANTSBARCODE"]);
                        lblImplantsExpiryDate.Text = odr["IMPLANTSEXPIRYDATE"].ToString().Length > 10 ? Convert.ToDateTime(odr["IMPLANTSEXPIRYDATE"]).ToString("dd/MM/yyyy") : string.Empty;
                        lnkUploadFileImplants.Text = Convert.ToString(odr["IMPLANTSBARCODEFILE"]);

                        lblImplantsType2.Text = Convert.ToString(odr["IMPLANTSTYPE2"]);
                        lblImplantsName2.Text = Convert.ToString(odr["IMPLANTSNAME2"]);
                        lblImplantsBarCodeNo2.Text = Convert.ToString(odr["IMPLANTSBARCODE2"]);
                        lblImplantsExpiryDate2.Text = odr["IMPLANTSEXPIRYDATE2"].ToString().Length > 10 ? Convert.ToDateTime(odr["IMPLANTSEXPIRYDATE2"]).ToString("dd/MM/yyyy") : string.Empty;
                        lnkUploadFileImplants2.Text = Convert.ToString(odr["IMPLANTSBARCODEFILE2"]);

                        lblImplantsType3.Text = Convert.ToString(odr["IMPLANTSTYPE3"]);
                        lblImplantsName3.Text = Convert.ToString(odr["IMPLANTSNAME3"]);
                        lblImplantsBarCodeNo3.Text = Convert.ToString(odr["IMPLANTSBARCODE3"]);
                        lblImplantsExpiryDate3.Text = odr["IMPLANTSEXPIRYDATE3"].ToString().Length > 10 ? Convert.ToDateTime(odr["IMPLANTSEXPIRYDATE3"]).ToString("dd/MM/yyyy") : string.Empty;
                        lnkUploadFileImplants3.Text = Convert.ToString(odr["IMPLANTSBARCODEFILE3"]);

                        lblImplantsType4.Text = Convert.ToString(odr["IMPLANTSTYPE4"]);
                        lblImplantsName4.Text = Convert.ToString(odr["IMPLANTSNAME4"]);
                        lblImplantsBarCodeNo4.Text = Convert.ToString(odr["IMPLANTSBARCODE4"]);
                        lblImplantsExpiryDate4.Text = odr["IMPLANTSEXPIRYDATE4"].ToString().Length > 10 ? Convert.ToDateTime(odr["IMPLANTSEXPIRYDATE4"]).ToString("dd/MM/yyyy") : string.Empty;
                        lnkUploadFileImplants4.Text = Convert.ToString(odr["IMPLANTSBARCODEFILE4"]);

                        lblImplantsType5.Text = Convert.ToString(odr["IMPLANTSTYPE5"]);
                        lblImplantsName5.Text = Convert.ToString(odr["IMPLANTSNAME5"]);
                        lblImplantsBarCodeNo5.Text = Convert.ToString(odr["IMPLANTSBARCODE5"]);
                        lblImplantsExpiryDate5.Text = odr["IMPLANTSEXPIRYDATE5"].ToString().Length > 10 ? Convert.ToDateTime(odr["IMPLANTSEXPIRYDATE5"]).ToString("dd/MM/yyyy") : string.Empty;
                        lnkUploadFileImplants5.Text = Convert.ToString(odr["IMPLANTSBARCODEFILE5"]);

                        if (odr["IMPLANTSOPTION"].ToString().ToLower() == "stent")
                        {
                            lblNoOfStendUsed_hdr.Visible = true;
                            lblNoOfStendUsed.Visible = true;

                            if (odr["IMPLANTSCOUNT"].ToString() == "1" || odr["IMPLANTSCOUNT"].ToString() == "2" || odr["IMPLANTSCOUNT"].ToString() == "3" || odr["IMPLANTSCOUNT"].ToString() == "4" || odr["IMPLANTSCOUNT"].ToString() == "5")
                            {
                                tr_implants_hdr.Visible = true;
                                tr_implants1.Visible = true;
                            }
                            if (odr["IMPLANTSCOUNT"].ToString() == "2" || odr["IMPLANTSCOUNT"].ToString() == "3" || odr["IMPLANTSCOUNT"].ToString() == "4" || odr["IMPLANTSCOUNT"].ToString() == "5")
                            {
                                tr_implants2.Visible = true;
                            }
                            if (odr["IMPLANTSCOUNT"].ToString() == "3" || odr["IMPLANTSCOUNT"].ToString() == "4" || odr["IMPLANTSCOUNT"].ToString() == "5")
                            {
                                tr_implants3.Visible = true;
                            }
                            if (odr["IMPLANTSCOUNT"].ToString() == "4" || odr["IMPLANTSCOUNT"].ToString() == "5")
                            {
                                tr_implants4.Visible = true;
                            }
                            if (odr["IMPLANTSCOUNT"].ToString() == "5")
                            {
                                tr_implants5.Visible = true;
                            }
                        }
                        else if (odr["IMPLANTSOPTION"].ToString().ToLower() == "other implant")
                        {
                            lblNoOfStendUsed_hdr.Visible = false;
                            lblNoOfStendUsed.Visible = false;
                            tr_implants_hdr.Visible = true;
                            tr_implants1.Visible = true;
                            tr_implants2.Visible = true;
                            tr_implants3.Visible = true;
                            tr_implants4.Visible = true;
                            tr_implants5.Visible = true;
                        }
                    }
                    else if (odr["IMPLANTSUSED"].ToString() == "N")
                    {
                        lblImplantsUsed.Text = "No";
                    }
                    else
                    {
                        lblImplantsUsed.Text = "";
                    }
                    //END


                    double result;
                    for (int i = 0; i < 71; i++)
                    {
                        Details[i].Text = Convert.ToString(odr[3 * i]);
                        BillAmnt[i].Text = Convert.ToString(odr[(3 * i) + 1]);
                        if (Convert.ToString(odr[(3 * i) + 2]) == "Y")
                        {
                            iSPackage[i].Text = "Yes";
                        }
                        if (Convert.ToString(odr[(3 * i) + 2]) == "N")
                        {
                            iSPackage[i].Text = "No";
                        }


                        if (i >= 0 && i < 6)
                        {
                            if (double.TryParse(BillAmnt[i].Text.Trim(), out result))
                            {
                                if (BillAmnt[i].Text.Length > 0)
                                {
                                    sum[0] += Convert.ToDouble(BillAmnt[i].Text);

                                }
                            }
                        }
                        if (i >= 6 && i < 15)
                        {
                            if (double.TryParse(BillAmnt[i].Text.Trim(), out result))
                            {
                                if (BillAmnt[i].Text.Length > 0)
                                {
                                    sum[1] += Convert.ToDouble(BillAmnt[i].Text);
                                }
                            }
                        }

                        if (i >= 15 && i < 25)
                        {
                            if (double.TryParse(BillAmnt[i].Text.Trim(), out result))
                            {
                                if (BillAmnt[i].Text.Length > 0)
                                {
                                    sum[2] += Convert.ToDouble(BillAmnt[i].Text);
                                }
                            }
                        }
                        if (i >= 25 && i < 34)
                        {
                            if (double.TryParse(BillAmnt[i].Text.Trim(), out result))
                            {
                                if (BillAmnt[i].Text.Length > 0)
                                {
                                    sum[3] += Convert.ToDouble(BillAmnt[i].Text);
                                }
                            }
                        }
                        if (i >= 34 && i < 39)
                        {
                            if (double.TryParse(BillAmnt[i].Text.Trim(), out result))
                            {
                                if (BillAmnt[i].Text.Length > 0)
                                {
                                    sum[4] += Convert.ToDouble(BillAmnt[i].Text);
                                }
                            }
                        }
                        if (i >= 39 && i < 66)
                        {
                            if (double.TryParse(BillAmnt[i].Text.Trim(), out result))
                            {
                                if (BillAmnt[i].Text.Length > 0)
                                {
                                    sum[5] += Convert.ToDouble(BillAmnt[i].Text);
                                }
                            }
                        }

                        if (i >= 66 && i < 71)
                        {
                            if (double.TryParse(BillAmnt[i].Text.Trim(), out result))
                            {
                                if (BillAmnt[i].Text.Length > 0)
                                {
                                    sum[6] += Convert.ToDouble(BillAmnt[i].Text);
                                }
                            }
                        }
                        if (BillAmnt[i].Text.Length > 0)
                        {
                            if (double.TryParse(BillAmnt[i].Text.Trim(), out result))
                            {
                                if (result < 1)
                                {
                                    trow[i].Visible = false;
                                }
                            }
                            else
                            {
                                trow[i].Visible = false;
                            }
                        }
                        else
                        {
                            trow[i].Visible = false;
                        }

                        //Non Payblem Disable
                        TextBox[] txtbox = new TextBox[] { TextBox166, TextBox167, TextBox168, TextBox169, TextBox170, TextBox171, TextBox172, TextBox173, TextBox174, TextBox175, TextBox176, TextBox177, TextBox178, TextBox179, TextBox180, TextBox181, TextBox182, TextBox183, TextBox184, TextBox185, TextBox186, TextBox187, TextBox188, TextBox189, TextBox190, TextBox191, TextBox192, TextBox193, TextBox194, TextBox195, TextBox196, TextBox197, TextBox198, TextBox199, TextBox200, TextBox201, TextBox202, TextBox203, TextBox204, TextBox205, TextBox206, TextBox207, TextBox208, TextBox209, TextBox210, TextBox211, TextBox212, TextBox213, TextBox214, TextBox215, TextBox216, TextBox217, TextBox218, TextBox219, TextBox220, TextBox221, TextBox222, TextBox223, TextBox224, TextBox225, TextBox226, TextBox227, TextBox228, TextBox229, TextBox230, TextBox231, TextBox232, TextBox233, TextBox234, TextBox235, TextBox236, TextBox237, TextBox238, TextBox239, TextBox240, TextBox241, TextBox242, TextBox243, TextBox244, TextBox245, TextBox246, TextBox247, TextBox248, TextBox249, TextBox250, TextBox251, TextBox252, TextBox253, TextBox254, TextBox255, TextBox256, TextBox257, TextBox258, TextBox259, TextBox260, TextBox261, TextBox262, TextBox263, TextBox264, TextBox265, TextBox266, TextBox267, TextBox268, TextBox269, TextBox270, TextBox271, TextBox272, TextBox273, TextBox274, TextBox275, TextBox276, TextBox277, TextBox278, TextBox279, TextBox280, TextBox281, TextBox282, TextBox283, TextBox284, TextBox285, TextBox286, TextBox287, TextBox288, TextBox289, TextBox290, TextBox291, TextBox292, TextBox293, TextBox294, TextBox295, TextBox296, TextBox297, TextBox298, TextBox299, TextBox300, TextBox301, TextBox302, TextBox303, TextBox304, TextBox305, TextBox306, TextBox307, TextBox308, TextBox309, TextBox310, TextBox311, TextBox312, TextBox313, TextBox314, TextBox315, TextBox316, TextBox317, TextBox318, TextBox319, TextBox320, TextBox321, TextBox322, TextBox323, TextBox324, TextBox325, TextBox326, TextBox327, TextBox328, TextBox329, TextBox330, TextBox331, TextBox332, TextBox333, TextBox334, TextBox335, TextBox336, TextBox337, TextBox338, TextBox339, TextBox340, TextBox341, TextBox342, TextBox343, TextBox344, TextBox345, TextBox346, TextBox347, TextBox348, TextBox349, TextBox350, TextBox351, TextBox352, TextBox353, TextBox354, TextBox355, TextBox356, TextBox357, TextBox358, TextBox359, TextBox360, TextBox361, TextBox362, TextBox363, TextBox364, TextBox365, TextBox366, TextBox367, TextBox368, TextBox369, TextBox370, TextBox371, TextBox372, TextBox373, TextBox374, TextBox375, TextBox376, TextBox377, TextBox378 };
                        txtbox[((3 * i) + 1)].Enabled = false;



                    }
                    double totclaimed = 0;
                    for (int i = 0; i < 7; i++)
                    {
                        totclaimed += sum[i];
                        BillTot[i].Text = Convert.ToString(sum[i]);
                        if (sum[i] == 0)
                        {
                            totrow[i].Visible = false;
                            headerrow[i].Visible = false;
                        }
                    }
                    TextBox379.Text = Convert.ToString(totclaimed);
                }
                else
                {
                    Detailedserv.Visible = false;
                    Servicemain.Visible = false;
                    for (int i = 0; i < 71; i++)
                    {
                        trow[i].Visible = false;

                        if (i < 7)
                        {
                            totrow[i].Visible = false;
                            headerrow[i].Visible = false;
                        }
                    }

                }

                TextBox10.Text = principal_diag;
                TextBox11.Text = differ_diag;


                AutoCompleteExtender1.ContextKey = "T|" + LblHospcode.Text;
                AutoCompleteExtender4.ContextKey = "T|" + LblHospcode.Text;
                AutoCompleteExtender10.ContextKey = "T|" + LblHospcode.Text;
                AutoCompleteExtender11.ContextKey = "T|" + LblHospcode.Text;
                AutoCompleteExtender12.ContextKey = "T|" + LblHospcode.Text;

                if (odr["pkgname_code"].ToString().Length > 2)
                {
                    LblPackage1.Text = odr["pkgname_code"].ToString() + " : " + odr["PACKAGE_RATE1"].ToString() + " : " + odr["PACKAGE_PRO_NOOFSTAY"].ToString() + " : " + odr["PACKAGE_PRO_SUB_TOTAL"].ToString();
                    hidPackage1.Value = odr["pkgname_code"].ToString().Trim();

                    ViewState["PACKAGE_PRO"] = odr["pkgname_code"].ToString();
                    ViewState["PACKAGE_RATE"] = odr["PACKAGE_RATE1"].ToString();

                    LblPackage1.Visible = false;
                    TxtPackage.Text = odr["pkgname_code"].ToString();
                    TxtSelrate.Text = odr["PACKAGE_RATE1"].ToString();
                    txtPackage_Count.Text = odr["PACKAGE_PRO_NOOFSTAY"].ToString();
                    lblPackage_SubTotal.Text = !String.IsNullOrEmpty(odr["PACKAGE_PRO_SUB_TOTAL"].ToString()) ? odr["PACKAGE_PRO_SUB_TOTAL"].ToString() : odr["PACKAGE_RATE1"].ToString();
                    hidPackage_NoofStay.Value = odr["PACKAGE_PRO_NOOFSTAY_FLAG"].ToString();
                }
                else
                {
                    TRPkgAvail1.Visible = false;
                }
                if (odr["PACKAGE_PROC2"].ToString().Length > 2)
                {
                    LblPackage2.Text = odr["PACKAGE_PROC2"].ToString() + " : " + odr["PACKAGE_RATE2"].ToString() + " : " + odr["PACKAGE_PROC2_NOOFSTAY"].ToString() + " : " + odr["PACKAGE_PROC2_SUB_TOTAL"].ToString();
                    hidPackage2.Value = odr["PACKAGE_PROC2"].ToString().Trim();

                    ViewState["PACKAGE_PROC2"] = odr["PACKAGE_PROC2"].ToString();
                    ViewState["PACKAGE_RATE2"] = odr["PACKAGE_RATE2"].ToString();


                    LblPackage2.Visible = false;
                    TxtPackage1.Text = odr["PACKAGE_PROC2"].ToString();
                    TxtSelrate1.Text = odr["PACKAGE_RATE2"].ToString();
                    txtPackage1_Count.Text = odr["PACKAGE_PROC2_NOOFSTAY"].ToString();
                    lblPackage1_SubTotal.Text = !String.IsNullOrEmpty(odr["PACKAGE_PROC2_SUB_TOTAL"].ToString()) ? odr["PACKAGE_PROC2_SUB_TOTAL"].ToString() : odr["PACKAGE_RATE2"].ToString();
                    hidPackage1_NoofStay.Value = odr["PACKAGE_PROC2_NOOFSTAY_FLAG"].ToString();
                }
                else
                {
                    TRPkgAvail2.Visible = false;
                }
                if (odr["PACKAGE_PROC3"].ToString().Length > 2)
                {
                    LblPackage3.Text = odr["PACKAGE_PROC3"].ToString() + " : " + odr["PACKAGE_RATE3"].ToString() + " : " + odr["PACKAGE_PROC3_NOOFSTAY"].ToString() + " : " + odr["PACKAGE_PROC3_SUB_TOTAL"].ToString();
                    hidPackage3.Value = odr["PACKAGE_PROC3"].ToString().Trim();

                    ViewState["PACKAGE_PROC3"] = odr["PACKAGE_PROC3"].ToString();
                    ViewState["PACKAGE_RATE3"] = odr["PACKAGE_RATE3"].ToString();

                    LblPackage3.Visible = false;
                    TxtPackage2.Text = odr["PACKAGE_PROC3"].ToString();
                    TxtSelrate2.Text = odr["PACKAGE_RATE3"].ToString();
                    txtPackage2_Count.Text = odr["PACKAGE_PROC3_NOOFSTAY"].ToString();
                    lblPackage2_SubTotal.Text = !String.IsNullOrEmpty(odr["PACKAGE_PROC3_SUB_TOTAL"].ToString()) ? odr["PACKAGE_PROC3_SUB_TOTAL"].ToString() : odr["PACKAGE_RATE3"].ToString();
                    hidPackage2_NoofStay.Value = odr["PACKAGE_PROC3_NOOFSTAY_FLAG"].ToString();
                }
                else
                {
                    TRPkgAvail3.Visible = false;
                }
                if (odr["PACKAGE_PROC4"].ToString().Length > 2)
                {
                    LblPackage4.Text = odr["PACKAGE_PROC4"].ToString() + " : " + odr["PACKAGE_RATE4"].ToString() + " : " + odr["PACKAGE_PROC4_NOOFSTAY"].ToString() + " : " + odr["PACKAGE_PROC4_SUB_TOTAL"].ToString();
                    hidPackage4.Value = odr["PACKAGE_PROC4"].ToString().Trim();

                    ViewState["PACKAGE_PROC4"] = odr["PACKAGE_PROC4"].ToString();
                    ViewState["PACKAGE_RATE4"] = odr["PACKAGE_RATE4"].ToString();

                    LblPackage4.Visible = false;
                    TxtPackage3.Text = odr["PACKAGE_PROC4"].ToString();
                    TxtSelrate3.Text = odr["PACKAGE_RATE4"].ToString();
                    txtPackage3_Count.Text = odr["PACKAGE_PROC4_NOOFSTAY"].ToString();
                    lblPackage3_SubTotal.Text = !String.IsNullOrEmpty(odr["PACKAGE_PROC4_SUB_TOTAL"].ToString()) ? odr["PACKAGE_PROC4_SUB_TOTAL"].ToString() : odr["PACKAGE_RATE4"].ToString();
                    hidPackage3_NoofStay.Value = odr["PACKAGE_PROC4_NOOFSTAY_FLAG"].ToString();
                }
                else
                {
                    TRPkgAvail4.Visible = false;
                }
                if (odr["PACKAGE_PROC5"].ToString().Length > 2)
                {
                    LblPackage5.Text = odr["PACKAGE_PROC5"].ToString() + " : " + odr["PACKAGE_RATE5"].ToString() + " : " + odr["PACKAGE_PROC5_NOOFSTAY"].ToString() + " : " + odr["PACKAGE_PROC5_SUB_TOTAL"].ToString();
                    hidPackage5.Value = odr["PACKAGE_PROC5"].ToString().Trim();

                    ViewState["PACKAGE_PROC5"] = odr["PACKAGE_PROC5"].ToString();
                    ViewState["PACKAGE_RATE5"] = odr["PACKAGE_RATE5"].ToString();

                    LblPackage5.Visible = false;
                    TxtPackage4.Text = odr["PACKAGE_PROC5"].ToString();
                    TxtSelrate4.Text = odr["PACKAGE_RATE5"].ToString();
                    txtPackage4_Count.Text = odr["PACKAGE_PROC5_NOOFSTAY"].ToString();
                    lblPackage4_SubTotal.Text = !String.IsNullOrEmpty(odr["PACKAGE_PROC5_SUB_TOTAL"].ToString()) ? odr["PACKAGE_PROC5_SUB_TOTAL"].ToString() : odr["PACKAGE_RATE5"].ToString();
                    hidPackage4_NoofStay.Value = odr["PACKAGE_PROC5_NOOFSTAY_FLAG"].ToString();
                }
                else
                {
                    TRPkgAvail5.Visible = false;
                }
                if (odr["PACKAGE_PROC6"].ToString().Length > 2)
                {
                    LblPackage6.Text = odr["PACKAGE_PROC6"].ToString() + " : " + odr["PACKAGE_RATE6"].ToString() + " : " + odr["PACKAGE_PROC6_NOOFSTAY"].ToString() + " : " + odr["PACKAGE_PROC6_SUB_TOTAL"].ToString();
                    hidPackage6.Value = odr["PACKAGE_PROC6"].ToString().Trim();

                    ViewState["PACKAGE_PROC6"] = odr["PACKAGE_PROC6"].ToString();
                    ViewState["PACKAGE_RATE6"] = odr["PACKAGE_RATE6"].ToString();

                    LblPackage6.Visible = false;
                    TxtPackage5.Text = odr["PACKAGE_PROC6"].ToString();
                    TxtSelrate5.Text = odr["PACKAGE_RATE6"].ToString();
                    txtPackage5_Count.Text = odr["PACKAGE_PROC6_NOOFSTAY"].ToString();
                    lblPackage5_SubTotal.Text = !String.IsNullOrEmpty(odr["PACKAGE_PROC6_SUB_TOTAL"].ToString()) ? odr["PACKAGE_PROC6_SUB_TOTAL"].ToString() : odr["PACKAGE_RATE6"].ToString();
                    hidPackage5_NoofStay.Value = odr["PACKAGE_PROC6_NOOFSTAY_FLAG"].ToString();
                }
                else
                {
                    TRPkgAvail6.Visible = false;
                }
                if (odr["PACKAGE_PROC7"].ToString().Length > 2)
                {
                    LblPackage7.Text = odr["PACKAGE_PROC7"].ToString() + " : " + odr["PACKAGE_RATE7"].ToString() + " : " + odr["PACKAGE_PROC7_NOOFSTAY"].ToString() + " : " + odr["PACKAGE_PROC7_SUB_TOTAL"].ToString();
                    hidPackage7.Value = odr["PACKAGE_PROC7"].ToString().Trim();

                    ViewState["PACKAGE_PROC7"] = odr["PACKAGE_PROC7"].ToString();
                    ViewState["PACKAGE_RATE7"] = odr["PACKAGE_RATE7"].ToString();

                    LblPackage7.Visible = false;
                    TxtPackage6.Text = odr["PACKAGE_PROC7"].ToString();
                    TxtSelrate6.Text = odr["PACKAGE_RATE7"].ToString();
                    txtPackage6_Count.Text = odr["PACKAGE_PROC7_NOOFSTAY"].ToString();
                    lblPackage6_SubTotal.Text = !String.IsNullOrEmpty(odr["PACKAGE_PROC7_SUB_TOTAL"].ToString()) ? odr["PACKAGE_PROC7_SUB_TOTAL"].ToString() : odr["PACKAGE_RATE7"].ToString();
                    hidPackage6_NoofStay.Value = odr["PACKAGE_PROC7_NOOFSTAY_FLAG"].ToString();
                }
                else
                {
                    TRPkgAvail7.Visible = false;
                }
                if (odr["PACKAGE_PROC8"].ToString().Length > 2)
                {
                    LblPackage8.Text = odr["PACKAGE_PROC8"].ToString() + " : " + odr["PACKAGE_RATE8"].ToString() + " : " + odr["PACKAGE_PROC8_NOOFSTAY"].ToString() + " : " + odr["PACKAGE_PROC8_SUB_TOTAL"].ToString();
                    hidPackage8.Value = odr["PACKAGE_PROC8"].ToString().Trim();

                    ViewState["PACKAGE_PROC8"] = odr["PACKAGE_PROC8"].ToString();
                    ViewState["PACKAGE_RATE8"] = odr["PACKAGE_RATE8"].ToString();

                    LblPackage8.Visible = false;
                    TxtPackage7.Text = odr["PACKAGE_PROC8"].ToString();
                    TxtSelrate7.Text = odr["PACKAGE_RATE8"].ToString();
                    txtPackage7_Count.Text = odr["PACKAGE_PROC8_NOOFSTAY"].ToString();
                    lblPackage7_SubTotal.Text = !String.IsNullOrEmpty(odr["PACKAGE_PROC8_SUB_TOTAL"].ToString()) ? odr["PACKAGE_PROC8_SUB_TOTAL"].ToString() : odr["PACKAGE_RATE8"].ToString();
                    hidPackage7_NoofStay.Value = odr["PACKAGE_PROC8_NOOFSTAY_FLAG"].ToString();
                }
                else
                {
                    TRPkgAvail8.Visible = false;
                }
                if (odr["PACKAGE_PROC9"].ToString().Length > 2)
                {
                    LblPackage9.Text = odr["PACKAGE_PROC9"].ToString() + " : " + odr["PACKAGE_RATE9"].ToString() + " : " + odr["PACKAGE_PROC9_NOOFSTAY"].ToString() + " : " + odr["PACKAGE_PROC9_SUB_TOTAL"].ToString();
                    hidPackage9.Value = odr["PACKAGE_PROC9"].ToString().Trim();

                    ViewState["PACKAGE_PROC9"] = odr["PACKAGE_PROC9"].ToString();
                    ViewState["PACKAGE_RATE9"] = odr["PACKAGE_RATE9"].ToString();

                    LblPackage9.Visible = false;
                    TxtPackage8.Text = odr["PACKAGE_PROC9"].ToString();
                    TxtSelrate8.Text = odr["PACKAGE_RATE9"].ToString();
                    txtPackage8_Count.Text = odr["PACKAGE_PROC9_NOOFSTAY"].ToString();
                    lblPackage8_SubTotal.Text = !String.IsNullOrEmpty(odr["PACKAGE_PROC9_SUB_TOTAL"].ToString()) ? odr["PACKAGE_PROC9_SUB_TOTAL"].ToString() : odr["PACKAGE_RATE9"].ToString();
                    hidPackage8_NoofStay.Value = odr["PACKAGE_PROC9_NOOFSTAY_FLAG"].ToString();
                }
                else
                {
                    TRPkgAvail9.Visible = false;
                }
                if (odr["PACKAGE_PROC10"].ToString().Length > 2)
                {
                    LblPackage10.Text = odr["PACKAGE_PROC10"].ToString() + " : " + odr["PACKAGE_RATE10"].ToString() + " : " + odr["PACKAGE_PROC10_NOOFSTAY"].ToString() + " : " + odr["PACKAGE_PROC10_SUB_TOTAL"].ToString();
                    hidPackage10.Value = odr["PACKAGE_PROC10"].ToString().Trim();

                    ViewState["PACKAGE_PROC10"] = odr["PACKAGE_PROC10"].ToString();
                    ViewState["PACKAGE_RATE10"] = odr["PACKAGE_RATE10"].ToString();

                    LblPackage10.Visible = false;
                    TxtPackage9.Text = odr["PACKAGE_PROC10"].ToString();
                    TxtSelrate9.Text = odr["PACKAGE_RATE10"].ToString();
                    txtPackage9_Count.Text = odr["PACKAGE_PROC10_NOOFSTAY"].ToString();
                    lblPackage9_SubTotal.Text = !String.IsNullOrEmpty(odr["PACKAGE_PROC10_SUB_TOTAL"].ToString()) ? odr["PACKAGE_PROC10_SUB_TOTAL"].ToString() : odr["PACKAGE_RATE10"].ToString();
                    hidPackage9_NoofStay.Value = odr["PACKAGE_PROC10_NOOFSTAY_FLAG"].ToString();
                }
                else
                {
                    TRPkgAvail10.Visible = false;
                }
                if (odr["PACKAGE_PROC11"].ToString().Length > 2)
                {
                    LblPackage11.Text = odr["PACKAGE_PROC11"].ToString() + " : " + odr["PACKAGE_RATE11"].ToString() + " : " + odr["PACKAGE_PROC11_NOOFSTAY"].ToString() + " : " + odr["PACKAGE_PROC11_SUB_TOTAL"].ToString();
                    hidPackage11.Value = odr["PACKAGE_PROC11"].ToString().Trim();

                    ViewState["PACKAGE_PROC11"] = odr["PACKAGE_PROC11"].ToString();
                    ViewState["PACKAGE_RATE11"] = odr["PACKAGE_RATE11"].ToString();

                    LblPackage11.Visible = false;
                    TxtPackage10.Text = odr["PACKAGE_PROC11"].ToString();
                    TxtSelrate10.Text = odr["PACKAGE_RATE11"].ToString();
                    txtPackage10_Count.Text = odr["PACKAGE_PROC11_NOOFSTAY"].ToString();
                    lblPackage10_SubTotal.Text = !String.IsNullOrEmpty(odr["PACKAGE_PROC11_SUB_TOTAL"].ToString()) ? odr["PACKAGE_PROC11_SUB_TOTAL"].ToString() : odr["PACKAGE_RATE11"].ToString();
                    hidPackage10_NoofStay.Value = odr["PACKAGE_PROC11_NOOFSTAY_FLAG"].ToString();
                }
                else
                {
                    TRPkgAvail11.Visible = false;
                }
                if (odr["PACKAGE_PROC12"].ToString().Length > 2)
                {
                    LblPackage12.Text = odr["PACKAGE_PROC12"].ToString() + " : " + odr["PACKAGE_RATE12"].ToString() + " : " + odr["PACKAGE_PROC12_NOOFSTAY"].ToString() + " : " + odr["PACKAGE_PROC12_SUB_TOTAL"].ToString();
                    hidPackage12.Value = odr["PACKAGE_PROC12"].ToString().Trim();

                    ViewState["PACKAGE_PROC12"] = odr["PACKAGE_PROC12"].ToString();
                    ViewState["PACKAGE_RATE12"] = odr["PACKAGE_RATE12"].ToString();

                    LblPackage12.Visible = false;
                    TxtPackage11.Text = odr["PACKAGE_PROC12"].ToString();
                    TxtSelrate11.Text = odr["PACKAGE_RATE12"].ToString();
                    txtPackage11_Count.Text = odr["PACKAGE_PROC12_NOOFSTAY"].ToString();
                    lblPackage11_SubTotal.Text = !String.IsNullOrEmpty(odr["PACKAGE_PROC12_SUB_TOTAL"].ToString()) ? odr["PACKAGE_PROC12_SUB_TOTAL"].ToString() : odr["PACKAGE_RATE12"].ToString();
                    hidPackage11_NoofStay.Value = odr["PACKAGE_PROC12_NOOFSTAY_FLAG"].ToString();
                }
                else
                {
                    TRPkgAvail12.Visible = false;
                }
                if (odr["PACKAGE_PROC13"].ToString().Length > 2)
                {
                    LblPackage13.Text = odr["PACKAGE_PROC13"].ToString() + " : " + odr["PACKAGE_RATE13"].ToString() + " : " + odr["PACKAGE_PROC13_NOOFSTAY"].ToString() + " : " + odr["PACKAGE_PROC13_SUB_TOTAL"].ToString();
                    hidPackage13.Value = odr["PACKAGE_PROC13"].ToString().Trim();

                    ViewState["PACKAGE_PROC13"] = odr["PACKAGE_PROC13"].ToString();
                    ViewState["PACKAGE_RATE13"] = odr["PACKAGE_RATE13"].ToString();

                    LblPackage13.Visible = false;
                    TxtPackage12.Text = odr["PACKAGE_PROC13"].ToString();
                    TxtSelrate12.Text = odr["PACKAGE_RATE13"].ToString();
                    txtPackage12_Count.Text = odr["PACKAGE_PROC13_NOOFSTAY"].ToString();
                    lblPackage12_SubTotal.Text = !String.IsNullOrEmpty(odr["PACKAGE_PROC13_SUB_TOTAL"].ToString()) ? odr["PACKAGE_PROC13_SUB_TOTAL"].ToString() : odr["PACKAGE_RATE13"].ToString();
                    hidPackage12_NoofStay.Value = odr["PACKAGE_PROC13_NOOFSTAY_FLAG"].ToString();
                }
                else
                {
                    TRPkgAvail13.Visible = false;
                }
                if (odr["PACKAGE_PROC14"].ToString().Length > 2)
                {
                    LblPackage14.Text = odr["PACKAGE_PROC14"].ToString() + " : " + odr["PACKAGE_RATE14"].ToString() + " : " + odr["PACKAGE_PROC14_NOOFSTAY"].ToString() + " : " + odr["PACKAGE_PROC14_SUB_TOTAL"].ToString();
                    hidPackage14.Value = odr["PACKAGE_PROC14"].ToString().Trim();

                    ViewState["PACKAGE_PROC14"] = odr["PACKAGE_PROC14"].ToString();
                    ViewState["PACKAGE_RATE14"] = odr["PACKAGE_RATE14"].ToString();

                    LblPackage14.Visible = false;
                    TxtPackage13.Text = odr["PACKAGE_PROC14"].ToString();
                    TxtSelrate13.Text = odr["PACKAGE_RATE14"].ToString();
                    txtPackage13_Count.Text = odr["PACKAGE_PROC14_NOOFSTAY"].ToString();
                    lblPackage13_SubTotal.Text = !String.IsNullOrEmpty(odr["PACKAGE_PROC14_SUB_TOTAL"].ToString()) ? odr["PACKAGE_PROC14_SUB_TOTAL"].ToString() : odr["PACKAGE_RATE14"].ToString();
                    hidPackage13_NoofStay.Value = odr["PACKAGE_PROC14_NOOFSTAY_FLAG"].ToString();
                }
                else
                {
                    TRPkgAvail14.Visible = false;
                }
                if (odr["PACKAGE_PROC15"].ToString().Length > 2)
                {
                    LblPackage15.Text = odr["PACKAGE_PROC15"].ToString() + " : " + odr["PACKAGE_RATE15"].ToString() + " : " + odr["PACKAGE_PROC15_NOOFSTAY"].ToString() + " : " + odr["PACKAGE_PROC15_SUB_TOTAL"].ToString();
                    hidPackage15.Value = odr["PACKAGE_PROC15"].ToString().Trim();

                    ViewState["PACKAGE_PROC15"] = odr["PACKAGE_PROC15"].ToString();
                    ViewState["PACKAGE_RATE15"] = odr["PACKAGE_RATE15"].ToString();

                    LblPackage15.Visible = false;
                    TxtPackage14.Text = odr["PACKAGE_PROC15"].ToString();
                    TxtSelrate14.Text = odr["PACKAGE_RATE15"].ToString();
                    txtPackage14_Count.Text = odr["PACKAGE_PROC15_NOOFSTAY"].ToString();
                    lblPackage14_SubTotal.Text = !String.IsNullOrEmpty(odr["PACKAGE_PROC15_SUB_TOTAL"].ToString()) ? odr["PACKAGE_PROC15_SUB_TOTAL"].ToString() : odr["PACKAGE_RATE15"].ToString();
                    hidPackage14_NoofStay.Value = odr["PACKAGE_PROC15_NOOFSTAY_FLAG"].ToString();
                }
                else
                {
                    TRPkgAvail15.Visible = false;
                }
                if (odr["PACKAGE_PROC16"].ToString().Length > 2)
                {
                    LblPackage16.Text = odr["PACKAGE_PROC16"].ToString() + " : " + odr["PACKAGE_RATE16"].ToString() + " : " + odr["PACKAGE_PROC16_NOOFSTAY"].ToString() + " : " + odr["PACKAGE_PROC16_SUB_TOTAL"].ToString();
                    hidPackage16.Value = odr["PACKAGE_PROC16"].ToString().Trim();

                    ViewState["PACKAGE_PROC16"] = odr["PACKAGE_PROC16"].ToString();
                    ViewState["PACKAGE_RATE16"] = odr["PACKAGE_RATE16"].ToString();

                    LblPackage16.Visible = false;
                    TxtPackage15.Text = odr["PACKAGE_PROC16"].ToString();
                    TxtSelrate15.Text = odr["PACKAGE_RATE16"].ToString();
                    txtPackage15_Count.Text = odr["PACKAGE_PROC16_NOOFSTAY"].ToString();
                    lblPackage15_SubTotal.Text = !String.IsNullOrEmpty(odr["PACKAGE_PROC16_SUB_TOTAL"].ToString()) ? odr["PACKAGE_PROC16_SUB_TOTAL"].ToString() : odr["PACKAGE_RATE16"].ToString();
                    hidPackage15_NoofStay.Value = odr["PACKAGE_PROC16_NOOFSTAY_FLAG"].ToString();
                }
                else
                {
                    TRPkgAvail16.Visible = false;
                }
                if (odr["PACKAGE_PROC17"].ToString().Length > 2)
                {
                    LblPackage17.Text = odr["PACKAGE_PROC17"].ToString() + " : " + odr["PACKAGE_RATE17"].ToString() + " : " + odr["PACKAGE_PROC17_NOOFSTAY"].ToString() + " : " + odr["PACKAGE_PROC17_SUB_TOTAL"].ToString();
                    hidPackage17.Value = odr["PACKAGE_PROC17"].ToString().Trim();

                    ViewState["PACKAGE_PROC17"] = odr["PACKAGE_PROC17"].ToString();
                    ViewState["PACKAGE_RATE17"] = odr["PACKAGE_RATE17"].ToString();

                    LblPackage17.Visible = false;
                    TxtPackage16.Text = odr["PACKAGE_PROC17"].ToString();
                    TxtSelrate16.Text = odr["PACKAGE_RATE17"].ToString();
                    txtPackage16_Count.Text = odr["PACKAGE_PROC17_NOOFSTAY"].ToString();
                    lblPackage16_SubTotal.Text = !String.IsNullOrEmpty(odr["PACKAGE_PROC17_SUB_TOTAL"].ToString()) ? odr["PACKAGE_PROC17_SUB_TOTAL"].ToString() : odr["PACKAGE_RATE17"].ToString();
                    hidPackage16_NoofStay.Value = odr["PACKAGE_PROC17_NOOFSTAY_FLAG"].ToString();
                }
                else
                {
                    TRPkgAvail17.Visible = false;
                }
                if (odr["PACKAGE_PROC18"].ToString().Length > 2)
                {
                    LblPackage18.Text = odr["PACKAGE_PROC18"].ToString() + " : " + odr["PACKAGE_RATE18"].ToString() + " : " + odr["PACKAGE_PROC18_NOOFSTAY"].ToString() + " : " + odr["PACKAGE_PROC18_SUB_TOTAL"].ToString();
                    hidPackage18.Value = odr["PACKAGE_PROC18"].ToString().Trim();

                    ViewState["PACKAGE_PROC18"] = odr["PACKAGE_PROC18"].ToString();
                    ViewState["PACKAGE_RATE18"] = odr["PACKAGE_RATE18"].ToString();

                    LblPackage18.Visible = false;
                    TxtPackage17.Text = odr["PACKAGE_PROC18"].ToString();
                    TxtSelrate17.Text = odr["PACKAGE_RATE18"].ToString();
                    txtPackage17_Count.Text = odr["PACKAGE_PROC18_NOOFSTAY"].ToString();
                    lblPackage17_SubTotal.Text = !String.IsNullOrEmpty(odr["PACKAGE_PROC18_SUB_TOTAL"].ToString()) ? odr["PACKAGE_PROC18_SUB_TOTAL"].ToString() : odr["PACKAGE_RATE18"].ToString();
                    hidPackage17_NoofStay.Value = odr["PACKAGE_PROC18_NOOFSTAY_FLAG"].ToString();
                }
                else
                {
                    TRPkgAvail18.Visible = false;
                }
                if (odr["PACKAGE_PROC19"].ToString().Length > 2)
                {
                    LblPackage19.Text = odr["PACKAGE_PROC19"].ToString() + " : " + odr["PACKAGE_RATE19"].ToString() + " : " + odr["PACKAGE_PROC19_NOOFSTAY"].ToString() + " : " + odr["PACKAGE_PROC19_SUB_TOTAL"].ToString();
                    hidPackage19.Value = odr["PACKAGE_PROC19"].ToString().Trim();

                    ViewState["PACKAGE_PROC19"] = odr["PACKAGE_PROC19"].ToString();
                    ViewState["PACKAGE_RATE19"] = odr["PACKAGE_RATE19"].ToString();

                    LblPackage19.Visible = false;
                    TxtPackage18.Text = odr["PACKAGE_PROC19"].ToString();
                    TxtSelrate18.Text = odr["PACKAGE_RATE19"].ToString();
                    txtPackage18_Count.Text = odr["PACKAGE_PROC19_NOOFSTAY"].ToString();
                    lblPackage18_SubTotal.Text = !String.IsNullOrEmpty(odr["PACKAGE_PROC19_SUB_TOTAL"].ToString()) ? odr["PACKAGE_PROC19_SUB_TOTAL"].ToString() : odr["PACKAGE_RATE19"].ToString();
                    hidPackage18_NoofStay.Value = odr["PACKAGE_PROC19_NOOFSTAY_FLAG"].ToString();
                }
                else
                {
                    TRPkgAvail19.Visible = false;
                }
                if (odr["PACKAGE_PROC20"].ToString().Length > 2)
                {
                    LblPackage20.Text = odr["PACKAGE_PROC20"].ToString() + " : " + odr["PACKAGE_RATE20"].ToString() + " : " + odr["PACKAGE_PROC20_NOOFSTAY"].ToString() + " : " + odr["PACKAGE_PROC20_SUB_TOTAL"].ToString();
                    hidPackage20.Value = odr["PACKAGE_PROC20"].ToString().Trim();

                    ViewState["PACKAGE_PROC20"] = odr["PACKAGE_PROC20"].ToString();
                    ViewState["PACKAGE_RATE20"] = odr["PACKAGE_RATE20"].ToString();

                    LblPackage20.Visible = false;
                    TxtPackage19.Text = odr["PACKAGE_PROC20"].ToString();
                    TxtSelrate19.Text = odr["PACKAGE_RATE20"].ToString();
                    txtPackage19_Count.Text = odr["PACKAGE_PROC20_NOOFSTAY"].ToString();
                    lblPackage19_SubTotal.Text = !String.IsNullOrEmpty(odr["PACKAGE_PROC20_SUB_TOTAL"].ToString()) ? odr["PACKAGE_PROC20_SUB_TOTAL"].ToString() : odr["PACKAGE_RATE20"].ToString();
                    hidPackage19_NoofStay.Value = odr["PACKAGE_PROC20_NOOFSTAY_FLAG"].ToString();
                }
                else
                {
                    TRPkgAvail20.Visible = false;
                }



                double totalPackageRate = 0;
                Label[] lblSubTotalCtrl = new Label[] { lblPackage_SubTotal, lblPackage1_SubTotal, lblPackage2_SubTotal, lblPackage3_SubTotal, lblPackage4_SubTotal, lblPackage5_SubTotal, lblPackage6_SubTotal, lblPackage7_SubTotal, lblPackage8_SubTotal, lblPackage9_SubTotal, lblPackage10_SubTotal, lblPackage11_SubTotal, lblPackage12_SubTotal, lblPackage13_SubTotal, lblPackage14_SubTotal, lblPackage15_SubTotal, lblPackage16_SubTotal, lblPackage17_SubTotal, lblPackage18_SubTotal, lblPackage19_SubTotal };
                for (int i = 0; i < lblSubTotalCtrl.Length; i++)
                {
                    totalPackageRate += !String.IsNullOrEmpty(lblSubTotalCtrl[i].Text) ? Convert.ToDouble(lblSubTotalCtrl[i].Text) : 0;
                }
                txttcost.Text = Convert.ToString(totalPackageRate);

                //added by Nithya on 10/6/2021 - covide package
                bool isCovid = false;
                if (odr["PACKAGE_PRO_NOOFSTAY_FLAG"].ToString().ToLower() == "yes" || odr["PACKAGE_PROC2_NOOFSTAY_FLAG"].ToString().ToLower() == "yes" || odr["PACKAGE_PROC3_NOOFSTAY_FLAG"].ToString().ToLower() == "yes" || odr["PACKAGE_PROC4_NOOFSTAY_FLAG"].ToString().ToLower() == "yes")
                {
                    isCovid = true;
                }

                if (isCovid == true)
                {
                    TR_PackageApprove.Visible = true;
                    if (odr["pkgname_code"].ToString().Length > 2)
                    {
                        //TR_Package1.Visible = true;
                        TxtPackage_AP.Text = odr["pkgname_code"].ToString();
                        DdlPackageRate_AP.Items.Insert(0, "Select");
                        DdlPackageRate_AP.Items.Insert(1, odr["PACKAGE_RATE1"].ToString());
                        if (DdlPackageRate_AP.Items.FindByValue(odr["PACKAGE_RATE1"].ToString()) != null)
                        {
                            DdlPackageRate_AP.Items.FindByValue(odr["PACKAGE_RATE1"].ToString()).Selected = true;
                        }
                        TxtSelrate_AP.Value = odr["PACKAGE_RATE1"].ToString();
                        lblPackage_SubTotal_AP.Text = odr["PACKAGE_PRO_SUB_TOTAL"].ToString();


                        string noofstayhdn1 = odr["PACKAGE_PRO_NOOFSTAY_COUNT"].ToString();//objdal.Getnoofstay(TxtPackage.Text.Trim());
                        string[] noofstaycount1 = noofstayhdn1.Split('|');
                        txtPackage_Count_AP.DataSource = noofstaycount1;
                        txtPackage_Count_AP.DataBind();

                        if (txtPackage_Count_AP.Items.FindByValue(odr["PACKAGE_PRO_NOOFSTAY"].ToString()) != null)
                        {
                            txtPackage_Count_AP.Items.FindByValue(odr["PACKAGE_PRO_NOOFSTAY"].ToString()).Selected = true;
                            txtHidstay.Value = odr["PACKAGE_PRO_NOOFSTAY"].ToString();

                        }
                        else
                        {
                            lblPackage_SubTotal_AP.Text = odr["PACKAGE_RATE1"].ToString();
                        }

                        hidPackage_NoofStay_AP.Value = odr["PACKAGE_PRO_NOOFSTAY_FLAG"].ToString();
                        if (odr["PACKAGE_PRO_NOOFSTAY_FLAG"].ToString().ToLower() == "yes")
                        {
                            txtPackage_Count_AP.Enabled = true;
                        }
                        else
                        {
                            txtPackage_Count_AP.Enabled = false;
                        }
                    }

                    //package 2
                    if (odr["PACKAGE_PROC2"].ToString().Length > 0)
                    {
                        //TR_Package2.Visible = true;
                        TxtPackage1_AP.Text = odr["PACKAGE_PROC2"].ToString();

                        DdlPackageRat1_AP.Items.Insert(0, "Select");
                        DdlPackageRat1_AP.Items.Insert(1, odr["PACKAGE_RATE2"].ToString());
                        if (DdlPackageRat1_AP.Items.FindByValue(odr["PACKAGE_RATE2"].ToString()) != null)
                        {
                            DdlPackageRat1_AP.Items.FindByValue(odr["PACKAGE_RATE2"].ToString()).Selected = true;
                        }
                        TxtSelrate1_AP.Value = odr["PACKAGE_RATE2"].ToString();
                        lblPackage1_SubTotal_AP.Text = odr["PACKAGE_PROC2_SUB_TOTAL"].ToString();


                        string noofstayhdn2 = odr["PACKAGE_PROC2_NOOFSTAY_COUNT"].ToString();//objdal.Getnoofstay(TxtPackage1.Text.Trim());
                        string[] noofstaycount2 = noofstayhdn2.Split('|');
                        txtPackage1_Count_AP.DataSource = noofstaycount2;
                        txtPackage1_Count_AP.DataBind();

                        if (txtPackage1_Count_AP.Items.FindByValue(odr["PACKAGE_PROC2_NOOFSTAY"].ToString()) != null)
                        {
                            txtPackage1_Count_AP.Items.FindByValue(odr["PACKAGE_PROC2_NOOFSTAY"].ToString()).Selected = true;
                            txtHidstay1.Value = odr["PACKAGE_PROC2_NOOFSTAY"].ToString();
                            // hidPackage1_NoofStay_AP.Value = odr["PACKAGE_PROC2_NOOFSTAY"].ToString();
                        }
                        else
                        {
                            lblPackage1_SubTotal_AP.Text = odr["PACKAGE_RATE2"].ToString();
                        }

                        hidPackage1_NoofStay_AP.Value = odr["PACKAGE_PROC2_NOOFSTAY_FLAG"].ToString();
                        if (odr["PACKAGE_PRO_NOOFSTAY_FLAG"].ToString().ToLower() == "yes")
                        {
                            txtPackage1_Count_AP.Enabled = true;
                        }
                        else
                        {
                            txtPackage1_Count_AP.Enabled = false;
                        }
                    }

                    //package 3
                    if (odr["PACKAGE_PROC3"].ToString().Length > 0)
                    {
                        //TR_Package3.Visible = true;
                        TxtPackage2_AP.Text = odr["PACKAGE_PROC3"].ToString();

                        DdlPackageRat2_AP.Items.Insert(0, "Select");
                        DdlPackageRat2_AP.Items.Insert(1, odr["PACKAGE_RATE3"].ToString());
                        if (DdlPackageRat2_AP.Items.FindByValue(odr["PACKAGE_RATE3"].ToString()) != null)
                        {
                            DdlPackageRat2_AP.Items.FindByValue(odr["PACKAGE_RATE3"].ToString()).Selected = true;
                        }
                        TxtSelrate2_AP.Value = odr["PACKAGE_RATE3"].ToString();
                        lblPackage2_SubTotal_AP.Text = odr["PACKAGE_PROC3_SUB_TOTAL"].ToString();


                        string noofstayhdn3 = odr["PACKAGE_PROC3_NOOFSTAY_COUNT"].ToString(); //objdal.Getnoofstay(TxtPackage2.Text.Trim());
                        string[] noofstaycount3 = noofstayhdn3.Split('|');
                        txtPackage2_Count_AP.DataSource = noofstaycount3;
                        txtPackage2_Count_AP.DataBind();

                        if (txtPackage2_Count_AP.Items.FindByValue(odr["PACKAGE_PROC3_NOOFSTAY"].ToString()) != null)
                        {
                            txtPackage2_Count_AP.Items.FindByValue(odr["PACKAGE_PROC3_NOOFSTAY"].ToString()).Selected = true;
                            txtHidstay2.Value = odr["PACKAGE_PROC3_NOOFSTAY"].ToString();
                            // hidPackage2_NoofStay_AP.Value = odr["PACKAGE_PROC3_NOOFSTAY"].ToString();
                        }
                        else
                        {
                            lblPackage2_SubTotal_AP.Text = odr["PACKAGE_RATE3"].ToString();
                        }

                        hidPackage2_NoofStay_AP.Value = odr["PACKAGE_PROC3_NOOFSTAY_FLAG"].ToString();
                        if (odr["PACKAGE_PRO_NOOFSTAY_FLAG"].ToString().ToLower() == "yes")
                        {
                            txtPackage2_Count_AP.Enabled = true;
                        }
                        else
                        {
                            txtPackage2_Count_AP.Enabled = false;
                        }
                    }

                    //package 4
                    if (odr["PACKAGE_PROC4"].ToString().Length > 0)
                    {
                        //TR_Package4.Visible = true;
                        TxtPackage3_AP.Text = odr["PACKAGE_PROC4"].ToString();

                        DdlPackageRat3_AP.Items.Insert(0, "Select");
                        DdlPackageRat3_AP.Items.Insert(1, odr["PACKAGE_RATE4"].ToString());
                        if (DdlPackageRat3_AP.Items.FindByValue(odr["PACKAGE_RATE4"].ToString()) != null)
                        {
                            DdlPackageRat3_AP.Items.FindByValue(odr["PACKAGE_RATE4"].ToString()).Selected = true;
                        }
                        TxtSelrate3_AP.Value = odr["PACKAGE_RATE4"].ToString();
                        lblPackage3_SubTotal_AP.Text = odr["PACKAGE_PROC4_SUB_TOTAL"].ToString();


                        string noofstayhdn4 = odr["PACKAGE_PROC4_NOOFSTAY_COUNT"].ToString(); //objdal.Getnoofstay(TxtPackage3.Text.Trim());
                        string[] noofstaycount4 = noofstayhdn4.Split('|');
                        txtPackage3_Count_AP.DataSource = noofstaycount4;
                        txtPackage3_Count_AP.DataBind();

                        if (txtPackage3_Count_AP.Items.FindByValue(odr["PACKAGE_PROC4_NOOFSTAY"].ToString()) != null)
                        {
                            txtPackage3_Count_AP.Items.FindByValue(odr["PACKAGE_PROC4_NOOFSTAY"].ToString()).Selected = true;
                            txtHidstay3.Value = odr["PACKAGE_PROC4_NOOFSTAY"].ToString();
                            //hidPackage3_NoofStay_AP.Value = odr["PACKAGE_PROC4_NOOFSTAY"].ToString();
                        }
                        else
                        {
                            lblPackage3_SubTotal_AP.Text = odr["PACKAGE_RATE4"].ToString();
                        }
                        hidPackage3_NoofStay_AP.Value = odr["PACKAGE_PROC4_NOOFSTAY_FLAG"].ToString();
                        if (odr["PACKAGE_PRO_NOOFSTAY_FLAG"].ToString().ToLower() == "yes")
                        {
                            txtPackage3_Count_AP.Enabled = true;
                        }
                        else
                        {
                            txtPackage3_Count_AP.Enabled = false;
                        }
                    }

                    //package 5
                    if (odr["PACKAGE_PROC5"].ToString().Length > 0)
                    {
                        //TR_Package5.Visible = true;
                        TxtPackage4_AP.Text = odr["PACKAGE_PROC5"].ToString();

                        DdlPackageRat4_AP.Items.Insert(0, "Select");
                        DdlPackageRat4_AP.Items.Insert(1, odr["PACKAGE_RATE5"].ToString());
                        if (DdlPackageRat4_AP.Items.FindByValue(odr["PACKAGE_RATE5"].ToString()) != null)
                        {
                            DdlPackageRat4_AP.Items.FindByValue(odr["PACKAGE_RATE5"].ToString()).Selected = true;
                        }
                        TxtSelrate4_AP.Value = odr["PACKAGE_RATE5"].ToString();
                        lblPackage4_SubTotal_AP.Text = odr["PACKAGE_PROC5_SUB_TOTAL"].ToString();


                        string noofstayhdn5 = odr["PACKAGE_PROC5_NOOFSTAY_COUNT"].ToString();//objdal.Getnoofstay(TxtPackage4.Text.Trim());
                        string[] noofstaycount5 = noofstayhdn5.Split('|');
                        txtPackage4_Count_AP.DataSource = noofstaycount5;
                        txtPackage4_Count_AP.DataBind();

                        if (txtPackage4_Count_AP.Items.FindByValue(odr["PACKAGE_PROC5_NOOFSTAY"].ToString()) != null)
                        {
                            txtPackage4_Count_AP.Items.FindByValue(odr["PACKAGE_PROC5_NOOFSTAY"].ToString()).Selected = true;
                            txtHidstay4.Value = odr["PACKAGE_PROC5_NOOFSTAY"].ToString();
                            //hidPackage4_NoofStay_AP.Value = odr["PACKAGE_PROC5_NOOFSTAY"].ToString();
                        }
                        else
                        {
                            lblPackage4_SubTotal_AP.Text = odr["PACKAGE_RATE5"].ToString();
                        }
                        hidPackage4_NoofStay_AP.Value = odr["PACKAGE_PROC5_NOOFSTAY_FLAG"].ToString();
                        if (odr["PACKAGE_PRO_NOOFSTAY_FLAG"].ToString().ToLower() == "yes")
                        {
                            txtPackage4_Count_AP.Enabled = true;
                        }
                        else
                        {
                            txtPackage4_Count_AP.Enabled = false;
                        }
                    }

                    //package 6
                    if (odr["PACKAGE_PROC6"].ToString().Length > 0)
                    {
                        //TR_Package6.Visible = true;
                        TxtPackage5_AP.Text = odr["PACKAGE_PROC6"].ToString();

                        DdlPackageRat5_AP.Items.Insert(0, "Select");
                        DdlPackageRat5_AP.Items.Insert(1, odr["PACKAGE_RATE6"].ToString());
                        if (DdlPackageRat5_AP.Items.FindByValue(odr["PACKAGE_RATE6"].ToString()) != null)
                        {
                            DdlPackageRat5_AP.Items.FindByValue(odr["PACKAGE_RATE6"].ToString()).Selected = true;
                        }
                        TxtSelrate5_AP.Value = odr["PACKAGE_RATE6"].ToString();
                        lblPackage5_SubTotal_AP.Text = odr["PACKAGE_PROC6_SUB_TOTAL"].ToString();


                        string noofstayhdn6 = odr["PACKAGE_PROC6_NOOFSTAY_COUNT"].ToString();//objdal.Getnoofstay(TxtPackage5.Text.Trim());
                        string[] noofstaycount6 = noofstayhdn6.Split('|');
                        txtPackage5_Count_AP.DataSource = noofstaycount6;
                        txtPackage5_Count_AP.DataBind();

                        if (txtPackage5_Count_AP.Items.FindByValue(odr["PACKAGE_PROC6_NOOFSTAY"].ToString()) != null)
                        {
                            txtPackage5_Count_AP.Items.FindByValue(odr["PACKAGE_PROC6_NOOFSTAY"].ToString()).Selected = true;
                            txtHidstay5.Value = odr["PACKAGE_PROC6_NOOFSTAY"].ToString();
                            //hidPackage5_NoofStay_AP.Value = odr["PACKAGE_PROC6_NOOFSTAY"].ToString();
                        }
                        else
                        {
                            lblPackage5_SubTotal_AP.Text = odr["PACKAGE_RATE6"].ToString();
                        }
                        hidPackage5_NoofStay_AP.Value = odr["PACKAGE_PROC6_NOOFSTAY_FLAG"].ToString();
                        if (odr["PACKAGE_PRO_NOOFSTAY_FLAG"].ToString().ToLower() == "yes")
                        {
                            txtPackage5_Count_AP.Enabled = true;
                        }
                        else
                        {
                            txtPackage5_Count_AP.Enabled = false;
                        }
                    }
                    //package 7
                    if (odr["PACKAGE_PROC7"].ToString().Length > 0)
                    {
                        //TR_Package7.Visible = true;
                        TxtPackage6_AP.Text = odr["PACKAGE_PROC7"].ToString();

                        DdlPackageRat6_AP.Items.Insert(0, "Select");
                        DdlPackageRat6_AP.Items.Insert(1, odr["PACKAGE_RATE7"].ToString());
                        if (DdlPackageRat6_AP.Items.FindByValue(odr["PACKAGE_RATE7"].ToString()) != null)
                        {
                            DdlPackageRat6_AP.Items.FindByValue(odr["PACKAGE_RATE7"].ToString()).Selected = true;
                        }
                        TxtSelrate6_AP.Value = odr["PACKAGE_RATE7"].ToString();
                        lblPackage6_SubTotal_AP.Text = odr["PACKAGE_PROC7_SUB_TOTAL"].ToString();


                        string noofstayhdn7 = odr["PACKAGE_PROC7_NOOFSTAY_COUNT"].ToString();//objdal.Getnoofstay(TxtPackage6.Text.Trim());
                        string[] noofstaycount7 = noofstayhdn7.Split('|');
                        txtPackage6_Count_AP.DataSource = noofstaycount7;
                        txtPackage6_Count_AP.DataBind();

                        if (txtPackage6_Count_AP.Items.FindByValue(odr["PACKAGE_PROC7_NOOFSTAY"].ToString()) != null)
                        {
                            txtPackage6_Count_AP.Items.FindByValue(odr["PACKAGE_PROC7_NOOFSTAY"].ToString()).Selected = true;
                            txtHidstay6.Value = odr["PACKAGE_PROC7_NOOFSTAY"].ToString();
                            //hidPackage6_NoofStay_AP.Value = odr["PACKAGE_PROC7_NOOFSTAY"].ToString();
                        }
                        else
                        {
                            lblPackage6_SubTotal_AP.Text = odr["PACKAGE_RATE7"].ToString();
                        }
                        hidPackage6_NoofStay_AP.Value = odr["PACKAGE_PROC7_NOOFSTAY_FLAG"].ToString();
                        if (odr["PACKAGE_PRO_NOOFSTAY_FLAG"].ToString().ToLower() == "yes")
                        {
                            txtPackage6_Count_AP.Enabled = true;
                        }
                        else
                        {
                            txtPackage6_Count_AP.Enabled = false;
                        }
                    }
                    //package 8
                    if (odr["PACKAGE_PROC8"].ToString().Length > 0)
                    {
                        //TR_Package8.Visible = true;
                        TxtPackage7_AP.Text = odr["PACKAGE_PROC8"].ToString();

                        DdlPackageRat7_AP.Items.Insert(0, "Select");
                        DdlPackageRat7_AP.Items.Insert(1, odr["PACKAGE_RATE8"].ToString());
                        if (DdlPackageRat7_AP.Items.FindByValue(odr["PACKAGE_RATE8"].ToString()) != null)
                        {
                            DdlPackageRat7_AP.Items.FindByValue(odr["PACKAGE_RATE8"].ToString()).Selected = true;
                        }
                        TxtSelrate7_AP.Value = odr["PACKAGE_RATE8"].ToString();
                        lblPackage7_SubTotal_AP.Text = odr["PACKAGE_PROC8_SUB_TOTAL"].ToString();


                        string noofstayhdn8 = odr["PACKAGE_PROC8_NOOFSTAY_COUNT"].ToString();//objdal.Getnoofstay(TxtPackage7.Text.Trim());
                        string[] noofstaycount8 = noofstayhdn8.Split('|');
                        txtPackage7_Count_AP.DataSource = noofstaycount8;
                        txtPackage7_Count_AP.DataBind();

                        if (txtPackage7_Count_AP.Items.FindByValue(odr["PACKAGE_PROC8_NOOFSTAY"].ToString()) != null)
                        {
                            txtPackage7_Count_AP.Items.FindByValue(odr["PACKAGE_PROC8_NOOFSTAY"].ToString()).Selected = true;
                            txtHidstay7.Value = odr["PACKAGE_PROC8_NOOFSTAY"].ToString();
                            //hidPackage7_NoofStay_AP.Value = odr["PACKAGE_PROC8_NOOFSTAY"].ToString();
                        }
                        else
                        {
                            lblPackage7_SubTotal_AP.Text = odr["PACKAGE_RATE8"].ToString();
                        }
                        hidPackage7_NoofStay_AP.Value = odr["PACKAGE_PROC8_NOOFSTAY_FLAG"].ToString();
                        if (odr["PACKAGE_PRO_NOOFSTAY_FLAG"].ToString().ToLower() == "yes")
                        {
                            txtPackage7_Count_AP.Enabled = true;
                        }
                        else
                        {
                            txtPackage7_Count_AP.Enabled = false;
                        }
                    }
                    //package 9
                    if (odr["PACKAGE_PROC9"].ToString().Length > 0)
                    {
                        //TR_Package9.Visible = true;
                        TxtPackage8_AP.Text = odr["PACKAGE_PROC9"].ToString();

                        DdlPackageRat8_AP.Items.Insert(0, "Select");
                        DdlPackageRat8_AP.Items.Insert(1, odr["PACKAGE_RATE9"].ToString());
                        if (DdlPackageRat8_AP.Items.FindByValue(odr["PACKAGE_RATE9"].ToString()) != null)
                        {
                            DdlPackageRat8_AP.Items.FindByValue(odr["PACKAGE_RATE9"].ToString()).Selected = true;
                        }
                        TxtSelrate8_AP.Value = odr["PACKAGE_RATE9"].ToString();
                        lblPackage8_SubTotal_AP.Text = odr["PACKAGE_PROC9_SUB_TOTAL"].ToString();


                        string noofstayhdn9 = odr["PACKAGE_PROC9_NOOFSTAY_COUNT"].ToString();//objdal.Getnoofstay(TxtPackage8.Text.Trim());
                        string[] noofstaycount9 = noofstayhdn9.Split('|');
                        txtPackage8_Count_AP.DataSource = noofstaycount9;
                        txtPackage8_Count_AP.DataBind();

                        if (txtPackage8_Count_AP.Items.FindByValue(odr["PACKAGE_PROC9_NOOFSTAY"].ToString()) != null)
                        {
                            txtPackage8_Count_AP.Items.FindByValue(odr["PACKAGE_PROC9_NOOFSTAY"].ToString()).Selected = true;
                            txtHidstay8.Value = odr["PACKAGE_PROC9_NOOFSTAY"].ToString();
                            //hidPackage8_NoofStay_AP.Value = odr["PACKAGE_PROC9_NOOFSTAY"].ToString();
                        }
                        else
                        {
                            lblPackage8_SubTotal_AP.Text = odr["PACKAGE_RATE9"].ToString();
                        }
                        hidPackage8_NoofStay_AP.Value = odr["PACKAGE_PROC9_NOOFSTAY_FLAG"].ToString();
                        if (odr["PACKAGE_PRO_NOOFSTAY_FLAG"].ToString().ToLower() == "yes")
                        {
                            txtPackage8_Count_AP.Enabled = true;
                        }
                        else
                        {
                            txtPackage8_Count_AP.Enabled = false;
                        }
                    }
                    //package 10
                    if (odr["PACKAGE_PROC10"].ToString().Length > 0)
                    {
                        //TR_Package10.Visible = true;
                        TxtPackage9_AP.Text = odr["PACKAGE_PROC10"].ToString();

                        DdlPackageRat9_AP.Items.Insert(0, "Select");
                        DdlPackageRat9_AP.Items.Insert(1, odr["PACKAGE_RATE10"].ToString());
                        if (DdlPackageRat9_AP.Items.FindByValue(odr["PACKAGE_RATE10"].ToString()) != null)
                        {
                            DdlPackageRat9_AP.Items.FindByValue(odr["PACKAGE_RATE10"].ToString()).Selected = true;
                        }
                        TxtSelrate9_AP.Value = odr["PACKAGE_RATE10"].ToString();
                        lblPackage9_SubTotal_AP.Text = odr["PACKAGE_PROC10_SUB_TOTAL"].ToString();

                        string noofstayhdn10 = odr["PACKAGE_PROC10_NOOFSTAY_COUNT"].ToString();//objdal.Getnoofstay(TxtPackage9.Text.Trim());
                        string[] noofstaycount10 = noofstayhdn10.Split('|');
                        txtPackage9_Count_AP.DataSource = noofstaycount10;
                        txtPackage9_Count_AP.DataBind();

                        if (txtPackage9_Count_AP.Items.FindByValue(odr["PACKAGE_PROC10_NOOFSTAY"].ToString()) != null)
                        {
                            txtPackage9_Count_AP.Items.FindByValue(odr["PACKAGE_PROC10_NOOFSTAY"].ToString()).Selected = true;
                            txtHidstay9.Value = odr["PACKAGE_PROC10_NOOFSTAY"].ToString();
                            //hidPackage9_NoofStay_AP.Value = odr["PACKAGE_PROC10_NOOFSTAY"].ToString();
                        }
                        else
                        {
                            lblPackage9_SubTotal_AP.Text = odr["PACKAGE_RATE10"].ToString();
                        }
                        hidPackage9_NoofStay_AP.Value = odr["PACKAGE_PROC10_NOOFSTAY_FLAG"].ToString();
                        if (odr["PACKAGE_PRO_NOOFSTAY_FLAG"].ToString().ToLower() == "yes")
                        {
                            txtPackage9_Count_AP.Enabled = true;
                        }
                        else
                        {
                            txtPackage9_Count_AP.Enabled = false;
                        }
                    }
                    //package 11
                    if (odr["PACKAGE_PROC11"].ToString().Length > 0)
                    {
                        //TR_Package11.Visible = true;
                        TxtPackage10_AP.Text = odr["PACKAGE_PROC11"].ToString();

                        DdlPackageRat10_AP.Items.Insert(0, "Select");
                        DdlPackageRat10_AP.Items.Insert(1, odr["PACKAGE_RATE11"].ToString());
                        if (DdlPackageRat10_AP.Items.FindByValue(odr["PACKAGE_RATE11"].ToString()) != null)
                        {
                            DdlPackageRat10_AP.Items.FindByValue(odr["PACKAGE_RATE11"].ToString()).Selected = true;
                        }
                        TxtSelrate10_AP.Value = odr["PACKAGE_RATE11"].ToString();
                        lblPackage10_SubTotal_AP.Text = odr["PACKAGE_PROC11_SUB_TOTAL"].ToString();

                        string noofstayhdn11 = odr["PACKAGE_PROC11_NOOFSTAY_COUNT"].ToString();//objdal.Getnoofstay(TxtPackage10.Text.Trim());
                        string[] noofstaycount11 = noofstayhdn11.Split('|');
                        txtPackage10_Count_AP.DataSource = noofstaycount11;
                        txtPackage10_Count_AP.DataBind();

                        if (txtPackage10_Count_AP.Items.FindByValue(odr["PACKAGE_PROC11_NOOFSTAY"].ToString()) != null)
                        {
                            txtPackage10_Count_AP.Items.FindByValue(odr["PACKAGE_PROC11_NOOFSTAY"].ToString()).Selected = true;
                            txtHidstay10.Value = odr["PACKAGE_PROC11_NOOFSTAY"].ToString();
                            //hidPackage10_NoofStay_AP.Value = odr["PACKAGE_PROC11_NOOFSTAY"].ToString();
                        }
                        else
                        {
                            lblPackage10_SubTotal_AP.Text = odr["PACKAGE_RATE11"].ToString();
                        }
                        hidPackage10_NoofStay_AP.Value = odr["PACKAGE_PROC11_NOOFSTAY_FLAG"].ToString();
                        if (odr["PACKAGE_PRO_NOOFSTAY_FLAG"].ToString().ToLower() == "yes")
                        {
                            txtPackage10_Count_AP.Enabled = true;
                        }
                        else
                        {
                            txtPackage10_Count_AP.Enabled = false;
                        }
                    }
                    //package 12
                    if (odr["PACKAGE_PROC12"].ToString().Length > 0)
                    {
                        //TR_Package12.Visible = true;
                        TxtPackage11_AP.Text = odr["PACKAGE_PROC12"].ToString();

                        DdlPackageRat11_AP.Items.Insert(0, "Select");
                        DdlPackageRat11_AP.Items.Insert(1, odr["PACKAGE_RATE12"].ToString());
                        if (DdlPackageRat11_AP.Items.FindByValue(odr["PACKAGE_RATE12"].ToString()) != null)
                        {
                            DdlPackageRat11_AP.Items.FindByValue(odr["PACKAGE_RATE12"].ToString()).Selected = true;
                        }
                        TxtSelrate11_AP.Value = odr["PACKAGE_RATE12"].ToString();
                        lblPackage11_SubTotal_AP.Text = odr["PACKAGE_PROC12_SUB_TOTAL"].ToString();

                        string noofstayhdn12 = odr["PACKAGE_PROC12_NOOFSTAY_COUNT"].ToString();//objdal.Getnoofstay(TxtPackage11.Text.Trim());
                        string[] noofstaycount12 = noofstayhdn12.Split('|');
                        txtPackage11_Count_AP.DataSource = noofstaycount12;
                        txtPackage11_Count_AP.DataBind();

                        if (txtPackage11_Count_AP.Items.FindByValue(odr["PACKAGE_PROC12_NOOFSTAY"].ToString()) != null)
                        {
                            txtPackage11_Count_AP.Items.FindByValue(odr["PACKAGE_PROC12_NOOFSTAY"].ToString()).Selected = true;
                            txtHidstay11.Value = odr["PACKAGE_PROC12_NOOFSTAY"].ToString();
                            //hidPackage11_NoofStay_AP.Value = odr["PACKAGE_PROC12_NOOFSTAY"].ToString();
                        }
                        else
                        {
                            lblPackage11_SubTotal_AP.Text = odr["PACKAGE_RATE12"].ToString();
                        }
                        hidPackage11_NoofStay_AP.Value = odr["PACKAGE_PROC12_NOOFSTAY_FLAG"].ToString();
                        if (odr["PACKAGE_PRO_NOOFSTAY_FLAG"].ToString().ToLower() == "yes")
                        {
                            txtPackage11_Count_AP.Enabled = true;
                        }
                        else
                        {
                            txtPackage11_Count_AP.Enabled = false;
                        }
                    }
                    //package 13
                    if (odr["PACKAGE_PROC13"].ToString().Length > 0)
                    {
                        //TR_Package13.Visible = true;
                        TxtPackage12_AP.Text = odr["PACKAGE_PROC13"].ToString();

                        DdlPackageRat12_AP.Items.Insert(0, "Select");
                        DdlPackageRat12_AP.Items.Insert(1, odr["PACKAGE_RATE13"].ToString());
                        if (DdlPackageRat12_AP.Items.FindByValue(odr["PACKAGE_RATE13"].ToString()) != null)
                        {
                            DdlPackageRat12_AP.Items.FindByValue(odr["PACKAGE_RATE13"].ToString()).Selected = true;
                        }
                        TxtSelrate12_AP.Value = odr["PACKAGE_RATE13"].ToString();
                        lblPackage12_SubTotal_AP.Text = odr["PACKAGE_PROC13_SUB_TOTAL"].ToString();

                        string noofstayhdn13 = odr["PACKAGE_PROC13_NOOFSTAY_COUNT"].ToString();//objdal.Getnoofstay(TxtPackage12.Text.Trim());
                        string[] noofstaycount13 = noofstayhdn13.Split('|');
                        txtPackage12_Count_AP.DataSource = noofstaycount13;
                        txtPackage12_Count_AP.DataBind();

                        if (txtPackage12_Count_AP.Items.FindByValue(odr["PACKAGE_PROC13_NOOFSTAY"].ToString()) != null)
                        {
                            txtPackage12_Count_AP.Items.FindByValue(odr["PACKAGE_PROC13_NOOFSTAY"].ToString()).Selected = true;
                            txtHidstay12.Value = odr["PACKAGE_PROC13_NOOFSTAY"].ToString();
                            //hidPackage12_NoofStay_AP.Value = odr["PACKAGE_PROC13_NOOFSTAY"].ToString();
                        }
                        else
                        {
                            lblPackage12_SubTotal_AP.Text = odr["PACKAGE_RATE13"].ToString();
                        }
                        hidPackage12_NoofStay_AP.Value = odr["PACKAGE_PROC13_NOOFSTAY_FLAG"].ToString();
                        if (odr["PACKAGE_PRO_NOOFSTAY_FLAG"].ToString().ToLower() == "yes")
                        {
                            txtPackage12_Count_AP.Enabled = true;
                        }
                        else
                        {
                            txtPackage12_Count_AP.Enabled = false;
                        }
                    }

                    //package 14
                    if (odr["PACKAGE_PROC14"].ToString().Length > 0)
                    {
                        //TR_Package14.Visible = true;
                        TxtPackage13_AP.Text = odr["PACKAGE_PROC14"].ToString();

                        DdlPackageRat13_AP.Items.Insert(0, "Select");
                        DdlPackageRat13_AP.Items.Insert(1, odr["PACKAGE_RATE14"].ToString());
                        if (DdlPackageRat13_AP.Items.FindByValue(odr["PACKAGE_RATE14"].ToString()) != null)
                        {
                            DdlPackageRat13_AP.Items.FindByValue(odr["PACKAGE_RATE14"].ToString()).Selected = true;
                        }
                        TxtSelrate13_AP.Value = odr["PACKAGE_RATE14"].ToString();
                        lblPackage13_SubTotal_AP.Text = odr["PACKAGE_PROC14_SUB_TOTAL"].ToString();

                        string noofstayhdn14 = odr["PACKAGE_PROC14_NOOFSTAY_COUNT"].ToString();//objdal.Getnoofstay(TxtPackage13.Text.Trim());
                        string[] noofstaycount14 = noofstayhdn14.Split('|');
                        txtPackage13_Count_AP.DataSource = noofstaycount14;
                        txtPackage13_Count_AP.DataBind();

                        if (txtPackage13_Count_AP.Items.FindByValue(odr["PACKAGE_PROC14_NOOFSTAY"].ToString()) != null)
                        {
                            txtPackage13_Count_AP.Items.FindByValue(odr["PACKAGE_PROC14_NOOFSTAY"].ToString()).Selected = true;
                            txtHidstay13.Value = odr["PACKAGE_PROC14_NOOFSTAY"].ToString();
                            //hidPackage13_NoofStay_AP.Value = odr["PACKAGE_PROC14_NOOFSTAY"].ToString();
                        }
                        else
                        {
                            lblPackage13_SubTotal_AP.Text = odr["PACKAGE_RATE14"].ToString();
                        }
                        hidPackage13_NoofStay_AP.Value = odr["PACKAGE_PROC14_NOOFSTAY_FLAG"].ToString();
                        if (odr["PACKAGE_PRO_NOOFSTAY_FLAG"].ToString().ToLower() == "yes")
                        {
                            txtPackage13_Count_AP.Enabled = true;
                        }
                        else
                        {
                            txtPackage13_Count_AP.Enabled = false;
                        }
                    }

                    //package 15
                    if (odr["PACKAGE_PROC15"].ToString().Length > 0)
                    {
                        //TR_Package15.Visible = true;
                        TxtPackage14_AP.Text = odr["PACKAGE_PROC15"].ToString();

                        DdlPackageRat14_AP.Items.Insert(0, "Select");
                        DdlPackageRat14_AP.Items.Insert(1, odr["PACKAGE_RATE15"].ToString());
                        if (DdlPackageRat14_AP.Items.FindByValue(odr["PACKAGE_RATE15"].ToString()) != null)
                        {
                            DdlPackageRat14_AP.Items.FindByValue(odr["PACKAGE_RATE15"].ToString()).Selected = true;
                        }
                        TxtSelrate14_AP.Value = odr["PACKAGE_RATE15"].ToString();
                        lblPackage14_SubTotal_AP.Text = odr["PACKAGE_PROC15_SUB_TOTAL"].ToString();

                        string noofstayhdn15 = odr["PACKAGE_PROC15_NOOFSTAY_COUNT"].ToString();//objdal.Getnoofstay(TxtPackage14.Text.Trim());
                        string[] noofstaycount15 = noofstayhdn15.Split('|');
                        txtPackage14_Count_AP.DataSource = noofstaycount15;
                        txtPackage14_Count_AP.DataBind();

                        if (txtPackage14_Count_AP.Items.FindByValue(odr["PACKAGE_PROC15_NOOFSTAY"].ToString()) != null)
                        {
                            txtPackage14_Count_AP.Items.FindByValue(odr["PACKAGE_PROC15_NOOFSTAY"].ToString()).Selected = true;
                            txtHidstay14.Value = odr["PACKAGE_PROC15_NOOFSTAY"].ToString();
                            //hidPackage14_NoofStay_AP.Value = odr["PACKAGE_PROC15_NOOFSTAY"].ToString();
                        }
                        else
                        {
                            lblPackage14_SubTotal_AP.Text = odr["PACKAGE_RATE15"].ToString();
                        }
                        hidPackage14_NoofStay_AP.Value = odr["PACKAGE_PROC15_NOOFSTAY_FLAG"].ToString();
                        if (odr["PACKAGE_PRO_NOOFSTAY_FLAG"].ToString().ToLower() == "yes")
                        {
                            txtPackage14_Count_AP.Enabled = true;
                        }
                        else
                        {
                            txtPackage14_Count_AP.Enabled = false;
                        }
                    }

                    //package 16
                    if (odr["PACKAGE_PROC16"].ToString().Length > 0)
                    {
                        //TR_Package16.Visible = true;
                        TxtPackage15_AP.Text = odr["PACKAGE_PROC16"].ToString();

                        DdlPackageRat15_AP.Items.Insert(0, "Select");
                        DdlPackageRat15_AP.Items.Insert(1, odr["PACKAGE_RATE16"].ToString());
                        if (DdlPackageRat15_AP.Items.FindByValue(odr["PACKAGE_RATE16"].ToString()) != null)
                        {
                            DdlPackageRat15_AP.Items.FindByValue(odr["PACKAGE_RATE16"].ToString()).Selected = true;
                        }
                        TxtSelrate15_AP.Value = odr["PACKAGE_RATE16"].ToString();
                        lblPackage15_SubTotal_AP.Text = odr["PACKAGE_PROC16_SUB_TOTAL"].ToString();

                        string noofstayhdn16 = odr["PACKAGE_PROC16_NOOFSTAY_COUNT"].ToString();//objdal.Getnoofstay(TxtPackage15.Text.Trim());
                        string[] noofstaycount16 = noofstayhdn16.Split('|');
                        txtPackage15_Count_AP.DataSource = noofstaycount16;
                        txtPackage15_Count_AP.DataBind();

                        if (txtPackage15_Count_AP.Items.FindByValue(odr["PACKAGE_PROC16_NOOFSTAY"].ToString()) != null)
                        {
                            txtPackage15_Count_AP.Items.FindByValue(odr["PACKAGE_PROC16_NOOFSTAY"].ToString()).Selected = true;
                            txtHidstay15.Value = odr["PACKAGE_PROC16_NOOFSTAY"].ToString();
                            //hidPackage15_NoofStay_AP.Value = odr["PACKAGE_PROC16_NOOFSTAY"].ToString();
                        }
                        else
                        {
                            lblPackage15_SubTotal_AP.Text = odr["PACKAGE_RATE16"].ToString();
                        }
                        hidPackage15_NoofStay_AP.Value = odr["PACKAGE_PROC16_NOOFSTAY_FLAG"].ToString();
                        if (odr["PACKAGE_PRO_NOOFSTAY_FLAG"].ToString().ToLower() == "yes")
                        {
                            txtPackage15_Count_AP.Enabled = true;
                        }
                        else
                        {
                            txtPackage15_Count_AP.Enabled = false;
                        }
                    }

                    //package 17
                    if (odr["PACKAGE_PROC17"].ToString().Length > 0)
                    {
                        //TR_Package17.Visible = true;
                        TxtPackage16_AP.Text = odr["PACKAGE_PROC17"].ToString();

                        DdlPackageRat16_AP.Items.Insert(0, "Select");
                        DdlPackageRat16_AP.Items.Insert(1, odr["PACKAGE_RATE17"].ToString());
                        if (DdlPackageRat16_AP.Items.FindByValue(odr["PACKAGE_RATE17"].ToString()) != null)
                        {
                            DdlPackageRat16_AP.Items.FindByValue(odr["PACKAGE_RATE17"].ToString()).Selected = true;
                        }
                        TxtSelrate16_AP.Value = odr["PACKAGE_RATE17"].ToString();
                        lblPackage16_SubTotal_AP.Text = odr["PACKAGE_PROC17_SUB_TOTAL"].ToString();

                        string noofstayhdn17 = odr["PACKAGE_PROC17_NOOFSTAY_COUNT"].ToString();//objdal.Getnoofstay(TxtPackage16.Text.Trim());
                        string[] noofstaycount17 = noofstayhdn17.Split('|');
                        txtPackage16_Count_AP.DataSource = noofstaycount17;
                        txtPackage16_Count_AP.DataBind();

                        if (txtPackage16_Count_AP.Items.FindByValue(odr["PACKAGE_PROC17_NOOFSTAY"].ToString()) != null)
                        {
                            txtPackage16_Count_AP.Items.FindByValue(odr["PACKAGE_PROC17_NOOFSTAY"].ToString()).Selected = true;
                            txtHidstay16.Value = odr["PACKAGE_PROC17_NOOFSTAY"].ToString();
                            //hidPackage16_NoofStay_AP.Value = odr["PACKAGE_PROC17_NOOFSTAY"].ToString();
                        }
                        else
                        {
                            lblPackage16_SubTotal_AP.Text = odr["PACKAGE_RATE17"].ToString();
                        }
                        hidPackage16_NoofStay_AP.Value = odr["PACKAGE_PROC17_NOOFSTAY_FLAG"].ToString();
                        if (odr["PACKAGE_PRO_NOOFSTAY_FLAG"].ToString().ToLower() == "yes")
                        {
                            txtPackage16_Count_AP.Enabled = true;
                        }
                        else
                        {
                            txtPackage16_Count_AP.Enabled = false;
                        }
                    }

                    //package 18
                    if (odr["PACKAGE_PROC18"].ToString().Length > 0)
                    {
                        //TR_Package18.Visible = true;
                        TxtPackage17_AP.Text = odr["PACKAGE_PROC18"].ToString();

                        DdlPackageRat17_AP.Items.Insert(0, "Select");
                        DdlPackageRat17_AP.Items.Insert(1, odr["PACKAGE_RATE18"].ToString());
                        if (DdlPackageRat17_AP.Items.FindByValue(odr["PACKAGE_RATE18"].ToString()) != null)
                        {
                            DdlPackageRat17_AP.Items.FindByValue(odr["PACKAGE_RATE18"].ToString()).Selected = true;
                        }
                        TxtSelrate17_AP.Value = odr["PACKAGE_RATE18"].ToString();
                        lblPackage17_SubTotal_AP.Text = odr["PACKAGE_PROC18_SUB_TOTAL"].ToString();

                        string noofstayhdn18 = odr["PACKAGE_PROC18_NOOFSTAY_COUNT"].ToString();//objdal.Getnoofstay(TxtPackage17.Text.Trim());
                        string[] noofstaycount18 = noofstayhdn18.Split('|');
                        txtPackage17_Count_AP.DataSource = noofstaycount18;
                        txtPackage17_Count_AP.DataBind();

                        if (txtPackage17_Count_AP.Items.FindByValue(odr["PACKAGE_PROC18_NOOFSTAY"].ToString()) != null)
                        {
                            txtPackage17_Count_AP.Items.FindByValue(odr["PACKAGE_PROC18_NOOFSTAY"].ToString()).Selected = true;
                            txtHidstay17.Value = odr["PACKAGE_PROC18_NOOFSTAY"].ToString();
                            //hidPackage17_NoofStay_AP.Value = odr["PACKAGE_PROC18_NOOFSTAY"].ToString();
                        }
                        else
                        {
                            lblPackage17_SubTotal_AP.Text = odr["PACKAGE_RATE18"].ToString();
                        }
                        hidPackage17_NoofStay_AP.Value = odr["PACKAGE_PROC18_NOOFSTAY_FLAG"].ToString();
                        if (odr["PACKAGE_PRO_NOOFSTAY_FLAG"].ToString().ToLower() == "yes")
                        {
                            txtPackage17_Count_AP.Enabled = true;
                        }
                        else
                        {
                            txtPackage17_Count_AP.Enabled = false;
                        }
                    }

                    //package 19
                    if (odr["PACKAGE_PROC19"].ToString().Length > 0)
                    {
                        //TR_Package19.Visible = true;
                        TxtPackage18_AP.Text = odr["PACKAGE_PROC19"].ToString();

                        DdlPackageRat18_AP.Items.Insert(0, "Select");
                        DdlPackageRat18_AP.Items.Insert(1, odr["PACKAGE_RATE19"].ToString());
                        if (DdlPackageRat18_AP.Items.FindByValue(odr["PACKAGE_RATE19"].ToString()) != null)
                        {
                            DdlPackageRat18_AP.Items.FindByValue(odr["PACKAGE_RATE19"].ToString()).Selected = true;
                        }
                        TxtSelrate18_AP.Value = odr["PACKAGE_RATE19"].ToString();
                        lblPackage18_SubTotal_AP.Text = odr["PACKAGE_PROC19_SUB_TOTAL"].ToString();

                        string noofstayhdn19 = odr["PACKAGE_PROC19_NOOFSTAY_COUNT"].ToString();//objdal.Getnoofstay(TxtPackage18.Text.Trim());
                        string[] noofstaycount19 = noofstayhdn19.Split('|');
                        txtPackage18_Count_AP.DataSource = noofstaycount19;
                        txtPackage18_Count_AP.DataBind();

                        if (txtPackage18_Count_AP.Items.FindByValue(odr["PACKAGE_PROC19_NOOFSTAY"].ToString()) != null)
                        {
                            txtPackage18_Count_AP.Items.FindByValue(odr["PACKAGE_PROC19_NOOFSTAY"].ToString()).Selected = true;
                            txtHidstay18.Value = odr["PACKAGE_PROC19_NOOFSTAY"].ToString();
                            //hidPackage18_NoofStay_AP.Value = odr["PACKAGE_PROC19_NOOFSTAY"].ToString();
                        }
                        else
                        {
                            lblPackage18_SubTotal_AP.Text = odr["PACKAGE_RATE19"].ToString();
                        }
                        hidPackage18_NoofStay_AP.Value = odr["PACKAGE_PROC19_NOOFSTAY_FLAG"].ToString();
                        if (odr["PACKAGE_PRO_NOOFSTAY_FLAG"].ToString().ToLower() == "yes")
                        {
                            txtPackage18_Count_AP.Enabled = true;
                        }
                        else
                        {
                            txtPackage18_Count_AP.Enabled = false;
                        }
                    }

                    //package 19
                    if (odr["PACKAGE_PROC19"].ToString().Length > 0)
                    {
                        //TR_Package19.Visible = true;
                        TxtPackage19_AP.Text = odr["PACKAGE_PROC19"].ToString();

                        DdlPackageRat19_AP.Items.Insert(0, "Select");
                        DdlPackageRat19_AP.Items.Insert(1, odr["PACKAGE_RATE19"].ToString());
                        if (DdlPackageRat19_AP.Items.FindByValue(odr["PACKAGE_RATE19"].ToString()) != null)
                        {
                            DdlPackageRat19_AP.Items.FindByValue(odr["PACKAGE_RATE19"].ToString()).Selected = true;
                        }
                        TxtSelrate19_AP.Value = odr["PACKAGE_RATE19"].ToString();
                        lblPackage19_SubTotal_AP.Text = odr["PACKAGE_PROC19_SUB_TOTAL"].ToString();

                        string noofstayhdn19 = odr["PACKAGE_PROC19_NOOFSTAY_COUNT"].ToString();//objdal.Getnoofstay(TxtPackage19.Text.Trim());
                        string[] noofstaycount19 = noofstayhdn19.Split('|');
                        txtPackage19_Count_AP.DataSource = noofstaycount19;
                        txtPackage19_Count_AP.DataBind();

                        if (txtPackage19_Count_AP.Items.FindByValue(odr["PACKAGE_PROC19_NOOFSTAY"].ToString()) != null)
                        {
                            txtPackage19_Count_AP.Items.FindByValue(odr["PACKAGE_PROC19_NOOFSTAY"].ToString()).Selected = true;
                            txtHidstay19.Value = odr["PACKAGE_PROC19_NOOFSTAY"].ToString();
                            //hidPackage19_NoofStay_AP.Value = odr["PACKAGE_PROC19_NOOFSTAY"].ToString();
                        }
                        else
                        {
                            lblPackage19_SubTotal_AP.Text = odr["PACKAGE_RATE19"].ToString();
                        }
                        hidPackage19_NoofStay_AP.Value = odr["PACKAGE_PROC19_NOOFSTAY_FLAG"].ToString();
                        if (odr["PACKAGE_PRO_NOOFSTAY_FLAG"].ToString().ToLower() == "yes")
                        {
                            txtPackage19_Count_AP.Enabled = true;
                        }
                        else
                        {
                            txtPackage19_Count_AP.Enabled = false;
                        }
                    }
                }

                double totalPackageRate_AP = 0;
                TextBox[] lblSubTotalCtrl_AP = new TextBox[] { lblPackage_SubTotal_AP, lblPackage1_SubTotal_AP, lblPackage2_SubTotal_AP, lblPackage3_SubTotal_AP, lblPackage4_SubTotal_AP, lblPackage5_SubTotal_AP, lblPackage6_SubTotal_AP, lblPackage7_SubTotal_AP, lblPackage8_SubTotal_AP, lblPackage9_SubTotal_AP, lblPackage10_SubTotal_AP, lblPackage11_SubTotal_AP, lblPackage12_SubTotal_AP, lblPackage13_SubTotal_AP, lblPackage14_SubTotal_AP, lblPackage15_SubTotal_AP, lblPackage16_SubTotal_AP, lblPackage17_SubTotal_AP, lblPackage18_SubTotal_AP, lblPackage19_SubTotal_AP };
                for (int i = 0; i < lblSubTotalCtrl_AP.Length; i++)
                {
                    totalPackageRate_AP += !String.IsNullOrEmpty(lblSubTotalCtrl_AP[i].Text) ? Convert.ToDouble(lblSubTotalCtrl_AP[i].Text) : 0;
                }
                txttcost_AP.Value = Convert.ToString(totalPackageRate_AP);


                if (odr["PACKAGEAPL_PROC1"].ToString().Length > 2)
                {
                    ChkPkgPayable1.Checked = true;
                }
                if (odr["PACKAGEAPL_PROC2"].ToString().Length > 2)
                {
                    ChkPkgPayable2.Checked = true;
                }
                if (odr["PACKAGEAPL_PROC3"].ToString().Length > 2)
                {
                    ChkPkgPayable3.Checked = true;
                }
                if (odr["PACKAGEAPL_PROC4"].ToString().Length > 2)
                {
                    ChkPkgPayable4.Checked = true;
                }
                if (odr["PACKAGEAPL_PROC5"].ToString().Length > 2)
                {
                    ChkPkgPayable5.Checked = true;
                }
               /* if (odr["PACKAGEAPL_PROC6"].ToString().Length > 2)
                {
                    ChkPkgPayable6.Checked = true;
                }
                if (odr["PACKAGEAPL_PROC7"].ToString().Length > 2)
                {
                    ChkPkgPayable7.Checked = true;
                }
                if (odr["PACKAGEAPL_PROC8"].ToString().Length > 2)
                {
                    ChkPkgPayable8.Checked = true;
                }
                if (odr["PACKAGEAPL_PROC9"].ToString().Length > 2)
                {
                    ChkPkgPayable9.Checked = true;
                }
                if (odr["PACKAGEAPL_PROC10"].ToString().Length > 2)
                {
                    ChkPkgPayable10.Checked = true;
                }
                if (odr["PACKAGEAPL_PROC11"].ToString().Length > 2)
                {
                    ChkPkgPayable11.Checked = true;
                }
                if (odr["PACKAGEAPL_PROC12"].ToString().Length > 2)
                {
                    ChkPkgPayable12.Checked = true;
                }
                if (odr["PACKAGEAPL_PROC13"].ToString().Length > 2)
                {
                    ChkPkgPayable13.Checked = true;
                }
                if (odr["PACKAGEAPL_PROC14"].ToString().Length > 2)
                {
                    ChkPkgPayable14.Checked = true;
                }
                if (odr["PACKAGEAPL_PROC15"].ToString().Length > 2)
                {
                    ChkPkgPayable15.Checked = true;
                }
                if (odr["PACKAGEAPL_PROC16"].ToString().Length > 2)
                {
                    ChkPkgPayable16.Checked = true;
                }
                if (odr["PACKAGEAPL_PROC17"].ToString().Length > 2)
                {
                    ChkPkgPayable17.Checked = true;
                }
                if (odr["PACKAGEAPL_PROC18"].ToString().Length > 2)
                {
                    ChkPkgPayable18.Checked = true;
                }
                if (odr["PACKAGEAPL_PROC19"].ToString().Length > 2)
                {
                    ChkPkgPayable19.Checked = true;
                }
                if (odr["PACKAGEAPL_PROC20"].ToString().Length > 2)
                {
                    ChkPkgPayable20.Checked = true;
                }*/

                string assinedtime = odr["ASSIGNEDTIME1"].ToString();
                if (assinedtime.Length > 3)
                {
                    LblAssignDocRem.Text = odr["ASSIGNED_REMARKS"].ToString();
                    LblAssignedDoc.Text = odr["ASSIGNED_DOCTOR"].ToString();
                    LblAssignedBy.Text = odr["ASSIGNEDBY"].ToString();
                    LblAssignedOn.Text = assinedtime;
                }
                else
                {
                    TR_fieldDoc2.Visible = false;
                    TR_fieldDoc3.Visible = false;
                }


                string reporttime = odr["REPORTTIME1"].ToString();
                LblDischargeType.Text = odr["DISCHARGE_TYPE"].ToString();
                if (reporttime.Length > 3)
                {
                    string buff = Convert.ToString(odr["FIELD_REPORT"]);
                    ViewState["FIELD_REPORT"] = buff;
                    LBFieldReport.Text = buff;

                    LblFieldRem.Text = odr["Field_REMARKS"].ToString();
                    LblFieldDoctor.Text = odr["FIELD_DOCTOR"].ToString();
                    LblReoprtTime.Text = reporttime;

                    BtnFieldVisit.Visible = false;
                }
                else
                {
                    TR_fieldDoc.Visible = false;
                    TR_fieldDoc1.Visible = false;
                }


                if (odr["MOVETO_MM"].ToString().ToLower().Equals("yes"))
                {
                    btnM_and_M.Visible = false;
                }
                ClaimHistoryTableBO objClaimHistoryTableBO = new ClaimHistoryTableBO();
                objClaimHistoryTableBO = objClaimsBAL.GetSelectedClaimHistoryData(refno, ViewState["hid"].ToString());
                if (objClaimHistoryTableBO != null)
                {
                    lbldoctor1.Text = objClaimHistoryTableBO.TREATDOCTOR1;
                    lblDocDesign1.Text = objClaimHistoryTableBO.TREATDOCTOR_DESIGN1;
                    lblregistrationno1.Text = objClaimHistoryTableBO.DOCREGNO1;
                    lbldphone1.Text = objClaimHistoryTableBO.DOCPHNNO1;
                    lbldoctor2.Text = objClaimHistoryTableBO.TREATDOCTOR2;
                    lblDocDesign2.Text = objClaimHistoryTableBO.TREATDOCTOR_DESIGN2;
                    lblregistrationno2.Text = objClaimHistoryTableBO.DOCREGNO2;
                    lbldphone2.Text = objClaimHistoryTableBO.DOCPHNNO2;
                    lbldoctor3.Text = objClaimHistoryTableBO.TREATDOCTOR3;
                    lblDocDesign3.Text = objClaimHistoryTableBO.TREATDOCTOR_DESIGN3;
                    lblregistrationno3.Text = objClaimHistoryTableBO.DOCREGNO3;
                    lbldphone3.Text = objClaimHistoryTableBO.DOCPHNNO3;
                    lblHighendDrug.Text = objClaimHistoryTableBO.HIGHENDDRUG;
                    lblInvestigation.Text = objClaimHistoryTableBO.INVESTIGATION;
                }
                ViewState["DISCHARGE_FILE"] = objClaimHistoryTableBO.DISCHARGE_FILE;
                ViewState["DISCHARGE_REMARKS"] = objClaimHistoryTableBO.DISCHARGE_REMARKS;
                if (objClaimHistoryTableBO.DISCHARGE_CONFIRM.Equals("Y"))
                {
                    chkDischargeConfirm.Checked = true;
                    chkDischargeConfirm.Enabled = false;
                }
                FillClaimsUploadGridView();
                FillClaimsUploadVediosGridView();

                string strRcardno = cardno;
                string strURN = tpaid;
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

                    cachekey = "PISEnable_" + entitycode;
                    if (Cache[cachekey] == null)
                    {
                        objEnablePayerValidatorRoleBAL.isPayerPlatformEnable(entitycode);
                    }

                    isPISEnable = (bool)Cache[cachekey];
                    if (isPISEnable)
                    {
                        PolicyId = objPolicyBAL.GetMemberPolicyProductId(strRcardno, strURN, entitycode);
                        strURN = TextBox4.Text;
                        displayPolicyPackageBuffer(entitycode, refno, strRcardno, strURN, PolicyId, "Y");
                    }
                    //displayPolicyPackageBuffer(entitycode, refno, strRcardno, strURN, cmchistnPolicyNo);
                }
            }
            if (userrole.Equals("Viewer"))
            {
                if (lnkCommteAppFile.Text.Length > 3)
                {
                    a_ppnhome.HRef = "../PPN/TPA/UI/TpaHighEndClaimInbox.aspx";
                }
            }
        }
        finally
        {
            objTpaClaimInfoBO = null;
            objClaimsBAL = null;
            objHelperBAL = null;
            objEnablePayerValidatorRoleBAL = null;

            if (commonviewdt != null)
            {
                commonviewdt.Dispose();
            }
            if (TPAhistoryDataTable != null)
            {
                TPAhistoryDataTable.Dispose();
            }
            if (cghsdt != null)
            {
                cghsdt.Dispose();
            }
            if (getdt != null)
            {
                getdt.Dispose();
            }
        }

    }

    private void insertresponsedetails()
    {
        string pmjayDateFormat = "yyyy-MM-dd HH:mm:ss";
        string trnDate = DateTime.Now.ToString(pmjayDateFormat);
        objClaimsBAL = new ClaimsBAL();
        objEnablePayerValidatorRoleBAL = new EnablePayerValidatorRoleBAL();
        objExtendedClaimsBO = new ExtendedClaimsBO();
        objTPADetailsBO = new TPADetailsBO();
        objClaimsBAL = new ClaimsBAL();
        NewEntityBAL entityBAL = new NewEntityBAL();
        DataTable getDT = null;

        string entitycode = Convert.ToString(Session["entitycode"]);
        bool flag = true;
        bool emailSend = false;
        string pisEnable_flag = "N";
        string refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
        string status = ddlstatus.SelectedItem.Text.ToString();
        string userid = Session["userid"].ToString();
        string TPACode = Session["entityCode"].ToString();
        DateTime dt = Convert.ToDateTime(DateTime.Now);

        bool ispackageAllowProcess = true;
        string cachekeyPCAC = "PCAC_MasterData";
        string strMasterTypeData = "";
        DataTable dtMasterType;
        double dblBalAmount = 0;
        double dblAppAmount = 0;
        bool isProcessed = false;
        bool isValidated = false;
        try
        {
            getDT = new DataTable();
            getDT = objClaimsBAL.GetTPADetails(refno);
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
            if (isProcessed)
            {
                if (IsValid)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Case is not Validated.');", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Request has already been processed.');", true);
                }
            }
            else
            {
                if (ddlstatus.SelectedIndex == 0 || status.Trim().Length == 0)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please select a Claim Status.');", true);
                }
                else
                {
                    if ((ddlstatus.SelectedItem.Text.Trim() == "NEED MORE INFO") || (ddlstatus.SelectedItem.Text.Trim() == "DENIED") || (ddlstatus.SelectedItem.Text.Trim() == "WAIT FOR PAYER APPROVAL"))
                    {
                        txtappamount.Text = "0";
                        txtappinwords.Value = "Zero Only";
                    }
                    if ((ddlstatus.SelectedItem.Text.Trim() == "APPROVED") || (ddlstatus.SelectedItem.Text.Trim() == "VALIDATED"))
                    {
                        decimal appamt = 0;
                        if (txtappamount.Text == "")
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter Approved/Enhanced Amount.');", true);
                            flag = false;
                        }
                        else
                        {
                            long result;
                            decimal result1 = 0;
                            decimal balamt = 0;//Added by Nithya on 21/09/2015 - Remaining Amount Validation
                            if (Int64.TryParse(txtappamount.Text.Trim(), out result))
                            {
                                appamt = Convert.ToDecimal(txtappamount.Text);
                                if (appamt <= 0)
                                {
                                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Approved/Enhanced Amount should be greater than 0.');", true);
                                    flag = false;
                                }
                                else if (Decimal.TryParse(TextBox163.Text.Trim(), out result1))
                                {
                                    if (appamt > result1)
                                    {
                                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Approved Amount cannot Exceed the Requested Amount.');", true);
                                        flag = false;
                                    }
                                }
                                if (Decimal.TryParse(lblPkgBuffer.Text.Trim(), out balamt)) //Added by Nithya on 21/09/2015 - Remaining Amount Validation
                                {
                                    if (appamt > balamt)
                                    {
                                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Approved Amount cannot Exceed the Remaining Amount.');", true);
                                        flag = false;
                                    }
                                }
                                decimal preauthamt = 0;
                                if (Decimal.TryParse(lblpreauthamt.Text.Trim(), out preauthamt)) //Added by Nithya on 4/10/2017 - highend approved amount validation
                                {
                                    //Added by Nithya on 3/6/2021 - covid package yes
                                    bool isStay = false;
                                    HtmlInputHidden[] hidStay = new HtmlInputHidden[] { hidPackage_NoofStay, hidPackage1_NoofStay, hidPackage2_NoofStay, hidPackage3_NoofStay, hidPackage4_NoofStay };
                                    for (int i = 0; i < hidStay.Length; i++)
                                    {
                                        if (hidStay[i].Value.ToLower().Trim().Equals("yes"))
                                        {
                                            isStay = true;
                                            break;
                                        }
                                    }

                                    if (preauthamt > 0 && appamt > 0 && appamt > preauthamt && isStay == false)
                                    {
                                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Approved Amount Cannot Exceed The Preauth Amount.');", true);
                                        flag = false;
                                    }
                                }

                                string cachekey = "PISEnable_" + entitycode;
                                if (Cache[cachekey] == null)
                                {
                                    objEnablePayerValidatorRoleBAL.isPayerPlatformEnable(entitycode);
                                }
                                bool isPISEnable = (bool)Cache[cachekey];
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
                                                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Approved Amount cannot Exceed the Remaining Amount.');", true);
                                                flag = false;
                                            }
                                            else if ((validMember_policy.Contains("No")) || (validMember_policy.Contains("Expired")))
                                            {
                                                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('You Cannot Approve This Case as Member is Invalid or Policy Expired.');", true);
                                                flag = false;
                                            }
                                        }
                                    }
                                }
                            }
                            else
                            {
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter Approved/Enhanced Amount In Numbers.');", true);
                                flag = false;
                            }
                        }
                    }
                    if (flag)
                    {
                        try
                        {

                            string[] txtbox = new string[] { TextBox166.Text, TextBox167.Text, TextBox168.Text, TextBox169.Text, TextBox170.Text, TextBox171.Text, TextBox172.Text, TextBox173.Text, TextBox174.Text, TextBox175.Text, TextBox176.Text, TextBox177.Text, TextBox178.Text, TextBox179.Text, TextBox180.Text, TextBox181.Text, TextBox182.Text, TextBox183.Text, TextBox184.Text, TextBox185.Text, TextBox186.Text, TextBox187.Text, TextBox188.Text, TextBox189.Text, TextBox190.Text, TextBox191.Text, TextBox192.Text, TextBox193.Text, TextBox194.Text, TextBox195.Text, TextBox196.Text, TextBox197.Text, TextBox198.Text, TextBox199.Text, TextBox200.Text, TextBox201.Text, TextBox202.Text, TextBox203.Text, TextBox204.Text, TextBox205.Text, TextBox206.Text, TextBox207.Text, TextBox208.Text, TextBox209.Text, TextBox210.Text, TextBox211.Text, TextBox212.Text, TextBox213.Text, TextBox214.Text, TextBox215.Text, TextBox216.Text, TextBox217.Text, TextBox218.Text, TextBox219.Text, TextBox220.Text, TextBox221.Text, TextBox222.Text, TextBox223.Text, TextBox224.Text, TextBox225.Text, TextBox226.Text, TextBox227.Text, TextBox228.Text, TextBox229.Text, TextBox230.Text, TextBox231.Text, TextBox232.Text, TextBox233.Text, TextBox234.Text, TextBox235.Text, TextBox236.Text, TextBox237.Text, TextBox238.Text, TextBox239.Text, TextBox240.Text, TextBox241.Text, TextBox242.Text, TextBox243.Text, TextBox244.Text, TextBox245.Text, TextBox246.Text, TextBox247.Text, TextBox248.Text, TextBox249.Text, TextBox250.Text, TextBox251.Text, TextBox252.Text, TextBox253.Text, TextBox254.Text, TextBox255.Text, TextBox256.Text, TextBox257.Text, TextBox258.Text, TextBox259.Text, TextBox260.Text, TextBox261.Text, TextBox262.Text, TextBox263.Text, TextBox264.Text, TextBox265.Text, TextBox266.Text, TextBox267.Text, TextBox268.Text, TextBox269.Text, TextBox270.Text, TextBox271.Text, TextBox272.Text, TextBox273.Text, TextBox274.Text, TextBox275.Text, TextBox276.Text, TextBox277.Text, TextBox278.Text, TextBox279.Text, TextBox280.Text, TextBox281.Text, TextBox282.Text, TextBox283.Text, TextBox284.Text, TextBox285.Text, TextBox286.Text, TextBox287.Text, TextBox288.Text, TextBox289.Text, TextBox290.Text, TextBox291.Text, TextBox292.Text, TextBox293.Text, TextBox294.Text, TextBox295.Text, TextBox296.Text, TextBox297.Text, TextBox298.Text, TextBox299.Text, TextBox300.Text, TextBox301.Text, TextBox302.Text, TextBox303.Text, TextBox304.Text, TextBox305.Text, TextBox306.Text, TextBox307.Text, TextBox308.Text, TextBox309.Text, TextBox310.Text, TextBox311.Text, TextBox312.Text, TextBox313.Text, TextBox314.Text, TextBox315.Text, TextBox316.Text, TextBox317.Text, TextBox318.Text, TextBox319.Text, TextBox320.Text, TextBox321.Text, TextBox322.Text, TextBox323.Text, TextBox324.Text, TextBox325.Text, TextBox326.Text, TextBox327.Text, TextBox328.Text, TextBox329.Text, TextBox330.Text, TextBox331.Text, TextBox332.Text, TextBox333.Text, TextBox334.Text, TextBox335.Text, TextBox336.Text, TextBox337.Text, TextBox338.Text, TextBox339.Text, TextBox340.Text, TextBox341.Text, TextBox342.Text, TextBox343.Text, TextBox344.Text, TextBox345.Text, TextBox346.Text, TextBox347.Text, TextBox348.Text, TextBox349.Text, TextBox350.Text, TextBox351.Text, TextBox352.Text, TextBox353.Text, TextBox354.Text, TextBox355.Text, TextBox356.Text, TextBox357.Text, TextBox358.Text, TextBox359.Text, TextBox360.Text, TextBox361.Text, TextBox362.Text, TextBox363.Text, TextBox364.Text, TextBox365.Text, TextBox366.Text, TextBox367.Text, TextBox368.Text, TextBox369.Text, TextBox370.Text, TextBox371.Text, TextBox372.Text, TextBox373.Text, TextBox374.Text, TextBox375.Text, TextBox376.Text, TextBox377.Text, TextBox378.Text };
                            string[] isconfirm = new string[] { Rbl72.SelectedItem.Text, Rbl73.SelectedItem.Text, Rbl74.SelectedItem.Text, Rbl75.SelectedItem.Text, Rbl76.SelectedItem.Text, Rbl77.SelectedItem.Text, Rbl78.SelectedItem.Text, Rbl79.SelectedItem.Text, Rbl80.SelectedItem.Text, Rbl81.SelectedItem.Text, Rbl82.SelectedItem.Text, Rbl83.SelectedItem.Text, Rbl84.SelectedItem.Text, Rbl85.SelectedItem.Text, Rbl86.SelectedItem.Text, Rbl87.SelectedItem.Text, Rbl88.SelectedItem.Text, Rbl89.SelectedItem.Text, Rbl90.SelectedItem.Text, Rbl91.SelectedItem.Text, Rbl92.SelectedItem.Text, Rbl93.SelectedItem.Text, Rbl94.SelectedItem.Text, Rbl95.SelectedItem.Text, Rbl96.SelectedItem.Text, Rbl97.SelectedItem.Text, Rbl98.SelectedItem.Text, Rbl99.SelectedItem.Text, Rbl100.SelectedItem.Text, Rbl101.SelectedItem.Text, Rbl102.SelectedItem.Text, Rbl103.SelectedItem.Text, Rbl104.SelectedItem.Text, Rbl105.SelectedItem.Text, Rbl106.SelectedItem.Text, Rbl107.SelectedItem.Text, Rbl108.SelectedItem.Text, Rbl109.SelectedItem.Text, Rbl110.SelectedItem.Text, Rbl111.SelectedItem.Text, Rbl112.SelectedItem.Text, Rbl113.SelectedItem.Text, Rbl114.SelectedItem.Text, Rbl115.SelectedItem.Text, Rbl116.SelectedItem.Text, Rbl117.SelectedItem.Text, Rbl118.SelectedItem.Text, Rbl119.SelectedItem.Text, Rbl120.SelectedItem.Text, Rbl121.SelectedItem.Text, Rbl122.SelectedItem.Text, Rbl123.SelectedItem.Text, Rbl124.SelectedItem.Text, Rbl125.SelectedItem.Text, Rbl126.SelectedItem.Text, Rbl127.SelectedItem.Text, Rbl128.SelectedItem.Text, Rbl129.SelectedItem.Text, Rbl130.SelectedItem.Text, Rbl131.SelectedItem.Text, Rbl132.SelectedItem.Text, Rbl133.SelectedItem.Text, Rbl134.SelectedItem.Text, Rbl135.SelectedItem.Text, Rbl136.SelectedItem.Text, Rbl137.SelectedItem.Text, Rbl138.SelectedItem.Text, Rbl139.SelectedItem.Text, Rbl140.SelectedItem.Text, Rbl141.SelectedItem.Text, Rbl142.SelectedItem.Text };

                            string payeremarks = "";

                            objTPADetailsBO.CLAIMAPPAMOUNT = txtappamount.Text.Trim();
                            if (status.Equals("WAIT FOR PAYER APPROVAL"))
                            {
                                objTPADetailsBO.CLAIMRESPSTATUS = null;

                            }
                            else
                            {
                                objTPADetailsBO.CLAIMRESPSTATUS = status;

                            }

                            objTPADetailsBO.CLAIMSTATUS = status;
                            objTPADetailsBO.CLAIMNUM = LBLauthNo.Text.Trim();
                            objTPADetailsBO.CLAIMAPPAMTINWORDS = txtappinwords.Value.Trim();
                            objTPADetailsBO.CLAIM_ROOMRENT = txtrrent.Value.Trim();
                            objTPADetailsBO.CLAIM_CAPDOCFEE = txtdfee.Value.Trim();
                            objTPADetailsBO.CLAIMAPPROVER = userid;
                            objTPADetailsBO.CLAIM_OTHERS = txtothers.Value.Trim();

                            string claimrem = txtaremarks.Value.Trim();
                            if (claimrem.Length > 500)
                            {
                                claimrem = claimrem.Substring(0, 500);
                            }
                            objTPADetailsBO.CLAIM_REMARKS = claimrem;


                            objExtendedClaimsBO.COPAYMNET = TextBox383.Text.Trim();

                            string pkgAppl = "";
                            if (ChkPkgPayable1.Checked)
                            {
                                pkgAppl = LblPackage1.Text.Trim();
                            }

                            objExtendedClaimsBO.PACKAGEAPL_PROC1 = pkgAppl;
                            objExtendedClaimsBO.PACKAGEAPL_RATE1 = TextBox382.Text.Trim();

                            pkgAppl = "";
                            if (ChkPkgPayable2.Checked)
                            {
                                pkgAppl = LblPackage2.Text.Trim();
                            }

                            objExtendedClaimsBO.PACKAGEAPL_PROC2 = pkgAppl;
                            objExtendedClaimsBO.PACKAGEAPL_RATE2 = TextBox382.Text.Trim();

                            pkgAppl = "";
                            if (ChkPkgPayable3.Checked)
                            {
                                pkgAppl = LblPackage3.Text.Trim();
                            }

                            objExtendedClaimsBO.PACKAGEAPL_PROC3 = pkgAppl;
                            objExtendedClaimsBO.PACKAGEAPL_RATE3 = TextBox382.Text.Trim();

                            pkgAppl = "";
                            if (ChkPkgPayable4.Checked)
                            {
                                pkgAppl = LblPackage4.Text.Trim();
                            }

                            objExtendedClaimsBO.PACKAGEAPL_PROC4 = pkgAppl;
                            objExtendedClaimsBO.PACKAGEAPL_RATE4 = TextBox382.Text.Trim();

                            pkgAppl = "";
                            if (ChkPkgPayable5.Checked)
                            {
                                pkgAppl = LblPackage5.Text.Trim();
                            }

                            objExtendedClaimsBO.PACKAGEAPL_PROC5 = pkgAppl;
                            objExtendedClaimsBO.PACKAGEAPL_RATE5 = TextBox382.Text.Trim();



                            objExtendedClaimsBO.PACKAGE_APL = TextBox382.Text.Trim();
                            objExtendedClaimsBO.CLAIMVAL_REMRKS = TxtValidation.Text.Trim();
                            objExtendedClaimsBO.REFNO = refno;

                            string claim_icuchargescap = TxtICUCap.Value.Trim();
                            string claim_medicinecap = txtmedicine.Value.Trim();
                            string claim_investigationcap = txticharge.Value.Trim();
                            string claim_surgeoncap = TxtSurgeonChargesCAP.Value.Trim();
                            string claim_asstsurgencap = TxtAsstSurgeonCAP.Value.Trim();
                            string claim_anesthesiacap = TxtAnesthesiaCAP.Value.Trim();
                            string claim_otcap = txtexpenCAP.Value.Trim();
                            string claim_durstaycap = TxtDurationCAP.Value.Trim();
                            string claim_otpkgcap = TxtOTPackageCAP.Value.Trim();

                            if (IsDouble(claim_icuchargescap))
                            {
                                objExtendedClaimsBO.CLAIM_ICUCHARGES_CAP = Convert.ToDouble(TxtICUCap.Value.Trim());
                            }
                            else
                            {
                                objExtendedClaimsBO.CLAIM_ICUCHARGES_CAP = 0;
                            }

                            if (IsDouble(claim_medicinecap))
                            {
                                objExtendedClaimsBO.CLAIM_MEDICINE_CAP = Convert.ToDouble(txtmedicine.Value.Trim());
                            }
                            else
                            {
                                objExtendedClaimsBO.CLAIM_MEDICINE_CAP = 0;
                            }
                            if (IsDouble(claim_investigationcap))
                            {
                                objExtendedClaimsBO.CLAIM_INVESTIGATION_CAP = Convert.ToDouble(txticharge.Value.Trim());
                            }
                            else
                            {
                                objExtendedClaimsBO.CLAIM_INVESTIGATION_CAP = 0;
                            }
                            if (IsDouble(claim_surgeoncap))
                            {
                                objExtendedClaimsBO.CLAIM_SURGEON_CAP = Convert.ToDouble(TxtSurgeonChargesCAP.Value.Trim());
                            }
                            else
                            {
                                objExtendedClaimsBO.CLAIM_SURGEON_CAP = 0;
                            }
                            if (IsDouble(claim_asstsurgencap))
                            {
                                objExtendedClaimsBO.CLAIM_ASSTSURGEON_CAP = Convert.ToDouble(TxtAsstSurgeonCAP.Value.Trim());

                            }
                            else
                            {
                                objExtendedClaimsBO.CLAIM_ASSTSURGEON_CAP = 0;
                            }
                            if (IsDouble(claim_anesthesiacap))
                            {
                                objExtendedClaimsBO.CLAIM_ANESTHESIA_CAP = Convert.ToDouble(TxtAnesthesiaCAP.Value.Trim());

                            }
                            else
                            {
                                objExtendedClaimsBO.CLAIM_ANESTHESIA_CAP = 0;
                            }
                            if (IsDouble(claim_otcap))
                            {
                                objExtendedClaimsBO.CLAIM_OT_CAP = Convert.ToDouble(txtexpenCAP.Value.Trim());

                            }
                            else
                            {
                                objExtendedClaimsBO.CLAIM_OT_CAP = 0;
                            }
                            if (IsDouble(claim_durstaycap))
                            {
                                objExtendedClaimsBO.CLAIM_DUR_STAY_CAP = Convert.ToDouble(TxtDurationCAP.Value.Trim());

                            }
                            else
                            {
                                objExtendedClaimsBO.CLAIM_DUR_STAY_CAP = 0;
                            }

                            if (IsDouble(claim_otpkgcap))
                            {
                                objExtendedClaimsBO.CLAIM_OT_PACKAGECAP = Convert.ToDouble(TxtOTPackageCAP.Value.Trim());

                            }
                            else
                            {
                                objExtendedClaimsBO.CLAIM_OT_PACKAGECAP = 0;
                            }

                            string iscopayment = TxtHidCopayment.Value.Trim();
                            string copaymenttype = "";
                            if (rbCopayType.SelectedIndex >= 0)
                            {
                                copaymenttype = rbCopayType.SelectedItem.Text;
                            }

                            string copayremarks = TxtCoPayRemarks.Text.Trim();
                            if (copayremarks.Length > 1000)
                            {
                                copayremarks = copayremarks.Substring(0, 1000);
                            }


                            objExtendedClaimsBO.CLAIM_COPAYMENT = iscopayment;
                            objExtendedClaimsBO.CLAIM_COPAYMENT_TYPE = copaymenttype;

                            string claim_copaymentperc = TxtCopayPercent.Value.Trim();
                            string claim_copaymentamt = txtHidAbsValue.Value.Trim();

                            if (IsDouble(claim_copaymentperc))
                            {
                                objExtendedClaimsBO.CLAIM_COPAYMENT_PERC = Convert.ToDouble(TxtCopayPercent.Value.Trim());

                            }
                            else
                            {
                                objExtendedClaimsBO.CLAIM_COPAYMENT_PERC = 0;
                            }

                            if (IsDouble(claim_copaymentamt))
                            {
                                objExtendedClaimsBO.CLAIM_COPAYMENT_AMT = Convert.ToDouble(txtHidAbsValue.Value.Trim());

                            }
                            else
                            {
                                objExtendedClaimsBO.CLAIM_COPAYMENT_AMT = 0;
                            }

                            objExtendedClaimsBO.CLAIM_COPAYMENT_REMARKS = copayremarks;

                            string policyno = TextBox4.Text.Trim();
                            ClaimHistoryTableBO objClaimHistoryTableBO = new ClaimHistoryTableBO();
                            if (chkDischargeConfirm.Checked)
                            {
                                objClaimHistoryTableBO.DISCHARGE_CONFIRM = "Y";
                            }
                            objClaimHistoryTableBO.Verify_FirstPreAuthSubmit_APVR = chkFirstSubmitTime_APVR.Checked == true ? "Y" : "N";

                            #region PmJay Transaction
                            string jsonPmjayNew = string.Empty;
                            string jsonPmjay = string.Empty;
                            PmJayBAL ObjPmJayBAL = new PmJayBAL();
                            PmJayTransactionBO PmJayTranBO = new PmJayTransactionBO();
                            if (!objTPADetailsBO.CLAIMSTATUS.ToLower().Contains("approved"))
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
                                    PmJayTranBO.stateTrnId = objExtendedClaimsBO.REFNO;
                                    PmJayTranBO.hospitalId = LblHospcode.Text;
                                    PmJayTranBO.nhpmBeneficiaryId = TextBox2.Text;
                                    PmJayTranBO.nhpmBeneficiarySrcId = TextBox4.Text;
                                    PmJayTranBO.nhpmSchemeRenewalId = TextBox2.Text;
                                    PmJayTranBO.nhpmBeneficiaryFamilyId = TextBox2.Text;
                                    PmJayTranBO.nhpmPatientName = TextBox1.Text;
                                    PmJayTranBO.nhpmPatientAge = !String.IsNullOrEmpty(lblage.Text.Trim()) ? lblage.Text.Trim() : "0";
                                    PmJayTranBO.nhpmPatientGender = !String.IsNullOrEmpty(lblsex.Text.Trim()) ? lblsex.Text.Trim() : string.Empty;
                                    PmJayTranBO.nhpmDiagnosisCode = string.Empty;
                                    PmJayTranBO.nhpmDiagnosisName = TextBox10.Text;

                                    string format = "dd/MM/yyyy h:m tt";
                                    DateTime aDate;
                                    string admdate = lbladmittime.Text;
                                    if (DateTime.TryParseExact(admdate, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out aDate))
                                    {
                                    }
                                    PmJayTranBO.admissionDate = aDate.ToString(pmjayDateFormat);

                                    if (lblSurgeryDate.Text.Length > 0)
                                    {
                                        DateTime tDate;
                                        string tddate = lblSurgeryDate.Text;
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
                                    string dcdate = Label1.Text;
                                    if (DateTime.TryParseExact(dcdate, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out dDate))
                                    {
                                    }
                                    PmJayTranBO.dischargeDate = dDate.ToString(pmjayDateFormat);

                                    PmJayTranBO.treatingDoctorRegNo = ViewState["treatingDoctorRegNo"] != null ? ViewState["treatingDoctorRegNo"].ToString() : string.Empty;
                                    PmJayTranBO.treatingDoctorName = ViewState["treatingDoctorName"] != null ? ViewState["treatingDoctorName"].ToString() : string.Empty;
                                    PmJayTranBO.treatingDoctorQualification = ViewState["treatingDoctorQualification"] != null ? ViewState["treatingDoctorQualification"].ToString() : string.Empty;
                                    PmJayTranBO.trnAmount = txtappamount.Text.Trim();
                                    PmJayTranBO.trnStatus = ObjPmJayBAL.getPmJayTransactionStatus("CLAIMS", objTPADetailsBO.CLAIMSTATUS);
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

                                    PmJayTranBO.tpaCode = ViewState["TPACODE"] != null ? ViewState["TPACODE"].ToString() : Convert.ToString(Session["entitycode"]);
                                    PmJayTranBO.userId = Convert.ToString(Session["userid"]);
                                    PmJayTranBO.cmchistnStatus = objTPADetailsBO.CLAIMSTATUS;
                                    jsonPmjay = ObjPmJayBAL.getTransactionJson(PmJayTranBO);


                                    #region "PMJAY New API"
                                    PmJayTransactionNewBO PmJayTranNewBO = new PmJayTransactionNewBO();
                                    PmJayTranNewBO.stateTrnId = objExtendedClaimsBO.REFNO;
                                    PmJayTranNewBO.patientName = TextBox1.Text;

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
                                    if (DateTime.TryParseExact(lbladmittime.Text, "dd/MM/yyyy h:m tt", CultureInfo.InvariantCulture, DateTimeStyles.None, out adDate))
                                    {
                                    }
                                    PmJayTranNewBO.admissionDate = adDate.ToString(pmjayDateFormat);

                                    if (lblSurgeryDate.Text.Trim().Length > 0)
                                    {
                                        DateTime tDate;
                                        string tddate = lblSurgeryDate.Text;
                                        if (DateTime.TryParseExact(tddate, "dd/MM/yyyy h:m tt", CultureInfo.InvariantCulture, DateTimeStyles.None, out tDate))
                                        {
                                        }
                                        PmJayTranNewBO.treatmentOrSurgeryDate = tDate.ToString(pmjayDateFormat);
                                    }
                                    else
                                    {
                                        PmJayTranNewBO.treatmentOrSurgeryDate = adDate.ToString(pmjayDateFormat);
                                    }

                                    PmJayTranNewBO.surgeryStartTime = String.Empty;
                                    PmJayTranNewBO.surgeryEndTime = String.Empty;

                                    PmJayTranNewBO.deathDate = String.Empty;
                                    PmJayTranNewBO.billAmount = TextBox163.Text.Trim();
                                    PmJayTranNewBO.billDate = String.Empty;
                                    PmJayTranNewBO.totalClaimAmount = hidTotalClaimAmount.Value.Trim();
                                    PmJayTranNewBO.insuranceApprovedAmount = lblpreauthamt.Text.Trim();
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

                                    Label[] dr_name = new Label[] { lbldoctor1, lbldoctor2, lbldoctor3 };
                                    Label[] dr_designation = new Label[] { lblDocDesign1, lblDocDesign2, lblDocDesign3 };
                                    Label[] dr_regno = new Label[] { lblregistrationno1, lblregistrationno2, lblregistrationno3 };
                                    Label[] dr_phone = new Label[] { lbldphone1, lbldphone2, lbldphone3 };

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
                            }
                            #endregion
                            objClaimHistoryTableBO.trnEventDate = trnDate;

                            objClaimHistoryTableBO.PACKAGE_PROC1_AP = TxtPackage_AP.Text.Trim();
                            objClaimHistoryTableBO.PACKAGE_PROC1_RATE_AP = TxtSelrate_AP.Value;
                            objClaimHistoryTableBO.PACKAGE_PROC1_NOOFSTAY_FLAG_AP = hidPackage_NoofStay_AP.Value.Trim();
                            //objClaimHistoryTableBO.PACKAGE_PROC1_NOOFSTAY_AP = txtPackage_Count_AP.SelectedIndex > 0 ? txtPackage_Count_AP.SelectedItem.Value.Trim() : string.Empty;
                            objClaimHistoryTableBO.PACKAGE_PROC1_NOOFSTAY_AP = txtHidstay.Value;
                            objClaimHistoryTableBO.PACKAGE_PROC1_SUB_TOTAL_AP = lblPackage_SubTotal_AP.Text.Trim();
                            objClaimHistoryTableBO.PACKAGE_PROC1_NOOFSTAY_COUNT_AP = hidPackage_NoofStay_Count.Value.Trim();


                            objClaimHistoryTableBO.PACKAGE_PROC2_AP = TxtPackage1_AP.Text.Trim();
                            objClaimHistoryTableBO.PACKAGE_PROC2_RATE_AP = TxtSelrate1_AP.Value;
                            objClaimHistoryTableBO.PACKAGE_PROC2_NOOFSTAY_FLAG_AP = hidPackage1_NoofStay_AP.Value.Trim();
                            //objClaimHistoryTableBO.PACKAGE_PROC2_NOOFSTAY_AP = txtPackage1_Count_AP.SelectedIndex > 0 ? txtPackage1_Count_AP.SelectedItem.Value.Trim() : string.Empty;
                            objClaimHistoryTableBO.PACKAGE_PROC2_NOOFSTAY_AP = txtHidstay1.Value;
                            objClaimHistoryTableBO.PACKAGE_PROC2_SUB_TOTAL_AP = lblPackage1_SubTotal_AP.Text.Trim();
                            //objClaimHistoryTableBO.PACKAGE_PROC2_SUB_TOTAL_AP = lblPackage1_SubTotal_AP.Text.Trim();
                            objClaimHistoryTableBO.PACKAGE_PROC2_NOOFSTAY_COUNT_AP = hidPackage1_NoofStay_Count.Value.Trim();


                            objClaimHistoryTableBO.PACKAGE_PROC3_AP = TxtPackage2_AP.Text.Trim();
                            objClaimHistoryTableBO.PACKAGE_PROC3_RATE_AP = TxtSelrate2_AP.Value;
                            objClaimHistoryTableBO.PACKAGE_PROC3_NOOFSTAY_FLAG_AP = hidPackage2_NoofStay_AP.Value.Trim();
                            //objClaimHistoryTableBO.PACKAGE_PROC3_NOOFSTAY_AP = txtPackage2_Count_AP.SelectedIndex > 0 ? txtPackage2_Count_AP.SelectedItem.Value.Trim() : string.Empty;
                            objClaimHistoryTableBO.PACKAGE_PROC3_NOOFSTAY_AP = txtHidstay2.Value;
                            objClaimHistoryTableBO.PACKAGE_PROC3_SUB_TOTAL_AP = lblPackage2_SubTotal_AP.Text.Trim();
                            objClaimHistoryTableBO.PACKAGE_PROC3_NOOFSTAY_COUNT_AP = hidPackage2_NoofStay_Count.Value.Trim();


                            objClaimHistoryTableBO.PACKAGE_PROC4_AP = TxtPackage3_AP.Text.Trim();
                            objClaimHistoryTableBO.PACKAGE_PROC4_RATE_AP = TxtSelrate3_AP.Value;
                            objClaimHistoryTableBO.PACKAGE_PROC4_NOOFSTAY_FLAG_AP = hidPackage3_NoofStay_AP.Value.Trim();
                            //objClaimHistoryTableBO.PACKAGE_PROC4_NOOFSTAY_AP = txtPackage3_Count_AP.SelectedIndex > 0 ? txtPackage3_Count_AP.SelectedItem.Value.Trim() : string.Empty;
                            objClaimHistoryTableBO.PACKAGE_PROC4_NOOFSTAY_AP = txtHidstay3.Value;
                            objClaimHistoryTableBO.PACKAGE_PROC4_SUB_TOTAL_AP = lblPackage3_SubTotal_AP.Text.Trim();
                            objClaimHistoryTableBO.PACKAGE_PROC4_NOOFSTAY_COUNT_AP = hidPackage3_NoofStay_Count.Value.Trim();


                            objClaimHistoryTableBO.PACKAGE_PROC5_AP = TxtPackage4_AP.Text.Trim();
                            objClaimHistoryTableBO.PACKAGE_PROC5_RATE_AP = TxtSelrate4_AP.Value;
                            objClaimHistoryTableBO.PACKAGE_PROC5_NOOFSTAY_FLAG_AP = hidPackage4_NoofStay_AP.Value.Trim();
                            //objClaimHistoryTableBO.PACKAGE_PROC5_NOOFSTAY_AP = txtPackage4_Count_AP.SelectedIndex > 0 ? txtPackage4_Count_AP.SelectedItem.Value.Trim() : string.Empty;
                            objClaimHistoryTableBO.PACKAGE_PROC5_NOOFSTAY_AP = txtHidstay4.Value;
                            objClaimHistoryTableBO.PACKAGE_PROC5_SUB_TOTAL_AP = lblPackage4_SubTotal_AP.Text.Trim();
                            objClaimHistoryTableBO.PACKAGE_PROC5_NOOFSTAY_COUNT_AP = hidPackage4_NoofStay_Count.Value.Trim();

                            objClaimHistoryTableBO.PACKAGE_PROC6_AP = TxtPackage4_AP.Text.Trim();
                            objClaimHistoryTableBO.PACKAGE_PROC6_RATE_AP = TxtSelrate4_AP.Value;
                            objClaimHistoryTableBO.PACKAGE_PROC6_NOOFSTAY_FLAG_AP = hidPackage4_NoofStay_AP.Value.Trim();
                            //objClaimHistoryTableBO.PACKAGE_PROC6_NOOFSTAY_AP = txtPackage4_Count_AP.SelectedIndex > 0 ? txtPackage4_Count_AP.SelectedItem.Value.Trim() : string.Empty;
                            objClaimHistoryTableBO.PACKAGE_PROC6_NOOFSTAY_AP = txtHidstay4.Value;
                            objClaimHistoryTableBO.PACKAGE_PROC6_SUB_TOTAL_AP = lblPackage4_SubTotal_AP.Text.Trim();
                            objClaimHistoryTableBO.PACKAGE_PROC6_NOOFSTAY_COUNT_AP = hidPackage4_NoofStay_Count.Value.Trim();

                            objClaimHistoryTableBO.PACKAGE_PROC7_AP = TxtPackage4_AP.Text.Trim();
                            objClaimHistoryTableBO.PACKAGE_PROC7_RATE_AP = TxtSelrate4_AP.Value;
                            objClaimHistoryTableBO.PACKAGE_PROC7_NOOFSTAY_FLAG_AP = hidPackage4_NoofStay_AP.Value.Trim();
                            //objClaimHistoryTableBO.PACKAGE_PROC7_NOOFSTAY_AP = txtPackage4_Count_AP.SelectedIndex > 0 ? txtPackage4_Count_AP.SelectedItem.Value.Trim() : string.Empty;
                            objClaimHistoryTableBO.PACKAGE_PROC7_NOOFSTAY_AP = txtHidstay4.Value;
                            objClaimHistoryTableBO.PACKAGE_PROC7_SUB_TOTAL_AP = lblPackage4_SubTotal_AP.Text.Trim();
                            objClaimHistoryTableBO.PACKAGE_PROC7_NOOFSTAY_COUNT_AP = hidPackage4_NoofStay_Count.Value.Trim();

                            objClaimHistoryTableBO.PACKAGE_PROC8_AP = TxtPackage4_AP.Text.Trim();
                            objClaimHistoryTableBO.PACKAGE_PROC8_RATE_AP = TxtSelrate4_AP.Value;
                            objClaimHistoryTableBO.PACKAGE_PROC8_NOOFSTAY_FLAG_AP = hidPackage4_NoofStay_AP.Value.Trim();
                            //objClaimHistoryTableBO.PACKAGE_PROC8_NOOFSTAY_AP = txtPackage4_Count_AP.SelectedIndex > 0 ? txtPackage4_Count_AP.SelectedItem.Value.Trim() : string.Empty;
                            objClaimHistoryTableBO.PACKAGE_PROC8_NOOFSTAY_AP = txtHidstay4.Value;
                            objClaimHistoryTableBO.PACKAGE_PROC8_SUB_TOTAL_AP = lblPackage4_SubTotal_AP.Text.Trim();
                            objClaimHistoryTableBO.PACKAGE_PROC8_NOOFSTAY_COUNT_AP = hidPackage4_NoofStay_Count.Value.Trim();

                            objClaimHistoryTableBO.PACKAGE_PROC9_AP = TxtPackage4_AP.Text.Trim();
                            objClaimHistoryTableBO.PACKAGE_PROC9_RATE_AP = TxtSelrate4_AP.Value;
                            objClaimHistoryTableBO.PACKAGE_PROC9_NOOFSTAY_FLAG_AP = hidPackage4_NoofStay_AP.Value.Trim();
                            //objClaimHistoryTableBO.PACKAGE_PROC9_NOOFSTAY_AP = txtPackage4_Count_AP.SelectedIndex > 0 ? txtPackage4_Count_AP.SelectedItem.Value.Trim() : string.Empty;
                            objClaimHistoryTableBO.PACKAGE_PROC9_NOOFSTAY_AP = txtHidstay4.Value;
                            objClaimHistoryTableBO.PACKAGE_PROC9_SUB_TOTAL_AP = lblPackage4_SubTotal_AP.Text.Trim();
                            objClaimHistoryTableBO.PACKAGE_PROC9_NOOFSTAY_COUNT_AP = hidPackage4_NoofStay_Count.Value.Trim();

                            objClaimHistoryTableBO.PACKAGE_PROC10_AP = TxtPackage4_AP.Text.Trim();
                            objClaimHistoryTableBO.PACKAGE_PROC10_RATE_AP = TxtSelrate4_AP.Value;
                            objClaimHistoryTableBO.PACKAGE_PROC10_NOOFSTAY_FLAG_AP = hidPackage4_NoofStay_AP.Value.Trim();
                            //objClaimHistoryTableBO.PACKAGE_PROC10_NOOFSTAY_AP = txtPackage4_Count_AP.SelectedIndex > 0 ? txtPackage4_Count_AP.SelectedItem.Value.Trim() : string.Empty;
                            objClaimHistoryTableBO.PACKAGE_PROC10_NOOFSTAY_AP = txtHidstay4.Value;
                            objClaimHistoryTableBO.PACKAGE_PROC10_SUB_TOTAL_AP = lblPackage4_SubTotal_AP.Text.Trim();
                            objClaimHistoryTableBO.PACKAGE_PROC10_NOOFSTAY_COUNT_AP = hidPackage4_NoofStay_Count.Value.Trim();

                            objClaimHistoryTableBO.PACKAGE_PROC11_AP = TxtPackage4_AP.Text.Trim();
                            objClaimHistoryTableBO.PACKAGE_PROC11_RATE_AP = TxtSelrate4_AP.Value;
                            objClaimHistoryTableBO.PACKAGE_PROC11_NOOFSTAY_FLAG_AP = hidPackage4_NoofStay_AP.Value.Trim();
                            //objClaimHistoryTableBO.PACKAGE_PROC11_NOOFSTAY_AP = txtPackage4_Count_AP.SelectedIndex > 0 ? txtPackage4_Count_AP.SelectedItem.Value.Trim() : string.Empty;
                            objClaimHistoryTableBO.PACKAGE_PROC11_NOOFSTAY_AP = txtHidstay4.Value;
                            objClaimHistoryTableBO.PACKAGE_PROC11_SUB_TOTAL_AP = lblPackage4_SubTotal_AP.Text.Trim();
                            objClaimHistoryTableBO.PACKAGE_PROC11_NOOFSTAY_COUNT_AP = hidPackage4_NoofStay_Count.Value.Trim();

                            objClaimHistoryTableBO.PACKAGE_PROC12_AP = TxtPackage4_AP.Text.Trim();
                            objClaimHistoryTableBO.PACKAGE_PROC12_RATE_AP = TxtSelrate4_AP.Value;
                            objClaimHistoryTableBO.PACKAGE_PROC12_NOOFSTAY_FLAG_AP = hidPackage4_NoofStay_AP.Value.Trim();
                            //objClaimHistoryTableBO.PACKAGE_PROC12_NOOFSTAY_AP = txtPackage4_Count_AP.SelectedIndex > 0 ? txtPackage4_Count_AP.SelectedItem.Value.Trim() : string.Empty;
                            objClaimHistoryTableBO.PACKAGE_PROC12_NOOFSTAY_AP = txtHidstay4.Value;
                            objClaimHistoryTableBO.PACKAGE_PROC12_SUB_TOTAL_AP = lblPackage4_SubTotal_AP.Text.Trim();
                            objClaimHistoryTableBO.PACKAGE_PROC12_NOOFSTAY_COUNT_AP = hidPackage4_NoofStay_Count.Value.Trim();

                            objClaimHistoryTableBO.PACKAGE_PROC13_AP = TxtPackage4_AP.Text.Trim();
                            objClaimHistoryTableBO.PACKAGE_PROC13_RATE_AP = TxtSelrate4_AP.Value;
                            objClaimHistoryTableBO.PACKAGE_PROC13_NOOFSTAY_FLAG_AP = hidPackage4_NoofStay_AP.Value.Trim();
                            //objClaimHistoryTableBO.PACKAGE_PROC13_NOOFSTAY_AP = txtPackage4_Count_AP.SelectedIndex > 0 ? txtPackage4_Count_AP.SelectedItem.Value.Trim() : string.Empty;
                            objClaimHistoryTableBO.PACKAGE_PROC13_NOOFSTAY_AP = txtHidstay4.Value;
                            objClaimHistoryTableBO.PACKAGE_PROC13_SUB_TOTAL_AP = lblPackage4_SubTotal_AP.Text.Trim();
                            objClaimHistoryTableBO.PACKAGE_PROC13_NOOFSTAY_COUNT_AP = hidPackage4_NoofStay_Count.Value.Trim();

                            objClaimHistoryTableBO.PACKAGE_PROC14_AP = TxtPackage4_AP.Text.Trim();
                            objClaimHistoryTableBO.PACKAGE_PROC14_RATE_AP = TxtSelrate4_AP.Value;
                            objClaimHistoryTableBO.PACKAGE_PROC14_NOOFSTAY_FLAG_AP = hidPackage4_NoofStay_AP.Value.Trim();
                            //objClaimHistoryTableBO.PACKAGE_PROC14_NOOFSTAY_AP = txtPackage4_Count_AP.SelectedIndex > 0 ? txtPackage4_Count_AP.SelectedItem.Value.Trim() : string.Empty;
                            objClaimHistoryTableBO.PACKAGE_PROC14_NOOFSTAY_AP = txtHidstay4.Value;
                            objClaimHistoryTableBO.PACKAGE_PROC14_SUB_TOTAL_AP = lblPackage4_SubTotal_AP.Text.Trim();
                            objClaimHistoryTableBO.PACKAGE_PROC14_NOOFSTAY_COUNT_AP = hidPackage4_NoofStay_Count.Value.Trim();

                            objClaimHistoryTableBO.PACKAGE_PROC15_AP = TxtPackage4_AP.Text.Trim();
                            objClaimHistoryTableBO.PACKAGE_PROC15_RATE_AP = TxtSelrate4_AP.Value;
                            objClaimHistoryTableBO.PACKAGE_PROC15_NOOFSTAY_FLAG_AP = hidPackage4_NoofStay_AP.Value.Trim();
                            //objClaimHistoryTableBO.PACKAGE_PROC15_NOOFSTAY_AP = txtPackage4_Count_AP.SelectedIndex > 0 ? txtPackage4_Count_AP.SelectedItem.Value.Trim() : string.Empty;
                            objClaimHistoryTableBO.PACKAGE_PROC15_NOOFSTAY_AP = txtHidstay4.Value;
                            objClaimHistoryTableBO.PACKAGE_PROC15_SUB_TOTAL_AP = lblPackage4_SubTotal_AP.Text.Trim();
                            objClaimHistoryTableBO.PACKAGE_PROC15_NOOFSTAY_COUNT_AP = hidPackage4_NoofStay_Count.Value.Trim();

                            objClaimHistoryTableBO.PACKAGE_PROC16_AP = TxtPackage4_AP.Text.Trim();
                            objClaimHistoryTableBO.PACKAGE_PROC16_RATE_AP = TxtSelrate4_AP.Value;
                            objClaimHistoryTableBO.PACKAGE_PROC16_NOOFSTAY_FLAG_AP = hidPackage4_NoofStay_AP.Value.Trim();
                            //objClaimHistoryTableBO.PACKAGE_PROC16_NOOFSTAY_AP = txtPackage4_Count_AP.SelectedIndex > 0 ? txtPackage4_Count_AP.SelectedItem.Value.Trim() : string.Empty;
                            objClaimHistoryTableBO.PACKAGE_PROC16_NOOFSTAY_AP = txtHidstay4.Value;
                            objClaimHistoryTableBO.PACKAGE_PROC16_SUB_TOTAL_AP = lblPackage4_SubTotal_AP.Text.Trim();
                            objClaimHistoryTableBO.PACKAGE_PROC16_NOOFSTAY_COUNT_AP = hidPackage4_NoofStay_Count.Value.Trim();

                            objClaimHistoryTableBO.PACKAGE_PROC17_AP = TxtPackage4_AP.Text.Trim();
                            objClaimHistoryTableBO.PACKAGE_PROC17_RATE_AP = TxtSelrate4_AP.Value;
                            objClaimHistoryTableBO.PACKAGE_PROC17_NOOFSTAY_FLAG_AP = hidPackage4_NoofStay_AP.Value.Trim();
                            //objClaimHistoryTableBO.PACKAGE_PROC17_NOOFSTAY_AP = txtPackage4_Count_AP.SelectedIndex > 0 ? txtPackage4_Count_AP.SelectedItem.Value.Trim() : string.Empty;
                            objClaimHistoryTableBO.PACKAGE_PROC17_NOOFSTAY_AP = txtHidstay4.Value;
                            objClaimHistoryTableBO.PACKAGE_PROC17_SUB_TOTAL_AP = lblPackage4_SubTotal_AP.Text.Trim();
                            objClaimHistoryTableBO.PACKAGE_PROC17_NOOFSTAY_COUNT_AP = hidPackage4_NoofStay_Count.Value.Trim();

                            objClaimHistoryTableBO.PACKAGE_PROC18_AP = TxtPackage4_AP.Text.Trim();
                            objClaimHistoryTableBO.PACKAGE_PROC18_RATE_AP = TxtSelrate4_AP.Value;
                            objClaimHistoryTableBO.PACKAGE_PROC18_NOOFSTAY_FLAG_AP = hidPackage4_NoofStay_AP.Value.Trim();
                            //objClaimHistoryTableBO.PACKAGE_PROC18_NOOFSTAY_AP = txtPackage4_Count_AP.SelectedIndex > 0 ? txtPackage4_Count_AP.SelectedItem.Value.Trim() : string.Empty;
                            objClaimHistoryTableBO.PACKAGE_PROC18_NOOFSTAY_AP = txtHidstay4.Value;
                            objClaimHistoryTableBO.PACKAGE_PROC18_SUB_TOTAL_AP = lblPackage4_SubTotal_AP.Text.Trim();
                            objClaimHistoryTableBO.PACKAGE_PROC18_NOOFSTAY_COUNT_AP = hidPackage4_NoofStay_Count.Value.Trim();

                            objClaimHistoryTableBO.PACKAGE_PROC19_AP = TxtPackage4_AP.Text.Trim();
                            objClaimHistoryTableBO.PACKAGE_PROC19_RATE_AP = TxtSelrate4_AP.Value;
                            objClaimHistoryTableBO.PACKAGE_PROC19_NOOFSTAY_FLAG_AP = hidPackage4_NoofStay_AP.Value.Trim();
                            //objClaimHistoryTableBO.PACKAGE_PROC19_NOOFSTAY_AP = txtPackage4_Count_AP.SelectedIndex > 0 ? txtPackage4_Count_AP.SelectedItem.Value.Trim() : string.Empty;
                            objClaimHistoryTableBO.PACKAGE_PROC19_NOOFSTAY_AP = txtHidstay4.Value;
                            objClaimHistoryTableBO.PACKAGE_PROC19_SUB_TOTAL_AP = lblPackage4_SubTotal_AP.Text.Trim();
                            objClaimHistoryTableBO.PACKAGE_PROC19_NOOFSTAY_COUNT_AP = hidPackage4_NoofStay_Count.Value.Trim();

                            objClaimHistoryTableBO.PACKAGE_PROC20_AP = TxtPackage4_AP.Text.Trim();
                            objClaimHistoryTableBO.PACKAGE_PROC20_RATE_AP = TxtSelrate4_AP.Value;
                            objClaimHistoryTableBO.PACKAGE_PROC20_NOOFSTAY_FLAG_AP = hidPackage4_NoofStay_AP.Value.Trim();
                            //objClaimHistoryTableBO.PACKAGE_PROC20_NOOFSTAY_AP = txtPackage4_Count_AP.SelectedIndex > 0 ? txtPackage4_Count_AP.SelectedItem.Value.Trim() : string.Empty;
                            objClaimHistoryTableBO.PACKAGE_PROC20_NOOFSTAY_AP = txtHidstay4.Value;
                            objClaimHistoryTableBO.PACKAGE_PROC20_SUB_TOTAL_AP = lblPackage4_SubTotal_AP.Text.Trim();
                            objClaimHistoryTableBO.PACKAGE_PROC20_NOOFSTAY_COUNT_AP = hidPackage4_NoofStay_Count.Value.Trim();

                            objClaimHistoryTableBO.HIGHENDDRUG_APPROVAL_AMOUNT = txtHigenddrugApprovalamt.Text.Trim();
                            objClaimHistoryTableBO.INVESTIGATION_APPROVAL_AMOUNT = txtInvestigationApprovalamt.Text.Trim();
                            objClaimHistoryTableBO.TOTAL_CLAIM_PACKAGE_COST_AP = txttcost_AP.Value.Trim();

                            string pmjay_reff_no = objClaimsBAL.ClaimTPAInsert(objTPADetailsBO, objExtendedClaimsBO, objClaimHistoryTableBO, txtbox, isconfirm, pisEnable_flag, policyno, entitycode, PmJayTranBO, jsonPmjay, jsonPmjayNew);
                            if (pmjay_reff_no.Length > 0)
                            {
                                ObjPmJayBAL.testTransactionService("CLAIMS", PmJayTranBO, pmjay_reff_no);
                            }

                            emailSend = true;

                        }
                        catch (Exception ex)
                        {

                            emailSend = false;
                            appErr.Err_Log_Write("saveClaimsByApprover - insertresponsedetails() ->  " + refno + " - " + ex.ToString() + " There seems to be an HttpException. Please inform the IT.");
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Response cannot be submitted. Please check the  Data & Re-submit.');", true);
                        }
                        finally
                        {
                            objTPADetailsBO = null;
                            objExtendedClaimsBO = null;
                            objClaimsBAL = null;

                            if (emailSend)
                            {
                                Session["msg"] = "Response for  " + TextBox1.Text + " is Submitted to " + LblHospital.Text + "";
                                Response.Redirect("~/PPN/TPA/UI/TPAClaimInbox.aspx");
                            }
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
            appErr.Err_Log_Write("saveClaimsByApprover - insertresponsedetails() ->  " + refno + " - " + ex.ToString() + " There seems to be an HttpException. Please inform the IT.");
        }
        catch (Exception ex)
        {
            appErr.Err_Log_Write("saveClaimsByApprover - insertresponsedetails() ->  " + refno + " - " + ex.ToString() + " There seems to be an Exception. Please inform the IT.");
        }
        finally
        {
            objClaimsBAL = null;
            objEnablePayerValidatorRoleBAL = null;
            objExtendedClaimsBO = null;
            objTPADetailsBO = null;
            objClaimsBAL = null;
            entityBAL = null;

            if (getDT != null)
            {
                getDT.Dispose();
            }
        }

    }

    protected void FillClaimsUploadGridView()
    {
        objClaimsBAL = new ClaimsBAL();
        DataTable gridDt = null;
        DataTable getDT = null;
        try
        {
            gridDt = new DataTable();
            gridDt.Columns.Add("uploadedfiles");
            gridDt.Columns.Add("remarks");

            refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
            //OleDbDataReader Odr = objClaimsBAL.GetClaimUplodedFile(refno);
            //Odr.Read();
            getDT = new DataTable();
            getDT = objClaimsBAL.GetClaimUplodedFile(refno);
            DataRow Odr = getDT.Rows[0];

            string[] FileUpload = new string[20];
            string[] remarksArr = new string[20];

            for (int i = 1; i <= 15; i++)
            {
                string buff = Odr[i].ToString();
                int last = buff.LastIndexOf(@"\");
                int length = buff.Length;
                FileUpload[i - 1] = buff.Substring(last + 1, (length - last) - 1);
            }
            for (int i = 36; i <= 40; i++)
            {
                string buff = Odr[i].ToString();
                int last = buff.LastIndexOf(@"\");
                int length = buff.Length;
                FileUpload[i - 21] = buff.Substring(last + 1, (length - last) - 1);
            }
            for (int i = 16; i <= 35; i++)
            {
                remarksArr[i - 16] = Odr[i].ToString();
            }

            LbDownloadAll.Visible = false;
            string disFile = ViewState["DISCHARGE_FILE"].ToString();
            string disRemarks = ViewState["DISCHARGE_REMARKS"].ToString();
            if (!((disFile == null) || (disFile == "")))
            {
                string[] tempArr = { disFile, disRemarks };
                gridDt.LoadDataRow(tempArr, true);
                LbDownloadAll.Visible = true;
            }
            GridViewShowUploadedFiles5.DataSource = gridDt;
            GridViewShowUploadedFiles5.DataBind();
            gridDt.Clear();

            for (int i = 0; i < 5; i++)
            {
                if (!((FileUpload[i] == null) || (FileUpload[i] == "")))
                {
                    string[] tempArr = { FileUpload[i], remarksArr[i] };
                    gridDt.LoadDataRow(tempArr, true);
                    LbDownloadAll.Visible = true;
                }
            }
            GridViewShowUploadedFiles1.DataSource = gridDt;
            GridViewShowUploadedFiles1.DataBind();
            gridDt.Clear();

            for (int i = 5; i < 10; i++)
            {
                if (!((FileUpload[i] == null) || (FileUpload[i] == "")))
                {
                    string[] tempArr = { FileUpload[i], remarksArr[i] };
                    gridDt.LoadDataRow(tempArr, true);
                    LbDownloadAll.Visible = true;
                }
            }
            GridViewShowUploadedFiles2.DataSource = gridDt;
            GridViewShowUploadedFiles2.DataBind();
            gridDt.Clear();

            for (int i = 10; i < 15; i++)
            {
                if (!((FileUpload[i] == null) || (FileUpload[i] == "")))
                {
                    string[] tempArr = { FileUpload[i], remarksArr[i] };
                    gridDt.LoadDataRow(tempArr, true);
                    LbDownloadAll.Visible = true;
                }
            }
            GridViewShowUploadedFiles3.DataSource = gridDt;
            GridViewShowUploadedFiles3.DataBind();
            gridDt.Clear();

            for (int i = 15; i < 20; i++)
            {
                if (!((FileUpload[i] == null) || (FileUpload[i] == "")))
                {
                    string[] tempArr = { FileUpload[i], remarksArr[i] };
                    gridDt.LoadDataRow(tempArr, true);
                }
            }

            GridViewShowUploadedFiles4.DataSource = gridDt;
            GridViewShowUploadedFiles4.DataBind();

        }
        finally
        {
            objClaimsBAL = null;
            if (gridDt != null)
            {
                gridDt.Dispose();
            }
            if (getDT != null)
            {
                getDT.Dispose();
            }
        }
    }

    protected void FillClaimsUploadVediosGridView()
    {
        objClaimsBAL = new ClaimsBAL();
        DataTable gridDt = null;
        DataTable getDT = null;
        try
        {
            gridDt = new DataTable();
            gridDt.Columns.Add("uploadedvediosfiles");
            gridDt.Columns.Add("remarks");

            getDT = new DataTable();
            getDT = objClaimsBAL.GetClaimUplodedFile(refno);
            DataRow Odr = getDT.Rows[0];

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
            for (int i = 0; i < 5; i++)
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
        finally
        {
            objClaimsBAL = null;
            if (gridDt != null)
            {
                gridDt.Dispose();
            }
            if (getDT != null)
            {
                getDT.Dispose();
            }
        }
    }

    private bool FinalValidation()
    {
        objHelperBAL = new HelperBAL();
        string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();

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
                if (chkFirstSubmitTime_APVR.Checked == false)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Total Approved Amount is exceeding the basic sum assured " + bsiPolicySum + " . Kindly verify the preauth first submission date.');", true);
                    return false;
                }
            }
        }
        ///////////////////
        HtmlInputText[] capDet = new HtmlInputText[] { txtrrent, txtmedicine, TxtSurgeonChargesCAP, TxtAnesthesiaCAP, txtdfee, TxtDurationCAP, TxtICUCap, txticharge, TxtAsstSurgeonCAP, txtexpenCAP, txtothers, TxtOTPackageCAP };
        string[] capDetText = new string[] { "Room Charges/Day CAP", "Medicine Charges CAP", "Surgeon Charges CAP", "Anesthesia Charges CAP", "Consultant Charges CAP", "Duration of Stay(Days) CAP", "ICU Charges/Day CAP", "Investigation Charges CAP", "Assistant Surgeon Charges CAP", "OT Charges CAP", "Other CAP", "OT Package CAP" };
        for (int i = 0; i < capDet.Length; i++)
        {
            if (capDet[i].Value.Trim().Length > 0)
            {
                if (!objHelperBAL.checkNumeric(capDet[i].Value.Trim()))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter " + capDetText[i] + " in numbers.');", true);
                    return false;
                }
            }
        }

        double result = 0;
        TextBox[] Payable = new TextBox[] { TextBox166, TextBox169, TextBox172, TextBox175, TextBox178, TextBox181, TextBox184, TextBox187, TextBox190, TextBox193, TextBox196, TextBox199, TextBox202, TextBox205, TextBox208, TextBox211, TextBox214, TextBox217, TextBox220, TextBox223, TextBox226, TextBox229, TextBox232, TextBox235, TextBox238, TextBox241, TextBox244, TextBox247, TextBox250, TextBox253, TextBox256, TextBox259, TextBox262, TextBox265, TextBox268, TextBox271, TextBox274, TextBox277, TextBox280, TextBox283, TextBox286, TextBox289, TextBox292, TextBox295, TextBox298, TextBox301, TextBox304, TextBox307, TextBox310, TextBox313, TextBox316, TextBox319, TextBox322, TextBox325, TextBox328, TextBox331, TextBox334, TextBox337, TextBox340, TextBox343, TextBox346, TextBox349, TextBox352, TextBox355, TextBox358, TextBox361, TextBox364, TextBox367, TextBox370, TextBox373, TextBox376 };
        for (int i = 0; i < 71; i++)
        {
            if (Payable[i].Text.Trim().Length > 0)
            {
                if (!double.TryParse(Payable[i].Text.Trim(), out result))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Payable Amount in numbers.');", true);
                    return false;
                }
            }
        }


        if (LBLauthNo.Text.Trim().Length > 0)
        {
            if (!objHelperBAL.checkRefNo(LBLauthNo.Text.Trim()))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + specialCharError + " in Claim No.');", true);
                return false;
            }
        }


        if (TxtCopayPercent.Value.Trim().Length > 0)
        {
            if (!double.TryParse(TxtCopayPercent.Value.Trim(), out result))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Co-Payment % in numbers.');", true);
                return false;
            }
        }

        TextBox[] chkNum = new TextBox[] { TextBox379, TextBox382, txtappamount };
        string[] chkNumText = new string[] { "AMOUNT PAYABLE", "TOTAL PACKAGE RATE APPLICABLE", "Approved Amount (INR)" };
        for (int i = 0; i < chkNum.Length; i++)
        {
            if (chkNum[i].Text.Trim().Length > 0)
            {
                if (!double.TryParse(chkNum[i].Text.Trim(), out result))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter " + chkNumText[i] + " in numbers.');", true);
                    return false;
                }
            }
        }

        TextBox[] spChar = new TextBox[] { TxtCoPayRemarks, TextBox381 };
        string[] spCharText = new string[] { "Co-Payment Remarks", "Package Code Description" };
        for (int i = 0; i < spChar.Length; i++)
        {
            if (spChar[i].Text.Trim().Length > 0)
            {
                if (!objHelperBAL.checkSpecialChar(spChar[i].Text.Trim()))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + specialCharError + " in " + spCharText[i] + ".');", true);
                    return false;
                }
            }
        }

        if (ddlstatus.SelectedIndex == 0)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select Status.');", true);
            return false;
        }
        if ((ddlstatus.SelectedItem.Text == "NEED MORE INFO" && txtaremarks.Value.Trim().Length < 5) || (ddlstatus.SelectedItem.Text == "DENIED" && txtaremarks.Value.Trim().Length < 5))
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please enter the remarks minimum 5 characters.');", true);
            return false;
        }
        if (txtaremarks.Value.Trim().Length > 0)
        {
            if (!objHelperBAL.checkSpecialChar(txtaremarks.Value.Trim()))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + specialCharError + " in Approver Remarks.');", true);
                return false;
            }
        }

        return true;

    }

    private void GridCardDatafill()
    {
        objMemberBAL = new MemberBAL();

        string policy = TextBox4.Text.Trim();
        string entitycode = Session["entitycode"].ToString();

        string dt1 = objMemberBAL.PolicyMemberCardData(policy, entitycode);
        DataTable newdt = null;

        try
        {
            newdt = new DataTable();

            if (dt1.Length > 0)
            {
                string memmberids = objMemberBAL.PolicyMemberCardData(policy, entitycode);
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
                LblMsg.Text = "There is no Item to Show.";
            }

        }
        finally
        {

            objMemberBAL = null;
            if (newdt != null)
            {
                newdt.Dispose();
            }

        }
    }

    private bool Check_PackageRateAvailable(string payercode, string providercode)
    {
        objPackageBaL = new PackageBAL();
        bool result = objPackageBaL.Check_PackageRateAvailable(payercode, providercode);
        return result;

    }

    private bool IsDouble(String text)
    {

        double result;
        return (Double.TryParse(text, out result));
    }

    private void CustomizeLabelText(string TPACodeY)
    {
        objWebFormMasterBAL = new WebFormMasterBAL();
        objLabelTextMasterBAL = new LabelTextMasterBAL();

        string formid = objWebFormMasterBAL.GetFormID("ClaimTPA.aspx", "CGHS");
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

                foreach (Control ctrl in this.Page.Controls)
                {
                    if (ctrl is HtmlForm)
                    {
                        foreach (Control ctrl1 in ctrl.Controls)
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
            dt = objPreAuthBAL.BalanceSumInsuredWithBuffer(entitycode, refno, strRcardno, strURN, PolicyId, "C", isMemberEnabled, userrole);
            if (dt.Rows.Count > 0)
            {
                lblIsPkgBuffer.Text = dt.Rows[0]["isPackageBuffer"].ToString();
                lblPolicySum.Text = dt.Rows[0]["PolicySumAssured"].ToString() + " / " + dt.Rows[0]["PackageRateBuffer"].ToString();
                lblTotalClaimed.Text = dt.Rows[0]["TotalClaimedAmount"].ToString() + " / " + TextBox163.Text;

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
                TR2.Visible = false;
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }
    #endregion

    protected void preDocument_Click(object sender, EventArgs e)
    {
        DataTable dt = new DataTable();
        objPreAuthBAL = new PreAuthBAL();
        refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
        dt = objPreAuthBAL.GetPreauth_Documents(refno.Trim());
        if (dt.Rows.Count > 0)
        {
            DownloadCosolidatedFiles(dt, "PREAUTH", refno);
        }
    }
    protected void claimDocument_Click(object sender, EventArgs e)
    {
        DataTable dt = new DataTable();
        objClaimsBAL = new ClaimsBAL();
        refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
        dt = objClaimsBAL.GetClaims_Documents(refno.Trim());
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
        //TempPath = Path.Combine(sessionID, refno);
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
                        LblMsg.Text = "The server is busy. Please download the file after sometime.";
                        return;
                    }
                }
            }

            if (filesfind == false)
            {
                LblMsg.Text = "Files Not Found to Download.";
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
                    string disFile = string.Empty;
                    if (ViewState["DISCHARGE_FILE"] != null && ViewState["DISCHARGE_FILE"].ToString().Length > 0)
                    {
                        string outFile = fBAL.downloadConsolidatedFiles("CLAIMS", ViewState["DISCHARGE_FILE"].ToString(), TempPath);
                        disFile = !(string.IsNullOrEmpty(outFile)) ? outFile.ToString() : null;
                        if (outFile.ToString().Equals("FileServerDown"))
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The server is busy. Please download the file after sometime.');", true);
                            return;
                        }
                    }

                    if (disFile.Length > 0)
                    {
                        w0 = newDocument.PageSize.Width - 50;
                        h0 = newDocument.PageSize.Height - 10;
                        PdfOutline oline_discharge = new PdfOutline(root, PdfAction.GotoLocalPage(1, new PdfDestination(PdfDestination.XYZ, -1, 10000, 0), pdfWriter), "Discharge Summary", true);

                        if (File.Exists(disFile))
                        {
                            filetotal = new FileInfo(disFile);
                            fname = (filetotal.FullName.Remove(0, fixedpath.Length + refno.Length));
                            fext = filetotal.Extension.ToLower();
                            if (fext == ".pdf")
                            {
                                PdfReader inputdoc = new PdfReader(disFile);
                                count = inputdoc.NumberOfPages;
                                for (int page = 1; page <= count; page++)
                                {
                                    newDocument.NewPage();
                                    newDocument.SetPageSize(new iTextSharp.text.Rectangle(PageSize.A3));
                                    pdfPageCount++;
                                    if (pdfNewPageFlag == true)
                                    {
                                        PdfOutline oline_discharge1 = new PdfOutline(oline_discharge, PdfAction.GotoLocalPage(pdfPageCount, new PdfDestination(PdfDestination.XYZ, -1, 10000, 0), pdfWriter), fname);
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
                                iTextSharp.text.Image gif = iTextSharp.text.Image.GetInstance(disFile);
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
                                PdfOutline oline_discharge1 = new PdfOutline(oline_discharge, PdfAction.GotoLocalPage(pdfPageCount, new PdfDestination(PdfDestination.XYZ, -1, 10000, 0), pdfWriter), fname);
                                pdfNewPageFlag = false;
                            }
                        }
                        pdfNewPageFlag = true;
                    }


                    //////////////////////////////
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

    protected void btnMM_Submit_Click(object sender, EventArgs e)
    {
        objClaimsBAL = new ClaimsBAL();
        try
        {
            string refno = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
            string hid = Convert.ToString(ViewState["hid"]);
            string submitted_by = Convert.ToString(Session["userid"]);
            string remarks = txtM_and_M_Remarks.Text.Trim();

            if (remarks.Length > 3)
            {
                if (remarks.Length > 1000)
                {
                    remarks = remarks.Substring(0, 2000);
                }

                objClaimsBAL.Update_MoveTo_M_and_M(refno, hid, "Yes", remarks, submitted_by);
                btnM_and_M.Visible = false;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Moved to M & M Successfully.');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter M & M Remarks.');", true);
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("btnMM_Submit_Click ->  " + ex.ToString() + " There seems to be an Network Exception. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("btnMM_Submit_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
    }

    protected void HistoryGridView_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (!IsCallback)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    HyperLink hyper = (HyperLink)e.Row.Cells[0].Controls[0];
                    string url = hyper.NavigateUrl.ToString();
                    hyper.NavigateUrl = QueryStringModule.Encrypt(url);
                }

                if (e.Row.DataItem != null)
                {
                    string buff = (string)DataBinder.Eval(e.Row.DataItem, "historyid");
                    ((LinkButton)e.Row.FindControl("lblRemarks")).CommandArgument = buff;
                }
            }
            catch (HttpException ex)
            {
                LblMsg.Text = Err_Text;
                appErr.Err_Log_Write("HistoryGridView_RowDataBound ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team. ");
            }
            catch (Exception ex)
            {
                LblMsg.Text = Err_Text;
                appErr.Err_Log_Write("HistoryGridView_RowDataBound ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team. ");
            }
            finally
            {
            }
        }
    }

    protected void lblRemarks_Click(object sender, EventArgs e)
    {
        try
        {
            string historyId = ((LinkButton)sender).CommandArgument;

            historyId = QueryStringModule.EncryptParam("historyid", historyId.Trim());

            //string DP_refno = QueryStringModule.EncryptParam("refno", lblRefId.Text.Trim());
            //string dp_hid = QueryStringModule.EncryptParam("historyid", historyId);
            //refno = Convert.ToString(Request.QueryString["refno"]).Trim();
            //hyper1.NavigateUrl = "javascript:loadPreauthDischargdate('" + HttpUtility.UrlEncode(QueryStringModule.EncryptParam("refno", refno1)) + "','" + HttpUtility.UrlEncode(QueryStringModule.EncryptParam("historyid", historyid1)) + "')";
            //hyper1.NavigateUrl = QueryStringModule.Encrypt(url1);


            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.open('ClaimRemarks.aspx?refno=" + HttpUtility.UrlEncode(Request.QueryString["refno"].ToString()) + "&historyid=" + historyId + "','Form','menubar=1,scrollbars=1,resizable=1,height=400,width=600');", true);
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("LBApprovalLetter_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("LBApprovalLetter_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
    }

    protected void btnSaveYes_AadhaarSeeding_Click(object sender, EventArgs e)
    {
        try
        {
            string userrole = Convert.ToString(Session["userRole"]);
            if (userrole.ToLower() == "validator")
                saveClaimsByValidator();
            else
                saveClaimsByApprover();
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnSaveYes_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnSaveYes_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void btnSaveNo_AadhaarSeeding_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Redirect("~/PPN/TPA/UI/TPAClaimInbox.aspx");
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("btnSaveNo_AadhaarSeeding_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            LblMsg.Text = Err_Text;
            appErr.Err_Log_Write("btnSaveNo_AadhaarSeeding_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }
}