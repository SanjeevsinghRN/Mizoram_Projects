using System;
using System.Data;
using System.Web;
using System.ComponentModel;

public class HCChiefComplaintDt
{
    private DataTable Dt;
	public HCChiefComplaintDt()
	{
        string Cachekey = HttpContext.Current.Session["entitycode"] + "_HCChiefComplaint";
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
