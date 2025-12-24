using System;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.IO;
using System.Web;
[DataObject(true)]

/// <summary>
/// Summary description for AgentPayOutData
/// </summary>
public class AgentPayOutData
{
    private DataTable CD1;
	public AgentPayOutData()
	{
        string cachekey = "PayerPayoutData_" + HttpContext.Current.Session.SessionID;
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
