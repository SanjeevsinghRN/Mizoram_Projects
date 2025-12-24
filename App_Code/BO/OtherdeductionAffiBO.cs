using System;

public class OtherdeductionAffiBO
{
	public OtherdeductionAffiBO()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    #region PRIVATE VARIABLE
    string _Entitycode = string.Empty;
    string _BankCode = string.Empty;
    string _AccoNo = string.Empty;
    string _Deductiontype = string.Empty;
    string _Zonegroup = string.Empty;
    string _UpdatedBy = string.Empty;
    #endregion

    #region PROPERTIES

    public string Entitycode
    {
        get { return _Entitycode; }
        set { _Entitycode = value; }
    }
    public string BankCode
    {
        get { return _BankCode; }
        set { _BankCode = value; }
    }
    public string AccoNo
    {
        get { return _AccoNo; }
        set { _AccoNo = value; }
    }
    public string Deductiontype
    {
        get { return _Deductiontype; }
        set { _Deductiontype = value; }
    }
    public string Zonegroup
    {
        get { return _Zonegroup; }
        set { _Zonegroup = value; }
    }
    public string UpdatedBy
    {
        get { return _UpdatedBy; }
        set { _UpdatedBy = value; }
    }
   
    #endregion

}
