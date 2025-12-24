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
public class CRMSMSPatientAuto
{
    OracleConnection conn = new OracleConnection(ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString);

    public CRMSMSPatientAuto()
    {
  
    }

    [WebMethod(EnableSession=true)]
    [System.Web.Script.Services.ScriptMethod]
    public string[] GetPatData(string prefixText, int count)
    {
        string entitycode = HttpContext.Current.Session["entitycode"].ToString();
        string cachekey = "HISPDATA_" + entitycode;
        if (HttpRuntime.Cache[cachekey] == null)
         {
             Helper.GetHCOMMPatientInfo(entitycode);
         }
         DataTable dt = (DataTable)HttpRuntime.Cache[cachekey];
        
        DataTable newdt = dt.Clone();

        string strSearchkey = "PNAME LIKE '%" + prefixText.Trim() + "%'";    
        string strSort = "PNAME ASC";
        DataRow[] dr1 = dt.Select(strSearchkey,strSort);

        foreach (DataRow row in dr1)
        {
            newdt.ImportRow(row);
        }

        List<string> items = new List<string>(count);

        if (newdt.Rows.Count > 0)
        {
            string patdata = "";
            foreach (DataRow dr in newdt.Rows)
            {
                patdata = Convert.ToString(dr["PID"]) + "|" + Convert.ToString(dr["PNAME"]) + "|" + Convert.ToString(dr["MDID"]) + "|" + Convert.ToString(dr["MDNAME"]) + "|" + Convert.ToString(dr["SID"]) + "|" + Convert.ToString(dr["SNAME"]) + "|" + Convert.ToString(dr["PTYPE"]) + "|" + Convert.ToString(dr["WID"]) + "|" + Convert.ToString(dr["WNAME"]) + "|" + Convert.ToString(dr["PR_MOBILE"]);
                items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(Convert.ToString(dr["PNAME"]), patdata));
            }
        }
        else
        {
            items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem("No Data to Display !!", ""));
        }

        return items.ToArray();
    }

}

