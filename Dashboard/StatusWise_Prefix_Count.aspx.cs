using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Globalization;
using System.Configuration;
using System.Text;

public partial class DashBoard_StatusWise_Prefix_Count : System.Web.UI.Page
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
        string caste = ddlCaste.SelectedIndex > 0 ? ddlCaste.SelectedItem.Text.ToString().Trim() : string.Empty;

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
        dt = objReportBAL.getStatusWise_Prefix_Preauth(ownerType, hospCode, zone, gender, caste, ageYears, Convert.ToInt32(ageFrom), Convert.ToInt32(ageTo));
        if (dt.Rows.Count > 0)
        {
            DataView dv = new DataView(dt);
            dv.RowFilter = "Status = 'Submitted'";
            if (dv.ToTable().Rows.Count > 0)
            {
                lblP_Submit_HCnt.Text = dv.ToTable().Rows[0]["H_CNT"].ToString();
                lblP_Submit_2HCnt.Text = dv.ToTable().Rows[0]["2H_CNT"].ToString();
                lblP_Submit_3HCnt.Text = dv.ToTable().Rows[0]["3H_CNT"].ToString();
                lblP_Submit_4HCnt.Text = dv.ToTable().Rows[0]["4H_CNT"].ToString();
                lblP_Submit_5HCnt.Text = dv.ToTable().Rows[0]["5H_CNT"].ToString();
                lblP_Submit_6HCnt.Text = dv.ToTable().Rows[0]["6H_CNT"].ToString();
                lblP_Submit_7HCnt.Text = dv.ToTable().Rows[0]["7H_CNT"].ToString();
                lblP_Submit_8HCnt.Text = dv.ToTable().Rows[0]["8H_CNT"].ToString();
                lblP_Submit_9HCnt.Text = dv.ToTable().Rows[0]["9H_CNT"].ToString();
                lblP_Submit_10HCnt.Text = dv.ToTable().Rows[0]["X_CNT"].ToString();
                lblP_Submit_OldPolicyCnt.Text = dv.ToTable().Rows[0]["OldPolicyCnt"].ToString();
                lblP_Submit_GrandTotalCnt.Text = dv.ToTable().Rows[0]["GrandTotalCnt"].ToString();
            }


            dv.RowFilter = "Status = 'Approved'";
            if (dv.ToTable().Rows.Count > 0)
            {
                lblP_App_Pvt_HCnt.Text = dv.ToTable().Rows[0]["H_CNT"].ToString();
                lblP_App_Pvt_2HCnt.Text = dv.ToTable().Rows[0]["2H_CNT"].ToString();
                lblP_App_Pvt_3HCnt.Text = dv.ToTable().Rows[0]["3H_CNT"].ToString();
                lblP_App_Pvt_4HCnt.Text = dv.ToTable().Rows[0]["4H_CNT"].ToString();
                lblP_App_Pvt_5HCnt.Text = dv.ToTable().Rows[0]["5H_CNT"].ToString();
                lblP_App_Pvt_6HCnt.Text = dv.ToTable().Rows[0]["6H_CNT"].ToString();
                lblP_App_Pvt_7HCnt.Text = dv.ToTable().Rows[0]["7H_CNT"].ToString();
                lblP_App_Pvt_8HCnt.Text = dv.ToTable().Rows[0]["8H_CNT"].ToString();
                lblP_App_Pvt_9HCnt.Text = dv.ToTable().Rows[0]["9H_CNT"].ToString();
                lblP_App_Pvt_10HCnt.Text = dv.ToTable().Rows[0]["X_CNT"].ToString();

                lblP_App_Pvt_OldPolicyCnt.Text = dv.ToTable().Rows[0]["OldPolicyCnt"].ToString();
                lblP_App_Pvt_GrandTotalCnt.Text = dv.ToTable().Rows[0]["GrandTotalCnt"].ToString();

                lblP_App_Pvt_HAmt.Text = dv.ToTable().Rows[0]["H_AMT"].ToString();
                lblP_App_Pvt_2HAmt.Text = dv.ToTable().Rows[0]["2H_AMT"].ToString();
                lblP_App_Pvt_3HAmt.Text = dv.ToTable().Rows[0]["3H_AMT"].ToString();
                lblP_App_Pvt_4HAmt.Text = dv.ToTable().Rows[0]["4H_AMT"].ToString();
                lblP_App_Pvt_5HAmt.Text = dv.ToTable().Rows[0]["5H_AMT"].ToString();
                lblP_App_Pvt_6HAmt.Text = dv.ToTable().Rows[0]["6H_AMT"].ToString();
                lblP_App_Pvt_7HAmt.Text = dv.ToTable().Rows[0]["7H_AMT"].ToString();
                lblP_App_Pvt_8HAmt.Text = dv.ToTable().Rows[0]["8H_AMT"].ToString();
                lblP_App_Pvt_9HAmt.Text = dv.ToTable().Rows[0]["9H_AMT"].ToString();
                lblP_App_Pvt_10HAmt.Text = dv.ToTable().Rows[0]["X_AMT"].ToString();

                lblP_App_Pvt_OldPolicyAmt.Text = dv.ToTable().Rows[0]["OldPolicyAmt"].ToString();
                lblP_App_Pvt_GrandTotalAmt.Text = dv.ToTable().Rows[0]["GrandTotalAmt"].ToString();

                //Claims details
                lblC_P_App_HCnt.Text = dv.ToTable().Rows[0]["H_CNT"].ToString();
                lblC_P_App_2HCnt.Text = dv.ToTable().Rows[0]["2H_CNT"].ToString();
                lblC_P_App_3HCnt.Text = dv.ToTable().Rows[0]["3H_CNT"].ToString();
                lblC_P_App_4HCnt.Text = dv.ToTable().Rows[0]["4H_CNT"].ToString();
                lblC_P_App_5HCnt.Text = dv.ToTable().Rows[0]["5H_CNT"].ToString();
                lblC_P_App_6HCnt.Text = dv.ToTable().Rows[0]["6H_CNT"].ToString();
                lblC_P_App_7HCnt.Text = dv.ToTable().Rows[0]["7H_CNT"].ToString();
                lblC_P_App_8HCnt.Text = dv.ToTable().Rows[0]["8H_CNT"].ToString();
                lblC_P_App_9HCnt.Text = dv.ToTable().Rows[0]["9H_CNT"].ToString();
                lblC_P_App_10HCnt.Text = dv.ToTable().Rows[0]["X_CNT"].ToString();

                lblC_P_App_OldPolicyCnt.Text = dv.ToTable().Rows[0]["OldPolicyCnt"].ToString();
                lblC_P_App_GrandTotalCnt.Text = dv.ToTable().Rows[0]["GrandTotalCnt"].ToString();

                lblC_P_App_HAmt.Text = dv.ToTable().Rows[0]["H_AMT"].ToString();
                lblC_P_App_2HAmt.Text = dv.ToTable().Rows[0]["2H_AMT"].ToString();
                lblC_P_App_3HAmt.Text = dv.ToTable().Rows[0]["3H_AMT"].ToString();
                lblC_P_App_4HAmt.Text = dv.ToTable().Rows[0]["4H_AMT"].ToString();
                lblC_P_App_5HAmt.Text = dv.ToTable().Rows[0]["5H_AMT"].ToString();
                lblC_P_App_6HAmt.Text = dv.ToTable().Rows[0]["6H_AMT"].ToString();
                lblC_P_App_7HAmt.Text = dv.ToTable().Rows[0]["7H_AMT"].ToString();
                lblC_P_App_8HAmt.Text = dv.ToTable().Rows[0]["8H_AMT"].ToString();
                lblC_P_App_9HAmt.Text = dv.ToTable().Rows[0]["9H_AMT"].ToString();
                lblC_P_App_10HAmt.Text = dv.ToTable().Rows[0]["X_AMT"].ToString();

                lblC_P_App_OldPolicyAmt.Text = dv.ToTable().Rows[0]["OldPolicyAmt"].ToString();
                lblC_P_App_GrandTotalAmt.Text = dv.ToTable().Rows[0]["GrandTotalAmt"].ToString();
            }

            dv.RowFilter = "Status = 'Approved_G'";
            if (dv.ToTable().Rows.Count > 0)
            {
                lblP_App_Govt_HCnt.Text = dv.ToTable().Rows[0]["H_CNT"].ToString();
                lblP_App_Govt_2HCnt.Text = dv.ToTable().Rows[0]["2H_CNT"].ToString();
                lblP_App_Govt_3HCnt.Text = dv.ToTable().Rows[0]["3H_CNT"].ToString();
                lblP_App_Govt_4HCnt.Text = dv.ToTable().Rows[0]["4H_CNT"].ToString();
                lblP_App_Govt_5HCnt.Text = dv.ToTable().Rows[0]["5H_CNT"].ToString();
                lblP_App_Govt_6HCnt.Text = dv.ToTable().Rows[0]["6H_CNT"].ToString();
                lblP_App_Govt_7HCnt.Text = dv.ToTable().Rows[0]["7H_CNT"].ToString();
                lblP_App_Govt_8HCnt.Text = dv.ToTable().Rows[0]["8H_CNT"].ToString();
                lblP_App_Govt_9HCnt.Text = dv.ToTable().Rows[0]["9H_CNT"].ToString();
                lblP_App_Govt_10HCnt.Text = dv.ToTable().Rows[0]["X_CNT"].ToString();

                lblP_App_Govt_OldPolicyCnt.Text = dv.ToTable().Rows[0]["OldPolicyCnt"].ToString();
                lblP_App_Govt_GrandTotalCnt.Text = dv.ToTable().Rows[0]["GrandTotalCnt"].ToString();

                lblP_App_Govt_HAmt.Text = dv.ToTable().Rows[0]["H_AMT"].ToString();
                lblP_App_Govt_2HAmt.Text = dv.ToTable().Rows[0]["2H_AMT"].ToString();
                lblP_App_Govt_3HAmt.Text = dv.ToTable().Rows[0]["3H_AMT"].ToString();
                lblP_App_Govt_4HAmt.Text = dv.ToTable().Rows[0]["4H_AMT"].ToString();
                lblP_App_Govt_5HAmt.Text = dv.ToTable().Rows[0]["5H_AMT"].ToString();
                lblP_App_Govt_6HAmt.Text = dv.ToTable().Rows[0]["6H_AMT"].ToString();
                lblP_App_Govt_7HAmt.Text = dv.ToTable().Rows[0]["7H_AMT"].ToString();
                lblP_App_Govt_8HAmt.Text = dv.ToTable().Rows[0]["8H_AMT"].ToString();
                lblP_App_Govt_9HAmt.Text = dv.ToTable().Rows[0]["9H_AMT"].ToString();
                lblP_App_Govt_10HAmt.Text = dv.ToTable().Rows[0]["X_AMT"].ToString();

                lblP_App_Govt_OldPolicyAmt.Text = dv.ToTable().Rows[0]["OldPolicyAmt"].ToString();
                lblP_App_Govt_GrandTotalAmt.Text = dv.ToTable().Rows[0]["GrandTotalAmt"].ToString();
            }

            dv.RowFilter = "Status = 'Cancelled'";
            if (dv.ToTable().Rows.Count > 0)
            {
                lblP_Cancel_HCnt.Text = dv.ToTable().Rows[0]["H_CNT"].ToString();
                lblP_Cancel_2HCnt.Text = dv.ToTable().Rows[0]["2H_CNT"].ToString();
                lblP_Cancel_3HCnt.Text = dv.ToTable().Rows[0]["3H_CNT"].ToString();
                lblP_Cancel_4HCnt.Text = dv.ToTable().Rows[0]["4H_CNT"].ToString();
                lblP_Cancel_5HCnt.Text = dv.ToTable().Rows[0]["5H_CNT"].ToString();
                lblP_Cancel_6HCnt.Text = dv.ToTable().Rows[0]["6H_CNT"].ToString();
                lblP_Cancel_7HCnt.Text = dv.ToTable().Rows[0]["7H_CNT"].ToString();
                lblP_Cancel_8HCnt.Text = dv.ToTable().Rows[0]["8H_CNT"].ToString();
                lblP_Cancel_9HCnt.Text = dv.ToTable().Rows[0]["9H_CNT"].ToString();
                lblP_Cancel_10HCnt.Text = dv.ToTable().Rows[0]["X_CNT"].ToString();

                lblP_Cancel_OldPolicyCnt.Text = dv.ToTable().Rows[0]["OldPolicyCnt"].ToString();
                lblP_Cancel_GrandTotalCnt.Text = dv.ToTable().Rows[0]["GrandTotalCnt"].ToString();
            }

            dv.RowFilter = "Status = 'Denied'";
            if (dv.ToTable().Rows.Count > 0)
            {
                lblP_Denied_HCnt.Text = dv.ToTable().Rows[0]["H_CNT"].ToString();
                lblP_Denied_2HCnt.Text = dv.ToTable().Rows[0]["2H_CNT"].ToString();
                lblP_Denied_3HCnt.Text = dv.ToTable().Rows[0]["3H_CNT"].ToString();
                lblP_Denied_4HCnt.Text = dv.ToTable().Rows[0]["4H_CNT"].ToString();
                lblP_Denied_5HCnt.Text = dv.ToTable().Rows[0]["5H_CNT"].ToString();
                lblP_Denied_6HCnt.Text = dv.ToTable().Rows[0]["6H_CNT"].ToString();
                lblP_Denied_7HCnt.Text = dv.ToTable().Rows[0]["7H_CNT"].ToString();
                lblP_Denied_8HCnt.Text = dv.ToTable().Rows[0]["8H_CNT"].ToString();
                lblP_Denied_9HCnt.Text = dv.ToTable().Rows[0]["9H_CNT"].ToString();
                lblP_Denied_10HCnt.Text = dv.ToTable().Rows[0]["X_CNT"].ToString();

                lblP_Denied_OldPolicyCnt.Text = dv.ToTable().Rows[0]["OldPolicyCnt"].ToString();
                lblP_Denied_GrandTotalCnt.Text = dv.ToTable().Rows[0]["GrandTotalCnt"].ToString();
            }

            dv.RowFilter = "Status = 'Need More Info'";
            if (dv.ToTable().Rows.Count > 0)
            {
                lblP_NeedMoreInfo_HCnt.Text = dv.ToTable().Rows[0]["H_CNT"].ToString();
                lblP_NeedMoreInfo_2HCnt.Text = dv.ToTable().Rows[0]["2H_CNT"].ToString();
                lblP_NeedMoreInfo_3HCnt.Text = dv.ToTable().Rows[0]["3H_CNT"].ToString();
                lblP_NeedMoreInfo_4HCnt.Text = dv.ToTable().Rows[0]["4H_CNT"].ToString();
                lblP_NeedMoreInfo_5HCnt.Text = dv.ToTable().Rows[0]["5H_CNT"].ToString();
                lblP_NeedMoreInfo_6HCnt.Text = dv.ToTable().Rows[0]["6H_CNT"].ToString();
                lblP_NeedMoreInfo_7HCnt.Text = dv.ToTable().Rows[0]["7H_CNT"].ToString();
                lblP_NeedMoreInfo_8HCnt.Text = dv.ToTable().Rows[0]["8H_CNT"].ToString();
                lblP_NeedMoreInfo_9HCnt.Text = dv.ToTable().Rows[0]["9H_CNT"].ToString();
                lblP_NeedMoreInfo_10HCnt.Text = dv.ToTable().Rows[0]["X_CNT"].ToString();

                lblP_NeedMoreInfo_OldPolicyCnt.Text = dv.ToTable().Rows[0]["OldPolicyCnt"].ToString();
                lblP_NeedMoreInfo_GrandTotalCnt.Text = dv.ToTable().Rows[0]["GrandTotalCnt"].ToString();
            }

            dv.RowFilter = "Status = 'Process'";
            if (dv.ToTable().Rows.Count > 0)
            {
                lblP_Process_HCnt.Text = dv.ToTable().Rows[0]["H_CNT"].ToString();
                lblP_Process_2HCnt.Text = dv.ToTable().Rows[0]["2H_CNT"].ToString();
                lblP_Process_3HCnt.Text = dv.ToTable().Rows[0]["3H_CNT"].ToString();
                lblP_Process_4HCnt.Text = dv.ToTable().Rows[0]["4H_CNT"].ToString();
                lblP_Process_5HCnt.Text = dv.ToTable().Rows[0]["5H_CNT"].ToString();
                lblP_Process_6HCnt.Text = dv.ToTable().Rows[0]["6H_CNT"].ToString();
                lblP_Process_7HCnt.Text = dv.ToTable().Rows[0]["7H_CNT"].ToString();
                lblP_Process_8HCnt.Text = dv.ToTable().Rows[0]["8H_CNT"].ToString();
                lblP_Process_9HCnt.Text = dv.ToTable().Rows[0]["9H_CNT"].ToString();
                lblP_Process_10HCnt.Text = dv.ToTable().Rows[0]["X_CNT"].ToString();

                lblP_Process_OldPolicyCnt.Text = dv.ToTable().Rows[0]["OldPolicyCnt"].ToString();
                lblP_Process_GrandTotalCnt.Text = dv.ToTable().Rows[0]["GrandTotalCnt"].ToString();
            }                        
        }

        DataTable dtC = new DataTable();
        dtC = objReportBAL.getStatusWise_Prefix_Claims(ownerType, hospCode, zone, gender, caste, ageYears, Convert.ToInt32(ageFrom), Convert.ToInt32(ageTo));
        if (dtC.Rows.Count > 0)
        {
            DataView dv = new DataView(dtC);
            dv.RowFilter = "Status = 'Submitted'";
            if (dv.ToTable().Rows.Count > 0)
            {
                lblC_Received_HCnt.Text = dv.ToTable().Rows[0]["H_CNT"].ToString();
                lblC_Received_2HCnt.Text = dv.ToTable().Rows[0]["2H_CNT"].ToString();
                lblC_Received_3HCnt.Text = dv.ToTable().Rows[0]["3H_CNT"].ToString();
                lblC_Received_4HCnt.Text = dv.ToTable().Rows[0]["4H_CNT"].ToString();
                lblC_Received_5HCnt.Text = dv.ToTable().Rows[0]["5H_CNT"].ToString();
                lblC_Received_6HCnt.Text = dv.ToTable().Rows[0]["6H_CNT"].ToString();
                lblC_Received_7HCnt.Text = dv.ToTable().Rows[0]["7H_CNT"].ToString();
                lblC_Received_8HCnt.Text = dv.ToTable().Rows[0]["8H_CNT"].ToString();
                lblC_Received_9HCnt.Text = dv.ToTable().Rows[0]["9H_CNT"].ToString();
                lblC_Received_10HCnt.Text = dv.ToTable().Rows[0]["X_CNT"].ToString();

                lblC_Received_OldPolicyCnt.Text = dv.ToTable().Rows[0]["OldPolicyCnt"].ToString();
                lblC_Received_GrandTotalCnt.Text = dv.ToTable().Rows[0]["GrandTotalCnt"].ToString();

                lblC_Received_HAmt.Text = dv.ToTable().Rows[0]["H_AMT"].ToString();
                lblC_Received_2HAmt.Text = dv.ToTable().Rows[0]["2H_AMT"].ToString();
                lblC_Received_3HAmt.Text = dv.ToTable().Rows[0]["3H_AMT"].ToString();
                lblC_Received_4HAmt.Text = dv.ToTable().Rows[0]["4H_AMT"].ToString();
                lblC_Received_5HAmt.Text = dv.ToTable().Rows[0]["5H_AMT"].ToString();
                lblC_Received_6HAmt.Text = dv.ToTable().Rows[0]["6H_AMT"].ToString();
                lblC_Received_7HAmt.Text = dv.ToTable().Rows[0]["7H_AMT"].ToString();
                lblC_Received_8HAmt.Text = dv.ToTable().Rows[0]["8H_AMT"].ToString();
                lblC_Received_9HAmt.Text = dv.ToTable().Rows[0]["9H_AMT"].ToString();
                lblC_Received_10HAmt.Text = dv.ToTable().Rows[0]["X_AMT"].ToString();

                lblC_Received_OldPolicyAmt.Text = dv.ToTable().Rows[0]["OldPolicyAmt"].ToString();
                lblC_Received_GrandTotalAmt.Text = dv.ToTable().Rows[0]["GrandTotalAmt"].ToString();
            }

            dv.RowFilter = "Status = 'Approved'";
            if (dv.ToTable().Rows.Count > 0)
            {
                lblC_App_HCnt.Text = dv.ToTable().Rows[0]["H_CNT"].ToString();
                lblC_App_2HCnt.Text = dv.ToTable().Rows[0]["2H_CNT"].ToString();
                lblC_App_3HCnt.Text = dv.ToTable().Rows[0]["3H_CNT"].ToString();
                lblC_App_4HCnt.Text = dv.ToTable().Rows[0]["4H_CNT"].ToString();
                lblC_App_5HCnt.Text = dv.ToTable().Rows[0]["5H_CNT"].ToString();
                lblC_App_6HCnt.Text = dv.ToTable().Rows[0]["6H_CNT"].ToString();
                lblC_App_7HCnt.Text = dv.ToTable().Rows[0]["7H_CNT"].ToString();
                lblC_App_8HCnt.Text = dv.ToTable().Rows[0]["8H_CNT"].ToString();
                lblC_App_9HCnt.Text = dv.ToTable().Rows[0]["9H_CNT"].ToString();
                lblC_App_10HCnt.Text = dv.ToTable().Rows[0]["X_CNT"].ToString();

                lblC_App_OldPolicyCnt.Text = dv.ToTable().Rows[0]["OldPolicyCnt"].ToString();
                lblC_App_GrandTotalCnt.Text = dv.ToTable().Rows[0]["GrandTotalCnt"].ToString();

                lblC_App_HAmt.Text = dv.ToTable().Rows[0]["H_AMT"].ToString();
                lblC_App_2HAmt.Text = dv.ToTable().Rows[0]["2H_AMT"].ToString();
                lblC_App_3HAmt.Text = dv.ToTable().Rows[0]["3H_AMT"].ToString();
                lblC_App_4HAmt.Text = dv.ToTable().Rows[0]["4H_AMT"].ToString();
                lblC_App_5HAmt.Text = dv.ToTable().Rows[0]["5H_AMT"].ToString();
                lblC_App_6HAmt.Text = dv.ToTable().Rows[0]["6H_AMT"].ToString();
                lblC_App_7HAmt.Text = dv.ToTable().Rows[0]["7H_AMT"].ToString();
                lblC_App_8HAmt.Text = dv.ToTable().Rows[0]["8H_AMT"].ToString();
                lblC_App_9HAmt.Text = dv.ToTable().Rows[0]["9H_AMT"].ToString();
                lblC_App_10HAmt.Text = dv.ToTable().Rows[0]["X_AMT"].ToString();

                lblC_App_OldPolicyAmt.Text = dv.ToTable().Rows[0]["OldPolicyAmt"].ToString();
                lblC_App_GrandTotalAmt.Text = dv.ToTable().Rows[0]["GrandTotalAmt"].ToString();
            }

            dv.RowFilter = "Status = 'Approved_G'";
            if (dv.ToTable().Rows.Count > 0)
            {
                lblC_App_Govt_HCnt.Text = dv.ToTable().Rows[0]["H_CNT"].ToString();
                lblC_App_Govt_2HCnt.Text = dv.ToTable().Rows[0]["2H_CNT"].ToString();
                lblC_App_Govt_3HCnt.Text = dv.ToTable().Rows[0]["3H_CNT"].ToString();
                lblC_App_Govt_4HCnt.Text = dv.ToTable().Rows[0]["4H_CNT"].ToString();
                lblC_App_Govt_5HCnt.Text = dv.ToTable().Rows[0]["5H_CNT"].ToString();
                lblC_App_Govt_6HCnt.Text = dv.ToTable().Rows[0]["6H_CNT"].ToString();
                lblC_App_Govt_7HCnt.Text = dv.ToTable().Rows[0]["7H_CNT"].ToString();
                lblC_App_Govt_8HCnt.Text = dv.ToTable().Rows[0]["8H_CNT"].ToString();
                lblC_App_Govt_9HCnt.Text = dv.ToTable().Rows[0]["9H_CNT"].ToString();
                lblC_App_Govt_10HCnt.Text = dv.ToTable().Rows[0]["X_CNT"].ToString();

                lblC_App_Govt_OldPolicyCnt.Text = dv.ToTable().Rows[0]["OldPolicyCnt"].ToString();
                lblC_App_Govt_GrandTotalCnt.Text = dv.ToTable().Rows[0]["GrandTotalCnt"].ToString();

                lblC_App_Govt_HAmt.Text = dv.ToTable().Rows[0]["H_AMT"].ToString();
                lblC_App_Govt_2HAmt.Text = dv.ToTable().Rows[0]["2H_AMT"].ToString();
                lblC_App_Govt_3HAmt.Text = dv.ToTable().Rows[0]["3H_AMT"].ToString();
                lblC_App_Govt_4HAmt.Text = dv.ToTable().Rows[0]["4H_AMT"].ToString();
                lblC_App_Govt_5HAmt.Text = dv.ToTable().Rows[0]["5H_AMT"].ToString();
                lblC_App_Govt_6HAmt.Text = dv.ToTable().Rows[0]["6H_AMT"].ToString();
                lblC_App_Govt_7HAmt.Text = dv.ToTable().Rows[0]["7H_AMT"].ToString();
                lblC_App_Govt_8HAmt.Text = dv.ToTable().Rows[0]["8H_AMT"].ToString();
                lblC_App_Govt_9HAmt.Text = dv.ToTable().Rows[0]["9H_AMT"].ToString();
                lblC_App_Govt_10HAmt.Text = dv.ToTable().Rows[0]["X_AMT"].ToString();

                lblC_App_Govt_OldPolicyAmt.Text = dv.ToTable().Rows[0]["OldPolicyAmt"].ToString();
                lblC_App_Govt_GrandTotalAmt.Text = dv.ToTable().Rows[0]["GrandTotalAmt"].ToString();
            }

            dv.RowFilter = "Status = 'Process'";
            if (dv.ToTable().Rows.Count > 0)
            {
                lblC_Process_HCnt.Text = dv.ToTable().Rows[0]["H_CNT"].ToString();
                lblC_Process_2HCnt.Text = dv.ToTable().Rows[0]["2H_CNT"].ToString();
                lblC_Process_3HCnt.Text = dv.ToTable().Rows[0]["3H_CNT"].ToString();
                lblC_Process_4HCnt.Text = dv.ToTable().Rows[0]["4H_CNT"].ToString();
                lblC_Process_5HCnt.Text = dv.ToTable().Rows[0]["5H_CNT"].ToString();
                lblC_Process_6HCnt.Text = dv.ToTable().Rows[0]["6H_CNT"].ToString();
                lblC_Process_7HCnt.Text = dv.ToTable().Rows[0]["7H_CNT"].ToString();
                lblC_Process_8HCnt.Text = dv.ToTable().Rows[0]["8H_CNT"].ToString();
                lblC_Process_9HCnt.Text = dv.ToTable().Rows[0]["9H_CNT"].ToString();
                lblC_Process_10HCnt.Text = dv.ToTable().Rows[0]["X_CNT"].ToString();

                lblC_Process_OldPolicyCnt.Text = dv.ToTable().Rows[0]["OldPolicyCnt"].ToString();
                lblC_Process_GrandTotalCnt.Text = dv.ToTable().Rows[0]["GrandTotalCnt"].ToString();
            }

            dv.RowFilter = "Status = 'Denied'";
            if (dv.ToTable().Rows.Count > 0)
            {
                lblC_Denied_HCnt.Text = dv.ToTable().Rows[0]["H_CNT"].ToString();
                lblC_Denied_2HCnt.Text = dv.ToTable().Rows[0]["2H_CNT"].ToString();
                lblC_Denied_3HCnt.Text = dv.ToTable().Rows[0]["3H_CNT"].ToString();
                lblC_Denied_4HCnt.Text = dv.ToTable().Rows[0]["4H_CNT"].ToString();
                lblC_Denied_5HCnt.Text = dv.ToTable().Rows[0]["5H_CNT"].ToString();
                lblC_Denied_6HCnt.Text = dv.ToTable().Rows[0]["6H_CNT"].ToString();
                lblC_Denied_7HCnt.Text = dv.ToTable().Rows[0]["7H_CNT"].ToString();
                lblC_Denied_8HCnt.Text = dv.ToTable().Rows[0]["8H_CNT"].ToString();
                lblC_Denied_9HCnt.Text = dv.ToTable().Rows[0]["9H_CNT"].ToString();
                lblC_Denied_10HCnt.Text = dv.ToTable().Rows[0]["X_CNT"].ToString();

                lblC_Denied_OldPolicyCnt.Text = dv.ToTable().Rows[0]["OldPolicyCnt"].ToString();
                lblC_Denied_GrandTotalCnt.Text = dv.ToTable().Rows[0]["GrandTotalCnt"].ToString();
            }

            dv.RowFilter = "Status = 'Need More Info'";
            if (dv.ToTable().Rows.Count > 0)
            {
                lblC_NeedMoreInfo_HCnt.Text = dv.ToTable().Rows[0]["H_CNT"].ToString();
                lblC_NeedMoreInfo_2HCnt.Text = dv.ToTable().Rows[0]["2H_CNT"].ToString();
                lblC_NeedMoreInfo_3HCnt.Text = dv.ToTable().Rows[0]["3H_CNT"].ToString();
                lblC_NeedMoreInfo_4HCnt.Text = dv.ToTable().Rows[0]["4H_CNT"].ToString();
                lblC_NeedMoreInfo_5HCnt.Text = dv.ToTable().Rows[0]["5H_CNT"].ToString();
                lblC_NeedMoreInfo_6HCnt.Text = dv.ToTable().Rows[0]["6H_CNT"].ToString();
                lblC_NeedMoreInfo_7HCnt.Text = dv.ToTable().Rows[0]["7H_CNT"].ToString();
                lblC_NeedMoreInfo_8HCnt.Text = dv.ToTable().Rows[0]["8H_CNT"].ToString();
                lblC_NeedMoreInfo_9HCnt.Text = dv.ToTable().Rows[0]["9H_CNT"].ToString();
                lblC_NeedMoreInfo_10HCnt.Text = dv.ToTable().Rows[0]["X_CNT"].ToString();

                lblC_NeedMoreInfo_OldPolicyCnt.Text = dv.ToTable().Rows[0]["OldPolicyCnt"].ToString();
                lblC_NeedMoreInfo_GrandTotalCnt.Text = dv.ToTable().Rows[0]["GrandTotalCnt"].ToString();
            }

            dv.RowFilter = "Status = 'Paid'";
            if (dv.ToTable().Rows.Count > 0)
            {
                lblC_Paid_HCnt.Text = dv.ToTable().Rows[0]["H_CNT"].ToString();
                lblC_Paid_2HCnt.Text = dv.ToTable().Rows[0]["2H_CNT"].ToString();
                lblC_Paid_3HCnt.Text = dv.ToTable().Rows[0]["3H_CNT"].ToString();
                lblC_Paid_4HCnt.Text = dv.ToTable().Rows[0]["4H_CNT"].ToString();
                lblC_Paid_5HCnt.Text = dv.ToTable().Rows[0]["5H_CNT"].ToString();
                lblC_Paid_6HCnt.Text = dv.ToTable().Rows[0]["6H_CNT"].ToString();
                lblC_Paid_7HCnt.Text = dv.ToTable().Rows[0]["7H_CNT"].ToString();
                lblC_Paid_8HCnt.Text = dv.ToTable().Rows[0]["8H_CNT"].ToString();
                lblC_Paid_9HCnt.Text = dv.ToTable().Rows[0]["9H_CNT"].ToString();
                lblC_Paid_10HCnt.Text = dv.ToTable().Rows[0]["X_CNT"].ToString();

                lblC_Paid_OldPolicyCnt.Text = dv.ToTable().Rows[0]["OldPolicyCnt"].ToString();
                lblC_Paid_GrandTotalCnt.Text = dv.ToTable().Rows[0]["GrandTotalCnt"].ToString();

                lblC_Paid_HAmt.Text = dv.ToTable().Rows[0]["H_Amt"].ToString();
                lblC_Paid_2HAmt.Text = dv.ToTable().Rows[0]["2H_Amt"].ToString();
                lblC_Paid_3HAmt.Text = dv.ToTable().Rows[0]["3H_Amt"].ToString();
                lblC_Paid_4HAmt.Text = dv.ToTable().Rows[0]["4H_Amt"].ToString();
                lblC_Paid_5HAmt.Text = dv.ToTable().Rows[0]["5H_Amt"].ToString();
                lblC_Paid_6HAmt.Text = dv.ToTable().Rows[0]["6H_Amt"].ToString();
                lblC_Paid_7HAmt.Text = dv.ToTable().Rows[0]["7H_Amt"].ToString();
                lblC_Paid_8HAmt.Text = dv.ToTable().Rows[0]["8H_Amt"].ToString();
                lblC_Paid_9HAmt.Text = dv.ToTable().Rows[0]["9H_Amt"].ToString();
                lblC_Paid_10HAmt.Text = dv.ToTable().Rows[0]["X_Amt"].ToString();

                lblC_Paid_OldPolicyAmt.Text = dv.ToTable().Rows[0]["OldPolicyAmt"].ToString();
                lblC_Paid_GrandTotalAmt.Text = dv.ToTable().Rows[0]["GrandTotalAmt"].ToString();
            }
        }


        ViewState["Exceldt"] = "mis";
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
        sb.Append("<td colspan='11'  align ='center' style='font-size:20px'>" + "Daily_Year Wise Preauth Status Report" + "</td>");
        sb.Append("</tr>");

        sb.Append("<tr style='font-weight:bold'>");
        sb.Append("<td style='width:50px'>" + "S.No" + "</td>");
        sb.Append("<td>" + "Activity" + "</td>");
        sb.Append("<td>" + "Status" + "</td>");
        sb.Append("<td style='width:100px'>" + "H" + "</td>");
        sb.Append("<td style='width:100px'>" + "2H" + "</td>");
        sb.Append("<td style='width:100px'>" + "3H" + "</td>");
        sb.Append("<td style='width:100px'>" + "4H" + "</td>");
        sb.Append("<td style='width:100px'>" + "5H" + "</td>");
        sb.Append("<td style='width:100px'>" + "6H" + "</td>");
        sb.Append("<td style='width:100px'>" + "7H" + "</td>");
        sb.Append("<td style='width:100px'>" + "Old Policy (Total)" + "</td>");
        sb.Append("<td style='width:100px'>" + "8H" + "</td>");
        sb.Append("<td style='width:100px'>" + "Grand Total" + "</td>");
        sb.Append("</tr>");


        sb.Append("<tr>");
        sb.Append("<td>" + "1" + "</td>");
        sb.Append("<td>" + "Total No. of Preauth. Sought for" + "</td>");
        sb.Append("<td>" + "" + "</td>");
        sb.Append("<td>" + lblP_Submit_HCnt.Text + "</td>");
        sb.Append("<td>" + lblP_Submit_2HCnt.Text + "</td>");
        sb.Append("<td>" + lblP_Submit_3HCnt.Text + "</td>");
        sb.Append("<td>" + lblP_Submit_4HCnt.Text + "</td>");
        sb.Append("<td>" + lblP_Submit_5HCnt.Text + "</td>");
        sb.Append("<td>" + lblP_Submit_6HCnt.Text + "</td>");
        sb.Append("<td>" + lblP_Submit_7HCnt.Text + "</td>");
        sb.Append("<td>" + lblP_Submit_OldPolicyCnt.Text + "</td>");
        sb.Append("<td>" + lblP_Submit_8HCnt.Text + "</td>");
        sb.Append("<td>" + lblP_Submit_GrandTotalCnt.Text + "</td>");
        sb.Append("</tr>");

        sb.Append("<tr>");
        sb.Append("<td rowspan='2'>" + "2" + "</td>");
        sb.Append("<td  rowspan='2'>" + "Pre-Authorisation provided CMCHIS" + "</td>");
        sb.Append("<td>" + "No. of Approved" + "</td>");
        sb.Append("<td>" + lblP_App_Pvt_HCnt.Text + "</td>");
        sb.Append("<td>" + lblP_App_Pvt_2HCnt.Text + "</td>");
        sb.Append("<td>" + lblP_App_Pvt_3HCnt.Text + "</td>");
        sb.Append("<td>" + lblP_App_Pvt_4HCnt.Text + "</td>");
        sb.Append("<td>" + lblP_App_Pvt_5HCnt.Text + "</td>");
        sb.Append("<td>" + lblP_App_Pvt_6HCnt.Text + "</td>");
        sb.Append("<td>" + lblP_App_Pvt_7HCnt.Text + "</td>");
        sb.Append("<td>" + lblP_App_Pvt_OldPolicyCnt.Text + "</td>");
        sb.Append("<td>" + lblP_App_Pvt_8HCnt.Text + "</td>");
        sb.Append("<td>" + lblP_App_Pvt_GrandTotalCnt.Text + "</td>");
        sb.Append("</tr>");

        sb.Append("<tr>");
        sb.Append("<td>" + "Amount Approved in Rs." + "</td>");
        sb.Append("<td>" + lblP_App_Pvt_HAmt.Text + "</td>");
        sb.Append("<td>" + lblP_App_Pvt_2HAmt.Text + "</td>");
        sb.Append("<td>" + lblP_App_Pvt_3HAmt.Text + "</td>");
        sb.Append("<td>" + lblP_App_Pvt_4HAmt.Text + "</td>");
        sb.Append("<td>" + lblP_App_Pvt_5HAmt.Text + "</td>");
        sb.Append("<td>" + lblP_App_Pvt_6HAmt.Text + "</td>");
        sb.Append("<td>" + lblP_App_Pvt_7HAmt.Text + "</td>");
        sb.Append("<td>" + lblP_App_Pvt_OldPolicyAmt.Text + "</td>");
        sb.Append("<td>" + lblP_App_Pvt_8HAmt.Text + "</td>");
        sb.Append("<td>" + lblP_App_Pvt_GrandTotalAmt.Text + "</td>");
        sb.Append("</tr>");

        sb.Append("<tr>");
        sb.Append("<td rowspan='2'>" + "3" + "</td>");
        sb.Append("<td  rowspan='2'>" + "Pre-Authorisation provided Government" + "</td>");
        sb.Append("<td>" + "No. of Approved" + "</td>");
        sb.Append("<td>" + lblP_App_Govt_2HAmt.Text + "</td>");
        sb.Append("<td>" + lblP_App_Govt_2HCnt.Text + "</td>");
        sb.Append("<td>" + lblP_App_Govt_3HCnt.Text + "</td>");
        sb.Append("<td>" + lblP_App_Govt_4HCnt.Text + "</td>");
        sb.Append("<td>" + lblP_App_Govt_5HCnt.Text + "</td>");
        sb.Append("<td>" + lblP_App_Govt_6HCnt.Text + "</td>");
        sb.Append("<td>" + lblP_App_Govt_7HCnt.Text + "</td>");
        sb.Append("<td>" + lblP_App_Govt_OldPolicyCnt.Text + "</td>");
        sb.Append("<td>" + lblP_App_Govt_8HCnt.Text + "</td>");
        sb.Append("<td>" + lblP_App_Govt_GrandTotalCnt.Text + "</td>");
        sb.Append("</tr>");

        sb.Append("<tr>");
        sb.Append("<td>" + "Amount Approved in Rs." + "</td>");
        sb.Append("<td>" + lblP_App_Govt_HAmt.Text + "</td>");
        sb.Append("<td>" + lblP_App_Govt_2HAmt.Text + "</td>");
        sb.Append("<td>" + lblP_App_Govt_3HAmt.Text + "</td>");
        sb.Append("<td>" + lblP_App_Govt_4HAmt.Text + "</td>");
        sb.Append("<td>" + lblP_App_Govt_5HAmt.Text + "</td>");
        sb.Append("<td>" + lblP_App_Govt_6HAmt.Text + "</td>");
        sb.Append("<td>" + lblP_App_Govt_7HAmt.Text + "</td>");
        sb.Append("<td>" + lblP_App_Govt_OldPolicyAmt.Text + "</td>");
        sb.Append("<td>" + lblP_App_Govt_8HAmt.Text + "</td>");
        sb.Append("<td>" + lblP_App_Govt_GrandTotalAmt.Text + "</td>");
        sb.Append("</tr>");

        sb.Append("<tr>");
        sb.Append("<td>" + "4" + "</td>");
        sb.Append("<td>" + "Cancelled" + "</td>");
        sb.Append("<td>" + "" + "</td>");
        sb.Append("<td>" + lblP_Cancel_HCnt.Text + "</td>");
        sb.Append("<td>" + lblP_Cancel_2HCnt.Text + "</td>");
        sb.Append("<td>" + lblP_Cancel_3HCnt.Text + "</td>");
        sb.Append("<td>" + lblP_Cancel_4HCnt.Text + "</td>");
        sb.Append("<td>" + lblP_Cancel_5HCnt.Text + "</td>");
        sb.Append("<td>" + lblP_Cancel_6HCnt.Text + "</td>");
        sb.Append("<td>" + lblP_Cancel_7HCnt.Text + "</td>");
        sb.Append("<td>" + lblP_Cancel_OldPolicyCnt.Text + "</td>");
        sb.Append("<td>" + lblP_Cancel_8HCnt.Text + "</td>");
        sb.Append("<td>" + lblP_Cancel_GrandTotalCnt.Text + "</td>");
        sb.Append("</tr>");

        sb.Append("<tr>");
        sb.Append("<td rowspan='3'>" + "5" + "</td>");
        sb.Append("<td  rowspan='3'>" + "Process Pending" + "</td>");
        sb.Append("<td>" + "DENIED" + "</td>");
        sb.Append("<td>" + lblP_Denied_HCnt.Text + "</td>");
        sb.Append("<td>" + lblP_Denied_2HCnt.Text + "</td>");
        sb.Append("<td>" + lblP_Denied_3HCnt.Text + "</td>");
        sb.Append("<td>" + lblP_Denied_4HCnt.Text + "</td>");
        sb.Append("<td>" + lblP_Denied_5HCnt.Text + "</td>");
        sb.Append("<td>" + lblP_Denied_6HCnt.Text + "</td>");
        sb.Append("<td>" + lblP_Denied_7HCnt.Text + "</td>");
        sb.Append("<td>" + lblP_Denied_OldPolicyCnt.Text + "</td>");
        sb.Append("<td>" + lblP_Denied_8HCnt.Text + "</td>");
        sb.Append("<td>" + lblP_Denied_GrandTotalCnt.Text + "</td>");
        sb.Append("</tr>");

        sb.Append("<tr>");
        sb.Append("<td>" + "NEED MORE INFO" + "</td>");
        sb.Append("<td>" + lblP_NeedMoreInfo_HCnt.Text + "</td>");
        sb.Append("<td>" + lblP_NeedMoreInfo_2HCnt.Text + "</td>");
        sb.Append("<td>" + lblP_NeedMoreInfo_3HCnt.Text + "</td>");
        sb.Append("<td>" + lblP_NeedMoreInfo_4HCnt.Text + "</td>");
        sb.Append("<td>" + lblP_NeedMoreInfo_5HCnt.Text + "</td>");
        sb.Append("<td>" + lblP_NeedMoreInfo_6HCnt.Text + "</td>");
        sb.Append("<td>" + lblP_NeedMoreInfo_7HCnt.Text + "</td>");
        sb.Append("<td>" + lblP_NeedMoreInfo_OldPolicyCnt.Text + "</td>");
        sb.Append("<td>" + lblP_NeedMoreInfo_8HCnt.Text + "</td>");
        sb.Append("<td>" + lblP_NeedMoreInfo_GrandTotalCnt.Text + "</td>");
        sb.Append("</tr>");

        sb.Append("<tr>");
        sb.Append("<td>" + "PROCESS" + "</td>");
        sb.Append("<td>" + lblP_Process_HCnt.Text + "</td>");
        sb.Append("<td>" + lblP_Process_2HCnt.Text + "</td>");
        sb.Append("<td>" + lblP_Process_3HCnt.Text + "</td>");
        sb.Append("<td>" + lblP_Process_4HCnt.Text + "</td>");
        sb.Append("<td>" + lblP_Process_5HCnt.Text + "</td>");
        sb.Append("<td>" + lblP_Process_6HCnt.Text + "</td>");
        sb.Append("<td>" + lblP_Process_7HCnt.Text + "</td>");
        sb.Append("<td>" + lblP_Process_OldPolicyCnt.Text + "</td>");
        sb.Append("<td>" + lblP_Process_8HCnt.Text + "</td>");
        sb.Append("<td>" + lblP_Process_GrandTotalCnt.Text + "</td>");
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
        sb.Append("<td colspan='11' align ='center' style='font-size:20px'>" + "Daily_Year Wise Claims Status Report" + "</td>");
        sb.Append("</tr>");

        sb.Append("<tr style='font-weight:bold'>");
        sb.Append("<td style='width:50px'>" + "S.No" + "</td>");
        sb.Append("<td>" + "Activity" + "</td>");
        sb.Append("<td>" + "Status" + "</td>");
        sb.Append("<td style='width:100px'>" + "H" + "</td>");
        sb.Append("<td style='width:100px'>" + "2H" + "</td>");
        sb.Append("<td style='width:100px'>" + "3H" + "</td>");
        sb.Append("<td style='width:100px'>" + "4H" + "</td>");
        sb.Append("<td style='width:100px'>" + "5H" + "</td>");
        sb.Append("<td style='width:100px'>" + "6H" + "</td>");
        sb.Append("<td style='width:100px'>" + "7H" + "</td>");
        sb.Append("<td style='width:100px'>" + "Old Policy (Total)" + "</td>");
        sb.Append("<td style='width:100px'>" + "8H" + "</td>");
        sb.Append("<td style='width:100px'>" + "Grand Total" + "</td>");
        sb.Append("</tr>");

        sb.Append("<tr>");
        sb.Append("<td rowspan='2'>" + "1" + "</td>");
        sb.Append("<td rowspan='2'>" + "Pre-Auth / Approved" + "</td>");
        sb.Append("<td>" + "Nos." + "</td>");
        sb.Append("<td>" + lblC_P_App_HCnt.Text + "</td>");
        sb.Append("<td>" + lblC_P_App_2HCnt.Text + "</td>");
        sb.Append("<td>" + lblC_P_App_3HCnt.Text + "</td>");
        sb.Append("<td>" + lblC_P_App_4HCnt.Text + "</td>");
        sb.Append("<td>" + lblC_P_App_5HCnt.Text + "</td>");
        sb.Append("<td>" + lblC_P_App_6HCnt.Text + "</td>");
        sb.Append("<td>" + lblC_P_App_7HCnt.Text + "</td>");
        sb.Append("<td>" + lblC_P_App_OldPolicyCnt.Text + "</td>");
        sb.Append("<td>" + lblC_P_App_8HCnt.Text + "</td>");
        sb.Append("<td>" + lblC_P_App_GrandTotalCnt.Text + "</td>");
        sb.Append("</tr>");

        sb.Append("<tr>");
        sb.Append("<td>" + "Amt." + "</td>");
        sb.Append("<td>" + lblC_P_App_HAmt.Text + "</td>");
        sb.Append("<td>" + lblC_P_App_2HAmt.Text + "</td>");
        sb.Append("<td>" + lblC_P_App_3HAmt.Text + "</td>");
        sb.Append("<td>" + lblC_P_App_4HAmt.Text + "</td>");
        sb.Append("<td>" + lblC_P_App_5HAmt.Text + "</td>");
        sb.Append("<td>" + lblC_P_App_6HAmt.Text + "</td>");
        sb.Append("<td>" + lblC_P_App_7HAmt.Text + "</td>");
        sb.Append("<td>" + lblC_P_App_OldPolicyAmt.Text + "</td>");
        sb.Append("<td>" + lblC_P_App_8HAmt.Text + "</td>");
        sb.Append("<td>" + lblC_P_App_GrandTotalAmt.Text + "</td>");
        sb.Append("</tr>");

        sb.Append("<tr>");
        sb.Append("<td rowspan='2'>" + "2" + "</td>");
        sb.Append("<td rowspan='2'>" + "Received" + "</td>");
        sb.Append("<td>" + "Nos." + "</td>");
        sb.Append("<td>" + lblC_Received_HCnt.Text + "</td>");
        sb.Append("<td>" + lblC_Received_2HCnt.Text + "</td>");
        sb.Append("<td>" + lblC_Received_3HCnt.Text + "</td>");
        sb.Append("<td>" + lblC_Received_4HCnt.Text + "</td>");
        sb.Append("<td>" + lblC_Received_5HCnt.Text + "</td>");
        sb.Append("<td>" + lblC_Received_6HCnt.Text + "</td>");
        sb.Append("<td>" + lblC_Received_7HCnt.Text + "</td>");
        sb.Append("<td>" + lblC_Received_OldPolicyCnt.Text + "</td>");
        sb.Append("<td>" + lblC_Received_8HCnt.Text + "</td>");
        sb.Append("<td>" + lblC_Received_GrandTotalCnt.Text + "</td>");
        sb.Append("</tr>");

        sb.Append("<tr>");
        sb.Append("<td>" + "Preauth Amt." + "</td>");
        sb.Append("<td>" + lblC_Received_HAmt.Text + "</td>");
        sb.Append("<td>" + lblC_Received_2HAmt.Text + "</td>");
        sb.Append("<td>" + lblC_Received_3HAmt.Text + "</td>");
        sb.Append("<td>" + lblC_Received_4HAmt.Text + "</td>");
        sb.Append("<td>" + lblC_Received_5HAmt.Text + "</td>");
        sb.Append("<td>" + lblC_Received_6HAmt.Text + "</td>");
        sb.Append("<td>" + lblC_Received_7HAmt.Text + "</td>");
        sb.Append("<td>" + lblC_Received_OldPolicyAmt.Text + "</td>");
        sb.Append("<td>" + lblC_Received_8HAmt.Text + "</td>");
        sb.Append("<td>" + lblC_Received_GrandTotalAmt.Text + "</td>");
        sb.Append("</tr>");

        sb.Append("<tr>");
        sb.Append("<td rowspan='2'>" + "3" + "</td>");
        sb.Append("<td rowspan='2'>" + "Approved" + "</td>");
        sb.Append("<td>" + "Nos." + "</td>");
        sb.Append("<td>" + lblC_App_HCnt.Text + "</td>");
        sb.Append("<td>" + lblC_App_2HCnt.Text + "</td>");
        sb.Append("<td>" + lblC_App_3HCnt.Text + "</td>");
        sb.Append("<td>" + lblC_App_4HCnt.Text + "</td>");
        sb.Append("<td>" + lblC_App_5HCnt.Text + "</td>");
        sb.Append("<td>" + lblC_App_6HCnt.Text + "</td>");
        sb.Append("<td>" + lblC_App_7HCnt.Text + "</td>");
        sb.Append("<td>" + lblC_App_OldPolicyCnt.Text + "</td>");
        sb.Append("<td>" + lblC_App_8HCnt.Text + "</td>");
        sb.Append("<td>" + lblC_App_GrandTotalCnt.Text + "</td>");
        sb.Append("</tr>");

        sb.Append("<tr>");
        sb.Append("<td>" + "Amt." + "</td>");
        sb.Append("<td>" + lblC_App_HAmt.Text + "</td>");
        sb.Append("<td>" + lblC_App_2HAmt.Text + "</td>");
        sb.Append("<td>" + lblC_App_3HAmt.Text + "</td>");
        sb.Append("<td>" + lblC_App_4HAmt.Text + "</td>");
        sb.Append("<td>" + lblC_App_5HAmt.Text + "</td>");
        sb.Append("<td>" + lblC_App_6HAmt.Text + "</td>");
        sb.Append("<td>" + lblC_App_7HAmt.Text + "</td>");
        sb.Append("<td>" + lblC_App_OldPolicyAmt.Text + "</td>");
        sb.Append("<td>" + lblC_App_8HAmt.Text + "</td>");
        sb.Append("<td>" + lblC_App_GrandTotalAmt.Text + "</td>");
        sb.Append("</tr>");

        sb.Append("<tr>");
        sb.Append("<td rowspan='2'>" + "4" + "</td>");
        sb.Append("<td rowspan='2'>" + "Govt. Hospitals Approved" + "</td>");
        sb.Append("<td>" + "Nos." + "</td>");
        sb.Append("<td>" + lblC_App_Govt_HCnt.Text + "</td>");
        sb.Append("<td>" + lblC_App_Govt_2HCnt.Text + "</td>");
        sb.Append("<td>" + lblC_App_Govt_3HCnt.Text + "</td>");
        sb.Append("<td>" + lblC_App_Govt_4HCnt.Text + "</td>");
        sb.Append("<td>" + lblC_App_Govt_5HCnt.Text + "</td>");
        sb.Append("<td>" + lblC_App_Govt_6HCnt.Text + "</td>");
        sb.Append("<td>" + lblC_App_Govt_7HCnt.Text + "</td>");
        sb.Append("<td>" + lblC_App_Govt_OldPolicyCnt.Text + "</td>");
        sb.Append("<td>" + lblC_App_Govt_8HCnt.Text + "</td>");
        sb.Append("<td>" + lblC_App_Govt_GrandTotalCnt.Text + "</td>");
        sb.Append("</tr>");

        sb.Append("<tr>");
        sb.Append("<td>" + "Amt." + "</td>");
        sb.Append("<td>" + lblC_App_Govt_HAmt.Text + "</td>");
        sb.Append("<td>" + lblC_App_Govt_2HAmt.Text + "</td>");
        sb.Append("<td>" + lblC_App_Govt_3HAmt.Text + "</td>");
        sb.Append("<td>" + lblC_App_Govt_4HAmt.Text + "</td>");
        sb.Append("<td>" + lblC_App_Govt_5HAmt.Text + "</td>");
        sb.Append("<td>" + lblC_App_Govt_6HAmt.Text + "</td>");
        sb.Append("<td>" + lblC_App_Govt_7HAmt.Text + "</td>");
        sb.Append("<td>" + lblC_App_Govt_OldPolicyAmt.Text + "</td>");
        sb.Append("<td>" + lblC_App_Govt_8HAmt.Text + "</td>");
        sb.Append("<td>" + lblC_App_Govt_GrandTotalAmt.Text + "</td>");
        sb.Append("</tr>");


        sb.Append("<tr>");
        sb.Append("<td>" + "5" + "</td>");
        sb.Append("<td>" + "In Process" + "</td>");
        sb.Append("<td>" + "Nos." + "</td>");
        sb.Append("<td>" + lblC_Process_HCnt.Text + "</td>");
        sb.Append("<td>" + lblC_Process_2HCnt.Text + "</td>");
        sb.Append("<td>" + lblC_Process_3HCnt.Text + "</td>");
        sb.Append("<td>" + lblC_Process_4HCnt.Text + "</td>");
        sb.Append("<td>" + lblC_Process_5HCnt.Text + "</td>");
        sb.Append("<td>" + lblC_Process_6HCnt.Text + "</td>");
        sb.Append("<td>" + lblC_Process_7HCnt.Text + "</td>");
        sb.Append("<td>" + lblC_Process_OldPolicyCnt.Text + "</td>");
        sb.Append("<td>" + lblC_Process_8HCnt.Text + "</td>");
        sb.Append("<td>" + lblC_Process_GrandTotalCnt.Text + "</td>");
        sb.Append("</tr>");


        sb.Append("<tr>");
        sb.Append("<td>" + "6" + "</td>");
        sb.Append("<td>" + "Need More Info" + "</td>");
        sb.Append("<td>" + "Nos." + "</td>");
        sb.Append("<td>" + lblC_NeedMoreInfo_HCnt.Text + "</td>");
        sb.Append("<td>" + lblC_NeedMoreInfo_2HCnt.Text + "</td>");
        sb.Append("<td>" + lblC_NeedMoreInfo_3HCnt.Text + "</td>");
        sb.Append("<td>" + lblC_NeedMoreInfo_4HCnt.Text + "</td>");
        sb.Append("<td>" + lblC_NeedMoreInfo_5HCnt.Text + "</td>");
        sb.Append("<td>" + lblC_NeedMoreInfo_6HCnt.Text + "</td>");
        sb.Append("<td>" + lblC_NeedMoreInfo_7HCnt.Text + "</td>");
        sb.Append("<td>" + lblC_NeedMoreInfo_OldPolicyCnt.Text + "</td>");
        sb.Append("<td>" + lblC_NeedMoreInfo_8HCnt.Text + "</td>");
        sb.Append("<td>" + lblC_NeedMoreInfo_GrandTotalCnt.Text + "</td>");
        sb.Append("</tr>");

        sb.Append("<tr>");
        sb.Append("<td>" + "7" + "</td>");
        sb.Append("<td>" + "Denied" + "</td>");
        sb.Append("<td>" + "Nos." + "</td>");
        sb.Append("<td>" + lblC_Denied_HCnt.Text + "</td>");
        sb.Append("<td>" + lblC_Denied_2HCnt.Text + "</td>");
        sb.Append("<td>" + lblC_Denied_3HCnt.Text + "</td>");
        sb.Append("<td>" + lblC_Denied_4HCnt.Text + "</td>");
        sb.Append("<td>" + lblC_Denied_5HCnt.Text + "</td>");
        sb.Append("<td>" + lblC_Denied_6HCnt.Text + "</td>");
        sb.Append("<td>" + lblC_Denied_7HCnt.Text + "</td>");
        sb.Append("<td>" + lblC_Denied_OldPolicyCnt.Text + "</td>");
        sb.Append("<td>" + lblC_Denied_8HCnt.Text + "</td>");
        sb.Append("<td>" + lblC_Denied_GrandTotalCnt.Text + "</td>");
        sb.Append("</tr>");

        sb.Append("<tr>");
        sb.Append("<td rowspan='2'>" + "8" + "</td>");
        sb.Append("<td rowspan='2'>" + "Paid Out (Bank Confirmed)" + "</td>");
        sb.Append("<td>" + "Nos." + "</td>");
        sb.Append("<td>" + lblC_Paid_HCnt.Text + "</td>");
        sb.Append("<td>" + lblC_Paid_2HCnt.Text + "</td>");
        sb.Append("<td>" + lblC_Paid_3HCnt.Text + "</td>");
        sb.Append("<td>" + lblC_Paid_4HCnt.Text + "</td>");
        sb.Append("<td>" + lblC_Paid_5HCnt.Text + "</td>");
        sb.Append("<td>" + lblC_Paid_6HCnt.Text + "</td>");
        sb.Append("<td>" + lblC_Paid_7HCnt.Text + "</td>");
        sb.Append("<td>" + lblC_Paid_OldPolicyCnt.Text + "</td>");
        sb.Append("<td>" + lblC_Paid_8HCnt.Text + "</td>");
        sb.Append("<td>" + lblC_Paid_GrandTotalCnt.Text + "</td>");
        sb.Append("</tr>");

        sb.Append("<tr>");
        sb.Append("<td>" + "Amt." + "</td>");
        sb.Append("<td>" + lblC_Paid_HAmt.Text + "</td>");
        sb.Append("<td>" + lblC_Paid_2HAmt.Text + "</td>");
        sb.Append("<td>" + lblC_Paid_3HAmt.Text + "</td>");
        sb.Append("<td>" + lblC_Paid_4HAmt.Text + "</td>");
        sb.Append("<td>" + lblC_Paid_5HAmt.Text + "</td>");
        sb.Append("<td>" + lblC_Paid_6HAmt.Text + "</td>");
        sb.Append("<td>" + lblC_Paid_7HAmt.Text + "</td>");
        sb.Append("<td>" + lblC_Paid_OldPolicyAmt.Text + "</td>");
        sb.Append("<td>" + lblC_Paid_8HAmt.Text + "</td>");
        sb.Append("<td>" + lblC_Paid_GrandTotalAmt.Text + "</td>");
        sb.Append("</tr>");


        string SSxml = sbTop.ToString() + sb.ToString() + bottom;
        return SSxml;
    }
}