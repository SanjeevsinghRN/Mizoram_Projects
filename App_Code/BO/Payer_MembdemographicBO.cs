using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

/// <summary>
/// Summary description for Payer_MembdemographicBO
/// </summary>
public class Payer_MembdemographicBO
{
    #region Constructor
    public Payer_MembdemographicBO()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PRIVATE VARIABLE
    private string _entitycode = string.Empty;
    private string _EN_DIS_REM = string.Empty;
    private string _EN_DIS_BY = string.Empty;
    private string _STATUS = string.Empty;

    private string _EN_DIS_DATE = string.Empty;
    private string _MEMBERID = string.Empty;
    private string _branchCode = string.Empty;
    private string _status = string.Empty;

    private string _membPhoto = string.Empty;
    private string _membName = string.Empty;
    private string _brnchCode = string.Empty;
    private string _branchName = string.Empty;

    private string _brnchZone = string.Empty;
    private string _agentCode = string.Empty;
    private string _agentName = string.Empty;
    private double _agentMob=0;

    private double _membMob=0;
    private string _age = string.Empty;
    private string _dob = string.Empty;
    private string _gender = string.Empty;

    private string _idCardType = string.Empty;
    private string _idCardNo = string.Empty;
    private string _maritalStatus = string.Empty;
    private string _address = string.Empty;

    private string _city = string.Empty;
    private double _pincode=0;
    private string _country = string.Empty;
    private string _phone = string.Empty;

    private string _fax = string.Empty;
    private string _email = string.Empty;
    private string _website = string.Empty;
    private string _createdBy = string.Empty;

    private string _memb_Bank = string.Empty;
    private string _bankCity = string.Empty;
    private string _bankMicr = string.Empty;
    private string _membAccno = string.Empty;

    private string _father = string.Empty;
    private string _mother = string.Empty;
    private string _husband = string.Empty;
    private string _state = string.Empty;

    private string _village = string.Empty;
    private string _district = string.Empty;
    private string _MEMB_BANK = string.Empty;
    private string _BANK_CITY = string.Empty;

    private string _BANK_MICR = string.Empty;
    private string _MEMB_ACCNO = string.Empty;
    private string _CREATEDATE = string.Empty;
    private string _CREATEBY = string.Empty;

    private double _GRP_MEMB_CNT = 0;
    private string _MEMB_VILLAGE = string.Empty;
    private string _MEMB_DISTRICT = string.Empty;
    private string _ISPRIMARY = string.Empty;

    private string _ECARDDATE = string.Empty;
    private string _SENDBY = string.Empty;
    private string _CARDPRINTDATE = string.Empty;
    private string _PRINTBY = string.Empty;

    private string _RELATIONID_EMP = string.Empty;
    private string _RELATION_EMP = string.Empty;
    private string _SMSBY = string.Empty;
    private string _SMSDATE = string.Empty;

    private string _MEMB_SIGNATURE = string.Empty;
    private string _MemberPhoto;

    #endregion

    #region PUBLIC PROPERTIES
    public string entitycode
    {
        get { return _entitycode; }
        set { _entitycode = value; }
    }
    public string EN_DIS_REM
    {
        get { return _EN_DIS_REM; }
        set { _EN_DIS_REM = value; }
    }
    public string EN_DIS_BY
    {
        get { return _EN_DIS_BY; }
        set { _EN_DIS_BY = value; }
    }
    public string STATUS
    {
        get { return _STATUS; }
        set { _STATUS = value; }
    }

    public string EN_DIS_DATE
    {
        get { return _EN_DIS_DATE; }
        set { _EN_DIS_DATE = value; }
    }
    public string MEMBERID
    {
        get { return _MEMBERID; }
        set { _MEMBERID = value; }
    }
    public string Status
    {
        get { return _status; }
        set { _status = value; }
    }
    public string MEMB_PHOTO
    {
        get { return _membPhoto; }
        set { _membPhoto = value; }
    }

    public string MemberName
    {
        get { return _membName; }
        set { _membName = value; }
    }
    public string BranchCode
    {
        get { return _branchCode; }
        set { _branchCode = value; }
    }
    public string BranchName
    {
        get { return _branchName; }
        set { _branchName = value; }
    }
    public string BranchZone
    {
        get { return _brnchZone; }
        set { _brnchZone = value; }
    }

    public string AgentCode
    {
        get { return _agentCode; }
        set { _agentCode = value; }
    }
    public string AgentName
    {
        get { return _agentName; }
        set { _agentName = value; }
    }
    public double AgentMob
    {
        get { return _agentMob; }
        set { _agentMob = value; }
    }
    public double MembMob
    {
        get { return _membMob; }
        set { _membMob = value; }
    }

    public string Age
    {
        get { return _age; }
        set { _age = value; }
    }
    public string Dob
    {
        get { return _dob; }
        set { _dob = value; }
    }
    public string Gender
    {
        get { return _gender; }
        set { _gender = value; }
    }
    public string IdCardType
    {
        get { return _idCardType; }
        set { _idCardType = value; }
    }

    public string IdCardNo
    {
        get { return _idCardNo; }
        set { _idCardNo = value; }
    }
    public string MaritalStatus
    {
        get { return _maritalStatus; }
        set { _maritalStatus = value; }
    }
    public string Address
    {
        get { return _address; }
        set { _address = value; }
    }
    public string City
    {
        get { return _city; }
        set { _city = value; }
    }

    public double Pincode
    {
        get { return _pincode; }
        set { _pincode = value; }
    }
    public string Country
    {
        get { return _country; }
        set { _country = value; }
    }
    public string Phone
    {
        get { return _phone; }
        set { _phone = value; }
    }
    public string Fax
    {
        get { return _fax; }
        set { _fax = value; }
    }

    public string Email
    {
        get { return _email; }
        set { _email = value; }
    }
    public string WebSite
    {
        get { return _website; }
        set { _website = value; }
    }
    public string CreatedBy
    {
        get { return _createdBy; }
        set { _createdBy = value; }
    }
    public string MembBank
    {
        get { return _memb_Bank; }
        set { _memb_Bank = value; }
    }

    public string BankCity
    {
        get { return _bankCity; }
        set { _bankCity = value; }
    }
    public string BankMicr
    {
        get { return _bankMicr; }
        set { _bankMicr = value; }
    }
    public string MembAccno
    {
        get { return _membAccno; }
        set { _membAccno = value; }
    }
    public string Father
    {
        get { return _father; }
        set { _father = value; }
    }

    public string Mother
    {
        get { return _mother; }
        set { _mother = value; }
    }
    public string Husband
    {
        get { return _husband; }
        set { _husband = value; }
    }
    public string State
    {
        get { return _state; }
        set { _state = value; }
    }
    public string Village
    {
        get { return _village; }
        set { _village = value; }
    }

    public string District
    {
        get { return _district; }
        set { _district = value; }
    }
    public string MEMB_BANK
    {
        get { return _MEMB_BANK; }
        set { _MEMB_BANK = value; }
    }
    public string BANK_CITY
    {
        get { return _BANK_CITY; }
        set { _BANK_CITY = value; }
    }
    public string BANK_MICR
    {
        get { return _BANK_MICR; }
        set { _BANK_MICR = value; }
    }

    public string MEMB_ACCNO 
    {
        get { return _MEMB_ACCNO; }
        set { _MEMB_ACCNO = value; }
    }
    public string CREATEDATE
    {
        get { return _CREATEDATE; }
        set { _CREATEDATE = value; }
    }
    public string CREATEBY
    {
        get { return _CREATEBY; }
        set { _CREATEBY = value; }
    }
    public double GRP_MEMB_CNT
    {
        get { return _GRP_MEMB_CNT; }
        set { _GRP_MEMB_CNT = value; }
    }

    public string MEMB_VILLAGE
    {
        get { return _MEMB_VILLAGE; }
        set { _MEMB_VILLAGE = value; }
    }
    public string MEMB_DISTRICT
    {
        get { return _MEMB_DISTRICT; }
        set { _MEMB_DISTRICT = value; }
    }
    public string ISPRIMARY
    {
        get { return _ISPRIMARY; }
        set { _ISPRIMARY = value; }
    }
    public string ECARDDATE
    {
        get { return _ECARDDATE; }
        set { _ECARDDATE = value; }
    }

    public string SENDBY
    {
        get { return _SENDBY; }
        set { _SENDBY = value; }
    }
    public string CARDPRINTDATE
    {
        get { return _CARDPRINTDATE; }
        set { _CARDPRINTDATE = value; }
    }
    public string PRINTBY
    {
        get { return _PRINTBY; }
        set { _PRINTBY = value; }
    }
    public string RELATIONID_EMP
    {
        get { return _RELATIONID_EMP; }
        set { _RELATIONID_EMP = value; }
    }

    public string RELATION_EMP
    {
        get { return _RELATION_EMP; }
        set { _RELATION_EMP = value; }
    }
    public string SMSBY
    {
        get { return _SMSBY; }
        set { _SMSBY = value; }
    }
    public string SMSDATE
    {
        get { return _SMSDATE; }
        set { _SMSDATE = value; }
    }
    public string MEMB_SIGNATURE
    {
        get { return _MEMB_SIGNATURE; }
        set { _MEMB_SIGNATURE = value; }
    }

    public string MemberPhoto
    {
        get { return _MemberPhoto; }
        set { _MemberPhoto = value; }
    }
#endregion
}
