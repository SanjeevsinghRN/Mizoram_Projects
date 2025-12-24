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
using System.Collections.Generic;

[System.Web.Script.Services.ScriptService]
public class ReferrerAuto
{
    DataTable dt = new DataTable();
    public ReferrerAuto()
    {

    }

    [WebMethod(EnableSession = true)]
    [System.Web.Script.Services.ScriptMethod]
    public string[] GetReferrer(string prefixText, int count)
    {
        string cacheKey = "REFERRER";
        if (HttpRuntime.Cache[cacheKey] == null)
        {
            Pharmacy.GetReferrer();
        }
        dt = (DataTable)HttpRuntime.Cache[cacheKey];
        List<string> items = new List<string>(count);
        if (dt.Rows.Count > 0)
        {
            int i = 0;
            DataTable newdt = new DataTable();
            newdt = dt.Clone();

            string strSearchkey = "refname LIKE '" + prefixText.Trim() + "%'";
            string strSort = "refname ASC";
            DataRow[] dr1 = dt.Select(strSearchkey, strSort);
            foreach (DataRow row in dr1)
            {
                newdt.ImportRow(row);
            }

            if (newdt.Rows.Count > 0)
            {
                foreach (DataRow dr in newdt.Rows)
                {
                    items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(Convert.ToString(dr["refname"]), Convert.ToString(dr["refname"]) + "|" + Convert.ToString(dr["refid"]) + "|" + Convert.ToString(dr["mobile"])));
                    i++;
                }
            }
        }

        return items.ToArray();
    }

}

