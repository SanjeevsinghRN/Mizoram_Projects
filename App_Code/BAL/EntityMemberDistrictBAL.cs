using System;
using System.Data;
using System.Web;

public class EntityMemberDistrictBAL
{
    #region CONSTRUCTOR
    public EntityMemberDistrictBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PRIVATE FIELDS
    EntityMemberDistrictDAL DAL = null;
    #endregion

    #region PUBLIC METHODS
    public void GetPayerDistrict(string entitycode)
    {
        DataTable dt = null;
        DataTable dt1 = null;
        string cachekey = "";
        try
        {
            DAL = new EntityMemberDistrictDAL();
            dt1 = new DataTable();
            dt = DAL.GetPayerDistrict(entitycode);
            cachekey = entitycode + "EnablePayerDistrict";
            if (dt.Rows.Count > 0)
            {
                HttpRuntime.Cache.Insert(cachekey, "Y", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
                dt1 = DAL.GetEntityDistrict(entitycode);
                cachekey = "EntityDistrict_" + entitycode;
                HttpRuntime.Cache.Insert(cachekey, dt1, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
            }
            else
            {
                HttpRuntime.Cache.Insert(cachekey, "N", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (DAL != null) DAL = null;
            if (dt != null)
            {
                dt.Dispose();
            }
            if (dt1 != null)
            {
                dt1.Dispose();
            }
        }
    }


    public void FillDistrict(string userRole)
    {

        DataTable dt = null;
        try
        {
            DAL = new EntityMemberDistrictDAL();
            dt = new DataTable();
            dt = DAL.FillDistrict(userRole);
            string Cachekey = "EntityDistrict_" + HttpContext.Current.Session.SessionID;
            HttpRuntime.Cache.Insert(Cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (DAL != null) DAL = null;
        }
    }

    public void UpdateInsertEntityMemberDistrict(string district, string entitycode, bool flag)
    {
        try
        {
            DAL = new EntityMemberDistrictDAL();
            DAL.UpdateInsertEntityMemberDistrict(district, entitycode, flag);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (DAL != null) DAL = null;
        }
    }

    public DataTable GetEntityDistrict(string entitycode)
    {

        DataTable Gdt = null;
        try
        {
            DAL = new EntityMemberDistrictDAL();
            Gdt = new DataTable();
            string Cachekey = "EntityDistrict_" + entitycode;

            //if (HttpRuntime.Cache[Cachekey] == null)
            //{
            Gdt = DAL.GetEntityDistrict(entitycode);
            HttpRuntime.Cache.Insert(Cachekey, Gdt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            //}
            //else
            //{
            Gdt = (DataTable)HttpRuntime.Cache[Cachekey];
            //}

        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (DAL != null) DAL = null;
        }
        return Gdt;
    }

    public void DeleteEntityMemberDistrict(string district, string entitycode, string flag)
    {
        try
        {
            DAL = new EntityMemberDistrictDAL();
            DAL.DeleteEntityMemberDistrict(district, entitycode, flag);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (DAL != null) DAL = null;
        }
    }

    public string GetCountryAffEntityCode(string entitycode)
    {
        string country = "";
        try
        {
            DAL = new EntityMemberDistrictDAL();
            country = DAL.GetCountryAffEntityCode(entitycode);
            string cachkey = "PPNTDSMASTER_" + HttpContext.Current.Session.SessionID;
            HttpRuntime.Cache.Insert(cachkey, country, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        return country;
    }
    public DataTable GetCountry(string entitycode)
    {
        DataTable Dt = null;
        DAL = new EntityMemberDistrictDAL();
        try
        {
            Dt = new DataTable();
            Dt = DAL.GetCountry(entitycode);
            string cachkey = "PPNTDSMASTER_" + HttpContext.Current.Session.SessionID;
            HttpRuntime.Cache.Insert(cachkey, Dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            DAL = null;
        }
        return Dt;
    }


    public void GetPayerLGDDistrict(string entitycode)
    {
        DataTable dt = null;
        DataTable dt1 = null;
        string cachekey = "";
        try
        {
            DAL = new EntityMemberDistrictDAL();
            dt1 = new DataTable();
            dt = DAL.GetPayerLGDDistrict(entitycode);
            cachekey = entitycode + "EnablePayerLGDDistrict";
            if (dt.Rows.Count > 0)
            {
                HttpRuntime.Cache.Insert(cachekey, "Y", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
                dt1 = DAL.GetEntityLGDDistrict(entitycode);
                cachekey = "EntityLGDDistrict_" + entitycode;
                HttpRuntime.Cache.Insert(cachekey, dt1, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
            }
            else
            {
                HttpRuntime.Cache.Insert(cachekey, "N", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (DAL != null) DAL = null;
            if (dt != null)
            {
                dt.Dispose();
            }
            if (dt1 != null)
            {
                dt1.Dispose();
            }
        }
    }
    #endregion
}
