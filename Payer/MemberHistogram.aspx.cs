using System;
using System.Data;
using System.Web;
using System.Collections;
using InfoSoftGlobal;
using System.Drawing;

public partial class Payer_MemberHistogram : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    DataTable dt = new DataTable();
    string todate = ""; string PayerZone = ""; string fromdate = ""; string Branch = ""; string PolicyType = "";
    string sql = ""; string Corporate = ""; string Membertype = ""; string MemberStatus = ""; string apptype = "";
    string todatepassed = ""; string fromdatepassed = ""; string monthyear = ""; string msg1 = ""; string clickvalue = ""; string branchid = ""; string policyid = ""; string corpname = "";
    MISBAL objMISBAL = null;
    #endregion
   
    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] == null)
        {
            Response.Redirect("../hConnect/SessionExpiredhCon.htm");
        }
        else
        {
            if (!IsPostBack)
            {
                if (validate())
                {
                    GenerateGraph();
                }
                else
                {
                    Label2.Text = "Invalid data";
                }
            }
        }
    }
    #endregion

    #region PRIVATE METHODS
    private void GenerateGraph()
    {
        try
        {
            validmonth();
            string entitycode = Session["entitycode"].ToString();
            clickvalue = Convert.ToString(Request.QueryString["str"]).Trim();
            int cvlength = clickvalue.Length;
            apptype = clickvalue.Substring(cvlength - 1).ToString();

            monthyear = Convert.ToString(Request.QueryString["monyear"]).ToString().Trim();
            PayerZone = Convert.ToString(Request.QueryString["PayerZone"]).ToString().Trim();
            Branch = Convert.ToString(Request.QueryString["Branch"]).ToString().Trim();
            PolicyType = Convert.ToString(Request.QueryString["PolicyType"]).ToString().Trim();
            Corporate = Convert.ToString(Request.QueryString["Corporate"]).ToString().Trim();
            Membertype = Convert.ToString(Request.QueryString["Membertype"]).ToString().Trim();
            MemberStatus = Convert.ToString(Request.QueryString["MemberStatus"]).ToString().Trim();
            todatepassed = Convert.ToString(Request.QueryString["todate"]).Trim();
            fromdatepassed = Convert.ToString(Request.QueryString["fromdate"]).Trim();
            branchid = Convert.ToString(Request.QueryString["branchid"]).ToString().Trim();
            policyid = Convert.ToString(Request.QueryString["policyid"]).ToString().Trim();
            corpname = Convert.ToString(Request.QueryString["corpname"]).ToString().Trim();

            objMISBAL = new MISBAL();
            dt = objMISBAL.GenerateMemberHistogram(entitycode, PayerZone, Branch, PolicyType, apptype, Corporate, MemberStatus, todate, fromdate, Membertype);
            string appclick = "";
            if (apptype == "0")
            {
                appclick = "Retail";
            }
            if (apptype == "1")
            {
                appclick = "Corporate";
            }
            if (apptype == "2")
            {
                appclick = "Government";
            }
            if (apptype == "3")
            {
                appclick = "ALL";
            }

            if (PayerZone != "Select Branch Zone")
            {

                msg1 += ", Payer Zone : " + PayerZone;
            }
            if (Branch != "0")
            {

                msg1 += ", Branch : " + branchid;
            }
            if (PolicyType != "0")
            {

                msg1 += ", Policy Type : " + policyid;
            }
            if (Corporate != "0")
            {

                msg1 += ", Corporate : " + corpname;
            }
            if (MemberStatus != "Select Member Status")
            {

                msg1 += ", Member Status : " + MemberStatus;
            }

            Label2.Text = "Member Status Wise case volume for Member type:" + appclick + msg1 + " for Month: " + Label1.Text;
        }
        finally
        {
            if (objMISBAL != null) objMISBAL = null;
        }
        
        
    }

    protected void validmonth()
    {
        monthyear = Convert.ToString(Request.QueryString["monyear"]).ToString();
        if ((monthyear.Contains("'")) || (monthyear.Contains("--")) || (monthyear.Contains(";")) || (monthyear.Contains("<")) || (monthyear.Contains("/>")))
        {
            Label2.Text = "Invalid data";
        }
        else
        {
            string month = "";
            string abc = "";
            DateTime currdt = DateTime.Now.AddDays(1);
            TimeSpan ts = new TimeSpan(60, 0, 0, 0);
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
            int len = monthyear.Length;
            month = monthyear.Substring(0, len - 4).Trim().ToString();
            Label1.Text = monthyear;
            string year = monthyear.Substring(len - 4).ToString();
            string currmonth = currdt.Date.ToString("MMM").ToUpper();
            string currdate = currdt.Date.ToString("dd/MM/yyyy");
            string curryear = currdt.Date.ToString("yyyy");
            string[,] monthindex = new string[,] 
    {
        {"JAN", "01"}, {"FEB", "02"}, {"MAR", "03"},{"APR", "04"},{"MAY", "05"},{"JUN", "06"},     
        {"JUL", "07"}, {"AUG", "08"},{"SEP", "09"},{"OCT", "10"},{"NOV", "11"},{"DEC", "12"}
        
    };
            for (int i = 0; i <= monthindex.GetUpperBound(0); i++)
            {
                if (monthindex[i, 0] == month.Substring(0,3).ToUpper())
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
    }

    public string CreateChart()
    {
        DataTable mnthdt = null;
        DataTable ConDt = null;
        try
        {
            if (dt.Rows.Count > 0)
            {

                string entitytype = Session["entitytype"].ToString();
                string entitycode = Session["entitycode"].ToString();
                string userrole = Session["userrole"].ToString();
                int concnt, monthcnt;
                bool isexist = false;
                mnthdt = dt.DefaultView.ToTable(true, "monthname");
                int rcount = mnthdt.Rows.Count;
                string[,] arrData1 = new string[30, 500];
                string[,] arrData = new string[rcount, 500];
                for (int i = 0; i < rcount; i++)
                {
                    arrData[i, 0] = mnthdt.Rows[i]["monthname"].ToString();
                }
                ConDt = dt.DefaultView.ToTable(true, "status");
                for (monthcnt = 0; monthcnt < rcount; monthcnt++)
                {
                    concnt = 1;
                    foreach (DataRow dr1 in dt.Rows)
                    {
                        isexist = false;
                        foreach (DataRow dr in ConDt.Rows)
                        {
                            if ((dr["status"].ToString().Equals(dr1["status"].ToString())) && arrData[monthcnt, 0].Equals(dr1["MONTHNAME"].ToString().Trim()))
                            {
                                arrData[monthcnt, concnt] = dr1["COUNT"].ToString();
                                arrData1[monthcnt, concnt] = dr1["status"].ToString();
                                isexist = true;
                                break;
                            }
                        }
                        if (!isexist)
                        {
                            arrData[monthcnt, concnt] = "";
                            arrData1[monthcnt, concnt] = dr1["status"].ToString();
                        }
                        concnt++;
                    }
                }
                string strXML, strCategories;
                strXML = "<graph caption='' decimalPrecision='0' formatNumberScale='0' showLegend='0'  >";
                strCategories = "<categories>";
                if (dt.Rows.Count > 0)
                {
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

                    return FusionCharts.RenderChart("../FusionCharts/FCF_MSColumn2D.swf", "", strXML, "HealthSprint1", "900", "550", true, true);
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }
        }
        finally
        {
            if (mnthdt != null) mnthdt.Dispose();
            if (ConDt != null) ConDt.Dispose();
        }
    }

    private bool validate()
    {
        HelperBAL objhelperBAL = new HelperBAL();
        bool retval = true;
        if ((Request.QueryString["PayerZone"]) != null)
        {
            PayerZone = Convert.ToString(Request.QueryString["PayerZone"]).ToString();
            if ((PayerZone.Length > 3) && (PayerZone.Length <= 50))
            {
                if (objhelperBAL.CheckBlackList(PayerZone))
                {
                    retval = false;
                }
            }
        }
        else
        {
            retval = false;
        }
        if ((Request.QueryString["Branch"]) != null)
        {
            Branch = Convert.ToString(Request.QueryString["Branch"]).ToString();
            if ((Branch.Length > 3) && (Branch.Length <= 50))
            {
                if (objhelperBAL.CheckBlackList(Branch))
                {
                    retval = false;
                }
            }
        }
        else
        {
            retval = false;
        }
        if ((Request.QueryString["PolicyType"]) != null)
        {
            PolicyType = Convert.ToString(Request.QueryString["PolicyType"]).ToString();
            if ((PolicyType.Length > 3) && (PolicyType.Length <= 50))
            {
                if (objhelperBAL.CheckBlackList(PolicyType))
                {
                    retval = false;
                }
            }
        }
        else
        {
            retval = false;
        }
        if ((Request.QueryString["Corporate"]) != null)
        {
            Corporate = Convert.ToString(Request.QueryString["Corporate"]).ToString();
            if ((Corporate.Length > 3) && (Corporate.Length <= 25))
            {
                if (objhelperBAL.CheckBlackList(Corporate))
                {
                    retval = false;
                }
            }
        }
        else
        {
            retval = false;
        }
        if ((Request.QueryString["Membertype"]) != null)
        {
            Membertype = Convert.ToString(Request.QueryString["Membertype"]).ToString();
            if ((Membertype.Length > 3) && (Membertype.Length <= 30))
            {
                if (objhelperBAL.CheckBlackList(Membertype))
                {
                    retval = false;
                }
            }
        }
        else
        {
            retval = false;
        }
        if ((Request.QueryString["MemberStatus"]) != null)
        {
            MemberStatus = Convert.ToString(Request.QueryString["MemberStatus"]).ToString();
            if ((MemberStatus.Length > 3) && (MemberStatus.Length <= 50))
            {
                if (objhelperBAL.CheckBlackList(MemberStatus))
                {
                    retval = false;
                }
            }
        }
        else
        {
            retval = false;
        }
        if ((Request.QueryString["todate"]) != null)
        {
            todatepassed = Convert.ToString(Request.QueryString["todate"]).Trim();
            if (todatepassed.Length == 10)
            {
                if (todatepassed.Contains("/"))
                {
                    if (objhelperBAL.CheckBlackList(todatepassed))
                    {
                        retval = false;
                    }
                }
                else
                {
                    retval = false;
                }
            }
        }
        else
        {
            if (todatepassed.Length != 0)
            {
                retval = false;
            }
        }
        if ((Request.QueryString["fromdate"]) != null)
        {
            fromdatepassed = Convert.ToString(Request.QueryString["fromdate"]).Trim();
            if (fromdatepassed.Length == 10)
            {
                if (fromdatepassed.Contains("/"))
                {
                    if (objhelperBAL.CheckBlackList(fromdatepassed))
                    {
                        retval = false;
                    }
                }
                else
                {
                    retval = false;
                }
            }
        }
        else
        {
            if (fromdatepassed.Length != 0)
            {
                retval = false;
            }
        }
       if ((Request.QueryString["str"]) != null)
        {
            clickvalue = Convert.ToString(Request.QueryString["str"]).Trim();
            if ((clickvalue.Length > 3) && (clickvalue.Length <= 100))
            {
                if (objhelperBAL.CheckBlackList(clickvalue))
                {
                    retval = false;
                }
            }
        }
        else
        {
            retval = false;
        }
        if ((Request.QueryString["monyear"]) != null)
        {
            monthyear = Convert.ToString(Request.QueryString["monyear"]).ToString();
            if (monthyear.Length == 8)
            {
                if (objhelperBAL.CheckBlackList(monthyear))
                {
                    retval = false;
                }
            }
        }
        else
        {
            retval = false;
        }
        if ((Request.QueryString["branchid"]) != null)
        {
            branchid = Convert.ToString(Request.QueryString["branchid"]).ToString();
            if ((branchid.Length > 3) && (branchid.Length <= 50))
            {
                if (objhelperBAL.CheckBlackList(branchid))
                {
                    retval = false;
                }
            }
        }
        else
        {
            retval = false;
        }
        if ((Request.QueryString["policyid"]) != null)
        {
            policyid = Convert.ToString(Request.QueryString["policyid"]).ToString();
            if ((policyid.Length > 3) && (policyid.Length <= 50))
            {
                if (objhelperBAL.CheckBlackList(policyid))
                {
                    retval = false;
                }
            }
        }
        else
        {
            retval = false;
        }
        if ((Request.QueryString["corpname"]) != null)
        {
            corpname = Convert.ToString(Request.QueryString["corpname"]).ToString();
            if ((corpname.Length > 3) && (corpname.Length <= 50))
            {
                if (objhelperBAL.CheckBlackList(corpname))
                {
                    retval = false;
                }
            }
        }
        else
        {
            retval = false;
        }
        return retval;
    }
    #endregion
}
