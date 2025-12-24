using System;
using System.Data;

/// <summary>
/// Summary description for PhMasterProductInbox
/// </summary>
public class PhMasterProductInboxBAL
{
    #region privatefields
    MasterPharmaProductBO PhMBO = null;
    #endregion

    #region CONSTRUCTOR
    public PhMasterProductInboxBAL()
	{
		//
		// TODO: Add constructor logic here
		//
	}
        #endregion

    #region PUBLIC METHODS
    public MasterPharmaProductBO FillProductDetails(string ArticleID)
    {
        PhMBO = new MasterPharmaProductBO();
        PhMasterProductInboxDAL PhMDAL = new PhMasterProductInboxDAL();
        try
        {
            PhMBO = PhMDAL.FillProductDetails(ArticleID);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            PhMDAL = null;
        }
        return PhMBO;
    }

    public void SaveProductDetails(MasterPharmaProductBO PharmaBO, string Flag)
    {
        PhMasterProductInboxDAL PhMDAL = new PhMasterProductInboxDAL();
        try
        {
            PhMDAL.SaveProductDetails(PharmaBO, Flag);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            PhMDAL = null;
        }
    }

    public void UpdateProductDetailsStatus(string status, string userid, string Remarks, string ArticleID)
    {
        PhMasterProductInboxDAL PhMDAL = new PhMasterProductInboxDAL();
        try
        {
            PhMDAL.UpdateProductDetailsStatus(status, userid, Remarks, ArticleID);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            PhMDAL = null;
        }
    }


    public DataTable SearchProductDetails(string SrchStr)
    {
        DataTable branchdt = new DataTable();
        PhMasterProductInboxDAL PhMDAL = new PhMasterProductInboxDAL();
        try
        {
            branchdt = PhMDAL.SearchProductDetails(SrchStr);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            PhMDAL = null;
        }
        return branchdt;
    }
    #endregion
}
