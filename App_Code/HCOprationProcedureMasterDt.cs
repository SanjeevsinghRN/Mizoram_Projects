using System;
using System.Data;
using System.Web;
using System.ComponentModel;

public class HCOprationProcedureMasterDt
{
    private DataTable Dt;
	public HCOprationProcedureMasterDt()
	{
		string Cachekey = HttpContext.Current.Session["entitycode"] + "_HCOpProcedure";
        this.Dt = (DataTable)HttpRuntime.Cache[Cachekey];
	}
    [DataObjectMethod(DataObjectMethodType.Select)]
    public DataView Select()
    {
        if (this.Dt != null)
        {
            this.Dt.DefaultView.Sort = "";
            return this.Dt.DefaultView;
        }
        else
        {
            return null;
        }
    }
}
