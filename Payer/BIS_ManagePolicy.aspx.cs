using Microsoft.Ajax.Utilities;
using Newtonsoft.Json;
using RN.CLAIM_COMMON;
using RN.CLAIM_MODEL;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class BIS_ManagePolicy : BasePage
{
    BIS_MemberDetails_Model objModel_Member = new BIS_MemberDetails_Model();
    Common_Model objModel_Common = new Common_Model();
    HelperDateUI objHelperDateUI = null;
    protected void Page_Load(object sender, EventArgs e)

    {
        if (!IsPostBack)
        {
            ViewState["PolicyMaster"] = null;
            ViewState["PolicyDetails"] = null;
            BindAllDropDownDetails();
            FillPolicyDetails("");
            
        }
    }
    private void BindAllDropDownDetails()
    {
        try
        {
            List<InputData> objinput = new List<InputData>();
            objinput.Add(new InputData { Category = "BIS_DISTRICT" });
            objinput.Add(new InputData { Category = "BIS_BLOCK" });
            objinput.Add(new InputData { Category = "BIS_VILLAGE" });
            objinput.Add(new InputData { Category = "GENDER" });
            objinput.Add(new InputData { Category = "RELATION" });
            objinput.Add(new InputData { Category = "BIS_RATIONCARDTYPE" });
            string jsonString = JsonConvert.SerializeObject(objinput, Newtonsoft.Json.Formatting.Indented);
            List<TwoFieldData> objTwoFields = objModel_Member.BIS_Get_Category_Details(jsonString);
            //BIND ALL BLOCKS       
            BindPolicyYears();
        }
        catch (Exception Ex)
        {

        }
    }
    protected void Btn_CreatePolicy_Click(object sender, EventArgs e)
    {
        try
        {
            objHelperDateUI = new HelperDateUI();
            if (FinalValidation_CreatePolicy())
            {
                //Check Policy Exists in DB
                if (Btn_CreatePolicy.Text.ToLower() == "create")
                {
                    string strPolicyStatus = string.Empty;
                    strPolicyStatus = objModel_Member.ValidatePolicyDetails(txtPolicyCode.Text.Trim(), DdlPolicyYear.SelectedValue.Trim());
                    if (strPolicyStatus.ToUpper()== "EXISTS")
                    {
                        ShowMessage("", "", "", "The selected policy and year already exist. Please review the details.");
                        //Upl_CreatePolicy.Update();
                        MemberBasicDetailsPopExtender.Show();
                    }
                    else
                    {
                        CreateUpdatePolicy();
                    }
                }
                else if (Btn_CreatePolicy.Text.ToLower() == "update")
                {
                    CreateUpdatePolicy();
                }
                else
                {
                    ShowMessage("", "", "", "Policy creation or update failed. Please try again.");
                }
            }
        }
        catch (Exception ex)
        {
            ShowMessage("", "Something went wrong Please reachout to IT team", "", "");
        }
    }

    private void CreateUpdatePolicy()
    {
        //string pmjayDateFormat = "yyyy-MM-dd HH:mm:ss";
        PolicyMaster policyDetails = new PolicyMaster();
        List<PolicyPricing> pricingList = new List<PolicyPricing>();
        policyDetails.PolicyCode = txtPolicyCode.Text.Trim();
        policyDetails.PolicyName = txtPolicyName.Text.Trim();
        policyDetails.PolicyYear = DdlPolicyYear.SelectedValue.Trim();
        policyDetails.PolicyStartDate = objHelperDateUI.IndiaToUS(Txt_PolicyStartDate.Text.Trim());
        policyDetails.PolicyEndDate = objHelperDateUI.IndiaToUS(Txt_PolicyEndDate.Text.Trim());
        policyDetails.EnrollmentStartDate = objHelperDateUI.IndiaToUS(Txt_EnrollmentStartDate.Text.Trim());
        policyDetails.EnrollmentEndDate = objHelperDateUI.IndiaToUS(Txt_EnrollmentEndDate.Text.Trim());
        policyDetails.PolicyStatus = Convert.ToInt16(ddlPolicyStatus.SelectedValue);
        foreach (GridViewRow row in gvPolicyPricing.Rows)
        {
            if (row.RowType == DataControlRowType.DataRow)
            {
                // Read bound fields
                //string period = ((Label)row.Cells[1].Controls[0]).Text; // Or use DataBinder.Eval
                //string type = ((Label)row.Cells[2].Controls[0]).Text;
                string period = gvPolicyPricing.DataKeys[row.RowIndex].Values["Period_ID"].ToString();//row.Cells[1].Text;
                string type = gvPolicyPricing.DataKeys[row.RowIndex].Values["Type_ID"].ToString();//row.Cells[2].Text;
                                                                                                  // Read TextBox values
                HiddenField HdnPricingID = (HiddenField)row.FindControl("HdnPricingID");
                TextBox txtMainPrice = (TextBox)row.FindControl("txtMainPrice");
                TextBox txtBeneficiaryPrice = (TextBox)row.FindControl("txtBeneficiaryPrice");
                TextBox txtRenewalPrice = (TextBox)row.FindControl("txtRenewalPrice");

                PolicyPricing policyPricing = new PolicyPricing
                {
                    PricingId = string.IsNullOrEmpty(HdnPricingID.Value) ? 0 : Convert.ToInt32(HdnPricingID.Value),
                    PolicyCode = txtPolicyCode.Text.Trim(),
                    PeriodYears = period,
                    PolicyCategoryType = type,
                    MainPrice = string.IsNullOrWhiteSpace(txtMainPrice.Text) ? 0 : Convert.ToDecimal(txtMainPrice.Text),
                    BeneficiaryPrice = string.IsNullOrWhiteSpace(txtBeneficiaryPrice.Text) ? 0 : Convert.ToDecimal(txtBeneficiaryPrice.Text),
                    RenewalPrice = string.IsNullOrWhiteSpace(txtRenewalPrice.Text) ? 0 : Convert.ToDecimal(txtRenewalPrice.Text)
                };

                pricingList.Add(policyPricing);
            }
        }
        policyDetails.PolicyPricing = pricingList;
        policyDetails.CreatedBy = Convert.ToString(Session["userid"]);
        policyDetails.CreatedOn = objHelperDateUI.IndiaToUS(DateTime.Now.ToString());
        policyDetails.ModifiedBy = Convert.ToString(Session["userid"]);
        policyDetails.ModifiedOn = objHelperDateUI.IndiaToUS(DateTime.Now.ToString());

        string StrResponse = objModel_Member.InsertOrUpdatePolicyDetails(policyDetails);
        if (StrResponse.ToLower().Contains("success"))
        {
            //RenewalPagePopupExteder.Hide();
            FillPolicyDetails("");
            ShowMessage("Policy has been created/updated successfully", "", "", "");
            Upl_PolicyDetails.Update();
        }
        else
        {
            ShowMessage("", "Something went wrong Please reachout to IT team", "", "");
        }
    }
    private void FillPolicyDetails(string strPolicyCode)
    {
        string condquery = "";
        string zone = "";
        string result;
        DataSet PolicyMaster = null;
        string entitycode = Convert.ToString(Session["entitycode"]);
        string entitytype = Convert.ToString(Session["entitytype"]);
        PolicyMaster = new DataSet();
        try
        {
            result = objModel_Member.FetchPolicyDetails(strPolicyCode, out PolicyMaster);

            if (PolicyMaster != null)
            {
                if (PolicyMaster.Tables.Count > 1)
                {
                    if (PolicyMaster.Tables[0].Rows.Count > 0)  // Vignesh - {User Filter Verification commented for Testing}
                    {
                        //Div_PolicyDetails.Visible = true;
                        GV_PolicyMaster.DataSource = PolicyMaster.Tables[0];
                        GV_PolicyMaster.DataBind();
                        ViewState["PolicyMaster"] = PolicyMaster.Tables[0];
                        ViewState["PolicyDetails"] = PolicyMaster.Tables[1];

                    }
                    else
                    {
                        //Div_PolicyDetails.Visible = false;
                        GV_PolicyMaster.DataSource = null;
                        GV_PolicyMaster.DataBind();
                        //GV_PolicyMaster.Visible = false;
                        //ShowMessage("", "", "", "No Policy Data Available.");
                    }
                }
            }
            else
            {
                GV_PolicyMaster.DataSource = null;
                GV_PolicyMaster.DataBind();
                ShowMessage("", "", "", "No Item To Show.");
            }
        }
        catch (Exception Ex)
        {
            ShowMessage("", "", "", "There Seems to be an Exception. Please Inform the IT Team. " + Ex.ToString());
        }
        finally
        {
            if (PolicyMaster != null) PolicyMaster.Dispose();
        }
        //string cachekey1 = "PayerMembIbxAll_" + Session.SessionID;
        //Cache.Remove(cachekey1);
        //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "parent.resizeCaller();", true);


    }
    private void ShowMessage(string strSuccess, string strInfo, string strWarning, string strDanger)
    {
        if (strSuccess != "")
        {
            Div_AlertSuccess.Visible = true;
            StringBuilder sb = new StringBuilder();
            sb.Append("<ul style='list-style-type:none;padding:0px;'>");
            foreach (string strValue in strSuccess.Split('~'))
            {
                sb.Append("<li>");
                //sb.Append("<i class='fa fa-info-circle' style='padding-top: -1%;'></i>");
                sb.Append("<span Class='form-label small'>" + strValue.Trim() + "</span>");
                sb.Append("</li>");
            }
            sb.Append("</ul>");
            Div_AlertSuccess.InnerHtml = sb.ToString();
        }
        else
        {
            Div_AlertSuccess.Visible = false;
        }

        if (strInfo != "")
        {
            Div_AlertInfo.Visible = true;
            StringBuilder sb = new StringBuilder();
            sb.Append("<ul style='list-style-type:none;padding:0px;'>");
            foreach (string strValue in strInfo.Split('~'))
            {
                sb.Append("<li>");
                //sb.Append("<i class='fa fa-info-circle' style='padding-top: -1%;'></i>");
                sb.Append("<span Class='form-label small'>" + strValue.Trim() + "</span>");
                sb.Append("</li>");
            }
            sb.Append("</ul>");
            Div_AlertInfo.InnerHtml = sb.ToString();
        }
        else
        {
            Div_AlertInfo.Visible = false;
        }

        if (strWarning != "")
        {
            Div_AlertWarning.Visible = true;
            StringBuilder sb = new StringBuilder();
            sb.Append("<ul style='list-style-type:none;padding:0px;'>");
            foreach (string strValue in strWarning.Split('~'))
            {
                sb.Append("<li>");
                //sb.Append("<i class='fa fa-info-circle' style='padding-top: -1%;'></i>");
                sb.Append("<span Class='form-label small'>" + strValue.Trim() + "</span>");
                sb.Append("</li>");
            }
            sb.Append("</ul>");
            Div_AlertWarning.InnerHtml = sb.ToString();
        }
        else
        {
            Div_AlertWarning.Visible = false;
        }

        if (strDanger != "")
        {
            Div_AlertDanger.Visible = true;
            StringBuilder sb = new StringBuilder();
            sb.Append("<ul style='list-style-type:none;padding:0px;'>");
            foreach (string strValue in strDanger.Split('~'))
            {
                sb.Append("<li>");
                //sb.Append("<i class='fa fa-info-circle' style='padding-top: -1%;'></i>");
                sb.Append("<span Class='form-label small'>" + strValue.Trim() + "</span>");
                sb.Append("</li>");
            }
            sb.Append("</ul>");
            Div_AlertDanger.InnerHtml = sb.ToString();
        }
        else
        {
            Div_AlertDanger.Visible = false;
        }
        ScriptManager.RegisterStartupScript(this, this.GetType(), "ViewPopupScript", "showMessage('message');", true);
        Upl_Message.Update();
    }
    protected void GV_PolicyMaster_RowDataBound(object sender, GridViewRowEventArgs e)
    {


    }
    protected void GV_PolicyMaster_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName.ToString() == "View")
            {
                int rowIndex = Convert.ToInt32(e.CommandArgument);
                string strPolicyID = GV_PolicyMaster.DataKeys[rowIndex].Values["POLICY_CODE"].ToString();
                string strPolicyYear = GV_PolicyMaster.DataKeys[rowIndex].Values["POLICY_YEAR"].ToString();
                BindPolicyPopUpdetails(strPolicyID, strPolicyYear);
                EnableDisableFields("View");
                Upl_CreatePolicy.Update();
                MemberBasicDetailsPopExtender.Show();
            }
            else if (e.CommandName.ToString() == "UpdateDetails")
            {
                int rowIndex = Convert.ToInt32(e.CommandArgument);
                string strPolicyID = GV_PolicyMaster.DataKeys[rowIndex].Values["POLICY_CODE"].ToString();
                string strPolicyYear = GV_PolicyMaster.DataKeys[rowIndex].Values["POLICY_YEAR"].ToString();
                BindPolicyPopUpdetails(strPolicyID, strPolicyYear);
                EnableDisableFields("UpdateDetails");
                Upl_CreatePolicy.Update();
                MemberBasicDetailsPopExtender.Show();
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    private void BindPolicyPopUpdetails(string strPolicyID,string strPolicyYear)
    {

        DataTable dtPolicyMaster = ViewState["PolicyMaster"] as DataTable;
        DataTable dtPolicyDetails = ViewState["PolicyDetails"] as DataTable;

        if (dtPolicyMaster != null || dtPolicyDetails != null)
        {
            DataView dvFilteredMaster = new DataView(dtPolicyMaster);
            dvFilteredMaster.RowFilter = "POLICY_CODE = '" + strPolicyID + "' AND POLICY_YEAR='"+ strPolicyYear + "'";

            if (dvFilteredMaster.Count > 0)
            {
                txtPolicyCode.Text = dvFilteredMaster[0]["POLICY_CODE"].ToString();
                txtPolicyName.Text = dvFilteredMaster[0]["POLICY_NAME"].ToString();
                DdlPolicyYear.SelectedValue = dvFilteredMaster[0]["POLICY_YEAR"].ToString();
                Txt_PolicyStartDate.Text = dvFilteredMaster[0]["POLICY_STARTDATE"].ToString();
                Txt_PolicyEndDate.Text = dvFilteredMaster[0]["POLICY_ENDDATE"].ToString();
                Txt_EnrollmentStartDate.Text = dvFilteredMaster[0]["ENROLLMENT_STARTDATE"].ToString();
                Txt_EnrollmentEndDate.Text = dvFilteredMaster[0]["ENROLLMENT_ENDDATE"].ToString();
                ddlPolicyStatus.SelectedValue = dvFilteredMaster[0]["POLICY_STATUS"].ToString();
            }
            else
            {
                // Optional: Clear or show not found
                txtPolicyCode.Text = "";
                txtPolicyName.Text = "";
            }


            DataView dvFilteredDetails = new DataView(dtPolicyDetails);
            dvFilteredDetails.RowFilter = "POLICY_CODE = '" + strPolicyID + "' AND POLICY_YEAR='"+ strPolicyYear + "'";
            gvPolicyPricing.DataSource = dvFilteredDetails;
            gvPolicyPricing.DataBind();
            Upl_CreatePolicy.Update();
            //TxtName.Text = DtResponse_Enrollment.Rows[0]["MEMBER_NAME"].ToString();
            //TxtEnrollId.Text = DtResponse_Enrollment.Rows[0]["ENROLLMENT_ID"].ToString();
            //TxtMemberId.Text = DtResponse_Enrollment.Rows[0]["MEMBER_ID"].ToString();
            //txtFatherName.Text = DtResponse_Enrollment.Rows[0]["FATHER_NAME"].ToString();
            //ddl_vGender.SelectedValue = DtResponse_Enrollment.Rows[0]["GENDER_CODE"].ToString();
            //ddl_vRelation.SelectedValue = DtResponse_Enrollment.Rows[0]["RELATION_CODE"].ToString();           
            //TxtMobile.Text = DtResponse_Enrollment.Rows[0]["MOBILE_NO"].ToString();
            //TxtAadhar.Text = DtResponse_Enrollment.Rows[0]["AADHAAR_NO"].ToString();
            //TxtRationCardNumber.Text = DtResponse_Enrollment.Rows[0]["FAMILY_ID"].ToString();
            //TxtMotherName.Text = DtResponse_Enrollment.Rows[0]["MOTHER_NAME"].ToString();
            //TextEnrollStartDate.Text = Convert.ToDateTime(DtResponse_Enrollment.Rows[0]["ENROLLMENT_STARTDATE"]).ToString("yyyy-MM-dd");
            //TextEnrollEndDate.Text= Convert.ToDateTime(DtResponse_Enrollment.Rows[0]["ENROLLMENT_STARTDATE"]).AddYears(1).ToString("yyyy-MM-dd");          
            //DateTime memberDob;
            //string formattedDOB = "";
            //if (DateTime.TryParse(DtResponse_Enrollment.Rows[0]["DOB"].ToString(), out memberDob))
            //{
            //    formattedDOB = memberDob.ToString("dd/MM/yyyy");
            //}
            //if (formattedDOB != "")
            //{
            //    TxtDoB.Text = formattedDOB;
            //}
            //else
            //{
            //    TxtDoB.Text = DtResponse_Enrollment.Rows[0]["DOB"].ToString();
            //}
            //Txt_Address.Text = DtResponse_Enrollment.Rows[0]["ADDRESS"].ToString();
        }
    }
    private void EnableDisableFields(string type)
    {
        try
        {
            if (type == "New")
            {
                txtPolicyCode.Text = "";
                txtPolicyCode.Enabled = true;
                txtPolicyName.Text = "";
                txtPolicyName.Enabled = true;
                DdlPolicyYear.SelectedValue = "0";
                DdlPolicyYear.Enabled = true;
                Txt_PolicyStartDate.Text = "";
                Txt_PolicyStartDate.Enabled = true;
                Txt_PolicyEndDate.Text = "";
                Txt_PolicyEndDate.Enabled = true;
                Txt_EnrollmentStartDate.Text = "";
                Txt_EnrollmentStartDate.Enabled = true;
                Txt_EnrollmentEndDate.Text = "";
                Txt_EnrollmentEndDate.Enabled = true;
                ddlPolicyStatus.Enabled = true;
                Btn_CreatePolicy.Visible = true;
                Btn_CreatePolicy.Text = "Create";

            }
            else if (type == "View")
            {
                txtPolicyCode.Enabled = false;
                txtPolicyName.Enabled = false;
                DdlPolicyYear.Enabled = false;
                Txt_PolicyStartDate.Enabled = false;
                Txt_PolicyEndDate.Enabled = false;
                Txt_EnrollmentStartDate.Enabled = false;
                Txt_EnrollmentEndDate.Enabled = false;
                ddlPolicyStatus.Enabled = false;
                Btn_CreatePolicy.Visible = false;

            }
            else if (type == "UpdateDetails")
            {
                txtPolicyCode.Enabled = false;
                txtPolicyName.Enabled = true;
                DdlPolicyYear.Enabled = false;
                Txt_PolicyStartDate.Enabled = true;
                Txt_PolicyEndDate.Enabled = true;
                Txt_EnrollmentStartDate.Enabled = true;
                Txt_EnrollmentEndDate.Enabled = true;
                ddlPolicyStatus.Enabled = true;
                Btn_CreatePolicy.Visible = true;
                Btn_CreatePolicy.Text = "Update";
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    private bool FetchMemberEnrollmentDetails(string MemberRegNo, string MemberAadhaarNo, out DataTable DtResponse)
    {
        DtResponse = new DataTable();
        string strResponse = objModel_Member.BIS_Fetch_MemberAadhaarorPMJAY_DataAPI(MemberRegNo, MemberAadhaarNo, "MUHCS", out DtResponse);
        if (strResponse.ToLower() == "success")
            return true;
        else
            return false;
    }
    protected void BtnReset_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.RawUrl);
    }
    protected void Btn_ClosePopup_Click(object sender, EventArgs e)
    {
        MemberBasicDetailsPopExtender.Hide();
        Upl_CreatePolicy.Visible = false;
    }
    protected void Btn_CloseRenewalPop_Click(object sender, EventArgs e)
    {
    }
    protected void Btn_SaveRenewal_Click(object sender, EventArgs e)
    {

    }
    protected void Btn_NewPolicy_Click(object sender, EventArgs e)
    {
        BindPolicyPricing("");
        EnableDisableFields("New");
        Upl_CreatePolicy.Update();
        MemberBasicDetailsPopExtender.Show();

    }
    private void BindPolicyPricing(string strPolicyID)
    {
        DataTable dt = new DataTable();
        if (strPolicyID == "")
        {
            // Sample in-memory data (could come from DB)            
            dt.Columns.Add("PRICING_ID");
            dt.Columns.Add("Period_ID");
            dt.Columns.Add("Period");
            dt.Columns.Add("Type_ID");
            dt.Columns.Add("Type");
            dt.Columns.Add("MainPrice");
            dt.Columns.Add("BeneficiaryPrice");
            dt.Columns.Add("RenewalPrice");
            dt.Rows.Add(0, "1", "1 year", "1", "General", DBNull.Value, DBNull.Value, DBNull.Value);
            dt.Rows.Add(0, "1", "1 year", "2", "Semi Private", DBNull.Value, DBNull.Value, DBNull.Value);
            dt.Rows.Add(0, "1", "1 year", "3", "Private", DBNull.Value, DBNull.Value, DBNull.Value);
            dt.Rows.Add(0, "2", "2 year", "1", "General", DBNull.Value, DBNull.Value, DBNull.Value);
            dt.Rows.Add(0, "2", "2 year", "2", "Semi Private", DBNull.Value, DBNull.Value, DBNull.Value);
            dt.Rows.Add(0, "2", "2 year", "3", "Private", DBNull.Value, DBNull.Value, DBNull.Value);
            dt.Rows.Add(0, "3", "3 year", "1", "General", DBNull.Value, DBNull.Value, DBNull.Value);
            dt.Rows.Add(0, "3", "3 year", "2", "Semi Private", DBNull.Value, DBNull.Value, DBNull.Value);
            dt.Rows.Add(0, "3", "3 year", "3", "Private", DBNull.Value, DBNull.Value, DBNull.Value);
        }
        gvPolicyPricing.DataSource = dt;
        gvPolicyPricing.DataBind();
    }
    protected bool FinalValidation_CreatePolicy()
    {
        DateTime policyStartDate, policyEndDate, EnrollmentStartDate, EnrollmentEndDate;
        decimal mainPrice, beneficiaryPrice, renewalPrice;
        if (string.IsNullOrWhiteSpace(txtPolicyCode.Text))
        {
            ShowMessage("", "", "", "Policy Code is required.");
            MemberBasicDetailsPopExtender.Show();
            return false;
        }
        else if (string.IsNullOrWhiteSpace(txtPolicyName.Text))
        {
            ShowMessage("", "", "", "Policy Name is required.");
            MemberBasicDetailsPopExtender.Show();
            return false;
        }
        else if (string.IsNullOrWhiteSpace(DdlPolicyYear.SelectedValue))
        {
            ShowMessage("", "", "", "Policy Year is required.");
            MemberBasicDetailsPopExtender.Show();
            return false;
        }
        else if (DdlPolicyYear.SelectedValue=="0")
        {
            ShowMessage("", "", "", "Policy Year is required.");
            MemberBasicDetailsPopExtender.Show();
            return false;
        }
        //else if (string.IsNullOrWhiteSpace(Txt_Remarks.Text))
        //{
        //    ShowMessage("", "", "", "Remarks are required.");
        //    MemberBasicDetailsPopExtender.Show();
        //    return false;
        //}
        else if (string.IsNullOrWhiteSpace(Txt_PolicyStartDate.Text) || string.IsNullOrWhiteSpace(Txt_PolicyEndDate.Text))
        {
            ShowMessage("", "", "", "Policy Start and End Dates are required.");
            MemberBasicDetailsPopExtender.Show();
            return false;
        }
        else if (!DateTime.TryParseExact(Txt_PolicyStartDate.Text, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out policyStartDate))
        {
            ShowMessage("", "", "", "Invalid Policy Start Date. Use format dd/MM/yyyy.");
            MemberBasicDetailsPopExtender.Show();
            return false;
        }
        else if (!DateTime.TryParseExact(Txt_PolicyEndDate.Text, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out policyEndDate))
        {
            ShowMessage("", "", "", "Invalid Policy End Date. Use format dd/MM/yyyy.");
            MemberBasicDetailsPopExtender.Show();
            return false;
        }
        else if (policyEndDate < policyStartDate)
        {
            ShowMessage("", "", "", "Policy End Date cannot be earlier than Start Date.");
            MemberBasicDetailsPopExtender.Show();
            return false;
        }
        else if (string.IsNullOrWhiteSpace(Txt_EnrollmentStartDate.Text) || string.IsNullOrWhiteSpace(Txt_EnrollmentEndDate.Text))
        {
            ShowMessage("", "", "", "Enrollment Start and End Dates are required.");
            MemberBasicDetailsPopExtender.Show();
            return false;
        }
        else if (!DateTime.TryParseExact(Txt_EnrollmentStartDate.Text, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out EnrollmentStartDate))
        {
            ShowMessage("", "", "", "Invalid Enrollment Start Date. Use format dd/MM/yyyy.");
            MemberBasicDetailsPopExtender.Show();
            return false;
        }
        else if (!DateTime.TryParseExact(Txt_EnrollmentEndDate.Text, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out EnrollmentEndDate))
        {
            ShowMessage("", "", "", "Invalid Enrollment End Date. Use format dd/MM/yyyy.");
            MemberBasicDetailsPopExtender.Show();
            return false;
        }
        else if (policyEndDate < policyStartDate)
        {
            ShowMessage("", "", "", "Enrollment End Date cannot be earlier than Start Date.");
            MemberBasicDetailsPopExtender.Show();
            return false;
        }
        else if (ddlPolicyStatus.SelectedIndex == 0)
        {
            ShowMessage("", "", "", "Please select a Policy Status.");
            MemberBasicDetailsPopExtender.Show();
            return false;
        }
        else
        {
            foreach (GridViewRow row in gvPolicyPricing.Rows)
            {
                if (row.RowType == DataControlRowType.DataRow)
                {
                    TextBox txtMainPrice = row.FindControl("txtMainPrice") as TextBox;
                    TextBox txtBeneficiaryPrice = row.FindControl("txtBeneficiaryPrice") as TextBox;
                    TextBox txtRenewalPrice = row.FindControl("txtRenewalPrice") as TextBox;

                    if (txtMainPrice == null || txtBeneficiaryPrice == null || txtRenewalPrice == null)
                        continue;

                    if (string.IsNullOrWhiteSpace(txtMainPrice.Text) ||
                        string.IsNullOrWhiteSpace(txtBeneficiaryPrice.Text) ||
                        string.IsNullOrWhiteSpace(txtRenewalPrice.Text))
                    {
                        ShowMessage("", "", "", "Row {" + (row.RowIndex + 1) + "}: All price fields are required.");
                        MemberBasicDetailsPopExtender.Show();
                        return false;
                        //break;
                    }
                    if (!decimal.TryParse(txtMainPrice.Text.Trim(), out mainPrice) || !decimal.TryParse(txtBeneficiaryPrice.Text.Trim(), out beneficiaryPrice) || !decimal.TryParse(txtRenewalPrice.Text.Trim(), out renewalPrice))
                    {
                        ShowMessage("", "", "", "Row {" + (row.RowIndex + 1) + "}: Price fields must be valid numbers.");
                        MemberBasicDetailsPopExtender.Show();
                        return false;
                        //break;
                    }
                }
            }
        }        
        return true;
    }
    private void BindPolicyYears()
    {
        int currentYear = DateTime.Now.Year;
        DdlPolicyYear.Items.Add(new ListItem("Select", "0"));
        for (int i = 0; i < 5; i++)
        {
            int year = currentYear + i;
            DdlPolicyYear.Items.Add(new ListItem(year.ToString(), year.ToString()));            
        }        
        DdlPolicyYear.SelectedValue = "0";
    }
}