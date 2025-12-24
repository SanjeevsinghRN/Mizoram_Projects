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
using System.Data.OleDb;
using System.Globalization;

public partial class LabSync_CourierDetails : System.Web.UI.Page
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
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "CourierDetails";
                GridApplicant.DataSourceID = "ObjectDataSource1";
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
            string cachekey = "CourierDetails_" + Session.SessionID;
            if (Cache[cachekey] == null)
            {
                FilluserGridView();
            }
            DataTable dt = (DataTable)Cache[cachekey];
            GridApplicant.PageIndex = e.NewPageIndex;
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString()+"There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString()+"Request cannot be submitted. Please check the data and try again !!";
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
            Lblmsg.Text = ex.ToString()+"Request cannot be submitted. Please check the data and try again !!";
        }
    }
    #endregion

    #region PRIVATE METHODS
    private void FilluserGridView()
    {
        CourierSaveUpdateBAL CourierBal = new CourierSaveUpdateBAL();
        courier_sentitems couriersent = new courier_sentitems();
        courier_stausmanage courierstatus = new courier_stausmanage();
        string searchkey = Textsearch.Text.Trim().ToLower();
        couriersent.ENTITYCODE = Convert.ToString(Session["entitycode"]);
        DataTable dt = null;
        string courierid = "";
        couriersent.COURIERID = Request.QueryString["courierid"];
        dt = new DataTable();
        try
        {
            dt = CourierBal.FillUserGridViewBAL(couriersent, searchkey);
            string cachekey = "CourierDetails_" + Session.SessionID;
            Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(cacheExp));
            if (dt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no Item to Show !!";
            }
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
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




