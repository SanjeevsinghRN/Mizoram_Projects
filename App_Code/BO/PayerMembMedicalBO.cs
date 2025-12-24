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
/// Summary description for PayerMembMedicalBO
/// </summary>
public class PayerMembMedicalBO
{
    #region CONSTRUCTOR
    public PayerMembMedicalBO()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PRIVATE FIELDS
    private string _MEMBERID = string.Empty;
    private string _HT = string.Empty;
    private string _DIABETIC = string.Empty;
    private string _HEART = string.Empty;

    private string _COPD = string.Empty;
    private string _STD = string.Empty;
    private string _ASTHMA = string.Empty;
    private string _OTHERDIS = string.Empty;

    private string _ALCOHOLDRUG = string.Empty;
    private string _REPORTFILE = string.Empty;
    private string _FILEREM = string.Empty;
    private string _SPECIAL_REM = string.Empty;

    private string _EPILEPSY = string.Empty;
    private string _CANCER = string.Empty;
    private string _ARTHRITIS = string.Empty;
    private string _CONGDISEASE = string.Empty;

    private string _CONSANGMARRIAGE = string.Empty;
    private string _SMOKING = string.Empty;
    private string _BLOODGROUP = string.Empty;
    private string _INDENTIFICATION_MARK = string.Empty;

    private string _ALERGIES_MED = string.Empty;
    private string _ALERGIES_ENV = string.Empty;
    private string _ALERGIES_FOOD = string.Empty;
    private string _HTDATE = string.Empty;

    private string _DIABETICDATE = string.Empty;
    private string _HEARTDATE = string.Empty;
    private string _COPDDATE = string.Empty;
    private string _STDDATE = string.Empty;

    private string _ASTHMADATE = string.Empty;
    private string _OTHERDISDATE = string.Empty;
    private string _ALCOHOLDRUGDATE = string.Empty;
    private string _EPILEPSYDATE = string.Empty;

    private string _CANCERDATE = string.Empty;
    private string _ARTHRITISDATE = string.Empty;
    private string _SMOKINGDATE = string.Empty;
    #endregion

    #region PUBLIC PROPERTIES
    public string MEMBERID
    {
        get
        { return _MEMBERID; }
        set
        { _MEMBERID = value; }
    }
    public string HT
    {
        get
        { return _HT; }
        set
        { _HT = value; }
    }
    public string DIABETIC
    {
        get
        { return _DIABETIC; }
        set
        { _DIABETIC = value; }
    }
    public string HEART
    {
        get
        { return _HEART; }
        set
        { _HEART = value; }
    }

    public string COPD
    {
        get
        { return _COPD; }
        set
        { _COPD = value; }
    }
    public string STD
    {
        get
        { return _STD; }
        set
        { _STD = value; }
    }
    public string ASTHMA
    {
        get
        { return _ASTHMA; }
        set
        { _ASTHMA = value; }
    }
    public string OTHERDIS
    {
        get
        { return _OTHERDIS; }
        set
        { _OTHERDIS = value; }
    }

    public string ALCOHOLDRUG
    {
        get
        { return _ALCOHOLDRUG; }
        set
        { _ALCOHOLDRUG = value; }
    }
    public string REPORTFILE
    {
        get
        { return _REPORTFILE; }
        set
        { _REPORTFILE = value; }
    }
    public string FILEREM
    {
        get
        { return _FILEREM; }
        set
        { _FILEREM = value; }
    }
    public string SPECIAL_REM
    {
        get
        { return _SPECIAL_REM; }
        set
        { _SPECIAL_REM = value; }
    }

    public string EPILEPSY
    {
        get
        { return _EPILEPSY; }
        set
        { _EPILEPSY = value; }
    }
    public string CANCER
    {
        get
        { return _CANCER; }
        set
        { _CANCER = value; }
    }
    public string ARTHRITIS
    {
        get
        { return _ARTHRITIS; }
        set
        { _ARTHRITIS = value; }
    }
    public string CONGDISEASE
    {
        get
        { return _CONGDISEASE; }
        set
        { _CONGDISEASE = value; }
    }

    public string CONSANGMARRIAGE
    {
        get
        { return _CONSANGMARRIAGE; }
        set
        { _CONSANGMARRIAGE = value; }
    }
    public string SMOKING
    {
        get
        { return _SMOKING; }
        set
        { _SMOKING = value; }
    }
    public string BLOODGROUP
    {
        get
        { return _BLOODGROUP; }
        set
        { _BLOODGROUP = value; }
    }
    public string INDENTIFICATION_MARK
    {
        get
        { return _INDENTIFICATION_MARK; }
        set
        { _INDENTIFICATION_MARK = value; }
    }

    public string ALERGIES_MED
    {
        get
        { return _ALERGIES_MED; }
        set
        { _ALERGIES_MED = value; }
    }
    public string ALERGIES_ENV
    {
        get
        { return _ALERGIES_ENV; }
        set
        { _ALERGIES_ENV = value; }
    }
    public string ALERGIES_FOOD
    {
        get
        { return _ALERGIES_FOOD; }
        set
        { _ALERGIES_FOOD = value; }
    }
    public string HTDATE
    {
        get
        { return _HTDATE; }
        set
        { _HTDATE = value; }
    }

    public string DIABETICDATE
    {
        get
        { return _DIABETICDATE; }
        set
        { _DIABETICDATE = value; }
    }
    public string HEARTDATE
    {
        get
        { return _HEARTDATE; }
        set
        { _HEARTDATE = value; }
    }
    public string COPDDATE
    {
        get
        { return _COPDDATE; }
        set
        { _COPDDATE = value; }
    }
    public string STDDATE
    {
        get
        { return _STDDATE; }
        set
        { _STDDATE = value; }
    }

    public string ASTHMADATE
    {
        get
        { return _ASTHMADATE; }
        set
        { _ASTHMADATE = value; }
    }
    public string OTHERDISDATE
    {
        get
        { return _OTHERDISDATE; }
        set
        { _OTHERDISDATE = value; }
    }
    public string ALCOHOLDRUGDATE
    {
        get
        { return _ALCOHOLDRUGDATE; }
        set
        { _ALCOHOLDRUGDATE = value; }
    }
    public string EPILEPSYDATE
    {
        get
        { return _EPILEPSYDATE; }
        set
        { _EPILEPSYDATE = value; }
    }

    public string CANCERDATE
    {
        get
        { return _CANCERDATE; }
        set
        { _CANCERDATE = value; }
    }
    public string ARTHRITISDATE
    {
        get
        { return _ARTHRITISDATE; }
        set
        { _ARTHRITISDATE = value; }
    }
    public string SMOKINGDATE
    {
        get
        { return _SMOKINGDATE; }
        set
        { _SMOKINGDATE = value; }
    }

    #endregion
}
