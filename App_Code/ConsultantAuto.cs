using System;
using System.Web;
using System.Collections;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.Data;
using System.Collections.Generic;


/// <summary>
/// Summary description for ConsultantAuto
/// </summary>
[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
[System.Web.Script.Services.ScriptService]
public class ConsultantAuto : System.Web.Services.WebService 
{

    DataTable dt = new DataTable();
    HCScheduleNewBAL objHCScheduleNewBAL = null;
    public ConsultantAuto () 
    {
       
    }
    [WebMethod(EnableSession = true)]
    [System.Web.Script.Services.ScriptMethod]
    public string[] GetCampDoctor(string prefixText, int count,string contextKey) 
    {
        string entitycode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        objHCScheduleNewBAL = new HCScheduleNewBAL();
        string provoidercode = contextKey;
        string cachkey = "HCCampDoc_" + entitycode;
        if (HttpRuntime.Cache[cachkey] == null)
        {
            objHCScheduleNewBAL.GetHCDoc(entitycode,provoidercode);
        }
        dt = (DataTable)HttpRuntime.Cache[cachkey];
        List<string> items = new List<string>(count); ;
        string na_msg = "Doctor Not Available !!";
        try
        {
            if (dt.Rows.Count > 0)
            {
                int i = 0;
                DataTable newdt = new DataTable();
                newdt = dt.Clone();
                string strSearchkey = "DOCNAME like '%" + prefixText.Trim() + "%'";
                string strSort = "DOCNAME ASC";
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
                        items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dr["DOCNAME"].ToString(), dr["DOCNAME"].ToString() + ',' + dr["FIELDDOCID"].ToString()+","+ dr["MOBILE"].ToString()));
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

