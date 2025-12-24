using System;
using System.Data;
using System.Web;
using System.IO;
public partial class LabSync_PowerUserMIS : System.Web.UI.Page
{  
    #region EVENT METHODS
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
                if (userRole.Contains("Power User") || userRole.Contains("Super"))
                {                
                }
                else
                {
                    Server.Transfer("LoginSync.aspx");
                    //   Response.Redirect("LoginSync.aspx");
                }
            }
        }
    }
    #endregion
}
