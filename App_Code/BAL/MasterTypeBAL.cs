using System;
using System.Data;

public class MasterTypeBAL
{
    #region PRIVATE FIELDS
    MasterTypeDAL objMasterTypeDAL = null;
    #endregion

    #region CONSTRUCTOR
    public MasterTypeBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    public void SaveUpdateMasterType(string mastertypecode, string mastertypedesc, string userid, string btntype)
    {
        try
        {
            objMasterTypeDAL = new MasterTypeDAL();
            objMasterTypeDAL.SaveUpdateMasterType(mastertypecode, mastertypedesc, userid, btntype);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

    public bool alreadyExists(string mastertypecode)
    {
        objMasterTypeDAL = new MasterTypeDAL();
        bool result = false;
        try
        {
            result = objMasterTypeDAL.alreadyExists(mastertypecode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return result;
    }
    public bool alreadyExistsdesc(string mastertypedesc)
    {
        objMasterTypeDAL = new MasterTypeDAL();
        bool result = false;
        try
        {
            result = objMasterTypeDAL.alreadyExistsdesc(mastertypedesc);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return result;
    }
    public DataTable fillmastertype()
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            objMasterTypeDAL = new MasterTypeDAL();
            dt = objMasterTypeDAL.fillmastertype();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }
    public void SaveUpdateMasterTypeData(string mastertypedataid, string mastertypecode, string mastertypedata, string entitycode1, string userid, string btntype)
    {
        try
        {
            objMasterTypeDAL = new MasterTypeDAL();
            objMasterTypeDAL.SaveUpdateMasterTypeData(mastertypedataid, mastertypecode, mastertypedata, entitycode1, userid, btntype);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }
    public DataTable loadmastertype()
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            objMasterTypeDAL = new MasterTypeDAL();
            dt = objMasterTypeDAL.loadmastertype();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }
    public bool alreadyExistsdescmaster(string mastertypecode, string masterdata, string entitycode)
    {
        objMasterTypeDAL = new MasterTypeDAL();
        bool result = false;
        try
        {
            result = objMasterTypeDAL.alreadyExistsdescmaster(mastertypecode, masterdata, entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return result;
    }
    public DataTable fillmastertypedata(string entitycode)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            objMasterTypeDAL = new MasterTypeDAL();
            dt = objMasterTypeDAL.fillmastertypedata(entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public DataTable FillDiagnosticCenterGrade(string entitycode)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            objMasterTypeDAL = new MasterTypeDAL();
            dt = objMasterTypeDAL.FillDiagnosticCenterGrade(entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public DataTable fillmastertypeAff()
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            objMasterTypeDAL = new MasterTypeDAL();
            dt = objMasterTypeDAL.fillmastertypeAff();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public bool ExistsMasterTypeAff(string MID, string SUBMID, String oldSUBMID)
    {
        objMasterTypeDAL = new MasterTypeDAL();
        bool result = false;
        try
        {
            result = objMasterTypeDAL.ExistsMasterTypeAff(MID, SUBMID, oldSUBMID);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return result;
    }

    public void SaveUpdateMasterTypeAff(string MID, string SUBMID, string OLDSUBMID, string userid, string btntype)
    {
        try
        {
            objMasterTypeDAL = new MasterTypeDAL();
            objMasterTypeDAL.SaveUpdateMasterTypeAff(MID, SUBMID, OLDSUBMID, userid, btntype);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

    public DataTable fillmasterDataAffGrid(string ENTITYCODE)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            objMasterTypeDAL = new MasterTypeDAL();
            dt = objMasterTypeDAL.fillmasterDataAffGrid(ENTITYCODE);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public DataTable fillmasterDataAff(string MID, string SUBMID, string ENTITYCODE)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            objMasterTypeDAL = new MasterTypeDAL();
            dt = objMasterTypeDAL.fillmasterDataAff(MID, SUBMID, ENTITYCODE);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public bool ExistsMasterDataAff(string MDATAID, string SUBMDATAID, string entitycode)
    {
        objMasterTypeDAL = new MasterTypeDAL();
        bool result = false;
        try
        {
            result = objMasterTypeDAL.ExistsMasterDataAff(MDATAID, SUBMDATAID, entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return result;
    }

    public void SaveUpdateMasterDataAff(string MID, string SUBMID, string userid, string btntype, string Entitycode, string MDATAID, string SUBMDATAID, string Affid)
    {
        try
        {
            objMasterTypeDAL = new MasterTypeDAL();
            objMasterTypeDAL.SaveUpdateMasterDataAff(MID, SUBMID, userid, btntype, Entitycode, MDATAID, SUBMDATAID, Affid);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

    public DataTable GetMasterTypeData(string MasterTypeCode, string entitycode)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            objMasterTypeDAL = new MasterTypeDAL();
            dt = objMasterTypeDAL.GetMasterTypeData(MasterTypeCode, entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public string GetMasterTypeDataSet(string MasterTypeCode, string entitycode)
    {
        string MASTERTYPEDATA = "";
        try
        {
            objMasterTypeDAL = new MasterTypeDAL();
            MASTERTYPEDATA = objMasterTypeDAL.GetMasterTypeDataSet(MasterTypeCode, entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return MASTERTYPEDATA;
    }

    public DataTable GetTriggerPackages(string pacakgeType, string entitycode)
    {
        DataTable dt = null;
        try
        {
            objMasterTypeDAL = new MasterTypeDAL();
            dt = objMasterTypeDAL.GetTriggerPackages(pacakgeType, entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public DataTable GetAdditionalPercentage(string entitycode, string ownerType, string preauthFirstSubmitDate)
    {
        DataTable dt = null;
        try
        {
            objMasterTypeDAL = new MasterTypeDAL();
            dt = objMasterTypeDAL.GetAdditionalPercentage(entitycode, ownerType, preauthFirstSubmitDate);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }
    #endregion
}
