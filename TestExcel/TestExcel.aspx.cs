using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Data.OleDb;
using System.IO;
using System.Text;

public partial class _TestExcel : System.Web.UI.Page 
{
  //  OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    string FilePath = "H:\\BACKUP2\\MisUploadFiles\\";
    protected void Page_Load(object sender, EventArgs e)
    {
        string strFile = "";
        string[] Sheet3Header = null;
        string[] Sheet4Header = null;
        string[] Sheet5Header = null;
        string[] Sheet6Header = null;      
        string xlssheetname = "";
        Excel.Application oXL;
        Excel._Workbook oWB=null;
        Excel._Worksheet oSheet;
        Excel.Range oRng;
            //try
            //{
            // oXL = new Excel.Application();
            // oWB = (Excel._Workbook)(oXL.Workbooks.Add(Excel.XlWBATemplate.xlWBATWorksheet));

            for (int MISType = 1; MISType <= 4; MISType++)
            {
                
                if (MISType == 1)
                {

                    xlssheetname = "Hospital&LocationMIS";
                    Sheet3Header = new string[] { "HOSPITAL NAME", "LOCATION", "Total No of Pre auth", "Total No of Pre auth approved", "Total No of Claims", "Total No of Claims approved" };

                }
                else if (MISType == 2)
                {
                    xlssheetname = "ZoneMIS";
                    Sheet4Header = new string[] { "ZONE", "Total No of Pre auth", "Total No of Pre auth approved", "Total No of Claims", "Total No of Claims approved", "Total Claims approved Amt" };
                }

                else if (MISType == 3)
                {
                    xlssheetname = "PackageMIS";
                    Sheet5Header = new string[] { "PACKAGE", "Total No of Pre auth", "Total No of Pre auth approved", "Total No of Claims", "Total No of Claims approved" };
                }
                else if (MISType == 4)
                {
                    xlssheetname = "ConsolidatedMIS";
                    Sheet6Header = new string[] { "DATE", "Total No of Pre auth", "Total No of Pre auth approved", "Total No of Pre auth approved Amt", "Total No of Claims", "Total No of Claims approved", "Total Claims approved Amt", "Total No Of Paid Claims", "Total No Of Paid Amt" };
                }

          
            strFile =  DateTime.Now.ToString("dd-MMM-yyyy") + "-.xls";
            string fpath = FilePath + strFile;
            oXL = new Excel.Application();
            oXL.DisplayAlerts = false;
            //if (!File.Exists(fpath))
            //{
            if (MISType == 1)
            {
                string sheetname = DateTime.Now.ToString("MMM yy");
                oWB = (Excel._Workbook)(oXL.Workbooks.Add(Excel.XlWBATemplate.xlWBATWorksheet));
                oSheet = (Excel._Worksheet)oWB.ActiveSheet;
                oSheet.Name = xlssheetname;
            }
            else
            {
               // oWB = oXL.Workbooks.Open(fpath, 0, false, 5, "", "", false, Microsoft.Office.Interop.Excel.XlPlatform.xlWindows, "", true, false, 0, true, false, false);
                oWB.Sheets.Add(Type.Missing, Type.Missing, 1, Type.Missing);
                oSheet = (Excel._Worksheet)oWB.ActiveSheet;
                oSheet.Name = xlssheetname;
            }
            oSheet.Cells[1, 1] = "radha";
            oSheet.Cells[2, 1] = MISType + " SUMMARY AS ON " + DateTime.Now.ToString("dd-MMM-yyyy");
            // oSheet.Cells.MergeArea
            if (MISType == 1)
            {
                for (int h = 0; h < Sheet3Header.Length; h++)
                {
                    oSheet.Cells[4, h + 1] = Sheet3Header[h];
                }
            }

            else if (MISType == 2)
            {
                for (int h = 0; h < Sheet4Header.Length; h++)
                {
                    oSheet.Cells[4, h + 1] = Sheet4Header[h];
                }
            }

            else if (MISType == 3)
            {
                for (int h = 0; h < Sheet5Header.Length; h++)
                {
                    oSheet.Cells[4, h + 1] = Sheet5Header[h];
                }
            }
            else if (MISType == 4)
            {
                for (int h = 0; h < Sheet6Header.Length; h++)
                {
                    oSheet.Cells[4, h + 1] = Sheet6Header[h];
                }
            }
            //details 

            oSheet.get_Range("C2", "C1000").NumberFormat = "@";
            oSheet.get_Range("D2", "D1000").NumberFormat = "@";
            int rowcount = 5;
            DataRow grow;
            //int totalcount = dt.Rows.Count;
            int TotalCreateCount = 0;

            int i = 0;
            //i = i + 1;

            //foreach (DataRow dr in dt.Rows)
            //{
                if (MISType == 1)
                {
                    oSheet.Cells[rowcount, i + 1] = "1";
                    oSheet.Cells[rowcount, i + 2] = "1";
                    oSheet.Cells[rowcount, i + 3] = "1";
                    oSheet.Cells[rowcount, i + 4] = "1";
                    oSheet.Cells[rowcount, i + 5] = "1";
                    oSheet.Cells[rowcount, i + 6] = "1";
                }
                else if (MISType == 2)
                {
                    oSheet.Cells[rowcount, i + 1] = "1";
                    oSheet.Cells[rowcount, i + 2] = "1";
                    oSheet.Cells[rowcount, i + 3] = "1";
                    oSheet.Cells[rowcount, i + 4] = "1";
                    oSheet.Cells[rowcount, i + 5] = "1";
                    oSheet.Cells[rowcount, i + 6] = "1";
                }

                else if (MISType == 3)
                {
                    oSheet.Cells[rowcount, i + 1] = "1";
                    oSheet.Cells[rowcount, i + 2] = "1";
                    oSheet.Cells[rowcount, i + 3] = "1";
                    oSheet.Cells[rowcount, i + 4] = "1";
                    oSheet.Cells[rowcount, i + 5] = "1";
                }
                else if (MISType == 4)
                {
                    oSheet.Cells[rowcount, i + 1] = "1";
                    oSheet.Cells[rowcount, i + 2] = "1";
                    oSheet.Cells[rowcount, i + 3] = "1";
                    oSheet.Cells[rowcount, i + 4] = "1";
                    oSheet.Cells[rowcount, i + 5] = "1";
                    oSheet.Cells[rowcount, i + 6] = "1";
                    oSheet.Cells[rowcount, i + 7] = "1";
                    oSheet.Cells[rowcount, i + 8] = "1";
                    oSheet.Cells[rowcount, i + 9] = "1";
                }
                rowcount++;
            //}

            oSheet.get_Range("A1", "Z1").Font.Bold = true;
            oSheet.get_Range("A2", "Z2").Font.Bold = true;
            oSheet.get_Range("A4", "Z4").Font.Bold = true;
            oSheet.get_Range("A1", "Z1").Font.Size = 15;
            oSheet.get_Range("A2", "Z2").Font.Size = 15;
            oSheet.get_Range("A4", "Z4").Font.Size = 11;
            oSheet.get_Range("A1", "f1").Merge(oSheet.Cells[1, 6]);
            oSheet.get_Range("A2", "f2").Merge(oSheet.Cells[1, 6]);

            oRng = oSheet.get_Range("A2", "Z2");
            oRng.EntireColumn.AutoFit();

         
            //FilePath = FilePath + strFile;

            string strBody = DataTable2ExcelString();

            // Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            //Response.AppendHeader("Content-disposition", "attachment; filename=SpecialMISReport.xls");
            // Response.Write(strBody);            
        }
       // oWB.SaveAs(FilePath + strFile, Excel.XlFileFormat.xlWorkbookNormal, null, null, false, false, Excel.XlSaveAsAccessMode.xlExclusive, false, false, null, null, null);
        oWB.SaveCopyAs(FilePath + strFile);

        //System.Runtime.InteropServices.Marshal.ReleaseComObject(oRng);
        //System.Runtime.InteropServices.Marshal.ReleaseComObject(oSheet);
        //oSheet = null;
        //oWB.Close(null, null, null);
        //System.Runtime.InteropServices.Marshal.ReleaseComObject(oWB);
        //oWB = null;
        //oXL.Workbooks.Close();
        //oXL.Application.Quit();
        //System.Runtime.InteropServices.Marshal.ReleaseComObject(oXL);
        //oXL = null;
    }

    public string DataTable2ExcelString()
    {
        StringBuilder sbTop = new StringBuilder();
        sbTop.Append("<html xmlns:o=\"urn:schemas-microsoft-com:office:office\" xmlns:x=\"urn:schemas-microsoft-com:office:excel\" ");//excel sheet line
        sbTop.Append("<xml><x:ExcelWorkbook><x:ExcelWorksheets><x:ExcelWorksheet><x:Name></x:Name><x:WorksheetOptions>");
        sbTop.Append("<x:ProtectStructure>False</x:ProtectStructure><x:ProtectWindows>False</x:ProtectWindows></x:ExcelWorkbook></xml>");
        sbTop.Append("<![endif]--></head><body><table>");
        string bottom = "</table></body></html>";
        StringBuilder sb = new StringBuilder();
        //Header
        sb.Append("<tr>");

        sb.Append("<td><b>rk</b></td>");

        sb.Append("</tr><br/>");
        sb.Append("<tr>");

        sb.Append("<td><b> srk</b></td>");

        sb.Append("</tr>");

        string SSxml = sbTop.ToString() + sb.ToString() + bottom;
        return SSxml;
    }

}
