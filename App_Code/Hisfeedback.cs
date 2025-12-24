using System;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.IO;
using System.Web;
using Oracle.ManagedDataAccess.Client;
[DataObject(true)]
public class Hisfeedback
{
    private DataTable CD1;
    public Hisfeedback()
    {
        string type = HttpContext.Current.Session["cachetype"].ToString().Trim();
        string cachekey = "";

        switch (type)
        {
            case "all":
                cachekey = HttpContext.Current.Session["entitycode"] + "_HISCustFeedback";
                this.CD1 = (DataTable)HttpRuntime.Cache[cachekey];
                break;
            case "search":

                string sessionid = HttpContext.Current.Session.SessionID;
                cachekey = sessionid + "_HISCustFeedbackSearch";
                DataView dv = (DataView)HttpRuntime.Cache[cachekey];
                this.CD1 = dv.ToTable();
                break;
            case "ip":
                
                cachekey = HttpContext.Current.Session["entitycode"] + "_HISCustFeedbackIP";
                DataView dvn1 = (DataView)HttpRuntime.Cache[cachekey];
                this.CD1 = dvn1.ToTable();
                break;
            case "op":
                cachekey = HttpContext.Current.Session["entitycode"] + "_HISCustFeedbackOP";
                DataView dvn2 = (DataView)HttpRuntime.Cache[cachekey];
                this.CD1 = dvn2.ToTable();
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

