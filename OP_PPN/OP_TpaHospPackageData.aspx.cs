/*'**************************************************************************************************************************************************************
'   File Name        : OP_TpaHospPackageData.aspx
'   Author Name      : Santhosh 
'   Date of creation : 12/07/2012
'   Summary          : OP_TpaHospPackageData  Page
'   Revision History
'   Date                Changed By              Summary
 * 
 * 
'-------------------------------------------------------------------------------------------------------------------------------------------------------------
'   [date changed]      [name]                  [summary of change made. You can place the
'                                               Issue number if change is made against any
'                                               Issue else place a summary of change made.]
*   
*   22/10/2012           Santhosh                 Worked on paging. 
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

public partial class OP_PPN_OP_TpaHospPackageData : System.Web.UI.Page
{
    #region PRIVATE VARIABLES
    Excel.Application exclApp;
    OPPackageBAL objOPPackageBAL = null;
    HelperUI objHelperUI = null;
    int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);
    int Excel_MaxRowsize = Convert.ToInt32(ConfigurationManager.AppSettings["PackageRateMaxRowSize"]);
    int Excel_MinCol_Size = Convert.ToInt32(ConfigurationManager.AppSettings["PackageRateMinColumnSize"]);
    int Excel_MaxCol_Size = Convert.ToInt32(ConfigurationManager.AppSettings["PackageRateMaxColumnSize"]);
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    int Uploadinmb = 0;
    int CacheExp = 15;
    string optionstr = "";
    int upload_filelength = Convert.ToInt32(ConfigurationManager.AppSettings["upload_filelength"]); // Added by karthi 04/05/2016
    string decPayername = null;
    string decProvidername = null;
    string decProvidercode = null;
    string decentitycode = null;
    #endregion

    #region EVENT METHODS

    protected void Page_Load(object sender, EventArgs e)
    {
        objOPPackageBAL = new OPPackageBAL();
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
                if (Request.QueryString["Payername"] != null)
                {
                    decPayername = QueryStringModule.DecryptParam("Payername", Request.QueryString["Payername"]);
                }
                if (Request.QueryString["Providername"] != null)
                {
                    decProvidername = QueryStringModule.DecryptParam("Providername", Request.QueryString["Providername"]);
                }
                if (Request.QueryString["Providercode"] != null)
                {
                    decProvidercode = QueryStringModule.DecryptParam("Providercode", Request.QueryString["Providercode"]);
                }
                if (Request.QueryString["entitycode"] != null)
                {
                    decentitycode = QueryStringModule.DecryptParam("entitycode", Request.QueryString["entitycode"]);
                }
               
                Uploadinmb = ((UploadFileMaxSize / 1024) / 1024);
                string userrole = Convert.ToString(Session["userrole"]);
                string entitytype = Convert.ToString(Session["entitytype"]);
                if (entitytype == "D" || entitytype == "H")
                {
                    string payername = "";
                    if(decPayername != null)
                    {
                        payername = Convert.ToString(decPayername);
                    }
                    LblHeaderName.Text = "Package Rates By Payer : " + payername;
                    TR_PackageSearch.Visible = true;
                    GridViewUploadPaymentFileListing.Columns[6].Visible = false;
                }
                else if (entitytype == "T")
                {
                    string providername = "";
                    if (decProvidername != null)
                    {
                        providername = Convert.ToString(decProvidername);
                    }
                    LblHeaderName.Text = "Package Rates for Provider : " + providername;
                    TR_PackageUpload.Visible = true;
                    TR_PackageUpdate.Visible = true;
                    PackageRateTable.Visible = false;
                }
                BtnSave.Visible = false;
                BTN_Cancel.Visible = false;
                PackageRateTable.Visible = false;
                PackageRateGW.Attributes.Add("OnKeyPress", "javascript:return FloatingPointNoValidate();");
                PackageRateP.Attributes.Add("OnKeyPress", "javascript:return FloatingPointNoValidate();");
                PackageRateSP.Attributes.Add("OnKeyPress", "javascript:return FloatingPointNoValidate();");
                if (!IsPostBack)
                {
                    if ((decProvidercode != null) && (decProvidername != null) && (decentitycode != null))
                    {
                        GridViewUploadPaymentFileListing.Columns[6].Visible = false;
                        TR_PackageSearch.Visible = true;
                        TR_PackageUpload.Visible = false;
                    }
                    string provider = decProvidercode.ToString();
                    ViewState["providecode"] = provider;
                    string payercode =Convert.ToString(Session["entitycode"]);
                    string providername = decProvidername.ToString();
                    string cachekey = "";
                    //if (Cache[cachekey] == null)
                    //{
                    //ShowUploadedExcelSheetInfo();
                    if (entitytype.Equals("D") || entitytype.Equals("H"))
                    {
                        provider = Convert.ToString(Session["entitycode"]);
                        payercode = decProvidername.ToString();
                        cachekey = payercode + provider + "_OP_PR";
                        objOPPackageBAL.CreatePackageRateCache(payercode, provider);
                    }
                    else if (entitytype.Equals("T"))
                    {
                        cachekey = payercode + provider + "_OP_PR";
                        objOPPackageBAL.CreatePackageRateCache(payercode, provider);
                    }
                    
                    
                    // }

                    System.Data.DataTable prData = (System.Data.DataTable)Cache[cachekey];
                    Session["Exceldt"] = prData;
                    if (prData.Rows.Count > 0)
                    {
                        GridViewUploadPaymentFileListing.DataSource = (System.Data.DataTable)Cache[cachekey];
                        GridViewUploadPaymentFileListing.DataBind();
                    }
                    else
                    {
                        FileUpload1.Visible = false;
                        UploadBTN.Visible = false;
                        MessageLBL.Text = "Package Rate is Not Available !";
                    }
                }
                if (userrole.Equals("Hospital Power User Viewer"))
                {
                    TR_PackageSearch.Visible = false;
                    TR_PackageUpload.Visible = false;
                    GridViewUploadPaymentFileListing.Columns[6].Visible = false;
                }
            }
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team.";
        }
    }

    protected void BtnSearch_Click(object sender, EventArgs e)
    {
        string provider = "";
        string payercode = "";
        HelperBAL objHelperBAL = new HelperBAL();
        MessageLBL.Text = "";
        string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
        try
        {
            if (Textsearch.Text.Trim().Length <3)
            {
                MessageLBL.Text = "Please Enter min 3 characters in search.";
                return;
            }
            if (Textsearch.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(Textsearch.Text.Trim()))
            {
                MessageLBL.Text = specialCharError + " in Search.";
                return;
            }
            objOPPackageBAL = new OPPackageBAL();
            if ((decProvidercode != null) && (decProvidername != null) && (decentitycode != null))
            {
                GridViewUploadPaymentFileListing.Columns[6].Visible = false;
                TR_PackageSearch.Visible = true;
                TR_PackageUpload.Visible = false;
                provider = Convert.ToString(decProvidercode);
                payercode = Convert.ToString(decentitycode);
            }
            else
            {
                provider = Convert.ToString(Session["entitycode"]);
                payercode = decProvidername.ToString();
            }
            
            string cachekey = payercode + provider + "_OP_PR";
            if (Cache[cachekey] == null)
            {
                objOPPackageBAL.CreatePackageRateCache(payercode, provider);
            }
            System.Data.DataTable dt = (System.Data.DataTable)Cache[cachekey];
            string searchString = Textsearch.Text.Trim();
            if (searchString.Contains("'"))
            {
                searchString = searchString.Replace("'", "''");
            }
            string strSearchkey = "procedure_description like '%" + searchString + "%'";

            if (searchString.Length > 0)
            {
                System.Data.DataTable newdt = new System.Data.DataTable();
                newdt = dt.Clone();
                DataRow[] dr = dt.Select(strSearchkey);
                foreach (DataRow row in dr)
                {
                    newdt.ImportRow(row);
                }
                // Session["Btnoption"] = "search";
                Cache.Insert(optionstr, "search", null, DateTime.Now.AddMinutes(3), TimeSpan.Zero);
                cachekey = Session.SessionID + "_OP_PRSearch";
                Cache.Insert(cachekey, newdt, null, DateTime.Now.AddMinutes(3), TimeSpan.Zero);
                GridViewUploadPaymentFileListing.DataSource = newdt;
                GridViewUploadPaymentFileListing.DataBind();
                if (newdt.Rows.Count < 1)
                {
                    MessageLBL.Text = "No Data Found !!";
                }
            }
            else
            {
                //Session["Btnoption"] = "default";
                Cache.Insert(optionstr, "default", null, DateTime.Now.AddMinutes(3), TimeSpan.Zero);
                GridViewUploadPaymentFileListing.DataSource = dt;
                GridViewUploadPaymentFileListing.DataBind();
            }
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team.";
        }
    }

    protected void UploadBTN_Click(object sender, EventArgs e)
    {
        try
        {
            string excelFileName = "";
            string SaveLocationDir = ConfigurationManager.AppSettings["pgfilelocation"] + @"\";
            string providername = decProvidername.ToString();
            if (FileUpload1.HasFile)
            {
                UnZipFile objUnZipFile = new UnZipFile();
                if (FileUpload1.PostedFile.FileName.Length > upload_filelength)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The fileName " + FileUpload1.PostedFile.FileName + " length should be less than or equal to " + upload_filelength + ". Please rename and upload... ');", true);
                    return;
                }
                if ((FileUpload1.PostedFile.ContentLength > 0) && (FileUpload1.PostedFile.ContentLength < UploadFileMaxSize))
                {
                    string fileExt = System.IO.Path.GetExtension(FileUpload1.PostedFile.FileName);
                    if (!(fileExt.ToLower().Equals(".xls") || fileExt.ToLower().Equals(".csv")))
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Only xls or csv File Format is Allowed. Please check file " + FileUpload1.PostedFile.FileName + ".');", true);
                        return;
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('File cannot be uploaded...Size should be less than " + Uploadinmb + " MB.');", true);
                    return;
                }
                if ((FileUpload1.PostedFile.ContentLength > 0) && (FileUpload1.PostedFile.ContentLength < UploadFileMaxSize))
                {
                    excelFileName = System.IO.Path.GetFileName(FileUpload1.PostedFile.FileName);
                    
                    excelFileName = objUnZipFile.ReplaceSpecialCharacters(excelFileName);
                    if (CheckForExtension(excelFileName))
                    {
                        string SaveLocation = SaveLocationDir + excelFileName;
                        FileUpload1.PostedFile.SaveAs(SaveLocation);
                        if (ValidateExcelFile(SaveLocation))
                        {
                            InsertPackageData(SaveLocation);
                            ShowUploadedExcelSheetInfo();
                            MessageLBL.Text = "New Package For " + providername + " has been Uploaded.";
                        }
                    }
                }
                else
                {
                    MessageLBL.Text = "File Size should be less than " + Uploadinmb + "MB.";
                }
            }
            else
            {
                MessageLBL.Text = "Please select the file to upload.";
            }
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team.";
        }
    }
    
    protected void BtnSave_Click(object sender, EventArgs e)
    {
        objOPPackageBAL = new OPPackageBAL();
        try
        {
            string updatequery = "";
            string Rate_General = PackageRateGW.Text.Trim();
            if (Rate_General.Length < 1)
            {
                Rate_General = "0";
            }
            string Rate_SemiPvt = PackageRateSP.Text.Trim();
            if (Rate_SemiPvt.Length < 1)
            {
                Rate_SemiPvt = "0";
            }
            
            string Rate_Pvt = PackageRateP.Text.Trim();
            if (Rate_Pvt.Length < 1)
            {
                Rate_Pvt = "0";
            }
           
            string payercode = Convert.ToString(Session["entitycode"]);
            string userid = Convert.ToString(Session["userid"]);
            string providercode = decProvidercode.ToString();
            string procedurecode = ViewState["procedurecode"].ToString().Trim();
            string tablename = "";
            
            objOPPackageBAL.UpdateTPAPackageData(payercode, providercode, Rate_General, Rate_SemiPvt, Rate_Pvt, procedurecode,userid);
            MessageLBL.Text = "Package Rate of Procedure ' " + ViewState["Procedurename"].ToString() + " ' Updated.";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be an Exception." + ex.Message;
        }
        finally
        {
            PackageRateGW.Text = "";
            PackageRateSP.Text = "";
            PackageRateP.Text = "";
            ProcedureLBL.Text = "";
            BtnSave.Visible = false;
            BTN_Cancel.Visible = false;
            PackageRateTable.Visible = false;
            ShowUploadedExcelSheetInfo();
        }
    }

    protected void GridViewUploadPaymentFileListing_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            BtnSave.Visible = true;
            BTN_Cancel.Visible = true;
            PackageRateTable.Visible = true;
            ProcedureLBL.Text = GridViewUploadPaymentFileListing.SelectedRow.Cells[0].Text;
            PackageRateGW.Text = GridViewUploadPaymentFileListing.SelectedRow.Cells[1].Text.Replace("&nbsp;", "");
            PackageRateSP.Text = GridViewUploadPaymentFileListing.SelectedRow.Cells[2].Text.Replace("&nbsp;", "");
            PackageRateP.Text = GridViewUploadPaymentFileListing.SelectedRow.Cells[3].Text.Replace("&nbsp;", "");

            ViewState["procedurecode"] = GridViewUploadPaymentFileListing.SelectedDataKey.Value.ToString();
            ViewState["Procedurename"] = GridViewUploadPaymentFileListing.SelectedRow.Cells[0].Text;
            ViewState["selectRowIndex"] = GridViewUploadPaymentFileListing.SelectedDataKey.Value.ToString().Substring(1);
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team.";
        }
    }

    protected void GridViewUploadPaymentFileListing_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        objOPPackageBAL = new OPPackageBAL();
        string payercode = "";
        string provider = "";
        try
        {
            string entitytype = Convert.ToString(Session["entitytype"]);
            if (entitytype.Equals("T"))
            {
                payercode = Convert.ToString(Session["entitycode"]);
                provider = Convert.ToString(decProvidercode);
            }
            else if (entitytype.Equals("D") || entitytype.Equals("H"))
            {
                provider = Convert.ToString(Session["entitycode"]);
                payercode = decProvidername.ToString();
            }
            string cachekey = payercode + provider + "_OP_PR";
            
            if (Cache[cachekey] == null)
            {
                objOPPackageBAL.CreatePackageRateCache(payercode, provider);
            }
            GridViewUploadPaymentFileListing.DataSource = (System.Data.DataTable)Cache[cachekey];
            GridViewUploadPaymentFileListing.PageIndex = e.NewPageIndex;
            GridViewUploadPaymentFileListing.DataBind();
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team.";
        }
    }

    protected void GridViewUploadPaymentFileListing_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (!IsCallback)
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Object Rate_general = DataBinder.Eval(e.Row.DataItem, "Rate_GeneralWard");
                    Object Rate_SemiPvt = DataBinder.Eval(e.Row.DataItem, "Rate_SemiPvt");
                    Object Rate_Pvt = DataBinder.Eval(e.Row.DataItem, "Rate_Pvt");
                    string rate_generalward = Rate_general.ToString().Trim();
                    string rate_SemiPvward = Rate_SemiPvt.ToString().Trim();
                    string rate_Pvtward = Rate_Pvt.ToString().Trim();
                    if ((rate_generalward.Length < 1) && (rate_SemiPvward.Length < 1) && (rate_Pvtward.Length < 1))
                    {
                        e.Row.CssClass = "gridheader";
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team.";
        }
    }

    #endregion

    #region PRIVATE METHODS

    private bool CheckForExtension(string excelFileName)
    {
        try
        {
            string ext = System.IO.Path.GetExtension(excelFileName);
            if ((ext == ".xls") || (ext == ".csv"))
            {
                return true;
            }
            else
            {
                MessageLBL.Text = "Invalid File Extension.";
                return false;
            }
        }
        catch (Exception ex)
        {
            return false;
        }
    }

    private bool ValidateExcelFile(string excelFileLocation)
    {
        System.Data.DataTable ExcelTemplateDt = null;
        objHelperUI = new HelperUI();
        try
        {
            ExcelTemplateDt = new System.Data.DataTable();
            ExcelTemplateDt = objHelperUI.GetValidatedExcelTemplate(excelFileLocation);
            if ((ExcelTemplateDt.Rows.Count > Excel_MaxRowsize) || (ExcelTemplateDt.Columns.Count > Excel_MaxCol_Size) || (ExcelTemplateDt.Columns.Count < Excel_MinCol_Size))
            {
                MessageLBL.Text = "Invalid Excel File.";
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
            if (ExcelTemplateDt != null)
            {
                ExcelTemplateDt.Dispose();
            }
        }
    }

    private void InsertPackageData(string excelFileLocation)
    {
        objOPPackageBAL = new OPPackageBAL();
        try
        {
            string userid = Convert.ToString(Session["userid"]);
            string payercode = Convert.ToString(Session["entitycode"]);
            string providercode = decProvidercode.ToString();
            objOPPackageBAL.InsertTPAPackageData(excelFileLocation, payercode, providercode, userid);
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be an Exception. " + ex.Message;
        }
    }

    protected void ShowUploadedExcelSheetInfo()
    {
        objOPPackageBAL = new OPPackageBAL();
        try
        {
            string provider = decProvidercode.ToString();
            //Session["provider"] = provider;
            string payercode = Convert.ToString(Session["entitycode"]);
            string cachekey = payercode + provider + "_OP_PR";
            objOPPackageBAL.CreatePackageRateCache(payercode, provider);

            System.Data.DataTable oracleDT = (System.Data.DataTable)Cache[cachekey];
            GridViewUploadPaymentFileListing.DataSource = oracleDT;
            GridViewUploadPaymentFileListing.DataBind();
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be an Exception. " + ex.Message;
        }
    }

    #endregion


    protected void btnDownload_Click(object sender, EventArgs e)
    {
        System.Data.DataTable soDt = null;
        System.Data.DataTable oDt = null;
        try
        {
            soDt = (System.Data.DataTable)Session["Exceldt"];
            oDt = soDt.Copy();

            if (oDt.Columns.Contains("procedure_description"))
            {
                oDt.Columns["procedure_description"].ColumnName = "Name Of Investigation / Treatment Procedure";
            }
            if (oDt.Columns.Contains("Rate_GeneralWard"))
            {
                oDt.Columns["Rate_GeneralWard"].ColumnName = "Package Rate (General Ward)";
            }
            if (oDt.Columns.Contains("Rate_SemiPvt"))
            {
                oDt.Columns["Rate_SemiPvt"].ColumnName = "Package Rate (Semi-Private)";
            }
            if (oDt.Columns.Contains("Rate_Pvt"))
            {
                oDt.Columns["Rate_Pvt"].ColumnName = "	Package Rate (Private)";
            }
            if (oDt.Columns.Contains("PROCEDURE_CODE"))
            {
                oDt.Columns.Remove("PROCEDURE_CODE");
            }
            if (oDt.Columns.Contains("UPDATEDBY"))
            {
                oDt.Columns["UPDATEDBY"].ColumnName = "	Created By";
            }
            if (oDt.Columns.Contains("UPDATEDON"))
            {
                oDt.Columns["UPDATEDON"].ColumnName = "	Created On";
            }

            string strBody = (new HelperBAL()).DataTable2ExcelString(oDt);
            Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            Response.AppendHeader("Content-disposition", "attachment; filename=DCPackages.xls");
            Response.Write(strBody);
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team.";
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
