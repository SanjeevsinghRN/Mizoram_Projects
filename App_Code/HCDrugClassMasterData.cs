using System;
using System.Data;
using System.Web;
using System.ComponentModel;

/// <summary>
/// Summary description for HCDrugClassMasterData
/// </summary>
public class HCDrugClassMasterData
{
	private DataTable Dt;
    public HCDrugClassMasterData()
	{
        string Cachekey = "HCDrugClassMaster_" + HttpContext.Current.Session.SessionID;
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
