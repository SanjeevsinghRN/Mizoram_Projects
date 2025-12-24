using System;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.IO;
using System.Web;

[DataObject(true)]
/// <summary>
/// Summary description for WebFormMaster
/// </summary>
public class RoleBasedAccessAuthorization
{

    private DataTable CD1;
    public RoleBasedAccessAuthorization()
    {
       string CacheKey = "HSPPN_RoleBasedAuthorization";
       this.CD1 = (DataTable)HttpRuntime.Cache[CacheKey];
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
