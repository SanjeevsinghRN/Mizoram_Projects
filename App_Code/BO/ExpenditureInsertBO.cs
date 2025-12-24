using System;
using System.Collections.Generic;
using System.Web;

/// <summary>
/// Summary description for ExpenditureInsertBO
/// </summary>
public class ExpenditureInsertBO
{
	public ExpenditureInsertBO()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    private string _REFNOPREFIX = string.Empty;
    private string _REFNO = string.Empty;
    private string _USERID = string.Empty;
    private string _ENTITYCODE = string.Empty;
    private string _SERVICE = string.Empty;
    private string _DISTRICT = string.Empty;
    private string _HOSPCODE = string.Empty;
    private string _DEPARTMENT = string.Empty;
    private string _CATEGORY = string.Empty;
    private string _SUBCATEGORY = string.Empty;
    private string _SUBCATEGORY1 = string.Empty;
    //private Int32 _BEDSPREV = 0;
    private Int32 _BEDSCOUNT = 0;
    //private Int32 _BEDSAFTER = 0;
    private string _CHEQUEDATE = string.Empty;
    private string _BANKDATE = string.Empty;
    private string _PROPOSALON = string.Empty;
    private string _CHEQUENO = string.Empty;
    private string _CHEQUETYPE = string.Empty;
    private Double _AMOUNT = 0;
    private string _ISSUED = string.Empty;
    private string _ITEM = string.Empty;
    private string _STATUS = string.Empty;
    private Double _FUNDSTRANSFER = 0;
    private string _FTDATE = string.Empty;
    private string _PURPOSE = string.Empty;
    private Double _AMOUNTTRANSFER = 0;
    private string _ATDATE = string.Empty;
    private string _DENIEDDATE = string.Empty;
    private string _REMARKS = string.Empty;
    private string _CREATEDDATE = string.Empty;
    private string _UPLOADFILE = string.Empty;
    private string _FUNDTRANSFERDISTRICT = string.Empty;
    private string _FUNDTRANSFERHOSPCODE = string.Empty;
    private string _FUNDTRANSFERDEPARTMENT = string.Empty;

    public string REFNO_PREFIX
    {
        get { return _REFNOPREFIX; }
        set { _REFNOPREFIX = value; }
    }
    public string REFNO
    {
        get { return _REFNO; }
        set { _REFNO = value; }
    }
    public string USERID
    {
        get { return _USERID; }
        set { _USERID = value; }
    }
    public string ENTITYCODE
    {
        get { return _ENTITYCODE; }
        set { _ENTITYCODE = value; }
    }
    public string SERVICE
    {
        get { return _SERVICE; }
        set { _SERVICE = value; }
    }
    public string DISTRICT
    {
        get { return _DISTRICT; }
        set { _DISTRICT = value; }
    }
    public string HOSPCODE
    {
        get { return _HOSPCODE; }
        set { _HOSPCODE = value; }
    }
    public string DEPARTMENT
    {
        get { return _DEPARTMENT; }
        set { _DEPARTMENT = value; }
    }
    public string CATEGORY
    {
        get { return _CATEGORY; }
        set { _CATEGORY = value; }
    }
    public string SUBCATEGORY
    {
        get { return _SUBCATEGORY; }
        set { _SUBCATEGORY = value; }
    }
    public string SUBCATEGORY1
    {
        get { return _SUBCATEGORY1; }
        set { _SUBCATEGORY1 = value; }
    } 
    //public Int32 BEDSPREV
    //{
    //    get { return _BEDSPREV; }
    //    set { _BEDSPREV = value; }
    //}
    public Int32 BEDSCOUNT
    {
        get { return _BEDSCOUNT; }
        set { _BEDSCOUNT = value; }
    }
    //public Int32 BEDSAFTER
    //{
    //    get { return _BEDSAFTER; }
    //    set { _BEDSAFTER = value; }
    //}
    public string CHEQUEDATE
    {
        get { return _CHEQUEDATE; }
        set { _CHEQUEDATE = value; }
    }
    public string BANKDATE
    {
        get { return _BANKDATE; }
        set { _BANKDATE = value; }
    }
    public string PROPOSALON
    {
        get { return _PROPOSALON; }
        set { _PROPOSALON = value; }
    }
    public string CHEQUENO
    {
        get { return _CHEQUENO; }
        set { _CHEQUENO = value; }
    }
    public string CHEQUETYPE
    {
        get { return _CHEQUETYPE; }
        set { _CHEQUETYPE = value; }
    }
    public Double AMOUNT
    {
        get { return _AMOUNT; }
        set { _AMOUNT = value; }
    }    
    public string ISSUED
    {
        get { return _ISSUED; }
        set { _ISSUED = value; }
    }
    public string ITEM
    {
        get { return _ITEM; }
        set { _ITEM = value; }
    }
    public string STATUS
    {
        get { return _STATUS; }
        set { _STATUS = value; }
    }
    public Double FUNDSTRANSFER
    {
        get { return _FUNDSTRANSFER; }
        set { _FUNDSTRANSFER = value; }
    }
    public string FTDATE
    {
        get { return _FTDATE; }
        set { _FTDATE = value; }
    }
    public string PURPOSE
    {
        get { return _PURPOSE; }
        set { _PURPOSE = value; }
    }
    public Double AMOUNTTRANSFER
    {
        get { return _AMOUNTTRANSFER; }
        set { _AMOUNTTRANSFER = value; }
    }
    public string ATDATE
    {
        get { return _ATDATE; }
        set { _ATDATE = value; }
    }
    public string DENIEDDATE
    {
        get { return _DENIEDDATE; }
        set { _DENIEDDATE = value; }
    }
    public string REMARKS
    {
        get { return _REMARKS; }
        set { _REMARKS = value; }
    }
    public string CREATEDDATE
    {
        get { return _CREATEDDATE; }
        set { _CREATEDDATE = value; }
    }
    public string UPLOADFILE
    {
        get { return _UPLOADFILE; }
        set { _UPLOADFILE = value; }
    }
    public string FUNDTRANSFERDISTRICT
    {
        get { return _FUNDTRANSFERDISTRICT; }
        set { _FUNDTRANSFERDISTRICT = value; }
    }
    public string FUNDTRANSFERHOSPCODE
    {
        get { return _FUNDTRANSFERHOSPCODE; }
        set { _FUNDTRANSFERHOSPCODE = value; }
    }
    public string FUNDTRANSFERDEPARTMENT
    {
        get { return _FUNDTRANSFERDEPARTMENT; }
        set { _FUNDTRANSFERDEPARTMENT = value; }
    }

    



}