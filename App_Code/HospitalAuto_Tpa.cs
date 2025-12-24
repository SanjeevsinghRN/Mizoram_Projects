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

public class HospitalAuto_Tpa 
{
    NewEntityBAL objEntityBAL = new NewEntityBAL();
    public HospitalAuto_Tpa ()
    {
        //Uncomment the following line if using designed components 
        //InitializeComponent(); 
    }

    [WebMethod]
    [System.Web.Script.Services.ScriptMethod]
    public string[] GetTpaAffHospitallist(string prefixText, int count, string contextKey)
    {
        List<string> items = null;
        string[] str = new string[1];
        str = contextKey.Trim().Split('-');
        string entitycode = "";
        string entitytype = "";
        entitycode = str[0].ToString();
        entitytype = str[1].ToString();
        DataTable newdt = new DataTable();
        DataTable dt = new DataTable();
        
        try
        {
            string cachkey = entitycode + "_AFF";
            if (HttpRuntime.Cache[cachkey] == null)
            {
                objEntityBAL.getAffEntities(entitycode, entitytype);
            }
            dt = (DataTable)HttpRuntime.Cache[cachkey];

            int i = 0;
            newdt = dt.Clone();
            string strSearchkey = "hospname LIKE '%" + prefixText + "%'";
            string strSort = "hospname ASC";

            DataRow[] dr1 = dt.Select(strSearchkey, strSort);

            foreach (DataRow row in dr1)
            {
                newdt.ImportRow(row);
            }
            items = new List<string>(count);
            foreach (DataRow dr in newdt.Rows)
            {

                items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dr["hospname"].ToString(), dr["hospcode"].ToString()));
                i++;
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            if (newdt != null)
            {
                newdt.Dispose();
            }
        }
        return items.ToArray();
    }
}
    


