using System;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.IO;
using System.Web;
[DataObject(true)]

/// <summary>
/// Summary description for MSG_MIS
/// </summary>
public class MSG_MIS
{
    private DataTable CD1;
	public MSG_MIS()
	{
        string Cachkey = "MSG_MIS" + HttpContext.Current.Session.SessionID;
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
