using System;
using System.Collections.Generic;
using System.Data;
using System.Web;

/// <summary>
/// Summary description for TransactionNewBO
/// </summary>
public class PmJayTransactionNewBO
{
    public PmJayTransactionNewBO()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    #region PRIVATE VARIABLE    
    String _stateTrnId = String.Empty;
    String _patientName = String.Empty;
    String _patientGender = String.Empty;
    String _patientAge = String.Empty;
    String _patientBirthYear = String.Empty;
    String _patientContact = String.Empty;
    String _stateLgdCode = String.Empty;
    String _districtLgdCode = String.Empty;
    String _patientAddress = String.Empty;
    String _patientBlock = String.Empty;
    String _patientVillage = String.Empty;
    String _patientBlockorULB = String.Empty;
    String _patientCityortown = String.Empty;
    String _memberType = String.Empty;
    String _pincode = String.Empty;
    String _dateOfRegistration = String.Empty;
    String _admissionDate = String.Empty;
    String _treatmentOrSurgeryDate = String.Empty;
    String _surgeryStartTime = String.Empty;
    String _surgeryEndTime = String.Empty;
    String _deathDate = String.Empty;
    String _billAmount = String.Empty;
    String _billDate = String.Empty;
    String _totalClaimAmount = String.Empty;
    String _insuranceApprovedAmount = String.Empty;
    String _trustApprovedAmount = String.Empty;
    String _penaltyAmount = String.Empty;
    String _specialCase = String.Empty;
    String _diagnosisSupportedEvidence = String.Empty;
    String _casemanagementAtStandardtreatmentprotocols = String.Empty;
    String _evidenceOfTherapy = String.Empty;
    String _mandatoryReportsAttached = String.Empty;
    String _doctorType = String.Empty;
    String _docRegnNo = String.Empty;
    String _docQualification = String.Empty;
    String _docContact = String.Empty;
    String _anesthetistName = String.Empty;
    String _anesthetistRegNo = String.Empty;
    String _anesthetistContact = String.Empty;
    String _anesthesiaType = String.Empty;
    String _paramedicName = String.Empty;
    String _nurseName = String.Empty;
    String _expectedHospStay = String.Empty;
    String _incisionType = String.Empty;
    String _opPhotosWebExTaken = String.Empty;
    String _videoRecordingDone = String.Empty;
    String _swabInstrumentsCount = String.Empty;
    String _suturesLigatures = String.Empty;
    String _specimenRemoved = String.Empty;
    String _drainageCount = String.Empty;
    String _bloodLoss = String.Empty;
    String _postOperativeInstructions = String.Empty;
    String _patientCondition = String.Empty;
    String _complicationsRemarks = String.Empty;
    String _treatmentGiven = String.Empty;
    String _operativeFindings = String.Empty;
    String _postOperativePeriod = String.Empty;
    String _postSurgeryTherapySpecialInvestigationsGiven = String.Empty;
    String _dischargeStatus = String.Empty;
    String _dischargeReview = String.Empty;
    String _dischargeAdvice = String.Empty;
    String _causeOfDeath = String.Empty;
    String _admissionType = String.Empty;
    String _proposedSurgeryOrTreatmentDate = String.Empty;
    String _remarks = String.Empty;
    String _procedureConsent = String.Empty;
    String _patientDiagnosedBy = String.Empty;
    String _doctorName = String.Empty;
    String _medcoLegalCase = String.Empty;

    PmJayTransactionNewClinicalNotesBO[] _clinicalNotes = null;
    #endregion

    #region PROPERTY    
    public string stateTrnId
    {
        get { return _stateTrnId; }
        set { _stateTrnId = value; }
    }
    public string patientName
    {
        get { return _patientName; }
        set { _patientName = value; }
    }
    public string patientGender
    {
        get { return _patientGender; }
        set { _patientGender = value; }
    }
    public string patientAge
    {
        get { return _patientAge; }
        set { _patientAge = value; }
    }

    public string patientBirthYear { get { return _patientBirthYear; } set { _patientBirthYear = value; } }
    public string patientContact { get { return _patientContact; } set { _patientContact = value; } }
    public string stateLgdCode { get { return _stateLgdCode; } set { _stateLgdCode = value; } }
    public string districtLgdCode { get { return _districtLgdCode; } set { _districtLgdCode = value; } }
    public string patientAddress { get { return _patientAddress; } set { _patientAddress = value; } }
    public string patientBlock { get { return _patientBlock; } set { _patientBlock = value; } }
    public string patientVillage { get { return _patientVillage; } set { _patientVillage = value; } }
    public string patientBlockorULB { get { return _patientBlockorULB; } set { _patientBlockorULB = value; } }
    public string patientCityortown { get { return _patientCityortown; } set { _patientCityortown = value; } }
    public string memberType { get { return _memberType; } set { _memberType = value; } }
    public string pincode { get { return _pincode; } set { _pincode = value; } }
    public string dateOfRegistration { get { return _dateOfRegistration; } set { _dateOfRegistration = value; } }
    public string admissionDate { get { return _admissionDate; } set { _admissionDate = value; } }
    public string treatmentOrSurgeryDate { get { return _treatmentOrSurgeryDate; } set { _treatmentOrSurgeryDate = value; } }
    public string surgeryStartTime { get { return _surgeryStartTime; } set { _surgeryStartTime = value; } }
    public string surgeryEndTime { get { return _surgeryEndTime; } set { _surgeryEndTime = value; } }
    public string deathDate { get { return _deathDate; } set { _deathDate = value; } }
    public string billAmount { get { return _billAmount; } set { _billAmount = value; } }
    public string billDate { get { return _billDate; } set { _billDate = value; } }
    public string totalClaimAmount { get { return _totalClaimAmount; } set { _totalClaimAmount = value; } }
    public string insuranceApprovedAmount { get { return _insuranceApprovedAmount; } set { _insuranceApprovedAmount = value; } }
    public string trustApprovedAmount { get { return _trustApprovedAmount; } set { _trustApprovedAmount = value; } }
    public string penaltyAmount { get { return _penaltyAmount; } set { _penaltyAmount = value; } }
    public string specialCase { get { return _specialCase; } set { _specialCase = value; } }
    public string diagnosisSupportedEvidence { get { return _diagnosisSupportedEvidence; } set { _diagnosisSupportedEvidence = value; } }
    public string casemanagementAtStandardtreatmentprotocols { get { return _casemanagementAtStandardtreatmentprotocols; } set { _casemanagementAtStandardtreatmentprotocols = value; } }
    public string evidenceOfTherapy { get { return _evidenceOfTherapy; } set { _evidenceOfTherapy = value; } }
    public string mandatoryReportsAttached { get { return _mandatoryReportsAttached; } set { _mandatoryReportsAttached = value; } }
    public string doctorType { get { return _doctorType; } set { _doctorType = value; } }
    public string docRegnNo { get { return _docRegnNo; } set { _docRegnNo = value; } }
    public string docQualification { get { return _docQualification; } set { _docQualification = value; } }
    public string docContact { get { return _docContact; } set { _docContact = value; } }
    public string anesthetistName { get { return _anesthetistName; } set { _anesthetistName = value; } }
    public string anesthetistRegNo { get { return _anesthetistRegNo; } set { _anesthetistRegNo = value; } }
    public string anesthetistContact { get { return _anesthetistContact; } set { _anesthetistContact = value; } }
    public string anesthesiaType { get { return _anesthesiaType; } set { _anesthesiaType = value; } }
    public string paramedicName { get { return _paramedicName; } set { _paramedicName = value; } }
    public string nurseName { get { return _nurseName; } set { _nurseName = value; } }
    public string expectedHospStay { get { return _expectedHospStay; } set { _expectedHospStay = value; } }
    public string incisionType { get { return _incisionType; } set { _incisionType = value; } }
    public string opPhotosWebExTaken { get { return _opPhotosWebExTaken; } set { _opPhotosWebExTaken = value; } }
    public string videoRecordingDone { get { return _videoRecordingDone; } set { _videoRecordingDone = value; } }
    public string swabInstrumentsCount { get { return _swabInstrumentsCount; } set { _swabInstrumentsCount = value; } }
    public string suturesLigatures { get { return _suturesLigatures; } set { _suturesLigatures = value; } }
    public string specimenRemoved { get { return _specimenRemoved; } set { _specimenRemoved = value; } }
    public string drainageCount { get { return _drainageCount; } set { _drainageCount = value; } }
    public string bloodLoss { get { return _bloodLoss; } set { _bloodLoss = value; } }
    public string postOperativeInstructions { get { return _postOperativeInstructions; } set { _postOperativeInstructions = value; } }
    public string patientCondition { get { return _patientCondition; } set { _patientCondition = value; } }
    public string complicationsRemarks { get { return _complicationsRemarks; } set { _complicationsRemarks = value; } }
    public string treatmentGiven { get { return _treatmentGiven; } set { _treatmentGiven = value; } }
    public string operativeFindings { get { return _operativeFindings; } set { _operativeFindings = value; } }
    public string postOperativePeriod { get { return _postOperativePeriod; } set { _postOperativePeriod = value; } }
    public string postSurgeryTherapySpecialInvestigationsGiven { get { return _postSurgeryTherapySpecialInvestigationsGiven; } set { _postSurgeryTherapySpecialInvestigationsGiven = value; } }
    public string dischargeStatus { get { return _dischargeStatus; } set { _dischargeStatus = value; } }
    public string dischargeReview { get { return _dischargeReview; } set { _dischargeReview = value; } }
    public string dischargeAdvice { get { return _dischargeAdvice; } set { _dischargeAdvice = value; } }
    public string causeOfDeath { get { return _causeOfDeath; } set { _causeOfDeath = value; } }
    public string admissionType { get { return _admissionType; } set { _admissionType = value; } }
    public string proposedSurgeryOrTreatmentDate { get { return _proposedSurgeryOrTreatmentDate; } set { _proposedSurgeryOrTreatmentDate = value; } }
    public string remarks { get { return _remarks; } set { _remarks = value; } }
    public string procedureConsent { get { return _procedureConsent; } set { _procedureConsent = value; } }
    public string patientDiagnosedBy { get { return _patientDiagnosedBy; } set { _patientDiagnosedBy = value; } }
    public string doctorName { get { return _doctorName; } set { _doctorName = value; } }
    public string medcoLegalCase { get { return _medcoLegalCase; } set { _medcoLegalCase = value; } }

    public PmJayTransactionNewClinicalNotesBO[] clinicalNotes
    {
        get { return _clinicalNotes; }
        set { _clinicalNotes = value; }
    }

    #endregion
}