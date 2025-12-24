using System;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.IO;
using System.Web;
/// <summary>
/// Summary description for AutoMisEmailAff
/// </summary>
/// 
[DataObject(true)]
public class AutoMisEmailAff
{
    private DataTable CD1;
	public AutoMisEmailAff()
	{
        string cachekey = "AutoMisEmailAffilictionCache";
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
