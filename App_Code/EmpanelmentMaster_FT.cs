using System;
using System.Data;
using System.ComponentModel;
using System.Configuration;
using System.Web;

[DataObject(true)]
public class EmpanelmentMaster_FT
{
    private DataTable CD1;
	public EmpanelmentMaster_FT()
	{
        string cachekey = "EmpanelmentMaster_FT_" + HttpContext.Current.Session["entitycode"];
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
