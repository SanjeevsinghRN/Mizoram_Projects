using System;
using System.Web;
using System.Collections;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.Data;
using System.Collections.Generic;

/// <summary>
/// Summary description for GetDrugClassAuto
/// </summary>
[System.Web.Script.Services.ScriptService]
public class GetDrugClassAuto
{
    DataTable dt = new DataTable();
    HealthCampDrugClassMasterBAL objDrugClassMasterBAL = new HealthCampDrugClassMasterBAL();
    DataTable newdt = null;

    public GetDrugClassAuto () 
    {

        //Uncomment the following line if using designed components 
        //InitializeComponent(); 
    }

    [WebMethod(EnableSession = true)]
    [System.Web.Script.Services.ScriptMethod]
    public string[] LoadDrugClassList(string prefixText,int count)
    {
        string cachekey = "GetDrugClassAuto";
        if (HttpRuntime.Cache[cachekey] == null)
        {
            objDrugClassMasterBAL.LoadClassNameList();
        }
        dt = (DataTable)HttpRuntime.Cache[cachekey];
        string searchStr = "CLASS LIKE '%" + prefixText.Trim() + "%' ";
        string strSort = "CLASS ASC";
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
            items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(Convert.ToString(dr["CLASS"]), Convert.ToString(dr["DRUG_CLASS_ID"])));
        }
        return items.ToArray();
    }
    
}

