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
public class GetTestsInvestigations
{
    DataTable dt = new DataTable();
    ADDDiagnosticTestBAL HCTIBAL = new ADDDiagnosticTestBAL();
    public GetTestsInvestigations()
    {       

    }
    [WebMethod (EnableSession=true)]
    [System.Web.Script.Services.ScriptMethod]
    public string[] GetTI(string prefixText, int count)
    {
        string cachkey = "TestsInvestigations" + HttpContext.Current.Session.SessionID;
        string entitycode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        string payercode = Convert.ToString(HttpContext.Current.Session["HealthCampNewattendee"]);
        if (HttpRuntime.Cache[cachkey] == null)
        {
            HCTIBAL.GetTestsInvestigationsAuto(payercode);
        }
        dt = (DataTable)HttpRuntime.Cache[cachkey];

        int i = 0;
        DataTable newdt = new DataTable();
        newdt = dt.Clone();
        string strSearchkey = "DCTESTNAME like '%" + prefixText.Trim() + "%'";
        string strSort = "DCTESTNAME ASC";
        DataRow[] dr1 = dt.Select(strSearchkey, strSort);
        foreach (DataRow row in dr1)
        {
            newdt.ImportRow(row);
        }
        List<string> items = new List<string>(count);
        foreach (DataRow dr in newdt.Rows)
        {
            items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dr["DCTESTNAME"].ToString(), dr["DCTESTID"].ToString()));
            i++;
        }
        return items.ToArray();
    }

}

