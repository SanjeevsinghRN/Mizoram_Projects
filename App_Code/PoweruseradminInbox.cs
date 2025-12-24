using System;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.IO;
using System.Web;
using Oracle.ManagedDataAccess.Client;
[DataObject(true)]
public class PoweruseradminInbox
{
    private DataTable CD1;
	public PoweruseradminInbox()
	{

        string Cachkey = HttpContext.Current.Session.SessionID + "_HSPOWERadmininbox";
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
