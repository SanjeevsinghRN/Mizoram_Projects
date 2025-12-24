using System;
using System.Data;
using System.Configuration;
using System.ComponentModel;
using System.IO;
using System.Web;

/// <summary>
/// Summary description for Payer_DeductionPaymentfail
/// </summary>
public class Payer_DeductionPaymentfail
{
    private DataTable CD1;
	public Payer_DeductionPaymentfail()
	{
        string cachekey = "Payer_DeductionPaymentfail_" + HttpContext.Current.Session.SessionID;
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
