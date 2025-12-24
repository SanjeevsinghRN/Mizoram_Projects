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

public partial class LabSync_PowerUserEqMIS : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

        if (Session["userid"] == null)
        {
            Server.Transfer("LoginSync.aspx");
            //   Response.Redirect("LoginSync.aspx");
        }
        else
        {
            if (!IsPostBack)
            {
                LblUserName.Text = Session["userid"].ToString();
                string userRole = Session["userrole"].ToString().Trim();
                if (userRole.Contains("HS Power User") || userRole.Contains("Super"))
                {

                }
                else if (userRole.Contains("LabSync Power User"))
                {

                }
                else if (userRole.Contains("Admin"))
                {
                    a_ppnhome.HRef = "EntityAdminInbox.aspx";
                    if (userRole.Contains("Lab"))
                    {
                    }
                    else if (userRole.Contains("Vendor"))
                    {
                    }
                    else
                    {
                    }

                }
                else
                {
                    Server.Transfer("LoginSync.aspx");
                    //   Response.Redirect("LoginSync.aspx");
                }


            }

        }
    }
}
