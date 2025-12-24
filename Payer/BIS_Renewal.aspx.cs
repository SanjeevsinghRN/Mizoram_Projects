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
using System.Web.UI.WebControls;

public partial class Payer_BIS_Renewal :BasePage
{
    BIS_MemberDetails_Model objModel_Member = new BIS_MemberDetails_Model();
    Common_Model objModel_Common = new Common_Model();
    Err_Log appErr = new Err_Log();
    protected void Page_Load(object sender, EventArgs e)   
    {
        if (!IsPostBack)
        {
            BindAllDropDownDetails();
            RenewalPagePopupExteder.Hide();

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
            string jsonString = JsonConvert.SerializeObject(objinput, Newtonsoft.Json.Formatting.Indented);
            List<TwoFieldData> objTwoFields = objModel_Member.BIS_Get_Category_Details(jsonString);

            //Bind the Search Category 
            Ddl_VCategory.DataSource = objTwoFields.Where(c => c.Type == "BIS_SEARCHBY_DASHBOARD").ToList();
            Ddl_VCategory.DataTextField = "Text";
            Ddl_VCategory.DataValueField = "Value";
            Ddl_VCategory.DataBind();
            Ddl_VCategory.Items.Insert(0, new ListItem("Select", ""));
            Ddl_VCategory.SelectedValue = "";           

            //BIND ALL THE RATION CARD TYPE
            Ddl_RationCardType.DataSource = objTwoFields.Where(c => c.Type == "FAMILY_TYPE").ToList();
            Ddl_RationCardType.DataTextField = "Text";
            Ddl_RationCardType.DataValueField = "Value";
            Ddl_RationCardType.DataBind();
            Ddl_RationCardType.Items.Insert(0, new ListItem("", "0"));
            Ddl_RationCardType.SelectedValue = "";


            // Bind Gender DropDownList
            Ddl_Gender.DataSource = objTwoFields.Where(c => c.Type == "GENDER").ToList(); ;
            Ddl_Gender.DataTextField = "Text";
            Ddl_Gender.DataValueField = "Value";
            Ddl_Gender.DataBind();
            ddl_vGender.DataSource = objTwoFields.Where(c => c.Type == "GENDER").ToList(); ;
            ddl_vGender.DataTextField = "Text";
            ddl_vGender.DataValueField = "Value";
            ddl_vGender.DataBind();
            //ddl_vGender.DataSource = objTwoFields.Where(c => c.Type == "GENDER").ToList(); ;
            //ddl_vGender.DataTextField = "Text";
            //ddl_vGender.DataValueField = "Value";
            //ddl_vGender.DataBind();

            // Bind Relation DropDownList
            Ddl_Relation.DataSource = objTwoFields.Where(c => c.Type == "RELATION_TYPE").ToList();
            Ddl_Relation.DataTextField = "Text";
            Ddl_Relation.DataValueField = "Value";
            Ddl_Relation.DataBind();
            ddl_vRelation.DataSource = objTwoFields.Where(c => c.Type == "RELATION_TYPE").ToList();
            ddl_vRelation.DataTextField = "Text";
            ddl_vRelation.DataValueField = "Value";
            ddl_vRelation.DataBind();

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
        catch (Exception Ex)
        {
            appErr.Err_Log_Write("There seems to be an HttpException. Please inform the IT Team. -> Error : " + Ex.ToString());
            ShowMessage("", "", "", "There Seems to be an Exception. Please Inform the IT Team.");
        }
    }
    protected void btnAdvSearch_Click(object sender, EventArgs e)
    {
        if (FinalValidation_VerifySearch())
        {
            FillMemberDeatails("Search");
        }
    }
    private bool FinalValidation_VerifySearch()
    {
        //if (!(txtEnrollmentID.Text.Trim().Length > 0 || txtRationCard.Text.Trim().Length > 0 || txtURN.Text.Trim().Length > 0 || txtMuhcs.Text.Trim().Length > 0))
        //{
        //    ShowMessage("", "", "For the search, please enter at least one value.", "");
        //    return false;
        //}
        if (Ddl_VCategory.SelectedValue.Trim() == "")
        {
            ShowMessage("", "", "Please select search by.", "");
            Div_MemberDetails.Visible = false;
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



                }
                else
                {
                    //result = objModel_Member.BIS_Fetch_BlocklistMembers(entitycode, txtEnrollmentID.Text.Trim(), txtURN.Text.Trim(), txtRationCard.Text.Trim(), " ", 0, " ", 0, 0, 0, "", txtMuhcs.Text.Trim(), "O", " ",Session["userid"].ToString(), out MembDt);
                    result = objModel_Member.BIS_Fetch_BlocklistMembers(entitycode,Ddl_VCategory.SelectedValue, Txt_VRefID.Text.Trim(),0, out MembDt);

                    if (MembDt != null)
                    {

                        if (MembDt.Rows.Count > 0)  //Vignesh - {User Filter Verification commented for Testing}
                        {
                            Div_MemberDetails.Visible = true;
                            GV_MemberDetails.DataSource = MembDt;
                            GV_MemberDetails.DataBind();
                            GV_MemberDetails.Visible = true;
                        }
                        else
                        {
                            GV_MemberDetails.DataSource = null;
                            GV_MemberDetails.DataBind();
                            Div_MemberDetails.Visible = false;
                            GV_MemberDetails.Visible = false;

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
    //protected void GV_MemberDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    //{
    //    if (e.Row.RowType == DataControlRowType.DataRow)
    //    {
    //        var renewalStatus = e.Row.Cells[8].Text;

    //        for (int i = 0; i < GV_MemberDetails.Columns.Count; i++)
    //        {
    //            if (renewalStatus == "Renewed")
    //            {
    //                foreach (Control ctrl in e.Row.Cells[i].Controls)
    //                {
    //                    if (ctrl is WebControl)
    //                    {
    //                        ((WebControl)ctrl).Enabled = false;
    //                    }                     
    //                }
    //            }
    //        }
    //    }


    //}
    protected void GV_MemberDetails_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName.ToString() == "View")
            {
                int rowIndex = Convert.ToInt32(e.CommandArgument);
                string strMemberID = GV_MemberDetails.DataKeys[rowIndex].Values["MEMBER_ID"].ToString();
                BindMemberDetails(strMemberID);
                FillMemberAttchmentDetails(strMemberID);
                DisableFields("View");
                Upl_MemberModel.Update();
                MemberBasicDetailsPopExtender.Show();
            }
            else if(e.CommandName.ToString()== "RenewEnrollment")
            {
                int rowIndex = Convert.ToInt32(e.CommandArgument);
                string strMemberID = GV_MemberDetails.DataKeys[rowIndex].Values["MEMBER_ID"].ToString();
                BindRenewalPopUpdetails(strMemberID);
                DisableFields("Enrollment");
                //BindAllDropDownDetails();
                RenewalPagePopupExteder.Show();
                UpdatePanel1.Update();
            }
        }
        catch (Exception ex)
        {
            appErr.Err_Log_Write("There seems to be an HttpException. Please inform the IT Team. -> Error : " + ex.ToString());
            ShowMessage("", "", "", "There Seems to be an Exception. Please Inform the IT Team.");
        }
    }
    protected void Ddl_Plan_SelectedIndexChanged(object sender, EventArgs e)
    {
        Div_PaymentMode.Style.Remove("display");
        //Div_PaymentMode.Style.Add("display","block");
        Div_PayPremium.Style.Remove("display");
        RenewalPagePopupExteder.Show();
        //Div_PayPremium.Style.Add("display", "block");
    }
    protected void Btn_PayPremium_Click(object sender, EventArgs e)
    {
        Div_Plan.Visible = false;
        Button2.Visible = true;
        UpdatePanel1.Update();


        if (Ddl_Plan.SelectedValue == "")
        {
            ShowMessage("", "", "Please select plan.", "");
            return;
        }
        else if (Rbl_PaymentMode.SelectedValue == "")
        {
            ShowMessage("", "", "Please select payment mode.", "");
            return;
        }
        //else if (Session["userRole"].ToString().Trim() == "SHA DEO" && Session["BISLoginType"].ToString() == "O" && Txt_OfflineEnrollID.Text.Length < 5)
        //{
        //    ShowMessage("", "", "Please enter offline enrollment ID.", "");
        //    return;
        //}
        else
        {
            //List<BIS_MEMBER_PAYMENT_DETAILS> objLstPaymentDtls = new List<BIS_MEMBER_PAYMENT_DETAILS>();
            string strRefID = GenerateRandomString(16);
            ViewState["PaymentRefID"] = strRefID;
            BIS_MEMBER_PAYMENT_DETAILS objPaymentDtls = new BIS_MEMBER_PAYMENT_DETAILS();
            objPaymentDtls.Userid = Convert.ToString(Session["userid"]);
            objPaymentDtls.AadharNumber = Txt_AadhaarNumber_Add.Text.Trim();
            objPaymentDtls.FamilyId = TxtRationCardNumber.Text.Trim();
            objPaymentDtls.PaymentReferenceNumber = strRefID;
            objPaymentDtls.PaymentStatus = "S";
            objPaymentDtls.PaymentType = Rbl_PaymentMode.SelectedValue.Trim();
            objPaymentDtls.PaymentDate = DateTime.Now;
            switch (Ddl_Plan.SelectedValue)
            {
                case "1":
                    objPaymentDtls.Amount = 2500;
                    break;
                //case "S":
                //    objPaymentDtls.Amount = 5000;
                //    break;
                //case "P":
                //    objPaymentDtls.Amount = 10000;
                //    break;
            }
            objPaymentDtls.PlanType = Ddl_Plan.SelectedValue.Trim();
            objPaymentDtls.PlanDescription = Ddl_Plan.SelectedItem.Text.Trim();
            objPaymentDtls.IpAddress = "192.168.1.1";
            objPaymentDtls.EnrollmentStatus = "";
            objPaymentDtls.EnrollmentId = "";
            objPaymentDtls.Comments = "Renewal of the policy of"+ TxtEnrollId.Text.ToString();
            objPaymentDtls.CreatedBy = Convert.ToString(Session["userid"]);
            //objLstPaymentDtls.Add(objPaymentDtls);
            string strAppResponse = objModel_Member.BIS_Insert_Member_Payment_Details(objPaymentDtls);
            if (strAppResponse.ToLower().Contains("success"))
            {
                string Member_Registration_Id = TxtMemberId.Text.ToString();
                DateTime RenewalDate = Convert.ToDateTime(TextEnrollEndDate.Text);
                string StrResponse = objModel_Member.BIS_RenewalEnrollment(Member_Registration_Id, RenewalDate);
                if (StrResponse.ToLower().Contains("success"))
                {
                    RenewalPagePopupExteder.Hide();
                    ShowMessage("Renewal has been done successfully", "", "", "");
                    FillMemberDeatails("SUBMIT");
                    Upl_Member.Update();

                }
                else
                {
                    ShowMessage("", "Something went wrong Please reachout to IT team", "", "");

                }

            }
            else
            {
                ShowMessage("", "Payment went wrong, Please try again!!", "", "");
            }

        }
    }
    static string GenerateRandomString(int length)
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
        Random random = new Random();
        char[] stringChars = new char[length];
        for (int i = 0; i < length; i++)
        {
            stringChars[i] = chars[random.Next(chars.Length)];
        }
        return new string(stringChars);
    }

    private void BindRenewalPopUpdetails(string MemberRegNo)
        {
        DataTable DtResponse_Enrollment = new DataTable();
        if (FetchMemberEnrollmentDetails(MemberRegNo, "", out DtResponse_Enrollment))
        {
            if (DtResponse_Enrollment.Rows.Count > 0)
            {
                TxtName.Text = DtResponse_Enrollment.Rows[0]["MEMBER_NAME"].ToString();
                TxtEnrollId.Text = DtResponse_Enrollment.Rows[0]["ENROLLMENT_ID"].ToString();
                TxtMemberId.Text = DtResponse_Enrollment.Rows[0]["MEMBER_ID"].ToString();
                txtFatherName.Text = DtResponse_Enrollment.Rows[0]["FATHER_NAME"].ToString();
                ddl_vGender.SelectedValue = DtResponse_Enrollment.Rows[0]["GENDER_CODE"].ToString();
                ddl_vRelation.SelectedValue = DtResponse_Enrollment.Rows[0]["RELATION_CODE"].ToString();           
                TxtMobile.Text = DtResponse_Enrollment.Rows[0]["MOBILE_NO"].ToString();
                TxtAadhar.Text = DtResponse_Enrollment.Rows[0]["AADHAAR_NO"].ToString();
                TxtRationCardNumber.Text = DtResponse_Enrollment.Rows[0]["RATIONCARD_NUMBER"].ToString();
                TxtMotherName.Text = DtResponse_Enrollment.Rows[0]["MOTHER_NAME"].ToString();
                TextEnrollStartDate.Text = Convert.ToDateTime(DtResponse_Enrollment.Rows[0]["ENROLLMENT_STARTDATE"]).ToString("dd/MM/yyyy");
                TextEnrollEndDate.Text= Convert.ToDateTime(DtResponse_Enrollment.Rows[0]["ENROLLMENT_STARTDATE"]).AddYears(1).AddDays(-1).ToString("dd/MM/yyyy");          
                DateTime memberDob;
                string formattedDOB = "";
                if (DateTime.TryParse(DtResponse_Enrollment.Rows[0]["DOB"].ToString(), out memberDob))
                {
                    formattedDOB = memberDob.ToString("dd/MM/yyyy");
                }
                if (formattedDOB != "")
                {
                    TxtDoB.Text = formattedDOB;
                }
                else
                {
                    TxtDoB.Text = DtResponse_Enrollment.Rows[0]["DOB"].ToString();
                }
                Txt_Address.Text = DtResponse_Enrollment.Rows[0]["ADDRESS"].ToString();
            }
        }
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
                Txt_RationCardNumber.Text = DtResponse_Enrollment.Rows[0]["RATIONCARD_NUMBER"].ToString();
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
            }
        }
    }
    private void DisableFields(string type)
    {
        try
        {
            if (type == "View")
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
            else
            {
                TxtName.Enabled = false;
                TxtEnrollId.Enabled = false;
                TxtMemberId.Enabled = false;
                txtFatherName.Enabled = false;
                ddl_vGender.Enabled = false;
                ddl_vRelation.Enabled = false;
                TxtMobile.Enabled = false;
                TxtAadhar.Enabled = false;
                TxtRationCardNumber.Enabled = false;
                TxtMotherName.Enabled = false;
                TextEnrollStartDate.Enabled = false;
                string USERROLE = Session["userrole"].ToString();
                if (USERROLE == "SHA Operator")
                {
                    TextEnrollEndDate.Enabled = true ;
                }
                else
                {
                    TextEnrollEndDate.Enabled = false;
                }
                TxtDoB.Enabled = false;
                Txt_Address.Enabled = false;
            }
        }
        catch(Exception ex)
        {
            appErr.Err_Log_Write("There seems to be an HttpException. Please inform the IT Team. -> Error : " + ex.ToString());
            ShowMessage("", "", "", "There Seems to be an Exception. Please Inform the IT Team.");
        }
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
                if (MembDt.Rows.Count > 0)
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
    protected void Btn_CloseMemberPopup_Click(object sender, EventArgs e)
    {
        MemberBasicDetailsPopExtender.Hide();
        Div_Plan.Visible = false;
        Button2.Visible = true;
        UpdatePanel1.Update();
    }
    protected void Btn_CloseRenewalPop_Click(object sender, EventArgs e)
    {
        RenewalPagePopupExteder.Hide();
    }
    protected void Btn_SaveRenewal_Click(object sender, EventArgs e)
    {
        try
        {
            Div_Plan.Visible = true;
            Button2.Visible = false;
            RenewalPagePopupExteder.Show();
            //string Member_Registration_Id = TxtMemberId.Text.ToString();
            //DateTime RenewalDate = Convert.ToDateTime(TextEnrollEndDate.Text);
            //string StrResponse = objModel_Member.BIS_RenewalEnrollment(Member_Registration_Id, RenewalDate);
            //if (StrResponse.ToLower().Contains("success"))
            //{
            //    RenewalPagePopupExteder.Hide();            
            //    ShowMessage("Renewal has been done successfully", "", "", "");
            //    FillMemberDeatails("SUBMIT");
            //    Upl_Member.Update();
               
            //}
            //else
            //{
            //    ShowMessage("", "Something went wrong Please reachout to IT team", "", "");

            //}
        }
        catch(Exception ex)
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
                                    Response.Write("Error: " + ex.Message);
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
}