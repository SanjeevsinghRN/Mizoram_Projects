using System;
using System.Configuration;
using System.Data;
using System.Web;
using System.Web.UI;


public partial class UserManagement_Logout : System.Web.UI.Page
{
    #region PRIVATE VARIABLE
    UserBAL objUserBAL = null;
    #endregion

    #region PRIVATE METHOD
    #endregion

    #region EVENT FUNCTION
    protected void Page_Load(object sender, EventArgs e)
    {
        string msg = "";
        try
        {
            if (Session["userid"] == null)
            {
                Response.Redirect("~/hConnect/loginppn_uictn.aspx");
            }
            else
            {
                string userid = Session["userid"].ToString();
                objUserBAL = new UserBAL();
                objUserBAL.UpdateLogintrail(userid);
                string logoImage = "";
                if (Session["logo"] != null)
                {
                    logoImage = Session["logo"].ToString();
                }
                string styleSheet = "";
                string innerban = "";
                if (Session["style"] != null)
                {
                    styleSheet = Session["style"].ToString();
                }

                if (Session["innerban"] != null)
                {
                    innerban = Session["innerban"].ToString();
                }

                Session.Clear();

                Session.Abandon();
                Session.RemoveAll();

                if (Request.Cookies["ASP.NET_SessionId"] != null)
                {
                    Response.Cookies["ASP.NET_SessionId"].Value = string.Empty;
                    Response.Cookies["ASP.NET_SessionId"].Expires = DateTime.Now.AddMonths(-20);
                }

                if (Request.Cookies["AuthToken"] != null)
                {
                    Response.Cookies["AuthToken"].Value = string.Empty;
                    Response.Cookies["AuthToken"].Expires = DateTime.Now.AddMonths(-20);
                }

                if (logoImage.Length > 3)
                {
                    Session["logo"] = logoImage;
                    Session["style"] = styleSheet;
                    Session["innerban"] = innerban;
                }
                Response.Redirect("~/hConnect/LoginPPN.aspx");                
            }
        }
        catch (HttpException ex)
        {
            msg = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            msg = "There seems to be an Exception.  !!" + ex.ToString();
        }
    }
    #endregion
}
