using System;
using System.Data;
using System.Web;
using System.ComponentModel;


[DataObject(true)]
public class UserAttandanceMISIbx
{
    private DataTable CD1;
	public UserAttandanceMISIbx()
	{
        string cachekey = "UserAttandanceMISIbx_" + HttpContext.Current.Session.SessionID;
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
