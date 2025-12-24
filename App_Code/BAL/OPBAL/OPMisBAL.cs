using System;
using System.Data;
using System.Collections;
using System.Web;

public class OPMisBAL
{
    #region PRIVATE FIELDS
    OPMisDAL objOPMisDAL = null;
    #endregion

    #region CONSTRUCTOR
    public OPMisBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion
    
    #region PUBLIC METHODS
    public DataTable SearchMISReport(string entitycode, string entitytype, string msssg, string str1, string str2, string tpazone, string Age1, string Age2, string TAT, string FamilyType, string CardType, string GroupID, string BranchZone, string BranchCode, string PolicyType, string Corporate, string MembType, string status, string Village, string District, string Gender, string TpaCode, string hospcode, string InsCode, string AgentCode, string FromDate, string ToDate, string ValidDate, string viewname, string reqtype, string timetype, string userrole)
    {
        DataTable globalDataTable = null;
        try
        {
            globalDataTable = new DataTable();
            objOPMisDAL = new OPMisDAL();
            globalDataTable = objOPMisDAL.SearchMISReport(entitycode, entitytype, msssg, str1, str2, tpazone, Age1, Age2, TAT, FamilyType, CardType, GroupID, BranchZone, BranchCode, PolicyType, Corporate, MembType, status, Village, District, Gender, TpaCode, hospcode, InsCode, AgentCode, FromDate, ToDate, ValidDate, viewname, reqtype, timetype, userrole);

        }
        catch (Exception ex)
        {
            throw ex;
        }
        return globalDataTable;

    }

    public DataTable HospitalCasevolume(string RequestType, string dateQuery, string ToDate, string FromDate, string timetype)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            objOPMisDAL = new OPMisDAL();
            dt = objOPMisDAL.HospitalCasevolume(RequestType, dateQuery, ToDate, FromDate, timetype);

        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataSet TPACasevolume(string entitycode, string RequestType, string dateQuery, string ToDate, string FromDate, string timetype)
    {
        DataSet ds = null;
        try
        {
            ds = new DataSet();
            objOPMisDAL = new OPMisDAL();
            ds = objOPMisDAL.TPACasevolume(entitycode, RequestType, dateQuery, ToDate, FromDate, timetype);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return ds;
    }

    public DataTable TPABillMIS(string RequestType, string dateQuery, string ToDate, string FromDate, string hospcode, string tpacode, string timetype)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            objOPMisDAL = new OPMisDAL();
            dt = objOPMisDAL.TPABillMIS(RequestType, dateQuery, ToDate, FromDate, hospcode, tpacode, timetype);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable HospitalBillMIS(string RequestType, string dateQuery, string ToDate, string FromDate, string hospcode, string tpacode, string timetype)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            objOPMisDAL = new OPMisDAL();
            dt = objOPMisDAL.HospitalBillMIS(RequestType, dateQuery, ToDate, FromDate, hospcode, tpacode, timetype);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable PaqckageMIS(string entitycode, string entitytype, string tpazone, string TpaCode, string hospcode, string InsCode, string FromDate, string ToDate, string ValidDate, string IsDcPreauthEnable)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            objOPMisDAL = new OPMisDAL();
            dt = objOPMisDAL.PaqckageMIS(entitycode, entitytype, tpazone, TpaCode, hospcode, InsCode, FromDate, ToDate, ValidDate, IsDcPreauthEnable);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable ExpandMIS(string entitycode, string entitytype, string msssg, string str1, string str2, string tpazone, string Age1, string Age2, string TAT, string FamilyType, string CardType, string GroupID, string BranchZone, string BranchCode, string PolicyType, string Corporate, string MembType, string status, string Village, string District, string Gender, string TpaCode, string hospcode, string InsCode, string AgentCode, string FromDate, string ToDate, string ValidDate, string viewname, string reqtype, string timetype, string userrole)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            objOPMisDAL = new OPMisDAL();
            dt = objOPMisDAL.ExpandMIS(entitycode, entitytype, msssg, str1, str2, tpazone, Age1, Age2, TAT, FamilyType, CardType, GroupID, BranchZone, BranchCode, PolicyType, Corporate, MembType, status, Village, District, Gender, TpaCode, hospcode, InsCode, AgentCode, FromDate, ToDate, ValidDate, viewname, reqtype, timetype, userrole);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable GenerateDefaultDiagnosticCenterReport(string entitycode,string requesttype)
    {
        DataTable dt = null;
        try
        {
            objOPMisDAL = new OPMisDAL();
            dt = objOPMisDAL.GenerateDefaultDiagnosticCenterReport(entitycode, requesttype);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable GenerateDefaultOPTPAReport(string entitycode, string IsDcPreauthEnable, string userrole)
    {
        DataTable dt = null;
        try
        {
            objOPMisDAL = new OPMisDAL();
            dt = objOPMisDAL.GenerateDefaultOPTPAReport(entitycode, IsDcPreauthEnable, userrole);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable GenerateMIS(string module, string entitytype, string entitycode, string hospCode, string userrole, string insurance, string tpaZone, string status, string gender, string village, string district, string familyType, string cardType, string subCategory, string dischargeType, string ageFrom, string ageTo, string dateType, string tatFrom, string tatTo, string fromDate, string toDate)
    {
        DataTable dt = null;
        try
        {
            objOPMisDAL = new OPMisDAL();
            dt = objOPMisDAL.GenerateMIS(module, entitytype, entitycode, hospCode, userrole, insurance, tpaZone, status, gender, village, district, familyType, cardType, subCategory, dischargeType, ageFrom, ageTo, dateType, tatFrom, tatTo, fromDate, toDate);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable ExpandedMIS(string module, string entitytype, string entitycode, string hospCode, string userrole, string insurance, string tpaZone, string status, string gender, string village, string district, string familyType, string cardType, string subCategory, string dischargeType, string ageFrom, string ageTo, string dateType, string tatFrom, string tatTo, string fromDate, string toDate)
    {
        DataTable dt = null;
        try
        {
            objOPMisDAL = new OPMisDAL();
            dt = objOPMisDAL.ExpandedMIS(module, entitytype, entitycode, hospCode, userrole, insurance, tpaZone, status, gender, village, district, familyType, cardType, subCategory, dischargeType, ageFrom, ageTo, dateType, tatFrom, tatTo, fromDate, toDate);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataSet CasevolumeMis(string RequestType, string entitytype, string entitycode, string hospCode, string dateType, string fromDate, string toDate)
    {
        DataSet ds = null;
        try
        {
            objOPMisDAL = new OPMisDAL();
            ds = objOPMisDAL.CasevolumeMis(RequestType, entitytype, entitycode, hospCode, dateType, fromDate, toDate);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return ds;
    }
    #endregion
}
