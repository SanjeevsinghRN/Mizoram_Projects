<%@ WebHandler Language="C#" Class="FileHandler" %>

using System;
using System.IO;
using System.Web;

public class FileHandler : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        string fileName = context.Request.QueryString["file"];
        if (string.IsNullOrEmpty(fileName))
        {
            context.Response.StatusCode = 400;
            context.Response.Write("Invalid request");
            return;
        }

        string filePath = fileName;// Path.Combine(@"D:\pdftest\", fileName);

        if (File.Exists(filePath))
        {
            context.Response.ContentType = "application/pdf"; // Change based on file type
            context.Response.AddHeader("Content-Disposition", "inline; filename=" + fileName);
            context.Response.TransmitFile(filePath);
        }
       else
        {
            // Send JavaScript alert and close the tab if the file is not found
            context.Response.ContentType = "text/html";
            context.Response.StatusCode = 404;
            context.Response.Write("<html><body>");
            context.Response.Write("<script type='text/javascript'>");
            context.Response.Write("alert('File not found');");
            context.Response.Write("window.close();"); // Close the tab
            context.Response.Write("</script>");
            context.Response.Write("</body></html>");
        }
    }

    public bool IsReusable
    {
        get { return false; }
    }
}
