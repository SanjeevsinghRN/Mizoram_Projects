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
public class PHCatalogAuto
{
    DataTable dt = new DataTable();
    public PHCatalogAuto()
    {

    }
    [WebMethod(EnableSession = true)]
    [System.Web.Script.Services.ScriptMethod]
    public string[] GetPHCatalog(string prefixText, int count, string contextKey)
    {
        string entitycode = contextKey.Trim();
        string cachkey = "PHCatalog_" + entitycode;
        if (HttpRuntime.Cache[cachkey] == null)
        {
            Pharmacy.GetPHCatalog(entitycode);
        }
        dt = (DataTable)HttpRuntime.Cache[cachkey];
        List<string> items = new List<string>(count);
        if (dt.Rows.Count > 0)
        {
            int i = 0;
            DataTable newdt = new DataTable();
            newdt = dt.Clone();

            string strSearchkey = "ANAME LIKE '" + prefixText.Trim() + "%' OR GNAME LIKE '" + prefixText.Trim() + "%'";
            string strSort = "ANAME ASC";
            DataRow[] dr1 = dt.Select(strSearchkey, strSort);
            foreach (DataRow row in dr1)
            {
                newdt.ImportRow(row);
            }

            if (newdt.Rows.Count > 0)
            {
                string articlename = "";
                string articleid = "";
                string stock = "";
                foreach (DataRow dr in newdt.Rows)
                {
                    articlename = Convert.ToString(dr["ANAME"]) + " : " + Convert.ToString(dr["GNAME"]);
                    articleid = Convert.ToString(dr["AID"]);
                    stock = articleid + "|" + Convert.ToString(dr["CURRENTSTOCK"]) + "|" + Convert.ToString(dr["DRUGSTRENGTH"]) + "|" + Convert.ToString(dr["PRICE"]) + "|" + Convert.ToString(dr["DISCOUNT"]) + "|" + Convert.ToString(dr["DISC_PRICE"]) + "|" + Convert.ToString(dr["CATEGORY"]) + "|" + Convert.ToString(dr["QTYCOMPUTETYPE"]);

                    items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(articlename, stock));
                    i++;
                }
            }
            else
            {
                items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem("Article Not Available !!", ""));
            }
        }
        else
        {
            items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem("Article Not Available !!", ""));
        }
        return items.ToArray();
    }

}