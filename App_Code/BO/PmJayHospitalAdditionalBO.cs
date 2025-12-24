using System;
using System.Collections.Generic;
using System.Data;
using System.Web;

/// <summary>
/// Summary description for TransactionBO
/// </summary>
public class PmJayHospitalAdditionalBO
{
    public PmJayHospitalAdditionalBO()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    #region PRIVATE VARIABLE    
    String _hospCode = String.Empty;
    String _hospitalAddress = String.Empty;
    String _stateLgdCode = String.Empty;
    String _districtLgdCode = String.Empty;
    String _blockOrULB = String.Empty;
    String _block = String.Empty;
    String _village = String.Empty;
    String _cityOrTown = String.Empty;
    String _hospitalPincode = String.Empty;
    String _geographicCodeLatitude = String.Empty;
    String _geographicCodeLongitude = String.Empty;
    String _hospitalSpecialtyType = String.Empty;
    String _establishmentYear = String.Empty;
    String _panCardHolderName = String.Empty;
    String _legalEntityName = String.Empty;
    String _hospitalOwnershipType = String.Empty;
    String _legalEntityRegistrationNumber = String.Empty;
    String _legalEntityRegistrationDate = String.Empty;
    String _hospitalSubType = String.Empty;
    String _organisationHeadName = String.Empty;
    String _idProofType = String.Empty;
    String _organisationHeadIDProofNumber = String.Empty;
    String _organisationHeadContactNumber = String.Empty;
    String _organisationHeadFAXNumber = String.Empty;
    String _organisationHeadEmailID = String.Empty;
    String _contactPersonName = String.Empty;
    String _contactPersonPhoneNumber = String.Empty;
    String _contactPersonEmailID = String.Empty;
    String _nameOfAccreditationBoard = String.Empty;
    String _validUpto = String.Empty;
    String _accreditationLevel = String.Empty;
    String _accreditationIdentificationNumber = String.Empty;
    String _delistedFromGovHealthSchemes = String.Empty;
    String _reasonsForDeEmpanelmentFromGovSchemes = String.Empty;
    String _empanelledWithOtherGovSchemes = String.Empty;
    String _cghsRegistrationNumber = String.Empty;
    String _rsbyRegistrationNumber = String.Empty;
    String _esicRegistrationNumber = String.Empty;
    String _otherSchemeRegistrationNumber = String.Empty;
    String _nameOfTheAuthorizedSignatoryToTheHospitalBankAccount = String.Empty;
    String _nameOfTheBankAccountOfHospital = String.Empty;
    String _hospitalAccountNumber = String.Empty;
    String _ifscCode = String.Empty;
    String _bankName = String.Empty;
    String _branchName = String.Empty;
    String _tdsExemption = String.Empty;
    String _cancelledCheque = String.Empty;
    String _buildingPlanApproval = String.Empty;
    String _fireDepartmentClearanceCertificate = String.Empty;
    String _pollutionControlBoardCertificate = String.Empty;
    String _liftLicence = String.Empty;
    String _occupancyCertificate = String.Empty;
    String _opiumLicence = String.Empty;
    String _hospitalRegistrationCertificate = String.Empty;
    String _stateMedicalCouncilOrAssociationRegistration = String.Empty;
    String _morphineLicence = String.Empty;
    String _pcpntdActRegistration = String.Empty;
    String _surgicalSpiritLicence = String.Empty;
    String _bioMedicalWasteManagement = String.Empty;
    String _aerb = String.Empty;
    String _tldBadge = String.Empty;

    String _tpaCode = String.Empty;
    String _userId = String.Empty;
    String _hospStatus = String.Empty;
    String _tranDate = String.Empty;
    String _historyId = String.Empty;
    String _empanelRefNo = String.Empty;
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

    public string hospStatus
    {
        get { return _hospStatus; }
        set { _hospStatus = value; }
    }

    public string tranDate
    {
        get { return _tranDate; }
        set { _tranDate = value; }
    }

    public string historyId
    {
        get { return _historyId; }
        set { _historyId = value; }
    }

    public string empanelRefNo
    {
        get { return _empanelRefNo; }
        set { _empanelRefNo = value; }
    }
    public string hospCode { get { return _hospCode; } set { _hospCode = value; } }
    public string hospitalAddress { get { return _hospitalAddress; } set { _hospitalAddress = value; } }
    public string stateLgdCode { get { return _stateLgdCode; } set { _stateLgdCode = value; } }
    public string districtLgdCode { get { return _districtLgdCode; } set { _districtLgdCode = value; } }
    public string blockOrULB { get { return _blockOrULB; } set { _blockOrULB = value; } }
    public string block { get { return _block; } set { _block = value; } }
    public string village { get { return _village; } set { _village = value; } }
    public string cityOrTown { get { return _cityOrTown; } set { _cityOrTown = value; } }
    public string hospitalPincode { get { return _hospitalPincode; } set { _hospitalPincode = value; } }
    public string geographicCodeLatitude { get { return _geographicCodeLatitude; } set { _geographicCodeLatitude = value; } }
    public string geographicCodeLongitude { get { return _geographicCodeLongitude; } set { _geographicCodeLongitude = value; } }
    public string hospitalSpecialtyType { get { return _hospitalSpecialtyType; } set { _hospitalSpecialtyType = value; } }
    public string establishmentYear { get { return _establishmentYear; } set { _establishmentYear = value; } }
    public string panCardHolderName { get { return _panCardHolderName; } set { _panCardHolderName = value; } }
    public string legalEntityName { get { return _legalEntityName; } set { _legalEntityName = value; } }
    public string hospitalOwnershipType { get { return _hospitalOwnershipType; } set { _hospitalOwnershipType = value; } }
    public string legalEntityRegistrationNumber { get { return _legalEntityRegistrationNumber; } set { _legalEntityRegistrationNumber = value; } }
    public string legalEntityRegistrationDate { get { return _legalEntityRegistrationDate; } set { _legalEntityRegistrationDate = value; } }
    public string hospitalSubType { get { return _hospitalSubType; } set { _hospitalSubType = value; } }
    public string organisationHeadName { get { return _organisationHeadName; } set { _organisationHeadName = value; } }
    public string idProofType { get { return _idProofType; } set { _idProofType = value; } }
    public string organisationHeadIDProofNumber { get { return _organisationHeadIDProofNumber; } set { _organisationHeadIDProofNumber = value; } }
    public string organisationHeadContactNumber { get { return _organisationHeadContactNumber; } set { _organisationHeadContactNumber = value; } }
    public string organisationHeadFAXNumber { get { return _organisationHeadFAXNumber; } set { _organisationHeadFAXNumber = value; } }
    public string organisationHeadEmailID { get { return _organisationHeadEmailID; } set { _organisationHeadEmailID = value; } }
    public string contactPersonName { get { return _contactPersonName; } set { _contactPersonName = value; } }
    public string contactPersonPhoneNumber { get { return _contactPersonPhoneNumber; } set { _contactPersonPhoneNumber = value; } }
    public string contactPersonEmailID { get { return _contactPersonEmailID; } set { _contactPersonEmailID = value; } }
    public string nameOfAccreditationBoard { get { return _nameOfAccreditationBoard; } set { _nameOfAccreditationBoard = value; } }
    public string validUpto { get { return _validUpto; } set { _validUpto = value; } }
    public string accreditationLevel { get { return _accreditationLevel; } set { _accreditationLevel = value; } }
    public string accreditationIdentificationNumber { get { return _accreditationIdentificationNumber; } set { _accreditationIdentificationNumber = value; } }
    public string delistedFromGovHealthSchemes { get { return _delistedFromGovHealthSchemes; } set { _delistedFromGovHealthSchemes = value; } }
    public string reasonsForDeEmpanelmentFromGovSchemes { get { return _reasonsForDeEmpanelmentFromGovSchemes; } set { _reasonsForDeEmpanelmentFromGovSchemes = value; } }
    public string empanelledWithOtherGovSchemes { get { return _empanelledWithOtherGovSchemes; } set { _empanelledWithOtherGovSchemes = value; } }
    public string cghsRegistrationNumber { get { return _cghsRegistrationNumber; } set { _cghsRegistrationNumber = value; } }
    public string rsbyRegistrationNumber { get { return _rsbyRegistrationNumber; } set { _rsbyRegistrationNumber = value; } }
    public string esicRegistrationNumber { get { return _esicRegistrationNumber; } set { _esicRegistrationNumber = value; } }
    public string otherSchemeRegistrationNumber { get { return _otherSchemeRegistrationNumber; } set { _otherSchemeRegistrationNumber = value; } }
    public string nameOfTheAuthorizedSignatoryToTheHospitalBankAccount { get { return _nameOfTheAuthorizedSignatoryToTheHospitalBankAccount; } set { _nameOfTheAuthorizedSignatoryToTheHospitalBankAccount = value; } }
    public string nameOfTheBankAccountOfHospital { get { return _nameOfTheBankAccountOfHospital; } set { _nameOfTheBankAccountOfHospital = value; } }
    public string hospitalAccountNumber { get { return _hospitalAccountNumber; } set { _hospitalAccountNumber = value; } }
    public string ifscCode { get { return _ifscCode; } set { _ifscCode = value; } }
    public string bankName { get { return _bankName; } set { _bankName = value; } }
    public string branchName { get { return _branchName; } set { _branchName = value; } }
    public string tdsExemption { get { return _tdsExemption; } set { _tdsExemption = value; } }
    public string cancelledCheque { get { return _cancelledCheque; } set { _cancelledCheque = value; } }
    public string buildingPlanApproval { get { return _buildingPlanApproval; } set { _buildingPlanApproval = value; } }
    public string fireDepartmentClearanceCertificate { get { return _fireDepartmentClearanceCertificate; } set { _fireDepartmentClearanceCertificate = value; } }
    public string pollutionControlBoardCertificate { get { return _pollutionControlBoardCertificate; } set { _pollutionControlBoardCertificate = value; } }
    public string liftLicence { get { return _liftLicence; } set { _liftLicence = value; } }
    public string occupancyCertificate { get { return _occupancyCertificate; } set { _occupancyCertificate = value; } }
    public string opiumLicence { get { return _opiumLicence; } set { _opiumLicence = value; } }
    public string hospitalRegistrationCertificate { get { return _hospitalRegistrationCertificate; } set { _hospitalRegistrationCertificate = value; } }
    public string stateMedicalCouncilOrAssociationRegistration { get { return _stateMedicalCouncilOrAssociationRegistration; } set { _stateMedicalCouncilOrAssociationRegistration = value; } }
    public string morphineLicence { get { return _morphineLicence; } set { _morphineLicence = value; } }
    public string pcpntdActRegistration { get { return _pcpntdActRegistration; } set { _pcpntdActRegistration = value; } }
    public string surgicalSpiritLicence { get { return _surgicalSpiritLicence; } set { _surgicalSpiritLicence = value; } }
    public string bioMedicalWasteManagement { get { return _bioMedicalWasteManagement; } set { _bioMedicalWasteManagement = value; } }
    public string aerb { get { return _aerb; } set { _aerb = value; } }
    public string tldBadge { get { return _tldBadge; } set { _tldBadge = value; } }


    #endregion
}