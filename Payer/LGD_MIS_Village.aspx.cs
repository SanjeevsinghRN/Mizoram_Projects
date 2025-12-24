using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Globalization;
using System.Configuration;

public partial class Payer_LGD_MIS_Taluk : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    HelperBAL objHelperBAL = null;
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    #endregion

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
                LblMessage.Text = "";

                if (!IsPostBack)
                {
                    getReport();
                }
            }
        }
        catch (HttpException ex)
        {
            LblMessage.Text = Err_Text;
            appErr.Err_Log_Write("btnDownload_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            LblMessage.Text = Err_Text;
            appErr.Err_Log_Write("btnDownload_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }
       
    protected bool Validation()
    {        
        return true;
    }

    private void getReport()
    {
        ClaimsBAL objClaimsBAL = new ClaimsBAL();
        string reportType = "VILLAGE";
        string tpacode = Session["entitycode"].ToString();
        string district = Request.QueryString["district"] != null ? QueryStringModule.DecryptParam("district", Request.QueryString["district"].ToString()) : string.Empty;
        string taluk = Request.QueryString["taluk"] != null ? QueryStringModule.DecryptParam("taluk", Request.QueryString["taluk"].ToString()) : string.Empty;

        try
        {
            if (Validation())
            {
                DataTable dt = new DataTable();
                dt = objClaimsBAL.getMember_LGD(reportType, tpacode, district, taluk, string.Empty);

                gvReport.DataSource = dt;
                gvReport.DataBind();

                ViewState["Exceldt"] = dt;

                if (dt.Rows.Count > 0)
                {
                    lblDistrict.Text = dt.Rows[0]["DISTRICT_NAME"].ToString();
                    lblTaluk.Text = dt.Rows[0]["TALUK_NAME"].ToString();
                }
            }
        }
        catch (HttpException ex)
        {
            LblMessage.Text = Err_Text;
            appErr.Err_Log_Write("getReport() ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            LblMessage.Text = Err_Text;
            appErr.Err_Log_Write("getReport() ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
        finally
        {
            objClaimsBAL = null;
        }
    }
    
    protected void btnDownload_Click(object sender, EventArgs e)
    {
        DataTable soDt = null;
        DataTable oDt = null;
        string entitytype = Session["entitytype"].ToString();
        string entitycode = Session["entitycode"].ToString();

        try
        {
            if (ViewState["Exceldt"] != null)
            {
                soDt = (DataTable)ViewState["Exceldt"];
                oDt = soDt.Copy();

                objHelperBAL = new HelperBAL();
                string strBody = objHelperBAL.DataTable2ExcelString(oDt);
                Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
                Response.AppendHeader("Content-disposition", "attachment; filename=MISReport.xls");
                Response.Write(strBody);
            }
            else
            {
                LblMessage.Text = "Please generate mis and download.";
            }
        }
        catch (HttpException ex)
        {
            LblMessage.Text = Err_Text;
            appErr.Err_Log_Write("btnDownload_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            LblMessage.Text = Err_Text;
            appErr.Err_Log_Write("btnDownload_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
        finally
        {
            if (oDt != null)
                oDt.Dispose();
            if (soDt != null)
                soDt.Dispose();
        }
    }

    protected void gvReport_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            string entitycode = Session["entitycode"].ToString();

            string pageUrl = "DataCollectionPrint.aspx";

            HyperLink hplink = (HyperLink)e.Row.Cells[3].Controls[0];
            Object ob_value = DataBinder.Eval(e.Row.DataItem, "Village_Code");
            string village = ob_value.ToString();

            Object ob_value1 = DataBinder.Eval(e.Row.DataItem, "District_Code");
            string district = ob_value1.ToString();

            Object ob_value2 = DataBinder.Eval(e.Row.DataItem, "Sub_District_Code");
            string taluk = ob_value2.ToString();

            pageUrl += "?payerCode=" + entitycode + "&district=" + district + "&taluk=" + taluk + "&village=" + village;
            hplink.NavigateUrl = QueryStringModule.Encrypt(pageUrl);
        }       
    }
  
}