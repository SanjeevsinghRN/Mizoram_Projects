using System;
using System.Data;
using System.Web;

/// <summary>
/// Summary description for TPAPackageBufferBAL
/// </summary>
public class TPAPackageBufferBAL
{
    #region PRIVATE FIELDS
    TPAPackageBufferDAL objTPAPackageBufferDAL = null;
    #endregion

    public TPAPackageBufferBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    public DataTable CheckBufferAmt(string ENTITYCODE, string PolicyName)
    {

        DataTable dt = null;
        try
        {
            objTPAPackageBufferDAL = new TPAPackageBufferDAL();
            dt = new DataTable();
            dt = objTPAPackageBufferDAL.CheckBufferAmt(ENTITYCODE, PolicyName);
            string cachkey = ENTITYCODE + "_" + "BUFFERAMOUNT";
            HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objTPAPackageBufferDAL = null;
        }
        return dt;
    }

    public double getBufferAmount(string ENTITYCODE, string PolicyID, string healthSchemeId)
    {
        double bufferAmount = 0;
        try
        {
            objTPAPackageBufferDAL = new TPAPackageBufferDAL();

            bufferAmount = objTPAPackageBufferDAL.getBufferAmount(ENTITYCODE, PolicyID, healthSchemeId);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objTPAPackageBufferDAL = null;
        }
        return bufferAmount;
    }
    
    public DataTable FillPayerPackageBufferdetails(string ENTITYCODE, string ProcedureName, string PolicyProduct, string healthSchemeId)
    {

        DataTable dt = null;
        try
        {
            objTPAPackageBufferDAL = new TPAPackageBufferDAL();
            dt = new DataTable();
            dt = objTPAPackageBufferDAL.FillPayerPackageBufferdetails(ENTITYCODE, ProcedureName, PolicyProduct, healthSchemeId);
            string cachkey = ENTITYCODE + "_" + "PackageBufferAmount";
            HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objTPAPackageBufferDAL = null;
        }
        return dt;
    }

    public void SaveTPAPackageBuffer(string entitycode, int Hid, string PolicyProduct, string ProcedureCode, string ProcedureName, double BufferAmount, string user, DateTime UpdatedOn, string PolicyId, string isEnabled, int IsCommAppReq, int isCmoApp, int isCHApp, string healthSchemeId)
    {

        try
        {
            objTPAPackageBufferDAL = new TPAPackageBufferDAL();
            objTPAPackageBufferDAL.SaveTPAPackageBuffer(entitycode, Hid, PolicyProduct, ProcedureCode, ProcedureName, BufferAmount, user, UpdatedOn, PolicyId, isEnabled, IsCommAppReq, isCmoApp, isCHApp, healthSchemeId);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objTPAPackageBufferDAL = null;
        }
    }

    public DataTable FillGridTPAPackageTrail(string entitycode, string ProcedureName, string PolicyProduct, string healthSchemeId)
    {

        DataTable dt = null;
        try
        {
            objTPAPackageBufferDAL = new TPAPackageBufferDAL();
            dt = new DataTable();
            dt = objTPAPackageBufferDAL.FillGridTPAPackageTrail(entitycode, ProcedureName, PolicyProduct, healthSchemeId);
            string cachkey = "PackageBufferTrail" + "_" + "PayerPackageBufferTrail";
            HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objTPAPackageBufferDAL = null;
        }
        return dt;
    }


    public void UpdateTPAPackageBuffer(string entitycode, int Hid, string PolicyProduct, string ProcedureCode, string ProcedureName, double BufferAmount, string user, DateTime UpdatedOn, string PolicyId, string isEnabled, int IsCommAppReq, int isCmoApp, int isCHApp, string healthSchemeId)
    {

        try
        {
            objTPAPackageBufferDAL = new TPAPackageBufferDAL();
            objTPAPackageBufferDAL.UpdateTPAPackageBuffer(entitycode, Hid, PolicyProduct, ProcedureCode, ProcedureName, BufferAmount, user, UpdatedOn, PolicyId, isEnabled, IsCommAppReq, isCmoApp, isCHApp, healthSchemeId);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objTPAPackageBufferDAL = null;
        }
    }


    public DataTable FillPayPkgBufferdetails(string ENTITYCODE, string PolicyProduct, string healthSchemeId)
    {

        DataTable dt = null;
        try
        {
            objTPAPackageBufferDAL = new TPAPackageBufferDAL();
            dt = new DataTable();
            dt = objTPAPackageBufferDAL.FillPayPkgBufferdetails(ENTITYCODE, PolicyProduct, healthSchemeId);
            string cachkey = ENTITYCODE + "_" + "PayerPackageBuffer";
            HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objTPAPackageBufferDAL = null;
        }
        return dt;
    }

    public void UpdatePackageBufferEnableDisable(string entitycode, string isEnabled, string PolicyProduct, string ProcedureName, string PolicyId, string ProcedureCode, string userid, string BuffAmt, int IsCommtAppReq, int isCmoApp, int isCHApp, string healthSchemeId)
    {
        try
        {
            objTPAPackageBufferDAL = new TPAPackageBufferDAL();
            objTPAPackageBufferDAL.UpdatePackageBufferEnableDisable(entitycode, isEnabled, PolicyProduct, ProcedureName, PolicyId, ProcedureCode, userid, BuffAmt, IsCommtAppReq, isCmoApp, isCHApp, healthSchemeId);
        }
        catch (Exception Ex)
        {
            throw;
        }
    }

    public string isPackageRequiredCommiteApproval(string entitycode, string package)
    {
        try
        {
            objTPAPackageBufferDAL = new TPAPackageBufferDAL();
            //package = (package.Split(':'))[1];//package.IndexOf(':', 1, package.Length), package.Length);
            if (objTPAPackageBufferDAL.isPackageRequiredCommiteApproval(entitycode, package))
                return "1";
            else
                return "0";
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }
}
