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

public partial class PPN_TPA_UI_CaseWithHeldHistory : System.Web.UI.Page
{
    PreAuthBAL objPreAuthBAL = new PreAuthBAL();
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    string decrefno = null;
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
            if (Request.QueryString["REFNO"] != null)
            {
                decrefno = QueryStringModule.DecryptParam("REFNO", Request.QueryString["REFNO"]);
            }
            if (!IsPostBack)
            {
                string refno = "";
                if (decrefno != null)
                {
                    refno = Convert.ToString(decrefno);
                    DataTable dt = new DataTable();
                    dt = objPreAuthBAL.CaseWithHeldHistory(refno);
                    GVCaseWithHeld.DataSource = dt;
                    GVCaseWithHeld.DataBind();
                }
            }
        }
    }
}
