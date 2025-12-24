//using Nancy;
using Microsoft.Ajax.Utilities;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.Caching;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class Dashboard_HighEndPerformance : Page
{
    private const int CacheDurationMinutes = 60;
    ReportBAL objReportBAL = null;

    protected void Page_Load(object sender, EventArgs e)
    {
        objReportBAL = new ReportBAL();
        divAlert.Style["display"] = "none";
        divOverlay.Style["display"] = "none";
        if (!IsPostBack)
        {
            try
            {
                ClearAllSessions();
                // BindReportsDropdown();
                // Bind reports dropdown
                ddlreports.SelectedValue = "HEPP"; // Bind filtered policy years
               ListItem[] allPrefixes = new ReportBAL().getRefNoPrefix() ?? new ListItem[0]; string[] order = { "14", "13", "12", "K" }; 
                List<ListItem> filtered = allPrefixes .Where(x => order.Contains(x.Value)) .OrderBy(x => Array.IndexOf(order, x.Value)) .ToList(); 
                ddlRefNoPrefix.Items.Clear(); 
                ddlRefNoPrefix.Items.AddRange(filtered.ToArray());
                ListItem defaultItem = ddlRefNoPrefix.Items.FindByValue("14"); 
                if (defaultItem != null) 
                { ddlRefNoPrefix.ClearSelection(); defaultItem.Selected = true; } 
                // Set default labels lblPrevYear.Text = "13"; lblCurrYear.Text = "14"; // Show report
                ShowReport("HEPP");
                divAlert.Style["display"] = "none";
                // Set default labels
                //lblPrevYear.Text = "13";
                //lblCurrYear.Text = "14";

                // Fetch report year data once and store in ViewState
                DataTable dt_date = objReportBAL.get_REPORT_YEAR_V1();
                ViewState["ReportYearData"] = dt_date;

                // Show default report
                ShowReport("HEPP");
                UpdateHeaderWithValidDates();
            }
            catch (Exception ex)
            {
                LogError("Page_Load", ex);
            }
        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        try
        {
            ClearAllSessions();

            string refNoPrefix = ddlRefNoPrefix.SelectedValue;
            string refNoFilter = (!string.IsNullOrEmpty(refNoPrefix) && refNoPrefix != "0") ? refNoPrefix + "%" : null;

            // Store filters in ViewState
            ViewState["IsFiltered"] = true;
            ViewState["AppliedFromDate"] = txtFromDate.Text;
            ViewState["AppliedToDate"] = txtToDate.Text;
            ViewState["AppliedPolicyYear"] = ddlRefNoPrefix.SelectedItem != null
                                             ? ddlRefNoPrefix.SelectedItem.Text
                                             : "14";

            // Parse dates
            DateTime? fromDate = null, toDate = null;
            if (!string.IsNullOrEmpty(txtFromDate.Text))
                fromDate = DateTime.ParseExact(txtFromDate.Text, "dd-MM-yyyy", null);
            if (!string.IsNullOrEmpty(txtToDate.Text))
                toDate = DateTime.ParseExact(txtToDate.Text, "dd-MM-yyyy", null);

            // Validate From <= To
            if (fromDate.HasValue && toDate.HasValue && fromDate.Value > toDate.Value)
            {
                ShowAlert("From Date cannot be later than To Date.");
                return;
            }

            // Validate against policy year
            DataTable dt_date = ViewState["ReportYearData"] as DataTable;
            if (dt_date == null)
            {
                dt_date = objReportBAL.get_REPORT_YEAR_V1();
                ViewState["ReportYearData"] = dt_date;
            }

            DataRow[] rows = dt_date.Select("REFNOPREFIX = '" + refNoPrefix + "'");
            if (rows.Length > 0)
            {
                DateTime validFrom = Convert.ToDateTime(rows[0]["FROMDATE"]);
                DateTime validTo = Convert.ToDateTime(rows[0]["TODATE"]);
                DateTime maxToDate = DateTime.Now.AddDays(-1);
                if (validTo > maxToDate) validTo = maxToDate;

                if (fromDate.HasValue && fromDate.Value < validFrom)
                {
                    ShowAlert("From Date cannot be earlier than " + validFrom.ToString("dd-MMM-yyyy"));
                    return;
                }

                if (toDate.HasValue && toDate.Value > validTo)
                {
                    ShowAlert("To Date cannot be later than " + validTo.ToString("dd-MMM-yyyy"));
                    return;
                }
            }

            // Fetch report
            string reportType = ddlreports.SelectedValue;
            DataTable dt = FetchReport(reportType, refNoFilter, fromDate, toDate);

            // Update labels & header
            if (fromDate.HasValue && toDate.HasValue)
            {
                UpdateLabelsAndHeaderWithDates(reportType, fromDate.Value, toDate.Value);
            }
            else
            {
                // Use fallback to get header and labels from policy year
                UpdateHeaderWithValidDates();
            }

            // Show only selected repeater
            ShowOnlyRepeater(reportType);
            updMain.Update();
        }
        catch (Exception ex)
        {
            LogError("btnSearch_Click", ex);
        }
    }
    private void ShowAlert(string message)
    {
        lblAlertMessage.InnerText = message;

        // Show the alert and overlay
        divAlert.Style["display"] = "block";
        divOverlay.Style["display"] = "block";

        // Register script to ensure panel updates inside UpdatePanel
        ScriptManager.RegisterStartupScript(this, this.GetType(), "ShowAlertModal", "", true);
    }


    private void ClearAllSessions()
    {
        Session.Remove("HospitalFilteredData");
        Session.Remove("SpecialityFilteredData");
        Session.Remove("CMCHISFilteredData");
        Session.Remove("PMJAYFilteredData");
        Session.Remove("PackageYearly");
    }

    private DataTable FetchReport(string reportType, string refNoFilter, DateTime? fromDate, DateTime? toDate)
    {
        DataTable dt = null;
        switch (reportType)
        {
            case "HEPP":
                dt = new ReportDAL().get_PackageYearlyComparison(refNoFilter, fromDate, toDate);
                rptHighEnd.DataSource = dt;
                rptHighEnd.DataBind();
                repter1.Style["display"] = (dt != null && dt.Rows.Count > 0) ? "block" : "none";
                Session["PackageYearly"] = dt;
                break;

            case "HEPH":
                dt = new ReportDAL().get_HospitalYearlyComparison(refNoFilter, fromDate, toDate);
                rptHighEndHospital.DataSource = dt;
                rptHighEndHospital.DataBind();
                repter2.Style["display"] = (dt != null && dt.Rows.Count > 0) ? "block" : "none";
                Session["HospitalFilteredData"] = dt;
                break;

            case "SPP":
                dt = new ReportDAL().get_SpecialityYearlyComparison(refNoFilter, fromDate, toDate);
                rptSpecialtyPerformance.DataSource = dt;
                rptSpecialtyPerformance.DataBind();
                repter3.Style["display"] = (dt != null && dt.Rows.Count > 0) ? "block" : "none";
                Session["SpecialityFilteredData"] = dt;
                break;

            case "CMCHISP":
                dt = new ReportDAL().GetCMCHISPackages(refNoFilter, fromDate, toDate);
                rptcmchispkg.DataSource = dt;
                rptcmchispkg.DataBind();
                repter4.Style["display"] = (dt != null && dt.Rows.Count > 0) ? "block" : "none";
                Session["CMCHISFilteredData"] = dt;
                break;

            case "PMJAYP":
                dt = new ReportDAL().GetPMJAYPackages(refNoFilter, fromDate, toDate);
                rptPMJAYPackages.DataSource = dt;
                rptPMJAYPackages.DataBind();
                repter5.Style["display"] = (dt != null && dt.Rows.Count > 0) ? "block" : "none";
                Session["PMJAYFilteredData"] = dt;
                break;
        }
        return dt;
    }

    private void UpdateLabelsAndHeaderWithDates(string reportType, DateTime fromDate, DateTime toDate)
    {
        string currRange = fromDate.ToString("dd-MM-yyyy") + " to " + toDate.ToString("dd-MM-yyyy");
        string prevRange = fromDate.AddYears(-1).ToString("dd-MM-yyyy") + " to " + toDate.AddYears(-1).ToString("dd-MM-yyyy");

        switch (reportType)
        {
            case "HEPP":
                lblCurrYear.Text = currRange;
                lblPrevYear.Text = prevRange;
                break;

            case "HEPH":
                lblCurrYearh.Text = currRange;
                lblPrevYearh.Text = prevRange;
                break;

            case "SPP":
                lblCurrYears.Text = currRange;
                lblPrevYears.Text = prevRange;
                break;
        }

        string reportName = ddlreports.SelectedItem != null ? ddlreports.SelectedItem.Text : "";
        string policyYear = ddlRefNoPrefix.SelectedItem != null ? ddlRefNoPrefix.SelectedItem.Text : "";
        h2Header.InnerText = string.Format("{0}: Policy Year {1} - From : {2} To : {3}",
                                           reportName, policyYear,
                                           fromDate.ToString("dd-MM-yyyy"),
                                           toDate.ToString("dd-MM-yyyy"));
    }

    private void UpdateHeaderWithValidDates()
    {
        DataTable dt_date = ViewState["ReportYearData"] as DataTable;
        if (dt_date == null) return;

        string refNoPrefix = ddlRefNoPrefix.SelectedValue;

        // Find current row
        DataRow[] currentRows = dt_date.Select("REFNOPREFIX = '" + refNoPrefix + "'");
        DataRow[] prevRows = null;

        // Find previous year based on mapping
        switch (refNoPrefix)
        {
            case "14":
                prevRows = dt_date.Select("REFNOPREFIX = '13'");
                break;
            case "13":
                prevRows = dt_date.Select("REFNOPREFIX = '12'");
                break;
            case "12":
                prevRows = dt_date.Select("REFNOPREFIX = 'K'");
                break;
            default:
                prevRows = null;
                break;
        }

        DateTime currFrom = DateTime.MinValue, currTo = DateTime.MinValue;
        DateTime prevFrom = DateTime.MinValue, prevTo = DateTime.MinValue;

        if (currentRows.Length > 0)
        {
            currFrom = Convert.ToDateTime(currentRows[0]["FROMDATE"]);
            currTo = Convert.ToDateTime(currentRows[0]["TODATE"]);

            DateTime maxToDate = DateTime.Now.AddDays(-1);
            if (currTo > maxToDate)
                currTo = maxToDate;
        }

        if (prevRows != null && prevRows.Length > 0)
        {
            prevFrom = Convert.ToDateTime(prevRows[0]["FROMDATE"]);
            prevTo = Convert.ToDateTime(prevRows[0]["TODATE"]);

            DateTime maxToDate = DateTime.Now.AddDays(-1);
            if (prevTo > maxToDate)
                prevTo = maxToDate;
        }

        string reportName = ddlreports.SelectedItem != null
            ? ddlreports.SelectedItem.Text
            : "";
        string policyYear = ddlRefNoPrefix.SelectedItem != null
            ? ddlRefNoPrefix.SelectedItem.Text
            : "";

        // Main header always shows current year
        h2Header.InnerText = string.Format(
            "{0}: Policy Year {1} - From : {2} To : {3}",
            reportName,
            policyYear,
            currFrom != DateTime.MinValue ? currFrom.ToString("dd-MM-yyyy") : "-",
            currTo != DateTime.MinValue ? currTo.ToString("dd-MM-yyyy") : "-"
        );

        // Prepare label values
        string prevRange = (prevFrom != DateTime.MinValue && prevTo != DateTime.MinValue)
            ? prevFrom.ToString("dd-MM-yyyy") + " to " + prevTo.ToString("dd-MM-yyyy")
            : "-";

        string currRange = (currFrom != DateTime.MinValue && currTo != DateTime.MinValue)
            ? currFrom.ToString("dd-MM-yyyy") + " to " + currTo.ToString("dd-MM-yyyy")
            : "-";

        // Assign labels based on report type
        switch (ddlreports.SelectedValue)
        {
            case "HEPP":
                lblPrevYear.Text = prevRange;
                lblCurrYear.Text = currRange;
                break;

            case "HEPH":
                lblPrevYearh.Text = prevRange;
                lblCurrYearh.Text = currRange;
                break;

            case "SPP":
                lblPrevYears.Text = prevRange;
                lblCurrYears.Text = currRange;
                break;

                // Add more report types here if needed
        }

        updMain.Update();
    }



    #region Data Caching and Retrieval
    private DataTable GetCachedData(string cacheKey, Func<DataTable> dataRetrievalFunc)
    {
        try
        {
            var cachedData = Cache[cacheKey] as DataTable;
            if (cachedData == null)
            {
                cachedData = dataRetrievalFunc();
                if (cachedData != null)
                {
                    Cache.Insert(cacheKey, cachedData, null,
                        DateTime.Now.AddMinutes(CacheDurationMinutes),
                        Cache.NoSlidingExpiration);
                }
            }
            return cachedData;
        }
        catch (Exception ex)
        {
            LogError("GetCachedData: " + cacheKey, ex);
            return null;
        }
    }
    #endregion

    #region Binding Reports
    // === Generic Binder ===
    private void BindRepeater(Repeater repeater, string cacheKey, Func<DataTable> dataRetrievalFunc, string grandTotalColumn = null)
    {
        try
        {
            DataTable dt = GetCachedData(cacheKey, dataRetrievalFunc);
            repeater.DataSource = dt;
            repeater.DataBind();


            if (!string.IsNullOrEmpty(grandTotalColumn))
            {
                ViewState[repeater.ID + "_GrandTotalColumn"] = grandTotalColumn;
            }
        }
        catch (Exception ex)
        {
            LogError("BindRepeater - " + cacheKey, ex);
        }
    }

    // === Generic Row Highlighter for "Grand Total" ===
    protected void Repeater_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            Repeater repeater = (Repeater)sender;

            // Read grand total column name from ViewState
            string grandTotalColumn = ViewState[repeater.ID + "_GrandTotalColumn"] as string;

            if (!string.IsNullOrEmpty(grandTotalColumn))
            {
                DataRowView drv = (DataRowView)e.Item.DataItem;

                if (drv[grandTotalColumn].ToString() == "Grand Total")
                {
                    HtmlTableRow tr = (HtmlTableRow)e.Item.FindControl("trRow");
                    if (tr != null)
                    {
                        tr.BgColor = "LightGray";
                        tr.Style["font-weight"] = "bold";
                    }
                }
            }

        }
    }

    //private void BindHighEndPerformance()
    //{
    //    try
    //    {
    //        DataTable dt = GetCachedData("HighEndPerformance", () => new ReportDAL().get_PackageYearlyComparison());
    //        dt = PrepareHighEndData(dt);
    //        rptHighEnd.DataSource = dt;
    //        rptHighEnd.DataBind();
    //    }
    //    catch (Exception ex)
    //    {
    //        LogError("BindHighEndPerformance", ex);
    //    }
    //}
    protected void rptHighEnd_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            DataRowView drv = (DataRowView)e.Item.DataItem;

            if (drv["PackageName"].ToString() == "Grand Total")
            {
                // Get the <tr> row
                HtmlTableRow tr = (HtmlTableRow)e.Item.FindControl("trRow");
                if (tr != null)
                {
                    tr.BgColor = "LightGray";           // Highlight background
                    tr.Style["font-weight"] = "bold";   // Make all cells bold
                }
            }
        }
    }


    protected void rptHighEndHospital_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            DataRowView drv = (DataRowView)e.Item.DataItem;

            if (drv["HospitalName"].ToString() == "Grand Total")
            {
                // Get the <tr> row
                HtmlTableRow tr = (HtmlTableRow)e.Item.FindControl("trRow");
                if (tr != null)
                {
                    tr.BgColor = "LightGray";           // Highlight background
                    tr.Style["font-weight"] = "bold";   // Make all cells bold
                }
            }
        }
    }
    protected void rptSpecialtyPerformance_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            DataRowView drv = (DataRowView)e.Item.DataItem;

            if (drv["PackageCategory"].ToString() == "Grand Total")
            {
                // Get the <tr> row
                HtmlTableRow tr = (HtmlTableRow)e.Item.FindControl("trRow");
                if (tr != null)
                {
                    tr.BgColor = "LightGray";           // Highlight background
                    tr.Style["font-weight"] = "bold";   // Make all cells bold
                }
            }
        }
    }

    protected void rptcmchispkg_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            DataRowView drv = (DataRowView)e.Item.DataItem;

            if (drv["PackageName"].ToString() == "Grand Total")
            {
                // Get the <tr> row
                HtmlTableRow tr = (HtmlTableRow)e.Item.FindControl("trRow");
                if (tr != null)
                {
                    tr.BgColor = "LightGray";           // Highlight background
                    tr.Style["font-weight"] = "bold";   // Make all cells bold
                }
            }
        }
    }


    //private void BindHospitalPerformance()
    //{
    //    try
    //    {
    //        DataTable dt = GetCachedData("HospitalYearlyComparison", () => new ReportDAL().get_HospitalYearlyComparison());
    //        rptHighEndHospital.DataSource = dt;
    //        rptHighEndHospital.DataBind();
    //    }
    //    catch (Exception ex)
    //    {
    //        LogError("BindHospitalPerformance", ex);
    //    }
    //}

    //private void BindSpecialtyPerformance()
    //{
    //    try
    //    {
    //        DataTable dt = GetCachedData("SpecialityYearlyComparison", () => new ReportDAL().get_SpecialityYearlyComparison());
    //        rptSpecialtyPerformance.DataSource = dt;
    //        rptSpecialtyPerformance.DataBind();
    //    }
    //    catch (Exception ex)
    //    {
    //        LogError("BindSpecialtyPerformance", ex);
    //    }
    //}

    //private void BindCMCHISPackages()
    //{
    //    try
    //    {
    //        DataTable dt = GetCachedData("CMCHISPackages", () => new ReportDAL().GetCMCHISPackages());
    //        rptcmchispkg.DataSource = dt;
    //        rptcmchispkg.DataBind();
    //    }
    //    catch (Exception ex)
    //    {
    //        LogError("BindCMCHISPackages", ex);
    //    }
    //}

    //private void BindPMJAYPackages()
    //{
    //    try
    //    {
    //        DataTable dt = GetCachedData("PMJAYPackages", () => new ReportDAL().GetPMJAYPackages());
    //        rptPMJAYPackages.DataSource = dt;
    //        rptPMJAYPackages.DataBind();
    //    }
    //    catch (Exception ex)
    //    {
    //        LogError("BindPMJAYPackages", ex);
    //    }
    //}
    #endregion

    #region Helper Methods

    private void SetYearLabels(string prefix, Label lblPrev, Label lblCurr)
    {
        string prev = "", curr = "";

        switch (prefix)
        {
            case "14":
                curr = "14"; prev = "13"; break;
            case "13":
                curr = "13"; prev = "12"; break;
            case "12":
                curr = "12"; prev = "K"; break;
            case "K":
                curr = "K"; prev = "X"; break;
            default:
                curr = DateTime.Now.Year.ToString();
                prev = (DateTime.Now.Year - 1).ToString();
                break;
        }

        lblPrev.Text = prev;
        lblCurr.Text = curr;
    }

    private void ShowReport(string reportType)
    {
        try
        {
            // Hide all reports first
            repter1.Style["display"] = repter2.Style["display"] = repter3.Style["display"] =
            repter4.Style["display"] = repter5.Style["display"] = "none";
            

            string refNoPrefix = ddlRefNoPrefix.SelectedValue;
            switch (reportType)
            {

                case "HEPP":
                    BindRepeater(rptHighEnd, "HighEndPerformance",
        () => new ReportDAL().get_PackageYearlyComparison("", null, null), "PackageName");
                    repter1.Style["display"] = "block";
                    divRefNo.Style["display"] = "block";
                    divHospital.Style["display"] = "none";
                    divSpeciality.Style["display"] = "none";
                    divFromDate.Style["display"] = "block";
                    divToDate.Style["display"] = "block";
                    btnSearch.Style["display"] = "block";

                    // lblFrom.Text = "Previous Year";
                    // lblTo.Text = "Current Year";
                    //                    h2Header.InnerText = string.Format( "{0} : as on {1}", ddlreports.SelectedItem.Text,
                    //    DateTime.Now.AddDays(-1).AddDays(-1).ToString("dd-MM-yyyy")
                    //);SetYearLabels(refNoPrefix, lblPrevYear, lblCurrYear);
                    SetYearLabels(refNoPrefix, lblPrevYear, lblCurrYear);
                    break;

                case "HEPH":
                    BindRepeater(rptHighEndHospital, "HospitalYearlyComparison",
        () => new ReportDAL().get_HospitalYearlyComparison("", null, null), "HospitalName");
                    repter2.Style["display"] = "block";
                    divRefNo.Style["display"] = "block";
                    divHospital.Style["display"] = "none";
                    divSpeciality.Style["display"] = "none";
                    divFromDate.Style["display"] = "block";
                    divToDate.Style["display"] = "block";
                    btnSearch.Style["display"] = "block";

                   // lblFrom.Text = "Previous Year";
                   // lblTo.Text = "Current Year";

                    DataTable hospitalList = GetCachedData("HospitalYearlyComparison",
          () => new ReportDAL().get_HospitalYearlyComparison("", null, null));

                    if (hospitalList != null)
                    {
                        DataView dv = new DataView(hospitalList);
                        dv.RowFilter = "HospitalName <> 'Grand Total'";

                        ddlHospital.DataSource = dv;
                        ddlHospital.DataTextField = "HospitalName";
                        ddlHospital.DataValueField = "hospcode";
                        ddlHospital.DataBind();

                        // Add default option
                        ddlHospital.Items.Insert(0, new ListItem("-- Select Hospital --", ""));
                    }

                    SetYearLabels(refNoPrefix, lblPrevYearh, lblCurrYearh);
                    // h2Header.InnerText = string.Format("High end performance (Hospital wise) Preauth Approved : as on {0}", DateTime.Now.AddDays(-1).ToString("dd-MM-yyyy"));
                    break;

                case "SPP":
                    BindRepeater(rptSpecialtyPerformance, "SpecialityYearlyComparison",
                        () => new ReportDAL().get_SpecialityYearlyComparison("", null, null), "PackageCategory");

                    repter3.Style["display"] = "block";
                    divRefNo.Style["display"] = "block";
                    divHospital.Style["display"] = "none";
                    divSpeciality.Style["display"] = "none";
                    divFromDate.Style["display"] = "block";
                    divToDate.Style["display"] = "block";
                    btnSearch.Style["display"] = "block";

                   // lblFrom.Text = "Previous Year";
                   // lblTo.Text = "Current Year";

                    DataTable specialityList = GetCachedData("SpecialityYearlyComparison",
                        () => new ReportDAL().get_SpecialityYearlyComparison("", null, null));

                    if (specialityList != null)
                    {
                        DataView dv = new DataView(specialityList);
                        dv.RowFilter = "PackageCategory <> 'Grand Total'";

                        ddlspeciality.DataSource = dv.ToTable(true, "PackageCategory"); // distinct categories
                        ddlspeciality.DataTextField = "PackageCategory";
                        ddlspeciality.DataValueField = "PackageCategory";
                        ddlspeciality.DataBind();

                        // Add default option
                        ddlspeciality.Items.Insert(0, new ListItem("-- Select Specialty --", ""));
                    }

                    DateTime today = DateTime.Today;

                    int currentYear = today.Year;
                    int previousYear = currentYear - 1;

                    //h2Header.InnerText = string.Format(
                    //    "Specialty wise performance - {0} vs {1} (Preauth approved)",
                    //    previousYear,
                    //    currentYear
                    //);

                    SetYearLabels(refNoPrefix, lblPrevYears, lblCurrYears);
                    break;


                case "CMCHISP":
                    BindRepeater(rptcmchispkg, "CMCHISPackages",
       () => new ReportDAL().GetCMCHISPackages("", null, null), "PackageName");
                    repter4.Style["display"] = "block";


                    divRefNo.Style["display"] = "block";
                    divHospital.Style["display"] = "none";
                    divSpeciality.Style["display"] = "none";
                    divFromDate.Style["display"] = "block";
                    divToDate.Style["display"] = "block";
                    btnSearch.Style["display"] = "block";
                  //  lblFrom.Text = "From";
                   // lblTo.Text = "To";

                   // h2Header.InnerText = string.Format("Complete list of CMCHIS packages : as on {0}", DateTime.Now.AddDays(-1).ToString("dd-MM-yyyy"));
                    break;

                case "PMJAYP":
                    BindRepeater(rptPMJAYPackages, "PMJAYPackages",
        () => new ReportDAL().GetPMJAYPackages("", null, null), "PackageName");
                    repter5.Style["display"] = "block";

                    divRefNo.Style["display"] = "block";
                    divHospital.Style["display"] = "none";
                    divSpeciality.Style["display"] = "none";
                    divFromDate.Style["display"] = "block";
                    divToDate.Style["display"] = "block";
                    btnSearch.Style["display"] = "block";
                   // lblFrom.Text = "From";
                   // lblTo.Text = "To";

                   // h2Header.InnerText = string.Format("Complete list of PMJAY packages : as on {0}", DateTime.Now.AddDays(-1).ToString("dd-MM-yyyy"));
                    break;

                default:
                    BindRepeater(rptHighEnd, "HighEndPerformance",
         () => new ReportDAL().get_PackageYearlyComparison("", null, null), "PackageName");
                    repter1.Style["display"] = "block";
                  //  h2Header.InnerText = string.Format("High end performance (Package wise) Preauth Approved : as on {0}", DateTime.Now.AddDays(-1).ToString("dd-MM-yyyy"));
                    break;
            }
        }
        catch (Exception ex)
        {
            LogError("ShowReport", ex);
        }
    }
    #endregion

    #region DropDown & Export
    protected void ddlreports_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            Session.Remove("HospitalFilteredData");
            Session.Remove("SpecialityFilteredData");
            Session.Remove("CMCHISFilteredData");
            Session.Remove("PMJAYFilteredData");

            ddlRefNoPrefix.ClearSelection();
            if (ddlRefNoPrefix.Items.Count > 0)
            {
                ddlRefNoPrefix.SelectedIndex = 0;
            }

            txtFromDate.Text = txtToDate.Text = "";
            ShowReport(ddlreports.SelectedValue);

            string fromDate = txtFromDate.Text;
            string toDate = txtToDate.Text;

            if (!string.IsNullOrWhiteSpace(fromDate) && !string.IsNullOrWhiteSpace(toDate))
            {
                // ✅ Use custom logic (date range provided by user)
                DateTime from = DateTime.ParseExact(fromDate, "dd-MM-yyyy", null);
                DateTime to = DateTime.ParseExact(toDate, "dd-MM-yyyy", null);

                DateTime prevFrom = from.AddDays(-365);
                DateTime prevTo = to.AddDays(-365);

                string reportName = ddlreports.SelectedItem != null ? ddlreports.SelectedItem.Text : "";
                string policyYear = ddlRefNoPrefix.SelectedItem != null ? ddlRefNoPrefix.SelectedItem.Text : "";

                h2Header.InnerText = string.Format(
                    "{0}: Policy Year {1} - From : {2} To : {3}",
                    reportName,
                    policyYear,
                    from.ToString("dd-MM-yyyy"),
                    to.ToString("dd-MM-yyyy")
                );

                // ✅ Update all labels consistently
                string prevRange = prevFrom.ToString("dd-MM-yyyy") + " to " + prevTo.ToString("dd-MM-yyyy");
                string currRange = from.ToString("dd-MM-yyyy") + " to " + to.ToString("dd-MM-yyyy");

                lblPrevYear.Text = prevRange;
                lblPrevYears.Text = prevRange;
                lblPrevYearh.Text = prevRange;

                lblCurrYear.Text = currRange;
                lblCurrYears.Text = currRange;
                lblCurrYearh.Text = currRange;
            }
            else
            {
                // ✅ No dates entered → fallback to DB-driven logic
                UpdateHeaderWithValidDates();

                // Extend DB-driven method output to update ALL labels too
               // SyncExtraYearLabels();
            }

            updMain.Update();
        }
        catch (Exception ex)
        {
            LogError("ddlreports_SelectedIndexChanged", ex);
        }
    }

    /// <summary>
    /// Keeps lblPrevYears/lblPrevYearh/lblCurrYears/lblCurrYearh
    /// in sync with lblPrevYear and lblCurrYear
    /// </summary>





    protected void btnexport_Click(object sender, EventArgs e)
    {
        try
        {
            DataTable dt = null;
            string fileName = "";
            string sheetName = "";
            string reportTitle = "";
            string firstColumnHeader = "";
            Dictionary<string, string> columnMap = new Dictionary<string, string>();

            Label lblPrevYearDynamic = null;
            Label lblCurrYearDynamic = null;

            // Get last applied filter from ViewState
            bool isFiltered = false;
            if (ViewState["IsFiltered"] != null)
                isFiltered = (bool)ViewState["IsFiltered"];

            string appliedFromDate = "";
            string appliedToDate = "";
            string appliedPolicyYear = "14";

            if (isFiltered)
            {
                if (ViewState["AppliedFromDate"] != null)
                    appliedFromDate = ViewState["AppliedFromDate"].ToString();
                if (ViewState["AppliedToDate"] != null)
                    appliedToDate = ViewState["AppliedToDate"].ToString();
                if (ViewState["AppliedPolicyYear"] != null)
                    appliedPolicyYear = ViewState["AppliedPolicyYear"].ToString();
            }

            string selectedReport = ddlreports.SelectedValue;

            switch (selectedReport)
            {
                case "HEPP":
                    dt = Session["PackageYearly"] as DataTable;
                    if (dt == null)
                        dt = GetCachedData("HighEndPerformance",
                            new Func<DataTable>(delegate { return new ReportDAL().get_PackageYearlyComparison(null, null, null); }));

                    fileName = "HighEndPerformance.xlsx";
                    sheetName = "HighEndPerformance";
                    reportTitle = GetReportTitle("High-End Performance (Package Wise)", "HEPP", selectedReport, appliedPolicyYear, appliedFromDate, appliedToDate);
                    firstColumnHeader = "Package wise";

                    columnMap["PackageName"] = "Package/Procedure Name";
                    columnMap["Count_LastYear"] = "Count_LastYear";
                    columnMap["TotalAmt_LastYear"] = "TotalAmt_LastYear";
                    columnMap["Count_CurrentYear"] = "Count_CurrentYear";
                    columnMap["TotalAmt_CurrentYear"] = "TotalAmt_CurrentYear";
                    columnMap["Count_PercentChange"] = "Count_PercentChange";
                    columnMap["Amount_PercentChange"] = "Amount_PercentChange";

                    lblPrevYearDynamic = lblPrevYear;
                    lblCurrYearDynamic = lblCurrYear;
                    break;

                case "HEPH":
                    dt = Session["HospitalFilteredData"] as DataTable;
                    if (dt == null)
                        dt = GetCachedData("HospitalYearlyComparison",
                            new Func<DataTable>(delegate { return new ReportDAL().get_HospitalYearlyComparison(null, null, null); }));

                    if (dt.Columns.Contains("HOSPCODE"))
                        dt.Columns.Remove("HOSPCODE");

                    fileName = "HospitalWisePerformance.xlsx";
                    sheetName = "HospitalWise";
                    reportTitle = GetReportTitle("High-End Performance (Hospital Wise)", "HEPH", selectedReport, appliedPolicyYear, appliedFromDate, appliedToDate);
                    firstColumnHeader = "Hospital Wise";

                    columnMap["PackageName"] = "HospitalName";
                    columnMap["Count_LastYear"] = "Count_LastYear";
                    columnMap["TotalAmt_LastYear"] = "TotalAmt_LastYear";
                    columnMap["Count_CurrentYear"] = "Count_CurrentYear";
                    columnMap["TotalAmt_CurrentYear"] = "TotalAmt_CurrentYear";
                    columnMap["Count_PercentChange"] = "Count_PercentChange";

                    lblPrevYearDynamic = lblPrevYearh;
                    lblCurrYearDynamic = lblCurrYearh;
                    break;

                case "SPP":
                    dt = Session["SpecialityFilteredData"] as DataTable;
                    if (dt == null)
                        dt = GetCachedData("SpecialityYearlyComparison",
                            new Func<DataTable>(delegate { return new ReportDAL().get_SpecialityYearlyComparison(null, null, null); }));

                    fileName = "SpecialtyWisePerformance.xlsx";
                    sheetName = "SpecialtyWise";
                    reportTitle = GetReportTitle("Specialty Wise Performance", "SPP", selectedReport, appliedPolicyYear, appliedFromDate, appliedToDate);
                    firstColumnHeader = "Speciality Wise";

                    columnMap["PackageName"] = "PackageCategory";
                    columnMap["Count_LastYear"] = "Count_LastYear";
                    columnMap["TotalAmt_LastYear"] = "TotalAmt_LastYear";
                    columnMap["Count_CurrentYear"] = "Count_CurrentYear";
                    columnMap["TotalAmt_CurrentYear"] = "TotalAmt_CurrentYear";
                    columnMap["Count_PercentChange"] = "Count_PercentChange";
                    columnMap["Amount_PercentChange"] = "Amount_PercentChange";

                    lblPrevYearDynamic = lblPrevYears;
                    lblCurrYearDynamic = lblCurrYears;
                    break;

                case "CMCHISP":
                    dt = Session["CMCHISFilteredData"] as DataTable;
                    if (dt == null)
                        dt = GetCachedData("CMCHISPackages",
                            new Func<DataTable>(delegate { return new ReportDAL().GetCMCHISPackages(null, null, null); }));

                    fileName = "CMCHISPackages.xlsx";
                    sheetName = "CMCHIS";
                    reportTitle = GetReportTitle("Complete list of CMCHIS packages", "CMCHISP", selectedReport, appliedPolicyYear, appliedFromDate, appliedToDate);
                    firstColumnHeader = "Package wise";

                    columnMap["PackageName"] = "PackageName";
                    columnMap["PackageCode"] = "PackageCode";
                    columnMap["Count_LastYear"] = "PreauthNo";
                    columnMap["TotalAmt_LastYear"] = "PreauthAmnt";
                    columnMap["Count_CurrentYear"] = "ClaimNo";
                    columnMap["TotalAmt_CurrentYear"] = "ClaimPaidAmnt";

                    //lblPrevYearDynamic = lblPrevYearhCMCHIS;
                   // lblCurrYearDynamic = lblCurrYearhCMCHIS;
                    break;

                case "PMJAYP":
                    dt = Session["PMJAYFilteredData"] as DataTable;
                    if (dt == null)
                        dt = GetCachedData("PMJAYPackages",
                            new Func<DataTable>(delegate { return new ReportDAL().GetPMJAYPackages(null, null, null); }));

                    fileName = "PMJAYPackages.xlsx";
                    sheetName = "PMJAY";
                    reportTitle = GetReportTitle("Complete list of PMJAY packages", "PMJAYP", selectedReport, appliedPolicyYear, appliedFromDate, appliedToDate);
                    firstColumnHeader = "Package wise";

                    columnMap["PackageName"] = "PackageName";
                    columnMap["PackageCode"] = "PackageCode";
                    columnMap["Count_LastYear"] = "PreauthNo";
                    columnMap["TotalAmt_LastYear"] = "PreauthAmnt";
                    columnMap["Count_CurrentYear"] = "ClaimNo";
                    columnMap["TotalAmt_CurrentYear"] = "ClaimPaidAmnt";

                   // lblPrevYearDynamic = lblPrevYearhPMJAY;
                   // lblCurrYearDynamic = lblCurrYearhPMJAY;
                    break;

                default:
                    return;
            }

            if (dt == null || dt.Rows.Count == 0) return;

            // Pass the dynamic labels
            ExportToExcel(dt, fileName, sheetName, reportTitle, selectedReport, lblPrevYearDynamic, lblCurrYearDynamic);
        }
        catch (Exception ex)
        {
            // Log exception here
        }
    }


    // Helper method reused from btnExportAll_Click



    private void ExportToExcel(DataTable dt, string fileName, string sheetName, string reportTitle, string reportType,
                     Label lblPrevYearh, Label lblCurrYearh)
    {
        using (ExcelPackage pck = new ExcelPackage())
        {
            // ✅ Remove unwanted column first
            if (dt.Columns.Contains("SortOrder"))
            {
                dt.Columns.Remove("SortOrder");
            }

            // ✅ Work with a clean copy so no hidden columns sneak in
            string[] allowedColumns = dt.Columns.Cast<DataColumn>()
                                     .Select(c => c.ColumnName)
                                     .ToArray();
            DataTable exportDt = dt.DefaultView.ToTable(false, allowedColumns);

            var ws = pck.Workbook.Worksheets.Add(sheetName);
            int colCount = exportDt.Columns.Count;

            // ===== Report Title =====
            ws.Cells[1, 1].Value = h2Header.InnerText;
            ws.Cells[1, 1, 1, colCount].Merge = true;
            ws.Cells[1, 1].Style.Font.Size = 14;
            ws.Cells[1, 1].Style.Font.Bold = true;
            ws.Cells[1, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

            if (reportType == "HEPP" || reportType == "HEPH" || reportType == "SPP")
            {
                int headerRow = 3;
                string firstColHeader = reportType == "HEPP" ? "Package wise" :
                                         reportType == "HEPH" ? "Hospital wise" : "Speciality";

                // First column header
                ws.Cells[headerRow, 1].Value = firstColHeader;
                ws.Cells[headerRow, 1, headerRow + 2, 1].Merge = true;
                ws.Cells[headerRow, 1, headerRow + 2, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[headerRow, 1, headerRow + 2, 1].Style.VerticalAlignment = ExcelVerticalAlignment.Center;

                // Top row group headers
                ws.Cells[headerRow, 2].Value = "Previous Year";
                ws.Cells[headerRow, 2, headerRow, 3].Merge = true;

                ws.Cells[headerRow, 4].Value = "Current Year";
                ws.Cells[headerRow, 4, headerRow, 5].Merge = true;

                ws.Cells[headerRow, 6].Value = "% Change";
                ws.Cells[headerRow, 6, headerRow, 7].Merge = true;

                // YEAR ROW
                ws.Cells[headerRow + 1, 2].Value = "(" + lblPrevYearh.Text + ")";
                ws.Cells[headerRow + 1, 2, headerRow + 1, 3].Merge = true;

                ws.Cells[headerRow + 1, 4].Value = "(" + lblCurrYearh.Text + ")";
                ws.Cells[headerRow + 1, 4, headerRow + 1, 5].Merge = true;

                ws.Cells[headerRow + 1, 6, headerRow + 1, 7].Merge = true;

                var yearRanges = new[]
                {
                ws.Cells[headerRow + 1, 2, headerRow + 1, 3],
                ws.Cells[headerRow + 1, 4, headerRow + 1, 5],
                ws.Cells[headerRow + 1, 6, headerRow + 1, 7]
            };

                foreach (var rng in yearRanges)
                {
                    rng.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                    rng.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                    rng.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                    rng.Style.Border.Top.Style = ExcelBorderStyle.None; // remove top border
                    rng.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    rng.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                }

                // Column headers row
                ws.Cells[headerRow + 2, 2].Value = "No";
                ws.Cells[headerRow + 2, 3].Value = "Amount";
                ws.Cells[headerRow + 2, 4].Value = "No";
                ws.Cells[headerRow + 2, 5].Value = "Amount";
                ws.Cells[headerRow + 2, 6].Value = "No";
                ws.Cells[headerRow + 2, 7].Value = "Amount";

                using (var range = ws.Cells[headerRow, 1, headerRow + 2, 7])
                {
                    range.Style.Font.Bold = true;
                    range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    range.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                }

                // ✅ Load only cleaned DataTable (no extra col)
                ws.Cells[headerRow + 3, 1].LoadFromDataTable(exportDt, false);

                // ===== Highlight last row (Grand Total from DB) =====
                int lastDataRow = headerRow + 2 + exportDt.Rows.Count;
                using (var range = ws.Cells[lastDataRow, 1, lastDataRow, 7])
                {
                    range.Style.Font.Bold = true;
                    range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightYellow);
                }

                // ===== Apply borders to all data cells =====
                using (var range = ws.Cells[2, 1, ws.Dimension.End.Row, ws.Dimension.End.Column])
                {
                    range.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                    range.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                    range.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                    range.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                }

                // 🚫 Remove unwanted line between header and year row
                ws.Cells[headerRow, 2, headerRow, 7].Style.Border.Bottom.Style = ExcelBorderStyle.None;
                ws.Cells[headerRow + 1, 2, headerRow + 1, 7].Style.Border.Top.Style = ExcelBorderStyle.None;

                // Adjust column widths
                ws.Column(1).Width = 60;
                ws.Column(2).Width = 12;
                ws.Column(3).Width = 18;
                ws.Column(4).Width = 12;
                ws.Column(5).Width = 18;
                ws.Column(6).Width = 12;
                ws.Column(7).Width = 18;
            }
            else if (reportType == "PMJAYP" || reportType == "CMCHISP")
            {
                // First row of headers
                ws.Cells[2, 4].Value = "Preauth approved";
                ws.Cells[2, 6].Value = "Claims paid (ACH)";
                ws.Cells[2, 4, 2, 5].Merge = true;
                ws.Cells[2, 6, 2, 7].Merge = true;
                ws.Cells[2, 4, 2, 7].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[2, 4, 2, 7].Style.Font.Bold = true;

                // Second row of headers
                ws.Cells[3, 1].Value = "S.No.";
                ws.Cells[3, 2].Value = "Package Name";
                ws.Cells[3, 3].Value = "Package code";
                ws.Cells[3, 4].Value = "No.";
                ws.Cells[3, 5].Value = "Amount";
                ws.Cells[3, 6].Value = "No.";
                ws.Cells[3, 7].Value = "Amount";

                using (var range = ws.Cells[3, 1, 3, 7])
                {
                    range.Style.Font.Bold = true;
                    range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                    range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    range.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                }

                // Load data from DataTable (start from row 4)
                int rowIndex = 4;
                int serialNo = 1;
                foreach (DataRow row in dt.Rows)
                {
                    ws.Cells[rowIndex, 1].Value = serialNo++; // S.No.
                    ws.Cells[rowIndex, 2].Value = row["PackageName"];
                    ws.Cells[rowIndex, 3].Value = row["PackageCode"];

                    ws.Cells[rowIndex, 4].Value = row["PreauthNo"];
                    ws.Cells[rowIndex, 5].Value = row["PreauthAmnt"];
                    ws.Cells[rowIndex, 6].Value = row["ClaimNo"];
                    ws.Cells[rowIndex, 7].Value = row["ClaimPaidAmnt"];

                    // ===== Apply comma formatting for numeric columns =====
                    ws.Cells[rowIndex, 4].Style.Numberformat.Format = "#,##0";
                    ws.Cells[rowIndex, 5].Style.Numberformat.Format = "#,##0";
                    ws.Cells[rowIndex, 6].Style.Numberformat.Format = "#,##0";
                    ws.Cells[rowIndex, 7].Style.Numberformat.Format = "#,##0";

                    rowIndex++;
                }
               
                // ✅ Apply borders for headers + data
                using (var range = ws.Cells[2, 1, rowIndex - 1, 7])
                {
                    range.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                    range.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                    range.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                    range.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                }
                int lastDataRow = rowIndex - 1; // last row of actual data

                // ===== Highlight last row (Grand Total from DB) =====
                using (var range = ws.Cells[lastDataRow, 1, lastDataRow, 7])
                {
                    range.Style.Font.Bold = true;
                    range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightYellow);
                }

                // Adjust column widths
                ws.Column(1).Width = 8;   // S.No.
                ws.Column(2).Width = 60;  // Package Name
                ws.Column(3).Width = 20;  // Package Code
                ws.Column(4).Width = 12;  // No.
                ws.Column(5).Width = 18;  // Amount
                ws.Column(6).Width = 12;  // No.
                ws.Column(7).Width = 18;  // Amount
            }

            // ===== Save to Response =====
            Response.Clear();
            Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            Response.AddHeader("content-disposition", "attachment; filename=" + fileName);
            Response.BinaryWrite(pck.GetAsByteArray());
            Response.Flush();
            Response.SuppressContent = true;
            HttpContext.Current.ApplicationInstance.CompleteRequest();
        }
    }


    protected void btnExportAll_Click(object sender, EventArgs e)
    {
        string selectedReport = ddlreports.SelectedValue;

        DataTable dt_date = ViewState["ReportYearData"] as DataTable;

        Func<string, string> getDateRange = policy =>
        {
            if (dt_date != null)
            {
                DataRow[] rows = dt_date.Select("REFNOPREFIX = '" + policy + "'");
                if (rows.Length > 0)
                {
                    DateTime from = Convert.ToDateTime(rows[0]["FROMDATE"]);
                    DateTime to = Convert.ToDateTime(rows[0]["TODATE"]);
                    if (to > DateTime.Now.AddDays(-1)) to = DateTime.Now.AddDays(-1);
                    return from.ToString("dd-MM-yyyy") + " to " + to.ToString("dd-MM-yyyy");
                }
            }
            return "-";
        };

        // Current / previous year ranges
        string currPolicy = ddlRefNoPrefix.SelectedValue;
        string prevPolicy = GetPrevPolicyYear(currPolicy);

        // Current report user selected?
       // bool previous = true;
        string currRange = GetEffectiveDateRange(currPolicy, ddlreports.SelectedValue);
        string prevRange = !string.IsNullOrEmpty(prevPolicy) ? GetEffectiveDateRange(prevPolicy, ddlreports.SelectedValue,true) : "-";

        // For other reports (not selected), always take "14" series
        string defaultRange = GetEffectiveDateRange("14", "");

        // Load DataTables (cached or fetch)
        DataTable dt1 = Session["PackageYearly"] as DataTable ?? GetCachedData("HighEndPerformance", () => new ReportDAL().get_PackageYearlyComparison(null, null, null));
        DataTable dt2 = Session["HospitalFilteredData"] as DataTable ?? GetCachedData("HospitalYearlyComparison", () => new ReportDAL().get_HospitalYearlyComparison(null, null, null));
        DataTable dt2Copy = dt2.Copy(); if (dt2Copy.Columns.Contains("HOSPCODE")) dt2Copy.Columns.Remove("HOSPCODE");
        DataTable dt3 = Session["SpecialityFilteredData"] as DataTable ?? GetCachedData("SpecialityYearlyComparison", () => new ReportDAL().get_SpecialityYearlyComparison(null, null, null));
        DataTable dt4 = Session["CMCHISFilteredData"] as DataTable ?? GetCachedData("CMCHISPackages", () => new ReportDAL().GetCMCHISPackages(null, null, null));
        DataTable dt5 = Session["PMJAYFilteredData"] as DataTable ?? GetCachedData("PMJAYPackages", () => new ReportDAL().GetPMJAYPackages(null, null, null));
        

        foreach (DataTable dt in new DataTable[] { dt1, dt2Copy, dt3, dt4, dt5 })
            if (dt.Columns.Contains("SortOrder")) dt.Columns.Remove("SortOrder");

        using (ExcelPackage pck = new ExcelPackage())
        {
            AddSheetWithExcelDesign(pck, dt1, "High end Package Wise",
                GetReportTitle("High-End Performance (Package Wise)", "HEPP", selectedReport, currPolicy, txtFromDate.Text.Trim(), txtToDate.Text.Trim()),
                "HEPP", prevRange, currRange);

            AddSheetWithExcelDesign(pck, dt2Copy, "High end Hospital Wise",
                GetReportTitle("High-End Performance (Hospital Wise)", "HEPH", selectedReport, currPolicy, txtFromDate.Text.Trim(), txtToDate.Text.Trim()),
                "HEPH", prevRange, currRange);

            AddSheetWithExcelDesign(pck, dt3, "Speciality Wise",
                GetReportTitle("Specialty Wise Performance", "SPP", selectedReport, currPolicy, txtFromDate.Text.Trim(), txtToDate.Text.Trim()),
                "SPP", prevRange, currRange);

            AddSheetWithPMJAYDesign(pck, dt4, "CMCHIS Packages",
     GetReportTitle("Complete list of CMCHIS packages", "CMCHISP", ddlreports.SelectedValue, currPolicy, txtFromDate.Text.Trim(), txtToDate.Text.Trim()),
     prevRange, currRange);

            AddSheetWithPMJAYDesign(pck, dt5, "PMJAY Packages",
                GetReportTitle("Complete list of PMJAY packages", "PMJAYP", ddlreports.SelectedValue, currPolicy, txtFromDate.Text.Trim(), txtToDate.Text.Trim()),
                prevRange, currRange);


            string fileName = "Package utilization report.xlsx";
            Response.Clear();
            Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            Response.AddHeader("content-disposition", "attachment; filename=" + fileName);
            Response.BinaryWrite(pck.GetAsByteArray());
            Response.Flush();
            Response.SuppressContent = true;
            HttpContext.Current.ApplicationInstance.CompleteRequest();
        }
    }



    private string GetPrevPolicyYear(string currPolicy)
    {
        switch (currPolicy)
        {
            case "14": return "13";
            case "13": return "12";
            case "12": return "K";
            default: return null;
        }
    }


    //protected void btnExportAll_Click(object sender, EventArgs e)
    //{
    //    // Get selected report
    //    string selectedReport = ddlreports.SelectedValue;

    //    // Get last applied filter from ViewState
    //    bool isFiltered = false;
    //    if (ViewState["IsFiltered"] != null)
    //        isFiltered = (bool)ViewState["IsFiltered"];

    //    string appliedFromDate = "";
    //    string appliedToDate = "";
    //    string appliedPolicyYear = "14";

    //    if (isFiltered)
    //    {
    //        if (ViewState["AppliedFromDate"] != null)
    //            appliedFromDate = ViewState["AppliedFromDate"].ToString();
    //        if (ViewState["AppliedToDate"] != null)
    //            appliedToDate = ViewState["AppliedToDate"].ToString();
    //        if (ViewState["AppliedPolicyYear"] != null)
    //            appliedPolicyYear = ViewState["AppliedPolicyYear"].ToString();
    //    }

    //    // Load DataTables
    //    DataTable dt1 = null;
    //    if (Session["PackageYearly"] != null)
    //        dt1 = (DataTable)Session["PackageYearly"];
    //    else
    //        dt1 = GetCachedData("HighEndPerformance", new Func<DataTable>(delegate { return new ReportDAL().get_PackageYearlyComparison(null, null, null); }));

    //    DataTable dt2 = null;
    //    if (Session["HospitalFilteredData"] != null)
    //        dt2 = (DataTable)Session["HospitalFilteredData"];
    //    else
    //        dt2 = GetCachedData("HospitalYearlyComparison", new Func<DataTable>(delegate { return new ReportDAL().get_HospitalYearlyComparison(null, null, null); }));

    //    DataTable dt2Copy = dt2.Copy();
    //    if (dt2Copy.Columns.Contains("HOSPCODE"))
    //        dt2Copy.Columns.Remove("HOSPCODE");

    //    DataTable dt3 = null;
    //    if (Session["SpecialityFilteredData"] != null)
    //        dt3 = (DataTable)Session["SpecialityFilteredData"];
    //    else
    //        dt3 = GetCachedData("SpecialityYearlyComparison", new Func<DataTable>(delegate { return new ReportDAL().get_SpecialityYearlyComparison(null, null, null); }));

    //    DataTable dt4 = null;
    //    if (Session["CMCHISFilteredData"] != null)
    //        dt4 = (DataTable)Session["CMCHISFilteredData"];
    //    else
    //        dt4 = GetCachedData("CMCHISPackages", new Func<DataTable>(delegate { return new ReportDAL().GetCMCHISPackages(null, null, null); }));

    //    DataTable dt5 = null;
    //    if (Session["PMJAYFilteredData"] != null)
    //        dt5 = (DataTable)Session["PMJAYFilteredData"];
    //    else
    //        dt5 = GetCachedData("PMJAYPackages", new Func<DataTable>(delegate { return new ReportDAL().GetPMJAYPackages(null, null, null); }));

    //    // Remove extra columns
    //    DataTable[] tables = new DataTable[] { dt1, dt2Copy, dt3, dt4, dt5 };
    //    foreach (DataTable dt in tables)
    //    {
    //        if (dt.Columns.Contains("SortOrder"))
    //            dt.Columns.Remove("SortOrder");
    //    }

    //    // ===== Create Excel package =====
    //    using (ExcelPackage pck = new ExcelPackage())
    //    {
    //        // Sheet 1 : Package Wise
    //        AddSheetWithDesign(pck, dt1, "High end Package Wise",
    //            GetReportTitle("High-End Performance (Package Wise)", "HEPP", selectedReport, appliedPolicyYear, appliedFromDate, appliedToDate));

    //        // Sheet 2 : Hospital Wise
    //        AddSheetWithDesign(pck, dt2Copy, "High end Hospital Wise",
    //            GetReportTitle("High-End Performance (Hospital Wise)", "HEPH", selectedReport, appliedPolicyYear, appliedFromDate, appliedToDate));

    //        // Sheet 3 : Speciality Wise
    //        AddSheetWithDesign(pck, dt3, "Speciality Wise",
    //            GetReportTitle("Specialty Wise Performance", "SPP", selectedReport, appliedPolicyYear, appliedFromDate, appliedToDate));

    //        // Sheet 4 : CMCHIS Packages
    //        AddSheetWithPMJAYDesign(pck, dt4, "CMCHIS Packages",
    //            GetReportTitle("Complete list of CMCHIS packages", "CMCHISP", selectedReport, appliedPolicyYear, appliedFromDate, appliedToDate));

    //        // Sheet 5 : PMJAY Packages
    //        AddSheetWithPMJAYDesign(pck, dt5, "PMJAY Packages",
    //            GetReportTitle("Complete list of PMJAY packages", "PMJAYP", selectedReport, appliedPolicyYear, appliedFromDate, appliedToDate));

    //        // ===== Download file =====
    //        string fileName = "Package utilization report.xlsx";
    //        Response.Clear();
    //        Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
    //        Response.AddHeader("content-disposition", "attachment; filename=" + fileName);
    //        Response.BinaryWrite(pck.GetAsByteArray());
    //        Response.End();
    //    }
    //}

    // Helper method for report title
    private string GetReportTitle(string baseTitle, string reportValue, string selectedReport, string appliedPolicyYear, string fromDate, string toDate)
    {
        string policyYearToUse = string.Empty;
        string dateRange = "-";

        DataTable dt_date = ViewState["ReportYearData"] as DataTable;

        if (reportValue == selectedReport)
        {
            // Use provided dates if available
            if (!string.IsNullOrEmpty(fromDate) && !string.IsNullOrEmpty(toDate))
            {
                dateRange = fromDate + " to " + toDate;
                policyYearToUse = appliedPolicyYear;
            }
            else
            {
                // Fetch date range from dt based on ddlRefNoPrefix.SelectedValue
                policyYearToUse = ddlRefNoPrefix.SelectedValue;
                if (dt_date != null)
                {
                    DataRow[] rows = dt_date.Select("REFNOPREFIX = '" + policyYearToUse + "'");
                    if (rows.Length > 0)
                    {
                        DateTime from = Convert.ToDateTime(rows[0]["FROMDATE"]);
                        DateTime to = Convert.ToDateTime(rows[0]["TODATE"]);

                        DateTime maxToDate = DateTime.Now.AddDays(-1);
                        if (to > maxToDate) to = maxToDate;

                        dateRange = from.ToString("dd-MM-yyyy") + " to " + to.ToString("dd-MM-yyyy");
                    }
                }
            }
        }
        else
        {
            // Fetch 14 series date range
            policyYearToUse = "14";
            if (dt_date != null)
            {
                DataRow[] rows = dt_date.Select("REFNOPREFIX = '14'");
                if (rows.Length > 0)
                {
                    DateTime from = Convert.ToDateTime(rows[0]["FROMDATE"]);
                    DateTime to = Convert.ToDateTime(rows[0]["TODATE"]);

                    DateTime maxToDate = DateTime.Now.AddDays(-1);
                    if (to > maxToDate) to = maxToDate;

                    dateRange = from.ToString("dd-MM-yyyy") + " to " + to.ToString("dd-MM-yyyy");
                }
            }
        }

        return string.Format("{0}: Policy Year {1} - From : {2}", baseTitle, policyYearToUse, dateRange);
    }

    private void AddSheetWithExcelDesign(ExcelPackage pck,DataTable dt,string sheetName,string reportTitle,string reportType,
    string prevRange,string currRange)
    {
        var ws = pck.Workbook.Worksheets.Add(sheetName);

        int colCount = reportType == "PMJAYP" || reportType == "CMCHISP" ? 7 : dt.Columns.Count;

        // ===== Report Title =====
        ws.Cells[1, 1].Value = reportTitle;
        ws.Cells[1, 1, 1, colCount].Merge = true;
        ws.Cells[1, 1].Style.Font.Bold = true;
        ws.Cells[1, 1].Style.Font.Size = 14;
        ws.Cells[1, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
        ws.Row(1).Height = 25;

        if (reportType == "HEPP" || reportType == "HEPH" || reportType == "SPP")
        {
            int headerRow = 3;
            string firstColHeader = reportType == "HEPP" ? "Package wise" :
                                    reportType == "HEPH" ? "Hospital wise" : "Speciality";

            // ===== Multi-level Headers =====
            ws.Cells[headerRow, 1].Value = firstColHeader;
            ws.Cells[headerRow, 1, headerRow + 2, 1].Merge = true;
            ws.Cells[headerRow, 1, headerRow + 2, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[headerRow, 1, headerRow + 2, 1].Style.VerticalAlignment = ExcelVerticalAlignment.Center;

            ws.Cells[headerRow, 2].Value = "Previous Year";
            ws.Cells[headerRow, 2, headerRow, 3].Merge = true;

            ws.Cells[headerRow, 4].Value = "Current Year";
            ws.Cells[headerRow, 4, headerRow, 5].Merge = true;

            ws.Cells[headerRow, 6].Value = "% Change";
            ws.Cells[headerRow, 6, headerRow, 7].Merge = true;

            // Year row
            ws.Cells[headerRow + 1, 2].Value = "(" + prevRange + ")";
            ws.Cells[headerRow + 1, 2, headerRow + 1, 3].Merge = true;

            ws.Cells[headerRow + 1, 4].Value = "(" + currRange + ")";
            ws.Cells[headerRow + 1, 4, headerRow + 1, 5].Merge = true;

            ws.Cells[headerRow + 1, 6, headerRow + 1, 7].Merge = true;

            // Column headers row
            ws.Cells[headerRow + 2, 2].Value = "No";
            ws.Cells[headerRow + 2, 3].Value = "Amount";
            ws.Cells[headerRow + 2, 4].Value = "No";
            ws.Cells[headerRow + 2, 5].Value = "Amount";
            ws.Cells[headerRow + 2, 6].Value = "No";
            ws.Cells[headerRow + 2, 7].Value = "Amount";

            // Styling headers
            using (var range = ws.Cells[headerRow, 1, headerRow + 2, 7])
            {
                range.Style.Font.Bold = true;
                range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                range.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);

                range.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                range.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                range.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                range.Style.Border.Right.Style = ExcelBorderStyle.Thin;
            }

            ws.Cells[headerRow, 2, headerRow, 7].Style.Border.Bottom.Style = ExcelBorderStyle.None;
            ws.Cells[headerRow + 1, 2, headerRow + 1, 7].Style.Border.Top.Style = ExcelBorderStyle.None;

            // ===== Load Data =====
            int startRow = headerRow + 3;
            ws.Cells[startRow, 1].LoadFromDataTable(dt, false);
            int lastRow = startRow + dt.Rows.Count - 1;

            using (var range = ws.Cells[startRow, 1, lastRow, 7])
            {
                range.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                range.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                range.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                range.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                range.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
            }

            for (int r = startRow; r <= lastRow; r++)
                for (int c = 2; c <= 7; c++)
                    ws.Cells[r, c].Style.Numberformat.Format = "#,##0";

            // Grand Total row
            for (int r = startRow; r <= lastRow; r++)
            {
                if (ws.Cells[r, 1].Text.ToUpper().Contains("GRAND TOTAL"))
                {
                    using (var range = ws.Cells[r, 1, r, 7])
                    {
                        range.Style.Font.Bold = true;
                        range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightYellow);
                    }
                    break;
                }
            }

            ws.Column(1).Width = 60;
            
            for (int c = 2; c <= 7; c++) ws.Column(c).AutoFit();
            ws.Column(3).Width = 20;
            ws.Column(5).Width = 20;
        }
        else
        {
            // PMJAYP / CMCHISP
            // Existing code for PMJAYP/CMCHISP remains unchanged
        }
    }

    private void AddSheetWithPMJAYDesign(ExcelPackage pck, DataTable dt, string sheetName, string reportTitle,
                                    string prevRange, string currRange)
    {
        var ws = pck.Workbook.Worksheets.Add(sheetName);

        int colCount = 7; // fixed columns

        // ===== Report Title =====
        ws.Cells[1, 1].Value = reportTitle;
        ws.Cells[1, 1, 1, colCount].Merge = true;
        ws.Cells[1, 1].Style.Font.Size = 14;
        ws.Cells[1, 1].Style.Font.Bold = true;
        ws.Cells[1, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
        ws.Row(1).Height = 25;

        // ===== Multi-level Header =====
        ws.Cells[2, 4].Value = "Preauth approved";
        ws.Cells[2, 6].Value = "Claims paid (ACH)";
        ws.Cells[2, 4, 2, 5].Merge = true;
        ws.Cells[2, 6, 2, 7].Merge = true;
        ws.Cells[2, 4, 2, 7].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
        ws.Cells[2, 4, 2, 7].Style.Font.Bold = true;

        // Year row (Previous vs Current)
        //ws.Cells[3, 2].Value = "Previous Year (" + prevRange + ")";
        //ws.Cells[3, 2, 3, 3].Merge = true;

        //ws.Cells[3, 4].Value = "Current Year (" + currRange + ")";
        //ws.Cells[3, 4, 3, 5].Merge = true;

        ws.Cells[3, 6, 3, 7].Merge = true; // % Change

        // Column headers
        ws.Cells[3, 1].Value = "S.No.";
        ws.Cells[3, 2].Value = "Package Name";
        ws.Cells[3, 3].Value = "Package Code";
        ws.Cells[3, 4].Value = "No.";
        ws.Cells[3, 5].Value = "Amount";
        ws.Cells[3, 6].Value = "No.";
        ws.Cells[3, 7].Value = "Amount";

        using (var range = ws.Cells[3, 1, 3, 7])
        {
            range.Style.Font.Bold = true;
            range.Style.Fill.PatternType = ExcelFillStyle.Solid;
            range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
            range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            range.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
        }

        // ===== Load Data =====
        int rowIndex = 4;
        int serialNo = 1;
        foreach (DataRow row in dt.Rows)
        {
            ws.Cells[rowIndex, 1].Value = serialNo++;
            ws.Cells[rowIndex, 2].Value = row["PackageName"];
            ws.Cells[rowIndex, 3].Value = row["PackageCode"];
            ws.Cells[rowIndex, 4].Value = row["PreauthNo"];
            ws.Cells[rowIndex, 5].Value = row["PreauthAmnt"];
            ws.Cells[rowIndex, 6].Value = row["ClaimNo"];
            ws.Cells[rowIndex, 7].Value = row["ClaimPaidAmnt"];

            for (int c = 4; c <= 7; c++)
                ws.Cells[rowIndex, c].Style.Numberformat.Format = "#,##0";

            rowIndex++;
        }

        // ===== Column widths =====
        ws.Column(1).Width = 8;
        ws.Column(2).Width = 60;
        ws.Column(3).Width = 20;
        ws.Column(4).Width = 12;
        ws.Column(5).Width = 18;
        ws.Column(6).Width = 12;
        ws.Column(7).Width = 18;

        // ===== Grand Total styling =====
        if (dt.Rows.Count > 0)
        {
            DataRow lastDataRow = dt.Rows[dt.Rows.Count - 1];
            if (lastDataRow[0].ToString().Trim().Equals("Grand Total", StringComparison.OrdinalIgnoreCase))
            {
                using (var range = ws.Cells[rowIndex - 1, 1, rowIndex - 1, 7])
                {
                    range.Style.Font.Bold = true;
                    range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightYellow);
                }
            }
        }

        // ===== Borders =====
        using (var range = ws.Cells[2, 1, ws.Dimension.End.Row, ws.Dimension.End.Column])
        {
            range.Style.Border.Top.Style = ExcelBorderStyle.Thin;
            range.Style.Border.Left.Style = ExcelBorderStyle.Thin;
            range.Style.Border.Right.Style = ExcelBorderStyle.Thin;
            range.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
            range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            range.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
        }
    }

    private string GetEffectiveDateRange(string reportPolicy, string selectedReport, bool isPrevious = false)
    {
        // Currently selected report
        if (ddlreports.SelectedValue == selectedReport)
        {
            if (!string.IsNullOrEmpty(txtFromDate.Text) && !string.IsNullOrEmpty(txtToDate.Text))
            {
                DateTime from, to;

                // Try parsing user-entered dates using expected format
                if (DateTime.TryParseExact(txtFromDate.Text, "dd-MM-yyyy", null, System.Globalization.DateTimeStyles.None, out from) &&
                    DateTime.TryParseExact(txtToDate.Text, "dd-MM-yyyy", null, System.Globalization.DateTimeStyles.None, out to))
                {
                    if (isPrevious)
                    {
                        from = from.AddDays(-365);
                        to = to.AddDays(-365);
                    }

                    return from.ToString("dd-MM-yyyy") + " to " + to.ToString("dd-MM-yyyy");
                }
                else
                {
                    // Invalid user input, fallback to table data
                    return GetDateRangeFromTable(reportPolicy, isPrevious);
                }
            }
            else
            {
                // User did not select date, use table
                return GetDateRangeFromTable(reportPolicy, isPrevious);
            }
        }

        // For other reports, use table data (policy 14 series)
        return GetDateRangeFromTable(reportPolicy, isPrevious);
    }

    // Helper to fetch date range from table
    private string GetDateRangeFromTable(string reportPolicy, bool isPrevious)
    {
        DataTable dt_date = ViewState["ReportYearData"] as DataTable;
        if (dt_date != null)
        {
            DataRow[] rows = dt_date.Select("REFNOPREFIX = '" + reportPolicy + "'");
            if (rows.Length > 0)
            {
                DateTime from = Convert.ToDateTime(rows[0]["FROMDATE"]);
                DateTime to = Convert.ToDateTime(rows[0]["TODATE"]);
                DateTime maxTo = DateTime.Now.AddDays(-1);
                if (to > maxTo) to = maxTo;

                if (isPrevious)
                {
                    from = from.AddDays(-365);
                    to = to.AddDays(-365);
                }

                return from.ToString("dd-MM-yyyy") + " to " + to.ToString("dd-MM-yyyy");
            }
        }
        return "-";
    }





    // Helper method to add one sheet with design
    //private void AddSheetWithDesign(ExcelPackage pck, DataTable dt, string sheetName, string reportTitle)
    //{
    //    var ws = pck.Workbook.Worksheets.Add(sheetName);

    //    // ===== Title Row =====
    //    ws.Cells[1, 1].Value = reportTitle;
    //    ws.Cells[1, 1, 1, dt.Columns.Count].Merge = true;
    //    ws.Cells[1, 1].Style.Font.Bold = true;
    //    ws.Cells[1, 1].Style.Font.Size = 14;
    //    ws.Cells[1, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

    //    int headerRow = 3;

    //    // ===== First Row of Headers =====
    //    ws.Cells[headerRow, 1].Value = sheetName;
    //    ws.Cells[headerRow, 1, headerRow + 1, 1].Merge = true;
    //    ws.Cells[headerRow, 1, headerRow + 1, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
    //    ws.Cells[headerRow, 1, headerRow + 1, 1].Style.VerticalAlignment = ExcelVerticalAlignment.Center;

    //    ws.Cells[headerRow, 2].Value = "Previous Year";
    //    ws.Cells[headerRow, 2, headerRow, 3].Merge = true;

    //    ws.Cells[headerRow, 4].Value = "Current Year";
    //    ws.Cells[headerRow, 4, headerRow, 5].Merge = true;

    //    ws.Cells[headerRow, 6].Value = "% Change";
    //    ws.Cells[headerRow, 6, headerRow, 7].Merge = true;

    //    // ===== Second Row of Headers =====
    //    ws.Cells[headerRow + 1, 2].Value = "No";
    //    ws.Cells[headerRow + 1, 3].Value = "Amount";
    //    ws.Cells[headerRow + 1, 4].Value = "No";
    //    ws.Cells[headerRow + 1, 5].Value = "Amount";
    //    ws.Cells[headerRow + 1, 6].Value = "No";
    //    ws.Cells[headerRow + 1, 7].Value = "Amount";

    //    // === Styling header ===
    //    using (var range = ws.Cells[headerRow, 1, headerRow + 1, 7])
    //    {
    //        range.Style.Font.Bold = true;
    //        range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
    //        range.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
    //        range.Style.Fill.PatternType = ExcelFillStyle.Solid;
    //        range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
    //        range.Style.Border.Top.Style = ExcelBorderStyle.Thin;
    //        range.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
    //        range.Style.Border.Left.Style = ExcelBorderStyle.Thin;
    //        range.Style.Border.Right.Style = ExcelBorderStyle.Thin;
    //    }

    //    // ===== Load Data =====
    //    int startRow = headerRow + 2;
    //    ws.Cells[startRow, 1].LoadFromDataTable(dt, false);

    //    int lastRow = startRow + dt.Rows.Count - 1;
    //    int lastCol = dt.Columns.Count;

    //    // Add border to all data cells
    //    using (var range = ws.Cells[startRow, 1, lastRow, lastCol])
    //    {
    //        range.Style.Border.Top.Style = ExcelBorderStyle.Thin;
    //        range.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
    //        range.Style.Border.Left.Style = ExcelBorderStyle.Thin;
    //        range.Style.Border.Right.Style = ExcelBorderStyle.Thin;
    //    }

    //    // Bold Grand Total row (if exists)
    //    var grandTotalRow = ws.Cells[startRow, 1, lastRow, lastCol]
    //        .FirstOrDefault(c => c.Text != null && c.Text.ToUpper().Contains("GRAND TOTAL"));
    //    if (grandTotalRow != null)
    //    {
    //        int rowIndex = grandTotalRow.Start.Row;
    //        using (var range = ws.Cells[rowIndex, 1, rowIndex, lastCol])
    //        {
    //            range.Style.Font.Bold = true;
    //            range.Style.Fill.PatternType = ExcelFillStyle.Solid;
    //            range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightYellow);
    //        }
    //    }

    //    ws.Column(1).Width = 60;  // First column fixed to 70
    //    for (int col = 2; col <= dt.Columns.Count; col++)
    //    {
    //        ws.Column(col).AutoFit();
    //    }
    //}

    //private void AddSheetWithPMJAYDesign(ExcelPackage pck, DataTable dt, string sheetName, string reportTitle)
    //{
    //    var ws = pck.Workbook.Worksheets.Add(sheetName);

    //    int colCount = 7; // fixed columns for this design

    //    // ===== Report Title =====
    //    ws.Cells[1, 1].Value = reportTitle;
    //    ws.Cells[1, 1, 1, colCount].Merge = true;
    //    ws.Cells[1, 1].Style.Font.Size = 14;
    //    ws.Cells[1, 1].Style.Font.Bold = true;
    //    ws.Cells[1, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
    //    ws.Row(1).Height = 25;

    //    // ===== Multi-level Header =====
    //    // First row of headers
    //    ws.Cells[2, 4].Value = "Preauth approved";
    //    ws.Cells[2, 6].Value = "Claims paid (ACH)";
    //    ws.Cells[2, 4, 2, 5].Merge = true;
    //    ws.Cells[2, 6, 2, 7].Merge = true;
    //    ws.Cells[2, 4, 2, 7].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
    //    ws.Cells[2, 4, 2, 7].Style.Font.Bold = true;

    //    // Second row of headers
    //    ws.Cells[3, 1].Value = "S.No.";
    //    ws.Cells[3, 2].Value = "Package Name";
    //    ws.Cells[3, 3].Value = "Package code";
    //    ws.Cells[3, 4].Value = "No.";
    //    ws.Cells[3, 5].Value = "Amount";
    //    ws.Cells[3, 6].Value = "No.";
    //    ws.Cells[3, 7].Value = "Amount";

    //    using (var range = ws.Cells[3, 1, 3, 7])
    //    {
    //        range.Style.Font.Bold = true;
    //        range.Style.Fill.PatternType = ExcelFillStyle.Solid;
    //        range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
    //        range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
    //        range.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
    //    }

    //    // ===== Data Rows =====
    //    int rowIndex = 4;
    //    int serialNo = 1;
    //    foreach (DataRow row in dt.Rows)
    //    {
    //        ws.Cells[rowIndex, 1].Value = serialNo++; // S.No.
    //        ws.Cells[rowIndex, 2].Value = row["PackageName"];
    //        ws.Cells[rowIndex, 3].Value = row["PackageCode"];

    //        ws.Cells[rowIndex, 4].Value = row["PreauthNo"];
    //        ws.Cells[rowIndex, 5].Value = row["PreauthAmnt"];
    //        ws.Cells[rowIndex, 6].Value = row["ClaimNo"];
    //        ws.Cells[rowIndex, 7].Value = row["ClaimPaidAmnt"];

    //        // ===== Apply comma formatting for numeric columns =====
    //        ws.Cells[rowIndex, 4].Style.Numberformat.Format = "#,##0";
    //        ws.Cells[rowIndex, 5].Style.Numberformat.Format = "#,##0";
    //        ws.Cells[rowIndex, 6].Style.Numberformat.Format = "#,##0";
    //        ws.Cells[rowIndex, 7].Style.Numberformat.Format = "#,##0";

    //        rowIndex++;
    //    }

    //    // ===== Adjust column widths (fixed) =====
    //    ws.Column(1).Width = 8;   // S.No.
    //    ws.Column(2).Width = 60;  // Package Name
    //    ws.Column(3).Width = 20;  // Package Code
    //    ws.Column(4).Width = 12;  // No.
    //    ws.Column(5).Width = 18;  // Amount
    //    ws.Column(6).Width = 12;  // No.
    //    ws.Column(7).Width = 18;  // Amount

    //    // ===== Grand Total Row Styling =====
    //    if (dt.Rows.Count > 0)
    //    {
    //        int lastRow = 3 + dt.Rows.Count; // since data starts at row 4
    //        DataRow lastDataRow = dt.Rows[dt.Rows.Count - 1];
    //        if (lastDataRow[0].ToString().Trim().Equals("Grand Total", StringComparison.OrdinalIgnoreCase))
    //        {
    //            using (var range = ws.Cells[lastRow, 1, lastRow, 7])
    //            {
    //                range.Style.Font.Bold = true;
    //                range.Style.Fill.PatternType = ExcelFillStyle.Solid;
    //                range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightYellow);
    //            }
    //        }
    //    }

    //    // ===== Borders =====
    //    using (var range = ws.Cells[2, 1, ws.Dimension.End.Row, ws.Dimension.End.Column])
    //    {
    //        range.Style.Border.Top.Style = ExcelBorderStyle.Thin;
    //        range.Style.Border.Left.Style = ExcelBorderStyle.Thin;
    //        range.Style.Border.Right.Style = ExcelBorderStyle.Thin;
    //        range.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
    //    }
    //}

    #endregion

    #region Logging
    private void LogError(string method, Exception ex)
    {
        System.Diagnostics.Trace.WriteLine(string.Format("{0} - Error in {1}: {2}", DateTime.Now.AddDays(-1), method, ex));
    }
    #endregion



   




    private void ShowOnlyRepeater(string reportType)
    {
        // hide everything first
        repter1.Style["display"] = "none";
        repter2.Style["display"] = "none";
        repter3.Style["display"] = "none";
        repter4.Style["display"] = "none";
        repter5.Style["display"] = "none";

        // show the relevant container (update names to match your report keys)
        switch (reportType)
        {
            case "HEPP": // package wise
                repter1.Style["display"] = "block";
                break;
            case "HEPH": // hospital wise
                repter2.Style["display"] = "block";
                break;
            case "SPP": // speciality
                repter3.Style["display"] = "block";
                break;
            case "CMCHISP":
                repter4.Style["display"] = "block";
                break;
            case "PMJAYP":
                repter5.Style["display"] = "block";
                break;
            default:
                // fallback: show nothing or default
                break;
        }
    }



  

    private void GetPreviousYearRange(DataTable dt, string refNoPrefix, DateTime? fromDate, DateTime? toDate,
                                    out DateTime? prevFrom, out DateTime? prevTo)
    {
        prevFrom = null;
        prevTo = null;

        if (string.IsNullOrEmpty(refNoPrefix) || fromDate == null || toDate == null)
            return;

        DataRow[] rows = dt.Select("REFNOPREFIX = '" + refNoPrefix + "'");
        if (rows.Length > 0)
        {
            DateTime validFrom = Convert.ToDateTime(rows[0]["FROMDATE"]);
            DateTime validTo = Convert.ToDateTime(rows[0]["TODATE"]);

            // Shift by -1 year for previous period
            prevFrom = fromDate.Value.AddYears(-1);
            prevTo = toDate.Value.AddYears(-1);

            // Clamp to previous year’s valid range
            if (prevFrom < validFrom.AddYears(-1)) prevFrom = validFrom.AddYears(-1);
            if (prevTo > validTo.AddYears(-1)) prevTo = validTo.AddYears(-1);
        }
    }


    protected void ddlHospital_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            Session.Remove("HospitalFilteredData");
            Session.Remove("SpecialityFilteredData");
            Session.Remove("CMCHISFilteredData");
            Session.Remove("PMJAYFilteredData");
            string selectedHospCode = ddlHospital.SelectedValue;

            // Get cached data again
            DataTable hospitalList = GetCachedData("HospitalYearlyComparison",
                () => new ReportDAL().get_HospitalYearlyComparison("", null, null));

            if (hospitalList != null)
            {
                DataView dv = new DataView(hospitalList);

                // Exclude grand total always
                //string filter = "HospitalName <> 'Grand Total'";

                // Apply hospital filter if selected
                //if (!string.IsNullOrEmpty(selectedHospCode))
                //{
                //    filter += " AND hospcode = '" + selectedHospCode + "'";
                //}
                if (!string.IsNullOrEmpty(selectedHospCode))
                {
                    // User picked a specialty → exclude Grand Total
                    dv.RowFilter = "HospitalName <> 'Grand Total' AND hospcode = '"
                                   + selectedHospCode.Replace("'", "''") + "'";
                }
                else
                {
                    // User picked "-- Select Specialty --" → show all including Grand Total
                    dv.RowFilter = string.Empty;
                }

                //dv.RowFilter = RowFilter;

                // Bind filtered data to repeater
                rptHighEndHospital.DataSource = dv;
                rptHighEndHospital.DataBind();

                Session["HospitalFilteredData"] = dv.ToTable();
            }
        }
        catch (Exception ex)
        {

        }
    }

    protected void ddlspeciality_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            Session.Remove("HospitalFilteredData");
            Session.Remove("SpecialityFilteredData");
            Session.Remove("CMCHISFilteredData");
            Session.Remove("PMJAYFilteredData");
            string selectedSpeciality = ddlspeciality.SelectedValue;

            // Get cached data
            DataTable specialityList = GetCachedData("SpecialityYearlyComparison",
                () => new ReportDAL().get_SpecialityYearlyComparison("", null, null));

            if (specialityList != null)
            {
                DataView dv = new DataView(specialityList);

                if (!string.IsNullOrEmpty(selectedSpeciality))
                {
                    // User picked a specialty → exclude Grand Total
                    dv.RowFilter = "PackageCategory <> 'Grand Total' AND PackageCategory = '"
                                   + selectedSpeciality.Replace("'", "''") + "'";
                }
                else
                {
                    // User picked "-- Select Specialty --" → show all including Grand Total
                    dv.RowFilter = string.Empty;
                }

                // Bind filtered data to repeater
                rptSpecialtyPerformance.DataSource = dv;
                rptSpecialtyPerformance.DataBind();

                Session["SpecialityFilteredData"] = dv.ToTable();
            }
        }
        catch (Exception ex)
        {

        }
    }



    // Example: On dropdown selection change
    protected void ddlRefNoPrefix_SelectedIndexChanged(object sender, EventArgs e)
    {
        string selectedRef = ddlRefNoPrefix.SelectedValue;
        string refnoFilter = null;
        if (!string.IsNullOrEmpty(selectedRef) && selectedRef != "0")
        {
            // add % for LIKE search
            refnoFilter = selectedRef + "%";
        }
        DateTime? fromDate = null;
        DateTime? toDate = null;

        if (!string.IsNullOrEmpty(txtFromDate.Text))
        {
            fromDate = DateTime.ParseExact(txtFromDate.Text, "dd-MM-yyyy", null);
        }

        if (!string.IsNullOrEmpty(txtToDate.Text))
        {
            toDate = DateTime.ParseExact(txtToDate.Text, "dd-MM-yyyy", null);
        }
        string ref1 = "", ref2 = ""; DataTable dt = new DataTable();

        dt = new ReportDAL().get_PackageYearlyComparison(refnoFilter, fromDate, toDate);
        if (dt != null && dt.Rows.Count > 0)
        {
            rptHighEnd.DataSource = dt;
            rptHighEnd.DataBind();
            repter1.Style["display"] = "block";  // show div
        }
        else
        {
            rptHighEnd.DataSource = null;
            rptHighEnd.DataBind();
            repter4.Style["display"] = "none";   // hide if no data
            repter3.Style["display"] = "none";   // hide if no data
            repter2.Style["display"] = "none";   // hide if no data
            repter5.Style["display"] = "none";   // hide if no data

        }


        switch (selectedRef)
        {
            case "14":
                ref1 = "14%";
                ref2 = "13%";
                lblCurrYear.Text = "14";
                lblPrevYear.Text = "13";

                break;
            case "13":
                ref1 = "13%";
                ref2 = "12%";
                lblCurrYear.Text = "13";
                lblPrevYear.Text = "12";
                break;
            case "12":
                ref1 = "12%";
                ref2 = "K%";
                lblCurrYear.Text = "12";
                lblPrevYear.Text = "K";
                break;
            case "K":
                ref1 = "13%";
                ref2 = "X%";
                lblCurrYear.Text = "K";
                lblPrevYear.Text = "X";
                break;
            default:
                ref1 = selectedRef;
                ref2 = selectedRef;
                lblCurrYear.Text = "14";
                lblPrevYear.Text = "13";
                break;
        }
        updMain.Update();
        Session["PackageYearly"] = dt;

        // Now you can pass ref1 and ref2 to your stored procedure
        // DataTable dt = GetPackageYearlyComparison(null, null, ref1, ref2);
        // gvPackages.DataSource = dt;
        // gvPackages.DataBind();
    }

}
