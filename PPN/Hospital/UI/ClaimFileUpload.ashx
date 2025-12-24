<%@ WebHandler Language="C#" Class="ClaimFileUpload" %>

using System;
using System.Web;
using System.Configuration;

public class ClaimFileUpload : IHttpHandler 
{
    DownloadBAL fBAL = new DownloadBAL(); //added by Karthick on 15-12-2014 - file upload download
    UnZipFile objUnZipFile = new UnZipFile();
    public void ProcessRequest(HttpContext context)
    {
            
        HttpContext postedContext = HttpContext.Current;
        string refno = Convert.ToString(postedContext.Request.QueryString["refno"]);
        HttpFileCollection Files = postedContext.Request.Files;

        string fixedpath = fBAL.getUploadPath("CLAIMS"); //added by Karthick on 15-12-2014 - file upload download
        string path = "";
        string fname = "";
       
        if (Files.Count==1)
        {
            HttpPostedFile file = Files[0];
            fname = file.FileName;
            //if (fname.Contains("&"))
            //{
            //    fname = fname.Replace("&", "_");
            //}
            fname = objUnZipFile.ReplaceSpecialCharacters(fname);
            path = fixedpath + refno + "_" + fname;

            file.SaveAs(path);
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