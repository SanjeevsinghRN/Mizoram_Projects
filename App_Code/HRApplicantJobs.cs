using System;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.IO;
using System.Web;
using Oracle.ManagedDataAccess.Client;
[DataObject(true)]
public class HRApplicantJobs
{
    private DataTable CD1;
	public HRApplicantJobs()
	{
        string cachekey = "Jobsearch_" + HttpContext.Current.Session.SessionID;

        if (HttpRuntime.Cache[cachekey] == null)
        {
             cachekey = "Jobs_HS";
        }
        this.CD1 = (DataTable)HttpRuntime.Cache[cachekey];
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
