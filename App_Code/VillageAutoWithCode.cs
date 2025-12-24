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
public class VillageAutoWithCode : System.Web.Services.WebService 
{
    DataTable dt = new DataTable();
    MasterVillageBAL objMasterVillageBAL = null;
    public VillageAutoWithCode () {

        //Uncomment the following line if using designed components 
        //InitializeComponent(); 
    }

    [WebMethod(EnableSession = true)]
    [System.Web.Script.Services.ScriptMethod]
    public string[] GetVillage(string prefixText, int count, string contextKey)
    {
        objMasterVillageBAL = new MasterVillageBAL();
        string entitycode = contextKey;
        string cachkey = entitycode + "EnablePayerVillage";
        if (HttpRuntime.Cache[cachkey] == null)
        {
            objMasterVillageBAL.GetPayerVillage(entitycode);
        }
        DataTable newdt = new DataTable();
        string villageenable = Convert.ToString(HttpRuntime.Cache[cachkey]);
        if (villageenable == "Y")
        {
            cachkey = entitycode + "_PayerVillage";
            if (HttpRuntime.Cache[cachkey] == null)
            {
                objMasterVillageBAL.GetPayerVillage(entitycode);
            }
            dt = (DataTable)HttpRuntime.Cache[cachkey];


            newdt = dt.Clone();
            string strSearchkey = "VILLAGENAME like '%" + prefixText + "%'";
            string strSort = "VILLAGENAME ASC";
            DataRow[] dr1 = dt.Select(strSearchkey, strSort);
            foreach (DataRow row in dr1)
            {
                newdt.ImportRow(row);
            }
        }
        int i = 0;
        List<string> items = new List<string>(count);
        if (newdt.Rows.Count > 0)
        {
            foreach (DataRow dr in newdt.Rows)
            {
                items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dr["VILLAGENAME"].ToString(), dr["VILLAGE_CODE"].ToString()));
                i++;
            }
        }
        else
        {
            items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem("This Village is not avialable !!", ""));
        }
        return items.ToArray();
    }
    
}

