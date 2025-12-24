/*'**************************************************************************************************
'   File Name			: MISBarHistogram.aspx.cs
'   Author Name		    :   
'   Date of creation	: 
'   Summary				: PPN MIS Bar Graph
'   Revision History
'   Date                Changed By              Summary
'--------------------------------------------------------------------------
'   [date changed]      [name]           		[summary of change made. You can place the 
'															Issue number if change is made against any
'															Issue else place a summary of change made.]
 * 02/02/2011           Rex                     Query Change and In Query From date ,To date Change to parameterised
'* 17/12/2011           Rekha
 * ' **************************************************************************************************/

using System;
using System.Data;
using System.Collections;
using System.Web;
using InfoSoftGlobal;
using System.Drawing;

public partial class CGHS_MISBarHistogram : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    DataTable dt = null;
    string todate = "";string fromdate = "";string sql = "";string hospcode = "";string status = "";string tpacode = "";
    string requesttype = "";string monthyear = "";string todatepassed = "";string fromdatepassed = ""; string MSG_TYPE = "";
    HelperBAL objhelperBAL = null;
    MISBAL objMISBAL =null;
#endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["userid"] == null)
            {
                Response.Redirect("~/hConnect/SessionExpiredhCon.htm");
            }
            else
            {
                Server.ScriptTimeout = 200;
                if (!IsPostBack)
                {
                    if ((Request.QueryString["monyear"] != null) && (Request.QueryString["tpacode"] != null) && (Request.QueryString["hospcode"] != null) && (Request.QueryString["status"] != null) && (Request.QueryString["requesttype"] != null) && (Request.QueryString["todate"] != null) && (Request.QueryString["fromdate"] != null))
                    {
                        monthyear = Convert.ToString(Request.QueryString["monyear"]).Trim();
                        tpacode = Convert.ToString(Request.QueryString["tpacode"]).Trim();
                        hospcode = Convert.ToString(Request.QueryString["hospcode"]).Trim();
                        status = Convert.ToString(Request.QueryString["status"]).Trim();
                        requesttype = Convert.ToString(Request.QueryString["requesttype"]);
                        fromdatepassed = Convert.ToString(Request.QueryString["fromdate"]);
                        todatepassed = Convert.ToString(Request.QueryString["todate"]);
                        objhelperBAL = new HelperBAL();
                        if ((objhelperBAL.CheckBlackList(monthyear)) || (objhelperBAL.CheckBlackList(tpacode)) || (objhelperBAL.CheckBlackList(hospcode)) || (objhelperBAL.CheckBlackList(status)) || (objhelperBAL.CheckBlackList(requesttype)) || (objhelperBAL.CheckBlackList(todate)) || (objhelperBAL.CheckBlackList(fromdate)))
                        {
                            Label2.Text = "Invalid Data !!";
                        }
                        else
                        {
                            validmonth();
                            GenerateGraph();
                        }
                    }
                    else
                    {
                        Label2.Text = "Invalid Data !!";
                    }
                }
            }
        }
       
        catch (HttpException ex)
        {
            Label2.Text = "There seems to be problem in Network Connectivity. Please try again."+ex.ToString();
        }

        catch (Exception ex)
        {
            Label2.Text = "There seems to be an Exception. !!"+ex.ToString();

        }
       
        
    }
    #endregion

    #region PRIVATE METHODS
    private void GenerateGraph()
    {
        string entitytype = Convert.ToString(Session["entitytype"]);
        string entitycode = Convert.ToString(Session["entitycode"]);

        try
        {
            switch (entitytype)
            {
                case "HS":
                    # region HS
                    if (requesttype == "Claims")
                    {
                        if (hospcode.Length > 3)
                        {
                            if ((tpacode.Length > 3) && (status != "All status"))
                            {

                                Label2.Text = "Date Wise Number of Cases for Month: " + Label1.Text;
                                ViewState["MSG"] = "DATE";
                            }
                            else if (tpacode.Length > 3)
                            {

                                Label2.Text = "Status wise Number of Cases for Month: " + Label1.Text;
                                ViewState["MSG"] = "STATUS";
                            }
                            else
                            {

                                Label2.Text = "TPA wise Number of Cases for Month: " + Label1.Text;
                                ViewState["MSG"] = "TPA";
                            }
                        }
                        else
                        {

                            Label2.Text = "Hospital wise Number of Cases for Month: " + Label1.Text;
                            ViewState["MSG"] = "HOSPNAME";
                        }
                    }
                    else
                    {
                        if (hospcode.Length > 3)
                        {
                            if ((tpacode.Length > 3) && (status != "All status"))
                            {

                                Label2.Text = "Date Wise Number of Cases for Month: " + Label1.Text;
                                ViewState["MSG"] = "DATE";
                            }
                            else if (tpacode.Length > 3)
                            {

                                Label2.Text = "Status wise Number of Cases for Month: " + Label1.Text;
                                ViewState["MSG"] = "STATUS";
                            }
                            else
                            {

                                Label2.Text = "TPA wise Number of Cases for Month: " + Label1.Text;
                                ViewState["MSG"] = "TPA";
                            }
                        }
                        else
                        {

                            Label2.Text = "Hospital wise Number of Cases for Month: " + Label1.Text;
                            ViewState["MSG"] = "HOSPNAME";
                        }
                    }
                    # endregion
                    break;
                case "I":
                    # region I
                    if (requesttype == "Claims")
                    {
                        if (hospcode.Length > 3)
                        {
                            if ((tpacode.Length > 3) && (status != "All status"))
                            {

                                Label2.Text = "Date Wise Number of Cases for Month: " + Label1.Text;
                                ViewState["MSG"] = "DATE";
                            }
                            else if (tpacode.Length > 3)
                            {

                                Label2.Text = "Status wise Number of Cases for Month: " + Label1.Text;
                                ViewState["MSG"] = "STATUS";
                            }
                            else
                            {

                                Label2.Text = "TPA wise Number of Cases for Month: " + Label1.Text;
                                ViewState["MSG"] = "TPA";
                            }
                        }
                        else
                        {

                            Label2.Text = "Hospital wise Number of Cases for Month: " + Label1.Text;
                            ViewState["MSG"] = "HOSPNAME";
                        }
                    }
                    else
                    {
                        if (hospcode.Length > 3)
                        {
                            if ((tpacode.Length > 3) && (status != "All status"))
                            {

                                Label2.Text = "Date Wise Number of Cases for Month: " + Label1.Text;
                                ViewState["MSG"] = "DATE";
                            }
                            else if (tpacode.Length > 3)
                            {

                                Label2.Text = "Status wise Number of Cases for Month: " + Label1.Text;
                                ViewState["MSG"] = "STATUS";
                            }
                            else
                            {

                                Label2.Text = "TPA wise Number of Cases for Month: " + Label1.Text;
                                ViewState["MSG"] = "TPA";
                            }
                        }
                        else
                        {

                            Label2.Text = "Hospital wise Number of Cases for Month: " + Label1.Text;
                            ViewState["MSG"] = "HOSPNAME";
                        }
                    }
                    # endregion
                    break;
                case "T":
                    # region T
                    if (requesttype == "Claims")
                    {
                        if ((hospcode.Trim().Length > 3) && (status != "All status"))
                        {

                            Label2.Text = "Date Wise Number of Cases for Month: " + Label1.Text;
                            ViewState["MSG"] = "DATE";
                        }
                        else if (hospcode.Trim().Length > 3)
                        {

                            Label2.Text = "Date Wise Number of Cases for Month: " + Label1.Text;
                            ViewState["MSG"] = "DATE";
                        }
                        else if (status != "All status")
                        {

                            Label2.Text = "Hospital wise Number of Cases for Month: " + Label1.Text;
                            ViewState["MSG"] = "HOSPNAME";
                        }
                        else
                        {

                            Label2.Text = "Hospital wise Number of Cases for Month: " + Label1.Text;
                            ViewState["MSG"] = "HOSPNAME";
                        }
                    }
                    else
                    {
                        if ((hospcode.Trim().Length > 3) && (status != "All status"))
                        {

                            Label2.Text = "Date Wise Number of Cases for Month: " + Label1.Text;
                            ViewState["MSG"] = "DATE";
                        }
                        else if (hospcode.Trim().Length > 3)
                        {

                            Label2.Text = "Date Wise Number of Cases for Month: " + Label1.Text;
                            ViewState["MSG"] = "DATE";
                        }
                        else if (status != "All status")
                        {

                            Label2.Text = "Hospital wise Number of Cases for Month: " + Label1.Text;
                            ViewState["MSG"] = "HOSPNAME";
                        }
                        else
                        {

                            Label2.Text = "Hospital wise Number of Cases for Month: " + Label1.Text;
                            ViewState["MSG"] = "HOSPNAME";
                        }
                    }
                    # endregion
                    break;
                case "H":
                    # region H
                    if (requesttype == "Claims")
                    {
                        if ((tpacode.Length > 3) && (status != "All status"))
                        {

                            Label2.Text = "Date Wise Number of Cases for Month: " + Label1.Text;
                            ViewState["MSG"] = "DATE";
                        }
                        else if (tpacode.Length > 3)
                        {

                            Label2.Text = "Date Wise Number of Cases for Month: " + Label1.Text;
                            ViewState["MSG"] = "DATE";
                        }
                        else if (status != "All status")
                        {

                            Label2.Text = "TPA wise Number of Cases for Month: " + Label1.Text;
                            ViewState["MSG"] = "TPA";
                        }
                        else
                        {

                            Label2.Text = "TPA wise Number of Cases for Month: " + Label1.Text;
                            ViewState["MSG"] = "TPA";
                        }
                    }
                    else
                    {
                        if ((tpacode.Length > 3) && (status != "All status"))
                        {

                            Label2.Text = "Date Wise Number of Cases for Month: " + Label1.Text;
                            ViewState["MSG"] = "DATE";
                        }
                        else if (tpacode.Length > 3)
                        {

                            Label2.Text = "Date Wise Number of Cases for Month: " + Label1.Text;
                            ViewState["MSG"] = "DATE";
                        }
                        else if (status != "All status")
                        {

                            Label2.Text = "TPA wise Number of Cases for Month: " + Label1.Text;
                            ViewState["MSG"] = "TPA";
                        }
                        else
                        {

                            Label2.Text = "TPA wise Number of Cases for Month: " + Label1.Text;
                            ViewState["MSG"] = "TPA";
                        }
                    }
                    # endregion
                    break;
            }
            objMISBAL = new MISBAL();
            dt = objMISBAL.GenerateGraphBarHist(entitycode, entitytype, requesttype, tpacode, status, hospcode, fromdate, todate);
            ViewState["dt"] = dt;
            if (dt.Rows.Count < 1)
            {
                Label2.Text = "There is no Data to Show !!";
            }

        }
        finally
        {

            if (dt != null) dt = null;
            if (objMISBAL != null) objMISBAL = null;
        }

    }

    protected void validmonth()
    {
        string month = "";
        string abc = "";

        monthyear = Convert.ToString(Request.QueryString["monyear"]).Trim();
        todatepassed = Convert.ToString(Request.QueryString["todate"]).Trim();
        fromdatepassed = Convert.ToString(Request.QueryString["fromdate"]).Trim();


        DateTime currdt = DateTime.Now.AddDays(1);
        TimeSpan ts = new TimeSpan(30, 0, 0, 0);
        DateTime prevdt = currdt.Subtract(ts);
        if ((todatepassed == "") || (fromdatepassed == ""))
        {
            todatepassed = prevdt.ToString("dd/MM/yyyy");
            fromdatepassed = currdt.ToString("dd/MM/yyyy");
        }
        string todateps_monthI = todatepassed.ToString().Substring(3, 2);
        string fromdateps_monthI = fromdatepassed.ToString().Substring(3, 2);
        string todateps_day = todatepassed.ToString().Substring(0, 2);
        string fromdateps_day = fromdatepassed.ToString().Substring(0, 2);
        Label1.Text = monthyear.ToString().Trim();
        int len = monthyear.Length;
        month = monthyear.Substring(0, len - 6).Trim().ToString();
        string year = monthyear.Substring(len - 6).ToString().Replace("(", "").Replace(")", "");
        string currmonth = currdt.Date.ToString("MMMM").ToUpper();
        string currdate = currdt.Date.ToString("dd/MM/yyyy");
        string curryear = currdt.Date.ToString("yyyy");
        string[,] monthindex = new string[,] 
        {
            {"JAN", "01"}, {"FEB", "02"}, {"MAR", "03"},{"APR", "04"},{"MAY", "05"},{"JUN", "06"},     
            {"JUL", "07"}, {"AUG", "08"},{"SEP", "09"},{"OCT", "10"},{"NOV", "11"},{"DEC", "12"}
            
        };
        for (int i = 0; i <= monthindex.GetUpperBound(0); i++)
        {
            if (monthindex[i, 0] == month.ToString().Substring(0, 3).ToUpper())
            {
                abc = monthindex[i, 1].ToString();
            }
        }
        if ((month == currmonth) && (year == curryear))
        {
            if (abc == todateps_monthI)
            {
                todate = todateps_day + "/" + abc + "/" + year;
            }
            else
            {
                todate = "01" + "/" + abc + "/" + year;
            }
            if (abc == fromdateps_monthI)
            {
                fromdate = fromdateps_day + "/" + abc + "/" + year;
            }
            else
            {
                fromdate = currdt.Date.ToString("dd/MM/yyyy");
            }
        }
        else
        {
            if ((month == "JAN") || (month == "MAR") || (month == "MAY") || (month == "JUL") || (month == "AUG") || (month == "OCT") || (month == "DEC"))
            {
                if (abc == todateps_monthI)
                {
                    todate = todateps_day + "/" + abc + "/" + year;
                }
                else
                {
                    todate = "01" + "/" + abc + "/" + year;
                }
                if (abc == fromdateps_monthI)
                {
                    fromdate = fromdateps_day + "/" + abc + "/" + year;
                }
                else
                {
                    fromdate = "31" + "/" + abc + "/" + year;
                }
            }
            else if ((month == "APR") || (month == "JUN") || (month == "SEP") || (month == "NOV"))
            {
                if (abc == todateps_monthI)
                {
                    todate = todateps_day + "/" + abc + "/" + year;
                }
                else
                {
                    todate = "01" + "/" + abc + "/" + year;
                }
                if (abc == fromdateps_monthI)
                {
                    fromdate = fromdateps_day + "/" + abc + "/" + year;
                }
                else
                {
                    fromdate = "30" + "/" + abc + "/" + year;
                }
            }
            else
            {
                if (((Convert.ToInt32(year)) % 4 == 0) && (((Convert.ToInt32(year)) % 100 != 0) || ((Convert.ToInt32(year)) % 400 == 0)))
                {
                    if (abc == todateps_monthI)
                    {
                        todate = todateps_day + "/" + abc + "/" + year;
                    }
                    else
                    {
                        todate = "01" + "/" + abc + "/" + year;
                    }
                    if (abc == fromdateps_monthI)
                    {
                        fromdate = fromdateps_day + "/" + abc + "/" + year;
                    }
                    else
                    {
                        fromdate = "29" + "/" + abc + "/" + year;
                    }
                }
                else
                {
                    if (abc == todateps_monthI)
                    {
                        todate = todateps_day + "/" + abc + "/" + year;
                    }
                    else
                    {
                        todate = "01" + "/" + abc + "/" + year;
                    }
                    if (abc == fromdateps_monthI)
                    {
                        fromdate = fromdateps_day + "/" + abc + "/" + year;
                    }
                    else
                    {
                        fromdate = "28" + "/" + abc + "/" + year;
                    }
                }
            }
        }
    }
        
    public string CreateChart()
    {
        DataTable ConDt = null;
        DataTable mnthdt = null;
        try
        {
            dt = new DataTable();
            if (ViewState["dt"] != null)
                dt = (DataTable)ViewState["dt"];
            if (dt.Rows.Count > 0 && dt!=null)
            {
                requesttype = Convert.ToString(Request.QueryString["requesttype"]);
                MSG_TYPE = ViewState["MSG"].ToString();
                int concnt, monthcnt;
                bool isexist = false;
                ConDt = new DataTable();
                mnthdt = new DataTable();
                mnthdt = dt.DefaultView.ToTable(true, "monthname");
                int rcount = mnthdt.Rows.Count;
                string[,] arrData = new string[rcount, 500];
                string[,] arrData1 = new string[30, 500];
                for (int i = 0; i < rcount; i++)
                {
                    arrData[i, 0] = mnthdt.Rows[i]["monthname"].ToString();
                }

                if (MSG_TYPE == "TPA")
                {
                    ConDt = dt.DefaultView.ToTable(true, "tpacode");
                    for (monthcnt = 0; monthcnt < rcount; monthcnt++)
                    {
                        concnt = 1;
                        foreach (DataRow dr1 in dt.Rows)
                        {
                            isexist = false;
                            foreach (DataRow dr in ConDt.Rows)
                            {
                                if ((dr["tpacode"].ToString().Trim().Equals(dr1["tpacode"].ToString().Trim())) && arrData[monthcnt, 0].Equals(dr1["MONTHNAME"].ToString().Trim()))
                                {
                                    arrData[monthcnt, concnt] = dr1["COUNT"].ToString();
                                    arrData1[monthcnt, concnt] = dr1["TPANAME"].ToString().Trim().Replace("'", "").Replace("&", "and");
                                    isexist = true;
                                    break;
                                }
                            }
                            if (!isexist)
                            {
                                arrData[monthcnt, concnt] = "0";
                                arrData1[monthcnt, concnt] = dr1["TPANAME"].ToString().Trim().Replace("'", "").Replace("&", "and");
                            }
                            concnt++;
                        }
                    }
                }
                else if (MSG_TYPE == "DATE")
                {
                    ConDt = dt.DefaultView.ToTable(true, "DAY");
                    for (monthcnt = 0; monthcnt < rcount; monthcnt++)
                    {
                        concnt = 1;
                        foreach (DataRow dr1 in dt.Rows)
                        {
                            isexist = false;
                            foreach (DataRow dr in ConDt.Rows)
                            {
                                if ((dr["DAY"].ToString().Trim().Equals(dr1["DAY"].ToString().Trim())) && arrData[monthcnt, 0].Equals(dr1["MONTHNAME"].ToString().Trim()))
                                {
                                    arrData[monthcnt, concnt] = dr1["COUNT"].ToString();
                                    arrData1[monthcnt, concnt] = dr1["DAY"].ToString().Trim();
                                    isexist = true;
                                    break;
                                }
                            }
                            if (!isexist)
                            {
                                arrData[monthcnt, concnt] = "0";
                                arrData1[monthcnt, concnt] = dr1["DAY"].ToString().Trim();

                            }
                            concnt++;
                        }
                    }

                }
                else if (MSG_TYPE == "HOSPNAME")
                {
                    ConDt = dt.DefaultView.ToTable(true, "HOSPCODE");
                    for (monthcnt = 0; monthcnt < rcount; monthcnt++)
                    {
                        concnt = 1;
                        foreach (DataRow dr1 in dt.Rows)
                        {
                            isexist = false;
                            foreach (DataRow dr in ConDt.Rows)
                            {
                                if ((dr["HOSPCODE"].ToString().Trim().Equals(dr1["HOSPCODE"].ToString().Trim())) && arrData[monthcnt, 0].Equals(dr1["MONTHNAME"].ToString().Trim()))
                                {
                                    arrData[monthcnt, concnt] = dr1["COUNT"].ToString();
                                    arrData1[monthcnt, concnt] = dr1["HOSPNAME"].ToString().Trim().Replace("'", "").Replace("&", "and");
                                    isexist = true;
                                    break;
                                }
                            }
                            if (!isexist)
                            {
                                arrData[monthcnt, concnt] = "0";
                                arrData1[monthcnt, concnt] = dr1["HOSPNAME"].ToString().Trim().Replace("'", "").Replace("&", "and");
                            }
                            concnt++;
                        }
                    }

                }
                else if (MSG_TYPE == "STATUS")
                {
                    if (requesttype == "Claims")
                    {
                        ConDt = dt.DefaultView.ToTable(true, "CLAIMSTATUS");
                        for (monthcnt = 0; monthcnt < rcount; monthcnt++)
                        {
                            concnt = 1;
                            foreach (DataRow dr1 in dt.Rows)
                            {
                                isexist = false;
                                foreach (DataRow dr in ConDt.Rows)
                                {
                                    if ((dr["CLAIMSTATUS"].ToString().Trim().Equals(dr1["CLAIMSTATUS"].ToString().Trim())) && arrData[monthcnt, 0].Equals(dr1["monthname"].ToString().Trim()))
                                    {
                                        arrData[monthcnt, concnt] = dr1["COUNT"].ToString();
                                        arrData1[monthcnt, concnt] = dr1["CLAIMSTATUS"].ToString().Trim();
                                        isexist = true;
                                        break;
                                    }
                                }
                                if (!isexist)
                                {
                                    arrData[monthcnt, concnt] = "0";
                                    arrData1[monthcnt, concnt] = dr1["CLAIMSTATUS"].ToString().Trim();
                                }
                                concnt++;
                            }
                        }
                    }
                    else
                    {
                        ConDt = dt.DefaultView.ToTable(true, "preauthstatus");
                        for (monthcnt = 0; monthcnt < rcount; monthcnt++)
                        {
                            concnt = 1;
                            foreach (DataRow dr1 in dt.Rows)
                            {
                                isexist = false;
                                foreach (DataRow dr in ConDt.Rows)
                                {
                                    if ((dr["preauthstatus"].ToString().Trim().Equals(dr1["preauthstatus"].ToString().Trim())) && arrData[monthcnt, 0].Equals(dr1["monthname"].ToString().Trim()))
                                    {
                                        arrData[monthcnt, concnt] = dr1["COUNT"].ToString();
                                        arrData1[monthcnt, concnt] = dr1["preauthstatus"].ToString().Trim();
                                        isexist = true;
                                        break;
                                    }
                                }
                                if (!isexist)
                                {
                                    arrData[monthcnt, concnt] = "0";
                                    arrData1[monthcnt, concnt] = dr1["preauthstatus"].ToString().Trim();
                                }
                                concnt++;
                            }
                        }
                    }

                }
                string strXML, strCategories;
                strXML = "<graph caption='' decimalPrecision='0'  formatNumberScale='0' showLegend='0'> >";
                strCategories = "<categories>";
                DataRow dr2 = dt.Rows[0];
                ArrayList myal = new ArrayList();
                string color = "";
                Color colorcode;
                Random rand = new Random();
                for (int j = 0; j <= ConDt.Rows.Count; j++)
                {
                    colorcode = Color.FromArgb(rand.Next(0, 256), rand.Next(0, 256), rand.Next(0, 256));
                    color = colorcode.Name;
                    myal.Insert(j, "<dataset seriesName='" + arrData1[0, j] + "' color='" + color + "'>");
                }

                strCategories += "<category name='" + dr2["MONTHNAME"].ToString().Trim() + "' />";
                for (monthcnt = 0; monthcnt < rcount; monthcnt++)
                {
                    foreach (DataRow dr1 in dt.Rows)
                    {
                        if (arrData[monthcnt, 0].Trim().Equals(dr1["MONTHNAME"].ToString().Trim()))
                        {
                            for (int j = 0; j <= ConDt.Rows.Count; j++)
                            {
                                myal[j] += "<set value='" + arrData[monthcnt, j] + "' />";
                            }
                        }
                    }
                }
                strCategories += "</categories>";
                {
                    for (int j = 0; j <= ConDt.Rows.Count; j++)
                    {
                        myal[j] += "</dataset>";
                    }
                }
                strXML += strCategories;
                for (int j = 1; j < myal.Count; j++)
                {
                    strXML += myal[j].ToString();
                }
                strXML += "</graph>";

                return FusionCharts.RenderChart("../FusionCharts/FCF_MSColumn2D.swf", "", strXML, "HealthSprint", "900", "550", true, true);
            }
            else
            {
                return null;
            }
        }
        finally
        {
            if (ConDt != null)
                ConDt.Dispose();
            if (mnthdt != null)
                mnthdt.Dispose();
            if (dt != null)
                dt.Dispose();

        }
    }
    #endregion
}
