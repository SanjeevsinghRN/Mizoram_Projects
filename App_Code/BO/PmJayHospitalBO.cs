using System;
using System.Collections.Generic;
using System.Data;
using System.Web;

/// <summary>
/// Summary description for TransactionBO
/// </summary>
public class PmJayHospitalBO
{
    public PmJayHospitalBO()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    #region PRIVATE VARIABLE    
    String _stateLgdCode = String.Empty;
    String _districtLgdCode = String.Empty;
    String _hospCode = String.Empty;
    String _hospName = String.Empty;
    String _hospStatus = String.Empty;
    String _hospEmpnlDate = String.Empty;
    String _hospStatusUpdtDate = String.Empty;
    String _hospType = String.Empty;
    String _rohiniNinId = String.Empty;
    String _hospAddressLine1 = String.Empty;
    String _hospBlockUlbCode = String.Empty;
    String _hospVillageCode = String.Empty;
    String _pincode = String.Empty;
    String _hospSpecialityType = String.Empty;
    String _hospEstablishmentYear = String.Empty;
    String _hospSubType = String.Empty;
    String _pancardNo = String.Empty;
    String _pancardHolderName = String.Empty;
    String _hospLegalEntityName = String.Empty;
    String _hospLegalEntityRegNo = String.Empty;
    String _hospLegalEntityRegDate = String.Empty;
    String _hospOwnershipType = String.Empty;
    String _hospHeadName = String.Empty;
    String _hospHeadIdProofNo = String.Empty;
    String _hospHeadContactNo = String.Empty;
    String _hospHeadEmail = String.Empty;
    String _hospSpocName = String.Empty;
    String _hospSpocIdProofNo = String.Empty;
    String _hospSpocContactNo = String.Empty;
    String _hospSpocEmail = String.Empty;
    String _nabhAccrediationNo = String.Empty;
    String _nabhAccrediationValidUpto = String.Empty;
    String _rsbyRegNo = String.Empty;
    String _esicRegNo = String.Empty;
    String _cghsRegNo = String.Empty;
    String _totalBedStrength = String.Empty;
    String _inPatientBeds = String.Empty;
    String _generalWardBeds = String.Empty;

    String _tpaCode = String.Empty;
    String _userId = String.Empty;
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

    public string stateLgdCode
    {
        get { return _stateLgdCode; }
        set { _stateLgdCode = value; }
    }

    public string districtLgdCode
    {
        get { return _districtLgdCode; }
        set { _districtLgdCode = value; }
    }

    public string hospCode
    {
        get { return _hospCode; }
        set { _hospCode = value; }
    }

    public string hospName
    {
        get { return _hospName; }
        set { _hospName = value; }
    }

    public string hospStatus
    {
        get { return _hospStatus; }
        set { _hospStatus = value; }
    }

    public string hospEmpnlDate
    {
        get { return _hospEmpnlDate; }
        set { _hospEmpnlDate = value; }
    }

    public string hospStatusUpdtDate
    {
        get { return _hospStatusUpdtDate; }
        set { _hospStatusUpdtDate = value; }
    }

    public string hospType
    {
        get { return _hospType; }
        set { _hospType = value; }
    }

    public string rohiniNinId
    {
        get { return _rohiniNinId; }
        set { _rohiniNinId = value; }
    }

    public string hospAddressLine1
    {
        get { return _hospAddressLine1; }
        set { _hospAddressLine1 = value; }
    }

    public string hospBlockUlbCode
    {
        get { return _hospBlockUlbCode; }
        set { _hospBlockUlbCode = value; }
    }

    public string hospVillageCode
    {
        get { return _hospVillageCode; }
        set { _hospVillageCode = value; }
    }

    public string pincode
    {
        get { return _pincode; }
        set { _pincode = value; }
    }

    public string hospSpecialityType
    {
        get { return _hospSpecialityType; }
        set { _hospSpecialityType = value; }
    }

    public string hospEstablishmentYear
    {
        get { return _hospEstablishmentYear; }
        set { _hospEstablishmentYear = value; }
    }

    public string hospSubType
    {
        get { return _hospSubType; }
        set { _hospSubType = value; }
    }

    public string pancardNo
    {
        get { return _pancardNo; }
        set { _pancardNo = value; }
    }

    public string pancardHolderName
    {
        get { return _pancardHolderName; }
        set { _pancardHolderName = value; }
    }

    public string hospLegalEntityName
    {
        get { return _hospLegalEntityName; }
        set { _hospLegalEntityName = value; }
    }

    public string hospLegalEntityRegNo
    {
        get { return _hospLegalEntityRegNo; }
        set { _hospLegalEntityRegNo = value; }
    }

    public string hospLegalEntityRegDate
    {
        get { return _hospLegalEntityRegDate; }
        set { _hospLegalEntityRegDate = value; }
    }

    public string hospOwnershipType
    {
        get { return _hospOwnershipType; }
        set { _hospOwnershipType = value; }
    }

    public string hospHeadName
    {
        get { return _hospHeadName; }
        set { _hospHeadName = value; }
    }

    public string hospHeadIdProofNo
    {
        get { return _hospHeadIdProofNo; }
        set { _hospHeadIdProofNo = value; }
    }

    public string hospHeadContactNo
    {
        get { return _hospHeadContactNo; }
        set { _hospHeadContactNo = value; }
    }

    public string hospHeadEmail
    {
        get { return _hospHeadEmail; }
        set { _hospHeadEmail = value; }
    }

    public string hospSpocName
    {
        get { return _hospSpocName; }
        set { _hospSpocName = value; }
    }

    public string hospSpocIdProofNo
    {
        get { return _hospSpocIdProofNo; }
        set { _hospSpocIdProofNo = value; }
    }

    public string hospSpocContactNo
    {
        get { return _hospSpocContactNo; }
        set { _hospSpocContactNo = value; }
    }

    public string hospSpocEmail
    {
        get { return _hospSpocEmail; }
        set { _hospSpocEmail = value; }
    }

    public string nabhAccrediationNo
    {
        get { return _nabhAccrediationNo; }
        set { _nabhAccrediationNo = value; }
    }

    public string nabhAccrediationValidUpto
    {
        get { return _nabhAccrediationValidUpto; }
        set { _nabhAccrediationValidUpto = value; }
    }

    public string rsbyRegNo
    {
        get { return _rsbyRegNo; }
        set { _rsbyRegNo = value; }
    }

    public string esicRegNo
    {
        get { return _esicRegNo; }
        set { _esicRegNo = value; }
    }

    public string cghsRegNo
    {
        get { return _cghsRegNo; }
        set { _cghsRegNo = value; }
    }

    public string totalBedStrength
    {
        get { return _totalBedStrength; }
        set { _totalBedStrength = value; }
    }

    public string inPatientBeds
    {
        get { return _inPatientBeds; }
        set { _inPatientBeds = value; }
    }

    public string generalWardBeds
    {
        get { return _generalWardBeds; }
        set { _generalWardBeds = value; }
    }

    #endregion
}