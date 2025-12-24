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
/// Summary description for ClaimHistoryTableBO
/// </summary>
public class ClaimHistoryTableBO
{
	public ClaimHistoryTableBO()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    private string _REFNO = string.Empty;
    private string _HOSPCLAIMREQ = string.Empty;
    private string _CLAIMSUBTIME = string.Empty;
    private string _CLAIMPROTIME = string.Empty;

    private double _CLAIMAPPAMOUNT = 0;
    private string _CLAIMRESPSTATUS = string.Empty;
    private string _CLAIMSTATUS = string.Empty;
    private string _CLAIMNUM = string.Empty;

    private string _CLAIMAPPAMTINWORDS = string.Empty;
    private string _CLAIM_ROOMRENT = string.Empty;
    private string _CLAIM_CAPDOCFEE = string.Empty;
    private string _CLAIMAPPROVER = string.Empty;

    private string _CLAIM_OTHERS = string.Empty;
    private string _CLAIM_REMARKS = string.Empty;
    private string _HISTORYID = string.Empty;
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
    private double _PROCEDUREDESC = 0;
    private string _PROVIDER_SIGN_DATE = string.Empty;

    private string _PH_SIGN_DATE = string.Empty;
    private string _PROVIDER_REP = string.Empty;
    private string _POLICY_REP = string.Empty;

    private string _DISCHARGE_TYPE = string.Empty;

    private string _TREATMENT_TYPE = string.Empty;
    private string _SURGERYDATE = string.Empty;

    private string _DISCHARGE_FILE = string.Empty;
    private string _DISCHARGE_REMARKS = string.Empty;
    private string _DISCHARGE_CONFIRM = string.Empty;

    private string _FOLLOWUPDATE = string.Empty;
    private string _Verify_FirstPreAuthSubmit_APVR;
    private string _Verify_FirstPreAuthSubmit_CMO;
    private string _Verify_FirstPreAuthSubmit_CH;
    String _trnEventDate = String.Empty;
    private String _TREATDOCTOR1 = String.Empty;
    private String _TREATDOCTOR_DESIGN1 = String.Empty;
    private String _DOCREGNO1 = String.Empty;
    private String _DOCPHNNO1 = String.Empty;
    private String _TREATDOCTOR2 = String.Empty;
    private String _TREATDOCTOR_DESIGN2 = String.Empty;
    private String _DOCREGNO2 = String.Empty;
    private String _DOCPHNNO2 = String.Empty;
    private String _TREATDOCTOR3 = String.Empty;
    private String _TREATDOCTOR_DESIGN3 = String.Empty;
    private String _DOCREGNO3 = String.Empty;
    private String _DOCPHNNO3 = String.Empty;
    private string _HIGHENDDRUG = string.Empty;
    private string _INVESTIGATION = string.Empty;






    private string _PACKAGE_PROC1_AP = string.Empty;
    private string _PACKAGE_PROC1_RATE_AP = string.Empty;
    private string _PACKAGE_PROC1_NOOFSTAY_FLAG_AP = string.Empty;
    private string _PACKAGE_PROC1_NOOFSTAY_AP = string.Empty;
    private string _PACKAGE_PROC1_SUB_TOTAL_AP = string.Empty;
    private string _PACKAGE_PROC2_AP = string.Empty;
    private string _PACKAGE_PROC2_RATE_AP = string.Empty;
    private string _PACKAGE_PROC2_NOOFSTAY_FLAG_AP = string.Empty;
    private string _PACKAGE_PROC2_NOOFSTAY_AP = string.Empty;
    private string _PACKAGE_PROC2_SUB_TOTAL_AP = string.Empty;
    private string _PACKAGE_PROC3_AP = string.Empty;
    private string _PACKAGE_PROC3_RATE_AP = string.Empty;
    private string _PACKAGE_PROC3_NOOFSTAY_FLAG_AP = string.Empty;
    private string _PACKAGE_PROC3_NOOFSTAY_AP = string.Empty;
    private string _PACKAGE_PROC3_SUB_TOTAL_AP = string.Empty;
    private string _PACKAGE_PROC4_AP = string.Empty;
    private string _PACKAGE_PROC4_RATE_AP = string.Empty;
    private string _PACKAGE_PROC4_NOOFSTAY_FLAG_AP = string.Empty;
    private string _PACKAGE_PROC4_NOOFSTAY_AP = string.Empty;
    private string _PACKAGE_PROC4_SUB_TOTAL_AP = string.Empty;
    private string _PACKAGE_PROC5_AP = string.Empty;
    private string _PACKAGE_PROC5_RATE_AP = string.Empty;
    private string _PACKAGE_PROC5_NOOFSTAY_FLAG_AP = string.Empty;
    private string _PACKAGE_PROC5_NOOFSTAY_AP = string.Empty;
    private string _PACKAGE_PROC5_SUB_TOTAL_AP = string.Empty;
    private string _PACKAGE_PROC6_AP = string.Empty;
    private string _PACKAGE_PROC6_RATE_AP = string.Empty;
    private string _PACKAGE_PROC6_NOOFSTAY_FLAG_AP = string.Empty;
    private string _PACKAGE_PROC6_NOOFSTAY_AP = string.Empty;
    private string _PACKAGE_PROC6_SUB_TOTAL_AP = string.Empty;
    private string _PACKAGE_PROC7_AP = string.Empty;
    private string _PACKAGE_PROC7_RATE_AP = string.Empty;
    private string _PACKAGE_PROC7_NOOFSTAY_FLAG_AP = string.Empty;
    private string _PACKAGE_PROC7_NOOFSTAY_AP = string.Empty;
    private string _PACKAGE_PROC7_SUB_TOTAL_AP = string.Empty;
    private string _PACKAGE_PROC8_AP = string.Empty;
    private string _PACKAGE_PROC8_RATE_AP = string.Empty;
    private string _PACKAGE_PROC8_NOOFSTAY_FLAG_AP = string.Empty;
    private string _PACKAGE_PROC8_NOOFSTAY_AP = string.Empty;
    private string _PACKAGE_PROC8_SUB_TOTAL_AP = string.Empty;
    private string _PACKAGE_PROC9_AP = string.Empty;
    private string _PACKAGE_PROC9_RATE_AP = string.Empty;
    private string _PACKAGE_PROC9_NOOFSTAY_FLAG_AP = string.Empty;
    private string _PACKAGE_PROC9_NOOFSTAY_AP = string.Empty;
    private string _PACKAGE_PROC9_SUB_TOTAL_AP = string.Empty;
    private string _PACKAGE_PROC10_AP = string.Empty;
    private string _PACKAGE_PROC10_RATE_AP = string.Empty;
    private string _PACKAGE_PROC10_NOOFSTAY_FLAG_AP = string.Empty;
    private string _PACKAGE_PROC10_NOOFSTAY_AP = string.Empty;
    private string _PACKAGE_PROC10_SUB_TOTAL_AP = string.Empty;
    private string _PACKAGE_PROC11_AP = string.Empty;
    private string _PACKAGE_PROC11_RATE_AP = string.Empty;
    private string _PACKAGE_PROC11_NOOFSTAY_FLAG_AP = string.Empty;
    private string _PACKAGE_PROC11_NOOFSTAY_AP = string.Empty;
    private string _PACKAGE_PROC11_SUB_TOTAL_AP = string.Empty;
    private string _PACKAGE_PROC12_AP = string.Empty;
    private string _PACKAGE_PROC12_RATE_AP = string.Empty;
    private string _PACKAGE_PROC12_NOOFSTAY_FLAG_AP = string.Empty;
    private string _PACKAGE_PROC12_NOOFSTAY_AP = string.Empty;
    private string _PACKAGE_PROC12_SUB_TOTAL_AP = string.Empty;
    private string _PACKAGE_PROC13_AP = string.Empty;
    private string _PACKAGE_PROC13_RATE_AP = string.Empty;
    private string _PACKAGE_PROC13_NOOFSTAY_FLAG_AP = string.Empty;
    private string _PACKAGE_PROC13_NOOFSTAY_AP = string.Empty;
    private string _PACKAGE_PROC13_SUB_TOTAL_AP = string.Empty;
    private string _PACKAGE_PROC14_AP = string.Empty;
    private string _PACKAGE_PROC14_RATE_AP = string.Empty;
    private string _PACKAGE_PROC14_NOOFSTAY_FLAG_AP = string.Empty;
    private string _PACKAGE_PROC14_NOOFSTAY_AP = string.Empty;
    private string _PACKAGE_PROC14_SUB_TOTAL_AP = string.Empty;
    private string _PACKAGE_PROC15_AP = string.Empty;
    private string _PACKAGE_PROC15_RATE_AP = string.Empty;
    private string _PACKAGE_PROC15_NOOFSTAY_FLAG_AP = string.Empty;
    private string _PACKAGE_PROC15_NOOFSTAY_AP = string.Empty;
    private string _PACKAGE_PROC15_SUB_TOTAL_AP = string.Empty;
    private string _PACKAGE_PROC16_AP = string.Empty;
    private string _PACKAGE_PROC16_RATE_AP = string.Empty;
    private string _PACKAGE_PROC16_NOOFSTAY_FLAG_AP = string.Empty;
    private string _PACKAGE_PROC16_NOOFSTAY_AP = string.Empty;
    private string _PACKAGE_PROC16_SUB_TOTAL_AP = string.Empty;
    private string _PACKAGE_PROC17_AP = string.Empty;
    private string _PACKAGE_PROC17_RATE_AP = string.Empty;
    private string _PACKAGE_PROC17_NOOFSTAY_FLAG_AP = string.Empty;
    private string _PACKAGE_PROC17_NOOFSTAY_AP = string.Empty;
    private string _PACKAGE_PROC17_SUB_TOTAL_AP = string.Empty;
    private string _PACKAGE_PROC18_AP = string.Empty;
    private string _PACKAGE_PROC18_RATE_AP = string.Empty;
    private string _PACKAGE_PROC18_NOOFSTAY_FLAG_AP = string.Empty;
    private string _PACKAGE_PROC18_NOOFSTAY_AP = string.Empty;
    private string _PACKAGE_PROC18_SUB_TOTAL_AP = string.Empty;
    private string _PACKAGE_PROC19_AP = string.Empty;
    private string _PACKAGE_PROC19_RATE_AP = string.Empty;
    private string _PACKAGE_PROC19_NOOFSTAY_FLAG_AP = string.Empty;
    private string _PACKAGE_PROC19_NOOFSTAY_AP = string.Empty;
    private string _PACKAGE_PROC19_SUB_TOTAL_AP = string.Empty;
    private string _PACKAGE_PROC20_AP = string.Empty;
    private string _PACKAGE_PROC20_RATE_AP = string.Empty;
    private string _PACKAGE_PROC20_NOOFSTAY_FLAG_AP = string.Empty;
    private string _PACKAGE_PROC20_NOOFSTAY_AP = string.Empty;
    private string _PACKAGE_PROC20_SUB_TOTAL_AP = string.Empty;
    private string _HIGHENDDRUG_APPROVAL_AMOUNT = string.Empty;
    private string _INVESTIGATION_APPROVAL_AMOUNT = string.Empty;
    private string _TOTAL_CLAIM_PACKAGE_COST_AP = string.Empty;

    private string _PACKAGE_PROC1_NOOFSTAY_COUNT_AP = string.Empty;
    private string _PACKAGE_PROC2_NOOFSTAY_COUNT_AP = string.Empty;
    private string _PACKAGE_PROC3_NOOFSTAY_COUNT_AP = string.Empty;
    private string _PACKAGE_PROC4_NOOFSTAY_COUNT_AP = string.Empty;
    private string _PACKAGE_PROC5_NOOFSTAY_COUNT_AP = string.Empty;
    private string _PACKAGE_PROC6_NOOFSTAY_COUNT_AP = string.Empty;
    private string _PACKAGE_PROC7_NOOFSTAY_COUNT_AP = string.Empty;
    private string _PACKAGE_PROC8_NOOFSTAY_COUNT_AP = string.Empty;
    private string _PACKAGE_PROC9_NOOFSTAY_COUNT_AP = string.Empty;
    private string _PACKAGE_PROC10_NOOFSTAY_COUNT_AP = string.Empty;
    private string _PACKAGE_PROC11_NOOFSTAY_COUNT_AP = string.Empty;
    private string _PACKAGE_PROC12_NOOFSTAY_COUNT_AP = string.Empty;
    private string _PACKAGE_PROC13_NOOFSTAY_COUNT_AP = string.Empty;
    private string _PACKAGE_PROC14_NOOFSTAY_COUNT_AP = string.Empty;
    private string _PACKAGE_PROC15_NOOFSTAY_COUNT_AP = string.Empty;
    private string _PACKAGE_PROC16_NOOFSTAY_COUNT_AP = string.Empty;
    private string _PACKAGE_PROC17_NOOFSTAY_COUNT_AP = string.Empty;
    private string _PACKAGE_PROC18_NOOFSTAY_COUNT_AP = string.Empty;
    private string _PACKAGE_PROC19_NOOFSTAY_COUNT_AP = string.Empty;
    private string _PACKAGE_PROC20_NOOFSTAY_COUNT_AP = string.Empty;



    public string REFNO
    {
        get { return _REFNO; }
        set { _REFNO = value; }
    }
    public string HOSPCLAIMREQ
    {
        get { return _HOSPCLAIMREQ; }
        set { _HOSPCLAIMREQ = value; }
    }
    public string CLAIMSUBTIME
    {
        get { return _CLAIMSUBTIME; }
        set { _CLAIMSUBTIME = value; }
    }
    public string CLAIMPROTIME
    {
        get { return _CLAIMPROTIME; }
        set { _CLAIMPROTIME = value; }
    }

    public double CLAIMAPPAMOUNT
    {
        get { return _CLAIMAPPAMOUNT; }
        set { _CLAIMAPPAMOUNT = value; }
    }
    public string CLAIMRESPSTATUS
    {
        get { return _CLAIMRESPSTATUS; }
        set { _CLAIMRESPSTATUS = value; }
    }
    public string CLAIMSTATUS
    {
        get { return _CLAIMSTATUS; }
        set { _CLAIMSTATUS = value; }
    }
    public string CLAIMNUM
    {
        get { return _CLAIMNUM; }
        set { _CLAIMNUM = value; }
    }

    public string CLAIMAPPAMTINWORDS
    {
        get { return _CLAIMAPPAMTINWORDS; }
        set { _CLAIMAPPAMTINWORDS = value; }
    }
    public string CLAIM_ROOMRENT
    {
        get { return _CLAIM_ROOMRENT; }
        set { _CLAIM_ROOMRENT = value; }
    }
    public string CLAIM_CAPDOCFEE
    {
        get { return _CLAIM_CAPDOCFEE; }
        set { _CLAIM_CAPDOCFEE = value; }
    }
    public string CLAIMAPPROVER
    {
        get { return _CLAIMAPPROVER; }
        set { _CLAIMAPPROVER = value; }
    }

    public string CLAIM_OTHERS
    {
        get { return _CLAIM_OTHERS; }
        set { _CLAIM_OTHERS = value; }
    }
    public string CLAIM_REMARKS
    {
        get { return _CLAIM_REMARKS; }
        set { _CLAIM_REMARKS = value; }
    }
    public string HISTORYID
    {
        get { return _HISTORYID; }
        set { _HISTORYID = value; }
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
    public double PROCEDUREDESC
    {
        get { return _PROCEDUREDESC; }
        set { _PROCEDUREDESC = value; }
    }
    public string PROVIDER_SIGN_DATE
    {
        get { return _PROVIDER_SIGN_DATE; }
        set { _PROVIDER_SIGN_DATE = value; }
    }

    public string PH_SIGN_DATE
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
    public string DISCHARGE_TYPE
    {
        get { return _DISCHARGE_TYPE; }
        set { _DISCHARGE_TYPE = value; }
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

    public string DISCHARGE_FILE
    {
        get { return _DISCHARGE_FILE; }
        set { _DISCHARGE_FILE = value; }
    }
    public string DISCHARGE_REMARKS
    {
        get { return _DISCHARGE_REMARKS; }
        set { _DISCHARGE_REMARKS = value; }
    }
    public string DISCHARGE_CONFIRM
    {
        get { return _DISCHARGE_CONFIRM; }
        set { _DISCHARGE_CONFIRM = value; }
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
    public string trnEventDate
    {
        get { return _trnEventDate; }
        set { _trnEventDate = value; }
    }

    public string TREATDOCTOR1
    {
        get { return _TREATDOCTOR1; }
        set { _TREATDOCTOR1 = value; }
    }
    public string TREATDOCTOR_DESIGN1
    {
        get { return _TREATDOCTOR_DESIGN1; }
        set { _TREATDOCTOR_DESIGN1 = value; }
    }
    public string DOCREGNO1
    {
        get { return _DOCREGNO1; }
        set { _DOCREGNO1 = value; }
    }
    public string DOCPHNNO1
    {
        get { return _DOCPHNNO1; }
        set { _DOCPHNNO1 = value; }
    }

    public string TREATDOCTOR2
    {
        get { return _TREATDOCTOR2; }
        set { _TREATDOCTOR2 = value; }
    }
    public string TREATDOCTOR_DESIGN2
    {
        get { return _TREATDOCTOR_DESIGN2; }
        set { _TREATDOCTOR_DESIGN2 = value; }
    }
    public string DOCREGNO2
    {
        get { return _DOCREGNO2; }
        set { _DOCREGNO2 = value; }
    }
    public string DOCPHNNO2
    {
        get { return _DOCPHNNO2; }
        set { _DOCPHNNO2 = value; }
    }

    public string TREATDOCTOR3
    {
        get { return _TREATDOCTOR3; }
        set { _TREATDOCTOR3 = value; }
    }
    public string TREATDOCTOR_DESIGN3
    {
        get { return _TREATDOCTOR_DESIGN3; }
        set { _TREATDOCTOR_DESIGN3 = value; }
    }
    public string DOCREGNO3
    {
        get { return _DOCREGNO3; }
        set { _DOCREGNO3 = value; }
    }
    public string DOCPHNNO3
    {
        get { return _DOCPHNNO3; }
        set { _DOCPHNNO3 = value; }
    }
    public string HIGHENDDRUG
    {
        get { return _HIGHENDDRUG; }
        set { _HIGHENDDRUG = value; }
    }
    public string INVESTIGATION
    {
        get { return _INVESTIGATION; }
        set { _INVESTIGATION = value; }
    }

 
    public string PACKAGE_PROC1_AP
    {
        get { return _PACKAGE_PROC1_AP; }
        set { _PACKAGE_PROC1_AP = value; }
    }

    public string PACKAGE_PROC1_RATE_AP
    {
        get { return _PACKAGE_PROC1_RATE_AP; }
        set { _PACKAGE_PROC1_RATE_AP = value; }
    }
    public string PACKAGE_PROC1_NOOFSTAY_FLAG_AP
    {
        get { return _PACKAGE_PROC1_NOOFSTAY_FLAG_AP; }
        set { _PACKAGE_PROC1_NOOFSTAY_FLAG_AP = value; }
    }

    public string PACKAGE_PROC1_NOOFSTAY_AP
    {
        get { return _PACKAGE_PROC1_NOOFSTAY_AP; }
        set { _PACKAGE_PROC1_NOOFSTAY_AP = value; }
    }

    public string PACKAGE_PROC1_SUB_TOTAL_AP
    {
        get { return _PACKAGE_PROC1_SUB_TOTAL_AP; }
        set { _PACKAGE_PROC1_SUB_TOTAL_AP = value; }
    }


    public string PACKAGE_PROC2_AP
    {
        get { return _PACKAGE_PROC2_AP; }
        set { _PACKAGE_PROC2_AP = value; }
    }

    public string PACKAGE_PROC2_RATE_AP
    {
        get { return _PACKAGE_PROC2_RATE_AP; }
        set { _PACKAGE_PROC2_RATE_AP = value; }
    }
    public string PACKAGE_PROC2_NOOFSTAY_FLAG_AP
    {
        get { return _PACKAGE_PROC2_NOOFSTAY_FLAG_AP; }
        set { _PACKAGE_PROC2_NOOFSTAY_FLAG_AP = value; }
    }

    public string PACKAGE_PROC2_NOOFSTAY_AP
    {
        get { return _PACKAGE_PROC2_NOOFSTAY_AP; }
        set { _PACKAGE_PROC2_NOOFSTAY_AP = value; }
    }

    public string PACKAGE_PROC2_SUB_TOTAL_AP
    {
        get { return _PACKAGE_PROC2_SUB_TOTAL_AP; }
        set { _PACKAGE_PROC2_SUB_TOTAL_AP = value; }
    }

    public string PACKAGE_PROC3_AP
    {
        get { return _PACKAGE_PROC3_AP; }
        set { _PACKAGE_PROC3_AP = value; }
    }

    public string PACKAGE_PROC3_RATE_AP
    {
        get { return _PACKAGE_PROC3_RATE_AP; }
        set { _PACKAGE_PROC3_RATE_AP = value; }
    }
    public string PACKAGE_PROC3_NOOFSTAY_FLAG_AP
    {
        get { return _PACKAGE_PROC3_NOOFSTAY_FLAG_AP; }
        set { _PACKAGE_PROC3_NOOFSTAY_FLAG_AP = value; }
    }

    public string PACKAGE_PROC3_NOOFSTAY_AP
    {
        get { return _PACKAGE_PROC3_NOOFSTAY_AP; }
        set { _PACKAGE_PROC3_NOOFSTAY_AP = value; }
    }

    public string PACKAGE_PROC3_SUB_TOTAL_AP
    {
        get { return _PACKAGE_PROC3_SUB_TOTAL_AP; }
        set { _PACKAGE_PROC3_SUB_TOTAL_AP = value; }
    }


    public string PACKAGE_PROC4_AP
    {
        get { return _PACKAGE_PROC4_AP; }
        set { _PACKAGE_PROC4_AP = value; }
    }

    public string PACKAGE_PROC4_RATE_AP
    {
        get { return _PACKAGE_PROC4_RATE_AP; }
        set { _PACKAGE_PROC4_RATE_AP = value; }
    }
    public string PACKAGE_PROC4_NOOFSTAY_FLAG_AP
    {
        get { return _PACKAGE_PROC4_NOOFSTAY_FLAG_AP; }
        set { _PACKAGE_PROC4_NOOFSTAY_FLAG_AP = value; }
    }

    public string PACKAGE_PROC4_NOOFSTAY_AP
    {
        get { return _PACKAGE_PROC4_NOOFSTAY_AP; }
        set { _PACKAGE_PROC4_NOOFSTAY_AP = value; }
    }

    public string PACKAGE_PROC4_SUB_TOTAL_AP
    {
        get { return _PACKAGE_PROC4_SUB_TOTAL_AP; }
        set { _PACKAGE_PROC4_SUB_TOTAL_AP = value; }
    }

    public string PACKAGE_PROC5_AP
    {
        get { return _PACKAGE_PROC5_AP; }
        set { _PACKAGE_PROC5_AP = value; }
    }

    public string PACKAGE_PROC5_RATE_AP
    {
        get { return _PACKAGE_PROC5_RATE_AP; }
        set { _PACKAGE_PROC5_RATE_AP = value; }
    }
    public string PACKAGE_PROC5_NOOFSTAY_FLAG_AP
    {
        get { return _PACKAGE_PROC5_NOOFSTAY_FLAG_AP; }
        set { _PACKAGE_PROC5_NOOFSTAY_FLAG_AP = value; }
    }

    public string PACKAGE_PROC5_NOOFSTAY_AP
    {
        get { return _PACKAGE_PROC5_NOOFSTAY_AP; }
        set { _PACKAGE_PROC5_NOOFSTAY_AP = value; }
    }

    public string PACKAGE_PROC5_SUB_TOTAL_AP
    {
        get { return _PACKAGE_PROC5_SUB_TOTAL_AP; }
        set { _PACKAGE_PROC5_SUB_TOTAL_AP = value; }
    }

    public string PACKAGE_PROC6_AP
    {
        get { return _PACKAGE_PROC6_AP; }
        set { _PACKAGE_PROC6_AP = value; }
    }

    public string PACKAGE_PROC6_RATE_AP
    {
        get { return _PACKAGE_PROC6_RATE_AP; }
        set { _PACKAGE_PROC6_RATE_AP = value; }
    }
    public string PACKAGE_PROC6_NOOFSTAY_FLAG_AP
    {
        get { return _PACKAGE_PROC6_NOOFSTAY_FLAG_AP; }
        set { _PACKAGE_PROC6_NOOFSTAY_FLAG_AP = value; }
    }

    public string PACKAGE_PROC6_NOOFSTAY_AP
    {
        get { return _PACKAGE_PROC6_NOOFSTAY_AP; }
        set { _PACKAGE_PROC6_NOOFSTAY_AP = value; }
    }

    public string PACKAGE_PROC6_SUB_TOTAL_AP
    {
        get { return _PACKAGE_PROC6_SUB_TOTAL_AP; }
        set { _PACKAGE_PROC6_SUB_TOTAL_AP = value; }
    }

    public string PACKAGE_PROC7_AP
    {
        get { return _PACKAGE_PROC7_AP; }
        set { _PACKAGE_PROC7_AP = value; }
    }

    public string PACKAGE_PROC7_RATE_AP
    {
        get { return _PACKAGE_PROC7_RATE_AP; }
        set { _PACKAGE_PROC7_RATE_AP = value; }
    }
    public string PACKAGE_PROC7_NOOFSTAY_FLAG_AP
    {
        get { return _PACKAGE_PROC7_NOOFSTAY_FLAG_AP; }
        set { _PACKAGE_PROC7_NOOFSTAY_FLAG_AP = value; }
    }

    public string PACKAGE_PROC7_NOOFSTAY_AP
    {
        get { return _PACKAGE_PROC7_NOOFSTAY_AP; }
        set { _PACKAGE_PROC7_NOOFSTAY_AP = value; }
    }

    public string PACKAGE_PROC7_SUB_TOTAL_AP
    {
        get { return _PACKAGE_PROC7_SUB_TOTAL_AP; }
        set { _PACKAGE_PROC7_SUB_TOTAL_AP = value; }
    }

    public string PACKAGE_PROC8_AP
    {
        get { return _PACKAGE_PROC8_AP; }
        set { _PACKAGE_PROC8_AP = value; }
    }

    public string PACKAGE_PROC8_RATE_AP
    {
        get { return _PACKAGE_PROC8_RATE_AP; }
        set { _PACKAGE_PROC8_RATE_AP = value; }
    }
    public string PACKAGE_PROC8_NOOFSTAY_FLAG_AP
    {
        get { return _PACKAGE_PROC8_NOOFSTAY_FLAG_AP; }
        set { _PACKAGE_PROC8_NOOFSTAY_FLAG_AP = value; }
    }

    public string PACKAGE_PROC8_NOOFSTAY_AP
    {
        get { return _PACKAGE_PROC8_NOOFSTAY_AP; }
        set { _PACKAGE_PROC8_NOOFSTAY_AP = value; }
    }

    public string PACKAGE_PROC8_SUB_TOTAL_AP
    {
        get { return _PACKAGE_PROC8_SUB_TOTAL_AP; }
        set { _PACKAGE_PROC8_SUB_TOTAL_AP = value; }
    }

    public string PACKAGE_PROC9_AP
    {
        get { return _PACKAGE_PROC9_AP; }
        set { _PACKAGE_PROC9_AP = value; }
    }

    public string PACKAGE_PROC9_RATE_AP
    {
        get { return _PACKAGE_PROC9_RATE_AP; }
        set { _PACKAGE_PROC9_RATE_AP = value; }
    }
    public string PACKAGE_PROC9_NOOFSTAY_FLAG_AP
    {
        get { return _PACKAGE_PROC9_NOOFSTAY_FLAG_AP; }
        set { _PACKAGE_PROC9_NOOFSTAY_FLAG_AP = value; }
    }

    public string PACKAGE_PROC9_NOOFSTAY_AP
    {
        get { return _PACKAGE_PROC9_NOOFSTAY_AP; }
        set { _PACKAGE_PROC9_NOOFSTAY_AP = value; }
    }

    public string PACKAGE_PROC9_SUB_TOTAL_AP
    {
        get { return _PACKAGE_PROC9_SUB_TOTAL_AP; }
        set { _PACKAGE_PROC9_SUB_TOTAL_AP = value; }
    }

    public string PACKAGE_PROC10_AP
    {
        get { return _PACKAGE_PROC10_AP; }
        set { _PACKAGE_PROC10_AP = value; }
    }

    public string PACKAGE_PROC10_RATE_AP
    {
        get { return _PACKAGE_PROC10_RATE_AP; }
        set { _PACKAGE_PROC10_RATE_AP = value; }
    }
    public string PACKAGE_PROC10_NOOFSTAY_FLAG_AP
    {
        get { return _PACKAGE_PROC10_NOOFSTAY_FLAG_AP; }
        set { _PACKAGE_PROC10_NOOFSTAY_FLAG_AP = value; }
    }

    public string PACKAGE_PROC10_NOOFSTAY_AP
    {
        get { return _PACKAGE_PROC10_NOOFSTAY_AP; }
        set { _PACKAGE_PROC10_NOOFSTAY_AP = value; }
    }

    public string PACKAGE_PROC10_SUB_TOTAL_AP
    {
        get { return _PACKAGE_PROC10_SUB_TOTAL_AP; }
        set { _PACKAGE_PROC10_SUB_TOTAL_AP = value; }
    }

    public string PACKAGE_PROC11_AP
    {
        get { return _PACKAGE_PROC11_AP; }
        set { _PACKAGE_PROC11_AP = value; }
    }

    public string PACKAGE_PROC11_RATE_AP
    {
        get { return _PACKAGE_PROC11_RATE_AP; }
        set { _PACKAGE_PROC11_RATE_AP = value; }
    }
    public string PACKAGE_PROC11_NOOFSTAY_FLAG_AP
    {
        get { return _PACKAGE_PROC11_NOOFSTAY_FLAG_AP; }
        set { _PACKAGE_PROC11_NOOFSTAY_FLAG_AP = value; }
    }

    public string PACKAGE_PROC11_NOOFSTAY_AP
    {
        get { return _PACKAGE_PROC11_NOOFSTAY_AP; }
        set { _PACKAGE_PROC11_NOOFSTAY_AP = value; }
    }

    public string PACKAGE_PROC11_SUB_TOTAL_AP
    {
        get { return _PACKAGE_PROC11_SUB_TOTAL_AP; }
        set { _PACKAGE_PROC11_SUB_TOTAL_AP = value; }
    }

    public string PACKAGE_PROC12_AP
    {
        get { return _PACKAGE_PROC12_AP; }
        set { _PACKAGE_PROC12_AP = value; }
    }

    public string PACKAGE_PROC12_RATE_AP
    {
        get { return _PACKAGE_PROC12_RATE_AP; }
        set { _PACKAGE_PROC12_RATE_AP = value; }
    }
    public string PACKAGE_PROC12_NOOFSTAY_FLAG_AP
    {
        get { return _PACKAGE_PROC12_NOOFSTAY_FLAG_AP; }
        set { _PACKAGE_PROC12_NOOFSTAY_FLAG_AP = value; }
    }

    public string PACKAGE_PROC12_NOOFSTAY_AP
    {
        get { return _PACKAGE_PROC12_NOOFSTAY_AP; }
        set { _PACKAGE_PROC12_NOOFSTAY_AP = value; }
    }

    public string PACKAGE_PROC12_SUB_TOTAL_AP
    {
        get { return _PACKAGE_PROC12_SUB_TOTAL_AP; }
        set { _PACKAGE_PROC12_SUB_TOTAL_AP = value; }
    }

    public string PACKAGE_PROC13_AP
    {
        get { return _PACKAGE_PROC13_AP; }
        set { _PACKAGE_PROC13_AP = value; }
    }

    public string PACKAGE_PROC13_RATE_AP
    {
        get { return _PACKAGE_PROC13_RATE_AP; }
        set { _PACKAGE_PROC13_RATE_AP = value; }
    }
    public string PACKAGE_PROC13_NOOFSTAY_FLAG_AP
    {
        get { return _PACKAGE_PROC13_NOOFSTAY_FLAG_AP; }
        set { _PACKAGE_PROC13_NOOFSTAY_FLAG_AP = value; }
    }

    public string PACKAGE_PROC13_NOOFSTAY_AP
    {
        get { return _PACKAGE_PROC13_NOOFSTAY_AP; }
        set { _PACKAGE_PROC13_NOOFSTAY_AP = value; }
    }

    public string PACKAGE_PROC13_SUB_TOTAL_AP
    {
        get { return _PACKAGE_PROC13_SUB_TOTAL_AP; }
        set { _PACKAGE_PROC13_SUB_TOTAL_AP = value; }
    }

    public string PACKAGE_PROC14_AP
    {
        get { return _PACKAGE_PROC14_AP; }
        set { _PACKAGE_PROC14_AP = value; }
    }

    public string PACKAGE_PROC14_RATE_AP
    {
        get { return _PACKAGE_PROC14_RATE_AP; }
        set { _PACKAGE_PROC14_RATE_AP = value; }
    }
    public string PACKAGE_PROC14_NOOFSTAY_FLAG_AP
    {
        get { return _PACKAGE_PROC14_NOOFSTAY_FLAG_AP; }
        set { _PACKAGE_PROC14_NOOFSTAY_FLAG_AP = value; }
    }

    public string PACKAGE_PROC14_NOOFSTAY_AP
    {
        get { return _PACKAGE_PROC14_NOOFSTAY_AP; }
        set { _PACKAGE_PROC14_NOOFSTAY_AP = value; }
    }

    public string PACKAGE_PROC14_SUB_TOTAL_AP
    {
        get { return _PACKAGE_PROC14_SUB_TOTAL_AP; }
        set { _PACKAGE_PROC14_SUB_TOTAL_AP = value; }
    }

    public string PACKAGE_PROC15_AP
    {
        get { return _PACKAGE_PROC15_AP; }
        set { _PACKAGE_PROC15_AP = value; }
    }

    public string PACKAGE_PROC15_RATE_AP
    {
        get { return _PACKAGE_PROC15_RATE_AP; }
        set { _PACKAGE_PROC15_RATE_AP = value; }
    }
    public string PACKAGE_PROC15_NOOFSTAY_FLAG_AP
    {
        get { return _PACKAGE_PROC15_NOOFSTAY_FLAG_AP; }
        set { _PACKAGE_PROC15_NOOFSTAY_FLAG_AP = value; }
    }

    public string PACKAGE_PROC15_NOOFSTAY_AP
    {
        get { return _PACKAGE_PROC15_NOOFSTAY_AP; }
        set { _PACKAGE_PROC15_NOOFSTAY_AP = value; }
    }

    public string PACKAGE_PROC15_SUB_TOTAL_AP
    {
        get { return _PACKAGE_PROC15_SUB_TOTAL_AP; }
        set { _PACKAGE_PROC15_SUB_TOTAL_AP = value; }
    }

    public string PACKAGE_PROC16_AP
    {
        get { return _PACKAGE_PROC16_AP; }
        set { _PACKAGE_PROC16_AP = value; }
    }

    public string PACKAGE_PROC16_RATE_AP
    {
        get { return _PACKAGE_PROC16_RATE_AP; }
        set { _PACKAGE_PROC16_RATE_AP = value; }
    }
    public string PACKAGE_PROC16_NOOFSTAY_FLAG_AP
    {
        get { return _PACKAGE_PROC16_NOOFSTAY_FLAG_AP; }
        set { _PACKAGE_PROC16_NOOFSTAY_FLAG_AP = value; }
    }

    public string PACKAGE_PROC16_NOOFSTAY_AP
    {
        get { return _PACKAGE_PROC16_NOOFSTAY_AP; }
        set { _PACKAGE_PROC16_NOOFSTAY_AP = value; }
    }

    public string PACKAGE_PROC16_SUB_TOTAL_AP
    {
        get { return _PACKAGE_PROC16_SUB_TOTAL_AP; }
        set { _PACKAGE_PROC16_SUB_TOTAL_AP = value; }
    }

    public string PACKAGE_PROC17_AP
    {
        get { return _PACKAGE_PROC17_AP; }
        set { _PACKAGE_PROC17_AP = value; }
    }

    public string PACKAGE_PROC17_RATE_AP
    {
        get { return _PACKAGE_PROC17_RATE_AP; }
        set { _PACKAGE_PROC17_RATE_AP = value; }
    }
    public string PACKAGE_PROC17_NOOFSTAY_FLAG_AP
    {
        get { return _PACKAGE_PROC17_NOOFSTAY_FLAG_AP; }
        set { _PACKAGE_PROC17_NOOFSTAY_FLAG_AP = value; }
    }

    public string PACKAGE_PROC17_NOOFSTAY_AP
    {
        get { return _PACKAGE_PROC17_NOOFSTAY_AP; }
        set { _PACKAGE_PROC17_NOOFSTAY_AP = value; }
    }

    public string PACKAGE_PROC17_SUB_TOTAL_AP
    {
        get { return _PACKAGE_PROC17_SUB_TOTAL_AP; }
        set { _PACKAGE_PROC17_SUB_TOTAL_AP = value; }
    }

    public string PACKAGE_PROC18_AP
    {
        get { return _PACKAGE_PROC18_AP; }
        set { _PACKAGE_PROC18_AP = value; }
    }

    public string PACKAGE_PROC18_RATE_AP
    {
        get { return _PACKAGE_PROC18_RATE_AP; }
        set { _PACKAGE_PROC18_RATE_AP = value; }
    }
    public string PACKAGE_PROC18_NOOFSTAY_FLAG_AP
    {
        get { return _PACKAGE_PROC18_NOOFSTAY_FLAG_AP; }
        set { _PACKAGE_PROC18_NOOFSTAY_FLAG_AP = value; }
    }

    public string PACKAGE_PROC18_NOOFSTAY_AP
    {
        get { return _PACKAGE_PROC18_NOOFSTAY_AP; }
        set { _PACKAGE_PROC18_NOOFSTAY_AP = value; }
    }

    public string PACKAGE_PROC18_SUB_TOTAL_AP
    {
        get { return _PACKAGE_PROC18_SUB_TOTAL_AP; }
        set { _PACKAGE_PROC18_SUB_TOTAL_AP = value; }
    }

    public string PACKAGE_PROC19_AP
    {
        get { return _PACKAGE_PROC19_AP; }
        set { _PACKAGE_PROC19_AP = value; }
    }

    public string PACKAGE_PROC19_RATE_AP
    {
        get { return _PACKAGE_PROC19_RATE_AP; }
        set { _PACKAGE_PROC19_RATE_AP = value; }
    }
    public string PACKAGE_PROC19_NOOFSTAY_FLAG_AP
    {
        get { return _PACKAGE_PROC19_NOOFSTAY_FLAG_AP; }
        set { _PACKAGE_PROC19_NOOFSTAY_FLAG_AP = value; }
    }

    public string PACKAGE_PROC19_NOOFSTAY_AP
    {
        get { return _PACKAGE_PROC19_NOOFSTAY_AP; }
        set { _PACKAGE_PROC19_NOOFSTAY_AP = value; }
    }

    public string PACKAGE_PROC19_SUB_TOTAL_AP
    {
        get { return _PACKAGE_PROC19_SUB_TOTAL_AP; }
        set { _PACKAGE_PROC19_SUB_TOTAL_AP = value; }
    }

    public string PACKAGE_PROC20_AP
    {
        get { return _PACKAGE_PROC20_AP; }
        set { _PACKAGE_PROC20_AP = value; }
    }

    public string PACKAGE_PROC20_RATE_AP
    {
        get { return _PACKAGE_PROC20_RATE_AP; }
        set { _PACKAGE_PROC20_RATE_AP = value; }
    }
    public string PACKAGE_PROC20_NOOFSTAY_FLAG_AP
    {
        get { return _PACKAGE_PROC20_NOOFSTAY_FLAG_AP; }
        set { _PACKAGE_PROC20_NOOFSTAY_FLAG_AP = value; }
    }

    public string PACKAGE_PROC20_NOOFSTAY_AP
    {
        get { return _PACKAGE_PROC20_NOOFSTAY_AP; }
        set { _PACKAGE_PROC20_NOOFSTAY_AP = value; }
    }

    public string PACKAGE_PROC20_SUB_TOTAL_AP
    {
        get { return _PACKAGE_PROC20_SUB_TOTAL_AP; }
        set { _PACKAGE_PROC20_SUB_TOTAL_AP = value; }
    }

    public string HIGHENDDRUG_APPROVAL_AMOUNT
    {
        get { return _HIGHENDDRUG_APPROVAL_AMOUNT; }
        set { _HIGHENDDRUG_APPROVAL_AMOUNT = value; }
    }

    public string INVESTIGATION_APPROVAL_AMOUNT
    {
        get { return _INVESTIGATION_APPROVAL_AMOUNT; }
        set { _INVESTIGATION_APPROVAL_AMOUNT = value; }
    }

    public string TOTAL_CLAIM_PACKAGE_COST_AP
    {
        get { return _TOTAL_CLAIM_PACKAGE_COST_AP; }
        set { _TOTAL_CLAIM_PACKAGE_COST_AP = value; }
    }



    public string PACKAGE_PROC1_NOOFSTAY_COUNT_AP
    {
        get { return _PACKAGE_PROC1_NOOFSTAY_COUNT_AP; }
        set { _PACKAGE_PROC1_NOOFSTAY_COUNT_AP = value; }
    }

    public string PACKAGE_PROC2_NOOFSTAY_COUNT_AP
    {
        get { return _PACKAGE_PROC2_NOOFSTAY_COUNT_AP; }
        set { _PACKAGE_PROC2_NOOFSTAY_COUNT_AP = value; }
    }

    public string PACKAGE_PROC3_NOOFSTAY_COUNT_AP
    {
        get { return _PACKAGE_PROC3_NOOFSTAY_COUNT_AP; }
        set { _PACKAGE_PROC3_NOOFSTAY_COUNT_AP = value; }
    }

    public string PACKAGE_PROC4_NOOFSTAY_COUNT_AP
    {
        get { return _PACKAGE_PROC4_NOOFSTAY_COUNT_AP; }
        set { _PACKAGE_PROC4_NOOFSTAY_COUNT_AP = value; }
    }

    public string PACKAGE_PROC5_NOOFSTAY_COUNT_AP
    {
        get { return _PACKAGE_PROC5_NOOFSTAY_COUNT_AP; }
        set { _PACKAGE_PROC5_NOOFSTAY_COUNT_AP = value; }
    }

    public string PACKAGE_PROC6_NOOFSTAY_COUNT_AP
    {
        get { return PACKAGE_PROC6_NOOFSTAY_COUNT_AP; }
        set { _PACKAGE_PROC6_NOOFSTAY_COUNT_AP = value; }
    }

    public string PACKAGE_PROC7_NOOFSTAY_COUNT_AP
    {
        get { return PACKAGE_PROC7_NOOFSTAY_COUNT_AP; }
        set { _PACKAGE_PROC7_NOOFSTAY_COUNT_AP = value; }
    }

    public string PACKAGE_PROC8_NOOFSTAY_COUNT_AP
    {
        get { return PACKAGE_PROC8_NOOFSTAY_COUNT_AP; }
        set { _PACKAGE_PROC8_NOOFSTAY_COUNT_AP = value; }
    }

    public string PACKAGE_PROC9_NOOFSTAY_COUNT_AP
    {
        get { return PACKAGE_PROC9_NOOFSTAY_COUNT_AP; }
        set { _PACKAGE_PROC9_NOOFSTAY_COUNT_AP = value; }
    }

    public string PACKAGE_PROC10_NOOFSTAY_COUNT_AP
    {
        get { return PACKAGE_PROC10_NOOFSTAY_COUNT_AP; }
        set { _PACKAGE_PROC10_NOOFSTAY_COUNT_AP = value; }
    }

    public string PACKAGE_PROC11_NOOFSTAY_COUNT_AP
    {
        get { return PACKAGE_PROC11_NOOFSTAY_COUNT_AP; }
        set { _PACKAGE_PROC11_NOOFSTAY_COUNT_AP = value; }
    }

    public string PACKAGE_PROC12_NOOFSTAY_COUNT_AP
    {
        get { return PACKAGE_PROC12_NOOFSTAY_COUNT_AP; }
        set { _PACKAGE_PROC12_NOOFSTAY_COUNT_AP = value; }
    }

    public string PACKAGE_PROC13_NOOFSTAY_COUNT_AP
    {
        get { return PACKAGE_PROC13_NOOFSTAY_COUNT_AP; }
        set { _PACKAGE_PROC13_NOOFSTAY_COUNT_AP = value; }
    }

    public string PACKAGE_PROC14_NOOFSTAY_COUNT_AP
    {
        get { return PACKAGE_PROC14_NOOFSTAY_COUNT_AP; }
        set { _PACKAGE_PROC14_NOOFSTAY_COUNT_AP = value; }
    }

    public string PACKAGE_PROC15_NOOFSTAY_COUNT_AP
    {
        get { return PACKAGE_PROC15_NOOFSTAY_COUNT_AP; }
        set { _PACKAGE_PROC15_NOOFSTAY_COUNT_AP = value; }
    }

    public string PACKAGE_PROC16_NOOFSTAY_COUNT_AP
    {
        get { return PACKAGE_PROC16_NOOFSTAY_COUNT_AP; }
        set { _PACKAGE_PROC16_NOOFSTAY_COUNT_AP = value; }
    }

    public string PACKAGE_PROC17_NOOFSTAY_COUNT_AP
    {
        get { return PACKAGE_PROC17_NOOFSTAY_COUNT_AP; }
        set { _PACKAGE_PROC17_NOOFSTAY_COUNT_AP = value; }
    }

    public string PACKAGE_PROC18_NOOFSTAY_COUNT_AP
    {
        get { return PACKAGE_PROC18_NOOFSTAY_COUNT_AP; }
        set { _PACKAGE_PROC18_NOOFSTAY_COUNT_AP = value; }
    }

    public string PACKAGE_PROC19_NOOFSTAY_COUNT_AP
    {
        get { return PACKAGE_PROC19_NOOFSTAY_COUNT_AP; }
        set { _PACKAGE_PROC19_NOOFSTAY_COUNT_AP = value; }
    }

    public string PACKAGE_PROC20_NOOFSTAY_COUNT_AP
    {
        get { return PACKAGE_PROC20_NOOFSTAY_COUNT_AP; }
        set { _PACKAGE_PROC20_NOOFSTAY_COUNT_AP = value; }
    }



}
