using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.IO;
using System.Data.OleDb;
using Excel;
using System.Text;
using System.Globalization;
using System.Web.UI.WebControls;
using System.Web.UI;
using System.Collections.Generic;
using System.Reflection;

public partial class CGHS_InwardCasesUpload : System.Web.UI.Page
{   
    #region PRIVATE FIELDS
    int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    DownloadBAL fBAL = new DownloadBAL();
    UnZipFile objUnZipFile = new UnZipFile();
    ClaimsBAL objclaimsBAL = null;
    #endregion

    #region EVENT METHODS

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            MessageLBL.Text = "";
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
                if (!IsPostBack)
                {
                                      
                }
            }
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be Network Exception. Please inform the IT Team. " + ex.Message; ;
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be an Exception. Please inform the IT Team. " + ex.Message;
        }
    }
    #endregion

    #region Upload
    protected void UploadBTN_Click(object sender, EventArgs e)
    {
        objclaimsBAL = new ClaimsBAL();
        try
        {
            if (Session["userid"] == null)
            {
                Response.Redirect(logoutUrlSession);
            }
            else if (Session["entitycode"] == null)
            {
                Response.Redirect(logoutUrl);
            }
            else
            {
                string entitycode = Convert.ToString(Session["entitycode"]);
                string userid = Convert.ToString(Session["userid"]);
                string pmjayDateFormat = "yyyy-MM-dd HH:mm:ss";
                string trnDate = DateTime.Now.ToString(pmjayDateFormat);

                System.Data.DataTable DBTemplateDt = new System.Data.DataTable();
                DBTemplateDt = getTemplate();


                if (DBTemplateDt != null)
                {
                    #region IF TEMPLATE COLUMN EXISTS

                    if (FileUpload1.HasFile)
                    {
                        if ((FileUpload1.PostedFile.ContentLength > 0) && (FileUpload1.PostedFile.ContentLength < UploadFileMaxSize))
                        {
                            string extension = System.IO.Path.GetExtension(FileUpload1.PostedFile.FileName);

                            #region CHECK EXCEL FILE EXTENSION
                            if (extension.ToLower().Equals(".xlsx"))
                            {
                                string SaveLocation = fBAL.getUploadPath("CLAIMS");
                                string strFilename = System.IO.Path.GetFileName(FileUpload1.PostedFile.FileName);
                                strFilename = objUnZipFile.ReplaceSpecialCharacters(strFilename);
                                string filename = "INWARDCASES_" + entitycode + "_" + DateTime.Now.ToString("yyyyMMddhhmmssffffff") + "_" + strFilename;
                                SaveLocation = SaveLocation + filename;
                                FileUpload1.PostedFile.SaveAs(SaveLocation);

                                if (File.Exists(SaveLocation))
                                {
                                    try
                                    {
                                        #region CHECK "SHEET1" EXIST IN EXCEL

                                        Microsoft.Office.Interop.Excel.Workbook oWB = null;
                                        Microsoft.Office.Interop.Excel.Application oXL = new Microsoft.Office.Interop.Excel.Application();
                                        oWB = oXL.Workbooks.Open(SaveLocation, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value);

                                        foreach (Microsoft.Office.Interop.Excel.Worksheet oSheet in oWB.Sheets)
                                        {
                                            if (oSheet.Name.ToLower() == "sheet1")
                                            {
                                                System.Data.DataTable ExcelDt = new System.Data.DataTable();
                                                try
                                                {
                                                    ExcelDt = getDataFromExcel(oSheet);

                                                    System.Data.DataSet dsVal =  objclaimsBAL.InwardCasesValidate(entitycode, "OP", ExcelDt);
                                                    GridRefNo.DataSource = dsVal.Tables[0];
                                                    GridRefNo.DataBind();
                                                    GridInward.DataSource = dsVal.Tables[1];
                                                    GridInward.DataBind();

                                                    GridRefNo.Visible = false;
                                                    GridInward.Visible = false;

                                                    if (dsVal.Tables[0].Rows.Count > 0)
                                                    {
                                                        GridRefNo.Visible = true;          
                                                        MessageLBL.Text = "The below cases are not RTPCR Package/Not yet Preauth submitted by DMO/ EFT created. Please check below Ref No.";
                                                        return;
                                                    }
                                                    
                                                    if (dsVal.Tables[1].Rows.Count > 0)
                                                    {
                                                        GridInward.Visible = true;
                                                        MessageLBL.Text = "The below cases are already uploaded. Please check.";
                                                        return;
                                                    }

                                                    if (dsVal.Tables[0].Rows.Count == 0 && dsVal.Tables[0].Rows.Count == 0)
                                                    {                                                       
                                                        objclaimsBAL.InwardCasesUpload(entitycode, "OP", filename, userid, trnDate, ExcelDt);
                                                        MessageLBL.Text = "Uploaded successfully";
                                                    }
                                                }
                                                catch (Exception ex)
                                                {
                                                    MessageLBL.Text = ex.ToString();
                                                    return;
                                                }
                                                break;
                                            }
                                            else
                                            {
                                                MessageLBL.Text = "Sheet name should be 'Sheet1'. Please correct it and try again.";
                                                break;
                                            }
                                        }
                                        oWB.Close();
                                        oXL.Quit();
                                        #endregion

                                    }
                                    catch (HttpException ex)
                                    {
                                        MessageLBL.Text = "There seems to be problem in Network Connectivity. Please try again. " + ex.Message;
                                    }
                                    catch (Exception ex)
                                    {
                                        MessageLBL.Text = "There seems to be an exception." + ex.Message;
                                    }
                                }
                                else
                                {
                                    MessageLBL.Text = "Excel File Does not Exist.";
                                }
                            }
                            else
                            {
                                MessageLBL.Text = "Only .xlsx files are Allowed.";
                            }
                            #endregion

                        }
                        else
                        {
                            MessageLBL.Text = "Excel File size is too large...Upload a File of size less than 4 MB.";
                        }
                    }
                    #endregion
                }
                else
                {
                    MessageLBL.Text = "Template Not Found.";
                }
            }
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be network problem. Please try again. " + ex.ToString();
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be an exception. " + ex.ToString();
        }
        finally
        {
            objclaimsBAL = null;
        }
    }
    #endregion

    #region Get Data From Excel
    private System.Data.DataTable getDataFromExcel(Microsoft.Office.Interop.Excel.Worksheet oSheet)
    {
        System.Data.DataTable dt = new System.Data.DataTable(oSheet.Name);
        dt.Columns.Add("REFNO", System.Type.GetType("System.String"));
        dt.Columns.Add("REMARKS", System.Type.GetType("System.String"));

        Microsoft.Office.Interop.Excel.Range oRng = null;
        if (oSheet.Name.ToLower() == "sheet1")
        {
            int iValue = oSheet.UsedRange.Cells.Rows.Count;
            for (int i = 2; i <= iValue; i++)
            {
                DataRow dr = dt.NewRow();
                oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 1];
                string strValue = oRng.Text.ToString();
                dr["REFNO"] = strValue;

                oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 2];
                string strRemarks = oRng.Text.ToString();
                dr["REMARKS"] = strRemarks;

                dt.Rows.Add(dr);
            }
        }

        return dt;
    }

    #endregion
    #region Generate Template
    private System.Data.DataTable getTemplate()
    {
        System.Data.DataTable dt = new System.Data.DataTable("Sheet1");
        try
        {
            DataColumn dc1 = new DataColumn("REFNO");
            dt.Columns.Add(dc1);

            DataColumn dc2 = new DataColumn("REMARKS");
            dt.Columns.Add(dc2);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }
    protected void btnDownloadTemp_Click(object sender, EventArgs e)
    {
        try
        {

            System.Data.DataTable dt = getTemplate();

            string strBody = new HelperBAL().DataTable2ExcelString(dt);
            Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            Response.AppendHeader("Content-disposition", "attachment; filename=DeleteExpenses_Template.xlsx");
            Response.Write(strBody);
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be network problem. Please try again. " + ex.ToString();
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be an exception. " + ex.ToString();
        }

    }
    #endregion


}
