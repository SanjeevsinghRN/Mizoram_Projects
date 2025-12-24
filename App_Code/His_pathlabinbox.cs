using System;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.IO;
using System.Web;
using Oracle.ManagedDataAccess.Client;
[DataObject(true)]
public class His_pathlabinbox
{
    private DataTable CD1;
    public His_pathlabinbox()
    {
        string type = HttpContext.Current.Session["cachetype"].ToString().Trim();
        string cachekey = "";

        switch (type)
        {
            case "all":

                cachekey = HttpContext.Current.Session["entitycode"] + "_HISPathAll";
                this.CD1 = (DataTable)HttpRuntime.Cache[cachekey];
                break;
            case "search":

                string sessionid = HttpContext.Current.Session.SessionID;
                cachekey = sessionid + "_HISPathSearch";
                DataView dv = (DataView)HttpRuntime.Cache[cachekey];
                this.CD1 = dv.ToTable();
                break;
            case "Processed":

                cachekey = HttpContext.Current.Session["entitycode"] + "_HISPathP";
                DataView dv1 = (DataView)HttpRuntime.Cache[cachekey];
                this.CD1 = dv1.ToTable();
                break;
            case "Unprocessed":
                cachekey = HttpContext.Current.Session["entitycode"] + "_HISPathUP";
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

