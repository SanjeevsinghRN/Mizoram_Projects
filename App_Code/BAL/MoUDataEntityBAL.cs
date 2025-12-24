using System;
using System.Data;
using System.Web;

/// <summary>
/// Summary description for MoUDataEntityBAL
/// </summary>
public class MoUDataEntityBAL
{
    #region CONSTRUCTOR
    public MoUDataEntityBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    #endregion

    #region PUBLIC METHODS
    public DataTable FillMoUdetails(string payercode, string providercode)
    {
        DataTable branchdt = null;
        MoUDataEntityDAL MouDAL = new MoUDataEntityDAL();
        try
        {
            branchdt = new DataTable();
            branchdt = MouDAL.FillMoUdetails(payercode, providercode);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            MouDAL = null;
        }
        return branchdt;
    }

    public void SaveMoUdetails(PayerMOUBO MOUBO, string flag)
    {
        MoUDataEntityDAL MouDAL = new MoUDataEntityDAL();
        try
        {
            MouDAL.SaveMoUdetails(MOUBO, flag);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            MouDAL = null;
        }
    }

    public void DeleteMoUdetails(string PAYERCODE, string PROVIDERCODE, string MOU_SDATE, string MOU_ENDDATE)
    {
        MoUDataEntityDAL MouDAL = new MoUDataEntityDAL();
        try
        {
            MouDAL.DeleteMoUdetails(PAYERCODE, PROVIDERCODE, MOU_SDATE, MOU_ENDDATE);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            MouDAL = null;
        }
    }

    public DataTable GetMoUdetails(string payercode, string tpacode)
    {
        DataTable branchdt = null;
        MoUDataEntityDAL MouDAL = new MoUDataEntityDAL();
        try
        {
            branchdt = new DataTable();
            branchdt = MouDAL.GetMoUdetails(payercode, tpacode);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            MouDAL = null;
        }
        return branchdt;
    }

    public DataTable SearchMoUdetails(string SrchStr, string entitycode)
    {
        DataTable branchdt = null;
        MoUDataEntityDAL MouDAL = new MoUDataEntityDAL();
        try
        {
            branchdt = new DataTable();
            branchdt = MouDAL.SearchMoUdetails(SrchStr, entitycode);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            MouDAL = null;
        }
        return branchdt;
    }
    public DataTable GetHRMJobRoleAsHR(string entitycode)
    {
        DataTable branchdt = null;
        MoUDataEntityDAL MouDAL = new MoUDataEntityDAL();
        try
        {
            branchdt = new DataTable();
            branchdt = MouDAL.GetHRMJobRoleAsHR(entitycode);
            string cachekey = entitycode + "_HRMAllActiveEmp";
            if (branchdt.Rows.Count > 0)
            {
                HttpRuntime.Cache.Insert(cachekey, branchdt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            }
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            MouDAL = null;
        }
        return branchdt;
    }

    #endregion
}
