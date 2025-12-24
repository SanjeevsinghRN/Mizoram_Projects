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
public class StatusAutoComplete 
{
    DataTable dt = new DataTable();
    OracleConnection conn = new OracleConnection(ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString);
    public StatusAutoComplete()
    {
        if (HttpContext.Current.Application["PPNAllStatus"] == null)
        {
            dt = Helper.GetPPNStatusForPreAuth();
            HttpContext.Current.Application["PPNAllStatus"] = dt;
        }
        else
        {
            dt = (DataTable)HttpContext.Current.Application["PPNAllStatus"];
        }
    }
    [WebMethod]
    [System.Web.Script.Services.ScriptMethod]
    public string[] GetCompletionListstatus(string prefixText)
    {
        if (HttpContext.Current.Application["PPNAllStatus"] == null)
        {
            dt = Helper.GetPPNStatusForPreAuth();
            HttpContext.Current.Application["PPNAllStatus"] = dt;
        }
        else
        {
            dt = (DataTable)HttpContext.Current.Application["PPNAllStatus"];
        }
        int i = 0;
        DataTable newdt = new DataTable();
        newdt = dt.Clone();
        string strSearchkey = "status LIKE '" + prefixText + "%'";
        string strSort = "status ASC";
        DataRow[] dr1 = dt.Select(strSearchkey, strSort);
        foreach (DataRow row in dr1)
        {
            newdt.ImportRow(row);
        }
        string[] items = new string[newdt.Rows.Count];
        foreach (DataRow dr in newdt.Rows)
        {
            items.SetValue(dr["status"].ToString(), i);
            i++;
        }
        return items;
    }
}

