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

using System.IO;
using System.Text;
using System.Linq;
using Newtonsoft.Json;
using System.Net;
using System.Threading.Tasks;

public partial class HS_Hosp_User : System.Web.UI.MasterPage
{
    #region PRIVATE FIELDS
    string HSlogo = "../../../images/logo.png";
    string HSstyle = "../../../NewUI_V4/css/sidebar.css";
    string HSinnerban = "../../../images/innerban.jpg";
    int w0 = 125;
    PreAuthBAL objPreAuth = new PreAuthBAL();
    UserNewsPublishBAL objUserNewsPublishBAL = new UserNewsPublishBAL();
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    string WEBAPI = ConfigurationManager.AppSettings["WEBAPI"].ToString();
    #endregion
    string userid = string.Empty; 

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        Link_css.Href = "../../../CSS_Class_V2/NewUI/quick.css?v=" + ConfigurationManager.AppSettings["ReleaseVersion"];
        if (Session["userid"] == null || Session["AuthToken"] == null || Request.Cookies["AuthToken"] == null)
        {
            Response.Redirect(logoutUrlSession);
        }
        else if (Session["AuthToken"] != null && Request.Cookies["AuthToken"] != null && !Session["AuthToken"].ToString().Equals(Request.Cookies["AuthToken"].Value))
        {
            Response.Redirect(logoutUrlSession);
        }
        else
        {
            if (!IsPostBack)
            {
                string userrole = Session["userrole"].ToString();
                string hospCode = Session["entitycode"].ToString();
                string triggerMsg = string.Empty;
                if (userrole.ToLower().Equals("preauthorizer"))
                {
                    PreAuthBAL objpreAuth = new PreAuthBAL();
                    if (!Request.Url.AbsoluteUri.ToString().Contains("NotifiableDisease.aspx"))
                    {
                        triggerMsg = objpreAuth.Trigger_Validation("masterpageload", string.Empty, userrole, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, hospCode);
                        if (!String.IsNullOrEmpty(triggerMsg))
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + triggerMsg + "');window.location ='NotifiableDisease.aspx';", true);
                        }
                    }

                    if (String.IsNullOrEmpty(triggerMsg))
                    {
                        triggerMsg = objpreAuth.Trigger_Validation("unsentdraft", string.Empty, userrole, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, hospCode);
                        if (!String.IsNullOrEmpty(triggerMsg))
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('" + triggerMsg + "');", true);
                        }
                    }
                }
            
                string entityType = Session["entitytype"].ToString();

                if (entityType == "H")
                {
                    string entitycode = Session["entitycode"].ToString();
                    Session["hospLoc"] = "";
                    Session["hospOwnertype"] = "";
                    Session["hospService"] = "";
                    Session["hospDepartment"] = "";
                    Session["hospGroupid"] = "";

                    ExpenditureBAL objExpenBAL = new ExpenditureBAL();
                    DataTable dtHosp = objExpenBAL.getHospital(entitycode);
                    if (dtHosp.Rows.Count > 0)
                    {
                        Session["hospOwnertype"] = dtHosp.Rows[0]["OWNERTYPE"].ToString();
                        Session["hospLoc"] = dtHosp.Rows[0]["LOC"].ToString();
                        Session["hospService"] = dtHosp.Rows[0]["SERVICETYPE"].ToString();
                        Session["hospDepartment"] = dtHosp.Rows[0]["DEPARTMENT"].ToString();
                        Session["hospGroupid"] = dtHosp.Rows[0]["GROUPID"].ToString();
                    }

                    if (Session["hospOwnertype"].ToString().ToLower() == "government")
                    {
                        //a_expenditure.Visible = true;
                    }
                }

                if (entityType != "H")
                {
                    Response.Redirect("~/hConnect/LoginPPN.aspx");
                }
                else
                {
                    string userRole = Session["userRole"].ToString();

                    //if (userRole.ToLower().Equals("payercoordinator"))
                    //{
                    //    A_ipUpdte.Visible = false;
                    //    A_NotifiableDisease.Visible = false;
                    //    A_TDSExempt.Visible = false;
                    //}
                    //else
                    //{
                    //    A_ipUpdte.Visible = true;
                    //    A_NotifiableDisease.Visible = true;
                    //    A_TDSExempt.Visible = true;
                    //}

                    //if (userRole != "FinanceManager")
                    //{
                    //    A_ePayment.Visible = false;
                    //}
                    //A_ePayment.Visible = false;
                    //a_NewYeshasviniPreAuth.Visible = false;
                    //a_ProviderPackages.Visible = false;
                    //a_nic_yesh.Visible = false;
                    //a_transTrail.Visible = false;   // UIIC-CMCHISTN Tamilnadu, hiding the "Transaction Trail" link
                    userid = Convert.ToString(Session["userid"]);
                    GenerateMenuTags(userid);
                    GetUserDetails();
                    GetNewsFromDB();
                    if (Session["logo"] != null)
                    {
                        if (Session["logo"].ToString().Length > 3)
                        {
                            string imageloc = Server.MapPath("~/images_hcon") + "/" + Session["logo"].ToString();
                            if (File.Exists(imageloc))
                            {
                                //hconlogo.Src = "../../../images_hcon/" + Session["logo"].ToString();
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

                               // hconlogo.Width = Convert.ToInt32(w1);
                                //hconlogo.Height = Convert.ToInt32(h1);
                            }
                            else
                            {
                               // hconlogo.Src = HSlogo;
                            }
                        }
                        else
                        {
                           // hconlogo.Src = HSlogo;
                        }
                    }
                    else
                    {
                        //hconlogo.Src = HSlogo;
                    }

                    if (Session["style"] != null)
                    {
                        if (Session["style"].ToString().Length > 3)
                        {
                            if (File.Exists(Server.MapPath("~/") + Session["style"].ToString()))
                            {
                                hConStyle.Href = "../../../" + Session["style"].ToString();
                            }
                            else
                            {
                                hConStyle.Href = HSstyle;
                            }
                        }
                        else
                        {
                            hConStyle.Href = HSstyle;
                        }
                    }
                    else
                    {
                        hConStyle.Href = HSstyle;
                    }
                    if (Session["innerban"] != null)
                    {
                        if (Session["innerban"].ToString().Length > 3)
                        {
                            if (File.Exists(Server.MapPath("~/images/") + Session["innerban"].ToString()))
                            {
                                //hConInnerban.Src = "../../../images/" + Session["innerban"].ToString();

                            }
                            else
                            {
                                //hConInnerban.Src = HSinnerban;
                            }
                        }
                        else
                        {
                            //hConInnerban.Src = HSinnerban;
                        }
                    }
                    else
                    {
                        //hConInnerban.Src = HSinnerban;
                    }
                    if (userRole.Contains("PreAuthorizer"))
                    {
                       // a1_HealthCamp.Visible = true;
                    }
                }
            }
        }

    }
    protected void LogoutLink_Click(object sender, EventArgs e)
    {

    }
    #endregion

    #region PRIVATE METHODS
    private void GetUserDetails()
    {
        lblusername.Text = Session["userName"].ToString();
        //usernamelbl.Text = Session["userName"].ToString();
        //rolenamelbl.Text = Session["userRole"].ToString();
        //lastloggedinlbl.Text = Session["LastLoginTime"].ToString();
        //currenttimelbl.Text = Session["currentlogintime"].ToString();
        //hospitalnamelbl.Text = Session["entityName"].ToString();
    }
    
    private void GetNewsFromDB()
    {

        //DataTable HospNewsDT = (DataTable)Application["NewsHospital"];
        //string strScrolling = "";
        //HtmlTableCell cellScrolling = new HtmlTableCell();
        //strScrolling = "<Marquee OnMouseOver='this.stop();' OnMouseOut='this.start();' direction='up'  align='center' scrollamount='1'  width='99%' height='50px'>";

        //if (HospNewsDT != null)
        //{
        //    foreach (DataRow dr in HospNewsDT.Rows)
        //    {
        //        strScrolling = strScrolling + "<a href='#' OnClick=" + "javascript:window.open('../../../newsDetail.aspx?NewsId=" + dr[0].ToString() + "','NewsDetail','width=700,height=400;toolbar=no;');" + "><font  face='tahoma' size='2' color='#ffffff'>" + dr[1].ToString() + "</a>&nbsp;&nbsp;</font><br><br>";
        //    }

        //    strScrolling = strScrolling + "</Marquee>";
        //    cellScrolling.InnerHtml = strScrolling;
        //    rowScrolling.Cells.Add(cellScrolling);
        //}

        string etype = "";
        DataTable HospNewsDT = null;
        DataTable ImportantNews = null;
        DataTable RegularNews = null;
        try
        {
            string entitytype = Convert.ToString(Session["entitytype"]);
            string userrole = Convert.ToString(Session["userRole"]);
            string userid = Convert.ToString(Session["userid"]);
            string entitycode = Convert.ToString(Session["entitycode"]);
            if (entitytype.Equals("T"))
            {
                etype = "TPA";
            }
            else if (entitytype.Equals("H"))
            {
                etype = "HOSPITAL";
            }
            if (Application["NewsHospital"] == null)
            {
                Application["NewsHospital"] = objPreAuth.GetNewsForTPA();
            }
            if (Session["ImportantNews"] == null)
            {
                Session["ImportantNews"] = objUserNewsPublishBAL.GetImportantNews(etype, userrole, entitycode);
            }
            if (Session["RegularNews"] == null)
            {
                Session["RegularNews"] = objUserNewsPublishBAL.GetRegularNews(etype, userrole, entitycode);
            }
            HospNewsDT = (DataTable)Application["NewsHospital"];
            ImportantNews = (DataTable)Session["ImportantNews"];
            RegularNews = (DataTable)Session["RegularNews"];
            string strScrolling = "";
            strScrolling = "<Marquee OnMouseOver='this.stop();' OnMouseOut='this.start();' direction='left'  align='right' scrollamount='4'  width='100%' height='20px'>";
            foreach (DataRow dr in HospNewsDT.Rows)
            {
                strScrolling = strScrolling + "<a href='#' OnClick=" + "javascript:window.open('../../../newsDetail.aspx?NewsId=" + dr[0].ToString() + "','NewsDetail','width=700,height=400;toolbar=no;');" + "><font  face='tahoma' size='2' color='#ffffff'>" + dr[1].ToString() + "</a>&nbsp;&nbsp;</font>";
            }
            strScrolling = strScrolling + "</Marquee>";
            cellScrolling.InnerHtml = strScrolling;

            strScrolling = "";
            strScrolling = "<Marquee OnMouseOver='this.stop();' OnMouseOut='this.start();' direction='left'  align='right' scrollamount='4'  width='100%' height='20px'>";
            if (ImportantNews.Rows.Count == 0)
            {
                strScrolling = strScrolling + "<a href='#' OnClick=" + "javascript:window.open('../LabSync/NewsRoom.aspx?','NewsDetail','width=700,height=400;toolbar=no;');" + "><font weight='bold' face='tahoma' size='2' color='blue'>" + "" + "</a>&nbsp;&nbsp;</font>";
            }
            else
            {
                foreach (DataRow dr in ImportantNews.Rows)
                {
                    strScrolling = strScrolling + "<a href='#' OnClick=" + "javascript:window.open('../../../LabSync/NewsRoom.aspx?NewsId=" + dr[0].ToString() + "','NewsDetail','width=700,height=400;toolbar=no;');" + "><font weight='bold' face='tahoma' size='2' color='blue'>" + "*" + dr[1].ToString() + "*" + "</a>&nbsp;&nbsp;</font>";
                }
            }
            strScrolling = strScrolling + "</Marquee>";
            cellScrollImp.InnerHtml = strScrolling;

            strScrolling = "";
            strScrolling = "<Marquee OnMouseOver='this.stop();' OnMouseOut='this.start();' direction='left'  align='right' scrollamount='4'  width='100%' height='20px'>";
            if (RegularNews.Rows.Count == 0)
            {
                strScrolling = strScrolling + "<a href='#' OnClick=" + "javascript:window.open('../LabSync/NewsRoom.aspx?','NewsDetail','width=700,height=400;toolbar=no;');" + "><font weight='bold' face='tahoma' size='2' color='blue'>" + "" + "</a>&nbsp;&nbsp;</font>";
            }
            else
            {
                foreach (DataRow dr in RegularNews.Rows)
                {
                    strScrolling = strScrolling + "<a href='#' OnClick=" + "javascript:window.open('../../../LabSync/NewsRoom.aspx?NewsId=" + dr[0].ToString() + "','NewsDetail','width=700,height=400;toolbar=no;');" + "><font  face='tahoma' size='2' color='green'>" + "*" + dr[1].ToString() + "*" + "</a>&nbsp;&nbsp;</font>";
                }
            }
            strScrolling = strScrolling + "</Marquee>";
            cellScrollReg.InnerHtml = strScrolling;

            strScrolling = "";
            int intImpNews = objUserNewsPublishBAL.GetNumberOfImportantNews(etype, userrole, userid, entitycode);
            int intReg = objUserNewsPublishBAL.GetNumberOfRegularNews(etype, userrole, userid, entitycode);
            strScrolling = "Unread News </br></br>Important= " + intImpNews + "</br></br> Regular =" + intReg;
            td_NewsPneding.InnerHtml = strScrolling;

            strScrolling = "";
            string strScroll = "Important News </br></br> Regular News</br></br> HS News";
            strScrolling = strScrolling + "<a href='#' OnClick=" + "javascript:window.open('../../../LabSync/NewsRoom.aspx','NewsDetail','width=700,height=400;toolbar=no;');" + "><font  face='tahoma' size='2px' color='purple'>" + strScroll + "</a>&nbsp;&nbsp;</font>";
            td_News.InnerHtml = strScrolling;
        }
        finally
        {
            if (HospNewsDT != null) HospNewsDT.Dispose();
            if (ImportantNews != null) ImportantNews.Dispose();
            if (RegularNews != null) RegularNews.Dispose();
        }
    }
    #endregion
    protected void lnkSwitchUI_Click(object sender, EventArgs e)
    {
        try
        {
            int enableNewUIV4 = (lnkSwitchUI.Text.ToUpper() == "NEW UI") ? 1 : 0;
            //Helper.UpdateNewUIV4Flag(Lbluseridhosp.Text.Trim(), enableNewUIV4);
            if (enableNewUIV4 == 1)
            {
                Session["NEWUI_V4"] = 1;
                Response.Redirect("~/inbox/DashBoardV4.aspx");
            }
            else
            {
                Session["NEWUI_V4"] = 0;
                Response.Redirect("~/inbox/preauthinbox.aspx");
            }
        }
        catch (Exception ex)
        {
            //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
        }
    }
    protected void lnkLogout_Click(object sender, EventArgs e)
    {
        Response.Redirect(Page.ResolveClientUrl("~/hConnect/loginppn_V4.aspx"), true);
    }
    protected void ButtonHome_Click(object sender, ImageClickEventArgs e)
    {
        Response.Redirect("~/PPN/Hospital/UI/NotifiableDisease.aspx");

    }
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

    protected void btnRedirectPage_Click(object sender, EventArgs e)
    {
        //if (hdnRedirectUrl.Value != string.Empty)
        //{
        //    Session[SessionConstants.ActiveMenuID] = hdnActiveMenunid.Value;
        //    Session[SessionConstants.CLAIM_ID] = 0;
        //    Session[SessionConstants.CLAIM_INBOX_TYPE_ID] = null;
        //    Session[SessionConstants.CLAIM_INBOX_SELECTED_DASHBOARD] = null;
        //    Session[SessionConstants.ClaimPayerId] = null;
        //    Session[SessionConstants.ClaimProviderId] = null;
        //    Session[SessionConstants.MenuDisplayName] = hdnMenuDisplayName.Value;
        //    if (hdnMenuDisplayName.Value.Contains("Pre Discharge"))
        //    {
        //        Session[SessionConstants.CLAIM_INBOX_TYPE_ID] = Enumerations.InboxType.PreSubmitted.ToString();
        //    }
        //    else if (hdnMenuDisplayName.Value.Contains("Claim"))
        //    {
        //        Session[SessionConstants.CLAIM_INBOX_TYPE_ID] = Enumerations.InboxType.Submitted.ToString();
        //    }
        //    else if (hdnMenuDisplayName.Value.Contains("ECV DashBoard"))
        //    {
        //        Session[SessionConstants.CLAIM_INBOX_TYPE_ID] = Enumerations.InboxType.ECV_Submitted.ToString();
        //    }
        Response.Redirect(hdnRedirectUrl.Value);
        //}
    }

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
    public string GetUserMenuListV2(string userid)
    {
        string responseJson = string.Empty;
        string uri = string.Empty;
        try
        {
            uri = string.Format(WEBAPI + "/api/MenuController/GetUserMenuList?userId={0}", userid);

            responseJson = GetRequest(uri);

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

                        #region submenu
                        if (dtsubmenuList.Select("parent_id=" + drMenu["Menu_id"].ToString()).Count() > 0)
                        {
                            Main_Menu_Sidebar.Append("<li class='sidebar-dropdown'>");
                            Main_Menu_Sidebar.Append("<a href=\"#\" id=\"Menu" + drMenu["Menu_id"].ToString() + "\" class=\"sidebar-dropdown-nav\"><span class='menu-text'>" + drMenu["display_name"] + "</span></a>");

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
                                if (Convert.ToInt16(drSubMenu["Menu_id"]) == 4 || Convert.ToInt16(drSubMenu["Menu_id"]) == 3 || Convert.ToInt16(drSubMenu["Menu_id"]) == 9 || Convert.ToInt16(drSubMenu["Menu_id"]) == 17)
                                {
                                    // When Menu_id is 4, open URL in a new tab
                                    Sub_Menu_Sidebar.Append("<li>");
                                    Sub_Menu_Sidebar.Append("<a target=\"_blank\" href=\"#\"  onclick=\"f('" + Page.ResolveClientUrl(drSubMenu["URL_V4"].ToString()) + "'); return false;\">" + drSubMenu["DISPLAY_NAME"].ToString() + "</a>");
                                    Sub_Menu_Sidebar.Append("</li>");
                                }
                                else
                                {
                                    // For other Menu_id values, open URL in the same tab
                                    Sub_Menu_Sidebar.Append("<li>");
                                    Sub_Menu_Sidebar.Append("<a href=\"" + Page.ResolveClientUrl(drSubMenu["URL_V4"].ToString()) + "\">" + drSubMenu["DISPLAY_NAME"].ToString() + "</a>");
                                    Sub_Menu_Sidebar.Append("</li>");
                                }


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
}
