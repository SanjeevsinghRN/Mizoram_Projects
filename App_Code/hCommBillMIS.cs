using System;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.IO;
using System.Web;
using Oracle.ManagedDataAccess.Client;
[DataObject(true)]
public class hCommBillMIS
{
    public hCommBillMIS()
    {
            
    }
    [DataObjectMethod(DataObjectMethodType.Select)]
    public DataView Select()
    {
        string cachekey = HttpContext.Current.Session.SessionID + "_BillMIS";
        DataTable dt = (DataTable)HttpRuntime.Cache[cachekey];
        if (dt != null)
        {
            dt.DefaultView.Sort = "";
            return dt.DefaultView;
        }
        else
        {
            return null;
        }
    }
}

