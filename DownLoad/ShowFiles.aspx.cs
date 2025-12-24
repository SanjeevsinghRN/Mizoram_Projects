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
using System.IO;
//using RN.Common;
//using RN.Model;

public partial class DownLoad_ShowFiles : System.Web.UI.Page
{
    //Common1 com = new Common1();
    //protected string OldFilesDrive
    //{
    //    get
    //    {

    //        return ConfigurationManager.AppSettings[ConfigConstants.OldFilesDriveKey];
    //    }
    //}

    //protected string ClaimsDocPath
    //{
    //    get
    //    {
    //        return ConfigurationManager.AppSettings[ConfigConstants.ClaimsDocPathKey];
    //    }

    //}


    //string PreauthfilePath = ConfigurationManager.AppSettings["PreAuthFilesLocation"].ToString();
    //string PreAuthFilesLocation_A = ConfigurationManager.AppSettings["PreAuthFilesLocation_A"].ToString();

    protected void Page_Load(object sender, EventArgs e)
    {
        int Is_NewFileDownload = 0;
        string filename = Convert.ToString(Request.QueryString["name"]);
        string type = Convert.ToString(Request.QueryString["type"]);

        //string filepath = "";
        //#6  bugid:6617
        string filePath = Request.QueryString["path"] == null ? "" : Convert.ToString(HttpUtility.UrlDecode(Request.QueryString["path"]));
        //filepath = filePath;
        //if (Session["PreauthFilePath"] != null && Convert.ToString(Session["PreauthFilePath"]).Length > 3)
        //{
        //    filePath = Convert.ToString(Session["PreauthFilePath"]);
        //    Session["PreauthFilePath"] = null;
        //}
        ReadFile(filePath);
    }
    protected void ReadFile(string path)
    {
        if (!string.IsNullOrEmpty(path))
        {
            string filepath = path;
            FileInfo file = new FileInfo(filepath);
            if (file.Exists)
            {
                // Clear the content of the response
                Response.ClearContent();

                // LINE1: Add the file name and attachment, which will force the open/cance/save dialog to show, to the header
                Response.AddHeader("Content-Disposition", "inline; filename=" + file.Name);


                // Add the file size into the response header
                Response.AddHeader("Content-Length", file.Length.ToString());

                // Set the ContentType
                Response.ContentType = ReturnExtension(file.Extension.ToLower());

                // Write the file into the response (TransmitFile is for ASP.NET 2.0. In ASP.NET 1.1 you have to use WriteFile instead)
                Response.TransmitFile(file.FullName);
                // Response.End();
                Response.Flush();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Call JS", "javascript:alert('This file does not exist. !!');window.close();", true);
            }
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Call JS", "javascript:alert('This file does not exist. !!');window.close();", true);
        }

    }

    private string ReturnExtension(string fileExtension)
    {
        switch (fileExtension)
        {
            case ".htm":
            case ".html":
            case ".log":
                return "text/HTML";
            case ".txt":
                return "text/plain";
            case ".docx":
                return "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
            case ".doc":
                return "application/msword";
            case ".tiff":
            case ".tif":
                return "image/tiff";
            case ".asf":
                return "video/x-ms-asf";
            case ".avi":
                return "video/avi";
            case ".zip":
                return "application/zip";
            case ".xls":
            case ".csv":
                return "application/vnd.ms-excel";
            case ".gif":
                return "image/gif";
            case ".jpg":
            case "jpeg":
                return "image/jpeg";
            case ".bmp":
                return "image/bmp";
            case ".wav":
                return "audio/wav";
            case ".mp3":
                return "audio/mpeg3";
            case ".mpg":
            case "mpeg":
                return "video/mpeg";
            case ".rtf":
                return "application/rtf";
            case ".asp":
                return "text/asp";
            case ".pdf":
                return "application/pdf";
            case ".fdf":
                return "application/vnd.fdf";
            case ".ppt":
                return "application/mspowerpoint";
            case ".dwg":
                return "image/vnd.dwg";
            case ".msg":
                return "application/msoutlook";
            case ".xml":
            case ".sdxl":
                return "application/xml";
            case ".xdp":
                return "application/vnd.adobe.xdp+xml";
            default:
                return "application/octet-stream";
        }

    }
    private void ShowAlertMessage(string message)
    {
        ScriptManager.RegisterStartupScript(this, this.GetType(), "Alert", "javascript:alert('" + message + "');", true);
    }
}
