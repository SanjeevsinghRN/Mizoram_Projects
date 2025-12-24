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
public class GetHealthCampIdAuto
{
    DataTable dt = new DataTable();
    DataTable tempdt = new DataTable();
    HealthCampsBAL objHealthCampsBAL = new HealthCampsBAL();

    public GetHealthCampIdAuto () 
    {        

    }

    [WebMethod(EnableSession = true)]
    [System.Web.Script.Services.ScriptMethod]
    public string[] GetRefNo(string prefixText, int count)
    {
        string cachkey = "HealthCampRefNo" +Convert.ToString(HttpContext.Current.Session["entitycode"]);        
        if (HttpRuntime.Cache[cachkey] == null)
        {
            objHealthCampsBAL.GetRefNoAuto();
        }
        dt = (DataTable)HttpRuntime.Cache[cachkey];
        DataTable newdt = new DataTable();
        newdt = dt.Clone();
        string strSearchkey = "REFNO like '%" + prefixText.Trim() + "%'";
        string strSort = "REFNO ASC";
        DataRow[] dr1 = dt.Select(strSearchkey, strSort);
        int i = 0;
        foreach (DataRow row in dr1)
        {
            newdt.ImportRow(row);
        }
        List<string> items = new List<string>(count);
        foreach (DataRow dr in newdt.Rows)
        {
            items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dr["REFNO"].ToString(), dr["REFNO"].ToString()));
            i++;
        }
        return items.ToArray();
    }
    
}

