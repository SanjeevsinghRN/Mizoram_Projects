using System;
using System.Data;
using System.Web;
using System.ComponentModel;

/// <summary>
/// Summary description for ClaimServiceTypeData
/// </summary>
 [DataObject(true)]
public class ClaimServiceTypeData
{
    private DataTable dt;   
	public ClaimServiceTypeData()
	{
        string cachekey = "CalimServiceTypeData_" + HttpContext.Current.Session.SessionID;
        this.dt = (DataTable)HttpRuntime.Cache[cachekey];
	}
    [DataObjectMethod(DataObjectMethodType.Select)]
    public DataView Select()
    {
        if (this.dt != null)
        {
            this.dt.DefaultView.Sort = "";
            return this.dt.DefaultView;
        }
        else
        {
            return null;
        }
    }
}
