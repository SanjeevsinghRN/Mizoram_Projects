using System;

/// <summary>
/// Summary description for HCBillDetailBO
/// </summary>
public class HCBillDetailBO
{
    #region CONSTRUCTOR
    public HCBillDetailBO()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PRIVATE VARIABLE
    private string _REFNO = string.Empty;
    private long _HID = 0;
    private string _SUMBIT_STATUS = string.Empty;
    private string _CURRENT_STATUS = string.Empty;
    private string _SUMBIT_BY = string.Empty;
    private string _PROVIDER_REMARKS = string.Empty;
    private string _HOSP_CODE = string.Empty;
    private double _TOTAL_BILL_AMOUNT = 0;

    private string _APPROVE_STATUS = string.Empty;
    private string _PAYER_REMARKS = string.Empty;
    private string _APPROVE_BY = string.Empty;
    private string _PAYER_CODE = string.Empty;

    private double _TOTAL_AMOUNT_PAYABLE = 0;
    private double _TOTAL_PACKAGE_RATE_APP = 0;
    private double _APPROVED_AMOUNT = 0;
    private string _APPROVED_AMOUNT_IN_WORDS = string.Empty;
    #endregion

    #region PUBLIC PROPERTIES
    public string REFNO
    {
        get { return _REFNO; }
        set { _REFNO = value; }
    }
    public long HID
    {
        get { return _HID; }
        set { _HID = value; }
    }
    public string SUMBIT_STATUS
    {
        get { return _SUMBIT_STATUS; }
        set { _SUMBIT_STATUS = value; }
    }
    public string CURRENT_STATUS
    {
        get { return _CURRENT_STATUS; }
        set { _CURRENT_STATUS = value; }
    }
    public string SUMBIT_BY
    {
        get { return _SUMBIT_BY; }
        set { _SUMBIT_BY = value; }
    }
    public string PROVIDER_REMARKS
    {
        get { return _PROVIDER_REMARKS; }
        set { _PROVIDER_REMARKS = value; }
    }
    public string HOSP_CODE
    {
        get { return _HOSP_CODE; }
        set { _HOSP_CODE = value; }
    }
    public double TOTAL_BILL_AMOUNT
    {
        get { return _TOTAL_BILL_AMOUNT; }
        set { _TOTAL_BILL_AMOUNT = value; }
    }
    public string APPROVE_STATUS
    {
        get { return _APPROVE_STATUS; }
        set { _APPROVE_STATUS = value; }
    }
    public string PAYER_REMARKS
    {
        get { return _PAYER_REMARKS; }
        set { _PAYER_REMARKS = value; }
    }
    public string APPROVE_BY
    {
        get { return _APPROVE_BY; }
        set { _APPROVE_BY = value; }
    }
    public string PAYER_CODE
    {
        get { return _PAYER_CODE; }
        set { _PAYER_CODE = value; }
    }
    public double TOTAL_AMOUNT_PAYABLE
    {
        get { return _TOTAL_AMOUNT_PAYABLE; }
        set { _TOTAL_AMOUNT_PAYABLE = value; }
    }
    public double TOTAL_PACKAGE_RATE_APP
    {
        get { return _TOTAL_PACKAGE_RATE_APP; }
        set { _TOTAL_PACKAGE_RATE_APP = value; }
    }
    public double APPROVED_AMOUNT 
    {
        get { return _APPROVED_AMOUNT; }
        set { _APPROVED_AMOUNT = value; }
    }
    public string APPROVED_AMOUNT_IN_WORDS
    {
        get { return _APPROVED_AMOUNT_IN_WORDS; }
        set { _APPROVED_AMOUNT_IN_WORDS = value; }
    }
    #endregion
}
