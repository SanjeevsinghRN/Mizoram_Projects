using System;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.IO;
using System.Web;
using Oracle.ManagedDataAccess.Client;
[DataObject(true)]
public class CustomersDataObject2
{
    private DataTable CD1;
    public CustomersDataObject2()
    {
        string type = "";
        if (HttpContext.Current.Session["type"] != null)
        {
            type = HttpContext.Current.Session["type"].ToString();
        }
        switch (type)
        {
            case "all":
                string CachePPNR = HttpContext.Current.Session["entitycode"].ToString() + "_PPNR";
                this.CD1 = (DataTable)HttpRuntime.Cache[CachePPNR];
                break;

            case "search":
            string CachePPN_Search = "PPNSearch_" + HttpContext.Current.Session["userid"].ToString();
            this.CD1 = (DataTable)HttpRuntime.Cache[CachePPN_Search];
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
