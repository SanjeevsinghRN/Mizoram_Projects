using System;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.IO;
using System.Web;
using Oracle.ManagedDataAccess.Client;

[DataObject(true)]

public class AppointmentData
{
    private DataTable CD1;
    string connStringModified = ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString;
    public AppointmentData()
	{
        string cachkey = "hconappt_" + HttpContext.Current.Session.SessionID;
        if (HttpRuntime.Cache[cachkey] == null)
        {
            FillAppiontmentDetails();
        }
        this.CD1 = (DataTable)HttpRuntime.Cache[cachkey];        
	}
    [DataObjectMethod(DataObjectMethodType.Select)]
    public DataView Select()
    {
        string cachkey = "hconappt_" + HttpContext.Current.Session.SessionID;
        
        if (HttpRuntime.Cache[cachkey] == null)
        {
            FillAppiontmentDetails();
        }
        this.CD1 = (DataTable)HttpRuntime.Cache[cachkey];
        if (this.CD1 != null)
        {
            this.CD1.DefaultView.Sort = "";
            return this.CD1.DefaultView;
        }
        else
        {
            return null;
        }
    }

    private void FillAppiontmentDetails()
    {
        string entitycode = HttpContext.Current.Session["entitycode"].ToString();
        OracleConnection con = new OracleConnection(connStringModified);
       
        string orderquery = "TO_DATE(TO_CHAR(a.appdate,'dd/MM/yyyy')||' '||CASE(SUBSTR(a.SLOT,1,INSTR(a.SLOT,'-',1,1)-2)) WHEN '0' THEN '1' WHEN NULL THEN '1' ELSE SUBSTR(a.SLOT,1,INSTR(a.SLOT,'-',1,1)-2) END,'dd/MM/yyyy HH12:MI:AM') as dateorder";
        string appdate_time = "A.APPDATE||'  '||SUBSTR(A.SLOT,1,INSTR(A.SLOT,'-',1,1)-2)";
        
        string entitytype = HttpContext.Current.Session["entitytype"].ToString();
        string datequery = HttpContext.Current.Session["datequery"].ToString();

        string consultation_query = "";
        string healthchkup_query = "";
        string diagnostic_query = "";

        switch (entitytype.Trim())
        {
            case "H":
                consultation_query = "SELECT DISTINCT A.APPID," + appdate_time + " AS appdate,a.consultantid,b.FIRSTNAME||' '||b.SECONDNAME AS Consultant,A.CUSTOMERNAME,A.CUST_MOBILE MOBILE,C.HOSPNAME,A.APP_TYPE,A.SCHEDULEDBY,A.STATUS,A.PATIENT_HOSP_REGID,A.APPDATE dateorder1," + orderquery + " FROM APPOINTMENT_DETAILS A,MASTERCONSULTANT B,MASTERHOSPITAL C WHERE A.PROVIDERCODE=C.HOSPCODE AND b.CONSULTANTID=a.CONSULTANTID AND a.PROVIDERCODE='" + entitycode + "' AND LOWER(A.APP_TYPE)='consultation' " + datequery;
                healthchkup_query = "SELECT DISTINCT A.APPID," + appdate_time + " AS appdate,'' consultantid,'' AS Consultant,A.CUSTOMERNAME,A.CUST_MOBILE MOBILE,b.HOSPNAME,A.APP_TYPE,A.SCHEDULEDBY,A.STATUS,A.PATIENT_HOSP_REGID,A.APPDATE dateorder1," + orderquery + " FROM APPOINTMENT_DETAILS A,MASTERHOSPITAL b WHERE A.PROVIDERCODE=b.HOSPCODE AND a.PROVIDERCODE='" + entitycode + "' AND LOWER(A.APP_TYPE)='health check-up' " + datequery;
                diagnostic_query = "SELECT DISTINCT A.APPID," + appdate_time + " AS appdate,'' consultantid,'' AS Consultant,A.CUSTOMERNAME,A.CUST_MOBILE MOBILE,b.HOSPNAME,A.APP_TYPE,A.SCHEDULEDBY,A.STATUS,A.PATIENT_HOSP_REGID,A.APPDATE dateorder1," + orderquery + " FROM APPOINTMENT_DETAILS A,MASTERHOSPITAL b WHERE A.PROVIDERCODE=b.HOSPCODE AND a.PROVIDERCODE='" + entitycode + "' AND LOWER(A.APP_TYPE)='diagnostic' " + datequery + " order by dateorder desc";

                break;
            case "D":
                consultation_query = "SELECT DISTINCT A.APPID," + appdate_time + " AS appdate,a.consultantid,b.FIRSTNAME||' '||b.SECONDNAME AS Consultant,A.CUSTOMERNAME,A.CUST_MOBILE MOBILE,C.DCLABNAME HOSPNAME,A.APP_TYPE,A.SCHEDULEDBY,A.STATUS,A.PATIENT_HOSP_REGID,A.APPDATE dateorder1," + orderquery + " FROM APPOINTMENT_DETAILS A,MASTERCONSULTANT B,MASTERDCLAB C WHERE A.PROVIDERCODE=C.DCLABCODE AND b.CONSULTANTID=a.CONSULTANTID AND a.PROVIDERCODE='" + entitycode + "' AND LOWER(A.APP_TYPE)='consultation' " + datequery;
                healthchkup_query = "SELECT DISTINCT A.APPID," + appdate_time + " AS appdate,'' consultantid,'' AS Consultant,A.CUSTOMERNAME,A.CUST_MOBILE MOBILE,b.DCLABNAME HOSPNAME,A.APP_TYPE,A.SCHEDULEDBY,A.STATUS,A.PATIENT_HOSP_REGID,A.APPDATE dateorder1," + orderquery + " FROM APPOINTMENT_DETAILS A,MASTERDCLAB b WHERE A.PROVIDERCODE=b.DCLABCODE AND a.PROVIDERCODE='" + entitycode + "' AND LOWER(A.APP_TYPE)='health check-up' " + datequery;
                diagnostic_query = "SELECT DISTINCT A.APPID," + appdate_time + " AS appdate,'' consultantid,'' AS Consultant,A.CUSTOMERNAME,A.CUST_MOBILE MOBILE,b.DCLABNAME HOSPNAME,A.APP_TYPE,A.SCHEDULEDBY,A.STATUS,A.PATIENT_HOSP_REGID,A.APPDATE dateorder1," + orderquery + " FROM APPOINTMENT_DETAILS A,MASTERDCLAB b WHERE A.PROVIDERCODE=b.DCLABCODE AND a.PROVIDERCODE='" + entitycode + "' AND LOWER(A.APP_TYPE)='diagnostic' " + datequery + " order by dateorder desc";

                break;

        }
        string query_main = consultation_query + " UNION " + healthchkup_query + " UNION " + diagnostic_query;
        query_main = "SELECT a.*,(CASE WHEN b.NOTES IS NULL THEN NULL ELSE SUBSTR(b.NOTES,0,5)||'...' END) NOTES FROM ( " + query_main + " ) a  LEFT OUTER JOIN HCON_APPT_NOTES b ON(a.APPID=b.APPID)";
                
        OracleDataAdapter adpt = new OracleDataAdapter(query_main, con);
        DataTable globalDataTable = new DataTable();
        adpt.Fill(globalDataTable);        
        string cachkey = "hconappt_" + HttpContext.Current.Session.SessionID;        
        HttpRuntime.Cache.Insert(cachkey, globalDataTable, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
        
    }
}
