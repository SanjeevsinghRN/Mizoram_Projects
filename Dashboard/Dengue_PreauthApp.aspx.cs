using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Globalization;
using System.Configuration;

public partial class DashBoard_Dengue_PreauthApp : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    ReportBAL objReportBAL = null;
    EntityMemberDistrictBAL objEntityMemberDistrictDAL = null;
    string AutoRefreshDuration = Convert.ToString(ConfigurationManager.AppSettings["AutoRefreshDuration"]);
     HelperBAL objHelperBAL = null;
     Err_Log appErr = new Err_Log();
     string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();

     private Int64 Total_Col3 = 0;
     private double Total_Col4 = 0;
     private Int64 Total_Col5 = 0;
     private double Total_Col6 = 0;
     private Int64 Total_Col7 = 0;
     private double Total_Col8 = 0;
     private Int64 Total_Col9 = 0;
     private double Total_Col10 = 0;
     private Int64 Total_Col11 = 0;
     private double Total_Col12 = 0;
     private Int64 Total_Col13 = 0;
     private double Total_Col14 = 0;
     private Int64 Total_Col15 = 0;
     private double Total_Col16 = 0;

     private Int64 Total_Col1_CM = 0;
     private double Total_Col1_CM_App = 0;
     private Int64 Total_Col2_CM = 0;
     private double Total_Col2_CM_App = 0;
     private Int64 Total_Col3_CM = 0;
     private double Total_Col3_CM_App = 0;
     private Int64 Total_Col4_CM = 0;
     private double Total_Col4_CM_App = 0;
     private Int64 Total_Col5_CM = 0;
     private double Total_Col5_CM_App = 0;
     private Int64 Total_Col6_CM = 0;
     private double Total_Col6_CM_App = 0;
     private Int64 Total_Col7_CM = 0;
     private double Total_Col7_CM_App = 0;

    #endregion

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {

            //Response.AppendHeader("Refresh", AutoRefreshDuration);
            if (Session["userid"] == null)
            {
                Response.Redirect("~/hConnect/LoginPPN.aspx");
            }
            else
            {
                if (!(Session["userRole"].ToString().Equals("DashBoard Viewer") ||  Session["userRole"].ToString().Equals("Master Viewer")))
                {
                    Response.Redirect("~/UserManagement/Logout.aspx");
                }

                if (!IsPostBack)
                {
                    ddlOwnerType.Items.AddRange(new ReportBAL().getOWnerType());
                    ddlCaste.Items.AddRange(new ReportBAL().GetCaste());
                    ddlGender.Items.AddRange(new ReportBAL().getGender());
                    ddlRefNoPrefix.Items.AddRange(new ReportBAL().getRefNoPrefix());
                    MasterTypeBAL objMasterTypeBAL = new MasterTypeBAL();
                    string refnoprefix = objMasterTypeBAL.GetMasterTypeDataSet("POLYN", Session["entitycode"].ToString());
                    if (ddlRefNoPrefix.Items.FindByText(refnoprefix) != null)
                    {
                        ddlRefNoPrefix.ClearSelection();
                        ddlRefNoPrefix.Items.FindByText(refnoprefix).Selected = true;
                    }

                    FillZone();
                    getAffHospitals();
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

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        try
        {
            getReport();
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

    protected bool Validation()
    {
        LblMessage.Text = "";
        string dformat = "dd/MM/yyyy";
        DateTime fromDt;
        DateTime toDt;

        if (!String.IsNullOrEmpty(txtFromDate.Text.ToString().Trim()) && txtFromDate.Text.Length != 10)
        {
            LblMessage.Text = "From Date should be 10 characters (dd/MM/yyyy) !!";
            return false;
        }
        if (!String.IsNullOrEmpty(txtFromDate.Text.ToString().Trim()) && txtFromDate.Text.Length == 10 && txtToDate.Text.Trim().Length != 10)
        {
            LblMessage.Text = "Please Enter To Date!!";
            return false;
        }

        if (txtFromDate.Text.Length == 10)
        {
            if (DateTime.TryParseExact(txtFromDate.Text.Trim(), dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out fromDt))
            {
            }
            else
            {
                LblMessage.Text = "Invalid From Date. Date format should be (dd/MM/yyyy) !!";
                return false;
            }
        }

        if (!String.IsNullOrEmpty(txtToDate.Text.ToString().Trim()) && txtToDate.Text.Length != 10)
        {
            LblMessage.Text = "To Date should be 10 characters (dd/MM/yyyy) !!";
            return false;
        }

        if (!String.IsNullOrEmpty(txtToDate.Text.ToString().Trim()) && txtToDate.Text.Length == 10 && txtFromDate.Text.Trim().Length != 10)
        {
            LblMessage.Text = "Please Enter From Date!!";
            return false;
        }

        if (txtToDate.Text.Length == 10)
        {
            if (DateTime.TryParseExact(txtToDate.Text.Trim(), dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out toDt))
            {
            }
            else
            {
                LblMessage.Text = "Invalid To Date. Date format should be (dd/MM/yyyy) !!";
                return false;
            }
        }

        if (txtFromDate.Text.Length == 10 && txtToDate.Text.Length == 10)
        {
            if (DateTime.TryParseExact(txtFromDate.Text.Trim(), dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out fromDt))
            {
            }
            if (DateTime.TryParseExact(txtToDate.Text.Trim(), dformat, CultureInfo.InvariantCulture, DateTimeStyles.None, out toDt))
            {
            }

            if (fromDt > toDt)
            {
                LblMessage.Text = "From Date should be greater than or equal to To Date !!";
                return false;
            }
        }

        return true;
    }

    private void getReport()
    {
        string hospCode = DdlProvider.SelectedIndex >0 ? DdlProvider.SelectedItem.Value.ToString().Trim() : string.Empty;
        string ownerType = ddlOwnerType.SelectedIndex > 0 ? ddlOwnerType.SelectedItem.Text.ToString().Trim() : string.Empty;
        string zone = ddlDistrict.SelectedIndex > 0 ? ddlDistrict.SelectedItem.Text.ToString().Trim() : string.Empty;
        string gender = ddlGender.SelectedIndex > 0 ? ddlGender.SelectedItem.Text.ToString().Trim() : string.Empty;
        string caste = ddlCaste.SelectedIndex > 0 ? ddlCaste.SelectedItem.Text.ToString().Trim() : string.Empty;
        string refNoPrefix = ddlRefNoPrefix.SelectedIndex > 0 ? ddlRefNoPrefix.SelectedItem.Text.Trim() : string.Empty;
        string reportType = ddlReportType.SelectedItem.Value.ToString().Trim();    
       
        string fromDate = txtFromDate.Text.Length == 10 ? txtFromDate.Text.ToString().Trim() : string.Empty;
        string toDate = txtToDate.Text.Length == 10 ? txtToDate.Text.ToString().Trim() : string.Empty;

        if (Validation())
        {
            objReportBAL = new ReportBAL();
            DataTable dt = new DataTable();
            dt = objReportBAL.get_Dengue_Preauth_Approved(reportType, refNoPrefix, ownerType, hospCode, zone, gender, caste, fromDate, toDate);

            gvReport.DataSource = dt;
            gvReport.DataBind();

            ViewState["Exceldt"] = dt;
        }
    }




    private void FillZone()
    {
        ZoneBAL objZoneBAL = new ZoneBAL();
        DataTable zonedt = null;

        try
        {
            ddlDistrict.Items.Clear();
            string payercode = "T_18193";
            if (Cache["AffZone"] == null)
            {
                objZoneBAL.GetAffZone();
            }
            zonedt = new DataTable();
            zonedt = (DataTable)Cache["AffZone"];
            int i = 0;
            ddlDistrict.Items.Insert(i, "Select Payer Zone/District");
            ddlDistrict.Items[i].Value = "0";

            foreach (DataRow row in zonedt.Rows)
            {
                if (row["PAYERCODE"].ToString().Equals(payercode))
                {
                    string[] Zonename = row["ZONENAME"].ToString().Split('|');
                    for (i = 0; i < Zonename.Length; i++)
                    {
                        ddlDistrict.Items.Insert(i + 1, Zonename[i]);
                        ddlDistrict.Items[i + 1].Value = Zonename[i];
                    }
                    break;
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public void getAffHospitals()
    {
        string entitycode = "";
        string entitytype = "";
        string keyEntityCodeCahe = "";
        DataTable getAffHospDT = null;

        try
        {
            entitycode = Convert.ToString(Session["entitycode"]);
            entitytype = Convert.ToString(Session["entitytype"]);
            keyEntityCodeCahe = entitycode + "_AFF";
            getAffHospDT = new DataTable();
            if (Cache[keyEntityCodeCahe] == null)
            {
                getAffHospDT = new NewEntityBAL().GetAffHospitals(entitycode);
                Cache.Insert(keyEntityCodeCahe, getAffHospDT, null, DateTime.MaxValue, TimeSpan.FromDays(1));
            }
            getAffHospDT = (DataTable)Cache[keyEntityCodeCahe];
            DdlProvider.DataSource = getAffHospDT;
            DdlProvider.DataTextField = Convert.ToString(getAffHospDT.Columns[1]);
            DdlProvider.DataValueField = Convert.ToString(getAffHospDT.Columns[0]);
            DdlProvider.DataBind();
            DdlProvider.Items.Insert(0, "  Select ");
        }
        finally
        {
            if (getAffHospDT != null) getAffHospDT.Dispose();
        }
    }

    protected void btnDownload_Click(object sender, EventArgs e)
    {
        DataTable soDt = null;
        DataTable oDt = null;
        string entitytype = Session["entitytype"].ToString();
        string entitycode = Session["entitycode"].ToString();

        try
        {

            if (ViewState["Exceldt"] != null)
            {
                soDt = (DataTable)ViewState["Exceldt"];
                oDt = soDt.Copy();

                if (oDt.Columns.Contains("ID"))
                    oDt.Columns.Remove("ID");

                if (oDt.Columns.Contains("TN0407_App_Count"))
                    oDt.Columns["TN0407_App_Count"].ColumnName = "TN0407 : Dengue Shock Syndrome No.of App";
                if (oDt.Columns.Contains("TN0407_App_Amount"))
                    oDt.Columns["TN0407_App_Amount"].ColumnName = "TN0407 : Dengue Shock Syndrome App Amt.";

                if (oDt.Columns.Contains("TN0422_App_Count"))
                    oDt.Columns["TN0422_App_Count"].ColumnName = "TN0422 : Multi System Organ Failure No.of App";
                if (oDt.Columns.Contains("TN0422_App_Amount"))
                    oDt.Columns["TN0422_App_Amount"].ColumnName = "TN0422 : Multi System Organ Failure App Amt.";

                if (oDt.Columns.Contains("TN0644_App_Count"))
                    oDt.Columns["TN0644_App_Count"].ColumnName = "TN0644 : ARDS No.of App";
                if (oDt.Columns.Contains("TN0644_App_Amount"))
                    oDt.Columns["TN0644_App_Amount"].ColumnName = "TN0644 : ARDS App Amt.";

                if (oDt.Columns.Contains("TN0645_App_Count"))
                    oDt.Columns["TN0645_App_Count"].ColumnName = "TN0645 : ARDS with Multi Organ Failure No.of App";
                if (oDt.Columns.Contains("TN0645_App_Amount"))
                    oDt.Columns["TN0645_App_Amount"].ColumnName = "TN0645 : ARDS with Multi Organ Failure App Amt.";

                if (oDt.Columns.Contains("TN0650_App_Count"))
                    oDt.Columns["TN0650_App_Count"].ColumnName = "TN0650 : Thrombocytopenia with Bleeding Diathesis No.of App";
                if (oDt.Columns.Contains("TN0650_App_Amount"))
                    oDt.Columns["TN0650_App_Amount"].ColumnName = "TN0650 : Thrombocytopenia with Bleeding Diathesis App Amt.";

                if (oDt.Columns.Contains("TN0669_App_Count"))
                    oDt.Columns["TN0669_App_Count"].ColumnName = "TN0669 : Massive Hemoptysis No.of App";
                if (oDt.Columns.Contains("TN0669_App_Amount"))
                    oDt.Columns["TN0669_App_Amount"].ColumnName = "TN0669 : Massive Hemoptysis App Amt.";

                if (oDt.Columns.Contains("CM0519_App_Count"))
                    oDt.Columns["CM0519_App_Count"].ColumnName = "CM0519 : THROMBOCYTOPENIA WITH BLEEDING DIATHESIS No.of App";
                if (oDt.Columns.Contains("CM0519_App_Amount"))
                    oDt.Columns["CM0519_App_Amount"].ColumnName = "CM0519 : THROMBOCYTOPENIA WITH BLEEDING DIATHESIS App Amt.";

                if (oDt.Columns.Contains("CM0527B_App_Count"))
                    oDt.Columns["CM0527B_App_Count"].ColumnName = "CM0527B : MASSIVE HEMOPTYSIS No.of App";
                if (oDt.Columns.Contains("CM0527B_App_Amount"))
                    oDt.Columns["CM0527B_App_Amount"].ColumnName = "CM0527B : MASSIVE HEMOPTYSIS App Amt.";

                if (oDt.Columns.Contains("CM0626_A_App_Count"))
                    oDt.Columns["CM0626_A_App_Count"].ColumnName = "CM0626 A : DENGUE SHOCK SYNDROME -(ADULT/PAEDIATRICS) No.of App";
                if (oDt.Columns.Contains("CM0626_A_App_Amount"))
                    oDt.Columns["CM0626_A_App_Amount"].ColumnName = "CM0626 A : DENGUE SHOCK SYNDROME -(ADULT/PAEDIATRICS) App Amt.";

                if (oDt.Columns.Contains("CM0626_B_App_Count"))
                    oDt.Columns["CM0626_B_App_Count"].ColumnName = "CM0626 B : DENGUE HEMORRHAGIC FEVER -(ADULT/PAEDIATRICS) No.of App";
                if (oDt.Columns.Contains("CM0626_B_App_Amount"))
                    oDt.Columns["CM0626_B_App_Amount"].ColumnName = "CM0626 B : DENGUE HEMORRHAGIC FEVER -(ADULT/PAEDIATRICS) App Amt.";

                if (oDt.Columns.Contains("CM0843A_App_Count"))
                    oDt.Columns["CM0843A_App_Count"].ColumnName = "CM0843A : MULTI SYSTEM ORGAN FAILURE- ARDS WITHOUT DIC(BLOOD PRODUCTS) No.of App";
                if (oDt.Columns.Contains("CM0843A_App_Amount"))
                    oDt.Columns["CM0843A_App_Amount"].ColumnName = "CM0843A : MULTI SYSTEM ORGAN FAILURE- ARDS WITHOUT DIC(BLOOD PRODUCTS) App Amt.";

                if (oDt.Columns.Contains("CM0843B_App_Count"))
                    oDt.Columns["CM0843B_App_Count"].ColumnName = "CM0843B : MULTI SYSTEM ORGAN FAILURE- ARDS WITH DIC(BLOOD PRODUCTS) No.of App";
                if (oDt.Columns.Contains("CM0843B_App_Amount"))
                    oDt.Columns["CM0843B_App_Amount"].ColumnName = "CM0843B : MULTI SYSTEM ORGAN FAILURE- ARDS WITH DIC(BLOOD PRODUCTS) App Amt.";

                if (oDt.Columns.Contains("CM0847_App_Count"))
                    oDt.Columns["CM0847_App_Count"].ColumnName = "CM0847 : ARDS WITH VENTILATORY SUPPORT No.of App";
                if (oDt.Columns.Contains("CM0847_App_Amount"))
                    oDt.Columns["CM0847_App_Amount"].ColumnName = "CM0847 : ARDS WITH VENTILATORY SUPPORT App Amt.";

                if (oDt.Columns.Contains("Total_App_Count"))
                    oDt.Columns["Total_App_Count"].ColumnName = "Total Count of Ref No.";
                if (oDt.Columns.Contains("Total_App_Amount"))
                    oDt.Columns["Total_App_Amount"].ColumnName = "Total Sum of App Amt.";
    
                objHelperBAL = new HelperBAL();
                string strBody = objHelperBAL.DataTable2ExcelString(oDt);
                Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
                Response.AppendHeader("Content-disposition", "attachment; filename=MISReport.xls");
                Response.Write(strBody);
            }
            else
            {
                LblMessage.Text = "Please generate mis and download !!";
            }
        }
        catch (HttpException ex)
        {
            LblMessage.Text = Err_Text;
            appErr.Err_Log_Write("btnDownload_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
        catch (Exception ex)
        {
            LblMessage.Text = Err_Text;
            appErr.Err_Log_Write("btnDownload_Click ->  " + ex.ToString() + " There seems to be an Exception. Please inform the IT Team!!");
        }
        finally
        {
            if (oDt != null)
                oDt.Dispose();
            if (soDt != null)
                soDt.Dispose();
        }
    }

    protected void gvReport_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {

            Label gv_lblCol3 = (Label)e.Row.FindControl("lblCol3");
            Total_Col3 += Int64.Parse(gv_lblCol3.Text);

            Label gv_lblCol4 = (Label)e.Row.FindControl("lblCol4");
            Total_Col4 += Double.Parse(gv_lblCol4.Text);

            Label gv_lblCol5 = (Label)e.Row.FindControl("lblCol5");
            Total_Col5 += Int64.Parse(gv_lblCol5.Text);

            Label gv_lblCol6 = (Label)e.Row.FindControl("lblCol6");
            Total_Col6 += Double.Parse(gv_lblCol6.Text);

            Label gv_lblCol7 = (Label)e.Row.FindControl("lblCol7");
            Total_Col7 += Int64.Parse(gv_lblCol7.Text);

            Label gv_lblCol8 = (Label)e.Row.FindControl("lblCol8");
            Total_Col8 += Double.Parse(gv_lblCol8.Text);

            Label gv_lblCol9 = (Label)e.Row.FindControl("lblCol9");
            Total_Col9 += Int64.Parse(gv_lblCol9.Text);

            Label gv_lblCol10 = (Label)e.Row.FindControl("lblCol10");
            Total_Col10 += Double.Parse(gv_lblCol10.Text);

            Label gv_lblCol11 = (Label)e.Row.FindControl("lblCol11");
            Total_Col11 += Int64.Parse(gv_lblCol11.Text);

            Label gv_lblCol12 = (Label)e.Row.FindControl("lblCol12");
            Total_Col12 += Double.Parse(gv_lblCol12.Text);

            Label gv_lblCol13 = (Label)e.Row.FindControl("lblCol13");
            Total_Col13 += Int64.Parse(gv_lblCol13.Text);

            Label gv_lblCol14 = (Label)e.Row.FindControl("lblCol14");
            Total_Col14 += Double.Parse(gv_lblCol14.Text);

            Label gv_lblCol15 = (Label)e.Row.FindControl("lblCol15");
            Total_Col15 += Int64.Parse(gv_lblCol15.Text);

            Label gv_lblCol16 = (Label)e.Row.FindControl("lblCol16");
            Total_Col16 += Double.Parse(gv_lblCol16.Text);

            Label gv_lblCol1_CM = (Label)e.Row.FindControl("lblCol1_CM");
            Total_Col1_CM += Int64.Parse(gv_lblCol1_CM.Text);

            Label gv_lblCol1_CM_App = (Label)e.Row.FindControl("lblCol1_CM_App");
            Total_Col1_CM_App += Double.Parse(gv_lblCol1_CM_App.Text);

            Label gv_lblCol2_CM = (Label)e.Row.FindControl("lblCol2_CM");
            Total_Col2_CM += Int64.Parse(gv_lblCol2_CM.Text);

            Label gv_lblCol2_CM_App = (Label)e.Row.FindControl("lblCol2_CM_App");
            Total_Col2_CM_App += Double.Parse(gv_lblCol2_CM_App.Text);

            Label gv_lblCol3_CM = (Label)e.Row.FindControl("lblCol3_CM");
            Total_Col3_CM += Int64.Parse(gv_lblCol3_CM.Text);

            Label gv_lblCol3_CM_App = (Label)e.Row.FindControl("lblCol3_CM_App");
            Total_Col3_CM_App += Double.Parse(gv_lblCol3_CM_App.Text);

            Label gv_lblCol4_CM = (Label)e.Row.FindControl("lblCol4_CM");
            Total_Col4_CM += Int64.Parse(gv_lblCol4_CM.Text);

            Label gv_lblCol4_CM_App = (Label)e.Row.FindControl("lblCol4_CM_App");
            Total_Col4_CM_App += Double.Parse(gv_lblCol4_CM_App.Text);

            Label gv_lblCol5_CM = (Label)e.Row.FindControl("lblCol5_CM");
            Total_Col5_CM += Int64.Parse(gv_lblCol5_CM.Text);

            Label gv_lblCol5_CM_App = (Label)e.Row.FindControl("lblCol5_CM_App");
            Total_Col5_CM_App += Double.Parse(gv_lblCol5_CM_App.Text);

            Label gv_lblCol6_CM = (Label)e.Row.FindControl("lblCol6_CM");
            Total_Col6_CM += Int64.Parse(gv_lblCol6_CM.Text);

            Label gv_lblCol6_CM_App = (Label)e.Row.FindControl("lblCol6_CM_App");
            Total_Col6_CM_App += Double.Parse(gv_lblCol6_CM_App.Text);

            Label gv_lblCol7_CM = (Label)e.Row.FindControl("lblCol7_CM");
            Total_Col7_CM += Int64.Parse(gv_lblCol7_CM.Text);

            Label gv_lblCol7_CM_App = (Label)e.Row.FindControl("lblCol7_CM_App");
            Total_Col7_CM_App += Double.Parse(gv_lblCol7_CM_App.Text);
        }
        if (e.Row.RowType == DataControlRowType.Footer)
        {
            Label gv_lblCol3_footer = (Label)e.Row.FindControl("lblCol3_Footer");
            gv_lblCol3_footer.Text = Total_Col3.ToString();

            Label gv_lblCol4_footer = (Label)e.Row.FindControl("lblCol4_Footer");
            gv_lblCol4_footer.Text = Total_Col4.ToString("0.00");

            Label gv_lblCol5_footer = (Label)e.Row.FindControl("lblCol5_Footer");
            gv_lblCol5_footer.Text = Total_Col5.ToString();

            Label gv_lblCol6_footer = (Label)e.Row.FindControl("lblCol6_Footer");
            gv_lblCol6_footer.Text = Total_Col6.ToString("0.00");

            Label gv_lblCol7_footer = (Label)e.Row.FindControl("lblCol7_Footer");
            gv_lblCol7_footer.Text = Total_Col7.ToString();

            Label gv_lblCol8_footer = (Label)e.Row.FindControl("lblCol8_Footer");
            gv_lblCol8_footer.Text = Total_Col8.ToString("0.00");

            Label gv_lblCol9_footer = (Label)e.Row.FindControl("lblCol9_Footer");
            gv_lblCol9_footer.Text = Total_Col9.ToString();

            Label gv_lblCol10_footer = (Label)e.Row.FindControl("lblCol10_Footer");
            gv_lblCol10_footer.Text = Total_Col10.ToString("0.00");

            Label gv_lblCol11_footer = (Label)e.Row.FindControl("lblCol11_Footer");
            gv_lblCol11_footer.Text = Total_Col11.ToString();

            Label gv_lblCol12_footer = (Label)e.Row.FindControl("lblCol12_Footer");
            gv_lblCol12_footer.Text = Total_Col12.ToString("0.00");

            Label gv_lblCol13_footer = (Label)e.Row.FindControl("lblCol13_Footer");
            gv_lblCol13_footer.Text = Total_Col13.ToString();

            Label gv_lblCol14_footer = (Label)e.Row.FindControl("lblCol14_Footer");
            gv_lblCol14_footer.Text = Total_Col14.ToString("0.00");

            Label gv_lblCol15_footer = (Label)e.Row.FindControl("lblCol15_Footer");
            gv_lblCol15_footer.Text = Total_Col15.ToString();

            Label gv_lblCol16_footer = (Label)e.Row.FindControl("lblCol16_Footer");
            gv_lblCol16_footer.Text = Total_Col16.ToString("0.00");

            Label gv_lblCol1_CM_footer = (Label)e.Row.FindControl("lblCol1_CM_Footer");
            gv_lblCol1_CM_footer.Text = Total_Col1_CM.ToString();

            Label gv_lblCol1_CM_App_footer = (Label)e.Row.FindControl("lblCol1_CM_App_Footer");
            gv_lblCol1_CM_App_footer.Text = Total_Col1_CM_App.ToString("0.00");

            Label gv_lblCol2_CM_footer = (Label)e.Row.FindControl("lblCol2_CM_Footer");
            gv_lblCol2_CM_footer.Text = Total_Col2_CM.ToString();

            Label gv_lblCol2_CM_App_footer = (Label)e.Row.FindControl("lblCol2_CM_App_Footer");
            gv_lblCol2_CM_App_footer.Text = Total_Col2_CM_App.ToString("0.00");

            Label gv_lblCol3_CM_footer = (Label)e.Row.FindControl("lblCol3_CM_Footer");
            gv_lblCol3_CM_footer.Text = Total_Col3_CM.ToString();

            Label gv_lblCol3_CM_App_footer = (Label)e.Row.FindControl("lblCol3_CM_App_Footer");
            gv_lblCol3_CM_App_footer.Text = Total_Col3_CM_App.ToString("0.00");

            Label gv_lblCol4_CM_footer = (Label)e.Row.FindControl("lblCol4_CM_Footer");
            gv_lblCol4_CM_footer.Text = Total_Col4_CM.ToString();

            Label gv_lblCol4_CM_App_footer = (Label)e.Row.FindControl("lblCol4_CM_App_Footer");
            gv_lblCol4_CM_App_footer.Text = Total_Col4_CM_App.ToString("0.00");

            Label gv_lblCol5_CM_footer = (Label)e.Row.FindControl("lblCol5_CM_Footer");
            gv_lblCol5_CM_footer.Text = Total_Col5_CM.ToString();

            Label gv_lblCol5_CM_App_footer = (Label)e.Row.FindControl("lblCol5_CM_App_Footer");
            gv_lblCol5_CM_App_footer.Text = Total_Col5_CM_App.ToString("0.00");

            Label gv_lblCol6_CM_footer = (Label)e.Row.FindControl("lblCol6_CM_Footer");
            gv_lblCol6_CM_footer.Text = Total_Col6_CM.ToString();

            Label gv_lblCol6_CM_App_footer = (Label)e.Row.FindControl("lblCol6_CM_App_Footer");
            gv_lblCol6_CM_App_footer.Text = Total_Col6_CM_App.ToString("0.00");

            Label gv_lblCol7_CM_footer = (Label)e.Row.FindControl("lblCol7_CM_Footer");
            gv_lblCol7_CM_footer.Text = Total_Col7_CM.ToString();

            Label gv_lblCol7_CM_App_footer = (Label)e.Row.FindControl("lblCol7_CM_App_Footer");
            gv_lblCol7_CM_App_footer.Text = Total_Col7_CM_App.ToString("0.00");
        }
    }
}