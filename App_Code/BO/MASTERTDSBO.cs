using System;


/// <summary>
/// Summary description for MASTERTDSBO
/// </summary>
public class MASTERTDSBO
{
    #region CONSTRUCTOR
    public MASTERTDSBO()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PRIVATE VARIABLE
    string _EntityCode = string.Empty;
    string _TdsType = string.Empty;
    string _TsdDesc = string.Empty;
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
    public string TdsType
    {
        get { return _TdsType; }
        set { _TdsType = value; }
    }
    public string TdsDesc
    {
        get { return _TsdDesc; }
        set { _TsdDesc = value; }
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
