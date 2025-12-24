using System;
using System.Configuration;
using System.Data;
using System.IO;
using System.Text.RegularExpressions;
using System.Web.UI.WebControls;

/// <summary>
/// Summary description for DownloadBAL
/// </summary>
public class DownloadBAL
{
    #region PRIVATE FIELDS
    DownloadDAL ObjDownloadDAL = new DownloadDAL();
    public static string FILEUPLOAD_NEW_ENABLE = "Y";
    public static DateTime FILEUPLOAD_NEW_DATE = Convert.ToDateTime("2020-10-01");
    #endregion
    public DownloadBAL()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    public DataTable getAllDownloadPath()
    {
        DataTable dt = new DataTable();
        try
        {
            dt = ObjDownloadDAL.getAllDownloadPath();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;

    }

    public string getUploadPath_sec_empan(string fileType)
    {
        string primaryPath = string.Empty;
        try
        {
            primaryPath = ObjDownloadDAL.getUploadPath_sec_empan(fileType);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return primaryPath;
    }

    public string getUploadPath(string fileType)
    {
        string primaryPath = string.Empty;
        try
        {
            primaryPath = ObjDownloadDAL.getUploadPath(fileType);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return primaryPath;

    }

    public byte[] downloadFiles(string fileType, string fileName)
    {
        //System.IO.FileInfo outFile;
        byte[] outFile;
        try
        {
            outFile = ObjDownloadDAL.downloadFiles(fileType, fileName);
            //string[] findREFNO = fileName.Split('_');
            //string REFNO = string.Empty;
            //Int32 check6h;
            //if (Int32.TryParse(findREFNO[0].ToString().Substring(0, 1), out check6h))
            //{
            //    if (check6h != 6)
            //    {
            //        if (findREFNO[1].Length > 1)
            //        {
            //            REFNO = findREFNO[0].ToString() + "_" + findREFNO[1].ToString();
            //            int counts = 0;
            //            foreach (string value in findREFNO)
            //            {
            //                counts = counts + 1;
            //            }
            //            if (counts == 2)
            //            {
            //                REFNO = findREFNO[0].ToString();
            //            }
            //        }
            //        else
            //        {
            //            REFNO = findREFNO[0].ToString();
            //        }
            //        ObjDownloadDAL.UPLOADDOWNLOADCAPTURE(REFNO, fileType);
            //    }
            //}
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return outFile;

    }

    public string downloadConsolidatedFiles(string fileType, string fileName, string TempPath)
    {
        string outFile;
        //byte[] outFile;
        try
        {
            outFile = ObjDownloadDAL.downloadConsolidatedFiles(fileType, fileName, TempPath);
            //string[] findREFNO = fileName.Split('_');
            //string REFNO = string.Empty;
            //Int32 check6h;
            //if (Int32.TryParse(findREFNO[0].ToString().Substring(0, 1), out check6h))
            //{
            //    if (check6h != 6)
            //    {
            //        if (findREFNO[1].Length > 1)
            //        {
            //            REFNO = findREFNO[0].ToString() + "_" + findREFNO[1].ToString();
            //            int counts = 0;
            //            foreach (string value in findREFNO)
            //            {
            //                counts = counts + 1;
            //            }
            //            if (counts == 2)
            //            {
            //                REFNO = findREFNO[0].ToString();
            //            }
            //        }
            //        else
            //        {
            //            REFNO = findREFNO[0].ToString();
            //        }
            //        ObjDownloadDAL.UPLOADDOWNLOADCAPTURE(REFNO, fileType);
            //    }
            //}
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return outFile;

    }

    public string downloadFileFromEntry(System.Web.HttpResponse response, string module, string Filename)
    {
        string msg = string.Empty;
        try
        {
            msg = ObjDownloadDAL.downloadFileFromEntry(response, module, Filename);
        }
        catch (Exception ex)
        {
            throw ex;
        }

        return msg;
    }

    public DataTable GetInvestigationDocumentSetting(string entitycode, string module, string userrole, string procedure, string filetype,string refno)
    {
        DataTable dt = null;
        try
        {
            dt = ObjDownloadDAL.GetInvestigationDocumentSetting(entitycode, module, userrole, procedure, filetype, refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public string ValidateGridViewFiles(GridView gv, int UploadFileMaxSizeConfig)
    {
        UnZipFile objUnZipFile = null;
        HelperBAL objHelperBAL = null;
        DataTable dt = null;
        string errorMsg = string.Empty;
        string specialCharError = string.Empty;
        try
        {
            //File Validation            
            objHelperBAL = new HelperBAL();
            objUnZipFile = new UnZipFile();
            int upload_filelength = Convert.ToInt32(ConfigurationManager.AppSettings["upload_filelength"]);
            int UploadFileMaxSize = 0;
            int Uploadinmb = 0;
            int gViewsRow = 1;
            specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
            foreach (GridViewRow row in gv.Rows)
            {
                if (String.IsNullOrEmpty(errorMsg))
                {
                    CheckBox chkProc = (CheckBox)row.FindControl("checkAvailable");
                    LinkButton lnkFile = ((LinkButton)row.FindControl("lblDocument1"));
                    FileUpload fileDoc = ((FileUpload)row.FindControl("fbDocument1"));
                    FileUpload[] FileUploadDoc = new FileUpload[1] { fileDoc };

                    TextBox TxtRem = ((TextBox)row.FindControl("txtRemarks"));
                    HiddenField hidRem = ((HiddenField)row.FindControl("hidRemarksDesc"));
                    string strRemarksDesc = hidRem.Value.ToString();

                    HiddenField hidMandatory = ((HiddenField)row.FindControl("hidDocumentMandatory"));
                    string strMandatory = hidMandatory.Value.ToString();

                    HiddenField hidSize = ((HiddenField)row.FindControl("hidFileSize"));
                    Int32.TryParse(hidSize.Value.Trim(), out UploadFileMaxSize);
                    if (UploadFileMaxSize == 0)
                    {
                        UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);
                    }
                    Uploadinmb = ((UploadFileMaxSize / 1024) / 1024);

                    foreach (FileUpload File in FileUploadDoc)
                    {
                        if (!String.IsNullOrEmpty(strMandatory) && strMandatory.ToUpper().Equals("Y"))
                        {
                            if (chkProc.Checked == false)
                            {
                                errorMsg = "Please Select Available checkbox. " + gViewsRow;
                                break;
                            }

                            if (File.PostedFile.FileName == "" && lnkFile.Text.ToString() == "")
                            {
                                errorMsg = "Please Upload File(s) " + gViewsRow;
                                break;
                            }
                        }

                        if ((File.PostedFile != null) && (File.PostedFile.ContentLength > 0))
                        {
                            if (File.PostedFile.FileName.Length > upload_filelength)
                            {
                                errorMsg = "The fileName " + File.PostedFile.FileName + " length should be less than or equal to " + upload_filelength + ". Please rename and upload..." + gViewsRow;
                                break;
                            }
                            if ((File.PostedFile.ContentLength > 0) && (File.PostedFile.ContentLength < UploadFileMaxSize))
                            {
                                if (objUnZipFile.CheckFileExtension(File) == false)
                                {
                                    errorMsg = "Only pdf, jpeg, jpg and gif File Format is Allowed." + gViewsRow;
                                    break;
                                }
                            }
                            else
                            {
                                errorMsg = "File cannot be uploaded...Size should be less than " + Uploadinmb + " MB." + gViewsRow;
                                break;
                            }
                        }

                        if (TxtRem.Text.Trim().Length > 0)
                        {
                            if (!objHelperBAL.checkSpecialChar(TxtRem.Text.Trim()))
                            {
                                errorMsg = specialCharError + " in Remarks " + gViewsRow + " " + strRemarksDesc + ".";
                                break;
                            }
                        }
                    }
                    //End
                    gViewsRow++;
                }
                else
                {
                    break;
                }
            }
        }
        finally
        {
            objUnZipFile = null;
            objHelperBAL = null;
            if (dt != null) dt.Dispose();
        }
        return errorMsg;
    }

    public string ReplaceSpecialCharacters(string fname)
    {
        fname = fname.Replace("amp;", "");
        fname = Regex.Replace(fname, "[$|&| |'|,|(|)]", "_");
        fname = Regex.Replace(fname, "[\\|/]", "_");
        fname = Regex.Replace(fname, "[^a-zA-Z0-9_]", "_");
        return fname;
    }

    public string[] UploadFiles(string module, int UploadFileMaxSize, FileUpload[] FileUploadDoc, string[] ArrLabelNames, string Refno, string Hid)
    {
        string SaveLocationDir = getUploadPath(module.ToUpper());
        int TotlalFiles = FileUploadDoc.Length;
        string[] ArrFileNames = new string[TotlalFiles];
        int count = 0;

        try
        {
            foreach (FileUpload File in FileUploadDoc)
            {
                string strFileId = Refno + "_" + Hid + "_";

                if ((File.PostedFile != null) && (File.PostedFile.ContentLength > 0) && (File.PostedFile.ContentLength < UploadFileMaxSize))
                {
                    string strDate = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss");
                    strDate = strDate.Replace(":", "_");
                    strDate = strDate.Replace(" ", "_");
                    //strFileId = strFileId + strDate + "_" + ArrLabelNames[count];
                    strFileId = strFileId + ArrLabelNames[count];

                    string strFilename = strFileId;
                    if (strFilename.Length > 200)
                    {
                        strFilename = strFilename.Substring(0, 196);
                        strFilename = strFilename + "...";
                    }

                    strFilename = ReplaceSpecialCharacters(strFilename);
                    string FileExt = System.IO.Path.GetExtension(File.PostedFile.FileName);
                    SaveLocationDir = SaveLocationDir + strFilename + FileExt;

                    File.SaveAs(SaveLocationDir);
                    ArrFileNames[count] = strFilename + FileExt;

                    strFilename = "";
                    strFileId = "";
                }
                else
                {
                    ArrFileNames[count] = "";
                }
                count++;
            }
        }
        finally
        {

        }

        return ArrFileNames;
    }
}
