using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Globalization;
using System.Configuration;
using System.Text;

public partial class DashBoard_StatusWise_Count : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    ReportBAL objReportBAL = null;
    EntityMemberDistrictBAL objEntityMemberDistrictDAL = null;
    string AutoRefreshDuration = Convert.ToString(ConfigurationManager.AppSettings["AutoRefreshDuration"]);
    HelperBAL objHelperBAL = null;
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    #endregion

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {

            //Response.AppendHeader("Refresh", AutoRefreshDuration);
            //if (Session["userid"] == null)
            //{
            //    Response.Redirect("~/hConnect/LoginPPN.aspx");
            //}
            //else
            {
                //if (!(Session["userRole"].ToString().Equals("DashBoard Viewer") ||  Session["userRole"].ToString().Equals("Master Viewer")))
                //{
                //    Response.Redirect("~/UserManagement/Logout.aspx");
                //}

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
                    FillHospLoc();
                    FillZone();
                    getAffHospitals();
                    Fillspcl();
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

    private void getReport()
    {
        string hospCode = DdlProvider.SelectedIndex > 0 ? DdlProvider.SelectedItem.Value.ToString().Trim() : string.Empty;
        string ownerType = ddlOwnerType.SelectedIndex > 0 ? ddlOwnerType.SelectedItem.Text.ToString().Trim() : string.Empty;
        string zone = ddlDistrict.SelectedIndex > 0 ? ddlDistrict.SelectedItem.Text.ToString().Trim() : string.Empty;
        string gender = ddlGender.SelectedIndex > 0 ? ddlGender.SelectedItem.Text.ToString().Trim() : string.Empty;
        string caste = ddlCaste.SelectedIndex > 0 ? ddlCaste.SelectedItem.Text.ToString().Trim() : string.Empty;
        string refNoPrefix = ddlRefNoPrefix.SelectedIndex > 0 ? ddlRefNoPrefix.SelectedItem.Text.Trim() : string.Empty;
        string serviceType = ddlServiceType.SelectedIndex > 0 ? ddlServiceType.SelectedItem.Value.Trim() : string.Empty;
        string HospCity = ddlHospCity.SelectedIndex > 0 ? ddlHospCity.SelectedItem.Value.Trim() : string.Empty;
        string speciality = Ddlspeciality.SelectedIndex > 0 ? Ddlspeciality.SelectedItem.Value.Trim() : string.Empty;

        string ageYears = string.Empty;
        string ageFrom = "0";
        string ageTo = "0";

        if (ddlAge.SelectedItem.Value.ToLower().Equals("all"))
        {
            ageYears = string.Empty;
            ageFrom = "0";
            ageTo = "0";
        }
        else
        {
            string[] age = ddlAge.SelectedItem.Value.Split('-');
            if (age.Length == 2)
            {
                ageYears = "Years";
                ageFrom = age[0];
                ageTo = age[0];
            }
        }

        objReportBAL = new ReportBAL();
        DataTable dt = new DataTable();
        if (refNoPrefix == "X")
        {
            refNoPrefix = "10";
        }
        if (refNoPrefix == "K")
        {
            refNoPrefix = "11";
        }
        dt = objReportBAL.getStatusWisePreauth(refNoPrefix, ownerType, hospCode, zone, gender, caste, ageYears, Convert.ToInt32(ageFrom), Convert.ToInt32(ageTo), serviceType, HospCity, speciality);
        if (dt.Rows.Count > 0)
        {
            //DataView dv = new DataView(dt);
            //dv.RowFilter = "Status = 'Submitted'";
            //if (dv.ToTable().Rows.Count > 0)
            //{
            //    lblPreauth_SubmitCnt.Text = dv.ToTable().Rows[0]["TotalNoOfCases"].ToString();
            //}

            lblPreauth_SubmitCnt.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[0]["TotalNoOfCases"].ToString()));

            //dv.RowFilter = "Status = 'Approved'";
            //if (dv.ToTable().Rows.Count > 0)
            //{
            //    lblPreauth_ApprovedCnt.Text = dv.ToTable().Rows[0]["TotalNoOfCases"].ToString();
            //    lblPreauth_ApprovedAmount.Text = dv.ToTable().Rows[0]["TotalAmount"].ToString();
            //    lblClaims_PreauthAppCnt.Text = dv.ToTable().Rows[0]["TotalNoOfCases"].ToString();
            //    lblClaims_PreauthAppAmt.Text = dv.ToTable().Rows[0]["TotalAmount"].ToString();
            //}

            lblPreauth_ApprovedCnt.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[2]["TotalNoOfCases"].ToString()));
            lblPreauth_ApprovedAmount.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[2]["TotalAmount"].ToString()));
            lblClaims_PreauthAppCnt.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[2]["TotalNoOfCases"].ToString()));
            lblClaims_PreauthAppAmt.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[2]["TotalAmount"].ToString()));

            //dv.RowFilter = "Status = 'Approved_G'";
            //if (dv.ToTable().Rows.Count > 0)
            //{
            //    lblPreauth_Approved_Govt_Cnt.Text = dv.ToTable().Rows[0]["TotalNoOfCases"].ToString();
            //    lblPreauth_Approved_Govt_Amount.Text = dv.ToTable().Rows[0]["TotalAmount"].ToString();
            //}

            lblPreauth_Approved_Govt_Cnt.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[9]["TotalNoOfCases"].ToString()));
            lblPreauth_Approved_Govt_Amount.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[9]["TotalAmount"].ToString()));

            //dv.RowFilter = "Status = 'Cancelled'";
            //if (dv.ToTable().Rows.Count > 0)
            //{
            //    lblPreauth_CancelledCnt.Text = dv.ToTable().Rows[0]["TotalNoOfCases"].ToString();
            //}
            lblPreauth_CancelledCnt.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[7]["TotalNoOfCases"].ToString()));

            //dv.RowFilter = "Status = 'Denied'";
            //if (dv.ToTable().Rows.Count > 0)
            //{
            //    lblPreauth_DeniedCnt.Text = dv.ToTable().Rows[0]["TotalNoOfCases"].ToString();
            //}

            lblPreauth_DeniedCnt.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[3]["TotalNoOfCases"].ToString()));

            //dv.RowFilter = "Status = 'Need More Info'";
            //if (dv.ToTable().Rows.Count > 0)
            //{
            //    lblPreauth_NeedMoreInfoCnt.Text = dv.ToTable().Rows[0]["TotalNoOfCases"].ToString();
            //}

            lblPreauth_NeedMoreInfoCnt.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[1]["TotalNoOfCases"].ToString()));

            //dv.RowFilter = "Status = 'Process'";
            //if (dv.ToTable().Rows.Count > 0)
            //{
            //    lblPreauth_ProcessCnt.Text = dv.ToTable().Rows[0]["TotalNoOfCases"].ToString();
            //}

            lblPreauth_ProcessCnt.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[8]["TotalNoOfCases"].ToString()));
        }


        DataTable dtC = new DataTable();
        dtC = objReportBAL.getStatusWiseClaims(refNoPrefix, ownerType, hospCode, zone, gender, caste, ageYears, Convert.ToInt32(ageFrom), Convert.ToInt32(ageTo), speciality);
        if (dtC.Rows.Count > 0)
        {
            //DataView dv = new DataView(dtC);
            //dv.RowFilter = "Status = 'Submitted'";
            //if (dv.ToTable().Rows.Count > 0)
            //{
            //    lblClaims_ReceivedCnt.Text = dv.ToTable().Rows[0]["TotalNoOfCases"].ToString();
            //    lblClaims_ReceivedAmt.Text = dv.ToTable().Rows[0]["TotalAmount"].ToString();
            //}

            lblClaims_ReceivedCnt.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["TotalNoOfCases"].ToString()));
            lblClaims_ReceivedAmt.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["TotalAmount"].ToString()));

            //dv.RowFilter = "Status = 'Approved'";
            //if (dv.ToTable().Rows.Count > 0)
            //{
            //    lblClaims_AppCnt.Text = dv.ToTable().Rows[0]["TotalNoOfCases"].ToString();
            //    lblClaims_AppAmt.Text = dv.ToTable().Rows[0]["TotalAmount"].ToString();
            //}
            lblClaims_AppCnt.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[3]["TotalNoOfCases"].ToString()));
            lblClaims_AppAmt.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[3]["TotalAmount"].ToString()));

            //dv.RowFilter = "Status = 'Approved_G'";
            //if (dv.ToTable().Rows.Count > 0)
            //{
            //    lblClaims_App_Govt_Cnt.Text = dv.ToTable().Rows[0]["TotalNoOfCases"].ToString();
            //    lblClaims_App_Govt_Amt.Text = dv.ToTable().Rows[0]["TotalAmount"].ToString();
            //}
            lblClaims_App_Govt_Cnt.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[5]["TotalNoOfCases"].ToString()));
            lblClaims_App_Govt_Amt.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[5]["TotalAmount"].ToString()));

            //dv.RowFilter = "Status = 'Denied'";
            //if (dv.ToTable().Rows.Count > 0)
            //{
            //    lblClaims_DeniedCnt.Text = dv.ToTable().Rows[0]["TotalNoOfCases"].ToString();
            //}
            lblClaims_DeniedCnt.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[2]["TotalNoOfCases"].ToString()));

            //dv.RowFilter = "Status = 'Process'";
            //if (dv.ToTable().Rows.Count > 0)
            //{
            //    lblClaims_ProcessCnt.Text = dv.ToTable().Rows[0]["TotalNoOfCases"].ToString();
            //}
            lblClaims_ProcessCnt.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[4]["TotalNoOfCases"].ToString()));

            //dv.RowFilter = "Status = 'Need More Info'";
            //if (dv.ToTable().Rows.Count > 0)
            //{
            //    lblClaims_NeedMoreInforCnt.Text = dv.ToTable().Rows[0]["TotalNoOfCases"].ToString();
            //}
            lblClaims_NeedMoreInforCnt.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[1]["TotalNoOfCases"].ToString()));

            //dv.RowFilter = "Status = 'Paid'";
            //if (dv.ToTable().Rows.Count > 0)
            //{
            //    lblClaims_PaidCnt.Text = dv.ToTable().Rows[0]["TotalNoOfCases"].ToString();
            //    lblClaims_PaidAmt.Text = dv.ToTable().Rows[0]["TotalAmount"].ToString();
            //}
            lblClaims_PaidCnt.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[6]["TotalNoOfCases"].ToString()));
            lblClaims_PaidAmt.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[6]["TotalAmount"].ToString()));
        }

        ViewState["Exceldt"] = "mis";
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
            int i = 0;
            Ddlspeciality.Items.Insert(0, "Select Speciality");
            Ddlspeciality.Items[i].Value = "0";
        }
        catch (Exception ex)
        {

        }
        finally
        {
            //if (getAffspclpDT != null) getAffspclpDT.Dispose();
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
                //objHelperBAL = new HelperBAL();
                string strBody = DataTable2ExcelString();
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

    public string DataTable2ExcelString()
    {
        StringBuilder sbTop = new StringBuilder();
        sbTop.Append("<html xmlns:o=\"urn:schemas-microsoft-com:office:office\" xmlns:x=\"urn:schemas-microsoft-com:office:excel\" ");//excel sheet line
        sbTop.Append("<xml><x:ExcelWorkbook><x:ExcelWorksheets><x:ExcelWorksheet><x:Name>" + "Status Report" + "</x:Name><x:WorksheetOptions>");
        sbTop.Append("<x:ProtectStructure>False</x:ProtectStructure><x:ProtectWindows>False</x:ProtectWindows></x:ExcelWorkbook></xml>");
        sbTop.Append("<![endif]--></head><body><table>");
        string bottom = "</table></body></html>";
        StringBuilder sb = new StringBuilder();

        sb.Append("<tr style='font-weight:bold'>");
        sb.Append("<td colspan='4'  align ='center' style='font-size:20px'>" + "Preauth Status Report" + "</td>");
        sb.Append("</tr>");

        sb.Append("<tr style='font-weight:bold'>");
        sb.Append("<td style='width:50px'>" + "S.No" + "</td>");
        sb.Append("<td>" + "Activity" + "</td>");
        sb.Append("<td>" + "Status" + "</td>");
        sb.Append("<td style='width:100px'>" + "Cumulative Total" + "</td>");
        sb.Append("</tr>");


        sb.Append("<tr>");
        sb.Append("<td>" + "1" + "</td>");
        sb.Append("<td>" + "Total No. of Preauth. Sought for" + "</td>");
        sb.Append("<td>" + "" + "</td>");
        sb.Append("<td>" + lblPreauth_SubmitCnt.Text + "</td>");
        sb.Append("</tr>");

        sb.Append("<tr>");
        sb.Append("<td rowspan='2'>" + "2" + "</td>");
        sb.Append("<td  rowspan='2'>" + "Pre-Authorisation provided CMCHIS" + "</td>");
        sb.Append("<td>" + "No. of Approved" + "</td>");
        sb.Append("<td>" + lblPreauth_ApprovedCnt.Text + "</td>");
        sb.Append("</tr>");

        sb.Append("<tr>");
        sb.Append("<td>" + "Amount Approved in Rs." + "</td>");
        sb.Append("<td>" + lblPreauth_ApprovedAmount.Text + "</td>");
        sb.Append("</tr>");

        sb.Append("<tr>");
        sb.Append("<td rowspan='2'>" + "3" + "</td>");
        sb.Append("<td  rowspan='2'>" + "Pre-Authorisation provided Government" + "</td>");
        sb.Append("<td>" + "No. of Approved" + "</td>");
        sb.Append("<td>" + lblPreauth_Approved_Govt_Cnt.Text + "</td>");
        sb.Append("</tr>");

        sb.Append("<tr>");
        sb.Append("<td>" + "Amount Approved in Rs." + "</td>");
        sb.Append("<td>" + lblPreauth_Approved_Govt_Amount.Text + "</td>");
        sb.Append("</tr>");

        sb.Append("<tr>");
        sb.Append("<td>" + "4" + "</td>");
        sb.Append("<td>" + "Cancelled" + "</td>");
        sb.Append("<td>" + "" + "</td>");
        sb.Append("<td>" + lblPreauth_CancelledCnt.Text + "</td>");
        sb.Append("</tr>");

        sb.Append("<tr>");
        sb.Append("<td rowspan='3'>" + "5" + "</td>");
        sb.Append("<td  rowspan='3'>" + "Process Pending" + "</td>");
        sb.Append("<td>" + "DENIED" + "</td>");
        sb.Append("<td>" + lblPreauth_DeniedCnt.Text + "</td>");
        sb.Append("</tr>");

        sb.Append("<tr>");
        sb.Append("<td>" + "NEED MORE INFO" + "</td>");
        sb.Append("<td>" + lblPreauth_NeedMoreInfoCnt.Text + "</td>");
        sb.Append("</tr>");

        sb.Append("<tr>");
        sb.Append("<td>" + "PROCESS" + "</td>");
        sb.Append("<td>" + lblPreauth_ProcessCnt.Text + "</td>");
        sb.Append("</tr>");

        /////////////////////////
        sb.Append("<tr style='font-weight:bold'>");
        sb.Append("<td colspan='11'>" + "" + "</td>");
        sb.Append("</tr>");
        sb.Append("<tr style='font-weight:bold'>");
        sb.Append("<td colspan='11'>" + "" + "</td>");
        sb.Append("</tr>");
        /////////////////////////

        //claims
        sb.Append("<tr style='font-weight:bold'>");
        sb.Append("<td colspan='4' align ='center' style='font-size:20px'>" + "Claims Status Report" + "</td>");
        sb.Append("</tr>");

        sb.Append("<tr style='font-weight:bold'>");
        sb.Append("<td style='width:50px'>" + "S.No" + "</td>");
        sb.Append("<td>" + "Activity" + "</td>");
        sb.Append("<td>" + "Status" + "</td>");
        sb.Append("<td style='width:100px'>" + "Cumulative Total" + "</td>");
        sb.Append("</tr>");

        sb.Append("<tr>");
        sb.Append("<td rowspan='2'>" + "1" + "</td>");
        sb.Append("<td rowspan='2'>" + "Pre-Auth / Approved" + "</td>");
        sb.Append("<td>" + "Nos." + "</td>");
        sb.Append("<td>" + lblClaims_PreauthAppCnt.Text + "</td>");
        sb.Append("</tr>");

        sb.Append("<tr>");
        sb.Append("<td>" + "Amt." + "</td>");
        sb.Append("<td>" + lblClaims_PreauthAppAmt.Text + "</td>");
        sb.Append("</tr>");

        sb.Append("<tr>");
        sb.Append("<td rowspan='2'>" + "2" + "</td>");
        sb.Append("<td rowspan='2'>" + "Received" + "</td>");
        sb.Append("<td>" + "Nos." + "</td>");
        sb.Append("<td>" + lblClaims_ReceivedCnt.Text + "</td>");
        sb.Append("</tr>");

        sb.Append("<tr>");
        sb.Append("<td>" + "Preauth Amt." + "</td>");
        sb.Append("<td>" + lblClaims_ReceivedAmt.Text + "</td>");
        sb.Append("</tr>");

        sb.Append("<tr>");
        sb.Append("<td rowspan='2'>" + "3" + "</td>");
        sb.Append("<td rowspan='2'>" + "Approved" + "</td>");
        sb.Append("<td>" + "Nos." + "</td>");
        sb.Append("<td>" + lblClaims_AppCnt.Text + "</td>");
        sb.Append("</tr>");

        sb.Append("<tr>");
        sb.Append("<td>" + "Amt." + "</td>");
        sb.Append("<td>" + lblClaims_AppAmt.Text + "</td>");
        sb.Append("</tr>");

        sb.Append("<tr>");
        sb.Append("<td rowspan='2'>" + "4" + "</td>");
        sb.Append("<td rowspan='2'>" + "Govt. Hospitals Approved" + "</td>");
        sb.Append("<td>" + "Nos." + "</td>");
        sb.Append("<td>" + lblClaims_App_Govt_Cnt.Text + "</td>");
        sb.Append("</tr>");

        sb.Append("<tr>");
        sb.Append("<td>" + "Amt." + "</td>");
        sb.Append("<td>" + lblClaims_App_Govt_Amt.Text + "</td>");
        sb.Append("</tr>");


        sb.Append("<tr>");
        sb.Append("<td>" + "5" + "</td>");
        sb.Append("<td>" + "In Process" + "</td>");
        sb.Append("<td>" + "Nos." + "</td>");
        sb.Append("<td>" + lblClaims_ProcessCnt.Text + "</td>");
        sb.Append("</tr>");


        sb.Append("<tr>");
        sb.Append("<td>" + "6" + "</td>");
        sb.Append("<td>" + "Need More Info" + "</td>");
        sb.Append("<td>" + "Nos." + "</td>");
        sb.Append("<td>" + lblClaims_NeedMoreInforCnt.Text + "</td>");        
        sb.Append("</tr>");

        sb.Append("<tr>");
        sb.Append("<td>" + "7" + "</td>");
        sb.Append("<td>" + "Denied" + "</td>");
        sb.Append("<td>" + "Nos." + "</td>");
        sb.Append("<td>" + lblClaims_DeniedCnt.Text + "</td>");
        sb.Append("</tr>");

        sb.Append("<tr>");
        sb.Append("<td rowspan='2'>" + "8" + "</td>");
        sb.Append("<td rowspan='2'>" + "Paid Out (Bank Confirmed)" + "</td>");
        sb.Append("<td>" + "Nos." + "</td>");
        sb.Append("<td>" + lblClaims_PaidCnt.Text + "</td>");
        sb.Append("</tr>");

        sb.Append("<tr>");
        sb.Append("<td>" + "Amt." + "</td>");
        sb.Append("<td>" + lblClaims_PaidAmt.Text + "</td>");
        sb.Append("</tr>");


        string SSxml = sbTop.ToString() + sb.ToString() + bottom;
        return SSxml;
    }
    protected void ddlHospCity_SelectedIndexChanged(object sender, EventArgs e)
    {
        DataTable dt=null;
        try
        {
            DdlProvider.Items.Clear();
            dt = new DataTable();
            dt = new NewEntityBAL().GetLocHospitals(Convert.ToString(Session["entitycode"]), ddlHospCity.SelectedItem.Text);
            DdlProvider.DataSource = dt;
            DdlProvider.DataTextField = Convert.ToString(dt.Columns[1]);
            DdlProvider.DataValueField = Convert.ToString(dt.Columns[0]);
            DdlProvider.DataBind();
            DdlProvider.Items.Insert(0, "  Select ");

        }
        catch (Exception ex)
        { 
        
        }        
    }
}