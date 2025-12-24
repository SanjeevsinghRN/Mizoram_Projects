using System;
using System.Data;
using System.Web;
using System.ComponentModel;

/// <summary>
/// Summary description for MandatoryFieldMasterData
/// </summary>
[DataObject(true)]
public class MandatoryFieldMasterData
{
    private DataTable dt;
    public MandatoryFieldMasterData()
    {
        string cachekey = "mandatoryfield_" + Convert.ToString(HttpContext.Current.Session.SessionID);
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
