using System;

/// <summary>
/// Summary description for preauthDraftBO
/// </summary>
public class ExpenditureClosingBalanceBO
{
    #region CONSTRUCTOR
    public ExpenditureClosingBalanceBO()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    private string _REFNO = string.Empty;
    private string _ENTITYCODE = string.Empty;
    private string _SERVICE = string.Empty;
    private string _DISTRICT = string.Empty;
    private string _HOSPCODE = string.Empty;
    private string _DEPARTMENT = string.Empty;
    private string _CREATED_BY = string.Empty;
    private string _CREATED_ON = string.Empty;
    private string _CLOSINGBALANCE_DATE = string.Empty;
    private string _CLOSINGBALANCE_AMOUNT = string.Empty;
    private string _CLOSINGBALANCE_NO_OF_ACCOUNT = string.Empty;
    private string _CLOSINGBALANCE_REMARKS = string.Empty;

    public string REFNO
    {
        get { return _REFNO; }
        set { _REFNO = value; }
    }
    public string ENTITYCODE
    {
        get { return _ENTITYCODE; }
        set { _ENTITYCODE = value; }
    }
    public string SERVICE
    {
        get { return _SERVICE; }
        set { _SERVICE = value; }
    }
    public string DISTRICT
    {
        get { return _DISTRICT; }
        set { _DISTRICT = value; }
    }
    public string HOSPCODE
    {
        get { return _HOSPCODE; }
        set { _HOSPCODE = value; }
    }
    public string DEPARTMENT
    {
        get { return _DEPARTMENT; }
        set { _DEPARTMENT = value; }
    }
    public string CREATED_BY
    {
        get { return _CREATED_BY; }
        set { _CREATED_BY = value; }
    }
    public string CREATED_ON
    {
        get { return _CREATED_ON; }
        set { _CREATED_ON = value; }
    }
    public string CLOSINGBALANCE_DATE
    {
        get { return _CLOSINGBALANCE_DATE; }
        set { _CLOSINGBALANCE_DATE = value; }
    }
    public string CLOSINGBALANCE_AMOUNT
    {
        get { return _CLOSINGBALANCE_AMOUNT; }
        set { _CLOSINGBALANCE_AMOUNT = value; }
    }
    public string CLOSINGBALANCE_NO_OF_ACCOUNT
    {
        get { return _CLOSINGBALANCE_NO_OF_ACCOUNT; }
        set { _CLOSINGBALANCE_NO_OF_ACCOUNT = value; }
    }
    public string CLOSINGBALANCE_REMARKS
    {
        get { return _CLOSINGBALANCE_REMARKS; }
        set { _CLOSINGBALANCE_REMARKS = value; }
    }   
}
