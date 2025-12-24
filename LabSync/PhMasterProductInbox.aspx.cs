using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class LabSync_PhMasterProductInbox : System.Web.UI.Page
{
    #region Private Fields
    double CacheExp = 5;
    PhMasterProductInboxBAL PhMBAL = null;
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region Event Methods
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
                ODSProduct.SelectMethod = "Select";
                ODSProduct.TypeName = "PHMasterProductInbox";
                GVProductCatalog.DataSourceID = "ODSProduct";

                LblMsg.Text = "";

                if (!IsPostBack)
                {
                    string sessmsg = Convert.ToString(Session["msg"]);
                    if (sessmsg.Length > 3)
                    {
                        LblMsg.Text = sessmsg;
                        string cachekey = "PHMasterProduct_" + Session.SessionID;
                        if (Cache[cachekey] != null)
                        {
                            Cache.Remove(cachekey);
                        }

                    }

                    Session["msg"] = "";

                    // FillProductDetails();

                    string userRole = Session["userrole"].ToString().Trim();
                    if (!(userRole.Contains("Power User") || userRole.Contains("Admin") || userRole.Contains("Super User")))
                    {
                        a_newitem.Visible = false;
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be a Network Problem.";
        }
        catch (Exception ex)
        {
            LblMsg.Text = ex.ToString();
        }
    }

    protected void BtnSearch_OnClick(object sender, EventArgs e)
    {
        try
        {
            string searchstr = TxtSearch.Text.Trim();
            if (searchstr.Length > 2)
            {
                FillProductDetails();
            }
            else
            {
                LblMsg.Text = "Please Enter Atleast 3 Characters To Start Search.";
            }
        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be a Network Problem.";
        }
        catch (Exception ex)
        {
            LblMsg.Text = ex.ToString();
        }
    }
     #endregion

    #region Private Methods
    private void FillProductDetails()
    {
        PhMBAL = new PhMasterProductInboxBAL();
        DataTable dt = null;
        string searchstr = TxtSearch.Text.Trim().ToUpper();
        try
        {
            dt = new DataTable();
            dt = PhMBAL.SearchProductDetails(searchstr);
            if (dt.Rows.Count < 1)
            {
                LblMsg.Text = "No Item To Show.";
            }

            string cachekey = "PHMasterProduct_" + Session.SessionID;
            Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
        }     
        finally
        {
            PhMBAL = null;
            if (dt != null) { dt.Dispose(); }
        }
    }

    protected void GVProductCatalog_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (!IsCallback)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    HyperLink hypreffno = (HyperLink)e.Row.Cells[0].Controls[0];
                    hypreffno.NavigateUrl = QueryStringModule.Encrypt(hypreffno.NavigateUrl);
                }
            }
            catch (HttpException ex)
            {
                LblMsg.Text = Err_Text;
                appErr.Err_Log_Write("dgrdsearch_RowDataBound ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
            }
            catch (Exception ex)
            {
                LblMsg.Text = Err_Text;
                appErr.Err_Log_Write("dgrdsearch_RowDataBound ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
            }
        }
    }
     #endregion
    

}
