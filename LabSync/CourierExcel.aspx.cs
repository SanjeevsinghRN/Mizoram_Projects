using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.OleDb;
using System.IO;
using System.Globalization;
using System.Text;
using Excel;

public partial class LabSync_CourierExcel : System.Web.UI.Page
{
    #region PRIVARE VARIABLE
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
    int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);
    string SaveLocation = ConfigurationManager.AppSettings["CourierFileLocation"] + "\\";
    double cachexp = 5;

    #endregion

    #region EVENT METHORD

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["userid"] == null)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('../hConnect/LoginPPN.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
            }
            else
            {
                Lblmsg.Text = "";
                if (!IsPostBack)
                {
                    FillCourierCompany();
                    FillUploadedFiles();
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "UploadedFilesVisibility('onload');", true);
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "Request cannot be submitted. Please check the data and try again !!";
        }
    }

    protected void BtnUpdate_Click(object sender, EventArgs e)
    {
        try
        {
            if (validate())
            {
                SaveExcelData();
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "UploadedFilesVisibility('onload');", true);
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString()+"There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString()+"Request cannot be submitted. Please check the data and try again !!";
        }
    }

    protected void GVUploadedFiles_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            string Cachekey = "PatientRegExcelFiles_" + entitycode;
            if (Cache[Cachekey] == null)
            {
                FillUploadedFiles();
            }
            GVUploadedFiles.PageIndex = e.NewPageIndex;
            GVUploadedFiles.DataSource = (System.Data.DataTable)Cache[Cachekey];
            GVUploadedFiles.DataBind();
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "UploadedFilesVisibility('visible');", true);
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString()+"There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString()+"Request cannot be submitted. Please check the data and try again !!";
        }
    }

    protected void LBDownload_OnCommand(object sender, CommandEventArgs e)
    {
        try
        {
            string FileName = e.CommandArgument.ToString();
            FileName = SaveLocation + FileName;
            FileInfo FRFile = new FileInfo(FileName);
            if (FRFile.Exists)
            {
                Response.Clear();
                Response.AddHeader("Content-Disposition", "attachment; FileName=" + FRFile.Name);
                Response.AddHeader("Content-Length", FRFile.Length.ToString());
                Response.ContentType = "application/octet-stream";
                Response.TransmitFile(FRFile.FullName);
                Response.End();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The Report File " + FRFile.Name + " does not Exists !!');", true);
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString()+"There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString()+"Request cannot be submitted. Please check the data and try again !!";
        }
    }
    #endregion

    #region PRIVATE METHORDS
    private void FillCourierCompany()
    {
        System.Data.DataTable dt = null;
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            string cachekey = "CourierCompany_" + entitycode;
            if (Cache[cachekey] == null)
            {
                Pharmacy.CreateCourierCompanyCache();
            }
             dt = (System.Data.DataTable)Cache[cachekey];
            DdlCourier.DataSource = dt;
            DdlCourier.DataValueField = Convert.ToString(dt.Columns[0]);
            DdlCourier.DataTextField = Convert.ToString(dt.Columns[1]);
            DdlCourier.DataBind();
            DdlCourier.Items.Insert(0, "Select");
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (dt != null)
            {
                dt.Dispose();
            }

        }
    }

    private bool validate()
    {
        string fileExt = System.IO.Path.GetExtension(FileUpload1.PostedFile.FileName);
        if (DdlCourier.SelectedIndex < 1)
        {
            Lblmsg.Text = "Please Select Courier Company !!";
            return false;
        }
        else if (!FileUpload1.HasFile)
        {
            Lblmsg.Text = "Please Select an Excel File !!";
            return false;
        }
        else if ((FileUpload1.PostedFile.ContentLength < 0) && (FileUpload1.PostedFile.ContentLength > UploadFileMaxSize))
        {
            Lblmsg.Text = "Excel File size is too large...Upload a File of size less than 4 MB !!";
            return false;
        }
        else if (!(fileExt.ToLower().Equals(".xls") || fileExt.ToLower().Equals(".xlsx") || fileExt.ToLower().Equals(".csv")))
        {
            Lblmsg.Text = "Only Excel File Format is Allowed !!";
            return false;
        }
        return true;
    }

    private void SaveExcelData()
    {
        string sql = null;
        string ExcelSheetName = "";
        bool isgvupdated = true;
        OleDbConnection conn1 = null;
        OleDbCommand cmd1 = null;
        OleDbDataAdapter oleda = null;
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            string filename = entitycode + "_" + DateTime.Now.ToString("dd-MM-yyyy h.mmtt") + "_" + System.IO.Path.GetFileName(FileUpload1.PostedFile.FileName);
            if (filename.Contains("'"))
            {
                filename = filename.Replace("'", "_");
            }
            if (filename.Contains("&"))
            {
                filename = filename.Replace("&", "_");
            }
            if (filename.Contains(";"))
            {
                filename = filename.Replace(";", "_");
            }
            SaveLocation = SaveLocation + filename;
            FileUpload1.PostedFile.SaveAs(SaveLocation);
            if (File.Exists(SaveLocation))
            {
                Excel.Application exclApp = new Excel.ApplicationClass();
                Workbook workBook = exclApp.Workbooks.Open(SaveLocation, 0, true, 5, "", "", true, Excel.XlPlatform.xlWindows, "\t", false, false, 0, true, 1, 0);
                Excel.Sheets sheets = exclApp.Worksheets;
                foreach (Worksheet sheet in sheets)
                {
                    ExcelSheetName = sheet.Name;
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
                string ConnectionString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + SaveLocation + ";Extended Properties=Excel 8.0;";
                conn1 = new OleDbConnection(ConnectionString);
                string sql1 = "SELECT * FROM [" + ExcelSheetName + "$]";
                cmd1 = new OleDbCommand(sql1, conn1);
                oleda = new OleDbDataAdapter(cmd1);
                System.Data.DataTable ExcelDt = new System.Data.DataTable();
                oleda.Fill(ExcelDt);
                if (ExcelDt.Rows.Count > 0)
                {
                    bool isValidExcel = true;
                    string[] columHeader = new string[] { "CONSIGNMENT NO", "DATE", "SERVICE STATION", "COURIER STATUS" };
                    int cno1 = columHeader.Length;
                    System.Data.DataTable dt = new System.Data.DataTable();
                    if (ExcelDt.Columns.Count >= columHeader.Length)
                    {
                        dt.Columns.Add("CONSIGNMENTNO");
                        dt.Columns.Add("COURIERDATE");
                        dt.Columns.Add("SERV_STATION");
                        dt.Columns.Add("STATUS");
                        dt.Columns.Add("REMARKS");
                        for (int j = 0; j < columHeader.Length; j++)
                        {
                            if (!ExcelDt.Columns[j].ColumnName.Trim().Equals(columHeader[j]))
                            {
                                isValidExcel = false;
                                break;
                            }
                        }
                    }
                    else
                    {
                        isValidExcel = false;
                    }
                    if (isValidExcel)
                    {
                        System.Data.DataTable insertDt = dt.Clone();
                        insertDt.Columns.Remove("REMARKS");
                        System.Data.DataTable displayDt = dt.Clone();
                        int isValid = 0;
                        int rowvalidCnt = 0;
                        int rowInvalidCnt = 0;
                        string str = "";
                        CultureInfo cul = new CultureInfo("ru-RU");
                        DataRow insertRow;
                        DataRow displayRow;
                        DateTime date;
                        string remark;
                        string[] regArr = new string[4];
                        foreach (DataRow grow in ExcelDt.Rows)
                        {
                            remark = "";
                            #region FieldCheck
                            str = Convert.ToString(grow[0]);
                            if (str.Length < 1)
                            {
                                remark += "Invalid Consignment No,";
                                isValid = 2;
                            }
                            else if (str.Length > 30)
                            {
                                str = str.Substring(0, 30);
                            }
                            regArr[0] = str;
                            str = Convert.ToString(grow[1]);
                            if (str.Length > 5)
                            {
                                if (DateTime.TryParse(str, cul, DateTimeStyles.None, out date))
                                {
                                    str = date.ToString();
                                }
                                else
                                {
                                    remark += "Invalid Date,";
                                    isValid = 2;
                                }
                            }
                            else
                            {
                                remark += "Invalid Date,";
                                isValid = 2;
                            }
                            regArr[1] = str;
                            str = Convert.ToString(grow[2]);
                            if (str.Length < 2)
                            {
                                remark += "Invalid Serving Station Name, ";
                                isValid = 2;
                            }
                            else if (str.Length > 30)
                            {
                                str = str.Substring(0, 30);
                            }
                            regArr[2] = str;
                            str = Convert.ToString(grow[3]);
                            if (str.Length < 2)
                            {
                                remark += "Invalid Status, ";
                                isValid = 2;
                            }
                            else if (str.Length > 30)
                            {
                                str = str.Substring(0, 30);
                            }
                            regArr[3] = str;
                            #endregion FieldCheck
                            if (isValid == 0)
                            {
                                rowvalidCnt++;
                                insertRow = insertDt.NewRow();
                                displayRow = displayDt.NewRow();
                                for (int x = 0; x < 4; x++)
                                {
                                    insertRow[x] = regArr[x];
                                    displayRow[x] = regArr[x];
                                }
                                displayRow[4] = "The Row Data has been Imported. ";
                                insertDt.Rows.Add(insertRow);
                                displayDt.Rows.Add(displayRow);
                            }
                            else if (isValid == 2)
                            {
                                displayRow = displayDt.NewRow();
                                for (int x = 0; x < 4; x++)
                                {
                                    displayRow[x] = regArr[x];
                                }
                                displayRow[4] = "Data has been discarded, " + remark.Trim().Trim(',') + ".";
                                displayDt.Rows.Add(displayRow);
                                rowInvalidCnt++;
                            }
                            isValid = 0;
                        }
                        insertDt.Columns.Add("ENTRYBY");
                        insertDt.Columns.Add("ENTRYON");
                        insertDt.Columns.Add("ENTITYCODE");
                        insertDt.Columns.Add("COURIERID");
                        foreach (DataRow row in insertDt.Rows)
                        {
                            row["ENTRYBY"] = Convert.ToString(Session["userid"]);
                            row["ENTRYON"] = DateTime.Now.ToString();
                            row["ENTITYCODE"] = Convert.ToString(Session["entitycode"]);
                            row["COURIERID"] = DdlCourier.SelectedItem.Value;
                        }
                        string updateQry = "SELECT CONSIGNMENTNO,SERV_STATION,COURIERDATE,STATUS,ENTRYBY,ENTRYON,ENTITYCODE,COURIERID FROM COURIER_STATUSMANAGE";
                        OleDbDataAdapter da = new OleDbDataAdapter(updateQry, conn);
                        OleDbCommandBuilder builder = new OleDbCommandBuilder(da);
                        da.Update(insertDt);
                        sql = "INSERT INTO COURIER_UPLOADEXCEL(COURIERID,ENTITYCODE,FILENAME,UPLOADTIME,UPLOADEDBY) VALUES(?,?,?,SYSDATE,?)";
                        OleDbCommand cmd = new OleDbCommand(sql, conn);
                        cmd.Parameters.AddWithValue("courierid", DdlCourier.SelectedItem.Value);
                        cmd.Parameters.AddWithValue("ENTITYCODE", entitycode);
                        cmd.Parameters.AddWithValue("FILENAME", filename);
                        cmd.Parameters.AddWithValue("uploadedby", Convert.ToString(Session["userid"]));
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        conn.Close();
                        builder.Dispose();
                        da.Dispose();
                        FillUploadedFiles();
                        if (displayDt.Rows.Count > 0)
                        {
                            GridExcel.DataSource = displayDt;
                            GridExcel.DataBind();
                            string cachekey = "ExcelData_" + Session.SessionID;
                            Cache.Insert(cachekey, displayDt, null, DateTime.MaxValue, TimeSpan.FromSeconds(cachexp));
                            isgvupdated = false;
                            Lblmsg.Text = "Excel Data  has been Imported successfully ...Data is displayed below !!";
                        }
                    }
                    else
                    {
                        Lblmsg.Text = "Excel File Does not match the defined Template !!";
                    }
                }
                else
                {
                    Lblmsg.Text = "Excel File Does not Contain Any Data !!";
                }

            }
            else
            {
                Lblmsg.Text = "Excel File Does Not Exist !!";
            }
        }
      
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }

            if (isgvupdated)
            {
                GridExcel.Dispose();
                GridExcel.DataSource = "";
                GridExcel.DataBind();
            }
            else
            {
                UpdateStatus();
            }
        }
    }

    private void UpdateStatus()
    {
        System.Data.DataTable dt = new System.Data.DataTable();
        string entitycode = Convert.ToString(Session["entitycode"]);
        OleDbDataAdapter dataAdapter = null;
        string sql = "SELECT STATUS,ab.CONSIGNMENTNO,ab.COURIERDATE FROM(SELECT DISTINCT(CONSIGNMENTNO)CONSIGNMENTNO,MAX(COURIERDATE) COURIERDATE FROM COURIER_STATUSMANAGE GROUP BY CONSIGNMENTNO) ab LEFT OUTER JOIN(SELECT (STATUS)STATUS,(CONSIGNMENTNO)CONSIGNMENTNO,(COURIERDATE) COURIERDATE FROM COURIER_STATUSMANAGE)bc ON(ab.CONSIGNMENTNO=bc.CONSIGNMENTNO AND ab.COURIERDATE=bc.COURIERDATE)";
        try
        {
            dataAdapter = new OleDbDataAdapter(sql, conn);

            dataAdapter.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow grow in dt.Rows)
                {
                    string courierid = DdlCourier.SelectedItem.Value;
                    string status = Convert.ToString(grow[0]);
                    string consignmentno = Convert.ToString(grow[1]);
                    string statusdt = Convert.ToString(grow[2]);
                    string update = "UPDATE COURIER_SENTITEMS SET status=?,statusdt = TO_DATE(?,'MM/DD/YYYY HH:MI:SS AM') WHERE consignmentno =? and courierid=? and entitycode=?";
                    OleDbCommand cmd = new OleDbCommand(update, conn);
                    cmd.Parameters.AddWithValue("STATUS", status);
                    cmd.Parameters.AddWithValue("STATUSDT", statusdt);
                    cmd.Parameters.AddWithValue("CONSIGNMENTNO", consignmentno);
                    cmd.Parameters.AddWithValue("courierid", courierid);
                    cmd.Parameters.AddWithValue("entitycode", entitycode);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    cmd.Dispose();
                    conn.Close();
                }
            }
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (dataAdapter != null)
            {
                dataAdapter.Dispose();

            }
        }
    }

    private void FillUploadedFiles()
    {
        string entitycode = Convert.ToString(Session["entitycode"]);
        OleDbDataAdapter adpt = null;
        try
        {
            string query = "SELECT a.*,b.couriername FROM COURIER_UPLOADEXCEL a,COURIER_COMPANY b WHERE a.courierid=b.courierid AND a.entitycode=? ORDER BY UPLOADTIME DESC";
            OleDbCommand cmd = new OleDbCommand(query, conn);
            cmd.Parameters.AddWithValue("ENTITYCODE", entitycode);
            adpt = new OleDbDataAdapter(cmd);
            System.Data.DataTable dt = new System.Data.DataTable();
            adpt.Fill(dt);
            GVUploadedFiles.DataSource = dt;
            GVUploadedFiles.DataBind();
            string Cachekey = "PatientRegExcelFiles_" + entitycode;
            Cache.Insert(Cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
            cmd.Dispose();
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (adpt != null)
            {
                adpt.Dispose();

            }

        }
    }

    #endregion

}

