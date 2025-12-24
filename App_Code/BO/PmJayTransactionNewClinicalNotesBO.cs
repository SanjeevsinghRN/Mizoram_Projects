using System;
using System.Collections.Generic;
using System.Data;
using System.Web;

/// <summary>
/// Summary description for TransactionBO
/// </summary>
public class PmJayTransactionNewClinicalNotesBO
{
    public PmJayTransactionNewClinicalNotesBO()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    #region PRIVATE VARIABLE    
    String _clinicalDate = String.Empty;
    String _height = String.Empty;
    String _weight = String.Empty;
    String _bmi = String.Empty;
    String _pallor = String.Empty;
    String _cyanosis = String.Empty;
    String _clubbingOfFingersAndToes = String.Empty;
    String _lymphadenopathy = String.Empty;
    String _oedemaInFeet = String.Empty;
    String _malnutrition = String.Empty;
    String _dehydration = String.Empty;
    String _bp77 = String.Empty;
    String _pulseRate = String.Empty;
    String _temperature = String.Empty;
    String _wardType = String.Empty;
    String _respiratoryRate = String.Empty;
    String _heartSounds = String.Empty;
    String _lungs = String.Empty;
    String _fluidInput = String.Empty;
    String _fluidOutput = String.Empty;
    String _opNo = String.Empty;
    String _ipNo = String.Empty;
    String _remarks = String.Empty;
    String _pulseRatePerMinute = String.Empty;
    String _respirationRate = String.Empty;
    String _bpltArm = String.Empty;
    String _bprtArm = String.Empty;
    String _appetite = String.Empty;
    String _diet = String.Empty;
    String _bowels = String.Empty;
    String _nutrition = String.Empty;
    String _knownAllergies = String.Empty;
    String _habitsOrAddictions = String.Empty;
    String _historyOfPastIllness = String.Empty;
    String _familyHistory = String.Empty;
    String _mainSymptomName = String.Empty;
    String _subSymptomName = String.Empty;
    String _symptomName = String.Empty;
    String _investigationBlockName = String.Empty;
    String _investigationName = String.Empty;
    String _primaryDiagnosis = String.Empty;
    String _category = String.Empty;
    String _procedure = String.Empty;
    String _treatingDoctor = String.Empty;
    String _investigations = String.Empty;
    String _inestigationDoctorName = String.Empty;
    String _doctorDailyNotes = String.Empty;
    String _bbf = String.Empty;
    String _bl = String.Empty;
    String _bd = String.Empty;
    String _mn = String.Empty;
    String _insulinDosage = String.Empty;
    String _mainGroupName = String.Empty;
    String _therapeuticMainGroupName = String.Empty;
    String _pharmacologicalSubGrpName = String.Empty;
    String _chemicalSubGroupName = String.Empty;
    String _chemicalSubstanceName = String.Empty;
    String _routeType = String.Empty;
    String _routeName = String.Empty;
    String _strengthType = String.Empty;
    String _strengthName = String.Empty;
    String _dosagePerday = String.Empty;
    String _medicationPeriod = String.Empty;
    #endregion

    #region PROPERTY
    public string clinicalDate
    {
        get { return _clinicalDate; }
        set { _clinicalDate = value; }
    }

    public string height { get { return _height; } set { _height = value; } }
    public string weight { get { return _weight; } set { _weight = value; } }
    public string bmi { get { return _bmi; } set { _bmi = value; } }
    public string pallor { get { return _pallor; } set { _pallor = value; } }
    public string cyanosis { get { return _cyanosis; } set { _cyanosis = value; } }
    public string clubbingOfFingersAndToes { get { return _clubbingOfFingersAndToes; } set { _clubbingOfFingersAndToes = value; } }
    public string lymphadenopathy { get { return _lymphadenopathy; } set { _lymphadenopathy = value; } }
    public string oedemaInFeet { get { return _oedemaInFeet; } set { _oedemaInFeet = value; } }
    public string malnutrition { get { return _malnutrition; } set { _malnutrition = value; } }
    public string dehydration { get { return _dehydration; } set { _dehydration = value; } }
    public string bp77 { get { return _bp77; } set { _bp77 = value; } }
    public string pulseRate { get { return _pulseRate; } set { _pulseRate = value; } }
    public string temperature { get { return _temperature; } set { _temperature = value; } }
    public string wardType { get { return _wardType; } set { _wardType = value; } }
    public string respiratoryRate { get { return _respiratoryRate; } set { _respiratoryRate = value; } }
    public string heartSounds { get { return _heartSounds; } set { _heartSounds = value; } }
    public string lungs { get { return _lungs; } set { _lungs = value; } }
    public string fluidInput { get { return _fluidInput; } set { _fluidInput = value; } }
    public string fluidOutput { get { return _fluidOutput; } set { _fluidOutput = value; } }
    public string opNo { get { return _opNo; } set { _opNo = value; } }
    public string ipNo { get { return _ipNo; } set { _ipNo = value; } }
    public string remarks { get { return _remarks; } set { _remarks = value; } }
    public string pulseRatePerMinute { get { return _pulseRatePerMinute; } set { _pulseRatePerMinute = value; } }
    public string respirationRate { get { return _respirationRate; } set { _respirationRate = value; } }
    public string bpltArm { get { return _bpltArm; } set { _bpltArm = value; } }
    public string bprtArm { get { return _bprtArm; } set { _bprtArm = value; } }
    public string appetite { get { return _appetite; } set { _appetite = value; } }
    public string diet { get { return _diet; } set { _diet = value; } }
    public string bowels { get { return _bowels; } set { _bowels = value; } }
    public string nutrition { get { return _nutrition; } set { _nutrition = value; } }
    public string knownAllergies { get { return _knownAllergies; } set { _knownAllergies = value; } }
    public string habitsOrAddictions { get { return _habitsOrAddictions; } set { _habitsOrAddictions = value; } }
    public string historyOfPastIllness { get { return _historyOfPastIllness; } set { _historyOfPastIllness = value; } }
    public string familyHistory { get { return _familyHistory; } set { _familyHistory = value; } }
    public string mainSymptomName { get { return _mainSymptomName; } set { _mainSymptomName = value; } }
    public string subSymptomName { get { return _subSymptomName; } set { _subSymptomName = value; } }
    public string symptomName { get { return _symptomName; } set { _symptomName = value; } }
    public string investigationBlockName { get { return _investigationBlockName; } set { _investigationBlockName = value; } }
    public string investigationName { get { return _investigationName; } set { _investigationName = value; } }
    public string primaryDiagnosis { get { return _primaryDiagnosis; } set { _primaryDiagnosis = value; } }
    public string category { get { return _category; } set { _category = value; } }
    public string procedure { get { return _procedure; } set { _procedure = value; } }
    public string treatingDoctor { get { return _treatingDoctor; } set { _treatingDoctor = value; } }
    public string investigations { get { return _investigations; } set { _investigations = value; } }
    public string inestigationDoctorName { get { return _inestigationDoctorName; } set { _inestigationDoctorName = value; } }
    public string doctorDailyNotes { get { return _doctorDailyNotes; } set { _doctorDailyNotes = value; } }
    public string bbf { get { return _bbf; } set { _bbf = value; } }
    public string bl { get { return _bl; } set { _bl = value; } }
    public string bd { get { return _bd; } set { _bd = value; } }
    public string mn { get { return _mn; } set { _mn = value; } }
    public string insulinDosage { get { return _insulinDosage; } set { _insulinDosage = value; } }
    public string mainGroupName { get { return _mainGroupName; } set { _mainGroupName = value; } }
    public string therapeuticMainGroupName { get { return _therapeuticMainGroupName; } set { _therapeuticMainGroupName = value; } }
    public string pharmacologicalSubGrpName { get { return _pharmacologicalSubGrpName; } set { _pharmacologicalSubGrpName = value; } }
    public string chemicalSubGroupName { get { return _chemicalSubGroupName; } set { _chemicalSubGroupName = value; } }
    public string chemicalSubstanceName { get { return _chemicalSubstanceName; } set { _chemicalSubstanceName = value; } }
    public string routeType { get { return _routeType; } set { _routeType = value; } }
    public string routeName { get { return _routeName; } set { _routeName = value; } }
    public string strengthType { get { return _strengthType; } set { _strengthType = value; } }
    public string strengthName { get { return _strengthName; } set { _strengthName = value; } }
    public string dosagePerday { get { return _dosagePerday; } set { _dosagePerday = value; } }
    public string medicationPeriod { get { return _medicationPeriod; } set { _medicationPeriod = value; } }
    #endregion
}