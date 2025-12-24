using System;
using System.Data;
using System.Collections;
using System.Web;

/// <summary>
/// Summary description for ZoneBAL
/// </summary>
public class ZoneBAL
{
    #region PRIVATE FIELDS
    ZoneDAL ObjZonDal = new ZoneDAL();
    #endregion

    #region CONSTRUCTOR
    public ZoneBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC MOTHODS
    public DataTable Fillzonedetails(Aff_ZoneBO objZoneBo)
    {
        DataTable dt = new DataTable();

        try
        {
            dt = ObjZonDal.Fillzonedetails(objZoneBo);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public void SaveZone(Aff_ZoneBO objZoneBo)
    {

        try
        {
            ObjZonDal.SaveZone(objZoneBo);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public void DeleteZone(Aff_ZoneBO objZoneBo)
    {
        ZoneDAL zDAL = new ZoneDAL();
        try
        {
            ObjZonDal.DeleteZone(objZoneBo);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public void GetAffZone()
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjZonDal.GetAffZone();
            string cachekey = "AffZone";
            HttpRuntime.Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (dt != null) 
            dt.Dispose();
        }
    }

    public DataTable GetTPAZone()
    {
        DataTable branchdt = null;
        try
        {
            branchdt = new DataTable();
            branchdt = ObjZonDal.GetTPAZone();
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        return branchdt;
    }
    #endregion
}
    