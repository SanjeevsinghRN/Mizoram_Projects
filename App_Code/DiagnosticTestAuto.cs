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
public class DiagnosticTestAuto
{
    DataTable dt = new DataTable();
    public DiagnosticTestAuto()
    {

    }

    [WebMethod(EnableSession = true)]
    [System.Web.Script.Services.ScriptMethod]
    public string[] GetDiagnosticTest(string prefixText, int count)
    {
        string entityCode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        string cacheKey = entityCode + "_DiagnosticTest";
        if (HttpRuntime.Cache[cacheKey] == null)
        {
             Pharmacy.CreateDiagnosticTestCache();
        }

        dt = (DataTable)HttpRuntime.Cache[cacheKey];
        List<string> items = new List<string>(count);

        if (dt.Rows.Count > 0)
        {
            int i = 0;
            DataTable newdt = new DataTable();
            newdt = dt.Clone();

            //string strSearchkey = "SPECIALITY LIKE '" + prefixText.Trim() + "%' OR DCTEST LIKE '" + prefixText.Trim() + "%' OR DCTESTNAME LIKE '%" + prefixText.Trim() + "%'";
            string strSearchkey = "DCTESTNAME LIKE '%" + prefixText.Trim() + "%'";
            string strSort = "DCTESTNAME ASC";
            DataRow[] dr1 = dt.Select(strSearchkey, strSort);
            foreach (DataRow row in dr1)
            {
                newdt.ImportRow(row);
            }

            if (newdt.Rows.Count > 0)
            {
                string dctestname = "";
                string dctestid = "";
                foreach (DataRow dr in newdt.Rows)
                {
                    dctestname = Convert.ToString(dr["DCTESTNAME"]);
                    dctestid = Convert.ToString(dr["TESTID"]);

                    items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dctestname, dctestid + "|" + dctestname));
                    i++;
                }
            }
            else
            {
                items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem("No Diagnostic Test Available !!", ""));
            }
        }
        else
        {
            items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem("No Diagnostic Test Available !!", ""));
        }

        return items.ToArray();
    }

}

