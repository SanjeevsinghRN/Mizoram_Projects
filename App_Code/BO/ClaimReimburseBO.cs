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
/// Summary description for ClaimReimburseBO
/// </summary>
public class ClaimReimburseBO
{
    public ClaimReimburseBO()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    private string _REFNO = string.Empty;
    private string _CLAIMTYPE = string.Empty;
    private string _PR_NAME = string.Empty;
    private string _PR_SEX = string.Empty;

    private string _PR_AGE = string.Empty;
    private string _PR_CORP = string.Empty;
    private string _EMPLOYEENAME = string.Empty;
    private string _PR_TPA = string.Empty;

    private string _PR_TPACODE = string.Empty;
    private string _PR_TPAID = string.Empty;
    private string _TPAZONE = string.Empty;
    private string _RELATION = string.Empty;

    private string _TOKEN_VAL = string.Empty;
    private string _PR_CORPID = string.Empty;
    private string _PR_MOBILE = string.Empty;
    private string _PR_PHONE = string.Empty;

    private string _PR_POLTYPE = string.Empty;
    private string _PR_POLNO = string.Empty;
    private string _PR_IPOPNO = string.Empty;
    private string _PR_ADD = string.Empty;

    private string _PR_EMAIL = string.Empty;
    private string _PR_LOC = string.Empty;
    private string _PR_PINCODE = string.Empty;
    private string _PR_COUNTRY = string.Empty;

    private string _PR_INSCOMP = string.Empty;
    private string _HOSPNAME = string.Empty;
    private string _HOSPCODE = string.Empty;
    private string _HOSP_PHONE = string.Empty;

    private string _HOSP_ADDRESS = string.Empty;
    private string _HOSP_LOC = string.Empty;
    private string _PR_BANK = string.Empty;
    private string _PR_MICRCODE = string.Empty;

    private string _PR_ACCNO = string.Empty;
    private string _BANK_LOC = string.Empty;
    private string _ADAILMENT = string.Empty;
    private string _DURADAILMENT = string.Empty;

    private string _EARHISOFAILMENT = string.Empty;
    private string _RELAVANTCLINFIND = string.Empty;
    private string _ANYPREDIS = string.Empty;
    private string _PDIAGNOSIS1 = string.Empty;

    private string _ICD1 = string.Empty;
    private string _PDIAGNOSIS2 = string.Empty;
    private string _ICD2 = string.Empty;
    private string _INVESTIGATION = string.Empty;

    private string _CPTCODE1 = string.Empty;
    private string _INTENSIVECARE = string.Empty;
    private string _CPTCODE2 = string.Empty;
    private string _MEDICALMANGEMENT = string.Empty;

    private string _CPTCODE3 = string.Empty;
    private string _SURGICALMANAGEMENT = string.Empty;
    private string _CPTCODE4 = string.Empty;
    private string _OTHERTREATMENT = string.Empty;

    private string _CPTCODE5 = string.Empty;
    private string _BP = string.Empty;
    private string _CSV = string.Empty;
    private string _PA = string.Empty;

    private string _RS = string.Empty;
    private string _HYPERTENSION = string.Empty;
    private string _DIABETICS = string.Empty;
    private string _HEARTDISEASE = string.Empty;

    private string _COPD = string.Empty;
    private string _STD = string.Empty;
    private string _ASTHMA = string.Empty;
    private string _OTHERDISEAS = string.Empty;

    private string _ALCOHOL_DRUGS = string.Empty;
    private string _G = string.Empty;
    private string _P = string.Empty;
    private string _L = string.Empty;

    private string _A = string.Empty;
    private string _LMP = string.Empty;
    private string _EDD = string.Empty;
    private string _EXPECTED = string.Empty;

    private string _CAUSEOFINJURY = string.Empty;
    private string _DATEOFINJURY = string.Empty;
    private string _FIR = string.Empty;
    private string _ADATE = string.Empty;

    private string _DDATE = string.Empty;
    private string _ROOMTYPE = string.Empty;
    private string _TREATDOCTOR = string.Empty;
    private string _DOCFEES = string.Empty;

    private string _DOCPHONE = string.Empty;
    private string _DOC_REGNO = string.Empty;
    private string _IMPLANTNAME = string.Empty;
    private string _DURSTAY = string.Empty;

    private string _ROOMRENT = string.Empty;
    private string _MEDICINE = string.Empty;
    private string _SEREXPENCIES = string.Empty;
    private string _INVCHARGES = string.Empty;

    private string _OTHERCHARGES = string.Empty;
    private string _PACKAGE_PRO = string.Empty;
    private string _PACKAGE_RATE = string.Empty;
    private decimal _TREATMENTCOST;

    private string _TCINWORDS = string.Empty;
    private string _CASESHEET = string.Empty;
    private string _FILES = string.Empty;
    private string _FILE_REMARKS = string.Empty;

    private string _USERID = string.Empty;
    private string _DATETIME1 = string.Empty;
    private string _HISTORYSIZE = string.Empty;
    private string _CUS_REQUEST = string.Empty;

    private string _CLAIMSTATUS = string.Empty;
    private string _TPARESPONSE = string.Empty;
    private string _CLAIMNO = string.Empty;
    private decimal _APPAMOUNT;

    private string _APPAMOUNTWORDS = string.Empty;
    private decimal _TOTALAPPAMOUNT;
    private string _TPAROOMRENT = string.Empty;
    private string _TPADOCTORFEE = string.Empty;

    private string _TPAOTHERCAPS = string.Empty;
    private string _REMARKS = string.Empty;
    private string _APPROVEDBY = string.Empty;
    private string _AUTHORIZEDTIME = string.Empty;

    private string _TIMEDIFF = string.Empty;
    private string _VID = string.Empty;
    private string _VTIME = string.Empty;
    private string _VREMARKS = string.Empty;

    private string _DISP_CLINICS = string.Empty;
    private string _ADVISEDBY = string.Empty;
    private string _TPA_FILENO = string.Empty;
    private string _ICUCAP = string.Empty;

    private string _CANCELBY = string.Empty;
    private string _CANCEL_REM = string.Empty;
    private string _HOSPREGNO = string.Empty;
    private string _HOSPSIZE = string.Empty;

    private string _IMPLANTCHARGES = string.Empty;
    private string _SURGEONFEES = string.Empty;
    private string _NURSECHARGES = string.Empty;
    private string _OTCHARGE = string.Empty;

    private string _ENCLOSEDDOC = string.Empty;
    private string _VISITTYPE = string.Empty;
    private string _VILLAGE = string.Empty;
    private string _FAMILYTYPE = string.Empty;

    private string _FAMILYCARDTYPE = string.Empty;
    private string _SP_CLAIMTYPE = string.Empty;
    private string _PRESENTILLNESSDUETO = string.Empty;
    private string _TYPEOFANESTHESIA = string.Empty;

    private string _PULSE = string.Empty;
    private string _CNS = string.Empty;
    private string _CONGENT_DISEASE = string.Empty;
    private string _CONSANG_MARRIAGE = string.Empty;

    private string _SMOKING = string.Empty;
    private string _EPILEPSY = string.Empty;
    private string _CANCER = string.Empty;
    private string _ARTHRITIS = string.Empty;

    private decimal _DUTYDOC_CHARGES;
    private decimal _ASSTSURGEON_CHARGES;
    private decimal _ANESTHESIA_CHARGES;
    private decimal _ICU_CHARGES;

    private decimal _BEDSIDE_CHARGES;
    private decimal _CONSUMABLES_CHARGES;
    private decimal _DIET_CHARGES;
    private decimal _NURSE_CAP;

    private decimal _DUTYDOC_CAP;
    private decimal _ASSTSURGEON_CAP;
    private decimal _ANESTHESIA_CAP;
    private decimal _OT_CAP;

    private decimal _MEDICINE_CAP;
    private decimal _INVESTIGATION_CAP;
    private decimal _SURGEON_CAP;
    private decimal _BEDSIDE_CAP;

    private decimal _CONSUMABLES_CAP;
    private decimal _DIET_CAP;
    private string _PACKAGE_PROC2 = string.Empty;
    private string _PACKAGE_RATE2 = string.Empty;

    private string _PACKAGE_PROC3 = string.Empty;
    private string _PACKAGE_RATE3 = string.Empty;
    private string _PACKAGE_PROC4 = string.Empty;
    private string _PACKAGE_RATE4 = string.Empty;

    private string _PACKAGE_PROC5 = string.Empty;
    private string _PACKAGE_RATE5 = string.Empty;
    private decimal _DURSTAY_CAP;
    private decimal _OTPACKAGE_CAP;

    private string _SP_APPCLAIMTYPE = string.Empty;
    private string _SP_CLAIMTYPECAP = string.Empty;
    private decimal _APVR_AMT;
    private string _APVR_AMTWORDS = string.Empty;

    private string _APVR_STATUS = string.Empty;
    private string _APVR_REMARKS = string.Empty;
    private string _APVR_BY = string.Empty;
    private string _APVR_TIME = string.Empty;

    private decimal _EDC_AMT;
    private string _EDC_AMTWORDS = string.Empty;
    private string _EDC_STATUS = string.Empty;
    private string _EDC_REMARKS = string.Empty;

    private string _EDC_BY = string.Empty;
    private string _EDC_TIME = string.Empty;



    public string REFNO
    {
        get { return _REFNO; }
        set { _REFNO = value; }
    }
    public string CLAIMTYPE
    {
        get { return _CLAIMTYPE; }
        set { _CLAIMTYPE = value; }
    }
    public string PR_NAME
    {
        get { return _PR_NAME; }
        set { _PR_NAME = value; }
    }
    public string PR_SEX
    {
        get { return _PR_SEX; }
        set { _PR_SEX = value; }
    }

    public string PR_AGE
    {
        get { return _PR_AGE; }
        set { _PR_AGE = value; }
    }
    public string PR_CORP
    {
        get { return _PR_CORP; }
        set { _PR_CORP = value; }
    }
    public string EMPLOYEENAME
    {
        get { return _EMPLOYEENAME; }
        set { _EMPLOYEENAME = value; }
    }
    public string PR_TPA
    {
        get { return _PR_TPA; }
        set { _PR_TPA = value; }
    }

    public string PR_TPACODE
    {
        get { return _PR_TPACODE; }
        set { _PR_TPACODE = value; }
    }
    public string PR_TPAID
    {
        get { return _PR_TPAID; }
        set { _PR_TPAID = value; }
    }
    public string TPAZONE
    {
        get { return _TPAZONE; }
        set { _TPAZONE = value; }
    }
    public string RELATION
    {
        get { return _RELATION; }
        set { _RELATION = value; }
    }

    public string TOKEN_VAL
    {
        get { return _TOKEN_VAL; }
        set { _TOKEN_VAL = value; }
    }
    public string PR_CORPID
    {
        get { return _PR_CORPID; }
        set { _PR_CORPID = value; }
    }
    public string PR_MOBILE
    {
        get { return _PR_MOBILE; }
        set { _PR_MOBILE = value; }
    }
    public string PR_PHONE
    {
        get { return _PR_PHONE; }
        set { _PR_PHONE = value; }
    }

    public string PR_POLTYPE
    {
        get { return _PR_POLTYPE; }
        set { _PR_POLTYPE = value; }
    }
    public string PR_POLNO
    {
        get { return _PR_POLNO; }
        set { _PR_POLNO = value; }
    }
    public string PR_IPOPNO
    {
        get { return _PR_IPOPNO; }
        set { _PR_IPOPNO = value; }
    }
    public string PR_ADD
    {
        get { return _PR_ADD; }
        set { _PR_ADD = value; }
    }

    public string PR_EMAIL
    {
        get { return _PR_EMAIL; }
        set { _PR_EMAIL = value; }
    }
    public string PR_LOC
    {
        get { return _PR_LOC; }
        set { _PR_LOC = value; }
    }
    public string PR_PINCODE
    {
        get { return _PR_PINCODE; }
        set { _PR_PINCODE = value; }
    }
    public string PR_COUNTRY
    {
        get { return _PR_COUNTRY; }
        set { _PR_COUNTRY = value; }
    }

    public string PR_INSCOMP
    {
        get { return _PR_INSCOMP; }
        set { _PR_INSCOMP = value; }
    }
    public string HOSPNAME
    {
        get { return _HOSPNAME; }
        set { _HOSPNAME = value; }
    }
    public string HOSPCODE
    {
        get { return _HOSPCODE; }
        set { _HOSPCODE = value; }
    }
    public string HOSP_PHONE
    {
        get { return _HOSP_PHONE; }
        set { _HOSP_PHONE = value; }
    }

    public string HOSP_ADDRESS
    {
        get { return _HOSP_ADDRESS; }
        set { _HOSP_ADDRESS = value; }
    }
    public string HOSP_LOC
    {
        get { return _HOSP_LOC; }
        set { _HOSP_LOC = value; }
    }
    public string PR_BANK
    {
        get { return _PR_BANK; }
        set { _PR_BANK = value; }
    }
    public string PR_MICRCODE
    {
        get { return _PR_MICRCODE; }
        set { _PR_MICRCODE = value; }
    }

    public string PR_ACCNO
    {
        get { return _PR_ACCNO; }
        set { _PR_ACCNO = value; }
    }
    public string BANK_LOC
    {
        get { return _BANK_LOC; }
        set { _BANK_LOC = value; }
    }
    public string ADAILMENT
    {
        get { return _ADAILMENT; }
        set { _ADAILMENT = value; }
    }
    public string DURADAILMENT
    {
        get { return _DURADAILMENT; }
        set { _DURADAILMENT = value; }
    }

    public string EARHISOFAILMENT
    {
        get { return _EARHISOFAILMENT; }
        set { _EARHISOFAILMENT = value; }
    }
    public string RELAVANTCLINFIND
    {
        get { return _RELAVANTCLINFIND; }
        set { _RELAVANTCLINFIND = value; }
    }
    public string ANYPREDIS
    {
        get { return _ANYPREDIS; }
        set { _ANYPREDIS = value; }
    }
    public string PDIAGNOSIS1
    {
        get { return _PDIAGNOSIS1; }
        set { _PDIAGNOSIS1 = value; }
    }

    public string ICD1
    {
        get { return _ICD1; }
        set { _ICD1 = value; }
    }
    public string PDIAGNOSIS2
    {
        get { return _PDIAGNOSIS2; }
        set { _PDIAGNOSIS2 = value; }
    }
    public string ICD2
    {
        get { return _ICD2; }
        set { _ICD2 = value; }
    }
    public string INVESTIGATION
    {
        get { return _INVESTIGATION; }
        set { _INVESTIGATION = value; }
    }

    public string CPTCODE1
    {
        get { return _CPTCODE1; }
        set { _CPTCODE1 = value; }
    }
    public string INTENSIVECARE
    {
        get { return _INTENSIVECARE; }
        set { _INTENSIVECARE = value; }
    }
    public string CPTCODE2
    {
        get { return _CPTCODE2; }
        set { _CPTCODE2 = value; }
    }
    public string MEDICALMANGEMENT
    {
        get { return _MEDICALMANGEMENT; }
        set { _MEDICALMANGEMENT = value; }
    }

    public string CPTCODE3
    {
        get { return _CPTCODE3; }
        set { _CPTCODE3 = value; }
    }
    public string SURGICALMANAGEMENT
    {
        get { return _SURGICALMANAGEMENT; }
        set { _SURGICALMANAGEMENT = value; }
    }
    public string CPTCODE4
    {
        get { return _CPTCODE4; }
        set { _CPTCODE4 = value; }
    }
    public string OTHERTREATMENT
    {
        get { return _OTHERTREATMENT; }
        set { _OTHERTREATMENT = value; }
    }

    public string CPTCODE5
    {
        get { return _CPTCODE5; }
        set { _CPTCODE5 = value; }
    }
    public string BP
    {
        get { return _BP; }
        set { _BP = value; }
    }
    public string CSV
    {
        get { return _CSV; }
        set { _CSV = value; }
    }
    public string PA
    {
        get { return _PA; }
        set { _PA = value; }
    }

    public string RS
    {
        get { return _RS; }
        set { _RS = value; }
    }
    public string HYPERTENSION
    {
        get { return _HYPERTENSION; }
        set { _HYPERTENSION = value; }
    }
    public string DIABETICS
    {
        get { return _DIABETICS; }
        set { _DIABETICS = value; }
    }
    public string HEARTDISEASE
    {
        get { return _HEARTDISEASE; }
        set { _HEARTDISEASE = value; }
    }

    public string COPD
    {
        get { return _COPD; }
        set { _COPD = value; }
    }
    public string STD
    {
        get { return _STD; }
        set { _STD = value; }
    }
    public string ASTHMA
    {
        get { return _ASTHMA; }
        set { _ASTHMA = value; }
    }
    public string OTHERDISEAS
    {
        get { return _OTHERDISEAS; }
        set { _OTHERDISEAS = value; }
    }

    public string ALCOHOL_DRUGS
    {
        get { return _ALCOHOL_DRUGS; }
        set { _ALCOHOL_DRUGS = value; }
    }
    public string G
    {
        get { return _G; }
        set { _G = value; }
    }
    public string P
    {
        get { return _P; }
        set { _P = value; }
    }
    public string L
    {
        get { return _L; }
        set { _L = value; }
    }

    public string A
    {
        get { return _A; }
        set { _A = value; }
    }
    public string LMP
    {
        get { return _LMP; }
        set { _LMP = value; }
    }
    public string EDD
    {
        get { return _EDD; }
        set { _EDD = value; }
    }
    public string EXPECTED
    {
        get { return _EXPECTED; }
        set { _EXPECTED = value; }
    }

    public string CAUSEOFINJURY
    {
        get { return _CAUSEOFINJURY; }
        set { _CAUSEOFINJURY = value; }
    }
    public string DATEOFINJURY
    {
        get { return _DATEOFINJURY; }
        set { _DATEOFINJURY = value; }
    }
    public string FIR
    {
        get { return _FIR; }
        set { _FIR = value; }
    }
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
    public string ROOMTYPE
    {
        get { return _ROOMTYPE; }
        set { _ROOMTYPE = value; }
    }
    public string TREATDOCTOR
    {
        get { return _TREATDOCTOR; }
        set { _TREATDOCTOR = value; }
    }
    public string DOCFEES
    {
        get { return _DOCFEES; }
        set { _DOCFEES = value; }
    }

    public string DOCPHONE
    {
        get { return _DOCPHONE; }
        set { _DOCPHONE = value; }
    }
    public string DOC_REGNO
    {
        get { return _DOC_REGNO; }
        set { _DOC_REGNO = value; }
    }
    public string IMPLANTNAME
    {
        get { return _IMPLANTNAME; }
        set { _IMPLANTNAME = value; }
    }
    public string DURSTAY
    {
        get { return _DURSTAY; }
        set { _DURSTAY = value; }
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
    public string INVCHARGES
    {
        get { return _INVCHARGES; }
        set { _INVCHARGES = value; }
    }

    public string OTHERCHARGES
    {
        get { return _OTHERCHARGES; }
        set { _OTHERCHARGES = value; }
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
    public decimal TREATMENTCOST
    {
        get { return _TREATMENTCOST; }
        set { _TREATMENTCOST = value; }
    }

    public string TCINWORDS
    {
        get { return _TCINWORDS; }
        set { _TCINWORDS = value; }
    }
    public string CASESHEET
    {
        get { return _CASESHEET; }
        set { _CASESHEET = value; }
    }
    public string FILES
    {
        get { return _FILES; }
        set { _FILES = value; }
    }
    public string FILE_REMARKS
    {
        get { return _FILE_REMARKS; }
        set { _FILE_REMARKS = value; }
    }

    public string USERID
    {
        get { return _USERID; }
        set { _USERID = value; }
    }
    public string DATETIME1
    {
        get { return _DATETIME1; }
        set { _DATETIME1 = value; }
    }
    public string HISTORYSIZE
    {
        get { return _HISTORYSIZE; }
        set { _HISTORYSIZE = value; }
    }
    public string CUS_REQUEST
    {
        get { return _CUS_REQUEST; }
        set { _CUS_REQUEST = value; }
    }

    public string CLAIMSTATUS
    {
        get { return _CLAIMSTATUS; }
        set { _CLAIMSTATUS = value; }
    }
    public string TPARESPONSE
    {
        get { return _TPARESPONSE; }
        set { _TPARESPONSE = value; }
    }
    public string CLAIMNO
    {
        get { return _CLAIMNO; }
        set { _CLAIMNO = value; }
    }
    public decimal APPAMOUNT
    {
        get { return _APPAMOUNT; }
        set { _APPAMOUNT = value; }
    }

    public string APPAMOUNTWORDS
    {
        get { return _APPAMOUNTWORDS; }
        set { _APPAMOUNTWORDS = value; }
    }
    public decimal TOTALAPPAMOUNT
    {
        get { return _TOTALAPPAMOUNT; }
        set { _TOTALAPPAMOUNT = value; }
    }
    public string TPAROOMRENT
    {
        get { return _TPAROOMRENT; }
        set { _TPAROOMRENT = value; }
    }
    public string TPADOCTORFEE
    {
        get { return _TPADOCTORFEE; }
        set { _TPADOCTORFEE = value; }
    }

    public string TPAOTHERCAPS
    {
        get { return _TPAOTHERCAPS; }
        set { _TPAOTHERCAPS = value; }
    }
    public string REMARKS
    {
        get { return _REMARKS; }
        set { _REMARKS = value; }
    }
    public string APPROVEDBY
    {
        get { return _APPROVEDBY; }
        set { _APPROVEDBY = value; }
    }
    public string AUTHORIZEDTIME
    {
        get { return _AUTHORIZEDTIME; }
        set { _AUTHORIZEDTIME = value; }
    }

    public string TIMEDIFF
    {
        get { return _TIMEDIFF; }
        set { _TIMEDIFF = value; }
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

    public string DISP_CLINICS
    {
        get { return _DISP_CLINICS; }
        set { _DISP_CLINICS = value; }
    }
    public string ADVISEDBY
    {
        get { return _ADVISEDBY; }
        set { _ADVISEDBY = value; }
    }
    public string TPA_FILENO
    {
        get { return _TPA_FILENO; }
        set { _TPA_FILENO = value; }
    }
    public string ICUCAP
    {
        get { return _ICUCAP; }
        set { _ICUCAP = value; }
    }

    public string CANCELBY
    {
        get { return _CANCELBY; }
        set { _CANCELBY = value; }
    }
    public string CANCEL_REM
    {
        get { return _CANCEL_REM; }
        set { _CANCEL_REM = value; }
    }
    public string HOSPREGNO
    {
        get { return _HOSPREGNO; }
        set { _HOSPREGNO = value; }
    }
    public string HOSPSIZE
    {
        get { return _HOSPSIZE; }
        set { _HOSPSIZE = value; }
    }

    public string IMPLANTCHARGES
    {
        get { return _IMPLANTCHARGES; }
        set { _IMPLANTCHARGES = value; }
    }
    public string SURGEONFEES
    {
        get { return _SURGEONFEES; }
        set { _SURGEONFEES = value; }
    }
    public string NURSECHARGES
    {
        get { return _NURSECHARGES; }
        set { _NURSECHARGES = value; }
    }
    public string OTCHARGE
    {
        get { return _OTCHARGE; }
        set { _OTCHARGE = value; }
    }

    public string ENCLOSEDDOC
    {
        get { return _ENCLOSEDDOC; }
        set { _ENCLOSEDDOC = value; }
    }
    public string VISITTYPE
    {
        get { return _VISITTYPE; }
        set { _VISITTYPE = value; }
    }
    public string VILLAGE
    {
        get { return _VILLAGE; }
        set { _VILLAGE = value; }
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
    public string SP_CLAIMTYPE
    {
        get { return _SP_CLAIMTYPE; }
        set { _SP_CLAIMTYPE = value; }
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

    public string PULSE
    {
        get { return _PULSE; }
        set { _PULSE = value; }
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

    public decimal DUTYDOC_CHARGES
    {
        get { return _DUTYDOC_CHARGES; }
        set { _DUTYDOC_CHARGES = value; }
    }
    public decimal ASSTSURGEON_CHARGES
    {
        get { return _ASSTSURGEON_CHARGES; }
        set { _ASSTSURGEON_CHARGES = value; }
    }
    public decimal ANESTHESIA_CHARGES
    {
        get { return _ANESTHESIA_CHARGES; }
        set { _ANESTHESIA_CHARGES = value; }
    }
    public decimal ICU_CHARGES
    {
        get { return _ICU_CHARGES; }
        set { _ICU_CHARGES = value; }
    }

    public decimal BEDSIDE_CHARGES
    {
        get { return _BEDSIDE_CHARGES; }
        set { _BEDSIDE_CHARGES = value; }
    }
    public decimal CONSUMABLES_CHARGES
    {
        get { return _CONSUMABLES_CHARGES; }
        set { _CONSUMABLES_CHARGES = value; }
    }
    public decimal DIET_CHARGES
    {
        get { return _DIET_CHARGES; }
        set { _DIET_CHARGES = value; }
    }
    public decimal NURSE_CAP
    {
        get { return _NURSE_CAP; }
        set { _NURSE_CAP = value; }
    }

    public decimal DUTYDOC_CAP
    {
        get { return _DUTYDOC_CAP; }
        set { _DUTYDOC_CAP = value; }
    }
    public decimal ASSTSURGEON_CAP
    {
        get { return _ASSTSURGEON_CAP; }
        set { _ASSTSURGEON_CAP = value; }
    }
    public decimal ANESTHESIA_CAP
    {
        get { return _ANESTHESIA_CAP; }
        set { _ANESTHESIA_CAP = value; }
    }
    public decimal OT_CAP
    {
        get { return _OT_CAP; }
        set { _OT_CAP = value; }
    }

    public decimal MEDICINE_CAP
    {
        get { return _MEDICINE_CAP; }
        set { _MEDICINE_CAP = value; }
    }
    public decimal INVESTIGATION_CAP
    {
        get { return _INVESTIGATION_CAP; }
        set { _INVESTIGATION_CAP = value; }
    }
    public decimal SURGEON_CAP
    {
        get { return _SURGEON_CAP; }
        set { _SURGEON_CAP = value; }
    }
    public decimal BEDSIDE_CAP
    {
        get { return _BEDSIDE_CAP; }
        set { _BEDSIDE_CAP = value; }
    }

    public decimal CONSUMABLES_CAP
    {
        get { return _CONSUMABLES_CAP; }
        set { _CONSUMABLES_CAP = value; }
    }
    public decimal DIET_CAP
    {
        get { return _DIET_CAP; }
        set { _DIET_CAP = value; }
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
    public string PACKAGE_RATE5
    {
        get { return _PACKAGE_RATE5; }
        set { _PACKAGE_RATE5 = value; }
    }
    public decimal DURSTAY_CAP
    {
        get { return _DURSTAY_CAP; }
        set { _DURSTAY_CAP = value; }
    }
    public decimal OTPACKAGE_CAP
    {
        get { return _OTPACKAGE_CAP; }
        set { _OTPACKAGE_CAP = value; }
    }

    public string SP_APPCLAIMTYPE
    {
        get { return _SP_APPCLAIMTYPE; }
        set { _SP_APPCLAIMTYPE = value; }
    }
    public string SP_CLAIMTYPECAP
    {
        get { return _SP_CLAIMTYPECAP; }
        set { _SP_CLAIMTYPECAP = value; }
    }
    public decimal APVR_AMT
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

    public decimal EDC_AMT
    {
        get { return _EDC_AMT; }
        set { _EDC_AMT = value; }
    }
    public string EDC_AMTWORDS
    {
        get { return _EDC_AMTWORDS; }
        set { _EDC_AMTWORDS = value; }
    }
    public string EDC_STATUS
    {
        get { return _EDC_STATUS; }
        set { _EDC_STATUS = value; }
    }
    public string EDC_REMARKS
    {
        get { return _EDC_REMARKS; }
        set { _EDC_REMARKS = value; }
    }

    public string EDC_BY
    {
        get { return _EDC_BY; }
        set { _EDC_BY = value; }
    }
    public string EDC_TIME
    {
        get { return _EDC_TIME; }
        set { _EDC_TIME = value; }
    }


}