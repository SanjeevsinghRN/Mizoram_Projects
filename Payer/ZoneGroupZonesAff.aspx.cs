using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


public partial class Payer_ZoneGroupZonesAff : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    ZoneGroupBAL objZoneGroupBAL =null;
    private const string ASCENDING = " ASC";
    private const string DESCENDING = " DESC";
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region EVENTS METHODS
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
                hdnEntityCode.Value = Session["entitycode"].ToString();
                TxtZone.Attributes.Add("onfocus", "javascript:SetContextKey('onload');");
                TxtZone.Attributes.Add("onkeypress", "javascript:ValidateZoneAval();");
               // TxtZone.Attributes.Add("onBlur", "javascript:ValidateZonename();");
                TxtZoneGroup.Attributes.Add("onfocus", "javascript:SetContextKey1('onload');");
                TxtZoneGroup.Attributes.Add("onkeypress", "javascript:ValidateZonegroupAval();");
               // TxtZoneGroup.Attributes.Add("onBlur", "javascript:ValidateZonegroupname();");
                Lblmsg.Text = "";
                if (!IsPostBack)
                {
                    string userrole = Session["userrole"].ToString().Trim();
                    string entitytype = Session["entitytype"].ToString();

                    if (userrole.Contains("Manager") || userrole.Contains("Admin") || userrole.Contains("Power"))
                    {
                        ZoneGroupZoneDetails();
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
            Lblmsg.Text = "There seems to be Network Problem.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
    }

    protected void BtnSave_Click(object sender, EventArgs e)
    {
        objZoneGroupBAL = new ZoneGroupBAL();        
        string entitycode = Convert.ToString(Session["entitycode"]);
        string userid = Convert.ToString(Session["userid"]);
        try
        {
            string Zone = TxtZone.Text.Trim().ToUpper();
            string ZoneGroupid = HidZoneGroupid.Value;

            string specialCharError = "";
            HelperBAL objHelperBAL = new HelperBAL();
            specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
            if (TxtZoneGroup.Text.Trim().Length < 3)
            {
                Lblmsg.Text = "Please Enter Valid Zone Group.";
                return;
            }
            else if (TxtZoneGroup.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtZoneGroup.Text.Trim()))
            {
                Lblmsg.Text = specialCharError + " in Zone Group.";
                return;
            }
            else if (TxtZone.Text.Trim().Length < 3)
            {
                Lblmsg.Text = "Please Enter Valid Zone.";
                return;
            }
            else if (TxtZone.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtZone.Text.Trim()))
            {
                Lblmsg.Text = specialCharError + " in Zone.";
                return;
            }

            if (Zone.Length >= 2)
            {
                bool isValid = CheckData(ZoneGroupid, Zone, entitycode);
                if (!isValid)
                {
                    Lblmsg.Text = "ZoneGroup And Zone Has Already been Affiliated.";
                }
                else
                {
                    objZoneGroupBAL.SaveZoneGroupZone(Zone, entitycode, userid, ZoneGroupid);

                    string Cachekey = entitycode + "ZoneGroupZoneMaster";
                   
                        Cache.Remove(Cachekey);
                  
                    Lblmsg.Text = "ZoneGroup " + TxtZoneGroup.Text + " and zone " + TxtZone.Text + " has been " + "Affiliated.";

                    ZoneGroupZoneDetails();
                }
            } 
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be network problem. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
        finally
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "Clear();", true);
        }
    }

    protected void GridAff_RowDataBound(object sender, GridViewRowEventArgs e)
    {     
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                LinkButton btn = (LinkButton)e.Row.Cells[4].Controls[0];
                string zonegroupname = e.Row.Cells[0].Text.Trim();
                string zonename = e.Row.Cells[1].Text.Trim();
                btn.Attributes.Add("onclick", "javascript:return confirm('Are you sure to delete the Zone Group Name " + zonegroupname+" and Zone "+ zonename + " Affiliation ?');");
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be network problem. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
    }

    protected void GridAff_SelectedIndexChanged(object sender, EventArgs e)
    {
        string entitycode = Convert.ToString(Session["entitycode"]);
        objZoneGroupBAL = new ZoneGroupBAL();
        DataTable Gdt = new DataTable();     
        try
        {
            string ZoneGroupid = GridAff.SelectedDataKey.Values[0].ToString();
            string Zone = GridAff.SelectedRow.Cells[1].Text;
            objZoneGroupBAL.DeleteZoneGroupZone(ZoneGroupid, Zone);
            string Cachekey = entitycode + "ZoneGroupZoneMaster";
            Cache.Remove(Cachekey);
            //if (Cache[Cachekey] != null)
            //{
            //    Cache.Remove(Cachekey);
            //}
            ZoneGroupZoneDetails();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be network problem. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
        finally
        {
            if (Gdt != null) { Gdt.Dispose(); }
        }
    }

    protected void GridAff_Sorting(object sender, GridViewSortEventArgs e)
    {
        try
        {
            string sortExpression = e.SortExpression;
            if (GridViewSortDirection == SortDirection.Ascending)
            {
                GridViewSortDirection = SortDirection.Descending;
                SortGridView(sortExpression, DESCENDING);
            }
            else
            {
                GridViewSortDirection = SortDirection.Ascending;
                SortGridView(sortExpression, ASCENDING);
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "\n There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "\n There seems to be an Exception. Please inform the IT Team.";
        }
    }

    protected void GridAff_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            string Cachekey = entitycode + "ZoneGroupZoneMaster";
            if (Cache[Cachekey] == null)
            {
                objZoneGroupBAL.LoadZoneGroupZone(entitycode);
            }

            if (Cache[Cachekey] != null)
            {
                DataTable dt = (DataTable)Cache[Cachekey];
                GridAff.PageIndex = e.NewPageIndex;
                GridAff.DataSource = dt;
                GridAff.DataBind();
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "\n There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "\n There seems to be an Exception. Please inform the IT Team.";
        }

    }

     #endregion

    #region PRIVATE METHODS
    private bool CheckData(string Zonegroupid, string Zonename, string entitycode)
    {
        objZoneGroupBAL = new ZoneGroupBAL();
        bool isValid = false;
        isValid = objZoneGroupBAL.ChkZoneGroupZoneExists(Zonegroupid, Zonename, entitycode);
        return isValid;
    }

    private void ZoneGroupZoneDetails()
    {
        objZoneGroupBAL = new ZoneGroupBAL();
        DataTable dt = null;
        try
        {
            string entityCode = Convert.ToString(Session["entitycode"]);
            string Cachekey = entityCode + "ZoneGroupZoneMaster";
            if (Cache[Cachekey] == null)
            {
                objZoneGroupBAL.LoadZoneGroupZone(entityCode);
            }
            dt = (DataTable)Cache[Cachekey];
            GridAff.DataSource = dt;
            GridAff.DataBind();
            if (dt.Rows.Count < 0)
            {
                Lblmsg.Text = "There is no Item to Show.";
            }
        }

        finally
        {
            if (dt != null) { dt.Dispose(); }
        }
    }

    private SortDirection GridViewSortDirection
    {
        get
        {
            if (ViewState["sortDirection"] == null)
                ViewState["sortDirection"] = SortDirection.Ascending;
            return (SortDirection)ViewState["sortDirection"];
        }
        set { ViewState["sortDirection"] = value; }
       
    }

    private void SortGridView(string sortExpression, string direction)
    {
        DataTable dt = null; ;
        DataView dv = null; ;
        try
        {          
            string entitycode = Convert.ToString(Session["entitycode"]);
            string Cachekey = entitycode + "ZoneGroupZoneMaster";
            if (Cache[Cachekey] == null)
            {
                objZoneGroupBAL.LoadZoneGroupZone(entitycode);
            }

            dt = (DataTable)Cache[Cachekey];
            dv = new DataView(dt);
            dv.Sort = sortExpression + direction;
            GridAff.DataSource = dv;
            GridAff.DataBind();
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            if (dv != null)
            {
                dv.Dispose();
            }
        } 
    }
    #endregion
}
