using Newtonsoft.Json;
using RN.CLAIM_COMMON;
using RN.CLAIM_MODEL;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class Payer_BISEnableDisableMember : BasePage
{
    BIS_MemberDetails_Model objModel_Member = new BIS_MemberDetails_Model();
    Common_Model objModel_Common = new Common_Model();
    Err_Log appErr = new Err_Log();
    string Status = string.Empty;
    //string strLoginType = string.Empty;
    protected void Page_Load(object sender, EventArgs e)
    {
        //ImageButton BtnHome = (ImageButton)Master.FindControl("ButtonHome");
        //BtnHome.Visible = false;
        //ImageButton btnUserdetails = (ImageButton)Master.FindControl("userdetails1");
        //btnUserdetails.Visible = false;
        //((HtmlControl)Master.FindControl("sidebar")).Visible = false;
        if (!IsPostBack)
        {
            BindAllDropDownDetails();
        }
    }
    protected void btnAdvSearch_Click(object sender, EventArgs e)
    {
        if (FinalValidation_VerifySearch())
        {
            FillMemberDeatails("Search");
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
            objinput.Add(new InputData { Category = "RELATION_TYPE" });
            objinput.Add(new InputData { Category = "FAMILY_TYPE" });
            objinput.Add(new InputData { Category = "BIS_SEARCHBY_DASHBOARD" });
            objinput.Add(new InputData { Category = "REASON" });
            objinput.Add(new InputData { Category = "STATUS" });
            string jsonString = JsonConvert.SerializeObject(objinput, Newtonsoft.Json.Formatting.Indented);
            List<TwoFieldData> objTwoFields = objModel_Member.BIS_Get_Category_Details(jsonString);
            Ddl_VCategory.DataSource = objTwoFields.Where(c => c.Type == "BIS_SEARCHBY_DASHBOARD").ToList();
            Ddl_VCategory.DataTextField = "Text";
            Ddl_VCategory.DataValueField = "Value";
            Ddl_VCategory.DataBind();
            Ddl_VCategory.Items.Insert(0, new ListItem("Select", ""));
            Ddl_VCategory.SelectedValue = "";
            //BIND REASONS FOR THE ENABLING AND DISABLING
            ddl_Reason.DataSource = objTwoFields.Where(c => c.Type == "REASON").ToList();
            ddl_Reason.DataTextField = "Text";
            ddl_Reason.DataValueField = "Value";
            ddl_Reason.DataBind();
            ddl_Reason.Items.Insert(0, new ListItem("Select", ""));
            //BIND STATUS DROPDOWNLIST
            ddl_Status.DataSource = objTwoFields.Where(c => c.Type == "STATUS").ToList();
            ddl_Status.DataTextField = "Text";
            ddl_Status.DataValueField = "Value";
            ddl_Status.DataBind();
            ddl_Status.Items.Insert(0, new ListItem("Select", ""));
            //BIND ALL THE RATION CARD TYPE
            Ddl_RationCardType.DataSource = objTwoFields.Where(c => c.Type == "FAMILY_TYPE").ToList();
            Ddl_RationCardType.DataTextField = "Text";
            Ddl_RationCardType.DataValueField = "Value";
            Ddl_RationCardType.DataBind();
            Ddl_RationCardType.Items.Insert(0, new ListItem("Select", "0"));
            Ddl_RationCardType.SelectedValue = "";

            // Bind Gender DropDownList
            Ddl_Gender.DataSource = objTwoFields.Where(c => c.Type == "GENDER").ToList(); ;
            Ddl_Gender.DataTextField = "Text";
            Ddl_Gender.DataValueField = "Value";
            Ddl_Gender.DataBind();
            // Bind Relation DropDownList
            Ddl_Relation.DataSource = objTwoFields.Where(c => c.Type == "RELATION_TYPE").ToList();
            Ddl_Relation.DataTextField = "Text";
            Ddl_Relation.DataValueField = "Value";
            Ddl_Relation.DataBind();

            DataTable DtResponse_District = new DataTable();
            string strResponse_District = objModel_Common.GetAllDistrict("15", out DtResponse_District);
            if (strResponse_District.ToLower() == "success")
            {
                if (DtResponse_District.Rows.Count > 0)
                {
                    ViewState["BIS_DISTRICT"] = DtResponse_District;
                    DdlDistrict.DataSource = DtResponse_District;
                    DdlDistrict.DataTextField = "DISTRICT_NAME";
                    DdlDistrict.DataValueField = "DISTRICT_CODE";
                    DdlDistrict.DataBind();
                    DdlDistrict.Items.Insert(0, new ListItem("Select", "0"));
                    DdlDistrict.SelectedValue = "0";
                }
            }
            DataTable DtResponse_SubDistrict = new DataTable();
            string strResponse_SubDistrict = objModel_Common.GetAllSubDistrict("", out DtResponse_SubDistrict);
            if (strResponse_SubDistrict.ToLower() == "success")
            {
                if (DtResponse_SubDistrict.Rows.Count > 0)
                {
                    ViewState["BIS_SUBDISTRICT"] = DtResponse_SubDistrict;
                    DdlSubDistrict.DataSource = DtResponse_SubDistrict;
                    DdlSubDistrict.DataTextField = "SUBDISTRICT_NAME";
                    DdlSubDistrict.DataValueField = "SUBDISTRICT_CODE";
                    DdlSubDistrict.DataBind();
                    DdlSubDistrict.Items.Insert(0, new ListItem("Select", "0"));
                    if (DdlSubDistrict.Items.FindByValue("0") != null)
                        DdlSubDistrict.SelectedValue = "0";
                }
            }
            DataTable DtResponse_Block = new DataTable();
            string strResponse_Block = objModel_Common.GetAllBlock("", out DtResponse_Block);
            if (strResponse_Block.ToLower() == "success")
            {
                if (DtResponse_Block.Rows.Count > 0)
                {
                    ViewState["BIS_BLOCKS"] = DtResponse_Block;
                    DdlBlock.DataSource = DtResponse_Block;
                    DdlBlock.DataTextField = "BLOCK_NAME";
                    DdlBlock.DataValueField = "BLOCK_CODE";
                    DdlBlock.DataBind();
                    DdlBlock.Items.Insert(0, new ListItem("Select", "0"));
                    DdlBlock.SelectedValue = "0";
                }
            }

            DataTable DtResponse_Village = new DataTable();
            string strResponse_Village = objModel_Common.GetAllVillage("", out DtResponse_Village);
            if (strResponse_Village.ToLower() == "success")
            {
                if (DtResponse_Village.Rows.Count > 0)
                {
                    ViewState["BIS_VILLAGES"] = DtResponse_Village;
                    ddlVillage.DataSource = DtResponse_Village;
                    ddlVillage.DataTextField = "VILLAGE_NAME";
                    ddlVillage.DataValueField = "VILLAGE_CODE";
                    ddlVillage.DataBind();
                    ddlVillage.Items.Insert(0, new ListItem("Select", "0"));
                    ddlVillage.SelectedValue = "0";
                }
            }
        }
        catch (Exception ex)
        {
            appErr.Err_Log_Write("There seems to be an HttpException. Please inform the IT Team. -> Error : " +ex.ToString());
            ShowMessage("", "", "", "There Seems to be an Exception. Please Inform the IT Team.");
        }

    }
    private void FillMemberDeatails(string strType)
    {
        string condquery = "";
        string btntype = "";
        string zone = "";
        string result;

        DataTable MembDt = null;

        try
        {
            btntype = Convert.ToString(ViewState["btntype"]);
            string entitycode = Convert.ToString(Session["entitycode"]);
            string entitytype = Convert.ToString(Session["entitytype"]);
            string cachekey = "PayerMembIbx_" + Session.SessionID;
            MembDt = new DataTable();
            try
            {
                if (strType.ToLower() == "load")
                {
                    //result = objModel_Member.BIS_Fetch_MembersVerification(entitycode, ViewState["NewEnrollmentID"].ToString(), "", "", "", 0, "", 0, 0, 0, "", "Y", " ", Session["userid"].ToString(), out MembDt);
                    Div_MemberDetails.Visible = false;
                    Div_RemarkDetails.Visible = false;


                }
                else
                {
                    BtnSave.Visible = true;
                    result = objModel_Member.BIS_Fetch_BlocklistMembers(entitycode, Ddl_VCategory.SelectedValue, Txt_VRefID.Text.Trim(), 0, out MembDt);


                    if (MembDt != null)
                    {
                        if (MembDt.Rows.Count == 1)
                        {
                            Div_SelectAll.Visible = false;
                        }
                        else
                        {
                            Div_SelectAll.Visible = true;
                        }
                        if (MembDt.Rows.Count > 0)  //Vignesh - {User Filter Verification commented for Testing}
                        {
                            Div_MemberDetails.Visible = true;
                            GV_MemberDetails.DataSource = MembDt;
                            GV_MemberDetails.DataBind();
                            ViewState["MemberDetails"] = MembDt;
                            Div_RemarkDetails.Visible = true;
                            BtnSave.Visible = true;
                        }
                        else
                        {
                            Div_MemberDetails.Visible = false;
                            GV_MemberDetails.DataSource = null;
                            GV_MemberDetails.DataBind();
                            GV_MemberDetails.Visible = false;
                            Div_RemarkDetails.Visible = false;
                            BtnSave.Visible = false;
                            ShowMessage("", "", "", "No Item To Show.");
                        }
                    }
                    else
                    {
                        GV_MemberDetails.DataSource = null;
                        GV_MemberDetails.DataBind();
                        ShowMessage("", "", "", "No Item To Show.");
                    }

                }
            }
            catch (Exception Ex)
            {
                appErr.Err_Log_Write("There seems to be an HttpException. Please inform the IT Team. -> Error : " + Ex.ToString());
                ShowMessage("", "", "", "There Seems to be an Exception. Please Inform the IT Team.");
            }
            string cachekey1 = "PayerMembIbxAll_" + Session.SessionID;
            Cache.Remove(cachekey1);
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "parent.resizeCaller();", true);
        }
        catch (Exception Ex)
        {
            appErr.Err_Log_Write("There seems to be an HttpException. Please inform the IT Team. -> Error : " + Ex.ToString());
            ShowMessage("", "", "", "There Seems to be an Exception. Please Inform the IT Team.");
        }
        finally
        {
            if (MembDt != null) MembDt.Dispose();
        }
    }
    private bool FinalValidation_VerifySearch()
    {
        //if (!(txtEnrollmentID.Text.Trim().Length > 0 || txtRationCard.Text.Trim().Length > 0 || txtURN.Text.Trim().Length > 0 || txtMuhcs.Text.Trim().Length > 0))
        //{
        //    ShowMessage("", "", "For the search, please enter at least one value.", "");
        //    return false;
        //}
        //return true;
        if (Ddl_VCategory.SelectedValue.Trim() == "")
        {
            ShowMessage("", "", "Please select search by.", "");
            Div_MemberDetails.Visible = false;
            Div_RemarkDetails.Visible = false;
            Txt_VRefID.Text = string.Empty;
            return false;
        }
        if (Txt_VRefID.Text.Trim().Length >= 0 && Txt_VRefID.Text.Trim().Length < 3)
        {
            ShowMessage("", "", "Search by value should be greater then or equal to 3 digit.", "");
            Div_MemberDetails.Visible = false;
            return false;
        }
        return true;
    }
    //private void ShowMessage(string strSuccess, string strInfo, string strWarning, string strDanger)
    //{
    //    if (strSuccess != "")
    //    {
    //        Div_AlertSuccess.Visible = true;
    //        StringBuilder sb = new StringBuilder();
    //        sb.Append("<ul style='list-style-type:none;padding:0px;'>");
    //        foreach (string strValue in strSuccess.Split('~'))
    //        {
    //            sb.Append("<li>");
    //            //sb.Append("<i class='fa fa-info-circle' style='padding-top: -1%;'></i>");
    //            sb.Append("<span Class='form-label small'>" + strValue.Trim() + "</span>");
    //            sb.Append("</li>");
    //        }
    //        sb.Append("</ul>");
    //        Div_AlertSuccess.InnerHtml = sb.ToString();
    //    }
    //    else
    //    {
    //        Div_AlertSuccess.Visible = false;
    //    }

    //    if (strInfo != "")
    //    {
    //        Div_AlertInfo.Visible = true;
    //        StringBuilder sb = new StringBuilder();
    //        sb.Append("<ul style='list-style-type:none;padding:0px;'>");
    //        foreach (string strValue in strInfo.Split('~'))
    //        {
    //            sb.Append("<li>");
    //            //sb.Append("<i class='fa fa-info-circle' style='padding-top: -1%;'></i>");
    //            sb.Append("<span Class='form-label small'>" + strValue.Trim() + "</span>");
    //            sb.Append("</li>");
    //        }
    //        sb.Append("</ul>");
    //        Div_AlertInfo.InnerHtml = sb.ToString();
    //    }
    //    else
    //    {
    //        Div_AlertInfo.Visible = false;
    //    }

    //    if (strWarning != "")
    //    {
    //        Div_AlertWarning.Visible = true;
    //        StringBuilder sb = new StringBuilder();
    //        sb.Append("<ul style='list-style-type:none;padding:0px;'>");
    //        foreach (string strValue in strWarning.Split('~'))
    //        {
    //            sb.Append("<li>");
    //            //sb.Append("<i class='fa fa-info-circle' style='padding-top: -1%;'></i>");
    //            sb.Append("<span Class='form-label small'>" + strValue.Trim() + "</span>");
    //            sb.Append("</li>");
    //        }
    //        sb.Append("</ul>");
    //        Div_AlertWarning.InnerHtml = sb.ToString();
    //    }
    //    else
    //    {
    //        Div_AlertWarning.Visible = false;
    //    }

    //    if (strDanger != "")
    //    {
    //        Div_AlertDanger.Visible = true;
    //        StringBuilder sb = new StringBuilder();
    //        sb.Append("<ul style='list-style-type:none;padding:0px;'>");
    //        foreach (string strValue in strDanger.Split('~'))
    //        {
    //            sb.Append("<li>");
    //            //sb.Append("<i class='fa fa-info-circle' style='padding-top: -1%;'></i>");
    //            sb.Append("<span Class='form-label small'>" + strValue.Trim() + "</span>");
    //            sb.Append("</li>");
    //        }
    //        sb.Append("</ul>");
    //        Div_AlertDanger.InnerHtml = sb.ToString();
    //    }
    //    else
    //    {
    //        Div_AlertDanger.Visible = false;
    //    }
    //    ScriptManager.RegisterStartupScript(this, this.GetType(), "ViewPopupScript", "showMessage('message');", true);
    //    Upl_Message.Update();
    //}
    protected void BtnReset_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.RawUrl);
    }
    protected void BtnSave_OnClick(object sender, EventArgs e)
    {
        try
        {
            if (FinalSubmitValidation())
            {
                List<BISMembersStatus> selectedMemberIDs = new List<BISMembersStatus>();
                string selectedStatus = ddl_Status.SelectedValue;
                foreach (GridViewRow row in GV_MemberDetails.Rows)
                {
                    CheckBox chkSelect = (CheckBox)row.FindControl("chkSelect");
                    if (chkSelect.Checked)
                    {
                        BISMembersStatus blockMembers = new BISMembersStatus();
                        blockMembers.EnrollmentId = GV_MemberDetails.DataKeys[row.RowIndex].Values["ENROLLMENT_ID"].ToString();
                        blockMembers.BISMembersId = GV_MemberDetails.DataKeys[row.RowIndex].Values["MEMBER_ID"].ToString();
                        blockMembers.Status = selectedStatus;
                        blockMembers.Reason = txtReason.Text.ToString();
                        blockMembers.MUHCSId = GV_MemberDetails.DataKeys[row.RowIndex].Values["MUCHS_ID"].ToString();
                        blockMembers.CreatedBy = Session["userid"].ToString();
                        selectedMemberIDs.Add(blockMembers);
                    }
                }
                string Msg = objModel_Member.BIS_Update_EnableOrDisAbleMembers(selectedMemberIDs);
                BtnSave.Visible = false;
                FillMemberDeatails("load");
                if (Msg.Contains("Unsuccess"))
                {
                    ShowMessage("", "", "Somthing went wrong! Please reach out to IT Team", "");
                }
                else
                {
                    ShowMessage("Member" + " " + ddl_Status.SelectedItem.ToString() + "d" + " " + "successfully", "", "", "");
                }
                ddl_Status.SelectedValue = "";
                ddl_Reason.SelectedValue = "";
                txtReason.Text = string.Empty;
                Ddl_VCategory.ClearSelection();
                Txt_VRefID.Text = string.Empty;
                //FillMemberDeatails("load");
            }

        }
        catch (Exception Ex)
        {
            appErr.Err_Log_Write("There seems to be an HttpException. Please inform the IT Team. -> Error : " + Ex.ToString());
            ShowMessage("", "", "", "There Seems to be an Exception. Please Inform the IT Team.");
        }

    }
    protected bool FinalSubmitValidation()
    {
        int checkedCount = 0;  // Initialize a counter to track checked rows

        foreach (GridViewRow row in GV_MemberDetails.Rows)
        {
            CheckBox chkSelect = (CheckBox)row.FindControl("chkSelect");
            if (chkSelect.Checked)
            {
                // Increment the counter when the checkbox is checked
                checkedCount++;
            }
        }
        if (checkedCount == 0)
        {
            ShowMessage("", "Please select user", "", "");
            return false;
        }
        if (ddl_Status.SelectedValue.ToString() == "" && ddl_Reason.SelectedValue.ToString() == "" && txtReason.Text.Length <= 0)
        {
            ShowMessage("", "Please select the mandatory fields", "", "");
            return false;
        }
        else
        {
            if (ddl_Status.SelectedValue.ToString() == "")
            {
                ShowMessage("", "Please select the status", "", "");
                return false;
            }
            checkedCount = 0;
            foreach (GridViewRow row in GV_MemberDetails.Rows)
            {
                CheckBox chkSelect = (CheckBox)row.FindControl("chkSelect");
                if (chkSelect.Checked)
                {
                    string status = GV_MemberDetails.DataKeys[row.RowIndex].Values["ENROLLMENT_STATUS"].ToString();
                    if (ddl_Status.SelectedValue.ToString() == status)
                    {
                        checkedCount++;
                    }
                }
            }
            if (checkedCount > 0)
            {
                ShowMessage("", "Please select another status", "", "");
                return false;
            }
            if (ddl_Reason.SelectedValue.ToString() == "D")
            {
                ShowMessage("", "Please select the reason", "", "");
                return false;
            }           
            if (txtReason.Text.Length <= 0)
            {
                ShowMessage("", "Please enter the reason", "", "");
                return false;
            }
        }

        return true;
    }
    protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
    {
        Status = ddl_Status.SelectedValue;
        if (Status == "A")
        {
            divReason.Visible = false;
        }
        else
        {
            divReason.Visible = true;
        }
    }
    protected void ddlReason_SelectedIndexChanged(object sender, EventArgs e)
    {
        Status = ddl_Status.SelectedValue;
    }
    protected void GV_MemberDetails_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName == "View")
            {
                int rowIndex = Convert.ToInt32(e.CommandArgument);
                string strMemberID = GV_MemberDetails.DataKeys[rowIndex].Values["MEMBER_ID"].ToString();
                BindMemberDetails(strMemberID);
                FillMemberAttchmentDetails(strMemberID);
                DisableFields();
                Upl_MemberModel.Update();
                MemberBasicDetailsPopExtender.Show();
            }
        }
        catch (Exception ex)
        {
            appErr.Err_Log_Write("There seems to be an HttpException. Please inform the IT Team. -> Error : " + ex.ToString());
            ShowMessage("", "", "", "There Seems to be an Exception. Please Inform the IT Team.");
        }
    }
    protected void GV_MemberDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {


    }
    private void BindMemberDetails(string MemberRegNo)
    {
        DataTable DtResponse_Enrollment = new DataTable();
        if (FetchMemberEnrollmentDetails(MemberRegNo, "", out DtResponse_Enrollment))
        {
            if (DtResponse_Enrollment.Rows.Count > 0)
            {
                Txt_MemberName.Text = DtResponse_Enrollment.Rows[0]["MEMBER_NAME"].ToString();
                Txt_FamilyID.Text = DtResponse_Enrollment.Rows[0]["FAMILY_ID"].ToString();
                Txt_MemberID.Text = DtResponse_Enrollment.Rows[0]["MEMBER_ID"].ToString();
                Txt_FatherSpouse.Text = DtResponse_Enrollment.Rows[0]["FATHER_NAME"].ToString();
                Ddl_Gender.SelectedValue = DtResponse_Enrollment.Rows[0]["GENDER_CODE"].ToString();
                Ddl_Relation.SelectedValue = DtResponse_Enrollment.Rows[0]["RELATION_CODE"].ToString();
                DdlDistrict.SelectedValue = DtResponse_Enrollment.Rows[0]["DISTRICT_CODE"].ToString();
                DdlSubDistrict.SelectedValue = DtResponse_Enrollment.Rows[0]["SUBDISTRICT_CODE"].ToString();
                DdlBlock.SelectedValue = DtResponse_Enrollment.Rows[0]["BLOCK_CODE"].ToString();
                ddlVillage.SelectedValue = DtResponse_Enrollment.Rows[0]["VILLAGE_CODE"].ToString();
                Ddl_RationCardType.SelectedValue = DtResponse_Enrollment.Rows[0]["Ration_Card_Type"].ToString();
                Txt_MobileNumber.Text = DtResponse_Enrollment.Rows[0]["MOBILE_NO"].ToString();
                Txt_AadhaarNumber_Add.Text = DtResponse_Enrollment.Rows[0]["AADHAAR_NO"].ToString();
                Txt_RationCardNumber.Text = DtResponse_Enrollment.Rows[0]["FAMILY_ID"].ToString();
                Txt_MotherName.Text = DtResponse_Enrollment.Rows[0]["MOTHER_NAME"].ToString();
                Txt_PINCode.Text = DtResponse_Enrollment.Rows[0]["PINCODE"].ToString();
                //ddlGender.Text = DtResponse_Enrollment.Rows[0]["GENDER"].ToString();
                DateTime memberDob;
                string formattedDOB = "";
                if (DateTime.TryParse(DtResponse_Enrollment.Rows[0]["DOB"].ToString(), out memberDob))
                {
                    formattedDOB = memberDob.ToString("dd/MM/yyyy");
                }
                if (formattedDOB != "")
                {
                    Txt_DOB.Text = formattedDOB;
                }
                else
                {
                    Txt_DOB.Text = DtResponse_Enrollment.Rows[0]["DOB"].ToString();
                }
                TxtAddress.Text = DtResponse_Enrollment.Rows[0]["ADDRESS"].ToString();
                DisableFields();
            }
        }
    }
    private void DisableFields()
    {
        Txt_MemberName.Enabled = false;
        Txt_FamilyID.Enabled = false;
        Txt_MemberID.Enabled = false;
        Txt_FatherSpouse.Enabled = false;
        Ddl_Gender.Enabled = false;
        Ddl_Relation.Enabled = false;
        DdlDistrict.Enabled = false;
        DdlSubDistrict.Enabled = false;
        DdlBlock.Enabled = false;
        ddlVillage.Enabled = false;
        Ddl_RationCardType.Enabled = false;
        Txt_MobileNumber.Enabled = false;
        Txt_AadhaarNumber_Add.Enabled = false;
        Txt_RationCardNumber.Enabled = false;
        Txt_MotherName.Enabled = false;
        Txt_PINCode.Enabled = false;
        Txt_DOB.Enabled = false;
        TxtAddress.Enabled = false;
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

    private void FillMemberAttchmentDetails(string MemberRegNo)
    {
        string result;
        DataTable MembDt = null;
        try
        {
            result = objModel_Member.BIS_FetchMemberAttachmentDetails(MemberRegNo, out MembDt);
            if (MembDt != null)
            {
                if (MembDt.Rows.Count > 0)  //Vignesh - {User Filter Verification commented for Testing}
                {
                    Div_Attachment_PopUp.Visible = true;
                    Grd_MemberAttachment.Visible = true;
                    Grd_MemberAttachment.DataSource = MembDt;
                    Grd_MemberAttachment.DataBind();
                    ViewState["MemberAttachment"] = MembDt;
                }
                else
                {
                    Div_Attachment_PopUp.Visible = false;
                    Grd_MemberAttachment.Visible = false;
                    Grd_MemberAttachment.DataSource = null;
                    Grd_MemberAttachment.DataBind();
                    Grd_MemberAttachment.Visible = false;
                }
            }
            else
            {
                Grd_MemberAttachment.DataSource = null;
                Grd_MemberAttachment.DataBind();

            }
        }
        catch (Exception ex)
        {
            appErr.Err_Log_Write("There seems to be an HttpException. Please inform the IT Team. -> Error : " + ex.ToString());
            ShowMessage("", "", "", "There Seems to be an Exception. Please Inform the IT Team.");
        }

    }
    protected void Grd_MemberAttachment_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            int rowIndex = Convert.ToInt32(e.CommandArgument);
            switch (e.CommandName.ToString())
            {
                case "View":
                    {
                        if (rowIndex >= 0 && rowIndex < Grd_MemberAttachment.Rows.Count)
                        {
                            //GridViewRow row = Grd_MemberAttachment.Rows[rowIndex];
                            string SaveLocation = ConfigurationManager.AppSettings["PayerMemberLocation"];
                            string strFileName = Grd_MemberAttachment.DataKeys[rowIndex].Values["FileName"].ToString();
                            string path = SaveLocation + strFileName;
                            System.IO.FileInfo file = new System.IO.FileInfo(path);

                            if (file.Exists)
                            {
                                try
                                {
                                    // Make sure the response is completely cleared before setting headers
                                    Response.Clear();  // Clear any previous content and headers

                                    // Set the content type and headers
                                    Response.ContentType = "application/octet-stream"; // Set the content type
                                    Response.AppendHeader("Content-Disposition", "attachment; filename=" + strFileName);
                                    Response.AppendHeader("Content-Length", new FileInfo(path).Length.ToString());

                                    // Transmit the file to the client
                                    Response.TransmitFile(path);

                                    // Ensure that the response is sent immediately
                                    Response.Flush(); // Flush the response buffer
                                    HttpContext.Current.ApplicationInstance.CompleteRequest(); // End the request without further processing
                                }
                                catch (Exception ex)
                                {
                                    appErr.Err_Log_Write("There seems to be an HttpException. Please inform the IT Team. -> Error : " + ex.ToString());
                                    ShowMessage("", "", "", "There Seems to be an Exception. Please Inform the IT Team.");
                                }
                                //if (System.IO.File.Exists(path))
                                //{
                                //    Response.ContentType = "application/octet-stream";
                                //    Response.AddHeader("Content-Disposition", "attachment; filename=" + path);
                                //    Response.TransmitFile(path);
                                //    Response.Flush();
                                //    //System.IO.File.Delete(filePath);


                                //    //Response.ContentType = "application/octet-stream";
                                //    //Response.AppendHeader("Content-Disposition", "attachment; filename=" + strFileName);
                                //    //Response.TransmitFile(path);
                                //    ////Response.End();
                                //    //HttpContext.Current.ApplicationInstance.CompleteRequest();
                                //}
                                //else
                                //{
                                //    //Response.Write("File not found.");
                                //}

                                //string filePath = Context.Server.MapPath(path);
                                //// Set the appropriate content type
                                ////Context.Response.ContentType = "application/pdf";  // Use the correct MIME type
                                //Context.Response.AddHeader("Content-Disposition", "inline; filename=" + System.IO.Path.GetFileName(filePath));
                                //// Send the file to the client
                                //Context.Response.TransmitFile(filePath);
                                //Context.Response.End();
                                //Response.Clear();
                                //Response.ContentType = "application/octet-stream";
                                //Response.AddHeader("Content-Disposition", "attachment; filename=" + file.Name);
                                //Response.AddHeader("Content-Length", file.Length.ToString());
                                //Response.TransmitFile(file.FullName);
                                ////Response.End();
                                //HttpContext.Current.ApplicationInstance.CompleteRequest();

                                //Response.Clear();
                                //Response.ContentType = "application/octet-stream"; // For any file type
                                //Response.AddHeader("Content-Disposition", "attachment; filename=" + strFileName);
                                //Response.AddHeader("Content-Length", new FileInfo(filePath).Length.ToString());
                                //Response.TransmitFile(filePath);
                                //Response.End();
                            }
                            else
                            {
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.alert('This file does not exist.');", true);
                            }
                        }
                        break;
                    }
                case "Download":
                    {
                        if (rowIndex >= 0 && rowIndex < Grd_MemberAttachment.Rows.Count)
                        {
                            string fileName = Grd_MemberAttachment.DataKeys[rowIndex].Values["FileName"].ToString();
                            string filePath = Grd_MemberAttachment.DataKeys[rowIndex].Values["Filepath"].ToString();
                            // filePath = @"D:\pdftest\test.pdf"; // Your file path (replace with dynamic value)

                            if (!string.IsNullOrWhiteSpace(filePath))
                            {
                                string downloadUrl = ResolveUrl("~/Payer/Download_eKycFile.aspx?viewmode=view&filepath=" + Server.UrlEncode(filePath) + "&filename=" + Server.UrlEncode(fileName));

                                string script = "window.open('" + downloadUrl + "', '_blank');";
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "OpenFileInNewTab", script, true);
                                //string downloadUrl = ResolveUrl("~/Payer/Download_eKycFile.aspx?filepath=" +
                                //    Server.UrlEncode(filePath) +
                                //    "&filename=" + Server.UrlEncode(fileName));

                                //string script = "window.location.href = '" + downloadUrl + "';";
                                //ScriptManager.RegisterStartupScript(this, this.GetType(), "DownloadFile", script, true);
                                //// Encode the file path
                                //string fileUrl = ResolveUrl("~/FileHandler.ashx?file=" + HttpUtility.UrlEncode(filePath));

                                //// Open the PDF in a new tab using window.open, and ensure it doesn't affect the popup
                                //string script = "window.open('" + fileUrl + "', '_blank');";
                                //ScriptManager.RegisterStartupScript(this, this.GetType(), "OpenFileInNewTab", script, true);

                            }
                            else
                            {
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "FileNotFound",
                                    "alert('File not found!');", true);
                            }
                        }
                        MemberBasicDetailsPopExtender.Show();
                        break;
                    }
            }
        }
        catch (Exception ex)
        {
            appErr.Err_Log_Write("There seems to be an HttpException. Please inform the IT Team. -> Error : " + ex.ToString());
            ShowMessage("", "", "", "There Seems to be an Exception. Please Inform the IT Team.");
        }
    }
    protected void Grd_MemberAttachment_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (!IsCallback)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    //HiddenField _Hdn_AttachmentMandatory = (HiddenField)e.Row.FindControl("Hdn_AttachmentMandatory");
                    //Label _Lbl_AttachmentMandatory = (Label)e.Row.FindControl("Lbl_AttachmentMandatory");
                    //if (_Hdn_AttachmentMandatory.Value == "Y")
                    //{
                    //    _Lbl_AttachmentMandatory.Visible = true;
                    //}
                    //else
                    //{
                    //    _Lbl_AttachmentMandatory.Visible = false;
                    //}
                    //HyperLink hyper = (HyperLink)e.Row.Cells[1].Controls[0];
                    //string url = hyper.NavigateUrl.ToString();
                    //hyper.NavigateUrl = QueryStringModule.Encrypt(url);
                }
            }
            catch (HttpException ex)
            {
                appErr.Err_Log_Write("There seems to be an HttpException. Please inform the IT Team. -> Error : " + ex.ToString());
                ShowMessage("", "", "", "There Seems to be an Exception. Please Inform the IT Team.");
            }
            catch (Exception ex)
            {
                appErr.Err_Log_Write("There seems to be an HttpException. Please inform the IT Team. -> Error : " + ex.ToString());
                ShowMessage("", "", "", "There Seems to be an Exception. Please Inform the IT Team.");
            }
            finally
            {
            }
        }
    }
    protected void Btn_CloseMemberPopup_Click(object sender, EventArgs e)
    {
        MemberBasicDetailsPopExtender.Hide();
        Upl_MemberModel.Visible = false;
    }
}