using System;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.IO;
using System.Web;
using System.Data.OleDb;
[DataObject(true)]
public class PPNEmergencyMISDataOP
{
    private DataTable CD1;
    public PPNEmergencyMISDataOP()
	{
        string cachekey = "EmergencyMISOP_" + HttpContext.Current.Session.SessionID;
        this.CD1 = (DataTable)HttpRuntime.Cache[cachekey];
	}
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
