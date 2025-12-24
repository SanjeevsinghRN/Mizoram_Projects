using RN.CLAIM_MODEL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using RN.CLAIM_COMMON;
using Newtonsoft.Json;

public partial class Payer_MUHCSCard : System.Web.UI.Page
{
    HelperBAL objHelperBAL = null;
    MemberBAL objMemberBAL = null;
    DownloadBAL fBAL = new DownloadBAL();
    BIS_MemberDetails_Model objModel_Member = new BIS_MemberDetails_Model();
    Common_Model objModel_Common = new Common_Model();
    Err_Log appErr = new Err_Log();
    protected void Page_Load(object sender, EventArgs e)
    {

        objHelperBAL = new HelperBAL();
        objMemberBAL = new MemberBAL();
        try
        {
            // DataTable dt = null;
            if (!IsPostBack)
            {
                if (Request.QueryString["refnum"] != null)
                {
                    string refnum = QueryStringModule.DecryptParam("refnum", Convert.ToString(Request.QueryString["refnum"]));
                    DataTable DtResponse = new DataTable();
                    if (FetchMemberPaymentDetails(refnum, out DtResponse))
                    {
                        BindAllDropDownDetails();
                        lbl_ref_no.Text = DtResponse.Rows[0]["PAYMENT_REF_NUMBER"].ToString();
                        string paid_amt = DtResponse.Rows[0]["PAYMENT_AMOUNT"] != null ? DtResponse.Rows[0]["PAYMENT_AMOUNT"].ToString() : string.Empty;
                        if (!string.IsNullOrEmpty(paid_amt))
                        {
                            lbl_paid_amt.Text = paid_amt + " INR";
                            lbl_paid_amt.ForeColor = System.Drawing.Color.Green;
                        }
                        lbl_payment_mode.Text = DtResponse.Rows[0]["PAYMENT_TYPE"].ToString();
                        string status = DtResponse.Rows[0]["PAYMENT_STATUS"] != null ? DtResponse.Rows[0]["PAYMENT_STATUS"].ToString() : string.Empty;
                        if (status == "S")
                        {
                            lbl_payment_status.Text = "Success";
                            lbl_payment_status.ForeColor = System.Drawing.Color.Green;
                        }
                        else
                        {
                            lbl_payment_status.Text = status;
                            lbl_payment_status.ForeColor = System.Drawing.Color.Black;
                        }
                        lbl_paymentid.Text = DtResponse.Rows[0]["INVOICE_NO"].ToString();
                        lbl_trans_id.Text = "N/A";
                        lbl_upi_trans_id.Text = "";
                        lbl_trans_desc.Text = DtResponse.Rows[0]["PLAN_DESCRIPTION"].ToString();
                        //lbl_trans_date.Text = DtResponse.Rows[0]["PAYMENT_DATETIME"].ToString();
                        string originalDateString = DtResponse.Rows[0]["PAYMENT_DATETIME"].ToString();
                        DateTime date = DateTime.ParseExact(originalDateString, "M/d/yyyy h:mm:ss tt", System.Globalization.CultureInfo.InvariantCulture);
                        string formattedDate = date.ToString("dd MMM yyyy, h:mm tt");
                        lbl_trans_date.Text = formattedDate;
                        lbl_mobile_no.Text = DtResponse.Rows[0]["MOBILE_NO"].ToString();
                       
                        DdlDistrict.SelectedValue = DtResponse.Rows[0]["District_ID"].ToString().Trim();
                        lbl_district.Text = DdlDistrict.SelectedItem.Text;
                        //Lbl_InvoiceNo.Text = DtResponse.Rows[0]["INVOICE_NO"].ToString();
                        //Lbl_InvoiceDate.Text = DateTime.Now.ToString();
                        //Lbl_PaymentRefNo.Text = DtResponse.Rows[0]["PAYMENT_REF_NUMBER"].ToString();
                        //Lbl_PolicyName.Text = DtResponse.Rows[0]["POLICY_CODE"].ToString();
                        //Lbl_PolicyPlan.Text = DtResponse.Rows[0]["PLAN_DESCRIPTION"].ToString();
                        //Lbl_PremiumYear.Text = DtResponse.Rows[0]["PREMIUM_YEAR"].ToString()+" Year";
                        //Lbl_PaymentAmount.Text = DtResponse.Rows[0]["PAYMENT_AMOUNT"].ToString();
                        //Lbl_TotalAmount.Text = DtResponse.Rows[0]["PAYMENT_AMOUNT"].ToString();
                        //Lbl_PaymentID.Text = refnum;
                    }
                    else
                    {
                        lbl_ref_no.Text = "";
                        lbl_paid_amt.Text = "";
                        lbl_payment_mode.Text = "";
                        lbl_payment_status.Text = "";
                        lbl_paymentid.Text = "";
                        lbl_trans_id.Text = "N/A";
                        lbl_upi_trans_id.Text = "";
                        lbl_trans_desc.Text = "";
                        lbl_trans_date.Text = "";
                        lbl_mobile_no.Text = "";
                        lbl_district.Text = "";
                    }

                    if (FetchBeneficiaryMemberRegistrationDetails(refnum, out DtResponse))
                    {
                        GV_MemberDetails.DataSource = DtResponse.DefaultView;
                        GV_MemberDetails.DataBind();
                    }
                    GetLogoAndStyle();
                }
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }

    }
    private bool FetchMemberPaymentDetails(string refnum, out DataTable DtResponse)
    {
        DtResponse = new DataTable();
        string strResponse = objModel_Member.BIS_FetchMemberPaymentDetails(refnum, "", "", out DtResponse);
        if (strResponse.ToLower() == "success")
            return true;
        else
            return false;
    }

    private bool FetchBeneficiaryMemberRegistrationDetails(string refnum, out DataTable DtResponse)
    {
        DtResponse = new DataTable();
        string strResponse = objModel_Member.FetchBeneficiaryMemberRegistrationDetails(refnum, out DtResponse);
        if (strResponse.ToLower() == "success")
            return true;
        else
            return false;
    }

    private void GetLogoAndStyle()
    {
        try
        {
            string payerlogopath = Server.MapPath("~/NewUI_V4/img/Logo.png");
            string icon = Server.MapPath("~/images_hcon/check-icon.png");
            hconlogo.Src = payerlogopath;
            img_check_icon.Src = icon;

            string fullUrl = Request.Url.GetLeftPart(UriPartial.Authority) + ResolveUrl("~/hConnect/Login.aspx");
            anh_click.HRef = fullUrl;
        }
        catch (Exception Ex)
        {
            throw Ex;
        }

    }



    protected void GV_MemberDetails_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Label lblAadhaar = (Label)e.Row.FindControl("lblAadhaar");
                if (lblAadhaar != null)
                {
                    string aadhaar = lblAadhaar.Text.Trim();
                    if (aadhaar.Length >= 2)
                    {
                        string masked = new string('X', aadhaar.Length - 2) + aadhaar.Substring(aadhaar.Length - 2);
                        lblAadhaar.Text = masked;
                    }
                }
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }
    private void BindAllDropDownDetails()
    {
        try
        { 
            DataTable DtResponse_District = new DataTable();
            string strResponse_District = objModel_Common.GetAllDistrict("15", out DtResponse_District);
            if (strResponse_District.ToLower() == "success")
            {
                if (DtResponse_District.Rows.Count > 0)
                {
                    DdlDistrict.DataSource = DtResponse_District;
                    DdlDistrict.DataTextField = "DISTRICT_NAME";
                    DdlDistrict.DataValueField = "DISTRICT_CODE";
                    DdlDistrict.DataBind();
                    DdlDistrict.Items.Insert(0, new ListItem("Select", "0"));
                    if (DdlDistrict.Items.FindByValue("0") != null)
                        DdlDistrict.SelectedValue = "0";
                }
            }

           
        }
        catch (Exception Ex)
        {
            appErr.Err_Log_Write("There seems to be an HttpException. Please inform the IT Team. -> Error : " + Ex.ToString());
        }
    }

}