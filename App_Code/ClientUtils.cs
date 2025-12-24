using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Net;
using RN.CLAIM_COMMON;

/// <summary>
/// Summary description for ClientUtil
/// </summary>
public class ClientUtils
{
    public ClientUtils()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public static void ClearSessionData()
    {
        string pageAccess = (HttpContext.Current.Session["pageAccess"] != null ? HttpContext.Current.Session["pageAccess"].ToString() : null);
        string tpaZone = (HttpContext.Current.Session["tpaZone"] != null ? HttpContext.Current.Session["tpaZone"].ToString() : null);
        string msg = (HttpContext.Current.Session["msg"] != null ? HttpContext.Current.Session["msg"].ToString() : null);
        string UIentitycode = (HttpContext.Current.Session["UIentitycode"] != null ? HttpContext.Current.Session["UIentitycode"].ToString() : null);
        string logo = (HttpContext.Current.Session["logo"] != null ? HttpContext.Current.Session["logo"].ToString() : null);
        string style = (HttpContext.Current.Session["style"] != null ? HttpContext.Current.Session["style"].ToString() : null);
        string LastLoginTime = (HttpContext.Current.Session["LastLoginTime"] != null ? HttpContext.Current.Session["LastLoginTime"].ToString() : null);
        string userName = (HttpContext.Current.Session["userName"] != null ? HttpContext.Current.Session["userName"].ToString() : null);
        string userRole = (HttpContext.Current.Session["userRole"] != null ? HttpContext.Current.Session["userRole"].ToString() : null);
        string LoginUserRoleID = (HttpContext.Current.Session["LOGIN_ROLE_ID"] != null ? HttpContext.Current.Session["LOGIN_ROLE_ID"].ToString() : null);
        string userid = (HttpContext.Current.Session["userid"] != null ? HttpContext.Current.Session["userid"].ToString() : null);
        string entitycode = (HttpContext.Current.Session["entitycode"] != null ? HttpContext.Current.Session["entitycode"].ToString() : null);
        string entitytype = (HttpContext.Current.Session["entitytype"] != null ? HttpContext.Current.Session["entitytype"].ToString() : null);
        string enable_refresh = (HttpContext.Current.Session["Auto_referesh"] != null ? HttpContext.Current.Session["Auto_referesh"].ToString() : null);
        string getview = (HttpContext.Current.Session["getview"] != null ? HttpContext.Current.Session["getview"].ToString() : null);
        string NEWUIAFF = (HttpContext.Current.Session["NEWUIAFF"] != null ? HttpContext.Current.Session["NEWUIAFF"].ToString() : null);
        string payerid = (HttpContext.Current.Session["payerid"] != null ? HttpContext.Current.Session["payerid"].ToString() : null);
        string providerid = (HttpContext.Current.Session["providerid"] != null ? HttpContext.Current.Session["providerid"].ToString() : null);
        string ClaimProviderId = (HttpContext.Current.Session["ClaimProviderId"] != null ? HttpContext.Current.Session["ClaimProviderId"].ToString() : null);
        string ClaimPayerId = (HttpContext.Current.Session["ClaimPayerId"] != null ? HttpContext.Current.Session["ClaimPayerId"].ToString() : null);
        string OLDUI_AFFILIATION = (HttpContext.Current.Session["OLDUI_AFFILIATION"] != null ? HttpContext.Current.Session["OLDUI_AFFILIATION"].ToString() : null);


        string PayerBillingStandardValue = (HttpContext.Current.Session["PayerBillingStandardValue"] != null ? HttpContext.Current.Session["PayerBillingStandardValue"].ToString() : null);
        string HsName = (HttpContext.Current.Session["HsName"] != null ? HttpContext.Current.Session["HsName"].ToString() : null);
        string entityName = (HttpContext.Current.Session["entityName"] != null ? HttpContext.Current.Session["entityName"].ToString() : null);
        string currentlogintime = (HttpContext.Current.Session["currentlogintime"] != null ? HttpContext.Current.Session["currentlogintime"].ToString() : null);
        string GroupCode = (HttpContext.Current.Session["GroupCode"] != null ? HttpContext.Current.Session["GroupCode"].ToString() : null);
        string Location = (HttpContext.Current.Session["Location"] != null ? HttpContext.Current.Session["Location"].ToString() : null);
        //string sessionId = HttpContext.Current.SessionID : null);
        string innerban = (HttpContext.Current.Session["innerban"] != null ? HttpContext.Current.Session["innerban"].ToString() : null);
        string PayerBillingStandardId = (HttpContext.Current.Session["PayerBillingStandardId"] != null ? HttpContext.Current.Session["PayerBillingStandardId"].ToString() : null);
        DataSet UserAccessright = (DataSet)(HttpContext.Current.Session["UserAccessright"] != null ? (DataSet)HttpContext.Current.Session["UserAccessright"] : new DataSet());
        //string LogActivity = (HttpContext.Current.Session[SessionConstants.LogActivity] != null ? HttpContext.Current.Session[SessionConstants.LogActivity].ToString() : null);
        //string useractivitypath = (HttpContext.Current.Session["useractivitypath"] != null ? HttpContext.Current.Session["useractivitypath"].ToString() : null);

        //string claimInboxType = (HttpContext.Current.Session[SessionConstants.CLAIM_INBOX_TYPE_ID] != null ? HttpContext.Current.Session[SessionConstants.CLAIM_INBOX_TYPE_ID].ToString() : null);
        //string selectedDashBoard = (HttpContext.Current.Session[SessionConstants.CLAIM_INBOX_SELECTED_DASHBOARD] != null ? HttpContext.Current.Session[SessionConstants.CLAIM_INBOX_SELECTED_DASHBOARD].ToString() : null);
        //string ActiveMenuID = (HttpContext.Current.Session[SessionConstants.ActiveMenuID] != null ? HttpContext.Current.Session[SessionConstants.ActiveMenuID].ToString() : null);
        DataSet MasterUserMenuList = (DataSet)(HttpContext.Current.Session[userid] != null ? (DataSet)HttpContext.Current.Session[userid] : new DataSet());
        //string menuDisplayName = (HttpContext.Current.Session[SessionConstants.MenuDisplayName] != null ? HttpContext.Current.Session[SessionConstants.MenuDisplayName].ToString() : null);
        string InboxProviderName = (HttpContext.Current.Session["hdn_provider_name"] != null ? HttpContext.Current.Session["hdn_provider_name"].ToString() : null);
        string InboxProviderId = (HttpContext.Current.Session["hdn_provider_id"] != null ? HttpContext.Current.Session["hdn_provider_id"].ToString() : null);
        string enablePing = (HttpContext.Current.Session["ENABLE_PING"] != null ? HttpContext.Current.Session["ENABLE_PING"].ToString() : null);
        string enableLog = (HttpContext.Current.Session["ENABLE_LOG"] != null ? HttpContext.Current.Session["ENABLE_LOG"].ToString() : null);

        string validationType = (HttpContext.Current.Session["ValidationType"] != null ? HttpContext.Current.Session["ValidationType"].ToString() : null);
        string PreAuthorizer = (HttpContext.Current.Session["PreAuthorizer"] != null ? HttpContext.Current.Session["PreAuthorizer"].ToString() : null);
        //string Payer_Name = (HttpContext.Current.Session[SessionConstants.PAYER_NAME] != null ? HttpContext.Current.Session[SessionConstants.PAYER_NAME].ToString() : null);
        string DualEntity = (HttpContext.Current.Session["DualEntity"] != null ? HttpContext.Current.Session["DualEntity"].ToString() : null);
        string enable_newuiv2 = (HttpContext.Current.Session["enable_newuiv2"] != null ? HttpContext.Current.Session["enable_newuiv2"].ToString() : null);
        string enable_newuiv4 = (HttpContext.Current.Session["ENABLE_NEWUIV4"] != null ? HttpContext.Current.Session["ENABLE_NEWUIV4"].ToString() : null);
        string NEWUI_V4 = (HttpContext.Current.Session["NEWUI_V4"] != null ? HttpContext.Current.Session["NEWUI_V4"].ToString() : null);

        //#6 Bugid:6617
        string Payerzoneid = (HttpContext.Current.Session["PAYERZONE_ID"] != null ? HttpContext.Current.Session["PAYERZONE_ID"].ToString() : null);
        string tariff_Documents = (HttpContext.Current.Session["TariffDocuments"] != null ? HttpContext.Current.Session["TariffDocuments"].ToString() : null);

        //Bug ID: 6803 Sharath
        string entityCode = (HttpContext.Current.Session["ENTITY_CODE"] != null ? HttpContext.Current.Session["ENTITY_CODE"].ToString() : null);

        //#6 Bugid:6797
        string Dashboardstatus = (HttpContext.Current.Session["DASHBOARD_ID"] != null ? HttpContext.Current.Session["DASHBOARD_ID"].ToString() : null);
        //#6 Bugid:7317
        string RCM_ENABLED = (HttpContext.Current.Session["RCMENABLED"] != null ? HttpContext.Current.Session["RCMENABLED"].ToString() : null);

        string DESIGNATION_ID = (HttpContext.Current.Session["DESIGNATION_ID"] != null ? HttpContext.Current.Session["DESIGNATION_ID"].ToString() : null);

        string UNIT_ID = (HttpContext.Current.Session["UNIT_ID"] != null ? HttpContext.Current.Session["UNIT_ID"].ToString() : null);
        string PREAUTH_V = (HttpContext.Current.Session["PREAUTH_V"] != null ? HttpContext.Current.Session["PREAUTH_V"].ToString() : null);
        string PREAUTH_A = (HttpContext.Current.Session["PREAUTH_A"] != null ? HttpContext.Current.Session["PREAUTH_A"].ToString() : null);
        string ENHANCE_V = (HttpContext.Current.Session["ENHANCE_V"] != null ? HttpContext.Current.Session["ENHANCE_V"].ToString() : null);
        string ENHANCE_A = (HttpContext.Current.Session["ENHANCE_A"] != null ? HttpContext.Current.Session["ENHANCE_A"].ToString() : null);
        string SPL_ENHANCE_V = (HttpContext.Current.Session["SPL_ENHANCE_V"] != null ? HttpContext.Current.Session["SPL_ENHANCE_V"].ToString() : null);
        string SPL_ENHANCE_A = (HttpContext.Current.Session["SPL_ENHANCE_A"] != null ? HttpContext.Current.Session["SPL_ENHANCE_A"].ToString() : null);
        string CLAIMS_V = (HttpContext.Current.Session["CLAIMS_V"] != null ? HttpContext.Current.Session["CLAIMS_V"].ToString() : null);
        string CLAIMS_A = (HttpContext.Current.Session["CLAIMS_A"] != null ? HttpContext.Current.Session["CLAIMS_A"].ToString() : null);
        string ISABYUSER = (HttpContext.Current.Session["ISABYUSER"] != null ? HttpContext.Current.Session["ISABYUSER"].ToString() : null);
        string SessionUniqueId = (HttpContext.Current.Session["UniqueId"] != null ? HttpContext.Current.Session["UniqueId"].ToString() : null);
        string strSHOWEDDINEDBUCKET = (HttpContext.Current.Session["SHOWEDDINEDBUCKET"] != null ? HttpContext.Current.Session["SHOWEDDINEDBUCKET"].ToString() : null);
        string strIPAddress = (HttpContext.Current.Session["IPAddress"] != null ? HttpContext.Current.Session["IPAddress"].ToString() : null);
        string IS_MAYDEN_USER = (HttpContext.Current.Session["IS_MAYDEN_USER"] != null ? HttpContext.Current.Session["IS_MAYDEN_USER"].ToString() : null);
        string RPA_VALIDATION = (HttpContext.Current.Session["RPA_VALIDATION"] != null ? HttpContext.Current.Session["RPA_VALIDATION"].ToString() : null);
        string UI_MODE = (HttpContext.Current.Session["UI_MODE"] != null ? HttpContext.Current.Session["UI_MODE"].ToString() : null);
        string MVC_UI = (HttpContext.Current.Session["MVC_UI"] != null ? HttpContext.Current.Session["MVC_UI"].ToString() : null);
        string isAggregaterHosp = (HttpContext.Current.Session["isAggregaterHosp"] != null ? HttpContext.Current.Session["isAggregaterHosp"].ToString() : null);
        string isRemedinetHosp = (HttpContext.Current.Session["isRemedinetHosp"] != null ? HttpContext.Current.Session["isRemedinetHosp"].ToString() : null);
        string Hosp_Agg_Code = (HttpContext.Current.Session["Hosp_Agg_Code"] != null ? HttpContext.Current.Session["Hosp_Agg_Code"].ToString() : null);
        string isPristynCareUser_logout = (HttpContext.Current.Session["isPristynCareUser_logout"] != null ? HttpContext.Current.Session["isPristynCareUser_logout"].ToString() : null);
        string isNaviUser = (HttpContext.Current.Session["isNaviUser"] != null ? HttpContext.Current.Session["isNaviUser"].ToString() : null);
        string isAutoLogin = (HttpContext.Current.Session["isAutoLogin"] != null ? HttpContext.Current.Session["isAutoLogin"].ToString() : null);

        HttpContext.Current.Session.Clear();
        HttpContext.Current.Session["TariffDocuments"] = tariff_Documents;
        HttpContext.Current.Session["ENABLE_PING"] = enablePing;
        HttpContext.Current.Session["ENABLE_LOG"] = enableLog;
        HttpContext.Current.Session["hdn_provider_name"] = InboxProviderName;
        HttpContext.Current.Session["hdn_provider_id"] = InboxProviderId;
        HttpContext.Current.Session["pageAccess"] = pageAccess;
        HttpContext.Current.Session["tpaZone"] = tpaZone;
        HttpContext.Current.Session["msg"] = msg;
        HttpContext.Current.Session["UIentitycode"] = UIentitycode;
        HttpContext.Current.Session["logo"] = logo;
        HttpContext.Current.Session["style"] = style;
        HttpContext.Current.Session["LastLoginTime"] = LastLoginTime;
        HttpContext.Current.Session["userName"] = userName;
        HttpContext.Current.Session["userRole"] = userRole;
        HttpContext.Current.Session["LOGIN_ROLE_ID"] = LoginUserRoleID;
        HttpContext.Current.Session["userid"] = userid;
        HttpContext.Current.Session["entitycode"] = entitycode;
        HttpContext.Current.Session["entitytype"] = entitytype;
        HttpContext.Current.Session["Auto_referesh"] = enable_refresh;
        HttpContext.Current.Session["getview"] = getview;
        HttpContext.Current.Session["NEWUIAFF"] = NEWUIAFF;
        HttpContext.Current.Session["payerid"] = payerid;
        HttpContext.Current.Session["providerid"] = providerid;
        HttpContext.Current.Session["ClaimProviderId"] = ClaimProviderId;
        HttpContext.Current.Session["ClaimPayerId"] = ClaimPayerId;

        HttpContext.Current.Session["PayerBillingStandardValue"] = PayerBillingStandardValue;
        HttpContext.Current.Session["HsName"] = HsName;
        HttpContext.Current.Session["entityName"] = entityName;
        HttpContext.Current.Session["currentlogintime"] = currentlogintime;
        HttpContext.Current.Session["GroupCode"] = GroupCode;
        HttpContext.Current.Session["Location"] = Location;
        //sessionId = HttpContext.Current.SessionID;
        HttpContext.Current.Session["innerban"] = innerban;
        HttpContext.Current.Session["PayerBillingStandardId"] = PayerBillingStandardId;
        HttpContext.Current.Session["UserAccessright"] = UserAccessright;
        //HttpContext.Current.Session[SessionConstants.LogActivity] = LogActivity;
        //HttpContext.Current.Session["useractivitypath"] = useractivitypath;
        //HttpContext.Current.Session[SessionConstants.CLAIM_INBOX_TYPE_ID] = claimInboxType;
        //HttpContext.Current.Session[SessionConstants.CLAIM_INBOX_SELECTED_DASHBOARD] = selectedDashBoard;
        //HttpContext.Current.Session[SessionConstants.ActiveMenuID] = ActiveMenuID;
        HttpContext.Current.Session[userid] = MasterUserMenuList;
        //HttpContext.Current.Session[SessionConstants.MenuDisplayName] = menuDisplayName;
        HttpContext.Current.Session["ValidationType"] = validationType;
        HttpContext.Current.Session["PreAuthorizer"] = PreAuthorizer;
        //HttpContext.Current.Session[SessionConstants.PAYER_NAME] = Payer_Name;
        HttpContext.Current.Session["DualEntity"] = DualEntity;
        HttpContext.Current.Session["OLDUI_AFFILIATION"] = OLDUI_AFFILIATION;
        HttpContext.Current.Session["enable_newuiv2"] = enable_newuiv2;
        HttpContext.Current.Session["ENABLE_NEWUIV4"] = enable_newuiv4;
        HttpContext.Current.Session["NEWUI_V4"] = NEWUI_V4;
        HttpContext.Current.Session["UI_MODE"] = UI_MODE;

        //#6 Bugid:6617
        HttpContext.Current.Session["PAYERZONE_ID"] = Payerzoneid;

        //Bug ID: 6803 Sharath
        HttpContext.Current.Session["ENTITY_CODE"] = entityCode;

        //#6 Bugid:6797
        HttpContext.Current.Session["DASHBOARD_ID"] = Dashboardstatus;

        //#6 Bugid:7317
        HttpContext.Current.Session["RCMENABLED"] = RCM_ENABLED;
        HttpContext.Current.Session["DESIGNATION_ID"] = DESIGNATION_ID;
        //UNIT_ID
        HttpContext.Current.Session["UNIT_ID"] = UNIT_ID;
        HttpContext.Current.Session["PREAUTH_V"] = PREAUTH_V;
        HttpContext.Current.Session["PREAUTH_A"] = PREAUTH_A;
        HttpContext.Current.Session["ENHANCE_V"] = ENHANCE_V;
        HttpContext.Current.Session["ENHANCE_A"] = ENHANCE_A;
        HttpContext.Current.Session["SPL_ENHANCE_V"] = SPL_ENHANCE_V;
        HttpContext.Current.Session["SPL_ENHANCE_A"] = SPL_ENHANCE_A;
        HttpContext.Current.Session["CLAIMS_V"] = CLAIMS_V;
        HttpContext.Current.Session["CLAIMS_A"] = CLAIMS_A;
        HttpContext.Current.Session["ISABYUSER"] = ISABYUSER;
        HttpContext.Current.Session["UniqueId"] = SessionUniqueId;
        HttpContext.Current.Session["SHOWEDDINEDBUCKET"] = strSHOWEDDINEDBUCKET;
        HttpContext.Current.Session["IPAddress"] = strIPAddress;
        HttpContext.Current.Session["IS_MAYDEN_USER"] = IS_MAYDEN_USER;
        HttpContext.Current.Session["RPA_VALIDATION"] = RPA_VALIDATION;
        HttpContext.Current.Session["MVC_UI"] = MVC_UI;
        HttpContext.Current.Session["isAggregaterHosp"] = isAggregaterHosp;
        HttpContext.Current.Session["isRemedinetHosp"] = isRemedinetHosp;
        HttpContext.Current.Session["Hosp_Agg_Code"] = Hosp_Agg_Code;
        HttpContext.Current.Session["isPristynCareUser_logout"] = isPristynCareUser_logout;
        HttpContext.Current.Session["isNaviUser"] = isNaviUser;
        HttpContext.Current.Session["isAutoLogin"] = isAutoLogin;
    }

    public static void AbandonSession()
    {
        HttpContext.Current.Session.Clear();
        HttpContext.Current.Session.Abandon();
        HttpContext.Current.Response.Redirect(Constants.UrlLogin);
    }

    //public static void SMSGenerator(string smsMobileNumber, string smsMessage)
    //{
    //    if (smsMobileNumber.Length >= 10)
    //    {
    //        int mobileno_length = smsMobileNumber.Length;
    //        string tomobile = "91" + smsMobileNumber.Substring(mobileno_length - 10, 10);

    //        UriBuilder urlBuilder = new UriBuilder();
    //        urlBuilder.Host = ConfigurationSettings.AppSettings["SMSHost"].ToString();
    //        urlBuilder.Port = Convert.ToInt32(ConfigurationSettings.AppSettings["SMSPort"].ToString());
    //        string user = ConfigurationSettings.AppSettings["SMSUserName"].ToString();
    //        string password = ConfigurationSettings.AppSettings["SMSPassword"].ToString();
    //        string PhoneNumber = tomobile;
    //        string Text = smsMessage;
    //        string Sender = ConfigurationSettings.AppSettings["SMSSender"].ToString();

    //        urlBuilder.Query = string.Format("user=" + user + "&password=" + password + "&PhoneNumber=" + PhoneNumber + "&Text=" + Text + "&Sender=" + Sender);
    //        try
    //        {
    //            HttpWebRequest httpReq = (HttpWebRequest)WebRequest.Create(new Uri(urlBuilder.ToString(), false));
    //            HttpWebResponse httpResponse = (HttpWebResponse)(httpReq.GetResponse());
    //            // http://66.36.229.70:8800/?user=hsprint&password=hsp567&PhoneNumber=919886721978&Text=TestSMSjunction70ip&Sender=HealthSprint;
    //        }
    //        catch (Exception ex)
    //        {
    //            //Helper.WriteCustomErrorLog("", ex.ToString(), "SMSGenerator", "OFFLINE");
    //        }
    //    }
    //}
}
