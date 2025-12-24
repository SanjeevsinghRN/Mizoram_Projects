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

/// <summary>
/// Summary description for PackageItemAuto
/// </summary>
[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
public class PackageItemAuto : System.Web.Services.WebService 
{
    public PackageItemAuto () 
    {
        //Uncomment the following line if using designed components 
        //InitializeComponent(); 
    }

    [WebMethod(EnableSession = true)]
    [System.Web.Script.Services.ScriptMethod]
    public string[] GetPackageItem(string prefixText, int count)
   {
       string entitycode = Convert.ToString(Session["entitycode"]); 
        HealthCampPackageNewBAL pkgBAL = new HealthCampPackageNewBAL();
        DataTable dt = new DataTable();
        try
        {
            string cachkey = "HCCampPackagesItem" + entitycode;
            if (HttpRuntime.Cache[cachkey] == null)
            {
                dt = pkgBAL.GetAllPackageItem(entitycode);
            }
            dt = (DataTable)HttpRuntime.Cache[cachkey];
            int i = 0;
            DataTable newdt = new DataTable();
            newdt = dt.Clone();
            string strSearchkey = "PACKAGE_ITEM like '%" + prefixText + "%'";
            string strSort = "PACKAGE_ITEM ASC";
            DataRow[] dr1 = dt.Select(strSearchkey, strSort);
            foreach (DataRow row in dr1)
            {
                newdt.ImportRow(row);
            }
            List<string> items = new List<string>(count);
            foreach (DataRow dr in newdt.Rows)
            {
                // cptcodes,groups
                items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dr["PACKAGE_ITEM"].ToString(), dr["PACKAGE_ITEM_ID"].ToString()));
                //  
                i++;
            }
            if (items.Count < 1)
            {
                items.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem("Invalid Package Item !!", ""));
            }
            return items.ToArray();
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
}

