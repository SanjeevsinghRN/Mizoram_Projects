using System;
using System.Data;
using System.Web;

public class RoleAppLimitBAL
{
    #region PRIVATE FIELDS
    RoleAppLimitDAL DAL = null;
    #endregion

    #region PUBLIC METHODS

    public RoleAppLimitBAL()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    public void UpdateEntityAppRoleLmt(string entitytype, string role, string entitycode, int approvallimit, string flag)
    {
        try 
        {
            DAL=new RoleAppLimitDAL();
            DAL.UpdateEntityAppRoleLmt(entitytype,role,entitycode,approvallimit,flag);
        }
        catch(Exception ex)
        {
            throw (ex);
        }
        
    }

    public int GetApprovalLimit(string entitycode, string userrole, string entitytype)
    {
        int lmt = 0;
        try
        {
            DAL = new RoleAppLimitDAL();
            lmt=DAL.GetApprovalLimit(entitycode, userrole, entitytype);
            if (lmt > 0)
            {
                string cachkey = entitycode + "_" + userrole + "_limit";
                HttpRuntime.Cache.Insert(cachkey, lmt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
            }
            
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        return lmt;
    }

    public void FillRole(string entitytype)
    {
        DataTable dt = null;
        try
        {
            DAL = new RoleAppLimitDAL();
            dt = DAL.FillRole(entitytype);
            string cachkey = "UserRole" + entitytype;
            HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));

        }
        catch (Exception ex)
        {
            throw (ex);
        }     
    }

    public void CreateUserRoleCache()
    {
        DataTable dt = new DataTable();
        try
        {
            DAL = new RoleAppLimitDAL();
            dt = DAL.CreateUserRoleCache();
            string CacheKey = "MasterUserRoles";
            HttpRuntime.Cache.Insert(CacheKey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }
    #endregion
}
