using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Globalization;
using System.Configuration;
using System.Web.Script.Serialization;
using System.Collections.Generic;

public partial class DashBoard_HospitalGeoTag : System.Web.UI.Page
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

    private void getReport()
    {
        string entitycode = Session["entitycode"].ToString();
        DataTable dt = new NewEntityBAL().getHospitalGeoDetails(entitycode);
       
        rptMarkers.DataSource = dt;
        rptMarkers.DataBind();
    }
    
}