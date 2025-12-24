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
using System.Data.OleDb;
public partial class LabSync_ManageInvoice : System.Web.UI.Page
{
    ManageInvoiceBAL objManageInvoiceBAL = null;
    HelperBAL objHelperBAL = null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    string decjobrole = null;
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
            try
            {
                if (Request.QueryString["jobrole"] != null)
                {
                    decjobrole = QueryStringModule.DecryptParam("jobrole", Request.QueryString["jobrole"]);
                }
                Lblmsg.Text = "";
                if (!IsPostBack)
                {
                    ViewState["jobRoleAsHR"] = false;
                    string userRole = Session["userrole"].ToString().Trim();
                    objHelperBAL = new HelperBAL();
                    objManageInvoiceBAL = new ManageInvoiceBAL();
                    if (userRole.Contains("Power User") || userRole.Contains("Super"))
                    {
                        FillEntitydetails();
                    }
                    else
                    {
                        if (decjobrole != null)
                        {
                            string jobrole = Convert.ToString(decjobrole);
                            if ((jobrole.Length > 2) && (jobrole.Length <= 50))
                            {
                                if (objHelperBAL.CheckBlackList(jobrole))
                                {
                                    Response.Redirect(logoutUrl);
                                }
                                else
                                {
                                    string entitycode = Convert.ToString(Session["entitycode"]);
                                    string cachekey = entitycode + "_HRMJobAsHR";
                                    if (Cache[cachekey] == null)
                                    {
                                        objManageInvoiceBAL.GetHRMJobRoleAsHR(entitycode);
                                    }
                                    if (Cache[cachekey] != null)
                                    {
                                        string jobroleAsHr = Convert.ToString(Cache[cachekey]);
                                        if (jobroleAsHr.Contains(jobrole))
                                        {
                                            ViewState["jobRoleAsHR"] = true;
                                            FillEntitydetails();
                                        }
                                    }
                                }
                            }
                            else
                            {
                                Response.Redirect(logoutUrl);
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
                Lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team !!" + ex.ToString();
            }
            catch (Exception ex)
            {
                Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team !!" + ex.ToString();
            }
            finally
            {
                if (objHelperBAL != null) { objHelperBAL = null; }
                if (objManageInvoiceBAL != null) { objManageInvoiceBAL = null; }
            }
        }
    }

    private void FillEntitydetails()
    {
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            string userRole = Session["userrole"].ToString().Trim();
            string searchkey = Textsearch.Text.Trim().ToLower();
            bool jobRoleAsHR = Convert.ToBoolean(ViewState["jobRoleAsHR"]);
            DataTable globalDataTable = null;
            string jobrole = "";
            if (decjobrole != null)
            {
                jobrole = Convert.ToString(decjobrole);
            }
            objManageInvoiceBAL = new ManageInvoiceBAL();
            globalDataTable = new DataTable();
            globalDataTable = objManageInvoiceBAL.FillEntitydetails(searchkey, userRole, jobRoleAsHR, jobrole, entitycode);
            GridInvoice.DataSource = globalDataTable;
            GridInvoice.DataBind();
            string cachkey = Session.SessionID + "_POWERInvoiceIbx";
            Cache.Insert(cachkey, globalDataTable, null, DateTime.Now.AddMinutes(5), TimeSpan.Zero);
            if (globalDataTable.Rows.Count < 1)
            {
                Lblmsg.Text = "No item to Show !!";
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be an HttpException. Please inform the IT Team !!" + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team !!" + ex.ToString();
        }
        finally
        {
            if (objHelperBAL != null) { objHelperBAL = null; }
            if (objManageInvoiceBAL != null) { objManageInvoiceBAL = null; }
        }        
    }
    protected void Btnsearch_Click(object sender, EventArgs e)
    {
        string serachkey = Textsearch.Text.Trim();
        if (serachkey.Length > 2)
        {
            string specialCharError = "";
            objHelperBAL = new HelperBAL();
            specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
            if (serachkey.Length > 0 && !objHelperBAL.checkSpecialChar(serachkey))
            {
                Lblmsg.Text = specialCharError + " in Search Input.";
                return;
            }
            FillEntitydetails();
        }
        else
        {
            Lblmsg.Text = "Please Enter Search input of atleast 3 Character.";
        }
    }

    protected void GridInvoice_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string cachkey = Session.SessionID + "_POWERInvoiceIbx";
            if (Cache[cachkey] == null)
            {
                FillEntitydetails();
            }
            DataTable dt = null;
            dt = (DataTable)Cache[cachkey];
            GridInvoice.PageIndex = e.NewPageIndex;
            GridInvoice.DataSource = dt;
            GridInvoice.DataBind();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team !!" + ex.ToString();
        }        
    }

    protected void GridInvoice_RowDataBound(object sender, GridViewRowEventArgs e)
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
