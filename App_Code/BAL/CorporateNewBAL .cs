using System;
using System.Data;
using System.Collections;

/// <summary>
/// Summary description for CorporateNewBAL
/// </summary>
public class CorporateNewBAL
{
    #region PRIVATE FIELDS
    CorporateNewDAL CorporateDal = new CorporateNewDAL();
    #endregion

    #region CONSTRUCTOR
    public CorporateNewBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC MOTHORD
    public void SaveCorporateDetailBal(Corporate_EntityBO CorporateBo, string Pass, string HidFlag, string UserRole)
    {
        try
        {
            CorporateDal.SaveCorporateDetailDal(CorporateBo, Pass, HidFlag, UserRole);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public string FillCorporateDetailBal(Corporate_EntityBO CorporateBo)
    {
        string Flag = "";
        try
        {
            Flag = CorporateDal.FillCorporateDetailDal(CorporateBo);
        }
        catch(Exception ex)
        {
            throw ex;
        }
        return Flag;
    }

    public DataTable FillCorprateGVBal(string EntityCode, string Search, string Entity, string UserRole)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = CorporateDal.FillCorprateGVDal(EntityCode, Search, Entity, UserRole);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable GetALLCorporate()
    {
        DataTable dt = new DataTable();
        try
        {
           dt= CorporateDal.GetALLCorporate();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;

    }
    #endregion
}
