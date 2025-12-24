using System;
using System.Configuration;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class PPN_TPA_UI_TPAEFT : System.Web.UI.Page
{
    #region PRIVATE VARIABLES
    string entityArray = "'T_15020'";
    PackageBAL objPackageBal = null;
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    int upload_filelength = Convert.ToInt32(ConfigurationManager.AppSettings["upload_filelength"]);
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region EVENT FUNCTIONS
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
                    GridViewPackage.Columns[1].Visible = false;
                }
            }
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = Err_Text;
            appErr.Err_Log_Write("GridViewPackage_RowDataBound ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team. ");
        }
        catch (Exception ex)
        {
            MessageLBL.Text = Err_Text;
            appErr.Err_Log_Write("GridViewPackage_RowDataBound ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team. ");
        }
    }
    #endregion

    #region PRIVATE METHODS
    protected void ShowPackageData()
    {
        System.Data.DataTable oDt = new System.Data.DataTable();
        objPackageBal = new PackageBAL();
        try
        {
            string provider = Session["entitycode"].ToString();
            oDt = objPackageBal.ShowPackageData(provider, entityArray);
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
    #endregion

    protected void GridViewPackage_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (!IsCallback)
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
                MessageLBL.Text = Err_Text;
                appErr.Err_Log_Write("GridViewPackage_RowDataBound ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team. ");
            }
            catch (Exception ex)
            {
                MessageLBL.Text = Err_Text;
                appErr.Err_Log_Write("GridViewPackage_RowDataBound ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team. ");
            }
            finally
            {
            }
        }
    }
}