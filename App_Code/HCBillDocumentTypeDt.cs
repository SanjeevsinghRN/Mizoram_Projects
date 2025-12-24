using System;
using System.Data;
using System.Web;
using System.ComponentModel;

/// <summary>
/// Summary description for HCBillDocumentTypeDt
/// </summary>
public class HCBillDocumentTypeDt
{
    private DataTable Dt;
	public HCBillDocumentTypeDt()
	{
        string Cachekey = HttpContext.Current.Session["entitycode"] + "_HCBillDocumentType";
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
