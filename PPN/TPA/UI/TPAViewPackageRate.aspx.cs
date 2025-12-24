using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Windows.Forms;
using System.Configuration;

public partial class PPN_TPA_UI_TPAEFT : System.Web.UI.Page
{
    #region PRIVATE VARIABLES
    int CacheExp = 15;
    string optionstr = "";
    PackageBAL objPackageBAL = null;
    #endregion

    #region Event Methods
    protected void Page_Load(object sender, EventArgs e)
    {
        objPackageBAL = new PackageBAL();
        try
        {
            if (Session["userid"] == null)
            {
                Response.Redirect("~/hConnect/LoginPPN.aspx");
            }
            if (!IsPostBack)
            {
                Page.Form.DefaultButton = this.BtnSearch.UniqueID;
                string provider = Request.QueryString["Providercode"].ToString();
                string payercode = Session["entitycode"].ToString();
                string payerName = Request.QueryString["Providername"].ToString();

                LblPayerName.Text = payerName;
                //ShowPackageRate(payercode, provider);
                string cachekey = payercode + provider + "_PR";
                //if (Cache[cachekey] == null)
                //{
                    objPackageBAL.CreatePackageRateCache(payercode, provider);
               //}
                DataTable prData = (DataTable)Cache[cachekey];
                if (prData.Rows.Count > 0)
                {
                    GridViewUploadPaymentFileListing.DataSource = (DataTable)Cache[cachekey];
                    GridViewUploadPaymentFileListing.DataBind();
                }
                else
                {
                    MessageLBL.Text = "Package Rate is Not Available !";
                }
                Cache.Insert(optionstr, "default", null, DateTime.Now.AddMinutes(3), TimeSpan.Zero);
            }
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
        }
    }
       
    protected void GridViewUploadPaymentFileListing_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (!IsCallback)
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {

                    Object Rate_general = DataBinder.Eval(e.Row.DataItem, "Rate_GeneralWard");
                    string rate_generalward = Rate_general.ToString().Trim();
                    if (rate_generalward.Length < 1)
                    {
                        e.Row.CssClass = "gridheader";
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
        }
    }

    protected void GridViewUploadPaymentFileListing_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        objPackageBAL = new PackageBAL();
        try
        {
            string payercode = Session["entitycode"].ToString();
            string provider = Request.QueryString["Providercode"].ToString();
            string cachekey = "";
            //string optionstr = Session.SessionID + "_option";

            if (Convert.ToString(Cache[optionstr]).Trim().Equals("search"))
            {
                cachekey = Session.SessionID + "_PRSearch";
            }
            else
            {
                cachekey = payercode + provider + "_PR";
            }
            if (Cache[cachekey] == null)
            {
                objPackageBAL.CreatePackageRateCache(payercode, provider);
            }
            GridViewUploadPaymentFileListing.DataSource = (DataTable)Cache[cachekey];
            GridViewUploadPaymentFileListing.PageIndex = e.NewPageIndex;
            GridViewUploadPaymentFileListing.DataBind();
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
        }
    }

    protected void BtnSearch_Click(object sender, EventArgs e)
    {
        objPackageBAL = new PackageBAL();
        try
        {
            string provider = Request.QueryString["Providercode"].ToString();
            string payercode = Session["entitycode"].ToString();

            string cachekey = payercode + provider + "_PR";
            if (Cache[cachekey] == null)
            {
                objPackageBAL.CreatePackageRateCache(payercode, provider);
            }
            DataTable dt = (DataTable)Cache[cachekey];
            string searchString = Textsearch.Text.Trim();
            if (searchString.Contains("'"))
            {
                searchString = searchString.Replace("'", "''");
            }
            string strSearchkey = "procedure_description like '%" + searchString + "%'";

            if (searchString.Length > 0)
            {
                DataTable newdt = new DataTable();
                newdt = dt.Clone();
                DataRow[] dr = dt.Select(strSearchkey);
                foreach (DataRow row in dr)
                {
                    newdt.ImportRow(row);
                }
                Cache.Insert(optionstr, "search", null, DateTime.Now.AddMinutes(3), TimeSpan.Zero);
                cachekey = Session.SessionID + "_PRSearch";
                Cache.Insert(cachekey, newdt, null, DateTime.Now.AddMinutes(3), TimeSpan.Zero);
                GridViewUploadPaymentFileListing.DataSource = newdt;
                GridViewUploadPaymentFileListing.DataBind();
                if (newdt.Rows.Count < 1)
                {
                    MessageLBL.Text = "No Data Found !!";
                }
            }
            else
            {
                Cache.Insert(optionstr, "default", null, DateTime.Now.AddMinutes(3), TimeSpan.Zero);
                GridViewUploadPaymentFileListing.DataSource = dt;
                GridViewUploadPaymentFileListing.DataBind();
            }
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
        }
    }
    #endregion
}