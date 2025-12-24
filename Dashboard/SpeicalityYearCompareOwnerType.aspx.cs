using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Globalization;
using System.Configuration;

public partial class DashBoard_SpeicalityYearCompareOwnerType : System.Web.UI.Page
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
            dt = objReportBAL.get_SpecialityWiseYearComparisonSS("ownertype", year1, year2, serviceType);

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
            double total10 = 0;
            double total11 = 0;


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

                double sum10;
                if (double.TryParse(gvr.Cells[12].Text, out sum10))
                {
                    total10 += sum10;
                }
                gvReport.FooterRow.Cells[12].Text = String.Format(new CultureInfo("hi-IN", false), "{0:N0}", Convert.ToDouble(total10));

                double sum11;
                if (double.TryParse(gvr.Cells[13].Text, out sum11))
                {
                    total11 += sum11;
                }
                gvReport.FooterRow.Cells[13].Text = String.Format(new CultureInfo("hi-IN", false), "{0:N0}", Convert.ToDouble(total11));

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
                gvReport.FooterRow.Cells[12].Font.Bold = true;
                gvReport.FooterRow.Cells[13].Font.Bold = true;

                ViewState["Exceldt"] = dt;
                if (gvReport.Rows.Count > 0)
                {
                    gvReport.HeaderRow.Cells[2].Text = txtYear1.Text + "_DME";

                    gvReport.HeaderRow.Cells[3].Text = txtYear1.Text + "_DME APPROVED AMOUNT";

                    gvReport.HeaderRow.Cells[4].Text = txtYear2.Text + "_DME";

                    gvReport.HeaderRow.Cells[5].Text = txtYear2.Text + "_DME APPROVED AMOUNT";




                    gvReport.HeaderRow.Cells[6].Text = txtYear1.Text + "_DMS";

                    gvReport.HeaderRow.Cells[7].Text = txtYear1.Text + "_DMS APPROVED AMOUNT";

                    gvReport.HeaderRow.Cells[8].Text = txtYear2.Text + "_DMS";

                    gvReport.HeaderRow.Cells[9].Text = txtYear2.Text + "_DMS APPROVED AMOUNT";



                    gvReport.HeaderRow.Cells[10].Text = txtYear1.Text + "_PVT ";
                    gvReport.HeaderRow.Cells[11].Text = txtYear1.Text + "_PVT  APPROVED AMOUNT";

                    gvReport.HeaderRow.Cells[12].Text = txtYear2.Text + "_PVT ";
                    gvReport.HeaderRow.Cells[13].Text = txtYear2.Text + "_PVT  APPROVED AMOUNT";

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