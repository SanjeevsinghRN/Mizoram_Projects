using System;

/// <summary>
/// Summary description for HignEndDraftBO
/// </summary>
public class HighEndDraftBO
{
    #region CONSTRUCTOR
    public HighEndDraftBO()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PRIVATE VARIABLE
    string _tpaRequest = string.Empty;
    string _MeetingDate = string.Empty;
    string _Refno = string.Empty;
    string _HistoryId = string.Empty;
    string _PrTpaId = string.Empty;
    string _FamilyCardNo = string.Empty;
    string _AadharCardNo = string.Empty;
    string _TpaCode = string.Empty;
    string _HospCode = string.Empty;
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
    string _Uploadfile6 = string.Empty;

    string _Uploadfile1Remarks = string.Empty;
    string _Uploadfile2Remarks = string.Empty;
    string _Uploadfile3Remarks = string.Empty;
    string _Uploadfile4Remarks = string.Empty;
    string _Uploadfile5Remarks = string.Empty;
    string _Uploadfile6Remarks = string.Empty;

    string _submitBy = string.Empty;
    string _submitDate = string.Empty;
    string _processedBy = string.Empty;
    string _processedDate = string.Empty;

    string _remarks = string.Empty;

    string _PackagePro = string.Empty;
    string _PackageRate = string.Empty;

    string _DonorName = string.Empty;
    string _DonorFatherName = string.Empty;
    string _DonorRelation = string.Empty;
    string _DonorDOB = string.Empty;
    Int64 _DonorAge = 0;
    string _DonorAgeTime = string.Empty;
    string _DonorGender = string.Empty;

    string _TransplantType = string.Empty;

    string _Consultant1 = string.Empty;
    string _Consultant2 = string.Empty;
    string _Consultant3 = string.Empty;
    string _Consultant4 = string.Empty;
    string _Consultant5 = string.Empty;
    string _Consultant6 = string.Empty;

    string _CM_CELL_PETITION_NO = string.Empty;
    string _PRESENTING_COMPLAINT = string.Empty;
    string _SIGNIFICANT_PAST_ILLNESS = string.Empty;
    string _POSITIVE_CLINICAL_FINDINGS = string.Empty;
    string _PROVISIONAL_DIAGNOSIS = string.Empty;
    string _INVESTIGATION_DIAGNOSIS = string.Empty;
    string _DECLARTION_BY_TREATING_CONSULTANT = string.Empty;
    string _BENEFICIARY_FINANCIAL_ASSESSMENT_REPORT = string.Empty;

    string _MEETING_HELDAT_ID = string.Empty;

    string _BMT_SETTING = string.Empty;
    string _BMT_TYPE = string.Empty;
    string _BMT_SUBTYPE = string.Empty;
    string _STAGE_SETTING = string.Empty;
    string _STAGE_LEVEL = string.Empty;
    string _STAGE = string.Empty;
    //End
    #endregion

    #region PROPERTIES  

    public string TPA_REQUEST
    {
        get { return _tpaRequest; }
        set { _tpaRequest = value; }

    }

    public string COMMITTEE_MEETING_DATE
    {
        get { return _MeetingDate; }
        set { _MeetingDate = value; }

    }
    public string REFNO
    {
        get { return _Refno; }
        set { _Refno = value; }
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

    public string TPA_CODE
    {
        get { return _TpaCode; }
        set { _TpaCode = value; }
    }

    public string HOSP_CODE
    {
        get { return _HospCode; }
        set { _HospCode = value; }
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
    public string UPLOAD_FILE6
    {
        get { return _Uploadfile6; }
        set { _Uploadfile6 = value; }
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
    public string UPLOAD_FILE6_REMARKS
    {
        get { return _Uploadfile6Remarks; }
        set { _Uploadfile6Remarks = value; }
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

    public string PACKAGE_PRO
    {
        get { return _PackagePro; }
        set { _PackagePro = value; }
    }

    public string PACKAGE_RATE
    {
        get { return _PackageRate; }
        set { _PackageRate = value; }
    }

    public string DONOR_NAME
    {
        get { return _DonorName; }
        set { _DonorName = value; }
    }

    public string DONOR_FATHERNAME
    {
        get { return _DonorFatherName; }
        set { _DonorFatherName = value; }
    }

    public string DONOR_RELATION
    {
        get { return _DonorRelation; }
        set { _DonorRelation = value; }
    }

    public string DONOR_DATE_OF_BIRTH
    {
        get { return _DonorDOB; }
        set { _DonorDOB = value; }
    }

    public Int64 DONOR_AGE
    {
        get { return _DonorAge; }
        set { _DonorAge = value; }
    }

    public string DONOR_AGE_TIME
    {
        get { return _DonorAgeTime; }
        set { _DonorAgeTime = value; }
    }

    public string DONOR_GENDER
    {
        get { return _DonorGender; }
        set { _DonorGender = value; }
    }

    public string TRANSPLANT_TYPE
    {
        get { return _TransplantType; }
        set { _TransplantType = value; }
    }

    public string CONSULTANT1
    {
        get { return _Consultant1; }
        set { _Consultant1 = value; }
    }

    public string CONSULTANT2
    {
        get { return _Consultant2; }
        set { _Consultant2 = value; }
    }

    public string CONSULTANT3
    {
        get { return _Consultant3; }
        set { _Consultant3 = value; }
    }

    public string CONSULTANT4
    {
        get { return _Consultant4; }
        set { _Consultant4 = value; }
    }

    public string CONSULTANT5
    {
        get { return _Consultant5; }
        set { _Consultant5 = value; }
    }

    public string CONSULTANT6
    {
        get { return _Consultant6; }
        set { _Consultant6 = value; }
    }

    public string CM_CELL_PETITION_NO
    {
        get { return _CM_CELL_PETITION_NO; }
        set { _CM_CELL_PETITION_NO = value; }
    }
    public string PRESENTING_COMPLAINT
    {
        get { return _PRESENTING_COMPLAINT; }
        set { _PRESENTING_COMPLAINT = value; }
    }
    public string SIGNIFICANT_PAST_ILLNESS
    {
        get { return _SIGNIFICANT_PAST_ILLNESS; }
        set { _SIGNIFICANT_PAST_ILLNESS = value; }
    }
    public string POSITIVE_CLINICAL_FINDINGS
    {
        get { return _POSITIVE_CLINICAL_FINDINGS; }
        set { _POSITIVE_CLINICAL_FINDINGS = value; }
    }
    public string PROVISIONAL_DIAGNOSIS
    {
        get { return _PROVISIONAL_DIAGNOSIS; }
        set { _PROVISIONAL_DIAGNOSIS = value; }
    }
    public string INVESTIGATION_DIAGNOSIS
    {
        get { return _INVESTIGATION_DIAGNOSIS; }
        set { _INVESTIGATION_DIAGNOSIS = value; }
    }

    public string DECLARTION_BY_TREATING_CONSULTANT
    {
        get { return _DECLARTION_BY_TREATING_CONSULTANT; }
        set { _DECLARTION_BY_TREATING_CONSULTANT = value; }
    }
    public string BENEFICIARY_FINANCIAL_ASSESSMENT_REPORT
    {
        get { return _BENEFICIARY_FINANCIAL_ASSESSMENT_REPORT; }
        set { _BENEFICIARY_FINANCIAL_ASSESSMENT_REPORT = value; }
    }

    public string MEETING_HELDAT_ID
    {
        get { return _MEETING_HELDAT_ID; }
        set { _MEETING_HELDAT_ID = value; }
    }

    public string BMT_SETTING
    {
        get { return _BMT_SETTING; }
        set { _BMT_SETTING = value; }
    }
    public string BMT_TYPE
    {
        get { return _BMT_TYPE; }
        set { _BMT_TYPE = value; }
    }
    public string BMT_SUBTYPE
    {
        get { return _BMT_SUBTYPE; }
        set { _BMT_SUBTYPE = value; }
    }
    public string STAGE_SETTING
    {
        get { return _STAGE_SETTING; }
        set { _STAGE_SETTING = value; }
    }
    public string STAGE_LEVEL
    {
        get { return _STAGE_LEVEL; }
        set { _STAGE_LEVEL = value; }
    }
    public string STAGE
    {
        get { return _STAGE; }
        set { _STAGE = value; }
    }
    //End
    #endregion
}
