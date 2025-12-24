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
public class DiagnosticCenterAutoComplete 
{
    NewEntityBAL objEntityBAL = new NewEntityBAL();
    public DiagnosticCenterAutoComplete() 
    {
        
    }
    [WebMethod(EnableSession = true)]
    [System.Web.Script.Services.ScriptMethod]
    public string[] GetCompletionListDiagnosticCenter(string prefixText, int count, string contextKey)
    {
        DataTable newdt = new DataTable();
        DataTable dt = new DataTable();
        List<string> items = null;
        string entitycode = contextKey;
        try
        {
            //if (HttpContext.Current.Application["AllHospitals"] == null)
            //{
                dt = objEntityBAL.GetDiagnosticCenterDetails(entitycode);
                //HttpContext.Current.Application["AllHospitals"] = dt;
            //}
            //else
            //{
            //    dt = (DataTable)HttpContext.Current.Application["AllHospitals"];
            //}
            int i = 0;
            newdt = dt.Clone();
            string strSearchkey = "DCLABNAME LIKE '" + prefixText + "%'";
            string strSort = "DCLABNAME ASC";

            DataRow[] dr1 = dt.Select(strSearchkey, strSort);

            foreach (DataRow row in dr1)
            {
                newdt.ImportRow(row);
            }
            items = new List<string>(count);
            if (newdt.Rows.Count > 0)
            {
                foreach (DataRow dr in newdt.Rows)
                {

                    //items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dr["DCLABNAME"].ToString(), dr["DCCODE"].ToString()));  // based on OP_AFFILIATION table
                    items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dr["DCLABNAME"].ToString(), dr["HOSPCODE"].ToString()));   // based on AFFILIATION table
                    i++;
                }
            }
            else
            {
                items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem("This Diagnostic Center is not avialable !!", ""));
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

