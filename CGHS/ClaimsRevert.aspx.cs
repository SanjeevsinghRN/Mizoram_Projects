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
using System.Threading;

public partial class CGHS_ClaimsRevert : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    HelperBAL objhelperBAL = null;
    ClaimsBAL objClaimsBAL = null;
    ClaimsRevertBO objClaimsRevertBO = null;
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();

    UnZipFile objUnZipFile = new UnZipFile();
    DownloadBAL fBAL = new DownloadBAL();
    int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);
    int Uploadinmb = 0;
    int upload_filelength = Convert.ToInt32(ConfigurationManager.AppSettings["upload_filelength"]);
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    string decrefno = null;
    string decPatientname = null;
    string decReqType = "IP";
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        DataTable dt = null;
        try
        {
            objhelperBAL = new HelperBAL();
            if (Session["userid"] == null || Session["AuthToken"] == null || Request.Cookies["AuthToken"] == null)
            {
                Response.Redirect(logoutUrlSession);
            }
            else if (Session["AuthToken"] != null && Request.Cookies["AuthToken"] != null && !Session["AuthToken"].ToString().Equals(Request.Cookies["AuthToken"].Value))
            {
                Response.Redirect(logoutUrlSession);
            }
            else if (!objUserBAL.isPageExits(Session["entitytype"].ToString(), Session["userrole"].ToString(), System.IO.Path.GetFileName(Request.Path)))
            {
                Response.Redirect(logoutUrl);
            }
            else
            {
                if (Request.QueryString["refno"] != null)
                {
                    decrefno = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"]);
                }
                if (Request.QueryString["Patientname"] != null)
                {
                    decPatientname = QueryStringModule.DecryptParam("Patientname", Request.QueryString["Patientname"]);
                }
                if (Request.QueryString["reqtype"] != null)
                {
                    decReqType = QueryStringModule.DecryptParam("reqtype", Request.QueryString["reqtype"]);
                }
                string refno = "";
                if (!IsPostBack)
                {
                    objClaimsBAL = new ClaimsBAL();
                    string entitytype = Convert.ToString(Session["entitytype"]);
                    string userRole = Convert.ToString(Session["userRole"]);
                    refno = Convert.ToString(decrefno);

                    tr_DDate.Visible = true;

                    dt = objClaimsBAL.getClaimsWithEft(refno, decReqType);
                    string claimstatus = string.Empty;
                    string eftFileID = string.Empty;
                    if (dt.Rows.Count > 0)
                    {
                        claimstatus = dt.Rows[0]["CLAIMSTATUS"].ToString().Trim();
                        eftFileID = dt.Rows[0]["EFTFILEID"].ToString().Trim();

                        if ((userRole.ToLower().Equals("payer financemanager") || userRole.ToLower().Equals("payer master manager")) && claimstatus.ToLower().Contains("head"))
                        {
                            tr_DDate.Visible = true;
                        }
                        else
                        {
                            tr_DDate.Visible = false;
                        }
                        if (eftFileID.Length > 0)
                        {
                            tr_DDate.Visible = false;
                            lblMsg.Text = "EFT has been submitted. You can not Revert.";
                        }
                    }
                    dt.Clear();
                    if (decrefno != null)
                    {

                        if (refno.Length > 3 && refno.Length < 31)
                        {
                            if (objhelperBAL.CheckBlackList(refno))
                            {
                                Session["msg"] = "Invalid Ref No.";
                                Server.Transfer("ClaimTPA.aspx", false);
                            }
                            else
                            {
                                LBLRefId.Text = refno;
                                if (decPatientname != null)
                                {
                                    LBLPatientName.Text = Convert.ToString(decPatientname);
                                }

                                dt = objClaimsBAL.getClaimsRevert(refno);
                                if (dt.Rows.Count > 0)
                                {
                                    GV_Updatedate.DataSource = dt;
                                    GV_Updatedate.DataBind();
                                }
                            }
                        }
                    }
                }
            }
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMsg.Text = Err_Text;
            appErr.Err_Log_Write("Page Load ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");

        }
        catch (Exception ex)
        {
            lblMsg.Text = Err_Text;
            appErr.Err_Log_Write("Page Load ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");

        }
        finally
        {
            if (dt != null) dt.Dispose();
            if (objClaimsBAL != null) objClaimsBAL = null;
        }
    }


    protected void LBFile1_Click(object sender, EventArgs e)
    {
        try
        {
            string filename = LBFile1.Text.Trim();
            Download_Click(filename);
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMsg.Text = Err_Text;
            appErr.Err_Log_Write("LBFile1_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");
        }
        catch (Exception ex)
        {
            lblMsg.Text = Err_Text;
            appErr.Err_Log_Write("LBFile1_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");
        }
    }

    protected void Download_Click(string filename)
    {
        string mainPath = decReqType == "OP" ? "OPCLAIMS" : "CLAIMS";
        byte[] returnFile = fBAL.downloadFiles(mainPath, filename);   //added by Karthick on 15-12-2014 - file upload download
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
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('This file does not exist in the Server.');", true);
        }
    }

    protected void BtnUpdateDate_update(object sender, EventArgs e)
    {
        string pmjayDateFormat = "yyyy-MM-dd HH:mm:ss";
        string trnDate = DateTime.Now.ToString(pmjayDateFormat);
        DataTable dt = null;
        try
        {
            string refno = Convert.ToString(decrefno);
            string entitytype = Convert.ToString(Session["entitytype"]);
            objClaimsBAL = new ClaimsBAL();
            objClaimsRevertBO = new ClaimsRevertBO();
            if (entitytype.Equals("T"))
            {
                if (validation())
                {
                    string CreatedBy = Convert.ToString(Session["userid"]);
                    string userrole = Convert.ToString(Session["userrole"]);

                    if (!String.IsNullOrEmpty(refno))
                    {
                        objClaimsRevertBO.REFNO = refno;
                        objClaimsRevertBO.ENTITYCODE = Convert.ToString(Session["entitycode"]);
                        objClaimsRevertBO.CREATEDBY = Convert.ToString(Session["userid"]);
                        FileUpload[] FileUploadDoc = new FileUpload[1] { fupUploadFiles1 };
                        string[] ArrFileNames = new string[1];
                        ArrFileNames = UploadDocuement(FileUploadDoc, refno);
                        if (Convert.ToString(ArrFileNames[0]) != null)
                        {
                            objClaimsRevertBO.UPLOADFILE1 = Convert.ToString(ArrFileNames[0]);
                        }
                        else if (LBFile1.Text.Length > 0)
                        {
                            objClaimsRevertBO.UPLOADFILE1 = LBFile1.Text.Trim();
                        }
                        else
                        {
                            objClaimsRevertBO.UPLOADFILE1 = string.Empty;
                        }

                        string remarks = txtRemarks.Text.Trim();
                        if (remarks.Length > 500)
                        {
                            remarks = remarks.Substring(0, 500);
                        }
                        objClaimsRevertBO.REMARKS = remarks;

                        #region PmJay Transaction                        
                        string jsonPmjay = string.Empty;
                        PmJayBAL ObjPmJayBAL = new PmJayBAL();
                        PmJayTransactionBO PmJayTranBO = new PmJayTransactionBO();
                        #endregion

                        string reff_no = string.Empty;
                        string pmjay_reff_no = string.Empty;
                        DataTable dtRefNos = new DataTable();
                        dtRefNos = objClaimsBAL.SaveClaimsRevert(decReqType, objClaimsRevertBO, PmJayTranBO, jsonPmjay, trnDate);

                        if (dtRefNos.Rows.Count > 0)
                        {
                            reff_no = dtRefNos.Rows[0][0].ToString();
                            pmjay_reff_no = dtRefNos.Rows[1][0].ToString();
                            if (pmjay_reff_no.Length > 0)
                            {
                                string loc = decReqType == "OP" ? "CLAIMS_DC" : "CLAIMS";
                                //if (decReqType.Equals("CLAIMS"))
                                //{
                                    ObjPmJayBAL.testTransactionService(loc, PmJayTranBO, pmjay_reff_no);
                                //}
                            }
                        }                       

                        if(reff_no.Length>0)
                            Session["msg"] = refno +  " reverted Successfully.";
                        else
                            Session["msg"] = refno + " cannot be reverted now, please check case details.";
                    }
                    else
                    {
                        Session["msg"] = refno +  " cannot be reverted now, please try after some time.";
                    }

                    lblMsg.Text = Session["msg"].ToString();
                    txtRemarks.Text = "";
                    BtnUpdateDate.Visible = false;                    
                }
            }

            dt = objClaimsBAL.getClaimsRevert(refno);
            GV_Updatedate.DataSource = dt;
            GV_Updatedate.DataBind();
        }
        catch (ThreadAbortException ex)
        {
        }
        catch (HttpException ex)
        {
            lblMsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnUpdateDate_update ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team.");

        }
        catch (Exception ex)
        {
            lblMsg.Text = Err_Text;
            appErr.Err_Log_Write("BtnUpdateDate_update ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team.");

        }
        finally
        {
            if (dt != null) dt.Dispose();
        }

    }
    #endregion

    #region PRIVATE Methods
    private bool validation()
    {
        HelperBAL objHelperBAL = new HelperBAL();
        string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();

        if (txtRemarks.Text.Trim().Length < 5)
        {
            lblMsg.Text = "Please Enter the remarks minimum 5 characters.";
            return false;
        }
        if (txtRemarks.Text.Trim().Length > 0)
        {
            if (!objHelperBAL.checkSpecialChar(txtRemarks.Text.Trim()))
            {
                lblMsg.Text = specialCharError + " in Remarks.";
                return false;
            }
        }

        FileUpload[] upfileControls = { fupUploadFiles1 };
        string chkname = "";
        string refno = string.Empty;
        if (decrefno != null)
        {
            refno = decrefno.ToString().Trim();
        }

        //if (fupUploadFiles1.PostedFile.FileName == "" && LBFile1.Text.ToString() == "")
        //{
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Upload File(s).');", true);
        //    return false;
        //}

        for (int i = 0; i < upfileControls.Length; i++)
        {
            if (upfileControls[i].PostedFile != null)
            {
                chkname = System.IO.Path.GetFileName(upfileControls[i].PostedFile.FileName);
                if (chkname != "")
                {
                    for (int k = 0; k < upfileControls.Length; k++)
                    {
                        if (i != k && upfileControls[k].PostedFile != null)
                        {
                            if (upfileControls[i].PostedFile.FileName.ToLower().Equals(upfileControls[k].PostedFile.FileName.ToLower()))
                            {
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The fileName " + upfileControls[k].PostedFile.FileName + " contains dupliacte...');", true);
                                return false;
                            }
                        }
                    }
                    if (upfileControls[i].PostedFile.FileName.Length > upload_filelength)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The fileName " + upfileControls[i].PostedFile.FileName + " length should be less than or equal to " + upload_filelength + ". Please rename and upload... ');", true);
                        return false;
                    }

                    if (LBFile1.Text.ToLower().Equals(refno.ToLower() + "_1_" + upfileControls[i].PostedFile.FileName.ToLower()))
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The fileName already uploaded... ');", true);
                        return false;
                    }
                    if ((upfileControls[i].PostedFile.ContentLength > 0) && (upfileControls[i].PostedFile.ContentLength < UploadFileMaxSize))
                    {
                        if (objUnZipFile.CheckFileExtension(upfileControls[i]) == false)
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Only pdf, jpg and jpeg File Format is Allowed. Please check file " + upfileControls[i].PostedFile.FileName + ".');", true);
                            return false;
                        }
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('File cannot be uploaded...Size should be less than " + Uploadinmb + " MB ');", true);
                        return false;
                    }
                }
            }

        }
        //END

        return true;
    }

    private string[] UploadDocuement(FileUpload[] FileUploadDoc, string reffno)
    {
        string ext = string.Empty;
        string[] ArrFileNames = new string[2];
        string strFilename = string.Empty;
        int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);

        for (int i = 0; i < FileUploadDoc.Length; i++)
        {
            if (FileUploadDoc[i].HasFile)
            {
                string mainPath =  decReqType == "OP" ? "OPCLAIMS" : "CLAIMS";
                string SaveLocation = fBAL.getUploadPath(mainPath);
                strFilename = "";
                ext = System.IO.Path.GetExtension(FileUploadDoc[i].PostedFile.FileName);
                strFilename = System.IO.Path.GetFileName(FileUploadDoc[i].PostedFile.FileName);
                strFilename = objUnZipFile.ReplaceSpecialCharacters(strFilename);
                if (reffno.Length < 3)
                {
                    reffno = LBLRefId.Text.Trim();
                }

                //hidRefno.Value
                strFilename = reffno + "_1_" + strFilename;
                if (strFilename.Length > 200)
                {
                    strFilename = strFilename.Substring(0, 196);
                    strFilename = strFilename + "...";
                }
                if ((FileUploadDoc[i].PostedFile.ContentLength > 0) && (FileUploadDoc[i].PostedFile.ContentLength < UploadFileMaxSize))
                {
                    SaveLocation = SaveLocation + strFilename;
                    FileUploadDoc[i].PostedFile.SaveAs(SaveLocation);
                    ArrFileNames[i] = strFilename;
                    strFilename = "";
                }
                else
                {
                    ArrFileNames[i] = "";
                }
            }
        }
        return ArrFileNames;
    }

    #endregion
}
