using System;
using System.Data;

public class ClaimProcessFeesBAL
{
    #region PRIVATE FIELDS
    ClaimProcessFeesDAL objClaimProcessFeesDAL = null;
    #endregion
    
    #region CONSTRUCTOR
    public ClaimProcessFeesBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    public void InsertClaimProcessFee(string entitycode,string feetype,string feevalue,string STEnable)
    {
        objClaimProcessFeesDAL = new ClaimProcessFeesDAL();
        try
        {
            objClaimProcessFeesDAL.InsertClaimProcessFee(entitycode, feetype, feevalue, STEnable); 
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public DataTable  display(string entitycode)
    {
        objClaimProcessFeesDAL = new ClaimProcessFeesDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objClaimProcessFeesDAL.display(entitycode);
       }
        catch(Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }
    #endregion

}
