using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Configuration;

public partial class HealthsprintAdmin_UserAttendance : System.Web.UI.Page
{

    #region PRIVATE FIELDS
    UserBAL objUserBAL = null;
    int duration = 130;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    string decuserid = null;
    string decusername = null;
    #endregion

    #region PRIVATE EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        DataTable dt = null;
        try
        {
            objUserBAL = new UserBAL();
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
                    if (Request.QueryString["userid"] != null)
                    {
                        decuserid = QueryStringModule.DecryptParam("userid", Request.QueryString["userid"]);
                    }
                    if (Request.QueryString["username"] != null)
                    {
                        decusername = QueryStringModule.DecryptParam("username", Request.QueryString["username"]);
                    }

                    string entityType = Session["entitytype"].ToString();
                    if (entityType != "HS")
                    {
                        //    Response.Redirect("~/hConnect/LoginPPN.aspx");
                    }
                    string userid = Convert.ToString(decuserid).Trim();
                    string username = Convert.ToString(decusername).Trim();

                    if ((userid.Length < 3) || (username.Length < 3))
                    {
                        lblUserIdNameEntity.Text = "In-Valid User ID or User Name";
                    }
                    else
                    {
                        if ((userid.Contains("'")) || (userid.Contains("--")) || (userid.Contains(";")))
                        {
                            lblUserIdNameEntity.Text = "In-Valid User ID or User Name";
                        }
                        else
                        {
                            objUserBAL = new UserBAL();
                            lblUserIdNameEntity.Text = " USERID: " + userid + "; UserName: " + username;
                            dt = objUserBAL.UserAttendanceInfo(userid,duration);
                            GridView1.DataSource = dt;
                            GridView1.DataBind();

                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('There seems to be an Exception !!');", true);
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }


    }
    #endregion

}
