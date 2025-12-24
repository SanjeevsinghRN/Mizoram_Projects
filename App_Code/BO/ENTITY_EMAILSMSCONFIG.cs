using System;

public class ENTITY_EMAILSMSCONFIG
{
    public ENTITY_EMAILSMSCONFIG()
    {

    }

    string vsentas = string.Empty;
    string vsmtphost = string.Empty;
    int vsmtpport;
    string vsmtpuser = string.Empty;
    string vsmtppass = string.Empty;
    string vtestmail = string.Empty;
    string vitemail = string.Empty;
    string vsmsid = string.Empty;
    string vsmshost = string.Empty;
    int vsmsport;
    string vsmsademail = string.Empty;
    string vsmsuserid = string.Empty;
    string vsmspass = string.Empty;
    long vsmsmobile;
    string vUpdatedBy = string.Empty;
    string ventitycode = string.Empty;
    string vplatform = string.Empty;
    string vBtnType = string.Empty;

    #region PROPERTIES
    public string Sentas
    {
        get { return vsentas; }
        set { vsentas = value; }
    }
    public string SMTPHost
    {
        get { return vsmtphost; }
        set { vsmtphost = value; }
    }
    public int SMTPPort
    {
        get { return vsmtpport; }
        set { vsmtpport = value; }
    }
    public string SMTPUser
    {
        get { return vsmtpuser; }
        set { vsmtpuser = value; }
    }
    public string SMTPPass
    {
        get { return vsmtppass; }
        set { vsmtppass = value; }
    }
    public string TestMail
    {
        get { return vtestmail; }
        set { vtestmail = value; }
    }
    public string ITEmail
    {
        get { return vitemail; }
        set { vitemail = value; }
    }
    public string SMSID
    {
        get { return vsmsid; }
        set { vsmsid = value; }
    }
    public string SMSHost
    {
        get { return vsmshost; }
        set { vsmshost = value; }
    }
    public int SMSPort
    {
        get { return vsmsport; }
        set { vsmsport = value; }
    }
    public string SMSAdEmail
    {
        get { return vsmsademail; }
        set { vsmsademail = value; }
    }
    public string SMSUserid
    {
        get { return vsmsuserid; }
        set { vsmsuserid = value; }
    }
    public string SMSPass
    {
        get { return vsmspass; }
        set { vsmspass = value; }
    }
    public long SMSMobile
    {
        get { return vsmsmobile; }
        set { vsmsmobile = value; }
    }
    public string EntityCode
    {
        get { return ventitycode; }
        set { ventitycode = value; }
    }
    public string Platform
    {
        get { return vplatform; }
        set { vplatform = value; }
    }
    public string BtnType
    {
        get { return vBtnType; }
        set { vBtnType = value; }
    }
    public string UpdatedBy
    {
        get { return vUpdatedBy; }
        set { vUpdatedBy = value; }
    }
    #endregion
}
