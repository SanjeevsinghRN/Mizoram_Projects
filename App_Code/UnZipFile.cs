using System;
using System.ComponentModel;
using System.Web;
using System.Web.UI;
using System.IO;
using ICSharpCode.SharpZipLib.Zip;
using iTextSharp.text;
using System.Text.RegularExpressions;
using System.Net;
using System.Collections.Generic;
using System.Net.NetworkInformation;

public class UnZipFile : System.Web.UI.Page
{
	public UnZipFile()
	{
		

	}
    // Added by Karthi download / upload on  23-04-2014
    public string ReplaceSpecialCharacters(string fname)
    {
        fname = fname.Replace("amp;", "");
        fname = Regex.Replace(fname, "[$|&| |'|,|(|)]", "_");
        return fname;
    }

    public bool CheckFileExtension(System.Web.UI.WebControls.FileUpload fuImage)
    {
        // DICTIONARY OF ALL IMAGE FILE HEADER
        Dictionary<string, byte[]> imageHeader = new Dictionary<string, byte[]>();
        imageHeader.Add("JPG", new byte[] { 0xFF, 0xD8, 0xFF, 0xE0 });
        imageHeader.Add("JPEG", new byte[] { 0xFF, 0xD8, 0xFF, 0xE0 });       
        //imageHeader.Add("GIF", new byte[] { 0x47, 0x49, 0x46, 0x38 });       
        imageHeader.Add("PDF", new byte[] { 0x25, 0x50, 0x44, 0x46 });

        //imageHeader.Add("BMP", new byte[] { 0x42, 0x4D });
        //imageHeader.Add("ICO", new byte[] { 0x00, 0x00, 0x01, 0x00 });
        //imageHeader.Add("PNG", new byte[] { 0x89, 0x50, 0x4E, 0x47 });
        //imageHeader.Add("TIF", new byte[] { 0x49, 0x49, 0x2A, 0x00 });
        //imageHeader.Add("TIFF", new byte[] { 0x49, 0x49, 0x2A, 0x00 });

        byte[] header;
        if (fuImage.HasFile)
        {
            // GET FILE EXTENSION
            string fileExt;
            fileExt = fuImage.FileName.Substring(fuImage.FileName.LastIndexOf('.') + 1).ToUpper();
            if (!(fileExt == "JPG" || fileExt == "JPEG" || fileExt == "PDF"))
            { return false; }

            // CUSTOM VALIDATION GOES HERE BASED ON FILE EXTENSION IF ANY

            byte[] tmp = imageHeader[fileExt];
            header = new byte[tmp.Length];

            // GET HEADER INFORMATION OF UPLOADED FILE
            fuImage.FileContent.Read(header, 0, header.Length);

            if (CompareArray(tmp, header))
            {
                // VALID HEADER INFORMATION 
                // CODE TO PROCESS FILE
                return true;
            }
            else
            {
                // INVALID HEADER INFORMATION
                return false;
            }
        }
        else
        {
            return false;
        }
    }

    public bool CheckVideoExtension(System.Web.UI.WebControls.FileUpload fuImage)
    {
        // DICTIONARY OF ALL IMAGE FILE HEADER
        Dictionary<string, byte[]> imageHeader = new Dictionary<string, byte[]>();
        imageHeader.Add("AVI", new byte[] { 0x52, 0x49, 0x46, 0x46 });
        imageHeader.Add("FLV", new byte[] { 0x46, 0x4C, 0x56, 0x01 });
        imageHeader.Add("3GP", new byte[] { 0x00, 0x00, 0x00, 0x1C, 0x66, 0x74, 0x79, 0x70, 0x33, 0x67, 0x70});
        imageHeader.Add("WMV", new byte[] { 0x30, 0x26, 0xB2, 0x75, 0x8E, 0x66, 0xCF });
        imageHeader.Add("MP4", new byte[] { 0x00, 0x00, 0x00, 0x18, 0x66, 0x74, 0x79, 0x70, 0x6D, 0x70, 0x34, 0x32 });
        imageHeader.Add("MKV", new byte[] { 0x1A, 0x45, 0xDF, 0xA3 });
        imageHeader.Add("MPG", new byte[] { 0x00, 0x00, 0x01, 0xBA });
        //imageHeader.Add("MPEG", new byte[] { 0x00, 0x00, 0x01, 0xB3 });

        byte[] header;
        if (fuImage.HasFile)
        {
            // GET FILE EXTENSION
            string fileExt;
            fileExt = fuImage.FileName.Substring(fuImage.FileName.LastIndexOf('.') + 1).ToUpper();
            if (!(fileExt == "AVI" || fileExt == "FLV" || fileExt == "3GP" || fileExt == "WMV" || fileExt == "MP4" || fileExt == "MKV" || fileExt == "MPG"))
            { return false; }

            // CUSTOM VALIDATION GOES HERE BASED ON FILE EXTENSION IF ANY

            byte[] tmp = imageHeader[fileExt];
            header = new byte[tmp.Length];

            // GET HEADER INFORMATION OF UPLOADED FILE
            fuImage.FileContent.Read(header, 0, header.Length);

            if (CompareArray(tmp, header))
            {
                // VALID HEADER INFORMATION 
                // CODE TO PROCESS FILE
                return true;
            }
            else
            {
                // INVALID HEADER INFORMATION
                return false;
            }
        }
        else
        {
            return false;
        }
    }

    private bool CompareArray(byte[] a1, byte[] a2)
    {
        if (a1.Length != a2.Length)
            return false;

        for (int i = 0; i < a1.Length; i++)
        {
            if (a1[i] != a2[i])
                return false;
        }

        return true;
    }

    // Modified by Karthi download / upload on  23-04-2014
    public byte[] downloadFile(string fixedpath, string buff, string type)
    {
        //Added by Nithya on 28/02/2013 - implement secondarypath while downloading
        buff = buff.Replace("amp;", "");
        string path = fixedpath + buff;
        String oldfilename = Regex.Replace(buff, "[&| |']", "_");
		String dcoldfilename = Regex.Replace(buff, "[&|']", "_");
        buff = Regex.Replace(buff, "[$|&| |'|,|(|)]", "_");
        if (File.Exists(path) && !File.Exists(fixedpath + buff))
        {
            try
            {
                File.Move(path, fixedpath + buff);
            }
            catch { }
        }
        System.IO.FileInfo file1 = new System.IO.FileInfo(path);  // Added by karthi  download / upload on  23-04-2014   No replacement        
        System.IO.FileInfo file = new System.IO.FileInfo(fixedpath + buff);  // replace with "[$|&| |'|,|(|)]"
        System.IO.FileInfo file2 = new System.IO.FileInfo(fixedpath + oldfilename);  // Added by karthi  download / upload on  19-05-2014
		System.IO.FileInfo file3 = new System.IO.FileInfo(fixedpath + dcoldfilename);  // Added by karthi  download / upload on  20-06-2014

        if (file.Exists) // check with replace "[$|&| |'|,|(|)]"
        {           
            //return file;
            byte[] bytes = System.IO.File.ReadAllBytes(fixedpath + buff);
            return bytes;
        }
        else if (file1.Exists)  // No replacement
        {
            //return file1;
            byte[] bytes = System.IO.File.ReadAllBytes(path);
            return bytes;
        }  
        else if (file2.Exists) //replace only with "[&| |']"   19/05/2014
        {
            //return file2;
            byte[] bytes = System.IO.File.ReadAllBytes(fixedpath + oldfilename);
            return bytes;
        } 
		else if (file3.Exists) //replace only with "[&|']"   20/06/2014
        {
        	//return file3;
            byte[] bytes = System.IO.File.ReadAllBytes(fixedpath + dcoldfilename);
            return bytes;
        }          
        else
        {            
            byte[] outFile = getZippedFile(file, type);
            if (outFile == null)   // Added by karthi  download / upload on  23-04-2014
            {
                outFile = getZippedFile(file1, type);
            }
            if (outFile == null)
            {
                outFile = getZippedFile(file2, type);
            }
            if (outFile == null)
            {
            	outFile = getZippedFile(file3, type);
            }
            return outFile;
        }
    }

    //Added By Raj Sharma on 30-Dec-2013 : Download zip/rar file
    public byte[] getZippedFile(System.IO.FileInfo file, string ModuleType)
    {
        System.IO.FileInfo outFile1 = null;
       byte[] bytes = null;

        try
        {
            string e = Path.GetExtension(file.ToString());//Get the file extension

            bool fileExist = false;

            /************Check zip file***********/
            string newfilename = file.ToString().Replace(e, ".zip");
            System.IO.FileInfo zipfile = new System.IO.FileInfo(newfilename);
            if (zipfile.Exists)
            {
                string tempPath = Path.GetTempPath();//Temp path
                if (ModuleType.Equals("PREAUTH"))
                {
                    tempPath = tempPath + @"\PREAUTH";
                }
                else if (ModuleType.Equals("CLAIMS"))
                {
                    tempPath = tempPath + @"\CLAIMS";
                }
                if (!Directory.Exists(tempPath))
                    Directory.CreateDirectory(tempPath);
                ////if (!Directory.Exists(zipfile.ToString()))
                ////    Directory.CreateDirectory(zipfile.ToString());

                FastZip fz = new FastZip();
                fz.ExtractZip(zipfile.ToString(), tempPath, "");

                string filename1 = file.Name;
                outFile1 = new System.IO.FileInfo(tempPath + @"\" + filename1);

                if (outFile1.Exists)
                {
                    bytes = System.IO.File.ReadAllBytes(tempPath + @"\" + filename1);
                }

                fileExist = true;
            }
            /*******************END*******************/

            newfilename = file.ToString().Replace(e, ".rar");
            System.IO.FileInfo rarfile = new System.IO.FileInfo(newfilename);
            if (rarfile.Exists)
            {
                string result = Path.GetTempPath();//Temp path

                if (ModuleType.Equals("PREAUTH"))
                {
                    result = result + @"\PREAUTH";
                }
                else if (ModuleType.Equals("CLAIMS"))
                {
                    result = result + @"\CLAIMS";
                }
                
                if (!Directory.Exists(result))
                    Directory.CreateDirectory(result);
                //if (!Directory.Exists(rarfile.ToString()))
                //   Directory.CreateDirectory(rarfile.ToString());

                System.Diagnostics.Process proc = new System.Diagnostics.Process();
                //System.IO.Directory.CreateDirectory(@"C:\temp");
                proc.StartInfo.FileName = @"C:\Program Files (x86)\WinRAR\WinRAR.exe";

                // proc.StartInfo.Arguments = @" x -y "+zipfile+" "+@"C:\temp\";

                proc.StartInfo.Arguments = @" x -y " + rarfile + " " + result;

                proc.StartInfo.WindowStyle = System.Diagnostics.ProcessWindowStyle.Hidden;

                proc.Start();

                proc.WaitForExit();

                string filename = file.Name;
                outFile1 = new System.IO.FileInfo(result + @"\" + filename);

                if (outFile1.Exists)
                {
                    bytes = System.IO.File.ReadAllBytes(result + @"\" + filename);
                }

                //Response.Clear();
                //Response.AddHeader("Content-Disposition", "attachment; filename=" + outFile1.Name);
                //Response.AddHeader("Content-Length", outFile1.Length.ToString());
                //Response.ContentType = "application/octet-stream";
                //Response.TransmitFile(outFile1.FullName);
                //Response.End();

                fileExist = true;
            }

            if (!fileExist)
            {

                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('This file does not exist. !!');", true);
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return bytes;
    }
    public void getZippedFile(System.IO.FileInfo file, out string consolidated)
    {

        try
        {
            consolidated = "";
            string e = Path.GetExtension(file.ToString());//Get the file extension

            bool fileExist = false;

            /************Check zip file***********/
            string newfilename = file.ToString().Replace(e, ".zip");
            System.IO.FileInfo zipfile = new System.IO.FileInfo(newfilename);
            if (zipfile.Exists)
            {
                string tempPath = Path.GetTempPath();//Temp path

                if (!Directory.Exists(tempPath))
                    Directory.CreateDirectory(tempPath);


                FastZip fz = new FastZip();
                fz.ExtractZip(zipfile.ToString(), tempPath, "");

                string filename1 = file.Name;
                System.IO.FileInfo outFile1 = new System.IO.FileInfo(tempPath + filename1);
                consolidated = outFile1.ToString();
                fileExist = true;
            }
            /*******************END*******************/

            newfilename = file.ToString().Replace(e, ".rar");
            System.IO.FileInfo rarfile = new System.IO.FileInfo(newfilename);
            if (rarfile.Exists)
            {
                string result = Path.GetTempPath();//Temp path
                if (!Directory.Exists(result))
                    Directory.CreateDirectory(result);


                System.Diagnostics.Process proc = new System.Diagnostics.Process();

                proc.StartInfo.FileName = @"C:\Program Files (x86)\WinRAR\WinRAR.exe";

                // proc.StartInfo.Arguments = @" x -y "+zipfile+" "+@"C:\temp\";

                proc.StartInfo.Arguments = @" x -y " + rarfile + " " + result;

                proc.StartInfo.WindowStyle = System.Diagnostics.ProcessWindowStyle.Hidden;

                proc.Start();

                proc.WaitForExit();

                string filename = file.Name;
                System.IO.FileInfo outFile = new System.IO.FileInfo(result + filename);
                consolidated = outFile.ToString();


                fileExist = true;
            }


        }
        catch (Exception ex)
        {
            throw ex;
        }
        

    }
    //END

    public byte[] downloadFileFromUrl(string fixedpath, string buff, string type, string pingUrl)
    {
        //Added by Nithya on 28/02/2013 - implement secondarypath while downloading
        buff = buff.Replace("amp;", "");
        string path = fixedpath + buff;
        String newfile = buff;
        String oldfilename = Regex.Replace(buff, "[&| |']", "_");
        String dcoldfilename = Regex.Replace(buff, "[&|']", "_");
        buff = Regex.Replace(buff, "[$|&| |'|,|(|)]", "_");
        byte[] outFile = null;

       
        Ping myPing = new Ping();
        //PingReply reply = myPing.Send(pingUrl, 1000);
        //if (!reply.Status.ToString().Contains("Success"))
        //{
        if (1<2)
        { 
            outFile = getBytesFromUrl(fixedpath + buff, buff, type, pingUrl);
            if (outFile == null)
            {
                outFile = getBytesFromUrl(path, newfile, type, pingUrl);
            }
            if (outFile == null)
            {
                outFile = getBytesFromUrl(fixedpath + oldfilename, oldfilename, type, pingUrl);
            }
            if (outFile == null)
            {
                outFile = getBytesFromUrl(fixedpath + dcoldfilename, dcoldfilename, type, pingUrl);
            }
            else
            {
                string file_with_path = string.Empty;

                file_with_path = fixedpath + buff;

                try
                {
                    if (!string.IsNullOrEmpty(file_with_path))
                    {
                        using (var webClient = new WebClient())
                        {
                            outFile = webClient.DownloadData(file_with_path);
                        }
                    }
                }
                catch (Exception ex)
                {
                    if (!string.IsNullOrEmpty(file_with_path))
                    {
                        using (var webClient = new WebClient())
                        {
                            outFile = webClient.DownloadData(file_with_path);
                        }
                    }
                }

                //using (WebClient client = new WebClient())
                //{
                //    client.DownloadFile(file_with_path, destination + "\\" + downloadedFileName);
                //}
                //string downloadedFilePath = Path.Combine(destination, downloadedFileName);
                //FileInfo fileInfo = new FileInfo(downloadedFilePath);

                //if (fileInfo.Length == 0)
                //{
                //    using (WebClient client = new WebClient())
                //    {
                //        client.DownloadFile(approval_filename, destination + "\\" + downloadedFileName);
                //    }
                //}


                return outFile;
        }
        }
        else
        {
            
            if (outFile == null)
            {
                const string input = "FileServerDown";
                byte[] array = System.Text.Encoding.ASCII.GetBytes(input);
                return array;
            }
        }

        //if (outFile == null)
        //{
        //    string chgext = Path.GetExtension(newfile.ToString());//Get the file extension  
        //    chgext = newfile.ToString().Replace(chgext, ".zip");

        //    outFile = getBytesFromUrl(fixedpath + chgext, chgext, primaryPath, type);

        //    //System.IO.FileInfo file1 = new System.IO.FileInfo(primaryPath + newfile);
        //    //outFile = getZippedFile(file1, type);

        //    if (outFile == null)   // Added by karthi  download / upload on  23-04-2014
        //    {
        //        chgext = string.Empty;
        //        chgext = Path.GetExtension(oldfilename.ToString());//Get the file extension
        //        chgext = oldfilename.ToString().Replace(chgext, ".zip");
        //        outFile = getBytesFromUrl(fixedpath + chgext, chgext, primaryPath, type);

        //        //System.IO.FileInfo file2 = new System.IO.FileInfo(primaryPath + oldfilename);
        //        //outFile = getZippedFile(file2, type);
        //    }
        //    if (outFile == null)
        //    {
        //        chgext = string.Empty;
        //        chgext = Path.GetExtension(dcoldfilename.ToString());//Get the file extension
        //        chgext = dcoldfilename.ToString().Replace(chgext, ".zip");
        //        outFile = getBytesFromUrl(fixedpath + chgext, chgext, primaryPath, type);

        //        //System.IO.FileInfo file3 = new System.IO.FileInfo(primaryPath + dcoldfilename);
        //        //outFile = getZippedFile(file3, type);
        //    }
        //    if (outFile == null)
        //    {
        //        chgext = string.Empty;
        //        chgext = Path.GetExtension(buff.ToString());//Get the file extension
        //        chgext = buff.ToString().Replace(chgext, ".zip");
        //        outFile = getBytesFromUrl(fixedpath + chgext, chgext, primaryPath, type);

        //        //System.IO.FileInfo file = new System.IO.FileInfo(primaryPath + buff);
        //        //outFile = getZippedFile(file, type);
        //    }
        //}

        return outFile;
    }

    public byte[] getBytesFromUrl(string url, string fileName, string type, string pingUrl)
    {
        byte[] bytes = null;
        try
        {

            //string sss = "Status :  " + reply.Status + " \n Time : " + reply.RoundtripTime.ToString() + " \n Address : " + reply.Address;
            //url = "http://182.74.174.99/preauthfiles_aws/PREAUTH/5DEMOH019680228_1_Chrysanthemum.jpg";
            HttpWebRequest fileReq = (HttpWebRequest)HttpWebRequest.Create(url);
            HttpWebResponse fileResp = (HttpWebResponse)fileReq.GetResponse();

            if (fileReq.ContentLength > 0)
                fileResp.ContentLength = fileReq.ContentLength;

            Stream stream = fileResp.GetResponseStream();

            //MemoryStream ms = new MemoryStream();
            //stream.CopyTo(ms);
            //bytes = ms.ToArray();

            byte[] buffer = new byte[1024];
            using (MemoryStream ms = new MemoryStream())
            {
                int read;
                while ((read = stream.Read(buffer, 0, buffer.Length)) > 0)
                {
                    ms.Write(buffer, 0, read);
                }
                bytes = ms.ToArray();
            }

            //string localFilename = primaryPath + fileName;
            //Stream localStream = File.Create(localFilename);

            //byte[] buffer = new byte[1024];
            //int bytesRead;
            //int bytesProcessed = 0;
            //do
            //{
            //    bytesRead = stream.Read(buffer, 0, buffer.Length);
            //    localStream.Write(buffer, 0, bytesRead);
            //    bytesProcessed += bytesRead;
            //} while (bytesRead > 0);

            //System.IO.FileInfo file = new System.IO.FileInfo(localFilename);
            //stream.Flush();
            //stream.Close();
            //stream.Dispose();
            //localStream.Flush();
            //localStream.Close();
            //localStream.Dispose();
            //return file;

        }
        catch (Exception ex)
        {

        }
        return bytes;
    }

    public byte[] getZippedFileFromUrl(System.IO.FileInfo file, string e, string ModuleType)
    {
        System.IO.FileInfo outFile1 = null;
        byte[] bytes = null;

        try
        {
            //string e = Path.GetExtension(file.ToString());//Get the file extension

            bool fileExist = false;

            /************Check zip file***********/
            string newfilename = file.ToString().Replace(e, ".zip");
            System.IO.FileInfo zipfile = new System.IO.FileInfo(newfilename);
            if (zipfile.Exists)
            {
                string tempPath = Path.GetTempPath();//Temp path
                if (ModuleType.Equals("PREAUTH"))
                {
                    tempPath = tempPath + @"\PREAUTH";
                }
                else if (ModuleType.Equals("CLAIMS"))
                {
                    tempPath = tempPath + @"\CLAIMS";
                }
                if (!Directory.Exists(tempPath))
                    Directory.CreateDirectory(tempPath);
                ////if (!Directory.Exists(zipfile.ToString()))
                ////    Directory.CreateDirectory(zipfile.ToString());

                FastZip fz = new FastZip();
                fz.ExtractZip(zipfile.ToString(), tempPath, "");

                string filename1 = file.Name;
                outFile1 = new System.IO.FileInfo(tempPath + @"\" + filename1);

                if (outFile1.Exists)
                {
                    bytes = System.IO.File.ReadAllBytes(tempPath + @"\" + filename1);
                }

                fileExist = true;
            }
            /*******************END*******************/

            newfilename = file.ToString().Replace(e, ".rar");
            System.IO.FileInfo rarfile = new System.IO.FileInfo(newfilename);
            if (rarfile.Exists)
            {
                string result = Path.GetTempPath();//Temp path

                if (ModuleType.Equals("PREAUTH"))
                {
                    result = result + @"\PREAUTH";
                }
                else if (ModuleType.Equals("CLAIMS"))
                {
                    result = result + @"\CLAIMS";
                }

                if (!Directory.Exists(result))
                    Directory.CreateDirectory(result);
                //if (!Directory.Exists(rarfile.ToString()))
                //   Directory.CreateDirectory(rarfile.ToString());

                System.Diagnostics.Process proc = new System.Diagnostics.Process();
                //System.IO.Directory.CreateDirectory(@"C:\temp");
                proc.StartInfo.FileName = @"C:\Program Files (x86)\WinRAR\WinRAR.exe";

                // proc.StartInfo.Arguments = @" x -y "+zipfile+" "+@"C:\temp\";

                proc.StartInfo.Arguments = @" x -y " + rarfile + " " + result;

                proc.StartInfo.WindowStyle = System.Diagnostics.ProcessWindowStyle.Hidden;

                proc.Start();

                proc.WaitForExit();

                string filename = file.Name;
                outFile1 = new System.IO.FileInfo(result + @"\" + filename);

                if (outFile1.Exists)
                {
                    bytes = System.IO.File.ReadAllBytes(result + @"\" + filename);
                }

                //Response.Clear();
                //Response.AddHeader("Content-Disposition", "attachment; filename=" + outFile1.Name);
                //Response.AddHeader("Content-Length", outFile1.Length.ToString());
                //Response.ContentType = "application/octet-stream";
                //Response.TransmitFile(outFile1.FullName);
                //Response.End();

                fileExist = true;
            }

            if (!fileExist)
            {

                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('This file does not exist. !!');", true);
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return bytes;
    }



    //------------------------------------------------------------------------------------------------------------------------------------------------------------------

    // Modified by Karthi download / upload on  23-04-2014
    public string downloadConsolidatedFile(string fixedpath, string buff, string type)
    {
        //Added by Nithya on 28/02/2013 - implement secondarypath while downloading
        buff = buff.Replace("amp;", "");
        string path = fixedpath + buff;
        String oldfilename = Regex.Replace(buff, "[&| |']", "_");
        String dcoldfilename = Regex.Replace(buff, "[&|']", "_");
        buff = Regex.Replace(buff, "[$|&| |'|,|(|)]", "_");
        if (File.Exists(path) && !File.Exists(fixedpath + buff))
        {
            try
            {
                File.Move(path, fixedpath + buff);
            }
            catch { }
        }
        System.IO.FileInfo file1 = new System.IO.FileInfo(path);  // Added by karthi  download / upload on  23-04-2014   No replacement        
        System.IO.FileInfo file = new System.IO.FileInfo(fixedpath + buff);  // replace with "[$|&| |'|,|(|)]"
        System.IO.FileInfo file2 = new System.IO.FileInfo(fixedpath + oldfilename);  // Added by karthi  download / upload on  19-05-2014
        System.IO.FileInfo file3 = new System.IO.FileInfo(fixedpath + dcoldfilename);  // Added by karthi  download / upload on  20-06-2014

        if (file.Exists) // check with replace "[$|&| |'|,|(|)]"
        {
            return file.ToString();
        }
        else if (file1.Exists)  // No replacement
        {
            return file1.ToString();
        }
        else if (file2.Exists) //replace only with "[&| |']"   19/05/2014
        {
            return file2.ToString();
        }
        else if (file3.Exists) //replace only with "[&|']"   20/06/2014
        {
            return file3.ToString();
        }
        else
        {
            string outFile = getConsolidatedZippedFile(file, type);
            if (string.IsNullOrEmpty(outFile))   // Added by karthi  download / upload on  23-04-2014
            {
                outFile = getConsolidatedZippedFile(file1, type);
            }
            if (string.IsNullOrEmpty(outFile))
            {
                outFile = getConsolidatedZippedFile(file2, type);
            }
            if (string.IsNullOrEmpty(outFile))
            {
                outFile = getConsolidatedZippedFile(file3, type);
            }
            return outFile;
        }
    }

    //Added By Raj Sharma on 30-Dec-2013 : Download zip/rar file
    public string getConsolidatedZippedFile(System.IO.FileInfo file, string ModuleType)
    {
        System.IO.FileInfo outFile1 = null;
        try
        {
            string e = Path.GetExtension(file.ToString());//Get the file extension

            bool fileExist = false;

            /************Check zip file***********/
            string newfilename = file.ToString().Replace(e, ".zip");
            System.IO.FileInfo zipfile = new System.IO.FileInfo(newfilename);
            if (zipfile.Exists)
            {
                string tempPath = Path.GetTempPath();//Temp path
                if (ModuleType.Equals("PREAUTH"))
                {
                    tempPath = tempPath + @"\PREAUTH";
                }
                else if (ModuleType.Equals("CLAIMS"))
                {
                    tempPath = tempPath + @"\CLAIMS";
                }
                if (!Directory.Exists(tempPath))
                    Directory.CreateDirectory(tempPath);
                ////if (!Directory.Exists(zipfile.ToString()))
                ////    Directory.CreateDirectory(zipfile.ToString());

                FastZip fz = new FastZip();
                fz.ExtractZip(zipfile.ToString(), tempPath, "");

                string filename1 = file.Name;
                outFile1 = new System.IO.FileInfo(tempPath + @"\" + filename1);


                fileExist = true;
            }
            /*******************END*******************/

            newfilename = file.ToString().Replace(e, ".rar");
            System.IO.FileInfo rarfile = new System.IO.FileInfo(newfilename);
            if (rarfile.Exists)
            {
                string result = Path.GetTempPath();//Temp path

                if (ModuleType.Equals("PREAUTH"))
                {
                    result = result + @"\PREAUTH";
                }
                else if (ModuleType.Equals("CLAIMS"))
                {
                    result = result + @"\CLAIMS";
                }

                if (!Directory.Exists(result))
                    Directory.CreateDirectory(result);
                //if (!Directory.Exists(rarfile.ToString()))
                //   Directory.CreateDirectory(rarfile.ToString());

                System.Diagnostics.Process proc = new System.Diagnostics.Process();
                //System.IO.Directory.CreateDirectory(@"C:\temp");
                proc.StartInfo.FileName = @"C:\Program Files (x86)\WinRAR\WinRAR.exe";

                // proc.StartInfo.Arguments = @" x -y "+zipfile+" "+@"C:\temp\";

                proc.StartInfo.Arguments = @" x -y " + rarfile + " " + result;

                proc.StartInfo.WindowStyle = System.Diagnostics.ProcessWindowStyle.Hidden;

                proc.Start();

                proc.WaitForExit();

                string filename = file.Name;
                outFile1 = new System.IO.FileInfo(result + @"\" + filename);
                //Response.Clear();
                //Response.AddHeader("Content-Disposition", "attachment; filename=" + outFile1.Name);
                //Response.AddHeader("Content-Length", outFile1.Length.ToString());
                //Response.ContentType = "application/octet-stream";
                //Response.TransmitFile(outFile1.FullName);
                //Response.End();

                fileExist = true;
            }

            if (!fileExist)
            {

                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('This file does not exist. !!');", true);
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        string returnfiles =string.Empty;
        if (!(string.IsNullOrEmpty(returnfiles)))
        {
             returnfiles = outFile1.ToString();
        }
        return returnfiles;
    }





    public string downloadConsolidatedFileFromUrl(string fixedpath, string buff, string TempPath, string type, string pingUrl)
    {
        //Added by Nithya on 28/02/2013 - implement secondarypath while downloading
        buff = buff.Replace("amp;", "");
        string path = fixedpath + buff;
        String newfile = buff;
        String oldfilename = Regex.Replace(buff, "[&| |']", "_");
        String dcoldfilename = Regex.Replace(buff, "[&|']", "_");
        buff = Regex.Replace(buff, "[$|&| |'|,|(|)]", "_");

        Ping myPing = new Ping();
        PingReply reply = myPing.Send(pingUrl, 1000);
        string outFile = string.Empty;
        if (reply.Status.ToString().Contains("Success"))
        {
            outFile = getConsolidatedBytesFromUrl(fixedpath + buff, buff, TempPath, type, pingUrl);
            if (string.IsNullOrEmpty(outFile))
            {
                outFile = getConsolidatedBytesFromUrl(path, newfile, TempPath, type, pingUrl);
            }
            if (string.IsNullOrEmpty(outFile))
            {
                outFile = getConsolidatedBytesFromUrl(fixedpath + oldfilename, oldfilename, TempPath, type, pingUrl);
            }
            if (string.IsNullOrEmpty(outFile))
            {
                outFile = getConsolidatedBytesFromUrl(fixedpath + dcoldfilename, dcoldfilename, TempPath, type, pingUrl);
            }
            else
            {
            }
        }
        else
        {
            return "FileServerDown";
        }
        return outFile;
    }

    public string getConsolidatedBytesFromUrl(string url, string fileName, string TempPath, string type, string pingUrl)
    {
        string outFile = string.Empty;
        try
        {
            //url = "http://182.74.174.99/preauthfiles_aws/PREAUTH/4DEMOH01856101_1_Desert.jpg";
            //HttpWebRequest fileReq = (HttpWebRequest)HttpWebRequest.Create(url);
            //HttpWebResponse fileResp = (HttpWebResponse)fileReq.GetResponse();
            //outFile = url;

            WebClient webclient = new WebClient();
            webclient.DownloadFile(url, TempPath + "\\" + fileName);

            if (File.Exists(TempPath + "\\" + fileName))
            {
                outFile = TempPath + "\\" + fileName;
            }
        }
        catch
        {

        }
       
        return outFile;
    }

}
