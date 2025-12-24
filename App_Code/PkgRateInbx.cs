using System;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.IO;
using System.Web;
using Oracle.ManagedDataAccess.Client;

[DataObject(true)]

public class PkgRateInbx
{
    private DataTable CD1;
    public PkgRateInbx()
	{        
        string entitycode = HttpContext.Current.Session["entitycode"].ToString();
        string cachekey = entitycode + "_PRateIbx";
        this.CD1 = (DataTable)HttpRuntime.Cache[cachekey];        
	}
    [DataObjectMethod(DataObjectMethodType.Select)]
    public DataView Select()
    {
        string entitycode = HttpContext.Current.Session["entitycode"].ToString();
        string cachekey = entitycode + "_PRateIbx";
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
    
}
