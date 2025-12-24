using System;
using System.Data;
using System.Web;

public class MISBAL
{
    #region PRIVATE FIELDS
    MISDAL MISDAL = new MISDAL();
    #endregion

    #region CONSTRUCTOR
    public MISBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public void InsertMISDownloadTrail(MISDownloadTrailBO BO)
    {
        try
        {
            MISDAL.InsertMISDownloadTrail(BO);
        }
        catch (Exception ex)
        {
            throw ex;
        }

    }
    #region GRAPHMIS
    public DataTable CreatepayerGraphs(string entitycode, string BranchZone, string BranchCode, string PolicyType, string Corporate, string MembType, string STATUS, string FromDate, string ToDate, string viewname, string condition, string dateQuery)
    {
        DataTable dt = null;
        try
        {
            dt = MISDAL.CreatepayerGraphs(entitycode, BranchZone, BranchCode, PolicyType, Corporate, MembType, STATUS, FromDate, ToDate, viewname, condition, dateQuery);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable CaseVolumePieChart(string entitycode, string entitytype, string RequestType, string TPACode, string status, string hospcode, string FromDate, string ToDate, string condition, string dateQuery)
    {
        DataTable dt = null;
        try
        {
            dt = MISDAL.CaseVolumePieChart(entitycode, entitytype, RequestType, TPACode, status, hospcode, FromDate,  ToDate,condition, dateQuery);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable CaseVolumeBarGraph(string entitycode, string entitytype, string RequestType, string TPACode, string status, string hospcode, string FromDate, string ToDate, string dateQuery)
    {
        DataTable dt = null;
        try
        {
            dt = MISDAL.CaseVolumeBarGraph(entitycode, entitytype, RequestType, TPACode, status, hospcode, FromDate, ToDate, dateQuery);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable TATLineGraph(string entitycode, string entitytype, string RequestType, string TPACode, string status, string hospcode, string FromDate, string ToDate, string dateQuery)
    {
        DataTable dt = null;
        try
        {
            dt = MISDAL.TATLineGraph(entitycode, entitytype, RequestType, TPACode, status, hospcode, FromDate, ToDate, dateQuery);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable TATVLineGraph(string entitycode, string entitytype, string RequestType, string TPACode, string status, string hospcode, string FromDate, string ToDate, string dateQuery, string getview)
    {

        DataTable dt = null;
        try
        {
            dt = MISDAL.TATVLineGraph(entitycode, entitytype, RequestType, TPACode, status, hospcode, FromDate, ToDate, dateQuery,dateQuery);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable CreateBillTandAChart(string entitycode, string entitytype, string RequestType, string TPACode, string status, string hospcode, string FromDate, string ToDate, string dateQuery)
    {
        DataTable dt = null;
        try
        {
            dt = MISDAL.CreateBillTandAChart(entitycode, entitytype, RequestType, TPACode, status,hospcode, FromDate, ToDate,dateQuery);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable CreateAgeGroupWiseChart(string entitycode, string entitytype, string RequestType, string TPACode, string status, string hospcode, string FromDate, string ToDate, string datequery)
    {
        DataTable dt = null;
        try
        {
            dt = MISDAL.CreateAgeGroupWiseChart(entitycode, entitytype, RequestType, TPACode, status, hospcode, FromDate, ToDate, datequery);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable CreateGenderwiseChart(string entitycode, string entitytype, string RequestType, string TPACode, string status, string hospcode, string FromDate, string ToDate, string datequery)
    {
        DataTable dt = null;
        try
        {
            dt = MISDAL.CreateGenderwiseChart(entitycode, entitytype, RequestType, TPACode, status, hospcode, FromDate, ToDate, datequery);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;

    }

    public DataTable CaseVolumeVP(string Reqtype, string status, string hospcode, string FromDate, string ToDate, string datequery, string view)
    {
        DataTable dt = null;
        try
        {
            dt = MISDAL.CaseVolumeVP(Reqtype, status, hospcode, FromDate, ToDate, datequery, view);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;

    }
    #region PPNPIECHARTZOOMIN MIS
    public DataTable GenerateGraph(string entitytype, string entitycode, string tpacode, string clicktype, string clickvalue, string RequestType, string status, string hospcode, string FromDate, string ToDate, string datequery)
    {
        DataTable dt = null;
        try
        {
            dt = MISDAL.GenerateGraph(entitytype,entitycode,tpacode, clicktype, clickvalue, RequestType, status,hospcode, FromDate, ToDate, datequery);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }
    #endregion

    #region MISBarHistogram
    public DataTable GenerateGraphBarHist(string entitycode, string entitytype, string requesttype, string tpacode, string status, string hospcode, string fromdate, string todate)
    {

        DataTable dt = null;
        try
        {
            dt = MISDAL.GenerateGraphBarHist(entitycode, entitytype, requesttype, tpacode, status, hospcode, fromdate, todate);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }
    #endregion

    #region Zonewisegraph
    public DataTable GenerateGraphZonewise(string entitycode, string BranchCode, string PolicyType, string Membertype, string Corporate, string status, string fromdate, string todate, string clickvalue, string viewname)
    {
        DataTable dt = null;
        try
        {
            dt = MISDAL.GenerateGraphZonewise(entitycode, BranchCode, PolicyType, Membertype, Corporate, status, fromdate, todate, clickvalue, viewname);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;

    }
    #endregion

    #region Corporategraph
    public DataTable GenerateCorporategraph(string entitycode,string PayerZone, string BranchCode, string PolicyType, string Membertype, string Corporate, string MemberStatus, string fromdate, string todate, string clickvalue, string viewname)
    {
        DataTable dt = null;
        try
        {
            dt = MISDAL.GenerateCorporategraph(entitycode, PayerZone, BranchCode, PolicyType, Membertype, Corporate, MemberStatus, fromdate, todate, clickvalue, viewname);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }
    public string corporatename(string clickvalue)
    {
        string Corporatename = "";
        try
        {
            Corporatename = MISDAL.corporatename(clickvalue);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return Corporatename;
    }

     #endregion

    #region PolicyTypeGraph
    public DataTable GeneratePolicyTypeGraph(string entitycode, string PayerZone, string BranchCode, string PolicyType, string Membertype, string Corporate, string MemberStatus, string fromdate, string todate, string clickvalue)
    {
        DataTable dt = null;
        try
        {
            dt = MISDAL.GeneratePolicyTypeGraph(entitycode, PayerZone, BranchCode, PolicyType, Membertype, Corporate, MemberStatus, fromdate, todate, clickvalue);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }
    public string policyname(string clickvalue)
    {
        string  policyname= "";
        try
        {
            policyname = MISDAL.policyname(clickvalue);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return policyname;
    }
    #endregion

    #region BranchwiseGraph
    public DataTable GenerateBranchwiseGraph(string entitycode, string PayerZone, string BranchCode, string PolicyType, string Membertype, string Corporate, string MemberStatus, string fromdate, string todate, string clickvalue, string viewname)
    {
        DataTable dt = null;
        try
        {
            dt = MISDAL.GenerateBranchwiseGraph(entitycode, PayerZone, BranchCode, PolicyType, Membertype, Corporate, MemberStatus, fromdate, todate, clickvalue,viewname);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;

    }
    public string Branchname(string clickvalue)
    {
        string Branchname = "";
        try
        {
            Branchname = MISDAL.Branchname(clickvalue);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return Branchname;
    }
     #endregion

    #region MemberHistogram
    public DataTable GenerateMemberHistogram(string entitycode, string PayerZone, string BranchCode, string PolicyType, string apptype, string Corporate, string MemberStatus, string fromdate, string todate, string Membertype)
    {
        DataTable dt = null;
        try
        {
            dt = MISDAL.GenerateMemberHistogram(entitycode, PayerZone, BranchCode, PolicyType, apptype, Corporate, MemberStatus, fromdate, todate, Membertype);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }
    #endregion
    #endregion

    #region HighEnd MIS

    public DataTable GenerateDefaultTPAReport(string entitycode, string viewname)
    {
        DataTable dt = null;
        try
        {
            dt = MISDAL.GenerateDefaultTPAReport(entitycode, viewname);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }
    public DataTable GenerateDefaultTPAReportNew(string entitycode, string viewname)
    {
        DataTable dt = null;
        try
        {
            dt = MISDAL.GenerateDefaultTPAReportNew(entitycode, viewname);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable SearchMISReport(string entitycode, string entitytype, string msssg, string str1, string str2, string tpazone, string Age1, string Age2, string TAT, string FamilyType, string CardType, string GroupID, string BranchZone, string BranchCode, string PolicyType, string Corporate, string MembType, string status, string Village, string District, string Gender, string TpaCode, string hospcode, string InsCode, string AgentCode, string FromDate, string ToDate, string ValidDate, string viewname, string reqtype, string timetype, string DischargeType, string category, string reportType)
    {
        DataTable globalDataTable = null;
        try
        {
            globalDataTable = MISDAL.SearchMISReport(entitycode, entitytype, msssg, str1, str2, tpazone, Age1, Age2, TAT, FamilyType, CardType, GroupID, BranchZone, BranchCode, PolicyType, Corporate, MembType, status, Village, District, Gender, TpaCode, hospcode, InsCode, AgentCode, FromDate, ToDate, ValidDate, viewname, reqtype, timetype, DischargeType, category, reportType);

        }
        catch (Exception ex)
        {
            throw ex;
        }
        return globalDataTable;
    }

    public DataTable SearchMISReportNew(string entitycode, string entitytype, string msssg, string str1, string str2, string tpazone, string Age1, string Age2, string TAT, string FamilyType, string CardType, string GroupID, string BranchZone, string BranchCode, string PolicyType, string Corporate, string MembType, string status, string Village, string District, string Gender, string TpaCode, string hospcode, string InsCode, string AgentCode, string FromDate, string ToDate, string ValidDate, string viewname, string reqtype, string timetype, string DischargeType, string category, string reportType)
    {
        DataTable globalDataTable = null;
        try
        {
            globalDataTable = MISDAL.SearchMISReportNew(entitycode, entitytype, msssg, str1, str2, tpazone, Age1, Age2, TAT, FamilyType, CardType, GroupID, BranchZone, BranchCode, PolicyType, Corporate, MembType, status, Village, District, Gender, TpaCode, hospcode, InsCode, AgentCode, FromDate, ToDate, ValidDate, viewname, reqtype, timetype, DischargeType, category, reportType);

        }
        catch (Exception ex)
        {
            throw ex;
        }
        return globalDataTable;
    }

    public DataTable ExpandMIS(string entitycode, string entitytype, string msssg, string str1, string str2, string tpazone, string Age1, string Age2, string TAT, string FamilyType, string CardType, string GroupID, string BranchZone, string BranchCode, string PolicyType, string Corporate, string MembType, string status, string Village, string District, string Gender, string TpaCode, string hospcode, string InsCode, string AgentCode, string FromDate, string ToDate, string ValidDate, string viewname, string reqtype, string timetype, string category, string reportType)
    {
        DataTable dt = null;
        try
        {
            dt = MISDAL.ExpandMIS(entitycode, entitytype, msssg, str1, str2, tpazone, Age1, Age2, TAT, FamilyType, CardType, GroupID, BranchZone, BranchCode, PolicyType, Corporate, MembType, status, Village, District, Gender, TpaCode, hospcode, InsCode, AgentCode, FromDate, ToDate, ValidDate, viewname, reqtype, timetype, category, reportType);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }
    #endregion

    #endregion
}
