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
public class HospitaldcAutoComplete 
{
    NewEntityBAL objNewEntityBAL = new NewEntityBAL();
    DataTable hospdt = new DataTable();
    DataTable dcdt = new DataTable();
    public HospitaldcAutoComplete()
    {
        if (HttpContext.Current.Application["AllHospitals"] == null)
        {
            HttpContext.Current.Application["AllHospitals"] = objNewEntityBAL.GetALLHospitals();
        }        
        if (HttpContext.Current.Application["AllDCLabs"] == null)
        {
            HttpContext.Current.Application["AllDCLabs"] = objNewEntityBAL.GetALLDCLabs(); 
        }

        hospdt = (DataTable)HttpContext.Current.Application["AllHospitals"];
        dcdt = (DataTable)HttpContext.Current.Application["AllDCLabs"];
    }
    [WebMethod]
    [System.Web.Script.Services.ScriptMethod]
    public string[] GetCompletionListHospital(string prefixText, int count)
    {
        if (HttpContext.Current.Application["AllHospitals"] == null)
        {
            HttpContext.Current.Application["AllHospitals"] = objNewEntityBAL.GetALLHospitals();
        }
        if (HttpContext.Current.Application["AllDCLabs"] == null)
        {
            HttpContext.Current.Application["AllDCLabs"] = objNewEntityBAL.GetALLDCLabs();
        }

        hospdt = (DataTable)HttpContext.Current.Application["AllHospitals"];
        dcdt = (DataTable)HttpContext.Current.Application["AllDCLabs"];
       
        int i = 0;

        DataTable newdt = new DataTable();
        DataTable newdt1 = new DataTable();
        newdt.Merge(hospdt);
        newdt.Merge(dcdt);
        newdt1 = newdt.Clone();
        string strSearchkey = "ENTITYNAME LIKE '" + prefixText + "%'";
        string strSort = "ENTITYNAME ASC";

        DataRow[] dr1 = newdt.Select(strSearchkey, strSort);

        foreach (DataRow row in dr1)
        {
            newdt1.ImportRow(row);
        }
        List<string> items = new List<string>(count);
        
        foreach (DataRow dr in newdt1.Rows)
        {

            items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dr["ENTITYNAME"].ToString(), dr["ENTITYCODE"].ToString()));
            i++;
        }
        return items.ToArray();
    }
}

