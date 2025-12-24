using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;

public partial class LabSync_EntityManageUsers : BasePage
{
    #region PRIVATE FIELDS
    string conquery = "";
    double cachexp = 5;
    string cachkey = "";
    string query_main = "";
    ManageUsersBAL objManageUsersBAL = null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (this.Master != null)
            {
                var masterPage = this.Master as HS_TPA_User;
                if (masterPage != null)
                {
                    masterPage.MasterHeaderLabel.Text = "MUHCS - Admin control";
                }
            }
            if (Session["userid"] == null || Session["AuthToken"] == null || Request.Cookies["AuthToken"] == null)
            {
                Response.Redirect(logoutUrlSession);
            }
            else if (Session["AuthToken"] != null && Request.Cookies["AuthToken"] != null && !Session["AuthToken"].ToString().Equals(Request.Cookies["AuthToken"].Value))
            {
                Response.Redirect(logoutUrlSession);
            }
            //else if (!objUserBAL.isPageExits(Session["entitytype"].ToString(), Session["userrole"].ToString(), System.IO.Path.GetFileName(Request.Path)))
            //{
            //    Response.Redirect(logoutUrl);
            //}
            else
            {
                if (Session["msg"] != "")
                {
                    string cachekey = Session.SessionID + "_HSPOWERadmininbox";
                    Cache.Remove(cachekey);

                    string message = string.Empty;
                    if (Session["msg"] != null && !string.IsNullOrEmpty(Session["msg"].ToString()))
                    {
                        message = Session["msg"].ToString().Replace("'", "\\'");
                        string script = string.Format(
                            "<script type='text/javascript'>alert('{0}');</script>",
                            message
                        );
                        ClientScript.RegisterStartupScript(this.GetType(), "alertOnly", script);
                    }
                    Session["msg"] = "";
                }


                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "PoweruseradminInbox";
                GridBranch.DataSourceID = "ObjectDataSource1";
                if (!IsPostBack)
                {
                    string userrole = Session["userrole"].ToString().Trim();
                    FilladminGridView();
                    //if (userrole.Contains("Admin"))
                    //{
                    //    if (userrole.Contains("Lab"))
                    //    {
                    //    }
                    //    else if (userrole.Contains("Vendor"))
                    //    {
                    //    }
                    //    else
                    //    {
                    //    }
                    //}
                    //else
                    //{
                    //    Response.Redirect(logoutUrl);
                    //}

                }
            }
        }
        catch (HttpException ex)
        {
            // Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
            ShowMessage("", "", ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!", "");
        }
        catch (Exception ex)
        {
            //  Lblmsg.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
            ShowMessage("", "", ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!", "");
        }
    }

    protected void Gridbranch_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            cachkey = Session.SessionID + "_HSPOWERadmininbox";
            if (Cache[cachkey] == null)
            {
                FilladminGridView();
            }
            DataTable dt = null;
            dt = (DataTable)Cache[cachkey];
            GridBranch.PageIndex = e.NewPageIndex;
        }
        catch (HttpException ex)
        {
           // Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
            ShowMessage("", "", ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!", "");
        }
        catch (Exception ex)
        {
            // Lblmsg.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
            ShowMessage("", "", ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!", "");
        }
    }

    protected void Btnsearch_Click(object sender, EventArgs e)
    {
        try
        {
            string serachkey = Textsearch.Text.Trim();
            string cachekey = Session.SessionID + "_HSPOWERadmininbox";
            Cache.Remove(cachekey);
            if (serachkey.Length > 2)
            {
                string specialCharError = "";
                HelperBAL objHelperBAL = new HelperBAL();
                specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
                if (serachkey.Length > 0 && !objHelperBAL.checkSpecialChar(serachkey))
                {
                   // Lblmsg.Text = specialCharError + " in Search Input.";
                    ShowMessage("", specialCharError + " in Search Input.", "", "");
                    return;
                }

                FilladminGridView();
            }
            else
            {
                // Lblmsg.Text = "Please Enter Search input of atleast 3 Character !!";
                ShowMessage("", "Please Enter Search input of atleast 3 Character !!", "", "");
            }
        }
        catch (HttpException ex)
        {
           // Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
            ShowMessage("", "", ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!", "");
        }
        catch (Exception ex)
        {
           // Lblmsg.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
            ShowMessage("", "", ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!", "");
        }
    }
    #endregion

    #region PRIVATE METHODS

    public void FilladminGridView()
    {
        DataTable dt = null;
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            string userRole = Convert.ToString(Session["userrole"]);
            string serachkey = Textsearch.Text.Trim().ToUpper();
            if (serachkey.Contains("'"))
            {
                serachkey = serachkey.Replace("'", "''");
            }

            objManageUsersBAL = new ManageUsersBAL();
            string cachekey = Session.SessionID + "_HSPOWERadmininbox";
            objManageUsersBAL.FilladminGridView(entitycode, userRole, serachkey);
            //if (Cache[cachekey] == null)
            //{
            //    objManageUsersBAL.FilladminGridView(entitycode, userRole, serachkey);

            //}
            dt = (DataTable)Cache[cachekey];
            if (dt.Rows.Count < 1)
            {
                //Lblmsg.Text = "There is no Item to Show !!";
                ShowMessage("", "There is no Item to Show !!","","");
            }
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    #endregion

    protected void GridBranch_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                HyperLink hyper = (HyperLink)e.Row.Cells[0].Controls[0];
                string userid = DataBinder.Eval(e.Row.DataItem, "userid").ToString();
                hyper.NavigateUrl = "../LabSync/NewUser.aspx?userid=" + userid;
                hyper.NavigateUrl = QueryStringModule.Encrypt(hyper.NavigateUrl);
                // hyper.Attributes.Add("onclick", "return openOrReuseTab(this.href);");
            }

            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                HyperLink hyper = (HyperLink)e.Row.Cells[7].Controls[0];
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

    protected void Page_Changed(object sender, RepeaterCommandEventArgs e)
    {
        try
        {
            int newPageIndex = Convert.ToInt32(e.CommandArgument) - 1;
            GridBranch.PageIndex = newPageIndex;
            GridBranch.DataBind();
        }
        catch
        {

        }
    }
}
