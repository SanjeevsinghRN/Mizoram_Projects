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

public partial class Payer_ZoneGroupUserAff : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    ZoneGroupBAL objZoneGroupBAL = null;
    private const string ASCENDING = " ASC";
    private const string DESCENDING = " DESC";
    UserBAL objuser = new UserBAL();
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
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
            else if (!objuser.isPageExits(Session["entitytype"].ToString(), Session["userrole"].ToString(), System.IO.Path.GetFileName(Request.Path)))
            {
                Response.Redirect(logoutUrl);
            }
            else
            {
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "UserZoneGroupAffDt";
                GridAff.DataSourceID = "ObjectDataSource1";

                HidPayerCode.Value = Session["entitycode"].ToString();
                TxtUserID.Attributes.Add("onfocus", "javascript:SetContextKey('onload');");
                TxtUserID.Attributes.Add("onkeypress", "javascript:ValidateUserIDAval();");
                // TxtUserID.Attributes.Add("onBlur", "javascript:ValidateUserID();");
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
                        LoadZoneGroupUserid();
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
        string updatedby = Convert.ToString(Session["userid"]);
        try
        {
            string username = TxtUserID.Text.Trim();
            string Userid = HidUserid.Value.Trim();
            string ZoneGroupid = HidZoneGroupid.Value.Trim();
            string specialCharError = "";
            HelperBAL objHelperBAL = new HelperBAL();
            specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
            if (TxtUserID.Text.Trim().Length < 3)
            {
                Lblmsg.Text = "Please Enter Valid User Id.";
                return;
            }
            else if (TxtUserID.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtUserID.Text.Trim()))
            {
                Lblmsg.Text = specialCharError + " in User Id.";
                return;
            }
            else if (TxtZoneGroup.Text.Trim().Length < 3)
            {
                Lblmsg.Text = "Please Enter Valid Zone Group.";
                return;
            }
            else if (TxtZoneGroup.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(TxtZoneGroup.Text.Trim()))
            {
                Lblmsg.Text = specialCharError + " in Zone Group.";
                return;
            }

            if (username.Length >= 2)
            {
                bool isValid = CheckData(ZoneGroupid, Userid, entitycode);
                if (!isValid)
                {
                    Lblmsg.Text = "User and ZoneGroup Has Already been Affiliated.";
                }
                else
                {
                    objZoneGroupBAL.SaveZoneGroupUserid(Userid, entitycode, updatedby, ZoneGroupid);

                    string Cachekey = entitycode + "_ZoneGroupUseridAff";
                    //if (Cache[Cachekey] != null)
                    //{
                    Cache.Remove(Cachekey);
                    // }
                    Lblmsg.Text = "User " + TxtUserID.Text + " and ZoneGroup " + TxtZoneGroup.Text + " has been " + "Affiliated.";

                    LoadZoneGroupUserid();

                }
            }
            int userzonegroupcount = objuser.GetUserZoneGroupCount(entitycode, updatedby);
            Session["UserZoneGroupCount"] = Convert.ToString(userzonegroupcount);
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
                LinkButton btn = (LinkButton)e.Row.Cells[5].Controls[0];
                string UserName = e.Row.Cells[0].Text.Trim();
                string zonename = e.Row.Cells[1].Text.Trim();
                btn.Attributes.Add("onclick", "javascript:return confirm('Are you sure to delete the UserName " + UserName + " and Zone Group " + zonename + " Affiliation?');");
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
        string user = Convert.ToString(Session["userid"]);
        string entitycode = Convert.ToString(Session["entitycode"]);
        objZoneGroupBAL = new ZoneGroupBAL();
        DataTable Gdt = new DataTable();
        try
        {
            string userid = GridAff.SelectedDataKey.Values[0].ToString();
            string ZoneGroupid = GridAff.SelectedDataKey.Values[1].ToString();
            objZoneGroupBAL.DeleteZoneGroupUserid(ZoneGroupid, userid);
            string Cachekey = entitycode + "_ZoneGroupUseridAff";
            Cache.Remove(Cachekey);
            //if (Cache[Cachekey] != null)
            //{
            //    Cache.Remove(Cachekey);
            //}
            LoadZoneGroupUserid();

            int userzonegroupcount = objuser.GetUserZoneGroupCount(entitycode, user);
            Session["UserZoneGroupCount"] = Convert.ToString(userzonegroupcount);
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

    protected void GridAff_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            string Cachekey = entitycode + "_ZoneGroupZoneMaster";
            if (Cache[Cachekey] == null)
            {
                LoadZoneGroupUserid();
            }
            DataTable dt = (DataTable)Cache[Cachekey];
            GridAff.PageIndex = e.NewPageIndex;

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
    private void LoadZoneGroupUserid()
    {
        objZoneGroupBAL = new ZoneGroupBAL();
        DataTable dt = null;
        try
        {
            string entityCode = Convert.ToString(Session["entitycode"]);
            string Cachekey = entityCode + "_ZoneGroupUseridAff";
            if (Cache[Cachekey] == null)
            {
                dt = objZoneGroupBAL.LoadZoneGroupUseridGrid(entityCode);
                Cache.Insert(Cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
            }
            dt = (DataTable)Cache[Cachekey];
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
        objZoneGroupBAL = new ZoneGroupBAL();
        DataTable dt = null; ;
        DataView dv = null; ;
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            string Cachekey = entitycode + "ZoneGroupUseridAff";
            if (Cache[Cachekey] == null)
            {
                objZoneGroupBAL.LoadZoneGroupUserid(entitycode);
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

    private bool CheckData(string Zonegroupid, string userid, string entitycode)
    {
        objZoneGroupBAL = new ZoneGroupBAL();
        bool isValid = false;
        isValid = objZoneGroupBAL.ChkZoneGroupUseridExists(Zonegroupid, userid, entitycode);
        return isValid;
    }


    #endregion

}
