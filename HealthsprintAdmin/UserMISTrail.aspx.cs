using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.OleDb;

public partial class HealthsprintAdmin_UserMISTrail : System.Web.UI.Page
{
    MISDownloadTrailBAL MISBAL = null;
    HelperBAL HelpBal = new HelperBAL();
    DataTable dt = null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    string decuserid = null;
    string decusername = null;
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

                    string userRole = Session["userRole"].ToString();
                    if (userRole.Contains("HS Power User") || userRole.Contains("Super"))
                    {

                        if (decuserid != null)
                        {
                            string userid = Convert.ToString(decuserid);
                            if ((userid.Length) >= 3 && (userid.Length) <= 50)
                            {
                                if (HelpBal.CheckBlackList(userid))
                                {
                                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Invalid User Id.');window.close();", true);
                                }
                                else
                                {
                                    string username = "";
                                    if (decusername != null)
                                    {
                                        username = Convert.ToString(decusername);
                                    }
                                    MISBAL = new MISDownloadTrailBAL();
                                    LblUserIdName.Text = "User Id: " + userid + " And User Name: " + username;
                                    dt = new DataTable();
                                    dt = MISBAL.UserMISdownloadTrail(userid);
                                    GridView1.DataSource = dt;
                                    GridView1.DataBind();
                                    if (dt.Rows.Count < 1)
                                    {
                                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Invalid User Id.');window.close();", true);
                                    }

                                }
                            }
                            else
                            {
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Invalid User Id.');window.close();", true);
                            }
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Invalid User Id.');window.close();", true);
                        }

                    }
                    else
                    {
                        Response.Redirect(logoutUrl);
                    }

                }
            }
        }
        catch (HttpException ex)
        {
            LblUserIdName.Text = "There seems to be a Network Problem.";
        }
        catch (Exception ex)
        {
            LblUserIdName.Text = ex.ToString();
        }
        finally
        {
            dt.Dispose();
            MISBAL = null;
        }
    }
}
            