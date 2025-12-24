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
using Oracle.ManagedDataAccess.Client;
public partial class LabSync_OP_TrailClaimsDataReset : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    int cacheExp = 5; //Cache Expiration in Minutes
    OPClaimsBAL objClaimsBAL = null;
    HelperBAL objHelperBAL = null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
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
            LblMsg.Text = "";
            ObjectDataSource1.SelectMethod = "Select";
            ObjectDataSource1.TypeName = "TrailClaimsDataReset";
            GVPrintTrail.DataSourceID = "ObjectDataSource1";
            if (!IsPostBack)
            {
                bool flag = true;
                string userRole = Convert.ToString(Session["userrole"]).Trim();
                if (userRole.Contains("HS Power User") || userRole.Contains("Super"))
                {
                }
                else if (userRole.Contains("Admin") || userRole.Contains("Manager") || userRole.Contains("CMO") || userRole.Contains("Head"))
                {
                }
                else
                {
                    flag = false;
                    Response.Redirect(logoutUrl);
                }

                if (flag)
                {
                    FillResetGridView();
                }
            }
        }
    }

    protected void GVPrintTrail_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        string Cachkey = "claimresettrail " + Session.SessionID;
        if (Cache[Cachkey] == null)
        {
            FillResetGridView();
        }
        GVPrintTrail.PageIndex = e.NewPageIndex;
    }

    protected void BtnBillTrail_Click(object sender, EventArgs e)
    {
        FillResetGridView();
    }
    #endregion

    #region PUBLIC METHODS
    void FillResetGridView()
    {
        DataTable globdt = new DataTable();
        try
        {
            objClaimsBAL = new OPClaimsBAL();
            string query_main = "";
            string dateQuery = ValidateDates();
            string fromdate = txtFromDate.Value.Trim();


            string entitytype = Convert.ToString(Session["entitytype"]);
            string payercode = Convert.ToString(Session["entitycode"]);
            string Cachkey = "claimresettrail" + Session.SessionID;
            globdt = objClaimsBAL.FillResetGridView(entitytype, dateQuery, fromdate, payercode);
            Cache.Insert(Cachkey, globdt, null, DateTime.MaxValue, TimeSpan.FromMinutes(cacheExp));
            if (globdt.Rows.Count < 1)
            {
                LblMsg.Text = "There is no Item to Show !!";
            }
        }
        catch (Exception ex)
        {
            LblMsg.Text = "Data Cannot be load !!";
        }
        finally
        {
            globdt.Dispose();
        }
    }

    protected string ValidateDates()
    {
        string dateQuery = "";
        string fromdate = txtFromDate.Value.Trim();
        if ((fromdate.Length == 10) && (fromdate.Contains("/")))
        {
            dateQuery = @" and  convert(varchar(10),RESETDATE,103)=? ";
            return dateQuery;
        }
        else
        {
            dateQuery = @" and convert(datetime,RESETDATE,103) > (convert(datetime,getdate(),103))-60   ";
            return dateQuery;
        }
    }
    #endregion

}
