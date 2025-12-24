using System;
using System.Data;


/// <summary>
/// Summary description for hConImageLogoBAL
/// </summary>
public class HConImageLogoBAL
{ 
   #region Constructor
    public HConImageLogoBAL()
	{
		//
		// TODO: Add constructor logic here
		//
	}
      #endregion

    HConImageLogoDAL IMgDAL = null;
    #region Public Methods
    public DataTable GetEntityLogoLocation()
    {
        DataTable Dt = null;
        try
        {
            IMgDAL = new HConImageLogoDAL();        
            Dt = new DataTable();
            Dt = IMgDAL.EntityLogoLocation();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            IMgDAL = null;
        }
        return Dt;
    }

    public void GetInsertImageLogoDetails(HconImageBO HIBO, string status)
    {
        try
        {
            IMgDAL = new HConImageLogoDAL();
            IMgDAL.InsertImageLogoDetails(HIBO, status);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            IMgDAL = null;
        }
    }

    public DataTable SelectEntityLogo(string entitycode)
    {
        DataTable Dt = null;
        try
        {
            Dt = new DataTable();
            IMgDAL = new HConImageLogoDAL();
            Dt =IMgDAL.SelectEntityLogo(entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            IMgDAL = null;
        }
        return Dt;
    }

#endregion
}
