using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Configuration;

public partial class UserAttendance_UserAttendanceMIS : System.Web.UI.Page
{
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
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
                a_userid_aff_attend.HRef = QueryStringModule.Encrypt("EntityUserAttendance_Prod.aspx?Affiliated=Y");
                if (!IsPostBack)
                {                    
                    LblUserName.Text = Convert.ToString( Session["userid"]);
                    string userrole =  Convert.ToString(Session["userrole"]);
                    string entitytype = Convert.ToString(Session["entitytype"]);
                    if (userrole.Contains("Finance") || userrole.Contains("Admin") || userrole.Contains("Power") || userrole.Contains("Head") || userrole.Contains("Manager") || userrole.Contains("Super") || userrole.Equals("Master Viewer"))
                    {
                        if (entitytype.Equals("H"))
                        {
                            a_userid_aff.Visible = false;
                            a_userid_aff_attend.Visible = false;
                        }
                    }
                    else
                    {
                        Response.Redirect(logoutUrl);
                    }

                    if (userrole.Equals("Hospital Power User"))
                    {
                        a_userid_attend.Visible = false;
                        a_userid_aff_attend.Visible = true;
                        a_userid_aff.Visible = true;
                        a1_Home.Visible = true;
                    }

                }

            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('There seems to be an Exception !!');", true);
        }

    }   

}
