using System;
using System.Data;
using System.Web;
using System.ComponentModel;

/// <summary>
/// Summary description for MasterTypeData
/// </summary>
    [DataObject(true)]
public class MasterTypeData
{
    private DataTable dt;   
	public MasterTypeData()
	{
        string cachekey = "MasterTypeData_" + Convert.ToString(HttpContext.Current.Session["entitycode"]);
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
