using System;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.IO;
using System.Web;
using Oracle.ManagedDataAccess.Client;
[DataObject(true)]
public class HRApplicantInrview
{
    private DataTable CD1;
    public HRApplicantInrview()
    {
        string userid = HttpContext.Current.Session["userid"].ToString().Trim();
        string cachekey = "HRApplicantIntrw" + userid;
        //string cachekey = "HRApplicantIbx" + HttpContext.Current.Session.SessionID;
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
