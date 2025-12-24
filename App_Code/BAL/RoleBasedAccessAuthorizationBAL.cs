using System;
using System.Data;
using System.Web;

/// <summary>
/// Summary description for RoleBasedAccessAuthorizationBAL
/// </summary>
public class RoleBasedAccessAuthorizationBAL
{
    #region PRIVATE FIELDS
    RoleBasedAccessAuthorizationDAL ObjauthDAL = new RoleBasedAccessAuthorizationDAL(); 
    #endregion

    #region CONSTRUCTOR
    public RoleBasedAccessAuthorizationBAL()
	{
		//
		// TODO: Add constructor logic here
		//
	}
     #endregion

    #region PUBLIC METHODS
    public void CreateRBAuthorizationCache()
    {
        DataTable dt = new DataTable();
        try
        {
            dt = ObjauthDAL.CreateRBAuthorizationCache();
            string CacheKey = "HSPPN_RoleBasedAuthorization";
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

    public void InsertUpdateRBAuthorization(MasterFomAuthorizationBO ObjFromAuthBO, string MUserRole, string VAuthId, string BtnText)
    {
        try
        {
            ObjauthDAL.InsertUpdateRBAuthorization(ObjFromAuthBO, MUserRole, VAuthId, BtnText); 
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    #endregion
}
