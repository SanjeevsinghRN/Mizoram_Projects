using System;
using System.Data;
using System.Web;
using System.ComponentModel;


/// <summary>
/// Summary description for HCBillDocumentCategoryDt
/// </summary>
public class HCBillDocumentCategoryDt
{
    private DataTable Dt;
    public HCBillDocumentCategoryDt()
    {
        string Cachekey = HttpContext.Current.Session["entitycode"] + "_HCBillDocumentCategory";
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

