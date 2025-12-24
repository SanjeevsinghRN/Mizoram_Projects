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

public partial class OP_CGHS_OP_ClaimsResettlement : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    OPClaimsBAL objClaimsBAL = null;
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
                    getTPAZOne();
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
        string refno = txtRefNo.Value.Trim().ToString();
        string userName = txtname.Value.Trim().ToString();
        string urnNo = txtUrnNo.Value.Trim().ToString();
        string cardNo = txtCardNo.Value.Trim().ToString();
        string fromDate = txtFromDate.Value.Trim();
        string toDate = txtToDate.Value.Trim();

        lblMsg.Text = "";
        if (userName.Contains("'"))
        {
            userName = userName.Replace("'", "''");
        }

        if (!((userName.Length > 2) || (refno.Length > 2) || (urnNo.Length > 2) || (cardNo.Length > 2) || (DDLtpaZone.SelectedIndex > 0) || (hospcode.Length > 2)))
        {
            lblMsg.Text = "Please enter search input with minimum 3 characters or Select TPA Zone.";
            return false;
        }

        if (refno.Length > 0 && !objHelperBAL.checkRefNo(refno))
        {
            lblMsg.Text = specialCharError + " in RefNo.";
            return false;
        }

        if (userName.Length > 0 && !objHelperBAL.checkSpecialChar(userName))
        {
            lblMsg.Text = specialCharError + " in Name.";
            return false;
        }

        if (urnNo.Length > 0 && !objHelperBAL.checkSpecialChar(urnNo))
        {
            lblMsg.Text = specialCharError + " in urnNo.";
            return false;
        }

        if (cardNo.Length > 0 && !objHelperBAL.checkSpecialChar(cardNo))
        {
            lblMsg.Text = specialCharError + " in CardNo.";
            return false;
        }

        return true;
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        try
        {
            lblMsg.Text = "";
            objClaimsBAL = new OPClaimsBAL();
            DataTable dt = null;

            if (FinalValidation_Search())
            {
                string BtnType = Convert.ToString(ViewState["BtnType"]);
                string entitycode = Convert.ToString(Session["entitycode"]);
                string userrole = Convert.ToString(Session["userrole"]);
                string hospcode = TxtHospCode1.Value;
                string refno = txtRefNo.Value.Trim().ToString();
                string name = txtname.Value.Trim().ToString();
                string urnno = txtUrnNo.Value.Trim().ToString();
                string cardno = txtCardNo.Value.Trim().ToString();
                string tpaZone = DDLtpaZone.SelectedIndex > 0 ? DDLtpaZone.SelectedItem.Text : string.Empty;
                string fromDate = txtFromDate.Value.Trim().Length == 10 ? txtFromDate.Value : string.Empty;
                string toDate = txtToDate.Value.Trim().Length == 10 ? txtToDate.Value : string.Empty;
                
                dt = objClaimsBAL.GetRettlementInboxSearch(entitycode, userrole, refno, name, urnno, cardno, tpaZone, hospcode, fromDate, toDate);
               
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
        objClaimsBAL = new OPClaimsBAL();
        DataTable dt = null;
        string BtnType = Convert.ToString(ViewState["BtnType"]);
        string entitycode = Convert.ToString(Session["entitycode"]);
        string userrole = Convert.ToString(Session["userrole"]);
        string hospcode = TxtHospCode1.Value;
        string tpaZone = DDLtpaZone.SelectedIndex > 0 ? DDLtpaZone.SelectedItem.Text : String.Empty;
        string fromDate =  txtFromDate.Value.Trim().Length == 10 ? txtFromDate.Value : string.Empty;
        string toDate = txtToDate.Value.Trim().Length == 10 ? txtToDate.Value : string.Empty;
        dt = objClaimsBAL.GetRettlementInbox(entitycode, userrole, BtnType, tpaZone, hospcode, fromDate, toDate);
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

    public void getTPAZOne()
    {
        ZoneBAL objZoneBAL = new ZoneBAL();
        DataTable zonedt = null;

        try
        {
            string entitycode = Session["entitycode"].ToString();
            if (Cache["AffZone"] == null)
            {
                objZoneBAL.GetAffZone();
            }

            zonedt = new DataTable();
            zonedt = (DataTable)Cache["AffZone"];
            bool flag = false;
            int i = 0;
            if (entitycode.Contains("CGHS"))
            {
                DDLtpaZone.Items.Insert(i, "Select CGHS Dispensary");
                DDLtpaZone.Items[i].Value = "0";
            }
            else if (entitycode.Contains("ECHS"))
            {
                DDLtpaZone.Items.Insert(i, "Select ECHS Polyclinics");
                DDLtpaZone.Items[i].Value = "0";
            }
            else
            {
                DDLtpaZone.Items.Insert(i, "Select Payer Zone");
                DDLtpaZone.Items[i].Value = "0";
            }
            foreach (DataRow row in zonedt.Rows)
            {
                if (row["PAYERCODE"].ToString().Equals(entitycode))
                {
                    flag = true;
                    string[] Zonename = row["ZONENAME"].ToString().Split('|');
                    for (i = 0; i < Zonename.Length; i++)
                    {
                        DDLtpaZone.Items.Insert(i + 1, Zonename[i]);
                        DDLtpaZone.Items[i + 1].Value = Zonename[i];
                    }
                    break;
                }
            }
            if (!flag)
            {
                if (Application["TPAZONE"] == null)
                {

                    Application["TPAZONE"] = (DataTable)Cache["AffZone"];
                }
                zonedt = (DataTable)Application["TPAZONE"];
                DDLtpaZone.DataSource = zonedt;
                DDLtpaZone.DataTextField = Convert.ToString(zonedt.Columns[0]);
                DDLtpaZone.DataBind();
                DDLtpaZone.Items.Insert(0, "Select Payer Zone");
            }
        }
        finally
        {
            if (zonedt != null) zonedt.Dispose();
        }

    }
    #endregion

}
