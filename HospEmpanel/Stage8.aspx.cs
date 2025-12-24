using RN.CLAIM_MODEL;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class HospEmpanel_Stage8 : BasePage
{
    #region PRIVATE FIELDS
    HelperDateUI objHelperDateUI = null;
    Err_Log appErr = new Err_Log();
    //HospEmpanelOtherStaffDetailsBO objEmpStaffDetailBO = new HospEmpanelOtherStaffDetailsBO();
    //HospEmpanelSpecialistsDetailBO objEmpanelSpecialistsDetailBO = null;
    //HospitalEmpanelmentBAL objHospitalEmpanelmentBAL = null;
    //HospitalEmpanelPackageRateListBAL objHospitalEmpanelPackageRateListBAL = null;

    HEM_Model objMedicalRegistraion = new HEM_Model();
    HEM_Model objHospitalEmpanelment = new HEM_Model();

    int cachexp = 5;
    string Temppath = ConfigurationManager.AppSettings["TempFolder"];
    DownloadBAL fBAL = new DownloadBAL();
    string file_path_key = ConfigurationManager.AppSettings["filepath_key"];
    string status = string.Empty;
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
                    string strRefno = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"].ToString());
                    string strHid = string.Empty;
                    //objMedicalRegistraion = new HEM_Model();  

                    if (objMedicalRegistraion.CheckBlackList(strRefno) != true)
                    {
                        userRole = Session["userRole"] != null ? Session["userRole"].ToString() : string.Empty;
                        ViewState["REFNO"] = strRefno;
                        if (Request.QueryString["HID"] != null)
                        {
                            strHid = QueryStringModule.DecryptParam("HID", Request.QueryString["HID"].ToString());
                        }
                        else
                        {
                            strHid = objMedicalRegistraion.GetHidwithdraft(strRefno);
                            strHid = strHid.Trim('"');
                        }
                        ViewState["HID"] = Convert.ToString(strHid);
                        //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Kindly note down refno " + Convert.ToString(ViewState["REFNO"]) + " for your reference')", true);
                        GetEmpanelmentData(strRefno, strHid);
                    }
                    else
                    {
                        //divmessage.Attributes.Add("class", "alert alert-danger");
                        ShowMessage("", "", "Invalid Ref Id.", "");
                        //lblMsgRegistration.Text = "Invalid Ref Id.";
                    }
                }
                else
                {
                    Response.Redirect(QueryStringModule.Encrypt("Stage1.aspx?payercode=T_18193&payerschemecode=116935"));
                }
            }
            try
            {
                if (Session["FileRegDoc"] == null && FileRegDoc.HasFile)
                {
                    Session["FileRegDoc"] = FileRegDoc;
                    LblFileRegDoc.Text = FileRegDoc.FileName;
                    FileRegDoc.SaveAs(Temppath + @"\" + FileRegDoc.FileName);
                    FileRegDoc.Style.Add("width", "95px");
                }
                else if (Session["FileRegDoc"] != null && (!FileRegDoc.HasFile))
                {
                    FileRegDoc = (FileUpload)Session["FileRegDoc"];
                    LblFileRegDoc.Text = FileRegDoc.FileName;
                    FileRegDoc.Style.Add("width", "95px");
                }
                else if (FileRegDoc.HasFile)
                {
                    Session["FileScanned"] = FileRegDoc;
                    LblFileRegDoc.Text = FileRegDoc.FileName;
                    FileRegDoc.Style.Add("width", "95px");
                }

                if (Session["FileDeclarationForm"] == null && FileDeclarationForm.HasFile)
                {
                    Session["FileDeclarationForm"] = FileDeclarationForm;
                    LblDeclarationForm.Text = FileDeclarationForm.FileName;
                    FileDeclarationForm.SaveAs(Temppath + @"\" + FileDeclarationForm.FileName);
                    FileDeclarationForm.Style.Add("width", "95px");
                }
                else if (Session["FileDeclarationForm"] != null && (!FileDeclarationForm.HasFile))
                {
                    FileDeclarationForm = (FileUpload)Session["FileDeclarationForm"];
                    LblDeclarationForm.Text = FileDeclarationForm.FileName;
                    FileDeclarationForm.Style.Add("width", "95px");
                }
                else if (FileDeclarationForm.HasFile)
                {
                    Session["FileDeclarationForm"] = FileDeclarationForm;
                    LblDeclarationForm.Text = FileDeclarationForm.FileName;
                    FileDeclarationForm.Style.Add("width", "95px");
                }

                if (Session["FileHospitalPhoto"] == null && FileHospitalPhoto.HasFile)
                {
                    Session["FileHospitalPhoto"] = FileHospitalPhoto;
                    LblHospitalPhoto.Text = FileHospitalPhoto.FileName;
                    FileHospitalPhoto.SaveAs(Temppath + @"\" + FileHospitalPhoto.FileName);
                    FileHospitalPhoto.Style.Add("width", "95px");
                }
                else if (Session["FileHospitalPhoto"] != null && (!FileHospitalPhoto.HasFile))
                {
                    FileHospitalPhoto = (FileUpload)Session["FileHospitalPhoto"];
                    LblHospitalPhoto.Text = FileHospitalPhoto.FileName;
                    FileHospitalPhoto.Style.Add("width", "95px");
                }
                else if (FileHospitalPhoto.HasFile)
                {
                    Session["FileHospitalPhoto"] = FileHospitalPhoto;
                    LblHospitalPhoto.Text = FileHospitalPhoto.FileName;
                    FileHospitalPhoto.Style.Add("width", "95px");
                }

                //Dictionary<int, HttpPostedFile> uploadedFiles = new Dictionary<int, HttpPostedFile>();

                //    foreach (GridViewRow row in GV_HosRegCertificate.Rows)
                //{
                //    FileUpload fileUpload = (FileUpload)row.FindControl("File_GVAccreditation");
                //    Label lblFile = (Label)row.FindControl("LblAccreditation");

                //    if (fileUpload != null && fileUpload.HasFile)
                //    {
                //        int rowIndex = row.RowIndex;
                //        uploadedFiles[rowIndex] = fileUpload.PostedFile;

                //        // Optional: show file name in label
                //        lblFile.Text = fileUpload.FileName;

                //        // Save to temporary path
                //        string tempPath = Server.MapPath("~/TempUploads/");
                //        string fileName = Path.GetFileName(fileUpload.FileName);
                //        string fullPath = Path.Combine(tempPath, fileName);
                //        fileUpload.SaveAs(fullPath);
                //    }
                //}
                //// Store in session
                //Session["UploadedAccredFiles"] = uploadedFiles;
            }
            catch (Exception ex)
            {
                ShowMessage("", "", "", "There Seems to be an Exception. Please Inform the IT Team. " + ex.ToString());
            }
        }
        catch (HttpException ex)
        {
            ShowMessage("", "", "", "There seems to be network exception. Please inform the IT team.");
            appErr.Err_Log_Write("Stage2-Page_Load Error -> " + ex.ToString());
        }
        catch (Exception ex)
        {
            ShowMessage("", "", "", "There seems to be an exception. ." + ex.Message);
            appErr.Err_Log_Write("Stage2-Page_Load Error -> " + ex.ToString());
        }
    }

    private void SelectAccreditationsCertifications(string strRefno, string strHid, string entitytype, string entitycode)
    {
        DataTable dtTable = null;
        try
        {
            //extra remove later 
            objMedicalRegistraion = new HEM_Model();

            entitytype = "H";
            //objHospitalEmpanelmentBAL = new HospitalEmpanelmentBAL();
            dtTable = new DataTable();
            dtTable = objMedicalRegistraion.FetchAccreditationsCertifications(strRefno, strHid, entitytype, entitycode);
            if (dtTable.Rows.Count > 0)
            {
                trAccreditation.Visible = true;
            }
            GV_HosRegCertificate.DataSource = dtTable;
            GV_HosRegCertificate.DataBind();
        }
        finally
        {
            if (dtTable != null) dtTable.Dispose();
        }
    }

    private void GetEmpanelmentData(String strRefId, String strHid)
    {

        DataTable dtTable = null;
        objHelperDateUI = new HelperDateUI();
        //objHospitalEmpanelmentBAL = new HospitalEmpanelmentBAL();
        objMedicalRegistraion = new HEM_Model();
        dtTable = new DataTable();

        dtTable = objMedicalRegistraion.GetEmpanelmentData(strRefId, strHid);
        if (dtTable.Rows.Count > 0)
        {
            DataRow dr = dtTable.Rows[0];
            refno.InnerText = strRefId;
            ViewState["REFNO"] = Convert.ToString(strRefId);
            ViewState["HID"] = Convert.ToString(strHid);
            ViewState["PayerCode"] = Convert.ToString(dr["PAYER_CODE"].ToString());
            ViewState["EntityType"] = Convert.ToString(dr["ENTITYTYPE"].ToString());

            if (dr["REGISTRATION_NO"].ToString().Length > 2)
            {
                ViewState["HospReg"] = dr["REGISTRATION_NO"].ToString();
            }
            TxtHospRegNo.Text = dr["REGISTRATION_NO"].ToString();
            //txtHFR.Text = dr["HFR"].ToString();
            //if (dr["REGISTRATION_DATE"].ToString().Length > 2)
            //{
            //    TxtRegDate.Text = objHelperDateUI.USToindia(Convert.ToDateTime(dr["REGISTRATION_DATE"].ToString()));
            //}
            //if (dr["EXPIRY_DATE"].ToString().Length > 2)
            //{
            //    TxtRegExpiryDate.Text = objHelperDateUI.USToindia(Convert.ToDateTime(dr["EXPIRY_DATE"].ToString()));
            //}
            //if (dr["EXPIRY_DATE"].ToString().Length > 2)
            //{
            //    TxtRegExpiryDate.Text = objHelperDateUI.USToindia(Convert.ToDateTime(dr["EXPIRY_DATE"].ToString()));
            //}

            string regDateString = dr["REGISTRATION_DATE"].ToString();
            DateTime regDate;

            if (!string.IsNullOrEmpty(regDateString) && regDateString.Length > 2)
            {
                if (DateTime.TryParseExact(regDateString, "M/d/yyyy h:mm:ss tt",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out regDate))
                {
                    TxtRegDate.Text = objHelperDateUI.USToindia(regDate);
                }
                else
                {
                    TxtRegDate.Text = "Invalid date format";
                }
            }

            string expiryDateString = dr["EXPIRY_DATE"].ToString();
            DateTime expiryDate;

            if (!string.IsNullOrEmpty(expiryDateString) && expiryDateString.Length > 2)
            {
                if (DateTime.TryParseExact(expiryDateString, "M/d/yyyy h:mm:ss tt",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out expiryDate))
                {
                    TxtRegExpiryDate.Text = objHelperDateUI.USToindia(expiryDate);
                }
                else
                {
                    TxtRegExpiryDate.Text = "Invalid date format";
                }
            }

            LinkFileDoc.Text = dr["REGISTRATION_DOC"].ToString();
            LinkDeclaration.Text = dr["DECLERATION_FORM"].ToString();
            LinkHospitalPhoto.Text = dr["HOSPITAL_PHOTO"].ToString();
            status = dr["CURRENT_STATUS"].ToString().Trim();
            //if (status.Equals("SUBMITTED", StringComparison.OrdinalIgnoreCase))
            // if (status.Equals("SUBMITTED", StringComparison.OrdinalIgnoreCase) || status.Equals("UPGRADE", StringComparison.OrdinalIgnoreCase) || status.Equals("INFO SUBMITTED", StringComparison.OrdinalIgnoreCase))
            if (!string.IsNullOrEmpty(status) && (status != "DRAFT"))
            {
                ControlHelper.DisableControls(Page.Controls);
            }
        }


        string entitycode = Convert.ToString(ViewState["PayerCode"]);
        string entitytype = Convert.ToString(ViewState["EntityType"]);
        HidPayerCode.Value = entitycode;


        //remove this 
        entitytype = "H";
        SelectAccreditationsCertifications(strRefId, strHid, entitytype, entitycode);
        if (userRole.Contains("DVC") || userRole.Contains("SVC"))
        {
            ControlHelper.DisableControls(Page.Controls);
        }

    }

    //protected void GV_Accreditation_RowDataBound(object sender, GridViewRowEventArgs e)
    //{
    //    try
    //    {
    //        if (e.Row.RowType == DataControlRowType.DataRow)
    //        {
    //            //TextBox txt1 = (TextBox)e.Row.FindControl("TxtEffectiveDate");
    //            //txt1.Attributes.Add("OnKeyPress", "javascript:calabc();return false;");

    //        }
    //    }
    //    catch (HttpException ex)
    //    {
    //        LblHospRegCertificate.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
    //    }
    //    catch (Exception ex)
    //    {
    //        LblHospRegCertificate.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
    //    }
    //}


    protected void GV_HosRegCertificate_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        string SavedLocationDir = ConfigurationManager.AppSettings["EmpanelmentDoc"];

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            DataRowView row = (DataRowView)e.Row.DataItem;

            // Bind Effective Date
            TextBox txtEffectiveDate = (TextBox)e.Row.FindControl("TxtEffectiveDate");
            string effectiveDateRaw = row["EFFECTIVE_DATE"].ToString();
            txtEffectiveDate.Text = effectiveDateRaw;
            if (txtEffectiveDate != null && row["EFFECTIVE_DATE"] != DBNull.Value)
            {
                DateTime effectiveDate;
                if (DateTime.TryParse(row["EFFECTIVE_DATE"].ToString(), out effectiveDate))
                    txtEffectiveDate.Text = effectiveDate.ToString("dd/MM/yyyy");
            }

            //if (status == "SUBMITTED" || status == "UPGRADE" || status == "INFO SUBMITTED")
            if (!string.IsNullOrEmpty(status) && (status != "DRAFT"))
            {
                if (txtEffectiveDate != null)
                {
                    txtEffectiveDate.Enabled = false;
                    txtEffectiveDate.Attributes.Add("style", "background-color: #f5f5f5;");
                }
                FileUpload fileUpload = (FileUpload)e.Row.FindControl("File_GVAccreditation");
                if (fileUpload != null)
                {
                    fileUpload.Enabled = false;
                    fileUpload.Attributes.Add("style", "pointer-events: none; opacity: 0.6; background-color: #eee;");
                    fileUpload.Attributes.Add("onfocus", "this.blur();");
                }
            }
            // Bind Uploaded File Label
            LinkButton LinkAccreditationDoc = (LinkButton)e.Row.FindControl("LinkAccreditationDoc");
            if (LinkAccreditationDoc != null && row["UPLOAD_FILE"] != DBNull.Value)
            {
                LinkAccreditationDoc.Text = row["UPLOAD_FILE"].ToString();
                //LinkAccreditationDoc.PostBackUrl = SavedLocationDir + row["UPLOAD_FILE"].ToString();
            }
        }
    }

    protected void btnBack_Click(object sender, EventArgs e)
    {
        // ClientScript.RegisterStartupScript(GetType(), "Load", "<script type='text/javascript'>window.parent.location.href ='" + (QueryStringModule.Encrypt("Stage1.aspx?refno=" + ViewState["REFNO"].ToString()) + "&page=1") + "'; </script>");
        ClientScript.RegisterStartupScript(GetType(), "Load", "<script type='text/javascript'>window.parent.location.href ='" + (QueryStringModule.Encrypt("Stage1.aspx?refno=" + ViewState["REFNO"].ToString() + "&HID=" + ViewState["HID"].ToString()) + "&page=1") + "'; </script>");
    }
    protected void BtnHospRegCertificate_Click(object sender, EventArgs e)
    {

        string strRefNo = Convert.ToString(ViewState["REFNO"]);
        string strHid = Convert.ToString(ViewState["HID"]);
        string strAccCertTypeId = "";
        string strCurrentStatus = string.Empty;

        string[] ArrFileNames = new string[3];
        string[] ArrLabelNames = new string[3];
        string[] ArrFileAcc;

        if (!FileRegDoc.HasFile)
        {
            FileRegDoc = (FileUpload)Session["FileRegDoc"];
        }
        if (!FileDeclarationForm.HasFile)
        {
            FileDeclarationForm = (FileUpload)Session["FileDeclarationForm"];
        }
        if (!FileHospitalPhoto.HasFile)
        {
            FileHospitalPhoto = (FileUpload)Session["FileHospitalPhoto"];
        }
        FileUpload[] FileMedicalDoc = new FileUpload[3] { FileRegDoc, FileDeclarationForm, FileHospitalPhoto };
        FileUpload[] FileAcc;

        DataTable dtTable = null;
        objHelperDateUI = new HelperDateUI();
        //objHospitalEmpanelmentBAL = new HospitalEmpanelmentBAL();

        HospitalEmpanelmentDataBO_v1 objHospitalEmpanelmentDataBO = new HospitalEmpanelmentDataBO_v1();

        try
        {
            if (strRefNo.Length > 5)
            {
                if (validateMedicalCare())
                {
                    objMedicalRegistraion = new HEM_Model();

                    string cachkey = "EmpanelProviderStatus_" + strRefNo + "_" + strHid;
                    if (Cache[cachkey] == null)
                    {
                        GetCurrentStatus(strRefNo, strHid);
                    }

                    strCurrentStatus = (String)Cache[cachkey];
                    strCurrentStatus = strCurrentStatus.Replace("\\", "").Trim('"');


                    dtTable = new DataTable();
                    ArrLabelNames[0] = "MedicalFileReg";
                    ArrLabelNames[1] = "MedicalFileDecForm";
                    ArrLabelNames[2] = "HospitalPhoto";

                    dtTable.Columns.Add("REFNO");
                    dtTable.Columns.Add("HID");
                    dtTable.Columns.Add("ACC_CERT_TYPE_ID");
                    dtTable.Columns.Add("EFFECTIVE_DATE");
                    dtTable.Columns.Add("UPLOAD_FILE");
                    dtTable.Columns.Add("CREATED_BY");
                    dtTable.Columns.Add("CREATED_ON");
                    //dtTable.Columns.Add("HFR");
                    bool hasFile = false;
                    for (int i = 0; i < FileMedicalDoc.Length; i++)
                    {
                        if (FileMedicalDoc[i] != null && FileMedicalDoc[i].HasFile)
                        {
                            hasFile = true;
                            break;
                        }
                    }
                    if (hasFile)
                    {
                        ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(FileMedicalDoc, ArrLabelNames, strRefNo, strHid);
                    }
                    objHospitalEmpanelmentDataBO.REFNO = strRefNo.ToString();
                    objHospitalEmpanelmentDataBO.HID = Convert.ToInt64(strHid);
                    objHospitalEmpanelmentDataBO.REGISTRATION_NO = TxtHospRegNo.Text.Trim();
                    //objHospitalEmpanelmentDataBO.HFR = txtHFR.Text.Trim();
                    if (TxtRegDate.Text.Trim().Length == 0)
                    {
                        objHospitalEmpanelmentDataBO.REGISTRATION_DATE = "";
                    }
                    else
                    {
                        objHospitalEmpanelmentDataBO.REGISTRATION_DATE = objHelperDateUI.IndiaToUS(TxtRegDate.Text).ToString();
                    }
                    if (TxtRegExpiryDate.Text.Trim().Length == 0)
                    {
                        objHospitalEmpanelmentDataBO.EXPIRY_DATE = "";
                    }
                    else
                    {
                        objHospitalEmpanelmentDataBO.EXPIRY_DATE = objHelperDateUI.IndiaToUS(TxtRegExpiryDate.Text).ToString();
                    }

                    if (FileRegDoc != null && FileRegDoc.HasFile && FileRegDoc.PostedFile.FileName.Length > 1)
                    {
                        objHospitalEmpanelmentDataBO.REGISTRATION_DOC = ArrFileNames[0].ToString();
                        LblFileRegDoc.Text = ArrFileNames[0].ToString();
                    }
                    else
                    {
                        objHospitalEmpanelmentDataBO.REGISTRATION_DOC = LinkFileDoc.Text;
                    }

                    if (FileDeclarationForm != null && FileDeclarationForm.HasFile && FileDeclarationForm.PostedFile.FileName.Length > 1)
                    {
                        objHospitalEmpanelmentDataBO.DECLERATION_FORM = ArrFileNames[1].ToString();
                        LblDeclarationForm.Text = ArrFileNames[1].ToString();
                    }
                    else
                    {
                        objHospitalEmpanelmentDataBO.DECLERATION_FORM = LinkDeclaration.Text;
                    }

                    if (FileHospitalPhoto != null && FileHospitalPhoto.HasFile && FileHospitalPhoto.PostedFile.FileName.Length > 1)
                    {
                        objHospitalEmpanelmentDataBO.HOSPITAL_PHOTO = ArrFileNames[2].ToString();
                        LblHospitalPhoto.Text = ArrFileNames[2].ToString();
                    }
                    else
                    {
                        objHospitalEmpanelmentDataBO.HOSPITAL_PHOTO = LinkHospitalPhoto.Text;
                    }


                    foreach (GridViewRow row in GV_HosRegCertificate.Rows)
                    {
                        TextBox txtEffDate = (TextBox)row.FindControl("TxtEffectiveDate");
                        FileUpload fileupload = (FileUpload)row.FindControl("File_GVAccreditation");
                        Label lblUpload = (Label)row.FindControl("LblAccreditation");
                        LinkButton lnkDoc = (LinkButton)row.FindControl("LinkAccreditationDoc");

                        DataRow dr = dtTable.NewRow();
                        dr["REFNO"] = strRefNo;
                        dr["HID"] = strHid;

                        strAccCertTypeId = GV_HosRegCertificate.DataKeys[row.RowIndex].Value.ToString();
                        dr["ACC_CERT_TYPE_ID"] = strAccCertTypeId;

                        // Optional Effective Date
                        if (!string.IsNullOrWhiteSpace(txtEffDate.Text))
                        {
                            dr["EFFECTIVE_DATE"] = objHelperDateUI.IndiaToUS(txtEffDate.Text).ToString();
                        }
                        else
                        {
                            dr["EFFECTIVE_DATE"] = DBNull.Value; // Or omit this line if nullable
                        }

                        // File Upload Handling
                        if (fileupload.HasFile)
                        {
                            FileAcc = new FileUpload[1] { fileupload };
                            ArrFileAcc = new string[1] { strAccCertTypeId };
                            ArrFileAcc = ValidateMedicalCareEstablishmentRegistrationDocs(FileAcc, ArrFileAcc, strRefNo, strHid);

                            if (fileupload.PostedFile.FileName.Length > 1)
                            {
                                dr["UPLOAD_FILE"] = ArrFileAcc[0];
                                lblUpload.Text = ArrFileAcc[0];
                            }
                        }
                        else
                        {
                            if (lnkDoc != null && !string.IsNullOrWhiteSpace(lnkDoc.Text))
                            {
                                dr["UPLOAD_FILE"] = lnkDoc.Text.Trim();
                            }
                            else
                            {
                                dr["UPLOAD_FILE"] = lblUpload.Text.Trim();
                            }
                        }

                        dr["CREATED_BY"] = "";
                        dr["CREATED_ON"] = "";

                        dtTable.Rows.Add(dr);
                        strAccCertTypeId = "";
                    }
                    ViewState["REGNO"] = objHospitalEmpanelmentDataBO.REGISTRATION_NO.ToString();

                    string empanelmentcachkey = "EmpanelData_" + strRefNo + "_" + strHid;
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
                            if (dtTable != null)
                            {
                                dtTableMed = dtTable.Copy();
                            }
                            objMedicalRegistraion.InsertMedicalCareEstablishmentRegistrationDetails(objHospitalEmpanelmentDataBO, dtTable);
                            ViewState["HospReg"] = strRefNo;
                            ClearDetails();
                            //LblHospRegCertificate.Text = "Medical Care Establishment Registration Have Saved For RefNo:" + strRefNo;
                            ShowMessage("Medical Care Establishment Registration Have Saved For RefNo:" + strRefNo, "", "", "");
                        }
                        else
                        {
                            objMedicalRegistraion.InsertMedicalCareEstablishmentRegistrationDetails(objHospitalEmpanelmentDataBO, dtTable);
                            ViewState["HospReg"] = strRefNo;
                            ClearDetails();
                            //LblHospRegCertificate.Text = "Medical Care Establishment Registration Have Saved For RefNo:" + strRefNo;
                            ShowMessage("Medical Care Establishment Registration Have Saved For RefNo:" + strRefNo, "", "", "");
                        }
                    }

                    string url = "Stage1.aspx?refno=" + strRefNo + "&HID=" + strHid;
                    string encryptedUrl = QueryStringModule.Encrypt(url);
                    encryptedUrl = encryptedUrl + "&page=2";
                    ClientScript.RegisterStartupScript(GetType(), "Load", "<script type='text/javascript'>window.parent.location.href ='" + encryptedUrl + "';</script>");

                   // ClientScript.RegisterStartupScript(GetType(), "Load", "<script type='text/javascript'>window.parent.location.href ='" + (QueryStringModule.Encrypt("Stage1.aspx?refno=" + ViewState["REFNO"].ToString()) + "&page=2") + "'; </script>");

                }
            }
            else
            {
                //LblHospRegCertificate.Text = "Please Insert Hospital Empanelment Request First !!";
                ShowMessage("", "", "", "Please Insert Hospital Empanelment Request First !!");
                HidPayerCode.Focus();
            }
        }
        catch (HttpException ex)
        {
            //LblHospRegCertificate.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
            ShowMessage("", "", "", "There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            //LblHospRegCertificate.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
            ShowMessage("", "", "", "There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {
            if (dtTable != null) dtTable.Dispose();
            if (objMedicalRegistraion != null) objMedicalRegistraion = null;
            if (objHospitalEmpanelmentDataBO != null) objHospitalEmpanelmentDataBO = null;
            if (objHelperDateUI != null) objHelperDateUI = null;
        }
    }
    public Boolean validateMedicalCare()
    {
        Boolean Validate = true;
        objMedicalRegistraion = new HEM_Model();

        double resubmittime = 0;
        DataTable dt = new DataTable();
        string entitycode = Convert.ToString(HidPayerCode.Value.Trim());
        dt = objMedicalRegistraion.GetAutoAffiliation(entitycode);
        if (dt.Rows.Count > 0)
        {
            //if (dt.Rows[0]["resubmittime"].ToString().Length > 0)
            //{
            //    resubmittime = Convert.ToDouble(dt.Rows[0]["resubmittime"]); //column not updated
            //}
        }
        if (TxtHospRegNo.Text.Trim().Length < 3)
        {
            //lblMsgRegistration.Text = "Please Enter Registration Number !!!";
            ShowMessage("", "", "Please Enter Registration Number !!!", "");
            TxtHospRegNo.Focus();
            return false;
        }
        //if (txtHFR.Text.Trim().Length < 3)
        //{
        //    LblHospRegCertificate.Text = "Please Enter Health Facility Registry details !!!";
        //    txtHFR.Focus();
        //    return false;
        //}
        if (TxtHospRegNo.Text.Trim().Length > 3 && resubmittime > 0)
        {
            string approveddate = "";
            //approveddate = objHospitalEmpanelmentBAL.existHopitalregNO(TxtHospRegNo.Text.Trim(), entitycode, "RegNo");
            approveddate = objMedicalRegistraion.existHopitalregNO(TxtHospRegNo.Text.Trim(), entitycode, "RegNo");
            if (approveddate.Length > 3)
            {
                DateTime ddt = Convert.ToDateTime(approveddate).AddDays(resubmittime);
                DateTime TodayDate = DateTime.Today;
                if (ddt > TodayDate)
                {
                   // lblMsgRegistration.Text = "For Registaion No: " + TxtHospRegNo.Text.Trim() + " Empanelment Request already rejected by payer,Please apply after : " + ddt.ToString("dd/MM/yyyy");
                    ShowMessage("", "", "For Registaion No: " + TxtHospRegNo.Text.Trim() + " Empanelment Request already rejected by payer,Please apply after : " + ddt.ToString("dd/MM/yyyy"), "");
                    return false;
                }
            }
        }


        FileUpload[] FileMedicalDoc = new FileUpload[3] { FileRegDoc, FileDeclarationForm, FileHospitalPhoto };
        LinkButton[] FileLinks = new LinkButton[3] { LinkFileDoc, LinkDeclaration, LinkHospitalPhoto };

        for (int i = 0; i < FileMedicalDoc.Length; i++)
        {
            FileUpload upFile = FileMedicalDoc[i];
            LinkButton existingFileLink = FileLinks[i];

            bool hasNewFile = upFile != null && upFile.HasFile;
            bool hasExistingFile = existingFileLink != null && !string.IsNullOrWhiteSpace(existingFileLink.Text);

            if (!hasNewFile && !hasExistingFile)
            {
                if (i == 0)
                   // lblMsgRegistration.Text = "Please upload the Registration Document.";
                    ShowMessage("", "", "Please upload the Registration Document.", "");
                else if (i == 1)
                    //lblMsgRegistration.Text = "Please upload the Declaration Form.";
                ShowMessage("", "", "Please upload the Declaration Form.", "");
                else if (i == 2)
                    //lblMsgRegistration.Text = "Please upload the Hospital Photo.";
                ShowMessage("", "", "Please upload the Hospital Photo.", "");

                //divmessage.Attributes.Add("class", "alert alert-danger");
                return false;
            }

            if (hasNewFile)
            {
                string extension = System.IO.Path.GetExtension(upFile.PostedFile.FileName).ToLowerInvariant();
                if (extension != ".pdf" && extension != ".jpeg" && extension != ".jpg" && extension != ".png")
                {
                    if (i == 0)
                        //lblMsgRegistration.Text = "Registration Document must be in PDF, JPEG, JPG, or PNG format.";
                    ShowMessage("", "", "Registration Document must be in PDF, JPEG, JPG, or PNG format.", "");
                    else if (i == 1)
                        //lblMsgRegistration.Text = "Declaration Form must be in PDF, JPEG, JPG, or PNG format.";
                    ShowMessage("", "", "Declaration Form must be in PDF, JPEG, JPG, or PNG format.", "");
                    else if (i == 2)
                        //lblMsgRegistration.Text = "Hospital Photo must be in PDF, JPEG, JPG, or PNG format.";
                    ShowMessage("", "", "Hospital Photo must be in PDF, JPEG, JPG, or PNG format.", "");

                    //divmessage.Attributes.Add("class", "alert alert-danger");
                    return false;
                }
            }
        }

        return Validate;
    }

    public string existHopitalregNO(string regno, string tpacode, string type)
    {
        string flag = "";
        try
        {
            flag = objMedicalRegistraion.existHopitalregNO(regno, tpacode, type);
        }
        catch (Exception ex)
        {

            throw ex;
        }
        return flag;
    }
    public void GetCurrentStatus(String strRefId, string strHid)
    {
        //objHospitalEmpanelmentBAL = new HospitalEmpanelmentBAL();
        objMedicalRegistraion = new HEM_Model();
        try
        {
            objMedicalRegistraion.GetCurrentStatus(strRefId, strHid);
        }
        catch (Exception Ex)
        {
            throw Ex;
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

        foreach (FileUpload Files in FileMedicalDoc)
        {
            strFileId = Refno + "_" + Hid + "_";
            // SaveLocationDir = fBAL.getUploadPath(file_path_key);
            SaveLocationDir = ConfigurationManager.AppSettings["EmpanelmentDoc"];
            if ((Files.PostedFile != null) && (Files.PostedFile.ContentLength > 0))
            {
                string strDate = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss");
                strDate = strDate.Replace(":", "_");
                strDate = strDate.Replace(" ", "_");
                strFileId = strFileId + strDate + "_" + ArrLabelNames[count];


                strFilename = strFileId;
                //strFilename = strFileId + strFilename;
                if (strFilename.Length > 200)
                {
                    strFilename = strFilename.Substring(0, 196);
                    strFilename = strFilename + "...";
                }

                FileExt = System.IO.Path.GetExtension(Files.PostedFile.FileName);
                {
                    Directory.CreateDirectory(SaveLocationDir);
                }
                string finalFilePath = Path.Combine(SaveLocationDir, strFilename + FileExt);
                string tempFilePath = Path.Combine(Temppath, Files.FileName);
                if (File.Exists(tempFilePath))
                {
                    if (File.Exists(finalFilePath))
                    {
                        File.Delete(finalFilePath); 
                    }
                    File.Move(tempFilePath, finalFilePath);
                }
                else
                {
                    Files.SaveAs(finalFilePath);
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


    //private string[] ValidateMedicalCareEstablishmentRegistrationDocs(FileUpload[] FileMedicalDoc, string[] ArrLabelNames, string Refno, string Hid)
    //{
    //    int TotlalFiles;
    //    string[] ArrFileNames;
    //    string strFilename = string.Empty;
    //    string strFileId = "";
    //    string SaveLocationDir = "";
    //    int count = 0;
    //    string FileExt = "";

    //    TotlalFiles = FileMedicalDoc.Length;
    //    ArrFileNames = new string[TotlalFiles];

    //    foreach (FileUpload File in FileMedicalDoc)
    //    {
    //        strFileId = Refno + "_" + Hid + "_";
    //        // SaveLocationDir = fBAL.getUploadPath(file_path_key);
    //        SaveLocationDir = ConfigurationManager.AppSettings["EmpanelmentDoc"];
    //        if ((File.PostedFile != null) && (File.PostedFile.ContentLength > 0))
    //        {

    //            strFileId = strFileId + ArrLabelNames[count];

    //            strFilename = strFileId;
    //            //strFilename = strFileId + strFilename;
    //            if (strFilename.Length > 200)
    //            {
    //                strFilename = strFilename.Substring(0, 196);
    //                strFilename = strFilename + "...";
    //            }

    //            FileExt = System.IO.Path.GetExtension(File.PostedFile.FileName);
    //            SaveLocationDir = SaveLocationDir + strFilename + FileExt;
    //            // SaveLocationDir = SaveLocationDir + strFilename;
    //            if (Directory.Exists(Path.GetDirectoryName(SaveLocationDir)))
    //            {
    //                File.SaveAs(SaveLocationDir);
    //                ArrFileNames[count] = strFilename + FileExt;
    //            }

    //            strFilename = "";
    //            strFileId = "";
    //        }
    //        else
    //        {
    //            ArrFileNames[count] = "";
    //        }
    //        count++;
    //    }

    //    return ArrFileNames;
    //}

    protected void LnkRegistration_Click(object sender, EventArgs e)
    {
        try
        {
            LinkButton btn = (LinkButton)sender;
            string filename = btn.Text.ToString();
            LinkDownload_Click(filename);
        }
        catch (HttpException ex)
        {
            //lblMsgRegistration.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
            ShowMessage("", "", "There seems to be problem in Network Connectivity. Please try again." + ex.ToString(), "");
            //divmessage.Attributes.Add("class", "alert alert-danger");
        }
        catch (Exception ex)
        {
            //lblMsgRegistration.Text = "There seems to be an Exception." + ex.ToString();
            ShowMessage("", "", "", "There seems to be an exception. ." + ex.Message);
            //divmessage.Attributes.Add("class", "alert alert-danger");
        }
    }

    protected void LnkDeclaration_Click(object sender, EventArgs e)
    {
        try
        {
            LinkButton btn = (LinkButton)sender;
            string filename = btn.Text.ToString();
            LinkDownload_Click(filename);
        }
        catch (HttpException ex)
        {
            //lblMsgRegistration.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
            ShowMessage("", "", "", "There seems to be network exception. Please inform the IT team.");
            //divmessage.Attributes.Add("class", "alert alert-danger");
        }
        catch (Exception ex)
        {
            //lblMsgRegistration.Text = "There seems to be an Exception." + ex.ToString();
            ShowMessage("", "", "", "There seems to be an exception. ." + ex.Message);
            //divmessage.Attributes.Add("class", "alert alert-danger");
        }
    }

    protected void LnkPhoto_Click(object sender, EventArgs e)
    {
        try
        {
            LinkButton btn = (LinkButton)sender;
            string filename = btn.Text.ToString();
            LinkDownload_Click(filename);
        }
        catch (HttpException ex)
        {
            ShowMessage("", "", "", "There seems to be network exception. Please inform the IT team.");
            //lblMsgRegistration.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
            //divmessage.Attributes.Add("class", "alert alert-danger");
        }
        catch (Exception ex)
        {
            ShowMessage("", "", "", "There seems to be an exception. ." + ex.Message);
            //lblMsgRegistration.Text = "There seems to be an Exception." + ex.ToString();
            //divmessage.Attributes.Add("class", "alert alert-danger");
        }
    }
     protected void LnkAccreditation_Click(object sender, EventArgs e)
    {
        try
        {
            LinkButton btn = (LinkButton)sender;
            string filename = btn.Text.ToString();
            LinkDownload_Click(filename);
        }
        catch (HttpException ex)
        {
            ShowMessage("", "", "", "There seems to be network exception. Please inform the IT team.");
            //lblMsgRegistration.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
            //divmessage.Attributes.Add("class", "alert alert-danger");
        }
        catch (Exception ex)
        {
            ShowMessage("", "", "", "There seems to be an exception. ." + ex.Message);
            //lblMsgRegistration.Text = "There seems to be an Exception." + ex.ToString();
            //divmessage.Attributes.Add("class", "alert alert-danger");
        }
    }



    protected void LinkDownload_Click(string Filename)
    {
        string fixedpath = ConfigurationManager.AppSettings["EmpanelmentDoc"] + "\\";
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
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.alert('This file does not exist.');", true);
        }
    }

    private void ClearDetails()
    {

        if (Session["FileRegDoc"] != null)
        {
            Session.Remove("FileRegDoc");
            LblFileRegDoc.Text = "";
        }
        if (Session["FileDeclarationForm"] != null)
        {
            Session.Remove("FileDeclarationForm");
            LblDeclarationForm.Text = "";
        }
        if (Session["FileHospitalPhoto"] != null)
        {
            Session.Remove("FileHospitalPhoto");
            LblHospitalPhoto.Text = "";
        }
    }

}