using System;
using System.Data;
using System.Web.UI.WebControls;


/// <summary>
/// Summary description for PackageBAL
/// </summary>
public class PackageBAL
{
    #region PRIVATE FIELDS
    PackageDAL ObjPackageDAL = new PackageDAL();
    HelperUI objHelperUI = new HelperUI();
    #endregion

    #region CONSTRUCTOR
    public PackageBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PackageRate Update Management
    public DataTable FillPackageProcs(string entitycode)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjPackageDAL.FillPackageProcs(entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public void SaveUpdatePackageRate(PPNClaimResetTrailBO objPPNClaimResetBO, string procedurecode, string NewRate, string TPACODE, string ExistRate)
    {
        try
        {
            ObjPackageDAL.SaveUpdatePackageRate(objPPNClaimResetBO, procedurecode, NewRate, TPACODE, ExistRate);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public double GetPackageProviderCount(string ProcedureCode, string PAYER, string ExistRate)
    {
        double result = 0;
        try
        {
            result = 0;
            result = ObjPackageDAL.GetPackageProviderCount(ProcedureCode, PAYER, ExistRate);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return result;
    }

    public DataTable GetUploadedExcelSheetInfo(string payercode)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjPackageDAL.GetUploadedExcelSheetInfo(payercode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public void InsertExcelTemplate(string excelFileLocation, string PayerCode)
    {
        try
        {
            ObjPackageDAL.InsertExcelTemplate(excelFileLocation, PayerCode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public double GetTemplateAlreadyExist(string PayerCode)
    {
        double result = 0;
        try
        {
            result = 0;
            result = ObjPackageDAL.GetTemplateAlreadyExist(PayerCode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return result;
    }

    public DataTable GetValidatedExcelTemplate(string excelFileLocation)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objHelperUI.GetValidatedExcelTemplate(excelFileLocation);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public void DeleteExistingTemplate(string PayerCode)
    {
        try
        {
            ObjPackageDAL.DeleteExistingTemplate(PayerCode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public double GetPackageAlreadyUpload(string PayerCode, string ProviderCode)
    {
        double result = 0;
        try
        {
            result = 0;
            result = ObjPackageDAL.GetPackageAlreadyUpload(PayerCode, ProviderCode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return result;
    }

    public DataTable GetIsTemplateUpload(string PayerCode)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjPackageDAL.GetIsTemplateUpload(PayerCode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public void InsertPackageData(string excelFileLocation, string payercode, string providercode, string Grade)
    {
        try
        {
            ObjPackageDAL.InsertPackageData(excelFileLocation, payercode, providercode, Grade);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public DataTable ShowProviderInfo(string entitycode)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjPackageDAL.ShowProviderInfo(entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public void RemovePackage(string payer, string provider)
    {
        try
        {
            ObjPackageDAL.RemovePackage(payer, provider);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    public void UpdatePackageGrade(string Grade, string payercode, string providercode)
    {
        try
        {
            ObjPackageDAL.UpdatePackageGrade(Grade, payercode, providercode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public string BulkPackageImport(string entityCode, string hospCode1, string hospCode2)
    {
        string Result = "";
        try
        {
            Result = ObjPackageDAL.BulkPackageImport(entityCode, hospCode1, hospCode2);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return Result;
    }

	//Method Overloading of "BulkPackageImport"
    public string BulkPackageImport(string entityCode, string hospCode1, string hospCode2, string userid)
    {
        string Result = "";
        try
        {
            Result = ObjPackageDAL.BulkPackageImport(entityCode, hospCode1, hospCode2, userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return Result;
    }
    //End
    public void InsertTPAPackageData(string excelFileLocation, string payercode, string providercode)
    {
        try
        {
            ObjPackageDAL.InsertTPAPackageData(excelFileLocation, payercode, providercode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public void UpdateTPAPackageData(string tablename, string columname, string Rate_General, string payercode, string providercode, string Rate_SemiPvt, string Rate_Pvt)
    {
        try
        {
            ObjPackageDAL.UpdateTPAPackageData(tablename, columname, Rate_General, payercode, providercode, Rate_SemiPvt, Rate_Pvt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public DataTable ShowPackageData(string providercode, string PayerCode)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjPackageDAL.ShowPackageData(providercode, PayerCode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public void CreatePackageRateCache(string payercode, string providercode)
    {
        try
        {
            ObjPackageDAL.CreatePackageRateCache(payercode, providercode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public void CreateCategoryPackageRateCache(string payercode, string providercode, string category)
    {
        try
        {
            ObjPackageDAL.CreateCategoryPackageRateCache(payercode, providercode, category);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public void AdvancePackageSearchCache(string payercode)
    {
        try
        {
            ObjPackageDAL.AdvancePackageSearchCache(payercode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public DataTable GetPACKAGERATEDATA(string payercode, string providercode)
    {
        DataTable GetDT = null;
        try
        {
            GetDT = new DataTable();
            GetDT = ObjPackageDAL.GetPACKAGERATEDATA(payercode, providercode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return GetDT;
    }

    public void DeletePAYERPROVIDERPKGMAPPING(string entitycode, string payercode, string payerpkg, string providerpkg)
    {
        try
        {
            ObjPackageDAL.DeletePAYERPROVIDERPKGMAPPING(entitycode, payercode, payerpkg, providerpkg);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public void UpdatePAYERPROVIDERPKGMAPPING(string entitycode, string payercode, string payerpkg, string providerpkg)
    {
        try
        {
            ObjPackageDAL.UpdatePAYERPROVIDERPKGMAPPING(entitycode, payercode, payerpkg, providerpkg);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public DataTable FillPKG(string entitycode, string PAYERCODE)
    {
        DataTable GetDT = null;
        try
        {
            GetDT = new DataTable();
            GetDT = ObjPackageDAL.FillPKG(entitycode, PAYERCODE);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return GetDT;
    }


    public DataTable FillBillPackage(string entityCode, string HidTpaCode, string HidInsCode, string RoomType, string searchStr, int RoomTypeSelected)
    {
        DataTable dt = null;
        try
        {
            dt = ObjPackageDAL.FillBillPackage(entityCode, HidTpaCode, HidInsCode, RoomType, searchStr, RoomTypeSelected);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable CreateUserZonCache()
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjPackageDAL.CreateUserZonCache();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public DataTable FillHospcode(string entitytype, string entitycode, string loc)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjPackageDAL.FillHospcode(entitytype, entitycode, loc);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public DataTable FillPackageData(string pkgtpaId, string entityCode)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjPackageDAL.FillPackageData(pkgtpaId, entityCode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public DataTable FillPackageItemData(string pkgId, string pkgtpaId, string entityCode)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjPackageDAL.FillPackageItemData(pkgId, pkgtpaId, entityCode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public DataTable FillGVPkgTPAPackageData(string pkgtpaId, string entityCode)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjPackageDAL.FillGVPkgTPAPackageData(pkgtpaId, entityCode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public DataTable GetBillPackage(string ENTITYCODE, string Status)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjPackageDAL.GetBillPackage(ENTITYCODE, Status);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public void EnableBillPackage(string status, string EnableRem, string UserID, string pkgtpaId, string entitycode)
    {
        try
        {
            ObjPackageDAL.EnableBillPackage(status, EnableRem, UserID, pkgtpaId, entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public void HCOMM_BILLPACKAGEMANAGE(HospitalBillPackageTPABO HospitalBillPackageBO, string opType, int Count, string histFlag, string itemcode, string itemchg, string HidInsCodeint, int PkgPriority, int EmpStatus, int EmpGrade, int Relation)
    {
        try
        {
            ObjPackageDAL.HCOMM_BILLPACKAGEMANAGE(HospitalBillPackageBO, opType, Count, histFlag, itemcode, itemchg, HidInsCodeint, PkgPriority, EmpStatus, EmpGrade, Relation);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public void UpdatePackageItemCharge(string itemamt, string userrole, string itemid, string pkgtpaId, string entityCode)
    {
        try
        {
            ObjPackageDAL.UpdatePackageItemCharge(itemamt, userrole, itemid, pkgtpaId, entityCode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public DataTable GetPackageItemCharges(string pkgtpaId, string entityCode, string hid)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjPackageDAL.GetPackageItemCharges(pkgtpaId, entityCode, hid);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public DataTable ExistingPkgTPA(HospitalBillPackageTPABO objHospitalBillPackageTPABO, int hidTpaCodeLength, int hidCorporateLength, int HidInsCodeLength, int iRoomType, string Package, int SDateLength, int TDateLength, string HidPkg, string HidTPA, string tpa, string Hidcompcode1, string Hidroomtype, string RoomType, string HidTpaCode, string hidCorporate, string HidFromDate, string HidToDate, string FromDate, string ToDate, string HidInsCode)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjPackageDAL.ExistingPkgTPA(objHospitalBillPackageTPABO, hidTpaCodeLength, hidCorporateLength, HidInsCodeLength, iRoomType, Package, SDateLength, TDateLength, HidPkg, HidTPA, tpa, Hidcompcode1, Hidroomtype, RoomType, HidTpaCode, hidCorporate, HidFromDate, HidToDate, FromDate, ToDate, HidInsCode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public DataTable FillEmployeeGrade(string CORPID)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjPackageDAL.FillEmployeeGrade(CORPID);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public string Hcomm_PackageBulkImport(string PayerID, string CORPID, string ENTRYBY, string ENTITYCODE)
    {
        string Result = "";
        try
        {
            Result = ObjPackageDAL.Hcomm_PackageBulkImport(PayerID, CORPID, ENTRYBY, ENTITYCODE);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return Result;
    }

    public string Hcomm_PackageBulkImportTPA(string SPAYERID, string DPAYERID, string ENTRYBY, string ENTITYCODE)
    {
        string Result = "";
        try
        {
            Result = ObjPackageDAL.Hcomm_PackageBulkImportTPA(SPAYERID, DPAYERID, ENTRYBY, ENTITYCODE);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return Result;
    }

    public DataTable hCommFillBillPackageTPA(string searchStr, bool flag, string entityCode)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjPackageDAL.hCommFillBillPackageTPA(searchStr, flag, entityCode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public string HCOMM_BILLPACKAGE(HCOMM_BILLPACKAGEBO objHCOMM_BILLPACKAGEBO)
    {
        string Result = "";
        try
        {
            Result = ObjPackageDAL.HCOMM_BILLPACKAGE(objHCOMM_BILLPACKAGEBO);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return Result;
    }

    public void HCOMM_BILLPACKAGEITEMMANAGE(Hcomm_BillPackageItemManageBO objBillPackageItemManageBO)
    {
        try
        {
            ObjPackageDAL.HCOMM_BILLPACKAGEITEMMANAGE(objBillPackageItemManageBO);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public void EnableHCOMM_BILLPACKAGE(string Status, string EN_DIS_REM, string EN_DIS_BY, string PACKAGEID, string ENTITYCODE)
    {
        try
        {
            ObjPackageDAL.EnableHCOMM_BILLPACKAGE(Status, EN_DIS_REM, EN_DIS_BY, PACKAGEID, ENTITYCODE);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public void CreateBillPkgNameCache(string entityCode)
    {
        try
        {
            ObjPackageDAL.CreateBillPkgNameCache(entityCode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public DataTable FillPackageData_hComm(string pkgId, string entityCode)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjPackageDAL.FillPackageData_hComm(pkgId, entityCode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable GetWardType(string ENTITYCODE)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjPackageDAL.GetWardType(ENTITYCODE);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable FillPackageItemData_hComm(string pkgId, string entityCode)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjPackageDAL.FillPackageItemData_hComm(pkgId, entityCode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable ExistingPkg_hComm(string ENTITYCODE, string PACKAGENAME)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjPackageDAL.ExistingPkg_hComm(ENTITYCODE, PACKAGENAME);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public void UpdateProviderPackage(string entitycode, string PKGcode, string ICDcode, string pcscode)
    {
        try
        {
            ObjPackageDAL.UpdateProviderPackage(entitycode, PKGcode, ICDcode, pcscode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public void DeletePKGANDICDMAPPING(string entitycode, string PKGcode, string icdcode, string cptcode)
    {
        try
        {
            ObjPackageDAL.DeletePKGANDICDMAPPING(entitycode, PKGcode, icdcode, cptcode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public DataTable FillPKGIC10PCS(string entitycode, string PKGcode)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjPackageDAL.FillPKGIC10PCS(entitycode, PKGcode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public void CreateProviderPackageCache(string entitycode)
    {
        try
        {
            ObjPackageDAL.CreateProviderPackageCache(entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public DataTable GetPPNPACKAGEICDRULES(string entitycode, string city, string gender, string age, string packcode)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjPackageDAL.GetPPNPACKAGEICDRULES(entitycode, city, gender, age, packcode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public void SaveUpdate_PPNPACKAGEICDRULES(PPNPACKAGEICDRULESBO ICDPkgBO, string flag)
    {
        try
        {
            ObjPackageDAL.SaveUpdate_PPNPACKAGEICDRULES(ICDPkgBO, flag);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public ListItem[] GetPackagePriority()
    {
        ListItem[] PackagePriority = new ListItem[3];
        PackagePriority[0] = new ListItem(" Select Package Priority", "0");
        PackagePriority[1] = new ListItem("Planned");
        PackagePriority[2] = new ListItem("Emergency");
        return PackagePriority;
    }

    public ListItem[] GetEmploymentStatus()
    {
        ListItem[] EmploymentStatus = new ListItem[3];
        EmploymentStatus[0] = new ListItem(" Select Employment Status", "0");
        EmploymentStatus[1] = new ListItem("Employee");
        EmploymentStatus[2] = new ListItem("Ex-Employee");
        return EmploymentStatus;
    }

    public void CreateHospAffPayerCache(string entitycode)
    {
        try
        {
            ObjPackageDAL.CreateHospAffPayerCache(entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public DataTable FillSearchDetail(string searchstr, string entitycode)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjPackageDAL.FillSearchDetail(searchstr, entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }
    #endregion

    #region TPAPREAUTH

    public bool Check_PackageRateAvailable(string payercode, string providercode)
    {
        bool result = false;
        try
        {
            result = ObjPackageDAL.Check_PackageRateAvailable(payercode, providercode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return result;
    }
    #endregion

    #region PACKAGE CATEGORY
    public string InsertPackageCategory(string categoryname, string entitycode, string createdby)
    {
        string msg = "";
        try
        {
            msg = ObjPackageDAL.InsertPackageCategory(categoryname, entitycode, createdby);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return msg;
    }

    public DataTable FillPackageCategory(string entitycode)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjPackageDAL.FillPackageCategory(entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }
    public DataTable FillPackageCategoryDayCareProcedure(string entitycode)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjPackageDAL.FillPackageCategoryDayCareProcedure(entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public void UpdatePackageCategoryMaster(string categoryname, string entitycode, string createdby, string categoryId)
    {
        try
        {
            ObjPackageDAL.UpdatePackageCategoryMaster(categoryname, entitycode, createdby, categoryId);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public DataTable FillPackageSpecialityCategory(string entitycode)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjPackageDAL.FillPackageSpecialityCategory(entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }
    public string InsertPackageSpeciality(string specialityname, string entitycode, string createdby)
    {
        string msg = "";
        try
        {
            msg = ObjPackageDAL.InsertPackageSpeciality(specialityname, entitycode, createdby);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return msg;
    }

    public string UpdatePackageSpecialityMaster(string specialityname, string entitycode, string createdby, string subcategoryId)
    {
        string msg = "";
        try
        {
            msg = ObjPackageDAL.UpdatePackageSpecialityMaster(specialityname, entitycode, createdby, subcategoryId);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return msg;
    }

    public void CreateCategoryPackageRateCache(string payercode, string providercode, string category, string speciality)
    {
        try
        {
            ObjPackageDAL.CreateCategoryPackageRateCache(payercode, providercode,category, speciality);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    #endregion

    #region Package Master

    public DataTable FillPayerProviderPackageRatesGrid(string payercode, string providercode, string packagegrade, string procedurename)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjPackageDAL.FillPayerProviderPackageRatesGrid(payercode, providercode, packagegrade, procedurename);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public void SavePayerProviderPackageRatesAff(DataTable dtRates, string payercode, string providercode, string packagegrade, string userid)
    {
        try
        {
            ObjPackageDAL.SavePayerProviderPackageRatesAff(dtRates, payercode, providercode, packagegrade, userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public DataTable FillPayerProviderPackageRatesAffiliation(string payercode, string packagegrade, string providercode)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjPackageDAL.FillPayerProviderPackageRatesAffiliation(payercode, packagegrade, providercode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public void UpdatePayerProviderPackageRate(string PAYERCODE, string PROVIDERCODE, string PROCEDURECODE, string PROVIDER_GRADE, string GRADE_RATES, string userid)
    {
        try
        {
            ObjPackageDAL.UpdatePayerProviderPackageRate(PAYERCODE, PROVIDERCODE, PROCEDURECODE, PROVIDER_GRADE, GRADE_RATES, userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public DataTable FillPackageRatesAuditrial(string PAYERCODE, string PROVIDERCODE, string PROCEDURECODE, string PROVIDER_GRADE)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjPackageDAL.FillPackageRatesAuditrial(PAYERCODE, PROVIDERCODE, PROCEDURECODE, PROVIDER_GRADE);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public DataTable FillPackageRateAuditTrial(string PAYERCODE, string PROVIDERCODE, string PROCEDURECODE)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjPackageDAL.FillPackageRateAuditTrial(PAYERCODE, PROVIDERCODE, PROCEDURECODE);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public void RemovePayerProviderPackage(string payer, string provider, string grade)
    {
        try
        {
            ObjPackageDAL.RemovePayerProviderPackage(payer, provider, grade);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public void FillProviderPackageRates(string payer, string provider, string grade)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            //dt = ObjPackageDAL.FillProviderPackageRates(payer, provider, grade);
            ObjPackageDAL.FillProviderPackageRates(payer, provider, grade);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        //return dt;
    }

    public string GetProviderPackageGrade(string payercode, string providercode)
    {
        string str = "";
        try
        {
            str = ObjPackageDAL.GetProviderPackageGrade(payercode, providercode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return str;
    }

    public void CreateCategoryPackageRateCache_New(string payercode, string providercode, string packagegrade)
    {
        DataTable dt = null;
        try
        {
            //dt = new DataTable();
            ObjPackageDAL.CreateCategoryPackageRateCache_New(payercode, providercode, packagegrade);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        //return dt;
    }

    public DataTable FillSpeciality(string entitycode)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjPackageDAL.FillSpeciality(entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public void SavePayerProviderCategory(DataTable categorydt, string payercode, string providercode, string grade)
    {
        try
        {
            ObjPackageDAL.SavePayerProviderCategory(categorydt, payercode, providercode, grade);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public DataTable FillPayerPackageCategory(string payercode, string providercode, string packagegrade)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjPackageDAL.FillPayerPackageCategory(payercode, providercode, packagegrade);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public string isExistingProviderGrade(string PAYERCODE, string PROVIDERCODE)
    {
        string grade;
        try
        {
            grade=ObjPackageDAL.isExistingProviderGrade(PAYERCODE, PROVIDERCODE);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return grade;
    }

    public void ProviderGradeChange(string userid, string PAYERCODE, string PROVIDERCODE, string PROVIDER_GRADE_TO)
    {
        try
        {
            ObjPackageDAL.ProviderGradeChange(userid, PAYERCODE, PROVIDERCODE, PROVIDER_GRADE_TO);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    #endregion
}
