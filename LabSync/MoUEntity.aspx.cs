using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class LabSync_MoUEntity : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    int cachexp = 5;
    MoUDataEntityBAL MOUBAL = null;
    HelperBAL HelpBAL = new HelperBAL();
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] == null)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('LoginSync.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
        }
        else
        {
            Lblmsg.Text = "";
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
                    string userRole = Session["userrole"].ToString().Trim();
                    if (userRole.Contains("Power User") || userRole.Contains("Admin") || userRole.Contains("Manager"))
                    {
                        // FillMoUdetails();
                    }
                    else
                    {
                        if (Request.QueryString["jobrole"] != null)
                        {
                            string jobrole = QueryStringModule.DecryptParam("jobrole", Request.QueryString["jobrole"].ToString()); //Convert.ToString(Request.QueryString["jobrole"]);
                            if ((jobrole.Length > 2) && (jobrole.Length <= 50))
                            {
                                if (HelpBAL.CheckBlackList(jobrole))
                                {
                                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('LoginSync.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
                                }
                                else
                                {
                                    MOUBAL = new MoUDataEntityBAL();
                                    string entitycode = Convert.ToString(Session["entitycode"]);
                                    string cachekey = entitycode + "_HRMJobAsHR";
                                    if (Cache[cachekey] == null)
                                    {
                                        MOUBAL.GetHRMJobRoleAsHR(entitycode);
                                    }
                                    if (Cache[cachekey] != null)
                                    {
                                        string jobroleAsHr = Convert.ToString(Cache[cachekey]);
                                        if (jobroleAsHr.Contains(jobrole))
                                        {
                                            FillMoUdetails();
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
        }
    }
  
    protected void Btnsearch_Click(object sender, EventArgs e)
    {
        DataTable globalDataTable = null;
        MOUBAL = new MoUDataEntityBAL();
        string entitycode = Convert.ToString(Session["entitycode"]);
        string serachkey = Textsearch.Text.Trim().ToUpper();
        string userRole = Convert.ToString(Session["userrole"]);
        try
        {
            globalDataTable = new DataTable();
            globalDataTable = MOUBAL.SearchMoUdetails(serachkey, entitycode);
            GridInvoice.DataSource = globalDataTable;
            GridInvoice.DataBind();
            string cachkey = Session.SessionID + "_MoUENTITYIbx";
            Cache.Insert(cachkey, globalDataTable, null, DateTime.Now.AddMinutes(5), TimeSpan.Zero);
            if (globalDataTable.Rows.Count < 1)
            {
                Lblmsg.Text = "No item to Show !!";
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
        finally
        {
            MOUBAL = null;
            if (globalDataTable != null) { globalDataTable.Dispose(); }
        }
    }

    protected void GridInvoice_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string cachkey = Session.SessionID + "_MoUENTITYIbx";
            if (Cache[cachkey] == null)
            {
                FillMoUdetails();
            }
            DataTable dt = null;
            dt = (DataTable)Cache[cachkey];
            GridInvoice.PageIndex = e.NewPageIndex;
            GridInvoice.DataSource = dt;
            GridInvoice.DataBind();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
    }

    protected void GridInvoice_OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                LinkButton lbDownload = (LinkButton)e.Row.FindControl("lbReport");
                ScriptManager1.RegisterPostBackControl(lbDownload);


                if (((GridView)sender).DataKeys[e.Row.RowIndex].Value.ToString().Length < 3)
                {
                    ((LinkButton)e.Row.FindControl("lbReport")).Visible = false;
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
    }

    protected void lbReport_OnCommand(object sender, CommandEventArgs e)
    {
        try
        {
            string fixedpath = ConfigurationManager.AppSettings["pgfilelocation"] + "\\";
            string fileName = e.CommandName.ToString();
            string path = fixedpath + fileName;
            System.IO.FileInfo file = new System.IO.FileInfo(path);
            if (file.Exists)
            {
                Response.Clear();
                Response.AddHeader("Content-Disposition", "attachment; filename=" + file.Name);
                Response.AddHeader("Content-Length", file.Length.ToString());
                Response.ContentType = "application/octet-stream";
                Response.TransmitFile(file.FullName);
                Response.End();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('This file does not exist in the Server!!');", true);
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }

    }
    #endregion

    #region PRIVATE METHODS
    private void FillMoUdetails()
    {
        DataTable globalDataTable = null;
        string condition = "";
        string conquery = "";
        string entitycode = Convert.ToString(Session["entitycode"]);
        string userRole = Convert.ToString(Session["userrole"]);
        MOUBAL = new MoUDataEntityBAL();
        try
        {
            globalDataTable = new DataTable();
            globalDataTable = MOUBAL.GetMoUdetails(entitycode, entitycode);
            GridInvoice.DataSource = globalDataTable;
            GridInvoice.DataBind();
            string cachkey = Session.SessionID + "_MoUENTITYIbx";
            Cache.Insert(cachkey, globalDataTable, null, DateTime.Now.AddMinutes(5), TimeSpan.Zero);
            if (globalDataTable.Rows.Count < 1)
            {
                Lblmsg.Text = "No item to Show !!";
            }
        }
        finally
        {
            if (globalDataTable != null)
            {
                globalDataTable.Dispose();
            }

        }
    }
     #endregion
}
