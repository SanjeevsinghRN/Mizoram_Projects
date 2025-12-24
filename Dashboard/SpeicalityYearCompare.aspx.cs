using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Globalization;
using System.Configuration;

public partial class DashBoard_SpeicalityYearCompare : System.Web.UI.Page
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
        if (String.IsNullOrEmpty(txtYear1.Text.ToString().Trim()))
        {
            LblMessage.Text = "Please Enter Year 1!!";
            return false;
        }
        if (String.IsNullOrEmpty(txtYear2.Text.ToString().Trim()))
        {
            LblMessage.Text = "Please Enter Year 2!!";
            return false;
        }


        return true;
    }

    private void getReport()
    {
        string year1 = txtYear1.Text.Length > 0 ? txtYear1.Text.ToString().Trim() : string.Empty;
        string year2 = txtYear2.Text.Length > 0 ? txtYear2.Text.ToString().Trim() : string.Empty;
        string serviceType = ddlServiceType.SelectedItem.Value.Trim();

        if (Validation())
        {
            objReportBAL = new ReportBAL();
            DataTable dt = new DataTable();
            dt = objReportBAL.get_SpecialityWiseYearComparisonSS("speciality", year1, year2, serviceType);

            gvReport.DataSource = dt;
            gvReport.DataBind();


            double total = 0;
            double total1 = 0;
            double total2 = 0;
            double total3 = 0;


            foreach (GridViewRow gvr in gvReport.Rows)
            {

                double sum;
                if (double.TryParse(gvr.Cells[2].Text, out sum))
                {
                    total += sum;
                }
                gvReport.FooterRow.Cells[2].Text = String.Format(new CultureInfo("hi-IN", false), "{0:N0}", Convert.ToDouble(total));
                double sum1;
                if (double.TryParse(gvr.Cells[3].Text, out sum1))
                {
                    total1 += sum1;
                }
                gvReport.FooterRow.Cells[3].Text = String.Format(new CultureInfo("hi-IN", false), "{0:N0}", Convert.ToDouble(total1));
                double sum2;
                if (double.TryParse(gvr.Cells[4].Text, out sum2))
                {
                    total2 += sum2;
                }
                gvReport.FooterRow.Cells[4].Text = String.Format(new CultureInfo("hi-IN", false), "{0:N0}", Convert.ToDouble(total2));
                double sum3;
                if (double.TryParse(gvr.Cells[5].Text, out sum3))
                {
                    total3 += sum3;
                }
                gvReport.FooterRow.Cells[5].Text = String.Format(new CultureInfo("hi-IN", false), "{0:N0}", Convert.ToDouble(total3));


                gvReport.FooterRow.Cells[1].Text = "Grand Total";
                gvReport.FooterRow.Cells[1].Font.Bold = true;
                gvReport.FooterRow.Cells[2].Font.Bold = true;
                gvReport.FooterRow.Cells[3].Font.Bold = true;

                gvReport.FooterRow.Cells[4].Font.Bold = true;
                gvReport.FooterRow.Cells[5].Font.Bold = true;

                ViewState["Exceldt"] = dt;
                if (gvReport.Rows.Count > 0)
                {
                    gvReport.HeaderRow.Cells[2].Text = txtYear1.Text + "Year Reported";
                    gvReport.HeaderRow.Cells[3].Text = txtYear1.Text + "Year Approved Amount";
                    gvReport.HeaderRow.Cells[4].Text = txtYear2.Text + "Year Reported";
                    gvReport.HeaderRow.Cells[5].Text = txtYear2.Text + "Year Approved Amount";
                }
            }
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