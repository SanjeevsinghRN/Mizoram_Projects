using System;
using System.Data;
using System.Web;
using System.Web.UI.WebControls;


public class ClaimBillCustomizationMsaterBAL
{
    #region PRIVATE FIELDS
    ClaimBillCustomizationMsaterDAL objClaimBillCustomizationMsaterDAL = null;
    #endregion

    #region CONSTRUCTOR
    public ClaimBillCustomizationMsaterBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS

    public DataTable FillClaimsCustMasterGrid(string entitycode)
    {
        objClaimBillCustomizationMsaterDAL = new ClaimBillCustomizationMsaterDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objClaimBillCustomizationMsaterDAL.FillClaimsCustMasterGrid(entitycode);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            objClaimBillCustomizationMsaterDAL = null;
        }
        return dt;
    }

    public void SaveClaimsBillHeadings(DataTable dtClaimsHeading, string userid, string createdon, string entitycode)
    {
        objClaimBillCustomizationMsaterDAL = new ClaimBillCustomizationMsaterDAL();
        try
        {
            objClaimBillCustomizationMsaterDAL.SaveClaimsBillHeadings(dtClaimsHeading, userid, createdon, entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objClaimBillCustomizationMsaterDAL = null;
        }
    }

    #endregion
}
