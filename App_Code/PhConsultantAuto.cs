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
public class PhConsultantAuto
{
    public PhConsultantAuto()
    {

    }

    [WebMethod(EnableSession = true)]
    [System.Web.Script.Services.ScriptMethod]
    public string[] GetConsultant(string prefixText, int count)
    {
        string entitycode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        string cachekey = entitycode + "_CONSULTANTS"; 
        if (HttpRuntime.Cache[cachekey] == null)
        {
            Pharmacy.GetConsultant(entitycode);
        }
        DataTable dt = (DataTable)HttpRuntime.Cache[cachekey];
        List<string> items = new List<string>(count);
        if (dt.Rows.Count > 0)
        {
            DataTable newdt = new DataTable();
            newdt = dt.Clone();

            string strSearchkey = "CONSULTANTNAME LIKE '%" + prefixText.Trim() + "%'";
            string strSort = "CONSULTANTNAME ASC";
            DataRow[] dr1 = dt.Select(strSearchkey, strSort);
            foreach (DataRow row in dr1)
            {
                newdt.ImportRow(row);
            }

            if (newdt.Rows.Count > 0)
            {
                string consultant = "";
                foreach (DataRow dr in newdt.Rows)
                {
                    consultant = Convert.ToString(dr["CONSULTANTNAME"]);

                    items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(consultant, consultant));
                }
            }
            else
            {
                items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem("No Matching Consultant !!", ""));
            }
        }
        else
        {
            items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem("No Matching Consultant !!", ""));
        }
        return items.ToArray();
    }

}


   

