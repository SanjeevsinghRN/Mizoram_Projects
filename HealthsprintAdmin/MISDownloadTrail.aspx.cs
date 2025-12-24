using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class HealthsprintAdmin_DownloadMISTrail : System.Web.UI.Page
{   
    #region private fields
    MISDownloadTrailBAL MISBAL = null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    int CacheExp = 5;
   #endregion

    #region event methods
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
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "MISDownloadDt";
                GridView1.DataSourceID = "ObjectDataSource1";

                msgLB.Text = "";
                if (!IsPostBack)
                {
                    string userRole = Session["userRole"].ToString();

                    if (userRole.Contains("HS Power User") || userRole.Contains("Super"))
                    {
                        ShowdownloadTrail();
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
            msgLB.Text = "There seems to be a Network Problem.";
        }
        catch (Exception ex)
        {
            msgLB.Text = ex.ToString();
        }
    }
    protected void BtnMISTrail_Click(object sender, EventArgs e)
    {
        HelperBAL objHelperBAL = new HelperBAL();
        string specialCharError = "";
        specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
        if (txtFromDate.Value.Length < 3)
        {
            msgLB.Text = "Please select the date.";
            return;
        }
        if (txtFromDate.Value.Length > 0 && !objHelperBAL.checkDate(txtFromDate.Value.Trim()))
        {
            msgLB.Text = "Date format is wrong.";
            return;
        }
        ShowdownloadTrail();
    }

    #endregion

    #region private methods
    private void ShowdownloadTrail()
    {
        string fromdate = txtFromDate.Value.Trim();
        DataTable dt = null;
        MISBAL = new MISDownloadTrailBAL();
        try
        {
            if (fromdate.Length == 10)
            {
                dt = new DataTable();
                dt = MISBAL.GetShowdownloadTrail(fromdate);
                msgLB.Text = "MIS Download Trail for " + fromdate + ".";
            }
            else
            {
                dt = new DataTable();
                dt = MISBAL.GetTodaysdownloadTrail();
                msgLB.Text = "MIS Download Trail for Today.";              
            }

            string cachekey = "MISDownloadTrail_" + Session.SessionID;
            Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
            if (dt.Rows.Count < 1)
            {
                msgLB.Text = "No Item to Show.";
            }
        }
        catch (HttpException ex)
        {
            msgLB.Text = "There seems to be a Network Problem.";
        }
        catch (Exception ex)
        {
            msgLB.Text = ex.ToString();
        }
        finally
        {
            dt.Dispose();           
        }
        
    }
    #endregion

    protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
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
        catch (HttpException ex)
        {

        }
        catch (Exception ex)
        {
        }
    }
}
