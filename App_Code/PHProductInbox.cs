using System;
using System.IO;
using System.Web;
using System.ComponentModel;
using System.Configuration;
using System.Data;

[DataObject(true)]
public class PHProductInbox
{
    private DataTable CD1;
    public PHProductInbox()
	{
        string cachekey = "PHProduct_" + HttpContext.Current.Session.SessionID;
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
