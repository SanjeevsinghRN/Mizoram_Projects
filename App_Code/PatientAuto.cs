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
public class PatientAuto
{
    OracleConnection conn = new OracleConnection(ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString);

    public PatientAuto()
    {

    }

    [WebMethod(EnableSession = true)]
    [System.Web.Script.Services.ScriptMethod]
    public string[] GetPatData(string prefixText, int count, string contextKey)
    {
        string entitycode = HttpContext.Current.Session["entitycode"].ToString();
        string cachekey = "HISPDATA_" + entitycode;
        if (HttpRuntime.Cache[cachekey] == null)
        {
            Helper.GetHCOMMPatientInfo(entitycode);
        }
        DataTable dt = (DataTable)HttpRuntime.Cache[cachekey];

        DataTable newdt = dt.Clone();
        bool flag = false;

        string strSearchkey = "STATUS='ADMITTED' AND PNAME LIKE '%" + prefixText.Trim() + "%'";
        if (contextKey != null)
        {
            if (Convert.ToString(contextKey.Trim()).Equals("Lab"))
            {
                strSearchkey = "PNAME LIKE '%" + prefixText.Trim() + "%'";
                flag = true;
            }
        }
        string strSort = "PNAME ASC";
        DataRow[] dr1 = dt.Select(strSearchkey, strSort);

        foreach (DataRow row in dr1)
        {
            newdt.ImportRow(row);
        }
        List<string> items = new List<string>(count);

        string mdId = "";
        string mdName = "";
        string conId = "";
        string conName = "";
        string pType = "";
        string wId = "";
        string wName = "";

        if (newdt.Rows.Count > 0)
        {
            string patdata = "";
            string[] DirectData = new string[5];
            if (flag)
            {
                DirectData = Pharmacy.GetDirectAdmitData();
            }
            foreach (DataRow dr in newdt.Rows)
            {
                if (flag && (!Convert.ToString(dr["STATUS"]).Equals("Admitted")))
                {
                    mdId = DirectData[0];
                    mdName = DirectData[1];
                    conId = DirectData[2];
                    conName = DirectData[3];
                    pType = DirectData[4];
                }
                else
                {
                    mdId = Convert.ToString(dr["MDID"]);
                    mdName = Convert.ToString(dr["MDNAME"]);
                    conId = Convert.ToString(dr["SID"]);
                    conName = Convert.ToString(dr["SNAME"]);
                    pType = Convert.ToString(dr["PTYPE"]);
                    wId = Convert.ToString(dr["WID"]);
                    wName = Convert.ToString(dr["WNAME"]);
                }

                patdata = Convert.ToString(dr["PID"]) + "|" + Convert.ToString(dr["PNAME"]) + "|" + mdId + "|" + mdName + "|" + conId + "|" + conName + "|" + pType + "|" + wId + "|" + wName + "|" + Convert.ToString(dr["PR_MOBILE"]);
                items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(Convert.ToString(dr["PID"]) + " : " + Convert.ToString(dr["PNAME"]), patdata));
            }
        }
        else
        {
            items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem("No Data to Display !!", ""));
        }

        return items.ToArray();
    }

}

