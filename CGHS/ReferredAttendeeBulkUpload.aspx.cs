/*'**************************************************************************************************
'   File Name			: ReferredAttendeeBulkUpload.aspx.cs
'   Author Name		    : Raj Kumar Sharma  
'   Date of creation	: 26/03/2013  
'   Summary				: Referred Attendee Bulk Upload Page
'   Revision History    : 1
'   Date                Changed By              Summary
'--------------------------------------------------------------------------
' [date changed]        [name]           		[summary of change made. You can place the 
'												 Issue number if change is made against any
'												 Issue else place a summary of change made.]
 * 29/03/2013            Raj Kumar Sharma        Page design and technical design and develop  
 * ' **************************************************************************************************/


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


public partial class CGHS_ReferredAttendeeBulkUpload : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    ReferredAttendeeBulkUploadBAL ObjReferredAttendeeBulkUploadBAL = null;
    HelperDateUI objHelperDateUI = null;
    int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region EVENT METHODS
    
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            Lblmsg.Text = "";
            if (Session["userid"] == null)
            {
                Response.Redirect(logoutUrlSession);
            }
            else if (!objUserBAL.isPageExits(Session["entitytype"].ToString(), Session["userrole"].ToString(), System.IO.Path.GetFileName(Request.Path)))
            {
                Response.Redirect(logoutUrl);
            }
            else
            {
                Table1.Visible = false;
                trFailed.Visible = false;
                if (!IsPostBack)
                {
                  
                    FillTemplate();
                    trFailed.Visible = false;
                    Table1.Visible = false;
                }
                fillGV();
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Exception. Please inform the IT Team. " + ex.Message; ;
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team. " + ex.Message;
        }
    }

    protected void BTNUpdate_OnCLICK(object sender, EventArgs e)
    {
        try
        {
            UploadAttendees();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be network problem. Please try again. " + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an exception. " + ex.ToString();
        }

    }
    
    protected void Onclick_btndownloadTemplate(object sender, EventArgs e)
    {
        System.Data.DataTable DBTemplateDt = null;
        try
        {
            string keyRefAttendeeBulkUpldTmplteCache = "ReferredAttendeeBulkUpload_Template";
            DBTemplateDt = new System.Data.DataTable();
            if (Cache[keyRefAttendeeBulkUpldTmplteCache] == null)
            {
                FillTemplate();
                
            }
            DBTemplateDt = (System.Data.DataTable)Cache[keyRefAttendeeBulkUpldTmplteCache];
            System.Data.DataTable dt = new System.Data.DataTable("Sheet1");
           
            for(int count =0; count < DBTemplateDt.Rows.Count; count++)
            {
                DataColumn dc = new DataColumn(Convert.ToString(DBTemplateDt.Rows[count]["EXCELCOL_HEADER"]));
                dt.Columns.Add(dc);
            }
            string strBody = new HelperBAL().DataTable2ExcelString(dt);
            Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            Response.AppendHeader("Content-disposition", "attachment; filename=ReferredAttendeeBulkUpload.xls");
            Response.Write(strBody);
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be network problem. Please try again. " + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an exception. " + ex.ToString();
        }

    }

    protected void OnClick_btnTotalfailedAttendees(object sender, EventArgs e)
    {
        System.Data.DataTable DBTemplateDt = null;
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            DBTemplateDt = new System.Data.DataTable();
            string InvalidDataCache = entitycode + "UploadHCFailed";
            System.Data.DataTable dt = new System.Data.DataTable("Sheet1");
            if (Cache[InvalidDataCache] != null)
            {
                dt = (System.Data.DataTable)Cache[InvalidDataCache];
            }
           
            string strBody = new HelperBAL().DataTable2ExcelString(dt);
            Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            Response.AppendHeader("Content-disposition", "attachment; filename=ReferredAttendeeFailedBulkUpload.xls");
            Response.Write(strBody);
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be network problem. Please try again. " + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an exception. " + ex.ToString();
        }
    }

    protected void OnClick_btnSuccesFullAttendee(object sender, EventArgs e)
    {
        
        try
        {
            FillSuccessfullyUploaded();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be network problem. Please try again. " + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an exception. " + ex.ToString();
        }
    }

    protected void GVAttendee_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Download")
        {
            ViewState["FILENAME"] = e.CommandArgument.ToString();
            Download_Click(e.CommandArgument.ToString());
        }
    }

    protected void Download_Click(string filename)
    {

        string fixedpath = ConfigurationManager.AppSettings["HCLocation"];

        System.Data.DataTable dt = new System.Data.DataTable("Sheet1");
        ObjReferredAttendeeBulkUploadBAL = new ReferredAttendeeBulkUploadBAL();
        dt = ObjReferredAttendeeBulkUploadBAL.getAttendees(filename);
        objHelperDateUI = new HelperDateUI();
        string buff = ViewState["FILENAME"].ToString();
        System.Data.DataTable DBTemplateDt = null;
        try
        {

            if (dt.Rows.Count > 0)
            {
               

                dt.Columns["ATTENDENAME"].ColumnName = "Attendee Name";
                dt.Columns["TPA_ID"].ColumnName = "URN";
                dt.Columns["CARD_TYPE"].ColumnName = "Card Type";
                dt.Columns["CARD_NO"].ColumnName = "Card Number";
                dt.Columns["CONTACTNO"].ColumnName = "Contact no";
                dt.Columns["AGE"].ColumnName = "Age";
                dt.Columns["GENDER"].ColumnName = "Gender";
                dt.Columns["PROVISIONAL_DIAGNOSIS"].ColumnName = "Provisional Diagnosis";
                dt.Columns["SCREENING_DOC"].ColumnName = "Screening Doctor";
                dt.Columns["REFERRAL_STATUS"].ColumnName = "Referral Status";
                dt.Columns["REFERRED_HOSP"].ColumnName = "Referred Hospital";
                dt.Columns["PATIENT_DISTRICT"].ColumnName = "Zone";
                dt.Columns["ADDRESS"].ColumnName = "ADDRESS";
                dt.Columns["HEALTHCAMPREFERRALDATE"].ColumnName = "Referred Date(mm/dd/yyyy)";
               
            }
            string strBody = new HelperBAL().DataTable2ExcelString(dt);
            Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            Response.AppendHeader("Content-disposition", "attachment; filename=ReferredBulkUpload.xls");
            Response.Write(strBody);

        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    #endregion

    #region PRIVATE METHODS
   
    private void FillTemplate()
    {
        System.Data.DataTable dt = null;
        try
        {
            dt = new System.Data.DataTable();
            ObjReferredAttendeeBulkUploadBAL = new ReferredAttendeeBulkUploadBAL();
            dt = ObjReferredAttendeeBulkUploadBAL.getTemplate();
            string keyRefAttendeeBulkUpldTmplteCache = "ReferredAttendeeBulkUpload_Template";
            HttpRuntime.Cache.Insert(keyRefAttendeeBulkUpldTmplteCache, dt, null, DateTime.Now.AddHours(1), TimeSpan.Zero);
      
        }
        catch (Exception ex)
        {
            throw ex;
        }
       
    }

    private void UploadAttendees()
    {
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            objHelperDateUI = new HelperDateUI();
            CultureInfo culture = new CultureInfo("ru-RU");
            string userid = Convert.ToString(Session["userid"]);
            ObjReferredAttendeeBulkUploadBAL = new ReferredAttendeeBulkUploadBAL();
            #region Getting Excel Template info

            System.Data.DataTable DBTemplateDt = null;
            string keyRefAttendeeBulkUpldTmplteCache = "ReferredAttendeeBulkUpload_Template";
            DBTemplateDt = new System.Data.DataTable();
            if (Cache[keyRefAttendeeBulkUpldTmplteCache] == null)
            {
                FillTemplate();
            }
            DBTemplateDt = (System.Data.DataTable)Cache[keyRefAttendeeBulkUpldTmplteCache];

            
            #endregion

            if (DBTemplateDt.Rows.Count > 0)
            {
                #region IF TEMPLATE COLUMN EXISTS

                if (FileUpload1.HasFile)
                {
                    if ((FileUpload1.PostedFile.ContentLength > 0) && (FileUpload1.PostedFile.ContentLength < UploadFileMaxSize))
                    {
                        string extension = System.IO.Path.GetExtension(FileUpload1.PostedFile.FileName);

                        #region CHECK EXCEL FILE EXTENSION
                        if (extension.ToLower().Equals(".xlsx") || (extension.ToLower().Equals(".csv")))
                        {
                            //string SaveLocation = ConfigurationManager.AppSettings["HealthCampFilesLocation"] + "\\";
                            string SaveLocation = ConfigurationManager.AppSettings["HCLocation"] + "\\";

                            string filename = entitycode + "_" + DateTime.Now.ToString("yyyyMMddhhmmssffffff") + "_" + System.IO.Path.GetFileName(FileUpload1.PostedFile.FileName);
                            #region CHECK SPECIAL CHARACTER
                            if (filename.Contains("&"))
                            {
                                filename = filename.Replace("&", "_");
                            }
                            if (filename.Contains("'"))
                            {
                                filename = filename.Replace("'", "_");
                            }
                            if (filename.Contains("/"))
                            {
                                filename = filename.Replace("/", "_");
                            }
                            #endregion
                            SaveLocation = SaveLocation + filename;
                            FileUpload1.PostedFile.SaveAs(SaveLocation);

                            //string exl_conString = "Provider = Microsoft.Jet.OLEDB.4.0;Data Source =" + SaveLocation + ";Extended Properties =Excel 8.0";
                            string exl_conString = "Provider = Microsoft.ACE.OLEDB.12.0;Data Source =" + SaveLocation + ";Extended Properties =Excel 12.0";
                            string excelSheetName = "Sheet1";

                            if (File.Exists(SaveLocation))
                            {

                                try
                                {
                                    #region CHECK "SHEET1" EXIST IN EXCEL
                                    string excelCommandString = "SELECT * FROM [" + excelSheetName + "$]";
                                    System.Data.DataTable ExcelDt = new System.Data.DataTable();

                                    try
                                    {
                                        ExcelDt = ObjReferredAttendeeBulkUploadBAL.ExcelDt(exl_conString, excelCommandString);
                                    }
                                    catch (OleDbException ex)
                                    {
                                        Lblmsg.Text = "Sheet name should be 'Sheet1'. Please correct it and try again.";
                                        return;
                                    }
                                    #endregion

                                    int dbcolcount = DBTemplateDt.Rows.Count;
                                    int exlcolcount = ExcelDt.Columns.Count;
                                    bool istemplateok = false;

                                    if (dbcolcount.Equals(exlcolcount))
                                    {
                                        istemplateok = true;
                                        #region COMPARING TEMPLATE COLUMNS WITH EXCEL COLUMN
                                        if (istemplateok)
                                        {
                                            int succescnt = 0; //Total Preauths created successfully
                                            int partialfalurecnt = 0; //Number of Preauths created partially
                                            int failurecnt = 0; //Number of Preauths not created

                                            string tpaname = Convert.ToString(Session["entityname"]);
                                            if (tpaname.Length > 30)
                                            {
                                                tpaname = tpaname.Substring(0, 30);
                                            }
                                            string tpacode = Convert.ToString(Session["entitycode"]);

                                            

                                            #region TABLE FOR STORING INFORMATION REGARDING INVALID RECORDS.
                                            System.Data.DataTable InvalidDt = new System.Data.DataTable();
                                            //DataColumn dcRowNo = new DataColumn("ExcelRow");
                                            //InvalidDt.Columns.Add(dcRowNo);
                                            for(int count =0; count < DBTemplateDt.Rows.Count; count++)
                                            {
                                                DataColumn dc = new DataColumn(Convert.ToString(DBTemplateDt.Rows[count]["EXCELCOL_HEADER"]));
                                                InvalidDt.Columns.Add(dc);
                                            }


                                            System.Data.DataTable InvalidDt1 = InvalidDt.Clone();
                                            #endregion

                                            # region Creating table structure
                                            System.Data.DataTable ValidDt = new System.Data.DataTable();
                                            ArrayList objArrayList = new ArrayList();

                                            objArrayList = ObjReferredAttendeeBulkUploadBAL.CreateDBStructure();

                                            ValidDt = (System.Data.DataTable)objArrayList[0];
                                            
                                            #endregion

                                            bool isinvalidrow = false;
                                            bool isinvalidata = false;
                                            bool invalidatahead = false;
                                            DataRow invalidrow = null;
                                            DataRow invalidrow1 = null;
                                            DataRow Validrow;
                                            int colcnt;
                                            int rowcount = 0;
                                            string temp = string.Empty;

                                            string refno = string.Empty;
                                            if (!string.IsNullOrEmpty(Request.QueryString["ATTENDEEID"]))
                                            {
                                                refno = QueryStringModule.DecryptParam("ATTENDEEID", Request.QueryString["ATTENDEEID"].ToString());

                                            }
                                            string uploadid = entitycode + userid + Convert.ToString(refno) + "_" + filename;
                                            if (ExcelDt.Rows.Count > 0)
                                            {
                                                  foreach (DataRow exlrow in ExcelDt.Rows)
                                                  {
                                                    colcnt = 0;
                                                    
                                                    #region DATA VALIDATION THROUGH TEMPLATE ROWS
                                                    foreach (DataRow dbrow in DBTemplateDt.Rows)
                                                    {
                                                        rowcount++;
                                                        #region ITERATING THROUGH TEMPLATE ROWS
                                                        
                                                        double result;
                                                        long result1;
                                                        DateTime result3;

                                                        if (dbrow["MANDATORY"].ToString().ToUpper().Trim().Equals("Y"))
                                                        {
                                                            #region IF FIELDS ARE MANDATORY

                                                            #region Attendee Name
                                                            if (dbrow["MAPPINGFIELD"].ToString().Trim().Equals("Attendee Name"))
                                                            {
                                                                if (exlrow[colcnt]!=null)
                                                                {
                                                                    if (exlrow[colcnt].ToString().Length < 3)
                                                                    {
                                                                        isinvalidrow = true;
                                                                        exlrow.SetColumnError("Attendee Name", "Invalid length");
                                                                    }
                                                                }
                                                                else
                                                                {
                                                                    isinvalidrow = true;
                                                                    
                                                                    exlrow.SetColumnError("Attendee Name", "Invalid formate");
                                                                }

                                                            }
                                                            #endregion
                                                            #region URN
                                                            else if (dbrow["MAPPINGFIELD"].ToString().Trim().Equals("URN"))
                                                            {
                                                                if (exlrow[colcnt] != null)
                                                                {
                                                                    if (exlrow[colcnt].ToString().Length < 3)
                                                                    {
                                                                        isinvalidrow = true;
                                                                        //exlrow[colcnt] = "Invalid length";
                                                                        exlrow.SetColumnError("URN", "Invalid length");
                                                                    }
                                                                    else if (exlrow[colcnt].ToString().Contains("+") || exlrow[colcnt].ToString().Contains("."))
                                                                    {
                                                                        isinvalidrow = true;
                                                                        //exlrow[colcnt] = "Invalid data";
                                                                        exlrow.SetColumnError("URN", "Invalid formate");
                                                                    }
                                                                }
                                                                else 
                                                                {
                                                                    isinvalidrow = true;
                                                                    //exlrow[colcnt] = "Invalid formate";
                                                                    exlrow.SetColumnError("URN", "Invalid formate");
                                                                }

                                                            }
                                                            #endregion
                                                            #region Card Number
                                                            else if (dbrow["MAPPINGFIELD"].ToString().Equals("Card Number"))
                                                            {
                                                                if (exlrow[colcnt] != null)
                                                                {
                                                                    if (exlrow[colcnt].ToString().Length < 3)
                                                                    {
                                                                        isinvalidrow = true;
                                                                        //exlrow[colcnt] = "Invalid lenght";
                                                                        exlrow.SetColumnError("Card Number", "Invalid length");
                                                                        
                                                                    }
                                                                    else if (exlrow[colcnt].ToString().Contains("+") || exlrow[colcnt].ToString().Contains("."))
                                                                    {
                                                                        isinvalidrow = true;
                                                                        //exlrow[colcnt] = "Invalid data";
                                                                        exlrow.SetColumnError("Card Number", "Invalid data");
                                                                    }
                                                                }
                                                                else
                                                                {
                                                                    isinvalidrow = true;
                                                                    exlrow.SetColumnError("Card Number","Invalid formate");

                                                                }
                                                            }
                                                            #endregion                                                                   
                                                            #region Zone
                                                            else if (dbrow["MAPPINGFIELD"].ToString().Trim().Equals("Zone"))
                                                            {
                                                                if (exlrow[colcnt] != null)
                                                                {
                                                                    if (exlrow[colcnt].ToString().Length < 3)
                                                                    {
                                                                        isinvalidrow = true;
                                                                        //exlrow[colcnt] = "Invalid length";
                                                                        exlrow.SetColumnError("Zone", "Invalid length");
                                                                    }
                                                                    
                                                                }
                                                                else
                                                                {
                                                                    isinvalidrow = true;
                                                                    //exlrow[colcnt] = "Invalid formate";
                                                                    exlrow.SetColumnError("Zone", "Invalid formate");
                                                                }

                                                            }
                                                            #endregion
                                                            #region ADDRESS
                                                            else if (dbrow["MAPPINGFIELD"].ToString().Trim().Equals("ADDRESS"))
                                                            {
                                                                if (exlrow[colcnt] != null)
                                                                {
                                                                    if (exlrow[colcnt].ToString().Length < 3)
                                                                    {
                                                                        isinvalidrow = true;
                                                                        //exlrow[colcnt] = "Invalid length";
                                                                        exlrow.SetColumnError("ADDRESS", "Invalid length");
                                                                    }
                                                                   
                                                                }
                                                                else
                                                                {
                                                                    isinvalidrow = true;
                                                                    //exlrow[colcnt] = "Invalid formate";
                                                                    exlrow.SetColumnError("ADDRESS", "Invalid formate");
                                                                }

                                                            }
                                                            #endregion
                                                            #region Referred Date(dd/mm/yyyy)
                                                            else if (dbrow["MAPPINGFIELD"].ToString().Trim().Equals("Referred Date(dd/mm/yyyy)"))
                                                            {
                                                                temp = exlrow["Referred Date(dd/mm/yyyy)"].ToString();
                                                                if (IsValidDate(temp))
                                                                {
                                                                    //if (((System.Reflection.MemberInfo)(exlrow[colcnt].GetType())).Name.Equals("DateTime"))
                                                                    //{
                                                                        temp = exlrow["Referred Date(dd/mm/yyyy)"].ToString();

                                                                        if (objHelperDateUI.IndiaToUS(temp).ToString().Trim().Length < 7 || objHelperDateUI.IndiaToUS(temp).ToString().Trim().Length > 22)
                                                                        {

                                                                            isinvalidrow = true;
                                                                            exlrow.SetColumnError("Referred Date(dd/mm/yyyy)", "Invalid length");
                                                                        }
                                                                   // }
                                                                   
                                                                }
                                                                else
                                                                {
                                                                    isinvalidrow = true;
                                                                    //exlrow[colcnt] = "Invalid formate";
                                                                    exlrow.SetColumnError("Referred Date(dd/mm/yyyy)", "Invalid formate");

                                                                }
                                                            }
                                                            #endregion

                                                            #endregion
                                                        }
                                                        
                                                        colcnt++;
                                                        #endregion
                                                    }

                                                    if (isinvalidrow)
                                                    {
                                                        #region INVALID ROWS

                                                        invalidrow = InvalidDt.NewRow();
                                                        //invalidrow["ExcelRow"] = rowcount.ToString();
                                                           
                                                        if (exlrow.GetColumnError("Attendee Name").Length > 0)
                                                        {
                                                            invalidrow["Attendee Name"] = exlrow.GetColumnError("Attendee Name");
                                                        }
                                                        else
                                                        {
                                                            invalidrow["Attendee Name"] = Convert.ToString(exlrow["Attendee Name"]).Trim();
                                                        }

                                                        if (exlrow.GetColumnError("URN").Length > 0)
                                                        {
                                                            invalidrow["URN"] = exlrow.GetColumnError("URN");
                                                        }
                                                        else
                                                        {
                                                            invalidrow["URN"] = Convert.ToString(exlrow["URN"]).Trim();
                                                        }

                                                        if (exlrow.GetColumnError("Card Type").Length > 0)
                                                        {
                                                            invalidrow["Card Type"] = exlrow.GetColumnError("Card Type");
                                                        }
                                                        else
                                                        {
                                                            invalidrow["Card Type"] = Convert.ToString(exlrow["Card Type"]).Trim();
                                                        }
                                                        if (exlrow.GetColumnError("Card Number").Length > 0)
                                                        {
                                                            invalidrow["Card Number"] = exlrow.GetColumnError("Card Number");
                                                        }
                                                        else
                                                        {
                                                            invalidrow["Card Number"] = Convert.ToString(exlrow["Card Number"]).Trim();
                                                        }

                                                        if (exlrow.GetColumnError("Zone").Length > 0)
                                                        {
                                                            invalidrow["Zone"] = exlrow.GetColumnError("Zone");
                                                        }
                                                        else
                                                        {
                                                            invalidrow["Zone"] = Convert.ToString(exlrow["Zone"]).Trim();
                                                        }

                                                        if (exlrow.GetColumnError("ADDRESS").Length > 0)
                                                        {
                                                            invalidrow["ADDRESS"] = exlrow.GetColumnError("ADDRESS");
                                                        }
                                                        else
                                                        {
                                                            invalidrow["ADDRESS"] = Convert.ToString(exlrow["ADDRESS"]).Trim();
                                                        }
                                                        if (exlrow.GetColumnError("Referred Date(dd/mm/yyyy)").Length > 0)
                                                        {
                                                            invalidrow["Referred Date(dd/mm/yyyy)"] = exlrow.GetColumnError("Referred Date(dd/mm/yyyy)");
                                                        }
                                                        else
                                                        {
                                                            string refDate3 = exlrow["Referred Date(dd/mm/yyyy)"].ToString();
                                                            invalidrow["Referred Date(dd/mm/yyyy)"] = objHelperDateUI.IndiaToUS(refDate3).ToShortDateString();
                                                           
                                                            //invalidrow["Referred Date(dd/mm/yyyy)"] = Convert.ToString(exlrow["Referred Date(dd/mm/yyyy)"]).Trim();
                                                        }
                                                        
                                                        invalidrow["Contact no"] = Convert.ToString(exlrow["Contact no"]).Trim();
                                                        invalidrow["Age"] = Convert.ToString(exlrow["Age"]).Trim();
                                                        invalidrow["Gender"] = Convert.ToString(exlrow["Gender"]).Trim();
                                                        invalidrow["Provisional Diagnosis"] = Convert.ToString(exlrow["Provisional Diagnosis"]).Trim();
                                                        invalidrow["Screening Doctor"] = Convert.ToString(exlrow["Screening Doctor"]).Trim();
                                                        invalidrow["Referral Status"] = Convert.ToString(exlrow["Referral Status"]).Trim();
                                                        invalidrow["Referred Hospital"] = Convert.ToString(exlrow["Referred Hospital"]).Trim();
                                                        invalidrow["Zone"] = Convert.ToString(exlrow["Zone"]).Trim();
                                                        invalidrow["ADDRESS"] = Convert.ToString(exlrow["ADDRESS"]).Trim();
                                                        //invalidrow["Referred Date(dd/mm/yyyy)"] = Convert.ToDateTime(exlrow["Referred Date(dd/mm/yyyy)"]).ToString("dd-MM-yyyy");
                                                        InvalidDt.Rows.Add(invalidrow);
                                                        #endregion
                                                        isinvalidrow = false;
                                                    }
                                                    else
                                                    {
                                                        #region VALID ROWS
                                                        
                                                        Validrow = ValidDt.NewRow();
                                                        Validrow["UPLOAD_ID"] = uploadid;
                                                        Validrow["ATTENDENAME"] = Convert.ToString(exlrow["Attendee Name"]).Trim();
                                                        Validrow["TPA_ID"] = Convert.ToString(exlrow["URN"]).Trim();
                                                        Validrow["CARD_TYPE"] = Convert.ToString(exlrow["Card Type"]).Trim();
                                                        Validrow["CARD_NO"] = Convert.ToString(exlrow["Card Number"]).Trim();
                                                        Validrow["CONTACTNO"] = Convert.ToString(exlrow["Contact no"]).Trim();
                                                        Validrow["AGE"] = Convert.ToString(exlrow["Age"]).Trim();
                                                        Validrow["GENDER"] = Convert.ToString(exlrow["Gender"]).Trim();
                                                        Validrow["PROVISIONAL_DIAGNOSIS"] = Convert.ToString(exlrow["Provisional Diagnosis"]).Trim();
                                                        Validrow["SCREENING_DOC"] = Convert.ToString(exlrow["Screening Doctor"]).Trim();
                                                        Validrow["REFERRAL_STATUS"] = Convert.ToString(exlrow["Referral Status"]).Trim();
                                                        Validrow["REFERRED_HOSP"] = Convert.ToString(exlrow["Referred Hospital"]).Trim();
                                                        Validrow["PATIENT_DISTRICT"] = Convert.ToString(exlrow["Zone"]).Trim();
                                                        Validrow["ADDRESS"] = Convert.ToString(exlrow["ADDRESS"]).Trim();
                                                        string refDate = exlrow["Referred Date(dd/mm/yyyy)"].ToString();
                                                        Validrow["HEALTHCAMPREFERRALDATE"] =  objHelperDateUI.IndiaToUS(refDate);
                                                        
                                                        //Validrow["HEALTHCAMPREFERRALDATE"] = Convert.ToDateTime(exlrow["Referred Date(dd/mm/yyyy)"], culture).ToString("dd/MM/yyyy");// Convert.ToDateTime(exlrow["Referred Date(dd/mm/yyyy)"]).ToString("dd-MM-yyyy");

                                                        Validrow["HEALTHCAMPID"] = Convert.ToString(refno);
                                                        Validrow["UPLOADEDBY"] = Convert.ToString(userid);
                                                        Validrow["UPLOADTIME"] = System.DateTime.Now;
                                                        Validrow["ENTITYCODE"] = Convert.ToString(entitycode);
                                                        Validrow["ENTITYTYPE"] = Convert.ToString(Session["entitytype"]);
                                                        ValidDt.Rows.Add(Validrow);
                                                        #endregion
                                                    }
                                                    #endregion
                                                   
                                                  }

                                                  #region CHECKING DUPLICATE RECORDs IN EXCEL
                                                  if (ValidDt.Rows.Count > 0)
                                                  {

                                                      ArrayList UniqueRecords = new ArrayList();
                                                      ArrayList DuplicateRecords = new ArrayList();
                                                      foreach (DataRow dRow in ValidDt.Rows)
                                                      {
                                                          if ((UniqueRecords.Contains(dRow["TPA_ID"])) && (UniqueRecords.Contains(dRow["CARD_NO"])) && (UniqueRecords.Contains(dRow["ATTENDENAME"])))
                                                              DuplicateRecords.Add(dRow);
                                                          else
                                                          {
                                                              UniqueRecords.Add(dRow["TPA_ID"]);
                                                              UniqueRecords.Add(dRow["CARD_NO"]);
                                                              UniqueRecords.Add(dRow["ATTENDENAME"]);
                                                          }
                                                      }
                                                      foreach (DataRow dRow in DuplicateRecords)
                                                      {
                                                          #region INVALID ROWS
                                                          dRow.SetColumnError("ATTENDENAME", "Duplicate Attendee");

                                                          invalidrow = InvalidDt.NewRow();
                                                          //invalidrow["ExcelRow"] = rowcount.ToString();
                                                          invalidrow["Attendee Name"] = dRow.GetColumnError("ATTENDENAME");
                                                          invalidrow["URN"] = Convert.ToString(dRow["TPA_ID"]).Trim();
                                                          invalidrow["Card Type"] = Convert.ToString(dRow["CARD_TYPE"]).Trim();
                                                          invalidrow["Card Number"] = Convert.ToString(dRow["CARD_NO"]).Trim();
                                                          invalidrow["Contact no"] = Convert.ToString(dRow["CONTACTNO"]).Trim();
                                                          invalidrow["Age"] = Convert.ToString(dRow["AGE"]).Trim();
                                                          invalidrow["Gender"] = Convert.ToString(dRow["GENDER"]).Trim();
                                                          invalidrow["Provisional Diagnosis"] = Convert.ToString(dRow["PROVISIONAL_DIAGNOSIS"]).Trim();
                                                          invalidrow["Screening Doctor"] = Convert.ToString(dRow["SCREENING_DOC"]).Trim();
                                                          invalidrow["Referral Status"] = Convert.ToString(dRow["REFERRAL_STATUS"]).Trim();
                                                          invalidrow["Referred Hospital"] = Convert.ToString(dRow["REFERRED_HOSP"]).Trim();
                                                          invalidrow["Zone"] = Convert.ToString(dRow["PATIENT_DISTRICT"]).Trim();
                                                          invalidrow["ADDRESS"] = Convert.ToString(dRow["ADDRESS"]).Trim();
                                                          string refDate2 = dRow["HEALTHCAMPREFERRALDATE"].ToString();
                                                          invalidrow["Referred Date(dd/mm/yyyy)"] = objHelperDateUI.IndiaToUS(refDate2).ToString("dd/MM/yyyy");
                                                                  
                                                          //invalidrow["Referred Date(dd/mm/yyyy)"] = Convert.ToDateTime(dRow["HEALTHCAMPREFERRALDATE"]).ToString("dd-MM-yyyy");

                                                          InvalidDt.Rows.Add(invalidrow);
                                                          #endregion
                                                          ValidDt.Rows.Remove(dRow);
                                                      }

                                                  }
                                                  #endregion

                                                  #region CHECKING DUPLICATE RECORDs FROM DATABASE  TABLE
                                                  if (ValidDt.Rows.Count > 0)
                                                  {

                                                      System.Data.DataTable existingDt = new System.Data.DataTable();
                                                      bool exist = false;
                                                      existingDt = ObjReferredAttendeeBulkUploadBAL.getExistingAttendee(Convert.ToString(refno));
                                                      foreach (System.Data.DataRow row1 in ValidDt.Select())
                                                      {
                                                          foreach (System.Data.DataRow row2 in existingDt.Select())
                                                           {
                                                               if ((row1["HEALTHCAMPID"].ToString() == row2["HEALTHCAMPID"].ToString()) && (row1["ATTENDENAME"].ToString() == row2["ATTENDENAME"].ToString()) && (row1["CARD_NO"].ToString() == row2["CARD_NO"].ToString()) && (row1["TPA_ID"].ToString() == row2["TPA_ID"].ToString()))
                                                               {
                                                                   exist = true;
                                                                   #region INVALID ROWS
                                                                   row1.SetColumnError("ATTENDENAME", "Already existing Attendee");
                                                            
                                                                   invalidrow = InvalidDt.NewRow();
                                                                   //invalidrow["ExcelRow"] = rowcount.ToString();
                                                                   invalidrow["Attendee Name"] = row1.GetColumnError("ATTENDENAME");
                                                                   invalidrow["URN"] = Convert.ToString(row1["TPA_ID"]).Trim();
                                                                   invalidrow["Card Type"] = Convert.ToString(row1["CARD_TYPE"]).Trim();
                                                                   invalidrow["Card Number"] = Convert.ToString(row1["CARD_NO"]).Trim();
                                                                   invalidrow["Contact no"] = Convert.ToString(row1["CONTACTNO"]).Trim();
                                                                   invalidrow["Age"] = Convert.ToString(row1["AGE"]).Trim();
                                                                   invalidrow["Gender"] = Convert.ToString(row1["GENDER"]).Trim();
                                                                   invalidrow["Provisional Diagnosis"] = Convert.ToString(row1["PROVISIONAL_DIAGNOSIS"]).Trim();
                                                                   invalidrow["Screening Doctor"] = Convert.ToString(row1["SCREENING_DOC"]).Trim();
                                                                   invalidrow["Referral Status"] = Convert.ToString(row1["REFERRAL_STATUS"]).Trim();
                                                                   invalidrow["Referred Hospital"] = Convert.ToString(row1["REFERRED_HOSP"]).Trim();
                                                                   invalidrow["Zone"] = Convert.ToString(row1["PATIENT_DISTRICT"]).Trim();
                                                                   invalidrow["ADDRESS"] = Convert.ToString(row1["ADDRESS"]).Trim();
                                                                   string refDate1 = row1["HEALTHCAMPREFERRALDATE"].ToString();
                                                                   invalidrow["Referred Date(dd/mm/yyyy)"] = objHelperDateUI.IndiaToUS(refDate1).ToString("dd/MM/yyyy");
                                                                   //invalidrow["Referred Date(dd/mm/yyyy)"] = Convert.ToDateTime(row1["HEALTHCAMPREFERRALDATE"]).ToString("dd/MM/yyyy");

                                                                   InvalidDt.Rows.Add(invalidrow);
                                                                   #endregion
                                                               }
                                                           }
                                                           if (exist)
                                                           {
                                                               row1.Delete();
                                                               ValidDt.AcceptChanges();
                                                               exist = false;
                                                           }
                                                      }

                                                  }
                                                  #endregion

                                                  if (ValidDt.Rows.Count > 0)
                                                  {
                                                                                                         
                                                      ObjReferredAttendeeBulkUploadBAL.SaveExcelData(ValidDt);

                                                      ObjReferredAttendeeBulkUploadBAL.SaveAuditTrail(Convert.ToString(Session["entitytype"]), Convert.ToString(entitycode), Convert.ToString(refno), filename, ValidDt.Rows.Count, uploadid, Convert.ToString(userid));
    
                                                      Table1.Visible = true;
                                                      lblSuccessAttendees.Text = ValidDt.Rows.Count.ToString();
                                                      string validDataCache = entitycode + "UploadHCSuccess";
                                                      HttpRuntime.Cache.Insert(validDataCache, ValidDt, null, DateTime.Now.AddMinutes(30), TimeSpan.Zero);


                                                  }
                                                  //Download Excel for Failed Records
                                                  InvalidDt.Merge(InvalidDt1);
                                                  if (InvalidDt.Rows.Count > 0)
                                                  {
                                                      trFailed.Visible = true;
                                                      lblFailedAttendees.Text = InvalidDt.Rows.Count.ToString();
                                                      string InvalidDataCache = entitycode + "UploadHCFailed";
                                                      HttpRuntime.Cache.Insert(InvalidDataCache, InvalidDt, null, DateTime.Now.AddMinutes(30), TimeSpan.Zero);
                                                      GVUpload.DataSource = InvalidDt;
                                                      GVUpload.DataBind();
                                                  }
                                                  //End

                                                  //int cnt = rowcnt - failurecnt;

                                                  //objUploadPreauthExcelBAL.UploadExcel(entitycode, filename, Convert.ToString(Session["userid"]), cnt);

                                                  //FillUploadedFiles();
                                                  //Lblmsg.Text = succescnt + "Succesfully.<br/>" + failurecnt + "Failed.<br/>";
                                             
                                            }
                                            else
                                            {
                                                Lblmsg.Text = "There are no records in excel template !!";
                                            }
                                        }
                                        else
                                        {
                                            Lblmsg.Text = "Excel File Does not match the defined Template !!";
                                        }

                                        #endregion
                                    }
                                    else
                                    {
                                        Lblmsg.Text = "Excel File Does not match the Payer defined Template !!";
                                    }
                                }
                                catch (HttpException ex)
                                {
                                    Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again. " + ex.Message;
                                }
                                catch (Exception ex)
                                {
                                    Lblmsg.Text = "There seems to be an exception !!" + ex.Message;
                                }
                            }
                            else
                            {
                                Lblmsg.Text = "Excel File Does not Exist!!";
                            }
                        }
                        else
                        {
                            Lblmsg.Text = "Only .xlsx and .csv files are Allowed !!";
                        }
                        #endregion

                    }
                    else
                    {
                        Lblmsg.Text = "Excel File size is too large...Upload a File of size less than 4 MB !!";
                    }
                }
                #endregion
            }
            else
            {
                Lblmsg.Text = "Template Not Found !!";
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again. " + ex.Message;
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. " + ex.Message;
        }
    }

    private bool IsValidDate(string strDate)
    {
        bool result = false;
        DateTime date;
        string[] dateTimeSplit = strDate.Split('/');

        try
        {
            if (dateTimeSplit[0].Length == 1) dateTimeSplit[0] = "0" + dateTimeSplit[0];
            if (dateTimeSplit[1].Length == 1) dateTimeSplit[1] = "0" + dateTimeSplit[1];
            strDate = dateTimeSplit[0] + '/' + dateTimeSplit[1] + '/' + dateTimeSplit[2];

            //If includes time
            if (strDate.Length == 22) strDate = strDate.Substring(0, 10);

            if (DateTime.TryParseExact(strDate, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo, System.Globalization.DateTimeStyles.None, out date))
            {
                result = true;
            }
        }
        catch (Exception Ex)
        {
            Ex.ToString();
        }

        return result;
    }

    private void fillGV()
    {
       try
       {
              
            if (Request.QueryString["ATTENDEEID"] != null)
            {
                string AttendeeID = QueryStringModule.DecryptParam("ATTENDEEID", Request.QueryString["ATTENDEEID"].ToString());
            ObjReferredAttendeeBulkUploadBAL = new ReferredAttendeeBulkUploadBAL();
            System.Data.DataTable dt1 = null;
              dt1 = new System.Data.DataTable();
                dt1 = ObjReferredAttendeeBulkUploadBAL.FillAttendeeGrid(AttendeeID);
                if (dt1.Rows.Count > 0)
                {
                    if (dt1.Rows[0][0].ToString() != "")
                    {
                        GVAttendee.DataSource = dt1;
                        GVAttendee.DataBind();
                    }
                    else
                    {
                        GVAttendee.Visible = false;
                    }
                }
                else
                {
                    GVAttendee.Visible = false;
                }
          
            
            }
            else
            {
                GVAttendee.Visible = false;
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    private void FillSuccessfullyUploaded()
    {
        string SaveLocation = ConfigurationManager.AppSettings["HCLocation"] + "\\";
        System.Data.DataTable DBTemplateDt = null;
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
       
            DBTemplateDt = new System.Data.DataTable();
            string validDataCache = entitycode + "UploadHCSuccess";
            System.Data.DataTable dt = new System.Data.DataTable("Sheet1");
            if (Cache[validDataCache] != null)
            {
                dt = (System.Data.DataTable)Cache[validDataCache];
            }
            if (dt.Rows.Count > 0)
            {
                //for (int i = 0; i < dt.Rows.Count;i++ )
                //{
                //    string refDate2 = dt.Rows[i]["HEALTHCAMPREFERRALDATE"].ToString();
                //    dt.Rows[i]["HEALTHCAMPREFERRALDATE"] = objHelperDateUI.IndiaToUS(refDate2).ToString("dd/MM/yyyy");

                //}

                dt.Columns["ATTENDENAME"].ColumnName = "Attendee Name";
                dt.Columns["TPA_ID"].ColumnName = "URN";
                dt.Columns["CARD_TYPE"].ColumnName = "Card Type";
                dt.Columns["CARD_NO"].ColumnName = "Card Number";
                dt.Columns["CONTACTNO"].ColumnName = "Contact no";
                dt.Columns["AGE"].ColumnName = "Age";
                dt.Columns["GENDER"].ColumnName = "Gender";
                dt.Columns["PROVISIONAL_DIAGNOSIS"].ColumnName = "Provisional Diagnosis";
                dt.Columns["SCREENING_DOC"].ColumnName = "Screening Doctor";
                dt.Columns["REFERRAL_STATUS"].ColumnName = "Referral Status";
                dt.Columns["REFERRED_HOSP"].ColumnName = "Referred Hospital";
                dt.Columns["PATIENT_DISTRICT"].ColumnName = "Zone";
                dt.Columns["ADDRESS"].ColumnName = "ADDRESS";
                dt.Columns["HEALTHCAMPREFERRALDATE"].ColumnName = "Referred Date(mm/dd/yyyy)";
                dt.Columns.Remove("HEALTHCAMPID");
                dt.Columns.Remove("UPLOADEDBY");
                dt.Columns.Remove("UPLOADTIME");
                dt.Columns.Remove("ENTITYCODE");
                dt.Columns.Remove("ENTITYTYPE");
                dt.Columns.Remove("PREAUTH_REFNO");
                dt.Columns.Remove("UPLOAD_ID");

                                                        
            }
            string strBody = new HelperBAL().DataTable2ExcelString(dt);
            Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            Response.AppendHeader("Content-disposition", "attachment; filename=ReferredBulkUpload.xls");
            Response.Write(strBody);


            //string filename = "ReferredBulkUpload.xls";
            //string save_path = SaveLocation + filename;
            //Response.WriteFile(save_path);
            
            
            //HttpContext.Response.Clear();
            //HttpContext.Response.ClearContent();
            //HttpContext.Response.ClearHeaders();
            //HttpContext.Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", filename));
            //HttpContext.Response.ContentType = "application/excel";
            //HttpContext.Response.WriteFile(save_path);
            //HttpContext.Response.End();
            //System.IO.File.Delete(save_path);
        }
        catch (Exception ex)
        {
            throw ex;
        }

    }

    #endregion

}
