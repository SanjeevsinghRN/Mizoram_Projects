using System;
using System.Collections.Generic;
using System.Data;
using System.Web;

/// <summary>
/// Summary description for TransactionBO
/// </summary>
public class PmJayTransactionBO
{
    public PmJayTransactionBO()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    #region PRIVATE VARIABLE    
    String _stateLgdCode = String.Empty;
    String _stateTrnId = String.Empty;
    String _hospitalId = String.Empty;
    String _nhpmBeneficiaryId = String.Empty;
    String _nhpmBeneficiarySrcId = String.Empty;
    String _nhpmSchemeRenewalId = String.Empty;
    String _nhpmBeneficiaryFamilyId = String.Empty;
    String _nhpmPatientName = String.Empty;
    String _nhpmPatientAge = String.Empty;
    String _nhpmPatientGender = String.Empty;
    String _nhpmDiagnosisCode = String.Empty;
    String _nhpmDiagnosisName = String.Empty;
    String _admissionDate = String.Empty;
    String _treatmentDate = String.Empty;
    String _dischargeDate = String.Empty;
    String _treatingDoctorRegNo = String.Empty;
    String _treatingDoctorName = String.Empty;
    String _treatingDoctorQualification = String.Empty;
    String _trnAmount = String.Empty;
    String _trnStatus = String.Empty;
    String _trnEventDate = String.Empty;
    String _trnDetails = String.Empty;
    String _aadharVerifiedYN = String.Empty;
    String _enhancementFlag = String.Empty;

    String _PACKAGE_PRO = String.Empty;
    String _PACKAGE_RATE = String.Empty;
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
    String _tpaCode = String.Empty;
    String _userId = String.Empty;
    String _cmchistnStatus = String.Empty;
    String _resetRefNo = String.Empty;
    String _historyId = String.Empty;
    #endregion

    #region PROPERTY
    public string tpaCode
    {
        get { return _tpaCode; }
        set { _tpaCode = value; }
    }

    public string userId
    {
        get { return _userId; }
        set { _userId = value; }
    }

    public string cmchistnStatus
    {
        get { return _cmchistnStatus; }
        set { _cmchistnStatus = value; }
    }

    public string stateLgdCode
    {
        get { return _stateLgdCode; }
        set { _stateLgdCode = value; }
    }

    public string stateTrnId
    {
        get { return _stateTrnId; }
        set { _stateTrnId = value; }
    }

    public string hospitalId
    {
        get { return _hospitalId; }
        set { _hospitalId = value; }
    }

    public string nhpmBeneficiaryId
    {
        get { return _nhpmBeneficiaryId; }
        set { _nhpmBeneficiaryId = value; }
    }

    public string nhpmBeneficiarySrcId
    {
        get { return _nhpmBeneficiarySrcId; }
        set { _nhpmBeneficiarySrcId = value; }
    }

    public string nhpmSchemeRenewalId
    {
        get { return _nhpmSchemeRenewalId; }
        set { _nhpmSchemeRenewalId = value; }
    }

    public string nhpmBeneficiaryFamilyId
    {
        get { return _nhpmBeneficiaryFamilyId; }
        set { _nhpmBeneficiaryFamilyId = value; }
    }

    public string nhpmPatientName
    {
        get { return _nhpmPatientName; }
        set { _nhpmPatientName = value; }
    }

    public string nhpmPatientAge
    {
        get { return _nhpmPatientAge; }
        set { _nhpmPatientAge = value; }
    }

    public string nhpmPatientGender
    {
        get { return _nhpmPatientGender; }
        set { _nhpmPatientGender = value; }
    }
    
    public string nhpmDiagnosisCode
    {
        get { return _nhpmDiagnosisCode; }
        set { _nhpmDiagnosisCode = value; }
    }

    public string nhpmDiagnosisName
    {
        get { return _nhpmDiagnosisName; }
        set { _nhpmDiagnosisName = value; }
    }

    public string admissionDate
    {
        get { return _admissionDate; }
        set { _admissionDate = value; }
    }

    public string treatmentDate
    {
        get { return _treatmentDate; }
        set { _treatmentDate = value; }
    }

    public string dischargeDate
    {
        get { return _dischargeDate; }
        set { _dischargeDate = value; }
    }

    public string treatingDoctorRegNo
    {
        get { return _treatingDoctorRegNo; }
        set { _treatingDoctorRegNo = value; }
    }

    public string treatingDoctorName
    {
        get { return _treatingDoctorName; }
        set { _treatingDoctorName = value; }
    }

    public string treatingDoctorQualification
    {
        get { return _treatingDoctorQualification; }
        set { _treatingDoctorQualification = value; }
    }

    public string trnAmount
    {
        get { return _trnAmount; }
        set { _trnAmount = value; }
    }

    public string trnStatus
    {
        get { return _trnStatus; }
        set { _trnStatus = value; }
    }

    public string trnEventDate
    {
        get { return _trnEventDate; }
        set { _trnEventDate = value; }
    }

    public string trnDetails
    {
        get { return _trnDetails; }
        set { _trnDetails = value; }
    }

    public string aadharVerifiedYN
    {
        get { return _aadharVerifiedYN; }
        set { _aadharVerifiedYN = value; }
    }

    public string enhancementFlag
    {
        get { return _enhancementFlag; }
        set { _enhancementFlag = value; }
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

    public string RESET_REFNO
    {
        get { return _resetRefNo; }
        set { _resetRefNo = value; }
    }

    public string HISTORYID
    {
        get { return _historyId; }
        set { _historyId = value; }
    }

    #endregion
}