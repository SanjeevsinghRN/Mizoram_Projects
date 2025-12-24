using System;
using System.Collections.Generic;
using System.Data;
using System.Web;

/// <summary>
/// Summary description for TransactionBO
/// </summary>
public class PmJayHospitalEmpanelBO
{
    public PmJayHospitalEmpanelBO()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    #region PRIVATE VARIABLE    
    String _hospCode = String.Empty;
    String _stateLgdCode = String.Empty;
    String _districtLgdCode = String.Empty;
    String _standardisedArchitecturalDesign = String.Empty;
    String _fireFightingSystem = String.Empty;
    String _bioMedicalWasteManagement = String.Empty;
    String _dutyStaffRoom = String.Empty;
    String _cattleTrapAtEntranceAndExit = String.Empty;
    String _areaOrBed = String.Empty;
    String _backUpElectrcitySupply = String.Empty;
    String _numberofFloors = String.Empty;
    String _liftProvision = String.Empty;
    String _rampProvision = String.Empty;
    String _totalBedStrength = String.Empty;
    String _numberofInPatientBeds = String.Empty;
    String _fullyEquipedOperationTheatre = String.Empty;
    String _opd = String.Empty;
    String _hdu = String.Empty;
    String _generalWard = String.Empty;
    String _existenceOfIcuWithAC = String.Empty;
    String _casualty = String.Empty;
    String _labourRoom = String.Empty;
    String _bloodBank = String.Empty;
    String _cssd = String.Empty;
    String _linenAndLaundry = String.Empty;
    String _stores = String.Empty;
    String _medicalRecordsDepartment = String.Empty;
    String _ambulatoryService = String.Empty;
    String _patientAttendantFacility = String.Empty;
    String _diagnosticCentreRadiologyBasic = String.Empty;
    String _diagnosticCentreRadiologyAdvanced = String.Empty;
    String _diagnosticCentreClinicalLabAndDiagnostics = String.Empty;
    String _ent = String.Empty;
    String _generalMedicine = String.Empty;
    String _ophthalmology = String.Empty;
    String _obstetricsAndGynecology = String.Empty;
    String _chestDiseasesAndRespiratoryMedicine = String.Empty;
    String _radiationOncology = String.Empty;
    String _surgicalOncology = String.Empty;
    String _medicalOncology = String.Empty;
    String _cardiology = String.Empty;
    String _nephrology = String.Empty;
    String _nonatalogy = String.Empty;
    String _neurology = String.Empty;
    String _generalSurgery = String.Empty;
    String _cardioThoracicSurgery = String.Empty;
    String _paediatricSurgery = String.Empty;
    String _genitourinarySurgery = String.Empty;
    String _neuroSurgery = String.Empty;
    String _burnsPlasticReconstructiveSurgery = String.Empty;
    String _dentalSurgery = String.Empty;
    String _polytrauma = String.Empty;
    String _medicalInfrastructure = String.Empty;
    String _itInfrastructure = String.Empty;
    String _operationTheatre = String.Empty;
    String _emergencyOperatingTheatre = String.Empty;
    String _intensiveCareUnit = String.Empty;
    String _medicalRecords = String.Empty;
    String _receptionAndBillingTieup = String.Empty;
    String _laboratoryServicesTieup = String.Empty;
    String _storesTieup = String.Empty;
    String _wardsTieup = String.Empty;
    String _diagnosticCentresRadiologyBasicTieup = String.Empty;
    String _environmentAndSanitationAndWaterSupplyTieup = String.Empty;
    String _sterilisationTieup = String.Empty;
    String _emergencyFirstAidTieup = String.Empty;
    String _dentalClinicTieup = String.Empty;
    String _linenAndLaundryTieup = String.Empty;
    String _physiotherapyTieup = String.Empty;
    String _bloodBankTieup = String.Empty;
    String _patientAttendantFacilityTieup = String.Empty;
    String _dietAndKitchenFacilityTieup = String.Empty;
    String _dietAndKitchenFacility = String.Empty;
    String _pharmacyTieup = String.Empty;
    String _ambulanceServicesTieup = String.Empty;
    String _medicalGasesAndManifoldRoomTieup = String.Empty;
    String _powerBackUpTieup = String.Empty;
    String _airConditionSystemTieup = String.Empty;
    String _basicSignagesTieup = String.Empty;
    String _waitingAreaWithPublicUtilitiesTieup = String.Empty;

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
    public string stateLgdCode { get { return _stateLgdCode; } set { _stateLgdCode = value; } }
    public string districtLgdCode { get { return _districtLgdCode; } set { _districtLgdCode = value; } }
    public string standardisedArchitecturalDesign { get { return _standardisedArchitecturalDesign; } set { _standardisedArchitecturalDesign = value; } }
    public string fireFightingSystem { get { return _fireFightingSystem; } set { _fireFightingSystem = value; } }
    public string bioMedicalWasteManagement { get { return _bioMedicalWasteManagement; } set { _bioMedicalWasteManagement = value; } }
    public string dutyStaffRoom { get { return _dutyStaffRoom; } set { _dutyStaffRoom = value; } }
    public string cattleTrapAtEntranceAndExit { get { return _cattleTrapAtEntranceAndExit; } set { _cattleTrapAtEntranceAndExit = value; } }
    public string areaOrBed { get { return _areaOrBed; } set { _areaOrBed = value; } }
    public string backUpElectrcitySupply { get { return _backUpElectrcitySupply; } set { _backUpElectrcitySupply = value; } }
    public string numberofFloors { get { return _numberofFloors; } set { _numberofFloors = value; } }
    public string liftProvision { get { return _liftProvision; } set { _liftProvision = value; } }
    public string rampProvision { get { return _rampProvision; } set { _rampProvision = value; } }
    public string totalBedStrength { get { return _totalBedStrength; } set { _totalBedStrength = value; } }
    public string numberofInPatientBeds { get { return _numberofInPatientBeds; } set { _numberofInPatientBeds = value; } }
    public string fullyEquipedOperationTheatre { get { return _fullyEquipedOperationTheatre; } set { _fullyEquipedOperationTheatre = value; } }
    public string opd { get { return _opd; } set { _opd = value; } }
    public string hdu { get { return _hdu; } set { _hdu = value; } }
    public string generalWard { get { return _generalWard; } set { _generalWard = value; } }
    public string existenceOfIcuWithAC { get { return _existenceOfIcuWithAC; } set { _existenceOfIcuWithAC = value; } }
    public string casualty { get { return _casualty; } set { _casualty = value; } }
    public string labourRoom { get { return _labourRoom; } set { _labourRoom = value; } }
    public string bloodBank { get { return _bloodBank; } set { _bloodBank = value; } }
    public string cssd { get { return _cssd; } set { _cssd = value; } }
    public string linenAndLaundry { get { return _linenAndLaundry; } set { _linenAndLaundry = value; } }
    public string stores { get { return _stores; } set { _stores = value; } }
    public string medicalRecordsDepartment { get { return _medicalRecordsDepartment; } set { _medicalRecordsDepartment = value; } }
    public string ambulatoryService { get { return _ambulatoryService; } set { _ambulatoryService = value; } }
    public string patientAttendantFacility { get { return _patientAttendantFacility; } set { _patientAttendantFacility = value; } }
    public string diagnosticCentreRadiologyBasic { get { return _diagnosticCentreRadiologyBasic; } set { _diagnosticCentreRadiologyBasic = value; } }
    public string diagnosticCentreRadiologyAdvanced { get { return _diagnosticCentreRadiologyAdvanced; } set { _diagnosticCentreRadiologyAdvanced = value; } }
    public string diagnosticCentreClinicalLabAndDiagnostics { get { return _diagnosticCentreClinicalLabAndDiagnostics; } set { _diagnosticCentreClinicalLabAndDiagnostics = value; } }
    public string ent { get { return _ent; } set { _ent = value; } }
    public string generalMedicine { get { return _generalMedicine; } set { _generalMedicine = value; } }
    public string ophthalmology { get { return _ophthalmology; } set { _ophthalmology = value; } }
    public string obstetricsAndGynecology { get { return _obstetricsAndGynecology; } set { _obstetricsAndGynecology = value; } }
    public string chestDiseasesAndRespiratoryMedicine { get { return _chestDiseasesAndRespiratoryMedicine; } set { _chestDiseasesAndRespiratoryMedicine = value; } }
    public string radiationOncology { get { return _radiationOncology; } set { _radiationOncology = value; } }
    public string surgicalOncology { get { return _surgicalOncology; } set { _surgicalOncology = value; } }
    public string medicalOncology { get { return _medicalOncology; } set { _medicalOncology = value; } }
    public string cardiology { get { return _cardiology; } set { _cardiology = value; } }
    public string nephrology { get { return _nephrology; } set { _nephrology = value; } }
    public string nonatalogy { get { return _nonatalogy; } set { _nonatalogy = value; } }
    public string neurology { get { return _neurology; } set { _neurology = value; } }
    public string generalSurgery { get { return _generalSurgery; } set { _generalSurgery = value; } }
    public string cardioThoracicSurgery { get { return _cardioThoracicSurgery; } set { _cardioThoracicSurgery = value; } }
    public string paediatricSurgery { get { return _paediatricSurgery; } set { _paediatricSurgery = value; } }
    public string genitourinarySurgery { get { return _genitourinarySurgery; } set { _genitourinarySurgery = value; } }
    public string neuroSurgery { get { return _neuroSurgery; } set { _neuroSurgery = value; } }
    public string burnsPlasticReconstructiveSurgery { get { return _burnsPlasticReconstructiveSurgery; } set { _burnsPlasticReconstructiveSurgery = value; } }
    public string dentalSurgery { get { return _dentalSurgery; } set { _dentalSurgery = value; } }
    public string polytrauma { get { return _polytrauma; } set { _polytrauma = value; } }
    public string medicalInfrastructure { get { return _medicalInfrastructure; } set { _medicalInfrastructure = value; } }
    public string itInfrastructure { get { return _itInfrastructure; } set { _itInfrastructure = value; } }
    public string operationTheatre { get { return _operationTheatre; } set { _operationTheatre = value; } }
    public string emergencyOperatingTheatre { get { return _emergencyOperatingTheatre; } set { _emergencyOperatingTheatre = value; } }
    public string intensiveCareUnit { get { return _intensiveCareUnit; } set { _intensiveCareUnit = value; } }
    public string medicalRecords { get { return _medicalRecords; } set { _medicalRecords = value; } }
    public string receptionAndBillingTieup { get { return _receptionAndBillingTieup; } set { _receptionAndBillingTieup = value; } }
    public string laboratoryServicesTieup { get { return _laboratoryServicesTieup; } set { _laboratoryServicesTieup = value; } }
    public string storesTieup { get { return _storesTieup; } set { _storesTieup = value; } }
    public string wardsTieup { get { return _wardsTieup; } set { _wardsTieup = value; } }
    public string diagnosticCentresRadiologyBasicTieup { get { return _diagnosticCentresRadiologyBasicTieup; } set { _diagnosticCentresRadiologyBasicTieup = value; } }
    public string environmentAndSanitationAndWaterSupplyTieup { get { return _environmentAndSanitationAndWaterSupplyTieup; } set { _environmentAndSanitationAndWaterSupplyTieup = value; } }
    public string sterilisationTieup { get { return _sterilisationTieup; } set { _sterilisationTieup = value; } }
    public string emergencyFirstAidTieup { get { return _emergencyFirstAidTieup; } set { _emergencyFirstAidTieup = value; } }
    public string dentalClinicTieup { get { return _dentalClinicTieup; } set { _dentalClinicTieup = value; } }
    public string linenAndLaundryTieup { get { return _linenAndLaundryTieup; } set { _linenAndLaundryTieup = value; } }
    public string physiotherapyTieup { get { return _physiotherapyTieup; } set { _physiotherapyTieup = value; } }
    public string bloodBankTieup { get { return _bloodBankTieup; } set { _bloodBankTieup = value; } }
    public string patientAttendantFacilityTieup { get { return _patientAttendantFacilityTieup; } set { _patientAttendantFacilityTieup = value; } }
    public string dietAndKitchenFacilityTieup { get { return _dietAndKitchenFacilityTieup; } set { _dietAndKitchenFacilityTieup = value; } }
    public string dietAndKitchenFacility { get { return _dietAndKitchenFacility; } set { _dietAndKitchenFacility = value; } }
    public string pharmacyTieup { get { return _pharmacyTieup; } set { _pharmacyTieup = value; } }
    public string ambulanceServicesTieup { get { return _ambulanceServicesTieup; } set { _ambulanceServicesTieup = value; } }
    public string medicalGasesAndManifoldRoomTieup { get { return _medicalGasesAndManifoldRoomTieup; } set { _medicalGasesAndManifoldRoomTieup = value; } }
    public string powerBackUpTieup { get { return _powerBackUpTieup; } set { _powerBackUpTieup = value; } }
    public string airConditionSystemTieup { get { return _airConditionSystemTieup; } set { _airConditionSystemTieup = value; } }
    public string basicSignagesTieup { get { return _basicSignagesTieup; } set { _basicSignagesTieup = value; } }
    public string waitingAreaWithPublicUtilitiesTieup { get { return _waitingAreaWithPublicUtilitiesTieup; } set { _waitingAreaWithPublicUtilitiesTieup = value; } }


    #endregion
}