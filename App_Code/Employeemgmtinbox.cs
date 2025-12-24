using System;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.IO;
using System.Web;
using Oracle.ManagedDataAccess.Client;
[DataObject(true)]
public class Employeemgmtinbox
{
    private DataTable CD1;
    public Employeemgmtinbox()
    {
        string type = HttpContext.Current.Session["cachetype"].ToString().Trim();
        string cachekey = "";

        switch (type)
        {
            case "all":
           
                cachekey = HttpContext.Current.Session["entitycode"] + "_HISEmpIbx";
                this.CD1 = (DataTable)HttpRuntime.Cache[cachekey];
                break;
            case "search":
                 string sessionid = HttpContext.Current.Session.SessionID;
                 cachekey = sessionid + "_HISEmpSearch";
                // this.CD1 = (DataTable)HttpRuntime.Cache[cachekey];
                DataView dv = (DataView)HttpRuntime.Cache[cachekey];
                this.CD1 = dv.ToTable();
                break;
           
        }
        
    }
    [DataObjectMethod(DataObjectMethodType.Select)]
    public DataView Select()
    {
        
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

