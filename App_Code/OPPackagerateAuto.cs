using System;
using System.Web;
using System.Data;
using System.Web.Services;
using System.Configuration;
using System.Web.Services.Protocols;
using System.Web.UI;
using System.Linq;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.Caching;
using System.Collections.Generic;
[System.Web.Script.Services.ScriptService]
public class OPPackagerateAuto 
{
    OPPackageBAL objOPPackageBAL = new OPPackageBAL();
    DataTable dt = new DataTable();
    string refno = string.Empty;
    string refnoprefix = string.Empty;
    string refnoprefix_12 = string.Empty;
    string strSort = string.Empty;
    string strSearchkey = string.Empty;
    public OPPackagerateAuto ()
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
        int indexcount = contkey.Count();
        if (indexcount == 4)
        {
            refno = contkey[3].Trim();
            refnoprefix = refno.Substring(0, 1).Trim();
            refnoprefix_12 = refno.Substring(0, 2).Trim();
        }
        else
        {
            refnoprefix = string.Empty;
        }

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

        string status = contkey[2].Trim();
        if(status.Equals("EMERGENCY"))
        {
            prefixText = "DP1023 C : COVID-19 RT-PCR";
        }

        string cachekey = payercode + providercode + "_OP_PR";
        if (HttpRuntime.Cache[cachekey] == null)
        {
            objOPPackageBAL.CreatePackageRateCache(payercode, providercode);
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


            if (refnoprefix == "K" || refnoprefix_12 == "12" || refnoprefix_12 == "13")
            {

                strSearchkey = "flag = 'K' and procedure_description like '%" + prefixText.Trim() + "%'";
                strSort = "procedure_description asc";
            }
            else
            {
                strSearchkey = "flag = 'X' and procedure_description like '%" + prefixText.Trim() + "%'";
                strSort = "procedure_description asc";
            }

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
                    pRates = dr["Rate_GeneralWard"].ToString().Trim() + "|" + dr["Rate_SemiPvt"].ToString().Trim() + "|" + dr["Rate_Pvt"].ToString().Trim();
                    if (pRates.Trim().Length > 3)
                    {
                        items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dr["procedure_description"].ToString(), pRates));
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

