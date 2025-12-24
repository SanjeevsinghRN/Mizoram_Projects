using Newtonsoft.Json;
using RN.CLAIM_COMMON;
using RN.CLAIM_MODEL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Payer_Blocklist : BasePage
{
    BIS_MemberDetails_Model objModel_Member = new BIS_MemberDetails_Model();
    Err_Log appErr = new Err_Log();
    string Status = string.Empty;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindAllDropDownDetails();
        }
    }
    private void BindAllDropDownDetails()
    {
        try
        {
            List<InputData> objinput = new List<InputData>();
            objinput.Add(new InputData { Category = "BIS_SEARCHBY_DASHBOARD" });
            objinput.Add(new InputData { Category = "REASON" });
            string jsonString = JsonConvert.SerializeObject(objinput, Newtonsoft.Json.Formatting.Indented);
            List<TwoFieldData> objTwoFields = objModel_Member.BIS_Get_Category_Details(jsonString);
            List<TwoFieldData> objTwoFieldData = new List<TwoFieldData>();
            objTwoFieldData.Add(new TwoFieldData
            {
                Type = "Status",
                Text = "Blacklist",
                Value = "Y"

            });
            objTwoFieldData.Add(new TwoFieldData
            {
                Type = "Status",
                Text = "Whitelist",
                Value = "N"

            });
            objTwoFieldData.Add(new TwoFieldData
            {
                Type = "Reason",
                Text = "Fraud Happened",
                Value = "1"
            });
            objTwoFieldData.Add(new TwoFieldData
            {
                Type = "Reason",
                Text = "Everything looks good",
                Value = "2"
            });
            objTwoFieldData.Add(new TwoFieldData
            {
                Type = "Reason",
                Text = "Aadhar Number is not exists in our database",
                Value = "3"
            });
            Ddl_VCategory.DataSource = objTwoFields.Where(c => c.Type == "BIS_SEARCHBY_DASHBOARD").ToList();
            Ddl_VCategory.DataTextField = "Text";
            Ddl_VCategory.DataValueField = "Value";
            Ddl_VCategory.DataBind();


            Ddl_VCategory.Items.Insert(0, new ListItem("Select", ""));


            Ddl_VCategory.SelectedValue = "1";
            Ddl_VCategory.Enabled = false;

            ddl_Reason.DataSource = objTwoFields.Where(c => c.Type == "REASON").ToList();
            ddl_Reason.DataTextField = "Text";
            ddl_Reason.DataValueField = "Value";
            ddl_Reason.DataBind();
            ddl_Reason.Items.Insert(0, new ListItem("Select", ""));
            ddl_Status.DataSource = objTwoFieldData.Where(c => c.Type == "Status").ToList();
            ddl_Status.DataTextField = "Text";
            ddl_Status.DataValueField = "Value";
            ddl_Status.DataBind();
            ddl_Status.Items.Insert(0, new ListItem("Select", ""));
        }
        catch (Exception ex)
        {
            appErr.Err_Log_Write("There seems to be an HttpException. Please inform the IT Team. -> Error : " + ex.ToString());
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
                    result = objModel_Member.BIS_Fetch_AuditMembersDetails(entitycode, " ", " ", " ", " ", 0, " ", 0, 0, 0, "", " ", " ", Session["userid"].ToString(), Ddl_VCategory.SelectedValue, Txt_VRefID.Text.Trim(), out MembDt);
                    //result = objModel_Member.BIS_Fetch_BlocklistMembers(entitycode, " ", txtURN.Text.Trim(), ""," ", 0, " ", 0, 0, 0, "", "", "O", Session["userid"].ToString(), out MembDt);
                    //result = objModel_Member.BIS_Fetch_MemberAadhaarorPMJAY_DataAPI("", txtURN.Text.Trim(), "Aadhar", out MembDt);
                    if (MembDt != null)
                    {

                        if (MembDt.Rows.Count > 0)  //Vignesh - {User Filter Verification commented for Testing}
                        {
                            Div_MemberDetails.Visible = true;
                            GV_MemberDetails.DataSource = MembDt;
                            GV_MemberDetails.DataBind();
                            GV_MemberDetails.Visible = true;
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
                        Div_RemarkDetails.Visible = false;
                        BtnSave.Visible = false;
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
            Upl_Member.Update();
        }
    }
    private bool FinalValidation_VerifySearch()
    {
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
                foreach (GridViewRow row in GV_MemberDetails.Rows)
                {
                    CheckBox chkSelect = (CheckBox)row.FindControl("chkSelect");
                    if (chkSelect.Checked)
                    {
                        BISMembersStatus blockMembers = new BISMembersStatus();
                        blockMembers.BISMembersId = GV_MemberDetails.DataKeys[row.RowIndex].Values["MEMBER_ID"].ToString();
                        blockMembers.Status = ddl_Status.SelectedValue.ToString();
                        blockMembers.MUHCSId = GV_MemberDetails.DataKeys[row.RowIndex].Values["MUCHS_ID"].ToString();
                        blockMembers.Reason = ddl_Reason.SelectedItem.ToString();
                        blockMembers.CreatedBy = Session["userid"].ToString();
                        blockMembers.EnrollmentId = GV_MemberDetails.DataKeys[row.RowIndex].Values["ENROLLMENT_ID"].ToString();
                        selectedMemberIDs.Add(blockMembers);
                    }

                }
                string Msg = objModel_Member.BIS_Update_BlocklistMembers(selectedMemberIDs);
                BtnSave.Visible = false;
                FillMemberDeatails("load");
                if (Msg.Contains("Unsuccess"))
                {
                    ShowMessage("", "", "Something went wrong Please reachout IT Team", "");
                }
                else
                {
                    ShowMessage("Member" + " " + ddl_Status.SelectedItem + "ed" + " " + "Successfully", "", "", "");
                }
                ddl_Status.SelectedValue = "";
                ddl_Reason.SelectedValue = "";
                txtReason.Text = string.Empty;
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
        try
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
                        string status = GV_MemberDetails.DataKeys[row.RowIndex].Values["ENROLLMENT_BLOCKED"].ToString();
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
                if (ddl_Status.SelectedValue.ToString() == "Y")
                {
                    if (ddl_Reason.SelectedValue.ToString() == "")
                    {
                        ShowMessage("", "Please select the reason", "", "");
                        return false;
                    }
                }
                
                if (txtReason.Text.Length <= 0)
                {
                    ShowMessage("", "Please enter the remarks", "", "");
                    return false;
                }
            }

            return true;
        }
        catch (Exception ex)
        {
            appErr.Err_Log_Write("There seems to be an HttpException. Please inform the IT Team. -> Error : " + ex.ToString());
            ShowMessage("", "", "", "There Seems to be an Exception. Please Inform the IT Team.");
        }
        return true;
    }
    protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
    {
        Status = ddl_Status.SelectedValue;
        if (ddl_Status.SelectedValue == "N")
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
    }
    protected void GV_MemberDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        //if (e.Row.RowType == DataControlRowType.DataRow)
        //{
        //    CheckBox chkSelect = (CheckBox)e.Row.FindControl("chkSelect");

        //    // Get the value of 'is_blocklist' for this row
        //    string isBlocklist = DataBinder.Eval(e.Row.DataItem, "ENROLLMENT_BLOCKED") as string;

        //    // Set the Checked property of the checkbox based on 'is_blocklist'
        //    if (isBlocklist == "Y")
        //    {
        //        chkSelect.Checked = true;

        //    }
        //    else
        //    {
        //        chkSelect.Checked = false;
        //    }
        //}

    }
}