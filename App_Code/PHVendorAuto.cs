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
public class PHVendorAuto
{
    DataTable dt = new DataTable();
    public PHVendorAuto()
    {
        string entitycode = HttpContext.Current.Session["entitycode"].ToString();
        string cachkey = "PHVendor_" + entitycode;
        if (HttpRuntime.Cache[cachkey] == null)
        {
            Pharmacy.CreatePharmaVendorCache();
        }
    }

    [WebMethod(EnableSession = true)]
    [System.Web.Script.Services.ScriptMethod]
    public string[] GetPharmaVendor(string prefixText, int count)
    {
        string entitycode = HttpContext.Current.Session["entitycode"].ToString();
        string cachkey = "PHVendor_" + entitycode;
        if (HttpRuntime.Cache[cachkey] == null)
        {
            Pharmacy.CreatePharmaVendorCache();
        }
        dt = (DataTable)HttpRuntime.Cache[cachkey];

        int i = 0;

        DataTable newdt =  dt.Clone();

        string strSearchkey = "VENDORNAME LIKE '" + prefixText.Trim() + "%' OR VENDORCODE LIKE '" + prefixText.Trim() + "%'";
        string strSort = "VENDORNAME ASC";
        DataRow[] dr1 = dt.Select(strSearchkey, strSort);
        foreach (DataRow row in dr1)
        {
            newdt.ImportRow(row);
        }

        List<string> items = new List<string>(count);
        if (newdt.Rows.Count > 0)
        {
            string vendorname = "";
            string vendorid = "";
            foreach (DataRow dr in newdt.Rows)
            {
                vendorname = Convert.ToString(dr["VENDORNAME"]);
                if (vendorname.Contains("|"))
                {
                    vendorname = vendorname.Replace("|", " ");
                }
                vendorid = Convert.ToString(dr["VENDORCODE"]);
                items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(vendorname, vendorid + "|" + vendorname));
                i++;
            }
        }
        else
        {
            items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem("No Vendors Available !!", ""));
        }

        return items.ToArray();
    }

}


