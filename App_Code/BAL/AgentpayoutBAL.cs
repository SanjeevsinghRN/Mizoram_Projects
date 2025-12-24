using System;
using System.Data;
using System.Collections;

/// <summary>
/// Summary description for AgentpayoutBAL
/// </summary>
public class AgentpayoutBAL
{
    #region PRIVATE FIELDS
    AgentPayoutDAL Agentpayout = new AgentPayoutDAL();
    #endregion

    #region CONSTRUCTOR
    public AgentpayoutBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public DataTable FillPayoutPaymentBal(string agentid)
    {
        DataTable dt = new DataTable();
        try
        {
            dt = Agentpayout.FillPayoutPaymentDal(agentid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }
    public void AgentpaidamountBal(AgentPaidAmount AGENTPAID, string userid)
    {
        try
        {
            if (AGENTPAID.TOTALAMT == "")
            {
                AGENTPAID.TOTALAMT = "0";
            }
            Agentpayout.AgentpaidamountDal( AGENTPAID, userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    public void InsertPayOutComisionBal(AgentPayOutInfoBO AgentPaid)
    {
        try
        {
            Agentpayout.InsertPayOutComisionDal(AgentPaid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    public DataTable FillPayoutComisionBal(string entityCode,string Agentid)
    {
        DataTable dt = new DataTable();
        try
        {
            dt = Agentpayout.FillPayoutComisionDal(entityCode, Agentid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }
    public void InsertPayoutBal(AgentPaidAmount AgentAmount, string userid)
    {
        AgentPayoutDAL agentdal = new AgentPayoutDAL();
        try
        {
            agentdal.InsertPayoutDal(AgentAmount, userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    #endregion

}
