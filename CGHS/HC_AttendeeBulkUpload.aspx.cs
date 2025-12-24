using System;
using System.Data;
using System.Collections;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.IO;
//using Excel;
using System.Windows.Forms;
using System.Configuration;



public partial class CGHS_HC_AttendeeBulkUpload : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);
    HelperUI objhelperUI = null;
    HCAttendeeBAL objHCAttendeeBAL = null;
    int CacheExp = 5;
    private const string ASCENDING = " ASC";
    private const string DESCENDING = " DESC";
    #endregion

    #region PRIVATE PROPERTIES
    private SortDirection GridViewSortDirection
    {
        get
        {
            if (ViewState["sortDirection"] == null)
                ViewState["sortDirection"] = SortDirection.Ascending;
            return (SortDirection)ViewState["sortDirection"];
        }
        set { ViewState["sortDirection"] = value; }
    }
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
                    string entitytype = Session["entitytype"].ToString();
                    string entitycode = Convert.ToString(Session["entitycode"]);
                    FillUploadedFiles(entitycode);
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
    }

    protected void BTNUpdate_Click(object sender, EventArgs e)
    {
        try
        {
            UploadAttendeeExcel();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + " There seems to be network problem. Please try again !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }

    }

    protected void GVUploadedFiles_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            string Cachekey = "HC_AttendeeUploadExcelFiles_" + entitycode;
            if (Cache[Cachekey] == null)
            {
                FillUploadedFiles(entitycode);
            }
            GVUploadedFiles.DataSource = (DataTable)Cache[Cachekey];
            GVUploadedFiles.DataBind();
            GVUploadedFiles.PageIndex = e.NewPageIndex;
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
    }

    protected void GVUploadedFiles_Sorting(object sender, GridViewSortEventArgs e)
    {
        try
        {
            string sortExpression = e.SortExpression;
            if (GridViewSortDirection == SortDirection.Ascending)
            {
                GridViewSortDirection = SortDirection.Descending;
                SortGridView(sortExpression, DESCENDING);
            }
            else
            {
                GridViewSortDirection = SortDirection.Ascending;
                SortGridView(sortExpression, ASCENDING);
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "\n There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "\n There seems to be an Exception. Please inform the IT Team!!";
        }
    }
    #endregion

    #region PRIVATE METHODS
    private void UploadAttendeeExcel()
    {
        string[] ExcelHeader = new string[] { "CampId", "AttendeeName", "CardType", "CardNo", "FamilyHeadName", "Caste", "RelationshipWithMainMember", "Occupation", "PatientVisitDate", "Address","SmartCardNo","Village","ContactNo","DateOfBirth", "Sex", "Taluk", "District", "ChiefComplaint", "Tests", "SignsAndSymptoms", "PatientType", "Class", "BrandName", "GenericName", "Strength", "Quantity", "ProvisionalDiagnosis", "NameOfOpProcedure", "FinalDiagnosis", "ScreeningDoctor", "RefferedHospitalName", "ReportingDate", "HospitalAddress", "Speciality", "HospContact", "NameOfSpecialist", "UpdateDate", "UpdatedBy" };
        string UserID=Convert.ToString(Session["userid"]);
        string entitycode = Convert.ToString(Session["entitycode"]);
        DataTable dt=null;
        #region Usertable
        DataTable table = new DataTable();
        DataColumn col = new DataColumn();
        col = new DataColumn("CampId", typeof(System.String));
        table.Columns.Add(col);
        col = new DataColumn("AttendeeName", typeof(System.String));
        table.Columns.Add(col);
        col = new DataColumn("CardType", typeof(System.String));
        table.Columns.Add(col);
        col = new DataColumn("CardNo", typeof(System.String));
        table.Columns.Add(col);
        col = new DataColumn("FamilyHeadName", typeof(System.String));
        table.Columns.Add(col);
        col = new DataColumn("Caste", typeof(System.String));
        table.Columns.Add(col);
        col = new DataColumn("RelationshipWithMainMember", typeof(System.String));
        table.Columns.Add(col);
        col = new DataColumn("Occupation", typeof(System.String));
        table.Columns.Add(col);
        col = new DataColumn("PatientVisitDate", typeof(System.DateTime));
        table.Columns.Add(col);
        col = new DataColumn("Address", typeof(System.String));
        table.Columns.Add(col);
        col = new DataColumn("SmartCardNo", typeof(System.String));
        table.Columns.Add(col);
        col = new DataColumn("Village", typeof(System.String));
        table.Columns.Add(col);
        col = new DataColumn("ContactNo", typeof(System.String));
        table.Columns.Add(col);
        col = new DataColumn("DateOfBirth", typeof(System.DateTime));
        table.Columns.Add(col);
        col = new DataColumn("Sex", typeof(System.String));
        table.Columns.Add(col);
        col = new DataColumn("Taluk", typeof(System.String));
        table.Columns.Add(col);
        col = new DataColumn("District", typeof(System.String));
        table.Columns.Add(col);
        col = new DataColumn("ChiefComplaint", typeof(System.String));
        table.Columns.Add(col);
        col = new DataColumn("Tests", typeof(System.String));
        table.Columns.Add(col);
        col = new DataColumn("SignsAndSymptoms", typeof(System.String));
        table.Columns.Add(col);
        col = new DataColumn("PatientType", typeof(System.String));
        table.Columns.Add(col);
        col = new DataColumn("Class", typeof(System.String));
        table.Columns.Add(col);
        col = new DataColumn("BrandName", typeof(System.String));
        table.Columns.Add(col);
        col = new DataColumn("GenericName", typeof(System.String));
        table.Columns.Add(col);
        col = new DataColumn("Strength", typeof(System.String));
        table.Columns.Add(col);
        col = new DataColumn("Quantity", typeof(System.String));
        table.Columns.Add(col);
        col = new DataColumn("ProvisionalDiagnosis", typeof(System.String));
        table.Columns.Add(col);
        col = new DataColumn("NameOfOpProcedure", typeof(System.String));
        table.Columns.Add(col);
        col = new DataColumn("FinalDiagnosis", typeof(System.String));
        table.Columns.Add(col);
        col = new DataColumn("ScreeningDoctor", typeof(System.String));
        table.Columns.Add(col);
        col = new DataColumn("RefferedHospitalName", typeof(System.String));
        table.Columns.Add(col);
        col = new DataColumn("ReportingDate", typeof(System.DateTime));
        table.Columns.Add(col);
        col = new DataColumn("HospitalAddress", typeof(System.String));
        table.Columns.Add(col);
        col = new DataColumn("Speciality", typeof(System.String));
        table.Columns.Add(col);
        col = new DataColumn("HospContact", typeof(System.String));
        table.Columns.Add(col);
        col = new DataColumn("NameOfSpecialist", typeof(System.String));
        table.Columns.Add(col);
        col = new DataColumn("UpdateDate", typeof(System.DateTime));
        table.Columns.Add(col);
        col = new DataColumn("UpdatedBy", typeof(System.String));
        table.Columns.Add(col);
        col = new DataColumn("ExlRowNo", typeof(System.Int64));
        table.Columns.Add(col);
        #endregion
        if (FileUpload1.HasFile)
        {
            if ((FileUpload1.PostedFile.ContentLength > 0) && (FileUpload1.PostedFile.ContentLength < UploadFileMaxSize))
            {
                string extension = System.IO.Path.GetExtension(FileUpload1.PostedFile.FileName);
                if (extension.ToLower().Equals(".xls") || (extension.ToLower().Equals(".csv")))
                {
                    string SaveLocation = ConfigurationManager.AppSettings["HealthCampAttendeesLocation"];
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
                        DataTable ExcelDt = null;
                        try
                        {
                            try
                            {
                                objhelperUI = new HelperUI();
                                ExcelDt=objhelperUI.GetValidatedExcelTemplate(SaveLocation);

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
                                string AttendeeName = "";
                                string AttendeeID = "";

                                string CardType = "";
                                string CardNo = "";
                                string FamilyHeadName = "";
                                string PatientVisitDate = "";
                                string DateOfBirth = "";
                                string msg = "";
                                string CampID = "";
                                long age;
                                long outresult = 0;
                                //Start Getting Upload ID
                                int uploadID = 0;
                                objHCAttendeeBAL =new HCAttendeeBAL();
                                string maxuploadid = objHCAttendeeBAL.GetAttendeeBulkUploadMaxID(entitycode);
                                if (maxuploadid != "")
                                {
                                    uploadID = Convert.ToInt32(maxuploadid) + 1;
                                }
                                foreach (DataRow exlrow in ExcelDt.Rows)
                                {
                                    CampID = Convert.ToString(exlrow["CampId"]);
                                    AttendeeName = Convert.ToString(exlrow["AttendeeName"]);
                                    CardType = Convert.ToString(exlrow["CardType"]);
                                    CardNo = Convert.ToString(exlrow["CardNo"]);
                                    FamilyHeadName = Convert.ToString(exlrow["FamilyHeadName"]);
                                    table.Rows.Add(table.NewRow());
                                    table.Rows[recordCount]["CampId"] = CampID;
                                    table.Rows[recordCount]["AttendeeName"] = AttendeeName;
                                    table.Rows[recordCount]["CardType"] = CardType;
                                    table.Rows[recordCount]["CardNo"] = CardNo;
                                    table.Rows[recordCount]["FamilyHeadName"] = FamilyHeadName;
                                    table.Rows[recordCount]["Caste"] = Convert.ToString(exlrow["Caste"]);
                                    table.Rows[recordCount]["RelationshipWithMainMember"] = Convert.ToString(exlrow["RelationshipWithMainMember"]);
                                    table.Rows[recordCount]["Occupation"] = Convert.ToString(exlrow["Occupation"]);
                                    string PatientVDate = exlrow["PatientVisitDate"].ToString();
                                    if (PatientVDate != "")
                                        table.Rows[recordCount]["PatientVisitDate"] = DateTime.Now.ToShortDateString(); //Convert.ToDateTime(exlrow["PatientVisitDate"]).ToShortDateString();
                                    else
                                        table.Rows[recordCount]["PatientVisitDate"] = DBNull.Value;
                                    table.Rows[recordCount]["Address"] = Convert.ToString(exlrow["Address"]);
                                    table.Rows[recordCount]["SmartCardNo"] = Convert.ToString(exlrow["SmartCardNo"]);
                                    table.Rows[recordCount]["Village"] = Convert.ToString(exlrow["Village"]);
                                    table.Rows[recordCount]["ContactNo"] =Convert.ToString(exlrow["ContactNo"]);
                                    string DOB = exlrow["DateOfBirth"].ToString();
                                    if (DOB != "")
                                        table.Rows[recordCount]["DateOfBirth"] = DateTime.Now.ToShortDateString(); // Convert.ToDateTime(exlrow["DateOfBirth"]).ToShortDateString();
                                    else
                                        table.Rows[recordCount]["DateOfBirth"] = DBNull.Value;
                                    table.Rows[recordCount]["Sex"] = Convert.ToString(exlrow["Sex"]);
                                    table.Rows[recordCount]["Taluk"] = Convert.ToString(exlrow["Taluk"]);
                                    table.Rows[recordCount]["District"] = Convert.ToString(exlrow["District"]);
                                    table.Rows[recordCount]["ChiefComplaint"] = Convert.ToString(exlrow["ChiefComplaint"]);
                                    table.Rows[recordCount]["Tests"] = Convert.ToString(exlrow["Tests"]);
                                    table.Rows[recordCount]["SignsAndSymptoms"] = Convert.ToString(exlrow["SignsAndSymptoms"]);
                                    table.Rows[recordCount]["PatientType"] =Convert.ToString(exlrow["PatientType"]);
                                    table.Rows[recordCount]["Class"] = Convert.ToString(exlrow["Class"]);
                                    table.Rows[recordCount]["BrandName"] = Convert.ToString(exlrow["BrandName"]);
                                    table.Rows[recordCount]["GenericName"] = Convert.ToString(exlrow["GenericName"]);
                                    table.Rows[recordCount]["Strength"] = Convert.ToString(exlrow["Strength"]);
                                    table.Rows[recordCount]["Quantity"] =Convert.ToString(exlrow["Quantity"]);
                                    table.Rows[recordCount]["ProvisionalDiagnosis"] =Convert.ToString(exlrow["ProvisionalDiagnosis"]);
                                    table.Rows[recordCount]["NameOfOpProcedure"] = Convert.ToString(exlrow["NameOfOpProcedure"]);
                                    table.Rows[recordCount]["FinalDiagnosis"] = Convert.ToString(exlrow["FinalDiagnosis"]);
                                    table.Rows[recordCount]["ScreeningDoctor"] = Convert.ToString(exlrow["ScreeningDoctor"]);
                                    table.Rows[recordCount]["RefferedHospitalName"] = Convert.ToString(exlrow["RefferedHospitalName"]);
                                    string repdate = exlrow["ReportingDate"].ToString();
                                    if (repdate != "")
                                        table.Rows[recordCount]["ReportingDate"] = DateTime.Now.ToShortDateString(); //Convert.ToDateTime(exlrow["ReportingDate"]).ToShortDateString();
                                    else
                                        table.Rows[recordCount]["ReportingDate"] = DBNull.Value;
                                    table.Rows[recordCount]["HospitalAddress"] =Convert.ToString(exlrow["HospitalAddress"]);
                                    table.Rows[recordCount]["Speciality"] = Convert.ToString(exlrow["Speciality"]);
                                    table.Rows[recordCount]["HospContact"] = Convert.ToString(exlrow["HospContact"]);
                                    table.Rows[recordCount]["NameOfSpecialist"] = Convert.ToString(exlrow["NameOfSpecialist"]);
                                    string UpdateDate = exlrow["UpdateDate"].ToString();
                                    if (UpdateDate != "")
                                        table.Rows[recordCount]["UpdateDate"] = DateTime.Now.ToShortDateString(); // Convert.ToDateTime(exlrow["UpdateDate"]).ToShortDateString();
                                    else
                                        table.Rows[recordCount]["UpdateDate"] = DBNull.Value;
                                    table.Rows[recordCount]["UpdatedBy"] = Convert.ToString(exlrow["UpdatedBy"]);
                                    table.Rows[recordCount]["ExlRowNo"] = rowcnt;
                                    recordCount++;
                                    rowcnt++;
                                }

                                if (recordCount > 0)
                                {
                                    try
                                    {
                                        objHCAttendeeBAL = new HCAttendeeBAL();
                                        objHCAttendeeBAL.InsertAttendeeBulkUploadInfo(table, entitycode, UserID, uploadID);
                                        objHCAttendeeBAL.InsertHCExecelUploadInfo(entitycode, filename, UserID, rowcnt);
                                        
                                        dt=objHCAttendeeBAL.GetFailureInfo(entitycode,uploadID);
                                        GVUpload.DataSource =dt;
                                        GVUpload.DataBind();
                                       
                                        FillUploadedFiles(entitycode);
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
                                         string Cachekey = "HC_AttendeeUploadExcelFiles_" + entitycode;
                                         Cache.Remove(Cachekey);
                                       if(dt!=null)dt.Dispose();
                                        if(table !=null)table.Dispose();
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
                             if (ExcelDt != null)  ExcelDt = null;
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

    private void FillUploadedFiles(string entitycode)
    {
        DataTable dt = null;
        try
        {
            objHCAttendeeBAL = new HCAttendeeBAL();
            string Cachekey = "HC_AttendeeUploadExcelFiles_" + entitycode;
            if (Cache[Cachekey] == null)
            {
                objHCAttendeeBAL.FillUploadedFiles(entitycode);
            }
            dt = (DataTable)Cache[Cachekey];
            GVUploadedFiles.DataSource = dt;
            GVUploadedFiles.DataBind();
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "parent.resizeCaller();", true);
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    private void SortGridView(string sortExpression, string direction)
    {
        DataTable dt = null;
        DataView dv = null;
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            string Cachekey = "HC_AttendeeUploadExcelFiles_" + entitycode;
            if (Cache[Cachekey] == null)
            {
                FillUploadedFiles(entitycode);
            }
            dt = (DataTable)Cache[Cachekey];
            dv = new DataView(dt);
            dv.Sort = sortExpression + direction;
            GVUploadedFiles.DataSource = dv;
            GVUploadedFiles.DataBind();
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            if (dv != null)
            {
                dv.Dispose();
            }
        }
    }

    #endregion


}
