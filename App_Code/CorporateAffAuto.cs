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
public class CorporateAffAuto
{
    DataTable dt = new DataTable();

    public CorporateAffAuto()
    {

    }

    [WebMethod(EnableSession = true)]
    [System.Web.Script.Services.ScriptMethod]
    public string[] GetCorporate(string prefixText, int count)
    {
        string entitycode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        string cachkey = "EntityCorporate_" + entitycode;
        if (HttpRuntime.Cache[cachkey] == null)
        {
            Pharmacy.CreateEntityCorporateCache();
        }
        DataTable dt = (DataTable)HttpRuntime.Cache[cachkey];

        List<string> items = new List<string>(count);

        if (dt != null)
        {
            if (dt.Rows.Count > 0)
            {
                if (Convert.ToString(dt.Rows[0].ItemArray.GetValue(0)).Equals("0"))
                {
                    dt.Rows.RemoveAt(0);
                }

                DataTable newdt = dt.Clone();
                string strSearchkey = "CORPNAME like '%" + prefixText + "%'";
                string strSort = "CORPNAME ASC";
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
                        items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dr["CORPNAME"].ToString(), Convert.ToString(dr["CORPNAME"]) + "|" + Convert.ToString(dr["CORPCODE"])));
                        i++;
                    }
                }
                else
                {
                    items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem("No Matching Corporate Exists !!", ""));
                }
            }
            else
            {
                items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem("No Matching Corporate Exists !!", ""));
            }
        }
        else
        {
            items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem("No Matching Corporate Exists !!", ""));
        }

        return items.ToArray();
    }

}