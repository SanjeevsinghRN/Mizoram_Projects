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
public class ICDAuto
{
    DataTable dt = new DataTable();
    PackageICD10MappingBAL pkgBAL = new PackageICD10MappingBAL();
    public ICDAuto()
    {
        string cachkey = "ICDCODE";
        if (HttpRuntime.Cache[cachkey] == null)
        {
            pkgBAL.GetICDcode();
        }

        dt = (DataTable)HttpRuntime.Cache[cachkey];
        
    }
    [WebMethod]
    [System.Web.Script.Services.ScriptMethod]
    public string[] GetICD(string prefixText, int count)
    {
         string cachkey = "ICDCODE";
         if (HttpRuntime.Cache[cachkey] == null)
         {
             pkgBAL.GetICDcode();
         }
         dt = (DataTable)HttpRuntime.Cache[cachkey];
        
        int i = 0;
        DataTable newdt = new DataTable();
        newdt = dt.Clone();
        string strSearchkey = "DIAGNOSIS_CODE like '%" + prefixText.Trim() + "%' OR DESCRIPTION like '%" + prefixText.Trim() + "%'";
        string strSort = "DIAGNOSIS_CODE ASC";
        DataRow[] dr1 = dt.Select(strSearchkey, strSort);
        foreach (DataRow row in dr1)
        {
            newdt.ImportRow(row);
        }
        List<string> items = new List<string>(count);
        foreach (DataRow dr in newdt.Rows)
        {
            //dr["Rate_GeneralWard"].ToString() + "|" + dr["Rate_SemiPvt"].ToString() + "|" + dr["Rate_Pvt"].ToString();
            items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dr["DIAGNOSIS_CODE"].ToString()+"-"+dr["DESCRIPTION"].ToString(), dr["DIAGNOSIS_CODE"].ToString()));
            i++;
        }
        return items.ToArray();
    }

   
}

