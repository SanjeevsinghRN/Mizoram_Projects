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
public class HospitalAutoComplete 
{
    NewEntityBAL objEntityBAL = new NewEntityBAL();
     public HospitalAutoComplete()
    {
        //try
        //{
        //    if (HttpContext.Current.Application["AllHospitals"] == null)
        //    {
        //        dt = Helper.GetALLHospitals();
        //        HttpContext.Current.Application["AllHospitals"] = dt;
        //    }
        //    else
        //    {
        //        dt = (DataTable)HttpContext.Current.Application["AllHospitals"];
        //    }
        //}
        //catch (Exception ex)
        //{
        //    throw ex;
        //}
        //finally
        //{

        //}
    }
    [WebMethod]
    [System.Web.Script.Services.ScriptMethod]
    public string[] GetCompletionListHospital(string prefixText, int count)
    {

        DataTable newdt = new DataTable();
        DataTable dt = new DataTable();
        List<string> items = null;
        try
        {
            if (HttpContext.Current.Application["AllHospitals"] == null)
            {
                dt = objEntityBAL.GetALLHospitals();
                HttpContext.Current.Application["AllHospitals"] = dt;
            }
            else
            {
                dt = (DataTable)HttpContext.Current.Application["AllHospitals"];
            }
            int i = 0;
            newdt = dt.Clone();
            string strSearchkey = "ENTITYNAME LIKE '" + prefixText + "%'";
            string strSort = "ENTITYNAME ASC";

            DataRow[] dr1 = dt.Select(strSearchkey, strSort);

            foreach (DataRow row in dr1)
            {
                newdt.ImportRow(row);
            }
            items = new List<string>(count);
            foreach (DataRow dr in newdt.Rows)
            {

                items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dr["ENTITYNAME"].ToString(), dr["ENTITYCODE"].ToString()));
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

