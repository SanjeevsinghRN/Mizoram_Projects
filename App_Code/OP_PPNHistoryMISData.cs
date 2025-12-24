using System;
using System.Collections.Generic;
using System.Data;
using System.Web;

/// <summary>
/// Summary description for OP_PPNHistoryMISData
/// </summary>
public class OP_PPNHistoryMISData
{
    private DataTable CD1;
    public OP_PPNHistoryMISData()
    {
        string cachekey = "OPHistoryMIS_" + HttpContext.Current.Session.SessionID;
        this.CD1 = (DataTable)HttpRuntime.Cache[cachekey];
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