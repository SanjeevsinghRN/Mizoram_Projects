using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Dashboard_PrevVsCurrent : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            ReportDAL obj = new ReportDAL();
            DataTable dt = null;
            dt = obj.get_PrevVsCurrentReport(DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd"));
            try
            {
                if (ddlreports.SelectedValue== "P")
                {
                    gvPreauth.DataSource = dt;
                    gvPreauth.DataBind();
                    divpreauth.Attributes.Add("style", "Display:block");

                    // bind ddl_zone from same dt
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        // Bind ddl_zone from distinct PAYER ZONE
                        DataView dv = new DataView(dt);
                        DataTable distinctZones = dv.ToTable(true, "PAYERZONE");

                        ddl_zone.DataSource = distinctZones;
                        ddl_zone.DataTextField = "PAYERZONE";
                        ddl_zone.DataValueField = "PAYERZONE";
                        ddl_zone.DataBind();

                        ddl_zone.Items.Insert(0, new ListItem("-- Select Zone --", ""));

                        Session["PrevVsCurrentReport"] = dt;

                        


                        if (!string.IsNullOrEmpty(txtDate.Text))
                        {
                            DateTime selectedDate = DateTime.Parse(txtDate.Text);
                            lblHeading.Text = "Preauth - as on : " + selectedDate.ToString("dd-MMM-yyyy");
                        }
                        else
                        {
                            // fallback if no date selected
                            lblHeading.Text = "Preauth - as on : " + DateTime.Now.ToString("dd-MMM-yyyy");
                        }

                        // lblHeading.Text = "Preauth - as on : "+  txtDate.ToString("dd/MM/yyyy");


                    }
                }

                if (ddlreports.SelectedValue == "C")
                {
                    grdclaim.DataSource = dt;
                    grdclaim.DataBind();
                    Divclaim.Attributes.Add("style", "Display:block");

                    // bind ddl_zone from same dt
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        // Bind ddl_zone from distinct PAYER ZONE
                        DataView dv = new DataView(dt);
                        DataTable distinctZones = dv.ToTable(true, "payerzone");

                        ddl_zone.DataSource = distinctZones;
                        ddl_zone.DataTextField = "payerzone";
                        ddl_zone.DataValueField = "payerzone";
                        ddl_zone.DataBind();

                        ddl_zone.Items.Insert(0, new ListItem("-- Select Zone --", ""));

                        Session["PrevVsCurrentReport"] = dt;

                        if (!string.IsNullOrEmpty(txtDate.Text))
                        {
                            DateTime selectedDate = DateTime.Parse(txtDate.Text);
                            lblHeading.Text = "Claims - as on : " + selectedDate.ToString("dd-MMM-yyyy");
                        }
                        else
                        {
                            // fallback if no date selected
                            lblHeading.Text = "Claims - as on : " + DateTime.Now.ToString("dd-MMM-yyyy");
                        }
                        //lblHeading.Text = "Claims - as on : " + DateTime.Now.AddDays(-1).ToString("dd/MM/yyyy");

                    }
                }


                // Set default date to yesterday
                txtDate.Text = DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd");
            }
            catch (Exception ex)
            {
            }
        }
    }

  

    protected void gvPreauth_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            GridView gv = (GridView)sender;

            // ----- First Header Row -----
            GridViewRow headerRow = new GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Insert);

            TableCell cell = new TableCell();
            cell.RowSpan = 3;
            cell.Text = "Payer Zone";
            cell.CssClass = "custom-header";
            headerRow.Cells.Add(cell);

            DateTime selectedDate;
            DateTime lastYearDate;

            // Try to parse the date from txtDate (always yyyy-MM-dd for TextMode="Date")
            if (!string.IsNullOrEmpty(txtDate.Text) && DateTime.TryParse(txtDate.Text, out selectedDate))
            {
                // Subtract one year (or use AddDays(-365) if you want exactly 365 days ago)
                lastYearDate = selectedDate.AddYears(-1);
            }
            else
            {
                // Fallback if txtDate is empty/invalid → use today's -1 year
                lastYearDate = DateTime.Now.AddYears(-1);
                // If empty or invalid, use sysdate - 1
                selectedDate = DateTime.Now.AddDays(-1);
            }

            // Preauth Previous Year
            cell = new TableCell();
            cell.ColumnSpan = 5;
            cell.Text = "Preauth Previous year: as on "+ lastYearDate.ToString("dd-MMM-yyyy");
            cell.CssClass = "custom-header";
            headerRow.Cells.Add(cell);

            // Preauth Current Year
            cell = new TableCell();
            cell.ColumnSpan = 5; 
            cell.Text = "Preauth Current year: as on "+selectedDate.ToString("dd-MMM-yyyy");
            cell.CssClass = "custom-header";
            headerRow.Cells.Add(cell);

            // Comparison
            cell = new TableCell();
            cell.ColumnSpan = 5;
            cell.Text = "Comparison - Increase/Decrease (%)";
            headerRow.Cells.Add(cell);
            cell.CssClass = "custom-header";
            gv.Controls[0].Controls.AddAt(0, headerRow);
            GridViewRow headerRow1 = new GridViewRow(1, 0, DataControlRowType.Header, DataControlRowState.Insert);
            TableCell cell1 = new TableCell();
            cell1.RowSpan = 2;
            cell1.Text = "Preauth Submitted";
            headerRow1.Cells.Add(cell1);
            cell1.CssClass = "custom-header";
            TableCell cell2 = new TableCell();
            cell2.ColumnSpan = 2;
            cell2.Text = "Approved";
            cell2.CssClass = "custom-header";
            headerRow1.Cells.Add(cell2);

            TableCell cell3 = new TableCell();
            cell3.ColumnSpan = 2;
            cell3.Text = "Denied";
            cell3.CssClass = "custom-header";
            headerRow1.Cells.Add(cell3);

            TableCell cell4 = new TableCell();
            cell4.RowSpan = 2;
            cell4.Text = "Preauth Submitted";
            cell4.CssClass = "custom-header";
            headerRow1.Cells.Add(cell4);

            TableCell cell5 = new TableCell();
            cell5.ColumnSpan = 2;
            cell5.Text = "Approved";
            cell5.CssClass = "custom-header";
            headerRow1.Cells.Add(cell5);

            TableCell cell6 = new TableCell();
            cell6.ColumnSpan = 2;
            cell6.Text = "Denied";
            cell6.CssClass = "custom-header";
            headerRow1.Cells.Add(cell6);

            TableCell cell7 = new TableCell();
            cell7.RowSpan = 2;
            cell7.Text = "Preauth Submitted";
            cell7.CssClass = "custom-header";
            headerRow1.Cells.Add(cell7);

            TableCell cell8 = new TableCell();
            cell8.ColumnSpan = 2;
            cell8.Text = "Approved";
            cell8.CssClass = "custom-header";
            headerRow1.Cells.Add(cell8);

            TableCell cell9 = new TableCell();
            cell9.ColumnSpan = 2;
            cell9.Text = "Denied";
            cell9.CssClass = "custom-header";
            headerRow1.Cells.Add(cell9);

            gv.Controls[0].Controls.AddAt(1, headerRow1);
            // ----- Second Header Row (Sub columns) -----
            GridViewRow subHeader = new GridViewRow(2, 0, DataControlRowType.Header, DataControlRowState.Insert);

            // Previous Year sub headers
                        
            subHeader.Cells.Add(new TableHeaderCell { Text = " Nos" });
            subHeader.Cells.Add(new TableHeaderCell { Text = " Amt" });
            subHeader.Cells.Add(new TableHeaderCell { Text = " Nos" });
            subHeader.Cells.Add(new TableHeaderCell { Text = " Amt" });

            // Current Year sub headers
          
            subHeader.Cells.Add(new TableHeaderCell { Text = " Nos" });
            subHeader.Cells.Add(new TableHeaderCell { Text = " Amt" });
            subHeader.Cells.Add(new TableHeaderCell { Text = " Nos" });
            subHeader.Cells.Add(new TableHeaderCell { Text = " Amt" });

            // Comparison sub headers
            subHeader.Cells.Add(new TableHeaderCell { Text = " Nos" });
            subHeader.Cells.Add(new TableHeaderCell { Text = " Amt" });
            subHeader.Cells.Add(new TableHeaderCell { Text = " Nos" });
            subHeader.Cells.Add(new TableHeaderCell { Text = " Amt" });
            subHeader.CssClass = "custom-header";
            gv.Controls[0].Controls.AddAt(2, subHeader);
        }
    }

    protected void grdclaim_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            GridView gv = (GridView)sender;

            // ----- First Header Row -----
            GridViewRow headerRow = new GridViewRow(0, 0, DataControlRowType.Header, DataControlRowState.Insert);

            TableCell cell = new TableCell();
            cell.RowSpan = 3;
            cell.Text = "Payer Zone";
            cell.CssClass = "custom-header";
            headerRow.Cells.Add(cell);

            DateTime selectedDate;
            DateTime lastYearDate;

            // Try to parse the date from txtDate (always yyyy-MM-dd for TextMode="Date")
            if (!string.IsNullOrEmpty(txtDate.Text) && DateTime.TryParse(txtDate.Text, out selectedDate))
            {
                // Subtract one year (or use AddDays(-365) if you want exactly 365 days ago)
                lastYearDate = selectedDate.AddYears(-1);
            }
            else
            {
                // Fallback if txtDate is empty/invalid → use today's -1 year
                lastYearDate = DateTime.Now.AddYears(-1);
                selectedDate = DateTime.Now.AddDays(-1);
            }


            // Preauth Previous Year
            cell = new TableCell();
            cell.ColumnSpan = 5;
            cell.Text = "Claims Previous year: as on "+ lastYearDate.ToString("dd/MM/yyyy");
            cell.CssClass = "custom-header";
            headerRow.Cells.Add(cell);

            cell = new TableCell();
            cell.RowSpan = 3;
            cell.Text = "Settlement ratio (%)(Approved No. / Submitted No.)";
            headerRow.Cells.Add(cell);
            cell.CssClass = "custom-header";
            // Preauth Current Year
            cell = new TableCell();
            cell.ColumnSpan = 5;
            cell.Text = "Claims Current year: as on " + selectedDate.ToString("dd/MM/yyyy");
            cell.CssClass = "custom-header";
            headerRow.Cells.Add(cell);

            cell = new TableCell();
            cell.RowSpan = 3;
            cell.Text = "Settlement ratio (%)(Approved No. / Submitted No.)";
            headerRow.Cells.Add(cell);
            cell.CssClass = "custom-header";

            // Comparison
            cell = new TableCell();
            cell.ColumnSpan = 5;
            cell.Text = "Comparison - Increase/Decrease (%)";
            headerRow.Cells.Add(cell);
            cell.CssClass = "custom-header";
            gv.Controls[0].Controls.AddAt(0, headerRow);
            GridViewRow headerRow1 = new GridViewRow(1, 0, DataControlRowType.Header, DataControlRowState.Insert);
            TableCell cell1 = new TableCell();
            cell1.RowSpan = 2;
            cell1.Text = "Claims Submitted";
            headerRow1.Cells.Add(cell1);
            cell1.CssClass = "custom-header";
           
            TableCell cell2 = new TableCell();
            cell2.ColumnSpan = 2;
            cell2.Text = "Approved";
            cell2.CssClass = "custom-header";
            headerRow1.Cells.Add(cell2);

            TableCell cell3 = new TableCell();
            cell3.ColumnSpan = 2;
            cell3.Text = "Denied";
            cell3.CssClass = "custom-header";
            headerRow1.Cells.Add(cell3);

            

            TableCell cell4 = new TableCell();
            cell4.RowSpan = 2;
            cell4.Text = "Claims Submitted";
            cell4.CssClass = "custom-header";
            headerRow1.Cells.Add(cell4);

            TableCell cell5 = new TableCell();
            cell5.ColumnSpan = 2;
            cell5.Text = "Approved";
            cell5.CssClass = "custom-header";
            headerRow1.Cells.Add(cell5);

            TableCell cell6 = new TableCell();
            cell6.ColumnSpan = 2;
            cell6.Text = "Denied";
            cell6.CssClass = "custom-header";
            headerRow1.Cells.Add(cell6);

            

            TableCell cell7 = new TableCell();
            cell7.RowSpan = 2;
            cell7.Text = "Claims Submitted";
            cell7.CssClass = "custom-header";
            headerRow1.Cells.Add(cell7);

            TableCell cell8 = new TableCell();
            cell8.ColumnSpan = 2;
            cell8.Text = "Approved";
            cell8.CssClass = "custom-header";
            headerRow1.Cells.Add(cell8);

            TableCell cell9 = new TableCell();
            cell9.ColumnSpan = 2;
            cell9.Text = "Denied";
            cell9.CssClass = "custom-header";
            headerRow1.Cells.Add(cell9);

            gv.Controls[0].Controls.AddAt(1, headerRow1);
            // ----- Second Header Row (Sub columns) -----
            GridViewRow subHeader = new GridViewRow(2, 0, DataControlRowType.Header, DataControlRowState.Insert);

            // Previous Year sub headers

            subHeader.Cells.Add(new TableHeaderCell { Text = " Nos" });
            subHeader.Cells.Add(new TableHeaderCell { Text = " Amt" });
            subHeader.Cells.Add(new TableHeaderCell { Text = " Nos" });
            subHeader.Cells.Add(new TableHeaderCell { Text = " Amt" });

            // Current Year sub headers

            subHeader.Cells.Add(new TableHeaderCell { Text = " Nos" });
            subHeader.Cells.Add(new TableHeaderCell { Text = " Amt" });
            subHeader.Cells.Add(new TableHeaderCell { Text = " Nos" });
            subHeader.Cells.Add(new TableHeaderCell { Text = " Amt" });

            // Comparison sub headers
            subHeader.Cells.Add(new TableHeaderCell { Text = " Nos" });
            subHeader.Cells.Add(new TableHeaderCell { Text = " Amt" });
            subHeader.Cells.Add(new TableHeaderCell { Text = " Nos" });
            subHeader.Cells.Add(new TableHeaderCell { Text = " Amt" });
            subHeader.CssClass = "custom-header";
            gv.Controls[0].Controls.AddAt(2, subHeader);
        }
    }

    protected void ddlreports_SelectedIndexChanged(object sender, EventArgs e)
    {
        ReportDAL obj = new ReportDAL();
        DataTable dt = null;
        if (ddlreports.SelectedValue == "P")
        {
            dt = obj.get_PrevVsCurrentReport(txtDate.Text);
            Session["PrevVsCurrentReport"] = dt;
            gvPreauth.DataSource = dt;
            gvPreauth.DataBind();
            divpreauth.Attributes.Add("style", "Display:block");
            //ldlreport.Text = "Preauth";
            Divclaim.Attributes.Add("style", "Display:none");
            lblHeading.Text = "Preauth - as on : " + DateTime.Now.AddDays(-1).ToString("dd-MMM-yyyy");
        }
        else if (ddlreports.SelectedValue == "C")
        {
            dt = obj.get_PrevVsCurrentReport_Claim(txtDate.Text);
            Session["PrevVsCurrentReport"] = dt;
            grdclaim.DataSource = dt;
            grdclaim.DataBind();
            Divclaim.Attributes.Add("style", "Display:block");
            //ldlreport.Text = "Claims";
            divpreauth.Attributes.Add("style", "Display:none");
            lblHeading.Text = "Claims - as on : " + DateTime.Now.AddDays(-1).ToString("dd-MMM-yyyy");
        }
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
    private void ExportTableToExcel(Control table, string fileName)
    {
        Response.ClearContent();
        Response.Buffer = true;
        Response.AddHeader("content-disposition", "attachment; filename=" + fileName);
        Response.ContentType = "application/vnd.ms-excel";
        Response.Charset = "";

        using (StringWriter sw = new StringWriter())
        {
            HtmlTextWriter htw = new HtmlTextWriter(sw);
            table.RenderControl(htw);
            Response.Output.Write(sw.ToString());
            Response.Flush();
            Response.End();
        }
    }
    public override void VerifyRenderingInServerForm(Control control)
    {
        // Required for ASP.NET export
    }
    protected void btnexport_Click(object sender, EventArgs e)
    {
        try
        {
            ReportDAL obj = new ReportDAL();
            DataTable dt = null;
            if (ddlreports.SelectedValue == "P")
            {
                ExportTableToExcel(gvPreauth, "PreauthREPORT.xls");

            }
            else if (ddlreports.SelectedValue == "C")
            {
                ExportTableToExcel(grdclaim, "ClaimREPORT.xls");

            }
          

            //Excel.Application xlApp = new Excel.Application();
            //if (xlApp == null)
            //{
            //    Response.Write("Excel is not properly installed!");
            //    return;
            //}

            //Excel.Workbook xlWorkBook = xlApp.Workbooks.Add(Type.Missing);
            //Excel.Worksheet xlWorkSheet = (Excel.Worksheet)xlWorkBook.Sheets[1];
            //xlWorkSheet.Name = "ICR Report";

            //// Title Row
            //xlWorkSheet.Cells[1, 1] = "TNCMCHIS-14H Period ICR as on 20-05-2025 (Without PMJAY)";
            //Excel.Range titleRange = xlWorkSheet.Range[xlWorkSheet.Cells[1, 1], xlWorkSheet.Cells[1, dt.Columns.Count]];
            //titleRange.Merge();
            //titleRange.Font.Bold = true;
            //titleRange.Font.Size = 14;
            //titleRange.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;

            //// Column Headers
            //for (int i = 0; i < dt.Columns.Count; i++)
            //{
            //    xlWorkSheet.Cells[3, i + 1] = dt.Columns[i].ColumnName;
            //    Excel.Range headerCell = (Excel.Range)xlWorkSheet.Cells[3, i + 1];
            //    headerCell.Font.Bold = true;
            //    headerCell.Interior.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.LightGray);
            //    headerCell.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
            //}

            //// Data Rows
            //for (int i = 0; i < dt.Rows.Count; i++)
            //{
            //    for (int j = 0; j < dt.Columns.Count; j++)
            //    {
            //        xlWorkSheet.Cells[i + 4, j + 1] = dt.Rows[i][j];
            //    }
            //}

            //// Auto-fit columns
            //xlWorkSheet.Columns.AutoFit();

            //// Save Excel file to temp location
            //string filePath = Server.MapPath("~/PrevVsCurrent.xlsx");
            //xlWorkBook.SaveAs(filePath);
            //xlWorkBook.Close();
            //xlApp.Quit();

            //// Release COM objects
            //ReleaseObject(xlWorkSheet);
            //ReleaseObject(xlWorkBook);
            //ReleaseObject(xlApp);

            //// Download the file
            //Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            //Response.AppendHeader("Content-Disposition", "attachment; filename=PrevVsCurrent.xlsx");
            //Response.TransmitFile(filePath);
            //Response.End();
        }

        catch (Exception ex)
        {

        }
    }

    protected void ddl_zone_SelectedIndexChanged(object sender, EventArgs e)
    {
        DataTable dt = Session["PrevVsCurrentReport"] as DataTable;
        if (dt != null)
        {

            string selectedZone = ddl_zone.SelectedValue;
            DataView dv = new DataView(dt);

            if (!string.IsNullOrEmpty(selectedZone) && ddlreports.SelectedValue == "P")
            {
                dv.RowFilter = "[PAYERZONE] = '" + selectedZone.Replace("'", "''") + "'";
                gvPreauth.DataSource = dv;
                gvPreauth.DataBind();
            }
            if (!string.IsNullOrEmpty(selectedZone) && ddlreports.SelectedValue == "C")
            {
                dv.RowFilter = "[Payerzone] = '" + selectedZone.Replace("'", "''") + "'";
                grdclaim.DataSource = dv;
                grdclaim.DataBind();
            }

            
           
        }

    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        try
        {
            ReportDAL obj = new ReportDAL();
            DataTable dt = null;
            if (ddlreports.SelectedValue == "P")
            {
                dt = obj.get_PrevVsCurrentReport(txtDate.Text);
                Session["PrevVsCurrentReport"] = dt;
                gvPreauth.DataSource = dt;
                gvPreauth.DataBind();
                divpreauth.Attributes.Add("style", "Display:block");
                //ldlreport.Text = "Preauth";
                Divclaim.Attributes.Add("style", "Display:none");
                lblHeading.Text = "Preauth - as on : " + DateTime.Now.AddDays(-1).ToString("dd-MMM-yyyy");
            }
            else if (ddlreports.SelectedValue == "C")
            {
                dt = obj.get_PrevVsCurrentReport_Claim(txtDate.Text);
                Session["PrevVsCurrentReport"] = dt;
                grdclaim.DataSource = dt;
                grdclaim.DataBind();
                Divclaim.Attributes.Add("style", "Display:block");
                //ldlreport.Text = "Claims";
                divpreauth.Attributes.Add("style", "Display:none");
                lblHeading.Text = "Claims - as on : " + DateTime.Now.AddDays(-1).ToString("dd-MMM-yyyy");
            }

        }
        catch
        {

        }
    }

    
}