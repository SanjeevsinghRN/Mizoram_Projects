using System;
using System.Web;
using System.Collections;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.Data;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Configuration;


/// <summary>
/// Summary description for AgentCardSaleNo
/// </summary>
//[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
[System.Web.Script.Services.ScriptService]
public class AgentCardSaleNo : System.Web.Services.WebService 
{
    DataTable dt = new DataTable();
    PayerAgent PA = new PayerAgent();
    public AgentCardSaleNo () {

        //Uncomment the following line if using designed components 
        //InitializeComponent(); 
    }

    [WebMethod(EnableSession = true)]
    [System.Web.Script.Services.ScriptMethod]
    public string[] GetAGENTCARDSALENO(string prefixText, int count, string contextKey)
   {
       string[] ArgsArray = contextKey.Split(',');
       string cachkey = "CARDSALENO_" + ArgsArray[2].ToString() + ArgsArray[0].ToString() + ArgsArray[1].ToString();
        if (HttpRuntime.Cache[cachkey] == null)
        {
           PA.GetAGENTCARDSALENO(ArgsArray[0].ToString(), ArgsArray[1].ToString(),ArgsArray[2].ToString());
        }
         dt = (DataTable)HttpRuntime.Cache[cachkey];
         List<string> items = new List<string>(count);
         string na_msg = "CARD NO Not Available !!";
        if (dt.Rows.Count > 0)
        {
            int i = 0;
            DataTable newdt = new DataTable();
            newdt = dt.Clone();
            string strSearchkey = "POLICYCARDNO LIKE '" + prefixText.Trim() + "%'";
            string strSort = "POLICYCARDNO ASC";
            DataRow[] dr1 = dt.Select(strSearchkey, strSort);
            foreach (DataRow row in dr1)
            {
                newdt.ImportRow(row);
            }
            if (newdt.Rows.Count > 0)
            {
                string vCardNo = "";
                string vCardPrmum = "";
                foreach (DataRow dr in newdt.Rows)
                {
                    vCardNo = Convert.ToString(dr["POLICYCARDNO"]);
                    vCardPrmum = Convert.ToString(dr["CARDPREMIUM"]);
                    items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(vCardNo, vCardNo + "|" + vCardPrmum));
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

