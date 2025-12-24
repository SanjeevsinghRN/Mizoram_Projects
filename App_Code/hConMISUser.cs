using System;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.IO;
using System.Web;
using Oracle.ManagedDataAccess.Client;
[DataObject(true)]
public class hConMISUser
{
    private DataTable CD1;
    public hConMISUser()
    {
        string cachekey = HttpContext.Current.Session.SessionID + "_hConMISUser";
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

