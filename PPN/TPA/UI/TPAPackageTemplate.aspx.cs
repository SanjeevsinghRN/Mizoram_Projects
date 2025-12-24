using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using Excel;
using System.Windows.Forms;
using System.Configuration;
using System.Text;


public partial class PPN_TPA_UI_TPAEFT : System.Web.UI.Page
{
    #region PRIVATE VARIABLES
    Excel.Application exclApp;
    PackageBAL objPackageBAL = null;
    PPNClaimResetTrailBO objPPNClaimResetTrailBO = new PPNClaimResetTrailBO();
    string SaveLocation="";
    int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);
    #endregion

    #region EVENT FUNCTIONS

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["userid"] == null)
            {
                Response.Redirect("~/hConnect/LoginPPN.aspx");
            }
            MessageLBL.Text = "";

            if (IsPostBack)
            {
                if (Request.Form["hid_f"] == "1")
                {
                    if (DeleteExistingTemplate())
                    {
                        SaveLocation = Session["Excellocation"].ToString();
                        InsertPackageTemplate(SaveLocation);
                        MessageLBL.Text = "New Package Rate Template has been Uploaded";
                        Request.Form["hid_f"].Replace("1", "0");
                    }
                }
                else
                {
                    MessageLBL.Text = "Existing Template";
                }
            }
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
        }
    }

    protected void UploadBTN_Click(object sender, EventArgs e)
    {
        //RegularExpressionValidator1.Enabled = false;
        string providercode = "";
        string payercode = Session["entitycode"].ToString();

        string excelFileName = "";

        string SaveLocationDir = ConfigurationManager.AppSettings["pgfilelocation"] + @"\";
        try
        {
            if (FileUpload1.HasFile)
            {
                if ((FileUpload1.PostedFile.ContentLength > 0) && (FileUpload1.PostedFile.ContentLength < UploadFileMaxSize))
                {
                    excelFileName = System.IO.Path.GetFileName(FileUpload1.PostedFile.FileName);
                    SaveLocation = SaveLocationDir + excelFileName;
                    Session["Excellocation"] = SaveLocation;
                    FileUpload1.PostedFile.SaveAs(SaveLocation);
                    if (ValidateExcelTemplate(SaveLocation))
                    {
                        if (CheckTemplateExists())
                        {
                            if (InsertPackageTemplate(SaveLocation))
                            {
                                MessageLBL.Text = "Package Rate Excel Template has been Uploaded";
                                ShowUploadedExcelSheetInfo();
                            }
                        }
                    }
                }
                else
                {
                    MessageLBL.Text = "File Size should be less than 4MB !";
                }
            }
            else
            {
                MessageLBL.Text = "Please Select the Template!";
            }
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
        }
    }

    protected void View_template_Click(object sender, EventArgs e)
    {
        try
        {
            ShowUploadedExcelSheetInfo();
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
        }
    }

    protected void btnDOwnload_Click(object sender, EventArgs e)
    {       
        string payercode = Session["entitycode"].ToString();
        System.Data.DataTable soDt = new System.Data.DataTable();
        System.Data.DataTable oDt = new System.Data.DataTable();
        objPackageBAL = new PackageBAL();
        try
        {            
            soDt = objPackageBAL.GetUploadedExcelSheetInfo(payercode);            
            oDt = soDt.Copy();
            oDt.Columns.Add("NO");
            oDt.Columns["NO"].ColumnName = "Sl.No";  
            oDt.Columns["procedurecode"].ColumnName = "PROCEDURECODE";
            oDt.Columns["procedure_description"].ColumnName = "Name Of Investigation / Treatment Procedure";
             
            string strBody = DataTable2ExcelString(oDt);
            Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            Response.AppendHeader("Content-disposition", "attachment; filename=PackageTemplate.xls");
            Response.Write(strBody);

          // DGToExcel(oDt);
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
        }

    }

 
    #endregion

    #region PRIVATE METHODS
    
    private string GetExcelSheetName(string excelLocation)
    {
       
        string sheetName = "";
        if (File.Exists(excelLocation))
        {
            exclApp = new Excel.ApplicationClass();
            Workbook workBook = exclApp.Workbooks.Open(excelLocation,
                                        0,
                                        true,
                                        5,
                                        "",
                                        "",
                                        true,
                                        Excel.XlPlatform.xlWindows,
                                        "\t",
                                        false,
                                        false,
                                        0,
                                        true,
                                        1,
                                        0);

            Excel.Sheets sheets = exclApp.Worksheets;

            foreach (Worksheet sheet in sheets)
            {
                sheetName = sheet.Name;
                break;
            }

            System.Runtime.InteropServices.Marshal.ReleaseComObject(sheets);
            sheets = null;

            workBook.Close(false, false, false);
            System.Runtime.InteropServices.Marshal.ReleaseComObject(workBook);
            workBook = null;

            exclApp.Workbooks.Close();
            
            exclApp.Quit();
            System.Runtime.InteropServices.Marshal.ReleaseComObject(exclApp);
            exclApp = null;           
        }
        else
        {
            MessageLBL.Text = "The Excel file has been removed or renamed";
        }
        return sheetName;
    }

    private bool InsertPackageTemplate(string excelFileLocation)
    {
        objPackageBAL = new PackageBAL();
        try
        {
            string excelSheetName = "Sheet1";//The Uploaded Excel Sheet Name should be Sheet1
            //string excelSheetName = GetExcelSheetName(excelFileLocation);
            string payercode = Session["entitycode"].ToString();
            objPackageBAL.InsertExcelTemplate(excelFileLocation, payercode);
            return true;
        }
        catch (Exception ex)
        {
            return false;
        }
        finally
        {
            objPackageBAL = null;
        }
    }

    protected void ShowUploadedExcelSheetInfo()
    {
        System.Data.DataTable oDt = null;
        objPackageBAL = new PackageBAL();
        try
        {
            oDt = new System.Data.DataTable();
            string payercode = Session["entitycode"].ToString();
            oDt = objPackageBAL.GetUploadedExcelSheetInfo(payercode);
            GridViewUploadPaymentFileListing.DataSource = oDt;
            GridViewUploadPaymentFileListing.DataBind();

            if (oDt.Rows.Count < 1)
            {
                MessageLBL.Text = "Template Does Not Exist !";
            }
            GridViewUploadPaymentFileListing.DataSource = oDt;
            GridViewUploadPaymentFileListing.DataBind();
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be an Exception !!" + ex.Message;
        }
        finally
        {
            objPackageBAL = null;
            if (oDt != null) oDt.Dispose();
        }
    }   

    private bool CheckTemplateExists()
    {
        bool retvalue = false;
        double Result = 0;
        string payercode = Session["entitycode"].ToString();
        objPackageBAL = new PackageBAL();
        try
        {
            string option = "";

            Result = objPackageBAL.GetTemplateAlreadyExist(payercode);
            if (Result > 0)
            {
                MsgBox1.confirm("Template Already Exist.! Do You Want to Replace It with New Template?", "hid_f");
                ShowUploadedExcelSheetInfo();
            }
            else
            {
                retvalue = true;
            }
            return retvalue;
        }
        catch (Exception ex)
        {
            return false;
        }
        finally
        {
            objPackageBAL = null;
        }
    }

    private bool ValidateExcelTemplate(string excelFileLocation)
    {
        System.Data.DataTable ExcelTemplateDt = new System.Data.DataTable();
        objPackageBAL = new PackageBAL();
        try
        {
            ExcelTemplateDt = objPackageBAL.GetValidatedExcelTemplate(excelFileLocation);
            int Excel_MaxRowsize = Convert.ToInt32(ConfigurationManager.AppSettings["PackageRateMaxRowSize"]);
            int Excel_MinCol_Size = Convert.ToInt32(ConfigurationManager.AppSettings["PackageRateMinColumnSize"]);
            int Excel_MaxCol_Size = Convert.ToInt32(ConfigurationManager.AppSettings["PackageRateMaxColumnSize"]);

            if ((ExcelTemplateDt.Rows.Count > Excel_MaxRowsize) || (ExcelTemplateDt.Columns.Count > Excel_MaxCol_Size) || (ExcelTemplateDt.Columns.Count < Excel_MinCol_Size))
            {
                MessageLBL.Text = "Invalid Excel File !";
                return false;
            }
            else
            {
                return true;
            }
        }
        catch (Exception ex)
        {
            return false;
        }
        finally
        {
            objPackageBAL = null;
            if (ExcelTemplateDt != null) ExcelTemplateDt.Dispose();
            
        }
    }

    private bool DeleteExistingTemplate()
    {        
        string payercode = Session["entitycode"].ToString();
        objPackageBAL = new PackageBAL();
        try
        {
            objPackageBAL.DeleteExistingTemplate(payercode);
            return true;
        }
        catch (Exception e)
        {
            return false;
        }
        finally
        {
            objPackageBAL = null;
        }
    }

    public string DataTable2ExcelString(System.Data.DataTable oDt)
    {
        StringBuilder sbTop = new StringBuilder();
        sbTop.Append("<html xmlns:o=\"urn:schemas-microsoft-com:office:office\" xmlns:x=\"urn:schemas-microsoft-com:office:excel\" ");//excel sheet line
        sbTop.Append("<xml><x:ExcelWorkbook><x:ExcelWorksheets><x:ExcelWorksheet><x:Name>Sheet1</x:Name><x:WorksheetOptions>");
        sbTop.Append("<x:ProtectStructure>False</x:ProtectStructure><x:ProtectWindows>False</x:ProtectWindows></x:ExcelWorkbook></xml>");
        sbTop.Append("<![endif]--></head><body><table>");
        string bottom = "</table></body></html>";
        StringBuilder sb = new StringBuilder();
        //Header
        sb.Append("<tr style='font-weight:bold'>");
        for (int i = 0; i < oDt.Columns.Count; i++)
        {
            sb.Append("<td>" + oDt.Columns[i].ColumnName + "</td>");
        }
        sb.Append("</tr>");
        //Items
        for (int x = 0; x < oDt.Rows.Count; x++)
        {
            if (x % 2 == 0)
            {
                //sb.Append("<tr style='background-color:#e0e4ee'>");
                sb.Append("<tr>");
            }
            else
            {
                sb.Append("<tr>");
            }
            for (int i = 0; i < oDt.Columns.Count; i++)
            {
                sb.Append("<td>" + oDt.Rows[x][i] + "</td>");
            }
            sb.Append("</tr>");
        }
        string SSxml = sbTop.ToString() + sb.ToString() + bottom;
        return SSxml;
    }

    public void DGToExcel(System.Data.DataTable slDt)
    {
        ApplicationClass excel = new ApplicationClass();
        Workbook wBook;
        Worksheet wSheet;
        wBook = excel.Workbooks.Add(System.Reflection.Missing.Value);
        wSheet = (Worksheet)wBook.ActiveSheet;
        System.Data.DataTable dt = slDt;
        System.Data.DataColumn dc = new DataColumn();
        int colIndex = 0;
        int rowIndex = 0;
        foreach (DataColumn dcol in dt.Columns)
        {
            colIndex = colIndex + 1;
            excel.Cells[1, colIndex] = dcol.ColumnName;
        }
        foreach (DataRow drow in dt.Rows)
        {
            rowIndex = rowIndex + 1;
            colIndex = 0;
            foreach (DataColumn dcol in dt.Columns)
            {
                colIndex = colIndex + 1;
                excel.Cells[rowIndex + 1, colIndex] = drow[dcol.ColumnName];
            }
        }
        wSheet.Columns.AutoFit();
        string StrNewFolder = ConfigurationManager.AppSettings["pgfilelocation"] + "\\";
        String strFileName = StrNewFolder + "PackageTemplate.xls"; // Server File Path Where you want to save excel file.
        Boolean blnFileOpen = false;
        try
        {
            System.IO.FileStream fileTemp = File.OpenWrite(strFileName);
            fileTemp.Close();
        }
        catch
        {
            blnFileOpen = false;
        }
        if (System.IO.File.Exists(strFileName))
        {
            System.IO.File.Delete(strFileName);
        }
        Range oRng;
        wBook.SaveAs(strFileName, XlFileFormat.xlWorkbookNormal, System.Reflection.Missing.Value, System.Reflection.Missing.Value, false, false, XlSaveAsAccessMode.xlShared, XlSaveConflictResolution.xlLocalSessionChanges, false, System.Reflection.Missing.Value, System.Reflection.Missing.Value, false);
        oRng = wSheet.get_Range("A1", "P1");
        oRng.EntireColumn.AutoFit();
        Response.AppendHeader("content-disposition", "attachment; filename=PackageTemplate.xls");
        Response.ContentType = "Application/msexcel";
        Response.WriteFile(strFileName);
        Response.End();

        // System.Runtime.InteropServices.Marshal.ReleaseComObject(oRng);
        System.Runtime.InteropServices.Marshal.ReleaseComObject(wSheet);
        wSheet = null;
        wBook.Close(null, null, null);
        System.Runtime.InteropServices.Marshal.ReleaseComObject(wBook);
        wBook = null;
        excel.Workbooks.Close();
        excel.Application.Quit();
        System.Runtime.InteropServices.Marshal.ReleaseComObject(excel);
        excel.Quit();
        excel = null;      

    } 
    #endregion
}