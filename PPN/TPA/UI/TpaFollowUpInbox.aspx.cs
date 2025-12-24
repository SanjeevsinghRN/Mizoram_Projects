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

public partial class PPN_TPA_UI_TpaFollowUpInbox : System.Web.UI.Page
{
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();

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
            string requesttype = "followup";
            a_Paymentmis.HRef = "~/Payer/FM_MIS.aspx?reqtype=" + requesttype;
            string entitytype = Convert.ToString(Session["entitytype"]);
            LblUserName.Text = Session["userid"].ToString();
            string userrole = Convert.ToString(Session["userrole"]);
            if (userrole.Equals("Viewer") || userrole.Contains("Govt Viewer") || userrole.Equals("Master Viewer"))
            {
                a_HighEndPreauthInbox.Visible = true;
                a_HighEndClaimInbox.Visible = true;
                a_HighEndMis.Visible = true;
                a_Paymentmis.Visible = true;
            }
        }
    }
    #endregion
}
