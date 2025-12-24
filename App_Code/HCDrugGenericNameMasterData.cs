using System;
using System.Data;
using System.Web;
using System.ComponentModel;

/// <summary>
/// Summary description for HCDrugGenericNameMasterData
/// </summary>
public class HCDrugGenericNameMasterData
{
	private DataTable Dt;
    public HCDrugGenericNameMasterData()
	{
        string Cachekey = "HCDrugGenericNameMaster_" + HttpContext.Current.Session.SessionID;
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
