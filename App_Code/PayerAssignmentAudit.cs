using System;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.IO;
using System.Web;
using System.Data.OleDb;

/// <summary>
/// Summary description for PayerAssignmentAudit
/// </summary>
public class PayerAssignmentAudit
{
    private DataTable CD1;
	public PayerAssignmentAudit()
	{
        string cachekey1 = "PayerAssignmentCardAudit_" + HttpContext.Current.Session.SessionID;
        this.CD1 = (DataTable)HttpRuntime.Cache[cachekey1];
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
