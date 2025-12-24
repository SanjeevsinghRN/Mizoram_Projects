using System;
using System.Web;
using System.Collections;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.Data;
using System.Collections.Generic;

/// <summary>
/// Summary description for GetGenericNameAuto
/// </summary>
[System.Web.Script.Services.ScriptService]
public class GetGenericNameAuto
{
    DataTable dt = new DataTable();
    HealthCampDrugGenericNameMasterBAL objDrugGenericNameMasterBAL = new HealthCampDrugGenericNameMasterBAL();
    DataTable newdt = null;
    public GetGenericNameAuto () 
    {

        //Uncomment the following line if using designed components 
        //InitializeComponent(); 
    }

    [WebMethod(EnableSession = true)]
    [System.Web.Script.Services.ScriptMethod]
    public string[] LoadDrugGenericNameList(string prefixText,int count) 
    {
        string cachkey = "GetGenericNameAuto";
        if (HttpRuntime.Cache[cachkey] == null)
        {
            objDrugGenericNameMasterBAL.LoadGenericNameList();
        }
        dt = (DataTable)HttpRuntime.Cache[cachkey];
        string searchStr = "GENERIC_NAME LIKE '%" + prefixText.Trim() + "%' ";
        string strSort = "GENERIC_NAME ASC";
        DataRow[] dr1 = dt.Select(searchStr, strSort);
        newdt = new DataTable();
        newdt = dt.Clone();
        foreach (DataRow drow in dr1)
        {
            newdt.ImportRow(drow);
        }
        int i = 0;
        List<string> items = new List<string>(count);
        foreach (DataRow dr in newdt.Rows)
        {
            items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(Convert.ToString(dr["GENERIC_NAME"]),Convert.ToString(dr["GENERIC_NAME_ID"])));
        }
        return items.ToArray();
    }
    
}

