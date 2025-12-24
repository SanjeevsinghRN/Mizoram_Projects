using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using Oracle.ManagedDataAccess.Client;

public partial class PPN_TPA_UI_TPAValidateTAT : System.Web.UI.Page
{
    OracleConnection conn = new OracleConnection(ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString);
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] == null)
        {
            Response.Redirect("~/hConnect/SessionExpiredhCon.htm");
        }
        string cachekey = "PPNTPATATV_" + Session.SessionID;
        DataTable dt = new DataTable();
        Label2.Text = "";
        Panel1.Visible = true;
        if (!IsPostBack)
        {
            getTPA();
            getTPAZOne();
            if (Request.QueryString["hospitalcode"] != null)
            {
                if (HospitalDDL.Items.FindByValue(Convert.ToString(Request.QueryString["hospitalcode"])) != null)
                {
                    HospitalDDL.Items.FindByValue(Convert.ToString(Request.QueryString["hospitalcode"])).Selected = true;
                }
            }
            if (Request.QueryString["status"] != null)
            {
                if (statusDDL.Items.FindByValue(Convert.ToString(Request.QueryString["status"])) != null)
                {
                    statusDDL.Items.FindByValue(Convert.ToString(Request.QueryString["status"])).Selected = true;
                }
            }
            if (Request.QueryString["requesttype"] != null)
            {
                if (RequestTypeDDL.Items.FindByValue(Convert.ToString(Request.QueryString["requesttype"])) != null)
                {
                    RequestTypeDDL.Items.FindByValue(Convert.ToString(Request.QueryString["requesttype"])).Selected = true;
                }
            }
            if (Request.QueryString["fromdate"] != null)
            {
                if (Request.QueryString["fromdate"].Length == 10)
                {
                    txtFromDate.Value = Request.QueryString["fromdate"];
                }
            }
            if (Request.QueryString["todate"] != null)
            {
                if (Request.QueryString["todate"].Length == 10)
                {
                    txtToDate.Value = Request.QueryString["todate"];
                }
            }
        }
        string condition = "";
        string sql = "";
        string dateQuery = ValidateDates();
        string fromdate = txtFromDate.Value.Trim();
        string todate = txtToDate.Value.Trim();
        string status = statusDDL.SelectedValue;
        string hospitalname = HospitalDDL.SelectedItem.Text.Replace("'", "");
        string tpaZone = DDLtpaZone.SelectedItem.Text.Trim();
        string msg = "TAT wise Monthly case volume for last 60 days";
        string msg1 = "TAT wise Monthly case volume ";
        if (HospitalDDL.SelectedIndex > 0)
        {
            condition += "AND hospcode='" + HospitalDDL.SelectedValue.Trim() + "'";
            msg = msg + ",Hospital: " + hospitalname;
            msg1 = msg1 + ",Hospital: " + hospitalname;
        }
        if (DDLtpaZone.SelectedIndex > 0)
        {
            condition += " AND tpazone ='" + DDLtpaZone.SelectedValue.Trim() + "'";
            msg = msg + ",TPA Zone: " + tpaZone;
            msg1 = msg1 + ",TPA Zone: " + tpaZone;
        }
        if (statusDDL.SelectedIndex > 0)
        {
            if (RequestTypeDDL.SelectedItem.Text.Equals("Claims"))
            {
                condition += " AND CLAIMSTATUS ='" + statusDDL.SelectedItem.Text.Trim() + "'";
            }
            else
            {
                condition += " AND preauthstatus ='" + statusDDL.SelectedItem.Text.Trim() + "'";
            }
            msg = msg + ",Status: " + status;
            msg1 = msg1 + ",Status: " + status;
        }
        msg1 = msg1 + "<br> between " + fromdate + " and " + todate;
        if (RequestTypeDDL.SelectedItem.Text.Equals("Claims"))
        {
            sql = "SELECT MAX(TO_CHAR(claimsubtime,'MON'))MONTH,MAX(TO_CHAR(claimsubtime,'yyyy')) YEAR,COUNT(a.refno) COUNT,MAX(TO_CHAR(claimsubtime,'yyyy/mm')) orderdata,MAX(ROUND(TO_NUMBER(b.vtime-claimsubtime)*1440))timediff,('TAT 0 to 2 hour')TAT FROM " + Session["getview"].ToString() + " a LEFT OUTER JOIN CGHS_CLAIM_VALID b ON (a.REFNO=b.REFNO AND a.CLAIM_HIST_TABLE_SZ=b.HID) WHERE ROUND(TO_NUMBER(b.vtime-claimsubtime)*1440)BETWEEN 0 AND 120   AND CLAIMSTATUS<>'UNSUBMITTED' " + condition + " " + dateQuery + "  GROUP BY TO_CHAR(claimsubtime,'yyyy/mm')" +
                "UNION SELECT MAX(TO_CHAR(claimsubtime,'MON'))MONTH,MAX(TO_CHAR(claimsubtime,'yyyy')) YEAR,COUNT(a.refno) COUNT,MAX(TO_CHAR(claimsubtime,'yyyy/mm')) orderdata,MAX(ROUND(TO_NUMBER(b.vtime-claimsubtime)*1440))timediff,('TAT 2 to 4 hour')TAT FROM " + Session["getview"].ToString() + " a LEFT OUTER JOIN CGHS_CLAIM_VALID b ON (a.REFNO=b.REFNO AND a.CLAIM_HIST_TABLE_SZ=b.HID) WHERE ROUND(TO_NUMBER(b.vtime-claimsubtime)*1440)BETWEEN 120 AND 240  AND CLAIMSTATUS<>'UNSUBMITTED' " + condition + " " + dateQuery + " GROUP BY TO_CHAR(claimsubtime,'yyyy/mm')" +
                "UNION SELECT MAX(TO_CHAR(claimsubtime,'MON'))MONTH,MAX(TO_CHAR(claimsubtime,'yyyy')) YEAR,COUNT(a.refno) COUNT,MAX(TO_CHAR(claimsubtime,'yyyy/mm')) orderdata,MAX(ROUND(TO_NUMBER(b.vtime-claimsubtime)*1440))timediff,('TAT 4 to 6 hour')TAT FROM " + Session["getview"].ToString() + " a LEFT OUTER JOIN CGHS_CLAIM_VALID b ON (a.REFNO=b.REFNO AND a.CLAIM_HIST_TABLE_SZ=b.HID) WHERE ROUND(TO_NUMBER(b.vtime-claimsubtime)*1440)BETWEEN 240 AND 360  AND CLAIMSTATUS<>'UNSUBMITTED' " + condition + " " + dateQuery + "  GROUP BY TO_CHAR(claimsubtime,'yyyy/mm')" +
                "UNION SELECT MAX(TO_CHAR(claimsubtime,'MON'))MONTH,MAX(TO_CHAR(claimsubtime,'yyyy')) YEAR,COUNT(a.refno) COUNT,MAX(TO_CHAR(claimsubtime,'yyyy/mm')) orderdata,MAX(ROUND(TO_NUMBER(b.vtime-claimsubtime)*1440))timediff,('TAT 6 to 10 hour')TAT FROM " + Session["getview"].ToString() + " a LEFT OUTER JOIN CGHS_CLAIM_VALID b ON (a.REFNO=b.REFNO AND a.CLAIM_HIST_TABLE_SZ=b.HID) WHERE ROUND(TO_NUMBER(b.vtime-claimsubtime)*1440)BETWEEN 360 AND 600  AND CLAIMSTATUS<>'UNSUBMITTED' " + condition + " " + dateQuery + "  GROUP BY TO_CHAR(claimsubtime,'yyyy/mm')" +
                "UNION SELECT MAX(TO_CHAR(claimsubtime,'MON'))MONTH,MAX(TO_CHAR(claimsubtime,'yyyy')) YEAR,COUNT(a.refno) COUNT,MAX(TO_CHAR(claimsubtime,'yyyy/mm')) orderdata,MAX(ROUND(TO_NUMBER(b.vtime-claimsubtime)*1440))timediff,('TAT > 10 hour')TAT FROM " + Session["getview"].ToString() + " a LEFT OUTER JOIN CGHS_CLAIM_VALID b ON (a.REFNO=b.REFNO AND a.CLAIM_HIST_TABLE_SZ=b.HID) WHERE ROUND(TO_NUMBER(b.vtime-claimsubtime)*1440)>600  AND CLAIMSTATUS<>'UNSUBMITTED' " + condition + " " + dateQuery + "  GROUP BY TO_CHAR(claimsubtime,'yyyy/mm')  ORDER BY orderdata ASC";
        }
        else
        {
            sql = "SELECT MAX(TO_CHAR(TO_DATE(datetime,'MM/dd/yyyy HH12:MI:SSAM'),'MON'))MONTH,MAX(TO_CHAR(TO_DATE(datetime,'MM/dd/yyyy HH12:MI:SSAM'),'yyyy')) YEAR,COUNT(a.refno) COUNT,MAX(TO_CHAR(TO_DATE(datetime,'MM/dd/yyyy HH12:MI:SSAM'),'yyyy/mm')) orderdata,MAX(ROUND(TO_NUMBER(b.vtime-TO_DATE(datetime,'MM/dd/yyyy HH12:MI:SS AM'))*1440))timediff,('TAT 0 to 2 hour')TAT FROM " + Session["getview"].ToString() + " a LEFT OUTER JOIN CGHS_PREAUTH_VALID b ON (a.REFNO=b.REFNO AND a.HIST_TABLE_SIZE=b.HID) WHERE ROUND(TO_NUMBER(b.vtime-TO_DATE(datetime,'MM/dd/yyyy HH12:MI:SS AM'))*1440)BETWEEN 0 AND 120  " + condition + " " + dateQuery + " GROUP BY TO_CHAR(TO_DATE(datetime,'MM/dd/yyyy HH12:MI:SSAM'),'yyyy/mm')" +
                 " UNION SELECT MAX(TO_CHAR(TO_DATE(datetime,'MM/dd/yyyy HH12:MI:SSAM'),'MON'))MONTH,MAX(TO_CHAR(TO_DATE(datetime,'MM/dd/yyyy HH12:MI:SSAM'),'yyyy')) YEAR,COUNT(a.refno) COUNT,MAX(TO_CHAR(TO_DATE(datetime,'MM/dd/yyyy HH12:MI:SSAM'),'yyyy/mm')) orderdata,MAX(ROUND(TO_NUMBER(b.vtime-TO_DATE(datetime,'MM/dd/yyyy HH12:MI:SS AM'))*1440))timediff,('TAT 2 to 4 hour')TAT FROM " + Session["getview"].ToString() + " a LEFT OUTER JOIN CGHS_PREAUTH_VALID b ON (a.REFNO=b.REFNO AND a.HIST_TABLE_SIZE=b.HID) WHERE ROUND(TO_NUMBER(b.vtime-TO_DATE(datetime,'MM/dd/yyyy HH12:MI:SS AM'))*1440)BETWEEN 120 AND 240  " + condition + " " + dateQuery + " GROUP BY TO_CHAR(TO_DATE(datetime,'MM/dd/yyyy HH12:MI:SSAM'),'yyyy/mm')" +
                 "UNION SELECT MAX(TO_CHAR(TO_DATE(datetime,'MM/dd/yyyy HH12:MI:SSAM'),'MON'))MONTH,MAX(TO_CHAR(TO_DATE(datetime,'MM/dd/yyyy HH12:MI:SSAM'),'yyyy')) YEAR,COUNT(a.refno) COUNT,MAX(TO_CHAR(TO_DATE(datetime,'MM/dd/yyyy HH12:MI:SSAM'),'yyyy/mm')) orderdata,MAX(ROUND(TO_NUMBER(b.vtime-TO_DATE(datetime,'MM/dd/yyyy HH12:MI:SS AM'))*1440))timediff,('TAT 4 to 6 hour')TAT FROM " + Session["getview"].ToString() + " a LEFT OUTER JOIN CGHS_PREAUTH_VALID b ON (a.REFNO=b.REFNO AND a.HIST_TABLE_SIZE=b.HID) WHERE ROUND(TO_NUMBER(b.vtime-TO_DATE(datetime,'MM/dd/yyyy HH12:MI:SS AM'))*1440)BETWEEN 240 AND 360  " + condition + " " + dateQuery + " GROUP BY TO_CHAR(TO_DATE(datetime,'MM/dd/yyyy HH12:MI:SSAM'),'yyyy/mm')" +
                 "UNION SELECT MAX(TO_CHAR(TO_DATE(datetime,'MM/dd/yyyy HH12:MI:SSAM'),'MON'))MONTH,MAX(TO_CHAR(TO_DATE(datetime,'MM/dd/yyyy HH12:MI:SSAM'),'yyyy')) YEAR,COUNT(a.refno) COUNT,MAX(TO_CHAR(TO_DATE(datetime,'MM/dd/yyyy HH12:MI:SSAM'),'yyyy/mm')) orderdata,MAX(ROUND(TO_NUMBER(b.vtime-TO_DATE(datetime,'MM/dd/yyyy HH12:MI:SS AM'))*1440))timediff,('TAT 6 to 10 hour')TAT FROM " + Session["getview"].ToString() + " a LEFT OUTER JOIN CGHS_PREAUTH_VALID b ON (a.REFNO=b.REFNO AND a.HIST_TABLE_SIZE=b.HID) WHERE ROUND(TO_NUMBER(b.vtime-TO_DATE(datetime,'MM/dd/yyyy HH12:MI:SS AM'))*1440)BETWEEN 360 AND 600  " + condition + " " + dateQuery + " GROUP BY TO_CHAR(TO_DATE(datetime,'MM/dd/yyyy HH12:MI:SSAM'),'yyyy/mm')" +
                 "UNION SELECT MAX(TO_CHAR(TO_DATE(datetime,'MM/dd/yyyy HH12:MI:SSAM'),'MON'))MONTH,MAX(TO_CHAR(TO_DATE(datetime,'MM/dd/yyyy HH12:MI:SSAM'),'yyyy')) YEAR,COUNT(a.refno) COUNT,MAX(TO_CHAR(TO_DATE(datetime,'MM/dd/yyyy HH12:MI:SSAM'),'yyyy/mm')) orderdata,MAX(ROUND(TO_NUMBER(b.vtime-TO_DATE(datetime,'MM/dd/yyyy HH12:MI:SS AM'))*1440))timediff,('TAT > 10 hour')TAT FROM " + Session["getview"].ToString() + " a LEFT OUTER JOIN CGHS_PREAUTH_VALID b ON (a.REFNO=b.REFNO AND a.HIST_TABLE_SIZE=b.HID) WHERE ROUND(TO_NUMBER(b.vtime-TO_DATE(datetime,'MM/dd/yyyy HH12:MI:SS AM'))*1440)>600   " + condition + " " + dateQuery + " GROUP BY TO_CHAR(TO_DATE(datetime,'MM/dd/yyyy HH12:MI:SSAM'),'yyyy/mm') ORDER BY orderdata ASC";
        }
        OracleDataAdapter da = new OracleDataAdapter();
        da.SelectCommand = new OracleCommand(sql, conn);
        if ((txtFromDate.Value.Length == 10) && (txtToDate.Value.Length == 10))
        {
            OracleParameter fromparam = da.SelectCommand.Parameters.Add("fromparam", txtFromDate.Value);
            fromparam.Value = txtFromDate.Value;
            OracleParameter tillparam = da.SelectCommand.Parameters.Add("tillparam", txtToDate.Value);
            tillparam.Value = txtToDate.Value;
        }
        da.Fill(dt);
        string temp = "";
        string month = "";
        string count = "";
        string tat = "";
        string monthname = "";
        char[] ch = new char[] { '|' };
        if (dt.Rows.Count > 0)
        {
            foreach (DataRow dr in dt.Rows)
            {
                monthname = monthname + "|" + dr[0].ToString();
                temp = dr[0].ToString() + "\\n" + "(" + dr[1].ToString() + ")";
                month = month + "|" + temp;
                count = count + "|" + dr[2].ToString();
                tat = tat + "|" + dr[5].ToString();
            }
            ViewState["month"] = month.Trim(ch);
            ViewState["count"] = count.Trim(ch);
            ViewState["tat"] = tat.Trim(ch);
            ViewState["monthname"] = monthname.Trim(ch);
        }
        else
        {
            ViewState["month"] = "";
            ViewState["count"] = "";
            ViewState["tat"] = "";
            ViewState["monthname"] = "";
            Label2.Text = "<br> There is No TAT Graph to Display !!";
            Panel1.Visible = false;
        }
        if (fromdate == "" || todate == "")
        {
            Label1.Text = msg;
        }
        else
        {
            Label1.Text = msg1;
        }

    }
    public void getTPA()
    {
        string entitycode = Session["entitycode"].ToString();
        string keyEntityCodeCahe = entitycode + "_AFF";
        DataTable getAffHospDT;
        if (Cache[keyEntityCodeCahe] == null)
        {
            string selectQuery = "select hospcode,hospname from masterhospital where hospcode in(select hospcode from affiliation where tpacode='" + entitycode + "')";
            getAffHospDT = Helper.GetDataTableGiveSql(selectQuery);
            Cache.Insert(keyEntityCodeCahe, getAffHospDT, null, DateTime.MaxValue, TimeSpan.FromMinutes(25));
        }
        getAffHospDT = (DataTable)Cache[keyEntityCodeCahe];
        HospitalDDL.DataSource = getAffHospDT;
        HospitalDDL.DataTextField = Convert.ToString(getAffHospDT.Columns[1]);
        HospitalDDL.DataValueField = Convert.ToString(getAffHospDT.Columns[0]);
        HospitalDDL.DataBind();
        HospitalDDL.Items.Insert(0, "  All ");

        ListItem[] status = Helper.GetTpastatus();
        foreach (ListItem item in status)
        {
            statusDDL.Items.Add(item.Text);
        }
        status = Helper.GetHospitalStatus();
        foreach (ListItem item in status)
        {
            statusDDL.Items.Add(item.Text);
        }
        statusDDL.Items.Insert(0, "All status");

    }
    public void getTPAZOne()
    {
        string entitycode = Session["entitycode"].ToString();
        if (Cache["AffZone"] == null)
        {
            Helper.GetAffZone();
        }
        DataTable zonedt = (DataTable)Cache["AffZone"];
        bool flag = false;
        int i = 0;
        if (entitycode.Contains("CGHS"))
        {
            DDLtpaZone.Items.Insert(i, "Select CGHS Zone");
            DDLtpaZone.Items[i].Value = "0";
        }
        else if (entitycode.Contains("ECHS"))
        {
            DDLtpaZone.Items.Insert(i, "Select ECHS Zone");
            DDLtpaZone.Items[i].Value = "0";
        }
        else
        {
            DDLtpaZone.Items.Insert(i, "Select TPA Zone");
            DDLtpaZone.Items[i].Value = "0";
        }

        foreach (DataRow row in zonedt.Rows)
        {
            if (row["PAYERCODE"].ToString().Equals(entitycode))
            {
                flag = true;
                string[] Zonename = row["ZONENAME"].ToString().Split('|');
                for (i = 0; i < Zonename.Length; i++)
                {
                    DDLtpaZone.Items.Insert(i + 1, Zonename[i]);
                    DDLtpaZone.Items[i + 1].Value = Zonename[i];
                }
                break;
            }
        }

        if (!flag)
        {
            if (Application["TPAZONE"] == null)
            {
                Application["TPAZONE"] = Helper.GetTPAZone();
            }
            zonedt = (DataTable)Application["TPAZONE"];
            DDLtpaZone.DataSource = zonedt;
            DDLtpaZone.DataTextField = Convert.ToString(zonedt.Columns[0]);
            DDLtpaZone.DataBind();
            DDLtpaZone.Items.Insert(0, "Select TPA Zone");
        }

    }
    protected string ValidateDates()
    {
        string dateQuery = "";
        string calender1 = txtFromDate.Value.Trim();
        string calender2 = txtToDate.Value.Trim();
        if ((calender1.Length == 10) && (calender2.Length == 10) && (calender1.Contains("/")) && (calender2.Contains("/")))
        {
            string[] fdateArr = calender1.Split('/');
            string[] tdareArr = calender2.Split('/');
            string fromdate = fdateArr[0].ToString() + "/" + fdateArr[1].ToString() + "/" + fdateArr[2].ToString();
            string tilldate = tdareArr[0].ToString() + "/" + tdareArr[1].ToString() + "/" + tdareArr[2].ToString();
            if (RequestTypeDDL.SelectedItem.Text.Equals("Claims"))
            {
                dateQuery = @" and claimsubtime between to_date(:fromparam,'dd/mm/yyyy') and to_date(:tillparam,'dd/mm/yyyy')+1 ";
            }
            else
            {
                dateQuery = @" and to_date(datetime,'MM/dd/YYYY HH12:MI:SSAM') between to_date(:fromparam,'dd/mm/yyyy') and to_date(:tillparam,'dd/mm/yyyy')+1 ";
            }

            return dateQuery;
        }
        else
        {
            if (RequestTypeDDL.SelectedItem.Text.Equals("Claims"))
            {
                dateQuery = "  and claimsubtime >sysdate-60 ";
            }
            else
            {
                dateQuery = "  and to_date(datetime,'MM/dd/YYYY HH12:MI:SSAM') >sysdate-60 ";
            }
            return dateQuery;
        }
    }
    protected void BTNTATV_Click(object sender, EventArgs e)
    {

    }
}
