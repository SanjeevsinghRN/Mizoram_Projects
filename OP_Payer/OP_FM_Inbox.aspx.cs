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

public partial class OP_Payer_OP_FM_Inbox : System.Web.UI.Page
{
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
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
                string requesttype = "op";
                a_panprovider.HRef = "~/Payer/PAN_TAN_ServiceTaxHospital.aspx?reqtype=" + requesttype;
                a_panprovider_bulk.HRef = "~/Payer/PAN_TAN_ServiceTaxHospitalBulk.aspx?reqtype=" + requesttype;
                string userrole = Session["userrole"].ToString().Trim();
                if (userrole.Equals("Payer Viewer"))
                {
                    a_bank.Visible = false;
                    a_bankpayer.Visible = false;
                    a_panprovider.Visible = false;
                    a_panpayer.Visible = false;
                    a_tds.Visible = false;
                    a_mis.Visible = false;
                    a_epaybulk.Visible = false;
                    a_Resettlement.Visible = false;
                }
                if (userrole.Equals("Viewer"))
                {
                    a_bankpayer.Visible = false;
                    a_panpayer.Visible = false;
                    a_tds.Visible = false;
                    a_mis.Visible = false;
                    a_epaybulk.Visible = false;
                    a_Resettlement.Visible = false;
                }
                if (userrole.Contains("Finance"))
                {
                    a_panprovider_bulk.Visible = true;
                }
            }
        }
    }
}
