using System;

/// <summary>
/// Summary description for PayerTDSMasterBO
/// </summary>
/// 

public class EPaymentTDSBO
{
    #region CONSTRUCTOR
    public EPaymentTDSBO()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PRIVATE VARIABLE
    string _Country = string.Empty;
    string _Finyearfrom = string.Empty;
    string _Finyearto = string.Empty;
    double _Tdswithpan = 0;
    double _Tdswithoutpan = 0;
    double _St = 0;
    double _Educess = 0;
    double _Othercess = 0;
    #endregion

    #region PROPERTIES
    public string Country
    {
        get { return _Country; }
        set { _Country = value; }
    }

    public string Finyearfrom
    {
        get { return _Finyearfrom; }
        set { _Finyearfrom = value; }
    }

    public string Finyearto
    {
        get { return _Finyearto; }
        set { _Finyearto = value; }
    }

    public double Tdswithpan
    {
        get { return _Tdswithpan; }
        set { _Tdswithpan = value; }
    }

    public double Tdswithoutpan
    {
        get { return _Tdswithoutpan; }
        set { _Tdswithoutpan = value; }
    }

    public double St
    {
        get { return _St; }
        set { _St = value; }
    }

    public double Educess
    {
        get { return _Educess; }
        set { _Educess = value; }
    }

    public double Othercess
    {
        get { return _Othercess; }
        set { _Othercess = value; }
    }

    #endregion

}
