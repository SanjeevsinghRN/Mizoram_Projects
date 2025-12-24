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
public class PHPurchaseAuto
{
    DataTable dt = new DataTable();
    public PHPurchaseAuto()
    {
        string entitycode = HttpContext.Current.Session["entitycode"].ToString();
        string cachkey = "PHCatalog_" + entitycode;
        if (HttpRuntime.Cache[cachkey] == null)
        {
            Pharmacy.GetPHCatalog(entitycode);
        }
    }

    [WebMethod(EnableSession = true)]
    [System.Web.Script.Services.ScriptMethod]
    public string[] GetPHCatalog(string prefixText, int count)
    {
        string entitycode = HttpContext.Current.Session["entitycode"].ToString();
        string cachkey = "PHCatalog_" + entitycode;
        if (HttpRuntime.Cache[cachkey] == null)
        {
            Pharmacy.GetPHCatalog(entitycode);
        }
        dt = (DataTable)HttpRuntime.Cache[cachkey];

        int i = 0;

        DataTable newdt = dt.Clone();

        string strSearchkey = "ANAME LIKE '%" + prefixText.Trim() + "%'";
        string strSort = "ANAME ASC";
        DataRow[] dr1 = dt.Select(strSearchkey, strSort);
        foreach (DataRow row in dr1)
        {
            newdt.ImportRow(row);
        }

        List<string> items = new List<string>(count);
        if (newdt.Rows.Count > 0)
        {
            string aname = "";
            string aid = "";
            string licno = "";
            string desc = "";
            string drug = "";
            string result = "";
            string minorder = "";
            string maxorder = "";

            foreach (DataRow dr in newdt.Rows)
            {
                aid = Convert.ToString(dr["AID"]);
                aname = Convert.ToString(dr["ANAME"]);
                licno = Convert.ToString(dr["LICNO"]);
                desc = Convert.ToString(dr["DESCRIPTION"]);
                drug = Convert.ToString(dr["DRUGSTRENGTH"]);
                minorder = Convert.ToString(dr["MINORDER"]);
                maxorder = Convert.ToString(dr["MAXORDER"]);

                if (aname.Contains("|"))
                {
                    aname = aname.Replace("|", " ");
                }
                if (licno.Contains("|"))
                {
                    licno = licno.Replace("|", " ");
                }
                if (aname.Contains("|"))
                {
                    aname = aname.Replace("|", " ");
                }
                if (drug.Contains("|"))
                {
                    drug = drug.Replace("|", " ");
                }

                result = aname + "|" + aid + "|" + licno + "|" + desc + "|" + drug + "|" + minorder + "|" + maxorder + "|" + Convert.ToString(dr["CATEGORY"]) + "|" + Convert.ToString(dr["PACKING"]);

                items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(aname, result));
                i++;
            }
        }
        else
        {
            items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem("No Article Available !!", ""));
        }

        return items.ToArray();
    }

}