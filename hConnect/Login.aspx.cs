using System;
using System.Data;
using System.Web;
using System.Text;
using Encrypt;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Collections.Generic;
using System.Web.UI.HtmlControls;
using RN.CLAIM_MODEL;
using RN.CLAIM_COMMON;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Timers;

public partial class LoginPPN_BIS : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    readonly string defaultlogo = "../NewUI_V4/img/Logo.png";
    readonly string defaultStyle = "../NewUI_V4/css/bootstrap.css";
    readonly int w0 = 150;
    readonly UploadLogoStyleBAL objUploadLogo = new UploadLogoStyleBAL();
    readonly NewEntityBAL objNewEntity = new NewEntityBAL();
    readonly HelperBAL objhelper = new HelperBAL();
    //logindetails objlogin = null;
    readonly UserBAL objuser = new UserBAL();
    readonly GroupDivisionMasterBAL objgroup = new GroupDivisionMasterBAL();
    //ProfileBAL objprofileBAL = new ProfileBAL(); //added by karthi on 21/05/2014
    readonly string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    //string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    //UserBAL objUserBAL = new UserBAL();
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();

    readonly BIS_Login_Model objModel_BISLogin = new BIS_Login_Model();
    readonly Login_BIS objComm_BISLogin = new Login_BIS();
    private static System.Timers.Timer timer;
    private static int countdown = 60;
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            Div_OTP_Timer.InnerHtml = "";
            if (!IsPostBack)
            {
                Button BtnSearch = (Button)Page.FindControl("BtnSearch");
                TextBox TextSearchBox = (TextBox)Page.FindControl("TextSearchBox");
                //btn_Generate.Text = "Send OTP";
                if (BtnSearch != null)
                {
                    BtnSearch.Attributes.Add("OnClick", "javascript:return validateSearchinput(TextSearchBox);");
                    TextSearchBox.Attributes.Add("Onfocus", "javascript:Reset_TextBoxes(txtusername,txtpassword);");
                }
                Session["tpaZone"] = "";
                Session["msg"] = "";
                ClearAllSessions();
                FillCapctha();
                if (Request.QueryString["UIentitycode"] != null)
                {
                    string entitycode = Request.QueryString["UIentitycode"].ToString().Trim();
                    string DPentitycode = QueryStringModule.DecryptParam("UIentitycode", Request.QueryString["UIentitycode"].ToString().Trim());
                    if ((DPentitycode.Length > 3) && (DPentitycode.Length < 30))
                    {
                        if (objhelper.CheckBlackList(DPentitycode))
                        {
                            hconlogo.Src = defaultlogo;
                            hconlogo_mobile.Src = defaultlogo;
                        }
                        else
                        {
                            string a_newempanel_HRef = "../HospEmpanel/Stage1.aspx?payercode=" + entitycode;
                            if (Request.QueryString["payerschemecode"] != null)
                            {
                                string payerschemecode = Convert.ToString(Request.QueryString["payerschemecode"]);
                                a_newempanel_HRef = a_newempanel_HRef + "&payerschemecode=" + payerschemecode;
                            }

                            objUploadLogo.GetEntityLogoAndStyle(DPentitycode);
                            if (Session["logo"].ToString().Length > 3)
                            {
                                string imageloc = Server.MapPath("~/images_hcon") + "/" + Session["logo"].ToString();
                                if (File.Exists(imageloc))
                                {
                                    hconlogo.Src = "../images_hcon/" + Session["logo"].ToString();
                                    hconlogo_mobile.Src = "../images_hcon/" + Session["logo"].ToString();
                                    System.Drawing.Image Image1 = System.Drawing.Image.FromFile(imageloc);

                                    double h1 = Image1.PhysicalDimension.Height;
                                    double w1 = Image1.PhysicalDimension.Width;

                                    double ratio = h1 / w1;

                                    if (w1 > w0)
                                    {
                                        w1 = w0;
                                        h1 = ratio * w0;
                                    }
                                    if (h1 > w0)
                                    {
                                        h1 = w0;
                                        w1 = 1 / ratio * w0;
                                    }

                                    hconlogo.Width = Convert.ToInt32(w1);
                                    hconlogo.Height = Convert.ToInt32(h1);
                                }
                                else
                                {
                                    hconlogo.Src = defaultlogo;
                                    hconlogo_mobile.Src = defaultlogo;
                                }

                            }
                            else
                            {
                                hconlogo.Src = defaultlogo;
                                hconlogo_mobile.Src = defaultlogo;
                            }
                        }
                    }
                    else
                    {
                        hconlogo.Src = defaultlogo;
                        hconlogo_mobile.Src = defaultlogo;

                    }
                }
                else
                {
                    if (Session["logo"] != null)
                    {
                        hconlogo.Src = "../images_hcon/" + Session["logo"].ToString();
                        hconlogo_mobile.Src = "../images_hcon/" + Session["logo"].ToString();
                    }
                    else
                    {
                        hconlogo.Src = defaultlogo;
                        hconlogo_mobile.Src = defaultlogo;
                    }

                }
                //txtusername.Value = String.Empty;
                //txtpassword.Value = String.Empty;
                //txtusername.Attributes.Remove("readonly");
                //txtpassword.Attributes.Remove("readonly");
                //PageControls_Decode();
            }
            
        }
        catch (HttpException ex)
        {
            LBLMessage.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            LBLMessage.Text = "There seems to be an Exception." + ex.ToString();
        }

    }
    private void ClearAllSessions()
    {
        if (Session["tpaZone"] != null)
            Session.Remove("tpaZone");
        if (Session["msg"] != null)
            Session.Remove("msg");
        if (Session["LastLoginTime"] != null)
            Session.Remove("LastLoginTime");
        if (Session["userName"] != null)
            Session.Remove("userName");
        if (Session["userRole"] != null)
            Session.Remove("userRole");
        if (Session["userid"] != null)
            Session.Remove("userid");
        if (Session["entitycode"] != null)
            Session.Remove("entitycode");
        if (Session["entitytype"] != null)
            Session.Remove("entitytype");
        if (Session["getview"] != null)
            Session.Remove("getview");
        if (Session["HsName"] != null)
            Session.Remove("HsName");
        if (Session["entityName"] != null)
            Session.Remove("entityName");
        if (Session["currentlogintime"] != null)
            Session.Remove("currentlogintime");
        if (Session["district"] != null)
            Session.Remove("district");
        //if (Session[""] != null)
        //    Session.Remove("");
    }
    void FillCapctha()
    {
        try
        {
            Random random = new Random();
            //string combination = "23456789ABCDEFGHJKLMNPQRSTUVWXYZabcdefghjkmnpqrstuvwxyz";
            string combination = "23456789ABCDEFGHJKLMNPQRSTUVWXYZ";
            StringBuilder captcha = new StringBuilder();
            for (int i = 0; i < 4; i++)
                captcha.Append(combination[random.Next(combination.Length)]);
            Session["captcha"] = captcha.ToString();
            txtValidateCaptcha.Value = captcha.ToString();
            imgCaptcha.ImageUrl = "../Payer/GenerateCaptcha.aspx?" + DateTime.Now.Ticks.ToString();
        }
        catch
        {

            throw;
        }
    }
    protected void Submit1_ServerClick(object sender, EventArgs e)
    {
        try
        {
            int maxAttempts = int.Parse(ConfigurationManager.AppSettings["MaxAttempts"]);
            if (Session["captcha"] == null)
            {
                Response.Redirect(logoutUrlSession);
            }
            else if (Rbl_LoginAs.SelectedValue == "")
            {
                LBLMessage.ForeColor = System.Drawing.Color.Red;
                LBLMessage.Text = "Please Select Login as!";
                return;
            }
            else if (Txt_MobileNumber.Value.Trim() == "")
            {
                LBLMessage.ForeColor = System.Drawing.Color.Red;
                LBLMessage.Text = "Please Enter Mobile Number!";
                return;
            }
            else if (Txt_MobileNumber.Value.Trim().Length != 10)
            {
                LBLMessage.ForeColor = System.Drawing.Color.Red;
                LBLMessage.Text = "Please Enter Valid 10 Digit Mobile Number!";
                return;
            }
            //else if (!(txtCaptcha.Value.Trim().Length == 4))
            //{
            //    LBLMessage.ForeColor = System.Drawing.Color.Red;
            //    LBLMessage.Text = "Enter 4 Digit Captcha Code!";
            //    return;
            //}
            //else if (Session["captcha"].ToString() != txtCaptcha.Value.Trim())
            //{
            //    LBLMessage.ForeColor = System.Drawing.Color.Red;
            //    LBLMessage.Text = "Enter Valid Captcha Code!";
            //    return;
            //}
            else if (Txt_OTP.Value.Trim() == "")
            {
                LBLMessage.ForeColor = System.Drawing.Color.Red;
                LBLMessage.Text = "Enter 6 Digit Valid OTP!";
                return;
            }            
            else
            {
                string strResponse = string.Empty;
                HttpRequest currentRequest = HttpContext.Current.Request;
                string ipAddress = currentRequest.ServerVariables["HTTP_X_FORWARDED_FOR"];
                Login_BIS_Request objLogin = new Login_BIS_Request();
                objLogin.LoginAs = Rbl_LoginAs.SelectedValue.Trim();
                objLogin.MobileNumber = Txt_MobileNumber.Value.Trim();
                objLogin.OTPType = Ddl_AuthMode.SelectedValue.Trim();
                objLogin.OTP = Txt_OTP.Value.Trim();
                objLogin.Captcha = txtCaptcha.Value.Trim();
                objLogin.IpAddress = "192.168.1.1";//ipAddress;
                objLogin.SystemInfo = "PC";

                strResponse = objModel_BISLogin.BIS_MemberLogin(objLogin);
                //dynamic objResponse = JsonConvert.DeserializeObject(strResponse);
                JObject objResponse = JObject.Parse(strResponse);
                string responseCode = objResponse["ResponseCode"].ToString();
                string responseMessage = objResponse["ResponseMessage"].ToString();
                string IsExist = objResponse["IsExist"].ToString();
                Int32? BeneficiaryType = 0;
                int tempBeneficiaryType = 0;
                if (Int32.TryParse(objResponse["BeneficiaryType"].ToString(), out tempBeneficiaryType))
                {
                    BeneficiaryType = tempBeneficiaryType;
                }
                //if (Rbl_LoginAs.SelectedValue == "B" && BeneficiaryType == 2)
                //{
                //    LBLMessage.ForeColor = System.Drawing.Color.Red;
                //    LBLMessage.Text = "Login Failed, Beneficiary Can not Login with Operator Mobile Number.";
                //    return;
                //}
                //else if (Rbl_LoginAs.SelectedValue == "O" && BeneficiaryType == 1)
                //{
                //    LBLMessage.ForeColor = System.Drawing.Color.Red;
                //    LBLMessage.Text = "Login Failed, Operator Can not Login with Beneficiary Mobile Number.";
                //    return;
                //}
                //else
                //{
                if (responseCode == "OK")
                {
                    if (responseMessage == "User Logged in  Successfully!!")
                    {
                        //Vignesh

                        string reDirectURL = string.Empty;
                        //objlogin = objuser.GetUserInfo(Txt_MobileNumber.Value.Trim());
                        string responseJson = objModel_BISLogin.GetUserInfo(Txt_MobileNumber.Value.Trim());

                        // Convert JSON string to DataSet


                        if (Rbl_LoginAs.SelectedValue == "O")
                        {
                            logindetails objlogin = new logindetails();
                            objlogin = JsonConvert.DeserializeObject<logindetails>(responseJson);
                            if (objlogin != null)
                            {
                                string operatorid = objlogin.USERID; ;
                                string entityCode = objlogin.ENTITYCODE;
                                string entitytype = objlogin.ENTITYTYPE;
                                string LastLoginTime = objlogin.LASTLOGINDATE;
                                string operatorName = objlogin.USERNAME; ;
                                string mobileNo = !String.IsNullOrEmpty(objlogin.MOBILE) ? objlogin.MOBILE : string.Empty;
                                string userRole = objlogin.USERROLE;
                                string pwd = Request.Form["hidPassword"];
                                string pass = objlogin.PASSWORD;
                                string active = objlogin.ACTIVE;
                                string district = objlogin.DISTRICT;
                                if (userRole == "Super User")
                                    active = "N";
                                int noOfAttempts = Convert.ToInt16(objlogin.FAILDATTEMPT);
                                bool checkActivity = false;
                                if (active.ToLower() == "y")
                                {
                                    checkActivity = true;
                                }
                                if (checkActivity)
                                {
                                    string guid = Guid.NewGuid().ToString();
                                    Session["AuthToken"] = guid;
                                    Response.Cookies.Add(new HttpCookie("AuthToken", guid));
                                    Session.Add("LastLoginTime", LastLoginTime);
                                    Session.Add("userName", operatorName);
                                    Session.Add("userRole", userRole);
                                    Session.Add("userid", operatorid);
                                    Session.Add("entitycode", entityCode);
                                    Session.Add("entitytype", entitytype);
                                    Session.Add("district", district);
                                    Session.Add("getview", entityCode + "_VIEW");
                                    Session.Add("BISLoginType", Rbl_LoginAs.SelectedValue.Trim());
                                    GetEntityName(entityCode, entitytype);
                                }
                                reDirectURL = objuser.GetUrl(Session["entitytype"].ToString(), Session["userRole"].ToString());
                            }
                            else
                            {
                                LBLMessage.ForeColor = System.Drawing.Color.Red;
                                LBLMessage.Text = "Login details not found, Please contact admin.";
                                return;
                            }
                        }
                        else
                        {
                            string guid = Guid.NewGuid().ToString();
                            Session["AuthToken"] = guid;
                            Response.Cookies.Add(new HttpCookie("AuthToken", guid));
                            Session.Add("LastLoginTime", System.DateTime.Now.ToString());
                            Session.Add("userName", "Beneficiary");
                            Session.Add("userRole", "Beneficiary");
                            Session.Add("userid", Txt_MobileNumber.Value.Trim());
                            Session.Add("entitycode", "HSPRINT");
                            Session.Add("entitytype", "HS");
                            Session.Add("getview", "HSPRINT" + "_VIEW");
                            Session.Add("BISLoginType", Rbl_LoginAs.SelectedValue.Trim());
                            if (IsExist.Trim().ToLower() == "no")
                            {
                                reDirectURL = "~/Payer/PayerNewMember.aspx?type=C";
                            }
                            else if (IsExist.Trim().ToLower() == "yes")
                            {
                                reDirectURL = "~/Payer/PayerNewMember.aspx?type=V";
                            }
                        }

                        //if (BeneficiaryType == 0)
                        //{
                        //}
                        //else if (BeneficiaryType == 1)
                        //{
                        //    reDirectURL = QueryStringModule.Encrypt("../Payer/PayerNewMember.aspx?type=V");
                        //}
                        //else if (BeneficiaryType == 2)
                        //{
                        //    reDirectURL = QueryStringModule.Encrypt("../Payer/PayerNewMember.aspx?type=C");
                        //}
                        if (reDirectURL != "")
                        {
                            Session.Timeout = 20;
                            string url = QueryStringModule.Encrypt(reDirectURL);
                            Response.Redirect(url, false);
                        }
                        else
                        {
                            LBLMessage.ForeColor = System.Drawing.Color.Red;
                            LBLMessage.Text = "Configuration not completed for this login, Please contact admin.";
                            return;
                        }
                    }
                    else
                    {
                        LBLMessage.ForeColor = System.Drawing.Color.Red;
                        LBLMessage.Text = responseMessage;
                        return;
                    }
                }
                else
                {
                    LBLMessage.ForeColor = System.Drawing.Color.Red;
                    LBLMessage.Text = "Login Failed";
                    return;
                }
                //}
            }
        }
        catch (HttpException ex)
        {
            LBLMessage.ForeColor = System.Drawing.Color.Red;
            LBLMessage.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            LBLMessage.ForeColor = System.Drawing.Color.Red;
            LBLMessage.Text = "There seems to be an Exception." + ex.ToString();
        }

    }
    protected void Reset1_ServerClick(object sender, EventArgs e)
    {
        Session.Timeout = 20;
        //Server.Transfer(Request.RawUrl);
        string reDirectURL = string.Empty;
        reDirectURL = QueryStringModule.Encrypt("../hConnect/Login.aspx");
        Response.Redirect(reDirectURL, false);
    }
    protected void BtnSearch_Click(object sender, EventArgs e)
    {
        try
        {
            TextBox TextSearchBox = (TextBox)Page.FindControl("TextSearchBox");
            if (TextSearchBox != null)
            {
                string searchinput = TextSearchBox.Text.Trim();
                if (searchinput.Length > 2)
                {
                    string cachekey = "searchstr_" + Session.SessionID;
                    Cache.Insert(cachekey, searchinput, null, DateTime.Now.AddMinutes(2), TimeSpan.Zero);
                    Server.Transfer("hConSearch_HS.htm");
                }
            }
        }
        catch (HttpException ex)
        {
            LBLMessage.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            LBLMessage.Text = "There seems to be an Exception. " + ex.ToString();
        }
    }
    #endregion

    #region PUBLIC METHODS
    private void GetEntityName(string entityCode, string entitytype)
    {
        DataTable entityDT = null;
        try
        {
            switch (entitytype)
            {
                case "H":
                    if (Application["AllHospitals"] == null)
                    {
                        Application["AllHospitals"] = objNewEntity.GetALLHospitals();
                    }
                    entityDT = (DataTable)Application["AllHospitals"];
                    break;
                case "T":
                    if (Application["AllTPA"] == null)
                    {
                        Application["AllTPA"] = objNewEntity.GetALLTPA();
                    }
                    entityDT = (DataTable)Application["AllTPA"];
                    break;
                case "HS":
                    break;
                case "I":
                    if (Application["AllInsuranceCompany"] == null)
                    {
                        Application["AllInsuranceCompany"] = objNewEntity.GetALLInsuranceCompany();
                    }
                    entityDT = (DataTable)Application["AllInsuranceCompany"];
                    break;
                case "D":
                    if (Application["AllDCLabs"] == null)
                    {
                        Application["AllDCLabs"] = objNewEntity.GetALLDCLabs();
                    }
                    entityDT = (DataTable)Application["AllDCLabs"];
                    break;
                case "C":
                    if (Application["AllCorporate"] == null)
                    {
                        Application["AllCorporate"] = objNewEntity.GetALLCorporate();
                    }
                    entityDT = (DataTable)Application["AllCorporate"];
                    break;
                case "P":
                    if (Application["AllPharmacy"] == null)
                    {
                        Application["AllPharmacy"] = objNewEntity.GetALLPharmacy();
                    }
                    entityDT = (DataTable)Application["AllPharmacy"];
                    break;
                case "B":
                    if (Application["AllBloodbank"] == null)
                    {
                        Application["AllBloodbank"] = objNewEntity.GetALLBloodBank();
                    }
                    entityDT = (DataTable)Application["AllBloodbank"];
                    break;
                case "HD":
                    if (Application["AllHospitalDean"] == null)
                    {
                        Application["AllHospitalDean"] = objNewEntity.GetAllHospitalDean();
                    }
                    entityDT = (DataTable)Application["AllHospitalDean"];
                    break;
                case "CC":
                    if (Application["AllCallCenter"] == null)
                    {
                        Application["AllCallCenter"] = objNewEntity.GetAllCallCenter();
                    }
                    entityDT = (DataTable)Application["AllCallCenter"];
                    break;




            }
            foreach (DataRow dr in entityDT.Rows)
            {
                if (dr[dr.Table.Columns[0]].ToString() == entityCode)
                {
                    Session.Add("entityName", dr[dr.Table.Columns[1]].ToString());
                    break;
                }
            }
        }
        finally
        {
            if (entityDT != null) entityDT.Dispose();
        }

    }
    #endregion

    #region CLASS
    class UserIdAndAttempts
    {
        string userid;

        int attemptCounter;

        public string UserId
        {
            get { return userid; }
            set { userid = value; }
        }

        public int AttemptCounter
        {
            get { return attemptCounter; }
            set { attemptCounter = value; }
        }

        public UserIdAndAttempts(string userid, int attemptCounter)
        {
            this.userid = userid;
            this.attemptCounter = attemptCounter;
        }


    }
    #endregion

    protected void BtnRefresh_Click(object sender, EventArgs e)
    {
        txtCaptcha.Value = "";
        FillCapctha();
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
                //if (childc is Label)
                //{
                //    Label ctrl = (Label)childc;
                //    allTextEnteredOnPage.Add(ctrl.ID, Server.HtmlEncode(ctrl.Text));
                //    ctrl.Text = Server.HtmlEncode(ctrl.Text);
                //}
            }
        }
        return allTextEnteredOnPage;
    }

    public Dictionary<string, string> PageControls_Decode()
    {
        Dictionary<string, string> allTextEnteredOnPage = new Dictionary<string, string>();
        foreach (Control c in Page.Controls)
        {
            foreach (Control childc in c.Controls)
            {
                if (childc is TextBox)
                {
                    TextBox ctrl = (TextBox)childc;
                    allTextEnteredOnPage.Add(ctrl.ID, Server.HtmlDecode(ctrl.Text));
                    ctrl.Text = Server.HtmlDecode(ctrl.Text);
                    ctrl.Attributes.Add("onpaste", "JavaScript:return false;");
                }
                //HtmlInputFile[] fileControls
                if (childc is HtmlTextArea)
                {
                    HtmlTextArea ctrl = (HtmlTextArea)childc;
                    allTextEnteredOnPage.Add(ctrl.ID, Server.HtmlDecode(ctrl.Value));
                    ctrl.Value = Server.HtmlDecode(ctrl.Value);
                    ctrl.Attributes.Add("onpaste", "JavaScript:return false;");
                }
                if (childc is HtmlInputText)
                {
                    HtmlInputText ctrl = (HtmlInputText)childc;
                    allTextEnteredOnPage.Add(ctrl.ID, Server.HtmlDecode(ctrl.Value));
                    ctrl.Value = Server.HtmlDecode(ctrl.Value);
                    ctrl.Attributes.Add("onpaste", "JavaScript:return false;");
                }
                //if (childc is Label)
                //{
                //    Label ctrl = (Label)childc;
                //    allTextEnteredOnPage.Add(ctrl.ID, Server.HtmlDecode(ctrl.Text));
                //    ctrl.Text = Server.HtmlDecode(ctrl.Text);
                //}
            }
        }
        return allTextEnteredOnPage;
    }
    protected void generateOTP(string payercode, string TranType, string ResTPAStatus, string userid, string MobileNo)
    {
        txtOTP.Text = string.Empty;

        string numbers = "1234567890";
        int length = 6;
        string otp = string.Empty;
        for (int i = 0; i < length; i++)
        {
            string number = string.Empty;
            do
            {
                int index = new Random().Next(0, numbers.Length);
                number = numbers.ToCharArray()[index].ToString();
            } while (otp.IndexOf(number) != -1);
            otp += number;
        }
        ViewState["OTP"] = otp;

        string mstpacode = string.Empty;
        MasterTypeBAL objMasterTypeBAL = new MasterTypeBAL();
        DataTable smsContentDt = new DataTable();
        int smsLang = 0;
        SMSEmailFooterMsgBAL objSMSEmailFooterMsgBAL = new SMSEmailFooterMsgBAL();
        smsContentDt = objSMSEmailFooterMsgBAL.getSMSContent(payercode, TranType, ResTPAStatus);
        if (smsContentDt.Rows.Count > 0)
        {
            if (smsContentDt.Rows[0][2] != null)
            {
                smsLang = Convert.ToInt16(smsContentDt.Rows[0][2]);
                switch (smsLang)
                {
                    case 1:
                        SendSMS(payercode, userid, ResTPAStatus, ResTPAStatus, otp, MobileNo, TranType, Convert.ToString(smsContentDt.Rows[0][1]), "ENGLISH");
                        break;
                    case 2:
                        SendSMS(payercode, userid, ResTPAStatus, ResTPAStatus, otp, MobileNo, TranType, Convert.ToString(smsContentDt.Rows[0][0]), "OTHERS");
                        break;
                    case 3:
                        SendSMS(payercode, userid, ResTPAStatus, ResTPAStatus, otp, MobileNo, TranType, Convert.ToString(smsContentDt.Rows[0][1]), "ENGLISH");
                        SendSMS(payercode, userid, ResTPAStatus, ResTPAStatus, otp, MobileNo, TranType, Convert.ToString(smsContentDt.Rows[0][0]), "OTHERS");
                        break;
                    case 4:
                        SendSMS(payercode, userid, ResTPAStatus, ResTPAStatus, otp, MobileNo, TranType, Convert.ToString(smsContentDt.Rows[0][0]), "UNICODE");
                        break;
                    default:
                        break;
                }
            }
        }
        if (smsLang == 1 || smsLang == 2 || smsLang == 3 || smsLang == 4)
        {
            ModalPopupExtenderOTP.Show();
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(' Please contact IT Team to OTP Setting.');", true);
        }
    }

    private void SendSMS(string entitycode, string userid, string ResTPAStatus, string refno, string pname, string pMobile, string trantype, string smsContent, string msgLang)
    {
        try
        {
            string enableStatus = "N";
            MasterTypeBAL objMasterTypeBAL = new MasterTypeBAL();
            string tpacode = objMasterTypeBAL.GetMasterTypeDataSet("SMSD", "HSPRINT");
            if (Convert.ToString(tpacode).Equals(entitycode))
            {
                enableStatus = "Y";
            }
            DataTable dt = new DataTable();
            SMSEmailFooterMsgBAL objSMSEmailFooterMsgBAL = new SMSEmailFooterMsgBAL();
            string stauts = string.Empty;
            System.Text.StringBuilder sb = new System.Text.StringBuilder(smsContent);
            sb.Replace("<OTP>", pname);
            string seqNo = objSMSEmailFooterMsgBAL.InsertSMSAuditTrail(entitycode, userid, pMobile, Convert.ToString(sb), refno, ResTPAStatus, trantype, enableStatus, msgLang);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    //private void OnTimerElapsed(object sender, ElapsedEventArgs e)
    //{
    //    if (countdown > 0)
    //    {
    //        countdown--; // Decrease the countdown by 1 second
    //        int minutes = countdown / 60;
    //        int seconds = countdown % 60;
    //        Lbl_OtpTimerMsg.Text = "Time remaining to resend OTP: {minutes:"+ minutes + "}:{seconds:" + seconds + "}";
    //    }
    //    else
    //    {
    //        // Timer has expired, stop the countdown
    //        timer.Stop();
    //        Lbl_OtpTimerMsg.Text = "";
    //        Hdn_OTP.Value = "Resend OTP";
    //        btn_Generate.Visible = true;
    //    }
    //}
    protected void btn_Generate_Click(object sender, EventArgs e)
    {
        Login_BIS_Request_OTP objLoginOTP = new Login_BIS_Request_OTP();
        try
        {
            int maxAttempts = int.Parse(ConfigurationManager.AppSettings["MaxAttempts"]);
            btn_Generate.Text = Hdn_OTP.Value;
            btn_Generate.Style.Add("display", "flex");
            Div_Captcha.Style.Add("display", "flex");
            Div_AuthMode.Style.Add("display", "flex");
            Div_OTP.Style.Add("display", "none");
            Div_LoginButton.Style.Add("display", "none");
            if (Session["captcha"] == null) 
            {
                Response.Redirect(logoutUrlSession);
                return;
            }
            if (Rbl_LoginAs.SelectedValue == "")
            {
                LBLMessage.ForeColor = System.Drawing.Color.Red;
                LBLMessage.Text = "Please Select Login as!";
                return;
            }
            else if (Txt_MobileNumber.Value.Trim() == "")
            {
                LBLMessage.ForeColor = System.Drawing.Color.Red;
                LBLMessage.Text = "Please Enter Mobile Number!";
                return;
            }
            else if (Txt_MobileNumber.Value.Trim().Length != 10)
            {
                LBLMessage.ForeColor = System.Drawing.Color.Red;
                LBLMessage.Text = "Please Enter Valid 10 Digit Mobile Number!";
                return;
            }
            else if (!(txtCaptcha.Value.Trim().Length == 4))
            {
                LBLMessage.ForeColor = System.Drawing.Color.Red;
                LBLMessage.Text = "Enter 4 Digit Captcha Code!";
                return;
            }
            else if (Session["captcha"].ToString() != txtCaptcha.Value.Trim())
            {
                LBLMessage.ForeColor = System.Drawing.Color.Red;
                LBLMessage.Text = "Enter Valid Captcha Code!";
                BtnRefresh_Click(null, EventArgs.Empty);
                return;
            }
            else
            {
                string strResponse = string.Empty;
                objLoginOTP.LoginAs = Rbl_LoginAs.SelectedValue.Trim();
                objLoginOTP.MobileNumber = Txt_MobileNumber.Value.Trim();
                objLoginOTP.OTPType = Ddl_AuthMode.SelectedValue.Trim();
                strResponse = objModel_BISLogin.BIS_InsertUpdate_LoginOTP(objLoginOTP, "S");
                //dynamic objResponse = JsonConvert.DeserializeObject(strResponse);
                JObject objResponse = JObject.Parse(strResponse);
                string responseCode = objResponse["ResponseCode"].ToString();
                if (responseCode == "OK")
                {
                    Rbl_LoginAs.Enabled = false;
                    Txt_MobileNumber.Disabled = true;
                    Ddl_AuthMode.Enabled = false;
                    LBLMessage.ForeColor = System.Drawing.Color.Green;
                    LBLMessage.Text = "OTP has been sent to the mobile number.";
                    Hdn_OTP.Value = "Resend OTP";
                    Hdn_IsOTPTimer.Value = "true";
                    btn_Generate.Style.Add("display", "none");
                    Div_LoginAs.Style.Add("display", "none");
                    Div_AuthMode.Style.Add("display", "flex");
                    Div_OTP.Style.Add("display", "flex");
                    Div_Captcha.Style.Add("display", "none");
                    Div_LoginButton.Style.Add("display", "flex");
                    string script = "updateTimer();";
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "ViewPopupScript", script, true);
                    BtnRefresh_Click(null, EventArgs.Empty);
                }
                else
                {
                    LBLMessage.Text = "Can not send OTP, contact administrator";
                }
            }
            Upl_AuthMode.Update();
            UpdatePanel1.Update();
            UpdatePanel5.Update();
        }
        catch (Exception Ex)
        {

        }
    }

    protected void btn_Login_Click(object sender, EventArgs e)
    {
        string username = Request.Form["hidUsername"];
        logindetails objlogin = objuser.GetUserInfo(username);

        string userRole = objlogin.USERROLE; //Session["userRole"].ToString();
        string entityCode = objlogin.ENTITYCODE; //Session["entitycode"].ToString();
        string operatorid = objlogin.USERID; //Session["userid"].ToString();

        if (txtOTP.Text.Trim().Length != 6)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(' Please Enter OTP');", true);
            ModalPopupExtenderOTP.Show();
            return;
        }

        if (ViewState["OTP"] != null && ViewState["OTP"].ToString().Equals(txtOTP.Text.Trim()))
        {
            btn_Generate.Visible = false;
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(' OTP Not Matched');", true);
            btn_Generate.Visible = true;
            ModalPopupExtenderOTP.Show();
            return;
        }

        if (userRole.ToLower().Equals("payer financemanager"))
        {
            loginFunctionality(objlogin);
        }

    }


    private void loginFunctionality(logindetails objlogin)
    {
        int maxAttempts = int.Parse(ConfigurationManager.AppSettings["MaxAttempts"]);
        string operatorid;
        string operatorName;
        string pass;
        string active;
        int noOfAttempts;
        string userRole;
        string entitytype;
        string pwd = Request.Form["hidPassword"]; //txtpassword.Value;
        string reDirectURL = "";
        string entityCode;
        string mobileNo = string.Empty;
        if (objlogin != null)
        {
            mobileNo = !String.IsNullOrEmpty(objlogin.MOBILE) ? objlogin.MOBILE : string.Empty;
            operatorName = objlogin.USERNAME; ;
            operatorid = objlogin.USERID; ;
            pass = objlogin.PASSWORD;
            entitytype = objlogin.ENTITYTYPE;
            entityCode = objlogin.ENTITYCODE;
            string LastLoginTime = objlogin.LASTLOGINDATE;
            active = objlogin.ACTIVE;
            userRole = objlogin.USERROLE;
            string secQue = objlogin.SECURITYQUESTION;
            string secAns = objlogin.SECURITYANSWER;
            if (userRole == "Super User")
                active = "N";

            noOfAttempts = Convert.ToInt16(objlogin.FAILDATTEMPT);
            bool checkActivity = false;

            if (active.ToLower() == "y")
            {
                checkActivity = true;
            }

            if (checkActivity)
            {
                FE_Symmetric encryptedPasswordObject = new FE_Symmetric();
                string key = pwd;
                string inputPassword = pwd;
                string encryptedPassword = encryptedPasswordObject.EncryptData(key, inputPassword);

                if (encryptedPassword == pass)
                {
                    //Added By Raj On 2-Aug-2013: To check whether user has already logon. And prevent to multiple login.
                    if (Session["userid"] != null)
                    {
                        if (Session["userid"].ToString().Trim() != Convert.ToString(operatorid))
                        {
                            LBLMessage.Text = "'" + Convert.ToString(Session["userid"]) + "' is already logged in. Please logout to login again.";
                            BtnRefresh_Click(null, null);
                            return;
                        }
                    }
                    //End                            



                    //Session Hijacking
                    //string _currentUseripAddress;
                    //if (string.IsNullOrEmpty(Request.ServerVariables["HTTP_X_FORWARDED_FOR"]))
                    //{
                    //    _currentUseripAddress = Request.ServerVariables["REMOTE_ADDR"];
                    //}
                    //else
                    //{
                    //    _currentUseripAddress = "";
                    //    string[] ss = Request.ServerVariables["HTTP_X_FORWARDED_FOR"].Split(",".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
                    //    if (ss.Length > 0)
                    //    {
                    //        _currentUseripAddress = ss[0].ToString();
                    //    }
                    //}

                    //string _browserInfo = Request.Browser.Browser
                    //                        + Request.Browser.Version
                    //                        + Request.UserAgent + "~"
                    //                        + _currentUseripAddress;

                    //string _sessionValue = Convert.ToString(Session["UserId"]) + "^"
                    //                        + DateTime.Now.Ticks + "^"
                    //                        + _browserInfo + "^"
                    //                        + System.Guid.NewGuid();

                    //byte[] _encodeAsBytes = System.Text.ASCIIEncoding.ASCII.GetBytes(_sessionValue);
                    //string _encryptedString = System.Convert.ToBase64String(_encodeAsBytes);
                    //Session["encryptedSession"] = _encryptedString;

                    if (noOfAttempts != 0)
                    {
                        try
                        {
                            objuser.SetFailedAttempt(operatorid);

                        }
                        catch (Exception ex)
                        {
                            Response.Write("Error while executenonquery" + ex.ToString());
                        }
                    }
                    try
                    {
                        reDirectURL = objuser.GetUrl(entitytype, userRole);
                    }
                    catch (Exception ex)
                    {
                        Response.Write("ERROR: RedirectPageFunction  " + ex.ToString());
                    }

                    string getview = entityCode + "_VIEW";
                    Session.Add("LastLoginTime", LastLoginTime);
                    Session.Add("userName", operatorName);
                    Session.Add("userRole", userRole);
                    Session.Add("userid", operatorid);
                    Session.Add("entitycode", entityCode);
                    Session.Add("entitytype", entitytype);
                    Session.Add("getview", getview);

                    switch (entitytype)
                    {
                        case "HS":
                            Session.Add("HsName", "Remedinet");
                            Session.Add("entityName", "Remedinet");
                            Session.Add("getview", "COMMONVIEW");
                            break;
                        case "H":
                            objNewEntity.getAffEntities(entityCode, entitytype);
                            GetEntityName(entityCode, entitytype);
                            break;
                        case "T":
                            objNewEntity.getAffEntities(entityCode, entitytype);
                            GetEntityName(entityCode, entitytype);
                            break;
                        case "I":
                            GetEntityName(entityCode, entitytype);
                            break;
                        case "D":
                            GetEntityName(entityCode, entitytype);
                            break;
                        case "C":
                            GetEntityName(entityCode, entitytype);
                            break;
                        case "B":
                            GetEntityName(entityCode, entitytype);
                            break;
                        case "P":
                            GetEntityName(entityCode, entitytype);
                            break;
                        case "HD":
                            GetEntityName(entityCode, entitytype);
                            break;
                        case "CC":
                            GetEntityName(entityCode, entitytype);
                            break;
                    }

                    if (entitytype != "HS")
                    {
                        objgroup.GetGroupCode(entityCode, entitytype);
                    }
                    DateTime currentDT = DateTime.Now;
                    //string duration = " 30 Minutes";
                    Session.Add("currentlogintime", currentDT);
                    //for UserzonegroupAffiliation ..for TN  
                    string IsUserZoneGroupAffEnable = objuser.GetUserZoneGroupAff(entityCode);
                    Session["UserZoneGroupAff"] = IsUserZoneGroupAffEnable;

                    int userzonegroupcount = objuser.GetUserZoneGroupCount(entityCode, operatorid);
                    Session["UserZoneGroupCount"] = Convert.ToString(userzonegroupcount);
                    // IP Address

                    HttpRequest currentRequest = HttpContext.Current.Request;
                    string ipAddress = currentRequest.ServerVariables["HTTP_X_FORWARDED_FOR"];

                    if (ipAddress == null || ipAddress.ToLower() == "unknown")
                        ipAddress = currentRequest.ServerVariables["REMOTE_ADDR"];

                    //End


                    //objuser.UpdateUserLoginDetails(objlogin);
                    objuser.UpdateUserLoginDetails(objlogin, ipAddress);
                    //objuser.UpdateUserLoginDetails(objlogin);
                    string reDirectString = reDirectURL;

                    ////karthi  on 04/04/2012 - hsprint change password
                    if (pwd.Equals("hsprint"))
                    {
                        ////karthi  on 07/05/2012 - hsprint change password
                        ViewState["redirectpg"] = reDirectString;
                        //DDLSecQuestion.Items.Clear();
                        //TxtOldPassword.Focus();
                        //DDLSecQuestion.Items.AddRange(objhelper.GetSecurityQuestion());
                        //LblUserId.Text = Request.Form["hidUsername"];//txtusername.Value.Trim();
                        //DataTable dts = new DataTable();
                        //dts = objprofileBAL.GetUserDetail(username);
                        //if (dts.Rows.Count > 0)
                        //{
                        //    if (DDLSecQuestion.Items.FindByText(dts.Rows[0]["SECURITYQUESTION"].ToString()) != null)
                        //    {
                        //        DDLSecQuestion.Items.FindByText(dts.Rows[0]["SECURITYQUESTION"].ToString()).Selected = true;
                        //    }

                        //    TxtSecAnswer.Text = dts.Rows[0]["SECURITYANSWER"].ToString();
                        //}
                        //if (DDLSecQuestion.Items.FindByText(secQue.ToString()) != null)
                        //{
                        //    DDLSecQuestion.Items.FindByText(secQue.ToString()).Selected = true;
                        //}
                        //TxtSecAnswer.Text = secAns.ToString().Trim();
                        //LBLMessage1.Text = "";
                        //TxtOldPassword.Attributes.Add("value", null);
                        //TxtPasswords.Attributes.Add("value", null);
                        //TxtRePassword.Attributes.Add("value", null);
                        //iframeChangePwd.Attributes.Add("src", QueryStringModule.Encrypt("changepassword.aspx?reqtype=change"));
                        //ModalPopupExtender3.Show();
                    }
                    PasswordPolicy pwdPolicy = new PasswordPolicy();
                    if (!(pwdPolicy.IsValid(inputPassword) == true))
                    {
                        //session Fixation
                        string guid = Guid.NewGuid().ToString();
                        Session["PwdAuthToken"] = guid;
                        // now create a new cookie with this guid value
                        Response.Cookies.Add(new HttpCookie("PwdAuthToken", guid));

                        LBLMessage.Text = "Current Password did not match with password policy. Please try combination of one uppercase, one lowercase, one special character(!@#$*-_) and one numeric values. Minimum length is 8 characters.  ";
                        iframeChangePwd.Attributes.Add("src", QueryStringModule.Encrypt("changepassword.aspx?reqtype=notmatch"));
                        ModalPopupExtender3.Show();
                        return;
                    }
                    else
                    {
                        Session.Timeout = 20;
                        Response.Redirect(reDirectString, false);
                        //session Fixation
                        string guid = Guid.NewGuid().ToString();
                        Session["AuthToken"] = guid;
                        // now create a new cookie with this guid value
                        Response.Cookies.Add(new HttpCookie("AuthToken", guid));
                    }
                }
                else
                {
                    if (noOfAttempts < (maxAttempts - 1))
                    {
                        objuser.UpdateFailedAttempt(noOfAttempts.ToString(), operatorid);
                        LBLMessage.Text = "User Id and Password does not match.";
                        BtnRefresh_Click(null, null);
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(' User Id and Password does not match.\\n Failed Attempt you are left with " + ((maxAttempts - 1) - noOfAttempts) + " more attempts');", true);
                    }
                    else
                    {
                        objuser.UpdateUserActivation(operatorid);
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('Deactivating Login Contact HS Central Server to activate login');", true);
                        LBLMessage.Text = "User Id and Password does not match.";
                        BtnRefresh_Click(null, null);
                    }
                }
            }
            else
            {
                LBLMessage.Text = "Login has been deactivated.";
                BtnRefresh_Click(null, null);
            }
        }
    }

    protected void Btn_ResendOTP_Click(object sender, EventArgs e)
    {

    }

    protected void Ddl_AuthMode_SelectedIndexChanged(object sender, EventArgs e)
    {
        switch (Ddl_AuthMode.SelectedValue)
        {
            case "M":
                btn_Generate.Visible = true;
                Btn_FingerprintOTP.Visible = false;
                Btn_AadhaarOTP.Visible = false;
                break;
            case "A":
                btn_Generate.Visible = false;
                Btn_FingerprintOTP.Visible = false;
                Btn_AadhaarOTP.Visible = true;
                break;
            case "F":
                btn_Generate.Visible = false;
                Btn_FingerprintOTP.Visible = true;
                Btn_AadhaarOTP.Visible = false;
                break;
        }
        Div_AuthMode.Style.Add("display", "flex");
    }

    protected void Btn_Reset_Click(object sender, EventArgs e)
    {
        Session.Timeout = 20;
        //Server.Transfer(Request.RawUrl);
        string reDirectURL = string.Empty;
        reDirectURL = QueryStringModule.Encrypt("../hConnect/Login.aspx");
        Response.Redirect(reDirectURL, false);
    }

    protected void Rbl_LoginAs_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (Rbl_LoginAs.SelectedValue == "B")
            {
                Ddl_AuthMode.Items.FindByValue("F").Enabled = false;
            }
            //else
            //{
            //    Ddl_AuthMode.Items.FindByValue("F").Enabled = true;
            //}
        }
        catch (Exception ex)
        {

        }
    }
}
