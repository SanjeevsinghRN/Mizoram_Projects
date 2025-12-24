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

public partial class OP_CGHS_OP_PreauthRequestBulk : System.Web.UI.Page
{   
    #region PRIVATE FIELDS
    int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    DownloadBAL fBAL = new DownloadBAL();
    UnZipFile objUnZipFile = new UnZipFile();
    OPPreAuthBAL objOPPreAuthBAL = null;
    NewEntityBAL objNewEntityBAL = null;
    HelperBAL objHelperBAL = null;
    #endregion

    #region EVENT METHODS

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            TimeSpan time = DateTime.Now.TimeOfDay;
            TimeSpan start = new TimeSpan(10, 00, 00);
            TimeSpan end = new TimeSpan(17, 00, 00);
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
                    GetAffiliatedProvider();
                    if (time > new TimeSpan(10, 00, 00) && time < new TimeSpan(17, 00, 00))
                    {
                        UploadBTN.Visible = true;
                    }
                    else
                    {
                        UploadBTN.Visible = true;
                    }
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

    protected void btnImportToLO_Click(object sender, EventArgs e)
    {
        objOPPreAuthBAL = new OPPreAuthBAL();
        try
        {
            string entitycode = DdlProvider.SelectedItem.Value;
            string hospcode = Convert.ToString(Session["entitycode"]);
            objOPPreAuthBAL.PreauthDraftBulkImport(entitycode, hospcode);
            MessageLBL.Text = "Imported Successfully.";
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
            objOPPreAuthBAL = null;
        }
    }

    protected void UploadBTN_Click(object sender, EventArgs e)
    {
        objOPPreAuthBAL = new OPPreAuthBAL();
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
                string entitycode = DdlProvider.SelectedItem.Value;
                string hospcode = Convert.ToString(Session["entitycode"]);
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
                                string SaveLocation = fBAL.getUploadPath("OPPREAUTH");
                                string strFilename = System.IO.Path.GetFileName(FileUpload1.PostedFile.FileName);
                                strFilename = objUnZipFile.ReplaceSpecialCharacters(strFilename);
                                string filename = "DCDRAFTBULK_" + hospcode + "_" + DateTime.Now.ToString("yyyyMMddhhmmssffffff") + "_" + strFilename;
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

                                                    if (ExcelDt !=null && ExcelDt.Rows.Count > 0)
                                                    {
                                                        objOPPreAuthBAL.PreauthDraftBulkUpload(entitycode, hospcode, userid, trnDate, ExcelDt);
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
            objOPPreAuthBAL = null;
        }
    }
    #endregion

    #region Get Data From Excel
    private System.Data.DataTable getDataFromExcel(Microsoft.Office.Interop.Excel.Worksheet oSheet)
    {
        string dateFormat = "yyyy-MM-dd HH:mm:ss";

        System.Data.DataTable dt = new System.Data.DataTable(oSheet.Name);
        dt.Columns.Add("CMCHIS_TYPE", System.Type.GetType("System.String"));
        dt.Columns.Add("PR_TPAID", System.Type.GetType("System.String"));
        dt.Columns.Add("FAMILY_CARD_NO", System.Type.GetType("System.String"));
        dt.Columns.Add("AADHAR_CARD_NO", System.Type.GetType("System.String"));

        dt.Columns.Add("FAMILY_CARD_TYPE", System.Type.GetType("System.String"));
        dt.Columns.Add("FAMILY_TYPE", System.Type.GetType("System.String"));
        dt.Columns.Add("PAYER_ZONE", System.Type.GetType("System.String"));

        dt.Columns.Add("PATIENT_NAME", System.Type.GetType("System.String"));
        dt.Columns.Add("AGE", System.Type.GetType("System.String"));
        dt.Columns.Add("age_time", System.Type.GetType("System.String"));
        dt.Columns.Add("DATE_OF_BIRTH", System.Type.GetType("System.String"));
        dt.Columns.Add("GENDER", System.Type.GetType("System.String"));
        dt.Columns.Add("CASTE", System.Type.GetType("System.String"));
        dt.Columns.Add("ADDRESS", System.Type.GetType("System.String"));
        dt.Columns.Add("PINCODE", System.Type.GetType("System.String"));
        dt.Columns.Add("MOBILE", System.Type.GetType("System.String"));
        dt.Columns.Add("PATIENT_IP_NO", System.Type.GetType("System.String"));

        dt.Columns.Add("MARITAL_STATUS", System.Type.GetType("System.String"));
        dt.Columns.Add("FAMILY_HEAD_NAME", System.Type.GetType("System.String"));
        dt.Columns.Add("RELATION_WITH_HEAD", System.Type.GetType("System.String"));

        dt.Columns.Add("IS_CHILD", System.Type.GetType("System.String"));
        dt.Columns.Add("EMAIL", System.Type.GetType("System.String"));
        dt.Columns.Add("PATIENT_VILLAGE", System.Type.GetType("System.String"));
        dt.Columns.Add("PATIENT_TALUK", System.Type.GetType("System.String"));
        dt.Columns.Add("PATIENT_DISTRICT", System.Type.GetType("System.String"));
        dt.Columns.Add("PATIENT_STATE", System.Type.GetType("System.String"));
        dt.Columns.Add("PATIENT_COUNTRY", System.Type.GetType("System.String"));

        dt.Columns.Add("CARD_ISSUE_DATE", System.Type.GetType("System.String"));
        dt.Columns.Add("DATE_REPORTING_NWH", System.Type.GetType("System.String"));

        dt.Columns.Add("REFERAL_TYPE", System.Type.GetType("System.String"));
        dt.Columns.Add("DATE_OF_REFERAL", System.Type.GetType("System.String"));
        dt.Columns.Add("REF_HOSPCODE", System.Type.GetType("System.String"));
        dt.Columns.Add("REF_HOSPNAME", System.Type.GetType("System.String"));
        dt.Columns.Add("REF_HOSPCODE_LOC", System.Type.GetType("System.String"));
        dt.Columns.Add("REF_HOSPCODE_ADD", System.Type.GetType("System.String"));
        dt.Columns.Add("REF_HOSPCODE_PHNO", System.Type.GetType("System.String"));
        dt.Columns.Add("REF_DOCTOR", System.Type.GetType("System.String"));
        dt.Columns.Add("DOCTORREGNO", System.Type.GetType("System.String"));
        dt.Columns.Add("REFERAL_ID", System.Type.GetType("System.String"));
        dt.Columns.Add("REFERRER_REMARKS", System.Type.GetType("System.String"));

        dt.Columns.Add("EnrolmentType", System.Type.GetType("System.String"));
        dt.Columns.Add("AADHAARSEEDING", System.Type.GetType("System.String"));
        dt.Columns.Add("PMJAYFLAG", System.Type.GetType("System.String"));

        if (DdlProvider.SelectedIndex > 0)
        {
            objHelperBAL = new HelperBAL();
            string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();

            string payercode = DdlProvider.SelectedItem.Value;
            System.Data.DataTable dtZone = getZone(payercode);
            System.Data.DataTable dtCardType = getCardType(payercode);
            System.Data.DataTable dtFamilyType = getFamilyType(payercode);
            System.Data.DataTable dtMaritalStatus = getMaritalStatus();
            System.Data.DataTable dtCaste = getCaste();
            System.Data.DataTable dtRelation = getRelation();           
            System.Data.DataTable dtReferralType = getRereralDetails(payercode);
            System.Data.DataTable dtReferredHosp = getReferredHospitalDetails(payercode);
            

            Microsoft.Office.Interop.Excel.Range oRng = null;
            if (oSheet.Name.ToLower() == "sheet1")
            {
                if (FinalValidation1(oSheet, specialCharError, dtZone, dtCardType, dtFamilyType, dtMaritalStatus, dtCaste, dtRelation, dtReferralType, dtReferredHosp))
                {
                    int iValue = oSheet.UsedRange.Cells.Rows.Count;
                    for (int i = 2; i <= iValue; i++)
                    {
                        DataRow dr = dt.NewRow();
                        oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 1];
                        if (!String.IsNullOrEmpty(oRng.Text.ToString()))
                        {
                            dr["CMCHIS_TYPE"] = oRng.Text.ToString();

                            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 2];
                            dr["PR_TPAID"] = oRng.Text.ToString();

                            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 3];
                            dr["FAMILY_CARD_NO"] = oRng.Text.ToString();

                            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 4];
                            dr["AADHAR_CARD_NO"] = oRng.Text.ToString();

                            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 5];
                            //card type
                            if (dtCardType != null)
                            {
                                DataRow[] result = dtCardType.Select("CARDTYPE='" + oRng.Text.ToString() + "'");
                                if (result.Length > 0)
                                {
                                    dr["FAMILY_CARD_TYPE"] = result[0]["CARDTYPE"].ToString();
                                }
                                else
                                {
                                    dr["FAMILY_CARD_TYPE"] = string.Empty;
                                }
                            }
                            else
                            {
                                dr["FAMILY_CARD_TYPE"] = string.Empty;
                            }

                            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 6];
                            //family type
                            if (dtFamilyType != null)
                            {
                                DataRow[] result = dtFamilyType.Select("FAMILYNAME='" + oRng.Text.ToString() + "'");
                                if (result.Length > 0)
                                {
                                    dr["FAMILY_TYPE"] = result[0]["FAMILYNAME"].ToString();
                                }
                                else
                                {
                                    dr["FAMILY_TYPE"] = string.Empty;
                                }
                            }
                            else
                            {
                                dr["FAMILY_TYPE"] = string.Empty;
                            }

                            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 7];
                            //payer zone
                            if (dtZone != null)
                            {
                                DataRow[] result = dtZone.Select("TPAZONE='" + oRng.Text.ToString() + "'");
                                if (result.Length > 0)
                                {
                                    dr["PAYER_ZONE"] = result[0]["TPAZONE"].ToString();
                                }
                                else
                                {
                                    dr["PAYER_ZONE"] = string.Empty;
                                }
                            }
                            else
                            {
                                dr["PAYER_ZONE"] = string.Empty;
                            }

                            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 8];
                            dr["PATIENT_NAME"] = oRng.Text.ToString();

                            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 9];
                            dr["AGE"] = oRng.Text.ToString();

                            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 10];
                            dr["age_time"] = oRng.Text.ToString();

                            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 11];
                            if (oRng.Text.ToString().Length == 10)
                            {
                                string format = "dd/MM/yyyy";
                                DateTime aDate;
                                string admdate = oRng.Text.ToString();
                                if (DateTime.TryParseExact(admdate, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out aDate))
                                {
                                }
                                dr["DATE_OF_BIRTH"] = aDate.ToString(dateFormat);
                            }
                            else
                            {
                                dr["DATE_OF_BIRTH"] = string.Empty;
                            }

                            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 12];
                            dr["GENDER"] = oRng.Text.ToString();

                            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 13];
                            if (dtCaste != null)
                            {
                                DataRow[] result = dtCaste.Select("CASTE='" + oRng.Text.ToString() + "'");
                                if (result.Length > 0)
                                {
                                    dr["CASTE"] = result[0]["CASTE"].ToString();
                                }
                                else
                                {
                                    dr["CASTE"] = string.Empty;
                                }
                            }
                            else
                            {
                                dr["CASTE"] = string.Empty;
                            }

                            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 14];
                            dr["ADDRESS"] = oRng.Text.ToString();

                            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 15];
                            dr["PINCODE"] = oRng.Text.ToString();

                            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 16];
                            dr["MOBILE"] = oRng.Text.ToString();

                            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 17];
                            dr["PATIENT_IP_NO"] = oRng.Text.ToString();

                            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 18];
                            //dr["MARITAL_STATUS"] = oRng.Text.ToString();
                            if (dtMaritalStatus != null)
                            {
                                DataRow[] result = dtMaritalStatus.Select("MARITAL_STATUS='" + oRng.Text.ToString() + "'");
                                if (result.Length > 0)
                                {
                                    dr["MARITAL_STATUS"] = result[0]["MARITAL_STATUS"].ToString();
                                }
                                else
                                {
                                    dr["MARITAL_STATUS"] = string.Empty;
                                }
                            }
                            else
                            {
                                dr["MARITAL_STATUS"] = string.Empty;
                            }

                            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 19];
                            dr["FAMILY_HEAD_NAME"] = oRng.Text.ToString();

                            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 20];
                            if (dtRelation != null)
                            {
                                DataRow[] result = dtRelation.Select("RELATION_WITH_HEAD='" + oRng.Text.ToString() + "'");
                                if (result.Length > 0)
                                {
                                    dr["RELATION_WITH_HEAD"] = result[0]["RELATION_WITH_HEAD"].ToString();
                                }
                                else
                                {
                                    dr["RELATION_WITH_HEAD"] = string.Empty;
                                }
                            }
                            else
                            {
                                dr["RELATION_WITH_HEAD"] = string.Empty;
                            }

                            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 21];
                            dr["IS_CHILD"] = oRng.Text.ToString().ToLower().Equals("yes") ? "1" : "0";

                            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 22];
                            dr["EMAIL"] = oRng.Text.ToString();

                            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 23];
                            dr["PATIENT_VILLAGE"] = oRng.Text.ToString();

                            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 24];
                            dr["PATIENT_TALUK"] = oRng.Text.ToString();

                            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 25];
                            dr["PATIENT_DISTRICT"] = oRng.Text.ToString();

                            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 26];
                            dr["PATIENT_STATE"] = oRng.Text.ToString();

                            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 27];
                            dr["PATIENT_COUNTRY"] = oRng.Text.ToString();

                            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 28];
                            if (oRng.Text.ToString().Length == 10)
                            {
                                string format = "dd/MM/yyyy";
                                DateTime aDate;
                                string admdate = oRng.Text.ToString();
                                if (DateTime.TryParseExact(admdate, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out aDate))
                                {
                                }
                                dr["CARD_ISSUE_DATE"] = aDate.ToString(dateFormat);
                            }
                            else
                            {
                                dr["CARD_ISSUE_DATE"] = string.Empty;
                            }

                            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 29];
                            if (oRng.Text.ToString().Length == 10)
                            {
                                string format = "dd/MM/yyyy";
                                DateTime aDate;
                                string admdate = oRng.Text.ToString();
                                if (DateTime.TryParseExact(admdate, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out aDate))
                                {
                                }
                                dr["DATE_REPORTING_NWH"] = aDate.ToString(dateFormat);
                            }
                            else
                            {
                                dr["DATE_REPORTING_NWH"] = string.Empty;
                            }

                            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 30];
                            dr["REFERAL_TYPE"] = oRng.Text.ToString();

                            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 31];
                            if (oRng.Text.ToString().Length == 10)
                            {
                                string format = "dd/MM/yyyy";
                                DateTime aDate;
                                string admdate = oRng.Text.ToString();
                                if (DateTime.TryParseExact(admdate, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out aDate))
                                {
                                }
                                dr["DATE_OF_REFERAL"] = aDate.ToString(dateFormat);
                            }
                            else
                            {
                                dr["DATE_OF_REFERAL"] = string.Empty;
                            }

                            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 32];
                            //Referred Hospital
                            if (dtReferredHosp != null)
                            {
                                DataRow[] result = dtReferredHosp.Select("HOSPNAME='" + oRng.Text.ToString() + "'");
                                if (result.Length > 0)
                                {
                                    dr["REF_HOSPCODE"] = result[0]["HOSPCODE"].ToString();
                                    dr["REF_HOSPNAME"] = result[0]["HOSPNAME"].ToString();
                                }
                                else
                                {
                                    dr["REF_HOSPCODE"] = string.Empty;
                                    dr["REF_HOSPNAME"] = oRng.Text.ToString();
                                }
                            }
                            else
                            {
                                dr["REF_HOSPCODE"] = string.Empty;
                                dr["REF_HOSPNAME"] = oRng.Text.ToString();
                            }

                            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 33];
                            dr["REF_HOSPCODE_LOC"] = oRng.Text.ToString();

                            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 34];
                            dr["REF_HOSPCODE_ADD"] = oRng.Text.ToString();

                            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 35];
                            dr["REF_HOSPCODE_PHNO"] = oRng.Text.ToString();

                            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 36];
                            dr["REF_DOCTOR"] = oRng.Text.ToString();

                            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 37];
                            dr["DOCTORREGNO"] = oRng.Text.ToString();

                            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 38];
                            dr["REFERAL_ID"] = oRng.Text.ToString();

                            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 39];
                            dr["REFERRER_REMARKS"] = oRng.Text.ToString();

                            dr["EnrolmentType"] = "0";
                            dr["AADHAARSEEDING"] = "N";
                            dr["PMJAYFLAG"] = "0";

                            if (FinalValidation(dr, specialCharError, dtZone, dtCardType, dtFamilyType, dtMaritalStatus, dtCaste, dtRelation, dtReferralType, dtReferredHosp))
                            {
                                dt.Rows.Add(dr);
                            }
                            else
                            {
                                MessageLBL.Text += "-Row No:" + (i - 1);
                                dt = null;
                                break;
                            }
                        }
                    }
                }
                else
                {                    
                    dt = null;
                }
            }  
        }
        return dt;
    }


    private bool FinalValidation1(Microsoft.Office.Interop.Excel.Worksheet oSheet, string specialCharError, System.Data.DataTable dtZone, System.Data.DataTable dtCardType, System.Data.DataTable dtFamilyType, System.Data.DataTable dtMaritalStatus, System.Data.DataTable dtCaste, System.Data.DataTable dtRelation, System.Data.DataTable dtReferralType, System.Data.DataTable dtReferredHosp)
    {
        objHelperBAL = new HelperBAL();

        Microsoft.Office.Interop.Excel.Range oRng = null;
        int iValue = oSheet.UsedRange.Cells.Rows.Count;
        for (int i = 2; i <= iValue; i++)
        {
            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 1];
            string CMCHIS_TYPE = oRng.Text.ToString();
            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 2];
            string PR_TPAID = oRng.Text.ToString();
            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 3];
            string FAMILY_CARD_NO = oRng.Text.ToString();
            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 4];
            string AADHAR_CARD_NO = oRng.Text.ToString();
            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 5];
            string FAMILY_CARD_TYPE = oRng.Text.ToString();
            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 6];
            string FAMILY_TYPE = oRng.Text.ToString();
            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 7];
            string PAYER_ZONE = oRng.Text.ToString();
            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 8];
            string PATIENT_NAME = oRng.Text.ToString();
            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 9];
            string AGE = oRng.Text.ToString();
            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 10];
            string age_time = oRng.Text.ToString();
            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 11];
            string DATE_OF_BIRTH = oRng.Text.ToString();
            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 12];
            string GENDER = oRng.Text.ToString();
            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 13];
            string CASTE = oRng.Text.ToString();
            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 14];
            string ADDRESS = oRng.Text.ToString();
            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 15];
            string PINCODE = oRng.Text.ToString();
            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 16];
            string MOBILE = oRng.Text.ToString();
            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 17];
            string PATIENT_IP_NO = oRng.Text.ToString();
            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 18];
            string MARITAL_STATUS = oRng.Text.ToString();
            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 19];
            string FAMILY_HEAD_NAME = oRng.Text.ToString();
            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 20];
            string RELATION_WITH_HEAD = oRng.Text.ToString();
            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 21];
            string IS_CHILD = oRng.Text.ToString();
            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 22];
            string EMAIL = oRng.Text.ToString();
            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 23];
            string PATIENT_VILLAGE = oRng.Text.ToString();
            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 24];
            string PATIENT_TALUK = oRng.Text.ToString();
            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 25];
            string PATIENT_DISTRICT = oRng.Text.ToString();
            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 26];
            string PATIENT_STATE = oRng.Text.ToString();
            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 27];
            string PATIENT_COUNTRY = oRng.Text.ToString();
            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 28];
            string CARD_ISSUE_DATE = oRng.Text.ToString();
            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 29];
            string DATE_REPORTING_NWH = oRng.Text.ToString();
            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 30];
            string REFERAL_TYPE = oRng.Text.ToString();
            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 31];
            string DATE_OF_REFERAL = oRng.Text.ToString();
            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 32];
            string REF_HOSPNAME = oRng.Text.ToString();
            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 33];
            string REF_HOSPCODE_LOC = oRng.Text.ToString();
            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 34];
            string REF_HOSPCODE_ADD = oRng.Text.ToString();
            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 35];
            string REF_HOSPCODE_PHNO = oRng.Text.ToString();
            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 36];
            string REF_DOCTOR = oRng.Text.ToString();
            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 37];
            string DOCTORREGNO = oRng.Text.ToString();
            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 38];
            string REFERAL_ID = oRng.Text.ToString();
            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[i, 39];
            string REFERRER_REMARKS = oRng.Text.ToString();

            if (!(CMCHIS_TYPE.ToString().Equals("CMCHIS") || CMCHIS_TYPE.ToString().Equals("NON CMCHIS")))
            {
                MessageLBL.Text = "Please Select CMCHIS/NON CMCHIS " + "-Row No:" + (i - 1);
                return false;
            }
            if (CMCHIS_TYPE.ToString() == "CMCHIS")
            {
                if (PR_TPAID.ToString().Length > 3 && !(PR_TPAID.ToString().Trim().StartsWith("01")))
                {
                    MessageLBL.Text = "URN No should starts with 01 for CMCHIS Beneficiaries." + "-Row No:" + (i - 1);
                    return false;
                }
            }
            if (CMCHIS_TYPE.ToString() == "NON CMCHIS")
            {
                if (PR_TPAID.ToString().Trim().Length > 3 && !(PR_TPAID.ToString().Trim().StartsWith("04") || PR_TPAID.ToString().Trim().StartsWith("05") || PR_TPAID.ToString().Trim().StartsWith("06")))
                {
                    MessageLBL.Text = "URN No should starts with 04 (or) 05 (or) 06 for NON CMCHIS Beneficiaries." + "-Row No:" + (i - 1);
                    return false;
                }
            }

            long num;
            if (PR_TPAID.ToString().Trim().Length < 3)
            {
                MessageLBL.Text = "Please Enter URN No." + "-Row No:" + (i - 1);
                return false;
            }
            if (PR_TPAID.ToString().Trim().Length != 22 && PR_TPAID.ToString().Trim().Length > 0)
            {
                MessageLBL.Text = "Please Enter URN No (22 chr.)." + "-Row No:" + (i - 1);
                return false;
            }
            if (!objHelperBAL.checkNumeric(PR_TPAID.ToString().Trim()))
            {
                MessageLBL.Text = "Please Enter the URN No in Numbers." + "-Row No:" + (i - 1);
                return false;
            }
            if (FAMILY_CARD_NO.ToString().Trim().Length < 3)
            {
                MessageLBL.Text = "Please Enter Family Card No." + "-Row No:" + (i - 1);
                return false;
            }
            if (FAMILY_CARD_NO.ToString().Trim().Length > 0 && !objHelperBAL.checkSpecialChar(FAMILY_CARD_NO.ToString().Trim()))
            {
                MessageLBL.Text = specialCharError + " in Ration Card No./Family Card No." + "-Row No:" + (i - 1);
                return false;
            }
            if (DdlProvider.SelectedIndex == 0)
            {
                MessageLBL.Text = "Please Select Tpa/Payer." + "-Row No:" + (i - 1);
                return false;
            }
            if (!String.IsNullOrEmpty(AADHAR_CARD_NO.ToString()) && IsNumeric(AADHAR_CARD_NO.ToString()) == false)
            {
                MessageLBL.Text = "Please Enter Aadhar CardNo in Numbers." + "-Row No:" + (i - 1);
                return false;
            }
            if (!String.IsNullOrEmpty(AADHAR_CARD_NO.ToString()) && AADHAR_CARD_NO.ToString().Length != 12 && AADHAR_CARD_NO.ToString().Length > 0)
            {
                MessageLBL.Text = "Please Enter 12 digit Aadhar CardNo." + "-Row No:" + (i - 1);
                return false;
            }

            if (String.IsNullOrEmpty(FAMILY_CARD_TYPE.ToString()))
            {
                MessageLBL.Text = "Please Select Card Type." + "-Row No:" + (i - 1); 
                return false;
            }
            if (!String.IsNullOrEmpty(FAMILY_CARD_TYPE.ToString()))
            {
                DataRow[] resultCardType = dtCardType.Select("CARDTYPE='" + FAMILY_CARD_TYPE.ToString() + "'");
                if (resultCardType.Length == 0)
                {
                    MessageLBL.Text = "Invalid Card Type." + "-Row No:" + (i - 1);
                    return false;
                }
            }

            if (dtFamilyType!= null && !String.IsNullOrEmpty(FAMILY_TYPE.ToString()))
            {
                DataRow[] resultFamilyType = dtFamilyType.Select("FAMILYNAME='" + FAMILY_TYPE.ToString() + "'");
                if (resultFamilyType.Length == 0)
                {
                    MessageLBL.Text = "Invalid Family Type." + "-Row No:" + (i - 1);
                    return false;
                }
            }

            if (!String.IsNullOrEmpty(MARITAL_STATUS.ToString()))
            {
                DataRow[] resultMStatus = dtMaritalStatus.Select("MARITAL_STATUS='" + MARITAL_STATUS.ToString() + "'");
                if (resultMStatus.Length == 0)
                {
                    MessageLBL.Text = "Invalid Marital Status." + "-Row No:" + (i - 1);
                    return false;
                }
            }

            //if (txtEnrolmentTypeDesc.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtEnrolmentTypeDesc.Value))
            //{
            //    MessageLBL.Text = specialCharError + " in Enrolled Type .";
            //    return false;
            //}
            if (String.IsNullOrEmpty(PAYER_ZONE.ToString()))
            {
                MessageLBL.Text = "Please Select Payer Zone." + "-Row No:" + (i - 1);
                return false;
            }
            DataRow[] resultZone = dtZone.Select("TPAZONE='" + PAYER_ZONE.ToString() + "'");
            if (resultZone.Length == 0)
            {
                MessageLBL.Text = "Invalid Payer Zone." + "-Row No:" + (i - 1);
                return false;
            }

            if (FAMILY_HEAD_NAME.ToString().Trim().Length > 0 && !objHelperBAL.checkSpecialChar(FAMILY_HEAD_NAME.ToString()))
            {
                MessageLBL.Text = specialCharError + " in Family Head Name." + "-Row No:" + (i - 1);
                return false;
            }
            if (PATIENT_NAME.ToString().Trim().Length < 3)
            {
                MessageLBL.Text = "Please Enter the Patient Name." + "-Row No:" + (i - 1);
                return false;
            }
            if (!objHelperBAL.checkSpecialChar(PATIENT_NAME.ToString()))
            {
                MessageLBL.Text = specialCharError + " in Patient Name." + "-Row No:" + (i - 1);
                return false;
            }
            if (String.IsNullOrEmpty(CASTE.ToString()))
            {
                MessageLBL.Text = "Please Select Member Caste/Category." + "-Row No:" + (i - 1);
                return false;
            }
            if (!String.IsNullOrEmpty(CASTE.ToString()))
            {
                DataRow[] resultCaste = dtCaste.Select("CASTE='" + CASTE + "'");
                if (resultCaste.Length == 0)
                {
                    MessageLBL.Text = "Invalid Member Caste/Category." + "-Row No:" + (i - 1);
                    return false;
                }
            }
            if (!String.IsNullOrEmpty(RELATION_WITH_HEAD))
            {
                DataRow[] resultRelation = dtRelation.Select("RELATION_WITH_HEAD='" + RELATION_WITH_HEAD.ToString() + "'");
                if (resultRelation.Length == 0)
                {
                    MessageLBL.Text = "Invalid Relationship with Family Head." + "-Row No:" + (i - 1);
                    return false;
                }
            }

            if (DATE_OF_BIRTH.ToString().Trim().Length != 10 && AGE.ToString().Trim().Length < 1)
            {
                MessageLBL.Text = "Please Enter Date Of Birth(DD/MM/YYYY) or Age(in num)." + "-Row No:" + (i - 1);
                return false;
            }
            if (DATE_OF_BIRTH.ToString().Length > 0)
            {
                string format = "dd/MM/yyyy";
                DateTime aDate;
                string admdate = DATE_OF_BIRTH.ToString();
                if (DateTime.TryParseExact(admdate, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out aDate))
                {
                }
                else
                {
                    MessageLBL.Text = "DOB format is wrong." + "-Row No:" + (i - 1);
                    return false;
                }
            }

            num = 0;
            if (AGE.ToString().Trim().Length > 0 && !Int64.TryParse(AGE.ToString().Trim(), out num))
            {
                MessageLBL.Text = "Please Enter Age In Number." + "-Row No:" + (i - 1);
                return false;
            }
            if (AGE.ToString().Length > 0 && String.IsNullOrEmpty(age_time.ToString()))
            {
                MessageLBL.Text = "Please Select Age (years/months/days)." + "-Row No:" + (i - 1);
                return false;
            }
            if (AGE.ToString().Length == 0 && !String.IsNullOrEmpty(age_time.ToString()) || num == 0 && !String.IsNullOrEmpty(age_time.ToString()))
            {
                MessageLBL.Text = "Please Enter the Age." + "-Row No:" + (i - 1);
                return false;
            }
            if (AGE.Trim().Length > 0 && AGE.Trim().Length > 2)
            {
                MessageLBL.Text = "Age should be 1 or 2 digit only.";
                return false;
            }
            if (String.IsNullOrEmpty(GENDER.ToString()))
            {
                MessageLBL.Text = "Please Select Gender." + "-Row No:" + (i - 1);
                return false;
            }
            if (!(GENDER.ToString().Equals("Male") || GENDER.ToString().Equals("Female") || GENDER.ToString().Equals("Transgender")))
            {
                MessageLBL.Text = "Please Select Male/Female/Transgender " + "-Row No:" + (i - 1);
                return false;
            }

            if (PATIENT_VILLAGE.ToString().Trim().Length > 0)
            {
                string[] blacklist = new string[] { "'", "--", ";", "<", "/>", "/*", "*/" };
                for (int j = 0; j < blacklist.Length; j++)
                {
                    if (PATIENT_VILLAGE.ToString().Trim().Contains(blacklist[j].ToString()))
                    {
                        MessageLBL.Text = "Please Enter characters only in Village." + "-Row No:" + (i - 1);
                        return false;
                    }
                }
            }
            if (PATIENT_TALUK.ToString().Trim().Length > 0 && !objHelperBAL.checkSpecialChar(PATIENT_TALUK.ToString()))
            {
                MessageLBL.Text = "Please Enter characters only in City." + "-Row No:" + (i - 1);
                return false;
            }
            if (PATIENT_DISTRICT.ToString().Trim().Length > 0 && !objHelperBAL.checkCharWithSpace(PATIENT_DISTRICT.ToString()))
            {
                MessageLBL.Text = "Please Enter characters only in District." + "-Row No:" + (i - 1);
                return false;
            }
            if (PINCODE.ToString().Trim().Length < 6)
            {
                MessageLBL.Text = "Please Enter 6 Digit Postal Code." + "-Row No:" + (i - 1);
                return false;
            }
            if (PINCODE.ToString().Trim().Length > 0 && PINCODE.ToString().Trim().Length < 6)
            {
                MessageLBL.Text = "Please Enter 6 Digit Postal Code in Numbers." + "-Row No:" + (i - 1);
                return false;
            }
            if (PINCODE.ToString().Trim().Length == 6 && !objHelperBAL.checkNumeric(PINCODE.ToString().Trim()))
            {
                MessageLBL.Text = "Please Enter Valid Postal Code [ in Numbers ]." + "-Row No:" + (i - 1);
                return false;
            }
            if (PATIENT_STATE.ToString().Trim().Length > 0 && !objHelperBAL.checkCharWithSpace(PATIENT_STATE.ToString()))
            {
                MessageLBL.Text = "Please Enter characters only in State." + "-Row No:" + (i - 1);
                return false;
            }
            if (PATIENT_COUNTRY.ToString().Trim().Length > 0 && !objHelperBAL.checkCharWithSpace(PATIENT_COUNTRY.ToString()))
            {
                MessageLBL.Text = "Please Enter characters only in Country." + "-Row No:" + (i - 1);
                return false;
            }
            if (ADDRESS.ToString().Trim().Length < 3)
            {
                MessageLBL.Text = "Please Enter the Address." + "-Row No:" + (i - 1);
                return false;
            }
            if (ADDRESS.ToString().Trim().Length > 0 && !objHelperBAL.checkSpecialChar(ADDRESS.ToString()))
            {
                MessageLBL.Text = specialCharError + " in Address." + "-Row No:" + (i - 1);
                return false;
            }
            if (MOBILE.ToString().Trim().Length < 10)
            {
                MessageLBL.Text = "Please Enter 10 Digit Mobile Number." + "-Row No:" + (i - 1);
                return false;
            }
            if (MOBILE.ToString().Trim().Length > 0 && MOBILE.ToString().Trim().Length < 10)
            {
                MessageLBL.Text = "Please Enter Valid 10 Digit Mobile Number." + "-Row No:" + (i - 1);
                return false;
            }
            if (MOBILE.ToString().Trim().Length == 10 && !objHelperBAL.checkNumeric(MOBILE.ToString().Trim()))
            {
                MessageLBL.Text = "Please Enter Valid Member Mobile No [ in Numbers ]." + "-Row No:" + (i - 1);
                return false;
            }
            if (EMAIL.ToString().Trim().Length > 0 && !objHelperBAL.IsEmail(EMAIL.ToString().Trim()))
            {
                MessageLBL.Text = "Please Enter Valid Email id." + "-Row No:" + (i - 1);
                return false;
            }
            if (EMAIL.ToString().Trim().Length > 0 && objHelperBAL.CheckBlackList(EMAIL.ToString().Trim()))
            {
                MessageLBL.Text = specialCharError + " in Email id." + "-Row No:" + (i - 1);
                return false;
            }
            if (CARD_ISSUE_DATE.ToString().Length > 0)
            {
                string format = "dd/MM/yyyy";
                DateTime aDate;
                string admdate = CARD_ISSUE_DATE.ToString();
                if (DateTime.TryParseExact(admdate, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out aDate))
                {
                }
                else
                {
                    MessageLBL.Text = "Card Issue Date format is wrong." + "-Row No:" + (i - 1);
                    return false;
                }
            }
            //if (txtInsurComp.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtInsurComp.Text.Trim()))
            //{
            //    MessageLBL.Text = specialCharError + " in Insurance Company.";
            //    return false;
            //}
            if (DATE_REPORTING_NWH.ToString().Length > 0)
            {
                string format = "dd/MM/yyyy";
                DateTime aDate;
                string admdate = DATE_REPORTING_NWH.ToString();
                if (DateTime.TryParseExact(admdate, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out aDate))
                {
                }
                else
                {
                    MessageLBL.Text = "Reporting Date format is wrong." + "-Row No:" + (i - 1);
                    return false;
                }
            }
            if (PATIENT_IP_NO.ToString().Trim().Length < 3)
            {
                MessageLBL.Text = "Please Enter the Patient DC No." + "-Row No:" + (i - 1);
                return false;
            }
            if (PATIENT_IP_NO.ToString().Trim().Length > 0 && !objHelperBAL.checkSpecialChar(PATIENT_IP_NO.ToString().Trim()))
            {
                MessageLBL.Text = specialCharError + " in Patient DC No." + "-Row No:" + (i - 1);
                return false;
            }
            if (String.IsNullOrEmpty(REFERAL_TYPE.ToString()))
            {
                MessageLBL.Text = "Please Select Referrer Type." + "-Row No:" + (i - 1);
                return false;
            }
            //dtReferral
            DataRow[] result = dtReferralType.Select("REFERRAL_TYPE='" + REFERAL_TYPE.ToString() + "'");
            if (result.Length == 0)
            {
                MessageLBL.Text = "Invalid Referrer Type." + "-Row No:" + (i - 1);
                return false;
            }

            if (DATE_OF_REFERAL.ToString().Length > 0)
            {
                string format = "dd/MM/yyyy";
                DateTime aDate;
                string admdate = DATE_OF_REFERAL.ToString();
                if (DateTime.TryParseExact(admdate, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out aDate))
                {
                }
                else
                {
                    MessageLBL.Text = "Date of Referal Date format is wrong." + "-Row No:" + (i - 1);
                    return false;
                }
            }

            string REF_HOSPCODE = string.Empty;
            if (dtReferredHosp != null)
            {
                DataRow[] refHospResult = dtReferredHosp.Select("HOSPNAME='" + REF_HOSPNAME + "'");
                if (refHospResult.Length > 0)
                {
                    REF_HOSPCODE = refHospResult[0]["HOSPCODE"].ToString();
                }
                //if (refHospResult.Length == 0)
                //{
                //    MessageLBL.Text = "Invalid Referrer Hospital." + "-Row No:" + (i - 1);
                //    return false;
                //}
            }
            //else
            //{
            //    MessageLBL.Text = "Invalid Referrer Hospital." + "-Row No:" + (i - 1);
            //    return false;
            //}

            if (REF_HOSPNAME.ToString().Trim().Length > 0 && !objHelperBAL.checkSpecialChar(REF_HOSPNAME.ToString()))
            {
                MessageLBL.Text = specialCharError + " in Referred Hospital." + "-Row No:" + (i - 1);
                return false;
            }
            if (REF_HOSPCODE_LOC.ToString().Trim().Length > 0 && !objHelperBAL.checkSpecialChar(REF_HOSPCODE_LOC.ToString().Trim()))
            {
                MessageLBL.Text = specialCharError + " in Location." + "-Row No:" + (i - 1);
                return false;
            }
            if (REF_HOSPCODE_ADD.ToString().Trim().Length > 0 && !objHelperBAL.checkSpecialChar(REF_HOSPCODE_ADD.ToString().Trim()))
            {
                MessageLBL.Text = specialCharError + " in Hospital Address." + "-Row No:" + (i - 1);
                return false;
            }
            if (REF_HOSPCODE_PHNO.ToString().Trim().Length < 3)
            {
                MessageLBL.Text = "Please Enter the Referr Contact / Mobile No." + "-Row No:" + (i - 1);
                return false;
            }
            if (REF_HOSPCODE_PHNO.ToString().Trim().Length > 0 && REF_HOSPCODE_PHNO.ToString().Trim().Length < 10)
            {
                MessageLBL.Text = "Please Enter Valid 10 Digit Referr Contact / Mobile No." + "-Row No:" + (i - 1);
                return false;
            }
            if (REF_HOSPCODE_PHNO.ToString().Trim().Length == 10 && !objHelperBAL.checkNumeric(REF_HOSPCODE_PHNO.ToString().Trim()))
            {
                MessageLBL.Text = "Please Enter Valid Member Referr Contact / Mobile No [ in Numbers ]." + "-Row No:" + (i - 1);
                return false;
            }

            if (REF_DOCTOR.ToString().Length < 3)
            {
                MessageLBL.Text = "Please Enter Referred Doctor." + "-Row No:" + (i - 1);
                return false;
            }
            if (REF_DOCTOR.ToString().Trim().Length > 0 && !objHelperBAL.checkSpecialChar(REF_DOCTOR.ToString().Trim()))
            {
                MessageLBL.Text = specialCharError + " in Referred Doctor." + "-Row No:" + (i - 1);
                return false;
            }
            if (DOCTORREGNO.ToString().Length < 3)
            {
                MessageLBL.Text = "Please Enter Referred Doctor's Registration Number" + "-Row No:" + (i - 1);
                return false;
            }
            if (DOCTORREGNO.ToString().Trim().Length > 0 && !objHelperBAL.checkSpecialChar(DOCTORREGNO.ToString().Trim()))
            {
                MessageLBL.Text = specialCharError + " in Referred Doctor's Registration Number." + "-Row No:" + (i - 1);
                return false;
            }
            if (REFERAL_ID.ToString().Trim().Length > 0 && !objHelperBAL.checkSpecialChar(REFERAL_ID.ToString().Trim()))
            {
                MessageLBL.Text = specialCharError + " in Referal ID." + "-Row No:" + (i - 1);
                return false;
            }
            if (REFERRER_REMARKS.ToString().Trim().Length > 0 && !objHelperBAL.checkSpecialChar(REFERRER_REMARKS.ToString().Trim()))
            {
                MessageLBL.Text = specialCharError + " in Referal Remarks." + "-Row No:" + (i - 1);
                return false;
            }
        }
        return true;
    }

    private bool FinalValidation(DataRow dr, string specialCharError, System.Data.DataTable dtZone, System.Data.DataTable dtCardType, System.Data.DataTable dtFamilyType, System.Data.DataTable dtMaritalStatus, System.Data.DataTable dtCaste, System.Data.DataTable dtRelation, System.Data.DataTable dtReferralType, System.Data.DataTable dtReferredHosp)
    {
        objHelperBAL = new HelperBAL();
        if (!(dr["CMCHIS_TYPE"].ToString().Equals("CMCHIS") || dr["CMCHIS_TYPE"].ToString().Equals("NON CMCHIS")))
        {
            MessageLBL.Text  = "Please Select CMCHIS/NON CMCHIS ";
            return false;
        }
        if (dr["CMCHIS_TYPE"].ToString() == "CMCHIS")
        {
            if (dr["PR_TPAID"].ToString().Length > 3 && !(dr["PR_TPAID"].ToString().Trim().StartsWith("01")))
            {
                MessageLBL.Text = "URN No should starts with 01 for CMCHIS Beneficiaries.";
                return false;
            }
        }
        if (dr["CMCHIS_TYPE"].ToString() == "NON CMCHIS")
        {
            if (dr["PR_TPAID"].ToString().Trim().Length > 3 && !(dr["PR_TPAID"].ToString().Trim().StartsWith("04") || dr["PR_TPAID"].ToString().Trim().StartsWith("05") || dr["PR_TPAID"].ToString().Trim().StartsWith("06")))
            {
                MessageLBL.Text = "URN No should starts with 04 (or) 05 (or) 06 for NON CMCHIS Beneficiaries.";
                return false;
            }
        }

        long num;
        if (dr["PR_TPAID"].ToString().Trim().Length < 3)
        {
            MessageLBL.Text = "Please Enter URN No.";
            return false;
        }
        if (dr["PR_TPAID"].ToString().Trim().Length != 22 && dr["PR_TPAID"].ToString().Trim().Length > 0)
        {
            MessageLBL.Text = "Please Enter URN No (22 chr.).";
            return false;
        }
        if (!objHelperBAL.checkNumeric(dr["PR_TPAID"].ToString().Trim()))
        {
            MessageLBL.Text = "Please Enter the URN No in Numbers.";
            return false;
        }
        if (dr["FAMILY_CARD_NO"].ToString().Trim().Length < 3)
        {
            MessageLBL.Text = "Please Enter Family Card No.";
            return false;
        }
        if (dr["FAMILY_CARD_NO"].ToString().Trim().Length > 0 && !objHelperBAL.checkSpecialChar(dr["FAMILY_CARD_NO"].ToString().Trim()))
        {
            MessageLBL.Text = specialCharError + " in Ration Card No./Family Card No.";
            return false;
        }
        if (DdlProvider.SelectedIndex == 0)
        {
            MessageLBL.Text = "Please Select Tpa/Payer.";
            return false;
        }
        if (!String.IsNullOrEmpty(dr["AADHAR_CARD_NO"].ToString()) && IsNumeric(dr["AADHAR_CARD_NO"].ToString()) == false)
        {
            MessageLBL.Text = "Please Enter Aadhar CardNo in Numbers.";
            return false;
        }
        if (!String.IsNullOrEmpty(dr["AADHAR_CARD_NO"].ToString()) && dr["AADHAR_CARD_NO"].ToString().Length != 12 && dr["AADHAR_CARD_NO"].ToString().Length > 0)
        {
            MessageLBL.Text = "Please Enter 12 digit Aadhar CardNo.";
            return false;
        }       

        if (String.IsNullOrEmpty(dr["FAMILY_CARD_TYPE"].ToString()))
        {
            MessageLBL.Text = "Please Select Card Type.";
            return false;
        }
        if (!String.IsNullOrEmpty(dr["FAMILY_CARD_TYPE"].ToString()))
        {
            DataRow[] resultCardType = dtCardType.Select("CARDTYPE='" + dr["FAMILY_CARD_TYPE"].ToString() + "'");
            if (resultCardType.Length == 0)
            {
                MessageLBL.Text = "Invalid Card Type.";
                return false;
            }
        }

        if (dtFamilyType!=null && !String.IsNullOrEmpty(dr["FAMILY_TYPE"].ToString()))
        {
            DataRow[] resultFamilyType = dtFamilyType.Select("FAMILYNAME='" + dr["FAMILY_TYPE"].ToString() + "'");
            if (resultFamilyType.Length == 0)
            {
                MessageLBL.Text = "Invalid Family Type.";
                return false;
            }
        }

        if (!String.IsNullOrEmpty(dr["MARITAL_STATUS"].ToString()))
        {
            DataRow[] resultMStatus = dtMaritalStatus.Select("MARITAL_STATUS='" + dr["MARITAL_STATUS"].ToString() + "'");
            if (resultMStatus.Length == 0)
            {
                MessageLBL.Text = "Invalid Marital Status.";
                return false;
            }
        }

        //if (txtEnrolmentTypeDesc.Value.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtEnrolmentTypeDesc.Value))
        //{
        //    MessageLBL.Text = specialCharError + " in Enrolled Type .";
        //    return false;
        //}
        if (String.IsNullOrEmpty(dr["PAYER_ZONE"].ToString()))
        {
            MessageLBL.Text = "Please Select Payer Zone.";
            return false;
        }
        DataRow[] resultZone = dtZone.Select("TPAZONE='" + dr["PAYER_ZONE"].ToString() + "'");
        if (resultZone.Length == 0)
        {
            MessageLBL.Text = "Invalid Payer Zone.";
            return false;
        }

        if (dr["FAMILY_HEAD_NAME"].ToString().Trim().Length > 0 && !objHelperBAL.checkSpecialChar(dr["FAMILY_HEAD_NAME"].ToString()))
        {
            MessageLBL.Text = specialCharError + " in Family Head Name.";
            return false;
        }
        if (dr["PATIENT_NAME"].ToString().Trim().Length < 3)
        {
            MessageLBL.Text = "Please Enter the Patient Name.";
            return false;
        }
        if (!objHelperBAL.checkSpecialChar(dr["PATIENT_NAME"].ToString()))
        {
            MessageLBL.Text = specialCharError + " in Patient Name.";
            return false;
        }
        if (String.IsNullOrEmpty(dr["CASTE"].ToString()))
        {
            MessageLBL.Text = "Please Select Member Caste/Category.";
            return false;
        }
        if (!String.IsNullOrEmpty(dr["CASTE"].ToString()))
        {
            DataRow[] resultCaste = dtCaste.Select("CASTE='" + dr["CASTE"].ToString() + "'");
            if (resultCaste.Length == 0)
            {
                MessageLBL.Text = "Invalid Member Caste/Category.";
                return false;
            }
        }
        if (!String.IsNullOrEmpty(dr["RELATION_WITH_HEAD"].ToString()))
        {
            DataRow[] resultRelation = dtRelation.Select("RELATION_WITH_HEAD='" + dr["RELATION_WITH_HEAD"].ToString() + "'");
            if (resultRelation.Length == 0)
            {
                MessageLBL.Text = "Invalid Relationship with Family Head.";
                return false;
            }
        }

        if (dr["DATE_OF_BIRTH"].ToString().Trim().Length != 10 && dr["AGE"].ToString().Trim().Length < 1)
        {
            MessageLBL.Text = "Please Enter Date Of Birth(DD/MM/YYYY) or Age(in num).";
            return false;
        }
        if (dr["DATE_OF_BIRTH"].ToString().Length > 0)
        {
            string format = "yyyy-MM-dd HH:mm:ss";
            DateTime aDate;
            string admdate = dr["DATE_OF_BIRTH"].ToString();
            if (DateTime.TryParseExact(admdate, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out aDate))
            {
            }
            else
            {
                MessageLBL.Text = "DOB format is wrong.";
                return false;
            }
        }

        num = 0;
        if (dr["AGE"].ToString().Trim().Length > 0 && !Int64.TryParse(dr["AGE"].ToString().Trim(), out num))
        {
            MessageLBL.Text = "Please Enter Age In Number.";
            return false;
        }
        if (dr["AGE"].ToString().Length > 0 && String.IsNullOrEmpty(dr["age_time"].ToString()))
        {
            MessageLBL.Text = "Please Select Age (years/months/days).";
            return false;
        }
        if (dr["AGE"].ToString().Length == 0 && !String.IsNullOrEmpty(dr["age_time"].ToString()) || num == 0 && !String.IsNullOrEmpty(dr["age_time"].ToString()))
        {
            MessageLBL.Text = "Please Enter the Age.";
            return false;
        }
        if (dr["AGE"].ToString().Length > 0 && dr["AGE"].ToString().Trim().Length > 2)
        {
            MessageLBL.Text = "Age should be 1 or 2 digit only.";
            return false;
        }
        if (String.IsNullOrEmpty(dr["GENDER"].ToString()))
        {
            MessageLBL.Text = "Please Select Gender.";
            return false;
        }
        if (!(dr["GENDER"].ToString().Equals("Male") || dr["GENDER"].ToString().Equals("Female") || dr["GENDER"].ToString().Equals("Transgender")))
        {
            MessageLBL.Text = "Please Select Male/Female/Transgender ";
            return false;
        }

        if (dr["PATIENT_VILLAGE"].ToString().Trim().Length > 0)
        {
            string[] blacklist = new string[] { "'", "--", ";", "<", "/>", "/*", "*/" };
            for (int i = 0; i < blacklist.Length; i++)
            {
                if (dr["PATIENT_VILLAGE"].ToString().Trim().Contains(blacklist[i].ToString()))
                {
                    MessageLBL.Text = "Please Enter characters only in Village.";
                    return false;
                }
            }
        }
        if (dr["PATIENT_TALUK"].ToString().Trim().Length > 0 && !objHelperBAL.checkSpecialChar(dr["PATIENT_TALUK"].ToString()))
        {
            MessageLBL.Text = "Please Enter characters only in City.";
            return false;
        }
        if (dr["PATIENT_DISTRICT"].ToString().Trim().Length > 0 && !objHelperBAL.checkCharWithSpace(dr["PATIENT_DISTRICT"].ToString()))
        {
            MessageLBL.Text = "Please Enter characters only in District.";
            return false;
        }
        if (dr["PINCODE"].ToString().Trim().Length < 6)
        {
            MessageLBL.Text = "Please Enter 6 Digit Postal Code.";
            return false;
        }
        if (dr["PINCODE"].ToString().Trim().Length > 0 && dr["PINCODE"].ToString().Trim().Length < 6)
        {
            MessageLBL.Text = "Please Enter 6 Digit Postal Code in Numbers.";
            return false;
        }
        if (dr["PINCODE"].ToString().Trim().Length == 6 && !objHelperBAL.checkNumeric(dr["PINCODE"].ToString().Trim()))
        {
            MessageLBL.Text = "Please Enter Valid Postal Code [ in Numbers ].";
            return false;
        }
        if (dr["PATIENT_STATE"].ToString().Trim().Length > 0 && !objHelperBAL.checkCharWithSpace(dr["PATIENT_STATE"].ToString()))
        {
            MessageLBL.Text = "Please Enter characters only in State.";
            return false;
        }
        if (dr["PATIENT_COUNTRY"].ToString().Trim().Length > 0 && !objHelperBAL.checkCharWithSpace(dr["PATIENT_COUNTRY"].ToString()))
        {
            MessageLBL.Text = "Please Enter characters only in Country.";
            return false;
        }
        if (dr["ADDRESS"].ToString().Trim().Length < 3)
        {
            MessageLBL.Text = "Please Enter the Address.";
            return false;
        }
        if (dr["ADDRESS"].ToString().Trim().Length > 0 && !objHelperBAL.checkSpecialChar(dr["ADDRESS"].ToString()))
        {
            MessageLBL.Text = specialCharError + " in Address.";
            return false;
        }
        if (dr["MOBILE"].ToString().Trim().Length < 10)
        {
            MessageLBL.Text = "Please Enter 10 Digit Mobile Number.";
            return false;
        }
        if (dr["MOBILE"].ToString().Trim().Length > 0 && dr["MOBILE"].ToString().Trim().Length < 10)
        {
            MessageLBL.Text = "Please Enter Valid 10 Digit Mobile Number.";
            return false;
        }
        if (dr["MOBILE"].ToString().Trim().Length == 10 && !objHelperBAL.checkNumeric(dr["MOBILE"].ToString().Trim()))
        {
            MessageLBL.Text = "Please Enter Valid Member Mobile No [ in Numbers ].";
            return false;
        }
        if (dr["EMAIL"].ToString().Trim().Length > 0 && !objHelperBAL.IsEmail(dr["EMAIL"].ToString().Trim()))
        {
            MessageLBL.Text = "Please Enter Valid Email id.";
            return false;
        }
        if (dr["EMAIL"].ToString().Trim().Length > 0 && objHelperBAL.CheckBlackList(dr["EMAIL"].ToString().Trim()))
        {
            MessageLBL.Text = specialCharError + " in Email id.";
            return false;
        }
        if (dr["CARD_ISSUE_DATE"].ToString().Length > 0)
        {
            string format = "yyyy-MM-dd HH:mm:ss";
            DateTime aDate;
            string admdate = dr["CARD_ISSUE_DATE"].ToString();
            if (DateTime.TryParseExact(admdate, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out aDate))
            {
            }
            else
            {
                MessageLBL.Text = "Card Issue Date format is wrong.";
                return false;
            }
        }
        //if (txtInsurComp.Text.Trim().Length > 0 && !objHelperBAL.checkSpecialChar(txtInsurComp.Text.Trim()))
        //{
        //    MessageLBL.Text = specialCharError + " in Insurance Company.";
        //    return false;
        //}
        if (dr["DATE_REPORTING_NWH"].ToString().Length > 0)
        {
            string format = "yyyy-MM-dd HH:mm:ss";
            DateTime aDate;
            string admdate = dr["DATE_REPORTING_NWH"].ToString();
            if (DateTime.TryParseExact(admdate, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out aDate))
            {
            }
            else
            {
                MessageLBL.Text = "Reporting Date format is wrong.";
                return false;
            }
        }
        if (dr["PATIENT_IP_NO"].ToString().Trim().Length < 3)
        {
            MessageLBL.Text = "Please Enter the Patient DC No.";
            return false;
        }
        if (dr["PATIENT_IP_NO"].ToString().Trim().Length > 0 && !objHelperBAL.checkSpecialChar(dr["PATIENT_IP_NO"].ToString().Trim()))
        {
            MessageLBL.Text = specialCharError + " in Patient DC No.";
            return false;
        }
        if (String.IsNullOrEmpty(dr["REFERAL_TYPE"].ToString()))
        {
            MessageLBL.Text = "Please Select Referrer Type.";
            return false;
        }
        //dtReferral
        DataRow[] result = dtReferralType.Select("REFERRAL_TYPE='" + dr["REFERAL_TYPE"].ToString() + "'");
        if(result.Length == 0)
        {
            MessageLBL.Text = "Invalid Referrer Type.";
            return false;
        }

        if (dr["DATE_OF_REFERAL"].ToString().Length > 0)
        {
            string format = "yyyy-MM-dd HH:mm:ss";
            DateTime aDate;
            string admdate = dr["DATE_OF_REFERAL"].ToString();
            if (DateTime.TryParseExact(admdate, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out aDate))
            {
            }
            else
            {
                MessageLBL.Text = "Date of Referal Date format is wrong.";
                return false;
            }
        }

        //if (dtReferredHosp != null)
        //{
        //    DataRow[] refHospResult = dtReferredHosp.Select("HOSPNAME='" + dr["REF_HOSPNAME"] + "'");
        //    if (refHospResult.Length == 0)
        //    {
        //        MessageLBL.Text = "Invalid Referrer Hospital.";
        //        return false;
        //    }
        //}
        //else
        //{
        //    MessageLBL.Text = "Invalid Referrer Hospital.";
        //    return false;
        //}

        if (dr["REF_HOSPNAME"].ToString().Trim().Length > 0 && !objHelperBAL.checkSpecialChar(dr["REF_HOSPNAME"].ToString()))
        {
            MessageLBL.Text = specialCharError + " in Referred Hospital.";
            return false;
        }
        if (dr["REF_HOSPCODE_LOC"].ToString().Trim().Length > 0 && !objHelperBAL.checkSpecialChar(dr["REF_HOSPCODE_LOC"].ToString().Trim()))
        {
            MessageLBL.Text = specialCharError + " in Location.";
            return false;
        }
        if (dr["REF_HOSPCODE_ADD"].ToString().Trim().Length > 0 && !objHelperBAL.checkSpecialChar(dr["REF_HOSPCODE_ADD"].ToString().Trim()))
        {
            MessageLBL.Text = specialCharError + " in Hospital Address.";
            return false;
        }
        if (dr["REF_HOSPCODE_PHNO"].ToString().Trim().Length < 3)
        {
            MessageLBL.Text = "Please Enter the Referr Contact / Mobile No.";
            return false;
        }
        if (dr["REF_HOSPCODE_PHNO"].ToString().Trim().Length > 0 && dr["REF_HOSPCODE_PHNO"].ToString().Trim().Length < 10)
        {
            MessageLBL.Text = "Please Enter Valid 10 Digit Referr Contact / Mobile No.";
            return false;
        }
        if (dr["REF_HOSPCODE_PHNO"].ToString().Trim().Length == 10 && !objHelperBAL.checkNumeric(dr["REF_HOSPCODE_PHNO"].ToString().Trim()))
        {
            MessageLBL.Text = "Please Enter Valid Member Referr Contact / Mobile No [ in Numbers ].";
            return false;
        }

        if (dr["REF_DOCTOR"].ToString().Length < 3)
        {
            MessageLBL.Text = "Please Enter Referred Doctor.";
            return false;
        }
        if (dr["REF_DOCTOR"].ToString().Trim().Length > 0 && !objHelperBAL.checkSpecialChar(dr["REF_DOCTOR"].ToString().Trim()))
        {
            MessageLBL.Text = specialCharError + " in Referred Doctor.";
            return false;
        }
        if (dr["DOCTORREGNO"].ToString().Length < 3)
        {
            MessageLBL.Text = "Please Enter Referred Doctor's Registration Number";
            return false;
        }
        if (dr["DOCTORREGNO"].ToString().Trim().Length > 0 && !objHelperBAL.checkSpecialChar(dr["DOCTORREGNO"].ToString().Trim()))
        {
            MessageLBL.Text = specialCharError + " in Referred Doctor's Registration Number.";
            return false;
        }
        if (dr["REFERAL_ID"].ToString().Trim().Length > 0 && !objHelperBAL.checkSpecialChar(dr["REFERAL_ID"].ToString().Trim()))
        {
            MessageLBL.Text = specialCharError + " in Referal ID.";
            return false;
        }
        if (dr["REFERRER_REMARKS"].ToString().Trim().Length > 0 && !objHelperBAL.checkSpecialChar(dr["REFERRER_REMARKS"].ToString().Trim()))
        {
            MessageLBL.Text = specialCharError + " in Referal Remarks.";
            return false;
        }

        return true;

    }


    public static bool IsNumeric(string checkvalue)
    {
        return System.Text.RegularExpressions.Regex.IsMatch(checkvalue, @"^[0-9]+$");
    }
    #endregion
    #region Generate Template
    private System.Data.DataTable getTemplate()
    {
        System.Data.DataTable dt = new System.Data.DataTable("Sheet1");
        try
        {
            dt.Columns.Add("CMCHIS_TYPE", System.Type.GetType("System.String"));
            dt.Columns.Add("PR_TPAID", System.Type.GetType("System.String"));
            dt.Columns.Add("FAMILY_CARD_NO", System.Type.GetType("System.String"));
            dt.Columns.Add("AADHAR_CARD_NO", System.Type.GetType("System.String"));

            dt.Columns.Add("FAMILY_CARD_TYPE", System.Type.GetType("System.String"));
            dt.Columns.Add("FAMILY_TYPE", System.Type.GetType("System.String"));
            dt.Columns.Add("PAYER_ZONE", System.Type.GetType("System.String"));

            dt.Columns.Add("PATIENT_NAME", System.Type.GetType("System.String"));
            dt.Columns.Add("AGE", System.Type.GetType("System.String"));
            dt.Columns.Add("age_time", System.Type.GetType("System.String"));
            dt.Columns.Add("DATE_OF_BIRTH", System.Type.GetType("System.String"));
            dt.Columns.Add("GENDER", System.Type.GetType("System.String"));
            dt.Columns.Add("CASTE", System.Type.GetType("System.String"));
            dt.Columns.Add("ADDRESS", System.Type.GetType("System.String"));
            dt.Columns.Add("PINCODE", System.Type.GetType("System.String"));
            dt.Columns.Add("MOBILE", System.Type.GetType("System.String"));
            dt.Columns.Add("PATIENT_IP_NO", System.Type.GetType("System.String"));

            dt.Columns.Add("MARITAL_STATUS", System.Type.GetType("System.String"));
            dt.Columns.Add("FAMILY_HEAD_NAME", System.Type.GetType("System.String"));
            dt.Columns.Add("RELATION_WITH_HEAD", System.Type.GetType("System.String"));

            dt.Columns.Add("IS_CHILD", System.Type.GetType("System.String"));
            dt.Columns.Add("EMAIL", System.Type.GetType("System.String"));
            dt.Columns.Add("PATIENT_VILLAGE", System.Type.GetType("System.String"));
            dt.Columns.Add("PATIENT_TALUK", System.Type.GetType("System.String"));
            dt.Columns.Add("PATIENT_DISTRICT", System.Type.GetType("System.String"));
            dt.Columns.Add("PATIENT_STATE", System.Type.GetType("System.String"));
            dt.Columns.Add("PATIENT_COUNTRY", System.Type.GetType("System.String"));            

            dt.Columns.Add("CARD_ISSUE_DATE", System.Type.GetType("System.String"));
            dt.Columns.Add("DATE_REPORTING_NWH", System.Type.GetType("System.String"));

            dt.Columns.Add("REFERAL_TYPE", System.Type.GetType("System.String"));
            dt.Columns.Add("DATE_OF_REFERAL", System.Type.GetType("System.String"));
            dt.Columns.Add("REF_HOSPCODE", System.Type.GetType("System.String"));
            dt.Columns.Add("REF_HOSPNAME", System.Type.GetType("System.String"));
            dt.Columns.Add("REF_HOSPCODE_LOC", System.Type.GetType("System.String"));
            dt.Columns.Add("REF_HOSPCODE_ADD", System.Type.GetType("System.String"));
            dt.Columns.Add("REF_HOSPCODE_PHNO", System.Type.GetType("System.String"));
            dt.Columns.Add("REF_DOCTOR", System.Type.GetType("System.String"));
            dt.Columns.Add("DOCTORREGNO", System.Type.GetType("System.String"));
            dt.Columns.Add("REFERAL_ID", System.Type.GetType("System.String"));
            dt.Columns.Add("REFERRER_REMARKS", System.Type.GetType("System.String"));
            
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
            Response.AppendHeader("Content-disposition", "attachment; filename=DcDraftBulk_Template.xlsx");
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


    private System.Data.DataTable getMaritalStatus()
    {
        objHelperBAL = new HelperBAL();
        System.Data.DataTable dt = new System.Data.DataTable();
        dt.Columns.Add("MARITAL_STATUS", System.Type.GetType("System.String"));
        try
        {
            ListItem[] ms = objHelperBAL.GetMaritalStatus();
            for (int i = 0; i < ms.Length; i++)
            {
                DataRow dr = dt.NewRow();
                dr["MARITAL_STATUS"] = ms[i];
                dt.Rows.Add(dr);
            }
        }
        finally
        {
            objHelperBAL = null;
        }
        return dt;
    }

    private System.Data.DataTable getCaste()
    {
        objHelperBAL = new HelperBAL();
        System.Data.DataTable dt = new System.Data.DataTable();
        dt.Columns.Add("CASTE", System.Type.GetType("System.String"));
        try
        {
            ListItem[] ms = objHelperBAL.GetCaste();
            for (int i = 0; i < ms.Length; i++)
            {
                DataRow dr = dt.NewRow();
                dr["CASTE"] = ms[i];
                dt.Rows.Add(dr);
            }
        }
        finally
        {
            objHelperBAL = null;
        }
        return dt;
    }

    private System.Data.DataTable getRelation()
    {
        objHelperBAL = new HelperBAL();
        System.Data.DataTable dt = new System.Data.DataTable();
        dt.Columns.Add("RELATION_WITH_HEAD", System.Type.GetType("System.String"));
        try
        {
            ListItem[] ms = objHelperBAL.GetRelation();
            for (int i = 0; i < ms.Length; i++)
            {
                DataRow dr = dt.NewRow();
                dr["RELATION_WITH_HEAD"] = ms[i];
                dt.Rows.Add(dr);
            }
        }
        finally
        {
            objHelperBAL = null;
        }
        return dt;
    }

    private System.Data.DataTable getCardType(string entitycode)
    {
        System.Data.DataTable dt = null;
        MasterCardBAL objMasterCardBAL = new MasterCardBAL();
        try
        {
            string cachekey = entitycode + "EnablePayerCardType";
            if (Cache[cachekey] == null)
            {
                objMasterCardBAL.GetCardType(entitycode);
            }
            string cardtypeenable = Convert.ToString(Cache[cachekey]);
            //if (cardtypeenable == "Y")
            {
                cachekey = entitycode + "_PayerCardType";
                if (Cache[cachekey] == null)
                {
                    objMasterCardBAL.GetCardType(entitycode);
                }
                dt = (System.Data.DataTable)Cache[cachekey];
            }
        }
        finally
        {
            objMasterCardBAL = null;
        }
        return dt;
    }

    private System.Data.DataTable getFamilyType(string entitycode)
    {
        System.Data.DataTable dt = null;
        FamilyMasterBAL objFamilyMasterBAL = new FamilyMasterBAL();
        try
        {
             string cachekey = entitycode + "EnablePayerFamilyType";
            if (Cache[cachekey] == null)
            {
                objFamilyMasterBAL.GetFamilyType(entitycode);
            }

            string cardtypeenable = Convert.ToString(Cache[cachekey]);
            //if (cardtypeenable == "Y")
            {
                cachekey = entitycode + "_PayerFamilyType";
                if (Cache[cachekey] == null)
                {
                    objFamilyMasterBAL.GetFamilyType(entitycode);
                }
                dt = (System.Data.DataTable)Cache[cachekey];
            }
        }
        finally
        {
            objFamilyMasterBAL = null;
        }
        return dt;
    }

    private System.Data.DataTable getZone(string payercode)
    {
        ZoneBAL objZoneBAL = new ZoneBAL();
        System.Data.DataTable zonedt = null;
        System.Data.DataTable dt = new System.Data.DataTable();
        dt.Columns.Add("TPAZONE", System.Type.GetType("System.String"));
        try
        {
            if (Cache["AffZone"] == null)
            {
                objZoneBAL.GetAffZone();
            }
            zonedt = new System.Data.DataTable();
            zonedt = (System.Data.DataTable)Cache["AffZone"];
            bool zoneflag = false;
            int i = 0;
            var zonelist = new List<string>();
            foreach (DataRow row in zonedt.Rows)
            {
                if (row["PAYERCODE"].ToString().Equals(payercode))
                {
                    zoneflag = true;
                    string[] Zonename = row["ZONENAME"].ToString().Split('|');
                    for (i = 0; i < Zonename.Length; i++)
                    {
                        DataRow dr = dt.NewRow();
                        dr["TPAZONE"] = Zonename[i];
                        dt.Rows.Add(dr);
                    }
                    break;
                }
            }
            if (!zoneflag)
            {
                if (Application["TPAZONE"] == null)
                {
                    Application["TPAZONE"] = objZoneBAL.GetTPAZone();
                }
                System.Data.DataTable dtZn = (System.Data.DataTable)Application["TPAZONE"];
                for (i = 0; i < dtZn.Rows.Count; i++)
                {
                    DataRow dr = dt.NewRow();
                    dr["TPAZONE"] = dtZn.Rows[i]["TPAZONE"].ToString();
                    dt.Rows.Add(dr);
                }
            }

        }
        finally
        {
             objZoneBAL = null;
        }

        return dt;
    }

    private System.Data.DataTable getRereralDetails(string entitycode)
    {
        System.Data.DataTable dt = null;
        ReferralTypeMasterBAL objReferralTypeMasterBAL = new ReferralTypeMasterBAL();
        try
        {
            dt = objReferralTypeMasterBAL.FillReferralTypeDetails(entitycode);
            return dt;
        }
        finally
        {
            objReferralTypeMasterBAL = null;
        }
    }

    private System.Data.DataTable getReferredHospitalDetails(string entitycode)
    {
        System.Data.DataTable dt = null;
        OPPreauthDraftBAL objOPPreauthDraftBAL = new OPPreauthDraftBAL();
        try
        {
            string cachkey = entitycode + "_OP_REFERRED_HOSP";
            if (HttpRuntime.Cache[cachkey] == null)
            {
                objOPPreauthDraftBAL.GetReferredHospital(entitycode);
            }
            dt = (System.Data.DataTable)HttpRuntime.Cache[cachkey];
        }
        finally
        {
            objOPPreauthDraftBAL = null;
        }
        return dt;
    }

    private void GetAffiliatedProvider()
    {
        System.Data.DataTable AffInsDT = null;
        System.Data.DataTable getAffTPAdT = null;
        objNewEntityBAL = new NewEntityBAL();
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            string keyEntityCodeCahe = entitycode + "_DC_AFF";
            if (Cache[keyEntityCodeCahe] == null)
            {
                getAffTPAdT = objNewEntityBAL.getaffTPA(entitycode);
                Cache.Insert(keyEntityCodeCahe, getAffTPAdT, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
            }
            getAffTPAdT = new System.Data.DataTable();
            getAffTPAdT = (System.Data.DataTable)Cache[keyEntityCodeCahe];
            DdlProvider.DataSource = getAffTPAdT;
            DdlProvider.DataTextField = Convert.ToString(getAffTPAdT.Columns[1]);
            DdlProvider.DataValueField = Convert.ToString(getAffTPAdT.Columns[0]);
            DdlProvider.DataBind();
            DdlProvider.Items.Insert(0, "Select TPA");
            DdlProvider.Items[0].Value = "0";

            if (DdlProvider.Items.Count < 3)
            {
                DdlProvider.ClearSelection();
                DdlProvider.Enabled = false;
                DdlProvider.SelectedIndex = 1;

            }
        }
        finally
        {
            if (getAffTPAdT != null) getAffTPAdT.Dispose();
            if (AffInsDT != null) AffInsDT.Dispose();
            objNewEntityBAL = null;
        }
    }

}
