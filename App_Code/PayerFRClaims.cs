using System;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.IO;
using System.Web;

[DataObject(true)]
public class PayerFRClaims
{
    private DataTable CD1;
    public PayerFRClaims()
    {
        string entitycode = Convert.ToString(HttpContext.Current.Session.SessionID);
        string cachekey = "PayerFRClaims_" + entitycode;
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
