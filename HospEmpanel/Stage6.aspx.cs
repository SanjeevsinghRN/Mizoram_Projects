using System;
using System.Data;
using System.Web;
using System.Web.UI;
using RN.CLAIM_MODEL;
using System.Collections.Generic;

public partial class HospEmpanel_Stage6 : BasePage
{
    #region PRIVATE FIELDS
    Err_Log appErr = new Err_Log();
    HelperBAL objHelperBAL = new HelperBAL();
    HEM_Model objAuthorisedDetails = new HEM_Model(); 
    int cachexp = 5;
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
                    strRefno = strRefno.Trim('\"').ToString();
                    string strHid = string.Empty;
                    if (objAuthorisedDetails.CheckBlackList(strRefno) != true)
                    {
                        ViewState["REFNO"] = strRefno;
                        if (Request.QueryString["HID"] != null)
                        {
                            strHid = QueryStringModule.DecryptParam("HID", Request.QueryString["HID"].ToString());
                            strHid = strHid.Trim('\"').ToString();
                        }
                        else
                        {
                            strHid = objAuthorisedDetails.GetHidwithdraft(strRefno);
                            strHid = strHid.Trim('\"').ToString();
                        }
                        ViewState["HID"] = Convert.ToString(strHid.Trim('\"'));
                        DdlApplicantDepartment.Items.AddRange(objAuthorisedDetails.GetGeneralDept());
                        GetEmpanelmentData(strRefno, strHid);

                    }
                    else
                    {
                        divmessage.Attributes.Add("class", "alert alert-danger");
                        ShowMessage("", "", "Invalid Ref Id.", "");
                        //lblAuthApplicant.Text = "Invalid Ref Id.";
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
            //lblAuthApplicant.Text = "An error occurred while loading the page.";
            ShowMessage("", "", "", "There seems to be an exception. ." + ex.Message);
            appErr.Err_Log_Write("Stage6-Page_Load Error -> " + ex.ToString());
        }
    }

    private void GetEmpanelmentData(string strRefId, string Hid)
    {
        DataTable dt = new DataTable();
        try
        {
            dt = objAuthorisedDetails.GetEmpanelmentData(strRefId, Hid);
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                refno.InnerText = strRefId;

                if (dr["APPLICANT_DEPARTMENT"].ToString().Length > 2)
                {
                    DdlApplicantDepartment.ClearSelection();
                    DdlApplicantDepartment.Items.FindByText(dr["APPLICANT_DEPARTMENT"].ToString()).Selected = true;
                    ddlApplicantJobRole.Items.Clear();

                    string AppdepartmentId = DdlApplicantDepartment.SelectedItem.Value.ToString();
                    ddlApplicantJobRole.Items.AddRange(objAuthorisedDetails.GetJobRole(AppdepartmentId));
                }
                TxtApplicantName.Text = Convert.ToString(dr["APPLICANT_NAME"]);
                if (dr["APPLICANT_NAME"].ToString().Length > 2)
                {
                    ViewState["ApplicantInfo"] = hidApplicantInfo.Value = Convert.ToString(strRefId);
                }

                if (Convert.ToString(dr["APPLICANT_JOB_ROLE"]) != "")
                {
                    ddlApplicantJobRole.SelectedItem.Text = dr["APPLICANT_JOB_ROLE"].ToString().Trim(); ;
                }
                TxtApplicantEmail.Text = dr["APPLICANT_EMAIL_ID"].ToString();
                TxtApplicantTelephone.Text = dr["APPLICANT_TELEPHONE_NO"].ToString();
                TxtApplicantFax.Text = dr["APPLICANT_FAX_NO"].ToString();
                TxtApplicantMobile.Text = dr["APPLICANT_MOBILE_NO"].ToString();
                string status = dr["PROVIDER_STATUS"].ToString().Trim();
                if (!string.IsNullOrEmpty(status) && (status != "DRAFT"))
                {
                    ControlHelper.DisableControls(Page.Controls);
                }
            }
        }
        catch(Exception ex)
        {
            //lblAuthApplicant.Text = "There seems to be an exception. Please Inform the IT Team.";
            ShowMessage("", "", "", "There seems to be network exception. Please inform the IT team.");
            appErr.Err_Log_Write("Stage6-GetEmpanelmentData Error -> " + ex.ToString());
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            objAuthorisedDetails = null;
        }
    }

    protected void DdlApplicantDepartment_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            ddlApplicantJobRole.Items.Clear();
            string AppdepartmentId = DdlApplicantDepartment.SelectedItem.Value.ToString();
            ddlApplicantJobRole.Items.AddRange(objAuthorisedDetails.GetJobRole(AppdepartmentId));
        }
        catch (HttpException ex)
        {
            //lblAuthApplicant.Text = "There seems to be an exception. Please Inform the IT Team.";
            ShowMessage("", "", "", "There seems to be network exception. Please inform the IT team.");
            appErr.Err_Log_Write("Stage6-DdlApplicantDepartment_SelectedIndexChanged Error -> " + ex.ToString());
            divmessage.Attributes.Add("class", "alert alert-danger");
        }
        catch (Exception ex)
        {
            //lblAuthApplicant.Text = "There seems to be an exception. Please Inform the IT Team.";
            ShowMessage("", "", "", "There seems to be an exception. ." + ex.Message);
            appErr.Err_Log_Write("Stage6-DdlApplicantDepartment_SelectedIndexChanged Error -> " + ex.ToString());
            divmessage.Attributes.Add("class", "alert alert-danger"); 
        }
        finally
        {
            if (objAuthorisedDetails != null) objAuthorisedDetails = null;
        }

    }
    public void GetCurrentStatus(String strRefId, string strHid)
    {
        try
        {
            objAuthorisedDetails.GetCurrentStatus(strRefId, strHid);

        }
        catch (Exception ex)
        {
           // lblAuthApplicant.Text = "There seems to be an exception. Please Inform the IT Team.";
            ShowMessage("", "", "", "There seems to be an exception. ." + ex.Message);
            appErr.Err_Log_Write("Stage6-GetCurrentStatus Error -> " + ex.ToString());
        }
    }
    public Boolean ValidateApplicantInfo()
    {

        string specialCharError = objAuthorisedDetails.SpecialCharacterErrorMsg();

        if (ViewState["REFNO"] == null || ViewState["REFNO"].ToString().Length < 2)
        {
            divmessage.Attributes.Add("class", "alert alert-danger");
            //lblAuthApplicant.Text = "Please Insert Hospital Empanelment Request First.";
            ShowMessage("", "", "Please Insert Hospital Empanelment Request First.", "");
            return false;
        }

        if (DdlApplicantDepartment.SelectedItem == null || DdlApplicantDepartment.SelectedItem.Text.Trim().Length < 2)
        {
            divmessage.Attributes.Add("class", "alert alert-danger");
            ShowMessage("", "", "Please Select Department.", "");
            //lblAuthApplicant.Text = "Please Select Department.";
            return false;
        }

        if (TxtApplicantName.Text.Trim().Length < 3)
        {
            divmessage.Attributes.Add("class", "alert alert-danger");
            ShowMessage("", "", "Please Enter Applicant Name.", "");
            //lblAuthApplicant.Text = "Please Enter Applicant Name.";
            return false;
        }
        else if (!objAuthorisedDetails.checkSpecialChar(TxtApplicantName.Text.Trim()))
        {
            divmessage.Attributes.Add("class", "alert alert-danger");
            ShowMessage("", "", specialCharError + " in Applicant Name.", "");
            //lblAuthApplicant.Text = specialCharError + " in Applicant Name.";
            return false;
        }

        if (TxtApplicantEmail.Text.Trim().Length < 3)
        {
            divmessage.Attributes.Add("class", "alert alert-danger");
            ShowMessage("", "", "Please Enter Applicant EmailId.", "");
            //lblAuthApplicant.Text = "Please Enter Applicant EmailId.";
            return false;
        }
        else if (!objAuthorisedDetails.IsEmail(TxtApplicantEmail.Text.Trim()))
        {
            divmessage.Attributes.Add("class", "alert alert-danger");
            ShowMessage("", "", "Invalid Applicant EmailId.", "");
            //lblAuthApplicant.Text = "Invalid Applicant EmailId.";
            return false;
        }

        if (TxtApplicantTelephone.Text.Trim().Length == 0)
        {
            divmessage.Attributes.Add("class", "alert alert-danger");
            ShowMessage("", "", "Please Enter Applicant Telephone Number.", "");
            //lblAuthApplicant.Text = "Please Enter Applicant Telephone Number.";
            return false;
        }
        else if (!objAuthorisedDetails.checkNumeric(TxtApplicantTelephone.Text.Trim()))
        {
            divmessage.Attributes.Add("class", "alert alert-danger");
            ShowMessage("", "", "Applicant Telephone Number should be numeric", "");
            //lblAuthApplicant.Text = "Applicant Telephone Number should be numeric";
            return false;
        }

        if (TxtApplicantFax.Text.Trim().Length > 0)
        {
            if (!objAuthorisedDetails.checkNumeric(TxtApplicantFax.Text.Trim()))
            {
                divmessage.Attributes.Add("class", "alert alert-danger");
                ShowMessage("", "", "Applicant Fax Number should be numeric", "");
               // lblAuthApplicant.Text = "Applicant Fax Number should be numeric";
                return false;
            }
        }
        if (TxtApplicantMobile.Text.Trim().Length != 10)
        {
            divmessage.Attributes.Add("class", "alert alert-danger");
            ShowMessage("", "", "Please Enter Applicant Mobile Number.", "");
            //lblAuthApplicant.Text = "Please Enter Applicant Mobile Number.";
            return false;
        }
        else if (!objAuthorisedDetails.checkNumeric(TxtApplicantMobile.Text.Trim()))
        {
            divmessage.Attributes.Add("class", "alert alert-danger");
            ShowMessage("", "", "Applicant Mobile Number should be numeric", "");
            //lblAuthApplicant.Text = "Applicant Mobile Number should be numeric";
            return false;
        }
        return true;
    }

    protected void btnAuthApplicant_Click(object sender, EventArgs e)
    {
        string strCurrentStatus = string.Empty;
        String[] strArr = new string[1];
        string ReffNo = Convert.ToString(ViewState["REFNO"]);
        string strHid = Convert.ToString(ViewState["HID"]);
        HospitalEmpanelmentDataBO_v1 objHospitalEmpanelmentDataBO = new HospitalEmpanelmentDataBO_v1();
        try
        {
            if (ValidateApplicantInfo())
            {
                string cachkey = "EmpanelProviderStatus_" + ReffNo + "_" + strHid;
                if (Cache[cachkey] == null)
                {
                    GetCurrentStatus(ReffNo, strHid);
                }

                strCurrentStatus = (String)Cache[cachkey];
                strCurrentStatus = strCurrentStatus.Replace("\\", "").Trim('"');

                    strArr[0] = "DetailsFacultyFile";

                    string reffno = Convert.ToString(ViewState["REFNO"]);
                    string hid = Convert.ToString(ViewState["HID"]);
                    objHospitalEmpanelmentDataBO.REFNO = reffno;
                    objHospitalEmpanelmentDataBO.HID = Convert.ToInt64(hid);
                    if (DdlApplicantDepartment.SelectedItem.Text.Trim().Length > 3 && !DdlApplicantDepartment.SelectedItem.Text.Contains("Select"))
                    {
                        objHospitalEmpanelmentDataBO.APPLICANT_DEPARTMENT = DdlApplicantDepartment.SelectedItem.Text;
                    }
                    else
                    {
                        objHospitalEmpanelmentDataBO.APPLICANT_DEPARTMENT = "";
                    }
                    objHospitalEmpanelmentDataBO.APPLICANT_NAME = TxtApplicantName.Text.Trim();

                    if (ddlApplicantJobRole.SelectedItem != null)
                    {
                        objHospitalEmpanelmentDataBO.APPLICANT_JOB_ROLE = ddlApplicantJobRole.SelectedItem.Text.Trim();
                    }
                    else
                    {
                        objHospitalEmpanelmentDataBO.APPLICANT_JOB_ROLE = "";
                    }
                    objHospitalEmpanelmentDataBO.APPLICANT_EMAIL_ID = TxtApplicantEmail.Text.Trim();

                    objHospitalEmpanelmentDataBO.APPLICANT_TELEPHONE_NO = TxtApplicantTelephone.Text.Trim();
                    objHospitalEmpanelmentDataBO.APPLICANT_FAX_NO = TxtApplicantFax.Text.Trim();
                    objHospitalEmpanelmentDataBO.APPLICANT_MOBILE_NO = TxtApplicantMobile.Text.Trim();

                    objHospitalEmpanelmentDataBO.DETAILS_FACULTY_FULL_TIME = "";
                    string remarks = "";
                    if (remarks.Length > 500)
                    {
                        remarks = remarks.Substring(0, 496);
                        remarks = remarks + "...";
                    }
                    objHospitalEmpanelmentDataBO.FUTURE_EXPANSION_PLANS = remarks;
                    remarks = "";
                    objHospitalEmpanelmentDataBO.CREATED_BY = "";

                string empanelmentcachkey = "EmpanelData_" + reffno + "_" + strHid;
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
                        objAuthorisedDetails.InsertAuthorizedApplicantInfo(objHospitalEmpanelmentDataBO);
                        divmessage.Attributes.Add("class", "alert alert-success");
                        ShowMessage("Authorized Applicant Information Have Saved For RefNo:" + ReffNo, "", "", "");
                        //lblAuthApplicant.Text = "Authorized Applicant Information Have Saved For RefNo:" + ReffNo;
                        ViewState["ApplicantInfo"] = hidApplicantInfo.Value = ReffNo;
                        //ClientScript.RegisterStartupScript(GetType(), "Load", "<script type='text/javascript'>window.parent.location.href ='" + (QueryStringModule.Encrypt("Stage1.aspx?refno=" + ViewState["REFNO"].ToString()) + "&page=8") + "'; </script>");

                        string url = "Stage1.aspx?refno=" + reffno + "&HID=" + strHid;
                        string encryptedUrl = QueryStringModule.Encrypt(url);
                        encryptedUrl = encryptedUrl + "&page=8";
                        ClientScript.RegisterStartupScript(GetType(), "Load", "<script type='text/javascript'>window.parent.location.href ='" + encryptedUrl + "';</script>");

                    }
                    else
                    {
                        objAuthorisedDetails.InsertAuthorizedApplicantInfo(objHospitalEmpanelmentDataBO);
                        divmessage.Attributes.Add("class", "alert alert-success");
                        ShowMessage("Authorized Applicant Information Have Saved For RefNo:" + ReffNo, "", "", "");
                        //lblAuthApplicant.Text = "Authorized Applicant Information Have Saved For RefNo:" + ReffNo;
                        ViewState["ApplicantInfo"] = hidApplicantInfo.Value = ReffNo;
                        //ClientScript.RegisterStartupScript(GetType(), "Load", "<script type='text/javascript'>window.parent.location.href ='" + (QueryStringModule.Encrypt("Stage1.aspx?refno=" + ViewState["REFNO"].ToString()) + "&page=8") + "'; </script>");

                        string url = "Stage1.aspx?refno=" + reffno + "&HID=" + strHid;
                        string encryptedUrl = QueryStringModule.Encrypt(url);
                        encryptedUrl = encryptedUrl + "&page=8";
                        ClientScript.RegisterStartupScript(GetType(), "Load", "<script type='text/javascript'>window.parent.location.href ='" + encryptedUrl + "';</script>");


                    }
                }
            }
        }
        catch (HttpException ex)
        {
            //lblAuthApplicant.Text = "There seems to be an exception. Please Inform the IT Team.";
            ShowMessage("", "", "", "There seems to be network exception. Please inform the IT team.");
            appErr.Err_Log_Write("Stage6-btnAuthApplicant_Click Error -> " + ex.ToString());
            divmessage.Attributes.Add("class", "alert alert-danger");
        }
        catch (Exception ex)
        {
            //lblAuthApplicant.Text = "There seems to be an exception. Please Inform the IT Team.";
            ShowMessage("", "", "", "There seems to be an exception. ." + ex.Message);
            appErr.Err_Log_Write("Stage6-btnAuthApplicant_Click Error -> " + ex.ToString());
            divmessage.Attributes.Add("class", "alert alert-danger"); 
        }
    }
    protected void btnBack_Click(object sender, EventArgs e)
    {
        //ClientScript.RegisterStartupScript(GetType(), "Load", "<script type='text/javascript'>window.parent.location.href ='" + (QueryStringModule.Encrypt("Stage1.aspx?refno=" + ViewState["REFNO"].ToString()) + "&page=6") + "'; </script>");
        ClientScript.RegisterStartupScript(GetType(), "Load", "<script type='text/javascript'>window.parent.location.href ='" + (QueryStringModule.Encrypt("Stage1.aspx?refno=" + ViewState["REFNO"].ToString() + "&HID=" + ViewState["HID"].ToString()) + "&page=6") + "'; </script>");
    }
}
