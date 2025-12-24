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
/// Summary description for TpaClaimInfoBO
/// </summary>
public class TpaClaimInfoBO
{
	public TpaClaimInfoBO()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    private string _REFNO = string.Empty;
    private string _PH_NAME = string.Empty;
    private string _UHID = string.Empty;
    private string _PH_ADD = string.Empty;

    private string _PH_PHONE = string.Empty;
    private string _PH_CITY = string.Empty;
    private string _PH_EMAIL = string.Empty;
    private string _PH_DATE = string.Empty;

    private string _PATIENTSTATUS = string.Empty;
    private string _NOTES = string.Empty;
    private string _FO_DATE = string.Empty;
    private string _DISCHARGEDATE = string.Empty;

    private double _PR_PAIDAMOUNT = 0;
    private string _PR_DIAGNOSIS = string.Empty;
    private string _OTHER_DIAGNOSIS = string.Empty;
    private string _PROCEDURECODE = string.Empty;

    private string _PROCEDUREDESC = string.Empty;
    private DateTime _PROVIDER_SIGN_DATE ;
    private DateTime _PH_SIGN_DATE ;
    private string _PROVIDER_REP = string.Empty;

    private string _POLICY_REP = string.Empty;
    private DateTime _PHYSICALCLAIMTIME;

    private string _TREATMENT_TYPE;
    private string _SURGERYDATE;

    private string _Verify_FirstPreAuthSubmit_APVR;
    private string _Verify_FirstPreAuthSubmit_CMO;
    private string _Verify_FirstPreAuthSubmit_CH;

    private string _FOLLOWUPDATE;
    private string _CLAIMSUBMITBY = string.Empty;

    private double _ACTUAL_CLAIMAPPAMOUNT_CH = 0;
    private double _ADDITIONAL_CLAIMPERCENTAGE_CH = 0;
    private double _ADDITIONAL_CLAIMAMOUNT_CH = 0;
    public string REFNO
    {
        get { return _REFNO; }
        set { _REFNO = value; }
    }
    public string PH_NAME
    {
        get { return _PH_NAME; }
        set { _PH_NAME = value; }
    }
    public string UHID
    {
        get { return _UHID; }
        set { _UHID = value; }
    }
    public string PH_ADD
    {
        get { return _PH_ADD; }
        set { _PH_ADD = value; }
    }

    public string PH_PHONE
    {
        get { return _PH_PHONE; }
        set { _PH_PHONE = value; }
    }
    public string PH_CITY
    {
        get { return _PH_CITY; }
        set { _PH_CITY = value; }
    }
    public string PH_EMAIL
    {
        get { return _PH_EMAIL; }
        set { _PH_EMAIL = value; }
    }
    public string PH_DATE
    {
        get { return _PH_DATE; }
        set { _PH_DATE = value; }
    }

    public string PATIENTSTATUS
    {
        get { return _PATIENTSTATUS; }
        set { _PATIENTSTATUS = value; }
    }
    public string NOTES
    {
        get { return _NOTES; }
        set { _NOTES = value; }
    }
    public string FO_DATE
    {
        get { return _FO_DATE; }
        set { _FO_DATE = value; }
    }
    public string DISCHARGEDATE
    {
        get { return _DISCHARGEDATE; }
        set { _DISCHARGEDATE = value; }
    }

    public double PR_PAIDAMOUNT
    {
        get { return _PR_PAIDAMOUNT; }
        set { _PR_PAIDAMOUNT = value; }
    }
    public string PR_DIAGNOSIS
    {
        get { return _PR_DIAGNOSIS; }
        set { _PR_DIAGNOSIS = value; }
    }
    public string OTHER_DIAGNOSIS
    {
        get { return _OTHER_DIAGNOSIS; }
        set { _OTHER_DIAGNOSIS = value; }
    }
    public string PROCEDURECODE
    {
        get { return _PROCEDURECODE; }
        set { _PROCEDURECODE = value; }
    }

    public string PROCEDUREDESC
    {
        get { return _PROCEDUREDESC; }
        set { _PROCEDUREDESC = value; }
    }
    public DateTime PROVIDER_SIGN_DATE
    {
        get { return _PROVIDER_SIGN_DATE; }
        set { _PROVIDER_SIGN_DATE = value; }
    }
    public DateTime PH_SIGN_DATE
    {
        get { return _PH_SIGN_DATE; }
        set { _PH_SIGN_DATE = value; }
    }
    public string PROVIDER_REP
    {
        get { return _PROVIDER_REP; }
        set { _PROVIDER_REP = value; }
    }

    public string POLICY_REP
    {
        get { return _POLICY_REP; }
        set { _POLICY_REP = value; }
    }
    public DateTime PHYSICALCLAIMTIME
    {
        get { return _PHYSICALCLAIMTIME; }
        set { _PHYSICALCLAIMTIME = value; }
    }
    public string TREATMENT_TYPE
    {
        get { return _TREATMENT_TYPE; }
        set { _TREATMENT_TYPE = value; }
    }
    public string SURGERYDATE
    {
        get { return _SURGERYDATE; }
        set { _SURGERYDATE = value; }
    }
    public string FOLLOWUPDATE
    {
        get { return _FOLLOWUPDATE; }
        set { _FOLLOWUPDATE = value; }
    }

    public string Verify_FirstPreAuthSubmit_APVR
    {
        get { return _Verify_FirstPreAuthSubmit_APVR; }
        set { _Verify_FirstPreAuthSubmit_APVR = value; }
    }
    public string Verify_FirstPreAuthSubmit_CMO
    {
        get { return _Verify_FirstPreAuthSubmit_CMO; }
        set { _Verify_FirstPreAuthSubmit_CMO = value; }
    }
    public string Verify_FirstPreAuthSubmit_CH
    {
        get { return _Verify_FirstPreAuthSubmit_CH; }
        set { _Verify_FirstPreAuthSubmit_CH = value; }
    }

    public string CLAIMSUBMITBY
    {
        get { return _CLAIMSUBMITBY; }
        set { _CLAIMSUBMITBY = value; }
    }

    public double ACTUAL_CLAIMAPPAMOUNT_CH
    {
        get { return _ACTUAL_CLAIMAPPAMOUNT_CH; }
        set { _ACTUAL_CLAIMAPPAMOUNT_CH = value; }
    }
    public double ADDITIONAL_CLAIMPERCENTAGE_CH
    {
        get { return _ADDITIONAL_CLAIMPERCENTAGE_CH; }
        set { _ADDITIONAL_CLAIMPERCENTAGE_CH = value; }
    }
    public double ADDITIONAL_CLAIMAMOUNT_CH
    {
        get { return _ADDITIONAL_CLAIMAMOUNT_CH; }
        set { _ADDITIONAL_CLAIMAMOUNT_CH = value; }
    }

}
