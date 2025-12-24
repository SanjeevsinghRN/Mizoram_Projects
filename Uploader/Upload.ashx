<%@ WebHandler Language="C#" Class="Upload" %>

using System;
using System.Web;
using System.Configuration;
using System.Web.SessionState;

public class Upload : IHttpHandler, IReadOnlySessionState
{
      
    public void ProcessRequest (HttpContext context)
    {

        context.Response.ContentType = "text/plain";
        //context.Response.Write("Hello World");

        HttpContext postedContext = HttpContext.Current;

       // string entitycode = Convert.ToString(postedContext.Session["entitycode"]);
        string refno = Convert.ToString(postedContext.Request.QueryString["refno"]);
        //context.Response.Write("refno");
        
        HttpFileCollection Files = postedContext.Request.Files;

        //string fixedpath = ConfigurationManager.AppSettings["ClaimFilesLocation"] + "\\";
        string fixedpath = "I:\\UPLOADER\\";
        
        string path = "";
        string fname = "";
        
        for (int i = 0; i < Files.Count; i++)
        {
            HttpPostedFile file = Files[i];
            fname = file.FileName;
            path = fixedpath + refno + "_" + fname;

            file.SaveAs(path);
        }
       
    }
    
    public bool IsReusable {
        get {
            return false;
        }
    }

}