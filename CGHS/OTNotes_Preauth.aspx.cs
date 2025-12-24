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

public partial class CGHS_OTNotes_Preauth : System.Web.UI.Page
{
    HelperBAL objhelperBAL = new HelperBAL();
    HelperDateUI objHelperDateUI = null;
    PreAuthBAL objPreauthBAL = null;
    UnZipFile objUnZipFile = new UnZipFile();
    DownloadBAL fBAL = new DownloadBAL(); //added by Karthick on 15-12-2014 - file upload download
    int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);
    int Uploadinmb = 0;
    int NodayGapOtnoteDischarge = 3;
    int upload_filelength = Convert.ToInt32(ConfigurationManager.AppSettings["upload_filelength"]); // Added by karthi 04/05/2016
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    string decrefno = null;
    string decPatientname = null;

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            lblMsg.Text = "";
            Uploadinmb = ((UploadFileMaxSize / 1024) / 1024);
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
                if (!IsPostBack)
                {
                    string refno;
                    string entitytype = Convert.ToString(Session["entitytype"]);
                    string userRole = Convert.ToString(Session["userRole"]);



                    if (decrefno != null)
                    {
                        refno = Convert.ToString(decrefno);
                        if (refno.Length > 3 && refno.Length < 31)
                        {
                            if (objhelperBAL.CheckBlackList(refno))
                            {
                                Session["msg"] = "Invalid Ref No.";
                                Server.Transfer("HospitalPreauthInbox.aspx", false);
                            }
                            else
                            {
                                LBLRefId.Text = refno;
                                if (decPatientname != null)
                                {
                                    LBLPatientName.Text = Convert.ToString(decPatientname);
                                }
                                FillUploadOTNotesGrid(refno);
                                //checkOTNotesUploadStatus(refno);
                                if (entitytype.Equals("H"))
                                {
                                    if (userRole == "PreAuthorizer")
                                    {
                                        tr_Upload.Visible = true;
                                        checkOTNotesUploadStatus(refno);
                                    }
                                    else if (userRole == "Manager")
                                    {
                                        tr_Upload.Visible = true;
                                        checkOTNotesUploadStatus(refno);
                                    }
                                }
                            }
                        }
                    }

                }
            }
        }
        catch (HttpException ex)
        {
            lblMsg.Text = "There seems to be an Network exception. Please inform the IT Team !! ";
        }
        catch (Exception Ex)
        {
            lblMsg.Text = "There seems to be an exception. Please inform the IT Team !!" + Ex.ToString();
        }


    }
    
    protected void BtnUpload_Click(object sender, EventArgs e)
    {
        string filename = string.Empty;
        string refno = string.Empty;
        string hid = string.Empty;
        string SaveLocation = string.Empty;
        string createdBy = string.Empty;
        DateTime createdOn;
        string FileExt = string.Empty;

        try
        {
            objPreauthBAL = new PreAuthBAL();
            objHelperDateUI = new HelperDateUI();

            refno = Convert.ToString(decrefno);
            hid = Convert.ToString(GetUploadOTNotesMaxHid(refno));
            createdBy = Convert.ToString(Session["userid"]);
            createdOn = objHelperDateUI.IndiaToUS(DateTime.Now.ToString());

            FileExt = System.IO.Path.GetExtension(FileOtNotes.PostedFile.FileName);
            if (FileOtNotes.PostedFile.FileName.Length > upload_filelength)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The fileName " + FileOtNotes.PostedFile.FileName + " length should be less than or equal to " + upload_filelength + ". Please rename and upload... ');", true);
                return;
            }
            if ((FileOtNotes.PostedFile.ContentLength > 0) && (FileOtNotes.PostedFile.ContentLength < UploadFileMaxSize))
            {
                //string fileExt = System.IO.Path.GetExtension(FileOtNotes.PostedFile.FileName);
                if (objUnZipFile.CheckFileExtension(FileOtNotes) == false)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Only pdf, jpg and jpeg File Format is Allowed . Please check file " + FileOtNotes.PostedFile.FileName + ".');", true);
                    return ;
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('File cannot be uploaded...Size should be less than " + Uploadinmb + " MB ');", true);
                return;
            }

            filename = refno + "_" + hid + "_OTFiles" + FileExt;
            string SaveLocationDir = fBAL.getUploadPath("PREAUTH"); //added by Karthick on 15-12-2014 - file upload download
            if (FileOtNotes.HasFile)
            {
                if (FileOtNotes.PostedFile.ContentLength > 0 && FileOtNotes.PostedFile.ContentLength < UploadFileMaxSize)
                {
                    filename = objUnZipFile.ReplaceSpecialCharacters(filename);
                    SaveLocation = SaveLocationDir + filename;
                    FileOtNotes.SaveAs(SaveLocation);
                    objPreauthBAL.InsertUploadOTNotesFile(refno, Convert.ToInt32(hid), filename, createdBy, DateTime.Now);
                    FillUploadOTNotesGrid(refno);
                }
            }
            else
            {
                lblMsg.Text = "Browse One File for Upload!!";
            }
            }
        catch (HttpException ex)
        {
            lblMsg.Text = "There seems to be an Network exception. Please inform the IT Team !! ";
        }
        catch (Exception Ex)
        {
            lblMsg.Text = "There seems to be an exception. Please inform the IT Team !!" + Ex.ToString();
        }

    }

    protected void GV_OTNotes_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            string command = e.CommandName.ToString();
            if (command.Equals("Download"))
            {
                string Filename = e.CommandArgument.ToString();
                LinkDownload_Click(Filename);
            }
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('There Seems to be an Network Exception');", true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('There Seems to be an Exception');", true);
        }
    }

    private int GetUploadOTNotesMaxHid(string refno)
    {
        int hid;
        try
        {
            objPreauthBAL = new PreAuthBAL();
            hid = objPreauthBAL.GetUploadOTNotesMaxHid(refno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return hid;
    }

    public void FillUploadOTNotesGrid(string refno)
    {
        DataTable dtTable = null;
        try
        {
            objPreauthBAL = new PreAuthBAL();
            dtTable = new DataTable();
            dtTable = objPreauthBAL.GetUploadOtNotesData(refno);
            if (dtTable.Rows.Count > 0)
            {
                GV_OTNotes.DataSource = dtTable;
                GV_OTNotes.DataBind();
            }
            else
            {
                lblMsg.Text = "No Items to Display!!";
            }
        }
        catch (Exception Ex)
        {
            throw;
        }
    }

    protected void LinkDownload_Click(string Filename)
    {
        byte[] returnFile = fBAL.downloadFiles("PREAUTH", Filename);   //added by Karthick on 15-12-2014 - file upload download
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
                Response.AddHeader("Content-Disposition", "attachment; filename=" + Filename);
                Response.AddHeader("Content-Length", returnFile.Length.ToString());
                Response.ContentType = "application/octet-stream";
                Response.BinaryWrite(returnFile);
                Response.End();
            }
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.alert('This file does not exist. !!');", true);
        }
    }

    public void checkOTNotesUploadStatus(string refno)
    {
        string claimstatus = string.Empty;
        string tratmenttype = string.Empty;
        string SurgeryDate = string.Empty;
        DateTime currentDate = DateTime.Today;
        objPreauthBAL = new PreAuthBAL();
        DataTable dtTable = null;

        dtTable = objPreauthBAL.checkOTNotesUploadStatus(refno);
        if (dtTable.Rows.Count > 0)
        {
            claimstatus = dtTable.Rows[0]["CLAIMSTATUS"].ToString();
            tratmenttype = dtTable.Rows[0]["TREATMENT_TYPE"].ToString();
            SurgeryDate = dtTable.Rows[0]["EXPECTED_DATE_SURGERY"].ToString();

            string entitytype = Convert.ToString(Session["entitytype"]);
            if (entitytype.Equals("H"))
            {
                if (claimstatus.Equals("UNSUBMITTED"))
                {
                    tr_Upload.Visible = true;
                }
                else if (tratmenttype.Equals("Surgical Management"))
                {
                    tr_Upload.Visible = true;
                }

                if (SurgeryDate.Trim().Length > 8)
                {
                    TimeSpan ts = currentDate - Convert.ToDateTime(SurgeryDate);
                    int days = ts.Days;
                    if (days > 0 && days <= NodayGapOtnoteDischarge)
                    {
                        tr_Upload.Visible = true;
                    }
                    else
                    {
                        tr_Upload.Visible = false;
                    }
                }
            }
        }
    }
}
