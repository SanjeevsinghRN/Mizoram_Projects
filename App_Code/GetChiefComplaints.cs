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
public class GetChiefComplaints
{
    DataTable dt = new DataTable();
    HCChiefComplaintMasterBAL HCCCBAL = new HCChiefComplaintMasterBAL();
    public GetChiefComplaints()
    {       

    }
    [WebMethod (EnableSession=true)]
    [System.Web.Script.Services.ScriptMethod]
    public string[] GetCC(string prefixText, int count)
    {
        string cachkey = "ChiefComplaint"+HttpContext.Current.Session.SessionID;
        string entitycode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
        string payercode = Convert.ToString(HttpContext.Current.Session["HealthCampNewattendee"]);
        if (HttpRuntime.Cache[cachkey] == null)
        {
            HCCCBAL.GetChiefComplaintsAuto(payercode);
        }
        dt = (DataTable)HttpRuntime.Cache[cachkey];

        int i = 0;
        DataTable newdt = new DataTable();
        newdt = dt.Clone();       
        string strSearchkey = "CHIEF_COMPLAINT like '%" + prefixText.Trim() + "%'";   
        string strSort = "CHIEF_COMPLAINT ASC";        
        DataRow[] dr1 = dt.Select(strSearchkey, strSort);        
        foreach (DataRow row in dr1)
        {
            newdt.ImportRow(row);
        }
        List<string> items = new List<string>(count);
        foreach (DataRow dr in newdt.Rows)
        {
            items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dr["CHIEF_COMPLAINT"].ToString(), dr["CHIEF_COMPLAINT_MASTER_ID"].ToString()));
            i++;
        }
        return items.ToArray();
    }


}

