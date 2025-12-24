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
    Excel.Application exclApp;
    PackageBAL objPackageBAL = null;
    HelperUI objHelperUI = null;
    HelperBAL objHelper = null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    HelperBAL objHelperBAL = null;
    int CacheExp = 15;
    string optionstr = "";
    string decProvidercode = null;
    string decGrade = null;
    string decProvidername = null;
    #endregion

    #region EVENT FUNCTIONS

    protected void Page_Load(object sender, EventArgs e)
    {
        objPackageBAL = new PackageBAL();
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
                MessageLBL.Text = "";
                if (Request.QueryString["Providercode"] != null)
                {
                    decProvidercode = QueryStringModule.DecryptParam("Providercode", Request.QueryString["Providercode"]);
                }
                if (Request.QueryString["Grade"] != null)
                {
                    decGrade = QueryStringModule.DecryptParam("Grade", Request.QueryString["Grade"]);
                }
                if (Request.QueryString["Providername"] != null)
                {
                    decProvidername = QueryStringModule.DecryptParam("Providername", Request.QueryString["Providername"]);
                }
                if (!IsPostBack)
                {
                    string provider = decProvidercode.ToString();
                    string payercode = Session["entitycode"].ToString();
                    string grade = decGrade.ToString();
                    string userrole = Convert.ToString(Session["userrole"]);
                    if (userrole.Equals("Payer FinanceManager") || userrole.Equals("Hospital Power User"))
                    {
                        btnDOwnload.Visible = true;
                    }

                    if (grade.Contains("10%"))
                    {
                        grade = "A1 + 10%";
                    }
                    else if (grade.Contains("20%"))
                    {
                        grade = "A1 + 20%";
                    }
                    LblProviderName.Text = decProvidername.ToString();
                    string cachekey = payercode + provider + grade + "_PR";
                    //if (Cache[cachekey] == null)
                    //{
                    objPackageBAL.FillProviderPackageRates(payercode, provider, grade);
                    //}

                    DataTable prData = (DataTable)Cache[cachekey];
                    ViewState["prData"] = prData;
                    if (prData.Rows.Count > 0)
                    {
                        GridViewUploadPaymentFileListing.DataSource = prData;
                        GridViewUploadPaymentFileListing.DataBind();
                    }
                    else
                    {
                        MessageLBL.Text = "Package Rate is Not Available !";
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team.";
        }
    }

    protected void GridViewUploadPaymentFileListing_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        objPackageBAL = new PackageBAL();
        try
        {
            string provider = decProvidercode.ToString();
            string payercode = Session["entitycode"].ToString();
            string grade = decGrade.ToString();
            if (grade.Contains("10%"))
            {
                grade = "A1 + 10%";
            }
            else if (grade.Contains("20%"))
            {
                grade = "A1 + 20%";
            }

            string cachekey = string.Empty;
            string searchClick = "N";
            if (ViewState["SearchClicked"] != null)
            {
                searchClick = ViewState["SearchClicked"].ToString().Trim();
            }
            if (Textsearch.Text.Trim().Length > 0 && searchClick.Equals("Y"))
            {
                cachekey = Session.SessionID + "_PRSearch";
            }
            else
            {
                cachekey = payercode + provider + grade + "_PR";
            }

            if (Cache[cachekey] == null)
            {
                objPackageBAL.FillProviderPackageRates(payercode, provider, grade);
            }
            GridViewUploadPaymentFileListing.DataSource = (System.Data.DataTable)Cache[cachekey];
            GridViewUploadPaymentFileListing.PageIndex = e.NewPageIndex;
            GridViewUploadPaymentFileListing.DataBind();
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team.";
        }
    }

    protected void BtnSearch_Click(object sender, EventArgs e)
    {
        objPackageBAL = new PackageBAL();
        objHelperBAL = new HelperBAL();
        MessageLBL.Text = "";
        string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
        try
        {
            if (Textsearch.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(Textsearch.Text.Trim()))
            {
                MessageLBL.Text = specialCharError + " in Search.";
                return;
            }
            string provider = decProvidercode.ToString();
            string payercode = Session["entitycode"].ToString();
            string grade = decGrade.ToString();
            if (grade.Contains("10%"))
            {
                grade = "A1 + 10%";
            }
            else if (grade.Contains("20%"))
            {
                grade = "A1 + 20%";
            }
            ViewState["SearchClicked"] = "Y";
            LblProviderName.Text = decProvidername.ToString();
            string cachekey = payercode + provider + grade + "_PR";
            if (Cache[cachekey] == null)
            {
                objPackageBAL.FillProviderPackageRates(payercode, provider, grade);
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
                    MessageLBL.Text = "No Data Found.";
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
            MessageLBL.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team.";
        }
    }

    protected void btnDOwnload_Click(object sender, EventArgs e)
    {
        DataTable dt = new DataTable();
        DataTable oDt = new DataTable();
        objHelper = new HelperBAL();
        try
        {
            dt = (DataTable)ViewState["prData"];
            oDt = dt.Copy();


            oDt.Columns["PKG_CATEGORY"].ColumnName = "Category";
            oDt.Columns["procedure_description"].ColumnName = "Name Of Investigation / Treatment Procedure";
            oDt.Columns["PROVIDER_GRADE"].ColumnName = "Package Grade";
            oDt.Columns["GRADE_RATES"].ColumnName = "Package Rate";

            oDt.Columns.Remove("procedurecode");

            string strBody = objHelper.DataTable2ExcelString(oDt);
            Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            Response.AppendHeader("Content-disposition", "attachment; filename=ExpandedMISReport.xls");
            Response.Write(strBody);
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team.";
        }
    }
    
    #endregion

    #region PRIVATE METHODS
    
    #endregion
}