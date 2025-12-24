using System;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.IO;
using System.Web;
using Oracle.ManagedDataAccess.Client;
[DataObject(true)]
public class Hisotschedule
{
    private DataTable CD1;
    public Hisotschedule()
    {
        string sessionid = HttpContext.Current.Session.SessionID;
        string cachekey = sessionid + "_HISOTSearch";
        DataView dv = (DataView)HttpRuntime.Cache[cachekey];
        this.CD1 = dv.ToTable();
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

