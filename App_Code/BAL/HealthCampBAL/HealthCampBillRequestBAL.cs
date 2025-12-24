using System;
using System.Data;
using System.Web.UI.WebControls;
using System.Web;

public class HealthCampBillRequestBAL
{
    #region PRIVATE FIELDS
    HealthCampBillRequestDAL ObjHealthCampBillRequestDAL = null;
    int cachexp = 30;
    #endregion

    #region CONSTRUCTOR
    public HealthCampBillRequestBAL()
    {

    }
    #endregion

    #region Public Methods

    #region Responce
    public void DisplayNonMedicalStaffDetailGV(string Reffno, string Hid)
    {
        DataTable dt = null;
        ObjHealthCampBillRequestDAL = new HealthCampBillRequestDAL();
        try
        {
            dt = new DataTable();
            string cachkey = "HealthCampNonMedicalStaffDetail_" + Reffno + "_" + Hid;
            dt = ObjHealthCampBillRequestDAL.DisplayNonMedicalStaffDetailGV(Reffno, Hid);
            HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(cachexp));
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            ObjHealthCampBillRequestDAL = null;
        }
    }

    public void DisplayMedicalStaffDetailGV(string Reffno, string Hid)
    {
        DataTable dt = null;
        ObjHealthCampBillRequestDAL = new HealthCampBillRequestDAL();
        try
        {
            dt = new DataTable();
            string cachkey = "HealthCampMedicalStaffDetail_" + Reffno + "_" + Hid;
            dt = ObjHealthCampBillRequestDAL.DisplayMedicalStaffDetailGV(Reffno, Hid);
            HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(cachexp));
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            ObjHealthCampBillRequestDAL = null;
        }
    }

    public void DisplayFunctionaryGV(string Reffno, string Hid)
    {
        DataTable dt = null;
        ObjHealthCampBillRequestDAL = new HealthCampBillRequestDAL();
        try
        {
            dt = new DataTable();
            string cachkey = "HealthCampFunctionary_" + Reffno + "_" + Hid;
            dt = ObjHealthCampBillRequestDAL.DisplayFunctionaryGV(Reffno, Hid);
            HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(cachexp));
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            ObjHealthCampBillRequestDAL = null;
        }
    }

    public void DisplaySpeacialityGV(string Reffno, string Hid)
    {
        DataTable dt = null;
        ObjHealthCampBillRequestDAL = new HealthCampBillRequestDAL();
        try
        {
            dt = new DataTable();
            string cachkey = "HealthCampAFFSpeaciality_" + Reffno + "_" + Hid;
            dt = ObjHealthCampBillRequestDAL.DisplaySpeacialityGV(Reffno, Hid);
            HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(cachexp));
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            ObjHealthCampBillRequestDAL = null;
        }
    }

    public DataSet DisplayHealthCampData(string Reffno, string Hid)
    {
        DataSet HealthCamphData = null;
        ObjHealthCampBillRequestDAL = new HealthCampBillRequestDAL();
        try
        {
            HealthCamphData = new DataSet();
            HealthCamphData = ObjHealthCampBillRequestDAL.DisplayHealthCampData(Reffno, Hid);
        }
        finally
        {
            ObjHealthCampBillRequestDAL = null;
        }
        return HealthCamphData;
    }

    public DataTable DisplayHealthBillDetailData(string Reffno, string Hid)
    {
        DataTable dt = null;
        ObjHealthCampBillRequestDAL = new HealthCampBillRequestDAL();
        try
        {
            dt = new DataTable();
            // string cachkey = "HealthCampMedicalStaffDetail_" + Reffno + "_" + Hid;
            dt = ObjHealthCampBillRequestDAL.DisplayHealthBillDetailData(Reffno, Hid);
            //HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(cachexp));
        }
        finally
        {
            //if (dt != null)
            //{
            //    dt.Dispose();
            //}
            ObjHealthCampBillRequestDAL = null;
        }
        return dt;
    }

    public void DisplayHCPackageGV(string Reffno)
    {
        DataTable dt = null;
        ObjHealthCampBillRequestDAL = new HealthCampBillRequestDAL();
        try
        {
            dt = new DataTable();
            string cachkey = "HealthCampAffPackageDetail_" + Reffno;
            dt = ObjHealthCampBillRequestDAL.DisplayHCPackageGV(Reffno);
            HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(cachexp));
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            ObjHealthCampBillRequestDAL = null;
        }
    }

    public void DisplatBillDetail(string Reffno, string hid)
    {
        DataTable dt = null;
        ObjHealthCampBillRequestDAL = new HealthCampBillRequestDAL();
        try
        {
            dt = new DataTable();
            string cachkey = "HealthCampHospBillDetail_" + Reffno + hid;
            dt = ObjHealthCampBillRequestDAL.DisplatBillDetail(Reffno, hid);
            HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(cachexp));
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            ObjHealthCampBillRequestDAL = null;
        }
    }

    public DataTable DisplayHCPackageItemsGV(string PackageId, string Reffno)
    {
        DataTable dt = null;
        ObjHealthCampBillRequestDAL = new HealthCampBillRequestDAL();
        try
        {
            dt = new DataTable();
            //string cachkey = "HealthCampAffPackageDetail_" + Reffno;
            dt = ObjHealthCampBillRequestDAL.DisplayHCPackageItemsGV(PackageId, Reffno);
            //  HttpRuntime.Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(cachexp));
        }
        finally
        {
            //if (dt != null)
            //{
            //    dt.Dispose();
            //}
            ObjHealthCampBillRequestDAL = null;
        }
        return dt;
    }

    public string GetMaxHid(string reffno)
    {
        ObjHealthCampBillRequestDAL = new HealthCampBillRequestDAL();
        string MaxHid = "";
        try
        {
            MaxHid = ObjHealthCampBillRequestDAL.GetMaxHid(reffno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjHealthCampBillRequestDAL = null;
        }
        return MaxHid;
    }

    public void ApproverCampBillingReq(DataTable dtTable, string ReffNo, string strHid, string Status, string Remark, double TotalPkgRate, double ApproveAmt, double TotalApprovepaybal, string ApproveAmtword, string ApproveBy)
    {
        ObjHealthCampBillRequestDAL = new HealthCampBillRequestDAL();
        try
        {
            ObjHealthCampBillRequestDAL.ApproverHospitalEmpRequest(dtTable, ReffNo, strHid, Status, Remark, TotalPkgRate, ApproveAmt, TotalApprovepaybal, ApproveAmtword, ApproveBy);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjHealthCampBillRequestDAL = null;
        }
    }

    public void BillingApprovePkgid(string refno,string hid_pkgds)
    {
        ObjHealthCampBillRequestDAL = new HealthCampBillRequestDAL();
        try
        {
            ObjHealthCampBillRequestDAL.BillingApprovePkgid(refno,hid_pkgds);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjHealthCampBillRequestDAL = null;
        }
    }

    #endregion

    #region Hospital Bill inbox
    public DataTable FillHealthCampHospitalBillInboxGV(string Payercode, string Scheme, string zone, string Status, string SerachQuries, string entitycode, string BillDate, string condition1, string btntype)
    {
        DataTable dt = null;
        ObjHealthCampBillRequestDAL = new HealthCampBillRequestDAL();
        try
        {
            dt = new DataTable();
            dt = ObjHealthCampBillRequestDAL.FillHealthCampHospitalBillInboxGV(Payercode, Scheme, zone, Status, SerachQuries, entitycode, BillDate, condition1, btntype);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjHealthCampBillRequestDAL = null;
        }
        return dt;
    }

    public bool CountAttendes(string refno)
    {
        ObjHealthCampBillRequestDAL=new HealthCampBillRequestDAL();
        bool count1 = false;
        Int64 count=0;
        try
        {
            count = ObjHealthCampBillRequestDAL.CountAttendes(refno);
            if (count > 0)
            {
                count1 = true;
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return count1;
    }
    #endregion

    #region TpaBillinf Inbox
    public void GetHealthCampScheme(string entitycode)
    {
        ObjHealthCampBillRequestDAL = new HealthCampBillRequestDAL();
        DataTable EntityDT = null;
        try
        {
            EntityDT = new DataTable();
            string cachkey = "HealthCampschemeInfo_" + entitycode;
            EntityDT = ObjHealthCampBillRequestDAL.GetHealthCampScheme(entitycode);
            HttpRuntime.Cache.Insert(cachkey, EntityDT, null, DateTime.MaxValue, TimeSpan.FromMinutes(cachexp));
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        if (EntityDT != null)
        {
            if (EntityDT != null)
            {
                EntityDT.Dispose();
            }
        }
    }

    public DataTable FillHealthCampTpaInboxGrid(string Scheme, string zone, string Hospital, string Status, string SerachQuries, string entitycode, string FROMDATE, string TODATE, string condition1)
    {
        DataTable dt = null;
        ObjHealthCampBillRequestDAL = new HealthCampBillRequestDAL();
        try
        {
            dt = new DataTable();
            dt = ObjHealthCampBillRequestDAL.FillHealthCampTpaInboxGrid(Scheme, zone, Hospital, Status, SerachQuries, entitycode, FROMDATE, TODATE, condition1);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjHealthCampBillRequestDAL = null;
        }
        return dt;
    }

    public DataTable DisplayRequestFielInfo(string Reffno, string Hid)
    {
        DataTable dt = null;
        ObjHealthCampBillRequestDAL = new HealthCampBillRequestDAL();
        try
        {
            dt = ObjHealthCampBillRequestDAL.DisplayRequestFielInfo(Reffno, Hid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjHealthCampBillRequestDAL = null;
        }
        return dt;
    }
    #endregion

    #region BillRequest
    public DataTable GetFunctionaryDetails(string ProviderCode, string refno, string hid)
    {
        DataTable dt = null;
        ObjHealthCampBillRequestDAL = new HealthCampBillRequestDAL();
        try
        {
            dt = new DataTable();
            dt = ObjHealthCampBillRequestDAL.GetFunctionaryDetails(ProviderCode, refno, hid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjHealthCampBillRequestDAL = null;
        }
        return dt;
    }

    public DataTable GetHospSpeciality(string Refno)
    {
        ObjHealthCampBillRequestDAL = new HealthCampBillRequestDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjHealthCampBillRequestDAL.GetHospSpeciality(Refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjHealthCampBillRequestDAL = null;
        }
        return dt;
    }

    public DataTable FillEmpStaffInfoGrid(string ProviderCode, string refno, string hid, string entitytype)
    {
        DataTable dt = null;
        ObjHealthCampBillRequestDAL = new HealthCampBillRequestDAL();
        try
        {
            dt = new DataTable();
            dt = ObjHealthCampBillRequestDAL.FillEmpStaffInfoGrid(ProviderCode, refno, hid, entitytype);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjHealthCampBillRequestDAL = null;
        }
        return dt;
    }

    public DataTable FillOtherStaffDetails(string PROVIDER_CODE, string refno, string hid, string entitytype)
    {
        DataTable dt = null;
        ObjHealthCampBillRequestDAL = new HealthCampBillRequestDAL();
        try
        {
            dt = new DataTable();
            dt = ObjHealthCampBillRequestDAL.FillOtherStaffDetails(PROVIDER_CODE, refno, hid, entitytype);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjHealthCampBillRequestDAL = null;
        }
        return dt;
    }

    public void SaveLabEquipments(int ItemNameID, int ItemPurposeID, int Nos)
    {
        ObjHealthCampBillRequestDAL = new HealthCampBillRequestDAL();
        try
        {
            ObjHealthCampBillRequestDAL.SaveLabEquipments(ItemNameID, ItemPurposeID, Nos);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjHealthCampBillRequestDAL = null;
        }
    }

    public DataTable FillGenericDDL(string entitycode)
    {
        DataTable dt = null;
        ObjHealthCampBillRequestDAL = new HealthCampBillRequestDAL();
        try
        {
            dt = new DataTable();
            dt = ObjHealthCampBillRequestDAL.FillGenericDDL(entitycode);
            string cachekey = "HCCampGenericName";
            HttpRuntime.Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjHealthCampBillRequestDAL = null;
        }
        return dt;
    }

    public DataTable FillBrandDDL(string druglistid, string entitycode)
    {
        ObjHealthCampBillRequestDAL = new HealthCampBillRequestDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjHealthCampBillRequestDAL.FillBrandDDL(druglistid, entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjHealthCampBillRequestDAL = null;
        }
        return dt;
    }

    public DataTable GetHCBillingDetails(string refno, string hid, string entitycode, string entitytype)
    {
        ObjHealthCampBillRequestDAL = new HealthCampBillRequestDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjHealthCampBillRequestDAL.GetHCBillingDetails(refno, hid, entitycode, entitytype);
        }
        catch (Exception EX)
        {
            throw EX;
        }
        finally
        {
            ObjHealthCampBillRequestDAL = null;
        }
        return dt;
    }

    public DataTable GetHCBillingUploadFilesDetail(string refno, string hid, string entitycode, string entitytype)
    {
        ObjHealthCampBillRequestDAL = new HealthCampBillRequestDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjHealthCampBillRequestDAL.GetHCBillingUploadFilesDetail(refno, hid, entitycode, entitytype);
        }
        catch (Exception EX)
        {
            throw EX;
        }
        finally
        {
            ObjHealthCampBillRequestDAL = null;
        }
        return dt;
    }

    public DataTable GetHCBillingDetails1(string refno, string entitycode)
    {
        ObjHealthCampBillRequestDAL = new HealthCampBillRequestDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjHealthCampBillRequestDAL.GetHCBillingDetails1(refno, entitycode);
        }
        catch (Exception EX)
        {
            throw EX;
        }
        finally
        {
            ObjHealthCampBillRequestDAL = null;
        }
        return dt;
    }

    public DataTable GetHCBillingUploadFilesDetail1(string refno, string entitycode)
    {
        ObjHealthCampBillRequestDAL = new HealthCampBillRequestDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjHealthCampBillRequestDAL.GetHCBillingUploadFilesDetail1(refno, entitycode);
        }
        catch (Exception EX)
        {
            throw EX;
        }
        finally
        {
            ObjHealthCampBillRequestDAL = null;
        }
        return dt;
    }

    public DataTable PromotionalMaterialName(string entitycode)
    {
        ObjHealthCampBillRequestDAL = new HealthCampBillRequestDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjHealthCampBillRequestDAL.PromotionalMaterialName(entitycode);
            string cachekey = "HCPromotionalMaterialName";
            HttpRuntime.Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjHealthCampBillRequestDAL = null;
        }
        return dt;
    }

    public DataTable PromotionalMaterialPurpoase(string entitycode)
    {
        ObjHealthCampBillRequestDAL = new HealthCampBillRequestDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjHealthCampBillRequestDAL.PromotionalMaterialPurpoase(entitycode);
            string cachekey = "HCPromotionalMaterialPurpoase";
            HttpRuntime.Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjHealthCampBillRequestDAL = null;
        }
        return dt;
    }

    public DataTable AdministrativeMaterialName(string entitycode)
    {
        ObjHealthCampBillRequestDAL = new HealthCampBillRequestDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjHealthCampBillRequestDAL.AdministrativeMaterialName(entitycode);
            string cachekey = "HCAdministrativeMaterialName";
            HttpRuntime.Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjHealthCampBillRequestDAL = null;
        }
        return dt;
    }

    public DataTable AdministrativeMaterialPurpoase(string entitycode)
    {
        ObjHealthCampBillRequestDAL = new HealthCampBillRequestDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjHealthCampBillRequestDAL.AdministrativeMaterialPurpoase(entitycode);
            string cachekey = "HCAdministrativeMaterialPurpoase";
            HttpRuntime.Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjHealthCampBillRequestDAL = null;
        }
        return dt;
    }

    public DataSet GetHCIndentBillINfo(string Reffno,string providercode)
    {
        DataSet HealthCamphData = null;
        ObjHealthCampBillRequestDAL = new HealthCampBillRequestDAL();
        try
        {
            HealthCamphData = new DataSet();
            HealthCamphData = ObjHealthCampBillRequestDAL.GetHCIndentBillINfo(Reffno, providercode);
        }
        finally
        {
            ObjHealthCampBillRequestDAL = null;
        }
        return HealthCamphData;
    }

    public DataSet GetHCIndentBillINfo1(string Reffno, string hid)
    {
        DataSet HealthCamphData = null;
        ObjHealthCampBillRequestDAL = new HealthCampBillRequestDAL();
        try
        {
            HealthCamphData = new DataSet();
            HealthCamphData = ObjHealthCampBillRequestDAL.GetHCIndentBillINfo1(Reffno, hid);
        }
        finally
        {
            ObjHealthCampBillRequestDAL = null;
        }
        return HealthCamphData;
    }

    public void InsertHealthCampBillRequestDetails(HealthCampBillRequestBO objHealthCampBillRequestBO, string userid)
    {
        ObjHealthCampBillRequestDAL = new HealthCampBillRequestDAL();
        try
        {
            ObjHealthCampBillRequestDAL.InsertHealthCampBillRequestDetails(objHealthCampBillRequestBO, userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjHealthCampBillRequestDAL = null;
        }
    }

    public void SaveFunctionaryDetails(HealthCampBillRequestBO objHealthCampBillRequestBO, string userid)
    {
        ObjHealthCampBillRequestDAL = new HealthCampBillRequestDAL();
        try
        {
            ObjHealthCampBillRequestDAL.SaveFunctionaryDetails(objHealthCampBillRequestBO, userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjHealthCampBillRequestDAL = null;
        }
    }

    public void SaveSpecialities(HealthCampBillRequestBO objHealthCampBillRequestBO, string userid)
    {
        ObjHealthCampBillRequestDAL = new HealthCampBillRequestDAL();
        try
        {
            ObjHealthCampBillRequestDAL.SaveSpecialities(objHealthCampBillRequestBO, userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjHealthCampBillRequestDAL = null;
        }
    }

    public void SaveSpecialist(HealthCampBillRequestBO objHealthCampBillRequestBO, string userid)
    {
        ObjHealthCampBillRequestDAL = new HealthCampBillRequestDAL();
        try
        {
            ObjHealthCampBillRequestDAL.SaveSpecialist(objHealthCampBillRequestBO, userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjHealthCampBillRequestDAL = null;
        }
    }

    public void SaveOtherStaffDetails(HealthCampBillRequestBO objHealthCampBillRequestBO, string userid)
    {
        ObjHealthCampBillRequestDAL = new HealthCampBillRequestDAL();
        try
        {
            ObjHealthCampBillRequestDAL.SaveOtherStaffDetails(objHealthCampBillRequestBO, userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjHealthCampBillRequestDAL = null;
        }
    }

    public void SaveLabEquipmentDetails(HealthCampBillRequestBO objHealthCampBillRequestBO, string userid)
    {
        ObjHealthCampBillRequestDAL = new HealthCampBillRequestDAL();
        try
        {
            ObjHealthCampBillRequestDAL.SaveLabEquipmentDetails(objHealthCampBillRequestBO, userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjHealthCampBillRequestDAL = null;
        }
    }

    public void SaveDrugListDetails(HealthCampBillRequestBO objHealthCampBillRequestBO, string userid)
    {
        ObjHealthCampBillRequestDAL = new HealthCampBillRequestDAL();
        try
        {
            ObjHealthCampBillRequestDAL.SaveDrugListDetails(objHealthCampBillRequestBO, userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjHealthCampBillRequestDAL = null;
        }
    }

    public void SavePROMOTIONALMATERIALS(HealthCampBillRequestBO objHealthCampBillRequestBO, string userid)
    {
        ObjHealthCampBillRequestDAL = new HealthCampBillRequestDAL();
        try
        {
            ObjHealthCampBillRequestDAL.SavePROMOTIONALMATERIALS(objHealthCampBillRequestBO, userid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjHealthCampBillRequestDAL = null;
        }
    }

    public void InsertBillReq(string RefNo, int Hid, DataTable SpDt, string userid, string entitycode)
    {
        ObjHealthCampBillRequestDAL = new HealthCampBillRequestDAL();
        //DataTable dt = null;
        try
        {
            ObjHealthCampBillRequestDAL.InsertBillReq(RefNo, Hid, SpDt, userid, entitycode);

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjHealthCampBillRequestDAL = null;
        }
    }

    public void InsertBillRequestFunctionaryDetails(string RefNo, int Hid, DataTable SpDt, string userid, string EntityCode)
    {
        ObjHealthCampBillRequestDAL = new HealthCampBillRequestDAL();
        DataTable dt = null;
        try
        {
            ObjHealthCampBillRequestDAL.InsertBillRequestFunctionaryDetails(RefNo, Hid, SpDt, userid, EntityCode);

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjHealthCampBillRequestDAL = null;
        }
    }

    public void InsertBillRequestHCSpecialities(string RefNo, int Hid, DataTable SpDt, string userid, string EntityCode)
    {
        ObjHealthCampBillRequestDAL = new HealthCampBillRequestDAL();
        DataTable dt = null;
        try
        {
            ObjHealthCampBillRequestDAL.InsertBillRequestHCSpecialities(RefNo, Hid, SpDt, userid, EntityCode);

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjHealthCampBillRequestDAL = null;
        }
    }

    public void InsertBillRequestHCSpecialist(string RefNo, int Hid, DataTable SpDt, string userid, string EntityCode)
    {
        ObjHealthCampBillRequestDAL = new HealthCampBillRequestDAL();
        DataTable dt = null;
        try
        {
            ObjHealthCampBillRequestDAL.InsertBillRequestHCSpecialist(RefNo, Hid, SpDt, userid, EntityCode);

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjHealthCampBillRequestDAL = null;
        }
    }

    public void InsertBillRequestHCOtherStaffDetails(string RefNo, int Hid, DataTable SpDt, string userid, string EntityCode)
    {
        ObjHealthCampBillRequestDAL = new HealthCampBillRequestDAL();
        DataTable dt = null;
        try
        {
            ObjHealthCampBillRequestDAL.InsertBillRequestHCOtherStaffDetails(RefNo, Hid, SpDt, userid, EntityCode);

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjHealthCampBillRequestDAL = null;
        }
    }

    public void InsertBillRequestHCLabEquipment(string RefNo, int Hid, DataTable SpDt, string userid, string EntityCode)
    {
        ObjHealthCampBillRequestDAL = new HealthCampBillRequestDAL();
        DataTable dt = null;
        try
        {
            ObjHealthCampBillRequestDAL.InsertBillRequestHCLabEquipment(RefNo, Hid, SpDt, userid, EntityCode);

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjHealthCampBillRequestDAL = null;
        }
    }

    public void InsertPromotionalMaterials(string RefNo, int Hid, DataTable SpDt, string userid, string entitycode)
    {
        ObjHealthCampBillRequestDAL = new HealthCampBillRequestDAL();
        DataTable dt = null;
        try
        {
            ObjHealthCampBillRequestDAL.InsertPromotionalMaterials(RefNo, Hid, SpDt, userid, entitycode);

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjHealthCampBillRequestDAL = null;
        }
    }
    #endregion
    public void InsertHcBillRequest(DataTable dtFunctionary, DataTable dtSpecialist, DataTable dtOtherStaff, DataTable dtLabEquipmentId, DataTable dtDrugListId, DataTable dtPromotionalId, DataTable dtGenAdministrativeId, DataTable dtHcBillDetails, DataTable dtUpoadDoc, HCBillDetailBO objHCBillDetailBO)
    {
        ObjHealthCampBillRequestDAL = new HealthCampBillRequestDAL();
        try
        {
            ObjHealthCampBillRequestDAL.InsertHcBillRequest(dtFunctionary, dtSpecialist, dtOtherStaff, dtLabEquipmentId, dtDrugListId, dtPromotionalId, dtGenAdministrativeId, dtHcBillDetails, dtUpoadDoc, objHCBillDetailBO);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public void InsertHcBillIndentRequest(DataTable dtFunctionary, DataTable dtSpecialist, DataTable dtOtherStaff, DataTable dtLabEquipmentId, DataTable dtDrugListId, DataTable dtPromotionalId, DataTable dtGenAdministrativeId, DataTable dtHcBillDetails, DataTable dtUpoadDoc, HCBillDetailBO objHCBillDetailBO, string btntext)
    {
        ObjHealthCampBillRequestDAL = new HealthCampBillRequestDAL();
        try
        {
            ObjHealthCampBillRequestDAL.InsertHcBillIndentRequest(dtFunctionary, dtSpecialist, dtOtherStaff, dtLabEquipmentId, dtDrugListId, dtPromotionalId, dtGenAdministrativeId, dtHcBillDetails, dtUpoadDoc, objHCBillDetailBO, btntext);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    #region Indent
    public bool IsinIndenttable(string Hid, string Refno)
    {
        bool isindent = false;
        ObjHealthCampBillRequestDAL = new HealthCampBillRequestDAL();
        try
        {
            isindent = ObjHealthCampBillRequestDAL.IsinIndenttable(Hid, Refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return isindent;
    }

    public string GetmaxIndentId(string reffno)
    {
        ObjHealthCampBillRequestDAL = new HealthCampBillRequestDAL();
        string MaxHid = "";
        try
        {
            MaxHid = ObjHealthCampBillRequestDAL.GetmaxIndentId(reffno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjHealthCampBillRequestDAL = null;
        }
        return MaxHid;
    }

    public string Getststuswithreff(string reffno, string hid)
    {
        ObjHealthCampBillRequestDAL = new HealthCampBillRequestDAL();
        string ststus = "";
        try
        {
            ststus = ObjHealthCampBillRequestDAL.Getststuswithreff(reffno, hid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            // ObjHealthCampBillRequestDAL = null;
        }
        return ststus;
    }

    public DataTable FillIndentHistoryGV(string refno)
    {
        DataTable dt = null;
        ObjHealthCampBillRequestDAL = new HealthCampBillRequestDAL();
        try
        {
            dt = new DataTable();
            dt = ObjHealthCampBillRequestDAL.FillIndentHistoryGV(refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjHealthCampBillRequestDAL = null;
        }
        return dt;
    }

    public DataTable getcampdetail(string refno)
    {
        ObjHealthCampBillRequestDAL = new HealthCampBillRequestDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjHealthCampBillRequestDAL.getcampdetail(refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjHealthCampBillRequestDAL = null;
        }
        return dt;
    }

    public string GetHospcode(string refno, string entitycode)
    {
        string hospcode = "";
        ObjHealthCampBillRequestDAL = new HealthCampBillRequestDAL();
        try
        {
            hospcode = ObjHealthCampBillRequestDAL.GetHospcode(refno, entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return hospcode;
    }
    #endregion
    #endregion
}
