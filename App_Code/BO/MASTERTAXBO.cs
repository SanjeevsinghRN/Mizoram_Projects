using System;


/// <summary>
/// Summary description for MASTERTAXBO
/// </summary>
public class MASTERTAXBO
{
    #region CONSTRUCTOR
    public MASTERTAXBO()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PRIVATE VARIABLE
    string _EntityCode = string.Empty;
    string _TaxType = string.Empty;
    string _TaxDesc = string.Empty;
    double _Rate1 = 0;
    double _Rate2 = 0;
    double _Rate3 = 0;
    double _Rate4 = 0;

    #endregion

    #region PROPERTIES
    public string EntityCode
    {
        get { return _EntityCode; }
        set { _EntityCode = value; }
    }
    public string TaxType
    {
        get { return _TaxType; }
        set { _TaxType = value; }
    }
    public string TaxDesc
    {
        get { return _TaxDesc; }
        set { _TaxDesc = value; }
    }
    public double Rate1
    {
        get { return _Rate1; }
        set { _Rate1 = value; }
    }
    public double Rate2
    {
        get { return _Rate2; }
        set { _Rate2 = value; }
    }
    public double Rate3
    {
        get { return _Rate3; }
        set { _Rate3 = value; }
    }
    public double Rate4
    {
        get { return _Rate4; }
        set { _Rate4 = value; }
    }
    #endregion
}
