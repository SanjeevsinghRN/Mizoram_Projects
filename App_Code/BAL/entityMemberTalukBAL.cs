using System;
using System.Data;
using System.Collections;

/// <summary>
/// Summary description for entityMemberTalukBAL
/// </summary>
public class entityMemberTalukBAL
{
    #region PRIVATE FIELDS
    entityMemberTalukDAL TalukDal = new entityMemberTalukDAL();
    #endregion

    #region CONSTRUCTOR
    public entityMemberTalukBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    public void SaveTaluk(ENTITY_TALUK TalukBo)
    {
        try
        {
            TalukDal.SaveTaluk(TalukBo);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public void DeleteTaluk(ENTITY_TALUK TalukBo)
    {
        try
        {
            TalukDal.DeleteTaluk(TalukBo);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public DataTable FillTaluk(ENTITY_TALUK TalukBo)
    {
        DataTable dt = new DataTable();

        try
        {
            dt = TalukDal.FillTaluk(TalukBo);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public void GetEntityTaluk(string EntityCode)
    {
        try
        {
            TalukDal.GetEntityTaluk(EntityCode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public void GetEntityTalukByDistrict(string EntityCode, string DistrictCode)
    {
        try
        {
            TalukDal.GetEntityTalukByDistrict(EntityCode, DistrictCode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public void GetEntityLGDTalukByDistrict(string EntityCode, string DistrictCode)
    {
        try
        {
            TalukDal.GetEntityLGDTalukByDistrict(EntityCode, DistrictCode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    #endregion
}
