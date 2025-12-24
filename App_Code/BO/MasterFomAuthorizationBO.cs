using System;

/// <summary>
/// Summary description for MASTER_FORM_AUTHORIZATIONBO
/// </summary>
public class MasterFomAuthorizationBO
{
    #region CONSTRUCTOR
    public MasterFomAuthorizationBO()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PRIVATE VARIABLE
    string _AuthId = string.Empty;
    string _EntityCode = string.Empty;
    string _EntityType = string.Empty;
    string _UserRole = string.Empty;
    string _FromId = string.Empty;
    string _ControlId = string.Empty;
    string _AuthStatus = string.Empty;
    string _EntryBy = string.Empty;
    string _EntryDt = string.Empty;
    #endregion

    #region PROPERTIES
    public string AuthId
    {
        get { return _AuthId; }
        set { _AuthId = value; }
    } 
    public string EntityCode
    {
        get { return _EntityCode; }
        set { _EntityCode = value; }
    }
    public string EntityType
    {
        get { return _EntityType; }
        set { _EntityType = value; }
    }
    public string UserRole
    {
        get { return _UserRole; }
        set { _UserRole = value; }
    }
    public string FromId
    {
        get { return _FromId; }
        set { _FromId = value; }
    }
    public string ControlId
    {
        get { return _ControlId; }
        set { _ControlId = value; }
    }
    public string AuthStatus
    {
        get { return _AuthStatus; }
        set { _AuthStatus = value; }
    }
    public string EntryBy
    {
        get { return _EntryBy; }
        set { _EntryBy = value; }
    }
    public string EntryDt
    {
        get { return _EntryDt; }
        set { _EntryDt = value; }
    } 
    #endregion
}
