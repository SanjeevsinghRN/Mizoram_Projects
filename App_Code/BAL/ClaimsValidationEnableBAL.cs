using System;
using System.Data;
using System.Web;

public class ClaimsValidationEnableBAL
{
	
    #region PRIVATE FIELDS
    ClaimsValidationEnableDAL DAL = null;
    #endregion

    #region PUBLIC METHODS

    public ClaimsValidationEnableBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public void UpdateInsertClaimsValidationEnable(string entitycode, string entityname, string Status)
    {
        try
        {
            DAL = new ClaimsValidationEnableDAL();
            DAL.UpdateInsertClaimsValidationEnable(entitycode,entityname,Status);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        
    }

    public DataTable display()
    {
        DataTable dt = null;
        try
        {
            DAL = new ClaimsValidationEnableDAL();
            dt = new DataTable();
            dt = DAL.display();
            
        }
        catch (Exception ex)
        {
            throw(ex);
        }
        
        return dt;
    }

    public void ClaimsValidationEngineEnable_Entity(string entitycode)
    {
        DAL = new ClaimsValidationEnableDAL();
        try
        {
            DAL.ClaimsValidationEngineEnable_Entity(entitycode);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        

    }

    #endregion
}
