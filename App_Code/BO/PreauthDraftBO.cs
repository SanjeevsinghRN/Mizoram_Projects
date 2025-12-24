using System;

/// <summary>
/// Summary description for preauthDraftBO
/// </summary>
public class PreauthDraftBO
{
    #region CONSTRUCTOR
    public PreauthDraftBO()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PRIVATE VARIABLE
    string _Refno = string.Empty;
    string _HospCode = string.Empty;
    string _TpaCode = string.Empty;
    string _CurrentStatus = string.Empty;
    string _PatientName = string.Empty;
    Int64 _Age = 0;
    string _AgeTime = string.Empty; 
    string _DOB = string.Empty;
    string _Gender = string.Empty;
    string _FamilyHeadName = string.Empty;
    string _PayerZone = string.Empty;
    string _FamilyType = string.Empty;
    string _FamilyCardType = string.Empty;
    string _FamilyCardNo = string.Empty;
    string _Caste = string.Empty;
    string _RelationWithHead = string.Empty;
    string _CardIssueDate = string.Empty;
    string _DateReportingNwh = string.Empty;
    string _MaritalStatus = string.Empty;
    bool _IsChild = false;
    string _Mobile = string.Empty;
    string _Email = string.Empty;
    string _PrTpaId = string.Empty;
    string _PatientIpNo = string.Empty;
    string _Address = string.Empty;
    string _PatientVillage = string.Empty;
    string _PatientDistrict = string.Empty;
    string _PatientState = string.Empty;
    string _PatientCountry = string.Empty;
    string _PatientTaluk = string.Empty;
    string _Pincode = string.Empty;
    string _InsuranceCompCode = string.Empty;
    string _ReferalType = string.Empty;
    string _DateOfReferal = string.Empty;
    string _ReferalId = string.Empty;
    string _ReferrerRemarks = string.Empty;
    string _UPloadfile1 = string.Empty;
    string _UPloadfile2 = string.Empty;
    string _UPloadfile1Remarks = string.Empty;
    string _UPloadfile2Remarks = string.Empty;
    string _submitDate = string.Empty;
    string _createdBy = string.Empty;
    
    //Added By Nithya on 22-04-2014: Health camp
    string _AttendeeName = string.Empty;
    string _AttendeeVilage = string.Empty;
    string _AttendeeHosp = string.Empty;
    int _AttendeeID;
    int _EnrolmentType = 0; //Added by Nithya on 19/11/2014 - enrolment type
    //Added by Karthick Aadhar Card No on 19/01/2015
    string _AadharCardNo = string.Empty;
    int _IsAadharValidated = 0;
    string _AadharSeeding = string.Empty;
    int _PmjayFlag = 0; //Added by Nithya on 27/12/2018
    //End
    #endregion

    #region PROPERTIES
    public string REFNO
    {
        get { return _Refno; }
        set { _Refno = value; }
    }
    public string HOSPCODE
    {
        get { return _HospCode; }
        set { _HospCode = value; }
    }
    public string TPACODE
    {
        get { return _TpaCode; }
        set { _TpaCode = value; }
    }
    public string CURRENTSTATUS
    {
        get { return _CurrentStatus; }
        set { _CurrentStatus = value; }
    }
    public string PATIENTNAME
    {
        get { return _PatientName; }
        set { _PatientName = value; }
    }
    public Int64 AGE
    {
        get { return _Age; }
        set { _Age = value; }
    }
    public string AGETIME
    {
        get { return _AgeTime; }
        set { _AgeTime = value; }
    }
    public string DOB
    {
        get { return _DOB; }
        set { _DOB = value; }
    }
    public string GENDER
    {
        get { return _Gender; }
        set { _Gender = value; }
    }
    public string FAMILYHEADNAME
    {
        get { return _FamilyHeadName; }
        set { _FamilyHeadName = value; }
    }
    public string PAYERZONE
    {
        get { return _PayerZone; }
        set { _PayerZone = value; }
    }
    public string FAMILYTYPE
    {
        get { return _FamilyType; }
        set { _FamilyType = value; }
    }
    public string FAMILYCARDTYPE
    {
        get { return _FamilyCardType; }
        set { _FamilyCardType = value; }
    }
    public string FAMILYCARDNO
    {
        get { return _FamilyCardNo; }
        set { _FamilyCardNo = value; }
    }
    public string CASTE
    {
        get { return _Caste; }
        set { _Caste = value; }
    }
    public string RELATIONWITHHEAD
    {
        get { return _RelationWithHead; }
        set { _RelationWithHead = value; }
    }
    public string CARDISSUEDATE
    {
        get { return _CardIssueDate; }
        set { _CardIssueDate = value; }
    }
    public string DATEREPORTINGNWH
    {
        get { return _DateReportingNwh; }
        set { _DateReportingNwh = value; }
    }
    public string MARITALSTATUS
    {
        get { return _MaritalStatus; }
        set { _MaritalStatus = value; }
    }
    public bool ISCHILD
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
    public string PRTPAID
    {
        get { return _PrTpaId; }
        set { _PrTpaId = value; }
    }
    public string PATIENTIPNO
    {
        get { return _PatientIpNo; }
        set { _PatientIpNo = value; }
    }
    public string ADDRESS
    {
        get { return _Address; }
        set { _Address = value; }
    }
    public string PATIENTVILLAGE
    {
        get { return _PatientVillage; }
        set { _PatientVillage = value; }
    }
    public string PATIENTTALUK
    {
        get { return _PatientTaluk; }
        set { _PatientTaluk = value; }
    }
    public string PATIENTDISTRICT
    {
        get { return _PatientDistrict; }
        set { _PatientDistrict = value; }
    }
    public string PATIENTSTATE
    {
        get { return _PatientState; }
        set { _PatientState = value; }
    }
    public string PATIENTCOUNTRY
    {
        get { return _PatientCountry; }
        set { _PatientCountry = value; }
    }
    public string PINCODE
    {
        get { return _Pincode; }
        set { _Pincode = value; }
    }
    public string INSURANCECOMPCODE
    {
        get { return _InsuranceCompCode; }
        set { _InsuranceCompCode = value; }
    }
    public string REFERALTYPE
    {
        get { return _ReferalType; }
        set { _ReferalType = value; }
    }
    public string DATEOFREFERAL
    {
        get { return _DateOfReferal; }
        set { _DateOfReferal = value; }
    }
    public string REFERALID
    {
        get { return _ReferalId; }
        set { _ReferalId = value; }
    }
    public string REFERRERREMARKS 
    {
        get { return _ReferrerRemarks; }
        set { _ReferrerRemarks = value; }
    }
    public string UPLOADFILE1
    {
        get { return _UPloadfile1; }
        set { _UPloadfile1 = value; }
    }
    public string UPLOADFILE2
    {
        get { return _UPloadfile2; }
        set { _UPloadfile2 = value; }
    }
    public string UPLOADFILE1REMARKS
    {
        get { return _UPloadfile1Remarks; }
        set { _UPloadfile1Remarks = value; }
    }
    public string UPLOADFILE2REMARKS
    {
        get { return _UPloadfile2Remarks; }
        set { _UPloadfile2Remarks = value; }
    }
    public string SUBMITDATE
    {
        get { return _submitDate; }
        set { _submitDate = value; }
    }
    public string CREATEDBY
    {
        get { return _createdBy; }
        set { _createdBy = value; }
    }

    //Added by Karthick Aadhar Card No on 19/01/2015
    public string AADHARCARDNO
    {
        get { return _AadharCardNo; }
        set { _AadharCardNo = value; }
    }
    //Added By Nithya on 22-04-2014: Health camp
    public string ATTENDEENAME
    {
        get { return _AttendeeName; }
        set { _AttendeeName = value; }
    }

    public string ATTENDEEVILAGE
    {
        get { return _AttendeeVilage; }
        set { _AttendeeVilage = value; }
    }

    public int ATTENDEEID
    {
        get { return _AttendeeID; }
        set { _AttendeeID = value; }
    }

    public string ATTENDEEHOSP
    {
        get { return _AttendeeHosp; }
        set { _AttendeeHosp = value; }
    }
    
    public int ENROLMENTTYPE
    {
        get { return _EnrolmentType; }
        set { _EnrolmentType = value; }
    }

    public int IsAadharValidated
    {
        get { return _IsAadharValidated; }
        set { _IsAadharValidated = value; }
    }
    public string AADHAARSEEDING
    {
        get { return _AadharSeeding; }
        set { _AadharSeeding = value; }
    }
    public int PMJAYFLAG
    {
        get { return _PmjayFlag; }
        set { _PmjayFlag = value; }
    }
    //End
    #endregion
}
