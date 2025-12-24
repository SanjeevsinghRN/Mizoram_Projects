using System;
using System.Data;
using System.Web;
using System.ComponentModel;

public class HCDefaultTpaMISDt
{
    private DataTable Dt;
	public HCDefaultTpaMISDt()
	{
        string Cachekey = "HCDefaultTPAMIS_" +  HttpContext.Current.Session.SessionID;
        this.Dt = (DataTable)HttpRuntime.Cache[Cachekey];
	}

    [DataObjectMethod(DataObjectMethodType.Select)]
    public DataView Select()
    {
        if (this.Dt != null)
        {
            this.Dt.DefaultView.Sort = "";
            return this.Dt.DefaultView;
        }
        else
        {
            return null;
        }
    }
}
