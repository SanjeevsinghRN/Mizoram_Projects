using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class DownLoad_DownloadPdf : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string filePath = Request.QueryString["path"] == null ? "" : Convert.ToString(Request.QueryString["path"]);
        if (!IsPostBack)
        {
            if (Session["HTMLContent"] != null)
            {
                string htmlContent = Session["HTMLContent"].ToString();
                renderedHtml.InnerHtml = htmlContent;
            }
            else
            {
                renderedHtml.InnerHtml = "<p>No content available to display.</p>";
            }

            if (Session["PreauthFilePath"] != null && Convert.ToString(Session["PreauthFilePath"]).Length > 3)
            {
                filePath = Convert.ToString(Session["PreauthFilePath"]);
                Session["PreauthFilePath"] = null;
            }
            if (!string.IsNullOrEmpty(filePath) && File.Exists(filePath))
            {
                string extension = Path.GetExtension(filePath);
                Response.AddHeader("content-disposition", ";filename=\"" + new FileInfo(filePath).Name + "\"");
                Response.ContentType = ReturnExtension(extension);
                Response.TransmitFile(filePath);
                Response.Flush();
            }
        }
    }
    private string ReturnExtension(string fileExtension)
    {
        switch (fileExtension)
        {
            case ".JPEG":
            case ".JPG":
            case ".jpg":
            case ".jpeg":
                return "image/jpeg";
            case ".pdf":
            case ".PDF":
                return "application/pdf";
            case ".html":
            case ".htm":
                return "text/HTML";
            default:
                return "application/octet-stream";
        }
    }
}