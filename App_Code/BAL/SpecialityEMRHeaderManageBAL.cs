using System;
using System.Web;
using System.Data;

/// <summary>
/// Summary description for SpecialityEMRHeaderManageBAL
/// </summary>
public class SpecialityEMRHeaderManageBAL
{
    #region CONSTRUCTOR
	public SpecialityEMRHeaderManageBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public DataTable FillEMRGrid()
    {
        DataTable branchdt = null;
        SpecialityEMRHeaderManageDAL EMRDAL = new SpecialityEMRHeaderManageDAL();
        try
        {
            branchdt = new DataTable();
            branchdt = EMRDAL.FillEMRGrid();
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            EMRDAL = null;
        }
        return branchdt;
    }

    public void SaveEMRDetails(string Header1, string Header2, string Header3, string mdId, string Flag)
    {
        SpecialityEMRHeaderManageDAL EMRDAL = new SpecialityEMRHeaderManageDAL();
        try
        {
            EMRDAL.SaveEMRDetails(Header1 ,Header2 ,Header3,mdId,Flag);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            EMRDAL = null;
        }
    }

    public void CreateSpecialityEMRHeaderCache(string mdId)
    {
        SpecialityEMRHeaderManageDAL EMRDAL = new SpecialityEMRHeaderManageDAL();
        DataTable dt = new DataTable();
        try
        {
           dt= EMRDAL.CreateSpecialityEMRHeaderCache(mdId);
           if (dt.Rows.Count < 1)
           {
               DataRow dRow = dt.NewRow();
               dRow["MDID"] = mdId;
               dt.Rows.Add(dRow);
           }

           string cacheKey = "HMS_SpecialityEMRHeader_" + mdId;
           HttpRuntime.Cache.Insert(cacheKey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            EMRDAL = null;
        }
    }

    #endregion
}
