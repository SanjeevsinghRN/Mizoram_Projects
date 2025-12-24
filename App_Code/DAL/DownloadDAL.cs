using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;
using System.Net;
using System.IO;
using System.Data.SqlClient;
/// <summary>
/// Summary description for DownloadDAL
/// </summary>
public class DownloadDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConn2"].ConnectionString);
    UnZipFile objUnZipFile = new UnZipFile();
    #endregion
	public DownloadDAL()
	{
		//
		// TODO: Add constructor logic here
		//
	}


    public DataTable getAllDownloadPath()
    {
        SqlDataAdapter da = null;
        SqlCommand cmd = null;
        DataTable dt = new DataTable();
        try
        {
            string strQry = "Select * from downloadPath order by 2, 1";
            cmd = new SqlCommand(strQry, conn1);
            da = new SqlDataAdapter(cmd);
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (da != null) { da.Dispose(); }
            if (cmd != null) { cmd.Dispose(); }
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    public string getUploadPath_sec_empan(string fileType)
    {
        SqlDataAdapter da = null;
        SqlCommand cmd = null;
        DataTable dt = new DataTable();
        DataTable dtP = new DataTable();
        string primaryPath = string.Empty;
        try
        {
            if (System.Web.HttpContext.Current.Application["AllDownloadPath"] != null)
            {
                dtP = (DataTable)System.Web.HttpContext.Current.Application["AllDownloadPath"];
            }
            //DataView dv = new DataView(dtP);
            DataView dvPrimary = new DataView(dtP);
            dvPrimary.RowFilter = "pathDesc='Path 2' and fileTypeId=2 and isActive='Y' and fileType='" + fileType + "'";
            if (dvPrimary.ToTable().Rows.Count > 0)
            {
                primaryPath = dvPrimary.ToTable().Rows[0]["filePath"].ToString();
            }

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (da != null) { da.Dispose(); }
            if (cmd != null) { cmd.Dispose(); }
        }
        return primaryPath;
    }

    public string getUploadPath(string fileType)
    {
        SqlDataAdapter da = null;
        SqlCommand cmd = null;
        DataTable dt = new DataTable();
        DataTable dtP = new DataTable();
        string primaryPath = string.Empty;
        try
        {
            //string strQry = "Select * from downloadPath where pathDesc='primary' and fileTypeId=1 and fileType=?";
            //cmd = new OleDbCommand(strQry, conn);
            //cmd.Parameters.AddWithValue("@fileType", fileType);
            //da = new OleDbDataAdapter(cmd);
            //da.Fill(dt);

            //string cachekey = "UPLOADPATH_" + fileType;
            //if (System.Web.HttpRuntime.Cache[cachekey] == null)
            //{
            //    string strQry = "Select * from downloadPath where pathDesc='primary' and fileTypeId=1 and fileType=?";
            //    cmd = new OleDbCommand(strQry, conn);
            //    cmd.Parameters.AddWithValue("@fileType", fileType);
            //    da = new OleDbDataAdapter(cmd);
            //    da.Fill(dtP);
            //    System.Web.HttpRuntime.Cache.Insert(cachekey, dtP, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            //}
            //if (System.Web.HttpRuntime.Cache[cachekey] != null)
            //{
            //    dt = (DataTable)System.Web.HttpRuntime.Cache[cachekey];
            //}

            //if (dt.Rows.Count > 0)
            //{
            //    primaryPath = dt.Rows[0]["filePath"].ToString();
            //}

            if (System.Web.HttpContext.Current.Application["AllDownloadPath"] != null)
            {
                dtP = (DataTable)System.Web.HttpContext.Current.Application["AllDownloadPath"];
            }
            //DataView dv = new DataView(dtP);
            DataView dvPrimary = new DataView(dtP);
            dvPrimary.RowFilter = "pathDesc='primary' and fileTypeId=1 and isActive='Y' and fileType='" + fileType + "'";
            if (dvPrimary.ToTable().Rows.Count > 0)
            {
                primaryPath = dvPrimary.ToTable().Rows[0]["filePath"].ToString();
            }

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (da != null) { da.Dispose(); }
            if (cmd != null) { cmd.Dispose(); }
        }
        return primaryPath;
    }

    //public System.IO.FileInfo downloadFiles(string fileType, string fileName)
    public byte[] downloadFiles(string fileType, string fileName)
    {
        SqlDataAdapter da = null;
        SqlCommand cmd = null;
        DataTable dt = new DataTable();
        DataTable dtP    = new DataTable();
        //System.IO.FileInfo outFile= null;
        byte[] outFile = null;
        try
        {

            //string cachekey = "DOWNLOADPATH_" + fileType;   
            //if (System.Web.HttpRuntime.Cache[cachekey] == null)
            //{
            //    string strQry = "Select * from downloadPath where fileType=? order by fileTypeId";
            //    cmd = new OleDbCommand(strQry, conn);
            //    cmd.Parameters.AddWithValue("@fileType", fileType);
            //    da = new OleDbDataAdapter(cmd);
            //    da.Fill(dtP);
            //    System.Web.HttpRuntime.Cache.Insert(cachekey, dtP, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            //}
            //if (System.Web.HttpRuntime.Cache[cachekey] != null)
            //{
            //    dt = (DataTable)System.Web.HttpRuntime.Cache[cachekey];
            //} 
            string getrefno = fileName.ToString().Substring(0, 1);             
            if (System.Web.HttpContext.Current.Application["AllDownloadPath"] != null)
            {
                dtP = (DataTable)System.Web.HttpContext.Current.Application["AllDownloadPath"];
            }
            if (!(fileType.Contains("CLAIMS") || fileType.Contains("PREAUTH")))
            {
                getrefno = "ALL";
            }
            //get primary path

            //string primaryPath= string.Empty;
            //DataView dvPrimary = new DataView(dtP);
            //dvPrimary.RowFilter = "pathDesc='primary' and fileTypeId=1 and fileType='" + fileType + "'";
            //if (dvPrimary.ToTable().Rows.Count > 0)
            //{
            //    primaryPath=dvPrimary.ToTable().Rows[0]["filePath"].ToString();
            //}

            DataView dv = new DataView(dtP);
            //dv.RowFilter = " fileType='" + fileType + "' and isActive='Y'  and (refnoprefix ='" + getrefno + "' or isnull(refnoprefix,'')='')";

            dv.RowFilter = " fileType='" + fileType + "' and isActive='Y'  ";
            //if (System.Web.HttpContext.Current.Application["CaseYear"].ToString().Equals(getrefno) || (!(fileType.Contains("CLAIMS") || fileType.Contains("PREAUTH"))))
            //{
            //    dv.Sort = "fileTypeId ";
            //}
            //else
            //{
            //    dv.Sort = "refnoprefix desc";
            //}

            dv.Sort = "fileTypeId ";

            dt = dv.ToTable();

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                string fixedpath = "D:\\Application\\Testing\\MIZORAM\\CMCHISTN_App\\Backup\\PREAUTH\\";//dt.Rows[i]["filePath"].ToString();
                string pathType = dt.Rows[i]["pathType"].ToString();
                string pingUrl = dt.Rows[i]["pingUrl"].ToString();
                if (pathType == "url")
                {
                    outFile = objUnZipFile.downloadFileFromUrl(fixedpath, fileName,  fileType, pingUrl);
                }
                else
                {
                    outFile = objUnZipFile.downloadFile(fixedpath, fileName, fileType);
                }
               
                if (outFile != null)
                {
                    break;
                }
            }

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (da != null) { da.Dispose(); }
            if (cmd != null) { cmd.Dispose(); }
        }
        return outFile;
    }


    public void UPLOADDOWNLOADCAPTURE(String REFNO, string fileType)
    {
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_UPLOAD_DOWNLOAD", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@REFNO", REFNO);
            cmd.Parameters.AddWithValue("@FILETYPE", fileType);
            conn1.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {

        }
        finally
        {
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
            if (cmd != null) cmd.Dispose();
        }
    }
    public string downloadConsolidatedFiles(string fileType, string fileName, string TempPath)
    {
        SqlDataAdapter da = null;
        SqlCommand cmd = null;
        DataTable dt = new DataTable();
        DataTable dtP = new DataTable();
        string outFile = string.Empty;
        //byte[] outFile = null;
        try
        {
            //string strQry = "Select * from downloadPath where fileType=? order by fileTypeId";
            //cmd = new OleDbCommand(strQry, conn);
            //cmd.Parameters.AddWithValue("@fileType", fileType);
            //da = new OleDbDataAdapter(cmd);
            //da.Fill(dt);

            //string cachekey = "DOWNLOADPATH_" + fileType;
            //if (System.Web.HttpRuntime.Cache[cachekey] == null)
            //{
            //    string strQry = "Select * from downloadPath where fileType=? order by fileTypeId";
            //    cmd = new OleDbCommand(strQry, conn);
            //    cmd.Parameters.AddWithValue("@fileType", fileType);
            //    da = new OleDbDataAdapter(cmd);
            //    da.Fill(dtP);
            //    System.Web.HttpRuntime.Cache.Insert(cachekey, dtP, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            //}
            //if (System.Web.HttpRuntime.Cache[cachekey] != null)
            //{
            //    dt = (DataTable)System.Web.HttpRuntime.Cache[cachekey];
            //}

            //string primaryPath = getUploadPath(fileType);
            string getrefno = fileName.ToString().Substring(0, 2);
            if (System.Web.HttpContext.Current.Application["AllDownloadPath"] != null)
            {
                dtP = (DataTable)System.Web.HttpContext.Current.Application["AllDownloadPath"];
            }
            if (!(fileType.Contains("CLAIMS") || fileType.Contains("PREAUTH")))
            {
                getrefno = "ALL";
            }
            DataView dv = new DataView(dtP);
            dv.RowFilter = " fileType='" + fileType + "'and isActive='Y'";
            //dv.RowFilter = " fileType='" + fileType + "'and isActive='Y' and (refnoprefix ='" + getrefno + "' or isnull(refnoprefix,'')='')";
            //if (fileType == "PREAUTH" && getrefno != "K")
            //{
            //    dv.RowFilter = " fileType='" + fileType + "' and pathDesc='Primary' and isActive='Y' and (refnoprefix ='" + getrefno + "' or isnull(refnoprefix,'')='')";
            //    dv.Sort = "fileTypeId asc";
            //}
            //if (fileType == "CLAIMS" && getrefno != "K")
            //{
            //    dv.RowFilter = " fileType='" + fileType + "' and pathDesc='Primary' and isActive='Y' and (refnoprefix ='" + getrefno + "' or isnull(refnoprefix,'')='')";
            //    dv.Sort = "fileTypeId asc";
            //}
            //if (fileType == "OPPREAUTH" && getrefno != "K")
            //{
            //    dv.RowFilter = " fileType='" + fileType + "' and pathDesc='Primary' and isActive='Y' and (refnoprefix ='" + getrefno + "' or isnull(refnoprefix,'')='')";
            //    dv.Sort = "fileTypeId asc";
            //}
            //if (fileType == "OPCLAIMS" && getrefno != "K")
            //{
            //    dv.RowFilter = " fileType='" + fileType + "' and pathDesc='Primary' and isActive='Y' and (refnoprefix ='" + getrefno + "' or isnull(refnoprefix,'')='')";
            //    dv.Sort = "fileTypeId asc";
            //}        

            //if (System.Web.HttpContext.Current.Application["CaseYear"].ToString().Equals(getrefno) || (!(fileType.Contains("CLAIMS") || fileType.Contains("PREAUTH"))))
            //{
            //    dv.Sort = "fileTypeId ";
            //}
            //else
            //{
            //    dv.Sort = "refnoprefix desc";
            //}
            dv.Sort = "pathType asc";

            dt = dv.ToTable();

            //get primary path
            //string primaryPath = string.Empty;
            //DataView dvPrimary = new DataView(dtP);
            //dvPrimary.RowFilter = "pathDesc='primary' and fileTypeId=1 and fileType='" + fileType + "'";
            //if (dvPrimary.ToTable().Rows.Count > 0)
            //{
            //    primaryPath = dvPrimary.ToTable().Rows[0]["filePath"].ToString();
            //}

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                string fixedpath = "D:\\Application\\Testing\\MIZORAM\\CMCHISTN_App\\Backup\\PREAUTH\\"; //dt.Rows[i]["filePath"].ToString();
                string pathType = dt.Rows[i]["pathType"].ToString();
                string pingUrl = dt.Rows[i]["pingUrl"].ToString();
                if (pathType == "url")
                {
                    outFile = objUnZipFile.downloadConsolidatedFileFromUrl(fixedpath, fileName, TempPath, fileType, pingUrl);
                }
                else
                {
                    outFile = objUnZipFile.downloadConsolidatedFile(fixedpath, fileName, fileType);
                }

                if(!(string.IsNullOrEmpty(outFile)))
                {
                    break;
                }
            }

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (da != null) { da.Dispose(); }
            if (cmd != null) { cmd.Dispose(); }
        }
        return outFile;
    }

    public string downloadFileFromEntry(System.Web.HttpResponse response, string module, string Filename)
    {
        string msg = "The server is busy. Please download the file after sometime.";
        byte[] returnFile = downloadFiles(module, Filename);
        if (returnFile != null)
        {
            string result = System.Text.Encoding.ASCII.GetString(returnFile);
            if (result.Equals("FileServerDown"))
            {
                msg = "The server is busy. Please download the file after sometime.";
            }
            else
            {
                response.Clear();
                response.AddHeader("Content-Disposition", "attachment; filename=" + Filename);
                response.AddHeader("Content-Length", returnFile.Length.ToString());
                response.ContentType = "application/octet-stream";
                response.BinaryWrite(returnFile);
                response.End();
                msg = "downloaded";
            }
        }
        else
        {
            msg = "This file does not exist.";
        }

        return msg;
    }

    public DataTable GetInvestigationDocumentSetting(string entitycode, string module, string userrole, string procedure, string filetype,string refno)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            cmd = new SqlCommand("USP_INVESTIGATION_DOCUMENT_SETTING", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ENTITYCODE", entitycode);
            cmd.Parameters.AddWithValue("@MODULE", module);
            cmd.Parameters.AddWithValue("@USERROLE", userrole);
            cmd.Parameters.AddWithValue("@PROCEDURENAME", procedure);
            cmd.Parameters.AddWithValue("@FILETYPE", filetype);
            cmd.Parameters.AddWithValue("@REFNO", refno);

            cmd.CommandTimeout = 1000;
            da = new SqlDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (da != null) da.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }
}
