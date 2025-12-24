using System;
using System.Web;
using System.Collections;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.Configuration;

public class ClaimFileUpload : IHttpHandler
{

    public void ProcessRequest(HttpContext context)
    {
        context.Response.ContentType = "text/plain";
        UnZipFile objUnZipFile = new UnZipFile();   // Added by Karthi download / upload on  23-04-2014
        DownloadBAL fBAL = new DownloadBAL(); //added by Karthick on 15-12-2014 - file upload download
        HttpContext postedContext = HttpContext.Current;
        string refno = Convert.ToString(postedContext.Request.QueryString["refno"]);
        HttpFileCollection Files = postedContext.Request.Files;

        string fixedpath = fBAL.getUploadPath("CLAIMS");
        string path = "";
        string fname = "";
        int index = 0;

        for (int i = 0; i < Files.Count; i++)
        {
            HttpPostedFile file = Files[i];
            fname = file.FileName;
            fname = objUnZipFile.ReplaceSpecialCharacters(fname);
            path = fixedpath + refno + "_" + fname;

            file.SaveAs(path);
        }

        context.Response.Write("OK");
    }

    public bool IsReusable
    {
        get
        {
            return false;
        }
    }

}

