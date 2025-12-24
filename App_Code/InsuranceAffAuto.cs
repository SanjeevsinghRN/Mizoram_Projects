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
public class InsuranceAffAuto 
{
    DataTable dt = new DataTable();
    NewEntityBAL objNewEntityBAL = new NewEntityBAL();
    public InsuranceAffAuto () 
    {

    }


    [WebMethod(EnableSession = true)]
    [System.Web.Script.Services.ScriptMethod]
    public string[] GetInsurance(string prefixText, int count)
    {
        if (HttpContext.Current.Application["AllInsuranceCompany"] == null)
        {
            HttpContext.Current.Application["AllInsuranceCompany"] = objNewEntityBAL.GetALLInsuranceCompany();
        }
        DataTable dt = (DataTable)HttpContext.Current.Application["AllInsuranceCompany"];

        List<string> items = new List<string>(count);

        if (dt != null)
        {
            if (dt.Rows.Count > 0)
            {
                DataTable newdt = dt.Clone();
                string strSearchkey = "ENTITYNAME like '%" + prefixText + "%'";
                string strSort = "ENTITYNAME ASC";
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
                        items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dr["ENTITYNAME"].ToString(), Convert.ToString(dr["ENTITYNAME"]) + "|" + Convert.ToString(dr["ENTITYCODE"])));
                        i++;
                    }
                }
                else
                {
                    items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem("No Matching Insurance Company Exists !!", ""));
                }
            }
            else
            {
                items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem("No Matching Insurance Company Exists !!", ""));
            }
        }
        else
        {
            items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem("No Matching Insurance Company Exists !!", ""));
        }

        return items.ToArray();
    }
    
}

