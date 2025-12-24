using System;

/// <summary>
/// Summary description for AgentPayOutInfoBO
/// </summary>
public class AgentPayOutInfoBO
{
    #region CONSTRUCTOR
    public AgentPayOutInfoBO()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PRIVATE VARIABLE
    string EntityCode = string.Empty;
    string AgentId = string.Empty;
    string Paidamt = string.Empty;
    string Tds = string.Empty;
    string Netamt = string.Empty;
    string PaymentMethod = string.Empty;
    string Cheque_Eft_no = string.Empty;
    string Cheque_Eft_Dt = string.Empty;
    string Remarks = string.Empty;
    string EnterBy = string.Empty;
    string EnterDate = string.Empty;
    string PaymentId= string.Empty;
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
    public string PAYMENTID
    {
        get { return PaymentId; }
        set { PaymentId = value; }
    }
    public string PAIDAMT
    {
        get { return Paidamt; }
        set { Paidamt = value; }
    }
    public string TDS
    {
        get { return Tds; }
        set { Tds = value; }
    }
    public string NETAMT
    {
        get { return Netamt; }
        set { Netamt = value; }
    }
    public string PAYMENTMETHOD
    {
        get { return PaymentMethod; }
        set { PaymentMethod = value; }
    }
    public string CHEQUE_EFT_NO
    {
        get { return Cheque_Eft_no; }
        set { Cheque_Eft_no = value; }
    }
    public string CHEQUE_EFT_DT
    {
        get { return Cheque_Eft_Dt; }
        set { Cheque_Eft_Dt = value; }
    }
    public string REMARKS
    {
        get { return Remarks; }
        set { Remarks = value; }
    }
    public string ENTRYBY
    {
        get { return EnterBy; }
        set { EnterBy = value; }
    }
    public string ENTRYDATE
    {
        get { return EnterDate; }
        set { EnterDate = value; }
    }
    #endregion
}
