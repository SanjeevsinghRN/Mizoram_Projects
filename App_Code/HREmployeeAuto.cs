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
public class HREmployeeAuto
{
    DataTable dt = new DataTable();
    public HREmployeeAuto()
    {
        string entitycode = HttpContext.Current.Session["entitycode"].ToString();
        string cachkey = entitycode + "_HRMEmployees";
        if (HttpRuntime.Cache[cachkey] == null)
        {
            HRM.GetHRMEmployees();
        }
        dt = (DataTable)HttpRuntime.Cache[cachkey];       
    }

    [WebMethod(EnableSession = true)]
    [System.Web.Script.Services.ScriptMethod]
    public string[] GetHREmployee(string prefixText, int count)
    {
        string entitycode = HttpContext.Current.Session["entitycode"].ToString();
        string cachkey = entitycode + "_HRMEmployees";
        if (HttpRuntime.Cache[cachkey] == null)
        {
            HRM.GetHRMEmployees();
        }
        dt = (DataTable)HttpRuntime.Cache[cachkey];

        int i = 0;
        DataTable newdt = new DataTable();
        newdt = dt.Clone();
        string strSearchkey = "EMPID LIKE '" + prefixText.Trim() + "%' OR EMPNAME LIKE '" + prefixText.Trim() + "%'";
        string strSort = "EMPNAME ASC";
        DataRow[] dr1 = dt.Select(strSearchkey, strSort);
        foreach (DataRow row in dr1)
        {
            newdt.ImportRow(row);
        }
        List<string> items = new List<string>(count);
        if (newdt.Rows.Count > 0)
        {
            string memdata = "";
            string tempstr = "";

            foreach (DataRow dr in newdt.Rows)
            {
                
                memdata = Convert.ToString(dr["EMPID"]) + "|" + Convert.ToString(dr["EMP_MOB"]);
                items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(Convert.ToString(dr["EMPNAME"]), memdata));
                i++;
            }
        }
        else
        {
            items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem("No Employees Available !!", ""));
        }

        return items.ToArray();
    }

}

