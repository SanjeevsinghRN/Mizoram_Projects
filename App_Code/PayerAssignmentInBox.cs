using System;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.IO;
using System.Web;
using System.Data.OleDb;
[DataObject(true)]
/// <summary>
/// Summary description for PayerAssignmentInBox
/// </summary>
public class PayerAssignmentInBox
{
    private DataTable CD1;
	public PayerAssignmentInBox()
	{
        string cachekey = "PayerAssignmentCard_" + HttpContext.Current.Session.SessionID;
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
