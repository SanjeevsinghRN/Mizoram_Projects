using System;
using System.Data;


public class OtherDeductionAffiBAL
{
    #region PRIVATE FIELDS
    OtherDeductionAffiDAL ObjOtherDeductionAffiDAL = new OtherDeductionAffiDAL();
    #endregion


	public OtherDeductionAffiBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }

    #region PUBLIC METHODS
   
    public DataTable getZoneGroup(string entitycode)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjOtherDeductionAffiDAL.getZoneGroup(entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public void SaveOtherDeductionAffi(OtherdeductionAffiBO ObjOtherdeductionAffiBO)
    {
        try
        {
            ObjOtherDeductionAffiDAL.SaveOtherDeductionAffi(ObjOtherdeductionAffiBO);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        
    }

    public DataTable FillOtherDeductionAffi(string entitycode)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjOtherDeductionAffiDAL.FillOtherDeductionAffi(entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable getAffiliatedDeduction(string entitycode, string deductionType)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjOtherDeductionAffiDAL.getAffiliatedDeduction(entitycode,  deductionType);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable getAllAffiliatedDeduction(string entitycode)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjOtherDeductionAffiDAL.getAllAffiliatedDeduction(entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public void DeleteAffiliatedDeduction(OtherdeductionAffiBO ObjOtherdeductionAffiBO)
    {
        try
        {
            ObjOtherDeductionAffiDAL.DeleteAffiliatedDeduction(ObjOtherdeductionAffiBO);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    #endregion

}
