using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Globalization;
using System.Configuration;

public partial class DashBoard_MIS_Zone : System.Web.UI.Page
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
                    FillHospLoc();
                    FillZone();
                    Fillspcl();
                    getAffHospitals();
                    getProcedureDetails();



                    if (!String.IsNullOrEmpty(Request.QueryString["HospCity"]))
                    {
                        string strHospCity = Request.QueryString["HospCity"].ToString();
                        if (ddlHospCity.Items.FindByValue(strHospCity) != null)
                        {
                            ddlHospCity.ClearSelection();
                            ddlHospCity.Items.FindByValue(strHospCity).Selected = true;
                        }
                    }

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

                    if (!String.IsNullOrEmpty(Request.QueryString["serviceType"]))
                    {
                        string strServiceType = Request.QueryString["serviceType"].ToString();
                        if (ddlServiceType.Items.FindByValue(strServiceType) != null)
                        {
                            ddlServiceType.ClearSelection();
                            ddlServiceType.Items.FindByValue(strServiceType).Selected = true;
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

                    if (!String.IsNullOrEmpty(Request.QueryString["speciality"]))
                    {
                        string strSpeciality = Request.QueryString["speciality"].ToString();
                        if (Ddlspeciality.Items.FindByValue(strSpeciality) != null)
                        {
                            Ddlspeciality.ClearSelection();
                            Ddlspeciality.Items.FindByValue(strSpeciality).Selected = true;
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
        string reportType = "zone";
        string status = Request.QueryString["status"] != null ? Request.QueryString["status"].ToString() : string.Empty;
        string module = ddlModule.SelectedItem.Value;

        string hospCode = DdlProvider.SelectedIndex > 0 ? DdlProvider.SelectedItem.Value.ToString().Trim() : string.Empty;
        string ownerType = ddlOwnerType.SelectedIndex > 0 ? ddlOwnerType.SelectedItem.Text.ToString().Trim() : string.Empty;
        string zone = ddlDistrict.SelectedIndex > 0 ? ddlDistrict.SelectedItem.Text.ToString().Trim() : string.Empty;
        string gender = ddlGender.SelectedIndex > 0 ? ddlGender.SelectedItem.Text.ToString().Trim() : string.Empty;
        string caste = ddlCaste.SelectedIndex > 0 ? ddlCaste.SelectedItem.Text.ToString().Trim() : string.Empty;
        string refNoPrefix = ddlRefNoPrefix.SelectedIndex > 0 ? ddlRefNoPrefix.SelectedItem.Text.Trim() : string.Empty;
        string package = ddlPackage.SelectedIndex > 0 ? ddlPackage.SelectedItem.Text.ToString().Trim() : string.Empty;

        string dateType = ddlDate.SelectedIndex > 0 ? ddlDate.SelectedItem.Value.Trim() : string.Empty;
        string fromDate = txtFromDate.Text.Length == 10 ? txtFromDate.Text.ToString().Trim() : string.Empty;
        string toDate = txtToDate.Text.Length == 10 ? txtToDate.Text.ToString().Trim() : string.Empty;
        string serviceType = ddlServiceType.SelectedIndex > 0 ? ddlServiceType.SelectedItem.Value.Trim() : string.Empty;
        string HospCity = ddlHospCity.SelectedIndex > 0 ? ddlHospCity.SelectedItem.Value.Trim() : string.Empty;
        string speciality = Ddlspeciality.SelectedIndex > 0 ? Ddlspeciality.SelectedItem.Value.Trim() : string.Empty;

        string reportDate = DateTime.Now.AddDays(-1).ToString("dd-MM-yyyy");
        string reportTitle = "Zone wise " + refNoPrefix + "H " + module.ToUpper() + " " + status + " Report as on " + reportDate;
        lblReportTitle.Text = reportTitle;
        if (refNoPrefix.Contains("X"))
        {
            refNoPrefix = "10";
        }
        if (refNoPrefix == "K")
        {
            refNoPrefix = "11";
        }

        if (Validation())
        {
            objReportBAL = new ReportBAL();
            DataTable dt = new DataTable();
          
            dt = objReportBAL.get_MIS_StatusV1(module, reportType, refNoPrefix, dateType, fromDate, toDate, status, zone, hospCode, ownerType, gender, caste, package, serviceType, HospCity, speciality);

            gvReport.DataSource = dt;
            gvReport.DataBind();

            double total = 0;
            double total1 = 0;
            double total2 = 0;
            double total3 = 0;
            double total4 = 0;
            double total5 = 0;


            foreach (DataRow gvr in dt.Rows)
            {
                double sum;
                if (double.TryParse(gvr["Govt_count"].ToString(), out sum))
                {
                    total += sum;
                }
                gvReport.FooterRow.Cells[2].Text = String.Format(new CultureInfo("hi-IN", false), "{0:N0}", Convert.ToDouble(total));

                double sum1;
                if (double.TryParse(gvr["Pvt_count"].ToString(), out sum1))
                {
                    total1 += sum1;
                }
                gvReport.FooterRow.Cells[3].Text = String.Format(new CultureInfo("hi-IN", false), "{0:N0}", Convert.ToDouble(total1));

                double sum2;
                if (double.TryParse(gvr["Govt_amt_count"].ToString(), out sum2))
                {
                    total2 += sum2;
                }
                gvReport.FooterRow.Cells[4].Text = String.Format(new CultureInfo("hi-IN", false), "{0:N0}", Convert.ToDouble(total2));

                double sum3;
                if (double.TryParse(gvr["Pvt_amt_count"].ToString(), out sum3))
                {
                    total3 += sum3;
                }
                gvReport.FooterRow.Cells[5].Text = String.Format(new CultureInfo("hi-IN", false), "{0:N0}", Convert.ToDouble(total3));

                double sum4;
                if (double.TryParse(gvr["Total_Count"].ToString(), out sum4))
                {
                    total4 += sum4;
                }
                gvReport.FooterRow.Cells[6].Text = String.Format(new CultureInfo("hi-IN", false), "{0:N0}", Convert.ToDouble(total4));

                double sum5;
                if (double.TryParse(gvr["Total_Amount"].ToString(), out sum5))
                {
                    total5 += sum5;
                }
                gvReport.FooterRow.Cells[7].Text = String.Format(new CultureInfo("hi-IN", false), "{0:N0}", Convert.ToDouble(total5));

            }

            gvReport.FooterRow.Cells[1].Text = "Grand Total";
            gvReport.FooterRow.Cells[1].Font.Bold = true;
            gvReport.FooterRow.Cells[2].Font.Bold = true;
            gvReport.FooterRow.Cells[3].Font.Bold = true;
            gvReport.FooterRow.Cells[4].Font.Bold = true;
            gvReport.FooterRow.Cells[5].Font.Bold = true;
            gvReport.FooterRow.Cells[1].HorizontalAlign = HorizontalAlign.Right;
            gvReport.FooterRow.Cells[2].HorizontalAlign = HorizontalAlign.Right;
            gvReport.FooterRow.Cells[3].HorizontalAlign = HorizontalAlign.Right;
            gvReport.FooterRow.Cells[4].HorizontalAlign = HorizontalAlign.Right;
            gvReport.FooterRow.Cells[5].HorizontalAlign = HorizontalAlign.Right;

            ViewState["Exceldt"] = dt;

            //double total = 0;
            //double total1 = 0;
            //foreach (DataRow gvr in dt.Rows)
            //{
            //    double sum;
            //    if (double.TryParse(gvr["cnt"].ToString(), out sum))
            //    {
            //        total += sum;
            //    }
            //    gvReport.FooterRow.Cells[2].Text = String.Format(new CultureInfo("hi-IN", false), "{0:N0}", Convert.ToDouble(total));

            //    double sum1;
            //    if (double.TryParse(gvr["APPROVED_AMOUNT"].ToString(), out sum1))
            //    {
            //        total1 += sum1;
            //    }
            //    gvReport.FooterRow.Cells[3].Text = String.Format(new CultureInfo("hi-IN", false), "{0:N0}", Convert.ToDouble(total1));

            //}

            //gvReport.FooterRow.Cells[1].Text = "Grand Total";
            //gvReport.FooterRow.Cells[1].Font.Bold = true;
            //gvReport.FooterRow.Cells[2].Font.Bold = true;
            //gvReport.FooterRow.Cells[3].Font.Bold = true;
            //gvReport.FooterRow.Cells[1].HorizontalAlign = HorizontalAlign.Right;
            //gvReport.FooterRow.Cells[2].HorizontalAlign = HorizontalAlign.Right;
            //gvReport.FooterRow.Cells[3].HorizontalAlign = HorizontalAlign.Right;

            //ViewState["Exceldt"] = dt;
        }
    }


    private void FillHospLoc()
    {
        ZoneBAL objZoneBAL = new ZoneBAL();
        DataTable zonedt = null;

        try
        {
            ddlHospCity.Items.Clear();
            string payercode = "T_18193";
            if (Cache["AffZone"] == null)
            {
                objZoneBAL.GetAffZone();
            }
            zonedt = new DataTable();
            zonedt = (DataTable)Cache["AffZone"];
            int i = 0;
            ddlHospCity.Items.Insert(i, "Select Hosp. Loc.");
            ddlHospCity.Items[i].Value = "0";

            foreach (DataRow row in zonedt.Rows)
            {
                if (row["PAYERCODE"].ToString().Equals(payercode))
                {
                    string[] Zonename = row["ZONENAME"].ToString().Split('|');
                    for (i = 0; i < Zonename.Length; i++)
                    {
                        Array.Sort(Zonename);
                        ddlHospCity.Items.Insert(i + 1, Zonename[i]);
                        ddlHospCity.Items[i + 1].Value = Zonename[i];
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

    public void Fillspcl()
    {
        string entitycode = "";
        string entitytype = "";
        string keyEntityCodeCache1 = "";
        DataTable getAffspclpDT = null;

        try
        {
            entitycode = Convert.ToString(Session["entitycode"]);
            entitytype = Convert.ToString(Session["entitytype"]);

            keyEntityCodeCache1 = entitycode + "_spcl";
            getAffspclpDT = new DataTable();
            if (Cache[keyEntityCodeCache1] == null)
            {
                getAffspclpDT = new NewEntityBAL().GetAffspcl(entitycode);
                Cache.Insert(keyEntityCodeCache1, getAffspclpDT, null, DateTime.MaxValue, TimeSpan.FromDays(1));
            }
            getAffspclpDT = (DataTable)Cache[keyEntityCodeCache1];
            Ddlspeciality.DataSource = getAffspclpDT;
            Ddlspeciality.DataTextField = Convert.ToString(getAffspclpDT.Columns[0]);
            Ddlspeciality.DataValueField = Convert.ToString(getAffspclpDT.Columns[0]);
            Ddlspeciality.DataBind();
            Ddlspeciality.Items.Insert(0, "Select Speciality");
        }
        catch (Exception ex)
        {

        }
        finally
        {
            //if (getAffspclpDT != null) getAffspclpDT.Dispose();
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

            string hospCode = DdlProvider.SelectedIndex > 0 ? DdlProvider.SelectedItem.Value.ToString().Trim() : string.Empty;
            string ownerType = ddlOwnerType.SelectedIndex > 0 ? ddlOwnerType.SelectedItem.Text.ToString().Trim() : string.Empty;
            string gender = ddlGender.SelectedIndex > 0 ? ddlGender.SelectedItem.Text.ToString().Trim() : string.Empty;
            string caste = ddlCaste.SelectedIndex > 0 ? ddlCaste.SelectedItem.Text.ToString().Trim() : string.Empty;
            string refNoPrefix = ddlRefNoPrefix.SelectedIndex > 0 ? ddlRefNoPrefix.SelectedItem.Text.Trim() : string.Empty;
            string package = ddlPackage.SelectedIndex > 0 ? ddlPackage.SelectedItem.Text.ToString().Trim() : string.Empty;

            string dateType = ddlDate.SelectedIndex > 0 ? ddlDate.SelectedItem.Value.Trim() : string.Empty;
            string fromDate = txtFromDate.Text.Length == 10 ? txtFromDate.Text.ToString().Trim() : string.Empty;
            string toDate = txtToDate.Text.Length == 10 ? txtToDate.Text.ToString().Trim() : string.Empty;
            string serviceType = ddlServiceType.SelectedIndex > 0 ? ddlServiceType.SelectedItem.Value.Trim() : string.Empty;
            string HospCity = ddlHospCity.SelectedIndex > 0 ? ddlHospCity.SelectedItem.Value.Trim() : string.Empty;
            string speciality = Ddlspeciality.SelectedIndex > 0 ? Ddlspeciality.SelectedItem.Value.Trim() : string.Empty;

            string reportType = ddlNextReportType.SelectedItem.Value.Trim();
            string pageUrl = "MIS_Status.aspx";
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


            HyperLink hplink = (HyperLink)e.Row.Cells[7].Controls[0];
            Object ob_value = DataBinder.Eval(e.Row.DataItem, "Zone");
            string zone = ob_value.ToString();

            pageUrl += "?module=" + module + "&reportType=" + reportType + "&refNoPrefix=" + refNoPrefix + "&dateType=" + dateType + "&fromDate=" + fromDate + "&toDate=" + toDate + "&status=" + status + "&zone=" + zone + "&hospCode=" + hospCode + "&ownerType=" + ownerType + "&gender=" + gender + "&caste=" + caste + "&package=" + package + "&serviceType=" + serviceType + "&HospCity=" + HospCity + "&speciality=" + speciality;
            hplink.NavigateUrl = pageUrl;
        }
    }

    protected void btnBack_Click(object sender, EventArgs e)
    {
        try
        {
            string status = Request.QueryString["status"] != null ? Request.QueryString["status"].ToString() : string.Empty;
            string module = ddlModule.SelectedItem.Value;

            string hospCode = DdlProvider.SelectedIndex > 0 ? DdlProvider.SelectedItem.Value.ToString().Trim() : string.Empty;
            string ownerType = ddlOwnerType.SelectedIndex > 0 ? ddlOwnerType.SelectedItem.Text.ToString().Trim() : string.Empty;
            string gender = ddlGender.SelectedIndex > 0 ? ddlGender.SelectedItem.Text.ToString().Trim() : string.Empty;
            string caste = ddlCaste.SelectedIndex > 0 ? ddlCaste.SelectedItem.Text.ToString().Trim() : string.Empty;
            string refNoPrefix = ddlRefNoPrefix.SelectedIndex > 0 ? ddlRefNoPrefix.SelectedItem.Text.Trim() : string.Empty;
            string package = ddlPackage.SelectedIndex > 0 ? ddlPackage.SelectedItem.Text.ToString().Trim() : string.Empty;

            string dateType = ddlDate.SelectedIndex > 0 ? ddlDate.SelectedItem.Value.Trim() : string.Empty;
            string fromDate = txtFromDate.Text.Length == 10 ? txtFromDate.Text.ToString().Trim() : string.Empty;
            string toDate = txtToDate.Text.Length == 10 ? txtToDate.Text.ToString().Trim() : string.Empty;
            string serviceType = ddlServiceType.SelectedIndex > 0 ? ddlServiceType.SelectedItem.Value.Trim() : string.Empty;
            string HospCity = ddlHospCity.SelectedIndex > 0 ? ddlHospCity.SelectedItem.Value.Trim() : string.Empty;
            string zone = !String.IsNullOrEmpty(Request.QueryString["zone"]) ? Request.QueryString["zone"].ToString() : string.Empty;
            string speciality = Ddlspeciality.SelectedIndex > 0 ? Ddlspeciality.SelectedItem.Value.Trim() : string.Empty;

            string reportType = ddlNextReportType.SelectedItem.Value.Trim();
            string pageUrl = "MIS_Status.aspx";

            pageUrl += "?module=" + module + "&reportType=" + reportType + "&refNoPrefix=" + refNoPrefix + "&dateType=" + dateType + "&fromDate=" + fromDate + "&toDate=" + toDate + "&status=" + status + "&zone=" + zone + "&hospCode=" + hospCode + "&ownerType=" + ownerType + "&gender=" + gender + "&caste=" + caste + "&package=" + package + "&serviceType=" + serviceType + "&HospCity=" + HospCity + "&speciality=" + speciality;

            Response.Redirect(pageUrl);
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

    protected void btnClear_Click(object sender, EventArgs e)
    {
        try
        {
            ddlHospCity.SelectedIndex = -1;
            ddlDistrict.SelectedIndex = -1;
            ddlRefNoPrefix.SelectedIndex = -1;
            DdlProvider.SelectedIndex = -1;
            ddlOwnerType.SelectedIndex = -1;
            Ddlspeciality.SelectedIndex = -1;
            ddlServiceType.SelectedIndex = -1;
            ddlCaste.SelectedIndex = -1;
            ddlGender.SelectedIndex = -1;
            ddlPackage.SelectedIndex = -1;
            ddlModule.SelectedIndex = -1;
            ddlNextReportType.SelectedIndex = -1;
            ddlDate.SelectedIndex = -1;
            getReport();
        }
        catch (HttpException ex)
        {
            LblMessage.Text = Err_Text;
            appErr.Err_Log_Write("btnClear_Click ->  " + ex.ToString() + " There seems to be an HttpException. Please inform the IT Team!!");
        }
    }
}