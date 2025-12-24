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

[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
[System.Web.Script.Services.ScriptService]
public class UserIdAutoComplete 
{

    public UserIdAutoComplete () 
    {
      
    }
    [WebMethod(EnableSession = true)]
    [System.Web.Script.Services.ScriptMethod]
    public string[] GetUseID(string prefixText, int count,string contextKey)
    {        
        string payercode = contextKey;
        string cachkey = payercode + "_ALL_USERID";
        ZoneGroupBAL objZoneGroupBAL = new ZoneGroupBAL();
        if (HttpRuntime.Cache[cachkey] == null)
        {
            objZoneGroupBAL.CreateAllUserID_Cache(payercode);
        }
        DataTable dt = (DataTable)HttpRuntime.Cache[cachkey];

        List<string> items = new List<string>(count);

        if (dt != null)
        {
            if (dt.Rows.Count > 0)
            {
                if (Convert.ToString(dt.Rows[0].ItemArray.GetValue(0)).Equals("0"))
                {
                    dt.Rows.RemoveAt(0);
                }

                DataTable newdt = dt.Clone();
                string strSearchkey = "USERID like '%" + prefixText + "%'";
                string strSort = "USERID ASC";
                DataRow[] dr1 = dt.Select(strSearchkey, strSort);
                foreach (DataRow row in dr1)
                {
                    newdt.ImportRow(row);
                }

                int i = 0;
                if (newdt.Rows.Count > 0)
                {
                    foreach (DataRow dr in newdt.Rows)
                    {
                        items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(Convert.ToString(dr["USERID"]), Convert.ToString(dr["USERID"]) + "," + Convert.ToString(dr["USERID"])));
                        i++;
                    }
                }
                else
                {
                    items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem("No Matching UserID Exists !!", ""));
                }
            }
            else
            {
                items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem("No Matching UserID Exists !!", ""));
            }
        }
        else
        {
            items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem("No Matching UserID Exists !!", ""));
        }

        return items.ToArray();
    }
    
    [WebMethod(EnableSession = true)]
    [System.Web.Script.Services.ScriptMethod]
    public string[] GetAllUserID(string prefixText, int count, string contextKey)
    {
        string cachkey = "ALL_USERID";
        UserBAL objUserBAL = new UserBAL();
        if (HttpRuntime.Cache[cachkey] == null)
        {
            objUserBAL.CreateAllUserID_Cache();
        }
        DataTable dt = (DataTable)HttpRuntime.Cache[cachkey];

        List<string> items = new List<string>(count);

        if (dt != null)
        {
            if (dt.Rows.Count > 0)
            {
                if (Convert.ToString(dt.Rows[0].ItemArray.GetValue(0)).Equals("0"))
                {
                    dt.Rows.RemoveAt(0);
                }

                DataTable newdt = dt.Clone();
                string strSearchkey = "USERID like '%" + prefixText + "%'";
                string strSort = "USERID ASC";
                DataRow[] dr1 = dt.Select(strSearchkey, strSort);
                foreach (DataRow row in dr1)
                {
                    newdt.ImportRow(row);
                }

                int i = 0;
                if (newdt.Rows.Count > 0)
                {
                    foreach (DataRow dr in newdt.Rows)
                    {
                        items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(Convert.ToString(dr["USERID"]), Convert.ToString(dr["USERID"]) + "," + Convert.ToString(dr["USERID"])));
                        i++;
                    }
                }
                else
                {
                    items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem("No Matching UserID Exists !!", ""));
                }
            }
            else
            {
                items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem("No Matching UserID Exists !!", ""));
            }
        }
        else
        {
            items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem("No Matching UserID Exists !!", ""));
        }

        return items.ToArray();
    }
    
}

