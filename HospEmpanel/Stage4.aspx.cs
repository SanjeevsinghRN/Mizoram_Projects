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
using RN.CLAIM_MODEL;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public partial class HospEmpanel_Stage4 : BasePage
{
    #region PRIVATE FIELDS
    //HelperBAL objHelperBAL = new HelperBAL();
    HelperDateUI objHelperDateUI = null;
    BanksBAL objBanksBAL = null;
    PackageBAL objPackageBAL = null;

    //HospEmpanelOtherStaffDetailsBO objEmpStaffDetailBO = new HospEmpanelOtherStaffDetailsBO();
    //HospEmpanelSpecialistsDetailBO objEmpanelSpecialistsDetailBO = null;

    //HospitalEmpanelmentBAL objHospitalEmpanelmentBAL = null;
    //HospitalEmpanelPackageRateListBAL objHospitalEmpanelPackageRateListBAL = null;
    int cachexp = 5;
    string status = string.Empty;
    string userRole = string.Empty;
    HEM_Model objInfrastructureDetails = null;
    Err_Log appErr = new Err_Log();
    #endregion


    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["refno"] != null)
                {
                    objInfrastructureDetails = new HEM_Model();
                    userRole = Session["userRole"] != null ? Session["userRole"].ToString() : string.Empty;
                    string strRefno = QueryStringModule.DecryptParam("refno", Request.QueryString["refno"].ToString());
                    string strHid = string.Empty;
                    if (objInfrastructureDetails.CheckBlackList(strRefno) != true)
                    {
                        ViewState["REFNO"] = strRefno;
                        if (Request.QueryString["HID"] != null)
                        {
                            strHid = QueryStringModule.DecryptParam("HID", Request.QueryString["HID"].ToString()); //Request.QueryString["HID"].ToString();
                        }
                        else
                        {
                            strHid = objInfrastructureDetails.GetHidwithdraft(strRefno);
                            strHid = strHid.Trim('"');
                        }
                        ViewState["HID"] = Convert.ToString(strHid);

                        //string cachkey = "EmpanelProviderStatus_" + strRefno + "_" + strHid;
                        //GetCurrentStatus(strRefno, strHid);
                        ////if (Cache[cachkey] == null)
                        ////{
                        ////    GetCurrentStatus(strRefno, strHid);
                        ////}
                        //string strCurrentStatus = (String)Cache[cachkey];
                        //if (!strCurrentStatus.Equals("DRAFT"))
                        //{
                        //    BtnInfraFacilities.Visible = false;
                        //}

                        GetEmpanelmentData(strRefno, strHid);
                        SelectCategoriesWiseBedInfrastructure(strRefno, strHid, Convert.ToString(ViewState["PROVIDER_TYPE"]), Convert.ToString(ViewState["PAYER_CODE"]));

                    }
                    else
                    {
                        //divmessage.Attributes.Add("class", "alert alert-danger");
                        ShowMessage_DOM("", "", "", "Invalid Ref Id.");
                       // LblInfrafacilities.Text = "Invalid Ref Id.";
                    }
                    string strCurrentStatus = String.Empty;
                    string cachkey = "EmpanelProviderStatus_" + strRefno + "_" + strHid;

                    if (Cache[cachkey] != null)
                    {
                        objInfrastructureDetails = new HEM_Model();
                        strCurrentStatus = objInfrastructureDetails.GetCurrentStatus(strRefno, strHid);
                    }

                    strCurrentStatus = strCurrentStatus.Replace("\\", "").Trim('"');

                    if (strCurrentStatus != "DRAFT")
                    {
                       GVcategoryDetails.Enabled = false;
                       GV_Radiologist.Enabled = false;
                       GV_Pathologist.Enabled = false;
                       GV_Sonologist.Enabled = false;
                       GV_DMO.Enabled = false;
                       GV_NursingStaff.Enabled = false;
                       GV_OtherTech.Enabled = false;
                       GV_Ambulance.Enabled = false;
                       GVA_OccupationalTherapy.Enabled = false;
                       GVA_SpeechLanguageTherapy.Enabled = false;
                       GVA_DevelopmentalTherapy.Enabled = false;
                       GVA_PsychologicalServices.Enabled = false;
                       GVA_Physiotherapy.Enabled = false;
                       GVA_OtherTherapies.Enabled = false;
                       GVA_OtherSpecialists.Enabled = false;
                       GVA_AdditionalFacilities.Enabled = false;
                    }
                }
                else
                {
                    Response.Redirect(QueryStringModule.Encrypt("Stage1.aspx?payercode=T_18193&payerschemecode=116935"));
                }
            }

            //Vignesh -- SaveFiles Logic
            SaveAndRetriveGridViewFiles();
        }
        catch (Exception ex)
        {
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
        }
    }

    private void GetEmpanelmentData(String strRefId, String strHid)
    {
        DataTable dtTable = null;
        objInfrastructureDetails = new HEM_Model();
        dtTable = new DataTable();
        try
        {
            dtTable = objInfrastructureDetails.GetEmpanelmentData(strRefId, strHid);
            if (dtTable.Rows.Count > 0)
            {
                DataRow dr = dtTable.Rows[0];
                refno.InnerText = strRefId;

                ViewState["REFNO"] = Convert.ToString(strRefId);
                ViewState["HID"] = Convert.ToString(strHid);
                ViewState["HOSP_SPECIALITY"] = dr["HOSP_SPECIALITY"].ToString();

                ViewState["PAYER_CODE"] = dr["PAYER_CODE"].ToString();
                ViewState["HOSP_TYPE"] = dr["HOSP_TYPE"].ToString();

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

                if (ViewState["HOSP_TYPE"].ToString().ToLower() == "medical college hospital")
                {
                    ViewState["DESG_TYPE"] = "UMD";
                }
                else
                {
                    ViewState["DESG_TYPE"] = "UOD";
                }
                status = dr["CURRENT_STATUS"].ToString().Trim();
                //if (status.Equals("SUBMITTED", StringComparison.OrdinalIgnoreCase))
                // if (status.Equals("SUBMITTED", StringComparison.OrdinalIgnoreCase) || status.Equals("UPGRADE", StringComparison.OrdinalIgnoreCase) || status.Equals("INFO SUBMITTED", StringComparison.OrdinalIgnoreCase))
                if (!string.IsNullOrEmpty(status) && (status != "DRAFT"))
                {
                    ControlHelper.DisableControls(Page.Controls);
                }
                if (userRole.Contains("DVC") || userRole.Contains("SVC"))
                {
                    ControlHelper.DisableControls(Page.Controls);
                }
            }
        }
        catch (Exception ex)
        {
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
        }          
    }

    public void GetCurrentStatus(String strRefId, string strHid)
    {
        objInfrastructureDetails = new HEM_Model();
        try
        {
            objInfrastructureDetails.GetCurrentStatus(strRefId, strHid);
        }
        catch (Exception Ex)
        {
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + Ex.Message);
            appErr.Err_Log_Write("There seems to be an HttpException. Please inform the IT Team. -> Error : " + Ex.ToString());
            //throw Ex;
        }
    }

    public Boolean ValidateInfraFacilities()
    {
        Boolean Validate = true;
        try
        {
            objInfrastructureDetails = new HEM_Model();
            string specialCharError = objInfrastructureDetails.SpecialCharacterErrorMsg();
           
            if (ViewState["REFNO"] == null || ViewState["REFNO"].ToString().Length < 2)
            {
                //divmessage.Attributes.Add("class", "alert alert-danger");
                ShowMessage_DOM("", "", "", "Please Insert Hospital Empanelment Request First.");
                //LblInfrafacilities.Text = "Please Insert Hospital Empanelment Request First.";
                return false;
            }

            if (Convert.ToString(ViewState["PROVIDER_TYPE"]) == "H" || Convert.ToString(ViewState["PROVIDER_TYPE"]) == "A")
            {
                bool functionaryFlag = false;
                foreach (GridViewRow row in GVcategoryDetails.Rows)
                {
                    TextBox TxtFunct = ((TextBox)row.FindControl("TxtTotalBeds"));
                    if (TxtFunct.Text.Trim().Length > 0)
                    {
                        functionaryFlag = true;
                        break;
                    }
                }
                if (functionaryFlag == false)
                {
                    //divmessage.Attributes.Add("class", "alert alert-danger");
                    ShowMessage_DOM("", "", "Please Select Minimum One  Ward/Room.", "");
                    //LblInfrafacilities.Text = "Please Select Minimum One  Ward/Room.";
                    return false;
                }
            }


            foreach (GridViewRow row in GVcategoryDetails.Rows)
            {
                TextBox TxtFunct = ((TextBox)row.FindControl("TxtTotalBeds"));
                TextBox TxtCostPerBed = ((TextBox)row.FindControl("TxtCostPerBed"));

                if (TxtFunct.Text.Trim().Length > 0)
                {
                    if (!objInfrastructureDetails.checkSpecialChar(TxtFunct.Text.Trim()))
                    {
                        //divmessage.Attributes.Add("class", "alert alert-danger"); 
                        //LblInfrafacilities.Text = "Total Beds should be numeric.";
                        ShowMessage_DOM("", "", "Total Beds should be numeric.", "");
                        return false;
                    }
                }
                if (TxtCostPerBed.Text.Trim().Length > 0)
                {
                    if (!objInfrastructureDetails.checkSpecialChar(TxtCostPerBed.Text.Trim()))
                    {
                        //divmessage.Attributes.Add("class", "alert alert-danger"); 
                       // LblInfrafacilities.Text = "Cost per Bed should be numeric.";
                        ShowMessage_DOM("", "", "Cost per Bed should be numeric.", "");
                        return false;
                    }
                }

            }

            GridView[] gvViews = new GridView[] { GV_Radiologist, GV_Pathologist, GV_Sonologist, GV_DMO, GV_NursingStaff, GV_OtherTech, GV_Ambulance };
            string[] gvViewsText = new string[] { " Radiologist", "Pathologist", "Sonologist", "Duty Medical Officier", "Nursing Staff", "Other Technicians (ECHO, USG, X-ray etc,.)", "Ambulance Paramedics" };
            for (int i = 0; i < gvViews.Length; i++)
            {
                int gViewsRow = 1;
                foreach (GridViewRow row in gvViews[i].Rows)
                {
                    TextBox TxtName = ((TextBox)row.FindControl("txtName"));
                    TextBox TxtRegNo = ((TextBox)row.FindControl("txtRegNo"));
                    TextBox TxtQuali = ((TextBox)row.FindControl("txtQualification"));
                    TextBox TxtOtherHosp = ((TextBox)row.FindControl("txtOtherHosp"));

                    if (TxtName.Text.Trim().Length > 0)
                    {
                        if (!objInfrastructureDetails.checkSpecialChar(TxtName.Text.Trim()))
                        {
                            //divmessage.Attributes.Add("class", "alert alert-danger"); 
                           // LblInfrafacilities.Text = specialCharError + " in Name" + gViewsRow + gvViewsText[i] + ".";
                            ShowMessage_DOM("", "", specialCharError + " in Name" + gViewsRow + gvViewsText[i] + ".", "");
                            return false;
                        }
                    }

                    if (TxtRegNo.Text.Trim().Length > 0)
                    {
                        if (!objInfrastructureDetails.checkSpecialChar(TxtRegNo.Text.Trim()))
                        {
                            //divmessage.Attributes.Add("class", "alert alert-danger"); 
                           // LblInfrafacilities.Text = specialCharError + " in RegNo" + gViewsRow + gvViewsText[i] + ".";
                            ShowMessage_DOM("", "", specialCharError + " in RegNo" + gViewsRow + gvViewsText[i] + ".", "");
                            return false;
                        }
                    }

                    if (TxtQuali.Text.Trim().Length > 0)
                    {
                        if (!objInfrastructureDetails.checkSpecialChar(TxtQuali.Text.Trim()))
                        {
                            //divmessage.Attributes.Add("class", "alert alert-danger");
                            ShowMessage_DOM("", "", specialCharError + " in Qualification" + gViewsRow + gvViewsText[i] + ".", "");
                           // LblInfrafacilities.Text = specialCharError + " in Qualification" + gViewsRow + gvViewsText[i] + ".";
                            return false;
                        }
                    }

                    if (TxtOtherHosp.Text.Trim().Length > 0)
                    {
                        if (!objInfrastructureDetails.checkSpecialChar(TxtOtherHosp.Text.Trim()))
                        {
                            //divmessage.Attributes.Add("class", "alert alert-danger");
                            ShowMessage_DOM("", "", specialCharError + " in other practicing hospitals" + gViewsRow + gvViewsText[i] + ".", "");
                            //LblInfrafacilities.Text = specialCharError + " in other practicing hospitals" + gViewsRow + gvViewsText[i] + ".";
                            return false;
                        }
                    }

                    gViewsRow++;
                }
            }

            if (ValidateGridViewFiles("EGIDF", GV_Radiologist) == false)
            {
                return false;
            }
            if (ValidateGridViewFiles("EGIDF", GV_Pathologist) == false)
            {
                return false;
            }
            if (ValidateGridViewFiles("EGIDF", GV_Sonologist) == false)
            {
                return false;
            }
            if (ValidateGridViewFiles("EGIDF", GV_DMO) == false)
            {
                return false;
            }
            if (ValidateGridViewFiles("EGIDF", GV_NursingStaff) == false)
            {
                return false;
            }
            if (ValidateGridViewFiles("EGIDF", GV_OtherTech) == false)
            {
                return false;
            }
            if (ValidateGridViewFiles("EGIDF", GV_Ambulance) == false)
            {
                return false;
            }

            //Autism
            if (ValidateGridViewFiles("EGIDF", GVA_OccupationalTherapy) == false)
            {
                return false;
            }
            if (ValidateGridViewFiles("EGIDF", GVA_SpeechLanguageTherapy) == false)
            {
                return false;
            }
            if (ValidateGridViewFiles("EGIDF", GVA_DevelopmentalTherapy) == false)
            {
                return false;
            }
            if (ValidateGridViewFiles("EGIDF", GVA_PsychologicalServices) == false)
            {
                return false;
            }
            if (ValidateGridViewFiles("EGIDF", GVA_Physiotherapy) == false)
            {
                return false;
            }
            if (ValidateGridViewFiles("EGIDF", GVA_OtherTherapies) == false)
            {
                return false;
            }
            if (ValidateGridViewFiles("EGIDF", GVA_OtherSpecialists) == false)
            {
                return false;
            }
            if (ValidateGridViewFiles("EGIDF", GVA_AdditionalFacilities) == false)
            {
                return false;
            }
           
        }
        catch (Exception ex)
        {
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
        }
        return Validate;
    }

    protected void BtnInfraFacilities_Click(object sender, EventArgs e)
    {
        string strCurrentStatus = string.Empty;
        string strBasicDiag = "";
        String strTimeFrom = "";
        string strTimeTo = "";

        string strRefNo = Convert.ToString(ViewState["REFNO"]);
        string strHid = Convert.ToString(ViewState["HID"]);
        string strSpeciality = Convert.ToString(ViewState["SpecInfra"]);

        string[] ArrEquiFileName = null;
        string[] ArrFileName = null;
        string[] ArrCritical = null;

        try
        {
            if (ValidateInfraFacilities())
            {
                string cachkey = "EmpanelProviderStatus_" + strRefNo + "_" + strHid;
                if (Cache[cachkey] == null)
                {
                    GetCurrentStatus(strRefNo, strHid);
                }

                strCurrentStatus = (String)Cache[cachkey];
                strCurrentStatus = strCurrentStatus.Replace("\\", "").Trim('"');


                //FileUpload[] ArrEquiFile1 = new FileUpload[5] { FilePathology, FileECG, FileXRay, FileAdvanceDiagDoc, FileTieUpMoU };
                FileUpload[] ArrEquiFile = null;
                //FileUpload[] ArrCritiFile = null;
                //FileUpload[] ArrFile = null;

                int hid = 0;

                DataTable dtCategories = null;
                DataTable dtCritical = null;
                DataTable dtEquipment = null;

                objHelperDateUI = new HelperDateUI();
                objInfrastructureDetails = new HEM_Model();

                //-----------------------------Categories wise Bed Infrastructure--------------------
                dtCategories = new DataTable();
                dtCategories.Columns.Add("CATEGORYID");
                dtCategories.Columns.Add("AVAILABLE");
                dtCategories.Columns.Add("TOTAL_BEDS");
                dtCategories.Columns.Add("COST_PER_BED");
                dtCategories.Columns.Add("NO_BEDS_FEMALE");
                dtCategories.Columns.Add("NO_BEDS_MALE");
                dtCategories.Columns.Add("EQUIPMENTS");
                dtCategories.Columns.Add("EQUPMENT_PHOTO_FILE");

                //-----------------------------Critical Facilities Details ---------------------------
                dtCritical = new DataTable();
                dtCritical.Columns.Add("CRITICAL_FACILITIESID");
                dtCritical.Columns.Add("AVAILABLE");
                dtCritical.Columns.Add("TWENTY4BY7");
                dtCritical.Columns.Add("WORKING_HOURS_FROM");
                dtCritical.Columns.Add("WORKING_HOURS_TO");
                dtCritical.Columns.Add("IS_INHOUSE");
                dtCritical.Columns.Add("UPLOAD_AFFIDAVIT_FILE");

                //-------------------------------Equipment Details ---------------------------------------
                dtEquipment = new DataTable();
                dtEquipment.Columns.Add("EQUIPMENT_TYPEID");
                dtEquipment.Columns.Add("NO_EQUIPMENTS");
                dtEquipment.Columns.Add("EQUIPMENT_MODELS");
                dtEquipment.Columns.Add("UPLOAD_FILE");

                HospitalEmpanelmentDataBO_v1 objHospitalEmpanelmentDataBO = new HospitalEmpanelmentDataBO_v1();
                if (int.TryParse(ViewState["HID"].ToString(), out hid))
                {
                }
                objHospitalEmpanelmentDataBO.REFNO = strRefNo;
                objHospitalEmpanelmentDataBO.HID = Convert.ToInt64(strHid);
                List<Categories> lstCategories = new List<Categories>();
                foreach (GridViewRow row in GVcategoryDetails.Rows)
                {
                    TextBox TxtTotBeds = ((TextBox)row.FindControl("TxtTotalBeds"));
                    TextBox TxtCostPerBed = ((TextBox)row.FindControl("TxtCostPerBed"));
                    TextBox TxtFemaleBeds = ((TextBox)row.FindControl("TxtBedsFemale"));
                    TextBox TxtMaleBeds = ((TextBox)row.FindControl("TxtBedsMale"));
                    TextBox TxtEquip = ((TextBox)row.FindControl("TxtEquipments"));
                    FileUpload FileEquip = ((FileUpload)row.FindControl("File_GVCategory"));
                    Label lblGVCategory = ((Label)row.FindControl("LblGVCategory"));
                    ArrEquiFile = new FileUpload[1] { FileEquip };

                    DataRow dr = dtCategories.NewRow();
                    Categories categories = new Categories();
                    //dr["CATEGORYID"] = GVcategoryDetails.DataKeys[row.RowIndex].Value.ToString();
                    //dr["AVAILABLE"] = "1";

                    //if (TxtTotBeds.Text.Trim().Length > 0)
                    //    dr["TOTAL_BEDS"] = Convert.ToInt32(TxtTotBeds.Text.Trim());
                    //else
                    //    dr["TOTAL_BEDS"] = "0";

                    //if (TxtFemaleBeds.Text.Trim().Length > 0)
                    //    dr["NO_BEDS_FEMALE"] = TxtFemaleBeds.Text.Trim();
                    //else
                    //    dr["NO_BEDS_FEMALE"] = "0";

                    //if (TxtMaleBeds.Text.Trim().Length > 0)
                    //    dr["NO_BEDS_MALE"] = TxtMaleBeds.Text.Trim();
                    //else
                    //    dr["NO_BEDS_MALE"] = "0";
                    //dr["EQUIPMENTS"] = TxtEquip.Text.Trim();

                    //dr["EQUPMENT_PHOTO_FILE"] = "";

                    //dtCategories.Rows.Add(dr);
                    categories.Categoryid = GVcategoryDetails.DataKeys[row.RowIndex].Value.ToString();
                    categories.Available = "1";
                    if (TxtTotBeds.Text.Trim().Length > 0)
                        categories.Total_Beds = TxtTotBeds.Text.Trim();
                    else
                        categories.Total_Beds = "0";

                    decimal costPerBed = 0;
                    if (!string.IsNullOrWhiteSpace(TxtCostPerBed.Text) && decimal.TryParse(TxtCostPerBed.Text.Trim(), out costPerBed))
                    {
                        categories.Cost_per_Bed = costPerBed;
                    }
                    else
                    {
                        categories.Cost_per_Bed = 0;
                    }

                    if (TxtFemaleBeds.Text.Trim().Length > 0)
                        categories.No_Beds_Female = TxtFemaleBeds.Text.Trim();
                    else
                        categories.No_Beds_Female = "0";

                    if (TxtMaleBeds.Text.Trim().Length > 0)
                        categories.No_Beds_Male = TxtMaleBeds.Text.Trim();
                    else
                        categories.No_Beds_Male = "0";
                    categories.Equipments = TxtEquip.Text.Trim();
                    categories.Equipments_Photo_File = "";
                    lstCategories.Add(categories);



                }


                ///------------------------------------

                DataTable dtDesign = new DataTable();
                dtDesign.Columns.Add("Unit");
                dtDesign.Columns.Add("Designation");
                dtDesign.Columns.Add("Name");
                dtDesign.Columns.Add("RegNo");
                dtDesign.Columns.Add("Qualification");
                dtDesign.Columns.Add("Other_practicing_hospitals");
                dtDesign.Columns.Add("Document");
                List<UnitsAndIcu> lstDesign = new List<UnitsAndIcu>();
                foreach (GridViewRow row in GV_Radiologist.Rows)
                {
                    TextBox TxtName = ((TextBox)row.FindControl("txtName"));
                    TextBox TxtRegNo = ((TextBox)row.FindControl("txtRegNo"));
                    TextBox TxtQuali = ((TextBox)row.FindControl("txtQualification"));
                    TextBox TxtOtherHosp = ((TextBox)row.FindControl("txtOtherHosp"));
                    UnitsAndIcu design = new UnitsAndIcu();
                    if (TxtName.Text.Trim().Length > 0)
                    {
                        DataRow dr = dtDesign.NewRow();
                        //dr["Unit"] = "INFRA";
                        //dr["Designation"] = "Radiologist";
                        //dr["Name"] = TxtName.Text;
                        //dr["RegNo"] = TxtRegNo.Text;
                        //dr["Qualification"] = TxtQuali.Text;
                        //dr["Other_practicing_hospitals"] = TxtOtherHosp.Text;
                        design.Unit = "INFRA";
                        design.Designation = "Radiologist";
                        design.Name = TxtName.Text;
                        design.RegNo = TxtRegNo.Text;
                        design.Qualification = TxtQuali.Text;
                        design.Other_practicing_hospitals = TxtOtherHosp.Text;
                        string[] ArrFileNames = new string[1];
                        string[] ArrLabelNames = new string[1];
                        ArrLabelNames[0] = "FileRadiologist_" + (row.RowIndex + 1);

                        LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
                        FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
                        FileUpload[] files = new FileUpload[1] { file };

                        //ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, strRefNo, strHid);                        
                        if (file != null && file.HasFile)
                        {
                            ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(
                                files,
                                ArrLabelNames,
                                strRefNo,
                                strHid
                            );
                            if (file.PostedFile.FileName.Length > 1)
                            {
                                design.Document = ArrFileNames[0].ToString();
                            }
                            else
                            {
                                design.Document = lblfile.Text;
                            }
                        }
                        else
                        {
                            // Fallback: get file info from UploadedFileList stored in ViewState
                            int rowIndex = row.RowIndex;
                            string gridName = "GV_Radiologist";
                            var uploadedFiles = ViewState["UploadedFiles"] as List<FileUploadDetails>;
                            if (uploadedFiles != null)
                            {
                                var matchingFiles = uploadedFiles.Where(f => f.GridName == gridName && f.RowIndex == rowIndex).ToList();
                                if (matchingFiles.Any() && File.Exists(matchingFiles[0].SavedFilePath))
                                {
                                    ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs_FromTempPath(matchingFiles, ArrLabelNames, strRefNo, strHid);
                                    if (ArrFileNames[0].ToString() != null)
                                    {
                                        design.Document = ArrFileNames[0].ToString();
                                    }
                                    else
                                    {
                                        design.Document = lblfile.Text;
                                    }
                                }
                                else
                                {
                                    design.Document = lblfile.Text;
                                }
                            }
                        }
                        //dtDesign.Rows.Add(dr);
                        lstDesign.Add(design);
                    }
                }
                foreach (GridViewRow row in GV_Pathologist.Rows)
                {
                    TextBox TxtName = ((TextBox)row.FindControl("txtName"));
                    TextBox TxtRegNo = ((TextBox)row.FindControl("txtRegNo"));
                    TextBox TxtQuali = ((TextBox)row.FindControl("txtQualification"));
                    TextBox TxtOtherHosp = ((TextBox)row.FindControl("txtOtherHosp"));
                    UnitsAndIcu design = new UnitsAndIcu();
                    if (TxtName.Text.Trim().Length > 0)
                    {
                        DataRow dr = dtDesign.NewRow();

                        //dr["Unit"] = "INFRA";
                        //dr["Designation"] = "Pathologist";
                        //dr["Name"] = TxtName.Text;
                        //dr["RegNo"] = TxtRegNo.Text;
                        //dr["Qualification"] = TxtQuali.Text;
                        //dr["Other_practicing_hospitals"] = TxtOtherHosp.Text;
                        design.Unit = "INFRA";
                        design.Designation = "Pathologist";
                        design.Name = TxtName.Text;
                        design.RegNo = TxtRegNo.Text;
                        design.Qualification = TxtQuali.Text;
                        design.Other_practicing_hospitals = TxtOtherHosp.Text;

                        string[] ArrFileNames = new string[1];
                        string[] ArrLabelNames = new string[1];
                        ArrLabelNames[0] = "FilePathologist_" + (row.RowIndex + 1);

                        LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
                        FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
                        FileUpload[] files = new FileUpload[1] { file };

                        //ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, strRefNo, strHid);
                        //if (file.PostedFile.FileName.Length > 1)
                        //{
                        //    //dr["Document"] = ArrFileNames[0].ToString();
                        //    design.Document = ArrFileNames[0].ToString();
                        //}
                        //else
                        //{
                        //    //dr["Document"] = lblfile.Text;
                        //    design.Document = lblfile.Text;
                        //}
                        if (file != null && file.HasFile)
                        {
                            ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(
                                files,
                                ArrLabelNames,
                                strRefNo,
                                strHid
                            );
                            if (file.PostedFile.FileName.Length > 1)
                            {
                                design.Document = ArrFileNames[0].ToString();
                            }
                            else
                            {
                                design.Document = lblfile.Text;
                            }
                        }
                        else
                        {
                            // Fallback: get file info from UploadedFileList stored in ViewState
                            int rowIndex = row.RowIndex;
                            string gridName = "GV_Pathologist";
                            var uploadedFiles = ViewState["UploadedFiles"] as List<FileUploadDetails>;
                            if (uploadedFiles != null)
                            {
                                var matchingFiles = uploadedFiles.Where(f => f.GridName == gridName && f.RowIndex == rowIndex).ToList();
                                if (matchingFiles.Any() && File.Exists(matchingFiles[0].SavedFilePath))
                                {
                                    ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs_FromTempPath(matchingFiles, ArrLabelNames, strRefNo, strHid);
                                    if (ArrFileNames[0].ToString() != null)
                                    {
                                        design.Document = ArrFileNames[0].ToString();
                                    }
                                    else
                                    {
                                        design.Document = lblfile.Text;
                                    }
                                }
                                else
                                {
                                    design.Document = lblfile.Text;
                                }
                            }
                        }

                        //dtDesign.Rows.Add(dr);
                        lstDesign.Add(design);
                    }
                }
                foreach (GridViewRow row in GV_Sonologist.Rows)
                {
                    TextBox TxtName = ((TextBox)row.FindControl("txtName"));
                    TextBox TxtRegNo = ((TextBox)row.FindControl("txtRegNo"));
                    TextBox TxtQuali = ((TextBox)row.FindControl("txtQualification"));
                    TextBox TxtOtherHosp = ((TextBox)row.FindControl("txtOtherHosp"));
                    UnitsAndIcu design = new UnitsAndIcu();
                    if (TxtName.Text.Trim().Length > 0)
                    {
                        DataRow dr = dtDesign.NewRow();

                        //dr["Unit"] = "INFRA";
                        //dr["Designation"] = "Sonologist";
                        //dr["Name"] = TxtName.Text;
                        //dr["RegNo"] = TxtRegNo.Text;
                        //dr["Qualification"] = TxtQuali.Text;
                        //dr["Other_practicing_hospitals"] = TxtOtherHosp.Text;
                        design.Unit = "INFRA";
                        design.Designation = "Sonologist";
                        design.Name = TxtName.Text;
                        design.RegNo = TxtRegNo.Text;
                        design.Qualification = TxtQuali.Text;
                        design.Other_practicing_hospitals = TxtOtherHosp.Text;

                        string[] ArrFileNames = new string[1];
                        string[] ArrLabelNames = new string[1];
                        ArrLabelNames[0] = "FileSonologist_" + (row.RowIndex + 1);

                        LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
                        FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
                        FileUpload[] files = new FileUpload[1] { file };

                        //ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, strRefNo, strHid);
                        //if (file.PostedFile.FileName.Length > 1)
                        //{
                        //    //dr["Document"] = ArrFileNames[0].ToString();
                        //    design.Document = ArrFileNames[0].ToString();
                        //}
                        //else
                        //{
                        //    //dr["Document"] = lblfile.Text;
                        //    design.Document = lblfile.Text;
                        //}
                        if (file != null && file.HasFile)
                        {
                            ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(
                                files,
                                ArrLabelNames,
                                strRefNo,
                                strHid
                            );
                            if (file.PostedFile.FileName.Length > 1)
                            {
                                design.Document = ArrFileNames[0].ToString();
                            }
                            else
                            {
                                design.Document = lblfile.Text;
                            }
                        }
                        else
                        {
                            // Fallback: get file info from UploadedFileList stored in ViewState
                            int rowIndex = row.RowIndex;
                            string gridName = "GV_Sonologist";
                            var uploadedFiles = ViewState["UploadedFiles"] as List<FileUploadDetails>;
                            if (uploadedFiles != null)
                            {
                                var matchingFiles = uploadedFiles.Where(f => f.GridName == gridName && f.RowIndex == rowIndex).ToList();
                                if (matchingFiles.Any() && File.Exists(matchingFiles[0].SavedFilePath))
                                {
                                    ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs_FromTempPath(matchingFiles, ArrLabelNames, strRefNo, strHid);
                                    if (ArrFileNames[0].ToString() != null)
                                    {
                                        design.Document = ArrFileNames[0].ToString();
                                    }
                                    else
                                    {
                                        design.Document = lblfile.Text;
                                    }
                                }
                                else
                                {
                                    design.Document = lblfile.Text;
                                }
                            }
                        }

                        //dtDesign.Rows.Add(dr);
                        lstDesign.Add(design);
                    }
                }
                foreach (GridViewRow row in GV_DMO.Rows)
                {
                    TextBox TxtName = ((TextBox)row.FindControl("txtName"));
                    TextBox TxtRegNo = ((TextBox)row.FindControl("txtRegNo"));
                    TextBox TxtQuali = ((TextBox)row.FindControl("txtQualification"));
                    TextBox TxtOtherHosp = ((TextBox)row.FindControl("txtOtherHosp"));

                    if (TxtName.Text.Trim().Length > 0)
                    {
                        UnitsAndIcu design = new UnitsAndIcu();
                        DataRow dr = dtDesign.NewRow();
                        //dr["Unit"] = "INFRA";
                        //dr["Designation"] = "DMO";
                        //dr["Name"] = TxtName.Text;
                        //dr["RegNo"] = TxtRegNo.Text;
                        //dr["Qualification"] = TxtQuali.Text;
                        //dr["Other_practicing_hospitals"] = TxtOtherHosp.Text;
                        design.Unit = "INFRA";
                        design.Designation = "DMO";
                        design.Name = TxtName.Text;
                        design.RegNo = TxtRegNo.Text;
                        design.Qualification = TxtQuali.Text;
                        design.Other_practicing_hospitals = TxtOtherHosp.Text;
                        string[] ArrFileNames = new string[1];
                        string[] ArrLabelNames = new string[1];
                        ArrLabelNames[0] = "FileDMO_" + (row.RowIndex + 1);

                        LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
                        FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
                        FileUpload[] files = new FileUpload[1] { file };

                        //ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, strRefNo, strHid);
                        //if (file.PostedFile.FileName.Length > 1)
                        //{
                        //    //dr["Document"] = ArrFileNames[0].ToString();
                        //    design.Document = ArrFileNames[0].ToString();
                        //}
                        //else
                        //{
                        //    //dr["Document"] = lblfile.Text;
                        //    design.Document = lblfile.Text;
                        //}
                        if (file != null && file.HasFile)
                        {
                            ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(
                                files,
                                ArrLabelNames,
                                strRefNo,
                                strHid
                            );
                            if (file.PostedFile.FileName.Length > 1)
                            {
                                design.Document = ArrFileNames[0].ToString();
                            }
                            else
                            {
                                design.Document = lblfile.Text;
                            }
                        }
                        else
                        {
                            // Fallback: get file info from UploadedFileList stored in ViewState
                            int rowIndex = row.RowIndex;
                            string gridName = "GV_DMO";
                            var uploadedFiles = ViewState["UploadedFiles"] as List<FileUploadDetails>;
                            if (uploadedFiles != null)
                            {
                                var matchingFiles = uploadedFiles.Where(f => f.GridName == gridName && f.RowIndex == rowIndex).ToList();
                                if (matchingFiles.Any() && File.Exists(matchingFiles[0].SavedFilePath))
                                {
                                    ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs_FromTempPath(matchingFiles, ArrLabelNames, strRefNo, strHid);
                                    if (ArrFileNames[0].ToString() != null)
                                    {
                                        design.Document = ArrFileNames[0].ToString();
                                    }
                                    else
                                    {
                                        design.Document = lblfile.Text;
                                    }
                                }
                                else
                                {
                                    design.Document = lblfile.Text;
                                }
                            }
                        }
                        lstDesign.Add(design);
                        //dtDesign.Rows.Add(dr);
                    }
                }
                foreach (GridViewRow row in GV_NursingStaff.Rows)
                {
                    TextBox TxtName = ((TextBox)row.FindControl("txtName"));
                    TextBox TxtRegNo = ((TextBox)row.FindControl("txtRegNo"));
                    TextBox TxtQuali = ((TextBox)row.FindControl("txtQualification"));
                    TextBox TxtOtherHosp = ((TextBox)row.FindControl("txtOtherHosp"));

                    if (TxtName.Text.Trim().Length > 0)
                    {
                        UnitsAndIcu design = new UnitsAndIcu();
                        DataRow dr = dtDesign.NewRow();

                        //dr["Unit"] = "INFRA";
                        //dr["Designation"] = "NursingStaff";
                        //dr["Name"] = TxtName.Text;
                        //dr["RegNo"] = TxtRegNo.Text;
                        //dr["Qualification"] = TxtQuali.Text;
                        //dr["Other_practicing_hospitals"] = TxtOtherHosp.Text;
                        design.Unit = "INFRA";
                        design.Designation = "NursingStaff";
                        design.Name = TxtName.Text;
                        design.RegNo = TxtRegNo.Text;
                        design.Qualification = TxtQuali.Text;
                        design.Other_practicing_hospitals = TxtOtherHosp.Text;
                        string[] ArrFileNames = new string[1];
                        string[] ArrLabelNames = new string[1];
                        ArrLabelNames[0] = "FileNursingStaff_" + (row.RowIndex + 1);

                        LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
                        FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
                        FileUpload[] files = new FileUpload[1] { file };

                        //ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, strRefNo, strHid);
                        //if (file.PostedFile.FileName.Length > 1)
                        //{
                        //    //dr["Document"] = ArrFileNames[0].ToString();
                        //    design.Document = ArrFileNames[0].ToString();
                        //}
                        //else
                        //{
                        //    //dr["Document"] = lblfile.Text;
                        //    design.Document = lblfile.Text;
                        //}
                        if (file != null && file.HasFile)
                        {
                            ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(
                                files,
                                ArrLabelNames,
                                strRefNo,
                                strHid
                            );
                            if (file.PostedFile.FileName.Length > 1)
                            {
                                design.Document = ArrFileNames[0].ToString();
                            }
                            else
                            {
                                design.Document = lblfile.Text;
                            }
                        }
                        else
                        {
                            // Fallback: get file info from UploadedFileList stored in ViewState
                            int rowIndex = row.RowIndex;
                            string gridName = "GV_NursingStaff";
                            var uploadedFiles = ViewState["UploadedFiles"] as List<FileUploadDetails>;
                            if (uploadedFiles != null)
                            {
                                var matchingFiles = uploadedFiles.Where(f => f.GridName == gridName && f.RowIndex == rowIndex).ToList();
                                if (matchingFiles.Any() && File.Exists(matchingFiles[0].SavedFilePath))
                                {
                                    ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs_FromTempPath(matchingFiles, ArrLabelNames, strRefNo, strHid);
                                    if (ArrFileNames[0].ToString() != null)
                                    {
                                        design.Document = ArrFileNames[0].ToString();
                                    }
                                    else
                                    {
                                        design.Document = lblfile.Text;
                                    }
                                }
                                else
                                {
                                    design.Document = lblfile.Text;
                                }
                            }
                        }
                        lstDesign.Add(design);
                        //dtDesign.Rows.Add(dr);
                    }
                }
                foreach (GridViewRow row in GV_OtherTech.Rows)
                {
                    TextBox TxtName = ((TextBox)row.FindControl("txtName"));
                    TextBox TxtRegNo = ((TextBox)row.FindControl("txtRegNo"));
                    TextBox TxtQuali = ((TextBox)row.FindControl("txtQualification"));
                    TextBox TxtOtherHosp = ((TextBox)row.FindControl("txtOtherHosp"));

                    if (TxtName.Text.Trim().Length > 0)
                    {
                        UnitsAndIcu design = new UnitsAndIcu();
                        DataRow dr = dtDesign.NewRow();

                        //dr["Unit"] = "INFRA";
                        //dr["Designation"] = "OtherTech";
                        //dr["Name"] = TxtName.Text;
                        //dr["RegNo"] = TxtRegNo.Text;
                        //dr["Qualification"] = TxtQuali.Text;
                        //dr["Other_practicing_hospitals"] = TxtOtherHosp.Text;
                        design.Unit = "INFRA";
                        design.Designation = "OtherTech";
                        design.Name = TxtName.Text;
                        design.RegNo = TxtRegNo.Text;
                        design.Qualification = TxtQuali.Text;
                        design.Other_practicing_hospitals = TxtOtherHosp.Text;
                        string[] ArrFileNames = new string[1];
                        string[] ArrLabelNames = new string[1];
                        ArrLabelNames[0] = "FileOtherTech_" + (row.RowIndex + 1);

                        LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
                        FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
                        FileUpload[] files = new FileUpload[1] { file };

                        //ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, strRefNo, strHid);
                        //if (file.PostedFile.FileName.Length > 1)
                        //{
                        //    //design.Document = ArrFileNames[0].ToString();
                        //    design.Document = ArrFileNames[0].ToString();
                        //}
                        //else
                        //{
                        //    //design.Document = lblfile.Text;
                        //    design.Document = lblfile.Text;
                        //}
                        if (file != null && file.HasFile)
                        {
                            ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(
                                files,
                                ArrLabelNames,
                                strRefNo,
                                strHid
                            );
                            if (file.PostedFile.FileName.Length > 1)
                            {
                                design.Document = ArrFileNames[0].ToString();
                            }
                            else
                            {
                                design.Document = lblfile.Text;
                            }
                        }
                        else
                        {
                            // Fallback: get file info from UploadedFileList stored in ViewState
                            int rowIndex = row.RowIndex;
                            string gridName = "GV_OtherTech";
                            var uploadedFiles = ViewState["UploadedFiles"] as List<FileUploadDetails>;
                            if (uploadedFiles != null)
                            {
                                var matchingFiles = uploadedFiles.Where(f => f.GridName == gridName && f.RowIndex == rowIndex).ToList();
                                if (matchingFiles.Any() && File.Exists(matchingFiles[0].SavedFilePath))
                                {
                                    ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs_FromTempPath(matchingFiles, ArrLabelNames, strRefNo, strHid);
                                    if (ArrFileNames[0].ToString() != null)
                                    {
                                        design.Document = ArrFileNames[0].ToString();
                                    }
                                    else
                                    {
                                        design.Document = lblfile.Text;
                                    }
                                }
                                else
                                {
                                    design.Document = lblfile.Text;
                                }
                            }
                        }
                        lstDesign.Add(design);
                        //dtDesign.Rows.Add(dr);
                    }
                }
                foreach (GridViewRow row in GV_Ambulance.Rows)
                {
                    TextBox TxtName = ((TextBox)row.FindControl("txtName"));
                    TextBox TxtRegNo = ((TextBox)row.FindControl("txtRegNo"));
                    TextBox TxtQuali = ((TextBox)row.FindControl("txtQualification"));
                    TextBox TxtOtherHosp = ((TextBox)row.FindControl("txtOtherHosp"));


                    if (TxtName.Text.Trim().Length > 0)
                    {
                        UnitsAndIcu design = new UnitsAndIcu();
                        DataRow dr = dtDesign.NewRow();

                        //dr["Unit"] = "INFRA";
                        //dr["Designation"] = "Ambulance";
                        //dr["Name"] = TxtName.Text;
                        //dr["RegNo"] = TxtRegNo.Text;
                        //dr["Qualification"] = TxtQuali.Text;
                        //dr["Other_practicing_hospitals"] = TxtOtherHosp.Text;
                        design.Unit = "INFRA";
                        design.Designation = "Ambulance";
                        design.Name = TxtName.Text;
                        design.RegNo = TxtRegNo.Text;
                        design.Qualification = TxtQuali.Text;
                        design.Other_practicing_hospitals = TxtOtherHosp.Text;
                        string[] ArrFileNames = new string[1];
                        string[] ArrLabelNames = new string[1];
                        ArrLabelNames[0] = "FileAmbulance_" + (row.RowIndex + 1);

                        LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
                        FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
                        FileUpload[] files = new FileUpload[1] { file };

                        //ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, strRefNo, strHid);
                        //if (file.PostedFile.FileName.Length > 1)
                        //{
                        //    //dr["Document"] = ArrFileNames[0].ToString();
                        //    design.Document = ArrFileNames[0].ToString();
                        //}
                        //else
                        //{
                        //    dr["Document"] = lblfile.Text;
                        //    design.Document = lblfile.Text;
                        //}
                        if (file != null && file.HasFile)
                        {
                            ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(
                                files,
                                ArrLabelNames,
                                strRefNo,
                                strHid
                            );
                            if (file.PostedFile.FileName.Length > 1)
                            {
                                design.Document = ArrFileNames[0].ToString();
                            }
                            else
                            {
                                design.Document = lblfile.Text;
                            }
                        }
                        else
                        {
                            // Fallback: get file info from UploadedFileList stored in ViewState
                            int rowIndex = row.RowIndex;
                            string gridName = "GV_Ambulance";
                            var uploadedFiles = ViewState["UploadedFiles"] as List<FileUploadDetails>;
                            if (uploadedFiles != null)
                            {
                                var matchingFiles = uploadedFiles.Where(f => f.GridName == gridName && f.RowIndex == rowIndex).ToList();
                                if (matchingFiles.Any() && File.Exists(matchingFiles[0].SavedFilePath))
                                {
                                    ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs_FromTempPath(matchingFiles, ArrLabelNames, strRefNo, strHid);
                                    if (ArrFileNames[0].ToString() != null)
                                    {
                                        design.Document = ArrFileNames[0].ToString();
                                    }
                                    else
                                    {
                                        design.Document = lblfile.Text;
                                    }
                                }
                                else
                                {
                                    design.Document = lblfile.Text;
                                }
                            }
                        }
                        lstDesign.Add(design);
                        //dtDesign.Rows.Add(dr);
                    }
                }
                foreach (GridViewRow row in GVA_OccupationalTherapy.Rows)
                {
                    TextBox TxtName = ((TextBox)row.FindControl("txtName"));
                    TextBox TxtRegNo = ((TextBox)row.FindControl("txtRegNo"));
                    TextBox TxtQuali = ((TextBox)row.FindControl("txtQualification"));
                    TextBox TxtOtherHosp = ((TextBox)row.FindControl("txtOtherHosp"));


                    if (TxtName.Text.Trim().Length > 0)
                    {
                        UnitsAndIcu design = new UnitsAndIcu();
                        DataRow dr = dtDesign.NewRow();

                        //dr["Unit"] = "INFRA";
                        //dr["Designation"] = "A_OccupationalTherapy";
                        //dr["Name"] = TxtName.Text;
                        //dr["RegNo"] = TxtRegNo.Text;
                        //dr["Qualification"] = TxtQuali.Text;
                        //dr["Other_practicing_hospitals"] = TxtOtherHosp.Text;
                        design.Unit = "INFRA";
                        design.Designation = "A_OccupationalTherapy";
                        design.Name = TxtName.Text;
                        design.RegNo = TxtRegNo.Text;
                        design.Qualification = TxtQuali.Text;
                        design.Other_practicing_hospitals = TxtOtherHosp.Text;
                        string[] ArrFileNames = new string[1];
                        string[] ArrLabelNames = new string[1];
                        ArrLabelNames[0] = "FileA_OccupationalTherapy_" + (row.RowIndex + 1);

                        LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
                        FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
                        FileUpload[] files = new FileUpload[1] { file };

                        //ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, strRefNo, strHid);
                        //if (file.PostedFile.FileName.Length > 1)
                        //{
                        //    //dr["Document"] = ArrFileNames[0].ToString();
                        //    design.Document = ArrFileNames[0].ToString();
                        //}
                        //else
                        //{
                        //    //dr["Document"] = lblfile.Text;
                        //    design.Document = lblfile.Text;
                        //}
                        if (file != null && file.HasFile)
                        {
                            ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(
                                files,
                                ArrLabelNames,
                                strRefNo,
                                strHid
                            );
                            if (file.PostedFile.FileName.Length > 1)
                            {
                                design.Document = ArrFileNames[0].ToString();
                            }
                            else
                            {
                                design.Document = lblfile.Text;
                            }
                        }
                        else
                        {
                            // Fallback: get file info from UploadedFileList stored in ViewState
                            int rowIndex = row.RowIndex;
                            string gridName = "GVA_OccupationalTherapy";
                            var uploadedFiles = ViewState["UploadedFiles"] as List<FileUploadDetails>;
                            if (uploadedFiles != null)
                            {
                                var matchingFiles = uploadedFiles.Where(f => f.GridName == gridName && f.RowIndex == rowIndex).ToList();
                                if (matchingFiles.Any() && File.Exists(matchingFiles[0].SavedFilePath))
                                {
                                    ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs_FromTempPath(matchingFiles, ArrLabelNames, strRefNo, strHid);
                                    if (ArrFileNames[0].ToString() != null)
                                    {
                                        design.Document = ArrFileNames[0].ToString();
                                    }
                                    else
                                    {
                                        design.Document = lblfile.Text;
                                    }
                                }
                                else
                                {
                                    design.Document = lblfile.Text;
                                }
                            }
                        }
                        lstDesign.Add(design);
                        //dtDesign.Rows.Add(dr);
                    }
                }
                foreach (GridViewRow row in GVA_SpeechLanguageTherapy.Rows)
                {
                    TextBox TxtName = ((TextBox)row.FindControl("txtName"));
                    TextBox TxtRegNo = ((TextBox)row.FindControl("txtRegNo"));
                    TextBox TxtQuali = ((TextBox)row.FindControl("txtQualification"));
                    TextBox TxtOtherHosp = ((TextBox)row.FindControl("txtOtherHosp"));


                    if (TxtName.Text.Trim().Length > 0)
                    {
                        DataRow dr = dtDesign.NewRow();
                        UnitsAndIcu design = new UnitsAndIcu();
                        //dr["Unit"] = "INFRA";
                        //dr["Designation"] = "A_SpeechLanguageTherapy";
                        //dr["Name"] = TxtName.Text;
                        //dr["RegNo"] = TxtRegNo.Text;
                        //dr["Qualification"] = TxtQuali.Text;
                        //dr["Other_practicing_hospitals"] = TxtOtherHosp.Text;
                        design.Unit = "INFRA";
                        design.Designation = "A_SpeechLanguageTherapy";
                        design.Name = TxtName.Text;
                        design.RegNo = TxtRegNo.Text;
                        design.Qualification = TxtQuali.Text;
                        design.Other_practicing_hospitals = TxtOtherHosp.Text;
                        string[] ArrFileNames = new string[1];
                        string[] ArrLabelNames = new string[1];
                        ArrLabelNames[0] = "FileA_SpeechLanguageTherapy_" + (row.RowIndex + 1);

                        LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
                        FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
                        FileUpload[] files = new FileUpload[1] { file };

                        //ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, strRefNo, strHid);
                        //if (file.PostedFile.FileName.Length > 1)
                        //{
                        //    //dr["Document"] = ArrFileNames[0].ToString();
                        //    design.Document = ArrFileNames[0].ToString();
                        //}
                        //else
                        //{
                        //    //dr["Document"] = lblfile.Text;
                        //    design.Document = lblfile.Text;
                        //}
                        if (file != null && file.HasFile)
                        {
                            ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(
                                files,
                                ArrLabelNames,
                                strRefNo,
                                strHid
                            );
                            if (file.PostedFile.FileName.Length > 1)
                            {
                                design.Document = ArrFileNames[0].ToString();
                            }
                            else
                            {
                                design.Document = lblfile.Text;
                            }
                        }
                        else
                        {
                            // Fallback: get file info from UploadedFileList stored in ViewState
                            int rowIndex = row.RowIndex;
                            string gridName = "GVA_SpeechLanguageTherapy";
                            var uploadedFiles = ViewState["UploadedFiles"] as List<FileUploadDetails>;
                            if (uploadedFiles != null)
                            {
                                var matchingFiles = uploadedFiles.Where(f => f.GridName == gridName && f.RowIndex == rowIndex).ToList();
                                if (matchingFiles.Any() && File.Exists(matchingFiles[0].SavedFilePath))
                                {
                                    ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs_FromTempPath(matchingFiles, ArrLabelNames, strRefNo, strHid);
                                    if (ArrFileNames[0].ToString() != null)
                                    {
                                        design.Document = ArrFileNames[0].ToString();
                                    }
                                    else
                                    {
                                        design.Document = lblfile.Text;
                                    }
                                }
                                else
                                {
                                    design.Document = lblfile.Text;
                                }
                            }
                        }
                        lstDesign.Add(design);
                        dtDesign.Rows.Add(dr);
                    }
                }
                foreach (GridViewRow row in GVA_DevelopmentalTherapy.Rows)
                {
                    TextBox TxtName = ((TextBox)row.FindControl("txtName"));
                    TextBox TxtRegNo = ((TextBox)row.FindControl("txtRegNo"));
                    TextBox TxtQuali = ((TextBox)row.FindControl("txtQualification"));
                    TextBox TxtOtherHosp = ((TextBox)row.FindControl("txtOtherHosp"));


                    if (TxtName.Text.Trim().Length > 0)
                    {
                        DataRow dr = dtDesign.NewRow();
                        UnitsAndIcu design = new UnitsAndIcu();
                        //dr["Unit"] = "INFRA";
                        //dr["Designation"] = "A_DevelopmentalTherapy";
                        //dr["Name"] = TxtName.Text;
                        //dr["RegNo"] = TxtRegNo.Text;
                        //dr["Qualification"] = TxtQuali.Text;
                        //dr["Other_practicing_hospitals"] = TxtOtherHosp.Text;
                        design.Unit = "INFRA";
                        design.Designation = "A_DevelopmentalTherapy";
                        design.Name = TxtName.Text;
                        design.RegNo = TxtRegNo.Text;
                        design.Qualification = TxtQuali.Text;
                        design.Other_practicing_hospitals = TxtOtherHosp.Text;
                        string[] ArrFileNames = new string[1];
                        string[] ArrLabelNames = new string[1];
                        ArrLabelNames[0] = "FileA_DevelopmentalTherapy_" + (row.RowIndex + 1);

                        LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
                        FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
                        FileUpload[] files = new FileUpload[1] { file };

                        //ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, strRefNo, strHid);
                        //if (file.PostedFile.FileName.Length > 1)
                        //{
                        //    // dr["Document"] = ArrFileNames[0].ToString();
                        //    design.Document = ArrFileNames[0].ToString();
                        //}
                        //else
                        //{
                        //    //dr["Document"] = lblfile.Text;
                        //    design.Document = lblfile.Text;
                        //}
                        if (file != null && file.HasFile)
                        {
                            ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(
                                files,
                                ArrLabelNames,
                                strRefNo,
                                strHid
                            );
                            if (file.PostedFile.FileName.Length > 1)
                            {
                                design.Document = ArrFileNames[0].ToString();
                            }
                            else
                            {
                                design.Document = lblfile.Text;
                            }
                        }
                        else
                        {
                            // Fallback: get file info from UploadedFileList stored in ViewState
                            int rowIndex = row.RowIndex;
                            string gridName = "GVA_DevelopmentalTherapy";
                            var uploadedFiles = ViewState["UploadedFiles"] as List<FileUploadDetails>;
                            if (uploadedFiles != null)
                            {
                                var matchingFiles = uploadedFiles.Where(f => f.GridName == gridName && f.RowIndex == rowIndex).ToList();
                                if (matchingFiles.Any() && File.Exists(matchingFiles[0].SavedFilePath))
                                {
                                    ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs_FromTempPath(matchingFiles, ArrLabelNames, strRefNo, strHid);
                                    if (ArrFileNames[0].ToString() != null)
                                    {
                                        design.Document = ArrFileNames[0].ToString();
                                    }
                                    else
                                    {
                                        design.Document = lblfile.Text;
                                    }
                                }
                                else
                                {
                                    design.Document = lblfile.Text;
                                }
                            }
                        }
                        lstDesign.Add(design);
                        //dtDesign.Rows.Add(dr);
                    }
                }
                foreach (GridViewRow row in GVA_PsychologicalServices.Rows)
                {
                    TextBox TxtName = ((TextBox)row.FindControl("txtName"));
                    TextBox TxtRegNo = ((TextBox)row.FindControl("txtRegNo"));
                    TextBox TxtQuali = ((TextBox)row.FindControl("txtQualification"));
                    TextBox TxtOtherHosp = ((TextBox)row.FindControl("txtOtherHosp"));


                    if (TxtName.Text.Trim().Length > 0)
                    {
                        DataRow dr = dtDesign.NewRow();
                        UnitsAndIcu design = new UnitsAndIcu();
                        //dr["Unit"] = "INFRA";
                        //dr["Designation"] = "A_PsychologicalServices";
                        //dr["Name"] = TxtName.Text;
                        //dr["RegNo"] = TxtRegNo.Text;
                        //dr["Qualification"] = TxtQuali.Text;
                        //dr["Other_practicing_hospitals"] = TxtOtherHosp.Text;
                        design.Unit = "INFRA";
                        design.Designation = "A_PsychologicalServices";
                        design.Name = TxtName.Text;
                        design.RegNo = TxtRegNo.Text;
                        design.Qualification = TxtQuali.Text;
                        design.Other_practicing_hospitals = TxtOtherHosp.Text;
                        string[] ArrFileNames = new string[1];
                        string[] ArrLabelNames = new string[1];
                        ArrLabelNames[0] = "FileA_PsychologicalServices_" + (row.RowIndex + 1);

                        LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
                        FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
                        FileUpload[] files = new FileUpload[1] { file };

                        //ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, strRefNo, strHid);
                        //if (file.PostedFile.FileName.Length > 1)
                        //{
                        //    //dr["Document"] = ArrFileNames[0].ToString();
                        //    design.Document = ArrFileNames[0].ToString();
                        //}
                        //else
                        //{
                        //    //dr["Document"] = lblfile.Text;
                        //    design.Document = lblfile.Text;
                        //}
                        if (file != null && file.HasFile)
                        {
                            ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(
                                files,
                                ArrLabelNames,
                                strRefNo,
                                strHid
                            );
                            if (file.PostedFile.FileName.Length > 1)
                            {
                                design.Document = ArrFileNames[0].ToString();
                            }
                            else
                            {
                                design.Document = lblfile.Text;
                            }
                        }
                        else
                        {
                            // Fallback: get file info from UploadedFileList stored in ViewState
                            int rowIndex = row.RowIndex;
                            string gridName = "GVA_PsychologicalServices";
                            var uploadedFiles = ViewState["UploadedFiles"] as List<FileUploadDetails>;
                            if (uploadedFiles != null)
                            {
                                var matchingFiles = uploadedFiles.Where(f => f.GridName == gridName && f.RowIndex == rowIndex).ToList();
                                if (matchingFiles.Any() && File.Exists(matchingFiles[0].SavedFilePath))
                                {
                                    ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs_FromTempPath(matchingFiles, ArrLabelNames, strRefNo, strHid);
                                    if (ArrFileNames[0].ToString() != null)
                                    {
                                        design.Document = ArrFileNames[0].ToString();
                                    }
                                    else
                                    {
                                        design.Document = lblfile.Text;
                                    }
                                }
                                else
                                {
                                    design.Document = lblfile.Text;
                                }
                            }
                        }
                        lstDesign.Add(design);
                        //dtDesign.Rows.Add(dr);
                    }
                }
                foreach (GridViewRow row in GVA_Physiotherapy.Rows)
                {
                    TextBox TxtName = ((TextBox)row.FindControl("txtName"));
                    TextBox TxtRegNo = ((TextBox)row.FindControl("txtRegNo"));
                    TextBox TxtQuali = ((TextBox)row.FindControl("txtQualification"));
                    TextBox TxtOtherHosp = ((TextBox)row.FindControl("txtOtherHosp"));


                    if (TxtName.Text.Trim().Length > 0)
                    {
                        DataRow dr = dtDesign.NewRow();
                        UnitsAndIcu design = new UnitsAndIcu();
                        //dr["Unit"] = "INFRA";
                        //dr["Designation"] = "A_Physiotherapy";
                        //dr["Name"] = TxtName.Text;
                        //dr["RegNo"] = TxtRegNo.Text;
                        //dr["Qualification"] = TxtQuali.Text;
                        //dr["Other_practicing_hospitals"] = TxtOtherHosp.Text;
                        design.Unit = "INFRA";
                        design.Designation = "A_Physiotherapy";
                        design.Name = TxtName.Text;
                        design.RegNo = TxtRegNo.Text;
                        design.Qualification = TxtQuali.Text;
                        design.Other_practicing_hospitals = TxtOtherHosp.Text;
                        string[] ArrFileNames = new string[1];
                        string[] ArrLabelNames = new string[1];
                        ArrLabelNames[0] = "FileA_Physiotherapy_" + (row.RowIndex + 1);

                        LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
                        FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
                        FileUpload[] files = new FileUpload[1] { file };

                        //ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, strRefNo, strHid);
                        //if (file.PostedFile.FileName.Length > 1)
                        //{
                        //    //dr["Document"] = ArrFileNames[0].ToString();
                        //    design.Document = ArrFileNames[0].ToString();
                        //}
                        //else
                        //{
                        //    //dr["Document"] = lblfile.Text;
                        //    design.Document = lblfile.Text;
                        //}
                        if (file != null && file.HasFile)
                        {
                            ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(
                                files,
                                ArrLabelNames,
                                strRefNo,
                                strHid
                            );
                            if (file.PostedFile.FileName.Length > 1)
                            {
                                design.Document = ArrFileNames[0].ToString();
                            }
                            else
                            {
                                design.Document = lblfile.Text;
                            }
                        }
                        else
                        {
                            // Fallback: get file info from UploadedFileList stored in ViewState
                            int rowIndex = row.RowIndex;
                            string gridName = "GVA_Physiotherapy";
                            var uploadedFiles = ViewState["UploadedFiles"] as List<FileUploadDetails>;
                            if (uploadedFiles != null)
                            {
                                var matchingFiles = uploadedFiles.Where(f => f.GridName == gridName && f.RowIndex == rowIndex).ToList();
                                if (matchingFiles.Any() && File.Exists(matchingFiles[0].SavedFilePath))
                                {
                                    ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs_FromTempPath(matchingFiles, ArrLabelNames, strRefNo, strHid);
                                    if (ArrFileNames[0].ToString() != null)
                                    {
                                        design.Document = ArrFileNames[0].ToString();
                                    }
                                    else
                                    {
                                        design.Document = lblfile.Text;
                                    }
                                }
                                else
                                {
                                    design.Document = lblfile.Text;
                                }
                            }
                        }

                        //dtDesign.Rows.Add(dr);
                        lstDesign.Add(design);
                    }
                }
                foreach (GridViewRow row in GVA_OtherTherapies.Rows)
                {
                    TextBox TxtName = ((TextBox)row.FindControl("txtName"));
                    TextBox TxtRegNo = ((TextBox)row.FindControl("txtRegNo"));
                    TextBox TxtQuali = ((TextBox)row.FindControl("txtQualification"));
                    TextBox TxtOtherHosp = ((TextBox)row.FindControl("txtOtherHosp"));


                    if (TxtName.Text.Trim().Length > 0)
                    {
                        DataRow dr = dtDesign.NewRow();
                        UnitsAndIcu design = new UnitsAndIcu();
                        //dr["Unit"] = "INFRA";

                        //dr["Designation"] = "A_OtherTherapies";
                        //dr["Name"] = TxtName.Text;
                        //dr["RegNo"] = TxtRegNo.Text;
                        //dr["Qualification"] = TxtQuali.Text;
                        //dr["Other_practicing_hospitals"] = TxtOtherHosp.Text;
                        design.Unit = "INFRA";
                        design.Designation = "A_OtherTherapies";
                        design.Name = TxtName.Text;
                        design.RegNo = TxtRegNo.Text;
                        design.Qualification = TxtQuali.Text;
                        design.Other_practicing_hospitals = TxtOtherHosp.Text;
                        string[] ArrFileNames = new string[1];
                        string[] ArrLabelNames = new string[1];
                        ArrLabelNames[0] = "FileA_OtherTherapies_" + (row.RowIndex + 1);

                        LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
                        FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
                        FileUpload[] files = new FileUpload[1] { file };

                        //ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, strRefNo, strHid);
                        //if (file.PostedFile.FileName.Length > 1)
                        //{
                        //    //dr["Document"] = ArrFileNames[0].ToString();
                        //    design.Document = ArrFileNames[0].ToString();
                        //}
                        //else
                        //{
                        //    //dr["Document"] = lblfile.Text;
                        //    design.Document = lblfile.Text;
                        //}
                        if (file != null && file.HasFile)
                        {
                            ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(
                                files,
                                ArrLabelNames,
                                strRefNo,
                                strHid
                            );
                            if (file.PostedFile.FileName.Length > 1)
                            {
                                design.Document = ArrFileNames[0].ToString();
                            }
                            else
                            {
                                design.Document = lblfile.Text;
                            }
                        }
                        else
                        {
                            // Fallback: get file info from UploadedFileList stored in ViewState
                            int rowIndex = row.RowIndex;
                            string gridName = "GVA_OtherTherapies";
                            var uploadedFiles = ViewState["UploadedFiles"] as List<FileUploadDetails>;
                            if (uploadedFiles != null)
                            {
                                var matchingFiles = uploadedFiles.Where(f => f.GridName == gridName && f.RowIndex == rowIndex).ToList();
                                if (matchingFiles.Any() && File.Exists(matchingFiles[0].SavedFilePath))
                                {
                                    ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs_FromTempPath(matchingFiles, ArrLabelNames, strRefNo, strHid);
                                    if (ArrFileNames[0].ToString() != null)
                                    {
                                        design.Document = ArrFileNames[0].ToString();
                                    }
                                    else
                                    {
                                        design.Document = lblfile.Text;
                                    }
                                }
                                else
                                {
                                    design.Document = lblfile.Text;
                                }
                            }
                        }
                        lstDesign.Add(design);
                        //dtDesign.Rows.Add(dr);
                    }
                }
                foreach (GridViewRow row in GVA_OtherSpecialists.Rows)
                {
                    TextBox TxtName = ((TextBox)row.FindControl("txtName"));
                    TextBox TxtRegNo = ((TextBox)row.FindControl("txtRegNo"));
                    TextBox TxtQuali = ((TextBox)row.FindControl("txtQualification"));
                    TextBox TxtOtherHosp = ((TextBox)row.FindControl("txtOtherHosp"));


                    if (TxtName.Text.Trim().Length > 0)
                    {
                        DataRow dr = dtDesign.NewRow();
                        UnitsAndIcu design = new UnitsAndIcu();
                        //dr["Unit"] = "INFRA";
                        //dr["Designation"] = "A_OtherSpecialists";
                        //dr["Name"] = TxtName.Text;
                        //dr["RegNo"] = TxtRegNo.Text;
                        //dr["Qualification"] = TxtQuali.Text;
                        //dr["Other_practicing_hospitals"] = TxtOtherHosp.Text;
                        design.Unit = "INFRA";
                        design.Designation = "A_OtherSpecialists";
                        design.Name = TxtName.Text;
                        design.RegNo = TxtRegNo.Text;
                        design.Qualification = TxtQuali.Text;
                        design.Other_practicing_hospitals = TxtOtherHosp.Text;
                        string[] ArrFileNames = new string[1];
                        string[] ArrLabelNames = new string[1];
                        ArrLabelNames[0] = "FileA_OtherSpecialists_" + (row.RowIndex + 1);

                        LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
                        FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
                        FileUpload[] files = new FileUpload[1] { file };

                        //ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, strRefNo, strHid);
                        //if (file.PostedFile.FileName.Length > 1)
                        //{
                        //    //dr["Document"] = ArrFileNames[0].ToString();
                        //    design.Document = ArrFileNames[0].ToString();
                        //}
                        //else
                        //{
                        //    //dr["Document"] = lblfile.Text;
                        //    design.Document = lblfile.Text;
                        //}
                        if (file != null && file.HasFile)
                        {
                            ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(
                                files,
                                ArrLabelNames,
                                strRefNo,
                                strHid
                            );
                            if (file.PostedFile.FileName.Length > 1)
                            {
                                design.Document = ArrFileNames[0].ToString();
                            }
                            else
                            {
                                design.Document = lblfile.Text;
                            }
                        }
                        else
                        {
                            // Fallback: get file info from UploadedFileList stored in ViewState
                            int rowIndex = row.RowIndex;
                            string gridName = "GVA_OtherSpecialists";
                            var uploadedFiles = ViewState["UploadedFiles"] as List<FileUploadDetails>;
                            if (uploadedFiles != null)
                            {
                                var matchingFiles = uploadedFiles.Where(f => f.GridName == gridName && f.RowIndex == rowIndex).ToList();
                                if (matchingFiles.Any() && File.Exists(matchingFiles[0].SavedFilePath))
                                {
                                    ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs_FromTempPath(matchingFiles, ArrLabelNames, strRefNo, strHid);
                                    if (ArrFileNames[0].ToString() != null)
                                    {
                                        design.Document = ArrFileNames[0].ToString();
                                    }
                                    else
                                    {
                                        design.Document = lblfile.Text;
                                    }
                                }
                                else
                                {
                                    design.Document = lblfile.Text;
                                }
                            }
                        }
                        lstDesign.Add(design);
                        //dtDesign.Rows.Add(dr);
                    }
                }
                foreach (GridViewRow row in GVA_AdditionalFacilities.Rows)
                {
                    TextBox TxtName = ((TextBox)row.FindControl("txtName"));
                    TextBox TxtRegNo = ((TextBox)row.FindControl("txtRegNo"));
                    TextBox TxtQuali = ((TextBox)row.FindControl("txtQualification"));
                    TextBox TxtOtherHosp = ((TextBox)row.FindControl("txtOtherHosp"));


                    if (TxtName.Text.Trim().Length > 0)
                    {
                        DataRow dr = dtDesign.NewRow();
                        UnitsAndIcu design = new UnitsAndIcu();
                        //dr["Unit"] = "INFRA";
                        //dr["Designation"] = "A_AdditionalFacilities";
                        //dr["Name"] = TxtName.Text;
                        //dr["RegNo"] = TxtRegNo.Text;
                        //dr["Qualification"] = TxtQuali.Text;
                        //dr["Other_practicing_hospitals"] = TxtOtherHosp.Text;
                        design.Unit = "INFRA";
                        design.Designation = "A_AdditionalFacilities";
                        design.Name = TxtName.Text;
                        design.RegNo = TxtRegNo.Text;
                        design.Qualification = TxtQuali.Text;
                        design.Other_practicing_hospitals = TxtOtherHosp.Text;
                        string[] ArrFileNames = new string[1];
                        string[] ArrLabelNames = new string[1];
                        ArrLabelNames[0] = "FileA_AdditionalFacilities_" + (row.RowIndex + 1);

                        LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
                        FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
                        FileUpload[] files = new FileUpload[1] { file };

                        //ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, strRefNo, strHid);
                        //if (file.PostedFile.FileName.Length > 1)
                        //{
                        //    //dr["Document"] = ArrFileNames[0].ToString();
                        //    design.Document = ArrFileNames[0].ToString();
                        //}
                        //else
                        //{
                        //    //dr["Document"] = lblfile.Text;
                        //    design.Document = lblfile.Text;
                        //}
                        if (file != null && file.HasFile)
                        {
                            ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(
                                files,
                                ArrLabelNames,
                                strRefNo,
                                strHid
                            );
                            if (file.PostedFile.FileName.Length > 1)
                            {
                                design.Document = ArrFileNames[0].ToString();
                            }
                            else
                            {
                                design.Document = lblfile.Text;
                            }
                        }
                        else
                        {
                            // Fallback: get file info from UploadedFileList stored in ViewState
                            int rowIndex = row.RowIndex;
                            string gridName = "GVA_AdditionalFacilities";
                            var uploadedFiles = ViewState["UploadedFiles"] as List<FileUploadDetails>;
                            if (uploadedFiles != null)
                            {
                                var matchingFiles = uploadedFiles.Where(f => f.GridName == gridName && f.RowIndex == rowIndex).ToList();
                                if (matchingFiles.Any() && File.Exists(matchingFiles[0].SavedFilePath))
                                {
                                    ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs_FromTempPath(matchingFiles, ArrLabelNames, strRefNo, strHid);
                                    if (ArrFileNames[0].ToString() != null)
                                    {
                                        design.Document = ArrFileNames[0].ToString();
                                    }
                                    else
                                    {
                                        design.Document = lblfile.Text;
                                    }
                                }
                                else
                                {
                                    design.Document = lblfile.Text;
                                }
                            }
                        }
                        lstDesign.Add(design);
                        //dtDesign.Rows.Add(dr);
                    }
                }
                List<Critical_Facilities_Details> lstCritical = new List<Critical_Facilities_Details>();
                List<Equipment_Details> lstEquipment = new List<Equipment_Details>();
                GeneralInfrastructureInfo infrastructureInfo = new GeneralInfrastructureInfo();
                infrastructureInfo.lstCategories = lstCategories;
                infrastructureInfo.lstDesigns = lstDesign;
                infrastructureInfo.lstCritical_Facilities_Details = lstCritical;
                infrastructureInfo.lstEquipment_Details = lstEquipment;
                infrastructureInfo.hospitalEmpanelmentDataBO = objHospitalEmpanelmentDataBO;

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
                        DataTable dtTablePast = new DataTable();
                        DataTable dtSpecialists = new DataTable();
                        DataTable dtOtStaff = new DataTable();
                        NewHistoryDetails newHistoryDetails = new NewHistoryDetails();
                        newHistoryDetails.objGeneralInfrastructureData = infrastructureInfo;
                        objInfrastructureDetails.InsertGeneralInfrastructure(infrastructureInfo);
                        //objInfrastructureDetails.Create_NewHistory_Id(newHistoryDetails, dtTableMed, dtTableFunct, dtTableSpec, dtCategories, dtCritical, dtEquipment, dtTablePast, dtSpecialists, dtOtStaff);
                        ViewState["GeneralInfra"] = hidGeneralInfo.Value = strRefNo;
                        //divmessage.Attributes.Add("class", "alert alert-success");
                        string url = "Stage1.aspx?refno=" + strRefNo + "&HID=" + strHid;
                        string encryptedUrl = QueryStringModule.Encrypt(url);
                        encryptedUrl = encryptedUrl + "&page=6";
                        //ClientScript.RegisterStartupScript(GetType(), "Load", "<script type='text/javascript'>window.parent.location.href ='" + encryptedUrl + "';</script>");

                        ShowMessage_DOM("General Infrastructure Details Have Saved For RefNo: " + strRefNo, "", "","", "window.parent.location.href ='" + encryptedUrl + "';");
                        //LblInfrafacilities.Text = "General Infrastructure Details Have Saved For RefNo: " + strRefNo;
                        //ClientScript.RegisterStartupScript(GetType(), "Load", "<script type='text/javascript'>window.parent.location.href ='" + (QueryStringModule.Encrypt("Stage1.aspx?refno=" + ViewState["REFNO"].ToString()) + "&page=6") + "'; </script>");

                        

                    }
                    else
                    {
                        objInfrastructureDetails.InsertGeneralInfrastructure(infrastructureInfo);
                        ViewState["GeneralInfra"] = hidGeneralInfo.Value = strRefNo;
                        //divmessage.Attributes.Add("class", "alert alert-success");
                        string url = "Stage1.aspx?refno=" + strRefNo + "&HID=" + strHid;
                        string encryptedUrl = QueryStringModule.Encrypt(url);
                        encryptedUrl = encryptedUrl + "&page=6";
                        //ClientScript.RegisterStartupScript(GetType(), "Load", "<script type='text/javascript'>window.parent.location.href ='" + encryptedUrl + "';</script>");
                        ShowMessage_DOM("General Infrastructure Details Have Saved For RefNo: " + strRefNo, "", "", "", "window.parent.location.href ='" + encryptedUrl + "';");
                        //LblInfrafacilities.Text = "General Infrastructure Details Have Saved For RefNo: " + strRefNo;
                        //Response.Redirect(QueryStringModule.Encrypt("Stage5.aspx?refno=" + ViewState["REFNO"].ToString()));
                        // ClientScript.RegisterStartupScript(GetType(), "Load", "<script type='text/javascript'>window.parent.location.href ='" + (QueryStringModule.Encrypt("Stage1.aspx?refno=" + ViewState["REFNO"].ToString()) + "&page=6") + "'; </script>");

                        

                    }
                }
            }
        }
        catch (HttpException ex)
        {
            appErr.Err_Log_Write("There seems to be an HttpException. Please inform the IT Team. -> Error : " + ex.ToString());
            ShowMessage_DOM("", "", "", "There seems to be network exception. Please inform the IT team.");
            //divmessage.Attributes.Add("class", "alert alert-danger"); 
            //LblInfrafacilities.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            appErr.Err_Log_Write("There seems to be an HttpException. Please inform the IT Team. -> Error : " + ex.ToString());
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
            //divmessage.Attributes.Add("class", "alert alert-danger"); 
            //LblInfrafacilities.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team.";
        }
    }
    protected void GVcategoryDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                e.Row.Cells[2].Text = ViewState["PROVIDER_TYPE"].ToString() == "A" ? "Square Feet" : "Total Beds";
            }

            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                TextBox TotBeds = (TextBox)e.Row.FindControl("TxtTotalBeds");
                TextBox Costperbed = (TextBox)e.Row.FindControl("TxtCostPerBed");
                TextBox TxtBedsFe = (TextBox)e.Row.FindControl("TxtBedsFemale");
                TextBox TxtBedsMa = (TextBox)e.Row.FindControl("TxtBedsMale");
                TextBox TxtEqui = (TextBox)e.Row.FindControl("TxtEquipments");
                FileUpload File_Categ = (FileUpload)e.Row.FindControl("File_GVCategory");

                //if (status == "SUBMITTED" || status == "UPGRADE" || status == "INFO SUBMITTED")
                if (!string.IsNullOrEmpty(status) && (status != "DRAFT"))
                {
                    if (TotBeds != null)
                        TotBeds.Enabled = false;

                    if (Costperbed != null)
                        Costperbed.Enabled = false;

                    if (TxtBedsFe != null)
                        TxtBedsFe.Enabled = false;

                    if (TxtBedsMa != null)
                        TxtBedsMa.Enabled = false;

                    if (TxtEqui != null)
                        TxtEqui.Enabled = false;

                    if (File_Categ != null)
                    {
                        File_Categ.Enabled = false;
                        File_Categ.Attributes.Add("style", "pointer-events: none; opacity: 0.6; background-color: #eee;");
                        File_Categ.Attributes.Add("onfocus", "this.blur();");
                    }
                }

                TotBeds.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                TotBeds.Attributes.Add("OnPaste", "javascript:return false;");
                Costperbed.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                Costperbed.Attributes.Add("OnPaste", "javascript:return false;");
                TxtBedsFe.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                TxtBedsFe.Attributes.Add("OnPaste", "javascript:return false;");
                TxtBedsMa.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                TxtBedsMa.Attributes.Add("OnPaste", "javascript:return false;");
            }

        }
        catch (HttpException ex)
        {
            appErr.Err_Log_Write("There seems to be an HttpException. Please inform the IT Team. -> Error : " + ex.ToString());
            ShowMessage_DOM("", "", "", "There seems to be network exception. Please inform the IT team.");
            //divmessage.Attributes.Add("class", "alert alert-danger"); 
            //LblInfrafacilities.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            appErr.Err_Log_Write("There seems to be an HttpException. Please inform the IT Team. -> Error : " + ex.ToString());
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
            //divmessage.Attributes.Add("class", "alert alert-danger"); 
            //LblInfrafacilities.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team.";
        }
    }
    protected void GVA_OccupationalTherapy_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                string[] textBoxIds = { "txtName", "txtRegNo", "txtQualification", "txtOtherHosp" };
                if (status == "SUBMITTED")
                {
                    foreach (string id in textBoxIds)
                    {
                        TextBox tb = (TextBox)e.Row.FindControl(id);
                        if (tb != null)
                        {
                            tb.Enabled = false;
                            tb.Attributes.Add("style", "background-color: #f5f5f5;");
                        }
                    }
                    FileUpload fileUpload = (FileUpload)e.Row.FindControl("fbDocument1");
                    if (fileUpload != null)
                    {
                        fileUpload.Enabled = false;
                        fileUpload.Attributes.Add("style", "pointer-events: none; opacity: 0.6; background-color: #eee;");
                        fileUpload.Attributes.Add("onfocus", "this.blur();");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
        }
    }
    protected void GVA_SpeechLanguageTherapy_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                // Disable all TextBox controls
                string[] textBoxIds = { "txtName", "txtRegNo", "txtQualification", "txtOtherHosp" };
                if (status == "SUBMITTED")
                {
                    foreach (string id in textBoxIds)
                    {
                        TextBox tb = (TextBox)e.Row.FindControl(id);
                        if (tb != null)
                        {
                            tb.Enabled = false;
                            tb.Attributes.Add("style", "background-color: #f5f5f5;");
                        }
                    }
                    // Disable the FileUpload control
                    FileUpload fileUpload = (FileUpload)e.Row.FindControl("fbDocument1");
                    if (fileUpload != null)
                    {
                        fileUpload.Enabled = false;
                        fileUpload.Attributes.Add("style", "pointer-events: none; opacity: 0.6; background-color: #eee;");
                        fileUpload.Attributes.Add("onfocus", "this.blur();");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
        }
    }
    protected void GVA_DevelopmentalTherapy_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                // Disable all TextBox controls
                string[] textBoxIds = { "txtName", "txtRegNo", "txtQualification", "txtOtherHosp" };
                if (status == "SUBMITTED")
                {
                    foreach (string id in textBoxIds)
                    {
                        TextBox tb = (TextBox)e.Row.FindControl(id);
                        if (tb != null)
                        {
                            tb.Enabled = false; // Disables the TextBox
                            tb.Attributes.Add("style", "background-color: #f5f5f5;"); // Add style to make it look disabled
                        }
                    }
                    // Disable the FileUpload control
                    FileUpload fileUpload = (FileUpload)e.Row.FindControl("fbDocument1");
                    if (fileUpload != null)
                    {
                        fileUpload.Enabled = false; // Disables the FileUpload
                        fileUpload.Attributes.Add("style", "pointer-events: none; opacity: 0.6; background-color: #eee;"); // Add style for better visibility
                        fileUpload.Attributes.Add("onfocus", "this.blur();"); // Prevent focus on FileUpload
                    }
                }
            }
        }
        catch (Exception ex)
        {
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
        }
    }

    protected void GVA_PsychologicalServices_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                // Disable all TextBoxes
                string[] textBoxIds = { "txtName", "txtRegNo", "txtQualification", "txtOtherHosp" };
                if (status == "SUBMITTED")
                {
                    foreach (string id in textBoxIds)
                    {
                        TextBox tb = (TextBox)e.Row.FindControl(id);
                        if (tb != null)
                        {
                            tb.Enabled = false;
                            tb.Attributes.Add("style", "background-color: #f5f5f5;");
                        }
                    }

                    // Disable the FileUpload control
                    FileUpload fileUpload = (FileUpload)e.Row.FindControl("fbDocument1");
                    if (fileUpload != null)
                    {
                        fileUpload.Enabled = false;
                        fileUpload.Attributes.Add("style", "pointer-events: none; opacity: 0.6; background-color: #eee;");
                        fileUpload.Attributes.Add("onfocus", "this.blur();");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
        }

    }

    protected void GVA_Physiotherapy_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                // Disable all TextBoxes
                string[] textBoxIds = { "txtName", "txtRegNo", "txtQualification", "txtOtherHosp" };
                if (status == "SUBMITTED")
                {
                    foreach (string id in textBoxIds)
                    {
                        TextBox tb = (TextBox)e.Row.FindControl(id);
                        if (tb != null)
                        {
                            tb.Enabled = false;
                            tb.Attributes.Add("style", "background-color: #f5f5f5;");
                        }
                    }

                    // Disable the FileUpload control
                    FileUpload fileUpload = (FileUpload)e.Row.FindControl("fbDocument1");
                    if (fileUpload != null)
                    {
                        fileUpload.Enabled = false;
                        fileUpload.Attributes.Add("style", "pointer-events: none; opacity: 0.6; background-color: #eee;");
                        fileUpload.Attributes.Add("onfocus", "this.blur();");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
        }
       
    }

    protected void GVA_OtherTherapies_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                // Disable TextBoxes
                string[] textBoxIds = { "txtName", "txtRegNo", "txtQualification", "txtOtherHosp" };
                if (status == "SUBMITTED")
                {
                    foreach (string id in textBoxIds)
                    {
                        TextBox tb = (TextBox)e.Row.FindControl(id);
                        if (tb != null)
                        {
                            tb.Enabled = false;
                            tb.Attributes.Add("style", "background-color: #f5f5f5;");
                        }
                    }

                    // Disable FileUpload
                    FileUpload fileUpload = (FileUpload)e.Row.FindControl("fbDocument1");
                    if (fileUpload != null)
                    {
                        fileUpload.Enabled = false;
                        fileUpload.Attributes.Add("style", "pointer-events: none; opacity: 0.6; background-color: #eee;");
                        fileUpload.Attributes.Add("onfocus", "this.blur();");
                    }
                }
            }
        
        }
        catch (Exception ex)
        {
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
        }

    }
    protected void GVA_OtherSpecialists_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                // Disable all TextBoxes in the row
                string[] textBoxIds = { "txtName", "txtRegNo", "txtQualification", "txtOtherHosp" };
                if (status == "SUBMITTED")
                {
                    foreach (string id in textBoxIds)
                    {
                        TextBox tb = (TextBox)e.Row.FindControl(id);
                        if (tb != null)
                        {
                            tb.Enabled = false;
                            tb.Attributes["style"] = "background-color:#f5f5f5;";
                        }
                    }

                    // Disable the FileUpload control
                    FileUpload fileUpload = (FileUpload)e.Row.FindControl("fbDocument1");
                    if (fileUpload != null)
                    {
                        fileUpload.Enabled = false;
                        fileUpload.Attributes["style"] = "pointer-events: none; opacity: 0.6; background-color: #eee;";
                        fileUpload.Attributes["onfocus"] = "this.blur();";
                    }
                }
            }
        }
        catch (Exception ex)
        {
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
        }
       
    }

    protected void GVA_AdditionalFacilities_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                // Disable all relevant TextBoxes
                string[] textBoxIds = { "txtName", "txtRegNo", "txtQualification", "txtOtherHosp" };
                if (status == "SUBMITTED")
                {
                    foreach (string id in textBoxIds)
                    {
                        TextBox tb = (TextBox)e.Row.FindControl(id);
                        if (tb != null)
                        {
                            tb.Enabled = false;
                            tb.Attributes["style"] = "background-color:#f5f5f5;";
                        }
                    }
                    // Disable the FileUpload control
                    FileUpload fileUpload = (FileUpload)e.Row.FindControl("fbDocument1");
                    if (fileUpload != null)
                    {
                        fileUpload.Enabled = false;
                        fileUpload.Attributes["style"] = "pointer-events: none; opacity: 0.6; background-color: #eee;";
                        fileUpload.Attributes["onfocus"] = "this.blur();";
                    }
                }
            }
        }
        catch (Exception ex)
        {
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
        }

    }
    private void SelectCategoriesWiseBedInfrastructure(string REFNO, string HID, string entitytype, string entitycode)
    {
        DataTable dtTable = null;
        try
        {
            objInfrastructureDetails = new HEM_Model();
            dtTable = new DataTable();
            dtTable = objInfrastructureDetails.SelectCategoriesWiseBedInfrastructure(REFNO, HID, entitytype, entitycode); //new
            GVcategoryDetails.DataSource = dtTable;
            GVcategoryDetails.DataBind();


            tr_HospInfraDesignation.Visible = false;
            tr_AutismInfraDesignation.Visible = false;
            if (entitytype.Equals("A"))
            {
                tr_AutismInfraDesignation.Visible = true;
            }
            else
            {
                tr_HospInfraDesignation.Visible = true;
            }

            //Fill Designation Details
            SetInitialRow_ICU();
            DataTable dt = new DataTable();
            dt = objInfrastructureDetails.getInfraDesignation(REFNO, HID, "INFRA", "Radiologist");
            if (dt.Rows.Count > 0)
            {
                string CommandName = "Radiologist";
                ViewState["CurrentTable_" + CommandName] = dt;
                GV_Radiologist.DataSource = dt;
                GV_Radiologist.DataBind();
                SetPreviousData_ICU(CommandName, GV_Radiologist);
            }

            dt = objInfrastructureDetails.getInfraDesignation(REFNO, HID, "INFRA", "Pathologist");
            if (dt.Rows.Count > 0)
            {
                string CommandName = "Pathologist";
                ViewState["CurrentTable_" + CommandName] = dt;
                GV_Pathologist.DataSource = dt;
                GV_Pathologist.DataBind();
                SetPreviousData_ICU(CommandName, GV_Pathologist);
            }

            dt = objInfrastructureDetails.getInfraDesignation(REFNO, HID, "INFRA", "Sonologist");
            if (dt.Rows.Count > 0)
            {
                string CommandName = "Sonologist";
                ViewState["CurrentTable_" + CommandName] = dt;
                GV_Sonologist.DataSource = dt;
                GV_Sonologist.DataBind();
                SetPreviousData_ICU(CommandName, GV_Sonologist);
            }

            dt = objInfrastructureDetails.getInfraDesignation(REFNO, HID, "INFRA", "DMO");
            if (dt.Rows.Count > 0)
            {
                string CommandName = "DMO";
                ViewState["CurrentTable_" + CommandName] = dt;
                GV_DMO.DataSource = dt;
                GV_DMO.DataBind();
                SetPreviousData_ICU(CommandName, GV_DMO);
            }

            dt = objInfrastructureDetails.getInfraDesignation(REFNO, HID, "INFRA", "NursingStaff");
            if (dt.Rows.Count > 0)
            {
                string CommandName = "NursingStaff";
                ViewState["CurrentTable_" + CommandName] = dt;
                GV_NursingStaff.DataSource = dt;
                GV_NursingStaff.DataBind();
                SetPreviousData_ICU(CommandName, GV_NursingStaff);
            }

            dt = objInfrastructureDetails.getInfraDesignation(REFNO, HID, "INFRA", "OtherTech");
            if (dt.Rows.Count > 0)
            {
                string CommandName = "OtherTech";
                ViewState["CurrentTable_" + CommandName] = dt;
                GV_OtherTech.DataSource = dt;
                GV_OtherTech.DataBind();
                SetPreviousData_ICU(CommandName, GV_OtherTech);
            }

            dt = objInfrastructureDetails.getInfraDesignation(REFNO, HID, "INFRA", "Ambulance");
            if (dt.Rows.Count > 0)
            {
                string CommandName = "Ambulance";
                ViewState["CurrentTable_" + CommandName] = dt;
                GV_Ambulance.DataSource = dt;
                GV_Ambulance.DataBind();
                SetPreviousData_ICU(CommandName, GV_Ambulance);
            }

            //Autism
            dt = objInfrastructureDetails.getInfraDesignation(REFNO, HID, "INFRA", "A_OccupationalTherapy");
            if (dt.Rows.Count > 0)
            {
                string CommandName = "A_OccupationalTherapy";
                ViewState["CurrentTable_" + CommandName] = dt;
                GVA_OccupationalTherapy.DataSource = dt;
                GVA_OccupationalTherapy.DataBind();
                SetPreviousData_ICU(CommandName, GVA_OccupationalTherapy);
            }

            dt = objInfrastructureDetails.getInfraDesignation(REFNO, HID, "INFRA", "A_SpeechLanguageTherapy");
            if (dt.Rows.Count > 0)
            {
                string CommandName = "A_SpeechLanguageTherapy";
                ViewState["CurrentTable_" + CommandName] = dt;
                GVA_SpeechLanguageTherapy.DataSource = dt;
                GVA_SpeechLanguageTherapy.DataBind();
                SetPreviousData_ICU(CommandName, GVA_SpeechLanguageTherapy);
            }

            dt = objInfrastructureDetails.getInfraDesignation(REFNO, HID, "INFRA", "A_DevelopmentalTherapy");
            if (dt.Rows.Count > 0)
            {
                string CommandName = "A_DevelopmentalTherapy";
                ViewState["CurrentTable_" + CommandName] = dt;
                GVA_DevelopmentalTherapy.DataSource = dt;
                GVA_DevelopmentalTherapy.DataBind();
                SetPreviousData_ICU(CommandName, GVA_DevelopmentalTherapy);
            }

            dt = objInfrastructureDetails.getInfraDesignation(REFNO, HID, "INFRA", "A_PsychologicalServices");
            if (dt.Rows.Count > 0)
            {
                string CommandName = "A_PsychologicalServices";
                ViewState["CurrentTable_" + CommandName] = dt;
                GVA_PsychologicalServices.DataSource = dt;
                GVA_PsychologicalServices.DataBind();
                SetPreviousData_ICU(CommandName, GVA_PsychologicalServices);
            }

            dt = objInfrastructureDetails.getInfraDesignation(REFNO, HID, "INFRA", "A_Physiotherapy");
            if (dt.Rows.Count > 0)
            {
                string CommandName = "A_Physiotherapy";
                ViewState["CurrentTable_" + CommandName] = dt;
                GVA_Physiotherapy.DataSource = dt;
                GVA_Physiotherapy.DataBind();
                SetPreviousData_ICU(CommandName, GVA_Physiotherapy);
            }

            dt = objInfrastructureDetails.getInfraDesignation(REFNO, HID, "INFRA", "A_OtherTherapies");
            if (dt.Rows.Count > 0)
            {
                string CommandName = "A_OtherTherapies";
                ViewState["CurrentTable_" + CommandName] = dt;
                GVA_OtherTherapies.DataSource = dt;
                GVA_OtherTherapies.DataBind();
                SetPreviousData_ICU(CommandName, GVA_OtherTherapies);
            }

            dt = objInfrastructureDetails.getInfraDesignation(REFNO, HID, "INFRA", "A_OtherSpecialists");
            if (dt.Rows.Count > 0)
            {
                string CommandName = "A_OtherSpecialists";
                ViewState["CurrentTable_" + CommandName] = dt;
                GVA_OtherSpecialists.DataSource = dt;
                GVA_OtherSpecialists.DataBind();
                SetPreviousData_ICU(CommandName, GVA_OtherSpecialists);
            }

            dt = objInfrastructureDetails.getInfraDesignation(REFNO, HID, "INFRA", "A_AdditionalFacilities");
            if (dt.Rows.Count > 0)
            {
                string CommandName = "A_AdditionalFacilities";
                ViewState["CurrentTable_" + CommandName] = dt;
                GVA_AdditionalFacilities.DataSource = dt;
                GVA_AdditionalFacilities.DataBind();
                SetPreviousData_ICU(CommandName, GVA_AdditionalFacilities);
            }

            if (userRole.ToUpper() != "HOSPITAL EMPANELMENT OFFICER")
            {
                ControlHelper.DisableGridViewControls(GVcategoryDetails);
                ControlHelper.DisableGridViewControls(GV_Radiologist);
                ControlHelper.DisableGridViewControls(GV_Pathologist);
                ControlHelper.DisableGridViewControls(GV_Sonologist);
                ControlHelper.DisableGridViewControls(GV_DMO);
                ControlHelper.DisableGridViewControls(GV_NursingStaff);
                ControlHelper.DisableGridViewControls(GV_OtherTech);
                ControlHelper.DisableGridViewControls(GV_Ambulance);

                ControlHelper.DisableGridViewControls(GVA_OccupationalTherapy);
                ControlHelper.DisableGridViewControls(GVA_SpeechLanguageTherapy);
                ControlHelper.DisableGridViewControls(GVA_DevelopmentalTherapy);
                ControlHelper.DisableGridViewControls(GVA_PsychologicalServices);
                ControlHelper.DisableGridViewControls(GVA_Physiotherapy);
                ControlHelper.DisableGridViewControls(GVA_OtherTherapies);
                ControlHelper.DisableGridViewControls(GVA_OtherSpecialists);
                ControlHelper.DisableGridViewControls(GVA_AdditionalFacilities);
            }
            //if (status == "SUBMITTED" || status == "UPGRADE" || status == "INFO SUBMITTED")
            if (!string.IsNullOrEmpty(status) && (status != "DRAFT"))
            {
                ControlHelper.DisableGridViewControls(GVcategoryDetails);
                ControlHelper.DisableGridViewControls(GV_Radiologist);
                ControlHelper.DisableGridViewControls(GV_Pathologist);
                ControlHelper.DisableGridViewControls(GV_Sonologist);
                ControlHelper.DisableGridViewControls(GV_DMO);
                ControlHelper.DisableGridViewControls(GV_NursingStaff);
                ControlHelper.DisableGridViewControls(GV_OtherTech);
                ControlHelper.DisableGridViewControls(GV_Ambulance);

                ControlHelper.DisableGridViewControls(GVA_OccupationalTherapy);
                ControlHelper.DisableGridViewControls(GVA_SpeechLanguageTherapy);
                ControlHelper.DisableGridViewControls(GVA_DevelopmentalTherapy);
                ControlHelper.DisableGridViewControls(GVA_PsychologicalServices);
                ControlHelper.DisableGridViewControls(GVA_Physiotherapy);
                ControlHelper.DisableGridViewControls(GVA_OtherTherapies);
                ControlHelper.DisableGridViewControls(GVA_OtherSpecialists);
                ControlHelper.DisableGridViewControls(GVA_AdditionalFacilities);
            }

        }
        catch (Exception ex)
        {
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
        }
        finally
        {
            if (dtTable != null) dtTable.Dispose();
        }
    }

    //protected void GV_ICU_RowCreated(object sender, GridViewRowEventArgs e)
    //{
    //    if (e.Row.RowType == DataControlRowType.Footer)
    //    {
    //        Button btnUpload = e.Row.Cells[0].FindControl("ButtonAdd") as Button;
    //        ScriptManager.GetCurrent(this).RegisterPostBackControl(btnUpload);
    //    }
    //}

    protected void ButtonAdd_Click(object sender, EventArgs e)
    {
        try
        {
            Button btn = (Button)sender;
            string CommandName = btn.CommandName;

            if (CommandName == "Radiologist")
                AddNewRowToGrid_ICU(CommandName, GV_Radiologist);
            else if (CommandName == "Pathologist")
                AddNewRowToGrid_ICU(CommandName, GV_Pathologist);
            else if (CommandName == "Sonologist")
                AddNewRowToGrid_ICU(CommandName, GV_Sonologist);
            else if (CommandName == "DMO")
                AddNewRowToGrid_ICU(CommandName, GV_DMO);
            else if (CommandName == "NursingStaff")
                AddNewRowToGrid_ICU(CommandName, GV_NursingStaff);
            else if (CommandName == "OtherTech")
                AddNewRowToGrid_ICU(CommandName, GV_OtherTech);
            else if (CommandName == "Ambulance")
                AddNewRowToGrid_ICU(CommandName, GV_Ambulance);
            else if (CommandName == "A_OccupationalTherapy")
                AddNewRowToGrid_ICU(CommandName, GVA_OccupationalTherapy);
            else if (CommandName == "A_SpeechLanguageTherapy")
                AddNewRowToGrid_ICU(CommandName, GVA_SpeechLanguageTherapy);
            else if (CommandName == "A_DevelopmentalTherapy")
                AddNewRowToGrid_ICU(CommandName, GVA_DevelopmentalTherapy);
            else if (CommandName == "A_PsychologicalServices")
                AddNewRowToGrid_ICU(CommandName, GVA_PsychologicalServices);
            else if (CommandName == "A_Physiotherapy")
                AddNewRowToGrid_ICU(CommandName, GVA_Physiotherapy);
            else if (CommandName == "A_OtherTherapies")
                AddNewRowToGrid_ICU(CommandName, GVA_OtherTherapies);
            else if (CommandName == "A_OtherSpecialists")
                AddNewRowToGrid_ICU(CommandName, GVA_OtherSpecialists);
            else if (CommandName == "A_AdditionalFacilities")
                AddNewRowToGrid_ICU(CommandName, GVA_AdditionalFacilities);
        }
        catch (Exception ex)
        {
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
        }

    }


    private void SetInitialRow_ICU()
    {
        try
        {
            DataTable dt = new DataTable();
            DataRow dr = null;
            dt.Columns.Add(new DataColumn("RowNumber", typeof(string)));
            dt.Columns.Add(new DataColumn("Column1", typeof(string)));
            dt.Columns.Add(new DataColumn("Column2", typeof(string)));
            dt.Columns.Add(new DataColumn("Column3", typeof(string)));
            dt.Columns.Add(new DataColumn("Column4", typeof(string)));
            dt.Columns.Add(new DataColumn("Column5", typeof(string)));

            dr = dt.NewRow();
            dr["RowNumber"] = 1;
            dt.Rows.Add(dr);

            //Store the DataTable in ViewState 
            ViewState["CurrentTable_Radiologist"] = dt;
            GV_Radiologist.DataSource = dt;
            GV_Radiologist.DataBind();

            ViewState["CurrentTable_Pathologist"] = dt;
            GV_Pathologist.DataSource = dt;
            GV_Pathologist.DataBind();

            ViewState["CurrentTable_Sonologist"] = dt;
            GV_Sonologist.DataSource = dt;
            GV_Sonologist.DataBind();

            ViewState["CurrentTable_DMO"] = dt;
            GV_DMO.DataSource = dt;
            GV_DMO.DataBind();

            ViewState["CurrentTable_NursingStaff"] = dt;
            GV_NursingStaff.DataSource = dt;
            GV_NursingStaff.DataBind();

            ViewState["CurrentTable_OtherTech"] = dt;
            GV_OtherTech.DataSource = dt;
            GV_OtherTech.DataBind();

            ViewState["CurrentTable_Ambulance"] = dt;
            GV_Ambulance.DataSource = dt;
            GV_Ambulance.DataBind();

            //Autism
            ViewState["CurrentTable_A_OccupationalTherapy"] = dt;
            GVA_OccupationalTherapy.DataSource = dt;
            GVA_OccupationalTherapy.DataBind();

            ViewState["CurrentTable_A_SpeechLanguageTherapy"] = dt;
            GVA_SpeechLanguageTherapy.DataSource = dt;
            GVA_SpeechLanguageTherapy.DataBind();

            ViewState["CurrentTable_A_DevelopmentalTherapy"] = dt;
            GVA_DevelopmentalTherapy.DataSource = dt;
            GVA_DevelopmentalTherapy.DataBind();

            ViewState["CurrentTable_A_PsychologicalServices"] = dt;
            GVA_PsychologicalServices.DataSource = dt;
            GVA_PsychologicalServices.DataBind();

            ViewState["CurrentTable_A_Physiotherapy"] = dt;
            GVA_Physiotherapy.DataSource = dt;
            GVA_Physiotherapy.DataBind();

            ViewState["CurrentTable_A_OtherTherapies"] = dt;
            GVA_OtherTherapies.DataSource = dt;
            GVA_OtherTherapies.DataBind();

            ViewState["CurrentTable_A_OtherSpecialists"] = dt;
            GVA_OtherSpecialists.DataSource = dt;
            GVA_OtherSpecialists.DataBind();

            ViewState["CurrentTable_A_AdditionalFacilities"] = dt;
            GVA_AdditionalFacilities.DataSource = dt;
            GVA_AdditionalFacilities.DataBind();
        }
        catch (Exception ex)
        {
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
        }
        
    }

    private void AddNewRowToGrid_ICU(string CommandName, GridView gv)
    {
        int rowIndex = 0;
        try
        {
            if (ViewState["CurrentTable_" + CommandName] != null)
            {
                DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable_" + CommandName];
                DataRow drCurrentRow = null;
                if (dtCurrentTable.Rows.Count > 0)
                {
                    for (int i = 1; i <= dtCurrentTable.Rows.Count; i++)
                    {
                        //extract the TextBox values 
                        TextBox box1 = (TextBox)gv.Rows[rowIndex].Cells[2].FindControl("txtName");
                        TextBox box2 = (TextBox)gv.Rows[rowIndex].Cells[3].FindControl("txtRegNo");
                        TextBox box3 = (TextBox)gv.Rows[rowIndex].Cells[4].FindControl("txtQualification");
                        TextBox box4 = (TextBox)gv.Rows[rowIndex].Cells[5].FindControl("txtOtherHosp");
                        //TextBox box5 = (TextBox)gv.Rows[rowIndex].Cells[6].FindControl("fbDocument1");

                        drCurrentRow = dtCurrentTable.NewRow();
                        drCurrentRow["RowNumber"] = i + 1;

                        dtCurrentTable.Rows[i - 1]["Column1"] = box1.Text;
                        dtCurrentTable.Rows[i - 1]["Column2"] = box2.Text;
                        dtCurrentTable.Rows[i - 1]["Column3"] = box3.Text;
                        dtCurrentTable.Rows[i - 1]["Column4"] = box4.Text;
                        //dtCurrentTable.Rows[i - 1]["Column5"] = box5.Text;

                        string[] ArrFileNames = new string[1];
                        string[] ArrLabelNames = new string[1];
                        ArrLabelNames[0] = "File" + CommandName + "_" + (rowIndex + 1);

                        LinkButton lblfile = ((LinkButton)gv.Rows[rowIndex].FindControl("lblDocument1"));
                        FileUpload file = ((FileUpload)gv.Rows[rowIndex].FindControl("fbDocument1"));
                        FileUpload[] files = new FileUpload[1] { file };


                        if (ValidateGridViewFiles("EGIDF", gv) == true)
                        {
                            ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, Convert.ToString(ViewState["REFNO"]), Convert.ToString(ViewState["HID"]));
                            if (file.HasFile)
                            {
                                if (file.PostedFile.FileName.Length > 1)
                                {
                                    dtCurrentTable.Rows[i - 1]["Column5"] = ArrFileNames[0].ToString();
                                }
                                else
                                {
                                    dtCurrentTable.Rows[i - 1]["Column5"] = lblfile.Text;
                                }
                            }
                        }
                        else
                        {
                            dtCurrentTable.Rows[i - 1]["Column5"] = lblfile.Text;
                        }

                        //ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, Convert.ToString(ViewState["REFNO"]), Convert.ToString(ViewState["HID"]));
                        //if (file.PostedFile.FileName.Length > 1)
                        //{
                        //    dtCurrentTable.Rows[i - 1]["Column5"] = ArrFileNames[0].ToString();
                        //}
                        //else
                        //{
                        //    dtCurrentTable.Rows[i - 1]["Column5"] = lblfile.Text;
                        //}

                        rowIndex++;
                    }
                    dtCurrentTable.Rows.Add(drCurrentRow);
                    ViewState["CurrentTable_" + CommandName] = dtCurrentTable;

                    gv.DataSource = dtCurrentTable;
                    gv.DataBind();
                }
            }
            else
            {
                Response.Write("ViewState is null");
            }

            //Set Previous Data on Postbacks 
            SetPreviousData_ICU(CommandName, gv);
        }
        catch (Exception ex)
        {
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
        }
        

    }

    private void SetPreviousData_ICU(string CommandName, GridView gv)
    {
        try
        {
            int rowIndex = 0;
            if (ViewState["CurrentTable_" + CommandName] != null)
            {
                DataTable dt = (DataTable)ViewState["CurrentTable_" + CommandName];
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        TextBox box1 = (TextBox)gv.Rows[rowIndex].Cells[2].FindControl("txtName");
                        TextBox box2 = (TextBox)gv.Rows[rowIndex].Cells[3].FindControl("txtRegNo");
                        TextBox box3 = (TextBox)gv.Rows[rowIndex].Cells[4].FindControl("txtQualification");
                        TextBox box4 = (TextBox)gv.Rows[rowIndex].Cells[5].FindControl("txtOtherHosp");
                        //TextBox box5 = (TextBox)gv.Rows[rowIndex].Cells[6].FindControl("fbDocument1");
                        //FileUpload box5 = (FileUpload)gv.Rows[rowIndex].Cells[6].FindControl("fbDocument1");
                        LinkButton box5 = (LinkButton)gv.Rows[rowIndex].Cells[6].FindControl("lblDocument1");

                        box1.Text = dt.Rows[i]["Column1"].ToString();
                        box2.Text = dt.Rows[i]["Column2"].ToString();
                        box3.Text = dt.Rows[i]["Column3"].ToString();
                        box4.Text = dt.Rows[i]["Column4"].ToString();
                        box5.Text = dt.Rows[i]["Column5"].ToString();

                        gv.Rows[rowIndex].Cells[0].Text = (rowIndex + 1).ToString();

                        rowIndex++;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
        }
       
    }

    private void SetRowData_ICU(string CommandName, GridView gv)
    {
        int rowIndex = 0;
        try
        {
            if (ViewState["CurrentTable_" + CommandName] != null)
            {
                DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable_" + CommandName];
                DataRow drCurrentRow = null;
                if (dtCurrentTable.Rows.Count > 0)
                {
                    for (int i = 1; i <= dtCurrentTable.Rows.Count; i++)
                    {
                        TextBox box1 = (TextBox)gv.Rows[rowIndex].Cells[2].FindControl("txtName");
                        TextBox box2 = (TextBox)gv.Rows[rowIndex].Cells[3].FindControl("txtRegNo");
                        TextBox box3 = (TextBox)gv.Rows[rowIndex].Cells[4].FindControl("txtQualification");
                        TextBox box4 = (TextBox)gv.Rows[rowIndex].Cells[5].FindControl("txtOtherHosp");
                        //TextBox box5 = (TextBox)gv.Rows[rowIndex].Cells[6].FindControl("fbDocument1");
                        //FileUpload box5_file = (FileUpload)gv.Rows[rowIndex].Cells[6].FindControl("fbDocument1");
                        LinkButton box5 = (LinkButton)gv.Rows[rowIndex].Cells[6].FindControl("lblDocument1");

                        drCurrentRow = dtCurrentTable.NewRow();
                        drCurrentRow["RowNumber"] = i + 1;
                        dtCurrentTable.Rows[i - 1]["Column1"] = box1.Text;
                        dtCurrentTable.Rows[i - 1]["Column2"] = box2.Text;
                        dtCurrentTable.Rows[i - 1]["Column3"] = box3.Text;
                        dtCurrentTable.Rows[i - 1]["Column4"] = box4.Text;
                        dtCurrentTable.Rows[i - 1]["Column5"] = box5.Text;
                        //dtCurrentTable.Rows[i - 1]["Column5"] = box5;

                        rowIndex++;
                    }

                    ViewState["CurrentTable_" + CommandName] = dtCurrentTable;
                }
            }
            else
            {
                Response.Write("ViewState is null");
            }
        }
        catch (Exception ex)
        {
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
        }
        //SetPreviousData();
    }

    protected void GV_Radiologist_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        string CommandName = "Radiologist";
        try
        {
            GridView gv = GV_Radiologist;
            SetRowData_ICU(CommandName, gv);

            if (ViewState["CurrentTable_" + CommandName] != null)
            {
                DataTable dt = (DataTable)ViewState["CurrentTable_" + CommandName];
                int rowIndex = e.RowIndex;

                if (dt.Rows.Count > 1 && rowIndex < dt.Rows.Count)
                {
                    dt.Rows.RemoveAt(rowIndex);
                    ViewState["CurrentTable_" + CommandName] = dt;
                    gv.DataSource = dt;
                    gv.DataBind();
                    var list = UploadedFileList;
                    var fileToDelete = list.FirstOrDefault(f => f.GridName == gv.ID && f.RowIndex == rowIndex);
                    if (fileToDelete != null)
                    {
                        string filePath = fileToDelete.SavedFilePath;
                        if (!Path.IsPathRooted(filePath))
                            filePath = Server.MapPath(filePath);
                        if (File.Exists(filePath))
                        {
                            try { File.Delete(filePath); } catch { }
                        }
                        list.Remove(fileToDelete);
                    }
                    foreach (var file in list.Where(f => f.GridName == gv.ID && f.RowIndex > rowIndex))
                    {
                        file.RowIndex -= 1;
                    }
                    UploadedFileList = list;
                    SetPreviousData_ICU(CommandName, gv);
                }
            }
            GridViewRow row = GV_Radiologist.Rows[e.RowIndex];
            TextBox txtRegNo = (TextBox)row.FindControl("txtRegNo");
            txtRegNo.Text = string.Empty;
            TextBox txtname = (TextBox)row.FindControl("txtName");
            txtname.Text = string.Empty;
            TextBox txtQualification = (TextBox)row.FindControl("txtQualification");
            txtQualification.Text = string.Empty;
            TextBox txtOtherHosp = (TextBox)row.FindControl("txtOtherHosp");
            txtOtherHosp.Text = string.Empty;
            //FileUpload fbDocument1 = (FileUpload)row.FindControl("fbDocument1");
            //fbDocument1 = string.Empty;
            LinkButton lblDocument1 = (LinkButton)row.FindControl("lblDocument1");
            lblDocument1.Text = string.Empty;
        }
        catch (Exception ex)
        {
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
        }

    }
    protected void GV_Pathologist_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        string CommandName = "Pathologist";
        try
        {
            GridView gv = GV_Pathologist;
            SetRowData_ICU(CommandName, gv);

            if (ViewState["CurrentTable_" + CommandName] != null)
            {
                DataTable dt = (DataTable)ViewState["CurrentTable_" + CommandName];
                int rowIndex = e.RowIndex;

                if (dt.Rows.Count > 1 && rowIndex < dt.Rows.Count)
                {
                    dt.Rows.RemoveAt(rowIndex);
                    ViewState["CurrentTable_" + CommandName] = dt;
                    gv.DataSource = dt;
                    gv.DataBind();
                    var list = UploadedFileList;
                    var fileToDelete = list.FirstOrDefault(f => f.GridName == gv.ID && f.RowIndex == rowIndex);
                    if (fileToDelete != null)
                    {
                        string filePath = fileToDelete.SavedFilePath;
                        if (!Path.IsPathRooted(filePath))
                            filePath = Server.MapPath(filePath);
                        if (File.Exists(filePath))
                        {
                            try { File.Delete(filePath); } catch { }
                        }
                        list.Remove(fileToDelete);
                    }
                    foreach (var file in list.Where(f => f.GridName == gv.ID && f.RowIndex > rowIndex))
                    {
                        file.RowIndex -= 1;
                    }
                    UploadedFileList = list;
                    SetPreviousData_ICU(CommandName, gv);
                }
            }
            GridViewRow row = GV_Pathologist.Rows[e.RowIndex];
            TextBox txtRegNo = (TextBox)row.FindControl("txtRegNo");
            txtRegNo.Text = string.Empty;
            TextBox txtname = (TextBox)row.FindControl("txtName");
            txtname.Text = string.Empty;
            TextBox txtQualification = (TextBox)row.FindControl("txtQualification");
            txtQualification.Text = string.Empty;
            TextBox txtOtherHosp = (TextBox)row.FindControl("txtOtherHosp");
            txtOtherHosp.Text = string.Empty;
            //FileUpload fbDocument1 = (FileUpload)row.FindControl("fbDocument1");
            //fbDocument1 = string.Empty;
            LinkButton lblDocument1 = (LinkButton)row.FindControl("lblDocument1");
            lblDocument1.Text = string.Empty;
        }
        catch (Exception ex)
        {
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
        }

    }

    protected void GV_Sonologist_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        string CommandName = "Sonologist";
        try
        {
            GridView gv = GV_Sonologist;
            SetRowData_ICU(CommandName, gv);

            if (ViewState["CurrentTable_" + CommandName] != null)
            {
                DataTable dt = (DataTable)ViewState["CurrentTable_" + CommandName];
                int rowIndex = e.RowIndex;

                if (dt.Rows.Count > 1 && rowIndex < dt.Rows.Count)
                {
                    dt.Rows.RemoveAt(rowIndex);
                    ViewState["CurrentTable_" + CommandName] = dt;
                    gv.DataSource = dt;
                    gv.DataBind();
                    var list = UploadedFileList;
                    var fileToDelete = list.FirstOrDefault(f => f.GridName == gv.ID && f.RowIndex == rowIndex);
                    if (fileToDelete != null)
                    {
                        string filePath = fileToDelete.SavedFilePath;
                        if (!Path.IsPathRooted(filePath))
                            filePath = Server.MapPath(filePath);
                        if (File.Exists(filePath))
                        {
                            try { File.Delete(filePath); } catch { }
                        }
                        list.Remove(fileToDelete);
                    }
                    foreach (var file in list.Where(f => f.GridName == gv.ID && f.RowIndex > rowIndex))
                    {
                        file.RowIndex -= 1;
                    }
                    UploadedFileList = list;
                    SetPreviousData_ICU(CommandName, gv);
                }
            }
            GridViewRow row = GV_Sonologist.Rows[e.RowIndex];
            TextBox txtRegNo = (TextBox)row.FindControl("txtRegNo");
            txtRegNo.Text = string.Empty;
            TextBox txtname = (TextBox)row.FindControl("txtName");
            txtname.Text = string.Empty;
            TextBox txtQualification = (TextBox)row.FindControl("txtQualification");
            txtQualification.Text = string.Empty;
            TextBox txtOtherHosp = (TextBox)row.FindControl("txtOtherHosp");
            txtOtherHosp.Text = string.Empty;
            //FileUpload fbDocument1 = (FileUpload)row.FindControl("fbDocument1");
            //fbDocument1 = string.Empty;
            LinkButton lblDocument1 = (LinkButton)row.FindControl("lblDocument1");
            lblDocument1.Text = string.Empty;

        }
        catch (Exception ex)
        {
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
        }

    }

    protected void GV_DMO_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        string CommandName = "DMO";
        try
        {
            GridView gv = GV_DMO;
            SetRowData_ICU(CommandName, gv);

            if (ViewState["CurrentTable_" + CommandName] != null)
            {
                DataTable dt = (DataTable)ViewState["CurrentTable_" + CommandName];
                int rowIndex = e.RowIndex;

                if (dt.Rows.Count > 1 && rowIndex < dt.Rows.Count)
                {
                    dt.Rows.RemoveAt(rowIndex);
                    ViewState["CurrentTable_" + CommandName] = dt;
                    gv.DataSource = dt;
                    gv.DataBind();
                    var list = UploadedFileList;
                    var fileToDelete = list.FirstOrDefault(f => f.GridName == gv.ID && f.RowIndex == rowIndex);
                    if (fileToDelete != null)
                    {
                        string filePath = fileToDelete.SavedFilePath;
                        if (!Path.IsPathRooted(filePath))
                            filePath = Server.MapPath(filePath);
                        if (File.Exists(filePath))
                        {
                            try { File.Delete(filePath); } catch { }
                        }
                        list.Remove(fileToDelete);
                    }
                    foreach (var file in list.Where(f => f.GridName == gv.ID && f.RowIndex > rowIndex))
                    {
                        file.RowIndex -= 1;
                    }
                    UploadedFileList = list;
                    SetPreviousData_ICU(CommandName, gv);
                }
            }
            GridViewRow row = GV_DMO.Rows[e.RowIndex];
            TextBox txtRegNo = (TextBox)row.FindControl("txtRegNo");
            txtRegNo.Text = string.Empty;
            TextBox txtname = (TextBox)row.FindControl("txtName");
            txtname.Text = string.Empty;
            TextBox txtQualification = (TextBox)row.FindControl("txtQualification");
            txtQualification.Text = string.Empty;
            TextBox txtOtherHosp = (TextBox)row.FindControl("txtOtherHosp");
            txtOtherHosp.Text = string.Empty;
            //FileUpload fbDocument1 = (FileUpload)row.FindControl("fbDocument1");
            //fbDocument1 = string.Empty;
            LinkButton lblDocument1 = (LinkButton)row.FindControl("lblDocument1");
            lblDocument1.Text = string.Empty;
        }
        catch (Exception ex)
        {
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
        }

    }

    protected void GV_NursingStaff_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        string CommandName = "NursingStaff";
        try
        {
            GridView gv = GV_NursingStaff;
            SetRowData_ICU(CommandName, gv);

            if (ViewState["CurrentTable_" + CommandName] != null)
            {
                DataTable dt = (DataTable)ViewState["CurrentTable_" + CommandName];
                int rowIndex = e.RowIndex;

                if (dt.Rows.Count > 1 && rowIndex < dt.Rows.Count)
                {
                    dt.Rows.RemoveAt(rowIndex);
                    ViewState["CurrentTable_" + CommandName] = dt;
                    gv.DataSource = dt;
                    gv.DataBind();
                    var list = UploadedFileList;
                    var fileToDelete = list.FirstOrDefault(f => f.GridName == gv.ID && f.RowIndex == rowIndex);
                    if (fileToDelete != null)
                    {
                        string filePath = fileToDelete.SavedFilePath;
                        if (!Path.IsPathRooted(filePath))
                            filePath = Server.MapPath(filePath);
                        if (File.Exists(filePath))
                        {
                            try { File.Delete(filePath); } catch { }
                        }
                        list.Remove(fileToDelete);
                    }
                    foreach (var file in list.Where(f => f.GridName == gv.ID && f.RowIndex > rowIndex))
                    {
                        file.RowIndex -= 1;
                    }
                    UploadedFileList = list;
                    SetPreviousData_ICU(CommandName, gv);
                }
            }
            GridViewRow row = GV_NursingStaff.Rows[e.RowIndex];
            TextBox txtRegNo = (TextBox)row.FindControl("txtRegNo");
            txtRegNo.Text = string.Empty;
            TextBox txtname = (TextBox)row.FindControl("txtName");
            txtname.Text = string.Empty;
            TextBox txtQualification = (TextBox)row.FindControl("txtQualification");
            txtQualification.Text = string.Empty;
            TextBox txtOtherHosp = (TextBox)row.FindControl("txtOtherHosp");
            txtOtherHosp.Text = string.Empty;
            //FileUpload fbDocument1 = (FileUpload)row.FindControl("fbDocument1");
            //fbDocument1 = string.Empty;
            LinkButton lblDocument1 = (LinkButton)row.FindControl("lblDocument1");
            lblDocument1.Text = string.Empty;
        }
        catch (Exception ex)
        {
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
        }

    }

    protected void GV_OtherTech_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        string CommandName = "OtherTech";
        try
        {
            GridView gv = GV_OtherTech;
            SetRowData_ICU(CommandName, gv);

            if (ViewState["CurrentTable_" + CommandName] != null)
            {
                DataTable dt = (DataTable)ViewState["CurrentTable_" + CommandName];
                int rowIndex = e.RowIndex;

                if (dt.Rows.Count > 1 && rowIndex < dt.Rows.Count)
                {
                    dt.Rows.RemoveAt(rowIndex);
                    ViewState["CurrentTable_" + CommandName] = dt;
                    gv.DataSource = dt;
                    gv.DataBind();
                    var list = UploadedFileList;
                    var fileToDelete = list.FirstOrDefault(f => f.GridName == gv.ID && f.RowIndex == rowIndex);
                    if (fileToDelete != null)
                    {
                        string filePath = fileToDelete.SavedFilePath;
                        if (!Path.IsPathRooted(filePath))
                            filePath = Server.MapPath(filePath);
                        if (File.Exists(filePath))
                        {
                            try { File.Delete(filePath); } catch { }
                        }
                        list.Remove(fileToDelete);
                    }
                    foreach (var file in list.Where(f => f.GridName == gv.ID && f.RowIndex > rowIndex))
                    {
                        file.RowIndex -= 1;
                    }
                    UploadedFileList = list;
                    SetPreviousData_ICU(CommandName, gv);
                }
            }
            GridViewRow row = GV_OtherTech.Rows[e.RowIndex];
            TextBox txtRegNo = (TextBox)row.FindControl("txtRegNo");
            txtRegNo.Text = string.Empty;
            TextBox txtname = (TextBox)row.FindControl("txtName");
            txtname.Text = string.Empty;
            TextBox txtQualification = (TextBox)row.FindControl("txtQualification");
            txtQualification.Text = string.Empty;
            TextBox txtOtherHosp = (TextBox)row.FindControl("txtOtherHosp");
            txtOtherHosp.Text = string.Empty;
            //FileUpload fbDocument1 = (FileUpload)row.FindControl("fbDocument1");
            //fbDocument1 = string.Empty;
            LinkButton lblDocument1 = (LinkButton)row.FindControl("lblDocument1");
            lblDocument1.Text = string.Empty;
        }
        catch (Exception ex)
        {
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
        }

    }

    protected void GV_Ambulance_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        string CommandName = "Ambulance";
        try
        {
            GridView gv = GV_Ambulance;
            SetRowData_ICU(CommandName, gv);

            if (ViewState["CurrentTable_" + CommandName] != null)
            {
                DataTable dt = (DataTable)ViewState["CurrentTable_" + CommandName];
                int rowIndex = e.RowIndex;

                if (dt.Rows.Count > 1 && rowIndex < dt.Rows.Count)
                {
                    dt.Rows.RemoveAt(rowIndex);
                    ViewState["CurrentTable_" + CommandName] = dt;
                    gv.DataSource = dt;
                    gv.DataBind();
                    var list = UploadedFileList;
                    var fileToDelete = list.FirstOrDefault(f => f.GridName == gv.ID && f.RowIndex == rowIndex);
                    if (fileToDelete != null)
                    {
                        string filePath = fileToDelete.SavedFilePath;
                        if (!Path.IsPathRooted(filePath))
                            filePath = Server.MapPath(filePath);
                        if (File.Exists(filePath))
                        {
                            try { File.Delete(filePath); } catch { }
                        }
                        list.Remove(fileToDelete);
                    }
                    foreach (var file in list.Where(f => f.GridName == gv.ID && f.RowIndex > rowIndex))
                    {
                        file.RowIndex -= 1;
                    }
                    UploadedFileList = list;
                    SetPreviousData_ICU(CommandName, gv);
                }
            }
            GridViewRow row = GV_Ambulance.Rows[e.RowIndex];
            TextBox txtRegNo = (TextBox)row.FindControl("txtRegNo");
            txtRegNo.Text = string.Empty;
            TextBox txtname = (TextBox)row.FindControl("txtName");
            txtname.Text = string.Empty;
            TextBox txtQualification = (TextBox)row.FindControl("txtQualification");
            txtQualification.Text = string.Empty;
            TextBox txtOtherHosp = (TextBox)row.FindControl("txtOtherHosp");
            txtOtherHosp.Text = string.Empty;
            //FileUpload fbDocument1 = (FileUpload)row.FindControl("fbDocument1");
            //fbDocument1 = string.Empty;
            LinkButton lblDocument1 = (LinkButton)row.FindControl("lblDocument1");
            lblDocument1.Text = string.Empty;
        }
        catch (Exception ex)
        {
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
        }

    }


    protected void btnBack_Click(object sender, EventArgs e)
    {
        string pageUrl = string.Empty;
        try
        {
            if (ViewState["PROVIDER_TYPE"] != null && ViewState["PROVIDER_TYPE"].Equals("A"))
            {
                pageUrl = "Stage6.aspx";
                ClientScript.RegisterStartupScript(GetType(), "Load", "<script type='text/javascript'>window.parent.location.href ='" + (QueryStringModule.Encrypt("Stage1.aspx?refno=" + ViewState["REFNO"].ToString()) + "&page=5") + "'; </script>");
            }
            else
            {
                pageUrl = "StageTest.aspx";
                ClientScript.RegisterStartupScript(GetType(), "Load", "<script type='text/javascript'>window.parent.location.href ='" + (QueryStringModule.Encrypt("Stage1.aspx?refno=" + ViewState["REFNO"].ToString()) + "&page=4") + "'; </script>");
            }
        }
        catch (Exception ex)
        {
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
        }
        
        //Response.Redirect(QueryStringModule.Encrypt(pageUrl + "?refno=" + ViewState["REFNO"].ToString()));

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
          
            foreach (FileUpload File in FileMedicalDoc)
            {
                strFileId = Refno + "_" + Hid + "_";
                SaveLocationDir = ConfigurationManager.AppSettings["EmpanelmentDoc"] + "\\";
                if ((File.PostedFile != null) && (File.PostedFile.ContentLength > 0))
                {
                    //strFilename = File.FileName;
                    //if (strFilename.Contains("&"))
                    //{
                    //    strFilename = strFilename.Replace("&", "_");
                    //}
                    //if (strFilename.Contains(" "))
                    //{
                    //    strFilename = strFilename.Replace(" ", "_");
                    //}
                    //if (strFilename.Contains("'"))
                    //{
                    //    strFilename = strFilename.Replace("'", "_");
                    //}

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

                    FileExt = System.IO.Path.GetExtension(File.PostedFile.FileName);
                    SaveLocationDir = SaveLocationDir + strFilename + FileExt;
                    // SaveLocationDir = SaveLocationDir + strFilename;

                    File.SaveAs(SaveLocationDir);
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
        }
        catch (Exception ex)
        {
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
        }
        return ArrFileNames;
    }
    private string[] ValidateMedicalCareEstablishmentRegistrationDocs_FromTempPath(
    List<FileUploadDetails> fileDetails,
    string[] ArrLabelNames,
    string Refno,
    string Hid)
    {
        int totalFiles = fileDetails.Count;
        string[] ArrFileNames = new string[totalFiles];
        string saveDir = ConfigurationManager.AppSettings["EmpanelmentDoc"] + "\\";
        int count = 0;
        try
        {
            foreach (var file in fileDetails)
            {
                string strFileId = Refno + "_" + Hid + "_";

                // Generate unique timestamp
                string strDate = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss")
                                    .Replace(":", "_")
                                    .Replace(" ", "_");

                strFileId += strDate + "_" + ArrLabelNames[count];
                string fileExt = Path.GetExtension(file.OriginalFileName);
                string finalFileName = strFileId;

                // Truncate filename if too long
                if (finalFileName.Length > 200)
                {
                    finalFileName = finalFileName.Substring(0, 196) + "...";
                }

                string finalPath = Path.Combine(saveDir, finalFileName + fileExt);

                // Save from temp path to final path
                if (File.Exists(file.SavedFilePath))
                {
                    File.Copy(file.SavedFilePath, finalPath, true);
                    ArrFileNames[count] = finalFileName + fileExt;
                    File.Delete(file.SavedFilePath);

                }
                else
                {
                    ArrFileNames[count] = "";
                }

                count++;
            }

        }
        catch (Exception ex)
        {
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
        }
       
        return ArrFileNames;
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
            appErr.Err_Log_Write("There seems to be an HttpException. Please inform the IT Team. -> Error : " + ex.ToString());
            //divmessage.Attributes.Add("class", "alert alert-danger");
            //LblInfrafacilities.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
            ShowMessage_DOM("", "", "", "There seems to be network exception. Please inform the IT team.");
        }
        catch (Exception ex)
        {
            appErr.Err_Log_Write("There seems to be an HttpException. Please inform the IT Team. -> Error : " + ex.ToString());
            //divmessage.Attributes.Add("class", "alert alert-danger");
            //LblInfrafacilities.Text = "There seems to be an Exception." + ex.ToString();
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
        }
    }

    protected void LinkDownload_Click(string Filename)
    {
        string fixedpath = ConfigurationManager.AppSettings["EmpanelmentDoc"] + "\\";
        string buff = Filename.ToString();
        //  int buff1 = GridViewShowUploadedFiles.SelectedIndex;
        string path = fixedpath + buff;
        System.IO.FileInfo file = new System.IO.FileInfo(path);
        try
        {
            if (file.Exists)
            {
                Response.Clear();
                Response.AddHeader("Content-Disposition", "attachment; filename=" + file.Name);
                Response.AddHeader("Content-Length", file.Length.ToString());
                Response.ContentType = "application/octet-stream";
                Response.TransmitFile(file.FullName);
                Response.End();
                //HttpContext.Current.ApplicationInstance.CompleteRequest();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.alert('This file does not exist.');", true);
            }
        }
        catch (Exception ex)
        {
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
        }
       
    }

    public bool ValidateGridViewFiles(string mastertypecode, GridView gv)
    {
        //File Validation
        objInfrastructureDetails = new HEM_Model();

        UnZipFile objUnZipFile = new UnZipFile();
        int upload_filelength = Convert.ToInt32(ConfigurationManager.AppSettings["upload_filelength"]);
        int UploadFileMaxSize = Convert.ToInt32(ConfigurationManager.AppSettings["UploadFile_MaxSize"]);
        int Uploadinmb = ((UploadFileMaxSize / 1024) / 1024);

        string mastertypeEntitycode = Convert.ToString(ViewState["PAYER_CODE"]);
        try
        {
            DataTable dt = objInfrastructureDetails.GetMasterTypeData(mastertypecode, mastertypeEntitycode);
            if (dt.Rows.Count > 0)
            {
                UploadFileMaxSize = Convert.ToInt32(dt.Rows[0]["MASTER_DATA"].ToString());
                Uploadinmb = ((UploadFileMaxSize / 1024) / 1024);
            }

            foreach (GridViewRow row in gv.Rows)
            {
                FileUpload fileDoc = ((FileUpload)row.FindControl("fbDocument1"));
                FileUpload[] FileMedicalDoc = new FileUpload[1] { fileDoc };

                foreach (FileUpload File in FileMedicalDoc)
                {
                    if ((File.PostedFile != null) && (File.PostedFile.ContentLength > 0))
                    {
                        if (File.PostedFile.FileName.Length > upload_filelength)
                        {
                            //divmessage.Attributes.Add("class", "alert alert-danger");
                            ShowMessage_DOM("", "", "The fileName " + File.PostedFile.FileName + " length should be less than or equal to " + upload_filelength + ". Please rename and upload...", "");
                            //LblInfrafacilities.Text = "The fileName " + File.PostedFile.FileName + " length should be less than or equal to " + upload_filelength + ". Please rename and upload...";
                            return false;
                        }
                        if ((File.PostedFile.ContentLength > 0) && (File.PostedFile.ContentLength < UploadFileMaxSize))
                        {
                            //string fileExt = System.IO.Path.GetExtension(File.PostedFile.FileName);
                            if (objUnZipFile.CheckFileExtension(File) == false)
                            {
                                //divmessage.Attributes.Add("class", "alert alert-danger");
                                ShowMessage_DOM("", "", "Only pdf, jpeg, jpg and gif File Format is Allowed.", "");
                               // LblInfrafacilities.Text = "Only pdf, jpeg, jpg and gif File Format is Allowed.";
                                return false;
                            }
                        }
                        else
                        {
                            //divmessage.Attributes.Add("class", "alert alert-danger");
                            ShowMessage_DOM("", "", "File cannot be uploaded...Size should be less than " + Uploadinmb + " MB.", "");
                            //LblInfrafacilities.Text = "File cannot be uploaded...Size should be less than " + Uploadinmb + " MB.";
                            return false;
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
        }     
        return true;
    }

    protected void GVA_OccupationalTherapy_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        string CommandName = "A_OccupationalTherapy";
        try
        {
            GridView gv = GVA_OccupationalTherapy;
            SetRowData_ICU(CommandName, gv);

            if (ViewState["CurrentTable_" + CommandName] != null)
            {
                DataTable dt = (DataTable)ViewState["CurrentTable_" + CommandName];
                int rowIndex = e.RowIndex;

                if (dt.Rows.Count > 1 && rowIndex < dt.Rows.Count)
                {
                    dt.Rows.RemoveAt(rowIndex);
                    ViewState["CurrentTable_" + CommandName] = dt;
                    gv.DataSource = dt;
                    gv.DataBind();
                    var list = UploadedFileList;
                    var fileToDelete = list.FirstOrDefault(f => f.GridName == gv.ID && f.RowIndex == rowIndex);
                    if (fileToDelete != null)
                    {
                        string filePath = fileToDelete.SavedFilePath;
                        if (!Path.IsPathRooted(filePath))
                            filePath = Server.MapPath(filePath);
                        if (File.Exists(filePath))
                        {
                            try { File.Delete(filePath); } catch { }
                        }
                        list.Remove(fileToDelete);
                    }
                    foreach (var file in list.Where(f => f.GridName == gv.ID && f.RowIndex > rowIndex))
                    {
                        file.RowIndex -= 1;
                    }
                    UploadedFileList = list;
                    SetPreviousData_ICU(CommandName, gv);
                }
            }
        }
        catch (Exception ex)
        {
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
        }
       
    }

    protected void GVA_SpeechLanguageTherapy_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        string CommandName = "A_SpeechLanguageTherapy";
        try
        {
            GridView gv = GVA_SpeechLanguageTherapy;
            SetRowData_ICU(CommandName, gv);

            if (ViewState["CurrentTable_" + CommandName] != null)
            {
                DataTable dt = (DataTable)ViewState["CurrentTable_" + CommandName];
                int rowIndex = e.RowIndex;

                if (dt.Rows.Count > 1 && rowIndex < dt.Rows.Count)
                {
                    dt.Rows.RemoveAt(rowIndex);
                    ViewState["CurrentTable_" + CommandName] = dt;
                    gv.DataSource = dt;
                    gv.DataBind();
                    var list = UploadedFileList;
                    var fileToDelete = list.FirstOrDefault(f => f.GridName == gv.ID && f.RowIndex == rowIndex);
                    if (fileToDelete != null)
                    {
                        string filePath = fileToDelete.SavedFilePath;
                        if (!Path.IsPathRooted(filePath))
                            filePath = Server.MapPath(filePath);
                        if (File.Exists(filePath))
                        {
                            try { File.Delete(filePath); } catch { }
                        }
                        list.Remove(fileToDelete);
                    }
                    foreach (var file in list.Where(f => f.GridName == gv.ID && f.RowIndex > rowIndex))
                    {
                        file.RowIndex -= 1;
                    }
                    UploadedFileList = list;
                    SetPreviousData_ICU(CommandName, gv);
                }
            }
        }
        catch (Exception ex)
        {
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
        }
       
    }

    protected void GVA_DevelopmentalTherapy_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        string CommandName = "A_DevelopmentalTherapy";
        try
        {
            GridView gv = GVA_DevelopmentalTherapy;
            SetRowData_ICU(CommandName, gv);

            if (ViewState["CurrentTable_" + CommandName] != null)
            {
                DataTable dt = (DataTable)ViewState["CurrentTable_" + CommandName];
                int rowIndex = e.RowIndex;

                if (dt.Rows.Count > 1 && rowIndex < dt.Rows.Count)
                {
                    dt.Rows.RemoveAt(rowIndex);
                    ViewState["CurrentTable_" + CommandName] = dt;
                    gv.DataSource = dt;
                    gv.DataBind();
                    var list = UploadedFileList;
                    var fileToDelete = list.FirstOrDefault(f => f.GridName == gv.ID && f.RowIndex == rowIndex);
                    if (fileToDelete != null)
                    {
                        string filePath = fileToDelete.SavedFilePath;
                        if (!Path.IsPathRooted(filePath))
                            filePath = Server.MapPath(filePath);
                        if (File.Exists(filePath))
                        {
                            try { File.Delete(filePath); } catch { }
                        }
                        list.Remove(fileToDelete);
                    }
                    foreach (var file in list.Where(f => f.GridName == gv.ID && f.RowIndex > rowIndex))
                    {
                        file.RowIndex -= 1;
                    }
                    UploadedFileList = list;
                    SetPreviousData_ICU(CommandName, gv);
                }
            }
        }
        catch (Exception ex)
        {
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
        }
      
    }

    protected void GVA_PsychologicalServices_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        string CommandName = "A_PsychologicalServices";
        try
        {
            GridView gv = GVA_PsychologicalServices;
            SetRowData_ICU(CommandName, gv);

            if (ViewState["CurrentTable_" + CommandName] != null)
            {
                DataTable dt = (DataTable)ViewState["CurrentTable_" + CommandName];
                int rowIndex = e.RowIndex;

                if (dt.Rows.Count > 1 && rowIndex < dt.Rows.Count)
                {
                    dt.Rows.RemoveAt(rowIndex);
                    ViewState["CurrentTable_" + CommandName] = dt;
                    gv.DataSource = dt;
                    gv.DataBind();
                    var list = UploadedFileList;
                    var fileToDelete = list.FirstOrDefault(f => f.GridName == gv.ID && f.RowIndex == rowIndex);
                    if (fileToDelete != null)
                    {
                        string filePath = fileToDelete.SavedFilePath;
                        if (!Path.IsPathRooted(filePath))
                            filePath = Server.MapPath(filePath);
                        if (File.Exists(filePath))
                        {
                            try { File.Delete(filePath); } catch { }
                        }
                        list.Remove(fileToDelete);
                    }
                    foreach (var file in list.Where(f => f.GridName == gv.ID && f.RowIndex > rowIndex))
                    {
                        file.RowIndex -= 1;
                    }
                    UploadedFileList = list;
                    SetPreviousData_ICU(CommandName, gv);
                }
            }
        }
        catch (Exception ex)
        {
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
        }
       
    }

    protected void GVA_Physiotherapy_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        string CommandName = "A_Physiotherapy";
        try
        {
            GridView gv = GVA_Physiotherapy;
            SetRowData_ICU(CommandName, gv);

            if (ViewState["CurrentTable_" + CommandName] != null)
            {
                DataTable dt = (DataTable)ViewState["CurrentTable_" + CommandName];
                int rowIndex = e.RowIndex;

                if (dt.Rows.Count > 1 && rowIndex < dt.Rows.Count)
                {
                    dt.Rows.RemoveAt(rowIndex);
                    ViewState["CurrentTable_" + CommandName] = dt;
                    gv.DataSource = dt;
                    gv.DataBind();
                    var list = UploadedFileList;
                    var fileToDelete = list.FirstOrDefault(f => f.GridName == gv.ID && f.RowIndex == rowIndex);
                    if (fileToDelete != null)
                    {
                        string filePath = fileToDelete.SavedFilePath;
                        if (!Path.IsPathRooted(filePath))
                            filePath = Server.MapPath(filePath);
                        if (File.Exists(filePath))
                        {
                            try { File.Delete(filePath); } catch { }
                        }
                        list.Remove(fileToDelete);
                    }
                    foreach (var file in list.Where(f => f.GridName == gv.ID && f.RowIndex > rowIndex))
                    {
                        file.RowIndex -= 1;
                    }
                    UploadedFileList = list;
                    SetPreviousData_ICU(CommandName, gv);
                }
            }
        }
        catch (Exception ex)
        {
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
        }
       
    }

    protected void GVA_OtherTherapies_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        string CommandName = "A_OtherTherapies";
        try
        {
            GridView gv = GVA_OtherTherapies;
            SetRowData_ICU(CommandName, gv);

            if (ViewState["CurrentTable_" + CommandName] != null)
            {
                DataTable dt = (DataTable)ViewState["CurrentTable_" + CommandName];
                int rowIndex = e.RowIndex;

                if (dt.Rows.Count > 1 && rowIndex < dt.Rows.Count)
                {
                    dt.Rows.RemoveAt(rowIndex);
                    ViewState["CurrentTable_" + CommandName] = dt;
                    gv.DataSource = dt;
                    gv.DataBind();
                    var list = UploadedFileList;
                    var fileToDelete = list.FirstOrDefault(f => f.GridName == gv.ID && f.RowIndex == rowIndex);
                    if (fileToDelete != null)
                    {
                        string filePath = fileToDelete.SavedFilePath;
                        if (!Path.IsPathRooted(filePath))
                            filePath = Server.MapPath(filePath);
                        if (File.Exists(filePath))
                        {
                            try { File.Delete(filePath); } catch { }
                        }
                        list.Remove(fileToDelete);
                    }
                    foreach (var file in list.Where(f => f.GridName == gv.ID && f.RowIndex > rowIndex))
                    {
                        file.RowIndex -= 1;
                    }
                    UploadedFileList = list;
                    SetPreviousData_ICU(CommandName, gv);
                }
            }
        }
        catch (Exception ex)
        {
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
        }
       
    }

    protected void GVA_OtherSpecialists_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        string CommandName = "A_OtherSpecialists";
        try
        {
            GridView gv = GVA_OtherSpecialists;
            SetRowData_ICU(CommandName, gv);

            if (ViewState["CurrentTable_" + CommandName] != null)
            {
                DataTable dt = (DataTable)ViewState["CurrentTable_" + CommandName];
                int rowIndex = e.RowIndex;

                if (dt.Rows.Count > 1 && rowIndex < dt.Rows.Count)
                {
                    dt.Rows.RemoveAt(rowIndex);
                    ViewState["CurrentTable_" + CommandName] = dt;
                    gv.DataSource = dt;
                    gv.DataBind();
                    var list = UploadedFileList;
                    var fileToDelete = list.FirstOrDefault(f => f.GridName == gv.ID && f.RowIndex == rowIndex);
                    if (fileToDelete != null)
                    {
                        string filePath = fileToDelete.SavedFilePath;
                        if (!Path.IsPathRooted(filePath))
                            filePath = Server.MapPath(filePath);
                        if (File.Exists(filePath))
                        {
                            try { File.Delete(filePath); } catch { }
                        }
                        list.Remove(fileToDelete);
                    }
                    foreach (var file in list.Where(f => f.GridName == gv.ID && f.RowIndex > rowIndex))
                    {
                        file.RowIndex -= 1;
                    }
                    UploadedFileList = list;
                    SetPreviousData_ICU(CommandName, gv);
                }
            }
        }
        catch (Exception ex)
        {
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
        }
       
    }

    protected void GVA_AdditionalFacilities_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        string CommandName = "A_AdditionalFacilities";
        try
        {
            GridView gv = GVA_AdditionalFacilities;
            SetRowData_ICU(CommandName, gv);

            if (ViewState["CurrentTable_" + CommandName] != null)
            {
                DataTable dt = (DataTable)ViewState["CurrentTable_" + CommandName];
                int rowIndex = e.RowIndex;

                if (dt.Rows.Count > 1 && rowIndex < dt.Rows.Count)
                {
                    dt.Rows.RemoveAt(rowIndex);
                    ViewState["CurrentTable_" + CommandName] = dt;
                    gv.DataSource = dt;
                    gv.DataBind();
                    var list = UploadedFileList;
                    var fileToDelete = list.FirstOrDefault(f => f.GridName == gv.ID && f.RowIndex == rowIndex);
                    if (fileToDelete != null)
                    {
                        string filePath = fileToDelete.SavedFilePath;
                        if (!Path.IsPathRooted(filePath))
                            filePath = Server.MapPath(filePath);
                        if (File.Exists(filePath))
                        {
                            try { File.Delete(filePath); } catch { }
                        }
                        list.Remove(fileToDelete);
                    }
                    foreach (var file in list.Where(f => f.GridName == gv.ID && f.RowIndex > rowIndex))
                    {
                        file.RowIndex -= 1;
                    }
                    UploadedFileList = list;
                    SetPreviousData_ICU(CommandName, gv);
                }
            }
        }
        catch (Exception ex)
        {
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
        }
       
    }

    protected void GV_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            userRole = Session["userRole"] != null ? Session["userRole"].ToString() : string.Empty;
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                LinkButton deleteButton = (LinkButton)e.Row.Cells[e.Row.Cells.Count - 1].Controls[0];
                if (userRole.ToUpper() != "HOSPITAL EMPANELMENT OFFICER")
                {
                    if (deleteButton != null && deleteButton.CommandName == "Delete")
                    {
                        deleteButton.Visible = false;
                    }
                }
                else if (!string.IsNullOrEmpty(status) && (status != "DRAFT"))
                {
                    if (deleteButton != null && deleteButton.CommandName == "Delete")
                    {
                        deleteButton.Visible = false;
                    }
                }

                // ====== Add File Binding Logic Below ======
                GridView currentGrid = (GridView)sender;
                string gridName = currentGrid.ID;
                List<FileUploadDetails> uploadedFiles = ViewState["UploadedFiles"] as List<FileUploadDetails>;
                if (uploadedFiles != null)
                {
                    var file = uploadedFiles.FirstOrDefault(f => f.GridName == gridName && f.RowIndex == e.Row.RowIndex);
                    if (file != null)
                    {
                        LinkButton lblFile = (LinkButton)e.Row.FindControl("lblDocument1");
                        if (lblFile != null)
                        {
                            lblFile.Text = file.OriginalFileName;
                            lblFile.CommandArgument = file.SavedFilePath;
                            lblFile.Visible = true;
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
        }
       
    }

    //private void HandleFileUploadData()
    //{
    //    try
    //    {
    //        //List<Categories> lstCategories = new List<Categories>();
    //        //foreach (GridViewRow row in GVcategoryDetails.Rows)
    //        //{
    //        //    TextBox TxtTotBeds = ((TextBox)row.FindControl("TxtTotalBeds"));
    //        //    TextBox TxtCostPerBed = ((TextBox)row.FindControl("TxtCostPerBed"));
    //        //    TextBox TxtFemaleBeds = ((TextBox)row.FindControl("TxtBedsFemale"));
    //        //    TextBox TxtMaleBeds = ((TextBox)row.FindControl("TxtBedsMale"));
    //        //    TextBox TxtEquip = ((TextBox)row.FindControl("TxtEquipments"));
    //        //    FileUpload FileEquip = ((FileUpload)row.FindControl("File_GVCategory"));
    //        //    Label lblGVCategory = ((Label)row.FindControl("LblGVCategory"));
    //        //    ArrEquiFile = new FileUpload[1] { FileEquip };

    //        //    DataRow dr = dtCategories.NewRow();
    //        //    Categories categories = new Categories();
    //        //    //dr["CATEGORYID"] = GVcategoryDetails.DataKeys[row.RowIndex].Value.ToString();
    //        //    //dr["AVAILABLE"] = "1";

    //        //    //if (TxtTotBeds.Text.Trim().Length > 0)
    //        //    //    dr["TOTAL_BEDS"] = Convert.ToInt32(TxtTotBeds.Text.Trim());
    //        //    //else
    //        //    //    dr["TOTAL_BEDS"] = "0";

    //        //    //if (TxtFemaleBeds.Text.Trim().Length > 0)
    //        //    //    dr["NO_BEDS_FEMALE"] = TxtFemaleBeds.Text.Trim();
    //        //    //else
    //        //    //    dr["NO_BEDS_FEMALE"] = "0";

    //        //    //if (TxtMaleBeds.Text.Trim().Length > 0)
    //        //    //    dr["NO_BEDS_MALE"] = TxtMaleBeds.Text.Trim();
    //        //    //else
    //        //    //    dr["NO_BEDS_MALE"] = "0";
    //        //    //dr["EQUIPMENTS"] = TxtEquip.Text.Trim();

    //        //    //dr["EQUPMENT_PHOTO_FILE"] = "";

    //        //    //dtCategories.Rows.Add(dr);
    //        //    categories.Categoryid = GVcategoryDetails.DataKeys[row.RowIndex].Value.ToString();
    //        //    categories.Available = "1";
    //        //    if (TxtTotBeds.Text.Trim().Length > 0)
    //        //        categories.Total_Beds = TxtTotBeds.Text.Trim();
    //        //    else
    //        //        categories.Total_Beds = "0";

    //        //    decimal costPerBed = 0;
    //        //    if (!string.IsNullOrWhiteSpace(TxtCostPerBed.Text) && decimal.TryParse(TxtCostPerBed.Text.Trim(), out costPerBed))
    //        //    {
    //        //        categories.Cost_per_Bed = costPerBed;
    //        //    }
    //        //    else
    //        //    {
    //        //        categories.Cost_per_Bed = 0;
    //        //    }

    //        //    if (TxtFemaleBeds.Text.Trim().Length > 0)
    //        //        categories.No_Beds_Female = TxtFemaleBeds.Text.Trim();
    //        //    else
    //        //        categories.No_Beds_Female = "0";

    //        //    if (TxtMaleBeds.Text.Trim().Length > 0)
    //        //        categories.No_Beds_Male = TxtMaleBeds.Text.Trim();
    //        //    else
    //        //        categories.No_Beds_Male = "0";
    //        //    categories.Equipments = TxtEquip.Text.Trim();
    //        //    categories.Equipments_Photo_File = "";
    //        //    lstCategories.Add(categories);
    //        //}
    //        DataTable dtDesign = new DataTable();
    //        //dtDesign.Columns.Add("Unit");
    //        //dtDesign.Columns.Add("Designation");
    //        //dtDesign.Columns.Add("Name");
    //        //dtDesign.Columns.Add("RegNo");
    //        //dtDesign.Columns.Add("Qualification");
    //        //dtDesign.Columns.Add("Other_practicing_hospitals");
    //        dtDesign.Columns.Add("Document");
    //        List<UnitsAndIcu> lstDesign = new List<UnitsAndIcu>();

    //        foreach (GridViewRow row in GV_Radiologist.Rows)
    //        {
    //            string[] ArrFileNames = new string[1];
    //            string[] ArrLabelNames = new string[1];
    //            ArrLabelNames[0] = "FileRadiologist_" + (row.RowIndex + 1);
    //            LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
    //            FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
    //            FileUpload[] files = new FileUpload[1] { file };
    //            if (file.PostedFile.FileName.Length > 1)
    //            {

    //            }
    //            else
    //            {

    //            }
    //        }

    //        foreach (GridViewRow row in GV_Pathologist.Rows)
    //        {
    //            TextBox TxtName = ((TextBox)row.FindControl("txtName"));
    //            TextBox TxtRegNo = ((TextBox)row.FindControl("txtRegNo"));
    //            TextBox TxtQuali = ((TextBox)row.FindControl("txtQualification"));
    //            TextBox TxtOtherHosp = ((TextBox)row.FindControl("txtOtherHosp"));
    //            UnitsAndIcu design = new UnitsAndIcu();
    //            if (TxtName.Text.Trim().Length > 0)
    //            {
    //                DataRow dr = dtDesign.NewRow();

    //                //dr["Unit"] = "INFRA";
    //                //dr["Designation"] = "Pathologist";
    //                //dr["Name"] = TxtName.Text;
    //                //dr["RegNo"] = TxtRegNo.Text;
    //                //dr["Qualification"] = TxtQuali.Text;
    //                //dr["Other_practicing_hospitals"] = TxtOtherHosp.Text;
    //                design.Unit = "INFRA";
    //                design.Designation = "Pathologist";
    //                design.Name = TxtName.Text;
    //                design.RegNo = TxtRegNo.Text;
    //                design.Qualification = TxtQuali.Text;
    //                design.Other_practicing_hospitals = TxtOtherHosp.Text;

    //                string[] ArrFileNames = new string[1];
    //                string[] ArrLabelNames = new string[1];
    //                ArrLabelNames[0] = "FilePathologist_" + (row.RowIndex + 1);

    //                LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
    //                FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
    //                FileUpload[] files = new FileUpload[1] { file };

    //                ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, strRefNo, strHid);
    //                if (file.PostedFile.FileName.Length > 1)
    //                {
    //                    //dr["Document"] = ArrFileNames[0].ToString();
    //                    design.Document = ArrFileNames[0].ToString();
    //                }
    //                else
    //                {
    //                    //dr["Document"] = lblfile.Text;
    //                    design.Document = lblfile.Text;
    //                }

    //                //dtDesign.Rows.Add(dr);
    //                lstDesign.Add(design);
    //            }
    //        }

    //        foreach (GridViewRow row in GV_Sonologist.Rows)
    //        {
    //            TextBox TxtName = ((TextBox)row.FindControl("txtName"));
    //            TextBox TxtRegNo = ((TextBox)row.FindControl("txtRegNo"));
    //            TextBox TxtQuali = ((TextBox)row.FindControl("txtQualification"));
    //            TextBox TxtOtherHosp = ((TextBox)row.FindControl("txtOtherHosp"));
    //            UnitsAndIcu design = new UnitsAndIcu();
    //            if (TxtName.Text.Trim().Length > 0)
    //            {
    //                DataRow dr = dtDesign.NewRow();

    //                //dr["Unit"] = "INFRA";
    //                //dr["Designation"] = "Sonologist";
    //                //dr["Name"] = TxtName.Text;
    //                //dr["RegNo"] = TxtRegNo.Text;
    //                //dr["Qualification"] = TxtQuali.Text;
    //                //dr["Other_practicing_hospitals"] = TxtOtherHosp.Text;
    //                design.Unit = "INFRA";
    //                design.Designation = "Sonologist";
    //                design.Name = TxtName.Text;
    //                design.RegNo = TxtRegNo.Text;
    //                design.Qualification = TxtQuali.Text;
    //                design.Other_practicing_hospitals = TxtOtherHosp.Text;

    //                string[] ArrFileNames = new string[1];
    //                string[] ArrLabelNames = new string[1];
    //                ArrLabelNames[0] = "FileSonologist_" + (row.RowIndex + 1);

    //                LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
    //                FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
    //                FileUpload[] files = new FileUpload[1] { file };

    //                ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, strRefNo, strHid);
    //                if (file.PostedFile.FileName.Length > 1)
    //                {
    //                    //dr["Document"] = ArrFileNames[0].ToString();
    //                    design.Document = ArrFileNames[0].ToString();
    //                }
    //                else
    //                {
    //                    //dr["Document"] = lblfile.Text;
    //                    design.Document = lblfile.Text;
    //                }

    //                //dtDesign.Rows.Add(dr);
    //                lstDesign.Add(design);
    //            }
    //        }

    //        //foreach (GridViewRow row in GV_DMO.Rows)
    //        //{
    //        //    TextBox TxtName = ((TextBox)row.FindControl("txtName"));
    //        //    TextBox TxtRegNo = ((TextBox)row.FindControl("txtRegNo"));
    //        //    TextBox TxtQuali = ((TextBox)row.FindControl("txtQualification"));
    //        //    TextBox TxtOtherHosp = ((TextBox)row.FindControl("txtOtherHosp"));

    //        //    if (TxtName.Text.Trim().Length > 0)
    //        //    {
    //        //        UnitsAndIcu design = new UnitsAndIcu();
    //        //        DataRow dr = dtDesign.NewRow();
    //        //        //dr["Unit"] = "INFRA";
    //        //        //dr["Designation"] = "DMO";
    //        //        //dr["Name"] = TxtName.Text;
    //        //        //dr["RegNo"] = TxtRegNo.Text;
    //        //        //dr["Qualification"] = TxtQuali.Text;
    //        //        //dr["Other_practicing_hospitals"] = TxtOtherHosp.Text;
    //        //        design.Unit = "INFRA";
    //        //        design.Designation = "DMO";
    //        //        design.Name = TxtName.Text;
    //        //        design.RegNo = TxtRegNo.Text;
    //        //        design.Qualification = TxtQuali.Text;
    //        //        design.Other_practicing_hospitals = TxtOtherHosp.Text;
    //        //        string[] ArrFileNames = new string[1];
    //        //        string[] ArrLabelNames = new string[1];
    //        //        ArrLabelNames[0] = "FileDMO_" + (row.RowIndex + 1);

    //        //        LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
    //        //        FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
    //        //        FileUpload[] files = new FileUpload[1] { file };

    //        //        ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, strRefNo, strHid);
    //        //        if (file.PostedFile.FileName.Length > 1)
    //        //        {
    //        //            //dr["Document"] = ArrFileNames[0].ToString();
    //        //            design.Document = ArrFileNames[0].ToString();
    //        //        }
    //        //        else
    //        //        {
    //        //            //dr["Document"] = lblfile.Text;
    //        //            design.Document = lblfile.Text;
    //        //        }
    //        //        lstDesign.Add(design);
    //        //        //dtDesign.Rows.Add(dr);
    //        //    }
    //        //}

    //        //foreach (GridViewRow row in GV_NursingStaff.Rows)
    //        //{
    //        //    TextBox TxtName = ((TextBox)row.FindControl("txtName"));
    //        //    TextBox TxtRegNo = ((TextBox)row.FindControl("txtRegNo"));
    //        //    TextBox TxtQuali = ((TextBox)row.FindControl("txtQualification"));
    //        //    TextBox TxtOtherHosp = ((TextBox)row.FindControl("txtOtherHosp"));

    //        //    if (TxtName.Text.Trim().Length > 0)
    //        //    {
    //        //        UnitsAndIcu design = new UnitsAndIcu();
    //        //        DataRow dr = dtDesign.NewRow();

    //        //        //dr["Unit"] = "INFRA";
    //        //        //dr["Designation"] = "NursingStaff";
    //        //        //dr["Name"] = TxtName.Text;
    //        //        //dr["RegNo"] = TxtRegNo.Text;
    //        //        //dr["Qualification"] = TxtQuali.Text;
    //        //        //dr["Other_practicing_hospitals"] = TxtOtherHosp.Text;
    //        //        design.Unit = "INFRA";
    //        //        design.Designation = "NursingStaff";
    //        //        design.Name = TxtName.Text;
    //        //        design.RegNo = TxtRegNo.Text;
    //        //        design.Qualification = TxtQuali.Text;
    //        //        design.Other_practicing_hospitals = TxtOtherHosp.Text;
    //        //        string[] ArrFileNames = new string[1];
    //        //        string[] ArrLabelNames = new string[1];
    //        //        ArrLabelNames[0] = "FileNursingStaff_" + (row.RowIndex + 1);

    //        //        LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
    //        //        FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
    //        //        FileUpload[] files = new FileUpload[1] { file };

    //        //        ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, strRefNo, strHid);
    //        //        if (file.PostedFile.FileName.Length > 1)
    //        //        {
    //        //            //dr["Document"] = ArrFileNames[0].ToString();
    //        //            design.Document = ArrFileNames[0].ToString();
    //        //        }
    //        //        else
    //        //        {
    //        //            //dr["Document"] = lblfile.Text;
    //        //            design.Document = lblfile.Text;
    //        //        }
    //        //        lstDesign.Add(design);
    //        //        //dtDesign.Rows.Add(dr);
    //        //    }
    //        //}

    //        //foreach (GridViewRow row in GV_OtherTech.Rows)
    //        //{
    //        //    TextBox TxtName = ((TextBox)row.FindControl("txtName"));
    //        //    TextBox TxtRegNo = ((TextBox)row.FindControl("txtRegNo"));
    //        //    TextBox TxtQuali = ((TextBox)row.FindControl("txtQualification"));
    //        //    TextBox TxtOtherHosp = ((TextBox)row.FindControl("txtOtherHosp"));

    //        //    if (TxtName.Text.Trim().Length > 0)
    //        //    {
    //        //        UnitsAndIcu design = new UnitsAndIcu();
    //        //        DataRow dr = dtDesign.NewRow();

    //        //        //dr["Unit"] = "INFRA";
    //        //        //dr["Designation"] = "OtherTech";
    //        //        //dr["Name"] = TxtName.Text;
    //        //        //dr["RegNo"] = TxtRegNo.Text;
    //        //        //dr["Qualification"] = TxtQuali.Text;
    //        //        //dr["Other_practicing_hospitals"] = TxtOtherHosp.Text;
    //        //        design.Unit = "INFRA";
    //        //        design.Designation = "OtherTech";
    //        //        design.Name = TxtName.Text;
    //        //        design.RegNo = TxtRegNo.Text;
    //        //        design.Qualification = TxtQuali.Text;
    //        //        design.Other_practicing_hospitals = TxtOtherHosp.Text;
    //        //        string[] ArrFileNames = new string[1];
    //        //        string[] ArrLabelNames = new string[1];
    //        //        ArrLabelNames[0] = "FileOtherTech_" + (row.RowIndex + 1);

    //        //        LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
    //        //        FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
    //        //        FileUpload[] files = new FileUpload[1] { file };

    //        //        ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, strRefNo, strHid);
    //        //        if (file.PostedFile.FileName.Length > 1)
    //        //        {
    //        //            //design.Document = ArrFileNames[0].ToString();
    //        //            design.Document = ArrFileNames[0].ToString();
    //        //        }
    //        //        else
    //        //        {
    //        //            //design.Document = lblfile.Text;
    //        //            design.Document = lblfile.Text;
    //        //        }
    //        //        lstDesign.Add(design);
    //        //        //dtDesign.Rows.Add(dr);
    //        //    }
    //        //}

    //        //foreach (GridViewRow row in GV_Ambulance.Rows)
    //        //{
    //        //    TextBox TxtName = ((TextBox)row.FindControl("txtName"));
    //        //    TextBox TxtRegNo = ((TextBox)row.FindControl("txtRegNo"));
    //        //    TextBox TxtQuali = ((TextBox)row.FindControl("txtQualification"));
    //        //    TextBox TxtOtherHosp = ((TextBox)row.FindControl("txtOtherHosp"));


    //        //    if (TxtName.Text.Trim().Length > 0)
    //        //    {
    //        //        UnitsAndIcu design = new UnitsAndIcu();
    //        //        DataRow dr = dtDesign.NewRow();

    //        //        //dr["Unit"] = "INFRA";
    //        //        //dr["Designation"] = "Ambulance";
    //        //        //dr["Name"] = TxtName.Text;
    //        //        //dr["RegNo"] = TxtRegNo.Text;
    //        //        //dr["Qualification"] = TxtQuali.Text;
    //        //        //dr["Other_practicing_hospitals"] = TxtOtherHosp.Text;
    //        //        design.Unit = "INFRA";
    //        //        design.Designation = "Ambulance";
    //        //        design.Name = TxtName.Text;
    //        //        design.RegNo = TxtRegNo.Text;
    //        //        design.Qualification = TxtQuali.Text;
    //        //        design.Other_practicing_hospitals = TxtOtherHosp.Text;
    //        //        string[] ArrFileNames = new string[1];
    //        //        string[] ArrLabelNames = new string[1];
    //        //        ArrLabelNames[0] = "FileAmbulance_" + (row.RowIndex + 1);

    //        //        LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
    //        //        FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
    //        //        FileUpload[] files = new FileUpload[1] { file };

    //        //        ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, strRefNo, strHid);
    //        //        if (file.PostedFile.FileName.Length > 1)
    //        //        {
    //        //            //dr["Document"] = ArrFileNames[0].ToString();
    //        //            design.Document = ArrFileNames[0].ToString();
    //        //        }
    //        //        else
    //        //        {
    //        //            dr["Document"] = lblfile.Text;
    //        //            design.Document = lblfile.Text;
    //        //        }
    //        //        lstDesign.Add(design);
    //        //        //dtDesign.Rows.Add(dr);
    //        //    }
    //        //}

    //        //foreach (GridViewRow row in GVA_OccupationalTherapy.Rows)
    //        //{
    //        //    TextBox TxtName = ((TextBox)row.FindControl("txtName"));
    //        //    TextBox TxtRegNo = ((TextBox)row.FindControl("txtRegNo"));
    //        //    TextBox TxtQuali = ((TextBox)row.FindControl("txtQualification"));
    //        //    TextBox TxtOtherHosp = ((TextBox)row.FindControl("txtOtherHosp"));


    //        //    if (TxtName.Text.Trim().Length > 0)
    //        //    {
    //        //        UnitsAndIcu design = new UnitsAndIcu();
    //        //        DataRow dr = dtDesign.NewRow();

    //        //        //dr["Unit"] = "INFRA";
    //        //        //dr["Designation"] = "A_OccupationalTherapy";
    //        //        //dr["Name"] = TxtName.Text;
    //        //        //dr["RegNo"] = TxtRegNo.Text;
    //        //        //dr["Qualification"] = TxtQuali.Text;
    //        //        //dr["Other_practicing_hospitals"] = TxtOtherHosp.Text;
    //        //        design.Unit = "INFRA";
    //        //        design.Designation = "A_OccupationalTherapy";
    //        //        design.Name = TxtName.Text;
    //        //        design.RegNo = TxtRegNo.Text;
    //        //        design.Qualification = TxtQuali.Text;
    //        //        design.Other_practicing_hospitals = TxtOtherHosp.Text;
    //        //        string[] ArrFileNames = new string[1];
    //        //        string[] ArrLabelNames = new string[1];
    //        //        ArrLabelNames[0] = "FileA_OccupationalTherapy_" + (row.RowIndex + 1);

    //        //        LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
    //        //        FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
    //        //        FileUpload[] files = new FileUpload[1] { file };

    //        //        ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, strRefNo, strHid);
    //        //        if (file.PostedFile.FileName.Length > 1)
    //        //        {
    //        //            //dr["Document"] = ArrFileNames[0].ToString();
    //        //            design.Document = ArrFileNames[0].ToString();
    //        //        }
    //        //        else
    //        //        {
    //        //            //dr["Document"] = lblfile.Text;
    //        //            design.Document = lblfile.Text;
    //        //        }
    //        //        lstDesign.Add(design);
    //        //        //dtDesign.Rows.Add(dr);
    //        //    }
    //        //}

    //        //foreach (GridViewRow row in GVA_SpeechLanguageTherapy.Rows)
    //        //{
    //        //    TextBox TxtName = ((TextBox)row.FindControl("txtName"));
    //        //    TextBox TxtRegNo = ((TextBox)row.FindControl("txtRegNo"));
    //        //    TextBox TxtQuali = ((TextBox)row.FindControl("txtQualification"));
    //        //    TextBox TxtOtherHosp = ((TextBox)row.FindControl("txtOtherHosp"));


    //        //    if (TxtName.Text.Trim().Length > 0)
    //        //    {
    //        //        DataRow dr = dtDesign.NewRow();
    //        //        UnitsAndIcu design = new UnitsAndIcu();
    //        //        //dr["Unit"] = "INFRA";
    //        //        //dr["Designation"] = "A_SpeechLanguageTherapy";
    //        //        //dr["Name"] = TxtName.Text;
    //        //        //dr["RegNo"] = TxtRegNo.Text;
    //        //        //dr["Qualification"] = TxtQuali.Text;
    //        //        //dr["Other_practicing_hospitals"] = TxtOtherHosp.Text;
    //        //        design.Unit = "INFRA";
    //        //        design.Designation = "A_SpeechLanguageTherapy";
    //        //        design.Name = TxtName.Text;
    //        //        design.RegNo = TxtRegNo.Text;
    //        //        design.Qualification = TxtQuali.Text;
    //        //        design.Other_practicing_hospitals = TxtOtherHosp.Text;
    //        //        string[] ArrFileNames = new string[1];
    //        //        string[] ArrLabelNames = new string[1];
    //        //        ArrLabelNames[0] = "FileA_SpeechLanguageTherapy_" + (row.RowIndex + 1);

    //        //        LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
    //        //        FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
    //        //        FileUpload[] files = new FileUpload[1] { file };

    //        //        ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, strRefNo, strHid);
    //        //        if (file.PostedFile.FileName.Length > 1)
    //        //        {
    //        //            //dr["Document"] = ArrFileNames[0].ToString();
    //        //            design.Document = ArrFileNames[0].ToString();
    //        //        }
    //        //        else
    //        //        {
    //        //            //dr["Document"] = lblfile.Text;
    //        //            design.Document = lblfile.Text;
    //        //        }
    //        //        lstDesign.Add(design);
    //        //        dtDesign.Rows.Add(dr);
    //        //    }
    //        //}

    //        //foreach (GridViewRow row in GVA_DevelopmentalTherapy.Rows)
    //        //{
    //        //    TextBox TxtName = ((TextBox)row.FindControl("txtName"));
    //        //    TextBox TxtRegNo = ((TextBox)row.FindControl("txtRegNo"));
    //        //    TextBox TxtQuali = ((TextBox)row.FindControl("txtQualification"));
    //        //    TextBox TxtOtherHosp = ((TextBox)row.FindControl("txtOtherHosp"));


    //        //    if (TxtName.Text.Trim().Length > 0)
    //        //    {
    //        //        DataRow dr = dtDesign.NewRow();
    //        //        UnitsAndIcu design = new UnitsAndIcu();
    //        //        //dr["Unit"] = "INFRA";
    //        //        //dr["Designation"] = "A_DevelopmentalTherapy";
    //        //        //dr["Name"] = TxtName.Text;
    //        //        //dr["RegNo"] = TxtRegNo.Text;
    //        //        //dr["Qualification"] = TxtQuali.Text;
    //        //        //dr["Other_practicing_hospitals"] = TxtOtherHosp.Text;
    //        //        design.Unit = "INFRA";
    //        //        design.Designation = "A_DevelopmentalTherapy";
    //        //        design.Name = TxtName.Text;
    //        //        design.RegNo = TxtRegNo.Text;
    //        //        design.Qualification = TxtQuali.Text;
    //        //        design.Other_practicing_hospitals = TxtOtherHosp.Text;
    //        //        string[] ArrFileNames = new string[1];
    //        //        string[] ArrLabelNames = new string[1];
    //        //        ArrLabelNames[0] = "FileA_DevelopmentalTherapy_" + (row.RowIndex + 1);

    //        //        LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
    //        //        FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
    //        //        FileUpload[] files = new FileUpload[1] { file };

    //        //        ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, strRefNo, strHid);
    //        //        if (file.PostedFile.FileName.Length > 1)
    //        //        {
    //        //            // dr["Document"] = ArrFileNames[0].ToString();
    //        //            design.Document = ArrFileNames[0].ToString();
    //        //        }
    //        //        else
    //        //        {
    //        //            //dr["Document"] = lblfile.Text;
    //        //            design.Document = lblfile.Text;
    //        //        }
    //        //        lstDesign.Add(design);
    //        //        //dtDesign.Rows.Add(dr);
    //        //    }
    //        //}

    //        //foreach (GridViewRow row in GVA_PsychologicalServices.Rows)
    //        //{
    //        //    TextBox TxtName = ((TextBox)row.FindControl("txtName"));
    //        //    TextBox TxtRegNo = ((TextBox)row.FindControl("txtRegNo"));
    //        //    TextBox TxtQuali = ((TextBox)row.FindControl("txtQualification"));
    //        //    TextBox TxtOtherHosp = ((TextBox)row.FindControl("txtOtherHosp"));


    //        //    if (TxtName.Text.Trim().Length > 0)
    //        //    {
    //        //        DataRow dr = dtDesign.NewRow();
    //        //        UnitsAndIcu design = new UnitsAndIcu();
    //        //        //dr["Unit"] = "INFRA";
    //        //        //dr["Designation"] = "A_PsychologicalServices";
    //        //        //dr["Name"] = TxtName.Text;
    //        //        //dr["RegNo"] = TxtRegNo.Text;
    //        //        //dr["Qualification"] = TxtQuali.Text;
    //        //        //dr["Other_practicing_hospitals"] = TxtOtherHosp.Text;
    //        //        design.Unit = "INFRA";
    //        //        design.Designation = "A_PsychologicalServices";
    //        //        design.Name = TxtName.Text;
    //        //        design.RegNo = TxtRegNo.Text;
    //        //        design.Qualification = TxtQuali.Text;
    //        //        design.Other_practicing_hospitals = TxtOtherHosp.Text;
    //        //        string[] ArrFileNames = new string[1];
    //        //        string[] ArrLabelNames = new string[1];
    //        //        ArrLabelNames[0] = "FileA_PsychologicalServices_" + (row.RowIndex + 1);

    //        //        LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
    //        //        FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
    //        //        FileUpload[] files = new FileUpload[1] { file };

    //        //        ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, strRefNo, strHid);
    //        //        if (file.PostedFile.FileName.Length > 1)
    //        //        {
    //        //            //dr["Document"] = ArrFileNames[0].ToString();
    //        //            design.Document = ArrFileNames[0].ToString();
    //        //        }
    //        //        else
    //        //        {
    //        //            //dr["Document"] = lblfile.Text;
    //        //            design.Document = lblfile.Text;
    //        //        }
    //        //        lstDesign.Add(design);
    //        //        //dtDesign.Rows.Add(dr);
    //        //    }
    //        //}

    //        //foreach (GridViewRow row in GVA_Physiotherapy.Rows)
    //        //{
    //        //    TextBox TxtName = ((TextBox)row.FindControl("txtName"));
    //        //    TextBox TxtRegNo = ((TextBox)row.FindControl("txtRegNo"));
    //        //    TextBox TxtQuali = ((TextBox)row.FindControl("txtQualification"));
    //        //    TextBox TxtOtherHosp = ((TextBox)row.FindControl("txtOtherHosp"));


    //        //    if (TxtName.Text.Trim().Length > 0)
    //        //    {
    //        //        DataRow dr = dtDesign.NewRow();
    //        //        UnitsAndIcu design = new UnitsAndIcu();
    //        //        //dr["Unit"] = "INFRA";
    //        //        //dr["Designation"] = "A_Physiotherapy";
    //        //        //dr["Name"] = TxtName.Text;
    //        //        //dr["RegNo"] = TxtRegNo.Text;
    //        //        //dr["Qualification"] = TxtQuali.Text;
    //        //        //dr["Other_practicing_hospitals"] = TxtOtherHosp.Text;
    //        //        design.Unit = "INFRA";
    //        //        design.Designation = "A_Physiotherapy";
    //        //        design.Name = TxtName.Text;
    //        //        design.RegNo = TxtRegNo.Text;
    //        //        design.Qualification = TxtQuali.Text;
    //        //        design.Other_practicing_hospitals = TxtOtherHosp.Text;
    //        //        string[] ArrFileNames = new string[1];
    //        //        string[] ArrLabelNames = new string[1];
    //        //        ArrLabelNames[0] = "FileA_Physiotherapy_" + (row.RowIndex + 1);

    //        //        LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
    //        //        FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
    //        //        FileUpload[] files = new FileUpload[1] { file };

    //        //        ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, strRefNo, strHid);
    //        //        if (file.PostedFile.FileName.Length > 1)
    //        //        {
    //        //            //dr["Document"] = ArrFileNames[0].ToString();
    //        //            design.Document = ArrFileNames[0].ToString();
    //        //        }
    //        //        else
    //        //        {
    //        //            //dr["Document"] = lblfile.Text;
    //        //            design.Document = lblfile.Text;
    //        //        }

    //        //        //dtDesign.Rows.Add(dr);
    //        //        lstDesign.Add(design);
    //        //    }
    //        //}

    //        //foreach (GridViewRow row in GVA_OtherTherapies.Rows)
    //        //{
    //        //    TextBox TxtName = ((TextBox)row.FindControl("txtName"));
    //        //    TextBox TxtRegNo = ((TextBox)row.FindControl("txtRegNo"));
    //        //    TextBox TxtQuali = ((TextBox)row.FindControl("txtQualification"));
    //        //    TextBox TxtOtherHosp = ((TextBox)row.FindControl("txtOtherHosp"));


    //        //    if (TxtName.Text.Trim().Length > 0)
    //        //    {
    //        //        DataRow dr = dtDesign.NewRow();
    //        //        UnitsAndIcu design = new UnitsAndIcu();
    //        //        //dr["Unit"] = "INFRA";

    //        //        //dr["Designation"] = "A_OtherTherapies";
    //        //        //dr["Name"] = TxtName.Text;
    //        //        //dr["RegNo"] = TxtRegNo.Text;
    //        //        //dr["Qualification"] = TxtQuali.Text;
    //        //        //dr["Other_practicing_hospitals"] = TxtOtherHosp.Text;
    //        //        design.Unit = "INFRA";
    //        //        design.Designation = "A_OtherTherapies";
    //        //        design.Name = TxtName.Text;
    //        //        design.RegNo = TxtRegNo.Text;
    //        //        design.Qualification = TxtQuali.Text;
    //        //        design.Other_practicing_hospitals = TxtOtherHosp.Text;
    //        //        string[] ArrFileNames = new string[1];
    //        //        string[] ArrLabelNames = new string[1];
    //        //        ArrLabelNames[0] = "FileA_OtherTherapies_" + (row.RowIndex + 1);

    //        //        LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
    //        //        FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
    //        //        FileUpload[] files = new FileUpload[1] { file };

    //        //        ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, strRefNo, strHid);
    //        //        if (file.PostedFile.FileName.Length > 1)
    //        //        {
    //        //            //dr["Document"] = ArrFileNames[0].ToString();
    //        //            design.Document = ArrFileNames[0].ToString();
    //        //        }
    //        //        else
    //        //        {
    //        //            //dr["Document"] = lblfile.Text;
    //        //            design.Document = lblfile.Text;
    //        //        }
    //        //        lstDesign.Add(design);
    //        //        //dtDesign.Rows.Add(dr);
    //        //    }
    //        //}

    //        //foreach (GridViewRow row in GVA_OtherSpecialists.Rows)
    //        //{
    //        //    TextBox TxtName = ((TextBox)row.FindControl("txtName"));
    //        //    TextBox TxtRegNo = ((TextBox)row.FindControl("txtRegNo"));
    //        //    TextBox TxtQuali = ((TextBox)row.FindControl("txtQualification"));
    //        //    TextBox TxtOtherHosp = ((TextBox)row.FindControl("txtOtherHosp"));


    //        //    if (TxtName.Text.Trim().Length > 0)
    //        //    {
    //        //        DataRow dr = dtDesign.NewRow();
    //        //        UnitsAndIcu design = new UnitsAndIcu();
    //        //        //dr["Unit"] = "INFRA";
    //        //        //dr["Designation"] = "A_OtherSpecialists";
    //        //        //dr["Name"] = TxtName.Text;
    //        //        //dr["RegNo"] = TxtRegNo.Text;
    //        //        //dr["Qualification"] = TxtQuali.Text;
    //        //        //dr["Other_practicing_hospitals"] = TxtOtherHosp.Text;
    //        //        design.Unit = "INFRA";
    //        //        design.Designation = "A_OtherSpecialists";
    //        //        design.Name = TxtName.Text;
    //        //        design.RegNo = TxtRegNo.Text;
    //        //        design.Qualification = TxtQuali.Text;
    //        //        design.Other_practicing_hospitals = TxtOtherHosp.Text;
    //        //        string[] ArrFileNames = new string[1];
    //        //        string[] ArrLabelNames = new string[1];
    //        //        ArrLabelNames[0] = "FileA_OtherSpecialists_" + (row.RowIndex + 1);

    //        //        LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
    //        //        FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
    //        //        FileUpload[] files = new FileUpload[1] { file };

    //        //        ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, strRefNo, strHid);
    //        //        if (file.PostedFile.FileName.Length > 1)
    //        //        {
    //        //            //dr["Document"] = ArrFileNames[0].ToString();
    //        //            design.Document = ArrFileNames[0].ToString();
    //        //        }
    //        //        else
    //        //        {
    //        //            //dr["Document"] = lblfile.Text;
    //        //            design.Document = lblfile.Text;
    //        //        }
    //        //        lstDesign.Add(design);
    //        //        //dtDesign.Rows.Add(dr);
    //        //    }
    //        //}

    //        //foreach (GridViewRow row in GVA_AdditionalFacilities.Rows)
    //        //{
    //        //    TextBox TxtName = ((TextBox)row.FindControl("txtName"));
    //        //    TextBox TxtRegNo = ((TextBox)row.FindControl("txtRegNo"));
    //        //    TextBox TxtQuali = ((TextBox)row.FindControl("txtQualification"));
    //        //    TextBox TxtOtherHosp = ((TextBox)row.FindControl("txtOtherHosp"));


    //        //    if (TxtName.Text.Trim().Length > 0)
    //        //    {
    //        //        DataRow dr = dtDesign.NewRow();
    //        //        UnitsAndIcu design = new UnitsAndIcu();
    //        //        //dr["Unit"] = "INFRA";
    //        //        //dr["Designation"] = "A_AdditionalFacilities";
    //        //        //dr["Name"] = TxtName.Text;
    //        //        //dr["RegNo"] = TxtRegNo.Text;
    //        //        //dr["Qualification"] = TxtQuali.Text;
    //        //        //dr["Other_practicing_hospitals"] = TxtOtherHosp.Text;
    //        //        design.Unit = "INFRA";
    //        //        design.Designation = "A_AdditionalFacilities";
    //        //        design.Name = TxtName.Text;
    //        //        design.RegNo = TxtRegNo.Text;
    //        //        design.Qualification = TxtQuali.Text;
    //        //        design.Other_practicing_hospitals = TxtOtherHosp.Text;
    //        //        string[] ArrFileNames = new string[1];
    //        //        string[] ArrLabelNames = new string[1];
    //        //        ArrLabelNames[0] = "FileA_AdditionalFacilities_" + (row.RowIndex + 1);

    //        //        LinkButton lblfile = ((LinkButton)row.FindControl("lblDocument1"));
    //        //        FileUpload file = ((FileUpload)row.FindControl("fbDocument1"));
    //        //        FileUpload[] files = new FileUpload[1] { file };

    //        //        ArrFileNames = ValidateMedicalCareEstablishmentRegistrationDocs(files, ArrLabelNames, strRefNo, strHid);
    //        //        if (file.PostedFile.FileName.Length > 1)
    //        //        {
    //        //            //dr["Document"] = ArrFileNames[0].ToString();
    //        //            design.Document = ArrFileNames[0].ToString();
    //        //        }
    //        //        else
    //        //        {
    //        //            //dr["Document"] = lblfile.Text;
    //        //            design.Document = lblfile.Text;
    //        //        }
    //        //        lstDesign.Add(design);
    //        //        //dtDesign.Rows.Add(dr);
    //        //    }
    //        //}

    //    }
    //    catch (HttpException ex)
    //    {
    //        //divmessage.Attributes.Add("class", "alert alert-danger"); LblInfrafacilities.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team.";
    //    }
    //    catch (Exception ex)
    //    {
    //        //divmessage.Attributes.Add("class", "alert alert-danger"); LblInfrafacilities.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team.";
    //    }
    //}

    private void SaveAndRetriveGridViewFiles()
    {
        try
        {
            string SaveTempLocationDir = ConfigurationManager.AppSettings["EmpanelmentDoc"] + "\\Temp\\";
            SaveGridViewFiles(GV_Radiologist, "GV_Radiologist", SaveTempLocationDir);
            EnsureGridViewRows(GV_Radiologist, "GV_Radiologist", "Radiologist");
            SetPreviousData_ICU("Radiologist", GV_Radiologist);

            SaveGridViewFiles(GV_Pathologist, "GV_Pathologist", SaveTempLocationDir);
            EnsureGridViewRows(GV_Pathologist, "GV_Pathologist", "Pathologist");
            SetPreviousData_ICU("Pathologist", GV_Pathologist);

            SaveGridViewFiles(GV_Sonologist, "GV_Sonologist", SaveTempLocationDir);
            EnsureGridViewRows(GV_Sonologist, "GV_Sonologist", "Sonologist");
            SetPreviousData_ICU("Sonologist", GV_Sonologist);

            SaveGridViewFiles(GV_DMO, "GV_DMO", SaveTempLocationDir);
            EnsureGridViewRows(GV_DMO, "GV_DMO", "DMO");
            SetPreviousData_ICU("DMO", GV_DMO);

            SaveGridViewFiles(GV_NursingStaff, "GV_NursingStaff", SaveTempLocationDir);
            EnsureGridViewRows(GV_NursingStaff, "GV_NursingStaff", "NursingStaff");
            SetPreviousData_ICU("NursingStaff", GV_NursingStaff);

            SaveGridViewFiles(GV_OtherTech, "GV_OtherTech", SaveTempLocationDir);
            EnsureGridViewRows(GV_OtherTech, "GV_OtherTech", "OtherTech");
            SetPreviousData_ICU("OtherTech", GV_OtherTech);

            SaveGridViewFiles(GV_Ambulance, "GV_Ambulance", SaveTempLocationDir);
            EnsureGridViewRows(GV_Ambulance, "GV_Ambulance", "Ambulance");
            SetPreviousData_ICU("Ambulance", GV_Ambulance);

            SaveGridViewFiles(GVA_OccupationalTherapy, "GVA_OccupationalTherapy", SaveTempLocationDir);
            EnsureGridViewRows(GVA_OccupationalTherapy, "GVA_OccupationalTherapy", "OccupationalTherapy");
            SetPreviousData_ICU("OccupationalTherapy", GVA_OccupationalTherapy);

            SaveGridViewFiles(GVA_SpeechLanguageTherapy, "GVA_SpeechLanguageTherapy", SaveTempLocationDir);
            EnsureGridViewRows(GVA_SpeechLanguageTherapy, "GVA_SpeechLanguageTherapy", "SpeechLanguageTherapy");
            SetPreviousData_ICU("SpeechLanguageTherapy", GVA_SpeechLanguageTherapy);

            SaveGridViewFiles(GVA_DevelopmentalTherapy, "GVA_DevelopmentalTherapy", SaveTempLocationDir);
            EnsureGridViewRows(GVA_DevelopmentalTherapy, "GVA_DevelopmentalTherapy", "DevelopmentalTherapy");
            SetPreviousData_ICU("DevelopmentalTherapy", GVA_DevelopmentalTherapy);

            SaveGridViewFiles(GVA_PsychologicalServices, "GVA_PsychologicalServices", SaveTempLocationDir);
            EnsureGridViewRows(GVA_PsychologicalServices, "GVA_PsychologicalServices", "PsychologicalServices");
            SetPreviousData_ICU("PsychologicalServices", GVA_PsychologicalServices);

            SaveGridViewFiles(GVA_Physiotherapy, "GVA_Physiotherapy", SaveTempLocationDir);
            EnsureGridViewRows(GVA_Physiotherapy, "GVA_Physiotherapy", "Physiotherapy");
            SetPreviousData_ICU("Physiotherapy", GVA_Physiotherapy);

            SaveGridViewFiles(GVA_OtherTherapies, "GVA_OtherTherapies", SaveTempLocationDir);
            EnsureGridViewRows(GVA_OtherTherapies, "GVA_OtherTherapies", "OtherTherapies");
            SetPreviousData_ICU("OtherTherapies", GVA_OtherTherapies);

            SaveGridViewFiles(GVA_OtherSpecialists, "GVA_OtherSpecialists", SaveTempLocationDir);
            EnsureGridViewRows(GVA_OtherSpecialists, "GVA_OtherSpecialists", "OtherSpecialists");
            SetPreviousData_ICU("OtherSpecialists", GVA_OtherSpecialists);

            SaveGridViewFiles(GVA_AdditionalFacilities, "GVA_AdditionalFacilities", SaveTempLocationDir);
            EnsureGridViewRows(GVA_AdditionalFacilities, "GVA_AdditionalFacilities", "AdditionalFacilities");
            SetPreviousData_ICU("AdditionalFacilities", GVA_AdditionalFacilities);
        }
        catch (Exception ex)
        {
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
        }
       
    }
    //private List<FileUploadDetails> UploadedFileList
    //{
    //    get
    //    {
    //        if (ViewState["UploadedFiles"] == null)
    //            ViewState["UploadedFiles"] = new List<FileUploadDetails>();
    //        return (List<FileUploadDetails>)ViewState["UploadedFiles"];
    //    }
    //    set
    //    {
    //        ViewState["UploadedFiles"] = value;
    //    }
    //}
    private List<FileUploadDetails> UploadedFileList
    {

        get
        {
            var data = ViewState["UploadedFiles"];
            if (data == null)
            {
                var list = new List<FileUploadDetails>();
                ViewState["UploadedFiles"] = list;
                return list;
            }

            return data as List<FileUploadDetails> ?? new List<FileUploadDetails>();
        }
        set
        {
            ViewState["UploadedFiles"] = value;
        }

    }

    //public List<FileUploadDetails> UploadedFileList
    //{
    //    get
    //    {
    //        if (ViewState["UploadedFiles"] == null)
    //            return new List<FileUploadDetails>();

    //        string json = ViewState["UploadedFiles"].ToString();
    //        return JsonConvert.DeserializeObject<List<FileUploadDetails>>(json);
    //    }
    //    set
    //    {
    //        ViewState["UploadedFiles"] = JsonConvert.SerializeObject(value);
    //    }
    //}


    private void SaveGridViewFiles(GridView grid, string gridName, string uploadFolder)
    {

        try
        {
            foreach (GridViewRow row in grid.Rows)
            {
                FileUpload fileUpload = (FileUpload)row.FindControl("fbDocument1");

                if (fileUpload != null && fileUpload.HasFile)
                {
                    //string folderPath = Server.MapPath(uploadFolder);
                    string folderPath = ConfigurationManager.AppSettings["EmpanelmentDoc"] + "\\Temp\\";
                    if (!Directory.Exists(folderPath))
                        Directory.CreateDirectory(folderPath);

                    string originalName = Path.GetFileName(fileUpload.FileName);
                    string uniqueName = string.Format("{0}_{1}_{2}_{3}", gridName, row.RowIndex, DateTime.Now.ToString("yyyyMMddHHmmss"), originalName);
                    string fullPath = Path.Combine(folderPath, uniqueName);

                    fileUpload.SaveAs(fullPath);

                    // Save to viewstate list
                    var list = UploadedFileList;
                    list.RemoveAll(f => f.GridName == gridName && f.RowIndex == row.RowIndex);
                    list.Add(new FileUploadDetails
                    {
                        GridName = gridName,
                        RowIndex = row.RowIndex,
                        OriginalFileName = originalName,
                        SavedFilePath = fullPath
                    });
                    UploadedFileList = list;

                }
            }
        }
        catch (Exception ex)
        {
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
        }
       
    }
    private void EnsureGridViewRows(GridView grid, string gridName, string commandName)
    {
        try
        {
            // Get or initialize DataTable from ViewState
            DataTable dt = ViewState["CurrentTable_" + commandName] as DataTable;

            if (dt == null)
            {
                dt = new DataTable();
                dt.Columns.Add(new DataColumn("RowNumber", typeof(string)));
                dt.Columns.Add(new DataColumn("Column1", typeof(string)));
                dt.Columns.Add(new DataColumn("Column2", typeof(string)));
                dt.Columns.Add(new DataColumn("Column3", typeof(string)));
                dt.Columns.Add(new DataColumn("Column4", typeof(string)));
                dt.Columns.Add(new DataColumn("Column5", typeof(string)));
            }

            // Get uploaded file list
            List<FileUploadDetails> uploadedFiles = ViewState["UploadedFiles"] as List<FileUploadDetails>;
            int maxRowIndex = 0;

            //if (uploadedFiles != null)
            //{
            //    var matching = uploadedFiles.Where(f => f.GridName == gridName);
            //    if (matching.Any())
            //    {
            //        maxRowIndex = matching.Max(f => f.RowIndex);
            //        // Add rows as needed
            //        while (dt.Rows.Count <= maxRowIndex)
            //        {
            //            int rowNum = dt.Rows.Count + 1;
            //            dt.Rows.Add(rowNum, "", "", "", "");
            //        }
            //    }
            //}
            int rowIndex = 0;
            for (int i = 1; i <= grid.Rows.Count; i++)
            {
                //extract the TextBox values 
                TextBox box1 = (TextBox)grid.Rows[rowIndex].Cells[2].FindControl("txtName");
                TextBox box2 = (TextBox)grid.Rows[rowIndex].Cells[3].FindControl("txtRegNo");
                TextBox box3 = (TextBox)grid.Rows[rowIndex].Cells[4].FindControl("txtQualification");
                TextBox box4 = (TextBox)grid.Rows[rowIndex].Cells[5].FindControl("txtOtherHosp");
                //TextBox box5 = (TextBox)gv.Rows[rowIndex].Cells[6].FindControl("fbDocument1");
                if (dt.Rows.Count > rowIndex)
                {
                    dt.Rows[rowIndex]["RowNumber"] = rowIndex + 1;
                    dt.Rows[rowIndex]["Column1"] = box1.Text;
                    dt.Rows[rowIndex]["Column2"] = box2.Text;
                    dt.Rows[rowIndex]["Column3"] = box3.Text;
                    dt.Rows[rowIndex]["Column4"] = box4.Text;
                    //dt.Rows[rowIndex]["Column5"] = box5.Text;
                }
                rowIndex++;
            }

            if (uploadedFiles != null)
            {
                var matching = uploadedFiles.Where(f => f.GridName == gridName).ToList();

                if (matching.Any())
                {
                    maxRowIndex = matching.Max(f => f.RowIndex);

                    // Ensure enough rows
                    while (dt.Rows.Count <= maxRowIndex)
                    {
                        int rowNum = dt.Rows.Count + 1;
                        dt.Rows.Add(rowNum, "", "", "", "", ""); // Adds blank row
                    }

                    // Now inject uploaded file names into the 5th column (index 4)
                    foreach (var file in matching)
                    {
                        if (file.RowIndex < dt.Rows.Count)
                        {
                            dt.Rows[file.RowIndex][5] = file.OriginalFileName ?? string.Empty;
                        }
                    }
                }
            }






            // Save and bind
            ViewState["CurrentTable_" + commandName] = dt;
            grid.DataSource = dt;
            grid.DataBind();
        }
        catch (Exception ex)
        {
            ShowMessage_DOM("", "", "", "There seems to be an exception. ." + ex.Message);
        }
        
    }

    private int GetMaxUploadRow(string gridName)
    {

        List<FileUploadDetails> uploadedFiles = ViewState["UploadedFiles"] as List<FileUploadDetails>;
        if (uploadedFiles == null) return -1;

        var matching = uploadedFiles.Where(f => f.GridName == gridName);
        return matching.Any() ? matching.Max(f => f.RowIndex) : -1;
    }

}

[Serializable]
public class FileUploadDetails
{
    public string GridName { get; set; }        // e.g., "GV_Radiologist"
    public int RowIndex { get; set; }           // Index of the row
    public string OriginalFileName { get; set; } // e.g., Report.pdf
    public string SavedFilePath { get; set; }    // Server path
}
[Serializable]
public class GenericGridRow
{
    public int RowNumber { get; set; }
}
