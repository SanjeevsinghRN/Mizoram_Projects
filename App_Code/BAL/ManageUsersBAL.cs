using System;
using System.Data;
using System.Web;

public class ManageUsersBAL
{
	
    #region PRIVATE FIELD
    ManageUsersDAL DAL = null;
    #endregion

    #region PUBLIC METHODS
    public ManageUsersBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public DataTable FillUserDetails(string Textsearch, string entitycode, string userRole)
    {
       DataTable dt = null;
       try
       {
           DAL = new ManageUsersDAL();
           dt = DAL.FillUserDetails(Textsearch, entitycode, userRole);
           string cachkey = HttpContext.Current.Session.SessionID + "_HSPOWERuserinbox";//Super User Inbox
           HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
       }
       catch (Exception ex)
       {
           throw ex;
       }
       return dt;
   }

    public void FilladminGridView(string entitycode, string userrole, string searchkey)
    {
        DataTable dt = null;
        try
        {
            DAL = new ManageUsersDAL();
            dt = DAL.FilladminGridView(entitycode, userrole, searchkey);
            string cachkey = HttpContext.Current.Session.SessionID + "_HSPOWERadmininbox";//Super User Inbox
            HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    #endregion
}
