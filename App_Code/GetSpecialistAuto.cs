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
[System.Web.Script.Services.ScriptService]
public class GetSpecialistAuto 
{
    DataTable dt = new DataTable();
    HospitalEmpanelmentMasterBAL objHospitalEmpanelmentMasterBAL = new HospitalEmpanelmentMasterBAL();
    public GetSpecialistAuto () 
    {
        
    }

    [WebMethod(EnableSession = true)]
    [System.Web.Script.Services.ScriptMethod]
    public string[] GetSpecialist(string prefixText, int count)
    {
        string cachkey = "Specialist" + HttpContext.Current.Session.SessionID;
        string sessionkey = "RefHospCode" + HttpContext.Current.Session.SessionID;
        string entitycode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        string payercode = Convert.ToString(HttpContext.Current.Session["HealthCampNewattendee"]);
        string hospcode = Convert.ToString(HttpContext.Current.Session[sessionkey]);
        if (HttpRuntime.Cache[cachkey] == null)
        {
            objHospitalEmpanelmentMasterBAL.GetSpecialist(payercode,hospcode);
        }
        dt = (DataTable)HttpRuntime.Cache[cachkey];

        int i = 0;
        DataTable newdt = new DataTable();
        newdt = dt.Clone();
        string strSearchkey = "SPECIALIST_NAME like '%" + prefixText.Trim() + "%'";
        string strSort = "SPECIALIST_NAME ASC";
        DataRow[] dr1 = dt.Select(strSearchkey, strSort);
        foreach (DataRow row in dr1)
        {
            newdt.ImportRow(row);
        }
        List<string> items = new List<string>(count);
        foreach (DataRow dr in newdt.Rows)
        {
            items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dr["SPECIALIST_NAME"].ToString(), dr["SPECIALIST_ID"].ToString()));
            i++;
        }
        return items.ToArray();
    }
    
}

