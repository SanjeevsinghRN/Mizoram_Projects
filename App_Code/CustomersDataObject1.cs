using System;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.IO;
using System.Web;
using Oracle.ManagedDataAccess.Client;
[DataObject(true)]
public class CustomersDataObject1
{
    private DataTable CD1;
    public CustomersDataObject1()
    {
        
        string cachekey = HttpContext.Current.Session["userid"] + "_MIS";
        this.CD1 = (DataTable)HttpRuntime.Cache[cachekey];
        
    }
    [DataObjectMethod(DataObjectMethodType.Select)]
    public DataView Select()
    {
        //string cachekey = HttpContext.Current.Session["userid"] + "_MIS";
        //this.CD1 = (DataTable)HttpRuntime.Cache[cachekey];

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

