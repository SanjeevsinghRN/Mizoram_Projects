using System;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.IO;
using System.Web;

/// <summary>
/// Summary description for AgentMISInbox
/// </summary>
public class AgentMISInbox
{
    private DataTable Dt;
	public AgentMISInbox()
	{
        string Cachekey = "AgentCardSaleMIS_" + HttpContext.Current.Session.SessionID;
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
