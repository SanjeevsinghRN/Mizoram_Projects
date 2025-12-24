using System;
using System.Data;
using System.Web;

/// <summary>
/// Summary description for BranchBAL
/// </summary>
public class PayerBranchBAL
{ 
    #region CONSTRUCTOR
    public PayerBranchBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    public DataTable FillBranchInbox(string SrchStr, string entitycode)
    {
        DataTable branchdt = null;
        PayerBranchDAL bDAL = new PayerBranchDAL();
        try
        {
            branchdt = new DataTable();
            branchdt = bDAL.FillBranchInbox(SrchStr,entitycode);
        }
        catch(Exception ex)
        {
            throw(ex) ;
        }
        finally
        {
            bDAL = null;
        }
        return branchdt;
    }

    public void Savebranch(PAYER_BRANCHMANAGE branch)
    {
        PayerBranchDAL bDAL = new PayerBranchDAL();
        try
        {
            bDAL.SaveBranch(branch);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            bDAL = null;
        }
    }

    public PAYER_BRANCHMANAGE FillBranchDetails(string branchcode)
    {
        DataTable dt = new DataTable();
        PAYER_BRANCHMANAGE branchBO = new PAYER_BRANCHMANAGE();
        PayerBranchDAL bDAL = new PayerBranchDAL();
        try
        {
            branchBO = bDAL.FillBranchDetails(branchcode);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            bDAL = null;
        }
        return branchBO;
    }

    public void BtnActivate(string status, string branchcode)
    {
        PayerBranchDAL bDAL = new PayerBranchDAL();
        try
        {
            bDAL.BtnActivate(status,branchcode);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            bDAL = null;
        }
    }

    public void  GetPayerBranches(string Entitycode)
    {
        DataTable dt = new DataTable();
        PayerBranchDAL bDAL = new PayerBranchDAL();
        try
        {
            dt = bDAL.PayerBranches(Entitycode);
            string cachekey = Entitycode + "_PayerBranches";
            if (dt.Rows.Count > 0)
            {
                HttpRuntime.Cache.Insert(cachekey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            }
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            bDAL = null;
          
        }
    }

    //public void GetAffZone()
    //{
    //    DataTable branchdt = null;
    //    PayerBranchDAL bDAL = new PayerBranchDAL();
    //    try
    //    {
    //        branchdt = new DataTable();
    //        branchdt = bDAL.AffZone();
    //        string cachekey = "AffZone";
    //        HttpRuntime.Cache.Insert(cachekey, branchdt, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
    //    }
    //    catch (Exception ex)
    //    {
    //        throw (ex);
    //    }
    //    finally
    //    {

    //        bDAL = null;

    //    }

    //}

    //public DataTable GetTPAZone()
    //{
    //    DataTable branchdt = null;
    //    PayerBranchDAL bDAL = new PayerBranchDAL();
    //    try
    //    {
    //        branchdt = new DataTable();
    //        branchdt = bDAL.TPAZone();
    //    }
    //    catch (Exception ex)
    //    {
    //        throw (ex);
    //    }
    //    finally
    //    {
    //        bDAL = null;

    //    }
    //    return branchdt;

    //}

  public DataTable GenerateBranchMIS(string entitycode, string entitytype, string BranchZone, string BranchCode, string PolicyType, string Corporate, string MembType, string status, string TpaCode, string InsCode)
    {

        DataTable branchdt = null;
        PayerBranchDAL bDAL = new PayerBranchDAL();
        try
        {
            branchdt = new DataTable();
            branchdt = bDAL.GenerateBranchMIS(entitycode, entitytype, BranchZone, BranchCode, PolicyType, Corporate, MembType, status, TpaCode, InsCode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return branchdt;
    }

    #endregion
}