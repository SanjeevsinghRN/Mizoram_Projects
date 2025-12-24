using System;

/// <summary>
/// Summary description for HospitalBillPackageTPABO
/// </summary>
public class HospitalBillPackageTPABO
{

    #region CONSTRUCTOR
    public HospitalBillPackageTPABO()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PRIVATE VARIABLE
    string _PKGTPAID = string.Empty;

    string _PACKAGEID = string.Empty;

    string _TPAID = string.Empty;

    string _CORPID = string.Empty;

    double _TOTALCHARGE = 0;

    string _SDATE = string.Empty;

    string _EDATE = string.Empty;

    string _STATUS = string.Empty;

    string _ENTRYBY = string.Empty;

    string _ENTRYON = string.Empty;

    string _EN_DIS_BY = string.Empty;

    string _EN_DIS_DATE = string.Empty;

    string _ENTITYCODE = string.Empty;

    string _INSCOMP_CODE = string.Empty;

    string _ROOMTYPE = string.Empty;

    string _PACKAGEPRIORITY = string.Empty;

    string _EMPLOYMENTSTATUS = string.Empty;

    string _EMPLOYMENTGRADE = string.Empty;

    string _RELATION = string.Empty;
    #endregion

    #region PROPERTIES

    public string PKGTPAID
    {
        get { return _PKGTPAID; }
        set { _PKGTPAID = value; }
    }

    public string PACKAGEID
    {
        get { return _PACKAGEID; }
        set { _PACKAGEID = value; }
    }

    public string TPAID
    {
        get { return _TPAID; }
        set { _TPAID = value; }
    }
    public string CORPID
    {
        get { return _CORPID; }
        set { _CORPID = value; }
    }
    public double TOTALCHARGE
    {
        get { return _TOTALCHARGE; }
        set { _TOTALCHARGE = value; }
    }
    public string SDATE
    {
        get { return _SDATE; }
        set { _SDATE = value; }
    }
    public string EDATE
    {
        get { return _EDATE; }
        set { _EDATE = value; }
    }
    public string STATUS
    {
        get { return _STATUS; }
        set { _STATUS = value; }
    }
    public string ENTRYBY
    {
        get { return _ENTRYBY; }
        set { _ENTRYBY = value; }
    }
    public string ENTRYON
    {
        get { return _ENTRYON; }
        set { _ENTRYON = value; }
    }
    public string EN_DIS_BY
    {
        get { return _EN_DIS_BY; }
        set { _EN_DIS_BY = value; }
    }
    public string EN_DIS_DATE
    {
        get { return _EN_DIS_DATE; }
        set { _EN_DIS_DATE = value; }
    }
    public string ENTITYCODE
    {
        get { return _ENTITYCODE; }
        set { _ENTITYCODE = value; }
    }
    public string INSCOMP_CODE
    {
        get { return _INSCOMP_CODE; }
        set { _INSCOMP_CODE = value; }
    }
    public string ROOMTYPE
    {
        get { return _ROOMTYPE; }
        set { _ROOMTYPE = value; }
    }
    public string PACKAGEPRIORITY
    {
        get { return _PACKAGEPRIORITY; }
        set { _PACKAGEPRIORITY = value; }
    }
    public string EMPLOYMENTSTATUS
    {
        get { return _EMPLOYMENTSTATUS; }
        set { _EMPLOYMENTSTATUS = value; }
    }
    public string EMPLOYMENTGRADE
    {
        get { return _EMPLOYMENTGRADE; }
        set { _EMPLOYMENTGRADE = value; }
    }
    public string RELATION
    {
        get { return _RELATION; }
        set { _RELATION = value; }
    }
    #endregion
}
