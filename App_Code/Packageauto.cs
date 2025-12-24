using System;
using System.Web;
using System.Data;
using System.Web.Services;
using System.Configuration;
using System.Web.Services.Protocols;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.Caching;
using System.Collections.Generic;
[System.Web.Script.Services.ScriptService]
public class Packageauto
{
    PackageICD10MappingBAL pkgBAL = new PackageICD10MappingBAL();
    DataTable dt = new DataTable();
	public Packageauto()
	{
	}
    [WebMethod(EnableSession = true)]
    [System.Web.Script.Services.ScriptMethod]
    public string[] GetpackageAuto(string prefixText, int count, string contextKey)
    {
        string payercode = contextKey.Trim();
        string cachekey = payercode + "_PackageCodes";
        if (HttpRuntime.Cache[cachekey] == null)
        {
            pkgBAL.GetCPTorPackagecode(payercode);
        }
        dt = (DataTable)HttpRuntime.Cache[cachekey];

        int i = 0;
        DataTable newdt = new DataTable();
        newdt = dt.Clone();
        string strSearchkey = "groups like '%" + prefixText + "%'";
        string strSort = "GROUPS ASC";
        DataRow[] dr1 = dt.Select(strSearchkey, strSort);
        foreach (DataRow row in dr1)
        {
            newdt.ImportRow(row);
        }
        List<string> items = new List<string>(count);
        foreach (DataRow dr in newdt.Rows)
        {
            // cptcodes,groups

            items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dr["cptcodes"].ToString() + "-" + dr["groups"].ToString(), dr["cptcodes"].ToString()));
            i++;
        }
        if (items.Count < 1)
        {
            items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem("Invalid Package Name !!", ""));
        }
        return items.ToArray();

    }
}
