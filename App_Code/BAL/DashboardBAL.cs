using System;
using System.Data;
using System.Web;

public class DashboardBAL
{  
    #region PRIVATE FIELDS
    DashboardDAL objDashboardDAL = null;
    #endregion

    #region PUBLIC METHODS
    /********CONSTRUCTOR********/
    public DashboardBAL()
	{
		
	}
    /**********End*************/

    /********Preauth************/
    public DataTable getPreauth()
    {
        DataTable ds = new DataTable();
        try
        {
            objDashboardDAL = new DashboardDAL();
            ds = objDashboardDAL.getPreauth();
            
        }
        catch(Exception ex)
        {
            throw ex;
        }
        return ds;
    }

    public DataTable getPreauthAgeWise(string ageFlag)
    {
        DataTable ds = new DataTable();
        try
        {
            objDashboardDAL = new DashboardDAL();
            ds = objDashboardDAL.getPreauthAgeWise(ageFlag);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return ds;

    }

    public DataTable getPreauthGenderWise()
    {
        DataTable ds = new DataTable();
        try
        {
            objDashboardDAL = new DashboardDAL();
            ds = objDashboardDAL.getPreauthGenderWise();
            
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return ds;
    }

    public DataTable getPreauthDistrictWise(string district)
    {
        DataTable ds = new DataTable();
        try
        {
            objDashboardDAL = new DashboardDAL();
            ds = objDashboardDAL.getPreauthDistrictWise(district);
            
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return ds;
    }
    /**********End*************/

    /********Claims************/
    public DataTable getClaims()
    {
        DataTable ds = new DataTable();
        try
        {
            objDashboardDAL = new DashboardDAL();
            ds = objDashboardDAL.getClaims();
            
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return ds;
    }

    public DataTable getClaimsAgeWise(string ageFlag)
    {
        DataTable ds = new DataTable();
        try
        {
            objDashboardDAL = new DashboardDAL();
            ds = objDashboardDAL.getClaimsAgeWise(ageFlag);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return ds;

    }

    public DataTable getClaimsGenderWise()
    {
        DataTable ds = new DataTable();
        try
        {
            objDashboardDAL = new DashboardDAL();
            ds = objDashboardDAL.getClaimsGenderWise();

        }
        catch (Exception ex)
        {
            throw ex;
        }
        return ds;
    }

    public DataTable getClaimsDistrictWise(string district)
    {
        DataTable ds = new DataTable();
        try
        {
            objDashboardDAL = new DashboardDAL();
            ds = objDashboardDAL.getClaimsDistrictWise(district);

        }
        catch (Exception ex)
        {
            throw ex;
        }
        return ds;
    }
    /**********End*************/

    /*********e-Payment************/

    public DataTable getCancelled()
    {
        DataTable ds = new DataTable();
        try
        {
            objDashboardDAL = new DashboardDAL();
            ds = objDashboardDAL.getCancelled();
            
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return ds;
    }

    public DataTable getPaid()
    {
        DataTable ds = new DataTable();
        try
        {
            objDashboardDAL = new DashboardDAL();
            ds = objDashboardDAL.getPaid();

        }
        catch (Exception ex)
        {
            throw ex;
        }
        return ds;
    }

    public DataTable getUnPaid()
    {
        DataTable ds = new DataTable();
        try
        {
            objDashboardDAL = new DashboardDAL();
            ds = objDashboardDAL.getUnPaid();

        }
        catch (Exception ex)
        {
            throw ex;
        }
        return ds;
    }

    /**********End*************/
    #endregion


    public DataTable getEmpMis_PrauthStatus()
    {
        DataTable dt = new DataTable();
        try
        {
            objDashboardDAL = new DashboardDAL();
            dt = objDashboardDAL.getEmpMis_PrauthStatus();

        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable getEmpMis_ClaimsStatus()
    {
        DataTable dt = new DataTable();
        try
        {
            objDashboardDAL = new DashboardDAL();
            dt = objDashboardDAL.getEmpMis_ClaimsStatus();

        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable getEmpMis_Zone_Preauth(string zone)
    {
        DataTable dt = new DataTable();
        try
        {
            objDashboardDAL = new DashboardDAL();
            dt = objDashboardDAL.getEmpMis_Zone_Preauth(zone);

        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable getEmpMis_Zone_Claims(string zone)
    {
        DataTable dt = new DataTable();
        try
        {
            objDashboardDAL = new DashboardDAL();
            dt = objDashboardDAL.getEmpMis_Zone_Claims(zone);

        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }


    public DataTable getEmpMis_Gender_Preauth(string gender)
    {
        DataTable dt = new DataTable();
        try
        {
            objDashboardDAL = new DashboardDAL();
            dt = objDashboardDAL.getEmpMis_Gender_Preauth(gender);

        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable getEmpMis_Gender_Claims(string gender)
    {
        DataTable dt = new DataTable();
        try
        {
            objDashboardDAL = new DashboardDAL();
            dt = objDashboardDAL.getEmpMis_Gender_Claims(gender);

        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable getEmpMis_Proc_Preauth()
    {
        DataTable dt = new DataTable();
        try
        {
            objDashboardDAL = new DashboardDAL();
            dt = objDashboardDAL.getEmpMis_Proc_Preauth();

        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable getEmpMis_Proc_Claims()
    {
        DataTable dt = new DataTable();
        try
        {
            objDashboardDAL = new DashboardDAL();
            dt = objDashboardDAL.getEmpMis_Proc_Claims();

        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }


    public DataTable getEmpMis_Procedure()
    {
        DataTable dt = new DataTable();
        try
        {
            objDashboardDAL = new DashboardDAL();
            dt = objDashboardDAL.getEmpMis_Procedure();

        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataSet FillHospitalProfile(string entitycode, string userid, string userRole, string hospName)
    {
        DataSet ds = null;
        try
        {
            objDashboardDAL = new DashboardDAL();
            ds = objDashboardDAL.FillHospitalProfile(entitycode, userid, userRole, hospName);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return ds;
    }
}
