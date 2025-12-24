using System;
using System.Data;
using System.Web;

public class ManageAffBAL
{
    #region PRIVATE FIELDS
    ManageAffDAL DAL = new ManageAffDAL();
    #endregion

    #region PUBLIC METHODS
    public ManageAffBAL()
    {
		
         //TODO: Add constructor logic here
		
    }

    public DataTable FillAffiliationGrid(string creatorid, string entitycode, string entitytype)
    {
        DataTable dt = null;
        try
        {
            DAL = new ManageAffDAL();
            dt = new DataTable();
            dt = DAL.FillAffiliationGrid(creatorid, entitycode, entitytype);
            if (dt!=null)
            {
                string cachkey = HttpContext.Current.Session.SessionID + "_ManageAff";
                HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public void UpdateManageAffEntityNames(string entitytype, DataTable table)
    {
        try
        {
            DAL = new ManageAffDAL();
            DAL.UpdateManageAffEntityNames(entitytype,table);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

    public void DeleteManageAffEntityNames(string entitytype, string entitycode, DataTable table)
    {
        try
        {
            DAL = new ManageAffDAL();
            DAL.DeleteManageAffEntityNames(entitytype, entitycode, table);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    
    }
   
    public DataTable CheckManageAffEntity(string entitytype, string entitycode)
    {
        DataTable dt = null;
        try
        {
            
            DAL = new ManageAffDAL();
            dt = new DataTable();
            dt=DAL.CheckManageAffEntity(entitytype,entitycode);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        return dt;
    }
    
    public void RefreshManageAffEntityNames(string entitytype, string entitycode)
    {
        try
        {

            DAL = new ManageAffDAL();
            DAL.RefreshManageAffEntityNames(entitytype, entitycode);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    
    }

    public DataTable GetEntityNames()
    {
        DataTable EntityDT = null;
        try
        {
            DAL = new ManageAffDAL();
            EntityDT = new DataTable();
            EntityDT = DAL.GetEntityNames();
            string cachkey = "_AllEntityNames";
            HttpRuntime.Cache.Insert(cachkey, EntityDT, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
           
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return EntityDT;
        
    }

    public DataTable GetEntityManageAff(string entitytype, string entitycode, string userRole)
    {
        DataTable EntityDT = null;
        try
        {
            DAL = new ManageAffDAL();
            EntityDT = new DataTable();
            EntityDT = DAL.GetEntityManageAff(entitytype,entitycode,userRole);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return EntityDT;
    }

    public DataTable GetAffiliatedHospDetails(string hospcode)
    {
        DataTable dt = null;
        DAL = new ManageAffDAL();
        try
        {
            dt = new DataTable();
            dt = DAL.GetAffiliatedHospDetails(hospcode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            DAL = null;
        }
        return dt;
    }

    public DataTable GetAllEntity()
    {
        DataTable EntityDT = null;
        try
        {
            DAL = new ManageAffDAL();
            EntityDT = new DataTable();
            EntityDT = DAL.GetAllEntity();
            string cachkey = "_AllEntityNames";
            HttpRuntime.Cache.Insert(cachkey, EntityDT, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));

        }
        catch (Exception ex)
        {
            throw ex;
        }
        return EntityDT;
    }




    public DataTable GetUserIdExpenditure(string userid)
    {
        DataTable EntityDT = null;
        try
        {
            DAL = new ManageAffDAL();
            EntityDT = new DataTable();
            EntityDT = DAL.GetUserIdExpenditure(userid);
            //string cachkey = "_AllEntityNames";
            //HttpRuntime.Cache.Insert(cachkey, EntityDT, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return EntityDT;

    }

    public DataTable FillExpenditureAffiliationGrid(string userid)
    {
        DataTable dt = null;
        try
        {
            DAL = new ManageAffDAL();
            dt = new DataTable();
            dt = DAL.FillExpenditureAffiliationGrid(userid);
            //if (dt != null)
            //{
            //    string cachkey = HttpContext.Current.Session.SessionID + "_ManageExpendiutureAff";
            //    HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
            //}
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable CheckManageExpenditureAff( string USERID)
    {
        DataTable dt = null;
        try
        {

            DAL = new ManageAffDAL();
            dt = new DataTable();
            dt = DAL.CheckManageExpenditureAff(USERID);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        return dt;
    }

    public void DeleteManageExpenditureAff(string USERID, DataTable table)
    {
        try
        {
            DAL = new ManageAffDAL();
            DAL.DeleteManageExpenditureAff(USERID, table);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }
    public void UpdateManageExpenditureAff(string USERID, DataTable table)
    {
        try
        {
            DAL = new ManageAffDAL();
            DAL.UpdateManageExpenditureAff(USERID, table);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }
    #endregion
}
