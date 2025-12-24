using System;
using System.Data;

public class UserLoginTrailBAL
{
    #region PRIVATE FIELDS
    UserLoginTrailDAL DAL=null;
    #endregion

    #region PUBLIC METHODS
    public UserLoginTrailBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }

    public DataTable GetLoginTrailInfo(string userid)
    {
        DataTable dt = null;
        try
        {
            DAL = new UserLoginTrailDAL();
            dt = DAL.GetLoginTrailInfo(userid);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        return dt;
    }
    #endregion
}
