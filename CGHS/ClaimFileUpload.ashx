<%@ WebHandler Language="C#" Class="ClaimFileUpload" %>

using System;
using System.Web;
using System.Configuration;

public class ClaimFileUpload : IHttpHandler 
{

    public void ProcessRequest(HttpContext context)
    {
		UnZipFile objUnZipFile = new UnZipFile();   // Added by Karthi download / upload on  23-04-2014
        DownloadBAL fBAL = new DownloadBAL(); //added by Karthick on 15-12-2014 - file upload download
        HttpContext postedContext = HttpContext.Current;
        string refno = Convert.ToString(postedContext.Request.QueryString["refno"]);
        HttpFileCollection Files = postedContext.Request.Files;

        
        string fixedpath = fBAL.getUploadPath("CLAIMS");
        string path = "";
        string fname = "";

        try
        {
            if (Files.Count == 1)
            {
                HttpPostedFile file = Files[0];
                fname = file.FileName;
                //added by Karthi download / upload on  23-04-2014
                fname = objUnZipFile.ReplaceSpecialCharacters(fname);
				//added by Karthick on 25-06-2015 - file upload validation same file name
				string uploadtype = postedContext.Request.QueryString["uploadtype"] != null ? Convert.ToString(postedContext.Request.QueryString["uploadtype"]) + "_" : "";
                path = fixedpath + refno + "_1_" + uploadtype + fname;
                file.SaveAs(path);
            }
        }
        catch (HttpException ex)
        {
            uploadError(refno, ex.Message); 
        }
        catch (Exception ex)
        {
            uploadError(refno, ex.Message);
        }
    }

    private void uploadError(string refno, string error)
    {
        try
        {
            System.Data.SqlClient.SqlConnection sqlConn = new System.Data.SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings["sqlConn2"].ConnectionString);
            sqlConn.Open();
            string query = "insert into UPLOADERROR(MODULE,REFNO,ERROR) values('Claims',@refno,@error)";
            
            System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(query, sqlConn);            

            System.Data.SqlClient.SqlParameter refnoParameter = new System.Data.SqlClient.SqlParameter();
            refnoParameter.SqlDbType = System.Data.SqlDbType.NVarChar;
            refnoParameter.ParameterName = "refno";
            refnoParameter.Value = refno;

            System.Data.SqlClient.SqlParameter errorParameter = new System.Data.SqlClient.SqlParameter();
            errorParameter.SqlDbType = System.Data.SqlDbType.NVarChar;
            errorParameter.ParameterName = "error";
            errorParameter.Value = error;

            cmd.Parameters.Add(refnoParameter);
            cmd.Parameters.Add(errorParameter);

            cmd.ExecuteNonQuery();
            cmd.Dispose();
            sqlConn.Close();
            sqlConn.Dispose();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }  
    
    public bool IsReusable
    {
        get
        {
            return false;
        }
    }

}