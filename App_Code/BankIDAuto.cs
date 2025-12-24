using System;
using System.Web;
using System.Data;
using System.Web.Services;
using System.Configuration;
using System.Web.Services.Protocols;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Caching;
using System.Collections.Generic;
[System.Web.Script.Services.ScriptService]


public class BankIDAuto 
{
    DataTable dt = new DataTable();
    public BankIDAuto ()
    {
                
    }
    [WebMethod(EnableSession = true)]
    [System.Web.Script.Services.ScriptMethod]

    public string[] GetBank(string prefixText, int count)
    {
        BanksDAL objDAL = new BanksDAL();
        if (HttpContext.Current.Application["AllBank"] == null)
        {
            HttpContext.Current.Application["AllBank"] = objDAL.GetALLBank();
        }
        DataTable newdt = new DataTable();
        if (HttpContext.Current.Application["AllBank"] != null)
        {
            dt = (DataTable)HttpContext.Current.Application["AllBank"];
            newdt = dt.Clone();
            string strSearchkey = "ENTITYNAME like '%" + prefixText + "%'";
            string strsort = "ENTITYNAME ASC";
            DataRow[] dr1 = dt.Select(strSearchkey, strsort);
            foreach (DataRow row in dr1)
            {
                newdt.ImportRow(row);
            }
        }
        int i = 0;
        List<string> items = new List<string>(count);
        if (newdt.Rows.Count > 0)
        {
            foreach (DataRow dr in newdt.Rows)
            {
                items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(Convert.ToString(dr["ENTITYNAME"]), Convert.ToString(dr["ENTITYNAME"]) + "|" + Convert.ToString(dr["ENTITYCODE"])));
                i++;
            }
        }
        else
        {
            items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem("No Matching Bank Name Exists !!",""));
        }
        return items.ToArray();
    }
}

