using System;

/// <summary>
/// Summary description for MASTER_WEBFORMBO
/// </summary>
public class MASTER_WEBFORMBO
{
    #region CONSTRUCTOR
    public MASTER_WEBFORMBO()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PRIVATE VARIABLE
    string _ControlRolId = string.Empty;
    string _WebControlId = string.Empty;
    string _ControlType = string.Empty;
    string _DefaultControlValue = string.Empty;
    string _FromId = string.Empty;
    string _EntrBy = string.Empty;
    string _EntrDt = string.Empty;
    #endregion

    #region PROPERTIES
    public string ControlRolId
    {
        get { return _ControlRolId; }
        set { _ControlRolId = value; }
    }
    public string WebControlId
    {
        get { return _WebControlId; }
        set { _WebControlId = value; }
    }
    public string ControlType
    {
        get { return _ControlType; }
        set { _ControlType = value; }
    }
    public string DefaultControlValue
    {
        get { return _DefaultControlValue; }
        set { _DefaultControlValue = value; }
    }
    public string FromId 
    {
        get { return _FromId; }
        set { _FromId = value; }
    }
    public string EntrBy
    {
        get { return _EntrBy; }
        set { _EntrBy = value; }
    }
    public string EntrDt
    {
        get { return _EntrDt; }
        set { _EntrDt = value; }
    }
    #endregion
}
