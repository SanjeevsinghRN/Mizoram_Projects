//using RN.Common;
//using RN.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
//using Encrypt;
//using Oracle.ManagedDataAccess.Client;
using System.Diagnostics;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Net;
using System.Threading.Tasks;
using System.IO;
using Newtonsoft.Json;

//using Newtonsoft.Json;

public partial class PPN_MasterPages_TPA_Remedinet_V4 : System.Web.UI.MasterPage
{
    string entitytype = string.Empty;
    string entitycode = string.Empty;
    string ProviderId = string.Empty;
    string userid = string.Empty;
    string userrole = string.Empty;
    string isDualEntity = string.Empty;
    string ISRCMENABLED1 = string.Empty;
    string ISRCMENABLED2 = string.Empty;
    // #001. Modified By Prajeesh 06/11/2015 for RCM flow.

    Err_Log appErr = new Err_Log();
    string isenable = string.Empty;
    #region Declaration Part

    //string ConnectionString = ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString;
    // User_Password_LogBAL objUser_Password_LogBAL = null;
    ///User_Password_LogBO objUser_Password_LogBO = null;

    private const string AntiXsrfTokenKey = "__AntiXsrfToken";
    private const string AntiXsrfUserNameKey = "__AntiXsrfUserName";
    private string _antiXsrfTokenValue;

    #endregion
    //protected void Page_Init(object sender, EventArgs e)
    //{
    //    //First, check for the existence of the Anti-XSS cookie
    //    var requestCookie = Request.Cookies[AntiXsrfTokenKey];
    //    Guid requestCookieGuidValue;
    //    Page.ViewStateUserKey = RN.MOBILE_COMMON.MUtils.EncryptPassword(Convert.ToString(Session["UniqueId"]));
    //    //If the CSRF cookie is found, parse the token from the cookie.
    //    //Then, set the global page variable and view state user
    //    //key. The global variable will be used to validate that it matches in the view state form field in the Page.PreLoad
    //    //method.
    //    if (requestCookie != null && Guid.TryParse(requestCookie.Value, out requestCookieGuidValue))
    //    {
    //        //Set the global token variable so the cookie value can be
    //        //validated against the value in the view state form field in
    //        //the Page.PreLoad method.
    //        _antiXsrfTokenValue = requestCookie.Value;

    //        //Set the view state user key, which will be validated by the
    //        //framework during each request
    //        Page.ViewStateUserKey = _antiXsrfTokenValue;
    //    }
    //    //If the CSRF cookie is not found, then this is a new session.
    //    else
    //    {
    //        //Generate a new Anti-XSRF token
    //        _antiXsrfTokenValue = Guid.NewGuid().ToString("N");

    //        //Set the view state user key, which will be validated by the
    //        //framework during each request
    //        Page.ViewStateUserKey = _antiXsrfTokenValue;

    //        //Create the non-persistent CSRF cookie
    //        var responseCookie = new HttpCookie(AntiXsrfTokenKey)
    //        {
    //            //Set the HttpOnly property to prevent the cookie from
    //            //being accessed by client side script
    //            HttpOnly = true,

    //            //Add the Anti-XSRF token to the cookie value
    //            Value = _antiXsrfTokenValue
    //        };

    //        //If we are using SSL, the cookie should be set to secure to
    //        //prevent it from being sent over HTTP connections
    //        if (System.Web.Security.FormsAuthentication.RequireSSL && Request.IsSecureConnection)
    //            responseCookie.Secure = true;

    //        //Add the CSRF cookie to the response
    //        Response.Cookies.Set(responseCookie);
    //    }

    //    Page.PreLoad += master_Page_PreLoad;
    //}

    //protected void master_Page_PreLoad(object sender, EventArgs e)
    //{
    //    //During the initial page load, add the Anti-XSRF token and user
    //    //name to the ViewState

    //    if ((ViewState[AntiXsrfTokenKey] == null || ViewState[AntiXsrfUserNameKey] == null) && !IsPostBack)
    //    {
    //        //Set Anti-XSRF token
    //        ViewState[AntiXsrfTokenKey] = Page.ViewStateUserKey;
    //        //If a user name is assigned, set the user name
    //        ViewState[AntiXsrfUserNameKey] = RN.MOBILE_COMMON.MUtils.EncryptPassword(Convert.ToString(Session["UniqueId"]));
    //    }
    //    //During all subsequent post backs to the page, the token value from
    //    //the cookie should be validated against the token in the view state
    //    //form field. Additionally user name should be compared to the
    //    //authenticated users name
    //    else
    //    {
    //        //Validate the Anti-XSRF token
    //        if (ViewState[AntiXsrfTokenKey] == null || ViewState[AntiXsrfUserNameKey] == null || (string)ViewState[AntiXsrfTokenKey] != _antiXsrfTokenValue || (string)ViewState[AntiXsrfUserNameKey] != RN.MOBILE_COMMON.MUtils.EncryptPassword(Convert.ToString(Session["UniqueId"])))
    //        {
    //            Page.Title = "Remedinet";
    //            Response.Redirect("~/hconnect/LoginPPN.aspx");               
    //        }
    //    }
    //}


    // End #001
    protected override void OnInit(EventArgs e)
    {
        string claimsCulture = "en-GB";
        if (System.Configuration.ConfigurationManager.AppSettings["ClaimsCulture"] != null)
        {
            claimsCulture = ConfigurationManager.AppSettings["ClaimsCulture"];
        }

        if (System.Configuration.ConfigurationManager.AppSettings["NotifiUrl"] != null)
        {
            hdnNotifiUrl.Value = ConfigurationManager.AppSettings["NotifiUrl"];
        }
        chatbothospcode.Value = Convert.ToString(Session["entitycode"]);
        this.Page.Culture = claimsCulture;
        this.Page.UICulture = claimsCulture;
        base.OnInit(e);
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        string requesttype = HttpContext.Current.Request.Url.AbsoluteUri;
        
        //if (Request.UrlReferrer == null)
        //{
        //    Response.Redirect("~/hconnect/logout.aspx");
        //}

        Link_css.Href = "../../../CSS_Class_V2/NewUI/quick.css?v=" + ConfigurationManager.AppSettings["ReleaseVersion"];
        if (Convert.ToString(Session["userName"]) != string.Empty)
        {
            string userName = Convert.ToString(Session["userName"]);
            //if (userName.Contains(" "))
            //userName = userName.Substring(0, userName.IndexOf(" "));
            ltrUName.Text = userName;
        }
        if (Convert.ToString(Session["entityName"]) != string.Empty)
        {
            string entityNames = Convert.ToString(Session["entityName"]);
            if (!string.IsNullOrEmpty(entityNames))
            {
                if (entityNames.Length > 50)
                {
                    entityNames = entityNames.Substring(0, 50);
                    lblEntityName.ToolTip = Convert.ToString(Session["entityName"]);
                }
                lblEntityName.Text = entityNames;
            }
        }
        userid = "demo_payer";// Convert.ToString(Session["userid"]);

        lblusername.Text = Convert.ToString(Session["userid"]);
        if (Convert.ToString(Session["RCMENABLED"]) != string.Empty)
        {
            ISRCMENABLED2 = Convert.ToString(Session["RCMENABLED"]);
        }

        if (!IsPostBack)
        {
            

            entitytype = Convert.ToString(Session["entitytype"]);
          


            
            entitycode = Convert.ToString(Session["entitycode"]);
            //if (entitytype == "H")
            //{
            //    string file_name = get_filename(entitycode);
            //    if (file_name != "N")
            //    {
            //        Image1.ImageUrl = "~/Images_V2/" + entitycode + "/" + file_name;
            //        Image1.Visible = true;
            //    }
            //    else
            //        Image1.Visible = false;
            //}
            userrole = Convert.ToString(Session["USERROLE"]);
            isDualEntity = Session["DualEntity"] != null && Convert.ToString(Session["DualEntity"]) == "1" ? "1" : "0";
            //string response = GetUserMenuListV2(userid);
            //DataSet dsMenu = JsonConvert.DeserializeObject<DataSet>(response);
            //GenerateSidebarMenu(dsMenu);
            // Session["dsMenu"] = dsMenudata.Copy();
            //DataSet dsMenu = GetUserMenuListV2("demo_payer");
            // GenerateMenu(dsMenu);
             GenerateMenuTags(userid);
            //NotificationPollingStatus(userid, entitycode, entitytype); // Bug id - 8604
            //ChangePasswordDefaultValue(); // Bug ID - 6899
        }
       // highlightSelectedUIMode();
        //display_logo();
        if (entitytype == "AG" || entitytype == "LE")
        {
            lnkSwitchUI.Enabled = false;
            imgSideBarLogo.Visible = false;
        }
        lnkSwitchUI.Visible = false;
    }
    //private void GenerateSidebarMenu(DataSet dsMenu)
    //{
    //    DataTable dtMenu = dsMenu.Tables[0];
    //    StringBuilder Main_Menu_Sidebar = new StringBuilder();

    //    foreach (DataRow drMenu in dtMenu.Select("ParentMenuID IS NULL"))
    //    {
    //        DataRow[] childMenus = dtMenu.Select("ParentMenuID=" + drMenu["MenuID"]);
    //        if (childMenus.Length > 0)
    //        {
    //            Main_Menu_Sidebar.Append("<li class='sidebar-dropdown'>");
    //            Main_Menu_Sidebar.Append("<a href=\"#\" id=\"Menu" + drMenu["MenuID"] + "\" class=\"sidebar-dropdown-nav\"><span class='menu-text'>" + drMenu["MenuName"] + "</span></a>");
    //            Main_Menu_Sidebar.Append("<div class='sidebar-submenu'>");
    //            Main_Menu_Sidebar.Append("<ul>");

    //            GenerateSubMenu(drMenu["MenuID"].ToString(), dtMenu, Main_Menu_Sidebar, 1);

    //            Main_Menu_Sidebar.Append("</ul>");
    //            Main_Menu_Sidebar.Append("</div>");
    //        }
    //        else
    //        {
    //            Main_Menu_Sidebar.Append("<li>");
    //            Main_Menu_Sidebar.Append("<a href=\"" + drMenu["MenuURL"] + "\" id=\"Menu" + drMenu["MenuID"] + "\" class=\"menu-link\"><span class='menu-text'>" + drMenu["MenuName"] + "</span></a>");
    //        }
    //        Main_Menu_Sidebar.Append("</li>");
    //    }

    //    ltrMainMenu_Sidebar.Text = Main_Menu_Sidebar.ToString();
    //    Main_Menu_Sidebar.Clear();
    //}

    //private void GenerateSubMenu(string parentMenuID, DataTable dtMenu, StringBuilder subMenuBuilder, int level)
    //{
    //    foreach (DataRow drMenu in dtMenu.Select("ParentMenuID=" + parentMenuID))
    //    {
    //        DataRow[] childMenus = dtMenu.Select("ParentMenuID=" + drMenu["MenuID"]);
    //        if (childMenus.Length > 0)
    //        {
    //            subMenuBuilder.Append("<li class='sidebar-dropdown'>");
    //            subMenuBuilder.Append("<a href=\"#\" id=\"Menu" + drMenu["MenuID"] + "\" class=\"submenu-nav level" + level + "\"><span class='menu-text'>" + drMenu["MenuName"] + "</span></a>");
    //            subMenuBuilder.Append("<div class='sidebar-submenu'>");
    //            subMenuBuilder.Append("<ul>");

    //            GenerateSubMenu(drMenu["MenuID"].ToString(), dtMenu, subMenuBuilder, level + 1);

    //            subMenuBuilder.Append("</ul>");
    //            subMenuBuilder.Append("</div>");
    //        }
    //        else
    //        {
    //            subMenuBuilder.Append("<li class='submenu-item'>");
    //            subMenuBuilder.Append("<a href=\"" + drMenu["MenuURL"] + "\" id=\"Menu" + drMenu["MenuID"] + "\" class=\"submenu-nav level" + level + "\"><span class='menu-text'>" + drMenu["MenuName"] + "</span></a>");
    //            subMenuBuilder.Append("</li>");
    //        }
    //    }
    //}



    //private void GenerateMenu(DataSet dsMenu)
    //{
    //    DataTable dtMenu = dsMenu.Tables[0];
    //    foreach (DataRow row in dtMenu.Select("ParentMenuID IS NULL"))
    //    {
    //        MenuItem menuItem = new MenuItem(row["MenuName"].ToString(), row["MenuID"].ToString())
    //        {
    //            NavigateUrl = row["MenuURL"].ToString()
    //        };
    //        AddChildItems(menuItem, dtMenu);
    //        MainMenu.Items.Add(menuItem);
    //    }
    //}

    //private void AddChildItems(MenuItem parentItem, DataTable dtMenu)
    //{
    //    foreach  (DataRow row in dtMenu.Select("ParentMenuID=" + parentItem.Value.ToString()))
    //    {
    //        MenuItem childItem = new MenuItem(row["MenuName"].ToString(), row["MenuID"].ToString())
    //        {
    //            NavigateUrl = row["MenuURL"].ToString()
    //        };
    //        parentItem.ChildItems.Add(childItem);
    //        AddChildItems(childItem, dtMenu); // Recursive call to add sub-items
    //    }
    //}
    #region 6899
    //private void ChangePasswordDefaultValue()
    //{
    //    display();
    //    Lbluseridhosp.Text = Convert.ToString(Session["userid"]);
    //    Lbluseridhosp.ToolTip = Lbluseridhosp.Text;
    //}
    #endregion
    //private void NotificationPollingStatus(string userId, string entityCode, string entityType)
    //{
    //    try
    //    {
    //        DataTable dtHospList = new DataTable();
    //        if (Application["EnabledHospList"] == null)
    //        {
    //            NotificationFrequencyBO objnotification = new NotificationFrequencyBO();
    //            dtHospList = objnotification.GetHospitalPollingStatusWeb();
    //            Application["EnabledHospList"] = dtHospList;
    //        }
    //        else
    //        {
    //            dtHospList = (DataTable)Application["EnabledHospList"];
    //        }
    //        if (dtHospList != null && dtHospList.Rows.Count > 0)
    //        {
    //            if (dtHospList.Select("provider_code='" + entityCode + "'").Count() > 0)
    //            {
    //                details.Attributes["v"] = userid + "|" + entitycode + "|" + Session.SessionID;
    //            }
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
    //    }
    //    finally
    //    {

    //    }
    //}
    //public static string get_filename(string entity_code)
    //{
    //    OracleConnection conn = new OracleConnection(ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString);
    //    string IsAttached = string.Empty;
    //    string Query = string.Empty;
    //    OracleCommand cmd = null;
    //    CommonModel commonModel = new CommonModel();
    //    string payercode = commonModel.GetClaimsConfigValue(SessionConstants.Aabijann_payer);
    //    try
    //    {
    //        Query = "select Logo_filename from AFFILIATION where TPACODE ='" + payercode + "' and HOSPCODE =:vEntityCode";
    //        cmd = new OracleCommand(Query, conn);
    //        cmd.Parameters.Add("@vEntityCode", entity_code);
    //        conn.Open();
    //        IsAttached = Convert.ToString(cmd.ExecuteScalar());
    //        conn.Close();
    //        if (string.IsNullOrEmpty(IsAttached))
    //            IsAttached = "N";

    //    }
    //    catch (Exception ex)
    //    {
    //        // Helper.WriteCustomErrorLog(EntityCode, ex.ToString(), "GetEntityAttached", "SMSEamilDetails.CS");

    //        ErrorLogger.LogMessage(ex, ConfigurationManager.AppSettings["errorLogPath"].ToString());
    //        return "";

    //    }
    //    finally
    //    {
    //        if (conn.State == ConnectionState.Open)
    //            conn.Close();
    //        if (cmd != null)
    //        {
    //            if (cmd.Parameters.Count > 0)
    //                cmd.Parameters.Clear();
    //            cmd.Dispose();
    //        }
    //        Query = null;
    //    }
    //    return IsAttached;
    //}
    public string GetUserMenuListV2(string userid)
    {
        string responseJson = string.Empty;
        string uri = string.Empty;
        try
        {
            uri = string.Format("http://localhost/MizoramAPI/api/MenuController/GetUserMenuList?userId={0}", userid);

            responseJson = GetRequest(  uri);

        }
        catch (Exception ex)
        {
            //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
            // throw ex;
        }
        return responseJson;
    }
    private string GetRequest(string url)
    {
        string Result = string.Empty;
        HttpWebResponse response = null;
        HttpWebRequest request;
        try
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
            request = (HttpWebRequest)WebRequest.Create(url);
            request.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/81.0.4044.138 Safari/537.36";
            var task = Task.Run(() =>
            {
                response = (HttpWebResponse)request.GetResponse();
                Stream dataStream = response.GetResponseStream();
                StreamReader reader = new StreamReader(dataStream);
                Result = reader.ReadToEnd();
            });
            if (!task.Wait(TimeSpan.FromSeconds(180)))
            {
                throw new Exception("Timeout");
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (response != null)
                response.Close();
        }
        return Result;
    }
    private void GenerateMenuTags(string userid)
    {
       // CommonModel commonModel = null;
       // ClaimSubmitModel claimSubmitModel = null;
        DataSet dsMenudata = null;
        DataSet dsTemp = null;
        DataTable dtMenuList = null;
        DataTable dtsubmenuList = null;
        DataSet dsPayerDetails = null;
        DataTable dtPAPayerProvider = null;
        // ProviderModel objProvider = null;
        bool enalbe_oldversion = false;
        bool rcm_enable = false;

        try
        {

           // claimSubmitModel = new ClaimSubmitModel();
           // commonModel = new CommonModel();
            if (userid != string.Empty)
            {
                

                
                if (Session["dsMenu"] == null)
                {
                    //claim changes
                   string response = GetUserMenuListV2(userid);
                    dsMenudata = JsonConvert.DeserializeObject<DataSet>(response);
                    Session["dsMenu"] = dsMenudata.Copy();
                }
                else
                {
                    string response = GetUserMenuListV2(userid);
                    dsMenudata = JsonConvert.DeserializeObject<DataSet>(response);
                    Session["dsMenu"] = dsMenudata.Copy();
                    dsMenudata = ((DataSet)Session["dsMenu"]).Copy();
                }

                if (dsMenudata != null && dsMenudata.Tables.Count > 1)
                {
                    dtMenuList = dsMenudata.Tables[0];
                    dtsubmenuList = dsMenudata.Tables[1];
                    // For  Offline Preauth/RCM flow 

                    if (Convert.ToString(Session["RCMENABLED"]) != "N")
                    {
                        //foreach (DataRow dr in dtMenuList.Rows)
                        //{
                        //    if (dr["MENU_ID"].ToString() == "87")
                        //    {
                        //        dr.Delete();
                        //        break;
                        //    }
                        //}
                        for (int i = dtMenuList.Rows.Count - 1; i >= 0; i--)
                        {
                            DataRow dr = dtMenuList.Rows[i];
                            if (dr["MENU_ID"].ToString() == "87" || (dr["MENU_ID"].ToString() == "84" && Session["userRole"].ToString().Equals("Claims Validator")))
                            { dr.Delete(); }
                        }
                        dtMenuList.AcceptChanges();

                        //foreach (DataRow dr1 in dtsubmenuList.Rows)
                        //{
                        //    if (dr1["PARENT_ID"].ToString() == "87")
                        //    {
                        //        dr1.Delete();
                        //        break;
                        //    }
                        //}

                        for (int i = dtsubmenuList.Rows.Count - 1; i >= 0; i--)
                        {
                            DataRow dr = dtsubmenuList.Rows[i];
                            if (dr["MENU_ID"].ToString() == "87" || (dr["MENU_ID"].ToString() == "84" && Session["userRole"].ToString().Equals("Claims Validator")))
                            { dr.Delete(); }
                        }
                        dtsubmenuList.AcceptChanges();
                        //if (entitytype == "H" && Convert.ToString(Session["OLDUI_AFFILIATION"]) == "Y")
                        //{
                        //    foreach (DataRow dr in dtMenuList.Rows)
                        //    {
                        //        if (dr["MENU_ID"].ToString() == "87")
                        //        {
                        //            dr.Delete();
                        //            break;
                        //        }
                        //    }
                        //    dtMenuList.AcceptChanges();
                        //}
                        bool flag1 = false;// getuseracesspermission_rcm1(userid);
                        bool flag2 = false;// getuseracesspermission_rcm2(userid);

                        if (flag1 == true || flag2 == true)
                        {
                            enalbe_oldversion = false;
                        }
                        else
                        {
                            enalbe_oldversion = true;
                        }
                    }
                    else
                    {
                        //foreach (DataRow dr in dtMenuList.Rows)
                        //{
                        //    if (dr["MENU_ID"].ToString() == "87")
                        //    {
                        //        dr.Delete();
                        //        break;
                        //    }
                        //}
                        for (int i = dtMenuList.Rows.Count - 1; i >= 0; i--)
                        {
                            DataRow dr = dtMenuList.Rows[i];
                            if (dr["MENU_ID"].ToString() == "87" || (dr["MENU_ID"].ToString() == "84" && Session["userRole"].ToString().Equals("Claims Validator")))
                            { dr.Delete(); }
                        }
                        dtMenuList.AcceptChanges();

                        //foreach (DataRow dr1 in dtsubmenuList.Rows)
                        //{
                        //    if (dr1["PARENT_ID"].ToString() == "87")
                        //    {
                        //        dr1.Delete();
                        //        break;
                        //    }
                        //}
                        for (int i = dtsubmenuList.Rows.Count - 1; i >= 0; i--)
                        {
                            DataRow dr = dtsubmenuList.Rows[i];
                            if (dr["MENU_ID"].ToString() == "87" || (dr["MENU_ID"].ToString() == "84" && Session["userRole"].ToString().Equals("Claims Validator")))
                            { dr.Delete(); }
                        }
                        dtsubmenuList.AcceptChanges();

                    }

                    #region Side Menu Start
                    StringBuilder Main_Menu_Sidebar = new StringBuilder();
                    StringBuilder Sub_Menu_Sidebar = new StringBuilder();
                    StringBuilder Sub_Menu_Div_Sidebar = new StringBuilder();
                    foreach (DataRow drMenu in dtMenuList.Rows)
                    {
                        Main_Menu_Sidebar.Append("<li class='sidebar-dropdown'>");
                        Main_Menu_Sidebar.Append("<a href=\"#\" id=\"Menu" + drMenu["Menu_id"].ToString() + "\" class=\"sidebar-dropdown-nav\"><span class='menu-text'>" + drMenu["display_name"] + "</span></a>");
                        #region submenu
                        if (dtsubmenuList.Select("parent_id=" + drMenu["Menu_id"].ToString()).Count() > 0)
                        {
                           

                            if (drMenu["display_name"].ToString().ToUpper() == "NEW REQUEST")
                            {
                                //Main_Menu.Append("<div id=\"request\">");
                                Main_Menu_Sidebar.Append("<div class=\"sidebar-submenu\">");//6616 9    id=\"request\"
                                Main_Menu_Sidebar.Append("<ul>"); /*id =\"requesttabs\"*/

                            }
                            else
                            {
                                //Main_Menu.Append("<ul class=\"sub\">"); 
                                Main_Menu_Sidebar.Append("<div class=\"sidebar-submenu\">");
                                Main_Menu_Sidebar.Append("<ul>"); /*id =\"dashboardtabs\"*/

                            }
                            string submenuUrl = string.Empty;

                            #region submenuLevel2
                            foreach (DataRow drSubMenu in dtsubmenuList.Select("parent_id=" + drMenu["Menu_id"].ToString()))
                            {
                                Sub_Menu_Sidebar.Append("<li>");

                                {
                                    Sub_Menu_Sidebar.Append("<a href=\"javascript:OpenUrl('" + Page.ResolveClientUrl(drSubMenu["URL_V4"].ToString()) + "','" + drSubMenu["DISPLAY_NAME"].ToString() + "','" + drMenu["Menu_id"].ToString() + "');\">" + drSubMenu["display_name"] + "</a>");
                                }
                                Sub_Menu_Sidebar.Append("</li>");
                            }

                           
                            #endregion submenuLevel2

                            Main_Menu_Sidebar.Append(Sub_Menu_Sidebar.ToString());
                            Sub_Menu_Sidebar.Length = 0;
                            Main_Menu_Sidebar.Append("</ul>");
                           
                            Main_Menu_Sidebar.Append("</div>");
                        }
                        #endregion
                        Main_Menu_Sidebar.Append("</li>");
                    }

                    if (entitytype == "H")
                    {
                        if (Convert.ToString(Session["RCMENABLED"]) == "Y")
                        {

                            if (entitytype != "T" && Convert.ToString(Session["OLDUI_AFFILIATION"]) == "Y")
                            {
                                Main_Menu_Sidebar.Append("<li>");
                                Main_Menu_Sidebar.Append("<a href=\"../PPN/Hospital/UI/HospitalPreAuthInbox_New.aspx\" id=\"MenuOldUI\" target=\"_self\"><span class=\"menu-text\">Old UI</span></a>");
                                Main_Menu_Sidebar.Append("</li>");
                            }

                        }
                        else
                        {
                            Main_Menu_Sidebar.Append("<li class=\"sidebar-dropdown\">");
                            Main_Menu_Sidebar.Append("<a class=\"sidebar-dropdown-nav\" href=\"#\" id=\"RCMOFFLINE\" target=\"_self\"><span class=\"menu-text\">Offline Preauth/RCM</span></a>");
                            Main_Menu_Sidebar.Append("<div class=\"sidebar-submenu\">");
                            Main_Menu_Sidebar.Append("<ul class=\"clearfix\" id=\"dashboardtabs_new\">");
                            Main_Menu_Sidebar.Append("<li>");
                            //Main_Menu.Append("<a href=\"../CGHS/OfflineClaimsV3.aspx\" id=\"submenu\" target=\"_self\">RCM</a>");
                            Main_Menu_Sidebar.Append("<a href=\"javascript:OpenUrl('~/CGHS/OfflineClaimsV3.aspx','Claims Inbox','1');\" target=\"_self\" > <span class=\"menu-text\">RCM</span>  </a>");
                            Main_Menu_Sidebar.Append("</li>");

                            Main_Menu_Sidebar.Append("<li>");
                            Main_Menu_Sidebar.Append("<a href=\"javascript:OpenUrl('~/CGHS/OfflinePPNDataMISV3.aspx','PRE - AUTHORIZATION MIS','1');\" target=\"_self\" >  <span class=\"menu-text\">RCM MIS</span>  </a>");
                            Main_Menu_Sidebar.Append("</li>");

                            if (!Session["userRole"].ToString().Equals("Claims Validator"))
                            {
                                Main_Menu_Sidebar.Append("<li>");
                                Main_Menu_Sidebar.Append("<a  href=\"#\"  onclick=\"f('" + Page.ResolveClientUrl("../CGHS/OfflinePreAuth_Process_V3.aspx") + "'); return false;\"><span class=\"menu-text\">Process Offline Preauth</span></a>");
                                Main_Menu_Sidebar.Append("</li>");
                            }

                            Main_Menu_Sidebar.Append("</div>");
                            Main_Menu_Sidebar.Append("</li>");

                            if (entitytype != "T" && Convert.ToString(Session["OLDUI_AFFILIATION"]) == "Y")
                            {
                                Main_Menu_Sidebar.Append("<li class=\"sidebar-no-dropdown\">");
                                Main_Menu_Sidebar.Append("<a href=\"../PPN/Hospital/UI/HospitalPreAuthInbox_New.aspx\" id=\"MenuOldUI\" target=\"_self\">Old UI</a>");
                                Main_Menu_Sidebar.Append("</li>");
                            }


                        }
                    }
                   
                    Main_Menu_Sidebar.Append("</ul>");

                    ltrMainMenu_Sidebar.Text = Main_Menu_Sidebar.ToString();
                    Main_Menu_Sidebar.Clear();
                    #endregion Side Menu End
                }
            }
            //}
            //else
            //{
            //    ltrMainMenu.Text = Convert.ToString(Session["MenuNewUIv2"]);
            //}
        }
        catch (Exception ex)
        {
            //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
            //throw (new Exception("Menu Binding Failed"));
        }
        finally
        {
            //if (commonModel != null)
            //    commonModel.Dispose();
            //if (claimSubmitModel != null)
            //    claimSubmitModel.Dispose();
            if (dsPayerDetails != null)
                dsPayerDetails.Clear();
            if (dtMenuList != null)
                dtMenuList.Clear();
            if (dtsubmenuList != null)
                dtsubmenuList.Clear();
            if (dsTemp != null)
                dsTemp.Clear();
        }
    }
    protected void lnkLogout_Click(object sender, EventArgs e)
    {
        Response.Redirect(Page.ResolveClientUrl("~/hConnect/loginppn_uictn.aspx"), true);
    }
    protected void btnRedirectPage_Click(object sender, EventArgs e)
    {
        if (hdnRedirectUrl.Value != string.Empty)
        {
            //Session[SessionConstants.ActiveMenuID] = hdnActiveMenunid.Value;
            //Session[SessionConstants.CLAIM_ID] = 0;
            //Session[SessionConstants.CLAIM_INBOX_TYPE_ID] = null;
            //Session[SessionConstants.CLAIM_INBOX_SELECTED_DASHBOARD] = null;
            //Session[SessionConstants.ClaimPayerId] = null;
            //Session[SessionConstants.ClaimProviderId] = null;
            //Session[SessionConstants.MenuDisplayName] = hdnMenuDisplayName.Value;
            //if (hdnMenuDisplayName.Value.Contains("Pre Discharge"))
            //{
            //    Session[SessionConstants.CLAIM_INBOX_TYPE_ID] = Enumerations.InboxType.PreSubmitted.ToString();
            //}
            //else if (hdnMenuDisplayName.Value.Contains("Claim"))
            //{
            //    Session[SessionConstants.CLAIM_INBOX_TYPE_ID] = Enumerations.InboxType.Submitted.ToString();
            //}
            //else if (hdnMenuDisplayName.Value.Contains("ECV DashBoard"))
            //{
            //    Session[SessionConstants.CLAIM_INBOX_TYPE_ID] = Enumerations.InboxType.ECV_Submitted.ToString();
            //}
            Response.Redirect(hdnRedirectUrl.Value);
        }
    }
    //private void GetPreauthAffiliatedPayerProvider(ref DataTable dtPAPayerProvider)
    //{
    //    string entitycode = Session["entitycode"].ToString();
    //    string keyEntityCodeCahe = entitycode + "_AFF";
    //    string selectQuery = string.Empty, TPACodeY = string.Empty, cachekey = string.Empty, cardtypeenable = string.Empty, InscompcodeY = string.Empty;
    //    try
    //    {
    //        if (entitytype == "H")
    //        {
    //            if (entitycode == "H_29112")
    //            {
    //                selectQuery = "select tpacode CODE,tpaname NAME from mastertpa where tpacode in(select tpacode from affiliation where hospcode='" + entitycode + "') Order by tpaname";
    //            }
    //            else if (entitycode == "H_22747")
    //            {
    //                selectQuery = "select tpacode CODE,tpaname NAME from mastertpa where tpacode in(select tpacode from affiliation where hospcode='" + entitycode + "' and tpacode <>'T_10120') Order by tpaname";
    //            }
    //            else
    //            {
    //                selectQuery = "select tpacode CODE,tpaname NAME from mastertpa where tpacode in(select tpacode from affiliation where hospcode='" + entitycode + "') and tpacode<>'T_26632' Order by tpaname";
    //            }

    //        }
    //        else if (entitytype == "T" && isDualEntity == "1")
    //        {
    //            selectQuery = "select hospcode CODE,hospname NAME from masterhospital where hospcode in(select hospcode from affiliation where tpacode='" + entitycode + "')ORDER BY hospname";
    //        }
    //        else if (entitytype == "AG")
    //        {
    //            selectQuery = "select hospcode CODE,hospname NAME from masterhospital where hospcode in (select HOSPCODE from TBL_AGGHOSP_AFF where AGG_CODE = '" + entitycode + "' )ORDER BY hospname";
    //        }
    //        else if (userrole == "Data Entry" && entitytype == "T")
    //        {
    //            selectQuery = "select hospcode CODE,hospname NAME from masterhospital where hospcode in(select hospcode from affiliation where tpacode='" + entitycode + "')ORDER BY hospname";
    //        }
    //        if (selectQuery.Length > 1)
    //            dtPAPayerProvider = Helper.GetDataTableGiveSql(selectQuery);


    //        //dv = getAffTPAdT.DefaultView;
    //        //if (getAffTPAdT.Columns.Contains("tpaname_1"))
    //        //    dv.Sort = "tpaname_1 asc";
    //        //else
    //        //    dv.Sort = "tpaname asc";
    //        //sortedDT = dv.ToTable();
    //    }
    //    catch (Exception ex)
    //    {
    //        ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
    //        throw;
    //    }
    //    finally
    //    {
    //    }
    //}
    ////protected void btnclearsession_Click(object sender, EventArgs e)
    ////{
    ////    Session[SessionConstants.CLAIM_ID] = "0";
    ////}

    protected void btnredirect_Click(object sender, EventArgs e)
    {
        //    Session[SessionConstants.CLAIM_ID] = "0";
        //    //RN.MOBILE_COMMON.Authentication_Check objbentype;
        //    BeneficiarySearchModel objBene = null;
        //    try
        //    {
        //        // objbentype = objBene.GetBenificiaryType("T_20255");
        //        HttpAuthenticationk();
        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
        //    }
        //    Response.Write("<script>window.open('" + hdnRUrl.Value + "','claims').focus()</script>");


    }
    //protected void HttpAuthenticationk()
    //{
    //    string entityCode = Convert.ToString(Session["entitycode"]);
    //    string tpaCode = Convert.ToString(Session["TpaCode"]);
    //    entitytype = Convert.ToString(Session["EntityType"]);
    //   string userRole = Convert.ToString(Session["userrole"]);
    //    string ErrorMsg = string.Empty;
    //    RPA_Payer objrpapayer = new RPA_Payer();
    //    RN.Model.CommonModel commonModel = new RN.Model.CommonModel();
    //    string FHPL_PAYER_CODE = Convert.ToString(Session[SessionConstants.FHPL_PAYER_CODE]);
    //    string ApolloMunich_CODE = Convert.ToString(Session[SessionConstants.ApolloMunich_CODE]);
    //    string BS_Star_Payer_Code = Convert.ToString(Session[SessionConstants.BS_Star_Payer_Code]);
    //    string BS_Religare_PayerCode = Convert.ToString(Session[SessionConstants.BS_Religare_PayerCode]);
    //    string bajaj_integrationpayer = Convert.ToString(Session[SessionConstants.BAJAJ_PAYER_CODE]);
    //    string bajaj_emailpayer = Convert.ToString(Session[SessionConstants.BAJAJ_PAYER_CODE_EMAIL]);
    //    string hdfc_payercode = Convert.ToString(Session[SessionConstants.HDFC_PAYER_CODE]);
    //    string ewa_payercode = Convert.ToString(Session[SessionConstants.EWA_PAYER_CODE]);
    //    string medsave_payercode = Convert.ToString(Session[SessionConstants.MEDSAVE_PAYER_CODE]);
    //    string mediasis_payercode = Convert.ToString(Session[SessionConstants.MEDIASIS_PAYER_CODE]);
    //    string UHC_payercode = Convert.ToString(Session[SessionConstants.UHC_PAYER_CODE]);
    //    string BS_Hdfc_Payer_Code = Convert.ToString(Session[SessionConstants.BS_Hdfc_Payer_Code]);
    //    string BS_Icici_PayerCode = Convert.ToString(Session[SessionConstants.BS_Icici_PayerCode]);
    //    string BS_Bajaj_PayerCode = Convert.ToString(Session[SessionConstants.BS_Bajaj_PayerCode]);
    //    string vidal_payercode = Convert.ToString(Session[SessionConstants.VIDAL_PAYER_CODE]);
    //    string Bs_Paramount_PayerCode = Convert.ToString(Session[SessionConstants.BS_Paramount_PayerCode]);
    //    string Mediassist_Code = commonModel.GetClaimsConfigValue("BS_Mediassit_Code");
    //    string BS_Star_New_PayerCode = commonModel.GetClaimsConfigValue("BS_Star_NEW_Payer_Code");
    //    string BS_Reliance_PayerCode = commonModel.GetClaimsConfigValue(SessionConstants.BS_Reliance_PayerCode); //Change By Rahul
    //    string Navi_PayerCode = commonModel.GetClaimsConfigValue(SessionConstants.BS_Navi_Code);
    //    string BS_Star_Shpv_PayerCode = commonModel.GetClaimsConfigValue(SessionConstants.BS_Star_Shpv_Payer_Code);

    //    BeneficiarySearchModel objBene = null;
    //    DataTable dtmemdata = new DataTable();
    //    string strPayerName = string.Empty;
    //    try
    //    {
    //        //dtmemdata.Columns.Add("Name");
    //        //dtmemdata.Columns.Add("CardNo");
    //        //dtmemdata.Columns.Add("PolicyNo");
    //        //dtmemdata.Columns.Add("Age");
    //        //dtmemdata.Columns.Add("DOB");
    //        //dtmemdata.Columns.Add("MobileNo");
    //        //dtmemdata.Columns.Add("Gender");
    //        //dtmemdata.Columns.Add("EmployeeId");
    //        //dtmemdata.Columns.Add("corporateName");
    //        //dtmemdata.Columns.Add("InsuranceId");
    //        //dtmemdata.Columns.Add("Insurance");
    //        //dtmemdata.Columns.Add("GenderId");
    //        //dtmemdata.Columns.Add("RelationshipId");
    //        //dtmemdata.Columns.Add("Relationship");
    //        //dtmemdata.Columns.Add("BajajServiceName");
    //        //dtmemdata.Columns.Add("EmailId");
    //        //dtmemdata.Columns.Add("PolicyStartDate");
    //        //dtmemdata.Columns.Add("PolicyEndDate");
    //        //dtmemdata.Columns.Add("MemberStatus");
    //        //dtmemdata.Columns.Add("Occupation");
    //        //dtmemdata.Columns.Add("SumInsured");
    //        //dtmemdata.Columns.Add("PolicyStatus");
    //        //dtmemdata.Columns.Add("RenewalStatus");
    //        ////dtmemdata.Columns.Add("resignDate");
    //        //dtmemdata.Columns.Add("PolicyType");
    //        //dtmemdata.Columns.Add("State");
    //        //dtmemdata.Columns.Add("City");
    //        //dtmemdata.Columns.Add("Address");
    //        //dtmemdata.Columns.Add("Pincode");
    //        //dtmemdata.Columns.Add("PrimaryMember");
    //        string portalUrl = string.Empty; string portalUsername = string.Empty; string portalPassword = string.Empty;
    //        objBene = new BeneficiarySearchModel(); DataSet dsPortalDetails = new DataSet();
    //        if (entitytype == "AG" && userRole == "PreAuthorizer")
    //        {
    //           string ProviderCode = Convert.ToString(Session["Aggprovidercode"]);
    //            dsPortalDetails = objrpapayer.getPortalCredential(tpaCode, ProviderCode);
    //        }
    //        else
    //        {
    //            dsPortalDetails = objrpapayer.getPortalCredential(tpaCode, entityCode);
    //        }
    //        if (FHPL_PAYER_CODE.Contains(tpaCode))
    //        {
    //            strPayerName = "FHPL";
    //           // ErrorMsg = DynamicMemValPopup_DataValidation("");
    //            if (string.IsNullOrEmpty(ErrorMsg))
    //            {
    //                DataSet dsRPAStandingData = (DataSet)Session["RPAStandingData"];
    //                if (dsPortalDetails != null && dsPortalDetails.Tables.Count > 0 && dsPortalDetails.Tables[0].Rows.Count > 0)
    //                {
    //                    portalUrl = Convert.ToString(dsPortalDetails.Tables[0].Rows[0]["portal_url"]);
    //                    portalUsername = Convert.ToString(dsPortalDetails.Tables[0].Rows[0]["portal_user_id"]);
    //                    portalPassword = Convert.ToString(dsPortalDetails.Tables[0].Rows[0]["portal_password"]);
    //                    if (!string.IsNullOrEmpty(portalUrl) && !string.IsNullOrEmpty(portalUsername) && !string.IsNullOrEmpty(portalPassword))
    //                    {
    //                        FHPLMemberDetails objFHPL = new FHPLMemberDetails();
    //                        RN.MOBILE_COMMON.FHPLBeneficiaryRequest objfhppl = new RN.MOBILE_COMMON.FHPLBeneficiaryRequest();
    //                        //objfhppl.UHID = txtMemVal_MemberId.Text;
    //                        objfhppl.PortalUrl = portalUrl;
    //                        objfhppl.PortalUserName = portalUsername;
    //                        objfhppl.PortalPassword = portalPassword;
    //                        //objfhppl.InsuranceId = ddlMemVal_Ins.SelectedValue;
    //                        string PostData = JsonConvert.SerializeObject(objfhppl);
    //                        string APIResponse = objBene.GetBeneficiaryDetails(PostData, Convert.ToString(Session["TpaCode"]));
    //                        objFHPL = JsonConvert.DeserializeObject<FHPLMemberDetails>(APIResponse.Replace("\"{", "{").Replace("}\"", "}").Replace("\\\"", "\""));
    //                        if (objFHPL != null && !string.IsNullOrEmpty(objFHPL.PatientName))
    //                        {
    //                            //if (dsRPAStandingData != null && dsRPAStandingData.Tables.Count > 0 && dsRPAStandingData.Tables[0].Rows.Count > 0)
    //                            //{
    //                            //    string strGenderRnID = Convert.ToString(dsRPAStandingData.Tables[0].Select("rpapayer_name='" + objFHPL.Gender + "' and data_type='Gender'")[0]["rn_id"]);
    //                            //    string strInsuranceRnId = Convert.ToString(dsRPAStandingData.Tables[0].Select("rpapayer_name='" + ddlMemVal_Ins.SelectedItem.Text + "' and data_type='Insurance'")[0]["rn_id"]);
    //                            //    string strRelationRnID = Convert.ToString(dsRPAStandingData.Tables[0].Select("rpapayer_name='" + objFHPL.Relation + "' and data_type='Relation'")[0]["rn_id"]);

    //                            //    DataRow dtr = dtmemdata.NewRow();
    //                            //    dtr["Name"] = objFHPL.PatientName;
    //                            //    dtr["CardNo"] = txtMemVal_MemberId.Text;
    //                            //    dtr["PolicyNo"] = objFHPL.PolicyNo;
    //                            //    dtr["GenderId"] = strGenderRnID;
    //                            //    dtr["InsuranceId"] = strInsuranceRnId;
    //                            //    dtr["RelationshipId"] = strRelationRnID;
    //                            //    dtr["DOB"] = objFHPL.DOB;
    //                            //    dtr["Age"] = objFHPL.Age;
    //                            //    dtr["MobileNo"] = objFHPL.MobileNo;
    //                            //    dtmemdata.Rows.Add(dtr);

    //                            //    if (dtmemdata != null && dtmemdata.Rows.Count > 0)
    //                            //    {
    //                            //        grdMemVal.DataSource = dtmemdata;
    //                            //        grdMemVal.DataBind();
    //                            //        grdMemVal.Visible = true;
    //                            //    }
    //                            //}
    //                            //else
    //                            //{
    //                            //    ErrorMsg += "<br/> Portal standing data not configured.";
    //                            //}
    //                        }
    //                        else
    //                        {
    //                            if (Convert.ToString(Session["force_submit"]) != "1")
    //                            {
    //                                ErrorMsg += "<br/><span style='Color:red'> Member validation failed for " + strPayerName + "</span>. Please enter correct member id and retry or else case will be sent through email which will <span style='Color:red'>delay processing</span>.";
    //                                //EnableEmailSendBtn();
    //                            }
    //                            else
    //                            {
    //                                ErrorMsg += "<br/><span style='Color:red'> Member validation failed for " + strPayerName + "</span>. Please Search by entering the Numerical only or click on Cancel to go-ahead with Submissions <span style='Color:red'>Note: This case may be delayed.</span>";
    //                            }
    //                        }
    //                    }
    //                    else
    //                    {
    //                        ErrorMsg += "<br/> Portal credential not configured.";
    //                    }
    //                }
    //                else
    //                {
    //                    ErrorMsg += "</br> Portal Credentials not configured.";
    //                }
    //            }
    //        }
    //        //else if (BS_Star_Payer_Code.Contains(tpaCode))
    //        //{
    //        //    strPayerName = "Star";


    //        //    if (string.IsNullOrEmpty(ErrorMsg))
    //        //    {
    //        //        if (dsPortalDetails != null && dsPortalDetails.Tables.Count > 0 && dsPortalDetails.Tables[0].Rows.Count > 0)
    //        //        {
    //        //            portalUrl = Convert.ToString(dsPortalDetails.Tables[0].Rows[0]["portal_url"]);
    //        //            portalUsername = Convert.ToString(dsPortalDetails.Tables[0].Rows[0]["portal_user_id"]);
    //        //            portalPassword = Convert.ToString(dsPortalDetails.Tables[0].Rows[0]["portal_password"]);

    //        //            if (!string.IsNullOrEmpty(portalUrl) && !string.IsNullOrEmpty(portalUsername) && !string.IsNullOrEmpty(portalPassword))
    //        //            {
    //        //                RN.MOBILE_COMMON.StarBeneficiaryRequest obj = new RN.MOBILE_COMMON.StarBeneficiaryRequest();
    //        //                if (!string.IsNullOrEmpty(txtMemVal_MemberId.Text))
    //        //                    obj.CardNo = txtMemVal_MemberId.Text;
    //        //                else
    //        //                    obj.CardNo = "";

    //        //                obj.PortalUrl = portalUrl;
    //        //                obj.PortalUserName = portalUsername;
    //        //                obj.PortalPassword = portalPassword;

    //        //                if (!string.IsNullOrEmpty(txtMemVal_EmployeeId.Text))
    //        //                    obj.EmployeeId = txtMemVal_EmployeeId.Text;
    //        //                else
    //        //                    obj.EmployeeId = "";

    //        //                if (!string.IsNullOrEmpty(txtMemVal_IntimationNo.Text))
    //        //                    obj.IntimationNo = txtMemVal_IntimationNo.Text;
    //        //                else
    //        //                    obj.IntimationNo = "";

    //        //                if (!string.IsNullOrEmpty(txtMemVal_PolicyNo.Text))
    //        //                    obj.PolicyNo = txtMemVal_PolicyNo.Text;
    //        //                else
    //        //                    obj.PolicyNo = "";

    //        //                if (rdoMemVal_Retail.Checked)
    //        //                    obj.IsCorporate = false;
    //        //                else
    //        //                    obj.IsCorporate = true;

    //        //                List<RN.MOBILE_COMMON.StarMemberDetails> objStar = new List<RN.MOBILE_COMMON.StarMemberDetails>();
    //        //                string PostData = JsonConvert.SerializeObject(obj);
    //        //                string APIResponse = objBene.GetBeneficiaryDetails(PostData, Convert.ToString(Session["TpaCode"]));

    //        //                objStar = JsonConvert.DeserializeObject<List<RN.MOBILE_COMMON.StarMemberDetails>>(APIResponse.Replace("\"[", "[").Replace("]\"", "]").Replace("\\\"", "\""));
    //        //                if (objStar != null && objStar.Count > 0 && string.IsNullOrEmpty(objStar[0].ErrMsg))
    //        //                {
    //        //                    List<RN.MOBILE_COMMON.StarMemberDetails> objStar_main = new List<RN.MOBILE_COMMON.StarMemberDetails>();
    //        //                    objStar_main = objStar.Where(x => !x.PatientName.ToLower().Contains("select")).ToList();
    //        //                    if (objStar_main != null && objStar_main.Count > 0 && string.IsNullOrEmpty(objStar_main[0].ErrMsg))
    //        //                    {
    //        //                        foreach (RN.MOBILE_COMMON.StarMemberDetails objhd in objStar_main)
    //        //                        {
    //        //                            DataRow dtr = dtmemdata.NewRow();
    //        //                            dtr["Name"] = objhd.PatientName;
    //        //                            dtr["CardNo"] = objhd.CardNo;
    //        //                            dtr["PolicyNo"] = objhd.PolicyNo;
    //        //                            dtr["MobileNo"] = objhd.MobileNo;
    //        //                            dtr["corporateName"] = objhd.CorporateName;
    //        //                            dtmemdata.Rows.Add(dtr);
    //        //                        }

    //        //                        if (dtmemdata != null && dtmemdata.Rows.Count > 0)
    //        //                        {
    //        //                            grdMemVal.DataSource = dtmemdata;
    //        //                            grdMemVal.DataBind();
    //        //                            grdMemVal.Visible = true;
    //        //                        }
    //        //                    }
    //        //                    else
    //        //                    {
    //        //                        if (Convert.ToString(Session["force_submit"]) != "1")
    //        //                        {
    //        //                            ErrorMsg += "<br/><span style='Color:red'> Member validation failed for " + strPayerName + "</span>. Please enter correct member id and retry or else case will be sent through email which will <span style='Color:red'>delay processing</span>.";
    //        //                            EnableEmailSendBtn();
    //        //                        }
    //        //                        else
    //        //                        {
    //        //                            ErrorMsg += "<br/><span style='Color:red'> Member validation failed for " + strPayerName + "</span>. Please click on Cancel to go-ahead with Submissions <span style='Color:red'>Note: This case may be delayed.</span>";
    //        //                        }
    //        //                    }
    //        //                }
    //        //                else
    //        //                {
    //        //                    if (Convert.ToString(Session["force_submit"]) != "1")
    //        //                    {
    //        //                        ErrorMsg += "<br/><span style='Color:red'> Member validation failed for " + strPayerName + "</span>. Please enter correct member id and retry or else case will be sent through email which will <span style='Color:red'>delay processing</span>.";
    //        //                        EnableEmailSendBtn();
    //        //                    }
    //        //                    else
    //        //                    {
    //        //                        ErrorMsg += "<br/><span style='Color:red'> Member validation failed for " + strPayerName + "</span>. Please click on Cancel to go-ahead with Submissions <span style='Color:red'>Note: This case may be delayed.</span>";
    //        //                    }
    //        //                }
    //        //            }
    //        //            else
    //        //            {
    //        //                ErrorMsg += "</br> Portal credential not configured.";
    //        //            }
    //        //        }
    //        //        else
    //        //        {
    //        //            ErrorMsg += "</br> Portal Credentials not configured.";
    //        //        }
    //        //    }
    //        //}
    //        //else if (BS_Religare_PayerCode.Contains(tpaCode))
    //        //{
    //        //    strPayerName = "Care Health";
    //        //    ErrorMsg = DynamicMemValPopup_DataValidation("");
    //        //    if (string.IsNullOrEmpty(ErrorMsg))
    //        //    {
    //        //        if (dsPortalDetails != null && dsPortalDetails.Tables.Count > 0 && dsPortalDetails.Tables[0].Rows.Count > 0)
    //        //        {
    //        //            RN.MOBILE_COMMON.ReligareMemberDetails objReligareMem = new RN.MOBILE_COMMON.ReligareMemberDetails();
    //        //            portalUrl = Convert.ToString(dsPortalDetails.Tables[0].Rows[0]["portal_url"]);
    //        //            portalUsername = Convert.ToString(dsPortalDetails.Tables[0].Rows[0]["portal_user_id"]);
    //        //            portalPassword = Convert.ToString(dsPortalDetails.Tables[0].Rows[0]["portal_password"]);

    //        //            RN.MOBILE_COMMON.ReligareBeneficiaryRequest objreligarerst = new RN.MOBILE_COMMON.ReligareBeneficiaryRequest();
    //        //            objreligarerst.UHID = txtMemVal_MemberId.Text;
    //        //            objreligarerst.PortalUrl = portalUrl;
    //        //            objreligarerst.PortalUserName = portalUsername;
    //        //            objreligarerst.PortalPassword = portalPassword;
    //        //            if (entitytype == "AG" && userRole == "PreAuthorizer")
    //        //            {
    //        //                objreligarerst.HospCode = Convert.ToString(Session["Aggprovidercode"]);
    //        //            }
    //        //            else
    //        //            {
    //        //                objreligarerst.HospCode = entityCode;
    //        //            }
    //        //            string PostData = JsonConvert.SerializeObject(objreligarerst);
    //        //            string APIResponse = objBene.GetBeneficiaryDetails(PostData, Convert.ToString(Session["TpaCode"]));
    //        //            objReligareMem = JsonConvert.DeserializeObject<RN.MOBILE_COMMON.ReligareMemberDetails>(APIResponse.Replace("\"{", "{").Replace("}\"", "}").Replace("\\\"", "\""));
    //        //            if (objReligareMem != null && !string.IsNullOrEmpty(objReligareMem.PatientName) && string.IsNullOrEmpty(objReligareMem.ErrMsg))
    //        //            {
    //        //                DataRow dtr = dtmemdata.NewRow();
    //        //                dtr["Name"] = objReligareMem.PatientName;
    //        //                dtr["CardNo"] = txtMemVal_MemberId.Text;
    //        //                dtr["PolicyNo"] = objReligareMem.PolicyNo;
    //        //                dtr["GenderId"] = "";
    //        //                dtr["InsuranceId"] = "";
    //        //                dtr["RelationshipId"] = "";
    //        //                dtr["DOB"] = "";
    //        //                dtr["Age"] = objReligareMem.Age;
    //        //                dtr["MobileNo"] = "";
    //        //                dtr["Gender"] = objReligareMem.Gender;
    //        //                dtr["corporateName"] = objReligareMem.CorporateName;
    //        //                dtmemdata.Rows.Add(dtr);

    //        //                if (dtmemdata != null && dtmemdata.Rows.Count > 0)
    //        //                {
    //        //                    grdMemVal.DataSource = dtmemdata;
    //        //                    grdMemVal.DataBind();
    //        //                    grdMemVal.Visible = true;
    //        //                }
    //        //            }
    //        //            else
    //        //            {
    //        //                if (Convert.ToString(Session["force_submit"]) != "1")
    //        //                {
    //        //                    ErrorMsg += "<br/><span style='Color:red'> Member validation failed for " + strPayerName + "</span>. Please enter correct member id and retry or else case will be sent through email which will <span style='Color:red'>delay processing</span>.";
    //        //                    EnableEmailSendBtn();
    //        //                }
    //        //                else
    //        //                {
    //        //                    ErrorMsg += "<br/><span style='Color:red'> Member validation failed for " + strPayerName + "</span>. Please Search by entering the Numerical only or click on Cancel to go-ahead with Submissions <span style='Color:red'>Note: This case may be delayed.</span>";
    //        //                }
    //        //            }
    //        //        }
    //        //        else
    //        //        {
    //        //            ErrorMsg += "</br> Portal Credentials not configured.";
    //        //        }
    //        //    }
    //        //}
    //        //else if (BS_Bajaj_PayerCode.Contains(tpaCode))
    //        //{
    //        //    if (rdoMemVal_Retail.Checked)
    //        //        ErrorMsg = DynamicMemValPopup_DataValidation("R");
    //        //    else
    //        //        ErrorMsg = DynamicMemValPopup_DataValidation("C");

    //        //    if (string.IsNullOrEmpty(ErrorMsg))
    //        //    {
    //        //        string bajajnew = commonModel.GetClaimsConfigValue("BAJAJ_NEW_PORTAL");
    //        //        List<RN.MOBILE_COMMON.BajajMemberDetails> lstMemDet = new List<RN.MOBILE_COMMON.BajajMemberDetails>();
    //        //        RN.MOBILE_COMMON.BajajBeneficiaryRequest objbajaj = new RN.MOBILE_COMMON.BajajBeneficiaryRequest();

    //        //        if (bajajnew.ToUpper() != "YES")
    //        //        {
    //        //            if (dsPortalDetails != null && dsPortalDetails.Tables.Count > 0 && dsPortalDetails.Tables[0].Rows.Count > 0)
    //        //            {
    //        //                portalUrl = Convert.ToString(dsPortalDetails.Tables[0].Rows[0]["portal_url"]);
    //        //                portalUsername = Convert.ToString(dsPortalDetails.Tables[0].Rows[0]["portal_user_id"]);
    //        //                portalPassword = Convert.ToString(dsPortalDetails.Tables[0].Rows[0]["portal_password"]);

    //        //                objbajaj.PortalUrl = portalUrl;
    //        //                objbajaj.PortalUserName = portalUsername;
    //        //                objbajaj.PortalPassword = portalPassword;
    //        //                if (!string.IsNullOrEmpty(txtMemVal_PolicyNo.Text))
    //        //                {
    //        //                    objbajaj.PolicyNo = txtMemVal_PolicyNo.Text;
    //        //                    objbajaj.IsCorporate = true;
    //        //                }
    //        //                objbajaj.memberId = txtMemVal_MemberId.Text;
    //        //                objbajaj.EmployeeId = txtMemVal_EmployeeId.Text;

    //        //                string PostData = JsonConvert.SerializeObject(objbajaj);
    //        //                string APIResponse = objBene.GetBeneficiaryDetails(PostData, tpaCode);
    //        //                lstMemDet = JsonConvert.DeserializeObject<List<RN.MOBILE_COMMON.BajajMemberDetails>>(APIResponse.Replace("\"[", "[").Replace("]\"", "]").Replace("\\\"", "\""));

    //        //                if (lstMemDet != null && lstMemDet.Count > 0)
    //        //                {
    //        //                    foreach (RN.MOBILE_COMMON.BajajMemberDetails objbm in lstMemDet)
    //        //                    {
    //        //                        DataRow dtr = dtmemdata.NewRow();
    //        //                        dtr["Name"] = objbm.PatName;
    //        //                        dtr["CardNo"] = objbm.MemberId;
    //        //                        dtr["PolicyNo"] = objbm.Policy_No;
    //        //                        dtr["DOB"] = objbm.DOB;
    //        //                        dtr["Gender"] = objbm.Gender;
    //        //                        dtr["BajajServiceName"] = objbm.servicename;
    //        //                        dtmemdata.Rows.Add(dtr);
    //        //                    }
    //        //                    if (dtmemdata != null && dtmemdata.Rows.Count > 0)
    //        //                    {
    //        //                        grdMemVal.DataSource = dtmemdata;
    //        //                        grdMemVal.DataBind();
    //        //                        grdMemVal.Visible = true;
    //        //                    }
    //        //                }
    //        //                else
    //        //                {
    //        //                    ErrorMsg += "</br> Member details not found.";
    //        //                }
    //        //            }
    //        //            else
    //        //            {
    //        //                ErrorMsg += "</br> Portal Credentials not configured.";
    //        //            }
    //        //        }
    //        //        else
    //        //        {
    //        //            objbajaj.PortalUrl = portalUrl;
    //        //            objbajaj.PortalUserName = portalUsername;
    //        //            objbajaj.PortalPassword = portalPassword;
    //        //            if (!string.IsNullOrEmpty(txtMemVal_PolicyNo.Text))
    //        //            {
    //        //                objbajaj.PolicyNo = txtMemVal_PolicyNo.Text;
    //        //                objbajaj.IsCorporate = true;
    //        //            }
    //        //            objbajaj.memberId = txtMemVal_MemberId.Text;
    //        //            objbajaj.EmployeeId = txtMemVal_EmployeeId.Text;

    //        //            string PostData = JsonConvert.SerializeObject(objbajaj);
    //        //            string APIResponse = objBene.GetBeneficiaryDetails(PostData, tpaCode);
    //        //            lstMemDet = JsonConvert.DeserializeObject<List<RN.MOBILE_COMMON.BajajMemberDetails>>(APIResponse.Replace("\"[", "[").Replace("]\"", "]").Replace("\\\"", "\""));

    //        //            if (lstMemDet != null && lstMemDet.Count > 0)
    //        //            {
    //        //                foreach (RN.MOBILE_COMMON.BajajMemberDetails objbm in lstMemDet)
    //        //                {
    //        //                    DataRow dtr = dtmemdata.NewRow();
    //        //                    dtr["Name"] = objbm.PatName;
    //        //                    dtr["CardNo"] = objbajaj.memberId;
    //        //                    dtr["PolicyNo"] = objbm.Policy_No;
    //        //                    dtr["DOB"] = objbm.DOB;
    //        //                    dtr["Gender"] = objbm.Gender;
    //        //                    dtr["EmployeeId"] = objbm.employeeCode;
    //        //                    dtr["MobileNo"] = objbm.mobileno;
    //        //                    dtr["BajajServiceName"] = objbm.servicename;
    //        //                    dtmemdata.Rows.Add(dtr);
    //        //                }
    //        //                if (dtmemdata != null && dtmemdata.Rows.Count > 0)
    //        //                {
    //        //                    grdMemVal.DataSource = dtmemdata;
    //        //                    grdMemVal.DataBind();
    //        //                    grdMemVal.Visible = true;
    //        //                }
    //        //            }
    //        //            else
    //        //            {
    //        //                ErrorMsg += "</br> Member details not found.";
    //        //            }
    //        //        }
    //        //    }
    //        //}
    //        //else if (BS_Hdfc_Payer_Code.Contains(tpaCode))
    //        //{
    //        //    strPayerName = "HDFC";
    //        //    if (rdoMemVal_Retail.Checked)
    //        //        ErrorMsg = DynamicMemValPopup_DataValidation("R");
    //        //    else
    //        //        ErrorMsg = DynamicMemValPopup_DataValidation("C");

    //        //    if (string.IsNullOrEmpty(ErrorMsg))
    //        //    {
    //        //        if (dsPortalDetails != null && dsPortalDetails.Tables.Count > 0 && dsPortalDetails.Tables[0].Rows.Count > 0)
    //        //        {
    //        //            portalUrl = Convert.ToString(dsPortalDetails.Tables[0].Rows[0]["portal_url"]);
    //        //            portalUsername = Convert.ToString(dsPortalDetails.Tables[0].Rows[0]["portal_user_id"]);
    //        //            portalPassword = Convert.ToString(dsPortalDetails.Tables[0].Rows[0]["portal_password"]);

    //        //            RN.MOBILE_COMMON.HDFCBeneficiaryRequest obj = new RN.MOBILE_COMMON.HDFCBeneficiaryRequest();
    //        //            obj.CardNo = string.IsNullOrEmpty(txtMemVal_MemberId.Text) ? "" : txtMemVal_MemberId.Text;
    //        //            obj.PortalUrl = portalUrl;
    //        //            obj.PolicyNo = string.IsNullOrEmpty(txtMemVal_PolicyNo.Text) ? "" : txtMemVal_PolicyNo.Text;
    //        //            obj.PortalUserName = portalUsername;
    //        //            obj.PortalPassword = portalPassword;

    //        //            if (rdoMemVal_Retail.Checked)
    //        //                obj.PolicyType = "2";
    //        //            else
    //        //                obj.PolicyType = "1";

    //        //            obj.EmpID = string.IsNullOrEmpty(txtMemVal_EmployeeId.Text) ? "" : txtMemVal_EmployeeId.Text;

    //        //            string PostData = JsonConvert.SerializeObject(obj);
    //        //            string APIResponse = objBene.GetBeneficiaryDetails(PostData, Convert.ToString(Session["TpaCode"]));
    //        //            List<RN.MOBILE_COMMON.HDFCMemberFullDetails> lstMemDet = new List<RN.MOBILE_COMMON.HDFCMemberFullDetails>();
    //        //            lstMemDet = JsonConvert.DeserializeObject<List<RN.MOBILE_COMMON.HDFCMemberFullDetails>>(APIResponse.Replace("\"[", "[").Replace("]\"", "]").Replace("\\\"", "\""));
    //        //            if (lstMemDet != null && lstMemDet.Count > 0)
    //        //            {
    //        //                foreach (RN.MOBILE_COMMON.HDFCMemberFullDetails objhd in lstMemDet)
    //        //                {
    //        //                    DataRow dtr = dtmemdata.NewRow();
    //        //                    dtr["Name"] = objhd.PatientName;
    //        //                    dtr["CardNo"] = objhd.CardNo;
    //        //                    dtr["PolicyNo"] = objhd.PolNo;
    //        //                    dtr["Age"] = objhd.Age;
    //        //                    dtr["DOB"] = objhd.DOB;
    //        //                    dtr["MobileNo"] = objhd.MobileNo;
    //        //                    dtr["Gender"] = objhd.Gender;
    //        //                    dtr["EmployeeId"] = objhd.EMP_ID;
    //        //                    dtr["corporateName"] = objhd.Industry;
    //        //                    dtr["Relationship"] = objhd.Relation;
    //        //                    dtmemdata.Rows.Add(dtr);
    //        //                }

    //        //                if (dtmemdata != null && dtmemdata.Rows.Count > 0)
    //        //                {
    //        //                    grdMemVal.DataSource = dtmemdata;
    //        //                    grdMemVal.DataBind();
    //        //                    grdMemVal.Visible = true;
    //        //                }
    //        //            }
    //        //            else
    //        //            {
    //        //                if (Convert.ToString(Session["force_submit"]) != "1")
    //        //                {
    //        //                    ErrorMsg += "<br/><span style='Color:red'> Member validation failed for " + strPayerName + "</span>. Please enter correct member id and retry or else case will be sent through email which will <span style='Color:red'>delay processing</span>.";
    //        //                    EnableEmailSendBtn();
    //        //                }
    //        //                else
    //        //                {
    //        //                    ErrorMsg += "<br/><span style='Color:red'> Member validation failed for " + strPayerName + "</span>. Please click on Cancel to go-ahead with Submissions <span style='Color:red'>Note: This case may be delayed.</span>";
    //        //                }

    //        //            }
    //        //        }
    //        //    }
    //        //}
    //        //else if (vidal_payercode.Contains(tpaCode))
    //        //{
    //        //    if (rdoMemVal_Retail.Checked)
    //        //        ErrorMsg = DynamicMemValPopup_DataValidation("R");
    //        //    else
    //        //        ErrorMsg = DynamicMemValPopup_DataValidation("C");

    //        //    if (string.IsNullOrEmpty(ErrorMsg))
    //        //    {
    //        //        RN.MOBILE_COMMON.IPIntegration_vidal_enroll_request objvidal = new RN.MOBILE_COMMON.IPIntegration_vidal_enroll_request();
    //        //        objvidal.payercode = tpaCode;
    //        //        if (!string.IsNullOrEmpty(txtMemVal_MemberId.Text))
    //        //        {
    //        //            objvidal.enrollmentId = txtMemVal_MemberId.Text;
    //        //            objvidal.patientName = "";
    //        //            objvidal.policyNo = "";
    //        //            objvidal.policyType = "null";
    //        //            objvidal.employeeNo = "";
    //        //            objvidal.corporateName = "";
    //        //        }
    //        //        else if (!string.IsNullOrEmpty(txtMemVal_EmployeeId.Text))
    //        //        {
    //        //            objvidal.enrollmentId = "";
    //        //            objvidal.patientName = "";
    //        //            objvidal.policyNo = txtMemVal_PolicyNo.Text;
    //        //            if (!string.IsNullOrEmpty(txtMemVal_PolicyNo.Text))
    //        //            {
    //        //                objvidal.policyType = "COR";
    //        //            }
    //        //            else
    //        //            {
    //        //                objvidal.policyType = "null";
    //        //            }
    //        //            objvidal.employeeNo = txtMemVal_EmployeeId.Text;
    //        //            objvidal.corporateName = "";
    //        //        }
    //        //        else if (!string.IsNullOrEmpty(txtMemVal_PolicyNo.Text))
    //        //        {
    //        //            objvidal.enrollmentId = "";
    //        //            objvidal.patientName = "";
    //        //            objvidal.policyNo = txtMemVal_PolicyNo.Text;
    //        //            objvidal.policyType = "null";
    //        //            objvidal.employeeNo = "";
    //        //            objvidal.corporateName = "";
    //        //        }

    //        //        List<RN.MOBILE_COMMON.IPIntegration_vidal_enroll_resonse> lstMemDet = new List<RN.MOBILE_COMMON.IPIntegration_vidal_enroll_resonse>();
    //        //        string PostData = JsonConvert.SerializeObject(objvidal);
    //        //        string APIResponse = objBene.GetBeneficiaryDetails(PostData, Convert.ToString(Session["TpaCode"]));
    //        //        lstMemDet = JsonConvert.DeserializeObject<List<RN.MOBILE_COMMON.IPIntegration_vidal_enroll_resonse>>(APIResponse.Replace("\"[", "[").Replace("]\"", "]").Replace("\\\"", "\""));
    //        //        if (lstMemDet != null && lstMemDet[0].status == "SUCCESS")
    //        //        {
    //        //            foreach (RN.MOBILE_COMMON.result objvid in lstMemDet[0].result)
    //        //            {
    //        //                DataRow dtr = dtmemdata.NewRow();
    //        //                dtr["Name"] = objvid.patientName;
    //        //                dtr["CardNo"] = objvid.enrollmentId;
    //        //                dtr["PolicyNo"] = objvid.policyNo;
    //        //                dtr["EmployeeId"] = objvid.employeeNo;
    //        //                dtr["corporateName"] = objvid.insCompName;
    //        //                dtmemdata.Rows.Add(dtr);
    //        //            }

    //        //            if (dtmemdata != null && dtmemdata.Rows.Count > 0)
    //        //            {
    //        //                grdMemVal.DataSource = dtmemdata;
    //        //                grdMemVal.DataBind();
    //        //                grdMemVal.Visible = true;
    //        //            }
    //        //        }
    //        //        else
    //        //        {
    //        //            ErrorMsg += "</br> Member details not found.";
    //        //        }
    //        //    }
    //        //}
    //        //else if (Bs_Paramount_PayerCode.Contains(tpaCode))
    //        //{
    //        //    btnMemVal_Cancelbtn.Visible = true;
    //        //    btnMemVal_cancel.Visible = true;
    //        //    if (rdoMemVal_Retail.Checked)
    //        //        ErrorMsg = DynamicMemValPopup_DataValidation("R");
    //        //    else
    //        //        ErrorMsg = DynamicMemValPopup_DataValidation("C");

    //        //    if (string.IsNullOrEmpty(ErrorMsg))
    //        //    {

    //        //        RN.MOBILE_COMMON.ParamountBeneficiaryRequest objpararqst = new RN.MOBILE_COMMON.ParamountBeneficiaryRequest();

    //        //        if (rdoMemVal_Retail.Checked)
    //        //            objpararqst.IsCorp = false;
    //        //        else
    //        //            objpararqst.IsCorp = true;

    //        //        objpararqst.CardNo = txtMemVal_MemberId.Text;
    //        //        objpararqst.EmpId = txtMemVal_EmployeeId.Text;

    //        //        if (txtMemVal_PolicyNo.Text != string.Empty || txtMemVal_IntimationNo.Text != string.Empty)
    //        //        {
    //        //            objpararqst.insCardNo = txtMemVal_IntimationNo.Text;
    //        //            objpararqst.insName = ddlMemVal_Ins.SelectedValue;
    //        //            objpararqst.policyNo = txtMemVal_PolicyNo.Text;
    //        //            //objpararqst.IsCorp = true;
    //        //        }

    //        //        RN.MOBILE_COMMON.Paramount_Response lstMemDet = new RN.MOBILE_COMMON.Paramount_Response();
    //        //        string PostData = JsonConvert.SerializeObject(objpararqst);
    //        //        string APIResponse = objBene.GetBeneficiaryDetails(PostData, Convert.ToString(Session["TpaCode"]));
    //        //        lstMemDet = JsonConvert.DeserializeObject<RN.MOBILE_COMMON.Paramount_Response>(APIResponse.Replace("\"{", "{").Replace("}\"", "}").Replace("\\\"", "\""));
    //        //        if (!(System.Text.RegularExpressions.Regex.IsMatch(txtMemVal_MemberId.Text, "[^0-9]")))
    //        //        {
    //        //            if (lstMemDet != null)
    //        //            {
    //        //                if ((ddlMemVal_Ins.SelectedValue != null && txtMemVal_IntimationNo.Text != string.Empty) || (ddlMemVal_Ins.SelectedValue != null && txtMemVal_PolicyNo.Text != string.Empty) || txtMemVal_MemberId.Text != string.Empty)
    //        //                {
    //        //                    if (string.IsNullOrEmpty(lstMemDet.ErrMsg))
    //        //                    {
    //        //                        if (lstMemDet.MemDet != null)
    //        //                        {
    //        //                            if (lstMemDet.MemDet.Count > 0)
    //        //                            {
    //        //                                foreach (RN.MOBILE_COMMON.Paramount_Response.Paramount_MemberDetails objvid in lstMemDet.MemDet)
    //        //                                {
    //        //                                    DataRow dtr = dtmemdata.NewRow();
    //        //                                    dtr["Name"] = objvid.Name;
    //        //                                    dtr["CardNo"] = objvid.CardNo;
    //        //                                    dtr["PolicyNo"] = objvid.PolicyNo;
    //        //                                    dtr["Age"] = objvid.Age;
    //        //                                    dtr["DOB"] = objvid.DOB;
    //        //                                    dtr["MobileNo"] = objvid.PhoneNo;
    //        //                                    dtr["Gender"] = objvid.Gender;
    //        //                                    dtr["EmployeeId"] = objvid.EmployeeId;
    //        //                                    dtr["Insurance"] = objvid.InsuredName;
    //        //                                    dtr["EmailId"] = objvid.EmailId;
    //        //                                    dtr["PolicyStartDate"] = DateTime.ParseExact(objvid.PolicyStartDate.ToString().Split(' ')[0].Trim(), "MM/dd/yyyy", CultureInfo.InvariantCulture).ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);// Convert.ToDateTime(objvid.PolicyStartDate).ToString("dd/MM/yyyy");
    //        //                                    dtr["PolicyEndDate"] = DateTime.ParseExact(objvid.PolicyEndDate.ToString().Split(' ')[0].Trim(), "MM/dd/yyyy", CultureInfo.InvariantCulture).ToString("dd/MM/yyyy", CultureInfo.InvariantCulture); //Convert.ToDateTime(objvid.PolicyEndDate).ToString("dd/MM/yyyy");
    //        //                                    dtr["PolicyStatus"] = objvid.PolicyStatus;
    //        //                                    //if (!string.IsNullOrEmpty(objvid.resignDate))
    //        //                                    //{
    //        //                                    //    dtr["resignDate"] = DateTime.ParseExact(objvid.resignDate.ToString().Split(' ')[0].Trim(), "MM/dd/yyyy", CultureInfo.InvariantCulture).ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
    //        //                                    //}
    //        //                                    dtr["PolicyType"] = objvid.TypeofPolicy;
    //        //                                    dtmemdata.Rows.Add(dtr);
    //        //                                }

    //        //                                if (dtmemdata != null && dtmemdata.Rows.Count > 0)
    //        //                                {
    //        //                                    grdMemVal.DataSource = dtmemdata;
    //        //                                    grdMemVal.DataBind();
    //        //                                    grdMemVal.Visible = true;
    //        //                                }

    //        //                            }
    //        //                        }
    //        //                        else
    //        //                        {
    //        //                            ErrorMsg += "</br> Member details not found.";
    //        //                        }
    //        //                    }
    //        //                    else
    //        //                    {
    //        //                        ErrorMsg += "</br> Member details not found.";   //Please select Insurance. 
    //        //                    }
    //        //                }
    //        //                else
    //        //                {
    //        //                    ErrorMsg += "</br> Member details not found.";   //Please select Insurance. 
    //        //                }
    //        //            }
    //        //            else
    //        //            {
    //        //                ErrorMsg += lstMemDet.ErrMsg;
    //        //            }
    //        //        }
    //        //        else
    //        //        {
    //        //            txtMemVal_MemberId.Text = string.Empty;
    //        //            lblMemVal_Msg.ForeColor = System.Drawing.Color.Red;
    //        //            ErrorMsg += "Please Enter only numeric value for Id Card No";
    //        //        }
    //        //    }
    //        //    else
    //        //    {
    //        //        if (!(ErrorMsg.ToLower().Contains("please select") || ErrorMsg.ToLower().Contains("please enter")))
    //        //        {
    //        //            ErrorMsg += "</br> Member details not found.";
    //        //        }
    //        //    }
    //        //}
    //        //else if (Mediassist_Code.Contains(tpaCode))
    //        //{
    //        //    if (rdoMemVal_Retail.Checked)
    //        //        ErrorMsg = DynamicMemValPopup_DataValidation("R");
    //        //    else
    //        //        ErrorMsg = DynamicMemValPopup_DataValidation("C");
    //        //    if (string.IsNullOrEmpty(ErrorMsg))
    //        //    {
    //        //        if (dsPortalDetails != null && dsPortalDetails.Tables.Count > 0 && dsPortalDetails.Tables[0].Rows.Count > 0)
    //        //        {
    //        //            portalUrl = Convert.ToString(dsPortalDetails.Tables[0].Rows[0]["portal_url"]);
    //        //            portalUsername = Convert.ToString(dsPortalDetails.Tables[0].Rows[0]["portal_user_id"]);
    //        //            portalPassword = Convert.ToString(dsPortalDetails.Tables[0].Rows[0]["portal_password"]);
    //        //        }
    //        //        //if (!string.IsNullOrEmpty(portalUsername) && !string.IsNullOrEmpty(portalPassword))
    //        //        //{
    //        //        RN.MOBILE_COMMON.MediassitBenRequest objMediassit = null;
    //        //        List<RN.MOBILE_COMMON.MediMemDet> lstMedMem = new List<RN.MOBILE_COMMON.MediMemDet>();
    //        //        objMediassit = new RN.MOBILE_COMMON.MediassitBenRequest();

    //        //        objMediassit.Name = txtMemVal_MemberName.Text;
    //        //        objMediassit.Corporate = txtMemVal_CorporateName.Text;
    //        //        objMediassit.EmpId = txtMemVal_EmployeeId.Text;
    //        //        objMediassit.MAID = txtMemVal_MemberId.Text;
    //        //        objMediassit.PolicyNo = txtMemVal_PolicyNo.Text;
    //        //        objMediassit.portalUrl = portalUrl;
    //        //        objMediassit.portalUserId = portalUsername;
    //        //        objMediassit.portalPwd = portalPassword;

    //        //        string PostData = JsonConvert.SerializeObject(objMediassit);
    //        //        string APIResponse = objBene.GetBeneficiaryDetails_Medibuddy(PostData, Convert.ToString(Session["TpaCode"]));
    //        //        try
    //        //        {
    //        //            lstMedMem = JsonConvert.DeserializeObject<List<RN.MOBILE_COMMON.MediMemDet>>(APIResponse.Replace("\"[", "[").Replace("]\"", "]").Replace("\\\"", "\""));
    //        //        }
    //        //        catch (Exception)
    //        //        {

    //        //        }

    //        //        if (lstMedMem != null && lstMedMem.Count > 0)
    //        //        {
    //        //            foreach (RN.MOBILE_COMMON.MediMemDet objbm in lstMedMem)
    //        //            {
    //        //                DataRow dtr = dtmemdata.NewRow();
    //        //                dtr["Name"] = objbm.PatName;
    //        //                dtr["CardNo"] = objbm.MAID;
    //        //                dtr["EmployeeId"] = objbm.EmpId;
    //        //                if (objbm.Gender == "M")
    //        //                    dtr["Gender"] = "Male";
    //        //                else if (objbm.Gender == "F")
    //        //                    dtr["Gender"] = "Female";

    //        //                dtr["Insurance"] = objbm.Insurance;
    //        //                dtr["Relationship"] = objbm.Relation;
    //        //                dtr["PolicyNo"] = objbm.PolicyNo;
    //        //                dtr["Age"] = objbm.Age;

    //        //                if (!rdoMemVal_Retail.Checked)
    //        //                {
    //        //                    dtr["corporateName"] = objbm.PolicyHolder;
    //        //                }
    //        //                dtmemdata.Rows.Add(dtr);
    //        //            }
    //        //            if (dtmemdata != null && dtmemdata.Rows.Count > 0)
    //        //            {
    //        //                grdMemVal.DataSource = dtmemdata;
    //        //                grdMemVal.DataBind();
    //        //                grdMemVal.Visible = true;
    //        //            }
    //        //        }
    //        //        else
    //        //        {
    //        //            ErrorMsg += "</br> Member details not found.";
    //        //        }
    //        //        //}
    //        //        //else
    //        //        //{
    //        //        //    ErrorMsg += "</br> Portal Credentials not configured.";
    //        //        //}

    //        //        //else
    //        //        //{
    //        //        //    ErrorMsg += "</br> Portal Credentials not configured.";
    //        //        //}
    //        //    }
    //        //}
    //        //else if (BS_Icici_PayerCode.Contains(tpaCode))
    //        //{
    //        //    strPayerName = "ICICI";
    //        //    if (dsPortalDetails != null && dsPortalDetails.Tables.Count > 0 && dsPortalDetails.Tables[0].Rows.Count > 0)
    //        //    {
    //        //        portalUrl = Convert.ToString(dsPortalDetails.Tables[0].Rows[0]["portal_url"]);
    //        //        portalUsername = Convert.ToString(dsPortalDetails.Tables[0].Rows[0]["portal_user_id"]);
    //        //        portalPassword = Convert.ToString(dsPortalDetails.Tables[0].Rows[0]["portal_password"]);
    //        //        List<ICICIMEMDET> lstMemDet = new List<ICICIMEMDET>();
    //        //        RN.MOBILE_COMMON.IciciBeneficiaryRequest objRequest = new RN.MOBILE_COMMON.IciciBeneficiaryRequest();
    //        //        objRequest.UHID = txtMemVal_MemberId.Text;
    //        //        objRequest.PolicyNo = txtMemVal_PolicyNo.Text;
    //        //        objRequest.EmpId = txtMemVal_EmployeeId.Text;
    //        //        objRequest.PortalUrl = portalUrl;
    //        //        objRequest.PortalUserName = portalUsername;
    //        //        objRequest.PortalPassword = portalPassword;
    //        //        if (rdoMemVal_Retail.Checked)
    //        //        {
    //        //            if (string.IsNullOrEmpty(objRequest.UHID))
    //        //            {
    //        //                ErrorMsg += "</br> Please enter UHID.";
    //        //            }
    //        //        }
    //        //        if (string.IsNullOrEmpty(ErrorMsg))
    //        //        {

    //        //            string PostData = JsonConvert.SerializeObject(objRequest);
    //        //            string APIResponse = objBene.GetBeneficiaryDetails(PostData, Convert.ToString(Session["TpaCode"]));
    //        //            lstMemDet = JsonConvert.DeserializeObject<List<ICICIMEMDET>>(APIResponse.Replace("\"[", "[").Replace("]\"", "]").Replace("\\\"", "\""));

    //        //            if (lstMemDet != null && lstMemDet.Count > 0)
    //        //            {
    //        //                foreach (ICICIMEMDET objbm in lstMemDet)
    //        //                {
    //        //                    DataRow dtr = dtmemdata.NewRow();
    //        //                    dtr["Name"] = objbm.Name;
    //        //                    dtr["CardNo"] = objbm.Card_Number;
    //        //                    dtr["PolicyNo"] = objbm.Policy_Number;
    //        //                    dtr["Age"] = objbm.Age;
    //        //                    dtr["Gender"] = objbm.Gender;
    //        //                    dtr["EmployeeId"] = objbm.EmpId;
    //        //                    dtr["Relationship"] = objbm.Relationship;
    //        //                    dtmemdata.Rows.Add(dtr);
    //        //                }
    //        //                if (dtmemdata != null && dtmemdata.Rows.Count > 0)
    //        //                {
    //        //                    grdMemVal.DataSource = dtmemdata;
    //        //                    grdMemVal.DataBind();
    //        //                    grdMemVal.Visible = true;
    //        //                }
    //        //            }
    //        //            else
    //        //            {
    //        //                if (Convert.ToString(Session["force_submit"]) != "1")
    //        //                {
    //        //                    ErrorMsg += "<br/><span style='Color:red'> Member validation failed for " + strPayerName + "</span>. Please enter correct member id and retry or else case will be sent through email which will <span style='Color:red'>delay processing</span>.";
    //        //                    EnableEmailSendBtn();
    //        //                }
    //        //                else
    //        //                {
    //        //                    ErrorMsg += "<br/><span style='Color:red'> Member validation failed for " + strPayerName + "</span>. Please click on Cancel to go-ahead with Submissions <span style='Color:red'>Note: This case may be delayed.</span>";
    //        //                }
    //        //            }
    //        //        }

    //        //    }
    //        //    else
    //        //    {
    //        //        ErrorMsg += "</br> Portal Credentials not configured.";
    //        //    }

    //        //}
    //        //else if (BS_Star_New_PayerCode.Contains(tpaCode))
    //        //{
    //        //    bool isValidated = false;
    //        //    strPayerName = "STAR";
    //        //    if (dsPortalDetails != null && dsPortalDetails.Tables.Count > 0 && dsPortalDetails.Tables[0].Rows.Count > 0)
    //        //    {
    //        //        portalUrl = Convert.ToString(dsPortalDetails.Tables[0].Rows[0]["portal_url"]);
    //        //        portalUsername = Convert.ToString(dsPortalDetails.Tables[0].Rows[0]["portal_user_id"]);
    //        //        portalPassword = Convert.ToString(dsPortalDetails.Tables[0].Rows[0]["portal_password"]);
    //        //        List<RN.Common.StarNewBenefList> lstStarNew = new List<StarNewBenefList>();

    //        //        if (rdoMemVal_Corporate.Checked)
    //        //        {
    //        //            if (txtMemVal_CorporateName.Text.Trim() == string.Empty)
    //        //            {
    //        //                ErrorMsg = "Enter company name.";
    //        //            }
    //        //            else if (txtMemVal_EmployeeId.Text.Trim() == string.Empty)
    //        //            {
    //        //                ErrorMsg = "Enter employee Id.";
    //        //            }
    //        //            else
    //        //            {
    //        //                isValidated = true;
    //        //            }
    //        //        }
    //        //        else
    //        //        {
    //        //            if (txtMemVal_PolicyNo.Text == string.Empty && txtMemVal_MemberId.Text == string.Empty)
    //        //            {
    //        //                ErrorMsg = "Enter policy no / Health Id.";
    //        //            }
    //        //            else
    //        //            {
    //        //                isValidated = true;
    //        //            }
    //        //        }

    //        //        if (isValidated)
    //        //        {
    //        //            RN.MOBILE_COMMON.StarNewBeneficiaryRequest objRequest = new RN.MOBILE_COMMON.StarNewBeneficiaryRequest();
    //        //            objRequest.CardNo = txtMemVal_MemberId.Text;
    //        //            objRequest.PolicyNo = txtMemVal_PolicyNo.Text;
    //        //            objRequest.EmployeeId = txtMemVal_EmployeeId.Text;
    //        //            objRequest.CompanyName = txtMemVal_CorporateName.Text;
    //        //            if (!string.IsNullOrEmpty(txtMemVal_MemberName.Text))
    //        //            {
    //        //                objRequest.PatientName = txtMemVal_MemberName.Text;
    //        //            }
    //        //            else
    //        //            {
    //        //                objRequest.PatientName = "Dummy";
    //        //            }
    //        //            objRequest.PortalUrl = portalUrl;
    //        //            objRequest.PortalUserName = portalUsername;
    //        //            objRequest.PortalPassword = portalPassword;
    //        //            string PostData = JsonConvert.SerializeObject(objRequest);
    //        //            string APIResponse = objBene.GetBeneficiaryDetails(PostData, Convert.ToString(Session["TpaCode"]));
    //        //            lstStarNew = JsonConvert.DeserializeObject<List<StarNewBenefList>>(APIResponse.Replace("\"[", "[").Replace("]\"", "]").Replace("\\\"", "\""));
    //        //            TextInfo textInfo = new CultureInfo("en-US", false).TextInfo;
    //        //            if (lstStarNew != null && lstStarNew.Count > 0)
    //        //            {
    //        //                foreach (StarNewBenefList objbm in lstStarNew)
    //        //                {
    //        //                    DataRow dtr = dtmemdata.NewRow();
    //        //                    dtr["Name"] = objbm.benefName;
    //        //                    dtr["CardNo"] = objbm.memberId;
    //        //                    dtr["PolicyNo"] = objbm.policyNo;
    //        //                    dtr["EmployeeId"] = objbm.priBenefEmpCode;
    //        //                    dtr["Relationship"] = textInfo.ToTitleCase(objbm.benefRelation.ToLower());
    //        //                    dtmemdata.Rows.Add(dtr);
    //        //                }
    //        //                if (dtmemdata != null && dtmemdata.Rows.Count > 0)
    //        //                {
    //        //                    grdMemVal.DataSource = dtmemdata;
    //        //                    grdMemVal.DataBind();
    //        //                    grdMemVal.Visible = true;
    //        //                }
    //        //            }
    //        //            else
    //        //            {
    //        //                if (Convert.ToString(Session["force_submit"]) != "1")
    //        //                {
    //        //                    ErrorMsg += "<br/><span style='Color:red'> Member validation failed for " + strPayerName + "</span>. Please enter correct member id and retry or else case will be sent through email which will <span style='Color:red'>delay processing</span>.";
    //        //                    EnableEmailSendBtn();
    //        //                }
    //        //                else
    //        //                {
    //        //                    ErrorMsg += "<br/><span style='Color:red'> Member validation failed for " + strPayerName + "</span>. Please click on Cancel to go-ahead with Submissions <span style='Color:red'>Note: This case may be delayed.</span>";
    //        //                }
    //        //            }
    //        //        }
    //        //    }
    //        //    else
    //        //    {
    //        //        ErrorMsg += "</br> Portal Credentials not configured.";
    //        //    }

    //        //}
    //        //else if (BS_Reliance_PayerCode.Contains(tpaCode))
    //        //{
    //        //    strPayerName = "Reliance";
    //        //    if (rdoMemVal_Retail.Checked)
    //        //        ErrorMsg = DynamicMemValPopup_DataValidation("R");
    //        //    else
    //        //        ErrorMsg = DynamicMemValPopup_DataValidation("C");
    //        //    if (string.IsNullOrEmpty(ErrorMsg))
    //        //    {
    //        //        RN.MOBILE_COMMON.RelianceRequest objpararqst = new RN.MOBILE_COMMON.RelianceRequest();

    //        //        if (txtMemVal_PolicyNo.Text != string.Empty || txtMemVal_EmployeeId.Text != string.Empty || txtMemVal_MemberId.Text != string.Empty)
    //        //        {
    //        //            objpararqst.PayerCode = "";
    //        //            objpararqst.SearchType = "";
    //        //            objpararqst.MemberName = "";
    //        //            objpararqst.CorporateName = "";
    //        //            objpararqst.GroupCode = "";
    //        //            objpararqst.PolicyNo = txtMemVal_PolicyNo.Text;
    //        //            objpararqst.EmployeeId = txtMemVal_EmployeeId.Text;
    //        //            objpararqst.IdCardNo = txtMemVal_MemberId.Text;
    //        //        }
    //        //        RN.MOBILE_COMMON.RelianceResponse relianceMemdet = new RN.MOBILE_COMMON.RelianceResponse();
    //        //        string PostData = JsonConvert.SerializeObject(objpararqst);
    //        //        string APIResponse = objBene.GetBeneficiaryDetails(PostData, Convert.ToString(Session["TpaCode"]));
    //        //        relianceMemdet = JsonConvert.DeserializeObject<RN.MOBILE_COMMON.RelianceResponse>(APIResponse.Replace("\"{", "{").Replace("}\"", "}").Replace("\\\"", "\""));
    //        //        if (relianceMemdet != null)
    //        //        {
    //        //            if ((txtMemVal_PolicyNo.Text != string.Empty) || txtMemVal_MemberId.Text != string.Empty || txtMemVal_EmployeeId.Text != string.Empty)
    //        //            {
    //        //                if (string.IsNullOrEmpty(((string)relianceMemdet.Error)))
    //        //                {
    //        //                    if (relianceMemdet.PolicyDetails != null)
    //        //                    {
    //        //                        if (relianceMemdet.PolicyDetails.Count > 0)
    //        //                        {
    //        //                            foreach (RN.MOBILE_COMMON.RelianceResponse.PolicyDetail objvid in relianceMemdet.PolicyDetails)
    //        //                            {
    //        //                                DataRow dtr = dtmemdata.NewRow();

    //        //                                // DateTime dt = DateTime.ParseExact(objvid.DOB.ToString(), "yyyy-MM-dd'T'HH:mm:ss", CultureInfo.InvariantCulture);
    //        //                                ///string DOB = dt.ToString("dd/mm/yyyy", CultureInfo.InvariantCulture);

    //        //                                dtr["PolicyNo"] = objvid.PolicyNo;
    //        //                                dtr["CardNo"] = objvid.IdCardNo;
    //        //                                dtr["Name"] = objvid.InsuredName;
    //        //                                dtr["DOB"] = objvid.DOB.ToString("dd/MM/yyyy");
    //        //                                dtr["Age"] = objvid.Age;
    //        //                                dtr["PolicyStartDate"] = objvid.PolicyStartDate;
    //        //                                dtr["PolicyEndDate"] = objvid.PolicyEndDate;
    //        //                                dtr["MemberStatus"] = objvid.MemberStatus;
    //        //                                dtr["MobileNo"] = objvid.PhoneNo;
    //        //                                dtr["EmailId"] = objvid.EmailId;
    //        //                                dtr["Occupation"] = objvid.Occupation;
    //        //                                dtr["SumInsured"] = objvid.SumInsured;
    //        //                                dtr["PolicyStatus"] = objvid.PolicyStatus;
    //        //                                dtr["RenewalStatus"] = objvid.RenewalStatus;
    //        //                                dtr["PolicyType"] = objvid.PolicyType;
    //        //                                dtr["State"] = objvid.State;
    //        //                                dtr["City"] = objvid.City;
    //        //                                dtr["Relationship"] = objvid.RelationShip;
    //        //                                dtr["Address"] = objvid.Address;
    //        //                                dtr["Pincode"] = objvid.Pincode;
    //        //                                dtr["Gender"] = objvid.Gender;
    //        //                                dtr["EmployeeId"] = objvid.EmployeeId;
    //        //                                dtmemdata.Rows.Add(dtr);

    //        //                            }
    //        //                            if (dtmemdata != null && dtmemdata.Rows.Count > 0)
    //        //                            {
    //        //                                grdMemVal.DataSource = dtmemdata;
    //        //                                grdMemVal.DataBind();
    //        //                                grdMemVal.Visible = true;
    //        //                            }
    //        //                        }
    //        //                    }
    //        //                    else
    //        //                    {
    //        //                        ErrorMsg += "</br> Member details not found.";
    //        //                    }

    //        //                }


    //        //                else
    //        //                {
    //        //                    ErrorMsg += (string)relianceMemdet.Error;
    //        //                }
    //        //            }
    //        //            else
    //        //            {
    //        //                ErrorMsg += "</br> Please Enter any details for member search.";
    //        //            }
    //        //        }
    //        //        else
    //        //        {
    //        //            ErrorMsg += relianceMemdet.Error;
    //        //        }

    //        //    }
    //        //}
    //        //else if (Navi_PayerCode.Contains(tpaCode))
    //        //{
    //        //    strPayerName = "Navi";
    //        //    if (string.IsNullOrEmpty(ErrorMsg))
    //        //    {
    //        //        RN.MOBILE_COMMON.Navi_Request objNavi = new RN.MOBILE_COMMON.Navi_Request();

    //        //        if (txtMemVal_MemberId.Text != string.Empty)
    //        //        {
    //        //            objNavi.memberid = txtMemVal_MemberId.Text;
    //        //        }
    //        //        RN.MOBILE_COMMON.Navi_Response NaviMemDet = new RN.MOBILE_COMMON.Navi_Response();
    //        //        string PostData = JsonConvert.SerializeObject(objNavi);
    //        //        string APIResponse = objBene.GetBeneficiaryDetails(PostData, Convert.ToString(Session["TpaCode"]));
    //        //        NaviMemDet = JsonConvert.DeserializeObject<RN.MOBILE_COMMON.Navi_Response>(APIResponse.Replace("\"{", "{").Replace("}\"", "}").Replace("\\\"", "\""));
    //        //        if (NaviMemDet != null)
    //        //        {
    //        //            if (txtMemVal_MemberId.Text != string.Empty)
    //        //            {
    //        //                if (string.IsNullOrEmpty(NaviMemDet.message))
    //        //                {
    //        //                    DataRow dtr = dtmemdata.NewRow();
    //        //                    dtr["PolicyNo"] = NaviMemDet.data.policyNumber;
    //        //                    dtr["Name"] = NaviMemDet.data.memberDetails.insuredName;
    //        //                    dtr["DOB"] = NaviMemDet.data.memberDetails.dateOfBirth;
    //        //                    dtr["Age"] = NaviMemDet.data.memberDetails.age;
    //        //                    dtr["State"] = NaviMemDet.data.memberDetails.state;
    //        //                    dtr["City"] = NaviMemDet.data.memberDetails.city;
    //        //                    dtr["Pincode"] = NaviMemDet.data.memberDetails.pinCode;
    //        //                    dtr["Gender"] = NaviMemDet.data.memberDetails.gender;
    //        //                    dtr["PrimaryMember"] = NaviMemDet.data.policyHolder.customerName;
    //        //                    dtr["CardNo"] = NaviMemDet.data.memberDetails.memberId;
    //        //                    dtr["Relationship"] = NaviMemDet.data.memberDetails.relationWithPolicyHolder;
    //        //                    dtmemdata.Rows.Add(dtr);

    //        //                    if (dtmemdata != null && dtmemdata.Rows.Count > 0)
    //        //                    {
    //        //                        grdMemVal.Columns[1].HeaderText = null;
    //        //                        grdMemVal.Columns[2].HeaderText = null;
    //        //                        grdMemVal.Columns[3].HeaderText = null;
    //        //                        grdMemVal.Columns[4].HeaderText = null;

    //        //                        grdMemVal.DataSource = dtmemdata;
    //        //                        grdMemVal.DataBind();
    //        //                        grdMemVal.Visible = true;
    //        //                    }
    //        //                }
    //        //                else
    //        //                {
    //        //                    ErrorMsg += NaviMemDet.message;
    //        //                }
    //        //            }
    //        //            else
    //        //            {
    //        //                ErrorMsg += "</br> Please Enter any details for member search.";
    //        //            }
    //        //        }
    //        //        else
    //        //        {
    //        //            ErrorMsg += "</br> Member details not found.";
    //        //        }
    //        //    }
    //        //}
    //        //else if (BS_Star_Shpv_PayerCode.Contains(tpaCode))
    //        //{
    //        //    bool isValidated = false;
    //        //    strPayerName = "STAR_SHPV";
    //        //    if (string.IsNullOrEmpty(ErrorMsg))
    //        //    {
    //        //        if (dsPortalDetails != null && dsPortalDetails.Tables.Count > 0 && dsPortalDetails.Tables[0].Rows.Count > 0)
    //        //        {
    //        //            portalUrl = Convert.ToString(dsPortalDetails.Tables[0].Rows[0]["portal_url"]);
    //        //            portalUsername = Convert.ToString(dsPortalDetails.Tables[0].Rows[0]["portal_user_id"]);
    //        //            portalPassword = Convert.ToString(dsPortalDetails.Tables[0].Rows[0]["portal_password"]);
    //        //            List<RN.Common.StarShpvBenefList> lstStarShpv = new List<RN.Common.StarShpvBenefList>();

    //        //            if (rdoMemVal_Corporate.Checked)
    //        //            {
    //        //                if (txtMemVal_MemberName.Text.Trim() == string.Empty && txtMemVal_MemberId.Text.Trim() == string.Empty)
    //        //                {
    //        //                    ErrorMsg = "Enter Patient name and Member Id.";
    //        //                }
    //        //                else if (txtMemVal_MemberName.Text.Trim() == string.Empty)
    //        //                {
    //        //                    ErrorMsg = "Enter Patient name.";
    //        //                }
    //        //                else if (txtMemVal_MemberId.Text.Trim() == string.Empty)
    //        //                {
    //        //                    ErrorMsg = "Enter Member Id.";
    //        //                }
    //        //                else
    //        //                {
    //        //                    isValidated = true;
    //        //                }
    //        //            }
    //        //            else
    //        //            {
    //        //                if (txtMemVal_PolicyNo.Text == string.Empty && txtMemVal_MemberId.Text == string.Empty && txtMemVal_MemberName.Text == string.Empty && rdbMemVal_MemberId.Checked)
    //        //                {
    //        //                    ErrorMsg = "Enter Member Id and Patient name";
    //        //                }
    //        //                else if (txtMemVal_PolicyNo.Text == string.Empty && txtMemVal_MemberId.Text == string.Empty && txtMemVal_MemberName.Text == string.Empty && rdbMemVal_PolicyNo.Checked)
    //        //                {
    //        //                    ErrorMsg = "Enter Policy no and Patient name";
    //        //                }
    //        //                else if (txtMemVal_PolicyNo.Text == string.Empty && txtMemVal_MemberId.Text == string.Empty && rdbMemVal_MemberId.Checked)
    //        //                {
    //        //                    ErrorMsg = "Enter Member Id.";
    //        //                }
    //        //                else if (txtMemVal_PolicyNo.Text == string.Empty && txtMemVal_MemberId.Text == string.Empty && rdbMemVal_PolicyNo.Checked)
    //        //                {
    //        //                    ErrorMsg = "Enter Policy no.";
    //        //                }
    //        //                else if (txtMemVal_MemberName.Text == string.Empty)
    //        //                {
    //        //                    ErrorMsg = "Enter Patient Name.";
    //        //                }
    //        //                else
    //        //                {
    //        //                    isValidated = true;
    //        //                }
    //        //            }

    //        //            if (isValidated)
    //        //            {
    //        //                RN.MOBILE_COMMON.StarShpvBeneficiaryRequest objRequest = new RN.MOBILE_COMMON.StarShpvBeneficiaryRequest();
    //        //                objRequest.CardNo = txtMemVal_MemberId.Text;
    //        //                objRequest.PolicyNo = txtMemVal_PolicyNo.Text;
    //        //                objRequest.EmployeeId = txtMemVal_EmployeeId.Text;
    //        //                objRequest.CompanyName = txtMemVal_CorporateName.Text;
    //        //                objRequest.PatientName = txtMemVal_MemberName.Text;
    //        //                objRequest.PortalUrl = portalUrl;
    //        //                objRequest.PortalUserName = portalUsername;
    //        //                objRequest.PortalPassword = portalPassword;
    //        //                if (rdoMemVal_Retail.Checked)
    //        //                {
    //        //                    objRequest.IsRetail = true;
    //        //                }
    //        //                else
    //        //                {
    //        //                    objRequest.IsRetail = false;
    //        //                }

    //        //                string PostData = JsonConvert.SerializeObject(objRequest);
    //        //                string APIResponse = objBene.GetBeneficiaryDetails(PostData, Convert.ToString(Session["TpaCode"]));
    //        //                lstStarShpv = JsonConvert.DeserializeObject<List<StarShpvBenefList>>(APIResponse.Replace("\"[", "[").Replace("]\"", "]").Replace("\\\"", "\""));
    //        //                TextInfo textInfo = new CultureInfo("en-US", false).TextInfo;
    //        //                if (lstStarShpv != null && lstStarShpv.Count > 0)
    //        //                {
    //        //                    foreach (StarShpvBenefList objbm in lstStarShpv)
    //        //                    {
    //        //                        DataRow dtr = dtmemdata.NewRow();
    //        //                        dtr["Name"] = objbm.insuredName;
    //        //                        dtr["CardNo"] = objbm.medicalCardNumber;
    //        //                        dtr["PolicyNo"] = objbm.policyNumber;
    //        //                        dtr["EmployeeId"] = objbm.employeeId;
    //        //                        dtr["Gender"] = objbm.gender;
    //        //                        dtr["DOB"] = objbm.dob.ToString("dd/MM/yyyy");
    //        //                        dtr["PolicyStartDate"] = objbm.policyStartDate.ToString("dd/MM/yyyy");
    //        //                        dtr["PolicyEndDate"] = objbm.policyEndDate.ToString("dd/MM/yyyy");
    //        //                        dtmemdata.Rows.Add(dtr);
    //        //                    }
    //        //                    if (dtmemdata != null && dtmemdata.Rows.Count > 0)
    //        //                    {
    //        //                        grdMemVal.Columns[3].HeaderText = null;
    //        //                        grdMemVal.Columns[4].HeaderText = null;
    //        //                        grdMemVal.DataSource = dtmemdata;
    //        //                        grdMemVal.DataBind();
    //        //                        grdMemVal.Visible = true;
    //        //                    }
    //        //                }
    //        //                else
    //        //                {
    //        //                    ErrorMsg = "Member Details not found.";
    //        //                }
    //        //            }
    //        //        }
    //        //        else
    //        //        {
    //        //            ErrorMsg += "</br> Portal Credentials not configured.";
    //        //        }
    //        //    }
    //        //}

    //    }
    //    catch (Exception ex)
    //    {
    //        if (ex.Message == "Timeout")
    //        {
    //            ErrorMsg += "</br> Member validation timed out. Try later";
    //        }
    //        else if (ex.Message == "AuthenticationFailed")
    //        {
    //            ErrorMsg += "<br/> Portal Credential invalid.";
    //        }
    //        else
    //        {
    //            ErrorMsg += "</br> Member validation failed. Try later";
    //            ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
    //        }
    //        if (!string.IsNullOrEmpty(tpaCode) && (FHPL_PAYER_CODE.Contains(tpaCode) || BS_Star_Payer_Code.Contains(tpaCode) || BS_Hdfc_Payer_Code.Contains(tpaCode) || BS_Icici_PayerCode.Contains(tpaCode)))
    //        {
    //            if (Convert.ToString(Session["force_submit"]) != "1")
    //            {
    //                //EnableEmailSendBtn();
    //                ErrorMsg = "<br/><span style='Color:red'> Member validation failed for " + strPayerName + "</span>. Please enter correct member id and retry or else case will be sent through email which will <span style='Color:red'>delay processing</span>.";
    //            }
    //            else
    //            {
    //                ErrorMsg += "<br/><span style='Color:red'> Member validation failed for " + strPayerName + "</span>. Please click on Cancel to go-ahead with Submissions <span style='Color:red'>Note: This case may be delayed.</span>";
    //            }
    //        }
    //    }
    //    finally
    //    {
    //        if (ErrorMsg != string.Empty)
    //        {
    //            //lblMemVal_Msg.Text = ErrorMsg;
    //            //grdMemVal.DataSource = null;
    //            //grdMemVal.DataBind();
    //        }
    //        else
    //        {
    //           // lblMemVal_Msg.Text = string.Empty;
    //        }
    //    }
    //}

    //private DataTable CompareAffilatedPayer(DataTable dt)
    //{
    //    DataSet ds = new DataSet();
    //    DataTable dtaffilatedpayer = new DataTable();
    //    CommonModel commonmodel = new CommonModel();
    //    ds = Utils.DeSerialize(commonmodel.getaffilatedpayeremailcode());
    //    dtaffilatedpayer = ds.Tables[0];
    //    List<string> removedata = new List<string>();
    //    bool flag1 = false;
    //    bool flag2 = false;
    //    string remove_row = "";
    //    try
    //    {
    //        if (dt.Rows.Count > 0)
    //        {
    //            if (dtaffilatedpayer.Rows.Count > 0)
    //            {
    //                flag1 = false;
    //                flag2 = false;

    //                foreach (DataRow dr in dtaffilatedpayer.Rows)
    //                {
    //                    flag1 = false;
    //                    flag2 = false;
    //                    foreach (DataRow drow in dt.Rows)
    //                    {
    //                        string integrated_payer = dr["INTGR_CODE"].ToString();
    //                        string email_payer = dr["email_code"].ToString();
    //                        string affiliated_payer = drow["CODE"].ToString();

    //                        if (integrated_payer.Equals(affiliated_payer))
    //                        {

    //                            flag1 = true;
    //                        }

    //                        if (email_payer.Equals(affiliated_payer))
    //                        {

    //                            flag2 = true;
    //                            remove_row = drow["CODE"].ToString();
    //                        }

    //                        if (flag1 == true && flag2 == true)
    //                        {

    //                            removedata.Add(remove_row);
    //                            flag1 = false;
    //                            flag2 = false;

    //                            break;
    //                        }

    //                    }
    //                }

    //                for (int j = 0; j < removedata.Count; j++)
    //                {

    //                    for (int k = 0; k < dt.Rows.Count; k++)
    //                    {
    //                        string eneitycodeval = dt.Rows[k][0].ToString();
    //                        string removedataval = removedata[j].ToString();
    //                        if (eneitycodeval == removedataval)
    //                        {
    //                            dt.Rows.RemoveAt(k);
    //                            break;
    //                        }
    //                    }
    //                    dt.AcceptChanges();
    //                }

    //            }

    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        throw (ex);
    //    }
    //    finally
    //    {
    //        ds.Dispose();
    //        dtaffilatedpayer.Dispose();
    //        commonmodel.Dispose();

    //    }

    //    return dt;
    //}
    //private DataTable CompareAffilatedPayerclaim(DataTable dt)
    //{
    //    DataSet ds = new DataSet();
    //    string query = string.Empty;
    //    DataTable dtaffilatedpayer = new DataTable();
    //    CommonModel commonmodel = new CommonModel();
    //    ds = Utils.DeSerialize(commonmodel.getaffilatedpayeremailcode());
    //    dtaffilatedpayer = ds.Tables[0];
    //    // DataTable mydata = new DataTable();
    //    List<string> removedata = new List<string>();
    //    // mydata = dt.Copy();
    //    bool flag1 = false;
    //    bool flag2 = false;
    //    string remove_row = "";
    //    try
    //    {
    //        if (dt.Rows.Count > 0)
    //        {
    //            if (dtaffilatedpayer.Rows.Count > 0)
    //            {

    //                flag1 = false;
    //                flag2 = false;
    //                foreach (DataRow dr in dtaffilatedpayer.Rows)
    //                {
    //                    flag1 = false;
    //                    flag2 = false;
    //                    foreach (DataRow drow in dt.Rows)
    //                    {
    //                        string integrated_payer = dr["INTGR_CODE"].ToString();
    //                        string email_payer = dr["email_code"].ToString();
    //                        string affiliated_payer = drow["PAYER_CODE"].ToString();
    //                        if (integrated_payer.Equals(affiliated_payer))
    //                        {

    //                            flag1 = true;
    //                        }

    //                        if (email_payer.Equals(affiliated_payer))
    //                        {

    //                            flag2 = true;
    //                            remove_row = drow["PAYER_CODE"].ToString();
    //                        }

    //                        if (flag1 == true && flag2 == true)
    //                        {

    //                            removedata.Add(remove_row);
    //                            flag1 = false;
    //                            flag2 = false;

    //                            break;
    //                        }
    //                    }
    //                }

    //                for (int j = 0; j < removedata.Count; j++)
    //                {

    //                    for (int k = 0; k < dt.Rows.Count; k++)
    //                    {
    //                        string eneitycodeval = dt.Rows[k][11].ToString();
    //                        string removedataval = removedata[j].ToString();
    //                        if (eneitycodeval == removedataval)
    //                        {
    //                            dt.Rows.RemoveAt(k);
    //                            break;
    //                        }
    //                    }
    //                    dt.AcceptChanges();
    //                }
    //            }
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        throw (ex);
    //    }
    //    finally
    //    {
    //        ds.Dispose();
    //        dtaffilatedpayer.Dispose();
    //        commonmodel.Dispose();
    //    }
    //    return dt;
    //}
    //public bool getuseracesspermission_rcm1(string userid)
    //{
    //    bool flag = false;
    //    DataSet useracessddata = new DataSet();
    //    DataSet mydataset = new DataSet();
    //    try
    //    {
    //        CommonModel common = new CommonModel();

    //        int menuid = 88;
    //        useracessddata = Utils.DeSerialize(common.getuseracesspermission(userid, menuid));
    //        DataTable dt = new DataTable();
    //        dt = useracessddata.Tables[0];
    //        if (dt.Rows.Count > 0)
    //        {
    //            DataRow dr = dt.Rows[0];
    //            //int mod = Convert.ToInt16(dr["ADD_MODIFY"].ToString());
    //            // int app = Convert.ToInt16(dr["APPROVE"].ToString());
    //            int view = Convert.ToInt16(dr["VIEW_MODE"].ToString());
    //            if (view == 1)
    //            {
    //                flag = true;
    //            }

    //        }
    //        dt.Dispose();
    //    }
    //    catch (Exception ex)
    //    {
    //        Helper.WriteCustomErrorLog("", ex.ToString(), "getuseracesspermission", "ALL");
    //    }
    //    finally
    //    {

    //    }
    //    return flag;

    //}
    //public bool getuseracesspermission_rcm2(string userid)
    //{
    //    bool flag = false;
    //    DataSet useracessddata = new DataSet();
    //    DataSet mydataset = new DataSet();
    //    try
    //    {
    //        CommonModel common = new CommonModel();

    //        int menuid = 89;
    //        useracessddata = Utils.DeSerialize(common.getuseracesspermission(userid, menuid));
    //        DataTable dt = new DataTable();
    //        dt = useracessddata.Tables[0];
    //        if (dt.Rows.Count > 0)
    //        {
    //            DataRow dr = dt.Rows[0];
    //            //int mod = Convert.ToInt16(dr["ADD_MODIFY"].ToString());
    //            //int app = Convert.ToInt16(dr["APPROVE"].ToString());
    //            int view = Convert.ToInt16(dr["VIEW_MODE"].ToString());
    //            if (view == 1)
    //            {
    //                flag = true;
    //            }

    //        }
    //        dt.Dispose();
    //    }
    //    catch (Exception ex)
    //    {
    //        Helper.WriteCustomErrorLog("", ex.ToString(), "getuseracesspermission", "ALL");
    //    }
    //    finally
    //    {

    //    }
    //    return flag;

    //}

    protected void lnkSwitchUI_Click(object sender, EventArgs e)
    {
        try
        {
            //int enableNewUIV4 = (lnkSwitchUI.Text.ToUpper() == "NEW UI") ? 1 : 0;
            //Helper.UpdateNewUIV4Flag(Lbluseridhosp.Text.Trim(), enableNewUIV4);
            //if (enableNewUIV4 == 1)
            //{
            //    Session["NEWUI_V4"] = 1;
            //    Response.Redirect("~/inbox/DashBoardV4.aspx");
            //}
            //else
            //{
            //    Session["NEWUI_V4"] = 0;
            //    Response.Redirect("~/inbox/preauthinbox.aspx");
            //}
        }
        catch (Exception ex)
        {
            //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
        }
    }

    //#region 6899
    //private string EncryptPassword(string password)
    //{
    //    try
    //    {
    //        FE_Symmetric encryptedPasswordObject = new FE_Symmetric();
    //        string key = password;
    //        string inputPassword = password;
    //        string encryptedPassword = encryptedPasswordObject.EncryptData(key, inputPassword);
    //        return encryptedPassword;
    //    }
    //    catch (Exception ex)
    //    {
    //        Helper.WriteCustomErrorLog("", ex.ToString(), "EncryptPassword", "ONLINE");
    //        return "";
    //    }
    //}
    protected void BtnUpdateAccount_Click(object sender, EventArgs e)
    {
        //try
        //{
        //    OracleCommand cmd = null;
        //    Lbluseridhosp.Text = Convert.ToString(Session["userid"]);

        //    string userid = Lbluseridhosp.Text.Trim();
        //    string oldpassword = TxtOldPassword.Text.Trim();
        //    string encr_old_pass = EncryptPassword(oldpassword);
        //    OracleConnection conn = new OracleConnection(ConnectionString);

        //    string selectquery = "Select PASSWORD from logindetails where userid=:vuserid";
        //    cmd = new OracleCommand(selectquery, conn);
        //    cmd.Parameters.Add("@vuserid", userid);
        //    conn.Open();
        //    OracleDataReader odr = cmd.ExecuteReader();

        //    if (odr.Read())
        //    {
        //        if (odr["PASSWORD"].ToString().Equals(encr_old_pass))
        //        {
        //            if (TxtPassword.Text.Trim().Length > 0)
        //            {
        //                string password = TxtPassword.Text.Trim();
        //                string repassword = TxtRePassword.Text.Trim();

        //                if (oldpassword == password)
        //                {
        //                    LBLMessage.Text = "New password should be different from old password.";
        //                }
        //                else
        //                {

        //                    if ((password.Length < 5) || (repassword.Length < 5))
        //                    {
        //                        LBLMessage.Text = "Please Re Enter Your New Passsword (Min 5 Character).";
        //                    }
        //                    else
        //                    {
        //                        if (password.Equals(repassword))
        //                        {
        //                            string encrypt_password = EncryptPassword(password);
        //                            string secquestion = DDLSecQuestion.SelectedItem.Text;
        //                            string secanswer = TxtSecAnswer.Text.Trim();
        //                            string UpdateQuery = "UPDATE LOGINDETAILS SET PASSWORD=:VAR_PASSWORD,SECURITYQUESTION=:VAR_SECURITYQUESTION,SECURITYANSWER=:SECURITYANSWER_VAR WHERE USERID=:USERID";

        //                            cmd = new OracleCommand(UpdateQuery, conn);
        //                            cmd.Parameters.Add("@VAR_PASSWORD", encrypt_password);
        //                            cmd.Parameters.Add("@VAR_SECURITYQUESTION", secquestion);
        //                            cmd.Parameters.Add("@SECURITYANSWER_VAR", secanswer);
        //                            cmd.Parameters.Add("@USERID", userid);
        //                            cmd.ExecuteNonQuery();

        //                            objUser_Password_LogBAL = new User_Password_LogBAL();
        //                            objUser_Password_LogBO = new User_Password_LogBO();

        //                            objUser_Password_LogBO.LOGINID = userid;
        //                            objUser_Password_LogBO.CUR_PASSWORD = encr_old_pass;
        //                            objUser_Password_LogBO.NEW_PASSWORD = encrypt_password;
        //                            objUser_Password_LogBAL.InsertUpdateUserPwdBAL(objUser_Password_LogBO);
        //                            LBLMessage.Text = "Your Account Has Been Updated.";
        //                        }
        //                        else
        //                        {
        //                            LBLMessage.Text = "New password and confirm password should be same.";
        //                        }
        //                    }
        //                }
        //            }
        //            else
        //            {
        //                LBLMessage.Text = "Please Enter New Password.";
        //            }

        //        }
        //        else
        //        {
        //            LBLMessage.Text = "Old password is wrong.Please enter correct password.";
        //        }
        //    }
        //    conn.Close();
        //    odr.Close();
        //    odr.Dispose();
        //    //DDLSecQuestion.SelectedIndex = 0;
        //    // TxtSecAnswer.Text = "";
        //    MPOPTreatProc1.Show();
        //}
        //catch (Exception ex)
        //{
        //    Helper.WriteCustomErrorLog("", ex.ToString(), "BtnUpdateAccount_Click", "ONLINE");
        //}
    }
    //private void display()
    //{
    //    OracleCommand cmd = null;
    //    OracleDataReader odr1 = null;
    //    OracleConnection conn = null;
    //    try
    //    {
    //        string userid = Convert.ToString(Session["userid"]);
    //        string userrole = Convert.ToString(Session["USERROLE"]);
    //        string entitycode = Convert.ToString(Session["ENTITYCODE"]);
    //        string entitytype = Convert.ToString(Session["ENTITYTYPE"]);
    //        DataTable dtLoginDetails = new DataTable();
    //        conn = new OracleConnection(ConnectionString);
    //        string SearchQuery = "SELECT * FROM LOGINDETAILS WHERE USERID=:vuserid and USERROLE=:vuserrole AND ENTITYCODE=:ventitycode AND ENTITYTYPE =:ventitytype";
    //        cmd = new OracleCommand(SearchQuery, conn);
    //        cmd.Parameters.Add("@vuserid", userid);
    //        cmd.Parameters.Add("@vuserrole", userrole);
    //        cmd.Parameters.Add("@ventitycode", entitycode);
    //        cmd.Parameters.Add("@ventitytype", entitytype);
    //        OracleDataAdapter dAdapter = new OracleDataAdapter(cmd);
    //        dAdapter.Fill(dtLoginDetails);
    //        if (dtLoginDetails != null)
    //        {
    //            if (dtLoginDetails.Rows.Count > 0)
    //            {
    //                DDLSecQuestion.Items.AddRange(Helper.GetSecurityQuestion());
    //                DataRow drow = dtLoginDetails.Rows[0];
    //                if (DDLSecQuestion.Items.FindByText(drow["SECURITYQUESTION"].ToString()) != null)
    //                {
    //                    DDLSecQuestion.Items.FindByText(drow["SECURITYQUESTION"].ToString()).Selected = true;
    //                }
    //                TxtSecAnswer.Text = drow["SECURITYANSWER"].ToString();
    //            }
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        string msg1 = "There seems to be an Exception in display.!! " + ex.ToString();
    //        WriteToEventLogApplication(msg1);
    //        Helper.WriteCustomErrorLog("", ex.ToString(), "display", "ONLINE");
    //    }
    //    finally
    //    {
    //        if (cmd != null)
    //            cmd.Dispose();
    //        if (odr1 != null)
    //            odr1.Dispose();
    //    }
    //}
    //public bool WriteToEventLogApplication(string Entry)
    //{
    //    EventLog objEventLog = new EventLog();
    //    string AppName = "Error in Provider Master Page";
    //    string LogName = "Application";
    //    try
    //    {
    //        if (!EventLog.SourceExists(AppName))
    //        {
    //            EventLog.CreateEventSource(AppName, LogName);
    //        }
    //        objEventLog.Source = AppName;
    //        objEventLog.WriteEntry(Entry, EventLogEntryType.Information);
    //        objEventLog.Close();
    //        return true;
    //    }
    //    catch (Exception ex)
    //    {
    //        Helper.WriteCustomErrorLog("", ex.ToString(), "WriteToEventLogApplication", "ONLINE");
    //        return false;
    //    }
    //}


    //#endregion

    protected void btnRefIdSearch_Click(object sender, ImageClickEventArgs e)
    {
        //MP_Referal.Show();

        //try
        //{
        //    ReferralDAL objDal = new ReferralDAL();
        //    DataSet ds = objDal.GetReferralDet(txtReferalId.Text.ToUpper());
        //    if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
        //    {
        //        DataRow dr = ds.Tables[0].Rows[0];

        //        DataSet dsMemDet = objDal.GetMemberDet(Convert.ToString(dr["patient_id"]));
        //        if (dsMemDet != null && dsMemDet.Tables.Count > 0 && dsMemDet.Tables[0].Rows.Count > 0)
        //        {
        //            txtAilment.Text = Convert.ToString(dr["ailment"]);
        //            txtEmpId.Text = Convert.ToString(dsMemDet.Tables[0].Rows[0]["employee_id"]);
        //            txtGender.Text = Convert.ToString(dsMemDet.Tables[0].Rows[0]["gender"]);
        //            txtMemberId.Text = Convert.ToString(dsMemDet.Tables[0].Rows[0]["member_id"]);
        //            txtmail.Text = Convert.ToString(dsMemDet.Tables[0].Rows[0]["email_id"]);
        //            txtMobileNo.Text = Convert.ToString(dsMemDet.Tables[0].Rows[0]["mobile_no"]);
        //            txtPolicyNo.Text = Convert.ToString(dsMemDet.Tables[0].Rows[0]["Policy_number"]);
        //            TxtAGE.Text = Convert.ToString(dsMemDet.Tables[0].Rows[0]["age_year"]);
        //            txtPatName.Text = Convert.ToString(dsMemDet.Tables[0].Rows[0]["Member_first_name"]);
        //            TxtRel.Text = Convert.ToString(dsMemDet.Tables[0].Rows[0]["relationship"]);
        //            hdnRel.Value = Convert.ToString(dsMemDet.Tables[0].Rows[0]["relationshipId"]);
        //            TxtAdd.Text = Convert.ToString(dsMemDet.Tables[0].Rows[0]["address1"]);
        //            txtcity.Text = Convert.ToString(dsMemDet.Tables[0].Rows[0]["city"]);
        //            txtPinCode.Text = Convert.ToString(dsMemDet.Tables[0].Rows[0]["pin_code"]);
        //        }

        //    }

        //}
        //catch (Exception ex)
        //{

        //}
    }

    protected void ButtonHome_Click(object sender, ImageClickEventArgs e)
    {
        Response.Redirect("~/Dashboard/DashBoardV4.aspx");

    }
    protected void btnSaveDraft_Click(object sender, EventArgs e)
    {
        //OracleConnection conn = new OracleConnection(ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString);
        //try
        //{
        //    TextInfo myTI = new CultureInfo("en-US", false).TextInfo;
        //    OracleCommand InsCmd = new OracleCommand("PREAUTH_DRAFT_V3", conn);
        //    InsCmd.CommandType = CommandType.StoredProcedure;
        //    InsCmd.Parameters.Add("PR_MONTHS", "");
        //    InsCmd.Parameters.Add("PR_DAYS", "");
        //    InsCmd.Parameters.Add("PR_NAME", txtPatName.Text);
        //    InsCmd.Parameters.Add("PR_SEX", myTI.ToTitleCase(txtGender.Text.ToLower()));
        //    InsCmd.Parameters.Add("PR_CORP", "");
        //    InsCmd.Parameters.Add("PR_CORPID", txtEmpId.Text);
        //    InsCmd.Parameters.Add("PR_TPA", "ABC Online Payer");
        //    InsCmd.Parameters.Add("PR_TPAID", txtMemberId.Text);
        //    InsCmd.Parameters.Add("PR_MOBILE", txtMobileNo.Text);
        //    InsCmd.Parameters.Add("vpr_ipno", "");
        //    InsCmd.Parameters.Add("vpr_poltype", ""); //NEW UI txtcardtype.Text.Trim());
        //    InsCmd.Parameters.Add("vpr_polno", txtPolicyNo.Text.Trim());
        //    InsCmd.Parameters.Add("vuserid", Convert.ToString(Session["userid"]));
        //    InsCmd.Parameters.Add("DATETIME", DateTime.Now.ToString());
        //    InsCmd.Parameters.Add("PR_ADD", TxtAdd.Text.Trim());
        //    InsCmd.Parameters.Add("PR_MAILID", txtmail.Text.Trim());
        //    InsCmd.Parameters.Add("EMPLOYEENAME", "");
        //    InsCmd.Parameters.Add("RELATION", hdnRel.Value + "|" + myTI.ToTitleCase(TxtRel.Text.ToLower()));
        //    InsCmd.Parameters.Add("TPACODE", "T_21987");
        //    InsCmd.Parameters.Add("PR_AGE", TxtAGE.Text + " Years");
        //    InsCmd.Parameters.Add("CITY", txtcity.Text.Trim());//CityTB.Text.Trim());
        //    InsCmd.Parameters.Add("COUNTRY", "");
        //    InsCmd.Parameters.Add("POSTCODE", txtPinCode.Text.Trim());
        //    InsCmd.Parameters.Add("TPAZONE", "");
        //    InsCmd.Parameters.Add("vpanno", "");
        //    InsCmd.Parameters.Add("vaadharno", "");
        //    InsCmd.Parameters.Add("vFIRST_CONSULTATION_DT", "");
        //    InsCmd.Parameters.Add("vtxtClinicalFindings", "");
        //    InsCmd.Parameters.Add("vtxtSurgeryCode", "");
        //    InsCmd.Parameters.Add("vsuminsured", "");
        //    InsCmd.Parameters.Add("INSCOMP", "");
        //    InsCmd.Parameters.Add("ADAILMENT", txtAilment.Text.Trim());
        //    InsCmd.Parameters.Add("DURADALIMENT", "");
        //    InsCmd.Parameters.Add("EARHISOFAILMENT", "");
        //    InsCmd.Parameters.Add("RELAVENTCLINFIND", "");
        //    InsCmd.Parameters.Add("ANYPREDIS", "");
        //    InsCmd.Parameters.Add("PDIAGNOSIS1", "");
        //    InsCmd.Parameters.Add("ICD1", DBNull.Value);
        //    InsCmd.Parameters.Add("PDIAGNOSIS2", "");
        //    InsCmd.Parameters.Add("ICD2", DBNull.Value);
        //    InsCmd.Parameters.Add("INVESTIGATION", "");
        //    InsCmd.Parameters.Add("CPTCODE1", DBNull.Value);
        //    InsCmd.Parameters.Add("INTENSIVECARE", "");
        //    InsCmd.Parameters.Add("CPTCODE2", DBNull.Value);
        //    InsCmd.Parameters.Add("MEDICALMANGEMENT", "");
        //    InsCmd.Parameters.Add("CPTCODE3", DBNull.Value);
        //    InsCmd.Parameters.Add("SURGICALMANAGEMENT", "");
        //    InsCmd.Parameters.Add("CPTCODE4", DBNull.Value);
        //    InsCmd.Parameters.Add("PROPOSEDOTHERS", "");
        //    InsCmd.Parameters.Add("CPTCODE5", DBNull.Value);
        //    InsCmd.Parameters.Add("BP", "");
        //    InsCmd.Parameters.Add("CSV", "");
        //    InsCmd.Parameters.Add("PA", "");
        //    InsCmd.Parameters.Add("RS", "");
        //    InsCmd.Parameters.Add("HYPERTENSION", "");
        //    InsCmd.Parameters.Add("DIABETICS", "");
        //    InsCmd.Parameters.Add("HEARTDISEASE", "");
        //    InsCmd.Parameters.Add("COPD", "");
        //    InsCmd.Parameters.Add("ASTHMA", "");
        //    InsCmd.Parameters.Add("STD", "");
        //    InsCmd.Parameters.Add("PREOTHERS", "");
        //    InsCmd.Parameters.Add("CAUSEOFINJURY", "");
        //    InsCmd.Parameters.Add("DATEOFINJURY", "");
        //    InsCmd.Parameters.Add("FIR", "");
        //    InsCmd.Parameters.Add("ALCOHOL_DRUGS", "");
        //    InsCmd.Parameters.Add("G", "");
        //    InsCmd.Parameters.Add("P", "");
        //    InsCmd.Parameters.Add("L", "");
        //    InsCmd.Parameters.Add("A", "");
        //    InsCmd.Parameters.Add("LMP", "");
        //    InsCmd.Parameters.Add("EDD", "");
        //    InsCmd.Parameters.Add("EXPECTED", "");
        //    InsCmd.Parameters.Add("ADATE", "");
        //    InsCmd.Parameters.Add("DDATE", "");
        //    InsCmd.Parameters.Add("ROOMTYPE", "");
        //    InsCmd.Parameters.Add("TREATDOCTOR", "");
        //    InsCmd.Parameters.Add("HOSPREQUEST", "SUBMITTED");
        //    InsCmd.Parameters.Add("DOCPHNNO", ""); //NEW UI txtdphone.Text.Trim());
        //    InsCmd.Parameters.Add("DURSTAY", "");
        //    InsCmd.Parameters.Add("DOCREGNO", "");
        //    InsCmd.Parameters.Add("IMPLANT", "");
        //    InsCmd.Parameters.Add("ROOMRENT", "");
        //    InsCmd.Parameters.Add("DOCFEES", "");
        //    InsCmd.Parameters.Add("MEDICINE", "");
        //    InsCmd.Parameters.Add("INVCHARGES", "");
        //    InsCmd.Parameters.Add("SEREXPENCIES", "");
        //    InsCmd.Parameters.Add("OTHERS", "");
        //    InsCmd.Parameters.Add("vPACKAGE_PRO", "");
        //    InsCmd.Parameters.Add("vPACKAGE_RATE", "");
        //    InsCmd.Parameters.Add("TREATMENTCOST", "");
        //    InsCmd.Parameters.Add("TCINWORDS", ""); //NEW UI HidCostWords.Value.Trim());
        //    InsCmd.Parameters.Add("CASESHEET", "");
        //    InsCmd.Parameters.Add("HOSPNAME", string.Empty);
        //    InsCmd.Parameters.Add("HOSPCLAIMREQ", "UNSUBMITTED");
        //    InsCmd.Parameters.Add("HIST_TAB_SIZE", "1");
        //    InsCmd.Parameters.Add("preauthstatus", "SUBMITTED");
        //    InsCmd.Parameters.Add("HOSPCODE", Convert.ToString(Session["entitycode"]));
        //    InsCmd.Parameters.Add("CLAIMSTATUS", "UNSUBMITTED");
        //    Decimal ap = 0;
        //    InsCmd.Parameters.Add("APPAMOUNT", ap);
        //    InsCmd.Parameters.Add("TOTALAPPAMOUNT", ap);
        //    InsCmd.Parameters.Add("vTOKENVAL", "");
        //    InsCmd.Parameters.Add("vMEMBCATEGORY", "");
        //    InsCmd.Parameters.Add("vEMPCATEGORY", "");
        //    InsCmd.Parameters.Add("vDISTRICT", "");//TxtDistrict.Text.Trim());
        //    InsCmd.Parameters.Add("vSTATE", "");
        //    InsCmd.Parameters.Add("vDOCSPECIALITY", "");
        //    InsCmd.Parameters.Add("vPACKAGE_PROC2", "");
        //    InsCmd.Parameters.Add("vPACKAGE_RATE2", "");
        //    InsCmd.Parameters.Add("vPACKAGE_PROC3", "");
        //    InsCmd.Parameters.Add("vPACKAGE_RATE3", "");
        //    InsCmd.Parameters.Add("vPACKAGE_PROC4", "");
        //    InsCmd.Parameters.Add("vPACKAGE_RATE4", "");
        //    InsCmd.Parameters.Add("vPACKAGE_PROC5", "");
        //    InsCmd.Parameters.Add("vPACKAGE_RATE5", "");
        //    InsCmd.Parameters.Add("vPULSE", "");
        //    InsCmd.Parameters.Add("vreferertype", "");
        //    InsCmd.Parameters.Add("vRefererrem", "");
        //    InsCmd.Parameters.Add("vCNS", "");
        //    InsCmd.Parameters.Add("vCONGENT_DISEASE", "");
        //    InsCmd.Parameters.Add("vCONSANG_MARRIAGE", "");
        //    InsCmd.Parameters.Add("vFAMILYTYPE", "");
        //    InsCmd.Parameters.Add("vFAMILYCARDTYPE", "");
        //    InsCmd.Parameters.Add("vPRESENTILLNESSDUETO", "");
        //    InsCmd.Parameters.Add("vTYPEOFANESTHESIA", "");
        //    InsCmd.Parameters.Add("vVILLAGE", "");
        //    InsCmd.Parameters.Add("vSMOKING", "");
        //    InsCmd.Parameters.Add("vEPILEPSY", "");
        //    InsCmd.Parameters.Add("vCANCER", "");
        //    InsCmd.Parameters.Add("vARTHRITIS", "");
        //    InsCmd.Parameters.Add("vDUTYDOC_CHARGES", "");
        //    InsCmd.Parameters.Add("vNURSE_CHARGES", "");
        //    InsCmd.Parameters.Add("vICU_CHARGES", "");
        //    InsCmd.Parameters.Add("vSURGEON_CHARGES", "");
        //    InsCmd.Parameters.Add("vASSTSURGEON_CHARGES", "");
        //    InsCmd.Parameters.Add("vANESTHESIA_CHARGES", "");
        //    InsCmd.Parameters.Add("vIMPLANT_CHARGES", "");
        //    InsCmd.Parameters.Add("vCONSUMABLES_CHARGES", "");
        //    InsCmd.Parameters.Add("vDIET_CHARGES", "");
        //    InsCmd.Parameters.Add("vBEDSIDE_CHARGES", "");
        //    InsCmd.Parameters.Add("vPREM_RECIEPTNO", "");//TxtPrmNum.Text.Trim());
        //    InsCmd.Parameters.Add("vPATIENT_OCCUPATION", ""); //TxtPatOccupation.Value.Trim());
        //    InsCmd.Parameters.Add("vEMP_OCCUPATION", "");//TxtEmpOccupation.Value.Trim());
        //    InsCmd.Parameters.Add("vEMP_ANNUALINCOME", "");//TxtMainMemIncome.Value.Trim());
        //    InsCmd.Parameters.Add("vEMPLOYER_VILLAGE", "");//TxtEmployerVillage.Text.Trim());
        //    InsCmd.Parameters.Add("vEMPLOYER_TALUK", "");//TxtEmployerTaluk.Text.Trim());
        //    InsCmd.Parameters.Add("vEMPLOYER_DISTRICT", "");//TxtEmployerDistrict.Text.Trim());
        //    InsCmd.Parameters.Add("vPATIENT_PHONE", "");//NEW UI TxtPhone.Text.Trim());//TxtPhone.Value.Trim());
        //    InsCmd.Parameters.Add("vMLC_NONMLC", "");
        //    InsCmd.Parameters.Add("vMARITALSTATUS", "");
        //    InsCmd.Parameters.Add("vTREATMENTMANAGE", "");
        //    InsCmd.Parameters.Add("vVERIFIEDMEMBERID", "");
        //    InsCmd.Parameters.Add("vSURGERYDATE", "");
        //    InsCmd.Parameters.Add("vPROCEDURECODE_1", "");
        //    InsCmd.Parameters.Add("vPROCEDURECODE_2", "");
        //    InsCmd.Parameters.Add("vPROCEDURECODE_3", "");
        //    InsCmd.Parameters.Add("vPROCEDURECODE_4", "");
        //    InsCmd.Parameters.Add("vPROCEDURECODE_5", "");
        //    InsCmd.Parameters.Add("vTREATMENT_ID", "0");
        //    InsCmd.Parameters.Add("vTREATMENTSUB_TEXT", "");
        //    InsCmd.Parameters.Add("vTREATMENTSUB_ID", "");
        //    InsCmd.Parameters.Add("STATUS", "");
        //    InsCmd.Parameters.Add("rRefid", "");
        //    InsCmd.Parameters.Add("vPRMIDNAME", "");
        //    InsCmd.Parameters.Add("vPRLASTNAME", "");
        //    InsCmd.Parameters.Add("vDOB1", "");
        //    InsCmd.Parameters.Add("vMEMSHIPDATE", "");
        //    InsCmd.Parameters.Add("vADDRESS1", "");
        //    InsCmd.Parameters.Add("vMIDNAME", "");
        //    InsCmd.Parameters.Add("vLASTNAME", "");
        //    InsCmd.Parameters.Add("vHOSPREQUEST2", "");
        //    OracleParameter Reffno = null;
        //    Reffno = new OracleParameter("@REFF_NO", OracleDbType.Varchar2);
        //    Reffno.Direction = ParameterDirection.InputOutput;
        //    Reffno.Size = 30;
        //    InsCmd.Parameters.Add(Reffno);
        //    InsCmd.Parameters.Add("vDiseaseAndProcedure", "");
        //    InsCmd.Parameters.Add("vPRE_CLAM_NO", "");
        //    InsCmd.Parameters.Add("vPRE_PROC_NAME", "");
        //    InsCmd.Parameters.Add("vPRE_PROC_CODE", "");
        //    InsCmd.Parameters.Add("vPRE_DISEASE_NAME", "");
        //    InsCmd.Parameters.Add("vPRE_DISEASE_CODE", "");
        //    InsCmd.Parameters.Add("vPRE_DOD", DBNull.Value);
        //    InsCmd.Parameters.Add("vINSURANCE_ID", DBNull.Value);
        //    InsCmd.Parameters.Add("vCITY_ID", DBNull.Value);
        //    InsCmd.Parameters.Add("vRELATIONSHIP_ID", DBNull.Value);
        //    InsCmd.Parameters.Add("vCORPORATE_ID", DBNull.Value);
        //    InsCmd.Parameters.Add("vGENDER_ID", DBNull.Value);
        //    InsCmd.Parameters.Add("vMARITAL_STATUS_ID", DBNull.Value);
        //    InsCmd.Parameters.Add("vZONE_ID", DBNull.Value);
        //    InsCmd.Parameters.Add("vPROVIDER_ROOM_TYPE_ID", DBNull.Value);
        //    InsCmd.Parameters.Add("vPHYSICIAN_ID", DBNull.Value);
        //    InsCmd.Parameters.Add("vTREATMENT_TYPE_ID", DBNull.Value);
        //    InsCmd.Parameters.Add("vTREATMENT_SUBTYPE_ID", DBNull.Value);
        //    InsCmd.Parameters.Add("vADMISSION_TYPE", 2);
        //    InsCmd.Parameters.Add("vPR_IDCARD", "");
        //    InsCmd.Parameters.Add("vSPCL_CASE", "N");
        //    InsCmd.Parameters.Add("VEntitlement", "0");
        //    InsCmd.Parameters.Add("vPROVISIONAL_DIAGNOSIS", "");
        //    InsCmd.Parameters.Add("vP_DIAGNOSIS_SUBTYPE", "");
        //    InsCmd.Parameters.Add("vPROVISIONAL_TREATMENT", "");
        //    InsCmd.Parameters.Add("vPT_TREATMENT_SUBTYPE", "");
        //    InsCmd.Parameters.Add("vPDIAGNOSIS_VALUE", "");
        //    InsCmd.Parameters.Add("vPTREATMENT_VALUE", "");
        //    InsCmd.Parameters.Add("vBILL_NUMBER", "");
        //    InsCmd.Parameters.Add("vPATIENT_HOSPITAL_ID", "");
        //    InsCmd.Parameters.Add("vrohinid", "");
        //    OracleParameter vmsg = new OracleParameter("vMSG", OracleDbType.Varchar2, 512, ParameterDirection.Output);
        //    InsCmd.Parameters.Add(vmsg);
        //    InsCmd.Parameters.Add("vbilling_details", "");
        //    InsCmd.Parameters.Add("vBILLITEM_ADD_TYPE", "");
        //    InsCmd.Parameters.Add("vIPAddress", "");
        //    InsCmd.Parameters.Add("vPAYER_VALID_MEMBER", "");
        //    InsCmd.Parameters.Add("vUHC_CORPCODE", "");
        //    InsCmd.Parameters.Add("vCover_Code", "");
        //    InsCmd.Parameters.Add("vCover_Name", "");
        //    InsCmd.Parameters.Add("vLossTypeCode", "");
        //    InsCmd.Parameters.Add("vBASICSALARY", "0");
        //    InsCmd.Parameters.Add("vVALIDATION_REQUIRED", "0");
        //    InsCmd.Parameters.Add("vREASON_DELAY_ID", "0");
        //    //InsCmd.Parameters.Add("vIS_HIS_SUBMIT", "0");
        //    //InsCmd.Parameters.Add("vHIS_Consultant_name", "");
        //    //InsCmd.Parameters.Add("vHIS_Consultant_MobNo", "");
        //    //InsCmd.Parameters.Add("vClaimNo", DBNull.Value);
        //    conn.Open();
        //    InsCmd.ExecuteNonQuery();
        //    string Refno = string.Empty;
        //    if (Convert.ToString(vmsg.Value) == "" || Convert.ToString(vmsg.Value) == "null")
        //    {
        //        Refno = Reffno.Value.ToString();
        //    }
        //    conn.Close();
        //    if (Refno != string.Empty)
        //    {
        //        lbl_Ref_Result.Text = "Draft Created. Ref. No." + Refno;
        //        div_Ref_Result.Visible = true;
        //        div_Ref_Search.Visible = false;
        //    }
        //    MP_Referal.Show();
        //}
        //catch (Exception ex)
        //{

        //}
        //finally
        //{
        //    if (conn.State == ConnectionState.Open)
        //        conn.Close();
        //}
    }

    protected void btnReferal_Click(object sender, EventArgs e)
    {
        //div_Ref_Search.Visible = true;
        //txtAilment.Text = string.Empty;
        //txtEmpId.Text = string.Empty;
        //txtGender.Text = string.Empty;
        //txtmail.Text = string.Empty;
        //txtMemberId.Text = string.Empty;
        //txtMobileNo.Text = string.Empty;
        //txtPatName.Text = string.Empty;
        //txtPolicyNo.Text = string.Empty;
        //txtReferalId.Text = string.Empty;
        //TxtAGE.Text = string.Empty;
        //lbl_Ref_Result.Text = string.Empty;
        //TxtRel.Text = string.Empty;
        //TxtAdd.Text = string.Empty;
        //txtcity.Text = string.Empty;
        //txtPinCode.Text = string.Empty;
        //MP_Referal.Hide();
    }

    protected void lnkChangeMode_Click(object sender, EventArgs e)
    {
        //try
        //{
        //    Enumerations.UI_Modes UIMode = Enumerations.UI_Modes.Compact;
        //    switch (((LinkButton)sender).ID)
        //    {
        //        case "lnkNormalMode":
        //            UIMode = Enumerations.UI_Modes.Normal;
        //            break;
        //        case "lnkExpandedMode":
        //            UIMode = Enumerations.UI_Modes.Expanded;
        //            break;
        //        default:
        //            UIMode = Enumerations.UI_Modes.Compact;
        //            break;
        //    }
        //    Helper.UpdateUIMode(Lbluseridhosp.Text.Trim(), (int)UIMode);
        //    Session["UI_MODE"] = (int)UIMode;
        //    Response.Redirect(Request.RawUrl);
        //}
        //catch (Exception ex)
        //{
        //    ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
        //}
    }

    //protected void highlightSelectedUIMode()
    //{
    //    if (Session["UI_MODE"] != null)
    //    {
    //        switch (Convert.ToInt32(Session["UI_MODE"]))
    //        {
    //            case (int)Enumerations.UI_Modes.Normal:
    //                lnkNormalMode.Font.Bold = true;
    //                break;
    //            case (int)Enumerations.UI_Modes.Expanded:
    //                lnkExpandedMode.Font.Bold = true;
    //                break;
    //            default:
    //                lnkCompactMode.Font.Bold = true;
    //                break;
    //        }
    //    }
    //}

    //private void display_logo()
    //{
    //    int is_Remedinet_Hosp = 0;
    //    int is_Aggregator_Hosp = 0;
    //    int aggLogo_flag = 0;
    //    try
    //    {

    //        if (entitytype == "AG" || entitytype == "H")
    //        {
    //            string Logo_path = Helper.get_logopath(entitycode);
    //            DataTable dtPAPayerProvider = Helper.GetAggHosp(entitycode, entitytype);
    //            foreach (DataRow dr in dtPAPayerProvider.Rows)
    //            {
    //                if (Convert.ToString(dr["IS_REMEDINET_HOSP"]) != string.Empty)
    //                    is_Remedinet_Hosp = Convert.ToInt32(dr["IS_REMEDINET_HOSP"]);
    //                if (Convert.ToString(dr["IS_AGGREGATOR_HOSP"]) != string.Empty)
    //                    is_Aggregator_Hosp = Convert.ToInt32(dr["IS_AGGREGATOR_HOSP"]);
    //                if (entitytype == "AG" && Logo_path.Length > 3 && is_Aggregator_Hosp == 1)
    //                {
    //                    imgCompLogo.ImageUrl = "../../../" + Logo_path;
    //                    Session["Agg_Logo_Flag"] = 1;
    //                    Session["Logo_path"] = Logo_path;
    //                }

    //                else if (entitytype == "H" && is_Aggregator_Hosp == 1 && is_Remedinet_Hosp == 0)
    //                {
    //                    imgCompLogo.ImageUrl = "../../../Images_V2/NewUI/PC Logo.jpg";
    //                    Session["Agg_Logo_Flag"] = 1;
    //                    Session["Logo_path"] = Logo_path;
    //                }
    //                if (Convert.ToString(Session["isNaviUser"]) == "1")
    //                {
    //                    imgCompLogo.ImageUrl = "../../../Images_V2/NewUI/Logo.png";
    //                    imgSideBarLogo.Src = "../../../Images_V2/NewUI/Logo.png";
    //                }


    //            }
    //        }

    //    }
    //    catch
    //    {

    //    }
    //}
    protected void btn_search_case_close_Click(object sender, EventArgs e)
    {
        //    div_search_case1.Visible = true;
        //    txt_patient.Text = string.Empty;
        //    MP_search_case.Hide();
        //    gv_search_case.DataSource = null;
        //    lblmsg.Text = string.Empty;

    }

    protected void btn_patient_search_Click(object sender, ImageClickEventArgs e)
    {
        //MP_search_case.Show();
        //lblmsg.Text = string.Empty;
        //try
        //{
        //    if (!string.IsNullOrEmpty(txt_patient.Text))
        //    {
        //        entitycode = Convert.ToString(Session["entitycode"]);
        //        DataTable dt = Helper.GetGlobalSearchData(txt_patient.Text, entitycode);
        //        if (dt.Rows.Count > 0)
        //        {
        //            gv_search_case.DataSource = dt;
        //            gv_search_case.DataBind();
        //        }
        //        else
        //        {
        //            lblmsg.Text = "No Record Found Please Serach Again !!!";
        //            lblmsg.Visible = true;
        //        }

        //    }
        //}
        //catch (Exception ex)
        //{
        //    ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
        //}
        //finally
        //{

        //}
    }
    protected void gv_search_case_RowDataBound(object sender, GridViewRowEventArgs e)
    {

    }

    protected void gv_search_case_Sorting(object sender, GridViewSortEventArgs e)
    {

    }

    protected void gv_search_case_RowCommand(object sender, GridViewCommandEventArgs e)
    {

        int index = Convert.ToInt32(e.CommandArgument.ToString());
        string type = e.CommandName.ToString().Trim();
        //string Refno = Convert.ToString(gv_search_case.DataKeys[index].Values["REFNO"]);

        // if (!string.IsNullOrEmpty(Refno) && index > -1 && type != "Page")
        {
            //RedirectTo(index, gv_search_case);
        }

    }

    protected void gv_search_case_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        //gv_search_case.PageIndex = e.NewPageIndex;
        //if (!string.IsNullOrEmpty(txt_patient.Text))
        //{
        //    entitycode = Convert.ToString(Session["entitycode"]);
        //    //DataTable dt = Helper.GetGlobalSearchData(txt_patient.Text, entitycode);
        //    //if (dt.Rows.Count > 0)
        //    //{
        //    //    gv_search_case.DataSource = dt;
        //    //    gv_search_case.DataBind();
        //    //}
        //    //else
        //    //{
        //    //    lblmsg.Text = "No Record Found Please Serach Again !!!";
        //    //    lblmsg.Visible = true;
        //    //}
        //}
        //up_search_case.Update();
        //MP_search_case.Show();
    }
    private void RedirectTo(int index, GridView grid)
    {
        string strURL = string.Empty;
        // entitytype = Convert.ToString(Session[SessionConstants.Entitytype]);
        string refno = grid.DataKeys[index].Values["REFNO"].ToString();
        string tpacode = string.Empty;
        tpacode = grid.DataKeys[index].Values["tpacode"].ToString();
        if (entitytype == "H")
        {
            strURL = "../CGHS/PreAuthReqY_New_V4.aspx?";
        }
        else
        {
            strURL = "../CGHS/PreAuthReqY_New_V4.aspx?";
        }
        Session["copy_refno"] = refno;
        //EncryptDecryptQueryString.claimType = 1;
        //strURL = strURL + EncryptDecryptQueryString.EncryptQueryString(string.Format("payercode={0}&Copypreauth={1}", tpacode, "copy"), Convert.ToString(Session["userid"]));
        ////Response.Redirect(strURL);                   
        //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "popup", "window.open('" + strURL + "','_blank')", true);
        //gv_search_case.DataSource = null;

    }
}


