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

public partial class HS_HighEnd_User : System.Web.UI.MasterPage
{
    #region PRIVATE FIELDS
    string HSlogo = "../images/logo.png";
    string HSstyle = "../Style_green.css";
    string HSinnerban = "../images/innerban.jpg";
    int w0 = 125;
    PreAuthBAL objPreAuth = new PreAuthBAL();
    UserNewsPublishBAL objUserNewsPublishBAL = new UserNewsPublishBAL();
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region EVENT METHODS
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
        else
        {
            if (!IsPostBack)
            {
                string entityType = Session["entitytype"].ToString();

                //if (entityType != "T")
                //{
                //    Response.Redirect("~/hConnect/LoginPPN.aspx");
                //}
                //else
                {
                    string userRole = Session["userRole"].ToString();

                    if (userRole.ToString().ToLower().Contains("admin"))
                    {
                        a_MeetingHeldAt_new.Visible = true;
                        a_MeetingHeldAt_inbox.Visible = true;
                    }
                    else if (userRole.ToString().ToLower().Contains("dmo"))
                    {
                        a_highend_new.Visible = true;
                        a_highend_inbox.Visible = true;
                        a_Meeting_inbox.InnerHtml = "<span>Hospital letter</span>";
                    }
                    else
                    {
                        a_Meeting_inbox.Visible = true;
                        a_highend_inbox.Visible = true;
                        //a1_highend_meeting_letter.Visible = true;
                    }
                    if(userRole.ToString().ToLower().Equals("highend dmo") || userRole.ToString().ToLower().Equals("highend dcmo") || userRole.ToString().ToLower().Equals("highend mo"))
                    {
                        a1_highend_followup.Visible = true;
                        a1_highend_followup_mis.Visible = true;
                        a_highend_mis.Visible = true;
                        a_Meeting_inbox.Visible = true;
                    }

                    if (userRole.ToString().ToLower().Equals("highend viewer"))
                    {
                        a1_highend_followup_mis.Visible = true;
                        a_highend_mis.Visible = true;
                    }

                    if (userRole.ToString().ToLower().Equals("highend validator"))
                    {
                        a_highend_mis.Visible = true;
                    }

                    if (userRole.ToString().ToLower().Contains("dmo"))
                    {
                        a_highend_mis.Visible = false;
                    }

                    if (userRole.ToString().ToLower().Equals("highend mo"))
                    {
                        a_highend_packageClaims_mis.Visible = true;
                        a_highend_corpusAmount.Visible = true;
                        a_highend_corpusAmountMIS.Visible = true;

                    }


                    GetUserDetails();
                    GetNewsFromDB();
                    if (Session["logo"] != null)
                    {
                        if (Session["logo"].ToString().Length > 3)
                        {
                            string imageloc = Server.MapPath("../images_hcon") + "/" + Session["logo"].ToString();
                            if (File.Exists(imageloc))
                            {
                                hconlogo.Src = "../images_hcon/" + Session["logo"].ToString();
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
                                hconlogo.Src = HSlogo;
                            }
                        }
                        else
                        {
                            hconlogo.Src = HSlogo;
                        }
                    }
                    else
                    {
                        hconlogo.Src = HSlogo;
                    }

                    if (Session["style"] != null)
                    {
                        if (Session["style"].ToString().Length > 3)
                        {
                            if (File.Exists(Server.MapPath("~/") + Session["style"].ToString()))
                            {
                                hConStyle.Href = "../" + Session["style"].ToString();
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
                            if (File.Exists(Server.MapPath("../images/") + Session["innerban"].ToString()))
                            {
                                hConInnerban.Src = "../images/" + Session["innerban"].ToString();

                            }
                            else
                            {
                                hConInnerban.Src = HSinnerban;
                            }
                        }
                        else
                        {
                            hConInnerban.Src = HSinnerban;
                        }
                    }
                    else
                    {
                        hConInnerban.Src = HSinnerban;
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
        usernamelbl.Text = Session["userName"].ToString();
        rolenamelbl.Text = Session["userRole"].ToString();
        lastloggedinlbl.Text = Session["LastLoginTime"].ToString();
        currenttimelbl.Text = Session["currentlogintime"].ToString();
        hospitalnamelbl.Text = Session["entityName"].ToString();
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
}
