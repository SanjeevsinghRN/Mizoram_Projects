using System;

/// <summary>
/// Summary description for CardSalePayoutRules
/// </summary>
public class CardSalePayoutRules
{
    #region CONSTRUCTOR
    public CardSalePayoutRules()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PRIVATE VARIABLE
    string EntityCode = string.Empty;
    string AgentId = string.Empty;
    string InscompCode = string.Empty;
    string PolicyId = string.Empty;
    string CommisionType = string.Empty;
    string SalrCardType = string.Empty;
    string CardNewSale = string.Empty;
    string CardRenewSale = string.Empty;
    string CardToupSale = string.Empty;
    string Spacialcommision = string.Empty;
    string FromDate = string.Empty;
    string ToDate = string.Empty;
    string CreatedBy = string.Empty;
    string CreatedDate = string.Empty;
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
    public string INSCOMPCODE
    {
        get { return InscompCode; }
        set { InscompCode = value; }
    }
    public string POLICYID
    {
        get { return PolicyId; }
        set { PolicyId = value; }
    }
    public string COMMISIONTYPE
    {
        get { return CommisionType; }
        set { CommisionType = value; }
    }
    public string SALECARDTYPE
    {
        get { return SalrCardType; }
        set { SalrCardType = value; }
    }
    public string CARDNEWSALE
    {
        get { return CardNewSale; }
        set { CardNewSale = value; }
    }
    public string CARDRENEWSALE
    {
        get { return CardRenewSale; }
        set { CardRenewSale = value; }
    }
    public string CARDTOUPSALE
    {
        get { return CardToupSale; }
        set { CardToupSale = value; }
    }
    public string SPACIALCOMMISION
    {
        get { return Spacialcommision; }
        set { Spacialcommision = value; }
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
    public string CREATEBY
    {
        get { return CreatedBy; }
        set { CreatedBy = value; }
    }
    public string CREATEDDATE
    {
        get { return CreatedDate; }
        set { CreatedDate = value; }
    }


    #endregion
}
