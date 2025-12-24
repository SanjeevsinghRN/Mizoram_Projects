using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.OleDb;

public partial class LabSync_CourierManage : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    double cachexp = 5;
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
                ObjectDataSource1.TypeName = "CourierManage";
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
                    string userrole = Convert.ToString(Session["userrole"]);
                    if (!(userrole.Contains("Admin") || userrole.Contains("Manager") || userrole.Contains("Power") || userrole.Contains("Super")))
                    {
                        a_NewCourierCompany.Visible = false;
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

    protected void Btnsearch_Click1(object sender, EventArgs e)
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

    protected void GridApplicant_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string cachekey = "CourierInbox_" + Session.SessionID;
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
            Lblmsg.Text = ex.ToString()+"There seems to be an Exception. Please inform the IT Team!!";
        }
    }

    protected void GridApplicant_OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HyperLink link = (HyperLink)e.Row.Cells[8].Controls[0];
            HyperLink linkin = (HyperLink)e.Row.Cells[9].Controls[0];
            if (link.Text.Equals("0"))
            {
                link.Enabled = false;
            }
            if (linkin.Text.Equals("0"))
            {
                linkin.Enabled = false;
            }
        }
    }
   
    #endregion

    #region PRIVATE METHORDS

    private void FilluserGridView()
    {
        string searchkey = Textsearch.Text.Trim().ToLower();
        string entitycode = Convert.ToString(Session["entitycode"]);
        OleDbCommand cmd = null;
        DataTable dt = null;
        try
        {
            CourierCompanyBAL CompanyBal = new CourierCompanyBAL();
            courier_company courier = new courier_company();
            courier.ENTITYCODE = entitycode;
            dt = new DataTable();
            dt = CompanyBal.FillCompanyDetailBAL(courier, searchkey);
            string cachekey = "CourierInbox_" + Session.SessionID;
            Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(cachexp));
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
