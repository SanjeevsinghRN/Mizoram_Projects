using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Threading;
using System.Globalization;
using System.EnterpriseServices;
using System.Runtime.InteropServices;
using System.Xml.Serialization;
using System.IO;
using System.Text;
using System.ComponentModel;
using System.Data.OleDb;
using System.Web.UI.HtmlControls;
using System.Threading;
using System.Net;
using System.Xml;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;

public partial class CGHS_PreAuthDraftReq : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    HelperBAL objHelperBAL = null;
    NewEntityBAL objNewEntityBAL = null;
    ZoneBAL objZoneBAL = null;
    MasterCardBAL objMasterCardBAL = null;
    FamilyMasterBAL objFamilyMasterBAL = null;
    PreauthDraftBO objPreauthDraftBO = null;
    HelperDateUI objHelperDateUI = null;
    PreauthDraftBAL objPreauthDraftBAL = null;
    MasterVillageBAL objMasterVillageBAL = null;
    ReferralTypeMasterBAL objReferralTypeMasterBAL = null;
    PreauthClaimsBAL objPreAuthClaims = null;
    WebFormMasterBAL objWebFormMasterBAL = null;
    LabelTextMasterBAL objLabelTextMasterBAL = null;
	HospitalEmpanelmentBAL objHospitalEmpanelmentBAL = null;
    entityMemberTalukBAL objentityMemberTalukBAL = null;
    EntityMemberDistrictBAL objEntityMemberDistrictBAL=null;
    MasterTypeBAL objMasterTypeBAL = null;
    EmergencyPreauthDraftBAL objEmergencyPreauthDraftBAL = null;
    ReferredAttendeeBulkUploadBAL objReferredAttendeeBulkUploadBAL = null;
    UnZipFile objUnZipFile = new UnZipFile();
    DownloadBAL fBAL = new DownloadBAL(); //added by Karthick on 15-12-2014 - file upload download
    int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]); // Added by karthi 28/04/2014
    int Uploadinmb = 0;
    private string userID;
    //Added by Karthick Hiding error log from user on 16/03/2016
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
	int upload_filelength = Convert.ToInt32(ConfigurationManager.AppSettings["upload_filelength"]); // Added by karthi 04/05/2016
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    string decrefno = null;
    string decTPACodeY = null;
    string decURN = null;
    string decreqtype = null;
    string decStatus = null;
    string specialCharError = "";
    string Temppath = ConfigurationManager.AppSettings["TempFolder"];
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        // Added by Karthi  on  28-04-2014
        ViewState["upload_size"] = UploadFileMaxSize.ToString();
		ViewState["upload_filelength"] = upload_filelength.ToString();
        Uploadinmb = ((UploadFileMaxSize / 1024) / 1024);
        lblupl_1.Text = "only in pdf, jpeg and jpg files, Size < " + Uploadinmb + " MB";
        objHelperBAL = new HelperBAL();
        specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
        objPreauthDraftBAL = new PreauthDraftBAL();
        objPreAuthClaims = new PreauthClaimsBAL();
        string status = "";
        DataTable gdt = new DataTable();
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
                if (Request.QueryString["TPACodeY"] != null)
                {
                    decTPACodeY = QueryStringModule.DecryptParam("TPACodeY", Request.QueryString["TPACodeY"]);
                }
                if (Request.QueryString["URN"] != null)
                {
                    decURN = QueryStringModule.DecryptParam("URN", Request.QueryString["URN"]);
                }
                if (Request.QueryString["reqtype"] != null)
                {
                    decreqtype = QueryStringModule.DecryptParam("reqtype", Request.QueryString["reqtype"]);
                }
                if (Request.QueryString["Status"] != null)
                {
                    decStatus = QueryStringModule.DecryptParam("Status", Request.QueryString["Status"]);
                }

                string userrole = Convert.ToString(Session["userRole"]);
                string refno = "";
                string cachkey = "";
				
				if (IsPostBack)
                {
                    if (!String.IsNullOrEmpty(Request.Form["txtAadharCardNo"]))
                    {
                        txtAadharCardNo.Attributes.Add("value", Request.Form["txtAadharCardNo"].ToString());
                    }
                }
                //txtFamilyHeadName.Attributes.Add("OnKeyPress", "javascript:return CharacterValidate(event);");
                //txtPatientName.Attributes.Add("OnKeyPress", "javascript:return CharacterValidate(event);");
                
                if (!IsPostBack)
                {
                    ViewState["update"] = "";
                    TxtVillage.Attributes.Add("onfocus", "javascript:SetMasterContextKey();");
                    TxtDistrict.Attributes.Add("onfocus", "javascript:SetMasterContextKey();");
                    TxtCityTB.Attributes.Add("onfocus", "javascript:SetMasterContextKey();");
                    //txtDateOfBirth.Attributes.Add("onblur", "javascript:Getdateofbirth();");
                    txtDateOfBirth.Attributes.Add("onchange", "javascript:Getdateofbirth();");

                    TxtCountryTB.Attributes.Add("OnKeyPress", "javascript:return CharacterValidate(event);");
                    TxtTPAID.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtDistrict.Attributes.Add("OnKeyPress", "javascript:return CharacterValidate(event);");
                    TxtCityTB.Attributes.Add("OnKeyPress", "javascript:return CharacterValidate(event);");
                    TxtVillage.Attributes.Add("OnKeyPress", "javascript:return CharacterValidate(event);");
                    TxtDistrict.Attributes.Add("OnKeyPress", "javascript:return CharacterValidate(event);");
                    //TxtTPAID.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    txtAadharCardNo.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    txtMobileNo.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    txtage.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtPostalCodeTB.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    txtPatinetHCvillage.Attributes.Add("OnKeyPress", "javascript:return CharacterValidate(event);");

                    ddlReferrer.Items.Insert(0, "Select Referrer Type");
                    objEmergencyPreauthDraftBAL = new EmergencyPreauthDraftBAL();
                    int govhosp = objEmergencyPreauthDraftBAL.checkgovhosp(Convert.ToString(Session["entitycode"]));
                    if (govhosp > 0)
                    {
                        imgipnosearch.Visible = true;
                    }
                    else
                    {
                        imgipnosearch.Visible = false;
                    }
                    if (decrefno != null)
                    {

                        refno = decrefno.ToString();
                        if ((refno.Length > 3) && (refno.Length < 31))
                        {
                            if (!objHelperBAL.CheckBlackList(refno))
                            {
                                LBLRefId.Text = refno;
                                TR_RefNo.Visible = true;
                                status = objPreauthDraftBAL.DraftCurrentstatus(refno);
                                if (status.Equals("SENT") || status.Equals("CANCELLED"))
                                {
                                    btnSubmit.Visible = false;
                                }
                                else
                                {
                                    btnSubmit.Visible = true;
                                }
                                FillDraftDetails(refno);
                            }
                            else
                            {
                                divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = "Invalid Refno.";
                            }
                        }
                        else
                        {
                            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = "Invalid Refno.";
                        }

                        if (decTPACodeY != null)
                        {
                            string TPACodeY = Convert.ToString(decTPACodeY);
                            CustomizeLabelText(TPACodeY);
                        }
                    }
                    else if (decURN != null)
                    {
                        string cardno = Convert.ToString(decURN).Trim();

                    }
                    else
                    {
                        GetAffiliatedProvider();
                        ddlRelationWithHead.Items.AddRange(objHelperBAL.GetRelation());
                        ddlmastercast.Items.AddRange(objHelperBAL.GetCaste());
                        ddlMaritalStatus.Items.AddRange(objHelperBAL.GetMaritalStatus());
                        //FillRereralDetails();

                    }
                    if (!userrole.Contains("Viewer"))
                    {
                        double lockval = 15;
                        cachkey = "PREAUTHDRAFT" + refno + userrole;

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
                                LblLockedBy.Text = "Locked By: " + lockedby;
                                BtnUnlock.Visible = false;
                                btnSubmit.Visible = false;
                            }
                            else
                            {
                                BtnUnlock.Visible = true;
                                //btnSubmit.Visible = false;
                            }

                            lockedby = null;
                        }
                        userID = null;
                        cachkey = null;
                    }
                    if (decrefno == null)
                    {
                        BtnUnlock.Visible = false;
                        btnSubmit.Visible = true;
                    }
                    //Label1.Visible = true;
                    TR_Village_lable.Visible = true;
                    TxtCityTB.Visible = true;
                    TxtVillage.Visible = true;
                    //TdCity.Visible = true;
                    //TdVillage.Visible = true;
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
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
        //Vicky {File Upload Logic}
        try
        {
            #region fupUploadFiles1
            if (Session["fupUploadFiles1"] == null && fupUploadFiles1.HasFile)
            {
                Session["fupUploadFiles1"] = fupUploadFiles1;
                lbl_fupUploadFiles1.Text = fupUploadFiles1.FileName;
                fupUploadFiles1.SaveAs(Temppath + @"\" + fupUploadFiles1.FileName);
            }
            else if (Session["fupUploadFiles1"] != null && (!fupUploadFiles1.HasFile))
            {
                fupUploadFiles1 = (FileUpload)Session["fupUploadFiles1"];
                lbl_fupUploadFiles1.Text = fupUploadFiles1.FileName;
            }
            else if (fupUploadFiles1.HasFile)
            {
                Session["fupUploadFiles1"] = fupUploadFiles1;
                lbl_fupUploadFiles1.Text = fupUploadFiles1.FileName;
            }
            #endregion
            #region fupUploadFiles2
            if (Session["fupUploadFiles2"] == null && fupUploadFiles2.HasFile)
            {
                Session["fupUploadFiles2"] = fupUploadFiles2;
                lbl_fupUploadFiles2.Text = fupUploadFiles2.FileName;
                fupUploadFiles2.SaveAs(Temppath + @"\" + fupUploadFiles2.FileName);
            }
            else if (Session["fupUploadFiles2"] != null && (!fupUploadFiles2.HasFile))
            {
                fupUploadFiles2 = (FileUpload)Session["fupUploadFiles2"];
                lbl_fupUploadFiles2.Text = fupUploadFiles2.FileName;
            }
            else if (fupUploadFiles2.HasFile)
            {
                Session["fupUploadFiles2"] = fupUploadFiles2;
                lbl_fupUploadFiles2.Text = fupUploadFiles2.FileName;
            }
            #endregion
        }
        catch (Exception ex)
        {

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
                        btnSubmit.Visible = false;
                        return;
                    }
                }
            }
        }
    }

    protected void DdlProvider_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            TBEVillage.Enabled = true;
            TBWETaluk.Enabled = true;
            TxtDistrict.Enabled = true;
            fillZone();
            string entitycode = DdlProvider.SelectedItem.Value;
            FillRereralDetails(entitycode);
        }
   	catch (ThreadAbortException ex)
   	{
   	}
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("PageDdlProvider_SelectedIndexChanged_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("DdlProvider_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void saveData()
    {
        objPreauthDraftBO = new PreauthDraftBO();
        objPreauthDraftBAL = new PreauthDraftBAL();
        objHelperDateUI = new HelperDateUI();
        objMasterTypeBAL = new MasterTypeBAL();
        objHelperBAL = new HelperBAL();
        string Uplaodfile1 = "";
        string Uploadfile2 = "";
        string subaddress = "";
        string RefRemark = "";
        string Remark1 = "";
        string Remark2 = "";
        string refid = "";
        string inscode = "";
        string[] ArrFileNames = new string[2];
		string refnoprefix = "";
        string mastertypedata = "POLYN";
        objEmergencyPreauthDraftBAL = new EmergencyPreauthDraftBAL();
        string refno = Convert.ToString(decrefno);
        try
        {
            if (FinalValidation())
            {
            	refnoprefix = objMasterTypeBAL.GetMasterTypeDataSet(mastertypedata, DdlProvider.SelectedValue.Trim());
                if(refnoprefix.Length<=10)            	
            	{
            	    if (!objHelperBAL.CheckBlackList(refnoprefix))
                    {
                        if (decrefno != null)
                        {
                            objPreauthDraftBO.REFNO = refno;
                        }
                        else
                        {
                            objPreauthDraftBO.REFNO = "";
                        }
                        objPreauthDraftBO.PATIENTNAME = txtPatientName.Text.ToString().Trim();
                        if (txtDateOfBirth.Value != "")
                        {
                            objPreauthDraftBO.DOB = Convert.ToString(txtDateOfBirth.Value.Trim());
                        }
                        else
                        {
                            objPreauthDraftBO.DOB = "";
                        }
                        objPreauthDraftBO.FAMILYHEADNAME = txtFamilyHeadName.Value.ToString().Trim();
                        objPreauthDraftBO.GENDER = ddlGender.SelectedValue.Trim();
                        objPreauthDraftBO.HOSPCODE = Convert.ToString(Session["entitycode"]);
                        objPreauthDraftBO.TPACODE = DdlProvider.SelectedValue.Trim();
                        objPreauthDraftBO.PAYERZONE = DDLtpaZone.SelectedItem.Text.Trim();
                        objPreauthDraftBO.FAMILYCARDNO = txtFamilyCardNo.Text.ToString().Trim();
                       
                        objPreauthDraftBO.PRTPAID = TxtTPAID.Text.ToString().Trim();
                        if (ddlIsChild.SelectedValue.Trim().Equals("1"))
                        {
                            objPreauthDraftBO.ISCHILD = true;
                        }
                        else
                        {
                            objPreauthDraftBO.ISCHILD = false;
                        }
                        if (ddlRelationWithHead.SelectedIndex > 0)
                        {
                            objPreauthDraftBO.RELATIONWITHHEAD = ddlRelationWithHead.SelectedItem.Text.Trim();
                        }
                        else
                        {
                            objPreauthDraftBO.RELATIONWITHHEAD = "";
                        }
                        if (txtCardIssueDate.Value != "")
                        {
                            objPreauthDraftBO.CARDISSUEDATE = Convert.ToString(txtCardIssueDate.Value.Trim());
                        }
                        else
                        {
                            objPreauthDraftBO.CARDISSUEDATE = "";
                        }
                        if (txtDateReportingNWH.Value != "")
                        {
                            objPreauthDraftBO.DATEREPORTINGNWH = Convert.ToString(txtDateReportingNWH.Value.Trim());
                        }
                        else
                        {
                            objPreauthDraftBO.DATEREPORTINGNWH = "";
                        }
                        if (txtage.Value.ToString().Trim().Length > 0)
                        {
                            objPreauthDraftBO.AGE = Convert.ToInt64(txtage.Value.ToString().Trim());
                        }
                        else
                        {
                            objPreauthDraftBO.AGE = 0;
                        }
                        objPreauthDraftBO.AGETIME = DDlage.SelectedValue.Trim();
                        objPreauthDraftBO.MOBILE = txtMobileNo.Value.ToString().Trim();
                        objPreauthDraftBO.PATIENTIPNO = txtPatientIPNo.Value.ToString().Trim();
                        objPreauthDraftBO.CASTE = ddlmastercast.SelectedItem.Text.Trim();
                        objPreauthDraftBO.MARITALSTATUS = ddlMaritalStatus.SelectedItem.Text;
                        subaddress = txtAddress.Value.ToString().Trim();
                        if (subaddress.Length > 100)
                        {
                            subaddress = subaddress.Substring(0, 100);
                        }
                        objPreauthDraftBO.ADDRESS = subaddress;
                        if (ddlFamilyType.SelectedIndex > 0)
                        {
                            objPreauthDraftBO.FAMILYTYPE = ddlFamilyType.SelectedItem.Text.Trim();
                        }
                        else
                        {
                            objPreauthDraftBO.FAMILYTYPE = "";
                        }
                        if (ddlFamilyCardType.SelectedIndex > 0)
                        {
                            objPreauthDraftBO.FAMILYCARDTYPE = ddlFamilyCardType.SelectedItem.Text.Trim();
                        }
                        else
                        {
                            objPreauthDraftBO.FAMILYCARDTYPE = "";
                        }
                        objPreauthDraftBO.EMAIL = txtMail.Value.Trim();
                        objPreauthDraftBO.PATIENTVILLAGE = TxtVillage.Text.Trim();
                        objPreauthDraftBO.PATIENTSTATE = TxtState.Text.Trim();
                        objPreauthDraftBO.PATIENTTALUK = TxtCityTB.Text.Trim();
                        objPreauthDraftBO.PATIENTCOUNTRY = TxtCountryTB.Text.Trim();
                        objPreauthDraftBO.PINCODE = TxtPostalCodeTB.Text.Trim();
                        inscode = getinscode(txtInsurComp.Text.Trim());
                        if (inscode.Trim().Length > 3)
                        {
                            objPreauthDraftBO.INSURANCECOMPCODE = HidInsCode.Value.Trim();
                        }
                        else
                        {
                            objPreauthDraftBO.INSURANCECOMPCODE = "";
                        }
                        objPreauthDraftBO.CREATEDBY = Convert.ToString(Session["userid"]);
                        //string flag = btnSubmit.Text;

                        //Changes Done by Nithya on 22-04-2014 - Health Camp Checkbox
                        if ((ckbHC.Checked) && (ViewState["AttendeeID"] != null))
                        {
                            objPreauthDraftBO.REFERALTYPE = ddlReferrer.SelectedItem.Text.ToString();
                            objPreauthDraftBO.ATTENDEENAME = Convert.ToString(txtAttendeeName.Text);
                            objPreauthDraftBO.DATEOFREFERAL = txtreferaldate.Value.ToString();
                            objPreauthDraftBO.ATTENDEEHOSP = Convert.ToString(txtReferredHospital.Text);
                            objPreauthDraftBO.ATTENDEEVILAGE = Convert.ToString(txtPatinetHCvillage.Text);
                            objPreauthDraftBO.REFERALID = Convert.ToString(TxtReferalId.Text);
                            objPreauthDraftBO.ATTENDEEID = Convert.ToInt32(ViewState["AttendeeID"]);
                        }
                        else
                        {
                            if (ddlReferrer.SelectedItem.Value != "Select Referrer Type")
                            {
                                objPreauthDraftBO.REFERALTYPE = ddlReferrer.SelectedItem.Text.ToString();
                            }
                            else
                            {
                                objPreauthDraftBO.REFERALTYPE = "";
                            }
                            if (txtreferaldate.Value != "")
                            {
                                objPreauthDraftBO.DATEOFREFERAL = Convert.ToString(txtreferaldate.Value.Trim());
                            }
                            else
                            {
                                objPreauthDraftBO.DATEOFREFERAL = "";
                            }
                            objPreauthDraftBO.ATTENDEENAME = Convert.ToString(txtAttendeeName.Text);
                            objPreauthDraftBO.REFERALID = TxtReferalId.Text.Trim();
                            objPreauthDraftBO.ATTENDEEHOSP = Convert.ToString(txtReferredHospital.Text);
                            objPreauthDraftBO.ATTENDEEVILAGE = Convert.ToString(txtPatinetHCvillage.Text);
                            objPreauthDraftBO.ATTENDEEID = 0;
                        }

                        RefRemark = txtReferrerRemarks.Text.Trim();
                        if (RefRemark.Length > 500)
                        {
                            RefRemark = RefRemark.Substring(0, 500);
                        }
                        objPreauthDraftBO.REFERRERREMARKS = RefRemark;
                        //END

                        objPreauthDraftBO.PATIENTDISTRICT = TxtDistrict.Text.Trim();
                        
                        //Added by Nithya on 19/11/2014 - entrolmentType 
                        objPreauthDraftBO.ENROLMENTTYPE = hidEnrolmentType.Value.ToString() == "0" ? 0 : Convert.ToInt32(hidEnrolmentType.Value.Trim());
                        objPreauthDraftBO.PMJAYFLAG = hidPmjayFlag.Value.ToString() == "0" ? 0 : Convert.ToInt32(hidPmjayFlag.Value.Trim());
                        //Added by Karthick Aadhar Card No on 19/01/2015
                        //objPreauthDraftBO.AADHARCARDNO = txtAadharCardNo.Text.ToString().Trim();
                        if (!String.IsNullOrEmpty(Request.Form["txtAadharCardNo"]) && Request.Form["txtAadharCardNo"].ToString().Length == 12)
                        {
                            objPreauthDraftBO.AADHARCARDNO = Request.Form["txtAadharCardNo"].ToString();
                        }
                        else
                        {
                            objPreauthDraftBO.AADHARCARDNO = ViewState["AADHAR_CARD_NO"] != null ? ViewState["AADHAR_CARD_NO"].ToString() : string.Empty;
                        }
                        objPreauthDraftBO.IsAadharValidated = Convert.ToInt32(hidIsAadhaarValidated.Value);
                        objPreauthDraftBO.AADHAARSEEDING = String.IsNullOrEmpty(hidAadhaarSeeding.Value.ToString().Trim()) ? "N" : hidAadhaarSeeding.Value.ToString().Trim(); 
                        refid = objPreauthDraftBAL.SaveUpdatePreAuthDraft(objPreauthDraftBO, refnoprefix);
                        if (!String.IsNullOrEmpty(refid)) //Condition added by Nithya on 6/5/2014 - incomplete REFNO
                        {
                            hidRefno.Value = refid;
                            int govhosp = 0; //objEmergencyPreauthDraftBAL.checkgovhosp(Convert.ToString(Session["entitycode"]));
                            if (govhosp > 0)
                            {
                                string message = string.Empty;
                                PushIPNo objip = new PushIPNo();
                                objip.adm_cas_code = txtPatientIPNo.Value;
                                objip.cmchis_ref_no = refid;
                                JavaScriptSerializer js = new JavaScriptSerializer();
                                string jsonData = js.Serialize(objip);
                                string url = ConfigurationManager.AppSettings["OysisrefURL"].ToString();
                                PostResponse objpost = new PostResponse();
                                try
                                {
                                    message = objpost.PostRequest(url, jsonData);
                                }
                                catch (Exception ex)
                                {
                                    appErr.Err_Log_Write(url + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
                                }
                                objEmergencyPreauthDraftBAL.SaveRequest(refid, 1, jsonData, message, "", "UpdateRefNoHIS");
                            }
                            FileUpload[] FileUploadDoc = new FileUpload[2] { fupUploadFiles1, fupUploadFiles2 };
                            ArrFileNames = UploadDocuement(FileUploadDoc, refid);
                            if (Convert.ToString(ArrFileNames[0]) != null)
                            {
                                objPreauthDraftBO.UPLOADFILE1 = Convert.ToString(ArrFileNames[0]);
                            }
                            else if (LBFile1.Text.Length > 0)
                            {
                                objPreauthDraftBO.UPLOADFILE1 = LBFile1.Text.Trim();
                            }
                            else
                            {
                                objPreauthDraftBO.UPLOADFILE1 = "";
                            }
                            if (Convert.ToString(ArrFileNames[1]) != null)
                            {
                                objPreauthDraftBO.UPLOADFILE2 = Convert.ToString(ArrFileNames[1]);
                            }
                            else if (LBFile2.Text.Length > 0)
                            {
                                objPreauthDraftBO.UPLOADFILE2 = LBFile2.Text.Trim();
                            }
                            else
                            {
                                objPreauthDraftBO.UPLOADFILE2 = "";
                            }
                            Remark1 = txtUploadFilesRemarks1.Text.Trim();
                            if (Remark1.Length > 500)
                            {
                                Remark1 = Remark1.Substring(0, 500);
                            }
                            Remark2 = txtUploadFilesRemarks2.Text.Trim();
                            if (Remark2.Length > 500)
                            {
                                Remark2 = Remark2.Substring(0, 500);
                            }
                            objPreauthDraftBO.UPLOADFILE1REMARKS = Remark1;
                            objPreauthDraftBO.UPLOADFILE2REMARKS = Remark2;
                            objPreauthDraftBAL.SavePreAuthDraftFiles(objPreauthDraftBO, refid);
                            if (btnSubmit.Text.Equals("Submit"))
                            {
                                Session["msg"] = "Preauth basic Info. Has Been Submitted For RefNo: " + refid + " .";
                            }
                            else
                            {
                                Session["msg"] = "Preauth basic Info. Has Been Updated For RefNo: " + refid + " .";
                            }
                            ClearDetails();
                        }
                        else
                        {
                            Session["msg"] = "Draft cannot be saved now, please try after some time.";
                        }                        
                        Response.Redirect("DraftInbox.aspx");
                    }


                    divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = "Please enter POLICY YEAR NUMBER PREFIX master without special characters .";
                    return;
                }
                divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = "POLICY YEAR NUMBER PREFIX should be less than or equal to 10 characters.";
            }
        }
   	catch (ThreadAbortException ex)
   	{
   	}
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("saveData ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("saveData ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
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
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("BtnSaveYes_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("BtnSaveYes_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void BtnSaveNo_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Redirect("DraftInbox.aspx");
        }
   	catch (ThreadAbortException ex)
   	{
   	}
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("BtnSaveNo_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("BtnSaveNo_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    private void showHealthCampByUrnNo()
    {
        string policyno = TxtTPAID.Text.Trim();
        try
        {
            DataTable HCdt = new DataTable();
            objPreauthDraftBAL = new PreauthDraftBAL();
            HCdt = objPreauthDraftBAL.getHealthCampDetailsByURN(policyno);
            if (HCdt.Rows.Count > 0)
            {
                GV_HCdetails.DataSource = HCdt;
                GV_HCdetails.DataBind();
                ModalPopupExtender3.Show();
            }
            else
            {
                ckbHC.Checked = false;
                ClearHealthCampControls();
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Health camp details are not available');", true);
            }
        }
   	catch (ThreadAbortException ex)
   	{
   	}
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("showHealthCampByUrnNo ->  " + policyno  + " - " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("showHealthCampByUrnNo ->   " + policyno + " - "  + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void TxtTPAID_TextChanged(object sender, EventArgs e)
    {
        try
        {
            if (TxtTPAID.Text.Trim().Length != 22)
            { 
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please enter URN No. in 22 digit.');", true);
            }
            if (TxtTPAID.Text.Trim().Length > 0 && !objHelperBAL.checkNumeric(TxtTPAID.Text.Trim()))
            { 
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please enter URN No. in numeric.');", true);
            }
            else
            {
                btnSrchCardNo_Click(sender, e);
            }
        }
   	catch (ThreadAbortException ex)
   	{
   	}
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("TxtTPAID_TextChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("TxtTPAID_TextChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void txtFamilyCardNo_TextChanged(object sender, EventArgs e)
    {
        try
        {
            //string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
            if (txtFamilyCardNo.Text.Trim().Length < 3)
            {
                //divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = "Please Enter Family Card No.";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter Family Card No.');", true);
            }
            if (txtFamilyCardNo.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtFamilyCardNo.Text.Trim()))
            {
                //divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = "Please Remove Special characters in Ration Card No./Family Card No.";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('"+ specialCharError + " in Ration Card No./Family Card No.');", true);
            }
            else
            {
                btnSrchCardNo_Click1(sender, e);
            }
        }
   	catch (ThreadAbortException ex)
   	{
   	}
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("txtFamilyCardNo_TextChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("txtFamilyCardNo_TextChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    private void showHealthCampByFamilyCardNo()
    {
        string familycardno = txtFamilyCardNo.Text.Trim();
        try
        {
            DataTable HCdt = new DataTable();
            objPreauthDraftBAL = new PreauthDraftBAL();
            HCdt = objPreauthDraftBAL.getHealthCampDetailsByRationCardNo(familycardno);
            if (HCdt.Rows.Count > 0)
            {
                GV_HCdetails.DataSource = HCdt;
                GV_HCdetails.DataBind();
                ModalPopupExtender3.Show();
            }
            else
            {
                ckbHC.Checked = false;
                ClearHealthCampControls();
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Health camp details are not available');", true);
            }
        }
   	catch (ThreadAbortException ex)
   	{
   	}
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("showHealthCampByFamilyCardNo ->  " + familycardno + " - " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("showHealthCampByFamilyCardNo ->  " + familycardno + " - " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void BtnEnrolmentYes_Click(object sender, EventArgs e)
    {
        try
        {
             if (ViewState["SearchKey"].ToString() == "CARDNO")
                showHealthCampByFamilyCardNo();
            else
                showHealthCampByUrnNo();
        }
   	catch (ThreadAbortException ex)
   	{
   	}
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("BtnEnrolmentYes_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("BtnEnrolmentYes_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void BtnEnrolmentNo_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Redirect("DraftInbox.aspx");
        }
   	catch (ThreadAbortException ex)
   	{
   	}
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("BtnEnrolmentNo_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("BtnEnrolmentNo_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void LBFile1_Click(object sender, EventArgs e)
    {
        try
        {
            string filename = LBFile1.Text.Trim();
            Download_Click(filename);
        }
   	catch (ThreadAbortException ex)
   	{
   	}
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("LBFile1_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("LBFile1_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void LBFile2_Click(object sender, EventArgs e)
    {
        try
        {
            string filename = LBFile2.Text.Trim();
            Download_Click(filename);
        }
   	catch (ThreadAbortException ex)
   	{
   	}
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("LBFile2_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("LBFile2_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void BtnUnlock_Click(object sender, EventArgs e)
    {
        string refno = "";
        try
        {
            string userrole = Convert.ToString(Session["userRole"]);
            refno = LBLRefId.Text.Trim();
            string cachkey = "PREAUTHDRAFT" + refno + userrole;
            Cache.Remove(cachkey);
            Session["msg"] = "Preauth Draft for Ref No: " + refno + " has been Unlocked . \n ";
            //Server.Transfer("DraftInbox.aspx");
            ClientScript.RegisterStartupScript(this.GetType(), "CloseWindow", "window.close();", true);
        }
        catch (ThreadAbortException ex)
   	{
   	}
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("BtnUnlock_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("BtnUnlock_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void btnSrchCardNo_Click(object sender, EventArgs e)
    {
        try
        {
            ClearFields();
            //txtPatientName.Visible = false;
            //ddlDependents.Visible = true;
            string cardno = TxtTPAID.Text.Trim();
            HidTpaid.Value = cardno;
            ViewState["SearchKey"] = "URN";

            if(cardno.Length != 22)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter 22 digits URN Number.');", true);
            }

            if (cardno.Length == 22)
            {
                LoadMembInfo(cardno);
            }
            else
            {
                txtPatientName.Visible = true;
                ddlDependents.Visible = false;
            }
            ddlGender.Enabled = true;
            ddlRelationWithHead.Enabled = true;
        }
   	catch (ThreadAbortException ex)
   	{
   	}
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("btnSrchCardNo_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("btnSrchCardNo_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void btnSrchCardNo_Click1(object sender, EventArgs e)
    {
        ClearFields();
        //txtPatientName.Visible = false;
        
        string cardno = txtFamilyCardNo.Text.Trim();
        if (cardno.Contains("\\"))
        { 
        cardno=cardno.Replace("\\","");
        }
        if (cardno.Contains("/"))
        {
            cardno = cardno.Replace("/", "");
        }
        if (cardno.Contains(" "))
        {
            cardno = cardno.Replace(" ", "");
        }
        if (cardno.Contains("-"))
        {
            cardno = cardno.Replace(" ", "");
        }
        //hdnCardNo.Value = cardno;
        ViewState["SearchKey"] = "CARDNO";
        if (cardno.Length > 3)
        {
            LoadFamilyCardMembInfo(cardno);
        }
        else
        {
            txtPatientName.Visible = true;
            ddlDependents.Visible = false;
        }
        ddlGender.Enabled = true;
        ddlRelationWithHead.Enabled = true;
    }

    protected void ddlDependents_SelectedIndexChanged(object sender, EventArgs e)
    {
        string urnno = "";
        string rationcardno = "";
        string patientname = "";
        try
        {
            //ClearFields();
            LoadDetails();
            urnno = TxtTPAID.Text.Trim();
            rationcardno = txtFamilyCardNo.Text.Trim();
            patientname = txtPatientName.Text.Trim();
            //searchreferralid(urnno, rationcardno, patientname); //Commented by Nithya on 22-04-2014 - Health Camp Checkbox
            //lnkbtnImage.Visible = true;
            //lnkbtnImage.Text = "View Image";
            //string urn = hdnCardNo.Value.ToString().Trim();
            //lnkbtnImage.NavigateUrl = "DisplayImage.aspx?URN=" + urn;
        }
   	catch (ThreadAbortException ex)
   	{
   	}
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("ddlDependents_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("ddlDependents_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void txtPatientName_TextChanged(object sender, EventArgs e)
    {
        string urnno = "";
        string rationcardno = "";
        string patientname = "";
        try
        {
            urnno = TxtTPAID.Text.Trim();
            rationcardno = txtFamilyCardNo.Text.Trim();
            patientname = txtPatientName.Text.Trim();
            //searchreferralid(urnno,rationcardno,patientname); //Commented by Nithya on 22-04-2014 - Health Camp Checkbox
        }
   	catch (ThreadAbortException ex)
   	{
   	}
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("txtPatientName_TextChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("txtPatientName_TextChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void BtnPrev_Click(object sender, EventArgs e)
    {

        string cardno = txtFamilyCardNo.Text.Trim();
        string tpaid = TxtTPAID.Text.Trim();
        string tpacode = DdlProvider.SelectedItem.Value;
        if (PreviousClaimsValidation())
        {
            //a_ViewClaims.HRef = "~/Payer/PayerMemberPreauthClaimData.aspx?cardno=" + cardno + "&membid=" + tpaid;
            Response.Redirect(QueryStringModule.Encrypt("~/Payer/PayerMemberPreauthClaimData.aspx?cardno=" + cardno + "&membid=" + tpaid + "&tpacode=" + tpacode));
        }
    }

    //Added By Nithya on 22-04-2013 : Health Camp
    protected void GV_HCdetails_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Select")
        {
            ViewState["SelectHC"] = e.CommandArgument.ToString();
            objReferredAttendeeBulkUploadBAL = new ReferredAttendeeBulkUploadBAL();
            DataTable dt = new DataTable();
            dt = objReferredAttendeeBulkUploadBAL.getHealthCampDetailByID(Convert.ToInt32(e.CommandArgument));
            if (dt.Rows.Count > 0)
            {
                ddlReferrer.SelectedItem.Text = Convert.ToString(dt.Rows[0]["HEALTH_CAMP_TYPE"]);                

                txtAttendeeName.Text = Convert.ToString(dt.Rows[0]["ATTENDENAME"]);
                txtreferaldate.Value = Convert.ToString(dt.Rows[0]["HEALTHCAMPREFERRALDATE"]);
                txtReferredHospital.Text = Convert.ToString(dt.Rows[0]["REFERRED_HOSP"]);
                txtPatinetHCvillage.Text = Convert.ToString(dt.Rows[0]["VILLAGE"]);
                TxtReferalId.Text = Convert.ToString(dt.Rows[0]["HealthcampID"]);
                ViewState["AttendeeID"] = dt.Rows[0]["HEALTHCAMP_REFFERDATTENDI_SLNO"];
                ddlReferrer.Enabled = false;
                txtAttendeeName.ReadOnly = true;
                txtreferaldate.Disabled = true;
                txtReferredHospital.ReadOnly = true;
                txtPatinetHCvillage.ReadOnly = true;
                TxtReferalId.ReadOnly = true;
                TxtTPAID.Text = dt.Rows[0]["TPA_ID"].ToString();
                txtFamilyCardNo.Text = dt.Rows[0]["CARD_NO"].ToString();
                if (DdlProvider.Items.FindByValue(dt.Rows[0]["ENTITYCODE"].ToString().ToUpper()) != null)
                {
                    DdlProvider.ClearSelection();
                    DdlProvider.Items.FindByValue(dt.Rows[0]["ENTITYCODE"].ToString().ToUpper()).Selected = true;
                    DdlProvider.Enabled = false;
                    fillZone();
                }
                txtFamilyCardNo.Enabled = false;
                TxtTPAID.Enabled = false;
                ckbHC.Checked = true;                
            }
        }
    }

    protected void BtnValidateAadhaar_Click(object sender, EventArgs e)
    {

        if (txtAadharCardNo.Text.Trim().Length > 3)
        {
            AadhaarIntegrationBO objAadhaarIntegrationBO = new AadhaarIntegrationBO();
            AadhaarIntegration objAadhaarIntegration = new AadhaarIntegration();

            objAadhaarIntegrationBO.AadhaarId = txtAadharCardNo.Text;
            objAadhaarIntegrationBO.Name = txtPatientName.Text;
            objAadhaarIntegrationBO.DOB = txtDateOfBirth.Value;
            objAadhaarIntegrationBO.MobileNo = txtMobileNo.Value;
            objAadhaarIntegrationBO.Email = txtMail.Value;
            objAadhaarIntegrationBO.BiomaticName = "Mantra";
            objAadhaarIntegrationBO.Serial = "Mantra";
            objAadhaarIntegrationBO.Model = "MFS100";
            objAadhaarIntegrationBO.FingureDetail = ddlFingure.SelectedItem.Text;
            objAadhaarIntegrationBO.FingureCode = txtIsoTemplate.Value;
            objAadhaarIntegrationBO.Flag = "AUTH";
            objAadhaarIntegrationBO.OTP = "";
            objAadhaarIntegrationBO.PIN = "";
            objAadhaarIntegrationBO.DEPT = "TNSRDH";
            objAadhaarIntegrationBO.VendorId = "100";

            StringBuilder xmlString = objAadhaarIntegration.GetXML(objAadhaarIntegrationBO);

            string P_URL = Convert.ToString(ConfigurationManager.AppSettings["AadhaarWebService"]);
            P_URL = P_URL + "?reqXml=" + xmlString.ToString();

            byte[] data = Encoding.UTF8.GetBytes(xmlString.ToString());
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(P_URL);
            request.Method = "POST";
            request.ContentType = "application/x-www-form-urlencoded";
            // request.ContentLength = xmlString.ToString().Length;
            request.ContentLength = xmlString.ToString().Length;
            Stream dataStream = request.GetRequestStream();
            dataStream.Write(data, 0, data.Length);
            dataStream.Close();
            WebResponse response = null;
            try
            {

                response = request.GetResponse();
                string responseData = new StreamReader(response.GetResponseStream()).ReadToEnd();

                XmlReader xReader = XmlReader.Create(new StringReader(responseData));
                while (xReader.Read())
                {
                    if (xReader.Name == "Status")
                    {
                        string Value = xReader.ReadString();
                        if (Value.ToUpper().Equals("NO"))
                        {
                            hidIsAadhaarValidated.Value = "0";
                            //LoadAadhaarMembInfo(txtAadharCardNo.Text);
                        }
                        else if (Value.ToUpper().Equals("YES"))
                        {
                            hidIsAadhaarValidated.Value = "1";

                        }

                        break;
                    }
                }
                if (hidIsAadhaarValidated.Value == "0")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Aadhaar number verification is unsuccessful.');", true);
                }
                else if (hidIsAadhaarValidated.Value == "1")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Aadhaar number is successfully verified.');", true);
                }
            }
            catch (Exception EX)
            {
                divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = EX.ToString();
            }
        }
        else
        {
            hidIsAadhaarValidated.Value = "0";
        }
    }
    #endregion

    #region PRIVATE METHODS

    private void ClearHealthCampControls()
    {
        ddlReferrer.ClearSelection();     
        txtAttendeeName.Text = "";
        txtreferaldate.Value = "";
        txtReferredHospital.Text = "";
        txtPatinetHCvillage.Text = "";
        TxtReferalId.Text = "";
        ddlReferrer.Enabled = true;
        txtAttendeeName.ReadOnly = false;
        txtreferaldate.Disabled = false;
        txtReferredHospital.ReadOnly = false;
        txtPatinetHCvillage.ReadOnly = false;
        TxtReferalId.ReadOnly = false;
    }
    
    private void GetAffiliatedProvider()
    {
        DataTable AffInsDT = null;
        DataTable getAffTPAdT = null;
        objNewEntityBAL = new NewEntityBAL();
        string TPACodeY = "";
        try
        {

            string entitycode = Session["entitycode"].ToString();
            string keyEntityCodeCahe = entitycode + "_AFF";

            if (Cache[keyEntityCodeCahe] == null)
            {
                getAffTPAdT = objNewEntityBAL.getaffTPA(entitycode);
                Cache.Insert(keyEntityCodeCahe, getAffTPAdT, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
            }
            getAffTPAdT = new DataTable();
            getAffTPAdT = (DataTable)Cache[keyEntityCodeCahe];
            DdlProvider.DataSource = getAffTPAdT;
            DdlProvider.DataTextField = Convert.ToString(getAffTPAdT.Columns[1]);
            DdlProvider.DataValueField = Convert.ToString(getAffTPAdT.Columns[0]);
            DdlProvider.DataBind();
            DdlProvider.Items.Insert(0, "Select TPA");
            DdlProvider.Items[0].Value = "0";
            DdlProvider.SelectedIndex = 0;

            if (DdlProvider.Items.Count < 3)
            {
                DdlProvider.ClearSelection();
                DdlProvider.Enabled = false;
                DdlProvider.SelectedIndex = 1;
                FillRereralDetails(DdlProvider.SelectedItem.Value);
            }

            fillZone();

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

            //if (Application["AllInsuranceCompany"] == null)
            //{
            //    Application["AllInsuranceCompany"] = objNewEntityBAL.GetALLInsuranceCompany();
            //}

            //if (AffInsDT.Rows.Count > 0)
            //{
            //    getAffTPAdT = AffInsDT;
            //}
            //else
            //{
            //    getAffTPAdT = (DataTable)Application["AllInsuranceCompany"];
            //}
            //DdlInsComp.DataSource = getAffTPAdT;
            //DdlInsComp.DataTextField = getAffTPAdT.Columns[1].ToString();
            //DdlInsComp.DataValueField = getAffTPAdT.Columns[0].ToString();
            //DdlInsComp.DataBind();
            //DdlInsComp.Items.Insert(0, "Select Insurance Co.");
            //if (Request.QueryString["InscompcodeY"] != null)
            //{
            //    string InscompcodeY = Convert.ToString(Request.QueryString["InscompcodeY"]);
            //    if (DdlInsComp.Items.FindByValue(InscompcodeY) != null)
            //    {
            //        DdlInsComp.ClearSelection();
            //        DdlInsComp.Items.FindByValue(InscompcodeY).Selected = true;
            //        //DdlInsComp.Enabled = false;
            //    }
            //}
        }
        finally
        {
            if (getAffTPAdT != null) getAffTPAdT.Dispose();
            if (AffInsDT != null) AffInsDT.Dispose();
            objNewEntityBAL = null;
        }
    }

    private void fillZone()
    {
        ZoneBAL objZoneBAL = new ZoneBAL();
        DataTable zonedt = null;
        objMasterVillageBAL = new MasterVillageBAL();
        objMasterCardBAL = new MasterCardBAL();
        objFamilyMasterBAL = new FamilyMasterBAL();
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
                // TxtVillage.Visible = true;
                //TR_Village.Visible = true;
                TR_Village_lable.Visible = true;
            }
            else
            {
                // TxtVillage.Visible = false;
                // TR_Village.Visible = false;
                //TR_Village_lable.Visible = false;
                //TdCity.Visible = false;
                //TdVillage.Visible = false;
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

                Label1.Visible = true;
                ddlFamilyCardType.Items.Clear();
                ddlFamilyCardType.Visible = true;
                //trFamilyCardVillageTalukLabels.Visible = true;
                //trFamilyCardVillageTalukValues.Visible = true;
                flag = true;
                cachekey = entitycode + "_PayerCardType";
                if (Cache[cachekey] == null)
                {
                    objMasterCardBAL.GetCardType(entitycode);
                }
                dt = (DataTable)Cache[cachekey];
                ddlFamilyCardType.DataSource = dt;
                ddlFamilyCardType.DataTextField = Convert.ToString(dt.Columns[1]);
                ddlFamilyCardType.DataValueField = Convert.ToString(dt.Columns[0]);
                ddlFamilyCardType.DataBind();
                ddlFamilyCardType.Items.Insert(0, "Select CardType");
                ddlFamilyCardType.Items[0].Value = "0";	


		if (dt.Rows.Count == 1)
                {
                    if (ddlFamilyCardType.Items.FindByValue(dt.Rows[0][0].ToString().Trim()) != null)
                    {
                        ddlFamilyCardType.ClearSelection();
                        ddlFamilyCardType.Items.FindByValue(dt.Rows[0][0].ToString().Trim()).Selected = true;
                    }
                }
			
            }
            else
            {
                Label1.Visible = false;
                ddlFamilyCardType.Visible = false;
            }

            cachekey = entitycode + "EnablePayerFamilyType";
            if (Cache[cachekey] == null)
            {
                objFamilyMasterBAL.GetFamilyType(entitycode);
            }
            cardtypeenable = Convert.ToString(Cache[cachekey]);
            if (cardtypeenable == "Y")
            {

                lblFamilyType.Visible = true;
                ddlFamilyType.Items.Clear();
                ddlFamilyType.Visible = true;
                //trFamilyCardVillageTalukLabels.Visible = true;
                //trFamilyCardVillageTalukValues.Visible = true;
                flag = true;
                cachekey = entitycode + "_PayerFamilyType";
                if (Cache[cachekey] == null)
                {
                    objFamilyMasterBAL.GetFamilyType(entitycode);
                }
                dt = (DataTable)Cache[cachekey];
                ddlFamilyType.DataSource = dt;
                ddlFamilyType.DataTextField = Convert.ToString(dt.Columns[1]);
                ddlFamilyType.DataValueField = Convert.ToString(dt.Columns[0]);
                ddlFamilyType.DataBind();

                ddlFamilyType.Items.Insert(0, "Select Family Type");
                ddlFamilyType.Items[0].Value = "0";

		if (dt.Rows.Count == 1)
                {
                    if (ddlFamilyType.Items.FindByValue(dt.Rows[0][0].ToString().Trim()) != null)
                    {
                        ddlFamilyType.ClearSelection();
                        ddlFamilyType.Items.FindByValue(dt.Rows[0][0].ToString().Trim()).Selected = true;
                    }
                }
            }
            else
            {
                lblFamilyType.Visible = false;
                ddlFamilyType.Visible = false;
            }

            if (flag == false)
            {
                //trFamilyCardVillageTalukLabels.Visible = false;
                //trFamilyCardVillageTalukValues.Visible = false;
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

    private bool FinalValidation()
    {
        

        long num;
        bool isempid = false;

        if (!String.IsNullOrEmpty(hidHospCode.Value) &&  hidHospCode.Value != Convert.ToString(Session["entitycode"]))
        {
            Session["msg"] = "Invalid Login.";
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = "Invalid Login.";
            Response.Redirect("DraftInbox.aspx");
            return false;
        }

        if (TxtTPAID.Text.Trim().Length < 3)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = "Please Enter URN No.";
            return false;
        }
        if (TxtTPAID.Text.Trim().Length != 22 && TxtTPAID.Text.Trim().Length > 0)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = "Please Enter URN No (22 chr.).";
            return false;
        }
        if (!objHelperBAL.checkNumeric(TxtTPAID.Text.Trim()))
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = "Please Enter the URN No in Numbers.";
            return false;
        }

        if (txtFamilyCardNo.Text.Trim().Length < 3)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = "Please Enter Family Card No.";
            return false;
        }
        if (txtFamilyCardNo.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtFamilyCardNo.Text.Trim()))
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = specialCharError + " in Ration Card No./Family Card No.";
            return false;
        }
        if (DdlProvider.SelectedIndex == 0)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = "Please Select Tpa/Payer.";
            return false;
        }
        if (!String.IsNullOrEmpty(Request.Form["txtAadharCardNo"]) && IsNumeric(Request.Form["txtAadharCardNo"].ToString()) == false)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = "Please Enter Aadhar CardNo in Numbers.";
            return false;
        }
        if (!String.IsNullOrEmpty(Request.Form["txtAadharCardNo"]) && Request.Form["txtAadharCardNo"].ToString().Length != 12 &&  Request.Form["txtAadharCardNo"].ToString().Length >0)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = "Please Enter 12 digit Aadhar CardNo.";
            return false;
        }
        if (ddlFamilyCardType.SelectedIndex == 0)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = "Please Select Card Type.";
            return false;
        }
        if (txtEnrolmentTypeDesc.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtEnrolmentTypeDesc.Value))
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = specialCharError + " in Enrolled Type .";
            return false;
        }
        if (DDLtpaZone.SelectedIndex == 0)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = "Please Select Payer Zone.";
            return false;
        }
        if (txtFamilyHeadName.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtFamilyHeadName.Value))
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = specialCharError + " in Family Head Name.";
            txtFamilyHeadName.Disabled = false;
            return false;
        }
        if (txtPatientName.Text.Trim().Length < 3)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = "Please Enter the Patient Name.";
            return false;
        }
        if (!objHelperBAL.checkSpecialChar(txtPatientName.Text))
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = specialCharError + " in Patient Name.";
            return false;
        }
        if (ddlmastercast.SelectedIndex == 0)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = "Please Select Member Caste/Category.";
            return false;
        }

        if (txtDateOfBirth.Value.Trim().Length != 10 && txtage.Value.Trim().Length < 1)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = "Please Enter Date Of Birth(DD/MM/YYYY) or Age(in num).";
            return false;
        }
        if (txtDateOfBirth.Value.Length == 10 && !objHelperBAL.checkDate(txtDateOfBirth.Value.Trim()))
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = "DOB format is wrong.";
            return false;
        }
        num = 0;
        if (txtage.Value.Trim().Length > 0 && !Int64.TryParse(txtage.Value.Trim(), out num))
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = "Please Enter Age In Number.";
            return false;
        }
        if (txtage.Value.Length > 0 && DDlage.SelectedIndex == 0)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = "Please Select Age (years/months/days).";
            return false;
        }
        if (txtage.Value.Length == 0 && DDlage.SelectedIndex > 0 || num == 0 && DDlage.SelectedIndex > 0)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = "Please Enter the Age.";
            return false;
        }
        if (ddlGender.SelectedIndex == 0)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = "Please Select Gender.";
            return false;
        }
        //if (TxtVillage.Text.Trim().Length > 0 && !objHelperBAL.checkCharWithSpace(TxtVillage.Text))
        if (TxtVillage.Text.Trim().Length > 0)
        {
            string[] blacklist = new string[] { "'", "--", ";", "<", "/>", "/*", "*/" };
            for (int i = 0; i < blacklist.Length; i++)
            {
                if (TxtVillage.Text.Trim().Contains(blacklist[i].ToString()))
                {
                    divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = "Please Enter characters only in Village.";
                    return false;
                }
            }
        }
        if (TxtCityTB.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtCityTB.Text))
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = "Please Enter characters only in City.";
            return false;
        }
        if (TxtDistrict.Text.Trim().Length > 0 && !objHelperBAL.checkCharWithSpace(TxtDistrict.Text))
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = "Please Enter characters only in District.";
            return false;
        }
        if (TxtPostalCodeTB.Text.Trim().Length < 6)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = "Please Enter 6 Digit Postal Code.";
            return false;
        } 
        if (TxtPostalCodeTB.Text.Trim().Length > 0 && TxtPostalCodeTB.Text.Trim().Length < 6)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = "Please Enter 6 Digit Postal Code in Numbers.";
            return false;
        }
        if (TxtPostalCodeTB.Text.Trim().Length == 6 && !objHelperBAL.checkNumeric(TxtPostalCodeTB.Text.Trim()))
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = "Please Enter Valid Postal Code [ in Numbers ].";
            return false;
        }
        if (TxtState.Text.Trim().Length > 0 && !objHelperBAL.checkCharWithSpace(TxtState.Text))
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = "Please Enter characters only in State.";
            return false;
        }
        if (TxtCountryTB.Text.Trim().Length > 0 && !objHelperBAL.checkCharWithSpace(TxtCountryTB.Text))
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = "Please Enter characters only in Country.";
            return false;
        }
        if (txtAddress.Value.Trim().Length < 3 )
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = "Please Enter the Address.";
            return false;
        }
        if (txtAddress.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtAddress.Value))
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = specialCharError + " in Address.";
            return false;
        }
        if (txtMobileNo.Value.Trim().Length < 10)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = "Please Enter 10 Digit Mobile Number.";
            return false;
        } 
        if (txtMobileNo.Value.Trim().Length > 0 && txtMobileNo.Value.Trim().Length < 10)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = "Please Enter Valid 10 Digit Mobile Number.";
            return false;
        }
        if (txtMobileNo.Value.Trim().Length == 10 && !objHelperBAL.checkNumeric(txtMobileNo.Value.Trim()))
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = "Please Enter Valid Member Mobile No [ in Numbers ].";
            return false;
        }
        if (txtMail.Value.Trim().Length > 0 && !objHelperBAL.IsEmail(txtMail.Value.Trim()))
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = "Please Enter Valid Email id.";
            return false;
        }
        if (txtMail.Value.Trim().Length > 0 && objHelperBAL.CheckBlackList(txtMail.Value.Trim()))
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = specialCharError + " in Email id.";
            return false;
        }
        if (txtCardIssueDate.Value.Length > 0 && !objHelperBAL.checkDate(txtCardIssueDate.Value.Trim()))
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = "Card Issue Date format is wrong.";
            return false;
        }
        if (txtInsurComp.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtInsurComp.Text.Trim()))
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = specialCharError + " in Insurance Company.";
            return false;
        }
        if (txtDateReportingNWH.Value.Length > 0 && !objHelperBAL.checkDate(txtDateReportingNWH.Value.Trim()))
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = "Reporting Date format is wrong.";
            return false;
        }
        if (txtPatientIPNo.Value.Trim().Length < 3)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = "Please Enter the Patient IP No.";
            return false;
        }
        if (txtPatientIPNo.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtPatientIPNo.Value.Trim()))
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = specialCharError + " in Patient IP No.";
            return false;
        }
       
      
        if ((!ckbHC.Checked) && (ddlReferrer.SelectedIndex == 0))
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = "Please Select Referrer Type.";
            return false;
        }
        if ((ckbHC.Checked) && (TxtReferalId.Text.Length < 2))
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = "Please enter referral ID.";
            return false;
        }
        if (TxtReferalId.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtReferalId.Text.Trim()))
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = specialCharError + " in Referal ID.";
            return false;
        }
        if (txtAttendeeName.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtAttendeeName.Text.Trim()))
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = specialCharError + " in Attendee Name.";
            return false;
        }
        if (txtreferaldate.Value.Length > 0 && !objHelperBAL.checkDate(txtreferaldate.Value.Trim()))
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = "Date of Referal Date format is wrong.";
            return false;
        }
        if ((ckbHC.Checked) && (txtreferaldate.Value.Length < 2))
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = "Please enter referal date.";
            return false;
        }
        if (txtReferredHospital.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtReferredHospital.Text.Trim()))
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = specialCharError + " in Referal Hospital.";
            return false;
        }
        if (txtPatinetHCvillage.Text.Trim().Length > 0 && !objHelperBAL.checkCharWithSpace(txtPatinetHCvillage.Text.Trim()))
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = "Please Enter characters only in Patinet village.";
            return false;
        }
        if (txtReferrerRemarks.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtReferrerRemarks.Text.Trim()))
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = specialCharError + " in Referal Remarks.";
            return false;
        }
        if (txtUploadFilesRemarks1.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtUploadFilesRemarks1.Text.Trim()))
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = specialCharError + " in Upload Remarks 1.";
            return false;           
        }
        if (txtUploadFilesRemarks2.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtUploadFilesRemarks2.Text.Trim()))
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = specialCharError + " in Upload Remarks 2.";
            return false;
        }
        //Added by karthi on 28/04/2014 - upload video files
        FileUpload[] upfileControls = { fupUploadFiles1, fupUploadFiles2 };
        string chkname = "";
        string refno = string.Empty;
        if (decrefno != null)
        {
            refno = decrefno.ToString().Trim();
        }
        // added by karthi 25/06/2015
        if (fupUploadFiles1.PostedFile.FileName == "" && fupUploadFiles2.PostedFile.FileName == "" && LBFile1.Text.ToString() == "" && LBFile2.Text.ToString() == "" && lbl_fupUploadFiles1.Text.ToString()=="" && lbl_fupUploadFiles2.Text.ToString()=="")
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Upload File(s).');", true);
            return false;
        }
        for (int i = 0; i < 2; i++)
        {            
            if (upfileControls[i].PostedFile != null)
            {
                chkname = System.IO.Path.GetFileName(upfileControls[i].PostedFile.FileName);
                if (chkname != "")
                {
                    //added by Karthick on 25-06-2015 - file upload validation same file name
                    for (int k = 0; k < 2; k++)
                    {
                        if (i != k && upfileControls[k].PostedFile != null)
                        {
                            if (upfileControls[i].PostedFile.FileName.ToLower().Equals(upfileControls[k].PostedFile.FileName.ToLower()))
                            {
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The fileName " + upfileControls[k].PostedFile.FileName + " contains dupliacte...');", true);
                                return false;
                            }
                        }
                    }
					if (upfileControls[i].PostedFile.FileName.Length > upload_filelength)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The fileName " + upfileControls[i].PostedFile.FileName + " length should be less than or equal to " + upload_filelength + ". Please rename and upload... ');", true);
                        return false;
                    }
                    // preauth draft
                    if (decreqtype == null && (LBFile1.Text.ToLower().Equals(refno.ToLower() + "_1_" + upfileControls[i].PostedFile.FileName.ToLower()) || LBFile2.Text.ToLower().Equals(refno.ToLower() + "_1_" + upfileControls[i].PostedFile.FileName.ToLower())))
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The fileName already uploaded... ');", true);
                        return false;
                    }
					if ((upfileControls[i].PostedFile.ContentLength > 0) && (upfileControls[i].PostedFile.ContentLength < UploadFileMaxSize))
                    {
                        //string fileExt = System.IO.Path.GetExtension(upfileControls[i].PostedFile.FileName);
                        if (File.Exists(Temppath + @"\" + upfileControls[i].FileName))
                        {
                            string extension = System.IO.Path.GetExtension(Temppath + @"\" + upfileControls[i].FileName).ToLowerInvariant();
                            if (extension == ".pdf" || extension == ".jpeg" || extension == ".jpg" || extension == ".gif")
                            {
                            }
                            else
                            {
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Only pdf, jpg and jpeg File Format is Allowed. Please check file " + upfileControls[i].PostedFile.FileName + ".');", true);
                                return false;
                            }
                        }
                        else if (objUnZipFile.CheckFileExtension(upfileControls[i]) == false)
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Only pdf, jpg and jpeg File Format is Allowed. Please check file " + upfileControls[i].PostedFile.FileName + ".');", true);
                            return false;
                        }
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('File cannot be uploaded...Size should be less than " + Uploadinmb + " MB ');", true);
                        return false;
                    }
                }
            }

        }
        //END
        
        return true;
        
    }

    //private bool checkFileExtension(FileUpload fuImage)
    //{
    //    // DICTIONARY OF ALL IMAGE FILE HEADER
    //    Dictionary<string, byte[]> imageHeader = new Dictionary<string, byte[]>();
    //    imageHeader.Add("JPG", new byte[] { 0xFF, 0xD8, 0xFF, 0xE0 });
    //    imageHeader.Add("JPEG", new byte[] { 0xFF, 0xD8, 0xFF, 0xE0 });
    //    imageHeader.Add("PNG", new byte[] { 0x89, 0x50, 0x4E, 0x47 });
    //    //imageHeader.Add("TIF", new byte[] { 0x49, 0x49, 0x2A, 0x00 });
    //    //imageHeader.Add("TIFF", new byte[] { 0x49, 0x49, 0x2A, 0x00 });
    //    imageHeader.Add("GIF", new byte[] { 0x47, 0x49, 0x46, 0x38 });
    //    imageHeader.Add("BMP", new byte[] { 0x42, 0x4D });
    //    //imageHeader.Add("ICO", new byte[] { 0x00, 0x00, 0x01, 0x00 });

    //    byte[] header;
    //    if (fuImage.HasFile)
    //    {
    //        // GET FILE EXTENSION
    //        string fileExt;
    //        fileExt = fuImage.FileName.Substring(fuImage.FileName.LastIndexOf('.') + 1).ToUpper();

    //        // CUSTOM VALIDATION GOES HERE BASED ON FILE EXTENSION IF ANY

    //        byte[] tmp = imageHeader[fileExt];
    //        header = new byte[tmp.Length];

    //        // GET HEADER INFORMATION OF UPLOADED FILE
    //        fuImage.FileContent.Read(header, 0, header.Length);

    //        if (CompareArray(tmp, header))
    //        {
    //            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = "Valid ." + fileExt + " file.";
    //            // VALID HEADER INFORMATION 
    //            // CODE TO PROCESS FILE
    //            return true;
    //        }
    //        else
    //        {
    //            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = "Invalid ." + fileExt + " file.";
    //            // INVALID HEADER INFORMATION
    //            return false;
    //        }
    //    }
    //    else
    //    {
    //        divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = "Please select image file.";
    //        return false;
    //    }

    //}

    //private bool CompareArray(byte[] a1, byte[] a2)
    //{
    //    if (a1.Length != a2.Length)
    //        return false;

    //    for (int i = 0; i < a1.Length; i++)
    //    {
    //        if (a1[i] != a2[i])
    //            return false;
    //    }

    //    return true;
    //}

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
    private string[] UploadDocuement(FileUpload[] FileUploadDoc, string reffno)
    {
        string ext = string.Empty;
        string[] ArrFileNames = new string[2];
        string strFilename = string.Empty;
        int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);

        for (int i = 0; i < FileUploadDoc.Length; i++)
        {
            if (FileUploadDoc[i].HasFile)
            {
                string SaveLocation = fBAL.getUploadPath("PREAUTH"); //added by Karthick on 15-12-2014 - file upload download
                strFilename = "";
                ext = System.IO.Path.GetExtension(FileUploadDoc[i].PostedFile.FileName);
                strFilename = System.IO.Path.GetFileName(FileUploadDoc[i].PostedFile.FileName);
                strFilename = objUnZipFile.ReplaceSpecialCharacters(strFilename);                
                if (reffno.Length < 3)
                {
                    reffno = hidRefno.Value;
                }
                
                if (Session[FileUploadDoc[i].ClientID] != null)
                {
                    FileInfo fileInfo = new FileInfo(Temppath + @"\" + strFilename);
                    if ((fileInfo.Length > 0) && (fileInfo.Length < UploadFileMaxSize))
                    {
                        string strFilename1 = reffno + "_1_" + strFilename;
                        if (strFilename1.Length > 200)
                        {
                            strFilename1 = strFilename1.Substring(0, 196);
                            strFilename1 = strFilename1 + "...";
                        }
                        SaveLocation = SaveLocation + strFilename1;
                        
                        if (File.Exists(Temppath + @"\" + strFilename))
                        {
                            File.Move(Temppath + @"\" + strFilename, SaveLocation);
                        }
                        else
                        {
                            //FileUploadDoc[i].PostedFile.SaveAs(SaveLocation);
                        }
                        ArrFileNames[i] = strFilename;
                        strFilename = "";
                    }
                }
                else if ((FileUploadDoc[i].PostedFile.ContentLength > 0) && (FileUploadDoc[i].PostedFile.ContentLength < UploadFileMaxSize))
                {
                    //hidRefno.Value
                    strFilename = reffno + "_1_" + strFilename;
                    if (strFilename.Length > 200)
                    {
                        strFilename = strFilename.Substring(0, 196);
                        strFilename = strFilename + "...";
                    }
                    SaveLocation = SaveLocation + strFilename;
                    FileUploadDoc[i].PostedFile.SaveAs(SaveLocation);
                    ArrFileNames[i] = strFilename;
                    strFilename = "";
                }
                else
                {
                    ArrFileNames[i] = "";
                }
            }
        }
        return ArrFileNames;
    }

    private void FillDraftDetails(string refno)
    {
        objPreauthDraftBAL = new PreauthDraftBAL();
        objMasterCardBAL = new MasterCardBAL();
        objEmergencyPreauthDraftBAL = new EmergencyPreauthDraftBAL();
        DataTable dt = new DataTable();
        string draftstatus = "";
        try
        {
            if (decStatus != null)
            {
                draftstatus = Convert.ToString(decStatus);
            }
            string providercode = Convert.ToString(Session["entitycode"]);
            if (draftstatus.Equals("EMERGENCY"))
            {
                dt = objEmergencyPreauthDraftBAL.FillPayerCoordDraftDetails(refno, providercode);
                ckbHC.Enabled = false; //Added by Nithya on 22-04-2014 - Health Camp
            }
            else
            {
                dt = objPreauthDraftBAL.FillDraftDetails(refno, providercode);
            }
            
            if (dt.Rows.Count > 0)
            {


                DataRow drow = dt.Rows[0];
                btnSubmit.Text = "Update";
                hidHospCode.Value = drow["HOSP_CODE"].ToString();
                string TPACodeY = drow["TPA_CODE"].ToString();
                CustomizeLabelText(TPACodeY);
                txtPatientName.Text = drow["PATIENT_NAME"].ToString();
                //txtDateOfBirth.Value = drow["DATE_OF_BIRTH1"].ToString();
                txtDateOfBirth.Value = drow["DATE_OF_BIRTH1"].ToString() == "01/01/1900" ? string.Empty : drow["DATE_OF_BIRTH1"].ToString();
                txtFamilyHeadName.Value = drow["FAMILY_HEAD_NAME"].ToString();
                if (ddlGender.Items.FindByValue(drow["GENDER"].ToString().Trim()) != null)
                {
                    ddlGender.ClearSelection();
                    ddlGender.Items.FindByValue(drow["GENDER"].ToString().Trim()).Selected = true;
                }
                GetAffiliatedProvider();
                if (DdlProvider.Items.FindByValue(drow["TPA_CODE"].ToString()) != null)
                {
                    DdlProvider.ClearSelection();
                    DdlProvider.Items.FindByValue(drow["TPA_CODE"].ToString()).Selected = true;
                    fillZone();
                    //TR_Village.Visible = true;
                    TxtVillage.Visible = true;
                    //TxtCityTB.Visible = true;
                }
                if (draftstatus.Equals("EMERGENCY"))
                {
                    DdlProvider.Enabled = false;
                }
                if (DDLtpaZone.Items.FindByText(drow["PAYER_ZONE"].ToString()) != null)
                {
                    DDLtpaZone.ClearSelection();
                    DDLtpaZone.Items.FindByText(drow["PAYER_ZONE"].ToString()).Selected = true;
                }
                txtFamilyCardNo.Text = drow["FAMILY_CARD_NO"].ToString();
                //Added by Nithya on 19/11/2014 - enrolmentType
                if (!String.IsNullOrEmpty(drow["enrolmentTypeID"].ToString()))
                {
                    hidEnrolmentType.Value = drow["enrolmentTypeID"].ToString();
                    txtEnrolmentTypeDesc.Value = drow["EnrolementTypeDescDisp"].ToString();
                }
                else
                {
                    hidEnrolmentType.Value = "0";
                    txtEnrolmentTypeDesc.Value = "None";
                }
                //Added by Nithya on 27/12/2018 - pmjay flag
                if (!String.IsNullOrEmpty(drow["PmjayFlagID"].ToString()))
                {
                    hidPmjayFlag.Value = drow["PmjayFlagID"].ToString();
                    lblPmjayFlag.Text = drow["PmjayFlagDescDisp"].ToString();
                }
                else
                {
                    hidPmjayFlag.Value = "0";
                    lblPmjayFlag.Text = "NOT MAPPED";
                }
                //Added by Nithya on 10/01/2018 - Aadhaar Seeding
                lblAadhaarSeeding.Text = drow["AADHAARSEEDING"].ToString() == "Y" ? "Yes" : "No";
                hidAadhaarSeeding.Value = drow["AadhaarSeeding"].ToString();
                //Added by Karthick Aadhar Card No on 19/01/2015
                //txtAadharCardNo.Text = drow["AADHAR_CARD_NO"].ToString();
                ViewState["AADHAR_CARD_NO"] = drow["AADHAR_CARD_NO"].ToString();

                txtage.Value = drow["AGE"].ToString();
                if (DDlage.Items.FindByValue(drow["AGE_Time"].ToString()) != null)
                {
                    DDlage.ClearSelection();
                    DDlage.Items.FindByValue(drow["AGE_Time"].ToString()).Selected = true;
                }
                ddlRelationWithHead.Items.AddRange(objHelperBAL.GetRelation());
                if (ddlRelationWithHead.Items.FindByText(drow["RELATION_WITH_HEAD"].ToString()) != null)
                {
                    ddlRelationWithHead.ClearSelection();
                    ddlRelationWithHead.Items.FindByText(drow["RELATION_WITH_HEAD"].ToString()).Selected = true;
                }
                txtCardIssueDate.Value = drow["CARD_ISSUE_DATE1"].ToString();
                if (Convert.ToBoolean(drow["IS_CHILD"].ToString()))
                {
                    string ischild = "1";
                    ddlIsChild.ClearSelection();
                    ddlIsChild.Items.FindByValue(ischild).Selected = true;
                }
                else
                {
                    string ischild = "0";
                    ddlIsChild.ClearSelection();
                    ddlIsChild.Items.FindByValue(ischild).Selected = true;
                }
                txtDateReportingNWH.Value = drow["DATE_REPORTING_NWH1"].ToString();
                txtMobileNo.Value = drow["MOBILE"].ToString();
                TxtCityTB.Text = drow["PATIENT_TALUK"].ToString();
                txtAddress.Value = drow["ADDRESS"].ToString();
                TxtState.Text = drow["PATIENT_STATE"].ToString();
                if (ddlFamilyType.Items.FindByText(drow["FAMILY_TYPE"].ToString()) != null)
                {
                    ddlFamilyType.ClearSelection();
                    ddlFamilyType.Items.FindByText(drow["FAMILY_TYPE"].ToString()).Selected = true;
                }
                if (ddlFamilyCardType.Items.FindByText(drow["FAMILY_CARD_TYPE"].ToString()) != null)
                {
                    ddlFamilyCardType.ClearSelection();
                    ddlFamilyCardType.Items.FindByText(drow["FAMILY_CARD_TYPE"].ToString()).Selected = true;
                }
                txtPatientIPNo.Value = drow["PATIENT_IP_NO"].ToString();
                ddlMaritalStatus.Items.AddRange(objHelperBAL.GetMaritalStatus());
                if (ddlMaritalStatus.Items.FindByText(drow["MARITAL_STATUS"].ToString()) != null)
                {
                    ddlMaritalStatus.ClearSelection();
                    ddlMaritalStatus.Items.FindByText(drow["MARITAL_STATUS"].ToString()).Selected = true;
                }
                ddlmastercast.Items.AddRange(objHelperBAL.GetCaste());
                if (ddlmastercast.Items.FindByText(drow["CASTE"].ToString()) != null)
                {
                    ddlmastercast.ClearSelection();
                    ddlmastercast.Items.FindByText(drow["CASTE"].ToString()).Selected = true;
                }
                txtMail.Value = drow["EMAIL"].ToString();
                TxtVillage.Text = drow["PATIENT_VILLAGE"].ToString();
                TxtDistrict.Text = drow["PATIENT_DISTRICT"].ToString();
                TxtCountryTB.Text = drow["PATIENT_COUNTRY"].ToString();
                TxtPostalCodeTB.Text = drow["PINCODE"].ToString();
                //if (DdlInsComp.Items.FindByValue(drow["INSURANCE_COMP_CODE"].ToString()) != null)
                //{
                //    DdlInsComp.ClearSelection();
                //    DdlInsComp.Items.FindByValue(drow["INSURANCE_COMP_CODE"].ToString()).Selected = true;
                //}
                txtInsurComp.Text = drow["ENTITYNAME"].ToString();
                HidInsCode.Value = drow["INSURANCE_COMP_CODE"].ToString();
                if (draftstatus.Equals("EMERGENCY"))
                {
                    FillRereralDetails(drow["TPA_CODE"].ToString());
                }
                else
                {
                    FillRereralDetails(DdlProvider.SelectedItem.Value);
                }

                //Added By Nithya on 22-04-2014 - Health Camp
                int attendeeID = 0;
                if (!draftstatus.Equals("EMERGENCY"))
                {
                    attendeeID = Convert.ToInt32(drow["HCAttendeeId"].ToString());
                }
                if (attendeeID > 0)
                {
                    ckbHC.Checked = true;
                    ddlReferrer.SelectedItem.Text = Convert.ToString(drow["REFERAL_TYPE"]);
                    txtreferaldate.Value = drow["DATE_OF_REFERAL1"].ToString();
                    TxtReferalId.Text = drow["REFERAL_ID"].ToString();
                    txtAttendeeName.Text = drow["ATTENDEENAME"].ToString();
                    txtPatinetHCvillage.Text = drow["ATTENDEEVILAGE"].ToString();
                    txtReferredHospital.Text = drow["ATTENDEEHOSP"].ToString();
                    ddlReferrer.Enabled = false;
                    txtreferaldate.Disabled = true;
                    TxtReferalId.ReadOnly = true;
                    txtAttendeeName.ReadOnly = true;
                    txtPatinetHCvillage.ReadOnly = true;
                    txtReferredHospital.ReadOnly = true;

                }
                else
                {
                    try
                    {
                        if (ddlReferrer.Items.FindByText(drow["REFERAL_TYPE"].ToString()) != null)
                        {
                            ddlReferrer.ClearSelection();
                            ddlReferrer.Items.FindByText(drow["REFERAL_TYPE"].ToString()).Selected = true;
                        }
                    }
                    catch (Exception)
                    {
                        if (ddlReferrer.Items.FindByValue(drow["REFERAL_TYPE"].ToString()) != null)
                        {
                            ddlReferrer.ClearSelection();
                            ddlReferrer.Items.FindByValue(drow["REFERAL_TYPE"].ToString()).Selected = true;
                        }
                    }

                    txtreferaldate.Value = drow["DATE_OF_REFERAL1"].ToString();
                    TxtReferalId.Text = drow["REFERAL_ID"].ToString();                    
                    if (!draftstatus.Equals("EMERGENCY"))
                    {
                        txtAttendeeName.Text = drow["ATTENDEENAME"].ToString();
                        txtReferredHospital.Text = drow["ATTENDEEHOSP"].ToString();
                        txtPatinetHCvillage.Text = drow["ATTENDEEVILAGE"].ToString();
                    }
                }
                //End
                
                txtReferrerRemarks.Text = drow["REFERRER_REMARKS"].ToString();
                TxtTPAID.Text = drow["PR_TPAID"].ToString();
                if (drow["UPLOAD_FILE1"].ToString().Length > 3)
                {
                    LBFile1.Text = drow["UPLOAD_FILE1"].ToString();
                    LBFile1.Visible = true;
                    txtUploadFilesRemarks1.Text = drow["UPLOAD_FILE1_REMARKS"].ToString();
                }
                if (drow["UPLOAD_FILE2"].ToString().Length > 3)
                {
                    LBFile2.Text = drow["UPLOAD_FILE2"].ToString();
                    LBFile2.Visible = true;
                    txtUploadFilesRemarks2.Text = drow["UPLOAD_FILE2_REMARKS"].ToString();
                }
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("FillDraftDetails() ->  " + refno + "-" +  ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("FillDraftDetails() ->  " + refno + "-" + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
        finally
        {
            if (dt != null)
                dt.Dispose();
        }
    }

    protected void Download_Click(string filename)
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
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('This file does not exist in the Server.');", true);
        }
    }

    private void FillRereralDetails(string entitycode)
    {
        DataTable dt = null;
        ReferralTypeMasterBAL objReferralTypeMasterBAL = null;
        try
        {
            objReferralTypeMasterBAL = new ReferralTypeMasterBAL();
            dt = new DataTable();
            //string entitycode = DdlProvider.SelectedItem.Value.ToString();
            dt = objReferralTypeMasterBAL.FillReferralTypeDetails(entitycode);
            ddlReferrer.DataSource = dt;
            ddlReferrer.DataValueField = dt.Columns[0].ToString();
            ddlReferrer.DataTextField = dt.Columns[1].ToString();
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

    private string getinscode(string instext)
    {
        objPreauthDraftBAL = new PreauthDraftBAL();
        string inscode = "";
        try
        {
            inscode = objPreauthDraftBAL.getinscode(instext);
        }
        finally
        {

        }
        return inscode;
    }

    private void CustomizeLabelText(string TPACodeY)
    {
        try
        {
            objWebFormMasterBAL = new WebFormMasterBAL();
            objLabelTextMasterBAL = new LabelTextMasterBAL();
            string formid = objWebFormMasterBAL.GetFormID("PreAuthDraftReq.aspx", "cghs/");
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
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("CustomizeLabelText ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }

    }

    public void LoadMembInfo(string policyno)
    {
        objPreauthDraftBAL = new PreauthDraftBAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objPreauthDraftBAL.LoadMembInfo(policyno);
            ddlDependents.Visible = true;
            ddlDependents.DataSource = dt;
            ddlDependents.DataTextField = Convert.ToString(dt.Columns["APPLICANTNAME_V"]);
            ddlDependents.DataValueField = Convert.ToString(dt.Columns["MEMBERID"]);
            ddlDependents.DataBind();

            ddlDependents.Items.Insert(0, "Select Patient");
            ddlDependents.Items[0].Value = "0";
            
            //Added by Nithya on 22-04-2014 - Health Camp
            ckbHC.Checked = false;
            txtFamilyCardNo.Enabled = true;
            TxtTPAID.Enabled = false;

            hidEnrolmentType.Value = "0";
            txtEnrolmentTypeDesc.Value = "None";
            hidPmjayFlag.Value = "0";
            lblPmjayFlag.Text = "NOT MAPPED";
            lblAadhaarSeeding.Text = "No";
            hidAadhaarSeeding.Value = "N";
            bool isEnrolmentType = false;
            if (dt.Rows.Count == 0) //not in member portal
            {
                GetAffiliatedProvider();
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('URN No is not Available.');", true);
                isEnrolmentType = true;
                //ModalPopupEnrolmentType.Show();  
                ModalPopupAadhaarSeeding.Show();
            }
            if (dt.Rows.Count > 0)
            {
                LoadMemberPolicyInfo(dt);
                //Added by Nithya on 27/11/2014 - Enrolment Type
                //if (String.IsNullOrEmpty(dt.Rows[0]["enrolmentType"].ToString()) || dt.Rows[0]["enrolmentType"].ToString()=="6")
                //{
                //    isEnrolmentType = true;
                //    ModalPopupEnrolmentType.Show();
                //}
                //Added by Nithya on 10/01/2018 - Aadhaar Seeding
                if (String.IsNullOrEmpty(dt.Rows[0]["AadhaarSeeding"].ToString()) || dt.Rows[0]["AadhaarSeeding"].ToString() == "N")
                {
                    isEnrolmentType = true;
                    ModalPopupAadhaarSeeding.Show();
                }
                else
                {
                    if (String.IsNullOrEmpty(dt.Rows[0]["enrolmentType"].ToString()) || dt.Rows[0]["enrolmentType"].ToString() == "6")
                    {
                        isEnrolmentType = true;
                        ModalPopupEnrolmentType.Show();
                    }
                }
            }
            if (isEnrolmentType == false)
            {
                showHealthCampByUrnNo();
            }

            //Details from HealthCamp
            /*DataTable HCdt = new DataTable();
            objPreauthDraftBAL = new PreauthDraftBAL();
            HCdt = objPreauthDraftBAL.getHealthCampDetailsByURN(policyno);
            if (HCdt.Rows.Count > 0)
            {
                GV_HCdetails.DataSource = HCdt;
                GV_HCdetails.DataBind();
                ModalPopupExtender3.Show();
            }
            else
            {
                ckbHC.Checked = false;
                if (dt.Rows.Count == 0) //not in member portal
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('URN No is not Available.');", true);
                }
                else //urn not in healthcamp
                {
                    ClearHealthCampControls();
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Health camp details are not available');", true);
                }
            }*/
            //END
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    public void LoadAadhaarMembInfo(string AadhaarId)
    {
        objPreauthDraftBAL = new PreauthDraftBAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objPreauthDraftBAL.LoadAadhaarMembInfo(AadhaarId);
            ddlDependents.Visible = true;
            ddlDependents.DataSource = dt;
            ddlDependents.DataTextField = Convert.ToString(dt.Columns["APPLICANTNAME_V"]);
            ddlDependents.DataValueField = Convert.ToString(dt.Columns["MEMBERID"]);
            ddlDependents.DataBind();

            ddlDependents.Items.Insert(0, "Select Patient");
            ddlDependents.Items[0].Value = "0";

            //Added by Nithya on 22-04-2014 - Health Camp
            ckbHC.Checked = false;
            txtFamilyCardNo.Enabled = true;
            TxtTPAID.Enabled = false;

            hidEnrolmentType.Value = "0";
            txtEnrolmentTypeDesc.Value = "None";
            hidPmjayFlag.Value = "0";
            lblPmjayFlag.Text = "NOT MAPPED";
            lblAadhaarSeeding.Text = "No";
            hidAadhaarSeeding.Value = "N";
            bool isEnrolmentType = false;
            if (dt.Rows.Count == 0) //not in member portal
            {
                GetAffiliatedProvider();
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('URN No is not Available.');", true);
                isEnrolmentType = true;
                ModalPopupEnrolmentType.Show();
            }
            if (dt.Rows.Count > 0)
            {
                LoadMemberPolicyInfo(dt);
                //Added by Nithya on 27/11/2014 - Enrolment Type
                if (String.IsNullOrEmpty(dt.Rows[0]["enrolmentType"].ToString()) || dt.Rows[0]["enrolmentType"].ToString() == "6")
                {
                    isEnrolmentType = true;
                    ModalPopupEnrolmentType.Show();
                }
            }
            if (isEnrolmentType == false)
            {
                showHealthCampByUrnNo();
            }

            //Details from HealthCamp
            /*DataTable HCdt = new DataTable();
            objPreauthDraftBAL = new PreauthDraftBAL();
            HCdt = objPreauthDraftBAL.getHealthCampDetailsByURN(policyno);
            if (HCdt.Rows.Count > 0)
            {
                GV_HCdetails.DataSource = HCdt;
                GV_HCdetails.DataBind();
                ModalPopupExtender3.Show();
            }
            else
            {
                ckbHC.Checked = false;
                if (dt.Rows.Count == 0) //not in member portal
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('URN No is not Available.');", true);
                }
                else //urn not in healthcamp
                {
                    ClearHealthCampControls();
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Health camp details are not available');", true);
                }
            }*/
            //END
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    private void LoadFamilyCardMembInfo(string familycardno)
    {
        objPreauthDraftBAL = new PreauthDraftBAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objPreauthDraftBAL.LoadFamilyCardMembInfo(familycardno);
            ddlDependents.Visible = true;
            ddlDependents.DataSource = dt;
            ddlDependents.DataTextField = Convert.ToString(dt.Columns["APPLICANTNAME_V"]);
            ddlDependents.DataValueField = Convert.ToString(dt.Columns["MEMBERID"]);
            ddlDependents.DataBind();

            ddlDependents.Items.Insert(0, "Select Patient");
            ddlDependents.Items[0].Value = "0";

            //Added by Nithya 20 21/03/2014 - Health Camp
            ckbHC.Checked = false;
            txtFamilyCardNo.Enabled = false;
            TxtTPAID.Enabled = true;

            hidEnrolmentType.Value = "0";
            txtEnrolmentTypeDesc.Value = "None";
            hidPmjayFlag.Value = "0";
            lblPmjayFlag.Text = "NOT MAPPED";
            lblAadhaarSeeding.Text = "No";
            hidAadhaarSeeding.Value = "N";
            bool isEnrolmentType = false;
            if (dt.Rows.Count == 0) //not in member portal
            {
                string cardno = TxtTPAID.Text.Trim();

                if (cardno != string.Empty)
                {
                    if (cardno.Length == 22)
                    {
                        string card = cardno.Substring(4, 2).Trim();
                        if (cardno.Substring(0, 4) == "0133" && Convert.ToInt64(card.Trim()) <= 38)
                        {
                            LoadMembInfo(cardno);
                            isEnrolmentType = true;
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Invalid URN Number.');", true);
                        }
                    }
                }
                else
                {
                    GetAffiliatedProvider();
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Card No is not Available.');", true);
                    isEnrolmentType = true;
                    //ModalPopupEnrolmentType.Show();
                    ModalPopupAadhaarSeeding.Show();
                }
            }
            if (dt.Rows.Count > 0)
            {
                int isexist = 0;
                if (!string.IsNullOrEmpty(dt.Rows[0]["isexist"].ToString()))
                {
                    isexist = Convert.ToInt32(dt.Rows[0]["isexist"].ToString());
                }

                //if (isexist == 1)
                //{
                    LoadMemberPolicyInfo(dt);
                //}
                //else
                //{
                    //GetAffiliatedProvider();
                    if (DdlProvider.Items.FindByValue(dt.Rows[0]["ENTITYCODE"].ToString().ToUpper()) != null)
                    {
                        DdlProvider.ClearSelection();
                        DdlProvider.Items.FindByValue(dt.Rows[0]["ENTITYCODE"].ToString().ToUpper()).Selected = true;
                        DdlProvider.Enabled = false;
                    }
                //}

                //Added by Nithya on 27/11/2014 - Enrolment Type
                //if (String.IsNullOrEmpty(dt.Rows[0]["enrolmentType"].ToString()) || dt.Rows[0]["enrolmentType"].ToString() =="6")
                //{
                //    isEnrolmentType = true;
                //    ModalPopupEnrolmentType.Show();
                //}
                //Added by Nithya on 10/01/2018 - Aadhaar Seeding
                if (String.IsNullOrEmpty(dt.Rows[0]["AadhaarSeeding"].ToString()) || dt.Rows[0]["AadhaarSeeding"].ToString() == "N")
                {
                    isEnrolmentType = true;
                    ModalPopupAadhaarSeeding.Show();
                }
                else
                {
                    if (String.IsNullOrEmpty(dt.Rows[0]["enrolmentType"].ToString()) || dt.Rows[0]["enrolmentType"].ToString() == "6")
                    {
                        isEnrolmentType = true;
                        ModalPopupEnrolmentType.Show();
                    }
                }
            }
            if (isEnrolmentType == false)
            {                
                showHealthCampByFamilyCardNo();
            }

            //Details from HealthCamp
            /*DataTable HCdt = new DataTable();
            objPreauthDraftBAL = new PreauthDraftBAL();
            HCdt = objPreauthDraftBAL.getHealthCampDetailsByRationCardNo(familycardno);
            if (HCdt.Rows.Count > 0)
            {
                GV_HCdetails.DataSource = HCdt;
                GV_HCdetails.DataBind();
                ModalPopupExtender3.Show();
            }
            else
            {
                ckbHC.Checked = false;
                if (dt.Rows.Count == 0) //not in member portal
                {
                    txtFamilyCardNo.Disabled = false;
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Card No is not Available.');", true);
                }
                else //card not in healthcamp
                {
                    ClearHealthCampControls();
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Health camp details are not available');", true);
                }
            }*/
            //END
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    public void LoadDetails()
    {
        objHelperBAL = new HelperBAL();
        objPreauthDraftBAL = new PreauthDraftBAL();
        string Memberid = "";
        string PolicyNo = "";
        DataTable dt = new DataTable();
        if (ddlDependents.SelectedIndex > 0)
        {

            Memberid = ddlDependents.SelectedItem.Value.ToString().Trim();
            PolicyNo = hdnCardNo.Value.ToString().Trim();
            //txtPatientName.Value = ddlDependents.SelectedItem.Text.ToString().Trim();

            dt = objPreauthDraftBAL.FillMemDetails(PolicyNo, Memberid);

            if (dt.Rows.Count > 0)
            {
                txtDateOfBirth.Value = dt.Rows[0]["DATE_OF_BIRTH1"].ToString() != "01/01/1900" ? dt.Rows[0]["DATE_OF_BIRTH1"].ToString() : string.Empty;
                //txtDateOfBirth.Value = dt.Rows[0]["DATE_OF_BIRTH1"].ToString();
                if (txtDateOfBirth.Value.Length > 8)
                {
                    //DateTime dt1 = Convert.ToDateTime(txtDateOfBirth.Value);
                    DateTime dt1 = DateTime.ParseExact(txtDateOfBirth.Value, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                    DateTime dt2 = Convert.ToDateTime(DateTime.Now.ToString());
                    //DateTime dt2 = DateTime.ParseExact(DateTime.Now.ToString(), "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                    TimeSpan diff = dt2 - dt1;
                    int Years = diff.Days / 366;
                    txtage.Value = Convert.ToString(Years);
                }
                if (dt.Rows[0]["AGE"].ToString().Length > 0)
                {                    
                    //Changes done by Nithya on 22-04-2014
                    //txtage.Value = dt.Rows[0]["AGE"].ToString();                    
                    string[] strAge = dt.Rows[0]["AGE"].ToString().Split(' ');
                    txtage.Value = !String.IsNullOrEmpty(strAge[0]) ? strAge[0].Trim() : string.Empty;
                    DDlage.ClearSelection();
					DDlage.Items.FindByText("Years").Selected = true;
                    if (strAge.Length > 1 && strAge[1].Trim().Length > 3)
                    {
                        if (strAge[1].Trim() == "Years" || strAge[1].Trim() == "Months" || strAge[1].Trim() == "Days")
                        {
                            DDlage.Items.FindByText(strAge[1].Trim()).Selected = true;
                        }
                    }
                }

                if (ddlGender.Items.FindByText(dt.Rows[0]["GENDER"].ToString().Trim()) != null)
                {
                    ddlGender.ClearSelection();
                    ddlGender.Items.FindByText(dt.Rows[0]["GENDER"].ToString().Trim()).Selected = true;
                }
                else
                {
                    ddlGender.ClearSelection();
                    ddlGender.SelectedIndex = 0;
                }
                txtPatientName.Text = dt.Rows[0]["MEMBERNAME"].ToString().Trim();
                //GetAffiliatedProvider();
                //if (DdlProvider.Items.FindByValue(dt.Rows[0]["ENTITYCODE"].ToString().ToUpper()) != null)
                //{
                //    DdlProvider.ClearSelection();
                //    DdlProvider.Items.FindByValue(dt.Rows[0]["ENTITYCODE"].ToString().ToUpper()).Selected = true;
                //    DdlProvider.Enabled = false;
                //}


                //if (DDLtpaZone.Items.FindByText(dt.Rows[0]["BRANCHZONE"].ToString()) != null)
                //{
                //    DDLtpaZone.ClearSelection();
                //    DDLtpaZone.Items.FindByText(dt.Rows[0]["BRANCHZONE"].ToString()).Selected = true;
                //    DDLtpaZone.Enabled = false;
                //}
                //txtFamilyCardNo.Text = dt.Rows[0]["IDCARD_NO"].ToString();
                //    //dt.Rows[0]["POLICYNO"].ToString();
                //TxtTPAID.Text = dt.Rows[0]["POLICYNO"].ToString();
                //    //ddlDependents.SelectedItem.Value.ToString();

                //if (dt.Rows[0]["ISPRIMARY"].ToString() == "Y")
                //{
                //    txtFamilyHeadName.Value = ddlDependents.SelectedItem.Text;
                //}
                //else
                //{
                //    txtFamilyHeadName.Value = "";
                //}

                ddlRelationWithHead.Items.AddRange(objHelperBAL.GetRelation());
                if (ddlRelationWithHead.Items.FindByText(dt.Rows[0]["RELATION_EMP"].ToString()) != null)
                {
                    ddlRelationWithHead.ClearSelection();
                    ddlRelationWithHead.Items.FindByText(dt.Rows[0]["RELATION_EMP"].ToString()).Selected = true;

                }
                txtMobileNo.Value = dt.Rows[0]["MEMB_MOB"].ToString();

                //ddlMaritalStatus.Items.AddRange(objHelperBAL.GetMaritalStatus());
                if (ddlMaritalStatus.Items.FindByText(dt.Rows[0]["MARITALSTATAUS"].ToString()) != null)
                {
                    ddlMaritalStatus.ClearSelection();
                    ddlMaritalStatus.Items.FindByText(dt.Rows[0]["MARITALSTATAUS"].ToString()).Selected = true;
                    ddlMaritalStatus.Enabled = false;
                }


                //txtAddress.Value = dt.Rows[0]["ADDRESS"].ToString();
                //TxtState.Text = dt.Rows[0]["STATE"].ToString();
                //txtCardIssueDate.Value = dt.Rows[0]["STATE"].ToString();
                //TxtCityTB.Text = dt.Rows[0]["CITY"].ToString();
                //TxtVillage.Text = dt.Rows[0]["MEMB_VILLAGE"].ToString();
                //TxtDistrict.Text = dt.Rows[0]["MEMB_DISTRICT"].ToString();
                //TxtCountryTB.Text = dt.Rows[0]["COUNTRY"].ToString();
                //TxtPostalCodeTB.Text = dt.Rows[0]["PINCODE"].ToString();
                //txtInsurComp.Text = dt.Rows[0]["INSCOMPNAME"].ToString();
                //HidInsCode.Value = dt.Rows[0]["INSCOMPCODE"].ToString();
                txtMail.Value = dt.Rows[0]["EMAIL"].ToString();
                lblTamilName.Text = dt.Rows[0]["APPLICANTNAME_V"].ToString();
                //lblDistrictLocal.Text = dt.Rows[0]["DISTRICT_V"].ToString();
                //lblTalukLocal.Text = dt.Rows[0]["TALUK_V"].ToString();
                //lblVillageLocal.Text = dt.Rows[0]["VILLAGE_V"].ToString();


                //lblTamilName.Enabled = false;
                //lblDistrictLocal.Enabled = false;
                //lblTalukLocal.Enabled = false;
                //lblVillageLocal.Enabled = false;
                //TxtState.Enabled = false;

                ////TxtCityTB.Enabled = false;
                ////TxtVillage.Enabled = false;
                //TxtDistrict.Enabled = false;
                ////TxtCountryTB.Enabled = false;
                ////txtInsurComp.Enabled = false;
                //txtFamilyCardNo.Enabled = false;
                //ddlGender.Enabled = false;
                TxtTPAID.Enabled = false;
                ddlRelationWithHead.Enabled = false;
                txtFamilyHeadName.Disabled = true;

            }
        }
        else
        {
            txtDateOfBirth.Disabled = false;
            //txtTamilName.Enabled = true;
            //txtTamilDistrict.Enabled = true;
            //txtTamilTaluk.Enabled = true;
            //txtTamilVillage.Enabled = true;
            TxtState.Enabled = true;
            ddlRelationWithHead.Enabled = true;
            TxtCityTB.Enabled = true;
            TxtVillage.Enabled = true;
            TxtDistrict.Enabled = true;
            TxtCountryTB.Enabled = true;
            txtInsurComp.Enabled = true;
            //txtFamilyCardNo.Enabled = true;
            txtFamilyHeadName.Disabled = false;
            
            txtage.Value = "";
            DDlage.ClearSelection();
            ddlGender.ClearSelection();
            txtPatientName.Text = "";
            ddlRelationWithHead.ClearSelection();
            txtMobileNo.Value = "";
            ddlMaritalStatus.ClearSelection();
            txtMail.Value = "";
            txtFamilyHeadName.Value = "";
        }
    }

    private void ClearFields()
    {
        //TxtTPAID.Text = "";
        //txtFamilyCardNo.Text = "";
        DdlProvider.SelectedIndex = 0;
        DDLtpaZone.SelectedIndex = 0;
        //ddlFamilyCardType.SelectedIndex = 0;
        //ddlFamilyType.SelectedIndex = 0;
        txtFamilyHeadName.Value = "";
        ddlRelationWithHead.SelectedIndex = 0;
        txtPatientName.Text = "";
        lblTamilName.Text = "";
        ddlmastercast.SelectedIndex = 0;
        txtDateOfBirth.Value = "";
        txtage.Value = "";
        DDlage.SelectedIndex = 0;
        ddlGender.SelectedIndex = 0;
        ddlMaritalStatus.SelectedIndex = 0;
        ddlIsChild.SelectedIndex = 0;
        TxtVillage.Text = "";
        TxtCityTB.Text = "";
        TxtDistrict.Text = "";
        TxtPostalCodeTB.Text = "";
        TxtState.Text = "";
        TxtCountryTB.Text = "";
        txtAddress.Value = "";
        txtMobileNo.Value = "";
        txtMail.Value = "";
        txtCardIssueDate.Value = "";
        txtInsurComp.Text = "";
        txtDateReportingNWH.Value = "";
        txtPatientIPNo.Value = "";
        ddlReferrer.SelectedIndex = 0;
        txtreferaldate.Value = "";
        TxtReferalId.Text = "";
        txtReferrerRemarks.Text = "";

    }

    private void LoadMemberPolicyInfo(DataTable dt)
    {
        
        GetAffiliatedProvider();
        if (DdlProvider.Items.FindByValue(dt.Rows[0]["ENTITYCODE"].ToString().ToUpper()) != null)
        {
            DdlProvider.ClearSelection();
            DdlProvider.Items.FindByValue(dt.Rows[0]["ENTITYCODE"].ToString().ToUpper()).Selected = true;
            DdlProvider.Enabled = false;
        }
        string entitycode = DdlProvider.SelectedItem.Value.ToString();        
        FillRereralDetails(entitycode);
        fillZone();
        //if (DDLtpaZone.Items.FindByText(dt.Rows[0]["BRANCHZONE"].ToString()) != null)
        //{
        //    DDLtpaZone.ClearSelection();
        //    DDLtpaZone.Items.FindByText(dt.Rows[0]["BRANCHZONE"].ToString()).Selected = true;
        //    DDLtpaZone.Enabled = false;
        //}
        if (DDLtpaZone.Items.FindByText(dt.Rows[0]["MEMB_DISTRICT"].ToString().ToUpper()) != null)
        {
            DDLtpaZone.ClearSelection();
            DDLtpaZone.Items.FindByText(dt.Rows[0]["MEMB_DISTRICT"].ToString().ToUpper()).Selected = true;
            DDLtpaZone.Enabled = false;
        }
        
        if (!String.IsNullOrEmpty(dt.Rows[0]["IDCARD_NO"].ToString()))
        {
            txtFamilyCardNo.Text = dt.Rows[0]["IDCARD_NO"].ToString();
        }
        //dt.Rows[0]["POLICYNO"].ToString();
        TxtTPAID.Text = dt.Rows[0]["URN"].ToString(); //Changes done by Nithya on 14/2/2015
        //ddlDependents.SelectedItem.Value.ToString();
        //Added by Nithya on 19/11/2014 - enrolmentType
        if (!String.IsNullOrEmpty(dt.Rows[0]["enrolmentType"].ToString()))
        {
            hidEnrolmentType.Value = dt.Rows[0]["enrolmentType"].ToString();
            txtEnrolmentTypeDesc.Value = dt.Rows[0]["EnrolementTypeDescDisp"].ToString();
        }
        else
        {
            hidEnrolmentType.Value = "0";
            txtEnrolmentTypeDesc.Value = "None";
        }
        //Added by Nithya on 27/12/2018 - pmjay flag
        if (!String.IsNullOrEmpty(dt.Rows[0]["PmjayFlagID"].ToString()))
        {
            hidPmjayFlag.Value = dt.Rows[0]["PmjayFlagID"].ToString();
            lblPmjayFlag.Text = dt.Rows[0]["PmjayFlagDescDisp"].ToString();
        }
        else
        {
            hidPmjayFlag.Value = "2";
            lblPmjayFlag.Text = "NOT MAPPED";
        }
        //Added by Nithya on 10/01/2018 - Aadhaar Seeding
        lblAadhaarSeeding.Text = dt.Rows[0]["AADHAARSEEDING"].ToString() == "Y" ? "Yes" : "No";
        hidAadhaarSeeding.Value = dt.Rows[0]["AadhaarSeeding"].ToString();
        txtAddress.Value = dt.Rows[0]["ADDRESS"].ToString();
        if (dt.Rows[0]["ADDRESS1_V"].ToString().Length > 3)
        {
            lblAddressLocal.Visible = true;
            txtAddressLocal.Visible = true;
            txtAddressLocal.Value = dt.Rows[0]["ADDRESS1_V"].ToString();
        }

        TxtState.Text = dt.Rows[0]["STATE"].ToString();
        //txtCardIssueDate.Value = dt.Rows[0]["STATE"].ToString();
        TxtCityTB.Text = dt.Rows[0]["CITY"].ToString();
        TxtVillage.Text = dt.Rows[0]["MEMB_VILLAGE"].ToString();
        TxtDistrict.Text = dt.Rows[0]["MEMB_DISTRICT"].ToString();
        TxtCountryTB.Text = dt.Rows[0]["COUNTRY"].ToString();
        TxtPostalCodeTB.Text = dt.Rows[0]["PINCODE"].ToString();
        txtInsurComp.Text = dt.Rows[0]["INSCOMPNAME"].ToString();
        HidInsCode.Value = dt.Rows[0]["INSCOMPCODE"].ToString();
        lblDistrictLocal.Text = dt.Rows[0]["DISTRICT_V"].ToString();
        lblTalukLocal.Text = dt.Rows[0]["TALUK_V"].ToString();
        lblVillageLocal.Text = dt.Rows[0]["VILLAGE_V"].ToString();
        foreach (DataRow dr in dt.Rows)
        {
            //if (dr["RELATION_EMP"].ToString().Equals("Self/Employee"))
            if (dr["ISPRIMARY"].ToString().Equals("Y"))
            {
                txtFamilyHeadName.Value = dr["MEMBERNAME"].ToString();
                break;
            }
        }
        ddlReferrer.ClearSelection();
        ddlReferrer.Items.FindByText("Select Referrer Type").Selected = true;

        lblTamilName.Enabled = false;
        lblDistrictLocal.Enabled = false;
        lblTalukLocal.Enabled = false;
        lblVillageLocal.Enabled = false;
        TxtState.Enabled = false;

        TxtDistrict.Enabled = false;
        ddlGender.Enabled = false;
        //TxtTPAID.Enabled = false; //changes done by Nithya on 14/2/2015
        ddlRelationWithHead.Enabled = false;
        txtFamilyHeadName.Disabled = true;
        int isexist = 0;
        if (!string.IsNullOrEmpty(dt.Rows[0]["isexist"].ToString()))
        {
            isexist =Convert.ToInt32(dt.Rows[0]["isexist"].ToString());
        }
        if (isexist != 1)
        {
            btnSubmit.Visible = false;
        }
        else
        {
            btnSubmit.Visible = true;
        }
    }

    private void searchreferralid(string urnno,string rationcardno,string patientname)
    {
        DataTable dt = new DataTable();
        objReferredAttendeeBulkUploadBAL = new ReferredAttendeeBulkUploadBAL();
        try
        {
            dt = objReferredAttendeeBulkUploadBAL.GetHealthCampReferralDetails(urnno, rationcardno, patientname);
            if (dt.Rows.Count > 0)
            {
                FillRereralDetails(DdlProvider.SelectedItem.Value);
                TxtReferalId.Text = dt.Rows[0]["HEALTHCAMPID"].ToString();
                txtreferaldate.Value = dt.Rows[0]["HEALTHCAMPREFERRALDATE1"].ToString();
                TxtDistrict.Text = dt.Rows[0]["PATIENT_DISTRICT"].ToString();
                txtAddress.Value = dt.Rows[0]["ADDRESS"].ToString();
                if (DdlProvider.SelectedIndex > 0)
                {

                    ddlReferrer.ClearSelection();
                    ddlReferrer.Items.FindByText("HEALTH CAMP").Selected = true;
                }
            }
            else
            {
                TxtReferalId.Text = "";
                txtreferaldate.Value = "";
                TxtDistrict.Text = "";
                txtAddress.Value = "";
            }
        }
        finally
        { 

        }
    }

    private bool PreviousClaimsValidation()
    {
        string cardno = txtFamilyCardNo.Text.Trim();
        string tpaid = TxtTPAID.Text.Trim();
        if (txtFamilyCardNo.Text.Length < 3 || TxtTPAID.Text.Length != 22)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = "Please Enter URN No(22 chr.) or Family Card No (min 3 chr.).";
            return false;
        }
        else if (DdlProvider.SelectedIndex < 1)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = "Please Select Tpa/Payer.";
            return false;
        }
        else
        {
            return true;
        }
    }

    protected void btnAadhaarSeedingYes_Click(object sender, EventArgs e)
    {
        try
        {
            if (String.IsNullOrEmpty(hidEnrolmentType.Value) || hidEnrolmentType.Value == "0" || hidEnrolmentType.Value == "6")
            {
                ModalPopupEnrolmentType.Show();
            }
            else
            {
                if (ViewState["SearchKey"].ToString() == "CARDNO")
                    showHealthCampByFamilyCardNo();
                else
                    showHealthCampByUrnNo();
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("btnAadhaarSeedingYes_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("btnAadhaarSeedingYes_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void btnAadhaarSeedingNo_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Redirect("DraftInbox.aspx");
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("btnAadhaarSeedingNo_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("btnAadhaarSeedingNo_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void btnSaveYes_AadhaarSeeding_Click(object sender, EventArgs e)
    {
        try
        {
            //if (String.IsNullOrEmpty(hidEnrolmentType.Value) || hidEnrolmentType.Value == "0" || hidEnrolmentType.Value == "6")
            //{
            //    ModalPopupSave.Show();
            //}
            //else
            //{
            //    saveData();
            //}
            saveData();
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("btnSaveYes_AadhaarSeeding_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("BtnSaveYes_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void btnSaveNo_AadhaarSeeding_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Redirect("DraftInbox.aspx");
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("btnSaveNo_AadhaarSeeding_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("BtnSaveNo_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }
    #endregion


    protected void imgipnosearch_Click(object sender, ImageClickEventArgs e)
    {
        if (string.IsNullOrEmpty(txtPatientIPNo.Value))
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter Patient IP NO');", true);
        }
        if (txtPatientIPNo.Value.Length > 2)
        {
            DataTable dtresult = null;
            try
            {
                objEmergencyPreauthDraftBAL = new EmergencyPreauthDraftBAL();
               // string url = "https://uathmisgateway.oasyshealth.co/UATHMIS-IP-Management/v1/api/admission/getpatientdetailsby_admissioncode?admission_code=IP-ADM11572"; // 
                string url = ConfigurationManager.AppSettings["OysisUrl"] + txtPatientIPNo.Value.Trim();
                System.Net.WebRequest myWebRequest = System.Net.WebRequest.Create
                (url);
                myWebRequest.Method = "GET";
                myWebRequest.Timeout = 180000;
                myWebRequest.ContentLength = 0;
                WebResponse response = myWebRequest.GetResponse();
                string responseData = new StreamReader(response.GetResponseStream()).ReadToEnd();
                objEmergencyPreauthDraftBAL.SaveRequest(txtPatientIPNo.Value.Trim(), 1, txtPatientIPNo.Value.Trim(), responseData, "", "GETMEMBERDETAILS");
                if (responseData.Contains("Admission details fetched successfully"))
                {
                     dtresult = ConvertJsonToDatatable(responseData.ToString());
                }
                if (dtresult != null)
                {
                    string patientname = string.Empty;
                    if (dtresult.Rows.Count > 0)
                    {
                        patientname = dtresult.Rows[0]["responseContents"].ToString().Replace("patient_first_name", "").Replace(":","");
                        txtPatientName.Text = patientname;
                        txtage.Value = dtresult.Rows[0]["patient_age"].ToString();
                        string gender = dtresult.Rows[0]["gender"].ToString();
                        DDlage.SelectedValue = "01";
                        string address = string.Empty;//dtresult.Rows[0]["address_line1"].ToString() + " " + dtresult.Rows[0]["address_line2"].ToString() + " " + dtresult.Rows[0]["address_line3"].ToString();
                        
                        if (!string.IsNullOrEmpty(dtresult.Rows[0]["address_line1"].ToString()) && dtresult.Rows[0]["address_line1"].ToString() != "null")
                        {
                            address = dtresult.Rows[0]["address_line1"].ToString() + " ";
                        }
                        if (!string.IsNullOrEmpty(dtresult.Rows[0]["address_line2"].ToString()) && dtresult.Rows[0]["address_line2"].ToString() != "null")
                        {
                            address += dtresult.Rows[0]["address_line2"].ToString() + " ";
                        }
                        if (!string.IsNullOrEmpty(dtresult.Rows[0]["address_line3"].ToString()) && dtresult.Rows[0]["address_line3"].ToString() != "null")
                        {
                            address += dtresult.Rows[0]["address_line3"].ToString() + " ";
                        }
                        if (!string.IsNullOrEmpty(dtresult.Rows[0]["address_line4"].ToString()) && dtresult.Rows[0]["address_line4"].ToString() != "null")
                        {
                            address += dtresult.Rows[0]["address_line4"].ToString();
                        }
                        if (!string.IsNullOrEmpty(dtresult.Rows[0]["address_line5"].ToString()) && dtresult.Rows[0]["address_line5"].ToString() != "null")
                        {
                            address += dtresult.Rows[0]["address_line5"].ToString();
                        }
                        txtAddress.Value = address;
                        if (!string.IsNullOrEmpty(gender))
                        {
                            foreach (System.Web.UI.WebControls.ListItem rl in ddlGender.Items)
                            {
                                if (rl.Text.ToLower().Contains(gender.ToLower()))
                                {
                                    ddlGender.ClearSelection();
                                    ddlGender.SelectedValue = rl.Value;
                                    ddlGender.Enabled = false;
                                    break;
                                }
                            }
                        }
                       string admission_date= dtresult.Rows[0]["admission_date"].ToString();
                       string[] formats = { "yyyy-MM-dd hh:mm:ss" };
                       string converted = DateTime.ParseExact(admission_date, formats, CultureInfo.InvariantCulture, DateTimeStyles.None).ToString("dd/MM/yyyy");
                       txtDateReportingNWH.Value = converted;
                    }
                }
            }
            catch(Exception ex)
            {
                appErr.Err_Log_Write("imgipnosearch_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
            }
        }
    }
    private DataTable ConvertJsonToDatatable(string jsonString)
    {
        DataTable dt = new DataTable();
        //strip out bad characters
        string[] jsonParts1 = Regex.Split(jsonString.Replace("[", "").Replace("]", ""), "},{");

        string[] jsonParts = jsonParts1;

        //hold column names
        List<string> dtColumns = new List<string>();

        //get columns
        foreach (string jp in jsonParts)
        {
            //only loop thru once to get column names
            string[] propData = Regex.Split(jp.Replace("{", "").Replace("}", "").Replace("data:image/png;base64", ""), ",");
            //propData = propData("data:image/png;base64", "");
            foreach (string rowData in propData)
            {
                try
                {

                    if (rowData.Length > 60)
                    {
                        string base64String = rowData.Replace("\"", "");
                        byte[] bytes = Convert.FromBase64String(base64String);
                        string fullOutputPath = "";// fBAL.getUploadPath(preauth_filepath);
                        // Image image;
                        using (MemoryStream ms = new MemoryStream(bytes))
                        {
                            ms.Write(bytes, 0, bytes.Length);
                            System.Drawing.Image image = System.Drawing.Image.FromStream(ms, true);
                           // image.Save(fullOutputPath + txtarkidno.Text.Trim() + ".png", System.Drawing.Imaging.ImageFormat.Png);
                        }
                        break;
                    }
                    try
                    {
                        int idx = rowData.IndexOf(":");
                        string n = rowData.Substring(0, idx - 1);
                        string v = rowData.Substring(idx + 1);
                        if (!dtColumns.Contains(n))
                        {
                            dtColumns.Add(n.Replace("\"", ""));
                        }
                    }
                    catch (Exception ex)
                    { continue; }
                }

                catch (Exception ex)
                {
                    throw new Exception(string.Format("Error Parsing Column Name : {0}", rowData));
                }

            }
            break; // TODO: might not be correct. Was : Exit For
        }

        //build dt
        foreach (string c in dtColumns)
        {
            dt.Columns.Add(c);
        }
        //get table data
        foreach (string jp in jsonParts)
        {
            string[] propData = Regex.Split(jp.Replace("{", "").Replace("}", ""), ",");
            DataRow nr = dt.NewRow();
            foreach (string rowData in propData)
            {
                try
                {
                    int idx = rowData.IndexOf(":");
                    string n = rowData.Substring(0, idx - 1).Replace("\"", "").Replace("\n", "");
                    string v = rowData.Substring(idx + 1).Replace("\"", "");
                    nr[n] = v;
                }
                catch (Exception ex)
                {
                    continue;
                }

            }
            dt.Rows.Add(nr);
        }
        return dt;
    }
    //Vicky
    private void ClearDetails()
    {
        if (Session["fupUploadFiles1"] != null)
        {
            Session.Remove("fupUploadFiles1");
            lbl_fupUploadFiles1.Text = "";
        }
        if (Session["fupUploadFiles2"] != null)
        {
            Session.Remove("fupUploadFiles2");
            lbl_fupUploadFiles2.Text = "";
        }
    }
}