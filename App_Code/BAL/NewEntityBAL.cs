using System;
using System.Data;
using System.Web;
using System.Web.UI.WebControls;

public class NewEntityBAL
{
#region PRIVATE FIELDS
    NewEntityDAL DAL=null;
    PowerEntityViewBO BO = new PowerEntityViewBO();
#endregion

#region Public Methods
    public NewEntityBAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public string InsertPowerEntity(PowerEntityViewBO BO, PmJayHospitalBO PmJayHospBO, string jsonPmjay)
    {
        string referrNo = string.Empty;
        DAL = new NewEntityDAL();
        try
        {
            referrNo=DAL.InsertPowerEntity(BO, PmJayHospBO, jsonPmjay);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        return referrNo;
    }

    public string UpdatePowerEntity(PowerEntityViewBO BO, PmJayHospitalBO PmJayHospBO, string jsonPmjay)
    {
        string referrNo = string.Empty;
        DAL = new NewEntityDAL();
        try
        {
            referrNo=DAL.UpdatePowerEntity(BO, PmJayHospBO, jsonPmjay);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        return referrNo;
    }

    public PowerEntityViewBO RetrivePowerEntity(string entitycode, string entitytype, string historyid)
    {
        DAL = new NewEntityDAL();
        BO = new PowerEntityViewBO();
        try
        {
           BO = DAL.RetrivePowerEntity(entitycode, entitytype, historyid);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        return BO;
    }

    public DataTable GetALLHospitals()
    {
        DataTable EntityDT = null;
        DAL = new NewEntityDAL();
        try
        {
            EntityDT = new DataTable();
            EntityDT = DAL.GetALLHospitals();
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        return EntityDT;
    } 
    public DataTable GetALLHospitals_New(string tpacode)
    {
        DataTable EntityDT = null;
        DAL = new NewEntityDAL();
        try
        {
            EntityDT = new DataTable();
            EntityDT = DAL.GetALLHospitals_New(tpacode);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        return EntityDT;
    }
    public DataTable GetAllCallCenter()
    {
        DataTable EntityDT = null;
        DAL = new NewEntityDAL();
        try
        {
            EntityDT = new DataTable();
            EntityDT = DAL.GetAllCallCenter();
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        return EntityDT;
    }
    public DataTable GetAllAAT()
    {
        DataTable EntityDT = null;
        DAL = new NewEntityDAL();
        try
        {
            EntityDT = new DataTable();
            EntityDT = DAL.GetAllAAT();
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        return EntityDT;
    }
    
    public DataTable GetALLTPA()
    {
        DataTable EntityDT = null;
        DAL = new NewEntityDAL();
        try
        {
            EntityDT = new DataTable();
            EntityDT = DAL.GetALLTPA();
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        return EntityDT;
    }

    public DataTable GetALLInsuranceCompany()
    {
        DataTable EntityDT = null;
        DAL = new NewEntityDAL();
        try
        {
            EntityDT = new DataTable();
            EntityDT = DAL.GetALLInsuranceCompany();
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        return EntityDT;
    }

    public DataTable GetALLCorporate()
    {
        DataTable EntityDT = null;
        DAL = new NewEntityDAL();
        try
        {
            EntityDT = new DataTable();
            EntityDT = DAL.GetALLCorporate();
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        return EntityDT;

    }

    public DataTable GetALLPharmacy()
    {
        DataTable EntityDT = null;
        DAL = new NewEntityDAL();
        try
        {
            EntityDT = new DataTable();
            EntityDT = DAL.GetALLPharmacy();
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        return EntityDT;
    }

    public DataTable GetALLBloodBank()
    {
        DataTable EntityDT = null;
        DAL = new NewEntityDAL();
        try
        {
            EntityDT = new DataTable();
            EntityDT = DAL.GetALLBloodBank();
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        return EntityDT;
    }

    public DataTable GetALLDCLabs()
    {
        DataTable EntityDT = null;
        DAL = new NewEntityDAL();
        try
        {
            EntityDT = new DataTable();
            EntityDT = DAL.GetALLDCLabs();
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        return EntityDT;
    }

    public DataTable GetALLLabsyncLabs()
    {
        DataTable EntityDT = null;
        DAL = new NewEntityDAL();
        try
        {
            EntityDT = new DataTable();
            string entitycode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
            EntityDT = DAL.GetALLLabsyncLabs(entitycode);
            string cachekey = "LabsyncAllLabs" + entitycode;
            HttpRuntime.Cache.Insert(cachekey, EntityDT, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        return EntityDT;
    }

    public DataTable GetALLLabsyncVendor()
    {
        DataTable EntityDT = null;
        DAL = new NewEntityDAL();
        try
        {
            EntityDT = new DataTable();
            string entitycode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
            EntityDT = DAL.GetALLLabsyncVendor(entitycode);
            string cachekey = "LabsyncAllVendor" + entitycode;
            HttpRuntime.Cache.Insert(cachekey, EntityDT, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        return EntityDT;
    }

    public DataTable GetAffEntityNameType(string entitytype, string CREATEDBY)
    {
        DataTable EntityDT = null;
        DAL = new NewEntityDAL();
        try
        {
            EntityDT = new DataTable();
            EntityDT = DAL.GetAffEntityNameType(entitytype, CREATEDBY);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        return EntityDT;
    }

    public DataTable GetAffEntityNameType1(string entitytype, string entitycode)
    {
        DataTable EntityDT = null;
        DAL = new NewEntityDAL();
        try
        {
            EntityDT = new DataTable();
            EntityDT = DAL.GetAffEntityNameType1(entitytype, entitycode);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        return EntityDT;
    }
    public void GetPayerTPAAff(string entitycode)
    {
        DAL = new NewEntityDAL();
        DataTable dt = new DataTable();
        dt = DAL.GetPayerTPAAff(entitycode);
        string cachekey = entitycode + "EnablePayerTPAAff";
        if (dt.Rows.Count > 0)
        {
            HttpRuntime.Cache.Insert(cachekey, "Y", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            string cachekey1 = entitycode + "_PayerTPAAff";
            HttpRuntime.Cache.Insert(cachekey1, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
        }
        else
        {
            HttpRuntime.Cache.Insert(cachekey, "N", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
        }
    }

    public void GetPayerInsuranceAff(string entitycode)
    {
        DAL = new NewEntityDAL();
        string cachekey = entitycode + "EnablePayerInsuranceAff";
        DataTable dt = new DataTable();
        dt = DAL.GetPayerInsuranceAff(entitycode);
        if (dt.Rows.Count > 0)
        {
            HttpRuntime.Cache.Insert(cachekey, "Y", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            string cachekey1 = entitycode + "_PayerInsuranceAff";
            HttpRuntime.Cache.Insert(cachekey1, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
        }
        else
        {
            HttpRuntime.Cache.Insert(cachekey, "N", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
        }

    }

    public void FillEntitydetails(string Textsearch)
    {
        DAL = new NewEntityDAL();
        DataTable globalDataTable = null;
        try
        {
            globalDataTable= new DataTable();
            DAL.FillEntitydetails(Textsearch);
            string cachkey = HttpContext.Current.Session.SessionID + "_PowerEntityIbx";//Super User Inbox
            HttpRuntime.Cache.Insert(cachkey, globalDataTable, null, DateTime.MaxValue, TimeSpan.FromMinutes(10));
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            DAL = null;
        }
    }

    public DataTable getaffTPA(string entitycode)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            DAL = new NewEntityDAL();
            dt = DAL.getaffTPA(entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            DAL = null;
        }

        return dt;
    }

	public DataTable getaffTPA1(string entitycode)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            DAL = new NewEntityDAL();
            dt = DAL.getaffTPA1(entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            DAL = null;
        }

        return dt;
    }
    
    public void getAffEntities(string entitycode, string entitytype)
    {
        DAL = new NewEntityDAL();

        try
        {
            DAL.getAffEntities(entitycode, entitytype);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            DAL = null;
        }
    }

    public DataTable GetPayerTPAAff2(string entitycode)
    {
        DAL = new NewEntityDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = DAL.GetPayerTPAAff2(entitycode);
            string cachekey = entitycode + "EnablePayerTPAAff";
            if (dt.Rows.Count > 0)
            {
                HttpRuntime.Cache.Insert(cachekey, "Y", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
                string cachekey1 = entitycode + "_PayerTPAAff";
                HttpRuntime.Cache.Insert(cachekey1, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            }
            else
            {
                HttpRuntime.Cache.Insert(cachekey, "N", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable GetAffspcl(string entitycode)
    {
        DataTable dt = null;
        try
        {
            DAL = new NewEntityDAL();
            dt = new DataTable();
            dt = DAL.GetAffspcl(entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable GetAffHospitals(string entitycode)
    {
        DataTable dt = null;
        try
        {
            DAL = new NewEntityDAL();
            dt = new DataTable();
            dt = DAL.GetAffHospitals(entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }
    public DataTable GetLocHospitals(string entitycode, string loc)
    {
        DataTable dt = null;
        try
        {
            DAL = new NewEntityDAL();
            dt = new DataTable();
            dt = DAL.GetLocHospitals(entitycode, loc);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable GetINSCompName()
    {
        DataTable dt = null;
       
        try
        {
            DAL = new NewEntityDAL();
            dt = new DataTable();
            dt = DAL.GetINSCompName();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }
	public DataTable getProviderDetails(string entitycode)
    {
        DAL = new NewEntityDAL();
        DataTable getAffHospDT = null;
        try
        {
            getAffHospDT = new DataTable();
            getAffHospDT = DAL.getProviderDetails(entitycode);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        return getAffHospDT;
    }

    public bool ValidateCorpName(String CorpName)
    {
        bool CorpNameExist = false;
        try
        {
            DAL = new NewEntityDAL();
            CorpNameExist = DAL.ValidateCorpName(CorpName);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        return CorpNameExist;
    }

   public DataTable GetDiagnosticCenterDetails(string entitycode)
    {
        DAL = new NewEntityDAL();
        DataTable getAffHospDT = null;
        try
        {
            getAffHospDT = new DataTable();
            getAffHospDT = DAL.GetDiagnosticCenterDetails(entitycode);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        return getAffHospDT;
    }


    public DataTable GetAllDiagnosticCenter()
    {
        DAL = new NewEntityDAL();
        DataTable getAffHospDT = null;
        try
        {
            getAffHospDT = new DataTable();
            getAffHospDT = DAL.GetAllDiagnosticCenter();
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        return getAffHospDT;
    }

    public int GetMaxHid(string entitycode)
    {
        int hid = 0;
        DAL = new NewEntityDAL();
        try
        {
            hid = DAL.GetMaxHid(entitycode);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        return hid;
    }

    public void InsertEntityDisableEnable(string entitycode, int history_id, string entity_status, string disabletype, string enabletype, string upload_file, string disableremarks, string userid, string btntype)
    {
        DAL = new NewEntityDAL();
        try
        {
            DAL.InsertEntityDisableEnable(entitycode, history_id, entity_status, disabletype, enabletype, upload_file, disableremarks, userid, btntype);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

    public PowerEntityViewBO RetrivePowerEntityForEnableDisable(string entitycode, string entitytype)
    {
        DAL = new NewEntityDAL();
        BO = new PowerEntityViewBO();
        try
        {
            BO = DAL.RetrivePowerEntityForEnableDisable(entitycode, entitytype);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        return BO;
    }

    public DataTable GetAdminMailId(string entitycode, string userid)
    {
        DAL = new NewEntityDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = DAL.GetAdminMailId(entitycode, userid);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        return dt;
    }

    public string getProviderName(string providerId)
    {
        string providerName = null;
        DAL = new NewEntityDAL();
        try
        {
            providerName = DAL.getProviderName(providerId);
        }
        catch (Exception ex)
        {
            throw ex;

        }
        return providerName;
    }
    
    public DataTable GetProviderHospitals(string tpacode, string providerType)
    {
        DAL = new NewEntityDAL();
        DataTable HospDT = null;
        try
        {
            HospDT = new DataTable();
            HospDT = DAL.GetProviderHospitals(tpacode,providerType);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        return HospDT;
    }
    
	public string getEntityName(string payercode)
    {
        string payername = string.Empty;
        try
        {
            DAL = new NewEntityDAL();
            payername = DAL.getEntityName(payercode);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        return payername;
    }

    public DataTable GetGroupName(string entitytype)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            DAL = new NewEntityDAL();
            dt = DAL.GetGroupName(entitytype);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (dt != null)
                dt.Dispose();
        }
        return dt;
    }

    public DataTable getHospitalGeoDetails(string entitycode)
    {
        DAL = new NewEntityDAL();
        DataTable getAffHospDT = null;
        try
        {
            getAffHospDT = new DataTable();
            getAffHospDT = DAL.getHospitalGeoDetails(entitycode);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        return getAffHospDT;
    }

    public void UploadHosiptalEmpanelDocument(string hospCode, string hospEmpanelDocument)
    {
        DAL = new NewEntityDAL();
        try
        {
            DAL.UploadHosiptalEmpanelDocument(hospCode, hospEmpanelDocument);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

    public DataTable RetrivePowerEntityHistory(string entitycode, string entitytype)
    {
        DAL = new NewEntityDAL();
        DataTable dt = new DataTable();
        try
        {
            dt = DAL.RetrivePowerEntityHistory(entitycode, entitytype);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        return dt;
    }

    public DataTable GetAllHospitalDean()
    {
        DataTable EntityDT = null;
        DAL = new NewEntityDAL();
        try
        {
            EntityDT = new DataTable();
            EntityDT = DAL.GetAllHospitalDean();
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        return EntityDT;
    }

    public DataTable getaffTPA_Dean(string entitycode)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            DAL = new NewEntityDAL();
            dt = DAL.getaffTPA_Dean(entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            DAL = null;
        }

        return dt;
    }

    public DataTable GetAllHospitalWithDean()
    {
        DataTable EntityDT = null;
        DAL = new NewEntityDAL();
        try
        {
            EntityDT = new DataTable();
            EntityDT = DAL.GetAllHospitalWithDean();
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        return EntityDT;
    }

    public DataTable getLgdDistrict(string stateCode, string districtName)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            DAL = new NewEntityDAL();
            dt = DAL.getLgdDistrict(stateCode, districtName);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            DAL = null;
        }

        return dt;
    }
    #endregion
}
