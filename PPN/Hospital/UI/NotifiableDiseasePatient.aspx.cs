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
using System.Collections.Generic;

public partial class PPN_Hospital_UI_NotifiableDiseasePatient : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
   
    UnZipFile objUnZipFile = new UnZipFile();
    DownloadBAL fBAL = new DownloadBAL();
    int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);
    int Uploadinmb = 0;
	int upload_filelength = Convert.ToInt32(ConfigurationManager.AppSettings["upload_filelength"]);

    HelperBAL objHelperBAL = null;
    MasterTypeBAL objMasterTypeBAL = null;
    NewEntityBAL objNewEntityBAL = null;       
    MasterVillageBAL objMasterVillageBAL = null;
    MasterCardBAL objMasterCardBAL = null;
    FamilyMasterBAL objFamilyMasterBAL = null;
        
    PreauthDraftBAL objPreauthDraftBAL = null;
    PreAuthBAL objPreauthBAL = null;    
    NotifiableDiseasePatientBO objNDPatientBO = null;

    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();

    string DP_tpaCode = string.Empty;
    string DP_hospCode = string.Empty;
    string DP_reportDate = string.Empty;
    string DP_refno = string.Empty;
    string DP_hid = string.Empty;
    #endregion

    protected void Page_Load(object sender, EventArgs e)
    {
        ViewState["upload_size"] = UploadFileMaxSize.ToString();
        ViewState["upload_filelength"] = upload_filelength.ToString();
        Uploadinmb = ((UploadFileMaxSize / 1024) / 1024);
        lblupl_1.Text = "only in pdf, gif, jpeg and jpg files, Size < " + Uploadinmb + " MB";
        objHelperBAL = new HelperBAL();       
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
                string userrole = Convert.ToString(Session["userRole"]);                
                string cachkey = "";

                TxtPostalCodeTB.Attributes.Add("onpaste", "JavaScript:return false;");
                txtMobileNo.Attributes.Add("onpaste", "JavaScript:return false;");

                //txtPatientName.Attributes.Add("OnKeyPress", "javascript:return CharacterValidate(event);");
                //txtFatherName.Attributes.Add("OnKeyPress", "javascript:return CharacterValidate(event);");
                TxtState.Attributes.Add("OnKeyPress", "javascript:return CharacterValidate(event);");
                TxtCountryTB.Attributes.Add("OnKeyPress", "javascript:return CharacterValidate(event);");

                TxtVillage.Attributes.Add("onfocus", "javascript:SetMasterContextKey();");
                //TxtDistrict.Attributes.Add("onfocus", "javascript:SetMasterContextKey();");
                TxtCityTB.Attributes.Add("onfocus", "javascript:SetMasterContextKey();");
                TxtTPAID.Attributes.Add("onkeypress", "javascript:return allownumbers(event);");
                txtAadharCardNo.Attributes.Add("onkeypress", "javascript:return allownumbers(event);");
                TxtPostalCodeTB.Attributes.Add("onkeypress", "javascript:return allownumbers(event);");
                txtMobileNo.Attributes.Add("onkeypress", "javascript:return allownumbers(event);");
                txtDateOfBirth.Attributes.Add("onchange", "javascript:Getdateofbirth();");
                txtage.Attributes.Add("onkeypress", "javascript:return allownumbers(event);");

                btnSubmit.Attributes.Add("OnClick", "javascript:return FormFieldValidate();");

                if (IsPostBack)
                {
                    if (!String.IsNullOrEmpty(Request.Form["txtAadharCardNo"]))
                    {
                        txtAadharCardNo.Attributes.Add("value", Request.Form["txtAadharCardNo"].ToString());
                    }
                }

                if (!IsPostBack)
                {
                    ViewState["update"] = "";

                   

                    ddlRelationWithHead.Items.AddRange(objHelperBAL.GetRelation());
                    ddlmastercast.Items.AddRange(objHelperBAL.GetCaste());
                    ddlMaritalStatus.Items.AddRange(objHelperBAL.GetMaritalStatus());

                    if (Request.QueryString["entitycode"] != null && Request.QueryString["hospcode"] != null && Request.QueryString["reportdate"] != null)
                    {
                        string tpaCode = Request.QueryString["entitycode"].ToString();
                        string hospCode = Request.QueryString["hospcode"].ToString();
                        string reportDate = Request.QueryString["reportdate"].ToString();

                        DP_tpaCode = QueryStringModule.DecryptParam("entitycode", Request.QueryString["entitycode"].ToString());
                        DP_hospCode = QueryStringModule.DecryptParam("hospcode", Request.QueryString["hospcode"].ToString());
                        DP_reportDate = QueryStringModule.DecryptParam("reportdate", Request.QueryString["reportdate"].ToString());

                        if (DP_tpaCode.Length > 3 && DP_hospCode.Length > 3 && DP_reportDate.Length == 10)
                        {
                            HyperLinkRefNo.Text = DP_reportDate;
                            HyperLinkRefNo.NavigateUrl = QueryStringModule.Encrypt("NotifiableDisease.aspx?entitycode=" + DP_tpaCode + "&hospcode=" + DP_hospCode + "&reportdate=" + DP_reportDate);
                           // TR_RefNo.Visible = true;
                            FillNotifiableDisease(DP_tpaCode, DP_hospCode, DP_reportDate);                            
                        }
                        else
                        {
                            lblMessage.Text = "Invalid Parameters.";
                        }
                    }
                    else if (Request.QueryString["refno"] != null)
                    {
                        string refno = Request.QueryString["refno"].ToString();
                        string hid = Request.QueryString["historyid"] != null ? Request.QueryString["historyid"].ToString() : string.Empty;

                        DP_refno = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"].ToString());
                        DP_hid = QueryStringModule.DecryptParam("historyid", Request.QueryString["historyid"].ToString());

                        FillPatientInfo(DP_refno, DP_hid);
                        btnSubmit.Text = "Update";

                        if (!String.IsNullOrEmpty(DP_hid))
                        {
                            DisableControls();
                            btnSubmit.Text = "Add New";
                        }
                    }
                    else
                    {
                        btnSubmit.Visible = false;
                    }
                   
                    TR_Village_lable.Visible = true;
                    TxtCityTB.Visible = true;
                    TxtVillage.Visible = true;

                    PageControls_Decode();
                }
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    private void DisableControls()
    {
        ddlDisease.Enabled = false;
        txtPatientName.Enabled = false;
        txtFatherName.Enabled = false;
        txtDateOfBirth.Enabled = false;
        txtFamilyHeadName.Disabled = true;
        txtFamilyCardNo.Enabled = false;
        ddlGender.Enabled = false;
        ddlFamilyCardType.Enabled = false;
        TxtVillage.Enabled = false;
        txtEnrolmentTypeDesc.Disabled = true;
        txtAadharCardNo.Enabled = false;
        txtage.Disabled = true;
        DDlage.Enabled = false;
        ddlRelationWithHead.Enabled = false;
        ddlIsChild.Enabled = false;
        txtMobileNo.Disabled = true;
        TxtCityTB.Enabled = false;
        txtAddress.Disabled = true;
        TxtState.Enabled = false;
        ddlFamilyType.Enabled = false;
        ddlMaritalStatus.Enabled = false;
        ddlmastercast.Enabled = false;
        txtMail.Disabled = true;
        TxtVillage.Enabled = false;
        ddlDistrict.Enabled = false;
        TxtCountryTB.Enabled = false;
        TxtPostalCodeTB.Enabled = false;
        TxtTPAID.Enabled = false;

        txtUploadFilesRemarks1.Enabled = false;
        txtUploadFilesRemarks2.Enabled = false;
        txtUploadFilesRemarks3.Enabled = false;
        txtUploadFilesRemarks4.Enabled = false;
        txtUploadFilesRemarks5.Enabled = false;

        fupUploadFiles1.Enabled = false;
        fupUploadFiles2.Enabled = false;
        fupUploadFiles3.Enabled = false;
        fupUploadFiles4.Enabled = false;
        fupUploadFiles5.Enabled = false;

        txtRemarks.Enabled = false;

        txtClinicalDiagnosis.Enabled = false;
        txtLabInvestigation.Enabled = false;
        txtFinalDiagnosis.Enabled = false;
        txtDOA.Enabled = false;
        txtDOD.Enabled = false;
        ddlConditionAtDischarge.Enabled = false; //txtConditionAtDischarge.Enabled = false;
    }

    private void FillNotifiableDisease(string tpaCode, string hospCode, string reportDate)
    {
        try
        {
            objPreauthBAL = new PreAuthBAL();
            hidTpaCode.Value = tpaCode;
            fillZone();

            DataTable dt = objPreauthBAL.GetNotifiableDisease("available", tpaCode, hospCode, reportDate);
            if (dt.Rows.Count > 0)
            {
                DataRow drow = dt.Rows[0];
                lblReportDate.Text = reportDate;
                lblHospital.Text = drow["HOSPNAME"].ToString();
                lblProvider.Text = drow["TPANAME"].ToString();                
                ViewState["HOSPCODE"] = drow["HOSPCODE"].ToString();

                ddlDisease.DataSource = dt;
                ddlDisease.DataTextField = Convert.ToString(dt.Columns["MASTER_TYPE_DATA"]);
                ddlDisease.DataValueField = Convert.ToString(dt.Columns["REPORTID"]);
                ddlDisease.DataBind();
            }
            ddlDisease.Items.Insert(0, "Select");


            //Fill condition at discharge on 31/05/2017
            DataTable drDT = objHelperBAL.getMasterTypeDate(tpaCode, "H", "NDC");
            ddlConditionAtDischarge.DataSource = drDT;
            ddlConditionAtDischarge.DataTextField = Convert.ToString(drDT.Columns["MASTER_TYPE_DATA"]);
            ddlConditionAtDischarge.DataValueField = Convert.ToString(drDT.Columns["MASTER_TYPE_DATA"]);
            ddlConditionAtDischarge.DataBind();
            ddlConditionAtDischarge.Items.Insert(0, "Select");

            DataTable dtP = objPreauthBAL.GetNotifiableDiseasePatient(tpaCode, hospCode, reportDate);
            GVPatient.DataSource = dtP;
            GVPatient.DataBind();
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("FillDraftDetails ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("FillDraftDetails ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void TxtTPAID_TextChanged(object sender, EventArgs e)
    {
        try
        {
            btnSrchCardNo_Click(sender, e);
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("TxtTPAID_TextChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("TxtTPAID_TextChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void txtFamilyCardNo_TextChanged(object sender, EventArgs e)
    {
        try
        {
            btnSrchCardNo_Click1(sender, e);

        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("txtFamilyCardNo_TextChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("txtFamilyCardNo_TextChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }


    protected void btnSrchCardNo_Click(object sender, EventArgs e)
    {
        try
        {
            ClearFields();
            string cardno = TxtTPAID.Text.Trim();
            HidTpaid.Value = cardno;
            ViewState["SearchKey"] = "URN";

            if (cardno.Length != 22)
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
                lblDependents.Visible = false;
            }
            ddlGender.Enabled = true;
            ddlRelationWithHead.Enabled = true;
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("btnSrchCardNo_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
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
            cardno = cardno.Replace("\\", "");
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
        ViewState["SearchKey"] = "CARDNO";
        if (cardno.Length > 3)
        {
            LoadFamilyCardMembInfo(cardno);
        }
        else
        {
            txtPatientName.Visible = true;
            ddlDependents.Visible = false;
            lblDependents.Visible = false;
        }
        ddlGender.Enabled = true;
        ddlRelationWithHead.Enabled = true;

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
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("txtPatientName_TextChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("txtPatientName_TextChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void ddlDependents_SelectedIndexChanged(object sender, EventArgs e)
    {
        string urnno = "";
        string rationcardno = "";
        string patientname = "";
        try
        {
            LoadDetails();
            urnno = TxtTPAID.Text.Trim();
            rationcardno = txtFamilyCardNo.Text.Trim();
            patientname = txtPatientName.Text.Trim();
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("ddlDependents_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("ddlDependents_SelectedIndexChanged ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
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

            dt = objPreauthDraftBAL.FillMemDetails(PolicyNo, Memberid);

            if (dt.Rows.Count > 0)
            {
                txtDateOfBirth.Text =  dt.Rows[0]["DATE_OF_BIRTH1"].ToString() != "01/01/1900" ? dt.Rows[0]["DATE_OF_BIRTH1"].ToString() : string.Empty;
                if (txtDateOfBirth.Text.Length > 8)
                {
                    DateTime dt1 = Convert.ToDateTime(txtDateOfBirth.Text);
                    DateTime dt2 = Convert.ToDateTime(DateTime.Now.ToString());
                    TimeSpan diff = dt2 - dt1;
                    int Years = diff.Days / 366;
                    txtage.Value = Convert.ToString(Years);
                }
                if (dt.Rows[0]["AGE"].ToString().Length > 0)
                {                 
                    string[] strAge = dt.Rows[0]["AGE"].ToString().Split(' ');
                    txtage.Value = !String.IsNullOrEmpty(strAge[0]) ? strAge[0].Trim() : string.Empty;
                    DDlage.ClearSelection();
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
                    ddlGender.Enabled = false;
                }
                else
                {
                    ddlGender.ClearSelection();
                    ddlGender.SelectedIndex = 0;
                    ddlGender.Enabled = true;
                }
                txtPatientName.Text = dt.Rows[0]["MEMBERNAME"].ToString().Trim();
 
                ddlRelationWithHead.Items.AddRange(objHelperBAL.GetRelation());
                if (ddlRelationWithHead.Items.FindByText(dt.Rows[0]["RELATION_EMP"].ToString()) != null)
                {
                    ddlRelationWithHead.ClearSelection();
                    ddlRelationWithHead.Items.FindByText(dt.Rows[0]["RELATION_EMP"].ToString()).Selected = true;

                }
                txtMobileNo.Value = dt.Rows[0]["MEMB_MOB"].ToString();

                ddlMaritalStatus.Items.AddRange(objHelperBAL.GetMaritalStatus());
                if (ddlMaritalStatus.Items.FindByText(dt.Rows[0]["MARITALSTATAUS"].ToString()) != null)
                {
                    ddlMaritalStatus.ClearSelection();
                    ddlMaritalStatus.Items.FindByText(dt.Rows[0]["MARITALSTATAUS"].ToString()).Selected = true;
                    ddlMaritalStatus.Enabled = false;
                }

                txtMail.Value = dt.Rows[0]["EMAIL"].ToString();
                lblTamilName.Text = dt.Rows[0]["APPLICANTNAME_V"].ToString();

                TxtTPAID.Enabled = false;
                ddlRelationWithHead.Enabled = false;
                txtFamilyHeadName.Disabled = true;

            }
        }
        else
        {
            txtDateOfBirth.Enabled = true;
            TxtState.Enabled = true;
            ddlRelationWithHead.Enabled = true;
            TxtCityTB.Enabled = true;
            TxtVillage.Enabled = true;
            ddlDistrict.Enabled = true;
            TxtCountryTB.Enabled = true;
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
        txtFamilyHeadName.Value = "";
        ddlRelationWithHead.SelectedIndex = 0;
        txtPatientName.Text = "";
        txtFatherName.Text = "";
        lblTamilName.Text = "";
        ddlmastercast.SelectedIndex = 0;
        txtDateOfBirth.Text = "";
        txtage.Value = "";
        DDlage.SelectedIndex = 0;
        ddlGender.SelectedIndex = 0;
        ddlMaritalStatus.SelectedIndex = 0;
        ddlIsChild.SelectedIndex = 0;
        TxtVillage.Text = "";
        TxtCityTB.Text = "";
        ddlDistrict.SelectedIndex = 0;
        TxtPostalCodeTB.Text = "";
        TxtState.Text = "";
        TxtCountryTB.Text = "";
        txtAddress.Value = "";
        txtMobileNo.Value = "";
        txtMail.Value = "";
   }

    public void LoadMembInfo(string policyno)
    {
        objPreauthDraftBAL = new PreauthDraftBAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objPreauthDraftBAL.LoadMembInfo(policyno);
            lblDependents.Visible = true;
            ddlDependents.Visible = true;
            ddlDependents.DataSource = dt;
            ddlDependents.DataTextField = Convert.ToString(dt.Columns["APPLICANTNAME_V"]);
            ddlDependents.DataValueField = Convert.ToString(dt.Columns["MEMBERID"]);
            ddlDependents.DataBind();

            ddlDependents.Items.Insert(0, "Select Patient");
            ddlDependents.Items[0].Value = "0";

            txtFamilyCardNo.Enabled = true;
            TxtTPAID.Enabled = false;

            hidEnrolmentType.Value = "0";
            txtEnrolmentTypeDesc.Value = "None";
            if (dt.Rows.Count == 0) //not in member portal
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('URN No is not Available.');", true);
            }
            if (dt.Rows.Count > 0)
            {
                LoadMemberPolicyInfo(dt);
            }
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    private void LoadMemberPolicyInfo(DataTable dt)
    {
        txtFamilyCardNo.Text = dt.Rows[0]["IDCARD_NO"].ToString();
        TxtTPAID.Text = dt.Rows[0]["URN"].ToString();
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

        txtAddress.Value = dt.Rows[0]["ADDRESS"].ToString();
        if (dt.Rows[0]["ADDRESS1_V"].ToString().Length > 3)
        {
            lblAddressLocal.Visible = true;
            txtAddressLocal.Visible = true;
            txtAddressLocal.Value = dt.Rows[0]["ADDRESS1_V"].ToString();
        }

        TxtState.Text = dt.Rows[0]["STATE"].ToString();
        TxtCityTB.Text = dt.Rows[0]["CITY"].ToString();
        TxtVillage.Text = dt.Rows[0]["MEMB_VILLAGE"].ToString();
        //TxtDistrict.Text = dt.Rows[0]["MEMB_DISTRICT"].ToString();
        if (ddlDistrict.Items.FindByText(dt.Rows[0]["MEMB_DISTRICT"].ToString().Trim()) != null)
        {
            ddlDistrict.ClearSelection();
            ddlDistrict.Items.FindByText(dt.Rows[0]["MEMB_DISTRICT"].ToString().Trim()).Selected = true;
        }
        TxtCountryTB.Text = dt.Rows[0]["COUNTRY"].ToString();
        TxtPostalCodeTB.Text = dt.Rows[0]["PINCODE"].ToString();
        lblDistrictLocal.Text = dt.Rows[0]["DISTRICT_V"].ToString();
        lblTalukLocal.Text = dt.Rows[0]["TALUK_V"].ToString();
        lblVillageLocal.Text = dt.Rows[0]["VILLAGE_V"].ToString();
        foreach (DataRow dr in dt.Rows)
        {
            if (dr["ISPRIMARY"].ToString().Equals("Y"))
            {
                txtFamilyHeadName.Value = dr["MEMBERNAME"].ToString();
                break;
            }
        }
        lblTamilName.Enabled = false;
        lblDistrictLocal.Enabled = false;
        lblTalukLocal.Enabled = false;
        lblVillageLocal.Enabled = false;
        TxtState.Enabled = false;

        ddlDistrict.Enabled = false;
        ddlGender.Enabled = false;
        ddlRelationWithHead.Enabled = false;
        txtFamilyHeadName.Disabled = true;
    }

    private void LoadFamilyCardMembInfo(string familycardno)
    {
        objPreauthDraftBAL = new PreauthDraftBAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objPreauthDraftBAL.LoadFamilyCardMembInfo(familycardno);
            lblDependents.Visible = true;
            ddlDependents.Visible = true;
            ddlDependents.DataSource = dt;
            ddlDependents.DataTextField = Convert.ToString(dt.Columns["APPLICANTNAME_V"]);
            ddlDependents.DataValueField = Convert.ToString(dt.Columns["MEMBERID"]);
            ddlDependents.DataBind();

            ddlDependents.Items.Insert(0, "Select Patient");
            ddlDependents.Items[0].Value = "0";


            txtFamilyCardNo.Enabled = false;
            TxtTPAID.Enabled = true;

            hidEnrolmentType.Value = "0";
            txtEnrolmentTypeDesc.Value = "None";

            if (dt.Rows.Count == 0) //not in member portal
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Card No is not Available.');", true);
            }
            if (dt.Rows.Count > 0)
            {
                LoadMemberPolicyInfo(dt);
            }
        }
        finally
        {
            if (dt != null) dt.Dispose();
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
            string payercode = hidTpaCode.Value;

            if (Cache["AffZone"] == null)
            {
                objZoneBAL.GetAffZone();
            }
            zonedt = new DataTable();
            zonedt = (DataTable)Cache["AffZone"];
            bool zoneflag = false;
            int i = 0;
            ddlDistrict.Items.Insert(i, "Select");
            ddlDistrict.Items[i].Value = "0";

            foreach (DataRow row in zonedt.Rows)
            {
                if (row["PAYERCODE"].ToString().Equals(payercode))
                {
                    zoneflag = true;
                    string[] Zonename = row["ZONENAME"].ToString().Split('|');
                    for (i = 0; i < Zonename.Length; i++)
                    {
                        ddlDistrict.Items.Insert(i + 1, Zonename[i]);
                        ddlDistrict.Items[i + 1].Value = Zonename[i];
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
                ddlDistrict.DataSource = zonedt;
                ddlDistrict.DataTextField = Convert.ToString(zonedt.Columns[0]);
                ddlDistrict.DataValueField = Convert.ToString(zonedt.Columns[0]);
                ddlDistrict.DataBind();
                ddlDistrict.Items.Insert(0, "Select");
                ddlDistrict.Items[0].Value = "0";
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
                TR_Village_lable.Visible = true;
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
            }
            else
            {
                lblFamilyType.Visible = false;
                ddlFamilyType.Visible = false;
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

    
    private void FillPatientInfo(string refno, string hid)
    {
        objPreauthBAL = new PreAuthBAL();
        DataTable dt = objPreauthBAL.GetNotifiableDiseasePatient(refno, hid);
        if (dt.Rows.Count > 0)
        {
            DataRow drow = dt.Rows[0];
            ViewState["HID"] = drow["HISTORYID"].ToString();
            string TPACodeY = drow["TPACODE"].ToString();
            string hospCode=drow["HOSPCODE"].ToString();
            string reportDate = drow["REPORTING_DATE1"].ToString();

            HyperLinkRefNo.Text = reportDate;
            HyperLinkRefNo.NavigateUrl = QueryStringModule.Encrypt("NotifiableDisease.aspx?entitycode=" + TPACodeY + "&hospcode=" + hospCode + "&reportdate=" + reportDate);


            FillNotifiableDisease(TPACodeY, hospCode, reportDate);

            if (ddlDisease.Items.FindByValue(drow["REPORTID"].ToString().Trim()) != null)
            {
                ddlDisease.ClearSelection();
                ddlDisease.Items.FindByValue(drow["REPORTID"].ToString().Trim()).Selected = true;
            }

            txtPatientName.Text = drow["PATIENT_NAME"].ToString();
            txtDateOfBirth.Text = drow["DATE_OF_BIRTH1"].ToString() == "01/01/1900" ? string.Empty : drow["DATE_OF_BIRTH1"].ToString();
            txtFamilyHeadName.Value = drow["FAMILY_HEAD_NAME"].ToString();
            if (ddlGender.Items.FindByValue(drow["GENDER"].ToString().Trim()) != null)
            {
                ddlGender.ClearSelection();
                ddlGender.Items.FindByValue(drow["GENDER"].ToString().Trim()).Selected = true;
            }

            txtFamilyCardNo.Text = drow["FAMILY_CARD_NO"].ToString();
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
            //TxtDistrict.Text = drow["PATIENT_DISTRICT"].ToString();
            if (ddlDistrict.Items.FindByText(drow["PATIENT_DISTRICT"].ToString()) != null)
            {
                ddlDistrict.ClearSelection();
                ddlDistrict.Items.FindByText(drow["PATIENT_DISTRICT"].ToString()).Selected = true;
            }
            TxtCountryTB.Text = drow["PATIENT_COUNTRY"].ToString();
            TxtPostalCodeTB.Text = drow["PINCODE"].ToString();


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
            if (drow["UPLOAD_FILE3"].ToString().Length > 3)
            {
                LBFile3.Text = drow["UPLOAD_FILE3"].ToString();
                LBFile3.Visible = true;
                txtUploadFilesRemarks3.Text = drow["UPLOAD_FILE3_REMARKS"].ToString();
            }
            if (drow["UPLOAD_FILE4"].ToString().Length > 3)
            {
                LBFile4.Text = drow["UPLOAD_FILE4"].ToString();
                LBFile4.Visible = true;
                txtUploadFilesRemarks4.Text = drow["UPLOAD_FILE4_REMARKS"].ToString();
            }
            if (drow["UPLOAD_FILE5"].ToString().Length > 3)
            {
                LBFile5.Text = drow["UPLOAD_FILE5"].ToString();
                LBFile5.Visible = true;
                txtUploadFilesRemarks5.Text = drow["UPLOAD_FILE5_REMARKS"].ToString();
            }

            txtRemarks.Text = drow["REMARKS"].ToString();
            txtClinicalDiagnosis.Text = drow["CLINICALDIAGNOSIS"].ToString();
            txtLabInvestigation.Text = drow["LABINVESTIGATIONS"].ToString();
            txtFinalDiagnosis.Text = drow["FINALDIAGNOSIS"].ToString();
            txtDOA.Text = drow["DOA1"].ToString();
            txtDOD.Text = drow["DOD1"].ToString();
            //txtConditionAtDischarge.Text = drow["CONDITIONATDISCHARGE"].ToString();
            if (ddlConditionAtDischarge.Items.FindByText(drow["CONDITIONATDISCHARGE"].ToString()) != null)
            {
                ddlConditionAtDischarge.ClearSelection();
                ddlConditionAtDischarge.Items.FindByText(drow["CONDITIONATDISCHARGE"].ToString()).Selected = true;
            }
        }
    }

  

    private bool FinalValidation()
    {
        objHelperBAL = new HelperBAL();
        string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
        FileUpload[] upfileControls = { fupUploadFiles1, fupUploadFiles2, fupUploadFiles3, fupUploadFiles4, fupUploadFiles5 };
        string chkname = "";
        string refno = string.Empty;
        if (Request.QueryString["refno"] != null && !String.IsNullOrEmpty(DP_refno))
        {
            refno = DP_refno;
        }
        if (Session["userrole"].ToString() != "PreAuthorizer")
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Invalid login. Please logout and try again.');", true);
            return false;
        }

        if (ddlDisease.SelectedIndex == 0)
        {
            lblMessage.Text = "Please Select Notifiable Disease.";
            return false;
        }

        long num;
        //if (txtFamilyCardNo.Text.Trim().Length < 1)
        //{
        //    lblMessage.Text = "Please Enter Family Card No.";
        //    return false;
        //}
        //if (!IsNumeric(TxtTPAID.Text.Trim()))
        //{
        //    lblMessage.Text = "Please Enter URN No in Numbers.";
        //    return false;
        //}
        //if (TxtTPAID.Text.Trim().Length != 22)
        //{
        //    lblMessage.Text = "Please Enter URN No (22 chr.).";
        //    return false;
        //}
        if (txtPatientName.Text.Trim().Length < 3)
        {
            lblMessage.Text = "Please Enter Patient Name.";
            return false;
        }

        if (!objHelperBAL.checkSpecialChar(txtPatientName.Text))
        {
            lblMessage.Text = specialCharError +" in Patient Name.";
            return false;
        }

        if (txtFatherName.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtFatherName.Text))
        {
            lblMessage.Text = specialCharError + " in Father Name.";
            return false;
        }

        //if (ddlFamilyCardType.SelectedIndex < 1)
        //{
        //    lblMessage.Text = "Please Select Card Type ";
        //    return false;
        //}
        //if (ddlmastercast.SelectedIndex < 1)
        //{
        //    lblMessage.Text = "Please Select Member Caste/Category";
        //    return false;
        //}
        if (txtDateOfBirth.Text.Trim().Length !=10 && txtage.Value.Trim().Length < 1)
        {
            lblMessage.Text = "Please Enter Date Of Birth(DD/MM/YYYY) or Age(in num).";
            return false;
        }

        if (txtDateOfBirth.Text.Length == 10 && !objHelperBAL.checkDate(txtDateOfBirth.Text.Trim()))
        {
            lblMessage.Text = "DOB format is wrong.";
            return false;
        }

        if (txtage.Value.Trim().Length > 0 && !Int64.TryParse(txtage.Value.Trim(), out num))
        {
            lblMessage.Text = "Please Enter Age In Number.";
            return false;
        }
        if (txtage.Value.Length > 0 && DDlage.SelectedIndex == 0)
        {
            lblMessage.Text = "Please Select Age (years/months/days).";
            return false;
        }
        if (ddlGender.SelectedIndex < 1)
        {
            lblMessage.Text = "Please Select Gender.";
            return false;
        }
        if (txtMobileNo.Value.Trim().Length > 0 && txtMobileNo.Value.Trim().Length != 10)
        {
            lblMessage.Text = "Please Enter moblie No(10 digit).";
            return false;
        }
        if (txtMobileNo.Value.Trim().Length > 0 && !Int64.TryParse(txtMobileNo.Value.Trim(), out num))
        {
            lblMessage.Text = "Please Enter Mobile No. in Numbers.";
            return false;
        } 
        if (txtAddress.Value.Trim().Length < 3)
        {
            lblMessage.Text = "Please Enter Address.";
            return false;
        }

        if (!objHelperBAL.checkSpecialChar(txtAddress.Value))
        {
            lblMessage.Text = specialCharError + " in Address.";
            return false;
        }

        //if (TxtVillage.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtVillage.Text.Trim()))
        //{
        //    lblMessage.Text = specialCharError + " in Village.";
        //    return false;
        //}

        //if (TxtCityTB.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtCityTB.Text.Trim()))
        //{
        //    lblMessage.Text = specialCharError + " in Taluk.";
        //    return false;
        //}

        if (ddlDistrict.SelectedIndex==0)
        {
            lblMessage.Text = "Please Select District.";
            return false;
        }
        if (TxtPostalCodeTB.Text.Trim().Length < 6)
        {
            lblMessage.Text = "Please Enter Postal Code(6 digit).";
            return false;
        }
        if (!Int64.TryParse(TxtPostalCodeTB.Text.Trim(), out num))
        {
            lblMessage.Text = "Please Enter Postal Code in Numbers.";
            return false;
        }
        //if (!String.IsNullOrEmpty(Request.Form["txtAadharCardNo"]) && IsNumeric(Request.Form["txtAadharCardNo"].ToString()) == false)
        //{
        //    lblMessage.Text = "Please Enter Aadhar CardNo in Numbers";
        //    return false;
        //}
        //if (!String.IsNullOrEmpty(Request.Form["txtAadharCardNo"]) && Request.Form["txtAadharCardNo"].ToString().Length !=12)
        //{
        //    lblMessage.Text = "Please Enter 12 digit Aadhar CardNo";
        //    return false;
        //}

        if (txtClinicalDiagnosis.Text.Trim().Length < 3)
        {
            lblMessage.Text = "Please Enter Clinical Diagnosis.";
            return false;
        }
        if (txtClinicalDiagnosis.Text.Trim().Length > 3 && !objHelperBAL.checkSpecialChar(txtClinicalDiagnosis.Text.Trim()))
        {
            lblMessage.Text = "Please Enter Valid Clinical Diagnosis.";
            return false;
        }

        if (txtLabInvestigation.Text.Trim().Length < 3)
        {
            lblMessage.Text = "Please Enter Lab Investigation.";
            return false;
        }
        if (txtLabInvestigation.Text.Trim().Length > 3 && !objHelperBAL.checkSpecialChar(txtLabInvestigation.Text.Trim()))
        {
            lblMessage.Text = "Please Enter Valid Lab Investigation.";
            return false;
        }

        if (txtFinalDiagnosis.Text.Trim().Length < 3)
        {
            lblMessage.Text = "Please Enter Final Diagnosis.";
            return false;
        }
        if (txtFinalDiagnosis.Text.Trim().Length > 3 && !objHelperBAL.checkSpecialChar(txtFinalDiagnosis.Text.Trim()))
        {
            lblMessage.Text = "Please Enter Valid Final Diagnosis.";
            return false;
        }

        if (txtDOA.Text.Length == 10 && !objHelperBAL.checkDate(txtDOA.Text.Trim()))
        {
            lblMessage.Text = "DOA format is wrong.";
            return false;
        }

        if (txtDOD.Text.Length == 10 && !objHelperBAL.checkDate(txtDOD.Text.Trim()))
        {
            lblMessage.Text = "DOD format is wrong.";
            return false;
        }

        //if (txtConditionAtDischarge.Text.Trim().Length < 3)
        //{
        //    lblMessage.Text = "Please Enter Condition At Discharge.";
        //    return false;
        //}

        //if (fupUploadFiles1.Enabled==true && fupUploadFiles1.PostedFile.FileName == "" && fupUploadFiles2.Enabled==true && fupUploadFiles2.PostedFile.FileName == "" && LBFile1.Text.ToString() == "" && LBFile2.Text.ToString() == "")
        //{
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Upload File(s).');", true);
        //    return false;
        //}

        //File upload validation
        for (int i = 0; i < 5; i++)
        {
            if (upfileControls[i].PostedFile != null)
            {
                chkname = System.IO.Path.GetFileName(upfileControls[i].PostedFile.FileName);
                if (chkname != "")
                {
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
                    if (Request.QueryString["reqtype"] == null && (LBFile1.Text.ToLower().Equals(refno.ToLower() + "_1_" + upfileControls[i].PostedFile.FileName.ToLower()) || LBFile2.Text.ToLower().Equals(refno.ToLower() + "_1_" + upfileControls[i].PostedFile.FileName.ToLower())))
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The fileName already uploaded... ');", true);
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
        //END

        return true;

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


    protected void LbDocumentDownload_Click(object sender, EventArgs e)
    {
        try
        {
            LinkButton btn = (LinkButton)sender;
            string filename = btn.Text.ToString();
            LinkDownload_Click(filename);
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMessage.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            lblMessage.Text = "There seems to be an Exception." + ex.ToString();
        }
    }

    protected void LinkDownload_Click(string Filename)
    {
        string fixedpath = ConfigurationManager.AppSettings["PREAUTH"] + "\\";
        string buff = Filename.ToString();
        //  int buff1 = GridViewShowUploadedFiles.SelectedIndex;
        string path = fixedpath + buff;
        System.IO.FileInfo file = new System.IO.FileInfo(path);

        if (file.Exists)
        {
            Response.Clear();
            Response.AddHeader("Content-Disposition", "attachment; filename=" + file.Name);
            Response.AddHeader("Content-Length", file.Length.ToString());
            Response.ContentType = "application/octet-stream";
            Response.TransmitFile(file.FullName);
            Response.End();
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.alert('This file does not exist.');", true);
        }
    }

    private string[] UploadDocuement(FileUpload[] FileUploadDoc, string reffno, string documentType)
    {
        string ext = string.Empty;
        string[] ArrFileNames = new string[5];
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

                //hidRefno.Value
                string hid = "1";
                Int64 num = 0;
                if (ViewState["HID"] != null && Int64.TryParse(ViewState["HID"].ToString(), out num))
                {
                    hid = (num + 1).ToString();
                }

                strFilename = reffno + "_" + hid + "_" + documentType + "_" + strFilename;
                if (strFilename.Length > 200)
                {
                    strFilename = strFilename.Substring(0, 196);
                    strFilename = strFilename + "...";
                }
                if ((FileUploadDoc[i].PostedFile.ContentLength > 0) && (FileUploadDoc[i].PostedFile.ContentLength < UploadFileMaxSize))
                {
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

   
    protected void saveData()
    {
        objNDPatientBO = new NotifiableDiseasePatientBO();
        objPreauthBAL = new PreAuthBAL();
        objMasterTypeBAL = new MasterTypeBAL();
        objHelperBAL = new HelperBAL();
        string subaddress = "";
        string RefRemark = "";
        string Remark1 = "";
        string Remark2 = "";
        string Remark3 = "";
        string Remark4 = "";
        string Remark5 = "";
        string refid = "";
        string inscode = "";
        string[] ArrFileNames = new string[2];
        string refnoprefix = "";
        string mastertypedata = "POLYN";

        lblMessage.Text = "";

        string refno = Convert.ToString(Request.QueryString["refno"]);
        try
        {
            if (FinalValidation())
            {
                PageControls_Encode();
                refnoprefix = objMasterTypeBAL.GetMasterTypeDataSet(mastertypedata, hidTpaCode.Value);
                if (refnoprefix.Length <= 10)
                {
                    if (!objHelperBAL.CheckBlackList(refnoprefix))
                    {
                        if (Request.QueryString["refno"] != null && !String.IsNullOrEmpty(DP_refno))
                        {
                            objNDPatientBO.REFNO = DP_refno;
                        }
                        else
                        {
                            objNDPatientBO.REFNO = "";
                        }
                        if (ddlDisease.SelectedIndex > 0 )
                        {
                            objNDPatientBO.REPORTID = ddlDisease.SelectedItem.Value.ToString();

                            objNDPatientBO.PATIENT_NAME = txtPatientName.Text.ToString().Trim();
                            objNDPatientBO.FATHER_NAME = txtFatherName.Text.ToString().Trim();

                            if (txtDateOfBirth.Text != "")
                            {
                                objNDPatientBO.DATE_OF_BIRTH = Convert.ToString(txtDateOfBirth.Text.Trim());
                            }
                            else
                            {
                                objNDPatientBO.DATE_OF_BIRTH = "";
                            }
                            objNDPatientBO.FAMILY_HEAD_NAME = txtFamilyHeadName.Value.ToString().Trim();
                            objNDPatientBO.GENDER = ddlGender.SelectedValue.Trim();
                            objNDPatientBO.FAMILY_CARD_NO = txtFamilyCardNo.Text.ToString().Trim();

                            objNDPatientBO.PR_TPAID = TxtTPAID.Text.ToString().Trim();
                            if (ddlIsChild.SelectedValue.Trim().Equals("1"))
                            {
                                objNDPatientBO.IS_CHILD = true;
                            }
                            else
                            {
                                objNDPatientBO.IS_CHILD = false;
                            }
                            if (ddlRelationWithHead.SelectedIndex > 0)
                            {
                                objNDPatientBO.RELATION_WITH_HEAD = ddlRelationWithHead.SelectedItem.Text.Trim();
                            }
                            else
                            {
                                objNDPatientBO.RELATION_WITH_HEAD = "";
                            }

                            if (txtage.Value.ToString().Trim().Length > 0)
                            {
                                objNDPatientBO.AGE = Convert.ToInt64(txtage.Value.ToString().Trim());
                            }
                            else
                            {
                                objNDPatientBO.AGE = 0;
                            }
                            objNDPatientBO.AGE_TIME = DDlage.SelectedValue.Trim();
                            objNDPatientBO.MOBILE = txtMobileNo.Value.ToString().Trim();
                            objNDPatientBO.CASTE = ddlmastercast.SelectedItem.Text.Trim();
                            objNDPatientBO.MARITAL_STATUS = ddlMaritalStatus.SelectedIndex > 0 ? ddlMaritalStatus.SelectedItem.Text : string.Empty;
                            subaddress = txtAddress.Value.ToString().Trim();
                            if (subaddress.Length > 100)
                            {
                                subaddress = subaddress.Substring(0, 100);
                            }
                            objNDPatientBO.ADDRESS = subaddress;
                            if (ddlFamilyType.SelectedIndex > 0)
                            {
                                objNDPatientBO.FAMILY_TYPE = ddlFamilyType.SelectedItem.Text.Trim();
                            }
                            else
                            {
                                objNDPatientBO.FAMILY_TYPE = "";
                            }
                            if (ddlFamilyCardType.SelectedIndex > 0)
                            {
                                objNDPatientBO.FAMILY_CARD_TYPE = ddlFamilyCardType.SelectedItem.Text.Trim();
                            }
                            else
                            {
                                objNDPatientBO.FAMILY_CARD_TYPE = "";
                            }
                            objNDPatientBO.EMAIL = txtMail.Value.Trim();
                            objNDPatientBO.PATIENT_VILLAGE = TxtVillage.Text.Trim();
                            objNDPatientBO.PATIENT_STATE = TxtState.Text.Trim();
                            objNDPatientBO.PATIENT_TALUK = TxtCityTB.Text.Trim();
                            objNDPatientBO.PATIENT_COUNTRY = TxtCountryTB.Text.Trim();
                            objNDPatientBO.PINCODE = TxtPostalCodeTB.Text.Trim();

                            objNDPatientBO.SUBMITTED_BY = Convert.ToString(Session["userid"]);
                            objNDPatientBO.PATIENT_DISTRICT = ddlDistrict.SelectedIndex > 0 ? ddlDistrict.SelectedItem.Text.ToString() : string.Empty; //TxtDistrict.Text.Trim();

                            objNDPatientBO.ENROLMENTTYPE = hidEnrolmentType.Value.ToString() == "0" ? 0 : Convert.ToInt32(hidEnrolmentType.Value.Trim());
                            //objNDPatientBO.AADHAR_CARD_NO = txtAadharCardNo.Text.ToString().Trim();
                            if (!String.IsNullOrEmpty(Request.Form["txtAadharCardNo"]) && Request.Form["txtAadharCardNo"].ToString().Length == 12)
                            {
                                objNDPatientBO.AADHAR_CARD_NO = Request.Form["txtAadharCardNo"].ToString();
                            }
                            else
                            {
                                objNDPatientBO.AADHAR_CARD_NO = ViewState["AADHAR_CARD_NO"] != null ? ViewState["AADHAR_CARD_NO"].ToString() : string.Empty;
                            }
                            string remarks = txtRemarks.Text.ToString().Trim();
                            if (remarks.Length > 1000)
                            {
                                remarks = remarks.Substring(0, 1000);
                            }
                            objNDPatientBO.REMARKS = remarks;

                            objNDPatientBO.CLINICALDIAGNOSIS = txtClinicalDiagnosis.Text.Trim().Length > 1000 ? txtClinicalDiagnosis.Text.Trim().Substring(0, 1000) : txtClinicalDiagnosis.Text.Trim();
                            objNDPatientBO.LABINVESTIGATIONS = txtLabInvestigation.Text.Trim().Length > 1000 ? txtLabInvestigation.Text.Trim().Substring(0, 1000) : txtLabInvestigation.Text.Trim();
                            objNDPatientBO.FINALDIAGNOSIS = txtFinalDiagnosis.Text.Trim().Length > 1000 ? txtFinalDiagnosis.Text.Trim().Substring(0, 1000) : txtFinalDiagnosis.Text.Trim();
                            objNDPatientBO.DOA = txtDOA.Text.Trim();
                            objNDPatientBO.DOD = txtDOD.Text.Trim();
                            objNDPatientBO.CONDITIONATDISCHARGE =  ddlConditionAtDischarge.SelectedIndex > 0 ? ddlConditionAtDischarge.SelectedItem.Text.Trim() : string.Empty;  //txtConditionAtDischarge.Text.Trim().Length > 1000 ? txtConditionAtDischarge.Text.Trim().Substring(0, 1000) : txtConditionAtDischarge.Text.Trim();

                            refid = objPreauthBAL.SaveNotifiable_Disease_Patient(objNDPatientBO, refnoprefix);
                            if (!String.IsNullOrEmpty(refid))
                            {
                                hidRefno.Value = refid;
                                FileUpload[] FileUploadDoc = new FileUpload[5] { fupUploadFiles1, fupUploadFiles2, fupUploadFiles3, fupUploadFiles4, fupUploadFiles5 };
                                ArrFileNames = UploadDocuement(FileUploadDoc, refid, "PND");
                                if (Convert.ToString(ArrFileNames[0]) != null)
                                {
                                    objNDPatientBO.UPLOAD_FILE1 = Convert.ToString(ArrFileNames[0]);
                                }
                                else if (LBFile1.Text.Length > 0)
                                {
                                    objNDPatientBO.UPLOAD_FILE1 = LBFile1.Text.Trim();
                                }
                                else
                                {
                                    objNDPatientBO.UPLOAD_FILE1 = "";
                                }

                                if (Convert.ToString(ArrFileNames[1]) != null)
                                {
                                    objNDPatientBO.UPLOAD_FILE2 = Convert.ToString(ArrFileNames[1]);
                                }
                                else if (LBFile2.Text.Length > 0)
                                {
                                    objNDPatientBO.UPLOAD_FILE2 = LBFile2.Text.Trim();
                                }
                                else
                                {
                                    objNDPatientBO.UPLOAD_FILE2 = "";
                                }


                                if (Convert.ToString(ArrFileNames[2]) != null)
                                {
                                    objNDPatientBO.UPLOAD_FILE3 = Convert.ToString(ArrFileNames[2]);
                                }
                                else if (LBFile3.Text.Length > 0)
                                {
                                    objNDPatientBO.UPLOAD_FILE3 = LBFile3.Text.Trim();
                                }
                                else
                                {
                                    objNDPatientBO.UPLOAD_FILE3 = "";
                                }

                                if (Convert.ToString(ArrFileNames[3]) != null)
                                {
                                    objNDPatientBO.UPLOAD_FILE4 = Convert.ToString(ArrFileNames[3]);
                                }
                                else if (LBFile4.Text.Length > 0)
                                {
                                    objNDPatientBO.UPLOAD_FILE4 = LBFile4.Text.Trim();
                                }
                                else
                                {
                                    objNDPatientBO.UPLOAD_FILE4 = "";
                                }

                                if (Convert.ToString(ArrFileNames[4]) != null)
                                {
                                    objNDPatientBO.UPLOAD_FILE5 = Convert.ToString(ArrFileNames[4]);
                                }
                                else if (LBFile5.Text.Length > 0)
                                {
                                    objNDPatientBO.UPLOAD_FILE5 = LBFile5.Text.Trim();
                                }
                                else
                                {
                                    objNDPatientBO.UPLOAD_FILE5 = "";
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
                                Remark3 = txtUploadFilesRemarks3.Text.Trim();
                                if (Remark3.Length > 500)
                                {
                                    Remark3 = Remark3.Substring(0, 500);
                                }
                                Remark4 = txtUploadFilesRemarks4.Text.Trim();
                                if (Remark4.Length > 500)
                                {
                                    Remark4 = Remark4.Substring(0, 500);
                                }
                                Remark5 = txtUploadFilesRemarks5.Text.Trim();
                                if (Remark5.Length > 500)
                                {
                                    Remark5 = Remark5.Substring(0, 500);
                                }

                                objNDPatientBO.UPLOAD_FILE1_REMARKS = Remark1;
                                objNDPatientBO.UPLOAD_FILE2_REMARKS = Remark2;
                                objNDPatientBO.UPLOAD_FILE3_REMARKS = Remark3;
                                objNDPatientBO.UPLOAD_FILE4_REMARKS = Remark4;
                                objNDPatientBO.UPLOAD_FILE5_REMARKS = Remark5;

                                objPreauthBAL.SaveNotifiable_DiseaseDraftFiles(objNDPatientBO, refid);
                                if (btnSubmit.Text.Equals("Submit"))
                                {
                                    Session["msg"] = "Notifiable Disease Patient Info. Has Been Submitted For RefNo: " + refid + ".";
                                }
                                else
                                {
                                    Session["msg"] = "Notifiable Disease Patient Info. Has Been Updated For RefNo: " + refid + ".";
                                }
                            }
                            else
                            {
                                Session["msg"] = "Notifiable Disease Patient Info. cannot be saved now, please try after some time";
                            }
                            Response.Redirect(QueryStringModule.Encrypt("NotifiableDiseasePatient.aspx?entitycode=" + hidTpaCode.Value + "&hospcode=" + ViewState["HOSPCODE"].ToString() + "&reportdate=" + lblReportDate.Text)); 
                        }
                        else
                        {
                            lblMessage.Text = "Notifiable Disease Patient Info. cannot be saved now, due to invalid Parameters.";
                        }
                    }
                    else
                    {
                        lblMessage.Text = "Please enter POLICY YEAR NUMBER PREFIX master without special characters.";
                        return;
                    }
                }
                else
                {
                    lblMessage.Text = "POLICY YEAR NUMBER PREFIX should be less than or equal to 10 characters ";
                }
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("saveData ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("saveData ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void BtnSaveYes_Click(object sender, EventArgs e)
    {
        try
        {
            string userrole = Convert.ToString(Session["userRole"]);
            saveData();
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("BtnSaveYes_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("BtnSaveYes_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void BtnBack_Click(object sender, EventArgs e)
    {
        try
        {

            if (ViewState["HOSPCODE"]!=null)
            {
                string tpaCode = hidTpaCode.Value;
                string hospCode = ViewState["HOSPCODE"].ToString();
                string reportDate = lblReportDate.Text.Trim();

                if (tpaCode.Length > 3 && hospCode.Length > 3 && reportDate.Length == 10)
                {
                    Response.Redirect(QueryStringModule.Encrypt("NotifiableDisease.aspx?entitycode=" + tpaCode + "&hospcode=" + hospCode + "&reportdate=" + reportDate));
                }
                else
                {
                    Response.Redirect("HospitalPreauthInbox.aspx");
                }
            }
            else
            {
                string entitytype = Convert.ToString(Session["entitytype"]);
                if (entitytype == "H")
                {
                    Response.Redirect("HospitalPreauthInbox.aspx");
                }
                else
                {
                    Response.Redirect("~/PPN/TPA/UI/TPAInbox.aspx");
                }
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("BtnSaveYes_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMessage.Text = Err_Text;
            appErr.Err_Log_Write("BtnSaveYes_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    public Dictionary<string, string> PageControls_Encode()
    {
        Dictionary<string, string> allTextEnteredOnPage = new Dictionary<string, string>();
        foreach (Control c in this.Page.Form.Controls)
        {
            foreach (Control childc in c.Controls)
            {
                if (childc is TextBox)
                {
                    TextBox ctrl = (TextBox)childc;
                    allTextEnteredOnPage.Add(ctrl.ID, Server.HtmlEncode(ctrl.Text));
                    ctrl.Text = Server.HtmlEncode(ctrl.Text);
                }
                //HtmlInputFile[] fileControls
                if (childc is HtmlTextArea)
                {
                    HtmlTextArea ctrl = (HtmlTextArea)childc;
                    allTextEnteredOnPage.Add(ctrl.ID, Server.HtmlEncode(ctrl.Value));
                    ctrl.Value = Server.HtmlEncode(ctrl.Value);
                }
                if (childc is HtmlInputText)
                {
                    HtmlInputText ctrl = (HtmlInputText)childc;
                    allTextEnteredOnPage.Add(ctrl.ID, Server.HtmlEncode(ctrl.Value));
                    ctrl.Value = Server.HtmlEncode(ctrl.Value);
                }

                if (childc is UpdatePanel)
                {
                    foreach (Control pnlCtrl in childc.Controls)
                    {
                        foreach (Control ctrl3 in pnlCtrl.Controls)
                        {
                            if (ctrl3 is TextBox)
                            {
                                TextBox ctrl = (TextBox)ctrl3;
                                allTextEnteredOnPage.Add(ctrl.ID, Server.HtmlEncode(ctrl.Text));
                                ctrl.Text = Server.HtmlEncode(ctrl.Text);
                            }
                            if (ctrl3 is HtmlTextArea)
                            {
                                HtmlTextArea ctrl = (HtmlTextArea)ctrl3;
                                allTextEnteredOnPage.Add(ctrl.ID, Server.HtmlEncode(ctrl.Value));
                                ctrl.Value = Server.HtmlEncode(ctrl.Value);
                            }
                            if (ctrl3 is HtmlInputText)
                            {
                                HtmlInputText ctrl = (HtmlInputText)ctrl3;
                                allTextEnteredOnPage.Add(ctrl.ID, Server.HtmlEncode(ctrl.Value));
                                ctrl.Value = Server.HtmlEncode(ctrl.Value);
                            }

                            if (ctrl3 is HtmlTableRow)
                            {
                                foreach (Control ctrl2 in ctrl3.Controls)
                                {
                                    if (ctrl2 is HtmlTableCell)
                                    {
                                        foreach (Control ctrl4 in ctrl2.Controls)
                                        {
                                            if (ctrl4 is TextBox)
                                            {
                                                TextBox ctrl = (TextBox)ctrl4;
                                                allTextEnteredOnPage.Add(ctrl.ID, Server.HtmlEncode(ctrl.Text));
                                                ctrl.Text = Server.HtmlEncode(ctrl.Text);
                                            }
                                            if (ctrl4 is HtmlTextArea)
                                            {
                                                HtmlTextArea ctrl = (HtmlTextArea)ctrl4;
                                                allTextEnteredOnPage.Add(ctrl.ID, Server.HtmlEncode(ctrl.Value));
                                                ctrl.Value = Server.HtmlEncode(ctrl.Value);
                                            }
                                            if (ctrl4 is HtmlInputText)
                                            {
                                                HtmlInputText ctrl = (HtmlInputText)ctrl4;
                                                allTextEnteredOnPage.Add(ctrl.ID, Server.HtmlEncode(ctrl.Value));
                                                ctrl.Value = Server.HtmlEncode(ctrl.Value);
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }  //end of updatepanel

            }
        }
        return allTextEnteredOnPage;
    }

    public Dictionary<string, string> PageControls_Decode()
    {
        Dictionary<string, string> allTextEnteredOnPage = new Dictionary<string, string>();
        foreach (Control c in this.Page.Form.Controls)
        {
            foreach (Control childc in c.Controls)
            {
                if (childc is TextBox)
                {
                    TextBox ctrl = (TextBox)childc;
                    allTextEnteredOnPage.Add(ctrl.ID, Server.HtmlDecode(ctrl.Text));
                    ctrl.Text = Server.HtmlDecode(ctrl.Text);
                    //ctrl.Attributes.Add("onpaste", "JavaScript:return false;");
                }
                if (childc is HtmlTextArea)
                {
                    HtmlTextArea ctrl = (HtmlTextArea)childc;
                    allTextEnteredOnPage.Add(ctrl.ID, Server.HtmlDecode(ctrl.Value));
                    ctrl.Value = Server.HtmlDecode(ctrl.Value);
                    //ctrl.Attributes.Add("onpaste", "JavaScript:return false;");
                }
                if (childc is HtmlInputText)
                {
                    HtmlInputText ctrl = (HtmlInputText)childc;
                    allTextEnteredOnPage.Add(ctrl.ID, Server.HtmlDecode(ctrl.Value));
                    ctrl.Value = Server.HtmlDecode(ctrl.Value);
                    //ctrl.Attributes.Add("onpaste", "JavaScript:return false;");
                }

                if (childc is UpdatePanel)
                {
                    foreach (Control pnlCtrl in childc.Controls)
                    {
                        foreach (Control ctrl3 in pnlCtrl.Controls)
                        {
                            if (ctrl3 is TextBox)
                            {
                                TextBox ctrl = (TextBox)ctrl3;
                                allTextEnteredOnPage.Add(ctrl.ID, Server.HtmlDecode(ctrl.Text));
                                ctrl.Text = Server.HtmlDecode(ctrl.Text);
                                //ctrl.Attributes.Add("onpaste", "JavaScript:return false;");
                            }
                            if (ctrl3 is HtmlTextArea)
                            {
                                HtmlTextArea ctrl = (HtmlTextArea)ctrl3;
                                allTextEnteredOnPage.Add(ctrl.ID, Server.HtmlDecode(ctrl.Value));
                                ctrl.Value = Server.HtmlDecode(ctrl.Value);
                                //ctrl.Attributes.Add("onpaste", "JavaScript:return false;");
                            }
                            if (ctrl3 is HtmlInputText)
                            {
                                HtmlInputText ctrl = (HtmlInputText)ctrl3;
                                allTextEnteredOnPage.Add(ctrl.ID, Server.HtmlDecode(ctrl.Value));
                                ctrl.Value = Server.HtmlDecode(ctrl.Value);
                                //ctrl.Attributes.Add("onpaste", "JavaScript:return false;");
                            }

                            if (ctrl3 is HtmlTableRow)
                            {
                                foreach (Control ctrl2 in ctrl3.Controls)
                                {
                                    if (ctrl2 is HtmlTableCell)
                                    {
                                        foreach (Control ctrl4 in ctrl2.Controls)
                                        {
                                            if (ctrl4 is TextBox)
                                            {
                                                TextBox ctrl = (TextBox)ctrl4;
                                                allTextEnteredOnPage.Add(ctrl.ID, Server.HtmlDecode(ctrl.Text));
                                                ctrl.Text = Server.HtmlDecode(ctrl.Text);
                                                //ctrl.Attributes.Add("onpaste", "JavaScript:return false;");
                                            }
                                            if (ctrl4 is HtmlTextArea)
                                            {
                                                HtmlTextArea ctrl = (HtmlTextArea)ctrl4;
                                                allTextEnteredOnPage.Add(ctrl.ID, Server.HtmlDecode(ctrl.Value));
                                                ctrl.Value = Server.HtmlDecode(ctrl.Value);
                                                //ctrl.Attributes.Add("onpaste", "JavaScript:return false;");
                                            }
                                            if (ctrl4 is HtmlInputText)
                                            {
                                                HtmlInputText ctrl = (HtmlInputText)ctrl4;
                                                allTextEnteredOnPage.Add(ctrl.ID, Server.HtmlDecode(ctrl.Value));
                                                ctrl.Value = Server.HtmlDecode(ctrl.Value);
                                                //ctrl.Attributes.Add("onpaste", "JavaScript:return false;");
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }  //end of updatepanel
              
            }
        }
        return allTextEnteredOnPage;
    }

    protected void GVPatient_RowDataBound(object sender, GridViewRowEventArgs e)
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
            }
            catch (ThreadAbortException ex)
            {
            }
            catch (HttpException ex)
            {
                lblMessage.Text = Err_Text;
                appErr.Err_Log_Write("GVPatient_RowDataBound ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team. ");
            }
            catch (Exception ex)
            {
                lblMessage.Text = Err_Text;
                appErr.Err_Log_Write("GVPatient_RowDataBound ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team. ");
            }
            finally
            {
            }
        }
    }
}