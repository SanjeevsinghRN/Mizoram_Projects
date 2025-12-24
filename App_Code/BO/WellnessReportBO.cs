using System;
using System.Collections.Generic;
using System.Web;

/// <summary>
/// Summary description for WellnessReport
/// </summary>
public class WellnessReportBO
{
    public WellnessReportBO()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    private string _REFNO = string.Empty;
    private string _REPORTREFNO = string.Empty;
    private Int32 _CHECKUP_HISTORYID = 0;
    private string _HOSPCODE = string.Empty;
    private string _TPACODE = string.Empty;
    private string _HEIGHTS = string.Empty;
    private string _WEIGHTS = string.Empty;
    private string _BMI = string.Empty;
    private string _BP = string.Empty;
    private string _BP1 = string.Empty;
    private string _PR = string.Empty;
    private string _RBS = string.Empty;
    private string _CANCER_CERVIX = string.Empty;
    private string _CANCER_BREAST = string.Empty;
    private string _CANCER_ORAL = string.Empty;
    private string _EYE_ACUITYVISION = string.Empty;
    private string _EYE_SCREENING = string.Empty;
    private string _EYE_SCREENING_TYPE = string.Empty;
    private string _EYE_SCREENING_REMARKS = string.Empty;
    private string _SKIN_SCREENING = string.Empty;
    private string _SKIN_SCREENING_TYPE = string.Empty;
    private string _SKIN_SCREENING_REMARKS = string.Empty;
    private string _USG = string.Empty;
    private string _USG_TYPE = string.Empty;
    private string _USG_REMARKS = string.Empty;
    private string _ECG = string.Empty;
    private string _ECG_TYPE = string.Empty;
    private string _ECG_REMARKS = string.Empty;
    private string _OTHERS = string.Empty;
    private string _DATEOFVISIT = string.Empty;
    private string _BLOOD_COUNT = string.Empty;
    private string _DIFFERENTIAL_COUNT_N = string.Empty;
    private string _DIFFERENTIAL_COUNT_E = string.Empty;
    private string _DIFFERENTIAL_COUNT_L = string.Empty;
    private string _DIFFERENTIAL_COUNT_M = string.Empty;
    private string _DIFFERENTIAL_COUNT_B = string.Empty;
    private string _HEMOGLOBIN = string.Empty;
    private string _BLOOD_CHOLESTEROL = string.Empty;
    private string _BLOOD_CREATININE = string.Empty;
    private string _BLOOD_GROUPING_AND_TYPING = string.Empty;
    private string _PERIPHERAL_SMEAR = string.Empty;
    private string _SPUTUM_MICROSCOPY = string.Empty;
    private string _URINE_ALBUMIN = string.Empty;
    private string _URINE_SUGAR = string.Empty;
    private string _URINE_DEPOSITS = string.Empty;
    private string _X_RAY = string.Empty;
    private string _X_RAY_TYPE = string.Empty;
    private string _X_RAY_REMARKS = string.Empty;
    private string _GENERAL_EXAMINATION = string.Empty;
    private string _REVIEW_DATE = string.Empty;
    private string _USERROLE = string.Empty;
    private string _SUBMIT_BY = string.Empty;
    private string _SUBMIT_DATE = string.Empty;
    private string _SUBMIT_STATUS = string.Empty;

    public string REFNO
    {
        get { return _REFNO; }
        set { _REFNO = value; }
    }
    public string REPORTREFNO
    {
        get { return _REPORTREFNO; }
        set { _REPORTREFNO = value; }
    }
    public Int32 CHECKUP_HISTORYID
    {
        get { return _CHECKUP_HISTORYID; }
        set { _CHECKUP_HISTORYID = value; }
    }
    public string HOSPCODE
    {
        get { return _HOSPCODE; }
        set { _HOSPCODE = value; }
    }
    public string TPACODE
    {
        get { return _TPACODE; }
        set { _TPACODE = value; }
    }
    public string HEIGHTS
    {
        get { return _HEIGHTS; }
        set { _HEIGHTS = value; }
    }
    public string WEIGHTS
    {
        get { return _WEIGHTS; }
        set { _WEIGHTS = value; }
    }
    public string BMI
    {
        get { return _BMI; }
        set { _BMI = value; }
    }
    public string BP
    {
        get { return _BP; }
        set { _BP = value; }
    }
    public string BP1
    {
        get { return _BP1; }
        set { _BP1 = value; }
    }
    public string PR
    {
        get { return _PR; }
        set { _PR = value; }
    }
    public string RBS
    {
        get { return _RBS; }
        set { _RBS = value; }
    }
    public string CANCER_CERVIX
    {
        get { return _CANCER_CERVIX; }
        set { _CANCER_CERVIX = value; }
    }
    public string CANCER_BREAST
    {
        get { return _CANCER_BREAST; }
        set { _CANCER_BREAST = value; }
    }
    public string CANCER_ORAL
    {
        get { return _CANCER_ORAL; }
        set { _CANCER_ORAL = value; }
    }
    public string EYE_ACUITYVISION
    {
        get { return _EYE_ACUITYVISION; }
        set { _EYE_ACUITYVISION = value; }
    }
    public string EYE_SCREENING
    {
        get { return _EYE_SCREENING; }
        set { _EYE_SCREENING = value; }
    }
    public string EYE_SCREENING_TYPE
    {
        get { return _EYE_SCREENING_TYPE; }
        set { _EYE_SCREENING_TYPE = value; }
    }
    public string EYE_SCREENING_REMARKS
    {
        get { return _EYE_SCREENING_REMARKS; }
        set { _EYE_SCREENING_REMARKS = value; }
    }
    public string SKIN_SCREENING
    {
        get { return _SKIN_SCREENING; }
        set { _SKIN_SCREENING = value; }
    }
    public string SKIN_SCREENING_TYPE
    {
        get { return _SKIN_SCREENING_TYPE; }
        set { _SKIN_SCREENING_TYPE = value; }
    }
    public string SKIN_SCREENING_REMARKS
    {
        get { return _SKIN_SCREENING_REMARKS; }
        set { _SKIN_SCREENING_REMARKS = value; }
    }
    public string USG
    {
        get { return _USG; }
        set { _USG = value; }
    }
    public string USG_TYPE
    {
        get { return _USG_TYPE; }
        set { _USG_TYPE = value; }
    }
    public string USG_REMARKS
    {
        get { return _USG_REMARKS; }
        set { _USG_REMARKS = value; }
    }
    public string ECG
    {
        get { return _ECG; }
        set { _ECG = value; }
    }
    public string ECG_TYPE
    {
        get { return _ECG_TYPE; }
        set { _ECG_TYPE = value; }
    }
    public string ECG_REMARKS
    {
        get { return _ECG_REMARKS; }
        set { _ECG_REMARKS = value; }
    }
    public string OTHERS
    {
        get { return _OTHERS; }
        set { _OTHERS = value; }
    }
    public string DATEOFVISIT
    {
        get { return _DATEOFVISIT; }
        set { _DATEOFVISIT = value; }
    }
    public string BLOOD_COUNT
    {
        get { return _BLOOD_COUNT; }
        set { _BLOOD_COUNT = value; }
    }
    public string DIFFERENTIAL_COUNT_N
    {
        get { return _DIFFERENTIAL_COUNT_N; }
        set { _DIFFERENTIAL_COUNT_N = value; }
    }
    public string DIFFERENTIAL_COUNT_E
    {
        get { return _DIFFERENTIAL_COUNT_E; }
        set { _DIFFERENTIAL_COUNT_E = value; }
    }
    public string DIFFERENTIAL_COUNT_L
    {
        get { return _DIFFERENTIAL_COUNT_L; }
        set { _DIFFERENTIAL_COUNT_L = value; }
    }
    public string DIFFERENTIAL_COUNT_M
    {
        get { return _DIFFERENTIAL_COUNT_M; }
        set { _DIFFERENTIAL_COUNT_M = value; }
    }
    public string DIFFERENTIAL_COUNT_B
    {
        get { return _DIFFERENTIAL_COUNT_B; }
        set { _DIFFERENTIAL_COUNT_B = value; }
    }
    public string HEMOGLOBIN
    {
        get { return _HEMOGLOBIN; }
        set { _HEMOGLOBIN = value; }
    }
    public string BLOOD_CHOLESTEROL
    {
        get { return _BLOOD_CHOLESTEROL; }
        set { _BLOOD_CHOLESTEROL = value; }
    }
    public string BLOOD_CREATININE
    {
        get { return _BLOOD_CREATININE; }
        set { _BLOOD_CREATININE = value; }
    }
    public string BLOOD_GROUPING_AND_TYPING
    {
        get { return _BLOOD_GROUPING_AND_TYPING; }
        set { _BLOOD_GROUPING_AND_TYPING = value; }
    }
    public string PERIPHERAL_SMEAR
    {
        get { return _PERIPHERAL_SMEAR; }
        set { _PERIPHERAL_SMEAR = value; }
    }
    public string SPUTUM_MICROSCOPY
    {
        get { return _SPUTUM_MICROSCOPY; }
        set { _SPUTUM_MICROSCOPY = value; }
    }
    public string URINE_ALBUMIN
    {
        get { return _URINE_ALBUMIN; }
        set { _URINE_ALBUMIN = value; }
    }
    public string URINE_SUGAR
    {
        get { return _URINE_SUGAR; }
        set { _URINE_SUGAR = value; }
    }
    public string URINE_DEPOSITS
    {
        get { return _URINE_DEPOSITS; }
        set { _URINE_DEPOSITS = value; }
    }
    public string X_RAY
    {
        get { return _X_RAY; }
        set { _X_RAY = value; }
    }
    public string X_RAY_TYPE
    {
        get { return _X_RAY_TYPE; }
        set { _X_RAY_TYPE = value; }
    }
    public string X_RAY_REMARKS
    {
        get { return _X_RAY_REMARKS; }
        set { _X_RAY_REMARKS = value; }
    }
    public string GENERAL_EXAMINATION
    {
        get { return _GENERAL_EXAMINATION; }
        set { _GENERAL_EXAMINATION = value; }
    }
    public string REVIEW_DATE
    {
        get { return _REVIEW_DATE; }
        set { _REVIEW_DATE = value; }
    }
    public string USERROLE
    {
        get { return _USERROLE; }
        set { _USERROLE = value; }
    }
    public string SUBMIT_BY
    {
        get { return _SUBMIT_BY; }
        set { _SUBMIT_BY = value; }
    }
    public string SUBMIT_DATE
    {
        get { return _SUBMIT_DATE; }
        set { _SUBMIT_DATE = value; }
    }
    public string SUBMIT_STATUS
    {
        get { return _SUBMIT_STATUS; }
        set { _SUBMIT_STATUS = value; }
    }
}