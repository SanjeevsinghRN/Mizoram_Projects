using System;
using System.Data;

/// <summary>
/// Summary description for HospDCAffiliateBAL
/// </summary>
public class HospDCAffiliateBAL
{
    #region PRIVATE FIELDS
    HospDCAffiliateDAL ObjHospAffDAL = new HospDCAffiliateDAL();
    #endregion

    #region CONSTRUCTOR
    public HospDCAffiliateBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public DataTable FillHospDcAffGrid(string serachkey)
    {
        DataTable dt = new DataTable();
        try
        {
           dt= ObjHospAffDAL.FillHospDcAffGrid(serachkey); 
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public void EnableDisableAff(string dbope, char status, string ENTITYCODE)
    {
        try
        {
            ObjHospAffDAL.EnableDisableAff(dbope,status, ENTITYCODE);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    #endregion
}
