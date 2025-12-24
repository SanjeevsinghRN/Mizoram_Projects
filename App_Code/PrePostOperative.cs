using System;
using System.Web;
using System.Collections;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.Data;
using System.Collections.Generic;


/// <summary>
/// Summary description for PrePostOperative
/// </summary>
[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
[System.Web.Script.Services.ScriptService]
public class PrePostOperative : System.Web.Services.WebService {

    PackageInvestigationMapBAL pkgBAL = new PackageInvestigationMapBAL();
    DataTable dt = new DataTable();
  
    public PrePostOperative () 
    {

        //Uncomment the following line if using designed components 
        //InitializeComponent(); 
    }

    [WebMethod(EnableSession = true)]
    [System.Web.Script.Services.ScriptMethod]
    public string[] GetPrePostOPDetails(string prefixText, int count, string contextKey)
    {
        string Entitycode = contextKey;
        string Cachekey = Entitycode + "PrePostOp";
        if (HttpRuntime.Cache[Cachekey] == null)
        {
            pkgBAL.GetPrePostOPDetails(Entitycode);
        }
        dt = (DataTable)HttpRuntime.Cache[Cachekey];
        List<string> items = new List<string>(count); ;
        string na_msg = "Invalid Name !!";
        try
        {
            if (dt.Rows.Count > 0)
            {
                int i = 0;
                DataTable newdt = new DataTable();
                newdt = dt.Clone();
                string strSearchkey = "DCTESTNAME like '%" + prefixText.Trim() + "%'";
                string strSort = "DCTESTNAME ASC";
                DataRow[] dr1 = dt.Select(strSearchkey, strSort);

                foreach (DataRow row in dr1)
                {
                    newdt.ImportRow(row);
                }
                if (newdt.Rows.Count > 0)
                {
                    foreach (DataRow dr in newdt.Rows)
                    {
                        items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dr["DCTESTNAME"].ToString(), dr["DCTESTNAME"].ToString()));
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

