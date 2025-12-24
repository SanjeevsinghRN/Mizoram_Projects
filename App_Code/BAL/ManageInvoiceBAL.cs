using System;
using System.Data;

/// <summary>
/// Summary description for ManageInvoiceBAL
/// </summary>
public class ManageInvoiceBAL
{
    #region PRIVATE FIELDS
    ManageInvoiceDAL objManageInvoiceDAL = null;
    #endregion

    #region CONSTRUCTORS
    public ManageInvoiceBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public DataTable FillEntitydetails(string searchkey, string userRole, bool jobRoleAsHR, string jobrole,string entitycode)
    {
        DataTable dt = null;
        objManageInvoiceDAL = new ManageInvoiceDAL();
        try
        {
            dt = new DataTable();
            dt = objManageInvoiceDAL.FillEntitydetails(searchkey, userRole, jobRoleAsHR, jobrole, entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (objManageInvoiceDAL != null) { objManageInvoiceDAL = null; }
        }
        return dt;
    }

    public void GetHRMJobRoleAsHR(string entitycode)
    {
        objManageInvoiceDAL = new ManageInvoiceDAL();
        try
        {
            objManageInvoiceDAL.GetHRMJobRoleAsHR(entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (objManageInvoiceDAL != null) { objManageInvoiceDAL = null; }
        }
    }
    #endregion
}
