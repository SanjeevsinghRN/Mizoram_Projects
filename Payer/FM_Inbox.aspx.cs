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

public partial class Payer_FM_Inbox : System.Web.UI.Page
{
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();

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
                string userrole = Session["userrole"].ToString().Trim();
                string entitytype = Session["entitytype"].ToString();
                if ((entitytype == "I")|| (entitytype == "T"))
                {
                    
                }
                else if ((entitytype == "H"))
                {
                    a_bank.Visible = false;
                    a_bankpayer.Visible = false;
                    a_Resettlement.Visible = false;
                    //a_taxPayeeAcc.Visible = false;
                    //a_otherDeduction.Visible = false;
                    //a_OtherAccAffi.Visible = false;
                }
                else
                {
                    Response.Redirect("~/hConnect/LoginPPN.aspx");
                }
                if (userrole.Equals("Viewer") || userrole.Equals("Payer Viewer"))
                {
                    //a_bank.Visible = false;
                    //a_bankpayer.Visible = false;
                    //a_panprovider.Visible = false;
                    //a_panpayer.Visible = false;
                    //a_mis.Visible = false;
                    a_tds.Visible = false;
                    a_epaybulk.Visible = false;
                    a_profile.Visible = false;

                    a_bank.Visible = true;
                    a_bankpayer.Visible = true;
                    a_panprovider.Visible = true;
                    a_panpayer.Visible = true;
                    a_mis.Visible = true;
                    a_Resettlement.Visible = true;
                }

                if (userrole.Contains("Finance"))
                {
                    a_panprovider_bulk.Visible = true;
                }

            }

        }
    }
}
