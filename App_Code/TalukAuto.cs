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
public class TalukAuto
{
    DataTable dt = new DataTable();
    entityMemberTalukBAL objEntityMemberTalukBAL = null;

    public TalukAuto()
    {        
        
    }

    [WebMethod(EnableSession = true)]
    [System.Web.Script.Services.ScriptMethod]
    public string[] GetTaluk(string prefixText, int count, string contextKey)
    {
        objEntityMemberTalukBAL = new entityMemberTalukBAL();

        string entitycode = contextKey;
        string cachkey = entitycode + "EnablePayerTaluk";
        if (HttpRuntime.Cache[cachkey] == null)
        {
            objEntityMemberTalukBAL.GetEntityTaluk(entitycode);
        }
        DataTable newdt = new DataTable();
        string talukenable = Convert.ToString(HttpRuntime.Cache[cachkey]);
        if (talukenable == "Y")
        {
            cachkey = entitycode + "_PayerTaluk";
            if (HttpRuntime.Cache[cachkey] == null)
            {
                objEntityMemberTalukBAL.GetEntityTaluk(entitycode);
            }
            dt = (DataTable)HttpRuntime.Cache[cachkey];

          
            
            newdt = dt.Clone();
            string strSearchkey = "TALUKNAME like '%" + prefixText + "%'";
            string strSort = "TALUKNAME ASC";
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
                items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dr["TALUKNAME"].ToString(), dr["TALUKNAME"].ToString()));
                i++;
            }
        }
        else
        {
            items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem("This Taluk/City is not avialable !!", ""));
        }
        
        return items.ToArray();
    }
}

