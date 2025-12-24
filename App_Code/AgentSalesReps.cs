using System;
using System.Web;
using System.Collections;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.Data;
using System.Collections.Generic;


/// <summary>
/// Summary description for AgentSalesReps
/// </summary>
//[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
[System.Web.Script.Services.ScriptService]
public class AgentSalesReps : System.Web.Services.WebService 
{
    
    DataTable dt = new DataTable();
    PayerAgent PA = new PayerAgent();
    public AgentSalesReps () {

        //Uncomment the following line if using designed components 
        //InitializeComponent(); 
    }
    [WebMethod(EnableSession = true)]
    [System.Web.Script.Services.ScriptMethod]
    public string[] GetSALESREP(string prefixText, int count, string contextKey)
    {
        string AgentId = contextKey.ToString();
        string cachkey = "SALESREPS_" + contextKey;
        if (HttpRuntime.Cache[cachkey] == null)
        {
            PA.GetSALESREP(AgentId);
        }
        dt = (DataTable)HttpRuntime.Cache[cachkey];
        List<string> items = new List<string>(count);
        string na_msg = "Sales Rep Not Available !!";
        if (dt.Rows.Count > 0)
        {            
            int i = 0;
            DataTable newdt = new DataTable();
            newdt = dt.Clone();

            string strSearchkey = "SALESREP_NAME LIKE '" + prefixText.Trim() + "%'";
            string strSort = "SALESREP_NAME ASC";
            DataRow[] dr1 = dt.Select(strSearchkey, strSort);
            foreach (DataRow row in dr1)
            {
                newdt.ImportRow(row);
            }
            if (newdt.Rows.Count > 0)
            {
                string SALESREPNAME = "";
                string SALEREPID = "";
                foreach (DataRow dr in newdt.Rows)
                {
                    SALESREPNAME = Convert.ToString(dr["SALESREP_NAME"]);
                    SALEREPID = Convert.ToString(dr["SALEREPID"]); 
                    items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(SALESREPNAME,SALESREPNAME +"|" + SALEREPID));
                    i++;
                }
            }
            else
            {
                items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(na_msg, ""));
            }
        }
        else
        {
            items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(na_msg, ""));
        }
        return items.ToArray();

    }
    
}

