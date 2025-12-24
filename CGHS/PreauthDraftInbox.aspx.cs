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

public partial class CGHS_PreauthDraftInbox : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    PreAuthBAL objPreAuth = null;
    UserNewsPublishBAL objUserNewsPublishBAL = null;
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
        else if (!objUserBAL.isPageExits(Session["entitytype"].ToString(), Session["userrole"].ToString(), System.IO.Path.GetFileName(Request.Path)))
        {
            Response.Redirect(logoutUrl);
        }
        else
        {
            if (!IsPostBack)
            {
                LblUserName.Text = Convert.ToString(Session["username"]);
                string userrole = Convert.ToString(Session["userrole"]);
                string entitytype = Session["entitytype"].ToString();
                if ((userrole.Contains("PreAuth")) || (userrole.Contains("PayerCoordinator")) || (userrole.Contains("Finance")))
                {
                    if (entitytype.Equals("H"))
                    {
                        a_preauthdraftinbox.Visible = true;
                        a_newpreauthdraft.Visible = true;
                        a_smartdraft.Visible = true;
                        a_AadhaarValidation.Visible = true;
                    }
                    if (entitytype.Equals("T"))
                    {
                        a_preauthdraftinbox.Visible = true;
                        a_newpreauthdraft.Visible = false;
                        a_AadhaarValidation.Visible = false;
                    }
                }
                else
                {
                    Response.Redirect("~/hConnect/LoginPPN_uictn.aspx");
                }
                GetNewsFromDB();
            }
        }
    }
    #endregion

    #region PRIVATE METHODS
    private void GetNewsFromDB()
    {
        string etype = "";
        DataTable HospNewsDT = null;
        DataTable ImportantNews = null;
        DataTable RegularNews = null;
        try
        {
            objPreAuth = new PreAuthBAL();
            objUserNewsPublishBAL = new UserNewsPublishBAL();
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
            if (Session["NewsHospital"] == null)
            {
                Session["NewsHospital"] = objPreAuth.GetNewsForTPA();
            }
            if (Session["ImportantNews"] == null)
            {
                Session["ImportantNews"] = objUserNewsPublishBAL.GetImportantNews(etype, userrole, entitycode);
            }
            if (Session["RegularNews"] == null)
            {
                Session["RegularNews"] = objUserNewsPublishBAL.GetRegularNews(etype, userrole, entitycode);
            }
            HospNewsDT = (DataTable)Session["NewsHospital"];
            ImportantNews = (DataTable)Session["ImportantNews"];
            RegularNews = (DataTable)Session["RegularNews"];
            string strScrolling = "";
            strScrolling = "<Marquee OnMouseOver='this.stop();' OnMouseOut='this.start();' direction='left'  align='right' scrollamount='4'  width='100%' height='20%'>";

            foreach (DataRow dr in HospNewsDT.Rows)
            {
                string urlpass = QueryStringModule.Encrypt("../../../newsDetail.aspx?NewsId=" + dr[0].ToString());
                strScrolling = strScrolling + "<a href='#' OnClick=" + "javascript:window.open('" + urlpass + "','NewsDetail','width=700,height=400;toolbar=no;');" + "><font  face='tahoma' size='2' color='#ffffff'>" + dr[1].ToString() + "</a>&nbsp;&nbsp;</font>";
            }
            strScrolling = strScrolling + "</Marquee>";
            cellScrolling.InnerHtml = strScrolling;

            strScrolling = "";
            strScrolling = "<Marquee OnMouseOver='this.stop();' OnMouseOut='this.start();' direction='left'  align='right' scrollamount='4'  width='100%' height='20%'>";
            if (ImportantNews.Rows.Count == 0)
            {
                strScrolling = strScrolling + "<a href='#' OnClick=" + "javascript:window.open('../LabSync/NewsRoom.aspx?','NewsDetail','width=700,height=400;toolbar=no;');" + "><font weight='bold' face='tahoma' size='2' color='blue'>" + "" + "</a>&nbsp;&nbsp;</font>";
            }
            else
            {
                foreach (DataRow dr in ImportantNews.Rows)
                {
                    string urlpass = QueryStringModule.Encrypt("../LabSync/NewsRoom.aspx?NewsId=" + dr[0].ToString());
                    strScrolling = strScrolling + "<a href='#' OnClick=" + "javascript:window.open('" + urlpass + "','NewsDetail','width=700,height=400;toolbar=no;');" + "><font weight='bold' face='tahoma' size='2' color='blue'>" + "*" + dr[1].ToString() + "*" + "</a>&nbsp;&nbsp;</font>";
                }
            }
            strScrolling = strScrolling + "</Marquee>";
            cellScrollImp.InnerHtml = strScrolling;

            strScrolling = "";
            strScrolling = "<Marquee OnMouseOver='this.stop();' OnMouseOut='this.start();' direction='left'  align='right' scrollamount='4'  width='100%' height='10%'>";
            if (RegularNews.Rows.Count == 0)
            {
                strScrolling = strScrolling + "<a href='#' OnClick=" + "javascript:window.open('../LabSync/NewsRoom.aspx?','NewsDetail','width=700,height=400;toolbar=no;');" + "><font weight='bold' face='tahoma' size='2' color='blue'>" + "" + "</a>&nbsp;&nbsp;</font>";
            }
            else
            {
                foreach (DataRow dr in RegularNews.Rows)
                {
                    string urlpass = QueryStringModule.Encrypt("../LabSync/NewsRoom.aspx?NewsId=" + dr[0].ToString());
                    strScrolling = strScrolling + "<a href='#' OnClick=" + "javascript:window.open('" + urlpass + "','NewsDetail','width=700,height=400;toolbar=no;');" + "><font  face='tahoma' size='2' color='green'>" + "*" + dr[1].ToString() + "*" + "</a>&nbsp;&nbsp;</font>";
                }
            }

            strScrolling = strScrolling + "</Marquee>";
            cellScrollReg.InnerHtml = strScrolling;

            strScrolling = "";
            int intImpNews = objUserNewsPublishBAL.GetNumberOfImportantNews(etype, userrole, userid, entitycode);
            int intReg = objUserNewsPublishBAL.GetNumberOfRegularNews(etype, userrole, userid, entitycode);
            strScrolling = "Unread News </br>Important= " + intImpNews + "</br> Regular =" + intReg;
            td_NewsPneding.InnerHtml = strScrolling;

            strScrolling = "";
            string strScroll = "Important News </br> Regular News</br> HS News";
            strScrolling = strScrolling + "<a href='#' OnClick=" + "javascript:window.open('../LabSync/NewsRoom.aspx','NewsDetail','width=700,height=400;toolbar=no;');" + "><font  face='tahoma' size='2px' color='purple'>" + strScroll + "</a>&nbsp;&nbsp;</font>";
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
