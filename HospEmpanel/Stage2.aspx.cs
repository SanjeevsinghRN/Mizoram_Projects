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
using System.Collections.Generic;

public partial class HospEmpanel_Stage2 : BasePage
{
    #region PRIVATE FIELDS
    Err_Log appErr = new Err_Log();
    int cachexp = 5;
    string Temppath = ConfigurationManager.AppSettings["TempFolder"];
    HEM_Model objFinancialDetails = null;
    string provider_ownership = string.Empty;
    #endregion


    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["refno"] != null)
                {
                    objFinancialDetails = new HEM_Model();
                    string strRefno = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"].ToString());
                    string strHid = string.Empty;
                    if (objFinancialDetails.CheckBlackList(strRefno) != true)
                    {
                        ViewState["REFNO"] = strRefno;
                        if (Request.QueryString["HID"] != null)
                        {
                            strHid = QueryStringModule.DecryptParam("HID", Request.QueryString["HID"].ToString());
                        }
                        else
                        {
                            strHid = objFinancialDetails.GetHidwithdraft(strRefno);
                            strHid = strHid.Trim('"');
                        }
                        ViewState["HID"] = Convert.ToString(strHid);
                        DdlPanType.Items.AddRange(objFinancialDetails.PanCardType());
                        DdlAccType1.Items.AddRange(objFinancialDetails.GetAccType());
                        DdlAccType1.Items.FindByText("Current").Selected = true;
                        DdlAccType1.Items.RemoveAt(0);
                        FillPanTaxDetailInfo(strRefno, strHid);
                        if (Session["userRole"] != null)
                        {
                            string userRole = Session["userRole"].ToString();
                            hfUserRole.Value = userRole;

                            if (hfUserRole.Value == "SHA HCP Verifier")
                            {
                                TxtTDS.Enabled = true;
                                TxtTDS_Update.Visible = true;
                                if (provider_ownership.ToString().ToUpper() == "PRIVATE")
                                {
                                    div_tax_exemption.Visible = true;
                                    div_tds.Visible = true;
                                    TxtTDS_Update.Visible = true;
                                }
                                else
                                {
                                    div_tax_exemption.Visible = false;
                                    div_tds.Visible = false;
                                    TxtTDS_Update.Visible = false;
                                }
                            }
                            else
                            {
                                div_tds.Visible = false;
                                TxtTDS_Update.Visible = false;
                            }
                        }
                        else
                        {
                            TxtTDS.Enabled = false;
                            TxtTDS_Update.Visible = false;
                        }
                    }
                    else
                    {
                        //divmessage.Attributes.Add("class", "alert alert-danger");
                        //lblmsgbank.Text = "Invalid Ref Id.";
                        ShowMessage("", "", "Invalid Ref Id.", "");
                    }
                }
                else
                {
                    Response.Redirect(QueryStringModule.Encrypt("Stage1.aspx?payercode=T_18193&payerschemecode=116935"));
                }
            }
            try
            {
                if (Session["FileScanned"] == null && FileScanned.HasFile)
                {
                    Session["FileScanned"] = FileScanned;
                    lbl_FileScanned.Text = FileScanned.FileName;
                    FileScanned.SaveAs(Temppath + @"\" + FileScanned.FileName);
                    FileScanned.Style.Add("width", "95px");
                }
                else if (Session["FileScanned"] != null && (!FileScanned.HasFile))
                {
                    FileScanned = (FileUpload)Session["FileScanned"];
                    lbl_FileScanned.Text = FileScanned.FileName;
                    FileScanned.Style.Add("width", "95px");
                }
                else if (FileScanned.HasFile)
                {
                    Session["FileScanned"] = FileScanned;
                    lbl_FileScanned.Text = FileScanned.FileName;
                    FileScanned.Style.Add("width", "95px");
                }
                if (Session["FileTaxExemption"] == null && FileTaxEmemption.HasFile)
                {
                    Session["FileTaxExemption"] = FileTaxEmemption;
                    lbl_TaxExemption.Text = FileTaxEmemption.FileName;
                    string savePath = Temppath + @"\" + FileTaxEmemption.FileName;
                    FileTaxEmemption.SaveAs(savePath);
                    FileTaxEmemption.Style.Add("width", "95px");
                }
                else if (Session["FileTaxExemption"] != null && (!FileTaxEmemption.HasFile))
                {
                    FileTaxEmemption = (FileUpload)Session["FileTaxExemption"];
                    lbl_TaxExemption.Text = FileTaxEmemption.FileName;
                    FileTaxEmemption.Style.Add("width", "95px");
                }
                else if (FileTaxEmemption.HasFile)
                {
                    Session["FileTaxExemption"] = FileTaxEmemption;
                    lbl_TaxExemption.Text = FileTaxEmemption.FileName;
                    FileTaxEmemption.Style.Add("width", "95px");
                }
            }
            catch (Exception ex)
            {
               // LblSaveTax.Text = "An error occurred while loading the page.";
                ShowMessage("", "", "", "There seems to be network exception. Please inform the IT team.");
                appErr.Err_Log_Write("Stage2-Page_Load Error -> " + ex.ToString());
            }
        }
        catch (Exception ex)
        {
            //LblSaveTax.Text = "An error occurred while loading the page.";
            ShowMessage("", "", "", "There seems to be an exception. ." + ex.Message);
            appErr.Err_Log_Write("Stage2-Page_Load Error -> " + ex.ToString());
        }
    }
    private void FillPanTaxDetailInfo(string strRefId, string Hid)
    {
        objFinancialDetails = new HEM_Model();
        DataTable dt = new DataTable();
        try
        {
            dt = objFinancialDetails.GetEmpanelmentData(strRefId, Hid);
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                refno.InnerText = strRefId;

                if (dr["PROVIDER_TYPE"].ToString().ToUpper() == "HOSPITAL")
                {
                    ViewState["PROVIDER_TYPE"] = "H";
                }
                else if (dr["PROVIDER_TYPE"].ToString().ToUpper() == "DIAGNOSTIC CENTER")
                {
                    ViewState["PROVIDER_TYPE"] = "D";
                }
                else if (dr["PROVIDER_TYPE"].ToString().ToUpper() == "AUTISM TREATING CENTER")
                {
                    ViewState["PROVIDER_TYPE"] = "A";
                }

                if (dr["PAN_TYPE"].ToString().Length > 2)
                {
                    ViewState["PanNo"] = hidPanInfo.Value = Convert.ToString(strRefId);
                    DdlPanType.ClearSelection();
                    DdlPanType.Items.FindByText(dr["PAN_TYPE"].ToString()).Selected = true;
                }
                ViewState["PROVIDER_OWNERSHIP"] = dr["PROVIDER_OWNERSHIP"].ToString();
                provider_ownership = dr["PROVIDER_OWNERSHIP"].ToString();
                TxtPan.Text = dr["PAN_NO"].ToString();
                TxtTan.Text = dr["TAN_NO"].ToString();
                TxtServiceNo.Text = dr["SERVICE_TAX_REG_NO"].ToString();
                TxtNamePAN.Text = dr["NAME_ON_PAN_CARD"].ToString();
                LblFileScanned.Text = dr["SCANNED_FILE"].ToString();
                LinTaxEmemption.Text = dr["TAX_EXEMPT_CERT"].ToString();
                TxtBank.Text = dr["PROVIDER_BANK"].ToString();
                TxtBankBranch.Text = dr["PROVIDER_BANK_BRANCH"].ToString();
                TxtIFSC1.Text = dr["PROVIDER_IFSC_CODE"].ToString();
                if (dr["PROVIDER_ACCOUNT_TYPE"].ToString().Length > 2)
                {
                    DdlAccType1.ClearSelection();
                    DdlAccType1.Items.FindByText(dr["PROVIDER_ACCOUNT_TYPE"].ToString()).Selected = true;
                }
                TxtAccNo.Text = dr["PROVIDER_ACCOUNT_NO"].ToString();
                TxtBeneHospital.Text = dr["PROVIDER_BEN_NAME"].ToString();
                decimal tdsValue = 0;
                if (dr["TDS_PERCENT"] != DBNull.Value)
                {
                    decimal.TryParse(dr["TDS_PERCENT"].ToString(), out tdsValue);
                }
                TxtTDS.Text = tdsValue > 0 ? tdsValue.ToString("0.00") + "%" : "10.00%";
                string status = dr["PROVIDER_STATUS"].ToString().Trim();
                if (!string.IsNullOrEmpty(status) && (status != "DRAFT"))
                {
                    ControlHelper.DisableControls(Page.Controls);
                }
                ViewState["PAYER_CODE"] = dr["PAYER_CODE"].ToString();
            }
        }
        catch (Exception ex)
        {
            //LblSaveTax.Text = "An error occurred while loading the page.";
            ShowMessage("", "", "", "There seems to be network exception. Please inform the IT team.");
            appErr.Err_Log_Write("Stage2-FillPanTaxDetailInfo Error -> " + ex.ToString());
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            objFinancialDetails = null;
        }
    }

    private bool validatepantandetail()
    {
        try
        {
            //divmessage.Attributes.Remove("class");
            //LblSaveTax.Text = "";
            //lblmsgbank.Text = "";

            objFinancialDetails = new HEM_Model();
            string specialCharError = objFinancialDetails.SpecialCharacterErrorMsg();

            CultureInfo culture = new CultureInfo("ru-RU");
            if (ViewState["REFNO"] == null || ViewState["REFNO"].ToString().Length < 2)
            {
                //divmessage.Attributes.Add("class", "alert alert-danger");
                //LblSaveTax.Text = "Please Insert Hospital Empanelment Request First.";
                ShowMessage("", "", "Please Insert Hospital Empanelment Request First.", "");
                return false;
            }
            if (ViewState["PROVIDER_OWNERSHIP"].ToString().ToLower() != "government")
            {
                if (TxtPan.Text.Trim().Length < 9)
                {
                    //divmessage.Attributes.Add("class", "alert alert-danger");
                    //LblSaveTax.Text = "Please Enter Proper PAN No..";
                    ShowMessage("", "", "Please Enter Proper PAN No..", "");
                    return false;
                }

                if (TxtPan.Text.Trim().Length > 0)
                {
                    if (!objFinancialDetails.checkPanCard(TxtPan.Text.Trim()))
                    {
                        //divmessage.Attributes.Add("class", "alert alert-danger");
                        //LblSaveTax.Text = "Invalid PAN No.";
                        ShowMessage("", "", "Invalid PAN No.", "");
                        return false;
                    }

                    if (!objFinancialDetails.checkSpecialChar(TxtPan.Text.Trim()))
                    {
                        //divmessage.Attributes.Add("class", "alert alert-danger");
                        //LblSaveTax.Text = specialCharError + " in PAN No.";
                        ShowMessage("", "", specialCharError + " in PAN No.", "");
                        return false;
                    }
                }
                if (TxtTan.Text.Trim().Length > 0)
                {
                    if (!objFinancialDetails.checkSpecialChar(TxtTan.Text.Trim()))
                    {
                        //divmessage.Attributes.Add("class", "alert alert-danger");
                        //LblSaveTax.Text = specialCharError + " in TAN No.";
                        ShowMessage("", "", specialCharError + " in TAN No.", "");
                        return false;
                    }
                }
                if (TxtServiceNo.Text.Trim().Length > 0)
                {
                    if (!objFinancialDetails.checkSpecialChar(TxtServiceNo.Text.Trim()))
                    {
                        //divmessage.Attributes.Add("class", "alert alert-danger");
                        //LblSaveTax.Text = specialCharError + " in Service Tax Reg. No.";
                        ShowMessage("", "", specialCharError + " in Service Tax Reg. No.", "");
                        return false;
                    }
                }
                if (TxtNamePAN.Text.Trim().Length < 4)
                {
                    //divmessage.Attributes.Add("class", "alert alert-danger");
                    //LblSaveTax.Text = "Please Enter PAN No. Holder Name.";
                    ShowMessage("", "", "Please Enter PAN No. Holder Name.", "");
                    return false;
                }
                if (TxtNamePAN.Text.Trim().Length > 0)
                {
                    if (!objFinancialDetails.checkSpecialChar(TxtNamePAN.Text.Trim()))
                    {
                        //divmessage.Attributes.Add("class", "alert alert-danger");
                        //LblSaveTax.Text = specialCharError + " in PAN No. Holder Name.";
                        ShowMessage("", "", specialCharError + " in PAN No. Holder Name.", "");
                        return false;
                    }
                }
                if ((FileScanned.PostedFile != null && FileScanned.PostedFile.FileName.Length == 0) && LblFileScanned.Text == "")
                {
                    if (Session["FileScanned"] == null)
                    {
                        //divmessage.Attributes.Add("class", "alert alert-danger");
                        //LblSaveTax.Text = "Please Upload PanCard & Insert TAX & PAN Card Details.";
                        ShowMessage("", "", "Please Upload PanCard & Insert TAX & PAN Card Details.", "");
                        FileScanned.Focus();
                        return false;
                    }
                }
            }
            if (TxtBank.Text.Contains("Enter") || TxtBank.Text.Length < 3)
            {
                //divmessage.Attributes.Add("class", "alert alert-danger");
                //lblmsgbank.Text = "Please Enter Bank Name.";
                ShowMessage("", "", "Please Enter Bank Name.", "");
                TxtBank.Focus();
                return false;
            }
            if (TxtBank.Text.Trim().Length > 0)
            {
                if (!objFinancialDetails.checkSpecialChar(TxtBank.Text.Trim()))
                {
                    //divmessage.Attributes.Add("class", "alert alert-danger");
                    //LblSaveTax.Text = specialCharError + " in Bank Name.";
                    ShowMessage("", "", specialCharError + " in Bank Name.", "");
                    return false;
                }
            }

            if (TxtBankBranch.Text.Trim().Length < 3)
            {
                //divmessage.Attributes.Add("class", "alert alert-danger");
                //lblmsgbank.Text = "Please Enter Branch Name.";
                ShowMessage("", "", "Please Enter Branch Name.", "");
                return false;
            }
            if (TxtBankBranch.Text.Trim().Length > 0)
            {
                if (!objFinancialDetails.checkSpecialChar(TxtBankBranch.Text.Trim()))
                {
                    //divmessage.Attributes.Add("class", "alert alert-danger");
                    //LblSaveTax.Text = specialCharError + " in Bank Branch Name.";
                    ShowMessage("", "", specialCharError + " in Bank Branch Name.", "");
                    return false;
                }
            }

            if (TxtIFSC1.Text.Trim().Length < 3)
            {
                //lblmsgbank.Text = "Please Enter IFSC Code.";
                ShowMessage("", "", "Please Enter IFSC Code.", "");
                //divmessage.Attributes.Add("class", "alert alert-danger");
                return false;
            }
            if (TxtIFSC1.Text.Trim().Length > 0)
            {
                if (!objFinancialDetails.checkSpecialChar(TxtIFSC1.Text.Trim()))
                {
                    //divmessage.Attributes.Add("class", "alert alert-danger");
                    //LblSaveTax.Text = specialCharError + " in IFSC Code.";
                    ShowMessage("", "", specialCharError + " in IFSC Code.", "");
                    return false;
                }
            }

            if (DdlAccType1.SelectedItem.Text.Length < 3)
            {
                //lblmsgbank.Text = "Please Select Account Type.";
                ShowMessage("", "", "Please Select Account Type.", "");
                //divmessage.Attributes.Add("class", "alert alert-danger");
                return false;
            }
            if (TxtAccNo.Text.Trim().Length < 6)
            {
                //lblmsgbank.Text = "Please Enter Account Number.";
                ShowMessage("", "", "Please Enter Account Number.", "");
                //divmessage.Attributes.Add("class", "alert alert-danger");
                return false;
            }
            if (TxtAccNo.Text.Trim().Length > 0)
            {
                if (!objFinancialDetails.checkSpecialChar(TxtAccNo.Text.Trim()))
                {
                    //divmessage.Attributes.Add("class", "alert alert-danger");
                    //LblSaveTax.Text = "Account Number should not contain special characters.";
                    ShowMessage("", "", "Account Number should not contain special characters.", "");
                    return false;
                }
            }

            if (TxtBeneHospital.Text.Trim().Length < 3)
            {
                //lblmsgbank.Text = "Please Enter Beneficiary Name.";
                ShowMessage("", "", "Please Enter Beneficiary Name.", "");
                //divmessage.Attributes.Add("class", "alert alert-danger");
                return false;
            }
            if (TxtBeneHospital.Text.Trim().Length > 0)
            {
                if (!objFinancialDetails.checkSpecialChar(TxtBeneHospital.Text.Trim()))
                {
                    //divmessage.Attributes.Add("class", "alert alert-danger");
                   // LblSaveTax.Text = specialCharError + " in Beneficiary Name.";
                    ShowMessage("", "", specialCharError + " in Beneficiary Name.", "");
                    return false;
                }
            }
            MasterTypeBAL objMasterTypeBAL = new MasterTypeBAL();
            UnZipFile objUnZipFile = new UnZipFile();
            int upload_filelength = Convert.ToInt32(ConfigurationManager.AppSettings["upload_filelength"]);
            int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);
            int Uploadinmb = ((UploadFileMaxSize / 1024) / 1024);
            string mastertypeEntitycode = Convert.ToString(ViewState["PAYER_CODE"]);
            string mastertypecode = "EPANF";
            DataTable dt = objMasterTypeBAL.GetMasterTypeData(mastertypecode, mastertypeEntitycode);
            if (dt.Rows.Count > 0)
            {
                UploadFileMaxSize = Convert.ToInt32(dt.Rows[0]["MASTER_DATA"].ToString());
                Uploadinmb = ((UploadFileMaxSize / 1024) / 1024);
            }
            FileUpload[] FileMedicalDoc = new FileUpload[1] { FileScanned };
            foreach (FileUpload upFile in FileMedicalDoc)
            {
                if ((upFile.PostedFile != null) && (upFile.PostedFile.ContentLength > 0))
                {
                    if (upFile.PostedFile.FileName.Length > upload_filelength)
                    {
                        //lblmsgbank.Text = "The fileName " + upFile.PostedFile.FileName + " length should be less than or equal to " + upload_filelength + ". Please rename and upload.";
                        ShowMessage("", "", "", "The fileName " + upFile.PostedFile.FileName + " length should be less than or equal to " + upload_filelength + ". Please rename and upload.");
                        //divmessage.Attributes.Add("class", "alert alert-danger");
                        return false;
                    }
                    if ((upFile.PostedFile.ContentLength > 0) && (upFile.PostedFile.ContentLength < UploadFileMaxSize))
                    {
                        if (File.Exists(Temppath + @"\" + FileScanned.FileName))
                        {
                            string extension = System.IO.Path.GetExtension(Temppath + @"\" + FileScanned.FileName).ToLowerInvariant();
                            if (extension == ".pdf" || extension == ".jpeg" || extension == ".jpg" || extension == ".gif")
                            {
                            }
                            else
                            {
                                //lblmsgbank.Text = "Only pdf, jpeg, jpg and gif File Format is Allowed.";
                                ShowMessage("", "Only pdf, jpeg, jpg and gif File Format is Allowed.", "", "");
                                //divmessage.Attributes.Add("class", "alert alert-danger");
                                return false;
                            }
                        }
                        else if (objUnZipFile.CheckFileExtension(upFile) == false)
                        {
                            //lblmsgbank.Text = "Only pdf, jpeg, jpg and gif File Format is Allowed.";
                            ShowMessage("", "Only pdf, jpeg, jpg and gif File Format is Allowed.", "", "");
                            //divmessage.Attributes.Add("class", "alert alert-danger");
                            return false;
                        }
                    }
                    else
                    {
                        //lblmsgbank.Text = "File cannot be uploaded...Size should be less than " + Uploadinmb + " MB.";
                        ShowMessage("", "", "", "File cannot be uploaded...Size should be less than " + Uploadinmb + " MB.");
                        //divmessage.Attributes.Add("class", "alert alert-danger");
                        return false;
                    }
                }
            }
           
        }
        catch(Exception ex)
        {
            ShowMessage("", "", "", "There seems to be network exception. Please inform the IT team.");

        }
        return true;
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
            //lblmsgbank.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
            ShowMessage("", "", "", "There seems to be network exception. Please inform the IT team.");
            //divmessage.Attributes.Add("class", "alert alert-danger");
            appErr.Err_Log_Write("Stage2-LbDocumentDownload_Click Error -> " + ex.ToString());
        }
        catch (Exception ex)
        {
            //lblmsgbank.Text = "There seems to be an Exception." + ex.ToString();
            ShowMessage("", "", "", "There seems to be an exception. ." + ex.Message);
            //divmessage.Attributes.Add("class", "alert alert-danger");
            appErr.Err_Log_Write("Stage2-LbDocumentDownload_Click Error -> " + ex.ToString());
        }
    }

    protected void LinkDownload_Click(string Filename)
    {
        try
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
        catch (Exception ex)
        {
            //LblSaveTax.Text = "An error occurred while loading the page.";
            ShowMessage("", "", "", "There seems to be an exception. ." + ex.Message);
            appErr.Err_Log_Write("Stage2-LinkDownload_Click Error -> " + ex.ToString());
        }
    }

    public void GetCurrentStatus(String strRefId, string strHid)
    {
        objFinancialDetails = new HEM_Model();
        try
        {
            objFinancialDetails.GetCurrentStatus(strRefId, strHid);
        }
        catch (Exception ex)
        {
            //LblSaveTax.Text = "An error occurred while loading the page.";
            ShowMessage("", "", "", "There seems to be an exception. ." + ex.Message);
            appErr.Err_Log_Write("Stage2-GetCurrentStatus Error -> " + ex.ToString());
        }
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
        try
        {
            foreach (FileUpload upFile in FileMedicalDoc)
            {
                strFileId = Refno + "_" + Hid + "_";
                SaveLocationDir = ConfigurationManager.AppSettings["EmpanelmentDoc"] + "\\";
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
                    SaveLocationDir = SaveLocationDir + strFilename + FileExt;
                    if (File.Exists(Temppath + @"\" + FileScanned.FileName))
                    {
                        File.Move(Temppath + @"\" + FileScanned.FileName, SaveLocationDir);
                    }
                    else
                    {
                        upFile.SaveAs(SaveLocationDir);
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
        catch (Exception ex)
        {
            //LblSaveTax.Text = "An error occurred while loading the page.";
            ShowMessage("", "", "", "There seems to be an exception. ." + ex.Message);
            appErr.Err_Log_Write("Stage2-ValidateMedicalCareEstablishmentRegistrationDocs Error -> " + ex.ToString());
            return ArrFileNames;
        }
    }
    protected void BtnPanTanDetail_Click(object sender, EventArgs e)
    {
        HospitalEmpanelmentDataBO_v1 objHospitalEmpanelmentDataBO = new HospitalEmpanelmentDataBO_v1();
        HEM_Model objFinancialDetails = new HEM_Model();
        try
        {
            string strCurrentStatus = string.Empty;
            string strHid = Convert.ToString(ViewState["HID"]);
            string ReffNo = Convert.ToString(ViewState["REFNO"]).Trim();
            string RegistrationNo = Convert.ToString(ViewState["HospReg"]);

            string[] ArrFileNames = new string[4];
            string[] ArrLabelNames = new string[4];

            FileUpload[] FilePanTanDoc = new FileUpload[1] { FileScanned };
            if (validatepantandetail())
            {
                string cachkey = "EmpanelProviderStatus_" + ReffNo + "_" + strHid;
                if (Cache[cachkey] == null)
                {
                    GetCurrentStatus(ReffNo, strHid);
                }
                strCurrentStatus = (String)Cache[cachkey];
                strCurrentStatus = strCurrentStatus.Replace("\\", "").Trim('"');
                ArrLabelNames[0] = "PanScannedFile";
                //ArrLabelNames[1] = "TaxExemptCertificate";
                //ArrLabelNames[2] = "TANCertificate";
                //ArrLabelNames[3] = "ServiceTaxCertificate";
                ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(FilePanTanDoc, ArrLabelNames, ReffNo, strHid);
                objHospitalEmpanelmentDataBO.PAN_TYPE = DdlPanType.SelectedItem.Text;
                objHospitalEmpanelmentDataBO.PAN_NO = TxtPan.Text.Trim();
                objHospitalEmpanelmentDataBO.TAN_NO = TxtTan.Text.Trim();
                objHospitalEmpanelmentDataBO.SERVICE_TAX_REG_NO = TxtServiceNo.Text.Trim();
                objHospitalEmpanelmentDataBO.NAME_ON_PAN_CARD = TxtNamePAN.Text.Trim();
                objHospitalEmpanelmentDataBO.FATHER_PROMOTER_NAME = "";
                objHospitalEmpanelmentDataBO.DATE_OF_INCORPORATION = "";
                if (FileScanned.PostedFile.FileName.Length > 1)
                {
                    objHospitalEmpanelmentDataBO.SCANNED_FILE = ArrFileNames[0].ToString();
                    LblFileScanned.Text = ArrFileNames[0].ToString();
                }
                else
                {
                    objHospitalEmpanelmentDataBO.SCANNED_FILE = LblFileScanned.Text;
                }
                objHospitalEmpanelmentDataBO.TAX_EXEMPT = "";
                decimal tdsPercent;
                if (decimal.TryParse(TxtTDS.Text.Replace("%", "").Trim(), out tdsPercent))
                {
                    objHospitalEmpanelmentDataBO.TDS_PERCENT = tdsPercent;
                }
                else
                {
                    objHospitalEmpanelmentDataBO.TDS_PERCENT = 0;
                }
                objHospitalEmpanelmentDataBO.EXEMPT_FROM_DATE = "";
                objHospitalEmpanelmentDataBO.EXEMPT_TO_DATE = "";
                objHospitalEmpanelmentDataBO.SERVICE_TAX_REG_FROM = "";
                objHospitalEmpanelmentDataBO.TAX_EXEMPT_REASON = "";
                objHospitalEmpanelmentDataBO.SERVICE_TAX_REG_TO = "";
                objHospitalEmpanelmentDataBO.TAX_EXEMPT_CERT = "";
                objHospitalEmpanelmentDataBO.TAN_CERTIFICATE = "";
                objHospitalEmpanelmentDataBO.TAN_CERTIFICATE = "";
                objHospitalEmpanelmentDataBO.SERVICE_TAX_CERT = "";
                objHospitalEmpanelmentDataBO.REFNO = ReffNo.Trim();
                objHospitalEmpanelmentDataBO.HID = Convert.ToInt64(strHid.Trim());
                objHospitalEmpanelmentDataBO.PROVIDER_BANK = TxtBank.Text.Trim();
                objHospitalEmpanelmentDataBO.PROVIDER_BANK_BRANCH = TxtBankBranch.Text.Trim().ToString();
                objHospitalEmpanelmentDataBO.PROVIDER_IFSC_CODE = TxtIFSC1.Text.Trim().ToString();
                objHospitalEmpanelmentDataBO.PROVIDER_ACCOUNT_TYPE = DdlAccType1.SelectedItem.Text.ToString();
                objHospitalEmpanelmentDataBO.PROVIDER_ACCOUNT_NO = TxtAccNo.Text.Trim().ToString();
                objHospitalEmpanelmentDataBO.PROVIDER_BEN_NAME = TxtBeneHospital.Text.Trim().ToString();
                objHospitalEmpanelmentDataBO.REFNO = ReffNo.Trim();
                objHospitalEmpanelmentDataBO.HID = Convert.ToInt64(strHid.Trim());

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

                        objFinancialDetails.InsertUpdatePanTanDetail(objHospitalEmpanelmentDataBO);
                        objFinancialDetails.InsertUpdateBankDetail(objHospitalEmpanelmentDataBO);
                        ViewState["PanNo"] = hidPanInfo.Value = ReffNo;
                        //divmessage.Attributes.Add("class", "alert alert-success");
                        //LblSaveTax.Text = "Tax Information Have Saved For RefNo:" + ReffNo;                       
                        ShowMessage("Tax Information Have Saved For RefNo:" + ReffNo, "", "", "");
                        //ClientScript.RegisterStartupScript(GetType(), "Load", "<script type='text/javascript'>window.parent.location.href ='" + (QueryStringModule.Encrypt("Stage1.aspx?refno=" + ViewState["REFNO"].ToString()) + "&page=3") + "'; </script>");

                        string url = "Stage1.aspx?refno=" + ReffNo + "&HID=" + strHid;
                        string encryptedUrl = QueryStringModule.Encrypt(url);
                        encryptedUrl = encryptedUrl + "&page=3";
                        ClientScript.RegisterStartupScript(GetType(), "Load", "<script type='text/javascript'>window.parent.location.href ='" + encryptedUrl + "';</script>");

                    }
                    else
                    {
                        objFinancialDetails.InsertUpdatePanTanDetail(objHospitalEmpanelmentDataBO);
                        objFinancialDetails.InsertUpdateBankDetail(objHospitalEmpanelmentDataBO);
                        ViewState["BankName"] = hidBankInfo.Value = ReffNo;
                        //divmessage.Attributes.Add("class", "alert alert-success");
                        //lblmsgbank.Text = "Provider Bank Information Have Saved For RefNo:" + ReffNo;
                        ViewState["PanNo"] = hidPanInfo.Value = ReffNo;
                        //divmessage.Attributes.Add("class", "alert alert-success");
                        //LblSaveTax.Text = "Tax Information Have Saved For RefNo:" + ReffNo;
                        ShowMessage("Provider Bank Information / Tax Information Have Saved For RefNo:" + ReffNo, "", "", "");
                        ClearDetails();
                        string pageUrl = string.Empty;
                        int iPageNo = 1;
                        if (ViewState["PROVIDER_TYPE"] != null && ViewState["PROVIDER_TYPE"].Equals("A"))
                        {
                            pageUrl = "Stage4.aspx";
                            iPageNo = 4;
                        }
                        else
                        {
                            pageUrl = "Stage3.aspx";
                            iPageNo = 3;
                        }
                        string url = "Stage1.aspx?refno=" + ReffNo + "&HID=" + strHid;
                        string encryptedUrl = QueryStringModule.Encrypt(url);
                        encryptedUrl = encryptedUrl + "&page="+ iPageNo + "";
                        ClientScript.RegisterStartupScript(GetType(), "Load", "<script type='text/javascript'>window.parent.location.href ='" + encryptedUrl + "';</script>");


                        //ClientScript.RegisterStartupScript(GetType(), "Load", "<script type='text/javascript'>window.parent.location.href ='" + (QueryStringModule.Encrypt("Stage1.aspx?refno=" + ViewState["REFNO"].ToString()) + "&page=" + iPageNo + "") + "'; </script>");
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            //divmessage.Attributes.Add("class", "alert alert-danger");
            //LblSaveTax.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
            ShowMessage("", "", "", "There seems to be network exception. Please inform the IT team.");
            appErr.Err_Log_Write("Stage2-BtnPanTanDetail_Click Error -> " + ex.ToString());
        }
        catch (Exception ex)
        {
            //divmessage.Attributes.Add("class", "alert alert-danger");
            //LblSaveTax.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team.";
            ShowMessage("", "", "", "There seems to be an exception. ." + ex.Message);
            appErr.Err_Log_Write("Stage2-BtnPanTanDetail_Click Error -> " + ex.ToString());
        }
        finally
        {
            if (objHospitalEmpanelmentDataBO != null) objHospitalEmpanelmentDataBO = null;
            if (objFinancialDetails != null) objFinancialDetails = null;
        }
    }
    protected void btnBack_Click(object sender, EventArgs e)
    {
        try
        {
            //ClientScript.RegisterStartupScript(GetType(), "Load", "<script type='text/javascript'>window.parent.location.href ='" + (QueryStringModule.Encrypt("Stage1.aspx?refno=" + ViewState["REFNO"].ToString()) + "&page=9") + "'; </script>");
            ClientScript.RegisterStartupScript(GetType(), "Load", "<script type='text/javascript'>window.parent.location.href ='" + (QueryStringModule.Encrypt("Stage1.aspx?refno=" + ViewState["REFNO"].ToString() + "&HID=" + ViewState["HID"].ToString()) + "&page=9") + "'; </script>");
        }
        catch(Exception ex)
        {
            ShowMessage("", "", "", "There seems to be network exception. Please inform the IT team.");
        }
        
    }
    private void ClearDetails()
    {
        if (Session["FileScanned"] != null)
        {
            Session.Remove("FileScanned");
            lbl_FileScanned.Text = "";
        }
    }
    protected void BtnTDSUpdate_Click(object sender, EventArgs e)
    {
        try
        {
            objFinancialDetails = new HEM_Model();
            string refno = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"].ToString());
            if (string.IsNullOrEmpty(refno))
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Invalid Reference Number!');", true);
                return;
            }
            decimal tdsPercent = 0;
            if (!decimal.TryParse(TxtTDS.Text.Replace("%", "").Trim(), out tdsPercent) || tdsPercent > 99.99m)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Invalid TDS value! Please enter a valid percentage (≤ 99.99%).');", true);
                return;
            }
            UpdateTDS_Percent updateTDS_Percent = new UpdateTDS_Percent
            {
                Refno = refno,
                TDS_Percent = tdsPercent
            };
            string isSuccess = objFinancialDetails.UpdateTDS(updateTDS_Percent);
            isSuccess = isSuccess.Replace("\"", "");
            if (isSuccess.Equals("success", StringComparison.OrdinalIgnoreCase))
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('TDS Updated Successfully!');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Failed to update TDS!');", true);
            }
        }
        catch (Exception ex)
        {
            string errorMessage = ex.Message.Replace("'", "\\'");
            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Error: " + errorMessage + "');", true);
            ShowMessage("", "", "", "There seems to be an exception. ." + ex.Message);
            appErr.Err_Log_Write("Stage2-BtnTDSUpdate_Click Error -> " + ex.ToString());
        }
    }
}
