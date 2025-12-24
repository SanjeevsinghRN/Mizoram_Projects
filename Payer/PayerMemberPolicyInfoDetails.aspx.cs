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
using System.Collections.Generic;

/*Layout changes Done by Nithya on 13-09-2013*/
public partial class Payer_PayerMemberPolicyInfoDetails : System.Web.UI.Page
{
    ClaimsBAL objClaimsBAL = null;
    PolicyBAL objPolicyBAL = null;
    string entitycode = string.Empty;
    string policyid = string.Empty;
    string StrMemberId = "";
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            entitycode = Request.QueryString["payerCode"] == null ? "T_18193" : QueryStringModule.DecryptParam("payerCode", Request.QueryString["payerCode"].ToString());
            policyid = Request.QueryString["policyid"] == null ? "116935" : QueryStringModule.DecryptParam("policyid", Request.QueryString["policyid"].ToString());

            Lblmsg.Text = "";
            clearContent();

            if (!IsPostBack)
            {
                txtSearchURN.Text = Request.QueryString["POLICYNO"] == null ? string.Empty : QueryStringModule.DecryptParam("POLICYNO", Request.QueryString["POLICYNO"].ToString());
                txtSearchRationCArd.Text = Request.QueryString["CARD_NO"] == null ? string.Empty : QueryStringModule.DecryptParam("CARD_NO", Request.QueryString["CARD_NO"].ToString());

                txtSearchURN.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                txtSearchRationCArd.Attributes.Add("OnKeyUp", "javascript:return chkSpecialChars('txtSearchRationCArd');");

               

                if (txtSearchURN.Text.Trim().Length > 3 || txtSearchRationCArd.Text.Trim().Length > 3)
                {
                    getMemberInfo();
                }

                PageControls_Decode();
            }          
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team." + ex.Message;
        }
    }

    private void clearContent()
    {
        GVPolicyMember.DataSource = null; GVPolicyMember.DataBind();
        GVPreAuth.DataSource = null; GVPreAuth.DataBind();
        GVClaim.DataSource = null; GVClaim.DataBind();
        lblRationCard.Text = "";
        lblURN.Text = "";
        lblName.Text = "";
        lblNameTamil.Text = "";
        lblGender.Text = "";
        lblAdress.Text = "";
        lblVillage.Text = "";
        lblCity.Text = "";
        lblDistrict.Text = "";
        lblPolicySum.Text = "";
        lblTotalClaimedAmt.Text = "";
        lblTotalBalanceAmt.Text = "";
        lblTotalPreauthAmt.Text = "";
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        try
        {
            if (txtSearchURN.Text.Trim().Length > 0 && txtSearchURN.Text.Trim().Length != 22)
            {
                Lblmsg.Text = "URN should be 22 digit";
                return;
            }

            if (txtSearchURN.Text.Trim().Length == 22 && IsNumeric(txtSearchURN.Text.Trim()) == false)
            {
                Lblmsg.Text = "URN should be Integer";
                return;
            }

            getMemberInfo();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team." + ex.Message;
        }
    }

    public static bool IsNumeric(string checkvalue)
    {
        foreach (char c in checkvalue)
        {
            if (!char.IsDigit(c) && c != '.')
            {
                return false;
            }
        }

        return true;
    }

    private void getMemberInfo()
    {
        try
        {

            string policyno = txtSearchURN.Text.ToString();
            string rationcardno = txtSearchRationCArd.Text.ToString();
            if (policyno.Trim().Length > 3 || rationcardno.Trim().Length > 3)
            {
                int retValue = getSearchMemberDetails(policyno, rationcardno, entitycode);                

                FillPolicyAmount();
                int intBsiCount = getSearchBsiDetails(policyno, rationcardno, entitycode);
                int intRowCount = getSearchPreauthDetails(policyno, rationcardno, entitycode);
                int intClaimCount = getSearchClaimsDetails(policyno, rationcardno, entitycode, retValue);
                if (retValue == 0 && intRowCount == 0 && intClaimCount == 0)
                {
                    Lblmsg.Text = "There is no Item to Show.";
                    clearContent();
                }
            }
            else
            {
                txtSearchURN.Text = ""; txtSearchRationCArd.Text = "";
                if (policyno.Trim().Length == 0 && rationcardno.Trim().Length == 0)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter URN number or Ration card number for search.');", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter atleast 4 charector to search.');", true);
                }
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }
    #endregion

    #region PRIVATE METHODS
    public int getSearchMemberDetails(string policyno, string rationcardno, string tpacode)
    {
        int retValue = 0;
        try
        {
            string memberID = string.Empty;
            objClaimsBAL = new ClaimsBAL();
            DataTable dt = new DataTable();

            string memberName = string.Empty;
            string gender = string.Empty;
            string mobileNo = string.Empty;
            string district = string.Empty;
            string village = string.Empty;
            string taluk = string.Empty;
            string pincode = string.Empty;
            string isPrimary = string.Empty;

            dt = objClaimsBAL.getSearchMemberDetails("MAIN_MEMBER_WITH_FAMILYMEMBER", policyno, rationcardno, tpacode, memberName, gender, mobileNo, district, village, taluk, pincode, isPrimary);
            if (dt.Rows.Count > 0)
            {
                retValue = 1;

                memberID = dt.Rows[0]["MEMBERID"].ToString();
                StrMemberId = memberID;
                lblDistrict.Text = dt.Rows[0]["MEMB_DISTRICT"].ToString();
                lblCity.Text = dt.Rows[0]["CITY"].ToString();
                lblVillage.Text = dt.Rows[0]["MEMB_VILLAGE"].ToString();
                lblAdress.Text = dt.Rows[0]["ADDRESS"].ToString();
                lblGender.Text = dt.Rows[0]["GENDER"].ToString();
                lblentrolldate.Text = dt.Rows[0]["ENTROLDATE"].ToString();
                lblName.Text = dt.Rows[0]["MEMBERNAME"].ToString();
                lblNameTamil.Text = dt.Rows[0]["APPLICANTNAME_V"].ToString();
                lblURN.Text = dt.Rows[0]["POLICYNO"].ToString();
                lblRationCard.Text = dt.Rows[0]["CARD_NO"].ToString();
                lblPMJAY.Text = dt.Rows[0]["PMJAYFLAG"].ToString() == "1" ? "Yes" : "";
                bool isPhoto=false;
                if (dt.Rows[0]["MEMB_PHOTO"].ToString().Length > 3)
                {
                    byte[] returnFile = new DownloadBAL().downloadFiles("ENROLLMENT", dt.Rows[0]["MEMB_PHOTO"].ToString());
                    if (returnFile != null)
                    {
                        string base64 = Convert.ToBase64String(returnFile);
                        string imgSrc = String.Format("data:image/gif;base64,{0}", base64);
                        a_Photo.Attributes.Add("src", imgSrc);
                        isPhoto=true;
                    }
                }
                if (isPhoto == false)
                {
                    try
                    {
                        string cardNo = lblURN.Text;
                        a_card.Visible = true;
                        string photoUrl = "MemberImage.ashx?URN=" + cardNo;
                        a_Photo.Attributes.Add("src", QueryStringModule.Encrypt(photoUrl));
                        isPhoto = true;
                    }
                    catch (Exception)
                    {
                        throw;
                    }
                }

                if (isPhoto == true)
                {
                    a_card.Visible = true;
                    string cardNo = lblURN.Text;
                    //appErr.Err_Log_Write("PayerCard Generate ->  memberid:" + StrMemberId + " - urnno:" + cardNo + " - entitycode:" + tpacode);
                    string cardUrl = "PayerCard.aspx?memberid=" + StrMemberId + "&urnno=" + cardNo + "&entitycode=" + tpacode;
                    string payerCardUrl = QueryStringModule.Encrypt(cardUrl);
                    string userid = Session["userid"] != null ? Convert.ToString(Session["userid"]) : String.Empty;
                    //appErr.Err_Log_Write("PayerCard Generate -> userid : " + userid + " --> cardUrl : " + cardUrl + " --> epayCardUrl : " + payerCardUrl);
                    a_card.HRef = payerCardUrl;
                }
               

                DataView dv = new DataView(dt);
                dv.RowFilter = " MEMBERID <> '" + memberID + "'";

                if (dv.Count > 0)
                {
                    GVPolicyMember.DataSource = dv;
                    GVPolicyMember.DataBind();
                }
                else
                {
                    DataTable table = dt.Clone();
                    DataRow row = table.NewRow();
                    table.Rows.Add(row);
                    GVPolicyMember.DataSource = table;
                    GVPolicyMember.DataBind();
                }

            }
            else
            {
                dt.Rows.Add(dt.NewRow());
                GVPolicyMember.DataSource = dt;
                GVPolicyMember.DataBind();
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return retValue;
    }

    public int getSearchClaimsDetails(string policyno, string rationcardno, string tpacode, int rowStatus)
    {
        int intRowCount = 0;
        try
        {
            objClaimsBAL = new ClaimsBAL();
            DataTable dt = new DataTable();
            dt = objClaimsBAL.getSearchClaimsDetails(policyno, rationcardno, tpacode);
            intRowCount = dt.Rows.Count > 0 ? 1 : 0;

            if (dt.Rows.Count == 0)
            {
                dt.Rows.Add(dt.NewRow());
            }

            GVClaim.DataSource = dt;
            GVClaim.DataBind();
            //CalculateTotalClaimeAmount(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return intRowCount;
    }

    public int getSearchPreauthDetails(string policyno, string rationcardno, string tpacode)
    {
        int intRowCount = 0;
        try
        {
            objClaimsBAL = new ClaimsBAL();
            DataTable dt = new DataTable();
            dt = objClaimsBAL.getSearchPreauthDetails(policyno, rationcardno, tpacode);
            intRowCount = dt.Rows.Count > 0 ? 1 : 0;

            if (dt.Rows.Count == 0)
            {
                dt.Rows.Add(dt.NewRow());
            }

            GVPreAuth.DataSource = dt;
            GVPreAuth.DataBind();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return intRowCount;
    }

    private void FillPolicyAmount()
    {
        double TotalPolicyAmt = 0;
        DataTable dtPolicy = new DataTable();
        objPolicyBAL = new PolicyBAL();
        dtPolicy = objPolicyBAL.GetHealthSchemeInfo(entitycode, policyid);
        if (dtPolicy.Rows.Count > 0)
        {
            if (Double.TryParse(dtPolicy.Rows[0]["SUM_ASSURED"].ToString(), out TotalPolicyAmt))
            { }
            lblPolicySum.Text = Math.Round(TotalPolicyAmt, 0).ToString();

            lblPolicyStart.Text = dtPolicy.Rows[0]["FROMDATE"].ToString();
            lblPolicyEnd.Text = dtPolicy.Rows[0]["TODATE"].ToString();
        }
        lblTotalClaimedAmt.Text = "0";
        lblTotalPreauthAmt.Text = "0";
        lblTotalBalanceAmt.Text = lblPolicySum.Text;
    }

    private void CalculateTotalClaimeAmount(DataTable dtClamin)
    {
        Double TotalClaimedAmt = 0;
        Double TotalPolicyAmt = 0;

        DataView dv = new DataView(dtClamin);
        dv.RowFilter = " DRAFT_SUBMIT_DATE like '%" + DateTime.Now.Year.ToString() + "%'";
        //dv.RowFilter = " DRAFT_SUBMIT_DATE between '" +lblPolicyStart.Text + "' and '" + lblPolicyEnd.Text + "'";

        //string filter = " (DRAFT_SUBMIT_DATE >= #" + Convert.ToDateTime(lblPolicyStart.Text).ToString("MM/dd/yyyy") + "# And DRAFT_SUBMIT_DATE <= #" + Convert.ToDateTime(lblPolicyEnd.Text).ToString("MM/dd/yyyy") + "#)";
        //dv.RowFilter = filter;

        DataTable dt = dv.ToTable();

        if (dv.Count > 0)
        {
            object sumObject;
            sumObject = dt.Compute("Sum(SUMTOTALAPPAMOUNT)", "");
            lblTotalClaimedAmt.Text = sumObject.ToString();
            if (Double.TryParse(lblTotalClaimedAmt.Text, out TotalClaimedAmt))
            { }
            if (Double.TryParse(lblPolicySum.Text, out TotalPolicyAmt))
            { }
            if (TotalClaimedAmt > 0)
            {
                TotalClaimedAmt = TotalPolicyAmt - TotalClaimedAmt;
                lblTotalClaimedAmt.Text = sumObject.ToString();
                lblTotalBalanceAmt.Text = TotalClaimedAmt > 0 ? TotalClaimedAmt.ToString() : "";
            }
            else
            {
                lblTotalClaimedAmt.Text = "0";
                lblTotalBalanceAmt.Text = lblPolicySum.Text;
            }

        }
        else
        {
            lblTotalClaimedAmt.Text = "0";
            lblTotalBalanceAmt.Text = lblPolicySum.Text;
        }
    }

    public int getSearchBsiDetails(string policyno, string rationcardno, string tpacode)
    {
        int intRowCount = 0;
        Double TotalPreauthAmt = 0;
        Double TotalClaimedAmt = 0;
        Double TotalPolicyAmt = 0;
        Double TotalAppAmt = 0;

        try
        {
            objClaimsBAL = new ClaimsBAL();
            DataTable dt = new DataTable();
            dt = objClaimsBAL.getSearchBsiDetails(policyno, rationcardno, tpacode, policyid);
            intRowCount = dt.Rows.Count > 0 ? 1 : 0;

            if (dt.Rows.Count > 0)
            {
                if (Double.TryParse(lblPolicySum.Text, out TotalPolicyAmt))
                { }
                if (Double.TryParse(dt.Rows[0]["App_Amt"].ToString(), out TotalAppAmt))
                { }
                if (Double.TryParse(dt.Rows[0]["Preauth_Amt"].ToString(), out TotalPreauthAmt))
                { }
                if (Double.TryParse(dt.Rows[0]["CH_Amt"].ToString(), out TotalClaimedAmt))
                { }

                lblTotalPreauthAmt.Text = TotalPreauthAmt.ToString();
                lblTotalClaimedAmt.Text = TotalClaimedAmt.ToString();

                lblTotalBalanceAmt.Text = TotalAppAmt > 0 ? (TotalPolicyAmt - TotalAppAmt).ToString() : TotalPolicyAmt.ToString();

            }
            else
            {
                lblTotalPreauthAmt.Text = "0";
                lblTotalClaimedAmt.Text = "0";
                lblTotalBalanceAmt.Text = lblPolicySum.Text;
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return intRowCount;
    }

    public Dictionary<string, string> PageControls_Encode()
    {
        Dictionary<string, string> allTextEnteredOnPage = new Dictionary<string, string>();
        foreach (Control c in Page.Controls)
        {
            foreach (Control childc in c.Controls)
            {
                if (childc is TextBox)
                {
                    TextBox ctrl = (TextBox)childc;
                    allTextEnteredOnPage.Add(ctrl.ID, Server.HtmlEncode(ctrl.Text));
                    ctrl.Text = Server.HtmlEncode(ctrl.Text);
                }
            }
        }
        return allTextEnteredOnPage;
    }

    public Dictionary<string, string> PageControls_Decode()
    {
        Dictionary<string, string> allTextEnteredOnPage = new Dictionary<string, string>();
        foreach (Control c in Page.Controls)
        {
            foreach (Control childc in c.Controls)
            {
                if (childc is TextBox)
                {
                    TextBox ctrl = (TextBox)childc;
                    allTextEnteredOnPage.Add(ctrl.ID, Server.HtmlDecode(ctrl.Text));
                    ctrl.Text = Server.HtmlDecode(ctrl.Text);
                    //ctrl.Attributes.Add("onpaste", "JavaScript:return false;");
                }

                if (childc is HtmlInputText)
                {
                    HtmlInputText ctrl = (HtmlInputText)childc;
                    allTextEnteredOnPage.Add(ctrl.ID, Server.HtmlDecode(ctrl.Value));
                    ctrl.Value = Server.HtmlDecode(ctrl.Value);
                    //ctrl.Attributes.Add("onpaste", "JavaScript:return false;");
                }
            }
        }
        return allTextEnteredOnPage;
    }

    #endregion

}
