using System;
using System.Data;
using System.Web;
using System.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Threading;

public partial class OP_PPN_OP_HospTPAPackageInfo : System.Web.UI.Page
{
    #region PRIVATE VARIABLES
    string entityArray = "'T_15020'";
    OPPackageBAL objOPPackageBAL = null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region EVENT METHODS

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
                    ShowPackageData();
                }
            }
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team.";
        }
    }

    #endregion

    #region PRIVATE METHODS

    protected void ShowPackageData()
    {
        System.Data.DataTable oDt = new System.Data.DataTable();
        objOPPackageBAL = new OPPackageBAL();
        try
        {
            //string provider = Convert.ToString(Session["entitycode"]);
            string provider = "";
            string entitytype = Convert.ToString(Session["entitytype"]);
            if (entitytype.Equals("H"))
            {
                provider = Convert.ToString(Session["entitycode"]);
            }
            
            oDt = objOPPackageBAL.ShowPackageData(provider, entityArray);
            GridViewPackage.DataSource = oDt;
            GridViewPackage.DataBind();
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be an Exception." + ex.Message;
        }
        finally
        {
            if (oDt != null)
            {
                oDt.Dispose();
            }
        }
    }
    protected void GridViewPackage_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                HyperLink hyper = (HyperLink)e.Row.Cells[0].Controls[0];
                string url = hyper.NavigateUrl.ToString();
                hyper.NavigateUrl = QueryStringModule.Encrypt(url);
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + ex.ToString() + ");", true); 
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert(" + ex.ToString() + ");", true); 
        }
    }
    #endregion
}
