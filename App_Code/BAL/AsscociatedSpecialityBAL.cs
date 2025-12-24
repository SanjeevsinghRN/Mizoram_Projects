using System;
using System.Data;
using System.Web;

/// <summary>
/// Summary description for AsscociatedSpeciality
/// </summary>
public class AsscociatedSpecialityBAL
{
    #region PRIVATE FIELDS
    AsscociatedSpecialityDAL ObjSplDAL = new AsscociatedSpecialityDAL();
    #endregion

    #region CONSTRUCTOR
    public AsscociatedSpecialityBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public string UpdateSpeciality(string NewAff, string IsData, string[] EntityCode)
    {
        string state = "";
        try
        {
           state = ObjSplDAL.UpdateSpeciality(NewAff, IsData, EntityCode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return state;
    }

    public DataTable FillProvSpeciality(string speciality)
    {
        DataTable dt = new DataTable();
        try
        {
            dt = ObjSplDAL.FillProvSpeciality(speciality);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt; 
    }

    public string GetSpeciality(string[] EntityCode)
    {
        string speciality = "";
        try
        {
            speciality = ObjSplDAL.GetSpeciality(EntityCode); 
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return speciality;
    }

    public DataTable FIllRemSpeciality(string speciality)
    {
        DataTable dt = new DataTable();
        try
        {
           dt=ObjSplDAL.FIllRemSpeciality(speciality);
           
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public void GetAllAffSpeciality()
    {
        DataTable dt = new DataTable();
        try
        {
          dt= ObjSplDAL.GetAllAffSpeciality();
          string cachekey = "AllAffSpeciality";
          if (dt.Rows.Count > 0)
          {
              HttpRuntime.Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
          }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if(dt!=null)
            {
                dt.Dispose();
            }
        }
    }

    public void GetAssocSpeciality(string entitycode, string Spec)
    {
        DataTable spDt = new DataTable();
        try
        {
            string cachekey = entitycode + "_AffDept";

            if (HttpRuntime.Cache[cachekey] == null)
            {
                spDt = ObjSplDAL.GetAssocSpeciality(entitycode, Spec);
                HttpRuntime.Cache.Insert(cachekey, spDt, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
            }
            else
            {
                spDt = (DataTable) HttpRuntime.Cache[cachekey];
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (spDt != null)
            {
                spDt.Dispose();
            }
        }
    }
    #endregion
}
