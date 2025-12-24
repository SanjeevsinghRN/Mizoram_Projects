using System;


/// <summary>
/// Summary description for MASTERBANKBO
/// </summary>
public class MASTERBANKBO
{
    #region CONSTRUCTOR
    public MASTERBANKBO()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PRIVATE VARIABLE
    string _EntityCode = string.Empty;
    string _EntityName = string.Empty;
    string _Hno = string.Empty;
    string _Street = string.Empty;
    string _Loc = string.Empty;
    Int64 _AreaCode = 0;
    string _Phon1 = string.Empty;
    string _Phon2 = string.Empty;
    string _Fax = string.Empty;
    string _Email = string.Empty;
    string _WebAddress = string.Empty;
    string _EntryDt = string.Empty;
    string _BankId = string.Empty;
    string _IsSms = string.Empty;
    #endregion

    #region PROPERTIES
    public string EntityCode
    {
        get { return _EntityCode; }
        set { _EntityCode = value; }
    }
    public string EntityName
    {
        get { return _EntityName; }
        set { _EntityName = value; }
    }
    public string Hno
    {
        get { return _Hno; }
        set { _Hno = value; }
    }
    public string Street
    {
        get { return _Street; }
        set { _Street = value; }
    }
    public string Loc
    {
        get { return _Loc; }
        set { _Loc = value; }
    }
    public Int64 AreaCode
    {
        get { return _AreaCode; }
        set { _AreaCode = value; }
    }
    public string Phon1
    {
        get { return _Phon1; }
        set { _Phon1 = value; }
    }
    public string Phon2
    {
        get { return _Phon2; }
        set { _Phon2 = value; }
    }
    public string Fax
    {
        get { return _Fax; }
        set { _Fax = value; }
    }
    public string Email
    {
        get { return _Email; }
        set { _Email = value; }
    }
    public string WebAddress
    {
        get { return _WebAddress; }
        set { _WebAddress = value; }
    }
    public string EntryDt
    {
        get { return _EntryDt; }
        set { _EntryDt = value; }
    }
    public string BankId
    {
        get { return _BankId; }
        set { _BankId = value; }
    }
    public string IsSms
    {
        get { return _IsSms; }
        set { _IsSms = value; }
    }
    #endregion
}
