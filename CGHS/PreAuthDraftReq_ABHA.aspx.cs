using krdh.connector;
using krdh.parameters;
using KRDHConnector;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Globalization;
using System.IO;
//using System.Runtime.Serialization.json;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Xml;

public partial class CGHS_PreAuthDraftReq_ABHA : System.Web.UI.Page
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
    EntityMemberDistrictBAL objEntityMemberDistrictBAL = null;
    HCAttendeeBAL objHCAttendeeBAL = null;
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();

    CultureInfo enGB = new CultureInfo("en-GB");
    private string userID;
    int fillfamily = 0;
    int w0 = 100;
    int relation = 0;
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);

    DownloadBAL fBAL = new DownloadBAL(); //added by Karthick on 12-05-2016 - file upload download
    PreAuthBAL ObjpreAuthBAL = null;
    string preauth_filepath = Convert.ToString(ConfigurationManager.AppSettings["Preauth_filepath_key"]);
    string ABHA_BaseAddress = Convert.ToString(ConfigurationManager.AppSettings["ABHA_SERVER_URI"]);
    string ABHA_BaseAddress1 = Convert.ToString(ConfigurationManager.AppSettings["ABHA_SERVER_URI1"]);

    string ABHA_benefitId = Convert.ToString(ConfigurationManager.AppSettings["benefitId"]);
    string ABHA_benefitName = Convert.ToString(ConfigurationManager.AppSettings["benefitName"]);
    string ABHAPath = Convert.ToString(ConfigurationManager.AppSettings["ABHAPath"]);
    InsertRequestLog inertLog = null;
    InsertRequestLog insertRespLog = null;
    XmlDocument xmlDoc = null;
    string accesstoken = string.Empty;
    string Url = string.Empty;
    string body = string.Empty;
    string response = string.Empty;
    string messageCreation = null;

    string decrefno = null;
    string decTPACodeY = null;
    UserBAL objUserBAL = new UserBAL();
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();

    // Encrytpion encry = new Encrytpion();
    string ABHA_Demographic_Encryption = Convert.ToString(ConfigurationManager.AppSettings["ABHA_DEMOGRAGHIC_ENCRYPTION_URL"]);
    string ABHA_Demographic_Creation = Convert.ToString(ConfigurationManager.AppSettings["ABHA_DEMOGRAGHIC_Creation_URL"]);

    public static int GetTimeOut = 3;

    DemograhicCreateBO objDemo = new DemograhicCreateBO();
    #endregion


    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        objHelperBAL = new HelperBAL();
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

            //else if (!objUserBAL.isPageExits(Session["entitytype"].ToString(), Session["userrole"].ToString(), System.IO.Path.GetFileName(Request.Path)))
            //{
            //    Response.Redirect(logoutUrl);
            //}
            //else
            //{
            //    if (Request.QueryString["refno"] != null)
            //    {
            //        decrefno = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"]);
            //    }
            //    if (Request.QueryString["TPACodeY"] != null)
            //    {
            //        decTPACodeY = QueryStringModule.DecryptParam("TPACodeY", Request.QueryString["TPACodeY"]);
            //    }


            if (IsPostBack)
            {
                GridGetProfile.Visible = false;
                GridGetDemoProfile.Visible = false;
            }
            if (!IsPostBack)
            {
                if (Request.QueryString["EID"] != null)
                {
                    string strEnrollmentID = QueryStringModule.DecryptParam("type", Convert.ToString(Request.QueryString["EID"]));
                    Btn_MemberPage.Visible = true;
                }
                //txtAadharCardNo.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }
    #endregion




    protected void btnABHAValidate_Click(object sender, EventArgs e)
    {
        //if (string.IsNullOrEmpty(txtAadharCardNo.Value))
        //{
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter Aadhaar Number');", true);
        //    return;
        //}
        //if (txtAadharCardNo.Value.Length < 12)
        //{
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter 12 digit  Aadhaar Number');", true);
        //    return;
        //}
        clearABDMField();
        //rbOTPOption.ClearSelection();
        ModalPopup_abhaValidate.Visible = true;
        ModalPopup_createoption.Visible = false;
        clearABDMField();
        ModalPopup_abhaValidate.Attributes.Add("class", "modalBackground");
    }



    //validation options

    protected void rblABHAValidate_SelectedIndexChanged(object sender, EventArgs e)
    {

        if (rblABHAValidate.SelectedValue.Equals("A"))
        {
            trabhaadress.Visible = true;
            trMobile.Visible = false;
            txtMobileValidate.Text = string.Empty;
            // rbOTPOption.ClearSelection();
        }
        else if (rblABHAValidate.SelectedValue.Equals("M"))
        {
            trabhaadress.Visible = false;
            trMobile.Visible = true;
            txtABhAValidtae.Text = string.Empty;
            // rbOTPOption.ClearSelection();
        }
        else
        {
            trabhaadress.Visible = false;
            trMobile.Visible = false;
        }
    }

    //Step 1

    protected void lnkOTPValidate_Click(object sender, EventArgs e)
    {
        if (rblABHAaadressAdharValidate.SelectedValue.Equals("AN")) //ABHA Number OTP
        {
            lblExhauseted2.Text = string.Empty;
            if (txtABhAValidtae.Text == "" && txtABhAValidtae1.Text == "" && txtABhAValidtae2.Text == "" && txtABhAValidtae3.Text == "")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please enter abha Number');", true);
                ModalPopup_abhaValidate.Visible = true;
                ModalPopup_abhaValidate.Attributes.Add("class", "modalBackground");
            }

            else if (rblABHAValidate.SelectedValue.Equals("A"))
            {
                string abhanumber = txtABhAValidtae.Text.Trim() + "-" + txtABhAValidtae1.Text.Trim() + "-" + txtABhAValidtae2.Text.Trim() + "-" + txtABhAValidtae3.Text.Trim();
                ViewState["withabhanumber"] = abhanumber;
                abhaotp();

                txtABhAValidtae.Text = string.Empty;
                txtABhAValidtae1.Text = string.Empty;
                txtABhAValidtae2.Text = string.Empty;
                txtABhAValidtae3.Text = string.Empty;
                rblABHAValidate.ClearSelection();
            }
            else if (rblABHAValidate.SelectedValue.Equals("M"))
            {
                string abhanumber = txtABhAValidtae.Text.Trim() + "-" + txtABhAValidtae1.Text.Trim() + "-" + txtABhAValidtae2.Text.Trim() + "-" + txtABhAValidtae3.Text.Trim();
                ViewState["withmobile"] = abhanumber;
                aadharotp();

                txtABhAValidtae.Text = string.Empty;
                txtABhAValidtae1.Text = string.Empty;
                txtABhAValidtae2.Text = string.Empty;
                txtABhAValidtae3.Text = string.Empty;
                rblABHAValidate.ClearSelection();
            }
        }
        else if (rblABHAaadressAdharValidate.SelectedValue.Equals("AA")) //ABHA Address OTP
        {
            string abhaAddress = txtAbhaadress.Text.Trim();
            //ViewState[""]=abhaAddress;
            string abhanumber = SearchHealthNumber(abhaAddress);
            lblExhauseted3.Text = string.Empty;
            if (rblABHAValidate.SelectedValue.Equals("A"))
            {
                if (abhanumber != null)
                {
                    abhaAdressAbbnootp(abhanumber);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('No ABHA number is linked to ABHA address');", true);
                    return;
                }
            }
            else if (rblABHAValidate.SelectedValue.Equals("M"))
            {
                AbhaAdressaadharotp(abhaAddress);
            }
        }
        else if (rblABHAaadressAdharValidate.SelectedValue.Equals("AD")) //Aadhaar Number OTP
        {
            if (txtMobileValidate.Text == "")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please enter Aadhaar Number');", true);
                ModalPopup_abhaValidate.Visible = true;
                ModalPopup_abhaValidate.Attributes.Add("class", "modalBackground");
            }
            else if (txtMobileValidate.Text.Length < 12)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please enter 12 digits Aadhaar Number');", true);
                ModalPopup_abhaValidate.Visible = true;
                ModalPopup_abhaValidate.Attributes.Add("class", "modalBackground");
            }
            else
            {
                string aadharno = txtMobileValidate.Text.Trim();
                lblExhauseted4.Text = string.Empty;
                ViewState["AadharNumber"] = aadharno;
                aadharnumberotp();
            }
        }
        else if (rblABHAaadressAdharValidate.SelectedValue.Equals("MOB")) //Mobile Number OTP
        {
            string mobilenumber = txtMobileno.Text.Trim();
            lblExhauseted6.Text = string.Empty;
            ViewState["mobilenumber"] = mobilenumber;
            Mobilenumberotp();
        }
    }

    private void abhaotp()
    {
        string Url = string.Empty;
        string body = string.Empty;
        string response = string.Empty;
        string token = string.Empty;
        try
        {
            if (ViewState["accessToken"] == null)
            {
                token = getHeadersWithClientCredentials();
            }
            else
            {
                token = ViewState["accessToken"].ToString();

            }

            string abhanumber = Convert.ToString(ViewState["withabhanumber"]);

            Task<string> responseTask = GetApiDataAsync(abhanumber);
            string aadharEncrypt = responseTask.Result;

            ABHA_OTP txnId = new ABHA_OTP
            {
                scope = new string[] { "abha-login", "mobile-verify" },
                loginHint = "abha-number",
                loginId = aadharEncrypt,
                otpSystem = "abdm"

            };

            Url = ABHA_BaseAddress + "/profile/login/request/otp";
            body = JsonConvert.SerializeObject(txnId);
            inertLog = new InsertRequestLog();
            string req = inertLog.InsertReqLog(Convert.ToString(Session["entitycode"]), "CreateAadharOTP", body, Convert.ToString(ViewState["aadno"]), Url);
            response = POstRequestCreationABDM(Url, body, token);
            insertRespLog = new InsertRequestLog();
            ResponseAPI APIResponse = JsonConvert.DeserializeObject<ResponseAPI>(response);
            string message = APIResponse.message;

            if (message == null)
            {
                messageCreation = APIResponse.error.message;
            }

            if (messageCreation != null)
            {
                //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + messageCreation + "');", true);
                Response.Write("<script>alert('" + messageCreation + "')</script>");
                ModalPopup_abhaValidate.Visible = true;
                ModalPopup_abhaValidate.Attributes.Add("class", "modalBackground");
            }
            else
            {
                if (message.Contains("You can request for new OTP after 30 seconds"))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + message + "');", true);
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "StartResendTimer2", "valResendTimerOTP();", true);
                }
                else if (message.Contains("Too many request attempted in short period of time. This method is blocked for next 30 minutes"))
                {
                    Response.Write("<script>alert('" + message + "')</script>");
                    ModalPopup_abhaValidate.Visible = true;
                    ModalPopup_abhaValidate.Attributes.Add("class", "modalBackground");
                }
                else
                {
                    ViewState["ValidaterequestId"] = APIResponse.txnId;

                    insertRespLog.InsertResponseLog(req, Convert.ToString(Session["entitycode"]), "Create", response, Convert.ToString(ViewState["aadno"]), "1");

                    int count;
                    if (ViewState["resendA"] == null)
                    {
                        count = 1;
                        ViewState["resendA"] = count;
                    }
                    else
                    {
                        ViewState["resendA"] = Convert.ToInt16(ViewState["resendA"]) + 1;
                    }

                    hdncreateresend.Value = ViewState["resendA"].ToString();
                    if (hdncreateresend.Value == "4")
                    {
                        lblExhauseted2.Visible = false;
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + message + "');", true);
                        ViewState["resendA"] = null;
                    }
                    else
                    {
                        if (hdncreateresend.Value == "3")
                        {
                            lblExhauseted2.Text = "Maximum OTP attempts Exhausted";
                            lblExhauseted2.Visible = true;
                        }

                        lblcount2.Text = Convert.ToString(ViewState["resendA"]) + "/3";
                        lblcount2.Visible = true;
                        string values = hdncreateresend.Value;
                        hdnResponsemessage.Value = message; ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "valResendTimer('" + values + "');", true);
                        // ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + message + "');", true);
                    }
                    ViewState["abha"] = "A";

                    txtABhAValidtae.Text = string.Empty;
                    txtABhAValidtae1.Text = string.Empty;
                    txtABhAValidtae2.Text = string.Empty;
                    txtABhAValidtae3.Text = string.Empty;

                    ModalPop_ValidateMobile.Visible = true;
                    ModalPop_ValidateMobile.Attributes.Add("class", "modalBackground");
                    ModalPopup_abhaValidate.Visible = false;
                }

            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Internal Server Error.. Please try after sometime');", true);
        }
        finally
        {
            insertRespLog = null;
            inertLog = null;
        }
    }

    private void aadharotp()
    {
        string Url = string.Empty;
        string body = string.Empty;
        string response = string.Empty;
        string token = string.Empty;
        try
        {
            if (ViewState["accessToken"] == null)
            {
                token = getHeadersWithClientCredentials();
            }
            else
            {
                token = ViewState["accessToken"].ToString();

            }

            string Aadharno = Convert.ToString(ViewState["withmobile"]);

            Task<string> responseTask = GetApiDataAsync(Aadharno);
            string aadharEncrypt = responseTask.Result;

            ABHA_OTP txnId = new ABHA_OTP
            {
                scope = new string[] { "abha-login", "aadhaar-verify" },
                loginHint = "abha-number",
                loginId = aadharEncrypt,
                otpSystem = "aadhaar"

            };

            Url = ABHA_BaseAddress + "/profile/login/request/otp";
            body = JsonConvert.SerializeObject(txnId);
            inertLog = new InsertRequestLog();
            string req = inertLog.InsertReqLog(Convert.ToString(Session["entitycode"]), "CreateAadharOTP", body, Convert.ToString(ViewState["aadno"]), Url);
            response = POstRequestCreationABDM(Url, body, token);
            insertRespLog = new InsertRequestLog();
            ResponseAPI APIResponse = JsonConvert.DeserializeObject<ResponseAPI>(response);
            string message = APIResponse.message;

            if (message == null)
            {
                messageCreation = APIResponse.error.message;
            }

            if (messageCreation != null)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + messageCreation + "');", true);
                ModalPopup_abhaValidate.Visible = true;
                ModalPopup_abhaValidate.Attributes.Add("class", "modalBackground");
            }
            else
            {
                if (message.Contains("You can request for new OTP after 30 seconds"))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + message + "');", true);
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "StartResendTimer3", "valResendTimerOTP();", true);
                }
                else if (message.Contains("Too many request attempted in short period of time. This method is blocked for next 30 minutes"))
                {
                    Response.Write("<script>alert('" + message + "')</script>");
                    ModalPopup_abhaValidate.Visible = true;
                    ModalPopup_abhaValidate.Attributes.Add("class", "modalBackground");
                }
                else
                {
                    ViewState["ValidaterequestIdAA"] = APIResponse.txnId;

                    insertRespLog.InsertResponseLog(req, Convert.ToString(Session["entitycode"]), "Create", response, Convert.ToString(ViewState["aadno"]), "1");

                    int count;
                    if (ViewState["resendM"] == null)
                    {
                        count = 1;
                        ViewState["resendM"] = count;
                    }
                    else
                    {
                        ViewState["resendM"] = Convert.ToInt16(ViewState["resendM"]) + 1;
                    }

                    hdncreateresend.Value = ViewState["resendM"].ToString();
                    if (hdncreateresend.Value == "4")
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + message + "');", true);
                        ViewState["resendM"] = null;
                    }
                    else
                    {
                        if (hdncreateresend.Value == "3")
                        {
                            lblExhauseted2.Text = "Maximum OTP attempts Exhausted";
                        }

                        lblcount2.Text = Convert.ToString(ViewState["resendM"]) + "/3";
                        lblcount2.Visible = true;
                        string values = hdncreateresend.Value;
                        hdnResponsemessage.Value = message; ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "valResendTimer('" + values + "');", true);
                        // ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + message + "');", true);
                    }
                    string aadhar = "M";
                    ViewState["abha"] = aadhar;

                    txtABhAValidtae.Text = string.Empty;
                    txtABhAValidtae1.Text = string.Empty;
                    txtABhAValidtae2.Text = string.Empty;
                    txtABhAValidtae3.Text = string.Empty;

                    ModalPop_ValidateMobile.Visible = true;
                    ModalPop_ValidateMobile.Attributes.Add("class", "modalBackground");
                    ModalPopup_abhaValidate.Visible = false;
                }
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Internal Server Error.. Please try after sometime');", true);
        }
        finally
        {
            insertRespLog = null;
            inertLog = null;
        }
    }

    /// <summary>
    /// ABHA Address based Abha number OTP
    /// </summary>
    /// <param name="abhanumber"></param>
    private void abhaAdressAbbnootp(string abhanumber)
    {
        string Url = string.Empty;
        string body = string.Empty;
        string response = string.Empty;
        string token = string.Empty;
        try
        {
            if (ViewState["accessToken"] == null)
            {
                token = getHeadersWithClientCredentials();
            }
            else
            {
                token = ViewState["accessToken"].ToString();

            }

            Task<string> responseTask = GetApiDataAsync(abhanumber);
            //Task<string> responseTask = GetApiDataAsync(txtAbhaadress.Text.Trim());
            string aadharEncrypt = responseTask.Result;

            //ABHA_OTP txnId = new ABHA_OTP
            //{
            //    scope = new string[] { "abha-address-login", "mobile-verify" },
            //    loginHint = "abha-address",
            //    loginId = aadharEncrypt,
            //    otpSystem = "abdm"              

            //};

            ABHA_OTP txnId = new ABHA_OTP
            {
                scope = new string[] { "abha-login", "mobile-verify" },
                loginHint = "abha-number",
                loginId = aadharEncrypt,
                otpSystem = "abdm"

            };

            Url = ABHA_BaseAddress + "/profile/login/request/otp";
            //Url = ABHA_BaseAddress + "/phr/web/login/abha/request/otp";
            body = JsonConvert.SerializeObject(txnId);
            inertLog = new InsertRequestLog();
            string req = inertLog.InsertReqLog(Convert.ToString(Session["entitycode"]), "CreateAadharOTP", body, Convert.ToString(ViewState["aadno"]), Url);
            response = POstRequestCreationABDM(Url, body, token);
            insertRespLog = new InsertRequestLog();
            ResponseAPI APIResponse = JsonConvert.DeserializeObject<ResponseAPI>(response);
            string message = APIResponse.message;
            string txtId = APIResponse.txnId;

            if (message == null)
            {
                messageCreation = APIResponse.error.message;
            }

            if (messageCreation != null)
            {
                //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + messageCreation + "');", true);
                Response.Write("<script>alert('" + messageCreation + "')</script>");
                ModalPopup_abhaValidate.Visible = true;
                ModalPopup_abhaValidate.Attributes.Add("class", "modalBackground");
            }
            else
            {
                if (message.Equals("You have requested multiple OTPs Or Exceeded maximum number of attempts for OTP match in this transaction. Please try again in 30 minutes."))
                {
                    Response.Write("<script>alert('" + message + "')</script>");
                    ModalPopup_abhaValidate.Visible = true;
                    ModalPopup_abhaValidate.Attributes.Add("class", "modalBackground");
                }
                else if (message.Contains("Too many request attempted in short period of time. This method is blocked for next 30 minutes"))
                {
                    Response.Write("<script>alert('" + message + "')</script>");
                    ModalPopup_abhaValidate.Visible = true;
                    ModalPopup_abhaValidate.Attributes.Add("class", "modalBackground");
                }
                else if (message.Equals("You can request for new OTP after 30 seconds"))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + message + "');", true);
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "StartResendTimer4", "valAbhaAdressResendTimerOTP();", true);

                }
                else
                {

                    ViewState["ANValidaterequestId"] = txtId;

                    insertRespLog.InsertResponseLog(req, Convert.ToString(Session["entitycode"]), "Create", response, Convert.ToString(ViewState["aadno"]), "1");

                    int count;
                    if (ViewState["resendANO"] == null)
                    {
                        count = 1;
                        ViewState["resendANO"] = count;
                    }
                    else
                    {
                        ViewState["resendANO"] = Convert.ToInt16(ViewState["resendANO"]) + 1;
                    }

                    hdncreateresend.Value = ViewState["resendANO"].ToString();
                    if (hdncreateresend.Value == "4")
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + message + "');", true);
                        ViewState["resendANO"] = null;
                    }
                    else
                    {
                        if (hdncreateresend.Value == "3")
                        {
                            lblExhauseted3.Text = "Maximum OTP attempts Exhausted";
                        }

                        lblcount5.Text = Convert.ToString(ViewState["resendANO"]) + "/3";
                        lblcount5.Visible = true;
                        string values = hdncreateresend.Value;
                        hdnResponsemessage.Value = message; ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "valAbhaAdressResendTimer('" + values + "');", true);
                        //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript4", "alert('" + response + "');", true);
                    }
                    ViewState["abha"] = "ANO";

                    txtAbhaadress.Text = string.Empty;

                    ModalPop_ValidateAbhaAddOTP.Visible = true;
                    ModalPop_ValidateAbhaAddOTP.Attributes.Add("class", "modalBackground");
                    ModalPopup_abhaValidate.Visible = false;
                }
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Internal Server Error.. Please try after sometime');", true);
        }
        finally
        {
            insertRespLog = null;
            inertLog = null;
        }
    }

    /// <summary>
    /// ABHA Address based Aadhaar OTP
    /// </summary>
    private void AbhaAdressaadharotp(string abhanumber)
    {
        string Url = string.Empty;
        string body = string.Empty;
        string response = string.Empty;
        string token = string.Empty;
        try
        {
            if (ViewState["accessToken"] == null)
            {
                token = getHeadersWithClientCredentials();
            }
            else
            {
                token = ViewState["accessToken"].ToString();

            }

            // string Aadharno = Convert.ToString(ViewState["withmobile"]);

            Task<string> responseTask = GetApiDataAsync(abhanumber);
            string aadharEncrypt = responseTask.Result;

            ABHA_OTP txnId = new ABHA_OTP
            {
                scope = new string[] { "abha-address-login", "aadhaar-verify" },
                loginHint = "abha-address",
                loginId = aadharEncrypt,
                otpSystem = "aadhaar"
            };

            //Url = ABHA_BaseAddress + "/profile/login/request/otp";
            Url = ABHA_BaseAddress + "/phr/web/login/abha/request/otp";
            body = JsonConvert.SerializeObject(txnId);
            inertLog = new InsertRequestLog();
            string req = inertLog.InsertReqLog(Convert.ToString(Session["entitycode"]), "CreateAadharOTP", body, Convert.ToString(ViewState["aadno"]), Url);
            response = POstRequestCreationABDM(Url, body, token);
            insertRespLog = new InsertRequestLog();
            ResponseAPI APIResponse = JsonConvert.DeserializeObject<ResponseAPI>(response);
            string message = APIResponse.message;

            if (message == null)
            {
                messageCreation = APIResponse.error.message;
            }

            if (messageCreation != null)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + messageCreation + "');", true);
                ModalPopup_abhaValidate.Visible = true;
                ModalPopup_abhaValidate.Attributes.Add("class", "modalBackground");
            }
            else
            {

                if (message.Contains("Too many request attempted in short period of time. This method is blocked for next 30 minutes"))
                {
                    Response.Write("<script>alert('" + message + "')</script>");
                    ModalPopup_abhaValidate.Visible = true;
                    ModalPopup_abhaValidate.Attributes.Add("class", "modalBackground");
                }
                else if (message.Contains("You can request for new OTP after 30 seconds"))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + message + "');", true);
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "StartResendTimer5", "valAbhaAdressResendTimerOTP();", true);
                }
                else
                {
                    ViewState["AAValidaterequestId"] = APIResponse.txnId;

                    insertRespLog.InsertResponseLog(req, Convert.ToString(Session["entitycode"]), "Create", response, Convert.ToString(ViewState["aadno"]), "1");

                    int count;
                    if (ViewState["resendMO"] == null)
                    {
                        count = 1;
                        ViewState["resendMO"] = count;
                    }
                    else
                    {
                        ViewState["resendMO"] = Convert.ToInt16(ViewState["resendMO"]) + 1;
                    }

                    hdncreateresend.Value = ViewState["resendMO"].ToString();
                    if (hdncreateresend.Value == "4")
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + message + "');", true);
                        ViewState["resendMO"] = null;
                    }
                    else
                    {
                        if (hdncreateresend.Value == "3")
                        {
                            //lblExhauseted3.Text = "Maximum OTP attempts Exhausted";
                            //lblExhauseted3.Visible = true;
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "StartOTPExh", "valAbhaAdressResendTimerOTPExhau();", true);
                        }

                        lblcount5.Text = Convert.ToString(ViewState["resendMO"]) + "/3";
                        lblcount5.Visible = true;
                        string values = hdncreateresend.Value;
                        hdnResponsemessage.Value = message; ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "valAbhaAdressResendTimer('" + values + "');", true);
                        // ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + message + "');", true);
                    }
                    string aadhar = "MO";
                    ViewState["abha"] = aadhar;

                    txtAbhaadress.Text = string.Empty;
                    ModalPop_ValidateAbhaAddOTP.Visible = true;
                    ModalPopup_abhaValidate.Visible = false;
                }
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('No ABHA number is linked to ABHA address');", true);
            //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Internal Server Error.. Please try after sometime');", true);
        }
        finally
        {
            insertRespLog = null;
            inertLog = null;
        }
    }

    private void aadharnumberotp()
    {
        string Url = string.Empty;
        string body = string.Empty;
        string response = string.Empty;
        string token = string.Empty;
        try
        {
            if (ViewState["accessToken"] == null)
            {
                token = getHeadersWithClientCredentials();
            }
            else
            {
                token = ViewState["accessToken"].ToString();

            }

            string Aadharno = Convert.ToString(ViewState["AadharNumber"]);

            Task<string> responseTask = GetApiDataAsync(Aadharno);
            string aadharEncrypt = responseTask.Result;

            ABHA_OTP txnId = new ABHA_OTP
            {
                scope = new string[] { "abha-login", "aadhaar-verify" },
                loginHint = "aadhaar",
                loginId = aadharEncrypt,
                otpSystem = "aadhaar"

            };

            Url = ABHA_BaseAddress + "/profile/login/request/otp";
            body = JsonConvert.SerializeObject(txnId, Newtonsoft.Json.Formatting.Indented);
            inertLog = new InsertRequestLog();
            string req = inertLog.InsertReqLog(Convert.ToString(Session["entitycode"]), "CreateAadharOTP", body, Convert.ToString(ViewState["aadno"]), Url);
            response = POstRequestCreationABDM(Url, body, token);
            insertRespLog = new InsertRequestLog();
            AadhaarResponseAPI APIResponse = JsonConvert.DeserializeObject<AadhaarResponseAPI>(response);
            string message = APIResponse.message;
            string logid = APIResponse.loginId;

            if (message == null)
            {
                if (logid == null)
                {
                    messageCreation = APIResponse.error.message;
                }
                else
                {
                    messageCreation = "Aadhaar Number is not valid";
                }
            }

            if (messageCreation != null)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + messageCreation + "');", true);
                ModalPopup_abhaValidate.Visible = true;
                ModalPopup_abhaValidate.Attributes.Add("class", "modalBackground");
            }
            else
            {
                if (message.Contains("You can request for new OTP after 30 seconds"))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + message + "');", true);
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "StartResendTimer1", "valAadharResendTimerOTP();", true);
                }
                else if (message.Contains("Too many request attempted in short period of time. This method is blocked for next 30 minutes"))
                {
                    Response.Write("<script>alert('" + message + "')</script>");
                    ModalPopup_abhaValidate.Visible = true;
                    ModalPopup_abhaValidate.Attributes.Add("class", "modalBackground");
                }

                else
                {
                    ViewState["ValidateaadharrequestId"] = APIResponse.txnId;

                    insertRespLog.InsertResponseLog(req, Convert.ToString(Session["entitycode"]), "Create", response, Convert.ToString(ViewState["aadno"]), "1");

                    int count;
                    if (ViewState["resendAN"] == null)
                    {
                        count = 1;
                        ViewState["resendAN"] = count;
                    }
                    else
                    {
                        ViewState["resendAN"] = Convert.ToInt16(ViewState["resendAN"]) + 1;
                    }

                    hdncreateresend.Value = ViewState["resendAN"].ToString();
                    if (hdncreateresend.Value == "4")
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + message + "');", true);
                        ViewState["resendAN"] = null;
                    }
                    else
                    {
                        if (hdncreateresend.Value == "3")
                        {
                            lblExhauseted4.Text = "Maximum OTP attempts Exhausted";
                        }

                        lblcount4.Text = Convert.ToString(ViewState["resendAN"]) + "/3";
                        lblcount4.Visible = true;
                        string values = hdncreateresend.Value;
                        hdnResponsemessage.Value = message; ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "valAadharResendTimer('" + values + "');", true);
                        // ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + message + "');", true);
                    }
                    //string aadhar = "M";
                    //ViewState["abha"] = aadhar;

                    txtMobileValidate.Text = string.Empty;
                    ModalPop_ValidateAadharOTP.Visible = true;
                    ModalPopup_abhaValidate.Visible = false;
                }
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Internal Server Error.. Please try after sometime');", true);
        }
        finally
        {
            insertRespLog = null;
            inertLog = null;
        }
    }

    private void Mobilenumberotp()
    {
        string Url = string.Empty;
        string body = string.Empty;
        string response = string.Empty;
        string token = string.Empty;
        try
        {
            if (ViewState["accessToken"] == null)
            {
                token = getHeadersWithClientCredentials();
            }
            else
            {
                token = ViewState["accessToken"].ToString();

            }

            string mobilenumber = Convert.ToString(ViewState["mobilenumber"]);

            Task<string> responseTask = GetApiDataAsync(mobilenumber);
            string aadharEncrypt = responseTask.Result;

            ABHA_OTP txnId = new ABHA_OTP
            {
                scope = new string[] { "abha-login", "mobile-verify" },
                loginHint = "mobile",
                loginId = aadharEncrypt,
                otpSystem = "abdm"

            };

            Url = ABHA_BaseAddress + "/profile/login/request/otp";
            body = JsonConvert.SerializeObject(txnId);
            inertLog = new InsertRequestLog();
            string req = inertLog.InsertReqLog(Convert.ToString(Session["entitycode"]), "CreateAadharOTP", body, Convert.ToString(ViewState["aadno"]), Url);
            response = POstRequestCreationABDM(Url, body, token);
            insertRespLog = new InsertRequestLog();
            MobileResponseAPI APIResponse = JsonConvert.DeserializeObject<MobileResponseAPI>(response);
            string message = APIResponse.message;

            if (message == null)
            {
                string loginId = APIResponse.LoginId;
                if (loginId != null)
                {
                    //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + loginId + "');", true);
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please enter valid Mobile Number');", true);
                    ModalPopup_abhaValidate.Visible = true;
                    ModalPopup_abhaValidate.Attributes.Add("class", "modalBackground");
                }
                else
                {
                    messageCreation = APIResponse.error.message;
                }
            }

            if (messageCreation != null)
            {
                //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + messageCreation + "');", true);
                Response.Write("<script>alert('" + messageCreation + "')</script>");
                ModalPopup_abhaValidate.Visible = true;
                ModalPopup_abhaValidate.Attributes.Add("class", "modalBackground");
            }
            else
            {
                if (message.Contains("You can request for new OTP after 30 seconds"))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + message + "');", true);
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "StartResendTimer3", "valResendTimerMobOTP();", true);
                }
                else if (message.Contains("Too many request attempted in short period of time. This method is blocked for next 30 minutes"))
                {
                    Response.Write("<script>alert('" + message + "')</script>");
                    ModalPopup_abhaValidate.Visible = true;
                    ModalPopup_abhaValidate.Attributes.Add("class", "modalBackground");
                }
                else
                {
                    ViewState["ValidateMobrequestId"] = APIResponse.txnId;

                    insertRespLog.InsertResponseLog(req, Convert.ToString(Session["entitycode"]), "Create", response, Convert.ToString(ViewState["aadno"]), "1");

                    int count;
                    if (ViewState["resendMob"] == null)
                    {
                        count = 1;
                        ViewState["resendMob"] = count;
                    }
                    else
                    {
                        ViewState["resendMob"] = Convert.ToInt16(ViewState["resendMob"]) + 1;
                    }

                    hdncreateresend.Value = ViewState["resendMob"].ToString();
                    if (hdncreateresend.Value == "4")
                    {
                        lblExhauseted6.Visible = false;
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + message + "');", true);
                        ViewState["resendMob"] = null;
                    }
                    else
                    {
                        if (hdncreateresend.Value == "3")
                        {
                            lblExhauseted6.Text = "Maximum OTP attempts Exhausted";
                            lblExhauseted6.Visible = true;
                        }

                        lblcount6.Text = Convert.ToString(ViewState["resendMob"]) + "/3";
                        lblcount6.Visible = true;
                        string values = hdncreateresend.Value;
                        hdnResponsemessage.Value = message; ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "valResendTimerMobile('" + values + "');", true);
                        // ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + message + "');", true);
                    }
                    ViewState["Mobile"] = "MOB";

                    txtMobileno.Text = string.Empty;

                    ModalPop_ValidateMobileOTP.Visible = true;
                    ModalPopup_abhaValidate.Visible = false;
                }

            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Internal Server Error.. Please try after sometime');", true);
        }
        finally
        {
            insertRespLog = null;
            inertLog = null;
        }

    }

    //protected void btnABHAOTPOption_Click(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        string healthid = SearchHealthId("", "", txtABhAValidtae.Text.Trim());
    //        if (string.IsNullOrEmpty(healthid))
    //        {
    //            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('ABHA No is not Found....');", true);
    //            ModalPopup_abhaValidate.Visible = true;
    //            ModalPopup_OTPoPTION.Visible = false;
    //        }
    //        else
    //        {
    //            string Url = string.Empty;
    //            string body = string.Empty;
    //            string response = string.Empty;
    //            string token = string.Empty;
    //            if (rbOTPOption.SelectedValue.Equals("AADHAR"))
    //            {
    //                try
    //                {
    //                    if (ViewState["accessToken"] == null)
    //                    {
    //                        token = getHeadersWithClientCredentials();
    //                    }
    //                    else
    //                    {
    //                        token = ViewState["accessToken"].ToString();

    //                    }

    //                    ABHA_ID abha = new ABHA_ID();
    //                    abha.abhaAddress = txtABhAValidtae.Text.Trim();
    //                    Url = ABHA_BaseAddress + "/phr/abha/validate/aadhaar/";
    //                    body = JsonConvert.SerializeObject(abha);
    //                    inertLog = new InsertRequestLog();
    //                    string req = inertLog.InsertReqLog(Convert.ToString(Session["entitycode"]), "Validation", body, Convert.ToString(ViewState["aadno"]), Url);
    //                    response = POstRequestABDM(Url, body, token);
    //                    insertRespLog = new InsertRequestLog();

    //                    APIResponse APIMobileResponse = JsonConvert.DeserializeObject<APIResponse>(response);
    //                    string message = APIMobileResponse.message.Trim();
    //                    ViewState["ValidaterequestId"] = APIMobileResponse.requestId;
    //                    hdnOtpValidate.Value = "1";
    //                    if (message.Equals("OTP Sent"))
    //                    {
    //                        insertRespLog.InsertResponseLog(req, Convert.ToString(Session["entitycode"]), "Validation", response, Convert.ToString(ViewState["aadno"]), "1");
    //                        hdnResponsemessage.Value = message + " to your  Mobile No";
    //                        ModalPop_ValidateMobile.Visible = true;
    //                        ModalPopup_OTPoPTION.Visible = false;
    //                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "valResendTimer();", true);

    //                    }
    //                    else
    //                    {
    //                        insertRespLog.InsertResponseLog(req, Convert.ToString(Session["entitycode"]), "Validation", response, Convert.ToString(ViewState["aadno"]), "0");
    //                        hdnResponsemessage.Value = message + " to your  Mobile No";
    //                        ModalPopup_OTPoPTION.Visible = true;
    //                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "valResendTimer();", true);
    //                    }
    //                }
    //                catch (Exception ex)
    //                {
    //                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Internal Server Error.. Please try after sometime');", true);
    //                }
    //            }
    //            else if (rbOTPOption.SelectedValue.Equals("ABHA"))
    //            {
    //                ABHA_ID abha = new ABHA_ID();
    //                try
    //                {
    //                    if (ViewState["accessToken"] == null)
    //                    {
    //                        token = getHeadersWithClientCredentials();
    //                    }
    //                    else
    //                    {
    //                        token = ViewState["accessToken"].ToString();

    //                    }


    //                    abha.abhaAddress = txtABhAValidtae.Text.Trim();
    //                    Url = ABHA_BaseAddress + "/phr/abha/validate/mobile";
    //                    body = JsonConvert.SerializeObject(abha);
    //                    inertLog = new InsertRequestLog();
    //                    string req = inertLog.InsertReqLog(Convert.ToString(Session["entitycode"]), "Validation", body, Convert.ToString(ViewState["aadno"]), Url);
    //                    response = POstRequestABDM(Url, body, token);
    //                    insertRespLog = new InsertRequestLog();
    //                    APIResponse APIMobileResponse = JsonConvert.DeserializeObject<APIResponse>(response);
    //                    string message = APIMobileResponse.message;
    //                    ViewState["ValidaterequestId"] = APIMobileResponse.requestId;
    //                    hdnOtpValidate.Value = "1";
    //                    if (message.Equals("OTP Sent"))
    //                    {
    //                        insertRespLog.InsertResponseLog(req, Convert.ToString(Session["entitycode"]), "Validation", response, Convert.ToString(ViewState["aadno"]), "1");
    //                        hdnResponsemessage.Value = message + " to your  Mobile No";
    //                        ModalPop_ValidateMobile.Visible = true;
    //                        ModalPopup_OTPoPTION.Visible = false;
    //                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "valResendTimer();", true);
    //                    }
    //                    else
    //                    {
    //                        insertRespLog.InsertResponseLog(req, Convert.ToString(Session["entitycode"]), "Validation", response, Convert.ToString(ViewState["aadno"]), "0");
    //                        hdnResponsemessage.Value = message + " to your  Mobile No";
    //                        ModalPopup_OTPoPTION.Visible = true;
    //                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "valResendTimer();", true);
    //                    }
    //                }
    //                catch (Exception ex)
    //                {
    //                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Internal Server Error.. Please try after sometime');", true);
    //                }
    //                finally
    //                {
    //                    abha = null;
    //                }
    //            }
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Internal Server Error.. Please try after sometime');", true);
    //        return;
    //    }
    //}

    private string SearchHealthNumber(string abhaadress)
    {
        string healthaddress = string.Empty;
        string healthidNumber = string.Empty;
        ABHA_ID abhaid = new ABHA_ID();
        try
        {
            string Url = string.Empty;
            string body = string.Empty;
            string response = string.Empty;
            string token = string.Empty;
            string status = string.Empty;
            string message = string.Empty;
            string name = string.Empty;
            if (string.IsNullOrEmpty(accesstoken))
            {
                token = getHeadersWithClientCredentials();
            }
            else
            {
                token = accesstoken;

            }
            ViewState["accessToken"] = token;
            ///AADHAR VERIFY
            ///

            abhaid.abhaAddress = abhaadress.Trim();

            Url = ABHA_BaseAddress + "/phr/web/login/abha/search";
            body = JsonConvert.SerializeObject(abhaid);
            response = POstRequestCreationABDM(Url, body, token);
            ABHAVerifyResponse APIResponse = JsonConvert.DeserializeObject<ABHAVerifyResponse>(response);
            if (APIResponse.message != null)
            {
                messageCreation = APIResponse.message;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + messageCreation + "');", true);
            }
            else
            {
                //healthId = APIResponse.healthId;
                healthidNumber = APIResponse.healthIdNumber;
                healthaddress = APIResponse.abhaAddress;
                status = APIResponse.status;
                ViewState["abhaId"] = healthidNumber;
                ViewState["abhaadress"] = healthaddress;
            }

        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Internal Server Error');", true);
        }
        finally
        {
            abhaid = null;
        }
        return healthidNumber;
    }

    protected void BtnCreateABHA_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(txtAadharCardNo.Value))
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter Aadhaar Number');", true);
            return;
        }
        if (txtAadharCardNo.Value.Length < 12)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter 12 digit  Aadhaar Number');", true);
            return;
        }
        clearABDMField();
        ModalPopup_createoption.Visible = true;
        ModalPopup_abhaValidate.Visible = false;
        ModalPopup_createoption.Attributes.Add("class", "modalBackground");
        ViewState["aadno"] = txtAadharCardNo.Value.Trim();
    }

    public void filldemographicDitrict(string StateCode)
    {
        objPreauthDraftBAL = new PreauthDraftBAL();
        DataTable dt = new DataTable();
        try
        {
            dt = objPreauthDraftBAL.GetDemographicDistrict(StateCode);

            ddlcreateDemoDist.DataSource = dt;
            ddlcreateDemoDist.DataValueField = "district_code";
            ddlcreateDemoDist.DataTextField = "district_name";
            ddlcreateDemoDist.DataBind();
            ddlcreateDemoDist.Items.Insert(0, "Select District");
        }
        catch (Exception ex)
        {
            string message = "Internal Server Error";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + message + "');", true);
        }
        finally
        {
            objPreauthDraftBAL = null;
        }
    }

    protected void btncreateDemographic_Click(object sender, EventArgs e)
    {
        string Url = string.Empty;
        string body = string.Empty;
        string response = string.Empty;
        string token = string.Empty;
        string healthid = string.Empty;
        string abhaaddress = string.Empty;
        string Eaddress = string.Empty;
        string mobile = string.Empty;
        string message = string.Empty;
        string EAadhaar = string.Empty;

        // DemographicCreate valid = new DemographicCreate();
        try
        {
            if (ViewState["accessToken"] == null)
            {
                token = getADBMHeadersWithClientCredentials();
            }
            else
            {
                token = ViewState["accessToken"].ToString();
            }

            Task<string> responseTask = GetApiDataAsync(txtDemoCreateAadhar.Text.Trim());
            string aadharEncrypt = responseTask.Result;

            MyData data = new MyData
            {
                authData = new AuthData
                {
                    authMethods = new string[] { "demo_auth" },
                    demo_auth = new DemoAuth
                    {
                        aadhaarNumber = aadharEncrypt,
                        districtCode = ddlcreateDemoDist.SelectedValue,
                        stateCode = ddlcreateDemoState.SelectedValue,
                        dateOfBirth = txtCreateDemoDOB.Value.Trim(),
                        gender = ddlCraeteDEmoGender.SelectedValue.Trim(),
                        name = txtcreateDemoName.Text.Trim(),
                        mobile = txtcreateDemoMobile.Text.Trim(),
                        address = txtCreateDemoAddress.Text.Trim(),
                        pinCode = txtCreateDemoPIN.Text.Trim()
                    }
                },
                consent = new Consent
                {
                    code = "abha-enrollment",
                    version = "1.4"
                }
            };

            Url = ABHA_Demographic_Creation;
            body = JsonConvert.SerializeObject(data);
            inertLog = new InsertRequestLog();
            string req = inertLog.InsertReqLog(Convert.ToString(Session["entitycode"]), "Create", body, Convert.ToString(ViewState["aadno"]), Url);
            response = POstRequestABHACreationABDM(Url, body, token);
            insertRespLog = new InsertRequestLog();
            APIResponseDemo APIDemograpicResponse = JsonConvert.DeserializeObject<APIResponseDemo>(response);
            if (APIDemograpicResponse.error != null)
            {
                message = HttpUtility.JavaScriptStringEncode(APIDemograpicResponse.error.message);// APIDemograpicResponse.error.message;
                messageCreation = APIDemograpicResponse.error.message;
                Eaddress = HttpUtility.JavaScriptStringEncode(APIDemograpicResponse.error.address);
                EAadhaar = HttpUtility.JavaScriptStringEncode(APIDemograpicResponse.error.Aadhaar);
            }

            string status = APIDemograpicResponse.Status;

            // ViewState["requestid"] = APIDemograpicResponse.requestId;
            hdnOtpValidate.Value = "1";
            if (message == null || message == "")
            {
                if (status.Equals("ACTIVE"))
                {
                    insertRespLog.InsertResponseLog(req, Convert.ToString(Session["entitycode"]), "Create", response, Convert.ToString(ViewState["aadno"]), "1");

                    abhaaddress = APIDemograpicResponse.HealthId;
                    ViewState["abhaaddress"] = abhaaddress;
                    healthid = APIDemograpicResponse.HealthIdNumber;
                    ViewState["abhaNo"] = healthid;
                    //address = APIDemograpicResponse.address;
                    mobile = APIDemograpicResponse.Mobile;
                    ViewState["abhaVerifiedName"] = APIDemograpicResponse.Name;
                    string abhaaddress1 = abhaaddress.Substring(0, 14);
                    if (abhaaddress1.Equals(healthid.Replace("-", "")))
                    {
                        //ModalPopup_CreateStep5.Visible = true;
                        ModalPopup_demographicCreate.Visible = false;
                        ViewState["Demographic"] = "Y";
                        ModalPopup_demographicCreate.Visible = false;
                        txtcreateDemoName.Text = string.Empty;
                        txtCreateDemoDOB.Value = string.Empty;
                        txtCreateDemoAddress.Text = string.Empty;
                        txtCreateDemoPIN.Text = string.Empty;
                        txtcreateDemoMobile.Text = string.Empty;
                        txtdemopatient.Value = string.Empty;
                        ddlcreateDemoDist.SelectedIndex = 0;
                        txtabhaAddress.Value = abhaaddress;
                        txtABHAID.Value = healthid;
                        // objPreauthDraftBAL.UpdateABHA_Details(healthid, abhaaddress, Convert.ToString(ViewState["aadno"]));
                        // ModalPopup_AbhaCardDemoDOwnload.Visible = true;
                        //txthealthID.Text = abhaaddress;
                        //txtHealthIdNumber.Text = healthid;
                        //txtdemoname.Text = Convert.ToString(ViewState["abhaVerifiedName"]);
                        //txtmobile.Text = mobile;
                        string xtokens = APIDemograpicResponse.Token;
                        ViewState["demo-xToken"] = xtokens;
                        demograhicgenerateabhaCard();
                        demoGetProfile();
                        //generateabhaCard();



                    }
                    else
                    {
                        ModalPopup_demographicCreate.Visible = false;
                        ViewState["Demographic"] = "Y";
                        ModalPopup_demographicCreate.Visible = false;
                        txtcreateDemoName.Text = string.Empty;
                        txtCreateDemoDOB.Value = string.Empty;
                        txtCreateDemoAddress.Text = string.Empty;
                        txtCreateDemoPIN.Text = string.Empty;
                        txtcreateDemoMobile.Text = string.Empty;
                        txtdemopatient.Value = string.Empty;
                        ddlcreateDemoDist.SelectedIndex = 0;
                        txtabhaAddress.Value = abhaaddress;
                        txtABHAID.Value = healthid;
                        // objPreauthDraftBAL.UpdateABHA_Details(healthid, abhaaddress, Convert.ToString(ViewState["aadno"]));
                        // ModalPopup_AbhaCardDemoDOwnload.Visible = true;
                        //txthealthID.Text = abhaaddress;
                        //txtHealthIdNumber.Text = healthid;
                        //txtdemoname.Text = Convert.ToString(ViewState["abhaVerifiedName"]);
                        //txtmobile.Text = mobile;
                        string xtokens = APIDemograpicResponse.Token;
                        ViewState["demo-xToken"] = xtokens;
                        demograhicgenerateabhaCard();
                        demoGetProfile();
                        //generateabhaCard();



                        //message = "ABHA Has been already Created for this Aadhaar No.Your ABHA Address is :" + abhaaddress + " and ABHA number is : " + healthid;
                        //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + message + "');", true);                       
                        //txtabhaAddress.Value = abhaaddress;
                        //txtABHAID.Value = healthid;                      
                        //generateabhaCard();
                        //ModalPopup_demographicCreate.Visible = false;
                        //txtcreateDemoName.Text = string.Empty;
                        //txtCreateDemoDOB.Value = string.Empty;
                        //txtCreateDemoAddress.Text = string.Empty;
                        //txtCreateDemoPIN.Text = string.Empty;
                        //txtcreateDemoMobile.Text = string.Empty;
                        //ddlcreateDemoDist.SelectedIndex = 0;
                    }

                }
            }
            else
            {
                if (message != null)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "sample", "alert('" + message + "');", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "sample", "alert('" + Eaddress + "''" + EAadhaar + "');", true);
                }
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Invalid Aadhaar Number');", true);
            //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Internal Server Error..' );", true);
        }
        finally
        {
            // valid = null;
        }
    }

    //create abha
    // aadhar  STEP 1
    protected void btncreateoption_Click(object sender, EventArgs e)
    {
        clearABDMField();
        //if (string.IsNullOrEmpty(txtAadharCardNo.Value))
        if (string.IsNullOrEmpty(Convert.ToString(ViewState["aadno"])))
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter Aadhar Number');", true);
            return;
        }
        try
        {
            if (rblCreateOption.SelectedValue == "A")
            {
                ModalPopup_CreateNew.Visible = true;
                ModalPopup_abhaValidate.Visible = false;
                ModalPopup_createoption.Visible = false;
                ModalPopup_demographicCreate.Visible = false;
                //ModalPopup_CreateNew.Show();
                //txtAdhar_ABDM.Text = txtAadharCardNo.Value;
                txtAdhar_ABDM.Text = Convert.ToString(ViewState["aadno"]);
                //txtconsentBenefiary.Value = "";// txtPatientName.Value;
                //txtconsentBenefiary.Disabled = true;
                txtconsentheathworker.Value = Convert.ToString(Session["username"]);
                txtconsentheathworker.Disabled = true;
                ModalPopup_CreateNew.Attributes.Add("class", "modalBackground");
            }
            else
            {
                txtCreateDemoPIN.Attributes.Add("OnKeyPress", "javascript:return allownumbers(event);");
                //ModalPopup_demographicCreate.Show();

                txthospUser.Value = Convert.ToString(Session["username"]);
                txthospUser.Disabled = true;

                ModalPopup_demographicCreate.Visible = true;
                ModalPopup_CreateNew.Visible = false;
                ModalPopup_abhaValidate.Visible = false;
                ModalPopup_createoption.Visible = false;

                filldemographicDitrict(ddlcreateDemoDist.SelectedValue);

                txtDemoCreateAadhar.Text = Convert.ToString(ViewState["aadno"]);// txtAadharCardNo.Value;

                objPreauthDraftBAL = new PreauthDraftBAL();
                DataTable dt = new DataTable();

                dt = objPreauthDraftBAL.GetDemographicDetails(Convert.ToString(ViewState["aadno"]));// (Convert.ToString(ViewState["aadno"]));

                if (dt.Rows.Count > 0)
                {
                    //string dob = string.Empty;

                    //if (!string.IsNullOrEmpty(txtCreateDemoDOB.Value))
                    //{
                    //    dob = txtCreateDemoDOB.Value.Replace(@"/", "-");
                    //}
                    //txtCreateDemoDOB.Value = dob;
                    //txtCreateDemoDOB.Enabled = false;
                    string gender = Convert.ToString(dt.Rows[0]["GENDER"]);
                    if (Convert.ToString(dt.Rows[0]["GENDER"]) == "MALE")
                    { gender = "M"; }
                    else
                    { gender = "F"; }
                    txtcreateDemoName.Text = Convert.ToString(dt.Rows[0]["MEMBERNAME"]);
                    // txtcreateDemoName.Enabled = false;
                    ddlCraeteDEmoGender.SelectedValue = gender;
                    //txtdemopatient.Value = Convert.ToString(dt.Rows[0]["MEMBERNAME"]);
                    txtCreateDemoPIN.Text = Convert.ToString(dt.Rows[0]["PINCODE"]);
                    txtCreateDemoAddress.Text = Convert.ToString(dt.Rows[0]["ADDRESS1_V"]);
                }
            }

        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Internal Server Error');", true);
        }

    }

    protected void btncreateStep1_Click(object sender, EventArgs e)
    {
        if (chkconsent.Checked == false)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Check the consent');", true);
            ModalPopup_CreateNew.Visible = true;
            ModalPopup_CreateNew.Attributes.Add("class", "modalBackground");
        }
        else
        {
            createOTP();
            ViewState["aadharNo"] = txtAdhar_ABDM.Text.Trim();
            //ViewState["Demographic"] = "N";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "ResendTimer();", true);
            txtconsentBenefiary.Value = string.Empty;
        }
    }

    private void createOTP()
    {
        string Url = string.Empty;
        string body = string.Empty;
        string response = string.Empty;
        string token = getHeadersWithClientCredentials();
        ViewState["accessToken"] = token;
        hdnOtp.Value = "1";
        Aadhar aadharNo = new Aadhar();
        ///AADHAR VERIFY
        try
        {
            Task<string> responseTask = GetApiDataAsync(txtAdhar_ABDM.Text.Trim());
            string aadharEncrypt = responseTask.Result;
            //AadhaarScope Aadhaarlogindetails = new AadhaarScope();

            txnId_OTP txnId = new txnId_OTP
            {
                txnId = "",
                scope = new string[] { "abha-enrol" },

                loginHint = "aadhaar",
                loginId = aadharEncrypt,
                otpSystem = "aadhaar"
            };

            ViewState["aadharNo"] = txtAdhar_ABDM.Text.Trim();

            aadharNo.aadhaar = txtAdhar_ABDM.Text.Trim();
            Url = ABHA_BaseAddress + "/enrollment/request/otp";
            body = JsonConvert.SerializeObject(txnId);
            inertLog = new InsertRequestLog();
            string req = inertLog.InsertReqLog(Convert.ToString(Session["entitycode"]), "CreateAadharOTP", body, Convert.ToString(ViewState["aadno"]), Url);
            response = POstRequestCreationABDM(Url, body, token);
            insertRespLog = new InsertRequestLog();
            ResponseAPI APIResponse = JsonConvert.DeserializeObject<ResponseAPI>(response);
            string message = APIResponse.message;
            ViewState["requestid"] = APIResponse.txnId;

            if (message == null)
            {
                messageCreation = APIResponse.error.message;
            }

            if (messageCreation == null)
            {
                if (message.Contains("OTP sent"))
                {
                    insertRespLog.InsertResponseLog(req, Convert.ToString(Session["entitycode"]), "Create", response, Convert.ToString(ViewState["aadno"]), "1");

                    int count;
                    if (ViewState["resend"] == null)
                    {
                        count = 1;
                        ViewState["resend"] = count;
                    }
                    else
                    {
                        ViewState["resend"] = Convert.ToInt16(ViewState["resend"]) + 1;
                    }

                    hdncreateresend.Value = ViewState["resend"].ToString();
                    if (hdncreateresend.Value == "4")
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + message + "');", true);
                        ViewState["resend"] = null;
                    }
                    else
                    {
                        if (hdncreateresend.Value == "3")
                        {
                            lblExhauseted.Text = "Maximum OTP attempts Exhausted";
                        }
                        lblcount.Text = Convert.ToString(ViewState["resend"]) + "/3";
                        lblcount.Visible = true;
                        hdnResponsemessage.Value = message;
                        string values = hdncreateresend.Value;
                        //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "ResendTimer();", true);
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "ResendTimer('" + values + "');", true);
                    }
                    ModalPopup_CreateStep2.Visible = true;
                    ModalPopup_CreateNew.Visible = false;
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + message + "');", true);
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myResendTimer", "ResendTimerOTP();", true);
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + messageCreation + "');", true);
            }
        }
        catch (Exception ex)
        {
            //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Internal Server Error.. Please try after sometime');", true);
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Invalid Aadhaar Number');", true);
            return;
        }
        finally
        {
            aadharNo = null;
        }
    }



    //STEP 2 
    protected void btnAadharAbdmSubmit_Click(object sender, EventArgs e)
    {
        //if (string.IsNullOrEmpty(txtAdhar_ABDM_otp.Text))
        //{
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please enter OTP');", true);
        //    ModalPopup_CreateStep2.Visible = true;
        //}
        //else if (string.IsNullOrEmpty(txtMobileno_otp.Text))
        //{
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please enter Mobile Number');", true);
        //    ModalPopup_CreateStep2.Visible = true;
        //}

        //ViewState["resend"] = null;
        string Url = string.Empty;
        string body = string.Empty;
        string response = string.Empty;
        string token = string.Empty;
        string message = string.Empty;
        VerifyOTP verifyOTP = new VerifyOTP();
        try
        {
            if (ViewState["accessToken"] != null)
            {
                token = ViewState["accessToken"].ToString();
            }
            else
            {
                token = getHeadersWithClientCredentials();
            }


            Task<string> responseTask = GetApiDataAsync(txtAdhar_ABDM_otp.Text.Trim());
            string aadharEncrypt = responseTask.Result;

            DateTime now = DateTime.Now;
            string cureenttimestamp = now.ToString("yyyy-MM-dd HH:mm:ss");

            AadharOTPData data = new AadharOTPData
            {
                authData = new AuthDataOTP
                {
                    authMethods = new string[] { "otp" },
                    otp = new otp1
                    {
                        timeStamp = cureenttimestamp,
                        txnId = ViewState["requestid"].ToString(),
                        otpValue = aadharEncrypt,
                        mobile = txtMobileno_otp.Text.Trim()
                    }
                },
                consent = new Consent
                {
                    code = "abha-enrollment",
                    version = "1.4"
                }
            };

            /// step 2                           
            Url = ABHA_BaseAddress + "/enrollment/enrol/byAadhaar";
            body = JsonConvert.SerializeObject(data);
            inertLog = new InsertRequestLog();
            string req = inertLog.InsertReqLog(Convert.ToString(Session["entitycode"]), "Create", body, Convert.ToString(ViewState["aadno"]), Url);
            response = POstRequestCreationABDM(Url, body, token);
            insertRespLog = new InsertRequestLog();
            ResponseOTP APIResponse = JsonConvert.DeserializeObject<ResponseOTP>(response);
            message = APIResponse.message;

            string healthid = string.Empty;
            string mobile_verified = string.Empty;
            string mobileno = APIResponse.mobile;
            string otpValue = APIResponse.otpValue;

            string commmobileno = txtMobileno_otp.Text.Trim();
            ViewState["mobileno"] = commmobileno;


            if (mobileno != null)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + mobileno + "');", true);
                //hdncreateresend.Value = "100";
                //ScriptManager.RegisterStartupScript(this, this.GetType(), "StartResendTimer", "ResendTimer();", true);

                int resendotpvalue = Convert.ToInt16(ViewState["resend"]);
                if (resendotpvalue < 3)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "StartResendTimer", "ResendTimerOTP();", true);
                }
            }
            else if (otpValue != null)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + otpValue + "');", true);

                int resendotpvalue = Convert.ToInt16(ViewState["resend"]);
                if (resendotpvalue < 3)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "StartResendTimer", "ResendTimerOTP();", true);
                }
            }

            else if (message == null)
            {
                messageCreation = APIResponse.error.message;
                if (messageCreation.Equals("UIDAI Error code : 400 : Invalid Aadhaar OTP value."))
                {
                    int resendotpvalue = Convert.ToInt16(ViewState["resend"]);
                    if (resendotpvalue < 3)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + messageCreation + "');", true);
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "StartResendTimer", "ResendTimerOTP();", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + messageCreation + "');", true);
                    }
                }
                else if (messageCreation.Equals("UIDAI Error code : 400 : OTP validation failed"))
                {
                    int resendotpvalue = Convert.ToInt16(ViewState["resend"]);
                    if (resendotpvalue < 3)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + messageCreation + "');", true);
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "StartResendTimer", "ResendTimerOTP();", true);
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + messageCreation + "');", true);
                }
            }

            if (messageCreation == null)
            {
                if (message == "Account created successfully")
                {
                    string mobile = APIResponse.ABHAProfile.mobile;
                    string inputmobileno = txtMobileno_otp.Text.Trim();
                    string txtid = APIResponse.txnId;
                    ViewState["requestid"] = txtid;
                    string xtoken = APIResponse.tokens.token;
                    ViewState["x-Token"] = xtoken;

                    if (mobile == null || mobile != inputmobileno) //APIResponse.isNew == false ||
                    {
                        insertRespLog.InsertResponseLog(req, Convert.ToString(Session["entitycode"]), "Create", response, Convert.ToString(ViewState["aadno"]), "0");
                        // ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('ABHA Account has been Sucessfully Created');", true);
                        //ModalPopup_createStep3.Visible = true;
                        ModalPopup_CreateStep2.Visible = false;
                        txtAdhar_ABDM_otp.Text = string.Empty;
                        txtMobileno_otp.Text = string.Empty;
                        ViewState["resend"] = null;
                        ModalPopup_CreateStep4.Visible = true;
                        Step3APICall();
                    }
                    else
                    {
                        ModalPopup_CreateStep5.Visible = true;
                        ModalPopup_CreateStep2.Visible = false;
                        txtAdhar_ABDM_otp.Text = string.Empty;
                        txtMobileno_otp.Text = string.Empty;

                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('ABHA Account has been Sucessfully Created');", true);

                        inertLog = new InsertRequestLog(); ;
                        string sugreqest = inertLog.InsertReqLog(Convert.ToString(Session["entitycode"]), "Suggestion", body, Convert.ToString(ViewState["aadno"]), Url);
                        string Transaction_id = ViewState["requestid"].ToString();
                        Url = ABHA_BaseAddress + "/enrollment/enrol/suggestion";
                        response = POstRequestABDMSugesstionAPI(Url, Transaction_id, token);
                        SuggestionResponse APIResponse_Sugg = JsonConvert.DeserializeObject<SuggestionResponse>(response);
                        //message = APIResponse_Sugg.TxnId;
                        List<string> abhaadress = APIResponse_Sugg.AbhaAddressList;
                        lblSug.Text = string.Join(", ", abhaadress);
                        ViewState["resend"] = null;
                    }

                }
                else
                {
                    string mobile = APIResponse.ABHAProfile.mobile;
                    string inputmobileno = txtMobileno_otp.Text.Trim();
                    string txtid = APIResponse.txnId;
                    ViewState["requestid"] = txtid;
                    string xtoken = APIResponse.tokens.token;
                    ViewState["x-Token"] = xtoken;

                    if (mobile == null || mobile != inputmobileno) //APIResponse.isNew == false ||
                    {
                        insertRespLog.InsertResponseLog(req, Convert.ToString(Session["entitycode"]), "Create", response, Convert.ToString(ViewState["aadno"]), "0");
                        //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + message + "');", true);
                        //ModalPopup_createStep3.Visible = true;                        
                        ModalPopup_CreateStep2.Visible = false;
                        txtAdhar_ABDM_otp.Text = string.Empty;
                        txtMobileno_otp.Text = string.Empty;
                        string alreadyabha = "alreadyabha";
                        ViewState["alreadyabha"] = alreadyabha;

                        string txtid1 = APIResponse.txnId;
                        ViewState["requestid"] = txtid1;
                        string xtoken1 = APIResponse.tokens.token;
                        ViewState["x-Token"] = xtoken1;
                        string abhaaddress = getProfile(token, xtoken, healthid);
                        txtabhaAddress.Value = abhaaddress;
                        txtABHAID.Value = APIResponse.ABHAProfile.ABHANumber;
                        ViewState["resend"] = null;

                        ModalPopup_CreateStep4.Visible = true;
                        Step3APICall();
                    }
                    else
                    {
                        string mobile1 = APIResponse.ABHAProfile.mobile;
                        string inputmobileno1 = txtMobileno_otp.Text.Trim();
                        string txtid1 = APIResponse.txnId;
                        ViewState["requestid"] = txtid1;
                        string xtoken1 = APIResponse.tokens.token;
                        ViewState["x-Token"] = xtoken1;

                        healthid = APIResponse.ABHAProfile.ABHANumber;
                        insertRespLog.InsertResponseLog(req, Convert.ToString(Session["entitycode"]), "Create", response, Convert.ToString(ViewState["aadno"]), "1");
                        string abhaaddress = getProfile(token, xtoken, healthid);

                        message = "ABHA Has been already Created for this Aadhaar No.Your ABHA Address is :" + abhaaddress + " and ABHA number is : " + healthid;
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + message + "');", true);
                        txtabhaAddress.Value = abhaaddress;
                        txtABHAID.Value = healthid;
                        generateabhaCard();
                        GetProfile();
                        ModalPopup_CreateStep2.Visible = false;
                        txtAdhar_ABDM_otp.Text = string.Empty;
                        txtMobileno_otp.Text = string.Empty;
                        ViewState["resend"] = null;
                    }
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + messageCreation + "');", true);
                txtMobileno_otp.Text = string.Empty;
                txtAdhar_ABDM_otp.Text = string.Empty;
            }
        }

        catch (Exception ex)
        {
            message = "Internal Server Error";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + message + "');", true);
            txtMobileno_otp.Text = string.Empty;
            txtAdhar_ABDM_otp.Text = string.Empty;
        }
        finally
        {
            verifyOTP = null;
            txtMobileno_otp.Text = string.Empty;
            txtAdhar_ABDM_otp.Text = string.Empty;
        }
    }


    protected void btnABHACardGenerate_Click(object sender, EventArgs e)
    {
        try
        {
            string filePath = ABHAPath + txtABHAID.Value + ".png";
            if (System.IO.File.Exists(filePath))
            {
                Response.ContentType = "image/png";
                Response.AddHeader("Content-Disposition", "attachment; filename=" + filePath);
                Response.TransmitFile(filePath);
                Response.Flush();
                System.IO.File.Delete(filePath);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('File not found');", true);
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Internal Server Error');", true);
        }
    }

    private string getProfile(string accesstoken, string requestId, string healthIdnumber)
    {
        string healthId = string.Empty;
        string healthidNumber = string.Empty;
        ABHA_ID abhaid = new ABHA_ID();
        try
        {
            string Url = string.Empty;
            string body = string.Empty;
            string response = string.Empty;
            string token = string.Empty;
            string status = string.Empty;
            string message = string.Empty;
            string name = string.Empty;
            string xtoken = string.Empty;
            if (string.IsNullOrEmpty(accesstoken))
            {
                token = getHeadersWithClientCredentials();
            }
            else
            {
                token = accesstoken;

            }
            ViewState["accessToken"] = token;
            xtoken = requestId;
            ///AADHAR VERIFY
            ///

            abhaid.abhaAddress = txtABHAID.Value.Trim();
            if (txtABHAID.Value == "")
            {
                abhaid.abhaAddress = healthIdnumber;
            }

            Url = ABHA_BaseAddress + "/profile/account";
            body = "";
            inertLog = new InsertRequestLog();
            string req = inertLog.InsertReqLog(Convert.ToString(Session["entitycode"]), "GetProfile", body, Convert.ToString(ViewState["aadno"]), Url);
            response = POstRequestABDMGetProfileAPI(Url, xtoken, token);
            insertRespLog = new InsertRequestLog();
            APIResponseGetProfile APIResponse = JsonConvert.DeserializeObject<APIResponseGetProfile>(response);

            string messageverfication = APIResponse.ABHANumber;

            if (messageverfication == null)
            {
                insertRespLog.InsertResponseLog(req, Convert.ToString(Session["entitycode"]), "GetProfile", response, Convert.ToString(ViewState["aadno"]), "0");
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + message + "');", true);
            }
            else
            {
                insertRespLog.InsertResponseLog(req, Convert.ToString(Session["entitycode"]), "GetProfile", response, Convert.ToString(ViewState["aadno"]), "0");

                healthId = APIResponse.PreferredAbhaAddress;
                healthidNumber = APIResponse.ABHANumber;
                status = APIResponse.Status;
                name = APIResponse.Name;
                txtABHAID.Value = healthidNumber;
                ViewState["abhaVerifiedName"] = name;
                // txtabhaVerifiedName.Value = name;                
                //txtMobileNo.Value = APIResponse.mobile;
                //txtAddress.Value = APIResponse.address;
                //txtDateOfBirth.Disabled = true;
                //txtPatientName.Disabled = true;
                //txtMobileNo.Disabled = true;
                //txtAddress.Disabled = true;
                //DDlage.Enabled = false;
                //ddlGender.Enabled = false;
                //txtage.Disabled = true;
                //txtAddress.Value = APIResponse.address;
                //txtAddress.Disabled = true;
                //}
            }

        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Internal Server Error');", true);
        }
        finally
        {
            abhaid = null;
        }
        return healthId;
    }

    protected void btnCreateStep3_Click(object sender, EventArgs e)
    {
        string mobileno = txtAdharLinkedMobile.Text.Trim();
        ViewState["mobileno"] = mobileno;
        Step3APICall();

        //string com_mob = txtAdharLinkedMobile.Text.Trim();
        //int mobile = com_mob.Length;

        //if (string.IsNullOrEmpty(txtAdharLinkedMobile.Text))
        //{
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please enter  Mobile No you want to link ABHA Address');", true);
        //    ModalPopup_createStep3.Visible = true;
        //}
        //else if (mobile < 10)
        //{
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please enter 10 digits Mobile No');", true);
        //    ModalPopup_createStep3.Visible = true;
        //}
        //else
        //{                       
        //    string mobileno = txtAdharLinkedMobile.Text.Trim();
        //    ViewState["mobileno"] = mobileno;
        //    Step3APICall();
        //}
    }

    private void Step3APICall()
    {//step 3 

        string mobile_verified = string.Empty;
        string token = string.Empty;
        string message = string.Empty;
        MobileCheck mobileCheck = new MobileCheck();
        try
        {
            if (ViewState["accessToken"] != null)
            {
                token = ViewState["accessToken"].ToString();
            }
            else
            {
                token = getHeadersWithClientCredentials();
            }

            string Linkedmobileno = Convert.ToString(ViewState["mobileno"]);

            Task<string> responseTask = GetApiDataAsync(Linkedmobileno);

            string aadharEncrypt = responseTask.Result;

            txnId_OTP txnId = new txnId_OTP
            {
                txnId = Convert.ToString(ViewState["requestid"]),
                scope = new string[] { "abha-enrol", "mobile-verify" },


                loginHint = "mobile",
                loginId = aadharEncrypt,
                otpSystem = "abdm"

            };

            mobileCheck.mobile = txtAdharLinkedMobile.Text.Trim();
            mobileCheck.requestId = ViewState["requestid"].ToString();
            Url = ABHA_BaseAddress + "/enrollment/request/otp";
            body = JsonConvert.SerializeObject(txnId);
            inertLog = new InsertRequestLog();
            string req = inertLog.InsertReqLog(Convert.ToString(Session["entitycode"]), "Create", body, Convert.ToString(ViewState["aadno"]), Url);
            response = POstRequestABDM_MobileOTPVerification(Url, body, token);
            insertRespLog = new InsertRequestLog();
            CommunicationMobileReposne MObileResponse = JsonConvert.DeserializeObject<CommunicationMobileReposne>(response);
            string IsAadharLinkedMobile = MObileResponse.message;
            mobile_verified = IsAadharLinkedMobile;

            string otpValue = MObileResponse.loginId;

            if (otpValue != null)
            {
                messageCreation = MObileResponse.loginId;
            }
            else if (IsAadharLinkedMobile == null)
            {
                messageCreation = MObileResponse.error.message;
            }

            if (messageCreation == null)
            {
                // step 4              
                if (IsAadharLinkedMobile != null)
                {
                    if (IsAadharLinkedMobile.Contains("You can request for new OTP after 30 seconds"))
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + IsAadharLinkedMobile + "');", true);
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "StartResendTimerDirect", "ResendTimer2OTP();", true);
                    }
                    else if (IsAadharLinkedMobile.Contains("Too many request attempted in short period of time. This method is blocked for next 30 minutes"))
                    {
                        Response.Write("<script>alert('" + IsAadharLinkedMobile + "')</script>");
                    }
                    else
                    {
                        ViewState["requestid"] = MObileResponse.txnId;
                        string Linkedmobile = Convert.ToString(ViewState["mobileno"]);
                        string mobileno = Linkedmobile.Substring(6, 4);
                        message = "OTP has been sent to  mobile number ending with ****" + mobileno;
                        int count;
                        if (ViewState["resendc"] == null)
                        {
                            count = 1;
                            ViewState["resendc"] = count;
                        }
                        else
                        {
                            ViewState["resendc"] = Convert.ToInt16(ViewState["resendc"]) + 1;
                        }

                        hdncreateresend.Value = ViewState["resendc"].ToString();
                        if (hdncreateresend.Value == "4")
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript1", "alert('" + message + "');", true);
                            ViewState["resendc"] = null;
                        }
                        else
                        {
                            if (hdncreateresend.Value == "3")
                            {
                                lblExhauseted1.Text = "Maximum OTP attempts Exhausted";
                            }
                            hdnResponsemessage.Value = message;
                            lblcount3.Visible = true;
                            lblcount3.Text = Convert.ToString(ViewState["resendc"]) + "/3";
                            string values = hdncreateresend.Value;
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript1", "ResendTimer2('" + values + "');", true);
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript1", "alert('" + message + "');", true);
                        }

                        txtAdharLinkedMobile.Text = string.Empty;

                        // ModalPopup_createStep3.Visible = false;
                        ModalPopup_CreateStep4.Visible = true;
                    }
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript1", "alert('" + messageCreation + "');", true);
            }

        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript1", "alert('Internal Server Error..' );", true);
        }
        finally
        {
            mobileCheck = null;
        }
    }

    public static bool IsNumeric(string checkvalue)
    {
        foreach (char c in checkvalue)
        {
            if (!char.IsDigit(c))
            {
                return false;
            }
        }

        return true;
    }

    protected void BtnValidateAadhaar_Click(object sender, EventArgs e)
    {
        int flag = 0;

        if (!String.IsNullOrEmpty(Convert.ToString(ViewState["aadno"])) && IsNumeric(Convert.ToString(ViewState["aadno"])) == false)
        {
            lblMessage.Text = "Please Enter Aadhar CardNo in Numbers.";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert( 'Please Enter Aadhar CardNo in Numbers.');", true);
            return;
        }
        if (!String.IsNullOrEmpty(Convert.ToString(ViewState["aadno"])) && Convert.ToString(ViewState["aadno"]).ToString().Length != 12 && Convert.ToString(ViewState["aadno"]).ToString().Length > 0)
        {
            lblMessage.Text = "Please Enter 12 digit Aadhaar CardNo.";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert( 'Please Enter 12 digit Aadhaar CardNo.');", true);
            return;
        }
        if (Convert.ToString(ViewState["aadno"]).Length == 12)
        {
            KRDHConnectorImpl krdhConnector = new KRDHConnectorImpl();
            KYCRequest kYCRequest = new KYCRequest();
            kYCRequest.setAuthenticationType(ResidentAuthenticationType.FINGERPRINT);
            kYCRequest.setDecryptionRequired(false);
            kYCRequest.setLocalLanguageRequired(false);
            kYCRequest.setPrintFormatRequired(false);
            RequestObject requestauth = new RequestObject();

            requestauth.setAadhaarNumber(txtAadharCardNo.Value);
            String txn = Util.generateTransactionId(TypeOfRequest.Others);
            requestauth.setTransaction(txn);

            requestauth.setUdc("AYU09JAN2019100016");
            requestauth.setTimeStamp(Util.getTimeStamp());
            requestauth.setResidentConsent(true);

            requestauth.setBiometricResponse(PidData.Text);
            requestauth.setBiometricType("FMR");
            requestauth.setKycRequest(kYCRequest);

            ResponseObject kycresponse = krdhConnector.requestKYC(requestauth);

            if (kycresponse.getStatus().Equals("N"))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Aadhaar number verification is unsuccessful');", true);

            }
            else
            {
                if (kycresponse.getResponseStatus().Equals("Y"))
                {
                    if (!kycresponse.GetKycRes().UidData.Poa.state.ToUpper().Equals("TAMILNADU"))
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Your aadhar card does not belong to tamilnadu state.');", true);
                        return;
                    }

                    //txtFamilyCardNo.Value = "AADHAAR";
                    //txtFamilyCardNo.Disabled = true;
                    //FilePatientPhoto.Visible = false;
                    //ImageButton2.Enabled = false;
                    //ddlFamilyCardType.Enabled = false;
                    //ddlFamilyCardType.Items.FindByText("AADHAAR").Selected = true;
                    //Aadhaar_Freeze();


                    string co = kycresponse.GetKycRes().UidData.Poa.co;
                    string country = kycresponse.GetKycRes().UidData.Poa.country;
                    string dist = kycresponse.GetKycRes().UidData.Poa.dist;
                    string house = kycresponse.GetKycRes().UidData.Poa.house;
                    string lm = kycresponse.GetKycRes().UidData.Poa.lm;
                    string loc = kycresponse.GetKycRes().UidData.Poa.loc;
                    string pc = kycresponse.GetKycRes().UidData.Poa.pc;
                    string po = kycresponse.GetKycRes().UidData.Poa.po;
                    string state = kycresponse.GetKycRes().UidData.Poa.state;
                    string street = kycresponse.GetKycRes().UidData.Poa.street;
                    string subdist = kycresponse.GetKycRes().UidData.Poa.subdist;
                    string vtc = kycresponse.GetKycRes().UidData.Poa.vtc;

                    string name = kycresponse.GetKycRes().UidData.Poi.name;
                    string gender = kycresponse.GetKycRes().UidData.Poi.gender;
                    string dob = kycresponse.GetKycRes().UidData.Poi.dob;

                    string combineall = "-co:--" + co + "-country:--" + country +
                        "-dist:--" + dist + "-house:--" + house
                        + "-lm:--" + lm + "-loc:--" + loc
                        + "-pc:--" + pc + "-po:--" + po
                   + "-state:--" + state + "-street:--" + street
                   + "-subdist:--" + subdist + "-vtc:--" + vtc
                    + "-name:--" + name + "-gender:--" + gender
                     + "-dob:--" + dob;


                    //txtDateOfBirth.Value = DateTime.ParseExact(kycresponse.GetKycRes().UidData.Poi.dob, "dd-MM-yyyy", CultureInfo.InvariantCulture).ToString("dd/MM/yyyy");

                    //TxtPostalCodeTB.Text = kycresponse.GetKycRes().UidData.Poa.pc;
                    //txtPatientName.Value = kycresponse.GetKycRes().UidData.Poi.name;
                    //try
                    //{
                    //    ddlGender.SelectedValue = kycresponse.GetKycRes().UidData.Poi.gender;
                    //}
                    //catch
                    //{
                    //    ddlGender.Enabled = false;
                    //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please check the gender.');", true);
                    //}
                    //txtFamilyHeadName.Value = kycresponse.GetKycRes().UidData.Poa.co;
                    //TxtState.Text = kycresponse.GetKycRes().UidData.Poa.state;
                    //TxtVillage.Text = kycresponse.GetKycRes().UidData.Poa.vtc;
                    //txtAddress.Value = house + ", " + street + ", " + vtc + ", " + dist + ", " + state + ", " + country + ".";
                    //string imreBase64Data = Convert.ToBase64String(kycresponse.GetKycRes().UidData.Pht);
                    //string imgDataURL = string.Format("data:image/png;base64,{0}", imreBase64Data);
                    ////Passing image data in viewbag to view  
                    //ImgPhoto.Src = imgDataURL;
                    //ViewState["Patname"] = kycresponse.GetKycRes().UidData.Poi.name;

                    //string bs64OfBytes = Convert.ToBase64String(kycresponse.GetKycRes().UidData.Pht);
                    //ViewState["AADHAARIMG"] = bs64OfBytes;


                    //ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), "script", "<script type='text/javascript'>Getdateofbirth();</script>", false);
                    //try
                    //{
                    //    ddlDistrict.ClearSelection();
                    //    ddlDistrict.Items.FindByText(dist.ToUpper()).Selected = true;
                    //    ddlDistrict.Enabled = false;

                    //}
                    //catch { ddlDistrict.Enabled = true; }
                    //try
                    //{

                    //    string entitycode = DdlProvider.SelectedValue.ToString();
                    //    DistrictAffTaluk(entitycode, dist.ToUpper());
                    //    ddlTaluk.ClearSelection();
                    //    ddlTaluk.Items.FindByText(vtc.ToUpper()).Selected = true;
                    //    ddlTaluk.Enabled = false;

                    //}
                    //catch { ddlTaluk.Enabled = true; }


                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Aadhaar number is successfully verified');", true);
                    hdnAadharFlag.Value = "1";
                    hdnModeofverify.Value = "Biometric";
                }
                else
                    //kycresponse.getError();
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Aadhaar verification is unsuccessful');", true);
            }

        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please enter the Aadhaar no');", true);
        }
    }

    protected void BtnRequestOtp_Click(object sender, EventArgs e)
    {

        if (!String.IsNullOrEmpty(Convert.ToString(ViewState["aadno"])) && IsNumeric(Convert.ToString(ViewState["aadno"])) == false)
        {
            lblMessage.Text = "Please Enter Aadhar CardNo in Numbers.";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert( 'Please Enter Aadhar CardNo in Numbers.');", true);
            return;
        }
        if (!String.IsNullOrEmpty(Convert.ToString(ViewState["aadno"])) && Convert.ToString(ViewState["aadno"]).ToString().Length != 12 && Convert.ToString(ViewState["aadno"]).ToString().Length > 0)
        {
            lblMessage.Text = "Please Enter 12 digit Aadhaar CardNo.";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert( 'Please Enter 12 digit Aadhaar CardNo.');", true);
            return;
        }
        if (Convert.ToString(ViewState["aadno"]).Length == 12)
        {
            RequestObject request = new RequestObject();
            request.setAadhaarNumber(txtAadharCardNo.Value);

            request.setTransaction(Util.generateTransactionId(TypeOfRequest.Others));
            string res = Util.generateTransactionId(TypeOfRequest.Others);
            request.setOtpRequestType(OTPRequestType.AADHAAR);
            request.setTimeStamp(Util.getTimeStamp());
            request.setOtpOption(OtpOptions.Only_SMS);
            KRDHConnectorImpl krdhConnector = new KRDHConnectorImpl();

            KYCRequest kYCRequest = new KYCRequest();
            kYCRequest.setAuthenticationType(ResidentAuthenticationType.FINGERPRINT);
            kYCRequest.setDecryptionRequired(false);
            kYCRequest.setLocalLanguageRequired(false);
            kYCRequest.setPrintFormatRequired(false);
            request.setKycRequest(kYCRequest);

            Err_Log log = new Err_Log();
            ResponseObject response = krdhConnector.RequestOTP(request);

            Console.WriteLine("Got Response");
            Console.WriteLine(response.getError());
            Console.WriteLine(response.getErrorMessage());

            if (Session["AADHAAROTPTRN"] != null)
            {
                Session["AADHAAROTPTRN"] = null;
            }
            Session["AADHAAROTPTRN"] = response.getTransaction();

            if (response.getStatus().Equals("N"))
            {

                Console.WriteLine("Failed to generate the request.");
                Console.WriteLine(response.getError());
                Console.WriteLine(response.getErrorMessage());
                if (String.IsNullOrEmpty(response.getErrorMessage()))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Failed to generate the otp request');", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert( '" + response.getErrorMessage() + "');", true);
                }
            }
            else
            {
                Console.WriteLine(response.getTimeStamp());
                Console.WriteLine(response.getTransaction());
                if (response.getResponseStatus().ToLower().Equals("y"))
                {
                    BtnValidateotpAadhaar.Enabled = true;
                    Console.WriteLine("SUCCESS");
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('OTP send to your Aadhaar no');", true);
                }
                else
                {
                    Console.WriteLine(response.getError());
                    Console.WriteLine(response.getErrorMessage());

                    if (String.IsNullOrEmpty(response.getErrorMessage()))
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Failed to generate the otp request');", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert( '" + response.getErrorMessage() + "');", true);
                    }
                }
            }
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please enter the Aadhaar no');", true);
        }
    }

    protected void BtnValidateotpAadhaar_Click(object sender, EventArgs e)
    {
        if (!String.IsNullOrEmpty(Convert.ToString(ViewState["aadno"])) && IsNumeric(Convert.ToString(ViewState["aadno"])) == false)
        {
            lblMessage.Text = "Please Enter Aadhar CardNo in Numbers.";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert( 'Please Enter Aadhar CardNo in Numbers.');", true);
            return;
        }
        if (!String.IsNullOrEmpty(Convert.ToString(ViewState["aadno"])) && Convert.ToString(ViewState["aadno"]).ToString().Length != 12 && Convert.ToString(ViewState["aadno"]).ToString().Length > 0)
        {
            lblMessage.Text = "Please Enter 12 digit Aadhaar CardNo.";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert( 'Please Enter 12 digit Aadhaar CardNo.');", true);
            return;
        }
        if (Convert.ToString(ViewState["aadno"]).Length == 12 && txtOTP.Text.Trim().Length > 4)
        {
            KYCRequest kYCRequest = new KYCRequest();
            kYCRequest.setAuthenticationType(ResidentAuthenticationType.OTP);
            kYCRequest.setDecryptionRequired(false);
            kYCRequest.setLocalLanguageRequired(false);
            kYCRequest.setPrintFormatRequired(false);
            RequestObject request = new RequestObject();
            request.setAadhaarNumber(txtAadharCardNo.Value);
            request.setVersion("2.0");

            request.setUdc("SAS14SEP2020100008");
            request.setTimeStamp(Util.getTimeStamp());
            request.setResidentConsent(true);
            request.setKycRequest(kYCRequest);
            PinValue pv = new PinValue();
            pv.setOtp(txtOTP.Text);

            string txn = string.Empty;
            txn = Session["AADHAAROTPTRN"] != null ? Session["AADHAAROTPTRN"].ToString() : null;

            request.setTransaction(txn);
            request.setPinValue(pv);
            KRDHConnectorImpl krdhConnector = new KRDHConnectorImpl();
            ResponseObject response = krdhConnector.requestKYC(request);
            Console.WriteLine("Got Response");
            Console.WriteLine(response.getInfo());
            if (response.getStatus().Equals("N"))
            {
                Console.WriteLine("Failed to generate the request.");
                Console.WriteLine(response.getError());
                Console.WriteLine(response.getErrorMessage());
                if (String.IsNullOrEmpty(response.getErrorMessage()))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Aadhaar otp verification is unsuccessful');", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert( '" + response.getErrorMessage() + "');", true);
                }
            }
            else
            {

                if (response.getResponseStatus().ToLower().Equals("y"))
                {
                    if (!response.GetKycRes().UidData.Poa.state.ToUpper().Equals("TAMILNADU"))
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Your aadhar card does not belong to tamilnadu state.');", true);
                        return;
                    }

                    string auth = Encoding.UTF8.GetString(response.GetKycRes().Rar);
                    Console.WriteLine(auth);

                    //txtFamilyCardNo.Value = "AADHAAR";
                    //txtFamilyCardNo.Disabled = true;
                    //FilePatientPhoto.Visible = false;
                    //ImageButton2.Enabled = false;
                    //ddlFamilyCardType.Enabled = false;
                    //ddlFamilyCardType.Items.FindByText("AADHAAR").Selected = true;
                    //Aadhaar_Freeze();


                    string co = response.GetKycRes().UidData.Poa.co;
                    string country = response.GetKycRes().UidData.Poa.country;
                    string dist = response.GetKycRes().UidData.Poa.dist;
                    string house = response.GetKycRes().UidData.Poa.house;
                    string lm = response.GetKycRes().UidData.Poa.lm;
                    string loc = response.GetKycRes().UidData.Poa.loc;
                    string pc = response.GetKycRes().UidData.Poa.pc;
                    string po = response.GetKycRes().UidData.Poa.po;
                    string state = response.GetKycRes().UidData.Poa.state;
                    string street = response.GetKycRes().UidData.Poa.street;
                    string subdist = response.GetKycRes().UidData.Poa.subdist;
                    string vtc = response.GetKycRes().UidData.Poa.vtc;

                    string name = response.GetKycRes().UidData.Poi.name;
                    string gender = response.GetKycRes().UidData.Poi.gender;
                    string dob = response.GetKycRes().UidData.Poi.dob;

                    string combineall = "-co:--" + co + "-country:--" + country +
                        "-dist:--" + dist + "-house:--" + house
                        + "-lm:--" + lm + "-loc:--" + loc
                        + "-pc:--" + pc + "-po:--" + po
                   + "-state:--" + state + "-street:--" + street
                   + "-subdist:--" + subdist + "-vtc:--" + vtc
                    + "-name:--" + name + "-gender:--" + gender
                     + "-dob:--" + dob;


                    //txtDateOfBirth.Value = DateTime.ParseExact(response.GetKycRes().UidData.Poi.dob, "dd-MM-yyyy", CultureInfo.InvariantCulture).ToString("dd/MM/yyyy");
                    //TxtPostalCodeTB.Text = response.GetKycRes().UidData.Poa.pc;
                    //txtPatientName.Value = response.GetKycRes().UidData.Poi.name;
                    //try
                    //{
                    //    ddlGender.SelectedValue = response.GetKycRes().UidData.Poi.gender;
                    //}
                    //catch
                    //{
                    //    ddlGender.Enabled = false;
                    //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please check the gender.');", true);
                    //}
                    //txtFamilyHeadName.Value = response.GetKycRes().UidData.Poa.co;
                    //TxtState.Text = response.GetKycRes().UidData.Poa.state;
                    //TxtVillage.Text = response.GetKycRes().UidData.Poa.vtc;
                    //txtAddress.Value = house + ", " + street + ", " + vtc + ", " + dist + ", " + state + ", " + country + ".";
                    //string imreBase64Data = Convert.ToBase64String(response.GetKycRes().UidData.Pht);
                    //string imgDataURL = string.Format("data:image/png;base64,{0}", imreBase64Data);
                    ////Passing image data in viewbag to view  
                    //ImgPhoto.Src = imgDataURL;
                    //string bs64OfBytes = Convert.ToBase64String(response.GetKycRes().UidData.Pht);
                    //ViewState["AADHAARIMG"] = bs64OfBytes;
                    //ViewState["Patname"] = response.GetKycRes().UidData.Poi.name;
                    //ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), "script", "<script type='text/javascript'>Getdateofbirth();</script>", false);

                    //try
                    //{
                    //    ddlDistrict.ClearSelection();
                    //    ddlDistrict.Items.FindByText(dist.ToUpper()).Selected = true;
                    //    ddlDistrict.Enabled = false;

                    //}
                    //catch { ddlDistrict.Enabled = true; }
                    //try
                    //{

                    //    string entitycode = DdlProvider.SelectedValue.ToString();
                    //    DistrictAffTaluk(entitycode, dist.ToUpper());
                    //    ddlTaluk.ClearSelection();
                    //    ddlTaluk.Items.FindByText(vtc.ToUpper()).Selected = true;
                    //    ddlTaluk.Enabled = false;

                    //}
                    //catch { ddlTaluk.Enabled = true; }


                    Console.WriteLine(response.GetKycRes().UidData.uid);
                    Console.WriteLine("SUCCESS");


                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Aadhaar number is successfully verified');", true);
                    hdnAadharFlag.Value = "1";
                    hdnModeofverify.Value = "OTP";
                }
                else
                {
                    Console.WriteLine(response.getError());
                    Console.WriteLine(response.getErrorMessage());
                    if (String.IsNullOrEmpty(response.getErrorMessage()))
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Aadhaar otp verification is unsuccessful');", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + response.getErrorMessage() + "');", true);
                    }
                }
            }
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please enter the Aadhaar no and otp');", true);
        }

    }

    protected void btnstep4Resend_Click(object sender, EventArgs e)
    {
        //if (string.IsNullOrEmpty(txtstep4OTP.Text))
        //{
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please enter  OTP');", true);
        //    ModalPopup_CreateStep4.Visible = true;
        //}
        //else
        //{            
        Step3APICall();
        //}
    }

    protected void btnCreateStep4_Click(object sender, EventArgs e)
    {
        //if (string.IsNullOrEmpty(txtstep4OTP.Text))
        //{
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please enter  OTP');", true);
        //    ModalPopup_CreateStep4.Visible = true;
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "StartResendTimer", "ResendTimer2OTP();", true);
        //}
        //else
        //{
        string mobile_verified = string.Empty;
        string token = string.Empty;
        string message = string.Empty;
        string Abhaddress = string.Empty;
        string AbhaId = string.Empty;
        VerifyOTP verifyOTP_2 = new VerifyOTP();
        try
        {
            if (ViewState["accessToken"] != null)
            {
                token = ViewState["accessToken"].ToString();
            }
            else
            {
                token = getHeadersWithClientCredentials();
            }



            Task<string> responseTask = GetApiDataAsync(txtstep4OTP.Text.Trim());
            string aadharEncrypt = responseTask.Result;

            DateTime now = DateTime.Now;
            string cureenttimestamp = now.ToString("yyyy-MM-dd HH:mm:ss");

            MobileOTPVerification data = new MobileOTPVerification
            {
                scope = new string[] { "abha-enrol", "mobile-verify" },
                authData = new MobileAuth
                {
                    authMethods = new string[] { "otp" },
                    otp = new Mobileotp
                    {
                        timeStamp = cureenttimestamp,
                        txnId = ViewState["requestid"].ToString(),
                        otpValue = aadharEncrypt
                    }
                }
            };


            Url = "https://abhasbx.abdm.gov.in/abha/api/v3/enrollment/auth/byAbdm";
            body = JsonConvert.SerializeObject(data);
            inertLog = new InsertRequestLog();
            string req = inertLog.InsertReqLog(Convert.ToString(Session["entitycode"]), "Create", body, Convert.ToString(ViewState["aadno"]), Url);
            response = POstRequestABDM_MobileOTPVerification(Url, body, token);
            insertRespLog = new InsertRequestLog();
            MobileOTPResponse APIResponse_2 = JsonConvert.DeserializeObject<MobileOTPResponse>(response);
            message = APIResponse_2.message;
            mobile_verified = message;

            string otpValue = APIResponse_2.otpValue;
            txtstep4OTP.Text = string.Empty;

            if (otpValue != null)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + otpValue + "');", true);

                int resendotpvalue = Convert.ToInt16(ViewState["resendc"]);
                if (resendotpvalue < 3)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "StartResendTimer", "ResendTimer2OTP();", true);
                }
            }

            else if (message == null)
            {
                messageCreation = APIResponse_2.error.message;
                if (messageCreation.Equals("UIDAI Error code : 400 : Invalid Aadhaar OTP value."))
                {
                    int resendotpvalue = Convert.ToInt16(ViewState["resendc"]);
                    if (resendotpvalue < 3)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + messageCreation + "');", true);
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "StartResendTimer", "ResendTimer2OTP();", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + messageCreation + "');", true);
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + messageCreation + "');", true);
                }
            }

            if (messageCreation == null)
            {
                if (message.Equals("Mobile number is now successfully linked to your Account"))
                {
                    insertRespLog.InsertResponseLog(req, Convert.ToString(Session["entitycode"]), "Create", response, Convert.ToString(ViewState["aadno"]), "1");
                    try
                    {
                        string abhacreate = Convert.ToString(ViewState["alreadyabha"]);

                        if (abhacreate == "")
                        {
                            ModalPopup_CreateStep4.Visible = false;
                            ModalPopup_CreateStep5.Visible = true;
                            txtstep4OTP.Text = string.Empty;

                            inertLog = new InsertRequestLog(); ;
                            string sugreqest = inertLog.InsertReqLog(Convert.ToString(Session["entitycode"]), "Suggestion", body, Convert.ToString(ViewState["aadno"]), Url);
                            string Transaction_id = ViewState["requestid"].ToString();
                            Url = ABHA_BaseAddress + "/enrollment/enrol/suggestion";
                            response = POstRequestABDMSugesstionAPI(Url, Transaction_id, token);
                            SuggestionResponse APIResponse = JsonConvert.DeserializeObject<SuggestionResponse>(response);
                            message = APIResponse.TxnId;
                            List<string> abhaadress = APIResponse.AbhaAddressList;
                            lblSug.Text = string.Join(", ", abhaadress);
                            ViewState["alreadyabha"] = null;
                            ViewState["resendc"] = null;
                        }
                        else
                        {
                            txtstep4OTP.Text = string.Empty;
                            ModalPopup_CreateStep4.Visible = false;
                            generateabhaCard();
                            GetProfile();
                            ViewState["resendc"] = null;
                        }
                    }
                    catch (Exception ex)
                    {
                        message = "Internal Server Error";
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + ex.Message + "');", true);
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + message + "');", true);
                    int resendotpvalue = Convert.ToInt16(ViewState["resendc"]);
                    if (resendotpvalue < 3)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "StartResendTimer", "ResendTimer2OTP();", true);
                    }
                }
            }
            else
            {
                insertRespLog.InsertResponseLog(req, Convert.ToString(Session["entitycode"]), "Create", response, Convert.ToString(ViewState["aadno"]), "0");
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + messageCreation + "');", true);
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Internal Server Error..' );", true);
        }
        finally
        {
            verifyOTP_2 = null;
        }

        //}
    }

    protected void btnResendOTP_Click(object sender, EventArgs e)
    {
        string aadhar = Convert.ToString(ViewState["abha"]);

        if (aadhar == "A")
        {
            abhaotp();
            txtOTPValidate.Text = string.Empty;
        }
        else if (aadhar == "M")
        {
            aadharotp();
            txtOTPValidate.Text = string.Empty;
        }

        #region radio button
        //if (rblABHAValidate.SelectedValue.Equals("A"))


        //if (txtABhAValidtae.Text == "" && txtABhAValidtae1.Text == "" && txtABhAValidtae2.Text == "" && txtABhAValidtae3.Text == "")
        //{
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please enter abha Number');", true);
        //    ModalPopup_abhaValidate.Visible = true;
        //}

        //string abhanumber = Convert.ToString(ViewState["withabhanumber"]);

        //string Url = string.Empty;
        //string body = string.Empty;
        //string response = string.Empty;
        //string token = string.Empty;
        //try
        //{
        //    if (ViewState["accessToken"] == null)
        //    {
        //        token = getHeadersWithClientCredentials();
        //    }
        //    else
        //    {
        //        token = ViewState["accessToken"].ToString();

        //    }

        //    //string abhanumber = abhano;                

        //    Task<string> responseTask = GetApiDataAsync(abhanumber);
        //    string aadharEncrypt = responseTask.Result;

        //    ABHA_OTP txnId = new ABHA_OTP
        //    {
        //        scope = new string[] { "abha-login", "mobile-verify" },
        //        loginHint = "abha-number",
        //        loginId = aadharEncrypt,
        //        otpSystem = "abdm"

        //    };

        //    Url = ABHA_BaseAddress + "/profile/login/request/otp";
        //    body = JsonConvert.SerializeObject(txnId);
        //    inertLog = new InsertRequestLog();
        //    string req = inertLog.InsertReqLog(Convert.ToString(Session["entitycode"]), "CreateAadharOTP", body, Convert.ToString(ViewState["aadno"]), Url);
        //    response = POstRequestCreationABDM(Url, body, token);
        //    insertRespLog = new InsertRequestLog();
        //    ResponseAPI APIResponse = JsonConvert.DeserializeObject<ResponseAPI>(response);
        //    string message = APIResponse.message;

        //    if (message == null)
        //    {
        //        messageCreation = APIResponse.error.message;
        //    }

        //    if (messageCreation != null)
        //    {
        //        //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + messageCreation + "');", true);
        //        Response.Write("<script>alert('" + messageCreation + "')</script>");
        //        ModalPopup_abhaValidate.Visible = true;
        //    }
        //    else
        //    {
        //        ViewState["ValidaterequestId"] = APIResponse.txnId;

        //        insertRespLog.InsertResponseLog(req, Convert.ToString(Session["entitycode"]), "Create", response, Convert.ToString(ViewState["aadno"]), "1");

        //        int count;
        //        if (ViewState["resendRA"] == null)
        //        {
        //            count = 1;
        //            ViewState["resendRA"] = count;
        //        }
        //        else
        //        {
        //            ViewState["resendRA"] = Convert.ToInt16(ViewState["resendRA"]) + 1;
        //        }

        //        hdncreateresend.Value = ViewState["resend"].ToString();
        //        if (hdncreateresend.Value == "3")
        //        {
        //            ViewState["resendRA"] = null;
        //            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + message + "');", true);
        //        }
        //        else
        //        {
        //            lblcount2.Text = Convert.ToString(ViewState["resendRA"]) + "/3";
        //            lblcount2.Visible = true;                         
        //            hdnResponsemessage.Value = message; ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "valResendTimer();", true);
        //            // ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + message + "');", true);
        //        }
        //        ViewState["abha"] = "A";

        //        txtABhAValidtae.Text = string.Empty;
        //        txtABhAValidtae1.Text = string.Empty;
        //        txtABhAValidtae2.Text = string.Empty;
        //        txtABhAValidtae3.Text = string.Empty;

        //        ModalPop_ValidateMobile.Visible = true;
        //        ModalPopup_abhaValidate.Visible = false;

        //    }
        //}
        //catch (Exception ex)
        //{
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Internal Server Error.. Please try after sometime');", true);
        //}
        //finally
        //{
        //    insertRespLog = null;
        //    inertLog = null;
        //}

        //else if (rblABHAValidate.SelectedValue.Equals("M"))
        //{
        // aadharotp();
        //if (txtMobileValidate.Text == "")
        //{
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please enter Mobile Number');", true);
        //    ModalPopup_abhaValidate.Visible = true;
        //}


        //string Url = string.Empty;
        //string body = string.Empty;
        //string response = string.Empty;
        //string token = string.Empty;
        //try
        //{
        //    if (ViewState["accessToken"] == null)
        //    {
        //        token = getHeadersWithClientCredentials();
        //    }
        //    else
        //    {
        //        token = ViewState["accessToken"].ToString();

        //    }

        //    string mobileno = Convert.ToString(ViewState["withmobile"]);

        //    Task<string> responseTask = GetApiDataAsync(mobileno);
        //    string aadharEncrypt = responseTask.Result;

        //    ABHA_OTP txnId = new ABHA_OTP
        //    {
        //        scope = new string[] { "abha-login", "aadhaar-verify" },
        //        loginHint = "aadhaar",
        //        loginId = aadharEncrypt,
        //        otpSystem = "aadhaar"

        //    };

        //    Url = ABHA_BaseAddress + "/profile/login/request/otp";
        //    body = JsonConvert.SerializeObject(txnId);
        //    inertLog = new InsertRequestLog();
        //    string req = inertLog.InsertReqLog(Convert.ToString(Session["entitycode"]), "CreateAadharOTP", body, Convert.ToString(ViewState["aadno"]), Url);
        //    response = POstRequestCreationABDM(Url, body, token);
        //    insertRespLog = new InsertRequestLog();
        //    ResponseAPI APIResponse = JsonConvert.DeserializeObject<ResponseAPI>(response);
        //    string message = APIResponse.message;

        //    if (message == null)
        //    {
        //        messageCreation = APIResponse.error.message;
        //    }

        //    if (messageCreation != null)
        //    {
        //        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + messageCreation + "');", true);
        //        ModalPopup_abhaValidate.Visible = true;
        //    }
        //    else
        //    {
        //        ViewState["ValidaterequestId"] = APIResponse.txnId;

        //        insertRespLog.InsertResponseLog(req, Convert.ToString(Session["entitycode"]), "Create", response, Convert.ToString(ViewState["aadno"]), "1");

        //        int count;
        //        if (ViewState["resendRM"] == null)
        //        {
        //            count = 1;
        //            ViewState["resendRM"] = count;
        //        }
        //        else
        //        {
        //            ViewState["resendRM"] = Convert.ToInt16(ViewState["resendRM"]) + 1;
        //        }

        //        hdncreateresend.Value = ViewState["resendRM"].ToString();
        //        if (hdncreateresend.Value == "3")
        //        {
        //            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + message + "');", true);
        //        }
        //        else
        //        {
        //            lblcount2.Text = Convert.ToString(ViewState["resendRM"]) + "/3";
        //            lblcount2.Visible = true;
        //            hdnResponsemessage.Value = message; ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "valResendTimer();", true);
        //            // ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + message + "');", true);
        //        }
        //        string aadhar = "M";
        //        ViewState["abha"] = aadhar;

        //        txtMobileValidate.Text = string.Empty;
        //        ModalPop_ValidateMobile.Visible = true;
        //        ModalPopup_abhaValidate.Visible = false;

        //    }
        //}
        //catch (Exception ex)
        //{
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Internal Server Error.. Please try after sometime');", true);
        //}
        //finally
        //{
        //    insertRespLog = null;
        //    inertLog = null;
        //}
        // }

        #endregion
    }

    /// <summary>
    /// ABHA Number otp verification
    /// </summary>
    private void ABHANumberOTPVerfication()
    {
        string mobile_verified = string.Empty;
        string token = string.Empty;
        string message = string.Empty;
        string Abhaddress = string.Empty;
        string AbhaId = string.Empty;
        VerifyOTP verifyOTP_2 = new VerifyOTP();
        try
        {
            if (ViewState["accessToken"] != null)
            {
                token = ViewState["accessToken"].ToString();
            }
            else
            {
                token = getHeadersWithClientCredentials();
            }

            Task<string> responseTask = GetApiDataAsync(txtOTPValidate.Text.Trim());
            string aadharEncrypt = responseTask.Result;

            ABHAMobileOTPVerification data = new ABHAMobileOTPVerification
            {
                scope = new string[] { "abha-login", "mobile-verify" },
                authData = new ABHAMobileAuth
                {
                    authMethods = new string[] { "otp" },
                    otp = new AbhaMobileotp
                    {
                        txnId = ViewState["ValidaterequestId"].ToString(),
                        otpValue = aadharEncrypt
                    }
                }
            };


            Url = "https://abhasbx.abdm.gov.in/abha/api/v3/profile/login/verify";
            body = JsonConvert.SerializeObject(data);
            inertLog = new InsertRequestLog();
            string req = inertLog.InsertReqLog(Convert.ToString(Session["entitycode"]), "OtpVerification", body, Convert.ToString(ViewState["aadno"]), Url);
            response = POstRequestABDM_MobileOTPVerification(Url, body, token);
            insertRespLog = new InsertRequestLog();
            AccountOTPVerification APIResponse_2 = JsonConvert.DeserializeObject<AccountOTPVerification>(response);
            message = APIResponse_2.Message;
            mobile_verified = message;

            string otpValue = APIResponse_2.OtpValue;

            if (otpValue != null)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + otpValue + "');", true);

                int resendotpvalue = Convert.ToInt16(ViewState["resendA"]);
                if (resendotpvalue < 3)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "StartResendTimer", "valResendTimerOTP();", true);
                }
            }

            else if (message == null)
            {
                messageCreation = APIResponse_2.error.message;
            }

            if (messageCreation == null)
            {
                if (message.Equals("OTP verified successfully"))
                {
                    insertRespLog.InsertResponseLog(req, Convert.ToString(Session["entitycode"]), "Create", response, Convert.ToString(ViewState["aadno"]), "1");
                    try
                    {
                        ModalPop_ValidateMobile.Visible = false;
                        ModalPopup_AbhaCardDOwnload.Visible = true;

                        string xtoken = APIResponse_2.token;
                        ViewState["x-Token"] = xtoken;
                        if (APIResponse_2.accounts != null && APIResponse_2.accounts.Count > 0)
                        {
                            txtABHAID.Value = APIResponse_2.accounts[0].ABHANumber;
                            txtabhaAddress.Value = APIResponse_2.accounts[0].PreferredAbhaAddress;
                        }
                        generateabhaCard();
                        GetProfile();
                        txtOTPValidate.Text = string.Empty;
                        ViewState["resendA"] = null;
                    }
                    catch (Exception ex)
                    {
                        message = "Internal Server Error";
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + ex.Message + "');", true);
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + message + "');", true);
                    int resendotpvalue = Convert.ToInt16(ViewState["resendA"]);
                    if (resendotpvalue < 3)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "StartResendTimer", "valResendTimerOTP();", true);
                    }
                }
            }
            else
            {
                insertRespLog.InsertResponseLog(req, Convert.ToString(Session["entitycode"]), "Create", response, Convert.ToString(ViewState["aadno"]), "0");
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + messageCreation + "');", true);
                ViewState["resendA"] = null;
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Internal Server Error..' );", true);
        }
        finally
        {
            verifyOTP_2 = null;
        }
    }

    /// <summary>
    /// ABHA Number Aadhaar OTP Verfication
    /// </summary>
    private void ABHANumberAadharOTPVerfication()
    {
        string mobile_verified = string.Empty;
        string token = string.Empty;
        string message = string.Empty;
        string Abhaddress = string.Empty;
        string AbhaId = string.Empty;
        ABHAMobileOTPVerificationAadhar verifyOTP_2 = new ABHAMobileOTPVerificationAadhar();
        try
        {
            if (ViewState["accessToken"] != null)
            {
                token = ViewState["accessToken"].ToString();
            }
            else
            {
                token = getHeadersWithClientCredentials();
            }

            Task<string> responseTask = GetApiDataAsync(txtOTPValidate.Text.Trim());
            string aadharEncrypt = responseTask.Result;

            ABHAMobileOTPVerificationAadhar data = new ABHAMobileOTPVerificationAadhar
            {
                scope = new string[] { "abha-login", "aadhaar-verify" },
                authData = new ABHAMobileAuth
                {
                    authMethods = new string[] { "otp" },
                    otp = new AbhaMobileotp
                    {
                        txnId = ViewState["ValidaterequestIdAA"].ToString(),
                        otpValue = aadharEncrypt
                    }
                }
            };

            Url = "https://abhasbx.abdm.gov.in/abha/api/v3/profile/login/verify";
            body = JsonConvert.SerializeObject(data);
            inertLog = new InsertRequestLog();
            string req = inertLog.InsertReqLog(Convert.ToString(Session["entitycode"]), "OtpVerification", body, Convert.ToString(ViewState["aadno"]), Url);
            response = POstRequestABDM_MobileOTPVerification(Url, body, token);
            insertRespLog = new InsertRequestLog();
            AccountOTPVerification APIResponse_2 = JsonConvert.DeserializeObject<AccountOTPVerification>(response);
            message = APIResponse_2.Message;
            mobile_verified = message;

            string otpValue = APIResponse_2.OtpValue;

            if (otpValue != null)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + otpValue + "');", true);

                int resendotpvalue = Convert.ToInt16(ViewState["resendM"]);
                if (resendotpvalue < 3)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "StartResendTimer", "valResendTimerOTP();", true);
                }
            }

            else if (message == null)
            {
                messageCreation = APIResponse_2.error.message;
            }

            if (messageCreation == null)
            {
                if (message.Equals("OTP verified successfully"))
                {
                    insertRespLog.InsertResponseLog(req, Convert.ToString(Session["entitycode"]), "Create", response, Convert.ToString(ViewState["aadno"]), "1");
                    try
                    {
                        ModalPop_ValidateMobile.Visible = false;
                        ModalPopup_AbhaCardDOwnload.Visible = true;

                        string xtoken = APIResponse_2.token;
                        ViewState["x-Token"] = xtoken;

                        if (APIResponse_2.accounts != null && APIResponse_2.accounts.Count > 0)
                        {
                            txtABHAID.Value = APIResponse_2.accounts[0].ABHANumber;
                            txtabhaAddress.Value = APIResponse_2.accounts[0].PreferredAbhaAddress;
                        }


                        generateabhaCard();
                        GetProfile();
                        txtOTPValidate.Text = string.Empty;
                        ViewState["resendM"] = null;
                    }
                    catch (Exception ex)
                    {
                        message = "Internal Server Error";
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + ex.Message + "');", true);
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + message + "');", true);
                    int resendotpvalue = Convert.ToInt16(ViewState["resendM"]);
                    if (resendotpvalue < 3)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "StartResendTimer", "valResendTimerOTP();", true);
                    }
                }
            }
            else
            {
                insertRespLog.InsertResponseLog(req, Convert.ToString(Session["entitycode"]), "Create", response, Convert.ToString(ViewState["aadno"]), "0");
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + messageCreation + "');", true);
                ViewState["resendM"] = null;
                //if (message.Equals("UNKNOW"))
                //{
                //    int resendotpvalue = Convert.ToInt16(ViewState["resendM"]);
                //    if (resendotpvalue < 3)
                //    {
                //        ScriptManager.RegisterStartupScript(this, this.GetType(), "StartResendTimer", "valResendTimerOTP();", true);
                //    }
                //}
                //else
                //{
                //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + messageCreation + "');", true);
                //}
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Internal Server Error..' );", true);
        }
        finally
        {
            verifyOTP_2 = null;
        }

    }

    protected void btnABHAAdressValidate_Click(object sender, EventArgs e)
    {

        //if (string.IsNullOrEmpty(txtOTPValidate.Text))
        //{
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please enter  OTP');", true);
        //    ModalPop_ValidateMobile.Visible = true;
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "StartResendTimer", "valResendTimerOTP();", true);           
        //}
        //else
        //{
        string abhaverficationotp = Convert.ToString(ViewState["abha"]);

        if (abhaverficationotp == "A")
        {
            ABHANumberOTPVerfication();
            txtOTPValidate.Text = string.Empty;
        }
        else if (abhaverficationotp == "M")
        {
            ABHANumberAadharOTPVerfication();
            txtOTPValidate.Text = string.Empty;
        }
        //}
    }



    protected void btnCreateStep5_Click(object sender, EventArgs e)
    {
        string token = string.Empty;
        string message = string.Empty;

        if (!Regex.IsMatch(txtNewABHAAddress.Text.Trim(), @"(_|.)"))
        {
            ModalPopup_CreateStep5.Visible = true;
        }
        else
        {
            Create_ABHA_Address abhaAddress = new Create_ABHA_Address();
            try
            {
                if (ViewState["accessToken"] != null)
                {
                    token = ViewState["accessToken"].ToString();
                }
                else
                {
                    token = getHeadersWithClientCredentials();
                }
                string ABHA_Address = txtNewABHAAddress.Text.Trim();
                string Abhaddress = string.Empty;
                string AbhaId = string.Empty;
                string name = string.Empty;

                string mobileno = Convert.ToString(ViewState["mobileno"]);
                string adddress = string.Empty;
                //string healthid = getProfile(token, "", ABHA_Address);

                abhaAddress1 address = new abhaAddress1
                {
                    txnId = ViewState["requestid"].ToString(),
                    abhaAddress = ABHA_Address,
                    preferred = 1
                };

                Url = "https://abhasbx.abdm.gov.in/abha/api/v3/enrollment/enrol/abha-address";
                body = JsonConvert.SerializeObject(address);
                inertLog = new InsertRequestLog();
                string req = inertLog.InsertReqLog(Convert.ToString(Session["entitycode"]), "Create", body, Convert.ToString(ViewState["aadno"]), Url);
                response = POstRequestABDM_MobileOTPVerification(Url, body, token);
                insertRespLog = new InsertRequestLog();
                AbhaAdressResponse APIResponse_2 = JsonConvert.DeserializeObject<AbhaAdressResponse>(response);
                message = APIResponse_2.healthIdNumber;

                string abhaadressval = APIResponse_2.abhaAddress;

                if (abhaadressval != null)
                {
                    string abhaadressinvalid = APIResponse_2.abhaAddress;
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + abhaadressinvalid + "');", true);
                }

                else if (message == null)
                {
                    messageCreation = APIResponse_2.error.message;
                }

                if (message != null)
                {
                    insertRespLog.InsertResponseLog(req, Convert.ToString(Session["entitycode"]), "Create", response, Convert.ToString(ViewState["aadno"]), "1");
                    Abhaddress = APIResponse_2.preferredAbhaAddress;
                    AbhaId = APIResponse_2.healthIdNumber;
                    txtABHAID.Value = AbhaId;
                    txtabhaAddress.Value = Abhaddress;

                    objPreauthDraftBAL.UpdateABHA_Details(txtABHAID.Value, txtabhaAddress.Value, Convert.ToString(ViewState["aadno"]));

                    generateabhaCard();
                    GetProfile();
                    txtNewABHAAddress.Text = string.Empty;
                    ModalPopup_CreateStep5.Visible = false;
                    // ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('ABHA card is generated');", true);
                }
                else
                {
                    ModalPopup_CreateStep5.Visible = true;
                    // message = "This ABHA Address already exists. Please create with unique ABHA address";                        
                    Response.Write("<script>alert('" + messageCreation + "')</script>");
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alertMessage", "alert('Internal Server Error. Please try again.');", true);
            }
            finally
            {
                abhaAddress = null;
            }
        }
    }



    protected void lnkaadharOTP_Click(object sender, EventArgs e)
    {
        createOTP();
        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "ResendTimer();", true);
        txtMobileno_otp.Text = string.Empty;
        txtAdhar_ABDM_otp.Text = string.Empty;
    }

    private void GetABHAAddressAadharProfile()
    {
        string Url = string.Empty;
        string body = string.Empty;
        string response = string.Empty;
        string token = string.Empty;
        string xtoken = string.Empty;
        try
        {
            if (ViewState["accessToken"] == null)
            {
                token = getHeadersWithClientCredentials();
            }
            else
            {
                token = ViewState["accessToken"].ToString();

            }

            xtoken = Convert.ToString(ViewState["x-Token"]);

            Url = ABHA_BaseAddress + "/phr/web/login/profile/abha-profile";
            body = string.Empty;
            inertLog = new InsertRequestLog();
            string req = inertLog.InsertReqLog(Convert.ToString(Session["entitycode"]), "GetProfile", body, Convert.ToString(ViewState["aadno"]), Url);
            response = POstRequestABDMCardAPI(Url, xtoken, token);
            insertRespLog = new InsertRequestLog();
            insertRespLog.InsertResponseLog(req, Convert.ToString(Session["entitycode"]), "GetProfile", response, Convert.ToString(ViewState["aadno"]), "1");

            DataSet ds = null;

            ds = ConvertJsonToDataSet(response);
            GridViewAadhar.DataSource = ds;
            GridViewAadhar.DataBind();
            GridViewAadhar.Visible = true;
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Internal Server Error');", true);
        }
    }

    private void GetProfile()
    {
        string Url = string.Empty;
        string body = string.Empty;
        string response = string.Empty;
        string token = string.Empty;
        string xtoken = string.Empty;
        try
        {
            if (ViewState["accessToken"] == null)
            {
                token = getHeadersWithClientCredentials();
            }
            else
            {
                token = ViewState["accessToken"].ToString();

            }

            xtoken = Convert.ToString(ViewState["x-Token"]);

            Url = ABHA_BaseAddress + "/profile/account";
            body = string.Empty;
            inertLog = new InsertRequestLog();
            string req = inertLog.InsertReqLog(Convert.ToString(Session["entitycode"]), "GetProfile", body, Convert.ToString(ViewState["aadno"]), Url);
            response = POstRequestABDMCardAPI(Url, xtoken, token);
            insertRespLog = new InsertRequestLog();
            insertRespLog.InsertResponseLog(req, Convert.ToString(Session["entitycode"]), "GetProfile", response, Convert.ToString(ViewState["aadno"]), "1");

            DataSet ds = null;

            ds = ConvertJsonToDataSet(response);
            GridGetProfile.DataSource = ds;
            GridGetProfile.DataBind();
            GridGetProfile.Visible = true;
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Internal Server Error');", true);
        }
    }


    public static DataSet ConvertJsonToDataSet(string json)
    {
        var dictionary = JsonConvert.DeserializeObject<Dictionary<string, object>>(json);

        DataTable dataTable = new DataTable("MemberProfile");
        DataSet dataSet = new DataSet();


        foreach (var key in dictionary.Keys)
        {
            dataTable.Columns.Add(key);
        }

        DataRow row = dataTable.NewRow();
        foreach (var kvp in dictionary)
        {
            row[kvp.Key] = kvp.Value ?? DBNull.Value;
        }
        dataTable.Rows.Add(row);

        dataSet.Tables.Add(dataTable);

        return dataSet;
    }

    private void generateabhaCard()
    {
        ModalPopup_AbhaCardDOwnload.Visible = true;
        string Url = string.Empty;
        string body = string.Empty;
        string response = string.Empty;
        string token = string.Empty;
        string xtoken = string.Empty;
        try
        {
            if (ViewState["accessToken"] == null)
            {
                token = getHeadersWithClientCredentials();
            }
            else
            {
                token = ViewState["accessToken"].ToString();

            }

            xtoken = Convert.ToString(ViewState["x-Token"]);

            Url = ABHA_BaseAddress + "/profile/account/abha-card";
            body = string.Empty;
            inertLog = new InsertRequestLog();
            string req = inertLog.InsertReqLog(Convert.ToString(Session["entitycode"]), "CardGenerate", body, Convert.ToString(ViewState["aadno"]), Url);
            response = POstRequestABDMCardAPI(Url, xtoken, token);
            insertRespLog = new InsertRequestLog();
            insertRespLog.InsertResponseLog(req, Convert.ToString(Session["entitycode"]), "CardGenerate", response, Convert.ToString(ViewState["aadno"]), "1");

            string imreBase64Data = response;
            ViewState["imgABha"] = imreBase64Data;
            byte[] imageBytes = File.ReadAllBytes(imreBase64Data);
            string base64Image = Convert.ToBase64String(imageBytes);
            string imgDataURL = string.Format("data:image/png;base64,{0}", base64Image);
            imgABhACard.Src = imgDataURL;
            // SaveImage(imreBase64Data, txtABHAID.Value.Trim());
            ModalPopup_AbhaCardDOwnload.Visible = true;

        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Internal Server Error');", true);
        }
    }

    private void abhaadressgenerateabhaCard()
    {
        ModalPopup_AbhaCardDOwnload.Visible = true;
        string Url = string.Empty;
        string body = string.Empty;
        string response = string.Empty;
        string token = string.Empty;
        string xtoken = string.Empty;
        try
        {
            if (ViewState["accessToken"] == null)
            {
                token = getHeadersWithClientCredentials();
            }
            else
            {
                token = ViewState["accessToken"].ToString();

            }

            xtoken = Convert.ToString(ViewState["x-Token"]);

            // Url = ABHA_BaseAddress + "/profile/account/abha-card";

            Url = "https://abhasbx.abdm.gov.in/abha/api/v3/phr/web/login/profile/abha/phr-card";

            body = string.Empty;
            inertLog = new InsertRequestLog();
            string req = inertLog.InsertReqLog(Convert.ToString(Session["entitycode"]), "CardGenerate", body, Convert.ToString(ViewState["aadno"]), Url);
            response = POstRequestABDMCardAPI(Url, xtoken, token);
            insertRespLog = new InsertRequestLog();
            insertRespLog.InsertResponseLog(req, Convert.ToString(Session["entitycode"]), "CardGenerate", response, Convert.ToString(ViewState["aadno"]), "1");

            string imreBase64Data = response;
            ViewState["imgABha"] = imreBase64Data;
            byte[] imageBytes = File.ReadAllBytes(imreBase64Data);
            string base64Image = Convert.ToBase64String(imageBytes);
            string imgDataURL = string.Format("data:image/png;base64,{0}", base64Image);
            imgABhACard.Src = imgDataURL;
            // SaveImage(imreBase64Data, txtABHAID.Value.Trim());
            ModalPopup_AbhaCardDOwnload.Visible = true;

        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Internal Server Error');", true);
        }
    }

    private void demograhicgenerateabhaCard()
    {
        ModalPopup_AbhaCardDOwnload.Visible = true;
        string Url = string.Empty;
        string body = string.Empty;
        string response = string.Empty;
        string token = string.Empty;
        string xtoken = string.Empty;
        try
        {
            if (ViewState["accessToken"] == null)
            {
                token = getHeadersWithClientCredentials();
            }
            else
            {
                token = ViewState["accessToken"].ToString();

            }

            xtoken = Convert.ToString(ViewState["demo-xToken"]);

            Url = ABHA_BaseAddress + "/profile/account/abha-card";
            body = string.Empty;
            inertLog = new InsertRequestLog();
            string req = inertLog.InsertReqLog(Convert.ToString(Session["entitycode"]), "CardGenerate", body, Convert.ToString(ViewState["aadno"]), Url);
            response = POstRequestABDMCardAPI(Url, xtoken, token);
            insertRespLog = new InsertRequestLog();
            insertRespLog.InsertResponseLog(req, Convert.ToString(Session["entitycode"]), "CardGenerate", response, Convert.ToString(ViewState["aadno"]), "1");

            string imreBase64Data = response;
            ViewState["imgABha"] = imreBase64Data;
            byte[] imageBytes = File.ReadAllBytes(imreBase64Data);
            string base64Image = Convert.ToBase64String(imageBytes);
            string imgDataURL = string.Format("data:image/png;base64,{0}", base64Image);
            imgABhACard.Src = imgDataURL;
            // SaveImage(imreBase64Data, txtABHAID.Value.Trim());
            ModalPopup_AbhaCardDOwnload.Visible = true;

        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Internal Server Error');", true);
        }
    }

    private void demoGetProfile()
    {
        string Url = string.Empty;
        string body = string.Empty;
        string response = string.Empty;
        string token = string.Empty;
        string xtoken = string.Empty;
        try
        {
            if (ViewState["accessToken"] == null)
            {
                token = getHeadersWithClientCredentials();
            }
            else
            {
                token = ViewState["accessToken"].ToString();

            }

            xtoken = Convert.ToString(ViewState["demo-xToken"]);

            Url = ABHA_BaseAddress + "/profile/account";
            body = string.Empty;
            inertLog = new InsertRequestLog();
            string req = inertLog.InsertReqLog(Convert.ToString(Session["entitycode"]), "GetProfile", body, Convert.ToString(ViewState["aadno"]), Url);
            response = POstRequestABDMCardAPI(Url, xtoken, token);
            insertRespLog = new InsertRequestLog();
            insertRespLog.InsertResponseLog(req, Convert.ToString(Session["entitycode"]), "GetProfile", response, Convert.ToString(ViewState["aadno"]), "1");

            DataSet ds = null;

            ds = ConvertJsonToDataSet(response);
            GridGetDemoProfile.DataSource = ds;
            GridGetDemoProfile.DataBind();
            GridGetDemoProfile.Visible = true;
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Internal Server Error');", true);
        }
    }

    public void SaveImage(string base64, string filename)
    {
        try
        {
            string dirPath = ABHAPath;
            string imgName = filename + ".png";

            byte[] imgByteArray = Convert.FromBase64String(base64);

            File.WriteAllBytes(dirPath + imgName, imgByteArray);

        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Internal Server Error');", true);
        }
    }

    private string getHeadersWithClientCredentials()
    {
        LoginAccess objlogin = new LoginAccess();
        try
        {
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            ASCIIEncoding encoding = new ASCIIEncoding();
            string BaseUrl = "https://dev.abdm.gov.in/gateway/v0.5/sessions";
            objlogin.clientId = Convert.ToString(ConfigurationManager.AppSettings["clientId"]); ;
            objlogin.clientSecret = Convert.ToString(ConfigurationManager.AppSettings["clientSecret"]);
            body = JsonConvert.SerializeObject(objlogin);
            response = POstRequestABDM(BaseUrl, body, "");
            DemAccessToken accessToken = JsonConvert.DeserializeObject<DemAccessToken>(response);
            accesstoken = accessToken.accessToken;
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Internal Server Error');", true);

        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Internal Server Error');", true);

        }
        finally
        {
            objlogin = null;
        }
        return accesstoken;
    }

    private string getADBMHeadersWithClientCredentials()
    {
        LoginAccess objlogin = new LoginAccess();
        try
        {
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            ASCIIEncoding encoding = new ASCIIEncoding();
            string BaseUrl = "https://dev.abdm.gov.in/gateway/v0.5/sessions";
            objlogin.clientId = Convert.ToString(ConfigurationManager.AppSettings["clientId"]); ;
            objlogin.clientSecret = Convert.ToString(ConfigurationManager.AppSettings["clientSecret"]);
            body = JsonConvert.SerializeObject(objlogin);
            response = POstRequestABDM(BaseUrl, body, "");
            DemAccessToken accessToken = JsonConvert.DeserializeObject<DemAccessToken>(response);
            accesstoken = accessToken.accessToken;
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Internal Server Error');", true);

        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Internal Server Error');", true);

        }
        finally
        {
            objlogin = null;
        }
        return accesstoken;
    }

    private string POstRequestABDM(string url, string postData, string token)
    {
        string result = string.Empty;
        WebResponse response;
        try
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "POST";
            if (token != string.Empty)
            {
                request.Headers.Add("Authorization", "Bearer " + token);
            }

            byte[] byteArray = Encoding.UTF8.GetBytes(postData);
            request.ContentType = "application/json";
            if (postData != string.Empty)
            {
                request.ContentLength = byteArray.Length;
                Stream dataStream = request.GetRequestStream();
                dataStream.Write(byteArray, 0, byteArray.Length);
                dataStream.Close();
            }
            else
            {
                request.ContentLength = 0;
            }

            response = request.GetResponse();

            using (Stream dataStream = response.GetResponseStream())
            {
                StreamReader reader = new StreamReader(dataStream);
                result = reader.ReadToEnd();

            }
            response.Close();

        }
        catch (WebException wex)
        {
            string Output = string.Empty;


            if (wex.Response != null)
            {
                using (var errorResponse = (HttpWebResponse)wex.Response)
                {
                    using (var reader = new StreamReader(errorResponse.GetResponseStream()))
                    {
                        string error = reader.ReadToEnd();
                        result = error;
                        Output = "Status Code:" + errorResponse.StatusCode + "|Errmsg:" + error;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Internal Server Error');", true);
        }

        finally
        {


        }
        return result;
    }

    private void clearABDMField()
    {
        txtMobileValidate.Text = string.Empty;
        txtABhAValidtae.Text = string.Empty;
        txtABHAID.Value = string.Empty;
        txtabhaAddress.Value = string.Empty;
        txtAbhaadress.Text = string.Empty;
        ViewState["resendA"] = null;
        ViewState["resendM"] = null;
        ViewState["resend"] = null;
        ViewState["alreadyabha"] = null;
        ViewState["resendc"] = null;
        ViewState["ValidaterequestId"] = null;
        ViewState["abha"] = null;
        ViewState["withabhanumber"] = null;
        ViewState["withmobile"] = null;
        ViewState["requestid"] = null;
        ViewState["x-Token"] = null;
        ViewState["alreadyabha"] = null;
        ViewState["accessToken"] = null;
        ViewState["abhaVerifiedName"] = null;
        ViewState["mobileno"] = null;
        ViewState["imgABha"] = null;
        ViewState["demo-xToken"] = null;
        Session["entitycode"] = null;
        txtABhAValidtae.Text = string.Empty;
        txtABhAValidtae1.Text = string.Empty;
        txtABhAValidtae2.Text = string.Empty;
        txtABhAValidtae3.Text = string.Empty;
        txtMobileno.Text = string.Empty;
        rblABHAValidate.ClearSelection();
        lblExhauseted.Text = string.Empty;
        lblExhauseted1.Text = string.Empty;
        lblExhauseted2.Text = string.Empty;

        // rbOTPOption.ClearSelection();
        //txtOTPValidate.Text = "";
        // hdnOtp.Value = "0";

    }

    protected void Button11_Click(object sender, EventArgs e)
    {
        ModalPopup_abhaValidate.Visible = false;
        rblABHAaadressAdharValidate.ClearSelection();
        rblABHAValidate.SelectedValue = "A";
        rblABHAaadressAdharValidate.SelectedValue = "AN";
        trAadharNo.Visible = false;
        trMobile.Visible = false;
        trMobileAddress.Visible = false;
        trAbha.Visible = false;
        trabhaadress.Visible = true;
        trAbhaAddNo.Visible = true;
        //rblABHAaadressAdharValidate.ClearSelection();
        clearABDMField();
    }
    protected void Button8_Click(object sender, EventArgs e)
    {
        ModalPopup_createoption.Visible = false;
        txtABHAID.Value = string.Empty;
        txtabhaAddress.Value = string.Empty;
        clearABDMField();
    }

    protected void Button10_Click(object sender, EventArgs e)
    {
        ModalPopup_demographicCreate.Visible = false;
        txtcreateDemoName.Text = string.Empty;
        txtCreateDemoAddress.Text = string.Empty;
        txtCreateDemoPIN.Text = string.Empty;
        ddlCraeteDEmoGender.SelectedIndex = 0;
        txtcreateDemoMobile.Text = string.Empty;
        txtCreateDemoDOB.Value = string.Empty;
        txtdemopatient.Value = string.Empty;
    }
    protected void Button_closeABhaCArd_Click(object sender, EventArgs e)
    {
        ModalPopup_AbhaCardDOwnload.Visible = false;
        //txtABHAID.Value = string.Empty;
        //txtabhaAddress.Value = string.Empty;
        GridGetProfile.Visible = true;
        GridViewAadhar.Visible = true;
        Btn_MapABHA.Visible = true;
        clearABDMField();
    }
    protected void BtnDemoclose_closeABhaCardDemo_Click(object sender, EventArgs e)
    {
        txtABHAID.Value = string.Empty;
        txtabhaAddress.Value = string.Empty;
        clearABDMField();
    }
    protected void btncancelabdm_Click(object sender, EventArgs e)
    {
        ModalPopup_CreateNew.Visible = false;
        clearABDMField();
    }
    protected void Button3_Click(object sender, EventArgs e)
    {
        ModalPopup_CreateStep2.Visible = false;
        clearABDMField();
        txtAdhar_ABDM_otp.Text = string.Empty;
        txtMobileno_otp.Text = string.Empty;
    }
    protected void Button6_Click(object sender, EventArgs e)
    {
        ModalPopup_createStep3.Visible = false;
        clearABDMField();
    }
    protected void Button7_Click(object sender, EventArgs e)
    {
        ModalPopup_CreateStep4.Visible = false;
        clearABDMField();
    }
    protected void Button5_Click(object sender, EventArgs e)
    {
        ModalPopup_CreateStep5.Visible = false;
        clearABDMField();
    }
    protected void btn_close_Click(object sender, EventArgs e)
    {
        ModalPop_ValidateMobile.Visible = false;
        clearABDMField();
    }

    //protected void btn_close3_Click(object sender, EventArgs e)
    //{
    //    ModalPopup_OTPoPTION.Visible = false;
    //    ViewState["resend"] = null;
    //    ViewState["alreadyabha"] = null;
    //    ViewState["resendc"] = null;
    //    txtABHAID.Value = string.Empty;
    //    txtabhaAddress.Value = string.Empty;
    //}


    #region Call ABDM Link


    private string POstRequestABDM_MobileOTPVerification(string url, string postData, string token)
    {
        string result = string.Empty;
        DateTime now = DateTime.UtcNow;
        Guid guid = Guid.NewGuid();
        string timestamp = now.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
        string requestId = guid.ToString();
        WebResponse response;
        try
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "POST";
            request.ContentType = "application/json";
            if (token != string.Empty)
            {
                request.Headers.Add("Authorization", "Bearer " + token);
                request.Headers.Add("TIMESTAMP", timestamp);
                request.Headers.Add("REQUEST-ID", requestId);
            }

            byte[] byteArray = Encoding.UTF8.GetBytes(postData);

            if (postData != string.Empty)
            {
                request.ContentLength = byteArray.Length;
                Stream dataStream = request.GetRequestStream();
                dataStream.Write(byteArray, 0, byteArray.Length);
                dataStream.Close();
            }
            else
            {
                request.ContentLength = 0;
            }

            response = request.GetResponse();

            using (Stream dataStream = response.GetResponseStream())
            {
                StreamReader reader = new StreamReader(dataStream);
                result = reader.ReadToEnd();

            }
            response.Close();

        }
        catch (WebException wex)
        {
            string Output = string.Empty;


            if (wex.Response != null)
            {
                using (var errorResponse = (HttpWebResponse)wex.Response)
                {
                    using (var reader = new StreamReader(errorResponse.GetResponseStream()))
                    {
                        string error = reader.ReadToEnd();
                        result = error;
                        Output = "Status Code:" + errorResponse.StatusCode + "|Errmsg:" + error;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Internal Server Error');", true);
        }

        finally
        {


        }
        return result;
    }

    private string POstRequestABDMSugesstionAPI(string url, string postData, string token)
    {
        string result = string.Empty;
        DateTime now = DateTime.UtcNow;
        Guid guid = Guid.NewGuid();
        string timestamp = now.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
        string requestId = guid.ToString();
        WebResponse response;
        try
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "GET";
            if (token != string.Empty)
            {
                request.Headers.Add("Transaction_id", postData);
                request.Headers.Add("REQUEST-ID", requestId);
                request.Headers.Add("TIMESTAMP", timestamp);
                request.Headers.Add("Authorization", "Bearer " + token);
            }

            response = request.GetResponse();

            using (Stream dataStream = response.GetResponseStream())
            {
                StreamReader reader = new StreamReader(dataStream);
                result = reader.ReadToEnd();
            }
            response.Close();

        }
        catch (WebException wex)
        {
            string Output = string.Empty;


            if (wex.Response != null)
            {
                using (var errorResponse = (HttpWebResponse)wex.Response)
                {
                    using (var reader = new StreamReader(errorResponse.GetResponseStream()))
                    {
                        string error = reader.ReadToEnd();
                        result = error;
                        Output = "Status Code:" + errorResponse.StatusCode + "|Errmsg:" + error;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Internal Server Error');", true);
        }

        finally
        {


        }
        return result;
    }

    private string POstRequestABDMGetProfileAPI(string url, string postData, string token)
    {

        string result = string.Empty;
        DateTime now = DateTime.UtcNow;
        Guid guid = Guid.NewGuid();
        string timestamp = now.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
        string requestId = guid.ToString();
        WebResponse response;

        try
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "GET";

            if (!string.IsNullOrEmpty(token))
            {
                request.Headers.Add("X-token", "Bearer " + postData);
                request.Headers.Add("Authorization", "Bearer " + token);
                request.Headers.Add("TIMESTAMP", timestamp);
                request.Headers.Add("REQUEST-ID", requestId);

            }

            response = request.GetResponse();

            using (Stream dataStream = response.GetResponseStream())
            {
                StreamReader reader = new StreamReader(dataStream);
                result = reader.ReadToEnd();
            }
            response.Close();

        }
        catch (WebException wex)
        {
            string Output = string.Empty;


            if (wex.Response != null)
            {
                using (var errorResponse = (HttpWebResponse)wex.Response)
                {
                    using (var reader = new StreamReader(errorResponse.GetResponseStream()))
                    {
                        string error = reader.ReadToEnd();
                        result = error;
                        Output = "Status Code:" + errorResponse.StatusCode + "|Errmsg:" + error;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Internal Server Error');", true);
        }

        finally
        {


        }
        return result;
    }

    private string POstRequestABDMGetMobileTokenAPI(string url, string postData, string token, string T_token)
    {
        string result = string.Empty;
        DateTime now = DateTime.UtcNow;
        Guid guid = Guid.NewGuid();
        string timestamp = now.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
        string requestId = guid.ToString();
        WebResponse response;
        try
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "POST";
            request.ContentType = "application/json";
            if (token != string.Empty)
            {
                request.Headers.Add("REQUEST-ID", requestId);
                request.Headers.Add("TIMESTAMP", timestamp);
                request.Headers.Add("Authorization", "Bearer " + token);
                request.Headers.Add("T-token", "Bearer " + T_token);
            }

            byte[] byteArray = Encoding.UTF8.GetBytes(postData);

            if (postData != string.Empty)
            {
                request.ContentLength = byteArray.Length;
                Stream dataStream = request.GetRequestStream();
                dataStream.Write(byteArray, 0, byteArray.Length);
                dataStream.Close();
            }
            else
            {
                request.ContentLength = 0;
            }

            response = request.GetResponse();

            using (Stream dataStream = response.GetResponseStream())
            {
                StreamReader reader = new StreamReader(dataStream);
                result = reader.ReadToEnd();

            }
            response.Close();

        }
        catch (WebException wex)
        {
            string Output = string.Empty;


            if (wex.Response != null)
            {
                using (var errorResponse = (HttpWebResponse)wex.Response)
                {
                    using (var reader = new StreamReader(errorResponse.GetResponseStream()))
                    {
                        string error = reader.ReadToEnd();
                        result = error;
                        Output = "Status Code:" + errorResponse.StatusCode + "|Errmsg:" + error;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Internal Server Error');", true);
        }

        finally
        {


        }
        return result;
    }

    private string POstRequestABDMCardAPI(string url, string postData, string token)
    {
        string result = string.Empty;
        DateTime now = DateTime.UtcNow;
        Guid guid = Guid.NewGuid();
        string timestamp = now.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
        string requestId = guid.ToString();
        WebResponse response;
        try
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "GET";

            if (!string.IsNullOrEmpty(token))
            {
                request.KeepAlive = false;
                request.Headers.Add("REQUEST-ID", requestId);
                request.Headers.Add("TIMESTAMP", timestamp);
                request.Headers.Add("X-token", "Bearer " + postData);
                request.Headers.Add("Authorization", "Bearer " + token);

            }

            using (response = request.GetResponse())
            {
                using (Stream responseStream = response.GetResponseStream())
                {
                    if (responseStream == null)
                    {
                        throw new Exception("No response stream received.");
                    }

                    // Check if the response is an image
                    if (response.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
                    {
                        // Save the image to a file
                        //string filePath = Path.Combine(HttpContext.Current.Server.MapPath("~/Images/"), "response_image.png");
                        string filePath = ABHAPath + txtABHAID.Value.Trim() + ".png";
                        using (FileStream fileStream = File.Create(filePath))
                        {
                            responseStream.CopyTo(fileStream);
                        }

                        result = filePath;
                    }
                    else
                    {
                        // Handle text-based responses as before
                        using (MemoryStream ms = new MemoryStream())
                        {
                            responseStream.CopyTo(ms);
                            result = Encoding.UTF8.GetString(ms.ToArray());
                        }
                    }
                }
            }

            response.Close();

        }
        catch (WebException wex)
        {
            string Output = string.Empty;


            if (wex.Response != null)
            {
                using (var errorResponse = (HttpWebResponse)wex.Response)
                {
                    using (var reader = new StreamReader(errorResponse.GetResponseStream()))
                    {
                        string error = reader.ReadToEnd();
                        result = error;
                        Output = "Status Code:" + errorResponse.StatusCode + "|Errmsg:" + error;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Internal Server Error');", true);
        }

        finally
        {

        }
        return result;
    }

    private string POstRequestABDMCardVerificationAPI(string url, string postData, string token, string abhanumber)
    {
        string result = string.Empty;
        DateTime now = DateTime.UtcNow;
        Guid guid = Guid.NewGuid();
        string timestamp = now.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
        string requestId = guid.ToString();
        WebResponse response;
        try
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "GET";

            if (!string.IsNullOrEmpty(token))
            {
                request.KeepAlive = false;
                request.Headers.Add("REQUEST-ID", requestId);
                request.Headers.Add("TIMESTAMP", timestamp);
                request.Headers.Add("X-token", "Bearer " + postData);
                request.Headers.Add("Authorization", "Bearer " + token);

            }

            using (response = request.GetResponse())
            {
                using (Stream responseStream = response.GetResponseStream())
                {
                    if (responseStream == null)
                    {
                        throw new Exception("No response stream received.");
                    }

                    // Check if the response is an image
                    if (response.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
                    {
                        // Save the image to a file
                        //string filePath = Path.Combine(HttpContext.Current.Server.MapPath("~/Images/"), "response_image.png");
                        string filePath = ABHAPath + abhanumber.Trim() + ".png";
                        using (FileStream fileStream = File.Create(filePath))
                        {
                            responseStream.CopyTo(fileStream);
                        }

                        result = filePath;
                    }
                    else
                    {
                        // Handle text-based responses as before
                        using (MemoryStream ms = new MemoryStream())
                        {
                            responseStream.CopyTo(ms);
                            result = Encoding.UTF8.GetString(ms.ToArray());
                        }
                    }
                }
            }

            response.Close();

        }
        catch (WebException wex)
        {
            string Output = string.Empty;


            if (wex.Response != null)
            {
                using (var errorResponse = (HttpWebResponse)wex.Response)
                {
                    using (var reader = new StreamReader(errorResponse.GetResponseStream()))
                    {
                        string error = reader.ReadToEnd();
                        result = error;
                        Output = "Status Code:" + errorResponse.StatusCode + "|Errmsg:" + error;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Internal Server Error');", true);
        }

        finally
        {

        }
        return result;
    }


    public string POstRequestCreationABDM(string url, string postData, string token)
    {
        DateTime now = DateTime.UtcNow;
        Guid guid = Guid.NewGuid();
        string timestamp = now.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
        string requestId = guid.ToString();

        string result = string.Empty;
        WebResponse response;
        try
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "POST";
            if (token != string.Empty)
            {
                request.Headers.Add("TIMESTAMP", timestamp);
                request.Headers.Add("REQUEST-ID", requestId);
                //request.Headers.Add("Content-Type", "application/json");                
                request.Headers.Add("Authorization", "Bearer " + token);
            }

            byte[] byteArray = Encoding.UTF8.GetBytes(postData);
            request.ContentType = "application/json";
            if (postData != string.Empty)
            {
                request.ContentLength = byteArray.Length;
                Stream dataStream = request.GetRequestStream();
                dataStream.Write(byteArray, 0, byteArray.Length);
                dataStream.Close();
            }
            else
            {
                request.ContentLength = 0;
            }

            response = request.GetResponse();

            using (Stream dataStream = response.GetResponseStream())
            {
                StreamReader reader = new StreamReader(dataStream);
                result = reader.ReadToEnd();

            }
            response.Close();

        }
        catch (WebException wex)
        {
            string Output = string.Empty;


            if (wex.Response != null)
            {
                using (var errorResponse = (HttpWebResponse)wex.Response)
                {
                    using (var reader = new StreamReader(errorResponse.GetResponseStream()))
                    {
                        string error = reader.ReadToEnd();
                        result = error;
                        Output = "Status Code:" + errorResponse.StatusCode + "|Errmsg:" + error;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Internal Server Error');", true);
        }

        finally
        {


        }
        return result;
    }

    public string POstRequestABHACreationABDM(string url, string postData, string token)
    {
        DateTime now = DateTime.UtcNow;
        Guid guid = Guid.NewGuid();
        string timestamp = now.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
        string requestId = guid.ToString();
        string benefitName = "TNCMCHIS"; // Replace with your benefit name         

        string result = string.Empty;
        WebResponse response;
        try
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "POST";
            if (token != string.Empty)
            {
                request.Headers.Add("TIMESTAMP", timestamp);
                request.Headers.Add("REQUEST-ID", requestId);
                //request.Headers.Add("Content-Type", "application/json");
                request.Headers.Add("Benefit-Name", benefitName);
                request.Headers.Add("Authorization", "Bearer " + token);
            }

            byte[] byteArray = Encoding.UTF8.GetBytes(postData);
            request.ContentType = "application/json";
            if (postData != string.Empty)
            {
                request.ContentLength = byteArray.Length;
                Stream dataStream = request.GetRequestStream();
                dataStream.Write(byteArray, 0, byteArray.Length);
                dataStream.Close();
            }
            else
            {
                request.ContentLength = 0;
            }

            response = request.GetResponse();

            using (Stream dataStream = response.GetResponseStream())
            {
                StreamReader reader = new StreamReader(dataStream);
                result = reader.ReadToEnd();

            }
            response.Close();

        }
        catch (WebException wex)
        {
            string Output = string.Empty;


            if (wex.Response != null)
            {
                using (var errorResponse = (HttpWebResponse)wex.Response)
                {
                    using (var reader = new StreamReader(errorResponse.GetResponseStream()))
                    {
                        string error = reader.ReadToEnd();
                        result = error;
                        Output = "Status Code:" + errorResponse.StatusCode + "|Errmsg:" + error;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Internal Server Error');", true);
        }

        finally
        {


        }
        return result;
    }


    public async Task<string> GetApiDataAsync(string aadhar)
    {
        try
        {
            demoaadhar objdemoaadhar = new demoaadhar();
            objdemoaadhar.AadharNo = aadhar;
            string jsonData = JsonConvert.SerializeObject(objdemoaadhar);

            HttpClient client = new HttpClient();
            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "http://192.168.1.36/TNABHA_API/api/Encryption");

            var content = new StringContent(jsonData, null, "application/json");
            request.Content = content;
            var response = await client.SendAsync(request);
            response.EnsureSuccessStatusCode();
            client.DefaultRequestHeaders.Accept.Clear();
            string responseBody = await response.Content.ReadAsStringAsync();
            return responseBody;
        }
        catch (HttpRequestException e)
        {
            return e.Message;
        }
    }

    public async Task<string> GetApiDataAsyncAadhar(string aadhar)
    {
        try
        {
            demoaadhar objdemoaadhar = new demoaadhar();
            objdemoaadhar.AadharNo = aadhar;
            string jsonData = JsonConvert.SerializeObject(objdemoaadhar);

            HttpClient client = new HttpClient();
            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "http://192.168.1.36/TNABHA_API/api/Encryption");

            var content = new StringContent(jsonData, null, "application/json");
            request.Content = content;
            var response = await client.SendAsync(request);
            response.EnsureSuccessStatusCode();
            string responseBody = await response.Content.ReadAsStringAsync();
            return responseBody;

        }
        catch (HttpRequestException e)
        {
            return e.Message;
        }
    }

    #endregion
    protected void rblABHAaadressAdharValidate_SelectedIndexChanged(object sender, EventArgs e)
    {
        string selectedValue = rblABHAaadressAdharValidate.SelectedValue;

        if (selectedValue == "AN") //abha number
        {
            trabhaadress.Visible = true;  // Show ABHA Number
            trAbha.Visible = false; // Hide ABHA Address
            trMobile.Visible = false;     // Hide Aadhaar Number
            trMobileAddress.Visible = false; //Hide Mobile Number

            txtAbhaadress.Text = string.Empty;
            txtMobileValidate.Text = string.Empty;
            rblABHAValidate.ClearSelection();
            trAbhaAddNo.Visible = true;
            trAadharNo.Visible = false;
            txtMobileno.Text = string.Empty;
        }
        else if (selectedValue == "AA") //abha adress
        {
            trabhaadress.Visible = false;  // Hide ABHA Number
            trAbha.Visible = true;  // Show ABHA Address
            trMobile.Visible = false;     // Hide Aadhaar Number
            trMobileAddress.Visible = false; //Hide Mobile Number

            txtABhAValidtae.Text = string.Empty;
            txtABhAValidtae1.Text = string.Empty;
            txtABhAValidtae2.Text = string.Empty;
            txtABhAValidtae3.Text = string.Empty;
            txtMobileValidate.Text = string.Empty;
            txtMobileno.Text = string.Empty;
            rblABHAValidate.ClearSelection();
            trAbhaAddNo.Visible = true;
            trAadharNo.Visible = false;
        }
        else if (selectedValue == "AD") // Aadhar Number
        {
            trabhaadress.Visible = false;  // Hide ABHA Number
            trAbha.Visible = false; // Hide ABHA Address
            trMobileAddress.Visible = false; //Hide Mobile Number
            trMobile.Visible = true;      // Show Aadhaar Number

            txtAbhaadress.Text = string.Empty;
            txtABhAValidtae.Text = string.Empty;
            txtABhAValidtae1.Text = string.Empty;
            txtABhAValidtae2.Text = string.Empty;
            txtABhAValidtae3.Text = string.Empty;
            txtMobileno.Text = string.Empty;
            trAbhaAddNo.Visible = false;
            trAadharNo.Visible = true;
        }

        else if (selectedValue == "MOB") // Mobile Number
        {


            trabhaadress.Visible = false;  // Hide ABHA Number
            trAbha.Visible = false; // Hide ABHA Address
            trMobileAddress.Visible = true; //Show Mobile Number
            trMobile.Visible = false; // Hide Aadhaar Number

            trAbhaAddNo.Visible = false;
            trAadharNo.Visible = false;
        }
    }

    protected void btnvalidateAadharOTPContinue_Click(object sender, EventArgs e)
    {
        string mobile_verified = string.Empty;
        string token = string.Empty;
        string message = string.Empty;
        string Abhaddress = string.Empty;
        string AbhaId = string.Empty;
        ABHAMobileOTPVerificationAadhar verifyOTP_2 = new ABHAMobileOTPVerificationAadhar();
        try
        {
            if (ViewState["accessToken"] != null)
            {
                token = ViewState["accessToken"].ToString();
            }
            else
            {
                token = getHeadersWithClientCredentials();
            }


            Task<string> responseTask = GetApiDataAsyncAadhar(txtAadharOTPValidate.Text.Trim());
            string aadharEncryptOTP = responseTask.Result;

            ABHAMobileOTPVerificationAadhar data = new ABHAMobileOTPVerificationAadhar
            {
                scope = new string[] { "abha-login", "aadhaar-verify" },
                authData = new ABHAMobileAuth
                {
                    authMethods = new string[] { "otp" },
                    otp = new AbhaMobileotp
                    {
                        txnId = ViewState["ValidateaadharrequestId"].ToString(),
                        otpValue = aadharEncryptOTP
                    }
                }
            };


            Url = "https://abhasbx.abdm.gov.in/abha/api/v3/profile/login/verify";
            body = JsonConvert.SerializeObject(data, Newtonsoft.Json.Formatting.Indented);
            inertLog = new InsertRequestLog();
            string req = inertLog.InsertReqLog(Convert.ToString(Session["entitycode"]), "OtpVerification", body, Convert.ToString(ViewState["aadno"]), Url);
            response = POstRequestABDM_MobileOTPVerification(Url, body, token);
            insertRespLog = new InsertRequestLog();
            AccountOTPVerification APIResponse_2 = JsonConvert.DeserializeObject<AccountOTPVerification>(response);
            message = APIResponse_2.Message;
            mobile_verified = message;

            txtAadharOTPValidate.Text = string.Empty;

            string otpValue = APIResponse_2.OtpValue;

            if (otpValue != null)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + otpValue + "');", true);

                int resendotpvalue = Convert.ToInt16(ViewState["resendAN"]);
                if (resendotpvalue < 3)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "StartResendTimer", "valAadharResendTimerOTP();", true);
                }
            }

            else if (message == null)
            {
                messageCreation = APIResponse_2.error.message;
            }

            if (messageCreation == null)
            {
                if (message.Equals("OTP verified successfully"))
                {
                    insertRespLog.InsertResponseLog(req, Convert.ToString(Session["entitycode"]), "Create", response, Convert.ToString(ViewState["aadno"]), "1");
                    try
                    {
                        ModalPop_ValidateAadharOTP.Visible = false;
                        ModalPopup_AbhaCardDOwnload.Visible = true;

                        string xtoken = APIResponse_2.token;
                        ViewState["x-Token"] = xtoken;

                        if (APIResponse_2.accounts != null && APIResponse_2.accounts.Count > 0)
                        {
                            txtABHAID.Value = APIResponse_2.accounts[0].ABHANumber;
                            txtabhaAddress.Value = APIResponse_2.accounts[0].PreferredAbhaAddress;
                        }


                        generateabhaCard();
                        GetProfile();
                        txtAadharOTPValidate.Text = string.Empty;
                        ViewState["resendAN"] = null;
                    }
                    catch (Exception ex)
                    {
                        message = "Internal Server Error";
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + ex.Message + "');", true);
                        ViewState["resendAN"] = null;
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + message + "');", true);
                    int resendotpvalue = Convert.ToInt16(ViewState["resendAN"]);
                    if (resendotpvalue < 3)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "StartResendTimer", "valAadharResendTimerOTP();", true);
                    }
                }
            }
            else
            {
                insertRespLog.InsertResponseLog(req, Convert.ToString(Session["entitycode"]), "Create", response, Convert.ToString(ViewState["aadno"]), "0");
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + messageCreation + "');", true);
                ViewState["resendAN"] = null;
                if (messageCreation.Equals("No ABHA user registered with this Aadhaar number."))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "StartResendTimer1", "valAadharAbhaCreation();", true);
                    btnvalidateAadharOTPContinue.Visible = false;
                }
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Internal Server Error..' );", true);
            ViewState["resendAN"] = null;
        }
        finally
        {
            verifyOTP_2 = null;
        }
    }

    protected void btnstep5Resend_Click(object sender, EventArgs e)
    {
        aadharnumberotp();
        txtAadharOTPValidate.Text = string.Empty;
    }
    protected void btn_close4_Click(object sender, EventArgs e)
    {
        ModalPop_ValidateAadharOTP.Visible = false;
        clearABDMField();
        ViewState["resendAN"] = null;
    }

    protected void btnstep6Resend_Click(object sender, EventArgs e)
    {
        string aadhar = Convert.ToString(ViewState["abha"]);
        string abhaAddress = Convert.ToString(ViewState["abhaadress"]);
        string abhano = Convert.ToString(ViewState["abhaId"]);

        if (aadhar == "ANO")
        {
            abhaAdressAbbnootp(abhano);
            txtAbhaAddOTPValidate.Text = string.Empty;
        }
        else if (aadhar == "MO")
        {
            AbhaAdressaadharotp(abhaAddress);
            txtAbhaAddOTPValidate.Text = string.Empty;
        }
    }

    /// <summary>
    /// ABHAAdress ABHAno OTPVerfication
    /// </summary>
    private void ABHAAdressABHAnoOTPVerfication()
    {
        string mobile_verified = string.Empty;
        string token = string.Empty;
        string message = string.Empty;
        string Abhaddress = string.Empty;
        string AbhaId = string.Empty;

        try
        {
            if (ViewState["accessToken"] != null)
            {
                token = ViewState["accessToken"].ToString();
            }
            else
            {
                token = getHeadersWithClientCredentials();
            }


            Task<string> responseTask = GetApiDataAsync(txtAbhaAddOTPValidate.Text.Trim());
            string aadharEncrypt = responseTask.Result;
            string ANValidaterequestId = Convert.ToString(ViewState["ANValidaterequestId"]);

            ABHAMobileOTPVerification data = new ABHAMobileOTPVerification
            {
                scope = new string[]
                {
                        "abha-login",
                        "mobile-verify"
                },
                authData = new ABHAMobileAuth
                {
                    authMethods = new string[]
                    {
                            "otp"
                    },
                    otp = new AbhaMobileotp
                    {
                        txnId = ANValidaterequestId,
                        otpValue = aadharEncrypt
                    }
                }
            };

            /*   ABHAMobileOTPVerification data = new ABHAMobileOTPVerification
               {
                   scope = new string[] 
                   { 
                       "abha-address-login", 
                       "mobile-verify" 
                   },
                   authData = new ABHAMobileAuth
                   {
                       authMethods = new string[] 
                       { 
                           "otp" 
                       },
                       otp = new AbhaMobileotp
                       {
                           txnId = ANValidaterequestId,
                           otpValue = aadharEncrypt
                       }
                   }
               };


                Url = "https://abhasbx.abdm.gov.in/abha/api/v3/phr/web/login/abha/verify";
               body = JsonConvert.SerializeObject(data);
               inertLog = new InsertRequestLog();
               string req = inertLog.InsertReqLog(Convert.ToString(Session["entitycode"]), "OtpVerification", body, Convert.ToString(ViewState["aadno"]), Url);
               response = POstRequestABDM_MobileOTPVerification(Url, body, token);
               insertRespLog = new InsertRequestLog();
               ABHAAdressOTPVerification APIResponse_2 = JsonConvert.DeserializeObject<ABHAAdressOTPVerification>(response);
               message = APIResponse_2.Message;
               mobile_verified = message;
 if (message == null)
               {
                   messageCreation = APIResponse_2.error.message;
               }

               if (messageCreation == null)
               {
                   if (message.Equals("OTP verified successfully"))
                   {
                       insertRespLog.InsertResponseLog(req, Convert.ToString(Session["entitycode"]), "Create", response, Convert.ToString(ViewState["aadno"]), "1");
                       try
                       {
                           ModalPop_ValidateAbhaAddOTP.Visible = false;
                           ModalPopup_AbhaCardDOwnload.Visible = true;

                           string xtoken = APIResponse_2.Tokens.token;
                           ViewState["x-Token"] = xtoken;
                           if (APIResponse_2.Users[0].AbhaAddress != null && APIResponse_2.Users.Count > 0)
                           {
                               txtABHAID.Value = APIResponse_2.Users[0].AbhaNumber;
                               txtabhaAddress.Value = APIResponse_2.Users[0].AbhaAddress;
                           }                              
                           //abhaadressgenerateabhaCard();
                           //GetABHAAddressAadharProfile();
                           txtAbhaAddOTPValidate.Text = string.Empty;
                           ViewState["resendANO"] = null;
                       }
                       catch (Exception ex)
                       {
                           message = "Internal Server Error";
                           ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + ex.Message + "');", true);
                           ViewState["resendANO"] = null;
                       }
                   }
                   else
                   {
                       ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + message + "');", true);
                       int resendotpvalue = Convert.ToInt16(ViewState["resendANO"]);
                       if (resendotpvalue < 3)
                       {
                           ScriptManager.RegisterStartupScript(this, this.GetType(), "StartResendTimer", "valAbhaAdressResendTimerOTP();", true);
                       }
                   }
               }
               else
               {
                   insertRespLog.InsertResponseLog(req, Convert.ToString(Session["entitycode"]), "Create", response, Convert.ToString(ViewState["aadno"]), "0");
                   ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + messageCreation + "');", true);
                   ViewState["resendANO"] = null;
               }*/



            Url = "https://abhasbx.abdm.gov.in/abha/api/v3/profile/login/verify";
            body = JsonConvert.SerializeObject(data);
            inertLog = new InsertRequestLog();
            string req = inertLog.InsertReqLog(Convert.ToString(Session["entitycode"]), "OtpVerification", body, Convert.ToString(ViewState["aadno"]), Url);
            response = POstRequestABDM_MobileOTPVerification(Url, body, token);
            insertRespLog = new InsertRequestLog();
            AccountOTPVerification APIResponse_2 = JsonConvert.DeserializeObject<AccountOTPVerification>(response);
            message = APIResponse_2.Message;
            mobile_verified = message;

            //string otpValue = APIResponse_2.message;

            //if (otpValue != null)
            //{
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + otpValue + "');", true);

            //    int resendotpvalue = Convert.ToInt16(ViewState["resendANO"]);
            //    if (resendotpvalue < 3)
            //    {
            //        ScriptManager.RegisterStartupScript(this, this.GetType(), "StartResendTimer", "valAbhaAdressResendTimerOTP();", true);
            //    }
            //}

            if (message == null)
            {
                messageCreation = APIResponse_2.error.message;
            }

            if (messageCreation == null)
            {
                if (message.Equals("OTP verified successfully"))
                {
                    insertRespLog.InsertResponseLog(req, Convert.ToString(Session["entitycode"]), "Create", response, Convert.ToString(ViewState["aadno"]), "1");
                    try
                    {
                        ModalPop_ValidateAbhaAddOTP.Visible = false;
                        ModalPopup_AbhaCardDOwnload.Visible = true;

                        string xtoken = APIResponse_2.token;
                        ViewState["x-Token"] = xtoken;

                        if (APIResponse_2.accounts != null && APIResponse_2.accounts.Count > 0)
                        {
                            txtABHAID.Value = APIResponse_2.accounts[0].ABHANumber;
                            txtabhaAddress.Value = APIResponse_2.accounts[0].PreferredAbhaAddress;
                        }

                        generateabhaCard();
                        GetProfile();
                        txtAbhaAddOTPValidate.Text = string.Empty;
                        ViewState["resendANO"] = null;
                    }
                    catch (Exception ex)
                    {
                        message = "Internal Server Error";
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + ex.Message + "');", true);
                        ViewState["resendANO"] = null;
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + message + "');", true);
                    int resendotpvalue = Convert.ToInt16(ViewState["resendANO"]);
                    if (resendotpvalue < 3)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "StartResendTimer", "valAbhaAdressResendTimerOTP();", true);
                    }
                }
            }
            else
            {
                insertRespLog.InsertResponseLog(req, Convert.ToString(Session["entitycode"]), "Create", response, Convert.ToString(ViewState["aadno"]), "0");
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + messageCreation + "');", true);
                ViewState["resendANO"] = null;
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Internal Server Error' );", true);
            ViewState["resendANO"] = null;
        }
        finally
        {
            // verifyOTP_2 = null;
        }
    }

    /// <summary>
    /// ABHAAdress Aadhaar OTPVerfication
    /// </summary>
    private void ABHAAdressAadhaarOTPVerfication()
    {
        string mobile_verified = string.Empty;
        string token = string.Empty;
        string message = string.Empty;
        string Abhaddress = string.Empty;
        string AbhaId = string.Empty;
        // ABHAMobileOTPVerificationAadhar verifyOTP_2 = new ABHAMobileOTPVerificationAadhar();
        try
        {
            if (ViewState["accessToken"] != null)
            {
                token = ViewState["accessToken"].ToString();
            }
            else
            {
                token = getHeadersWithClientCredentials();
            }

            string otp = txtAbhaAddOTPValidate.Text.Trim();

            Task<string> responseTask = GetApiDataAsync(otp);
            string aadharEncrypt = responseTask.Result;

            //ABHAMobileOTPVerification data = new ABHAMobileOTPVerification
            //{
            //    scope = new string[] {  "abha-login", 
            //                            "aadhaar-verify"  
            //    },

            //    authData = new ABHAMobileAuth
            //    {
            //        authMethods = new string[] { "otp" },
            //        otp = new AbhaMobileotp
            //        {
            //            txnId = ViewState["AAValidaterequestId"].ToString(),
            //            otpValue = aadharEncrypt
            //        }
            //    }
            //};

            ABHAMobileOTPVerification data = new ABHAMobileOTPVerification
            {
                scope = new string[] { "abha-address-login", "aadhaar-verify" },

                authData = new ABHAMobileAuth
                {
                    authMethods = new string[] { "otp" },
                    otp = new AbhaMobileotp
                    {
                        txnId = ViewState["AAValidaterequestId"].ToString(),
                        otpValue = aadharEncrypt
                    }
                }
            };

            // Url = "https://abhasbx.abdm.gov.in/abha/api/v3/profile/login/verify";

            Url = ABHA_BaseAddress + "/phr/web/login/abha/verify";
            body = JsonConvert.SerializeObject(data, Newtonsoft.Json.Formatting.Indented);
            inertLog = new InsertRequestLog();
            string req = inertLog.InsertReqLog(Convert.ToString(Session["entitycode"]), "OtpVerification", body, Convert.ToString(ViewState["aadno"]), Url);
            response = POstRequestABDM_MobileOTPVerification(Url, body, token);
            insertRespLog = new InsertRequestLog();
            ABHAAdressOTPVerification APIResponse_2 = JsonConvert.DeserializeObject<ABHAAdressOTPVerification>(response);
            message = APIResponse_2.Message;
            mobile_verified = message;

            //string otpValue = APIResponse_2.OtpValue;

            //if (otpValue != null)
            //{
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + otpValue + "');", true);

            //    int resendotpvalue = Convert.ToInt16(ViewState["resendMO"]);
            //    if (resendotpvalue < 3)
            //    {
            //        ScriptManager.RegisterStartupScript(this, this.GetType(), "StartResendTimer", "valAbhaAdressResendTimerOTP();", true);
            //    }
            //}

            if (message == null)
            {
                messageCreation = APIResponse_2.error.message;
            }

            if (messageCreation == null)
            {
                if (message.Equals("OTP verified successfully"))
                {
                    insertRespLog.InsertResponseLog(req, Convert.ToString(Session["entitycode"]), "Create", response, Convert.ToString(ViewState["aadno"]), "1");
                    try
                    {
                        ModalPop_ValidateAbhaAddOTP.Visible = false;
                        ModalPopup_AbhaCardDOwnload.Visible = true;

                        string xtoken = APIResponse_2.Tokens.token;
                        ViewState["x-Token"] = xtoken;

                        if (APIResponse_2.Users[0].AbhaAddress != null && APIResponse_2.Users.Count > 0)
                        {
                            txtABHAID.Value = APIResponse_2.Users[0].AbhaNumber;
                            txtabhaAddress.Value = APIResponse_2.Users[0].AbhaAddress;
                        }

                        // generateabhaCard();
                        abhaadressgenerateabhaCard();
                        GetABHAAddressAadharProfile();
                        txtAbhaAddOTPValidate.Text = string.Empty;
                        ViewState["resendMO"] = null;
                    }
                    catch (Exception ex)
                    {
                        message = "Internal Server Error1";
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + ex.Message + "');", true);
                        ViewState["resendMO"] = null;
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + message + "');", true);
                    int resendotpvalue = Convert.ToInt16(ViewState["resendMO"]);
                    if (resendotpvalue < 3)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "StartResendTimer", "valAbhaAdressResendTimerOTP();", true);
                    }
                }
            }
            else
            {
                insertRespLog.InsertResponseLog(req, Convert.ToString(Session["entitycode"]), "Create", response, Convert.ToString(ViewState["aadno"]), "0");
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + messageCreation + "');", true);
                ViewState["resendMO"] = null;
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Internal Server Error..' );", true);
            ViewState["resendMO"] = null;
        }
        finally
        {
            // verifyOTP_2 = null;
        }
    }

    protected void btnvalidateAbhaAddressOTPContinue_Click(object sender, EventArgs e)
    {
        string abhaverficationotp = Convert.ToString(ViewState["abha"]);

        if (abhaverficationotp == "ANO")
        {
            ABHAAdressABHAnoOTPVerfication();
            txtAbhaAddOTPValidate.Text = string.Empty;
        }
        else if (abhaverficationotp == "MO")
        {
            ABHAAdressAadhaarOTPVerfication();
            txtAbhaAddOTPValidate.Text = string.Empty;
        }
    }
    protected void btn_close5_Click(object sender, EventArgs e)
    {
        ModalPop_ValidateAbhaAddOTP.Visible = false;
        ViewState["resendANO"] = null;
        ViewState["resendMO"] = null;
        clearABDMField();
    }
    protected void btn_close_Click1(object sender, EventArgs e)
    {
        ModalPop_ValidateMobile.Visible = false;
        clearABDMField();
    }
    //protected void lnkAbhaCreation_Click(object sender, EventArgs e)
    //{
    //    ModalPop_ValidateAadharOTP.Visible = false;
    //}
    protected void btnvalidateMobileNumberOTPContinue_Click(object sender, EventArgs e)
    {
        string mobile_verified = string.Empty;
        string token = string.Empty;
        string message = string.Empty;
        string Abhaddress = string.Empty;
        string AbhaId = string.Empty;

        try
        {
            if (ViewState["accessToken"] != null)
            {
                token = ViewState["accessToken"].ToString();
            }
            else
            {
                token = getHeadersWithClientCredentials();
            }

            Task<string> responseTask = GetApiDataAsync(txtMobileNumberOTPValidate.Text.Trim());
            string aadharEncrypt = responseTask.Result;

            ABHAMobileOTPVerification data = new ABHAMobileOTPVerification
            {
                scope = new string[] { "abha-login", "mobile-verify" },
                authData = new ABHAMobileAuth
                {
                    authMethods = new string[] { "otp" },
                    otp = new AbhaMobileotp
                    {
                        txnId = ViewState["ValidateMobrequestId"].ToString(),
                        otpValue = aadharEncrypt
                    }
                }
            };


            Url = "https://abhasbx.abdm.gov.in/abha/api/v3/profile/login/verify";
            body = JsonConvert.SerializeObject(data);
            inertLog = new InsertRequestLog();
            string req = inertLog.InsertReqLog(Convert.ToString(Session["entitycode"]), "MobileOtpVerification", body, Convert.ToString(ViewState["aadno"]), Url);
            response = POstRequestABDM_MobileOTPVerification(Url, body, token);
            insertRespLog = new InsertRequestLog();
            AccountOTPVerification APIResponse_2 = JsonConvert.DeserializeObject<AccountOTPVerification>(response);
            message = APIResponse_2.Message;
            mobile_verified = message;

            txtMobileNumberOTPValidate.Text = string.Empty;

            string otpValue = APIResponse_2.OtpValue;

            if (otpValue != null)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + otpValue + "');", true);

                int resendotpvalue = Convert.ToInt16(ViewState["resendMob"]);
                if (resendotpvalue < 3)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "StartResendTimer", "valResendTimerMobOTP();", true);
                }
            }

            else if (message == null)
            {
                messageCreation = APIResponse_2.error.message;
            }

            if (messageCreation == null)
            {
                if (message.Equals("OTP verified successfully"))
                {
                    insertRespLog.InsertResponseLog(req, Convert.ToString(Session["entitycode"]), "Create", response, Convert.ToString(ViewState["aadno"]), "1");
                    try
                    {
                        ModalPop_ValidateMobileOTP.Visible = false;
                        ModalPopup_AbhaCardDOwnload.Visible = true;


                        if (APIResponse_2.accounts != null && APIResponse_2.accounts.Count > 0)
                        {
                            txtABHAID.Value = APIResponse_2.accounts[0].ABHANumber;
                            txtabhaAddress.Value = APIResponse_2.accounts[0].PreferredAbhaAddress;
                            string Ttoken = APIResponse_2.token;

                            // string AbhaNo = new string(txtABHAID.Value.Where(char.IsDigit).ToArray()); // special charater removed
                            string AbhaNo = APIResponse_2.accounts[0].ABHANumber;
                            string Ob_txtId = APIResponse_2.TxnId;

                            //Task<string> Mobileabhanumber = GetApiDataAsync(AbhaNo);
                            //string AbhaNumberEncrypt = Mobileabhanumber.Result;

                            MobileGetToken Mdat = new MobileGetToken
                            {
                                ABHANumber = AbhaNo,
                                txnId = Ob_txtId
                            };

                            token = getHeadersWithClientCredentials();

                            Url = "https://abhasbx.abdm.gov.in/abha/api/v3/profile/login/verify/user";
                            body = JsonConvert.SerializeObject(Mdat, Newtonsoft.Json.Formatting.Indented);
                            inertLog = new InsertRequestLog();
                            string Mreq = inertLog.InsertReqLog(Convert.ToString(Session["entitycode"]), "MobileOtpVerification", body, Convert.ToString(ViewState["aadno"]), Url);
                            response = POstRequestABDMGetMobileTokenAPI(Url, body, token, Ttoken);
                            MobileTokenResponse MobTokenAPIResponse = JsonConvert.DeserializeObject<MobileTokenResponse>(response);

                            string GetToken = MobTokenAPIResponse.token;

                            if (GetToken != null)
                            {
                                string Xtoken = GetToken;
                                ViewState["x-Token"] = Xtoken;
                                generateabhaCard();
                                GetProfile();
                            }

                        }

                        txtOTPValidate.Text = string.Empty;
                        ViewState["resendMob"] = null;
                    }
                    catch (Exception ex)
                    {
                        message = "Internal Server Error";
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + ex.Message + "');", true);
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + message + "');", true);
                    int resendotpvalue = Convert.ToInt16(ViewState["resendMob"]);
                    if (resendotpvalue < 3)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "StartResendTimer", "valResendTimerMobOTP();", true);
                    }
                }
            }
            else
            {
                insertRespLog.InsertResponseLog(req, Convert.ToString(Session["entitycode"]), "Create", response, Convert.ToString(ViewState["aadno"]), "0");
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + messageCreation + "');", true);
                ViewState["resendMob"] = null;
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Internal Server Error..' );", true);
        }
        finally
        {

        }
    }

    protected void btnstep7Resend_Click(object sender, EventArgs e)
    {
        Mobilenumberotp();
        txtMobileno.Text = string.Empty;
    }
    protected void btn_close6_Click(object sender, EventArgs e)
    {
        ModalPop_ValidateMobileOTP.Visible = false;
        ViewState["resendMob"] = null;
        clearABDMField();
    }

    protected void Btn_MemberPage_Click(object sender, EventArgs e)
    {
        string reDirectURL = string.Empty;
        reDirectURL = QueryStringModule.Encrypt("../Payer/PayerNewMember.aspx?type=V");
        Response.Redirect(reDirectURL, false);
    }

    protected void Btn_MapABHA_Click(object sender, EventArgs e)
    {
        if (Request.QueryString["EID"] != null)
        {
            string strEnrollmentID = QueryStringModule.DecryptParam("type", Convert.ToString(Request.QueryString["EID"]));
        }
    }
}