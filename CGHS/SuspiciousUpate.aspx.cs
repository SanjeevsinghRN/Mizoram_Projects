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

public partial class CGHS_SuspiciousUpate : System.Web.UI.Page
{
    #region PRIVATE FIELDS
     HelperBAL objhelperBAL = null;
     PreAuthBAL objPreAuthBAL = null;
     MasterTypeBAL objMasterTypeBAL = null;

    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();

    UnZipFile objUnZipFile = new UnZipFile();
    DownloadBAL fBAL = new DownloadBAL();
    int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);
    int upload_filelength = Convert.ToInt32(ConfigurationManager.AppSettings["upload_filelength"]);
    int Uploadinmb = 0;

     string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
     string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();

    UserBAL objUserBAL = new UserBAL();
     string decrefno = null;
     string decPatientname = null;
    string specialCharError = "";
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

                if (!IsPostBack)
                {
                    //Page.Form.Attributes.Add("enctype", "multipart/form-data");

                    specialCharError = objhelperBAL.SpecialCharacterErrorMsg();                    
                    string entitytype = Convert.ToString(Session["entitytype"]);
                    string userRole = Convert.ToString(Session["userRole"]);
                    string entitycode = Convert.ToString(Session["entitycode"]);
                    string refno = Convert.ToString(decrefno);

                    BtnUpdateDate.Visible = false;                    

                    if (decrefno != null)
                    {

                        if (refno.Length > 3 && refno.Length < 31)
                        {
                            if (objhelperBAL.CheckBlackList(refno))
                            {
                                Session["msg"] = "Invalid Ref No.";
                                lblMsg.Text= "Invalid Ref No.";
                            }
                            else
                            {

                                LBLRefId.Text = refno;
                                if (decPatientname != null)
                                {
                                    LBLPatientName.Text = Convert.ToString(decPatientname);
                                }

                                string SuspiciousEnable = "N";
                                string cachekey = entitycode + "EnableSuspicious";
                                if (Cache[cachekey] == null)
                                {
                                    objMasterTypeBAL = new MasterTypeBAL();
                                    DataTable dtSUSP = objMasterTypeBAL.GetMasterTypeData("SUSP", entitycode);
                                    if (dtSUSP.Rows.Count > 0)
                                    {
                                        if (dtSUSP.Rows[0]["MASTER_DATA"].ToString().ToUpper() == "Y")
                                        {
                                            SuspiciousEnable = "Y";
                                        }
                                    }
                                    HttpRuntime.Cache.Insert(cachekey, SuspiciousEnable, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
                                }
                             if (Convert.ToString(Cache[cachekey]) == "Y" && userRole.ToLower().Equals("approver") || userRole.ToLower().Equals("cmo") || userRole.ToLower().Equals("claims head"))
                                {
                                    BtnUpdateDate.Visible = true;
                                }

                                objPreAuthBAL = new PreAuthBAL();
                                dt = objPreAuthBAL.FillSuspiciousGrid(refno);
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
        catch (HttpException ex)
        {
            lblMsg.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            lblMsg.Text = ex.ToString() + "There seems to be an Exception.";
        }
        finally
        {
            if (dt != null) dt.Dispose();
            if (objPreAuthBAL != null) objPreAuthBAL = null;
        }
    }

    protected void BtnUpdateDate_update(object sender, EventArgs e)
    {
        DataTable dt = null;
        try
        {
            objPreAuthBAL = new PreAuthBAL();
            string refno = Convert.ToString(decrefno);
            string entitytype = Convert.ToString(Session["entitytype"]);
            string userrole = Convert.ToString(Session["userrole"]);
            string userid = Convert.ToString(Session["userid"]);
           
            if (entitytype.Equals("T"))
            {
                if (validation())
                {
                    SuspiciousBO BO = new SuspiciousBO();
                    BO.REFNO = refno;
                    BO.CREATED_BY = Session["userid"].ToString();
                    BO.CREATED_ON = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    BO.SUSPICIOUS_DATE = txtSuspiciousDate.Value.Trim();
                    BO.SUSPICIOUS_TYPE = ddlSuspiciousType.SelectedIndex > 0 ?  ddlSuspiciousType.SelectedItem.Text : String.Empty;
                    BO.SUSPICIOUS_REMARKS = txtSuspiciousRemarks.Text.Trim();

                    FileUpload[] FileUploadDoc = new FileUpload[1] { fupUploadFiles1 };
                    string[] ArrFileNames = new string[1];
                    ArrFileNames = UploadDocuement(FileUploadDoc, refno);
                    if (Convert.ToString(ArrFileNames[0]) != null)
                    {
                        BO.SUSPICIOUS_FILE1 = Convert.ToString(ArrFileNames[0]);
                    }
                    else
                    {
                        BO.SUSPICIOUS_FILE1 = string.Empty;
                    }

                    BO.SUSPICIOUS_FILE2 = String.Empty;
                    
                    objPreAuthBAL.InsertSuspicious(BO, userrole);
                    lblMsg.Text = "The Suspicious entry is Updated.";
                }
            }

            dt = objPreAuthBAL.FillSuspiciousGrid(refno);
            GV_Updatedate.DataSource = dt;
            GV_Updatedate.DataBind();
        }
        catch (HttpException ex)
        {
            lblMsg.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            lblMsg.Text = ex.ToString() + "There seems to be an Exception.";
        }
        finally
        {
            if(dt != null) dt.Dispose();
        }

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
                string SaveLocation = fBAL.getUploadPath("PREAUTH");
                strFilename = "";
                ext = System.IO.Path.GetExtension(FileUploadDoc[i].PostedFile.FileName);
                strFilename = System.IO.Path.GetFileName(FileUploadDoc[i].PostedFile.FileName);
                strFilename = objUnZipFile.ReplaceSpecialCharacters(strFilename);
                if (reffno.Length < 3)
                {
                    reffno = LBLRefId.Text.Trim();
                }

                int rowCount = GV_Updatedate.Rows.Count + 1;

                strFilename = reffno + "_" + rowCount.ToString() + "_" + strFilename;
                if (strFilename.Length > 200)
                {
                    strFilename = strFilename.Substring(0, 196);
                    //strFilename = strFilename + "...";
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

    #region PRIVATE Methods

    protected void GV_Updatedate_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            string command = e.CommandName.ToString();
            if (command.Equals("Download"))
            {
                string Filename = e.CommandArgument.ToString();
                Download_Click(Filename);
            }
        }
        catch (ThreadAbortException ex)
        {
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
    protected void Download_Click(string filename)
    {
        byte[] returnFile = fBAL.downloadFiles("PREAUTH", filename);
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

    private bool validation()
    {
        string calender1 = txtSuspiciousDate.Value.Trim();
        DateTime dt1;
        CultureInfo culture = new CultureInfo("ru-RU");
        HelperBAL objHelperBAL = new HelperBAL();

        if (txtSuspiciousDate.Value.Trim().Length < 10)
        {
             lblMsg.Text = "Please Enter Suspicious Date.";
             return false;
        }
        if (txtSuspiciousDate.Value.Trim().Length == 10) 
        {
            if (!DateTime.TryParse(txtSuspiciousDate.Value.Trim(), culture, DateTimeStyles.None, out dt1))
            {
                lblMsg.Text = "Please Enter Valid Suspicious Date.";
                return false;
            }
        }
        if (txtSuspiciousDate.Value.Length > 0 && !objHelperBAL.checkDate(txtSuspiciousDate.Value.Trim()))
        {
            lblMsg.Text = "Suspicious Date format is wrong.";
            return false;
        }

        if (ddlSuspiciousType.SelectedIndex == 0)
        {
            lblMsg.Text = "Please Select Suspicious Type";
            return false;
        }

        if (txtSuspiciousRemarks.Text.Trim().Length == 0)
        {
            lblMsg.Text = "Please Enter Suspicious Remarks";
            return false;
        }

        if (txtSuspiciousRemarks.Text.Trim().Length > 0 && !objhelperBAL.checkSpecialChar(txtSuspiciousRemarks.Text.Trim()))
        {
            lblMsg.Text = specialCharError + " in Suspicious Remarks.";
            return false;
        }


        FileUpload[] upfileControls = { fupUploadFiles1 };
        string chkname = "";
        string refno = string.Empty;
        if (decrefno != null)
        {
            refno = decrefno.ToString().Trim();
        }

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

    #endregion
}
