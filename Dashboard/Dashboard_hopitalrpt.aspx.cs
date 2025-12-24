using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Globalization;
using System.Configuration;
using System.Globalization;
//using KRDHConnector;
using System.IO;
using OfficeOpenXml.Style;
using OfficeOpenXml;
//using Nancy;
using System.Drawing;

public partial class Dashboard_Dashboard_hopitalrpt : System.Web.UI.Page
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
            divAlert.Style["display"] = "none";
            divOverlay.Style["display"] = "none";
            if (!IsPostBack)
            {
                getpayerzone();
                //getHospitalRpt();
                getHospitalName();
                ResetDropDowns();
                tableview.Visible = false;
                
                DataTable dt_date = objReportBAL.get_REPORT_YEAR_V1();
                ViewState["ReportYearData"] = dt_date;
                binddata();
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
    public void binddata()
    {
        // Generate a unique cache key based on filter parameters
        string cacheKey = "HospitalFilter_HITPA_Gov_14_14DH";

        DataTable dt = null;

        // Try to get from cache first
        if (Cache[cacheKey] != null)
        {
            dt = (DataTable)Cache[cacheKey];
        }
        else
        {
            // If not in cache, fetch from DB
            objReportBAL = new ReportBAL();
            dt = objReportBAL.getHospitalFilter("", "Government", "", "", "14H", "14DH", null, null);

            // Store in cache for 10 minutes (you can adjust the time)
            Cache.Insert(
                cacheKey,               // key
                dt,                     // object to store
                null,                   // dependencies
                DateTime.Now.AddMinutes(10), // absolute expiration
                System.Web.Caching.Cache.NoSlidingExpiration
            );
        }

        if (dt != null && dt.Rows.Count > 0)
        {
            BindGrid(gvSummary,dt);
            tableview.Visible = true;
            gvSummary.Visible = true;
            ResetDropDowns();
            UpdateHeaderWithValidDates();

        }
        else
        {
            tableview.Visible = false;
            gvSummary.Visible = false;
            ResetDropDowns();
        }
    }
    private void UpdateHeaderWithValidDates()
    {
        DataTable dt_date = ViewState["ReportYearData"] as DataTable;
        if (dt_date == null) return;

        string refNoPrefix = "14";

        // Find current row
        DataRow[] currentRows = dt_date.Select("REFNOPREFIX = '" + refNoPrefix + "'");
        DataRow[] prevRows = null;

        // Find previous year based on mapping
        //switch (refNoPrefix)
        //{
        //    case "14":
        //        prevRows = dt_date.Select("REFNOPREFIX = '13'");
        //        break;
        //    case "13":
        //        prevRows = dt_date.Select("REFNOPREFIX = '12'");
        //        break;
        //    case "12":
        //        prevRows = dt_date.Select("REFNOPREFIX = 'K'");
        //        break;
        //    default:
        //        prevRows = null;
        //        break;
        //}

        DateTime currFrom = DateTime.MinValue, currTo = DateTime.MinValue;
        DateTime prevFrom = DateTime.MinValue, prevTo = DateTime.MinValue;

        if (currentRows.Length > 0)
        {
            currFrom = Convert.ToDateTime(currentRows[0]["FROMDATE"]);
            currTo = Convert.ToDateTime(currentRows[0]["TODATE"]);

            DateTime maxToDate = DateTime.Now.AddDays(-1);
            if (currTo > maxToDate)
                currTo = maxToDate;
        }

        if (prevRows != null && prevRows.Length > 0)
        {
            prevFrom = Convert.ToDateTime(prevRows[0]["FROMDATE"]);
            prevTo = Convert.ToDateTime(prevRows[0]["TODATE"]);

            DateTime maxToDate = DateTime.Now.AddDays(-1);
            if (prevTo > maxToDate)
                prevTo = maxToDate;
        }



        h2Header.InnerText = string.Format(
            "Hospital Wise Report | Policy Year: {0} |  Type: {1} | Period: {2} to {3}",
            "14H",
            "Government",
            currFrom != DateTime.MinValue ? currFrom.ToString("dd-MM-yyyy") : "-",
            currTo != DateTime.MinValue ? currTo.ToString("dd-MM-yyyy") : "-"
        );
      


        updMain.Update();
    }

    protected bool Validation()
    {
        LblMessage.Text = "";

        return true;
    }

    private void getHospitalRpt()
    {

        string fromDate = string.Empty;

        if (Validation())
        {
            objReportBAL = new ReportBAL();
            DataTable dt = new DataTable();
            dt = objReportBAL.getHospitalWiseRpt();

            if (dt.Rows.Count > 0)
            {
                gvSummary.DataSource = dt;
                gvSummary.DataBind();
                gvSummary.Visible = true;
            }
            else
            {
                gvSummary.Visible = false;
            }
        }

    }


    private void getHospitalName()
    {
        if (Validation())
        {
            objReportBAL = new ReportBAL();
            DataTable dt = new DataTable();
            dt = objReportBAL.GetHospitalNames();

            if (dt.Rows.Count > 0)
            {
                ddlHospital.DataSource = dt;
                ddlHospital.DataTextField = "HOSPNAME";
                ddlHospital.DataValueField = "HOSPNAME";
                ddlHospital.DataBind();

                // Optional: Add default item
                ddlHospital.Items.Insert(0, new ListItem("-- Select Hospital --", "1"));
            }
        }
    }


    private void getpayerzone()
    {
        if (Validation())
        {

            objReportBAL = new ReportBAL();
            DataTable dt = new DataTable();
            dt = objReportBAL.GetPayerzone();

            if (dt.Rows.Count > 0)
            {
                ddlPayerZone.DataSource = dt;
                ddlPayerZone.DataTextField = "payerzone";
                ddlPayerZone.DataValueField = "payerzone";
                ddlPayerZone.DataBind();


                ddlPayerZone.Items.Insert(0, new ListItem("-- Select PayerZone --", "1"));
            }

        }
    }
    protected void gvSummary_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            // Pointer cursor on hover
            e.Row.Attributes["style"] = "cursor:pointer;";

            // Align columns
            e.Row.Cells[0].HorizontalAlign = HorizontalAlign.Left; // TPA
            e.Row.Cells[1].HorizontalAlign = HorizontalAlign.Left; // Govt/Pvt
            e.Row.Cells[2].HorizontalAlign = HorizontalAlign.Left; // Payer Zone
            e.Row.Cells[3].HorizontalAlign = HorizontalAlign.Left; // Hospital

            // Right align numeric fields
            e.Row.Cells[4].HorizontalAlign = HorizontalAlign.Right;  // Preauth Inward
            e.Row.Cells[5].HorizontalAlign = HorizontalAlign.Right;  // Preauth Nos
            e.Row.Cells[6].HorizontalAlign = HorizontalAlign.Right;  // Preauth Amt
            e.Row.Cells[11].HorizontalAlign = HorizontalAlign.Right; // Claims Inward
            e.Row.Cells[12].HorizontalAlign = HorizontalAlign.Right; // Claims Nos
            e.Row.Cells[13].HorizontalAlign = HorizontalAlign.Right; // Claims Amt

            // Set tooltip for each cell with its value
            foreach (TableCell cell in e.Row.Cells)
            {
                cell.ToolTip = cell.Text; // tooltip shows the cell value
            }
        }
    }




    protected void gvSummary_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            GridView gv = (GridView)sender;

            // Clear default header cells
            e.Row.Cells.Clear();

            // ===== First Header Row: Main Groups =====
            GridViewRow headerRow1 = new GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Normal);

            headerRow1.Cells.Add(new TableHeaderCell { Text = "TPA", RowSpan = 3, Width = Unit.Pixel(60) });
            headerRow1.Cells.Add(new TableHeaderCell { Text = "Govt./Pvt.", RowSpan = 3, Width = Unit.Pixel(80) });
            headerRow1.Cells.Add(new TableHeaderCell { Text = "Payer Zone", RowSpan = 3, Width = Unit.Pixel(90) });

            TableHeaderCell hospitalCell = new TableHeaderCell { Text = "Hospital Name", RowSpan = 3 };
            hospitalCell.Width = Unit.Pixel(300);
            hospitalCell.Style["width"] = "200px";
            hospitalCell.HorizontalAlign = HorizontalAlign.Left;
            headerRow1.Cells.Add(hospitalCell);

            headerRow1.Cells.Add(new TableHeaderCell { Text = "Preauth Inward", RowSpan = 3, Width = Unit.Pixel(60) });
            headerRow1.Cells.Add(new TableHeaderCell { Text = "PreAuth", ColumnSpan = 6 });
            headerRow1.Cells.Add(new TableHeaderCell { Text = "Claims Inward", RowSpan = 3, Width = Unit.Pixel(70) });
            headerRow1.Cells.Add(new TableHeaderCell { Text = "Claims", ColumnSpan = 5 });

            gv.Controls[0].Controls.AddAt(0, headerRow1);

            // ===== Second Header Row: Sub-Groups =====
            GridViewRow headerRow2 = new GridViewRow(1, 0, DataControlRowType.Header, DataControlRowState.Normal);

            // PreAuth Sub-Groups
            headerRow2.Cells.Add(new TableHeaderCell { Text = "Approved", ColumnSpan = 2, Width = Unit.Pixel(77) });
            headerRow2.Cells.Add(new TableHeaderCell { Text = "Cancelled", RowSpan = 2, Width = Unit.Pixel(68) });
            headerRow2.Cells.Add(new TableHeaderCell { Text = "Denied", RowSpan = 2, Width = Unit.Pixel(71) });
            headerRow2.Cells.Add(new TableHeaderCell { Text = "NMI", RowSpan = 2, Width = Unit.Pixel(68) });
            headerRow2.Cells.Add(new TableHeaderCell { Text = "Process", RowSpan = 2, Width = Unit.Pixel(69) });

            // Claims Sub-Groups
            headerRow2.Cells.Add(new TableHeaderCell { Text = "Approved", ColumnSpan = 2, Width = Unit.Pixel(136) });
            TableHeaderCell cancelledCell = new TableHeaderCell { Text = "Cancelled", RowSpan = 2, Width = Unit.Pixel(70) };
            cancelledCell.Visible = false;
            headerRow2.Cells.Add(cancelledCell);

            headerRow2.Cells.Add(new TableHeaderCell { Text = "Denied", RowSpan = 2, Width = Unit.Pixel(69) });
            headerRow2.Cells.Add(new TableHeaderCell { Text = "NMI", RowSpan = 2, Width = Unit.Pixel(70) });
            headerRow2.Cells.Add(new TableHeaderCell { Text = "Process", RowSpan = 2, Width = Unit.Pixel(69) });

            gv.Controls[0].Controls.AddAt(1, headerRow2);

            // ===== Third Header Row: Details =====
            GridViewRow headerRow3 = new GridViewRow(2, 0, DataControlRowType.Header, DataControlRowState.Normal);

            // PreAuth Approved Details
            headerRow3.Cells.Add(new TableHeaderCell { Text = "Nos", Width = Unit.Pixel(67) });

            TableHeaderCell preAuthAmt = new TableHeaderCell { Text = "App Amt" };
            preAuthAmt.Width = Unit.Pixel(200);
            preAuthAmt.Style["width"] = "200px";
            preAuthAmt.HorizontalAlign = HorizontalAlign.Left;
            headerRow3.Cells.Add(preAuthAmt);

            // Claims Approved Details
            headerRow3.Cells.Add(new TableHeaderCell { Text = "Nos", Width = Unit.Pixel(67) });

            TableHeaderCell claimsAmt = new TableHeaderCell { Text = "App Amt (ACH)" };
            claimsAmt.Width = Unit.Pixel(200);
            claimsAmt.Style["width"] = "200px";
            claimsAmt.HorizontalAlign = HorizontalAlign.Left;
            headerRow3.Cells.Add(claimsAmt);

            gv.Controls[0].Controls.AddAt(2, headerRow3);
        }
    }




    private void ResetDropDowns()
    {
        ddlTpa.SelectedIndex = 0;
        ddlGovtPvt.SelectedIndex = 0;
        ddlPayerZone.SelectedIndex = 0;
        ddlHospital.SelectedIndex = 0;
        ddlpolicy.SelectedIndex = 0;
        txtFromDate.Text = "";
        txtToDate.Text = "";
    }


    private void ShowAlert(string message)
    {
        lblAlertMessage.InnerText = message;

        // Show the alert and overlay
        divAlert.Style["display"] = "block";
        divOverlay.Style["display"] = "block";

        // Register script to ensure panel updates inside UpdatePanel
        ScriptManager.RegisterStartupScript(this, this.GetType(), "ShowAlertModal", "", true);
    }


    protected void btnSearch_Click(object sender, EventArgs e)
    {
        try
        {
            string refNoPrefix = ddlpolicy.SelectedItem.Text;
            if (ddlpolicy.SelectedValue == "1")
            {
                ShowAlert("Please select a Policy Year");
                return;
            }

            string tpa = ddlTpa.SelectedValue;
            string govtPvt = ddlGovtPvt.SelectedValue;
            string payerZone = ddlPayerZone.SelectedValue;
            string hospital = ddlHospital.SelectedValue;
            string policyYear = ddlpolicy.SelectedValue;

            DateTime? fromDate = null, toDate = null;
            if (!string.IsNullOrEmpty(txtFromDate.Text))
                fromDate = DateTime.ParseExact(txtFromDate.Text, "dd-MM-yyyy", null);
            if (!string.IsNullOrEmpty(txtToDate.Text))
                toDate = DateTime.ParseExact(txtToDate.Text, "dd-MM-yyyy", null);

            if (fromDate.HasValue && toDate.HasValue && fromDate.Value > toDate.Value)
            {
                ShowAlert("From Date cannot be later than To Date.");
                return;
            }

            DataTable dt_date = ViewState["ReportYearData"] as DataTable;
            if (dt_date == null)
            {
                dt_date = objReportBAL.get_REPORT_YEAR_V1();
                ViewState["ReportYearData"] = dt_date;
            }

            DataRow[] rows = dt_date.Select("REFNOPREFIX = '" + refNoPrefix + "'");
            DateTime validFrom = DateTime.MinValue, validTo = DateTime.MinValue;

            if (rows.Length > 0)
            {
                validFrom = Convert.ToDateTime(rows[0]["FROMDATE"]);
                validTo = Convert.ToDateTime(rows[0]["TODATE"]);
                DateTime maxToDate = DateTime.Now.AddDays(-1);
                if (validTo > maxToDate) validTo = maxToDate;

                if (fromDate.HasValue && fromDate.Value < validFrom)
                {
                    ShowAlert("From Date cannot be earlier than " + validFrom.ToString("dd-MMM-yyyy"));
                    return;
                }

                if (toDate.HasValue && toDate.Value > validTo)
                {
                    ShowAlert("To Date cannot be later than " + validTo.ToString("dd-MMM-yyyy"));
                    return;
                }
            }

            // Dual-year mapping
            string policyyear2 = null;
            if (policyYear.Contains("14H")) policyyear2 = "14DH";
            else if (policyYear.Contains("13H")) policyyear2 = "13DH";
            else if (policyYear.Contains("12H")) policyyear2 = "12DH";
            else if (policyYear.Contains("KH")) policyyear2 = "KDH";

            // Get Data
            objReportBAL = new ReportBAL();
            DataTable dt = objReportBAL.getHospitalFilter(
                tpa, govtPvt, payerZone, hospital, policyYear, policyyear2,
                fromDate, toDate
            );

            // Build header text
            string fromStr = fromDate.HasValue ? fromDate.Value.ToString("dd-MMM-yyyy") :
                              rows.Length > 0 ? validFrom.ToString("dd-MMM-yyyy") : "Beginning";
            string toStr = toDate.HasValue ? toDate.Value.ToString("dd-MMM-yyyy") :
                            rows.Length > 0 ? validTo.ToString("dd-MMM-yyyy") : "Today";

            string tpaText = ddlTpa.SelectedIndex > 0 ? ddlTpa.SelectedItem.Text : "All TPA";
            string govtPvtText = ddlGovtPvt.SelectedIndex > 0 ? ddlGovtPvt.SelectedItem.Text : "Govt. & Pvt.";
            string payerZoneText = ddlPayerZone.SelectedIndex > 0 ? ddlPayerZone.SelectedItem.Text : "All Zones";
            string hospitalText = ddlHospital.SelectedIndex > 0 ? ddlHospital.SelectedItem.Text : "All Hospitals";

            h2Header.InnerText = string.Format(
                "Hospital Report | Policy Year: {0} | TPA: {1} | Type: {2} | Zone: {3} | Hospital: {4} | Period: {5} to {6}",
                refNoPrefix, tpaText, govtPvtText, payerZoneText, hospitalText, fromStr, toStr
            );

            if (dt.Rows.Count > 0)
            {
                if (dt.Rows.Count <= 50)
                {
                    // Show in Grid
                    BindGrid(gvSummary, dt);
                    tableview.Visible = true;
                    gvSummary.Visible = true;
                    btnexport.Visible = true;
                }
                else
                {
                    BindGrid(gvSummary, dt);
                    ShowAlert("Excel downloaded please check.");
                    // Direct export to Excel
                    ExportToExcel(dt); //  Call your existing export method
                }
            }
            else
            {
                tableview.Visible = false;
                gvSummary.Visible = false;
                btnexport.Visible = false;
                h2Header.InnerText = "No data found for selected filters.";
            }

            updMain.Update();
        }
        catch (Exception ex)
        {
            ShowAlert("Error: " + ex.Message);
        }
    }



    protected void gvSummary_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gvSummary.PageIndex = e.NewPageIndex;

        binddata();
    }





    private void ExportToExcel(DataTable dt)
    {
        try
        {
            if (dt.Columns.Contains("Claims_Cancelled_Nos"))
            {
                dt.Columns.Remove("Claims_Cancelled_Nos");
            }
            DataTable exportDt = new DataTable();
            foreach (DataControlField col in gvSummary.Columns)
            {
                BoundField bf = col as BoundField;
                if (bf != null && dt.Columns.Contains(bf.DataField)) // ✅ check exists
                {
                    exportDt.Columns.Add(bf.DataField);
                }
            }


            // Copy only the required data
            foreach (DataRow dr in dt.Rows)
            {
                DataRow newDr = exportDt.NewRow();
                foreach (DataColumn dc in exportDt.Columns)
                {
                    if (dt.Columns.Contains(dc.ColumnName)) // ✅ double-check safety
                    {
                        newDr[dc.ColumnName] = dr[dc.ColumnName];
                    }
                }
                exportDt.Rows.Add(newDr);
            }


            using (ExcelPackage pck = new ExcelPackage())
            {
                ExcelWorksheet ws = pck.Workbook.Worksheets.Add("Summary");

                // ======= Report Title =======
                string reportTitle = h2Header.InnerText.Trim(); // Get from your <h6>
                ws.Cells["A1"].Value = reportTitle;

                // Merge across all columns
                ws.Cells[1, 1, 1, exportDt.Columns.Count].Merge = true;

                // Style title
                ws.Cells[1, 1, 1, exportDt.Columns.Count].Style.Font.Bold = true;
                ws.Cells[1, 1, 1, exportDt.Columns.Count].Style.Font.Size = 16;
                ws.Cells[1, 1, 1, exportDt.Columns.Count].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[1, 1, 1, exportDt.Columns.Count].Style.VerticalAlignment = ExcelVerticalAlignment.Center;

                int startRow = 3; // your existing 3 header rows start here

                // ======= Header Rows (unchanged) =======
                ws.Cells["A2"].Value = "TPA"; ws.Cells["A2:A4"].Merge = true;

                ws.Cells["B2"].Value = "Govt./Pvt."; ws.Cells["B2:B4"].Merge = true;
                ws.Cells["C2"].Value = "Payer Zone"; ws.Cells["C2:C4"].Merge = true;
                ws.Cells["D2"].Value = "Hospital Name"; ws.Cells["D2:D4"].Merge = true;
                ws.Cells["E2"].Value = "Preauth Inward"; ws.Cells["E2:E4"].Merge = true;
                ws.Cells["F2:K2"].Merge = true; ws.Cells["F2"].Value = "PreAuth";
                ws.Cells["L2"].Value = "Claims Inward"; ws.Cells["L2:L4"].Merge = true;
                ws.Cells["M2:Q2"].Merge = true; ws.Cells["M2"].Value = "Claims";

                // Second Header Row
                ws.Cells["F3:G3"].Merge = true; ws.Cells["F3"].Value = "Approved";
                ws.Cells["H3"].Value = "Cancelled"; ws.Cells["H3:H4"].Merge = true;
                ws.Cells["I3"].Value = "Denied"; ws.Cells["I3:I4"].Merge = true;
                ws.Cells["J3"].Value = "NMI"; ws.Cells["J3:J4"].Merge = true;
                ws.Cells["K3"].Value = "Process"; ws.Cells["K3:K4"].Merge = true;

                ws.Cells["M3:N3"].Merge = true; ws.Cells["M3"].Value = "Approved";
                //ws.Cells["O3"].Value = "Cancelled"; ws.Cells["O3:O4"].Merge = true;
                ws.Cells["O3"].Value = "Denied"; ws.Cells["O3:O4"].Merge = true;
                ws.Cells["P3"].Value = "NMI"; ws.Cells["P3:P4"].Merge = true;
                ws.Cells["Q3"].Value = "Process"; ws.Cells["Q3:Q4"].Merge = true;

                // Third Header Row (Nos / Amt)
                ws.Cells["F4"].Value = "Nos";
                ws.Cells["G4"].Value = "App Amt";
                ws.Cells["M4"].Value = "Nos";
                ws.Cells["N4"].Value = "App Amt (ACH)";
                string[] headerRanges = new string[]
    {
    "A2:A4", "B2:B4", "C2:C4", "D2:D4", "E2:E4",
    "F2:K2", "F3:G3", "H3:H4", "I3:I4", "J3:J4", "K3:K4",
    "L2:L4",
    "M2", "M3:N3", "O3:O4", "P3:P4", "Q3:Q4",
    "F4", "G4", "M4", "N4"
    };

                // Apply background color, bold white font, center alignment, and borders
                foreach (var range in headerRanges)
                {
                    var cell = ws.Cells[range];
                    cell.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    cell.Style.Fill.BackgroundColor.SetColor(System.Drawing.ColorTranslator.FromHtml("#009688"));
                    cell.Style.Font.Bold = true;
                    cell.Style.Font.Color.SetColor(System.Drawing.Color.White);
                    cell.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                    cell.Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;

                    // Borders
                    cell.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    cell.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    cell.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    cell.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                }
                // ======= Load Data =======
                ws.Cells[startRow + 2, 1].LoadFromDataTable(exportDt, false); // data starts after title + 3 headers

                // ======= Column Widths & Alignment =======
                ws.Column(1).Width = 15; ws.Column(2).Width = 15;
                ws.Column(3).Width = 15; ws.Column(4).Width = 35;
                ws.Column(5).Width = 15; ws.Column(6).Width = 12;
                ws.Column(7).Width = 18; ws.Column(13).Width = 12;
                ws.Column(14).Width = 18; ws.Column(12).Width = 12;

                ws.Cells[2, 1, 4, exportDt.Columns.Count].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[2, 1, 4, exportDt.Columns.Count].Style.VerticalAlignment = ExcelVerticalAlignment.Center;

                ws.Column(7).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                ws.Column(14).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;

                // ======= Borders =======
                ws.Cells[2, 1, 4 + exportDt.Rows.Count, exportDt.Columns.Count].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                ws.Cells[2, 1, 4 + exportDt.Rows.Count, exportDt.Columns.Count].Style.Border.Left.Style = ExcelBorderStyle.Thin;
                ws.Cells[2, 1, 4 + exportDt.Rows.Count, exportDt.Columns.Count].Style.Border.Right.Style = ExcelBorderStyle.Thin;
                ws.Cells[2, 1, 4 + exportDt.Rows.Count, exportDt.Columns.Count].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                ws.Cells[2, 1, 4 + exportDt.Rows.Count, exportDt.Columns.Count].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                // ======= Export =======
                Response.Clear();
                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                Response.AddHeader("content-disposition", "attachment; filename=Hospital wise Report.xlsx");
                Response.BinaryWrite(pck.GetAsByteArray());
                Response.End();
            }
        }
        catch(Exception)
        {
            //ShowAlert("Error during export. Please try again.");
        }
    }




    protected void btnexport_Click(object sender, EventArgs e)
    {
        try
        {
            // Prepare data
            DataTable dt = new DataTable();
            if (ViewState["GVSummaryData"] != null)
            {
                 dt = ViewState["GVSummaryData"] as DataTable;
            }
            else
            {

                if (gvSummary.DataSource != null)
                {
                    dt = (DataTable)gvSummary.DataSource;
                }
                else
                {
                    binddata();
                    dt = (DataTable)gvSummary.DataSource;
                }
            }
            ExportToExcel(dt);
        }
        catch (Exception ex)
        {
            ShowAlert("Error during export. Please try again.");
        }
        // Create a new DataTable containing only the GridView columns
        //        DataTable exportDt = new DataTable();
        //        foreach (DataControlField col in gvSummary.Columns)
        //        {
        //            BoundField bf = col as BoundField;
        //            if (bf != null)
        //            {
        //                exportDt.Columns.Add(bf.DataField);
        //            }
        //        }

        //        // Copy only the required data
        //        foreach (DataRow dr in dt.Rows)
        //        {
        //            DataRow newDr = exportDt.NewRow();
        //            foreach (DataColumn dc in exportDt.Columns)
        //            {
        //                newDr[dc.ColumnName] = dr[dc.ColumnName];
        //            }
        //            exportDt.Rows.Add(newDr);
        //        }

        //        using (ExcelPackage pck = new ExcelPackage())
        //        {
        //            ExcelWorksheet ws = pck.Workbook.Worksheets.Add("Summary");

        //            // ======= Report Title =======
        //            string reportTitle = h2Header.InnerText.Trim(); // Get from your <h6>
        //            ws.Cells["A1"].Value = reportTitle;

        //            // Merge across all columns
        //            ws.Cells[1, 1, 1, exportDt.Columns.Count].Merge = true;

        //            // Style title
        //            ws.Cells[1, 1, 1, exportDt.Columns.Count].Style.Font.Bold = true;
        //            ws.Cells[1, 1, 1, exportDt.Columns.Count].Style.Font.Size = 16;
        //            ws.Cells[1, 1, 1, exportDt.Columns.Count].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
        //            ws.Cells[1, 1, 1, exportDt.Columns.Count].Style.VerticalAlignment = ExcelVerticalAlignment.Center;

        //            int startRow = 3; // your existing 3 header rows start here

        //            // ======= Header Rows (unchanged) =======
        //            ws.Cells["A2"].Value = "TPA"; ws.Cells["A2:A4"].Merge = true;

        //            ws.Cells["B2"].Value = "Govt./Pvt."; ws.Cells["B2:B4"].Merge = true;
        //            ws.Cells["C2"].Value = "Payer Zone"; ws.Cells["C2:C4"].Merge = true;
        //            ws.Cells["D2"].Value = "Hospital Name"; ws.Cells["D2:D4"].Merge = true;
        //            ws.Cells["E2"].Value = "Preauth Inward"; ws.Cells["E2:E4"].Merge = true;
        //            ws.Cells["F2:K2"].Merge = true; ws.Cells["F2"].Value = "PreAuth";
        //            ws.Cells["L2"].Value = "Claims Inward"; ws.Cells["L2:L4"].Merge = true;
        //            ws.Cells["M2:R2"].Merge = true; ws.Cells["M2"].Value = "Claims";

        //            // Second Header Row
        //            ws.Cells["F3:G3"].Merge = true; ws.Cells["F3"].Value = "Approved";
        //            ws.Cells["H3"].Value = "Cancelled"; ws.Cells["H3:H4"].Merge = true;
        //            ws.Cells["I3"].Value = "Denied"; ws.Cells["I3:I4"].Merge = true;
        //            ws.Cells["J3"].Value = "NMI"; ws.Cells["J3:J4"].Merge = true;
        //            ws.Cells["K3"].Value = "Process"; ws.Cells["K3:K4"].Merge = true;

        //            ws.Cells["M3:N3"].Merge = true; ws.Cells["M3"].Value = "Approved";
        //            ws.Cells["O3"].Value = "Cancelled"; ws.Cells["O3:O4"].Merge = true;
        //            ws.Cells["P3"].Value = "Denied"; ws.Cells["P3:P4"].Merge = true;
        //            ws.Cells["Q3"].Value = "NMI"; ws.Cells["Q3:Q4"].Merge = true;
        //            ws.Cells["R3"].Value = "Process"; ws.Cells["R3:R4"].Merge = true;

        //            // Third Header Row (Nos / Amt)
        //            ws.Cells["F4"].Value = "Nos";
        //            ws.Cells["G4"].Value = "App Amt";
        //            ws.Cells["M4"].Value = "Nos";
        //            ws.Cells["N4"].Value = "App Amt (ACH)";
        //            string[] headerRanges = new string[]
        //{
        //    "A2:A4", "B2:B4", "C2:C4", "D2:D4", "E2:E4",
        //    "F2:K2", "F3:G3", "H3:H4", "I3:I4", "J3:J4", "K3:K4",
        //    "L2:L4",
        //    "M2:R2", "M3:N3", "O3:O4", "P3:P4", "Q3:Q4", "R3:R4",
        //    "F4", "G4", "M4", "N4"
        //};

        //            // Apply background color, bold white font, center alignment, and borders
        //            foreach (var range in headerRanges)
        //            {
        //                var cell = ws.Cells[range];
        //                cell.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
        //                cell.Style.Fill.BackgroundColor.SetColor(System.Drawing.ColorTranslator.FromHtml("#009688"));
        //                cell.Style.Font.Bold = true;
        //                cell.Style.Font.Color.SetColor(System.Drawing.Color.White);
        //                cell.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
        //                cell.Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;

        //                // Borders
        //                cell.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
        //                cell.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
        //                cell.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
        //                cell.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
        //            }
        //            // ======= Load Data =======
        //            ws.Cells[startRow + 2, 1].LoadFromDataTable(exportDt, false); // data starts after title + 3 headers

        //            // ======= Column Widths & Alignment =======
        //            ws.Column(1).Width = 15; ws.Column(2).Width = 15;
        //            ws.Column(3).Width = 15; ws.Column(4).Width = 35;
        //            ws.Column(5).Width = 15; ws.Column(6).Width = 12;
        //            ws.Column(7).Width = 18; ws.Column(13).Width = 12;
        //            ws.Column(14).Width = 18; ws.Column(12).Width = 12;

        //            ws.Cells[2, 1, 4, exportDt.Columns.Count].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
        //            ws.Cells[2, 1, 4, exportDt.Columns.Count].Style.VerticalAlignment = ExcelVerticalAlignment.Center;

        //            ws.Column(7).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
        //            ws.Column(14).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;

        //            // ======= Borders =======
        //            ws.Cells[2, 1, 4 + exportDt.Rows.Count, exportDt.Columns.Count].Style.Border.BorderAround(ExcelBorderStyle.Thin);
        //            ws.Cells[2, 1, 4 + exportDt.Rows.Count, exportDt.Columns.Count].Style.Border.Left.Style = ExcelBorderStyle.Thin;
        //            ws.Cells[2, 1, 4 + exportDt.Rows.Count, exportDt.Columns.Count].Style.Border.Right.Style = ExcelBorderStyle.Thin;
        //            ws.Cells[2, 1, 4 + exportDt.Rows.Count, exportDt.Columns.Count].Style.Border.Top.Style = ExcelBorderStyle.Thin;
        //            ws.Cells[2, 1, 4 + exportDt.Rows.Count, exportDt.Columns.Count].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

        //            // ======= Export =======
        //            Response.Clear();
        //            Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
        //            Response.AddHeader("content-disposition", "attachment; filename=Hospital wise Report.xlsx");
        //            Response.BinaryWrite(pck.GetAsByteArray());
        //            Response.End();
        //        }

    }


    private void BindGrid(GridView grid, DataTable dt)
    {
        try
        {
            if (dt != null)
            {
                // Store in ViewState
                ViewState["GVSummaryData"] = dt;

                // Bind to GridView
                grid.DataSource = dt;
                grid.DataBind();
                tableview.Visible = true;
                gvSummary.Visible = true;
                btnexport.Visible = true;
            }
            else
            {
                // Clear GridView if null
                grid.DataSource = null;
                grid.DataBind();
            }
        }
        catch (Exception ex)
        {
            LogError("BindGrid: ", ex);
        }
    }


    private void LogError(string method, Exception ex)
    {
        System.Diagnostics.Trace.WriteLine(string.Format("{0} - Error in {1}: {2}", DateTime.Now.AddDays(-1), method, ex));
    }
}