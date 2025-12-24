//using System;

//public class PowerEntityViewBO
//{
//    #region CONSTRUCTOR
//    public PowerEntityViewBO()
//    {
//        //
//        // TODO: Add constructor logic here
//        //
//    }
//    #endregion

//    #region PRIVATE VARIABLE
//    string _ENTITYCODE = string.Empty;
//    string _ENTITYTYPE = string.Empty;
//    string _SUBENTITYTYPE = string.Empty;
//    string _ENTITYNAME = string.Empty;
//    string _ADDRESS = string.Empty;
//    string _LOC = string.Empty;
//    float _PINCODE ;
//    string _STATE = string.Empty;
//    string _COUNTRY = string.Empty;
//    string _PHONE1 = string.Empty;
//    string _PHONE2 = string.Empty;
//    string _MOBILE = string.Empty;
//    string _FAX = string.Empty;
//    string _EMAIL = string.Empty;
//    string _WEBADDRESS = string.Empty;
//    string _ENTITYCREATEDBY = string.Empty;
//    string _ISSMS = string.Empty;
//    string _Industry = string.Empty;
//    string _SubIndustry = string.Empty;
//    string _Userid = string.Empty;
//    string _username = string.Empty;
//    string _Password = string.Empty;
//    string _userrole = string.Empty;
//    string _Createdby = string.Empty;
//    string _Creatorrole = string.Empty;
//    string _SecQuestion = string.Empty;
//    string _SecAnswer = string.Empty;
//    string _userPhone = string.Empty;
//    string _usermobile = string.Empty;
//    string _userFax = string.Empty;
//    string _userEmail  = string.Empty;
//    string _PANNO = string.Empty;
//    string _TANNO = string.Empty;
//    string _TAXREGNO = string.Empty;
//    string _ALTCONTACTNO = string.Empty;
//    string _ALTEMAILID = string.Empty;
//    string _ALTADDRESS = string.Empty;
//    string _CREATORID = string.Empty;
//    DateTime _DOB;
//    string _CITY = string.Empty;
//    string _OWNERTYPE = string.Empty;
//    string _ENTITYSTATUS = string.Empty;
//    string _ServiceType = string.Empty;
//    string _Department = string.Empty;
//    string _Block = string.Empty;
//    string _District = string.Empty;
//    string _groupId = string.Empty;
//    string _ninId = string.Empty;
    
//    string _Latitude = string.Empty;
//    string _Longitude = string.Empty;
//    string _hospDistrictCode = string.Empty;
//    string _hospStatus = string.Empty;
//    string _hospEmpnlDate = string.Empty;
//    string _hospStatusUpdtDate = string.Empty;
//    string _hospBlockUlbCode = string.Empty;
//    string _hospVillageCode = string.Empty;
//    string _hospSpecialityType = string.Empty;
//    string _hospEstablishmentYear = string.Empty;
//    string _hospSubType = string.Empty;
//    string _pancardHolderName = string.Empty;
//    string _hospLegalEntityName = string.Empty;
//    string _hospLegalEntityRegNo = string.Empty;
//    string _hospLegalEntityRegDate = string.Empty;
//    string _hospHeadName = string.Empty;
//    string _hospHeadIdProofNo = string.Empty;
//    string _hospHeadContactNo = string.Empty;
//    string _hospHeadEmail = string.Empty;
//    string _hospSpocName = string.Empty;
//    string _hospSpocIdProofNo = string.Empty;
//    string _hospSpocContactNo = string.Empty;
//    string _hospSpocEmail = string.Empty;
//    string _nabhAccrediationNo = string.Empty;
//    string _nabhAccrediationValidUpto = string.Empty;
//    string _rsbyRegNo = string.Empty;
//    string _esicRegNo = string.Empty;
//    string _cghsRegNo = string.Empty;
//    string _totalBedStrength = string.Empty;
//    string _inPatientBeds = string.Empty;
//    string _generalWardBeds = string.Empty;

//    string _hospEmpanelReason = string.Empty;
//    string _hospEmpanelRemarks = string.Empty;
//    string _hospEmpanelDocument = string.Empty;

//    string _empanelRefNo = string.Empty;

//    #endregion

//    #region PROPERTIES
//    public string ENTITYCODE
//    {
//        get { return _ENTITYCODE; }
//        set { _ENTITYCODE = value; }
//    }
//    public string ENTITYTYPE
//    {
//        get { return _ENTITYTYPE; }
//        set { _ENTITYTYPE = value; }
//    }
//    public string SUBENTITYTYPE
//    {
//        get { return _SUBENTITYTYPE; }
//        set { _SUBENTITYTYPE = value; }
//    }
//    public string ENTITYNAME
//    {
//        get { return _ENTITYNAME; }
//        set { _ENTITYNAME = value; }
//    }
//    public string ADDRESS
//    {
//        get { return _ADDRESS; }
//        set { _ADDRESS = value; }
//    }
//    public string LOC
//    {
//        get { return _LOC; }
//        set { _LOC = value; }
//    }
//    public float PINCODE
//    {
//        get { return _PINCODE; }
//        set { _PINCODE = value; }
//    }
//    public string STATE
//    {
//        get { return _STATE; }
//        set { _STATE = value; }
//    }
//    public string COUNTRY
//    {
//        get { return _COUNTRY; }
//        set { _COUNTRY = value; }
//    }
//    public string PHONE1
//    {
//        get { return _PHONE1; }
//        set { _PHONE1 = value; }
//    }
//    public string PHONE2
//    {
//        get { return _PHONE2; }
//        set { _PHONE2 = value; }
//    }
//    public string MOBILE
//    {
//        get { return _MOBILE; }
//        set { _MOBILE = value; }
//    }
//    public string FAX
//    {
//        get { return _FAX; }
//        set { _FAX = value; }
//    }
//    public string EMAIL
//    {
//        get { return _EMAIL; }
//        set { _EMAIL = value; }
//    }
//    public string WEBADDRESS
//    {
//        get { return _WEBADDRESS; }
//        set { _WEBADDRESS = value; }
//    }
//    public string ENTITYCREATEDBY
//    {
//        get { return _ENTITYCREATEDBY; }
//        set { _ENTITYCREATEDBY = value; }
//    }
//    public string ISSMS
//    {
//        get { return _ISSMS; }
//        set { _ISSMS = value; }
//    }
//    public string Industry
//    {
//        get { return _Industry; }
//        set { _Industry = value; }
//    }
//    public string SubIndustry
//    {
//        get { return _SubIndustry; }
//        set { _SubIndustry = value; }
//    }
//    public string Userid
//    {
//        get { return _Userid; }
//        set { _Userid = value; }
//    }
//    public string username
//    {
//        get { return _username; }
//        set { _username = value; }
//    }
//    public string Password
//    {
//        get { return _Password; }
//        set { _Password = value; }
//    }
//    public string userrole
//    {
//        get { return _userrole; }
//        set { _userrole = value; }
//    }
//    public string Createdby
//    {
//        get { return _Createdby; }
//        set { _Createdby = value; }
//    }
//    public string Creatorrole
//    {
//        get { return _Creatorrole; }
//        set { _Creatorrole = value; }
//    }
//    public string SecQuestion
//    {
//        get { return _SecQuestion; }
//        set { _SecQuestion = value; }
//    }
//    public string SecAnswer
//    {
//        get { return _SecAnswer; }
//        set { _SecAnswer = value; }
//    }
//    public string userPhone
//    {
//        get { return _userPhone; }
//        set { _userPhone = value; }
//    }
//    public string usermobile
//    {
//        get { return _usermobile; }
//        set { _usermobile = value; }
//    }
//    public string userFax
//    {
//        get { return _userFax; }
//        set { _userFax = value; }
//    }
//    public string userEmail
//    {
//        get { return _userEmail; }
//        set { _userEmail = value; }
//    }
//    public string PANNO
//    {
//        get { return _PANNO; }
//        set { _PANNO = value; }
//    }
//    public string TANNO
//    {
//        get { return _TANNO; }
//        set { _TANNO = value; }
//    }
//    public string TAXREGNO
//    {
//        get { return _TAXREGNO; }
//        set { _TAXREGNO = value; }
//    }
//    public string ALTCONTACTNO
//    {
//        get { return _ALTCONTACTNO; }
//        set { _ALTCONTACTNO = value; }
//    }
//    public string ALTEMAILID
//    {
//        get { return _ALTEMAILID; }
//        set { _ALTEMAILID = value; }
//    }
//    public string ALTADDRESS
//    {
//        get { return _ALTADDRESS; }
//        set { _ALTADDRESS = value; }
//    }
//    public string CREATORID
//    {
//        get { return _CREATORID; }
//        set { _CREATORID = value; }
//    }
//    public DateTime DOB
//    {
//        get { return _DOB; }
//        set { _DOB = value; }
//    }
//    public string CITY
//    {
//        get { return _CITY; }
//        set { _CITY = value; }
//    }

//    public string OWNERTYPE
//    {
//        get { return _OWNERTYPE; }
//        set { _OWNERTYPE = value; }
//    }

//    public string ENTITYSTATUS
//    {
//        get { return _ENTITYSTATUS; }
//        set { _ENTITYSTATUS = value; }
//    }
//    public string SERVICETYPE
//    {
//        get { return _ServiceType; }
//        set { _ServiceType = value; }
//    }
//    public string DEPARTMENT
//    {
//        get { return _Department; }
//        set { _Department = value; }
//    }
//    public string BLOCK
//    {
//        get { return _Block; }
//        set { _Block = value; }
//    }
//    public string DISTRICT
//    {
//        get { return _District; }
//        set { _District = value; }
//    }
//    public string GROUPID
//    {
//        get { return _groupId; }
//        set { _groupId = value; }
//    }
//    public string ninID
//    {
//        get { return _ninId; }
//        set { _ninId = value; }
//    }

//    public string Latitude
//    {
//        get { return _Latitude; }
//        set { _Latitude = value; }
//    }

//    public string Longitude
//    {
//        get { return _Longitude; }
//        set { _Longitude = value; }
//    }

//    public string hospDistrictCode
//    {
//        get { return _hospDistrictCode; }
//        set { _hospDistrictCode = value; }
//    }
    
//    public string hospStatus
//    {
//        get { return _hospStatus; }
//        set { _hospStatus = value; }
//    }

//    public string hospEmpnlDate
//    {
//        get { return _hospEmpnlDate; }
//        set { _hospEmpnlDate = value; }
//    }

//    public string hospStatusUpdtDate
//    {
//        get { return _hospStatusUpdtDate; }
//        set { _hospStatusUpdtDate = value; }
//    }

//    public string hospBlockUlbCode
//    {
//        get { return _hospBlockUlbCode; }
//        set { _hospBlockUlbCode = value; }
//    }

//    public string hospVillageCode
//    {
//        get { return _hospVillageCode; }
//        set { _hospVillageCode = value; }
//    }

//    public string hospSpecialityType
//    {
//        get { return _hospSpecialityType; }
//        set { _hospSpecialityType = value; }
//    }

//    public string hospEstablishmentYear
//    {
//        get { return _hospEstablishmentYear; }
//        set { _hospEstablishmentYear = value; }
//    }

//    public string hospSubType
//    {
//        get { return _hospSubType; }
//        set { _hospSubType = value; }
//    }

//    public string pancardHolderName
//    {
//        get { return _pancardHolderName; }
//        set { _pancardHolderName = value; }
//    }

//    public string hospLegalEntityName
//    {
//        get { return _hospLegalEntityName; }
//        set { _hospLegalEntityName = value; }
//    }

//    public string hospLegalEntityRegNo
//    {
//        get { return _hospLegalEntityRegNo; }
//        set { _hospLegalEntityRegNo = value; }
//    }

//    public string hospLegalEntityRegDate
//    {
//        get { return _hospLegalEntityRegDate; }
//        set { _hospLegalEntityRegDate = value; }
//    }

//    public string hospHeadName
//    {
//        get { return _hospHeadName; }
//        set { _hospHeadName = value; }
//    }

//    public string hospHeadIdProofNo
//    {
//        get { return _hospHeadIdProofNo; }
//        set { _hospHeadIdProofNo = value; }
//    }

//    public string hospHeadContactNo
//    {
//        get { return _hospHeadContactNo; }
//        set { _hospHeadContactNo = value; }
//    }

//    public string hospHeadEmail
//    {
//        get { return _hospHeadEmail; }
//        set { _hospHeadEmail = value; }
//    }

//    public string hospSpocName
//    {
//        get { return _hospSpocName; }
//        set { _hospSpocName = value; }
//    }

//    public string hospSpocIdProofNo
//    {
//        get { return _hospSpocIdProofNo; }
//        set { _hospSpocIdProofNo = value; }
//    }

//    public string hospSpocContactNo
//    {
//        get { return _hospSpocContactNo; }
//        set { _hospSpocContactNo = value; }
//    }

//    public string hospSpocEmail
//    {
//        get { return _hospSpocEmail; }
//        set { _hospSpocEmail = value; }
//    }

//    public string nabhAccrediationNo
//    {
//        get { return _nabhAccrediationNo; }
//        set { _nabhAccrediationNo = value; }
//    }

//    public string nabhAccrediationValidUpto
//    {
//        get { return _nabhAccrediationValidUpto; }
//        set { _nabhAccrediationValidUpto = value; }
//    }

//    public string rsbyRegNo
//    {
//        get { return _rsbyRegNo; }
//        set { _rsbyRegNo = value; }
//    }

//    public string esicRegNo
//    {
//        get { return _esicRegNo; }
//        set { _esicRegNo = value; }
//    }

//    public string cghsRegNo
//    {
//        get { return _cghsRegNo; }
//        set { _cghsRegNo = value; }
//    }

//    public string totalBedStrength
//    {
//        get { return _totalBedStrength; }
//        set { _totalBedStrength = value; }
//    }

//    public string inPatientBeds
//    {
//        get { return _inPatientBeds; }
//        set { _inPatientBeds = value; }
//    }

//    public string generalWardBeds
//    {
//        get { return _generalWardBeds; }
//        set { _generalWardBeds = value; }
//    }
//    public string hospEmpanelReason
//    {
//        get { return _hospEmpanelReason; }
//        set { _hospEmpanelReason = value; }
//    }
//    public string hospEmpanelRemarks
//    {
//        get { return _hospEmpanelRemarks; }
//        set { _hospEmpanelRemarks = value; }
//    }
//    public string hospEmpanelDocument
//    {
//        get { return _hospEmpanelDocument; }
//        set { _hospEmpanelDocument = value; }
//    }

//    public string EmpanelRefNo
//    {
//        get { return _empanelRefNo; }
//        set { _empanelRefNo = value; }
//    }
//    #endregion Properties
//}
