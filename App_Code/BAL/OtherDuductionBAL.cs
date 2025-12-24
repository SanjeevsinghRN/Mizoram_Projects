using System;
using System.Data;


public class OtherDuductionBAL
{
    #region PRIVATE FIELDS
    OtherDuductionDAL ObjOtherDuductionDAL = new OtherDuductionDAL();
    #endregion

	public OtherDuductionBAL()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    #region PUBLIC METHODS
    public DataTable getDeductionType(string entitycode, string ownershipType)
    {
        DataTable dt = new DataTable();
        try
        {
            dt = ObjOtherDuductionDAL.getDeductionType(entitycode, ownershipType);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public void SaveOtherDeduction(OtherDuductionBO ObjOtherDuductionBO)
    {
        try
        {
            ObjOtherDuductionDAL.SaveOtherDeduction(ObjOtherDuductionBO);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public void DeleteOtherDeduction(string entitycode, string ownershipType, string deductionType)
    {
        try
        {
            ObjOtherDuductionDAL.DeleteOtherDeduction(entitycode, ownershipType, deductionType);
        }
        catch (Exception ex)
        {
            throw ex;
        }

    }

    public DataTable getHospCode(string entitycode, string ownership, string deductionType)
    {
        DataTable dt = new DataTable();
        try
        {
            dt = ObjOtherDuductionDAL.getHospCode(entitycode, ownership, deductionType);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public bool IsExistDeductionType(string entitycode,string deductionType)
    {
        bool ExistDeductionType = false; 
        try
        {
            ExistDeductionType = ObjOtherDuductionDAL.IsExistDeductionType(entitycode, deductionType);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return ExistDeductionType;
    }

    public bool IsExistPrefix(string entitycode, string refNoPrefix)
    {
        bool Prefix = false;
        try
        {
            Prefix = ObjOtherDuductionDAL.IsExistPrefix(entitycode, refNoPrefix);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return Prefix;
    }

    public DataTable getDeductionType(string entitycode)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjOtherDuductionDAL.getDeductionType(entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }
    #endregion

}
