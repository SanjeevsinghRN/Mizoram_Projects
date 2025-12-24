using System;
using System.Data;
using System.Web;

/// <summary>
/// Summary description for PhArticleType
/// </summary>
public class PhArticleTypeBAL
{
    #region PRIVATE FIELDS
    PhArticleTypeDAL ObjArticleDAL = new PhArticleTypeDAL();
    #endregion

    #region CONSTRUCTOR
    public PhArticleTypeBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    public void SaveArtical(string EntryBy, string ArticleI, string QuantityI)
    {
        try
        {
            ObjArticleDAL.SaveArtical(EntryBy, ArticleI, QuantityI);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public void CreatePharmacyArticleTypeCache()
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjArticleDAL.CreatePharmacyArticleTypeCache();
            string CacheKey = "PharmacyArticleType";
            HttpRuntime.Cache.Insert(CacheKey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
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
        }
    }

    public void DeleteArtical(string ArticleD)
    {
        try
        {
            ObjArticleDAL.DeleteArtical(ArticleD);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public bool ExistsData(string ArticleI)
    {
        bool Artical = true;
       try
       {
           Artical = ObjArticleDAL.ExistsData(ArticleI);
       }
        catch(Exception ex)
        {
            throw ex;
        }
        return Artical;
    }
    #endregion
}
