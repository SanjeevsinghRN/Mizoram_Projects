using System;
using System.Web;
using System.Collections;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.Data;
using System.Collections.Generic;


/// <summary>
/// Summary description for HealthCampPackage
/// </summary>
[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
[System.Web.Script.Services.ScriptService]
public class HealthCampPackage : System.Web.Services.WebService 
{
    DataTable dt = new DataTable();
    HealthCampPackageNewBAL objHealthCampPackageNewBAL = new HealthCampPackageNewBAL();
    public HealthCampPackage () 
    {

       
    }

    [WebMethod(EnableSession = true)]
    [System.Web.Script.Services.ScriptMethod]
    public string[] GetHCPackage(string prefixText, int count, string contextKey)
    {
            string entitycode= Convert.ToString(Session["entitycode"]); 
            string str = contextKey.ToString();
            string cachkey = "HCCampPackages" + entitycode;
            if (HttpRuntime.Cache[cachkey] == null)
            {
                objHealthCampPackageNewBAL.GetHCPackages(str, entitycode);
            }
            dt = (DataTable)HttpRuntime.Cache[cachkey];
            List<string> items = new List<string>(count); ;
            string na_msg = "Package Not Available !!";
            try
            {
                if (dt.Rows.Count > 0)
                {
                    int i = 0;
                    DataTable newdt = new DataTable();
                    newdt = dt.Clone();
                    string strSearchkey = "PACKAGE_NAME like '%" + prefixText.Trim() + "%'";
                    string strSort = "PACKAGE_NAME ASC";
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
                            items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dr["PACKAGE_NAME"].ToString() , dr["PACKAGE_NAME"].ToString() + ',' +dr["PACKAGE_ID"].ToString()));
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

