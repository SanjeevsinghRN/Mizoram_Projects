using System;

/// <summary>
/// Summary description for CGHS_CLAIM_VALID
/// </summary>
public class CGHSClaimValidBO
{
    # region CONSTRUCTOR
    public CGHSClaimValidBO()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion CONSTRUCTOR

    #region PRIVATE VARIABLE

    string _REFNO = String.Empty;
    string _HID = String.Empty;
    string _VID = String.Empty;
    string _VTIME = String.Empty;
    string _VREMARKS = String.Empty;
    string _DEMOGRAPH_REM = String.Empty;
    string _TREAT_NATURE = String.Empty;
    string _TREAT_REMARKS = String.Empty;
    string _EMERG_JUSTFY = String.Empty;
    string _EMERG_JUSTFY_REM = String.Empty;
    string _PERIOD_REAS = String.Empty;
    string _PERIOD_REAS_REM = String.Empty;
    string _DIS_SUMM = String.Empty;
    string _DIS_SUMM_REM = String.Empty;
    string _PRESC_BILL = String.Empty;
    string _PRESC_BILL_REM = String.Empty;
    string _INVEST_REPORT = String.Empty;
    string _INVEST_REPORT_REM = String.Empty;
    string _IMPLANT_BILLS = String.Empty;
    string _IMPLANT_BILLS_REM = String.Empty;
    string _TREAT_PRESENT = String.Empty;
    string _TREAT_PRESENT_REM = String.Empty;
    string _INVEST_RELV = String.Empty;
    string _INVEST_RELV_REM = String.Empty;
    double _COST_IRELVTEST = 0;
    string _PRESC_IRELV = String.Empty;
    string _PRESC_IRELV_REM = String.Empty;
    double _COST_IRELVPRESC = 0;
    string _EXP_NONMED = String.Empty;
    string _EXP_NONMED_REM = String.Empty;
    double _COST_NONMED = 0;
    string _EXP_CGHS = String.Empty;
    string _EXP_CGHS_REM = String.Empty;
    double _COST_EXP_CGHS = 0;
    string _PRATE_ROOMRENT = String.Empty;
    string _PRATE_ROOMRENT_REM = String.Empty;
    string _PRATE_INVST = String.Empty;
    string _PRATE_INVST_REM = String.Empty;
    string _PRATE_SURG = String.Empty;
    string _PRATE_SURG_REM = String.Empty;
    string _PRATE_CONSUM = String.Empty;
    string _PRATE_CONSUM_REM = String.Empty;
    double _NUM_LIVE_CHILD = 0;
    string _LIMIT_GRAVIDA = String.Empty;
    string _LIMIT_GRAVIDA_REM = String.Empty;
    string _SERV_RET = String.Empty;
    string _PROV_ELIGIBILITY = String.Empty;
    string _ENTITLEMENT = String.Empty;
    string _DISC_CASH = String.Empty;
    string _PRATE_SURG1 = String.Empty;
    string _PRATE_SURG1_REM = String.Empty;
    string _PAYER_VREMARKS = String.Empty;
    string _PAYER_VID = String.Empty;
    string _PAYER_VTIME = String.Empty;
    string _PROC_IRELV = String.Empty;
    string _PROC_IRELV_REM = String.Empty;
    double _COST_IRELV_PROC = 0;
    string _CLT_SURG = String.Empty;
    string _PAYERTREAT_REM = String.Empty;
    string _PAYEREMERG_JUSTFY_REM = String.Empty;
    string _PAYERPERIODREAS_REM = String.Empty;
    string _PAYERDISSUMM_REM = String.Empty;
    string _PAYERINVESTREPORT_REM = String.Empty;
    string _PAYERPRESCBILL_REM = String.Empty;
    string _IMPLANTBILLS_REM = String.Empty;
    string _PAYERTREATPRESENT_REM = String.Empty;
    string _PAYERINVESTRELV_REM = String.Empty;
    string _PAYERPRESCIRELV_REM = String.Empty;
    string _PAYERPROCIRELV_REM = String.Empty;
    string _PAYEREXPNONMED_REM = String.Empty;
    string _PAYEREXPCGHS_REM = String.Empty;
    string _PAYERROOMRENT_REM = String.Empty;
    string _PAYERINVST_REM = String.Empty;
    string _PAYERCONS_REM = String.Empty;
    string _PAYERSURG_REM = String.Empty;
    string _PAYERCONSUM_REM = String.Empty;
    string _FILE1 = String.Empty;
    string _FILE2 = String.Empty;
    string _FILEREMARKS1 = String.Empty;
    string _FILEREMARKS2 = String.Empty;


    #endregion PRIVATE VARIABLE

    #region PROPERTY

    public string REFNO
    {
        get { return _REFNO; }
        set { _REFNO = value; }
    }

    public string HID
    {
        get { return _HID; }
        set { _HID = value; }
    }

    public string VID
    {
        get { return _VID; }
        set { _VID = value; }
    }

    public string VTIME
    {
        get { return _VTIME; }
        set { _VTIME = value; }
    }

    public string VREMARKS
    {
        get { return _VREMARKS; }
        set { _VREMARKS = value; }
    }

    public string DEMOGRAPH_REM
    {
        get { return _DEMOGRAPH_REM; }
        set { _DEMOGRAPH_REM = value; }
    }

    public string TREAT_NATURE
    {
        get { return _TREAT_NATURE; }
        set { _TREAT_NATURE = value; }
    }

    public string TREAT_REMARKS
    {
        get { return _TREAT_REMARKS; }
        set { _TREAT_REMARKS = value; }
    }

    public string EMERG_JUSTFY
    {
        get { return _EMERG_JUSTFY; }
        set { _EMERG_JUSTFY = value; }
    }

    public string EMERG_JUSTFY_REM
    {
        get { return _EMERG_JUSTFY_REM; }
        set { _EMERG_JUSTFY_REM = value; }
    }

    public string PERIOD_REAS
    {
        get { return _PERIOD_REAS; }
        set { _PERIOD_REAS = value; }
    }

    public string PERIOD_REAS_REM
    {
        get { return _PERIOD_REAS_REM; }
        set { _PERIOD_REAS_REM = value; }
    }

    public string DIS_SUMM
    {
        get { return _DIS_SUMM; }
        set { _DIS_SUMM = value; }
    }

    public string DIS_SUMM_REM
    {
        get { return _DIS_SUMM_REM; }
        set { _DIS_SUMM_REM = value; }
    }

    public string PRESC_BILL
    {
        get { return _PRESC_BILL; }
        set { _PRESC_BILL = value; }
    }

    public string PRESC_BILL_REM
    {
        get { return _PRESC_BILL_REM; }
        set { _PRESC_BILL_REM = value; }
    }
    
    public string INVEST_REPORT
    {
        get { return _INVEST_REPORT; }
        set { _INVEST_REPORT = value; }
    }
    
    public string INVEST_REPORT_REM
    {
        get { return _INVEST_REPORT_REM; }
        set { _INVEST_REPORT_REM = value; }
    }
    
    public string IMPLANT_BILLS
    {
        get { return _IMPLANT_BILLS; }
        set { _IMPLANT_BILLS = value; }
    }

    public string IMPLANT_BILLS_REM
    {
        get { return _IMPLANT_BILLS_REM; }
        set { _IMPLANT_BILLS_REM = value; }
    }
    
    public string TREAT_PRESENT
    {
        get { return _TREAT_PRESENT; }
        set { _TREAT_PRESENT = value; }
    }
    
    public string TREAT_PRESENT_REM
    {
        get { return _TREAT_PRESENT_REM; }
        set { _TREAT_PRESENT_REM = value; }
    }
    
    public string INVEST_RELV
    {
        get { return _INVEST_RELV; }
        set { _INVEST_RELV = value; }
    }
    
    public string INVEST_RELV_REM
    {
        get { return _INVEST_RELV_REM; }
        set { _INVEST_RELV_REM = value; }
    }
    
    public double COST_IRELVTEST
    {
        get { return _COST_IRELVTEST; }
        set { _COST_IRELVTEST = value; }
    }
    
    public string PRESC_IRELV
    {
        get { return _PRESC_IRELV; }
        set { _PRESC_IRELV = value; }
    }
    
    public string PRESC_IRELV_REM
    {
        get { return _PRESC_IRELV_REM; }
        set { _PRESC_IRELV_REM = value; }
    }
    
    public double COST_IRELVPRESC
    {
        get { return _COST_IRELVPRESC; }
        set { _COST_IRELVPRESC = value; }
    }
    
    public string EXP_NONMED
    {
        get { return _EXP_NONMED; }
        set { _EXP_NONMED = value; }
    }
    
    public string EXP_NONMED_REM
    {
        get { return _EXP_NONMED_REM; }
        set { _EXP_NONMED_REM = value; }
    }

    public double COST_NONMED
    {
        get { return _COST_NONMED; }
        set { _COST_NONMED = value; }
    }
    
    public string EXP_CGHS
    {
        get { return _EXP_CGHS; }
        set { _EXP_CGHS = value; }
    }
    
    public string EXP_CGHS_REM
    {
        get { return _EXP_CGHS_REM; }
        set { _EXP_CGHS_REM = value; }
    }
    
    public double COST_EXP_CGHS
    {
        get { return _COST_EXP_CGHS; }
        set { _COST_EXP_CGHS = value; }
    }

    public string PRATE_ROOMRENT
    {
        get { return _PRATE_ROOMRENT; }
        set { _PRATE_ROOMRENT = value; }
    }
    
    public string PRATE_ROOMRENT_REM
    {
        get { return _PRATE_ROOMRENT_REM; }
        set { _PRATE_ROOMRENT_REM = value; }
    }
    
    public string PRATE_INVST
    {
        get { return _PRATE_INVST; }
        set { _PRATE_INVST = value; }
    }
    
    public string PRATE_INVST_REM
    {
        get { return _PRATE_INVST_REM; }
        set { _PRATE_INVST_REM = value; }
    }
    
    public string PRATE_SURG
    {
        get { return _PRATE_SURG; }
        set { _PRATE_SURG = value; }
    }
    
    public string PRATE_SURG_REM
    {
        get { return _PRATE_SURG_REM; }
        set { _PRATE_SURG_REM = value; }
    }
    
    public string PRATE_CONSUM
    {
        get { return _PRATE_CONSUM; }
        set { _PRATE_CONSUM = value; }
    }

    public string PRATE_CONSUM_REM
    {
        get { return _PRATE_CONSUM_REM; }
        set { _PRATE_CONSUM_REM = value; }
    }
    
    public double NUM_LIVE_CHILD
    {
        get { return _NUM_LIVE_CHILD; }
        set { _NUM_LIVE_CHILD = value; }
    }
    
    public string LIMIT_GRAVIDA
    {
        get { return _LIMIT_GRAVIDA; }
        set { _LIMIT_GRAVIDA = value; }
    }
    
    public string LIMIT_GRAVIDA_REM
    {
        get { return _LIMIT_GRAVIDA_REM; }
        set { _LIMIT_GRAVIDA_REM = value; }
    }
    
    public string SERV_RET
    {
        get { return _SERV_RET; }
        set { _SERV_RET = value; }
    }
    
    public string PROV_ELIGIBILITY
    {
        get { return _PROV_ELIGIBILITY; }
        set { _PROV_ELIGIBILITY = value; }
    }
    
    public string ENTITLEMENT
    {
        get { return _ENTITLEMENT; }
        set { _ENTITLEMENT = value; }
    }
    
    public string DISC_CASH
    {
        get { return _DISC_CASH; }
        set { _DISC_CASH = value; }
    }
    
    public string PRATE_SURG1
    {
        get { return _PRATE_SURG1; }
        set { _PRATE_SURG1 = value; }
    }
    
    public string PRATE_SURG1_REM
    {
        get { return _PRATE_SURG1_REM; }
        set { _PRATE_SURG1_REM = value; }
    }
    
    public string PAYER_VREMARKS
    {
        get { return _PAYER_VREMARKS; }
        set { _PAYER_VREMARKS = value; }
    }
    
    public string PAYER_VID
    {
        get { return _PAYER_VID; }
        set { _PAYER_VID = value; }
    }
    
    public string PAYER_VTIME
    {
        get { return _PAYER_VTIME; }
        set { _PAYER_VTIME = value; }
    }
    
    public string PROC_IRELV
    {
        get { return _PROC_IRELV; }
        set { _PROC_IRELV = value; }
    }
    
    public string PROC_IRELV_REM
    {
        get { return _PROC_IRELV_REM; }
        set { _PROC_IRELV_REM = value; }
    }
    
    public double COST_IRELV_PROC
    {
        get { return _COST_IRELV_PROC; }
        set { _COST_IRELV_PROC = value; }
    }
    
    public string CLT_SURG
    {
        get { return _CLT_SURG; }
        set { _CLT_SURG = value; }
    }
    
    public string PAYERTREAT_REM
    {
        get { return _PAYERTREAT_REM; }
        set { _PAYERTREAT_REM = value; }
    }

    public string PAYEREMERG_JUSTFY_REM
    {
        get { return _PAYEREMERG_JUSTFY_REM; }
        set { _PAYEREMERG_JUSTFY_REM = value; }
    }

    public string PAYERPERIODREAS_REM
    {
        get { return _PAYERPERIODREAS_REM; }
        set { _PAYERPERIODREAS_REM = value; }
    }

    public string PAYERDISSUMM_REM
    {
        get { return _PAYERDISSUMM_REM; }
        set { _PAYERDISSUMM_REM = value; }
    }

    public string PAYERINVESTREPORT_REM
    {
        get { return _PAYERINVESTREPORT_REM; }
        set { _PAYERINVESTREPORT_REM = value; }
    }

    public string PAYERPRESCBILL_REM
    {
        get { return _PAYERPRESCBILL_REM; }
        set { _PAYERPRESCBILL_REM = value; }
    }

    public string IMPLANTBILLS_REM
    {
        get { return _IMPLANTBILLS_REM; }
        set { _IMPLANTBILLS_REM = value; }
    }

    public string PAYERTREATPRESENT_REM
    {
        get { return _PAYERTREATPRESENT_REM; }
        set { _PAYERTREATPRESENT_REM = value; }
    }

    public string PAYERINVESTRELV_REM
    {
        get { return _PAYERINVESTRELV_REM; }
        set { _PAYERINVESTRELV_REM = value; }
    }

    public string PAYERPRESCIRELV_REM
    {
        get { return _PAYERPRESCIRELV_REM; }
        set { _PAYERPRESCIRELV_REM = value; }
    }

    public string PAYERPROCIRELV_REM
    {
        get { return _PAYERPROCIRELV_REM; }
        set { _PAYERPROCIRELV_REM = value; }
    }

    public string PAYEREXPNONMED_REM
    {
        get { return _PAYEREXPNONMED_REM; }
        set { _PAYEREXPNONMED_REM = value; }
    }

    public string PAYEREXPCGHS_REM
    {
        get { return _PAYEREXPCGHS_REM; }
        set { _PAYEREXPCGHS_REM = value; }
    }

    public string PAYERROOMRENT_REM
    {
        get { return _PAYERROOMRENT_REM; }
        set { _PAYERROOMRENT_REM = value; }
    }

    public string PAYERINVST_REM
    {
        get { return _PAYERINVST_REM; }
        set { _PAYERINVST_REM = value; }
    }

    public string PAYERCONS_REM
    {
        get { return _PAYERCONS_REM; }
        set { _PAYERCONS_REM = value; }
    }

    public string PAYERSURG_REM
    {
        get { return _PAYERSURG_REM; }
        set { _PAYERSURG_REM = value; }
    }

    public string PAYERCONSUM_REM
    {
        get { return _PAYERCONSUM_REM; }
        set { _PAYERCONSUM_REM = value; }
    }

    public string FILE1
    {
        get { return _FILE1; }
        set { _FILE1 = value; }
    }

    public string FILE2
    {
        get { return _FILE2; }
        set { _FILE2 = value; }
    }

    public string FILEREMARKS1
    {
        get { return _FILEREMARKS1; }
        set { _FILEREMARKS1 = value; }
    }

    public string FILEREMARKS2
    {
        get { return _FILEREMARKS2; }
        set { _FILEREMARKS2 = value; }
    }

    #endregion PROPERTY
}
