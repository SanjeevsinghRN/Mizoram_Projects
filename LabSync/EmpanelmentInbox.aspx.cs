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

public partial class LabSync_EmpanelmentInbox : System.Web.UI.Page
{
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    PreAuthBAL objPreAuth = new PreAuthBAL();
    UserNewsPublishBAL objUserNewsPublishBAL = new UserNewsPublishBAL();
    protected void Page_Load(object sender, EventArgs e)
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
            if (!IsPostBack)
            {
                LblUserName.Text = Session["userid"].ToString();
                string entitytype = Session["entitytype"].ToString();

                string userRole = Session["userrole"].ToString().Trim();
                if (userRole.Contains("Power User") || userRole.Contains("Super") || userRole.Contains("Admin") || userRole.Contains("Finance") || userRole.Equals("Empanel-Approver"))
                {

                }
                else if (userRole.Contains("Empanel-Validator"))
                {
                    a_emp_authtype.Visible = false;
                    a_val_type.Visible = false;
                    a_func_type.Visible = false;
                    a_critical.Visible = false;
                    a_facility_cat.Visible = false;
                    a_accreditation.Visible = false;
                    a_equipment.Visible = false;
                    a_AutoEntity.Visible = false;
                    //a_PackageRate.Visible = false;
                }
                else if (userRole.Contains("Empanel-Viewer")) //added by Nithya on 17-10-2013
                {
                    a_emp_authtype.Visible = false;
                    a_val_type.Visible = false;
                    a_func_type.Visible = false;
                    a_critical.Visible = false;
                    a_facility_cat.Visible = false;
                    a_accreditation.Visible = false;
                    a_equipment.Visible = false;
                    a_AutoEntity.Visible = false;
                    a_PackageRate.Visible = false;                    
                }
                else
                {
                    Response.Redirect("~/hConnect/LoginPPN.aspx");
                }


            }

        }
        GetNewsFromDB();
    }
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
        Response.Redirect(Page.ResolveClientUrl("~/UserManagement/Logout.aspx"), true);
    }
    protected void ButtonHome_Click(object sender, ImageClickEventArgs e)
    {
        Response.Redirect("~/Dashboard/DashBoardV4.aspx");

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
                strScrolling = strScrolling + "<a href='#' OnClick=" + "javascript:window.open('../LabSync/NewsRoom.aspx?','NewsDetail','width=700,height=400;toolbar=no;');" + "><font weight='bold' face='tahoma' size='2' color='white'>" + "" + "</a>&nbsp;&nbsp;</font>";
            }
            else
            {
                foreach (DataRow dr in RegularNews.Rows)
                {
                    strScrolling = strScrolling + "<a href='#' OnClick=" + "javascript:window.open('../../../LabSync/NewsRoom.aspx?NewsId=" + dr[0].ToString() + "','NewsDetail','width=700,height=400;toolbar=no;');" + "><font  face='tahoma' size='2' color='red'>" + "*" + dr[1].ToString() + "*" + "</a>&nbsp;&nbsp;</font>";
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
            strScrolling = strScrolling + "<a href='#' OnClick=" + "javascript:window.open('../../../LabSync/NewsRoom.aspx','NewsDetail','width=700,height=400;toolbar=no;');" + "><font  face='tahoma' size='2px' color='#1b6599'>" + strScroll + "</a>&nbsp;&nbsp;</font>";
            td_News.InnerHtml = strScrolling;
        }
        finally
        {
            if (HospNewsDT != null) HospNewsDT.Dispose();
            if (ImportantNews != null) ImportantNews.Dispose();
            if (RegularNews != null) RegularNews.Dispose();
        }
    }
}
