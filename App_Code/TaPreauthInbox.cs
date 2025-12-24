using System;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.IO;
using System.Web;
using Oracle.ManagedDataAccess.Client;
[DataObject(true)]

/// <summary>
/// Summary description for TaPreauthInbox
/// </summary>
public class TaPreauthInbox
{
    private DataTable CD2;
	public TaPreauthInbox()
	{
        string Cachekey2 = "TAPREAUTHInbox_" + HttpContext.Current.Session.SessionID;
        this.CD2 = (DataTable)HttpRuntime.Cache[Cachekey2];
	}
    [DataObjectMethod(DataObjectMethodType.Select)]
    

    public DataView Select()
    {
        if (this.CD2 != null)
        {
            this.CD2.DefaultView.Sort = "";
            return this.CD2.DefaultView;
        }
        else
        {
            return null;
        }
    }
}