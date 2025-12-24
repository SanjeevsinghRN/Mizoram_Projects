using System;
using System.Data;

/// <summary>
/// Summary description for ICDPCSRateStayDocICUPharmaValidationBAL
/// </summary>
/// 
public class ICDPCSRateStayDocICUPharmaValidationBAL
{
    #region Constructor
    public ICDPCSRateStayDocICUPharmaValidationBAL()
	{
		//
		// TODO: Add constructor logic here
		//

    }
    #endregion

    #region PublicMethods
    public DataTable FillIC10PCS(string EntityCode)
    {
        DataTable branchdt = new DataTable();
        ICDPCSRateStayDocICUPharmaValidationDAL ICDDAL = new ICDPCSRateStayDocICUPharmaValidationDAL();
        try
        {
            branchdt = ICDDAL.FillIC10PCS(EntityCode);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            ICDDAL = null;
        }
        return branchdt;
    }

    public void GetInsertPackageRule(PPNPACKAGEICDRULESBO ICDPkgBO, string flag, string[] StrPkgRules)
    {
        ICDPCSRateStayDocICUPharmaValidationDAL ICDPkgDAL = new ICDPCSRateStayDocICUPharmaValidationDAL();
        try
        {
            ICDPkgDAL.InsertPackageRule(ICDPkgBO, flag, StrPkgRules);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            ICDPkgDAL = null;
        }
    }

    public DataTable GetPackageRuleData(string EntityCode, string city, string cptcode, string gender, string group)
    {
        DataTable branchdt = new DataTable();
        ICDPCSRateStayDocICUPharmaValidationDAL ICDDAL = new ICDPCSRateStayDocICUPharmaValidationDAL();
        try
        {
            branchdt = ICDDAL.GetPackageRuleData(EntityCode,city ,cptcode ,gender ,group);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            ICDDAL = null;
        }
        return branchdt;
    }
    #endregion
}
