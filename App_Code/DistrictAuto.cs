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
public class DistrictAuto
{
    DataTable dt = new DataTable();
    EntityMemberDistrictBAL objEntityMemberDistrictBAL = null;

    public DistrictAuto()
    {        
        
    }

    [WebMethod(EnableSession = true)]
    [System.Web.Script.Services.ScriptMethod]
    public string[] GetDistrict(string prefixText, int count, string contextKey)
    {
        objEntityMemberDistrictBAL = new EntityMemberDistrictBAL();
        string entitycode = contextKey;
        string cachkey = entitycode + "EnablePayerDistrict";
        if (HttpRuntime.Cache[cachkey] == null)
        {
            objEntityMemberDistrictBAL.GetPayerDistrict(entitycode);
        }
        string districtenable = Convert.ToString(HttpRuntime.Cache[cachkey]);
         DataTable newdt = new DataTable();
         if (districtenable == "Y")
         {
             cachkey = "EntityDistrict_" + entitycode;
             if (HttpRuntime.Cache[cachkey] == null)
             {
                 objEntityMemberDistrictBAL.GetPayerDistrict(entitycode);
             }
             dt = (DataTable)HttpRuntime.Cache[cachkey];
            

             newdt = dt.Clone();
             string strSearchkey = "DISTRICT like '%" + prefixText + "%'";
             string strSort = "DISTRICT ASC";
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
                items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dr["DISTRICT"].ToString(), dr["DISTRICT"].ToString()));
                i++;
            }
        }
        else
        {
            items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem("This District is not avialable !!", ""));
        }

        return items.ToArray();
    }
}

