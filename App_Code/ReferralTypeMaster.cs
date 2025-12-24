using System;
using System.Data;
using System.Web;
using System.ComponentModel;

/// <summary>
/// Summary description for ReferralTypeMaster
/// </summary>
public class ReferralTypeMaster
{
		private DataTable CD1;
    public ReferralTypeMaster()
	{
		//
		// TODO: Add constructor logic here
		//        
        string CacheKey = "HCReferralTypeMaster_" + HttpContext.Current.Session.SessionID;
        this.CD1 = (DataTable)HttpRuntime.Cache[CacheKey];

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
