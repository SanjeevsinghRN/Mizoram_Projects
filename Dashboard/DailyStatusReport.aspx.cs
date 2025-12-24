using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Globalization;
using System.Configuration;
public partial class Dashboard_DailyStatusReport : System.Web.UI.Page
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
            dt = objReportBAL.get_dailyPreauthStatusReport();

            DataTable dtC = new DataTable();
            dtC = objReportBAL.get_dailyClaimsStausReport();

            if (dt.Rows.Count > 0)
            {
                lblReceived_Today_No.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[0]["Received_Today_No"].ToString()));
                lblReceived_Previous_No.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[0]["Received_Previous_No"].ToString()));
                lblReceived_Cumulative_No.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[0]["Received_Cumulative_No"].ToString()));

                lblApproved_Today_No.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[0]["Approved_Today_No"].ToString()));
                lblApproved_Today_Amt.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[0]["Approved_Today_Amt"].ToString()));
                lblApproved_Previous_No.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[0]["Approved_Previous_No"].ToString()));
                lblApproved_Previous_Amt.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[0]["Approved_Previous_Amt"].ToString()));
                lblApproved_Cumulative_No.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[0]["Approved_Cumulative_No"].ToString()));
                lblApproved_Cumulative_Amt.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[0]["Approved_Cumulative_Amt"].ToString()));

                lblHospRelQry_Today_No.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[0]["HospRelQry_Today_No"].ToString()));
                lblHospRelQry_Previous_No.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[0]["HospRelQry_Previous_No"].ToString()));
                lblHospRelQry_Cumulative_No.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[0]["HospRelQry_Cumulative_No"].ToString()));

                lblInProcess_Today_No.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[0]["InProcess_Today_No"].ToString()));
                lblInProcess_Previous_No.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[0]["InProcess_Previous_No"].ToString()));
                lblInProcess_Cumulative_No.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[0]["InProcess_Cumulative_No"].ToString()));

                lblCancelled_Today_No.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[0]["Cancelled_Today_No"].ToString()));
                lblCancelled_Previous_No.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[0]["Cancelled_Previous_No"].ToString()));
                lblCancelled_Cumulative_No.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[0]["Cancelled_Cumulative_No"].ToString()));


                lblApproved_Today_No_P.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[0]["Approved_Today_No"].ToString()));
                lblApproved_Today_Amt_P.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[0]["Approved_Today_Amt"].ToString()));
                lblApproved_Previous_No_P.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[0]["Approved_Previous_No"].ToString()));
                lblApproved_Previous_Amt_P.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dt.Rows[0]["Approved_Previous_Amt"].ToString()));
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

                lblApproved_Today_No_C.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["Approved_Today_No"].ToString())); 
                lblApproved_Previous_No_C.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["Approved_Previous_No"].ToString())); 
                lblApproved_Cumulative_No_C.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["Approved_Cumulative_No"].ToString())); 
                lblApproved_Today_Amt_C.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["Approved_Today_Amt"].ToString()));
                lblApproved_Previous_Amt_C.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["Approved_Previous_Amt"].ToString()));
                lblApproved_Cumulative_Amt_C.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["Approved_Cumulative_Amt"].ToString()));

                lblNMI_Today_No_C.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["NMI_Today_No"].ToString())); 
                lblNMI_Previous_No_C.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["NMI_Previous_No"].ToString())); 
                lblNMI_Cumulative_No_C.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["NMI_Cumulative_No"].ToString())); 
                
                lblInProcess_Today_No_C.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["InProcess_Today_No"].ToString())); 
                lblInProcess_Previous_No_C.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["InProcess_Previous_No"].ToString()));
                lblInProcess_CumulativeNo_C.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["InProcess_CumulativeNo"].ToString())); 
                
                lblDenied_Today_No_C.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["Denied_Today_No"].ToString())); 
                lblDenied_Previous_No_C.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["Denied_Previous_No"].ToString())); 
                lblDenied_CumulativeNo_C.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["Denied_CumulativeNo"].ToString()));
                
                lblPaidOut_Today_No.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["PaidOut_Today_No"].ToString())); 
                lblPaidOut_Previous_No.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["PaidOut_Previous_No"].ToString())); 
                lblPaidOut_Cumulative_No.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["PaidOut_Cumulative_No"].ToString()));
                lblPaidOut_Today_Amt.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["PaidOut_Today_Amt"].ToString()));
                lblPaidOut_Previous_Amt.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["PaidOut_Previous_Amt"].ToString()));
                lblPaidOut_Cumulative_Amt.Text = String.Format(new CultureInfo("hi-IN", false), "{0:n0}", Convert.ToDouble(dtC.Rows[0]["PaidOut_Cumulative_Amt"].ToString()));
            }

        }
    }
}