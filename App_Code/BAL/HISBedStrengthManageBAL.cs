using System;
using System.Data;

/// <summary>
/// Summary description for HISBedStrengthManageBAL
/// </summary>
public class HISBedStrengthManageBAL
{
    #region PRIVATE FIELDS
    HISBedStrengthManageDAL ObjBedDAL = new HISBedStrengthManageDAL();
    #endregion

    #region CONSTRUCTOR
    public HISBedStrengthManageBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public void SaveUpdateBed(string entityCode, double currBed, double maxBed, string BtnText, string userid)
    {
        try
        {
            ObjBedDAL.SaveUpdateBed(entityCode, currBed, maxBed, BtnText, userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public DataTable FillBedStrength()
    {
        DataTable dt = new DataTable();
        try
        {
            dt = ObjBedDAL.FillBedStrength();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    #endregion
}
