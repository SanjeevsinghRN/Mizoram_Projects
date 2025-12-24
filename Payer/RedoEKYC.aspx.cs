using Newtonsoft.Json;
using RN.CLAIM_COMMON;
using RN.CLAIM_MODEL;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls;

public partial class Payer_RedoEKYC : System.Web.UI.Page
{
    BIS_MemberDetails_Model objModel_Member = new BIS_MemberDetails_Model();
    string strLoginType = string.Empty;
    protected void Page_Load(object sender, EventArgs e)
   {
        if (!IsPostBack)
        {
            BindAllDropDownDetails();
        }

    }
    protected void btnAdvSearch_Click(object sender, EventArgs e)
    {
        if (FinalValidation_VerifySearch())
        {
            FillMemberDeatails("submit");
        }
    }
    private void FillMemberDeatails(string strType)
    {
        string condquery = "";
        string btntype = "";
        string zone = "";
        string result;
        DataTable MembDt = null;
        btntype = Convert.ToString(ViewState["btntype"]);
        string entitycode = Convert.ToString(Session["entitycode"]);
        string entitytype = Convert.ToString(Session["entitytype"]);
        string cachekey = "PayerMembIbx_" + Session.SessionID;
        //string userid = Session["userid"].ToString();
        try
        {
            if (strType == "load")
            {
                Div_MemberDetails.Visible = false;
            }
            else
            {
                result = objModel_Member.BIS_Fetch_RedoEkyc_Members(entitycode, " ", " ", " ", " ", Convert.ToInt32(0)," ", 0, 0, 0, "", " ", " ", "", Ddl_VCategory.SelectedValue, Txt_VRefID.Text.Trim(), out MembDt);

                if (strType != "load")
                {
                    if (MembDt != null)
                    {
                        if (MembDt.Rows.Count > 0)  //Vignesh - {User Filter Verification commented for Testing}
                        {
                            GV_MemberDetails.DataSource = MembDt;
                            GV_MemberDetails.DataBind();
                            ViewState["MemberDetails"] = MembDt;
                            Div_MemberDetails.Visible = true;
                        }
                        else
                        {
                            GV_MemberDetails.DataSource = null;
                            GV_MemberDetails.DataBind();
                            ShowMessage("", "", "", "Your final EKYC status is not either rejected or approved.");
                            Div_MemberDetails.Visible = false;
                            GV_MemberDetails.Visible = false;
                        
                        }
                    }
                }

                else
                {
                    if (MembDt != null)
                    {
                        if (MembDt.Rows.Count > 0)  //Vignesh - {User Filter Verification commented for Testing}
                        {
                            GV_MemberDetails.DataSource = MembDt;
                            GV_MemberDetails.DataBind();
                            ViewState["MemberDetails"] = MembDt;
                        }
                        else
                        {
                            GV_MemberDetails.DataSource = null;
                            GV_MemberDetails.DataBind();
                        }
                    }

                }
            }
        }
        catch (Exception Ex)
        {
            ShowMessage("", "", "", "There Seems to be an Exception. Please Inform the IT Team. " + Ex.ToString());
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
    protected void GV_MemberDetails_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if ( e.CommandName.ToString() == "View")
        {
            int rowIndex = Convert.ToInt32(e.CommandArgument);
            GridViewRow row = GV_MemberDetails.Rows[rowIndex];

            //Assign Values To PopUp
            string strFamilyID = GV_MemberDetails.DataKeys[row.RowIndex].Values["FAMILY_ID"].ToString();
            string strMemberRegNo = GV_MemberDetails.DataKeys[row.RowIndex].Values["MEMBER_ID"].ToString();
            AssignValues_MemberPopUp(row.RowIndex);
            Upl_MemberModel.Update();
            RedoEkycModalPopUpExtender.Show();
        }
        else if(e.CommandName.ToString()== "RedoKyc")
        {
            if (strLoginType == "B")
            {
                int rowIndex = Convert.ToInt32(e.CommandArgument);
                GridViewRow row = GV_MemberDetails.Rows[rowIndex];
                //Assign Values To PopUp
                string strFamilyID = GV_MemberDetails.DataKeys[row.RowIndex].Values["FAMILY_ID"].ToString();
                string strMemberRegNo = GV_MemberDetails.DataKeys[row.RowIndex].Values["MEMBER_ID"].ToString();
                string strRelation = GV_MemberDetails.DataKeys[row.RowIndex].Values["RELATION"].ToString();
                if (strRelation.ToLower() != "self")
                {
                    if (IsSelfeKycDone())
                    {
                        ViewState["eKycMemberRegNo"] = strMemberRegNo;
                        string script = "ShowHide_eKycPopup('S');";
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "ViewPopupScript", script, true);
                        Upl_MemberModel.Update();
                        Upl_Member.Update();
                    }
                    else
                    {
                        ShowMessage("", "", "", "eKYC for SELF to be completed first.");
                    }
                }
                else
                {
                    ViewState["eKycMemberRegNo"] = strMemberRegNo;
                    string script = "ShowHide_eKycPopup('S');";
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "ViewPopupScript", script, true);
                    Upl_MemberModel.Update();
                    Upl_Member.Update();
                }
            }
            else
            {
                int rowIndex = Convert.ToInt32(e.CommandArgument);
                GridViewRow row = GV_MemberDetails.Rows[rowIndex];

                //Assign Values To PopUp
                string strFamilyID = GV_MemberDetails.DataKeys[row.RowIndex].Values["FAMILY_ID"].ToString();
                string strMemberRegNo = GV_MemberDetails.DataKeys[row.RowIndex].Values["MEMBER_ID"].ToString();

                ViewState["eKycMemberRegNo"] = strMemberRegNo;
                string script = "ShowHide_eKycPopup('S');";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "ViewPopupScript", script, true);
                Upl_MemberModel.Update();
                Upl_Member.Update();
            }
        }
    }
    private bool IsSelfeKycDone()
    {
        for (int i = 0; i < GV_MemberDetails.Rows.Count; i++)
        {
            string strRelation = GV_MemberDetails.DataKeys[i].Values["RELATION"].ToString();// DataBinder.Eval(GV_MemberDetails.Rows[i].ge .DataItem, "RELATION").ToString();
            string strMUCHSID = GV_MemberDetails.DataKeys[i].Values["MUCHS_ID"].ToString();//DataBinder.Eval(GV_MemberDetails.Rows[i].DataItem, "MUCHS_ID").ToString();
            if (strRelation.ToLower() == "self" && strMUCHSID.Trim() != "")
            {
                return true;
            }
        }
        return false;
    }
    protected void Btn_eKycSubmit_Click(object sender, EventArgs e)
    {
        string script = "ShowHide_eKycPopup('H');";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "ViewPopupScript", script, true);

        //if (ddlScheme.SelectedItem.Text == "Select Scheme")
        //{
        //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "ScriptKey", "alert('Please Select Scheme !!' );", true);
        //    UpdatePanel5.Update();
        //    return;
        //}
        //if (ddlDistrict.SelectedItem.Text == "Select District")
        //{
        //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "ScriptKey", "alert('Please Select District !!' );", true);
        //    UpdatePanel5.Update();
        //    return;
        //}
        //if (ddlTaluk.SelectedIndex < 1)
        //{
        //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "ScriptKey", "alert('Please Select Taluk !!' );", true);
        //    UpdatePanel5.Update();
        //    return;
        //}

        //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", string.Format("startPolling('{0}');", url), true);
        // btnRefresh.Enabled = true;
        string accessToken = getAadharToken();
        string url = string.Format("https://dbt.karnataka.gov.in:8443/DBT_Service_ASPX/EKYCService.aspx?KEY=3641f17f-a301-4280-9fa7-ac680e1c4f9e&token={0}", HttpUtility.UrlEncode(accessToken));
        //ClientScript.RegisterStartupScript(this.GetType(), "startPolling", "startPolling()", true);
        // Escape the URL for JavaScript
       string safeUrl = HttpUtility.JavaScriptStringEncode(url);

        // Register the startup script to open the iframe
        //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", string.Format("openIframe('{0}');", safeUrl), true);
        //ScriptManager.RegisterStartupScript(this, this.GetType(), "OpenTabScript", $"openInNewTab('{safeUrl}');", true);
        // ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", string.Format("openInNewTab('{0}');", safeUrl), true);

        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", string.Format("openPopup('{0}');", url), true);

        //Response.Redirect("~/CGHS/Aadhar_redirect.aspx");
        //if (!string.IsNullOrEmpty(Session["BEN_NAME"].ToString()))
        //{

        //}

    }
    private string getAadharToken()
    {
        string body = string.Empty;
        string response = string.Empty;
        string accesstoken = string.Empty;
        AadhaarIntegration aadhaar = new AadhaarIntegration();
        try
        {
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            ASCIIEncoding encoding = new ASCIIEncoding();
            string AadharAuthURL = Convert.ToString(ConfigurationManager.AppSettings["AadharAuthURL"]); ;
            aadhaar.deptCode = Convert.ToString(ConfigurationManager.AppSettings["deptCode"]); ;
            aadhaar.applnCode = Convert.ToString(ConfigurationManager.AppSettings["applnCode"]);
            aadhaar.schemeCode = Convert.ToString(ConfigurationManager.AppSettings["schemeCode"]);
            aadhaar.serviceCode = Convert.ToString(ConfigurationManager.AppSettings["serviceCode"]);
            aadhaar.integrationKey = Convert.ToString(ConfigurationManager.AppSettings["integrationKey"]);
            aadhaar.integrationPassword = Convert.ToString(ConfigurationManager.AppSettings["integrationPassword"]);
            aadhaar.responseRedirectURL = Convert.ToString(ConfigurationManager.AppSettings["responseRedirectURL"]);
            Guid newGuid = Guid.NewGuid();
            DateTime now = DateTime.Now;

            // Format the current date and time
            string formattedDateTime = now.ToString("MMddyyyyHHmmssffff");
            aadhaar.txnDateTime = formattedDateTime;
            aadhaar.txnNo = newGuid.ToString();
            ViewState["txnNo"] = aadhaar.txnNo;
            ViewState["txnDateTime"] = aadhaar.txnDateTime;
            body = JsonConvert.SerializeObject(aadhaar);
            //objPreauthDraftBAL.InsertAadharResponse(aadhaar.txnNo, aadhaar.txnDateTime);
            response = PostRequestABDM(AadharAuthURL, body, "");
            AadharToeknRespons3e accessToken = JsonConvert.DeserializeObject<AadharToeknRespons3e>(response);
            accesstoken = accessToken.Token;
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Internal Server Error');", true);

        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Internal Server Error');", true);

        }
        finally
        {
            aadhaar = null;
        }
        return accesstoken;
    }
    protected void GV_MemberDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
       

    }
    protected void AssignValues_MemberPopUp(int iRow)
    {
        //Assign Values To PopUp
        Txt_EnrollmentId.Text = GV_MemberDetails.DataKeys[iRow].Values["ENROLLMENT_ID"].ToString();
        Txt_MemberID.Text = GV_MemberDetails.DataKeys[iRow].Values["MEMBER_ID"].ToString();
        Txt_MemberName_Add.Text = GV_MemberDetails.DataKeys[iRow].Values["MEMBER_NAME"].ToString();
        Txt_FatherSpouse.Text = GV_MemberDetails.DataKeys[iRow].Values["FATHER_NAME"].ToString();
        Txt_MobileNumber.Text = GV_MemberDetails.DataKeys[iRow].Values["MOBILE_NO"].ToString();
        Txt_AadhaarNumber_Add.Text = GV_MemberDetails.DataKeys[iRow].Values["AADHAAR_NO"].ToString();
        Ddl_Gender.SelectedValue = GV_MemberDetails.DataKeys[iRow].Values["GENDER_CODE"].ToString();
        Ddl_Relation.SelectedValue = GV_MemberDetails.DataKeys[iRow].Values["RELATION_CODE"].ToString();
        DateTime FormattedDOB; int FormattedAge = 0;
        if (DateTime.TryParse(GV_MemberDetails.DataKeys[iRow].Values["DOB"].ToString(), out FormattedDOB))
        {
            Txt_DOB.Text = FormattedDOB.ToString("dd/MM/yyyy");
            Txt_Age.Text = (DateTime.Now.Year - FormattedDOB.Year).ToString();
        }
        else
        {
            Txt_DOB.Text = "";
            Txt_Age.Text = "0";
        }
        Txt_PINCode.Text = GV_MemberDetails.DataKeys[iRow].Values["PINCODE"].ToString();
        Txt_MotherName.Text = GV_MemberDetails.DataKeys[iRow].Values["MOTHER_NAME"].ToString();
        Txt_EnrollmentId.Enabled = false;
        Txt_MemberID.Enabled = false;
        Txt_MemberName_Add.Enabled = false;
        Txt_FatherSpouse.Enabled = false;
        Txt_MobileNumber.Enabled = false;
        Txt_AadhaarNumber_Add.Enabled = false;
        Txt_MotherName.Enabled = false;
        Ddl_Gender.Enabled = false;
        Ddl_Relation.Enabled = false;
        Txt_DOB.Enabled = false;
        Txt_Age.Enabled = false;
        Txt_PINCode.Enabled = false;
        Upl_MemberModel.Update();
        
    }
    protected void btnCancel_click(object sender, EventArgs e)
    {
        RedoEkycModalPopUpExtender.Hide();
    }
    private void BindAllDropDownDetails()
    {
        try
        {
            List<InputData> objinput = new List<InputData>();
            objinput.Add(new InputData { Category = "GENDER" });
            objinput.Add(new InputData { Category = "RELATION" });
            objinput.Add(new InputData { Category = "BIS_SEARCHBY_DASHBOARD" });
            string jsonString = JsonConvert.SerializeObject(objinput, Newtonsoft.Json.Formatting.Indented);
            List<TwoFieldData> objTwoFields = objModel_Member.BIS_Get_Category_Details(jsonString);

            Ddl_VCategory.DataSource = objTwoFields.Where(c => c.Type == "BIS_SEARCHBY_DASHBOARD").ToList();
            Ddl_VCategory.DataTextField = "Text";
            Ddl_VCategory.DataValueField = "Value";
            Ddl_VCategory.DataBind();
            Ddl_VCategory.Items.Insert(0, new ListItem("Select", ""));
            Ddl_VCategory.SelectedValue = "";

            // Bind Gender DropDownList
            Ddl_Gender.DataSource = objTwoFields.Where(c => c.Type == "GENDER").ToList();
            Ddl_Gender.DataTextField = "Text";
            Ddl_Gender.DataValueField = "Value";
            Ddl_Gender.DataBind();

            // Bind Relation DropDownList
            Ddl_Relation.DataSource = objTwoFields.Where(c => c.Type == "RELATION").ToList();
            Ddl_Relation.DataTextField = "Text";
            Ddl_Relation.DataValueField = "Value";
            Ddl_Relation.DataBind();         
        }
        catch (Exception Ex)
        {

        }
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
    private string PostRequestABDM(string url, string postData, string token)
    {
        string result = string.Empty;
        WebResponse response;
        try
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "POST";
            if (token != string.Empty)
            {
                request.Headers.Add("Authorization", "Bearer " + token);
            }

            byte[] byteArray = Encoding.UTF8.GetBytes(postData);
            request.ContentType = "application/json";
            if (postData != string.Empty)
            {
                request.ContentLength = byteArray.Length;
                Stream dataStream = request.GetRequestStream();
                dataStream.Write(byteArray, 0, byteArray.Length);
                dataStream.Close();
            }
            else
            {
                request.ContentLength = 0;
            }
            //var task = Task.Run(() =>
            //{
            //    try
            //    {
            response = request.GetResponse();

            using (Stream dataStream = response.GetResponseStream())
            {
                StreamReader reader = new StreamReader(dataStream);
                result = reader.ReadToEnd();

            }
            response.Close();
            //    }
            //    catch (Exception ex)
            //    {
            //        throw ex;
            //    }
            //});
            //if (!task.Wait(TimeSpan.FromSeconds(30)))
            //{
            //    throw new Exception("Timeout");
            //}
        }
        catch (WebException wex)
        {
            string Output = string.Empty;


            if (wex.Response != null)
            {
                using (var errorResponse = (HttpWebResponse)wex.Response)
                {
                    using (var reader = new StreamReader(errorResponse.GetResponseStream()))
                    {
                        string error = reader.ReadToEnd();
                        result = error;
                        Output = "Status Code:" + errorResponse.StatusCode + "|Errmsg:" + error;
                    }
                }
            }
            // throw new Exception(Output);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Internal Server Error');", true);
        }

        finally
        {


        }
        return result;
    }
    protected void Btn_eKycSuccess_Click(object sender, EventArgs e)
    {
        DataTable DtResponse = new DataTable();
        try
        {
            if (FetchMemberAadhaarDetails(ViewState["eKycMemberRegNo"].ToString() ?? "", "", out DtResponse))
            {
                //Process For Weightage Calcualtion
                string script = string.Empty;
                DtResponse = new DataTable();
                decimal dPercentage = 0;
                string strResponse = objModel_Member.BIS_Fetch_WeightageDetails_DataAPI_RedoKYC(ViewState["eKycMemberRegNo"].ToString() ?? "", out dPercentage);
                if (dPercentage >= 80)
                {
                    //Form Trans - Level 1 Approval
                    InsertDataToMemberDetails objFinalMem = new InsertDataToMemberDetails();
                    objFinalMem.Member_Registration_no = ViewState["eKycMemberRegNo"].ToString() ?? "";
                    objFinalMem.VerifiedBy = Convert.ToString(Session["userid"]);
                    objFinalMem.VerifiedStatus = "A";
                    objFinalMem.VerifiedLevel = "1";
                    objFinalMem.Weightage = dPercentage;
                    string strFinalResponse = objModel_Member.BIS_Create_Members_FromEnrollment_for_RedoEKYC(objFinalMem);
                    ////divmessage.Attributes.Add("class", "alert alert-success alert-dismissible fade show");
                    FillMemberDeatails("load");
                    ShowMessage("Enrollment details matched with Aadhaar details. Your verification is successfully completed.", "", "", "");
                }
                else
                {
                    //Form Trans - Level 1 Reject
                    InsertDataToMemberDetails objFinalMem = new InsertDataToMemberDetails();
                    objFinalMem.Member_Registration_no = ViewState["eKycMemberRegNo"].ToString() ?? "";
                    objFinalMem.VerifiedBy = Convert.ToString(Session["userid"]);
                    objFinalMem.VerifiedStatus = "R";
                    objFinalMem.VerifiedLevel = "1";
                    objFinalMem.Weightage = dPercentage;
                    string strFinalResponse = objModel_Member.BIS_Create_Members_FromEnrollment_for_RedoEKYC(objFinalMem);
                    ////divmessage.Attributes.Add("class", "alert alert-success alert-dismissible fade show"); 
                    FillMemberDeatails("load");
                    ShowMessage("", "Enrollment details not matched with Aadhaar details. Your verification is pending with ISA BIS.", "", "");
                    Upl_eKyc.Update();
                    Upl_Message.Update();          
                    script = "ShowHide_eKycPopup('H');";
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "ViewPopupScript", script, true);
                }
            }
            else
            {
                ShowMessage("", "", "Unable to fetch the Aadhaar Details from e-Kyc for Enrollment ID=[" + ViewState["eKycMemberRegNo"].ToString() + "], Kindly check and proceed again.", "");
            }
        }
        catch (Exception Ex)
        {
            ShowMessage("", "", "", "Error Occured while fetch Aadhaar Details.");
        }
        finally
        {
            Upl_eKyc.Update();
        }
    }
    private bool FetchMemberAadhaarDetails(string MemberRegNo, string MemberAadhaarNo, out DataTable DtResponse)
    {
        DtResponse = new DataTable();
        string strResponse = objModel_Member.BIS_Fetch_MemberAadhaarorPMJAY_DataAPI(MemberRegNo, MemberAadhaarNo, "Aadhar", out DtResponse);
        if (strResponse.ToLower() == "success")
            return true;
        else
            return false;
    }
    protected void Btn_eKycFailed_Click(object sender, EventArgs e)
    {

    }


    public class AadhaarIntegration
    {
        public string deptCode { get; set; }
        public string applnCode { get; set; }
        public string schemeCode { get; set; }
        public string integrationKey { get; set; }
        public string integrationPassword { get; set; }
        public string txnNo { get; set; }
        public string txnDateTime { get; set; }
        public string serviceCode { get; set; }
        public string responseRedirectURL { get; set; }
        public string RequestID { get; set; }
    }
    public class AadharToeknRespons3e
    {
        public string ServiceURL { get; set; }
        public string Token { get; set; }
    }

}


