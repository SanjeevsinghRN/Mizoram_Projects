using System;

public class MISDownloadTrailBO
{
    #region CONSTRUCTOR
    public MISDownloadTrailBO()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PRIVATE VARIABLE
    string _entitycode = string.Empty;
    string _userid = string.Empty;
    DateTime _DownloadTime;
    string _username = string.Empty;
    string _userrole = string.Empty;
    string _entityname = string.Empty;
    string _TimeFrom = string.Empty;
    string _TimeTo = string.Empty;
    string _ReqType = string.Empty;
    string _Payer = string.Empty;
    string _Provider = string.Empty;
    string _status = string.Empty;
   
    #endregion

    #region PROPERTY

    public string ENTITYCODE
    {
        get { return _entitycode; }
        set { _entitycode = value; }
    }

    public string USERID
    {
        get { return _userid; }
        set { _userid = value; }
    }

    public DateTime DOWNLOADTIME
    {
        get { return _DownloadTime; }
        set { _DownloadTime = value; }
    }
    
    public string USERNAME
    {
        get { return _username; }
        set { _username = value; }
    }

    public string USERROLE
    {
        get { return _userrole; }
        set { _userrole = value; }
    }

    public string ENTITYNAME
    {
        get { return _entityname; }
        set { _entityname = value; }
    }

    public string TIMEFROM
    {
        get { return _TimeFrom; }
        set { _TimeFrom = value; }
    }

    public string TIMETO
    {
        get { return _TimeTo; }
        set { _TimeTo = value; }
    }

    public string ReqType
    {
        get { return _ReqType; }
        set { _ReqType = value; }
    }

    public string PAYER
    {
        get { return _Payer; }
        set { _Payer = value; }
    }

    public string PROVIDER
    {
        get { return _Provider; }
        set { _Provider = value; }
    }
    public string STATUS
    {
        get { return _status; }
        set { _status = value; }
    }
    #endregion
}
