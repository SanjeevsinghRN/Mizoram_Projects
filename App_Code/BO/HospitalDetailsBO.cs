using System;

/// <summary>
/// Summary description for HospitalDetails
/// </summary>
public class HospitalDetailsBO
{
    #region CONSTRUCTOR
    public HospitalDetailsBO()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PRIVATE VARIABLE
    String _ADATE = String.Empty;
    String _DDATE = String.Empty;
    String _DURSTAY = String.Empty;
    String _ROOMTYPE = String.Empty;
    String _ROOMRENT = String.Empty;
    String _MEDICINE = String.Empty;
    String _SEREXPENCIES = String.Empty;
    String _TREATDOCTOR = String.Empty;
    String _DOCPHNNO = String.Empty;
    String _HOSPREQUEST = String.Empty;
    String _DOCFEES = String.Empty;
    String _INVCHARGES = String.Empty;
    String _OTHERS = String.Empty;
    String _TREATMENTCOST = String.Empty;
    String _TCINWORDS = String.Empty;
    String _HOSPNAME = String.Empty;
    String _CASESHEET = String.Empty;
    String _REFNO = String.Empty;
    String _PATIENTID = String.Empty;
    String _CLAIMSUBTIME = String.Empty;
    String _HOSPCLAIMREQ = String.Empty;
    String _HIST_TABLE_SIZE = String.Empty;
    String _CLAIM_HIST_TABLE_SZ = String.Empty;
    String _PACKAGE_PRO = String.Empty;
    String _PACKAGE_RATE = String.Empty;
    String _IMPLANTNAME = String.Empty;
    String _EXPECTED_DATE_SURGERY = String.Empty;
    String _COUNSELING_DOCTOR_REMARKS = String.Empty;
    int _DURATION_STAY_ICU;
    int _DURATION_STAY_ROOM;
    String _PKG_CATEGORY1 = String.Empty;
    String _DOCT_QUALIFICATION = String.Empty;
    String _CommiteAppFile = String.Empty;
    String _TREATDOCTOR_DESIGN = String.Empty;
    String _FOLLOWUPDATE = String.Empty;
    String _TREATDOCTOR2 = String.Empty;
    String _TREATDOCTOR_DESIGN2 = String.Empty;
    String _DOCREGNO2 = String.Empty;
    String _DOCPHNNO2 = String.Empty;
    String _TREATDOCTOR3 = String.Empty;
    String _TREATDOCTOR_DESIGN3 = String.Empty;
    String _DOCREGNO3 = String.Empty;
    String _DOCPHNNO3 = String.Empty;

    String _PACKAGE_PRO_NOOFSTAY = String.Empty;
    String _PACKAGE_PRO_SUB_TOTAL = String.Empty;
    String _PACKAGE_PRO_NOOFSTAY_FLAG = String.Empty;

    String _PACKAGE_PRO_NOOFSTAY_COUNT = String.Empty;

    #endregion

    #region PROPERTY
    public string ADATE
    {
        get { return _ADATE; }
        set { _ADATE = value; }
    }

    public string DDATE
    {
        get { return _DDATE; }
        set { _DDATE = value; }
    }

    public string DURSTAY
    {
        get { return _DURSTAY; }
        set { _DURSTAY = value; }
    }

    public string ROOMTYPE
    {
        get { return _ROOMTYPE; }
        set { _ROOMTYPE = value; }
    }

    public string ROOMRENT
    {
        get { return _ROOMRENT; }
        set { _ROOMRENT = value; }
    }

    public string MEDICINE
    {
        get { return _MEDICINE; }
        set { _MEDICINE = value; }
    }

    public string SEREXPENCIES
    {
        get { return _SEREXPENCIES; }
        set { _SEREXPENCIES = value; }
    }

    public string TREATDOCTOR
    {
        get { return _TREATDOCTOR; }
        set { _TREATDOCTOR = value; }
    }

    public string DOCPHNNO
    {
        get { return _DOCPHNNO; }
        set { _DOCPHNNO = value; }
    }

    public string HOSPREQUEST
    {
        get { return _HOSPREQUEST; }
        set { _HOSPREQUEST = value; }
    }

    public string DOCFEES
    {
        get { return _DOCFEES; }
        set { _DOCFEES = value; }
    }

    public string INVCHARGES
    {
        get { return _INVCHARGES; }
        set { _INVCHARGES = value; }
    }

    public string OTHERS
    {
        get { return _OTHERS; }
        set { _OTHERS = value; }
    }

    public string TREATMENTCOST
    {
        get { return _TREATMENTCOST; }
        set { _TREATMENTCOST = value; }
    }

    public string TCINWORDS
    {
        get { return _TCINWORDS; }
        set { _TCINWORDS = value; }
    }

    public string HOSPNAME
    {
        get { return _HOSPNAME; }
        set { _HOSPNAME = value; }
    }

    public string CASESHEET
    {
        get { return _CASESHEET; }
        set { _CASESHEET = value; }
    }

    public string REFNO
    {
        get { return _REFNO; }
        set { _REFNO = value; }
    }

    public string PATIENTID
    {
        get { return _PATIENTID; }
        set { _PATIENTID = value; }
    }

    public string CLAIMSUBTIME
    {
        get { return _CLAIMSUBTIME; }
        set { _CLAIMSUBTIME = value; }
    }

    public string HOSPCLAIMREQ
    {
        get { return _HOSPCLAIMREQ; }
        set { _HOSPCLAIMREQ = value; }
    }

    public string HIST_TABLE_SIZE
    {
        get { return _HIST_TABLE_SIZE; }
        set { _HIST_TABLE_SIZE = value; }
    }

    public string CLAIM_HIST_TABLE_SZ
    {
        get { return _CLAIM_HIST_TABLE_SZ; }
        set { _CLAIM_HIST_TABLE_SZ = value; }
    }

    public string PACKAGE_PRO
    {
        get { return _PACKAGE_PRO; }
        set { _PACKAGE_PRO = value; }
    }

    public string PACKAGE_RATE
    {
        get { return _PACKAGE_RATE; }
        set { _PACKAGE_RATE = value; }
    }

    public string IMPLANTNAME
    {
        get { return _IMPLANTNAME; }
        set { _IMPLANTNAME = value; }
    }

    public string EXPECTED_DATE_SURGERY
    {
        get { return _EXPECTED_DATE_SURGERY; }
        set { _EXPECTED_DATE_SURGERY = value; }
    }

    public string COUNSELING_DOCTOR_REMARKS
    {
        get { return _COUNSELING_DOCTOR_REMARKS; }
        set { _COUNSELING_DOCTOR_REMARKS = value; }
    }

    public int DURATION_STAY_ICU
    {
        get { return _DURATION_STAY_ICU; }
        set { _DURATION_STAY_ICU = value; }
    }

    public int DURATION_STAY_ROOM
    {
        get { return _DURATION_STAY_ROOM; }
        set { _DURATION_STAY_ROOM = value; }
    }

    public string PKG_CATEGORY1
    {
        get { return _PKG_CATEGORY1; }
        set { _PKG_CATEGORY1 = value; }
    }

    public string DOCT_QUALIFICATION
    {
        get { return _DOCT_QUALIFICATION; }
        set { _DOCT_QUALIFICATION = value; }
    }

    public string CommiteAppFile
    {
        get { return _CommiteAppFile; }
        set { _CommiteAppFile = value; }
    }

    public string TREATDOCTOR_DESIGN
    {
        get { return _TREATDOCTOR_DESIGN; }
        set { _TREATDOCTOR_DESIGN = value; }
    }
    public string FOLLOWUPDATE
    {
        get { return _FOLLOWUPDATE; }
        set { _FOLLOWUPDATE = value; }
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

    public string PACKAGE_PRO_NOOFSTAY
    {
        get { return _PACKAGE_PRO_NOOFSTAY; }
        set { _PACKAGE_PRO_NOOFSTAY = value; }
    }
    public string PACKAGE_PRO_SUB_TOTAL
    {
        get { return _PACKAGE_PRO_SUB_TOTAL; }
        set { _PACKAGE_PRO_SUB_TOTAL = value; }
    }

    public string PACKAGE_PRO_NOOFSTAY_FLAG
    {
        get { return _PACKAGE_PRO_NOOFSTAY_FLAG; }
        set { _PACKAGE_PRO_NOOFSTAY_FLAG = value; }
    }

    public string PACKAGE_PRO_NOOFSTAY_COUNT
    {
        get { return _PACKAGE_PRO_NOOFSTAY_COUNT; }
        set { _PACKAGE_PRO_NOOFSTAY_COUNT = value; }
    }
    #endregion
}
