/*'**************************************************************************************************************************************************************
'   File Name        : OP_TPAPackageTemplate.aspx.cs
'   Author Name      : Santhosh 
'   Date of creation : 09/07/2012
'   Summary          : OP_TPAPackageTemplate  Page
'   Revision History
'   Date                Changed By              Summary
 * 
 * 
'-------------------------------------------------------------------------------------------------------------------------------------------------------------
'   [date changed]      [name]                  [summary of change made. You can place the
'   Issue number if change is made against any
'   Issue else place a summary of change made.]
*   
*
* * *************************************************************************************************************************************************************/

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

public partial class OP_PPN_OP_TPAPackageTemplate : System.Web.UI.Page
{
    #region PRIVATE VARIABLES

    Excel.Application exclApp;
    OPPackageBAL objOPPackageBAL = null;
    string SaveLocation = "";
    int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region EVENT FUNCTIONS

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
                MessageLBL.Text = "";

                if (IsPostBack)
                {
                    if (Request.Form["hid_f"] == "1")
                    {
                        if (DeleteExistingTemplate())
                        {
                            SaveLocation = Convert.ToString(Session["Excellocation"]);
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
        string providercode = "";
        string payercode =  Convert.ToString(Session["entitycode"]);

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

    protected void btnDOwnload_Click(object sender, EventArgs e)
    {
        string payercode = Convert.ToString(Session["entitycode"]);
        System.Data.DataTable soDt = new System.Data.DataTable();
        System.Data.DataTable oDt = new System.Data.DataTable();
        objOPPackageBAL = new OPPackageBAL();
        try
        {
            soDt = objOPPackageBAL.GetUploadedExcelSheetInfo(payercode);
            oDt = soDt.Copy();
            oDt.Columns.Add("NO");
            oDt.Columns["NO"].ColumnName = "Sl.No";
            oDt.Columns["procedure_code"].ColumnName = "PROCEDURECODE";
            oDt.Columns["procedure_description"].ColumnName = "Name of Investigation / Treatment Procedure";
            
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

    #endregion

    #region PRIVATE METHODS

    private bool DeleteExistingTemplate()
    {
        string payercode = Convert.ToString(Session["entitycode"]);
        objOPPackageBAL = new OPPackageBAL();
        try
        {
            objOPPackageBAL.DeleteExistingTemplate(payercode);
            return true;
        }
        catch (Exception e)
        {
            return false;
        }
        finally
        {
            objOPPackageBAL = null;
        }
    }

    private bool InsertPackageTemplate(string excelFileLocation)
    {
        objOPPackageBAL = new OPPackageBAL();
        try
        {
            string userid = Convert.ToString(Session["userid"]);
            string excelSheetName = "Sheet1";//The Uploaded Excel Sheet Name should be Sheet1
            //string excelSheetName = GetExcelSheetName(excelFileLocation);
            string payercode = Convert.ToString(Session["entitycode"]);
            objOPPackageBAL.InsertExcelTemplate(excelFileLocation, payercode, userid);
            return true;
        }
        catch (Exception ex)
        {
            return false;
        }
        finally
        {
            objOPPackageBAL = null;
        }
    }

    private bool ValidateExcelTemplate(string excelFileLocation)
    {
        System.Data.DataTable ExcelTemplateDt = new System.Data.DataTable();
        objOPPackageBAL = new OPPackageBAL();
        try
        {
            ExcelTemplateDt = objOPPackageBAL.GetValidatedExcelTemplate(excelFileLocation);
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
            objOPPackageBAL = null;
            if (ExcelTemplateDt != null) ExcelTemplateDt.Dispose();

        }
    }

    private bool CheckTemplateExists()
    {
        bool retvalue = false;
        double Result = 0;
        string payercode = Convert.ToString(Session["entitycode"]);
        objOPPackageBAL = new OPPackageBAL();
        try
        {
            string option = "";

            Result = objOPPackageBAL.GetTemplateAlreadyExist(payercode);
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
            objOPPackageBAL = null;
        }
    }

    protected void ShowUploadedExcelSheetInfo()
    {
        System.Data.DataTable oDt = null;
        objOPPackageBAL = new OPPackageBAL();
        try
        {
            oDt = new System.Data.DataTable();
            string payercode = Convert.ToString(Session["entitycode"]);
            oDt = objOPPackageBAL.GetUploadedExcelSheetInfo(payercode);
            if (oDt.Rows.Count > 0)
            {
                GridViewUploadPaymentFileListing.DataSource = oDt;
                GridViewUploadPaymentFileListing.DataBind();
            }
            else
            {
                GridViewUploadPaymentFileListing.DataSource = "";
                GridViewUploadPaymentFileListing.DataBind();
                MessageLBL.Text = "Template Does Not Exist !!";
            }
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be an Exception !!" + ex.Message;
        }
        finally
        {
            objOPPackageBAL = null;
            if (oDt != null) oDt.Dispose();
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

    #endregion
}
