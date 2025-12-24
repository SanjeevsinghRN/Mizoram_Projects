using System;

/// <summary>
/// Summary description for PAYER_AGINGMASTER
/// </summary>
public class PAYER_AGINGMASTER
{
    #region CONSTRUCTOR
    public PAYER_AGINGMASTER()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PRIVATE VARIABLE
    string vEntitycode = string.Empty;
    string vType = string.Empty;
    string vPre_Green = string.Empty;
    string vPre_Pink = string.Empty;
    string vPre_Orange = string.Empty;
    string vCla_Green = string.Empty;
    string vCla_Pink = string.Empty;
    string vCla_Orange = string.Empty;
    string vEpay_Green = string.Empty;
    string vEpay_Pink = string.Empty;
    string vEpay_Orange = string.Empty;
    #endregion

    #region PROPERTIES
    public string Entitycode
    {
        get { return vEntitycode; }
        set { vEntitycode = value; }
    }
    public string Pre_Green
    {
        get { return vPre_Green; }
        set { vPre_Green = value; }
    }
    public string Pre_Orange
    {
        get { return vPre_Orange; }
        set { vPre_Orange = value; }
    }
    public string Pre_Pink
    {
        get { return vPre_Pink; }
        set { vPre_Pink = value; }
    }
    public string Cla_Green
    {
        get { return vCla_Green; }
        set { vCla_Green = value; }
    }
    public string Cla_Orange
    {
        get { return vCla_Orange; }
        set { vCla_Orange = value; }
    }
    public string Cla_Pink
    {
        get { return vCla_Pink; }
        set { vCla_Pink = value; }
    }
    public string Epay_Green
    {
        get { return vEpay_Green; }
        set { vEpay_Green = value; }
    }
    public string Epay_Orange
    {
        get { return vEpay_Orange; }
        set { vEpay_Orange = value; }
    }
    public string Epay_Pink
    {
        get { return vEpay_Pink; }
        set { vEpay_Pink = value; }
    }
    public string Type
    {
        get { return vType; }
        set { vType = value; }
    }
    #endregion
}
