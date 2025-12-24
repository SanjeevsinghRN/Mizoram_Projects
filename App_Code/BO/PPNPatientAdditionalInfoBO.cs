using System;

/// <summary>
/// Summary description for PPNPatientAdditionalInfo
/// </summary>
public class PPNPatientAdditionalInfoBO
{
    #region CONSTRUCTOR
    public PPNPatientAdditionalInfoBO()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PRIVATE VARIABLE
    String _REFNO = String.Empty;
    String _MEMBCATEGORY = String.Empty;
    String _EMPCATEGORY = String.Empty;
    String _DISTRICT = String.Empty;
    String _STATE = String.Empty;
    String _DOCSPECIALITY = String.Empty;
    String _PACKAGE_PROC2 = String.Empty;
    String _PACKAGE_RATE2 = String.Empty;
    String _PACKAGE_PROC3 = String.Empty;
    String _PACKAGE_RATE3 = String.Empty;
    String _PACKAGE_PROC4 = String.Empty;
    String _PACKAGE_RATE4 = String.Empty;
    String _PACKAGE_PROC5 = String.Empty;
    String _PACKAGE_RATE5 = String.Empty;
    String _PACKAGE_PROC6 = String.Empty;
    String _PACKAGE_RATE6 = String.Empty;
    String _PACKAGE_PROC7 = String.Empty;
    String _PACKAGE_RATE7 = String.Empty;
    String _PACKAGE_PROC8 = String.Empty;
    String _PACKAGE_RATE8 = String.Empty;
    String _PACKAGE_PROC9 = String.Empty;
    String _PACKAGE_RATE9 = String.Empty;
    String _PACKAGE_PROC10 = String.Empty;
    String _PACKAGE_RATE10 = String.Empty;
    String _PACKAGE_PROC11 = String.Empty;
    String _PACKAGE_RATE11 = String.Empty;
    String _PACKAGE_PROC12 = String.Empty;
    String _PACKAGE_RATE12 = String.Empty;
    String _PACKAGE_PROC13 = String.Empty;
    String _PACKAGE_RATE13 = String.Empty;
    String _PACKAGE_PROC14 = String.Empty;
    String _PACKAGE_RATE14 = String.Empty;
    String _PACKAGE_PROC15 = String.Empty;
    String _PACKAGE_RATE15 = String.Empty;
    String _PACKAGE_PROC16 = String.Empty;
    String _PACKAGE_RATE16 = String.Empty;
    String _PACKAGE_PROC17 = String.Empty;
    String _PACKAGE_RATE17 = String.Empty;
    String _PACKAGE_PROC18 = String.Empty;
    String _PACKAGE_RATE18 = String.Empty;
    String _PACKAGE_PROC19 = String.Empty;
    String _PACKAGE_RATE19 = String.Empty;
    String _PACKAGE_PROC20 = String.Empty;
    String _PACKAGE_RATE20 = String.Empty;
    String _PULSE = String.Empty;
    String _FIELD_DOCTOR = String.Empty;
    String _FIELD_REMARKS = String.Empty;
    String _FIELD_REPORT = String.Empty;
    String _REPORTTIME = String.Empty;
    String _REPORTBY = String.Empty;
    String _REFERRER_TYPE = String.Empty;
    String _REFERRER_REM = String.Empty;
    String _ASSIGNED_DOCTOR = String.Empty;
    String _ASSIGNED_REMARKS = String.Empty;
    String _ASSIGNEDTIME = String.Empty;
    String _ASSIGNEDBY = String.Empty;
    String _FIELD_DOCTORID = String.Empty;
    String _ASSIGNED_DOCTORID = String.Empty;
    String _FVSTATUS = String.Empty;
    String _APVR_AMT = String.Empty;
    String _APVR_AMTWORDS = String.Empty;
    String _APVR_STATUS = String.Empty;
    String _APVR_REMARKS = String.Empty;
    String _APVR_BY = String.Empty;
    String _APVR_TIME = String.Empty;
    String _CMO_AMT = String.Empty;
    String _CMO_AMTWORDS = String.Empty;
    String _CMO_STATUS = String.Empty;
    String _CMO_REMARKS = String.Empty;
    String _CMO_BY = String.Empty;
    String _CMO_TIME = String.Empty;
    String _CNS = String.Empty;
    String _CONGENT_DISEASE = String.Empty;
    String _CONSANG_MARRIAGE = String.Empty;
    String _FAMILYTYPE = String.Empty;
    String _FAMILYCARDTYPE = String.Empty;
    String _PRESENTILLNESSDUETO = String.Empty;
    String _TYPEOFANESTHESIA = String.Empty;
    String _VILLAGE = String.Empty;
    String _SMOKING = String.Empty;
    String _EPILEPSY = String.Empty;
    String _CANCER = String.Empty;
    String _ARTHRITIS = String.Empty;
    String _DUTYDOC_CHARGES = String.Empty;
    String _NURSE_CHARGES = String.Empty;
    String _ICU_CHARGES = String.Empty;
    String _SURGEON_CHARGES = String.Empty;
    String _ASSTSURGEON_CHARGES = String.Empty;
    String _ANESTHESIA_CHARGES = String.Empty;
    String _IMPLANT_CHARGES = String.Empty;
    String _CONSUMABLES_CHARGES = String.Empty;
    String _DIET_CHARGES = String.Empty;
    String _BEDSIDE_CHARGES = String.Empty;
    String _NURSE_CAP = String.Empty;
    String _DUTYDOC_CAP = String.Empty;
    String _ASSTSURGEON_CAP = String.Empty;
    String _ANESTHESIA_CAP = String.Empty;
    String _OT_CAP = String.Empty;
    String _MEDICINE_CAP = String.Empty;
    String _INVESTIGATION_CAP = String.Empty;
    String _SURGEON_CAP = String.Empty;
    String _BEDSIDE_CAP = String.Empty;
    String _CONSUMABLES_CAP = String.Empty;
    String _DIET_CAP = String.Empty;
    String _COPAYMENT = String.Empty;
    String _COPAYMENT_TYPE = String.Empty;
    String _COPAYMENT_PERC = String.Empty;
    String _COPAYMENT_AMT = String.Empty;
    String _COPAYMENT_REMARKS = String.Empty;
    String _OT_PACKAGECAP = String.Empty;
    String _DUR_STAY_CAP = String.Empty;
    String _TREATMENT_PLAN = String.Empty;
    String _ROOMTYPE_TPA = String.Empty;
    String _ICD10_TPA = String.Empty;
    String _PREM_RECIEPTNO = String.Empty;
    String _PATIENT_OCCUPATION = String.Empty;
    String _EMP_OCCUPATION = String.Empty;
    String _EMP_ANNUALINCOME = String.Empty;
    String _EMPLOYER_VILLAGE = String.Empty;
    String _EMPLOYER_TALUK = String.Empty;
    String _EMPLOYER_DISTRICT = String.Empty;
    String _PATIENT_PHONE = String.Empty;
    String _MLC_NONMLC = String.Empty;
    //String _PKG_CATEGORY1 = String.Empty;
    String _PKG_CATEGORY2 = String.Empty;
    String _PKG_CATEGORY3 = String.Empty;
    String _PKG_CATEGORY4 = String.Empty;
    String _PKG_CATEGORY5 = String.Empty;
    String _INT_MSG_STATUS = String.Empty;
    String _INT_MSG_LASTPOSTEDBY = String.Empty;
    String _PKG_SPECIALITY1 = String.Empty;
    String _PKG_SPECIALITY2 = String.Empty;
    String _PKG_SPECIALITY3 = String.Empty;
    String _PKG_SPECIALITY4 = String.Empty;
    String _PKG_SPECIALITY5 = String.Empty;

    String _PACKAGE_PROC2_NOOFSTAY = String.Empty;
    String _PACKAGE_PROC2_SUB_TOTAL = String.Empty;
    String _PACKAGE_PROC2_NOOFSTAY_FLAG = String.Empty;

    String _PACKAGE_PROC3_NOOFSTAY = String.Empty;
    String _PACKAGE_PROC3_SUB_TOTAL = String.Empty;
    String _PACKAGE_PROC3_NOOFSTAY_FLAG = String.Empty;

    String _PACKAGE_PROC4_NOOFSTAY = String.Empty;
    String _PACKAGE_PROC4_SUB_TOTAL = String.Empty;
    String _PACKAGE_PROC4_NOOFSTAY_FLAG = String.Empty;

    String _PACKAGE_PROC5_NOOFSTAY = String.Empty;
    String _PACKAGE_PROC5_SUB_TOTAL = String.Empty;
    String _PACKAGE_PROC5_NOOFSTAY_FLAG = String.Empty;

    String _PACKAGE_PROC6_NOOFSTAY = String.Empty;
    String _PACKAGE_PROC6_SUB_TOTAL = String.Empty;
    String _PACKAGE_PROC6_NOOFSTAY_FLAG = String.Empty;

    String _PACKAGE_PROC7_NOOFSTAY = String.Empty;
    String _PACKAGE_PROC7_SUB_TOTAL = String.Empty;
    String _PACKAGE_PROC7_NOOFSTAY_FLAG = String.Empty;

    String _PACKAGE_PROC8_NOOFSTAY = String.Empty;
    String _PACKAGE_PROC8_SUB_TOTAL = String.Empty;
    String _PACKAGE_PROC8_NOOFSTAY_FLAG = String.Empty;

    String _PACKAGE_PROC9_NOOFSTAY = String.Empty;
    String _PACKAGE_PROC9_SUB_TOTAL = String.Empty;
    String _PACKAGE_PROC9_NOOFSTAY_FLAG = String.Empty;

    String _PACKAGE_PROC10_NOOFSTAY = String.Empty;
    String _PACKAGE_PROC10_SUB_TOTAL = String.Empty;
    String _PACKAGE_PROC10_NOOFSTAY_FLAG = String.Empty;

    String _PACKAGE_PROC11_NOOFSTAY = String.Empty;
    String _PACKAGE_PROC11_SUB_TOTAL = String.Empty;
    String _PACKAGE_PROC11_NOOFSTAY_FLAG = String.Empty;

    String _PACKAGE_PROC12_NOOFSTAY = String.Empty;
    String _PACKAGE_PROC12_SUB_TOTAL = String.Empty;
    String _PACKAGE_PROC12_NOOFSTAY_FLAG = String.Empty;

    String _PACKAGE_PROC13_NOOFSTAY = String.Empty;
    String _PACKAGE_PROC13_SUB_TOTAL = String.Empty;
    String _PACKAGE_PROC13_NOOFSTAY_FLAG = String.Empty;

    String _PACKAGE_PROC14_NOOFSTAY = String.Empty;
    String _PACKAGE_PROC14_SUB_TOTAL = String.Empty;
    String _PACKAGE_PROC14_NOOFSTAY_FLAG = String.Empty;

    String _PACKAGE_PROC15_NOOFSTAY = String.Empty;
    String _PACKAGE_PROC15_SUB_TOTAL = String.Empty;
    String _PACKAGE_PROC15_NOOFSTAY_FLAG = String.Empty;

    String _PACKAGE_PROC16_NOOFSTAY = String.Empty;
    String _PACKAGE_PROC16_SUB_TOTAL = String.Empty;
    String _PACKAGE_PROC16_NOOFSTAY_FLAG = String.Empty;

    String _PACKAGE_PROC17_NOOFSTAY = String.Empty;
    String _PACKAGE_PROC17_SUB_TOTAL = String.Empty;
    String _PACKAGE_PROC17_NOOFSTAY_FLAG = String.Empty;

    String _PACKAGE_PROC18_NOOFSTAY = String.Empty;
    String _PACKAGE_PROC18_SUB_TOTAL = String.Empty;
    String _PACKAGE_PROC18_NOOFSTAY_FLAG = String.Empty;

    String _PACKAGE_PROC19_NOOFSTAY = String.Empty;
    String _PACKAGE_PROC19_SUB_TOTAL = String.Empty;
    String _PACKAGE_PROC19_NOOFSTAY_FLAG = String.Empty;

    String _PACKAGE_PROC20_NOOFSTAY = String.Empty;
    String _PACKAGE_PROC20_SUB_TOTAL = String.Empty;
    String _PACKAGE_PROC20_NOOFSTAY_FLAG = String.Empty;

    String _PACKAGE_PROC2_NOOFSTAY_COUNT = String.Empty;
    String _PACKAGE_PROC3_NOOFSTAY_COUNT = String.Empty;
    String _PACKAGE_PROC4_NOOFSTAY_COUNT = String.Empty;
    String _PACKAGE_PROC5_NOOFSTAY_COUNT = String.Empty;
    String _PACKAGE_PROC6_NOOFSTAY_COUNT = String.Empty;
    String _PACKAGE_PROC7_NOOFSTAY_COUNT = String.Empty;
    String _PACKAGE_PROC8_NOOFSTAY_COUNT = String.Empty;
    String _PACKAGE_PROC9_NOOFSTAY_COUNT = String.Empty;
    String _PACKAGE_PROC10_NOOFSTAY_COUNT = String.Empty;
    String _PACKAGE_PROC11_NOOFSTAY_COUNT = String.Empty;
    String _PACKAGE_PROC12_NOOFSTAY_COUNT = String.Empty;
    String _PACKAGE_PROC13_NOOFSTAY_COUNT = String.Empty;
    String _PACKAGE_PROC14_NOOFSTAY_COUNT = String.Empty;
    String _PACKAGE_PROC15_NOOFSTAY_COUNT = String.Empty;
    String _PACKAGE_PROC16_NOOFSTAY_COUNT = String.Empty;
    String _PACKAGE_PROC17_NOOFSTAY_COUNT = String.Empty;
    String _PACKAGE_PROC18_NOOFSTAY_COUNT = String.Empty;
    String _PACKAGE_PROC19_NOOFSTAY_COUNT = String.Empty;
    String _PACKAGE_PROC20_NOOFSTAY_COUNT = String.Empty;

    String _HIGHEND_REFNO = String.Empty;

    #endregion

    #region PROPERTY
    public string REFNO
    {
        get { return _REFNO; }
        set { _REFNO = value; }
    }

    public string MEMBCATEGORY
    {
        get { return _MEMBCATEGORY; }
        set { _MEMBCATEGORY = value; }
    }

    public string EMPCATEGORY
    {
        get { return _EMPCATEGORY; }
        set { _EMPCATEGORY = value; }
    }

    public string DISTRICT
    {
        get { return _DISTRICT; }
        set { _DISTRICT = value; }
    }

    public string STATE
    {
        get { return _STATE; }
        set { _STATE = value; }
    }

    public string DOCSPECIALITY
    {
        get { return _DOCSPECIALITY; }
        set { _DOCSPECIALITY = value; }
    }

    public string PACKAGE_PROC2
    {
        get { return _PACKAGE_PROC2; }
        set { _PACKAGE_PROC2 = value; }
    }

    public string PACKAGE_RATE2
    {
        get { return _PACKAGE_RATE2; }
        set { _PACKAGE_RATE2 = value; }
    }

    public string PACKAGE_PROC3
    {
        get { return _PACKAGE_PROC3; }
        set { _PACKAGE_PROC3 = value; }
    }

    public string PACKAGE_RATE3
    {
        get { return _PACKAGE_RATE3; }
        set { _PACKAGE_RATE3 = value; }
    }

    public string PACKAGE_PROC4
    {
        get { return _PACKAGE_PROC4; }
        set { _PACKAGE_PROC4 = value; }
    }

    public string PACKAGE_RATE4
    {
        get { return _PACKAGE_RATE4; }
        set { _PACKAGE_RATE4 = value; }
    }

    public string PACKAGE_PROC5
    {
        get { return _PACKAGE_PROC5; }
        set { _PACKAGE_PROC5 = value; }
    }
    public string PACKAGE_PROC6
    {
        get { return _PACKAGE_PROC6; }
        set { _PACKAGE_PROC6 = value; }
    }
    public string PACKAGE_PROC7
    {
        get { return _PACKAGE_PROC7; }
        set { _PACKAGE_PROC7 = value; }
    }
    public string PACKAGE_PROC8
    {
        get { return _PACKAGE_PROC8; }
        set { _PACKAGE_PROC8 = value; }
    }
    public string PACKAGE_PROC9
    {
        get { return _PACKAGE_PROC9; }
        set { _PACKAGE_PROC9 = value; }
    }
    public string PACKAGE_PROC10
    {
        get { return _PACKAGE_PROC10; }
        set { _PACKAGE_PROC10 = value; }
    }
    public string PACKAGE_PROC11
    {
        get { return _PACKAGE_PROC11; }
        set { _PACKAGE_PROC11 = value; }
    }
    public string PACKAGE_PROC12
    {
        get { return _PACKAGE_PROC12; }
        set { _PACKAGE_PROC12 = value; }
    }
    public string PACKAGE_PROC13
    {
        get { return _PACKAGE_PROC13; }
        set { _PACKAGE_PROC13 = value; }
    }
    public string PACKAGE_PROC14
    {
        get { return _PACKAGE_PROC14; }
        set { _PACKAGE_PROC14 = value; }
    }
    public string PACKAGE_PROC15
    {
        get { return _PACKAGE_PROC15; }
        set { _PACKAGE_PROC15 = value; }
    }
    public string PACKAGE_PROC16
    {
        get { return _PACKAGE_PROC16; }
        set { _PACKAGE_PROC16 = value; }
    }
    public string PACKAGE_PROC17
    {
        get { return _PACKAGE_PROC17; }
        set { _PACKAGE_PROC17 = value; }
    }
    public string PACKAGE_PROC18
    {
        get { return _PACKAGE_PROC18; }
        set { _PACKAGE_PROC18 = value; }
    }
    public string PACKAGE_PROC19
    {
        get { return _PACKAGE_PROC19; }
        set { _PACKAGE_PROC19 = value; }
    }
    public string PACKAGE_PROC20
    {
        get { return _PACKAGE_PROC20; }
        set { _PACKAGE_PROC20 = value; }
    }

    public string PACKAGE_RATE5
    {
        get { return _PACKAGE_RATE5; }
        set { _PACKAGE_RATE5 = value; }
    }

    public string PACKAGE_RATE6
    {
        get { return _PACKAGE_RATE6; }
        set { _PACKAGE_RATE6 = value; }
    }

    public string PACKAGE_RATE7
    {
        get { return _PACKAGE_RATE7; }
        set { _PACKAGE_RATE7 = value; }
    }

    public string PACKAGE_RATE8
    {
        get { return _PACKAGE_RATE8; }
        set { _PACKAGE_RATE8 = value; }
    }

    public string PACKAGE_RATE9
    {
        get { return _PACKAGE_RATE9; }
        set { _PACKAGE_RATE9 = value; }
    }

    public string PACKAGE_RATE10
    {
        get { return _PACKAGE_RATE10; }
        set { _PACKAGE_RATE10 = value; }
    }

    public string PACKAGE_RATE11
    {
        get { return _PACKAGE_RATE11; }
        set { _PACKAGE_RATE11 = value; }
    }

    public string PACKAGE_RATE12
    {
        get { return _PACKAGE_RATE12; }
        set { _PACKAGE_RATE12 = value; }
    }

    public string PACKAGE_RATE13
    {
        get { return _PACKAGE_RATE13; }
        set { _PACKAGE_RATE13 = value; }
    }

    public string PACKAGE_RATE14
    {
        get { return _PACKAGE_RATE14; }
        set { _PACKAGE_RATE14 = value; }
    }

    public string PACKAGE_RATE15
    {
        get { return _PACKAGE_RATE15; }
        set { _PACKAGE_RATE15 = value; }
    }

    public string PACKAGE_RATE16
    {
        get { return _PACKAGE_RATE16; }
        set { _PACKAGE_RATE16 = value; }
    }

    public string PACKAGE_RATE17
    {
        get { return _PACKAGE_RATE17; }
        set { _PACKAGE_RATE17 = value; }
    }

    public string PACKAGE_RATE18
    {
        get { return _PACKAGE_RATE18; }
        set { _PACKAGE_RATE18 = value; }
    }

    public string PACKAGE_RATE19
    {
        get { return _PACKAGE_RATE19; }
        set { _PACKAGE_RATE19 = value; }
    }

    public string PACKAGE_RATE20
    {
        get { return _PACKAGE_RATE20; }
        set { _PACKAGE_RATE20 = value; }
    }


    public string PULSE
    {
        get { return _PULSE; }
        set { _PULSE = value; }
    }

    public string FIELD_DOCTOR
    {
        get { return _FIELD_DOCTOR; }
        set { _FIELD_DOCTOR = value; }
    }

    public string FIELD_REMARKS
    {
        get { return _FIELD_REMARKS; }
        set { _FIELD_REMARKS = value; }
    }

    public string FIELD_REPORT
    {
        get { return _FIELD_REPORT; }
        set { _FIELD_REPORT = value; }
    }

    public string REPORTTIME
    {
        get { return _REPORTTIME; }
        set { _REPORTTIME = value; }
    }

    public string REPORTBY
    {
        get { return _REPORTBY; }
        set { _REPORTBY = value; }
    }

    public string REFERRER_TYPE
    {
        get { return _REFERRER_TYPE; }
        set { _REFERRER_TYPE = value; }
    }

    public string REFERRER_REM
    {
        get { return _REFERRER_REM; }
        set { _REFERRER_REM = value; }
    }

    public string ASSIGNED_DOCTOR
    {
        get { return _ASSIGNED_DOCTOR; }
        set { _ASSIGNED_DOCTOR = value; }
    }

    public string ASSIGNED_REMARKS
    {
        get { return _ASSIGNED_REMARKS; }
        set { _ASSIGNED_REMARKS = value; }
    }

    public string ASSIGNEDTIME
    {
        get { return _ASSIGNEDTIME; }
        set { _ASSIGNEDTIME = value; }
    }

    public string ASSIGNEDBY
    {
        get { return _ASSIGNEDBY; }
        set { _ASSIGNEDBY = value; }
    }

    public string FIELD_DOCTORID
    {
        get { return _FIELD_DOCTORID; }
        set { _FIELD_DOCTORID = value; }
    }

    public string ASSIGNED_DOCTORID
    {
        get { return _ASSIGNED_DOCTORID; }
        set { _ASSIGNED_DOCTORID = value; }
    }

    public string FVSTATUS
    {
        get { return _FVSTATUS; }
        set { _FVSTATUS = value; }
    }

    public string APVR_AMT
    {
        get { return _APVR_AMT; }
        set { _APVR_AMT = value; }
    }

    public string APVR_AMTWORDS
    {
        get { return _APVR_AMTWORDS; }
        set { _APVR_AMTWORDS = value; }
    }

    public string APVR_STATUS
    {
        get { return _APVR_STATUS; }
        set { _APVR_STATUS = value; }
    }

    public string APVR_REMARKS
    {
        get { return _APVR_REMARKS; }
        set { _APVR_REMARKS = value; }
    }

    public string APVR_BY
    {
        get { return _APVR_BY; }
        set { _APVR_BY = value; }
    }

    public string APVR_TIME
    {
        get { return _APVR_TIME; }
        set { _APVR_TIME = value; }
    }

    public String CMO_AMT
    {
        get { return _CMO_AMT; }
        set { _CMO_AMT = value; }
    }

    public string CMO_AMTWORDS
    {
        get { return _CMO_AMTWORDS; }
        set { _CMO_AMTWORDS = value; }
    }

    public string CMO_STATUS
    {
        get { return _CMO_STATUS; }
        set { _CMO_STATUS = value; }
    }

    public string CMO_REMARKS
    {
        get { return _CMO_REMARKS; }
        set { _CMO_REMARKS = value; }
    }

    public string CMO_BY
    {
        get { return _CMO_BY; }
        set { _CMO_BY = value; }
    }

    public string CMO_TIME
    {
        get { return _CMO_TIME; }
        set { _CMO_TIME = value; }
    }

    public string CNS
    {
        get { return _CNS; }
        set { _CNS = value; }
    }

    public string CONGENT_DISEASE
    {
        get { return _CONGENT_DISEASE; }
        set { _CONGENT_DISEASE = value; }
    }

    public string CONSANG_MARRIAGE
    {
        get { return _CONSANG_MARRIAGE; }
        set { _CONSANG_MARRIAGE = value; }
    }

    public string FAMILYTYPE
    {
        get { return _FAMILYTYPE; }
        set { _FAMILYTYPE = value; }
    }

    public string FAMILYCARDTYPE
    {
        get { return _FAMILYCARDTYPE; }
        set { _FAMILYCARDTYPE = value; }
    }

    public string PRESENTILLNESSDUETO
    {
        get { return _PRESENTILLNESSDUETO; }
        set { _PRESENTILLNESSDUETO = value; }
    }

    public string TYPEOFANESTHESIA
    {
        get { return _TYPEOFANESTHESIA; }
        set { _TYPEOFANESTHESIA = value; }
    }

    public string VILLAGE
    {
        get { return _VILLAGE; }
        set { _VILLAGE = value; }
    }

    public string SMOKING
    {
        get { return _SMOKING; }
        set { _SMOKING = value; }
    }

    public string EPILEPSY
    {
        get { return _EPILEPSY; }
        set { _EPILEPSY = value; }
    }

    public string CANCER
    {
        get { return _CANCER; }
        set { _CANCER = value; }
    }

    public string ARTHRITIS
    {
        get { return _ARTHRITIS; }
        set { _ARTHRITIS = value; }
    }

    public String DUTYDOC_CHARGES
    {
        get { return _DUTYDOC_CHARGES; }
        set { _DUTYDOC_CHARGES = value; }
    }

    public String NURSE_CHARGES
    {
        get { return _NURSE_CHARGES; }
        set { _NURSE_CHARGES = value; }
    }

    public String ICU_CHARGES
    {
        get { return _ICU_CHARGES; }
        set { _ICU_CHARGES = value; }
    }

    public String SURGEON_CHARGES
    {
        get { return _SURGEON_CHARGES; }
        set { _SURGEON_CHARGES = value; }
    }

    public String ASSTSURGEON_CHARGES
    {
        get { return _ASSTSURGEON_CHARGES; }
        set { _ASSTSURGEON_CHARGES = value; }
    }

    public String ANESTHESIA_CHARGES
    {
        get { return _ANESTHESIA_CHARGES; }
        set { _ANESTHESIA_CHARGES = value; }
    }

    public String IMPLANT_CHARGES
    {
        get { return _IMPLANT_CHARGES; }
        set { _IMPLANT_CHARGES = value; }
    }

    public String CONSUMABLES_CHARGES
    {
        get { return _CONSUMABLES_CHARGES; }
        set { _CONSUMABLES_CHARGES = value; }
    }

    public String DIET_CHARGES
    {
        get { return _DIET_CHARGES; }
        set { _DIET_CHARGES = value; }
    }

    public String BEDSIDE_CHARGES
    {
        get { return _BEDSIDE_CHARGES; }
        set { _BEDSIDE_CHARGES = value; }
    }

    public String NURSE_CAP
    {
        get { return _NURSE_CAP; }
        set { _NURSE_CAP = value; }
    }

    public String DUTYDOC_CAP
    {
        get { return _DUTYDOC_CAP; }
        set { _DUTYDOC_CAP = value; }
    }

    public String  ASSTSURGEON_CAP
    {
        get { return _ASSTSURGEON_CAP; }
        set { _ASSTSURGEON_CAP = value; }
    }

    public String ANESTHESIA_CAP
    {
        get { return _ANESTHESIA_CAP; }
        set { _ANESTHESIA_CAP = value; }
    }

    public String OT_CAP
    {
        get { return _OT_CAP; }
        set { _OT_CAP = value; }
    }

    public String MEDICINE_CAP
    {
        get { return _MEDICINE_CAP; }
        set { _MEDICINE_CAP = value; }
    }

    public String INVESTIGATION_CAP
    {
        get { return _INVESTIGATION_CAP; }
        set { _INVESTIGATION_CAP = value; }
    }

    public String SURGEON_CAP
    {
        get { return _SURGEON_CAP; }
        set { _SURGEON_CAP = value; }
    }

    public String BEDSIDE_CAP
    {
        get { return _BEDSIDE_CAP; }
        set { _BEDSIDE_CAP = value; }
    }

    public String CONSUMABLES_CAP
    {
        get { return _CONSUMABLES_CAP; }
        set { _CONSUMABLES_CAP = value; }
    }

    public String DIET_CAP
    {
        get { return _DIET_CAP; }
        set { _DIET_CAP = value; }
    }

    public string COPAYMENT
    {
        get { return _COPAYMENT; }
        set { _COPAYMENT = value; }
    }

    public string COPAYMENT_TYPE
    {
        get { return _COPAYMENT_TYPE; }
        set { _COPAYMENT_TYPE = value; }
    }

    public String COPAYMENT_PERC
    {
        get { return _COPAYMENT_PERC; }
        set { _COPAYMENT_PERC = value; }
    }

    public String COPAYMENT_AMT
    {
        get { return _COPAYMENT_AMT; }
        set { _COPAYMENT_AMT = value; }
    }

    public string COPAYMENT_REMARKS
    {
        get { return _COPAYMENT_REMARKS; }
        set { _COPAYMENT_REMARKS = value; }
    }

    public String OT_PACKAGECAP
    {
        get { return _OT_PACKAGECAP; }
        set { _OT_PACKAGECAP = value; }
    }

    public String DUR_STAY_CAP
    {
        get { return _DUR_STAY_CAP; }
        set { _DUR_STAY_CAP = value; }
    }

    public string TREATMENT_PLAN
    {
        get { return _TREATMENT_PLAN; }
        set { _TREATMENT_PLAN = value; }
    }

    public string ROOMTYPE_TPA
    {
        get { return _ROOMTYPE_TPA; }
        set { _ROOMTYPE_TPA = value; }
    }

    public string ICD10_TPA
    {
        get { return _ICD10_TPA; }
        set { _ICD10_TPA = value; }
    }

    public string PREM_RECIEPTNO
    {
        get { return _PREM_RECIEPTNO; }
        set { _PREM_RECIEPTNO = value; }
    }

    public string PATIENT_OCCUPATION
    {
        get { return _PATIENT_OCCUPATION; }
        set { _PATIENT_OCCUPATION = value; }
    }

    public string EMP_OCCUPATION
    {
        get { return _EMP_OCCUPATION; }
        set { _EMP_OCCUPATION = value; }
    }

    public String EMP_ANNUALINCOME
    {
        get { return _EMP_ANNUALINCOME; }
        set { _EMP_ANNUALINCOME = value; }
    }

    public string EMPLOYER_VILLAGE
    {
        get { return _EMPLOYER_VILLAGE; }
        set { _EMPLOYER_VILLAGE = value; }
    }

    public string EMPLOYER_TALUK
    {
        get { return _EMPLOYER_TALUK; }
        set { _EMPLOYER_TALUK = value; }
    }

    public string EMPLOYER_DISTRICT
    {
        get { return _EMPLOYER_DISTRICT; }
        set { _EMPLOYER_DISTRICT = value; }
    }

    public string PATIENT_PHONE
    {
        get { return _PATIENT_PHONE; }
        set { _PATIENT_PHONE = value; }
    }

    public string MLC_NONMLC
    {
        get { return _MLC_NONMLC; }
        set { _MLC_NONMLC = value; }
    }

    //public string PKG_CATEGORY1
    //{
    //    get { return _PKG_CATEGORY1; }
    //    set { _PKG_CATEGORY1 = value; }
    //}

    public string PKG_CATEGORY2
    {
        get { return _PKG_CATEGORY2; }
        set { _PKG_CATEGORY2 = value; }
    }

    public string PKG_CATEGORY3
    {
        get { return _PKG_CATEGORY3; }
        set { _PKG_CATEGORY3 = value; }
    }

    public string PKG_CATEGORY4
    {
        get { return _PKG_CATEGORY4; }
        set { _PKG_CATEGORY4 = value; }
    }

    public string PKG_CATEGORY5    
    {
        get { return _PKG_CATEGORY5; }
        set { _PKG_CATEGORY5 = value; }
    }

    public string INT_MSG_STATUS
    {
        get { return _INT_MSG_STATUS; }
        set { _INT_MSG_STATUS = value; }
    }

    public string INT_MSG_LASTPOSTEDBY
    {
        get { return _INT_MSG_LASTPOSTEDBY; }
        set { _INT_MSG_LASTPOSTEDBY = value; }
    }

    public string PKG_SPECIALITY1
    {
        get { return _PKG_SPECIALITY1; }
        set { _PKG_SPECIALITY1 = value; }
    }

    public string PKG_SPECIALITY2
    {
        get { return _PKG_SPECIALITY2; }
        set { _PKG_SPECIALITY2 = value; }
    }

    public string PKG_SPECIALITY3
    {
        get { return _PKG_SPECIALITY3; }
        set { _PKG_SPECIALITY3 = value; }
    }

    public string PKG_SPECIALITY4
    {
        get { return _PKG_SPECIALITY4; }
        set { _PKG_SPECIALITY4 = value; }
    }

    public string PKG_SPECIALITY5
    {
        get { return _PKG_SPECIALITY5; }
        set { _PKG_SPECIALITY5 = value; }
    }

    public string PACKAGE_PROC2_NOOFSTAY
    {
        get { return _PACKAGE_PROC2_NOOFSTAY; }
        set { _PACKAGE_PROC2_NOOFSTAY = value; }
    }
    public string PACKAGE_PROC2_SUB_TOTAL
    {
        get { return _PACKAGE_PROC2_SUB_TOTAL; }
        set { _PACKAGE_PROC2_SUB_TOTAL = value; }
    }
    public string PACKAGE_PROC2_NOOFSTAY_FLAG
    {
        get { return _PACKAGE_PROC2_NOOFSTAY_FLAG; }
        set { _PACKAGE_PROC2_NOOFSTAY_FLAG = value; }
    }

    public string PACKAGE_PROC3_NOOFSTAY
    {
        get { return _PACKAGE_PROC3_NOOFSTAY; }
        set { _PACKAGE_PROC3_NOOFSTAY = value; }
    }
    public string PACKAGE_PROC3_SUB_TOTAL
    {
        get { return _PACKAGE_PROC3_SUB_TOTAL; }
        set { _PACKAGE_PROC3_SUB_TOTAL = value; }
    }
    public string PACKAGE_PROC3_NOOFSTAY_FLAG
    {
        get { return _PACKAGE_PROC3_NOOFSTAY_FLAG; }
        set { _PACKAGE_PROC3_NOOFSTAY_FLAG = value; }
    }

    public string PACKAGE_PROC4_NOOFSTAY
    {
        get { return _PACKAGE_PROC4_NOOFSTAY; }
        set { _PACKAGE_PROC4_NOOFSTAY = value; }
    }
    public string PACKAGE_PROC4_SUB_TOTAL
    {
        get { return _PACKAGE_PROC4_SUB_TOTAL; }
        set { _PACKAGE_PROC4_SUB_TOTAL = value; }
    }
    public string PACKAGE_PROC4_NOOFSTAY_FLAG
    {
        get { return _PACKAGE_PROC4_NOOFSTAY_FLAG; }
        set { _PACKAGE_PROC4_NOOFSTAY_FLAG = value; }
    }

    public string PACKAGE_PROC5_NOOFSTAY
    {
        get { return _PACKAGE_PROC5_NOOFSTAY; }
        set { _PACKAGE_PROC5_NOOFSTAY = value; }
    }

    public string PACKAGE_PROC6_NOOFSTAY
    {
        get { return _PACKAGE_PROC6_NOOFSTAY; }
        set { _PACKAGE_PROC6_NOOFSTAY = value; }
    }

    public string PACKAGE_PROC7_NOOFSTAY
    {
        get { return _PACKAGE_PROC7_NOOFSTAY; }
        set { _PACKAGE_PROC7_NOOFSTAY = value; }
    }

    public string PACKAGE_PROC8_NOOFSTAY
    {
        get { return _PACKAGE_PROC8_NOOFSTAY; }
        set { _PACKAGE_PROC8_NOOFSTAY = value; }
    }

    public string PACKAGE_PROC9_NOOFSTAY
    {
        get { return _PACKAGE_PROC9_NOOFSTAY; }
        set { _PACKAGE_PROC9_NOOFSTAY = value; }
    }

    public string PACKAGE_PROC10_NOOFSTAY
    {
        get { return _PACKAGE_PROC10_NOOFSTAY; }
        set { _PACKAGE_PROC10_NOOFSTAY = value; }
    }

    public string PACKAGE_PROC11_NOOFSTAY
    {
        get { return _PACKAGE_PROC11_NOOFSTAY; }
        set { _PACKAGE_PROC11_NOOFSTAY = value; }
    }

    public string PACKAGE_PROC12_NOOFSTAY
    {
        get { return _PACKAGE_PROC12_NOOFSTAY; }
        set { _PACKAGE_PROC12_NOOFSTAY = value; }
    }

    public string PACKAGE_PROC13_NOOFSTAY
    {
        get { return _PACKAGE_PROC13_NOOFSTAY; }
        set { _PACKAGE_PROC13_NOOFSTAY = value; }
    }

    public string PACKAGE_PROC14_NOOFSTAY
    {
        get { return _PACKAGE_PROC14_NOOFSTAY; }
        set { _PACKAGE_PROC14_NOOFSTAY = value; }
    }

    public string PACKAGE_PROC15_NOOFSTAY
    {
        get { return _PACKAGE_PROC15_NOOFSTAY; }
        set { _PACKAGE_PROC15_NOOFSTAY = value; }
    }

    public string PACKAGE_PROC16_NOOFSTAY
    {
        get { return _PACKAGE_PROC16_NOOFSTAY; }
        set { _PACKAGE_PROC16_NOOFSTAY = value; }
    }

    public string PACKAGE_PROC17_NOOFSTAY
    {
        get { return _PACKAGE_PROC17_NOOFSTAY; }
        set { _PACKAGE_PROC17_NOOFSTAY = value; }
    }

    public string PACKAGE_PROC18_NOOFSTAY
    {
        get { return _PACKAGE_PROC18_NOOFSTAY; }
        set { _PACKAGE_PROC18_NOOFSTAY = value; }
    }

    public string PACKAGE_PROC19_NOOFSTAY
    {
        get { return _PACKAGE_PROC19_NOOFSTAY; }
        set { _PACKAGE_PROC19_NOOFSTAY = value; }
    }

    public string PACKAGE_PROC20_NOOFSTAY
    {
        get { return _PACKAGE_PROC20_NOOFSTAY; }
        set { _PACKAGE_PROC20_NOOFSTAY = value; }
    }

    public string PACKAGE_PROC5_SUB_TOTAL
    {
        get { return _PACKAGE_PROC5_SUB_TOTAL; }
        set { _PACKAGE_PROC5_SUB_TOTAL = value; }
    }
    public string PACKAGE_PROC5_NOOFSTAY_FLAG
    {
        get { return _PACKAGE_PROC5_NOOFSTAY_FLAG; }
        set { _PACKAGE_PROC5_NOOFSTAY_FLAG = value; }
    }


    public string PACKAGE_PROC2_NOOFSTAY_COUNT
    {
        get { return _PACKAGE_PROC2_NOOFSTAY_COUNT; }
        set { _PACKAGE_PROC2_NOOFSTAY_COUNT = value; }
    }

    public string PACKAGE_PROC3_NOOFSTAY_COUNT
    {
        get { return _PACKAGE_PROC3_NOOFSTAY_COUNT; }
        set { _PACKAGE_PROC3_NOOFSTAY_COUNT = value; }
    }

    public string PACKAGE_PROC4_NOOFSTAY_COUNT
    {
        get { return _PACKAGE_PROC4_NOOFSTAY_COUNT; }
        set { _PACKAGE_PROC4_NOOFSTAY_COUNT = value; }
    }

    public string PACKAGE_PROC5_NOOFSTAY_COUNT
    {
        get { return _PACKAGE_PROC5_NOOFSTAY_COUNT; }
        set { _PACKAGE_PROC5_NOOFSTAY_COUNT = value; }
    }

    public string PACKAGE_PROC6_SUB_TOTAL
    {
        get { return _PACKAGE_PROC6_SUB_TOTAL; }
        set { _PACKAGE_PROC6_SUB_TOTAL = value; }
    }
    public string PACKAGE_PROC6_NOOFSTAY_FLAG
    {
        get { return _PACKAGE_PROC6_NOOFSTAY_FLAG; }
        set { _PACKAGE_PROC6_NOOFSTAY_FLAG = value; }
    }

    public string PACKAGE_PROC6_NOOFSTAY_COUNT
    {
        get { return _PACKAGE_PROC6_NOOFSTAY_COUNT; }
        set { _PACKAGE_PROC6_NOOFSTAY_COUNT = value; }
    }

    public string PACKAGE_PROC7_SUB_TOTAL
    {
        get { return _PACKAGE_PROC7_SUB_TOTAL; }
        set { _PACKAGE_PROC7_SUB_TOTAL = value; }
    }
    public string PACKAGE_PROC7_NOOFSTAY_FLAG
    {
        get { return _PACKAGE_PROC7_NOOFSTAY_FLAG; }
        set { _PACKAGE_PROC7_NOOFSTAY_FLAG = value; }
    }

    public string PACKAGE_PROC7_NOOFSTAY_COUNT
    {
        get { return _PACKAGE_PROC7_NOOFSTAY_COUNT; }
        set { _PACKAGE_PROC7_NOOFSTAY_COUNT = value; }
    }

    public string PACKAGE_PROC8_SUB_TOTAL
    {
        get { return _PACKAGE_PROC8_SUB_TOTAL; }
        set { _PACKAGE_PROC8_SUB_TOTAL = value; }
    }
    public string PACKAGE_PROC8_NOOFSTAY_FLAG
    {
        get { return _PACKAGE_PROC8_NOOFSTAY_FLAG; }
        set { _PACKAGE_PROC8_NOOFSTAY_FLAG = value; }
    }

    public string PACKAGE_PROC8_NOOFSTAY_COUNT
    {
        get { return _PACKAGE_PROC8_NOOFSTAY_COUNT; }
        set { _PACKAGE_PROC8_NOOFSTAY_COUNT = value; }
    }
    public string PACKAGE_PROC9_SUB_TOTAL
    {
        get { return _PACKAGE_PROC9_SUB_TOTAL; }
        set { _PACKAGE_PROC9_SUB_TOTAL = value; }
    }
    public string PACKAGE_PROC9_NOOFSTAY_FLAG
    {
        get { return _PACKAGE_PROC9_NOOFSTAY_FLAG; }
        set { _PACKAGE_PROC9_NOOFSTAY_FLAG = value; }
    }

    public string PACKAGE_PROC9_NOOFSTAY_COUNT
    {
        get { return _PACKAGE_PROC9_NOOFSTAY_COUNT; }
        set { _PACKAGE_PROC9_NOOFSTAY_COUNT = value; }
    }

    public string PACKAGE_PROC10_SUB_TOTAL
    {
        get { return _PACKAGE_PROC10_SUB_TOTAL; }
        set { _PACKAGE_PROC10_SUB_TOTAL = value; }
    }
    public string PACKAGE_PROC10_NOOFSTAY_FLAG
    {
        get { return _PACKAGE_PROC10_NOOFSTAY_FLAG; }
        set { _PACKAGE_PROC10_NOOFSTAY_FLAG = value; }
    }

    public string PACKAGE_PROC10_NOOFSTAY_COUNT
    {
        get { return _PACKAGE_PROC10_NOOFSTAY_COUNT; }
        set { _PACKAGE_PROC10_NOOFSTAY_COUNT = value; }
    }

    public string PACKAGE_PROC11_SUB_TOTAL
    {
        get { return _PACKAGE_PROC11_SUB_TOTAL; }
        set { _PACKAGE_PROC11_SUB_TOTAL = value; }
    }
    public string PACKAGE_PROC11_NOOFSTAY_FLAG
    {
        get { return _PACKAGE_PROC11_NOOFSTAY_FLAG; }
        set { _PACKAGE_PROC11_NOOFSTAY_FLAG = value; }
    }

    public string PACKAGE_PROC11_NOOFSTAY_COUNT
    {
        get { return _PACKAGE_PROC11_NOOFSTAY_COUNT; }
        set { _PACKAGE_PROC11_NOOFSTAY_COUNT = value; }
    }

    public string PACKAGE_PROC12_SUB_TOTAL
    {
        get { return _PACKAGE_PROC12_SUB_TOTAL; }
        set { _PACKAGE_PROC12_SUB_TOTAL = value; }
    }
    public string PACKAGE_PROC12_NOOFSTAY_FLAG
    {
        get { return _PACKAGE_PROC12_NOOFSTAY_FLAG; }
        set { _PACKAGE_PROC12_NOOFSTAY_FLAG = value; }
    }

    public string PACKAGE_PROC12_NOOFSTAY_COUNT
    {
        get { return _PACKAGE_PROC12_NOOFSTAY_COUNT; }
        set { _PACKAGE_PROC12_NOOFSTAY_COUNT = value; }
    }

    public string PACKAGE_PROC13_SUB_TOTAL
    {
        get { return _PACKAGE_PROC13_SUB_TOTAL; }
        set { _PACKAGE_PROC13_SUB_TOTAL = value; }
    }
    public string PACKAGE_PROC13_NOOFSTAY_FLAG
    {
        get { return _PACKAGE_PROC13_NOOFSTAY_FLAG; }
        set { _PACKAGE_PROC13_NOOFSTAY_FLAG = value; }
    }

    public string PACKAGE_PROC13_NOOFSTAY_COUNT
    {
        get { return _PACKAGE_PROC13_NOOFSTAY_COUNT; }
        set { _PACKAGE_PROC13_NOOFSTAY_COUNT = value; }
    }

    public string PACKAGE_PROC14_SUB_TOTAL
    {
        get { return _PACKAGE_PROC14_SUB_TOTAL; }
        set { _PACKAGE_PROC14_SUB_TOTAL = value; }
    }
    public string PACKAGE_PROC14_NOOFSTAY_FLAG
    {
        get { return _PACKAGE_PROC14_NOOFSTAY_FLAG; }
        set { _PACKAGE_PROC14_NOOFSTAY_FLAG = value; }
    }

    public string PACKAGE_PROC14_NOOFSTAY_COUNT
    {
        get { return _PACKAGE_PROC14_NOOFSTAY_COUNT; }
        set { _PACKAGE_PROC14_NOOFSTAY_COUNT = value; }
    }

    public string PACKAGE_PROC15_SUB_TOTAL
    {
        get { return _PACKAGE_PROC15_SUB_TOTAL; }
        set { _PACKAGE_PROC15_SUB_TOTAL = value; }
    }
    public string PACKAGE_PROC15_NOOFSTAY_FLAG
    {
        get { return _PACKAGE_PROC15_NOOFSTAY_FLAG; }
        set { _PACKAGE_PROC15_NOOFSTAY_FLAG = value; }
    }

    public string PACKAGE_PROC15_NOOFSTAY_COUNT
    {
        get { return _PACKAGE_PROC15_NOOFSTAY_COUNT; }
        set { _PACKAGE_PROC15_NOOFSTAY_COUNT = value; }
    }

    public string PACKAGE_PROC16_SUB_TOTAL
    {
        get { return _PACKAGE_PROC16_SUB_TOTAL; }
        set { _PACKAGE_PROC16_SUB_TOTAL = value; }
    }
    public string PACKAGE_PROC16_NOOFSTAY_FLAG
    {
        get { return _PACKAGE_PROC16_NOOFSTAY_FLAG; }
        set { _PACKAGE_PROC16_NOOFSTAY_FLAG = value; }
    }

    public string PACKAGE_PROC16_NOOFSTAY_COUNT
    {
        get { return _PACKAGE_PROC16_NOOFSTAY_COUNT; }
        set { _PACKAGE_PROC16_NOOFSTAY_COUNT = value; }
    }

    public string PACKAGE_PROC17_SUB_TOTAL
    {
        get { return _PACKAGE_PROC17_SUB_TOTAL; }
        set { _PACKAGE_PROC17_SUB_TOTAL = value; }
    }
    public string PACKAGE_PROC17_NOOFSTAY_FLAG
    {
        get { return _PACKAGE_PROC17_NOOFSTAY_FLAG; }
        set { _PACKAGE_PROC17_NOOFSTAY_FLAG = value; }
    }

    public string PACKAGE_PROC17_NOOFSTAY_COUNT
    {
        get { return _PACKAGE_PROC17_NOOFSTAY_COUNT; }
        set { _PACKAGE_PROC17_NOOFSTAY_COUNT = value; }
    }

    public string PACKAGE_PROC18_SUB_TOTAL
    {
        get { return _PACKAGE_PROC18_SUB_TOTAL; }
        set { _PACKAGE_PROC18_SUB_TOTAL = value; }
    }
    public string PACKAGE_PROC18_NOOFSTAY_FLAG
    {
        get { return _PACKAGE_PROC18_NOOFSTAY_FLAG; }
        set { _PACKAGE_PROC18_NOOFSTAY_FLAG = value; }
    }

    public string PACKAGE_PROC18_NOOFSTAY_COUNT
    {
        get { return _PACKAGE_PROC18_NOOFSTAY_COUNT; }
        set { _PACKAGE_PROC18_NOOFSTAY_COUNT = value; }
    }

    public string PACKAGE_PROC19_SUB_TOTAL
    {
        get { return _PACKAGE_PROC19_SUB_TOTAL; }
        set { _PACKAGE_PROC19_SUB_TOTAL = value; }
    }
    public string PACKAGE_PROC19_NOOFSTAY_FLAG
    {
        get { return _PACKAGE_PROC19_NOOFSTAY_FLAG; }
        set { _PACKAGE_PROC19_NOOFSTAY_FLAG = value; }
    }

    public string PACKAGE_PROC19_NOOFSTAY_COUNT
    {
        get { return _PACKAGE_PROC19_NOOFSTAY_COUNT; }
        set { _PACKAGE_PROC19_NOOFSTAY_COUNT = value; }
    }

    public string PACKAGE_PROC20_SUB_TOTAL
    {
        get { return _PACKAGE_PROC20_SUB_TOTAL; }
        set { _PACKAGE_PROC20_SUB_TOTAL = value; }
    }
    public string PACKAGE_PROC20_NOOFSTAY_FLAG
    {
        get { return _PACKAGE_PROC20_NOOFSTAY_FLAG; }
        set { _PACKAGE_PROC20_NOOFSTAY_FLAG = value; }
    }

    public string PACKAGE_PROC20_NOOFSTAY_COUNT
    {
        get { return _PACKAGE_PROC20_NOOFSTAY_COUNT; }
        set { _PACKAGE_PROC20_NOOFSTAY_COUNT = value; }
    }

    public string HIGHEND_REFNO
    {
        get { return _HIGHEND_REFNO; }
        set { _HIGHEND_REFNO = value; }
    }

    #endregion
}
