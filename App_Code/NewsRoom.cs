using System;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.IO;
using System.Web;
using Oracle.ManagedDataAccess.Client;
[DataObject(true)]
public class NewsRoom
{
    private DataTable CD1;
    public NewsRoom()
    {
        string entity = Convert.ToString(HttpContext.Current.Session["entitycode"]) + "_" + Convert.ToString(HttpContext.Current.Session["entitytype"]);       
        string cachekey = "hCommNews_" + entity;
        this.CD1 = (DataTable)HttpRuntime.Cache[cachekey];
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

