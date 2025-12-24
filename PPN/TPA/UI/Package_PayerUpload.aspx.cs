/*'**************************************************************************************************
'   File Name			: Package_PayerUpload.aspx.cs
'   Author Name		    : Raj Kumar Sharma  
'   Date of creation	: 9/04/2013  
'   Summary				: Package Bulk Upload along with Package Edit Option
'   Revision History    : 1
'   Date                Changed By              Summary
'--------------------------------------------------------------------------
' [date changed]        [name]           		[summary of change made. You can place the 
'												 Issue number if change is made against any
'												 Issue else place a summary of change made.]
 * 09/04/2013            Raj Kumar Sharma        Page design and technical design and develop  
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
using System.Web.UI;
using System.Collections.Generic;
using System.Threading;
using OfficeOpenXml;

public partial class PPN_TPA_UI_Package_PayerUpload : System.Web.UI.Page
{   
    #region PRIVATE FIELDS
    PackagePayerUploadBAL ObjPackagePayerUploadBAL = null;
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
            MessageLBL.Text = "";
            lblMsg.Text = "";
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
                    txtA.Attributes.Add("OnKeyPress", "javascript:return allownumbers(event);");
                    txtA.Attributes.Add("OnPaste", "javascript:return false;");

                    txtB.Attributes.Add("OnKeyPress", "javascript:return allownumbers(event);");
                    txtB.Attributes.Add("OnPaste", "javascript:return false;");
                    
                    txtC.Attributes.Add("OnKeyPress", "javascript:return allownumbers(event);");
                    txtC.Attributes.Add("OnPaste", "javascript:return false;");
                    
                    txtD.Attributes.Add("OnKeyPress", "javascript:return allownumbers(event);");
                    txtD.Attributes.Add("OnPaste", "javascript:return false;");

                    txtE.Attributes.Add("OnKeyPress", "javascript:return allownumbers(event);");
                    txtE.Attributes.Add("OnPaste", "javascript:return false;");

                    txtF.Attributes.Add("OnKeyPress", "javascript:return allownumbers(event);");
                    txtF.Attributes.Add("OnPaste", "javascript:return false;");

                    txtG.Attributes.Add("OnKeyPress", "javascript:return allownumbers(event);");
                    txtG.Attributes.Add("OnPaste", "javascript:return false;");

                    txtH.Attributes.Add("OnKeyPress", "javascript:return allownumbers(event);");
                    txtH.Attributes.Add("OnPaste", "javascript:return false;");

                    txtI.Attributes.Add("OnKeyPress", "javascript:return allownumbers(event);");
                    txtI.Attributes.Add("OnPaste", "javascript:return false;");

                    txtJ.Attributes.Add("OnKeyPress", "javascript:return allownumbers(event);");
                    txtJ.Attributes.Add("OnPaste", "javascript:return false;");

                    FillPackageData();
                    tbPkgedit.Visible = false;
                   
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

    protected void btnDownloadTemp_Click(object sender, EventArgs e)
    {
        try
        {

            System.Data.DataTable dt = getTemplate();
            
            string strBody = new HelperBAL().DataTable2ExcelString(dt);
            Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            Response.AppendHeader("Content-disposition", "attachment; filename=Payer_Package_Template.xls");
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
    
    protected void UploadBTN_Click(object sender, EventArgs e)
    {
        try
        {
            UploadPackage();
            string entitycode = Convert.ToString(Session["entitycode"]);
            //This Cachekey for Package Rate Inbox 
            string cachekey = entitycode + "_PRateIbx";
            if(Cache[cachekey]!=null)
            {
                Cache.Remove(cachekey);  
            }
            //End
            tbPkgedit.Visible = false;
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
    
    protected void btnAudiTrail_Click(object sender, EventArgs e)
    {


        //System.Data.DataTable dt = null;
        try
        {
            Response.Redirect("Payer_Package_AudiTrail.aspx");

            //if (tbAudit.Visible == true)
            //{
            //    tbAudit.Visible = false;
            //}
            //else if (tbAudit.Visible == false)
            //{
            //    tbAudit.Visible = true;
            //}

            //string entitycode = Convert.ToString(Session["entitycode"]);
            //dt = new System.Data.DataTable();
          
            //string Payercode_PackageExcelTemplateCacheKey = "Payercode_PackageExcelTemplateKey" + entitycode;
            //if (Cache[Payercode_PackageExcelTemplateCacheKey] == null)
            //{
            //    FillAuditTrail();
            //}
            //dt = (System.Data.DataTable)Cache[Payercode_PackageExcelTemplateCacheKey];
            //if (dt.Rows.Count > 0)
            //{
            //    GVPackageTrail.DataSource = dt;
            //    GVPackageTrail.DataBind();
            //}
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

    protected void GVPackageEdit_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName == "EditPack")
            {
                ViewState["EditPack"] = e.CommandArgument.ToString();
                Edit_Click(e.CommandArgument.ToString());
            }
            else if (e.CommandName == "Auditrail")
            {
                ViewState["Auditrail"] = e.CommandArgument.ToString();
                Audit_Click(e.CommandArgument.ToString());
            }
            else if (e.CommandName == "GovtProc")
            {
                ViewState["GovtProc"] = e.CommandArgument.ToString();
                GovtProc_Click(e.CommandArgument.ToString());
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

    protected void btnUpdate_Click(object sender, EventArgs e)
    {
        try
        {
            if (FinalValidation())
            {
                ArrayList gradedata = new ArrayList();
                ArrayList gradevalue = new ArrayList();

                if (txtA.Text.Length > 0)
                {
                    gradedata.Add("A1");
                    gradevalue.Add(Convert.ToString(txtA.Text));
                }
                if (txtB.Text.Length > 0)
                {
                    gradedata.Add("A2");
                    gradevalue.Add(Convert.ToString(txtB.Text));
                }
                if (txtC.Text.Length > 0)
                {
                    gradedata.Add("A3");
                    gradevalue.Add(Convert.ToString(txtC.Text));
                }
                if (txtD.Text.Length > 0)
                {
                    gradedata.Add("A4");
                    gradevalue.Add(Convert.ToString(txtD.Text));
                }
                if (txtE.Text.Length > 0)
                {
                    gradedata.Add("A5");
                    gradevalue.Add(Convert.ToString(txtE.Text));
                }
                if (txtF.Text.Length > 0)
                {
                    gradedata.Add("A6");
                    gradevalue.Add(Convert.ToString(txtF.Text));
                }
                if (txtG.Text.Length > 0)
                {
                    gradedata.Add("S1");
                    gradevalue.Add(Convert.ToString(txtG.Text));
                }

                if (txtH.Text.Length > 0)
                {
                    gradedata.Add("S2");
                    gradevalue.Add(Convert.ToString(txtH.Text));
                }

                if (txtI.Text.Length > 0)
                {
                    gradedata.Add("A1 + 10%");
                    gradevalue.Add(Convert.ToString(txtI.Text));
                }

                if (txtJ.Text.Length > 0)
                {
                    gradedata.Add("A1 + 20%");
                    gradevalue.Add(Convert.ToString(txtJ.Text));
                }

                //if (txtK.Text.Length > 0)
                //{
                //    gradedata.Add("K");
                //    gradevalue.Add(Convert.ToString(txtK.Text));
                //}
                //if (txtL.Text.Length > 0)
                //{
                //    gradedata.Add("L");
                //    gradevalue.Add(Convert.ToString(txtL.Text));
                //}
                //if (txtM.Text.Length > 0)
                //{
                //    gradedata.Add("M");
                //    gradevalue.Add(Convert.ToString(txtM.Text));
                //}

                //if (txtN.Text.Length > 0)
                //{
                //    gradedata.Add("N");
                //    gradevalue.Add(Convert.ToString(txtN.Text));
                //}

                //if (txtO.Text.Length > 0)
                //{
                //    gradedata.Add("O");
                //    gradevalue.Add(Convert.ToString(txtO.Text));
                //}

                ObjPackagePayerUploadBAL = new PackagePayerUploadBAL();
                objHelperDateUI = new HelperDateUI();
                
                string subdate = System.DateTime.Now.ToString("MM/dd/yyyy HH:mm");
                //DateTime subtime = objHelperDateUI.IndiaToUS(subdate);

                string entitycode = Convert.ToString(Session["entitycode"]);
                string procode = Convert.ToString(ViewState["EditPack"]);
                string userid = Convert.ToString(Session["userid"]);
                DataSet ds = new DataSet();
                ds = ObjPackagePayerUploadBAL.getHids(entitycode, procode);
                int procdeschid = 0;
                int pkggradhid = 0;
                int category = 0;
                if (ds != null)
                {
                    if (ds.Tables["PAYER_PACKAGE_GRADE_VALUES_AUDITRIAL"] != null)
                    {
                        procdeschid = Convert.ToInt32(ds.Tables["PAYER_PACKAGE_GRADE_VALUES_AUDITRIAL"].Rows[0][0]);
                        procdeschid = procdeschid + 1;
                    }
                    if (ds.Tables["PACKAGEDESCRIPTION_AUDITRIAL"] != null)
                    {
                        pkggradhid = Convert.ToInt32(ds.Tables["PACKAGEDESCRIPTION_AUDITRIAL"].Rows[0][0]);
                        pkggradhid = pkggradhid + 1;
                    }

                    if (ds.Tables["PACKAGE_SPECIALITY_AUDITRAIL"] != null)
                    {
                        category = Convert.ToInt32(ds.Tables["PACKAGE_SPECIALITY_AUDITRAIL"].Rows[0][0]);
                        category = category + 1;
                    }

                }

                ObjPackagePayerUploadBAL.UpdatePackageData(entitycode, procode, Convert.ToString(txtPackageName.Text), Convert.ToString(txtCategory.Text), gradedata, gradevalue, procdeschid, pkggradhid, userid, subdate, category);
                tbPkgedit.Visible = false;
                lblMsg.Text = "Package Grade value updated.";
 
                FillPackageData();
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

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        tbPkgedit.Visible = false;
    }

    #endregion

    #region PRIVATE METHODS

    private System.Data.DataTable getTemplate()
    {
        System.Data.DataTable dt = new System.Data.DataTable("Sheet1");
        try
        {
            
            DataColumn dc1 = new DataColumn("Procedure Name");
            dt.Columns.Add(dc1);
            DataColumn dc2 = new DataColumn("Category");
            dt.Columns.Add(dc2);
            DataColumn dc3 = new DataColumn("A1");
            dt.Columns.Add(dc3);
            DataColumn dc4 = new DataColumn("A2");
            dt.Columns.Add(dc4);
            DataColumn dc5 = new DataColumn("A3");
            dt.Columns.Add(dc5);
            DataColumn dc6 = new DataColumn("A4");
            dt.Columns.Add(dc6);
            DataColumn dc7 = new DataColumn("A5");
            dt.Columns.Add(dc7);
            DataColumn dc8 = new DataColumn("A6");
            dt.Columns.Add(dc8);
            DataColumn dc9 = new DataColumn("S1");
            dt.Columns.Add(dc9);
            DataColumn dc10 = new DataColumn("S2");
            dt.Columns.Add(dc10);
            DataColumn dc11 = new DataColumn("A1 + 10%");
            dt.Columns.Add(dc11);
            DataColumn dc12 = new DataColumn("A1 + 20%");
            dt.Columns.Add(dc12);
            //DataColumn dc13 = new DataColumn("PayerGrade11");
            //dt.Columns.Add(dc13);
            //DataColumn dc14 = new DataColumn("PayerGrade12");
            //dt.Columns.Add(dc14);
            //DataColumn dc15 = new DataColumn("PayerGrade13");
            //dt.Columns.Add(dc15);
            //DataColumn dc16 = new DataColumn("PayerGrade14");
            //dt.Columns.Add(dc16);
            //DataColumn dc17 = new DataColumn("PayerGrade15");
            //dt.Columns.Add(dc17);

        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }
    
    private void UploadPackage()
    {
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            objHelperDateUI = new HelperDateUI();
            CultureInfo culture = new CultureInfo("ru-RU");
            string userid = Convert.ToString(Session["userid"]);
            ObjPackagePayerUploadBAL = new PackagePayerUploadBAL();
            #region Getting Excel Template info

            System.Data.DataTable DBTemplateDt = null;
           
            DBTemplateDt = new System.Data.DataTable();
            
            DBTemplateDt = getTemplate();

            #endregion

            if (DBTemplateDt !=null)
            {
                #region IF TEMPLATE COLUMN EXISTS

                if (FileUpload1.HasFile)
                {
                    if ((FileUpload1.PostedFile.ContentLength > 0) && (FileUpload1.PostedFile.ContentLength < UploadFileMaxSize))
                    {
                        string extension = System.IO.Path.GetExtension(FileUpload1.PostedFile.FileName);

                        #region CHECK EXCEL FILE EXTENSION
                        if (extension.ToLower().Equals(".xls") || (extension.ToLower().Equals(".csv"))  || (extension.ToLower().Equals(".xlsx")))
                        {
                            //string SaveLocation = ConfigurationManager.AppSettings["HealthCampFilesLocation"] + "\\";
                            string SaveLocation = ConfigurationManager.AppSettings["pgfilelocation"] + "\\";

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
                                        ExcelDt = ObjPackagePayerUploadBAL.ExcelDt(exl_conString, excelCommandString);
                                    }
                                    catch (OleDbException ex)
                                    {
                                        MessageLBL.Text = ex.ToString();//"Sheet name should be 'Sheet1'. Please correct it and try again.";
                                        return;
                                    }
                                    #endregion

                                    //int dbcolcount = DBTemplateDt.Rows.Count;
                                    int exlcolcount = ExcelDt.Columns.Count;
                                    bool istemplateok = false;
                                    int proc_code_count = ObjPackagePayerUploadBAL.getPayerTemplateMaxId(Convert.ToString(entitycode)) + 1; //1000;
                                    //if (dbcolcount.Equals(exlcolcount))
                                    //{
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
                                            //for (int count = 0; count < DBTemplateDt.Rows.Count; count++)
                                            //{
                                            //    DataColumn dc = new DataColumn(Convert.ToString(DBTemplateDt.Rows[count]["EXCELCOL_HEADER"]));
                                            //    InvalidDt.Columns.Add(dc);
                                            //}


                                            //System.Data.DataTable InvalidDt1 = InvalidDt.Clone();
                                            #endregion

                                            # region Creating table structure
                                            System.Data.DataTable ValidDt = new System.Data.DataTable();
                                            ArrayList objArrayList = new ArrayList();

                                            objArrayList = ObjPackagePayerUploadBAL.CreateDBStructure();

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


                                            if (ExcelDt.Rows.Count > 0)
                                            {
                                                foreach (DataRow exlrow in ExcelDt.Rows)
                                                {
                                                    colcnt = 0;

                                                    #region DATA VALIDATION THROUGH TEMPLATE ROWS
                                                   
                                                        rowcount++;
                                                        #region ITERATING THROUGH TEMPLATE ROWS

                                                        double result;
                                                        long result1;

                                                        #region IF FIELDS ARE MANDATORY

                                                        #region Procedure Name
                                                        if (exlrow["Procedure Name"] !=null)
                                                        {
                                                            if (exlrow[colcnt].ToString().Length < 3)
                                                            {
                                                                isinvalidrow = true;
                                                                exlrow.SetColumnError("Procedure Name", "Invalid length");
                                                            }
                                                            
                                                        }
                                                        else
                                                        {
                                                            isinvalidrow = true;
                                                            exlrow.SetColumnError("Procedure Name", "Invalid length");
                                                        }

                                                        #endregion
                                                        colcnt++;
                                                        #region Category
                                                        if (exlrow["Category"] != null)
                                                        {
                                                            if (exlrow[colcnt].ToString().Length < 3)
                                                            {
                                                                isinvalidrow = true;
                                                                exlrow.SetColumnError("Category", "Invalid length");
                                                            }

                                                        }
                                                        else
                                                        {
                                                            isinvalidrow = true;
                                                            exlrow.SetColumnError("Category", "Invalid length");
                                                        }

                                                        #endregion
                                                       
                                                        #region Grade Rate Range validation
                                                        int exlrowcount = 1;
                                                        string xlColname = "A";
                                                        
                                                        for (int counter = 1; counter < 7; counter++)
                                                        {
                                                            xlColname = xlColname + counter;
                                                            if (exlrow[xlColname] != null)
                                                            {
                                                                if (exlrow[xlColname].ToString().Length > 10)
                                                                {
                                                                    isinvalidrow = true;
                                                                    exlrow.SetColumnError(xlColname, "Enter grade between 0 and 10 digits.");
                                                                    break;
                                                                }

                                                            }
                                                            xlColname = string.Empty;
                                                            xlColname = "A";
                                                        }

                                                       

                                                        xlColname = "S";
                                                        for (int counter = 1; counter < 3; counter++)
                                                        {
                                                            xlColname = xlColname + counter;
                                                            if (exlrow[xlColname] != null)
                                                            {
                                                                if (exlrow[xlColname].ToString().Length > 10)
                                                                {
                                                                    isinvalidrow = true;
                                                                    exlrow.SetColumnError(xlColname, "Enter grade between 0 and 10 digits.");
                                                                    break;
                                                                }

                                                            }
                                                            xlColname = string.Empty;
                                                            xlColname = "S";
                                                        }


                                                        //xlColname = xlColname + counter;
                                                        if (exlrow["A1 + 10%"] != null)
                                                        {
                                                            if (exlrow["A1 + 10%"].ToString().Length > 10)
                                                            {
                                                                isinvalidrow = true;
                                                                exlrow.SetColumnError("A1 + 10%", "Enter grade between 0 and 10 digits.");
                                                                break;
                                                            }

                                                        }

                                                        if (exlrow["A1 + 20%"] != null)
                                                        {
                                                            if (exlrow["A1 + 20%"].ToString().Length > 10)
                                                            {
                                                                isinvalidrow = true;
                                                                exlrow.SetColumnError("A1 + 20%", "Enter grade between 0 and 10 digits.");
                                                                break;
                                                            }

                                                        }
                                                       
                                                        #endregion

                                                        #endregion

                                                        
                                                        #endregion
                                                    

                                                    if (!isinvalidrow)
                                                    {
                                                        #region VALID ROWS

                                                        Validrow = ValidDt.NewRow();
                                                        Validrow["PAYERCODE"] = Convert.ToString(entitycode);
                                                        Validrow["PROC_CODE"] = "H" + proc_code_count.ToString();
                                                        Validrow["PROC_NAME"] = Convert.ToString(exlrow["Procedure Name"]).Trim();
                                                        Validrow["CATEGORY"] = Convert.ToString(exlrow["Category"]).Trim();
                                                    if(Convert.ToString(exlrow["A1"])!="")
                                                        Validrow["PAYER_GRADE1"] = Convert.ToDouble(exlrow["A1"]);
                                                    if (Convert.ToString(exlrow["A2"]) != "")
                                                        Validrow["PAYER_GRADE2"] = Convert.ToDouble(exlrow["A2"]);
                                                    if (Convert.ToString(exlrow["A3"]) != "")
                                                        Validrow["PAYER_GRADE3"] = Convert.ToDouble(exlrow["A3"]);
                                                    if (Convert.ToString(exlrow["A4"]) != "")
                                                        Validrow["PAYER_GRADE4"] = Convert.ToDouble(exlrow["A4"]);
                                                    if (Convert.ToString(exlrow["A5"]) != "")
                                                        Validrow["PAYER_GRADE5"] = Convert.ToDouble(exlrow["A5"]);
                                                    if (Convert.ToString(exlrow["A6"]) != "")
                                                        Validrow["PAYER_GRADE6"] = Convert.ToDouble(exlrow["A6"]);
                                                    if (Convert.ToString(exlrow["S1"]) != "")
                                                        Validrow["PAYER_GRADE7"] = Convert.ToDouble(exlrow["S1"]);
                                                    if (Convert.ToString(exlrow["S2"]) != "")
                                                        Validrow["PAYER_GRADE8"] = Convert.ToDouble(exlrow["S2"]);                                                    
                                                    if (Convert.ToString(exlrow["A1 + 10%"]) != "")
                                                        Validrow["PAYER_GRADE9"] = Convert.ToDouble(exlrow["A1 + 10%"]);
                                                    if (Convert.ToString(exlrow["A1 + 20%"]) != "")
                                                        Validrow["PAYER_GRADE10"] = Convert.ToDouble(exlrow["A1 + 20%"]);
                                                   //if (Convert.ToString(exlrow["PayerGrade11"]) != "")
                                                   //     Validrow["PAYER_GRADE11"] = Convert.ToDouble(exlrow["PayerGrade11"]);
                                                   // if (Convert.ToString(exlrow["PayerGrade12"]) != "")
                                                   //     Validrow["PAYER_GRADE12"] = Convert.ToDouble(exlrow["PayerGrade12"]);
                                                   // if (Convert.ToString(exlrow["PayerGrade13"]) != "")
                                                   //     Validrow["PAYER_GRADE13"] = Convert.ToDouble(exlrow["PayerGrade13"]);
                                                   // if (Convert.ToString(exlrow["PayerGrade14"]) != "")
                                                   //     Validrow["PAYER_GRADE14"] = Convert.ToDouble(exlrow["PayerGrade14"]);
                                                   // if (Convert.ToString(exlrow["PayerGrade15"]) != "")
                                                   //     Validrow["PAYER_GRADE15"] = Convert.ToDouble(exlrow["PayerGrade15"]);
                                                        
                                                        ValidDt.Rows.Add(Validrow);
                                                        proc_code_count++;
                                                        #endregion 
                                                    }
                                                    
                                                    #endregion

                                                }

                                                if (!isinvalidrow)
                                                {
                                                    if (ValidDt.Rows.Count > 0)
                                                    {
                                                        bool isDuplicate = false;
                                                        #region CHECKING DUPLICATE RECORDs IN EXCEL
                                                        if (ValidDt.Rows.Count > 0)
                                                        {

                                                            ArrayList UniqueRecords = new ArrayList();
                                                            ArrayList DuplicateRecords = new ArrayList();
                                                            
                                                            foreach (DataRow dRow in ValidDt.Rows)
                                                            {
                                                                if (UniqueRecords.Contains(dRow["PROC_NAME"]))
                                                                {
                                                                    DuplicateRecords.Add(dRow);
                                                                    MessageLBL.Text = "Opps!! Duplicate Package Name found. Please correct it and try again..";
                                                                    isDuplicate = true;
                                                                    break;
                                                                }
                                                                else
                                                                {
                                                                    UniqueRecords.Add(dRow["PROC_NAME"]);

                                                                }
                                                            }
       
                                                        }
                                                        #endregion

                                                        if (!isDuplicate)
                                                        {
                                                            double hid = 0;
                                                            hid = ObjPackagePayerUploadBAL.getHid(Convert.ToString(entitycode));
                                                            string mode = ddlMode.SelectedValue.ToString().ToLower();
                                                            if (mode == "new")
                                                            {
                                                                ObjPackagePayerUploadBAL.DeletePackageTemplate(Convert.ToString(entitycode));  
                                                            }
                                                            ObjPackagePayerUploadBAL.SaveExcelData(ValidDt, Convert.ToString(entitycode), Convert.ToString(userid) , mode);
                                                            ObjPackagePayerUploadBAL.SaveAuditTrail(Convert.ToString(entitycode), filename, hid + 1, Convert.ToString(userid));
                                                            MessageLBL.Text = "Successfully uploaded Package Bulk data.";
                                                            //HttpRuntime.Cache.Insert(validDataCache, ValidDt, null, DateTime.Now.AddMinutes(30), TimeSpan.Zero);
                                                            FillPackageData();
                                                        }
                                                    }
                                                }
                                                else
                                                {
                                                    MessageLBL.Text = "Opps!! Invalid package excel data. It could not be upload. Please correct it and try again..";
 
                                                }
                                               

                                            }
                                            else
                                            {
                                                MessageLBL.Text = "There are no records in excel template.";
                                            }
                                        }
                                        else
                                        {
                                            MessageLBL.Text = "Excel File Does not match the defined Template.";
                                        }

                                        #endregion
                                    //}
                                    //else
                                    //{
                                    //    MessageLBL.Text = "Excel File Does not match the Payer defined Template.";
                                    //}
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
                            MessageLBL.Text = "Only .xls,.xlsx and .csv files are Allowed.";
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
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be problem in Network Connectivity. Please try again. " + ex.Message;
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be an Exception. " + ex.Message;
        }
    }

    private void Edit_Click(string proccode)
    {

        try
        {
            System.Data.DataTable dt = new System.Data.DataTable();
            ObjPackagePayerUploadBAL = new PackagePayerUploadBAL();
            string entitycode = Convert.ToString(Session["entitycode"]);
            dt = ObjPackagePayerUploadBAL.getPackageDataByProcedureCode(entitycode,Convert.ToString(proccode));

            if (dt.Rows.Count>0)
            {
                tbPkgedit.Visible = true;
                txtPackageName.Text = Convert.ToString(dt.Rows[0]["PROCEDURE_DESCRIPTION"]);
                txtCategory.Text = Convert.ToString(dt.Rows[0]["PKG_CATEGORY"]);
                txtA.Text = Convert.ToString(dt.Rows[0]["A1"]).Trim() ;
                txtB.Text = Convert.ToString(dt.Rows[0]["A2"]).Trim();
                txtC.Text = Convert.ToString(dt.Rows[0]["A3"]).Trim();
                txtD.Text = Convert.ToString(dt.Rows[0]["A4"]).Trim();
                txtE.Text = Convert.ToString(dt.Rows[0]["A5"]).Trim();
                txtF.Text = Convert.ToString(dt.Rows[0]["A6"]).Trim();
                txtG.Text = Convert.ToString(dt.Rows[0]["S1"]).Trim();
                txtH.Text = Convert.ToString(dt.Rows[0]["S2"]).Trim();
                txtI.Text = Convert.ToString(dt.Rows[0]["A1 + 10%"]).Trim();
                txtJ.Text = Convert.ToString(dt.Rows[0]["A1 + 20%"]).Trim();
                //txtK.Text = Convert.ToString(dt.Rows[0]["K"]).Trim();
                //txtL.Text = Convert.ToString(dt.Rows[0]["L"]).Trim();
                //txtM.Text = Convert.ToString(dt.Rows[0]["M"]).Trim();
                //txtN.Text = Convert.ToString(dt.Rows[0]["N"]).Trim();
                //txtO.Text = Convert.ToString(dt.Rows[0]["O"]).Trim();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.alert('Data is not available to edit.');", true);
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    private void GovtProc_Click(string proccode)
    {

        try
        {            
            string entitycode = Convert.ToString(Session["entitycode"]);    
            string userid = Convert.ToString(Session["userid"]);

            ObjPackagePayerUploadBAL = new PackagePayerUploadBAL();
            ObjPackagePayerUploadBAL.UpdateGovtProcedure(entitycode, proccode, userid);
            
            lblMsg.Text = "Government Reserved Procedure updated.";
            FillPackageData();
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    private void Audit_Click(string procode)
    {
        try
        {
            Response.Redirect("PackageGradeEditAuditrail.aspx?procode="+Convert.ToString(procode),false);

        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    private void FillPackageData()
    {
        System.Data.DataTable dt = null;
        try
        {

            string entitycode = Convert.ToString(Session["entitycode"]);
            dt = new System.Data.DataTable();
            ObjPackagePayerUploadBAL = new PackagePayerUploadBAL();
            dt = ObjPackagePayerUploadBAL.getPackageData(entitycode);
            
            if (dt.Rows.Count > 0)
            {

                GVPackageEdit.DataSource = dt;
                GVPackageEdit.DataBind();

                string cachekey = entitycode + "_PackageTemplateMaster";
                Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
            }
        }
        catch (HttpException ex)
        {
            throw ex;
        }
    }   
    
    private bool FinalValidation()
    {
        try
        {
            double result = 0;
            string entitycode = Convert.ToString(Session["entitycode"]);
            ObjPackagePayerUploadBAL = new PackagePayerUploadBAL();
            string proc_code = string.Empty;
            string procdesc = string.Empty;
            if (txtPackageName.Text.Trim().Length < 3)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Package Name.');", true);
                return false;
            }

            if (txtCategory.Text.Trim().Length < 3)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Category.');", true);
                return false;
            }
            procdesc = Convert.ToString(txtPackageName.Text);
            proc_code = Convert.ToString(ViewState["EditPack"]);
            if (ObjPackagePayerUploadBAL.IsExistPackage(entitycode, proc_code,procdesc))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Duplicate Package Name.');", true);
                return false;
            }

            if (txtA.Text.Trim().Length > 0)
            {
                if (txtA.Text.Trim().Length < 11)
                {
                    if (!double.TryParse(txtA.Text.Trim(), out result))
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Rate in numbers.');", true);
                        return false;
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Rate 0 to 10 digits.');", true);
                    return false;
                }
            }


            if (txtB.Text.Trim().Length > 0)
            {
                if (txtB.Text.Trim().Length < 11)
                {
                    if (!double.TryParse(txtB.Text.Trim(), out result))
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Rate in numbers.');", true);
                        return false;
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Rate 0 to 10 digits.');", true);
                    return false;
                }
            }


            if (txtC.Text.Trim().Length > 0)
            {
                if (txtC.Text.Trim().Length < 11)
                {
                    if (!double.TryParse(txtC.Text.Trim(), out result))
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Rate in numbers.');", true);
                        return false;
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Rate 0 to 10 digits.');", true);
                    return false;
                }
            }


            if (txtD.Text.Trim().Length > 0)
            {
                if (txtD.Text.Trim().Length < 11)
                {
                    if (!double.TryParse(txtD.Text.Trim(), out result))
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Rate in numbers.');", true);
                        return false;
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Rate 0 to 10 digits.');", true);
                    return false;
                }
            }


            if (txtE.Text.Trim().Length > 0)
            {
                if (txtE.Text.Trim().Length < 11)
                {
                    if (!double.TryParse(txtE.Text.Trim(), out result))
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Rate in numbers.');", true);
                        return false;
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Rate 0 to 10 digits.');", true);
                    return false;
                }

            }


            if (txtF.Text.Trim().Length > 0)
            {
                if (txtF.Text.Trim().Length < 11)
                {
                    if (!double.TryParse(txtF.Text.Trim(), out result))
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Rate in numbers.');", true);
                        return false;
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Rate 0 to 10 digits.');", true);
                    return false;
                }
            }


            if (txtG.Text.Trim().Length > 0)
            {
                if (txtG.Text.Trim().Length < 11)
                {
                    if (!double.TryParse(txtG.Text.Trim(), out result))
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Rate in numbers.');", true);
                        return false;
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Rate 0 to 10 digits.');", true);
                    return false;
                }
            }


            if (txtH.Text.Trim().Length > 0)
            {
                if (txtH.Text.Trim().Length < 11)
                {
                    if (!double.TryParse(txtH.Text.Trim(), out result))
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Rate in numbers.');", true);
                        return false;
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Rate 0 to 10 digits.');", true);
                    return false;
                }
            }


            if (txtI.Text.Trim().Length > 0)
            {
                if (txtI.Text.Trim().Length < 11)
                {
                    if (!double.TryParse(txtI.Text.Trim(), out result))
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Rate in numbers.');", true);
                        return false;
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Rate 0 to 10 digits.');", true);
                    return false;
                }
            }


            if (txtJ.Text.Trim().Length > 0)
            {
                if (txtJ.Text.Trim().Length < 11)
                {
                    if (!double.TryParse(txtJ.Text.Trim(), out result))
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Rate in numbers.');", true);
                        return false;
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Rate 0 to 10 digits.');", true);
                    return false;
                }
            }



            //if (txtK.Text.Trim().Length > 0)
            //{
            //    if (txtK.Text.Trim().Length < 11)
            //    {
            //        if (!double.TryParse(txtK.Text.Trim(), out result))
            //        {
            //            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Rate in numbers.');", true);
            //            return false;
            //        }
            //    }
            //    else
            //    {
            //        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Rate 0 to 10 digits.');", true);
            //        return false;
            //    }
            //}


            //if (txtL.Text.Trim().Length > 0)
            //{
            //    if (txtL.Text.Trim().Length < 11)
            //    {
            //        if (!double.TryParse(txtL.Text.Trim(), out result))
            //        {
            //            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Rate in numbers.');", true);
            //            return false;
            //        }
            //    }
            //    else
            //    {
            //        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Rate 0 to 10 digits.');", true);
            //        return false;
            //    }
            //}


            //if (txtM.Text.Trim().Length > 0)
            //{
            //    if (txtM.Text.Trim().Length < 11)
            //    {
            //        if (!double.TryParse(txtM.Text.Trim(), out result))
            //        {
            //            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Rate in numbers.');", true);
            //            return false;
            //        }
            //    }
            //    else
            //    {
            //        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Rate 0 to 10 digits.');", true);
            //        return false;
            //    }
            //}


            //if (txtN.Text.Trim().Length > 0)
            //{
            //    if (txtN.Text.Trim().Length < 11)
            //    {
            //        if (!double.TryParse(txtN.Text.Trim(), out result))
            //        {
            //            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Rate in numbers.');", true);
            //            return false;
            //        }
            //    }
            //    else
            //    {
            //        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Rate 0 to 10 digits.');", true);
            //        return false;
            //    }
            //}


            //if (txtO.Text.Trim().Length > 0)
            //{
            //    if (txtO.Text.Trim().Length < 11)
            //    {
            //        if (!double.TryParse(txtO.Text.Trim(), out result))
            //        {
            //            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Rate in numbers.');", true);
            //            return false;
            //        }
            //    }
            //    else
            //    {
            //        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Enter Rate 0 to 10 digits.');", true);
            //        return false;
            //    }
            //}


            return true;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    

protected void ExcelImageBtn_Click(object sender, EventArgs e)
    {
        System.Data.DataTable soDt = null;
        System.Data.DataTable oDt = null;
        string entitytype = Session["entitytype"].ToString();
        string entitycode = Session["entitycode"].ToString();

        try
        {
            string cachekey = entitycode + "_PackageTemplateMaster";
            soDt = (System.Data.DataTable)Cache[cachekey];

            if (soDt == null)
            {
                MessageLBL.Text = "Please Generate MIS and proceed to download";
                return;
            }
            oDt = soDt.Copy();

 		if (oDt.Columns.Contains("PROCEDURECODE"))
			oDt.Columns.Remove("PROCEDURECODE");

		if (oDt.Columns.Contains("Payercode"))
			oDt.Columns.Remove("Payercode");


            using (ExcelPackage excelPackage = new ExcelPackage())
            {
                ExcelWorksheet workSheet = excelPackage.Workbook.Worksheets.Add("Reports");
                workSheet.Cells["A1"].LoadFromDataTable(oDt, true, OfficeOpenXml.Table.TableStyles.None);

                Response.Clear();
                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                Response.AddHeader("content-disposition", string.Format("attachment;  filename={0}", "MISReport.xlsx"));
                Response.BinaryWrite(excelPackage.GetAsByteArray());
                Response.Flush();
                Response.End();
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be an Exception." + ex.ToString();
        }
        finally
        {
            if (oDt != null)
                oDt.Dispose();
            if (soDt != null)
                soDt.Dispose();
        }
    }

    protected void btnDownload_Click(object sender, EventArgs e)
    {
        HelperBAL objHelper = null;
        System.Data.DataTable soDt = null;
        System.Data.DataTable oDt = null;
        string cachkey = "";
        string entitycode = Convert.ToString(Session["entitycode"]);
        string userRole = Session["userrole"].ToString().Trim();
        try
        {
            cachkey = entitycode + "_PackageTemplateMaster";
            soDt = (System.Data.DataTable)Cache[cachkey];
            if (soDt == null)
            {
                lblMsg.Text = "Please generate and download";
                return;
            }
            oDt = soDt.Copy();

            if (oDt.Columns.Contains("Payercode"))
            {
                oDt.Columns.Remove("Payercode");
            }

            objHelper = new HelperBAL();
            string strBody = objHelper.DataTable2ExcelString(oDt);
            Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            Response.AppendHeader("Content-disposition", "attachment; filename=MISReport.xls");
            Response.Write(strBody);
        }
        catch (HttpException ex)
        {
            lblMsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            lblMsg.Text = "There seems to be an Exception." + ex.ToString();
        }
        finally
        {
            if (oDt != null)
                oDt.Dispose();
            if (soDt != null)
                soDt.Dispose();
            objHelper = null;
        }
    }
    #endregion
   
}
