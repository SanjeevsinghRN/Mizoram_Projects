/*'**************************************************************************************************
'   File Name			: UploadMemberExcel.aspx.cs
'   Author Name		    :   
'   Date of creation	: 
'   Summary				: Upload Member Excel Details
'   Revision History
'   Date                Changed By              Summary
'--------------------------------------------------------------------------
'   [date changed]      [name]           		[summary of change made. You can place the 
'															Issue number if change is made against any
'															Issue else place a summary of change made.]
 * 13/01/2011           Bipin Kumar             Code Quality, Performance, default template, varying template, bugs fixing
' **************************************************************************************************/

using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using Oracle.ManagedDataAccess.Client;
using System.IO;
using System.Data.OleDb;
using System.Globalization;
using System.Xml;
using Excel;

public partial class Payer_UploadMemberExcel : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    string policymapEntitycode = "T_12860";
    PolicyBAL objPolicyBAL = null ;
    UploadMemberExcelBAL objUploadMemberExcelBAL = null;
    HelperUI objhelperUI = null;

    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["userid"] == null)
            {
                Response.Redirect("../hConnect/SessionExpiredhCon.htm");
            }
            else
            {
                Server.ScriptTimeout = 1000; //HTTP run-time out is 10 minutes. 

                if (!IsPostBack)
                {
                    string userrole = Session["userrole"].ToString().Trim();
                    string entitytype = Session["entitytype"].ToString();
                    if ((entitytype != "I") && (entitytype != "T"))
                    {
                        Response.Redirect("~/hConnect/LoginPPN.aspx");
                    }
                    else
                    {
                        string entitycode = Convert.ToString(Session["entitycode"]);

                        if (entitycode == policymapEntitycode)
                        {
                            Div_InsCorp.Visible = false;
                        }

                        if (entitytype.Equals("I"))
                        {
                            LblIns_TPA.Text = "TPA";
                        }
                        else
                        {
                            LblIns_TPA.Text = "Insurance Company";
                        }
                        FillAllInsuranceTpa();
                       // FillCorporate();
                        FillUploadedFiles();
                      //  FillPolicy();
                        FillPolicyKey();
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception.  !!" + ex.Message;
        }
    }

    protected void GVUploadedFiles_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            string Cachekey = "PayerUploadExcelFiles_" + entitycode;
            if (Cache[Cachekey] == null)
            {
                FillUploadedFiles();
            }
            GVUploadedFiles.DataSource = (System.Data.DataTable)Cache[Cachekey];
            GVUploadedFiles.DataBind();
            GVUploadedFiles.PageIndex = e.NewPageIndex;
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception.  !!" + ex.Message;
        }
    }

    protected void BTNUpdate_Click(object sender, EventArgs e)
    {
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);

            if (entitycode == policymapEntitycode)
            {
                //UploadMemberExcelMapPolicyNo();
            }
            else
            {
                UploadMemberExcel();
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception.  !!" + ex.Message;
        }
    }

    protected void DdlInsTPA_SelectedIndexChanged(object sender, EventArgs e)
    {
        FillPolicy();
    }
    #endregion

   #region PRIVATE METHODS

    private void UploadExcel()
    {
        string[] ExcelHeader = new string[] { "MEMBERNAME*", "BRANCHCODE*", "BRANCHNAME", "BRANCHZONE*", "AGENTCODE*", "AGENTNAME", "AGENT MOB", "MEMB MOB", "AGE*", "DOB", "GENDER*", "IDCARD TYPE", "IDCARD NO", "MARITALSTATAUS", "ADDRESS", "CITY", "PINCODE", "STATE", "FATHER", "HUSBAND", "APPNO", "APPDATE", "POLICYNO*", "POLICYPREMIUM*", "POLICYTYPE*", "POLSUM_ASSURED", "MEMBTYPE", "CORPORATE", "POLICY_SDATE*", "POLICY_CLOSEDATE*", "FIRST_PREMDATE", "Frequency*", "EMPLOYEECODE", "NPS_NO", "GRADE", "RELATION_EMP" };
        string UserID = Convert.ToString(Session["userid"]);
        string policyTypeID = "";
        string entitycode = Convert.ToString(Session["entitycode"]);
        CultureInfo culture = new CultureInfo("ru-RU");
        if (ddlpolicytype.SelectedIndex > 0)
        {
           policyTypeID = ddlpolicytype.SelectedValue.Trim();
        }
        System.Data.DataTable dt = null;
        #region Usertable
        System.Data.DataTable table = new System.Data.DataTable();
        DataColumn col = new DataColumn();
        col = new DataColumn("MEMBERNAME*", typeof(System.String));
        table.Columns.Add(col);
        col = new DataColumn("BRANCHCODE*", typeof(System.String));
        table.Columns.Add(col);
        col = new DataColumn("BRANCHNAME", typeof(System.String));
        table.Columns.Add(col);
        col = new DataColumn("BRANCHZONE*", typeof(System.String));
        table.Columns.Add(col);
        col = new DataColumn("AGENTCODE*", typeof(System.String));
        table.Columns.Add(col);
        col = new DataColumn("AGENTNAME", typeof(System.String));
        table.Columns.Add(col);
        col = new DataColumn("AGENT MOB", typeof(System.Double));
        table.Columns.Add(col);
        col = new DataColumn("MEMB MOB", typeof(System.Double));
        table.Columns.Add(col);
        col = new DataColumn("AGE*", typeof(System.Int16));
        table.Columns.Add(col);
        col = new DataColumn("DOB", typeof(System.DateTime));
        table.Columns.Add(col);
        col = new DataColumn("GENDER*", typeof(System.String));
        table.Columns.Add(col);
        col = new DataColumn("IDCARD TYPE", typeof(System.String));
        table.Columns.Add(col);
        col = new DataColumn("IDCARD NO", typeof(System.String));
        table.Columns.Add(col);
        col = new DataColumn("MARITALSTATAUS", typeof(System.String));
        table.Columns.Add(col);      
        col = new DataColumn("ADDRESS", typeof(System.String));
        table.Columns.Add(col);
        col = new DataColumn("CITY", typeof(System.String));
        table.Columns.Add(col);
        col = new DataColumn("PINCODE", typeof(System.String));
        table.Columns.Add(col);
        col = new DataColumn("STATE", typeof(System.String));
        table.Columns.Add(col);
        col = new DataColumn("FATHER", typeof(System.String));
        table.Columns.Add(col);
        col = new DataColumn("HUSBAND", typeof(System.String));
        table.Columns.Add(col);
        col = new DataColumn("APPNO", typeof(System.String));
        table.Columns.Add(col);
        col = new DataColumn("APPDATE", typeof(System.String));
        table.Columns.Add(col);
        col = new DataColumn("POLICYNO*", typeof(System.String));
        table.Columns.Add(col);
        col = new DataColumn("POLICYPREMIUM*", typeof(System.Double));
        table.Columns.Add(col);
        col = new DataColumn("POLICYTYPE*", typeof(System.String));
        table.Columns.Add(col);
        col = new DataColumn("POLSUM_ASSURED", typeof(System.Double));
        table.Columns.Add(col);
        col = new DataColumn("MEMBTYPE", typeof(System.String));
        table.Columns.Add(col);
        col = new DataColumn("CORPORATE", typeof(System.String));
        table.Columns.Add(col);
        col = new DataColumn("POLICY_SDATE*", typeof(System.DateTime));
        table.Columns.Add(col);
        col = new DataColumn("POLICY_CLOSEDATE*", typeof(System.DateTime));
        table.Columns.Add(col);
        col = new DataColumn("FIRST_PREMDATE", typeof(System.DateTime));
        table.Columns.Add(col);
        col = new DataColumn("Frequency*", typeof(System.String));
        table.Columns.Add(col);
        col = new DataColumn("EMPLOYEECODE", typeof(System.String));
        table.Columns.Add(col);
        col = new DataColumn("NPS_NO", typeof(System.String));
        table.Columns.Add(col);
        col = new DataColumn("GRADE", typeof(System.String));
        table.Columns.Add(col);
        col = new DataColumn("RELATION_EMP", typeof(System.String));
        table.Columns.Add(col);       
        #endregion
        if (FileUpload1.HasFile)
        {
            if ((FileUpload1.PostedFile.ContentLength > 0) && (FileUpload1.PostedFile.ContentLength < UploadFileMaxSize))
            {
                string extension = System.IO.Path.GetExtension(FileUpload1.PostedFile.FileName);
                if (extension.ToLower().Equals(".xls") || (extension.ToLower().Equals(".csv")))
                {
                    string SaveLocation = ConfigurationManager.AppSettings["PayerMemberLocation"];
                    string filename = entitycode + "_" + DateTime.Now.ToString("dd-MM-yyyy") + "_" + System.IO.Path.GetFileName(FileUpload1.PostedFile.FileName);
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

                    SaveLocation = SaveLocation + filename;
                    FileUpload1.PostedFile.SaveAs(SaveLocation);

                    if (File.Exists(SaveLocation))
                    {
                        System.Data.DataTable ExcelDt = null;
                        try
                        {
                            try
                            {
                                objhelperUI = new HelperUI();
                                ExcelDt = objhelperUI.GetValidatedExcelTemplate(SaveLocation);

                            }
                            catch (Exception ex)
                            {
                                Lblmsg.Text = "First Sheet Name should be 'Sheet1'. Please correct it and try again.";
                                return;
                            }

                            int columncount = 0;
                            foreach (DataColumn exlcolumn in ExcelDt.Columns)
                            {
                                for (int i = 0; i < ExcelHeader.Length; i++)
                                {
                                    if (exlcolumn.ColumnName.ToLower().Trim() == ExcelHeader[i].ToLower().Trim())
                                    {
                                        columncount++;
                                        break;
                                    }
                                }

                            }

                            if (ExcelHeader.Length == columncount)
                            {
                                int recordCount = 0;
                                int succescnt = 0;
                                int failurecnt = 0;

                                int colcnt = 0;
                                int rowcnt = 0;       
                                string msg = "";
                                long age;
                                long outresult = 0;
                                //Start Getting Upload ID
                                int uploadID = 0;
                                //objHCAttendeeBAL = new HCAttendeeBAL();
                                //string maxuploadid = objHCAttendeeBAL.GetAttendeeBulkUploadMaxID(entitycode);
                                //if (maxuploadid != "")
                                //{
                                //    uploadID = Convert.ToInt32(maxuploadid) + 1;
                                //}

                                foreach (DataRow exlrow in ExcelDt.Rows)
                                {                             
                                    table.Rows.Add(table.NewRow());
                                    table.Rows[recordCount]["MEMBERNAME*"] = Convert.ToString(exlrow["MEMBERNAME*"]);
                                    table.Rows[recordCount]["BRANCHCODE*"] = Convert.ToString(exlrow["BRANCHCODE*"]);
                                    table.Rows[recordCount]["BRANCHNAME"] = Convert.ToString(exlrow["BRANCHNAME"]);
                                  //  table.Rows[recordCount]["CardNo"] = Convert.ToString(exlrow["BRANCHNAME"]);
                                    table.Rows[recordCount]["BRANCHZONE*"] = Convert.ToString(exlrow["BRANCHZONE*"]);
                                    table.Rows[recordCount]["AGENTCODE*"] = Convert.ToString(exlrow["AGENTCODE*"]);
                                    table.Rows[recordCount]["AGENTNAME"] = Convert.ToString(exlrow["AGENTNAME"]);
                                     if (IsDouble(exlrow["AGENT MOB"].ToString()))
                                        {
                                           table.Rows[recordCount]["AGENT MOB"] = Convert.ToDouble(exlrow["AGENT MOB"]);
                                        }
                                        else
                                        {
                                            table.Rows[recordCount]["AGENT MOB"] = DBNull.Value;
                                        }                                    
                                  
                                       if (IsDouble(exlrow["MEMB MOB"].ToString()))
                                        {
                                           table.Rows[recordCount]["MEMB MOB"] = Convert.ToDouble(exlrow["MEMB MOB"]);
                                        }
                                        else
                                        {
                                            table.Rows[recordCount]["MEMB MOB"] = DBNull.Value;
                                        }       
                                        if (exlrow["AGE*"].ToString() != "")
                                        {
                                            table.Rows[recordCount]["AGE*"] = Convert.ToInt16(exlrow["AGE*"]);
                                        }
                                        else
                                        {
                                            table.Rows[recordCount]["AGE*"] = DBNull.Value;
                                        }
                                       string DOB = exlrow["DOB"].ToString();
                                     if (DOB != "")
                                     {
                                         table.Rows[recordCount]["DOB"] = Convert.ToDateTime(DOB, culture); // Convert.ToDateTime(exlrow["DateOfBirth"]).ToShortDateString();
                                     }
                                    else
                                    {
                                        table.Rows[recordCount]["DOB"] = DBNull.Value;
                                    }

                                    table.Rows[recordCount]["GENDER*"] = Convert.ToString(exlrow["GENDER*"]);
                                    table.Rows[recordCount]["IDCARD TYPE"] = Convert.ToString(exlrow["IDCARD TYPE"]);                                  
                                    table.Rows[recordCount]["IDCARD NO"] = Convert.ToString(exlrow["IDCARD NO"]);
                                    table.Rows[recordCount]["MARITALSTATAUS"] = Convert.ToString(exlrow["MARITALSTATAUS"]);
                                   
                                    table.Rows[recordCount]["ADDRESS"] = Convert.ToString(exlrow["ADDRESS"]);
                                    table.Rows[recordCount]["CITY"] = Convert.ToString(exlrow["CITY"]);
                                    table.Rows[recordCount]["PINCODE"] = Convert.ToString(exlrow["PINCODE"]);
                                    table.Rows[recordCount]["STATE"] = Convert.ToString(exlrow["STATE"]);
                                    table.Rows[recordCount]["FATHER"] = Convert.ToString(exlrow["FATHER"]);
                                    table.Rows[recordCount]["HUSBAND"] = Convert.ToString(exlrow["HUSBAND"]);

                                    table.Rows[recordCount]["APPNO"] = Convert.ToString(exlrow["APPNO"]);
                                    table.Rows[recordCount]["APPDATE"] = Convert.ToString(exlrow["APPDATE"]);
                                       string ApDate = exlrow["APPDATE"].ToString();
                                     if (ApDate != "")
                                     {
                                         table.Rows[recordCount]["APPDATE"] = Convert.ToDateTime(ApDate, culture);
                                     }
                                    else
                                    {
                                        table.Rows[recordCount]["APPDATE"] = DBNull.Value;
                                    }

                                    table.Rows[recordCount]["POLICYNO*"] = Convert.ToString(exlrow["POLICYNO*"]);
                                    if (IsDouble(exlrow["POLICYPREMIUM*"].ToString()))
                                    {
                                        table.Rows[recordCount]["POLICYPREMIUM*"] = Convert.ToDouble(exlrow["POLICYPREMIUM*"]);
                                    }
                                    else
                                    {
                                        table.Rows[recordCount]["POLICYPREMIUM*"] = DBNull.Value;
                                    }

                                    table.Rows[recordCount]["POLICYTYPE*"] = Convert.ToString(exlrow["POLICYTYPE*"]);

                                    if (IsDouble(exlrow["POLSUM_ASSURED"].ToString()))
                                    {
                                       table.Rows[recordCount]["POLSUM_ASSURED"] = Convert.ToDouble(exlrow["POLSUM_ASSURED"]);
                                    }
                                    else
                                    {
                                        table.Rows[recordCount]["POLSUM_ASSURED"] = DBNull.Value;
                                    }
                                    table.Rows[recordCount]["MEMBTYPE"] = Convert.ToString(exlrow["MEMBTYPE"]);
                                    table.Rows[recordCount]["CORPORATE"] = Convert.ToString(exlrow["CORPORATE"]);


                                    string SDate = exlrow["POLICY_SDATE*"].ToString();
                                     if (SDate != "")
                                     {
                                         table.Rows[recordCount]["POLICY_SDATE*"] = Convert.ToDateTime(SDate, culture);
                                     }
                                    else
                                    {
                                        table.Rows[recordCount]["POLICY_SDATE*"] = DBNull.Value;
                                    }

                                    string CDate = exlrow["POLICY_CLOSEDATE*"].ToString();
                                     if (CDate != "")
                                     {
                                         table.Rows[recordCount]["POLICY_CLOSEDATE*"] = Convert.ToDateTime(CDate, culture);
                                     }
                                    else
                                    {
                                        table.Rows[recordCount]["POLICY_CLOSEDATE*"] = DBNull.Value;
                                    }
                                    string FDate = exlrow["FIRST_PREMDATE"].ToString();
                                     if (FDate != "")
                                     {
                                         table.Rows[recordCount]["FIRST_PREMDATE"] = Convert.ToDateTime(FDate, culture);
                                     }
                                    else
                                    {
                                        table.Rows[recordCount]["FIRST_PREMDATE"] = DBNull.Value;
                                    }
                                    table.Rows[recordCount]["Frequency*"] = Convert.ToString(exlrow["Frequency*"]);
                                    table.Rows[recordCount]["EMPLOYEECODE"] = Convert.ToString(exlrow["EMPLOYEECODE"]);
                                    table.Rows[recordCount]["NPS_NO"] = Convert.ToString(exlrow["NPS_NO"]);
                                    table.Rows[recordCount]["GRADE"] = Convert.ToString(exlrow["GRADE"]);
                                    table.Rows[recordCount]["RELATION_EMP"] = Convert.ToString(exlrow["RELATION_EMP"]);
                                    recordCount++;
                                    rowcnt++;
                                }

                                if (recordCount > 0)
                                {
                                    try
                                    {
                                        objUploadMemberExcelBAL = new UploadMemberExcelBAL();
                                        objUploadMemberExcelBAL.BulkUpload(table );
                                      //  objHCAttendeeBAL.InsertHCExecelUploadInfo(entitycode, filename, UserID, rowcnt);

                                       // dt = objHCAttendeeBAL.GetFailureInfo(entitycode, policyTypeID);
                                        dt = new System.Data.DataTable();
                                        GVUpload.DataSource = dt;
                                        GVUpload.DataBind();

                                        string Cachekey = "PayerUploadExcelFiles_" + entitycode;
                                        if (Cache[Cachekey] != null)
                                        {
                                            Cache.Remove(Cachekey);
                                        }

                                        FillUploadedFiles();
                                        if (dt.Rows.Count > 0)
                                        {
                                            failurecnt = Convert.ToInt16(dt.Rows[0]["FailureCount"]);
                                        }
                                        else
                                        {
                                            failurecnt = 0;
                                        }
                                        succescnt = recordCount - failurecnt;
                                        Lblmsg.Text = succescnt + " Records Created Succesfully.<br/>";
                                        if (failurecnt != 0)
                                        {
                                            Lblmsg.Text += failurecnt + " Records are not Created due to following Problems. ";
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        Lblmsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
                                    }
                                    finally
                                    {
                                        if (dt != null) dt.Dispose();
                                        if (table != null) table.Dispose();
                                    }
                                }
                            }
                            else
                            {
                                string msg = "Invalid Attendee Data Excel Template !! Excel Should Contains Following Columns.\n";
                                for (int i = 0; i < ExcelHeader.Length; i++)
                                {
                                    msg += ExcelHeader[i] + ",";
                                }
                                msg = msg.Trim(',');
                                Lblmsg.Text = msg;
                            }

                        }
                        catch (HttpException ex)
                        {
                            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
                        }
                        catch (Exception ex)
                        {
                            Lblmsg.Text = "There seems to be an Exception.  !!" + ex.Message;
                        }
                        finally
                        {
                            if (ExcelDt != null) ExcelDt = null;
                        }
                    }
                    else
                    {
                        Lblmsg.Text = "Excel File Does not Exist!!";
                    }
                }
                else
                {
                    Lblmsg.Text = "Only .xls and .csv files are Allowed !!";
                }
            }
            else //Max Size is 4 MB
            {
                Lblmsg.Text = "Excel File size is too large...Upload a File of size less than 4 MB !!";
            }
        }

    }

    private void FillAllInsuranceTpa()
    {
        string cachekey = "";
        System.Data.DataTable dt = null;
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            string entitytype = Session["entitytype"].ToString();
            string cardtypeenable = "";
            switch (entitytype)
            {
                case "I":                  
                    cachekey = entitycode + "EnablePayerTPAAff";
                    if (Cache[cachekey] == null)
                    {
                        new NewEntityBAL().GetPayerTPAAff(entitycode);
                    }
                    cardtypeenable = Convert.ToString(Cache[cachekey]);
                    if (cardtypeenable == "Y")
                    {
                        cachekey = entitycode + "_PayerTPAAff";
                        if (Cache[cachekey] == null)
                        {
                            new NewEntityBAL().GetPayerTPAAff(entitycode);
                        }
                        dt = (System.Data.DataTable)Cache[cachekey];
                        if (dt.Rows.Count > 0)
                        {
                            DdlInsTPA.DataSource = dt;
                            DdlInsTPA.DataTextField = Convert.ToString(dt.Columns[1]);
                            DdlInsTPA.DataValueField = Convert.ToString(dt.Columns[0]);
                            DdlInsTPA.DataBind();
                        }
                    }
                    DdlInsTPA.Items.Insert(0, "Select TPA");
                    DdlInsTPA.Items[0].Value = "0";
                    break;
                case "T":
                   
                    cachekey = entitycode + "EnablePayerInsuranceAff";
                    if (Cache[cachekey] == null)
                    {
                        new NewEntityBAL().GetPayerInsuranceAff(entitycode);
                    }
                    cardtypeenable = Convert.ToString(Cache[cachekey]);
                    if (cardtypeenable == "Y")
                    {
                        cachekey = entitycode + "_PayerInsuranceAff";
                        if (Cache[cachekey] == null)
                        {
                            new NewEntityBAL().GetPayerInsuranceAff(entitycode);
                        }
                        dt = (System.Data.DataTable)Cache[cachekey];
                        if (dt.Rows.Count > 0)
                        {
                            DdlInsTPA.DataSource = dt;
                            DdlInsTPA.DataTextField = Convert.ToString(dt.Columns[1]);
                            DdlInsTPA.DataValueField = Convert.ToString(dt.Columns[0]);
                            DdlInsTPA.DataBind();
                        }
                    }
                    DdlInsTPA.Items.Insert(0, "Select Insurance");
                    DdlInsTPA.Items[0].Value = "0";
                    break;
            }
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    private void FillPolicy()
    {
        /* This Method is Used to Get Insurance Company Based Policy Product and Bind in to Policy Product DropDown List. */
        objPolicyBAL = new PolicyBAL();
        string entitycode = Convert.ToString(Session["entitycode"]);
        string InsComp = "";
        string condQuery = "";
        System.Data.DataTable  poldt = null;
        try
        {
            if (DdlInsTPA.SelectedIndex > 0)
            {
                condQuery = " AND INSCOMP_CODE=? ";

                InsComp = DdlInsTPA.SelectedValue;
                poldt = new System.Data.DataTable();
                poldt = objPolicyBAL.FillPolicyProduct(entitycode, InsComp, condQuery);
                ddlpolicytype.Items.Clear();
                ddlpolicytype.DataSource = poldt;
                ddlpolicytype.DataTextField = poldt.Columns[1].ToString();
                ddlpolicytype.DataValueField = poldt.Columns[0].ToString();
                ddlpolicytype.DataBind();
                ddlpolicytype.Items.Insert(0, "Select Policy");
                ddlpolicytype.Items[0].Value = "0";
            }
            else
            {
                ddlpolicytype.Items.Clear();
                ddlpolicytype.Items.Insert(0, new ListItem("Select Policy", "0"));
            }
        }
        finally
        {
            objPolicyBAL = null;
        }
    }

    private void FillPolicyKey()
    {
        DdlEmpNPS.Items.Clear();
        DdlEmpNPS.Items.Insert(0, "EmpID");
        DdlEmpNPS.Items[0].Value = "EmpID";
        DdlEmpNPS.Items.Insert(1, "NPSN");
        DdlEmpNPS.Items[1].Value = "NPSN";
        DdlEmpNPS.Items.Insert(2, "Both");
        DdlEmpNPS.Items[2].Value = "Both";
        ////DdlEmpNPS.Items.Insert(3, "NPSN Alone");
        ////DdlEmpNPS.Items[3].Value = "NPSN Alone";
        DdlEmpNPS.SelectedIndex = 0;
    }

    private void FillUploadedFiles()
    {
        objUploadMemberExcelBAL = new UploadMemberExcelBAL();
        System.Data.DataTable dt = null;
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            dt = new System.Data.DataTable();
            dt=objUploadMemberExcelBAL.FillUploadedFiles(entitycode);                
            string Cachekey = "PayerUploadExcelFiles_" + entitycode;
            if (Cache[Cachekey] == null)
            {
                Cache.Insert(Cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
            }
            dt = (System.Data.DataTable )Cache[Cachekey];
            GVUploadedFiles.DataSource = dt;
            GVUploadedFiles.DataBind();

            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "parent.resizeCaller();", true);
        }
        finally
        {         
            if (dt != null) dt.Dispose();
        }
    }
    
    private System.Data.DataTable GetDefaultTemplate()
    {
        System.Data.DataTable newDataTable = null;
        DataRow dataRow = null;
        XmlDocument doc = null;
        XmlNodeList nodes = null;

        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            string DefaultMemberTemplateCacheKey = "DefaultMemberTemplateCacheKey_" + entitycode;

            if (Cache[DefaultMemberTemplateCacheKey] != null)
            {
                newDataTable = (System.Data.DataTable)Cache[DefaultMemberTemplateCacheKey];
            }
            else
            {
                string appPath = Request.ApplicationPath;
                string physicalPath = Request.MapPath(appPath);

                //DBTemplateDt.TableName = "DBTemplateDt";
                //DBTemplateDt.WriteXml(physicalPath + "\\DefaultExcelTemplate\\DefaultExcelTemplate.xml");

                newDataTable = new System.Data.DataTable("DBTemplateDt");
                newDataTable.Columns.Add("ENTITYCODE");
                newDataTable.Columns.Add("EXCELCOL");
                newDataTable.Columns.Add("MAPPINGFIELD");
                newDataTable.Columns.Add("MANDATORY");
                newDataTable.Columns.Add("FIELDID");
                newDataTable.Columns.Add("EXCELCOL_HEADER");

                doc = new XmlDocument();
                try
                {
                    doc.Load(physicalPath + "\\DefaultExcelTemplate\\DefaultExcelTemplate.xml");
                }
                catch
                {
                    Lblmsg.Text = "Default Template Not Found.";
                }

                nodes = doc.DocumentElement.SelectNodes("/DocumentElement/DBTemplateDt");

                foreach (XmlNode node in nodes)
                {
                    dataRow = newDataTable.NewRow();
                    dataRow["ENTITYCODE"] = "";
                    dataRow["EXCELCOL"] = node["EXCELCOL"].InnerText;
                    dataRow["MAPPINGFIELD"] = node["MAPPINGFIELD"].InnerText;
                    dataRow["MANDATORY"] = node["MANDATORY"].InnerText;
                    dataRow["FIELDID"] = node["FIELDID"].InnerText;
                    dataRow["EXCELCOL_HEADER"] = node["EXCELCOL_HEADER"].InnerText;
                    newDataTable.Rows.Add(dataRow);
                }

                newDataTable.AcceptChanges();
                Cache.Insert(DefaultMemberTemplateCacheKey, newDataTable, null, DateTime.MaxValue, TimeSpan.FromDays(1));
            }
        }
        finally
        {
            dataRow = null;
            doc = null;
            nodes = null;
        }

        return newDataTable;
    }

    private String RelationMapping(String InputRelation)
    {
        String OutputRelation = "";
        String[] Words;
        Char SplitChar;

        if (InputRelation.Trim().Length > 0)
        {
            InputRelation = InputRelation.Trim().ToLower();

            if (InputRelation.Contains("self") || InputRelation.Contains("employee")) return ("Self/Employee");
            else if (InputRelation.Contains(" ")) { Words = InputRelation.Split(' '); SplitChar = ' '; }
            else if (InputRelation.Contains("-")) { Words = InputRelation.Split('-'); SplitChar = '-'; }
            else if (InputRelation.Contains("/")) { Words = InputRelation.Split('/'); SplitChar = '/'; }
            else return (InputRelation.Substring(0, 1).ToUpper() + InputRelation.Substring(1, InputRelation.Length - 1));

            try
            {
                for (int i = 0; i < Words.Length; i++)
                {
                    OutputRelation = OutputRelation + SplitChar.ToString() + Words[i].Trim().Substring(0, 1).ToUpper() + Words[i].Trim().Substring(1, Words[i].Trim().Length - 1);
                }

                OutputRelation = OutputRelation.Trim(SplitChar);
            }
            catch { }
        }
        return OutputRelation;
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

    private string ConvertToUSFormat(String inputDate)
    {
        string[] splitDate = inputDate.Split('/');
        return (splitDate[1] + "/" + splitDate[0] + "/" + splitDate[2]);
    }

    private void UploadMemberExcel()
    {
        //Getting Excel Template info. 
        string sql = "";
        System.Data.DataTable DBTemplateDt = null;        
        objUploadMemberExcelBAL = new UploadMemberExcelBAL();
        string entitycode = Convert.ToString(Session["entitycode"]);
        string MemberTemplateCacheKey = "MemberTemplateCacheKey_" + entitycode;

        try
        {
            if (Cache[MemberTemplateCacheKey] != null)
            {
                DBTemplateDt = (System.Data.DataTable)Cache[MemberTemplateCacheKey];
            }
            else
            {
                DBTemplateDt = new System.Data.DataTable();
                DBTemplateDt = objUploadMemberExcelBAL.UploadMemberExcel(entitycode);
                Cache.Insert(MemberTemplateCacheKey, DBTemplateDt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception.  !!" + ex.Message;
        }

        //  string corp = "";
        // string corpid = "";
        string membtype = "";
        string policyTypeID = "";
        string insuranceCompanyName = "";
        string insuranceCompanyID = "";

        //If no master template defined, then get the default template. 
        if (DBTemplateDt.Rows.Count < 1)
        {
            DBTemplateDt = GetDefaultTemplate();
        }

        if (DBTemplateDt.Rows.Count > 0)
        {
            #region IF TEMPLATE COLUMN EXISTS

            //If Corporate is selected
            //if (DdlCorporate.SelectedIndex > 0)
            //{
            //    corp = DdlCorporate.SelectedItem.Text.Trim();
            //    corpid = DdlCorporate.SelectedValue.Trim();
            //    membtype = "Corporate";
            //}

            //Getting Policy Type
            if (ddlpolicytype.SelectedIndex > 0)
            {
                policyTypeID = ddlpolicytype.SelectedValue.Trim();
            }

            if (FileUpload1.HasFile)
            {
                if ((FileUpload1.PostedFile.ContentLength > 0) && (FileUpload1.PostedFile.ContentLength < UploadFileMaxSize))
                {
                    string extension = System.IO.Path.GetExtension(FileUpload1.PostedFile.FileName);

                    if (extension.ToLower().Equals(".xls") || (extension.ToLower().Equals(".csv")))
                    {
                        string SaveLocation = ConfigurationManager.AppSettings["PayerMemberLocation"] + "\\";
                        string filename = entitycode + "_" + DateTime.Now.ToString("dd-MM-yyyy h.mmtt") + "_" + System.IO.Path.GetFileName(FileUpload1.PostedFile.FileName);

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

                        SaveLocation = SaveLocation + filename;
                        FileUpload1.PostedFile.SaveAs(SaveLocation);

                        string connectionString1 = "Provider = Microsoft.Jet.OLEDB.4.0;Data Source =" + SaveLocation + ";Extended Properties =Excel 8.0";
                        string excelSheetName = "";

                        if (File.Exists(SaveLocation))
                        {
                            Excel.Application exclApp = new Excel.ApplicationClass();
                            Workbook workBook = exclApp.Workbooks.Open(SaveLocation, 0, true, 5, "", "", true, Excel.XlPlatform.xlWindows, "\t", false, false, 0, true, 1, 0);
                            Excel.Sheets sheets = exclApp.Worksheets;

                            foreach (Worksheet sheet in sheets)
                            {
                                excelSheetName = sheet.Name;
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

                            try
                            {
                                string excelCommandString = "SELECT * FROM [" + excelSheetName + "$]";
                                OleDbDataAdapter dataAdapter = new OleDbDataAdapter(excelCommandString, connectionString1);
                                System.Data.DataTable ExcelDt = new System.Data.DataTable();
                                dataAdapter.Fill(ExcelDt);
                             //   ExcelDt = objUploadMemberExcelBAL.ExcelDt(excelCommandString);
                                //Got excel records
                                //dataAdapter.Fill(ExcelDt);

                                int dbcolcount = DBTemplateDt.Rows.Count;
                                int exlcolcount = ExcelDt.Columns.Count;
                                bool istemplateok = true;

                                //Comparing template columns with excel column
                                if (dbcolcount == exlcolcount)
                                {
                                    if (istemplateok)
                                    {
                                        int succescnt = 0; //Total Members created successfully
                                        int partialfalurecnt = 0; //Number of Members created partially
                                        int failurecnt = 0; //Number of Members not created

                                        //Table for storing info. regarding invalid records.
                                        System.Data.DataTable InvalidDt = new System.Data.DataTable();
                                        InvalidDt.Columns.Add("Member");
                                        InvalidDt.Columns.Add("MemberType");
                                        InvalidDt.Columns.Add("Mobile");
                                        InvalidDt.Columns.Add("Zone");
                                        InvalidDt.Columns.Add("ExcelRow");
                                        InvalidDt.Columns.Add("Remarks");
                                        InvalidDt.Columns.Add("MemberID");

                                        System.Data.DataTable InvalidDt1 = InvalidDt.Clone();
                                        System.Data.DataTable membidDt;

                                        //Creating table structure

                                        # region datatable

                                        System.Data.DataTable ValidDt = new System.Data.DataTable();
                                        System.Data.DataTable ValidDt1 = new System.Data.DataTable();
                                        System.Data.DataTable ValidDt11 = new System.Data.DataTable();
                                        System.Data.DataTable ValidDt2 = new System.Data.DataTable();
                                        System.Data.DataTable ValidDt3 = new System.Data.DataTable();
                                        System.Data.DataTable ValidDt4 = new System.Data.DataTable();
                                        System.Data.DataTable ValidDt5 = new System.Data.DataTable();
                                        System.Data.DataTable ValidDtH = new System.Data.DataTable();
                                        System.Data.DataTable ValidDtH1 = new System.Data.DataTable();
                                        System.Data.DataTable ValidDtH2 = new System.Data.DataTable();
                                        System.Data.DataTable ValidDtH3 = new System.Data.DataTable();
                                        System.Data.DataTable ValidDtH4 = new System.Data.DataTable();
                                        System.Data.DataTable ValidDtH5 = new System.Data.DataTable();

                                        ArrayList objArrayList =new ArrayList();

                                          objArrayList=objUploadMemberExcelBAL.CreateDBStructure();

                                          ValidDt = (System.Data.DataTable)objArrayList[0];
                                          ValidDt1 = (System.Data.DataTable)objArrayList[1];
                                          ValidDt11 = (System.Data.DataTable)objArrayList[2];
                                          ValidDt2 = (System.Data.DataTable)objArrayList[3];
                                          ValidDt3 = (System.Data.DataTable)objArrayList[4];
                                          ValidDt4 = (System.Data.DataTable)objArrayList[5];
                                          ValidDt5 = (System.Data.DataTable)objArrayList[6];
                                          ValidDtH = (System.Data.DataTable)objArrayList[7];
                                          ValidDtH1 = (System.Data.DataTable)objArrayList[8];
                                          ValidDtH2 = (System.Data.DataTable)objArrayList[9];
                                          ValidDtH3 = (System.Data.DataTable)objArrayList[10];
                                          ValidDtH4 = (System.Data.DataTable)objArrayList[11];
                                          ValidDtH5 = (System.Data.DataTable)objArrayList[12];

                                        #endregion

                                        //Rows to store info. in the above created tables.
                                        DataRow Validrow;
                                        DataRow Validrow1;
                                        DataRow Validrow11;
                                        DataRow Validrow2;
                                        DataRow Validrow3;
                                        DataRow Validrow4;
                                        DataRow Validrow5;

                                        DataRow ValidrowH;
                                        DataRow ValidrowH1;
                                        DataRow ValidrowH2;
                                        DataRow ValidrowH3;
                                        DataRow ValidrowH4;
                                        DataRow ValidrowH5;

                                        DataRow invalidrow = null;
                                        DataRow invalidrow1 = null;

                                        int colcnt = 0;
                                        int rowcnt = 0;

                                        bool isinvalidrow = false;
                                        bool isinvalidata = false;
                                        bool invalidatahead = false;

                                        string remarks = "";
                                        string remarks1 = "";
                                        string membname = "";
                                        string zone = "";
                                        string mobile = "";
                                        string relation = "";
                                        string relation1 = "";
                                        string sdate = "";
                                        string closedate = "";
                                        string frequency = "";
                                        string polno = "";
                                        string isPrimary = "";
                                        string empcode = "";
                                        int rowCnt = 0;
                                        string msg = "";

                                        CultureInfo culture = new CultureInfo("ru-RU");
                                        string Idquery = "SELECT  ISNULL(CAST(sysdb.ssma_oracle.db_get_next_sequence_value(N'HSPRINT', N'dbo', N'SEQ_HC_REFNO')  AS  nvarchar(max)), '')";
                                        bool ismembid = false;
                                        string NPSN = "";

                                        //Start Policy Bulk Upload SP-----------------------------------------
                                        int arrayBindCount = ExcelDt.Rows.Count;

                                        #region ARRAY DECLERATION
                                        string[] EntityCodeArr = new string[arrayBindCount];
                                        string[] PolicyNoArr = new string[arrayBindCount];
                                        string[] SumAssuredArr = new string[arrayBindCount];
                                        string[] InsuranceCompArr = new string[arrayBindCount];
                                        string[] TPAArr = new string[arrayBindCount];
                                        string[] PremAmountArr = new string[arrayBindCount];
                                        string[] ZoneNameArr = new string[arrayBindCount];
                                        string[] BranchOfficeArr = new string[arrayBindCount];
                                        string[] MemberAddArr = new string[arrayBindCount];
                                        string[] MemberContactArr = new string[arrayBindCount];
                                        string[] PolAgentArr = new string[arrayBindCount];
                                        string[] PolicyNameArr = new string[arrayBindCount];
                                        string[] PolicyStartDateArr = new string[arrayBindCount];
                                        string[] PolicyCloseDateArr = new string[arrayBindCount];
                                        string[] NPSNArr = new string[arrayBindCount];
                                        string[] GradeArr = new string[arrayBindCount];
                                        string[] RelationEmpArr = new string[arrayBindCount];
                                        string[] CorpCodeArr = new string[arrayBindCount];
                                        #endregion
                                        //End Policy Bulk Upload SP-------------------------------------------

                                        foreach (DataRow exlrow in ExcelDt.Rows)
                                        {
                                            #region ITERATING THROUGH EXCEL ROWS

                                            colcnt = 0;
                                            remarks = "";
                                            remarks1 = "";
                                            isinvalidrow = false;
                                            isinvalidata = false;
                                            ismembid = false;
                                            NPSN = "";

                                            foreach (DataRow dbrow in DBTemplateDt.Rows)
                                            {
                                                #region ITERATING THROUGH TEMPLATE ROWS

                                                if (dbrow["MAPPINGFIELD"].ToString().Equals("MEMBERNAME"))
                                                {
                                                    membname = exlrow[colcnt].ToString().Trim();
                                                    if (membname.Length < 3)
                                                    {
                                                        remarks += dbrow["EXCELCOL_HEADER"].ToString() + " is null or Invalid Format.<br/>";
                                                        isinvalidrow = true;
                                                        break;
                                                    }
                                                }

                                                ////if (Convert.ToString(dbrow["MAPPINGFIELD"]).Trim().Equals("EMP_NO"))
                                                ////{
                                                ////    empcode = exlrow[colcnt].ToString().Trim();
                                                ////    if (empcode.Length < 1)
                                                ////    {
                                                ////        isinvalidrow = true;
                                                ////        remarks += dbrow["EXCELCOL_HEADER"].ToString() + " is null or Invalid Format.<br/>";
                                                ////        break;
                                                ////    }
                                                ////}

                                                if (dbrow["MAPPINGFIELD"].ToString().Equals("MEMBTYPE"))
                                                {
                                                    if (membtype.Equals("Corporate"))
                                                    {
                                                        membtype = "Corporate";
                                                    }
                                                    else
                                                    {
                                                        membtype = exlrow[colcnt].ToString().Trim();
                                                    }
                                                }

                                                if (dbrow["MAPPINGFIELD"].ToString().Equals("BRANCHZONE"))
                                                {
                                                    zone = exlrow[colcnt].ToString().Trim();
                                                }

                                                if (dbrow["MAPPINGFIELD"].ToString().Equals("MEMB_MOB"))
                                                {
                                                    mobile = exlrow[colcnt].ToString().Trim();
                                                }

                                                double result;
                                                long result1;
                                                DateTime result3;

                                                if (dbrow["MANDATORY"].ToString().Equals("Y"))
                                                {
                                                    #region IF FIELDS ARE MANDATORY

                                                    if (exlrow[colcnt].ToString().Length < 1)
                                                    {
                                                        isinvalidrow = true;
                                                        remarks += dbrow["EXCELCOL_HEADER"].ToString() + " is null or Invalid Format.<br/>";
                                                    }

                                                    else
                                                    {
                                                        if (dbrow["MAPPINGFIELD"].ToString().Equals("MEMB_MOB"))
                                                        {
                                                            if (!Int64.TryParse(exlrow[colcnt].ToString().Trim(), out result1))
                                                            {
                                                                isinvalidrow = true;
                                                                exlrow[colcnt] = "";
                                                                remarks += "Member Mobile Shoud be in Numbers.<br/>";
                                                            }
                                                        }

                                                        else if (dbrow["MAPPINGFIELD"].ToString().Equals("AGENT_MOB"))
                                                        {
                                                            if (!Int64.TryParse(exlrow[colcnt].ToString().Trim(), out result1))
                                                            {
                                                                isinvalidrow = true;
                                                                exlrow[colcnt] = "";
                                                                remarks += "Agent Mobile Shoud be in Numbers.<br/>";
                                                            }
                                                        }

                                                        else if (dbrow["MAPPINGFIELD"].ToString().Equals("PINCODE"))
                                                        {
                                                            if (!Double.TryParse(exlrow[colcnt].ToString().Trim(), out result))
                                                            {
                                                                isinvalidrow = true;
                                                                exlrow[colcnt] = "";
                                                                remarks += "Pincode Shoud be in Numbers.<br/>";
                                                            }
                                                        }

                                                        else if (dbrow["MAPPINGFIELD"].ToString().Equals("POLICYPREMIUM"))
                                                        {
                                                            if (!Double.TryParse(exlrow[colcnt].ToString().Trim(), out result))
                                                            {
                                                                isinvalidrow = true;
                                                                exlrow[colcnt] = "";
                                                                remarks += "Policy Premium Shoud be in Numbers.<br/>";
                                                            }
                                                        }

                                                        else if (dbrow["MAPPINGFIELD"].ToString().Equals("POLSUM_ASSURED"))
                                                        {
                                                            if (!Double.TryParse(exlrow[colcnt].ToString().Trim(), out result))
                                                            {
                                                                isinvalidrow = true;
                                                                exlrow[colcnt] = "";
                                                                remarks += "Policy Sum Assured Shoud be in Numbers.<br/>";
                                                            }
                                                        }

                                                        else if (dbrow["MAPPINGFIELD"].ToString().Equals("DOB"))
                                                        {
                                                            if (Convert.ToString(exlrow[colcnt]).Trim().Length > 5)
                                                            {
                                                                if (!IsValidDate(exlrow[colcnt].ToString().Trim()))
                                                                {
                                                                    isinvalidrow = true;
                                                                    remarks += "DOB format is not Valid.<br/>";
                                                                }
                                                            }
                                                        }

                                                        else if (dbrow["MAPPINGFIELD"].ToString().Equals("APPDATE"))
                                                        {
                                                            if (Convert.ToString(exlrow[colcnt]).Trim().Length > 5)
                                                            {
                                                                if (!IsValidDate(exlrow[colcnt].ToString().Trim()))
                                                                {
                                                                    isinvalidrow = true;
                                                                    remarks += "Application Date format is not Valid.Format Should be DD/MM/YYYY .<br/>";
                                                                }
                                                            }
                                                        }

                                                        else if (dbrow["MAPPINGFIELD"].ToString().Equals("POLICY_SDATE"))
                                                        {
                                                            if (Convert.ToString(exlrow[colcnt]).Trim().Length > 5)
                                                            {
                                                                if (!IsValidDate(exlrow[colcnt].ToString().Trim()))
                                                                {
                                                                    isinvalidrow = true;
                                                                    remarks += "Policy start Date format is not Valid.Format Should be DD/MM/YYYY .<br/>";
                                                                }
                                                            }
                                                        }

                                                        else if (dbrow["MAPPINGFIELD"].ToString().Equals("POLICY_CLOSEDATE"))
                                                        {
                                                            if (Convert.ToString(exlrow[colcnt]).Trim().Length > 5)
                                                            {
                                                                if (!IsValidDate(exlrow[colcnt].ToString().Trim()))
                                                                {
                                                                    isinvalidrow = true;
                                                                    remarks += "Policy Close Date format is not Valid.Format Should be DD/MM/YYYY .<br/>";
                                                                }
                                                            }
                                                        }

                                                        else if (dbrow["MAPPINGFIELD"].ToString().Equals("FIRST_PREMDATE"))
                                                        {
                                                            if (Convert.ToString(exlrow[colcnt]).Trim().Length > 5)
                                                            {
                                                                if (!IsValidDate(exlrow[colcnt].ToString().Trim()))
                                                                {
                                                                    isinvalidrow = true;
                                                                    remarks += "First Premium Date format is not Valid.Format Should be DD/MM/YYYY .<br/>";
                                                                }
                                                            }
                                                        }

                                                    }
                                                    #endregion
                                                }

                                                else
                                                {
                                                    #region IF FIELDS ARE NOT MANDATORY

                                                    if (dbrow["MAPPINGFIELD"].ToString().Equals("MEMB_MOB"))
                                                    {
                                                        if (exlrow[colcnt].ToString().Trim().Length > 0)
                                                        {
                                                            if (!Int64.TryParse(exlrow[colcnt].ToString().Trim(), out result1))
                                                            {
                                                                isinvalidata = true;
                                                                exlrow[colcnt] = "";
                                                                remarks1 += "Member Mobile Shoud be in Numbers.<br/>";
                                                            }
                                                        }
                                                    }

                                                    else if (dbrow["MAPPINGFIELD"].ToString().Equals("AGENT_MOB"))
                                                    {
                                                        if (exlrow[colcnt].ToString().Trim().Length > 0)
                                                        {
                                                            if (!Int64.TryParse(exlrow[colcnt].ToString().Trim(), out result1))
                                                            {
                                                                exlrow[colcnt] = "";
                                                                isinvalidata = true;
                                                                remarks1 += "Agent Mobile Shoud be in Numbers.<br/>";
                                                            }
                                                        }
                                                    }

                                                    else if (dbrow["MAPPINGFIELD"].ToString().Equals("PINCODE"))
                                                    {
                                                        if (exlrow[colcnt].ToString().Trim().Length > 0)
                                                        {
                                                            if (!Double.TryParse(exlrow[colcnt].ToString().Trim(), out result))
                                                            {
                                                                exlrow[colcnt] = "";
                                                                isinvalidata = true;
                                                                remarks1 += "Pincode Shoud be in Numbers.<br/>";
                                                            }
                                                        }
                                                    }

                                                    else if (dbrow["MAPPINGFIELD"].ToString().Equals("POLICYPREMIUM"))
                                                    {
                                                        if (exlrow[colcnt].ToString().Trim().Length > 0)
                                                        {
                                                            if (!Double.TryParse(exlrow[colcnt].ToString().Trim(), out result))
                                                            {
                                                                exlrow[colcnt] = "";
                                                                isinvalidata = true;
                                                                remarks1 += "Policy Premium Shoud be in Numbers.<br/>";
                                                            }
                                                        }
                                                    }

                                                    else if (dbrow["MAPPINGFIELD"].ToString().Equals("POLSUM_ASSURED"))
                                                    {
                                                        if (exlrow[colcnt].ToString().Trim().Length > 0)
                                                        {
                                                            if (!Double.TryParse(exlrow[colcnt].ToString().Trim(), out result))
                                                            {
                                                                exlrow[colcnt] = "";
                                                                isinvalidata = true;
                                                                remarks1 += "Policy Sum Assured Shoud be in Numbers.<br/>";
                                                            }
                                                        }
                                                    }

                                                    else if (dbrow["MAPPINGFIELD"].ToString().Equals("DOB"))
                                                    {
                                                        if (Convert.ToString(exlrow[colcnt]).Trim().Length > 5)
                                                        {
                                                            if (!IsValidDate(exlrow[colcnt].ToString().Trim()))
                                                            {
                                                                isinvalidata = true;
                                                                remarks += "DOB format is not Valid.Format Should be DD/MM/YYYY .<br/>";
                                                            }
                                                        }
                                                    }

                                                    else if (dbrow["MAPPINGFIELD"].ToString().Equals("APPDATE"))
                                                    {
                                                        if (Convert.ToString(exlrow[colcnt]).Trim().Length > 5)
                                                        {
                                                            if (!IsValidDate(exlrow[colcnt].ToString().Trim()))
                                                            {
                                                                isinvalidata = true;
                                                                remarks += "Application format is not Valid.Format Should be DD/MM/YYYY .<br/>";
                                                            }
                                                        }
                                                    }

                                                    else if (dbrow["MAPPINGFIELD"].ToString().Equals("POLICY_SDATE"))
                                                    {
                                                        if (Convert.ToString(exlrow[colcnt]).Trim().Length > 5)
                                                        {
                                                            if (!IsValidDate(exlrow[colcnt].ToString().Trim()))
                                                            {
                                                                isinvalidata = true;
                                                                remarks += "Policy start Date format is not Valid.Format Should be DD/MM/YYYY .<br/>";
                                                            }
                                                        }
                                                    }

                                                    else if (dbrow["MAPPINGFIELD"].ToString().Equals("POLICY_CLOSEDATE"))
                                                    {
                                                        if (Convert.ToString(exlrow[colcnt]).Trim().Length > 5)
                                                        {
                                                            if (!IsValidDate(exlrow[colcnt].ToString().Trim()))
                                                            {
                                                                isinvalidata = false;
                                                                remarks += "Policy Close Date format is not Valid.Format Should be DD/MM/YYYY .<br/>";
                                                            }
                                                        }
                                                    }

                                                    else if (dbrow["MAPPINGFIELD"].ToString().Equals("FIRST_PREMDATE"))
                                                    {
                                                        if (Convert.ToString(exlrow[colcnt]).Trim().Length > 5)
                                                        {
                                                            if (!IsValidDate(exlrow[colcnt].ToString().Trim()))
                                                            {
                                                                isinvalidata = true;
                                                                remarks += "First Premium Date format is not Valid.Format Should be DD/MM/YYYY .<br/>";
                                                            }
                                                        }
                                                    }
                                                    #endregion
                                                }

                                                colcnt++;
                                                #endregion
                                            }

                                            //Lblmsg.Text = msg; return;

                                            //If the row is invalid, store invalid row info.
                                            if (isinvalidrow)
                                            {
                                                #region NOT CREATING MEMBERS FOR INVALID ROWS
                                                failurecnt++;
                                                invalidrow = InvalidDt.NewRow();
                                                invalidrow["Member"] = membname;
                                                invalidrow["MemberType"] = membtype;
                                                invalidrow["Mobile"] = mobile;
                                                invalidrow["Zone"] = zone;
                                                invalidrow["ExcelRow"] = rowcnt + 2;
                                                invalidrow["Remarks"] = remarks;
                                                invalidrow["MemberID"] = "";
                                                InvalidDt.Rows.Add(invalidrow);
                                                #endregion
                                            }
                                            else if (isinvalidata)
                                            {
                                                #region PARTIALLY CREATING MEMBERS HAVING FEW INVALID DATA

                                                ismembid = true;
                                                partialfalurecnt++;

                                                if (!invalidatahead)
                                                {
                                                    invalidatahead = true;
                                                    invalidrow1 = InvalidDt1.NewRow();
                                                    invalidrow1["Remarks"] = "<span style ='color:Blue'>Following Member Creation is falied Partialy...Please Update the Member Details !!<span/>";
                                                    InvalidDt1.Rows.Add(invalidrow1);
                                                }

                                                invalidrow1 = InvalidDt1.NewRow();
                                                invalidrow1["Member"] = membname;
                                                invalidrow1["MemberType"] = membtype;
                                                invalidrow1["Mobile"] = mobile;
                                                invalidrow1["Zone"] = zone;
                                                invalidrow1["ExcelRow"] = rowcnt + 2;
                                                invalidrow1["Remarks"] = remarks1;

                                                //Getting next Member ID
                                                //adpt = new OracleDataAdapter(Idquery, conn);
                                                membidDt = new System.Data.DataTable();
                                              



                                                //Commented bcz Template is not fixed
                                                //relation = Convert.ToString(ExcelDt.Rows[rowcnt].ItemArray.GetValue(10)).ToLower();
                                                //if (relation.Equals("self") || relation.Equals("employee"))
                                                //{
                                                //    isPrimary = "Y";
                                                //}
                                                //else
                                                //{
                                                //    isPrimary = "N";
                                                //}

                                                if (membidDt.Rows.Count > 0)
                                                {
                                                    invalidrow1["MemberID"] = membidDt.Rows[0].ItemArray.GetValue(0).ToString();
                                                    InvalidDt1.Rows.Add(invalidrow1);

                                                    #region INSERTING ROW FOR THE TABLES "PAYER_MEMBDEMOGRAPHIC" AND "PAYER_MEMBDEMOGRAPHIC_HIST"
                                                    Validrow = ValidDt.NewRow();
                                                    ValidrowH = ValidDtH.NewRow();

                                                    for (int i = 0; i < DBTemplateDt.Rows.Count; i++)
                                                    {
                                                        for (int j = 0; j < ValidDt.Columns.Count; j++)
                                                        {
                                                            if (DBTemplateDt.Rows[i].ItemArray.GetValue(2).ToString().Equals(ValidDt.Columns[j].ColumnName))
                                                            {
                                                                if (Convert.ToString(exlrow[i]).Length > 0)
                                                                {
                                                                    if (DBTemplateDt.Rows[i].ItemArray.GetValue(2).ToString().Equals("RELATION_EMP"))
                                                                    {
                                                                        Validrow[j] = RelationMapping(exlrow[i].ToString());
                                                                        ValidrowH[ValidDt.Columns[j].ColumnName] = RelationMapping(exlrow[i].ToString());
                                                                    }
                                                                    else if (IsValidDate(exlrow[i].ToString()))
                                                                    {
                                                                        Validrow[j] = this.ConvertToUSFormat(exlrow[i].ToString());
                                                                        ValidrowH[ValidDt.Columns[j].ColumnName] = this.ConvertToUSFormat(exlrow[i].ToString());
                                                                    }
                                                                    else
                                                                    {
                                                                        Validrow[j] = exlrow[i];
                                                                        ValidrowH[ValidDt.Columns[j].ColumnName] = exlrow[i];
                                                                    }
                                                                }
                                                                break;
                                                            }
                                                        }
                                                    }
                                                    if (Convert.ToString(Validrow["GENDER"]).Equals("F"))
                                                    {
                                                        ValidrowH["GENDER"] = "Female";
                                                        Validrow["GENDER"] = "Female";
                                                    }
                                                    else if (Convert.ToString(Validrow["GENDER"]).Equals("M"))
                                                    {
                                                        ValidrowH["GENDER"] = "Male";
                                                        Validrow["GENDER"] = "Male";
                                                    }

                                                    if (Convert.ToString(Validrow["AGE"]).Length > 0)
                                                    {
                                                        ValidrowH["AGE"] = Convert.ToString(Validrow["AGE"]) + " Years";
                                                        Validrow["AGE"] = Convert.ToString(Validrow["AGE"]) + " Years";
                                                    }
                                                    Validrow["MEMBERID"] = membidDt.Rows[0].ItemArray.GetValue(0).ToString().Trim();
                                                    Validrow["ENTITYCODE"] = Convert.ToString(Session["entitycode"]);
                                                    Validrow["CREATEDATE"] = DateTime.Now;
                                                    Validrow["CREATEBY"] = Convert.ToString(Session["userid"]);
                                                    Validrow["STATUS"] = "Active";
                                                    Validrow["ISPRIMARY"] = isPrimary;

                                                    //Commented bcz Template is not fixed
                                                    ////Validrow["BRANCHCODE"] = Convert.ToString(ExcelDt.Rows[rowcnt].ItemArray.GetValue(12));
                                                    ////Validrow["BRANCHZONE"] = Convert.ToString(ExcelDt.Rows[rowcnt].ItemArray.GetValue(13));
                                                    ////Validrow["BRANCHNAME"] = Convert.ToString(ExcelDt.Rows[rowcnt].ItemArray.GetValue(14));
                                                    ////Validrow["RELATION_EMP"] = Convert.ToString(ExcelDt.Rows[rowcnt].ItemArray.GetValue(10));
                                                    ////Validrow["RELATIONID_EMP"] = Convert.ToString(ExcelDt.Rows[rowcnt].ItemArray.GetValue(15));

                                                    Validrow["AGENTCODE"] = "DIRECT";
                                                    Validrow["AGENTNAME"] = "DIRECT";

                                                    ValidDt.Rows.Add(Validrow);

                                                    ValidrowH["MEMBERID"] = membidDt.Rows[0].ItemArray.GetValue(0).ToString().Trim();
                                                    ValidrowH["ENTITYCODE"] = Convert.ToString(Session["entitycode"]);
                                                    ValidrowH["CREATEDATE"] = DateTime.Now;
                                                    ValidrowH["CREATEBY"] = Convert.ToString(Session["userid"]);
                                                    ValidrowH["STATUS"] = "Active";

                                                    //Commented bcz Template is not fixed
                                                    ////ValidrowH["BRANCHCODE"] = Convert.ToString(ExcelDt.Rows[rowcnt].ItemArray.GetValue(12));
                                                    ////ValidrowH["BRANCHZONE"] = Convert.ToString(ExcelDt.Rows[rowcnt].ItemArray.GetValue(13));
                                                    ////ValidrowH["BRANCHNAME"] = Convert.ToString(ExcelDt.Rows[rowcnt].ItemArray.GetValue(14));

                                                    ValidrowH["AGENTCODE"] = "DIRECT";
                                                    ValidrowH["AGENTNAME"] = "DIRECT";

                                                    //Commented bcz Template is not fixed
                                                    ////ValidrowH["RELATION_EMP"] = Convert.ToString(ExcelDt.Rows[rowcnt].ItemArray.GetValue(10));
                                                    ////ValidrowH["RELATIONID_EMP"] = Convert.ToString(ExcelDt.Rows[rowcnt].ItemArray.GetValue(15));

                                                    ValidrowH["hid"] = 1;
                                                    ValidDtH.Rows.Add(ValidrowH);
                                                    #endregion

                                                    #region INSERTING ROW FOR THE TABLES "PAYER_MEMBPOLICY" AND "PAYER_MEMBPOLICY_HIST" AND "PAYER_MEMEBRPOLICY_INFO"
                                                    Validrow1 = ValidDt1.NewRow();
                                                    ValidrowH1 = ValidDtH1.NewRow();

                                                    for (int i = 0; i < DBTemplateDt.Rows.Count; i++)
                                                    {
                                                        for (int j = 0; j < ValidDt1.Columns.Count; j++)
                                                        {
                                                            if (DBTemplateDt.Rows[i].ItemArray.GetValue(2).ToString().Equals("NPS_NO"))
                                                            {
                                                                NPSN = exlrow[i].ToString();
                                                                break;
                                                            }
                                                            else if (DBTemplateDt.Rows[i].ItemArray.GetValue(2).ToString().Equals("EMP_NO"))
                                                            {
                                                                empcode = exlrow[i].ToString();
                                                                break;
                                                            }
                                                            else if (DBTemplateDt.Rows[i].ItemArray.GetValue(2).ToString().Equals(ValidDt1.Columns[j].ColumnName))
                                                            {
                                                                if (IsValidDate(exlrow[i].ToString()))
                                                                {
                                                                    Validrow1[ValidDt1.Columns[j].ColumnName] = ConvertToUSFormat(exlrow[i].ToString());
                                                                    ValidrowH1[ValidDt1.Columns[j].ColumnName] = ConvertToUSFormat(exlrow[i].ToString());
                                                                }
                                                                else
                                                                {
                                                                    Validrow1[ValidDt1.Columns[j].ColumnName] = exlrow[i];
                                                                    ValidrowH1[ValidDt1.Columns[j].ColumnName] = exlrow[i];
                                                                }
                                                                break;
                                                            }
                                                        }
                                                    }

                                                    Validrow1["EMP_NO"] = empcode;
                                                    ValidrowH1["EMP_NO"] = empcode;

                                                    polno = Convert.ToString(Validrow1["POLICYNO"]);

                                                    if (membtype.Equals("Corporate"))
                                                    {
                                                        if (DdlEmpNPS.SelectedValue == "EmpID")
                                                        {
                                                            polno = polno + "-" + empcode;
                                                        }
                                                        else if (DdlEmpNPS.SelectedValue == "NPSN")
                                                        {
                                                            polno = polno + "-" + NPSN;
                                                        }
                                                        else if (DdlEmpNPS.SelectedValue == "Both")
                                                        {
                                                            polno = polno + "-" + empcode + "-" + NPSN;
                                                        }
                                                        else if (DdlEmpNPS.SelectedValue == "NPSN Alone")
                                                        {
                                                            polno = NPSN;
                                                        }

                                                        Validrow1["POLICYNO"] = polno;
                                                        ValidrowH1["POLICYNO"] = polno;
                                                        //ViewState["POLNO"] = polno;

                                                        Validrow1["MEMBTYPE"] = "Corporate";
                                                        ValidrowH1["MEMBTYPE"] = "Corporate";
                                                        //Validrow1["CORPORATE"] = corpid;
                                                      // ValidrowH1["CORPORATE"] = corpid;
                                                    }
                                                    else
                                                    {
                                                        Validrow1["MEMBTYPE"] = "Retail";
                                                        ValidrowH1["MEMBTYPE"] = "Retail";
                                                    }

                                                    //Policy Type
                                                    if (policyTypeID != "")
                                                    {
                                                        Validrow1["POLICYTYPE"] = policyTypeID;
                                                        ValidrowH1["POLICYTYPE"] = policyTypeID;
                                                    }

                                                    //Insurance Company
                                                    insuranceCompanyID = DdlInsTPA.SelectedValue.Trim();
                                                    Validrow1["INSCOMPCODE"] = insuranceCompanyID; // Insurance DropDown Value
                                                    ValidrowH1["INSCOMPCODE"] = insuranceCompanyID;
                                                    insuranceCompanyName = DdlInsTPA.SelectedItem.Text.Trim(); // Insurance DropDown Name
                                                    Validrow1["INSCOMPNAME"] = insuranceCompanyName;
                                                    ValidrowH1["INSCOMPNAME"] = insuranceCompanyName;

                                                    //Commented bcz Template is not fixed
                                                    //Validrow1["POLICYTYPE"] = Convert.ToString(ExcelDt.Rows[rowcnt].ItemArray.GetValue(11));
                                                   // Validrow1["CORPORATE"] = DdlCorporate.SelectedValue.Trim();
                                                    Validrow1["MEMBERID"] = membidDt.Rows[0].ItemArray.GetValue(0).ToString().Trim();
                                                    ValidDt1.Rows.Add(Validrow1);

                                                    ValidrowH1["MEMBTYPE"] = "Corporate";
                                                    //Commented bcz Template is not fixed
                                                    //ValidrowH1["POLICYTYPE"] = Convert.ToString(ExcelDt.Rows[rowcnt].ItemArray.GetValue(11));
                                                   // ValidrowH1["CORPORATE"] = DdlCorporate.SelectedValue.Trim();
                                                    ValidrowH1["MEMBERID"] = membidDt.Rows[0].ItemArray.GetValue(0).ToString().Trim();
                                                    ValidrowH1["hid"] = 1;

                                                    ValidDtH1.Rows.Add(ValidrowH1);

                                                    // Table PAYER_MEMEBRPOLICY_INFO
                                                    #region OLD_CODE
                                                    //Validrow11 = ValidDt11.NewRow();

                                                    //for (int i = 0; i < DBTemplateDt.Rows.Count; i++)
                                                    //{
                                                    //    for (int j = 0; j < ValidDt11.Columns.Count; j++)
                                                    //    {
                                                    //        if (DBTemplateDt.Rows[i].ItemArray.GetValue(2).ToString().Equals(ValidDt11.Columns[j].ColumnName))
                                                    //        {
                                                    //            if (Convert.ToString(exlrow[i]).Length > 0)
                                                    //            {
                                                    //                if (IsValidDate(exlrow[i].ToString()))
                                                    //                {
                                                    //                    Validrow11[ValidDt11.Columns[j].ColumnName] = ConvertToUSFormat(exlrow[i].ToString());
                                                    //                }
                                                    //                else
                                                    //                {
                                                    //                    Validrow11[ValidDt11.Columns[j].ColumnName] = exlrow[i];
                                                    //                }
                                                    //            }
                                                    //            break;
                                                    //        }

                                                    //        //This is required because name are different in policy tables.
                                                    //        if (DBTemplateDt.Rows[i].ItemArray.GetValue(2).ToString().Equals("POLICYPREMIUM"))
                                                    //        {
                                                    //            Validrow11["PREMIUM_AMT"] = exlrow[i];
                                                    //        }
                                                    //        else if (DBTemplateDt.Rows[i].ItemArray.GetValue(2).ToString().Equals("POLSUM_ASSURED"))
                                                    //        {
                                                    //            Validrow11["SUMASSURED"] = exlrow[i];
                                                    //        }
                                                    //        else if (DBTemplateDt.Rows[i].ItemArray.GetValue(2).ToString().Equals("BRANCHZONE"))
                                                    //        {
                                                    //            Validrow11["ZONENAME"] = exlrow[i];
                                                    //        }
                                                    //        else if (DBTemplateDt.Rows[i].ItemArray.GetValue(2).ToString().Equals("BRANCHNAME"))
                                                    //        {
                                                    //            Validrow11["BRANCHOFFICE"] = exlrow[i];
                                                    //        }
                                                    //        else if (DBTemplateDt.Rows[i].ItemArray.GetValue(2).ToString().Equals("ADDRESS"))
                                                    //        {
                                                    //            Validrow11["MEMBADDRESS"] = exlrow[i];
                                                    //        }
                                                    //        else if (DBTemplateDt.Rows[i].ItemArray.GetValue(2).ToString().Equals("MEMB_MOB"))
                                                    //        {
                                                    //            Validrow11["MEMBCONTACT"] = exlrow[i];
                                                    //        }
                                                    //        else if (DBTemplateDt.Rows[i].ItemArray.GetValue(2).ToString().Equals("AGENTNAME"))
                                                    //        {
                                                    //            Validrow11["POLAGENT"] = exlrow[i];
                                                    //        }
                                                    //        else if (DBTemplateDt.Rows[i].ItemArray.GetValue(2).ToString().Equals("POLICYTYPE"))
                                                    //        {
                                                    //            Validrow11["POLICYPRODUCT"] = exlrow[i];
                                                    //        }
                                                    //    }
                                                    //}

                                                    //ValidDt11.Rows.Add(Validrow11);

                                                    //Validrow11["GRADE"] = Convert.ToString(exlrow["GRADE"]).ToUpper();
                                                    //Validrow11["ENTITYCODE"] = Convert.ToString(Session["entitycode"]);
                                                    //Validrow11["UPDATETIME"] = new DateTime();
                                                    //Validrow11["TPA"] = Convert.ToString(Session["entitycode"]);

                                                    //polno = Convert.ToString(Validrow11["POLICYNO"]);

                                                    //if (membtype.Equals("Corporate"))
                                                    //{
                                                    //    if (DdlEmpNPS.SelectedValue == "EmpID")
                                                    //    {
                                                    //        polno = polno + "-" + Convert.ToString(exlrow["EMPLOYEECODE"]);
                                                    //    }
                                                    //    else if (DdlEmpNPS.SelectedValue == "NPSN")
                                                    //    {
                                                    //        polno = polno + "-" + Convert.ToString(Validrow11["NPS_NO"]);
                                                    //    }
                                                    //    else if (DdlEmpNPS.SelectedValue == "Both")
                                                    //    {
                                                    //        polno = polno + "-" + Convert.ToString(exlrow["EMPLOYEECODE"]) + "-" + Convert.ToString(Validrow11["NPS_NO"]);
                                                    //    }
                                                    //    else if (DdlEmpNPS.SelectedValue == "NPSN Alone")
                                                    //    {
                                                    //        polno = Convert.ToString(Validrow11["NPS_NO"]);
                                                    //    }

                                                    //    Validrow11["POLICYNO"] = polno;
                                                    //}

                                                    ////Policy Type
                                                    //if (policyTypeID != "")
                                                    //{
                                                    //    Validrow11["POLICYPRODUCT"] = policyTypeID;
                                                    //}

                                                    ////Insurance Company
                                                    //insuranceCompanyID = DdlInsTPA.SelectedValue.Trim();
                                                    //Validrow11["INSURANCE"] = insuranceCompanyID;
                                                    #endregion
                                                    //End Table PAYER_MEMEBRPOLICY_INFO
                                                    #endregion

                                                    #region INSERTING ROW FOR THE TABLES "PAYER_MEMBPREMIUM" AND "PAYER_MEMBPREMIUM_HIST"
                                                    Validrow2 = ValidDt2.NewRow();
                                                    ValidrowH2 = ValidDtH2.NewRow();

                                                    for (int i = 0; i < DBTemplateDt.Rows.Count; i++)
                                                    {
                                                        if (DBTemplateDt.Rows[i].ItemArray.GetValue(2).ToString().Equals("POLICYPREMIUM"))
                                                        {
                                                            if (Convert.ToString(exlrow[i]).Length > 1)
                                                            {
                                                                Validrow2["PREM_AMT"] = exlrow[i];
                                                                ValidrowH2["PREM_AMT"] = exlrow[i];
                                                            }
                                                        }
                                                        else if (DBTemplateDt.Rows[i].ItemArray.GetValue(2).ToString().Equals("FIRST_PREMDATE"))
                                                        {
                                                            if (Convert.ToString(exlrow[i]).Length > 5)
                                                            {
                                                                Validrow2["PREM_DATE"] = Convert.ToDateTime(exlrow[i], culture).ToString("dd/MM/yyyy");
                                                                ValidrowH2["PREM_DATE"] = Convert.ToDateTime(exlrow[i], culture).ToString("dd/MM/yyyy");
                                                            }
                                                        }
                                                        else if (DBTemplateDt.Rows[i].ItemArray.GetValue(2).ToString().Equals("POLICY_SDATE"))
                                                        {
                                                            if (Convert.ToString(exlrow[i]).Length > 5)
                                                            {
                                                                sdate = Convert.ToDateTime(exlrow[i], culture).ToString("dd/MM/yyyy");
                                                            }
                                                        }
                                                        else if (DBTemplateDt.Rows[i].ItemArray.GetValue(2).ToString().Equals("POLICY_CLOSEDATE"))
                                                        {
                                                            if (Convert.ToString(exlrow[i]).Length > 5)
                                                            {
                                                                closedate = Convert.ToDateTime(exlrow[i], culture).ToString("dd/MM/yyyy");
                                                            }
                                                        }
                                                        else if (DBTemplateDt.Rows[i].ItemArray.GetValue(2).ToString().Equals("PREM_FREQUENCY"))
                                                        {
                                                            if (Convert.ToString(exlrow[i]).Length > 2)
                                                            {
                                                                frequency = exlrow[i].ToString().ToLower();
                                                            }
                                                        }
                                                    }

                                                    Validrow2["PREM_DUEDATE"] = GetPremiumDueDates(sdate, closedate, frequency);
                                                    Validrow2["MEMBERID"] = membidDt.Rows[0].ItemArray.GetValue(0).ToString().Trim();
                                                    ValidDt2.Rows.Add(Validrow2);

                                                    ValidrowH2["PREM_DUEDATE"] = GetPremiumDueDates(sdate, closedate, frequency);
                                                    ValidrowH2["MEMBERID"] = membidDt.Rows[0].ItemArray.GetValue(0).ToString().Trim();
                                                    ValidrowH2["hid"] = 1;
                                                    ValidDtH2.Rows.Add(ValidrowH2);
                                                    #endregion

                                                    #region INSERTING ROW FOR THE TABLES "PAYER_MEMBMEDICAL" AND "PAYER_MEMBMEDICAL_HIST"
                                                    Validrow3 = ValidDt3.NewRow();
                                                    Validrow3["MEMBERID"] = membidDt.Rows[0].ItemArray.GetValue(0).ToString().Trim();
                                                    ValidDt3.Rows.Add(Validrow3);
                                                    ValidrowH3 = ValidDtH3.NewRow();
                                                    ValidrowH3["MEMBERID"] = membidDt.Rows[0].ItemArray.GetValue(0).ToString().Trim();
                                                    ValidrowH3["hid"] = 1;
                                                    ValidDtH3.Rows.Add(ValidrowH3);
                                                    #endregion

                                                    #region INSERTING ROW FOR THE TABLES "PAYER_MEMBNOMINEE" AND "PAYER_MEMBNOMINEE_HIST"
                                                    Validrow4 = ValidDt4.NewRow();
                                                    Validrow4["MEMBERID"] = membidDt.Rows[0].ItemArray.GetValue(0).ToString().Trim();
                                                    ValidDt4.Rows.Add(Validrow4);
                                                    ValidrowH4 = ValidDtH4.NewRow();
                                                    ValidrowH4["MEMBERID"] = membidDt.Rows[0].ItemArray.GetValue(0).ToString().Trim();
                                                    ValidrowH4["hid"] = 1;
                                                    ValidDtH4.Rows.Add(ValidrowH4);
                                                    #endregion

                                                    #region INSERTING ROW FOR THE TABLES "PAYER_MEMBDEPENDANT" AND "PAYER_MEMBDEPENDANT_HIST"
                                                    Validrow5 = ValidDt5.NewRow();
                                                    Validrow5["MEMBERID"] = membidDt.Rows[0].ItemArray.GetValue(0).ToString().Trim();
                                                    ValidDt5.Rows.Add(Validrow5);
                                                    ValidrowH5 = ValidDtH5.NewRow();
                                                    ValidrowH5["MEMBERID"] = membidDt.Rows[0].ItemArray.GetValue(0).ToString().Trim();
                                                    ValidrowH5["hid"] = 1;
                                                    ValidDtH5.Rows.Add(ValidrowH5);
                                                    #endregion
                                                }
                                                #endregion
                                            }
                                            else
                                            {
                                                #region MEMBERS CREATING SUCCESSFULLY WITHOUT ANY INVALID DATA OR ROW

                                                succescnt++;
                                                //Getting next Member ID
                                                // adpt = new OracleDataAdapter(Idquery, conn);
                                                membidDt = new System.Data.DataTable();
                                                membidDt = objUploadMemberExcelBAL.GetMemberid(Idquery);

                                                if (membidDt.Rows.Count > 0)
                                                {
                                                    #region INSERTING ROW FOR THE TABLES "PAYER_MEMBDEMOGRAPHIC" AND "PAYER_MEMBDEMOGRAPHIC_HIST"
                                                    Validrow = ValidDt.NewRow();
                                                    ValidrowH = ValidDtH.NewRow();

                                                    for (int i = 0; i < DBTemplateDt.Rows.Count; i++)
                                                    {
                                                        for (int j = 0; j < ValidDt.Columns.Count; j++)
                                                        {
                                                            if (DBTemplateDt.Rows[i].ItemArray.GetValue(2).ToString().Equals(ValidDt.Columns[j].ColumnName))
                                                            {
                                                                if (Convert.ToString(exlrow[i]).Length > 0)
                                                                {
                                                                    if (DBTemplateDt.Rows[i].ItemArray.GetValue(2).ToString().Equals("RELATION_EMP"))
                                                                    {
                                                                        Validrow[j] = RelationMapping(exlrow[i].ToString());
                                                                        ValidrowH[ValidDt.Columns[j].ColumnName] = RelationMapping(exlrow[i].ToString());
                                                                    }
                                                                    else if (IsValidDate(exlrow[i].ToString()))
                                                                    {
                                                                        Validrow[j] = this.ConvertToUSFormat(exlrow[i].ToString());
                                                                        ValidrowH[ValidDt.Columns[j].ColumnName] = this.ConvertToUSFormat(exlrow[i].ToString());
                                                                    }
                                                                    else
                                                                    {
                                                                        Validrow[j] = exlrow[i];
                                                                        ValidrowH[ValidDt.Columns[j].ColumnName] = exlrow[i];
                                                                    }
                                                                }
                                                                break;
                                                            }
                                                        }
                                                    }

                                                    Validrow["MEMBERID"] = membidDt.Rows[0].ItemArray.GetValue(0).ToString().Trim();
                                                    Validrow["ENTITYCODE"] = Convert.ToString(Session["entitycode"]);
                                                    Validrow["CREATEDATE"] = DateTime.Now;
                                                    Validrow["CREATEBY"] = Convert.ToString(Session["userid"]);
                                                    Validrow["STATUS"] = "Active";
                                                    ValidDt.Rows.Add(Validrow);

                                                    ValidrowH["MEMBERID"] = membidDt.Rows[0].ItemArray.GetValue(0).ToString().Trim();
                                                    ValidrowH["ENTITYCODE"] = Convert.ToString(Session["entitycode"]);
                                                    ValidrowH["CREATEDATE"] = DateTime.Now;
                                                    ValidrowH["CREATEBY"] = Convert.ToString(Session["userid"]);
                                                    ValidrowH["STATUS"] = "Active";
                                                    ValidrowH["hid"] = 1;

                                                    ValidDtH.Rows.Add(ValidrowH);
                                                    #endregion

                                                    #region INSERTING ROW FOR THE TABLES "PAYER_MEMBPOLICY", "PAYER_MEMBPOLICY_HIST" AND "PAYER_MEMEBRPOLICY_INFO"
                                                    Validrow1 = ValidDt1.NewRow();
                                                    ValidrowH1 = ValidDtH1.NewRow();

                                                    for (int i = 0; i < DBTemplateDt.Rows.Count; i++)
                                                    {
                                                        for (int j = 0; j < ValidDt1.Columns.Count; j++)
                                                        {
                                                            if (DBTemplateDt.Rows[i].ItemArray.GetValue(2).ToString().Equals("NPS_NO"))
                                                            {
                                                                NPSN = exlrow[i].ToString();
                                                                break;
                                                            }
                                                            else if (DBTemplateDt.Rows[i].ItemArray.GetValue(2).ToString().Equals("EMP_NO"))
                                                            {
                                                                empcode = exlrow[i].ToString();
                                                                break;
                                                            }
                                                            else if (DBTemplateDt.Rows[i].ItemArray.GetValue(2).ToString().Equals(ValidDt1.Columns[j].ColumnName))
                                                            {
                                                                if (Convert.ToString(exlrow[i]).Length > 0)
                                                                {
                                                                    if (IsValidDate(exlrow[i].ToString()))
                                                                    {
                                                                        Validrow1[ValidDt1.Columns[j].ColumnName] = ConvertToUSFormat(exlrow[i].ToString());
                                                                        ValidrowH1[ValidDt1.Columns[j].ColumnName] = ConvertToUSFormat(exlrow[i].ToString());
                                                                    }
                                                                    else
                                                                    {
                                                                        Validrow1[ValidDt1.Columns[j].ColumnName] = exlrow[i];
                                                                        ValidrowH1[ValidDt1.Columns[j].ColumnName] = exlrow[i];
                                                                    }
                                                                }
                                                                break;
                                                            }
                                                        }
                                                    }

                                                    Validrow1["MEMBERID"] = membidDt.Rows[0].ItemArray.GetValue(0).ToString().Trim();
                                                    ValidDt1.Rows.Add(Validrow1);
                                                    ValidrowH1["MEMBERID"] = membidDt.Rows[0].ItemArray.GetValue(0).ToString().Trim();
                                                    ValidrowH1["hid"] = 1;

                                                    Validrow1["EMP_NO"] = empcode;
                                                    ValidrowH1["EMP_NO"] = empcode;

                                                    polno = Convert.ToString(Validrow1["POLICYNO"]);

                                                    if (membtype.Equals("Corporate"))
                                                    {
                                                        if (DdlEmpNPS.SelectedValue == "EmpID")
                                                        {
                                                            polno = polno + "-" + empcode;
                                                        }
                                                        else if (DdlEmpNPS.SelectedValue == "NPSN")
                                                        {
                                                            polno = polno + "-" + NPSN;
                                                        }
                                                        else if (DdlEmpNPS.SelectedValue == "Both")
                                                        {
                                                            polno = polno + "-" + empcode + "-" + NPSN;
                                                        }
                                                        else if (DdlEmpNPS.SelectedValue == "NPSN Alone")
                                                        {
                                                            polno = NPSN;
                                                        }

                                                        Validrow1["POLICYNO"] = polno;
                                                        ValidrowH1["POLICYNO"] = polno;
                                                        Validrow1["MEMBTYPE"] = "Corporate";
                                                        ValidrowH1["MEMBTYPE"] = "Corporate";
                                                        //Validrow1["CORPORATE"] = corpid;
                                                      //  ValidrowH1["CORPORATE"] = corpid;
                                                    }
                                                    else
                                                    {
                                                        Validrow1["POLICYNO"] = polno;
                                                        ValidrowH1["POLICYNO"] = polno;
                                                        Validrow1["MEMBTYPE"] = "Retail";
                                                        ValidrowH1["MEMBTYPE"] = "Retail";
                                                    }

                                                    //Policy Type
                                                    if (policyTypeID != "")
                                                    {
                                                        Validrow1["POLICYTYPE"] = policyTypeID;
                                                        ValidrowH1["POLICYTYPE"] = policyTypeID;
                                                    }

                                                    //Insurance Company
                                                    insuranceCompanyID = DdlInsTPA.SelectedValue.Trim();
                                                    Validrow1["INSCOMPCODE"] = insuranceCompanyID; // Insurance DropDown Value
                                                    ValidrowH1["INSCOMPCODE"] = insuranceCompanyID;
                                                    insuranceCompanyName = DdlInsTPA.SelectedItem.Text.Trim(); // Insurance DropDown Name
                                                    Validrow1["INSCOMPNAME"] = insuranceCompanyName;
                                                    ValidrowH1["INSCOMPNAME"] = insuranceCompanyName;

                                                    ValidDtH1.Rows.Add(ValidrowH1);

                                                    // Table PAYER_MEMEBRPOLICY_INFO
                                                    #region OLD_LOGIC
                                                    //Validrow11 = ValidDt11.NewRow();

                                                    //for (int i = 0; i < DBTemplateDt.Rows.Count; i++)
                                                    //{
                                                    //    for (int j = 0; j < ValidDt11.Columns.Count; j++)
                                                    //    {
                                                    //        if (DBTemplateDt.Rows[i].ItemArray.GetValue(2).ToString().Equals(ValidDt11.Columns[j].ColumnName))
                                                    //        {
                                                    //            if (Convert.ToString(exlrow[i]).Length > 0)
                                                    //            {
                                                    //                if (IsValidDate(exlrow[i].ToString()))
                                                    //                {
                                                    //                    Validrow11[ValidDt11.Columns[j].ColumnName] = ConvertToUSFormat(exlrow[i].ToString());
                                                    //                }
                                                    //                else
                                                    //                {
                                                    //                    Validrow11[ValidDt11.Columns[j].ColumnName] = exlrow[i];
                                                    //                }
                                                    //            }
                                                    //            break;
                                                    //        }

                                                    //        //This is required because name are different in policy tables.
                                                    //        if (DBTemplateDt.Rows[i].ItemArray.GetValue(2).ToString().Equals("POLICYPREMIUM"))
                                                    //        {
                                                    //            Validrow11["PREMIUM_AMT"] = exlrow[i];
                                                    //        }
                                                    //        else if (DBTemplateDt.Rows[i].ItemArray.GetValue(2).ToString().Equals("POLSUM_ASSURED"))
                                                    //        {
                                                    //            Validrow11["SUMASSURED"] = exlrow[i];
                                                    //        }
                                                    //        else if (DBTemplateDt.Rows[i].ItemArray.GetValue(2).ToString().Equals("BRANCHZONE"))
                                                    //        {
                                                    //            Validrow11["ZONENAME"] = exlrow[i];
                                                    //        }
                                                    //        else if (DBTemplateDt.Rows[i].ItemArray.GetValue(2).ToString().Equals("BRANCHNAME"))
                                                    //        {
                                                    //            Validrow11["BRANCHOFFICE"] = exlrow[i];
                                                    //        }
                                                    //        else if (DBTemplateDt.Rows[i].ItemArray.GetValue(2).ToString().Equals("ADDRESS"))
                                                    //        {
                                                    //            Validrow11["MEMBADDRESS"] = exlrow[i];
                                                    //        }
                                                    //        else if (DBTemplateDt.Rows[i].ItemArray.GetValue(2).ToString().Equals("MEMB_MOB"))
                                                    //        {
                                                    //            Validrow11["MEMBCONTACT"] = exlrow[i];
                                                    //        }
                                                    //        else if (DBTemplateDt.Rows[i].ItemArray.GetValue(2).ToString().Equals("AGENTNAME"))
                                                    //        {
                                                    //            Validrow11["POLAGENT"] = exlrow[i];
                                                    //        }
                                                    //        else if (DBTemplateDt.Rows[i].ItemArray.GetValue(2).ToString().Equals("POLICYTYPE"))
                                                    //        {
                                                    //            Validrow11["POLICYPRODUCT"] = exlrow[i];
                                                    //        }
                                                    //    }
                                                    //}

                                                    //ValidDt11.Rows.Add(Validrow11);

                                                    //Validrow11["GRADE"] = Convert.ToString(exlrow["GRADE"]).ToUpper();
                                                    //Validrow11["ENTITYCODE"] = Convert.ToString(Session["entitycode"]);
                                                    //Validrow11["UPDATETIME"] = new DateTime();
                                                    //Validrow11["TPA"] = Convert.ToString(Session["entitycode"]);

                                                    //polno = Convert.ToString(Validrow11["POLICYNO"]);

                                                    //if (membtype.Equals("Corporate"))
                                                    //{
                                                    //    if (DdlEmpNPS.SelectedValue == "EmpID")
                                                    //    {
                                                    //        polno = polno + "-" + Convert.ToString(exlrow["EMPLOYEECODE"]);
                                                    //    }
                                                    //    else if (DdlEmpNPS.SelectedValue == "NPSN")
                                                    //    {
                                                    //        polno = polno + "-" + Convert.ToString(Validrow11["NPS_NO"]);
                                                    //    }
                                                    //    else if (DdlEmpNPS.SelectedValue == "Both")
                                                    //    {
                                                    //        polno = polno + "-" + Convert.ToString(exlrow["EMPLOYEECODE"]) + "-" + Convert.ToString(Validrow11["NPS_NO"]);
                                                    //    }
                                                    //    else if (DdlEmpNPS.SelectedValue == "NPSN Alone")
                                                    //    {
                                                    //        polno = Convert.ToString(Validrow11["NPS_NO"]);
                                                    //    }

                                                    //    Validrow11["POLICYNO"] = polno;
                                                    //}

                                                    ////Policy Type
                                                    //if (policyTypeID != "")
                                                    //{
                                                    //    Validrow11["POLICYPRODUCT"] = policyTypeID;
                                                    //}

                                                    ////Insurance Company
                                                    //insuranceCompanyID = DdlInsTPA.SelectedValue.Trim();
                                                    //Validrow11["INSURANCE"] = insuranceCompanyID;
                                                    #endregion

                                                    for (int i = 0; i < DBTemplateDt.Rows.Count; i++)
                                                    {
                                                        for (int j = 0; j < ValidDt11.Columns.Count; j++)
                                                        {
                                                            if (DBTemplateDt.Rows[i].ItemArray.GetValue(2).ToString().Equals("POLICYNO"))
                                                            {
                                                                polno = exlrow[i].ToString();
                                                                break;
                                                            }
                                                            else if (DBTemplateDt.Rows[i].ItemArray.GetValue(2).ToString().Equals("POLSUM_ASSURED"))
                                                            {
                                                                SumAssuredArr[succescnt - 1] = exlrow[i].ToString();
                                                                break;
                                                            }
                                                            else if (DBTemplateDt.Rows[i].ItemArray.GetValue(2).ToString().Equals("POLICYPREMIUM"))
                                                            {
                                                                PremAmountArr[succescnt - 1] = exlrow[i].ToString();
                                                                break;
                                                            }
                                                            else if (DBTemplateDt.Rows[i].ItemArray.GetValue(2).ToString().Equals("BRANCHZONE"))
                                                            {
                                                                ZoneNameArr[succescnt - 1] = exlrow[i].ToString();
                                                                break;
                                                            }
                                                            else if (DBTemplateDt.Rows[i].ItemArray.GetValue(2).ToString().Equals("BRANCHNAME"))
                                                            {
                                                                BranchOfficeArr[succescnt - 1] = exlrow[i].ToString();
                                                                break;
                                                            }
                                                            else if (DBTemplateDt.Rows[i].ItemArray.GetValue(2).ToString().Equals("ADDRESS"))
                                                            {
                                                                MemberAddArr[succescnt - 1] = exlrow[i].ToString();
                                                                break;
                                                            }
                                                            else if (DBTemplateDt.Rows[i].ItemArray.GetValue(2).ToString().Equals("MEMB_MOB"))
                                                            {
                                                                MemberContactArr[succescnt - 1] = exlrow[i].ToString();
                                                                break;
                                                            }
                                                            else if (DBTemplateDt.Rows[i].ItemArray.GetValue(2).ToString().Equals("AGENTNAME"))
                                                            {
                                                                PolAgentArr[succescnt - 1] = exlrow[i].ToString();
                                                                break;
                                                            }
                                                            else if (DBTemplateDt.Rows[i].ItemArray.GetValue(2).ToString().Equals("POLICYTYPE"))
                                                            {
                                                                PolicyNameArr[succescnt - 1] = exlrow[i].ToString();
                                                                break;
                                                            }
                                                            else if (DBTemplateDt.Rows[i].ItemArray.GetValue(2).ToString().Equals("POLICY_SDATE"))
                                                            {
                                                                PolicyStartDateArr[succescnt - 1] = exlrow[i].ToString();
                                                                break;
                                                            }
                                                            else if (DBTemplateDt.Rows[i].ItemArray.GetValue(2).ToString().Equals("POLICY_CLOSEDATE"))
                                                            {
                                                                PolicyCloseDateArr[succescnt - 1] = exlrow[i].ToString();
                                                                break;
                                                            }
                                                            else if (DBTemplateDt.Rows[i].ItemArray.GetValue(2).ToString().Equals("NPS_NO"))
                                                            {
                                                                NPSN = exlrow[i].ToString();
                                                                break;
                                                            }
                                                            else if (DBTemplateDt.Rows[i].ItemArray.GetValue(2).ToString().Equals("GRADE"))
                                                            {
                                                                GradeArr[succescnt - 1] = exlrow[i].ToString();
                                                                break;
                                                            }
                                                            else if (DBTemplateDt.Rows[i].ItemArray.GetValue(2).ToString().Equals("RELATION_EMP"))
                                                            {
                                                                RelationEmpArr[succescnt - 1] = RelationMapping(exlrow[i].ToString());
                                                                break;
                                                            }
                                                            else if (DBTemplateDt.Rows[i].ItemArray.GetValue(2).ToString().Equals("EMP_NO"))
                                                            {
                                                                empcode = exlrow[i].ToString();
                                                                break;
                                                            }
                                                        }
                                                    }

                                                    EntityCodeArr[succescnt - 1] = Convert.ToString(Session["entitycode"]);

                                                    if (membtype.Equals("Corporate"))
                                                    {
                                                        if (DdlEmpNPS.SelectedValue == "EmpID")
                                                        {
                                                            polno = polno + "-" + empcode;
                                                        }
                                                        else if (DdlEmpNPS.SelectedValue == "NPSN")
                                                        {
                                                            polno = polno + "-" + NPSN;
                                                        }
                                                        else if (DdlEmpNPS.SelectedValue == "Both")
                                                        {
                                                            polno = polno + "-" + empcode + "-" + NPSN;
                                                        }
                                                        else if (DdlEmpNPS.SelectedValue == "NPSN Alone")
                                                        {
                                                            polno = NPSN;
                                                        }
                                                    }

                                                    PolicyNoArr[succescnt - 1] = polno;

                                                    //Insurance Company
                                                    insuranceCompanyID = DdlInsTPA.SelectedValue.Trim();
                                                    InsuranceCompArr[succescnt - 1] = insuranceCompanyID;
                                                    TPAArr[succescnt - 1] = Convert.ToString(Session["entitycode"]);

                                                    //Policy Type
                                                    if (policyTypeID != "")
                                                    {
                                                        PolicyNameArr[succescnt - 1] = policyTypeID;
                                                    }

                                                    NPSNArr[succescnt - 1] = NPSN;

                                                    try { GradeArr[succescnt - 1] = Convert.ToString(exlrow["GRADE"]).ToUpper(); }
                                                    catch { }
                                                    //CorpCodeArr[succescnt - 1] = corpid;
                                                    //End Table PAYER_MEMEBRPOLICY_INFO
                                                    #endregion

                                                    #region INSERTING ROW FOR THE TABLES "PAYER_MEMBPREMIUM" AND "PAYER_MEMBPREMIUM_HIST"
                                                    Validrow2 = ValidDt2.NewRow();
                                                    ValidrowH2 = ValidDtH2.NewRow();

                                                    for (int i = 0; i < DBTemplateDt.Rows.Count; i++)
                                                    {
                                                        if (DBTemplateDt.Rows[i].ItemArray.GetValue(2).ToString().Equals("POLICYPREMIUM"))
                                                        {
                                                            if (Convert.ToString(exlrow[i]).Length > 0)
                                                            {
                                                                Validrow2["PREM_AMT"] = exlrow[i];
                                                                ValidrowH2["PREM_AMT"] = exlrow[i];
                                                            }
                                                        }
                                                        else if (DBTemplateDt.Rows[i].ItemArray.GetValue(2).ToString().Equals("FIRST_PREMDATE"))
                                                        {
                                                            if (Convert.ToString(exlrow[i]).Length > 5)
                                                            {
                                                                Validrow2["PREM_DATE"] = Convert.ToDateTime(exlrow[i], culture).ToString("dd/MM/yyyy");
                                                                ValidrowH2["PREM_DATE"] = Convert.ToDateTime(exlrow[i], culture).ToString("dd/MM/yyyy");
                                                            }
                                                        }
                                                        else if (DBTemplateDt.Rows[i].ItemArray.GetValue(2).ToString().Equals("POLICY_SDATE"))
                                                        {
                                                            if (Convert.ToString(exlrow[i]).Length > 5)
                                                            {
                                                                sdate = Convert.ToDateTime(exlrow[i], culture).ToString("dd/MM/yyyy");
                                                            }
                                                        }
                                                        else if (DBTemplateDt.Rows[i].ItemArray.GetValue(2).ToString().Equals("POLICY_CLOSEDATE"))
                                                        {
                                                            if (Convert.ToString(exlrow[i]).Length > 5)
                                                            {
                                                                closedate = Convert.ToDateTime(exlrow[i], culture).ToString("dd/MM/yyyy");
                                                            }
                                                        }
                                                        else if (DBTemplateDt.Rows[i].ItemArray.GetValue(2).ToString().Equals("PREM_FREQUENCY"))
                                                        {
                                                            if (Convert.ToString(exlrow[i]).Length > 2)
                                                            {
                                                                frequency = exlrow[i].ToString().ToLower();
                                                            }
                                                        }
                                                    }

                                                    Validrow2["MEMBERID"] = membidDt.Rows[0].ItemArray.GetValue(0).ToString().Trim();
                                                    Validrow2["PREM_DUEDATE"] = GetPremiumDueDates(sdate, closedate, frequency);
                                                    ValidDt2.Rows.Add(Validrow2);

                                                    ValidrowH2["MEMBERID"] = membidDt.Rows[0].ItemArray.GetValue(0).ToString().Trim();
                                                    ValidrowH2["PREM_DUEDATE"] = GetPremiumDueDates(sdate, closedate, frequency);
                                                    ValidrowH2["hid"] = 1;
                                                    ValidDtH2.Rows.Add(ValidrowH2);
                                                    #endregion

                                                    #region INSERTING ROW FOR THE TABLES "PAYER_MEMBMEDICAL" AND "PAYER_MEMBMEDICAL_HIST"
                                                    Validrow3 = ValidDt3.NewRow();
                                                    Validrow3["MEMBERID"] = membidDt.Rows[0].ItemArray.GetValue(0).ToString().Trim();
                                                    ValidDt3.Rows.Add(Validrow3);

                                                    ValidrowH3 = ValidDtH3.NewRow();
                                                    ValidrowH3["MEMBERID"] = membidDt.Rows[0].ItemArray.GetValue(0).ToString().Trim();
                                                    ValidrowH3["hid"] = 1;
                                                    ValidDtH3.Rows.Add(ValidrowH3);
                                                    #endregion

                                                    #region INSERTING ROW FOR THE TABLES "PAYER_MEMBNOMINEE" AND "PAYER_MEMBNOMINEE_HIST"
                                                    Validrow4 = ValidDt4.NewRow();
                                                    Validrow4["MEMBERID"] = membidDt.Rows[0].ItemArray.GetValue(0).ToString().Trim();
                                                    ValidDt4.Rows.Add(Validrow4);

                                                    ValidrowH4 = ValidDtH4.NewRow();
                                                    ValidrowH4["MEMBERID"] = membidDt.Rows[0].ItemArray.GetValue(0).ToString().Trim();
                                                    ValidrowH4["hid"] = 1;
                                                    ValidDtH4.Rows.Add(ValidrowH4);
                                                    #endregion

                                                    #region INSERTING ROW FOR THE TABLES "PAYER_MEMBDEPENDANT" AND "PAYER_MEMBDEPENDANT_HIST"
                                                    Validrow5 = ValidDt5.NewRow();
                                                    Validrow5["MEMBERID"] = membidDt.Rows[0].ItemArray.GetValue(0).ToString().Trim();
                                                    ValidDt5.Rows.Add(Validrow5);

                                                    ValidrowH5 = ValidDtH5.NewRow();
                                                    ValidrowH5["MEMBERID"] = membidDt.Rows[0].ItemArray.GetValue(0).ToString().Trim();
                                                    ValidrowH5["hid"] = 1;
                                                    ValidDtH5.Rows.Add(ValidrowH5);
                                                    #endregion
                                                }
                                                #endregion
                                            }
                                            rowcnt++;
                                            #endregion
                                        }

                                        //Updating records into DB
                                        InvalidDt.Merge(InvalidDt1);
                                        GVUpload.DataSource = InvalidDt;
                                        GVUpload.DataBind();

                                        //conn.Open();
                                       // ValidAdpt.Update(ValidDt);
                                        // ValidAdpt1.Update(ValidDt1);

                                       // Start table update: payer_memebrpolicy_info
                                      //  ValidAdpt11.Update(ValidDt11);
                                        if (succescnt > 0)
                                        {
                                            System.Data.DataTable dt = null;
                                         
                                            System.Data.DataTable table = new System.Data.DataTable();                                            
                                            DataColumn col = new DataColumn();
                                            col = new DataColumn("ENTITYCODE", typeof(System.String));
                                            table.Columns.Add(col);
                                            col = new DataColumn("POLICYNO", typeof(System.String));
                                            table.Columns.Add(col);
                                            col = new DataColumn("SUMASSURED", typeof(System.String));
                                            table.Columns.Add(col);
                                                   col = new DataColumn("INSURANCE", typeof(System.String));
                                            table.Columns.Add(col);
                                                   col = new DataColumn("TPA", typeof(System.String));
                                            table.Columns.Add(col);
                                                   col = new DataColumn("PREMIUM_AMT", typeof(System.String));
                                            table.Columns.Add(col);
                                                   col = new DataColumn("ZONENAME", typeof(System.String));
                                            table.Columns.Add(col);
                                                   col = new DataColumn("BRANCHOFFICE", typeof(System.String));
                                            table.Columns.Add(col);
                                                   col = new DataColumn("MEMBADDRESS", typeof(System.String));
                                            table.Columns.Add(col);
                                                   col = new DataColumn("MEMBCONTACT", typeof(System.String));
                                            table.Columns.Add(col);
                                                   col = new DataColumn("POLAGENT", typeof(System.String));
                                            table.Columns.Add(col);
                                                   col = new DataColumn("POLICYPRODUCT", typeof(System.String));
                                            table.Columns.Add(col);
                                                   col = new DataColumn("POLICY_SDATE", typeof(System.String));
                                            table.Columns.Add(col);
                                              col = new DataColumn("POLICY_CLOSEDATE", typeof(System.String));
                                            table.Columns.Add(col);
                                              col = new DataColumn("NPS_NO", typeof(System.String));
                                            table.Columns.Add(col);
                                              col = new DataColumn("GRADE", typeof(System.String));
                                            table.Columns.Add(col);
                                              col = new DataColumn("RELATION_EMP", typeof(System.String));
                                            table.Columns.Add(col);

                                            for (int i = 0; i < EntityCodeArr.Length; i++)
                                            {
                                                DataRow dr = table.NewRow(); 
                                                
                                               dr["ENTITYCODE"] = EntityCodeArr[i].ToString();
                                               dr["POLICYNO"] = PolicyNoArr[i].ToString();
                                               dr["SUMASSURED"] = SumAssuredArr[i].ToString();
                                               dr["INSURANCE"] = InsuranceCompArr[i].ToString();
                                               dr["TPA"] = TPAArr[i].ToString();
                                               dr["PREMIUM_AMT"] = PremAmountArr[i].ToString();
                                               dr["ZONENAME"] = ZoneNameArr[i].ToString();
                                               dr["BRANCHOFFICE"] = BranchOfficeArr[i].ToString();
                                               dr["MEMBADDRESS"] = MemberAddArr[i].ToString();
                                               dr["MEMBCONTACT"] = MemberContactArr[i].ToString();
                                               dr["POLAGENT"] = PolAgentArr[i].ToString();
                                               dr["POLICYPRODUCT"] = PolicyNameArr[i].ToString();
                                               dr["POLICY_SDATE"] = PolicyStartDateArr[i].ToString();
                                               dr["POLICY_CLOSEDATE"] = PolicyCloseDateArr[i].ToString();
                                               dr["NPS_NO"] = NPSNArr[i].ToString();
                                               dr["GRADE"] = GradeArr[i].ToString();
                                               dr["RELATION_EMP"] = RelationEmpArr[i].ToString();
                                               table.Rows.Add(dr);
                                            }

                                            objUploadMemberExcelBAL.BulkUpload(dt);
                                        }
                                        // End table update: payer_memebrpolicy_info

                                        objUploadMemberExcelBAL.SaveExcelData(ValidDt, ValidDt1, ValidDt2, ValidDt3, ValidDt4, ValidDt5, ValidDtH, ValidDtH1,
                                  ValidDtH2, ValidDtH3, ValidDtH4, ValidDtH5);
                                     
                                        int cnt = ExcelDt.Rows.Count;


                                        objUploadMemberExcelBAL.UploadExcel(entitycode, filename, Convert.ToString(Session["userid"]), cnt);



                                        FillUploadedFiles();

                                        Lblmsg.Text = succescnt + " Members Created Succesfully.<br/>" + partialfalurecnt + " Member Creation is Failed Partially<br/>" + failurecnt + " Members are not Created due to following Problems ";
                                    }
                                    else
                                    {
                                        Lblmsg.Text = "Excel File Does not match the Payer defined Template !!";
                                    }

                                }
                                else
                                {
                                    Lblmsg.Text = "Excel File Does not match the Payer defined Template !!";
                                }
                            }
                            catch (HttpException ex)
                            {
                                Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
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
                        Lblmsg.Text = "Only .xls and .csv files are Allowed !!";
                    }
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
            Lblmsg.Text = "Default Template Not Found !!";
        }
    }

    private string GetPremiumDueDates(string startdate, string enddate, string frequency)
    {
        string result = startdate;
        CultureInfo culture = new CultureInfo("ru-RU");
        int cnt = 0;

        if (frequency.Equals("one time"))
        {
            return result;
        }
        else if (frequency.Equals("yearly"))
        {
            cnt = 12;
        }
        else if (frequency.Equals("half yearly"))
        {
            cnt = 6;
        }
        else if (frequency.Equals("quarterly"))
        {
            cnt = 3;
        }
        else if (frequency.Equals("monthly"))
        {
            cnt = 1;
        }


        DateTime sdate = Convert.ToDateTime(startdate, culture);
        DateTime edate = Convert.ToDateTime(enddate, culture);
        DateTime duedate;

        for (int i = 0; i < 400; i++)
        {
            duedate = sdate.AddMonths(cnt);
            sdate = duedate;

            if (DateTime.Compare(duedate, edate) <= 0)
            {
                result = result + "|" + duedate.ToString("dd/MM/yyyy");
            }
            else
            {
                break;
            }
        }

        if (result.Length > 4000)
        {
            result = result.Substring(0, 4000);
        }
        return result;
    }
  
    public bool IsDouble(String text)
    {
        double result;
        return (Double.TryParse(text, out result));
    }
   #endregion

}
