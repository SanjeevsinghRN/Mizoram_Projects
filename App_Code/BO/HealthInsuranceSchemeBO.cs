using System;

/// <summary>
/// Summary description for HealthInsuranceSchemeBO
/// </summary>
public class HealthInsuranceSchemeBO
{
    #region CONSTRUCTOR
	public HealthInsuranceSchemeBO()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PRIVATE VARIABLE
    String _ENTITYCODE = String.Empty;
    String _SCHEMEID = String.Empty;
    String _HEALTHSCHEME = String.Empty;
    String _FROMDATE = String.Empty;
    String _TODATE = String.Empty;
    double _SUM_ASSURED= 0;
    String _STATE = String.Empty;
    String _REMARKS = String.Empty;
    String _UPDATEBY = String.Empty;
    String _UPDATEON= String.Empty;
    string _GROUPPOLICYNO = string.Empty;
    double _BUFFERCOVERAGE = 0;
    int _UID = 0;
    #endregion

     #region PROPERTY
    public string ENTITYCODE
    {
        get { return _ENTITYCODE; }
        set { _ENTITYCODE = value; }
    }

    public string SCHEMEID
    {
        get { return _SCHEMEID; }
        set { _SCHEMEID = value; }
    }

    public string HEALTHSCHEME
    {
        get { return _HEALTHSCHEME; }
        set { _HEALTHSCHEME = value; }
    }

    public string FROMDATE 
    {
        get { return _FROMDATE; }
        set { _FROMDATE = value; }
    }

    public string TODATE 
    {
        get { return _TODATE; }
        set { _TODATE = value; }
    }

    public double SUM_ASSURED
    {
        get { return _SUM_ASSURED; }
        set { _SUM_ASSURED = value; }
    }

    public string STATE
    {
        get { return _STATE; }
        set { _STATE = value; }
    }

    public string REMARKS
    {
        get { return _REMARKS; }
        set { _REMARKS = value; }
    }

    public string UPDATEBY
    {
        get { return _UPDATEBY; }
        set { _UPDATEBY = value; }
    }

    public string UPDATEON
    {
        get { return _UPDATEON; }
        set { _UPDATEON = value; }
    }

    public string GROUPPOLICYNO
    {
        get { return _GROUPPOLICYNO; }
        set { _GROUPPOLICYNO = value; }
    }
    public double BUFFERCOVERAGE
    {
        get { return _BUFFERCOVERAGE; }
        set { _BUFFERCOVERAGE = value; }
    }
    public int UID
    {
        get { return _UID; }
        set { _UID = value; }
    }

   #endregion

}
