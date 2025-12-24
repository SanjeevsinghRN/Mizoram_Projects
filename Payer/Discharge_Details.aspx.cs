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
using System.Globalization;
using ICSharpCode.SharpZipLib;
using ICSharpCode.SharpZipLib.Zip;
using iTextSharp.text.pdf;
using iTextSharp.text;
using System.IO;
using System.Text;
using System.Net; 

/*Layout changes Done by Nithya on 13-09-2013*/
public partial class Discharge_Details : System.Web.UI.Page
{
    ClaimsBAL objClaimsBAL = null;
    // Added by Karthi download / upload on  23-04-2014
    UnZipFile objUnZipFile = new UnZipFile();
    DownloadBAL fBAL = new DownloadBAL();
    string payercode = "T_18193";
    protected void Page_Load(object sender, EventArgs e)
    {
        //lbltip.ToolTip = "SDASDASDA ssdfsdfsdf asdasdasd adasdasdasdd adasdsad SDASDASDA ssdfsdfsdf asdasdasd adasdasdasdd adasdsadSDASDASDA ssdfsdfsdf asdasdasd adasdasdasdd adasdsadSDASDASDA ssdfsdfsdf asdasdasd adasdasdasdd adasdsadSDASDASDA ssdfsdfsdf asdasdasd adasdasdasdd adasdsadSDASDASDA ssdfsdfsdf asdasdasd adasdasdasdd adasdsadSDASDASDA ssdfsdfsdf asdasdasd adasdasdasdd adasdsadSDASDASDA ssdfsdfsdf asdasdasd adasdasdasdd adasdsadSDASDASDA ssdfsdfsdf asdasdasd adasdasdasdd adasdsadSDASDASDA ssdfsdfsdf asdasdasd adasdasdasdd adasdsadSDASDASDA ssdfsdfsdf asdasdasd adasdasdasdd adasdsad";
        if (!IsPostBack)
        {
            txtMobileNo.Attributes.Add("onkeypress", "javascript:return allownumbers(event);");
            txtOTP.Attributes.Add("onkeypress", "javascript:return allownumbers(event);");
            btn_Generate.Attributes.Add("onclick", "return enablebutton();");
            FillCapctha();


            //sendSMS();
        }
        
    }
    void FillCapctha()
    {
        try
        {
            Random random = new Random();
            string combination = "23456789ABCDEFGHJKLMNPQRSTUVWXYZabcdefghjkmnpqrstuvwxyz";
            StringBuilder captcha = new StringBuilder();
            for (int i = 0; i < 6; i++)
                captcha.Append(combination[random.Next(combination.Length)]);
            Session["captcha"] = captcha.ToString();
            imgCaptcha.ImageUrl = "GenerateCaptcha.aspx?" + DateTime.Now.Ticks.ToString();
        }
        catch
        {

            throw;
        }
    }
    protected void btnRefresh_Click(object sender, EventArgs e)
    {
        FillCapctha();
    }
    private void clearContent()
    {
        txtSearchURN.Text = string.Empty;
        txtMobileNo.Text = string.Empty;
        GridViewShowUploadedFiles.DataSource = null;
        GridViewShowUploadedFiles.DataBind();
        Lblmsg.Text = string.Empty;
        errorid.Visible = false;
    }
    protected void btn_Clear_Click(object sender, EventArgs e)
    {
        clearContent();
    }

    
    protected void btn_View_Click(object sender, EventArgs e)
    {
        if (txtOTP.Text.Trim().Length != 6)
        {
            Lblmsg.Text = "Please Enter 6 Digit OTP No. !!!";
            errorid.Visible = true;
            return;
        }
        if (ViewState["OTP"] != null && ViewState["OTP"].ToString().Equals(txtOTP.Text.Trim()))
        {
            Lblmsg.Text = string.Empty;
            errorid.Visible = false;
            //string urn = txtSearchURN.Text.Trim();
            //string mobile = txtMobileNo.Text.Trim();
            //clearContent();
            //if (!(urn.Length > 3))
            //{
            //    Lblmsg.Text = "Please Enter Valid URN No !!!";
            //    errorid.Visible = true;
            //    return;
            //}
            //if (!(mobile.Length == 10))
            //{
            //    Lblmsg.Text = "Please Enter Valid 10 Digit Mobile No !!!";
            //    errorid.Visible = true;
            //    return;
            //}
            btn_Generate.Visible = false;
            GridViewShowUploadedFiles.Visible = true;
            //DataTable dt = new DataTable();
            //objClaimsBAL = new ClaimsBAL();
            //dt = objClaimsBAL.FillClaims_DischargeDetails(urn);
            //if (dt.Rows.Count > 0)
            //{
            //    GridViewShowUploadedFiles.Columns[5].Visible = true;
            //    GridViewShowUploadedFiles.Columns[6].Visible = true;
            //    GridViewShowUploadedFiles.Columns[7].Visible = true;
            //    GridViewShowUploadedFiles.Columns[8].Visible = true;
            //    GridViewShowUploadedFiles.Columns[9].Visible = true;
            //    GridViewShowUploadedFiles.Columns[10].Visible = true;
            //    GridViewShowUploadedFiles.DataSource = dt;
            //    GridViewShowUploadedFiles.DataBind();
            //    GridViewShowUploadedFiles.Columns[5].Visible = false;
            //    GridViewShowUploadedFiles.Columns[6].Visible = false;
            //    GridViewShowUploadedFiles.Columns[7].Visible = false;
            //    GridViewShowUploadedFiles.Columns[8].Visible = false;
            //    GridViewShowUploadedFiles.Columns[9].Visible = false;
            //    GridViewShowUploadedFiles.Columns[10].Visible = false;
            //}
            //else
            //{
            //    Lblmsg.Text = "Records Not Found. Please Enter Correct URN and Mobile No of the Patient";
            //    errorid.Visible = true;
            //    GridViewShowUploadedFiles.DataSource = null;
            //    GridViewShowUploadedFiles.DataBind();

            //}
        }
        else
        {
            Lblmsg.Text = "OTP Not Matched";
            errorid.Visible = true;
        }
    }
    protected void Download_Click(string filename)
    {
        byte[] returnFile = fBAL.downloadFiles("CLAIMS", filename);   //added by Karthick on 15-12-2014 - file upload download
        if (returnFile != null)
        {
            string result = System.Text.Encoding.ASCII.GetString(returnFile);
            if (result.Equals("FileServerDown"))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The server is busy. Please download the file after sometime.');", true);
            }
            else
            {
                Response.Clear();
                Response.AddHeader("Content-Disposition", "attachment; filename=" + filename);
                Response.AddHeader("Content-Length", returnFile.Length.ToString());
                Response.ContentType = "application/octet-stream";
                Response.BinaryWrite(returnFile);
                Response.End();
            }
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('This file does not exist in the Server!!');", true);
        }
    }
    protected void LbDocumentDownload_Click(object sender, EventArgs e)
    {
        Lblmsg.Text = "";
        errorid.Visible = false;

        GridViewRow grow = ((LinkButton)sender).NamingContainer as GridViewRow;
        string filename = grow.Cells[11].Text;
        if (filename.Length > 7)
        {
            Download_Click(filename);
            return;
        }
        string refnos = Convert.ToString(Request.QueryString["refno"]);
        string TempPath = ConfigurationManager.AppSettings["TempFolder"];
        string sessionID = Path.Combine(TempPath, Session.SessionID);
        //TempPath = Path.Combine(sessionID, refno);
        string folderName = refnos + "_" + DateTime.Now.ToString("MMddyyyyHHmmssfff");
        TempPath = Path.Combine(sessionID, folderName);
        if (!Directory.Exists(TempPath))
        {
            Directory.CreateDirectory(TempPath);
        }
        DataTable dt = null;
        bool filesfind = true;
        try
        {
            objClaimsBAL = new ClaimsBAL();

            string[] fPath = new string[20];
            FileInfo filetotal, tempfile;
            string fext = "";
            bool flagcreate = false;
            bool isopen = true;
            string fixedpath = fBAL.getUploadPath("CLAIMS"); //added by Karthick on 15-12-2014 - file upload download

            //GridViewRow grow = ((LinkButton)sender).NamingContainer as GridViewRow;
            string refno = grow.Cells[0].Text;
            ////GridViewShowUploadedFiles.Columns[5].Visible = true;
           // string ff = GridViewShowUploadedFiles.SelectedRow.Cells[5].Text;
            //GridViewShowUploadedFiles.Columns[5].Visible = false;
            string pdfFilePath = fixedpath + refno + "_" + txtMobileNo.Text.Trim() + ".pdf";
            string zipFilePath = fixedpath + refno + "_" + txtMobileNo.Text.Trim() + ".zip";
            // Modified by Karthi download / upload on  23-04-2014
            pdfFilePath = objUnZipFile.ReplaceSpecialCharacters(pdfFilePath);
            zipFilePath = objUnZipFile.ReplaceSpecialCharacters(zipFilePath);

            
            //dt = new DataTable();
            //dt = objClaimsBAL.GetAllClaimsBrowserFile(refno);
            
            for (int i = 0; i < 5; i++)
            {
                String getfiles = grow.Cells[6 + i].Text;
                if (getfiles.Trim().Length > 7)
                {
                    //if (Convert.ToString(dt.Rows[0].ItemArray.GetValue(i)).Length > 4)
                    //{
                        //fPath[i] = fixedpath + Convert.ToString(dt.Rows[0].ItemArray.GetValue(i));

                        //Added by Nithya on 07/03/2014
                        // Modified by Karthi download / upload on  23-04-2014  
                        //System.IO.FileInfo outFile = fBAL.downloadFiles("CLAIMS", getfiles);
                        //fPath[i] = outFile != null ? outFile.FullName.ToString() : null;
                    string outFile = fBAL.downloadConsolidatedFiles("CLAIMS", getfiles, TempPath);  //added by Karthick on 15-12-2014 - file upload download
                        fPath[i] = !(string.IsNullOrEmpty(outFile)) ? outFile.ToString() : null;
                        if (outFile == null && filesfind == true)
                        {
                            filesfind = false;
                        }
                    if (outFile.ToString().Equals("FileServerDown"))
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The server is busy. Please download the file after sometime.');", true);
                        Lblmsg.Text = "The server is busy. Please download the file after sometime.";
                        return;
                    }
                    //}
                }
            }

            if (filesfind == false)
            {
                Lblmsg.Text = "Files Not Found to Download.";
                errorid.Visible = true;
                return;
            }

            //Check for the newly uploaded files
            filetotal = new FileInfo(zipFilePath);
            if (filetotal.Exists)
            {
                for (int i = 0; i < 5; i++)
                {
                    if (fPath[i] != null)
                    {
                        tempfile = new FileInfo(fPath[i]);
                        if (tempfile.Exists)
                        {
                            if (tempfile.LastWriteTime > filetotal.LastWriteTime)
                            {
                                flagcreate = true;
                                break;
                            }
                        }
                    }
                }
            }
            else
            {
                flagcreate = true;
            }

            if (flagcreate)
            {
                try
                {
                    Document newDocument = new Document();
                    PdfWriter pdfWriter = PdfWriter.GetInstance(newDocument, new FileStream(pdfFilePath, FileMode.Create));
                    newDocument.Open();
                    PdfContentByte pdfContentByte = pdfWriter.DirectContent;
                    int currentPage = 1;
                    bool pdfNewPageFlag = true;
                    int pdfPageCount = 0;
                    PdfOutline root = pdfContentByte.RootOutline;

                    float ratio;
                    float w0;
                    float h0;
                    float w1;
                    float h1;

                    string fname;
                    bool flag = true;
                    bool fileexists = false;
                    int count = 0;

                    for (int i = 0; i < 5; i++)
                    {
                        if (fPath[i] != null)
                        {
                            if (File.Exists(fPath[i]))
                            {
                                fileexists = true;
                                break;
                            }
                        }
                    }

                    if (fileexists)
                    {
                        w0 = newDocument.PageSize.Width - 50;
                        h0 = newDocument.PageSize.Height - 10;

                        PdfOutline oline1 = new PdfOutline(root, PdfAction.GotoLocalPage(1, new PdfDestination(PdfDestination.XYZ, -1, 10000, 0), pdfWriter), "Discharge Summary and Reports", true);

                        for (int i = 0; i < 5; i++)
                        {
                            if (fPath[i] != null)
                            {
                                if (File.Exists(fPath[i]))
                                {
                                    filetotal = new FileInfo(fPath[i]);
                                    fname = (filetotal.FullName.Remove(0, fixedpath.Length + refno.Length));
                                    fext = filetotal.Extension.ToLower();
                                    if (fext == ".pdf")
                                    {
                                        PdfReader inputdoc = new PdfReader(fPath[i]);
                                        count = inputdoc.NumberOfPages;
                                        for (int page = 1; page <= count; page++)
                                        {
                                            newDocument.NewPage();
                                            newDocument.SetPageSize(new iTextSharp.text.Rectangle(PageSize.A3));
                                            pdfPageCount++;
                                            if (pdfNewPageFlag == true)
                                            {
                                                PdfOutline oline11 = new PdfOutline(oline1, PdfAction.GotoLocalPage(pdfPageCount, new PdfDestination(PdfDestination.XYZ, -1, 10000, 0), pdfWriter), fname);
                                                pdfNewPageFlag = false;
                                            }

                                            PdfImportedPage importedPage = pdfWriter.GetImportedPage(inputdoc, page);
                                            pdfContentByte.AddTemplate(importedPage, 0, 0);
                                        }
                                        flag = true;
                                        inputdoc.Close();
                                    }
                                    else if (fext == ".jpg" || fext == ".jpeg" || fext == ".gif" || fext == ".png" || fext == ".tif" || fext == ".tiff" || fext == ".bmp")
                                    {
                                        newDocument.NewPage();
                                        pdfPageCount++;
                                        iTextSharp.text.Image gif = iTextSharp.text.Image.GetInstance(fPath[i]);
                                        h1 = gif.Height;
                                        w1 = gif.Width;
                                        ratio = h1 / w1;

                                        if (w1 > w0)
                                        {
                                            w1 = w0;
                                            h1 = ratio * w0;
                                        }
                                        if (h1 > h0)
                                        {
                                            h1 = h0;
                                            w1 = 1 / ratio * h0;
                                        }

                                        gif.ScaleToFit(w1, h1);
                                        newDocument.Add(gif);
                                        PdfOutline oline11 = new PdfOutline(oline1, PdfAction.GotoLocalPage(pdfPageCount, new PdfDestination(PdfDestination.XYZ, -1, 10000, 0), pdfWriter), fname);
                                        pdfNewPageFlag = false;
                                    }
                                }
                                pdfNewPageFlag = true;
                            }
                        }
                    }

                    

                    newDocument.Close();

                    if (File.Exists(pdfFilePath))
                    {
                        //Zipping consolidated pdf file
                        ZipOutputStream zipOut = new ZipOutputStream(File.Create(zipFilePath));
                        ZipEntry entry;
                        FileStream sReader;
                        byte[] buff;

                        filetotal = new FileInfo(pdfFilePath);

                        entry = new ZipEntry(filetotal.Name);
                        sReader = File.OpenRead(pdfFilePath);
                        buff = new byte[Convert.ToInt32(sReader.Length)];
                        sReader.Read(buff, 0, (int)sReader.Length);
                        entry.DateTime = filetotal.LastWriteTime;
                        entry.Size = sReader.Length;
                        sReader.Close();
                        zipOut.PutNextEntry(entry);
                        zipOut.Write(buff, 0, buff.Length);

                        zipOut.Finish();
                        zipOut.Close();
                        //Remove consolidated pdf file
                        filetotal.Delete();
                    }
                }
                catch (Exception ex)
                {
                    isopen = false;
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Consolidated PDF file cannot be generated... Please download individual files !!');", true);
                    //Added by Karthick Hiding error log from user on 16/03/2016
                    //LblMsg.Text = Err_Text;
                    //appErr.Err_Log_Write("LbDownloadAll_OnClick ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
                } 
            }

            if (isopen)
            {
                //Transmit consolidated zip file
                filetotal = new FileInfo(zipFilePath);
                if (filetotal.Exists)
                {
                    Response.Clear();
                    Response.AddHeader("Content-Disposition", "attachment; filename=" + filetotal.Name);
                    Response.AddHeader("Content-Length", filetotal.Length.ToString());
                    Response.ContentType = "application/octet-stream";
                    //  Response.ContentType = "application/pdf";
                    Response.TransmitFile(filetotal.FullName);
                    Response.End();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Uploaded file(s) doesn\\'t exist !!');", true);
                }
            }
        }
        catch (HttpException ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            //LblMsg.Text = Err_Text;
            //appErr.Err_Log_Write("LbDownloadAll_OnClick ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //Added by Karthick Hiding error log from user on 16/03/2016
            //LblMsg.Text = Err_Text;
            //appErr.Err_Log_Write("LbDownloadAll_OnClick ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {
            if (dt != null) dt.Dispose();
            if (Directory.Exists(TempPath))
            {
                Directory.Delete(TempPath, true);
            }
        }


    }

    protected void GridViewShowUploadedFiles_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            LinkButton lnkUpload = e.Row.Cells[11].FindControl("lblDocument1") as LinkButton;
            ScriptManager.GetCurrent(this).RegisterPostBackControl(lnkUpload);
        }
    }
    protected string sendSMSNew(string mobileno,string message)
    {
        string sLine = "";
        try
        {
            string sURL;
            sURL = ("https://alerts.solutionsinfini.com/api/v4/?method=sms&api_key=Abb907981202a9aa29f6a3055f1b6f4a8&to=" + mobileno + "&sender=CMCHIS" +
            "&message=" + HttpUtility.UrlEncode(message));
            WebRequest wrGETURL;
            wrGETURL = WebRequest.Create(sURL);
            Stream objStream;
            objStream = wrGETURL.GetResponse().GetResponseStream();// .GetResponseStream();
            StreamReader objReader = new StreamReader(objStream);
            //int i = 0;
            sLine = objReader.ReadLine();
            //if (!(sLine == null))
            //{
            //    MsgBox(sLine);
            //}
        }
        catch (Exception ex)
        {
            sLine = ex.ToString();
        }
        return sLine;
    }
    protected void btn_Generate_Click(object sender, EventArgs e)
    {
        Lblmsg.Text = string.Empty;
        errorid.Visible = false;
        if (!(txtCaptcha.Text.Trim().Length == 6))
        {
            Lblmsg.Text = "Please Enter 6 Digit Captcha Value !!!";
            errorid.Visible = true;
            return;
        }

        if (Session["captcha"].ToString() != txtCaptcha.Text)
        {
            Lblmsg.Text = "Invalid Captcha Code";
            errorid.Visible = true;
            return;
        }
        //else
        //{
        //    Lblmsg.Text = "Valid Captcha Code";
        //    errorid.Visible = true;
        //}
        //FillCapctha();

        
        string urn = txtSearchURN.Text.Trim();
        string mobile = txtMobileNo.Text.Trim();
        string findValues = "N";
        //clearContent();
        if (!(urn.Length > 3))
        {
            Lblmsg.Text = "Please Enter Valid URN No !!!";
            errorid.Visible = true;
            return;
        }
        if (!(mobile.Length == 10))
        {
            Lblmsg.Text = "Please Enter Valid 10 Digit Mobile No !!!";
            errorid.Visible = true;
            return;
        }




        DataTable dt = new DataTable();
        objClaimsBAL = new ClaimsBAL();
        dt = objClaimsBAL.FillClaims_DischargeDetails(urn);
        string discharge_Confirm = String.Empty;
        if (dt.Rows.Count > 0)
        {            
            GridViewShowUploadedFiles.Columns[6].Visible = true;
            GridViewShowUploadedFiles.Columns[7].Visible = true;
            GridViewShowUploadedFiles.Columns[8].Visible = true;
            GridViewShowUploadedFiles.Columns[9].Visible = true;
            GridViewShowUploadedFiles.Columns[10].Visible = true;
            GridViewShowUploadedFiles.Columns[11].Visible = true;
            GridViewShowUploadedFiles.DataSource = dt;
            GridViewShowUploadedFiles.DataBind();
            GridViewShowUploadedFiles.Columns[6].Visible = false;
            GridViewShowUploadedFiles.Columns[7].Visible = false;
            GridViewShowUploadedFiles.Columns[8].Visible = false;
            GridViewShowUploadedFiles.Columns[9].Visible = false;
            GridViewShowUploadedFiles.Columns[10].Visible = false;
            GridViewShowUploadedFiles.Columns[11].Visible = false;
            GridViewShowUploadedFiles.Visible = false;
            discharge_Confirm = dt.Rows[0]["DISCHARGE_CONFIRM"].ToString();
            findValues = "Y";
        }
        else
        {
            Lblmsg.Text = "Records Not Found. Not Allowed to view the details.";
            errorid.Visible = true;
            GridViewShowUploadedFiles.DataSource = null;
            GridViewShowUploadedFiles.DataBind();

        }

        //if (!(discharge_Confirm.Equals("Y")))
        //{
        //    Lblmsg.Text = "Not Allowed to view the details.";
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Not Allowed to view the details. !!!');", true);
        //    return;
        //}
        if (findValues.Equals("Y"))
        {
            string numbers = "1234567890";
            int length = 6;
            string otp = string.Empty;
            for (int i = 0; i < length; i++)
            {
                string number = string.Empty;
                do
                {
                    int index = new Random().Next(0, numbers.Length);
                    number = numbers.ToCharArray()[index].ToString();
                } while (otp.IndexOf(number) != -1);
                otp += number;
            }
            ViewState["OTP"] = otp;

            //SMS integration On 28-May-2013 (Raj Sharma)
            string mstpacode = string.Empty;
            string userid = Convert.ToString(Session["userid"]);
            MasterTypeBAL objMasterTypeBAL = new MasterTypeBAL();
            DataTable smsContentDt = new DataTable();
            //mstpacode = objMasterTypeBAL.GetMasterTypeDataSet("SMSD", "HSPRINT");
            string msg = ""; //added by Nithya on 31/7/2014 - show exception
            //entitycode = Convert.ToString(Session["entitycode"]);

            int smsLang = 0;
            SMSEmailFooterMsgBAL objSMSEmailFooterMsgBAL = new SMSEmailFooterMsgBAL();

            smsContentDt = objSMSEmailFooterMsgBAL.getSMSContent(payercode, "MHR", "DOWNLOAD");

            //Lblmsg.Text = "otp" + otp + "smscount" + smsContentDt.Rows.Count + "  ";
            //errorid.Visible = true;
            //string refid = "DS_" + otp;
            if (smsContentDt.Rows.Count > 0)
            {
                if (smsContentDt.Rows[0][2] != null)
                {

                    smsLang = Convert.ToInt16(smsContentDt.Rows[0][2]);
                    switch (smsLang)
                    {
                        case 1:
                            SendSMS(payercode, "USER", "MHR", txtSearchURN.Text.Trim(), otp, txtMobileNo.Text.Trim(), "DOWNLOAD", Convert.ToString(smsContentDt.Rows[0][1]), "ENGLISH");
                            break;
                        case 2:
                            SendSMS(payercode, "USER", "MHR", txtSearchURN.Text.Trim(), otp, txtMobileNo.Text.Trim(), "DOWNLOAD", Convert.ToString(smsContentDt.Rows[0][0]), "OTHERS");
                            break;
                        case 3:
                            SendSMS(payercode, "USER", "MHR", txtSearchURN.Text.Trim(), otp, txtMobileNo.Text.Trim(), "DOWNLOAD", Convert.ToString(smsContentDt.Rows[0][1]), "ENGLISH");
                            SendSMS(payercode, "USER", "MHR", txtSearchURN.Text.Trim(), otp, txtMobileNo.Text.Trim(), "DOWNLOAD", Convert.ToString(smsContentDt.Rows[0][0]), "OTHERS");
                            break;
                        default:
                            break;

                    }
                }
                txtSearchURN.Enabled = false;
                txtMobileNo.Enabled = false;
                txtCaptcha.Enabled = false;
                btnRefresh.Enabled = false;
                txtOTP.Enabled = true;
                btn_View.Visible = true;
                btn_Clear.Enabled =false;
                //btn_Generate.Visible = false;
            }
           
            //lblOTP.Text = otp;
        }
        

    }

    private void SendSMS(string entitycode, string userid, string ResTPAStatus, string refno, string pname, string pMobile, string trantype, string smsContent, string msgLang)
    {
        try
        {
            string enableStatus = "N";
            MasterTypeBAL objMasterTypeBAL = new MasterTypeBAL();
            string tpacode = objMasterTypeBAL.GetMasterTypeDataSet("SMSD", "HSPRINT");
            if (Convert.ToString(tpacode).Equals(entitycode))
            {
                enableStatus = "Y";
            }
            DataTable dt = new DataTable();
            SMSEmailFooterMsgBAL objSMSEmailFooterMsgBAL = new SMSEmailFooterMsgBAL();
            string stauts = string.Empty;
            System.Text.StringBuilder sb = new System.Text.StringBuilder(smsContent);
            sb.Replace("<OTP>", pname);
            //sb.Replace("<Complaintno>", refno);
            //Added by Nithya on 16/11/2015 - sms audit trail
            string seqNo = objSMSEmailFooterMsgBAL.InsertSMSAuditTrail(entitycode, userid, pMobile, Convert.ToString(sb), refno, ResTPAStatus, trantype, enableStatus, msgLang);
            //string smsStatus = sendSMSNew(pMobile, Convert.ToString(sb));
            //objSMSEmailFooterMsgBAL.UpdateSMSResponse(smsStatus, seqNo);
            //SMS to Beneficiary
            //objSMSEmailFooterMsgBAL.SMSGen(entitycode, userid, pMobile, Convert.ToString(sb), refno, ResTPAStatus, trantype, out stauts);
        }
        catch (Exception ex)
        {
            throw ex;
        }

    }
}

