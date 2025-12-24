using System;


/// <summary>
/// Summary description for HealthCampBillRequestBO
/// </summary>
public class HealthCampBillRequestBO
{

    #region CONSTRUCTOR
    public HealthCampBillRequestBO()
    {

    }
    #endregion

    #region PRIVATE FIELDS
    string _REFNO = string.Empty;
    int _HID = 0;
    int _PROVIDER_FUNCTIONARIES_ID = 0;
    int _SPECIALISTS_DETAILS_ID = 0;
    int _SPECIALIST_ID = 0;
    int _SPECIALITY_ID = 0;
    int _StaffID = 0;
    int _ITEM_NAME_ID=0;
    int _ITEM_PURPOSE_ID = 0;
    int _NOS = 0;
    int _DRUG_LIST_MASTER_ID = 0;
    string _STRENGTH = string.Empty;
    string _QUANTITY = string.Empty;
    string _CREATED_BY = string.Empty;
    string _DepartmentID = string.Empty;
    string _STAFF_NAME = string.Empty;
    string _JOB_ROLE = string.Empty;
    string _QUALIFICATION = string.Empty;
    string _EXPERIENCE = string.Empty;
    string _CONTRACT_TYPE = string.Empty;
    string _MOBILE_NO = string.Empty;
    string _REMARKS = string.Empty;
    #endregion

    #region PROPERTY
    public string REFNO
    {
        get { return _REFNO; }
        set { _REFNO = value; }
    }
    public int HID 
    {
        get { return _HID; }
        set { _HID = value; }
    }
    public int PROVIDER_FUNCTIONARIES_ID
    {
        get { return _PROVIDER_FUNCTIONARIES_ID; }
        set { _PROVIDER_FUNCTIONARIES_ID = value; }
    }
    public int SPECIALISTS_DETAILS_ID  
    {
        get { return _SPECIALISTS_DETAILS_ID; }
        set { _SPECIALISTS_DETAILS_ID = value; }
    }
    public int SPECIALIST_ID 
    {
        get { return _SPECIALIST_ID; }
        set { _SPECIALIST_ID = value; }
    }
    public int SPECIALITY_ID
    {
        get { return _SPECIALITY_ID; }
        set { _SPECIALITY_ID = value; }
    }
    public int StaffID 
    {
        get { return _StaffID; }
        set { _StaffID = value; }
    }
    public int ITEM_NAME_ID
    {
        get { return _ITEM_NAME_ID; }
        set { _ITEM_NAME_ID = value; }
    }
    public int ITEM_PURPOSE_ID
    {
        get { return _ITEM_PURPOSE_ID; }
        set { _ITEM_PURPOSE_ID = value; }
    }
    public int NOS
    {
        get { return _NOS; }
        set { _NOS = value; }
    }
    public int DRUG_LIST_MASTER_ID 
    {
        get { return _DRUG_LIST_MASTER_ID; }
        set { _DRUG_LIST_MASTER_ID = value; }
    }
    public string STRENGTH
    {
        get { return _STRENGTH; }
        set { _STRENGTH = value; }
    }
    public string QUANTITY 
    {
        get { return _QUANTITY; }
        set { _QUANTITY = value; }
    }

    public string CREATED_BY 
    {
        get { return _CREATED_BY; }
        set { _CREATED_BY = value; }
    }

    public string DepartmentID 
    {
        get { return _DepartmentID; }
        set { _DepartmentID = value; }
    }

    public string STAFF_NAME
    {
        get { return _STAFF_NAME; }
        set { _STAFF_NAME = value; }
    }

    public string JOB_ROLE
    {
        get { return _JOB_ROLE; }
        set { _JOB_ROLE = value; }
    }

    public string QUALIFICATION 
    {
        get { return _QUALIFICATION; }
        set { _QUALIFICATION = value; }
    }

    public string EXPERIENCE
    {
        get { return _EXPERIENCE; }
        set { _EXPERIENCE = value; }
    }

    public string CONTRACT_TYPE 
    {
        get { return _CONTRACT_TYPE; }
        set { _CONTRACT_TYPE = value; }
    }

    public string MOBILE_NO
    {
        get { return _MOBILE_NO; }
        set { _MOBILE_NO = value; }
    }

    public string REMARKS
    {
        get { return _REMARKS; }
        set { _REMARKS = value; }
    }
    #endregion
}
