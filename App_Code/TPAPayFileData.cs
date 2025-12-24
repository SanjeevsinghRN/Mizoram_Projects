using System;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.IO;
using System.Web;
using Oracle.ManagedDataAccess.Client;

[DataObject(true)]

public class TPAPayFileData
{
    private DataTable CD1;
    public TPAPayFileData()
	{
        string sessionid = HttpContext.Current.Session.SessionID;
        string cachekey = sessionid + "_PayFileData";
        string Excelfilename = Convert.ToString(HttpContext.Current.Session["payfilename"]);
        if (HttpRuntime.Cache[cachekey] == null)
        {
            Createcache(Excelfilename);
        }
        this.CD1 = (DataTable)HttpRuntime.Cache[cachekey];        
	}
    [DataObjectMethod(DataObjectMethodType.Select)]
    public DataView Select()
    {
        string Excelfilename = Convert.ToString(HttpContext.Current.Session["payfilename"]);
        string sessionid = HttpContext.Current.Session.SessionID;
        string cachekey = sessionid + "_PayFileData";   
        if (HttpRuntime.Cache[cachekey] == null)
        {
            Createcache(Excelfilename);
        }
        this.CD1 = (DataTable)HttpRuntime.Cache[cachekey];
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

    protected void Createcache(string Excelfilename)
    {
        string connectionString = ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString;
        
        string selectQuery = "select * from patientinformation where PAYMENTINFORMATIONFILE='" + Excelfilename + "'";
        OracleConnection oCon = new OracleConnection(connectionString);
        OracleDataAdapter oAdpt = new OracleDataAdapter(selectQuery, oCon);
        System.Data.DataTable oDt = new System.Data.DataTable();
        oAdpt.Fill(oDt);
        string sessionid = HttpContext.Current.Session.SessionID;
        string cachekey = sessionid + "_PayFileData";   
        HttpRuntime.Cache.Insert(cachekey, oDt, null, DateTime.Now.AddMinutes(5), TimeSpan.Zero);
        oAdpt.Dispose();
    }
    
}
