/*'**************************************************************************************************************************************************************
'   File Name        : OP_TPANewPackage.aspx.cs
'   Author Name      : Santhosh 
'   Date of creation : 11/07/2012
'   Summary          : OP_TPANewPackage  Page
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

public partial class OP_PPN_OP_TPANewPackage : System.Web.UI.Page
{
    #region PRIVATE VARIABLES
    Excel.Application exclApp;
    int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);
    int Excel_MaxRowsize = Convert.ToInt32(ConfigurationManager.AppSettings["PackageRateMaxRowSize"]);
    int Excel_MinCol_Size = Convert.ToInt32(ConfigurationManager.AppSettings["PackageRateMinColumnSize"]);
    int Excel_MaxCol_Size = Convert.ToInt32(ConfigurationManager.AppSettings["PackageRateMaxColumnSize"]);
    OPPackageBAL objOPPackageBAL = null;
    NewEntityBAL objNewEntityBAL = null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region EVENT METHODS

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
                if (!IsPostBack)
                {
                    loadGrade();
                    getProviderDetails();
                }
            }
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            MessageLBL.Text = ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!";
        }
    }

    protected void UploadBTN_Click(object sender, EventArgs e)
    {
        System.Data.DataTable oDt = null;
        objOPPackageBAL = new OPPackageBAL();
        try
        {
            string providercode = HospitalDDL.SelectedItem.Value;
            string payercode = Convert.ToString(Session["entitycode"]);
            double result = 0;
            oDt = new System.Data.DataTable();
            oDt = objOPPackageBAL.GetIsTemplateUpload(payercode);
            if (oDt.Rows.Count > 0)
            {
                result = objOPPackageBAL.GetPackageAlreadyUpload(payercode, providercode);
                if (result > 0)
                {
                    MessageLBL.Text = "Package For " + HospitalDDL.SelectedItem.Text + " Already Uploaded.";
                }
                else
                {
                    string excelFileName = "";
                    string SaveLocationDir = ConfigurationManager.AppSettings["pgfilelocation"] + @"\";
                    if (FileUpload1.HasFile)
                    {
                        if ((FileUpload1.PostedFile.ContentLength > 0) && (FileUpload1.PostedFile.ContentLength < UploadFileMaxSize))
                        {
                            excelFileName = System.IO.Path.GetFileName(FileUpload1.PostedFile.FileName);
                            string SaveLocation = SaveLocationDir + excelFileName;
                            FileUpload1.PostedFile.SaveAs(SaveLocation);
                            if (ValidateExcelFile(SaveLocation))
                            {
                                InsertPackageData(SaveLocation);
                                //string cachekey = payercode + "_OP_PRateIbx";
                                //Cache.Remove(cachekey);
                                ShowUploadedExcelSheetInfo();
                                MessageLBL.Text = "Package For " + HospitalDDL.SelectedItem.Text + " has been Uploaded";
                            }
                        }
                        else
                        {
                            MessageLBL.Text = "File Size should be less than 4MB !";
                        }
                    }
                }
            }
            else
            {
                MessageLBL.Text = "Template doesn't Exist! Please Upload the Template First.";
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
                        e.Row.CssClass = "headerContent";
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

    #endregion

    #region PRIVATE METHODS

    private void loadGrade()
    {
        System.Data.DataTable dt1 = null;
        EntityGradeMasterBAL objEntityGradeMasterBAL = new EntityGradeMasterBAL();
        try
        {
            dt1 = new System.Data.DataTable();
            string entitycode = Convert.ToString(Session["entitycode"]);
            dt1 = objEntityGradeMasterBAL.FillDiagnosticCenterGrademaster(entitycode);
            DDLGrade.DataSource = dt1;
            DDLGrade.DataTextField = Convert.ToString(dt1.Columns["GRADE"]);
            DDLGrade.DataBind();
        }
        finally
        {
            if (dt1 != null) { dt1.Dispose(); }
        }

    }

    private void getProviderDetails()
    {
        System.Data.DataTable getAffHospDT = new System.Data.DataTable();
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            string keyEntityCodeCahe = entitycode + "_OP_AFF";
            if (Cache[keyEntityCodeCahe] != null)
                Cache.Remove(keyEntityCodeCahe);

            if (Cache[keyEntityCodeCahe] == null)
            {
                objNewEntityBAL = new NewEntityBAL();
                getAffHospDT = new System.Data.DataTable();
                getAffHospDT = objNewEntityBAL.GetDiagnosticCenterDetails(entitycode);
                Cache.Insert(keyEntityCodeCahe, getAffHospDT, null, DateTime.MaxValue, TimeSpan.FromMinutes(25));
            }
            else
            {
                getAffHospDT = (System.Data.DataTable)Cache[keyEntityCodeCahe];
            }

            HospitalDDL.DataSource = getAffHospDT;
            HospitalDDL.DataTextField = Convert.ToString(getAffHospDT.Columns[1]);
            HospitalDDL.DataValueField = Convert.ToString(getAffHospDT.Columns[0]);
            HospitalDDL.DataBind();
            HospitalDDL.Items.Insert(0, "All");
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be an Exception !!" + ex.Message;
        }
        finally
        {
            if (getAffHospDT != null)
            {
                getAffHospDT.Dispose();
            }
        }
    }

    private bool ValidateExcelFile(string excelFileLocation)
    {
        System.Data.DataTable ExcelTemplateDt = new System.Data.DataTable();
        objOPPackageBAL = new OPPackageBAL();
        try
        {
            ExcelTemplateDt = objOPPackageBAL.GetValidatedExcelTemplate(excelFileLocation);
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
            if (ExcelTemplateDt != null) ExcelTemplateDt.Dispose();
        }
    }

    private void InsertPackageData(string excelFileLocation)
    {
        objOPPackageBAL = new OPPackageBAL();
        try
        {
            string userid = Convert.ToString(Session["userid"]);
            string payercode = Convert.ToString(Session["entitycode"]);
            string providercode = HospitalDDL.SelectedItem.Value;
            objOPPackageBAL.InsertPackageData(excelFileLocation, payercode, providercode, DDLGrade.SelectedItem.Text,userid);
        }
        catch (Exception ex)
        {
            MessageLBL.Text = ex.ToString();
        }
    }

    protected void ShowUploadedExcelSheetInfo()
    {
        objOPPackageBAL = new OPPackageBAL();
        try
        {
            string payercode = Convert.ToString(Session["entitycode"]);
            string provider = HospitalDDL.SelectedItem.Value;
            objOPPackageBAL.CreatePackageRateCache(payercode, provider);
            string cachekey = payercode + provider + "_OP_PR";
            GridViewUploadPaymentFileListing.DataSource = (System.Data.DataTable)Cache[cachekey];
            GridViewUploadPaymentFileListing.DataBind();
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be an Exception !!" + ex.Message;
        }
    }

    #endregion
}
