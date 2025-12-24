using System;
using System.Data;
using System.Web;

/// <summary>
/// Summary description for HospitalEmpanelmentBAL
/// </summary>
public class HospitalEmpanelmentBAL
{
    #region PRIVATE FIELDS
    HospitalEmpanelmentDAL objHospitalEmpanelmentDAL = null;
    ManageAffDAL objManageAffDAL = null;
    #endregion

    #region CONSTRUCTOR 
    public HospitalEmpanelmentBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region Public Methods
    public bool validHospilatEmpData(string Reffno, string Hid)
    {
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        bool rowexist = false;
        try
        {
            rowexist = objHospitalEmpanelmentDAL.validHospilatEmpData(Reffno, Hid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHospitalEmpanelmentDAL = null;
        }
        return rowexist;
    }

    #region Hospital Empanelment Request

    public DataTable FillEmpanelmentGrid(string city, string District, string Speciality, string HospType, string SerachQuries, string entitycode, string condition1, string userRole, string btntype)
    {
        DataTable dt = null;
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        try
        {
            dt = new DataTable();
            dt = objHospitalEmpanelmentDAL.FillEmpanelmentGrid(city, District, Speciality, HospType, SerachQuries, entitycode, condition1, userRole, btntype);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objHospitalEmpanelmentDAL != null)
            {
                objHospitalEmpanelmentDAL=null;
            }
        }
        return dt;
    }

    public string[] InsertHospitalEmpanelmentDemographic(HospitalEmpanelmentDataBO objHospitalEmpanelmentDataBO)
    {
        string[] strValue = new string[2];
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        try
        {
            strValue = objHospitalEmpanelmentDAL.InsertHospitalEmpanelmentDemographic(objHospitalEmpanelmentDataBO);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return strValue;
    }

    public void InsertHospitalEmpanelEmployee(DataTable dtEmp, string refno, string hid)
    {
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        try
        {
            objHospitalEmpanelmentDAL.InsertHospitalEmpanelEmployee(dtEmp, refno, hid);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }
    
    #endregion

    #region Medical Care Establishment Registration Details

   public DataTable SelectAccreditationsCertifications(string strRefno, string strHid,string entitytype,string entitycode)
    {
        DataTable dtTable = null;
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        try
        {
            dtTable = new DataTable();
            dtTable = objHospitalEmpanelmentDAL.SelectAccreditationsCertifications(strRefno, strHid, entitytype,entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dtTable;
    }


    public void InsertMedicalCareEstablishmentRegistrationDetails(HospitalEmpanelmentDataBO objHospitalEmpanelmentDataBO, DataTable dtTable)
    {
        try
        {
            objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
            objHospitalEmpanelmentDAL.InsertMedicalCareEstablishmentRegistrationDetails(objHospitalEmpanelmentDataBO, dtTable);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }

    }

    #endregion

    #region Provider Functionaries/Users Details
   public DataTable SelectProviderFunctionaries(String strRefno, String strHid, string entitytype, string entitycode)
    {
        DataTable dtTable = null;
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        try
        {
            dtTable = new DataTable();
            dtTable = objHospitalEmpanelmentDAL.SelectProviderFunctionaries(strRefno, strHid, entitytype,entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dtTable;
    }


    public void InsertProviderFunctionaries(DataTable dtTable, string REFNO, string HID)
    {
        try
        {
            objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
            objHospitalEmpanelmentDAL.InsertProviderFunctionaries(dtTable, REFNO, HID);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
       
    }

    #endregion

    #region General Infrastructure
    public DataTable SelectCriticalFacilities(String strRefno, String strHid,string entitytype, string entitycode)
    {
        DataTable dtTable = null;
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        try
        {
            dtTable = new DataTable();
            dtTable = objHospitalEmpanelmentDAL.SelectCriticalFacilities(strRefno, strHid, entitytype,entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dtTable;
    }

    public DataTable SelectEquipmentDetails(String strRefno, String strHid, string entitytype, string entitycode)
    {
        DataTable dtTable = null;
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        try
        {
            dtTable = new DataTable();
            dtTable = objHospitalEmpanelmentDAL.SelectEquipmentDetails(strRefno, strHid, entitytype, entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dtTable;
    }

    public DataTable SelectCategoriesWiseBedInfrastructure(string REFNO, string HID, string entitytype,string entitycode)
    {
        DataTable dtTable = null;
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        try
        {
            dtTable = new DataTable();
            dtTable = objHospitalEmpanelmentDAL.SelectCategoriesWiseBedInfrastructure(REFNO, HID, entitytype, entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dtTable;
    }


    public void InsertGeneralInfrastructure(DataTable dtCategories, DataTable dtCritical, DataTable dtEquipment, DataTable dtDesign, HospitalEmpanelmentDataBO objHospitalEmpanelmentDataBO)
    {
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        try
        {
            objHospitalEmpanelmentDAL.InsertGeneralInfrastructure(dtCategories, dtCritical, dtEquipment, dtDesign, objHospitalEmpanelmentDataBO);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }
    #endregion

    #region StaffInfo
    public void InsertUpdateHospitalStaffInfo(HospEmpanelOtherStaffDetailsBO objEmpStaffDetailBO, string Flag)
    {
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        try
        {
            objHospitalEmpanelmentDAL.InsertUpdateHospitalStaffInfo(objEmpStaffDetailBO, Flag);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHospitalEmpanelmentDAL = null;
        }
    }

    public DataTable FillEmpStaffInfoGrid(string Reffno, string Hid)
    {
        DataTable dt = null;
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        try
        {
            dt = new DataTable();
            dt = objHospitalEmpanelmentDAL.FillEmpStaffInfoGrid(Reffno, Hid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHospitalEmpanelmentDAL = null;
        }
        return dt;
    }

    public void DeleteStaffInfo(long STAFFID)
    {
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        try
        {
            objHospitalEmpanelmentDAL.DeleteStaffInfo(STAFFID);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHospitalEmpanelmentDAL = null;
        }
    }
    #endregion

    #region SpecialistInfo

    public void InsertUpdateHospitalSpecialistInfo(DataTable dtCriteria, DataTable dtProc, DataTable dtUnit, DataTable dtICU, HospEmpanelSpecialistsDetailBO objEmpanelSpecialistsDetailBO, string Flag)
    {
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        try
        {
            objHospitalEmpanelmentDAL.InsertUpdateHospitalSpecialistInfo(dtCriteria, dtProc, dtUnit, dtICU, objEmpanelSpecialistsDetailBO, Flag);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHospitalEmpanelmentDAL = null;
        }
    }

    public DataTable FillEmpSpecialistInfoGrid(string Reffno,string Hid)
    {
        DataTable dt = null;
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        try
        {
            dt = new DataTable();
            dt = objHospitalEmpanelmentDAL.FillEmpSpecialistInfoGrid(Reffno, Hid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHospitalEmpanelmentDAL = null;
        }
        return dt;
    }

    public void DeleteSpecialistInfo(int SpecialistID)
    {
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        try
        {
            objHospitalEmpanelmentDAL.DeleteSpecialistInfo(SpecialistID);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHospitalEmpanelmentDAL = null;
        }
    }

    public void DeleteSpecialistCriteria(string refno, string hid, string specialityId)
    {
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        try
        {
            objHospitalEmpanelmentDAL.DeleteSpecialistCriteria(refno, hid, specialityId);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHospitalEmpanelmentDAL = null;
        }
    }

    public void DeleteSpecialistProcedure(string refno, string hid, string specialityId)
    {
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        try
        {
            objHospitalEmpanelmentDAL.DeleteSpecialistProcedure(refno, hid, specialityId);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHospitalEmpanelmentDAL = null;
        }
    }

    public void DeleteSpecialistUnit(string refno, string hid, string specialityId)
    {
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        try
        {
            objHospitalEmpanelmentDAL.DeleteSpecialistUnit(refno, hid, specialityId);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHospitalEmpanelmentDAL = null;
        }
    }

    public void DeleteSpecialistICU(string refno, string hid, string specialityId)
    {
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        try
        {
            objHospitalEmpanelmentDAL.DeleteSpecialistICU(refno, hid, specialityId);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHospitalEmpanelmentDAL = null;
        }
    }
    #endregion

    #region PanTanDetail
    public void InsertUpdatePanTanDetail(HospitalEmpanelmentDataBO objHospitalEmpanelmentDataBO)
    {
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        try
        {
            objHospitalEmpanelmentDAL.InsertUpdatePanTanDetail(objHospitalEmpanelmentDataBO);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHospitalEmpanelmentDAL = null;
        }
    }

    public DataTable FillPanTaxDetailInfo(string Reffno, string Hid)
    {
        DataTable dt = null;
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        try
        {
            dt = new DataTable();
            dt = objHospitalEmpanelmentDAL.FillPanTaxDetailInfo(Reffno, Hid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHospitalEmpanelmentDAL = null;
        }
        return dt;
    }

    #endregion

    #region BankDetail
    public void InsertUpdateBankDetail(HospitalEmpanelmentDataBO objHospitalEmpanelmentDataBO)
    {
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        try
        {
            objHospitalEmpanelmentDAL.InsertUpdateBankDetail(objHospitalEmpanelmentDataBO);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHospitalEmpanelmentDAL = null;
        }
    }
    #endregion

    #region History
     public void displayhistoryGV(string Reffno)
    {
        DataTable dt = null;
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        try
        {
            dt = new DataTable();
            dt = objHospitalEmpanelmentDAL.displayhistoryGV(Reffno);
            string cachkey = "EmpanelRequesthistory_" + Reffno ;
            HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            objHospitalEmpanelmentDAL = null;
        }
        //return dt;
    }

    public void displayAccreditationhistoryGV(string Reffno, string Hid,string entitytype,string entitycode)
    {
        DataTable dt = null;
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        try
        {
            dt = new DataTable();
            dt = objHospitalEmpanelmentDAL.displayAccreditationhistoryGV(Reffno, Hid, entitytype, entitycode);
            string cachkey = "EmpanelAccreditationhistory_" + Reffno + "_" + Hid;
            HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            objHospitalEmpanelmentDAL = null;
        }
        // return dt;
    }

    public string GetMaxHid(string reffno)
    {
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        string MaxHid = "";
        try
        {
            MaxHid = objHospitalEmpanelmentDAL.GetMaxHid(reffno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHospitalEmpanelmentDAL = null;
        }
        return MaxHid;
    }

    public DataTable DisplayRequestTextFields(string Reffno, string Hid)
    {
        DataTable dt = null;
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        try
        {
            dt = new DataTable();
            dt = objHospitalEmpanelmentDAL.DisplayRequestTextFields(Reffno, Hid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHospitalEmpanelmentDAL = null;
        }
        return dt;
    }

    public void DisplayFunctionaryGV(string Reffno, string Hid, string entitytype, string entitycode)
    {
        DataTable dt = null;
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        try
        {
            dt = new DataTable();
            dt = objHospitalEmpanelmentDAL.DisplayFunctionaryGV(Reffno, Hid, entitytype, entitycode);
            string cachkey = "EmpanelFunctionary_" + Reffno + "_" + Hid;
            HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            objHospitalEmpanelmentDAL = null;
        }
        // return dt;
    }

    public void DisplaySpecialityInfraDetailsGV(string Reffno, string Hid)
    {
        DataTable dt = null;
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        try
        {
            dt = new DataTable();
            dt = objHospitalEmpanelmentDAL.DisplaySpecialityInfraDetailsGV(Reffno, Hid);
            string cachkey = "EmpanelSpecialityInfraDetails_" + Reffno + "_" + Hid;
            HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            objHospitalEmpanelmentDAL = null;
        }
        // return dt;
    }

    public void DisplaycategoryBedInfraDetailsGV(string Reffno, string Hid, string entitytype, string entitycode)
    {
        DataTable dt = null;
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        try
        {
            dt = new DataTable();
            dt = objHospitalEmpanelmentDAL.DisplaycategoryBedInfraDetailsGV(Reffno, Hid, entitytype, entitycode);
            string cachkey = "EmpanelcategoryBedInfraDetails_" + Reffno + "_" + Hid;
            HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            objHospitalEmpanelmentDAL = null;
        }
        //return dt;
    }

    public void DisplayCriticalFacilitiesDetailsGV(string Reffno, string Hid, string entitytype, string entitycode)
    {
        DataTable dt = null;
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        try
        {
            dt = new DataTable();
            dt = objHospitalEmpanelmentDAL.DisplayCriticalFacilitiesDetailsGV(Reffno, Hid, entitytype, entitycode);
            string cachkey = "EmpanelCriticalFacilities_" + Reffno + "_" + Hid;
            HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            objHospitalEmpanelmentDAL = null;
        }
        //return dt;
    }

    public void DisplayEquipmentDetailsGV(string Reffno, string Hid, string entitytype, string entitycode)
    {
        DataTable dt = null;
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        try
        {
            dt = new DataTable();
            dt = objHospitalEmpanelmentDAL.DisplayEquipmentDetailsGV(Reffno, Hid, entitytype, entitycode);
            string cachkey = "EmpanelEquipmentDetails_" + Reffno + "_" + Hid;
            HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            objHospitalEmpanelmentDAL = null;
        }
        // return dt;
    }

    public void DisplaySpecialityPerformanceGV(string Reffno, string Hid)
    {
        DataTable dt = null;
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        try
        {
            dt = new DataTable();
            dt = objHospitalEmpanelmentDAL.DisplaySpecialityPerformanceGV(Reffno, Hid);
            string cachkey = "EmpanelSpecialityPerformance_" + Reffno + "_" + Hid;
            HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            objHospitalEmpanelmentDAL = null;
        }
        //return dt;
    }

    public string GetHidwithdraft(string reffno)
    {
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        string MaxHid = "";
        try
        {
            MaxHid = objHospitalEmpanelmentDAL.GetHidwithdraft(reffno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHospitalEmpanelmentDAL = null;
        }
        return MaxHid;
    }

    public void InsertRehabdetails(DataTable dtHospEmp, string refno, string hid, string PDF1, string PDF2, string PDF3, string PDF4, string PDF5, string PDF6, string PDF7, string PDF8)
    {
        DataTable dt = new DataTable();
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        try
        {
            //dt = objHospitalEmpanelmentDAL.InsertRehabdetails(dtHospEmp, dt1HospEmp, dt2HospEmp, dt3HospEmp, refno, hid);
            objHospitalEmpanelmentDAL.InsertRehabdetails(dtHospEmp, refno, hid, PDF1, PDF2, PDF3, PDF4, PDF5, PDF6, PDF7, PDF8);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objHospitalEmpanelmentDAL != null)
            {
                objHospitalEmpanelmentDAL = null;
            }
        }
        //return dt;
    }

    public void InsertRehabdetails1(DataTable dt1HospEmp, string refno, string hid)
    {
        DataTable dt = new DataTable();
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        try
        {
            //dt = objHospitalEmpanelmentDAL.InsertRehabdetails(dtHospEmp, dt1HospEmp, dt2HospEmp, dt3HospEmp, refno, hid);
            objHospitalEmpanelmentDAL.InsertRehabdetails1(dt1HospEmp, refno, hid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objHospitalEmpanelmentDAL != null)
            {
                objHospitalEmpanelmentDAL = null;
            }
        }
        //return dt;
    }

    public void InsertRehabdetails2(DataTable dt2HospEmp, string refno, string hid)
    {
        DataTable dt = new DataTable();
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        try
        {
            //dt = objHospitalEmpanelmentDAL.InsertRehabdetails(dtHospEmp, dt1HospEmp, dt2HospEmp, dt3HospEmp, refno, hid);
            objHospitalEmpanelmentDAL.InsertRehabdetails2(dt2HospEmp, refno, hid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objHospitalEmpanelmentDAL != null)
            {
                objHospitalEmpanelmentDAL = null;
            }
        }
        //return dt;
    }

    public void InsertRehabdetails3(DataTable dt3HospEmp, string refno, string hid)
    {
        DataTable dt = new DataTable();
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        try
        {
            //dt = objHospitalEmpanelmentDAL.InsertRehabdetails(dtHospEmp, dt1HospEmp, dt2HospEmp, dt3HospEmp, refno, hid);
            objHospitalEmpanelmentDAL.InsertRehabdetails3(dt3HospEmp, refno, hid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objHospitalEmpanelmentDAL != null)
            {
                objHospitalEmpanelmentDAL = null;
            }
        }
        //return dt;
    }
    
    public void DisplaySpecialistsDetailsGV(string Reffno, string Hid)
    {
        DataTable dt = null;
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        try
        {
            dt = new DataTable();
            dt = objHospitalEmpanelmentDAL.DisplaySpecialistsDetailsGVs(Reffno, Hid);
            string cachkey = "EmpanelSpecialistsDetails_" + Reffno + "_" + Hid;
            HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            objHospitalEmpanelmentDAL = null;
        }
        // return dt;
    }

    public void DisplayOtherStaffDetailsGV(string Reffno, string Hid)
    {
        DataTable dt = null;
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        try
        {
            dt = new DataTable();
            dt = objHospitalEmpanelmentDAL.DisplayOtherStaffDetailsGV(Reffno, Hid);
            string cachkey = "EmpanelOtherStaffDetails_" + Reffno + "_" + Hid;
            HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            objHospitalEmpanelmentDAL = null;
        }
        // return dt;
    }

    public void UpdateSplInfDetailsPayerApprove(string StrChk, string ReffNo, string strHid)
    {
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        try
        {
            objHospitalEmpanelmentDAL.UpdateSplInfDetailsPayerApprove(StrChk, ReffNo, strHid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHospitalEmpanelmentDAL = null;
        }
    }

    public void UpdateSplInfDetailsValidatorValidated(string StrChk, string ReffNo, string strHid)
    {
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        try
        {
            objHospitalEmpanelmentDAL.UpdateSplInfDetailsValidatorValidated(StrChk, ReffNo, strHid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHospitalEmpanelmentDAL = null;
        }
    }

    public void UpdateCatagVBedDetailsPayerApprove(string StrChk, string ReffNo, string strHid)
    {
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        try
        {
            objHospitalEmpanelmentDAL.UpdateCatagVBedDetailsPayerApprove(StrChk, ReffNo, strHid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHospitalEmpanelmentDAL = null;
        }
    }

    public void UpdateCatagVBedDetailsValidatorValidated(string StrChk, string ReffNo, string strHid)
    {
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        try
        {
            objHospitalEmpanelmentDAL.UpdateCatagVBedDetailsValidatorValidated(StrChk, ReffNo, strHid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHospitalEmpanelmentDAL = null;
        }
    }

    public DataTable GetValidationType(string Reffno, string Hid, string entitytype,string entitycode)
    {
        DataTable dt = null;
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        try
        {
            dt = new DataTable();
            dt = objHospitalEmpanelmentDAL.GetValidationType(Reffno, Hid, entitytype,entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHospitalEmpanelmentDAL = null;
        }
        return dt;
    }

    public DataTable GetAuthorizationType(string Reffno, string Hid, string entitytype,string entitycode)
    {
        DataTable dt = null;
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        try
        {
            dt = new DataTable();
            dt = objHospitalEmpanelmentDAL.GetAuthorizationType(Reffno, Hid, entitytype,entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHospitalEmpanelmentDAL = null;
        }
        return dt;
    }

   public DataTable GetSpecialityList(string Reffno, string Hid)
    {
        DataTable dt = null;
        string SplList = "";
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        try
        {
            dt = new DataTable();
            dt = objHospitalEmpanelmentDAL.GetSpecialityList(Reffno, Hid);
            //if (dt.Rows.Count > 0)
            //{
            //    foreach(DataRow dr in dt.Rows)
            //    {
            //        SplList += dr["SPECIALITY"].ToString() + "<BR/>"; 
            //    }
            //}
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            //if (dt != null)
            //{
            //    dt.Dispose();
            //}
            objHospitalEmpanelmentDAL = null;
        }
        return dt;
    }
    public void ValidateHospitalEmpRequest(DataTable dtTable, string ReffNo, string strHid, string Status, string Remark, string UpdatedBy)
    {
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        try
        {
            objHospitalEmpanelmentDAL.ValidateHospitalEmpRequest(dtTable, ReffNo, strHid, Status, Remark, UpdatedBy);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHospitalEmpanelmentDAL = null;
        }
    }

    public void ApproverHospitalEmpRequest(DataTable dtTable, string ReffNo, string strHid, string Status, string Remark, string UpdatedBy, string FileName)
    {
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        try
        {
            objHospitalEmpanelmentDAL.ApproverHospitalEmpRequest(dtTable, ReffNo, strHid, Status, Remark, UpdatedBy, FileName);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objHospitalEmpanelmentDAL = null;
        }
    }
    #endregion


    #region Provider Speciality wise Infrastructure Details
    public void ProviderSpecialityDetails(DataTable dtTable, string ReffNo, string strHid)
    {
        try
        {
            objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
            objHospitalEmpanelmentDAL.ProviderSpecialityDetails(dtTable, ReffNo, strHid);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objHospitalEmpanelmentDAL = null;
        }
    }

    public DataTable SelectSpeciality(string refno, string hid)
    {
        DataTable dtTable = null;
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        try
        {
            dtTable = new DataTable();
            dtTable = objHospitalEmpanelmentDAL.SelectSpeciality(refno, hid);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objHospitalEmpanelmentDAL = null;
        }
        return dtTable;
    }

    public DataTable SelectMedicalSpeciality()
    {
        DataTable dtTable = null;
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        try
        {
            dtTable = new DataTable();
            dtTable = objHospitalEmpanelmentDAL.SelectMedicalSpeciality();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objHospitalEmpanelmentDAL = null;
        }
        return dtTable;
    }

    public DataTable SelectMedicalSpeciality(string entityType)
    {
        DataTable dtTable = null;
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        try
        {
            dtTable = new DataTable();
            dtTable = objHospitalEmpanelmentDAL.SelectMedicalSpeciality(entityType);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            objHospitalEmpanelmentDAL = null;
        }
        return dtTable;
    }
    #endregion

    public DataTable ProviderPastPerformanceSpeciality(string refno, string hid)
    {
        DataTable dtTable = null;
        try
        {
            dtTable = new DataTable();
            objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
            dtTable = objHospitalEmpanelmentDAL.ProviderPastPerformanceSpeciality(refno, hid);
        }
        catch (Exception Ex)
        {
            throw Ex; 
        }
        return dtTable;


    }

    public void InsertProviderPastPerformance(DataTable dtTable, HospitalEmpanelmentDataBO objHospitalEmpanelmentDataBO)
    {
        try
        {
            objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
            objHospitalEmpanelmentDAL.InsertProviderPastPerformance(dtTable, objHospitalEmpanelmentDataBO);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }


    public void InsertEmpanalmentRequest(HospitalEmpanelmentDataBO objHospitalEmpanelmentDataBO)
    {
        try
        {
            objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
            objHospitalEmpanelmentDAL.InsertEmpanalmentRequest(objHospitalEmpanelmentDataBO);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    #region Search EmpanelmentRequest

    public DataTable SearchEmpanelmentdata(string refno, string CEOMobile, string CEOEmail, string EntityPANNo, string EntityREGNo)
    {
        DataTable dtTable = null;
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        try
        {
            dtTable = new DataTable();
            dtTable = objHospitalEmpanelmentDAL.SearchEmpanelmentdata(refno, CEOMobile, CEOEmail, EntityPANNo, EntityREGNo);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dtTable;
    }

    #endregion

    //public void GetStatus(string UserRole)
    //{
    //    objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
    //    DataTable dt = null;
    //    try
    //    {
    //        dt = new DataTable();
    //        dt = objHospitalEmpanelmentDAL.GetStatus(UserRole);
    //        string cachkey = "EmpnalStatus_" + UserRole;
    //        HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
    //    }
    //    catch (Exception ex)
    //    {
    //        throw ex;
    //    }
    //    finally
    //    {
    //        if (dt != null)
    //        {
    //            dt.Dispose();
    //        }
    //        objHospitalEmpanelmentDAL = null;
    //    }
    //}


    public void CreateNewHistoryId(HospitalEmpanelmentDataBO objHospitalEmpanelmentDataBO, DataTable dtMedical, DataTable dtProvider, DataTable dtInfrastructure, DataTable dtCategories, DataTable dtCritical, DataTable dtEquipment, DataTable dtPastPerfo, DataTable dtSpecialists, DataTable dtOtStaff)
    {
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        try
        {
            objHospitalEmpanelmentDAL.CreateNewHistoryId(objHospitalEmpanelmentDataBO, dtMedical, dtProvider, dtInfrastructure, dtCategories, dtCritical, dtEquipment, dtPastPerfo, dtSpecialists, dtOtStaff);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public DataTable GetEmpanelmentData(String strRefId, String strHid)
    {
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objHospitalEmpanelmentDAL.GetEmpanelmentData(strRefId, strHid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public void GetCurrentStatus(String strRefId, string strHid)
    {
        string strCurStatus = string.Empty;
         objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        try
        {
            strCurStatus =objHospitalEmpanelmentDAL.GetCurrentStatus(strRefId, strHid);
            string cachkey = "EmpanelProviderStatus_" + strRefId + "_" + strHid;
            HttpRuntime.Cache.Insert(cachkey, strCurStatus, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    #region Provider Letters
    public DataTable getEmpanelmentProviderInfo(string refno, string historyid)
    {
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objHospitalEmpanelmentDAL.getEmpanelmentProviderInfo(refno, historyid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable ApprovedSpeciality(string refno, string hid)
    {
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objHospitalEmpanelmentDAL.ApprovedSpeciality(refno, hid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }
    public string GetPayerResponse(string refno, string historyId)
    {
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        string tparesponse = "";
        try
        {
            tparesponse = objHospitalEmpanelmentDAL.GetPayerResponse(refno, historyId);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return tparesponse;
    }

    public DataTable GetUserInfo(string userid)
    {
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objHospitalEmpanelmentDAL.GetUserInfo(userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public string getEntityName(string EntityCode)
    {
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        string entityname = "";
        try
        {
            entityname = objHospitalEmpanelmentDAL.getEntityName(EntityCode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return entityname;
    
    }
    #endregion

    public void NewVirtualEntityCreationEmpanalment(string refno, string entity_type, string createdby)
    {
        try
        {
            objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
            objHospitalEmpanelmentDAL.NewVirtualEntityCreationEmpanalment(refno, entity_type, createdby);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }

    }

    public DataTable GetAllPayerEmpanalmentStatus(String strRefId)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
            dt = objHospitalEmpanelmentDAL.GetAllPayerEmpanalmentStatus(strRefId);
            
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public void CreateNewEntityEmpanalment(string Refno, string hid, string createdBy)
    {
        try
        {
            objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
            objHospitalEmpanelmentDAL.CreateNewEntityEmpanalment(Refno, hid, createdBy);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public bool GetAutoAffiliation(string entitycode)
    {
        Boolean IsAutoAffliation;
        try
        {
            objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
            IsAutoAffliation = objHospitalEmpanelmentDAL.GetAutoAffiliation(entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return IsAutoAffliation;
    }

    public void InsertAutoEntityMaster(string entitycode, int isauto, string createdby)
    {
        try
        {
            objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
            objHospitalEmpanelmentDAL.InsertAutoEntityMaster(entitycode,isauto,createdby);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public void InsertEmpanelmentEntityAffiliation(string hospcode, string tpacode, string entitytype,string refno)
    {
        
        try
        {
            
            DataTable dt = new DataTable();
            objManageAffDAL = new ManageAffDAL();
            //GetEntityNames()
            objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
            objHospitalEmpanelmentDAL.InsertEmpanelmentEntityAffiliation(hospcode, tpacode, entitytype, refno);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public DataTable SelectPayerProviderCode(string refno)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
            dt = objHospitalEmpanelmentDAL.SelectPayerProviderCode(refno);

        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public void Create_NewEntityWithLogin(string refno, PowerEntityViewBO BO )
    {
        try
        {
            objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
            objHospitalEmpanelmentDAL.Create_NewEntityWithLogin(refno, BO);

        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public void UnAffiliateEntity(string hospcode, string tpacode, string REFNO,string entitytype)
    {
        try
        {
            objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
            objHospitalEmpanelmentDAL.UnAffiliateEntity(hospcode, tpacode, REFNO,entitytype);

        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public Boolean EntityAffiliationAvailability(string hospcode, string tpacode)
    {
        Boolean availability;
         try
        {
            objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
            availability = objHospitalEmpanelmentDAL.EntityAffiliationAvailability(hospcode,tpacode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return availability;
    }

    #region HealthCamp
    public void GetPayerHealthScheme(string entitycode)
    {
        DataTable EntityDT = null;
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        try
        {
            EntityDT = new DataTable();
            EntityDT = objHospitalEmpanelmentDAL.GetPayerHealthScheme(entitycode);
            string cachekey = "HCPayerHealthScheme_" + entitycode;
            if (EntityDT.Rows.Count > 0)
            {
                HttpRuntime.Cache.Insert(cachekey, EntityDT, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            }
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            objHospitalEmpanelmentDAL = null;
        }

    }
    #endregion

    public bool CheckAvailabePayerCode(string entitycode)
    {
        bool availability=false;
        try
        {
            objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
            availability = objHospitalEmpanelmentDAL.CheckAvailabePayerCode(entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return availability;
    }
    public void InsertAuthorizedApplicantInfo(HospitalEmpanelmentDataBO objHospitalEmpanelmentDataBO)
    {
        try
        {
            objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
            objHospitalEmpanelmentDAL.InsertAuthorizedApplicantInfo(objHospitalEmpanelmentDataBO);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public bool CheckAvailabeEmpanelment(HospitalEmpanelmentDataBO objHospitalEmpanelmentDataBO, string qry)
    {

        bool availability = false;
        try
        {
            objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
            availability = objHospitalEmpanelmentDAL.CheckAvailabeEmpanelment(objHospitalEmpanelmentDataBO,qry);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return availability;
    }

    public DataTable SelectPayerProviderCode1(string refno)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
            dt = objHospitalEmpanelmentDAL.SelectPayerProviderCode1(refno);

        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

    public DataTable SelectProviderInfo(string refno, string Hid)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
            dt = objHospitalEmpanelmentDAL.SelectProviderInfo(refno, Hid);

        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dt;
    }

     #region EMPANELMENTMIS
    public DataSet FillEmpanelmentMISExcel(string entitycode)
    {
        DataSet ds = null;
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        try
        {
            ds = new DataSet();
            ds = objHospitalEmpanelmentDAL.FillEmpanelmentMISExcel(entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objHospitalEmpanelmentDAL != null)
            {
                objHospitalEmpanelmentDAL=null;
            }
        }
        return ds;
    }
     #endregion

    public DataTable getSpecialityDetail(string refNo, string hid, string SPECIALITYID)
    {
        DataTable dtTable = null;
        try
        {
            dtTable = new DataTable();
            objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
            dtTable = objHospitalEmpanelmentDAL.getSpecialityDetail(refNo, hid, SPECIALITYID);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dtTable;
    }

    public DataTable getSpecialityCriteria(string refNo, string hid, string SPECIALITYID)
    {
        DataTable dtTable = null;
        try
        {
            dtTable = new DataTable();
            objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
            dtTable = objHospitalEmpanelmentDAL.getSpecialityCriteria(refNo, hid, SPECIALITYID);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dtTable;
    }

    public DataTable getSpecialityProcedure(string refNo, string hid, string SPECIALITYID)
    {
        DataTable dtTable = null;
        try
        {
            dtTable = new DataTable();
            objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
            dtTable = objHospitalEmpanelmentDAL.getSpecialityProcedure(refNo, hid, SPECIALITYID);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dtTable;
    }

    public DataTable getInfraDesignation(string refNo, string hid, string Unit, string Designation)
    {
        DataTable dtTable = null;
        try
        {
            dtTable = new DataTable();
            objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
            dtTable = objHospitalEmpanelmentDAL.getInfraDesignation(refNo, hid, Unit, Designation);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dtTable;
    }

    public DataTable getSpecialityUnit(string refNo, string hid, string SPECIALITYID, string Unit)
    {
        DataTable dtTable = null;
        try
        {
            dtTable = new DataTable();
            objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
            dtTable = objHospitalEmpanelmentDAL.getSpecialityUnit(refNo, hid, SPECIALITYID, Unit);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dtTable;
    }

    public DataTable getSpecialityICU(string refNo, string hid, string SPECIALITYID, string Unit, string Designation)
    {
        DataTable dtTable = null;
        try
        {
            dtTable = new DataTable();
            objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
            dtTable = objHospitalEmpanelmentDAL.getSpecialityICU(refNo, hid, SPECIALITYID, Unit, Designation);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dtTable;
    }

    public DataTable getCriterion(string REFNO, string HID, string entitytype, string entitycode, string MasterType)
    {
        DataTable dtTable = null;
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        try
        {
            dtTable = new DataTable();
            dtTable = objHospitalEmpanelmentDAL.getCriterion(REFNO, HID, entitytype, entitycode, MasterType);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        return dtTable;
    }

    public void InsertEmpanelCriterion(DataTable dtCategories, HospitalEmpanelmentDataBO objHospitalEmpanelmentDataBO)
    {
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        try
        {
            objHospitalEmpanelmentDAL.InsertEmpanelCriterion(dtCategories, objHospitalEmpanelmentDataBO);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public DataTable GetEmpanelmentData_Employee(String strRefId, String strHid)
    {
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objHospitalEmpanelmentDAL.GetEmpanelmentData_Employee(strRefId, strHid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable isEmpanelmentExists(string PAYERCODE, string PROVIDER_TYPE, string PINCODE, string MD_MOBILE, string MD_EMAIL,string REFNO)
    {
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objHospitalEmpanelmentDAL.isEmpanelmentExists(PAYERCODE, PROVIDER_TYPE, PINCODE, MD_MOBILE, MD_EMAIL, REFNO);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable FillEmpanelmentMIS(string entitycode, string refno, string hospName, string providerType, string ownership, string hospType, string speciality, string state, string district, string city, string pincode, string mdMobile, string mdEmail, string datetype, string fromDate, string ToDate)
    {
        DataTable dt = null;
        objHospitalEmpanelmentDAL = new HospitalEmpanelmentDAL();
        try
        {
            dt = new DataTable();
            dt = objHospitalEmpanelmentDAL.FillEmpanelmentMIS(entitycode, refno, hospName, providerType, ownership, hospType, speciality, state, district, city, pincode, mdMobile, mdEmail, datetype, fromDate, ToDate);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (objHospitalEmpanelmentDAL != null)
            {
                objHospitalEmpanelmentDAL = null;
            }
        }
        return dt;
    }
    #endregion
}
