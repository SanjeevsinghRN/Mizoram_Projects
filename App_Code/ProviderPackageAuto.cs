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
public class ProviderPackageAuto  
{
    PackageBAL objPackageBAL = null;
    public ProviderPackageAuto () 
    {

    }

    [WebMethod(EnableSession = true)]
    [System.Web.Script.Services.ScriptMethod]
    public string[] GetProviderPackage(string prefixText, int count)
    {
        objPackageBAL = new PackageBAL();
        try
        {
            string entitycode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
            string cacheKey = entitycode + "_PROVIDERPACKAGE";
            if (HttpRuntime.Cache[cacheKey] == null)
            {
                objPackageBAL.CreateProviderPackageCache(entitycode);
            }
            DataTable dt = (DataTable)HttpRuntime.Cache[cacheKey];

            List<string> items = new List<string>(count);

            if (dt != null)
            {
                if (dt.Rows.Count > 0)
                {
                    DataTable newdt = dt.Clone();
                    string strSearchkey = "PACKAGENAME like '%" + prefixText + "%'";
                    string strSort = "PACKAGENAME ASC";
                    DataRow[] dr1 = dt.Select(strSearchkey, strSort);
                    foreach (DataRow row in dr1)
                    {
                        newdt.ImportRow(row);
                    }

                    int i = 0;
                    if (newdt.Rows.Count > 0)
                    {
                        foreach (DataRow dr in newdt.Rows)
                        {
                            items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dr["PACKAGENAME"].ToString(), Convert.ToString(dr["PACKAGENAME"]) + "|" + Convert.ToString(dr["PACKAGEID"])));
                            i++;
                        }
                    }
                    else
                    {
                        items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem("No Matching Package Exists !!", ""));
                    }
                }
                else
                {
                    items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem("No Matching Package Exists !!", ""));
                }
            }
            else
            {
                items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem("No Matching Package Exists !!", ""));
            }

            return items.ToArray();
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    
}

