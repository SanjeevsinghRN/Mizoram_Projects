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
using System.Text;
using System.IO;
using RN.CLAIM_MODEL;
using AjaxControlToolkit;
using System.Collections.Generic;

public partial class HospEmpanel_Stage7 : BasePage
{
    #region PRIVATE FIELDS
    HEM_Model objAttachementDetails = new HEM_Model();
    HelperDateUI objHelperDateUI = null;
    Err_Log appErr = new Err_Log();
    int cachexp = 5;
    string Temppath = ConfigurationManager.AppSettings["TempFolder"]; //Bugid: 6617
    string status = string.Empty;
    string verifierstatus = string.Empty;
    string validatorstatus = string.Empty;
    string approverstatus = string.Empty;
    string Oldstatus = string.Empty;
    string Lateststatus = string.Empty;
    string userRole = string.Empty;
    #endregion

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["refno"] != null)
                {
                    string userRole = Session["userid"] != null ? Session["userid"].ToString() : string.Empty;
                    string strRefno = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"].ToString());
                    strRefno = strRefno.Trim('\"').ToString();
                    string strHid = string.Empty;
                    if (objAttachementDetails.CheckBlackList(strRefno) != true)
                    {
                        ViewState["REFNO"] = strRefno;
                        if (Request.QueryString["HID"] != null)
                        {
                            strHid = QueryStringModule.DecryptParam("HID", Request.QueryString["HID"].ToString()); //Request.QueryString["HID"].ToString();
                            strHid = strHid.Trim('\"').ToString();
                        }
                        else
                        {
                            strHid = objAttachementDetails.GetHidwithdraft(strRefno);
                            strHid = strHid.Trim('\"').ToString();
                        }
                        ViewState["HID"] = Convert.ToString(strHid.Trim('\"'));
                        GetEmpanelmentData(strRefno, strHid);
                        GetEmpanelmentDataHistory(strRefno, strHid);
                        GetEmpanelmentHistoryStatus(strRefno);
                        if (Session["userRole"] != null)
                        {
                            userRole = Session["userRole"].ToString();
                            ViewState["UserRole"] = userRole;
                            hfUserRole.Value = userRole;
                            //pnlDeclaration.Visible = userRole.Equals("SHA HCP Verifier", StringComparison.OrdinalIgnoreCase);
                            if (hfUserRole.Value.ToUpper() == "SHA HCP VERIFIER")
                            {
                                pnlDeclaration.Visible = true;
                                if (status.ToUpper() == "SUBMITTED" || status.ToUpper() == "INFO SUBMITTED")
                                {
                                    DdlVerifierStatus.Enabled = true;
                                    TxtStage7Remarks.Enabled = true;
                                    BtnValidate.Visible = true;
                                }
                                else
                                {
                                    DdlVerifierStatus.Enabled = false;
                                    TxtStage7Remarks.Enabled = false;
                                    BtnValidate.Visible = false;
                                }
                            }
                            if (hfUserRole.Value == "SHA HCP Verifier" || hfUserRole.Value == "DVC")
                            {
                                GetProviderStatusDetails(userRole, "1");
                                pnlVerifierSection.Visible = true;
                                if (hfUserRole.Value.ToUpper() == "DVC")
                                {
                                    if (status.ToUpper() == "VERIFIED")
                                    {
                                        DdlVerifierStatus.Enabled = true;
                                        TxtStage7Remarks.Enabled = true;
                                        BtnValidate.Visible = true;
                                        BtnValidate.Text = "Validate";
                                    }
                                    else
                                    {
                                        DdlVerifierStatus.Enabled = false;
                                        TxtStage7Remarks.Enabled = false;
                                        BtnValidate.Visible = false;
                                    }

                                }
                            }
                            else if (hfUserRole.Value.ToUpper() == "SVC")
                            {
                                pnlVerifierSection.Visible = true;
                                BtnSaveEdit.Text = "Save";
                                GetProviderStatusDetails(userRole, "1");
                                bool checkedstatus = chkSubmitToSVC.Checked;
                                if ((status.ToUpper() == "VERIFIED" && checkedstatus) || status.ToUpper() == "VALIDATED")
                                {
                                    DdlVerifierStatus.Enabled = true;
                                    TxtStage7Remarks.Enabled = true;
                                    BtnValidate.Visible = true;
                                    BtnValidate.Text = "Approve";
                                }
                                else
                                {
                                    DdlVerifierStatus.Enabled = false;
                                    TxtStage7Remarks.Enabled = false;
                                    BtnValidate.Visible = false;
                                }
                            }
                            else if (hfUserRole.Value == "Hospital Empanelment Officer")
                            {
                                int hid = Convert.ToInt32(ViewState["HID"]);
                                string latestStatus = ViewState["LatestStatus"] != null ? ViewState["LatestStatus"].ToString() : string.Empty;

                                int currentHID = Convert.ToInt32(ViewState["HID"]);

                                string latestHIDStr = objAttachementDetails.GetHidwithdraft(strRefno).Trim('\"');
                                int latestHID = Convert.ToInt32(latestHIDStr);
                                if (currentHID == latestHID && (latestStatus.Equals("APPROVED", StringComparison.OrdinalIgnoreCase) || latestStatus.Equals("NEED MORE INFO", StringComparison.OrdinalIgnoreCase)))
                                {
                                    btn_rerequest.Visible = true;
                                    trbtn.Visible = true;
                                    trsubmit.Visible = false;
                                    trStatus.Visible = false;
                                    trremarks.Visible = false;
                                }
                                else
                                {
                                    trsubmit.Visible = true;
                                    trStatus.Visible = true;
                                    trremarks.Visible = true;
                                    btn_rerequest.Visible = false;
                                    trbtn.Visible = false;
                                }
                                GetProviderStatusDetails(userRole, "1");
                            }
                            else
                            {
                                pnlVerifierSection.Visible = false;
                            }
                        }
                        else
                        {
                            pnlVerifierSection.Visible = false;
                        }
                    }
                    else
                    {
                        //divmessage.Attributes.Add("class", "alert alert-danger fade_alert in");
                        ShowMessage_DOM("", "", "Invalid Ref Id.", "");
                        //lblMsgEmpanellment.Text = "Invalid Ref Id.";
                    }
                }
                else
                {
                    Response.Redirect(QueryStringModule.Encrypt("Stage1.aspx?payercode=T_18193&payerschemecode=116935"));
                }
            }
        }
        catch(Exception ex)
        {
            //lblMsgEmpanellment.Text = "An error occurred while loading the page.";
            ShowMessage_DOM("", "", "", "An error occurred while loading the page." + ex.Message);
            appErr.Err_Log_Write("Stage7-Page_Load Error -> " + ex.ToString());
        }

        //Vicky {File Upload Logic}
        #region FileUpload Handling

        HandleFileUpload(FileApplicationForm, lblFileApplicationForm, "FileApplicationForm", Temppath);
        HandleFileUpload(FileNABH_GOI_STANDARD, lblFileNABH_GOI_STANDARD, "FileNABH_GOI_STANDARD", Temppath);
        HandleFileUpload(FileUpload1, lbl_FileUpload1, "FileUpload1", Temppath);
        HandleFileUpload(FileUpload2, lbl_FileUpload2, "FileUpload2", Temppath);
        HandleFileUpload(FileUpload3, lbl_FileUpload3, "FileUpload3", Temppath);
        HandleFileUpload(FileUpload4, lbl_FileUpload4, "FileUpload4", Temppath);
        HandleFileUpload(FileUpload5, lbl_FileUpload5, "FileUpload5", Temppath);

        #endregion
    }
    private void HandleFileUpload(FileUpload fileUploadControl, Label labelControl, string sessionKey, string temppath)
    {
        string filePath = Path.Combine(temppath, "");

        if (fileUploadControl.HasFile)
        {
            string fileName = Path.GetFileName(fileUploadControl.FileName);
            fileUploadControl.SaveAs(Path.Combine(filePath, fileName));
            Session[sessionKey] = fileName;
            labelControl.Text = fileName;
        }
        else if (Session[sessionKey] != null)
        {
            string storedFileName = Session[sessionKey].ToString();
            string fullStoredPath = Path.Combine(filePath, storedFileName);

            //if (File.Exists(fullStoredPath))
            //{
            //    labelControl.Text = storedFileName;
            //}
            //else
            {
                labelControl.Text = "";
                Session.Remove(sessionKey);
            }
        }
        else
        {
            labelControl.Text = "";
        }
    }

    private void GetEmpanelmentData(string strRefId, string Hid)
    {
        DataTable dt = new DataTable();
        try
        {
            dt = objAttachementDetails.GetEmpanelmentData(strRefId, Hid);
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                refno.InnerText = strRefId;
                ViewState["PayerCode"] = Convert.ToString(dr["PAYER_CODE"].ToString());
                if (dr["PROVIDER_TYPE"].ToString().ToUpper() == "HOSPITAL")
                {
                    ViewState["PROVIDER_TYPE_H_D"] = "H";
                }
                else if (dr["PROVIDER_TYPE"].ToString().ToUpper() == "DIAGNOSTIC CENTER")
                {
                    ViewState["PROVIDER_TYPE_H_D"] = "D";
                }
                else if (dr["PROVIDER_TYPE"].ToString().ToUpper() == "AUTISM TREATING CENTER")
                {
                    ViewState["PROVIDER_TYPE_H_D"] = "A";
                }

                lblApplicationForm.Text = dr["SIGNED_SEALED_APP_FORM"].ToString();
                TxtApplicationFormRemarks.Text = dr["SIGNED_SEALED_APP_FORM_REMARKS"].ToString();

                lblNABH_GOI_STANDARD.Text = dr["NABH_GOI_STANDARD_FILE"].ToString();
                txtNABH_GOI_STANDARD.Text = dr["NABH_GOI_STANDARD_REMARKS"].ToString();

                lblFileUpload1.Text = dr["DOCUEMNT1"].ToString();
                txtFileUpload1.Text = dr["DOCUEMNT1_REMARKS"].ToString();

                lblFileUpload2.Text = dr["DOCUEMNT2"].ToString();
                txtFileUpload2.Text = dr["DOCUEMNT2_REMARKS"].ToString();

                lblFileUpload3.Text = dr["DOCUEMNT3"].ToString();
                txtFileUpload3.Text = dr["DOCUEMNT3_REMARKS"].ToString();

                lblFileUpload4.Text = dr["DOCUEMNT4"].ToString();
                txtFileUpload4.Text = dr["DOCUEMNT4_REMARKS"].ToString();

                lblFileUpload5.Text = dr["DOCUEMNT5"].ToString();
                txtFileUpload5.Text = dr["DOCUEMNT5_REMARKS"].ToString();

                ViewState["MD_MAIL"] = dr["MD_EMAIL"].ToString();
                ViewState["APPLICANT_EMAIL_ID"] = dr["APPLICANT_EMAIL_ID"].ToString();
                ViewState["PROVIDER_ENTITY_NAME"] = dr["PROVIDER_ENTITY_NAME"].ToString();
                ViewState["PROVIDER_TYPE"] = dr["PROVIDER_TYPE"].ToString();

                CBDeclaration.Checked = true;
                status = dr["CURRENT_STATUS"].ToString().Trim();

                verifierstatus = dr["VERIFIER_STATUS"].ToString().Trim();
                validatorstatus = dr["VALIDATOR_STATUS"].ToString().Trim();
                approverstatus = dr["APPROVE_STATUS"].ToString().Trim();

                if (!string.IsNullOrEmpty(status) && (status != "DRAFT"))
                {
                    ControlHelper.DisableControls(Page.Controls);
                }
                if (ViewState["LatestStatus"] == null || string.IsNullOrEmpty(ViewState["LatestStatus"].ToString()))
                {
                    status = dr["CURRENT_STATUS"].ToString().Trim();
                    ViewState["LatestStatus"] = status;
                }
                bool requested_to_SVC = false;
                if (dr["ISAPPROVALREQUESTED"] != DBNull.Value && !string.IsNullOrWhiteSpace(dr["ISAPPROVALREQUESTED"].ToString()))
                {
                    requested_to_SVC = Convert.ToBoolean(dr["ISAPPROVALREQUESTED"]);
                }
                pnlDeclaration.Visible = requested_to_SVC;
                chkSubmitToSVC.Checked = requested_to_SVC;
                if (requested_to_SVC == true)
                {
                    chkSubmitToSVC.Enabled = false;
                }

                if (Session["userRole"] != null)
                {
                    userRole = Session["userRole"].ToString();
                    string current_status = dr["CURRENT_STATUS"].ToString().Trim();
                    HdnCurrentStatus.Value = current_status;
                    if (userRole.Contains("DVC") || userRole.Contains("SVC"))
                    {
                        ControlHelper.DisableControls(Page.Controls);
                    }
                }
                Oldstatus = dr["CURRENT_STATUS"].ToString().Trim();
            }
        }
        catch(Exception ex)
        {
            //lblMsgEmpanellment.Text = "There seems to be an exception. Please Inform the IT Team.";
            ShowMessage_DOM("", "", "", "There seems to be network exception. Please inform the IT team.");
            appErr.Err_Log_Write("Stage7-GetEmpanelmentData Error -> " + ex.ToString());
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }

    private void GetEmpanelmentDataHistory(string strRefId, string Hid)
    {
        DataTable dt = new DataTable();
        try
        {
            dt = objAttachementDetails.GetEmpanelmentData(strRefId, Hid);
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                refno.InnerText = strRefId;

                if (ViewState["LatestStatus"] == null || string.IsNullOrEmpty(ViewState["LatestStatus"].ToString()))
                {
                    status = dr["CURRENT_STATUS"].ToString().Trim();
                    ViewState["LatestStatus"] = status;
                }
            }
        }
        catch(Exception ex)
        {
            //lblMsgEmpanellment.Text = "There seems to be an exception. Please Inform the IT Team.";
            ShowMessage_DOM("", "", "", "There seems to be network exception. Please inform the IT team.");
            appErr.Err_Log_Write("Stage7-GetEmpanelmentDataHistory Error -> " + ex.ToString());
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }
    protected void BtnEmpanelAppForm_Click(object sender, EventArgs e)
    {
        string strRefno = string.Empty;
        string strHid = string.Empty;

        try
        {
            strRefno = Convert.ToString(ViewState["REFNO"]);
            strHid = Convert.ToString(ViewState["HID"]);
            int hid = Int32.Parse(strHid);
            string entitytype = Convert.ToString(ViewState["PROVIDER_TYPE_H_D"]);
            string pageUrl = QueryStringModule.Encrypt("../LabSync/HospitalEmpanelmentReqPrint.aspx?refno=" + strRefno + "&hid=" + strHid + "&entitytype=" + entitytype);
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.open('" + pageUrl + "')", true);

        }
        catch (HttpException ex)
        {
            //lblMsgEmpanellment.Text = "There seems to be an exception. Please Inform the IT Team.";
            ShowMessage_DOM("", "", "", "There seems to be network exception. Please inform the IT team.");
            appErr.Err_Log_Write("Stage7-BtnEmpanelAppForm_Click Error -> " + ex.ToString());
            //divmessage.Attributes.Add("class", "alert alert-danger fade_alert in"); 
            //lblMsgEmpanellment.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            //lblMsgEmpanellment.Text = "There seems to be an exception. Please Inform the IT Team.";
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
            appErr.Err_Log_Write("Stage7-BtnEmpanelAppForm_Click Error -> " + ex.ToString());
            //divmessage.Attributes.Add("class", "alert alert-danger fade_alert in"); 
            //lblMsgEmpanellment.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team.";
        }
    }

    protected void BtnPackageRateList_Click(object sender, EventArgs e)
    {
        string filename = string.Empty;
        try
        {
            string payercode = ConfigurationManager.AppSettings["DefaultPayerCode"].ToString();
            filename = objAttachementDetails.GetPackageListFileName(payercode);
            LinkDownload_Click(filename);

        }
        catch (HttpException ex)
        {
           // lblMsgEmpanellment.Text = "There seems to be an exception. Please Inform the IT Team.";
            appErr.Err_Log_Write("Stage7-BtnPackageRateList_Click Error -> " + ex.ToString());
            //divmessage.Attributes.Add("class", "alert alert-danger fade_alert in");
            ShowMessage_DOM("", "", "", "There seems to be network exception. Please inform the IT team.");
            //lblMsgEmpanellment.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            //lblMsgEmpanellment.Text = "There seems to be an exception. Please Inform the IT Team.";
            appErr.Err_Log_Write("Stage7-BtnPackageRateList_Click Error -> " + ex.ToString());
            //divmessage.Attributes.Add("class", "alert alert-danger fade_alert in");
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
            //lblMsgEmpanellment.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team.";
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
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.alert('This file does not exist.');", true);
        }
    }

    private void SendEmpanelApprovalEmailToHospital(string refno)
    {
        string subject = "";
        string message = "";
        string entityname = "";
        string passmsg = "";
        string cc = "";
        //string to = ViewState["MD_MAIL"].ToString() + "," + ViewState["APPLICANT_EMAIL_ID"].ToString();
        string to = ViewState["MD_MAIL"].ToString();
        string reqtime = DateTime.Now.ToString("dd/MM/yyyy hh:mm tt");

        entityname = ViewState["PROVIDER_ENTITY_NAME"].ToString();
        //string payername = "UIIC - CMCHISTN";
        string providertype = ViewState["PROVIDER_TYPE"].ToString();
        string hospsubtype = ViewState["HOSP_TYPE"].ToString();

        string status = "Submited";
        if (Ddlproviderstatus.SelectedIndex > 0)
        {
            status = Ddlproviderstatus.SelectedItem.Text.ToString().Trim();
        }

        subject = "Empanelment Request Has Been Approved.";
        message = "Dear " + entityname + ",\n\n" +
        "We hereby inform you that your HCP of " + hospsubtype + " with Reference ID as " + refno + " has been successfully Empaneled in the MUHCS Health ERP System.\n" +
        "Thank you for your cooperation.\n" +
        "Need Help?\n" +
        "For assistance or support, please contact our helpdesk at 0389-2328223.\n" +
        "We’re glad to have you on board!\n\n" +
        "Warm regards,\n" +
        "MUHCS ERP Support Team\n" +
        "mizoramuat@gmail.com" +
        "\n\n\n-------------------------------------------------------------------------------------------------------------------------------------------------------------------\n" +
        "Welcome...!!\n" +
        "POWERED BY\n" +
        "DISCLAIMER: The information in this message is confidential and may be legally privileged. It is intended solely for the addressee. Access to this message by anyone else is unauthorized. If you are not the intended recipient, any disclosure, copying, or distribution of the message, or any action or omission taken by you in reliance on it, is prohibited and may be unlawful. Please immediately contact the sender if you have received this message in error. The organization is not responsible for any damage caused by a virus or alteration of the e-mail by a third party or otherwise." +
        "Thank you:";

        //if (ViewState["PayerCode"] != null && ViewState["PayerCode"].ToString().Trim().Equals("T_18193"))
        //{
        //   cc = "siyer@mdindia.com,tarasar@mdindia.com,esraj@mdindia.com,kramakrishna@mdindia.com,cmchs_pm1@mdindia.com,drprem@vidalhealthtpa.com,cmchisempanelment@vidalhealthtpa.com,ganesh.balachandran@mediassist.in,yogesh.neelakandan@mediassist.in,empanellement@mediassist.in";
        //}
        new HelperBAL().EmailGenerator(to, cc, subject, message);

    }

    public string GetCurrentStatus(String strRefId, string strHid)
    {
        try
        {
            string response = objAttachementDetails.GetCurrentStatus(strRefId, strHid);
            return response;
        }
        catch (Exception Ex)
        {
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + Ex.Message);
            //lblMsgEmpanellment.Text = "There seems to be an exception. Please Inform the IT Team.";
            ShowMessage_DOM("", "", "", "There seems to be an exception. Please Inform the IT Team.");
            appErr.Err_Log_Write("Stage7-GetCurrentStatus Error -> " + Ex.ToString());
            return "";
        }
    }

    public Boolean ValidateEmapanelmentRequest()
    {
        string specialCharError = objAttachementDetails.SpecialCharacterErrorMsg();
        if (ViewState["REFNO"] == null || ViewState["REFNO"].ToString().Length < 2)
        {
            //divmessage.Attributes.Add("class", "alert alert-danger fade_alert in");
            ShowMessage_DOM("", "", "Please Insert Hospital Empanelment Request First.", "");          
            //lblMsgEmpanellment.Text = "Please Insert Hospital Empanelment Request First.";
            return false;
        }
        TextBox[] spRemarks = new TextBox[] { TxtApplicationFormRemarks, txtNABH_GOI_STANDARD, txtFileUpload1, txtFileUpload2, txtFileUpload3, txtFileUpload4, txtFileUpload5 };
        string[] spRemarksText = new string[] { "Signed and Sealed Application Form - Remarks", "NABH/GOI Standard Certificate - Remarks", "Document1 - Remarks", "Document2 - Remarks", "Document3 - Remarks", "Document4 - Remarks", "Document5 - Remarks", };
        for (int i = 0; i < spRemarks.Length; i++)
        {
            if (spRemarks[i].Text.Trim().Length > 0)
            {
                if (!objAttachementDetails.checkSpecialChar(spRemarks[i].Text.Trim()))
                {
                    //divmessage.Attributes.Add("class", "alert alert-danger fade_alert in");
                    ShowMessage_DOM("", "", specialCharError + " in " + spRemarksText[i] + ".", ""); //lblMsgEmpanellment.Text = specialCharError + " in " + spRemarksText[i] + ".";
                    return false;
                }
            }
        }

        if ((FileApplicationForm.PostedFile != null && FileApplicationForm.PostedFile.FileName.Length == 0) && lblApplicationForm.Text == "")
        {
            FileApplicationForm.Focus();
            //divmessage.Attributes.Add("class", "alert alert-danger fade_alert in");
            ShowMessage_DOM("", "", "Please Upload Signed and Sealed Application Form.", "");
            //lblMsgEmpanellment.Text = "Please Upload Signed and Sealed Application Form.";
            return false;
        }
        if (!CBDeclaration.Checked)
        {
            CBDeclaration.Focus();
            //divmessage.Attributes.Add("class", "alert alert-danger fade_alert in");
            ShowMessage_DOM("", "", "Please Accept Terms & Conditions.", ""); 
            //lblMsgEmpanellment.Text = "Please Accept Terms & Conditions.";
            return false;
        }
        return true;
    }

    private string[] ValidateMedicalCareEstablishmentRegistrationDocs(FileUpload[] FileMedicalDoc, string[] ArrLabelNames, string Refno, string Hid)
    {
        int TotlalFiles;
        string[] ArrFileNames;
        string strFilename = string.Empty;
        string strFileId = "";
        string SaveLocationDir = "";
        int count = 0;
        string FileExt = "";

        TotlalFiles = FileMedicalDoc.Length;
        ArrFileNames = new string[TotlalFiles];

        foreach (FileUpload upFile in FileMedicalDoc)
        {
            strFileId = Refno + "_" + Hid + "_";
            SaveLocationDir = ConfigurationManager.AppSettings["EmpanelmentDoc"];
            if ((upFile.PostedFile != null) && (upFile.PostedFile.ContentLength > 0))
            {
                string strDate = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss");
                strDate = strDate.Replace(":", "_");
                strDate = strDate.Replace(" ", "_");
                strFileId = strFileId + strDate + "_" + ArrLabelNames[count];

                strFilename = strFileId;
                if (strFilename.Length > 200)
                {
                    strFilename = strFilename.Substring(0, 196);
                    strFilename = strFilename + "...";
                }

                FileExt = System.IO.Path.GetExtension(upFile.PostedFile.FileName);
                if (!Directory.Exists(SaveLocationDir))
                {
                    Directory.CreateDirectory(SaveLocationDir);
                }
                string finalFilePath = Path.Combine(SaveLocationDir, strFilename + FileExt);
                string tempFilePath = Path.Combine(Temppath, upFile.FileName);
                if (File.Exists(tempFilePath))
                {
                    // Check if destination file already exists, delete it or generate a new name
                    if (File.Exists(finalFilePath))
                    {
                        File.Delete(finalFilePath);
                    }
                    File.Move(tempFilePath, finalFilePath);
                }
                else
                {
                    upFile.SaveAs(finalFilePath);
                }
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
        return ArrFileNames;
    }

    protected void BtnSaveEdit_Click(object sender, EventArgs e)
    {
        string remarks = string.Empty;
        string strCurrentStatus = string.Empty;
        string strNewStatus = string.Empty;
        string ReffNo = string.Empty;
        string strHid = string.Empty;
        string[] strArr = new string[8];

        try
        {
            HospitalEmpanelmentDataBO_v1 objHospitalEmpanelmentDataBO = new HospitalEmpanelmentDataBO_v1();
            objHelperDateUI = new HelperDateUI();
            FileUpload[] fileApp = new FileUpload[8] { FileApplicationForm, FilePackageList, FileNABH_GOI_STANDARD, FileUpload1, FileUpload2, FileUpload3, FileUpload4, FileUpload5 };

            ReffNo = Convert.ToString(ViewState["REFNO"]);
            strHid = Convert.ToString(ViewState["HID"]);

            if (ValidateEmapanelmentRequest())
            {
                strCurrentStatus = GetCurrentStatus(ReffNo, strHid);
                strCurrentStatus = strCurrentStatus.Replace("\\", "").Trim('"');
                strArr[0] = "ApplicationForm";
                strArr[1] = "PackageRateList";
                strArr[2] = "NABH_GOI_STANDARD";

                strArr[3] = "DOCUMENT1";
                strArr[4] = "DOCUMENT2";
                strArr[5] = "DOCUMENT3";
                strArr[6] = "DOCUMENT4";
                strArr[7] = "DOCUMENT5";

                string reffno = Convert.ToString(ViewState["REFNO"]);
                string hid = Convert.ToString(ViewState["HID"]);
                objHospitalEmpanelmentDataBO.REFNO = reffno;
                objHospitalEmpanelmentDataBO.HID = Convert.ToInt64(hid);
                strArr = ValidateMedicalCareEstablishmentRegistrationDocs(fileApp, strArr, reffno, hid);

                if (FileApplicationForm != null && FileApplicationForm.PostedFile != null && !string.IsNullOrEmpty(FileApplicationForm.PostedFile.FileName))
                {
                    objHospitalEmpanelmentDataBO.SIGNED_SEALED_APP_FORM = strArr[0].ToString();
                    lblApplicationForm.Text = strArr[0].ToString();
                }
                else
                {
                    objHospitalEmpanelmentDataBO.SIGNED_SEALED_APP_FORM = lblApplicationForm.Text;
                }

                if (FilePackageList != null && FilePackageList.PostedFile != null && !string.IsNullOrEmpty(FilePackageList.PostedFile.FileName))
                {
                    objHospitalEmpanelmentDataBO.SIGNED_SELALED_PACK_RATE_LIST = strArr[1].ToString();
                    lblPackageList.Text = strArr[1].ToString();
                }
                else
                {
                    objHospitalEmpanelmentDataBO.SIGNED_SELALED_PACK_RATE_LIST = lblPackageList.Text;
                }

                if (FileNABH_GOI_STANDARD != null && FileNABH_GOI_STANDARD.PostedFile != null && !string.IsNullOrEmpty(FileNABH_GOI_STANDARD.PostedFile.FileName))
                {
                    objHospitalEmpanelmentDataBO.NABH_GOI_STANDARD_FILE = strArr[2].ToString();
                    lblNABH_GOI_STANDARD.Text = strArr[2].ToString();
                }
                else
                {
                    objHospitalEmpanelmentDataBO.NABH_GOI_STANDARD_FILE = lblNABH_GOI_STANDARD.Text;
                }

                if (FileUpload1 != null && FileUpload1.PostedFile != null && !string.IsNullOrEmpty(FileUpload1.PostedFile.FileName))
                {
                    objHospitalEmpanelmentDataBO.DOCUEMNT1 = strArr[3].ToString();
                    lblFileUpload1.Text = strArr[3].ToString();
                }
                else
                {
                    objHospitalEmpanelmentDataBO.DOCUEMNT1 = lblFileUpload1.Text;
                }

                if (FileUpload2 != null && FileUpload2.PostedFile != null && !string.IsNullOrEmpty(FileUpload2.PostedFile.FileName))
                {
                    objHospitalEmpanelmentDataBO.DOCUEMNT2 = strArr[4].ToString();
                    lblFileUpload2.Text = strArr[4].ToString();
                }
                else
                {
                    objHospitalEmpanelmentDataBO.DOCUEMNT2 = lblFileUpload2.Text;
                }

                if (FileUpload3 != null && FileUpload3.PostedFile != null && !string.IsNullOrEmpty(FileUpload3.PostedFile.FileName))
                {
                    objHospitalEmpanelmentDataBO.DOCUEMNT3 = strArr[5].ToString();
                    lblFileUpload3.Text = strArr[5].ToString();
                }
                else
                {
                    objHospitalEmpanelmentDataBO.DOCUEMNT3 = lblFileUpload3.Text;
                }

                if (FileUpload4 != null && FileUpload4.PostedFile != null && !string.IsNullOrEmpty(FileUpload4.PostedFile.FileName))
                {
                    objHospitalEmpanelmentDataBO.DOCUEMNT4 = strArr[6].ToString();
                    lblFileUpload4.Text = strArr[6].ToString();
                }
                else
                {
                    objHospitalEmpanelmentDataBO.DOCUEMNT4 = lblFileUpload4.Text;
                }

                if (FileUpload5 != null && FileUpload5.PostedFile != null && !string.IsNullOrEmpty(FileUpload5.PostedFile.FileName))
                {
                    objHospitalEmpanelmentDataBO.DOCUEMNT5 = strArr[7].ToString();
                    lblFileUpload5.Text = strArr[7].ToString();
                }
                else
                {
                    objHospitalEmpanelmentDataBO.DOCUEMNT5 = lblFileUpload5.Text;
                }

                remarks = "";
                if (remarks.Length > 500)
                {
                    remarks = remarks.Substring(0, 496);
                    remarks = remarks + "...";
                }
                remarks = "";

                remarks = TxtApplicationFormRemarks.Text.Trim();
                if (remarks.Length > 500)
                {
                    remarks = remarks.Substring(0, 496);
                    remarks = remarks + "...";
                }
                objHospitalEmpanelmentDataBO.SIGNED_SEALED_APP_FORM_REMARKS = remarks;
                remarks = "";
                remarks = TxtPackageListRemarks.Text.Trim();
                if (remarks.Length > 500)
                {
                    remarks = remarks.Substring(0, 496);
                    remarks = remarks + "...";
                }
                objHospitalEmpanelmentDataBO.SIGNED_SELALED_PACK_RATE_LIST_REMARKS = remarks;

                remarks = "";
                remarks = txtNABH_GOI_STANDARD.Text.ToString().Trim();
                if (remarks.Length > 500)
                {
                    remarks = remarks.Substring(0, 496);
                    remarks = remarks + "...";
                }
                objHospitalEmpanelmentDataBO.NABH_GOI_STANDARD_REMARKS = remarks;


                remarks = "";
                remarks = txtFileUpload1.Text.ToString().Trim();
                if (remarks.Length > 500)
                {
                    remarks = remarks.Substring(0, 496);
                    remarks = remarks + "...";
                }
                objHospitalEmpanelmentDataBO.DOCUEMNT1_REMARKS = remarks;

                remarks = "";
                remarks = txtFileUpload2.Text.ToString().Trim();
                if (remarks.Length > 500)
                {
                    remarks = remarks.Substring(0, 496);
                    remarks = remarks + "...";
                }
                objHospitalEmpanelmentDataBO.DOCUEMNT2_REMARKS = remarks;

                remarks = "";
                remarks = txtFileUpload3.Text.ToString().Trim();
                if (remarks.Length > 500)
                {
                    remarks = remarks.Substring(0, 496);
                    remarks = remarks + "...";
                }
                objHospitalEmpanelmentDataBO.DOCUEMNT3_REMARKS = remarks;

                remarks = "";
                remarks = txtFileUpload4.Text.ToString().Trim();
                if (remarks.Length > 500)
                {
                    remarks = remarks.Substring(0, 496);
                    remarks = remarks + "...";
                }
                objHospitalEmpanelmentDataBO.DOCUEMNT4_REMARKS = remarks;

                remarks = "";
                remarks = txtFileUpload5.Text.ToString().Trim();
                if (remarks.Length > 500)
                {
                    remarks = remarks.Substring(0, 496);
                    remarks = remarks + "...";
                }
                objHospitalEmpanelmentDataBO.DOCUEMNT5_REMARKS = remarks;


                objHospitalEmpanelmentDataBO.CREATED_BY = "";
                if (trStatus.Visible == true)
                {
                    if (Ddlproviderstatus.SelectedItem != null && !string.IsNullOrEmpty(Ddlproviderstatus.SelectedItem.Text))
                    {
                        if (trremarks.Visible == true && string.IsNullOrEmpty(TxtStage7ProviderRemarks.Text))
                        {
                            //divmessage.Attributes.Add("class", "alert alert-danger fade_alert in");
                            ShowMessage_DOM("", "", "Please Enter Provider Remarks.", "");
                           // lblMsgEmpanellment.Text = "Please Enter Provider Remarks.";
                        }
                        objHospitalEmpanelmentDataBO.PROVIDER_STATUS = Ddlproviderstatus.SelectedItem.Text;
                        objHospitalEmpanelmentDataBO.PROVIDER_REMARKS = TxtStage7ProviderRemarks.Text;
                        objHospitalEmpanelmentDataBO.CURRENT_STATUS = strCurrentStatus; //here
                        if (CBDeclaration.Checked)
                        {
                            string empanelmentcachkey = "EmpanelData_" + ReffNo + "_" + strHid;
                            string approverstatus = string.Empty;
                            string verifierstatus = string.Empty;
                            string validatorstatus = string.Empty;
                            if (HttpRuntime.Cache[empanelmentcachkey] != null)
                            {
                                dynamic cachedData = HttpRuntime.Cache[empanelmentcachkey];

                                if (cachedData != null)
                                {
                                    var columnValues = cachedData.GetType().GetProperty("columnValues").GetValue(cachedData, null);

                                    List<Dictionary<string, string>> columnValuesList = columnValues as List<Dictionary<string, string>>;

                                    if (columnValuesList != null)
                                    {
                                        foreach (var rowValues in columnValuesList)
                                        {
                                            approverstatus = rowValues["APPROVE_STATUS"];
                                            verifierstatus = rowValues["VERIFIER_STATUS"];
                                            validatorstatus = rowValues["VALIDATOR_STATUS"];
                                        }
                                    }
                                }
                            }
                            if (strCurrentStatus.Equals("NEED MORE INFO") || strCurrentStatus.Equals("DENIED") || (strCurrentStatus.Equals("APPROVED") && approverstatus.Equals("APPROVED") && verifierstatus.Equals("VERIFIED")) || (validatorstatus.Equals("VALIDATED") || string.IsNullOrEmpty(validatorstatus)))
                            {
                                if (!strCurrentStatus.Equals("DRAFT"))
                                {
                                    DataTable dtTableMed = new DataTable();
                                    DataTable dtTableFunct = new DataTable();
                                    DataTable dtTableSpec = new DataTable();
                                    DataTable dtCategories = new DataTable();
                                    DataTable dtCritical = new DataTable();
                                    DataTable dtEquipment = new DataTable();
                                    DataTable dtTablePast = new DataTable();
                                    DataTable dtSpecialists = new DataTable();
                                    DataTable dtOtStaff = new DataTable();
                                    NewHistoryDetails newHistoryDetails = new NewHistoryDetails();
                                    newHistoryDetails.objHospitalEmpanelmentDataBO = objHospitalEmpanelmentDataBO;
                                    objAttachementDetails.InsertEmpanalmentRequest(objHospitalEmpanelmentDataBO);
                                    //divmessage.Attributes.Add("class", "alert alert-danger fade_alert in");
                                    ShowMessage_DOM("", "", "Hospital Empanelment Request has Been " + Ddlproviderstatus.SelectedItem.Text + " For Ref No " + Convert.ToString(ViewState["REFNO"]), "");
                                    // lblMsgEmpanellment.Text = ;
                                    ShowMessage_DOM("", "", "Hospital Empanelment Request is Submitted.Ref No is " + Convert.ToString(ViewState["REFNO"]), "");
                                    //lblMsgEmpanellment.Text = "Hospital Empanelment Request is Submitted.Ref No is " + Convert.ToString(ViewState["REFNO"]);
                                    //Session["msg"] = lblMsgEmpanellment.Text.ToString();
                                    string url = "~/HospEmpanel/HospitalEmpanellmentRequest.aspx";
                                    Response.Write("<script type='text/javascript'>window.top.location='" + ResolveUrl(url) + "';</script>");
                                    Response.End();
                                }
                                else
                                {
                                    objAttachementDetails.InsertEmpanalmentRequest(objHospitalEmpanelmentDataBO);
                                    //divmessage.Attributes.Add("class", "alert alert-danger fade_alert in");
                                    ShowMessage_DOM("", "", "Hospital Empanelment Request has Been " + Ddlproviderstatus.SelectedItem.Text + " For Ref No " + Convert.ToString(ViewState["REFNO"]), "");
                                    //lblMsgEmpanellment.Text = "Hospital Empanelment Request has Been " + Ddlproviderstatus.SelectedItem.Text + " For Ref No " + Convert.ToString(ViewState["REFNO"]);
                                    //Session["msg"] = lblMsgEmpanellment.Text.ToString();
                                    //string to = "";
                                    //try
                                    //{
                                    //    SendEmailToUsers(ReffNo);
                                    //}
                                    //catch (Exception ex)
                                    //{
                                    //    lblMsgEmpanellment.Text = "There seems to be an exception. Please Inform the IT Team.";
                                    //    appErr.Err_Log_Write("Stage7-SendEmailToUsers Error -> " + ex.ToString());
                                    //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('There seems to be Network Exception.Mail Sending is Fail,Please Try Again.')", true);
                                    //}
                                    string url = "~/HospEmpanel/HospitalEmpanellmentRequest.aspx";
                                    Response.Write("<script type='text/javascript'>window.top.location='" + ResolveUrl(url) + "';</script>");
                                    Response.End();
                                }
                            }
                        }
                        else
                        {
                            //divmessage.Attributes.Add("class", "alert alert-danger fade_alert in");
                            ShowMessage_DOM("", "", "Please Select The Terms And Conditions ...", ""); 
                            //lblMsgEmpanellment.Text = "Please Select The Terms And Conditions ...";
                        }
                    }
                    else
                    {
                        //divmessage.Attributes.Add("class", "alert alert-danger fade_alert in");
                        ShowMessage_DOM("", "", "Please Select Provider Status.", ""); 
                        //lblMsgEmpanellment.Text = "Please Select Provider Status.";
                    }
                }
                else
                {
                    objHospitalEmpanelmentDataBO.PROVIDER_STATUS = "SUBMITTED";
                    if (CBDeclaration.Checked)
                    {
                        objHospitalEmpanelmentDataBO.PROVIDER_SUBMIT_TIME = Convert.ToString(objHelperDateUI.IndiaToUS(DateTime.Now.ToString()));
                        objAttachementDetails.InsertEmpanalmentRequest(objHospitalEmpanelmentDataBO);
                        //divmessage.Attributes.Add("class", "alert alert-danger fade_alert in");
                        ShowMessage_DOM("", "", "Hospital Empanelment Request has Been Submitted. Kindly note down the Ref No " + Convert.ToString(ViewState["REFNO"]) + " for your reference.", ""); 
                        //lblMsgEmpanellment.Text = "Hospital Empanelment Request has Been Submitted. Kindly note down the Ref No " + Convert.ToString(ViewState["REFNO"]) + " for your reference.";
                        //Session["msg"] = lblMsgEmpanellment.Text.ToString();
                        //try
                        //{
                        //    SendEmailToUsers(Convert.ToString(ViewState["REFNO"]));
                        //}
                        //catch (Exception ex)
                        //{
                        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('There seems to be Network Exception.Mail Sending is Fail,Please Try Again.')", true);
                        //}
                        ClearDetails();
                        string url = "~/HospEmpanel/HospitalEmpanellmentRequest.aspx";
                        Response.Write("<script type='text/javascript'>window.top.location='" + ResolveUrl(url) + "';</script>");
                        Response.End();
                    }
                    else
                    {
                        //divmessage.Attributes.Add("class", "alert alert-danger fade_alert in");
                        ShowMessage_DOM("", "", "Please Select The Terms And Conditions ...", ""); 
                        //lblMsgEmpanellment.Text = "Please Select The Terms And Conditions ...";
                    }
                }
                ClearDetails();
            }
        }
        catch (HttpException ex)
        {
            //lblMsgEmpanellment.Text = "There seems to be an Httpexception. Please Inform the IT Team.";
            ShowMessage_DOM("", "", "", "There seems to be an Httpexception. Please Inform the IT Team.");
            appErr.Err_Log_Write("Stage7-BtnSaveEdit_Click Error -> " + ex.ToString());
            //divmessage.Attributes.Add("class", "alert alert-danger fade_alert in"); 
            //lblMsgEmpanellment.Text = "There seems to be an HttpException. Please inform the IT Team." + ex.ToString();
        }
        catch (Exception ex)
        {
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
            //lblMsgEmpanellment.Text = "There seems to be an exception. Please Inform the IT Team.";
            appErr.Err_Log_Write("Stage7-BtnSaveEdit_Click Error -> " + ex.ToString());
            //divmessage.Attributes.Add("class", "alert alert-danger fade_alert in");
            
            //lblMsgEmpanellment.Text = "There seems to be an exception. Please Inform the IT Team." + ex.ToString();
        }
        finally
        {

        }
    }

    protected void btnBack_Click(object sender, EventArgs e)
    {
       // ClientScript.RegisterStartupScript(GetType(), "Load", "<script type='text/javascript'>window.parent.location.href ='" + (QueryStringModule.Encrypt("Stage1.aspx?refno=" + ViewState["REFNO"].ToString()) + "&page=7") + "'; </script>");
        ClientScript.RegisterStartupScript(GetType(), "Load", "<script type='text/javascript'>window.parent.location.href ='" + (QueryStringModule.Encrypt("Stage1.aspx?refno=" + ViewState["REFNO"].ToString() + "&HID=" + ViewState["HID"].ToString()) + "&page=7") + "'; </script>");
    }

    protected void Btn_UpdateVerificationStatus_Click(object sender, EventArgs e)
    {
        try
        {
            string refno = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"].ToString());
            if (string.IsNullOrEmpty(refno))
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Invalid Reference Number!');", true);
                return;
            }
            userRole = Session["userRole"].ToString();
            bool isVerified = chkSubmitToSVC.Checked;
            string Status = DdlVerifierStatus.SelectedItem.Text;
            string Remarks = TxtStage7Remarks.Text;
            UpdateVerificationStatus updateVerificationStatus = new UpdateVerificationStatus
            {
                Refno = refno,
                isVerified = isVerified.ToString(),
                Status = Status,
                Remarks = Remarks,
                userRole = userRole
            };


            string isSuccess = objAttachementDetails.UpdateVerificationStatus(updateVerificationStatus);
            isSuccess = isSuccess.Replace("\"", "");
            if (isSuccess == "success" && userRole == "SVC")
            {
                if (Status.ToUpper() == "APPROVE")
                {
                    try
                    {
                        SendEmpanelApprovalEmailToHospital(Convert.ToString(ViewState["REFNO"]));
                    }
                    catch (Exception ex)
                    {
                        //divmessage.Attributes.Add("class", "alert alert-danger");
                       // lblMsgEmpanellment.Text = "There seems to be an Exception. Please inform the IT Team.";
                        ShowMessage_DOM("", "", "", "There seems to be an Exception.Please inform the IT Team.");
                        appErr.Err_Log_Write("Stage7-SendEmpanelApprovalEmailToHospital Error -> " + ex.ToString());
                    }
                }
                ClientScript.RegisterStartupScript(GetType(), "Load", "<script type='text/javascript'> alert('Approval successful'); window.parent.location.href ='" + (QueryStringModule.Encrypt("HEM_ApproverPanel_Dashboard.aspx")) + "'; </script>");
            }
            if (isSuccess == "success" && userRole == "DVC")
            {
                ClientScript.RegisterStartupScript(GetType(), "Load", "<script type='text/javascript'> alert('Validation successful'); window.parent.location.href ='" + (QueryStringModule.Encrypt("HEM_ValidationPanel_Dashboard.aspx")) + "'; </script>");
            }
            if (isSuccess == "success" && userRole == "SHA HCP Verifier")
            {
                ClientScript.RegisterStartupScript(GetType(), "Load", "<script type='text/javascript'> alert('Verfication successful'); window.parent.location.href ='" + (QueryStringModule.Encrypt("HEM_Verfication_Dashboard.aspx")) + "'; </script>");
            }
            if (isSuccess.Equals("success", StringComparison.OrdinalIgnoreCase))
            {
                //ClientScript.RegisterStartupScript(GetType(), "Load", "<script type='text/javascript'> alert('Verification Successful!'); window.parent.location.href ='" + (QueryStringModule.Encrypt("HEM_Registration_Dashboard.aspx")) + "'; </script>");
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Failed to update verification status!');", true);
            }
        }
        catch (Exception ex)
        {
            //lblMsgEmpanellment.Text = "There seems to be an exception. Please Inform the IT Team.";
            ShowMessage_DOM("", "", "", "There seems to be network exception. Please inform the IT team.");
            appErr.Err_Log_Write("Stage7-Btn_UpdateVerificationStatus_Click Error -> " + ex.ToString());
            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Error: {ex.Message}');", true);
        }
    }

    public void GetProviderStatusDetails(string userrole, string lookup_type_id)
    {
        try
        {
            string refNo = ViewState["REFNO"].ToString();
            int hid = Convert.ToInt32(ViewState["HID"]);
            DataTable dt_provider_status = objAttachementDetails.GetProviderStatus(userrole, lookup_type_id);
            if (dt_provider_status.Rows.Count > 0)
            {
                if (userrole == "Hospital Empanelment Officer")
                {
                    if (!IsPostBack)
                    {
                        if (ViewState["StatusInitialized"] == null && hid > 1)
                        {
                            GetEmpanelmentDataHistory(refNo, (hid - 1).ToString());

                            if (!string.IsNullOrEmpty(Oldstatus))
                            {
                                HdnCurrentStatus.Value = Oldstatus.ToUpper();
                            }
                            else
                            {
                                HdnCurrentStatus.Value = string.Empty;
                            }
                            ViewState["StatusInitialized"] = true;
                        }
                    }

                    string current_status = string.Empty;

                    if (HdnCurrentStatus.Value != null)
                    {
                        current_status = HdnCurrentStatus.Value;
                        if (current_status == "APPROVED")
                        {
                            foreach (DataRow row in dt_provider_status.Select("VALUE_ID = '8'"))
                            {
                                row.Delete();
                            }
                            dt_provider_status.AcceptChanges();
                        }
                        if (current_status == "DRAFT")
                        {
                            trStatus.Visible = false;
                            trremarks.Visible = false;
                        }
                        else if (current_status == "NEED MORE INFO")
                        {
                            foreach (DataRow row in dt_provider_status.Select("VALUE_ID = '7'"))
                            {
                                row.Delete();
                            }
                            dt_provider_status.AcceptChanges();
                        }
                        else if (current_status == "")
                        {
                            foreach (DataRow row in dt_provider_status.Select("VALUE_ID = '7'"))
                            {
                                row.Delete();
                            }
                            dt_provider_status.AcceptChanges();
                        }
                    }
                    Ddlproviderstatus.DataSource = dt_provider_status;
                    Ddlproviderstatus.DataTextField = "VALUE_DESC";
                    Ddlproviderstatus.DataValueField = "VALUE_ID";
                    Ddlproviderstatus.Visible = true;
                    Ddlproviderstatus.Enabled = false;
                    Ddlproviderstatus.DataBind();
                }

                if (userrole == "DVC")
                {
                    DdlVerifierStatus.DataSource = dt_provider_status;
                    DdlVerifierStatus.DataTextField = "VALUE_DESC";
                    DdlVerifierStatus.DataValueField = "VALUE_ID";
                    DdlVerifierStatus.Visible = true;
                    DdlVerifierStatus.DataBind();
                }
                if (userrole == "SVC")
                {
                    DdlVerifierStatus.DataSource = dt_provider_status;
                    DdlVerifierStatus.DataTextField = "VALUE_DESC";
                    DdlVerifierStatus.DataValueField = "VALUE_ID";
                    DdlVerifierStatus.Visible = true;
                    DdlVerifierStatus.DataBind();
                }
                if (userrole == "SHA HCP Verifier")
                {
                    DdlVerifierStatus.DataSource = dt_provider_status;
                    DdlVerifierStatus.DataTextField = "VALUE_DESC";
                    DdlVerifierStatus.DataValueField = "VALUE_ID";
                    DdlVerifierStatus.Visible = true;
                    DdlVerifierStatus.DataBind();
                }
            }
        }
        catch (Exception Ex)
        {
            //lblMsgEmpanellment.Text = "There seems to be an exception. Please Inform the IT Team.";
            ShowMessage_DOM("", "", "", "There seems to be network exception. Please inform the IT team.");
            appErr.Err_Log_Write("Stage7-GetProviderStatusDetails Error -> " + Ex.ToString());
        }
    }

    protected void LbDocumentDownload_Click(object sender, EventArgs e)
    {
        try
        {
            LinkButton btn = (LinkButton)sender;
            string filename = btn.Text.ToString();
            LinkDownload_Click(filename);
        }
        catch (HttpException ex)
        {
            //lblMsgEmpanellment.Text = "There seems to be an exception. Please Inform the IT Team.";
            ShowMessage_DOM("", "", "", "There seems to be network exception. Please inform the IT team.");
            appErr.Err_Log_Write("Stage7-LbDocumentDownload_Click Error -> " + ex.ToString());
            //divmessage.Attributes.Add("class", "alert alert-danger fade_alert in");// lblMsgEmpanellment.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
            //lblMsgEmpanellment.Text = "There seems to be an exception. Please Inform the IT Team.";
            appErr.Err_Log_Write("Stage7-LbDocumentDownload_Click Error -> " + ex.ToString());
            //divmessage.Attributes.Add("class", "alert alert-danger fade_alert in"); //lblMsgEmpanellment.Text = "There seems to be an Exception." + ex.ToString();
        }
    }

    protected void Uploadbtnview(object sender, EventArgs e)

    {
        string name = Request.Browser.Type;
        foreach (string file in Directory.GetFiles(Temppath))
        {
            FileInfo filename = new FileInfo(file);
            filename.Delete();
        }
        try
        {
            Session["UploadedAL"] = FileApplicationForm;
            string fileName = Path.GetFileName(FileApplicationForm.PostedFile.FileName);
            hdnview.Value = fileName;
            FileApplicationForm.SaveAs(Temppath + @"\" + fileName);
            string savedpath = Path.Combine(Temppath, fileName);
            ScriptManager.RegisterStartupScript(this, this.GetType(), "viewDivActDetails", "$('#DivActDetails').show();", true);
        }
        catch (Exception ex)
        {
            //lblMsgEmpanellment.Text = "There seems to be an exception. Please Inform the IT Team.";
            ShowMessage_DOM("", "", "", "There seems to be an exception. Please Inform the IT Team.");
            appErr.Err_Log_Write("Stage7-Uploadbtnview Error -> " + ex.ToString());
        }
        finally
        {
            //up_payeraction.Update();
            //up_payer_res_letter.Update();
        }
    }
    protected void UploadFile(object sender, EventArgs e)
    {
        string name = Request.Browser.Type;
        //int pixSize = 85;
        //if (name.ToUpper().Contains("FIREFOX"))
        //    pixSize = 78;
        //Delete Files from Folder.
        //foreach (string file in Directory.GetFiles(Temppath))
        //{
        //    FileInfo filename = new FileInfo(file);
        //    filename.Delete();
        //}
        //try
        //{
        //    Uploadbtnview(sender, e);
        //    string fileName = Session["UploadedAL"].ToString();// Path.GetFileName(FileApplicationForm.PostedFile.FileName);
        //    hdnview.Value = fileName;
        //    // FileApplicationForm.SaveAs(Temppath + fileName);
        //    //string savedpath = Path.Combine(Temppath, fileName);
        //    //  FileApplicationForm.Width = Unit.Pixel(pixSize);
        //    lbview.Text = fileName;
        //    lbview.ToolTip = fileName;
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "viewDivActDetails", "$('#DivActDetails').show();", true);
        //}
        //catch (Exception ex)
        //{
        //    //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
        //    //Helper.WriteCustomErrorLog("", ex.ToString(), "UploadFile", "ONLINE");
        //}
        //finally
        //{
        //    up_payer_res_letter.Update();
        //    //up_payeraction.Update();

        //}
    }

    protected void lbview_click(object sender, EventArgs e)
    {

        //try
        //{

        //    if (!string.IsNullOrEmpty(hdnview.Value))
        //    {
        //        string filename = hdnview.Value;
        //        // FileApplicationForm.SaveAs(Temppath + filename);
        //        string savedpath = Path.Combine(Temppath, filename);
        //        if (File.Exists(savedpath))
        //        {

        //            string url = "../DownLoad/ShowFiles.aspx/?path=" + HttpUtility.UrlEncode(savedpath) + " &type=UL";
        //            Session["PreauthFilePath"] = savedpath;
        //            string newurl = "window.open('" + url + "', 'Form','menubar=1,scrollbars=1,resizable=1,height=800,width=900');";
        //            ScriptManager.RegisterStartupScript(this, this.GetType(), "viewDivActDetails", "$('#DivActDetails').show();", true);
        //            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", newurl, true);
        //        }

        //    }
        //    else if (lbview.ToolTip != null)
        //    {
        //        //Downloadview();
        //    }
        //    else
        //    {
        //        ScriptManager.RegisterStartupScript(this, this.GetType(), "Call JS", "javascript:alert('Please upload the File');", true);
        //        ScriptManager.RegisterStartupScript(this, this.GetType(), "viewDivActDetails", "$('#DivActDetails').show();", true);
        //    }
        //}
        //catch (Exception ex)
        //{
        //    //ErrorLogger.LogMessage(ex, Application["errorLogPath"].ToString());
        //    //Helper.WriteCustomErrorLog("", ex.ToString(), "lbview_click", "ONLINE");
        //}
    }

    //bhavya  Btn_Rerequest_Click
    protected void Btn_Rerequest_Click(object sender, EventArgs e)
    {
        try
        {
            if (HdnCurrentStatus.Value == "NEED MORE INFO" || HdnCurrentStatus.Value == "APPROVED" || HdnCurrentStatus.Value == "")
            {
                btn_rerequest.Visible = false;
                trStatus.Visible = true;
                trremarks.Visible = true;
                Ddlproviderstatus.Enabled = true;
                TxtStage7ProviderRemarks.Enabled = true;
                BtnSaveEdit.Text = "Submit";
                BtnSaveEdit.Visible = true;
                trsubmit.Visible = true;
                string strRefNo = Convert.ToString(ViewState["REFNO"]);
                string strHid = Convert.ToString(ViewState["HID"]);

                CreateHospitalEmpanelmentHistory createHospitalEmpanelmentHistory = new CreateHospitalEmpanelmentHistory
                {
                    Refno = strRefNo,
                    hid = strHid,
                };
                string isCreated = objAttachementDetails.CreateHospitalEmpanelment(createHospitalEmpanelmentHistory);

                if (isCreated == "success")
                {
                    // ClientScript.RegisterStartupScript(GetType(), "Load", "<script type='text/javascript'>window.parent.location.href ='" + (QueryStringModule.Encrypt("Stage1.aspx?refno=" + ViewState["REFNO"].ToString()) + "&page=1") + "'; </script>");
                    ClientScript.RegisterStartupScript(GetType(), "Load", "<script type='text/javascript'>window.parent.location.href ='" + (QueryStringModule.Encrypt("Stage1.aspx?refno=" + ViewState["REFNO"].ToString() + "&HID=" + ViewState["HID"].ToString()) + "&page=1") + "'; </script>");
                }
                else
                {
                    //lblMsgEmpanellment.Text = "Error while submitting re-request. Please try again.";
                    ShowMessage_DOM("", "", "", "Error while submitting re-request. Please try again.");
                    //divmessage.Attributes.Add("class", "alert alert-danger fade_alert in");
                }
            }
            else
            {
                btn_rerequest.Visible = true;
                trStatus.Visible = false;
                trremarks.Visible = false;
                Ddlproviderstatus.Enabled = false;
                TxtStage7ProviderRemarks.Enabled = false;
                BtnSaveEdit.Visible = false;
                trsubmit.Visible = false;
            }

        }
        catch (HttpException ex)
        {
            ShowMessage_DOM("", "", "", "There seems to be network exception. Please inform the IT team.");
            //lblMsgEmpanellment.Text = "There seems to be an Httpexception. Please Inform the IT Team.";
            appErr.Err_Log_Write("Stage7-DdlSpeciality_SelectedIndexChanged Error -> " + ex.ToString());
            //divmessage.Attributes.Add("class", "alert alert-danger fade_alert in"); //lblMsgEmpanellment.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
           // lblMsgEmpanellment.Text = "There seems to be an exception. Please Inform the IT Team.";
            appErr.Err_Log_Write("Stage7-DdlSpeciality_SelectedIndexChanged Error -> " + ex.ToString());
            //divmessage.Attributes.Add("class", "alert alert-danger fade_alert in"); //lblMsgEmpanellment.Text = "There seems to be an Exception." + ex.ToString();
        }
    }
    private void GetEmpanelmentHistoryStatus(string strRefId)
    {
        DataTable dt = new DataTable();
        try
        {
            dt = objAttachementDetails.GetEmpanelmentHistoryStatus(strRefId);
            if (dt.Rows.Count > 0)
            {
                GV_EmpanelmentStatus.DataSource = dt;
                GV_EmpanelmentStatus.DataBind();
                trhidstatus.Visible = true;
            }
        }
        catch (Exception ex)
        {
            //lblMsgEmpanellment.Text = "There seems to be an exception. Please Inform the IT Team.";
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
            appErr.Err_Log_Write("Stage7-DdlSpeciality_SelectedIndexChanged Error -> " + ex.ToString());
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
        }
    }

    private void ClearDetails()
    {

        if (Session["FileApplicationForm"] != null)
        {
            Session.Remove("FileApplicationForm");
            lblFileApplicationForm.Text = "";
        }
        if (Session["FileNABH_GOI_STANDARD"] != null)
        {
            Session.Remove("FileNABH_GOI_STANDARD");
            lblFileNABH_GOI_STANDARD.Text = "";
        }
        if (Session["FileUpload1"] != null)
        {
            Session.Remove("FileUpload1");
            lbl_FileUpload1.Text = "";
        }
        if (Session["FileUpload2"] != null)
        {
            Session.Remove("FileUpload2");
            lbl_FileUpload2.Text = "";
        }
        if (Session["FileUpload3"] != null)
        {
            Session.Remove("FileUpload3");
            lbl_FileUpload3.Text = "";
        }
        if (Session["FileUpload4"] != null)
        {
            Session.Remove("FileUpload4");
            lbl_FileUpload4.Text = "";
        }
        if (Session["FileUpload5"] != null)
        {
            Session.Remove("FileUpload5");
            lbl_FileUpload5.Text = "";
        }
    }
}
