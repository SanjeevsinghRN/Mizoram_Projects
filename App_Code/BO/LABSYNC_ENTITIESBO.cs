using System;

/// <summary>
/// Summary description for LABSYNC_ENTITIESBO
/// </summary>
/// 
[Serializable]
public class LABSYNC_ENTITIESBO
{
    #region CONSTRUCTOR
    public LABSYNC_ENTITIESBO()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PRIVATE VARIABLE
    string _EntityCode = string.Empty;
    string _EntityType = string.Empty;
    string _Country = string.Empty;
    string _Industry = string.Empty;
    string _SubIndustry = string.Empty;
    string _PanNo = string.Empty;
    string _Tanno = string.Empty;
    string _TaxRegNo = string.Empty;
    string _AltContactno = string.Empty;
    string _AltEmailId = string.Empty;
    string _AltAddress = string.Empty;
    string _Status = string.Empty;
    string _RegNoFrom = string.Empty;
    string _RegNoTo = string.Empty;
    #endregion

    #region PROPERTIES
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
    public string Country
    {
        get { return _Country; }
        set { _Country = value; }
    }
    public string Industry
    {
        get { return _Industry; }
        set { _Industry = value; }
    }
    public string SubIndustry
    {
        get { return _SubIndustry; }
        set { _SubIndustry = value; }
    }
    public string PanNo
    {
        get { return _PanNo; }
        set { _PanNo = value; }
    }
    public string Tanno
    {
        get { return _Tanno; }
        set { _Tanno = value; }
    }
    public string TaxRegNo
    {
        get { return _TaxRegNo; }
        set { _TaxRegNo = value; }
    }
    public string AltContactno
    {
        get { return _AltContactno; }
        set { _AltContactno = value; }
    }
    public string AltEmailId
    {
        get { return _AltEmailId; }
        set { _AltEmailId = value; }
    }
    public string AltAddress
    {
        get { return _AltAddress; }
        set { _AltAddress = value; }
    }
    public string Status
    {
        get { return _Status; }
        set { _Status = value; }
    }
    public string RegNoFrom
    {
        get { return _RegNoFrom; }
        set { _RegNoFrom = value; }
    }
    public string RegNoTo
    {
        get { return _RegNoTo; }
        set { _RegNoTo = value; }
    }
    #endregion
}
