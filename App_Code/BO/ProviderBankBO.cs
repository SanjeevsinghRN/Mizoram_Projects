using System;

/// <summary>
/// Summary description for PROVIDER_BANKBO
/// </summary>
public class ProviderBankBO
{
    #region CONSTRUCTOR
    public ProviderBankBO()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PRIVATE VARIABLE
    string _ProviderCode = string.Empty;
    string _PayerCode = string.Empty;
    string _BankCode = string.Empty;
    string _IfscCode = string.Empty;
    string _AccType = string.Empty;
    string _AccTypeId = string.Empty;
    string _AccoNo = string.Empty;
    string _Beneficiary = string.Empty;
    string _PrimaryBank = string.Empty;
    string _PlatForm = string.Empty;
    string _UpdatedBy = string.Empty;
    #endregion

    #region PROPERTIES
    public string ProviderCode
    {
        get { return _ProviderCode; }
        set { _ProviderCode = value; }
    }
    public string PayerCode
    {
        get { return _PayerCode; }
        set { _PayerCode = value; }
    }
    public string BankCode
    {
        get { return _BankCode; }
        set { _BankCode = value; }
    }
    public string IfscCode
    {
        get { return _IfscCode; }
        set { _IfscCode = value; }
    }
    public string AccType
    {
        get { return _AccType; }
        set { _AccType = value; }
    }
    public string AccTypeId
    {
        get { return _AccTypeId; }
        set { _AccTypeId = value; }
    }
    public string AccoNo
    {
        get { return _AccoNo; }
        set { _AccoNo = value; }
    }
    public string Beneficiary
    {
        get { return _Beneficiary; }
        set { _Beneficiary = value; }
    }
    public string PrimaryBank
    {
        get { return _PrimaryBank; }
        set { _PrimaryBank = value; }
    }
    public string PlatForm
    {
        get { return _PlatForm; }
        set { _PlatForm = value; }
    }
    public string UpdatedBy
    {
        get { return _UpdatedBy; }
        set { _UpdatedBy = value; }
    }
    #endregion
}
