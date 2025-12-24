using System;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.IO;
using System.Web;
using Oracle.ManagedDataAccess.Client;
[DataObject(true)]
public class HSClaimInbox
{
    private DataTable CD1;
	public HSClaimInbox()
	{
        string btntype = "";
        string cachekey="";
        if (HttpContext.Current.Session["ButtonType"] != null)
        {
            btntype = HttpContext.Current.Session["ButtonType"].ToString().ToLower();
        }
        switch (btntype)
        {
            case "all":
                cachekey = HttpContext.Current.Session["entitycode"].ToString() + "_PPNALL_C";
                this.CD1 = (DataTable)HttpRuntime.Cache[cachekey];
                break;
            case "processed":
                cachekey = HttpContext.Current.Session["entitycode"].ToString() + "_PPNP_C";
                this.CD1 = (DataTable)HttpRuntime.Cache[cachekey];
                break;
            case "unprocessed":
                cachekey = HttpContext.Current.Session["entitycode"].ToString() + "_PPNUP_C";
                this.CD1 = (DataTable)HttpRuntime.Cache[cachekey];
                break;
            case "submitted":
                cachekey = HttpContext.Current.Session["entitycode"].ToString() + "_PPNS_C";
                this.CD1 = (DataTable)HttpRuntime.Cache[cachekey];
                break;
            case "search":
                cachekey = "PPNSearch_" + HttpContext.Current.Session.SessionID;
                this.CD1 = (DataTable)HttpRuntime.Cache[cachekey];
                break;
            default:
                cachekey = HttpContext.Current.Session["entitycode"].ToString() + "_PPNALL_C";
                this.CD1 = (DataTable)HttpRuntime.Cache[cachekey];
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
