using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for TriggerMasterData
/// </summary>
[DataObject(true)]
public class TriggerMasterData
{
    private DataTable dt;
    public TriggerMasterData()
    {
        string cachekey = "triggerMaster_" + Convert.ToString(HttpContext.Current.Session.SessionID);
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