using System;
using System.Data;
using System.Web;
using System.Collections;

/// <summary>
/// Summary description for SpecialClaimTypeMasterBAL
/// </summary>
public class SpecialClaimTypeMasterBAL
{
    #region CONSTRUCTOR
    public SpecialClaimTypeMasterBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    public void ItemUpdate(PAYER_SPECIALCLAIMTYPE ClaimBo)
    {
        SpecialClaimTypeMasterDAL ClaimDal = new SpecialClaimTypeMasterDAL();
        try
        {
            ClaimDal.ItemUpdate(ClaimBo);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ClaimDal = null;
        }
    }

    public DataTable FillClaimData(PAYER_SPECIALCLAIMTYPE ClaimBo)
    {
        DataTable dt = new DataTable();
        SpecialClaimTypeMasterDAL ClaimDal = new SpecialClaimTypeMasterDAL();
        try
        {
            dt = ClaimDal.FillClaimData(ClaimBo);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ClaimDal = null;
        }
        return dt;
    }

    public void GetPayerSpecialClaimType(string EntityCode)
    {
        DataTable dt = new DataTable();
        SpecialClaimTypeMasterDAL ClaimDal = new SpecialClaimTypeMasterDAL();
        try
        {
            dt = ClaimDal.GetPayerSpecialClaimType(EntityCode);
            string cachekey = EntityCode + "_EnablePayerSpecialClaimType";
            if (dt.Rows.Count > 0)
            {
                HttpRuntime.Cache.Insert(cachekey, "Y", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
                string cachekey1 = EntityCode + "_PayerSpecialClaimType";
                HttpRuntime.Cache.Insert(cachekey1, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            }
            else
            {
                HttpRuntime.Cache.Insert(cachekey, "N", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if(dt !=null)
            dt.Dispose();
        }
    }
    #endregion
}
