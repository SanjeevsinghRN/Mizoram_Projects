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
public class HospAff
{
    NewEntityBAL objNewEntityBAL = new NewEntityBAL();
    DataTable hospdt = new DataTable();

    public HospAff()
    {
    }

    [WebMethod(EnableSession = true)]
    [System.Web.Script.Services.ScriptMethod]
    public string[] GetAffiliatedHospital(string prefixText, int count, string contextKey)
    {
        string keyEntityCodeCahe = contextKey + "_AFF";

        if (HttpRuntime.Cache[keyEntityCodeCahe] == null)
        {
            objNewEntityBAL.getAffEntities(contextKey, "T");
        }

        hospdt = (DataTable)HttpRuntime.Cache[keyEntityCodeCahe];

        int i = 0;
        DataTable newdt1 = new DataTable();

        newdt1 = hospdt.Clone();
        string strSearchkey = "HOSPNAME LIKE '%" + prefixText + "%'";
        string strSort = "HOSPNAME ASC";

        DataRow[] dr1 = hospdt.Select(strSearchkey, strSort);

        foreach (DataRow row in dr1)
        {
            newdt1.ImportRow(row);
        }
        List<string> items = new List<string>(count);

        foreach (DataRow dr in newdt1.Rows)
        {

            items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dr["HOSPNAME"].ToString(), dr["HOSPCODE"].ToString()));
            i++;
        }
        return items.ToArray();
    } 
}

