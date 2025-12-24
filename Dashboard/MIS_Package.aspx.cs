using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Globalization;
using System.Configuration;

public partial class DashBoard_MIS_Package : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    ReportBAL objReportBAL = null;
    EntityMemberDistrictBAL objEntityMemberDistrictDAL = null;
    string AutoRefreshDuration = Convert.ToString(ConfigurationManager.AppSettings["AutoRefreshDuration"]);
    HelperBAL objHelperBAL = null;
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    private int Total_Col3 = 0;
    private double Total_Col4 = 0;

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
                if (!Session["userRole"].ToString().Equals("DashBoard Viewer"))
                {
                    Response.Redirect("~/UserManagement/Logout.aspx");
                }

                if (!IsPostBack)
                {
                    ddlOwnerType.Items.AddRange(new ReportBAL().getOWnerType());
                    ddlCaste.Items.AddRange(new ReportBAL().GetCaste());
                    ddlGender.Items.AddRange(new ReportBAL().getGender());
                    ddlRefNoPrefix.Items.AddRange(new ReportBAL().getRefNoPrefix());
                    FillZone();
                    getAffHospitals();
                    getProcedureDetails();

                    if (!String.IsNullOrEmpty(Request.QueryString["module"]))
                    {
                        string strModule = Request.QueryString["module"].ToString();
                        if (ddlModule.Items.FindByValue(strModule) != null)
                        {
                            ddlModule.ClearSelection();
                            ddlModule.Items.FindByValue(strModule).Selected = true;
                        }
                    }

                    if (!String.IsNullOrEmpty(Request.QueryString["refNoPrefix"]))
                    {
                        string refPrefix = Request.QueryString["refNoPrefix"].ToString();
                        if (ddlRefNoPrefix.Items.FindByText(refPrefix) != null)
                        {
                            ddlRefNoPrefix.ClearSelection();
                            ddlRefNoPrefix.Items.FindByText(refPrefix).Selected = true;
                        }
                    }
                    //else
                    //{
                    //    MasterTypeBAL objMasterTypeBAL = new MasterTypeBAL();
                    //    string refnoprefix = objMasterTypeBAL.GetMasterTypeDataSet("POLYN", Session["entitycode"].ToString());
                    //    if (ddlRefNoPrefix.Items.FindByText(refnoprefix) != null)
                    //    {
                    //        ddlRefNoPrefix.ClearSelection();
                    //        ddlRefNoPrefix.Items.FindByText(refnoprefix).Selected = true;
                    //    }
                    //}
                   

                    if (!String.IsNullOrEmpty(Request.QueryString["zone"]))
                    {
                        string strZone = Request.QueryString["zone"].ToString();
                        if (ddlDistrict.Items.FindByValue(strZone) != null)
                        {
                            ddlDistrict.ClearSelection();
                            ddlDistrict.Items.FindByValue(strZone).Selected = true;
                        }
                    }

                    if (!String.IsNullOrEmpty(Request.QueryString["hospCode"]))
                    {
                        string strHosp = Request.QueryString["hospCode"].ToString();
                        if (DdlProvider.Items.FindByValue(strHosp) != null)
                        {
                            DdlProvider.ClearSelection();
                            DdlProvider.Items.FindByValue(strHosp).Selected = true;
                        }
                    }

                    if (!String.IsNullOrEmpty(Request.QueryString["ownerType"]))
                    {
                        string strOwnerType = Request.QueryString["ownerType"].ToString();
                        if (ddlOwnerType.Items.FindByValue(strOwnerType) != null)
                        {
                            ddlOwnerType.ClearSelection();
                            ddlOwnerType.Items.FindByValue(strOwnerType).Selected = true;
                        }
                    }

                    if (!String.IsNullOrEmpty(Request.QueryString["gender"]))
                    {
                        string strGender = Request.QueryString["gender"].ToString();
                        if (ddlGender.Items.FindByValue(strGender) != null)
                        {
                            ddlGender.ClearSelection();
                            ddlGender.Items.FindByValue(strGender).Selected = true;
                        }
                    }

                    if (!String.IsNullOrEmpty(Request.QueryString["caste"]))
                    {
                        string strCaste = Request.QueryString["caste"].ToString();
                        if (ddlCaste.Items.FindByValue(strCaste) != null)
                        {
                            ddlCaste.ClearSelection();
                            ddlCaste.Items.FindByValue(strCaste).Selected = true;
                        }
                    }

                    if (!String.IsNullOrEmpty(Request.QueryString["package"]))
                    {
                        string strPackage = Request.QueryString["package"].ToString();
                        if (ddlPackage.Items.FindByText(strPackage) != null)
                        {
                            ddlPackage.ClearSelection();
                            ddlPackage.Items.FindByText(strPackage).Selected = true;
                        }
                    }

                    if (!String.IsNullOrEmpty(Request.QueryString["dateType"]))
                    {
                        string strDate = Request.QueryString["dateType"].ToString();
                        if (ddlDate.Items.FindByValue(strDate) != null)
                        {
                            ddlDate.ClearSelection();
                            ddlDate.Items.FindByValue(strDate).Selected = true;
                        }
                    }

                    if (!String.IsNullOrEmpty(Request.QueryString["fromDate"]) && !String.IsNullOrEmpty(Request.QueryString["toDate"]))
                    {
                        txtFromDate.Text = Request.QueryString["fromDate"].ToString();
                        txtToDate.Text = Request.QueryString["toDate"].ToString();
                    }

                    getReport();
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
        string reportType = "package";
        string status = Request.QueryString["status"] != null ? Request.QueryString["status"].ToString() : string.Empty;
        string module = ddlModule.SelectedItem.Value;

        string hospCode = DdlProvider.SelectedIndex >0 ? DdlProvider.SelectedItem.Value.ToString().Trim() : string.Empty;
        string ownerType = ddlOwnerType.SelectedIndex > 0 ? ddlOwnerType.SelectedItem.Text.ToString().Trim() : string.Empty;
        string zone = ddlDistrict.SelectedIndex > 0 ? ddlDistrict.SelectedItem.Text.ToString().Trim() : string.Empty;
        string gender = ddlGender.SelectedIndex > 0 ? ddlGender.SelectedItem.Text.ToString().Trim() : string.Empty;
        string caste = ddlCaste.SelectedIndex > 0 ? ddlCaste.SelectedItem.Text.ToString().Trim() : string.Empty;
        string refNoPrefix = ddlRefNoPrefix.SelectedIndex > 0 ? ddlRefNoPrefix.SelectedItem.Text.Trim() : string.Empty;
        string package = ddlPackage.SelectedIndex > 0 ? ddlPackage.SelectedItem.Text.ToString().Trim() : string.Empty;

        string dateType = ddlDate.SelectedIndex > 0 ? ddlDate.SelectedItem.Value.Trim() : string.Empty;
        string fromDate = txtFromDate.Text.Length == 10 ? txtFromDate.Text.ToString().Trim() : string.Empty;
        string toDate = txtToDate.Text.Length == 10 ? txtToDate.Text.ToString().Trim() : string.Empty;

        if (Validation())
        {
            objReportBAL = new ReportBAL();
            DataTable dt = new DataTable();
            dt = objReportBAL.get_MIS_Status(module, reportType, refNoPrefix, dateType, fromDate, toDate, status, zone, hospCode, ownerType, gender, caste, package,"");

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
                        Array.Sort(Zonename);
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

    private void getProcedureDetails()
    {
        PackageICD10MappingBAL pkgBAL = null;
        System.Data.DataTable dt = new System.Data.DataTable();
        try
        {
            string payercode = Session["entitycode"].ToString();
            string cachekey = payercode + "_PackageCodes";
            if (HttpRuntime.Cache[cachekey] == null)
            {
                pkgBAL = new PackageICD10MappingBAL();
                pkgBAL.GetCPTorPackagecode(payercode);
            }
            dt = (DataTable)HttpRuntime.Cache[cachekey];


            ddlPackage.DataSource = dt;
            ddlPackage.DataTextField = Convert.ToString(dt.Columns[1]);
            ddlPackage.DataValueField = Convert.ToString(dt.Columns[0]);
            ddlPackage.DataBind();
            ddlPackage.Items.Insert(0, "All");
            ddlPackage.Items[0].Value = "0";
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
            if (dt != null)
                dt.Dispose();
            pkgBAL = null;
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
            string status = Request.QueryString["status"] != null ? Request.QueryString["status"].ToString() : string.Empty;
            string module = ddlModule.SelectedItem.Value;

            string zone = ddlDistrict.SelectedIndex > 0 ? ddlDistrict.SelectedItem.Value.ToString().Trim() : string.Empty;
            string hospCode = DdlProvider.SelectedIndex > 0 ? DdlProvider.SelectedItem.Value.ToString().Trim() : string.Empty;
            string ownerType = ddlOwnerType.SelectedIndex > 0 ? ddlOwnerType.SelectedItem.Text.ToString().Trim() : string.Empty;
            string gender = ddlGender.SelectedIndex > 0 ? ddlGender.SelectedItem.Text.ToString().Trim() : string.Empty;
            string caste = ddlCaste.SelectedIndex > 0 ? ddlCaste.SelectedItem.Text.ToString().Trim() : string.Empty;
            string refNoPrefix = ddlRefNoPrefix.SelectedIndex > 0 ? ddlRefNoPrefix.SelectedItem.Text.Trim() : string.Empty;

            string dateType = ddlDate.SelectedIndex > 0 ? ddlDate.SelectedItem.Value.Trim() : string.Empty;
            string fromDate = txtFromDate.Text.Length == 10 ? txtFromDate.Text.ToString().Trim() : string.Empty;
            string toDate = txtToDate.Text.Length == 10 ? txtToDate.Text.ToString().Trim() : string.Empty;

            string reportType = ddlNextReportType.SelectedItem.Value.Trim();
            string pageUrl = "MIS_Package.aspx";
            if (reportType == "zone")
            {
                pageUrl = "MIS_Zone.aspx";
            }
            else if (reportType == "hospital")
            {
                pageUrl = "MIS_Hospital.aspx";
            }
            else if (reportType == "package")
            {
                pageUrl = "MIS_Package.aspx";
            }
            else if (reportType == "case")
            {
                pageUrl = "MIS_Cases.aspx";
            }

            HyperLink hplink = (HyperLink)e.Row.Cells[2].Controls[0];   
            Object ob_value = DataBinder.Eval(e.Row.DataItem, "PACKAGE_PRO");
            string package = ob_value.ToString();

            pageUrl += "?module=" + module + "&reportType=" + reportType + "&refNoPrefix=" + refNoPrefix + "&dateType=" + dateType + "&fromDate=" + fromDate + "&toDate=" + toDate + "&status=" + status + "&zone=" + zone + "&hospCode=" + hospCode + "&ownerType=" + ownerType + "&gender=" + gender + "&caste=" + caste + "&package=" + package;
            hplink.NavigateUrl = pageUrl;
        }       
    }
  
}