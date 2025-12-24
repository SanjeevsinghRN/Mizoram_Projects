using System;
using System.Data;

/// <summary>
/// Summary description for MISDownloadTrailBAL
/// </summary>
public class MISDownloadTrailBAL
{
    #region CONSTRUCTOR
    public MISDownloadTrailBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region public methods
    public DataTable GetShowdownloadTrail(string fromDate)
    {
        DataTable Dt = null;
        MISDownloadTrailDAL MISDAL = new MISDownloadTrailDAL();
        try
        {
            Dt = new DataTable();
            Dt = MISDAL.ShowdownloadTrail(fromDate);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            MISDAL = null;
        }
        return Dt;
    }

    public DataTable GetTodaysdownloadTrail()
    {
        DataTable Dt = null;
        MISDownloadTrailDAL MISDAL = new MISDownloadTrailDAL();
        try
        {
            Dt = new DataTable();
            Dt = MISDAL.TodaysdownloadTrail();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            MISDAL = null;
        }
        return Dt;
    }

    public DataTable UserMISdownloadTrail(string Userid)
    {
        DataTable Dt = null;
        MISDownloadTrailDAL MISDAL = new MISDownloadTrailDAL();
        try
        {
            Dt = new DataTable();
            Dt = MISDAL.UserMISdownloadTrail(Userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            MISDAL = null;
        }
        return Dt;
    }
    #endregion

}
