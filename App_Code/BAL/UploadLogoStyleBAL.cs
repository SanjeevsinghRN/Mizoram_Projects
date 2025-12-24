using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Collections;

public class UploadLogoStyleBAL
{
    #region PRIVATE FIELDS
    UploadLogoStyleDAL ObjuploadDAL = new UploadLogoStyleDAL();
    #endregion

    #region CONSTRUCTOR
    public UploadLogoStyleBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    public void FillEntityLogoLocation()
    {
        DataTable globalDataTable = new DataTable();
        try
        {
            globalDataTable = ObjuploadDAL.FillEntityLogoLocation();
            string cachkey = "adword_logo";
            HttpRuntime.Cache.Insert(cachkey, globalDataTable, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (globalDataTable != null)
            {
                globalDataTable.Dispose();
            }
        }
    }

    public void BTNUpdate(Entity_LogoBO ObjLogoBO, string logoloc, Int64 StyleLan, Int64 InnerBanLan)
    {
        try
        {
            ObjuploadDAL.BTNUpdate(ObjLogoBO, logoloc, StyleLan, InnerBanLan);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public void GetEntityLogoAndStyle(string entitycode)
    {
        try
        {
            ArrayList alist = new ArrayList();
            string cachekey = entitycode + "LogoStyle";
            if (HttpRuntime.Cache[cachekey] == null)
            {
                alist = ObjuploadDAL.GetEntityLogoAndStyle(entitycode);
                HttpRuntime.Cache.Insert(cachekey, alist, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            }
            else
            {
                alist = (ArrayList)HttpRuntime.Cache[cachekey];
            }
            if (alist.Count >0)
            {
                HttpContext.Current.Session["logo"] = alist[0];
                HttpContext.Current.Session["style"] = alist[1];
                HttpContext.Current.Session["innerban"] = alist[2];
            }
            else
            {
                HttpContext.Current.Session["logo"] = "";
                HttpContext.Current.Session["style"] = "";
                HttpContext.Current.Session["innerban"] = "";
            }
        }
        catch (Exception ex)
        {
            HttpContext.Current.Session["logo"] = "";
            HttpContext.Current.Session["style"] = "";
            HttpContext.Current.Session["innerban"] = "";
           
        }
        
    }
    #endregion
}
