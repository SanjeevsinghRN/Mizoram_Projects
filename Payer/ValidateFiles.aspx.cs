using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Globalization;
using System.Data.SqlClient;
using ICSharpCode.SharpZipLib.Zip;
using iTextSharp.text;
using System.Text.RegularExpressions;
using System.IO;
 
public partial class Payer_ValidateFiles : System.Web.UI.Page
{
    //UnZipFile objUnZipFile = new UnZipFile();
    //DownloadBAL fBAL = new DownloadBAL(); //added by Karthick on 6-11-2014 - file upload download 
    string entitycode = "";
    int CacheExp = 5;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] == null)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('../hConnect/LoginPPN.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
        }
        else
        {
            string dd = Session["userRole"].ToString().Trim();
            if (!Session["userRole"].ToString().Trim().Equals("Viewer"))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('../hConnect/LoginPPN.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
            }
        }
        
    }
    protected void BTNMIS_Click(object sender, EventArgs e)
    {     
        //entitycode = "T_18193";
         
        Lblmsg.Text = "";
        MisGridView.DataSource = null;
        MisGridView.DataBind();

        string entitycode = Session["entitycode"].ToString();
        DataTable gdt = null;
        try
        {

            string requestType = RequestTypeDDL.SelectedItem.Text.ToString();
            if (txtFromDate.Value.Trim().Length == 10 && txtToDate.Value.Trim().Length == 10)
            {


                gdt = GetMissingMIS(requestType, entitycode, txtFromDate.Value.ToString(), txtToDate.Value.ToString());
                if (gdt.Rows.Count < 1)
                {
                    Lblmsg.Text = "There is no data to display !!"; ;
                }

                ViewState["Exceldt"] = gdt;

                MisGridView.DataSource = gdt;
                MisGridView.DataBind();
            }
            else
            {
                Lblmsg.Text = "Please Select the Date";
            }

        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
        finally
        {
            if (gdt != null) gdt.Dispose();
        }
    }

    public DataTable GetMissingMIS(string requestType, string entitycode, string fromDate, string endDate)
    {
        DataTable dt = null; ;
        try
        {
           
            dt = GetMissingMIS1(requestType, entitycode, fromDate, endDate);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }
    public DataTable GetMissingMIS1(string requestType, string entitycode, string fromDate, string toDate)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = new DataTable();
        DataTable dt1 = new DataTable();
        try
        {
            string spName = string.Empty;
            if (requestType.ToLower() == "preauth")
                spName = "SP_FileValidation_PreAuth";
            else if (requestType.ToLower() == "claims")
                spName = "SP_FileValidation_Claims";
            else if (requestType.ToLower() == "opclaims")
                spName = "SP_FileValidation_OPClaims";
            else
                spName = "SP_FileValidation_PreAuth";


            using (SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConn2"].ConnectionString))
            {
                conn1.Open();

                cmd = new SqlCommand(spName, conn1);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 2000;
                cmd.Parameters.AddWithValue("@entityCode", entitycode);

                if (fromDate.Length > 0 && toDate.Length > 0)
                {
                    DateTime startDate, endDate;
                    CultureInfo cul = new CultureInfo("ru-RU");
                    if (DateTime.TryParse(fromDate, cul, DateTimeStyles.None, out startDate) && DateTime.TryParse(toDate, cul, DateTimeStyles.None, out endDate))
                    {
                        cmd.Parameters.AddWithValue("@fromDate", startDate.ToString("MM/dd/yyyy"));
                        cmd.Parameters.AddWithValue("@toDate", endDate.ToString("MM/dd/yyyy"));
                    }
                }

                da = new SqlDataAdapter(cmd);
                dt = new DataTable();
                DataSet ds = new DataSet();
                da.Fill(ds);
                dt = ds.Tables[0];

                //for (int i = 0; i < dt.Rows.Count; i++)
                //{
                //    string filename = dt.Rows[i]["FileNames"].ToString();
                //    //string requestType = RequestTypeDDL.SelectedItem.Text.ToString().Trim().ToUpper();
                //    System.IO.FileInfo outFile = downloadFiles(requestType.Trim().ToUpper(), filename);                   
                    
                //    if (outFile != null)
                //    {
                //        dt.Rows[i].Delete();
                //    }
                //}
               
               

            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (da != null) da.Dispose();
            
        }
        return dt;


    }
    //public System.IO.FileInfo downloadFiles(string fileType, string fileName)
    //{
    //    System.IO.FileInfo outFile;
    //    try
    //    {
    //        outFile = downloadFilesqry(fileType, fileName);
    //    }
    //    catch (Exception ex)
    //    {
    //        throw ex;
    //    }
    //    return outFile;

    //}
    //public System.IO.FileInfo downloadFilesqry(string fileType, string fileName)
    //{
    //    SqlDataAdapter da = null;
    //    SqlCommand cmd = null;
    //    DataTable dt = new DataTable();
    //    System.IO.FileInfo outFile = null;
    //    try
    //    {
    //        using (SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConn2"].ConnectionString))
    //        {
    //            string strQry = "Select * from downloadPath where fileType=@fileType order by fileTypeId";
    //            cmd = new SqlCommand(strQry, conn1);
    //            cmd.Parameters.AddWithValue("@fileType", fileType);
    //            da = new SqlDataAdapter(cmd);
    //            da.Fill(dt);

    //            for (int i = 0; i < dt.Rows.Count; i++)
    //            {
    //                string fixedpath = dt.Rows[i]["filePath"].ToString();
    //                outFile = downloadFile(fixedpath, fileName, fileType);

    //                if (outFile != null)
    //                {
    //                    break;
    //                }
    //            }
    //        }

    //    }
    //    catch (Exception ex)
    //    {
    //        throw ex;
    //    }
    //    finally
    //    {
    //        if (da != null) { da.Dispose(); }
    //        if (cmd != null) { cmd.Dispose(); }
    //    }
    //    return outFile;
    //}


    // Modified by Karthi download / upload on  23-04-2014
    public System.IO.FileInfo downloadFile(string fixedpath, string buff, string type)
    {
        //Added by Nithya on 28/02/2013 - implement secondarypath while downloading
        buff = buff.Replace("?", "_");
        buff = buff.Replace("amp;", "");
        string path = fixedpath + buff;
        String oldfilename = Regex.Replace(buff, "[&| |']", "_");
        String dcoldfilename = Regex.Replace(buff, "[&|']", "_");
        buff = Regex.Replace(buff, "[$|&| |'|,|(|)]", "_");
        if (File.Exists(path) && !File.Exists(fixedpath + buff))
        {
            try
            {
                File.Move(path, fixedpath + buff);
            }
            catch { }
        }
        System.IO.FileInfo file1 = new System.IO.FileInfo(path);  // Added by karthi  download / upload on  23-04-2014   No replacement        
        System.IO.FileInfo file = new System.IO.FileInfo(fixedpath + buff);  // replace with "[$|&| |'|,|(|)]"
        System.IO.FileInfo file2 = new System.IO.FileInfo(fixedpath + oldfilename);  // Added by karthi  download / upload on  19-05-2014
        System.IO.FileInfo file3 = new System.IO.FileInfo(fixedpath + dcoldfilename);  // Added by karthi  download / upload on  20-06-2014
        if (file.Exists) // check with replace "[$|&| |'|,|(|)]"
        {
            return file;
        }
        else if (file1.Exists)  // No replacement
        {
            return file1;
        }
        else if (file2.Exists) //replace only with "[&| |']"   19/05/2014
        {
            return file2;
        }
        else if (file3.Exists) //replace only with "[&|']"   20/06/2014
        {
            return file3;
        }
        else
        {
            System.IO.FileInfo outFile = getZippedFile(file, type);
            if (outFile == null)   // Added by karthi  download / upload on  23-04-2014
            {
                outFile = getZippedFile(file1, type);
            }
            if (outFile == null)
            {
                outFile = getZippedFile(file2, type);
            }
            if (outFile == null)
            {
                outFile = getZippedFile(file3, type);
            }
            return outFile;
        }
    }


    //Added By Raj Sharma on 30-Dec-2013 : Download zip/rar file
    public System.IO.FileInfo getZippedFile(System.IO.FileInfo file, string ModuleType)
    {
        System.IO.FileInfo outFile1 = null;
        try
        {
            string e = Path.GetExtension(file.ToString());//Get the file extension

            bool fileExist = false;

            /************Check zip file***********/
            string newfilename = file.ToString().Replace(e, ".zip");
            System.IO.FileInfo zipfile = new System.IO.FileInfo(newfilename);
            if (zipfile.Exists)
            {
                string tempPath = Path.GetTempPath();//Temp path
                if (ModuleType.Equals("PREAUTH"))
                {
                    tempPath = tempPath + @"\PREAUTH";
                }
                else if (ModuleType.Equals("CLAIMS"))
                {
                    tempPath = tempPath + @"\CLAIMS";
                }
                if (!Directory.Exists(tempPath))
                    Directory.CreateDirectory(tempPath);
                ////if (!Directory.Exists(zipfile.ToString()))
                ////    Directory.CreateDirectory(zipfile.ToString());

                FastZip fz = new FastZip();
                fz.ExtractZip(zipfile.ToString(), tempPath, "");

                string filename1 = file.Name;
                outFile1 = new System.IO.FileInfo(tempPath + @"\" + filename1);


                fileExist = true;
            }
            /*******************END*******************/

            newfilename = file.ToString().Replace(e, ".rar");
            System.IO.FileInfo rarfile = new System.IO.FileInfo(newfilename);
            if (rarfile.Exists)
            {
                string result = Path.GetTempPath();//Temp path

                if (ModuleType.Equals("PREAUTH"))
                {
                    result = result + @"\PREAUTH";
                }
                else if (ModuleType.Equals("CLAIMS"))
                {
                    result = result + @"\CLAIMS";
                }

                if (!Directory.Exists(result))
                    Directory.CreateDirectory(result);
                //if (!Directory.Exists(rarfile.ToString()))
                //   Directory.CreateDirectory(rarfile.ToString());

                System.Diagnostics.Process proc = new System.Diagnostics.Process();
                //System.IO.Directory.CreateDirectory(@"C:\temp");
                proc.StartInfo.FileName = @"C:\Program Files\WinRAR\Rar.EXE ";

                // proc.StartInfo.Arguments = @" x -y "+zipfile+" "+@"C:\temp\";

                proc.StartInfo.Arguments = @" x -y " + rarfile + " " + result;

                proc.StartInfo.WindowStyle = System.Diagnostics.ProcessWindowStyle.Hidden;

                proc.Start();

                proc.WaitForExit();

                string filename = file.Name;
                outFile1 = new System.IO.FileInfo(result + @"\" + filename);
                //Response.Clear();
                //Response.AddHeader("Content-Disposition", "attachment; filename=" + outFile1.Name);
                //Response.AddHeader("Content-Length", outFile1.Length.ToString());
                //Response.ContentType = "application/octet-stream";
                //Response.TransmitFile(outFile1.FullName);
                //Response.End();

                fileExist = true;
            }

            //if (!fileExist)
            //{

            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('This file does not exist. !!');", true);
            //}
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return outFile1;
    }


    public void getZippedFile(System.IO.FileInfo file, out string consolidated)
    {

        try
        {
            consolidated = "";
            string e = Path.GetExtension(file.ToString());//Get the file extension

            bool fileExist = false;

            /************Check zip file***********/
            string newfilename = file.ToString().Replace(e, ".zip");
            System.IO.FileInfo zipfile = new System.IO.FileInfo(newfilename);
            if (zipfile.Exists)
            {
                string tempPath = Path.GetTempPath();//Temp path

                if (!Directory.Exists(tempPath))
                    Directory.CreateDirectory(tempPath);


                FastZip fz = new FastZip();
                fz.ExtractZip(zipfile.ToString(), tempPath, "");

                string filename1 = file.Name;
                System.IO.FileInfo outFile1 = new System.IO.FileInfo(tempPath + filename1);
                consolidated = outFile1.ToString();
                fileExist = true;
            }
            /*******************END*******************/

            newfilename = file.ToString().Replace(e, ".rar");
            System.IO.FileInfo rarfile = new System.IO.FileInfo(newfilename);
            if (rarfile.Exists)
            {
                string result = Path.GetTempPath();//Temp path
                if (!Directory.Exists(result))
                    Directory.CreateDirectory(result);


                System.Diagnostics.Process proc = new System.Diagnostics.Process();

                proc.StartInfo.FileName = @"C:\Program Files\WinRAR\Rar.EXE ";

                // proc.StartInfo.Arguments = @" x -y "+zipfile+" "+@"C:\temp\";

                proc.StartInfo.Arguments = @" x -y " + rarfile + " " + result;

                proc.StartInfo.WindowStyle = System.Diagnostics.ProcessWindowStyle.Hidden;

                proc.Start();

                proc.WaitForExit();

                string filename = file.Name;
                System.IO.FileInfo outFile = new System.IO.FileInfo(result + filename);
                consolidated = outFile.ToString();


                fileExist = true;
            }


        }
        catch (Exception ex)
        {
            throw ex;
        }


    }


    protected void ExcelImageBtn_Click(object sender, EventArgs e)
    {
        //DataTable soDt = null;
        DataTable oDt = null;
        string requestType = RequestTypeDDL.SelectedItem.Text.ToString();
        string filnename = "MIS_" + requestType.Trim() + "_" + txtFromDate.Value.ToString().Trim() + "_to_" + txtToDate.Value.ToString().Trim() + ".xls";        
        //string entitytype  = "T_18193";
        string entitycode = Session["entitycode"].ToString();
        try
        {
            if (ViewState["Exceldt"] != null)
            {
                oDt = (DataTable)ViewState["Exceldt"];
                HelperBAL objHelperBAL = new HelperBAL();
                string strBody = objHelperBAL.DataTable2ExcelString(oDt);
                Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
                Response.AppendHeader("Content-disposition", "attachment; filename=" + filnename);
                Response.Write(strBody);
            }
            else
            {
                Lblmsg.Text = "Data not Found to Downnload.";
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }

        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. !!" + ex.ToString();

        }
        finally
        {
            if (oDt != null)
                oDt.Dispose();          
        }
    }
    protected void RequestTypeDDL_SelectedIndexChanged(object sender, EventArgs e)
    {
        Lblmsg.Text = "";
        MisGridView.DataSource = null;
        MisGridView.DataBind();
        //txtFromDate.Value = "";
        //txtToDate.Value = "";
        ViewState["Exceldt"] = null;
    }
    protected void MisGridView_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        DataTable dt = null;
        string entitycode = Session["entitycode"].ToString();
        try
        {          
            MisGridView.PageIndex = e.NewPageIndex;
            MisGridView.DataSource =  ViewState["Exceldt"];
            MisGridView.DataBind();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

}
