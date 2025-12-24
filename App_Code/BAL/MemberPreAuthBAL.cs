using System;
using System.Data;

public class MemberPreAuthBAL
{
    #region PRIVATE FIELDS
    MemberPreAuthDAL objMemberPreAuth = new MemberPreAuthDAL();
    #endregion

    #region PUBLIC METHODS
    public MemberPreAuthBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }

    public DataTable SearchPreAuth(string entitycode, string userName, string tpaZone, string ddlTpaZoneStr, string ddlTpaStr, string searchQuery, string status, string category, string subcategory)
    {
        DataTable dt = null;
        try
        {
            dt = objMemberPreAuth.SearchPreAuth(entitycode, userName, tpaZone, ddlTpaZoneStr, ddlTpaStr, searchQuery, status, category, subcategory);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable GetTPAHospitalPatientDetails(string entitycode, string tpaZone, string userrole, bool isvalREnable, bool IsSeniorValidatorRoleEnable, string selectQuery, string searchQuery,string status,string category, string subcategory)
    {
        DataTable dt = null;
        try
        {
            dt = objMemberPreAuth.GetTPAHospitalPatientDetails(entitycode, tpaZone, userrole, isvalREnable, IsSeniorValidatorRoleEnable, selectQuery, searchQuery, status, category, subcategory);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }


    #endregion
    
    #region High End Inbox
    public DataTable GetTpaViewerHighEndCases(string entitycode, string tpaZone, string userrole, bool isvalREnable, bool IsSeniorValidatorRoleEnable, string selectQuery, string searchQuery, string status, string category)
    {
        DataTable dt = null;
        try
        {
            dt = objMemberPreAuth.GetTpaViewerHighEndCases(entitycode, tpaZone, userrole, isvalREnable, IsSeniorValidatorRoleEnable, selectQuery, searchQuery, status, category);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable SearchHighEndPreAuth(string entitycode, string userName, string tpaZone, string ddlTpaZoneStr, string ddlTpaStr, string searchQuery, string status, string category)
    {
        DataTable dt = null;
        try
        {
            dt = objMemberPreAuth.SearchHighEndPreAuth(entitycode, userName, tpaZone, ddlTpaZoneStr, ddlTpaStr, searchQuery, status, category);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }
    #endregion

    public DataTable GetPeratuhInbox(string entitycode, string userrole, string btnType, string caseType, string tpaZone, string hospCode, string status, string category, string subcategory,string noofStay, string TpaName)
    {
        DataTable dt = null;
        try
        {
            dt = objMemberPreAuth.GetPeratuhInbox(entitycode, userrole, btnType, caseType, tpaZone, hospCode, status, category, subcategory, noofStay, TpaName);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }
    public DataTable GetPeratuhInbox_DayCareProcedure(string entitycode, string userrole, string btnType, string caseType, string tpaZone, string hospCode, string status, string category, string subcategory, string noofStay, string TpaName)
    {
        DataTable dt = null;
        try
        {
            dt = objMemberPreAuth.GetPeratuhInbox_DayCareProcedure(entitycode, userrole, btnType, caseType, tpaZone, hospCode, status, category, subcategory, noofStay, TpaName);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }
    
    public DataTable GetPeratuhInbox_RTA(string entitycode, string userrole, string btnType, string caseType, string tpaZone, string hospCode, string status, string category, string subcategory, string noofStay, string tpamodule)
    {
        DataTable dt = null;
        try
        {
            dt = objMemberPreAuth.GetPeratuhInbox_RTA(entitycode, userrole, btnType, caseType, tpaZone, hospCode, status, category, subcategory, noofStay, tpamodule);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable GetPeratuhInboxSearch(string entitycode, string userrole, string caseType, string refno, string name, string urnno, string cardno, string tpaZone, string hospCode, string status, string category, string subcategory, string noofStay, string tpaname)
    {
        DataTable dt = null;
        try
        {
            dt = objMemberPreAuth.GetPeratuhInboxSearch(entitycode, userrole, caseType, refno, name, urnno, cardno, tpaZone, hospCode, status, category, subcategory, noofStay,tpaname);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }
    public DataTable GetPeratuhInboxSearch_DayCareProcedure(string entitycode, string userrole, string caseType, string refno, string name, string urnno, string cardno, string tpaZone, string hospCode, string status, string category, string subcategory, string noofStay, string tpaname)
    {
        DataTable dt = null;
        try
        {
            dt = objMemberPreAuth.GetPeratuhInboxSearch_DayCareProcedure(entitycode, userrole, caseType, refno, name, urnno, cardno, tpaZone, hospCode, status, category, subcategory, noofStay, tpaname);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }
    public DataTable GetPeratuhInboxSearch_RTA(string entitycode, string userrole, string caseType, string refno, string name, string urnno, string cardno, string tpaZone, string hospCode, string status, string category, string subcategory, string noofStay, string tpamodule)
    {
        DataTable dt = null;
        try
        {
            dt = objMemberPreAuth.GetPeratuhInboxSearch_RTA(entitycode, userrole, caseType, refno, name, urnno, cardno, tpaZone, hospCode, status, category, subcategory, noofStay, tpamodule);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }
}
