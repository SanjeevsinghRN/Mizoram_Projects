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

public partial class LabSync_EmpanelPayerPackageRateList : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    int CacheExp = 5;

    HelperDateUI objHelperDateUI = null;
    HospitalEmpanelPackageRateListBAL objHospitalEmpanelPackageRateListBAL = null;
    string Temppath = ConfigurationManager.AppSettings["TempFolder"];
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] == null)
        {
            Response.Redirect("~/hConnect/SessionExpiredhCon.htm");
        }
        else
        {
            divmessage.Attributes.Remove("class"); lblMsg.Text = "";
            if (!IsPostBack)
            {
                string entitytype = Convert.ToString(Request.QueryString["EntityType"]);
                string userrole = Convert.ToString(Session["userRole"]);
                if (entitytype.Equals("T"))
                {
                    if (userrole.Contains("Power User") || userrole.Contains("Super") || userrole.Contains("Admin") || userrole.Equals("Empanel-Approver"))
                    {
                        Tab_PackageFileUpload.Visible = true;
                        GV_HospEmapnelPackageRate.Columns[6].Visible = true;
                    }
                }
                GetEmpanelPackageRateListData();
            }
        }
        //Vicky {File Upload Logic}
        try
        {
            if (Session["FilePackageRate"] == null && FilePackageRate.HasFile)
            {
                Session["FilePackageRate"] = FilePackageRate;
                lbl_FilePackageRate.Text = FilePackageRate.FileName;
                FilePackageRate.SaveAs(Temppath + @"\" + FilePackageRate.FileName);
            }
            else if (Session["FilePackageRate"] != null && (!FilePackageRate.HasFile))
            {
                FilePackageRate = (FileUpload)Session["FilePackageRate"];
                lbl_FilePackageRate.Text = FilePackageRate.FileName;
            }
            else if (FilePackageRate.HasFile)
            {
                Session["FilePackageRate"] = FilePackageRate;
                lbl_FilePackageRate.Text = FilePackageRate.FileName;
            }
        }
        catch (Exception ex)
        {

        }
    }

    protected void BtnUpdateDate_Click(object sender, EventArgs e)
    {

        try
        {
            if (FinalValidation())
            {
                string strFromDate = string.Empty;
                string strToDate = string.Empty;

                string entitycode = Convert.ToString(Session["entitycode"]);
                objHelperDateUI = new HelperDateUI();
                HospitalEmpanelPackageRateListBO objHospitalEmpanelPackageRateListBO = new HospitalEmpanelPackageRateListBO();
                objHospitalEmpanelPackageRateListBAL = new HospitalEmpanelPackageRateListBAL();
                objHospitalEmpanelPackageRateListBO.ENTITY_CODE = entitycode;
                objHospitalEmpanelPackageRateListBO.PROVIDER_GRADE = DDLGrade.SelectedItem.Text;
                objHospitalEmpanelPackageRateListBO.PACKAGE_RATELIST_FILE = GetPackageFileName();
                objHospitalEmpanelPackageRateListBO.VALID_FROM = Convert.ToString(objHelperDateUI.IndiaToUS(txtFromDate.Value));
                objHospitalEmpanelPackageRateListBO.VALID_TO = Convert.ToString(objHelperDateUI.IndiaToUS(txtToDate.Value));
                objHospitalEmpanelPackageRateListBO.CREATED_BY = Convert.ToString(Session["userid"]);
                objHospitalEmpanelPackageRateListBO.CREATED_ON = DateTime.Now.ToString();

                string Cachekey = Session.SessionID + "_HospEmpanelPackageRate";

                if (BtnUpdateDate.Text.Equals("Save"))
                {

                    if (objHospitalEmpanelPackageRateListBAL.InsertEmpanelPackageRateList(objHospitalEmpanelPackageRateListBO))
                    {
                        divmessage.Attributes.Add("class", "alert alert-success"); lblMsg.Text = "Package Rate is Uploaded !!";
                        ClearDetails();
                    }
                    else
                    {
                        strFromDate = objHospitalEmpanelPackageRateListBO.VALID_FROM;
                        strToDate = objHospitalEmpanelPackageRateListBO.VALID_TO;
                        divmessage.Attributes.Add("class", "alert alert-danger"); lblMsg.Text = "Package Rate File Existed For Provider Grade " + DDLGrade.SelectedItem.Text + " And Package Rate Valid Between " + strFromDate + " And " + strToDate;
                    }
                }
                else
                {
                    objHospitalEmpanelPackageRateListBO.PACKAGE_RATE_LIST_ID = hid_PakageId.Value;
                    if (objHospitalEmpanelPackageRateListBAL.UpdateEmpanelPackageRateList(objHospitalEmpanelPackageRateListBO))
                    {
                        BtnUpdateDate.Text = "Save";
                        divmessage.Attributes.Add("class", "alert alert-success"); lblMsg.Text = "Package Rate is Updated !!";
                        txtFromDate.Value = "";
                        txtToDate.Value = "";
                        ClearDetails();
                    }
                    else
                    {
                        strFromDate = objHospitalEmpanelPackageRateListBO.VALID_FROM;
                        strToDate = objHospitalEmpanelPackageRateListBO.VALID_TO;
                        divmessage.Attributes.Add("class", "alert alert-danger"); lblMsg.Text = "Package Rate File is Existed Between " + strFromDate + " And " + strToDate + "!!";
                    }

                }
                DataTable dtTable = objHospitalEmpanelPackageRateListBAL.GetEmpanelPackageRateListData(entitycode);
                Cache.Insert(Cachekey, dtTable, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
                GetEmpanelPackageRateListData();
            }
        }
        catch (HttpException ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }

    }

    protected void GV_HospEmapnelPackageRate_RowCommand(object sender, GridViewCommandEventArgs e)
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

    protected void GV_HospEmapnelPackageRate_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            hid_PakageId.Value = GV_HospEmapnelPackageRate.DataKeys[0].Value.ToString();
            string strGrade = GV_HospEmapnelPackageRate.SelectedRow.Cells[0].Text;
            lbl_FilePackageRate.Text = GV_HospEmapnelPackageRate.SelectedRow.Cells[1].Text; 
            txtFromDate.Value = GV_HospEmapnelPackageRate.SelectedRow.Cells[2].Text;
            txtToDate.Value = GV_HospEmapnelPackageRate.SelectedRow.Cells[3].Text;
            BtnUpdateDate.Text = "Update";
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    #endregion

    #region PRIVATE METHODS

    private bool FinalValidation()
    {
        Boolean flag = true;
        if (!FilePackageRate.HasFile)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMsg.Text = "Select PDF,DOC or XLSX File Format !!";
            flag = false;
        }
        else if ((txtFromDate.Value.Trim().Length < 10))
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMsg.Text = "Select Valid From Date !!";
            flag = false;
        }
        else if (txtToDate.Value.Trim().Length < 10)
        {
            divmessage.Attributes.Add("class", "alert alert-danger"); lblMsg.Text = "Select Valid To Date !!";
            flag = false;
        }


        return flag;
    }

    private string GetPackageFileName()
    {
        string strFileName = string.Empty;
        string entitycode = Convert.ToString(Session["entitycode"]);
        string strSequenceId = string.Empty;
        string FileExt = string.Empty;
        string SaveLocationDir = string.Empty;

        if (Session["FilePackageRate"] !=null)
        {
            SaveLocationDir = ConfigurationManager.AppSettings["EmpanelmentDoc"] + "\\";
            int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);

            objHospitalEmpanelPackageRateListBAL = new HospitalEmpanelPackageRateListBAL();
            strSequenceId = objHospitalEmpanelPackageRateListBAL.GetUploadFileSequenceName();

            FileExt = System.IO.Path.GetExtension(FilePackageRate.FileName);
            strFileName = System.IO.Path.GetFileName(FilePackageRate.FileName);

            if (strFileName.Contains("&"))
            {
                strFileName = strFileName.Replace("&", "_");
            }
            if (strFileName.Contains("'"))
            {
                strFileName = strFileName.Replace("'", "_");
            }
            strFileName = entitycode + "_" + strSequenceId + "_" + strFileName;
            string destinationFilePath = Path.Combine(SaveLocationDir, strFileName);
            if (File.Exists(Temppath + @"\" + FilePackageRate.FileName))
            {
                File.Move(Temppath + @"\" + FilePackageRate.FileName, destinationFilePath);
            }
            //if (FilePackageRate.PostedFile.ContentLength > 0 && FilePackageRate.PostedFile.ContentLength < UploadFileMaxSize)
            //{
            //    SaveLocationDir = SaveLocationDir + strFileName;
            //    FilePackageRate.PostedFile.SaveAs(SaveLocationDir);
            //}

        }
        else if (FilePackageRate.HasFile)
        {
            SaveLocationDir = ConfigurationManager.AppSettings["EmpanelmentDoc"] + "\\";
            int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);

            objHospitalEmpanelPackageRateListBAL = new HospitalEmpanelPackageRateListBAL();
            strSequenceId = objHospitalEmpanelPackageRateListBAL.GetUploadFileSequenceName();

            FileExt = System.IO.Path.GetExtension(FilePackageRate.PostedFile.FileName);
            strFileName = System.IO.Path.GetFileName(FilePackageRate.PostedFile.FileName);

            if (strFileName.Contains("&"))
            {
                strFileName = strFileName.Replace("&", "_");
            }
            if (strFileName.Contains("'"))
            {
                strFileName = strFileName.Replace("'", "_");
            }
            strFileName = entitycode + "_" + strSequenceId + "_" + strFileName;
            if (FilePackageRate.PostedFile.ContentLength > 0 && FilePackageRate.PostedFile.ContentLength < UploadFileMaxSize)
            {
                SaveLocationDir = SaveLocationDir + strFileName;
                FilePackageRate.PostedFile.SaveAs(SaveLocationDir);
            }

        }
        return strFileName;
    }

    private void GetEmpanelPackageRateListData()
    {
        DataTable dtTable = null;
        string entitycode = string.Empty;
        try
        {
            dtTable = new DataTable();
            objHospitalEmpanelPackageRateListBAL = new HospitalEmpanelPackageRateListBAL();
            entitycode = Convert.ToString(Session["entitycode"]);
            string Cachekey = Session.SessionID + "_HospEmpanelPackageRate";
            dtTable = (DataTable)Cache[Cachekey];
            if (Cache[Cachekey] == null)
            {
                dtTable = objHospitalEmpanelPackageRateListBAL.GetEmpanelPackageRateListData(entitycode);
                Cache.Insert(Cachekey, dtTable, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
            }
            dtTable = (DataTable)Cache[Cachekey];
            if (dtTable.Rows.Count > 0)
            {
                GV_HospEmapnelPackageRate.DataSource = dtTable;
                GV_HospEmapnelPackageRate.DataBind();
            }
            else
            {
                divmessage.Attributes.Add("class", "alert alert-danger"); lblMsg.Text = "There Is No Item To Show";
            }

        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    protected void LinkDownload_Click(string Filename)
    {
        string fixedpath = ConfigurationManager.AppSettings["EmpanelmentDoc"] + "\\";
        string buff = Filename.ToString();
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
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.alert('This file does not exist. !!');", true);
        }
    }
    #endregion
    //Vicky
    private void ClearDetails()
    {
        if (Session["FilePackageRate"] != null)
        {
            Session.Remove("FilePackageRate");
            lbl_FilePackageRate.Text = "";
        }
    }


}
