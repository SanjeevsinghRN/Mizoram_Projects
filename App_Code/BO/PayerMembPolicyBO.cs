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
/// Summary description for PayerMembPolicyBO
/// </summary>
public class PayerMembPolicyBO
{
    #region CONSTRUCTOR
    public PayerMembPolicyBO()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    private string _MEMBERID = string.Empty;
    private string _APPNO = string.Empty;
    private string _APPDATE = string.Empty;
    private string _POLICYNO = string.Empty;

    private double _POLICYPREMIUM = 0;
    private string _POLICYTYPE = string.Empty;
    private double _POLSUM_ASSURED = 0;
    private string _MEMBTYPE = string.Empty;

    private string _CORPORATE = string.Empty;
    private string _POLICY_SDATE = string.Empty;
    private string _POLICY_CLOSEDATE = string.Empty;
    private string _FIRST_PREMDATE = string.Empty;

    private string _PREM_FREQUENCY = string.Empty;
    private string _POLICY_REMARKS = string.Empty;
    private string _POLICY_SPTERMS = string.Empty;
    private string _INSCOMPCODE = string.Empty;

    private string _INSCOMPNAME = string.Empty;
    private string _EMP_NO = string.Empty;
    private double _NOCLAIMBONUS_PERC = 0;
    private double _TOTACCUREDBONUS = 0;

    private string _LASTUPDATETIME = string.Empty;
    private double _FLOATER_COVERAGE_FAMILY = 0;
    private double _FLOATER_COVERAGE_MEMBER = 0;
    private double _FLOATER_COVERAGE_CORP = 0;

    private string _FLOATER_REMARKS = string.Empty;
    private double _BUFFER_COVERAGE_FAMILY = 0;
    private double _BUFFER_COVERAGE_MEMBER = 0;
    private double _BUFFER_COVERAGE_CORP = 0;

    private string _BUFFER_REMARKS = string.Empty;

    public string MEMBERID 
    {
        get { return _MEMBERID; }
        set { _MEMBERID = value; }
    }
    public string APPNO 
    {
        get { return _APPNO; }
        set { _APPNO = value; }
    }
    public string APPDATE 
    {
        get { return _APPDATE; }
        set { _APPDATE = value; }
    }
    public string POLICYNO 
    {
        get { return _POLICYNO; }
        set { _POLICYNO = value; }
    }

    public double POLICYPREMIUM 
    {
        get { return _POLICYPREMIUM; }
        set { _POLICYPREMIUM = value; }
    }
    public string POLICYTYPE 
    {
        get { return _POLICYTYPE; }
        set { _POLICYTYPE = value; }
    }
    public double POLSUMASSURED 
    {
        get { return _POLSUM_ASSURED; }
        set { _POLSUM_ASSURED = value; }
    }
    public string MEMBTYPE
    {
        get { return _MEMBTYPE; }
        set { _MEMBTYPE = value; }
    }

    public string CORPORATE
    {
        get { return _CORPORATE; }
        set { _CORPORATE = value; }
    }
    public string POLICYSDATE 
    {
        get { return _POLICY_SDATE; }
        set { _POLICY_SDATE = value; }
    }
    public string POLICYCLOSEDATE 
    {
        get { return _POLICY_CLOSEDATE; }
        set { _POLICY_CLOSEDATE = value; }
    }
    public string FIRSTPREMDATE 
    {
        get { return _FIRST_PREMDATE; }
        set { _FIRST_PREMDATE = value; }
    }

    public string PREM_FREQUENCY 
    {
        get { return _PREM_FREQUENCY; }
        set { _PREM_FREQUENCY = value; }
    }
    public string POLICY_REMARKS 
    {
        get { return _POLICY_REMARKS; }
        set { _POLICY_REMARKS = value; }
    }
    public string POLICY_SPTERMS 
    {
        get { return _POLICY_SPTERMS; }
        set { _POLICY_SPTERMS = value; }
    }
    public string INSCOMPCODE 
    {
        get { return _INSCOMPCODE; }
        set { _INSCOMPCODE = value; }
    }

    public string INSCOMPNAME 
    {
        get { return _INSCOMPNAME; }
        set { _INSCOMPNAME = value; }
    }
    public string EMP_NO 
    {
        get { return _EMP_NO; }
        set { _EMP_NO = value; }
    }
    public double NOCLAIMBONUS_PERC
    {
        get { return _NOCLAIMBONUS_PERC; }
        set { _NOCLAIMBONUS_PERC = value; }
    }
    public double TOTACCUREDBONUS
    {
        get { return _TOTACCUREDBONUS; }
        set { _TOTACCUREDBONUS = value; }
    }

    public string LASTUPDATETIME
    {
        get { return _LASTUPDATETIME; }
        set { _LASTUPDATETIME = value; }
    }
    public double FLOATER_COVERAGE_FAMILY
    {
        get { return _FLOATER_COVERAGE_FAMILY; }
        set { _FLOATER_COVERAGE_FAMILY = value; }
    }
    public double FLOATER_COVERAGE_MEMBER
    {
        get { return _FLOATER_COVERAGE_MEMBER; }
        set { _FLOATER_COVERAGE_MEMBER = value; }
    }
    public double FLOATER_COVERAGE_CORP
    {
        get { return _FLOATER_COVERAGE_CORP; }
        set { _FLOATER_COVERAGE_CORP = value; }
    }

    public string FLOATER_REMARKS
    {
        get { return _FLOATER_REMARKS; }
        set { _FLOATER_REMARKS = value; }
    }
    public double BUFFER_COVERAGE_FAMILY
    {
        get { return _BUFFER_COVERAGE_FAMILY; }
        set { _BUFFER_COVERAGE_FAMILY = value; }
    }
    public double BUFFER_COVERAGE_MEMBER
    {
        get { return _BUFFER_COVERAGE_MEMBER; }
        set { _BUFFER_COVERAGE_MEMBER = value; }
    }
    public double BUFFER_COVERAGE_CORP
    {
        get { return _BUFFER_COVERAGE_CORP; }
        set { _BUFFER_COVERAGE_CORP = value; }
    }

    public string BUFFER_REMARKS
    {
        get { return _BUFFER_REMARKS; }
        set { _BUFFER_REMARKS = value; }
    }

}
