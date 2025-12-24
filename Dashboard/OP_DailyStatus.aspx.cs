using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Globalization;
using System.Configuration;

public partial class Dashboard_OP_DailyStatus : System.Web.UI.Page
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
            if (!IsPostBack)
            {
                getReport();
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
    protected bool Validation()
    {
        LblMessage.Text = "";

        return true;
    }

    private void getReport()
    {
        string fromDate = string.Empty;

        if (Validation())
        {
            objReportBAL = new ReportBAL();
            DataTable dt = new DataTable();
            dt = objReportBAL.get_dailyDCPreauthStatusReport();

            DataTable dtC = new DataTable();
            dtC = objReportBAL.get_dailyDCClaimsStausReport();

            if (dt.Rows.Count > 0)
            {
                lblReceived_Today_No.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[0]["Received_Today_No"].ToString()));
                lblReceived_Previous_No.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[0]["Received_Previous_No"].ToString()));

                lblReceived_Govt_No.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[0]["govReceived_Today_No"].ToString()));
                lblReceived_Pvt_No.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[0]["pvtReceived_Today_No"].ToString()));

                lblReceived_Cumulative_No.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[0]["Received_Cumulative_No"].ToString()));

                lblApproved_Today_No.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[0]["Approved_Today_No"].ToString()));
                lblApproved_Today_Amt.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[0]["Approved_Today_Amt"].ToString()));
                lblApproved_Previous_No.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[0]["Approved_Previous_No"].ToString()));
                lblApproved_Previous_Amt.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[0]["Approved_Previous_Amt"].ToString()));


                lblApproved_Govt_App_No.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[0]["govApproved_Today_No"].ToString()));
                lblApproved_Govt_Amt.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[0]["govApproved_Today_Amt"].ToString()));

                lblApproved_Pvt_App_No.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[0]["pvtApproved_Today_No"].ToString()));
                lblApproved_Pvt_Amt.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[0]["pvtApproved_Today_Amt"].ToString()));


                lblApproved_Cumulative_No.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[0]["Approved_Cumulative_No"].ToString()));
                lblApproved_Cumulative_Amt.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[0]["Approved_Cumulative_Amt"].ToString()));

                lblHospRelQry_Today_No.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[0]["HospRelQry_Today_No"].ToString()));
                lblHospRelQry_Previous_No.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[0]["HospRelQry_Previous_No"].ToString()));

                lblHospRelQry_Govt_No.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[0]["govHospRelQry_Today_No"].ToString()));
                lblHospRelQry_Pvt_No.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[0]["pvtHospRelQry_Today_No"].ToString()));

                lblHospRelQry_Cumulative_No.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[0]["HospRelQry_Cumulative_No"].ToString()));

                lblInProcess_Today_No.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[0]["InProcess_Today_No"].ToString()));
                lblInProcess_Previous_No.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[0]["InProcess_Previous_No"].ToString()));

                lblInProcess_Govt_No.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[0]["govInProcess_Today_No"].ToString()));
                lblInProcess_Pvt_No.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[0]["pvtInProcess_Today_No"].ToString()));

                lblInProcess_Cumulative_No.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[0]["InProcess_Cumulative_No"].ToString()));

                lblCancelled_Today_No.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[0]["Cancelled_Today_No"].ToString()));
                lblCancelled_Previous_No.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[0]["Cancelled_Previous_No"].ToString()));

                lblCancelled_Govt_No.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[0]["govCancelled_Today_No"].ToString()));
                lblCancelled_pvt_No.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[0]["pvtCancelled_Today_No"].ToString()));

                lblCancelled_Cumulative_No.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[0]["Cancelled_Cumulative_No"].ToString()));


                lblApproved_Today_No_P.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[0]["Approved_Today_No"].ToString()));
                lblApproved_Today_Amt_P.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[0]["Approved_Today_Amt"].ToString()));
                lblApproved_Previous_No_P.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[0]["Approved_Previous_No"].ToString()));
                lblApproved_Previous_Amt_P.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[0]["Approved_Previous_Amt"].ToString()));

                lblApproved_Govt_No_P.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[0]["govApproved_Today_No"].ToString()));
                lblApproved_Govt_Amt_P.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[0]["govApproved_Today_Amt"].ToString()));

                lblApproved_Pvt_No_P.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[0]["pvtApproved_Today_No"].ToString()));
                lblApproved_pvt_Amt_P.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[0]["pvtApproved_Today_Amt"].ToString()));


                lblApproved_Cumulative_Amt_P.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[0]["Approved_Cumulative_Amt"].ToString()));
                lblApproved_Cumulative_No_P.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[0]["Approved_Cumulative_No"].ToString()));

            }

            if (dtC.Rows.Count > 0)
            {
                lblReceived_Today_No_C.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["Received_Today_No"].ToString()));
                lblReceived_Previous_No_C.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["Received_Previous_No"].ToString()));
                lblReceived_Cumulative_No_C.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["Received_Cumulative_No"].ToString()));
                lblReceived_Today_Amt_C.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["Received_Today_Amt"].ToString()));
                lblReceived_Previous_Amt_C.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["Received_Previous_Amt"].ToString()));
                lblReceived_Cumulative_Amt_C.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["Received_Cumulative_Amt"].ToString()));


                lblReceived_Govt_No_C.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["GOVReceived_Today_No"].ToString()));
                lblReceived_Govt_Amt_C.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["GOVReceived_Today_Amt"].ToString()));
                lblReceived_Pvt_No_C.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["PVTReceived_Today_No"].ToString()));
                lblReceived_Pvt_Amt_C.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["PVTReceived_Today_Amt"].ToString()));

                lblApproved_Today_No_C.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["Approved_Today_No"].ToString()));
                lblApproved_Previous_No_C.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["Approved_Previous_No"].ToString()));
                lblApproved_Cumulative_No_C.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["Approved_Cumulative_No"].ToString()));
                lblApproved_Today_Amt_C.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["Approved_Today_Amt"].ToString()));
                lblApproved_Previous_Amt_C.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["Approved_Previous_Amt"].ToString()));
                lblApproved_Cumulative_Amt_C.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["Approved_Cumulative_Amt"].ToString()));

                lblApproved_Govt_No_CL.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["GOVApproved_Today_No"].ToString()));
                lblApproved_Pvt_No_CL.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["PVTApproved_Today_No"].ToString()));

                lblApproved_Govt_Amt_C.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["GOVApproved_Today_Amt"].ToString()));
                lblApproved_pvt_Amt_C.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["PVTApproved_Today_Amt"].ToString()));

                lblNMI_Today_No_C.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["NMI_Today_No"].ToString()));
                lblNMI_Previous_No_C.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["NMI_Previous_No"].ToString()));

                lblNMI_Govt_No_C.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["GOVNMI_Today_No"].ToString()));
                lblNMI_pvt_No_C.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["PVTNMI_Today_No"].ToString()));

                lblNMI_Cumulative_No_C.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["NMI_Cumulative_No"].ToString()));

                lblInProcess_Today_No_C.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["InProcess_Today_No"].ToString()));
                lblInProcess_Previous_No_C.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["InProcess_Previous_No"].ToString()));

                lblInProcess_Govt_No_C.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["GOVInProcess_Today_No"].ToString()));
                lblInProcess_pvt_No_C.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["PVTInProcess_Today_No"].ToString()));

                lblInProcess_CumulativeNo_C.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["InProcess_CumulativeNo"].ToString()));

                lblDenied_Today_No_C.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["Denied_Today_No"].ToString()));
                lblDenied_Previous_No_C.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["Denied_Previous_No"].ToString()));

                lblDenied_Govt_No_C.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["GOVDenied_Today_No"].ToString()));
                lblDenied_Pvt_No_C.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["PVTDenied_Today_No"].ToString()));

                lblDenied_CumulativeNo_C.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["Denied_CumulativeNo"].ToString()));

                lblPaidOut_Today_No.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["PaidOut_Today_No"].ToString()));
                lblPaidOut_Previous_No.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["PaidOut_Previous_No"].ToString()));
                lblPaidOut_Cumulative_No.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["PaidOut_Cumulative_No"].ToString()));
                lblPaidOut_Today_Amt.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["PaidOut_Today_Amt"].ToString()));
                lblPaidOut_Previous_Amt.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["PaidOut_Previous_Amt"].ToString()));
                lblPaidOut_Cumulative_Amt.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["PaidOut_Cumulative_Amt"].ToString()));


                lblPaidOut_Govt_No.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["GOVPaidOut_Today_No"].ToString()));
                lblPaidOut_Govt_Amt.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["GOVPaidOut_Today_Amt"].ToString()));

                lblPaidOut_Pvt_No.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["PVTPaidOut_Today_No"].ToString()));
                lblPaidOut_Pvt_Amt.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["PVTPaidOut_Today_Amt"].ToString()));
            }

        }
    }

}