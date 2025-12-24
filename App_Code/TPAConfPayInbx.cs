using System;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.IO;
using System.Web;
using Oracle.ManagedDataAccess.Client;

[DataObject(true)]

public class TPAConfPayInbx
{
    private DataTable CD1;
    public TPAConfPayInbx()
	{        
        string entitycode = HttpContext.Current.Session["entitycode"].ToString();
        string cachekey = entitycode + "_TPAConfPayIbx";
        if (HttpRuntime.Cache[cachekey] == null)
        {
            CreateInboxCache();
        }
        this.CD1 = (DataTable)HttpRuntime.Cache[cachekey];        
	}
    [DataObjectMethod(DataObjectMethodType.Select)]
    public DataView Select()
    {
        string entitycode = HttpContext.Current.Session["entitycode"].ToString();
        string cachekey = entitycode + "_TPAConfPayIbx";
        if (HttpRuntime.Cache[cachekey] == null)
        {
            CreateInboxCache();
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

    protected void CreateInboxCache()
    {
        string connectionString = ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString;
        string entitycode =HttpContext.Current.Session["entitycode"].ToString();
        string selectQuery = "select PAYMENTFILENAME excelFileName,PAYMENTTEXTFILE associatedTextFile, AMOUNT totalSum,paidBy, loaddatetime ,STATUS paymentStatus from profile where STATUS='Paid'  and tpacode='" + entitycode + "' order by loaddatetime desc";
        OracleConnection oCon = new OracleConnection(connectionString);
        OracleDataAdapter oAdpt = new OracleDataAdapter(selectQuery, oCon);
        System.Data.DataTable oDt = new System.Data.DataTable();
        oAdpt.Fill(oDt);        
        string cachekey = entitycode + "_TPAConfPayIbx";
        HttpRuntime.Cache.Insert(cachekey, oDt, null, DateTime.Now.AddMinutes(5), TimeSpan.Zero);
        oAdpt.Dispose();
    }
    
}
