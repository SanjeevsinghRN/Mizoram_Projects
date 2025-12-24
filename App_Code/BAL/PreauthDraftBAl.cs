using System;
using System.Data;
using System.Collections;

/// <summary>
/// Summary description for PreauthDraftBAl
/// </summary>
public class PreauthDraftBAL
{
    #region PRIVATE FIELDS
    PreauthDraftDAL objPreauthDraftDAL = null;
    #endregion

    #region CONSTRUCTOR
    public PreauthDraftBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public string SaveUpdatePreAuthDraft(PreauthDraftBO objPreauthDraftBO, string refnoprefix)
    {
        string refid = "";
        try
        {
            objPreauthDraftDAL = new PreauthDraftDAL();
            refid = objPreauthDraftDAL.SaveUpdatePreAuthDraft(objPreauthDraftBO, refnoprefix);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objPreauthDraftDAL = null;
        }
        return refid;
    }

    public void SavePreAuthDraftFiles(PreauthDraftBO objPreauthDraftBO,string refno)
    {
        try
        {
            objPreauthDraftDAL = new PreauthDraftDAL();
            objPreauthDraftDAL.SavePreAuthDraftFiles(objPreauthDraftBO, refno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objPreauthDraftDAL = null;
        }
    }

    public DataTable FillPreauthDraft(string TpaCode, string zone, string SerachQuries, string entitycode, string condition1, string btntype)
    {
        DataTable dt = null;
        objPreauthDraftDAL = new PreauthDraftDAL();
        try
        {
            dt = new DataTable();
            dt = objPreauthDraftDAL.FillPreauthDraft(TpaCode, zone, SerachQuries, entitycode, condition1, btntype);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objPreauthDraftDAL = null;
        }
        return dt;
    }

    public DataTable FillDraftDetails(string refno, string providercode)
    {
        DataTable dt = null;
        objPreauthDraftDAL = new PreauthDraftDAL();
        try
        {
            dt = new DataTable();
            dt = objPreauthDraftDAL.FillDraftDetails(refno, providercode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objPreauthDraftDAL = null;
        }
        return dt;
    }

    public string getinscode(string instext)
    {
        string inscode = "";
         objPreauthDraftDAL = new PreauthDraftDAL();
        try
        {
            inscode = objPreauthDraftDAL.getinscode(instext);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return inscode;
    }
    public void CanclePreauthDraft(string remarks, string refno, string userid, string CancelationType)
    {
        objPreauthDraftDAL = new PreauthDraftDAL();
        try
        {
            objPreauthDraftDAL.CanclePreauthDraft(remarks, refno, userid, CancelationType);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objPreauthDraftDAL = null;
        }
    }

    public string DraftCurrentstatus(string refno)
    {
        DataTable dt = null;
        string Status = "";
        objPreauthDraftDAL = new PreauthDraftDAL();
        try
        {
            dt = new DataTable();
            dt = objPreauthDraftDAL.DraftCurrentstatus(refno);
            if (dt.Rows.Count > 0)
            {
                Status = dt.Rows[0]["CURRENT_STATUS"].ToString();
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objPreauthDraftDAL = null;
            if (dt != null)
            {
                dt.Dispose();
            }
        }
        return Status;
    }

    /*smart Card Verification*/
    public DataTable LoadMembInfo(string Policyno)
    {
        DataTable dt = null;
        objPreauthDraftDAL = new PreauthDraftDAL();
        try
        {
            dt = new DataTable();
            dt = objPreauthDraftDAL.LoadMembInfo(Policyno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objPreauthDraftDAL = null;
        }
        return dt;
    }

    public DataTable LoadAadhaarMembInfo(string AadhaarId)
    {
        DataTable dt = null;
        objPreauthDraftDAL = new PreauthDraftDAL();
        try
        {
            dt = new DataTable();
            dt = objPreauthDraftDAL.LoadAadhaarMembInfo(AadhaarId);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objPreauthDraftDAL = null;
        }
        return dt;
    }

    public DataTable LoadFamilyCardMembInfo(string familycardno)
    {
        DataTable dt = null;
        objPreauthDraftDAL = new PreauthDraftDAL();
        try
        {
            dt = new DataTable();
            dt = objPreauthDraftDAL.LoadFamilyCardMembInfo(familycardno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objPreauthDraftDAL = null;
        }
        return dt;
    }

    public string  LoadEntitycode(string memberid)
    {
        string entitycode = "";
        objPreauthDraftDAL = new PreauthDraftDAL();
        try
        {          
            entitycode = objPreauthDraftDAL.LoadEntitycode(memberid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objPreauthDraftDAL = null;
        }
        return entitycode;
    }

    public DataTable FillMemDetails(string Policyno, string memberid)
    {
        DataTable dt = null;
        objPreauthDraftDAL = new PreauthDraftDAL();
        try
        {
            dt = new DataTable();
            dt = objPreauthDraftDAL.FillMemDetails(Policyno, memberid);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objPreauthDraftDAL = null;
        }
        return dt;
    }
    
    public static DataTable getPatientDemographicInfo(string refno, string entitycode)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = PreauthDraftDAL.getPatientDemographicInfo(refno, entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
        
    }

    public static void EditPatientDemographicInfo(PreauthDraftBO ObPreauthDraftBO, object[] DraftAuditTrail)
    {

        try
        {
            PreauthDraftDAL.EditPatientDemographicInfo(ObPreauthDraftBO, DraftAuditTrail);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (ObPreauthDraftBO != null)
                ObPreauthDraftBO = null;
            if (DraftAuditTrail != null)
                DraftAuditTrail = null;
        }
    }

    public static DataTable getAllPatientDemographicInfoTrail(string entitycode)
    {
        DataTable dt = null;
        try
        {
            dt = PreauthDraftDAL.getAllPatientDemographicInfoTrail(entitycode);
        }
        catch(Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public static DataTable getPatientDemographicInfoTrail(string searchKey, string entitycode)
    {
        DataTable dt = null;
        try
        {
            dt = PreauthDraftDAL.getPatientDemographicInfoTrail(searchKey, entitycode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable getHealthCampDetailsByRationCardNo(string rationcardNo)
    {
        DataTable dt = null;
        try
        {
            objPreauthDraftDAL = new PreauthDraftDAL();
            dt = objPreauthDraftDAL.getHealthCampDetailsByRationCardNo(rationcardNo);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }
    
    public DataTable getHealthCampDetailsByURN(string cardno)
    {
        DataTable dt = null;
        try
        {
            objPreauthDraftDAL = new PreauthDraftDAL();
            dt = objPreauthDraftDAL.getHealthCampDetailsByURN(cardno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable GetPreatuhDraftInbox(string hospCode, string userrole, string btnType, string tpaCode, string tpaZone, string refno, string name, string urnno, string cardno)
    {
        DataTable dt = null;
        try
        {
            objPreauthDraftDAL = new PreauthDraftDAL();
            dt = new DataTable();
            dt = objPreauthDraftDAL.GetPreatuhDraftInbox(hospCode, userrole, btnType, tpaCode, tpaZone, refno, name, urnno, cardno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable GetPreatuhDraftInboxRTA(string hospCode, string userrole, string btnType, string tpaCode, string tpaZone, string refno, string name, string urnno, string cardno)
    {
        DataTable dt = null;
        try
        {
            objPreauthDraftDAL = new PreauthDraftDAL();
            dt = new DataTable();
            dt = objPreauthDraftDAL.GetPreatuhDraftInboxRTA(hospCode, userrole, btnType, tpaCode, tpaZone, refno, name, urnno, cardno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable GetAadhaarAuthInfo()
    {
        DataTable dt = null;
        try
        {
            objPreauthDraftDAL = new PreauthDraftDAL();
            dt = new DataTable();
            dt = objPreauthDraftDAL.GetAadhaarAuthInfo();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable GetAadhaarAuthErrorCodes()
    {
        DataTable dt = null;
        try
        {
            objPreauthDraftDAL = new PreauthDraftDAL();
            dt = new DataTable();
            dt = objPreauthDraftDAL.GetAadhaarAuthErrorCodes();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public void SaveAadhaarAuthDeviceTesting(string HOSPCODE, string USERID, string FLAG, string REMARKS, string IPADDRESS, string SERIALNO, string RESPONSE_ERRORCODE, string RESPONSE_STATUS, string RESPONSE_XML, string ENTITYCODE, String AADHAAR_NO)
    {
        try
        {
            objPreauthDraftDAL = new PreauthDraftDAL();
            objPreauthDraftDAL.SaveAadhaarAuthDeviceTesting(HOSPCODE, USERID, FLAG, REMARKS, IPADDRESS, SERIALNO, RESPONSE_ERRORCODE, RESPONSE_STATUS, RESPONSE_XML, ENTITYCODE, AADHAAR_NO);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objPreauthDraftDAL = null;
        }
    }

    #endregion
    public DataTable GetDemographicDistrict(string statecode)
    {
        objPreauthDraftDAL = new PreauthDraftDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objPreauthDraftDAL.GetDemographicDistrict(statecode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objPreauthDraftDAL = null;
        }
        return dt;
    }

    public DataTable GetDemographicDetails(string AadharCardNo)
    {
        objPreauthDraftDAL = new PreauthDraftDAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = objPreauthDraftDAL.GetDemographicDetails(AadharCardNo);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objPreauthDraftDAL = null;
        }
        return dt;
    }


    public void UpdateABHA_Details(string ABHAID, string abhaAddress, string aadno)
    {
        try
        {
            objPreauthDraftDAL = new PreauthDraftDAL();
            objPreauthDraftDAL.UpdateABHA_Details(ABHAID, abhaAddress, aadno);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objPreauthDraftDAL = null;
        }
    }
}
