using System;

public class OtherDuductionBO
{
    #region PRIVATE VARIABLE
    string _PayerCode = string.Empty;
    string _ProviderOwnership = string.Empty;
    string _ProviderCode = string.Empty;
    string _DeductionType = string.Empty;
    double _DeductionPerc;
    string _UpdatedOn = string.Empty;
    string _UpdatedBy = string.Empty;
    string _RefNoPrefix = string.Empty;
    #endregion

	public OtherDuductionBO()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    #region PROPERTIES

    public string PayerCode
    {
        get { return _PayerCode; }
        set { _PayerCode = value; }
    }
    public string ProviderOwnership
    {
        get { return _ProviderOwnership; }
        set { _ProviderOwnership = value; }
    }
    public string ProviderCode
    {
        get { return _ProviderCode; }
        set { _ProviderCode = value; }
    }
    public string DeductionType
    {
        get { return _DeductionType; }
        set { _DeductionType = value; }
    }
    public double DeductionPerc
    {
        get { return _DeductionPerc; }
        set { _DeductionPerc = value; }
    }
    public string UpdatedOn
    {
        get { return _UpdatedOn; }
        set { _UpdatedOn = value; }
    }
    public string UpdatedBy
    {
        get { return _UpdatedBy; }
        set { _UpdatedBy = value; }
    }
    public string RefNoPrefix
    {
        get
        {
            return _RefNoPrefix;

        }
        set
        {
            _RefNoPrefix = value;
        }
    }
    #endregion
}
