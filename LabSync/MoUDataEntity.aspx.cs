using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Globalization;

public partial class LabSync_MoUDataEntity : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    UnZipFile objUnZipFile = new UnZipFile();
    DownloadBAL fBAL = new DownloadBAL(); //added by Karthick on 15-12-2014 - file upload download
    int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]); // Added by karthi 28/04/2014
    int upload_filelength = Convert.ToInt32(ConfigurationManager.AppSettings["upload_filelength"]); // Added by karthi 04/05/2016
    int Uploadinmb = 0;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    int cachexp = 5;
    MoUDataEntityBAL MouBAL = null;
    PayerMOUBO MOUBO=null;
    HelperBAL HelpBAL = new HelperBAL();
    string decentitycode = null;
    string decENTITYNAME = null;
    string specialCharError = "";
    #endregion

    #region EVENT FIELDS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            ViewState["upload_size"] = UploadFileMaxSize.ToString();
            ViewState["upload_filelength"] = upload_filelength.ToString();
            Uploadinmb = ((UploadFileMaxSize / 1024) / 1024);
            lblupl_1.Text = "only in pdf, jpeg and jpg files, Size < " + Uploadinmb + " MB";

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
                specialCharError = HelpBAL.SpecialCharacterErrorMsg();
                if (Request.QueryString["entitycode"] != null)
                {
                    decentitycode = QueryStringModule.DecryptParam("entitycode", Request.QueryString["entitycode"]);
                }
                if (Request.QueryString["ENTITYNAME"] != null)
                {
                    decENTITYNAME = QueryStringModule.DecryptParam("ENTITYNAME", Request.QueryString["ENTITYNAME"]);
                }
                LBLMessage.Text = "";
                if (!IsPostBack)
                {
                    string userRole = Session["userrole"].ToString().Trim();

                    if ((decentitycode != null) && (decENTITYNAME != null))
                    {
                        string hospcode = Convert.ToString(decentitycode);
                        string hospname = Convert.ToString(decENTITYNAME);
                        if ((hospcode.Length > 2) && (hospcode.Length <= 50))
                        {
                            if ((HelpBAL.CheckBlackList(hospcode)) && (HelpBAL.CheckBlackList(hospname)))
                            {
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('LoginSync.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
                            }
                            else
                            {
                                LblEntity.Text = hospname;
                                FillMoUdetails();

                                if (userRole.Contains("Power User") || userRole.Contains("Admin") || userRole.Contains("Finance"))
                                {
                                    TabPlatform.Visible = true;
                                }
                                else
                                {
                                    GVMOUdata.Columns[6].Visible = false;
                                    GVMOUdata.Columns[7].Visible = false;
                                }
                            }
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('LoginSync.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
                        }
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('LoginSync.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            LBLMessage.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            LBLMessage.Text = ex.ToString();
        }
    }
    
    protected void BtnUpdateInvData_Click(object sender, EventArgs e)
    {
        MOUBO=new PayerMOUBO();
        MouBAL = new MoUDataEntityBAL();
        string msg = "";
        string msg1 = "";
        try
        {
            if (decentitycode != null)
            {
                if (FinalValidation())
                {                    
                    //string SaveLocation = ConfigurationManager.AppSettings["pgfilelocation"] + "\\";
                    string SaveLocation = fBAL.getUploadPath("PG");
                    string hospname = Convert.ToString(decENTITYNAME);
                    MOUBO.PAYERCODE = Convert.ToString(Session["entitycode"]);
                    MOUBO.PROVIDERCODE = Convert.ToString(decentitycode);
                    MOUBO.MOU_SDATE = txtFromDate.Value.Trim().Replace("/", "-");
                    MOUBO.MOU_ENDDATE = txtToDate.Value.Trim().Replace("/", "-");
                    MOUBO.MOUREMARKS = TxtBusinessRemark.Text.Trim();
                    MOUBO.PARTNER = TxtAgent.Text.Trim();
                    MOUBO.EMAIL = TxtMarketEmail.Text.Trim();

                    string fileName = "";
                    string fileExt = "";
                    if (MOUBO.MOUREMARKS.Length > 500)
                    {
                        MOUBO.MOUREMARKS = MOUBO.MOUREMARKS.Substring(0, 500);
                    }
                    if (fileReport.HasFile)
                    {
                        fileExt = System.IO.Path.GetExtension(fileReport.PostedFile.FileName);
                        //if (!(fileExt.ToLower().EndsWith(".doc") || fileExt.ToLower().EndsWith(".pdf")))
                        //{
                        //    LBLMessage.Text = "Only pdf and doc File Format is Allowed !!";
                        //}
                        fileName = "MoU" + "_" + MOUBO.PAYERCODE + "_" + MOUBO.PROVIDERCODE + "_" + MOUBO.MOU_SDATE + "_" + MOUBO.MOU_ENDDATE + fileExt;


                        if ((fileReport.PostedFile.ContentLength > 0) && (fileReport.PostedFile.ContentLength < UploadFileMaxSize))
                        {
                            SaveLocation = SaveLocation + fileName;
                            fileReport.PostedFile.SaveAs(SaveLocation);
                        }
                        else
                        {
                            fileName = "";
                            msg1 = " but MoU File " + fileName + " Cannot be Uploaded because file Size Should be Less Than 5MB !!";
                        }
                    }

                    if (BtnUpdateInvData.Text == "Update MoU Data")
                    {
                        if (fileName.Length > 3)
                        {
                          MOUBO.MOUFILE = fileName;
                        }
                        else
                        {
                           MOUBO.MOUFILE = Convert.ToString(ViewState["file"]);
                        }
                        MouBAL.SaveMoUdetails(MOUBO, "Update");
                        msg = " MoU Information has been Updated ";
                    }
                    else
                    {
                        MOUBO.MOUFILE = fileName;
                        MouBAL.SaveMoUdetails(MOUBO, "Insert");
                        msg = " MoU Information has been Created ";
                    }
                    clear();
                    LBLMessage.Text = " Entity:" + hospname + "'s" + msg + msg1;
                }
            }

            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Invalid Data..Check the Data !!');", true);
            }
        }
        catch (HttpException ex)
        {
            LBLMessage.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            LBLMessage.Text = ex.ToString();
        }
        finally
        {
            string cachkey = Session.SessionID + "_MoUDATAInsert";
            if (Cache[cachkey] != null)               
            { Cache.Remove(cachkey); }
            FillMoUdetails();
            MouBAL = null;
            MOUBO = null;
        }
    }

    protected void BtnCancelrenewal_Click(object sender, EventArgs e)
    {
        try
        {
            clear();
            foreach (GridViewRow gvrow in GVMOUdata.Rows)
            {
                LinkButton lbDownload = (LinkButton)gvrow.FindControl("lbReport");
                ScriptManager1.RegisterPostBackControl(lbDownload);
            }
        }   
        catch (HttpException ex)
        {
            LBLMessage.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            LBLMessage.Text = ex.ToString();
        }
    }

    protected void LBDownload_Click(object sender, EventArgs e)
    {
        try
        {
            string fixedpath = ConfigurationManager.AppSettings["pgfilelocation"] + "\\";
            string buff = Convert.ToString(ViewState["file"]);
            string path = fixedpath + buff;
            System.IO.FileInfo file = new System.IO.FileInfo(path);
            if (file.Exists)
            {
                Response.Clear();
                Response.AddHeader("Content-Disposition", "attachment; filename=" + file.Name);
                Response.AddHeader("Content-Length", file.Length.ToString());
                Response.ContentType = "application/octet-stream";
                Response.TransmitFile(file.FullName);
                Response.End();
            }
       
        }
        catch (HttpException ex)
        {
            LBLMessage.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            LBLMessage.Text = ex.ToString();
        }
    }

    protected void lbReport_OnCommand(object sender, CommandEventArgs e)
    {
        try
        {
            string fixedpath = ConfigurationManager.AppSettings["pgfilelocation"] + "\\";
            string fileName = e.CommandName.ToString();
            string path = fixedpath + fileName;
            System.IO.FileInfo file = new System.IO.FileInfo(path);
            if (file.Exists)
            {
                Response.Clear();
                Response.AddHeader("Content-Disposition", "attachment; filename=" + file.Name);
                Response.AddHeader("Content-Length", file.Length.ToString());
                Response.ContentType = "application/octet-stream";
                Response.TransmitFile(file.FullName);
                Response.End();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('This file does not exist in the Server!!');", true);
            }
        }
        catch (HttpException ex)
        {
            LBLMessage.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            LBLMessage.Text = ex.ToString();
        }

    }

    protected void GVMOUdata_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            BtnUpdateInvData.Text = "Update MoU Data";
            ViewState["file"] = GVMOUdata.SelectedDataKey.Values[0].ToString().Trim();
            txtFromDate.Value = GVMOUdata.SelectedRow.Cells[0].Text.Trim();
            txtFromDate.Disabled = true;
            txtToDate.Value = GVMOUdata.SelectedRow.Cells[1].Text.Trim();
            txtToDate.Disabled = true;
            TxtAgent.Text = GVMOUdata.SelectedRow.Cells[2].Text.Trim().Replace("&nbsp;", "");
            TxtMarketEmail.Text = GVMOUdata.SelectedRow.Cells[3].Text.Trim().Replace("&nbsp;", "");
            TxtBusinessRemark.Text = GVMOUdata.SelectedDataKey.Values[1].ToString().Trim();
            LBDownload.Text = GVMOUdata.SelectedDataKey.Values[0].ToString().Trim();
            foreach (GridViewRow gvrow in GVMOUdata.Rows)
            {
                LinkButton lbDownload = (LinkButton)gvrow.FindControl("lbReport");
                ScriptManager1.RegisterPostBackControl(lbDownload);
            }
        }
        catch (HttpException ex)
        {
            LBLMessage.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            LBLMessage.Text = ex.ToString();
        }
    }

    protected void GVMOUdata_OnRowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        MouBAL = new MoUDataEntityBAL();
        try
        {
            string hospname = Convert.ToString(decENTITYNAME);
            string hospcode = Convert.ToString(decentitycode);
            string entitycode = Convert.ToString(Session["entitycode"]);
            string sdate = GVMOUdata.Rows[e.RowIndex].Cells[0].Text.Trim();
            string enddate = GVMOUdata.Rows[e.RowIndex].Cells[1].Text.Trim();

            MouBAL.DeleteMoUdetails(entitycode, hospcode, sdate, enddate);

            string cachkey = Session.SessionID + "_MoUDATAInsert";
            if (Cache[cachkey] != null)
            { Cache.Remove(cachkey); }
            FillMoUdetails();

            LBLMessage.Text = " MoU Entry Deleted for Entity:" + hospname;
            clear();
        }
        catch (HttpException ex)
        {
            LBLMessage.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            LBLMessage.Text = ex.ToString();
        }
        finally
        {
            MouBAL = null; 
        }
    }

    protected void GVMOUdata_OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                LinkButton lbDownload = (LinkButton)e.Row.FindControl("lbReport");
                ScriptManager1.RegisterPostBackControl(lbDownload);

                if (((GridView)sender).DataKeys[e.Row.RowIndex].Value.ToString().Length < 3)
                {
                    ((LinkButton)e.Row.FindControl("lbReport")).Visible = false;
                }
                LinkButton btn = (LinkButton)e.Row.Cells[7].Controls[0];
                string Startdate = e.Row.Cells[0].Text.Trim();
                string enddate = e.Row.Cells[1].Text.Trim();
                btn.Attributes.Add("onclick", "javascript:return confirm('Are you sure you want to delete the MoU Start date " + Startdate + " and MoU End date " + enddate + " Record ?');");
            }
        }
        catch (HttpException ex)
        {
            LBLMessage.Text = "There seems to be Network Problem !!";
        }
        catch (Exception ex)
        {
            LBLMessage.Text = ex.ToString();
        }
    }

    #endregion

    #region PRIVATE METHODS
    private void FillMoUdetails()
    {
        MouBAL = new MoUDataEntityBAL();
        string hospcode = Convert.ToString(decentitycode);
        string entitycode = Convert.ToString(Session["entitycode"]);
        DataTable globalDataTable = null;
        try
        {
            globalDataTable = new DataTable();
            globalDataTable = MouBAL.FillMoUdetails(entitycode, hospcode);

            string cachkey = Session.SessionID + "_MoUDATAInsert";
            Cache.Insert(cachkey, globalDataTable, null, DateTime.Now.AddMinutes(5), TimeSpan.Zero);
            if (globalDataTable.Rows.Count < 0)
            {
                LBLMessage.Text = "There is no Item to Show";
            }
            GVMOUdata.DataSource = globalDataTable;
            GVMOUdata.DataBind();
        }
        finally
        {
            if (globalDataTable != null) { globalDataTable.Dispose(); }
            MouBAL = null;
        }
    }

    private bool FinalValidation()
    {
        string hospcode = Convert.ToString(decentitycode);
        string entitycode = Convert.ToString(Session["entitycode"]);
        DateTime dt1;
        CultureInfo culture = new CultureInfo("ru-RU");
        string cachkey = Session.SessionID + "_MoUDATAInsert";
        if (Cache[cachkey] == null)
        {
            FillMoUdetails();
        }
        DataTable dt = null;
        dt = (DataTable)Cache[cachkey];
        DateTime FIN_YEAR_TO1;
        DateTime FIN_YEAR_FROM1;
        double result = 0;
        if ((txtFromDate.Value.Trim().Length < 10) || (txtToDate.Value.Trim().Length < 10))
        {
            LBLMessage.Text = "Please Enter MoU Date.";
            return false;
        }
        if (!DateTime.TryParse(txtFromDate.Value.Trim(), culture, DateTimeStyles.None, out dt1))
        {
            LBLMessage.Text = "Please Enter MoU Start Date in date Format.";
            return false;
        }
        if (txtFromDate.Value.Length > 0 && !HelpBAL.checkDate(txtFromDate.Value.Trim()))
        {
            LBLMessage.Text = "Start Date format is wrong.";
            return false;
        }
        if (!DateTime.TryParse(txtToDate.Value.Trim(), culture, DateTimeStyles.None, out dt1))
        {
            LBLMessage.Text = "Please Enter MoU End Date in date Format.";
            return false;
        }
        if (txtToDate.Value.Length > 0 && !HelpBAL.checkDate(txtToDate.Value.Trim()))
        {
            LBLMessage.Text = "End Date format is wrong.";
            return false;
        }
        if (TxtAgent.Text.Trim().Length > 0 && !HelpBAL.checkSpecialChar(TxtAgent.Text.Trim()))
        {
            LBLMessage.Text = specialCharError + " in Marketing Partner/Agent.";
            return false;
        }
        if (TxtMarketEmail.Text.Trim().Length > 0 && !HelpBAL.IsEmail(TxtMarketEmail.Text.Trim()))
        {
            LBLMessage.Text = "Enter the valid Email Address.";
            return false;
        }
        if (TxtBusinessRemark.Text.Trim().Length > 0 && !HelpBAL.checkSpecialChar(TxtBusinessRemark.Text.Trim()))
        {
            LBLMessage.Text = specialCharError + " in Remarks.";
            return false;
        }


        FileUpload[] upfileControls = { fileReport };
        string chkname = "";
        for (int i = 0; i < 1; i++)
        {
            if (upfileControls[i].PostedFile != null)
            {
                chkname = System.IO.Path.GetFileName(upfileControls[i].PostedFile.FileName);
                if (chkname != "")
                {
                    //added by Karthick on 25-06-2015 - file upload validation same file name
                    //for (int k = 0; k < 1; k++)
                    //{
                    //    if (i != k && upfileControls[k].PostedFile != null)
                    //    {
                    //        if (upfileControls[i].PostedFile.FileName.ToLower().Equals(upfileControls[k].PostedFile.FileName.ToLower()))
                    //        {
                    //            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The fileName " + upfileControls[k].PostedFile.FileName + " contains dupliacte...');", true);
                    //            return false;
                    //        }
                    //    }
                    //}
                    if (upfileControls[i].PostedFile.FileName.Length > upload_filelength)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The fileName " + upfileControls[i].PostedFile.FileName + " length should be less than or equal to " + upload_filelength + ". Please rename and upload... ');", true);
                        return false;
                    }                     
                    if ((upfileControls[i].PostedFile.ContentLength > 0) && (upfileControls[i].PostedFile.ContentLength < UploadFileMaxSize))
                    {
                        //string fileExt = System.IO.Path.GetExtension(upfileControls[i].PostedFile.FileName);
                        if (objUnZipFile.CheckFileExtension(upfileControls[i]) == false)
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Only pdf, jpg and jpeg File Format is Allowed. Please check file " + upfileControls[i].PostedFile.FileName + ". ');", true);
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

         if ((txtFromDate.Value.Trim().Length == 10) && (txtToDate.Value.Trim().Length == 10))
        {
            DateTime txtFromDate1 = Convert.ToDateTime(txtFromDate.Value.Trim(), culture);
            DateTime txtToDate1 = Convert.ToDateTime(txtToDate.Value.Trim(), culture);
            if (dt.Rows.Count > 0)
            {
                if (BtnUpdateInvData.Text == "Insert MoU Data")
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        FIN_YEAR_TO1 = Convert.ToDateTime((dr["MOU_ENDDATE"]), culture);
                        FIN_YEAR_FROM1 = Convert.ToDateTime((dr["MOU_SDATE"]), culture);
                        if ((Convert.ToString(dr["PAYERCODE"]) == entitycode) && (Convert.ToString(dr["PROVIDERCODE"]) == hospcode) && (((FIN_YEAR_TO1 <= txtFromDate1) && (txtFromDate1 <= FIN_YEAR_FROM1)) || ((FIN_YEAR_TO1 <= txtToDate1) && (txtToDate1 <= FIN_YEAR_FROM1)) || ((txtFromDate1 <= FIN_YEAR_TO1) && (FIN_YEAR_TO1 <= txtToDate1)) || ((txtFromDate1 <= FIN_YEAR_FROM1) && (FIN_YEAR_FROM1 <= txtToDate1))))
                        {
                            LBLMessage.Text = "Overlapping of MoU Date with  " + FIN_YEAR_FROM1.ToString("dd/MM/yyyy") + " To " + FIN_YEAR_TO1.ToString("dd/MM/yyyy") + ".";
                            return false;
                        }
                    }
                }
            }
        }
        return true;
    }
    
    private void clear()
    {
        txtFromDate.Value = "";
        txtToDate.Value = "";
        txtFromDate.Disabled = false;
        txtToDate.Disabled = false;
        TxtAgent.Text = "";
        TxtMarketEmail.Text = "";
        TxtBusinessRemark.Text = "";
        BtnUpdateInvData.Text = "Insert MoU Data";
        LBDownload.Text = "";

    }
    #endregion
}
