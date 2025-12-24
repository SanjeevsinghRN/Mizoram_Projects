using System;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.IO;
using System.Web;

/// <summary>
/// Summary description for AgentMISInbox2
/// </summary>
public class AgentMISInbox2
{
    private DataTable Dt;
	public AgentMISInbox2()
	{
        string Cachekey = "AgentCardSaleSumMIS_" + HttpContext.Current.Session.SessionID;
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
