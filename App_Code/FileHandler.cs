using System;
using System.Web;
using System.IO;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;


public class FileHandler : IHttpHandler
{

    public void ProcessRequest(HttpContext context)
    {
        string strFileName = string.Empty;
        string strMode = string.Empty;
        string SaveLocationDir = "";
        SaveLocationDir = "C:\\BACKUP2\\EMPANELMENTDOC\\";
        
        if (context.Request.QueryString["FileName"] != null)
        {
            strFileName = context.Request.QueryString["FileName"];
            ReadFile(strFileName.Trim(), context);
        }
        else
        {
            string strResponse = "error";
            string strMIMEType = string.Empty;
            try
            {
                strFileName = Path.GetFileName(context.Request.Files[0].FileName);
                //string strExtension = Path.GetExtension(context.Request.Files[0].FileName).ToLower();
                SaveLocationDir = SaveLocationDir + strFileName;
                if (strFileName.Length > 2)
                {
                    context.Request.Files[0].SaveAs(SaveLocationDir);
                }

                strResponse = "success";
            }
            catch
            {

            }

            context.Response.ContentType = "text/plain";
            context.Response.Write(strResponse);
        }
    }

    public void UploadFile(byte[] bFile, string strMIMEType, string strFileName)
    {
        //using (SqlConnection sCon = new SqlConnection(ConfigurationManager.ConnectionStrings["DbCon"].ConnectionString))
        //{
        //    using (SqlCommand sCmd = new SqlCommand("usp_Media_upd", sCon))
        //    {
        //        sCmd.CommandType = CommandType.StoredProcedure;

        //        SqlParameter spFileName = sCmd.Parameters.AddWithValue("@i_FileName", SqlDbType.VarChar);
        //        spFileName.Value = strFileName;

        //        SqlParameter spMimeType = sCmd.Parameters.AddWithValue("@i_MIMEType", SqlDbType.VarChar);
        //        spMimeType.Value = strMIMEType;

        //        SqlParameter spFileBLOB = sCmd.Parameters.AddWithValue("@i_FileBLOB", SqlDbType.VarBinary);
        //        spFileBLOB.Value = bFile;
        //        sCon.Open();
        //        sCmd.ExecuteNonQuery();


        //    }
        //}

    }

    public void ReadFile(string fileName, HttpContext context)
    {
        //using (SqlConnection sCon = new SqlConnection(ConfigurationManager.ConnectionStrings["DbCon"].ConnectionString))
        //{
        //    using (SqlCommand sCmd = new SqlCommand("usp_Media_rd", sCon))
        //    {
        //        sCmd.CommandType = CommandType.StoredProcedure;
        //        SqlParameter spFileName = sCmd.Parameters.AddWithValue("@i_FileName", SqlDbType.VarChar);
        //        spFileName.Value = fileName;
        //        sCon.Open();
        //        using (SqlDataReader sReader = sCmd.ExecuteReader())
        //        {
        //            if (sReader.Read())
        //            {
        //                byte[] buffer;
        //                string mimeType;

        //                buffer = (byte[])sReader["File_BLOB"];
        //                mimeType = sReader["File_MIME_Type"].ToString();

        //                context.Response.ContentType = mimeType;

        //                //  Uncomment this if you want file as attachment
        //                //context.Response.AddHeader("content-disposition", "attachment; filename=" + strFileName);

        //                context.Response.BinaryWrite(buffer);
        //                context.Response.Flush();
        //                context.Response.Close();
        //            }
        //        }
        //    }
        //}
    }
    public bool IsReusable
    {
        get
        {
            return false;
        }
    }

}