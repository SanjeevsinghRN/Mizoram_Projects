using System;
using System.Data;
using System.IO;
using System.Web;
public partial class Download_eKycFile : System.Web.UI.Page
{
    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            string fileName = Request.QueryString["filename"];
            string filePath = Request.QueryString["filepath"];
            string viewMode = Request.QueryString["viewmode"];
            if (string.IsNullOrEmpty(filePath)) return;


            string finalPath = GetValidFilePath(filePath);
            if (File.Exists(finalPath))
            {
                Response.Clear();
                
                if (viewMode.ToLower() == "download")
                {
                    Response.ContentType = "application/octet-stream";
                    Response.AppendHeader("Content-Disposition", "attachment; filename=" + fileName);
                }
                else if (viewMode.ToLower() == "view")
                {
                    Response.ContentType = GetContentType(fileName);
                    Response.AppendHeader("Content-Disposition", "inline; filename=" + fileName);
                }
                Response.TransmitFile(finalPath);
                Response.End();
            }
            else
            {
                //Response.Write("File not found.");
            }
        }
        catch (HttpException ex)
        {
            
        }
        catch (Exception ex)
        {
            
        }

    }
    private string GetContentType(string fileName)
    {
        string extension = Path.GetExtension(fileName).ToLower();

        switch (extension)
        {
            case ".pdf":
                return "application/pdf";
            case ".jpg":
            case ".jpeg":
                return "image/jpeg";
            case ".png":
                return "image/png";
            case ".gif":
                return "image/gif";
            case ".txt":
                return "text/plain";
            case ".doc":
                return "application/msword";
            case ".docx":
                return "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
            case ".xls":
                return "application/vnd.ms-excel";
            case ".xlsx":
                return "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            default:
                return "application/octet-stream"; // default to force download if unknown
        }
    }
    static string GetValidFilePath(string path)
    {
        if (File.Exists(path))
        {
            return path;
        }

        // Insert "TEMP" between the base folder and the file name
        string directory = Path.GetDirectoryName(path);
        string fileName = Path.GetFileName(path);

        // Add TEMP to the directory
        string tempDirectory = Path.Combine(directory, "TEMP");

        // Rebuild path with TEMP directory
        string tempPath = Path.Combine(tempDirectory, fileName);

        // Check if file exists in TEMP path
        if (File.Exists(tempPath))
        {
            return tempPath;
        }

        // If not found in either location, return original (or you could return null or throw an error)
        return path;
    }

    #endregion


}
