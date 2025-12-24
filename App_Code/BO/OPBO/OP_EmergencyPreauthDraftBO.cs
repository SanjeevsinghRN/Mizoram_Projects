using System;


/// <summary>
/// Summary description for EmergencyPreauthDraftBO
/// </summary>
public class OPEmergencyPreauthDraftBO
{
    #region CONSTRUCTOR
    public OPEmergencyPreauthDraftBO()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PRIVATE VARIABLE
    string _REFNO = string.Empty;
	string _HOSPCODE = string.Empty;
	string _HOSPNAME = string.Empty;
	string _TPACODE = string.Empty;
	string _CURRENTSTATUS = string.Empty;
	string _PATIENTNAME = string.Empty;
    Int64 _AGE = 0;
	string _DATEOFBIRTH = string.Empty;
	string _GENDER = string.Empty;
	string _FAMILYHEADNAME = string.Empty;
	string _PAYERZONE = string.Empty;
	string _FAMILYTYPE = string.Empty;
	string _FAMILYCARDTYPE = string.Empty;
	string _FAMILYCARDNO = string.Empty;
	string _CASTE = string.Empty;
	string _RELATIONWITHHEAD = string.Empty;
	string _CARDISSUEDATE = string.Empty;
	string _DATEREPORTINGNWH = string.Empty;
	string _MARITALSTATUS = string.Empty;
    bool _ISCHILD = false;
	string _MOBILE = string.Empty;
	string _EMAIL = string.Empty;
	string _PATIENTIPNO = string.Empty;
	string _ADDRESS = string.Empty;
	string _PATIENTVILLAGE = string.Empty;
	string _PATIENTDISTRICT = string.Empty;
	string _PATIENTSTATE = string.Empty;
	string _PATIENTCOUNTRY = string.Empty;
	string _PINCODE = string.Empty;
	string _INSURANCECOMPCODE = string.Empty;
	string _REFERALTYPE = string.Empty;
	string _DATEOFREFERAL = string.Empty;
	string _REFERRERREMARKS = string.Empty;
	string _SUBMITDATE = string.Empty;
	string _CREATEDBY = string.Empty;
	string _REFERALID = string.Empty;
	string _agetime = string.Empty;
	string _PATIENTTALUK = string.Empty;
	string _PROCESSEDBY = string.Empty;
	string _PROCESSEDTIME = string.Empty;
	string _CANCELREMARKS = string.Empty;
	string _PRTPAID = string.Empty;
	string _ADATE = string.Empty;
	string _PDIAGNOSIS1 = string.Empty;
    //Added by Karthick Aadhar Card No on 19/01/2015
    string _AadharCardNo = string.Empty;
    string _CallerPhoneNo = string.Empty;

    string _ReferredHospitalName = string.Empty;
    string _ReferredHospital = string.Empty;
    string _Ref_HospitalLocation = string.Empty;
    string _Ref_HospitalAddress = string.Empty;
    string _Ref_HospitalContactNo = string.Empty;
    string _Ref_Doctor = string.Empty;
    string _Ref_DoctorRegistrationNumber = string.Empty;
    #endregion

    #region PROPERTIES
    public string REFNO
    {
        get { return _REFNO; }
        set { _REFNO = value; }
    }
    public string HOSPCODE
    {
        get { return _HOSPCODE; }
        set { _HOSPCODE = value; }
    }
    public string HOSPNAME
    {
        get { return _HOSPNAME; }
        set { _HOSPNAME = value; }
    }
    public string TPACODE
    {
        get { return _TPACODE; }
        set { _TPACODE = value; }
    }
    public string CURRENTSTATUS
    {
        get { return _CURRENTSTATUS; }
        set { _CURRENTSTATUS = value; }
    }
    public string PATIENTNAME
    {
        get { return _PATIENTNAME; }
        set { _PATIENTNAME = value; }
    }
    public Int64 AGE
    {
        get { return _AGE; }
        set { _AGE = value; }
    }
    public string DATEOFBIRTH
    {
        get { return _DATEOFBIRTH; }
        set { _DATEOFBIRTH = value; }
    }
    public string GENDER
    {
        get { return _GENDER; }
        set { _GENDER = value; }
    }
    public string FAMILYHEADNAME
    {
        get { return _FAMILYHEADNAME; }
        set { _FAMILYHEADNAME = value; }
    }
    public string PAYERZONE
    {
        get { return _PAYERZONE; }
        set { _PAYERZONE = value; }
    }
    public string FAMILYTYPE
    {
        get { return _FAMILYTYPE; }
        set { _FAMILYTYPE = value; }
    }
    public string FAMILYCARDTYPE
    {
        get { return _FAMILYCARDTYPE; }
        set { _FAMILYCARDTYPE = value; }
    }
    public string FAMILYCARDNO
    {
        get { return _FAMILYCARDNO; }
        set { _FAMILYCARDNO = value; }
    }
    public string CASTE
    {
        get { return _CASTE; }
        set { _CASTE = value; }
    }
    public string RELATIONWITHHEAD
    {
        get { return _RELATIONWITHHEAD; }
        set { _RELATIONWITHHEAD = value; }
    }
    public string CARDISSUEDATE
    {
        get { return _CARDISSUEDATE; }
        set { _CARDISSUEDATE = value; }
    }
    public string DATEREPORTINGNWH
    {
        get { return _DATEREPORTINGNWH; }
        set { _DATEREPORTINGNWH = value; }
    }
    public string MARITALSTATUS
    {
        get { return _MARITALSTATUS; }
        set { _MARITALSTATUS = value; }
    }
    public bool ISCHILD
    {
        get { return _ISCHILD; }
        set { _ISCHILD = value; }
    }
    public string MOBILE
    {
        get { return _MOBILE; }
        set { _MOBILE = value; }
    }
    public string EMAIL
    {
        get { return _EMAIL; }
        set { _EMAIL = value; }
    }
    public string PATIENTIPNO
    {
        get { return _PATIENTIPNO; }
        set { _PATIENTIPNO = value; }
    }
    public string ADDRESS
    {
        get { return _ADDRESS; }
        set { _ADDRESS = value; }
    }
    public string PATIENTVILLAGE
    {
        get { return _PATIENTVILLAGE; }
        set { _PATIENTVILLAGE = value; }
    }
    public string PATIENTDISTRICT
    {
        get { return _PATIENTDISTRICT; }
        set { _PATIENTDISTRICT = value; }
    }
    public string PATIENTSTATE
    {
        get { return _PATIENTSTATE; }
        set { _PATIENTSTATE = value; }
    }
    public string PATIENTCOUNTRY
    {
        get { return _PATIENTCOUNTRY; }
        set { _PATIENTCOUNTRY = value; }
    }
    public string PINCODE
    {
        get { return _PINCODE; }
        set { _PINCODE = value; }
    }
    public string INSURANCECOMPCODE
    {
        get { return _INSURANCECOMPCODE; }
        set { _INSURANCECOMPCODE = value; }
    }
    public string REFERALTYPE
    {
        get { return _REFERALTYPE; }
        set { _REFERALTYPE = value; }
    }
    public string DATEOFREFERAL
    {
        get { return _DATEOFREFERAL; }
        set { _DATEOFREFERAL = value; }
    }
    public string REFERRERREMARKS
    {
        get { return _REFERRERREMARKS; }
        set { _REFERRERREMARKS = value; }
    }
    public string SUBMITDATE
    {
        get { return _SUBMITDATE; }
        set { _SUBMITDATE = value; }
    }
    public string CREATEDBY
    {
        get { return _CREATEDBY; }
        set { _CREATEDBY = value; }
    }
    public string REFERALID
    {
        get { return _REFERALID; }
        set { _REFERALID = value; }
    }
    public string agetime
    {
        get { return _agetime; }
        set { _agetime = value; }
    }
    public string PATIENTTALUK
    {
        get { return _PATIENTTALUK; }
        set { _PATIENTTALUK = value; }
    }
    public string PROCESSEDBY
    {
        get { return _PROCESSEDBY; }
        set { _PROCESSEDBY = value; }
    }
    public string PROCESSEDTIME
    {
        get { return _PROCESSEDTIME; }
        set { _PROCESSEDTIME = value; }
    }
    public string CANCELREMARKS
    {
        get { return _CANCELREMARKS; }
        set { _CANCELREMARKS = value; }
    }
    public string PRTPAID
    {
        get { return _PRTPAID; }
        set { _PRTPAID = value; }
    }
    public string ADATE
    {
        get { return _ADATE; }
        set { _ADATE = value; }
    }
    public string PDIAGNOSIS1
    {
        get { return _PDIAGNOSIS1; }
        set { _PDIAGNOSIS1 = value; }
    }

    //Added by Karthick Aadhar Card No on 19/01/2015
    public string AADHARCARDNO
    {
        get { return _AadharCardNo; }
        set { _AadharCardNo = value; }
    }

    public string CALLERPHONENO
    {
        get { return _CallerPhoneNo; }
        set { _CallerPhoneNo = value; }
    }

    public string ReferredHospitalName
    {
        get { return _ReferredHospitalName; }
        set { _ReferredHospitalName = value; }
    }
    public string ReferredHospital
    {
        get { return _ReferredHospital; }
        set { _ReferredHospital = value; }
    }
    public string Ref_HospitalLocation
    {
        get { return _Ref_HospitalLocation; }
        set { _Ref_HospitalLocation = value; }
    }
    public string Ref_HospitalAddress
    {
        get { return _Ref_HospitalAddress; }
        set { _Ref_HospitalAddress = value; }
    }
    public string Ref_HospitalContactNo
    {
        get { return _Ref_HospitalContactNo; }
        set { _Ref_HospitalContactNo = value; }
    }
    public string Ref_Doctor
    {
        get { return _Ref_Doctor; }
        set { _Ref_Doctor = value; }
    }
    public string Ref_DoctorRegistrationNumber
    {
        get { return _Ref_DoctorRegistrationNumber; }
        set { _Ref_DoctorRegistrationNumber = value; }
    }
    #endregion
}
