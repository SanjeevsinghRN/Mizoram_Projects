using System;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.IO;
using System.Web;
[DataObject(true)]
public class FM_HighEndPackageClaimsMIS
{
    private DataTable CD1;
	public FM_HighEndPackageClaimsMIS()
    {
        string Cachkey = "FM_HighEndPackageClaimsMIS" + HttpContext.Current.Session.SessionID;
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
