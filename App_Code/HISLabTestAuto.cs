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
public class HISLabTestAuto
{
    DataTable dt = new DataTable();
    public HISLabTestAuto()
    {

    }

    [WebMethod(EnableSession = true)]
    [System.Web.Script.Services.ScriptMethod]
    public string[] GetLabTest(string prefixText, int count, string contextKey)
    {
        string LabType = contextKey.Trim();
        string entityCode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        string cacheKey = "BioMicroLabTests_" + entityCode;
        if (HttpRuntime.Cache[cacheKey] == null)
        {
            Pharmacy.CreateBioMicroLabTestsCache();
        }

        dt = (DataTable)HttpRuntime.Cache[cacheKey];
        List<string> items = new List<string>(count);

        if (dt.Rows.Count > 0)
        {
            int i = 0;
            DataTable newdt = new DataTable();
            newdt = dt.Clone();

            string strSearchkey = "";
            if (LabType.Equals("Lab")) 
            {
                strSearchkey = " TESTNAME1 LIKE '%" + prefixText.Trim() + "%'";
            }
            else
            {
                strSearchkey = " (LAB<>'package') AND (TESTNAME1 LIKE '%" + prefixText.Trim() + "%')";
            }
            string strSort = "TESTNAME1 ASC";
            DataRow[] dr1 = dt.Select(strSearchkey, strSort);
            foreach (DataRow row in dr1)
            {
                newdt.ImportRow(row);
            }

            if (newdt.Rows.Count > 0)
            {
                foreach (DataRow dr in newdt.Rows)
                {
                    items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(Convert.ToString(dr["TESTNAME1"]), Convert.ToString(dr["CHKID"]) + "|" + Convert.ToString(dr["TESTNAME"]) + "|" + Convert.ToString(dr["LAB"])));
                    i++;
                }
            }
            else
            {
                items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem("No Matching Lab Test is Available !!", ""));
            }
        }
        else
        {
            items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem("No Matching Lab Test is Available !!", ""));
        }

        return items.ToArray();
    }

}