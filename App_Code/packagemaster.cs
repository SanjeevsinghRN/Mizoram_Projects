using System;
using System.Web;
using System.Data;
using System.Web.Services;
using System.Linq;
using System.Configuration;
using Oracle.ManagedDataAccess.Client;
using System.Web.Services.Protocols;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.Caching;
using System.Collections.Generic;
[System.Web.Script.Services.ScriptService]

public class packagemaster 
{
    PackageBAL objPackageBAL = new PackageBAL();
    DataTable dt = new DataTable();
    string strSort = string.Empty;
    string strSearchkey = string.Empty;
    string refno = string.Empty;
    string refnoprefix = string.Empty;
    string refnoprefix_12 = string.Empty;
    public packagemaster () 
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
        //Added By vinoth
        int indexcount = contkey.Count();
        if (indexcount == 3)
        {
            refno = contkey[2].Trim();
            refnoprefix = refno.Substring(0, 1).Trim();
            refnoprefix_12 = refno.Substring(0, 2).Trim();
        }
        else
        {
            refnoprefix = string.Empty;
        }
        //string category = "";     //
        switch (contkey[0].Trim())
        {
            case "T":
                payercode = HttpContext.Current.Session["entitycode"].ToString();
                providercode = contkey[1].Trim();
                //category = contkey[2].Trim();
                break;

            case "H":
                payercode = contkey[1].Trim();
                providercode = HttpContext.Current.Session["entitycode"].ToString();
                //category = contkey[2].Trim();
                break;
        }
        string packagegrade = objPackageBAL.GetProviderPackageGrade(payercode, providercode);
        string cachekey = payercode + providercode + "_PR";
        if (HttpRuntime.Cache[cachekey] == null)
        {
            objPackageBAL.CreateCategoryPackageRateCache_New(payercode, providercode, packagegrade);
        }
        dt = (DataTable)HttpRuntime.Cache[cachekey];

        List<string> items = new List<string>(count);

        if (HttpRuntime.Cache[cachekey] != null)
        {
            int i = 0;
            DataTable newdt = new DataTable();
            newdt = dt.Clone();
            //string strSearchkey = "procedure_description LIKE '%" + prefixText.Trim() + "%'";
            //string strSort = "procedure_description ASC";

            if (refnoprefix == "K" || refnoprefix_12=="12" || refnoprefix_12 == "13")
            {
                strSearchkey = "FLAG IN ('K','Y') and procedure_description LIKE '%" + prefixText.Trim() + "%'";
                strSort = "procedure_description ASC";
            }
            else
            {
                strSearchkey = "FLAG IN ('X','Y') and procedure_description LIKE '%" + prefixText.Trim() + "%'";
                strSort = "procedure_description ASC";
            }

            DataRow[] dr1 = dt.Select(strSearchkey, strSort);

            foreach (DataRow row in dr1)
            {
                newdt.ImportRow(row);
            }
            string pRates = "";
            string IsCommiteApp = "";
            string stayFlag = "";
            String staycount = "";
            if (newdt.Rows.Count > 0)
            {
                foreach (DataRow dr in newdt.Rows)
                {
                    pRates = dr["GRADE_RATES"].ToString().Trim();
                    IsCommiteApp = dr["IsCommiteApp"].ToString();
                    stayFlag = dr["NOOFSTAY_FLAG"].ToString().Trim();
                    staycount = dr["NOOFSTAY_COUNT"].ToString().Trim();
                    if (pRates.Trim().Length >= 1)
                    {
                        items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dr["procedure_description"].ToString(), pRates + "-" + IsCommiteApp + "-" + stayFlag + "-" + staycount));
                    }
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

