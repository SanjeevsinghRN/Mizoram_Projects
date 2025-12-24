using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Globalization;
using System.Configuration;

public partial class DashBoard_ZoneWise_ST_SC_PreauthApp : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    ReportBAL objReportBAL = null;
    EntityMemberDistrictBAL objEntityMemberDistrictDAL = null;
    string AutoRefreshDuration = Convert.ToString(ConfigurationManager.AppSettings["AutoRefreshDuration"]);
    HelperBAL objHelperBAL = null;
    Err_Log appErr = new Err_Log();
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();

    private double Total_Col3 = 0;
    private double Total_Col4 = 0;
    private double Total_Col5 = 0;
    private double Total_Col6 = 0;
    private double Total_Col7 = 0;
    private double Total_Col8 = 0;
    private double Total_Col9 = 0;
    private double Total_Col10 = 0;
    private double Total_Col11 = 0;
    private double Total_Col12 = 0;
    private double Total_Col13 = 0;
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
                    ddlOwnerType.Items.AddRange(new ReportBAL().GetCaste());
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

    private void getReport()
    {
        string hospCode = DdlProvider.SelectedIndex > 0 ? DdlProvider.SelectedItem.Value.ToString().Trim() : string.Empty;
        string ownerType = ddlOwnerType.SelectedIndex > 0 ? ddlOwnerType.SelectedItem.Text.ToString().Trim() : string.Empty;
        string zone = ddlDistrict.SelectedIndex > 0 ? ddlDistrict.SelectedItem.Text.ToString().Trim() : string.Empty;
        string gender = ddlGender.SelectedIndex > 0 ? ddlGender.SelectedItem.Text.ToString().Trim() : string.Empty;
        string refNoPrefix = ddlRefNoPrefix.SelectedIndex > 0 ? ddlRefNoPrefix.SelectedItem.Text.Trim() : string.Empty;


        objReportBAL = new ReportBAL();
        DataTable dt = new DataTable();
        dt = objReportBAL.getZoneWise_SC_ST_Preauth_Approved(refNoPrefix, ownerType, hospCode, zone, gender);

        gvReport.DataSource = dt;
        gvReport.DataBind();

        ViewState["Exceldt"] = dt;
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

                if (oDt.Columns.Contains("Yr"))
                    oDt.Columns.Remove("Yr");

                if (oDt.Columns.Contains("TotalCount"))
                    oDt.Columns["TotalCount"].ColumnName = "Total Approved Appr. (Nos.)";

                if (oDt.Columns.Contains("TotalAmount"))
                    oDt.Columns["TotalAmount"].ColumnName = "Total Approved Appr. (Amt.)";               

                if (oDt.Columns.Contains("SC_TotalCount"))
                    oDt.Columns["SC_TotalCount"].ColumnName = "SC Appr. (Nos.)";

                if (oDt.Columns.Contains("SC_TotalAmount"))
                    oDt.Columns["SC_TotalAmount"].ColumnName = "SC Appr. (Amt.)";

                if (oDt.Columns.Contains("SC_Ratio"))
                    oDt.Columns["SC_Ratio"].ColumnName = "SC %";

                if (oDt.Columns.Contains("ST_TotalCount"))
                    oDt.Columns["ST_TotalCount"].ColumnName = "ST Appr. (Nos.)";

                if (oDt.Columns.Contains("ST_TotalAmount"))
                    oDt.Columns["ST_TotalAmount"].ColumnName = "ST Appr. (Amt.)";

                if (oDt.Columns.Contains("ST_Ratio"))
                    oDt.Columns["ST_Ratio"].ColumnName = "ST %";

                if (oDt.Columns.Contains("SC_ST_TotalCount"))
                    oDt.Columns["SC_ST_TotalCount"].ColumnName = "SC & ST Appr. (Nos.)";

                if (oDt.Columns.Contains("SC_ST_TotalAmount"))
                    oDt.Columns["SC_ST_TotalAmount"].ColumnName = "SC & ST Appr. (Amt.)";

                if (oDt.Columns.Contains("SC_ST_Ratio"))
                    oDt.Columns["SC_ST_Ratio"].ColumnName = "SC & ST %";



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
            Total_Col3 += Double.Parse(gv_lblCol3.Text);

            Label gv_lblCol4 = (Label)e.Row.FindControl("lblCol4");
            Total_Col4 += Double.Parse(gv_lblCol4.Text);

            Label gv_lblCol5 = (Label)e.Row.FindControl("lblCol5");
            Total_Col5 += Double.Parse(gv_lblCol5.Text);

            Label gv_lblCol6 = (Label)e.Row.FindControl("lblCol6");
            Total_Col6 += Double.Parse(gv_lblCol6.Text);

            Label gv_lblCol7 = (Label)e.Row.FindControl("lblCol7");
            Total_Col7 += Double.Parse(gv_lblCol7.Text);

            Label gv_lblCol8 = (Label)e.Row.FindControl("lblCol8");
            Total_Col8 += Double.Parse(gv_lblCol8.Text);

            Label gv_lblCol9 = (Label)e.Row.FindControl("lblCol9");
            Total_Col9 += Double.Parse(gv_lblCol9.Text);

            Label gv_lblCol10 = (Label)e.Row.FindControl("lblCol10");
            Total_Col10 += Double.Parse(gv_lblCol10.Text);

            Label gv_lblCol11 = (Label)e.Row.FindControl("lblCol11");
            Total_Col11 += Double.Parse(gv_lblCol11.Text);

            Label gv_lblCol12 = (Label)e.Row.FindControl("lblCol12");
            Total_Col12 += Double.Parse(gv_lblCol12.Text);

            Label gv_lblCol13 = (Label)e.Row.FindControl("lblCol13");
            Total_Col13 += Double.Parse(gv_lblCol13.Text);
        }
        if (e.Row.RowType == DataControlRowType.Footer)
        {
            Label gv_lblCol3_footer = (Label)e.Row.FindControl("lblCol3_Footer");
            gv_lblCol3_footer.Text = Total_Col3.ToString();

            Label gv_lblCol4_footer = (Label)e.Row.FindControl("lblCol4_Footer");
            gv_lblCol4_footer.Text = Total_Col4.ToString();

            Label gv_lblCol5_footer = (Label)e.Row.FindControl("lblCol5_Footer");
            gv_lblCol5_footer.Text = Total_Col5.ToString();

            Label gv_lblCol6_footer = (Label)e.Row.FindControl("lblCol6_Footer");
            gv_lblCol6_footer.Text = Total_Col6.ToString();

            Label gv_lblCol7_footer = (Label)e.Row.FindControl("lblCol7_Footer");
            gv_lblCol7_footer.Text = Total_Col3 > 0 ? ((Total_Col5 / Total_Col3)*100).ToString("0.00") : "0.00"; //Total_Col7.ToString("0.00");

            Label gv_lblCol8_footer = (Label)e.Row.FindControl("lblCol8_Footer");
            gv_lblCol8_footer.Text = Total_Col8.ToString();

            Label gv_lblCol9_footer = (Label)e.Row.FindControl("lblCol9_Footer");
            gv_lblCol9_footer.Text = Total_Col9.ToString();

            Label gv_lblCol10_footer = (Label)e.Row.FindControl("lblCol10_Footer");
            gv_lblCol10_footer.Text = Total_Col3 > 0 ? ((Total_Col8 / Total_Col3)*100).ToString("0.00") : "0.00"; //Total_Col10.ToString("0.00");

            Label gv_lblCol11_footer = (Label)e.Row.FindControl("lblCol11_Footer");
            gv_lblCol11_footer.Text = Total_Col11.ToString();

            Label gv_lblCol12_footer = (Label)e.Row.FindControl("lblCol12_Footer");
            gv_lblCol12_footer.Text = Total_Col12.ToString();

            Label gv_lblCol13_footer = (Label)e.Row.FindControl("lblCol13_Footer");
            gv_lblCol13_footer.Text = Total_Col3 > 0 ? ((Total_Col11 / Total_Col3)*100).ToString("0.00") : "0.00"; //Total_Col13.ToString("0.00");
        }
    }
}