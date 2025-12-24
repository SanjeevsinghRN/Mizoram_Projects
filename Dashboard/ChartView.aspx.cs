using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Web;
using System.Web.UI;

public partial class DashBoard_ChartView : System.Web.UI.Page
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
                if (!(Session["userRole"].ToString().Equals("DashBoard Viewer") ||  Session["userRole"].ToString().Equals("Master Viewer")))
                {
                    Response.Redirect("~/UserManagement/Logout.aspx");
                }

                if (!IsPostBack)
                {
                    GetHospitalOwnerType();
                    getPreauthStatusYearPrefix();
                    GetPreauthStatus();
                    GetPreauthStatusYearly_Bar();

                    getWeeklyReport_LineChart();
                    getWeeklyReport_BarChart();
                    getSpecilaity_BarChart();
                    //getSpecilaity_PieChart();

                    GetPreauth_Zone_OwnerType();
                    GetPreauth_Zone_ServiceType();

                    GetTNPopulation();

                    //getChartSample();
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

    private void getWeeklyReport_LineChart()
    {

        objReportBAL = new ReportBAL();
        DataTable dt = new DataTable();
        dt = objReportBAL.get_WeeklyReport("weekwise", "11/01/2017");

        String chart = "";
        // You can change your chart height by modify height value
        chart = "<canvas id=\"line-chart\" width =\"98%\" height=\"40\"></canvas>";
        chart += "<script>";
        chart += "new Chart(document.getElementById(\"line-chart\"),{ type: 'line', data:{labels: [";

        // more details in x-axis
        for (int i = 0; i < 60; i++)
            chart += i.ToString() + ",";
        chart = chart.Substring(0, chart.Length - 1);

        chart += "],datasets: [ ";

        // put data from database to chart
        String value1 = "";
        String value2 = "";
        String value3 = "";
        String value4 = "";

        String label1 = "";
        String label2 = "";
        String label3 = "";
        String label4 = "";

        for (int i = 0; i < dt.Rows.Count; i++)
        {
            value1 += dt.Rows[i]["6H_Total"].ToString() + ",";
            value2 += dt.Rows[i]["7H_Total"].ToString() + ",";
            value3 += dt.Rows[i]["8H_Total"].ToString() + ",";
            value4 += dt.Rows[i]["9H_Total"].ToString() + ",";
        }
        value1 = value1.Substring(0, value1.Length - 1);
        value2 = value2.Substring(0, value2.Length - 1);
        value3 = value3.Substring(0, value3.Length - 1);
        value4 = value4.Substring(0, value4.Length - 1);

        label1 = "label: \"6H\",backgroundColor: \"#00a9e0\",borderColor: \"#00a9e0\",fill: false"; // Chart color
        label2 = "label: \"7H\",backgroundColor: \"#00e070\",borderColor: \"#00e070\",fill: false";
        label3 = "label: \"8H\",backgroundColor: \"#e0a800\",borderColor: \"#e0a800\",fill: false";
        label4 = "label: \"9H\",backgroundColor: \"#e00038\",borderColor: \"#e00038\",fill: false";

        chart += "{ data:[" + value1 + "]," + label1 + "},";
        chart += "{ data:[" + value2 + "]," + label2 + "},";
        chart += "{ data:[" + value3 + "]," + label3 + "},";
        chart += "{ data:[" + value4 + "]," + label4 + "}";

        chart += "]},"; //end dataset
        chart += "options: { title: { display: true,fontSize: 16,fontColor: \"#111\",text: 'Weekly PreAuth Approved Report'}}"; // Chart title
        chart += "});";
        chart += "</script>";

        ltChart.Text = chart;
    }

    private void getWeeklyReport_BarChart()
    {

        objReportBAL = new ReportBAL();
        DataTable dt = new DataTable();
        dt = objReportBAL.get_WeeklyReport("weekwise", "11/01/2017");

        String chart = "";
        // You can change your chart height by modify height value
        chart = "<canvas id=\"preauth-bar-chart\" width =\"98%\" height=\"40\"></canvas>";
        chart += "<script>";
        chart += "new Chart(document.getElementById(\"preauth-bar-chart\"),{ type: 'bar', data:{labels: [";

        // more details in x-axis
        for (int i = 0; i < 60; i++)
            chart += i.ToString() + ",";
        chart = chart.Substring(0, chart.Length - 1);

        chart += "],datasets: [ ";

        // put data from database to chart
        String value1 = "";
        String value2 = "";
        String value3 = "";
        String value4 = "";

        String label1 = "";
        String label2 = "";
        String label3 = "";
        String label4 = "";

        for (int i = 0; i < dt.Rows.Count; i++)
        {
            value1 += dt.Rows[i]["6H_Govt"].ToString() + ",";
            value2 += dt.Rows[i]["7H_Govt"].ToString() + ",";
            value3 += dt.Rows[i]["8H_Govt"].ToString() + ",";
            value4 += dt.Rows[i]["9H_Govt"].ToString() + ",";
        }
        value1 = value1.Substring(0, value1.Length - 1);
        value2 = value2.Substring(0, value2.Length - 1);
        value3 = value3.Substring(0, value3.Length - 1);
        value4 = value4.Substring(0, value4.Length - 1);

        label1 = "label: \"6H_Govt\",backgroundColor: \"#00a9e0\",borderColor: \"#3e95cd\",fill: true"; // Chart color
        label2 = "label: \"7H_Govt\",backgroundColor: \"#00e070\",borderColor: \"#3e95cd\",fill: true";
        label3 = "label: \"8H_Govt\",backgroundColor: \"#e0a800\",borderColor: \"#3e95cd\",fill: true";
        label4 = "label: \"9H_Govt\",backgroundColor: \"#e00038\",borderColor: \"#3e95cd\",fill: true";

        chart += "{ data:[" + value1 + "]," + label1 + "},";
        chart += "{ data:[" + value2 + "]," + label2 + "},";
        chart += "{ data:[" + value3 + "]," + label3 + "},";
        chart += "{ data:[" + value4 + "]," + label4 + "}";

        chart += "]},"; //end dataset
        chart += "options: { title: { display: true,fontSize: 16,fontColor: \"#111\",text: 'Weekly PreAuth Approved Report'}}"; // Chart title
        chart += "});";
        chart += "</script>";

        ltChartPrauth.Text = chart;
    }

    private void getSpecilaity_BarChart()
    {
        objReportBAL = new ReportBAL();
        DataTable dt = new DataTable();

        string year1 = "8";
        string year2 = "9";
        dt = objReportBAL.get_SpecialityWiseYearComparison("speciality", year1, year2);

        String chart = "";
        // You can change your chart height by modify height value
        chart = "<canvas id=\"speicality-bar-chart\" width =\"98%\" height=\"150%\"></canvas>";
        chart += "<script>";
        chart += "new Chart(document.getElementById(\"speicality-bar-chart\"),{ type: 'horizontalBar', data:{";

        // put data from database to chart
        String value1 = "";
        String label1 = "";
        String axisLabel = "";

        String value2 = "";
        String label2 = "";
               

        for (int i = 0; i < dt.Rows.Count; i++)
        {
            if (dt.Rows[i]["PKG_CATEGORY"].ToString().Length > 0)
            {
                axisLabel += "\""+ dt.Rows[i]["PKG_CATEGORY"].ToString() + "\",";
                value1 += dt.Rows[i]["Year1_Reported"].ToString() + ",";
                value2 += dt.Rows[i]["Year2_Reported"].ToString() + ",";
            }
        }

        axisLabel = axisLabel.Substring(0, axisLabel.Length - 1);        
        value1 = value1.Substring(0, value1.Length - 1);
        value2 = value2.Substring(0, value2.Length - 1);
        label1 = "label: \"" + year1 +"\",backgroundColor: 'rgba(255,99,132,1)',borderColor: 'rgba(255,99,132,1)',fill: false"; // Chart color
        label2 = "label: \"" + year2 + "\",backgroundColor: 'rgba(30, 169, 224, 0.8)',borderColor: 'rgba(30, 169, 224, 0.8)',fill: false";


        chart += "labels: [" + axisLabel + "],";
        chart += "datasets: [";
        chart += "{ data:[" + value1 + "]," + label1 + "},";
        chart += "{ data:[" + value2 + "]," + label2 + "}";
        chart += "]},"; //end dataset

        chart += "options: { title: { display: true,fontSize: 16,fontColor: \"#111\",text: 'Speciality Year Compare Report'}}"; // Chart title
        chart += "});";
        chart += "</script>";

        ltChartSpeciality.Text = chart;
    }


    private void getSpecilaity_PieChart()
    {
        objReportBAL = new ReportBAL();
        DataTable dt = new DataTable();
        dt = objReportBAL.get_SpecialityWiseYearComparison("speciality", "5", "6");

        String chart = "";
        // You can change your chart height by modify height value
        chart = "<canvas id=\"speicality-doughnut-chart\" width =\"98%\" height=\"100%\"></canvas>";
        chart += "<script>";
        chart += "new Chart(document.getElementById(\"speicality-doughnut-chart\"),{ type: 'doughnut', data:{";

        // put data from database to chart
        String value1 = "";
        String label1 = "";
        String axisLabel = "";

        for (int i = 0; i < dt.Rows.Count; i++)
        {
            if (dt.Rows[i]["PKG_CATEGORY"].ToString().Length > 0)
            {
                axisLabel += "\"" + dt.Rows[i]["PKG_CATEGORY"].ToString() + "\",";
                value1 += dt.Rows[i]["Total_Year_Reported"].ToString() + ",";
            }
        }

        axisLabel = axisLabel.Substring(0, axisLabel.Length - 1);
        value1 = value1.Substring(0, value1.Length - 1);
        //label1 = "label: \"CATEGORY\",backgroundColor: \"#00a9e0\",borderColor: \"#3e95cd\",fill: true"; // Chart color

        label1 = "backgroundColor: [\"#9ACD32\", \"#F4A460\",\"#00a9e0\",\"#E9DAC6\", \"#CBCBCB\",\"#ff2052\", \"#0008e0\",\"#00ee57\",\"#5d3f30\", \"#f5c721\", \"#746cc0\"]";

        chart += "labels: [" + axisLabel + "],";
        chart += "datasets: [";
        chart += "{ data:[" + value1 + "]," + label1 + "}";
        chart += "]},"; //end dataset

        chart += "options: { title: { display: true,fontSize: 16,fontColor: \"#111\",text: 'Speciality Year Compare Report'}}"; // Chart title
        chart += "});";
        chart += "</script>";

        ltChartSpecialityPie.Text = chart;
    }
    private void getChartSample()
    {

        objReportBAL = new ReportBAL();
        DataTable dt = new DataTable();
        dt = objReportBAL.get_WeeklyReport("weekwise", "11/01/2017");

        String chart = "";
        // You can change your chart height by modify height value
        chart = "<canvas id=\"line-sample-chart\" width =\"98%\" height=\"40\"></canvas>";
        chart += "<script>";
        chart += "new Chart(document.getElementById(\"line-sample-chart\"),{ type: 'line', data:{labels: [";

        // more details in x-axis
        for (int i = 0; i < 60; i++)
            chart += i.ToString() + ",";
        chart = chart.Substring(0, chart.Length - 1);

        chart += "],datasets: [{ data: [";

        // put data from database to chart
        String value = "";
        for (int i = 0; i < dt.Rows.Count; i++)
            value += dt.Rows[i]["6H_Govt"].ToString() + ",";
        value = value.Substring(0, value.Length - 1);

        chart += value;

        chart += "],label: \"6H_Govt\",borderColor: \"#3e95cd\",fill: true}"; // Chart color
        chart += "]},options: { title: { display: true,fontSize: 16,fontColor: \"#111\",text: 'Weekly PreAuth Approved Report'}}"; // Chart title
        chart += "});";
        chart += "</script>";

        ltChartSample.Text = chart;
    }
    public void GetHospitalOwnerType()
    {
        objReportBAL = new ReportBAL();
        try
        {

            string reportDate = DateTime.Now.AddDays(-1).ToString("dd-MM-yyyy");
            string reportTitle = "Preauth Submitted from 11-01-2012 to " + reportDate;
            
            DataTable dt = objReportBAL.get_HospitalOwnerType();

            String chart = "";
            // You can change your chart height by modify height value
            chart = "<canvas id=\"HospitalOwnerType-doughnut-chart\" width =\"98%\" height=\"40%\"></canvas>";
            chart += "<script>";
            chart += "new Chart(document.getElementById(\"HospitalOwnerType-doughnut-chart\"),{ type: 'doughnut', data:{";

            // put data from database to chart
            String value1 = "";
            String valueSetting1 = "";
            String axisLabel = "";

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                axisLabel += "\"" + dt.Rows[i]["OWNERTYPE"].ToString() + "\",";
                value1 += dt.Rows[i]["CASECOUNT"].ToString() + ",";
            }
            axisLabel = axisLabel.Substring(0, axisLabel.Length - 1);
            value1 = value1.Substring(0, value1.Length - 1);
            valueSetting1 = "backgroundColor: [\"#9ACD32\",\"#F4A460\"], borderColor: [\"#E9DAC6\",\"#CBCBCB\"],borderWidth: [1, 1],fill: false";

            chart += "labels: [" + axisLabel + "],";
            chart += "datasets: [";
            chart += "{ data:[" + value1 + "]," + valueSetting1 + "}";
            chart += "]},"; //end dataset

            chart += "options: { title: { display: true,fontSize: 16,fontColor: \"#111\",text: '" + reportTitle +"'}}"; // Chart title
            chart += "});";
            chart += "</script>";

            ltChart_HospitalOWnerType.Text = chart;
        }
        catch (Exception ex)
        {
        }
        finally
        {
            objReportBAL = null;
        }
    }

    public void getPreauthStatusYearPrefix()
    {
        objReportBAL = new ReportBAL();
        try
        {
            string reportDate = DateTime.Now.AddDays(-1).ToString("dd-MM-yyyy");
            string reportTitle = "Year Wise Preauth Approved from 11-01-2012 to " + reportDate;

            DataTable dt = objReportBAL.getPreauthStatusYearPrefix();

            String chart = "";
            // You can change your chart height by modify height value
            chart = "<canvas id=\"preauth-approved-line-chart\" width =\"98%\" height=\"40\"></canvas>";
            chart += "<script>";
            chart += "new Chart(document.getElementById(\"preauth-approved-line-chart\"),{ type: 'line', data:{";

            // put data from database to chart
            String value1 = "";
            String value2 = "";

            String label1 = "";
            String label2 = "";

            String axisLabel = "";

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                axisLabel += "\"" + dt.Rows[i]["PREFIX_STR"].ToString() + "\",";
                value1 += dt.Rows[i]["Approved_P"].ToString() + ",";
                value2 += dt.Rows[i]["Approved_G"].ToString() + ",";
            }
            axisLabel = axisLabel.Substring(0, axisLabel.Length - 1);

            value1 = value1.Substring(0, value1.Length - 1);
            value2 = value2.Substring(0, value2.Length - 1);

            label1 = "label: \"Private\",backgroundColor: 'rgba(255,99,132,1)',borderColor: 'rgba(255,99,132,1)',fill: false"; // Chart color
            label2 = "label: \"Govt\",backgroundColor: 'rgba(30, 169, 224, 0.8)',borderColor: 'rgba(30, 169, 224, 0.8)',fill: false";

            chart += "labels: [" + axisLabel + "],";
            chart += "datasets: [";
            chart += "{ data:[" + value1 + "]," + label1 + "},";
            chart += "{ data:[" + value2 + "]," + label2 + "}";

            chart += "]},"; //end dataset
            chart += "options: { title: { display: true,position:'top',fontSize: 16,fontColor: \"#111\",text:'" + reportTitle +"'}}"; // Chart title
            chart += "});";
            chart += "</script>";

            ltChart_OwnerType_PreauthApproved.Text = chart;
        }
        catch (Exception ex)
        {
        }
        finally
        {
            objReportBAL = null;
        }
    }

    public void GetPreauthStatus()
    {
        objReportBAL = new ReportBAL();
        try
        {
            string reportDate = DateTime.Now.AddDays(-1).ToString("dd-MM-yyyy");
            string reportTitle = "Status Wise Preauth from 11-01-2012 to " + reportDate;

            DataTable dt = objReportBAL.GetPreauthStatus();

            String chart = "";
            // You can change your chart height by modify height value
            chart = "<canvas id=\"preauth-pie-chart\" width =\"98%\" height=\"40\"></canvas>";
            chart += "<script>";
            chart += "new Chart(document.getElementById(\"preauth-pie-chart\"),{ type: 'pie', data:{";

            // put data from database to chart
            String value1 = "";
            String label1 = "";
            String axisLabel = "";

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                if (!(dt.Rows[i]["Status"].ToString().Equals("Approved_G") || dt.Rows[i]["Status"].ToString().Equals("Approved_P") || dt.Rows[i]["Status"].ToString().Equals("Submitted")))
                {
                    axisLabel += "\"" + dt.Rows[i]["Status"].ToString() + "\",";
                    value1 += dt.Rows[i]["TotalNoOfCases"].ToString() + ",";
                }
            }
            axisLabel = axisLabel.Substring(0, axisLabel.Length - 1);
            value1 = value1.Substring(0, value1.Length - 1);

            label1 = "backgroundColor: [\"#9ACD32\", \"#F4A460\",\"#00a9e0\",\"#E9DAC6\", \"#CBCBCB\",\"#ff2052\", \"#0008e0\",\"#00ee57\",\"#5d3f30\", \"#f5c721\", \"#746cc0\"]";

            chart += "labels: [" + axisLabel + "],";
            chart += "datasets: [";
            chart += "{ data:[" + value1 + "]," + label1 + "}";

            chart += "]},"; //end dataset
            chart += "options: { title: { display: true,position:'top',fontSize: 16,fontColor: \"#111\",text:'" + reportTitle + "'},legend:{display: false}}"; // Chart title
            chart += "});";
            chart += "</script>";

            ltChart_PreauthStaus.Text = chart;
        }
        catch (Exception ex)
        {
        }
        finally
        {
            objReportBAL = null;
        }
    }

    public void GetPreauthStatusYearly_Bar()
    {
        objReportBAL = new ReportBAL();
        try
        {
            string reportDate = DateTime.Now.AddDays(-1).ToString("dd-MM-yyyy");
            string reportTitle = "Year Wise Preauth Status from 11-01-2012 to " + reportDate;

            DataTable dt = objReportBAL.GetPreauthStatusYearly();

            String chart = "";
            // You can change your chart height by modify height value
            chart = "<canvas id=\"preauth-status-bar-chart\" width =\"98%\" height=\"40\"></canvas>";
            chart += "<script>";
            chart += "new Chart(document.getElementById(\"preauth-status-bar-chart\"),{ type: 'bar', data:{";

            // put data from database to chart
            String value1 = "";
            String value2 = "";
            String value3 = "";
            String value4 = "";
            String value5 = "";
            String value6 = "";
            String value7 = "";
            String value8 = "";
            String value9 = "";
            String value10 = "";

            String label1 = "";
            String label2 = "";
            String label3 = "";
            String label4 = "";
            String label5 = "";
            String label6 = "";
            String label7 = "";
            String label8 = "";
            String label9 = "";
            String label10 = "";

            String axisLabel = "";

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                if (!(dt.Rows[i]["Status"].ToString().Equals("Approved_G") || dt.Rows[i]["Status"].ToString().Equals("Approved_P")))
                {
                    axisLabel += "\"" + dt.Rows[i]["Status"].ToString() + "\",";
                    value1 += dt.Rows[i]["H_CNT"].ToString() + ",";
                    value2 += dt.Rows[i]["2H_CNT"].ToString() + ",";
                    value3 += dt.Rows[i]["3H_CNT"].ToString() + ",";
                    value4 += dt.Rows[i]["4H_CNT"].ToString() + ",";
                    value5 += dt.Rows[i]["5H_CNT"].ToString() + ",";
                    value6 += dt.Rows[i]["6H_CNT"].ToString() + ",";
                    value7 += dt.Rows[i]["7H_CNT"].ToString() + ",";
                    value8 += dt.Rows[i]["8H_CNT"].ToString() + ",";
                    value9 += dt.Rows[i]["9H_CNT"].ToString() + ",";
                    value10 += dt.Rows[i]["X_CNT"].ToString() + ",";
                    //value10 += dt.Rows[i]["10H_CNT"].ToString() + ",";
                }
            }
            axisLabel = axisLabel.Substring(0, axisLabel.Length - 1);

            value1 = value1.Substring(0, value1.Length - 1);
            value2 = value2.Substring(0, value2.Length - 1);
            value3 = value3.Substring(0, value3.Length - 1);
            value4 = value4.Substring(0, value4.Length - 1);
            value5 = value5.Substring(0, value5.Length - 1);
            value6 = value6.Substring(0, value6.Length - 1);
            value7 = value7.Substring(0, value7.Length - 1);
            value8 = value8.Substring(0, value8.Length - 1);
            value9 = value9.Substring(0, value9.Length - 1);
            value10 = value10.Substring(0, value10.Length - 1);
            //value10 = value10.Substring(0, value10.Length - 1);

            label1 = "label: \"H\",backgroundColor: 'rgba(255,99,132,1)',borderColor: '#eee',fill: false"; // Chart color
            label2 = "label: \"2H\",backgroundColor: 'rgba(30, 169, 224, 0.8)',borderColor: 'rgba(30, 169, 224, 0.8)',fill: false";
            label3 = "label: \"3H\",backgroundColor: 'rgba(155,9,127,1)',borderColor: '#eee',fill: false"; // Chart color
            label4 = "label: \"4H\",backgroundColor: 'rgba(70, 169, 24, 0.8)',borderColor: 'rgba(30, 169, 224, 0.8)',fill: false";
            label5 = "label: \"5H\",backgroundColor: 'rgba(140, 90, 44, 3)',borderColor: '#eee',fill: false"; // Chart color
            label6 = "label: \"6H\",backgroundColor: 'rgba(180, 69, 59, 0.8)',borderColor: 'rgba(30, 169, 224, 0.8)',fill: false";
            label7 = "label: \"7H\",backgroundColor: 'rgba(253, 70, 70, 2)',borderColor: '#eee',fill: false"; // Chart color
            label8 = "label: \"8H\",backgroundColor: 'rgba(170, 178, 124, 2)',borderColor: 'rgba(30, 169, 224, 0.8)',fill: false";
            label9 = "label: \"9H\",backgroundColor: 'rgba(255,99,132,1)',borderColor: '#eee',fill: false"; // Chart color
            label10 = "label: \"XH\",backgroundColor: 'rgba(255,99,132,1)',borderColor: '#eee',fill: false";
            //label10 = "label: \"10H\",backgroundColor: 'rgba(30, 169, 224, 0.8)',borderColor: 'rgba(30, 169, 224, 0.8)',fill: false";

            chart += "labels: [" + axisLabel + "],";
            chart += "datasets: [";
            chart += "{ data:[" + value1 + "]," + label1 + "},";
            chart += "{ data:[" + value2 + "]," + label2 + "},";
            chart += "{ data:[" + value3 + "]," + label3 + "},";
            chart += "{ data:[" + value4 + "]," + label4 + "},";
            chart += "{ data:[" + value5 + "]," + label5 + "},";
            chart += "{ data:[" + value6 + "]," + label6 + "},";
            chart += "{ data:[" + value7 + "]," + label7 + "},";
            chart += "{ data:[" + value8 + "]," + label8 + "},";
            chart += "{ data:[" + value9 + "]," + label9 + "},";
            chart += "{ data:[" + value10 + "]," + label10 + "}";
            //chart += "{ data:[" + value10 + "]," + label10 + "}";

            chart += "]},"; //end dataset
            chart += "options: { title: { display: true,position:'top',fontSize: 16,fontColor: \"#111\",text:'" + reportTitle +"'}}"; // Chart title
            chart += "});";
            chart += "</script>";

            ltChart_PreauthStaus_bar.Text = chart;
        }
        catch (Exception ex)
        {
        }
        finally
        {
            objReportBAL = null;
        }
    }

    private void GetPreauth_Zone_OwnerType()
    {
        string reportDate = DateTime.Now.AddDays(-1).ToString("dd-MM-yyyy");
        string reportTitle = "Zone wise Ownertype wise Preauth Submitted from 11-01-2012 to " + reportDate;

        objReportBAL = new ReportBAL();
        DataTable dt = new DataTable();
        dt = objReportBAL.GetPreauth_Zone_OwnerType();

        String chart = "";
        // You can change your chart height by modify height value
        chart = "<canvas id=\"preauth-zone-ownertype-bar-chart\" width =\"98%\" height=\"150%\"></canvas>";
        chart += "<script>";
        chart += "new Chart(document.getElementById(\"preauth-zone-ownertype-bar-chart\"),{ type: 'horizontalBar', data:{";

        // put data from database to chart
        String value1 = "";
        String value2 = "";
        String label1 = "";
        String label2 = "";
        String axisLabel = "";

        for (int i = 0; i < dt.Rows.Count; i++)
        {
            axisLabel += "\"" + dt.Rows[i]["LOC"].ToString() + "\",";
            value1 += dt.Rows[i]["PrivateLimited"].ToString() + ",";
            value2 += dt.Rows[i]["Government"].ToString() + ",";
        }
        axisLabel = axisLabel.Substring(0, axisLabel.Length - 1);
        value1 = value1.Substring(0, value1.Length - 1);
        value2 = value2.Substring(0, value2.Length - 1);
        label1 = "label: \"Private Limited\",backgroundColor: 'rgba(255,99,132,1)',borderColor: \"#3e95cd\",fill: false";
        label2 = "label: \"Government\",backgroundColor: 'rgba(30,169,224,0.8)',borderColor: \"#3e95cd\",fill: false";


        chart += "labels: [" + axisLabel + "],";
        chart += "datasets: [";
        chart += "{ data:[" + value1 + "]," + label1 + "},";
        chart += "{ data:[" + value2 + "]," + label2 + "}";
        chart += "]},"; //end dataset

        chart += "options: { title: { display: true,fontSize: 16,fontColor: \"#111\",text: '" + reportTitle +"'}}"; // Chart title
        chart += "});";
        chart += "</script>";

        ltChartPreauthZoneOwnerType.Text = chart;
    }

    private void GetPreauth_Zone_ServiceType()
    {
        string reportDate = DateTime.Now.AddDays(-1).ToString("dd-MM-yyyy");
        string reportTitle = "Zone wise Servicetype wise Preauth Submitted from 11-01-2012 to " + reportDate;

        objReportBAL = new ReportBAL();
        DataTable dt = new DataTable();
        dt = objReportBAL.GetPreauth_Zone_ServiceType();

        String chart = "";
        // You can change your chart height by modify height value
        chart = "<canvas id=\"preauth-zone-servicetype-bar-chart\" width =\"98%\" height=\"100%\"></canvas>";
        chart += "<script>";
        chart += "new Chart(document.getElementById(\"preauth-zone-servicetype-bar-chart\"),{ type: 'horizontalBar', data:{";

        // put data from database to chart
        String value1 = "";
        String value2 = "";
        String value3 = "";
        String label1 = "";
        String label2 = "";
        String label3 = "";
        String axisLabel = "";

        for (int i = 0; i < dt.Rows.Count; i++)
        {
            axisLabel += "\"" + dt.Rows[i]["LOC"].ToString() + "\",";
            value1 += dt.Rows[i]["DME"].ToString() + ",";
            value2 += dt.Rows[i]["DMS"].ToString() + ",";
            value3 += dt.Rows[i]["DPH"].ToString() + ",";
        }
        axisLabel = axisLabel.Substring(0, axisLabel.Length - 1);
        value1 = value1.Substring(0, value1.Length - 1);
        value2 = value2.Substring(0, value2.Length - 1);
        value3 = value3.Substring(0, value3.Length - 1);
        label1 = "label: \"DME\",backgroundColor: 'rgba(255,99,132,1)',borderColor: \"#3e95cd\",fill: false";
        label2 = "label: \"DMS\",backgroundColor: 'rgba(30,169,224,0.8)',borderColor: \"#3e95cd\",fill: false";
        label3 = "label: \"DPH\",backgroundColor: 'rgba(130, 19, 24, 1)',borderColor: \"#3e95cd\",fill: false";


        chart += "labels: [" + axisLabel + "],";
        chart += "datasets: [";
        chart += "{ data:[" + value1 + "]," + label1 + "},";
        chart += "{ data:[" + value2 + "]," + label2 + "},";
        chart += "{ data:[" + value3 + "]," + label3 + "}";
        chart += "]},"; //end dataset

        chart += "options: { title: { display: true,fontSize: 16,fontColor: \"#111\",text: '" + reportTitle +"'}}"; // Chart title
        chart += "});";
        chart += "</script>";

        ltChartPreauthZoneServiceType.Text = chart;
    }

    private void GetTNPopulation()
    {
        objReportBAL = new ReportBAL();
        DataTable dt = new DataTable();
        dt = objReportBAL.GetTNPopulation();

        String chart = "";
        // You can change your chart height by modify height value
        chart = "<canvas id=\"TNPopulation-bar-chart\" width =\"98%\" height=\"100%\"></canvas>";
        chart += "<script>";
        chart += "new Chart(document.getElementById(\"TNPopulation-bar-chart\"),{ type: 'horizontalBar', data:{";

        // put data from database to chart
        String value1 = "";
        String value2 = "";
        String label1 = "";
        String label2 = "";
        String axisLabel = "";

        for (int i = 0; i < dt.Rows.Count; i++)
        {
            axisLabel += "\"" + dt.Rows[i]["Payer_Zone"].ToString() + "\",";
            value1 += dt.Rows[i]["TNPopulation"].ToString() + ",";
            value2 += dt.Rows[i]["CMCHISLives"].ToString() + ",";
        }
        axisLabel = axisLabel.Substring(0, axisLabel.Length - 1);
        value1 = value1.Substring(0, value1.Length - 1);
        value2 = value2.Substring(0, value2.Length - 1);
        label1 = "label: \"TN Population as per Census 2011\",backgroundColor: 'rgba(255,99,132,1)',borderColor: \"#3e95cd\",fill: false";
        label2 = "label: \"CMCHIS Beneficiaries\",backgroundColor: 'rgba(30,169,224,0.8)',borderColor: \"#3e95cd\",fill: false";


        chart += "labels: [" + axisLabel + "],";
        chart += "datasets: [";
        chart += "{ data:[" + value1 + "]," + label1 + "},";
        chart += "{ data:[" + value2 + "]," + label2 + "}";
        chart += "]},"; //end dataset

        chart += "options: { title: { display: true,fontSize: 16,fontColor: \"#111\",text: 'CMCHIS Beneficiaries Population'}}"; // Chart title
        chart += "});";
        chart += "</script>";

        ltChartTNPopulation.Text = chart;
    }
}