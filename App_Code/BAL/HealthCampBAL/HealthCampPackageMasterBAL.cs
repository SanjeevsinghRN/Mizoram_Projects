using System;
using System.Data;
using System.Web;
/// <summary>
/// Summary description for HealthCampPackageMasterBAL
/// </summary>
public class HealthCampPackageMasterBAL
{
    #region PRIVATE FIELDS
    HealthCampPackageMasterDAL objHealthCampPackageMasterDAL = null;
    #endregion

    #region CONSTRUCTOR
    public HealthCampPackageMasterBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public DataTable SearchDetails(string entitycode, string srchstr)
    {
        DataTable dt = null;
        objHealthCampPackageMasterDAL = new HealthCampPackageMasterDAL();
        try
        {
            dt = new DataTable();
            dt = objHealthCampPackageMasterDAL.SearchDetails(entitycode, srchstr);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objHealthCampPackageMasterDAL = null;
        }
        return dt;
    }

    public DataTable getSpecialities()
    {
        DataTable dt = null;
        objHealthCampPackageMasterDAL = new HealthCampPackageMasterDAL();
        try
        {
            dt = new DataTable();
            dt = objHealthCampPackageMasterDAL.getSpecialities();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objHealthCampPackageMasterDAL = null;
        }
        return dt;
    }
    #endregion
}
