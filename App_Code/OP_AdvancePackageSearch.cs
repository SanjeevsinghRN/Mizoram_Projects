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
public class OP_AdvancePackageSearch 
{
    OPPackageBAL objOPPackageBAL = new OPPackageBAL();
    DataTable dt = new DataTable();  
    public OP_AdvancePackageSearch () 
    {
        
    }

    [WebMethod(EnableSession = true)]
    [System.Web.Script.Services.ScriptMethod]
    public string[] GetPackageRate(string prefixText, int count, string contextKey)
    {
        char[] ch = new char[] { '|' };
        string[] contkey = contextKey.Trim().Split(ch);
        string payercode = "";
        string providercode = "";
        switch (contkey[0].Trim())
        {
            case "T":
                payercode = HttpContext.Current.Session["entitycode"].ToString();
                providercode = contkey[1].Trim();
                break;

            case "D":
                payercode = contkey[1].Trim();
                providercode = HttpContext.Current.Session["entitycode"].ToString();
                break;
        }

        string cachekey = payercode + "_OP_PR";
        if (HttpRuntime.Cache[cachekey] == null)
        {
            objOPPackageBAL.AdvancePackageSearchCache(payercode);
        }
        dt = (DataTable)HttpRuntime.Cache[cachekey];

        List<string> items = new List<string>(count);

        if (HttpRuntime.Cache[cachekey] != null)
        {
            int i = 0;
            DataTable newdt = new DataTable();
            newdt = dt.Clone();
            string strSearchkey = "PROCEDURE_DESCRIPTION LIKE '%" + prefixText.Trim() + "%'";
            string strSort = "PROCEDURE_DESCRIPTION ASC";

            DataRow[] dr1 = dt.Select(strSearchkey, strSort);

            foreach (DataRow row in dr1)
            {
                newdt.ImportRow(row);
            }
            string pRates = "";

            if (newdt.Rows.Count > 0)
            {
                foreach (DataRow dr in newdt.Rows)
                {
                    items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dr["PROCEDURE_DESCRIPTION"].ToString(), dr["PROCEDURE_CODE"].ToString()));
                    i++;
                }
            }
            else
            {
                items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem("Invalid Package Name !!", ""));
            }
        }
        else
        {
            items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem("Package Not Available for Selected Provider !!", ""));

        }
        return items.ToArray();
    }
    
}

