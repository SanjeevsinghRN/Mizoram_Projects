using System;
using System.Web;
using System.Collections;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.Data;
using System.Collections.Generic;


[System.Web.Script.Services.ScriptService]
public class AutoPayerSchemeCode : System.Web.Services.WebService 
{
    DataTable dt = new DataTable();

    public AutoPayerSchemeCode ()
    {
    }

    [WebMethod(EnableSession = true)]
    [System.Web.Script.Services.ScriptMethod]

    public string[] GetPayerSchemeCode(string prefixText, int count, string contextKey)
    {
        string payercode = contextKey;
        HealthInsuranceSchemeBAL objHealthInsuranceSchemeBAL = new HealthInsuranceSchemeBAL();
        dt = objHealthInsuranceSchemeBAL.GetHealthSchemeScheme(payercode);
        List<string> items = new List<string>(count);
        if (dt.Rows.Count > 0)
        {
            DataTable newdt = new DataTable();
            newdt = dt.Clone();
            string strSearchkey = "HEALTHSCHEME LIKE '%" + prefixText.Trim() + "%'";
            string strSort = " HEALTHSCHEME ASC";
            DataRow[] dr1 = dt.Select(strSearchkey, strSort);
            foreach (DataRow row in dr1)
            {
                newdt.ImportRow(row);
            }
            if (newdt.Rows.Count > 0)
            {
                int i = 0;
                foreach (DataRow dr in newdt.Rows)
                {
                    items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(Convert.ToString(dr["HEALTHSCHEME"]), Convert.ToString(dr["SCHEMEID"])));
                    i++;
                }
            }
            else
            {
                items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem("No Matching Scheme Name Exists !!", ""));
            }
        }

        return items.ToArray();
    }
    
}