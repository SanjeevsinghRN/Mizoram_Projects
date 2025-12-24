using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Configuration;

public partial class LabSync_UserLoginTrail : System.Web.UI.Page
{
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    string decuserid = null;
    string decusername = null;
    #region Event Methods
    protected void Page_Load(object sender, EventArgs e)
    {
        HelperBAL objHealperBAL = new HelperBAL();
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
                if (Request.QueryString["userid"] != null)
                {
                    decuserid = QueryStringModule.DecryptParam("userid", Request.QueryString["userid"]);
                }
                if (Request.QueryString["username"] != null)
                {
                    decusername = QueryStringModule.DecryptParam("username", Request.QueryString["username"]);
                }

                if (!IsPostBack)
                {
                    if ((decuserid != null) && (decusername != null))
                    {
                        string userid = decuserid.Trim();
                        string username = decusername.Trim();
                        if ((userid.Length > 2) && (userid.Length < 51) && (username.Length > 2) && (username.Length < 51))
                        {
                            if ((objHealperBAL.CheckBlackList(userid)) || (objHealperBAL.CheckBlackList(username)))
                            {
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Invalid User Id !!');window.close();", true);
                            }
                            else
                            {
                                UserNameLB.Text = username;
                                UserIdLB.Text = userid;
                                if (GetUserTrailInfo().Rows.Count < 1)
                                {
                                    Lblmsg.Text = "There is no Login Details for " +username + "!!";
                                }
                                GridView1.DataSource = GetUserTrailInfo();
                                GridView1.DataBind();
                            }
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Invalid User Id  !!');window.close();", true);
                        }
                    }
                }

            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
    }
    #endregion

    #region Private Methods
    private DataTable GetUserTrailInfo()
    {
        UserLoginTrailBAL BAL = new UserLoginTrailBAL();
        string userid = decuserid.Trim();
        DataTable dt = BAL.GetLoginTrailInfo(userid);
        return dt;
    }
    #endregion
}
