using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Globalization;
using System.Configuration;

public partial class DashBoard_WeeklyReportYearWise : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    ReportBAL objReportBAL = null;
    EntityMemberDistrictBAL objEntityMemberDistrictDAL = null;
    string AutoRefreshDuration = Convert.ToString(ConfigurationManager.AppSettings["AutoRefreshDuration"]);
    HelperBAL objHelperBAL = null;
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    private int Total_Col3 = 0;
    private double Total_Col4 = 0;
    #endregion

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {

            //Response.AppendHeader("Refresh", AutoRefreshDuration);
            if (Session["userid"] == null)
            {
                Response.Redirect("~/hConnect/LoginPPN.aspx");
            }
            else
            {
                if (!(Session["userRole"].ToString().Equals("DashBoard Viewer") ||  Session["userRole"].ToString().Equals("Master Viewer")))
                {
                    Response.Redirect("~/UserManagement/Logout.aspx");
                }

                if (!IsPostBack)
                {
                    getReport();
                }
            }
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('There seems to be an HttpException. Please inform the IT team." + ex.ToString(), true);

        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('There seems to be an exception. Please inform the IT team." + ex.ToString(), true);
        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        try
        {
            getReport();
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('There seems to be an HttpException. Please inform the IT team." + ex.ToString(), true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('There seems to be an exception. Please inform the IT team." + ex.ToString(), true);

        }
    }

    protected bool Validation()
    {
        LblMessage.Text = "";
        string dformat = "dd/MM/yyyy";
        DateTime fromDt;
        if (!String.IsNullOrEmpty(txtFromDate.Text.ToString().Trim()) && txtFromDate.Text.Length != 10)
        {
            LblMessage.Text = "From Date should be 10 characters (dd/MM/yyyy) !!";
            return false;
        }

        if (txtFromDate.Text.Length == 10)
        {
            if (DateTime.TryParseExact(txtFromDate.Text.Trim(), dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out fromDt))
            {
            }
            else
            {
                LblMessage.Text = "Invalid From Date. Date format should be (dd/MM/yyyy) !!";
                return false;
            }
        }
                

        return true;
    }

    private void getReport()
    {       
        string fromDate = txtFromDate.Text.Length == 10 ? txtFromDate.Text.ToString().Trim() : string.Empty;

        if (Validation())
        {
            objReportBAL = new ReportBAL();
            DataTable dt = new DataTable();
            dt = objReportBAL.get_WeeklyReport("yearwise",fromDate);

            gvReport.DataSource = dt;
            gvReport.DataBind();

            ViewState["Exceldt"] = dt;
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
                LblMessage.Text = "Please generate mis and download !!";
            }
        }
        catch (HttpException ex)
        {
            LblMessage.Text = Err_Text;
            appErr.Err_Log_Write("btnDownload_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            LblMessage.Text = Err_Text;
            appErr.Err_Log_Write("btnDownload_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {
            if (oDt != null)
                oDt.Dispose();
            if (soDt != null)
                soDt.Dispose();
        }
    }

}