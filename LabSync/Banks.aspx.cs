using System;
using System.Data;
using System.Collections;
using System.Web;
using System.Web.UI.WebControls;
using System.Web.UI;
using System.Configuration;


public partial class LabSync_Banks : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    BanksBAL ObjBankBAL = new BanksBAL();
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    int cachexp = 5;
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
                Lblmsg.Text = "";
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "Powerbankinbox";
                GridEntity.DataSourceID = "ObjectDataSource1";

                if (!IsPostBack)
                {
                    if (Convert.ToString(Session["msg"]).Length > 3)
                    {
                        Lblmsg.Text = Session["msg"].ToString();
                        Session["msg"] = "";
                    }
                     Fillbankdetails();
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }

        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an Exception.";
        }
    }

    protected void Btnsearch_Click(object sender, EventArgs e)
    {
        try
        {
            string serachkey = Textsearch.Text.ToUpper().Trim();
            if (serachkey.Length > 2)
            {
                string specialCharError = "";
                HelperBAL objHelperBAL = new HelperBAL();
                specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
                if (serachkey.Length > 0 && !objHelperBAL.checkSpecialChar(serachkey))
                {
                    Lblmsg.Text = specialCharError + " in Search Input.";
                    return;
                }
                Fillbankdetails();
            }
            else
            {
                Lblmsg.Text = "Please Enter Search input of atleast 3 Character.";
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }

        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an Exception.";
        }
    }

    protected void GridEntity_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        DataTable dt = new DataTable();
        try
        {
            string cachkey = Session.SessionID + "_PowerbankIbx";
            if (Cache[cachkey] == null)
            {
                Fillbankdetails();
            }
            dt = (DataTable)Cache[cachkey];
            GridEntity.PageIndex = e.NewPageIndex;
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an Exception.";
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }
    #endregion

    #region PRIVATE METHODS
    private void Fillbankdetails()
    {
        string conquery = "";
        string query_main = "";
        DataTable globalDataTable = new DataTable();
        try
        {
            string serachkey = Textsearch.Text.Trim().ToUpper();
            if (serachkey.Contains("'"))
            {
                serachkey = serachkey.Replace("'", "''");
            }

            globalDataTable = ObjBankBAL.Fillbankdetails(serachkey);
            string cachkey = Session.SessionID + "_PowerbankIbx";//Super User Inbox
            Cache.Insert(cachkey, globalDataTable, null, DateTime.MaxValue, TimeSpan.FromMinutes(cachexp));
            if (globalDataTable.Rows.Count < 1)
            {
                Lblmsg.Text = "No Item to Show.";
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

    protected void GridEntity_RowDataBound(object sender, GridViewRowEventArgs e)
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
