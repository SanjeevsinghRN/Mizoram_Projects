using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Dashboard : System.Web.UI.Page
{
    #region PRIVATE FIELDS
   // DashboardBAL objDashboardBAL = null;
  //  EntityMemberDistrictBAL objEntityMemberDistrictDAL = null;
    string AutoRefreshDuration = Convert.ToString(ConfigurationManager.AppSettings["AutoRefreshDuration"]);
    string entitycodeE = string.Empty;
    string entitytype = string.Empty;
    //string entitycodeManual = "T_19437";
    //string entitycodeManual = "T_18480";
    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {

        try
        {

            //Response.AppendHeader("Refresh", AutoRefreshDuration);
            //if (Session["userid"] == null)
            //{
            //    Response.Redirect("~/hConnect/SessionExpiredhCon.htm");
            //}
            //else
            {
                //Http Execution Timeout 
                Server.ScriptTimeout = 200;
                entitycodeE = Convert.ToString(Session["entitycode"]);
                string userRole = Convert.ToString(Session["userrole"]);
                string useridE = Convert.ToString(Session["userid"]);
                ViewState["ERRORLOGID"] = Convert.ToString(Session["entitycode"]);
                entitytype = Convert.ToString(Session["entitytype"]);
                if (entitytype.Equals("H"))
                {
                    //Response.Redirect("~/hConnect/LoginPPN.aspx");
                   // getaffTPA();
                    //lblPayer.Visible = true;
                    //ddltpa.Visible = true;
                    //a_dashbd2.Visible = false;
                    //a_dashbd3.Visible = false;
                }
                if (!IsPostBack)
                {
                    //fillmasterdetails();
                    LoadDetails();

                    string userrole = Session["userrole"].ToString().Trim();
                    switch (entitytype)
                    {
                        case "H":
                            a_ppnhome.HRef = "../PPN/Hospital/UI/HospitalPreauthInbox.aspx";
                            break;
                        case "T":
                            a_ppnhome.HRef = "../PPN/TPA/UI/TPAInbox.aspx";
                            break;
                        case "HS":
                            if (userrole.Contains("Manager") || userrole.Contains("Admin") || userrole.Contains("Power"))
                            {
                                a_ppnhome.HRef = "../PPN/TPA/UI/HSInbox.aspx";
                            }
                            else
                            {
                                Response.Redirect("~/hConnect/LoginPPN.aspx");
                            }
                            break;
                        case "I":
                            a_ppnhome.HRef = "../Payer/PayerInbox.aspx";

                            break;
                        case "D":
                            break;
                        case "C":
                            break;
                        case "P":
                            break;
                        case "B":
                            break;
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('There seems to be an HttpException. Please inform the IT team." + ex.ToString(), true);

        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('There seems to be an exception. Please inform the IT team." + ex.ToString(), true);
        }
    }
    protected void LoadDetails()
    {
        string hospcode = string.Empty;
        if (entitytype.Equals("H"))
        {
           // entitycodeE = ddltpa.SelectedItem.Value;
            hospcode = Convert.ToString(Session["entitycode"]);
           // hideDetails.Visible = false;
        }
        // FillHospitalDistrict();
        // fillMasterTypeData(entitycodeE, "H", "HT");
        // getHealthScheme();
        FillPreauthData( entitycodeE, hospcode);
        //FillClaimsData( entitycodeE, hospcode);
    }
    private void FillPreauthData( string entitycode, string hospcode)
    {

        //try
        //{
        //    lblPreauthFy.Text = GetFinancialYear(DateTime.Now.ToString());
        //    lblclaimsFY.Text = lblPreauthFy.Text;
        //    //,ddlScheme.SelectedValue.Trim(),DdlHospitalTypes.SelectedItem.Text.Trim(),entitycodeManual
        //    //if (ddlHospitalDistrict.SelectedIndex == 0)
        //    //{
        //    //    hospDistrict = "";
        //    //}
        //    //if (ddlScheme.SelectedIndex == 0)
        //    //{
        //    //    SchemeId = "";
        //    //}
        //    //if (DdlHospitalTypes.SelectedIndex == 0)
        //    //{
        //    //    hospType = "";
        //    //}
        //    string fromdate = txtFromDate.Value.Trim();
        //    string Todate = txtToDate.Value.Trim();
        //    if (string.IsNullOrEmpty(fromdate))
        //    {
        //        DateTime date = DateTime.UtcNow.Date;
        //        // DateTime date = DateTime.UtcNow();
        //        string month = date.ToString("MM");
        //        string YEAR = date.ToString("yyyy");
        //        int finYear;
        //        if (Convert.ToInt16(month) < 4)
        //        {
        //            finYear = Convert.ToInt16(YEAR) - 1;
        //        }
        //        else
        //        {
        //            finYear = Convert.ToInt16(YEAR);
        //        }
        //        YEAR = finYear.ToString();
        //        fromdate = "01/04/" + YEAR;
        //        Todate = date.ToString("dd/mm/yyyy");
        //        // fromdate=
        //        // Todate =
        //    }

        //    objDashboardBAL = new DashboardBAL();
        //    DataSet ds = new DataSet();
        //    ds = objDashboardBAL.getPreauth(hospDistrict, SchemeId, hospType, entitycode, fromdate, Todate, hospcode);
        //    DataTable dt = new DataTable();
        //    dt = ds.Tables[0];
        //    if (dt.Rows.Count > 0)
        //    {
        //        Int64 preauthNo24 = 0;
        //        Double preauthAmt24 = 0.00;
        //        Int64 preauthNoCum = 0;
        //        Double preauthAmtCum = 0.00;
        //        CultureInfo cultureInfo = new CultureInfo("en-IN");
        //        CultureInfo hindi = new CultureInfo("hi-IN");
        //        foreach (DataRow row in dt.Rows)
        //        {
        //            Int64 comNo = 0;
        //            Double comAmt = 0.00; ;
        //            if (row[0].ToString().Trim().Equals("SUBMITTED_CUM"))
        //            {
        //                lblSubAmtCum.Text = row[2].ToString().Trim();
        //                if (lblSubAmtCum.Text.Length < 1)
        //                    lblSubAmtCum.Text = "0.00";
        //                lblSubNoCum.Text = row[1].ToString().Trim();
        //                preauthNoCum = preauthNoCum + (row[1].ToString().Trim() != null ? Convert.ToInt64(row[1].ToString().Trim()) : 0);
        //                preauthAmtCum = preauthAmtCum + (String.IsNullOrEmpty(row[2].ToString().Trim()) ? 0.00 : Convert.ToDouble(row[2].ToString().Trim()));

        //                comNo = (row[1].ToString().Trim() != null ? Convert.ToInt64(row[1].ToString().Trim()) : 0);
        //                comAmt = (String.IsNullOrEmpty(row[2].ToString().Trim()) ? 0.00 : Convert.ToDouble(row[2].ToString().Trim()));
        //                lblSubAmtCum.Text = string.Format(cultureInfo, "{0:C}", comAmt);
        //                lblSubNoCum.Text = IsNumeric(string.Format(hindi, "{0:#,#}", comNo));
        //            }
        //            else if (row[0].Equals("SUBMITTED_24HRS"))
        //            {
        //                lblSubAmt24hr.Text = row[2].ToString().Trim();
        //                if (lblSubAmt24hr.Text.Length < 1)
        //                    lblSubAmt24hr.Text = "0.00";
        //                lblSubNo24hr.Text = row[1].ToString().Trim();
        //                preauthNo24 = preauthNo24 + (row[1].ToString().Trim() != null ? Convert.ToInt64(row[1].ToString().Trim()) : 0);
        //                preauthAmt24 = preauthAmt24 + (String.IsNullOrEmpty(row[2].ToString().Trim()) ? 0.00 : Convert.ToDouble(row[2].ToString().Trim()));

        //                comNo = (row[1].ToString().Trim() != null ? Convert.ToInt64(row[1].ToString().Trim()) : 0);
        //                comAmt = (String.IsNullOrEmpty(row[2].ToString().Trim()) ? 0.00 : Convert.ToDouble(row[2].ToString().Trim()));
        //                lblSubAmt24hr.Text = string.Format(cultureInfo, "{0:C}", comAmt);
        //                lblSubNo24hr.Text = IsNumeric(string.Format(hindi, "{0:#,#}", comNo));
        //            }
        //            else if (row[0].ToString().Trim().Equals("APPROVED_CUM"))
        //            {
        //                lblApprCumAmt.Text = row[2].ToString().Trim();
        //                if (lblApprCumAmt.Text.Length < 1)
        //                    lblApprCumAmt.Text = "0.00";
        //                lblApprCum.Text = row[1].ToString().Trim();
        //                preauthNoCum = preauthNoCum + (row[1].ToString().Trim() != null ? Convert.ToInt64(row[1].ToString().Trim()) : 0);
        //                preauthAmtCum = preauthAmtCum + (String.IsNullOrEmpty(row[2].ToString().Trim()) ? 0.00 : Convert.ToDouble(row[2].ToString().Trim()));

        //                comNo = (row[1].ToString().Trim() != null ? Convert.ToInt64(row[1].ToString().Trim()) : 0);
        //                comAmt = (String.IsNullOrEmpty(row[2].ToString().Trim()) ? 0.00 : Convert.ToDouble(row[2].ToString().Trim()));
        //                lblApprCumAmt.Text = string.Format(cultureInfo, "{0:C}", comAmt);
        //                lblApprCum.Text = IsNumeric(string.Format(hindi, "{0:#,#}", comNo));
        //            }
        //            else if (row[0].Equals("APPROVED_24HRS"))
        //            {
        //                lblAppr24amt.Text = row[2].ToString().Trim();
        //                if (lblAppr24amt.Text.Length < 1)
        //                    lblAppr24amt.Text = "0.00";
        //                lblAppr24hr.Text = row[1].ToString().Trim();
        //                preauthNo24 = preauthNo24 + (row[1].ToString().Trim() != null ? Convert.ToInt64(row[1].ToString().Trim()) : 0);
        //                preauthAmt24 = preauthAmt24 + (String.IsNullOrEmpty(row[2].ToString().Trim()) ? 0.00 : Convert.ToDouble(row[2].ToString().Trim()));

        //                comNo = (row[1].ToString().Trim() != null ? Convert.ToInt64(row[1].ToString().Trim()) : 0);
        //                comAmt = (String.IsNullOrEmpty(row[2].ToString().Trim()) ? 0.00 : Convert.ToDouble(row[2].ToString().Trim()));
        //                lblAppr24amt.Text = string.Format(cultureInfo, "{0:C}", comAmt);
        //                lblAppr24hr.Text = IsNumeric(string.Format(hindi, "{0:#,#}", comNo));
        //            }
        //            else if (row[0].Equals("DENIED_CUM"))
        //            {
        //                lblDenAmtCum.Text = row[2].ToString().Trim();
        //                if (lblDenAmtCum.Text.Length < 1)
        //                    lblDenAmtCum.Text = "0.00";
        //                lblDenNocum.Text = row[1].ToString().Trim();
        //                preauthNoCum = preauthNoCum + (row[1].ToString().Trim() != null ? Convert.ToInt64(row[1].ToString().Trim()) : 0);
        //                preauthAmtCum = preauthAmtCum + (String.IsNullOrEmpty(row[2].ToString().Trim()) ? 0.00 : Convert.ToDouble(row[2].ToString().Trim()));

        //                comNo = (row[1].ToString().Trim() != null ? Convert.ToInt64(row[1].ToString().Trim()) : 0);
        //                comAmt = (String.IsNullOrEmpty(row[2].ToString().Trim()) ? 0.00 : Convert.ToDouble(row[2].ToString().Trim()));
        //                lblDenAmtCum.Text = string.Format(cultureInfo, "{0:C}", comAmt);
        //                lblDenNocum.Text = IsNumeric(string.Format(hindi, "{0:#,#}", comNo));
        //            }
        //            else if (row[0].Equals("DENIED_24HRS"))
        //            {
        //                lblDenAmt.Text = row[2].ToString().Trim();
        //                if (lblDenAmt.Text.Length < 1)
        //                    lblDenAmt.Text = "0.00";
        //                lblDenNo24hr.Text = row[1].ToString().Trim();
        //                preauthNo24 = preauthNo24 + (row[1].ToString().Trim() != null ? Convert.ToInt64(row[1].ToString().Trim()) : 0);
        //                preauthAmt24 = preauthAmt24 + (String.IsNullOrEmpty(row[2].ToString().Trim()) ? 0.00 : Convert.ToDouble(row[2].ToString().Trim()));

        //                comNo = (row[1].ToString().Trim() != null ? Convert.ToInt64(row[1].ToString().Trim()) : 0);
        //                comAmt = (String.IsNullOrEmpty(row[2].ToString().Trim()) ? 0.00 : Convert.ToDouble(row[2].ToString().Trim()));
        //                lblDenAmt.Text = string.Format(cultureInfo, "{0:C}", comAmt);
        //                lblDenNo24hr.Text = IsNumeric(string.Format(hindi, "{0:#,#}", comNo));
        //            }
        //            else if (row[0].Equals("ENHANCE_CUM"))
        //            {
        //                lblEnhCumAmt.Text = row[2].ToString().Trim();
        //                if (lblEnhCumAmt.Text.Length < 1)
        //                    lblEnhCumAmt.Text = "0.00";
        //                lblEnhCumNo.Text = row[1].ToString().Trim();
        //                preauthNoCum = preauthNoCum + (row[1].ToString().Trim() != null ? Convert.ToInt64(row[1].ToString().Trim()) : 0);
        //                preauthAmtCum = preauthAmtCum + (String.IsNullOrEmpty(row[2].ToString().Trim()) ? 0.00 : Convert.ToDouble(row[2].ToString().Trim()));

        //                comNo = (row[1].ToString().Trim() != null ? Convert.ToInt64(row[1].ToString().Trim()) : 0);
        //                comAmt = (String.IsNullOrEmpty(row[2].ToString().Trim()) ? 0.00 : Convert.ToDouble(row[2].ToString().Trim()));
        //                lblEnhCumAmt.Text = string.Format(cultureInfo, "{0:C}", comAmt);
        //                lblEnhCumNo.Text = IsNumeric(string.Format(hindi, "{0:#,#}", comNo));
        //            }
        //            else if (row[0].Equals("ENHANCE_24HRS"))
        //            {
        //                LblEnh24Amt.Text = row[2].ToString().Trim();
        //                if (LblEnh24Amt.Text.Length < 1)
        //                    LblEnh24Amt.Text = "0.00";
        //                lblEnh24No.Text = row[1].ToString().Trim();
        //                preauthNo24 = preauthNo24 + (row[1].ToString().Trim() != null ? Convert.ToInt64(row[1].ToString().Trim()) : 0);
        //                preauthAmt24 = preauthAmt24 + (String.IsNullOrEmpty(row[2].ToString().Trim()) ? 0.00 : Convert.ToDouble(row[2].ToString().Trim()));

        //                comNo = (row[1].ToString().Trim() != null ? Convert.ToInt64(row[1].ToString().Trim()) : 0);
        //                comAmt = (String.IsNullOrEmpty(row[2].ToString().Trim()) ? 0.00 : Convert.ToDouble(row[2].ToString().Trim()));
        //                LblEnh24Amt.Text = string.Format(cultureInfo, "{0:C}", comAmt);
        //                lblEnh24No.Text = IsNumeric(string.Format(hindi, "{0:#,#}", comNo));
        //            }
        //            else if (row[0].ToString().Trim().Equals("ENHANCED_CUM"))
        //            {
        //                lblEnhdCumAmt.Text = row[2].ToString().Trim();
        //                if (lblEnhdCumAmt.Text.Length < 1)
        //                    lblEnhdCumAmt.Text = "0.00";
        //                lblEnhdCumNo.Text = row[1].ToString().Trim();
        //                preauthNoCum = preauthNoCum + (row[1].ToString().Trim() != null ? Convert.ToInt64(row[1].ToString().Trim()) : 0);
        //                preauthAmtCum = preauthAmtCum + (String.IsNullOrEmpty(row[2].ToString().Trim()) ? 0.00 : Convert.ToDouble(row[2].ToString().Trim()));

        //                comNo = (row[1].ToString().Trim() != null ? Convert.ToInt64(row[1].ToString().Trim()) : 0);
        //                comAmt = (String.IsNullOrEmpty(row[2].ToString().Trim()) ? 0.00 : Convert.ToDouble(row[2].ToString().Trim()));
        //                lblEnhdCumAmt.Text = string.Format(cultureInfo, "{0:C}", comAmt);
        //                lblEnhdCumNo.Text = IsNumeric(string.Format(hindi, "{0:#,#}", comNo));
        //            }
        //            else if (row[0].ToString().Trim().Equals("ENHANCED_24HRS"))
        //            {
        //                lblEnhd24Amt.Text = row[2].ToString().Trim();
        //                if (lblEnhd24Amt.Text.Length < 1)
        //                    lblEnhd24Amt.Text = "0.00";
        //                lblEnhd24no.Text = row[1].ToString().Trim();
        //                preauthNo24 = preauthNo24 + (row[1].ToString().Trim() != null ? Convert.ToInt64(row[1].ToString().Trim()) : 0);
        //                preauthAmt24 = preauthAmt24 + (String.IsNullOrEmpty(row[2].ToString().Trim()) ? 0.00 : Convert.ToDouble(row[2].ToString().Trim()));

        //                comNo = (row[1].ToString().Trim() != null ? Convert.ToInt64(row[1].ToString().Trim()) : 0);
        //                comAmt = (String.IsNullOrEmpty(row[2].ToString().Trim()) ? 0.00 : Convert.ToDouble(row[2].ToString().Trim()));
        //                lblEnhd24Amt.Text = string.Format(cultureInfo, "{0:C}", comAmt);
        //                lblEnhd24no.Text = IsNumeric(string.Format(hindi, "{0:#,#}", comNo));
        //            }
        //            else if (row[0].ToString().Trim().Equals("ENHANCE-DENIED_CUM"))
        //            {
        //                lblEnhDntCumAmt.Text = row[2].ToString().Trim();
        //                if (lblEnhDntCumAmt.Text.Length < 1)
        //                    lblEnhDntCumAmt.Text = "0.00";
        //                lblEnhDntCumNo.Text = row[1].ToString().Trim();
        //                preauthNoCum = preauthNoCum + (row[1].ToString().Trim() != null ? Convert.ToInt64(row[1].ToString().Trim()) : 0);
        //                preauthAmtCum = preauthAmtCum + (String.IsNullOrEmpty(row[2].ToString().Trim()) ? 0.00 : Convert.ToDouble(row[2].ToString().Trim()));

        //                comNo = (row[1].ToString().Trim() != null ? Convert.ToInt64(row[1].ToString().Trim()) : 0);
        //                comAmt = (String.IsNullOrEmpty(row[2].ToString().Trim()) ? 0.00 : Convert.ToDouble(row[2].ToString().Trim()));
        //                lblEnhDntCumAmt.Text = string.Format(cultureInfo, "{0:C}", comAmt);
        //                lblEnhDntCumNo.Text = IsNumeric(string.Format(hindi, "{0:#,#}", comNo));
        //            }
        //            else if (row[0].ToString().Trim().Equals("ENHANCE-DENIED_24HRS"))
        //            {
        //                lblEnhDnt24Amt.Text = row[2].ToString().Trim();
        //                if (lblEnhDnt24Amt.Text.Length < 1)
        //                    lblEnhDnt24Amt.Text = "0.00";
        //                lblEnhDnt24No.Text = row[1].ToString().Trim();
        //                preauthNo24 = preauthNo24 + (row[1].ToString().Trim() != null ? Convert.ToInt64(row[1].ToString().Trim()) : 0);
        //                preauthAmt24 = preauthAmt24 + (String.IsNullOrEmpty(row[2].ToString().Trim()) ? 0.00 : Convert.ToDouble(row[2].ToString().Trim()));

        //                comNo = (row[1].ToString().Trim() != null ? Convert.ToInt64(row[1].ToString().Trim()) : 0);
        //                comAmt = (String.IsNullOrEmpty(row[2].ToString().Trim()) ? 0.00 : Convert.ToDouble(row[2].ToString().Trim()));
        //                lblEnhDnt24Amt.Text = string.Format(cultureInfo, "{0:C}", comAmt);
        //                lblEnhDnt24No.Text = IsNumeric(string.Format(hindi, "{0:#,#}", comNo));
        //            }
        //            else if (row[0].ToString().Trim().Equals("NEED MORE INFO_CUM"))
        //            {
        //                lblNeedInfoCumAmt.Text = row[2].ToString().Trim();
        //                if (lblNeedInfoCumAmt.Text.Length < 1)
        //                    lblNeedInfoCumAmt.Text = "0.00";
        //                lblNeedInfoCumNo.Text = row[1].ToString().Trim();
        //                preauthNoCum = preauthNoCum + (row[1].ToString().Trim() != null ? Convert.ToInt64(row[1].ToString().Trim()) : 0);
        //                preauthAmtCum = preauthAmtCum + (String.IsNullOrEmpty(row[2].ToString().Trim()) ? 0.00 : Convert.ToDouble(row[2].ToString().Trim()));

        //                comNo = (row[1].ToString().Trim() != null ? Convert.ToInt64(row[1].ToString().Trim()) : 0);
        //                comAmt = (String.IsNullOrEmpty(row[2].ToString().Trim()) ? 0.00 : Convert.ToDouble(row[2].ToString().Trim()));
        //                lblNeedInfoCumAmt.Text = string.Format(cultureInfo, "{0:C}", comAmt);
        //                lblNeedInfoCumNo.Text = IsNumeric(string.Format(hindi, "{0:#,#}", comNo));
        //            }
        //            else if (row[0].Equals("NEED MORE INFO_24HRS"))
        //            {
        //                lblNeedInfo24Amnt.Text = row[2].ToString().Trim();
        //                if (lblNeedInfo24Amnt.Text.Length < 1)
        //                    lblNeedInfo24Amnt.Text = "0.00";
        //                lblNeedInfo24No.Text = row[1].ToString().Trim();
        //                preauthNo24 = preauthNo24 + (row[1].ToString().Trim() != null ? Convert.ToInt64(row[1].ToString().Trim()) : 0);
        //                preauthAmt24 = preauthAmt24 + (String.IsNullOrEmpty(row[2].ToString().Trim()) ? 0.00 : Convert.ToDouble(row[2].ToString().Trim()));

        //                comNo = (row[1].ToString().Trim() != null ? Convert.ToInt64(row[1].ToString().Trim()) : 0);
        //                comAmt = (String.IsNullOrEmpty(row[2].ToString().Trim()) ? 0.00 : Convert.ToDouble(row[2].ToString().Trim()));
        //                lblNeedInfo24Amnt.Text = string.Format(cultureInfo, "{0:C}", comAmt);
        //                lblNeedInfo24No.Text = IsNumeric(string.Format(hindi, "{0:#,#}", comNo));
        //            }
        //            else if (row[0].ToString().Trim().Equals("INFOSUBMITTED_CUM"))
        //            {
        //                lblInfoCumAmt.Text = row[2].ToString().Trim();
        //                if (lblInfoCumAmt.Text.Length < 1)
        //                    lblInfoCumAmt.Text = "0.00";
        //                lblInfoCumNo.Text = row[1].ToString().Trim();
        //                preauthNoCum = preauthNoCum + (row[1].ToString().Trim() != null ? Convert.ToInt64(row[1].ToString().Trim()) : 0);
        //                preauthAmtCum = preauthAmtCum + (String.IsNullOrEmpty(row[2].ToString().Trim()) ? 0.00 : Convert.ToDouble(row[2].ToString().Trim()));

        //                comNo = (row[1].ToString().Trim() != null ? Convert.ToInt64(row[1].ToString().Trim()) : 0);
        //                comAmt = (String.IsNullOrEmpty(row[2].ToString().Trim()) ? 0.00 : Convert.ToDouble(row[2].ToString().Trim()));
        //                lblInfoCumAmt.Text = string.Format(cultureInfo, "{0:C}", comAmt);
        //                lblInfoCumNo.Text = IsNumeric(string.Format(hindi, "{0:#,#}", comNo));
        //            }
        //            else if (row[0].Equals("INFOSUBMITTED_24HRS"))
        //            {
        //                lblInfo24Amt.Text = row[2].ToString().Trim();
        //                if (lblInfo24Amt.Text.Length < 1)
        //                    lblInfo24Amt.Text = "0.00";
        //                lblInfo24No.Text = row[1].ToString().Trim();
        //                preauthNo24 = preauthNo24 + (row[1].ToString().Trim() != null ? Convert.ToInt64(row[1].ToString().Trim()) : 0);
        //                preauthAmt24 = preauthAmt24 + (String.IsNullOrEmpty(row[2].ToString().Trim()) ? 0.00 : Convert.ToDouble(row[2].ToString().Trim()));

        //                comNo = (row[1].ToString().Trim() != null ? Convert.ToInt64(row[1].ToString().Trim()) : 0);
        //                comAmt = (String.IsNullOrEmpty(row[2].ToString().Trim()) ? 0.00 : Convert.ToDouble(row[2].ToString().Trim()));
        //                lblInfo24Amt.Text = string.Format(cultureInfo, "{0:C}", comAmt);
        //                lblInfo24No.Text = IsNumeric(string.Format(hindi, "{0:#,#}", comNo));
        //            }
        //            else if (row[0].ToString().Trim().Equals("CANCELLED_CUM"))
        //            {
        //                lblCanCumamt.Text = row[2].ToString().Trim();
        //                if (lblCanCumamt.Text.Length < 1)
        //                    lblCanCumamt.Text = "0.00";
        //                lblCanCumno.Text = row[1].ToString().Trim();
        //                preauthNoCum = preauthNoCum + (row[1].ToString().Trim() != null ? Convert.ToInt64(row[1].ToString().Trim()) : 0);
        //                preauthAmtCum = preauthAmtCum + (String.IsNullOrEmpty(row[2].ToString().Trim()) ? 0.00 : Convert.ToDouble(row[2].ToString().Trim()));

        //                comNo = (row[1].ToString().Trim() != null ? Convert.ToInt64(row[1].ToString().Trim()) : 0);
        //                comAmt = (String.IsNullOrEmpty(row[2].ToString().Trim()) ? 0.00 : Convert.ToDouble(row[2].ToString().Trim()));
        //                lblCanCumamt.Text = string.Format(cultureInfo, "{0:C}", comAmt);
        //                lblCanCumno.Text = IsNumeric(string.Format(hindi, "{0:#,#}", comNo));
        //            }
        //            else if (row[0].Equals("CANCELLED_24HRS"))
        //            {
        //                lblCan24amt.Text = row[2].ToString().Trim();
        //                if (lblCan24amt.Text.Length < 1)
        //                    lblCan24amt.Text = "0.00";
        //                lblCan24no.Text = row[1].ToString().Trim();
        //                preauthNo24 = preauthNo24 + (row[1].ToString().Trim() != null ? Convert.ToInt64(row[1].ToString().Trim()) : 0);
        //                preauthAmt24 = preauthAmt24 + (String.IsNullOrEmpty(row[2].ToString().Trim()) ? 0.00 : Convert.ToDouble(row[2].ToString().Trim()));

        //                comNo = (row[1].ToString().Trim() != null ? Convert.ToInt64(row[1].ToString().Trim()) : 0);
        //                comAmt = (String.IsNullOrEmpty(row[2].ToString().Trim()) ? 0.00 : Convert.ToDouble(row[2].ToString().Trim()));
        //                lblCan24amt.Text = string.Format(cultureInfo, "{0:C}", comAmt);
        //                lblCan24no.Text = IsNumeric(string.Format(hindi, "{0:#,#}", comNo));
        //            }
        //        }


        //        lblPretotal24No.Text = IsNumeric(string.Format(hindi, "{0:#,#}", preauthNo24));
        //        lblPretotal24Amt.Text = string.Format(cultureInfo, "{0:C}", preauthAmt24);
        //        lblPretotalCumno.Text = IsNumeric(string.Format(hindi, "{0:#,#}", preauthNoCum));
        //        lblPretotalCumAmt.Text = string.Format(cultureInfo, "{0:C}", preauthAmtCum);
               

        //    }

        //}
        //catch (HttpException ex)
        //{
        //    throw ex;
        //}
    }
}
