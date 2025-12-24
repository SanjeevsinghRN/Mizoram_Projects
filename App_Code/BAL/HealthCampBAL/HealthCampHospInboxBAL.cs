using System;
using System.Data;
/// <summary>
/// Summary description for HealthCampHospInboxBAL
/// </summary>
public class HealthCampHospInboxBAL
{
    #region CONSTRUCTOR
    public HealthCampHospInboxBAL()
	{
		//
		// TODO: Add constructor logic here
		//
	}

      #endregion

    #region PUBLIC METHODS
    public DataTable SearchDetails(HCScheduleBO objHCScheduleBO, string srchStr, string type, string entitycode)
    {
        HealthCampHospInboxDAL objHealthCampHospInboxDAL = new HealthCampHospInboxDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objHealthCampHospInboxDAL.SearchDetails(objHCScheduleBO, srchStr, type, entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objHealthCampHospInboxDAL = null;
        }
        return dt;
    }
    #endregion
}
