using System;


/// <summary>
/// Summary description for AutoEmailAffBO
/// </summary>
public class AutoEmailAffBO
{
    #region CONSTRUCTOR
    public AutoEmailAffBO()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PRIVATE VARIABLE

    string _PayerCode = string.Empty;
    string _SchemeCode = string.Empty;
    bool _AutoEmail;
    string _FromEmail = string.Empty;
    string _ToEmail = string.Empty;
    string _GovEmail = string.Empty;
    string _UiicEmail = string.Empty;
    string _UpdatedBy = string.Empty;
    string _ReportType = string.Empty;
    #endregion

    #region PROPERTIES

    public string PayerCode
    {
        get { return _PayerCode; }
        set { _PayerCode = value; }
    }
    public string SchemeCode
    {
        get { return _SchemeCode; }
        set { _SchemeCode = value; }
    }
    public string FromEmail
    {
        get { return _FromEmail; }
        set { _FromEmail = value; }
    }
    public string ToEmail
    {
        get { return _ToEmail; }
        set { _ToEmail = value; }
    }
    public string GovEmail
    {
        get { return _GovEmail; }
        set { _GovEmail = value; }
    }
    public string UiicEmail
    {
        get { return _UiicEmail; }
        set { _UiicEmail = value; }
    }
    public string UpdatedBy
    {
        get { return _UpdatedBy; }
        set { _UpdatedBy = value; }
    }
    public bool AutoEmail
    {
        get { return _AutoEmail; }
        set { _AutoEmail = value; }
    }
    public string ReportType
    {
        get { return _ReportType; }
        set { _ReportType = value; }
    }
    #endregion
}
