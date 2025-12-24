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
/// Summary description for PayerMemberPolicyRulesBO
/// </summary>
public class PayerMemberPolicyRulesBO
{
	public PayerMemberPolicyRulesBO()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    private string _policyId = string.Empty;
    private string _policyNo = string.Empty;
    private string _insCompCode = string.Empty;
    private double _RULEID = 0;

    private string _ISCOVERAGE = string.Empty;
    private string _COMPARERULE = string.Empty;
    private string _BASEVALUE = string.Empty;
    private double _BVPERCENT = 0;

    private double _BVABS = 0;
    private double _WPRINCEPTION = 0;
    private double _WPR = 0;
    private string _SECTIONID = string.Empty;

    private string _RULE_REMARKS = string.Empty;
    private string _SECTIONCODE = string.Empty;
    private string _MEMB_PREM_ZONE = string.Empty;
    private string _MEMB_PROVIDER_ZONE = string.Empty;

    private double _COPAY_NETWORK = 0;
    private double _COPAY_NON_NETWORK = 0;

    public string PolicyId
    {
        get { return _policyId; }
        set { _policyId = value; }
    }
    public string PolicyNo
    {
        get { return _policyNo; }
        set { _policyNo = value; }
    }
    public string InsCompCode
    {
        get { return _insCompCode; }
        set { _insCompCode = value; }
    }
    public double RULEID
    {
        get { return _RULEID; }
        set { _RULEID = value; }
    }

    public string ISCOVERAGE
    {
        get { return _ISCOVERAGE; }
        set { _ISCOVERAGE = value; }
    }
    public string COMPARERULE
    {
        get { return _COMPARERULE; }
        set { _COMPARERULE = value; }
    }
    public string BASEVALUE
    {
        get { return _BASEVALUE; }
        set { _BASEVALUE = value; }
    }
    public double BVPERCENT
    {
        get { return _BVPERCENT; }
        set { _BVPERCENT = value; }
    }

    public double BVABS
    {
        get { return _BVABS; }
        set { _BVABS = value; }
    }
    public double WPRINCEPTION
    {
        get { return _WPRINCEPTION; }
        set { _WPRINCEPTION = value; }
    }
    public double WPR
    {
        get { return _WPR; }
        set { _WPR = value; }
    }
    public string SECTIONID
    {
        get { return _SECTIONID; }
        set { _SECTIONID = value; }
    }

    public string RULE_REMARKS
    {
        get { return _RULE_REMARKS; }
        set { _RULE_REMARKS = value; }
    }
    public string SECTIONCODE
    {
        get { return _SECTIONCODE; }
        set { _SECTIONCODE = value; }
    }
    public string MEMB_PREM_ZONE
    {
        get { return _MEMB_PREM_ZONE; }
        set { _MEMB_PREM_ZONE = value; }
    }
    public string MEMB_PROVIDER_ZONE
    {
        get { return _MEMB_PROVIDER_ZONE; }
        set { _MEMB_PROVIDER_ZONE = value; }
    }

    public double COPAY_NETWORK
    {
        get { return _COPAY_NETWORK; }
        set { _COPAY_NETWORK = value; }
    }
    public double COPAY_NON_NETWORK
    {
        get { return _COPAY_NON_NETWORK; }
        set { _COPAY_NON_NETWORK = value; }
    }

}
