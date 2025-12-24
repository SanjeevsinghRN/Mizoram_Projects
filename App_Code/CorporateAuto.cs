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
public class CorporateAuto
{
    DataTable dt = new DataTable();

    public CorporateAuto()
    {        
        
    }

    [WebMethod(EnableSession = true)]
    [System.Web.Script.Services.ScriptMethod]
    public string[] GetCorporate(string prefixText, int count, string contextKey)
    { 
        if (HttpContext.Current.Application["AllCorporate"] == null)
        {
            HttpContext.Current.Application["AllCorporate"] = Helper.GetALLCorporate();
        }    
        DataTable newdt = new DataTable();
        if (HttpContext.Current.Application["AllCorporate"] != null)
        {
            dt = (DataTable)HttpContext.Current.Application["AllCorporate"];
            newdt = dt.Clone();
            string strSearchkey = "ENTITYNAME like '%" + prefixText + "%'";
            string strSort = "ENTITYNAME ASC";
            DataRow[] dr1 = dt.Select(strSearchkey, strSort);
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
                items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(Convert.ToString(dr["ENTITYNAME"]), Convert.ToString(dr["ENTITYNAME"])));
                i++;
            }
        }
        return items.ToArray();
    }

}