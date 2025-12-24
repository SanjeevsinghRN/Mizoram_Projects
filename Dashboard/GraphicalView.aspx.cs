using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
//using System.Xml.Linq;
using System.Data.SqlClient;
using System.Text;
using System.Drawing;

public partial class Dashboard_GraphicalView : System.Web.UI.Page
{
    GraphBAL objGraphBAL = new GraphBAL();
    string yestDate = string.Empty;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] == null)
        {
            //Response.Redirect("~/hConnect/LoginPPN.aspx");
            logout.Visible = false;
        }
        //else
        //{
        //    yestDate = " as on " + DateTime.Now.AddDays(-1.0).ToString("dd/MM/yyyy");
        //    if (Session["userRole"].ToString().Equals("DashBoard Viewer") || Session["userRole"].ToString().Equals("Master Viewer"))
        //    {

        //    }
        //    else
        //    {
        //        Response.Redirect("~/UserManagement/Logout.aspx");
        //    }
        //lblDate.Text = DateTime.Today.ToString("dd/MM/yyyy");
        //lblDate.Text =  DateTime.Now.AddDays(-1.0).ToString("dd/MM/yyyy"); 
        if (!IsPostBack)
            {
                
                FillZone();
                getAffHospitals();
                CMCHISTNPopulation();
                // ddlDistrict.Items.FindByText("CHENNAI").Selected = true;
                //FillZoneGrid(ddlDistrict.SelectedItem.Text.ToString());
                //ddlGender.Items.FindByText("Male").Selected = true;
                //FillGenderGrid(ddlGender.SelectedItem.Text.ToString());
            }
        //}
    }
    private void FillZone()
    {
        ZoneBAL objZoneBAL = new ZoneBAL();
        DataTable zonedt = null;

        try
        {
            ddlDistrict.Items.Clear();
            ddlDistrictHosp.Items.Clear();
            string payercode = "T_18193";
            if (Cache["AffZone"] == null)
            {
                objZoneBAL.GetAffZone();
            }
            zonedt = new DataTable();
            zonedt = (DataTable)Cache["AffZone"];
            int i = 0;
            ddlDistrict.Items.Insert(i, "ALL");
            ddlDistrict.Items[i].Value = "0";
            ddlDistrictHosp.Items.Insert(i, "ALL");
            ddlDistrictHosp.Items[i].Value = "0";

            foreach (DataRow row in zonedt.Rows)
            {
                if (row["PAYERCODE"].ToString().Equals(payercode))
                {
                    string[] Zonename = row["ZONENAME"].ToString().Split('|');
                    for (i = 0; i < Zonename.Length; i++)
                    {
                        ddlDistrict.Items.Insert(i + 1, Zonename[i]);
                        ddlDistrict.Items[i + 1].Value = Zonename[i];
                        ddlDistrictHosp.Items.Insert(i + 1, Zonename[i]);
                        ddlDistrictHosp.Items[i + 1].Value = Zonename[i];
                    }
                    break;
                }
            }
        }
        catch (Exception ex)
        {
            //throw ex;
        }
    }
    protected void lnk_BarGraph_Click(object sender, EventArgs e)
    {
        bar_lt.Visible = true;
        column_lt.Visible = false;
        pie_lt.Visible = false;
        pie_lt1.Visible = false;
        Pie_Chart.Visible = false;
        Main_Chart.Visible = true;
        lnk_BarGraph.ForeColor = Color.Red;
        lnk_ColumnGraph.ForeColor = Color.Blue;
        lnk_PieChart.ForeColor = Color.Blue;
    }
    protected void lnk_ColumnGraph_Click(object sender, EventArgs e)
    {
        bar_lt.Visible = false;
        column_lt.Visible = true;
        pie_lt.Visible = false;
        pie_lt1.Visible = false;
        Pie_Chart.Visible = false;
        Main_Chart.Visible = true;
        lnk_BarGraph.ForeColor = Color.Blue;
        lnk_ColumnGraph.ForeColor = Color.Red;
        lnk_PieChart.ForeColor = Color.Blue;
    }
    protected void lnk_PieChart_Click(object sender, EventArgs e)
    {
        bar_lt.Visible = false;
        column_lt.Visible = false;
        pie_lt.Visible = true;
        pie_lt1.Visible = true;
        Pie_Chart.Visible = true;
        Main_Chart.Visible = false;
        lnk_BarGraph.ForeColor = Color.Blue;
        lnk_ColumnGraph.ForeColor = Color.Blue;
        lnk_PieChart.ForeColor = Color.Red;
    }
    protected void Population_Menu_Click(object sender, EventArgs e)
    {  
        try
        {    
        CMCHISTNPopulation();
            //header = new string[] { "string:Payer Zone", "number:CMCHISTN Live", "number:TN Population" };
            //col = new string[] { "string:Payer_Zone", "number:CMCHISLives", "number:TNPopulation" };
            //headerTitle = "Hospital Count";
            //hAxisTitle = "Payer Zone";
            //Chart_BubbleChart_Bind(header, col, dsChartData, headerTitle, hAxisTitle);
        }
        catch (Exception ex)
        { }
    }

    private void CMCHISTNPopulation()
    {
        try
        {
            bar_lt.Text = string.Empty;
            column_lt.Text = string.Empty;
            pie_lt.Text = string.Empty;
            pie_lt1.Text = string.Empty;
            Graph_Menu.Visible = true;
            Pie_Chart.Visible = false;
            Main_Chart.Visible = true;
            drp_procedurewise.Visible = false;
            HospitalOwnership.Visible = false;
            CallCenterModule.Visible = false;
            bar_lt.Visible = true;
            Population_Menu.ForeColor = Color.Red;
            ZonewiseHospitalSub_Menu.ForeColor = Color.Blue;
            ZonewiseHospitalApp_Menu.ForeColor = Color.Blue;
            ZonewiseHospitalSubApp_Menu.ForeColor = Color.Blue;
            ProcedureApp_Menu.ForeColor = Color.Blue;
            Statuswise_Menu.ForeColor = Color.Blue;
            Hospitalwise_Menu.ForeColor = Color.Blue;
            CallCentreComplaint_Menu.ForeColor = Color.Blue;

            lnk_BarGraph.ForeColor = Color.Red;
            lnk_ColumnGraph.ForeColor = Color.Blue;
            lnk_PieChart.ForeColor = Color.Blue;
            DataTable dsChartData = objGraphBAL.FillChart_CMCHISTNPopulation();
            string[] header = new string[] { "string:Payer Zone", "number:CMCHIS Beneficiaries", "number:TN Population( Count of population as per Census 2011 )" };
            string[] col = { "string:Payer_Zone", "number:CMCHISLives", "number:TNPopulation" };
            string headerTitle = "Graphical Representation of CMCHIS Beneficiaries with District Population" + yestDate;
            string hAxisTitle = "Payer Zone";
            Chart_ColumnGraph_Bind(header, col, dsChartData, headerTitle, hAxisTitle);

            header = new string[] { "string:Payer Zone", "number:CMCHIS Beneficiaries", "number:TN Population( Count of population as per Census 2011 )" };
            col = new string[] { "string:Payer_Zone", "number:CMCHISLives", "number:TNPopulation" };
            headerTitle = "Graphical Representation of CMCHIS Beneficiaries with District Population" + yestDate;
            hAxisTitle = "Payer Zone";
            Chart_BarGraph_Bind(header, col, dsChartData, headerTitle, hAxisTitle);

            header = new string[] { "string:Payer Zone", "number:TN Population" };
            col = new string[] { "string:Payer_Zone", "number:TNPopulation" };
            headerTitle = "Graphical Representation of CMCHIS Beneficiaries with District Population" + yestDate;
            //hAxisTitle = "";
            Chart_PieChart_Bind(header, col, dsChartData, headerTitle);

            header = new string[] { "string:Payer Zone", "number:CMCHIS Beneficiaries" };
            col = new string[] { "string:Payer_Zone", "number:CMCHISLives" };
            headerTitle = "Graphical Representation of CMCHIS Beneficiaries with District Population" + yestDate;
            //hAxisTitle = "";
            Chart_PieChart_Bind1(header, col, dsChartData, headerTitle);
        }
        catch (Exception ex)
        { }
    }

    protected void ZonewiseHospitalSub_Menu_Click(object sender, EventArgs e)
    {
        try
        {
            bar_lt.Text = string.Empty;
            column_lt.Text = string.Empty;
            pie_lt.Text = string.Empty;
            pie_lt1.Text = string.Empty;
            Graph_Menu.Visible = true;
            Pie_Chart.Visible = false;
            Main_Chart.Visible = true;
            drp_procedurewise.Visible = false;
            HospitalOwnership.Visible = false;
            CallCenterModule.Visible = false;
            bar_lt.Visible = true;
            Population_Menu.ForeColor = Color.Blue;
            ZonewiseHospitalSub_Menu.ForeColor = Color.Red;
            ZonewiseHospitalApp_Menu.ForeColor = Color.Blue;
            ZonewiseHospitalSubApp_Menu.ForeColor = Color.Blue;
            ProcedureApp_Menu.ForeColor = Color.Blue;
            Statuswise_Menu.ForeColor = Color.Blue;
            Hospitalwise_Menu.ForeColor = Color.Blue;
            CallCentreComplaint_Menu.ForeColor = Color.Blue;

            lnk_BarGraph.ForeColor = Color.Red;
            lnk_ColumnGraph.ForeColor = Color.Blue;
            lnk_PieChart.ForeColor = Color.Blue;

            DataTable dsChartData = objGraphBAL.FillChart_ZonewiseHospital_Submitted();
            string[] header = new string[] { "string:Payer Zone", "number:Government Hospital", "number:Private Hospital" };
            string[] col = { "string:Zone", "number:Govt_Total", "number:Private_Total" };
            string headerTitle = "Column Chart for Zonewise Submitted by Government and Private Hospital" + yestDate;
            string hAxisTitle = "Payer Zone";
            Chart_ColumnGraph_Bind(header, col, dsChartData, headerTitle, hAxisTitle);

            header = new string[] { "string:Payer Zone", "number:Government Hospital", "number:Private Hospital" };
            col = new string[] { "string:Zone", "number:Govt_Total", "number:Private_Total" };
            headerTitle = "Bar Chart for Zonewise Submitted by Government and Private Hospital" + yestDate;
            hAxisTitle = "Payer Zone";
            Chart_BarGraph_Bind(header, col, dsChartData, headerTitle, hAxisTitle);

            header = new string[] { "string:Payer Zone", "number:Government Hospital" };
            col = new string[] { "string:Zone", "number:Govt_Total" };
            headerTitle = "Pie Chart for Zonewise Government Hospital Submitted" + yestDate;
            //hAxisTitle = "";
            Chart_PieChart_Bind(header, col, dsChartData, headerTitle);

            header = new string[] { "string:Payer Zone", "number:Private Hospital" };
            col = new string[] { "string:Zone", "number:Private_Total" };
            headerTitle = "Pie Chart for Zonewise Private Hospital Submitted" + yestDate;
            //hAxisTitle = "";
            Chart_PieChart_Bind1(header, col, dsChartData, headerTitle);
        }
        catch (Exception ex)
        { }
    }
    protected void ZonewiseHospitalApp_Menu_Click(object sender, EventArgs e)
    {
        try
        {
            bar_lt.Text = string.Empty;
            column_lt.Text = string.Empty;
            pie_lt.Text = string.Empty;
            pie_lt1.Text = string.Empty;
            Graph_Menu.Visible = true;
            Pie_Chart.Visible = false;
            Main_Chart.Visible = true;
            drp_procedurewise.Visible = false;
            HospitalOwnership.Visible = false;
            CallCenterModule.Visible = false;
            bar_lt.Visible = true;
            Population_Menu.ForeColor = Color.Blue;
            ZonewiseHospitalSub_Menu.ForeColor = Color.Blue;
            ZonewiseHospitalApp_Menu.ForeColor = Color.Red;
            ZonewiseHospitalSubApp_Menu.ForeColor = Color.Blue;
            ProcedureApp_Menu.ForeColor = Color.Blue;
            Statuswise_Menu.ForeColor = Color.Blue;
            Hospitalwise_Menu.ForeColor = Color.Blue;
            CallCentreComplaint_Menu.ForeColor = Color.Blue;

            lnk_BarGraph.ForeColor = Color.Red;
            lnk_ColumnGraph.ForeColor = Color.Blue;
            lnk_PieChart.ForeColor = Color.Blue;

            DataTable dsChartData = objGraphBAL.FillChart_ZonewiseHospital_Approved();
            string[] header = new string[] { "string:Payer Zone", "number:Government Hospital", "number:Private Hospital" };
            string[] col = { "string:Zone", "number:Govt_Total", "number:Private_Total" };
            string headerTitle = "Statistics of Hospital Performance - Government and Private Cases Approved" + yestDate;
            string hAxisTitle = "Payer Zone";
            Chart_ColumnGraph_Bind(header, col, dsChartData, headerTitle, hAxisTitle);

            header = new string[] { "string:Payer Zone", "number:Government Hospital", "number:Private Hospital" };
            col = new string[] { "string:Zone", "number:Govt_Total", "number:Private_Total" };
            headerTitle = "Statistics of Hospital Performance - Government and Private Cases Approved" + yestDate;
            hAxisTitle = "Payer Zone";
            Chart_BarGraph_Bind(header, col, dsChartData, headerTitle, hAxisTitle);

            header = new string[] { "string:Payer Zone", "number:Government Hospital" };
            col = new string[] { "string:Zone", "number:Govt_Total" };
            headerTitle = "Statistics of Hospital Performance  - Government and Private Cases Approved" + yestDate;
            //hAxisTitle = "";
            Chart_PieChart_Bind(header, col, dsChartData, headerTitle);

            header = new string[] { "string:Payer Zone", "number:Private Hospital" };
            col = new string[] { "string:Zone", "number:Private_Total" };
            headerTitle = "Statistics of Hospital Performance  - Government and Private Cases Approved" + yestDate;
            //hAxisTitle = "";
            Chart_PieChart_Bind1(header, col, dsChartData, headerTitle);
        }
        catch (Exception ex)
        { }
    }

    protected void ZonewiseHospitalSubApp_Menu_Click(object sender, EventArgs e)
    {
        try
        {
            bar_lt.Text = string.Empty;
            column_lt.Text = string.Empty;
            pie_lt.Text = string.Empty;
            pie_lt1.Text = string.Empty;
            Graph_Menu.Visible = true;
            Pie_Chart.Visible = false;
            Main_Chart.Visible = true;
            drp_procedurewise.Visible = false;
            HospitalOwnership.Visible = false;
            CallCenterModule.Visible = false;
            bar_lt.Visible = true;
            Population_Menu.ForeColor = Color.Blue;
            ZonewiseHospitalSub_Menu.ForeColor = Color.Blue;
            ZonewiseHospitalApp_Menu.ForeColor = Color.Blue;
            ZonewiseHospitalSubApp_Menu.ForeColor = Color.Red;
            ProcedureApp_Menu.ForeColor = Color.Blue;
            Statuswise_Menu.ForeColor = Color.Blue;
            Hospitalwise_Menu.ForeColor = Color.Blue;
            CallCentreComplaint_Menu.ForeColor = Color.Blue;

            lnk_BarGraph.ForeColor = Color.Red;
            lnk_ColumnGraph.ForeColor = Color.Blue;
            lnk_PieChart.ForeColor = Color.Blue;

            DataTable dsChartData = objGraphBAL.FillChart_ZonewiseHospital_SubmittedApproved();
            string[] header = new string[] { "string:Payer Zone", "number:Total Submitted", "number:Total Approved" };
            string[] col = { "string:Zone", "number:TotalSubmitted", "number:TotalApproved" };
            string headerTitle = "Column Chart for Zonewise Approved vs Submitted" + yestDate;
            string hAxisTitle = "Payer Zone";
            Chart_ColumnGraph_Bind(header, col, dsChartData, headerTitle, hAxisTitle);

            header = new string[] { "string:Payer Zone", "number:Total Submitted", "number:Total Approved" };
            col = new string[] { "string:Zone", "number:TotalSubmitted", "number:TotalApproved" };
            headerTitle = "Bar Chart for Zonewise Approved vs Submitted" + yestDate;
            hAxisTitle = "Payer Zone";
            Chart_BarGraph_Bind(header, col, dsChartData, headerTitle, hAxisTitle);

            header = new string[] { "string:Payer Zone", "number:Total Submitted" };
            col = new string[] { "string:Zone", "number:TotalSubmitted" };
            headerTitle = "Pie Chart for Zonewise Approved vs Submitted" + yestDate;
            //hAxisTitle = "";
            Chart_PieChart_Bind(header, col, dsChartData, headerTitle);

            header = new string[] { "string:Payer Zone", "number:Total Approved" };
            col = new string[] { "string:Zone", "number:TotalApproved" };
            headerTitle = "Pie Chart for Zonewise Approved vs Submitted" + yestDate;
            //hAxisTitle = "";
            Chart_PieChart_Bind1(header, col, dsChartData, headerTitle);
        }
        catch (Exception ex)
        { }
    }

    protected void ProcedureApp_Menu_Click(object sender, EventArgs e)
    {
        try
        {
            bar_lt.Text = string.Empty;
            column_lt.Text = string.Empty;
            pie_lt.Text = string.Empty;
            pie_lt1.Text = string.Empty;
            Graph_Menu.Visible = true;
            Pie_Chart.Visible = false;
            Main_Chart.Visible = true;
            drp_procedurewise.Visible = true;
            HospitalOwnership.Visible = false;
            CallCenterModule.Visible = false;
            bar_lt.Visible = true;
            Population_Menu.ForeColor = Color.Blue;
            ZonewiseHospitalSub_Menu.ForeColor = Color.Blue;
            ZonewiseHospitalApp_Menu.ForeColor = Color.Blue;
            ZonewiseHospitalSubApp_Menu.ForeColor = Color.Blue;
            ProcedureApp_Menu.ForeColor = Color.Red;
            Statuswise_Menu.ForeColor = Color.Blue;
            Hospitalwise_Menu.ForeColor = Color.Blue;
            CallCentreComplaint_Menu.ForeColor = Color.Blue;

            lnk_BarGraph.ForeColor = Color.Red;
            lnk_ColumnGraph.ForeColor = Color.Blue;
            lnk_PieChart.ForeColor = Color.Blue;
            ProcedureApp_withFilter();
            ViewState["MENUSELECTED"] = "ProcedureApp";
        }
        catch (Exception ex)
        { }

    }
    protected void Statuswise_Menu_Click(object sender, EventArgs e)
    {
        try
        {
            bar_lt.Text = string.Empty;
            column_lt.Text = string.Empty;
            pie_lt.Text = string.Empty;
            pie_lt1.Text = string.Empty;
            Graph_Menu.Visible = true;
            Pie_Chart.Visible = false;
            Main_Chart.Visible = true;
            drp_procedurewise.Visible = true;
            HospitalOwnership.Visible = false;
            CallCenterModule.Visible = false;
            bar_lt.Visible = true;
            Population_Menu.ForeColor = Color.Blue;
            ZonewiseHospitalSub_Menu.ForeColor = Color.Blue;
            ZonewiseHospitalApp_Menu.ForeColor = Color.Blue;
            ZonewiseHospitalSubApp_Menu.ForeColor = Color.Blue;
            ProcedureApp_Menu.ForeColor = Color.Blue;
            Statuswise_Menu.ForeColor = Color.Red;
            Hospitalwise_Menu.ForeColor = Color.Blue;
            CallCentreComplaint_Menu.ForeColor = Color.Blue;

            lnk_BarGraph.ForeColor = Color.Red;
            lnk_ColumnGraph.ForeColor = Color.Blue;
            lnk_PieChart.ForeColor = Color.Blue;
            StatuswisePreauth_withFilter();
            ViewState["MENUSELECTED"] = "Statuswise";
        }
        catch (Exception ex)
        { }
    }

    private void ProcedureApp_withFilter()
    {
        try
        {
            string Zonewise = ddlDistrict.SelectedItem.Text.ToString();
            string Gender = ddlGender.SelectedItem.Text.ToString();
            string agefrom = "";
            string ageto = "";
            if (ddlAge.SelectedItem.Text.ToString().Equals("0-5"))
            {
                agefrom = "0";
                ageto = "5";
            }
            else if (ddlAge.SelectedItem.Text.ToString().Equals("6-13"))
            {
                agefrom = "6";
                ageto = "13";
            }
            else if (ddlAge.SelectedItem.Text.ToString().Equals("14-19"))
            {
                agefrom = "14";
                ageto = "19";
            }
            else if (ddlAge.SelectedItem.Text.ToString().Equals("20-60"))
            {
                agefrom = "20";
                ageto = "60";
            }
            else if (ddlAge.SelectedItem.Text.ToString().Equals("Above 60"))
            {
                agefrom = "61";
                ageto = "150";
            }
            else
            {
                agefrom = "0";
                ageto = "150";
            }

            DataTable dsChartData = objGraphBAL.FillChart_ProcedureApproved(Zonewise, Gender, agefrom, ageto);
            string[] header = new string[] { "string:Package/Procedure Name", "number:Govt Total", "number:Private Total", "number:Total Cases" };
            string[] col = { "string:PackageName", "number:Govt_Total", "number:Private_Total", "number:TotalCases" };
            string headerTitle = "Top 25 Procedurewise Performance Analysis" + yestDate;
            string hAxisTitle = "Package/Procedure Name";
            Chart_ColumnGraph_Bind(header, col, dsChartData, headerTitle, hAxisTitle);

            header = new string[] { "string:Package/Procedure Name", "number:Govt Total", "number:Private Total", "number:Total Cases" };
            col = new string[] { "string:PackageName", "number:Govt_Total", "number:Private_Total", "number:TotalCases" };
            headerTitle = "Top 25 Procedurewise Performance Analysis" + yestDate;
            hAxisTitle = "Package/Procedure Name";
            Chart_BarGraph_Bind(header, col, dsChartData, headerTitle, hAxisTitle);

            header = new string[] { "string:Package/Procedure Name", "number:Govt Total" };
            col = new string[] { "string:PackageName", "number:Govt_Total" };
            headerTitle = "Top 25 Procedurewise Performance Analysis" + yestDate;
            //hAxisTitle = "";
            Chart_PieChart_Bind(header, col, dsChartData, headerTitle);

            header = new string[] { "string:Package/Procedure Name", "number:Private Total" };
            col = new string[] { "string:PackageName", "number:Private_Total" };
            headerTitle = "Top 25 Procedurewise Performance Analysis" + yestDate;
            //hAxisTitle = "";
            Chart_PieChart_Bind1(header, col, dsChartData, headerTitle);
        }
        catch (Exception ex)
        { }
    }

    private void StatuswisePreauth_withFilter()
    {
        try
        {
            string Zonewise = ddlDistrict.SelectedItem.Text.ToString();
            string Gender = ddlGender.SelectedItem.Text.ToString();
            string agefrom = "";
            string ageto = "";
            if (ddlAge.SelectedItem.Text.ToString().Equals("0-5"))
            {
                agefrom = "0";
                ageto = "5";
            }
            else if (ddlAge.SelectedItem.Text.ToString().Equals("6-13"))
            {
                agefrom = "6";
                ageto = "13";
            }
            else if (ddlAge.SelectedItem.Text.ToString().Equals("14-19"))
            {
                agefrom = "14";
                ageto = "19";
            }
            else if (ddlAge.SelectedItem.Text.ToString().Equals("20-60"))
            {
                agefrom = "20";
                ageto = "60";
            }
            else if (ddlAge.SelectedItem.Text.ToString().Equals("Above 60"))
            {
                agefrom = "61";
                ageto = "150";
            }
            else
            {
                agefrom = "0";
                ageto = "150";
            }

            DataTable dsChartData = objGraphBAL.FillChart_PreauthStatuswise(Zonewise, Gender, agefrom, ageto);
            string[] header = new string[] { "string:Status", "number:Govt Total", "number:Private Total", "number:Total Cases" };
            string[] col = { "string:Status", "number:Govt_Total", "number:Private_Total", "number:TotalCases" };
            string headerTitle = "Column Chart for Preauth Status Count" + yestDate;
            string hAxisTitle = "Package/Procedure Name";
            Chart_ColumnGraph_Bind(header, col, dsChartData, headerTitle, hAxisTitle);

            header = new string[] { "string:Status", "number:Govt Total", "number:Private Total", "number:Total Cases" };
            col = new string[] { "string:Status", "number:Govt_Total", "number:Private_Total", "number:TotalCases" };
            headerTitle = "Bar Chart for Preauth Status Count" + yestDate;
            hAxisTitle = "Package/Procedure Name";
            Chart_BarGraph_Bind(header, col, dsChartData, headerTitle, hAxisTitle);

            header = new string[] { "string:Status", "number:Govt Total" };
            col = new string[] { "string:Status", "number:Govt_Total" };
            headerTitle = "Pie Chart for for Government Hospital Preauth Status Count" + yestDate;
            //hAxisTitle = "";
            Chart_PieChart_Bind(header, col, dsChartData, headerTitle);

            header = new string[] { "string:Package/Procedure Name", "number:Private Total" };
            col = new string[] { "string:Status", "number:Private_Total" };
            headerTitle = "Pie Chart for for Private Hospital Preauth Status Count" + yestDate;
            //hAxisTitle = "";
            Chart_PieChart_Bind1(header, col, dsChartData, headerTitle);
        }
        catch (Exception ex)
        { }
    }

    protected void lnk_BubbleChart_Click(object sender, EventArgs e)
    {
        //lt.Text = string.Empty;
        //lt1.Text = string.Empty;
        //Chart_BubbleGraph_Bind();
    }
    private void Chart_ColumnGraph_Bind(string[] header, string[] column, DataTable dsChartData, string headerTitle, string hAxisTitle)
    {
        //DataTable dsChartData = new DataTable();
        StringBuilder strScript = new StringBuilder();
        try
        {
            //dsChartData = objGraphBAL.FillChart_CMCHISTNPopulation();
            strScript.Append(@"<script type=*text/javascript*> google.load( *visualization*, *1*, {packages:[*corechart*]});
                       google.setOnLoadCallback(drawChart);
                       function drawChart() {
        var data = new google.visualization.DataTable();");        
            
            foreach (string str in header)
            {
                string[] newHeader = str.Split(':');
                strScript.Append(@"data.addColumn('" + newHeader[0] + "','" + newHeader[1] + "');");
            }

            strScript.Append(@"data.addRows(" + dsChartData.Rows.Count + ");");

            for (int i = 0; i < dsChartData.Rows.Count; i++)
            {

                int rowIndex = 0;
                foreach (string str in column)
                {
                    string[] col = str.Split(':');
                    if (col[0].Equals("number"))
                    {
                        strScript.Append("data.setValue(" + i + "," + rowIndex + "," + dsChartData.Rows[i][col[1]].ToString() + ") ;");
                    }
                    else
                    {
                        strScript.Append("data.setValue( " + i + "," + rowIndex + "," + "'" + dsChartData.Rows[i][col[1]].ToString() + "');");
                    }
                    rowIndex++;
                }

            }

            strScript.Append(" var chart = new google.visualization.ColumnChart(document.getElementById('column_div'));");
            //strScript.Append(" chart.draw(data, {width: 950, height: 300, title: 'CMCHSTN',");
            //strScript.Append("hAxis: {title: 'Payer Zone', titleTextStyle: {color: 'green'}}");

            strScript.Append(" chart.draw(data, {width: 950, height: 300, title: '" + headerTitle + "',");
            strScript.Append("hAxis: {title: '" + hAxisTitle +"', titleTextStyle: {color: 'green'}}");
                        
            strScript.Append("}); }");
            strScript.Append("</script>");
            column_lt.Text = strScript.ToString().Replace('*', '"');
        }
        catch
        {

        }
        finally
        {
            dsChartData.Dispose();
        }

    }

   

    private void Chart_BarGraph_Bind(string[] header, string[] column, DataTable dsChartData, string headerTitle, string hAxisTitle)
    {
        //DataTable dsChartData = new DataTable();
        StringBuilder strScript = new StringBuilder();
        try
        {          

            strScript.Append(@"<script type=text/javascript> google.load( *visualization*, *1*, {packages:[*corechart*]});
      google.setOnLoadCallback(drawChart);
      function drawChart() {
        var data = new google.visualization.DataTable();");        
            
            foreach (string str in header)
            {
                string[] newHeader = str.Split(':');
                strScript.Append(@"data.addColumn('" + newHeader[0] + "','" + newHeader[1] + "');");
            }

            strScript.Append(@"data.addRows(" + dsChartData.Rows.Count + ");");
            for (int i = 0; i < dsChartData.Rows.Count; i++)
            {

                int rowIndex = 0;
                foreach (string str in column)
                {
                    string[] col = str.Split(':');
                    if (col[0].Equals("number"))
                    {
                        strScript.Append("data.setValue(" + i + "," + rowIndex + "," + dsChartData.Rows[i][col[1]].ToString() + ") ;");
                    }
                    else
                    {
                        strScript.Append("data.setValue( " + i + "," + rowIndex + "," + "'" + dsChartData.Rows[i][col[1]].ToString() + "');");
                    }
                    rowIndex++;
                }

            }
            //strScript.Append("   var chart = new google.visualization.BarChart(document.getElementById('chart_div'));");
            //strScript.Append(" chart.draw(data, {width: 900, height: 900, title: 'CMCHSTN',");
            //strScript.Append("vAxis: {title: 'Payer Zone', titleTextStyle: {color: 'green'}}");
            //strScript.Append("}); }");
            //strScript.Append("</script>");
            //lt.Text = strScript.ToString().TrimEnd(',').Replace('*', '"'); 

            strScript.Append(" var chart = new google.visualization.BarChart(document.getElementById('bar_div'));");
            strScript.Append(" chart.draw(data, {width: 900, height:1200, title: '" + headerTitle + "',");
            strScript.Append("vAxis: {title: '" + hAxisTitle + "', titleTextStyle: {color: 'green'}}");
                        
            strScript.Append("}); }");
            strScript.Append("</script>");
            bar_lt.Text = strScript.ToString().Replace('*', '"');
        }
        catch
        {

        }
        finally
        {
            dsChartData.Dispose();
        }

    }




    private void Chart_PieChart_Bind(string[] header, string[] column, DataTable dsChartData, string headerTitle)
    {
        //DataTable dsChartData = new DataTable();
        StringBuilder strScript = new StringBuilder();

        try
        {

            strScript.Append(@"<script type='text/javascript'>  
                    google.load('visualization', '1', {packages: ['corechart']}); </script>  
                      
                    <script type='text/javascript'>  
                     
                    function drawChart() {         
                    var data = google.visualization.arrayToDataTable([  
                    ['Task', 'Hours of Day'],");

            
            for (int i = 0; i < dsChartData.Rows.Count; i++)
            {
                string task = "";
                Int64 counts = 0;
                int rowIndex = 0;
                foreach (string str in column)
                {
                    string[] col = str.Split(':');
                   // strScript.Append("['" + dsChartData.Rows[0][col[1]].ToString() + "'," + dsChartData.Rows[1][col[1]].ToString() + "],");
                    if (rowIndex == 0)
                    {
                        task = dsChartData.Rows[i][col[1]].ToString();
                    }
                    else
                    {
                        counts = Convert.ToInt64(dsChartData.Rows[i][col[1]].ToString());
                    }
                    rowIndex++;
                }
                strScript.Append("['" + task + "'," + counts + "],");
            }

            strScript.Remove(strScript.Length - 1, 1);
            strScript.Append("]);");

            strScript.Append(@" var options = {     
                                    title: '" + headerTitle + "',  is3D: true,  };   ");

            strScript.Append(@"var chart = new google.visualization.PieChart(document.getElementById('piechart_3d'));          
                                chart.draw(data, options);        
                                }    
                            google.setOnLoadCallback(drawChart);  
                            ");
            strScript.Append(" </script>");

            pie_lt.Text = strScript.ToString();
        }
        catch
        {
        }
        finally
        {
            dsChartData.Dispose();
            //strScript.Clear();
        }
    }
    private void Chart_PieChart_Bind1(string[] header, string[] column, DataTable dsChartData, string headerTitle)
    {
        StringBuilder strScript = new StringBuilder();

        try
        {           

            strScript.Append(@"<script type='text/javascript'>  
                    google.load('visualization', '1', {packages: ['corechart']}); </script>  
                      
                    <script type='text/javascript'>  
                     
                    function drawChart() {         
                    var data = google.visualization.arrayToDataTable([  
                    ['Task', 'Hours of Day'],");

            for (int i = 0; i < dsChartData.Rows.Count; i++)
            {
                string task = "";
                Int64 counts = 0;
                int rowIndex = 0;
                foreach (string str in column)
                {
                    string[] col = str.Split(':');
                    // strScript.Append("['" + dsChartData.Rows[0][col[1]].ToString() + "'," + dsChartData.Rows[1][col[1]].ToString() + "],");
                    if (rowIndex == 0)
                    {
                        task = dsChartData.Rows[i][col[1]].ToString();
                    }
                    else
                    {
                        counts = Convert.ToInt64(dsChartData.Rows[i][col[1]].ToString());
                    }
                    rowIndex++;
                }
                strScript.Append("['" + task + "'," + counts + "],");
            }
            strScript.Remove(strScript.Length - 1, 1);
            strScript.Append("]);");

            strScript.Append(@" var options = {     
                                    title: '" + headerTitle + "', is3D: true,   };   ");

            strScript.Append(@"var chart = new google.visualization.PieChart(document.getElementById('piechart_3d1'));          
                                chart.draw(data, options);        
                                }    
                            google.setOnLoadCallback(drawChart);  
                            ");
            strScript.Append(" </script>");

            pie_lt1.Text = strScript.ToString();
        }
        catch
        {
        }
        finally
        {
            dsChartData.Dispose();
            //strScript.Clear();
        }
    }

    private void Chart_BubbleChart_Bind(string[] header, string[] column, DataTable dsChartData, string headerTitle, string hAxisTitle)
    {
        DataTable dt = new DataTable();
        StringBuilder str = new StringBuilder();
        try
        {
            dt = objGraphBAL.FillChart_CMCHISTNPopulation();

            str.Append(@" <script type='text/javascript'>
              google.load('visualization', '1', {packages:['corechart']});
              google.setOnLoadCallback(drawChart);
              function drawChart() {
              var data = google.visualization.arrayToDataTable([[ 'Payer_Zone', 'CMCHISLives', 'TNPopulation'],");

            int count = dt.Rows.Count - 1;
            for (int i = 0; i <= count; i++)
            {
                if (count == i)
                {
                    str.Append("['" + dt.Rows[i]["Payer_Zone"].ToString() + "'," + dt.Rows[i]["CMCHISLives"].ToString() + "," + dt.Rows[i]["TNPopulation"].ToString() + "]");
                }
                else
                {
                    str.Append("['" + dt.Rows[i]["Payer_Zone"].ToString() + "'," + dt.Rows[i]["CMCHISLives"].ToString() + "," + dt.Rows[i]["TNPopulation"].ToString() + "],");
                }
            }
            str.Append("]);");
            str.Append(" var options = {title: 'title comes here', hAxis: {title: 'haxis title'},");
            str.Append(" vAxis: {title: 'yaxis title'}, bubble: {textStyle: {fontSize: 11}}};");
            //str.Append(" var chart = new google.visualization.BubbleChart(document.getElementById('chart_div')); chart.draw(data, options); } </script>");
            str.Append(" var chart = new google.visualization.BubbleChart(document.getElementById('bubble_div')); chart.draw(data, {width: 950, height: 500}); } </script>");
            //str.Append(" var chart = new google.visualization.BubbleChart(document.getElementById('chart_div')); chart.draw(data, {width: 950, height: 300, title: 'CMCHSTN'}); } </script>");
            bubble_lt.Text = str.ToString();
        }
        catch (Exception ex)
        {
        }
    }

    private void Chart_BubbleGraph_Bind()
    {
        DataTable dt = new DataTable();
        StringBuilder str = new StringBuilder();
        try
        {
            dt = objGraphBAL.FillChart_CMCHISTNPopulation();

            str.Append(@" <script type='text/javascript'>
              google.load('visualization', '1', {packages:['corechart']});
              google.setOnLoadCallback(drawChart);
              function drawChart() {
              var data = google.visualization.arrayToDataTable([[ 'Payer_Zone', 'CMCHISLives', 'TNPopulation'],");

            int count = dt.Rows.Count - 1;
            for (int i = 0; i <= count; i++)
            {
                if (count == i)
                {
                    str.Append("['" + dt.Rows[i]["Payer_Zone"].ToString() + "'," + dt.Rows[i]["CMCHISLives"].ToString() + "," + dt.Rows[i]["TNPopulation"].ToString() + "]");
                }
                else
                {
                    str.Append("['" + dt.Rows[i]["Payer_Zone"].ToString() + "'," + dt.Rows[i]["CMCHISLives"].ToString() + "," + dt.Rows[i]["TNPopulation"].ToString() + "],");
                }
            }
            str.Append("]);");
            str.Append(" var options = {title: 'title comes here', hAxis: {title: 'haxis title'},");
            str.Append(" vAxis: {title: 'yaxis title'}, bubble: {textStyle: {fontSize: 11}}};");
            //str.Append(" var chart = new google.visualization.BubbleChart(document.getElementById('chart_div')); chart.draw(data, options); } </script>");
            str.Append(" var chart = new google.visualization.BubbleChart(document.getElementById('bubble_div')); chart.draw(data, {width: 950, height: 500}); } </script>");
            //str.Append(" var chart = new google.visualization.BubbleChart(document.getElementById('chart_div')); chart.draw(data, {width: 950, height: 300, title: 'CMCHSTN'}); } </script>");
            bubble_lt.Text = str.ToString();
        }
        catch (Exception ex)
        {
        }
    }







    protected void ddlDistrict_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string selectedMenu = ViewState["MENUSELECTED"].ToString();
            if (selectedMenu.Equals("ProcedureApp"))
            {
                ProcedureApp_withFilter();
            }
            else { StatuswisePreauth_withFilter(); }
        }
        catch (Exception ex)
        { }
    }
    protected void ddlGender_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string selectedMenu = ViewState["MENUSELECTED"].ToString();
            if (selectedMenu.Equals("ProcedureApp"))
            {
                ProcedureApp_withFilter();
            }
            else { StatuswisePreauth_withFilter(); }
        }
        catch (Exception ex)
        { }
    }
    protected void ddlAge_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string selectedMenu = ViewState["MENUSELECTED"].ToString();
            if (selectedMenu.Equals("ProcedureApp"))
            {
                ProcedureApp_withFilter();
            }
            else { StatuswisePreauth_withFilter(); }
        }
        catch (Exception ex)
        { }
    }

    protected void Hospitalwise_Menu_Click(object sender, EventArgs e)
    {
        try
        {
            bar_lt.Text = string.Empty;
            column_lt.Text = string.Empty;
            pie_lt.Text = string.Empty;
            pie_lt1.Text = string.Empty;
            Graph_Menu.Visible = true;
            Pie_Chart.Visible = false;
            Main_Chart.Visible = true;
            drp_procedurewise.Visible = false;
            HospitalOwnership.Visible = true;
            CallCenterModule.Visible = false;
            bar_lt.Visible = true;
            Population_Menu.ForeColor = Color.Blue;
            ZonewiseHospitalSub_Menu.ForeColor = Color.Blue;
            ZonewiseHospitalApp_Menu.ForeColor = Color.Blue;
            ZonewiseHospitalSubApp_Menu.ForeColor = Color.Blue;
            ProcedureApp_Menu.ForeColor = Color.Blue;
            Statuswise_Menu.ForeColor = Color.Blue;
            Hospitalwise_Menu.ForeColor = Color.Red;
            CallCentreComplaint_Menu.ForeColor = Color.Blue;

            lnk_BarGraph.ForeColor = Color.Red;
            lnk_ColumnGraph.ForeColor = Color.Blue;
            lnk_PieChart.ForeColor = Color.Blue;
            Hospitalwise_WithFilter();
        }
        catch (Exception ex)
        { }
    }

    protected void Hospitalwise_WithFilter()
    {
        try
        {
            string Zone = ddlDistrictHosp.SelectedItem.Text.ToString();
            string OwnerType = ddlOwnerType.SelectedItem.Text.ToString();
            string Hospcode = ddltpa.SelectedValue.ToString();
            DataTable dsChartData = objGraphBAL.FillChart_Hospitalwise_Approved(Zone, OwnerType, Hospcode);
            string[] header = new string[] { "string:Hospital Name", "number:Total Approved Count" };
            string[] col = { "string:HOSPNAME", "number:TotalCases" };
            string headerTitle = "Top 25 Hospitalwise Performance Analysis" + yestDate;
            string hAxisTitle = "HospitalName";
            Chart_ColumnGraph_Bind(header, col, dsChartData, headerTitle, hAxisTitle);

            header = new string[] { "string:Hospital Name", "number:Total Approved Count" };
            col = new string[] { "string:HOSPNAME", "number:TotalCases" };
            headerTitle = "Top 25 Hospitalwise Performance Analysis" + yestDate;
            hAxisTitle = "HospitalName";
            Chart_BarGraph_Bind(header, col, dsChartData, headerTitle, hAxisTitle);

            header = new string[] { "string:Hospital Name", "number:Total Approved Count" };
            col = new string[] { "string:HOSPNAME", "number:TotalCases" };
            headerTitle = "Top 25 Hospitalwise Performance Analysis" + yestDate;
            //hAxisTitle = "";
            Chart_PieChart_Bind(header, col, dsChartData, headerTitle);

            //header = new string[] { "string:Payer Zone", "number:Total Approved" };
            //col = new string[] { "string:Zone", "number:TotalApproved" };
            //headerTitle = "Pie Chart for Zonewise Approved vs Submitted ";
            ////hAxisTitle = "";
            //Chart_PieChart_Bind1(header, col, dsChartData, headerTitle);
        }
        catch (Exception ex)
        { }
    }
    protected void ddlDistrictHosp_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            getAffHospitals();
            Hospitalwise_WithFilter();
        }
        catch (Exception ex)
        { }
    }
    protected void ddlOwnerType_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            getAffHospitals();
            Hospitalwise_WithFilter();
        }
        catch (Exception ex)
        { }
    }
    protected void ddltpa_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            Hospitalwise_WithFilter();
        }
        catch (Exception ex)
        { }
    }
    private void getAffHospitals()
    {
        
        DataTable getAffHospDT = null;
        string OwnerType = ddlOwnerType.SelectedItem.Text.ToString();
        string hospDistrict = ddlDistrictHosp.SelectedItem.Text.ToString();
        try
        {
            string entitycode = "T_18193";
            string entitytype = "T";
            getAffHospDT = new DataTable();
            getAffHospDT = objGraphBAL.getAffEntities(entitycode, entitytype, OwnerType, hospDistrict);
            ddltpa.DataSource = getAffHospDT;
            ddltpa.DataTextField = Convert.ToString(getAffHospDT.Columns[1]);
            ddltpa.DataValueField = Convert.ToString(getAffHospDT.Columns[0]);
            ddltpa.DataBind();
            ddltpa.Items.Insert(0, "ALL");
        }
        catch (Exception ex)
        { } 
        finally
        {
            if (getAffHospDT != null) getAffHospDT.Dispose();
        }
    }
    protected void CallCentreComplaint_Menu_Click(object sender, EventArgs e)
    {
        try
        {
            bar_lt.Text = string.Empty;
            column_lt.Text = string.Empty;
            pie_lt.Text = string.Empty;
            pie_lt1.Text = string.Empty;
            Graph_Menu.Visible = true;
            Pie_Chart.Visible = false;
            Main_Chart.Visible = true;
            drp_procedurewise.Visible = false;
            HospitalOwnership.Visible = false;
            CallCenterModule.Visible = true;
            bar_lt.Visible = true;
            Population_Menu.ForeColor = Color.Blue;
            ZonewiseHospitalSub_Menu.ForeColor = Color.Blue;
            ZonewiseHospitalApp_Menu.ForeColor = Color.Blue;
            ZonewiseHospitalSubApp_Menu.ForeColor = Color.Blue;
            ProcedureApp_Menu.ForeColor = Color.Blue;
            Statuswise_Menu.ForeColor = Color.Blue;
            Hospitalwise_Menu.ForeColor = Color.Blue;
            CallCentreComplaint_Menu.ForeColor = Color.Red;

            lnk_BarGraph.ForeColor = Color.Red;
            lnk_ColumnGraph.ForeColor = Color.Blue;
            lnk_PieChart.ForeColor = Color.Blue;

            CallCentre_withFilter();
            //header = new string[] { "string:Payer Zone", "number:Private Hospital" };
            //col = new string[] { "string:Zone", "number:Private_Total" };
            //headerTitle = "Pie Chart for Call Centre Complaint Type";
            ////hAxisTitle = "";
            //Chart_PieChart_Bind1(header, col, dsChartData, headerTitle);
        }
        catch (Exception ex)
        { }
    }
    protected void CallCentre_withFilter()
    {
        try
        {
            string status = ddlStatus.SelectedItem.Text.ToString();
            string callRegarding = ddlCallRegarding.SelectedItem.Text.ToString();
            string sourceComplaint = ddlSourceComplaint.SelectedItem.Text.ToString();

            DataTable dsChartData = objGraphBAL.FillChart_CallCentreComplaint(status, callRegarding, sourceComplaint);
            string[] header = new string[] { "string:Complaint Type", "number:Count" };
            string[] col = { "string:COMPLAINT_TYPE", "number:TotalCnt" };
            string headerTitle = "Call Centre Complaint / Enquirywise Representation" + yestDate;
            string hAxisTitle = "Complaint Type";
            Chart_ColumnGraph_Bind(header, col, dsChartData, headerTitle, hAxisTitle);

            header = new string[] { "string:Complaint Type", "number:Count" };
            col = new string[] { "string:COMPLAINT_TYPE", "number:TotalCnt" };
            headerTitle = "Call Centre Complaint / Enquirywise Representation" + yestDate;
            hAxisTitle = "Complaint Type";
            Chart_BarGraph_Bind(header, col, dsChartData, headerTitle, hAxisTitle);

            header = new string[] { "string:Complaint Type", "number:Count" };
            col = new string[] { "string:COMPLAINT_TYPE", "number:TotalCnt" };
            headerTitle = "Call Centre Complaint / Enquirywise Representation" + yestDate;
            //hAxisTitle = "";
            Chart_PieChart_Bind(header, col, dsChartData, headerTitle);
        }
        catch (Exception ex)
        { }
    }

    protected void ddlSourceComplaint_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            CallCentre_withFilter();
        }
        catch (Exception ex)
        { }
    }    
    protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            CallCentre_withFilter();
        }
        catch (Exception ex)
        { }
    }
    protected void ddlCallRegarding_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            CallCentre_withFilter();
        }
        catch (Exception ex)
        { }
    }
}