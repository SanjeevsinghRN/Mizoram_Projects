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

public partial class LabSync_PowerUserEqMISGraph : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

        if (Session["userid"] == null)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('LoginSync.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
            //  Server.Transfer("LoginSync.aspx");
            //   Response.Redirect("LoginSync.aspx");
        }
        else
        {
            if (!IsPostBack)
            {
                string userRole = Session["userrole"].ToString().Trim();
                if (userRole.Contains("HS Power User") || userRole.Contains("Super"))
                {

                }
                else if (userRole.Contains("LabSync Power User"))
                {

                }
                else if (userRole.Contains("Admin"))
                {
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
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('LoginSync.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
                    // Server.Transfer("LoginSync.aspx");
                    //   Response.Redirect("LoginSync.aspx");
                }


            }

        }
    }
}
