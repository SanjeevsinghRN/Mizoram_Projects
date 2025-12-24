using System;
using System.Configuration;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class HospDCAffiliate : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    HospDCAffiliateBAL ObjHospAffBAL = new HospDCAffiliateBAL();
    double cacheExp = 5;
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
                LblMsg.Text = "";

                if (!IsPostBack)
                {
                     FillHospDcAffGrid();

                    string userRole = Session["userRole"].ToString();
                    if (!(userRole.Contains("Power") || userRole.Contains("Super")))
                    {
                        GVDCAff.Columns[2].Visible = false;
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            LblMsg.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            LblMsg.Text = ex.ToString() + "There seems to be an Exception.";
        }
    }

    protected void GVDCAff_OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Object ob = DataBinder.Eval(e.Row.DataItem, "ENABLED");
                LinkButton link1 = (LinkButton)e.Row.Cells[2].Controls[0];

                if (Convert.ToString(ob).Equals("Y"))
                {
                    link1.Text = "Disable";
                }
                else
                {
                    link1.Text = "Enable";
                }
            }
        }
        catch (HttpException ex)
        {
            LblMsg.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            LblMsg.Text = ex.ToString() + "There seems to be an Exception.";
        }

    }

    protected void GVDCAff_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        string dbope = Convert.ToString(GVDCAff.SelectedDataKey.Values[1]);
        string ENTITYCODE = GVDCAff.SelectedRow.Cells[1].Text.Trim();
        string entityName = GVDCAff.SelectedRow.Cells[0].Text.Trim();
        string ENABLED = Convert.ToString(GVDCAff.SelectedDataKey.Values[0]);
        bool emailSend = false;
        char status = 'Y';
        try
        {
            if (ENABLED.Equals("Y"))
            {
                status = 'N';
            }
            ObjHospAffBAL.EnableDisableAff(dbope,status, ENTITYCODE);
            Textsearch.Text = "";
            string cacheKey = "HospDCAff_" + ENTITYCODE;
            Cache.Remove(cacheKey);
            FillHospDcAffGrid();

            if (status.Equals('N'))
            {
                LblMsg.Text = "Hospital " + entityName + " has been Unaffiliated with Diagnostic Center.";
            }
            else
            {
                LblMsg.Text = "Hospital " + entityName + " has been Affiliated with Diagnostic Center.";
            }
        }
        catch (HttpException ex)
        {
            LblMsg.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            LblMsg.Text = ex.ToString() + "There seems to be an Exception.";
        }
    }

    protected void Btnsearch_Click(object sender, EventArgs e)
    {
        try
        {
            HelperBAL objHelperBAL = new HelperBAL();
            string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
            string serachkey = Textsearch.Text.Trim();

            if (serachkey.Length < 3)
            {
                LblMsg.Text = "Please Enter Search input of atleast 3 Character.";
                return;
            }
            if (serachkey.Length > 0)
            {
                if (!objHelperBAL.checkSpecialChar(serachkey))
                {
                    LblMsg.Text = specialCharError + " in Validation Remarks.";
                    return;
                }
            }

            FillHospDcAffGrid();
        }
        catch (HttpException ex)
        {
            LblMsg.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            LblMsg.Text = ex.ToString() + "There seems to be an Exception.";
        }
    }

    protected void GVDCAff_OnPageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string cacheKey = "HospDCAffiliate_" + Session.SessionID;
            if (Cache[cacheKey] == null)
            {
                FillHospDcAffGrid();
            }
            DataTable dt = (DataTable)Cache[cacheKey];
            GVDCAff.DataSource = dt;
            GVDCAff.PageIndex = e.NewPageIndex;
            GVDCAff.DataBind();
        }
        catch (HttpException ex)
        {
            LblMsg.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            LblMsg.Text = ex.ToString() + "There seems to be an Exception.";
        }
    }
    #endregion

    #region PRIVATE METHODS
    private void FillHospDcAffGrid()
    {
        DataTable dt = new DataTable();
        string serachkey = Textsearch.Text.Trim().ToUpper();
        if (serachkey.Contains("'"))
        {
            serachkey = serachkey.Replace("'", "''");
        }
        try
        {
            dt = ObjHospAffBAL.FillHospDcAffGrid(serachkey);
            GVDCAff.DataSource = dt;
            GVDCAff.DataBind();

            string cacheKey = "HospDCAffiliate_" + Session.SessionID;
            HttpRuntime.Cache.Insert(cacheKey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(cacheExp));

            if (dt.Rows.Count < 1)
            {
                LblMsg.Text = "There Is No Item To Show.";
            }
        }
        catch (Exception ex)
        {
            LblMsg.Text = ex.ToString() + " There seems to be an exception. Please Inform the IT Team.";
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

}
