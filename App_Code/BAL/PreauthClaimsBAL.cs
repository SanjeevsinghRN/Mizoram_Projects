using System;
using System.Data;
using System.Web;

/// <summary>
/// Summary description for PreauthClaimsBAL
/// </summary>
public class PreauthClaimsBAL
{
    #region PRIVATE FIELDS

    PreauthClaimsDAL objPreauthClaimsDAL = null;

    #endregion

    #region PUBLIC METHODS

    public PreauthClaimsBAL()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    public void PreauthClaimLockCache(string entitycode)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            objPreauthClaimsDAL = new PreauthClaimsDAL();
            dt = objPreauthClaimsDAL.PreauthClaimLockCache(entitycode);
            string cachkey = entitycode + "PrauthClaimLock";
            HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    #endregion PUBLIC METHODS
}
