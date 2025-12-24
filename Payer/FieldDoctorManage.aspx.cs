using System;
using System.Configuration;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Payer_FieldDoctorManage : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    double CacheExp = 5;
    CampDoctorBAL objCampDoctorBAL = null;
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
                Lblmsg.Text = "";
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "PayerFieldDocIbx";
                GridApplicant.DataSourceID = "ObjectDataSource1";
                string userrole = Convert.ToString(Session["userrole"]);
                if (!IsPostBack)
                {
                    if (Session["msg"] != null)
                    {
                        if (Convert.ToString(Session["msg"]).Length > 3)
                        {
                            Lblmsg.Text = Convert.ToString(Session["msg"]);
                            Session["msg"] = "";
                            string cachekey1 = "FieldDocIbx_" + Session.SessionID;
                            if (Cache[cachekey1] != null)
                            {
                                Cache.Remove(cachekey1);
                            }
                        }
                    }
                  if (userrole.Contains("CampViewer"))
                    {
                        a_newbranch.Visible = false;
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be a Network Problem.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
    }

    protected void Btnsearch_Click(object sender, EventArgs e)
    {
        try
        {
            string searchstr = Textsearch.Text.Trim();
            if (searchstr.Length > 2)
            {
                FielddoctorDetails();
            }
            else
            {
                Lblmsg.Text = "Please Enter Atleast 3 Characters to Start Search.";
            }

        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be a Network Problem.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }

    }

    protected void GridApplicant_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string cachekey = "FieldDocIbx_" + Session.SessionID;
            if (Cache[cachekey] == null)
            {
                FielddoctorDetails();
            }
            GridApplicant.PageIndex = e.NewPageIndex;
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be a Network Problem.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }

    }
    #endregion

    #region PRIVATE METHODS
    private void FielddoctorDetails()
    {
        objCampDoctorBAL = new CampDoctorBAL();
        DataTable dt = null;
       try
        {
            string searchstr = Textsearch.Text.Trim().ToUpper();
            string entitycode = Convert.ToString(Session["entitycode"]);
            dt = new DataTable();
            dt = objCampDoctorBAL.SearchDetails(entitycode, searchstr);
            string cachekey = "FieldDocIbx_" + Session.SessionID;
            Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
            if (dt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no Item to Show.";
            }
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please Inform IT Team.";
        }
        finally
        {
            if (dt != null) { dt.Dispose(); }
            objCampDoctorBAL = null;
        }
    }

    protected void GridApplicant_RowDataBound(object sender, GridViewRowEventArgs e)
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
                Lblmsg.Text = ex.ToString() + "There seems to be a Network Problem.";
            }
            catch (Exception ex)
            {
                Lblmsg.Text = ex.ToString();
            }
        }
    }
    #endregion
}
