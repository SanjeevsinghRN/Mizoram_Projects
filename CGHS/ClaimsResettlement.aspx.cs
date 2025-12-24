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
using System.Threading;

public partial class CGHS_ClaimsResettlement : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    ClaimsBAL objClaimsBAL = null;
    HelperBAL objHelperBAL = null;
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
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
            try
            {
                if (!IsPostBack)
                {
                    //btnSearch.Attributes.Add("onclick", "javascript:return FinalValidation();");
                    lblMsg.Text = "";
                    ViewState["BtnType"] = "";
                    ViewState["Exceldt"] = "";
                }
            }
            catch (ThreadAbortException ex)
            {
            }
            catch (HttpException ex)
            {
                lblMsg.Text = Err_Text;
                appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT.");
            }
            catch (Exception ex)
            {
                lblMsg.Text = Err_Text;
                appErr.Err_Log_Write("Page_Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT.");
            }
        }
    }

    protected void gdvClaimResettlement_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                HyperLink Hlink0 = (HyperLink)e.Row.Cells[0].Controls[0];

                string refno = HttpUtility.UrlEncode(QueryStringModule.EncryptParam("refno", Hlink0.Text));
                Hlink0.NavigateUrl = "javascript:diaplayClaimResettlement('" + refno + "')";
            }

        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMsg.Text = Err_Text;
            appErr.Err_Log_Write("gdvClaimResettlement_RowDataBound ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT.");
        }
        catch (Exception ex)
        {
            lblMsg.Text = Err_Text;
            appErr.Err_Log_Write("gdvClaimResettlement_RowDataBound ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT.");
        }
    }

    protected void btnUnSubmitted_Click(object sender, EventArgs e)
    {
        try
        {
            ViewState["BtnType"] = "UnSubmitted";
            FillResettlementInfo();
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMsg.Text = Err_Text;
            appErr.Err_Log_Write("btnUnSubmitted_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT.");
        }
        catch (Exception ex)
        {
            lblMsg.Text = Err_Text;
            appErr.Err_Log_Write("btnUnSubmitted_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT.");
        }
    }

    protected void btnUnProcessed_Click(object sender, EventArgs e)
    {
        try
        {
            ViewState["BtnType"] = "UnProcessed";
            FillResettlementInfo();
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMsg.Text = Err_Text;
            appErr.Err_Log_Write("btnUnProcessed_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT.");
        }
        catch (Exception ex)
        {
            lblMsg.Text = Err_Text;
            appErr.Err_Log_Write("btnUnProcessed_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT.");
        }
    }

    protected void btnProcessed_Click(object sender, EventArgs e)
    {
        try
        {
            ViewState["BtnType"] = "Processed";
            FillResettlementInfo();
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMsg.Text = Err_Text;
            appErr.Err_Log_Write("btnProcessed_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT.");
        }
        catch (Exception ex)
        {
            lblMsg.Text = Err_Text;
            appErr.Err_Log_Write("btnProcessed_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT.");
        }
    }

    private bool FinalValidation_Search()
    {
        objHelperBAL = new HelperBAL();
        string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
        string entitycode = Convert.ToString(Session["entitycode"]);
        string hospcode = TxtHospCode1.Value;
        string searchText = txtSearch.Text.Trim();
        string fromDate = txtFromDate.Value.Trim();
        string toDate = txtToDate.Value.Trim();

        lblMsg.Text = "";
        if (!((hospcode.Length > 2) || (searchText.Length > 2) || (fromDate.Length == 10 && toDate.Length == 10)))
        {
            lblMsg.Text = "Please enter search input with minimum 3 characters or Select From Date and To Date.";
            return false;
        }
        
        if (searchText.Length > 0 && !objHelperBAL.checkSpecialChar(searchText))
        {
            lblMsg.Text = specialCharError + " in Search Text.";
            return false;
        }

        return true;
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        try
        {
            if (FinalValidation_Search())
            {
                ViewState["BtnType"] = "Search";
                FillResettlementInfo();
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMsg.Text = Err_Text;
            appErr.Err_Log_Write("btnSearch_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT.");
        }
        catch (Exception ex)
        {
            lblMsg.Text = Err_Text;
            appErr.Err_Log_Write("btnSearch_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT.");
        }

    }

    protected void btnDownloadExcel_Click(object sender, EventArgs e)
    {
        try
        {
            DataTable soDt = null;
            DataTable oDt = null;
            objHelperBAL = new HelperBAL();
            soDt = (DataTable)ViewState["Exceldt"];
            oDt = soDt.Copy();
            oDt.Columns["REFNO"].ColumnName = "Ref No";
            oDt.Columns["PR_NAME"].ColumnName = "Patient Name";
            oDt.Columns["HOSPNAME"].ColumnName = "Hospital";
            oDt.Columns["CARDNO"].ColumnName = "Card No";
            oDt.Columns["APPAMOUNT"].ColumnName = "Preauth Approved Amt.";
            oDt.Columns["BILLTOT"].ColumnName = "Claim Bill Amt.";
            oDt.Columns["CH_APPAMT"].ColumnName = "Claim Approved Amt.";
            oDt.Columns["BALAMOUNT"].ColumnName = "Balance Amt.";
            oDt.Columns["RESETTLEMENT_AMT"].ColumnName = "Resettlement Amt.";
            oDt.Columns["PAYMENTSTATUS"].ColumnName = "Payment Status";
            oDt.Columns["RESETTLEMENTREMARKS"].ColumnName = "Resettlement Remarks";
            string strBody = objHelperBAL.DataTable2ExcelString(oDt);
            Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            Response.AppendHeader("Content-disposition", "attachment; filename=ClaimsResettlementReport.xls");
            Response.Write(strBody);
            //Response.End();
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMsg.Text = Err_Text;
            appErr.Err_Log_Write("btnDownloadExcel_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT.");
        }
        catch (Exception ex)
        {
            lblMsg.Text = Err_Text;
            appErr.Err_Log_Write("btnDownloadExcel_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT.");
        }
    }
    #endregion

    #region PRIVATE METHODS
    private void FillResettlementInfo()
    {
        lblMsg.Text = "";
        objClaimsBAL = new ClaimsBAL();
        DataTable dt = null;
        string BtnType = Convert.ToString(ViewState["BtnType"]);
        string entitycode = Convert.ToString(Session["entitycode"]);
        string hospcode = TxtHospCode1.Value;
        string dateQuery = "";
        string calender1 = txtFromDate.Value.Trim();
        string calender2 = txtToDate.Value.Trim();
        if ((calender1.Length == 10) && (calender2.Length == 10) && (calender1.Contains("/")) && (calender2.Contains("/")))
        {
            string[] fdateArr = calender1.Split('/');
            string[] tdareArr = calender2.Split('/');
            string fromdate = fdateArr[0].ToString() + "/" + fdateArr[1].ToString() + "/" + fdateArr[2].ToString();
            string tilldate = tdareArr[0].ToString() + "/" + tdareArr[1].ToString() + "/" + tdareArr[2].ToString();
            if (BtnType.Equals("Search") || BtnType.Equals("UnSubmitted"))
            {
                dateQuery = @" AND CAST(CLAIMPROTIME AS DATETIME) BETWEEN CONVERT(DATE,?,103) AND dateadd(day,1,CONVERT(DATE,?,103)) ";
            }
            else if (BtnType.Equals("UnProcessed"))
            {
                dateQuery = @" and CAST(CREATEDON AS DATETIME) between CONVERT(DATE,?,103) and dateadd(day,1,CONVERT(DATE,?,103)) ";
            }
            else if (BtnType.Equals("Processed"))
            {
                dateQuery = @" and CAST(CONFIRMTIME AS DATETIME) between CONVERT(DATE,?,103) and dateadd(day,1,CONVERT(DATE,?,103)) ";
            }
        }
        string refno = txtSearch.Text.Trim().ToString();
        string fromDate = txtFromDate.Value;
        string toDate = txtToDate.Value;
        if (BtnType.Equals("Search"))
        {

            dt = objClaimsBAL.FillResettlementSearchInbox(refno, hospcode, entitycode, fromDate, toDate, dateQuery);
        }
        else
        {
            dt = objClaimsBAL.FillResettlementInfo(BtnType, "", entitycode, hospcode, fromDate, toDate, dateQuery);
        }
        if (dt.Rows.Count > 0)
        {
            gdvClaimResettlement.DataSource = dt;
            gdvClaimResettlement.DataBind();
            ViewState["Exceldt"] = dt;
        }
        else
        {
            gdvClaimResettlement.DataSource = "";
            gdvClaimResettlement.DataBind();
        }
    }
    #endregion

}
