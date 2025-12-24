using System;
using System.Data;
using System.Web;
using System.ComponentModel;
/// <summary>
/// Summary description for PurposeNameData
/// </summary>
public class PurposeNameData
{
	private DataTable CD1;
    public PurposeNameData()
	{
		//
		// TODO: Add constructor logic here
		//        
        string CacheKey = "PurposeName_" + HttpContext.Current.Session.SessionID;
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
