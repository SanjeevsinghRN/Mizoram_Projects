using System;
using System.ComponentModel;
using System.Data;
using System.Web;
/// <summary>
/// Summary description for LabelMaster
/// </summary>
public class LabelMaster
{
	private DataTable CD1;
    public LabelMaster()
    {
        string CacheKey = HttpContext.Current.Session["entitycode"] + "_LabelMaster";
        this.CD1 = (DataTable)HttpRuntime.Cache[CacheKey];
    }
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
