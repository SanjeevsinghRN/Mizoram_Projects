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
public class FeedbackAuto
{
    
    OracleConnection conn = new OracleConnection(ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString);
    public FeedbackAuto()
    {
    }
    [WebMethod(EnableSession=true)]
    [System.Web.Script.Services.ScriptMethod]
    public string[] GetPatient(string prefixText, int count)
    {
        string entitycode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        string cachekey = "HISPDATA_" + entitycode;
         if (HttpRuntime.Cache[cachekey] == null)
         {
             Helper.GetHCOMMPatientInfo(entitycode);
         }

         DataTable dt = (DataTable)HttpRuntime.Cache[cachekey];
        
        int i = 0;
        DataTable newdt = new DataTable();
        newdt = dt.Clone();
        string strSearchkey = "pname like '%"+ prefixText+ "%'";
        string strSort = "pname ASC";
        DataRow[] dr1 = dt.Select(strSearchkey, strSort);
        foreach (DataRow row in dr1)
        {
            newdt.ImportRow(row);
        }
        List<string> items = new List<string>(count);
        string patdata = "";
        if (newdt.Rows.Count > 0)
        {
            
            foreach (DataRow dr in newdt.Rows)
            {
                patdata = Convert.ToString(dr["PID"]) + "|" + Convert.ToString(dr["PNAME"]) + "|" + Convert.ToString(dr["MDNAME"]) + "|" + Convert.ToString(dr["SNAME"]) + "|" + Convert.ToString(dr["PTYPE"]) + "|" + Convert.ToString(dr["WNAME"]);
                items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dr["PNAME"].ToString(), patdata));
                
            }
        }
        else
        {
            items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem("No Patient !!", ""));
        }
        return items.ToArray();
    }
}

