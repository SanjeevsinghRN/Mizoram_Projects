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
public class CPTandpackageAuto
{
    DataTable dt = new DataTable();
    PackageICD10MappingBAL pkgICDBAL = new PackageICD10MappingBAL();
    public CPTandpackageAuto()
    {
    }
    [WebMethod(EnableSession = true)]
    [System.Web.Script.Services.ScriptMethod]
    public string[] GetCPTandpackageAuto(string prefixText, int count, string contextKey)
    {
        string payercode = contextKey.Trim();
        string cachekey = payercode + "_PackageCodes";
        if (HttpRuntime.Cache[cachekey] == null)
        {
            pkgICDBAL.GetCPTorPackagecode(payercode);
        }
        dt = (DataTable)HttpRuntime.Cache[cachekey];
        DataTable IcdPcsPkgDt = new DataTable();
        IcdPcsPkgDt.Merge(dt);
        cachekey = "CPTCODE";
        if (HttpRuntime.Cache[cachekey] == null)
        {
            pkgICDBAL.GetCPTcode();
        }
        dt = (DataTable)HttpRuntime.Cache[cachekey];
        IcdPcsPkgDt.Merge(dt);                

        List<string> items = new List<string>(count);
        if (HttpRuntime.Cache[cachekey] != null)
        {
            int i = 0;
            DataTable newdt = new DataTable();
            newdt = IcdPcsPkgDt.Clone();
            string strSearchkey = "groups like '%" + prefixText + "%' or  cptcodes like '%" + prefixText + "%'";
            string strSort = "cptcodes ASC";
            DataRow[] dr1 = IcdPcsPkgDt.Select(strSearchkey, strSort);
            foreach (DataRow row in dr1)
            {
                newdt.ImportRow(row);
            }
            foreach (DataRow dr in newdt.Rows)
            {                
                items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dr["cptcodes"].ToString() + "-" + dr["groups"].ToString(), dr["cptcodes"].ToString()));
                i++;
                if (i == 500)
                    break;
            }
        }
        else
        {
            items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem("ICD PCS or Package Available for Selected Provider !!", ""));

        }

        if (items.Count < 1)
        {
            items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem("Invalid ICD PCS or Package !!", ""));
        }

        return items.ToArray();
    }
}

