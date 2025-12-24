using System;
using System.Data;
using System.Collections;

/// <summary>
/// Summary description for AgentAssigmentBAL
/// </summary>
public class AgentAssigmentBAL
{
    #region PRIVATE FIELDS
    AgentAssigmentDAL AgentDal = new AgentAssigmentDAL();
    
    #endregion

    #region CONSTRUCTOR
    public AgentAssigmentBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public string Save_AgentAssignInfoBal(AgentAssigmentBO AgentBo)
    {
        string msg = "";
        string policycardno = "";
        string validpolicycardnos = "";
        string Invalidpolicycardnos = "";
        int cardlengthmax = 50;
        int cardlengthmin = 4;
        try
        {
            string[] policyCardsNos = AgentBo.POLICYCARDNO.Split(new char[] { ',', '\r', '\n',' '}, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0;i<=policyCardsNos.Length-1; i++ )
            {
                policycardno = policyCardsNos[i].Trim();
                if (policycardno.Length < cardlengthmin || policycardno.Length > cardlengthmax)
                {
                    if (policycardno.Length > cardlengthmax)
                    {
                        policycardno = policycardno.Substring(0, cardlengthmax);
                    }
                    Invalidpolicycardnos += policycardno + ",";
                }
                else
                {
                    validpolicycardnos += policycardno + ",";   
                }
            }
            msg = AgentDal.Save_AgentAssignInfoDal(AgentBo, validpolicycardnos, Invalidpolicycardnos);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return msg;
    }
    public DataTable CardAssignmentAuditGVBAL(AgentAssigmentBO AgentBo)
    {
        DataTable dt = new DataTable() ;
        try
        {
            dt = AgentDal.CardAssignmentAuditGVDAL(AgentBo);
        }
        catch(Exception ex)
        {
            throw ex;
        }
        return dt;
    }
    public DataTable SearchCardAssignmentGVBAL(AgentAssigmentBO AgentBo)
    {
        DataTable dt = new DataTable();
        try
        {
            dt = AgentDal.SearchCardAssignmentGVDAL(AgentBo);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }
    public DataTable FillAgentInfoBal(string searchstr, string entitycode)
    {
        AgentAssigmentDAL PaDAL = new AgentAssigmentDAL();
        try
        {
            return PaDAL.FillAgentInfoDal(searchstr, entitycode);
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
    public DataTable FillPayoutRullBal(string Agentid, string entitycode)
    {
        AgentAssigmentDAL PaDAL = new AgentAssigmentDAL();
        try
        {
            return PaDAL.FillPayoutRullDal(Agentid, entitycode);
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
    public string InsertUpdatesRulesDataBal(CardSalePayoutRules RuleBo, string btntxt)
    {
        string cid = "";
        AgentAssigmentDAL AgentDal = new AgentAssigmentDAL();
        if (RuleBo.SPACIALCOMMISION == "")
        {
            RuleBo.SPACIALCOMMISION = "0";
        }
        try
        {
          cid = AgentDal.InsertUpdatesRulesDataDal(RuleBo, btntxt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return cid;
    }
    public DataTable FillPayoutBal(string searchstr, string entitycode)
    {
        AgentAssigmentDAL AgentDal = new AgentAssigmentDAL();
        try
        {
            return AgentDal.FillPayoutDal(searchstr, entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            AgentDal = null;
        }
    }
    #endregion
}
