using System;
using System.ComponentModel;
using System.Data;
using System.Web;

[DataObject(true)]
public class hCommBillMISExt
{
    public hCommBillMISExt()
    {
            
    }

    [DataObjectMethod(DataObjectMethodType.Select)]
    public DataView Select()
    {
        string cachekey = HttpContext.Current.Session.SessionID + "_hCommBillMISExt";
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

