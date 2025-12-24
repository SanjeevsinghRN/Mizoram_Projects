using System;
using System.Data;
using System.Web;

public class ManageEntityBAL
{
    #region PRIVATE FIELD
    ManageEntityDAL DAL = null;
    #endregion

    #region PUBLIC METHODS
    public ManageEntityBAL()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    public void FillEntitydetails(string Textsearch, string entitycode, string userRole)
    {
       DataTable dt = null;
       try
       {
           DAL = new ManageEntityDAL();
           dt = DAL.FillEntitydetails(Textsearch,entitycode,userRole);
           string cachkey = HttpContext.Current.Session.SessionID + "_PowerEntityIbx";//Super User Inbox
           HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
       }
       catch (Exception ex)
       {
           throw ex;
       }
       finally
       {
           if (DAL != null) DAL=null;
           
       }

   }
    #endregion
}
