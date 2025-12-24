using System;
/// <summary>
/// Summary description for CardSalesBO
/// </summary>
public class CardSalesBO
{ 
   #region CONSTRUCTOR
	public CardSalesBO()
	{
		//
		// TODO: Add constructor logic here
		//
	}
   #endregion

    #region PRIVATE VARIABLE
    
     string CUSTOMER_NAME = string.Empty;
    double CUSTOMER_MOB = 0;
    string CUSTOMER_ADD = string.Empty;
    string CUSTOMER_EMAIL = string.Empty;
    string ENTITYCODE = string.Empty;
    string AGENTID = string.Empty;
    string INSCOMP_CODE = string.Empty;
    string POLICYID = string.Empty;
    double CARDPREMIUM = 0;
     string POLICYCARDNO = string.Empty;
    string SALECARDTYPE = string.Empty;
    double DISCOUNT = 0;
    double TAX = 0;
    double NET_PAYABLE = 0;
    string PAY_METHORD = string.Empty;
    string SALE_DATE = string.Empty;
    string SALE_REP_ID = string.Empty;
    string CREDITCARDNO = string.Empty;
    string EXP_DATE = string.Empty;
    string CARDTRANID = string.Empty;
    string SOLD = string.Empty;
    string MEMBTYPE = string.Empty;
    string CORPORATE = string.Empty;
    string MEMBSTATUS = string.Empty;
    string FROM_DATE = string.Empty;
    string TO_DATE = string.Empty;
    string BANKIFSC = string.Empty;
    double NET_PAYABLEAMT = 0;
    #endregion

    #region Propertiers
    public string _ENTITYCODE
    {
        get { return ENTITYCODE; }
        set { ENTITYCODE = value; }
    }
    public string _AGENTID
    {
        get { return AGENTID; }
        set { AGENTID = value; }
    }

    public string _INSCOMP_CODE
    {
        get { return INSCOMP_CODE; }
        set { INSCOMP_CODE = value; }
    }

    public string _POLICYID
    {
        get { return POLICYID; }
        set { POLICYID = value; }
    }


    public double _CARDPREMIUM
    {
        get { return CARDPREMIUM; }
        set { CARDPREMIUM = value; }
    }

    
    public string _POLICYCARDNO
    {
        get { return POLICYCARDNO; }
        set { POLICYCARDNO = value; }
    }

    public string _CUSTOMER_NAME
    {
        get { return CUSTOMER_NAME; }
        set { CUSTOMER_NAME = value; }
    }

    public double _CUSTOMER_MOB
    {
        get { return CUSTOMER_MOB; }
        set { CUSTOMER_MOB = value; }
    }

    public string _CUSTOMER_ADD
    {
        get { return CUSTOMER_ADD; }
        set { CUSTOMER_ADD = value; }
    }

    public string _CUSTOMER_EMAIL
    {
        get { return CUSTOMER_EMAIL; }
        set { CUSTOMER_EMAIL = value; }
    }

    public string _SALECARDTYPE
    {
        get { return SALECARDTYPE; }
        set { SALECARDTYPE = value; }
    }
    public double _DISCOUNT
    {
        get { return DISCOUNT; }
        set { DISCOUNT = value; }
    }

    public double _TAX
    {
        get { return TAX; }
        set { TAX = value; }
    }

    public double _NET_PAYABLE
    {
        get { return NET_PAYABLE; }
        set { NET_PAYABLE = value; }
    }
    public string _PAY_METHORD
    {
        get { return PAY_METHORD; }
        set { PAY_METHORD = value; }
    }

    public string _SALE_DATE
    {
        get { return SALE_DATE; }
        set { SALE_DATE = value; }
    }

    public string _SALE_REP_ID
    {
        get { return SALE_REP_ID; }
        set { SALE_REP_ID = value; }
    }
    public string _CREDITCARDNO
    {
        get { return CREDITCARDNO; }
        set { CREDITCARDNO = value; }
    }

    

    public string _CARDTRANID 
    {
        get { return CARDTRANID; }
        set { CARDTRANID = value; }
    }

    public string _EXP_DATE
    {
        get { return EXP_DATE; }
        set { EXP_DATE = value; }
    }
    public string _SOLD
    {
        get { return SOLD; }
        set { SOLD = value; }
    }

    public string _MEMBTYPE
    {
        get { return MEMBTYPE; }
        set { MEMBTYPE = value; }
    }

    public string _CORPORATE
    {
        get { return CORPORATE; }
        set { CORPORATE = value; }
    }
    public string _MEMBSTATUS
    {
        get { return MEMBSTATUS; }
        set { MEMBSTATUS = value; }
    }

    public string _FROM_DATE
    {
        get { return FROM_DATE; }
        set { FROM_DATE = value; }
    }
    public string _TO_DATE
    {
        get { return TO_DATE; }
        set { TO_DATE = value; }
    }

    public string _BANKIFSC
    {
        get { return BANKIFSC; }
        set { BANKIFSC = value; }
    }

    public double _NET_PAYABLEAMT
    {
        get { return NET_PAYABLEAMT; }
        set { NET_PAYABLEAMT = value; }
    }
    #endregion
}
