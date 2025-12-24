using System;
using System.ComponentModel;
using System.Data;
using System.Web;

/// <summary>
/// Summary description for HealthCampHospitalUnsumbitBillInbox
/// </summary>
public class HealthCampHospitalUnsumbitBillInbox
{
    private DataTable CD1;
	public HealthCampHospitalUnsumbitBillInbox()
	{
        string Cachkey = HttpContext.Current.Session.SessionID + "_HealthCampHospitalUnsumbitBillInbox";
        this.CD1 = (DataTable)HttpRuntime.Cache[Cachkey];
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
