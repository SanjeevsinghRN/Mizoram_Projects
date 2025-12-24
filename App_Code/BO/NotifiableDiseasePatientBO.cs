using System;

/// <summary>
/// Summary description for NotifiableDiseasePatientBO
/// </summary>
public class NotifiableDiseasePatientBO
{
    #region CONSTRUCTOR
    public NotifiableDiseasePatientBO()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PRIVATE VARIABLE
    string _RefNo = string.Empty;
    string _ReportId = string.Empty;
    string _HistoryId = string.Empty;
    string _PrTpaId = string.Empty;
    string _FamilyCardNo = string.Empty;
    string _AadharCardNo = string.Empty;
    string _PayerZone = string.Empty;
    string _FamilyCardType = string.Empty;
    string _FamilyType = string.Empty;
    int _EnrolmentType = 0;

    string _FamilyHeadName = string.Empty;
    string _PatientVillage = string.Empty;
    string _PatientTaluk = string.Empty;
    string _PatientDistrict = string.Empty;
    string _PatientState = string.Empty;
    string _PatientCountry = string.Empty;
    string _Pincode = string.Empty;
    string _Address = string.Empty;

    string _PatientName = string.Empty;
    string _FatherName = string.Empty;
    Int64 _Age = 0;
    string _AgeTime = string.Empty; 
    string _DOB = string.Empty;
    string _Gender = string.Empty;
    string _Caste = string.Empty;
    string _RelationWithHead = string.Empty;
    string _MaritalStatus = string.Empty;
    bool _IsChild = false;
    string _Mobile = string.Empty;
    string _Email = string.Empty;   
    
    string _Uploadfile1 = string.Empty;
    string _Uploadfile2 = string.Empty;
    string _Uploadfile3 = string.Empty;
    string _Uploadfile4 = string.Empty;
    string _Uploadfile5 = string.Empty;

    string _Uploadfile1Remarks = string.Empty;
    string _Uploadfile2Remarks = string.Empty;
    string _Uploadfile3Remarks = string.Empty;
    string _Uploadfile4Remarks = string.Empty;
    string _Uploadfile5Remarks = string.Empty;

    string _submitBy = string.Empty;
    string _submitDate = string.Empty;
    string _processedBy = string.Empty;
    string _processedDate = string.Empty;

    string _remarks = string.Empty;

    string _clinicalDiagnosis = string.Empty;
    string _labInvestigations = string.Empty;
    string _finalDiagnosis = string.Empty;
    string _doa = string.Empty;
    string _dod = string.Empty;
    string _conditionAtDischarge = string.Empty;
   
    //End
    #endregion

    #region PROPERTIES

    public string REFNO
    {
        get { return _RefNo; }
        set { _RefNo = value; }
    }

    public string REPORTID
    {
        get { return _ReportId; }
        set { _ReportId = value; }
    }

    public string HISTORYID
    {
        get { return _HistoryId; }
        set { _HistoryId = value; }
    }

    public string PR_TPAID
    {
        get { return _PrTpaId; }
        set { _PrTpaId = value; }
    }

    public string FAMILY_CARD_NO
    {
        get { return _FamilyCardNo; }
        set { _FamilyCardNo = value; }
    }

    public string AADHAR_CARD_NO
    {
        get { return _AadharCardNo; }
        set { _AadharCardNo = value; }
    }

    public string PAYER_ZONE
    {
        get { return _PayerZone; }
        set { _PayerZone = value; }
    }

    public string FAMILY_CARD_TYPE
    {
        get { return _FamilyCardType; }
        set { _FamilyCardType = value; }
    }

    public string FAMILY_TYPE
    {
        get { return _FamilyType; }
        set { _FamilyType = value; }
    }

    public int ENROLMENTTYPE
    {
        get { return _EnrolmentType; }
        set { _EnrolmentType = value; }
    }

    public string FAMILY_HEAD_NAME
    {
        get { return _FamilyHeadName; }
        set { _FamilyHeadName = value; }
    }
    public string PATIENT_VILLAGE
    {
        get { return _PatientVillage; }
        set { _PatientVillage = value; }
    }
    public string PATIENT_TALUK
    {
        get { return _PatientTaluk; }
        set { _PatientTaluk = value; }
    }
    public string PATIENT_DISTRICT
    {
        get { return _PatientDistrict; }
        set { _PatientDistrict = value; }
    }
    public string PATIENT_STATE
    {
        get { return _PatientState; }
        set { _PatientState = value; }
    }
    public string PATIENT_COUNTRY
    {
        get { return _PatientCountry; }
        set { _PatientCountry = value; }
    }
    public string PINCODE
    {
        get { return _Pincode; }
        set { _Pincode = value; }
    }
    public string ADDRESS
    {
        get { return _Address; }
        set { _Address = value; }
    }

    public string PATIENT_NAME
    {
        get { return _PatientName; }
        set { _PatientName = value; }
    }
    public string FATHER_NAME
    {
        get { return _FatherName; }
        set { _FatherName = value; }
    }
    public Int64 AGE
    {
        get { return _Age; }
        set { _Age = value; }
    }
    public string AGE_TIME
    {
        get { return _AgeTime; }
        set { _AgeTime = value; }
    }
    public string DATE_OF_BIRTH
    {
        get { return _DOB; }
        set { _DOB = value; }
    }
    public string GENDER
    {
        get { return _Gender; }
        set { _Gender = value; }
    }
    
    public string CASTE
    {
        get { return _Caste; }
        set { _Caste = value; }
    }
    public string RELATION_WITH_HEAD
    {
        get { return _RelationWithHead; }
        set { _RelationWithHead = value; }
    }

    public string MARITAL_STATUS
    {
        get { return _MaritalStatus; }
        set { _MaritalStatus = value; }
    }
    public bool IS_CHILD
    {
        get { return _IsChild; }
        set { _IsChild = value; }
    }
    public string MOBILE
    {
        get { return _Mobile; }
        set { _Mobile = value; }
    }
    public string EMAIL
    {
        get { return _Email; }
        set { _Email = value; }
    }

    public string UPLOAD_FILE1
    {
        get { return _Uploadfile1; }
        set { _Uploadfile1 = value; }
    }
    public string UPLOAD_FILE2
    {
        get { return _Uploadfile2; }
        set { _Uploadfile2 = value; }
    }
    public string UPLOAD_FILE3
    {
        get { return _Uploadfile3; }
        set { _Uploadfile3 = value; }
    }
    public string UPLOAD_FILE4
    {
        get { return _Uploadfile4; }
        set { _Uploadfile4 = value; }
    }
    public string UPLOAD_FILE5
    {
        get { return _Uploadfile5; }
        set { _Uploadfile5 = value; }
    }

    public string UPLOAD_FILE1_REMARKS
    {
        get { return _Uploadfile1Remarks; }
        set { _Uploadfile1Remarks = value; }
    }
    public string UPLOAD_FILE2_REMARKS
    {
        get { return _Uploadfile2Remarks; }
        set { _Uploadfile2Remarks = value; }
    }
    public string UPLOAD_FILE3_REMARKS
    {
        get { return _Uploadfile3Remarks; }
        set { _Uploadfile3Remarks = value; }
    }
    public string UPLOAD_FILE4_REMARKS
    {
        get { return _Uploadfile4Remarks; }
        set { _Uploadfile4Remarks = value; }
    }
    public string UPLOAD_FILE5_REMARKS
    {
        get { return _Uploadfile5Remarks; }
        set { _Uploadfile5Remarks = value; }
    }
    public string SUBMITTED_DATE
    {
        get { return _submitDate; }
        set { _submitDate = value; }
    }
    public string SUBMITTED_BY
    {
        get { return _submitBy; }
        set { _submitBy = value; }
    }

    public string REMARKS
    {
        get { return _remarks; }
        set { _remarks = value; }
    }

    public string CLINICALDIAGNOSIS
    {
        get { return _clinicalDiagnosis; }
        set { _clinicalDiagnosis = value; }
    }

    public string LABINVESTIGATIONS
    {
        get { return _labInvestigations; }
        set { _labInvestigations = value; }
    }

    public string FINALDIAGNOSIS
    {
        get { return _finalDiagnosis; }
        set { _finalDiagnosis = value; }
    }

    public string DOA
    {
        get { return _doa; }
        set { _doa = value; }
    }

    public string DOD
    {
        get { return _dod; }
        set { _dod = value; }
    }

    public string CONDITIONATDISCHARGE
    {
        get { return _conditionAtDischarge; }
        set { _conditionAtDischarge = value; }
    }
    
    //End
    #endregion
}
