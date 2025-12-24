using System;

/// <summary>
/// Summary description for AgentPaidAmount
/// </summary>
public class AgentPaidAmount
{
    #region CONSTRUCTOR
    public AgentPaidAmount()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PRIVATE VARIABLE
    string EntityCode = string.Empty;
    string AgentId = string.Empty;
    string transid = string.Empty;
    string policycardno = string.Empty;
    string totalamt = string.Empty;
    string paidamt = string.Empty;
    #endregion
    #region PROPERTIES
    public string ENTITYCODE
    {
        get { return EntityCode; }
        set { EntityCode = value; }
    }
    public string AGENTID
    {
        get { return AgentId; }
        set { AgentId = value; }
    }
    public string TRANSID
    {
        get { return transid; }
        set { transid = value; }
    }
    public string POLICYCARDNO
    {
        get { return policycardno; }
        set { policycardno = value; }
    }
    public string TOTALAMT
    {
        get { return totalamt; }
        set { totalamt = value; }
    }
    public string PAIDAMT
    {
        get { return paidamt; }
        set { paidamt = value; }
    }

    #endregion
}
