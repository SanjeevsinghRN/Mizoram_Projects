using System;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.IO;
using System.Web;

[DataObject(true)]
public class HospitalVisit
{
    private DataTable CD1;
    public HospitalVisit()
    {
        string entitycode = HttpContext.Current.Session["entitycode"].ToString();
        string Cachekey = entitycode + "_HospitalVisitInbox";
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
