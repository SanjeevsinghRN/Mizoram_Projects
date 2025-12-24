using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Data.SqlTypes;

/// <summary>
/// Summary description for PayerPolicyBO
/// </summary>
public class PayerPolicyBO
{
    #region CONSTRUCTOR
    public PayerPolicyBO()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PRIVATE FIELDS
    private string _POLICYID = string.Empty;
    private string _POLICYNAME = string.Empty;
    private string _REL_POLICY = string.Empty;
    private string _PAYER_ZONE = string.Empty;

    private string _MEM_TYPE = string.Empty;
    private string _MEM_GENDER = string.Empty;
    private string _MEM_AGEGROUP = string.Empty;
    private string _PREM_FREQUENCY = string.Empty;

    private Double _PREM_YEARLY = 0;
    private Double _PREM_HALFYEARLY = 0;
    private Double _PREM_QUARTERLY = 0;
    private Double _PREM_MONTHLY = 0;

    private Double _PREM_ONETIME = 0;
    private string _POLICY_SDATE = string.Empty;
    private string _POLICY_EDATE = string.Empty;
    private string _POLICY_DES_NAME = string.Empty;

    private Double _POLICY_DES_MOB = 0;
    private string _POLICY_DES_EMAIL = string.Empty;
    private string _POLICY_DES_PHONE = string.Empty;
    private string _POLICY_DESC = string.Empty;

    private string _POLICY_LINERISK = string.Empty;
    private string _POLICY_OBJ = string.Empty;
    private string _SP_TERMS_CLAUSER = string.Empty;
    private string _STATUS = string.Empty;

    private string _CREATEDATE = string.Empty;
    private string _CREATEBY = string.Empty;
    private string _EN_DIS_REM = string.Empty;
    private string _EN_DIS_DATE = string.Empty;

    private string _EN_DIS_BY = string.Empty;
    private string _SUM_ASSURED = string.Empty;
    private string _ENTITYCODE = string.Empty;
    private double _WPINCEPTION = 0;

    private double _WP = 0;
    private string _WPREM = string.Empty;
    private double _PREM_YEARLY1 = 0;
    private double _PREM_HALFYEARLY1 = 0;

    private double _PREM_QUARTERLY1 = 0;
    private double _PREM_MONTHLY1 = 0;
    private double _PREM_ONETIME1 = 0;
    private double _NOCLAIMBONUS = 0;

    private string _INSCOMP_CODE = string.Empty;
    private string _IRDANO = string.Empty;
    private double _FLOATER_COVERAGE_FAMILY1 = 0;
    private double _FLOATER_COVERAGE_FAMILY2 = 0;

    private double _FLOATER_COVERAGE_MEMBER1 = 0;
    private double _FLOATER_COVERAGE_MEMBER2 = 0;
    private double _FLOATER_COVERAGE_CORP1 = 0;
    private double _FLOATER_COVERAGE_CORP2 = 0;

    private string _FLOATER_REMARKS = string.Empty;
    private double _BUFFER_COVERAGE_FAMILY1 = 0;
    private double _BUFFER_COVERAGE_FAMILY2 = 0;
    private double _BUFFER_COVERAGE_MEMBER1 = 0;

    private double _BUFFER_COVERAGE_MEMBER2 = 0;
    private double _BUFFER_COVERAGE_CORP1 = 0;
    private double _BUFFER_COVERAGE_CORP2 = 0;
    private string _BUFFER_REMARKS = string.Empty;

    #endregion

    #region PUBLIC PROPERTIES

    public string POLICYID
    {
        get { return _POLICYID; }
        set { _POLICYID = value; }
    }
    public string POLICYNAME
    {
        get { return _POLICYNAME; }
        set { _POLICYNAME = value; }
    }
    public string REL_POLICY
    {
        get { return _REL_POLICY; }
        set { _REL_POLICY = value; }
    }
    public string PAYER_ZONE 
    {
        get { return _PAYER_ZONE; }
        set { _PAYER_ZONE = value; }
    }

    public string MEM_TYPE
    {
        get { return _MEM_TYPE; }
        set { _MEM_TYPE = value; }
    }
    public string MEM_GENDER
    {
        get { return _MEM_GENDER; }
        set { _MEM_GENDER = value; }
    }
    public string MEM_AGEGROUP
    {
        get { return _MEM_AGEGROUP; }
        set { _MEM_AGEGROUP = value; }
    }
    public string PREM_FREQUENCY
    {
        get { return _PREM_FREQUENCY; }
        set { _PREM_FREQUENCY = value; }
    }

    public Double PREM_YEARLY
    {
        get { return _PREM_YEARLY; }
        set { _PREM_YEARLY = value; }
    }
    public Double PREM_HALFYEARLY
    {
        get { return _PREM_HALFYEARLY; }
        set { _PREM_HALFYEARLY = value; }
    }
    public Double PREM_QUARTERLY
    {
        get { return _PREM_QUARTERLY; }
        set { _PREM_QUARTERLY = value; }
    }
    public Double PREM_MONTHLY
    {
        get { return _PREM_MONTHLY; }
        set { _PREM_MONTHLY = value; }
    }

    public Double PREM_ONETIME
    {
        get { return _PREM_ONETIME; }
        set { _PREM_ONETIME = value; }
    }
    public string POLICY_SDATE
    {
        get { return _POLICY_SDATE; }
        set { _POLICY_SDATE = value; }
    }
    public string POLICY_EDATE
    {
        get { return _POLICY_EDATE; }
        set { _POLICY_EDATE = value; }
    }
    public string POLICY_DES_NAME
    {
        get { return _POLICY_DES_NAME; }
        set { _POLICY_DES_NAME = value; }
    }

    public Double POLICY_DES_MOB 
    {
        get { return _POLICY_DES_MOB; }
        set { _POLICY_DES_MOB = value; }
    }
    public string POLICY_DES_EMAIL
    {
        get { return _POLICY_DES_EMAIL; }
        set { _POLICY_DES_EMAIL = value; }
    }
    public string POLICY_DES_PHONE
    {
        get { return _POLICY_DES_PHONE; }
        set { _POLICY_DES_PHONE = value; }
    }
    public string POLICY_DESC
    {
        get { return _POLICY_DESC; }
        set { _POLICY_DESC = value; }
    }

    public string POLICY_LINERISK
    {
        get { return _POLICY_LINERISK; }
        set { _POLICY_LINERISK = value; }
    }
    public string POLICY_OBJ
    {
        get { return _POLICY_OBJ; }
        set { _POLICY_OBJ = value; }
    }
    public string SP_TERMS_CLAUSER
    {
        get { return _SP_TERMS_CLAUSER; }
        set { _SP_TERMS_CLAUSER = value; }
    }
    public string STATUS
    {
        get { return _STATUS; }
        set { _STATUS = value; }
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
    public string EN_DIS_REM
    {
        get { return _EN_DIS_REM; }
        set { _EN_DIS_REM = value; }
    }
    public string EN_DIS_DATE
    {
        get { return _EN_DIS_DATE; }
        set { _EN_DIS_DATE = value; }
    }

    public string EN_DIS_BY
    {
        get { return _EN_DIS_BY; }
        set { _EN_DIS_BY = value; }
    }
    public string SUM_ASSURED
    {
        get { return _SUM_ASSURED; }
        set { _SUM_ASSURED = value; }
    }
    public string ENTITYCODE 
    {
        get { return _ENTITYCODE; }
        set { _ENTITYCODE = value; }
    }
    public Double WPINCEPTION 
    {
        get { return _WPINCEPTION; }
        set { _WPINCEPTION = value; }
    }

    public Double WP 
    {
        get { return _WP; }
        set { _WP = value; }
    }
    public string WPREM
    {
        get { return _WPREM; }
        set { _WPREM = value; }
    }
    public Double PREM_YEARLY1
    {
        get { return _PREM_YEARLY1; }
        set { _PREM_YEARLY1 = value; }
    }
    public Double PREM_HALFYEARLY1
    {
        get { return _PREM_HALFYEARLY1; }
        set { _PREM_HALFYEARLY1 = value; }
    }

    public Double PREM_QUARTERLY1
    {
        get { return _PREM_QUARTERLY1; }
        set { _PREM_QUARTERLY1 = value; }
    }
    public Double PREM_MONTHLY1
    {
        get { return _PREM_MONTHLY1; }
        set { _PREM_MONTHLY1 = value; }
    }
    public Double PREM_ONETIME1
    {
        get { return _PREM_ONETIME1; }
        set { _PREM_ONETIME1 = value; }
    }
    public Double NOCLAIMBONUS
    {
        get { return _NOCLAIMBONUS; }
        set { _NOCLAIMBONUS = value; }
    }

    public string INSCOMP_CODE
    {
        get { return _INSCOMP_CODE; }
        set { _INSCOMP_CODE = value; }
    }
    public string IRDANO
    {
        get { return _IRDANO; }
        set { _IRDANO = value; }
    }
    public Double FLOATER_COVERAGE_FAMILY1
    {
        get { return _FLOATER_COVERAGE_FAMILY1; }
        set { _FLOATER_COVERAGE_FAMILY1 = value; }
    }
    public Double FLOATER_COVERAGE_FAMILY2
    {
        get { return _FLOATER_COVERAGE_FAMILY2; }
        set { _FLOATER_COVERAGE_FAMILY2 = value; }
    }

    public Double FLOATER_COVERAGE_MEMBER1
    {
        get { return _FLOATER_COVERAGE_MEMBER1; }
        set { _FLOATER_COVERAGE_MEMBER1 = value; }
    }
    public Double FLOATER_COVERAGE_MEMBER2
    {
        get { return _FLOATER_COVERAGE_MEMBER2; }
        set { _FLOATER_COVERAGE_MEMBER2 = value; }
    }
    public Double FLOATER_COVERAGE_CORP1
    {
        get { return _FLOATER_COVERAGE_CORP1; }
        set { _FLOATER_COVERAGE_CORP1 = value; }
    }
    public Double FLOATER_COVERAGE_CORP2
    {
        get { return _FLOATER_COVERAGE_CORP2; }
        set { _FLOATER_COVERAGE_CORP2 = value; }
    }

    public string FLOATER_REMARKS
    {
        get { return _FLOATER_REMARKS; }
        set { _FLOATER_REMARKS = value; }
    }
    public Double BUFFER_COVERAGE_FAMILY1
    {
        get { return _BUFFER_COVERAGE_FAMILY1; }
        set { _BUFFER_COVERAGE_FAMILY1 = value; }
    }
    public Double BUFFER_COVERAGE_FAMILY2
    {
        get { return _BUFFER_COVERAGE_FAMILY2; }
        set { _BUFFER_COVERAGE_FAMILY2 = value; }
    }
    public Double BUFFER_COVERAGE_MEMBER1
    {
        get { return _BUFFER_COVERAGE_MEMBER1; }
        set { _BUFFER_COVERAGE_MEMBER1 = value; }
    }

    public Double BUFFER_COVERAGE_MEMBER2 
    {
        get { return _BUFFER_COVERAGE_MEMBER2; }
        set { _BUFFER_COVERAGE_MEMBER2 = value; }
    }
    public Double BUFFER_COVERAGE_CORP1
    {
        get { return _BUFFER_COVERAGE_CORP1; }
        set { _BUFFER_COVERAGE_CORP1 = value; }
    }
    public Double BUFFER_COVERAGE_CORP2
    {
        get { return _BUFFER_COVERAGE_CORP2; }
        set { _BUFFER_COVERAGE_CORP2 = value; }
    }
    public string BUFFER_REMARKS
    {
        get { return _BUFFER_REMARKS; }
        set { _BUFFER_REMARKS = value; }
    }

    #endregion

}
