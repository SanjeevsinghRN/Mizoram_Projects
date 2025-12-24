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
public class PayerAffAuto
{
    DataTable dt = new DataTable();
    HelperBAL ObjHelperBAL = new HelperBAL();
    public PayerAffAuto()
    {

    }

    [WebMethod(EnableSession = true)]
    [System.Web.Script.Services.ScriptMethod]
    public string[] GetPayer(string prefixText, int count)
    {
        string entitycode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        string cacheKey = entitycode + "_AFF";
        if (HttpRuntime.Cache[cacheKey] == null)
        {
            ObjHelperBAL.CreateHospAffPayerCache(entitycode);
        }
        DataTable dt = (DataTable)HttpRuntime.Cache[cacheKey];

        List<string> items = new List<string>(count);

        if (dt != null)
        {
            if (dt.Rows.Count > 0)
            {
                DataTable newdt = dt.Clone();
                string strSearchkey = "TPANAME like '%" + prefixText + "%'";
                string strSort = "TPANAME ASC";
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
                        items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dr["TPANAME"].ToString(), Convert.ToString(dr["TPANAME"]) + "|" + Convert.ToString(dr["TPACODE"])));
                        i++;
                    }
                }
                else
                {
                    items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem("No Matching TPA/Payer Exists !!", ""));
                }
            }
            else
            {
                items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem("No Matching TPA/Payer Exists !!", ""));
            }
        }
        else
        {
            items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem("No Matching TPA/Payer Exists !!", ""));
        }

        return items.ToArray();
    }

}