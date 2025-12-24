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
public class OPReferredHospitalAuto 
{
    DataTable dt = new DataTable();
    OPPreauthDraftBAL objOPPreauthDraftBAL = null;
    public OPReferredHospitalAuto () 
    {

    }

    [WebMethod(EnableSession = true)]
    [System.Web.Script.Services.ScriptMethod]
    public string[] GetReferredHospital(string prefixText, int count, string contextKey)
    {
        objOPPreauthDraftBAL = new OPPreauthDraftBAL();
        List<string> items = null;
        string entitycode = contextKey;
        string cachkey = entitycode + "_OP_REFERRED_HOSP";
        if (HttpRuntime.Cache[cachkey] == null)
        {
            objOPPreauthDraftBAL.GetReferredHospital(entitycode);
        }
        DataTable newdt = new DataTable();
        dt = (DataTable)HttpRuntime.Cache[cachkey];
        newdt = dt.Clone();
        int i = 0;
        newdt = dt.Clone();
        string strSearchkey = "HOSPNAME LIKE '" + prefixText + "%'";
        string strSort = "HOSPNAME ASC";

        DataRow[] dr1 = dt.Select(strSearchkey, strSort);

        foreach (DataRow row in dr1)
        {
            newdt.ImportRow(row);
        }
        items = new List<string>(count);
        if (newdt.Rows.Count > 0)
        {
            foreach (DataRow dr in newdt.Rows)
            {
                items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dr["HOSPNAME"].ToString(), dr["HOSPCODE"].ToString()));   
                i++;
            }
        }
        else
        {
            items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem("This Hospital is not avialable !!", ""));
        }
        return items.ToArray();
    }
    
}

