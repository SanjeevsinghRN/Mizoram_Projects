using System;
using System.Web;
using System.Data;
using System.Web.Services;
using System.Configuration;
using System.Web.Services.Protocols;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.Caching;
using System.Collections.Generic;

[System.Web.Script.Services.ScriptService]
public class TreatingDoctorauto 
{
    DataTable dt = new DataTable();
    PreAuthBAL objPreAuthBAL = null;
    public TreatingDoctorauto ()
    {
               
    }

    [WebMethod(EnableSession = true)]
    [System.Web.Script.Services.ScriptMethod]
    public string[] GetDoctorName(string prefixText, int count, string contextKey)
    {
        objPreAuthBAL = new PreAuthBAL();
        char[] ch = new char[] { '|' };
        string[] contkey = contextKey.Trim().Split(ch);
        
        string entitycode = contkey[0].ToString();
        string cachkey = entitycode + "EnableTreatingDoctor";
        //string entityname = HttpContext.Current.Session["entityname"].ToString();
        if (HttpRuntime.Cache[cachkey] == null)
        {
            objPreAuthBAL.GetTreatingDoctor(entitycode);
        }
        int i = 0;
        dt = (DataTable)HttpRuntime.Cache[cachkey];
        List<string> items = new List<string>(count);
        if (HttpRuntime.Cache[cachkey] != null)
        {
            DataTable newdt = new DataTable();
            newdt = dt.Clone();
            string strSearchkey = "specialist_name LIKE '%" + prefixText.Trim() + "%'";
            string strSort = "specialist_name ASC";
            DataRow[] dr1 = dt.Select(strSearchkey, strSort);
            foreach (DataRow row in dr1)
            {
                newdt.ImportRow(row);
            }
            if (newdt.Rows.Count > 0)
            {
                foreach (DataRow dr in newdt.Rows)
                {
                    items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dr["specialist_name"].ToString(), dr["specialist_name"].ToString()));
                    i++;
                }
            }
            else
            {
                items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem("This Specialist is not avialable !!", ""));
            }
        }
        else
        {
            items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem("This Specialist is not avialable !!", ""));
        }
        return items.ToArray();
    }
}

