using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using PdfSharp.Pdf;
using PdfSharp.Drawing;
using PdfSharp.Pdf.IO;
using ICSharpCode.SharpZipLib.Zip;
using System.IO;

public partial class LabSync_AutoExpandedMIS : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    HelperBAL ObjHelperBAL = null;
    Service ObjConsolidateMIS = new Service();
    #endregion

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            string Servername = "";
            if (!IsPostBack)
            {
                ObjHelperBAL = new HelperBAL();

                DateTime dt1 = Convert.ToDateTime("01/11/2012");
                DateTime dt2 = Convert.ToDateTime("01/10/2013");

                int yearDiff = DateTime.Compare(dt2, dt1);
                string[] fPath = new string[(yearDiff + 1) * 2];
                string StrFilePath = ConfigurationManager.AppSettings["EXPMISFILE"] + "\\";
                int j = 0;
                for (int i = 0; i <= yearDiff; i++)
                {
                    dt1 = dt1.AddYears(i);
                    dt2 = dt2.AddYears(i);
                    fPath[j] = ObjConsolidateMIS.PolicyYearExpandedMIS(dt1, dt2, "PREAUTH", "T_18193");
                    fPath[j + 1] = ObjConsolidateMIS.PolicyYearExpandedMIS(dt1, dt2, "CLAIMS", "T_18193");
                    j += 2;
                }
                CreateZipFile("T_18193", fPath);
            }
        }
        catch (Exception Ex)
        {
            Lblmsg.Text = "There seems to be network problem !!" + Ex.ToString();
            if (Ex.ToString().Length > 5)
            {
                ObjHelperBAL.EmailGenerator("nithya.k@remedinet.com", "", "Error In Expanded Mis ", Ex.ToString());//need to change id
            }
        }
        finally
        {
            Response.Write("<script>window.open('','_self');window.close()</script>");
        }
        
    }

    protected void CreateZipFile(string entitycode, string[] filenames)
    {
        string StrFilePath1 = ConfigurationManager.AppSettings["EXPMISFILE"] + "\\";
        string StrZipFiles = ConfigurationManager.AppSettings["EXPMISFILEZIP"] + "\\";

        int TrimLength = (Directory.GetParent(StrFilePath1)).ToString().Length;

        string foldername = DateTime.Now.ToString("dd-MM-yyyy");

        //+ "_File.zip";
        Array.Sort(filenames, StringComparer.InvariantCulture); 
        StrZipFiles += foldername;

        if (File.Exists(StrZipFiles))
        {
            File.Delete(StrZipFiles);
        }
        System.IO.Directory.CreateDirectory(StrZipFiles);

        string[] filesPath = Directory.GetFiles(StrFilePath1);
        
        //StrZipFiles = StrZipFiles + "\\" + foldername;
        //ZipOutputStream s = null;
        int i = 0;
        foreach (string filename in filesPath)
        {
            StrZipFiles = StrZipFiles + "\\" + filenames[i] + ".zip";
            ZipOutputStream s = new ZipOutputStream(File.Create(StrZipFiles));

            FileStream fs = File.OpenRead(filename);
            byte[] buffer = new byte[fs.Length];
            fs.Read(buffer, 0, buffer.Length);

            ZipEntry entry = new ZipEntry(filename.Remove(0, TrimLength));
            s.PutNextEntry(entry);
            s.Write(buffer, 0, buffer.Length);
            fs.Close();
            s.SetLevel(5);
            s.Finish();
            s.Close();
            i++;
            StrZipFiles = ConfigurationManager.AppSettings["EXPMISFILEZIP"] + "\\" + foldername;
        }
        //s.SetLevel(5);
        //s.Finish();
        //s.Close();
        string targetPath = ConfigurationManager.AppSettings["FTP"] + "\\"+foldername;
        //StrZipFiles = StrZipFiles  + "\\";

        DirectoryInfo src = new DirectoryInfo(StrZipFiles);
        DirectoryInfo dest = new DirectoryInfo(targetPath);
        CopyDirectory(src, dest, targetPath);
    }

    static void CopyDirectory(DirectoryInfo source, DirectoryInfo destination,string targetPath)
    {
        if (destination.Exists)
        {
            string[] strFile = Directory.GetFiles(targetPath);
            foreach (string strfiles in strFile)
            {
                FileInfo f = new FileInfo(strfiles);
                f.Delete();
            }
        }
        if (!destination.Exists)
        {
            destination.Create();
        }

        // Copy all files.
        FileInfo[] files = source.GetFiles();
        foreach (FileInfo file in files)
        {
            file.CopyTo(Path.Combine(destination.FullName,
                file.Name));
        }

        // Process subdirectories.
        DirectoryInfo[] dirs = source.GetDirectories();
        foreach (DirectoryInfo dir in dirs)
        {
            // Get destination directory.
            string destinationDir = Path.Combine(destination.FullName, dir.Name);

            // Call CopyDirectory() recursively.
            CopyDirectory(dir, new DirectoryInfo(destinationDir), targetPath);
        }
    }

}
