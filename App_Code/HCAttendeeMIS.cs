using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.ComponentModel;

public class HCAttendeeMIS
{
	public HCAttendeeMIS()
	{
		 string Cachekey = "HCAttendeeMIS_" + HttpContext.Current.Session.SessionID;
        this.Dt = (DataTable)HttpRuntime.Cache[Cachekey];
	}

     private DataTable Dt;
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
