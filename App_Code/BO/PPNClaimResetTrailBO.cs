using System;

public class PPNClaimResetTrailBO
{
    #region CONSTRUCTOR
    public PPNClaimResetTrailBO()
	{
 
    }
    #endregion

    #region PRIVATE VARIABLE
    string _RefNo = string.Empty;

    string _EntityCode = string.Empty;

    string _EntityName = string.Empty;

    string _UserId = string.Empty;

    string _UserName = string.Empty;

    string _UserRole = string.Empty;

    string _ResetDate = string.Empty;

    string _ResetType = string.Empty;

    #endregion

    #region PROPERTIES

    public string RefNo
    {
        get { return _RefNo; }
        set { _RefNo = value; }
    }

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

    public string UserId
    {
        get { return _UserId; }
        set { _UserId = value; }
    }

    public string UserName
    {
        get { return _UserName; }
        set { _UserName = value; }
    }

    public string UserRole
    {
        get { return _UserRole; }
        set { _UserRole = value; }
    }

    public string ResetDate
    {
        get { return _ResetDate; }
        set { _ResetDate = value; }
    }

    public string ResetType
    {
        get { return _ResetType; }
        set { _ResetType = value; }
    }
    #endregion
}
