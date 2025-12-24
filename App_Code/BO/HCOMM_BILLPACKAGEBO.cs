using System;

/// <summary>
/// Summary description for HCOMM_BILLPACKAGEBO
/// </summary>
public class HCOMM_BILLPACKAGEBO
{
    #region CONSTRUCTOR
    public HCOMM_BILLPACKAGEBO()
	{
    }
    #endregion

    #region PRIVATE VARIABLE
    string _PACKAGENAME = string.Empty;
    string _PackageID = string.Empty;
    string _SPECIALITY = string .Empty;
    string _WardType = string.Empty;
    double _TotalCharge = 0;
    string _DESCRIPTION = string.Empty;
    string _ENTRYBY = string.Empty;
    string _ENTITYCODE = string.Empty;
    string _OPTYPE = string.Empty;
    #endregion

    #region PROPERTIES
    public string PACKAGENAME
    {
        get { return _PACKAGENAME; }
        set { _PACKAGENAME = value; }
    }
    public string PackageID
    {
        get { return _PackageID; }
        set { _PackageID = value; }
    }
    public string SPECIALITY
    {
        get { return _SPECIALITY; }
        set { _SPECIALITY = value; }
    }

    public string WardType
    {
        get { return _WardType; }
        set { _WardType = value; }
    }
    public double TotalCharge
    {
        get { return _TotalCharge; }
        set { _TotalCharge = value; }
    }
    public string DESCRIPTION
    {
        get { return _DESCRIPTION; }
        set { _DESCRIPTION = value; }
    }
    public string ENTRYBY
    {
        get { return _ENTRYBY; }
        set { _ENTRYBY = value; }
    }
    public string ENTITYCODE
    {
     get { return _ENTITYCODE; }
     set { _ENTITYCODE = value; }
    }
    public string OPTYPE
    {
        get { return _OPTYPE; }
        set { _OPTYPE = value; }
    }
    #endregion
}
