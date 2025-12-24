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
public class PayerMemberAuto
{
    DataTable dt = new DataTable();
    public PayerMemberAuto()
    {
        string entitycode = HttpContext.Current.Session["entitycode"].ToString();
        string cachkey = entitycode + "_PayerAllMember";
        if (HttpRuntime.Cache[cachkey] == null)
        {
            Helper.CreatePayermemberCache();
        }
        dt = (DataTable)HttpRuntime.Cache[cachkey];       
    }

    [WebMethod(EnableSession = true)]
    [System.Web.Script.Services.ScriptMethod]
    public string[] GetPayerMember(string prefixText, int count)
    {
        string entitycode = HttpContext.Current.Session["entitycode"].ToString();
        string cachkey = entitycode + "_PayerAllMember";
        if (HttpRuntime.Cache[cachkey] == null)
        {
            Helper.CreatePayermemberCache();
        }
        dt = (DataTable)HttpRuntime.Cache[cachkey];

        int i = 0;
        DataTable newdt = new DataTable();
        newdt = dt.Clone();
        string strSearchkey = "MEMBERID LIKE '" + prefixText.Trim() + "%' OR MEMBERNAME LIKE '" + prefixText.Trim() + "%'";
        string strSort = "MEMBERNAME ASC";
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
                memdata = "";

                for (int j = 0; j < newdt.Columns.Count; j++)
                {
                    tempstr = Convert.ToString(dr[j]);

                    if (tempstr.Contains("|"))
                    {
                        tempstr.Replace("|", " ");
                    }
                    memdata = memdata + tempstr + "|";
                }

                items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(Convert.ToString(dr["MEMBERNAME"]) + "-" + Convert.ToString(dr["MEMBERID"]), memdata));
                i++;
            }
        }
        else
        {
            items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem("No Members Available !!", ""));
        }

        return items.ToArray();
    }

}

