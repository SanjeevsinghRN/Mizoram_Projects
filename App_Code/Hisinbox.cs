using System;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.IO;
using System.Web;

[DataObject(true)]
public class Hisinbox
{
    private DataTable CD1;
    public Hisinbox()
    {
        string cachekey = HttpContext.Current.Session.SessionID + "_hisinboxSearch";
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

