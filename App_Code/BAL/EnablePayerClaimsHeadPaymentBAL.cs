using System;
using System.Data;
using System.Web;
using System.Web.UI.WebControls;


public class EnablePayerClaimsHeadPaymentBAL
{
	
    #region PRIVATE FIELDS
    EnablePayerClaimsHeadPaymentDAL DAL = null;
    #endregion

    #region PUBLIC METHODS
    public EnablePayerClaimsHeadPaymentBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public void UpdateInsertEnablePayerClaimsHeadPay(string entitycode, string entityname, string Status)
    {
        try
        {
            DAL = new EnablePayerClaimsHeadPaymentDAL();
            DAL.UpdateInsertEnablePayerClaimsHeadPay(entitycode,entityname,Status);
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
            DAL = new EnablePayerClaimsHeadPaymentDAL();
            dt = DAL.display();
        }
        catch (Exception ex)
        {
            throw(ex);
        }
        return dt;
    }

    public void ClaimsheadroleEnable_Entity(string entitycode)
    {
        DAL = new EnablePayerClaimsHeadPaymentDAL();
        try
        {
            DAL.ClaimsheadroleEnable_Entity(entitycode);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }
    #endregion
}
