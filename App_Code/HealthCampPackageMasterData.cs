using System;
using System.Data;
using System.Web;
using System.ComponentModel;


/// <summary>
/// Summary description for HealthCampPackageMasterData
/// </summary>
[DataObject(true)]
public class HealthCampPackageMasterData
{
    private DataTable CD1;
	public HealthCampPackageMasterData()
	{
        string Cachekey = "HealthCampPackageMaster_" + HttpContext.Current.Session.SessionID;
        this.CD1 = (DataTable)HttpRuntime.Cache[Cachekey];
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
