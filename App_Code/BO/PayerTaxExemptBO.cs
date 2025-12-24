using System;

/// <summary>
/// Summary description for PAYER_TAXEXEMPTBO
/// </summary>
/// 
[Serializable]
public class PayerTaxExemptBO
{
    #region CONSTRUCTOR
    public PayerTaxExemptBO()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PRIVATE VARIABLE
    string _PayerCode = string.Empty;
    string _ProviderCode = string.Empty;
    string _TatExempt = string.Empty;
    string _TaxExemptreason = string.Empty;
    string _FromDate = string.Empty;
    string _Todate = string.Empty;
    string _UpdatedBy = string.Empty;
    string _ZoneGroupID = string.Empty;
    double _ExemptLimit = 0;
    double _TdsPersent = 0;
    double _ExemptedAmount = 0;
    #endregion

    #region PROPERTIES
    public string PayerCode
    {
        get { return _PayerCode; }
        set { _PayerCode = value; }
    }
    public string ProviderCode
    {
        get { return _ProviderCode; }
        set { _ProviderCode = value; }
    }
    public string TatExempt
    {
        get { return _TatExempt; }
        set { _TatExempt = value; }
    }
    public string TaxExemptreason
    {
        get { return _TaxExemptreason; }
        set { _TaxExemptreason = value; }
    }
    public string FromDate
    {
        get { return _FromDate; }
        set { _FromDate = value; }
    }
    public string Todate
    {
        get { return _Todate; }
        set { _Todate = value; }
    }
    public string UpdatedBy
    {
        get { return _UpdatedBy; }
        set { _UpdatedBy = value; }
    }
    public string ZoneGroupID
    {
        get { return _ZoneGroupID; }
        set { _ZoneGroupID = value; }
    }
    public double ExemptLimit
    {
        get { return _ExemptLimit; }
        set { _ExemptLimit = value; }
    }
    public double TdsPersent
    {
        get { return _TdsPersent; }
        set { _TdsPersent = value; }
    }
    public double ExemptedAmount
    {
        get { return _ExemptedAmount; }
        set { _ExemptedAmount = value; }
    }

    #endregion
}
