using System;
using System.Data;
using System.Collections;

/// <summary>
/// Summary description for PowerUserMISBAL
/// </summary>
public class PowerUserMISBAL
{
    #region PRIVATE FIELDS
    PowerUserMISDAL objPowerUserMISDAL = null;
    #endregion

    #region CONSTRUCTOR
    public PowerUserMISBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    #region Datmis
    public DataTable FillGridView(string entitycode, string userRole)
    {
        DataTable globalDataTable = null;
        objPowerUserMISDAL = new PowerUserMISDAL();
        string cachekey = "";
        try
        {
            globalDataTable = new DataTable();
            globalDataTable = objPowerUserMISDAL.FillGridView(entitycode, userRole);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return globalDataTable;
    }

    public DataTable GeneratePowerUserMIS(string entitycode, string userRole, string entityname, string entitytype, string zone, string role, string status)
    {
        objPowerUserMISDAL = new PowerUserMISDAL();
        DataTable dt = new DataTable();
        string cachekey = "";
        try
        {
            dt = objPowerUserMISDAL.GeneratePowerUserMIS(entitycode, userRole, entityname, entitytype, zone, role, status);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }
    #endregion

    #region graficalmis
    public DataTable EntitywiseCreateChart(string entitycode, string userRole)
    {
        DataTable dt = new DataTable();
        objPowerUserMISDAL = new PowerUserMISDAL();
        try
        {
            dt = objPowerUserMISDAL.EntitywiseCreateChart(entitycode, userRole);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable CreateRolewiseChart(string entitycode, string userRole)
    {
        DataTable dt = new DataTable();
        objPowerUserMISDAL = new PowerUserMISDAL();
        try
        {
            dt = objPowerUserMISDAL.CreateRolewiseChart(entitycode, userRole);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable CreateGraphsEntitytypeUserWisePieCahrt(string entitycode, string userRole)
    {
        DataTable dt = new DataTable();
        objPowerUserMISDAL = new PowerUserMISDAL();
        try
        {
            dt = objPowerUserMISDAL.CreateGraphsEntitytypeUserWisePieCahrt(entitycode, userRole);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objPowerUserMISDAL = null;
        }
        return dt;
    }

    public DataTable CreateGraphsEntitytypeWisePieCahrt(string entitycode, string userRole)
    {
        DataTable dt = new DataTable();
        objPowerUserMISDAL = new PowerUserMISDAL();
        try
        {
            dt = objPowerUserMISDAL.CreateGraphsEntitytypeWisePieCahrt(entitycode, userRole);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objPowerUserMISDAL = null;
        }
        return dt;
    }

    public DataTable CreateGraphsEntityWiseActiveInactivePie(string entitycode, string userRole)
    {
        DataTable dt = new DataTable();
        objPowerUserMISDAL = new PowerUserMISDAL();
        try
        {
            dt = objPowerUserMISDAL.CreateGraphsEntityWiseActiveInactivePie(entitycode, userRole);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objPowerUserMISDAL = null;
        }
        return dt;
    }

    public DataTable CreateGraphsLocationWiseEntityPie(string entitycode, string userRole)
    {
        DataTable dt = new DataTable();
        objPowerUserMISDAL = new PowerUserMISDAL();
        try
        {
            dt = objPowerUserMISDAL.CreateGraphsLocationWiseEntityPie(entitycode, userRole);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objPowerUserMISDAL = null;
        }
        return dt;
    }

    public DataTable GenerateGraphactiveinactive(string entitycode, string userRole, string entitycode1)
    {
        DataTable dt = new DataTable();
        objPowerUserMISDAL = new PowerUserMISDAL();
        try
        {
            dt = objPowerUserMISDAL.GenerateGraphactiveinactive(entitycode, userRole, entitycode1);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable GenerateGraphHistroGram(string entitycode, string userRole, string entitytype, string location)
    {
        DataTable dt = new DataTable();
        objPowerUserMISDAL = new PowerUserMISDAL();
        try
        {
            dt = objPowerUserMISDAL.GenerateGraphHistroGram(entitycode, userRole, entitytype, location);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }
    #endregion
    #endregion
}
