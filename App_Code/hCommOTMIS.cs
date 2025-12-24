using System;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.IO;
using System.Web;
//using Oracle.ManagedDataAccess.Client;
[DataObject(true)]
public class hCommOTMIS
{
    private DataTable CD1;
	public hCommOTMIS()
	{
        string type = "";
        type = HttpContext.Current.Session["cachetype"].ToString().Trim();
        string cachekey = "";
        if (type.Equals("GenerateMIS"))
        {
            string CachkeyOTGenMIS = "hCommOTGenerateMIS_" + HttpContext.Current.Session.SessionID;
            this.CD1 = (DataTable)HttpRuntime.Cache[CachkeyOTGenMIS];
        }
        if (type.Equals("Speciality"))
        {
            string CachkeySpeciality = "hCommOTSpeciality_" + HttpContext.Current.Session.SessionID;
            this.CD1 = (DataTable)HttpRuntime.Cache[CachkeySpeciality];
        }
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
