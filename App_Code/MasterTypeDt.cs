using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.ComponentModel;

/// <summary>
/// Summary description for MasterTypeDt
/// </summary>
    [DataObject(true)]
public class MasterTypeDt
{
    private DataTable dt;
	public MasterTypeDt()
	{
        string cachekey = "MasterType_";
        this.dt = (DataTable)HttpRuntime.Cache[cachekey];
	}
        [DataObjectMethod(DataObjectMethodType.Select)]
        public DataView Select()
    {
        if (this.dt != null)
        {
            this.dt.DefaultView.Sort = "";
            return this.dt.DefaultView;
        }
        else
        {
            return null;
        }

    }
}
