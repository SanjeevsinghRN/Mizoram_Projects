using System;

/// <summary>
/// Summary description for preauthDraftBO
/// </summary>
public class SuspiciousBO
{
    #region CONSTRUCTOR
    public SuspiciousBO()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    String _REFNO = String.Empty;
    String _CREATED_BY = String.Empty;
    String _CREATED_ON = String.Empty;
    String _SUSPICIOUS_DATE = String.Empty;
    String _SUSPICIOUS_TYPE = String.Empty;
    String _SUSPICIOUS_REMARKS = String.Empty;
    String _SUSPICIOUS_FILE1 = String.Empty;
    String _SUSPICIOUS_FILE2 = String.Empty;

    public string REFNO
    {
        get { return _REFNO; }
        set { _REFNO = value; }
    }
    public string CREATED_BY
    {
        get { return _CREATED_BY; }
        set { _CREATED_BY = value; }
    }

    public string CREATED_ON
    {
        get { return _CREATED_ON; }
        set { _CREATED_ON = value; }
    }
    public string SUSPICIOUS_DATE
    {
        get { return _SUSPICIOUS_DATE; }
        set { _SUSPICIOUS_DATE = value; }
    }
    public string SUSPICIOUS_TYPE
    {
        get { return _SUSPICIOUS_TYPE; }
        set { _SUSPICIOUS_TYPE = value; }
    }
    public string SUSPICIOUS_REMARKS
    {
        get { return _SUSPICIOUS_REMARKS; }
        set { _SUSPICIOUS_REMARKS = value; }
    }
    public string SUSPICIOUS_FILE1
    {
        get { return _SUSPICIOUS_FILE1; }
        set { _SUSPICIOUS_FILE1 = value; }
    }
    public string SUSPICIOUS_FILE2
    {
        get { return _SUSPICIOUS_FILE2; }
        set { _SUSPICIOUS_FILE2 = value; }
    }
}
