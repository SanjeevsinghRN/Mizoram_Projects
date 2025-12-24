using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.ComponentModel;

/// <summary>
/// Summary description for SPPackageMISDt
/// </summary>
public class SPPackageMISDt
{
    private DataTable Dt;
	public SPPackageMISDt()
	{
        string Cachekey = "SPPACKAGEMIS_" + HttpContext.Current.Session.SessionID;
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
