using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Globalization;
using System.Configuration;
using System.Linq;
using System.Data.SqlClient;
public partial class Dashboard_DailyZoneReport : System.Web.UI.Page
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
            if (!IsPostBack)
            {
                getReport();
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

    protected bool Validation()
    {
        LblMessage.Text = "";
        
        return true;
    }

    private void getReport()
    {       
        string fromDate = string.Empty;

        if (Validation())
        {
            objReportBAL = new ReportBAL();
            DataTable dt = new DataTable();
            dt = objReportBAL.get_dailyZoneReport();
            gvReport.DataSource = dt;
            gvReport.DataBind();

            double total = 0;
            double total1 = 0;
            double total2 = 0;
            double total3 = 0;
            double total4 = 0;
            double total5 = 0;
            double total6 = 0;
            double total7 = 0;
            double total8 = 0;
            double total9 = 0;

            foreach (GridViewRow gvr in gvReport.Rows)
            {
                //TextBox tb = (TextBox)gvr.Cells[1].FindControl("TextBox1");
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
                double sum4;
                if (double.TryParse(gvr.Cells[6].Text, out sum4))
                {
                    total4 += sum4;
                }
                gvReport.FooterRow.Cells[6].Text = String.Format(new CultureInfo("hi-IN", false), "{0:N0}", Convert.ToDouble(total4));
                double sum5;
                if (double.TryParse(gvr.Cells[7].Text, out sum5))
                {
                    total5 += sum5;
                }
                gvReport.FooterRow.Cells[7].Text = String.Format(new CultureInfo("hi-IN", false), "{0:N0}", Convert.ToDouble(total5));
                double sum6;
                if (double.TryParse(gvr.Cells[8].Text, out sum6))
                {
                    total6 += sum6;
                }
                gvReport.FooterRow.Cells[8].Text = String.Format(new CultureInfo("hi-IN", false), "{0:N0}", Convert.ToDouble(total6));
                double sum7;
                if (double.TryParse(gvr.Cells[9].Text, out sum7))
                {
                    total7 += sum7;
                }
                gvReport.FooterRow.Cells[9].Text = String.Format(new CultureInfo("hi-IN", false), "{0:N0}", Convert.ToDouble(total7));


                double sum8;
                if (double.TryParse(gvr.Cells[10].Text, out sum8))
                {
                    total8 += sum8;
                }
                gvReport.FooterRow.Cells[10].Text = String.Format(new CultureInfo("hi-IN", false), "{0:N0}", Convert.ToDouble(total8));

                double sum9;
                if (double.TryParse(gvr.Cells[11].Text, out sum9))
                {
                    total9 += sum9;
                }
                gvReport.FooterRow.Cells[11].Text = String.Format(new CultureInfo("hi-IN", false), "{0:N0}", Convert.ToDouble(total9));
            }

            gvReport.FooterRow.Cells[1].Text = "Grand Total";
            gvReport.FooterRow.Cells[1].Font.Bold = true;
            gvReport.FooterRow.Cells[2].Font.Bold = true;
            gvReport.FooterRow.Cells[3].Font.Bold = true;
            gvReport.FooterRow.Cells[4].Font.Bold = true;
            gvReport.FooterRow.Cells[5].Font.Bold = true;
            gvReport.FooterRow.Cells[6].Font.Bold = true;
            gvReport.FooterRow.Cells[7].Font.Bold = true;
            gvReport.FooterRow.Cells[8].Font.Bold = true;
            gvReport.FooterRow.Cells[9].Font.Bold = true;
            gvReport.FooterRow.Cells[10].Font.Bold = true;
            gvReport.FooterRow.Cells[11].Font.Bold = true;

            gvReport.FooterRow.Cells[1].HorizontalAlign = HorizontalAlign.Right;
            gvReport.FooterRow.Cells[2].HorizontalAlign = HorizontalAlign.Right;
            gvReport.FooterRow.Cells[3].HorizontalAlign = HorizontalAlign.Right;
            gvReport.FooterRow.Cells[4].HorizontalAlign = HorizontalAlign.Right;
            gvReport.FooterRow.Cells[5].HorizontalAlign = HorizontalAlign.Right;
            gvReport.FooterRow.Cells[6].HorizontalAlign = HorizontalAlign.Right;
            gvReport.FooterRow.Cells[7].HorizontalAlign = HorizontalAlign.Right;
            gvReport.FooterRow.Cells[8].HorizontalAlign = HorizontalAlign.Right;
            gvReport.FooterRow.Cells[9].HorizontalAlign = HorizontalAlign.Right;
            gvReport.FooterRow.Cells[10].HorizontalAlign = HorizontalAlign.Right;
            gvReport.FooterRow.Cells[11].HorizontalAlign = HorizontalAlign.Right;


        }

    }

    protected void gvReport_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.Cells.Count > 0)
        {
            //Translate header text
            if (e.Row.RowType == DataControlRowType.Header)
            {
                e.Row.Cells[2].Text = e.Row.Cells[2].Text + " on " + DateTime.Now.AddDays(-1).ToString("dd/MM/yyyy");
                e.Row.Cells[3].Text = e.Row.Cells[3].Text + " on " + DateTime.Now.AddDays(-1).ToString("dd/MM/yyyy");
                e.Row.Cells[4].Text = e.Row.Cells[4].Text + " on " + DateTime.Now.AddDays(-1).ToString("dd/MM/yyyy");
                e.Row.Cells[5].Text = e.Row.Cells[5].Text + " on " + DateTime.Now.AddDays(-1).ToString("dd/MM/yyyy");
                //e.Row.Cells[6].Text = e.Row.Cells[6].Text + " on " + DateTime.Now.AddDays(-1).ToString("dd/MM/yyyy");
                //e.Row.Cells[7].Text = e.Row.Cells[7].Text + " on " + DateTime.Now.AddDays(-1).ToString("dd/MM/yyyy");
                //e.Row.Cells[8].Text = e.Row.Cells[8].Text + " on " + DateTime.Now.AddDays(-1).ToString("dd/MM/yyyy");
                //e.Row.Cells[9].Text = e.Row.Cells[9].Text + " on " + DateTime.Now.AddDays(-1).ToString("dd/MM/yyyy");
                e.Row.Cells[10].Text = e.Row.Cells[10].Text + " on " + DateTime.Now.AddDays(-1).ToString("dd/MM/yyyy");
               //e.Row.Cells[11].Text = e.Row.Cells[11].Text + " on " + DateTime.Now.AddDays(-1).ToString("dd/MM/yyyy");


            }
        }
    }
}