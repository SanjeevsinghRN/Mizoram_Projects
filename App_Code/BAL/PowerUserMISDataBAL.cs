using System;
using System.Data;

/// <summary>
/// Summary description for PowerUserMISDataBAL
/// </summary>
public class PowerUserMISDataBAL
{
    #region PRIVATE FIELDS
    PowerUserMISDataDAL ObjPowerDAL = new PowerUserMISDataDAL();
    #endregion

    #region CONSTRUCTOR
    public PowerUserMISDataBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public DataTable BTNGenerateMIS(string Status, string EntityName, string EntityType, string Role, string Zone, string entitycode, string userRole)
    {
        
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt= ObjPowerDAL.BTNGenerateMIS(Status, EntityName, EntityType, Role, Zone, entitycode, userRole);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable GetUserRole(string entitytype, string entitycode, string userRole)
    {
        DataTable dt = new DataTable();
        try
        {
            dt = ObjPowerDAL.GetUserRole(entitytype, entitycode, userRole);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable FillGridView(string userRole, string entitycode)
    {
        DataTable dt = new DataTable();
        try
        {
            dt = ObjPowerDAL.FillGridView(userRole, entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    #endregion
}
