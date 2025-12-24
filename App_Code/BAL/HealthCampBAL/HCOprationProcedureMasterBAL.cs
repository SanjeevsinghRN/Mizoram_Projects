using System;
using System.Data;

public class HCOprationProcedureMasterBAL
{
    #region PRIVATE FIELDS
    HCOprationProcedureMasterDAL objHCOprationMasterDAL = new HCOprationProcedureMasterDAL();
    #endregion

    #region CONSTRUCTOR
    public HCOprationProcedureMasterBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    public void InsertUpdateOpProcedure(string btnType, string entitycode, string OpProcedure, string UserId, string OpProcedureID)
    {
        try
        {
            objHCOprationMasterDAL.InsertUpdateOpProcedure(btnType, entitycode, OpProcedure, UserId, OpProcedureID);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public DataTable GetOpProcedure(String entitycode)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objHCOprationMasterDAL.GetOpProcedure(entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public bool CheckOpProcedure(string entitycode, string OpProcedure)
    {
        bool flag = false;
        try
        {
            flag = objHCOprationMasterDAL.CheckOpProcedure(entitycode, OpProcedure);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return flag;
    }
    #endregion
}
