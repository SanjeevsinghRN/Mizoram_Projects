using System;
using System.Web;
using System.Collections;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.Data;
using System.Collections.Generic;


/// <summary>
/// Summary description for ZoneGroup
/// </summary>
[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
[System.Web.Script.Services.ScriptService]
public class ZoneGroup : System.Web.Services.WebService 
{
    ZoneGroupBAL objZoneGroupBAL = new ZoneGroupBAL();
    DataTable dt = new DataTable();
    public ZoneGroup () {

        //Uncomment the following line if using designed components 
        //InitializeComponent(); 
    }

    [WebMethod(EnableSession = true)]
    [System.Web.Script.Services.ScriptMethod]
    public string[] GetZoneGroup(string prefixText, int count, string contextKey)    
    {
        string Entitycode = contextKey;
        string Cachekey = Entitycode + "ZoneGroupMaster";
        if (HttpRuntime.Cache[Cachekey] == null)
        {
            objZoneGroupBAL.LoadZoneGroup(Entitycode);
        }
        dt = (DataTable)HttpRuntime.Cache[Cachekey];
        List<string> items = new List<string>(count); ;
        string na_msg = "ZoneGroup Not Available !!";
        try
        {
            if (dt.Rows.Count > 0)
            {
                int i = 0;
                DataTable newdt = new DataTable();
                newdt = dt.Clone();
                string strSearchkey = "ZONEGROUPNAME like '%" + prefixText.Trim() + "%'";
                string strSort = "ZONEGROUPNAME ASC";
                DataRow[] dr1 = dt.Select(strSearchkey, strSort);

                foreach (DataRow row in dr1)
                {
                    newdt.ImportRow(row);
                }
                if (newdt.Rows.Count > 0)
                {
                    foreach (DataRow dr in newdt.Rows)
                    {
                        //dr["Rate_GeneralWard"].ToString() + "|" + dr["Rate_SemiPvt"].ToString() + "|" + dr["Rate_Pvt"].ToString();
                        items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dr["ZONEGROUPNAME"].ToString(), dr["ZONEGROUPNAME"].ToString()  + "," + dr["ZONEGROUPID"].ToString()));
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

        }
        catch (Exception Ex)
        {
            Ex.ToString();
        }
        return items.ToArray();
    }
    
}

