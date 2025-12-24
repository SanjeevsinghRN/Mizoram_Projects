using System;
using System.Web;
using System.Data;
using System.Web.Services;
using System.Configuration;
using Oracle.ManagedDataAccess.Client;
using System.Web.Services.Protocols;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.Caching;
[System.Web.Script.Services.ScriptService]
public class ZONEAutoComplete 
{
    DataTable dt = new DataTable();
    ZoneBAL objZoneBAL = null;

    public ZONEAutoComplete()
    {
        objZoneBAL = new ZoneBAL();

        if (HttpContext.Current.Application["TPAZONE"] == null)
        {
            dt = objZoneBAL.GetTPAZone();
            HttpContext.Current.Application["TPAZONE"] = dt;
        }
        else
        {
            dt = (DataTable)HttpContext.Current.Application["TPAZONE"];
        }
    }

    [WebMethod]
    [System.Web.Script.Services.ScriptMethod]
    public string[] GetCompletionListZone(string prefixText)
    {
        objZoneBAL = new ZoneBAL();

        if (HttpContext.Current.Application["TPAZONE"] == null)
        {
            dt = objZoneBAL.GetTPAZone();
            HttpContext.Current.Application["TPAZONE"] = dt;
        }
        else
        {
            dt = (DataTable)HttpContext.Current.Application["TPAZONE"];
        }
        int i = 0;

        DataTable newdt = new DataTable();
        newdt = dt.Clone();
        string strSearchkey = "TPAZONE LIKE '" + prefixText + "%'";
        string strSort = "TPAZONE ASC";
        DataRow[] dr1 = dt.Select(strSearchkey, strSort);
        foreach (DataRow row in dr1)
        {
            newdt.ImportRow(row);
        }
        string[] items = new string[newdt.Rows.Count];
        foreach (DataRow dr in newdt.Rows)
        {
            items.SetValue(dr["TPAZONE"].ToString(), i);
            i++;
        }
        return items;
    }
}

