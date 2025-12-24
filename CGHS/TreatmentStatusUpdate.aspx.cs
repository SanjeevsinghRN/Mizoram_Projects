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
using System.Data.OleDb;
using krdh.connector;
using krdh.parameters;
using KRDHConnector;
using System.Globalization;
using RN.CLAIM_COMMON;
using Newtonsoft.Json;
using RN.CLAIM_MODEL;
using System.Text.RegularExpressions;
using System.Text;
using System.IO;
using Microsoft.Office.Core;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;

public partial class TreatmentStatusUpdate : BasePage
{
    HelperBAL objhelperBAL = new HelperBAL();
    HelperDateUI objHelperDateUI = null;
    PreAuthBAL objPreauthBAL = null;
    BIS_MemberDetails_Model objModel_Member = new BIS_MemberDetails_Model();
    int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);
    int NodayGapOtnoteDischarge = 3;
    DownloadBAL fBAL = new DownloadBAL(); //added by Karthick on 12-05-2016 - file upload download
    //OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    RN.CLAIM_COMMON.Common objCommon = new RN.CLAIM_COMMON.Common();
    TMS_Preauth_Model objTMS_Member = new TMS_Preauth_Model();
    Err_Log appErr = new Err_Log();
    string iscovidcase = "0";
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            DataTable dt = null;
            if (!IsPostBack)
            {
                string refno;
                string entitytype = Convert.ToString(Session["entitytype"]);
                string userRole = Convert.ToString(Session["userRole"]);
                string Module = "SUBPREAUTH";
                objPreauthBAL = new PreAuthBAL();
                refno = Convert.ToString(Request.QueryString["refno"]);
                BindAllDropDownDetails();
                if (Request.QueryString["refno"] != null)
                {
                    refno = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"]);
                    if (Request.QueryString["Module"] != null)
                    {
                        if (Request.QueryString["Module"].ToString().Equals("P"))
                        {
                            Module = "PREAUTH";
                        }
                    }
                    if (refno.Length > 3 && refno.Length < 31)
                    {
                        if (objhelperBAL.CheckBlackList(refno))
                        {
                            Session["msg"] = "Invalid Ref No.";
                            Server.Transfer("HospitalDischargeInbox.aspx", false);
                        }
                        else
                        {
                            LBLRefId.Text = refno;
                            if (Request.QueryString["Patientname"] != null)
                            {
                                LBLPatientName.Text = QueryStringModule.DecryptParam("Patientname", Request.QueryString["Patientname"]);
                            }
                            if (Request.QueryString["AdDate"] != null)
                            {
                                Lbl_AdmissionDate.Text = QueryStringModule.DecryptParam("AdDate", Request.QueryString["AdDate"]);
                            }


                            FillUploadOTNotesGrid(refno);
                            FillUploadRABLetterGrid(refno, Module);
                            //checkOTNotesUploadStatus(refno);
                            if (entitytype.Equals("H"))
                            {
                                if (userRole.Contains("PreAuthorizer") || userRole == "Manager")
                                {
                                    //tr_Upload.Visible = true;
                                    //TR_DisNotes.Visible = true;
                                    checkOTNotesUploadStatus(refno);
                                    tr_RABdoc.Visible = true;
                                    //lnkPrint.Visible = true;

                                }
                            }
                        }
                    }
                    if (userRole.Contains("PreAuthorizer") || userRole.Equals("Admin"))
                    {
                        string preauthstatus = QueryStringModule.DecryptParam("preuathstatus", Request.QueryString["preuathstatus"]);
                        if (preauthstatus.Equals("APPROVED") || preauthstatus.Contains("ENHANCED") || preauthstatus.Equals("ENHANCE-DENIED"))
                        {
                            tr_tranupdate.Visible = true;
                        }

                    }
                    //Vignesh
                    string TreatmentType = QueryStringModule.DecryptParam("TreatmentType", Request.QueryString["TreatmentType"]);
                    if (TreatmentType == "Medical Management")
                    {
                        Div_MedicalCases.Visible = true;
                        Div_SurgicalCases.Visible = false;
                    }
                    else if (TreatmentType == "Surgical Management")
                    {
                        Div_MedicalCases.Visible = false;
                        Div_SurgicalCases.Visible = true;
                    }
                    BindTreatmentstatus(refno);
                    ViewState["Module"] = Module;
                }
                ddlDischargetype.Items.AddRange(objhelperBAL.GetDischargeType());
                if (entitytype.Equals("H"))
                {
                    if (userRole.Contains("PreAuthorizer") || userRole.Contains("Manager"))
                    {
                        tr_DDate.Visible = true;
                        TR_DisNotes.Visible = true;
                        //TR_DisNotes1.Visible = true;
                        tr_followupdate1.Visible = true;
                        tr_followupdate2.Visible = true;
                    }
                    else
                    {
                        tr_DDate.Visible = false;
                        tr_followupdate1.Visible = false;
                        tr_followupdate2.Visible = false;
                    }
                }
                else
                {
                    tr_DDate.Visible = false;
                    tr_followupdate1.Visible = false;
                    tr_followupdate2.Visible = false;
                }
                dt = objPreauthBAL.checkOTNotesUploadStatus(refno);
                FillUploadDischargeNotesGrid(refno);
                string claimstatus = "";
                if (dt.Rows.Count > 0)
                {
                    claimstatus = dt.Rows[0][0].ToString().Trim();
                }
                if (!claimstatus.Equals("UNSUBMITTED"))
                {
                    tr_DDate.Visible = false;
                }
                dt.Clear();
                if (Request.QueryString["refno"] != null)
                {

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
                            if (Request.QueryString["Patientname"] != null)
                            {
                                //LBLPatientName.Text = Convert.ToString(Request.QueryString["Patientname"]);
                                LBLPatientName.Text = QueryStringModule.DecryptParam("Patientname", Request.QueryString["Patientname"]);
                            }
                            //dt = objPreauthBAL.FillPreauthFinalDDateGrid(refno);
                            //if (dt.Rows.Count > 0)
                            //{
                            //    //GV_Updatedate.DataSource = dt;
                            //    //GV_Updatedate.DataBind();
                            //}
                            //else
                            //{
                            //    //lblMsg.Text = "There is no data to show!!";
                            //}
                        }
                    }
                    //DataTable dt1 = new DataTable();
                    ////dt1 = objPreauthBAL.PreauthfollowUpGrid(refno);
                    //if (dt1.Rows.Count > 0)
                    //{
                    //    GvFollowUp.DataSource = dt1;
                    //    GvFollowUp.DataBind();
                    //}
                    //else
                    //{
                    //    lblmsg1.Text = "There is no data to show!!";
                    //}
                }
                BindPreauthDischargeDateDetails(refno);
                BindFollowUpUpdate(refno);
                BindLAMADAMADetails(refno);
            }
        }
        catch (HttpException ex)
        {
            appErr.Err_Log_Write("There seems to be an HttpException. Please inform the IT Team. -> Error : " + ex.ToString());
            ShowMessage("", "", "", "Something went wrong. The request could not be completed.");
        }
        catch (Exception ex)
        {
            appErr.Err_Log_Write("There seems to be an HttpException. Please inform the IT Team. -> Error : " + ex.ToString());
            ShowMessage("", "", "", "Something went wrong. The request could not be completed.");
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
            //objPreauthBAL = new PreAuthBAL();
            objHelperDateUI = new HelperDateUI();

            refno = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"]);
            hid = Convert.ToString(GetUploadOTNotesMaxHid(refno));
            createdBy = Convert.ToString(Session["userid"]);
            createdOn = objHelperDateUI.IndiaToUS(DateTime.Now.ToString());

            FileExt = System.IO.Path.GetExtension(FileOtNotes.PostedFile.FileName);
            filename = refno + "_" + hid + "_OTFiles" + FileExt;
            string SaveLocationDir = fBAL.getUploadPath("PREAUTH");

            if (FileOtNotes.HasFile)
            {
                if (FileOtNotes.PostedFile.ContentLength > 0 && FileOtNotes.PostedFile.ContentLength < UploadFileMaxSize)
                {
                    SaveLocation = SaveLocationDir + filename;
                    FileOtNotes.SaveAs(SaveLocation);

                    //objPreauthBAL.InsertUploadOTNotesFile(refno, Convert.ToInt32(hid), filename, createdBy, DateTime.Now);
                    FillUploadOTNotesGrid(refno);
                }
            }
            else
            {
                ShowMessage("", "", "Browse One File for Upload.", "");
            }
        }
        catch (HttpException ex)
        {
            appErr.Err_Log_Write("There seems to be an HttpException. Please inform the IT Team. -> Error : " + ex.ToString());
            ShowMessage("", "", "", "Something went wrong. The request could not be completed.");
        }
        catch (Exception ex)
        {
            appErr.Err_Log_Write("There seems to be an HttpException. Please inform the IT Team. -> Error : " + ex.ToString());
            ShowMessage("", "", "", "Something went wrong. The request could not be completed.");
        }

    }

    //protected void Button1_Click(object sender, EventArgs e)
    //{
    //    string filename = string.Empty;
    //    string refno = string.Empty;
    //    string hid = string.Empty;
    //    string SaveLocation = string.Empty;
    //    string createdBy = string.Empty;
    //    DateTime createdOn;
    //    string FileExt = string.Empty;

    //    try
    //    {
    //        objPreauthBAL = new PreAuthBAL();
    //        objHelperDateUI = new HelperDateUI();

    //        refno = Convert.ToString(Request.QueryString["refno"]);
    //        hid = Convert.ToString(GetUploadDischargeMaxHid(refno));
    //        createdBy = Convert.ToString(Session["userid"]);
    //        createdOn = objHelperDateUI.IndiaToUS(DateTime.Now.ToString());

    //        FileExt = System.IO.Path.GetExtension(FileDisNotes.PostedFile.FileName);
    //        filename = refno + "_" + hid + "_Discharge" + FileExt;
    //        string SaveLocationDir = fBAL.getUploadPath("PREAUTH");

    //        if (FileDisNotes.HasFile)
    //        {
    //            if (FileDisNotes.PostedFile.ContentLength > 0 && FileDisNotes.PostedFile.ContentLength < UploadFileMaxSize)
    //            {
    //                SaveLocation = SaveLocationDir + filename;
    //                FileDisNotes.SaveAs(SaveLocation);

    //                objPreauthBAL.InsertUploadDischargeNotesFile(refno, Convert.ToInt32(hid), filename, createdBy, DateTime.Now);
    //                FillUploadDischargeNotesGrid(refno);
    //            }
    //        }
    //    }
    //    catch (HttpException ex)
    //    {
    //        lblMsg1.Text = "There seems to be an Network exception. Please inform the IT Team !! ";
    //    }
    //    catch (Exception Ex)
    //    {
    //        lblMsg1.Text = "There seems to be an exception. Please inform the IT Team !!" + Ex.ToString();
    //    }

    //}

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
        int hid = 0;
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
        DataTable dtTable1 = null;
        try
        {
            //objPreauthBAL = new PreAuthBAL();
            dtTable = new DataTable();
            //dtTable = objPreauthBAL.GetUploadOtNotesData(refno);
            if (dtTable.Rows.Count > 0)
            {
                GV_OTNotes.DataSource = dtTable;
                GV_OTNotes.DataBind();
            }
            //else
            //{
            //    lblMsg.Text = "No Items to Display!!";
            //}
            //
            //DischargeNotes

        }
        catch (Exception Ex)
        {
            throw;
        }
    }

    protected void LinkDownload_Click(string Filename)
    {
        byte[] fileBytes = fBAL.downloadFiles("DISCHARGE", Filename);
        if (fileBytes != null)
        {
            Response.Clear();
            Response.AddHeader("Content-Disposition", "attachment; filename=" + Filename);
            Response.AddHeader("Content-Length", fileBytes.Length.ToString());
            Response.ContentType = "application/octet-stream";
            Response.BinaryWrite(fileBytes);
            Response.End();
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript",
                "alert('This file does not exist !!');", true);
        }
    }

    public void checkOTNotesUploadStatus(string refno)
    {
        string claimstatus = string.Empty;
        string tratmenttype = string.Empty;
        string SurgeryDate = string.Empty;
        DateTime currentDate = DateTime.Today;
        //objPreauthBAL = new PreAuthBAL();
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
                    //tr_Upload.Visible = true;
                    if (tratmenttype.Equals("Surgical Management"))
                    {
                        //tr_Upload.Visible = true;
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
    }

    protected void btnRABUpload_Click(object sender, EventArgs e)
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
            string Module = "SUBPREAUTH";
            if (Request.QueryString["Module"] != null)
            {
                if (Request.QueryString["Module"].ToString().Equals("P"))
                {
                    Module = "PREAUTH";
                }
            }

            objPreauthBAL = new PreAuthBAL();
            objHelperDateUI = new HelperDateUI();

            refno = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"]);
            hid = Convert.ToString(GetUploadOTNotesMaxHid(refno));
            createdBy = Convert.ToString(Session["userid"]);
            createdOn = objHelperDateUI.IndiaToUS(DateTime.Now.ToString());

            FileExt = System.IO.Path.GetExtension(FileRABdoc.PostedFile.FileName);
            string strDate = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss");
            strDate = strDate.Replace(":", "_");
            strDate = strDate.Replace(" ", "_");
            strDate = strDate.Replace("-", "_");
            filename = refno + "_" + hid + "_TSU" + "_" + strDate + FileExt;
            string SaveLocationDir = fBAL.getUploadPath("DISCHARGE");
            if (!Directory.Exists(SaveLocationDir))
            {
                Directory.CreateDirectory(SaveLocationDir);
            }

            if (FileRABdoc.HasFile)
            {
                if (FileRABdoc.PostedFile.ContentLength > 0 && FileRABdoc.PostedFile.ContentLength < UploadFileMaxSize)
                {
                    SaveLocation = SaveLocationDir + filename;
                    FileRABdoc.SaveAs(SaveLocation);
                    objTMS_Member.InsertUploadRabFile(refno, Convert.ToInt32(hid), filename, createdBy, Module);
                    FillUploadRABLetterGrid(refno, Module);
                }
            }
            else
            {
                ShowMessage("", "", "Browse One File for Upload.", "");
            }
        }
        catch (HttpException ex)
        {
            appErr.Err_Log_Write("There seems to be an HttpException. Please inform the IT Team. -> Error : " + ex.ToString());
            ShowMessage("", "", "", "Something went wrong. The request could not be completed.");
        }
        catch (Exception ex)
        {
            appErr.Err_Log_Write("There seems to be an HttpException. Please inform the IT Team. -> Error : " + ex.ToString());
            ShowMessage("", "", "", "Something went wrong. The request could not be completed.");
        }

    }

    public void FillUploadRABLetterGrid(string refno, string module)
    {
        DataTable dtTable = null;
        DataTable dtTable1 = null;
        try
        {
            objPreauthBAL = new PreAuthBAL();
            dtTable = new DataTable();
            string StrResponse = objTMS_Member.GetUploadRabData(refno, module);
            dtTable = objCommon.ConvertJsonToDataTable(StrResponse);
            if (dtTable.Rows.Count > 0)
            {
                GV_RABLetter.DataSource = dtTable;
                GV_RABLetter.DataBind();
            }
            //else
            //{
            //    ShowMessage("","","", "No Items to Display!!");
            //}

        }
        catch (Exception ex)
        {
            appErr.Err_Log_Write("There seems to be an HttpException. Please inform the IT Team. -> Error : " + ex.ToString());
            ShowMessage("", "", "", "Something went wrong. The request could not be completed.");
        }
    }

    protected void GV_RABLetter_RowCommand(object sender, GridViewCommandEventArgs e)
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
    protected void lnkPrint_Click(object sender, EventArgs e)
    {
        string refno = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"]);
        string Module = Convert.ToString(ViewState["Module"]);
        string Tpacode = Convert.ToString(Request.QueryString["Tpacode"]);
        string reqtype = Convert.ToString(Request.QueryString["reqtype"]);
        string PreauthType = Convert.ToString(Request.QueryString["PreauthType"]);

        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.open('../CGHS/RAB_LetterFormat.aspx?REFNO=" + refno + "&PreauthType= " + PreauthType + "&Tpacode= " + Tpacode + "&reqtype= " + reqtype + "'); ", true);
    }

    protected void btntreatnment_update_Click(object sender, EventArgs e)
    {
        #region Treatment Update Validation
        if (Lbl_AdmissionDate.Text.Trim() == "")
        {
            ShowMessage_DOM("", "", "Admission Date is Required.", "");
            return;
        }
        if (ddltreamentstatus.SelectedValue == "0")
        {
            //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert( 'Please select and update the discharge type before updating the treatment status as complete');", true);
            ShowMessage_DOM("", "", "Please select Treatment Status.", "");
            return;
        }
        if (ddlDischargetype.SelectedValue == "0" && ddltreamentstatus.SelectedValue == "3")
        {
            //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert( 'Please select and update the discharge type before updating the treatment status as complete');", true);
            ShowMessage_DOM("", "", "Please select and update the discharge type before updating the treatment status as complete.", "");
            return;
        }
        bool dischargecheck = false;// objPreauthDAL.Checkdischarge(refno);
        if (ddltreamentstatus.SelectedValue == "3" && dischargecheck)
        {
            //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert( 'Please select and update the discharge type before updating the treatment status as complete');", true);
            ShowMessage_DOM("", "", "Please select and update the discharge type before updating the treatment status as complete.", "");
            return;
        }
        #endregion

        #region Treatment Update Submission
        string refno = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"]);
        string hid = Convert.ToString(GetUploadOTNotesMaxHid(refno));
        string updatedby = Convert.ToString(Session["userid"]);
        //PreAuthDAL objPreauthDAL = new PreAuthDAL();
        //OleDbCommand cmd = null;
        //string sql = "";
        //OleDbCommand cmd_h = null;
        //string sql1 = "";
        string FileExt_DischargePhoto = string.Empty, Filename_DischargePhoto = string.Empty;
        try
        {
            if (Fu_DischargePhoto.HasFile)
            {
                FileExt_DischargePhoto = System.IO.Path.GetExtension(Fu_DischargePhoto.PostedFile.FileName);
                string[] allowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp" };

                if (allowedExtensions.Contains(FileExt_DischargePhoto))
                {
                    string strDate = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss");
                    strDate = strDate.Replace(":", "_");
                    strDate = strDate.Replace(" ", "_");
                    strDate = strDate.Replace("-", "_");
                    Filename_DischargePhoto = refno + "_" + hid + "_PHTO" + "_" + strDate + FileExt_DischargePhoto;
                    string SaveLocationDir = fBAL.getUploadPath("DISCHARGE");
                    if (!Directory.Exists(SaveLocationDir))
                    {
                        Directory.CreateDirectory(SaveLocationDir);
                    }
                    if (Fu_DischargePhoto.PostedFile.ContentLength > 0 && Fu_DischargePhoto.PostedFile.ContentLength < UploadFileMaxSize)
                    {
                        string SaveLocation = SaveLocationDir + Filename_DischargePhoto;
                        Fu_DischargePhoto.SaveAs(SaveLocation);
                    }
                }
                else
                {
                    ShowMessage_DOM("", "", "Only image files (.jpg, .jpeg, .png, .gif, .bmp, .webp) are allowed!", "");
                    return;
                }
            }
            else if (Lbtn_DischargePhoto.Text != "")
            {
                Filename_DischargePhoto = Lbtn_DischargePhoto.Text;
            }
            PreauthDischargeTreatmentDetails objPreauthDischargeTreatmentDetails = new PreauthDischargeTreatmentDetails();
            objPreauthDischargeTreatmentDetails.Refno = refno;
            objPreauthDischargeTreatmentDetails.TreatmentStatus = ddltreamentstatus.SelectedValue.Trim();
            objPreauthDischargeTreatmentDetails.PatientStatus = ddlpatientstatus.SelectedValue.Trim();
            objPreauthDischargeTreatmentDetails.AadhaarVerifies = "Y";
            objPreauthDischargeTreatmentDetails.Treatement_photo = Filename_DischargePhoto;
            objPreauthDischargeTreatmentDetails.AadhaarNo = txtAadharCardNo.Text.Trim();
            objPreauthDischargeTreatmentDetails.CreatedBy = updatedby;
            string json = JsonConvert.SerializeObject(objPreauthDischargeTreatmentDetails);
            string response = objTMS_Member.InsertPreauthDischargeTreatmentDetails(json);
            if (response.ToLower() == "success")
            {
                ShowMessage_DOM("Treatment status updated successfully!", "", "", "");
            }
            BindTreatmentstatus(refno);
        }
        catch (Exception ex)
        {
            appErr.Err_Log_Write("There seems to be an HttpException. Please inform the IT Team. -> Error : " + ex.ToString());
            ShowMessage("", "", "", "Something went wrong. The request could not be completed.");
        }
        #endregion
    }

    public void BindTreatmentstatus(string refno)
    {
        //OleDbCommand cmd = null;
        //OleDbDataAdapter da = null;
        DataTable dt = null;
        string treatmentstatus = string.Empty;
        string patientstatus = string.Empty;
        string treatmentstatus_date = string.Empty;
        string updated_by = string.Empty;
        string fileName = string.Empty;
        lblteratmentstatus.Text = "";
        try
        {
            objTMS_Member = new TMS_Preauth_Model();
            string StrResponse = objTMS_Member.FetchPreauthDischargeTreatmentDetails(refno);
            dt = objCommon.ConvertJsonToDataTable(StrResponse);
            if (dt.Rows.Count > 0)
            {
                treatmentstatus = dt.Rows[0]["TREATEMENT_STATUS"].ToString();
                patientstatus = dt.Rows[0]["PATIENT_STATUS"].ToString();
                treatmentstatus_date = dt.Rows[0]["CREATED_ON"].ToString();
                updated_by = dt.Rows[0]["MODIFIED_BY"].ToString();
                //string SaveLocationDir = fBAL.getUploadPath("DISCHARGE");
                fileName = dt.Rows[0]["TREATMENT_PHOTO"].ToString(); //SaveLocationDir+"\\" +
                Lbtn_DischargePhoto.CommandArgument = fileName;
                Lbtn_DischargePhoto.Text = fileName;
                string claimstatus = dt.Rows[0]["CLAIM_STATUS"].ToString();

                if (!string.IsNullOrEmpty(claimstatus))
                {
                    if (!claimstatus.Equals("UNSUBMITTED"))
                    {
                        ddltreamentstatus.Enabled = false;
                        btntreatnment_update.Enabled = false;
                    }
                }
                ddltreamentstatus.Items.FindByValue(treatmentstatus).Selected = true;
                ddlpatientstatus.Items.FindByValue(patientstatus).Selected = true;
                if (treatmentstatus == "3")
                {
                    SetControlsEnabled(tr_DDate, false);
                    SetControlsEnabled(TR1, false);
                    //TextFollowUpdate.Disabled = true;
                    //txtAdvice.Enabled = false;
                    //btnFollowUpUpdate.Enabled = false;
                    Ddl_LAMADAMA_Med.Enabled = false;
                    Ddl_LAMADAMA_Sur.Enabled = false;
                    Ddl_LAMADAMA_MedDtls.Enabled = false;
                    Ddl_LAMADAMA_SurDtls.Enabled = false;
                    Btn_LAMADAMA_Med.Enabled = false;
                    Btn_LAMADAMA_Sur.Enabled = false;
                    FileRABdoc.Enabled = false;
                    btnRABUpload.Enabled = false;
                }
                else
                {
                    SetControlsEnabled(tr_DDate, true);
                    SetControlsEnabled(TR1, true);
                    //TextFollowUpdate.Disabled = false;
                    //txtAdvice.Enabled = true;
                    //btnFollowUpUpdate.Enabled = true;
                    Ddl_LAMADAMA_Med.Enabled = true;
                    Ddl_LAMADAMA_Sur.Enabled = true;
                    Ddl_LAMADAMA_SurDtls.Enabled = true;
                    Ddl_LAMADAMA_MedDtls.Enabled = true;
                    Btn_LAMADAMA_Med.Enabled = true;
                    Btn_LAMADAMA_Sur.Enabled = true;
                    FileRABdoc.Enabled = true;
                    btnRABUpload.Enabled = true;
                }
                if (ddltreamentstatus.SelectedValue != "0")
                {
                    lblteratmentstatus.Text = "Status: " + ddltreamentstatus.SelectedItem.Text;
                    lbltdate.Text = "Updated date: " + treatmentstatus_date;
                    lblupdatedby.Text = "Updated by: " + updated_by;
                }
                else
                {
                    lblteratmentstatus.Text = "Status: Not updated";
                }
            }
            Lbtn_DischargePhoto.Visible = !string.IsNullOrWhiteSpace(fileName);
            Upl_DischargeStatus.Update();
            Upl_DischargeDocs.Update();
            Upl_LAMADAMA_Med.Update();
            Upl_LAMADAMA_Sur.Update();
            Upl_RABUpload.Update();
            //updpaneltreatment.Update();
            //else
            //{
            //    lblteratmentstatus.Text = "Status: Not updated";
            //}
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }

    }
    protected void BtnValidateAadhaar_Click(object sender, EventArgs e)
    {
        hdnisauthaadhar.Value = "0";
        //if (ddlScheme.SelectedIndex == 0)
        //{
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert( 'Please select the Health Scheme');", true);
        //    return;
        //}
        if (!String.IsNullOrEmpty(TxtTPAID.Value.Trim()) && IsNumeric(TxtTPAID.Value.Trim()) == false)
        {
            //lblMessage.Text = "Please Enter Aadhar CardNo in Numbers.";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert( 'Please Enter Aadhar CardNo in Numbers.');", true);
            return;
        }
        if (!String.IsNullOrEmpty(TxtTPAID.Value.Trim()) && TxtTPAID.Value.Trim().ToString().Length != 12 && TxtTPAID.Value.Trim().ToString().Length > 0)
        {
            //lblMessage.Text = "Please Enter 12 digit Aadhar CardNo.";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert( 'Please Enter 12 digit Aadhar CardNo.');", true);
            return;
        }
        if (TxtTPAID.Value.Trim().Length == 12)
        {
            //try
            //{
            //    KRDHConnectorImpl krdhConnector = new KRDHConnectorImpl();
            //    KYCRequest kYCRequest = new KYCRequest();
            //    kYCRequest.setAuthenticationType(ResidentAuthenticationType.FINGERPRINT);
            //    kYCRequest.setDecryptionRequired(false);
            //    kYCRequest.setLocalLanguageRequired(false);
            //    kYCRequest.setPrintFormatRequired(false);
            //    RequestObject requestauth = new RequestObject();

            //    requestauth.setAadhaarNumber(TxtTPAID.Value);
            //    String txn = Util.generateTransactionId(TypeOfRequest.Others);
            //    requestauth.setTransaction(txn);

            //    requestauth.setUdc("AYU09JAN2019100016");
            //    requestauth.setTimeStamp(Util.getTimeStamp());
            //    requestauth.setResidentConsent(true);

            //    requestauth.setBiometricResponse(PidData.Text);
            //    requestauth.setBiometricType("FMR");
            //    requestauth.setKycRequest(kYCRequest);

            //    ResponseObject kycresponse = krdhConnector.requestKYC(requestauth);

            //    if (kycresponse.getStatus().Equals("N"))
            //    {
            //        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Aadhaar number verification is unsuccessful');", true);
            //        btntreatnment_update.Visible = false;

            //    }
            //    else
            //    {
            //        if (kycresponse.getResponseStatus().Equals("Y"))
            //        {
            //            //if (!kycresponse.GetKycRes().UidData.Poa.state.ToUpper().Equals("KARNATAKA"))
            //            //{
            //            //    btntreatnment_update.Visible = true;
            //            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Your aadhar card does not belong to karnataka state.');", true);
            //            //    return;
            //            //}
            //            //else
            //            //{
            //            //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Your aadhar card validated Success');", true);
            //            hdnisauthaadhar.Value = "1";
            //            btntreatnment_update.Visible = false;
            //            string sql = "";
            //            string refno = Convert.ToString(Request.QueryString["refno"]);
            //            int status = Convert.ToInt32(ddltreamentstatus.SelectedValue.ToString());
            //            string updatedby = Convert.ToString(Session["userid"]);
            //            OleDbCommand cmd_h = null;
            //            string sql1 = "";
            //            OleDbCommand cmd = null;
            //            try
            //            {
            //                sql = @"update tpadetails set treatment_status=?,treatment_status_by=?,treatment_status_date=GetDate(),isauthadhar=? where refno=?";
            //                cmd = new OleDbCommand(sql, conn);
            //                cmd.Parameters.AddWithValue("@vtstatus", status);
            //                cmd.Parameters.AddWithValue("@vupdatedby", updatedby);
            //                cmd.Parameters.AddWithValue("@visaadharauth", hdnisauthaadhar.Value);
            //                cmd.Parameters.AddWithValue("@vREFNo", refno);


            //                if (conn.State != ConnectionState.Open)
            //                {
            //                    conn.Open();
            //                }

            //                cmd.ExecuteNonQuery();

            //                sql1 = @"update historytable set treatment_status=?,treatment_status_by=?,treatment_status_date=GetDate() where refno=? and historyid=(select max(historyid) from historytable where refno=?)";
            //                cmd_h = new OleDbCommand(sql1, conn);
            //                cmd_h.Parameters.AddWithValue("@vtstatus", status);
            //                cmd_h.Parameters.AddWithValue("@vupdatedby", updatedby);
            //                cmd_h.Parameters.AddWithValue("@vREFNo", refno);
            //                cmd_h.Parameters.AddWithValue("@vREFNo1", refno);

            //                cmd_h.ExecuteNonQuery();

            //                ShowMessage("","","", "Treatment status updated");


            //                getTreatmentstatus(refno);
            //            }
            //            catch (Exception ex)
            //            {
            //                ShowMessage("","","", ex.ToString();
            //            }

            //            finally
            //            {
            //                if (conn.State != ConnectionState.Closed)
            //                {
            //                    conn.Close();
            //                }
            //                if (cmd != null) { cmd.Dispose(); }
            //            }
            //            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Your aadhar card validated Success');", true);
            //            //}
            //        }
            //        else
            //        {
            //            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Aadhaar number verification is unsuccessful');", true);
            //            btntreatnment_update.Visible = false;
            //        }
            //    }
            //}
            //catch (Exception ex)
            //{
            //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Aadhaar number verification is unsuccessful');", true);
            //}
        }

    }
    public static bool IsNumeric(string checkvalue)
    {
        foreach (char c in checkvalue)
        {
            if (!char.IsDigit(c))
            {
                return false;
            }
        }

        return true;
    }

    protected void ddltreamentstatus_SelectedIndexChanged(object sender, EventArgs e)
    {

        PreAuthDAL objPreauthDAL = new PreAuthDAL();
        string userRole = Convert.ToString(Session["userRole"]);
        try
        {
            if (userRole == "PreAuthorizer")
            {
                bool checkrefnodate = false;//objPreauthDAL.checkrefnodate(LBLRefId.Text);
                if (checkrefnodate)
                {
                    bool isvalid = false;//objPreauthDAL.checkhospitalforaadharvalidation(LBLRefId.Text);
                    iscovidcase = "";// objPreauthDAL.CheckIsCovid(LBLRefId.Text);
                    bool dischargecheck = false;//objPreauthDAL.Checkdischargetype(LBLRefId.Text);
                    if (isvalid && dischargecheck)
                    {
                        if (iscovidcase == "1" && ddltreamentstatus.SelectedValue == "3")
                        {
                            aadharvalidation.Attributes.Add("Style", "display:block");
                            aadharvalidation.Visible = true;
                            btntreatnment_update.Visible = false;
                        }
                        else
                        {
                            aadharvalidation.Visible = false;
                            btntreatnment_update.Visible = true;
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {

        }



    }
    #region EVENT METHODS
    protected void BtnUpdateDate_update(object sender, EventArgs e)
    {
        try
        {
            string refno = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"]);
            string hid = Convert.ToString(GetUploadOTNotesMaxHid(refno));
            string entitytype = Convert.ToString(Session["entitytype"]);

            //objPreauthBAL = new PreAuthBAL();
            objHelperDateUI = new HelperDateUI();
            string pmjayDateFormat = "yyyy-MM-dd HH:mm:ss";
            string FileExt_DischargeSummary = string.Empty, FileExt_DeathSummary = string.Empty, Filename_DischargeSummary = string.Empty, Filename_DeathSummary = string.Empty;
            if (entitytype.Equals("H"))
            {
                if (validation())
                {
                    string DDate = objHelperDateUI.IndiaToUS(txtDischargeDate.Text.Trim()).ToString(pmjayDateFormat);
                    string CreatedBy = Convert.ToString(Session["userid"]);

                    if (FileDisNotes.HasFile)
                    {
                        FileExt_DischargeSummary = System.IO.Path.GetExtension(FileDisNotes.PostedFile.FileName);
                        string strDate = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss");
                        strDate = strDate.Replace(":", "_");
                        strDate = strDate.Replace(" ", "_");
                        strDate = strDate.Replace("-", "_");
                        Filename_DischargeSummary = refno + "_" + hid + "_DIS" + "_" + strDate + FileExt_DischargeSummary;
                        string SaveLocationDir = fBAL.getUploadPath("DISCHARGE");
                        if (!Directory.Exists(SaveLocationDir))
                        {
                            Directory.CreateDirectory(SaveLocationDir);
                        }

                        if (FileDisNotes.PostedFile.ContentLength > 0 && FileDisNotes.PostedFile.ContentLength < UploadFileMaxSize)
                        {
                            string SaveLocation = SaveLocationDir + Filename_DischargeSummary;
                            FileDisNotes.SaveAs(SaveLocation);
                        }
                    }
                    if (FileDeathIntimation.HasFile)
                    {
                        FileExt_DeathSummary = System.IO.Path.GetExtension(FileDeathIntimation.PostedFile.FileName);
                        string strDate = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss");
                        strDate = strDate.Replace(":", "_");
                        strDate = strDate.Replace(" ", "_");
                        strDate = strDate.Replace("-", "_");
                        Filename_DeathSummary = refno + "_" + hid + "_DTH" + "_" + strDate + FileExt_DeathSummary;
                        string SaveLocationDir = fBAL.getUploadPath("DISCHARGE");
                        if (!Directory.Exists(SaveLocationDir))
                        {
                            Directory.CreateDirectory(SaveLocationDir);
                        }

                        if (FileDeathIntimation.PostedFile.ContentLength > 0 && FileDeathIntimation.PostedFile.ContentLength < UploadFileMaxSize)
                        {
                            string SaveLocation = SaveLocationDir + Filename_DeathSummary;
                            FileDeathIntimation.SaveAs(SaveLocation);
                        }
                    }




                    FinalPreAuthDischargeDetails objFinalPreAuthDischargeDetails = new FinalPreAuthDischargeDetails();
                    objFinalPreAuthDischargeDetails.Refno = refno;
                    objFinalPreAuthDischargeDetails.DischargeDate = DDate;
                    objFinalPreAuthDischargeDetails.CreatedBy = CreatedBy;
                    objFinalPreAuthDischargeDetails.Userrole = "";
                    objFinalPreAuthDischargeDetails.DischargeType = ddlDischargetype.SelectedValue.Trim();
                    if (txtDeathDate.Value != "")
                    {
                        objFinalPreAuthDischargeDetails.DeathDate = objHelperDateUI.IndiaToUS(txtDeathDate.Value).ToString(pmjayDateFormat);
                        objFinalPreAuthDischargeDetails.DeathDoc = Filename_DeathSummary;
                    }
                    else
                    {
                        objFinalPreAuthDischargeDetails.DeathDate = null;
                        objFinalPreAuthDischargeDetails.DeathDoc = null;
                    }
                    objFinalPreAuthDischargeDetails.DischargeDoc = Filename_DischargeSummary;

                    string json = JsonConvert.SerializeObject(objFinalPreAuthDischargeDetails);
                    string response = objTMS_Member.InsertPreauthFinalDischargeDate(json);
                    if (response == "Success")
                    {
                        ShowMessage_DOM("Discharge Date is Updated successfully!", "", "", "");
                        //lblMsg.Text = "The Discharge Date is Updated!!";
                    }

                }
            }
            BindPreauthDischargeDateDetails(refno);
        }
        catch (HttpException ex)
        {
            appErr.Err_Log_Write("There seems to be an HttpException. Please inform the IT Team. -> Error : " + ex.ToString());
            ShowMessage("", "", "", "Something went wrong. The request could not be completed.");
        }
        catch (Exception ex)
        {
            appErr.Err_Log_Write("There seems to be an HttpException. Please inform the IT Team. -> Error : " + ex.ToString());
            ShowMessage("", "", "", "Something went wrong. The request could not be completed.");
        }
        finally
        {
        }
    }

    protected void BindPreauthDischargeDateDetails(string refno)
    {
        DataTable dt = null;
        try
        {
            string response1 = objTMS_Member.FetchPreauthDischargeDateDetails(refno);
            dt = objCommon.ConvertJsonToDataTable(response1);
            GV_DischargeNotes.DataSource = dt;
            GV_DischargeNotes.DataBind();
        }
        catch (Exception ex)
        {
            appErr.Err_Log_Write("There seems to be an HttpException. Please inform the IT Team. -> Error : " + ex.ToString());
            ShowMessage("", "", "", "Something went wrong. The request could not be completed.");
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    protected void btnFollowUpUpdate_Click(object sender, EventArgs e)
    {
        objTMS_Member = new TMS_Preauth_Model();
        try
        {
            string refno = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"]);
            string entitytype = Convert.ToString(Session["entitytype"]);
            //objPreauthBAL = new PreAuthBAL();
            //if (entitytype.Equals("H"))
            //{
            objHelperDateUI = new HelperDateUI();
            string pmjayDateFormat = "yyyy-MM-dd HH:mm:ss";
            if (FollowUpvalidation())
            {
                string FDate = objHelperDateUI.IndiaToUS(TextFollowUpdate.Value.Trim()).ToString(pmjayDateFormat);
                string FAdvice = txtAdvice.Text;
                string CreatedBy = Convert.ToString(Session["userid"]);

                PreauthDischargeFollowUpDetails objPreauthDischargeFollowUpDetails = new PreauthDischargeFollowUpDetails();
                objPreauthDischargeFollowUpDetails.Refno = refno;
                objPreauthDischargeFollowUpDetails.FollowupDate = FDate;
                objPreauthDischargeFollowUpDetails.FollowupAdvise = FAdvice;
                objPreauthDischargeFollowUpDetails.CreatedBy = CreatedBy;

                string json = JsonConvert.SerializeObject(objPreauthDischargeFollowUpDetails);
                string StrResponse = objTMS_Member.InsertPreauthDischargeFollowUpDetails(json);

                ShowMessage("Follow-Up details is updated successfully!", "", "", "");
                BindFollowUpUpdate(refno);
            }
            //  }

        }
        catch (HttpException ex)
        {
            appErr.Err_Log_Write("There seems to be an HttpException. Please inform the IT Team. -> Error : " + ex.ToString());
            ShowMessage("", "", "", "Something went wrong. The request could not be completed.");
        }
        catch (Exception ex)
        {
            appErr.Err_Log_Write("There seems to be an HttpException. Please inform the IT Team. -> Error : " + ex.ToString());
            ShowMessage("", "", "", "Something went wrong. The request could not be completed.");
        }
        finally
        {
        }
    }

    protected void BindFollowUpUpdate(string refno)
    {
        DataTable dt = null;
        try
        {
            string StrResponse1 = objTMS_Member.FetchPreauthDischargeFollowUpDetails(refno);
            dt = objCommon.ConvertJsonToDataTable(StrResponse1);
            GvFollowUp.DataSource = dt;
            GvFollowUp.DataBind();
        }
        catch (Exception ex)
        {
            appErr.Err_Log_Write("There seems to be an HttpException. Please inform the IT Team. -> Error : " + ex.ToString());
            ShowMessage("", "", "", "Something went wrong. The request could not be completed.");
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    //protected void Button1_Click(object sender, EventArgs e)
    //{
    //    ddltreamentstatus.ClearSelection();
    //    string filename = string.Empty;
    //    string filename1 = string.Empty;
    //    string refno = string.Empty;
    //    string hid = string.Empty;
    //    string SaveLocation = string.Empty;
    //    string SaveLocation1 = string.Empty;
    //    string createdBy = string.Empty;
    //    DateTime createdOn;
    //    string FileExt = string.Empty;
    //    string strDischargeType = "";
    //    string tpacode = "";
    //    try
    //    {
    //        //objPreauthBAL = new PreAuthBAL();
    //        objHelperDateUI = new HelperDateUI();
    //        string entitycode = Convert.ToString(Session["entitycode"]);
    //        refno = Convert.ToString(Request.QueryString["refno"]);
    //        hid = Convert.ToString(GetUploadDischargeMaxHid(refno));
    //        createdBy = Convert.ToString(Session["userid"]);
    //        createdOn = objHelperDateUI.IndiaToUS(DateTime.Now.ToString());

    //        if (ddlDischargetype.SelectedItem.Text != "Select Discharge Type")
    //        {
    //            strDischargeType = ddlDischargetype.SelectedItem.Text;
    //        }
    //        string module = "";
    //        if (Request.QueryString["module"] != null)
    //        {
    //            if (Convert.ToString(Request.QueryString["module"]).Equals("SP"))
    //            {
    //                module = "SP";
    //            }
    //        }
    //        string SaveLocationDir = ConfigurationManager.AppSettings["PreAuthFilesLocation"] + "\\";
    //        if (FileDisNotes.HasFile)
    //        {
    //            FileExt = System.IO.Path.GetExtension(FileDisNotes.PostedFile.FileName);
    //            filename = refno + "_" + hid + "_Discharge_" + module + FileExt;
    //            if (FileDisNotes.PostedFile.ContentLength > 0 && FileDisNotes.PostedFile.ContentLength < UploadFileMaxSize)
    //            {
    //                SaveLocation = SaveLocationDir + filename;
    //                FileDisNotes.SaveAs(SaveLocation);
    //            }
    //        }
    //        if (FileDeathIntimation.HasFile)
    //        {
    //            if (FileDeathIntimation.PostedFile.ContentLength > 0 && FileDeathIntimation.PostedFile.ContentLength < UploadFileMaxSize)
    //            {
    //                FileExt = System.IO.Path.GetExtension(FileDeathIntimation.PostedFile.FileName);
    //                filename1 = refno + "_" + hid + "_DeathInfo_" + module + FileExt;
    //                SaveLocation1 = SaveLocationDir + filename1;
    //                FileDeathIntimation.SaveAs(SaveLocation1);
    //            }
    //        }
    //        if (strDischargeType.Length > 0)
    //        {
    //            String deathDate = Convert.ToString(txtDeathDate.Value);
    //            //objPreauthBAL.InsertUploadDischargeNotesFile(refno, Convert.ToInt32(hid), filename, createdBy, DateTime.Now, strDischargeType, deathDate, filename1);
    //        }
    //        //if (strDischargeType.Contains("Death"))
    //        //{
    //        //    tpacode = objPreauthBAL.getTpaCode(refno);
    //        //    objPreauthBAL.InsertLockDetails(refno, tpacode, createdBy, "Case withheld because of Patient Death", "Preauth", "Lock");
    //        //}
    //        FillUploadDischargeNotesGrid(refno);



    //    }
    //    catch (HttpException ex)
    //    {
    //        ShowMessage("","","", "There seems to be an Network exception. Please inform the IT Team !! ");
    //    }
    //    catch (Exception Ex)
    //    {
    //        ShowMessage("","","", "There seems to be an exception. Please inform the IT Team !!" + Ex.ToString());
    //    }

    //}

    protected void GV_OTNotes1_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            string command = e.CommandName.ToString();
            if (command.Equals("DownloadDischargeSummary"))
            {
                string Filename = e.CommandArgument.ToString();
                LinkDownload_Click(Filename);
            }
            else if (command.Equals("DownloadDeath"))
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

    #endregion

    #region PRIVATE Methods
    private bool validation()
    {
        bool Returnflag = true;
        CultureInfo culture = new CultureInfo("ru-RU");

        DateTime dtAdmission = DateTime.MinValue;   // Initialize
        DateTime dtDischarge = DateTime.MinValue;
        DateTime dtDeath = DateTime.MinValue;

        bool admissionValid = true;
        bool dischargeValid = true;
        bool deathValid = true;

        // --- Admission Date ---
        if (!string.IsNullOrWhiteSpace(Lbl_AdmissionDate.Text))
        {
            if (!DateTime.TryParse(Lbl_AdmissionDate.Text.Trim(), culture, DateTimeStyles.None, out dtAdmission))
            {
                ShowMessage_DOM("", "", "Admission Date is Invalid.", "");
                Returnflag = false;
                admissionValid = false;
            }
        }
        else
        {
            ShowMessage_DOM("", "", "Admission Date is missing.", "");
            Returnflag = false;
            admissionValid = false;
        }

        // --- Discharge Date ---
        if (string.IsNullOrWhiteSpace(txtDischargeDate.Text))
        {
            ShowMessage_DOM("", "", "Discharge Date is Required.", "");
            Returnflag = false;
            dischargeValid = false;
        }
        else if (!DateTime.TryParse(txtDischargeDate.Text.Trim(), culture, DateTimeStyles.None, out dtDischarge))
        {
            ShowMessage_DOM("", "", "Please Enter Valid Discharge Date.", "");
            Returnflag = false;
            dischargeValid = false;
        }

        // Compare only if both are valid
        if (admissionValid && dischargeValid)
        {
            if (dtDischarge <= dtAdmission)
            {
                ShowMessage_DOM("", "", "Discharge Date must be greater than Admission Date.", "");
                Returnflag = false;
            }
        }

        // --- Death Date ---
        if (!string.IsNullOrWhiteSpace(txtDeathDate.Value))
        {
            if (DateTime.TryParse(txtDeathDate.Value.Trim(), culture, DateTimeStyles.None, out dtDeath))
            {
                if (admissionValid && dtDeath <= dtAdmission)
                {
                    ShowMessage_DOM("", "", "Death Date must be greater than Admission Date.", "");
                    Returnflag = false;
                }
            }
            else
            {
                ShowMessage_DOM("", "", "Please Enter Valid Death Date.", "");
                Returnflag = false;
            }
        }

        return Returnflag;
    }


    private bool FollowUpvalidation()
    {
        bool Returnflag = true;

        CultureInfo culture = new CultureInfo("ru-RU");
        DateTime dtAdmission = DateTime.MinValue;
        DateTime dtFollowUp = DateTime.MinValue;

        bool admissionValid = true;
        bool followUpValid = true;

        // --- Admission Date ---
        if (!string.IsNullOrWhiteSpace(Lbl_AdmissionDate.Text))
        {
            if (!DateTime.TryParse(Lbl_AdmissionDate.Text.Trim(), culture, DateTimeStyles.None, out dtAdmission))
            {
                ShowMessage("", "", "Admission Date is Invalid.", "");
                Returnflag = false;
                admissionValid = false;
            }
        }
        else
        {
            ShowMessage("", "", "Admission Date is missing.", "");
            Returnflag = false;
            admissionValid = false;
        }

        // --- FollowUp Date ---
        if (string.IsNullOrWhiteSpace(TextFollowUpdate.Value))
        {
            ShowMessage("", "", "FollowUp Date is Required.", "");
            Returnflag = false;
            followUpValid = false;
        }
        if (!string.IsNullOrWhiteSpace(TextFollowUpdate.Value.Trim()))
        {
            if (DateTime.TryParse(TextFollowUpdate.Value.Trim(), culture, DateTimeStyles.None, out dtFollowUp))
            {
                if (admissionValid && dtFollowUp <= dtAdmission)
                {
                    ShowMessage("", "", "FollowUp Date must be greater than Admission Date.", "");
                    Returnflag = false;
                    followUpValid = false;
                }
            }
        }
        // If everything is valid
        return Returnflag;
    }

    private bool LAMADAMAvalidation()
    {
        bool bFlag = false;
        string TreatmentType = QueryStringModule.DecryptParam("TreatmentType", Request.QueryString["TreatmentType"]);
        if (TreatmentType == "Medical Management")
        {
            if (Ddl_LAMADAMA_Med.SelectedValue.Trim() == "")
            {
                ShowMessage("", "", "Please Select LAMA DAMA.", "");
                bFlag = false;
            }
            else if (Ddl_LAMADAMA_MedDtls.SelectedValue.Trim() == "")
            {
                ShowMessage("", "", "Please Select LAMA DAMA Particulars.", "");
                bFlag = false;
            }
            else
            {
                bFlag = true;
            }
        }
        else if (TreatmentType == "Surgical Management")
        {
            if (Ddl_LAMADAMA_Sur.SelectedValue.Trim() == "")
            {
                ShowMessage("", "", "Please Select LAMA DAMA.", "");
                bFlag = false;
            }
            else if (Ddl_LAMADAMA_SurDtls.SelectedValue.Trim() == "")
            {
                ShowMessage("", "", "Please Select LAMA DAMA Particulars.", "");
                bFlag = false;
            }
            else
            {
                bFlag = true;
            }
        }
        return bFlag;
    }

    public void FillUploadDischargeNotesGrid(string refno)
    {
        //btntreatnment_update.Visible = false;
        DataTable dtTable1 = null;
        //objPreauthBAL = new PreAuthBAL();
        try
        {
            dtTable1 = new DataTable();
            //dtTable1 = objPreauthBAL.GetUploadDischargeNotes(refno);
            if (dtTable1.Rows.Count > 0)
            {
                GV_DischargeNotes.DataSource = dtTable1;
                GV_DischargeNotes.DataBind();

                if (Convert.ToString(dtTable1.Rows[0]["DeathDate1"]).Length > 0)
                {
                    txtDeathDate.Value = Convert.ToString(dtTable1.Rows[0]["DeathDate1"]);
                    txtDeathDate.Disabled = true;
                }

                if (Convert.ToString(dtTable1.Rows[0]["DeathIntLetter1"]).Length > 0)
                    FileDeathIntimation.Enabled = false;
                string dischargetype = dtTable1.Rows[0]["DISCHARGETYPE"].ToString();
                if (dischargetype == "Discharged Against Medical Adv")
                {
                    dischargetype = "Discharged Against Medical Advice";
                }
                if (ddlDischargetype.Items.FindByText(dischargetype) != null || !string.IsNullOrEmpty(dischargetype))
                {
                    ddlDischargetype.ClearSelection();
                    ddlDischargetype.Items.FindByText(dischargetype).Selected = true;
                    ddlDischargetype.Enabled = false;
                    //btntreatnment_update.Visible = true;

                    TR1.Style.Add("visibility", "visible");
                }
            }
            //else
            //{
            //    ShowMessage("","","", "No Items to Display!!");
            //}
        }
        catch (Exception Ex)
        {
            throw;
        }
    }

    protected void LinkDownload_Click1(string Filename)
    {
        string fixedpath = ConfigurationManager.AppSettings["PreAuthFilesLocation"] + "\\";
        string buff = Filename.ToString();
        //  int buff1 = GridViewShowUploadedFiles.SelectedIndex;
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

    private int GetUploadDischargeMaxHid(string refno)
    {
        int hid = 0;
        try
        {
            //objPreauthBAL = new PreAuthBAL();
            //hid = objPreauthBAL.GetUploadDischargeMaxHid(refno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return hid;
    }

    #endregion

    protected void Btn_LAMADAMA_Click(object sender, EventArgs e)
    {
        objTMS_Member = new TMS_Preauth_Model();
        try
        {
            string refno = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"]);
            string entitytype = Convert.ToString(Session["entitytype"]);
            if (LAMADAMAvalidation())
            {
                string FDate = TextFollowUpdate.Value.Trim();
                string FAdvice = txtAdvice.Text;
                string CreatedBy = Convert.ToString(Session["userid"]);

                PreauthDischargeLAMADAMADetails objPreauthDischargeLAMADAMADetails = new PreauthDischargeLAMADAMADetails();
                objPreauthDischargeLAMADAMADetails.RefNo = refno;
                string TreatmentType = QueryStringModule.DecryptParam("TreatmentType", Request.QueryString["TreatmentType"]);
                if (TreatmentType == "Medical Management")
                {
                    objPreauthDischargeLAMADAMADetails.CaseType = "M";
                    objPreauthDischargeLAMADAMADetails.LamaDamaType = Ddl_LAMADAMA_Med.SelectedValue;
                    objPreauthDischargeLAMADAMADetails.Particulars = Ddl_LAMADAMA_MedDtls.SelectedValue;
                }
                else if (TreatmentType == "Surgical Management")
                {
                    objPreauthDischargeLAMADAMADetails.CaseType = "S";
                    objPreauthDischargeLAMADAMADetails.LamaDamaType = Ddl_LAMADAMA_Sur.SelectedValue;
                    objPreauthDischargeLAMADAMADetails.Particulars = Ddl_LAMADAMA_SurDtls.SelectedValue;
                }
                objPreauthDischargeLAMADAMADetails.CreatedBy = CreatedBy;
                string json = JsonConvert.SerializeObject(objPreauthDischargeLAMADAMADetails);
                string StrResponse = objTMS_Member.InsertPreauthDischargeLAMADAMADetails(json);
                ShowMessage("LAMA DAMA details is updated successfully!", "", "", "");
                BindLAMADAMADetails(refno);
            }

        }
        catch (HttpException ex)
        {
            appErr.Err_Log_Write("There seems to be an HttpException. Please inform the IT Team. -> Error : " + ex.ToString());
            ShowMessage("", "", "", "Something went wrong. The request could not be completed.");
        }
        catch (Exception ex)
        {
            appErr.Err_Log_Write("There seems to be an HttpException. Please inform the IT Team. -> Error : " + ex.ToString());
            ShowMessage("", "", "", "Something went wrong. The request could not be completed.");
        }
        finally
        {
        }
    }

    protected void BindLAMADAMADetails(string refno)
    {
        DataTable dt = null;
        try
        {
            string TreatmentType = QueryStringModule.DecryptParam("TreatmentType", Request.QueryString["TreatmentType"]);
            string StrResponse1 = objTMS_Member.FetchPreauthDischargeLAMADAMADetails(refno);
            dt = objCommon.ConvertJsonToDataTable(StrResponse1);
            if (TreatmentType == "Medical Management")
            {
                grd_LAMADAMA_Med.DataSource = dt;
                grd_LAMADAMA_Med.DataBind();
            }
            else if (TreatmentType == "Surgical Management")
            {
                grd_LAMADAMA_Sur.DataSource = dt;
                grd_LAMADAMA_Sur.DataBind();
            }
        }
        catch (Exception ex)
        {
            appErr.Err_Log_Write("There seems to be an HttpException. Please inform the IT Team. -> Error : " + ex.ToString());
            ShowMessage("", "", "", "Something went wrong. The request could not be completed.");
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }
    private void BindAllDropDownDetails()
    {
        try
        {
            List<InputData> objinput = new List<InputData>();
            objinput.Add(new InputData { Category = "TMS_TREATMENTSTATUS" });
            objinput.Add(new InputData { Category = "TMS_PATIENTSTATUS" });

            string jsonString = JsonConvert.SerializeObject(objinput, Newtonsoft.Json.Formatting.Indented);
            List<TwoFieldData> objTwoFields = objModel_Member.BIS_Get_Category_Details(jsonString);

            // Bind Treament Status DropDownList
            ddltreamentstatus.DataSource = objTwoFields.Where(c => c.Type == "TMS_TREATMENTSTATUS").ToList();
            ddltreamentstatus.DataTextField = "Text";
            ddltreamentstatus.DataValueField = "Value";
            ddltreamentstatus.DataBind();
            ddltreamentstatus.Items.Insert(0, new ListItem("Select", "0"));
            //ddltreamentstatus.SelectedValue = "0";

            // Bind Patient Status DropDownList
            ddlpatientstatus.DataSource = objTwoFields.Where(c => c.Type == "TMS_PATIENTSTATUS").ToList();
            ddlpatientstatus.DataTextField = "Text";
            ddlpatientstatus.DataValueField = "Value";
            ddlpatientstatus.DataBind();
            ddlpatientstatus.Items.Insert(0, new ListItem("Select", "0"));
            //ddlpatientstatus.SelectedValue = "0";
        }
        catch (Exception Ex)
        {
            appErr.Err_Log_Write("There seems to be an HttpException. Please inform the IT Team. -> Error : " + Ex.ToString());
        }
    }

    protected void grd_LAMADAMA_Med_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            string lamaTypeValue = DataBinder.Eval(e.Row.DataItem, "LAMADAMA_TYPE").ToString();
            string particularsValue = DataBinder.Eval(e.Row.DataItem, "PARTICULARS").ToString();

            ListItem lamaItem = Ddl_LAMADAMA_Med.Items.FindByValue(lamaTypeValue);
            if (lamaItem != null)
            {
                e.Row.Cells[0].Text = lamaItem.Text;   // Column 0 = LAMADAMA_TYPE
            }
            ListItem particularsItem = Ddl_LAMADAMA_MedDtls.Items.FindByValue(particularsValue);
            if (particularsItem != null)
            {
                e.Row.Cells[1].Text = particularsItem.Text; // Column 1 = PARTICULARS
            }
        }
    }

    protected void grd_LAMADAMA_Sur_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            string lamaTypeValue = DataBinder.Eval(e.Row.DataItem, "LAMADAMA_TYPE").ToString();
            string particularsValue = DataBinder.Eval(e.Row.DataItem, "PARTICULARS").ToString();

            ListItem lamaItem = Ddl_LAMADAMA_Sur.Items.FindByValue(lamaTypeValue);
            if (lamaItem != null)
            {
                e.Row.Cells[0].Text = lamaItem.Text;   // Column 0 = LAMADAMA_TYPE
            }
            ListItem particularsItem = Ddl_LAMADAMA_SurDtls.Items.FindByValue(particularsValue);
            if (particularsItem != null)
            {
                e.Row.Cells[1].Text = particularsItem.Text; // Column 1 = PARTICULARS
            }
        }
    }
    public void SetControlsEnabled(Control parent, bool enabled)
    {
        // Disable ASP.NET server controls
        foreach (Control c in parent.Controls)
        {
            WebControl wc = c as WebControl;
            if (wc != null)
            {
                wc.Enabled = enabled;
            }

            // Recursively handle child controls
            if (c.HasControls())
            {
                SetControlsEnabled(c, enabled);
            }
        }

        // Disable HTML-side controls (calendar icons, input click)
        string js = "setControlsEnabledDynamic('" + parent.ClientID + "', " + (enabled ? "true" : "false") + ");";

        ScriptManager.RegisterStartupScript(
            this,
            this.GetType(),
            "disable_" + parent.ClientID,
            js,
            true
        );
    }

    protected void Lbtn_DischargePhoto_Click(object sender, EventArgs e)
    {
        try
        {
            LinkButton linkBtn = (LinkButton)sender;
            string filename = linkBtn.CommandArgument;
            LinkDownload_Click(filename);
        }
        catch (HttpException ex)
        {
            ShowMessage_DOM("", "", "", "There seems to be network exception. Please inform the IT team.");
            appErr.Err_Log_Write("Stage2-LbDocumentDownload_Click Error -> " + ex.ToString());
        }
        catch (Exception ex)
        {
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
            appErr.Err_Log_Write("Stage2-LbDocumentDownload_Click Error -> " + ex.ToString());
        }
    }
}
