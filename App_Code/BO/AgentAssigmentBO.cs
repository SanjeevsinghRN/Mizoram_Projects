using System;

/// <summary>
/// Summary description for AgentAssigmentBO
/// </summary>
public class AgentAssigmentBO
{
    #region CONSTRUCTOR
    public AgentAssigmentBO()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PRIVATE VARIABLE

   string EntityCode=string.Empty;
   string AgentId=string.Empty;
   string BranchCode=string.Empty;
   string InscompCode=string.Empty;
   string PolicyId=string.Empty;
   string CardPremium=string.Empty;
   string CardSumAssure=string.Empty;
   string FromDate=string.Empty;
   string ToDate=string.Empty;
   string PolicyCardNo=string.Empty;
    string AssignBy = string.Empty;
   //string Sold=string.Empty;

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
     public string BRANCH_CODE 
    {
        get { return BranchCode; }
        set { BranchCode = value; }
    }
     public string INSCOMP_CODE
    {
        get { return InscompCode; }
        set { InscompCode = value; }
    }
     public string POLICYID
    {
        get { return PolicyId; }
        set { PolicyId = value; }
    }
     public string CARDPREMIUM
    {
        get { return CardPremium; }
        set { CardPremium = value; }
    }
     public string CARDSUMASSURE
    {
        get { return CardSumAssure; }
        set { CardSumAssure = value; }
    }
     public string FROMDATE 
    {
        get { return FromDate; }
        set { FromDate = value; }
    }
     public string TODATE  
    {
        get { return ToDate; }
        set { ToDate = value; }
    }
     public string POLICYCARDNO   
    {
        get { return PolicyCardNo; }
        set { PolicyCardNo = value; }
    }
    public string ASSIGNBY
    {
        get { return AssignBy; }
        set { AssignBy = value; }
    }
    #endregion
}
