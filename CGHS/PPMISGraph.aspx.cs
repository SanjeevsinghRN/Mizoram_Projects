using System;
using System.Data;
//using System.Configuration;
//using System.Collections;
using System.Web;
//using System.Web.Security;
using System.Web.UI;
//using System.Web.UI.WebControls;
//using System.Web.UI.WebControls.WebParts;
//using System.Web.UI.HtmlControls;
//using Oracle.ManagedDataAccess.Client;
using System.Drawing;
using InfoSoftGlobal;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;
using System.Collections;
using System.Configuration;

public partial class CGHS_PPMISGraph : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    int AgeGap = 10;
    int AgeGroupCnt = 8;
    string connStringModified = ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString;
    #endregion

    #region EVAENT METHODS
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
                if (!IsPostBack)
                {
                    Lblmsg.Text = "";
                    string entitycode = Session["entitycode"].ToString();
                    string entitytype = Session["entitytype"].ToString();
                    switch (entitytype)
                    {
                        case "H":
                            HospitalDDL.Visible = false;
                            LblH.Visible = false;
                            fillddlTPA();
                            break;
                        case "T":
                            ddlTPA.Visible = false;
                            LblPayer.Visible = false;
                            fillHospitalDDL();
                            break;
                        case "HS":
                            LblH.Visible = true;
                            LblPayer.Visible = true;
                            ddlTPA.Visible = true;
                            HospitalDDL.Visible = true;
                            fillddlTPA();
                            fillHospitalDDL();
                            break;
                        case "I":
                            ddlTPA.Visible = false;
                            LblPayer.Visible = false;
                            fillHospitalDDL();
                            break;
                        case "D":
                            HospitalDDL.Visible = false;
                            LblH.Visible = false;
                            fillddlTPA();
                            break;
                        case "C":
                            ddlTPA.Visible = false;
                            LblPayer.Visible = false;
                            fillHospitalDDL();
                            break;
                        case "P":
                            break;
                        case "B":
                            break;
                    }
                    if (Application["PrepolicyStatus"] == null)
                    {
                        Application["PrepolicyStatus"] = Helper.GetPrepolicyStatus();
                    }
                    statusDDL.Items.Clear();
                    ListItem[] status = (ListItem[])Application["PrepolicyStatus"];
                    statusDDL.Items.AddRange(status);
                    CaseVolumePieChart();
                    CaseVolumeBarGraph();
                    TATLineGraph();
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
    }

    protected void BTNGenerateMIS_Click(object sender, EventArgs e)
    {
        CaseVolumePieChart();
        CaseVolumeBarGraph();
        TATLineGraph();
    }
    #endregion

    #region PRIVATE METHODS
    private void fillddlTPA()
    {
        if (Application["AllCorporate"] == null)
        {
            Application["AllCorporate"] = Helper.GetALLCorporate();
        }
        if (Application["AllTPA"] == null)
        {
            Application["AllTPA"] = Helper.GetALLTPA();
        }
        if (Application["AllInsuranceCompany"] == null)
        {
            Application["AllInsuranceCompany"] = Helper.GetALLInsuranceCompany();
        }
        DataTable corpdt = (DataTable)Application["AllCorporate"];
        DataTable tpadt = (DataTable)Application["AllTPA"];
        DataTable allinsdt = (DataTable)Application["AllInsuranceCompany"];
        DataTable payerdt = new DataTable();
        payerdt.Merge(corpdt);
        payerdt.Merge(tpadt);
        payerdt.Merge(allinsdt);
        ddlTPA.DataSource = payerdt;
        ddlTPA.DataTextField = payerdt.Columns[1].ToString();
        ddlTPA.DataValueField = payerdt.Columns[0].ToString();
        payerdt.DefaultView.Sort=payerdt.Columns[1].ColumnName;
        ddlTPA.DataBind();
        ddlTPA.Items.Insert(0, "  All ");
        
    }
    private void fillHospitalDDL()
    {
        if (Application["AllHospitals"] == null)
        {
            Application["AllHospitals"] = Helper.GetALLHospitals();
        }
        if (Application["AllDCLabs"] == null)
        {
            Application["AllDCLabs"] = Helper.GetALLDCLabs();
        }
        DataTable hospdt = (DataTable)Application["AllHospitals"];
        DataTable dclabdt = (DataTable)Application["AllDCLabs"];
        DataTable providerdt = new DataTable();
        providerdt.Merge(hospdt);
        providerdt.Merge(dclabdt);
        HospitalDDL.DataSource = providerdt;
        HospitalDDL.DataTextField = providerdt.Columns[1].ToString();
        HospitalDDL.DataValueField = providerdt.Columns[0].ToString();
        providerdt.DefaultView.Sort = providerdt.Columns[1].ColumnName;
        HospitalDDL.DataBind();
        HospitalDDL.Items.Insert(0, "  All ");
    }
    protected void CaseVolumePieChart()
    {
        string entitytype = Session["entitytype"].ToString();
        string sql = "";
        string condition = "";
        string dateQuery = ValidateDates();
        if (statusDDL.SelectedIndex > 0)
        {
            condition += " AND status = :status ";
        }
     
        switch (entitytype)
        {
            case "D":
            case "H":
                if (ddlTPA.SelectedIndex > 0)
                {
                    condition += " AND c.INSCOMPCODE = :inscompcode ";
                }
                if (ddlTPA.SelectedIndex > 0)
                {
                    if ((ddlTPA.SelectedIndex > 0) && (statusDDL.SelectedIndex > 0))
                    {
                        sql = "SELECT TO_CHAR(subtime,'MONTH')MONTH ,COUNT(a.refid)COUNT,MAX(TO_CHAR(subtime,'yyyy/MM')) orderdata FROM CUSTOMERINFODETAILS a,INSMEDICALTESTINFO b,DCRESPONSE c WHERE  a.refid=b.refid AND b.refid=c.refid and a.dccode='" + Session["entitycode"].ToString() + "' " + condition + " " + dateQuery + "  GROUP BY TO_CHAR(subtime,'MONTH'),TO_CHAR(subtime,'yyyy/MM') ORDER BY orderdata ASC";
                    }
                    else
                    {
                        sql = "SELECT MAX(status)status,COUNT(a.refid)COUNT FROM CUSTOMERINFODETAILS a,INSMEDICALTESTINFO b,DCRESPONSE c WHERE  a.refid=b.refid  AND b.refid=c.refid  and a.dccode='" + Session["entitycode"].ToString() + "' " + condition + " " + dateQuery + " GROUP BY c.status";
                    }
                }
                else
                {
                    sql = "SELECT MAX(inscompname)inscompname,COUNT(a.refid)COUNT FROM CUSTOMERINFODETAILS a,INSMEDICALTESTINFO b,DCRESPONSE c WHERE a.refid=b.refid  AND b.refid=c.refid and a.dccode='" + Session["entitycode"].ToString() + "'  " + condition + " " + dateQuery + " GROUP BY c.INSCOMPCODE";
                }
                break;
            case "I":
            case "T":
            case "C":
                if (HospitalDDL.SelectedIndex > 0)
                {
                    condition += " AND DCCODE = :DCCODE ";
                }
                if (HospitalDDL.SelectedIndex > 0)
                {
                    if ((HospitalDDL.SelectedIndex > 0) && (statusDDL.SelectedIndex > 0))
                    {
                        sql = "SELECT TO_CHAR(subtime,'MONTH')MONTH ,COUNT(a.refid)COUNT,MAX(TO_CHAR(subtime,'yyyy/MM')) orderdata FROM CUSTOMERINFODETAILS a,INSMEDICALTESTINFO b,DCRESPONSE c WHERE a.refid is not null AND a.refid=b.refid AND b.refid=c.refid and c.inscompcode='" + Session["entitycode"].ToString() + "' " + condition + " " + dateQuery + " GROUP BY TO_CHAR(subtime,'MONTH'),TO_CHAR(subtime,'yyyy/MM') ORDER BY orderdata ASC";
                    }
                    else
                    {
                        sql = "SELECT MAX(status)status,COUNT(a.refid)COUNT FROM CUSTOMERINFODETAILS a,INSMEDICALTESTINFO b,DCRESPONSE c WHERE a.refid is not null AND  a.refid=b.refid  AND b.refid=c.refid  and c.inscompcode='" + Session["entitycode"].ToString() + "' " + condition + " " + dateQuery + " GROUP BY c.status";
                    }
                }
                else
                {
                    sql = "SELECT MAX(dclabname)dclabname,COUNT(a.refid)COUNT FROM CUSTOMERINFODETAILS a,INSMEDICALTESTINFO b,DCRESPONSE c WHERE a.refid is not null and a.refid=b.refid  AND b.refid=c.refid and c.inscompcode='" + Session["entitycode"].ToString() + "' " + condition + " " + dateQuery + " GROUP BY a.DCCODE";
                }
                break;
            case "HS":
                if (ddlTPA.SelectedIndex > 0)
                {
                    condition += " and  c.inscompcode =:inscompname ";
                }
                if (HospitalDDL.SelectedIndex > 0)
                {
                    condition += " and  a.dccode =:dccode ";
                }
                if (HospitalDDL.SelectedIndex > 0)
                {
                    if ((ddlTPA.SelectedIndex > 0) && (statusDDL.SelectedIndex > 0))
                    {
                        sql = "SELECT TO_CHAR(subtime,'MONTH')MONTH ,COUNT(a.refid)COUNT,MAX(TO_CHAR(subtime,'yyyy/MM')) orderdata FROM CUSTOMERINFODETAILS a,INSMEDICALTESTINFO b,DCRESPONSE c WHERE a.refid is not null AND a.refid=b.refid AND b.refid=c.refid  " + condition + dateQuery + " GROUP BY TO_CHAR(subtime,'MONTH'),TO_CHAR(subtime,'yyyy/MM') ORDER BY orderdata ASC";
                    }
                    else if (ddlTPA.SelectedIndex > 0)
                    {
                        sql = "SELECT MAX(status)status,COUNT(a.refid)COUNT FROM CUSTOMERINFODETAILS a,INSMEDICALTESTINFO b,DCRESPONSE c WHERE a.refid is not null AND  a.refid=b.refid  AND b.refid=c.refid  " + condition + dateQuery + " GROUP BY c.status";
                    }
                    else
                    {
                        sql = "SELECT MAX(inscompname)inscompname,COUNT(a.refid)COUNT FROM CUSTOMERINFODETAILS a,INSMEDICALTESTINFO b,DCRESPONSE c WHERE a.refid=b.refid  AND b.refid=c.refid  " + condition + dateQuery + " GROUP BY c.INSCOMPCODE";
                    }
                }
                else
                {
                    sql = "SELECT MAX(dclabname)dclabname,COUNT(a.refid)COUNT FROM CUSTOMERINFODETAILS a,INSMEDICALTESTINFO b,DCRESPONSE c WHERE a.refid IS NOT NULL AND a.refid=b.refid  AND b.refid=c.refid  " + condition + dateQuery + " GROUP BY a.DCCODE";
                }
                break;
        }
        DataTable dt1 = new DataTable();
        OracleConnection conn = new OracleConnection(connStringModified);
        OracleCommand cmd = new OracleCommand(sql, conn);
        OracleDataAdapter da = new OracleDataAdapter(cmd);
        if (statusDDL.SelectedIndex > 0)
        {
            cmd.Parameters.Add("@status", statusDDL.SelectedItem.Text.Trim());
        }
            switch (entitytype)
            {
                case "D":
                case "H":
                    if (ddlTPA.SelectedIndex > 0)
                    {
                        cmd.Parameters.Add("@inscompcode", ddlTPA.SelectedValue.Trim());
                    }
                    break;
                case "I":
                case "T":
                case "C":
                    if (HospitalDDL.SelectedIndex > 0)
                    {
                        cmd.Parameters.Add("@DCCODE", HospitalDDL.SelectedValue.Trim());
                    } 
                    break;
                case "HS":
                    if (ddlTPA.SelectedIndex > 0)
                    {
                        cmd.Parameters.Add("@inscompcode", ddlTPA.SelectedValue.Trim());
                    }
                    if (HospitalDDL.SelectedIndex > 0)
                    {
                        cmd.Parameters.Add("@DCCODE", HospitalDDL.SelectedValue.Trim());
                    }
                    break;
            }
        if ((txtFromDate.Value.Length == 10) && (txtToDate.Value.Length == 10))
        {
            cmd.Parameters.Add("@fromparam", txtFromDate.Value.Trim());
            cmd.Parameters.Add("@tillparam", txtToDate.Value.Trim());
        }
        da.Fill(dt1);
        string temp = "";
        string temp1 = "";
        char[] ch = new char[] { '|' };
        int cnt = dt1.Rows.Count;
        if (cnt > 0)
        {
            chartpie.Visible = true;
            foreach (DataRow dr in dt1.Rows)
            {
                temp = temp + "|" + dr[0].ToString();
                temp1 = temp1 + "|" + dr[1].ToString();
            }
            temp = temp.Replace("'", "");
            ViewState["piename"] = temp.Trim(ch);
            ViewState["pievalue"] = temp1.Trim(ch);
        }
        else
        {
            chartpie.Visible = false;
            ViewState["piename"] = "";
            ViewState["pievalue"] = "";
        }
        da.Dispose();
        dt1.Dispose();
    }
    protected void CaseVolumeBarGraph()
    {
        string entitytype = Session["entitytype"].ToString();
        string sql = "";
        string condition = "";
        string dateQuery = ValidateDates();
        if (statusDDL.SelectedIndex > 0)
        {
            condition += " AND status = :status ";
        }
        switch (entitytype)
        {
            case "D":
            case "H":
                ViewState["tpaname"] = ddlTPA.SelectedItem.Text.Trim();
                if (ddlTPA.SelectedIndex > 0)
                {
                    condition += " AND c.INSCOMPCODE = :inscompcode ";
                }
                sql = "SELECT TO_CHAR(subtime,'MON')MONTH,TO_CHAR(subtime,'yyyy')year,COUNT(a.refid)COUNT,MAX(TO_CHAR(subtime,'yyyy/MM')) orderdata FROM CUSTOMERINFODETAILS a,INSMEDICALTESTINFO b,DCRESPONSE c WHERE a.refid is not null " + condition + " and a.refid=b.refid AND b.refid=c.refid and a.dccode='" + Session["entitycode"].ToString() + "' " + dateQuery + "  GROUP BY TO_CHAR(subtime,'MON'),TO_CHAR(subtime,'yyyy/MM'),TO_CHAR(subtime,'yyyy') ORDER BY orderdata ASC";
                break;
            case "I":
            case "T":
            case "C":
                ViewState["hospname"] = HospitalDDL.SelectedItem.Text.Trim();
                if (HospitalDDL.SelectedIndex > 0)
                {
                    condition += " AND DCCODE = :DCCODE ";
                }
                sql = "SELECT TO_CHAR(subtime,'MON')MONTH,TO_CHAR(subtime,'yyyy')year,COUNT(a.refid)COUNT,MAX(TO_CHAR(subtime,'yyyy/MM')) orderdata FROM CUSTOMERINFODETAILS a,INSMEDICALTESTINFO b,DCRESPONSE c WHERE  a.refid is not null " + condition + " AND a.refid=b.refid AND b.refid=c.refid and c.inscompcode='" + Session["entitycode"].ToString() + "' " + dateQuery + " GROUP BY TO_CHAR(subtime,'MON'),TO_CHAR(subtime,'yyyy/MM'),TO_CHAR(subtime,'yyyy') ORDER BY orderdata ASC";
                break;
            case "HS":
                ViewState["tpaname"] = ddlTPA.SelectedItem.Text.Trim();
                ViewState["hospname"] = HospitalDDL.SelectedItem.Text.Trim();
                if (ddlTPA.SelectedIndex > 0)
                {
                    condition += " and  c.inscompcode =:inscompname ";
                }
                if (HospitalDDL.SelectedIndex > 0)
                {
                    condition += " and  a.dccode =:dccode ";
                }
                sql = "SELECT TO_CHAR(subtime,'MON')MONTH,TO_CHAR(subtime,'yyyy')year,COUNT(a.refid)COUNT,MAX(TO_CHAR(subtime,'yyyy/MM')) orderdata FROM CUSTOMERINFODETAILS a,INSMEDICALTESTINFO b,DCRESPONSE c WHERE  a.refid is not null AND a.refid=b.refid AND b.refid=c.refid  " + condition + dateQuery + " GROUP BY TO_CHAR(subtime,'MON'),TO_CHAR(subtime,'yyyy/MM'),TO_CHAR(subtime,'yyyy') ORDER BY orderdata ASC";
                break;
        }
        DataTable dt1 = new DataTable();
        OracleConnection conn = new OracleConnection(connStringModified);
        OracleCommand cmd = new OracleCommand(sql, conn);
        OracleDataAdapter da = new OracleDataAdapter(cmd);
        if (statusDDL.SelectedIndex > 0)
        {
            cmd.Parameters.Add("@status", statusDDL.SelectedItem.Text.Trim());
        }
        switch (entitytype)
        {
            case "D":
            case "H":
                if (ddlTPA.SelectedIndex > 0)
                {
                    cmd.Parameters.Add("@inscompcode", ddlTPA.SelectedValue.Trim());
                } 
                break;
            case "I":
            case "T":
            case "C":
                if (HospitalDDL.SelectedIndex > 0)
                {
                    cmd.Parameters.Add("@DCCODE", HospitalDDL.SelectedValue.Trim());
                } 
                break;
            case "HS":
                if (ddlTPA.SelectedIndex > 0)
                {
                    cmd.Parameters.Add("@inscompcode", ddlTPA.SelectedValue.Trim());
                } 
                if (HospitalDDL.SelectedIndex > 0)
                {
                    cmd.Parameters.Add("@DCCODE", HospitalDDL.SelectedValue.Trim());
                }
                break;
        }

        if ((txtFromDate.Value.Length == 10) && (txtToDate.Value.Length == 10))
        {
            cmd.Parameters.Add("@fromparam", txtFromDate.Value.Trim());
            cmd.Parameters.Add("@tillparam", txtToDate.Value.Trim());
        }
        da.Fill(dt1);
        string temp = "";
        string temp1 = "";
        string temp2 = "";
        char[] ch = new char[] { '|' };
        int cnt = dt1.Rows.Count;
        if (cnt > 0)
        {
            chartbar.Visible = true;
            foreach (DataRow dr in dt1.Rows)
            {
                temp = dr[0].ToString() + "\\n" + "(" + dr[1].ToString() + ")";
                temp2 = temp2 + "|" + temp;
                temp1 = temp1 + "|" + dr[2].ToString();
            }
            ViewState["barname"] = temp2.Trim(ch);
            ViewState["barvalue"] = temp1.Trim(ch);
        }
        else
        {
            chartbar.Visible = false;
            ViewState["barname"] = "";
            ViewState["barvalue"] = "";
        }
        da.Dispose();
        dt1.Dispose();
    }
    protected void TATLineGraph()
    {
        string entitytype = Session["entitytype"].ToString();
        string sql = "";
        string condition = "";
        string dateQuery = ValidateDates();
        if (statusDDL.SelectedIndex > 0)
        {
            condition += " AND status = :status ";
        }
        switch (entitytype)
        {
            case "D":
            case "H":
                if (ddlTPA.SelectedIndex > 0)
                {
                    condition += " AND c.INSCOMPCODE = :inscompcode ";
                }
                sql = "SELECT MAX(TO_CHAR(TO_DATE(SCHEDULEDATE,'dd/MM/YYYY'),'MON'))MONTH,MAX(TO_CHAR(TO_DATE(SCHEDULEDATE,'dd/MM/YYYY'),'YYYY'))YEAR,COUNT(refid)COUNT,MAX(TO_CHAR(TO_DATE(SCHEDULEDATE,'dd/MM/YYYY'),'yyyy/mm'))orderdata,MAX(ROUND(TO_NUMBER(pro-(TO_DATE(SCHEDULEDATE1,'dd/MM/yyyy HH12:MI:SSAM')))*1440))TMDIFF,('TAT 0 to 2 hour')TAT FROM (SELECT  CASE WHEN trim(SCHEDULETIME)='0 AM' OR trim(SCHEDULETIME)='0 PM'THEN TO_CHAR(TO_DATE((b.SCHEDULEDATE),'dd/MM/yyyy'),'dd/MM/yyyy')||' '||12||':00:00 '||(SUBSTR(b.SCHEDULETIME,LENGTH(b.SCHEDULETIME)-1,2))WHEN SCHEDULEDATE IS NOT NULL THEN TO_CHAR(TO_DATE((b.SCHEDULEDATE),'dd/MM/yyyy'),'dd/MM/yyyy')||' '||(SUBSTR(b.SCHEDULETIME,1,2))||':00:00 '||(SUBSTR(b.SCHEDULETIME,LENGTH(b.SCHEDULETIME)-1,2)) ELSE NULL END SCHEDULEDATE1,b.SCHEDULEDATE SCHEDULEDATE,a.refid,a.custname,a.inscompname,TO_CHAR(a.subtime,'dd/MM/YYYY HH12:MI:SSAM') subtime,c.PROCESSTIME AS pro,TO_CHAR(c.processtime,'dd/MM/YYYY HH12:MI:SSAM') processtime,c.timediff,c.status,a.mailstatus,a.lastpostedby,c.TOTALBILLAMT,TO_CHAR(a.subtime,'MM/dd/yyyy HH12:MI:SSAM') dateorder,TO_CHAR(c.processtime,'MM/dd/yyyy HH12:MI:SSAM') dateorder1 FROM CUSTOMERINFODETAILS a,INSMEDICALTESTINFO b,DCRESPONSE c WHERE  a.refid=b.refid AND b.refid=c.refid AND a.dccode='" + Session["entitycode"].ToString() + "' " + condition + dateQuery + ") WHERE ROUND(TO_NUMBER(pro-(TO_DATE(SCHEDULEDATE1,'dd/MM/yyyy HH12:MI:SSAM')))*1440) BETWEEN 0 AND 120   GROUP BY TO_CHAR(TO_DATE(SCHEDULEDATE,'dd/MM/YYYY'),'yyyy/mm')" +
                      "UNION SELECT MAX(TO_CHAR(TO_DATE(SCHEDULEDATE,'dd/MM/YYYY'),'MON'))MONTH,MAX(TO_CHAR(TO_DATE(SCHEDULEDATE,'dd/MM/YYYY'),'YYYY'))YEAR,COUNT(refid)COUNT,MAX(TO_CHAR(TO_DATE(SCHEDULEDATE,'dd/MM/YYYY'),'yyyy/mm'))orderdata,MAX(ROUND(TO_NUMBER(pro-(TO_DATE(SCHEDULEDATE1,'dd/MM/yyyy HH12:MI:SSAM')))*1440))TMDIFF,('TAT 2 to 4 hour')TAT FROM (SELECT  CASE WHEN trim(SCHEDULETIME)='0 AM' OR trim(SCHEDULETIME)='0 PM'THEN TO_CHAR(TO_DATE((b.SCHEDULEDATE),'dd/MM/yyyy'),'dd/MM/yyyy')||' '||12||':00:00 '||(SUBSTR(b.SCHEDULETIME,LENGTH(b.SCHEDULETIME)-1,2))WHEN SCHEDULEDATE IS NOT NULL THEN TO_CHAR(TO_DATE((b.SCHEDULEDATE),'dd/MM/yyyy'),'dd/MM/yyyy')||' '||(SUBSTR(b.SCHEDULETIME,1,2))||':00:00 '||(SUBSTR(b.SCHEDULETIME,LENGTH(b.SCHEDULETIME)-1,2)) ELSE NULL END SCHEDULEDATE1,b.SCHEDULEDATE SCHEDULEDATE,a.refid,a.custname,a.inscompname,TO_CHAR(a.subtime,'dd/MM/YYYY HH12:MI:SSAM') subtime,c.PROCESSTIME AS pro,TO_CHAR(c.processtime,'dd/MM/YYYY HH12:MI:SSAM') processtime,c.timediff,c.status,a.mailstatus,a.lastpostedby,c.TOTALBILLAMT,TO_CHAR(a.subtime,'MM/dd/yyyy HH12:MI:SSAM') dateorder,TO_CHAR(c.processtime,'MM/dd/yyyy HH12:MI:SSAM') dateorder1 FROM CUSTOMERINFODETAILS a,INSMEDICALTESTINFO b,DCRESPONSE c WHERE  a.refid=b.refid AND b.refid=c.refid AND a.dccode='" + Session["entitycode"].ToString() + "' " + condition + dateQuery + " ) WHERE ROUND(TO_NUMBER(pro-(TO_DATE(SCHEDULEDATE1,'dd/MM/yyyy HH12:MI:SSAM')))*1440) BETWEEN 120 AND 240   GROUP BY TO_CHAR(TO_DATE(SCHEDULEDATE,'dd/MM/YYYY'),'yyyy/mm')" +
                      "UNION SELECT MAX(TO_CHAR(TO_DATE(SCHEDULEDATE,'dd/MM/YYYY'),'MON'))MONTH,MAX(TO_CHAR(TO_DATE(SCHEDULEDATE,'dd/MM/YYYY'),'YYYY'))YEAR,COUNT(refid)COUNT,MAX(TO_CHAR(TO_DATE(SCHEDULEDATE,'dd/MM/YYYY'),'yyyy/mm'))orderdata,MAX(ROUND(TO_NUMBER(pro-(TO_DATE(SCHEDULEDATE1,'dd/MM/yyyy HH12:MI:SSAM')))*1440))TMDIFF,('TAT 4 to 6 hour')TAT FROM (SELECT  CASE WHEN trim(SCHEDULETIME)='0 AM' OR trim(SCHEDULETIME)='0 PM'THEN TO_CHAR(TO_DATE((b.SCHEDULEDATE),'dd/MM/yyyy'),'dd/MM/yyyy')||' '||12||':00:00 '||(SUBSTR(b.SCHEDULETIME,LENGTH(b.SCHEDULETIME)-1,2))WHEN SCHEDULEDATE IS NOT NULL THEN TO_CHAR(TO_DATE((b.SCHEDULEDATE),'dd/MM/yyyy'),'dd/MM/yyyy')||' '||(SUBSTR(b.SCHEDULETIME,1,2))||':00:00 '||(SUBSTR(b.SCHEDULETIME,LENGTH(b.SCHEDULETIME)-1,2)) ELSE NULL END SCHEDULEDATE1,b.SCHEDULEDATE SCHEDULEDATE,a.refid,a.custname,a.inscompname,TO_CHAR(a.subtime,'dd/MM/YYYY HH12:MI:SSAM') subtime,c.PROCESSTIME AS pro,TO_CHAR(c.processtime,'dd/MM/YYYY HH12:MI:SSAM') processtime,c.timediff,c.status,a.mailstatus,a.lastpostedby,c.TOTALBILLAMT,TO_CHAR(a.subtime,'MM/dd/yyyy HH12:MI:SSAM') dateorder,TO_CHAR(c.processtime,'MM/dd/yyyy HH12:MI:SSAM') dateorder1 FROM CUSTOMERINFODETAILS a,INSMEDICALTESTINFO b,DCRESPONSE c WHERE  a.refid=b.refid AND b.refid=c.refid AND a.dccode='" + Session["entitycode"].ToString() + "' " + condition + dateQuery + ") WHERE ROUND(TO_NUMBER(pro-(TO_DATE(SCHEDULEDATE1,'dd/MM/yyyy HH12:MI:SSAM')))*1440) BETWEEN 240 AND 360   GROUP BY TO_CHAR(TO_DATE(SCHEDULEDATE,'dd/MM/YYYY'),'yyyy/mm')" +
                      "UNION SELECT MAX(TO_CHAR(TO_DATE(SCHEDULEDATE,'dd/MM/YYYY'),'MON'))MONTH,MAX(TO_CHAR(TO_DATE(SCHEDULEDATE,'dd/MM/YYYY'),'YYYY'))YEAR,COUNT(refid)COUNT,MAX(TO_CHAR(TO_DATE(SCHEDULEDATE,'dd/MM/YYYY'),'yyyy/mm'))orderdata,MAX(ROUND(TO_NUMBER(pro-(TO_DATE(SCHEDULEDATE1,'dd/MM/yyyy HH12:MI:SSAM')))*1440))TMDIFF,('TAT 6 to 10 hour')TAT FROM (SELECT  CASE WHEN trim(SCHEDULETIME)='0 AM' OR trim(SCHEDULETIME)='0 PM'THEN TO_CHAR(TO_DATE((b.SCHEDULEDATE),'dd/MM/yyyy'),'dd/MM/yyyy')||' '||12||':00:00 '||(SUBSTR(b.SCHEDULETIME,LENGTH(b.SCHEDULETIME)-1,2))WHEN SCHEDULEDATE IS NOT NULL THEN TO_CHAR(TO_DATE((b.SCHEDULEDATE),'dd/MM/yyyy'),'dd/MM/yyyy')||' '||(SUBSTR(b.SCHEDULETIME,1,2))||':00:00 '||(SUBSTR(b.SCHEDULETIME,LENGTH(b.SCHEDULETIME)-1,2)) ELSE NULL END SCHEDULEDATE1,b.SCHEDULEDATE SCHEDULEDATE,a.refid,a.custname,a.inscompname,TO_CHAR(a.subtime,'dd/MM/YYYY HH12:MI:SSAM') subtime,c.PROCESSTIME AS pro,TO_CHAR(c.processtime,'dd/MM/YYYY HH12:MI:SSAM') processtime,c.timediff,c.status,a.mailstatus,a.lastpostedby,c.TOTALBILLAMT,TO_CHAR(a.subtime,'MM/dd/yyyy HH12:MI:SSAM') dateorder,TO_CHAR(c.processtime,'MM/dd/yyyy HH12:MI:SSAM') dateorder1 FROM CUSTOMERINFODETAILS a,INSMEDICALTESTINFO b,DCRESPONSE c WHERE  a.refid=b.refid AND b.refid=c.refid  AND  a.dccode='" + Session["entitycode"].ToString() + "' " + condition + dateQuery + " ) WHERE ROUND(TO_NUMBER(pro-(TO_DATE(SCHEDULEDATE1,'dd/MM/yyyy HH12:MI:SSAM')))*1440) BETWEEN 360 AND 600    GROUP BY TO_CHAR(TO_DATE(SCHEDULEDATE,'dd/MM/YYYY'),'yyyy/mm')" +
                      "UNION SELECT MAX(TO_CHAR(TO_DATE(SCHEDULEDATE,'dd/MM/YYYY'),'MON'))MONTH,MAX(TO_CHAR(TO_DATE(SCHEDULEDATE,'dd/MM/YYYY'),'YYYY'))YEAR,COUNT(refid)COUNT,MAX(TO_CHAR(TO_DATE(SCHEDULEDATE,'dd/MM/YYYY'),'yyyy/mm'))orderdata,MAX(ROUND(TO_NUMBER(pro-(TO_DATE(SCHEDULEDATE1,'dd/MM/yyyy HH12:MI:SSAM')))*1440))TMDIFF,('TAT > 10 hour')TAT FROM (SELECT  CASE WHEN trim(SCHEDULETIME)='0 AM' OR trim(SCHEDULETIME)='0 PM'THEN TO_CHAR(TO_DATE((b.SCHEDULEDATE),'dd/MM/yyyy'),'dd/MM/yyyy')||' '||12||':00:00 '||(SUBSTR(b.SCHEDULETIME,LENGTH(b.SCHEDULETIME)-1,2))WHEN SCHEDULEDATE IS NOT NULL THEN TO_CHAR(TO_DATE((b.SCHEDULEDATE),'dd/MM/yyyy'),'dd/MM/yyyy')||' '||(SUBSTR(b.SCHEDULETIME,1,2))||':00:00 '||(SUBSTR(b.SCHEDULETIME,LENGTH(b.SCHEDULETIME)-1,2)) ELSE NULL END SCHEDULEDATE1,b.SCHEDULEDATE SCHEDULEDATE,a.refid,a.custname,a.inscompname,TO_CHAR(a.subtime,'dd/MM/YYYY HH12:MI:SSAM') subtime,c.PROCESSTIME AS pro,TO_CHAR(c.processtime,'dd/MM/YYYY HH12:MI:SSAM') processtime,c.timediff,c.status,a.mailstatus,a.lastpostedby,c.TOTALBILLAMT,TO_CHAR(a.subtime,'MM/dd/yyyy HH12:MI:SSAM') dateorder,TO_CHAR(c.processtime,'MM/dd/yyyy HH12:MI:SSAM') dateorder1 FROM CUSTOMERINFODETAILS a,INSMEDICALTESTINFO b,DCRESPONSE c WHERE  a.refid=b.refid AND b.refid=c.refid  AND a.dccode='" + Session["entitycode"].ToString() + "' " + condition + dateQuery + " ) WHERE ROUND(TO_NUMBER(pro-(TO_DATE(SCHEDULEDATE1,'dd/MM/yyyy HH12:MI:SSAM')))*1440) >600  AND TO_CHAR(TO_DATE(SCHEDULEDATE,'dd/MM/YYYY'),'YYYY') NOT IN('0008') GROUP BY TO_CHAR(TO_DATE(SCHEDULEDATE,'dd/MM/YYYY'),'yyyy/mm') ORDER BY orderdata ASC";

                break;
            case "I":
            case "T":
            case "C":
                if (HospitalDDL.SelectedIndex > 0)
                {
                    condition += " AND DCCODE = :DCCODE ";
                }
                sql = "SELECT MAX(TO_CHAR(TO_DATE(SCHEDULEDATE,'dd/MM/YYYY'),'MON'))MONTH,MAX(TO_CHAR(TO_DATE(SCHEDULEDATE,'dd/MM/YYYY'),'YYYY'))YEAR,COUNT(refid)COUNT,MAX(TO_CHAR(TO_DATE(SCHEDULEDATE,'dd/MM/YYYY'),'yyyy/mm'))orderdata,MAX(ROUND(TO_NUMBER(pro-(TO_DATE(SCHEDULEDATE1,'dd/MM/yyyy HH12:MI:SSAM')))*1440))TMDIFF,('TAT 0 to 2 hour')TAT FROM (SELECT  CASE WHEN trim(SCHEDULETIME)='0 AM' OR trim(SCHEDULETIME)='0 PM'THEN TO_CHAR(TO_DATE((b.SCHEDULEDATE),'dd/MM/yyyy'),'dd/MM/yyyy')||' '||12||':00:00 '||(SUBSTR(b.SCHEDULETIME,LENGTH(b.SCHEDULETIME)-1,2))WHEN SCHEDULEDATE IS NOT NULL THEN TO_CHAR(TO_DATE((b.SCHEDULEDATE),'dd/MM/yyyy'),'dd/MM/yyyy')||' '||(SUBSTR(b.SCHEDULETIME,1,2))||':00:00 '||(SUBSTR(b.SCHEDULETIME,LENGTH(b.SCHEDULETIME)-1,2)) ELSE NULL END SCHEDULEDATE1,b.SCHEDULEDATE SCHEDULEDATE,a.refid,a.custname,a.inscompname,TO_CHAR(a.subtime,'dd/MM/YYYY HH12:MI:SSAM') subtime,c.PROCESSTIME AS pro,TO_CHAR(c.processtime,'dd/MM/YYYY HH12:MI:SSAM') processtime,c.timediff,c.status,a.mailstatus,a.lastpostedby,c.TOTALBILLAMT,TO_CHAR(a.subtime,'MM/dd/yyyy HH12:MI:SSAM') dateorder,TO_CHAR(c.processtime,'MM/dd/yyyy HH12:MI:SSAM') dateorder1 FROM CUSTOMERINFODETAILS a,INSMEDICALTESTINFO b,DCRESPONSE c WHERE  a.refid=b.refid AND b.refid=c.refid AND c.inscompcode='" + Session["entitycode"].ToString() + "' " + condition + dateQuery + ") WHERE ROUND(TO_NUMBER(pro-(TO_DATE(SCHEDULEDATE1,'dd/MM/yyyy HH12:MI:SSAM')))*1440) BETWEEN 0 AND 120   GROUP BY TO_CHAR(TO_DATE(SCHEDULEDATE,'dd/MM/YYYY'),'yyyy/mm')" +
                     "UNION SELECT MAX(TO_CHAR(TO_DATE(SCHEDULEDATE,'dd/MM/YYYY'),'MON'))MONTH,MAX(TO_CHAR(TO_DATE(SCHEDULEDATE,'dd/MM/YYYY'),'YYYY'))YEAR,COUNT(refid)COUNT,MAX(TO_CHAR(TO_DATE(SCHEDULEDATE,'dd/MM/YYYY'),'yyyy/mm'))orderdata,MAX(ROUND(TO_NUMBER(pro-(TO_DATE(SCHEDULEDATE1,'dd/MM/yyyy HH12:MI:SSAM')))*1440))TMDIFF,('TAT 2 to 4 hour')TAT FROM (SELECT  CASE WHEN trim(SCHEDULETIME)='0 AM' OR trim(SCHEDULETIME)='0 PM'THEN TO_CHAR(TO_DATE((b.SCHEDULEDATE),'dd/MM/yyyy'),'dd/MM/yyyy')||' '||12||':00:00 '||(SUBSTR(b.SCHEDULETIME,LENGTH(b.SCHEDULETIME)-1,2))WHEN SCHEDULEDATE IS NOT NULL THEN TO_CHAR(TO_DATE((b.SCHEDULEDATE),'dd/MM/yyyy'),'dd/MM/yyyy')||' '||(SUBSTR(b.SCHEDULETIME,1,2))||':00:00 '||(SUBSTR(b.SCHEDULETIME,LENGTH(b.SCHEDULETIME)-1,2)) ELSE NULL END SCHEDULEDATE1,b.SCHEDULEDATE SCHEDULEDATE,a.refid,a.custname,a.inscompname,TO_CHAR(a.subtime,'dd/MM/YYYY HH12:MI:SSAM') subtime,c.PROCESSTIME AS pro,TO_CHAR(c.processtime,'dd/MM/YYYY HH12:MI:SSAM') processtime,c.timediff,c.status,a.mailstatus,a.lastpostedby,c.TOTALBILLAMT,TO_CHAR(a.subtime,'MM/dd/yyyy HH12:MI:SSAM') dateorder,TO_CHAR(c.processtime,'MM/dd/yyyy HH12:MI:SSAM') dateorder1 FROM CUSTOMERINFODETAILS a,INSMEDICALTESTINFO b,DCRESPONSE c WHERE  a.refid=b.refid AND b.refid=c.refid AND c.inscompcode='" + Session["entitycode"].ToString() + "' " + condition + dateQuery + " ) WHERE ROUND(TO_NUMBER(pro-(TO_DATE(SCHEDULEDATE1,'dd/MM/yyyy HH12:MI:SSAM')))*1440) BETWEEN 120 AND 240   GROUP BY TO_CHAR(TO_DATE(SCHEDULEDATE,'dd/MM/YYYY'),'yyyy/mm')" +
                     "UNION SELECT MAX(TO_CHAR(TO_DATE(SCHEDULEDATE,'dd/MM/YYYY'),'MON'))MONTH,MAX(TO_CHAR(TO_DATE(SCHEDULEDATE,'dd/MM/YYYY'),'YYYY'))YEAR,COUNT(refid)COUNT,MAX(TO_CHAR(TO_DATE(SCHEDULEDATE,'dd/MM/YYYY'),'yyyy/mm'))orderdata,MAX(ROUND(TO_NUMBER(pro-(TO_DATE(SCHEDULEDATE1,'dd/MM/yyyy HH12:MI:SSAM')))*1440))TMDIFF,('TAT 4 to 6 hour')TAT FROM (SELECT  CASE WHEN trim(SCHEDULETIME)='0 AM' OR trim(SCHEDULETIME)='0 PM'THEN TO_CHAR(TO_DATE((b.SCHEDULEDATE),'dd/MM/yyyy'),'dd/MM/yyyy')||' '||12||':00:00 '||(SUBSTR(b.SCHEDULETIME,LENGTH(b.SCHEDULETIME)-1,2))WHEN SCHEDULEDATE IS NOT NULL THEN TO_CHAR(TO_DATE((b.SCHEDULEDATE),'dd/MM/yyyy'),'dd/MM/yyyy')||' '||(SUBSTR(b.SCHEDULETIME,1,2))||':00:00 '||(SUBSTR(b.SCHEDULETIME,LENGTH(b.SCHEDULETIME)-1,2)) ELSE NULL END SCHEDULEDATE1,b.SCHEDULEDATE SCHEDULEDATE,a.refid,a.custname,a.inscompname,TO_CHAR(a.subtime,'dd/MM/YYYY HH12:MI:SSAM') subtime,c.PROCESSTIME AS pro,TO_CHAR(c.processtime,'dd/MM/YYYY HH12:MI:SSAM') processtime,c.timediff,c.status,a.mailstatus,a.lastpostedby,c.TOTALBILLAMT,TO_CHAR(a.subtime,'MM/dd/yyyy HH12:MI:SSAM') dateorder,TO_CHAR(c.processtime,'MM/dd/yyyy HH12:MI:SSAM') dateorder1 FROM CUSTOMERINFODETAILS a,INSMEDICALTESTINFO b,DCRESPONSE c WHERE  a.refid=b.refid AND b.refid=c.refid AND c.inscompcode='" + Session["entitycode"].ToString() + "' " + condition + dateQuery + ") WHERE ROUND(TO_NUMBER(pro-(TO_DATE(SCHEDULEDATE1,'dd/MM/yyyy HH12:MI:SSAM')))*1440) BETWEEN 240 AND 360   GROUP BY TO_CHAR(TO_DATE(SCHEDULEDATE,'dd/MM/YYYY'),'yyyy/mm')" +
                     "UNION SELECT MAX(TO_CHAR(TO_DATE(SCHEDULEDATE,'dd/MM/YYYY'),'MON'))MONTH,MAX(TO_CHAR(TO_DATE(SCHEDULEDATE,'dd/MM/YYYY'),'YYYY'))YEAR,COUNT(refid)COUNT,MAX(TO_CHAR(TO_DATE(SCHEDULEDATE,'dd/MM/YYYY'),'yyyy/mm'))orderdata,MAX(ROUND(TO_NUMBER(pro-(TO_DATE(SCHEDULEDATE1,'dd/MM/yyyy HH12:MI:SSAM')))*1440))TMDIFF,('TAT 6 to 10 hour')TAT FROM (SELECT  CASE WHEN trim(SCHEDULETIME)='0 AM' OR trim(SCHEDULETIME)='0 PM'THEN TO_CHAR(TO_DATE((b.SCHEDULEDATE),'dd/MM/yyyy'),'dd/MM/yyyy')||' '||12||':00:00 '||(SUBSTR(b.SCHEDULETIME,LENGTH(b.SCHEDULETIME)-1,2))WHEN SCHEDULEDATE IS NOT NULL THEN TO_CHAR(TO_DATE((b.SCHEDULEDATE),'dd/MM/yyyy'),'dd/MM/yyyy')||' '||(SUBSTR(b.SCHEDULETIME,1,2))||':00:00 '||(SUBSTR(b.SCHEDULETIME,LENGTH(b.SCHEDULETIME)-1,2)) ELSE NULL END SCHEDULEDATE1,b.SCHEDULEDATE SCHEDULEDATE,a.refid,a.custname,a.inscompname,TO_CHAR(a.subtime,'dd/MM/YYYY HH12:MI:SSAM') subtime,c.PROCESSTIME AS pro,TO_CHAR(c.processtime,'dd/MM/YYYY HH12:MI:SSAM') processtime,c.timediff,c.status,a.mailstatus,a.lastpostedby,c.TOTALBILLAMT,TO_CHAR(a.subtime,'MM/dd/yyyy HH12:MI:SSAM') dateorder,TO_CHAR(c.processtime,'MM/dd/yyyy HH12:MI:SSAM') dateorder1 FROM CUSTOMERINFODETAILS a,INSMEDICALTESTINFO b,DCRESPONSE c WHERE  a.refid=b.refid AND b.refid=c.refid  AND  c.inscompcode='" + Session["entitycode"].ToString() + "' " + condition + dateQuery + " ) WHERE ROUND(TO_NUMBER(pro-(TO_DATE(SCHEDULEDATE1,'dd/MM/yyyy HH12:MI:SSAM')))*1440) BETWEEN 360 AND 600    GROUP BY TO_CHAR(TO_DATE(SCHEDULEDATE,'dd/MM/YYYY'),'yyyy/mm')" +
                     "UNION SELECT MAX(TO_CHAR(TO_DATE(SCHEDULEDATE,'dd/MM/YYYY'),'MON'))MONTH,MAX(TO_CHAR(TO_DATE(SCHEDULEDATE,'dd/MM/YYYY'),'YYYY'))YEAR,COUNT(refid)COUNT,MAX(TO_CHAR(TO_DATE(SCHEDULEDATE,'dd/MM/YYYY'),'yyyy/mm'))orderdata,MAX(ROUND(TO_NUMBER(pro-(TO_DATE(SCHEDULEDATE1,'dd/MM/yyyy HH12:MI:SSAM')))*1440))TMDIFF,('TAT > 10 hour')TAT FROM (SELECT  CASE WHEN trim(SCHEDULETIME)='0 AM' OR trim(SCHEDULETIME)='0 PM'THEN TO_CHAR(TO_DATE((b.SCHEDULEDATE),'dd/MM/yyyy'),'dd/MM/yyyy')||' '||12||':00:00 '||(SUBSTR(b.SCHEDULETIME,LENGTH(b.SCHEDULETIME)-1,2))WHEN SCHEDULEDATE IS NOT NULL THEN TO_CHAR(TO_DATE((b.SCHEDULEDATE),'dd/MM/yyyy'),'dd/MM/yyyy')||' '||(SUBSTR(b.SCHEDULETIME,1,2))||':00:00 '||(SUBSTR(b.SCHEDULETIME,LENGTH(b.SCHEDULETIME)-1,2)) ELSE NULL END SCHEDULEDATE1,b.SCHEDULEDATE SCHEDULEDATE,a.refid,a.custname,a.inscompname,TO_CHAR(a.subtime,'dd/MM/YYYY HH12:MI:SSAM') subtime,c.PROCESSTIME AS pro,TO_CHAR(c.processtime,'dd/MM/YYYY HH12:MI:SSAM') processtime,c.timediff,c.status,a.mailstatus,a.lastpostedby,c.TOTALBILLAMT,TO_CHAR(a.subtime,'MM/dd/yyyy HH12:MI:SSAM') dateorder,TO_CHAR(c.processtime,'MM/dd/yyyy HH12:MI:SSAM') dateorder1 FROM CUSTOMERINFODETAILS a,INSMEDICALTESTINFO b,DCRESPONSE c WHERE  a.refid=b.refid AND b.refid=c.refid  AND c.inscompcode='" + Session["entitycode"].ToString() + "' " + condition + dateQuery + " ) WHERE ROUND(TO_NUMBER(pro-(TO_DATE(SCHEDULEDATE1,'dd/MM/yyyy HH12:MI:SSAM')))*1440) >600  AND TO_CHAR(TO_DATE(SCHEDULEDATE,'dd/MM/YYYY'),'YYYY') NOT IN('0008') GROUP BY TO_CHAR(TO_DATE(SCHEDULEDATE,'dd/MM/YYYY'),'yyyy/mm') ORDER BY orderdata ASC";
                break;
            case "HS":
                if (ddlTPA.SelectedIndex > 0)
                {
                    condition += " and  c.inscompcode =:inscompname ";
                }
                if (HospitalDDL.SelectedIndex > 0)
                {
                    condition += " and  a.dccode =:dccode ";
                }
                sql = "SELECT MAX(TO_CHAR(TO_DATE(SCHEDULEDATE,'dd/MM/YYYY'),'MON'))MONTH,MAX(TO_CHAR(TO_DATE(SCHEDULEDATE,'dd/MM/YYYY'),'YYYY'))YEAR,COUNT(refid)COUNT,MAX(TO_CHAR(TO_DATE(SCHEDULEDATE,'dd/MM/YYYY'),'yyyy/mm'))orderdata,MAX(ROUND(TO_NUMBER(pro-(TO_DATE(SCHEDULEDATE1,'dd/MM/yyyy HH12:MI:SSAM')))*1440))TMDIFF,('TAT 0 to 2 hour')TAT FROM (SELECT  CASE WHEN trim(SCHEDULETIME)='0 AM' OR trim(SCHEDULETIME)='0 PM'THEN TO_CHAR(TO_DATE((b.SCHEDULEDATE),'dd/MM/yyyy'),'dd/MM/yyyy')||' '||12||':00:00 '||(SUBSTR(b.SCHEDULETIME,LENGTH(b.SCHEDULETIME)-1,2))WHEN SCHEDULEDATE IS NOT NULL THEN TO_CHAR(TO_DATE((b.SCHEDULEDATE),'dd/MM/yyyy'),'dd/MM/yyyy')||' '||(SUBSTR(b.SCHEDULETIME,1,2))||':00:00 '||(SUBSTR(b.SCHEDULETIME,LENGTH(b.SCHEDULETIME)-1,2)) ELSE NULL END SCHEDULEDATE1,b.SCHEDULEDATE SCHEDULEDATE,a.refid,a.custname,a.inscompname,TO_CHAR(a.subtime,'dd/MM/YYYY HH12:MI:SSAM') subtime,c.PROCESSTIME AS pro,TO_CHAR(c.processtime,'dd/MM/YYYY HH12:MI:SSAM') processtime,c.timediff,c.status,a.mailstatus,a.lastpostedby,c.TOTALBILLAMT,TO_CHAR(a.subtime,'MM/dd/yyyy HH12:MI:SSAM') dateorder,TO_CHAR(c.processtime,'MM/dd/yyyy HH12:MI:SSAM') dateorder1 FROM CUSTOMERINFODETAILS a,INSMEDICALTESTINFO b,DCRESPONSE c WHERE  a.refid=b.refid AND b.refid=c.refid  " + condition + dateQuery + ") WHERE ROUND(TO_NUMBER(pro-(TO_DATE(SCHEDULEDATE1,'dd/MM/yyyy HH12:MI:SSAM')))*1440) BETWEEN 0 AND 120   GROUP BY TO_CHAR(TO_DATE(SCHEDULEDATE,'dd/MM/YYYY'),'yyyy/mm')" +
                     "UNION SELECT MAX(TO_CHAR(TO_DATE(SCHEDULEDATE,'dd/MM/YYYY'),'MON'))MONTH,MAX(TO_CHAR(TO_DATE(SCHEDULEDATE,'dd/MM/YYYY'),'YYYY'))YEAR,COUNT(refid)COUNT,MAX(TO_CHAR(TO_DATE(SCHEDULEDATE,'dd/MM/YYYY'),'yyyy/mm'))orderdata,MAX(ROUND(TO_NUMBER(pro-(TO_DATE(SCHEDULEDATE1,'dd/MM/yyyy HH12:MI:SSAM')))*1440))TMDIFF,('TAT 2 to 4 hour')TAT FROM (SELECT  CASE WHEN trim(SCHEDULETIME)='0 AM' OR trim(SCHEDULETIME)='0 PM'THEN TO_CHAR(TO_DATE((b.SCHEDULEDATE),'dd/MM/yyyy'),'dd/MM/yyyy')||' '||12||':00:00 '||(SUBSTR(b.SCHEDULETIME,LENGTH(b.SCHEDULETIME)-1,2))WHEN SCHEDULEDATE IS NOT NULL THEN TO_CHAR(TO_DATE((b.SCHEDULEDATE),'dd/MM/yyyy'),'dd/MM/yyyy')||' '||(SUBSTR(b.SCHEDULETIME,1,2))||':00:00 '||(SUBSTR(b.SCHEDULETIME,LENGTH(b.SCHEDULETIME)-1,2)) ELSE NULL END SCHEDULEDATE1,b.SCHEDULEDATE SCHEDULEDATE,a.refid,a.custname,a.inscompname,TO_CHAR(a.subtime,'dd/MM/YYYY HH12:MI:SSAM') subtime,c.PROCESSTIME AS pro,TO_CHAR(c.processtime,'dd/MM/YYYY HH12:MI:SSAM') processtime,c.timediff,c.status,a.mailstatus,a.lastpostedby,c.TOTALBILLAMT,TO_CHAR(a.subtime,'MM/dd/yyyy HH12:MI:SSAM') dateorder,TO_CHAR(c.processtime,'MM/dd/yyyy HH12:MI:SSAM') dateorder1 FROM CUSTOMERINFODETAILS a,INSMEDICALTESTINFO b,DCRESPONSE c WHERE  a.refid=b.refid AND b.refid=c.refid  " + condition + dateQuery + " ) WHERE ROUND(TO_NUMBER(pro-(TO_DATE(SCHEDULEDATE1,'dd/MM/yyyy HH12:MI:SSAM')))*1440) BETWEEN 120 AND 240   GROUP BY TO_CHAR(TO_DATE(SCHEDULEDATE,'dd/MM/YYYY'),'yyyy/mm')" +
                     "UNION SELECT MAX(TO_CHAR(TO_DATE(SCHEDULEDATE,'dd/MM/YYYY'),'MON'))MONTH,MAX(TO_CHAR(TO_DATE(SCHEDULEDATE,'dd/MM/YYYY'),'YYYY'))YEAR,COUNT(refid)COUNT,MAX(TO_CHAR(TO_DATE(SCHEDULEDATE,'dd/MM/YYYY'),'yyyy/mm'))orderdata,MAX(ROUND(TO_NUMBER(pro-(TO_DATE(SCHEDULEDATE1,'dd/MM/yyyy HH12:MI:SSAM')))*1440))TMDIFF,('TAT 4 to 6 hour')TAT FROM (SELECT  CASE WHEN trim(SCHEDULETIME)='0 AM' OR trim(SCHEDULETIME)='0 PM'THEN TO_CHAR(TO_DATE((b.SCHEDULEDATE),'dd/MM/yyyy'),'dd/MM/yyyy')||' '||12||':00:00 '||(SUBSTR(b.SCHEDULETIME,LENGTH(b.SCHEDULETIME)-1,2))WHEN SCHEDULEDATE IS NOT NULL THEN TO_CHAR(TO_DATE((b.SCHEDULEDATE),'dd/MM/yyyy'),'dd/MM/yyyy')||' '||(SUBSTR(b.SCHEDULETIME,1,2))||':00:00 '||(SUBSTR(b.SCHEDULETIME,LENGTH(b.SCHEDULETIME)-1,2)) ELSE NULL END SCHEDULEDATE1,b.SCHEDULEDATE SCHEDULEDATE,a.refid,a.custname,a.inscompname,TO_CHAR(a.subtime,'dd/MM/YYYY HH12:MI:SSAM') subtime,c.PROCESSTIME AS pro,TO_CHAR(c.processtime,'dd/MM/YYYY HH12:MI:SSAM') processtime,c.timediff,c.status,a.mailstatus,a.lastpostedby,c.TOTALBILLAMT,TO_CHAR(a.subtime,'MM/dd/yyyy HH12:MI:SSAM') dateorder,TO_CHAR(c.processtime,'MM/dd/yyyy HH12:MI:SSAM') dateorder1 FROM CUSTOMERINFODETAILS a,INSMEDICALTESTINFO b,DCRESPONSE c WHERE  a.refid=b.refid AND b.refid=c.refid  " + condition + dateQuery + ") WHERE ROUND(TO_NUMBER(pro-(TO_DATE(SCHEDULEDATE1,'dd/MM/yyyy HH12:MI:SSAM')))*1440) BETWEEN 240 AND 360   GROUP BY TO_CHAR(TO_DATE(SCHEDULEDATE,'dd/MM/YYYY'),'yyyy/mm')" +
                     "UNION SELECT MAX(TO_CHAR(TO_DATE(SCHEDULEDATE,'dd/MM/YYYY'),'MON'))MONTH,MAX(TO_CHAR(TO_DATE(SCHEDULEDATE,'dd/MM/YYYY'),'YYYY'))YEAR,COUNT(refid)COUNT,MAX(TO_CHAR(TO_DATE(SCHEDULEDATE,'dd/MM/YYYY'),'yyyy/mm'))orderdata,MAX(ROUND(TO_NUMBER(pro-(TO_DATE(SCHEDULEDATE1,'dd/MM/yyyy HH12:MI:SSAM')))*1440))TMDIFF,('TAT 6 to 10 hour')TAT FROM (SELECT  CASE WHEN trim(SCHEDULETIME)='0 AM' OR trim(SCHEDULETIME)='0 PM'THEN TO_CHAR(TO_DATE((b.SCHEDULEDATE),'dd/MM/yyyy'),'dd/MM/yyyy')||' '||12||':00:00 '||(SUBSTR(b.SCHEDULETIME,LENGTH(b.SCHEDULETIME)-1,2))WHEN SCHEDULEDATE IS NOT NULL THEN TO_CHAR(TO_DATE((b.SCHEDULEDATE),'dd/MM/yyyy'),'dd/MM/yyyy')||' '||(SUBSTR(b.SCHEDULETIME,1,2))||':00:00 '||(SUBSTR(b.SCHEDULETIME,LENGTH(b.SCHEDULETIME)-1,2)) ELSE NULL END SCHEDULEDATE1,b.SCHEDULEDATE SCHEDULEDATE,a.refid,a.custname,a.inscompname,TO_CHAR(a.subtime,'dd/MM/YYYY HH12:MI:SSAM') subtime,c.PROCESSTIME AS pro,TO_CHAR(c.processtime,'dd/MM/YYYY HH12:MI:SSAM') processtime,c.timediff,c.status,a.mailstatus,a.lastpostedby,c.TOTALBILLAMT,TO_CHAR(a.subtime,'MM/dd/yyyy HH12:MI:SSAM') dateorder,TO_CHAR(c.processtime,'MM/dd/yyyy HH12:MI:SSAM') dateorder1 FROM CUSTOMERINFODETAILS a,INSMEDICALTESTINFO b,DCRESPONSE c WHERE  a.refid=b.refid AND b.refid=c.refid   " + condition + dateQuery + " ) WHERE ROUND(TO_NUMBER(pro-(TO_DATE(SCHEDULEDATE1,'dd/MM/yyyy HH12:MI:SSAM')))*1440) BETWEEN 360 AND 600    GROUP BY TO_CHAR(TO_DATE(SCHEDULEDATE,'dd/MM/YYYY'),'yyyy/mm')" +
                     "UNION SELECT MAX(TO_CHAR(TO_DATE(SCHEDULEDATE,'dd/MM/YYYY'),'MON'))MONTH,MAX(TO_CHAR(TO_DATE(SCHEDULEDATE,'dd/MM/YYYY'),'YYYY'))YEAR,COUNT(refid)COUNT,MAX(TO_CHAR(TO_DATE(SCHEDULEDATE,'dd/MM/YYYY'),'yyyy/mm'))orderdata,MAX(ROUND(TO_NUMBER(pro-(TO_DATE(SCHEDULEDATE1,'dd/MM/yyyy HH12:MI:SSAM')))*1440))TMDIFF,('TAT > 10 hour')TAT FROM (SELECT  CASE WHEN trim(SCHEDULETIME)='0 AM' OR trim(SCHEDULETIME)='0 PM'THEN TO_CHAR(TO_DATE((b.SCHEDULEDATE),'dd/MM/yyyy'),'dd/MM/yyyy')||' '||12||':00:00 '||(SUBSTR(b.SCHEDULETIME,LENGTH(b.SCHEDULETIME)-1,2))WHEN SCHEDULEDATE IS NOT NULL THEN TO_CHAR(TO_DATE((b.SCHEDULEDATE),'dd/MM/yyyy'),'dd/MM/yyyy')||' '||(SUBSTR(b.SCHEDULETIME,1,2))||':00:00 '||(SUBSTR(b.SCHEDULETIME,LENGTH(b.SCHEDULETIME)-1,2)) ELSE NULL END SCHEDULEDATE1,b.SCHEDULEDATE SCHEDULEDATE,a.refid,a.custname,a.inscompname,TO_CHAR(a.subtime,'dd/MM/YYYY HH12:MI:SSAM') subtime,c.PROCESSTIME AS pro,TO_CHAR(c.processtime,'dd/MM/YYYY HH12:MI:SSAM') processtime,c.timediff,c.status,a.mailstatus,a.lastpostedby,c.TOTALBILLAMT,TO_CHAR(a.subtime,'MM/dd/yyyy HH12:MI:SSAM') dateorder,TO_CHAR(c.processtime,'MM/dd/yyyy HH12:MI:SSAM') dateorder1 FROM CUSTOMERINFODETAILS a,INSMEDICALTESTINFO b,DCRESPONSE c WHERE  a.refid=b.refid AND b.refid=c.refid   " + condition + dateQuery + " ) WHERE ROUND(TO_NUMBER(pro-(TO_DATE(SCHEDULEDATE1,'dd/MM/yyyy HH12:MI:SSAM')))*1440) >600  AND TO_CHAR(TO_DATE(SCHEDULEDATE,'dd/MM/YYYY'),'YYYY') NOT IN('0008') GROUP BY TO_CHAR(TO_DATE(SCHEDULEDATE,'dd/MM/YYYY'),'yyyy/mm') ORDER BY orderdata ASC";
                break;
        }
        DataTable dt1 = new DataTable();
        OracleConnection conn = new OracleConnection(connStringModified);
        OracleCommand cmd = new OracleCommand(sql, conn);
        OracleDataAdapter da = new OracleDataAdapter(cmd);
        if (statusDDL.SelectedIndex > 0)
        {
            cmd.Parameters.Add("@status", statusDDL.SelectedItem.Text.Trim());
        }
        switch (entitytype)
        {
            case "D":
            case "H":
                if (ddlTPA.SelectedIndex > 0)
                {
                    cmd.Parameters.Add("@inscompcode", ddlTPA.SelectedValue.Trim());
                }
                break;
            case "I":
            case "T":
            case "C":
                if (HospitalDDL.SelectedIndex > 0)
                {
                    cmd.Parameters.Add("@DCCODE", HospitalDDL.SelectedValue.Trim());
                }
                break;
            case "HS":
                if (ddlTPA.SelectedIndex > 0)
                {
                    cmd.Parameters.Add("@inscompcode", ddlTPA.SelectedValue.Trim());
                }
                if (HospitalDDL.SelectedIndex > 0)
                {
                    cmd.Parameters.Add("@DCCODE", HospitalDDL.SelectedValue.Trim());
                }
                break;
        }
        if ((txtFromDate.Value.Length == 10) && (txtToDate.Value.Length == 10))
        {
            cmd.Parameters.Add("@fromparam", txtFromDate.Value.Trim());
            cmd.Parameters.Add("@tillparam", txtToDate.Value.Trim());
        }
        da.Fill(dt1);
        string temp = "";
        string month = "";
        string count = "";
        string tat = "";
        string monthname = "";
        char[] ch = new char[] { '|' };
        int cnt = dt1.Rows.Count;
        if (cnt > 0)
        {
            PanelTATP.Visible = true;
            TATLinegraph.Visible = true;
            foreach (DataRow dr in dt1.Rows)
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
            PanelTATP.Visible = false;
            TATLinegraph.Visible = false;
            ViewState["month"] = "";
            ViewState["count"] = "";
            ViewState["tat"] = "";
            ViewState["monthname"] = "";
        }
        da.Dispose();
        dt1.Dispose();
    }
    public string CreateGenderwiseChart()
    {
        DataTable fdt = new DataTable();
        DataTable LineDt = new DataTable();
        string entitytype = Session["entitytype"].ToString();
        string entitycode = Convert.ToString(Session["entitycode"]);
        string query = "";
        string query1 = "";
        string condition = "";
        string dateQuery = ValidateDates();
        try
        {
            if (statusDDL.SelectedIndex > 0)
            {
                condition += " AND status = :status ";
            }
            switch (entitytype)
            {
                case "D":
                case "H":
                    if (ddlTPA.SelectedIndex > 0)
                    {
                        condition += " AND c.INSCOMPCODE = :inscompcode ";
                    }
                    query = "SELECT CUSTSEX,MAX(TO_CHAR(subtime,'MM'))MONTH,MAX(TO_CHAR(subtime,'MON YY'))YEAR,COUNT(a.refid)COUNT,MAX(TO_CHAR(subtime,'yyyy/MM')) orderdata FROM CUSTOMERINFODETAILS a,INSMEDICALTESTINFO b,DCRESPONSE c WHERE a.refid IS NOT NULL  AND a.refid=b.refid AND b.refid=c.refid AND a.dccode='" + Session["entitycode"].ToString() + "' " + condition + dateQuery + "  GROUP BY CUSTSEX,TO_CHAR(subtime,'yyyy/MM')  ORDER BY orderdata,CUSTSEX";
                    query1 = "SELECT MAX(a.inscompname) ENTITYNAME,c.INSCOMPCODE ENTITYCODE,MAX(TO_CHAR(subtime,'MM'))MONTH,MAX(TO_CHAR(subtime,'MON YY'))YEAR,COUNT(a.refid)COUNT,MAX(TO_CHAR(subtime,'yyyy/MM')) orderdata FROM CUSTOMERINFODETAILS a,INSMEDICALTESTINFO b,DCRESPONSE c WHERE a.refid IS NOT NULL  AND a.refid=b.refid AND b.refid=c.refid AND a.dccode='" + Session["entitycode"].ToString() + "' " + condition + dateQuery + " GROUP BY TO_CHAR(subtime,'yyyy/MM'),c.inscompcode ORDER BY orderdata";
                    break;
                case "I":
                case "T":
                case "C":
                    if (HospitalDDL.SelectedIndex > 0)
                    {
                        condition += " AND DCCODE = :DCCODE ";
                    }
                    query = "SELECT CUSTSEX,MAX(TO_CHAR(subtime,'MM'))MONTH,MAX(TO_CHAR(subtime,'MON YY'))YEAR,COUNT(a.refid)COUNT,MAX(TO_CHAR(subtime,'yyyy/MM')) orderdata FROM CUSTOMERINFODETAILS a,INSMEDICALTESTINFO b,DCRESPONSE c WHERE a.refid IS NOT NULL  AND a.refid=b.refid AND b.refid=c.refid AND c.inscompcode='" + Session["entitycode"].ToString() + "' " + condition + dateQuery + "  GROUP BY CUSTSEX,TO_CHAR(subtime,'yyyy/MM')  ORDER BY orderdata,CUSTSEX";
                    query1 = "SELECT MAX(b.DCLABNAME) ENTITYNAME,a.dccode ENTITYCODE,MAX(TO_CHAR(subtime,'MM'))MONTH,MAX(TO_CHAR(subtime,'MON YY'))YEAR,COUNT(a.refid)COUNT,MAX(TO_CHAR(subtime,'yyyy/MM')) orderdata FROM CUSTOMERINFODETAILS a,INSMEDICALTESTINFO b,DCRESPONSE c WHERE a.refid IS NOT NULL  AND a.refid=b.refid AND b.refid=c.refid AND c.inscompcode='" + Session["entitycode"].ToString() + "' " + condition + dateQuery + " GROUP BY TO_CHAR(subtime,'yyyy/MM'),a.dccode ORDER BY orderdata";
                    break;
                case "HS":
                     if (ddlTPA.SelectedIndex > 0)
                    {
                        condition += " AND c.INSCOMPCODE = :inscompcode ";
                    }
                    if (HospitalDDL.SelectedIndex > 0)
                    {
                        condition += " AND DCCODE = :DCCODE ";
                    }
                    query = "SELECT CUSTSEX,MAX(TO_CHAR(subtime,'MM'))MONTH,MAX(TO_CHAR(subtime,'MON YY'))YEAR,COUNT(a.refid)COUNT,MAX(TO_CHAR(subtime,'yyyy/MM')) orderdata FROM CUSTOMERINFODETAILS a,INSMEDICALTESTINFO b,DCRESPONSE c WHERE a.refid IS NOT NULL  AND a.refid=b.refid AND b.refid=c.refid  " + condition + dateQuery + "  GROUP BY CUSTSEX,TO_CHAR(subtime,'yyyy/MM')  ORDER BY orderdata,CUSTSEX";
                    if (ddlTPA.SelectedIndex > 0)
                    {
                        query1 = "SELECT MAX(b.DCLABNAME) ENTITYNAME,a.dccode ENTITYCODE,MAX(TO_CHAR(subtime,'MM'))MONTH,MAX(TO_CHAR(subtime,'MON YY'))YEAR,COUNT(a.refid)COUNT,MAX(TO_CHAR(subtime,'yyyy/MM')) orderdata FROM CUSTOMERINFODETAILS a,INSMEDICALTESTINFO b,DCRESPONSE c WHERE a.refid IS NOT NULL  AND a.refid=b.refid AND b.refid=c.refid  " + condition + dateQuery + " GROUP BY TO_CHAR(subtime,'yyyy/MM'),a.dccode ORDER BY orderdata";    
                    }
                    else if (HospitalDDL.SelectedIndex > 0)
                    {
                        query1 = "SELECT MAX(a.inscompname) ENTITYNAME,c.INSCOMPCODE ENTITYCODE,MAX(TO_CHAR(subtime,'MM'))MONTH,MAX(TO_CHAR(subtime,'MON YY'))YEAR,COUNT(a.refid)COUNT,MAX(TO_CHAR(subtime,'yyyy/MM')) orderdata FROM CUSTOMERINFODETAILS a,INSMEDICALTESTINFO b,DCRESPONSE c WHERE a.refid IS NOT NULL  AND a.refid=b.refid AND b.refid=c.refid  " + condition + dateQuery + " GROUP BY TO_CHAR(subtime,'yyyy/MM'),c.inscompcode ORDER BY orderdata";
                    }
                    else
                    {
                        query1 = "SELECT MAX(b.DCLABNAME) ENTITYNAME,a.dccode ENTITYCODE,MAX(TO_CHAR(subtime,'MM'))MONTH,MAX(TO_CHAR(subtime,'MON YY'))YEAR,COUNT(a.refid)COUNT,MAX(TO_CHAR(subtime,'yyyy/MM')) orderdata FROM CUSTOMERINFODETAILS a,INSMEDICALTESTINFO b,DCRESPONSE c WHERE a.refid IS NOT NULL  AND a.refid=b.refid AND b.refid=c.refid  " + condition + dateQuery + " GROUP BY TO_CHAR(subtime,'yyyy/MM'),a.dccode ORDER BY orderdata";    
                    }
                    break;
            }
            OracleConnection conn = new OracleConnection(connStringModified);
            OracleCommand cmd = new OracleCommand(query, conn);
            OracleCommand cmd1 = new OracleCommand(query1, conn);
            if (statusDDL.SelectedIndex > 0)
            {
                cmd.Parameters.Add("@status", statusDDL.SelectedItem.Text.Trim());
                cmd1.Parameters.Add("@status", statusDDL.SelectedItem.Text.Trim());
            }
            switch (entitytype)
            {
                case "D":
                case "H":
                    if (ddlTPA.SelectedIndex > 0)
                    {
                        cmd.Parameters.Add("@inscompcode", ddlTPA.SelectedValue.Trim());
                        cmd1.Parameters.Add("@inscompcode", ddlTPA.SelectedValue.Trim());
                    }
                    break;
                case "I":
                case "T":
                case "C":
                    if (HospitalDDL.SelectedIndex > 0)
                    {
                        cmd.Parameters.Add("@DCCODE", HospitalDDL.SelectedValue.Trim());
                        cmd1.Parameters.Add("@DCCODE", HospitalDDL.SelectedValue.Trim());
                    }
                    break;
                case "HS":
                    if (ddlTPA.SelectedIndex > 0)
                    {
                        cmd.Parameters.Add("@inscompcode", ddlTPA.SelectedValue.Trim());
                        cmd1.Parameters.Add("@inscompcode", ddlTPA.SelectedValue.Trim());
                    }
                    if (HospitalDDL.SelectedIndex > 0)
                    {
                        cmd.Parameters.Add("@DCCODE", HospitalDDL.SelectedValue.Trim());
                        cmd1.Parameters.Add("@DCCODE", HospitalDDL.SelectedValue.Trim());
                    }
                    break;
            }
            if ((txtFromDate.Value.Length == 10) && (txtToDate.Value.Length == 10))
            {
                cmd.Parameters.Add("@fromparam", txtFromDate.Value.Trim());
                cmd.Parameters.Add("@tillparam", txtToDate.Value.Trim());

                cmd1.Parameters.Add("@fromparam", txtFromDate.Value.Trim());
                cmd1.Parameters.Add("@tillparam", txtToDate.Value.Trim());
            }

            OracleDataAdapter da = new OracleDataAdapter(cmd);
            da.Fill(fdt);
            da = new OracleDataAdapter(cmd1);
            da.Fill(LineDt);
            if (fdt.Rows.Count > 0)
            {
                string[,] entitynameArr = new string[500, 2];
                DataTable MonthDt = fdt.DefaultView.ToTable(true, "YEAR");
                int monthcount = MonthDt.Rows.Count;
                string[,] arrData = new string[monthcount, 500];
                string[,] LineData = new string[monthcount, 500];
                int cnt = 0;

                foreach (DataRow monthrow in MonthDt.Rows)
                {
                    arrData[cnt, 0] = monthrow["YEAR"].ToString();
                    cnt++;
                }
                int noOfEntities = 0;
                MonthDt = new DataTable();
                MonthDt = LineDt.DefaultView.ToTable(true, "ENTITYCODE", "ENTITYNAME");
                foreach (DataRow drow in MonthDt.Rows)
                {
                    entitynameArr[noOfEntities, 0] = drow["ENTITYCODE"].ToString();
                    entitynameArr[noOfEntities, 1] = drow["ENTITYNAME"].ToString().Replace("'", "").Replace("&", "");
                    noOfEntities++;
                }
                MonthDt.Dispose();

                string[] Gender = new string[] { "Male", "Female" };
                int monthcnt;
                for (monthcnt = 0; monthcnt < monthcount; monthcnt++)
                {
                    for (int i = 0; i < Gender.Length; i++)
                    {
                        foreach (DataRow dr1 in fdt.Rows)
                        {
                            if ((Gender[i].Equals(dr1["CUSTSEX"].ToString().Trim())) && arrData[monthcnt, 0].Equals(dr1["YEAR"].ToString().Trim()))
                            {
                                arrData[monthcnt, i + 1] = dr1["COUNT"].ToString();
                                break;
                            }
                        }
                    }
                }
                fdt.Dispose();
                for (monthcnt = 0; monthcnt < monthcount; monthcnt++)
                {
                    for (int n = 0; n < noOfEntities; n++)
                    {
                        foreach (DataRow linedtrow in LineDt.Rows)
                        {
                            if (linedtrow["YEAR"].ToString().Equals(arrData[monthcnt, 0]) && linedtrow["ENTITYCODE"].ToString().Equals(entitynameArr[n, 0]))
                            {
                                LineData[monthcnt, n] = linedtrow["COUNT"].ToString();
                                break;
                            }
                        }
                    }
                }
                LineDt.Dispose();

                string strXML, strCategories, strDataQty;
                strXML = "<graph caption=''   formatNumberScale='0' showValues='0' showLegend='0' decimalPrecision='0' anchorSides='10' anchorRadius='3' anchorBorderColor='FF8000' baseFontSize='8'>";
                strCategories = "<categories>";
                ArrayList myal = new ArrayList();
                ArrayList tpaArr = new ArrayList();
                string color = "";
                Color colorcode;
                Random rand = new Random();
                //Bar Graph Gender
                for (int j = 0; j <= Gender.Length; j++)
                {
                    colorcode = Color.FromArgb(rand.Next(0, 256), rand.Next(0, 256), rand.Next(0, 256));
                    color = colorcode.Name;
                    if (j == 0)
                    {
                        myal.Insert(j, "<dataset seriesName='' color='" + color + "'>");
                    }
                    else
                    {
                        myal.Insert(j, "<dataset seriesName='" + Gender[j - 1] + "' color='" + color + "'>");
                    }
                }
                //Line graph Entitynames
                for (int j = 0; j <= noOfEntities; j++)
                {
                    colorcode = Color.FromArgb(rand.Next(0, 256), rand.Next(0, 256), rand.Next(0, 256));
                    color = colorcode.Name;
                    tpaArr.Insert(j, "<dataset seriesName='" + entitynameArr[j, 1] + "'  parentYAxis='S' color='" + color + "'>");

                }
                for (int i = 0; i < monthcount; i++)
                {
                    strCategories += "<category name='" + arrData[i, 0] + "' />";
                    for (int j = 0; j <= Gender.Length; j++)
                    {
                        myal[j] += "<set value='" + arrData[i, j] + "' />";
                    }

                    for (int k = 0; k < noOfEntities; k++)
                    {
                        tpaArr[k] += "<set value='" + LineData[i, k] + "' />";
                    }
                }
                strCategories += "</categories>";
                {
                    for (int j = 0; j <= Gender.Length; j++)
                    {
                        myal[j] += "</dataset>";

                    }
                    for (int k = 0; k < noOfEntities; k++)
                    {
                        tpaArr[k] += "</dataset>";
                    }
                }
                strXML += strCategories;
                for (int j = 1; j < myal.Count; j++)
                {
                    strXML += myal[j].ToString();
                }
                for (int j = 0; j < noOfEntities; j++)
                {
                    strXML += tpaArr[j].ToString();
                }
                strXML += "</graph>";
                return FusionCharts.RenderChart("../FusionCharts/FCF_MSColumn3DLineDY.swf", "", strXML, "GenderWiseCaseVolume", "450", "300", true, true);
            }
            else
            {
                return null;
            }
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "Gender wise Request Volume Line & Bar Graph Cannot be load !!";
            return null;
        }
        finally
        {
            if (LineDt != null)
            {
                LineDt.Dispose();
            }
            if (fdt != null)
            {
                fdt.Dispose();
            }
        }

    }
    public string CreateAgeGroupWiseChart()
    {
        DataTable fdt = new DataTable();
        DataTable LineDt = new DataTable();
        string entitytype = Session["entitytype"].ToString();
        string entitycode = Convert.ToString(Session["entitycode"]);
        string query = "";
        string condition = "";
        string dateQuery = ValidateDates();
        try
        {
            if (statusDDL.SelectedIndex > 0)
            {
                condition += " AND status = :status ";
            }
            switch (entitytype)
            {
                case "D":
                case "H":
                    if (ddlTPA.SelectedIndex > 0)
                    {
                        condition += " AND c.INSCOMPCODE = :inscompcode ";
                    }
                    query = "SELECT CUSTSEX,TRIM(SUBSTR(CUSTAGE,0,2)) AGE,TO_CHAR(subtime,'MM')MONTH,TO_CHAR(subtime,'MON YY')YEAR,TO_CHAR(subtime,'yyyy/MM') orderdata FROM CUSTOMERINFODETAILS a,INSMEDICALTESTINFO b,DCRESPONSE c WHERE a.refid IS NOT NULL  AND a.refid=b.refid AND b.refid=c.refid AND a.dccode='" + Session["entitycode"].ToString() + "' " + condition + dateQuery + "   ORDER BY orderdata DESC";
                    break;
                case "I":
                case "T":
                case "C":
                    if (HospitalDDL.SelectedIndex > 0)
                    {
                        condition += " AND DCCODE = :DCCODE ";
                    }
                    query = "SELECT CUSTSEX,TRIM(SUBSTR(CUSTAGE,0,2)) AGE,TO_CHAR(subtime,'MM')MONTH,TO_CHAR(subtime,'MON YY')YEAR,TO_CHAR(subtime,'yyyy/MM') orderdata FROM CUSTOMERINFODETAILS a,INSMEDICALTESTINFO b,DCRESPONSE c WHERE a.refid IS NOT NULL  AND a.refid=b.refid AND b.refid=c.refid AND c.INSCOMPCODE='" + Session["entitycode"].ToString() + "' " + condition + dateQuery + "   ORDER BY orderdata DESC";
                    break;
                case "HS":
                    if (ddlTPA.SelectedIndex > 0)
                    {
                        condition += " AND c.INSCOMPCODE = :inscompcode ";
                    }
                    if (HospitalDDL.SelectedIndex > 0)
                    {
                        condition += " AND DCCODE = :DCCODE ";
                    }
                    query = "SELECT CUSTSEX,TRIM(SUBSTR(CUSTAGE,0,2)) AGE,TO_CHAR(subtime,'MM')MONTH,TO_CHAR(subtime,'MON YY')YEAR,TO_CHAR(subtime,'yyyy/MM') orderdata FROM CUSTOMERINFODETAILS a,INSMEDICALTESTINFO b,DCRESPONSE c WHERE a.refid IS NOT NULL  AND a.refid=b.refid AND b.refid=c.refid  " + condition + dateQuery + "   ORDER BY orderdata DESC";
                    break;
            }
            OracleConnection conn = new OracleConnection(connStringModified);
            OracleCommand cmd = new OracleCommand(query, conn);
            if (statusDDL.SelectedIndex > 0)
            {
                cmd.Parameters.Add("@status", statusDDL.SelectedItem.Text.Trim());
            }
            switch (entitytype)
            {
                case "D":
                case "H":
                    if (ddlTPA.SelectedIndex > 0)
                    {
                        cmd.Parameters.Add("@inscompcode", ddlTPA.SelectedValue.Trim());
                    }
                    break;
                case "I":
                case "T":
                case "C":
                    if (HospitalDDL.SelectedIndex > 0)
                    {
                        cmd.Parameters.Add("@DCCODE", HospitalDDL.SelectedValue.Trim());
                    }
                    break;
                case "HS":
                    if (ddlTPA.SelectedIndex > 0)
                    {
                        cmd.Parameters.Add("@inscompcode", ddlTPA.SelectedValue.Trim());
                    }
                    if (HospitalDDL.SelectedIndex > 0)
                    {
                        cmd.Parameters.Add("@DCCODE", HospitalDDL.SelectedValue.Trim());
                    }
                    break;
            }
            if ((txtFromDate.Value.Length == 10) && (txtToDate.Value.Length == 10))
            {
                cmd.Parameters.Add("@fromparam", txtFromDate.Value.Trim());
                cmd.Parameters.Add("@tillparam", txtToDate.Value.Trim());
            }
            OracleDataAdapter da = new OracleDataAdapter(cmd);
            da.Fill(fdt);
            if (fdt.Rows.Count > 0)
            {
                LineDt = fdt.DefaultView.ToTable(true, "YEAR");
                int monthcount = LineDt.Rows.Count;
                string[,] arrData = new string[monthcount, 500];
                string[,] LineData = new string[monthcount, 500];

                string[,] MaileData = new string[monthcount, 500];
                string[,] FemaleData = new string[monthcount, 500];

                int cnt = monthcount - 1;

                foreach (DataRow monthrow in LineDt.Rows)
                {
                    arrData[cnt, 0] = monthrow["YEAR"].ToString();
                    cnt--;
                }
                string[] AgeGroup = new string[AgeGroupCnt];
                int[,] AgeGroupVal = new int[AgeGroupCnt, 2];
                for (int i = 0; i < AgeGroupCnt; i++)
                {
                    if (i == 0)
                    {
                        AgeGroup[i] = (i * AgeGap) + "-" + ((i + 1) * AgeGap) + " Years";
                        AgeGroupVal[i, 0] = (i * AgeGap);
                        AgeGroupVal[i, 1] = ((i + 1) * AgeGap);
                    }
                    else
                    {
                        AgeGroup[i] = (i * AgeGap) + 1 + "-" + ((i + 1) * AgeGap) + " Years";
                        AgeGroupVal[i, 0] = (i * AgeGap) + 1;
                        AgeGroupVal[i, 1] = ((i + 1) * AgeGap);
                        if (i == AgeGroupCnt - 1)
                        {
                            AgeGroup[i] = (i * AgeGap) + " Plus";
                            AgeGroupVal[i, 0] = (i * AgeGap) + 1;
                            AgeGroupVal[i, 1] = 200;
                        }
                    }
                }
                int monthcnt;
                long result1;

                for (monthcnt = 0; monthcnt < monthcount; monthcnt++)
                {
                    for (int i = 0; i < AgeGroup.Length; i++)
                    {
                        foreach (DataRow dr1 in fdt.Rows)
                        {
                            if (Int64.TryParse(dr1["AGE"].ToString(), out result1))
                            {
                                if ((result1 >= AgeGroupVal[i, 0]) && (result1 <= AgeGroupVal[i, 1]) && arrData[monthcnt, 0].Equals(dr1["YEAR"].ToString().Trim()))
                                {
                                    arrData[monthcnt, i + 1] = Convert.ToString(Convert.ToInt32(arrData[monthcnt, i + 1]) + 1);
                                    LineData[monthcnt, 0] = Convert.ToString(Convert.ToInt32(LineData[monthcnt, 0]) + 1);
                                }
                            }

                        }
                    }
                }
                fdt.Dispose();
                LineDt.Dispose();
                string strXML, strCategories, strDataQty;
                strXML = "<graph caption='' registerWithJS='1' formatNumberScale='0' showValues='0' showLegend='0' decimalPrecision='0' anchorSides='10' anchorRadius='3' anchorBorderColor='FF8000' baseFontSize='8'>";
                strCategories = "<categories>";
                ArrayList myal = new ArrayList();
                ArrayList tpaArr = new ArrayList();
                string color = "";
                Color colorcode;
                Random rand = new Random();
                //Bar Graph Gender
                for (int j = 0; j <= AgeGroup.Length; j++)
                {
                    colorcode = Color.FromArgb(rand.Next(0, 256), rand.Next(0, 256), rand.Next(0, 256));
                    color = colorcode.Name;
                    if (j == 0)
                    {
                        myal.Insert(j, "<dataset seriesName='' color='" + color + "'>");
                    }
                    else
                    {
                        myal.Insert(j, "<dataset seriesName='" + AgeGroup[j - 1] + "' color='" + color + "'>");
                    }
                }
                //Line graph
                colorcode = Color.FromArgb(rand.Next(0, 256), rand.Next(0, 256), rand.Next(0, 256));
                color = colorcode.Name;
                tpaArr.Insert(0, "<dataset seriesName='Total'  parentYAxis='S' color='" + color + "'>");
                for (int i = 0; i < monthcount; i++)
                {
                    strCategories += "<category name='" + arrData[i, 0] + "' />";
                    for (int j = 0; j <= AgeGroup.Length; j++)
                    {
                        if (Int64.TryParse(arrData[i, j], out result1))
                        {
                            myal[j] += "<set value='" + result1  + "'/>";
                        }
                        else
                        {
                            myal[j] += "<set value='" + arrData[i, j] + "' />";
                        }
                    }
                    if (Int64.TryParse(LineData[i, 0], out result1))
                    {
                        tpaArr[0] += "<set value='" + result1  + "' />";
                    }
                    else
                    {
                        tpaArr[0] += "<set value='" + LineData[i, 0] + "' />";
                    }
                }
                strCategories += "</categories>";
                {
                    for (int j = 0; j <= AgeGroup.Length; j++)
                    {
                        myal[j] += "</dataset>";

                    }
                    tpaArr[0] += "</dataset>";
                }
                strXML += strCategories;
                for (int j = 1; j < myal.Count; j++)
                {
                    strXML += myal[j].ToString();
                }
                strXML += tpaArr[0].ToString();
                strXML += "</graph>";
                return FusionCharts.RenderChart("../FusionCharts/FCF_MSColumn3DLineDY.swf", "", strXML, "AgeGroupwiseCaseVolume ", "450", "300", true, true);
            }
            else
            {
                return null;
            }
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "Age Group wise Case Volume Line & Bar Graph cannot be load !!";
            return null;
        }
        finally
        {
            if (LineDt != null)
            {
                LineDt.Dispose();
            }
            if (fdt != null)
            {
                fdt.Dispose();
            }
        }
    }
    public string CreateTotBillAmountChart()
    {
        DataTable fdt = new DataTable();
        DataTable LineDt = new DataTable();
        string entitytype = Session["entitytype"].ToString();
        string entitycode = Convert.ToString(Session["entitycode"]);
        string query = "";
        string query1 = "";
        string condition = "";
        string dateQuery = ValidateDates();
        try
        {
            if (statusDDL.SelectedIndex > 0)
            {
                condition += " AND status = :status ";
            }
            switch (entitytype)
            {
                case "D":
                case "H":
                    if (ddlTPA.SelectedIndex > 0)
                    {
                        condition += " AND c.INSCOMPCODE = :inscompcode ";
                    }
                    query = "SELECT * FROM (SELECT 'BillAmount' AMOUNTSTATUS,MAX(TO_CHAR(subtime,'MM'))MONTH,MAX(TO_CHAR(subtime,'MON YY')) YEAR,SUM(TRANSLATE(UPPER(trim(TOTALBILLAMT)),'1234567890ABCDEFGHIJKLMNOPQRSTUVWXYZ ~!@#$%^&*()_+}{:?><`-=]['''';/.,','1234567890')) COUNT, MAX(TO_CHAR(subtime,'yyyy/mm')) orderdata FROM CUSTOMERINFODETAILS a,INSMEDICALTESTINFO b,DCRESPONSE c WHERE  a.refid=b.refid AND b.refid=c.refid AND c.labresponse IS NOT NULL AND a.dccode='" + Session["entitycode"].ToString() + "' " + condition + dateQuery + "  GROUP BY 'BillAmount',TO_CHAR(subtime,'yyyy/mm')  ORDER BY orderdata )WHERE COUNT IS NOT NULL AND COUNT>0";
                    query1 = "SELECT * FROM (SELECT MAX(a.INSCOMPNAME) ENTITYNAME,c.INSCOMPCODE ENTITYCODE,MAX(TO_CHAR(subtime,'MM'))MONTH,MAX(TO_CHAR(subtime,'MON YY')) YEAR,SUM(TRANSLATE(UPPER(trim(TOTALBILLAMT)),'1234567890ABCDEFGHIJKLMNOPQRSTUVWXYZ ~!@#$%^&*()_+}{:?><`-=]['''';/.,','1234567890')) COUNT, MAX(TO_CHAR(subtime,'yyyy/mm')) orderdata FROM CUSTOMERINFODETAILS a,INSMEDICALTESTINFO b,DCRESPONSE c WHERE  a.refid=b.refid AND b.refid=c.refid AND c.labresponse IS NOT NULL AND a.dccode='" + Session["entitycode"].ToString() + "' " + condition + dateQuery + "  GROUP BY TO_CHAR(subtime,'yyyy/mm'),c.INSCOMPCODE ORDER BY orderdata )WHERE COUNT IS NOT NULL AND COUNT>0";
                    break;
                case "I":
                case "T":
                case "C":
                    if (HospitalDDL.SelectedIndex > 0)
                    {
                        condition += " AND DCCODE = :DCCODE ";
                    }
                    query = "SELECT * FROM (SELECT 'BillAmount' AMOUNTSTATUS,MAX(TO_CHAR(subtime,'MM'))MONTH,MAX(TO_CHAR(subtime,'MON YY')) YEAR,SUM(TRANSLATE(UPPER(trim(TOTALBILLAMT)),'1234567890ABCDEFGHIJKLMNOPQRSTUVWXYZ ~!@#$%^&*()_+}{:?><`-=]['''';/.,','1234567890')) COUNT, MAX(TO_CHAR(subtime,'yyyy/mm')) orderdata FROM CUSTOMERINFODETAILS a,INSMEDICALTESTINFO b,DCRESPONSE c WHERE  a.refid=b.refid AND b.refid=c.refid AND c.labresponse IS NOT NULL AND c.INSCOMPCODE='" + Session["entitycode"].ToString() + "' " + condition + dateQuery + "  GROUP BY 'BillAmount',TO_CHAR(subtime,'yyyy/mm')  ORDER BY orderdata )WHERE COUNT IS NOT NULL AND COUNT>0";
                    query1 = "SELECT * FROM (SELECT MAX(b.DCLABNAME) ENTITYNAME,a.DCCODE ENTITYCODE,MAX(TO_CHAR(subtime,'MM'))MONTH,MAX(TO_CHAR(subtime,'MON YY')) YEAR,SUM(TRANSLATE(UPPER(trim(TOTALBILLAMT)),'1234567890ABCDEFGHIJKLMNOPQRSTUVWXYZ ~!@#$%^&*()_+}{:?><`-=]['''';/.,','1234567890')) COUNT, MAX(TO_CHAR(subtime,'yyyy/mm')) orderdata FROM CUSTOMERINFODETAILS a,INSMEDICALTESTINFO b,DCRESPONSE c WHERE  a.refid=b.refid AND b.refid=c.refid AND c.labresponse IS NOT NULL AND c.INSCOMPCODE='" + Session["entitycode"].ToString() + "' " + condition + dateQuery + "  GROUP BY TO_CHAR(subtime,'yyyy/mm'),a.DCCODE ORDER BY orderdata )WHERE COUNT IS NOT NULL AND COUNT>0";
                    break;
                case "HS":
                    if (ddlTPA.SelectedIndex > 0)
                    {
                        condition += " AND c.INSCOMPCODE = :inscompcode ";
                    }
                    if (HospitalDDL.SelectedIndex > 0)
                    {
                        condition += " AND DCCODE = :DCCODE ";
                    }
                    query = "SELECT * FROM (SELECT 'BillAmount' AMOUNTSTATUS,MAX(TO_CHAR(subtime,'MM'))MONTH,MAX(TO_CHAR(subtime,'MON YY')) YEAR,SUM(TRANSLATE(UPPER(trim(TOTALBILLAMT)),'1234567890ABCDEFGHIJKLMNOPQRSTUVWXYZ ~!@#$%^&*()_+}{:?><`-=]['''';/.,','1234567890')) COUNT, MAX(TO_CHAR(subtime,'yyyy/mm')) orderdata FROM CUSTOMERINFODETAILS a,INSMEDICALTESTINFO b,DCRESPONSE c WHERE  a.refid=b.refid AND b.refid=c.refid AND c.labresponse IS NOT NULL " + condition + dateQuery + "  GROUP BY 'BillAmount',TO_CHAR(subtime,'yyyy/mm')  ORDER BY orderdata )WHERE COUNT IS NOT NULL AND COUNT>0";
                    if (ddlTPA.SelectedIndex > 0)
                    {
                        query1 = "SELECT * FROM (SELECT MAX(b.DCLABNAME) ENTITYNAME,a.DCCODE ENTITYCODE,MAX(TO_CHAR(subtime,'MM'))MONTH,MAX(TO_CHAR(subtime,'MON YY')) YEAR,SUM(TRANSLATE(UPPER(trim(TOTALBILLAMT)),'1234567890ABCDEFGHIJKLMNOPQRSTUVWXYZ ~!@#$%^&*()_+}{:?><`-=]['''';/.,','1234567890')) COUNT, MAX(TO_CHAR(subtime,'yyyy/mm')) orderdata FROM CUSTOMERINFODETAILS a,INSMEDICALTESTINFO b,DCRESPONSE c WHERE  a.refid=b.refid AND b.refid=c.refid AND c.labresponse IS NOT NULL " + condition + dateQuery + "  GROUP BY TO_CHAR(subtime,'yyyy/mm'),a.DCCODE ORDER BY orderdata )WHERE COUNT IS NOT NULL AND COUNT>0";
                    }
                    else if (HospitalDDL.SelectedIndex > 0)
                    {
                        query1 = "SELECT * FROM (SELECT MAX(a.INSCOMPNAME) ENTITYNAME,c.INSCOMPCODE ENTITYCODE,MAX(TO_CHAR(subtime,'MM'))MONTH,MAX(TO_CHAR(subtime,'MON YY')) YEAR,SUM(TRANSLATE(UPPER(trim(TOTALBILLAMT)),'1234567890ABCDEFGHIJKLMNOPQRSTUVWXYZ ~!@#$%^&*()_+}{:?><`-=]['''';/.,','1234567890')) COUNT, MAX(TO_CHAR(subtime,'yyyy/mm')) orderdata FROM CUSTOMERINFODETAILS a,INSMEDICALTESTINFO b,DCRESPONSE c WHERE  a.refid=b.refid AND b.refid=c.refid AND c.labresponse IS NOT NULL  " + condition + dateQuery + "  GROUP BY TO_CHAR(subtime,'yyyy/mm'),c.INSCOMPCODE ORDER BY orderdata )WHERE COUNT IS NOT NULL AND COUNT>0";
                    }
                    else
                    {
                        query1 = "SELECT * FROM (SELECT MAX(b.DCLABNAME) ENTITYNAME,a.DCCODE ENTITYCODE,MAX(TO_CHAR(subtime,'MM'))MONTH,MAX(TO_CHAR(subtime,'MON YY')) YEAR,SUM(TRANSLATE(UPPER(trim(TOTALBILLAMT)),'1234567890ABCDEFGHIJKLMNOPQRSTUVWXYZ ~!@#$%^&*()_+}{:?><`-=]['''';/.,','1234567890')) COUNT, MAX(TO_CHAR(subtime,'yyyy/mm')) orderdata FROM CUSTOMERINFODETAILS a,INSMEDICALTESTINFO b,DCRESPONSE c WHERE  a.refid=b.refid AND b.refid=c.refid AND c.labresponse IS NOT NULL  " + condition + dateQuery + "  GROUP BY TO_CHAR(subtime,'yyyy/mm'),a.DCCODE ORDER BY orderdata )WHERE COUNT IS NOT NULL AND COUNT>0";
                    }
                    break;
            }
            OracleConnection conn = new OracleConnection(connStringModified);
            OracleCommand cmd = new OracleCommand(query, conn);
            OracleCommand cmd1 = new OracleCommand(query1, conn);
            if (statusDDL.SelectedIndex > 0)
            {
                cmd.Parameters.Add("@status", statusDDL.SelectedItem.Text.Trim());
                cmd1.Parameters.Add("@status", statusDDL.SelectedItem.Text.Trim());
            }
            switch (entitytype)
            {
                case "D":
                case "H":
                    if (ddlTPA.SelectedIndex > 0)
                    {
                        cmd.Parameters.Add("@inscompcode", ddlTPA.SelectedValue.Trim());
                        cmd1.Parameters.Add("@inscompcode", ddlTPA.SelectedValue.Trim());
                    }
                    break;
                case "I":
                case "T":
                case "C":
                    if (HospitalDDL.SelectedIndex > 0)
                    {
                        cmd.Parameters.Add("@DCCODE", HospitalDDL.SelectedValue.Trim());
                        cmd1.Parameters.Add("@DCCODE", HospitalDDL.SelectedValue.Trim());
                    }
                    break;
                case "HS":
                    if (ddlTPA.SelectedIndex > 0)
                    {
                        cmd.Parameters.Add("@inscompcode", ddlTPA.SelectedValue.Trim());
                        cmd1.Parameters.Add("@inscompcode", ddlTPA.SelectedValue.Trim());
                    }
                    if (HospitalDDL.SelectedIndex > 0)
                    {
                        cmd.Parameters.Add("@DCCODE", HospitalDDL.SelectedValue.Trim());
                        cmd1.Parameters.Add("@DCCODE", HospitalDDL.SelectedValue.Trim());
                    }
                    break;
            }
            if ((txtFromDate.Value.Length == 10) && (txtToDate.Value.Length == 10))
            {
                cmd.Parameters.Add("@fromparam", txtFromDate.Value.Trim());
                cmd.Parameters.Add("@tillparam", txtToDate.Value.Trim());

                cmd1.Parameters.Add("@fromparam", txtFromDate.Value.Trim());
                cmd1.Parameters.Add("@tillparam", txtToDate.Value.Trim());
            }
            OracleDataAdapter da = new OracleDataAdapter(cmd);
            da.Fill(fdt);
            if (fdt.Rows.Count > 0)
            {
                da = new OracleDataAdapter(cmd1);
                da.Fill(LineDt);
                DataTable MonthDt = fdt.DefaultView.ToTable(true, "YEAR");
                int monthcount = MonthDt.Rows.Count;
                string[,] arrData = new string[monthcount, 500];
                string[,] LineData = new string[monthcount, 500];
                int cnt = 0;
                foreach (DataRow monthrow in MonthDt.Rows)
                {
                    arrData[cnt, 0] = monthrow["YEAR"].ToString();
                    cnt++;
                }
                string[,] entitynameArr = new string[500, 2];
                int noOfEntities = 0;
                MonthDt = new DataTable();
                MonthDt = LineDt.DefaultView.ToTable(true, "ENTITYCODE", "ENTITYNAME");
                foreach (DataRow drow in MonthDt.Rows)
                {
                    entitynameArr[noOfEntities, 0] = drow["ENTITYCODE"].ToString();
                    entitynameArr[noOfEntities, 1] = drow["ENTITYNAME"].ToString().Replace("'", "").Replace("&", "");
                    noOfEntities++;
                }
                MonthDt.Dispose();
                string[] BillStatus = new string[] { "BillAmount", "ApprovedAmount" };
                string[,] arrData1 = new string[12, 500];
                int concnt, monthcnt, linecnt;
                for (monthcnt = 0; monthcnt < monthcount; monthcnt++)
                {
                    concnt = 1;
                    for (int i = 0; i < BillStatus.Length; i++)
                    {
                        foreach (DataRow dr1 in fdt.Rows)
                        {
                            if ((BillStatus[i].Equals(dr1["AMOUNTSTATUS"].ToString().Trim())) && arrData[monthcnt, 0].Equals(dr1["YEAR"].ToString().Trim()))
                            {
                                arrData[monthcnt, i + 1] = dr1["COUNT"].ToString();
                                break;
                            }
                        }

                    }
                }
                for (monthcnt = 0; monthcnt < monthcount; monthcnt++)
                {
                    for (int n = 0; n < noOfEntities; n++)
                    {
                        foreach (DataRow linedtrow in LineDt.Rows)
                        {
                            if (linedtrow["YEAR"].ToString().Equals(arrData[monthcnt, 0]) && linedtrow["ENTITYCODE"].ToString().Equals(entitynameArr[n, 0]))
                            {
                                LineData[monthcnt, n] = linedtrow["COUNT"].ToString();
                                break;
                            }
                        }

                    }

                }
                string strXML, strCategories, strDataQty;
                strXML = "<graph caption=''   formatNumberScale='0' showValues='0' showLegend='0' decimalPrecision='0' anchorSides='10' anchorRadius='3' anchorBorderColor='FF8000' baseFontSize='8'>";
                strCategories = "<categories>";
                ArrayList myal = new ArrayList();
                ArrayList tpaArr = new ArrayList();
                string color = "";
                Color colorcode;
                Random rand = new Random();
                //Bar Graph Gender
                for (int j = 0; j <= BillStatus.Length; j++)
                {
                    colorcode = Color.FromArgb(rand.Next(0, 256), rand.Next(0, 256), rand.Next(0, 256));
                    color = colorcode.Name;
                    if (j == 0)
                    {
                        myal.Insert(j, "<dataset seriesName='' color='" + color + "'>");
                    }
                    else
                    {
                        myal.Insert(j, "<dataset seriesName='" + BillStatus[j - 1] + "' color='" + color + "'>");
                    }
                }
                //Line graph Entitynames
                for (int j = 0; j < noOfEntities; j++)
                {
                    colorcode = Color.FromArgb(rand.Next(0, 256), rand.Next(0, 256), rand.Next(0, 256));
                    color = colorcode.Name;
                    tpaArr.Insert(j, "<dataset seriesName='" + entitynameArr[j, 1] + " - Approved Amount'  parentYAxis='S' color='" + color + "'>");
                }

                for (int i = 0; i < monthcount; i++)
                {
                    strCategories += "<category name='" + arrData[i, 0] + "' />";
                    for (int j = 0; j <= BillStatus.Length; j++)
                    {
                        myal[j] += "<set value='" + arrData[i, j] + "' />";
                    }
                    for (int k = 0; k < noOfEntities; k++)
                    {
                        tpaArr[k] += "<set value='" + LineData[i, k] + "' />";
                    }
                }
                strCategories += "</categories>";
                {
                    for (int j = 0; j <= BillStatus.Length; j++)
                    {
                        myal[j] += "</dataset>";

                    }
                    for (int k = 0; k < noOfEntities; k++)
                    {
                        tpaArr[k] += "</dataset>";
                    }
                }
                strXML += strCategories;
                for (int j = 1; j < myal.Count; j++)
                {
                    strXML += myal[j].ToString();
                }
                for (int j = 0; j < noOfEntities; j++)
                {
                    strXML += tpaArr[j].ToString();
                }
                strXML += "</graph>";

                return FusionCharts.RenderChart("../FusionCharts/FCF_MSColumn3DLineDY.swf", "", strXML, "BillTandAWiseCaseVolume", "500", "300", true, true);
            }
            else
            {
                return null;
            }
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "Billing Line & Bar Graph cannot be load !!";
            return null;
        }
    }
    protected string ValidateDates()
    {
        string dateQuery = "";
        string calender1 = txtFromDate.Value.Trim();
        string calender2 = txtToDate.Value.Trim();
        if ((calender1.Length == 10) && (calender2.Length == 10) && (calender1.Contains("/")) && (calender2.Contains("/")))
        {
            dateQuery = @" and a.subtime between to_date(:fromparam,'dd/mm/yyyy') and to_date(:tillparam,'dd/mm/yyyy')+1 ";
        }
        else
        {
                dateQuery = "  and a.subtime >=sysdate-60 ";
        }
        return dateQuery;
    }
    #endregion
}
