using System;
using System.Data;
using System.Web;

/// <summary>
/// Summary description for PayerNewAgentBAL
/// </summary>
/// 
public class PayerNewAgentBAL
{
    #region PRIVATE FIELDS
    PayerNewAgentDAL PaDAL = null;
    #endregion

    #region CONSTRUCTOR
    public PayerNewAgentBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    public DataTable FillAgentDetailsBal(string searchstr, string entitycode)
    {
        PaDAL = new PayerNewAgentDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt=PaDAL.FillAgentDetailDal(searchstr, entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            PaDAL = null;
        }
        return dt;
    }

    public void AgentActiveBal(string userid, string Astatus, char status)
    {
        PaDAL = new PayerNewAgentDAL();
        try
        {
            PaDAL.AgentActiveDal(userid, Astatus, status);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            PaDAL = null;
        }
    }

    public DataTable GetAgentDetails(string Agentid)
    {
        PaDAL = new PayerNewAgentDAL();
        DataTable dt =null;
        try
        {
            dt = new DataTable();
            dt = PaDAL.LoadAgentDetails(Agentid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            PaDAL = null;
        }
        return dt;
    }

    public string GetInsertUpdateAgentDetails(PayerAgentBO vPA, string VFlag, string vAGENTID, string UserId)
    {
        PaDAL = new PayerNewAgentDAL();
        string vAgentCode = string.Empty;
        try
        {
            vAgentCode = PaDAL.InsertUpdateAgentDetails(vPA, VFlag, vAGENTID, UserId);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            PaDAL = null;
        }
        return vAgentCode;
    }

    public void GetUpdateAgentDisableDetails(string status, PayerAgentBO ObjPayerAgentBO, string agentid)
    {
        PaDAL = new PayerNewAgentDAL();
        try
        {
            PaDAL.UpdateAgentDisableDetails(status, ObjPayerAgentBO, agentid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            PaDAL = null;
        }
    }

    public void GetUploadPhoto(string Photo_URL, string agentid)
    {
        PaDAL = new PayerNewAgentDAL();
        try
        {
            PaDAL.UploadPhoto(Photo_URL, agentid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            PaDAL = null;
        }
    }

    public void GetPayerPolicyAgents(string entitycode)
    {
        DataTable EntityDT = null;
        PaDAL = new PayerNewAgentDAL();
        try
        {
            EntityDT = new DataTable();
            EntityDT = PaDAL.GetPayerPolicyAgents(entitycode);
            string cachekey = entitycode + "_PayerPolicyAgents";
            if (EntityDT.Rows.Count > 0)
            {
                HttpRuntime.Cache.Insert(cachekey, EntityDT, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            PaDAL = null;
        }
    }

    public void CreateAgentTypeMasterCache(string entityCode)
    {
        DataTable dt = null;
        PaDAL = new PayerNewAgentDAL();
        try
        {
            dt = new DataTable();
            dt = PaDAL.CreateAgentTypeMasterCache(entityCode);
            string Cachekey = entityCode + "Enable_AgenttypeMaster";
            if (dt.Rows.Count > 0)
            {
                HttpRuntime.Cache.Insert(Cachekey, "Y", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
                string cachekey1 = entityCode + "_AgenttypeMaster";
                HttpRuntime.Cache.Insert(cachekey1, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            }
            else
            {
                HttpRuntime.Cache.Insert(Cachekey, "N", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            PaDAL = null;
        }
    }

    public void SaveAgentType(string entitycode, string rType, string UserId)
    {
        PaDAL = new PayerNewAgentDAL();
        try
        {
            PaDAL.SaveAgentType(entitycode, rType, UserId);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            PaDAL = null;
        }
    }

    public void DeleteAgentType(string entitycode, string rType)
    {
        PaDAL = new PayerNewAgentDAL();
        try
        {
            PaDAL.DeleteAgentType(entitycode, rType);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            PaDAL = null;
        }
    }

    public DataTable FillAgent(string branchcode)
    {
        DataTable poldt = null;
        try
        {
            PaDAL = new PayerNewAgentDAL();
            poldt = new DataTable();
            poldt = PaDAL.FillAgent(branchcode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            PaDAL = null;
        }
        return poldt;
    }

    public DataTable selectPayerAgent(string BranchCode, string Status)
    {
        DataTable dtTable = null;
        try
        {
            dtTable = new DataTable();
            PaDAL = new PayerNewAgentDAL();
            dtTable = PaDAL.selectPayerAgent(BranchCode, Status);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            PaDAL = null;
        }
        return dtTable;
    }

    public DataTable GenerateAgentMIS(string entitycode, string entitytype, string BranchZone, string BranchCode, string PolicyType, string MembType, string Status, string TpaCode, string InsCode)
    {
        DataTable dt = null;
        PaDAL = new PayerNewAgentDAL();
        try
        {
            dt = PaDAL.GenerateAgentMIS(entitycode, entitytype, BranchZone, BranchCode, PolicyType, MembType, Status, TpaCode, InsCode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            PaDAL = null;
        }
        return dt;

    }
    
#endregion
}
