using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.ComponentModel;

/// <summary>
/// Summary description for MISDownloadDt
/// </summary>
public class MISDownloadDt
{
    private DataTable Dt;
	public MISDownloadDt()
	{
		 string cachekey = "MISDownloadTrail_" + HttpContext.Current.Session.SessionID;
         this.Dt = (DataTable)HttpRuntime.Cache[cachekey];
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
