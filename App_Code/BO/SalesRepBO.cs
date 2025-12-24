using System;

/// <summary>
/// Summary description for SalesRepBO
/// </summary>
public class SalesRepBO
{ 
   #region CONSTRUCTOR
	public SalesRepBO()
	{
		//
		// TODO: Add constructor logic here
		//
    }
   #endregion

    #region PRIVATE VARIABLE

     string SALEREPID=string.Empty;
     string SALESREP_NAME=string.Empty;
     double SALESREP_MOB=0;
     string BRANCH_ZONE=string.Empty;
     string BRANCH_CODE=string.Empty;
     string SALESREP_MGR=string.Empty;
     double MGR_MOB=0;
     string GENDER=string.Empty;
     string IDCARD_TYPE=string.Empty;
     string IDCARD_NO=string.Empty;
     string MARITALSTATAUS=string.Empty;
     string SALESREP_PHOTO=string.Empty;
     string FATHER=string.Empty;
     string MOTHER=string.Empty;
     string HUSBAND=string.Empty;
     string SALESADDRESS=string.Empty;
     string SALECITY=string.Empty;
     double PINCODE=0;
    string FAX = string.Empty;
     string STATE=string.Empty;
     string COUNTRY=string.Empty;
     string PHONE=string.Empty;
     string EMAIL=string.Empty;
     string ALT_EMAIL=string.Empty;
    string STARTDATE=string.Empty;
    string CLOSEDATE=string.Empty;
    string SALES_BANK=string.Empty;
    string BANK_MICR=string.Empty;
    string SALE_ACCNO=string.Empty;
    string BANK_CITY=string.Empty;
    string REMARKS=string.Empty;
    string STATUS=string.Empty;
    string CREATEDATE=string.Empty;
    string CREATEBY=string.Empty;
    string ENTITYCODE=string.Empty;
    string SALESREPTYPEID=string.Empty;
      string SALESREPIDNO=string.Empty;
      string EN_DIS_REM=string.Empty;
      string EN_DIS_DATE=string.Empty;
    string EN_DIS_BY=string.Empty;

    #endregion

    #region Propertiers
    public string _SALEREPID
    {
        get { return SALEREPID; }
        set { SALEREPID = value; }
    }

    public string _SALESREP_NAME
    {
        get { return SALESREP_NAME; }
        set { SALESREP_NAME = value; }
    }

    public double _SALESREP_MOB
    {
        get { return SALESREP_MOB; }
        set { SALESREP_MOB = value; }
    }

    public string _BRANCH_ZONE
    {
        get { return BRANCH_ZONE; }
        set { BRANCH_ZONE = value; }
    }

    public string _BRANCH_CODE
    {
        get { return BRANCH_CODE; }
        set { BRANCH_CODE = value; }
    }

    public string _SALESREP_MGR
    {
        get { return SALESREP_MGR; }
        set { SALESREP_MGR = value; }
    }

    public double _MGR_MOB
    {
        get { return MGR_MOB; }
        set { MGR_MOB = value; }
    }

    public string _GENDER
    {
        get { return GENDER; }
        set { GENDER = value; }
    }

    public string _IDCARD_TYPE
    {
        get { return IDCARD_TYPE; }
        set { IDCARD_TYPE = value; }
    }

    public string _IDCARD_NO
    {
        get { return IDCARD_NO; }
        set { IDCARD_NO = value; }
    }

    public string _MARITALSTATAUS
    {
        get { return MARITALSTATAUS; }
        set { MARITALSTATAUS = value; }
    }

    public string _SALESREP_PHOTO
    {
        get { return SALESREP_PHOTO; }
        set { SALESREP_PHOTO = value; }
    }
    
    public string _FATHER
    {
        get { return FATHER; }
        set { FATHER = value; }
    }
    public string _MOTHER
    {
        get { return MOTHER; }
        set { MOTHER = value; }
    }
    public string _HUSBAND
    {
        get { return HUSBAND; }
        set { HUSBAND = value; }
    }
    public string _SALESADDRESS
    {
        get { return SALESADDRESS; }
        set { SALESADDRESS = value; }
    }

    public string _SALECITY
    {
        get { return SALECITY; }
        set { SALECITY = value; }
    }

    public double _PINCODE
    {
        get { return PINCODE; }
        set { PINCODE = value; }
    }

    public string _FAX
    {
        get { return FAX; }
        set { FAX = value; }
    }

    public string _STATE
    {
        get { return STATE; }
        set { STATE = value; }
    }

    public string _COUNTRY
    {
        get { return COUNTRY; }
        set { COUNTRY = value; }
    }

    public string _PHONE
    {
        get { return PHONE; }
        set { PHONE = value; }
    }

    public string _EMAIL
    {
        get { return EMAIL; }
        set { EMAIL = value; }
    }

    public string _ALT_EMAIL
    {
        get { return ALT_EMAIL; }
        set { ALT_EMAIL = value; }
    }

    public string _STARTDATE
    {
        get { return STARTDATE; }
        set { STARTDATE = value; }
    }
    public string _CLOSEDATE
    {
        get { return CLOSEDATE; }
        set { CLOSEDATE = value; }
    }
    public string _SALES_BANK
    {
        get { return SALES_BANK; }
        set { SALES_BANK = value; }
    }
    public string _BANK_MICR
    {
        get { return BANK_MICR; }
        set { BANK_MICR = value; }
    }
    public string _SALE_ACCNO
    {
        get { return SALE_ACCNO; }
        set { SALE_ACCNO = value; }
    }
    public string _BANK_CITY
    {
        get { return BANK_CITY; }
        set { BANK_CITY = value; }
    }
    public string _REMARKS
    {
        get { return REMARKS; }
        set { REMARKS = value; }
    }

    public string _STATUS
    {
        get { return STATUS; }
        set { STATUS = value; }
    }
    public string _CREATEDATE
    {
        get { return CREATEDATE; }
        set { CREATEDATE = value; }
    }
    public string _CREATEBY
    {
        get { return CREATEBY; }
        set { CREATEBY = value; }
    }
    public string _ENTITYCODE
    {
        get { return ENTITYCODE; }
        set { ENTITYCODE = value; }

    }

    public string _SALESREPTYPEID
    {
        get { return SALESREPTYPEID; }
        set { SALESREPTYPEID = value; }
    }

    public string _SALESREPIDNO
    {
        get { return SALESREPIDNO; }
        set { SALESREPIDNO = value; }
    }

    public string _EN_DIS_REM
    {
        get { return EN_DIS_REM; }
        set { EN_DIS_REM = value; }
    }

    public string _EN_DIS_DATE
    {
        get { return EN_DIS_DATE; }
        set { EN_DIS_DATE = value; }
    }

    public string _EN_DIS_BY
    {
        get { return EN_DIS_BY; }
        set { EN_DIS_BY = value; }
    }


    #endregion
}
