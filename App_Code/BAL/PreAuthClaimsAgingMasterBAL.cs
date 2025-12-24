using System;
using System.Data;
using System.Collections;

/// <summary>
/// Summary description for PreAuthClaimsAgingMasterBAL
/// </summary>
public class PreAuthClaimsAgingMasterBAL
{
    #region PRIVATE FIELDS
    PreAuthClaimsAgingMasterDAL ObjPreDal = new PreAuthClaimsAgingMasterDAL();
    #endregion

    #region CONSTRUCTOR
    public PreAuthClaimsAgingMasterBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC MOTHODS
    public void SaveAging(PAYER_AGINGMASTER ObjPayBO)
    {
        try
        {
            ObjPreDal.SaveAging(ObjPayBO);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public DataTable Fillagingdata(PAYER_AGINGMASTER ObjPayBO)
    {
        DataTable dt = new DataTable();
        try
        {
            dt = ObjPreDal.Fillagingdata(ObjPayBO);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }


    public void GetAgingMaster(string entitycode)
    {
        ObjPreDal = new PreAuthClaimsAgingMasterDAL();
        try
        {
            ObjPreDal.GetAgingMaster(entitycode);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }
    #endregion
}
