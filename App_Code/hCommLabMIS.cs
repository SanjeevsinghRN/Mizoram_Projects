using System;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.IO;
using System.Web;
using Oracle.ManagedDataAccess.Client;
[DataObject(true)]
public class hCommLabMIS
{
    private DataTable CD1;
    public hCommLabMIS()
    {       
        string cachekey = HttpContext.Current.Session.SessionID + "_LabMIS";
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

