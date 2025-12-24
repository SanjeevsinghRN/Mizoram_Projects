using System;

/// <summary>
/// Summary description for ENTITYINVOICEPAYMENTBO
/// </summary>
public class EntityInvoicePaymentBO
{
    public EntityInvoicePaymentBO()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #region PRIVATE VARIABLES
    string _ENTITYCODE = String.Empty;
    string _ENTITYTYPE = String.Empty;
    string _PLATFORM = String.Empty;
    string _BUS_MODEL = String.Empty;
    string _INVOICEAMT = String.Empty;
    string _TAX = String.Empty;
    string _TOTALAMT = String.Empty;
    string _REMARKS = String.Empty;
    string _INV_MONTHYEAR = String.Empty;
    string _PAY_DATE = String.Empty;
    string _PAY_AMT = String.Empty;
    string _PAY_METHOD = String.Empty;
    string _CHEQUENO = String.Empty;
    string _MICRCODE = String.Empty;
    string _BANKNAME = String.Empty;
    string _UPDATEBY = String.Empty;
    string _UPDATEDATE = String.Empty;
    string _INVOICENO = String.Empty;
    string _INVOICEDATE = String.Empty;
    string _TAXTYPE = String.Empty;
    string _TAXRATE = String.Empty;
    string _TDSTYPE = String.Empty;
    string _TDSRATE = String.Empty;
    string _OTHERDED = String.Empty;
    #endregion

    #region PUBLIC PROPERTIES
    public string ENTITYCODE { get { return _ENTITYCODE; } set { _ENTITYCODE = value; } }
    public string ENTITYTYPE { get { return _ENTITYTYPE; } set { _ENTITYTYPE = value; } }
    public string PLATFORM { get { return _PLATFORM; } set { _PLATFORM = value; } }
    public string BUS_MODEL { get { return _BUS_MODEL; } set { _BUS_MODEL = value; } }
    public string INVOICEAMT { get { return _INVOICEAMT; } set { _INVOICEAMT = value; } }
    public string TAX { get { return _TAX; } set { _TAX = value; } }
    public string TOTALAMT { get { return _TOTALAMT; } set { _TOTALAMT = value; } }
    public string REMARKS { get { return _REMARKS; } set { _REMARKS = value; } }
    public string INV_MONTHYEAR { get { return _INV_MONTHYEAR; } set { _INV_MONTHYEAR = value; } }
    public string PAY_DATE { get { return _PAY_DATE; } set { _PAY_DATE = value; } }
    public string PAY_AMT { get { return _PAY_AMT; } set { _PAY_AMT = value; } }
    public string PAY_METHOD { get { return _PAY_METHOD; } set { _PAY_METHOD = value; } }
    public string CHEQUENO { get { return _CHEQUENO; } set { _CHEQUENO = value; } }
    public string MICRCODE { get { return _MICRCODE; } set { _MICRCODE = value; } }
    public string BANKNAME { get { return _BANKNAME; } set { _BANKNAME = value; } }
    public string UPDATEBY { get { return _UPDATEBY; } set { _UPDATEBY = value; } }
    public string UPDATEDATE { get { return _UPDATEDATE; } set { _UPDATEDATE = value; } }
    public string INVOICENO { get { return _INVOICENO; } set { _INVOICENO = value; } }
    public string INVOICEDATE { get { return _INVOICEDATE; } set { _INVOICEDATE = value; } }
    public string TAXTYPE { get { return _TAXTYPE; } set { _TAXTYPE = value; } }
    public string TAXRATE { get { return _TAXRATE; } set { _TAXRATE = value; } }
    public string TDSTYPE { get { return _TDSTYPE; } set { _TDSTYPE = value; } }
    public string TDSRATE { get { return _TDSRATE; } set { _TDSRATE = value; } }
    public string OTHERDED { get { return _OTHERDED; } set { _OTHERDED = value; } }
    #endregion

}
