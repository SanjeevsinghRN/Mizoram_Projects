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
using System.Collections.Generic;
//using com.healthsprint.hsint;
using System.EnterpriseServices;
using System.Runtime.InteropServices;
using System.Xml.Serialization;
using System.IO;
using System.Text;
using System.ComponentModel;

public partial class CGHS_TAPreAuthReqY : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    PreAuthBAL ObjPreAuthBAL = null;
    PackageBAL objPackageBAL = null;
    int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);
    int VideoUploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["VideoUploadFile_MaxSize"]); // Added by karthi 28/04/2014
    int Uploadinmb = 0;
    int VidUploadinmb = 0;
    PatientInfoDetailsBO objPatientInfoDetailsBO = null;
    PatientMedicalDetailBO objPatientMedicalDetailBO = null;
    HospitalDetailsBO objHospitalDetailsBO = null;
    PPNPatientAdditionalInfoBO objPPNPatientAdditionalInfoBO = null;
    TPADetailsBO objTPADetailsBO = null;
    HelperBAL objHelperBAL = null;
    NewEntityBAL objNewEntityBAL = null;
    HelperDateUI objHelperDateUI = null;
    ReferralTypeMasterBAL objReferralTypeMasterBAL = null;
    WebFormMasterBAL objWebFormMasterBAL = null;
    LabelTextMasterBAL objLabelTextMasterBAL = null;
    TPAPackageBufferBAL objTPAPackageBufferBAL = null;
    string[] FileVidArr = new string[5]; //Added by Nithya on 28/3/2014 - upload video files
    // Added by Karthi download / upload on  23-04-2014
    UnZipFile objUnZipFile = new UnZipFile();
    DownloadBAL fBAL = new DownloadBAL(); //added by Karthick on 15-12-2014 - file upload download
    //Added by Karthick Hiding error log from user on 16/03/2016
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    int upload_filelength = Convert.ToInt32(ConfigurationManager.AppSettings["upload_filelength"]); // Added by karthi 04/05/2016
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    string decRefno = null;
    string decPid = null;
    string decreqtype = null;
    string decDraftStatus = null;
    string decIsEmergency = "";
    string decTPACodeY = null;
    string dechid = null;
    string decInscompcodeY = null;
    string specialCharError = "";
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        objHelperBAL = new HelperBAL();
        ObjPreAuthBAL = new PreAuthBAL();
        try
        {
            // Added by karthi 28/04/2014
            ViewState["upload_size"] = UploadFileMaxSize.ToString();
            ViewState["vid_upload_size"] = VideoUploadFileMaxSize.ToString();
            ViewState["upload_filelength"] = upload_filelength.ToString();
            // Added by Karthi  on  28-04-2014
            Uploadinmb = ((UploadFileMaxSize / 1024) / 1024);
            VidUploadinmb = ((VideoUploadFileMaxSize / 1024) / 1024);
            lblupl_1.Text = "only in pdf, jpeg and jpg files, Size < " + Uploadinmb + " MB";
            lblupl_2.Text = "only in pdf, jpeg and jpg files, Size < " + Uploadinmb + " MB";
            lblupl_3.Text = "only in pdf, jpeg and jpg files, Size < " + Uploadinmb + " MB";
            lblupl_4.Text = "only in pdf, jpeg and jpg files, Size < " + Uploadinmb + " MB";
            lblvidupl_1.Text = "only in avi, flv, wmv, mp4, mkv, mpg and 3gp files, Size < " + VidUploadinmb + " MB";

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
                specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
                ManageControlVisible();
                DdlProvider.Attributes.Add("onchange", "javascript:SetContextKey('onchange');");
                txtcorporate.Attributes.Add("onfocus", "javascript:SetMasterContextKey();");
                TxtEmployerVillage.Attributes.Add("onfocus", "javascript:SetMasterContextKey();");
                TxtEmployerTaluk.Attributes.Add("onfocus", "javascript:SetMasterContextKey();");
                TxtEmployerDistrict.Attributes.Add("onfocus", "javascript:SetMasterContextKey();");
                TxtVillage.Attributes.Add("onfocus", "javascript:SetMasterContextKey();");
                TxtDistrict.Attributes.Add("onfocus", "javascript:SetMasterContextKey();");
                CityTB.Attributes.Add("onfocus", "javascript:SetMasterContextKey();");

                txtICUStay.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                txtdurstay.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                txtRoomStay.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                txtPatinetHCvillage.Attributes.Add("OnKeyPress", "javascript:return CharacterValidate(event);");

                string userrole = Convert.ToString(Session["userRole"]);

                //Notifiable Disease
                string entitytype = Convert.ToString(Session["entitytype"]);
                if (!Request.Url.AbsoluteUri.ToString().Contains("NotifiableDisease.aspx") && entitytype.Equals("H"))
                {
                    string hospCode = Session["entitycode"].ToString();
                    if (userrole.ToLower().Equals("preauthorizer"))
                    {
                        PreAuthBAL objpreAuth = new PreAuthBAL();
                        string triggerMsg = objpreAuth.Trigger_Validation("masterpageload", string.Empty, userrole, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, hospCode);

                        if (!String.IsNullOrEmpty(triggerMsg))
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + triggerMsg + "');window.location ='../PPN/Hospital/UI/NotifiableDisease.aspx';", true);
                        }
                    }
                }

                if (userrole.Equals("PayerCoordinator"))
                {
                    BtnSubmit.Visible = false;
                    Reset1.Visible = false;
                }

                TextBox[] txtPackage = new TextBox[] { TxtPackage, TxtPackage1, TxtPackage2, TxtPackage3, TxtPackage4, TxtPackage5, TxtPackage6, TxtPackage7, TxtPackage8, TxtPackage9, TxtPackage10, TxtPackage11, TxtPackage12, TxtPackage13, TxtPackage14, TxtPackage15, TxtPackage16, TxtPackage17, TxtPackage18, TxtPackage19 };
                DropDownList[] ddlpackgeRate = new DropDownList[] { DdlPackageRate, DdlPackageRat1, DdlPackageRat2, DdlPackageRat3, DdlPackageRat4, DdlPackageRat5, DdlPackageRat6, DdlPackageRat7, DdlPackageRat8, DdlPackageRat9, DdlPackageRat10, DdlPackageRat11, DdlPackageRat12, DdlPackageRat13, DdlPackageRat14, DdlPackageRat15, DdlPackageRat16, DdlPackageRat17, DdlPackageRat18, DdlPackageRat19 };
                HtmlInputHidden[] txtHidRate = new HtmlInputHidden[] { TxtSelrate, TxtSelrate1, TxtSelrate2, TxtSelrate3, TxtSelrate4, TxtSelrate5, TxtSelrate6, TxtSelrate7, TxtSelrate8, TxtSelrate9, TxtSelrate10, TxtSelrate11, TxtSelrate12, TxtSelrate13, TxtSelrate14, TxtSelrate15, TxtSelrate16, TxtSelrate17, TxtSelrate18, TxtSelrate19 };
                HtmlInputHidden[] txtHidPackage = new HtmlInputHidden[] { TxtHidRebind, TxtHidRebind1, TxtHidRebind2, TxtHidRebind3, TxtHidRebind4, TxtHidRebind5, TxtHidRebind6, TxtHidRebind7, TxtHidRebind8, TxtHidRebind9, TxtHidRebind10, TxtHidRebind11, TxtHidRebind12, TxtHidRebind13, TxtHidRebind14, TxtHidRebind15, TxtHidRebind16, TxtHidRebind17, TxtHidRebind18, TxtHidRebind19 };
                DropDownList[] txtPkgCnt = new DropDownList[] { txtPackage_Count, txtPackage1_Count, txtPackage2_Count, txtPackage3_Count, txtPackage4_Count,txtPackage5_Count, txtPackage6_Count, txtPackage7_Count, txtPackage8_Count, txtPackage9_Count, txtPackage10_Count, txtPackage11_Count, txtPackage12_Count, txtPackage13_Count, txtPackage14_Count, txtPackage15_Count, txtPackage16_Count, txtPackage17_Count, txtPackage18_Count, txtPackage19_Count };
                TextBox[] PkgSubTotalCntrl = new TextBox[] { lblPackage_SubTotal, lblPackage1_SubTotal, lblPackage2_SubTotal, lblPackage3_SubTotal, lblPackage4_SubTotal, lblPackage5_SubTotal, lblPackage6_SubTotal, lblPackage7_SubTotal, lblPackage8_SubTotal, lblPackage9_SubTotal, lblPackage10_SubTotal, lblPackage11_SubTotal, lblPackage12_SubTotal, lblPackage13_SubTotal, lblPackage14_SubTotal, lblPackage15_SubTotal, lblPackage16_SubTotal, lblPackage17_SubTotal, lblPackage18_SubTotal, lblPackage19_SubTotal };
                HtmlInputHidden[] txtHidstayx = new HtmlInputHidden[] { txtHidstay, txtHidstay1, txtHidstay2, txtHidstay3, txtHidstay4 ,txtHidstay5, txtHidstay6, txtHidstay7, txtHidstay8, txtHidstay9, txtHidstay10, txtHidstay11, txtHidstay12, txtHidstay13, txtHidstay14, txtHidstay15, txtHidstay16, txtHidstay17, txtHidstay18, txtHidstay19 };
                HtmlInputHidden[] pkgNoofStayCountControl = new HtmlInputHidden[] { hidPackage_NoofStay_Count, hidPackage1_NoofStay_Count, hidPackage2_NoofStay_Count, hidPackage3_NoofStay_Count, hidPackage4_NoofStay_Count, hidPackage5_NoofStay_Count, hidPackage6_NoofStay_Count, hidPackage7_NoofStay_Count, hidPackage8_NoofStay_Count, hidPackage9_NoofStay_Count, hidPackage10_NoofStay_Count, hidPackage11_NoofStay_Count, hidPackage12_NoofStay_Count, hidPackage13_NoofStay_Count, hidPackage14_NoofStay_Count, hidPackage15_NoofStay_Count, hidPackage16_NoofStay_Count, hidPackage17_NoofStay_Count, hidPackage18_NoofStay_Count, hidPackage19_NoofStay_Count };

                for (int i = 0; i < txtPackage.Length; i++)
                {

                    txtPackage[i].Attributes.Add("onfocus", "javascript:SetContextKey('onload');");
                    txtPackage[i].Attributes.Add("onkeyup", "javascript:ValidatePackageAval(" + txtPackage[i].ClientID + "," + txtHidPackage[i].ClientID + ",event);");
                    txtPackage[i].Attributes.Add("onBlur", "javascript:ValidatePackagename(" + txtPackage[i].ClientID + "," + ddlpackgeRate[i].ClientID + "," + txtPkgCnt[i].ClientID + ");");
                    ddlpackgeRate[i].Attributes.Add("onchange", "javascript:GetSelRate(" + ddlpackgeRate[i].ClientID + "," + txtHidRate[i].ClientID + ");");
                    txtPkgCnt[i].Attributes.Add("onchange", "javascript:GetStaycount(" + txtPkgCnt[i].ClientID + "," + txtHidstayx[i].ClientID + ");");
                    txtPackage[i].Attributes.Add("onpaste", "JavaScript:return false;");
                    //txtPkgCnt[i].Attributes.Add("onBlur", "javascript:CalculateTrCost();");
                    //txtPkgCnt[i].Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                    //txtPkgCnt[i].Items.AddRange(objHelperBAL.GetNoofStay());
                    // txtPkgCnt[i].Attributes.Add("onchange", "javascript:CalculateTrCost();");

                    txtPkgCnt[i].Enabled = false;
                    PkgSubTotalCntrl[i].Attributes.Add("readonly", "true");

                    string[] noofstayhdn = pkgNoofStayCountControl[i].Value.Split('|');
                    txtPkgCnt[i].DataSource = noofstayhdn;
                    txtPkgCnt[i].DataBind();
                    if (txtPkgCnt[i].Items.FindByValue(txtHidstayx[i].Value.ToString()) != null)
                    {
                        txtPkgCnt[i].Items.FindByValue(txtHidstayx[i].Value.ToString()).Selected = true;
                    }

                }

                if (IsPostBack)
                {
                    if (!String.IsNullOrEmpty(Request.Form["txtAadharCardNo"]))
                    {
                        txtAadharCardNo.Attributes.Add("value", Request.Form["txtAadharCardNo"].ToString());
                    }
                }
                if (Request.QueryString["refno"] != null)
                {
                    decRefno = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"]);
                }
                if (Request.QueryString["pid"] != null)
                {
                    decPid = QueryStringModule.DecryptParam("pid", Request.QueryString["pid"]);
                }
                if (Request.QueryString["reqtype"] != null)
                {
                    decreqtype = QueryStringModule.DecryptParam("reqtype", Request.QueryString["reqtype"]);
                }
                if (Request.QueryString["DraftStatus"] != null)
                {
                    decDraftStatus = QueryStringModule.DecryptParam("DraftStatus", Request.QueryString["DraftStatus"]);
                }
                if (Request.QueryString["IsEmergency"] != null)
                {
                    decIsEmergency = QueryStringModule.DecryptParam("IsEmergency", Request.QueryString["IsEmergency"]);
                }
                if (Request.QueryString["TPACodeY"] != null)
                {
                    decTPACodeY = QueryStringModule.DecryptParam("TPACodeY", Request.QueryString["TPACodeY"]);
                }
                if (Request.QueryString["hid"] != null)
                {
                    dechid = QueryStringModule.DecryptParam("hid", Request.QueryString["hid"]);
                }
                if (Request.QueryString["InscompcodeY"] != null)
                {
                    decInscompcodeY = QueryStringModule.DecryptParam("InscompcodeY", Request.QueryString["InscompcodeY"]);
                }
                if (!IsPostBack)
                {
                    if (decRefno != null)
                    {
                        if (decRefno != null && (decRefno.Length > 3 && decRefno.Length < 31))
                        {
                            if (objHelperBAL.CheckBlackList(decRefno))
                            {
                                Session["msg"] = "Invalid Ref No.";
                                //Server.Transfer("TPAInbox.aspx", false);
                                Response.Redirect("~/PPN/TPA/UI/TPAInbox.aspx");
                            }
                            else
                            {
                                CBLIllnessReasons.Attributes.Add("onClick", "return CheckBoxListSelect()");
                                //BtnSubmit.Attributes.Add("onclick", "return FinalValidation();");
                                TxtMainMemIncome.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                                txtage.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                                txtmobile.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                                PostalCodeTB.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                                txttcost.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                                ddlsex.Attributes.Add("Onchange", "javascript:return ShowHideMaternity();");
                                TxtMin.Attributes.Add("OnChange", "javascript:return ValidateMinute();");
                                txtICUStay.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                                txtRoomStay.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                                txtICUStay.Attributes.Add("onpaste", "JavaScript:return false;");
                                txtRoomStay.Attributes.Add("onpaste", "JavaScript:return false;");
                                rbtnTreatementType.Attributes.Add("OnClick", "javascript:return ShowHideExpectedDateSurgery();");
                                //Karthick Aadhar Card No on 09/04/2015
                                txtAadharCardNo.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                                TextBox[] AspTextCharges = new TextBox[] { TxtDiet };
                                HtmlInputText[] HtmlTextCharges = new HtmlInputText[] { txtrrent, txtdfee, txtdurstay, Txtdutydoctor, Txtnursingcharges, txticucharge, txtmedicine, txticharge, TxtSurgeonCharges, TxtAsstSurgeon, TxtAnesthesia, txtexpen, TxtImplantCharge, TxtConsumables, TxtBedsidecharges, txtothers };
                                for (int i = 0; i < HtmlTextCharges.Length; i++)
                                {
                                    HtmlTextCharges[i].Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                                    HtmlTextCharges[i].Attributes.Add("onpaste", "javascript:return false;");
                                }
                                for (int i = 0; i < AspTextCharges.Length; i++)
                                {
                                    AspTextCharges[i].Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                                    AspTextCharges[i].Attributes.Add("onpaste", "javascript:return false;");
                                }




                                DdlMembCategory.Items.AddRange(objHelperBAL.GetCaste());
                                ddlMaritalStatus.Items.AddRange(objHelperBAL.GetMaritalStatus());

                                GetAffiliatedProvider();
                                DdlPackageRate.DataBind();
                                DdlRelation.Items.AddRange(objHelperBAL.GetRelation());
                                CBLIllnessReasons.Items.AddRange(objHelperBAL.GetPresentIllnessCause());
                                CBLAnesthesiaType.Items.AddRange(objHelperBAL.GetTypeofAnesthesia());

                                FillRereralDetails();
                                try
                                {
                                    GetHISPatientDetails(Convert.ToString(decRefno));
                                }
                                catch (Exception ex)
                                { }
                                if (decPid != null)
                                {
                                    string pid = Convert.ToString(decPid);
                                    FillPatientDetails(pid);
                                }
                                else if ((decRefno != null) && (decreqtype != null))
                                {
                                    string refno = Convert.ToString(decRefno);
                                    string reqtype = Convert.ToString(decreqtype);
                                    if ((refno.Length > 5) && (refno.Length <= 30))
                                    {
                                        if (objHelperBAL.CheckBlackList(refno))
                                        {
                                            MessageLBL.Text = "Invalid Refno.";
                                        }
                                        else
                                        {
                                            if (reqtype.Equals("rerequest"))
                                            {
                                                if (ObjPreAuthBAL.isPayerCoordinatorInfo(refno)) // Disable the payercoordinatior info
                                                {
                                                    DisableLiasonOfficeControl();
                                                }
                                                a_ppnhome.Visible = true;
                                                MessageLBL.Text = "Preauth Re-Request for RefNo: " + refno;
                                                ViewState["refno"] = refno;
                                                BtnSubmit.Text = "Re-Request";
                                                ViewState["btnType"] = "Re-Request";
                                                FillReRequestDetails(refno);
                                                FillPreauthEarlierRefno(refno);
                                            }
                                        }
                                    }
                                    else
                                    {
                                        MessageLBL.Text = "Invalid Refno.";
                                    }
                                }
                                else if ((decRefno != null) && (decDraftStatus != null))
                                {
                                    string refno = Convert.ToString(decRefno);
                                    bool IsEmergency = false;
                                    //if (decIsEmergency != "")
                                    //{
                                    //    IsEmergency = Convert.ToBoolean(decIsEmergency);
                                    //}

                                    if (decIsEmergency != "")
                                    {
                                        if (Boolean.TryParse(decIsEmergency, out IsEmergency))
                                        {
                                        }
                                    }

                                    if (objHelperBAL.CheckBlackList(refno))
                                    {
                                        MessageLBL.Text = "Invalid Refno.";
                                    }
                                    else
                                    {
                                        string DraftStatus = Convert.ToString(decDraftStatus);
                                        if (DraftStatus.Equals("SENT"))
                                        {

                                            FillReRequestDetails(refno);
                                            FillPreauthEarlierRefno(refno);
                                            BtnSubmit.Visible = false;
                                            Reset1.Visible = false;
                                        }
                                        else
                                        {
                                            PreauthLiasonOfficerInfo(refno, IsEmergency);
                                            DisableLiasonOfficeControl();
                                            //RadioButtonList1.Items.Add("SUBMITTED");
                                            //RadioButtonList1.Items.Add("EMERGENCY");
                                            RadioButtonList1.Items.AddRange(objHelperBAL.GetPreauthRequestType());
                                        }
                                    }
                                }
                                else
                                {
                                    //RadioButtonList1.Items.Add("SUBMITTED");
                                    //RadioButtonList1.Items.Add("EMERGENCY");
                                    RadioButtonList1.Items.AddRange(objHelperBAL.GetPreauthRequestType());

                                    if (decTPACodeY != null)
                                    {
                                        string TPACodeY = Convert.ToString(decTPACodeY);
                                        CustomizeLabelHeader(TPACodeY);
                                        CustomizeLabelText(TPACodeY);
                                    }
                                }
                            }
                        }
                        else
                        {
                            Session["msg"] = "Invalid Ref No.";
                            //Server.Transfer("TPAInbox.aspx", false);
                            Response.Redirect("~/PPN/TPA/UI/TPAInbox.aspx");
                        }
                    }
                    else
                    {
                        Session["msg"] = "Invalid Ref No.";
                        //Server.Transfer("TPAInbox.aspx", false);
                        Response.Redirect("~/PPN/TPA/UI/TPAInbox.aspx");
                    }

                    //Added by Nithya on 15/5/2015 - Freeze Buttons
                    if (decRefno != null)
                    {
                        freezeButtons(decRefno.ToString());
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
            MessageLBL.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            MessageLBL.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
        finally
        {
            objHelperBAL = null;
        }
    }

    private void GetHISPatientDetails(string refno)
    {
        DataTable dt = ObjPreAuthBAL.GetHISPatientDetails(refno);
        //ConvertJsonToDatatable objgrid=null;
        //DataTable dtgrid = null;
        if (dt != null)
        {
            if (dt.Rows.Count > 0)
            {
                trhispatientdetails.Visible = true;
                trhispatientdetailsgrid.Visible = true;
                grid_hispatientdetails.DataSource = dt;
                grid_hispatientdetails.DataBind();
                // dtgrid = ConvertJsonToDatatable.ConvertJsonToDatatables(dt);
                // if (dtgrid.Rows.Count > 0)
                // {


                // }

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
                        BtnSubmit.Visible = false;
                        return;
                    }
                }
            }
        }
    }

    protected void View_PackageRate_Click(object sender, EventArgs e)
    {
        try
        {
            string payercode = Convert.ToString(Session["entitycode"]);
            string providercode = DdlProvider.SelectedValue;
            string providername = DdlProvider.SelectedItem.Text;
            if (Check_PackageRateAvailable(payercode, providercode))
            {
                // Response.Write("<script language=\"JavaScript\">popup_window=window.open(\"TPAViewPackageRate.aspx?Providercode=" + providercode + "&Providername=" + providername + "\",'popup_window','width=1100,height=700,scrollbars=yes,resizable=yes','popup_window.focus()');</script>");
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.open(\"TPAViewPackageRate.aspx?Providercode=" + providercode + "&Providername=" + providername + "\",'popup_window','width=1100,height=600,scrollbars=yes,resizable=yes','popup_window.focus()');", true);

            }
            else
            {
                //Response.Write("<script language=\"JavaScript\">alert('Package Rate for " + providername + " is Not Available !');</script>");
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Package Rate for " + providername + " is Not Available !');", true);

            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            MessageLBL.Text = Err_Text;
            appErr.Err_Log_Write("View_PackageRate_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            MessageLBL.Text = Err_Text;
            appErr.Err_Log_Write("View_PackageRate_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void BtnSaveYes_Click(object sender, EventArgs e)
    {
        try
        {
            saveData();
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
            Response.Redirect("~/PPN/Hospital/UI/HospitalPreauthInbox.aspx");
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
    /* protected void BtnSubmit_Click(object sender, EventArgs e)
     {
         try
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
         catch (HttpException ex)
         {
             MessageLBL.Text = "There seems to be Network Problem.";
         }
         catch (Exception ex)
         {
             MessageLBL.Text = ex.ToString();
         }
     }*/

    protected void saveData()
    {
        try
        {
            objHelperDateUI = new HelperDateUI();

            TextBox[] txtPackage = new TextBox[] { TxtPackage, TxtPackage1, TxtPackage2, TxtPackage3, TxtPackage4, TxtPackage5, TxtPackage6, TxtPackage7, TxtPackage8, TxtPackage9, TxtPackage10, TxtPackage11, TxtPackage12, TxtPackage13, TxtPackage14, TxtPackage15, TxtPackage16, TxtPackage17, TxtPackage18, TxtPackage19 };
            DropDownList[] ddlpackgeRate = new DropDownList[]{ DdlPackageRate, DdlPackageRat1, DdlPackageRat2, DdlPackageRat3, DdlPackageRat4, DdlPackageRat5, DdlPackageRat6, DdlPackageRat7, DdlPackageRat8, DdlPackageRat9, DdlPackageRat10, DdlPackageRat11, DdlPackageRat12, DdlPackageRat13, DdlPackageRat14, DdlPackageRat15, DdlPackageRat16, DdlPackageRat17, DdlPackageRat18, DdlPackageRat19 };
            HtmlInputHidden[] txtHidRate = new HtmlInputHidden[]{ TxtSelrate, TxtSelrate1, TxtSelrate2, TxtSelrate3, TxtSelrate4, TxtSelrate5, TxtSelrate6, TxtSelrate7, TxtSelrate8, TxtSelrate9, TxtSelrate10, TxtSelrate11, TxtSelrate12, TxtSelrate13, TxtSelrate14, TxtSelrate15, TxtSelrate16, TxtSelrate17, TxtSelrate18, TxtSelrate19 };        
            HtmlInputHidden[] txtHidAllRate = new HtmlInputHidden[]{ TxtHidRebind, TxtHidRebind1, TxtHidRebind2, TxtHidRebind3, TxtHidRebind4, TxtHidRebind5, TxtHidRebind6, TxtHidRebind7, TxtHidRebind8, TxtHidRebind9, TxtHidRebind10, TxtHidRebind11, TxtHidRebind12, TxtHidRebind13, TxtHidRebind14, TxtHidRebind15, TxtHidRebind16, TxtHidRebind17, TxtHidRebind18, TxtHidRebind19 };       
            HtmlInputHidden[] txtHidstayx = new HtmlInputHidden[] { txtHidstay, txtHidstay1, txtHidstay2, txtHidstay3, txtHidstay4, txtHidstay5, txtHidstay6, txtHidstay7, txtHidstay8, txtHidstay9, txtHidstay10, txtHidstay11, txtHidstay12, txtHidstay13, txtHidstay14, txtHidstay15, txtHidstay16, txtHidstay17, txtHidstay18, txtHidstay19 };

            string selrate = "";
            string avalrates = "";
            char[] ch = new char[] { '|' };
            string[] Allrates = new string[] { };
            for (int pcont = 0; pcont < txtPackage.Length; pcont++)
            {
                ddlpackgeRate[pcont].Items.Clear();
                selrate = txtHidRate[pcont].Value.Trim();
                avalrates = txtHidAllRate[pcont].Value.Trim();

                Allrates = avalrates.Split(ch);
                ddlpackgeRate[pcont].Items.Insert(0, "Select");
                ddlpackgeRate[pcont].Items[0].Value = "Select";
                for (int i = 0; i < Allrates.Length; i++)
                {
                    ddlpackgeRate[pcont].Items.Insert(i + 1, Allrates[i].Trim());
                    ddlpackgeRate[pcont].Items[i + 1].Value = Allrates[i].Trim();
                }
                if (ddlpackgeRate[pcont].Items.FindByText(selrate) != null)
                {
                    ddlpackgeRate[pcont].Items.FindByText(selrate).Selected = true;
                }
            }

            if (FinalValidation())
            {
                if ((decRefno != null) && (decreqtype != null))
                {
                    //UpdateReRequest();
                    ObjPreAuthBAL = new PreAuthBAL();
                    string tparesponse = "";
                    string claimstatus = "";
                    DataTable dt = ObjPreAuthBAL.GetPreAuthResponseAmount(decRefno.ToString());
                    if (dt.Rows.Count > 0)
                    {
                        DataRow row = dt.Rows[0];
                        tparesponse = row["tparesponse"].ToString();
                        claimstatus = row["CLAIMSTATUS"].ToString();
                    }
                    if (tparesponse.Length == 0 || claimstatus != "UNSUBMITTED")
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Request has already been processed.');", true);
                    }
                    else
                    {
                        UpdateReRequest();
                    }
                }
                else
                {
                    UpdateToDataBase();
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
            appErr.Err_Log_Write("saveData ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            MessageLBL.Text = Err_Text;
            appErr.Err_Log_Write("saveData ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void DdlProvider_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            fillZone();
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            MessageLBL.Text = Err_Text;
            appErr.Err_Log_Write("DdlProvider_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            MessageLBL.Text = Err_Text;
            appErr.Err_Log_Write("DdlProvider_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    //private void postPreAuth(string nextRefNo, string TPACode, string hospName, string Userid, string requestDT, string hospCode, decimal ap, string timediff)
    //{
    //    //String progID;
    //    com.healthsprint.hsint.WebCOM iweb;

    //    StringWriter writer;
    //    XmlSerializer ser;
    //    PreAuth pAuth = new PreAuth();
    //    try
    //    {
    //        pAuth.InstrumentType = "preauth";
    //        pAuth.REFNO_Var = nextRefNo;

    //        pAuth.PR_NAME_Var = txtpname.Value.Trim();
    //        pAuth.PR_SEX_Var = ddlsex.SelectedItem.Text;
    //        pAuth.PR_CORP_Var = txtcorporate.Text.Trim();

    //        pAuth.PR_TPA_Var = DdlProvider.SelectedItem.Text;
    //        pAuth.PR_TPAID_Var = txttpaid.Value.Trim();
    //        pAuth.PR_MOBILE_Var = txtmobile.Value.Trim();
    //        pAuth.PR_POLTYPE_Var = txtcardtype.Text.Trim();
    //        pAuth.PR_POLNO_Var = txtpolno.Value.Trim();
    //        pAuth.USERID_Var = Userid;
    //        pAuth.DATETIME_Var = requestDT;

    //        string address = txtaddr.Value.Trim();
    //        if (address.Length > 75)
    //        {
    //            address = address.Substring(0, 75);
    //        }
    //        string pdiag1 = txtpdiagnosis1.Text.Trim();
    //        if (pdiag1.Length > 200)
    //        {
    //            pdiag1 = pdiag1.Substring(0, 200);
    //        }
    //        string pdiag2 = txtpdiagnosis2.Text.Trim();
    //        if (pdiag2.Length > 200)
    //        {
    //            pdiag2 = pdiag2.Substring(0, 200);
    //        }
    //        string casesheet = txtcasheet.Value.Trim();
    //        if (casesheet.Length > 1000)
    //        {
    //            casesheet = casesheet.Substring(0, 1000);
    //        }
    //        string causeinjury = txtinjuri.Value.Trim();
    //        if (causeinjury.Length > 150)
    //        {
    //            causeinjury = causeinjury.Substring(0, 150);
    //        }

    //        pAuth.PR_ADD_Var = address;
    //        pAuth.PR_MAILID_Var = txtmail.Value.Trim();
    //        pAuth.EMPLOYEENAME_Var = txtEmpName.Value.Trim();
    //        pAuth.PR_CORPID_Var = txtEmpID.Value.Trim(); //Newly Added
    //        string inscompcode = "";
    //        if (DdlInsComp.SelectedIndex > 0)
    //        {
    //            inscompcode = DdlInsComp.SelectedValue;
    //        }
    //        pAuth.INSCOMPANY_Var = inscompcode; //Newly Added

    //        string packagename = "";
    //        string packagerate = "";
    //        if (TxtPackage.Text.Trim().Length > 3)
    //        {
    //            if (TxtSelrate.Value.Trim().Length > 0)
    //            {
    //                packagename = TxtPackage.Text.Trim();
    //                packagerate = TxtSelrate.Value.Trim();
    //            }
    //        }
    //        pAuth.PACKAGENAME_Var = packagename; //Newly Added
    //        pAuth.PACKAGERATE_Var = packagerate; //Newly Added

    //        pAuth.IMPLANTNAME_Var = TxtImplantName.Text.Trim(); //Newly Added
    //        pAuth.TOKEN_VAL_Var = ""; //For CGHS 

    //        string relation = "";
    //        if (DdlRelation.SelectedIndex > 0)
    //        {
    //            relation = DdlRelation.SelectedItem.Value;
    //        }
    //        pAuth.RELATION_Var = relation;
    //        pAuth.TPACODE_Var = TPACode;
    //        pAuth.PR_AGE_Var = txtage.Value.Trim() + " " + DDlage.SelectedItem.Text;
    //        pAuth.CITY_Var = CityTB.Text.Trim();
    //        pAuth.COUNTRY_Var = CountryTB.Text.Trim();
    //        pAuth.POSTCODE_Var = PostalCodeTB.Text.Trim();
    //        pAuth.TPAZONE_Var = DDLtpaZone.SelectedItem.Text;

    //        pAuth.IP_OPNO_Var = TXTIPNum.Value.Trim();
    //        pAuth.ADAILMENT_Var = txtailment.Value.Trim();
    //        pAuth.DURADALIMENT_Var = txtdofpail.Value.Trim();
    //        pAuth.EARHISOFAILMENT_Var = txtehistory.Value.Trim();
    //        pAuth.RELAVENTCLINFIND_Var = txtcfinding.Value.Trim();

    //        string tempval = "";
    //        char[] ch = new char[] { '-' };
    //        tempval = rbPredis.SelectedValue + "-" + TxtComplication.Text.Trim();
    //        pAuth.ANYPREDIS_Var = tempval.Trim(ch);
    //        pAuth.PDIAGNOSIS1_Var = pdiag1;
    //        pAuth.ICD1_Var = TxtICD1.Text.Trim();
    //        pAuth.PDIAGNOSIS2_Var = pdiag2;
    //        pAuth.ICD2_Var = TxtICD2.Text.Trim();

    //        pAuth.INVESTIGATION_Var = txtinvest.Value.Trim();
    //        pAuth.CPTCODE1_Var = TxtCPT1.Text.Trim();
    //        pAuth.INTENSIVECARE_Var = txtintensive.Value.Trim();
    //        pAuth.CPTCODE2_Var = TxtCPT2.Text.Trim();
    //        pAuth.MEDICALMANGEMENT_Var = txtmedical.Value.Trim();
    //        pAuth.CPTCODE3_Var = TxtCPT3.Text.Trim();
    //        pAuth.SURGICALMANAGEMENT_Var = txtsmanage.Value.Trim();
    //        pAuth.CPTCODE4_Var = TxtCPT4.Text.Trim();
    //        pAuth.PROPOSEDOTHERS_Var = txtprothers.Value.Trim();
    //        pAuth.CPTCODE5_Var = TxtCPT5.Text.Trim();

    //        pAuth.BP_Var = txtBP.Text.Trim();
    //        pAuth.CSV_Var = txtCVS.Text.Trim();
    //        pAuth.PA_Var = txtPA.Text.Trim();
    //        pAuth.RS_Var = txtRS.Text.Trim();

    //        tempval = rbHT.SelectedValue + "-" + txtHT.Text.Trim();
    //        pAuth.HYPERTENSION_Var = tempval.Trim(ch);
    //        tempval = rbDiabetic.SelectedValue + "-" + txtDiabetic.Text.Trim();
    //        pAuth.DIABETICS_Var = tempval.Trim(ch);
    //        tempval = rbHeart.SelectedValue + "-" + txtHeart.Text.Trim();
    //        pAuth.HEARTDISEASE_Var = tempval.Trim(ch);
    //        tempval = rbCOPD.SelectedValue + "-" + txtcopd.Text.Trim();
    //        pAuth.COPD_Var = tempval.Trim(ch);
    //        tempval = rbAsthama.SelectedValue + "-" + txtAsthama.Text.Trim();
    //        pAuth.ASTHMA_Var = tempval.Trim(ch);
    //        tempval = rbSTD.SelectedValue + "-" + txtstd.Text.Trim();
    //        pAuth.STD_Var = tempval.Trim(ch);
    //        tempval = rbDiseases.SelectedValue + "-" + txtDiseases.Text.Trim();
    //        if (tempval.Length > 100)
    //        {
    //            tempval = tempval.Substring(0, 100);
    //        }
    //        pAuth.PREOTHERS_Var = tempval.Trim(ch);


    //        pAuth.CAUSEOFINJURY_Var = causeinjury;
    //        pAuth.DATEOFINJURY_Var = txtinjurydate.Text.Trim();
    //        pAuth.FIR_Var = rbDocCer.SelectedValue;

    //        tempval = rbDrugsIntox.SelectedValue + "-" + txtAlcoholDrug.Text.Trim();
    //        pAuth.ALCOHOL_DRUGS_Var = tempval.Trim(ch);

    //        pAuth.G_Var = txtg.Value.Trim();
    //        pAuth.P_Var = txtp.Value.Trim();
    //        pAuth.L_Var = txtl.Value.Trim();
    //        pAuth.A_Var = txta.Value.Trim();
    //        pAuth.LMP_Var = txtlmp.Value.Trim();
    //        pAuth.EDD_Var = txtedd.Value.Trim();
    //        pAuth.EXPECTED_Var = ddlexpected.SelectedItem.Text;


    //        string roomno = TxtRoomNo.Text.Trim().Replace("|", "");
    //        string bedno = TxtBedNo.Text.Trim().Replace("|", "");
    //        string roomtype = TxtRoomType.Value.Trim().Replace("|", "") + "|" + roomno + "|" + bedno;
    //        if (roomtype.Length > 50)
    //        {
    //            roomtype = roomtype.Substring(0, 50);
    //        }
    //        string addate = txtFromDate.Value.Trim() + " " + ddlhour.SelectedValue + ":" + TxtMin.Text.Trim() + " " + ddlampm.SelectedItem.Text;
    //        pAuth.ADATE_Var = addate;  // append Hour:Minute:Second with date
    //        pAuth.DDATE_Var = txtToDate.Value.Trim();
    //        pAuth.DURSTAY_Var = txtdurstay.Value.Trim();
    //        pAuth.ROOMTYPE_Var = roomtype;
    //        pAuth.ROOMRENT_Var = txtrrent.Value.Trim();
    //        pAuth.MEDICINE_Var = txtmedicine.Value.Trim();
    //        pAuth.SEREXPENCIES_Var = txtexpen.Value.Trim();
    //        pAuth.TREATDOCTOR_Var = TxtDocName.Text.Trim();
    //        pAuth.DOCPHNNO_Var = txtdphone.Value.Trim();

    //        pAuth.HOSPREQUEST_Var = RadioButtonList1.SelectedValue;

    //        pAuth.DOCFEES_Var = txtdfee.Value.Trim();
    //        pAuth.INVCHARGES_Var = txticharge.Value.Trim();
    //        pAuth.OTHERS_Var = txtothers.Value.Trim();
    //        pAuth.TREATMENTCOST_Var = hidtcost.Value.Trim();

    //        pAuth.TCINWORDS_Var = HidCostWords.Value.Trim();
    //        pAuth.HOSPNAME_Var = hospName;
    //        pAuth.CASESHEET_Var = casesheet;
    //        pAuth.PATIENTID_Var = txtregno.Value.Trim();
    //        pAuth.HOSPCLAIMREQ_Var = "UNSUBMITTED";
    //        pAuth.HIST_TABLE_SIZE_Var = "1";

    //        string[] filename = (string[])ViewState["Files"];

    //        pAuth.FILE1_Var = filename[0];
    //        pAuth.FILE2_Var = filename[1];
    //        pAuth.FILE3_Var = filename[2];
    //        pAuth.FILE4_Var = filename[3];

    //        //new add field for mediassist integration

    //        pAuth.FILE5_Var = "";
    //        pAuth.FILE6_Var = "";
    //        pAuth.FILE7_Var = "";
    //        pAuth.FILE8_Var = "";
    //        pAuth.FILE9_Var = "";
    //        pAuth.FILE10_Var = "";
    //        pAuth.FILE11_Var = "";
    //        pAuth.FILE12_Var = "";
    //        pAuth.FILE13_Var = "";
    //        pAuth.FILE14_Var = "";
    //        pAuth.FILE15_Var = "";
    //        pAuth.FILE16_Var = "";
    //        pAuth.FILE17_Var = "";
    //        pAuth.FILE18_Var = "";
    //        pAuth.FILE19_Var = "";
    //        pAuth.FILE20_Var = "";


    //        pAuth.REMARKS1_Var = txtremark1.Text.Trim();
    //        pAuth.REMARKS2_Var = txtremark2.Text.Trim();
    //        pAuth.REMARKS3_Var = txtremark3.Text.Trim();
    //        pAuth.REMARKS4_Var = txtremark4.Text.Trim();

    //        //new add field for mediassist integration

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

    //        pAuth.AMOUNT_Var = "0";
    //        pAuth.ADVISEDBY_var = "0";

    //        pAuth.PREAUTHSTATUS_Var = RadioButtonList1.SelectedValue;  //at hospital       
    //        pAuth.TPARESPONSE_Var = null;                              //at hospital
    //        pAuth.APPAMOUNT_Var = 0.00;                                //at hospital
    //        pAuth.APPAMOUNTWORDS_Var = "";                             //at hospital      
    //        pAuth.TOTALAPPAMOUNT_Var = 0.00;                           //at hospital
    //        pAuth.HOSPCODE_Var = hospCode;
    //        pAuth.TIMEDIFF_Var = timediff;


    //        writer = new StringWriter();
    //        ser = new XmlSerializer(pAuth.GetType());
    //        ser.Serialize(writer, pAuth);

    //        iweb = new com.healthsprint.hsint.WebCOM();
    //        iweb.postPreAuth(TPACode, writer.ToString());

    //    }
    //catch (ThreadAbortException ex)
    //{
    //}
    //    catch (HttpException ex)
    //    {
    //        //Added by Karthick Hiding error log from user on 16/03/2016
    //        MessageLBL.Text = Err_Text;
    //        appErr.Err_Log_Write("postPreAuth ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
    //    }
    //    catch (Exception ex)
    //    {
    //        //Added by Karthick Hiding error log from user on 16/03/2016
    //        MessageLBL.Text = Err_Text;
    //        appErr.Err_Log_Write("postPreAuth ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
    //    }
    //}

    //private void postPreAuth_ReRequest(string requestDT, string timediff, string pay, string fir, string drug)
    //{
    //    PreAuth pAuth = null;
    //    try
    //    {
    //        String progID;
    //        com.healthsprint.hsint.WebCOM iweb;
    //        StringWriter writer;
    //        XmlSerializer ser;
    //        string Userid = Session["userid"].ToString();
    //        string[] fnArr;

    //        if (ViewState["fileArray"] != null)
    //        {
    //            fnArr = (string[])ViewState["fileArray"];
    //        }
    //        else
    //        {
    //            fnArr = new string[20];
    //            for (int i = 0; i < 20; i++)
    //            {
    //                fnArr[i] = "";
    //            }
    //        }

    //        pAuth = new PreAuth();
    //        string refNo = Convert.ToString(decRefno).Trim();
    //        string TPACode = DdlProvider.SelectedValue;
    //        pAuth.InstrumentType = "REREQUEST";

    //        pAuth.REFNO_Var = refNo;
    //        pAuth.PR_NAME_Var = txtpname.Value.Trim();
    //        pAuth.PR_AGE_Var = txtage.Value.Trim() + " " + DDlage.SelectedItem.Text;
    //        // pAuth.PR_SEX_Var = Convert.ToString(SexTB.Text);
    //        pAuth.TPAZONE_Var = DDLtpaZone.SelectedItem.Text;
    //        pAuth.PR_SEX_Var = Convert.ToString(ddlsex.SelectedItem.Text);
    //        pAuth.PR_CORP_Var = Convert.ToString(txtcorporate.Text.Trim());
    //        pAuth.PR_CORPID_Var = txtEmpID.Value.Trim();
    //        pAuth.PR_TPA_Var = Convert.ToString(DdlProvider.SelectedItem);
    //        pAuth.PR_TPAID_Var = txttpaid.Value.Trim();
    //        pAuth.PR_MOBILE_Var = txtmobile.Value.Trim();
    //        pAuth.PR_POLTYPE_Var = Convert.ToString(txtcardtype.Text.Trim());
    //        pAuth.PR_POLNO_Var = txtpolno.Value.Trim();
    //        pAuth.USERID_Var = Userid;
    //        pAuth.DATETIME_Var = requestDT;
    //        pAuth.PR_ADD_Var = txtaddr.Value.Trim();
    //        pAuth.PR_MAILID_Var = txtmail.Value.Trim();
    //        pAuth.EMPLOYEENAME_Var = txtEmpName.Value.Trim();
    //        string relation = "";
    //        if (DdlRelation.SelectedIndex > 0)
    //        {
    //            relation = DdlRelation.SelectedItem.Value;
    //        }
    //        pAuth.RELATION_Var = relation;
    //        pAuth.TPACODE_Var = TPACode;

    //        pAuth.PR_CORPID_Var = txtEmpID.Value.Trim(); //Newly Added
    //        string inscompcode = "";
    //        if (DdlInsComp.SelectedIndex > 0)
    //        {
    //            inscompcode = DdlInsComp.SelectedValue;
    //        }
    //        pAuth.INSCOMPANY_Var = inscompcode; //Newly Added
    //        pAuth.PACKAGENAME_Var = TxtPackage1.Text.Trim(); //Newly Added
    //        pAuth.PACKAGERATE_Var = TxtSelrate1.Value.Trim(); //Newly Added
    //        pAuth.IMPLANTNAME_Var = TxtImplantName.Text.Trim(); //Newly Added
    //        pAuth.TOKEN_VAL_Var = ""; //For CGHS
    //        pAuth.HOSPCODE_Var = Convert.ToString(Session["entitycode"]);
    //        pAuth.HOSPNAME_Var = Convert.ToString(Session["entityname"]);
    //        pAuth.IP_OPNO_Var = TXTIPNum.Value.Trim();
    //        pAuth.ADAILMENT_Var = txtailment.Value.Trim();
    //        pAuth.DURADALIMENT_Var = txtdofpail.Value.Trim();
    //        pAuth.EARHISOFAILMENT_Var = txtehistory.Value.Trim();
    //        pAuth.RELAVENTCLINFIND_Var = txtcfinding.Value.Trim();
    //        pAuth.ANYPREDIS_Var = pay.ToString();
    //        pAuth.PDIAGNOSIS1_Var = Convert.ToString(txtpdiagnosis1.Text.Trim());
    //        pAuth.ICD1_Var = Convert.ToString(TxtICD1.Text.Trim());
    //        pAuth.PDIAGNOSIS2_Var = Convert.ToString(txtpdiagnosis2.Text.Trim());
    //        pAuth.ICD2_Var = Convert.ToString(TxtICD2.Text.Trim());
    //        pAuth.PDIAGNOSIS3_Var = "";
    //        pAuth.ICD3_Var = "";
    //        pAuth.PDIAGNOSIS4_Var = "";
    //        pAuth.ICD4_Var = "";
    //        pAuth.PDIAGNOSIS5_Var = "";
    //        pAuth.ICD5_Var = "";
    //        pAuth.INVESTIGATION_Var = txtinvest.Value.Trim();

    //        pAuth.CPTCODE1_Var = Convert.ToString(TxtCPT1.Text.Trim());
    //        pAuth.INTENSIVECARE_Var = txtintensive.Value;
    //        pAuth.CPTCODE2_Var = Convert.ToString(TxtCPT2.Text.Trim());
    //        pAuth.MEDICALMANGEMENT_Var = Convert.ToString(txtmedical.Value.Trim());
    //        pAuth.CPTCODE3_Var = Convert.ToString(TxtCPT3.Text.Trim());
    //        pAuth.SURGICALMANAGEMENT_Var = txtsmanage.Value;
    //        pAuth.CPTCODE4_Var = Convert.ToString(TxtCPT4.Text.Trim());
    //        pAuth.PROPOSEDOTHERS_Var = txtprothers.Value;
    //        pAuth.CPTCODE5_Var = Convert.ToString(TxtCPT5.Text.Trim());
    //        pAuth.BP_Var = txtBP.Text.Trim();
    //        pAuth.CSV_Var = txtCVS.Text.Trim();
    //        pAuth.PA_Var = txtPA.Text.Trim();
    //        pAuth.RS_Var = txtRS.Text.Trim();


    //        string hyperten = Convert.ToString(rbHT.SelectedValue) + "-" + txtHT.Text.Trim();
    //        if (hyperten.Length > 200)
    //        {
    //            hyperten = hyperten.Substring(0, 200);
    //        }
    //        string diabetics = Convert.ToString(rbDiabetic.SelectedValue) + "-" + txtDiabetic.Text.Trim();
    //        string heart = Convert.ToString(rbHeart.SelectedValue) + "-" + txtHeart.Text.Trim();
    //        string copd = Convert.ToString(rbCOPD.SelectedValue) + "-" + txtcopd.Text.Trim();
    //        string asthma = Convert.ToString(rbAsthama.SelectedValue) + "-" + txtAsthama.Text.Trim();
    //        string std = Convert.ToString(rbSTD.SelectedValue) + "-" + txtstd.Text.Trim();
    //        string others = Convert.ToString(rbDiseases.SelectedValue) + "-" + txtDiseases.Text.Trim();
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


    //        pAuth.CAUSEOFINJURY_Var = txtinjuri.Value.Trim();
    //        pAuth.DATEOFINJURY_Var = txtinjurydate.Text.Trim();
    //        pAuth.FIR_Var = fir.ToString();
    //        pAuth.ALCOHOL_DRUGS_Var = drug.ToString();
    //        pAuth.G_Var = txtg.Value.Trim();
    //        pAuth.P_Var = txtp.Value.Trim();
    //        pAuth.L_Var = txtl.Value.Trim();
    //        pAuth.A_Var = txta.Value.Trim();
    //        pAuth.LMP_Var = txtlmp.Value.Trim();
    //        pAuth.EDD_Var = txtedd.Value.Trim();
    //        pAuth.EXPECTED_Var = Convert.ToString(ddlexpected.SelectedItem);
    //        string addate = "";
    //        if (txtFromDate.Value.Trim().Length > 5)
    //        {
    //            addate = txtFromDate.Value.Trim() + " " + ddlhour.SelectedValue + ":" + TxtMin.Text.Trim() + " " + ddlampm.SelectedItem.Text;
    //        }

    //        pAuth.ADATE_Var = addate;
    //        pAuth.DDATE_Var = txtToDate.Value.Trim();
    //        pAuth.DURSTAY_Var = txtdurstay.Value.Trim();
    //        pAuth.ROOMTYPE_Var = TxtRoomType.Value.Trim();
    //        pAuth.ROOMRENT_Var = txtrrent.Value.Trim();
    //        pAuth.MEDICINE_Var = txtmedicine.Value.Trim();
    //        pAuth.SEREXPENCIES_Var = txtexpen.Value.Trim();
    //        pAuth.TREATDOCTOR_Var = TxtDocName.Text.Trim();
    //        pAuth.DOCPHNNO_Var = txtdphone.Value.Trim();
    //        pAuth.HOSPREQUEST_Var = Convert.ToString(RadioButtonList1.SelectedItem);
    //        pAuth.DOCFEES_Var = txtdfee.Value.Trim();
    //        pAuth.INVCHARGES_Var = txticharge.Value.Trim();
    //        pAuth.OTHERS_Var = txtothers.Value.Trim();
    //        pAuth.TREATMENTCOST_Var = hidtcost.Value.Trim();
    //        pAuth.TCINWORDS_Var = HidCostWords.Value.Trim();
    //        pAuth.CASESHEET_Var = txtcasheet.Value.Trim();
    //        pAuth.PATIENTID_Var = txtregno.Value.Trim();
    //        int hsize = Convert.ToInt32(ViewState["historyid"]) + 1;
    //        pAuth.HIST_TABLE_SIZE_Var = Convert.ToString(hsize);

    //        pAuth.PREAUTHSTATUS_Var = Convert.ToString(RadioButtonList1.SelectedItem);  //at hospital       
    //        pAuth.TPARESPONSE_Var = null;
    //        pAuth.AUTHORIZEDTIME_Var = null;

    //        pAuth.TIMEDIFF_Var = timediff;

    //        string updateQuery = "";
    //        if (ViewState["fileQuery"] != null)
    //        {
    //            if (Convert.ToString(ViewState["fileQuery"]).Length > 3)
    //            {
    //                updateQuery = "UPDATE BROWSER SET " + Convert.ToString(ViewState["fileQuery"]) + " WHERE REFNO='" + refNo + "'";
    //            }
    //        }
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
    //        pAuth.REMARKS1_Var = txtremark1.Text.Trim();
    //        pAuth.REMARKS2_Var = txtremark2.Text.Trim();
    //        pAuth.REMARKS3_Var = txtremark3.Text.Trim();
    //        pAuth.REMARKS4_Var = txtremark4.Text.Trim();
    //        pAuth.REMARKS5_Var = txtremark5.Text.Trim();
    //        pAuth.REMARKS6_Var = txtremark6.Text.Trim();
    //        pAuth.REMARKS7_Var = txtremark7.Text.Trim();
    //        pAuth.REMARKS8_Var = txtremark8.Text.Trim();
    //        pAuth.REMARKS9_Var = txtremark9.Text.Trim();
    //        pAuth.REMARKS10_Var = txtremark10.Text.Trim();
    //        pAuth.REMARKS11_Var = txtremark11.Text.Trim();
    //        pAuth.REMARKS12_Var = txtremark12.Text.Trim();
    //        pAuth.REMARKS13_Var = txtremark13.Text.Trim();
    //        pAuth.REMARKS14_Var = txtremark14.Text.Trim();
    //        pAuth.REMARKS15_Var = txtremark15.Text.Trim();
    //        pAuth.REMARKS16_Var = txtremark16.Text.Trim();
    //        pAuth.REMARKS17_Var = txtremark17.Text.Trim();
    //        pAuth.REMARKS18_Var = txtremark18.Text.Trim();
    //        pAuth.REMARKS19_Var = txtremark19.Text.Trim();
    //        pAuth.REMARKS20_Var = txtremark20.Text.Trim();

    //        pAuth.AMOUNT_Var = Convert.ToString(ViewState["Totalappamnt"]);
    //        pAuth.ADVISEDBY_var = Convert.ToString(ViewState["Treatcost"]);

    //        writer = new StringWriter();
    //        ser = new XmlSerializer(pAuth.GetType());
    //        ser.Serialize(writer, pAuth);

    //        iweb = new com.healthsprint.hsint.WebCOM();
    //        iweb.postPreAuth(TPACode, writer.ToString());

    //    }
    //catch (ThreadAbortException ex)
    //{
    //}
    //    catch (HttpException ex)
    //    {
    //        //Added by Karthick Hiding error log from user on 16/03/2016
    //        MessageLBL.Text = Err_Text;
    //        appErr.Err_Log_Write("postPreAuth_ReRequest ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
    //    }
    //    catch (Exception ex)
    //    {
    //        //Added by Karthick Hiding error log from user on 16/03/2016
    //        MessageLBL.Text = Err_Text;
    //        appErr.Err_Log_Write("postPreAuth_ReRequest ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
    //    }
    //    finally
    //    {
    //        pAuth = null;
    //    }
    //}

    protected void lbFile1_Click(object sender, EventArgs e)
    {
        try
        {
            string filename = lbFile1.Text.Trim();
            Download_Click(filename);
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            MessageLBL.Text = Err_Text;
            appErr.Err_Log_Write("lbFile1_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            MessageLBL.Text = Err_Text;
            appErr.Err_Log_Write("lbFile1_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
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
    protected void lnkUploadFile_Command(object sender, CommandEventArgs e)
    {
        try
        {
            string filename = string.Empty;
            string cmd = e.CommandArgument.ToString();
            if (cmd == "File1")
            {
                filename = lbFile1.Text.Trim();
                Download_Click(filename);
            }
            else if (cmd == "File2")
            {
                filename = lbFile2.Text.Trim();
                Download_Click(filename);
            }
            else if (cmd == "File3")
            {
                filename = lbFile3.Text.Trim();
                Download_Click(filename);
            }
            else if (cmd == "File4")
            {
                filename = lbFile4.Text.Trim();
                Download_Click(filename);
            }
            else if (cmd == "File5")
            {
                filename = lbFile5.Text.Trim();
                Download_Click(filename);
            }
            else if (cmd == "File6")
            {
                filename = lbFile6.Text.Trim();
                Download_Click(filename);
            }
            else if (cmd == "File7")
            {
                filename = lbFile7.Text.Trim();
                Download_Click(filename);
            }
            else if (cmd == "File8")
            {
                filename = lbFile8.Text.Trim();
                Download_Click(filename);
            }
            else if (cmd == "File9")
            {
                filename = lbFile9.Text.Trim();
                Download_Click(filename);
            }
            else if (cmd == "File10")
            {
                filename = lbFile10.Text.Trim();
                Download_Click(filename);
            }
            else if (cmd == "File11")
            {
                filename = lbFile11.Text.Trim();
                Download_Click(filename);
            }
            else if (cmd == "File12")
            {
                filename = lbFile12.Text.Trim();
                Download_Click(filename);
            }
            else if (cmd == "File13")
            {
                filename = lbFile13.Text.Trim();
                Download_Click(filename);
            }
            else if (cmd == "File14")
            {
                filename = lbFile14.Text.Trim();
                Download_Click(filename);
            }
            else if (cmd == "File15")
            {
                filename = lbFile15.Text.Trim();
                Download_Click(filename);
            }
            else if (cmd == "File16")
            {
                filename = lbFile16.Text.Trim();
                Download_Click(filename);
            }
            else if (cmd == "File17")
            {
                filename = lbFile17.Text.Trim();
                Download_Click(filename);
            }
            else if (cmd == "File18")
            {
                filename = lbFile18.Text.Trim();
                Download_Click(filename);
            }
            else if (cmd == "File19")
            {
                filename = lbFile19.Text.Trim();
                Download_Click(filename);
            }
            else if (cmd == "File20")
            {
                filename = lbFile20.Text.Trim();
                Download_Click(filename);
            }
            else if (cmd == "Hisfile")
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
            appErr.Err_Log_Write("lnkUploadFileImplants_Command ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            MessageLBL.Text = Err_Text;
            appErr.Err_Log_Write("lnkUploadFileImplants_Command ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team");
        }
    }
    protected void lbFile2_Click(object sender, EventArgs e)
    {
        try
        {
            string filename = lbFile2.Text.Trim();
            Download_Click(filename);
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            MessageLBL.Text = Err_Text;
            appErr.Err_Log_Write("lbFile2_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            MessageLBL.Text = Err_Text;
            appErr.Err_Log_Write("lbFile2_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void btnRelRefAdd_Click(object sender, EventArgs e)
    {
        if (validateRelatedPreauthRenNo())
        {
            DataTable dtRelRfno = new DataTable();

            dtRelRfno = (DataTable)ViewState["TBL_REL_REFNO"];
            if (dtRelRfno == null)
            {
                dtRelRfno = new DataTable();
                dtRelRfno.Columns.Add("REFNO");
                dtRelRfno.Columns.Add("REL_REFNO");
            }

            string strValue = txtRelatedRefNo.Text.Trim();
            string expression = "REL_REFNO='" + strValue + "'";
            DataRow[] drAvail = dtRelRfno.Select(expression);
            if (drAvail.Length == 0)
            {
                DataRow dRow = dtRelRfno.NewRow();
                dRow["REFNO"] = LBLRefId.Text;
                dRow["REL_REFNO"] = txtRelatedRefNo.Text;

                dtRelRfno.Rows.Add(dRow);
                ViewState["TBL_REL_REFNO"] = dtRelRfno;

                GV_RelRefNo.DataSource = dtRelRfno;
                GV_RelRefNo.DataBind();
                GV_RelRefNo.Visible = true;

            }
            else
            {
                txtRelatedRefNo.Text = "";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Related Preauth Ref. No: " + txtRelatedRefNo.Text + " is Existed.');", true);
                txtRelatedRefNo.Focus();
            }
        }
        txtRelatedRefNo.Text = "";
    }

    protected void GV_RelRefNo_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        DataTable dtRelRfno = new DataTable();
        string command = e.CommandName.ToString();
        int index = Convert.ToInt32(e.CommandArgument);
        if (command.Equals("Delete"))
        {
            dtRelRfno = (DataTable)ViewState["TBL_REL_REFNO"];
            if (dtRelRfno != null)
            {
                if (dtRelRfno.Rows.Count > 0)
                {
                    dtRelRfno.Rows.RemoveAt(index);
                }
                ViewState["TBL_REL_REFNO"] = dtRelRfno;

                GV_RelRefNo.DataSource = dtRelRfno;
                GV_RelRefNo.DataBind();
                txtRelatedRefNo.Text = "";
            }

        }
    }

    protected void GV_RelRefNo_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (!IsCallback)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                LinkButton lnkBtn = (LinkButton)e.Row.Cells[2].Controls[0];
                lnkBtn.Attributes.Add("onclick", "javascript:return ConfirmSave();");
            }
        }
    }

    protected void GV_RelRefNo_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {

    }

    #endregion

    #region PRIVATE METHODS
    private void FillPatientDetails(string pid)
    {
        string hid = dechid.ToString();
        string entitycode = Session["entitycode"].ToString();
        DataTable Dt = null;
        ObjPreAuthBAL = new PreAuthBAL();
        objHelperBAL = new HelperBAL();
        try
        {
            Dt = new DataTable();
            Dt = ObjPreAuthBAL.FillPatientDetails(pid, entitycode);
            if (Dt.Rows.Count > 0)
            {
                string PName = Dt.Rows[0]["PNAME"].ToString();
                //    Patient Information
                txtpname.Value = PName;
                //if (ddlsex.Items.FindByText(PName) != null)
                //{
                //    ddlsex.Items.FindByText(PName).Selected = true;
                //}
                txtage.Value = Dt.Rows[0]["PR_AGE"].ToString();// odr["PR_AGE"].ToString();

                if (DDlage.Items.FindByText(Dt.Rows[0]["PR_AGE_IN"].ToString()) != null)
                {
                    DDlage.Items.FindByText(Dt.Rows[0]["PR_AGE_IN"].ToString()).Selected = true;
                }
                if (ddlsex.Items.FindByText(Dt.Rows[0]["PR_SEX"].ToString()) != null)
                {
                    ddlsex.Items.FindByText(Dt.Rows[0]["PR_SEX"].ToString()).Selected = true;
                }
                if (DdlProvider.Items.FindByValue(Dt.Rows[0]["PR_TPA"].ToString()) != null)
                {
                    DdlProvider.Items.FindByValue(Dt.Rows[0]["PR_TPA"].ToString()).Selected = true;
                }
                fillZone();
                txttpaid.Value = Dt.Rows[0]["PR_TPAID"].ToString();
                TXTIPNum.Value = pid + "-" + hid;
                txtmobile.Value = Dt.Rows[0]["PR_MOBILE"].ToString();

                txtaddr.Value = Dt.Rows[0]["PR_ADD"].ToString();
                CityTB.Text = Dt.Rows[0]["CITY"].ToString();
                CountryTB.Text = Dt.Rows[0]["COUNTRY"].ToString();


                string corpid = Dt.Rows[0]["PR_CORP"].ToString();
                txtpatientOrgin.Text = Dt.Rows[0]["ORGIN_RTA"].ToString();
                txtcorporate.Text = "";
                txtEmpName.Value = Dt.Rows[0]["EMPLOYEENAME"].ToString();
                string relation = Dt.Rows[0]["RELATION"].ToString();

                if (relation.Trim().Length > 2 & relation.Contains("|"))
                {
                    string r_code = Convert.ToString(relation.Split('|').GetValue(0));
                    if (DdlRelation.Items.FindByValue(r_code) != null)
                    {
                        DdlRelation.Items.FindByValue(r_code).Selected = true;
                    }
                }
                txtEmpID.Value = Dt.Rows[0]["EMPLOYEEID"].ToString();
                if (DdlInsComp.Items.FindByValue(Dt.Rows[0]["PR_INSURANCE"].ToString()) != null)
                {
                    DdlInsComp.Items.FindByValue(Dt.Rows[0]["PR_INSURANCE"].ToString()).Selected = true;
                }
                txtpolno.Value = Dt.Rows[0]["PR_POLNO"].ToString();
                txtmail.Value = Dt.Rows[0]["PR_MAILID"].ToString();
                PostalCodeTB.Text = Dt.Rows[0]["POSTCODE"].ToString();
                txtcardtype.Text = Dt.Rows[0]["PR_POLTYPE"].ToString();

                // Patient medical Information

                txtailment.Value = Dt.Rows[0]["ADMISSIONAILMENT"].ToString();
                txtdofpail.Value = Dt.Rows[0]["PRESENTAILMENTDURATION"].ToString();
                txtehistory.Value = Dt.Rows[0]["PRESENTAILMENTHISTORY"].ToString();
                txtcfinding.Value = Dt.Rows[0]["CLINICALFINDINGS"].ToString();

                if (Dt.Rows[0]["PRESENRAILMENTCOMPLICATION"].ToString() == "1")
                {
                    rbPredis.Items.FindByValue("Yes").Selected = true;
                }
                else if (Dt.Rows[0]["PRESENRAILMENTCOMPLICATION"].ToString() == "2")
                {
                    rbPredis.Items.FindByValue("No").Selected = true;
                }
                else
                {
                    rbPredis.Items.FindByValue("Not Mentioned").Selected = true;
                }

                txtpdiagnosis1.Text = Dt.Rows[0]["PDD1"].ToString();
                txtpdiagnosis2.Text = Dt.Rows[0]["PDD2"].ToString();
                TxtICD1.Text = Dt.Rows[0]["ICD1"].ToString();
                TxtICD2.Text = Dt.Rows[0]["ICD2"].ToString();

                txtinvest.Value = Dt.Rows[0]["INVESTIGATIONS"].ToString();
                txtintensive.Value = Dt.Rows[0]["IC"].ToString();
                txtmedical.Value = Dt.Rows[0]["MEDICALMGM"].ToString();
                txtsmanage.Value = Dt.Rows[0]["SURGICALMGM"].ToString();
                txtprothers.Value = Dt.Rows[0]["OTHERS"].ToString();
                TxtCPT1.Text = Dt.Rows[0]["CPT1"].ToString();
                TxtCPT2.Text = Dt.Rows[0]["CPT2"].ToString();
                TxtCPT3.Text = Dt.Rows[0]["CPT3"].ToString();
                TxtCPT4.Text = Dt.Rows[0]["CPT4"].ToString();
                TxtCPT5.Text = Dt.Rows[0]["CPT5"].ToString();
                txtBP.Text = Dt.Rows[0]["BP"].ToString();
                txtCVS.Text = Dt.Rows[0]["CVS"].ToString();
                txtPA.Text = Dt.Rows[0]["PA"].ToString();
                txtRS.Text = Dt.Rows[0]["RS"].ToString();
                rbHT.ClearSelection();
                if (rbHT.Items.FindByValue(Dt.Rows[0]["HT"].ToString()) != null)
                {
                    rbHT.Items.FindByValue(Dt.Rows[0]["HT"].ToString()).Selected = true;
                }
                rbDiabetic.ClearSelection();
                if (rbDiabetic.Items.FindByValue(Dt.Rows[0]["DIABETIC"].ToString()) != null)
                {
                    rbDiabetic.Items.FindByValue(Dt.Rows[0]["DIABETIC"].ToString()).Selected = true;
                }
                rbHeart.ClearSelection();
                if (rbHeart.Items.FindByValue(Dt.Rows[0]["HEART"].ToString()) != null)
                {
                    rbHeart.Items.FindByValue(Dt.Rows[0]["HEART"].ToString()).Selected = true;
                }
                rbAsthama.ClearSelection();
                if (rbAsthama.Items.FindByValue(Dt.Rows[0]["ASTHAMA"].ToString()) != null)
                {
                    rbAsthama.Items.FindByValue(Dt.Rows[0]["ASTHAMA"].ToString()).Selected = true;
                }
                rbDiseases.ClearSelection();
                if (rbDiseases.Items.FindByValue(Dt.Rows[0]["OTHDISEASES"].ToString()) != null)
                {
                    rbDiseases.Items.FindByValue(Dt.Rows[0]["OTHDISEASES"].ToString()).Selected = true;
                }
                txtHT.Text = Dt.Rows[0]["HTDESC"].ToString();
                txtDiabetic.Text = Dt.Rows[0]["DIABETICDESC"].ToString();
                txtHeart.Text = Dt.Rows[0]["HEARTDESC"].ToString();
                txtAsthama.Text = Dt.Rows[0]["ASTHAMADESC"].ToString();
                txtDiseases.Text = Dt.Rows[0]["OTHDISEASESDESC"].ToString();
                txtg.Value = Dt.Rows[0]["G"].ToString();
                txtp.Value = Dt.Rows[0]["P"].ToString();
                txtl.Value = Dt.Rows[0]["L"].ToString();
                txta.Value = Dt.Rows[0]["A"].ToString();
                txtlmp.Value = Dt.Rows[0]["LMP"].ToString();
                txtedd.Value = Dt.Rows[0]["EDD"].ToString();
                if (ddlexpected.Items.FindByText(Dt.Rows[0]["EXPECTED"].ToString()) != null)
                {
                    ddlexpected.Items.FindByText(Dt.Rows[0]["EXPECTED"].ToString()).Selected = true;
                }
                txtinjuri.Value = Dt.Rows[0]["INJURYCAUSE"].ToString();
                txtinjurydate.Text = Dt.Rows[0]["ACCIDENTDATE"].ToString().Replace("12:00:00 AM", "");
                rbDrugsIntox.ClearSelection();
                if (rbDrugsIntox.Items.FindByValue(Dt.Rows[0]["DRUGSINTOXICATION"].ToString()) != null)
                {
                    rbDrugsIntox.Items.FindByValue(Dt.Rows[0]["DRUGSINTOXICATION"].ToString()).Selected = true;
                }
                rbDocCer.ClearSelection();
                if (rbDocCer.Items.FindByValue(Dt.Rows[0]["DOCCERTIFICATE"].ToString()) != null)
                {
                    rbDocCer.Items.FindByValue(Dt.Rows[0]["DOCCERTIFICATE"].ToString()).Selected = true;
                }
                CultureInfo culture = new CultureInfo("ru-RU");
                string admdate = Dt.Rows[0]["PADMITDATE"].ToString().Replace("12:00:00 AM", "").Trim();
                DateTime dt = Convert.ToDateTime(admdate);
                admdate = dt.ToString("dd/MM/yyyy");
                txtFromDate.Value = admdate;

                txtToDate.Value = Dt.Rows[0]["EXPDISCHARGEDATE"].ToString().Replace("12:00:00 AM", "");
                admdate = Dt.Rows[0]["EXPDISCHARGEDATE"].ToString().Replace("12:00:00 AM", "").Trim();
                dt = Convert.ToDateTime(admdate);
                admdate = dt.ToString("dd/MM/yyyy");
                txtToDate.Value = admdate;
                TxtDocName.Text = Dt.Rows[0]["consultant"].ToString();
                txtregno.Value = Dt.Rows[0]["REGNO"].ToString();
                txtdphone.Value = Dt.Rows[0]["MOBILE"].ToString();

                RadioButtonList1.Items.Add("SUBMITTED");
                RadioButtonList1.Items.Add("EMERGENCY");
                //RadioButtonList1.Items.AddRange(objHelperBAL.GetPreauthRequestType());

                string[] StrArray = new string[3];
                StrArray = ObjPreAuthBAL.RoomDeatils(pid, entitycode);
                if (StrArray != null)
                {
                    TxtRoomType.Value = StrArray[0].ToString();
                    TxtRoomNo.Text = StrArray[1].ToString();
                    TxtBedNo.Text = StrArray[2].ToString();
                }

            }
        }
        finally
        {
            if (Dt != null) { Dt.Dispose(); }
            ObjPreAuthBAL = null;
        }
    }

    private void UpdateToDataBase()
    {
        string pmjayDateFormat = "yyyy-MM-dd HH:mm:ss";
        string trnDate = DateTime.Now.ToString(pmjayDateFormat);

        objPatientInfoDetailsBO = new PatientInfoDetailsBO();
        objPatientMedicalDetailBO = new PatientMedicalDetailBO();
        objHospitalDetailsBO = new HospitalDetailsBO();
        objTPADetailsBO = new TPADetailsBO();
        objPPNPatientAdditionalInfoBO = new PPNPatientAdditionalInfoBO();
        ObjPreAuthBAL = new PreAuthBAL();
        objHelperDateUI = new HelperDateUI();
        objHelperBAL = new HelperBAL();
        BrowserBO objBrowserBO = null;
        NewEntityBAL entityBAL = new NewEntityBAL();
        bool isRedirect = false;
        string message = "";
        string SaveLocationDir = fBAL.getUploadPath("PREAUTH"); //added by Karthick on 15-12-2014 - file upload download
        string SaveLocation = "";
        try
        {
            string timediff = "";
            String refno = Convert.ToString(decRefno);
            string hospCode = Convert.ToString(Session["entitycode"]);
            string requestDT = DateTime.Now.ToString();
            bool emailSend = false;
            string tpaname = DdlProvider.SelectedItem.Text;
            string TPACode = DdlProvider.SelectedValue;
            string hospName = Convert.ToString(Session["entityName"]);
            string Userid = Convert.ToString(Session["userid"]);
            string pname = txtpname.Value.Trim();
            string packagename = "";
            string packagerate = "";

            string package_count = "";
            string package_subtotal = "";
            string package_noofstay_flag = "";
            string package_noofstay_Count = "";
            string tpazone = DDLtpaZone.SelectedItem.Text.Trim();
            string dispensary = "";

            if (Cache["AllCGHSData"] == null)
            {
                objHelperBAL.GetCGHSECHSData();
            }
            DataTable CghsDT = (DataTable)Cache["AllCGHSData"];
            foreach (DataRow row in CghsDT.Rows)
            {
                if ((row["CGHSCODE"].ToString().Contains(TPACode)) && (row["ZONE"].ToString().Equals(tpazone)))
                {
                    dispensary = row["CGHSCODE"].ToString();
                    break;
                }
            }

            string to = txtmail.Value.Trim();
            string tomobile = txtmobile.Value.Trim();

            # region infoInsert Parameters

            string appamnt = "";
            string address = txtaddr.Value.Trim();
            if (address.Length > 75)
            {
                address = address.Substring(0, 75);
            }
            string pdiag1 = txtpdiagnosis1.Text.Trim();
            if (pdiag1.Length > 200)
            {
                pdiag1 = pdiag1.Substring(0, 200);
            }
            string pdiag2 = txtpdiagnosis2.Text.Trim();
            if (pdiag2.Length > 200)
            {
                pdiag2 = pdiag2.Substring(0, 200);
            }
            string casesheet = txtcasheet.Value.Trim();
            if (casesheet.Length > 1000)
            {
                casesheet = casesheet.Substring(0, 1000);
            }
            string causeinjury = txtinjuri.Value.Trim();
            if (causeinjury.Length > 150)
            {
                causeinjury = causeinjury.Substring(0, 150);
            }
            objPatientInfoDetailsBO.PR_NAME = pname;
            objPatientInfoDetailsBO.PR_SEX = ddlsex.SelectedItem.Text;
            objPatientInfoDetailsBO.PR_CORP = txtcorporate.Text.Trim();
            objPatientInfoDetailsBO.PR_CORPID = txtEmpID.Value.Trim();
            objPatientInfoDetailsBO.PR_TPA = tpaname;
            objPatientInfoDetailsBO.PR_TPAID = txttpaid.Value.Trim();
            objPatientInfoDetailsBO.PR_MOBILE = txtmobile.Value.Trim();
            objPatientMedicalDetailBO.IP_OPNO = TXTIPNum.Value.Trim();
            objPatientInfoDetailsBO.PR_POLTYPE = txtcardtype.Text.Trim();
            objPatientInfoDetailsBO.PR_POLNO = txtpolno.Value.Trim();
            objPatientInfoDetailsBO.USERID = Userid;
            objPatientInfoDetailsBO.DATETIME1 = requestDT;
            objPatientInfoDetailsBO.PR_ADD = address;
            objPatientInfoDetailsBO.PR_MAILID = txtmail.Value.Trim();
            objPatientInfoDetailsBO.EMPLOYEENAME = txtEmpName.Value.Trim();

            //Changed TextBox Input to DropDwon Driven : 'Relation'
            string relation = "";
            if (DdlRelation.SelectedIndex > 0)
            {
                relation = DdlRelation.SelectedItem.Value + "|" + DdlRelation.SelectedItem.Text;
            }
            objPatientInfoDetailsBO.RELATION = relation;
            objPatientInfoDetailsBO.TPACODE = TPACode;
            objPatientInfoDetailsBO.PR_AGE = txtage.Value.Trim() + " " + DDlage.SelectedItem.Text;
            objPatientInfoDetailsBO.CITY = CityTB.Text.Trim();
            objPatientInfoDetailsBO.COUNTRY = CountryTB.Text.Trim();
            objPatientInfoDetailsBO.POSTCODE = PostalCodeTB.Text.Trim();
            objPatientInfoDetailsBO.TPAZONE = DDLtpaZone.SelectedItem.Text;

            string inscompcode = "";
            if (DdlInsComp.SelectedIndex > 0)
            {
                inscompcode = DdlInsComp.SelectedValue;
            }
            objPatientInfoDetailsBO.PR_INSCOMP = inscompcode;

            if (txtDateReportingNWH.Value.Trim().Length > 5)
            {
                objPatientInfoDetailsBO.DATE_REPORTING_NWH = objHelperDateUI.IndiaToUS(txtDateReportingNWH.Value).ToString();
            }
            else
            {
                objPatientInfoDetailsBO.DATE_REPORTING_NWH = "";
            }
            objPatientInfoDetailsBO.MARITAL_STATUS = ddlMaritalStatus.SelectedItem.Text;
            if (ddlChildYesNo.SelectedItem.Value.Equals("Y"))
            {
                objPatientInfoDetailsBO.IS_CHILD = "1";
            }
            else
            {
                objPatientInfoDetailsBO.IS_CHILD = "0";
            }
            if (txtDateOfBirth.Value.Trim().Length > 5)
            {
                objPatientInfoDetailsBO.DATE_OF_BIRTH = objHelperDateUI.IndiaToUS(txtDateOfBirth.Value).ToString();
            }
            else
            {
                objPatientInfoDetailsBO.DATE_OF_BIRTH = "";
            }
            if (ddlReferrer.SelectedItem.Text != "Select Referrer Type")
            {
                objPatientInfoDetailsBO.REFERAL_TYPE = ddlReferrer.SelectedItem.Text;
            }
            if (txtreferaldate.Value.Trim().Length > 5)
            {
                objPatientInfoDetailsBO.DATE_OF_REFERAL = objHelperDateUI.IndiaToUS(txtreferaldate.Value).ToString();
            }
            else
            {
                objPatientInfoDetailsBO.DATE_OF_REFERAL = "";
            }
            objPatientInfoDetailsBO.REFERRER_REMARKS = txtReferrerRemarks.Text;
            objPatientInfoDetailsBO.REFERRER_ID = TxtReferalId.Text;
            //Added by Nithya on 19/11/2014 - entrolmentType 
            objPatientInfoDetailsBO.ENROLMENTTYPE = hidEnrolmentType.Value == "0" ? 0 : Convert.ToInt32(hidEnrolmentType.Value.Trim());
            objPatientInfoDetailsBO.PMJAYFLAG = hidPmjayFlag.Value == "0" ? 0 : Convert.ToInt32(hidPmjayFlag.Value.Trim());

            ////Added by Karthick Aadhar Card No on 19/01/2015
            //objPatientInfoDetailsBO.AADHARCARDNO = txtAadharCardNo.Text.Trim();
            if (!String.IsNullOrEmpty(Request.Form["txtAadharCardNo"]) && Request.Form["txtAadharCardNo"].ToString().Length == 12)
            {
                objPatientInfoDetailsBO.AADHARCARDNO = Request.Form["txtAadharCardNo"].ToString();
            }
            else
            {
                objPatientInfoDetailsBO.AADHARCARDNO = ViewState["AADHAR_CARD_NO"] != null ? ViewState["AADHAR_CARD_NO"].ToString() : string.Empty;
            }
            objPatientInfoDetailsBO.AADHAARSEEDING = String.IsNullOrEmpty(hidAadhaarSeeding.Value.ToString().Trim()) ? "N" : hidAadhaarSeeding.Value.ToString().Trim();
            # endregion

            # region mediInsert Parameters
            string anypredis = Convert.ToString(rbPredis.SelectedValue) + "-" + TxtComplication.Text.Trim();
            objPatientMedicalDetailBO.REFNO = Convert.ToString(refno);
            objPatientMedicalDetailBO.ADAILMENT = txtailment.Value.Trim();
            objPatientMedicalDetailBO.INJURYCATEGORY = ddlinjurycategory.SelectedItem.Text.Trim();
            objPatientMedicalDetailBO.DURADALIMENT = txtdofpail.Value.Trim();
            objPatientMedicalDetailBO.EARHISOFAILMENT = txtehistory.Value.Trim();
            objPatientMedicalDetailBO.RELAVENTCLINFIND = txtcfinding.Value.Trim();
            objPatientMedicalDetailBO.ANYPREDIS = anypredis;
            objPatientMedicalDetailBO.PDIAGNOSIS1 = pdiag1;
            objPatientMedicalDetailBO.ICD1 = TxtICD1.Text.Trim();
            objPatientMedicalDetailBO.PDIAGNOSIS2 = pdiag2;
            objPatientMedicalDetailBO.ICD2 = TxtICD2.Text.Trim();
            objPatientMedicalDetailBO.INVESTIGATION = txtinvest.Value.Trim();
            objPatientMedicalDetailBO.CPTCODE1 = TxtCPT1.Text.Trim();
            objPatientMedicalDetailBO.INTENSIVECARE = txtintensive.Value.Trim();
            objPatientMedicalDetailBO.CPTCODE2 = TxtCPT2.Text.Trim();
            objPatientMedicalDetailBO.MEDICALMANGEMENT = txtmedical.Value.Trim();
            objPatientMedicalDetailBO.CPTCODE3 = TxtCPT3.Text.Trim();
            objPatientMedicalDetailBO.SURGICALMANAGEMENT = txtsmanage.Value.Trim();
            objPatientMedicalDetailBO.CPTCODE4 = TxtCPT4.Text.Trim();
            objPatientMedicalDetailBO.PROPOSEDOTHERS = txtprothers.Value.Trim();
            objPatientMedicalDetailBO.CPTCODE5 = TxtCPT5.Text.Trim();
            objPatientMedicalDetailBO.BP = txtBP.Text.Trim();
            objPatientMedicalDetailBO.CSV = txtCVS.Text.Trim();
            objPatientMedicalDetailBO.PA = txtPA.Text.Trim();
            objPatientMedicalDetailBO.RS = txtRS.Text.Trim();
            string hyperten = Convert.ToString(rbHT.SelectedValue) + "-" + txtHT.Text.Trim();
            if (hyperten.Length > 200)
            {
                hyperten = hyperten.Substring(0, 200);
            }
            objPatientMedicalDetailBO.HYPERTENSION = hyperten;
            string diabetics = Convert.ToString(rbDiabetic.SelectedValue) + "-" + txtDiabetic.Text.Trim();
            objPatientMedicalDetailBO.DIABETICS = diabetics;
            string heart = Convert.ToString(rbHeart.SelectedValue) + "-" + txtHeart.Text.Trim();
            objPatientMedicalDetailBO.HEARTDISEASE = heart;
            string copd = Convert.ToString(rbCOPD.SelectedValue) + "-" + txtcopd.Text.Trim();
            objPatientMedicalDetailBO.COPD = copd;
            string asthma = Convert.ToString(rbAsthama.SelectedValue) + "-" + txtAsthama.Text.Trim();
            objPatientMedicalDetailBO.ASTHMA = asthma;
            string std = Convert.ToString(rbSTD.SelectedValue) + "-" + txtstd.Text.Trim();
            objPatientMedicalDetailBO.STD = std;
            string others = Convert.ToString(rbDiseases.SelectedValue) + "-" + txtDiseases.Text.Trim();
            if (others.Length > 100)
            {
                others = others.Substring(0, 100);
            }
            string alcohol = Convert.ToString(rbDrugsIntox.SelectedValue) + "-" + txtAlcoholDrug.Text.Trim();
            objPatientMedicalDetailBO.PREOTHERS = others;
            objPatientMedicalDetailBO.CAUSEOFINJURY = causeinjury;
            objPatientMedicalDetailBO.DATEOFINJURY = txtinjurydate.Text.Trim();
            objPatientMedicalDetailBO.FIR = Convert.ToString(rbDocCer.SelectedValue);
            objPatientMedicalDetailBO.ALCOHOL_DRUGS = alcohol;
            objPatientMedicalDetailBO.G = txtg.Value.Trim();
            objPatientMedicalDetailBO.P = txtp.Value.Trim();
            objPatientMedicalDetailBO.L = txtl.Value.Trim();
            objPatientMedicalDetailBO.A = txta.Value.Trim();
            objPatientMedicalDetailBO.LMP = txtlmp.Value.Trim();
            objPatientMedicalDetailBO.EDD = txtedd.Value.Trim();
            objPatientMedicalDetailBO.EXPECTED = Convert.ToString(ddlexpected.SelectedItem.Text);
            objPatientMedicalDetailBO.TREATMENT_TYPE = rbtnTreatementType.SelectedItem.Text;
            objPatientMedicalDetailBO.TEMPERATURE = txtTemperature.Text;


            # endregion

            int hist = 1;
            string addate = txtFromDate.Value.Trim() + " " + ddlhour.SelectedValue + ":" + TxtMin.Text.Trim() + " " + ddlampm.SelectedItem.Text;

            string roomno = TxtRoomNo.Text.Trim().Replace("|", "");
            string bedno = TxtBedNo.Text.Trim().Replace("|", "");
            string roomtype = TxtRoomType.Value.Trim().Replace("|", "") + "|" + roomno + "|" + bedno;
            if (roomtype.Length > 50)
            {
                roomtype = roomtype.Substring(0, 50);
            }
            objHospitalDetailsBO.ADATE = addate;
            objHospitalDetailsBO.DDATE = txtToDate.Value.Trim();
            objHospitalDetailsBO.FOLLOWUPDATE = txtFollowUpDate.Value.Trim();
            objHospitalDetailsBO.ROOMTYPE = roomtype;
            objHospitalDetailsBO.TREATDOCTOR = TxtDocName.Text.Trim();
            objHospitalDetailsBO.TREATDOCTOR_DESIGN = ddlDocDesign.SelectedItem.Text.Trim();
            objHospitalDetailsBO.HOSPREQUEST = RadioButtonList1.SelectedItem.Text;
            //if (objHospitalDetailsBO.HOSPREQUEST.Trim().Length < 1)
            //{
            //    objHospitalDetailsBO.HOSPREQUEST = "SUBMITTED";
            //}



            objHospitalDetailsBO.DOCPHNNO = txtdphone.Value.Trim();
            objHospitalDetailsBO.DURSTAY = txtdurstay.Value.Trim();
            objHospitalDetailsBO.PATIENTID = txtregno.Value.Trim();
            objHospitalDetailsBO.IMPLANTNAME = TxtImplantName.Text.Trim();
            objHospitalDetailsBO.ROOMRENT = txtrrent.Value.Trim();
            objHospitalDetailsBO.DOCFEES = txtdfee.Value.Trim();
            objHospitalDetailsBO.MEDICINE = txtmedicine.Value.Trim();
            objHospitalDetailsBO.INVCHARGES = txticharge.Value.Trim();
            objHospitalDetailsBO.SEREXPENCIES = txtexpen.Value.Trim();
            objHospitalDetailsBO.OTHERS = txtothers.Value.Trim();
            packagename = "";
            packagerate = "";
            package_count = "";
            package_subtotal = "";
            package_noofstay_flag = "";
            package_noofstay_Count = "";
            if (TxtPackage.Text.Trim().Length > 3)
            {
                if (TxtSelrate.Value.Trim().Length > 0)
                {
                    packagename = TxtPackage.Text.Trim();
                    packagerate = TxtSelrate.Value.Trim();
                    //package_count = txtHidstay.Value.Trim > 0 ? txtHidstay.SelectedItem.Value.Trim() : string.Empty;
                    package_count = txtHidstay.Value.Trim();
                    package_subtotal = lblPackage_SubTotal.Text.Trim();
                    package_noofstay_flag = hidPackage_NoofStay.Value.Trim();
                    package_noofstay_Count = hidPackage_NoofStay_Count.Value.Trim();
                }
            }
            objHospitalDetailsBO.PACKAGE_PRO = packagename;
            objHospitalDetailsBO.PACKAGE_RATE = packagerate;
            objHospitalDetailsBO.PACKAGE_PRO_NOOFSTAY = package_count;
            objHospitalDetailsBO.PACKAGE_PRO_SUB_TOTAL = package_subtotal;
            objHospitalDetailsBO.PACKAGE_PRO_NOOFSTAY_FLAG = package_noofstay_flag;
            objHospitalDetailsBO.PACKAGE_PRO_NOOFSTAY_COUNT = package_noofstay_Count;

            packagename = "";
            packagerate = "";
            package_count = "";
            package_subtotal = "";
            package_noofstay_flag = "";
            package_noofstay_Count = "";
            String strCommiteAppFile = "";
            if (FileCommte.HasFile)
            {
                // Modified by Karthi download / upload on  23-04-2014
                strCommiteAppFile = System.IO.Path.GetFileName(FileCommte.PostedFile.FileName);
                strCommiteAppFile = objUnZipFile.ReplaceSpecialCharacters(strCommiteAppFile);
                // Modified by Comitte Approved on  02-03-2015
                int historyid = Convert.ToInt32(ViewState["historyid"]);
                int Hid = historyid + 1;
                strCommiteAppFile = Convert.ToString(decRefno).Trim() + "_" + Hid + "_Commite_" + strCommiteAppFile;
                if ((FileCommte.PostedFile.ContentLength > 0) && (FileCommte.PostedFile.ContentLength < UploadFileMaxSize))
                {
                    SaveLocation = SaveLocationDir + strCommiteAppFile;
                    FileCommte.PostedFile.SaveAs(SaveLocation);
                }

            }
            objHospitalDetailsBO.CommiteAppFile = strCommiteAppFile;
            objHospitalDetailsBO.TREATMENTCOST = hidtcost.Value.Trim(); //txttcost.Value.Trim();
            objHospitalDetailsBO.TCINWORDS = HidCostWords.Value.Trim();
            objHospitalDetailsBO.CASESHEET = casesheet;
            objHospitalDetailsBO.HOSPNAME = hospName;
            objHospitalDetailsBO.HOSPCLAIMREQ = "UNSUBMITTED";
            objHospitalDetailsBO.HIST_TABLE_SIZE = hist.ToString();
            if (txtExpectedDateSurgery.Value.Trim().Length > 5)
            {
                objHospitalDetailsBO.EXPECTED_DATE_SURGERY = objHelperDateUI.IndiaToUS(txtExpectedDateSurgery.Value).ToString();
            }
            else
            {
                objHospitalDetailsBO.EXPECTED_DATE_SURGERY = "";
            }
            string CounselingRemarks = txtCounselingRemarks.Value.Trim();
            if (CounselingRemarks.Length > 500)
            {
                CounselingRemarks = CounselingRemarks.Substring(0, 500);
            }
            objHospitalDetailsBO.COUNSELING_DOCTOR_REMARKS = CounselingRemarks;
            if (txtICUStay.Value.Trim().Length == 0)
            {
                objHospitalDetailsBO.DURATION_STAY_ICU = 0;
            }
            else
            {
                objHospitalDetailsBO.DURATION_STAY_ICU = Convert.ToInt32(txtICUStay.Value);
            }
            if (txtRoomStay.Value.Trim().Length == 0)
            {
                objHospitalDetailsBO.DURATION_STAY_ROOM = 0;
            }
            else
            {
                objHospitalDetailsBO.DURATION_STAY_ROOM = Convert.ToInt32(txtRoomStay.Value);
            }
            objHospitalDetailsBO.TREATDOCTOR2 = TxtDocName2.Text.Trim();
            objHospitalDetailsBO.TREATDOCTOR_DESIGN2 = ddlDocDesign2.SelectedItem.Text.Trim();
            objHospitalDetailsBO.DOCREGNO2 = txtregno2.Value.Trim();
            objHospitalDetailsBO.DOCPHNNO2 = txtdphone2.Value.Trim();
            objHospitalDetailsBO.TREATDOCTOR3 = TxtDocName3.Text.Trim();
            objHospitalDetailsBO.TREATDOCTOR_DESIGN3 = ddlDocDesign3.SelectedItem.Text.Trim();
            objHospitalDetailsBO.DOCREGNO3 = txtregno3.Value.Trim();
            objHospitalDetailsBO.DOCPHNNO3 = txtdphone3.Value.Trim();
            #region tpaInsert Parameters

            string ap = "0";

            objTPADetailsBO.PREAUTHSTATUS = "VALIDATED"; //RadioButtonList1.SelectedItem.Text;
            //if (objTPADetailsBO.PREAUTHSTATUS.Trim().Length < 1)
            //{
            //    objTPADetailsBO.PREAUTHSTATUS = "SUBMITTED";
            //}

            objTPADetailsBO.HOSPCODE = hospCode;
            objTPADetailsBO.CLAIMSTATUS = "UNSUBMITTED";
            objTPADetailsBO.APPAMOUNT = ap;
            objTPADetailsBO.TOTALAPPAMOUNT = ap;
            if (txtCardIssueDate.Value.Trim().Length < 6)
            {
                objPatientInfoDetailsBO.TOKEN_VAL = "";
            }
            else
            {
                objPatientInfoDetailsBO.TOKEN_VAL = objHelperDateUI.IndiaToUS(txtCardIssueDate.Value.Trim()).ToString();
            }

            // New Fields
            objPPNPatientAdditionalInfoBO.MEMBCATEGORY = DdlMembCategory.SelectedItem.Text;
            objPPNPatientAdditionalInfoBO.EMPCATEGORY = "";
            objPPNPatientAdditionalInfoBO.DISTRICT = TxtDistrict.Text.Trim();
            objPPNPatientAdditionalInfoBO.STATE = TxtState.Text.Trim();
            objPPNPatientAdditionalInfoBO.DOCSPECIALITY = "";

            if (TxtPackage1.Text.Trim().Length > 3)
            {
                if (TxtSelrate1.Value.Trim().Length > 0)
                {
                    packagename = TxtPackage1.Text.Trim();
                    packagerate = TxtSelrate1.Value.Trim();
                    //package_count = txtPackage1_Count.SelectedIndex > 0 ? txtPackage1_Count.SelectedItem.Value.Trim() : string.Empty;
                    package_count = txtHidstay1.Value.Trim();
                    package_subtotal = lblPackage1_SubTotal.Text.Trim();
                    package_noofstay_flag = hidPackage1_NoofStay.Value.Trim();
                    package_noofstay_Count = hidPackage1_NoofStay_Count.Value.Trim();
                }
            }
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC2 = packagename;
            objPPNPatientAdditionalInfoBO.PACKAGE_RATE2 = packagerate;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC2_NOOFSTAY = package_count;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC2_SUB_TOTAL = package_subtotal;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC2_NOOFSTAY_FLAG = package_noofstay_flag;
            if (objPPNPatientAdditionalInfoBO.PACKAGE_PROC2_NOOFSTAY_FLAG == "1")
            {
                objPPNPatientAdditionalInfoBO.PACKAGE_PROC2_NOOFSTAY_FLAG = "Yes";
            }
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC2_NOOFSTAY_COUNT = package_noofstay_Count;
            packagename = "";
            packagerate = "";
            package_count = "";
            package_subtotal = "";
            package_noofstay_flag = "";
            package_noofstay_Count = "";
            if (TxtPackage2.Text.Trim().Length > 3)
            {
                if (TxtSelrate2.Value.Trim().Length > 0)
                {
                    packagename = TxtPackage2.Text.Trim();
                    packagerate = TxtSelrate2.Value.Trim();
                    //package_count = txtPackage2_Count.SelectedIndex > 0 ? txtPackage2_Count.SelectedItem.Value.Trim() : string.Empty;
                    package_count = txtHidstay2.Value.Trim();
                    package_subtotal = lblPackage2_SubTotal.Text.Trim();
                    package_noofstay_flag = hidPackage2_NoofStay.Value.Trim();
                    package_noofstay_Count = hidPackage2_NoofStay_Count.Value.Trim();
                }
            }
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC3 = packagename;
            objPPNPatientAdditionalInfoBO.PACKAGE_RATE3 = packagerate;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC3_NOOFSTAY = package_count;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC3_SUB_TOTAL = package_subtotal;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC3_NOOFSTAY_FLAG = package_noofstay_flag;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC3_NOOFSTAY_COUNT = package_noofstay_Count;
            packagename = "";
            packagerate = "";
            package_count = "";
            package_subtotal = "";
            package_noofstay_flag = "";
            package_noofstay_Count = "";
            if (TxtPackage3.Text.Trim().Length > 3)
            {
                if (TxtSelrate3.Value.Trim().Length > 0)
                {
                    packagename = TxtPackage3.Text.Trim();
                    packagerate = TxtSelrate3.Value.Trim();
                    //package_count = txtPackage3_Count.SelectedIndex > 0 ? txtPackage3_Count.SelectedItem.Value.Trim() : string.Empty;
                    package_count = txtHidstay3.Value.Trim();
                    package_subtotal = lblPackage3_SubTotal.Text.Trim();
                    package_noofstay_flag = hidPackage3_NoofStay.Value.Trim();
                    package_noofstay_Count = hidPackage3_NoofStay_Count.Value.Trim();

                }
            }
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC4 = packagename;
            objPPNPatientAdditionalInfoBO.PACKAGE_RATE4 = packagerate;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC4_NOOFSTAY = package_count;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC4_SUB_TOTAL = package_subtotal;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC4_NOOFSTAY_FLAG = package_noofstay_flag;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC4_NOOFSTAY_COUNT = package_noofstay_Count;
            packagename = "";
            packagerate = "";
            package_count = "";
            package_subtotal = "";
            package_noofstay_flag = "";
            package_noofstay_Count = "";
            if (TxtPackage4.Text.Trim().Length > 3)
            {
                if (TxtSelrate4.Value.Trim().Length > 0)
                {
                    packagename = TxtPackage4.Text.Trim();
                    packagerate = TxtSelrate4.Value.Trim();
                    //package_count = txtPackage4_Count.SelectedIndex > 0 ? txtPackage4_Count.SelectedItem.Value.Trim() : string.Empty;
                    package_count = txtHidstay4.Value.Trim();
                    package_subtotal = lblPackage4_SubTotal.Text.Trim();
                    package_noofstay_flag = hidPackage4_NoofStay.Value.Trim();
                    package_noofstay_Count = hidPackage4_NoofStay_Count.Value.Trim();
                }
            }
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC5 = packagename;
            objPPNPatientAdditionalInfoBO.PACKAGE_RATE5 = packagerate;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC5_NOOFSTAY = package_count;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC5_SUB_TOTAL = package_subtotal;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC5_NOOFSTAY_FLAG = package_noofstay_flag;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC5_NOOFSTAY_COUNT = package_noofstay_Count;
            packagename = "";
            packagerate = "";
            package_count = "";
            package_subtotal = "";
            package_noofstay_flag = "";
            package_noofstay_Count = "";
            if (TxtPackage5.Text.Trim().Length > 3)
            {
                if (TxtSelrate5.Value.Trim().Length > 0)
                {
                    packagename = TxtPackage5.Text.Trim();
                    packagerate = TxtSelrate5.Value.Trim();
                    package_count = txtHidstay5.Value.Trim();
                    package_subtotal = lblPackage5_SubTotal.Text.Trim();
                    package_noofstay_flag = hidPackage5_NoofStay.Value.Trim();
                    package_noofstay_Count = hidPackage5_NoofStay_Count.Value.Trim();
                }
            }
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC6 = packagename;
            objPPNPatientAdditionalInfoBO.PACKAGE_RATE6 = packagerate;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC6_NOOFSTAY = package_count;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC6_SUB_TOTAL = package_subtotal;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC6_NOOFSTAY_FLAG = package_noofstay_flag;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC6_NOOFSTAY_COUNT = package_noofstay_Count;
            packagename = "";
            packagerate = "";
            package_count = "";
            package_subtotal = "";
            package_noofstay_flag = "";
            package_noofstay_Count = "";
            if (TxtPackage6.Text.Trim().Length > 3)
            {
                if (TxtSelrate6.Value.Trim().Length > 0)
                {
                    packagename = TxtPackage6.Text.Trim();
                    packagerate = TxtSelrate6.Value.Trim();
                    package_count = txtHidstay6.Value.Trim();
                    package_subtotal = lblPackage6_SubTotal.Text.Trim();
                    package_noofstay_flag = hidPackage6_NoofStay.Value.Trim();
                    package_noofstay_Count = hidPackage6_NoofStay_Count.Value.Trim();
                }
            }
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC7 = packagename;
            objPPNPatientAdditionalInfoBO.PACKAGE_RATE7 = packagerate;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC7_NOOFSTAY = package_count;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC7_SUB_TOTAL = package_subtotal;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC7_NOOFSTAY_FLAG = package_noofstay_flag;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC7_NOOFSTAY_COUNT = package_noofstay_Count;
            packagename = "";
            packagerate = "";
            package_count = "";
            package_subtotal = "";
            package_noofstay_flag = "";
            package_noofstay_Count = "";
            if (TxtPackage7.Text.Trim().Length > 3)
            {
                if (TxtSelrate7.Value.Trim().Length > 0)
                {
                    packagename = TxtPackage7.Text.Trim();
                    packagerate = TxtSelrate7.Value.Trim();
                    package_count = txtHidstay7.Value.Trim();
                    package_subtotal = lblPackage7_SubTotal.Text.Trim();
                    package_noofstay_flag = hidPackage7_NoofStay.Value.Trim();
                    package_noofstay_Count = hidPackage7_NoofStay_Count.Value.Trim();
                }
            }
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC8 = packagename;
            objPPNPatientAdditionalInfoBO.PACKAGE_RATE8 = packagerate;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC8_NOOFSTAY = package_count;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC8_SUB_TOTAL = package_subtotal;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC8_NOOFSTAY_FLAG = package_noofstay_flag;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC8_NOOFSTAY_COUNT = package_noofstay_Count;
            packagename = "";
            packagerate = "";
            package_count = "";
            package_subtotal = "";
            package_noofstay_flag = "";
            package_noofstay_Count = "";
            if (TxtPackage8.Text.Trim().Length > 3)
            {
                if (TxtSelrate8.Value.Trim().Length > 0)
                {
                    packagename = TxtPackage8.Text.Trim();
                    packagerate = TxtSelrate8.Value.Trim();
                    package_count = txtHidstay8.Value.Trim();
                    package_subtotal = lblPackage8_SubTotal.Text.Trim();
                    package_noofstay_flag = hidPackage8_NoofStay.Value.Trim();
                    package_noofstay_Count = hidPackage8_NoofStay_Count.Value.Trim();
                }
            }
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC9 = packagename;
            objPPNPatientAdditionalInfoBO.PACKAGE_RATE9 = packagerate;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC9_NOOFSTAY = package_count;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC9_SUB_TOTAL = package_subtotal;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC9_NOOFSTAY_FLAG = package_noofstay_flag;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC9_NOOFSTAY_COUNT = package_noofstay_Count;
            packagename = "";
            packagerate = "";
            package_count = "";
            package_subtotal = "";
            package_noofstay_flag = "";
            package_noofstay_Count = "";
            if (TxtPackage9.Text.Trim().Length > 3)
            {
                if (TxtSelrate9.Value.Trim().Length > 0)
                {
                    packagename = TxtPackage9.Text.Trim();
                    packagerate = TxtSelrate9.Value.Trim();
                    package_count = txtHidstay9.Value.Trim();
                    package_subtotal = lblPackage9_SubTotal.Text.Trim();
                    package_noofstay_flag = hidPackage9_NoofStay.Value.Trim();
                    package_noofstay_Count = hidPackage9_NoofStay_Count.Value.Trim();
                }
            }
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC10 = packagename;
            objPPNPatientAdditionalInfoBO.PACKAGE_RATE10 = packagerate;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC10_NOOFSTAY = package_count;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC10_SUB_TOTAL = package_subtotal;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC10_NOOFSTAY_FLAG = package_noofstay_flag;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC10_NOOFSTAY_COUNT = package_noofstay_Count;
            packagename = "";
            packagerate = "";
            package_count = "";
            package_subtotal = "";
            package_noofstay_flag = "";
            package_noofstay_Count = "";
            if (TxtPackage10.Text.Trim().Length > 3)
            {
                if (TxtSelrate10.Value.Trim().Length > 0)
                {
                    packagename = TxtPackage10.Text.Trim();
                    packagerate = TxtSelrate10.Value.Trim();
                    package_count = txtHidstay10.Value.Trim();
                    package_subtotal = lblPackage10_SubTotal.Text.Trim();
                    package_noofstay_flag = hidPackage10_NoofStay.Value.Trim();
                    package_noofstay_Count = hidPackage10_NoofStay_Count.Value.Trim();
                }
            }
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC11 = packagename;
            objPPNPatientAdditionalInfoBO.PACKAGE_RATE11 = packagerate;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC11_NOOFSTAY = package_count;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC11_SUB_TOTAL = package_subtotal;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC11_NOOFSTAY_FLAG = package_noofstay_flag;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC11_NOOFSTAY_COUNT = package_noofstay_Count;
            packagename = "";
            packagerate = "";
            package_count = "";
            package_subtotal = "";
            package_noofstay_flag = "";
            package_noofstay_Count = "";
            if (TxtPackage11.Text.Trim().Length > 3)
            {
                if (TxtSelrate11.Value.Trim().Length > 0)
                {
                    packagename = TxtPackage11.Text.Trim();
                    packagerate = TxtSelrate11.Value.Trim();
                    package_count = txtHidstay11.Value.Trim();
                    package_subtotal = lblPackage11_SubTotal.Text.Trim();
                    package_noofstay_flag = hidPackage11_NoofStay.Value.Trim();
                    package_noofstay_Count = hidPackage11_NoofStay_Count.Value.Trim();
                }
            }
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC12 = packagename;
            objPPNPatientAdditionalInfoBO.PACKAGE_RATE12 = packagerate;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC12_NOOFSTAY = package_count;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC12_SUB_TOTAL = package_subtotal;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC12_NOOFSTAY_FLAG = package_noofstay_flag;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC12_NOOFSTAY_COUNT = package_noofstay_Count;
            packagename = "";
            packagerate = "";
            package_count = "";
            package_subtotal = "";
            package_noofstay_flag = "";
            package_noofstay_Count = "";
            if (TxtPackage12.Text.Trim().Length > 3)
            {
                if (TxtSelrate12.Value.Trim().Length > 0)
                {
                    packagename = TxtPackage12.Text.Trim();
                    packagerate = TxtSelrate12.Value.Trim();
                    package_count = txtHidstay12.Value.Trim();
                    package_subtotal = lblPackage12_SubTotal.Text.Trim();
                    package_noofstay_flag = hidPackage12_NoofStay.Value.Trim();
                    package_noofstay_Count = hidPackage12_NoofStay_Count.Value.Trim();
                }
            }
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC13 = packagename;
            objPPNPatientAdditionalInfoBO.PACKAGE_RATE13 = packagerate;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC13_NOOFSTAY = package_count;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC13_SUB_TOTAL = package_subtotal;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC13_NOOFSTAY_FLAG = package_noofstay_flag;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC13_NOOFSTAY_COUNT = package_noofstay_Count;
            packagename = "";
            packagerate = "";
            package_count = "";
            package_subtotal = "";
            package_noofstay_flag = "";
            package_noofstay_Count = "";
            if (TxtPackage13.Text.Trim().Length > 3)
            {
                if (TxtSelrate13.Value.Trim().Length > 0)
                {
                    packagename = TxtPackage13.Text.Trim();
                    packagerate = TxtSelrate13.Value.Trim();
                    package_count = txtHidstay13.Value.Trim();
                    package_subtotal = lblPackage13_SubTotal.Text.Trim();
                    package_noofstay_flag = hidPackage13_NoofStay.Value.Trim();
                    package_noofstay_Count = hidPackage13_NoofStay_Count.Value.Trim();
                }
            }
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC14 = packagename;
            objPPNPatientAdditionalInfoBO.PACKAGE_RATE14 = packagerate;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC14_NOOFSTAY = package_count;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC14_SUB_TOTAL = package_subtotal;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC14_NOOFSTAY_FLAG = package_noofstay_flag;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC14_NOOFSTAY_COUNT = package_noofstay_Count;
            packagename = "";
            packagerate = "";
            package_count = "";
            package_subtotal = "";
            package_noofstay_flag = "";
            package_noofstay_Count = "";
            if (TxtPackage14.Text.Trim().Length > 3)
            {
                if (TxtSelrate14.Value.Trim().Length > 0)
                {
                    packagename = TxtPackage14.Text.Trim();
                    packagerate = TxtSelrate14.Value.Trim();
                    package_count = txtHidstay14.Value.Trim();
                    package_subtotal = lblPackage14_SubTotal.Text.Trim();
                    package_noofstay_flag = hidPackage14_NoofStay.Value.Trim();
                    package_noofstay_Count = hidPackage14_NoofStay_Count.Value.Trim();
                }
            }
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC15 = packagename;
            objPPNPatientAdditionalInfoBO.PACKAGE_RATE15 = packagerate;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC15_NOOFSTAY = package_count;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC15_SUB_TOTAL = package_subtotal;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC15_NOOFSTAY_FLAG = package_noofstay_flag;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC15_NOOFSTAY_COUNT = package_noofstay_Count;
            packagename = "";
            packagerate = "";
            package_count = "";
            package_subtotal = "";
            package_noofstay_flag = "";
            package_noofstay_Count = "";
            if (TxtPackage15.Text.Trim().Length > 3)
            {
                if (TxtSelrate15.Value.Trim().Length > 0)
                {
                    packagename = TxtPackage15.Text.Trim();
                    packagerate = TxtSelrate15.Value.Trim();
                    package_count = txtHidstay15.Value.Trim();
                    package_subtotal = lblPackage15_SubTotal.Text.Trim();
                    package_noofstay_flag = hidPackage15_NoofStay.Value.Trim();
                    package_noofstay_Count = hidPackage15_NoofStay_Count.Value.Trim();
                }
            }
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC16 = packagename;
            objPPNPatientAdditionalInfoBO.PACKAGE_RATE16 = packagerate;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC16_NOOFSTAY = package_count;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC16_SUB_TOTAL = package_subtotal;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC16_NOOFSTAY_FLAG = package_noofstay_flag;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC16_NOOFSTAY_COUNT = package_noofstay_Count;
            packagename = "";
            packagerate = "";
            package_count = "";
            package_subtotal = "";
            package_noofstay_flag = "";
            package_noofstay_Count = "";
            if (TxtPackage16.Text.Trim().Length > 3)
            {
                if (TxtSelrate16.Value.Trim().Length > 0)
                {
                    packagename = TxtPackage16.Text.Trim();
                    packagerate = TxtSelrate16.Value.Trim();
                    package_count = txtHidstay16.Value.Trim();
                    package_subtotal = lblPackage16_SubTotal.Text.Trim();
                    package_noofstay_flag = hidPackage16_NoofStay.Value.Trim();
                    package_noofstay_Count = hidPackage16_NoofStay_Count.Value.Trim();
                }
            }
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC17 = packagename;
            objPPNPatientAdditionalInfoBO.PACKAGE_RATE17 = packagerate;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC17_NOOFSTAY = package_count;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC17_SUB_TOTAL = package_subtotal;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC17_NOOFSTAY_FLAG = package_noofstay_flag;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC17_NOOFSTAY_COUNT = package_noofstay_Count;
            packagename = "";
            packagerate = "";
            package_count = "";
            package_subtotal = "";
            package_noofstay_flag = "";
            package_noofstay_Count = "";
            if (TxtPackage17.Text.Trim().Length > 3)
            {
                if (TxtSelrate17.Value.Trim().Length > 0)
                {
                    packagename = TxtPackage17.Text.Trim();
                    packagerate = TxtSelrate17.Value.Trim();
                    package_count = txtHidstay17.Value.Trim();
                    package_subtotal = lblPackage17_SubTotal.Text.Trim();
                    package_noofstay_flag = hidPackage17_NoofStay.Value.Trim();
                    package_noofstay_Count = hidPackage17_NoofStay_Count.Value.Trim();
                }
            }
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC18 = packagename;
            objPPNPatientAdditionalInfoBO.PACKAGE_RATE18 = packagerate;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC18_NOOFSTAY = package_count;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC18_SUB_TOTAL = package_subtotal;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC18_NOOFSTAY_FLAG = package_noofstay_flag;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC18_NOOFSTAY_COUNT = package_noofstay_Count;
            packagename = "";
            packagerate = "";
            package_count = "";
            package_subtotal = "";
            package_noofstay_flag = "";
            package_noofstay_Count = "";
            if (TxtPackage18.Text.Trim().Length > 3)
            {
                if (TxtSelrate18.Value.Trim().Length > 0)
                {
                    packagename = TxtPackage18.Text.Trim();
                    packagerate = TxtSelrate18.Value.Trim();
                    package_count = txtHidstay18.Value.Trim();
                    package_subtotal = lblPackage18_SubTotal.Text.Trim();
                    package_noofstay_flag = hidPackage18_NoofStay.Value.Trim();
                    package_noofstay_Count = hidPackage18_NoofStay_Count.Value.Trim();
                }
            }
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC19 = packagename;
            objPPNPatientAdditionalInfoBO.PACKAGE_RATE19 = packagerate;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC19_NOOFSTAY = package_count;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC19_SUB_TOTAL = package_subtotal;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC19_NOOFSTAY_FLAG = package_noofstay_flag;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC19_NOOFSTAY_COUNT = package_noofstay_Count;
            packagename = "";
            packagerate = "";
            package_count = "";
            package_subtotal = "";
            package_noofstay_flag = "";
            package_noofstay_Count = "";
            if (TxtPackage19.Text.Trim().Length > 3)
            {
                if (TxtSelrate19.Value.Trim().Length > 0)
                {
                    packagename = TxtPackage19.Text.Trim();
                    packagerate = TxtSelrate19.Value.Trim();
                    package_count = txtHidstay19.Value.Trim();
                    package_subtotal = lblPackage19_SubTotal.Text.Trim();
                    package_noofstay_flag = hidPackage19_NoofStay.Value.Trim();
                    package_noofstay_Count = hidPackage19_NoofStay_Count.Value.Trim();
                }
            }
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC20 = packagename;
            objPPNPatientAdditionalInfoBO.PACKAGE_RATE20 = packagerate;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC20_NOOFSTAY = package_count;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC20_SUB_TOTAL = package_subtotal;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC20_NOOFSTAY_FLAG = package_noofstay_flag;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC20_NOOFSTAY_COUNT = package_noofstay_Count;

            objPPNPatientAdditionalInfoBO.PULSE = Txtpulse.Text.Trim();
            objPPNPatientAdditionalInfoBO.REFERRER_TYPE = "";
            objPPNPatientAdditionalInfoBO.REFERRER_REM = "";
            objPPNPatientAdditionalInfoBO.CNS = TxtCNS.Text.Trim();
            objPPNPatientAdditionalInfoBO.CONGENT_DISEASE = RadCongDis.SelectedValue;
            objPPNPatientAdditionalInfoBO.CONSANG_MARRIAGE = RadConsangMarriage.SelectedValue;

            string familytype = "";
            string familycardtype = "";
            if (DdlFamilyType.SelectedIndex > 0)
            {
                familytype = DdlFamilyType.SelectedItem.Text;
            }
            if (DdlFamilyCardType.SelectedIndex > 0)
            {
                familycardtype = DdlFamilyCardType.SelectedItem.Text;
            }

            objPPNPatientAdditionalInfoBO.FAMILYTYPE = familytype;
            objPPNPatientAdditionalInfoBO.FAMILYCARDTYPE = familycardtype;

            string IllnessCause = "";
            foreach (ListItem item in CBLIllnessReasons.Items)
            {
                if (item.Selected)
                {
                    IllnessCause = IllnessCause + item.Text + "|";
                }
            }
            IllnessCause = IllnessCause.Trim('|');
            string typeofanesthesia = "";
            foreach (ListItem item in CBLAnesthesiaType.Items)
            {
                if (item.Selected)
                {
                    typeofanesthesia = typeofanesthesia + item.Text + "|";
                }
            }
            typeofanesthesia = typeofanesthesia.Trim('|');

            string epilepsy = Convert.ToString(RadEpilepsy.SelectedValue) + "-" + TxtEpilepsy.Text.Trim().Replace("-", " ");
            string cancer = Convert.ToString(RadCancer.SelectedValue) + "-" + TxtCancer.Text.Trim().Replace("-", " ");
            string arthiritis = Convert.ToString(RadArthritis.SelectedValue) + "-" + TxtArthritis.Text.Trim().Replace("-", " ");
            string SmokingHistory = Convert.ToString(RdoSmoking.SelectedValue) + "-" + TxtSmoking.Text.Trim().Replace("-", " ");

            if (epilepsy.Length > 500)
            {
                epilepsy = epilepsy.Substring(0, 500);
            }
            if (cancer.Length > 500)
            {
                cancer = cancer.Substring(0, 500);
            }
            if (arthiritis.Length > 500)
            {
                arthiritis = arthiritis.Substring(0, 500);
            }
            objPPNPatientAdditionalInfoBO.PRESENTILLNESSDUETO = IllnessCause;
            objPPNPatientAdditionalInfoBO.TYPEOFANESTHESIA = typeofanesthesia;
            string village = TxtVillage.Text.Trim();
            objPPNPatientAdditionalInfoBO.VILLAGE = village;
            objPPNPatientAdditionalInfoBO.SMOKING = SmokingHistory;
            objPPNPatientAdditionalInfoBO.EPILEPSY = epilepsy;
            objPPNPatientAdditionalInfoBO.CANCER = cancer;
            objPPNPatientAdditionalInfoBO.ARTHRITIS = arthiritis;
            objPPNPatientAdditionalInfoBO.DUTYDOC_CHARGES = Txtdutydoctor.Value.Trim();
            objPPNPatientAdditionalInfoBO.NURSE_CHARGES = Txtnursingcharges.Value.Trim();
            objPPNPatientAdditionalInfoBO.ICU_CHARGES = txticucharge.Value.Trim();
            objPPNPatientAdditionalInfoBO.SURGEON_CHARGES = TxtSurgeonCharges.Value.Trim();
            objPPNPatientAdditionalInfoBO.ASSTSURGEON_CHARGES = TxtAsstSurgeon.Value.Trim();
            objPPNPatientAdditionalInfoBO.ANESTHESIA_CHARGES = TxtAnesthesia.Value.Trim();
            objPPNPatientAdditionalInfoBO.IMPLANT_CHARGES = TxtImplantCharge.Value.Trim();
            objPPNPatientAdditionalInfoBO.CONSUMABLES_CHARGES = TxtConsumables.Value.Trim();
            objPPNPatientAdditionalInfoBO.DIET_CHARGES = TxtDiet.Text.Trim();
            objPPNPatientAdditionalInfoBO.BEDSIDE_CHARGES = TxtBedsidecharges.Value.Trim();
            objPPNPatientAdditionalInfoBO.PREM_RECIEPTNO = TxtPrmNum.Text.Trim();
            objPPNPatientAdditionalInfoBO.PATIENT_OCCUPATION = TxtPatOccupation.Value.Trim();
            objPPNPatientAdditionalInfoBO.EMP_OCCUPATION = TxtEmpOccupation.Value.Trim();
            objPPNPatientAdditionalInfoBO.EMP_ANNUALINCOME = TxtMainMemIncome.Value.Trim();
            objPPNPatientAdditionalInfoBO.EMPLOYER_VILLAGE = TxtEmployerVillage.Text.Trim();
            objPPNPatientAdditionalInfoBO.EMPLOYER_TALUK = TxtEmployerTaluk.Text.Trim();
            objPPNPatientAdditionalInfoBO.EMPLOYER_DISTRICT = TxtEmployerDistrict.Text.Trim();
            objPPNPatientAdditionalInfoBO.PATIENT_PHONE = TxtPhone.Value.Trim();
            string mlc_nonmlc = "";
            if (RBMLC.SelectedIndex > -1)
            {
                mlc_nonmlc = RBMLC.SelectedItem.Text;
            }
            objPPNPatientAdditionalInfoBO.MLC_NONMLC = mlc_nonmlc;
            #endregion

            FileUpload[] FileCtrl = new FileUpload[20] { File1, File2, File3, File4, File5, File6, File7, File8, File9, File10, File11, File12, File13, File14, File15, File16, File17, File18, File19, File20 };

            string[] filename = new string[20];


            try
            {
                string reff_no = "";
                string EarlierRefno = txtRelatedRefNo.Text;

                DataTable dtRelRefNo = (DataTable)ViewState["TBL_REL_REFNO"];

               
                    #region PmJay Transaction
                    PmJayBAL ObjPmJayBAL = new PmJayBAL();
                    PmJayTransactionBO PmJayTranBO = new PmJayTransactionBO();
                    PmJayTranBO.stateLgdCode = PmJayBAL.stateLgdCode;
                    PmJayTranBO.stateTrnId = objPatientMedicalDetailBO.REFNO;
                    PmJayTranBO.hospitalId = objTPADetailsBO.HOSPCODE;
                    PmJayTranBO.nhpmBeneficiaryId = objPatientInfoDetailsBO.PR_TPAID;
                    PmJayTranBO.nhpmBeneficiarySrcId = objPatientInfoDetailsBO.PR_POLNO;
                    PmJayTranBO.nhpmSchemeRenewalId = objPatientInfoDetailsBO.PR_TPAID;
                    PmJayTranBO.nhpmBeneficiaryFamilyId = objPatientInfoDetailsBO.PR_TPAID;
                    PmJayTranBO.nhpmPatientName = objPatientInfoDetailsBO.PR_NAME;
                    PmJayTranBO.nhpmPatientAge = objPatientInfoDetailsBO.PR_AGE;
                    PmJayTranBO.nhpmPatientGender = objPatientInfoDetailsBO.PR_SEX;
                    PmJayTranBO.nhpmDiagnosisCode = string.Empty;
                    PmJayTranBO.nhpmDiagnosisName = objPatientMedicalDetailBO.PDIAGNOSIS1;

                    string format = "dd/MM/yyyy h:m tt";
                    DateTime aDate;
                    string admdate = objHospitalDetailsBO.ADATE;
                    if (DateTime.TryParseExact(admdate, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out aDate))
                    {
                    }
                    PmJayTranBO.admissionDate = aDate.ToString(pmjayDateFormat);

                    if (txtExpectedDateSurgery.Value.Trim() != "" && txtExpectedDateSurgery.Value.Trim().Length == 10)
                    {
                        DateTime tDate;
                        string tddate = txtExpectedDateSurgery.Value.Trim();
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
                    string dcdate = objHospitalDetailsBO.DDATE;
                    if (DateTime.TryParseExact(dcdate, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out dDate))
                    {
                    }
                    PmJayTranBO.dischargeDate = dDate.ToString(pmjayDateFormat);

                    PmJayTranBO.treatingDoctorRegNo = objHospitalDetailsBO.PATIENTID;
                    PmJayTranBO.treatingDoctorName = objHospitalDetailsBO.TREATDOCTOR;
                    PmJayTranBO.treatingDoctorQualification = objHospitalDetailsBO.TREATDOCTOR_DESIGN;
                    PmJayTranBO.trnAmount = objHospitalDetailsBO.TREATMENTCOST;
                    PmJayTranBO.trnStatus = ObjPmJayBAL.getPmJayTransactionStatus("PREAUTH", "SUBMITTED");
                    PmJayTranBO.trnEventDate = trnDate;
                    PmJayTranBO.trnDetails = "no";
                    PmJayTranBO.aadharVerifiedYN = objPatientInfoDetailsBO.AADHAARSEEDING;
                    PmJayTranBO.enhancementFlag = "N";
                    PmJayTranBO.PACKAGE_PRO = objHospitalDetailsBO.PACKAGE_PRO;
                    PmJayTranBO.PACKAGE_RATE = objHospitalDetailsBO.PACKAGE_RATE;
                    PmJayTranBO.PACKAGE_PROC2 = objPPNPatientAdditionalInfoBO.PACKAGE_PROC2;
                    PmJayTranBO.PACKAGE_RATE2 = objPPNPatientAdditionalInfoBO.PACKAGE_RATE2;
                    PmJayTranBO.PACKAGE_PROC3 = objPPNPatientAdditionalInfoBO.PACKAGE_PROC3;
                    PmJayTranBO.PACKAGE_RATE3 = objPPNPatientAdditionalInfoBO.PACKAGE_RATE3;
                    PmJayTranBO.PACKAGE_PROC4 = objPPNPatientAdditionalInfoBO.PACKAGE_PROC4;
                    PmJayTranBO.PACKAGE_RATE4 = objPPNPatientAdditionalInfoBO.PACKAGE_RATE4;
                    PmJayTranBO.PACKAGE_PROC5 = objPPNPatientAdditionalInfoBO.PACKAGE_PROC5;
                    PmJayTranBO.PACKAGE_RATE5 = objPPNPatientAdditionalInfoBO.PACKAGE_RATE5;
                    PmJayTranBO.tpaCode = objPatientInfoDetailsBO.TPACODE;
                    PmJayTranBO.userId = objPatientInfoDetailsBO.USERID;
                    PmJayTranBO.cmchistnStatus = objHospitalDetailsBO.HOSPREQUEST;

                    string jsonPmjay = ObjPmJayBAL.getTransactionJson(PmJayTranBO);

                    #region "PMJAY New API"
                    PmJayTransactionNewBO PmJayTranNewBO = new PmJayTransactionNewBO();
                    PmJayTranNewBO.stateTrnId = objPatientMedicalDetailBO.REFNO;
                    PmJayTranNewBO.patientName = objPatientInfoDetailsBO.PR_NAME;

                    string gender = string.Empty;
                    if (!String.IsNullOrEmpty(objPatientInfoDetailsBO.PR_SEX.Trim()))
                    {
                        if (objPatientInfoDetailsBO.PR_SEX.Trim().ToLower().Equals("male"))
                        {
                            gender = "M";
                        }
                        else if (objPatientInfoDetailsBO.PR_SEX.Trim().ToLower().Equals("female"))
                        {
                            gender = "F";
                        }
                        else if (objPatientInfoDetailsBO.PR_SEX.Trim().ToLower().Equals("transgender"))
                        {
                            gender = "O";
                        }
                    }
                    PmJayTranNewBO.patientGender = gender;
                    PmJayTranNewBO.patientAge = !String.IsNullOrEmpty(objPatientInfoDetailsBO.PR_AGE.Trim()) ? objPatientInfoDetailsBO.PR_AGE.Trim() : "0";

                    if (!String.IsNullOrEmpty(txtDateOfBirth.Value.Trim()))
                    {
                        DateTime dobDate;
                        if (DateTime.TryParseExact(txtDateOfBirth.Value.Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out dobDate))
                        {
                        }
                        PmJayTranNewBO.patientBirthYear = dobDate.Year.ToString();
                    }
                    else
                    {
                        PmJayTranNewBO.patientBirthYear = string.Empty;
                    }

                    PmJayTranNewBO.patientContact = !String.IsNullOrEmpty(objPatientInfoDetailsBO.PR_MOBILE.Trim()) ? objPatientInfoDetailsBO.PR_MOBILE.Trim() : string.Empty;
                    PmJayTranNewBO.stateLgdCode = PmJayBAL.stateLgdCode;

                    string TPAZONE = !String.IsNullOrEmpty(objPatientInfoDetailsBO.TPAZONE.Trim()) ? objPatientInfoDetailsBO.TPAZONE.Trim() : string.Empty;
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

                    PmJayTranNewBO.patientAddress = !String.IsNullOrEmpty(objPatientInfoDetailsBO.PR_ADD.Trim()) ? objPatientInfoDetailsBO.PR_ADD.Trim() : string.Empty;
                    PmJayTranNewBO.patientBlock = String.Empty;
                    PmJayTranNewBO.patientVillage = !String.IsNullOrEmpty(TxtVillage.Text.Trim()) ? TxtVillage.Text.Trim() : string.Empty;
                    PmJayTranNewBO.patientBlockorULB = String.Empty;
                    PmJayTranNewBO.patientCityortown = !String.IsNullOrEmpty(CityTB.Text.Trim()) ? CityTB.Text.Trim() : string.Empty;
                    PmJayTranNewBO.memberType = String.Empty;
                    PmJayTranNewBO.pincode = !String.IsNullOrEmpty(PostalCodeTB.Text.Trim()) ? PostalCodeTB.Text.Trim() : string.Empty;
                    PmJayTranNewBO.dateOfRegistration = String.Empty;

                    DateTime adDate;
                    if (DateTime.TryParseExact(objHospitalDetailsBO.ADATE, "dd/MM/yyyy h:m tt", CultureInfo.InvariantCulture, DateTimeStyles.None, out adDate))
                    {
                    }
                    PmJayTranNewBO.admissionDate = adDate.ToString(pmjayDateFormat);

                    if (txtExpectedDateSurgery.Value.Trim() != "" && txtExpectedDateSurgery.Value.Trim().Length == 10)
                    {
                        DateTime tDate;
                        string tddate = txtExpectedDateSurgery.Value.Trim();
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

                    double TotalAppAmount = 0;
                    Double.TryParse(txtTotalAppAmt.Value, out TotalAppAmount);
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

                    TextBox[] dr_name = new TextBox[] { TxtDocName, TxtDocName2, TxtDocName3 };
                    DropDownList[] dr_designation = new DropDownList[] { ddlDocDesign, ddlDocDesign2, ddlDocDesign3 };
                    HtmlInputText[] dr_regno = new HtmlInputText[] { txtregno, txtregno2, txtregno3 };
                    HtmlInputText[] dr_phone = new HtmlInputText[] { txtdphone, txtdphone2, txtdphone3 };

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
                    string jsonPmjayNew = ObjPmJayBAL.getTransactionNewJson(PmJayTranNewBO);
                    #endregion

                    #endregion

                objPatientInfoDetailsBO.trnEventDate = trnDate;
                string pmjay_reff_no = string.Empty;
                DataTable dtRefNos = new DataTable();
                dtRefNos = ObjPreAuthBAL.UpdatePreAuthdetails_RTA(objPatientInfoDetailsBO, objPatientMedicalDetailBO, objHospitalDetailsBO, objTPADetailsBO, objPPNPatientAdditionalInfoBO, dtRelRefNo, PmJayTranBO, jsonPmjay, jsonPmjayNew);

                
                //isupdate = true;
                //if (isupdate)
                //{
                //    ViewState["isvalidexist"] = "yes";
                //    Session["msg"] = "Validation Remarks for " + lblpname.Text + " is Updated.";
                //    Response.Redirect("TPAInbox.aspx", false);
                //}
                //else
                //{
                //    MessageLBL.Text = "Validation Remarks cannot be Updated...Please Check the data and try again.";
                //}

                //if (dtRefNos.Rows.Count > 0)
                //{
                //    reff_no = dtRefNos.Rows[0][0].ToString();
                //    pmjay_reff_no = dtRefNos.Rows[1][0].ToString();
                //    if (pmjay_reff_no.Length > 0)
                //    {
                //        try
                //        {   ObjPmJayBAL.testTransactionService("PREAUTH", PmJayTranBO, pmjay_reff_no); }
                //        catch { }                       
                //    }
                //}
                int IsExhausted = ObjPreAuthBAL.SumAssuredExhausted(txttpaid.Value.Trim(), TPACode);
                message = "Request For  " + txtpname.Value + " Is Submitted To " + DdlProvider.SelectedItem.Text + " ... ";

                if (reff_no.Length > 3)
                {
                    LBLRefId.Text = reff_no;
                }

                if (dtRefNos.Rows.Count > 0)
                {
                    //string report1 = txtremark1.Text.Trim();
                    //string report2 = txtremark2.Text.Trim();
                    //string report3 = txtremark3.Text.Trim();
                    //string report4 = txtremark4.Text.Trim();
                    try
                    {
                        for (int i = 0; i < 20; i++)
                        {
                            if (FileCtrl[i].HasFile)
                            {
                                filename[i] = System.IO.Path.GetFileName(FileCtrl[i].PostedFile.FileName);
                                // Modified by Karthi download / upload on  23-04-2014
                                filename[i] = objUnZipFile.ReplaceSpecialCharacters(filename[i]);
                                //if (filename[i].Contains("&"))
                                //{
                                //    filename[i] = filename[i].Replace("&", "_");
                                //}
                                //if (filename[i].Contains("'"))
                                //{
                                //    filename[i] = filename[i].Replace("'", "_");
                                //}
                                // filename[i] = lbFile1.Text + filename[i];
                                filename[i] = LBLRefId.Text + "_1_" + filename[i];
                                if ((FileCtrl[i].PostedFile.ContentLength > 0) && (FileCtrl[i].PostedFile.ContentLength < UploadFileMaxSize))
                                {
                                    SaveLocation = SaveLocationDir + filename[i];
                                    FileCtrl[i].PostedFile.SaveAs(SaveLocation);
                                }
                                else
                                {
                                    filename[i] = "";
                                    //message = message + " File " + FileCtrl[i].FileName + " At S.No. " + (i + 1) + " Cannot be Uploaded...Size Should be Less Than 5MB !";
                                    message = message + " File " + FileCtrl[i].FileName + " At S.No. " + (i + 1) + " Cannot be Uploaded...Size Should be Less Than " + Uploadinmb + " MB !";
                                }
                            }
                            else
                            {
                                filename[i] = "";
                            }
                        }
                        objBrowserBO = new BrowserBO();
                        if (lbFile1.Text.Length > 4)
                        {
                            objBrowserBO.FILE1 = lbFile1.Text;
                        }
                        else
                        {
                            objBrowserBO.FILE1 = filename[0];
                        }
                        if (lbFile2.Text.Length > 4)
                        {
                            objBrowserBO.FILE2 = lbFile2.Text;
                        }
                        else
                        {
                            objBrowserBO.FILE2 = filename[1];
                        }
                        objBrowserBO.FILE3 = filename[2];
                        objBrowserBO.FILE4 = filename[3];
                        objBrowserBO.FILE5 = filename[4];
                        objBrowserBO.FILE6 = filename[5];
                        objBrowserBO.FILE7 = filename[6];
                        objBrowserBO.FILE8 = filename[7];
                        objBrowserBO.FILE9 = filename[8];
                        objBrowserBO.FILE10 = filename[9];
                        objBrowserBO.FILE11 = filename[10];
                        objBrowserBO.FILE12 = filename[11];
                        objBrowserBO.FILE13 = filename[12];
                        objBrowserBO.FILE14 = filename[13];
                        objBrowserBO.FILE15 = filename[14];
                        objBrowserBO.FILE16 = filename[15];
                        objBrowserBO.FILE17 = filename[16];
                        objBrowserBO.FILE18 = filename[17];
                        objBrowserBO.FILE19 = filename[18];
                        objBrowserBO.FILE20 = filename[19];
                        objBrowserBO.REMARKS1 = txtremark1.Text.Trim();
                        objBrowserBO.REMARKS2 = txtremark2.Text.Trim();
                        objBrowserBO.REMARKS3 = txtremark3.Text.Trim();
                        objBrowserBO.REMARKS4 = txtremark4.Text.Trim();
                        objBrowserBO.REMARKS5 = txtremark5.Text.Trim();
                        objBrowserBO.REMARKS6 = txtremark6.Text.Trim();
                        objBrowserBO.REMARKS7 = txtremark7.Text.Trim();
                        objBrowserBO.REMARKS8 = txtremark8.Text.Trim();
                        objBrowserBO.REMARKS9 = txtremark9.Text.Trim();
                        objBrowserBO.REMARKS10 = txtremark10.Text.Trim();
                        objBrowserBO.REMARKS11 = txtremark11.Text.Trim();
                        objBrowserBO.REMARKS12 = txtremark12.Text.Trim();
                        objBrowserBO.REMARKS13 = txtremark13.Text.Trim();
                        objBrowserBO.REMARKS14 = txtremark14.Text.Trim();
                        objBrowserBO.REMARKS15 = txtremark15.Text.Trim();
                        objBrowserBO.REMARKS16 = txtremark16.Text.Trim();
                        objBrowserBO.REMARKS17 = txtremark17.Text.Trim();
                        objBrowserBO.REMARKS18 = txtremark18.Text.Trim();
                        objBrowserBO.REMARKS19 = txtremark19.Text.Trim();
                        objBrowserBO.REMARKS20 = txtremark20.Text.Trim();
                        objBrowserBO.REFNO = LBLRefId.Text;
                        //Added by Nithya on 28/3/2014 - upload video files
                        objBrowserBO.FILE21 = FileVidArr[0];
                        objBrowserBO.FILE22 = FileVidArr[1];
                        objBrowserBO.FILE23 = FileVidArr[2];
                        objBrowserBO.FILE24 = FileVidArr[3];
                        objBrowserBO.FILE25 = FileVidArr[4];
                        objBrowserBO.REMARKS21 = txtVideoRemarks1.Value;
                        objBrowserBO.REMARKS22 = txtVideoRemarks2.Value;
                        objBrowserBO.REMARKS23 = txtVideoRemarks3.Value;
                        objBrowserBO.REMARKS24 = txtVideoRemarks4.Value;
                        objBrowserBO.REMARKS25 = txtVideoRemarks5.Value;
                        //END

                        ObjPreAuthBAL.UpdateBrowseDetails(objBrowserBO);

                        emailSend = true;
                        ViewState["Files"] = filename;
                        bool IntTPA = false;
                        string[] tpaArray = (string[])ObjPreAuthBAL.GetPPNInt();
                        for (int i = 0; i < tpaArray.Length; i++)
                        {
                            if (TPACode == tpaArray[i])
                            {
                                IntTPA = true;
                                break;
                            }
                        }
                        decimal At = Convert.ToDecimal(ap);
                        //if (IntTPA)
                        //{
                        //    postPreAuth(LBLRefId.Text, TPACode, hospName, Userid, requestDT, hospCode, At, timediff);
                        //}

                        #region system validate
                        int historyid1 = Convert.ToInt32(ViewState["historyid"]);
                        int Hid1 = historyid1 + 1;
                        string Hid = Convert.ToString(Hid1);
                        string severity = "MEDIUM";
                        string valRemarks = severity + ": " + "System to validated.";
                        string isexist = "no";
                        string cancelType = string.Empty;

                        string preauth_status = "";
                        string entitycode = Convert.ToString(Session["entitycode"]);
                        string userid = Convert.ToString(Session["userid"]);
                        if ((entitycode.Contains("CGHS")) || (entitycode.Contains("ECHS")))
                        {
                            preauth_status = "ACKNOWLEDGED";
                        }
                        else
                        {
                            preauth_status = "VALIDATED";
                        }

                        int chkrefno = ObjPreAuthBAL.checkrefvalid(refno, Hid);
                        if (chkrefno < 1)
                        {
                            ObjPreAuthBAL.Preauth_SaveBy_Validator(refno, Hid, userid, valRemarks, preauth_status, cancelType, isexist);
                        }
                        else
                        {
                            isexist = "yes";
                            ObjPreAuthBAL.Preauth_SaveBy_Validator(refno, Hid, userid, valRemarks, preauth_status, cancelType, isexist);
                        }
                        #endregion
                    }
                    finally
                    {
                        if (!emailSend)
                        {
                            message = message + " But File Upload transaction is failed Please check uploaded file data in Re-Request webform.";
                        }
                        ResetFields();
                    }
                    Session["msg"] = message;
                    //Response.Redirect("~/PPN/Hospital/UI/HospitalPreauthInbox.aspx");

                    if (IsExhausted == 1)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Sum Insured Exhausted.'); window.open('../PPN/Hospital/UI/HospitalPreauthInbox.aspx','_self');", true);
                    }
                    else
                    {
                        Response.Redirect("~/PPN/Hospital/UI/HospitalPreauthInbox.aspx");
                    }
                }
            }
            catch (ThreadAbortException ex)
            {
            }
            catch (System.Exception ex)
            {
                message = "Your Request could not be submitted. Please check the data and Re-Submit.";
                appErr.Err_Log_Write("UpdateToDataBase ->  " + decRefno + " - " + ex.ToString() + " Your Request could not be submitted. Please check the data and Re-Submit.");
            }
            finally
            {
                MessageLBL.Text = message;
                //Added by Karthick Hiding error log from user on 16/03/2016
                //appErr.Err_Log_Write("UpdateToDataBase ->  " + message + " There seems to be an Exception. Please inform the IT Team.");
                //Session["msg"] = message;
                //Response.Redirect("~/PPN/Hospital/UI/HospitalPreauthInbox.aspx");
            }
        }
        finally
        {
            objPatientInfoDetailsBO = null;
            objPatientMedicalDetailBO = null;
            objHospitalDetailsBO = null;
            objTPADetailsBO = null;
            objPPNPatientAdditionalInfoBO = null;
            ObjPreAuthBAL = null;
            objHelperBAL = null;
            objBrowserBO = null;
            entityBAL = null;
        }
    }

    private void UpdateReRequest()
    {
        string pmjayDateFormat = "yyyy-MM-dd HH:mm:ss";
        string trnDate = DateTime.Now.ToString(pmjayDateFormat);

        ObjPreAuthBAL = new PreAuthBAL();
        objPatientInfoDetailsBO = new PatientInfoDetailsBO();
        objPatientMedicalDetailBO = new PatientMedicalDetailBO();
        objHospitalDetailsBO = new HospitalDetailsBO();
        objTPADetailsBO = new TPADetailsBO();
        objPPNPatientAdditionalInfoBO = new PPNPatientAdditionalInfoBO();
        NewEntityBAL entityBAL = new NewEntityBAL();
        bool emailsend = false;
        string message = "";
        objHelperDateUI = new HelperDateUI();
        //OleDbTransaction txn = null;
        try
        {
            string refNo = Convert.ToString(decRefno).Trim();

            string address = txtaddr.Value.Trim();
            if (address.Length > 75)
            {
                address = address.Substring(0, 75);
            }
            string pdiag1 = txtpdiagnosis1.Text.Trim();
            if (pdiag1.Length > 200)
            {
                pdiag1 = pdiag1.Substring(0, 200);
            }
            string pdiag2 = txtpdiagnosis2.Text.Trim();
            if (pdiag2.Length > 200)
            {
                pdiag2 = pdiag2.Substring(0, 200);
            }
            string casesheet = txtcasheet.Value.Trim();
            if (casesheet.Length > 1000)
            {
                casesheet = casesheet.Substring(0, 1000);
            }
            string causeinjury = txtinjuri.Value.Trim();
            if (causeinjury.Length > 150)
            {
                causeinjury = causeinjury.Substring(0, 150);
            }

            string dt = System.DateTime.Now.ToString();
            string requestDT = System.DateTime.Now.ToString();
            //VillageAuto
            objPatientInfoDetailsBO.REFNO = refNo;
            objPatientInfoDetailsBO.PR_NAME = txtpname.Value.Trim();
            objPatientInfoDetailsBO.PR_AGE = txtage.Value.Trim() + " " + DDlage.SelectedItem.Text;
            objPatientInfoDetailsBO.PR_SEX = ddlsex.SelectedItem.Text;
            objPatientInfoDetailsBO.PR_CORP = Convert.ToString(txtcorporate.Text.Trim());
            objPatientInfoDetailsBO.PR_CORPID = txtEmpID.Value.Trim();
            objPatientInfoDetailsBO.PR_TPA = DdlProvider.SelectedItem.Text;
            objPatientInfoDetailsBO.PR_TPAID = txttpaid.Value.Trim();
            objPatientInfoDetailsBO.PR_MOBILE = txtmobile.Value.Trim();
            objPatientInfoDetailsBO.PR_POLTYPE = txtcardtype.Text.Trim();
            objPatientInfoDetailsBO.PR_POLNO = txtpolno.Value.Trim();
            objPatientInfoDetailsBO.DATETIME1 = requestDT.ToString();
            objPatientInfoDetailsBO.PR_ADD = address;
            objPatientInfoDetailsBO.PR_MAILID = txtmail.Value.Trim();
            objPatientInfoDetailsBO.EMPLOYEENAME = txtEmpName.Value.Trim();
            objPatientInfoDetailsBO.TPACODE = DdlProvider.SelectedItem.Value;
            objPatientInfoDetailsBO.USERID = Convert.ToString(Session["userid"]);
            //Added by Nithya on 19/11/2014 - entrolmentType 
            objPatientInfoDetailsBO.ENROLMENTTYPE = hidEnrolmentType.Value == "0" ? 0 : Convert.ToInt32(hidEnrolmentType.Value.Trim());
            objPatientInfoDetailsBO.PMJAYFLAG = hidPmjayFlag.Value == "0" ? 0 : Convert.ToInt32(hidPmjayFlag.Value.Trim());
            objPatientInfoDetailsBO.AADHAARSEEDING = String.IsNullOrEmpty(hidAadhaarSeeding.Value.ToString().Trim()) ? "N" : hidAadhaarSeeding.Value.ToString().Trim();
            //Added by Karthick Aadhar Card No on 19/01/2015
            //objPatientInfoDetailsBO.AADHARCARDNO = txtAadharCardNo.Text.Trim();
            if (!String.IsNullOrEmpty(txtAadharCardNo.Text.Trim()) && txtAadharCardNo.Text.Trim().Length == 12)
            {
                objPatientInfoDetailsBO.AADHARCARDNO = txtAadharCardNo.Text.ToString().Trim();
            }
            else
            {
                objPatientInfoDetailsBO.AADHARCARDNO = ViewState["AADHAR_CARD_NO"] != null ? ViewState["AADHAR_CARD_NO"].ToString() : string.Empty;
            }
            string relation = "";
            if (DdlRelation.SelectedIndex > 0)
            {
                relation = DdlRelation.SelectedItem.Value + "|" + DdlRelation.SelectedItem.Text;
            }
            objPatientInfoDetailsBO.RELATION = relation;

            string inscompcode = "";
            if (DdlInsComp.SelectedIndex > 0)
            {
                inscompcode = DdlInsComp.SelectedValue;
            }
            objPatientInfoDetailsBO.PR_INSCOMP = inscompcode;
            if (txtDateReportingNWH.Value.Trim().Length > 5)
            {
                objPatientInfoDetailsBO.DATE_REPORTING_NWH = objHelperDateUI.IndiaToUS(txtDateReportingNWH.Value).ToString();
            }
            else
            {
                objPatientInfoDetailsBO.DATE_REPORTING_NWH = "";
            }
            objPatientInfoDetailsBO.MARITAL_STATUS = ddlMaritalStatus.SelectedItem.Text;
            if (ddlChildYesNo.SelectedItem.Value.Equals("Y"))
            {
                objPatientInfoDetailsBO.IS_CHILD = "1";
            }
            else
            {
                objPatientInfoDetailsBO.IS_CHILD = "0";
            }
            if (txtDateOfBirth.Value.Trim().Length > 5)
            {
                objPatientInfoDetailsBO.DATE_OF_BIRTH = objHelperDateUI.IndiaToUS(txtDateOfBirth.Value).ToString();
            }
            else
            {
                objPatientInfoDetailsBO.DATE_OF_BIRTH = "";
            }
            if (ddlReferrer.SelectedItem.Value != "0")
            {
                objPatientInfoDetailsBO.REFERAL_TYPE = ddlReferrer.SelectedItem.Text;
            }
            if (txtreferaldate.Value.Trim().Length > 5)
            {
                objPatientInfoDetailsBO.DATE_OF_REFERAL = objHelperDateUI.IndiaToUS(txtreferaldate.Value).ToString();
            }
            else
            {
                objPatientInfoDetailsBO.DATE_OF_REFERAL = "";
            }

            objPatientInfoDetailsBO.REFERRER_REMARKS = txtReferrerRemarks.Text;
            objPatientInfoDetailsBO.REFERRER_ID = TxtReferalId.Text;

            string anypredis = Convert.ToString(rbPredis.SelectedValue) + "-" + TxtComplication.Text.Trim().Replace("-", " ");

            objPatientMedicalDetailBO.IP_OPNO = TXTIPNum.Value.Trim();
            objPatientMedicalDetailBO.ADAILMENT = txtailment.Value.Trim();
            objPatientMedicalDetailBO.DURADALIMENT = txtdofpail.Value.Trim();
            objPatientMedicalDetailBO.EARHISOFAILMENT = txtehistory.Value.Trim();
            objPatientMedicalDetailBO.RELAVENTCLINFIND = txtcfinding.Value.Trim();
            objPatientMedicalDetailBO.ANYPREDIS = anypredis;
            objPatientMedicalDetailBO.PDIAGNOSIS1 = pdiag1;
            objPatientMedicalDetailBO.ICD1 = Convert.ToString(TxtICD1.Text.Trim());
            objPatientMedicalDetailBO.PDIAGNOSIS2 = pdiag2;
            objPatientMedicalDetailBO.ICD2 = Convert.ToString(TxtICD2.Text.Trim());
            objPatientMedicalDetailBO.PDIAGNOSIS3 = "";
            objPatientMedicalDetailBO.ICD3 = "";
            objPatientMedicalDetailBO.PDIAGNOSIS4 = "";
            objPatientMedicalDetailBO.ICD4 = "";
            objPatientMedicalDetailBO.PDIAGNOSIS5 = "";
            objPatientMedicalDetailBO.ICD5 = "";
            objPatientMedicalDetailBO.INVESTIGATION = txtinvest.Value.Trim();
            objPatientMedicalDetailBO.CPTCODE1 = Convert.ToString(TxtCPT1.Text.Trim());
            objPatientMedicalDetailBO.INTENSIVECARE = txtintensive.Value.Trim();
            objPatientMedicalDetailBO.CPTCODE2 = Convert.ToString(TxtCPT2.Text.Trim());
            objPatientMedicalDetailBO.MEDICALMANGEMENT = txtmedical.Value.Trim();
            objPatientMedicalDetailBO.CPTCODE3 = Convert.ToString(TxtCPT3.Text.Trim());
            objPatientMedicalDetailBO.SURGICALMANAGEMENT = txtsmanage.Value.Trim();
            objPatientMedicalDetailBO.CPTCODE4 = Convert.ToString(TxtCPT4.Text.Trim());
            objPatientMedicalDetailBO.PROPOSEDOTHERS = txtprothers.Value.Trim();
            objPatientMedicalDetailBO.CPTCODE5 = Convert.ToString(TxtCPT5.Text.Trim());
            objPatientMedicalDetailBO.BP = txtBP.Text.Trim();
            objPatientMedicalDetailBO.CSV = txtCVS.Text.Trim();
            objPatientMedicalDetailBO.PA = txtPA.Text.Trim();
            objPatientMedicalDetailBO.RS = txtRS.Text.Trim();
            objPatientMedicalDetailBO.TREATMENT_TYPE = rbtnTreatementType.SelectedItem.Text;
            objPatientMedicalDetailBO.TEMPERATURE = txtTemperature.Text;

            string hyperten = Convert.ToString(rbHT.SelectedValue) + "-" + txtHT.Text.Trim().Replace("-", " ");
            objPatientMedicalDetailBO.HYPERTENSION = hyperten;
            string diabetics = Convert.ToString(rbDiabetic.SelectedValue) + "-" + txtDiabetic.Text.Trim().Replace("-", " ");
            objPatientMedicalDetailBO.DIABETICS = diabetics;
            string heart = Convert.ToString(rbHeart.SelectedValue) + "-" + txtHeart.Text.Trim().Replace("-", " ");
            objPatientMedicalDetailBO.HEARTDISEASE = heart;
            string copd = Convert.ToString(rbCOPD.SelectedValue) + "-" + txtcopd.Text.Trim().Replace("-", " ");
            objPatientMedicalDetailBO.COPD = copd;
            string asthma = Convert.ToString(rbAsthama.SelectedValue) + "-" + txtAsthama.Text.Trim().Replace("-", " ");
            objPatientMedicalDetailBO.ASTHMA = asthma;
            string std = Convert.ToString(rbSTD.SelectedValue) + "-" + txtstd.Text.Trim().Replace("-", " ");
            objPatientMedicalDetailBO.STD = std;
            string others = Convert.ToString(rbDiseases.SelectedValue) + "-" + txtDiseases.Text.Trim().Replace("-", " ");
            objPatientMedicalDetailBO.PREOTHERS = others;

            string alcohol = Convert.ToString(rbDrugsIntox.SelectedValue) + "-" + txtAlcoholDrug.Text.Trim().Replace("-", " ");

            objPatientMedicalDetailBO.CAUSEOFINJURY = causeinjury;
            objPatientMedicalDetailBO.DATEOFINJURY = txtinjurydate.Text.Trim();
            objPatientMedicalDetailBO.FIR = rbDocCer.SelectedValue;
            objPatientMedicalDetailBO.ALCOHOL_DRUGS = alcohol;
            objPatientMedicalDetailBO.G = txtg.Value.Trim();
            objPatientMedicalDetailBO.P = txtp.Value.Trim();
            objPatientMedicalDetailBO.L = txtl.Value.Trim();
            objPatientMedicalDetailBO.A = txta.Value.Trim();
            objPatientMedicalDetailBO.LMP = txtlmp.Value.Trim();
            objPatientMedicalDetailBO.EDD = txtedd.Value.Trim();
            objPatientMedicalDetailBO.EXPECTED = Convert.ToString(ddlexpected.SelectedItem);
            string addate = txtFromDate.Value.Trim() + " " + ddlhour.SelectedValue + ":" + TxtMin.Text.Trim() + " " + ddlampm.SelectedItem.Text;

            string roomno = TxtRoomNo.Text.Trim().Replace("|", "");
            string bedno = TxtBedNo.Text.Trim().Replace("|", "");
            string roomtype = TxtRoomType.Value.Trim().Replace("|", "") + "|" + roomno + "|" + bedno;
            if (roomtype.Length > 50)
            {
                roomtype = roomtype.Substring(0, 50);
            }

            string reqtype = "";
            if (RadioButtonList1.SelectedItem.Text.Length > 3)
            {
                if (RadioButtonList1.SelectedItem.Text == "SUBMITTED" || RadioButtonList1.SelectedItem.Text == "RECONSIDER" || RadioButtonList1.SelectedItem.Text == "INFO SUBMITTED" || RadioButtonList1.SelectedItem.Text == "ENHANCE" || RadioButtonList1.SelectedItem.Text == "CANCEL")
                {
                    reqtype = "VALIDATED";
                }
                else
                {
                    reqtype = RadioButtonList1.SelectedItem.Text;
                }
            }
            else
            {
                if (RadioButtonList1.SelectedItem.Text == "SUBMITTED" || RadioButtonList1.SelectedItem.Text == "RECONSIDER" || RadioButtonList1.SelectedItem.Text == "INFO SUBMITTED" || RadioButtonList1.SelectedItem.Text == "ENHANCE" || RadioButtonList1.SelectedItem.Text == "CANCEL")
                {
                    reqtype = "VALIDATED";
                }
                else
                {
                    reqtype = RadioButtonList1.SelectedItem.Text;
                }
                    
            }

            objHospitalDetailsBO.ADATE = addate;
            objHospitalDetailsBO.DDATE = txtToDate.Value.Trim();
            objHospitalDetailsBO.FOLLOWUPDATE = txtFollowUpDate.Value.Trim();
            objHospitalDetailsBO.DURSTAY = txtdurstay.Value.Trim();
            objHospitalDetailsBO.ROOMTYPE = roomtype;
            objHospitalDetailsBO.ROOMRENT = txtrrent.Value.Trim();
            objHospitalDetailsBO.MEDICINE = txtmedicine.Value.Trim();
            objHospitalDetailsBO.SEREXPENCIES = txtexpen.Value.Trim();
            objHospitalDetailsBO.TREATDOCTOR = TxtDocName.Text.Trim();
            objHospitalDetailsBO.TREATDOCTOR_DESIGN = ddlDocDesign.SelectedItem.Text.Trim();
            objHospitalDetailsBO.DOCPHNNO = txtdphone.Value.Trim();
            objHospitalDetailsBO.HOSPREQUEST = reqtype;
            objHospitalDetailsBO.DOCFEES = txtdfee.Value.Trim();
            objHospitalDetailsBO.INVCHARGES = txticharge.Value.Trim();
            objHospitalDetailsBO.OTHERS = txtothers.Value.Trim();
            objHospitalDetailsBO.TREATMENTCOST = hidtcost.Value.Trim(); //txttcost.Value.Trim();
            objHospitalDetailsBO.TCINWORDS = HidCostWords.Value.Trim();
            objHospitalDetailsBO.CASESHEET = casesheet;
            objHospitalDetailsBO.PATIENTID = txtregno.Value.Trim();
            if (txtExpectedDateSurgery.Value.Trim().Length > 5)
            {
                objHospitalDetailsBO.EXPECTED_DATE_SURGERY = objHelperDateUI.IndiaToUS(txtExpectedDateSurgery.Value).ToString();
            }
            else
            {
                objHospitalDetailsBO.EXPECTED_DATE_SURGERY = "";
            }
            string CounselingRemarks = txtCounselingRemarks.Value.Trim();
            if (CounselingRemarks.Length > 500)
            {
                CounselingRemarks = CounselingRemarks.Substring(0, 500);
            }
            objHospitalDetailsBO.COUNSELING_DOCTOR_REMARKS = CounselingRemarks;
            if (txtICUStay.Value.Trim().Length == 0)
            {
                objHospitalDetailsBO.DURATION_STAY_ICU = 0;
            }
            else
            {
                objHospitalDetailsBO.DURATION_STAY_ICU = Convert.ToInt32(txtICUStay.Value);
            }
            if (txtRoomStay.Value.Trim().Length == 0)
            {
                objHospitalDetailsBO.DURATION_STAY_ROOM = 0;
            }
            else
            {
                objHospitalDetailsBO.DURATION_STAY_ROOM = Convert.ToInt32(txtRoomStay.Value);
            }
            objHospitalDetailsBO.TREATDOCTOR2 = TxtDocName2.Text.Trim();
            objHospitalDetailsBO.TREATDOCTOR_DESIGN2 = ddlDocDesign2.SelectedItem.Text.Trim();
            objHospitalDetailsBO.DOCREGNO2 = txtregno2.Value.Trim();
            objHospitalDetailsBO.DOCPHNNO2 = txtdphone2.Value.Trim();
            objHospitalDetailsBO.TREATDOCTOR3 = TxtDocName3.Text.Trim();
            objHospitalDetailsBO.TREATDOCTOR_DESIGN3 = ddlDocDesign3.SelectedItem.Text.Trim();
            objHospitalDetailsBO.DOCREGNO3 = txtregno3.Value.Trim();
            objHospitalDetailsBO.DOCPHNNO3 = txtdphone3.Value.Trim();
            String strCommiteAppFile = "";
            String SaveLocation = "";
            string SaveLocationDir = fBAL.getUploadPath("PREAUTH"); //added by Karthick on 15-12-2014 - file upload download
            if (FileCommte.HasFile)
            {
                strCommiteAppFile = System.IO.Path.GetFileName(FileCommte.PostedFile.FileName);
                // Modified by Karthi download / upload on  23-04-2014
                strCommiteAppFile = objUnZipFile.ReplaceSpecialCharacters(strCommiteAppFile);
                int historyid = Convert.ToInt32(ViewState["historyid"]);
                int Hid = historyid + 1;
                // Modified by Comitte Approved on  02-03-2015
                strCommiteAppFile = refNo + "_" + Hid + "_Commite_" + strCommiteAppFile;
                if ((FileCommte.PostedFile.ContentLength > 0) && (FileCommte.PostedFile.ContentLength < UploadFileMaxSize))
                {
                    SaveLocation = SaveLocationDir + strCommiteAppFile;
                    FileCommte.PostedFile.SaveAs(SaveLocation);
                }
            }
            if (strCommiteAppFile.Length > 3)
            {
                objHospitalDetailsBO.CommiteAppFile = strCommiteAppFile;
            }
            else if (lnkCommteAppFile.Text.Length > 3)
            {
                //Code commented & added by Nithya on 11/04/2017
                //if (hidUploadAppFile.Value == "1")
                //{
                //    strCommiteAppFile = lnkCommteAppFile.Text;
                //}
                //objHospitalDetailsBO.CommiteAppFile = lnkCommteAppFile.Text;

                if (hidUploadAppFile.Value == "1")
                {
                    objHospitalDetailsBO.CommiteAppFile = lnkCommteAppFile.Text;
                }
                else
                {
                    objHospitalDetailsBO.CommiteAppFile = "";
                }
            }
            else
            {
                objHospitalDetailsBO.CommiteAppFile = "";
            }

            string ap = "0";

            objTPADetailsBO.PREAUTHSTATUS = reqtype;
            objTPADetailsBO.TPARESPONSE = null;
            objTPADetailsBO.AUTHORIZEDTIME = "";
            objTPADetailsBO.TIMEDIFF = "";
            objTPADetailsBO.APPAMOUNT = ap;
            string packagename = "";
            string packagerate = "";
            string package_count = "";
            string package_subtotal = "";
            string package_noofstay_flag = "";
            string package_noofstay_Count = "";
            if ((TxtPackage.Text.Trim().Length > 3) && (DdlPackageRate.SelectedIndex > 0))
            {
                packagename = TxtPackage.Text.Trim();
                packagerate = DdlPackageRate.SelectedItem.Text;
                //package_count = txtPackage_Count.SelectedIndex > 0 ? txtPackage_Count.SelectedItem.Value.Trim() : string.Empty;
                package_count = txtHidstay.Value.Trim();
                package_subtotal = lblPackage_SubTotal.Text.Trim();
                package_noofstay_flag = hidPackage_NoofStay.Value.Trim();
                package_noofstay_Count = hidPackage_NoofStay_Count.Value.Trim();
            }
            objHospitalDetailsBO.PACKAGE_PRO = packagename;
            objHospitalDetailsBO.PACKAGE_RATE = packagerate;
            objHospitalDetailsBO.PACKAGE_PRO_NOOFSTAY = package_count;
            objHospitalDetailsBO.PACKAGE_PRO_SUB_TOTAL = package_subtotal;
            objHospitalDetailsBO.PACKAGE_PRO_NOOFSTAY_FLAG = package_noofstay_flag;
            objHospitalDetailsBO.PACKAGE_PRO_NOOFSTAY_COUNT = package_noofstay_Count;

            objHospitalDetailsBO.IMPLANTNAME = TxtImplantName.Text.Trim();
            objPatientInfoDetailsBO.TOKEN_VAL = txtCardIssueDate.Value.Trim();
            objPatientInfoDetailsBO.TPAZONE = DDLtpaZone.SelectedItem.Text;
            objPPNPatientAdditionalInfoBO.MEMBCATEGORY = DdlMembCategory.SelectedItem.Text;
            objPPNPatientAdditionalInfoBO.EMPCATEGORY = "";
            objPPNPatientAdditionalInfoBO.DISTRICT = TxtDistrict.Text.Trim();
            objPPNPatientAdditionalInfoBO.STATE = TxtState.Text.Trim();
            objPPNPatientAdditionalInfoBO.DOCSPECIALITY = "";
            packagename = "";
            packagerate = "";
            package_count = "";
            package_subtotal = "";
            package_noofstay_flag = "";
            package_noofstay_Count = "";
            if (TxtPackage1.Text.Trim().Length > 3)
            {
                if (TxtSelrate1.Value.Trim().Length > 0)
                {
                    packagename = TxtPackage1.Text.Trim();
                    packagerate = TxtSelrate1.Value.Trim();
                    //package_count = txtPackage1_Count.SelectedIndex > 0 ? txtPackage1_Count.SelectedItem.Value.Trim() : string.Empty;
                    package_count = txtHidstay1.Value.Trim();
                    package_subtotal = lblPackage1_SubTotal.Text.Trim();
                    package_noofstay_flag = hidPackage1_NoofStay.Value.Trim();
                    package_noofstay_Count = hidPackage1_NoofStay_Count.Value.Trim();
                }
            }
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC2 = packagename;
            objPPNPatientAdditionalInfoBO.PACKAGE_RATE2 = packagerate;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC2_NOOFSTAY = package_count;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC2_SUB_TOTAL = package_subtotal;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC2_NOOFSTAY_FLAG = package_noofstay_flag;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC2_NOOFSTAY_COUNT = package_noofstay_Count;
            packagename = "";
            packagerate = "";
            package_count = "";
            package_subtotal = "";
            package_noofstay_flag = "";
            package_noofstay_Count = "";
            if (TxtPackage2.Text.Trim().Length > 3)
            {
                if (TxtSelrate2.Value.Trim().Length > 0)
                {
                    packagename = TxtPackage2.Text.Trim();
                    packagerate = TxtSelrate2.Value.Trim();
                    //package_count = txtPackage2_Count.SelectedIndex > 0 ? txtPackage2_Count.SelectedItem.Value.Trim() : string.Empty;
                    package_count = txtHidstay2.Value.Trim();
                    package_subtotal = lblPackage2_SubTotal.Text.Trim();
                    package_noofstay_flag = hidPackage2_NoofStay.Value.Trim();
                    package_noofstay_Count = hidPackage2_NoofStay_Count.Value.Trim();
                }
            }
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC3 = packagename;
            objPPNPatientAdditionalInfoBO.PACKAGE_RATE3 = packagerate;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC3_NOOFSTAY = package_count;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC3_SUB_TOTAL = package_subtotal;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC3_NOOFSTAY_FLAG = package_noofstay_flag;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC3_NOOFSTAY_COUNT = package_noofstay_Count;
            packagename = "";
            packagerate = "";
            package_count = "";
            package_subtotal = "";
            package_noofstay_flag = "";
            package_noofstay_Count = "";
            if (TxtPackage3.Text.Trim().Length > 3)
            {
                if (TxtSelrate3.Value.Trim().Length > 0)
                {
                    packagename = TxtPackage3.Text.Trim();
                    packagerate = TxtSelrate3.Value.Trim();
                    //package_count = txtPackage3_Count.SelectedIndex > 0 ? txtPackage3_Count.SelectedItem.Value.Trim() : string.Empty;
                    package_count = txtHidstay3.Value.Trim();
                    package_subtotal = lblPackage3_SubTotal.Text.Trim();
                    package_noofstay_flag = hidPackage3_NoofStay.Value.Trim();
                    package_noofstay_Count = hidPackage3_NoofStay_Count.Value.Trim();
                }
            }
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC4 = packagename;
            objPPNPatientAdditionalInfoBO.PACKAGE_RATE4 = packagerate;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC4_NOOFSTAY = package_count;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC4_SUB_TOTAL = package_subtotal;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC4_NOOFSTAY_FLAG = package_noofstay_flag;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC4_NOOFSTAY_COUNT = package_noofstay_Count;
            packagename = "";
            packagerate = "";
            package_count = "";
            package_subtotal = "";
            package_noofstay_flag = "";
            package_noofstay_Count = "";
            if (TxtPackage4.Text.Trim().Length > 3)
            {
                if (TxtSelrate4.Value.Trim().Length > 0)
                {
                    packagename = TxtPackage4.Text.Trim();
                    packagerate = TxtSelrate4.Value.Trim();
                    //package_count = txtPackage4_Count.SelectedIndex > 0 ? txtPackage4_Count.SelectedItem.Value.Trim() : string.Empty;
                    package_count = txtHidstay4.Value.Trim();
                    package_subtotal = lblPackage4_SubTotal.Text.Trim();
                    package_noofstay_flag = hidPackage4_NoofStay.Value.Trim();
                    package_noofstay_Count = hidPackage4_NoofStay_Count.Value.Trim();
                }
            }
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC5 = packagename;
            objPPNPatientAdditionalInfoBO.PACKAGE_RATE5 = packagerate;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC5_NOOFSTAY = package_count;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC5_SUB_TOTAL = package_subtotal;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC5_NOOFSTAY_FLAG = package_noofstay_flag;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC5_NOOFSTAY_COUNT = package_noofstay_Count;
            packagename = "";
            packagerate = "";
            package_count = "";
            package_subtotal = "";
            package_noofstay_flag = "";
            package_noofstay_Count = "";
            if (TxtPackage5.Text.Trim().Length > 3)
            {
                if (TxtSelrate5.Value.Trim().Length > 0)
                {
                    packagename = TxtPackage5.Text.Trim();
                    packagerate = TxtSelrate5.Value.Trim();                    
                    package_count = txtHidstay5.Value.Trim();
                    package_subtotal = lblPackage5_SubTotal.Text.Trim();
                    package_noofstay_flag = hidPackage5_NoofStay.Value.Trim();
                    package_noofstay_Count = hidPackage5_NoofStay_Count.Value.Trim();
                }
            }
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC6 = packagename;
            objPPNPatientAdditionalInfoBO.PACKAGE_RATE6 = packagerate;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC6_NOOFSTAY = package_count;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC6_SUB_TOTAL = package_subtotal;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC6_NOOFSTAY_FLAG = package_noofstay_flag;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC6_NOOFSTAY_COUNT = package_noofstay_Count;
            packagename = "";
            packagerate = "";
            package_count = "";
            package_subtotal = "";
            package_noofstay_flag = "";
            package_noofstay_Count = "";
            if (TxtPackage6.Text.Trim().Length > 3)
            {
                if (TxtSelrate6.Value.Trim().Length > 0)
                {
                    packagename = TxtPackage6.Text.Trim();
                    packagerate = TxtSelrate6.Value.Trim();
                    package_count = txtHidstay6.Value.Trim();
                    package_subtotal = lblPackage6_SubTotal.Text.Trim();
                    package_noofstay_flag = hidPackage6_NoofStay.Value.Trim();
                    package_noofstay_Count = hidPackage6_NoofStay_Count.Value.Trim();
                }
            }
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC7 = packagename;
            objPPNPatientAdditionalInfoBO.PACKAGE_RATE7 = packagerate;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC7_NOOFSTAY = package_count;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC7_SUB_TOTAL = package_subtotal;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC7_NOOFSTAY_FLAG = package_noofstay_flag;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC7_NOOFSTAY_COUNT = package_noofstay_Count;
            packagename = "";
            packagerate = "";
            package_count = "";
            package_subtotal = "";
            package_noofstay_flag = "";
            package_noofstay_Count = "";
            if (TxtPackage7.Text.Trim().Length > 3)
            {
                if (TxtSelrate7.Value.Trim().Length > 0)
                {
                    packagename = TxtPackage7.Text.Trim();
                    packagerate = TxtSelrate7.Value.Trim();
                    package_count = txtHidstay7.Value.Trim();
                    package_subtotal = lblPackage7_SubTotal.Text.Trim();
                    package_noofstay_flag = hidPackage7_NoofStay.Value.Trim();
                    package_noofstay_Count = hidPackage7_NoofStay_Count.Value.Trim();
                }
            }
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC8 = packagename;
            objPPNPatientAdditionalInfoBO.PACKAGE_RATE8 = packagerate;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC8_NOOFSTAY = package_count;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC8_SUB_TOTAL = package_subtotal;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC8_NOOFSTAY_FLAG = package_noofstay_flag;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC8_NOOFSTAY_COUNT = package_noofstay_Count;
            packagename = "";
            packagerate = "";
            package_count = "";
            package_subtotal = "";
            package_noofstay_flag = "";
            package_noofstay_Count = "";
            if (TxtPackage8.Text.Trim().Length > 3)
            {
                if (TxtSelrate8.Value.Trim().Length > 0)
                {
                    packagename = TxtPackage8.Text.Trim();
                    packagerate = TxtSelrate8.Value.Trim();
                    package_count = txtHidstay8.Value.Trim();
                    package_subtotal = lblPackage8_SubTotal.Text.Trim();
                    package_noofstay_flag = hidPackage8_NoofStay.Value.Trim();
                    package_noofstay_Count = hidPackage8_NoofStay_Count.Value.Trim();
                }
            }
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC9 = packagename;
            objPPNPatientAdditionalInfoBO.PACKAGE_RATE9 = packagerate;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC9_NOOFSTAY = package_count;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC9_SUB_TOTAL = package_subtotal;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC9_NOOFSTAY_FLAG = package_noofstay_flag;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC9_NOOFSTAY_COUNT = package_noofstay_Count;
            packagename = "";
            packagerate = "";
            package_count = "";
            package_subtotal = "";
            package_noofstay_flag = "";
            package_noofstay_Count = "";
            if (TxtPackage9.Text.Trim().Length > 3)
            {
                if (TxtSelrate9.Value.Trim().Length > 0)
                {
                    packagename = TxtPackage9.Text.Trim();
                    packagerate = TxtSelrate9.Value.Trim();
                    package_count = txtHidstay9.Value.Trim();
                    package_subtotal = lblPackage9_SubTotal.Text.Trim();
                    package_noofstay_flag = hidPackage9_NoofStay.Value.Trim();
                    package_noofstay_Count = hidPackage9_NoofStay_Count.Value.Trim();
                }
            }
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC10 = packagename;
            objPPNPatientAdditionalInfoBO.PACKAGE_RATE10 = packagerate;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC10_NOOFSTAY = package_count;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC10_SUB_TOTAL = package_subtotal;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC10_NOOFSTAY_FLAG = package_noofstay_flag;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC10_NOOFSTAY_COUNT = package_noofstay_Count;
            packagename = "";
            packagerate = "";
            package_count = "";
            package_subtotal = "";
            package_noofstay_flag = "";
            package_noofstay_Count = "";
            if (TxtPackage10.Text.Trim().Length > 3)
            {
                if (TxtSelrate10.Value.Trim().Length > 0)
                {
                    packagename = TxtPackage10.Text.Trim();
                    packagerate = TxtSelrate10.Value.Trim();
                    package_count = txtHidstay10.Value.Trim();
                    package_subtotal = lblPackage10_SubTotal.Text.Trim();
                    package_noofstay_flag = hidPackage10_NoofStay.Value.Trim();
                    package_noofstay_Count = hidPackage10_NoofStay_Count.Value.Trim();
                }
            }
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC11 = packagename;
            objPPNPatientAdditionalInfoBO.PACKAGE_RATE11 = packagerate;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC11_NOOFSTAY = package_count;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC11_SUB_TOTAL = package_subtotal;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC11_NOOFSTAY_FLAG = package_noofstay_flag;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC11_NOOFSTAY_COUNT = package_noofstay_Count;
            packagename = "";
            packagerate = "";
            package_count = "";
            package_subtotal = "";
            package_noofstay_flag = "";
            package_noofstay_Count = "";
            if (TxtPackage11.Text.Trim().Length > 3)
            {
                if (TxtSelrate11.Value.Trim().Length > 0)
                {
                    packagename = TxtPackage11.Text.Trim();
                    packagerate = TxtSelrate11.Value.Trim();
                    package_count = txtHidstay11.Value.Trim();
                    package_subtotal = lblPackage11_SubTotal.Text.Trim();
                    package_noofstay_flag = hidPackage11_NoofStay.Value.Trim();
                    package_noofstay_Count = hidPackage11_NoofStay_Count.Value.Trim();
                }
            }
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC12 = packagename;
            objPPNPatientAdditionalInfoBO.PACKAGE_RATE12 = packagerate;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC12_NOOFSTAY = package_count;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC12_SUB_TOTAL = package_subtotal;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC12_NOOFSTAY_FLAG = package_noofstay_flag;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC12_NOOFSTAY_COUNT = package_noofstay_Count;
            packagename = "";
            packagerate = "";
            package_count = "";
            package_subtotal = "";
            package_noofstay_flag = "";
            package_noofstay_Count = "";
            if (TxtPackage12.Text.Trim().Length > 3)
            {
                if (TxtSelrate12.Value.Trim().Length > 0)
                {
                    packagename = TxtPackage12.Text.Trim();
                    packagerate = TxtSelrate12.Value.Trim();
                    package_count = txtHidstay12.Value.Trim();
                    package_subtotal = lblPackage12_SubTotal.Text.Trim();
                    package_noofstay_flag = hidPackage12_NoofStay.Value.Trim();
                    package_noofstay_Count = hidPackage12_NoofStay_Count.Value.Trim();
                }
            }
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC13 = packagename;
            objPPNPatientAdditionalInfoBO.PACKAGE_RATE13 = packagerate;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC13_NOOFSTAY = package_count;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC13_SUB_TOTAL = package_subtotal;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC13_NOOFSTAY_FLAG = package_noofstay_flag;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC13_NOOFSTAY_COUNT = package_noofstay_Count;
            packagename = "";
            packagerate = "";
            package_count = "";
            package_subtotal = "";
            package_noofstay_flag = "";
            package_noofstay_Count = "";
            if (TxtPackage13.Text.Trim().Length > 3)
            {
                if (TxtSelrate13.Value.Trim().Length > 0)
                {
                    packagename = TxtPackage13.Text.Trim();
                    packagerate = TxtSelrate13.Value.Trim();
                    package_count = txtHidstay13.Value.Trim();
                    package_subtotal = lblPackage13_SubTotal.Text.Trim();
                    package_noofstay_flag = hidPackage13_NoofStay.Value.Trim();
                    package_noofstay_Count = hidPackage13_NoofStay_Count.Value.Trim();
                }
            }
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC14 = packagename;
            objPPNPatientAdditionalInfoBO.PACKAGE_RATE14 = packagerate;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC14_NOOFSTAY = package_count;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC14_SUB_TOTAL = package_subtotal;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC14_NOOFSTAY_FLAG = package_noofstay_flag;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC14_NOOFSTAY_COUNT = package_noofstay_Count;
            packagename = "";
            packagerate = "";
            package_count = "";
            package_subtotal = "";
            package_noofstay_flag = "";
            package_noofstay_Count = "";
            if (TxtPackage14.Text.Trim().Length > 3)
            {
                if (TxtSelrate14.Value.Trim().Length > 0)
                {
                    packagename = TxtPackage14.Text.Trim();
                    packagerate = TxtSelrate14.Value.Trim();
                    package_count = txtHidstay14.Value.Trim();
                    package_subtotal = lblPackage14_SubTotal.Text.Trim();
                    package_noofstay_flag = hidPackage14_NoofStay.Value.Trim();
                    package_noofstay_Count = hidPackage14_NoofStay_Count.Value.Trim();
                }
            }
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC15 = packagename;
            objPPNPatientAdditionalInfoBO.PACKAGE_RATE15 = packagerate;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC15_NOOFSTAY = package_count;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC15_SUB_TOTAL = package_subtotal;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC15_NOOFSTAY_FLAG = package_noofstay_flag;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC15_NOOFSTAY_COUNT = package_noofstay_Count;
            packagename = "";
            packagerate = "";
            package_count = "";
            package_subtotal = "";
            package_noofstay_flag = "";
            package_noofstay_Count = "";
            if (TxtPackage15.Text.Trim().Length > 3)
            {
                if (TxtSelrate15.Value.Trim().Length > 0)
                {
                    packagename = TxtPackage15.Text.Trim();
                    packagerate = TxtSelrate15.Value.Trim();
                    package_count = txtHidstay15.Value.Trim();
                    package_subtotal = lblPackage15_SubTotal.Text.Trim();
                    package_noofstay_flag = hidPackage15_NoofStay.Value.Trim();
                    package_noofstay_Count = hidPackage15_NoofStay_Count.Value.Trim();
                }
            }
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC16 = packagename;
            objPPNPatientAdditionalInfoBO.PACKAGE_RATE16 = packagerate;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC16_NOOFSTAY = package_count;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC16_SUB_TOTAL = package_subtotal;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC16_NOOFSTAY_FLAG = package_noofstay_flag;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC16_NOOFSTAY_COUNT = package_noofstay_Count;
            packagename = "";
            packagerate = "";
            package_count = "";
            package_subtotal = "";
            package_noofstay_flag = "";
            package_noofstay_Count = "";
            if (TxtPackage16.Text.Trim().Length > 3)
            {
                if (TxtSelrate16.Value.Trim().Length > 0)
                {
                    packagename = TxtPackage16.Text.Trim();
                    packagerate = TxtSelrate16.Value.Trim();
                    package_count = txtHidstay16.Value.Trim();
                    package_subtotal = lblPackage16_SubTotal.Text.Trim();
                    package_noofstay_flag = hidPackage16_NoofStay.Value.Trim();
                    package_noofstay_Count = hidPackage16_NoofStay_Count.Value.Trim();
                }
            }
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC17 = packagename;
            objPPNPatientAdditionalInfoBO.PACKAGE_RATE17 = packagerate;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC17_NOOFSTAY = package_count;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC17_SUB_TOTAL = package_subtotal;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC17_NOOFSTAY_FLAG = package_noofstay_flag;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC17_NOOFSTAY_COUNT = package_noofstay_Count;
            packagename = "";
            packagerate = "";
            package_count = "";
            package_subtotal = "";
            package_noofstay_flag = "";
            package_noofstay_Count = "";
            if (TxtPackage17.Text.Trim().Length > 3)
            {
                if (TxtSelrate17.Value.Trim().Length > 0)
                {
                    packagename = TxtPackage17.Text.Trim();
                    packagerate = TxtSelrate17.Value.Trim();
                    package_count = txtHidstay17.Value.Trim();
                    package_subtotal = lblPackage17_SubTotal.Text.Trim();
                    package_noofstay_flag = hidPackage17_NoofStay.Value.Trim();
                    package_noofstay_Count = hidPackage17_NoofStay_Count.Value.Trim();
                }
            }
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC18 = packagename;
            objPPNPatientAdditionalInfoBO.PACKAGE_RATE18 = packagerate;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC18_NOOFSTAY = package_count;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC18_SUB_TOTAL = package_subtotal;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC18_NOOFSTAY_FLAG = package_noofstay_flag;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC18_NOOFSTAY_COUNT = package_noofstay_Count;
            packagename = "";
            packagerate = "";
            package_count = "";
            package_subtotal = "";
            package_noofstay_flag = "";
            package_noofstay_Count = "";
            if (TxtPackage18.Text.Trim().Length > 3)
            {
                if (TxtSelrate18.Value.Trim().Length > 0)
                {
                    packagename = TxtPackage18.Text.Trim();
                    packagerate = TxtSelrate18.Value.Trim();
                    package_count = txtHidstay18.Value.Trim();
                    package_subtotal = lblPackage18_SubTotal.Text.Trim();
                    package_noofstay_flag = hidPackage18_NoofStay.Value.Trim();
                    package_noofstay_Count = hidPackage18_NoofStay_Count.Value.Trim();
                }
            }
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC19 = packagename;
            objPPNPatientAdditionalInfoBO.PACKAGE_RATE19 = packagerate;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC19_NOOFSTAY = package_count;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC19_SUB_TOTAL = package_subtotal;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC19_NOOFSTAY_FLAG = package_noofstay_flag;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC19_NOOFSTAY_COUNT = package_noofstay_Count;
            packagename = "";
            packagerate = "";
            package_count = "";
            package_subtotal = "";
            package_noofstay_flag = "";
            package_noofstay_Count = "";
            if (TxtPackage19.Text.Trim().Length > 3)
            {
                if (TxtSelrate19.Value.Trim().Length > 0)
                {
                    packagename = TxtPackage19.Text.Trim();
                    packagerate = TxtSelrate19.Value.Trim();
                    package_count = txtHidstay19.Value.Trim();
                    package_subtotal = lblPackage19_SubTotal.Text.Trim();
                    package_noofstay_flag = hidPackage19_NoofStay.Value.Trim();
                    package_noofstay_Count = hidPackage19_NoofStay_Count.Value.Trim();
                }
            }
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC20 = packagename;
            objPPNPatientAdditionalInfoBO.PACKAGE_RATE20 = packagerate;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC20_NOOFSTAY = package_count;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC20_SUB_TOTAL = package_subtotal;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC20_NOOFSTAY_FLAG = package_noofstay_flag;
            objPPNPatientAdditionalInfoBO.PACKAGE_PROC20_NOOFSTAY_COUNT = package_noofstay_Count;
            //packagename = "";
            //packagerate = "";
            //package_count = "";
            //package_subtotal = "";
            //package_noofstay_flag = "";
            //package_noofstay_Count = "";
            //if (TxtPackage20.Text.Trim().Length > 3)
            //{
            //    if (TxtSelrate20.Value.Trim().Length > 0)
            //    {
            //        packagename = TxtPackage20.Text.Trim();
            //        packagerate = TxtSelrate20.Value.Trim();
            //        package_count = txtHidstay20.Value.Trim();
            //        package_subtotal = lblPackage20_SubTotal.Text.Trim();
            //        package_noofstay_flag = hidPackage20_NoofStay.Value.Trim();
            //        package_noofstay_Count = hidPackage20_NoofStay_Count.Value.Trim();
            //    }
            //}

            objPPNPatientAdditionalInfoBO.PULSE = Txtpulse.Text.Trim();
            objPPNPatientAdditionalInfoBO.REFERRER_TYPE = "";
            objPPNPatientAdditionalInfoBO.REFERRER_REM = "";
            objPPNPatientAdditionalInfoBO.CNS = TxtCNS.Text.Trim();
            objPPNPatientAdditionalInfoBO.CONGENT_DISEASE = RadCongDis.SelectedValue;
            objPPNPatientAdditionalInfoBO.CONSANG_MARRIAGE = RadConsangMarriage.SelectedValue;
            string familytype = "";
            string familycardtype = "";
            if (DdlFamilyType.SelectedIndex > 0)
            {
                familytype = DdlFamilyType.SelectedItem.Text;
            }
            if (DdlFamilyCardType.SelectedIndex > 0)
            {
                familycardtype = DdlFamilyCardType.SelectedItem.Text;
            }
            objPPNPatientAdditionalInfoBO.FAMILYTYPE = familytype;
            objPPNPatientAdditionalInfoBO.FAMILYCARDTYPE = familycardtype;

            string IllnessCause = "";
            foreach (ListItem item in CBLIllnessReasons.Items)
            {
                if (item.Selected)
                {
                    IllnessCause = IllnessCause + item.Text + "|";
                }
            }
            IllnessCause = IllnessCause.Trim('|');
            string typeofanesthesia = "";
            foreach (ListItem item in CBLAnesthesiaType.Items)
            {
                if (item.Selected)
                {
                    typeofanesthesia = typeofanesthesia + item.Text + "|";
                }
            }
            typeofanesthesia = typeofanesthesia.Trim('|');

            string epilepsy = Convert.ToString(RadEpilepsy.SelectedValue) + "-" + TxtEpilepsy.Text.Trim().Replace("-", " ");
            string cancer = Convert.ToString(RadCancer.SelectedValue) + "-" + TxtCancer.Text.Trim().Replace("-", " ");
            string arthiritis = Convert.ToString(RadArthritis.SelectedValue) + "-" + TxtArthritis.Text.Trim().Replace("-", " ");
            string SmokingHistory = Convert.ToString(RdoSmoking.SelectedValue) + "-" + TxtSmoking.Text.Trim().Replace("-", " ");

            if (epilepsy.Length > 500)
            {
                epilepsy = epilepsy.Substring(0, 500);
            }
            if (cancer.Length > 500)
            {
                cancer = cancer.Substring(0, 500);
            }
            if (arthiritis.Length > 500)
            {
                arthiritis = arthiritis.Substring(0, 500);
            }
            objPPNPatientAdditionalInfoBO.PRESENTILLNESSDUETO = IllnessCause;
            objPPNPatientAdditionalInfoBO.TYPEOFANESTHESIA = typeofanesthesia;

            string village = TxtVillage.Text.Trim();
            objPPNPatientAdditionalInfoBO.VILLAGE = village;
            objPPNPatientAdditionalInfoBO.SMOKING = SmokingHistory;
            objPPNPatientAdditionalInfoBO.EPILEPSY = epilepsy;
            objPPNPatientAdditionalInfoBO.CANCER = cancer;
            objPPNPatientAdditionalInfoBO.ARTHRITIS = arthiritis;
            objPPNPatientAdditionalInfoBO.DUTYDOC_CHARGES = Txtdutydoctor.Value.Trim();
            objPPNPatientAdditionalInfoBO.NURSE_CHARGES = Txtnursingcharges.Value.Trim();
            objPPNPatientAdditionalInfoBO.ICU_CHARGES = txticucharge.Value.Trim();
            objPPNPatientAdditionalInfoBO.SURGEON_CHARGES = TxtSurgeonCharges.Value.Trim();
            objPPNPatientAdditionalInfoBO.ASSTSURGEON_CHARGES = TxtAsstSurgeon.Value.Trim();
            objPPNPatientAdditionalInfoBO.ANESTHESIA_CHARGES = TxtAnesthesia.Value.Trim();
            objPPNPatientAdditionalInfoBO.IMPLANT_CHARGES = TxtImplantCharge.Value.Trim();
            objPPNPatientAdditionalInfoBO.CONSUMABLES_CHARGES = TxtConsumables.Value.Trim();
            objPPNPatientAdditionalInfoBO.DIET_CHARGES = TxtDiet.Text.Trim();
            objPPNPatientAdditionalInfoBO.BEDSIDE_CHARGES = TxtBedsidecharges.Value.Trim();
            objPPNPatientAdditionalInfoBO.PREM_RECIEPTNO = TxtPrmNum.Text.Trim();
            objPPNPatientAdditionalInfoBO.PATIENT_OCCUPATION = TxtPatOccupation.Value.Trim();
            objPPNPatientAdditionalInfoBO.EMP_OCCUPATION = TxtEmpOccupation.Value.Trim();
            objPPNPatientAdditionalInfoBO.EMP_ANNUALINCOME = TxtMainMemIncome.Value.Trim();
            objPPNPatientAdditionalInfoBO.EMPLOYER_VILLAGE = TxtEmployerVillage.Text.Trim();
            objPPNPatientAdditionalInfoBO.EMPLOYER_TALUK = TxtEmployerTaluk.Text.Trim();
            objPPNPatientAdditionalInfoBO.EMPLOYER_DISTRICT = TxtEmployerDistrict.Text.Trim();
            objPPNPatientAdditionalInfoBO.PATIENT_PHONE = TxtPhone.Value.Trim();
            objPatientInfoDetailsBO.CITY = CityTB.Text.Trim();
            objPatientInfoDetailsBO.POSTCODE = PostalCodeTB.Text.Trim();
            string mlc_nonmlc = "";
            if (RBMLC.SelectedIndex > -1)
            {
                mlc_nonmlc = RBMLC.SelectedItem.Text;
            }
            objPPNPatientAdditionalInfoBO.MLC_NONMLC = mlc_nonmlc;

            DataTable dtRelRefNo = (DataTable)ViewState["TBL_REL_REFNO"];

            
            #region PmJay Transaction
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
                PmJayTranBO.stateTrnId = refNo;
                PmJayTranBO.hospitalId = Convert.ToString(Session["entitycode"]);
                PmJayTranBO.nhpmBeneficiaryId = objPatientInfoDetailsBO.PR_TPAID;
                PmJayTranBO.nhpmBeneficiarySrcId = objPatientInfoDetailsBO.PR_POLNO;
                PmJayTranBO.nhpmSchemeRenewalId = objPatientInfoDetailsBO.PR_TPAID;
                PmJayTranBO.nhpmBeneficiaryFamilyId = objPatientInfoDetailsBO.PR_TPAID;
                PmJayTranBO.nhpmPatientName = objPatientInfoDetailsBO.PR_NAME;
                PmJayTranBO.nhpmPatientAge = objPatientInfoDetailsBO.PR_AGE;
                PmJayTranBO.nhpmPatientGender = objPatientInfoDetailsBO.PR_SEX;
                PmJayTranBO.nhpmDiagnosisCode = string.Empty;
                PmJayTranBO.nhpmDiagnosisName = objPatientMedicalDetailBO.PDIAGNOSIS1;

                string format = "dd/MM/yyyy h:m tt";
                DateTime aDate;
                string admdate = objHospitalDetailsBO.ADATE;
                if (DateTime.TryParseExact(admdate, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out aDate))
                {
                }
                PmJayTranBO.admissionDate = aDate.ToString(pmjayDateFormat);

                if (txtExpectedDateSurgery.Value.Trim() != "" && txtExpectedDateSurgery.Value.Trim().Length == 10)
                {
                    DateTime tDate;
                    string tddate = txtExpectedDateSurgery.Value.Trim();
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
                string dcdate = objHospitalDetailsBO.DDATE;
                if (DateTime.TryParseExact(dcdate, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out dDate))
                {
                }
                PmJayTranBO.dischargeDate = dDate.ToString(pmjayDateFormat);

                PmJayTranBO.treatingDoctorRegNo = objHospitalDetailsBO.PATIENTID;
                PmJayTranBO.treatingDoctorName = objHospitalDetailsBO.TREATDOCTOR;
                PmJayTranBO.treatingDoctorQualification = objHospitalDetailsBO.TREATDOCTOR_DESIGN;
                PmJayTranBO.trnAmount = objHospitalDetailsBO.TREATMENTCOST;
                PmJayTranBO.trnStatus = ObjPmJayBAL.getPmJayTransactionStatus("PREAUTH", objHospitalDetailsBO.HOSPREQUEST);
                PmJayTranBO.trnEventDate = trnDate;
                PmJayTranBO.trnDetails = "no";
                PmJayTranBO.aadharVerifiedYN = objPatientInfoDetailsBO.AADHAARSEEDING;

                double TotalAppAmount = 0;
                Double.TryParse(txtTotalAppAmt.Value, out TotalAppAmount);
                PmJayTranBO.enhancementFlag = TotalAppAmount > 0 ? "Y" : "N";

                PmJayTranBO.PACKAGE_PRO = objHospitalDetailsBO.PACKAGE_PRO;
                PmJayTranBO.PACKAGE_RATE = objHospitalDetailsBO.PACKAGE_RATE;
                PmJayTranBO.PACKAGE_PROC2 = objPPNPatientAdditionalInfoBO.PACKAGE_PROC2;
                PmJayTranBO.PACKAGE_RATE2 = objPPNPatientAdditionalInfoBO.PACKAGE_RATE2;
                PmJayTranBO.PACKAGE_PROC3 = objPPNPatientAdditionalInfoBO.PACKAGE_PROC3;
                PmJayTranBO.PACKAGE_RATE3 = objPPNPatientAdditionalInfoBO.PACKAGE_RATE3;
                PmJayTranBO.PACKAGE_PROC4 = objPPNPatientAdditionalInfoBO.PACKAGE_PROC4;
                PmJayTranBO.PACKAGE_RATE4 = objPPNPatientAdditionalInfoBO.PACKAGE_RATE4;
                PmJayTranBO.PACKAGE_PROC5 = objPPNPatientAdditionalInfoBO.PACKAGE_PROC5;
                PmJayTranBO.PACKAGE_RATE5 = objPPNPatientAdditionalInfoBO.PACKAGE_RATE5;
                PmJayTranBO.tpaCode = DdlProvider.SelectedValue;
                PmJayTranBO.userId = Session["userid"].ToString();
                PmJayTranBO.cmchistnStatus = objHospitalDetailsBO.HOSPREQUEST;

                jsonPmjay = ObjPmJayBAL.getTransactionJson(PmJayTranBO);

                #region "PMJAY New API"
                PmJayTransactionNewBO PmJayTranNewBO = new PmJayTransactionNewBO();
                PmJayTranNewBO.stateTrnId = objPatientMedicalDetailBO.REFNO;
                PmJayTranNewBO.patientName = objPatientInfoDetailsBO.PR_NAME;

                string gender = string.Empty;
                if (!String.IsNullOrEmpty(objPatientInfoDetailsBO.PR_SEX.Trim()))
                {
                    if (objPatientInfoDetailsBO.PR_SEX.Trim().ToLower().Equals("male"))
                    {
                        gender = "M";
                    }
                    else if (objPatientInfoDetailsBO.PR_SEX.Trim().ToLower().Equals("female"))
                    {
                        gender = "F";
                    }
                    else if (objPatientInfoDetailsBO.PR_SEX.Trim().ToLower().Equals("transgender"))
                    {
                        gender = "O";
                    }
                }
                PmJayTranNewBO.patientGender = gender;
                PmJayTranNewBO.patientAge = !String.IsNullOrEmpty(objPatientInfoDetailsBO.PR_AGE.Trim()) ? objPatientInfoDetailsBO.PR_AGE.Trim() : "0";

                if (!String.IsNullOrEmpty(txtDateOfBirth.Value.Trim()))
                {
                    DateTime dobDate;
                    if (DateTime.TryParseExact(txtDateOfBirth.Value.Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out dobDate))
                    {
                    }
                    PmJayTranNewBO.patientBirthYear = dobDate.Year.ToString();
                }
                else
                {
                    PmJayTranNewBO.patientBirthYear = string.Empty;
                }

                PmJayTranNewBO.patientContact = !String.IsNullOrEmpty(objPatientInfoDetailsBO.PR_MOBILE.Trim()) ? objPatientInfoDetailsBO.PR_MOBILE.Trim() : string.Empty;
                PmJayTranNewBO.stateLgdCode = PmJayBAL.stateLgdCode;

                string TPAZONE = !String.IsNullOrEmpty(objPatientInfoDetailsBO.TPAZONE.Trim()) ? objPatientInfoDetailsBO.TPAZONE.Trim() : string.Empty;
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

                PmJayTranNewBO.patientAddress = !String.IsNullOrEmpty(objPatientInfoDetailsBO.PR_ADD.Trim()) ? objPatientInfoDetailsBO.PR_ADD.Trim() : string.Empty;
                PmJayTranNewBO.patientBlock = String.Empty;
                PmJayTranNewBO.patientVillage = !String.IsNullOrEmpty(TxtVillage.Text.Trim()) ? TxtVillage.Text.Trim() : string.Empty;
                PmJayTranNewBO.patientBlockorULB = String.Empty;
                PmJayTranNewBO.patientCityortown = !String.IsNullOrEmpty(CityTB.Text.Trim()) ? CityTB.Text.Trim() : string.Empty;
                PmJayTranNewBO.memberType = String.Empty;
                PmJayTranNewBO.pincode = !String.IsNullOrEmpty(PostalCodeTB.Text.Trim()) ? PostalCodeTB.Text.Trim() : string.Empty;
                PmJayTranNewBO.dateOfRegistration = String.Empty;

                DateTime adDate;
                if (DateTime.TryParseExact(objHospitalDetailsBO.ADATE, "dd/MM/yyyy h:m tt", CultureInfo.InvariantCulture, DateTimeStyles.None, out adDate))
                {
                }
                PmJayTranNewBO.admissionDate = adDate.ToString(pmjayDateFormat);

                if (txtExpectedDateSurgery.Value.Trim() != "" && txtExpectedDateSurgery.Value.Trim().Length == 10)
                {
                    DateTime tDate;
                    string tddate = txtExpectedDateSurgery.Value.Trim();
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

                TextBox[] dr_name = new TextBox[] { TxtDocName, TxtDocName2, TxtDocName3 };
                DropDownList[] dr_designation = new DropDownList[] { ddlDocDesign, ddlDocDesign2, ddlDocDesign3 };
                HtmlInputText[] dr_regno = new HtmlInputText[] { txtregno, txtregno2, txtregno3 };
                HtmlInputText[] dr_phone = new HtmlInputText[] { txtdphone, txtdphone2, txtdphone3 };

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
            objPatientInfoDetailsBO.trnEventDate = trnDate;
            //objHospitalDetailsBO.HOSPREQUEST = "";
            string pmjay_reff_no = ObjPreAuthBAL.InsertReRequestPreAuthdetails_RTA(objPatientInfoDetailsBO, objPatientMedicalDetailBO, objHospitalDetailsBO, objTPADetailsBO, objPPNPatientAdditionalInfoBO, dtRelRefNo, PmJayTranBO, jsonPmjay, jsonPmjayNew);
            if (pmjay_reff_no.Length > 0)
            {
                try
                { ObjPmJayBAL.testTransactionService("PREAUTH", PmJayTranBO, pmjay_reff_no); }
                catch { }
            }

            emailsend = true;
            message = "Preauth Re-Request/Enhance For  " + txtpname.Value + " Is Submitted. ";


            int count = 0;
            FileUpload[] FileControlsArr = { File1, File2, File3, File4, File5, File6, File7, File8, File9, File10, File11, File12, File13, File14, File15, File16, File17, File18, File19, File20 };
            TextBox[] fileremarks = { txtremark1, txtremark2, txtremark3, txtremark4, txtremark5, txtremark6, txtremark7, txtremark8, txtremark9, txtremark10, txtremark11, txtremark12, txtremark13, txtremark14, txtremark15, txtremark16, txtremark17, txtremark18, txtremark19, txtremark20 };

            string[] fnArr = new string[20];
            string[] strfileremarks = new string[20];
            try
            {
                int hid = Convert.ToInt32(ViewState["historyid"]) + 1;
                //ViewState["historyid"]
                for (int i = 0; i < 20; i++)
                {
                    fnArr[i] = "";
                }
                string filename = "";

                for (int i = 0; i < 20; i++)
                {
                    filename = "";
                    if ((FileControlsArr[i].Enabled) && (FileControlsArr[i].HasFile))
                    {
                        if ((FileControlsArr[i].PostedFile.ContentLength > 0) && (FileControlsArr[i].PostedFile.ContentLength < UploadFileMaxSize))
                        {
                            filename = System.IO.Path.GetFileName(FileControlsArr[i].PostedFile.FileName);
                            filename = objUnZipFile.ReplaceSpecialCharacters(filename);
                            //if (filename.Contains("&"))
                            //{
                            //    filename = filename.Replace("&", "_"); 
                            //}
                            //if (filename.Contains("'"))
                            //{
                            //    filename = filename.Replace("'", "_");
                            //}

                            FileControlsArr[i].PostedFile.SaveAs(SaveLocationDir + refNo + "_" + hid + "_" + filename);
                            count++;
                            fnArr[i] = refNo + "_" + hid + "_" + filename;
                            strfileremarks[i] = fileremarks[i].Text;
                        }
                        else
                        {
                            //message += "File " + FileControlsArr[i].FileName + " At S.No. " + (i + 1) + " Cannot be Uploaded...Size Should be Less Than 5MB.";
                            message += "File " + FileControlsArr[i].FileName + " At S.No. " + (i + 1) + " Cannot be Uploaded...Size Should be Less Than " + Uploadinmb + " MB.";
                        }

                    }
                }
                string fileQuery = "";
                if (count > 0)
                {
                    int historyid = Convert.ToInt32(ViewState["historyid"]);
                    int Hid = historyid + 1;
                    ObjPreAuthBAL = new PreAuthBAL();
                    DataTable dtFile = ObjPreAuthBAL.GetBrowserDataByRefNo(refNo);
                    if (dtFile.Rows.Count > 0)
                    {
                        if (dtFile.Rows.Count > 0)
                        {
                            DataRow filerow = dtFile.Rows[0];
                            string updateQuery = "Update browser set ";
                            string updateHistQuery = "Update HISTORYTABLE set ";
                            for (int i = 1; i <= 20; i++)
                            {
                                if ((filerow[i].ToString().Length < 3) && (fnArr[i - 1].ToString().Length > 3))
                                {
                                    fileQuery += dtFile.Columns[i].ColumnName + "='" + fnArr[i - 1].ToString() + "'," + dtFile.Columns[i + 20].ColumnName + "='" + fileremarks[i - 1].Text.Replace("'", "").Trim() + "',";
                                    //updateQuery += dtFile.Columns[i].ColumnName + "=?," + dtFile.Columns[i + 20].ColumnName + "=?,";
                                    //updateHistQuery += dtFile.Columns[i].ColumnName + "=?," + dtFile.Columns[i + 20].ColumnName + "=?,";
                                    updateQuery += dtFile.Columns[i].ColumnName + "=@vfiles" + i.ToString() + "," + dtFile.Columns[i + 20].ColumnName + "=@vremarks" + i.ToString() + ",";
                                    updateHistQuery += dtFile.Columns[i].ColumnName + "=@vfiles" + i.ToString() + "," + dtFile.Columns[i + 20].ColumnName + "=@vremarks" + i.ToString() + ",";
                                }
                            }
                            updateQuery = updateQuery.TrimEnd(',');
                            updateQuery += " where refNo =@refno ";

                            updateHistQuery = updateHistQuery.TrimEnd(',');
                            updateHistQuery += " where refNo =@refno and HISTORYID=@vHid";

                            fileQuery = fileQuery.TrimEnd(',');
                            string strhid = Convert.ToString(ViewState["historyid"]);
                            ObjPreAuthBAL.UpdatePreauthBrowserHistoryFiles(updateQuery, updateHistQuery, refNo, filerow, fnArr, strfileremarks, strhid);

                            ViewState["fileQuery"] = fileQuery;
                            ViewState["fileArray"] = fnArr;
                        }
                    }
                }

                //Added by Nithya on 28/3/2014 - upload video files
                BrowserBO objBrowserBO = new BrowserBO();
                objBrowserBO.FILE21 = FileVidArr[0] == null ? lblFileVideo1.Text : FileVidArr[0];
                objBrowserBO.FILE22 = FileVidArr[1] == null ? lblFileVideo2.Text : FileVidArr[1];
                objBrowserBO.FILE23 = FileVidArr[2] == null ? lblFileVideo3.Text : FileVidArr[2];
                objBrowserBO.FILE24 = FileVidArr[3] == null ? lblFileVideo4.Text : FileVidArr[3];
                objBrowserBO.FILE25 = FileVidArr[4] == null ? lblFileVideo5.Text : FileVidArr[4];
                objBrowserBO.REMARKS21 = txtVideoRemarks1.Value;
                objBrowserBO.REMARKS22 = txtVideoRemarks2.Value;
                objBrowserBO.REMARKS23 = txtVideoRemarks3.Value;
                objBrowserBO.REMARKS24 = txtVideoRemarks4.Value;
                objBrowserBO.REMARKS25 = txtVideoRemarks5.Value;
                objBrowserBO.REFNO = refNo;
                int intHid = Convert.ToInt32(ViewState["historyid"]) + 1;
                ObjPreAuthBAL.UpdateBrowserVideo(objBrowserBO, intHid);
                //END

                string tpacode = DdlProvider.SelectedValue;
                bool IntTPA = false;
                string[] tpaArray = (string[])ObjPreAuthBAL.GetPPNInt();
                for (int i = 0; i < tpaArray.Length; i++)
                {
                    if (tpacode == tpaArray[i])
                    {
                        IntTPA = true;
                        break;
                    }
                }
                if (IntTPA)
                {
                    string fir = "";
                    string drug = "";
                    if (rbDocCer.SelectedIndex >= 0)
                    {
                        fir = rbDocCer.SelectedItem.Text;
                    }
                    if (rbDrugsIntox.SelectedIndex >= 0)
                    {
                        drug = rbDrugsIntox.SelectedItem.Text;
                    }
                    string timediff = "";

                    //postPreAuth_ReRequest(requestDT, timediff, anypredis, fir, drug);

                }

                #region system validate
                int historyid1 = Convert.ToInt32(ViewState["historyid"]);
                int Hid1 = historyid1 + 1;
                string Hid2 = Convert.ToString(Hid1);
                string severity = "MEDIUM";
                string valRemarks = severity + ": " + "System to validated.";
                string isexist = "no";
                string cancelType = string.Empty;

                string preauth_status = "";
                string entitycode = Convert.ToString(Session["entitycode"]);
                string userid = Convert.ToString(Session["userid"]);
                if ((entitycode.Contains("CGHS")) || (entitycode.Contains("ECHS")))
                {
                    preauth_status = "ACKNOWLEDGED";
                }
                else
                {
                    preauth_status = "VALIDATED";
                }

                string refno = refNo;
                int chkrefno = ObjPreAuthBAL.checkrefvalid(refno, Hid2);
                string hospStatus = RadioButtonList1.SelectedItem.Text;
                if (chkrefno < 1)
                {
                    ObjPreAuthBAL.Preauth_SaveBy_Validator_RTA(refno, Hid2, userid, valRemarks, preauth_status, cancelType, isexist, hospStatus);
                }
                else
                {
                    isexist = "yes";
                    ObjPreAuthBAL.Preauth_SaveBy_Validator_RTA(refno, Hid2, userid, valRemarks, preauth_status, cancelType, isexist, hospStatus);
                }
                #endregion
            }
            catch (ThreadAbortException ex)
            {
            }
            catch (Exception ex)
            {
                message += " Files Cannot be Uploaded...";
                //Added by Karthick Hiding error log from user on 16/03/2016
                //MessageLBL.Text = Err_Text;
                appErr.Err_Log_Write("UpdateReRequest ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
            }
            finally
            {
                if (emailsend)
                {
                    Session["msg"] = message;
                    Response.Redirect("~/PPN/Hospital/UI/TaHospitalPreauthInbox.aspx");
                }
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (System.Exception ex)
        {
            //if (txn != null)
            //{
            //    txn.Rollback();
            //}
            MessageLBL.Text = "Request could not be submitted. Please check the Information Data.";
            //Added by Karthick Hiding error log from user on 16/03/2016
            //MessageLBL.Text = Err_Text;
            appErr.Err_Log_Write("UpdateReRequest() ->  " + decRefno + "-" + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
        finally
        {
            //if (emailsend)
            //{
            //    Session["msg"] = message;
            //    Response.Redirect("~/PPN/Hospital/UI/HospitalPreauthInbox.aspx");
            //}
            ObjPreAuthBAL = null;
            objPatientInfoDetailsBO = null;
            objPatientMedicalDetailBO = null;
            objHospitalDetailsBO = null;
            objTPADetailsBO = null;
            objPPNPatientAdditionalInfoBO = null;
            entityBAL = null;
        }
    }

    private void FillReRequestDetails(string vrefno)
    {
        ObjPreAuthBAL = new PreAuthBAL();
        DataTable MembDt = null;
        //TBRereqFiles.Visible = true;
        objHelperBAL = new HelperBAL();
        string entitycode = Convert.ToString(Session["entitycode"]);
        objTPAPackageBufferBAL = new TPAPackageBufferBAL();
        try
        {
            MembDt = new DataTable();
            MembDt = ObjPreAuthBAL.FillReRequestDetails(entitycode, vrefno);
            if (MembDt.Rows.Count > 0)
            {
                DataRow odr = MembDt.Rows[0];
                LBLRefId.Text = vrefno;
                txtpname.Value = Convert.ToString(odr["PR_NAME"]);
                txtpname.Disabled = true;
                txtEmpName.Value = Convert.ToString(odr["EMPLOYEENAME"]);
                txtcorporate.Text = Convert.ToString(odr["PR_CORP"]);
                string[] age = Convert.ToString(odr["PR_AGE"]).Split(' ');
                if (age.Length == 2)
                {
                    txtage.Value = age[0].Trim();
                    if (DDlage.Items.FindByText(age[1].Trim()) != null)
                    {
                        DDlage.Items.FindByText(age[1].Trim()).Selected = true;
                    }
                }
                string gender = Convert.ToString(odr["PR_SEX"]);
                if (ddlsex.Items.FindByText(gender) != null)
                {
                    ddlsex.Items.FindByText(gender).Selected = true;
                    if (gender.Equals("Male"))
                    {
                        TRMAT0.Visible = false;
                        TRMAT1.Visible = false;
                        TRMAT2.Visible = false;
                        TRMAT3.Visible = false;
                    }
                }

                //Added by Nithya on 19/11/2014 - enrolmentType
                if (!String.IsNullOrEmpty(odr["EnrolmentType"].ToString()))
                {
                    hidEnrolmentType.Value = odr["EnrolmentType"].ToString();
                    txtEnrolmentTypeDesc.Value = odr["EnrolementTypeDescDisp"].ToString();
                }
                else
                {
                    hidEnrolmentType.Value = "0";
                    txtEnrolmentTypeDesc.Value = "None";
                }

                //Added by Nithya on 27/12/2018 - pmjay flag
                if (!String.IsNullOrEmpty(odr["PmjayFlag"].ToString()))
                {
                    hidPmjayFlag.Value = odr["PmjayFlag"].ToString();
                    lblPmjayFlag.Text = odr["PmjayFlagDescDisp"].ToString();
                }
                else
                {
                    hidPmjayFlag.Value = "0";
                    lblPmjayFlag.Text = "NOT MAPPED";
                }
                if (odr["FirstPreAuthSubmit1"] != DBNull.Value)
                {
                    lblFirstSubmitTime.Text = odr["FirstPreAuthSubmit1"].ToString();
                }
                //Added by Nithya on 10/01/2018 - Aadhaar Seeding
                lblAadhaarSeeding.Text = odr["AADHAARSEEDING"].ToString() == "Y" ? "Yes" : "No";
                hidAadhaarSeeding.Value = odr["AadhaarSeeding"].ToString();
                // Lblpayerzone.Text = Convert.ToString(odr["TPAZONE"]);
                txttpaid.Value = Convert.ToString(odr["PR_TPAID"]);
                DdlRelation.Items.FindByValue("M").Selected = true;
                txtmobile.Value = Convert.ToString(odr["PR_MOBILE"]);
                txtcardtype.Text = Convert.ToString(odr["PR_POLTYPE"]);
                txtpolno.Value = Convert.ToString(odr["PR_POLNO"]);
                txtaddr.Value = Convert.ToString(odr["PR_ADD"]);
                txtmail.Value = Convert.ToString(odr["PR_MAILID"]);
                TXTIPNum.Value = Convert.ToString(odr["IP_OPNO"]);
                //txtpatientOrgin.Text = Convert.ToString(odr["ORGIN_RTA"]);
                //txtpatientOrgin.Text = odr["ORGIN_RTA"].ToString();
                txtpatientOrgin.Text = Convert.ToString(odr["ORGIN_RTA"]);

                string TPACodeY = odr["PR_TPA"].ToString();
                if (DdlProvider.Items.FindByValue(TPACodeY) != null)
                {
                    DdlProvider.Enabled = false;
                    DdlProvider.ClearSelection();
                    DdlProvider.Items.FindByValue(TPACodeY).Selected = true;
                }
                else if (DdlProvider.Items.FindByText(TPACodeY) != null)
                {
                    DdlProvider.Enabled = false;
                    DdlProvider.ClearSelection();
                    DdlProvider.Items.FindByText(TPACodeY).Selected = true;
                }
                fillZone();
                CustomizeLabelHeader(TPACodeY);
                CustomizeLabelText(TPACodeY);

                if (DDLtpaZone.Items.FindByValue(odr["TPAZONE"].ToString()) != null)
                {
                    //DDLtpaZone.Enabled = false;
                    DDLtpaZone.ClearSelection();
                    DDLtpaZone.Items.FindByValue(odr["TPAZONE"].ToString()).Selected = true;
                }
                ViewState["historyid"] = odr["HIST_TABLE_SIZE"].ToString().Trim();

                txtCardIssueDate.Value = Convert.ToString(odr["TOKEN_VAL1"]);
                txtEmpID.Value = Convert.ToString(odr["PR_CORPID"]);

                txtaddr.Value = odr["PR_ADD"].ToString();
                string relation = Convert.ToString(odr["RELATION"]);

                if (relation.Trim().Length > 2 & relation.Contains("|"))
                {
                    string r_code = Convert.ToString(relation.Split('|').GetValue(0));
                    if (DdlRelation.Items.FindByValue(r_code) != null)
                    {
                        DdlRelation.ClearSelection();
                        DdlRelation.Items.FindByValue(r_code).Selected = true;
                    }
                }

                if (DdlInsComp.Items.FindByValue(odr["PR_INSCOMP"].ToString()) != null)
                {
                    DdlInsComp.ClearSelection();
                    DdlInsComp.Items.FindByValue(odr["PR_INSCOMP"].ToString()).Selected = true;
                }
                TxtVillage.Text = Convert.ToString(odr["VILLAGE"]);

                TxtDistrict.Text = Convert.ToString(odr["DISTRICT"]);
                TxtState.Text = Convert.ToString(odr["state"]);
                CityTB.Text = odr["CITY"].ToString();
                CountryTB.Text = odr["COUNTRY"].ToString();
                PostalCodeTB.Text = odr["POSTCODE"].ToString();
                if (DdlFamilyCardType.Items.FindByText(Convert.ToString(odr["FAMILYCARDTYPE"])) != null)
                {
                    DdlFamilyCardType.Items.FindByText(Convert.ToString(odr["FAMILYCARDTYPE"])).Selected = true;
                }
                if (DdlFamilyType.Items.FindByText(Convert.ToString(odr["FAMILYTYPE"])) != null)
                {
                    DdlFamilyType.Items.FindByText(Convert.ToString(odr["FAMILYTYPE"])).Selected = true;
                }

                txtDateOfBirth.Value = odr["DATE_OF_BIRTH1"].ToString();
                //Referrer Details
                //Added By Nithya on 22-04-2014 : Health Camp
                PreauthDraftBAL objPreauthDraftBAL = new PreauthDraftBAL();
                DataTable HCdt = new DataTable();
                HCdt = objPreauthDraftBAL.FillDraftDetails(vrefno, entitycode);
                if (HCdt.Rows.Count > 0)
                {
                    DataRow drow = HCdt.Rows[0];
                    int attendeeID = 0;
                    if (drow["HCAttendeeId"].ToString().Length > 0)
                    {
                        attendeeID = Convert.ToInt32(drow["HCAttendeeId"].ToString());
                    }
                    if (attendeeID > 0)
                    {

                        if (!drow["REFERAL_TYPE"].ToString().Equals("Select Referrer Type"))
                            ddlReferrer.SelectedItem.Text = Convert.ToString(drow["REFERAL_TYPE"]);
                        txtreferaldate.Value = Convert.ToString(drow["DATE_OF_REFERAL1"]);
                        TxtReferalId.Text = Convert.ToString(drow["REFERAL_ID"]);

                        txtAttendeeName.Text = Convert.ToString(drow["ATTENDEENAME"]);
                        txtPatinetHCvillage.Text = Convert.ToString(drow["ATTENDEEVILAGE"]);
                        txtReferredHospital.Text = Convert.ToString(drow["ATTENDEEHOSP"]);
                        ddlReferrer.Enabled = false;
                        txtreferaldate.Disabled = true;
                        TxtReferalId.ReadOnly = true;
                        txtAttendeeName.ReadOnly = true;
                        txtPatinetHCvillage.ReadOnly = true;
                        txtReferredHospital.ReadOnly = true;
                    }
                    else
                    {

                        ddlReferrer.ClearSelection();
                        try
                        {
                            if (drow["REFERAL_TYPE"].ToString().Trim().Length > 0)
                                ddlReferrer.Items.FindByText(drow["REFERAL_TYPE"].ToString()).Selected = true;
                        }
                        catch (Exception Ex)
                        {
                            if (drow["REFERAL_TYPE"].ToString().Trim().Length > 0)
                            {
                                if (ddlReferrer.Items.FindByText(drow["REFERAL_TYPE"].ToString()) != null)
                                {
                                    ddlReferrer.Items.FindByText(drow["REFERAL_TYPE"].ToString()).Selected = true;
                                }
                                else
                                {
                                    ddlReferrer.SelectedItem.Text = Convert.ToString(drow["REFERAL_TYPE"]);
                                }
                            }
                        }
                        txtreferaldate.Value = Convert.ToString(drow["DATE_OF_REFERAL1"]);
                        TxtReferalId.Text = Convert.ToString(drow["REFERAL_ID"]);

                        txtAttendeeName.Text = drow["ATTENDEENAME"].ToString();
                        txtReferredHospital.Text = drow["ATTENDEEHOSP"].ToString();
                        txtPatinetHCvillage.Text = drow["ATTENDEEVILAGE"].ToString();
                    }
                    txtReferrerRemarks.Text = drow["REFERRER_REMARKS"].ToString();
                    //Added by Karthick Aadhar Card No on 19/01/2015
                    //txtAadharCardNo.Text = drow["AADHAR_CARD_NO"].ToString();
                    txtAadharCardNo.Enabled = false;
                    ViewState["AADHAR_CARD_NO"] = drow["AADHAR_CARD_NO"].ToString();
                }
                //End

                // Patient medical Information

                txtailment.Value = odr["ADAILMENT"].ToString();
                txtdofpail.Value = odr["DURADALIMENT"].ToString();
                txtehistory.Value = odr["EARHISOFAILMENT"].ToString();
                txtcfinding.Value = odr["RELAVENTCLINFIND"].ToString();

                string[] anypredis = odr["ANYPREDIS"].ToString().Split('-');

                if (anypredis.Length == 2)
                {
                    rbPredis.Items.FindByText(anypredis[0]).Selected = true;
                    TxtComplication.Text = anypredis[1];
                }
                else
                {
                    TxtComplication.Text = anypredis[0];
                }
                if (odr["TREATMENT_TYPE"].ToString().Contains("Surgical Management"))
                {
                    rbtnTreatementType.SelectedValue = "S";
                    txtExpectedDateSurgery.Disabled = false;
                }
                else
                {
                    rbtnTreatementType.SelectedValue = "M";
                    txtExpectedDateSurgery.Disabled = true;
                }
                txtpdiagnosis1.Text = odr["PDIAGNOSIS1"].ToString();
                txtpdiagnosis2.Text = odr["PDIAGNOSIS2"].ToString();
                TxtICD1.Text = odr["ICD1"].ToString();
                TxtICD2.Text = odr["ICD2"].ToString();

                txtinvest.Value = odr["INVESTIGATION"].ToString();
                txtintensive.Value = odr["INTENSIVECARE"].ToString();
                txtmedical.Value = odr["MEDICALMANGEMENT"].ToString();
                txtsmanage.Value = odr["SURGICALMANAGEMENT"].ToString();
                txtprothers.Value = odr["PROPOSEDOTHERS"].ToString();
                TxtCPT1.Text = odr["CPTCODE1"].ToString();
                TxtCPT2.Text = odr["CPTCODE2"].ToString();
                TxtCPT3.Text = odr["CPTCODE3"].ToString();
                TxtCPT4.Text = odr["CPTCODE4"].ToString();
                TxtCPT5.Text = odr["CPTCODE5"].ToString();

                txtBP.Text = odr["BP"].ToString();
                txtCVS.Text = odr["CSV"].ToString();
                txtPA.Text = odr["PA"].ToString();
                txtRS.Text = odr["RS"].ToString();
                Txtpulse.Text = odr["PULSE"].ToString();
                TxtCNS.Text = odr["CNS"].ToString();
                txtDateReportingNWH.Value = odr["DATE_REPORTING_NWH1"].ToString();
                if (odr["TREATMENT_TYPE"].Equals("Medical Management"))
                {
                    rbtnTreatementType.Items[0].Selected = true;
                }
                else
                {
                    rbtnTreatementType.Items[0].Selected = true;
                }
                txtTemperature.Text = odr["TEMPERATURE"].ToString();

                txtExpectedDateSurgery.Value = odr["EXPECTED_DATE_SURGERY1"].ToString();
                txtCounselingRemarks.Value = odr["COUNSELING_DOCTOR_REMARKS"].ToString();

                string[] temp = odr["HYPERTENSION"].ToString().Split('-');
                rbHT.ClearSelection();
                if (temp.Length == 2)
                {
                    if (rbHT.Items.FindByValue(temp[0]) != null)
                    {
                        rbHT.Items.FindByValue(temp[0]).Selected = true;
                    }
                    txtHT.Text = temp[1];
                }
                rbDiabetic.ClearSelection();
                temp = odr["DIABETICS"].ToString().Split('-');
                if (temp.Length == 2)
                {
                    if (rbDiabetic.Items.FindByValue(temp[0]) != null)
                    {
                        rbDiabetic.Items.FindByValue(temp[0]).Selected = true;
                    }
                    txtDiabetic.Text = temp[1];
                }

                rbHeart.ClearSelection();
                temp = odr["HEARTDISEASE"].ToString().Split('-');
                if (temp.Length == 2)
                {
                    if (rbHeart.Items.FindByValue(temp[0]) != null)
                    {
                        rbHeart.Items.FindByValue(temp[0]).Selected = true;
                    }
                    txtHeart.Text = temp[1];
                }
                rbAsthama.ClearSelection();
                temp = odr["ASTHMA"].ToString().Split('-');
                if (temp.Length == 2)
                {
                    if (rbAsthama.Items.FindByValue(temp[0]) != null)
                    {
                        rbAsthama.Items.FindByValue(temp[0]).Selected = true;
                    }
                    txtAsthama.Text = temp[1];
                }
                rbDiseases.ClearSelection();
                temp = odr["PREOTHERS"].ToString().Split('-');
                if (temp.Length == 2)
                {
                    if (rbDiseases.Items.FindByValue(temp[0]) != null)
                    {
                        rbDiseases.Items.FindByValue(temp[0]).Selected = true;
                    }
                    txtDiseases.Text = temp[1];

                }
                temp = odr["COPD"].ToString().Split('-');
                if (temp.Length == 2)
                {
                    rbCOPD.ClearSelection();
                    if (rbCOPD.Items.FindByValue(temp[0]) != null)
                    {
                        rbCOPD.Items.FindByValue(temp[0]).Selected = true;
                    }
                    txtcopd.Text = temp[1];
                }
                temp = odr["STD"].ToString().Split('-');
                if (temp.Length == 2)
                {
                    rbSTD.ClearSelection();
                    if (rbSTD.Items.FindByValue(temp[0]) != null)
                    {
                        rbSTD.Items.FindByValue(temp[0]).Selected = true;
                    }
                    txtstd.Text = temp[1];
                }

                temp = odr["ALCOHOL_DRUGS"].ToString().Split('-');
                if (temp.Length == 2)
                {
                    rbDrugsIntox.ClearSelection();
                    if (rbDrugsIntox.Items.FindByValue(temp[0]) != null)
                    {
                        rbDrugsIntox.Items.FindByValue(temp[0]).Selected = true;
                    }
                    txtAlcoholDrug.Text = temp[1];
                }

                char[] ch = new char[] { '-' };
                temp = odr["CANCER"].ToString().Split('-');
                RadCancer.ClearSelection();
                if (RadCancer.Items.FindByValue(temp[0].Trim()) != null)
                {
                    RadCancer.Items.FindByValue(temp[0].Trim()).Selected = true;
                }
                else
                {
                    RadCancer.Items.FindByValue("Not Mentioned").Selected = true;
                }
                if (temp.Length == 2)
                {
                    TxtCancer.Text = temp[1];
                }

                temp = odr["EPILEPSY"].ToString().Split('-');
                RadEpilepsy.ClearSelection();
                if (RadEpilepsy.Items.FindByValue(temp[0].Trim()) != null)
                {
                    RadEpilepsy.Items.FindByValue(temp[0].Trim()).Selected = true;
                }
                else
                {
                    RadEpilepsy.Items.FindByValue("Not Mentioned").Selected = true;
                }
                if (temp.Length == 2)
                {
                    TxtEpilepsy.Text = temp[1];
                }


                temp = odr["ARTHRITIS"].ToString().Split('-');
                RadArthritis.ClearSelection();
                if (RadArthritis.Items.FindByValue(temp[0].Trim()) != null)
                {
                    RadArthritis.Items.FindByValue(temp[0].Trim()).Selected = true;
                }
                else
                {
                    RadArthritis.Items.FindByValue("Not Mentioned").Selected = true;
                }
                if (temp.Length == 2)
                {
                    TxtArthritis.Text = temp[1];
                }
                temp = Convert.ToString(odr["SMOKING"]).Split('-');
                if (RdoSmoking.Items.FindByValue(temp[0].Trim()) != null)
                {
                    RdoSmoking.Items.FindByValue(temp[0].Trim()).Selected = true;
                }
                else
                {
                    RdoSmoking.Items.FindByValue("No").Selected = true;
                }
                if (temp.Length == 2)
                {
                    TxtSmoking.Text = temp[1];
                }

                if (RadCongDis.Items.FindByValue(Convert.ToString(odr["CONGENT_DISEASE"])) != null)
                {
                    RadCongDis.ClearSelection();
                    RadCongDis.Items.FindByValue(Convert.ToString(odr["CONGENT_DISEASE"])).Selected = true;
                }
                if (RadConsangMarriage.Items.FindByValue(Convert.ToString(odr["CONSANG_MARRIAGE"])) != null)
                {
                    RadConsangMarriage.ClearSelection();
                    RadConsangMarriage.Items.FindByValue(Convert.ToString(odr["CONSANG_MARRIAGE"])).Selected = true;
                }


                txtg.Value = odr["G"].ToString();
                txtp.Value = odr["P"].ToString();
                txtl.Value = odr["L"].ToString();
                txta.Value = odr["A"].ToString();
                txtlmp.Value = odr["LMP"].ToString();
                txtedd.Value = odr["EDD"].ToString();

                if (ddlexpected.Items.FindByText(odr["EXPECTED"].ToString()) != null)
                {
                    ddlexpected.Items.FindByText(odr["EXPECTED"].ToString()).Selected = true;
                }

                txtinjuri.Value = odr["CAUSEOFINJURY"].ToString();
                txtinjurydate.Text = odr["DATEOFINJURY"].ToString().Replace("12:00:00 AM", "");



                rbDocCer.ClearSelection();
                if (rbDocCer.Items.FindByValue(odr["FIR"].ToString()) != null)
                {
                    rbDocCer.Items.FindByValue(odr["FIR"].ToString()).Selected = true;
                }

                string admdate = odr["ADATE"].ToString().Trim();
                string[] adate = admdate.Split(' ');
                txtFromDate.Value = adate[0];
                if (adate.Length > 2)
                {
                    if (ddlampm.Items.FindByText(adate[2]) != null)
                    {
                        ddlampm.Items.FindByText(adate[2]).Selected = true;
                    }
                    string[] time = adate[1].Split(':');
                    if (ddlhour.Items.FindByText(time[0]) != null)
                    {
                        ddlhour.Items.FindByText(time[0]).Selected = true;
                    }
                    TxtMin.Text = time[1];
                }

                txtToDate.Value = odr["ddate"].ToString();
                txtFollowUpDate.Value = odr["followupdate"].ToString();
                txtdurstay.Value = odr["durstay"].ToString();
                txtICUStay.Value = odr["DURATION_STAY_ICU"].ToString();
                txtRoomStay.Value = odr["DURATION_STAY_ROOM"].ToString();


                string[] roomtype = odr["ROOMTYPE"].ToString().Split('|');

                if (roomtype.Length == 3)
                {
                    TxtRoomType.Value = roomtype[0];
                    TxtRoomNo.Text = roomtype[1];
                    TxtBedNo.Text = roomtype[2];
                }
                else
                {
                    TxtRoomType.Value = roomtype[0];
                }

                txtmedicine.Value = odr["medicine"].ToString();
                txtexpen.Value = odr["serexpencies"].ToString();
                TxtDocName.Text = odr["treatdoctor"].ToString();
                //Added By Nithya on 11/04/2017 - Treating Doctor Designation
                if (ddlDocDesign.Items.FindByText(odr["TREATDOCTOR_DESIGN"].ToString()) != null)
                {
                    ddlDocDesign.ClearSelection();
                    ddlDocDesign.Items.FindByText(odr["TREATDOCTOR_DESIGN"].ToString()).Selected = true;
                }
                txtdphone.Value = odr["docphnno"].ToString();

                TxtDocName2.Text = odr["TREATDOCTOR2"].ToString();
                if (ddlDocDesign2.Items.FindByText(odr["TREATDOCTOR_DESIGN2"].ToString()) != null)
                {
                    ddlDocDesign2.ClearSelection();
                    ddlDocDesign2.Items.FindByText(odr["TREATDOCTOR_DESIGN2"].ToString()).Selected = true;
                }
                txtregno2.Value = odr["DOCREGNO2"].ToString();
                txtdphone2.Value = odr["DOCPHNNO2"].ToString();

                TxtDocName3.Text = odr["TREATDOCTOR3"].ToString();
                if (ddlDocDesign3.Items.FindByText(odr["TREATDOCTOR_DESIGN3"].ToString()) != null)
                {
                    ddlDocDesign3.ClearSelection();
                    ddlDocDesign3.Items.FindByText(odr["TREATDOCTOR_DESIGN3"].ToString()).Selected = true;
                }
                txtregno3.Value = odr["DOCREGNO3"].ToString();
                txtdphone3.Value = odr["DOCPHNNO3"].ToString();

                txtdfee.Value = odr["docfees"].ToString();
                txticharge.Value = odr["invcharges"].ToString();
                txttcost.Value = odr["treatmentcost"].ToString();
                Txttcostwords.Text = odr["TCInwords"].ToString();
                HidCostWords.Value = odr["TCInwords"].ToString();
                txtrrent.Value = odr["ROOMRENT"].ToString();
                txtothers.Value = odr["othershosp"].ToString();
                txtcasheet.Value = odr["CASESHEET"].ToString();
                hidtcost.Value = odr["TREATMENTCOST"].ToString();
                txtTotalAppAmt.Value = odr["TOTALAPPAMOUNT"].ToString(); //Added by Nithya on 27/10/2014 - Procedure Capping
                ViewState["Treatcost"] = odr["TREATMENTCOST"].ToString();
                ViewState["Totalappamnt"] = odr["TOTALAPPAMOUNT"].ToString();

                Txtdutydoctor.Value = odr["DUTYDOC_CHARGES"].ToString();
                Txtnursingcharges.Value = odr["NURSE_CHARGES"].ToString();
                txticucharge.Value = odr["ICU_CHARGES"].ToString();
                TxtSurgeonCharges.Value = odr["SURGEON_CHARGES"].ToString();
                TxtAsstSurgeon.Value = odr["ASSTSURGEON_CHARGES"].ToString();

                TxtAnesthesia.Value = odr["ANESTHESIA_CHARGES"].ToString();

                TxtImplantCharge.Value = odr["IMPLANT_CHARGES"].ToString();
                TxtConsumables.Value = odr["CONSUMABLES_CHARGES"].ToString();
                TxtDiet.Text = odr["DIET_CHARGES"].ToString();
                TxtBedsidecharges.Value = odr["BEDSIDE_CHARGES"].ToString();

                string[] tpoanesthesia = odr["TYPEOFANESTHESIA"].ToString().Split('|');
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

                string[] preillnessdueto = odr["PRESENTILLNESSDUETO"].ToString().Split('|');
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
                txtregno.Value = odr["PATIENTID"].ToString();
                //Histid = Convert.ToString(ViewState["historyid"]);

                if ((odr["PACKAGE_PRO"].ToString().Length > 3) && (odr["PACKAGE_RATE"].ToString().Length > 1))
                {
                    TxtPackage.Text = odr["PACKAGE_PRO"].ToString();

                    DdlPackageRate.Items.Insert(0, "Select");
                    DdlPackageRate.Items[0].Value = "Select";

                    DdlPackageRate.Items.Insert(1, odr["PACKAGE_RATE"].ToString());
                    DdlPackageRate.Items[1].Value = odr["PACKAGE_RATE"].ToString();
                    DdlPackageRate.Items[1].Selected = true;

                    TxtHidRebind.Value = odr["PACKAGE_RATE"].ToString();
                    TxtSelrate.Value = odr["PACKAGE_RATE"].ToString();
                    string noofstayhdn1 = odr["PACKAGE_PRO_NOOFSTAY_COUNT"].ToString();//objdal.Getnoofstay(TxtPackage.Text.Trim());
                    string[] noofstayhdny = noofstayhdn1.Split('|');
                    txtPackage_Count.DataSource = noofstayhdny;
                    txtPackage_Count.DataBind();
                    if (txtPackage_Count.Items.FindByValue(odr["PACKAGE_PRO_NOOFSTAY"].ToString()) != null)
                    {
                        txtPackage_Count.Items.FindByValue(odr["PACKAGE_PRO_NOOFSTAY"].ToString()).Selected = true;
                        txtHidstay.Value = odr["PACKAGE_PRO_NOOFSTAY"].ToString();
                    }

                    lblPackage_SubTotal.Text = odr["PACKAGE_PRO_SUB_TOTAL"].ToString();
                    hidPackage_NoofStay.Value = odr["PACKAGE_PRO_NOOFSTAY_FLAG"].ToString();
                    hidPackage_NoofStay_Count.Value = odr["PACKAGE_PRO_NOOFSTAY_COUNT"].ToString();



                    if (odr["PACKAGE_PRO_NOOFSTAY_FLAG"].ToString().ToLower() == "yes")
                    {
                        //txtPackage_Count.Attributes.Remove("disabled");
                        txtPackage_Count.Enabled = true;
                    }
                    else
                    {
                        //txtPackage_Count.Attributes.Add("disabled", "true");
                        txtPackage_Count.Enabled = false;
                    }

                    hidpack1.Value = objTPAPackageBufferBAL.isPackageRequiredCommiteApproval(entitycode, TxtPackage.Text);
                }

                if ((odr["PACKAGE_PROC2"].ToString().Length > 3) && (odr["PACKAGE_PROC2"].ToString().Length > 1))
                {
                    TxtPackage1.Text = odr["PACKAGE_PROC2"].ToString();
                    DdlPackageRat1.Items.Insert(0, "Select");
                    DdlPackageRat1.Items[0].Value = "Select";
                    DdlPackageRat1.Items.Insert(1, odr["PACKAGE_RATE2"].ToString());
                    DdlPackageRat1.Items[1].Value = odr["PACKAGE_RATE2"].ToString();
                    DdlPackageRat1.Items[1].Selected = true;
                    TxtHidRebind1.Value = odr["PACKAGE_RATE2"].ToString();
                    TxtSelrate1.Value = odr["PACKAGE_RATE2"].ToString();
                    hidpack2.Value = objTPAPackageBufferBAL.isPackageRequiredCommiteApproval(entitycode, TxtPackage1.Text);
                    //kundan    
                    string noofstayhdn2 = odr["PACKAGE_PROC2_NOOFSTAY_COUNT"].ToString();//objdal.Getnoofstay(TxtPackage1.Text.Trim());
                    string[] noofstayhdn = noofstayhdn2.Split('|');
                    txtPackage1_Count.DataSource = noofstayhdn;
                    txtPackage1_Count.DataBind();
                    if (txtPackage1_Count.Items.FindByValue(odr["PACKAGE_PROC2_NOOFSTAY"].ToString()) != null)
                    {
                        txtPackage1_Count.Items.FindByValue(odr["PACKAGE_PROC2_NOOFSTAY"].ToString()).Selected = true;
                        txtHidstay1.Value = odr["PACKAGE_PROC2_NOOFSTAY"].ToString();
                    }

                    lblPackage1_SubTotal.Text = odr["PACKAGE_PROC2_SUB_TOTAL"].ToString();
                    hidPackage1_NoofStay.Value = odr["PACKAGE_PROC2_NOOFSTAY_FLAG"].ToString();
                    hidPackage1_NoofStay_Count.Value = odr["PACKAGE_PROC2_NOOFSTAY_COUNT"].ToString();
                    if (odr["PACKAGE_PROC2_NOOFSTAY_FLAG"].ToString().ToLower() == "yes")
                    {
                        txtPackage1_Count.Enabled = true;
                    }
                    else
                    {
                        txtPackage1_Count.Enabled = false;
                    }
                }
                if ((odr["PACKAGE_PROC3"].ToString().Length > 3) && (odr["PACKAGE_RATE3"].ToString().Length > 1))
                {
                    TxtPackage2.Text = odr["PACKAGE_PROC3"].ToString();
                    DdlPackageRat2.Items.Insert(0, "Select");
                    DdlPackageRat2.Items[0].Value = "Select";
                    DdlPackageRat2.Items.Insert(1, odr["PACKAGE_RATE3"].ToString());
                    DdlPackageRat2.Items[1].Value = odr["PACKAGE_RATE3"].ToString();
                    DdlPackageRat2.Items[1].Selected = true;
                    TxtHidRebind2.Value = odr["PACKAGE_RATE3"].ToString();
                    TxtSelrate2.Value = odr["PACKAGE_RATE3"].ToString();
                    hidpack3.Value = objTPAPackageBufferBAL.isPackageRequiredCommiteApproval(entitycode, TxtPackage2.Text);
                    string noofstayhdn3 = odr["PACKAGE_PROC3_NOOFSTAY_COUNT"].ToString(); //objdal.Getnoofstay(TxtPackage2.Text.Trim());
                    string[] noofstayhdn = noofstayhdn3.Split('|');
                    txtPackage2_Count.DataSource = noofstayhdn;
                    txtPackage2_Count.DataBind();
                    if (txtPackage2_Count.Items.FindByValue(odr["PACKAGE_PROC3_NOOFSTAY"].ToString()) != null)
                    {
                        txtPackage2_Count.Items.FindByValue(odr["PACKAGE_PROC3_NOOFSTAY"].ToString()).Selected = true;
                        txtHidstay2.Value = odr["PACKAGE_PROC3_NOOFSTAY"].ToString();
                    }

                    lblPackage2_SubTotal.Text = odr["PACKAGE_PROC3_SUB_TOTAL"].ToString();
                    hidPackage2_NoofStay.Value = odr["PACKAGE_PROC3_NOOFSTAY_FLAG"].ToString();
                    hidPackage2_NoofStay_Count.Value = odr["PACKAGE_PROC3_NOOFSTAY_COUNT"].ToString();
                    if (odr["PACKAGE_PROC3_NOOFSTAY_FLAG"].ToString().ToLower() == "yes")
                    {
                        txtPackage2_Count.Enabled = true;
                    }
                    else
                    {
                        txtPackage2_Count.Enabled = false;
                    }

                }
                if ((odr["PACKAGE_PROC4"].ToString().Length > 3) && (odr["PACKAGE_RATE4"].ToString().Length > 1))
                {
                    TxtPackage3.Text = odr["PACKAGE_PROC4"].ToString();
                    DdlPackageRat3.Items.Insert(0, "Select");
                    DdlPackageRat3.Items[0].Value = "Select";
                    DdlPackageRat3.Items.Insert(1, odr["PACKAGE_RATE4"].ToString());
                    DdlPackageRat3.Items[1].Value = odr["PACKAGE_RATE4"].ToString();
                    DdlPackageRat3.Items[1].Selected = true;
                    TxtHidRebind3.Value = odr["PACKAGE_RATE4"].ToString();
                    TxtSelrate3.Value = odr["PACKAGE_RATE4"].ToString();
                    hidpack4.Value = objTPAPackageBufferBAL.isPackageRequiredCommiteApproval(entitycode, TxtPackage3.Text);
                    string noofstayhdn4 = odr["PACKAGE_PROC4_NOOFSTAY_COUNT"].ToString(); //objdal.Getnoofstay(TxtPackage3.Text.Trim());
                    string[] noofstayhdn = noofstayhdn4.Split('|');
                    txtPackage3_Count.DataSource = noofstayhdn;
                    txtPackage3_Count.DataBind();
                    if (txtPackage3_Count.Items.FindByValue(odr["PACKAGE_PROC4_NOOFSTAY"].ToString()) != null)
                    {
                        txtPackage3_Count.Items.FindByValue(odr["PACKAGE_PROC4_NOOFSTAY"].ToString()).Selected = true;
                        txtHidstay3.Value = odr["PACKAGE_PROC4_NOOFSTAY"].ToString();
                    }

                    lblPackage3_SubTotal.Text = odr["PACKAGE_PROC4_SUB_TOTAL"].ToString();
                    hidPackage3_NoofStay.Value = odr["PACKAGE_PROC4_NOOFSTAY_FLAG"].ToString();
                    hidPackage3_NoofStay_Count.Value = odr["PACKAGE_PROC4_NOOFSTAY_COUNT"].ToString();
                    if (odr["PACKAGE_PROC4_NOOFSTAY_FLAG"].ToString().ToLower() == "yes")
                    {
                        txtPackage3_Count.Enabled = true;
                    }
                    else
                    {
                        txtPackage3_Count.Enabled = false;
                    }
                }
                if ((odr["PACKAGE_PROC5"].ToString().Length > 3) && (odr["PACKAGE_RATE5"].ToString().Length > 1))
                {
                    TxtPackage4.Text = odr["PACKAGE_PROC5"].ToString();
                    DdlPackageRat4.Items.Insert(0, "Select");
                    DdlPackageRat4.Items[0].Value = "Select";
                    DdlPackageRat4.Items.Insert(1, odr["PACKAGE_RATE5"].ToString());
                    DdlPackageRat4.Items[1].Value = odr["PACKAGE_RATE5"].ToString();
                    DdlPackageRat4.Items[1].Selected = true;
                    TxtHidRebind4.Value = odr["PACKAGE_RATE5"].ToString();
                    TxtSelrate4.Value = odr["PACKAGE_RATE5"].ToString();
                    hidpack5.Value = objTPAPackageBufferBAL.isPackageRequiredCommiteApproval(entitycode, TxtPackage4.Text);
                    string noofstayhdn5 = odr["PACKAGE_PROC5_NOOFSTAY_COUNT"].ToString();//objdal.Getnoofstay(TxtPackage4.Text.Trim());
                    string[] noofstayhdn = noofstayhdn5.Split('|');
                    txtPackage4_Count.DataSource = noofstayhdn;
                    txtPackage4_Count.DataBind();
                    if (txtPackage4_Count.Items.FindByValue(odr["PACKAGE_PROC5_NOOFSTAY"].ToString()) != null)
                    {
                        txtPackage4_Count.Items.FindByValue(odr["PACKAGE_PROC5_NOOFSTAY"].ToString()).Selected = true;
                        txtHidstay4.Value = odr["PACKAGE_PROC5_NOOFSTAY"].ToString();
                    }

                    lblPackage4_SubTotal.Text = odr["PACKAGE_PROC5_SUB_TOTAL"].ToString();
                    hidPackage4_NoofStay.Value = odr["PACKAGE_PROC5_NOOFSTAY_FLAG"].ToString();
                    hidPackage4_NoofStay_Count.Value = odr["PACKAGE_PROC5_NOOFSTAY_COUNT"].ToString();
                    if (odr["PACKAGE_PROC5_NOOFSTAY_FLAG"].ToString().ToLower() == "yes")
                    {
                        txtPackage4_Count.Enabled = true;
                    }
                    else
                    {
                        txtPackage4_Count.Enabled = false;
                    }
                }
                if ((odr["PACKAGE_PROC6"].ToString().Length > 3) && (odr["PACKAGE_PROC6"].ToString().Length > 1))
                {
                    TxtPackage5.Text = odr["PACKAGE_PROC6"].ToString();
                    DdlPackageRat5.Items.Insert(0, "Select");
                    DdlPackageRat5.Items[0].Value = "Select";
                    DdlPackageRat5.Items.Insert(1, odr["PACKAGE_RATE6"].ToString());
                    DdlPackageRat5.Items[1].Value = odr["PACKAGE_RATE6"].ToString();
                    DdlPackageRat5.Items[1].Selected = true;
                    TxtHidRebind5.Value = odr["PACKAGE_RATE6"].ToString();
                    TxtSelrate5.Value = odr["PACKAGE_RATE6"].ToString();
                    hidpack6.Value = objTPAPackageBufferBAL.isPackageRequiredCommiteApproval(entitycode, TxtPackage5.Text);
                    //kundan    
                    string noofstayhdn6 = odr["PACKAGE_PROC6_NOOFSTAY_COUNT"].ToString();//objdal.Getnoofstay(TxtPackage1.Text.Trim());
                    string[] noofstayhdn = noofstayhdn6.Split('|');
                    txtPackage5_Count.DataSource = noofstayhdn;
                    txtPackage5_Count.DataBind();
                    if (txtPackage5_Count.Items.FindByValue(odr["PACKAGE_PROC6_NOOFSTAY"].ToString()) != null)
                    {
                        txtPackage5_Count.Items.FindByValue(odr["PACKAGE_PROC6_NOOFSTAY"].ToString()).Selected = true;
                        txtHidstay5.Value = odr["PACKAGE_PROC6_NOOFSTAY"].ToString();
                    }

                    lblPackage5_SubTotal.Text = odr["PACKAGE_PROC6_SUB_TOTAL"].ToString();
                    hidPackage5_NoofStay.Value = odr["PACKAGE_PROC6_NOOFSTAY_FLAG"].ToString();
                    hidPackage5_NoofStay_Count.Value = odr["PACKAGE_PROC6_NOOFSTAY_COUNT"].ToString();
                    if (odr["PACKAGE_PROC6_NOOFSTAY_FLAG"].ToString().ToLower() == "yes")
                    {
                        txtPackage5_Count.Enabled = true;
                    }
                    else
                    {
                        txtPackage5_Count.Enabled = false;
                    }
                }
                if ((odr["PACKAGE_PROC7"].ToString().Length > 3) && (odr["PACKAGE_PROC7"].ToString().Length > 1))
                {
                    TxtPackage6.Text = odr["PACKAGE_PROC7"].ToString();
                    DdlPackageRat6.Items.Insert(0, "Select");
                    DdlPackageRat6.Items[0].Value = "Select";
                    DdlPackageRat6.Items.Insert(1, odr["PACKAGE_RATE7"].ToString());
                    DdlPackageRat6.Items[1].Value = odr["PACKAGE_RATE7"].ToString();
                    DdlPackageRat6.Items[1].Selected = true;
                    TxtHidRebind6.Value = odr["PACKAGE_RATE7"].ToString();
                    TxtSelrate6.Value = odr["PACKAGE_RATE7"].ToString();
                    hidpack7.Value = objTPAPackageBufferBAL.isPackageRequiredCommiteApproval(entitycode, TxtPackage6.Text);
                    //kundan    
                    string noofstayhdn7 = odr["PACKAGE_PROC7_NOOFSTAY_COUNT"].ToString();//objdal.Getnoofstay(TxtPackage1.Text.Trim());
                    string[] noofstayhdn = noofstayhdn7.Split('|');
                    txtPackage6_Count.DataSource = noofstayhdn;
                    txtPackage6_Count.DataBind();
                    if (txtPackage6_Count.Items.FindByValue(odr["PACKAGE_PROC7_NOOFSTAY"].ToString()) != null)
                    {
                        txtPackage6_Count.Items.FindByValue(odr["PACKAGE_PROC7_NOOFSTAY"].ToString()).Selected = true;
                        txtHidstay6.Value = odr["PACKAGE_PROC7_NOOFSTAY"].ToString();
                    }

                    lblPackage6_SubTotal.Text = odr["PACKAGE_PROC7_SUB_TOTAL"].ToString();
                    hidPackage6_NoofStay.Value = odr["PACKAGE_PROC7_NOOFSTAY_FLAG"].ToString();
                    hidPackage6_NoofStay_Count.Value = odr["PACKAGE_PROC7_NOOFSTAY_COUNT"].ToString();
                    if (odr["PACKAGE_PROC7_NOOFSTAY_FLAG"].ToString().ToLower() == "yes")
                    {
                        txtPackage6_Count.Enabled = true;
                    }
                    else
                    {
                        txtPackage6_Count.Enabled = false;
                    }
                }
                if ((odr["PACKAGE_PROC8"].ToString().Length > 3) && (odr["PACKAGE_PROC8"].ToString().Length > 1))
                {
                    TxtPackage7.Text = odr["PACKAGE_PROC8"].ToString();
                    DdlPackageRat7.Items.Insert(0, "Select");
                    DdlPackageRat7.Items[0].Value = "Select";
                    DdlPackageRat7.Items.Insert(1, odr["PACKAGE_RATE8"].ToString());
                    DdlPackageRat7.Items[1].Value = odr["PACKAGE_RATE8"].ToString();
                    DdlPackageRat7.Items[1].Selected = true;
                    TxtHidRebind7.Value = odr["PACKAGE_RATE8"].ToString();
                    TxtSelrate7.Value = odr["PACKAGE_RATE8"].ToString();
                    hidpack8.Value = objTPAPackageBufferBAL.isPackageRequiredCommiteApproval(entitycode, TxtPackage7.Text);
                    //kundan    
                    string noofstayhdn8 = odr["PACKAGE_PROC8_NOOFSTAY_COUNT"].ToString();//objdal.Getnoofstay(TxtPackage1.Text.Trim());
                    string[] noofstayhdn = noofstayhdn8.Split('|');
                    txtPackage7_Count.DataSource = noofstayhdn;
                    txtPackage7_Count.DataBind();
                    if (txtPackage7_Count.Items.FindByValue(odr["PACKAGE_PROC8_NOOFSTAY"].ToString()) != null)
                    {
                        txtPackage7_Count.Items.FindByValue(odr["PACKAGE_PROC8_NOOFSTAY"].ToString()).Selected = true;
                        txtHidstay7.Value = odr["PACKAGE_PROC8_NOOFSTAY"].ToString();
                    }

                    lblPackage7_SubTotal.Text = odr["PACKAGE_PROC8_SUB_TOTAL"].ToString();
                    hidPackage7_NoofStay.Value = odr["PACKAGE_PROC8_NOOFSTAY_FLAG"].ToString();
                    hidPackage7_NoofStay_Count.Value = odr["PACKAGE_PROC8_NOOFSTAY_COUNT"].ToString();
                    if (odr["PACKAGE_PROC8_NOOFSTAY_FLAG"].ToString().ToLower() == "yes")
                    {
                        txtPackage7_Count.Enabled = true;
                    }
                    else
                    {
                        txtPackage7_Count.Enabled = false;
                    }
                }
                if ((odr["PACKAGE_PROC9"].ToString().Length > 3) && (odr["PACKAGE_PROC9"].ToString().Length > 1))
                {
                    TxtPackage8.Text = odr["PACKAGE_PROC9"].ToString();
                    DdlPackageRat8.Items.Insert(0, "Select");
                    DdlPackageRat8.Items[0].Value = "Select";
                    DdlPackageRat8.Items.Insert(1, odr["PACKAGE_RATE9"].ToString());
                    DdlPackageRat8.Items[1].Value = odr["PACKAGE_RATE9"].ToString();
                    DdlPackageRat8.Items[1].Selected = true;
                    TxtHidRebind8.Value = odr["PACKAGE_RATE9"].ToString();
                    TxtSelrate8.Value = odr["PACKAGE_RATE9"].ToString();
                    hidpack9.Value = objTPAPackageBufferBAL.isPackageRequiredCommiteApproval(entitycode, TxtPackage8.Text);
                    //kundan    
                    string noofstayhdn9 = odr["PACKAGE_PROC9_NOOFSTAY_COUNT"].ToString();//objdal.Getnoofstay(TxtPackage1.Text.Trim());
                    string[] noofstayhdn = noofstayhdn9.Split('|');
                    txtPackage8_Count.DataSource = noofstayhdn;
                    txtPackage8_Count.DataBind();
                    if (txtPackage8_Count.Items.FindByValue(odr["PACKAGE_PROC9_NOOFSTAY"].ToString()) != null)
                    {
                        txtPackage8_Count.Items.FindByValue(odr["PACKAGE_PROC9_NOOFSTAY"].ToString()).Selected = true;
                        txtHidstay8.Value = odr["PACKAGE_PROC9_NOOFSTAY"].ToString();
                    }

                    lblPackage8_SubTotal.Text = odr["PACKAGE_PROC9_SUB_TOTAL"].ToString();
                    hidPackage8_NoofStay.Value = odr["PACKAGE_PROC9_NOOFSTAY_FLAG"].ToString();
                    hidPackage8_NoofStay_Count.Value = odr["PACKAGE_PROC9_NOOFSTAY_COUNT"].ToString();
                    if (odr["PACKAGE_PROC9_NOOFSTAY_FLAG"].ToString().ToLower() == "yes")
                    {
                        txtPackage8_Count.Enabled = true;
                    }
                    else
                    {
                        txtPackage8_Count.Enabled = false;
                    }
                }

                if ((odr["PACKAGE_PROC10"].ToString().Length > 3) && (odr["PACKAGE_PROC10"].ToString().Length > 1))
                {
                    TxtPackage9.Text = odr["PACKAGE_PROC10"].ToString();
                    DdlPackageRat9.Items.Insert(0, "Select");
                    DdlPackageRat9.Items[0].Value = "Select";
                    DdlPackageRat9.Items.Insert(1, odr["PACKAGE_RATE10"].ToString());
                    DdlPackageRat9.Items[1].Value = odr["PACKAGE_RATE10"].ToString();
                    DdlPackageRat9.Items[1].Selected = true;
                    TxtHidRebind9.Value = odr["PACKAGE_RATE10"].ToString();
                    TxtSelrate9.Value = odr["PACKAGE_RATE10"].ToString();
                    hidpack10.Value = objTPAPackageBufferBAL.isPackageRequiredCommiteApproval(entitycode, TxtPackage9.Text);
                    //kundan    
                    string noofstayhdn10 = odr["PACKAGE_PROC10_NOOFSTAY_COUNT"].ToString();//objdal.Getnoofstay(TxtPackage1.Text.Trim());
                    string[] noofstayhdn = noofstayhdn10.Split('|');
                    txtPackage9_Count.DataSource = noofstayhdn;
                    txtPackage9_Count.DataBind();
                    if (txtPackage9_Count.Items.FindByValue(odr["PACKAGE_PROC10_NOOFSTAY"].ToString()) != null)
                    {
                        txtPackage9_Count.Items.FindByValue(odr["PACKAGE_PROC10_NOOFSTAY"].ToString()).Selected = true;
                        txtHidstay9.Value = odr["PACKAGE_PROC10_NOOFSTAY"].ToString();
                    }

                    lblPackage9_SubTotal.Text = odr["PACKAGE_PROC10_SUB_TOTAL"].ToString();
                    hidPackage9_NoofStay.Value = odr["PACKAGE_PROC10_NOOFSTAY_FLAG"].ToString();
                    hidPackage9_NoofStay_Count.Value = odr["PACKAGE_PROC10_NOOFSTAY_COUNT"].ToString();
                    if (odr["PACKAGE_PROC10_NOOFSTAY_FLAG"].ToString().ToLower() == "yes")
                    {
                        txtPackage9_Count.Enabled = true;
                    }
                    else
                    {
                        txtPackage9_Count.Enabled = false;
                    }
                }

                if ((odr["PACKAGE_PROC11"].ToString().Length > 3) && (odr["PACKAGE_PROC11"].ToString().Length > 1))
                {
                    TxtPackage10.Text = odr["PACKAGE_PROC11"].ToString();
                    DdlPackageRat10.Items.Insert(0, "Select");
                    DdlPackageRat10.Items[0].Value = "Select";
                    DdlPackageRat10.Items.Insert(1, odr["PACKAGE_RATE11"].ToString());
                    DdlPackageRat10.Items[1].Value = odr["PACKAGE_RATE11"].ToString();
                    DdlPackageRat10.Items[1].Selected = true;
                    TxtHidRebind10.Value = odr["PACKAGE_RATE11"].ToString();
                    TxtSelrate10.Value = odr["PACKAGE_RATE11"].ToString();
                    hidpack11.Value = objTPAPackageBufferBAL.isPackageRequiredCommiteApproval(entitycode, TxtPackage10.Text);
                    //kundan    
                    string noofstayhdn11 = odr["PACKAGE_PROC11_NOOFSTAY_COUNT"].ToString();//objdal.Getnoofstay(TxtPackage1.Text.Trim());
                    string[] noofstayhdn = noofstayhdn11.Split('|');
                    txtPackage10_Count.DataSource = noofstayhdn;
                    txtPackage10_Count.DataBind();
                    if (txtPackage10_Count.Items.FindByValue(odr["PACKAGE_PROC11_NOOFSTAY"].ToString()) != null)
                    {
                        txtPackage10_Count.Items.FindByValue(odr["PACKAGE_PROC11_NOOFSTAY"].ToString()).Selected = true;
                        txtHidstay10.Value = odr["PACKAGE_PROC11_NOOFSTAY"].ToString();
                    }

                    lblPackage10_SubTotal.Text = odr["PACKAGE_PROC11_SUB_TOTAL"].ToString();
                    hidPackage10_NoofStay.Value = odr["PACKAGE_PROC11_NOOFSTAY_FLAG"].ToString();
                    hidPackage10_NoofStay_Count.Value = odr["PACKAGE_PROC11_NOOFSTAY_COUNT"].ToString();
                    if (odr["PACKAGE_PROC11_NOOFSTAY_FLAG"].ToString().ToLower() == "yes")
                    {
                        txtPackage10_Count.Enabled = true;
                    }
                    else
                    {
                        txtPackage10_Count.Enabled = false;
                    }
                }
                if ((odr["PACKAGE_PROC12"].ToString().Length > 3) && (odr["PACKAGE_PROC12"].ToString().Length > 1))
                {
                    TxtPackage11.Text = odr["PACKAGE_PROC12"].ToString();
                    DdlPackageRat11.Items.Insert(0, "Select");
                    DdlPackageRat11.Items[0].Value = "Select";
                    DdlPackageRat11.Items.Insert(1, odr["PACKAGE_RATE12"].ToString());
                    DdlPackageRat11.Items[1].Value = odr["PACKAGE_RATE12"].ToString();
                    DdlPackageRat11.Items[1].Selected = true;
                    TxtHidRebind11.Value = odr["PACKAGE_RATE12"].ToString();
                    TxtSelrate11.Value = odr["PACKAGE_RATE12"].ToString();
                    hidpack12.Value = objTPAPackageBufferBAL.isPackageRequiredCommiteApproval(entitycode, TxtPackage11.Text);
                    //kundan    
                    string noofstayhdn12 = odr["PACKAGE_PROC12_NOOFSTAY_COUNT"].ToString();//objdal.Getnoofstay(TxtPackage1.Text.Trim());
                    string[] noofstayhdn = noofstayhdn12.Split('|');
                    txtPackage11_Count.DataSource = noofstayhdn;
                    txtPackage11_Count.DataBind();
                    if (txtPackage11_Count.Items.FindByValue(odr["PACKAGE_PROC12_NOOFSTAY"].ToString()) != null)
                    {
                        txtPackage11_Count.Items.FindByValue(odr["PACKAGE_PROC12_NOOFSTAY"].ToString()).Selected = true;
                        txtHidstay11.Value = odr["PACKAGE_PROC12_NOOFSTAY"].ToString();
                    }

                    lblPackage11_SubTotal.Text = odr["PACKAGE_PROC12_SUB_TOTAL"].ToString();
                    hidPackage11_NoofStay.Value = odr["PACKAGE_PROC12_NOOFSTAY_FLAG"].ToString();
                    hidPackage11_NoofStay_Count.Value = odr["PACKAGE_PROC12_NOOFSTAY_COUNT"].ToString();
                    if (odr["PACKAGE_PROC12_NOOFSTAY_FLAG"].ToString().ToLower() == "yes")
                    {
                        txtPackage11_Count.Enabled = true;
                    }
                    else
                    {
                        txtPackage11_Count.Enabled = false;
                    }
                }

                if ((odr["PACKAGE_PROC13"].ToString().Length > 3) && (odr["PACKAGE_PROC13"].ToString().Length > 1))
                {
                    TxtPackage12.Text = odr["PACKAGE_PROC13"].ToString();
                    DdlPackageRat12.Items.Insert(0, "Select");
                    DdlPackageRat12.Items[0].Value = "Select";
                    DdlPackageRat12.Items.Insert(1, odr["PACKAGE_RATE13"].ToString());
                    DdlPackageRat12.Items[1].Value = odr["PACKAGE_RATE13"].ToString();
                    DdlPackageRat12.Items[1].Selected = true;
                    TxtHidRebind12.Value = odr["PACKAGE_RATE13"].ToString();
                    TxtSelrate12.Value = odr["PACKAGE_RATE13"].ToString();
                    hidpack13.Value = objTPAPackageBufferBAL.isPackageRequiredCommiteApproval(entitycode, TxtPackage12.Text);
                    //kundan    
                    string noofstayhdn13 = odr["PACKAGE_PROC13_NOOFSTAY_COUNT"].ToString();//objdal.Getnoofstay(TxtPackage1.Text.Trim());
                    string[] noofstayhdn = noofstayhdn13.Split('|');
                    txtPackage13_Count.DataSource = noofstayhdn;
                    txtPackage13_Count.DataBind();
                    if (txtPackage13_Count.Items.FindByValue(odr["PACKAGE_PROC13_NOOFSTAY"].ToString()) != null)
                    {
                        txtPackage13_Count.Items.FindByValue(odr["PACKAGE_PROC13_NOOFSTAY"].ToString()).Selected = true;
                        txtHidstay13.Value = odr["PACKAGE_PROC13_NOOFSTAY"].ToString();
                    }

                    lblPackage13_SubTotal.Text = odr["PACKAGE_PROC13_SUB_TOTAL"].ToString();
                    hidPackage13_NoofStay.Value = odr["PACKAGE_PROC13_NOOFSTAY_FLAG"].ToString();
                    hidPackage13_NoofStay_Count.Value = odr["PACKAGE_PROC13_NOOFSTAY_COUNT"].ToString();
                    if (odr["PACKAGE_PROC13_NOOFSTAY_FLAG"].ToString().ToLower() == "yes")
                    {
                        txtPackage13_Count.Enabled = true;
                    }
                    else
                    {
                        txtPackage13_Count.Enabled = false;
                    }
                }

                if ((odr["PACKAGE_PROC14"].ToString().Length > 3) && (odr["PACKAGE_PROC14"].ToString().Length > 1))
                {
                    TxtPackage13.Text = odr["PACKAGE_PROC14"].ToString();
                    DdlPackageRat13.Items.Insert(0, "Select");
                    DdlPackageRat13.Items[0].Value = "Select";
                    DdlPackageRat13.Items.Insert(1, odr["PACKAGE_RATE14"].ToString());
                    DdlPackageRat13.Items[1].Value = odr["PACKAGE_RATE14"].ToString();
                    DdlPackageRat13.Items[1].Selected = true;
                    TxtHidRebind13.Value = odr["PACKAGE_RATE14"].ToString();
                    TxtSelrate13.Value = odr["PACKAGE_RATE14"].ToString();
                    hidpack15.Value = objTPAPackageBufferBAL.isPackageRequiredCommiteApproval(entitycode, TxtPackage13.Text);
                    //kundan    
                    string noofstayhdn15 = odr["PACKAGE_PROC14_NOOFSTAY_COUNT"].ToString();//objdal.Getnoofstay(TxtPackage1.Text.Trim());
                    string[] noofstayhdn = noofstayhdn15.Split('|');
                    txtPackage13_Count.DataSource = noofstayhdn;
                    txtPackage13_Count.DataBind();
                    if (txtPackage13_Count.Items.FindByValue(odr["PACKAGE_PROC14_NOOFSTAY"].ToString()) != null)
                    {
                        txtPackage13_Count.Items.FindByValue(odr["PACKAGE_PROC14_NOOFSTAY"].ToString()).Selected = true;
                        txtHidstay13.Value = odr["PACKAGE_PROC14_NOOFSTAY"].ToString();
                    }

                    lblPackage13_SubTotal.Text = odr["PACKAGE_PROC14_SUB_TOTAL"].ToString();
                    hidPackage13_NoofStay.Value = odr["PACKAGE_PROC14_NOOFSTAY_FLAG"].ToString();
                    hidPackage13_NoofStay_Count.Value = odr["PACKAGE_PROC14_NOOFSTAY_COUNT"].ToString();
                    if (odr["PACKAGE_PROC14_NOOFSTAY_FLAG"].ToString().ToLower() == "yes")
                    {
                        txtPackage13_Count.Enabled = true;
                    }
                    else
                    {
                        txtPackage13_Count.Enabled = false;
                    }
                }


                if ((odr["PACKAGE_PROC15"].ToString().Length > 3) && (odr["PACKAGE_PROC15"].ToString().Length > 1))
                {
                    TxtPackage14.Text = odr["PACKAGE_PROC15"].ToString();
                    DdlPackageRat14.Items.Insert(0, "Select");
                    DdlPackageRat14.Items[0].Value = "Select";
                    DdlPackageRat14.Items.Insert(1, odr["PACKAGE_RATE15"].ToString());
                    DdlPackageRat14.Items[1].Value = odr["PACKAGE_RATE15"].ToString();
                    DdlPackageRat14.Items[1].Selected = true;
                    TxtHidRebind14.Value = odr["PACKAGE_RATE15"].ToString();
                    TxtSelrate14.Value = odr["PACKAGE_RATE15"].ToString();
                    hidpack15.Value = objTPAPackageBufferBAL.isPackageRequiredCommiteApproval(entitycode, TxtPackage14.Text);
                    //kundan    
                    string noofstayhdn15 = odr["PACKAGE_PROC15_NOOFSTAY_COUNT"].ToString();//objdal.Getnoofstay(TxtPackage1.Text.Trim());
                    string[] noofstayhdn = noofstayhdn15.Split('|');
                    txtPackage14_Count.DataSource = noofstayhdn;
                    txtPackage14_Count.DataBind();
                    if (txtPackage14_Count.Items.FindByValue(odr["PACKAGE_PROC15_NOOFSTAY"].ToString()) != null)
                    {
                        txtPackage14_Count.Items.FindByValue(odr["PACKAGE_PROC15_NOOFSTAY"].ToString()).Selected = true;
                        txtHidstay14.Value = odr["PACKAGE_PROC15_NOOFSTAY"].ToString();
                    }

                    lblPackage14_SubTotal.Text = odr["PACKAGE_PROC15_SUB_TOTAL"].ToString();
                    hidPackage14_NoofStay.Value = odr["PACKAGE_PROC15_NOOFSTAY_FLAG"].ToString();
                    hidPackage14_NoofStay_Count.Value = odr["PACKAGE_PROC15_NOOFSTAY_COUNT"].ToString();
                    if (odr["PACKAGE_PROC15_NOOFSTAY_FLAG"].ToString().ToLower() == "yes")
                    {
                        txtPackage14_Count.Enabled = true;
                    }
                    else
                    {
                        txtPackage14_Count.Enabled = false;
                    }
                }
                if ((odr["PACKAGE_PROC16"].ToString().Length > 3) && (odr["PACKAGE_PROC16"].ToString().Length > 1))
                {
                    TxtPackage15.Text = odr["PACKAGE_PROC16"].ToString();
                    DdlPackageRat15.Items.Insert(0, "Select");
                    DdlPackageRat15.Items[0].Value = "Select";
                    DdlPackageRat15.Items.Insert(1, odr["PACKAGE_RATE16"].ToString());
                    DdlPackageRat15.Items[1].Value = odr["PACKAGE_RATE16"].ToString();
                    DdlPackageRat15.Items[1].Selected = true;
                    TxtHidRebind15.Value = odr["PACKAGE_RATE16"].ToString();
                    TxtSelrate15.Value = odr["PACKAGE_RATE16"].ToString();
                    hidpack16.Value = objTPAPackageBufferBAL.isPackageRequiredCommiteApproval(entitycode, TxtPackage15.Text);
                    //kundan    
                    string noofstayhdn16 = odr["PACKAGE_PROC16_NOOFSTAY_COUNT"].ToString();//objdal.Getnoofstay(TxtPackage15.Text.Trim());
                    string[] noofstayhdn = noofstayhdn16.Split('|');
                    txtPackage15_Count.DataSource = noofstayhdn;
                    txtPackage15_Count.DataBind();
                    if (txtPackage15_Count.Items.FindByValue(odr["PACKAGE_PROC16_NOOFSTAY"].ToString()) != null)
                    {
                        txtPackage15_Count.Items.FindByValue(odr["PACKAGE_PROC16_NOOFSTAY"].ToString()).Selected = true;
                        txtHidstay15.Value = odr["PACKAGE_PROC16_NOOFSTAY"].ToString();
                    }

                    lblPackage15_SubTotal.Text = odr["PACKAGE_PROC16_SUB_TOTAL"].ToString();
                    hidPackage15_NoofStay.Value = odr["PACKAGE_PROC16_NOOFSTAY_FLAG"].ToString();
                    hidPackage15_NoofStay_Count.Value = odr["PACKAGE_PROC16_NOOFSTAY_COUNT"].ToString();
                    if (odr["PACKAGE_PROC16_NOOFSTAY_FLAG"].ToString().ToLower() == "yes")
                    {
                        txtPackage15_Count.Enabled = true;
                    }
                    else
                    {
                        txtPackage15_Count.Enabled = false;
                    }
                }

                if ((odr["PACKAGE_PROC17"].ToString().Length > 3) && (odr["PACKAGE_PROC17"].ToString().Length > 1))
                {
                    TxtPackage16.Text = odr["PACKAGE_PROC17"].ToString();
                    DdlPackageRat16.Items.Insert(0, "Select");
                    DdlPackageRat16.Items[0].Value = "Select";
                    DdlPackageRat16.Items.Insert(1, odr["PACKAGE_RATE17"].ToString());
                    DdlPackageRat16.Items[1].Value = odr["PACKAGE_RATE17"].ToString();
                    DdlPackageRat16.Items[1].Selected = true;
                    TxtHidRebind16.Value = odr["PACKAGE_RATE17"].ToString();
                    TxtSelrate16.Value = odr["PACKAGE_RATE17"].ToString();
                    hidpack17.Value = objTPAPackageBufferBAL.isPackageRequiredCommiteApproval(entitycode, TxtPackage16.Text);
                    //kundan    
                    string noofstayhdn17 = odr["PACKAGE_PROC16_NOOFSTAY_COUNT"].ToString();//objdal.Getnoofstay(TxtPackage16.Text.Trim());
                    string[] noofstayhdn = noofstayhdn17.Split('|');
                    txtPackage16_Count.DataSource = noofstayhdn;
                    txtPackage16_Count.DataBind();
                    if (!string.IsNullOrEmpty(odr["PACKAGE_PROC17_NOOFSTAY"].ToString()))
                    {
                        if (txtPackage16_Count.Items.FindByValue(odr["PACKAGE_PROC17_NOOFSTAY"].ToString()) != null)
                        {
                            txtPackage16_Count.Items.FindByValue(odr["PACKAGE_PROC17_NOOFSTAY"].ToString()).Selected = true;
                            txtHidstay16.Value = odr["PACKAGE_PROC17_NOOFSTAY"].ToString();
                        }
                    }

                    lblPackage16_SubTotal.Text = odr["PACKAGE_PROC17_SUB_TOTAL"].ToString();
                    hidPackage16_NoofStay.Value = odr["PACKAGE_PROC17_NOOFSTAY_FLAG"].ToString();
                    hidPackage16_NoofStay_Count.Value = odr["PACKAGE_PROC17_NOOFSTAY_COUNT"].ToString();
                    if (odr["PACKAGE_PROC17_NOOFSTAY_FLAG"].ToString().ToLower() == "yes")
                    {
                        txtPackage16_Count.Enabled = true;
                    }
                    else
                    {
                        txtPackage16_Count.Enabled = false;
                    }
                }

                if ((odr["PACKAGE_PROC18"].ToString().Length > 3) && (odr["PACKAGE_PROC18"].ToString().Length > 1))
                {
                    TxtPackage17.Text = odr["PACKAGE_PROC18"].ToString();
                    DdlPackageRat17.Items.Insert(0, "Select");
                    DdlPackageRat17.Items[0].Value = "Select";
                    DdlPackageRat17.Items.Insert(1, odr["PACKAGE_RATE18"].ToString());
                    DdlPackageRat17.Items[1].Value = odr["PACKAGE_RATE18"].ToString();
                    DdlPackageRat17.Items[1].Selected = true;
                    TxtHidRebind17.Value = odr["PACKAGE_RATE18"].ToString();
                    TxtSelrate17.Value = odr["PACKAGE_RATE18"].ToString();
                    hidpack18.Value = objTPAPackageBufferBAL.isPackageRequiredCommiteApproval(entitycode, TxtPackage17.Text);
                    //kundan    
                    string noofstayhdn18 = odr["PACKAGE_PROC18_NOOFSTAY_COUNT"].ToString();//objdal.Getnoofstay(TxtPackage17.Text.Trim());
                    string[] noofstayhdn = noofstayhdn18.Split('|');
                    txtPackage17_Count.DataSource = noofstayhdn;
                    txtPackage17_Count.DataBind();
                    if (txtPackage17_Count.Items.FindByValue(odr["PACKAGE_PROC18_NOOFSTAY"].ToString()) != null)
                    {
                        txtPackage17_Count.Items.FindByValue(odr["PACKAGE_PROC18_NOOFSTAY"].ToString()).Selected = true;
                        txtHidstay17.Value = odr["PACKAGE_PROC18_NOOFSTAY"].ToString();
                    }

                    lblPackage17_SubTotal.Text = odr["PACKAGE_PROC18_SUB_TOTAL"].ToString();
                    hidPackage17_NoofStay.Value = odr["PACKAGE_PROC18_NOOFSTAY_FLAG"].ToString();
                    hidPackage17_NoofStay_Count.Value = odr["PACKAGE_PROC18_NOOFSTAY_COUNT"].ToString();
                    if (odr["PACKAGE_PROC18_NOOFSTAY_FLAG"].ToString().ToLower() == "yes")
                    {
                        txtPackage17_Count.Enabled = true;
                    }
                    else
                    {
                        txtPackage17_Count.Enabled = false;
                    }
                }


                if ((odr["PACKAGE_PROC19"].ToString().Length > 3) && (odr["PACKAGE_PROC19"].ToString().Length > 1))
                {
                    TxtPackage18.Text = odr["PACKAGE_PROC19"].ToString();
                    DdlPackageRat18.Items.Insert(0, "Select");
                    DdlPackageRat18.Items[0].Value = "Select";
                    DdlPackageRat18.Items.Insert(1, odr["PACKAGE_RATE19"].ToString());
                    DdlPackageRat18.Items[1].Value = odr["PACKAGE_RATE19"].ToString();
                    DdlPackageRat18.Items[1].Selected = true;
                    TxtHidRebind18.Value = odr["PACKAGE_RATE19"].ToString();
                    TxtSelrate18.Value = odr["PACKAGE_RATE19"].ToString();
                    hidpack19.Value = objTPAPackageBufferBAL.isPackageRequiredCommiteApproval(entitycode, TxtPackage18.Text);
                    //kundan    
                    string noofstayhdn19 = odr["PACKAGE_PROC19_NOOFSTAY_COUNT"].ToString();//objdal.Getnoofstay(TxtPackage18.Text.Trim());
                    string[] noofstayhdn = noofstayhdn19.Split('|');
                    txtPackage18_Count.DataSource = noofstayhdn;
                    txtPackage18_Count.DataBind();
                    if (txtPackage18_Count.Items.FindByValue(odr["PACKAGE_PROC19_NOOFSTAY"].ToString()) != null)
                    {
                        txtPackage18_Count.Items.FindByValue(odr["PACKAGE_PROC19_NOOFSTAY"].ToString()).Selected = true;
                        txtHidstay18.Value = odr["PACKAGE_PROC19_NOOFSTAY"].ToString();
                    }

                    lblPackage18_SubTotal.Text = odr["PACKAGE_PROC19_SUB_TOTAL"].ToString();
                    hidPackage18_NoofStay.Value = odr["PACKAGE_PROC19_NOOFSTAY_FLAG"].ToString();
                    hidPackage18_NoofStay_Count.Value = odr["PACKAGE_PROC19_NOOFSTAY_COUNT"].ToString();
                    if (odr["PACKAGE_PROC18_NOOFSTAY_FLAG"].ToString().ToLower() == "yes")
                    {
                        txtPackage18_Count.Enabled = true;
                    }
                    else
                    {
                        txtPackage18_Count.Enabled = false;
                    }
                }

                if ((odr["PACKAGE_PROC20"].ToString().Length > 3) && (odr["PACKAGE_PROC20"].ToString().Length > 1))
                {
                    TxtPackage19.Text = odr["PACKAGE_PROC20"].ToString();
                    DdlPackageRat19.Items.Insert(0, "Select");
                    DdlPackageRat19.Items[0].Value = "Select";
                    DdlPackageRat19.Items.Insert(1, odr["PACKAGE_RATE20"].ToString());
                    DdlPackageRat19.Items[1].Value = odr["PACKAGE_RATE20"].ToString();
                    DdlPackageRat19.Items[1].Selected = true;
                    TxtHidRebind19.Value = odr["PACKAGE_RATE20"].ToString();
                    TxtSelrate19.Value = odr["PACKAGE_RATE20"].ToString();
                    hidpack20.Value = objTPAPackageBufferBAL.isPackageRequiredCommiteApproval(entitycode, TxtPackage19.Text);
                    //kundan    
                    string noofstayhdn20 = odr["PACKAGE_PROC20_NOOFSTAY_COUNT"].ToString();//objdal.Getnoofstay(TxtPackage19.Text.Trim());
                    string[] noofstayhdn = noofstayhdn20.Split('|');
                    txtPackage19_Count.DataSource = noofstayhdn;
                    txtPackage19_Count.DataBind();
                    if (txtPackage19_Count.Items.FindByValue(odr["PACKAGE_PROC20_NOOFSTAY"].ToString()) != null)
                    {
                        txtPackage19_Count.Items.FindByValue(odr["PACKAGE_PROC20_NOOFSTAY"].ToString()).Selected = true;
                        txtHidstay19.Value = odr["PACKAGE_PROC20_NOOFSTAY"].ToString();
                    }

                    lblPackage19_SubTotal.Text = odr["PACKAGE_PROC20_SUB_TOTAL"].ToString();
                    hidPackage19_NoofStay.Value = odr["PACKAGE_PROC20_NOOFSTAY_FLAG"].ToString();
                    hidPackage19_NoofStay_Count.Value = odr["PACKAGE_PROC20_NOOFSTAY_COUNT"].ToString();
                    if (odr["PACKAGE_PROC20_NOOFSTAY_FLAG"].ToString().ToLower() == "yes")
                    {
                        txtPackage19_Count.Enabled = true;
                    }
                    else
                    {
                        txtPackage19_Count.Enabled = false;
                    }
                }

                //Added by Nithya on 27/10/2014 - procedure capping                                
                DataTable dtPackage = ObjPreAuthBAL.getLastApprovedPackages(vrefno);
                if (dtPackage.Rows.Count > 0)
                {
                    DataRow drow = dtPackage.Rows[0];
                    if (odr["PACKAGE_PRO"].ToString().Length > 3 && odr["PACKAGE_RATE"].ToString().Length > 1 && odr["PACKAGE_PRO"].ToString() == drow["PACKAGE_PRO"].ToString())
                    {
                        TxtPackage.Enabled = false;
                        DdlPackageRate.Enabled = false;
                        txtPackage_Count.Enabled = false;
                    }
                    if (odr["PACKAGE_PROC2"].ToString().Length > 3 && odr["PACKAGE_RATE2"].ToString().Length > 1 && odr["PACKAGE_PROC2"].ToString() == drow["PACKAGE_PROC2"].ToString())
                    {
                        TxtPackage1.Enabled = false;
                        DdlPackageRat1.Enabled = false;
                        txtPackage1_Count.Enabled = false;
                    }
                    if (odr["PACKAGE_PROC3"].ToString().Length > 3 && odr["PACKAGE_RATE3"].ToString().Length > 1 && odr["PACKAGE_PROC3"].ToString() == drow["PACKAGE_PROC3"].ToString())
                    {
                        TxtPackage2.Enabled = false;
                        DdlPackageRat2.Enabled = false;
                        txtPackage2_Count.Enabled = false;
                    }
                    if (odr["PACKAGE_PROC4"].ToString().Length > 3 && odr["PACKAGE_RATE4"].ToString().Length > 1 && odr["PACKAGE_PROC4"].ToString() == drow["PACKAGE_PROC4"].ToString())
                    {
                        TxtPackage3.Enabled = false;
                        DdlPackageRat3.Enabled = false;
                        txtPackage3_Count.Enabled = false;
                    }
                    if (odr["PACKAGE_PROC5"].ToString().Length > 3 && odr["PACKAGE_RATE5"].ToString().Length > 1 && odr["PACKAGE_PROC5"].ToString() == drow["PACKAGE_PROC5"].ToString())
                    {
                        TxtPackage4.Enabled = false;
                        DdlPackageRat4.Enabled = false;
                        txtPackage4_Count.Enabled = false;
                    }
                    if (odr["PACKAGE_PROC6"].ToString().Length > 3 && odr["PACKAGE_RATE6"].ToString().Length > 1 && odr["PACKAGE_PROC6"].ToString() == drow["PACKAGE_PROC6"].ToString())
                    {
                        TxtPackage5.Enabled = false;
                        DdlPackageRat5.Enabled = false;
                        txtPackage5_Count.Enabled = false;
                    }
                    if (odr["PACKAGE_PROC7"].ToString().Length > 3 && odr["PACKAGE_RATE7"].ToString().Length > 1 && odr["PACKAGE_PROC7"].ToString() == drow["PACKAGE_PROC7"].ToString())
                    {
                        TxtPackage6.Enabled = false;
                        DdlPackageRat6.Enabled = false;
                        txtPackage6_Count.Enabled = false;
                    }
                    if (odr["PACKAGE_PROC8"].ToString().Length > 3 && odr["PACKAGE_RATE8"].ToString().Length > 1 && odr["PACKAGE_PROC8"].ToString() == drow["PACKAGE_PROC8"].ToString())
                    {
                        TxtPackage7.Enabled = false;
                        DdlPackageRat7.Enabled = false;
                        txtPackage7_Count.Enabled = false;
                    }
                    if (odr["PACKAGE_PROC9"].ToString().Length > 3 && odr["PACKAGE_RATE9"].ToString().Length > 1 && odr["PACKAGE_PROC9"].ToString() == drow["PACKAGE_PROC9"].ToString())
                    {
                        TxtPackage8.Enabled = false;
                        DdlPackageRat8.Enabled = false;
                        txtPackage8_Count.Enabled = false;
                    }
                    if (odr["PACKAGE_PROC10"].ToString().Length > 3 && odr["PACKAGE_RATE10"].ToString().Length > 1 && odr["PACKAGE_PROC10"].ToString() == drow["PACKAGE_PROC10"].ToString())
                    {
                        TxtPackage9.Enabled = false;
                        DdlPackageRat9.Enabled = false;
                        txtPackage9_Count.Enabled = false;
                    }
                    if (odr["PACKAGE_PROC11"].ToString().Length > 3 && odr["PACKAGE_RATE11"].ToString().Length > 1 && odr["PACKAGE_PROC11"].ToString() == drow["PACKAGE_PROC11"].ToString())
                    {
                        TxtPackage10.Enabled = false;
                        DdlPackageRat10.Enabled = false;
                        txtPackage10_Count.Enabled = false;
                    }
                    if (odr["PACKAGE_PROC12"].ToString().Length > 3 && odr["PACKAGE_RATE12"].ToString().Length > 1 && odr["PACKAGE_PROC12"].ToString() == drow["PACKAGE_PROC12"].ToString())
                    {
                        TxtPackage11.Enabled = false;
                        DdlPackageRat11.Enabled = false;
                        txtPackage11_Count.Enabled = false;
                    }
                    if (odr["PACKAGE_PROC13"].ToString().Length > 3 && odr["PACKAGE_RATE13"].ToString().Length > 1 && odr["PACKAGE_PROC13"].ToString() == drow["PACKAGE_PROC13"].ToString())
                    {
                        TxtPackage12.Enabled = false;
                        DdlPackageRat12.Enabled = false;
                        txtPackage12_Count.Enabled = false;
                    }
                    if (odr["PACKAGE_PROC14"].ToString().Length > 3 && odr["PACKAGE_RATE14"].ToString().Length > 1 && odr["PACKAGE_PROC14"].ToString() == drow["PACKAGE_PROC14"].ToString())
                    {
                        TxtPackage13.Enabled = false;
                        DdlPackageRat13.Enabled = false;
                        txtPackage13_Count.Enabled = false;
                    }
                    if (odr["PACKAGE_PROC15"].ToString().Length > 3 && odr["PACKAGE_RATE15"].ToString().Length > 1 && odr["PACKAGE_PROC15"].ToString() == drow["PACKAGE_PROC15"].ToString())
                    {
                        TxtPackage14.Enabled = false;
                        DdlPackageRat14.Enabled = false;
                        txtPackage14_Count.Enabled = false;
                    }
                    if (odr["PACKAGE_PROC16"].ToString().Length > 3 && odr["PACKAGE_RATE16"].ToString().Length > 1 && odr["PACKAGE_PROC16"].ToString() == drow["PACKAGE_PROC16"].ToString())
                    {
                        TxtPackage15.Enabled = false;
                        DdlPackageRat15.Enabled = false;
                        txtPackage15_Count.Enabled = false;
                    }
                    if (odr["PACKAGE_PROC17"].ToString().Length > 3 && odr["PACKAGE_RATE17"].ToString().Length > 1 && odr["PACKAGE_PROC17"].ToString() == drow["PACKAGE_PROC17"].ToString())
                    {
                        TxtPackage16.Enabled = false;
                        DdlPackageRat16.Enabled = false;
                        txtPackage16_Count.Enabled = false;
                    }
                    if (odr["PACKAGE_PROC18"].ToString().Length > 3 && odr["PACKAGE_RATE18"].ToString().Length > 1 && odr["PACKAGE_PROC18"].ToString() == drow["PACKAGE_PROC18"].ToString())
                    {
                        TxtPackage17.Enabled = false;
                        DdlPackageRat17.Enabled = false;
                        txtPackage17_Count.Enabled = false;
                    }
                    if (odr["PACKAGE_PROC19"].ToString().Length > 3 && odr["PACKAGE_RATE19"].ToString().Length > 1 && odr["PACKAGE_PROC19"].ToString() == drow["PACKAGE_PROC19"].ToString())
                    {
                        TxtPackage18.Enabled = false;
                        DdlPackageRat18.Enabled = false;
                        txtPackage18_Count.Enabled = false;
                    }
                    if (odr["PACKAGE_PROC19"].ToString().Length > 3 && odr["PACKAGE_RATE19"].ToString().Length > 1 && odr["PACKAGE_PROC19"].ToString() == drow["PACKAGE_PROC19"].ToString())
                    {
                        TxtPackage19.Enabled = false;
                        DdlPackageRat19.Enabled = false;
                        txtPackage19_Count.Enabled = false;
                    }

                    double totalPackageRate = 0;
                    DropDownList[] ddlpackgeRate = new DropDownList[] { DdlPackageRate, DdlPackageRat1, DdlPackageRat2, DdlPackageRat3, DdlPackageRat4, DdlPackageRat5, DdlPackageRat6, DdlPackageRat7, DdlPackageRat8, DdlPackageRat9, DdlPackageRat10, DdlPackageRat11, DdlPackageRat12, DdlPackageRat13, DdlPackageRat14, DdlPackageRat15, DdlPackageRat16, DdlPackageRat17, DdlPackageRat18, DdlPackageRat19 };
                  
                    for (int i = 0; i < ddlpackgeRate.Length; i++)
                    {
                        totalPackageRate += ddlpackgeRate[i].SelectedValue != "" ? Convert.ToDouble(ddlpackgeRate[i].SelectedValue) : 0;
                    }
                    txttcost.Value = Convert.ToString(totalPackageRate - Convert.ToDouble(txtTotalAppAmt.Value));
                    hidtcost.Value = txttcost.Value;
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "calScript", "CalculateTrCost();", true);
                }
                //END

                TxtImplantName.Text = odr["IMPLANTNAME"].ToString();


                TxtPrmNum.Text = odr["PREM_RECIEPTNO"].ToString();
                TxtEmpOccupation.Value = odr["EMP_OCCUPATION"].ToString();
                TxtPatOccupation.Value = odr["PATIENT_OCCUPATION"].ToString();
                TxtPhone.Value = odr["PATIENT_PHONE"].ToString();
                TxtMainMemIncome.Value = odr["EMP_ANNUALINCOME"].ToString();
                if (DdlMembCategory.Items.FindByText(odr["MEMBCATEGORY"].ToString()) != null)
                {
                    DdlMembCategory.Items.FindByText(odr["MEMBCATEGORY"].ToString()).Selected = true;
                }

                TxtEmployerVillage.Text = odr["EMPLOYER_VILLAGE"].ToString();
                TxtEmployerTaluk.Text = odr["EMPLOYER_TALUK"].ToString();
                TxtEmployerDistrict.Text = odr["EMPLOYER_DISTRICT"].ToString();
                txtCardIssueDate.Value = odr["TOKEN_VAL"].ToString();

                if (RBMLC.Items.FindByText(odr["MLC_NONMLC"].ToString()) != null)
                {
                    RBMLC.ClearSelection();
                    RBMLC.Items.FindByText(odr["MLC_NONMLC"].ToString()).Selected = true;
                }

                // RadioButtonList1.Visible = false;
                hidHospRequest.Value = odr["HOSPREQUEST"].ToString(); //Added by Nithya on 21/4/2014 - canel with need more info
                string preauthstatus = odr["preauthstatus"].ToString();
                string tparesponse = odr["tparesponse"].ToString();
                objHelperBAL = new HelperBAL();
                ListItem[] hospstatus = objHelperBAL.GetHospitalStatus();
                if ((preauthstatus.Contains("APPROVED")) || (preauthstatus.Contains("ENHANCED")) || (preauthstatus == "ENHANCE") || (preauthstatus == "RECOMMENDED") || (preauthstatus == "ACKNOWLEDGED") || (preauthstatus == "NO COMMENT"))
                {
                    foreach (ListItem item in hospstatus)
                    {
                        if (item.Value.Equals("4"))
                        {
                            //  LblReqType.Text = item.Text;
                            RadioButtonList1.Items.Add(item.Text);
                            break;
                        }
                    }
                }
                else if (((preauthstatus.Contains("DENIED")) && (tparesponse.Length > 3)) || (preauthstatus == "RECONSIDER") || (preauthstatus == "NOT ENTITLED") || (preauthstatus.Contains("ENHANCE-DENIED")))
                {
                    foreach (ListItem item in hospstatus)
                    {
                        if (item.Value.Equals("5"))
                        {
                            RadioButtonList1.Items.Add(item.Text);
                            break;
                        }
                    }
                }
                else if (((preauthstatus.Contains("NEED MORE INFO")) && (tparesponse.Length > 3)) || ((preauthstatus == "INFO SUBMITTED") && (tparesponse.Length < 3)))
                {
                    //Added by Nithya on 21/4/2015 - cancel with need more info 
                    if (hidHospRequest.Value == "CANCEL")
                    {
                        foreach (ListItem item in hospstatus)
                        {
                            if (item.Value.Equals("10"))
                            {
                                RadioButtonList1.Items.Add(item.Text);
                                break;
                            }
                        }
                    }
                    else
                    {
                        foreach (ListItem item in hospstatus)
                        {
                            if (item.Value.Equals("3"))
                            {
                                RadioButtonList1.Items.Add(item.Text);
                                break;
                            }
                        }
                    }
                }
                else if (preauthstatus == "SUBMITTED")
                {
                    foreach (ListItem item in hospstatus)
                    {
                        if ((item.Value.Equals("1")) || (item.Value.Equals("2")))
                        {
                            RadioButtonList1.Items.Add(item.Text);
                            RadioButtonList1.Visible = true;
                            break;
                        }
                    }

                }
                else if (preauthstatus == "EMERGENCY")
                {
                    foreach (ListItem item in hospstatus)
                    {
                        if (item.Value.Equals("2"))
                        {
                            RadioButtonList1.Items.Add(item.Text);
                            break;
                        }
                    }
                }
                else if (preauthstatus == "REFERRAL")
                {
                    foreach (ListItem item in hospstatus)
                    {
                        if ((item.Value.Equals("2")) || (item.Value.Equals("6")))
                        {
                            RadioButtonList1.Items.Add(item.Text);
                            break;
                        }
                    }
                }
                else if ((preauthstatus == "CASHLESS REQUEST") || (preauthstatus == "ACCEPTED") || ((preauthstatus.Contains("NEED MORE INFO")) && (tparesponse.Length < 3)) || ((preauthstatus == "INFO SUBMITTED") && (tparesponse.Length > 3)))
                {
                    foreach (ListItem item in hospstatus)
                    {
                        if ((item.Value.Equals("7")) || (item.Value.Equals("8")) || (item.Value.Equals("9")))
                        {
                            RadioButtonList1.Items.Add(item.Text);
                            break;
                        }
                    }
                }
                else if ((preauthstatus.Contains("CANCELLED")) || (preauthstatus.Contains("DENIED")))
                {
                    BtnSubmit.Visible = false;
                }

                FileUpload[] FileControlsArr = { File1, File2, File3, File4, File5, File6, File7, File8, File9, File10, File11, File12, File13, File14, File15, File16, File17, File18, File19, File20 };
                TextBox[] FileRemarksArr = { txtremark1, txtremark2, txtremark3, txtremark4, txtremark5, txtremark6, txtremark7, txtremark8, txtremark9, txtremark10, txtremark11, txtremark12, txtremark13, txtremark14, txtremark15, txtremark16, txtremark17, txtremark18, txtremark19, txtremark20 };

                for (int i = 0; i < 20; i++)
                {
                    if (odr[FileControlsArr[i].ID].ToString().Length > 3)
                    {
                        FileControlsArr[i].Enabled = false;
                        FileRemarksArr[i].Enabled = false;
                    }
                }

                if (odr["FILE1"].ToString().Length > 3)
                {
                    File1.Enabled = false;
                    txtremark1.Text = odr["REMARKS1"].ToString();
                    lbFile1.Visible = true;
                    lbFile1.Text = odr["FILE1"].ToString();
                }
                if (odr["FILE2"].ToString().Length > 3)
                {
                    File2.Enabled = false;
                    txtremark2.Text = odr["REMARKS2"].ToString();
                    lbFile2.Visible = true;
                    lbFile2.Text = odr["FILE2"].ToString();
                }
                if (odr["FILE3"].ToString().Length > 3)
                {
                    File3.Enabled = false;
                    txtremark3.Text = odr["REMARKS3"].ToString();
                    lbFile3.Visible = true;
                    lbFile3.Text = odr["FILE3"].ToString();
                }
                if (odr["FILE4"].ToString().Length > 3)
                {
                    File4.Enabled = false;
                    txtremark4.Text = odr["REMARKS4"].ToString();
                    lbFile4.Visible = true;
                    lbFile4.Text = odr["FILE4"].ToString();
                }
                if (odr["FILE5"].ToString().Length > 3)
                {
                    File5.Enabled = false;
                    txtremark5.Text = odr["REMARKS5"].ToString();
                    lbFile5.Visible = true;
                    lbFile5.Text = odr["FILE5"].ToString();
                }
                if (odr["FILE6"].ToString().Length > 3)
                {
                    File6.Enabled = false;
                    txtremark6.Text = odr["REMARKS6"].ToString();
                    lbFile6.Visible = true;
                    lbFile6.Text = odr["FILE6"].ToString();
                }
                if (odr["FILE7"].ToString().Length > 3)
                {
                    File7.Enabled = false;
                    txtremark7.Text = odr["REMARKS7"].ToString();
                    lbFile7.Visible = true;
                    lbFile7.Text = odr["FILE7"].ToString();
                }
                if (odr["FILE8"].ToString().Length > 3)
                {
                    File8.Enabled = false;
                    txtremark8.Text = odr["REMARKS8"].ToString();
                    lbFile8.Visible = true;
                    lbFile8.Text = odr["FILE8"].ToString();
                }
                if (odr["FILE9"].ToString().Length > 3)
                {
                    File9.Enabled = false;
                    txtremark9.Text = odr["REMARKS9"].ToString();
                    lbFile9.Visible = true;
                    lbFile9.Text = odr["FILE9"].ToString();
                }
                if (odr["FILE10"].ToString().Length > 3)
                {
                    File10.Enabled = false;
                    txtremark10.Text = odr["REMARKS10"].ToString();
                    lbFile10.Visible = true;
                    lbFile10.Text = odr["FILE10"].ToString();
                }
                if (odr["FILE11"].ToString().Length > 3)
                {
                    File11.Enabled = false;
                    txtremark11.Text = odr["REMARKS11"].ToString();
                    lbFile11.Visible = true;
                    lbFile11.Text = odr["FILE11"].ToString();
                }
                if (odr["FILE12"].ToString().Length > 3)
                {
                    File12.Enabled = false;
                    txtremark12.Text = odr["REMARKS12"].ToString();
                    lbFile12.Visible = true;
                    lbFile12.Text = odr["FILE12"].ToString();
                }
                if (odr["FILE13"].ToString().Length > 3)
                {
                    File13.Enabled = false;
                    txtremark13.Text = odr["REMARKS13"].ToString();
                    lbFile13.Visible = true;
                    lbFile13.Text = odr["FILE13"].ToString();
                }
                if (odr["FILE14"].ToString().Length > 3)
                {
                    File14.Enabled = false;
                    txtremark14.Text = odr["REMARKS14"].ToString();
                    lbFile14.Visible = true;
                    lbFile14.Text = odr["FILE14"].ToString();
                }
                if (odr["FILE15"].ToString().Length > 3)
                {
                    File15.Enabled = false;
                    txtremark15.Text = odr["REMARKS15"].ToString();
                    lbFile15.Visible = true;
                    lbFile15.Text = odr["FILE15"].ToString();
                }
                if (odr["FILE16"].ToString().Length > 3)
                {
                    File16.Enabled = false;
                    txtremark16.Text = odr["REMARKS16"].ToString();
                    lbFile16.Visible = true;
                    lbFile16.Text = odr["FILE16"].ToString();
                }
                if (odr["FILE17"].ToString().Length > 3)
                {
                    File17.Enabled = false;
                    txtremark17.Text = odr["REMARKS17"].ToString();
                    lbFile17.Visible = true;
                    lbFile17.Text = odr["FILE17"].ToString();
                }
                if (odr["FILE17"].ToString().Length > 3)
                {
                    File17.Enabled = false;
                    txtremark17.Text = odr["REMARKS17"].ToString();
                    lbFile17.Visible = true;
                    lbFile17.Text = odr["FILE17"].ToString();
                }
                if (odr["FILE18"].ToString().Length > 3)
                {
                    File18.Enabled = false;
                    txtremark18.Text = odr["REMARKS18"].ToString();
                    lbFile18.Visible = true;
                    lbFile18.Text = odr["FILE18"].ToString();
                }
                if (odr["FILE19"].ToString().Length > 3)
                {
                    File19.Enabled = false;
                    txtremark19.Text = odr["REMARKS19"].ToString();
                    lbFile19.Visible = true;
                    lbFile19.Text = odr["FILE19"].ToString();
                }
                if (odr["FILE20"].ToString().Length > 3)
                {
                    File20.Enabled = false;
                    txtremark20.Text = odr["REMARKS20"].ToString();
                    lbFile20.Visible = true;
                    lbFile20.Text = odr["FILE20"].ToString();
                }
                if (odr["HIS_FILE_NAME"].ToString().Length > 3)
                {
                    linkhisfile.Visible = true;
                    linkhisfile.Text = odr["HIS_FILE_NAME"].ToString();
                }

                if (odr["CommiteAppFile"].ToString().Length > 3)
                {
                    lnkCommteAppFile.Text = odr["CommiteAppFile"].ToString();
                    TR_UploadAppFile.Style.Add("display", "table-row");
                    lnkCommteAppFile.Visible = true;
                    hidUploadAppFile.Value = "1";
                    //FileCommte.Visible = false;
                }


                //Added by Nithya on 28/3/2014 - upload video files
                if (odr["FILE21"].ToString().Length > 3)
                {
                    FileVidArr[0] = odr["FILE21"].ToString();
                    txtVideoRemarks1.Value = odr["REMARKS21"].ToString();
                    FileVideo1.Enabled = false;
                    txtVideoRemarks1.Disabled = true;
                    lblFileVideo1.Text = odr["FILE21"].ToString();
                }
                else
                {
                    FileVidArr[0] = "";
                    lblFileVideo1.Text = "";
                }
                if (odr["FILE22"].ToString().Length > 3)
                {
                    FileVidArr[1] = odr["FILE22"].ToString();
                    txtVideoRemarks2.Value = odr["REMARKS22"].ToString();
                    FileVideo2.Enabled = false;
                    txtVideoRemarks2.Disabled = true;
                    lblFileVideo2.Text = odr["FILE22"].ToString();
                }
                else
                {
                    FileVidArr[1] = "";
                    lblFileVideo2.Text = "";
                }
                if (odr["FILE23"].ToString().Length > 3)
                {
                    FileVidArr[2] = odr["FILE23"].ToString();
                    txtVideoRemarks3.Value = odr["REMARKS23"].ToString();
                    FileVideo3.Enabled = false;
                    txtVideoRemarks3.Disabled = true;
                    lblFileVideo3.Text = odr["FILE23"].ToString();
                }
                else
                {
                    FileVidArr[2] = "";
                    lblFileVideo3.Text = "";
                }
                if (odr["FILE24"].ToString().Length > 3)
                {
                    FileVidArr[3] = odr["FILE24"].ToString();
                    txtVideoRemarks4.Value = odr["REMARKS24"].ToString();
                    FileVideo4.Enabled = false;
                    txtVideoRemarks4.Disabled = true;
                    lblFileVideo4.Text = odr["FILE24"].ToString();
                }
                else
                {
                    FileVidArr[3] = "";
                    lblFileVideo4.Text = "";
                }
                if (odr["FILE25"].ToString().Length > 3)
                {
                    FileVidArr[4] = odr["FILE25"].ToString();
                    txtVideoRemarks5.Value = odr["REMARKS25"].ToString();
                    FileVideo5.Enabled = false;
                    txtVideoRemarks5.Disabled = true;
                    lblFileVideo5.Text = odr["FILE25"].ToString();
                }
                else
                {
                    FileVidArr[4] = "";
                    lblFileVideo5.Text = "";
                }
                //END
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            MessageLBL.Text = Err_Text;
            appErr.Err_Log_Write("FillReRequestDetails ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            MessageLBL.Text = Err_Text;
            appErr.Err_Log_Write("FillReRequestDetails ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
        finally
        {
            if (MembDt != null)
            {
                MembDt.Dispose();
            }
            ObjPreAuthBAL = null;
        }
    }

    private void CustomizeLabelHeader(string TPACodeY)
    {
        objHelperBAL = new HelperBAL();
        try
        {
            if (objHelperBAL.GetYeshswiniTPACode(TPACodeY))
            {
                LblEmployer.Text = "Cooperative Society Name<sup>*</sup>";

                LblTokenVal.Text = "Membership Date [dd/MM/yyyy]";
                LblFamilyType.Text = "Poverty Line<sup>*</sup>";
                TBWEACECorporate.WatermarkText = "Enter Cooperative Society Name";
                LblPackageH1.Text = "Treatment/Procedure Code & Package 1<sup>*</sup>";
                LblTpaid_H.Text = "Family Card No./Membership ID#<sup>*</sup>";
                TxtHisMandatory.Value = "Y";
                LblEmployee.Text = "Main Member Name<sup>*</sup>";
                LblRoomCharge_H.Text = "Room Charges/Day";
                LblMembCast.Text = "Member Caste/Category<sup>*</sup>";
                LblOccupation.Text = "Main Member Occupation<sup>*</sup>";
                LblRelation.Text = "Relation with Primary Insured/Main Member<sup>*</sup>";
                LblPrmNum.Text = "Premium paid receipt number<sup>*</sup>";
                LblVillageH.Text = "Patient Village<sup>*</sup>";
                LblCity.Text = "Patient City/Taluk<sup>*</sup>";
                LblPatDistrict.Text = "Patient District<sup>*</sup>";
                LblAddress.Text = "Address<sup>*</sup>";
                LblEmployerVillage.Text = "Cooperative Society Village<sup>*</sup>";
                LblEmployerTaluk.Text = "Cooperative Society Taluk<sup>*</sup>";
                LblEmployerDistrict.Text = "Cooperative Society District<sup>*</sup>";
                //LblDocRegNo.Text = "Doctor Registration No.<sup>*</sup>";
                TR_PolicyProduct.Visible = false;
                TR_Country.Visible = false;
                LblTpaid_H1.Visible = false;
                txttpaid.Visible = false;
                LblIcd_H.Visible = false;
                LblIcd_H1.Visible = false;
                TxtICD1.Visible = false;
                TxtCPT1.Visible = false;
                TxtCPT2.Visible = false;
                TxtCPT3.Visible = false;
                TxtCPT4.Visible = false;
                TxtCPT5.Visible = false;
                Tr_Occupation.Visible = true;
                LblPrmNum.Visible = true;
                TxtPrmNum.Visible = true;
                TR_AnnualIncome.Visible = true;
                TR_EmployerVillage.Visible = true;
                LblEmployerTaluk.Visible = true;
                TxtEmployerTaluk.Visible = true;
                LblEmployerDistrict.Visible = true;
                TxtEmployerDistrict.Visible = true;
                TR_RelevantClinical.Visible = false;
                TR_PEDComplication.Visible = false;
                TR_Causes.Visible = false;
                TR_Diff1.Visible = false;
                TR_Diff2.Visible = false;
                TR_ClinicalFindings.Visible = false;
                TR_PEDTable.Visible = false;
                //  DdlInsComp.Enabled = false;
                TR_TypeOfAnesthesia.Visible = false;

                if (DDLtpaZone.Items.FindByText("BANGALORE") != null)
                {
                    DDLtpaZone.ClearSelection();
                    DDLtpaZone.Items.FindByText("BANGALORE").Selected = true;
                    //DDLtpaZone.Enabled = false;
                }
            }
        }
        finally
        {
            objHelperBAL = null;
        }

    }

    private bool FinalValidation()
    {
        long result;
        long maxDuration;
        bool isempid = false;
        objHelperBAL = new HelperBAL();

        if (decRefno != null && (decRefno.Length > 31))
        {
            MessageLBL.Text = "Invalid RefNo.";
            return false;
        }
        if (decRefno.ToLower().Contains("error"))
        {
            MessageLBL.Text = "Invalid RefNo.";
            return false;
        }

        // File Validation for high end Commitee approved File //03/03/2015
        if (hidUploadAppFile.Value == "1")
        {
            if (FileCommte.HasFile || lnkCommteAppFile.Text.Length > 3)
            {
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please upload Commitee approved File.');", true);
                TR_UploadAppFile.Style.Add("display", "table-row");
                return false;
            }
        }
        else
        {
            if (FileCommte.HasFile)
            {
                FileCommte = new FileUpload();
            }
        }
        if (FileCommte.HasFile)
        {
            if (FileCommte.PostedFile.FileName.Length > upload_filelength)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The fileName " + FileCommte.PostedFile.FileName + " length should be less than or equal to " + upload_filelength + " in Commitee Upload. Please rename and upload... ');", true);
                return false;
            }
            if ((FileCommte.PostedFile.ContentLength > 0) && (FileCommte.PostedFile.ContentLength < UploadFileMaxSize))
            {
                //string fileExt = System.IO.Path.GetExtension(FileCommte.PostedFile.FileName);
                if (objUnZipFile.CheckFileExtension(FileCommte) == false)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Only pdf, jpeg and jpg File Format is Allowed in Commitee Upload. Please check file " + FileCommte.PostedFile.FileName + ".');", true);
                    return false;
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('File cannot be uploaded...Size should be less than " + Uploadinmb + " MB in Commitee Upload. ');", true);
                return false;
            }
        }


        //Added by Nithya 09/06/2017
        if (Session["userrole"].ToString() != "PreAuthorizer")
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Invalid login. Please logout and try again.');", true);
            return false;
        }

        if (txtpname.Value.Trim().Length < 3)
        {
            MessageLBL.Text = "Please Enter Patient Name.";
            return false;
        }
        //else if (txtage.Value.Trim().Length < 1)
        //{
        //    MessageLBL.Text = "Please Enter Age.";
        //    return false;
        //}
        //else if (DDLtpaZone.SelectedIndex < 1)
        //{
        //    MessageLBL.Text = "Please Select TPA Zone.";
        //    return false;
        //}


        if (txtAttendeeName.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtAttendeeName.Text.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Attendee Name.";
            return false;
        }
        if (txtReferredHospital.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtReferredHospital.Text.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Referred Hospital.";
            return false;
        }
        if (txtPatinetHCvillage.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtPatinetHCvillage.Text.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Patient village.";
            return false;
        }
        if (txtailment.Value.Trim().Length < 3)
        {
            MessageLBL.Text = "Please Enter Admission Ailment.";
            return false;
        }
        if (txtailment.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtailment.Value.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Admission Ailment.";
            return false;
        }
        if (ddlinjurycategory.SelectedIndex == 0) //Added by vikaaash on 16/12/2021
        {
            MessageLBL.Text = "Please Select Patient Injury Category";
            return false;
        }
        if (txtdofpail.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtdofpail.Value.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Duration of Present Ailment.";
            return false;
        }
        if (txtehistory.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtehistory.Value.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Past History of Present Ailment.";
            return false;
        }
        if (txtcfinding.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtcfinding.Value.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Relevant Clinical Findings.";
            return false;
        }
        if (TxtComplication.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtComplication.Text.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Chronic/ Pre-Existing Disease/ Operation.";
            return false;
        }
        if (txtpdiagnosis1.Text.Trim().Length < 3)
        {
            MessageLBL.Text = "Please Enter Diagnosis.";
            return false;
        }
        if (txtpdiagnosis1.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtpdiagnosis1.Text.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Diagnosis.";
            return false;
        }
        if (txtpdiagnosis2.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtpdiagnosis2.Text.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Diagnosis2.";
            return false;
        }
        if (TxtICD1.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtICD1.Text.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Diagnosis ICD Code.";
            return false;
        }
        if (TxtICD2.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtICD2.Text.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Diagnosis ICD Code2.";
            return false;
        }
        if (rbtnTreatementType.SelectedValue.Equals("M"))
        {
            if (txtmedical.Value.Trim().Length < 3)
            {
                MessageLBL.Text = "Please Enter Medical Management.";
                txtmedical.Focus();
                return false;
            }
        }
        else if (rbtnTreatementType.SelectedValue.Equals("S"))
        {
            if (txtsmanage.Value.Trim().Length < 3)
            {
                MessageLBL.Text = "Please Enter Surgical Management.";
                txtsmanage.Focus();
                return false;
            }
        }
        if (txtinvest.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtinvest.Value.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Investigations.";
            return false;
        }
        if (TxtCPT1.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtCPT1.Text.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Investigations ICD 10 PCS Code.";
            return false;
        }
        if (txtintensive.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtintensive.Value.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Intensive Care.";
            return false;
        }
        if (TxtCPT2.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtCPT2.Text.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Intensive Care ICD 10 PCS Code.";
            return false;
        }
        if (txtmedical.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtmedical.Value.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Medical Management.";
            return false;
        }
        if (TxtCPT3.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtCPT3.Text.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Medical Management ICD 10 PCS Code.";
            return false;
        }
        if (txtsmanage.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtsmanage.Value.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Surgical Management.";
            return false;
        }
        if (TxtCPT4.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtCPT4.Text.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Surgical Management ICD 10 PCS Code.";
            return false;
        }
        if (txtprothers.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtprothers.Value.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Other Treatments.";
            return false;
        }
        if (TxtCPT5.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtCPT5.Text.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Other Treatments ICD 10 PCS Code.";
            return false;
        }
        if (txtBP.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtBP.Text.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Clinical Findings BP.";
            return false;
        }
        if (Txtpulse.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(Txtpulse.Text.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Clinical Findings Pulse.";
            return false;
        }
        if (txtCVS.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtCVS.Text.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Clinical Findings C.V.S.";
            return false;
        }
        if (txtPA.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtPA.Text.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Clinical Findings P.A.";
            return false;
        }
        if (txtRS.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtRS.Text.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Clinical Findings R.S.";
            return false;
        }
        if (TxtCNS.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtCNS.Text.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Clinical Findings CNS.";
            return false;
        }
        if (txtTemperature.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtTemperature.Text.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Clinical Findings Temperature.";
            return false;
        }
        if (txtHT.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtHT.Text.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Pre-Existing Diseases Hyper Tension.";
            return false;
        }
        if (txtDiabetic.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtDiabetic.Text.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Pre-Existing Diseases Diabetes.";
            return false;
        }
        if (txtHeart.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtHeart.Text.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Pre-Existing Diseases Heart.";
            return false;
        }
        if (txtcopd.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtcopd.Text.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Pre-Existing Diseases COPD.";
            return false;
        }
        if (txtstd.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtstd.Text.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Pre-Existing Diseases S.T.D./HIV.";
            return false;
        }
        if (txtAsthama.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtAsthama.Text.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Pre-Existing Diseases Asthama.";
            return false;
        }
        if (TxtEpilepsy.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtEpilepsy.Text.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Pre-Existing Diseases Epilepsy.";
            return false;
        }
        if (TxtCancer.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtCancer.Text.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Pre-Existing Diseases Cancer.";
            return false;
        }
        if (TxtArthritis.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtArthritis.Text.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Pre-Existing Diseases Arthritis.";
            return false;
        }
        if (txtDiseases.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtDiseases.Text.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Pre-Existing Diseases Other Diseases.";
            return false;
        }
        if (txtAlcoholDrug.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtAlcoholDrug.Text.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Alcohol/Drugs Intoxication.";
            return false;
        }
        if (TxtSmoking.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtSmoking.Text.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Smoking History.";
            return false;
        }
        if (txtg.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtg.Value.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Maternity Details G.";
            return false;
        }
        if (txtp.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtp.Value.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Maternity Details P.";
            return false;
        }
        if (txtl.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtl.Value.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Maternity Details L.";
            return false;
        }
        if (txta.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txta.Value.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Maternity Details A.";
            return false;
        }
        if (txtlmp.Value.Length > 0 && !objHelperBAL.checkDate(txtlmp.Value.Trim()))
        {
            MessageLBL.Text = "Maternity Details LMP [dd/mm/yyyy] Date format is wrong.";
            return false;
        }
        if (txtedd.Value.Length > 0 && !objHelperBAL.checkDate(txtedd.Value.Trim()))
        {
            MessageLBL.Text = "Maternity Details EDD [dd/mm/yyyy] Date format is wrong.";
            return false;
        }
        if (txtinjuri.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtinjuri.Value.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Cause of Injury.";
            return false;
        }
        if (txtinjurydate.Text.Length > 0 && !objHelperBAL.checkDate(txtinjurydate.Text.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Date of Accident [dd/mm/yyyy].";
            return false;
        }
        if (txtFromDate.Value.Trim().Length < 3)
        {
            MessageLBL.Text = "Please Enter Admission Date";
            return false;
        }
        if (txtFromDate.Value.Length > 0 && !objHelperBAL.checkDate(txtFromDate.Value.Trim()))
        {
            MessageLBL.Text = "Admission Date format is wrong.";
            return false;
        }
        if (txtToDate.Value.Trim().Length < 3)
        {
            MessageLBL.Text = "Please Enter Discharge Date";
            return false;
        }
        if (txtToDate.Value.Length > 0 && !objHelperBAL.checkDate(txtToDate.Value.Trim()))
        {
            MessageLBL.Text = "Discharge Date format is wrong.";
            return false;
        }
        if (TxtRoomType.Value.Trim().Length < 1) //remove else by Nithya on 26/8/2014
        {
            MessageLBL.Text = "Please Enter Room Type";
            return false;
        }
        if (TxtRoomType.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtRoomType.Value.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Room Type.";
            return false;
        }
        if (TxtRoomNo.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtRoomNo.Text.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Room No.";
            return false;
        }
        if (TxtBedNo.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtBedNo.Text.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Bed No.";
            return false;
        }
        if (TxtDocName.Text.Trim().Length < 3) //remove else by Nithya on 26/8/2014
        {
            MessageLBL.Text = "Please Enter Doctor Name.";
            return false;
        }
        if (TxtDocName.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtDocName.Text.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Treating Doctor (Dr).";
            return false;
        }
        if (ddlDocDesign.SelectedIndex == 0) //Added by Nithya on 02/03/2017
        {
            MessageLBL.Text = "Please Select Doctor Designation.";
            return false;
        }
        if (txtExpectedDateSurgery.Value.Length > 0 && !objHelperBAL.checkDate(txtExpectedDateSurgery.Value.Trim()))
        {
            MessageLBL.Text = "Expected Date of Surgery Date format is wrong.";
            return false;
        }
        if (rbtnTreatementType.SelectedValue.ToLower() == "s")
        {
            DateTime surDate;
            string surformat = "dd/MM/yyyy";
            string surDateFormated = txtExpectedDateSurgery.Value.Trim();
            if (DateTime.TryParseExact(surDateFormated, surformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out surDate))
            {
            }
            DateTime admDate;
            string admformat = "dd/MM/yyyy";
            string admDateFormated = txtFromDate.Value;
            if (DateTime.TryParseExact(admDateFormated, admformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out admDate))
            {
            }
            DateTime disDate;
            string disformat = "dd/MM/yyyy";
            string disDateFormated = txtToDate.Value.Trim();
            if (DateTime.TryParseExact(disDateFormated, disformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out disDate))
            {
            }

            if (surDate < admDate || surDate > disDate)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Date of surgery should be between Date of Admission and Date of Discharge.');", true);
                return false;
            }
        }
        if (txtdphone.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtdphone.Value.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Doctor's Phone No.";
            return false;
        }
        if (txtregno.Value.Trim().Length < 3)
        {
            MessageLBL.Text = "Please Enter Doctor Registration No.";
            txtregno.Focus();
            return false;
        }
        if (txtregno.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtregno.Value.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Doctor Registration No.";
            return false;
        }

        if (TxtDocName.Text.Trim().Length < 3) //remove else by Nithya on 26/8/2014
        {
            MessageLBL.Text = "Please Enter Doctor Name 1";
            return false;
        }
        if (TxtDocName.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtDocName.Text.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Treating Doctor (Dr) 1";
            return false;
        }
        if (ddlDocDesign.SelectedIndex == 0) //Added by Nithya on 02/03/2017
        {
            MessageLBL.Text = "Please Select Doctor Designation 1";
            return false;
        }

        if (txtregno.Value.Trim().Length < 3)
        {
            MessageLBL.Text = "Please Enter Doctor Registration No 1";
            txtregno.Focus();
            return false;
        }
        if (txtregno.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtregno.Value.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Doctor Registration No 1";
            return false;
        }

        if (txtdphone.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtdphone.Value.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Doctor's Phone No 1";
            return false;
        }


        if (TxtDocName2.Text.Trim().Length > 0 || txtregno2.Value.Trim().Length > 0 || ddlDocDesign2.SelectedIndex != 0)
        {
            if (TxtDocName2.Text.Trim().Length < 3) //remove else by Nithya on 26/8/2014
            {
                MessageLBL.Text = "Please Enter Treating Doctor Name2.";
                return false;
            }
            if (TxtDocName2.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtDocName2.Text.Trim()))
            {
                MessageLBL.Text = specialCharError + " in Treating Doctor2 (Dr).";
                return false;
            }
            if (ddlDocDesign2.SelectedIndex == 0) //Added by Nithya on 02/03/2017
            {
                MessageLBL.Text = "Please Select Doctor Designation 2.";
                return false;
            }
            if (txtregno2.Value.Trim().Length < 3)
            {
                MessageLBL.Text = "Please Enter Doctor Registration No 2.";
                txtregno2.Focus();
                return false;
            }
            if (txtregno2.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtregno2.Value.Trim()))
            {
                MessageLBL.Text = specialCharError + " in Doctor Registration No 2.";
                return false;
            }
        }
        if (txtdphone2.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtdphone2.Value.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Doctor's Phone No 2.";
            return false;
        }

        if (TxtDocName3.Text.Trim().Length > 0 || txtregno3.Value.Trim().Length > 0 || ddlDocDesign3.SelectedIndex != 0)
        {
            if (TxtDocName3.Text.Trim().Length < 3) //remove else by Nithya on 26/8/2014
            {
                MessageLBL.Text = "Please Enter Treating Doctor Name3.";
                return false;
            }
            if (TxtDocName3.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtDocName3.Text.Trim()))
            {
                MessageLBL.Text = specialCharError + " in Treating Doctor3 (Dr).";
                return false;
            }
            if (ddlDocDesign3.SelectedIndex == 0) //Added by Nithya on 02/03/2017
            {
                MessageLBL.Text = "Please Select Doctor Designation 3.";
                return false;
            }
            if (txtregno3.Value.Trim().Length < 3)
            {
                MessageLBL.Text = "Please Enter Doctor Registration No 3.";
                txtregno3.Focus();
                return false;
            }
            if (txtregno3.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtregno3.Value.Trim()))
            {
                MessageLBL.Text = specialCharError + " in Doctor Registration No 3.";
                return false;
            }
        }
        if (txtdphone3.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtdphone3.Value.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Doctor's Phone No 3.";
            return false;
        }

        if (txtICUStay.Value.Trim().Length > 0 && !objHelperBAL.checkNumeric(txtICUStay.Value.Trim()))
        {
            MessageLBL.Text = "Please Enter Duration of stay in ICU (Days)  in Numbers.";
            return false;
        }
        if (txtRoomStay.Value.Trim().Length > 0 && !objHelperBAL.checkNumeric(txtRoomStay.Value.Trim()))
        {
            MessageLBL.Text = "Please Enter Duration of Stay in Room (Days) in Numbers.";
            return false;
        }
        if (txtdurstay.Value.Trim().Length > 0 && !objHelperBAL.checkNumeric(txtdurstay.Value.Trim()))
        {
            MessageLBL.Text = "Please Enter Total Duration of Stay (Days) in Numbers.";
            return false;
        }
        if ((TxtPackage.Text.Trim().Length < 3) || (TxtPackage.Text.Trim() == "Enter at least 3 Character of Package Name"))
        {
            MessageLBL.Text = "Please Enter the Treatment/Procedure Package1.";
            return false;
        }
        Session["txtPackage_Count"] = txtPackage_Count.SelectedValue;
        TextBox[] txtPackage = new TextBox[] { TxtPackage, TxtPackage1, TxtPackage2, TxtPackage3, TxtPackage4, TxtPackage5, TxtPackage6, TxtPackage7, TxtPackage8, TxtPackage9, TxtPackage10, TxtPackage11, TxtPackage12, TxtPackage13, TxtPackage14, TxtPackage15, TxtPackage16, TxtPackage17, TxtPackage18, TxtPackage19 };
        DropDownList[] txtPkgCnt = new DropDownList[] { txtPackage_Count, txtPackage1_Count, txtPackage2_Count, txtPackage3_Count, txtPackage4_Count, txtPackage5_Count, txtPackage6_Count, txtPackage7_Count, txtPackage8_Count, txtPackage9_Count, txtPackage10_Count, txtPackage11_Count, txtPackage12_Count, txtPackage13_Count, txtPackage14_Count, txtPackage15_Count, txtPackage16_Count, txtPackage17_Count, txtPackage18_Count, txtPackage19_Count };
        HtmlInputHidden[] hidNoOfStayCtrl = new HtmlInputHidden[] { hidPackage_NoofStay, hidPackage1_NoofStay, hidPackage2_NoofStay, hidPackage3_NoofStay, hidPackage4_NoofStay, hidPackage5_NoofStay, hidPackage6_NoofStay, hidPackage7_NoofStay, hidPackage8_NoofStay, hidPackage9_NoofStay, hidPackage10_NoofStay, hidPackage11_NoofStay, hidPackage12_NoofStay, hidPackage13_NoofStay, hidPackage14_NoofStay, hidPackage15_NoofStay, hidPackage16_NoofStay, hidPackage17_NoofStay, hidPackage18_NoofStay, hidPackage19_NoofStay };
        TextBox[] PkgSubTotalCntrl = new TextBox[] { lblPackage_SubTotal, lblPackage1_SubTotal, lblPackage2_SubTotal, lblPackage3_SubTotal, lblPackage4_SubTotal, lblPackage5_SubTotal, lblPackage6_SubTotal, lblPackage7_SubTotal, lblPackage8_SubTotal, lblPackage9_SubTotal, lblPackage10_SubTotal, lblPackage11_SubTotal, lblPackage12_SubTotal, lblPackage13_SubTotal, lblPackage14_SubTotal, lblPackage15_SubTotal, lblPackage16_SubTotal, lblPackage17_SubTotal, lblPackage18_SubTotal, lblPackage19_SubTotal };
        HtmlInputHidden[] txtHidstayx = new HtmlInputHidden[] { txtHidstay, txtHidstay1, txtHidstay2, txtHidstay3, txtHidstay4, txtHidstay5, txtHidstay6, txtHidstay7, txtHidstay8, txtHidstay9, txtHidstay10, txtHidstay11, txtHidstay12, txtHidstay13, txtHidstay14, txtHidstay15, txtHidstay16, txtHidstay17, txtHidstay18, txtHidstay19 };
        for (int i = 0; i < txtPackage.Length; i++)
        {
            if (txtPackage[i].Text.Trim().Length > 0 && hidNoOfStayCtrl[i].Value.Trim().ToLower() == "yes")
            {
                int staycnt = 0;
                Int32.TryParse(txtHidstayx[i].Value.Trim(), out staycnt);

                if (txtHidstayx[i].Value == "0")
                {
                    txtPkgCnt[i].Enabled = false;
                    txtPkgCnt[i].Focus();
                    MessageLBL.Text = "Please Select No of stay.";
                    return false;
                }
                if (!(staycnt >= 1 && staycnt <= 14))
                {
                    MessageLBL.Text = "Please Enter No of stay should be 1 to 14.";
                    return false;
                }
            }
            else
            {
                if (txtPkgCnt[i].Items.FindByValue("0") != null)
                {
                    txtPkgCnt[i].ClearSelection();
                    txtPkgCnt[i].Items.FindByValue("0").Selected = true;
                }
            }
        }
        /*staytest
         *  package_count = txtPackage_Count.Text.Trim();
                    package_subtotal = lblPackage_SubTotal.Text.Trim();
                    package_noofstay_flag = hidPackage_NoofStay.Value.Trim();
         * */

        //if (TxtPackage.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtPackage.Text.Trim()))
        //{
        //    MessageLBL.Text = specialCharError + " in Package 1.";
        //    return false;
        //}
        //if (TxtPackage1.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtPackage1.Text.Trim()))
        //{
        //    MessageLBL.Text = specialCharError + " in Package 2.";
        //    return false;
        //}
        //if (TxtPackage2.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtPackage2.Text.Trim()))
        //{
        //    MessageLBL.Text = specialCharError + " in Package 3.";
        //    return false;
        //}
        //if (TxtPackage3.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtPackage3.Text.Trim()))
        //{
        //    MessageLBL.Text = specialCharError + " in Package 4.";
        //    return false;
        //}
        //if (TxtPackage4.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtPackage4.Text.Trim()))
        //{
        //    MessageLBL.Text = specialCharError + " in Package 5.";
        //    return false;
        //}
        if (txttcost.Value.Trim().Length > 0 && !objHelperBAL.checkNumeric(txttcost.Value.Trim()))
        {
            MessageLBL.Text = "Please Enter Treatment Cost in Numbers.";
            return false;
        }
        if (Txttcostwords.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(Txttcostwords.Text.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Cost (In Words).";
            return false;
        }
        if (txtcasheet.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtcasheet.Value.Trim()))
        {
            MessageLBL.Text = specialCharError + " in High Risk Consent Remarks.";
            return false;
        }
        if (txtCounselingRemarks.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtCounselingRemarks.Value.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Counseling Doctor Remarks.";
            return false;
        }
        if (txtRelatedRefNo.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtRelatedRefNo.Text.Trim()))
        {
            MessageLBL.Text = specialCharError + " in Earlier Related Preauth Ref. No.";
            return false;
        }

        if (txtdurstay.Value.Trim().Length > 0)
        {
            long icuDuratn, RoomDuration;
            if (txtICUStay.Value.Length > 0)
            {
                icuDuratn = Convert.ToInt64(txtICUStay.Value);
            }
            else
            {
                icuDuratn = 0;
            }
            if (txtRoomStay.Value.Length > 0)
            {
                RoomDuration = Convert.ToInt64(txtRoomStay.Value);
            }
            else
            {
                RoomDuration = 0;
            }
            if (icuDuratn >= RoomDuration)
            {
                maxDuration = icuDuratn;
            }
            else
            {
                maxDuration = RoomDuration;
            }
            if (maxDuration > Convert.ToInt64(txtdurstay.Value))
            {
                MessageLBL.Text = "Total Duration of Stay should be Greater than or Equal to Duration of stay in ICU or Room.";
                return false;
            }
        }

        else if (txttcost.Value.Trim().Length == 0)
        {
            if (hidHospRequest.Value != "CANCEL") //Added by Nithya on 21/4/2015 - canel with need more info
            {
                MessageLBL.Text = "Please Enter Treatment Cost.";
                return false;
            }
        }
        else if (!Int64.TryParse(txttcost.Value.Trim(), out result))
        {
            MessageLBL.Text = "Please Enter Treatment Cost in Numbers.";
            return false;
        }
        else if (Convert.ToInt64(txttcost.Value.Trim()) == 0)
        {
            MessageLBL.Text = "Please Enter Treatment Cost greater than zero.";
            return false;
        }
        else
        {
            if (txttpaid.Value.Trim().Length < 1)
            {
                if (txtpolno.Value.Trim().Length < 1)
                {
                    if (txtEmpID.Value.Trim().Length < 1)
                    {
                        MessageLBL.Text = "Please Enter Payer ID or Employee ID or Policy No.";
                        return false;
                    }
                    else
                    {
                        isempid = true;
                    }
                }

            }
        }
        //added by Nithya on 26/8/2014 - date validation
        if (txtFromDate.Value.Length > 5 && txtToDate.Value.Length > 5)
        {
            DateTime fromDate = objHelperDateUI.IndiaToUS(txtFromDate.Value);
            DateTime toDate = objHelperDateUI.IndiaToUS(txtToDate.Value);
            if (toDate.CompareTo((fromDate.AddYears(1))) == 1)
            {
                MessageLBL.Text = "Expected Discharge Date should be Greater Than Admission Date.";
                return false;
            }

            TxtMin.Text = TxtMin.Text.Trim().Length == 0 ? "0" : TxtMin.Text.Trim();
            TxtMin.Text = Convert.ToInt32(TxtMin.Text) < 0 ? "0" : TxtMin.Text;
            TxtMin.Text = Convert.ToInt32(TxtMin.Text) > 59 ? "59" : TxtMin.Text;

            //Admission Date format validation
            string format = "dd/MM/yyyy h:m tt";
            DateTime aDate;
            string addate = txtFromDate.Value.Trim() + " " + ddlhour.SelectedValue + ":" + TxtMin.Text.Trim() + " " + ddlampm.SelectedItem.Text;
            if (DateTime.TryParseExact(addate, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out aDate))
            {
            }
            else
            {
                MessageLBL.Text = "Admission Date format is wrong.";
                return false;
            }

            //Discharge Date format validation
            string dformat = "dd/MM/yyyy";
            DateTime dDate;
            string ddDate = txtToDate.Value.Trim();
            if (DateTime.TryParseExact(ddDate, dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out dDate))
            {
            }
            else
            {
                MessageLBL.Text = "Discharge Date format is wrong.";
                return false;
            }
        }
        if (txtFromDate.Value.Length > 5 && txtToDate.Value.Length > 5)
        {

            DateTime admDate;
            string admformat = "dd/MM/yyyy";
            string admDateFormated = txtFromDate.Value.Trim();
            if (DateTime.TryParseExact(admDateFormated, admformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out admDate))
            {
            }
            DateTime disDate;
            string disformat = "dd/MM/yyyy";
            string disDateFormated = txtToDate.Value.Trim();
            if (DateTime.TryParseExact(disDateFormated, disformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out disDate))
            {
            }
            if (disDate < admDate)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Discharge Date should be greater than Admission Date.');", true);
                return false;
            }

        }

        String pacakegename = TxtPackage.Text;
        if ((pacakegename.Length < 3) || (pacakegename == "Enter at least 3 Character of Package Name"))
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select atleast One Treatment/Procedure Package1.');", true);
            return false;
        }
        else
        {
            if (DdlPackageRate.SelectedIndex == 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Select Package Rate.');", true);
                return false;
            }
        }

        double result1 = 0;
        HtmlInputText[] BillAmnt = new HtmlInputText[] { txtdurstay, txtrrent, txtdfee, Txtdutydoctor, Txtnursingcharges, txticucharge, txtmedicine, txticharge, TxtSurgeonCharges, TxtAsstSurgeon, TxtAnesthesia, txtexpen, TxtImplantCharge, TxtConsumables, TxtBedsidecharges, txtothers };
        for (int i = 0; i < BillAmnt.Length; i++)
        {
            if (BillAmnt[i].Value.Trim().Length > 0)
            {
                if (!double.TryParse(BillAmnt[i].Value.Trim(), out result1))
                {
                    if (i == 0)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Duration of Stay (Days) in numbers.');", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Charges in numbers.');", true);
                    }
                    return false;
                }
            }
        }
        if (TxtDiet.Text.Trim().Length > 0)
        {
            if (!double.TryParse(TxtDiet.Text.Trim(), out result1))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Charges in numbers.');", true);
                return false;
            }
        }
        if (TxtMainMemIncome.Value.Trim().Length > 0)
        {
            if (!double.TryParse(TxtMainMemIncome.Value.Trim(), out result1))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Main Member Annual Income in numbers.');", true);
                return false;
            }
        }

        //Added by karthi on 28/04/2014 - upload video files
        FileUpload[] upfileControls = { File1, File2, File3, File4, File5, File6, File7, File8, File9, File10, File11, File12, File13, File14, File15, File16, File17, File18, File19, File20 };
        string updchkname = "";
        string refno = string.Empty;
        if (decRefno != null)
        {
            refno = decRefno.ToString().Trim();
        }
        for (int i = 0; i < 20; i++)
        {
            if (upfileControls[i].PostedFile != null)
            {
                updchkname = System.IO.Path.GetFileName(upfileControls[i].PostedFile.FileName);
                if (updchkname != "")
                {
                    //added by Karthick on 25-06-2015 - file upload validation same file name
                    for (int k = 0; k < 20; k++)
                    {
                        if (i != k && upfileControls[k].PostedFile != null)
                        {
                            if (upfileControls[i].PostedFile.FileName.ToLower().Equals(upfileControls[k].PostedFile.FileName.ToLower()))
                            {
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The fileName " + upfileControls[k].PostedFile.FileName + " contains dupliacte....');", true);
                                return false;
                            }
                        }
                    }
                    if (upfileControls[i].PostedFile.FileName.Length > upload_filelength)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The fileName " + upfileControls[i].PostedFile.FileName + " length should be less than or equal to " + upload_filelength + ". Please rename and upload....');", true);
                        return false;
                    }
                    // preauth draft
                    if (decreqtype == null && (lbFile1.Text.ToLower().Equals(objUnZipFile.ReplaceSpecialCharacters(refno.ToLower() + "_1_" + upfileControls[i].PostedFile.FileName.ToLower())) || lbFile2.Text.ToLower().Equals(objUnZipFile.ReplaceSpecialCharacters(refno.ToLower() + "_1_" + upfileControls[i].PostedFile.FileName.ToLower()))))
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The fileName already uploaded....');", true);
                        return false;
                    }
                    if ((upfileControls[i].PostedFile.ContentLength > 0) && (upfileControls[i].PostedFile.ContentLength < UploadFileMaxSize))
                    {
                        //string fileExt = System.IO.Path.GetExtension(upfileControls[i].PostedFile.FileName);
                        if (objUnZipFile.CheckFileExtension(upfileControls[i]) == false)
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Only pdf, jpg and jpeg File Format is Allowed. Please check file " + upfileControls[i].PostedFile.FileName + ".');", true);
                            return false;
                        }

                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('File cannot be uploaded...Size should be less than " + Uploadinmb + " MB.');", true);
                        return false;
                    }
                }
            }

        }
        if (decreqtype == null)
        {
            bool uploadflag = false;
            for (int i = 0; i < 20; i++)
            {
                if ((upfileControls[i].PostedFile != null) && (upfileControls[i].PostedFile.ContentLength > 3))
                {
                    uploadflag = true;
                }
            }
            if (uploadflag == false)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('please upload the file....');", true);
                return false;
            }
        }
        TextBox[] upfileRemarks = { txtremark1, txtremark2, txtremark3, txtremark4, txtremark5, txtremark6, txtremark7, txtremark8, txtremark9, txtremark10, txtremark11, txtremark12, txtremark13, txtremark14, txtremark15, txtremark16, txtremark17, txtremark18, txtremark19, txtremark20 };
        for (int i = 0; i < 20; i++)
        {
            if (upfileRemarks[i].Text.Trim().Length > 0 && upfileRemarks[i].Enabled == true)
            {
                if (upfileRemarks[i].Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(upfileRemarks[i].Text.Trim()))
                {
                    MessageLBL.Text = specialCharError + " in File Remarks " + (i + 1) + ".";
                    return false;
                }
            }
        }

        //Added by Nithya on 28/3/2014 - upload video files
        FileUpload[] VideofileControls = { FileVideo1, FileVideo2, FileVideo3, FileVideo4, FileVideo5 };
        string SaveVideoLocationDir = fBAL.getUploadPath("PREAUTH"); //added by Karthick on 15-12-2014 - file upload download
        for (int i = 0; i < 5; i++)
        {
            if (VideofileControls[i].Enabled == true) //check previous uploaded file
            {
                if (VideofileControls[i].PostedFile != null)
                {
                    FileVidArr[i] = System.IO.Path.GetFileName(VideofileControls[i].PostedFile.FileName);
                    if (FileVidArr[i] != "")
                    {
                        //added by Karthick on 01-07-2015 - file upload validation same file name
                        for (int k = 0; k < 5; k++)
                        {
                            if (i != k && VideofileControls[k].PostedFile != null)
                            {
                                if (VideofileControls[i].PostedFile.FileName.ToLower().Equals(VideofileControls[k].PostedFile.FileName.ToLower()))
                                {
                                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The video file " + VideofileControls[k].PostedFile.FileName + " contains dupliacte....');", true);
                                    return false;
                                }
                            }
                        }
                        if (VideofileControls[i].PostedFile.FileName.Length > upload_filelength)
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The fileName " + VideofileControls[i].PostedFile.FileName + " length should be less than or equal to " + upload_filelength + ". Please rename and upload....');", true);
                            return false;
                        }
                        // karthi added on 23-04-2014
                        FileVidArr[i] = objUnZipFile.ReplaceSpecialCharacters(FileVidArr[i]);
                        ////if (FileVidArr[i].Contains("&"))
                        ////{
                        ////    FileVidArr[i] = FileVidArr[i].Replace("&", "_");
                        ////}
                        ////if (FileVidArr[i].Contains("'"))
                        ////{
                        ////    FileVidArr[i] = FileVidArr[i].Replace("'", "_");
                        ////}
                        int hid = Convert.ToInt32(ViewState["historyid"]) + 1;
                        FileVidArr[i] = LBLRefId.Text + "_" + hid + "_" + FileVidArr[i];
                        if ((VideofileControls[i].PostedFile.ContentLength > 0) && (VideofileControls[i].PostedFile.ContentLength < VideoUploadFileMaxSize))
                        {
                            // karthi added on 28-04-2014
                            //string fileExt = System.IO.Path.GetExtension(VideofileControls[i].PostedFile.FileName);
                            if (objUnZipFile.CheckVideoExtension(VideofileControls[i]) == false)
                            {
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Only avi, flv, wmv, mp4, mkv, mpg and 3gp File Format is Allowed. Please check file " + VideofileControls[i].PostedFile.FileName + ".');", true);
                                return false;
                            }
                            string SaveLocation = SaveVideoLocationDir + FileVidArr[i];
                            VideofileControls[i].PostedFile.SaveAs(SaveLocation);
                        }
                        else
                        {
                            FileVidArr[i] = "";
                            ////ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('File cannot be uploaded...Sixe should be less than 15MB ..');", true);
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('File cannot be uploaded...Size should be less than " + VidUploadinmb + " MB.');", true);
                            return false;
                        }
                    }
                }
                else
                {
                    FileVidArr[i] = "";
                }
            }
        }
        //END
        HtmlInputText[] upfileVidRemarks = { txtVideoRemarks1, txtVideoRemarks2, txtVideoRemarks3, txtVideoRemarks4, txtVideoRemarks5 };
        for (int i = 0; i < 5; i++)
        {
            if (upfileVidRemarks[i].Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(upfileVidRemarks[i].Value.Trim()))
            {
                MessageLBL.Text = specialCharError + " in File Video Remarks " + (i + 1) + ".";
                return false;
            }
        }

        //Karthick Aadhar Card No on 09/04/2015
        if (!String.IsNullOrEmpty(Request.Form["txtAadharCardNo"]) && IsNumeric(Request.Form["txtAadharCardNo"].ToString()) == false)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter Aadhar CardNo in Numbers.');", true);
            return false;
        }
        else if (!String.IsNullOrEmpty(Request.Form["txtAadharCardNo"]) && Request.Form["txtAadharCardNo"].ToString().Length != 12)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter 12 digit Aadhar CardNo.');", true);
            return false;
        }

        if (isempid)
        {
            if (txtcorporate.Text.Trim().Length < 1)
            {
                MessageLBL.Text = "Please Enter Corporate.";
                return false;
            }
            else if (txtEmpName.Value.Trim().Length < 1)
            {
                MessageLBL.Text = "Please Enter Employee Name.";
                return false;
            }
            else if (DdlRelation.SelectedIndex < 1)
            {
                MessageLBL.Text = "Please Select Relation";
                return false;
            }
            else
            {
                return true;
            }
        }
        else
        {
            return true;
        }


    }
    public static bool IsNumeric(string checkvalue)
    {

        foreach (char c in checkvalue)
        {
            if (!char.IsDigit(c) && c != '.')
            {
                return false;
            }
        }

        return true;
    }
    private void ResetFields()
    {
        if (TxtHisMandatory.Value != "Y")
        {
            DdlProvider.ClearSelection();
            DDLtpaZone.ClearSelection();
            DdlInsComp.ClearSelection();
        }
        TxtVillage.Text = "";
        TxtMainMemIncome.Value = "";
        TxtPrmNum.Text = "";
        TxtPatOccupation.Value = "";
        TxtEmpOccupation.Value = "";
        TxtPhone.Value = "";
        TxtEmployerVillage.Text = "";
        TxtEmployerTaluk.Text = "";
        TxtEmployerDistrict.Text = "";


        DdlMembCategory.ClearSelection();
        txtpname.Value = "";
        txtmail.Value = "";
        txtmobile.Value = "";
        ddlsex.ClearSelection();
        txtcorporate.Text = "";
        txtEmpID.Value = "";
        txttpaid.Value = "";
        // TxtPhone.Text = "";
        TXTIPNum.Value = "";
        txtmobile.Value = "";
        txtcardtype.Text = "";
        txtpolno.Value = "";
        txtaddr.Value = "";
        txtmail.Value = "";
        txtEmpName.Value = "";
        //txtrelation.Value = "";
        DdlRelation.ClearSelection();
        txtage.Value = "";
        CityTB.Text = "";
        CountryTB.Text = "";
        PostalCodeTB.Text = "";

        txtailment.Value = "";
        ddlinjurycategory.ClearSelection();
        txtdofpail.Value = "";
        txtehistory.Value = "";
        txtcfinding.Value = "";
        txtpdiagnosis1.Text = "";
        txtpdiagnosis2.Text = "";
        txtinvest.Value = "";
        txtintensive.Value = "";
        txtmedical.Value = "";
        txtsmanage.Value = "";
        txtprothers.Value = "";
        txtFromDate.Value = "";
        txtToDate.Value = "";
        TxtRoomType.Value = "";
        TxtRoomNo.Text = "";
        TxtBedNo.Text = "";
        TxtDocName.Text = "";
        TxtDocName2.Text = "";
        TxtDocName3.Text = "";
        ddlDocDesign.Items.Clear();
        ddlDocDesign2.Items.Clear();
        ddlDocDesign3.Items.Clear();
        //TxtCGHSCardValidity.Text = "";             17/10/2011

        txtremark1.Text = "";
        txtremark2.Text = "";
        txtremark3.Text = "";
        txtremark4.Text = "";

        TxtPackage.Text = "";
        TxtSelrate.Value = "";
        TxtHidRebind.Value = "";
        DdlPackageRate.Items.Clear();

        TxtComplication.Text = "";
        TxtICD1.Text = "";
        TxtICD2.Text = "";
        TxtCPT1.Text = "";
        TxtCPT2.Text = "";
        TxtCPT3.Text = "";
        TxtCPT4.Text = "";
        TxtCPT5.Text = "";

        txtBP.Text = "";
        txtCVS.Text = "";
        txtPA.Text = "";
        txtRS.Text = "";

        txtHT.Text = "";
        txtDiabetic.Text = "";
        txtcopd.Text = "";
        txtAsthama.Text = "";
        txtHeart.Text = "";
        txtstd.Text = "";
        txtDiseases.Text = "";
        txtg.Value = "";
        txtp.Value = "";
        txtl.Value = "";
        txta.Value = "";
        txtlmp.Value = "";
        txtedd.Value = "";
        ddlexpected.ClearSelection();
        txtinjuri.Value = "";
        txtinjurydate.Text = "";
        txtdphone.Value = "";
        txtdphone2.Value = "";
        txtdphone3.Value = "";
        txtdurstay.Value = "";
        txtregno.Value = "";
        txtregno2.Value = "";
        txtregno3.Value = "";
        TxtImplantName.Text = "";
        txtrrent.Value = "";
        txtdfee.Value = "";

        txtmedicine.Value = "";
        txticharge.Value = "";
        txtexpen.Value = "";
        txtothers.Value = "";
        txttcost.Value = "";
        Txttcostwords.Text = "";
        HidCostWords.Value = "";
        txtcasheet.Value = "";
        txtAlcoholDrug.Text = "";


        DdlFamilyCardType.ClearSelection();
        DdlFamilyType.ClearSelection();
        // DdlVillage.ClearSelection();
        CBLAnesthesiaType.ClearSelection();
        CBLIllnessReasons.ClearSelection();

        Txtdutydoctor.Value = "";
        Txtnursingcharges.Value = "";
        txticucharge.Value = "";
        txtmedicine.Value = "";
        txticharge.Value = "";
        TxtSurgeonCharges.Value = "";
        TxtAsstSurgeon.Value = "";
        TxtAnesthesia.Value = "";
        txtexpen.Value = "";
        TxtImplantCharge.Value = "";
        TxtConsumables.Value = "";
        TxtDiet.Text = "";
        TxtBedsidecharges.Value = "";


        TxtPackage1.Text = "";
        TxtSelrate1.Value = "";
        TxtHidRebind1.Value = "";
        DdlPackageRat1.Items.Clear();

        TxtPackage2.Text = "";
        TxtSelrate2.Value = "";
        TxtHidRebind2.Value = "";
        DdlPackageRat2.Items.Clear();

        TxtPackage3.Text = "";
        TxtSelrate3.Value = "";
        TxtHidRebind3.Value = "";
        DdlPackageRat3.Items.Clear();

        TxtPackage4.Text = "";
        TxtSelrate4.Value = "";
        TxtHidRebind4.Value = "";
        DdlPackageRat4.Items.Clear();

        TxtCancer.Text = "";
        TxtEpilepsy.Text = "";
        TxtSmoking.Text = "";
        TxtArthritis.Text = "";

        TxtCNS.Text = "";
        Txtpulse.Text = "";
        RadEpilepsy.ClearSelection();
        RadEpilepsy.Items[2].Selected = true;

        RadArthritis.ClearSelection();
        RadArthritis.Items[2].Selected = true;

        RadCancer.ClearSelection();
        RadCancer.Items[2].Selected = true;

        rbPredis.ClearSelection();
        rbPredis.Items[2].Selected = true;
        rbHT.ClearSelection();
        rbHT.Items[2].Selected = true;

        rbDiabetic.ClearSelection();
        rbDiabetic.Items[2].Selected = true;
        rbHeart.ClearSelection();
        rbHeart.Items[2].Selected = true;
        rbCOPD.ClearSelection();
        rbCOPD.Items[2].Selected = true;
        rbSTD.ClearSelection();
        rbSTD.Items[2].Selected = true;
        rbAsthama.ClearSelection();
        rbAsthama.Items[2].Selected = true;
        rbDiseases.ClearSelection();
        rbDiseases.Items[2].Selected = true;
        rbDrugsIntox.ClearSelection();
        rbDrugsIntox.Items[1].Selected = true;
        RadioButtonList1.ClearSelection();
        RadioButtonList1.Items[1].Selected = true;
        rbDocCer.ClearSelection();
        rbDocCer.Items[1].Selected = true;

        TxtDistrict.Text = "";
        TxtState.Text = "";

    }

    private void fillZone()
    {
        ZoneBAL objZoneBAL = new ZoneBAL();
        DataTable zonedt = null;
        MasterVillageBAL objMasterVillageBAL = new MasterVillageBAL();
        MasterCardBAL objMasterCardBAL = new MasterCardBAL();
        FamilyMasterBAL objFamilyMasterBAL = new FamilyMasterBAL();
        try
        {
            DDLtpaZone.Items.Clear();
            Session["providercode"] = DdlProvider.SelectedValue;
            string payercode = DdlProvider.SelectedValue;
            if (Cache["AffZone"] == null)
            {
                objZoneBAL.GetAffZone();
            }
            zonedt = new DataTable();
            zonedt = (DataTable)Cache["AffZone"];
            bool zoneflag = false;
            int i = 0;
            DDLtpaZone.Items.Insert(i, "Select Payer Zone");
            DDLtpaZone.Items[i].Value = "0";

            foreach (DataRow row in zonedt.Rows)
            {
                if (row["PAYERCODE"].ToString().Equals(payercode))
                {
                    zoneflag = true;
                    string[] Zonename = row["ZONENAME"].ToString().Split('|');
                    for (i = 0; i < Zonename.Length; i++)
                    {
                        DDLtpaZone.Items.Insert(i + 1, Zonename[i]);
                        DDLtpaZone.Items[i + 1].Value = Zonename[i];
                    }
                    break;
                }
            }
            if (!zoneflag)
            {
                if (Application["TPAZONE"] == null)
                {
                    Application["TPAZONE"] = objZoneBAL.GetTPAZone();
                }
                zonedt = (DataTable)Application["TPAZONE"];
                DDLtpaZone.DataSource = zonedt;
                DDLtpaZone.DataTextField = Convert.ToString(zonedt.Columns[0]);
                DDLtpaZone.DataValueField = Convert.ToString(zonedt.Columns[0]);
                DDLtpaZone.DataBind();
                DDLtpaZone.Items.Insert(0, "Select Payer Zone");
                DDLtpaZone.Items[0].Value = "0";
            }

            string entitycode = payercode;
            string cachekey = entitycode + "EnablePayerVillage";
            DataTable dt = new DataTable();
            if (Cache[cachekey] == null)
            {
                objMasterVillageBAL.GetPayerVillage(entitycode);
            }
            string villageenable = Convert.ToString(Cache[cachekey]);
            if (villageenable == "Y")
            {
                TxtVillage.Visible = true;
                TR_Village.Visible = true;
            }
            else
            {
                TxtVillage.Visible = false;
                TR_Village.Visible = false;
            }

            bool flag = false;

            cachekey = entitycode + "EnablePayerCardType";
            if (Cache[cachekey] == null)
            {
                objMasterCardBAL.GetCardType(entitycode);
            }
            string cardtypeenable = Convert.ToString(Cache[cachekey]);
            if (cardtypeenable == "Y")
            {
                DdlFamilyCardType.Visible = true;
                TR_familyType.Visible = true;
                flag = true;
                cachekey = entitycode + "_PayerCardType";
                if (Cache[cachekey] == null)
                {
                    objMasterCardBAL.GetCardType(entitycode);
                }
                dt = (DataTable)Cache[cachekey];
                DdlFamilyCardType.DataSource = dt;
                DdlFamilyCardType.DataTextField = Convert.ToString(dt.Columns[1]);
                DdlFamilyCardType.DataValueField = Convert.ToString(dt.Columns[0]);
                DdlFamilyCardType.DataBind();

                DdlFamilyCardType.Items.Insert(0, "Select CardType");
                DdlFamilyCardType.Items[0].Value = "0";

            }
            else
            {
                DdlFamilyCardType.Visible = false;
            }

            cachekey = entitycode + "EnablePayerFamilyType";
            if (Cache[cachekey] == null)
            {
                objFamilyMasterBAL.GetFamilyType(entitycode);
            }
            cardtypeenable = Convert.ToString(Cache[cachekey]);
            if (cardtypeenable == "Y")
            {
                DdlFamilyType.Visible = true;
                TR_familyType.Visible = true;
                flag = true;
                cachekey = entitycode + "_PayerFamilyType";
                if (Cache[cachekey] == null)
                {
                    objFamilyMasterBAL.GetFamilyType(entitycode);
                }
                dt = (DataTable)Cache[cachekey];
                DdlFamilyType.DataSource = dt;
                DdlFamilyType.DataTextField = Convert.ToString(dt.Columns[1]);
                DdlFamilyType.DataValueField = Convert.ToString(dt.Columns[0]);
                DdlFamilyType.DataBind();

                DdlFamilyType.Items.Insert(0, "Select Family Type");
                DdlFamilyType.Items[0].Value = "0";
            }
            else
            {
                DdlFamilyType.Visible = false;
            }

            if (flag == false)
            {
                TR_familyType.Visible = false;
            }

            //Fill Treating Doctor Designation by Nithya on 29/03/2017
            DataTable drDT = objHelperBAL.getMasterTypeDate(payercode, "H", "TDD");
            if (drDT.Rows.Count > 0)
            {
                ddlDocDesign.DataSource = drDT;
                ddlDocDesign.DataTextField = Convert.ToString(drDT.Columns["MASTER_TYPE_DATA"]);
                ddlDocDesign.DataValueField = Convert.ToString(drDT.Columns["MASTER_TYPE_DATA"]);
                ddlDocDesign.DataBind();
                ddlDocDesign.Items.Insert(0, "Select");

                ddlDocDesign2.DataSource = drDT;
                ddlDocDesign2.DataTextField = Convert.ToString(drDT.Columns["MASTER_TYPE_DATA"]);
                ddlDocDesign2.DataValueField = Convert.ToString(drDT.Columns["MASTER_TYPE_DATA"]);
                ddlDocDesign2.DataBind();
                ddlDocDesign2.Items.Insert(0, "Select");


                ddlDocDesign3.DataSource = drDT;
                ddlDocDesign3.DataTextField = Convert.ToString(drDT.Columns["MASTER_TYPE_DATA"]);
                ddlDocDesign3.DataValueField = Convert.ToString(drDT.Columns["MASTER_TYPE_DATA"]);
                ddlDocDesign3.DataBind();
                ddlDocDesign3.Items.Insert(0, "Select");
            }
            else
            {
                ddlDocDesign.Items.Insert(0, "Select");
                ddlDocDesign2.Items.Insert(0, "Select");
                ddlDocDesign3.Items.Insert(0, "Select");
            }
        }
        finally
        {
            objFamilyMasterBAL = null;
            objMasterCardBAL = null;
            objMasterVillageBAL = null;
            if (zonedt != null)
            {
                zonedt.Dispose();
            }
            objZoneBAL = null;
        }
    }

    private void GetAffiliatedProvider()
    {
        DataTable AffInsDT = null;
        DataTable getAffTPAdT = null;
        objNewEntityBAL = new NewEntityBAL();
        try
        {

            string entitycode = Session["entitycode"].ToString();
            string keyEntityCodeCahe = entitycode + "_AFF";

            if (Cache[keyEntityCodeCahe] == null)
            {
                string selectQuery = "select tpacode,tpaname from mastertpa where tpacode in(select tpacode from affiliation where hospcode='" + entitycode + "')";
                getAffTPAdT = objNewEntityBAL.getaffTPA(entitycode);
                Cache.Insert(keyEntityCodeCahe, getAffTPAdT, null, DateTime.MaxValue, TimeSpan.FromMinutes(25));

            }
            getAffTPAdT = new DataTable();
            getAffTPAdT = (DataTable)Cache[keyEntityCodeCahe];
            DdlProvider.DataSource = getAffTPAdT;
            DdlProvider.DataTextField = Convert.ToString(getAffTPAdT.Columns[1]);
            DdlProvider.DataValueField = Convert.ToString(getAffTPAdT.Columns[0]);
            DdlProvider.DataBind();
            DdlProvider.Items.Insert(0, "Select TPA");
            DdlProvider.Items[0].Value = "0";

            string TPACodeY = "";

            if (decTPACodeY != null)
            {
                TPACodeY = Convert.ToString(decTPACodeY);

                if (DdlProvider.Items.FindByValue(TPACodeY) != null)
                {
                    DdlProvider.ClearSelection();
                    DdlProvider.Items.FindByValue(TPACodeY).Selected = true;
                    DdlProvider.Enabled = false;
                    fillZone();
                }
            }
            else
            {
                TPACodeY = DdlProvider.SelectedItem.Value.ToString();
            }

            AffInsDT = new DataTable();
            if (TPACodeY.Length > 2)
            {
                string cachekey = TPACodeY + "EnablePayerInsuranceAff";

                if (Cache[cachekey] == null)
                {
                    objNewEntityBAL.GetPayerInsuranceAff(TPACodeY);
                }
                string cardtypeenable = Convert.ToString(Cache[cachekey]);
                if (cardtypeenable == "Y")
                {
                    cachekey = TPACodeY + "_PayerInsuranceAff";
                    if (Cache[cachekey] == null)
                    {
                        objNewEntityBAL.GetPayerInsuranceAff(TPACodeY);
                    }

                    AffInsDT = (DataTable)Cache[cachekey];
                }
            }

            if (Application["AllInsuranceCompany"] == null)
            {
                Application["AllInsuranceCompany"] = objNewEntityBAL.GetALLInsuranceCompany();
            }

            if (AffInsDT.Rows.Count > 0)
            {
                getAffTPAdT = AffInsDT;
            }
            else
            {
                getAffTPAdT = (DataTable)Application["AllInsuranceCompany"];
            }
            DdlInsComp.DataSource = getAffTPAdT;
            DdlInsComp.DataTextField = getAffTPAdT.Columns[1].ToString();
            DdlInsComp.DataValueField = getAffTPAdT.Columns[0].ToString();
            DdlInsComp.DataBind();
            DdlInsComp.Items.Insert(0, "Select Insurance Co.");
            if (decInscompcodeY != null)
            {
                string InscompcodeY = Convert.ToString(decInscompcodeY);
                if (DdlInsComp.Items.FindByValue(InscompcodeY) != null)
                {
                    DdlInsComp.ClearSelection();
                    DdlInsComp.Items.FindByValue(InscompcodeY).Selected = true;
                    //DdlInsComp.Enabled = false;
                }
            }
        }
        finally
        {
            if (getAffTPAdT != null) getAffTPAdT.Dispose();
            if (AffInsDT != null) AffInsDT.Dispose();
            objNewEntityBAL = null;
        }
    }

    private bool Check_PackageRateAvailable(string payercode, string providercode)
    {
        objPackageBAL = new PackageBAL();
        bool flag = false;
        try
        {
            flag = objPackageBAL.Check_PackageRateAvailable(payercode, providercode);
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            MessageLBL.Text = Err_Text;
            appErr.Err_Log_Write("Check_PackageRateAvailable ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            MessageLBL.Text = Err_Text;
            appErr.Err_Log_Write("Check_PackageRateAvailable ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team");
        }
        finally
        {
            objPackageBAL = null;
        }
        return flag;
    }

    private void DisableLiasonOfficeControl()
    {
        #region Enable use RTA
        txtpname.Attributes.Remove("disabled");
        txtDateOfBirth.Attributes.Remove("disabled");
        ddlsex.Enabled = true;
        DdlProvider.Enabled = true;
        #endregion
        //txtpname.Disabled = true;
        txtcorporate.Enabled = false;
        txtage.Disabled = true;
        DDlage.Enabled = false;

        //ddlsex.Enabled = false;
        txtEmpName.Disabled = true;
        // DdlProvider.Enabled = false;
        DDLtpaZone.Enabled = false;

        txtEnrolmentTypeDesc.Disabled = true; //Added by Nithya on 19/11/2014 - enrolment type

        txtpolno.Disabled = true;
        txttpaid.Disabled = true;
        DdlMembCategory.Enabled = false;
        DdlRelation.Enabled = false;

        txtcardtype.Enabled = false;
        txtEmpID.Disabled = true;
        txtCardIssueDate.Disabled = true;
        TxtPrmNum.Enabled = false;

        txtDateReportingNWH.Disabled = true;
        ddlMaritalStatus.Enabled = false;
        ddlChildYesNo.Enabled = false;
        //txtDateOfBirth.Disabled = true;

        TxtPatOccupation.Disabled = true;
        TxtEmpOccupation.Disabled = true;
        TxtPhone.Disabled = true;
        TxtMainMemIncome.Disabled = true;

        txtmobile.Disabled = true;
        TXTIPNum.Disabled = true;
        DdlFamilyType.Enabled = false;
        DdlFamilyCardType.Enabled = false;

        txtaddr.Disabled = true;
        txtmail.Disabled = true;
        TxtVillage.Enabled = false;
        CityTB.Enabled = false;

        TxtDistrict.Enabled = false;
        TxtState.Enabled = false;
        CountryTB.Enabled = false;
        PostalCodeTB.Enabled = false;

        TxtEmployerVillage.Enabled = false;
        TxtEmployerTaluk.Enabled = false;
        DdlInsComp.Enabled = false;
        TxtEmployerDistrict.Enabled = false;

        ddlReferrer.Enabled = false;
        txtreferaldate.Disabled = true;
        TxtReferalId.Enabled = false;
        txtReferrerRemarks.Enabled = false;
        //Added by Karthick Aadhar Card No on 19/01/2015
        txtAadharCardNo.Enabled = false;
        txtpatientOrgin.Enabled = false;
    }

    private void PreauthLiasonOfficerInfo(string refno, bool IsEmergency)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            ObjPreAuthBAL = new PreAuthBAL();
            dt = ObjPreAuthBAL.PreauthLiasonOfficerInfo(refno, IsEmergency);
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                LBLRefId.Text = refno;
                txtpname.Value = dr["PATIENT_NAME"].ToString();
                txttpaid.Value = dr["TA_URN"].ToString();
                txtage.Value = dr["AGE"].ToString();
                txtpatientOrgin.Text = dr["ORGIN_RTA"].ToString();
                string gender = dr["GENDER"].ToString();
                if (dr["GENDER"].ToString() == "M")
                    ddlsex.Items.FindByText("Male").Selected = true;
                else if (dr["GENDER"].ToString() == "F")
                    ddlsex.Items.FindByText("Female").Selected = true;
                else
                    ddlsex.Items.FindByText("Transgender").Selected = true;
                if (dr["AGE_Time"].ToString().Length > 0)
                {
                    DDlage.Items.FindByValue(dr["AGE_Time"].ToString()).Selected = true;
                }

                if (gender.Equals("M"))
                {
                    TRMAT0.Visible = false;
                    TRMAT1.Visible = false;
                    TRMAT2.Visible = false;
                    TRMAT3.Visible = false;
                }

                //Added by Nithya on 19/11/2014 - enrolmentType
                if (!String.IsNullOrEmpty(dr["EnrolmentType"].ToString()))
                {
                    hidEnrolmentType.Value = dr["EnrolmentType"].ToString();
                    txtEnrolmentTypeDesc.Value = dr["EnrolementTypeDescDisp"].ToString();
                }
                else
                {
                    hidEnrolmentType.Value = "0";
                    txtEnrolmentTypeDesc.Value = "None";
                }
                //Added by Nithya on 27/12/2018 - pmjay flag
                if (!String.IsNullOrEmpty(dr["PmjayFlag"].ToString()))
                {
                    hidPmjayFlag.Value = dr["PmjayFlag"].ToString();
                    lblPmjayFlag.Text = dr["PmjayFlagDescDisp"].ToString();
                }
                else
                {
                    hidPmjayFlag.Value = "0";
                    lblPmjayFlag.Text = "NOT MAPPED";
                }

                //Added by Nithya on 10/01/2018 - Aadhaar Seeding
                lblAadhaarSeeding.Text = dr["AADHAARSEEDING"].ToString() == "Y" ? "Yes" : "No";
                hidAadhaarSeeding.Value = dr["AadhaarSeeding"].ToString();
                txtEmpName.Value = dr["FAMILY_HEAD_NAME"].ToString();
                DdlProvider.ClearSelection();
                DdlProvider.Items.FindByValue(Convert.ToString(dr["TPA_CODE"])).Selected = true;
                string TPACodeY = Convert.ToString(dr["TPA_CODE"]);
                CustomizeLabelText(TPACodeY);
                fillZone();
                DDLtpaZone.SelectedItem.Text = Convert.ToString(dr["PAYER_ZONE"]);
                txtpolno.Value = Convert.ToString(dr["FAMILY_CARD_NO"]);

                DdlMembCategory.SelectedItem.Text = Convert.ToString(dr["CASTE"]);
                DdlRelation.ClearSelection();
                if (dr["RELATION_WITH_HEAD"].ToString().Length > 2)
                {
                    DdlRelation.Items.FindByText(Convert.ToString(dr["RELATION_WITH_HEAD"])).Selected = true;
                }
                txtCardIssueDate.Value = Convert.ToString(dr["CARD_ISSUE_DATE"]);
                txtDateReportingNWH.Value = Convert.ToString(dr["DATE_REPORTING_NWH"]);

                ddlChildYesNo.ClearSelection();
                if (dr["IS_CHILD"].ToString() == "1" || dr["IS_CHILD"].ToString() == "True")
                    ddlChildYesNo.Items.FindByValue("Y").Selected = true;
                else
                    ddlChildYesNo.Items.FindByValue("N").Selected = true;
                txtDateOfBirth.Value = Convert.ToString(dr["DATE_OF_BIRTH"]);
                txtmobile.Value = Convert.ToString(dr["MOBILE"]);
                ddlMaritalStatus.ClearSelection();
                ddlMaritalStatus.SelectedItem.Text = Convert.ToString(dr["MARITAL_STATUS"]);

                TXTIPNum.Value = Convert.ToString(dr["PATIENT_IP_NO"]);
                txtaddr.Value = Convert.ToString(dr["ADDRESS"]);
                txtmail.Value = Convert.ToString(dr["EMAIL"]);
                TxtVillage.Text = Convert.ToString(dr["PATIENT_VILLAGE"]);

                TxtDistrict.Text = Convert.ToString(dr["PATIENT_DISTRICT"]);
                TxtState.Text = Convert.ToString(dr["PATIENT_STATE"]);
                PostalCodeTB.Text = Convert.ToString(dr["PINCODE"]);
                DdlInsComp.ClearSelection();
                if (dr["INSURANCE_COMP_CODE"].ToString().Trim().Length > 0)
                {
                    DdlInsComp.Items.FindByValue(dr["INSURANCE_COMP_CODE"].ToString()).Selected = true;
                }

                CityTB.Text = Convert.ToString(dr["PATIENT_TALUK"]);
                CountryTB.Text = dr["PATIENT_COUNTRY"].ToString();

                //Added By Nithya on 22-04-2014 : Health Camp
                int attendeeID = 0;
                if (dr["HCAttendeeId"].ToString().Length > 0)
                {
                    attendeeID = Convert.ToInt32(dr["HCAttendeeId"].ToString());
                }
                if (attendeeID > 0)
                {
                    ddlReferrer.SelectedItem.Text = Convert.ToString(dr["REFERAL_TYPE"]);
                    txtreferaldate.Value = dr["DATE_OF_REFERAL"].ToString();
                    TxtReferalId.Text = dr["REFERAL_ID"].ToString();
                    txtAttendeeName.Text = dr["ATTENDEENAME"].ToString();
                    txtPatinetHCvillage.Text = dr["ATTENDEEVILAGE"].ToString();
                    txtReferredHospital.Text = dr["ATTENDEEHOSP"].ToString();
                    ddlReferrer.Enabled = false;
                    txtreferaldate.Disabled = true;
                    TxtReferalId.ReadOnly = true;
                    txtAttendeeName.ReadOnly = true;
                    txtPatinetHCvillage.ReadOnly = true;
                    txtReferredHospital.ReadOnly = true;
                }
                else
                {
                    ddlReferrer.ClearSelection();
                    try
                    {
                        if (dr["REFERAL_TYPE"].ToString().Length > 0)
                            ddlReferrer.Items.FindByValue(dr["REFERAL_TYPE"].ToString()).Selected = true;
                    }
                    catch (Exception Ex)
                    {
                        if (dr["REFERAL_TYPE"].ToString().Length > 0)
                        {
                            if (ddlReferrer.Items.FindByText(dr["REFERAL_TYPE"].ToString()) != null)
                            {
                                ddlReferrer.Items.FindByText(dr["REFERAL_TYPE"].ToString()).Selected = true;
                            }
                            else
                            {
                                ddlReferrer.SelectedItem.Text = Convert.ToString(dr["REFERAL_TYPE"]);
                            }
                        }
                    }
                    txtreferaldate.Value = Convert.ToString(dr["DATE_OF_REFERAL"]);
                    TxtReferalId.Text = Convert.ToString(dr["REFERAL_ID"]);

                    txtAttendeeName.Text = dr["ATTENDEENAME"].ToString();
                    txtReferredHospital.Text = dr["ATTENDEEHOSP"].ToString();
                    txtPatinetHCvillage.Text = dr["ATTENDEEVILAGE"].ToString();
                }
                //End

                txtReferrerRemarks.Text = Convert.ToString(dr["REFERRER_REMARKS"]);
                DdlFamilyType.ClearSelection();
                if (dr["FAMILY_TYPE"].ToString().Trim().Length > 0)
                    DdlFamilyType.Items.FindByText(dr["FAMILY_TYPE"].ToString()).Selected = true;
                DdlFamilyType.Text = dr["FAMILY_TYPE"].ToString();
                DdlFamilyCardType.ClearSelection();
                if (dr["FAMILY_CARD_TYPE"].ToString().Trim().Length > 0)
                    DdlFamilyCardType.Items.FindByText(dr["FAMILY_CARD_TYPE"].ToString()).Selected = true;
                //DdlFamilyCardType.Text = dr["FAMILY_CARD_TYPE"].ToString();

                if (Convert.ToString(dr["UPLOAD_FILE1"]).Length > 3)
                {
                    File1.Enabled = false;
                    txtremark1.Text = Convert.ToString(dr["UPLOAD_FILE1_REMARKS"]);
                    txtremark1.Enabled = false;
                    lbFile1.Visible = true;
                    lbFile1.Text = Convert.ToString(dr["UPLOAD_FILE1"]);
                }
                if (dr["UPLOAD_FILE2"].ToString().Length > 3)
                {
                    File2.Enabled = false;
                    txtremark2.Text = Convert.ToString(dr["UPLOAD_FILE2_REMARKS"]);
                    txtremark2.Enabled = false;
                    lbFile2.Visible = true;
                    lbFile2.Text = Convert.ToString(dr["UPLOAD_FILE2"]);
                }
                if (dr["HIS_FILE_NAME"].ToString().Length > 3)
                {

                    linkhisfile.Visible = true;
                    linkhisfile.Text = Convert.ToString(dr["HIS_FILE_NAME"]);
                }
                if (IsEmergency)
                {
                    string admdate = Convert.ToString(dr["ADATE"]);
                    string[] adate = admdate.Split(' ');
                    txtFromDate.Value = adate[0];
                    if (adate.Length > 2)
                    {
                        if (ddlampm.Items.FindByText(adate[2]) != null)
                        {
                            ddlampm.Items.FindByText(adate[2]).Selected = true;
                        }
                        string[] time = adate[1].Split(':');
                        if (ddlhour.Items.FindByText(time[0]) != null)
                        {
                            ddlhour.Items.FindByText(time[0]).Selected = true;
                        }
                        TxtMin.Text = time[1];
                    }
                    txtpdiagnosis1.Text = Convert.ToString(dr["PDIAGNOSIS1"]);
                }
                //Added by Karthick Aadhar Card No on 19/01/2015
                txtAadharCardNo.Text = Convert.ToString(dr["AADHAR_CARD_NO"]);
                ViewState["AADHAR_CARD_NO"] = Convert.ToString(dr["AADHAR_CARD_NO"]);
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }


    }

    private void FillRereralDetails()
    {
        DataTable dt = null;
        try
        {
            objReferralTypeMasterBAL = new ReferralTypeMasterBAL();
            dt = new DataTable();
            dt = objReferralTypeMasterBAL.GetAllReferralTypes();
            ddlReferrer.DataSource = dt;
            ddlReferrer.DataTextField = dt.Columns[1].ToString();
            ddlReferrer.DataValueField = dt.Columns[0].ToString();
            ddlReferrer.DataBind();

            ddlReferrer.Items.Insert(0, "Select Referrer Type");
            ddlReferrer.Items[0].Value = "Select Referrer Type";
        }
        finally
        {
            if (dt != null) dt.Dispose();
            objReferralTypeMasterBAL = null;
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
            MessageLBL.Text = "This file does not exist.";
        }
    }

    private bool validateRelatedPreauthRenNo()
    {
        bool isValid = true;
        objHelperBAL = new HelperBAL();
        if (txtRelatedRefNo.Text.Trim().Length == 0)
        {
            MessageLBL.Text = "Please Enter Earlier Related Preauth Ref. No.";
            txtRelatedRefNo.Focus();
            isValid = false;
        }
        else if (txtRelatedRefNo.Text.Trim().Length < 5 || txtRelatedRefNo.Text.Trim().Length > 30)
        {
            MessageLBL.Text = "Please Enter Valid Earlier Related Preauth Ref. No.";
            txtRelatedRefNo.Focus();
            isValid = false;
        }
        else if (objHelperBAL.CheckBlackList(txtRelatedRefNo.Text))
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Invalid Earlier Related Preauth Ref. No. ');", true);
            txtRelatedRefNo.Focus();
            isValid = false;
        }
        return isValid;
    }

    private void FillPreauthEarlierRefno(string refno)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            ObjPreAuthBAL = new PreAuthBAL();
            dt = ObjPreAuthBAL.FillPreauthEarlierRefno(refno);
            ViewState["TBL_REL_REFNO"] = dt;
            if (dt.Rows.Count > 0)
            {
                GV_RelRefNo.Visible = true;
                GV_RelRefNo.DataSource = dt;
                GV_RelRefNo.DataBind();
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    private void ManageControlVisible()
    {
        TR_PolicyProduct.Visible = false;
        TD_Corporate_lbl.Visible = false;
        TD_Corporate_Val.Visible = false;
        TR_Diff1.Visible = false;

        TR_Diff2.Visible = false;
        TR_DutyDrChg.Visible = false;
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
        try
        {
            objWebFormMasterBAL = new WebFormMasterBAL();
            objLabelTextMasterBAL = new LabelTextMasterBAL();
            string formid = objWebFormMasterBAL.GetFormID("preauthreqy.aspx", "cghs/");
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
        catch (ThreadAbortException ex)
        {
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            MessageLBL.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team");
        }

    }

    protected void btnSaveYes_AadhaarSeeding_Click(object sender, EventArgs e)
    {
        try
        {
            saveData();
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = Err_Text;
            appErr.Err_Log_Write("btnSaveYes_AadhaarSeeding_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            MessageLBL.Text = Err_Text;
            appErr.Err_Log_Write("BtnSaveYes_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void btnSaveNo_AadhaarSeeding_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Redirect("~/PPN/Hospital/UI/HospitalPreauthInbox.aspx");
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = Err_Text;
            appErr.Err_Log_Write("btnSaveNo_AadhaarSeeding_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            MessageLBL.Text = Err_Text;
            appErr.Err_Log_Write("BtnSaveNo_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }
    #endregion
}