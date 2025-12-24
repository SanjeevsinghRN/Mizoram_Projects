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
public class TPAAutoComplete 
{
    DataTable dt = new DataTable();
    NewEntityBAL objNewEntityBAL = null;
    
    public TPAAutoComplete()
    {
        objNewEntityBAL = new NewEntityBAL();

        if (HttpContext.Current.Application["AllTPA"] == null)
        {
            dt = objNewEntityBAL.GetALLTPA();
            HttpContext.Current.Application["AllTPA"] = dt;
        }
        else
        {
            dt = (DataTable)HttpContext.Current.Application["AllTPA"];
        }
    }
    [WebMethod]
    [System.Web.Script.Services.ScriptMethod]
    public string[] GetCompletionListTPA(string prefixText, int count)
    {
        objNewEntityBAL = new NewEntityBAL();
        if (HttpContext.Current.Application["AllTPA"] == null)
        {
            dt = objNewEntityBAL.GetALLTPA();
            HttpContext.Current.Application["AllTPA"] = dt;
        }
        else
        {
            dt = (DataTable)HttpContext.Current.Application["AllTPA"];
        }
        int i = 0;
        DataTable newdt = new DataTable();
        newdt = dt.Clone();
        string strSearchkey = "ENTITYNAME LIKE '" + prefixText + "%'";
        string strSort = "ENTITYNAME ASC";
        DataRow[] dr1 = dt.Select(strSearchkey, strSort);
        foreach (DataRow row in dr1)
        {
            newdt.ImportRow(row);
        }
        List<string> items = new List<string>(count);
        if (newdt.Rows.Count > 0)
        {
            foreach (DataRow dr in newdt.Rows)
            {
                items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dr["ENTITYNAME"].ToString(), Convert.ToString(dr["ENTITYNAME"]) + "|" + Convert.ToString(dr["ENTITYCODE"])));
                i++;
            }
        }
        else
        {
            items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem("No Matching TPA/Payer Exists !!", ""));
        }
        return items.ToArray();
    }
}

