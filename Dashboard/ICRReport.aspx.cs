using OfficeOpenXml.Style;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Dashboard_ICRReport : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Session["userid"] == null)
        //{
        //    Response.Redirect("~/hConnect/LoginPPN.aspx");
        //}
        if (!IsPostBack)
        {
            ReportDAL obj = new ReportDAL();
            DataTable dt = null;
            repter1.Visible = true;
            dt = obj.GetICRReport();
            rptICR.DataSource = dt;
            rptICR.DataBind();
            repter1.Attributes.Add("style", "Display:block");
            ldlreport.Text = "ICR REPORT 100%";
            divgrid.Attributes.Add("style", "Display:none");


        }
    }


    private void ExportToExcel(DataTable dt, string fileName, string sheetName, string reportTitle)
    {
        // Save path on server
        string filePath = Server.MapPath("~/" + fileName);

        using (ExcelPackage pck = new ExcelPackage())
        {
            var ws = pck.Workbook.Worksheets.Add(sheetName);

            // ===== Title Row =====
            ws.Cells[1, 1].Value = reportTitle;
            ws.Cells[1, 1, 1, dt.Columns.Count].Merge = true;
            ws.Cells[1, 1, 1, dt.Columns.Count].Style.Font.Bold = true;
            ws.Cells[1, 1, 1, dt.Columns.Count].Style.Font.Size = 14;
            ws.Cells[1, 1, 1, dt.Columns.Count].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

            // ===== Headers =====
            int headerRow = 3;
            ws.Cells[headerRow, 1].Value = "Package wise";
            ws.Cells[headerRow, 1, headerRow + 1, 1].Merge = true;
            ws.Cells[headerRow, 2].Value = "Previous year";
            ws.Cells[headerRow, 2, headerRow, 3].Merge = true;
            ws.Cells[headerRow, 4].Value = "Current year";
            ws.Cells[headerRow, 4, headerRow, 5].Merge = true;
            ws.Cells[headerRow, 6].Value = "%change";
            ws.Cells[headerRow, 6, headerRow, 7].Merge = true;

            ws.Cells[headerRow + 1, 2].Value = "No";
            ws.Cells[headerRow + 1, 3].Value = "Amount";
            ws.Cells[headerRow + 1, 4].Value = "No";
            ws.Cells[headerRow + 1, 5].Value = "Amount";
            ws.Cells[headerRow + 1, 6].Value = "No";
            ws.Cells[headerRow + 1, 7].Value = "Amount";

            // Style headers
            for (int col = 1; col <= 7; col++)
            {
                var cell = ws.Cells[headerRow, col, headerRow + 1, col];
                cell.Style.Font.Bold = true;
                cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                cell.Style.Fill.BackgroundColor.SetColor(Color.LightGray);
                cell.Style.Border.BorderAround(ExcelBorderStyle.Thin);
                cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                cell.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
            }

            // ===== Data Rows =====
            int rowStart = headerRow + 2;
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                ws.Cells[rowStart + i, 1].Value = dt.Rows[i]["PackageName"];
                ws.Cells[rowStart + i, 2].Value = dt.Rows[i]["Count_LastYear"];
                ws.Cells[rowStart + i, 3].Value = dt.Rows[i]["TotalAmt_LastYear"];
                ws.Cells[rowStart + i, 4].Value = dt.Rows[i]["Count_CurrentYear"];
                ws.Cells[rowStart + i, 5].Value = dt.Rows[i]["TotalAmt_CurrentYear"];
                ws.Cells[rowStart + i, 6].Value = dt.Rows[i]["Count_PercentChange"];
                ws.Cells[rowStart + i, 7].Value = dt.Rows[i]["Amount_PercentChange"];

                var dataRowRange = ws.Cells[rowStart + i, 1, rowStart + i, 7];
                dataRowRange.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                dataRowRange.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                dataRowRange.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                dataRowRange.Style.Border.Right.Style = ExcelBorderStyle.Thin;

                // Grand Total row styling
                if (dt.Rows[i]["PackageName"].ToString() == "Grand Total")
                {
                    dataRowRange.Style.Font.Bold = true;
                    dataRowRange.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    dataRowRange.Style.Fill.BackgroundColor.SetColor(Color.LightGray);
                }
            }

            ws.Column(1).Width = 70;
            for (int col = 2; col <= 7; col++) ws.Column(col).AutoFit();

            // ===== Save the file to server =====
            pck.SaveAs(new FileInfo(filePath));
        }

        // ===== Download the file =====
        Response.Clear();
        Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
        Response.AppendHeader("Content-Disposition", "attachment; filename=" + fileName);
        Response.TransmitFile(filePath);
        Response.Flush();
        HttpContext.Current.ApplicationInstance.CompleteRequest();
    }

    private void ReleaseObject(object obj)
    {
        try
        {
            System.Runtime.InteropServices.Marshal.ReleaseComObject(obj);
            obj = null;
        }
        catch
        {
            obj = null;
        }
        finally
        {
            GC.Collect();
        }
    }

    protected void ddlreports_SelectedIndexChanged(object sender, EventArgs e)
    {

        ReportDAL obj = new ReportDAL();
        DataTable dt = null;
        if (ddlreports.SelectedValue == "ICR100")
        {
            dt = obj.GetICRReport();
            rptICR.DataSource = dt;
            rptICR.DataBind();
            repter1.Attributes.Add("style", "Display:block");
            ldlreport.Text = "ICR REPORT 100%";
            divgrid.Attributes.Add("style", "Display:none");
        }
        else if (ddlreports.SelectedValue == "ICR90")
        {
            dt = obj.GetICRReport_90();
            rptICR.DataSource = dt;
            rptICR.DataBind();
            repter1.Attributes.Add("style", "Display:block");
            ldlreport.Text = "ICR REPORT 90%";
            divgrid.Attributes.Add("style", "Display:none");
        }
        else
        {
            repter1.Attributes.Add("style", "Display:none");
            dt = obj.GetICRReport_summery(); 
            gvReport.DataSource = dt;
            gvReport.DataBind();
            // dt = obj.GetICRReport_summery();
            //BindGrid();
            divgrid.Attributes.Add("style", "Display:block");
            //divgrid.Visible = true;
            ldlreport.Text = "Summery"; 
        }

        }
    protected void gvReport_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            GridView gv = (GridView)sender;
            GridViewRow headerRow = new GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Insert);

            // First header row
            headerRow.Cells.Add(CreateHeaderCell("Sl.No.", 2, 1));
            headerRow.Cells.Add(CreateHeaderCell("Payer Zone", 2, 1));
            headerRow.Cells.Add(CreateHeaderCell("TPA", 2, 1));
            headerRow.Cells.Add(CreateHeaderCell("Families", 2, 1));
            headerRow.Cells.Add(CreateHeaderCell("Share%", 2, 1));
            headerRow.Cells.Add(CreateHeaderCell("Population", 2, 1));
            headerRow.Cells.Add(CreateHeaderCell("Total Premium", 2, 1));
            headerRow.Cells.Add(CreateHeaderCell("Gross Premium 90%", 2, 1));
            headerRow.Cells.Add(CreateHeaderCell("Earned Premium (129)", 2, 1));
            headerRow.Cells.Add(CreateHeaderCell("Preauth Approved", 1, 2));
            headerRow.Cells.Add(CreateHeaderCell("Claims Rec.", 1, 2));
            headerRow.Cells.Add(CreateHeaderCell("Unutilized(With DC.)", 1, 2));
            headerRow.Cells.Add(CreateHeaderCell("DC Preauth Approved", 1, 2));
            headerRow.Cells.Add(CreateHeaderCell("DC Claims Rec", 1, 2));
            headerRow.Cells.Add(CreateHeaderCell("Unutilized(With DC.)", 1, 2));
            headerRow.Cells.Add(CreateHeaderCell("Claims OS", 1, 2));
            headerRow.Cells.Add(CreateHeaderCell("Claims Settled", 1, 2));
            headerRow.Cells.Add(CreateHeaderCell("DC Claims OS", 1, 2));
            headerRow.Cells.Add(CreateHeaderCell("DC Claims Settled", 1, 2));
            headerRow.Cells.Add(CreateHeaderCell("Over - All Settled", 1, 2));
            headerRow.Cells.Add(CreateHeaderCell("Preauth Under Process & NMI", 1, 2));
            headerRow.Cells.Add(CreateHeaderCell("DC Preauth Under Process &NMI", 1, 2));
            headerRow.Cells.Add(CreateHeaderCell("Over - All OS", 1, 2));
            headerRow.Cells.Add(CreateHeaderCell("Total Incured With Preauth Pending", 1, 2));
            headerRow.Cells.Add(CreateHeaderCell("14H th Year ICR % With Preauth Pending", 2, 1));
            headerRow.Cells.Add(CreateHeaderCell("Total Incured Without Preauth Pending", 1, 2));
            headerRow.Cells.Add(CreateHeaderCell(" 14H th Year ICR % Without Preauth Pending", 2, 1));
           
            // Continue adding grouped columns...

            gv.Controls[0].Controls.AddAt(0, headerRow);

            // Second header row
            GridViewRow secondRow = new GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Insert);
            secondRow.Cells.Add(CreateHeaderCell("Nos.", 1, 1));
            secondRow.Cells.Add(CreateHeaderCell("App. Amt.", 1, 1));
            secondRow.Cells.Add(CreateHeaderCell("Nos.", 1, 1));
            secondRow.Cells.Add(CreateHeaderCell("Preauth Amt", 1, 1));
            secondRow.Cells.Add(CreateHeaderCell("Nos.", 1, 1));
            secondRow.Cells.Add(CreateHeaderCell("Amt.", 1, 1));
            secondRow.Cells.Add(CreateHeaderCell("Nos.", 1, 1));
            secondRow.Cells.Add(CreateHeaderCell("App. Amt.", 1, 1));
            secondRow.Cells.Add(CreateHeaderCell("Nos.", 1, 1));
            secondRow.Cells.Add(CreateHeaderCell("Preauth Amt", 1, 1));
            secondRow.Cells.Add(CreateHeaderCell("Nos.", 1, 1));
            secondRow.Cells.Add(CreateHeaderCell("Amt.", 1, 1));
            secondRow.Cells.Add(CreateHeaderCell("Nos.", 1, 1));
            secondRow.Cells.Add(CreateHeaderCell("Preauth Amt.", 1, 1));
            secondRow.Cells.Add(CreateHeaderCell("Nos.", 1, 1));
            secondRow.Cells.Add(CreateHeaderCell("Final Amt.", 1, 1));
            secondRow.Cells.Add(CreateHeaderCell("Nos.", 1, 1));
            secondRow.Cells.Add(CreateHeaderCell("Preauth Amt.", 1, 1));
            secondRow.Cells.Add(CreateHeaderCell("Nos.", 1, 1));
            secondRow.Cells.Add(CreateHeaderCell("Final Amt.", 1, 1));
            secondRow.Cells.Add(CreateHeaderCell("Nos.", 1, 1));
            secondRow.Cells.Add(CreateHeaderCell("Final Amt.", 1, 1));
            secondRow.Cells.Add(CreateHeaderCell("Nos.", 1, 1));
            secondRow.Cells.Add(CreateHeaderCell("Total Pkg Amt.", 1, 1));
            secondRow.Cells.Add(CreateHeaderCell("Nos.", 1, 1));
            secondRow.Cells.Add(CreateHeaderCell("Total Pkg Amt.", 1, 1));
            secondRow.Cells.Add(CreateHeaderCell("Nos.", 1, 1));
            secondRow.Cells.Add(CreateHeaderCell("Final Amt.", 1, 1));
            secondRow.Cells.Add(CreateHeaderCell("Nos.", 1, 1));
            secondRow.Cells.Add(CreateHeaderCell("Amt.", 1, 1));
            secondRow.Cells.Add(CreateHeaderCell("Nos.", 1, 1));
            secondRow.Cells.Add(CreateHeaderCell("Amt.", 1, 1));
            // Continue sub-headers for all grouped columns...
            gv.Controls[0].Controls.AddAt(1, secondRow);
        }
    }
    //protected void gvReport_PreRender(object sender, EventArgs e)
    //{
    //    if (gvReport.Rows.Count > 0)
    //    {
    //        // Create a custom header row
    //        GridViewRow headerRow1 = new GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Insert);

    //        headerRow1.Cells.Add(MakeCell("Sl.No.", 2, 1));
    //        headerRow1.Cells.Add(MakeCell("Payer Zone", 2, 1));
    //        headerRow1.Cells.Add(MakeCell("TPA", 2, 1));
    //        headerRow1.Cells.Add(MakeCell("Families", 2, 1));
    //        headerRow1.Cells.Add(MakeCell("Share%", 2, 1));
    //        headerRow1.Cells.Add(MakeCell("Population", 2, 1));
    //        headerRow1.Cells.Add(MakeCell("Total Premium", 2, 1));
    //        headerRow1.Cells.Add(MakeCell("Gross Premium 90% (excluding admin Charges)", 2, 1));
    //        headerRow1.Cells.Add(MakeCell("Earned Premium (129)", 2, 1));
    //        headerRow1.Cells.Add(MakeCell("Preauth Approved", 1, 2));
    //        headerRow1.Cells.Add(MakeCell("Claims Rec.", 1, 2));
    //        gvReport.Controls[0].Controls.AddAt(0, headerRow1);

    //        // Second header row
    //        GridViewRow headerRow2 = new GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Insert);
    //        headerRow2.Cells.Add(MakeCell("Nos.", 1, 1));
    //        headerRow2.Cells.Add(MakeCell("App. Amt.", 1, 1));
    //        headerRow2.Cells.Add(MakeCell("Nos.", 1, 1));
    //        headerRow2.Cells.Add(MakeCell("Preauth Amt", 1, 1));
    //        gvReport.Controls[0].Controls.AddAt(1, headerRow2);
    //    }
    //}
    private TableHeaderCell CreateHeaderCell(string text, int rowSpan, int colSpan)
    {
        TableHeaderCell cell = new TableHeaderCell();
        cell.Text = text;
        cell.RowSpan = rowSpan;
        cell.ColumnSpan = colSpan;
        cell.CssClass = "custom-header";
        return cell;
    }
    private DataTable GetSampleData()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("SlNo", typeof(int));
        dt.Columns.Add("PayerZone");
        dt.Columns.Add("TPA");
        dt.Columns.Add("Families", typeof(int));
        dt.Columns.Add("Share", typeof(decimal));
        dt.Columns.Add("Population", typeof(decimal));
        dt.Columns.Add("TotalPremium", typeof(decimal));
        dt.Columns.Add("GrossPremium", typeof(decimal));
        dt.Columns.Add("EarnedPremium", typeof(decimal));
        dt.Columns.Add("PreauthNos", typeof(int));
        dt.Columns.Add("PreauthAmt", typeof(decimal));
        dt.Columns.Add("ClaimsNos", typeof(int));
        dt.Columns.Add("ClaimsAmt", typeof(decimal));

        dt.Rows.Add(1, "ARIYALUR", "MDINDIA", 184937, 0, 499329.90, 157011513, 141310368, 49806112,
                    4446, 77366334, 4056, 72009364);

        return dt;
    }

    protected void gvReport_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            foreach (TableCell txt in e.Row.Cells)
            {
                txt.ToolTip = txt.Text;
            }
        }

    }
}