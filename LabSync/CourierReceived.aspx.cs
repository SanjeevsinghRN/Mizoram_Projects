using System;
using System.Data;
using System.Web;
using System.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.OleDb;
using System.Globalization;


public partial class LabSync_CourierReceived : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    double cacheExp = 5;
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["userid"] == null)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('../hConnect/LoginPPN.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
            }
            else
            {
                Lblmsg.Text = "";
                if (!IsPostBack)
                {
                    if (Session["msg"] != null)
                    {
                        if (Convert.ToString(Session["msg"]).Length > 3)
                        {
                            Lblmsg.Text = Convert.ToString(Session["msg"]);
                        }
                        Session["msg"] = "";
                    }
                    FilluserGridView();
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString()+"There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString()+"There seems to be an Exception. Please inform the IT Team!!";
        }
    }

    protected void GridApplicant_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string cachekey = "CourierReceived_" + Session.SessionID;
            if (Cache[cachekey] == null)
            {
                FilluserGridView();
            }
            DataTable dt = (DataTable)Cache[cachekey];
            GridApplicant.PageIndex = e.NewPageIndex;
            GridApplicant.DataSource = dt;
            GridApplicant.DataBind();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString()+"There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString()+"There seems to be an Exception. Please inform the IT Team!!";
        }
    }

    protected void GridApplicant_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        //DataRow datarow = (DataRow)e.Row.DataItem;
        //Label lblsenddate = (Label)e.Row.FindControl("lblsenddate");
        //lblsenddate.Text = datarow["SENDDATE"].ToString("dd/mm/yyyy");
    }

    protected void GridApplicant_Sorting(object sender, GridViewSortEventArgs e)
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
            Lblmsg.Text = ex.ToString()+"There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString()+"There seems to be an Exception. Please inform the IT Team!!";
        }
    }

    protected void Btnsearch_Click(object sender, EventArgs e)
    {
        try
        {
            string serachkey = Textsearch.Text.Trim();
            if (serachkey.Length > 2)
            {
                FilluserGridView();
            }
            else
            {
                Lblmsg.Text = "Please Enter Search Input Of Atleast 3 Character !!";
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString()+"There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString()+"There seems to be an Exception. Please inform the IT Team!!";
        }
    }
    #endregion

    #region PRIVATE METHORD
    private const string ASCENDING = " ASC";
    private const string DESCENDING = " DESC";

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
        string cachekey = "CourierReceived_" + Session.SessionID;
        if (Cache[cachekey] == null)
        {
            FilluserGridView();
        }

        DataTable dt = (DataTable)Cache[cachekey];
        DataView dv = new DataView(dt);
        dv.Sort = sortExpression + direction;
        GridApplicant.DataSource = dv;
        GridApplicant.DataBind();

    }

    private void FilluserGridView()
    {
        CourierSaveUpdateBAL CourierBal = new CourierSaveUpdateBAL();
        CourierReceive courier = new CourierReceive();
        string searchkey = Textsearch.Text.Trim().ToLower();

        courier.ENTITYCODE = Convert.ToString(Session["entitycode"]);
        DataTable dt = null;
        string courierid = "";
        courier.COURIERID = Request.QueryString["courierid"];
        dt = new DataTable();
        try
        {
            dt = CourierBal.FillReceiveuserGridViewBAL(courier, searchkey);
            GridApplicant.DataSource = dt;
            GridApplicant.DataBind();
            string cachekey = "CourierReceived_" + Session.SessionID;
            Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(cacheExp));
            if (dt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no Item to Show !!";
            }
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString()+"There Seems to be an Exception ... Please Inform the IT Team !!";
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
