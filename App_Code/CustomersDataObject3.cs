using System;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.IO;
using System.Web;
using Oracle.ManagedDataAccess.Client;
[DataObject(true)]
public class CustomersDataObject3
{
    private DataTable CD1;
    public CustomersDataObject3()
    {
        string type = HttpContext.Current.Session["cachetype"].ToString().Trim();
        string cachekey = "";

        switch (type)
        {
            case "all":

                cachekey = HttpContext.Current.Session["entitycode"] + "_hisinboxAll";
                this.CD1 = (DataTable)HttpRuntime.Cache[cachekey];
                break;
            case "search":

                 string sessionid = HttpContext.Current.Session.SessionID;
                cachekey = sessionid + "_hisinboxSearch";
                DataView dv = (DataView)HttpRuntime.Cache[cachekey];
                this.CD1 = dv.ToTable();
                break;
            case "ip":

                //string sessionid = HttpContext.Current.Session.SessionID;
                //string cachkey = entitycode + "_hisinboxIP";
                cachekey = HttpContext.Current.Session["entitycode"] + "_hisinboxIP";
                DataView dv1 = (DataView)HttpRuntime.Cache[cachekey];
                this.CD1 = dv1.ToTable();
                break;
            case "op":

              //  string sessionid = HttpContext.Current.Session.SessionID;
                //string cachkey = entitycode + "_hisinboxIP";
                cachekey = HttpContext.Current.Session["entitycode"] + "_hisinboxOP";
                DataView dv2 = (DataView)HttpRuntime.Cache[cachekey];
                this.CD1 = dv2.ToTable();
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

