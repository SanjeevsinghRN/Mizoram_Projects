using System;

/// <summary>
/// Summary description for PayerBankBO
/// </summary>
public class PayerBankAccountBO
{
    #region CONSTRUCTOR
    public PayerBankAccountBO()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PRIVATE VARIABLE

    string _Payercode = string.Empty;

    string _Bankcode = string.Empty;
    string _Ifsccode = string.Empty;
    string _Acctype = string.Empty;
    string _Accno = string.Empty;
    string _Beneficiary = string.Empty;
    string _Bankmgr = string.Empty;
    string _Mgrphone = string.Empty;
    string _Mgremail = string.Empty;
    string _Fmphone = string.Empty;//for there 
    string _Fmemail = string.Empty;
    string _Primarybank = string.Empty;
    string _Platform = string.Empty;
    string _Fmemail1 = string.Empty;
    string _Fmemail2 = string.Empty;
    string _Fmemail3 = string.Empty;
    string _Fmemail4 = string.Empty;
    int _IndPymtConf = 0;
    string _Bankcode2 = string.Empty;
    string _Ifsccode2 = string.Empty;
    string _Acctype2 = string.Empty;
    string _Accno2 = string.Empty;
    string _Beneficiary2 = string.Empty;
    string _Bankmgr2 = string.Empty;
    string _Mgrphone2 = string.Empty;
    string _Mgremail2 = string.Empty;
    string _Fm2phone2 = string.Empty;
    string _Fm2email2 = string.Empty;
    string _Fmemail21 = string.Empty;
    string _Fmemail22 = string.Empty;
    string _Fmemail23 = string.Empty;
    string _Fmemail24 = string.Empty;

    string _Bankcode3 = string.Empty;
    string _Ifsccode3 = string.Empty;
    string _Acctype3 = string.Empty;
    string _Accno3 = string.Empty;
    string _Beneficiary3 = string.Empty;
    string _Bankmgr3 = string.Empty;
    string _Mgrphone3 = string.Empty;
    string _Mgremail3 = string.Empty;
    string _Fm3phone3 = string.Empty;
    string _Fm3email3 = string.Empty;
    string _Fmemail31 = string.Empty;
    string _Fmemail32 = string.Empty;
    string _Fmemail33 = string.Empty;
    string _Fmemail34 = string.Empty;

    string _Bankcode4 = string.Empty;
    string _Ifsccode4 = string.Empty;
    string _Acctype4 = string.Empty;
    string _Accno4 = string.Empty;
    string _Beneficiary4 = string.Empty;
    string _Bankmgr4 = string.Empty;
    string _Mgrphone4 = string.Empty;
    string _Mgremail4 = string.Empty;
    string _Fm4phone4 = string.Empty;
    string _Fm4email4 = string.Empty;
    string _Fmemail41 = string.Empty;
    string _Fmemail42 = string.Empty;
    string _Fmemail43 = string.Empty;
    string _Fmemail44 = string.Empty;

    string _Bankcode5 = string.Empty;
    string _Ifsccode5 = string.Empty;
    string _Acctype5 = string.Empty;
    string _Accno5 = string.Empty;
    string _Beneficiary5 = string.Empty;
    string _Bankmgr5 = string.Empty;
    string _Mgrphone5 = string.Empty;
    string _Mgremail5 = string.Empty;
    string _Fm5phone5 = string.Empty;
    string _Fm5email5 = string.Empty;
    string _Fmemail51 = string.Empty;
    string _Fmemail52 = string.Empty;
    string _Fmemail53 = string.Empty;
    string _Fmemail54 = string.Empty;

    string _RecordType = string.Empty;
    string _CountryCode = string.Empty;
    string _CityCode = string.Empty;
    string _Currency = string.Empty;
    Int64 _FmZoneZroup = 0;

    #endregion

    #region PROPERTIES
    public string Payercode
    {
        get { return _Payercode; }
        set { _Payercode = value; }
    }
    public string Bankcode
    {
        get { return _Bankcode; }
        set { _Bankcode = value; }
    }
    public string Ifsccode
    {
        get { return _Ifsccode; }
        set { _Ifsccode = value; }
    }
    public string Beneficiary
    {
        get { return _Beneficiary; }
        set { _Beneficiary = value; }
    }
    public string Accno
    {
        get { return _Accno; }
        set { _Accno = value; }
    }
    public string Acctype
    {
        get { return _Acctype; }
        set { _Acctype = value; }
    }
    public string Bankmgr
    {
        get { return _Bankmgr; }
        set { _Bankmgr = value; }
    }
    public string Mgrphone
    {
        get { return _Mgrphone; }
        set { _Mgrphone = value; }
    }
    public string Mgremail
    {
        get { return _Mgremail; }
        set { _Mgremail = value; }
    }
    public string Fmphone
    {
        get { return _Fmphone; }
        set { _Fmphone = value; }
    }
    public string Fmemail
    {
        get { return _Fmemail; }
        set { _Fmemail = value; }
    }
    public string Primarybank
    {
        get { return _Primarybank; }
        set { _Primarybank = value; }
    }
    public string Platform
    {
        get { return _Platform; }
        set { _Platform = value; }
    }

    public string Fmemail1 { get { return _Fmemail1; } set { _Fmemail1 = value; } }
    public string Fmemail2 { get { return _Fmemail2; } set { _Fmemail2 = value; } }
    public string Fmemail3 { get { return _Fmemail3; } set { _Fmemail3 = value; } }
    public string Fmemail4 { get { return _Fmemail4; } set { _Fmemail4 = value; } }
    public int IndPymtConf { get { return _IndPymtConf; } set { _IndPymtConf = value; } }

    public string Bankcode2 { get { return _Bankcode2; } set { _Bankcode2 = value; } }
    public string Ifsccode2 { get { return _Ifsccode2; } set { _Ifsccode2 = value; } }
    public string Beneficiary2 { get { return _Beneficiary2; } set { _Beneficiary2 = value; } }
    public string Accno2 { get { return _Accno2; } set { _Accno2 = value; } }
    public string Acctype2 { get { return _Acctype2; } set { _Acctype2 = value; } }
    public string Bankmgr2 { get { return _Bankmgr2; } set { _Bankmgr2 = value; } }
    public string Mgremail2 { get { return _Mgremail2; } set { _Mgremail2 = value; } }

    public string Bankcode3 { get { return _Bankcode3; } set { _Bankcode3 = value; } }
    public string Ifsccode3 { get { return _Ifsccode3; } set { _Ifsccode3 = value; } }
    public string Beneficiary3 { get { return _Beneficiary3; } set { _Beneficiary3 = value; } }
    public string Accno3 { get { return _Accno3; } set { _Accno3 = value; } }
    public string Acctype3 { get { return _Acctype3; } set { _Acctype3 = value; } }
    public string Bankmgr3 { get { return _Bankmgr3; } set { _Bankmgr3 = value; } }
    public string Mgremail3 { get { return _Mgremail3; } set { _Mgremail3 = value; } }

    public string Bankcode4 { get { return _Bankcode4; } set { _Bankcode4 = value; } }
    public string Ifsccode4 { get { return _Ifsccode4; } set { _Ifsccode4 = value; } }
    public string Beneficiary4 { get { return _Beneficiary4; } set { _Beneficiary4 = value; } }
    public string Accno4 { get { return _Accno4; } set { _Accno4 = value; } }
    public string Acctype4 { get { return _Acctype4; } set { _Acctype4 = value; } }
    public string Bankmgr4 { get { return _Bankmgr4; } set { _Bankmgr4 = value; } }
    public string Mgremail4 { get { return _Mgremail4; } set { _Mgremail4 = value; } }

    public string Bankcode5 { get { return _Bankcode5; } set { _Bankcode5 = value; } }
    public string Ifsccode5 { get { return _Ifsccode5; } set { _Ifsccode5 = value; } }
    public string Beneficiary5 { get { return _Beneficiary5; } set { _Beneficiary5 = value; } }
    public string Accno5 { get { return _Accno5; } set { _Accno5 = value; } }
    public string Acctype5 { get { return _Acctype5; } set { _Acctype5 = value; } }
    public string Bankmgr5 { get { return _Bankmgr5; } set { _Bankmgr5 = value; } }
    public string Mgremail5 { get { return _Mgremail5; } set { _Mgremail5 = value; } }

    public string Fm2phone2 { get { return _Fm2phone2; } set { _Fm2phone2 = value; } }
    public string Fm2email2 { get { return _Fm2email2; } set { _Fm2email2 = value; } }
    public string Fm3phone3 { get { return _Fm3phone3; } set { _Fm3phone3 = value; } }
    public string Fm3email3 { get { return _Fm3email3; } set { _Fm3email3 = value; } }
    public string Fm4phone4 { get { return _Fm4phone4; } set { _Fm4phone4 = value; } }
    public string Fm4email4 { get { return _Fm4email4; } set { _Fm4email4 = value; } }
    public string Fm5phone5 { get { return _Fm5phone5; } set { _Fm5phone5 = value; } }
    public string Fm5email5 { get { return _Fm5email5; } set { _Fm5email5 = value; } }

    public string Fmemail21 { get { return _Fmemail21; } set { _Fmemail21 = value; } }
    public string Fmemail22 { get { return _Fmemail22; } set { _Fmemail22 = value; } }
    public string Fmemail23 { get { return _Fmemail23; } set { _Fmemail23 = value; } }
    public string Fmemail24 { get { return _Fmemail24; } set { _Fmemail24 = value; } }

    public string Fmemail31 { get { return _Fmemail31; } set { _Fmemail31 = value; } }
    public string Fmemail32 { get { return _Fmemail32; } set { _Fmemail32 = value; } }
    public string Fmemail33 { get { return _Fmemail33; } set { _Fmemail33 = value; } }
    public string Fmemail34 { get { return _Fmemail34; } set { _Fmemail34 = value; } }

    public string Fmemail41 { get { return _Fmemail41; } set { _Fmemail41 = value; } }
    public string Fmemail42 { get { return _Fmemail42; } set { _Fmemail42 = value; } }
    public string Fmemail43 { get { return _Fmemail43; } set { _Fmemail43 = value; } }
    public string Fmemail44 { get { return _Fmemail44; } set { _Fmemail44 = value; } }

    public string Fmemail51 { get { return _Fmemail51; } set { _Fmemail51 = value; } }
    public string Fmemail52 { get { return _Fmemail52; } set { _Fmemail52 = value; } }
    public string Fmemail53 { get { return _Fmemail53; } set { _Fmemail53 = value; } }
    public string Fmemail54 { get { return _Fmemail54; } set { _Fmemail54 = value; } }

    public string RecordType { get { return _RecordType; } set { _RecordType = value; } }
    public string CountryCode { get { return _CountryCode; } set { _CountryCode = value; } }
    public string CityCode { get { return _CityCode; } set { _CityCode = value; } }
    public string Currency { get { return _Currency; } set { _Currency = value; } }
    public Int64 FmZoneZroup { get { return _FmZoneZroup; } set { _FmZoneZroup = value; } }
    #endregion

}
