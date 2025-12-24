using System;
using System.Data;
using System.Data.OleDb;
using System.Configuration;
using System.Data.SqlClient;

public class MemberClaimDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConn2"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public MemberClaimDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PRIVATE FIELDS
    public DataTable FillClaims(string status, string memberid)
    {
        DataTable dt = new DataTable();
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        string strQry = string.Empty;
        try
        {
            if (status == "Processed")
            {
                strQry = "SELECT a.REFNO,PR_NAME,HOSPNAME,TPAZONE,PR_TPAID,TOTALAPPAMOUNT,CLAIMAPPAMOUNT,CLAIMSTATUS,CONVERT(VARCHAR,CLAIMSUBTIME,113) CLAIMSUBTIME,CONVERT(VARCHAR,CLAIMPROTIME,113) CLAIMPROTIME,CLAIMAPPROVER,CLAIM_REMARKS FROM PATIENTINFODETAILS a,TPADETAILS b,HOSPDETAILS c WHERE a.refno=b.refno AND a.refno=c.refno AND PR_TPAID=? AND CLAIMSTATUS<>? AND CLAIMRESPSTATUS IS NOT NULL";
            }
            else if (status == "UnProcessed")
            {
                strQry = "SELECT a.REFNO,PR_NAME,HOSPNAME,TPAZONE,PR_TPAID,TOTALAPPAMOUNT,CLAIMAPPAMOUNT,CLAIMSTATUS,CONVERT(VARCHAR,CLAIMSUBTIME,113) CLAIMSUBTIME,CONVERT(VARCHAR,CLAIMPROTIME,113) CLAIMPROTIME,CLAIMAPPROVER,CLAIM_REMARKS FROM PATIENTINFODETAILS a,TPADETAILS b,HOSPDETAILS c WHERE a.refno=b.refno AND a.refno=c.refno AND PR_TPAID=? AND CLAIMSTATUS<>? AND CLAIMRESPSTATUS IS NULL";
            }
            else
            {
                strQry = "SELECT a.REFNO,PR_NAME,HOSPNAME,TPAZONE,PR_TPAID,TOTALAPPAMOUNT,CLAIMAPPAMOUNT,CLAIMSTATUS,CONVERT(VARCHAR,CLAIMSUBTIME,113) CLAIMSUBTIME,CONVERT(VARCHAR,CLAIMPROTIME,113) CLAIMPROTIME,CLAIMAPPROVER,CLAIM_REMARKS FROM PATIENTINFODETAILS a,TPADETAILS b,HOSPDETAILS c WHERE a.refno=b.refno AND a.refno=c.refno AND PR_TPAID=? AND CLAIMSTATUS<>?";
            }
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("@vPR_TPAID", memberid);
            cmd.Parameters.AddWithValue("@vCLAIMSTATUS", "UNSUBMITTED");
            da = new OleDbDataAdapter(cmd);
            da.Fill(dt);

        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (da != null) da.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable GenerateSearchReport(string entitycode, string entitytype, string Age1, string Age2, string FamilyType, string CardType, string GroupID, string BranchZone, string BranchCode, string PolicyType, string Corporate, string MembType, string status, string Village, string District, string Gender, string TpaCode, string InsCode, string AgentCode, string FromDate, string ToDate)
    {
        DataTable globalDataTable=null;
        OleDbCommand cmd=null;
        OleDbDataAdapter adpt = null;

        try
        {
        string condition = "";
        string condition1 = "";
        string commonquery = "";
        string dateQuery = "";
         
        int totalcnt = 15;

        if (BranchZone.Length > 0)
        {
            condition += " AND BRANCHZONE=?";
        }
        if (BranchCode.Length > 0)
        {
            condition += " AND BRANCHCODE=?";
        }
        if (PolicyType.Length > 0)
        {
            condition += " AND POLICYTYPE=?";
        }
        if (Corporate.Length > 0)
        {
            condition += " AND CORPORATE=?";
        }
        if (MembType.Length > 0)
        {
            condition += " AND MEMBTYPE=?";
        }
        if (status.Length > 0)
        {
            condition += " AND a.STATUS=?";
        }
        if (Village.Length > 0)
        {
            condition += " AND MEMB_VILLAGE=?";
        }
        if (District.Length > 0)
        {
            condition += " AND MEMB_DISTRICT=?";
        }
        if (Gender.Length > 0)
        {
            condition += " AND GENDER =? ";
        }
        if (entitycode.Length > 0)
        {
            condition += " AND a.ENTITYCODE =? ";
        }
        if (InsCode.Length > 0)
        {
            condition += " AND INSCOMPCODE =? ";
        }
        if (AgentCode.Length > 0)
        {
            condition += " AND AGENTCODE=?";
        }

        if (Age1.Length > 0 && Age2.Length > 0)
        {
            condition1 += " AND (CASE WHEN CHARINDEX('Years',age)='4' THEN REPLACE(REPLACE(REPLACE(age,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',age)='3' THEN '0' + REPLACE(REPLACE(REPLACE(age,'Years',''),'Days',''),'Months','') ELSE CASE WHEN CHARINDEX('Years',age)='0' THEN '0' END END END) between ''+?+'' and ''+?+'' ";
        }
        if (FamilyType.Length > 0)
        {
            condition1 += " AND y.familytype=? ";
        }
        if (CardType.Length > 0)
        {
            condition1 += " AND y.cardtype=? ";
        }
        if (GroupID.Length > 0)
        {
            condition1 += " AND y.GROUPID=?";
        }
        if ((FromDate.ToString().Length == 10) && (ToDate.ToString().Length == 10) && (FromDate.ToString().Contains("/")) && (ToDate.ToString().Contains("/")))
        {
           
           dateQuery = @" and b.POLICY_SDATE between convert(date,?,103) and  convert(date,?,103)";
        }
        
        switch (entitytype)
        {
            case "T":
                commonquery = @"SELECT top 15 MEMBERNAME, MEMBERID, GENDER,AGE, MEMBTYPE, POLICYNO,MEMB_MOB,BRANCHZONE,BRANCHNAME,AGENTNAME,POLICYTYPE,POLICYPREMIUM,CASHLESSCOUNT,IPCOUNT,OPCOUNT,SPCOUNT,TOTALREIMBCOUNT,(ISNULL (CASHLESSCOUNT,0)+ISNULL (TOTALREIMBCOUNT,0))TOTALCLAIMS,CASHLESSAMOUNT,IPAMOUNT,OPAMOUNT,SPAMOUNT,TOTALREIMBAMOUNT,(ISNULL (CASHLESSAMOUNT,0)+ISNULL(TOTALREIMBAMOUNT,0)) claimamount,STATUS,POLICY_CLOSEDATE,dateorder1,NEXTPREMDATE,MEMB_DISTRICT,MEMB_VILLAGE,'' agegroup,familytype,cardtype,groupid,groupname,entitycode FROM (SELECT ab.*,IPCOUNT,OPCOUNT,SPCOUNT,(IPCOUNT+OPCOUNT+SPCOUNT) TOTALREIMBCOUNT,IPAMOUNT,OPAMOUNT,SPAMOUNT,(IPAMOUNT+OPAMOUNT+SPAMOUNT) TOTALREIMBAMOUNT FROM (SELECT a.MEMBERID,a.MEMBERNAME,GENDER,AGE,b.MEMBTYPE,b.POLICYNO,a.MEMB_MOB,a.BRANCHZONE,a.BRANCHNAME,a.AGENTNAME,c.policyname POLICYTYPE,b.POLICYPREMIUM,a.STATUS,a.entitycode,Convert(varchar,b.POLICY_CLOSEDATE,103) POLICY_CLOSEDATE,Convert(varchar,b.POLICY_CLOSEDATE ,103) dateorder1,(case b.PREM_FREQUENCY when 'Monthly' then Convert(varchar,dateadd(day,30, Convert(datetime,FIRST_PREMDATE,103)),103) when 'Quarterly' then Convert(varchar,dateadd(day ,90 ,Convert(datetime,FIRST_PREMDATE,103)),103) when'Half Yearly' then Convert(varchar,dateadd(day ,180,Convert(datetime,FIRST_PREMDATE,103)),103) when 'Yearly' then Convert(varchar,dateadd(day,365,Convert(datetime,FIRST_PREMDATE,103)),103) else '' end)NEXTPREMDATE,MEMB_DISTRICT,MEMB_VILLAGE,y.familytype,y.cardtype,y.groupid,y.groupname FROM PAYER_MEMBDEMOGRAPHIC a,PAYER_MEMBPOLICY b LEFT OUTER JOIN PAYER_MEMEBRPOLICY_INFO y ON(B.POLICYNO=y.POLICYNO AND Y.ENTITYCODE=?), PAYER_POLICY c WHERE a.MEMBERID=b.MEMBERID AND b.POLICYTYPE=c.POLICYID AND a.ENTITYCODE=? " + condition + " " + dateQuery + "  " + condition1 + ")ab LEFT OUTER JOIN (SELECT PR_TPAID,SUM(cast( IPCOUNT as int)) IPCOUNT,SUM(cast(OPCOUNT as int)) OPCOUNT,SUM(cast(SPCOUNT as int)) SPCOUNT,SUM(cast(IPAMOUNT as int)) IPAMOUNT,SUM(cast(OPAMOUNT as int)) OPAMOUNT,SUM(cast(SPAMOUNT as int)) SPAMOUNT, MAX(tpacode) tpacode FROM (SELECT pr_tpacode tpacode,PR_TPAID,(case CLAIMTYPE when 'IP' then '1' else '0' end)IPCOUNT, (case CLAIMTYPE when 'OP' then '1' else '0' end)OPCOUNT, (case CLAIMTYPE when 'SP' then '1' else '0' end) SPCOUNT, (case CLAIMTYPE when 'IP' then totalappamount else 0 end) IPAMOUNT, (case CLAIMTYPE when 'OP' then totalappamount else '0' end)OPAMOUNT, (case CLAIMTYPE when 'SP' then totalappamount else 0 end)SPAMOUNT FROM CLAIM_REIMBURSE WHERE pr_tpacode=? )cr GROUP BY PR_TPAID) bc ON(ab.entitycode=bc.tpacode AND ab.MEMBERID=bc.PR_TPAID)) xyz LEFT OUTER JOIN (SELECT MAX(tpacode) tpacode,COUNT(a.refno) CASHLESSCOUNT,PR_TPAID,SUM(claimappamount) CASHLESSAMOUNT FROM PATIENTINFODETAILS a,TPADETAILS b,HOSPDETAILS c WHERE a.refno=b.refno AND a.refno=c.refno AND TPACODE=? GROUP BY PR_TPAID) uvw ON(xyz.entitycode=uvw.tpacode AND xyz.MEMBERID=uvw.PR_TPAID) ORDER BY MEMBERNAME ASC"; 
                //commonquery = @"SELECT MEMBERID,MEMBERNAME,GENDER,AGE,MEMBTYPE,POLICYNO,MEMB_MOB,BRANCHZONE,BRANCHNAME,AGENTNAME,POLICYTYPE,POLICYPREMIUM,CASHLESSCOUNT,IPCOUNT,OPCOUNT,SPCOUNT,TOTALREIMBCOUNT,(ISNULL(CASHLESSCOUNT,0)+ISNULL(TOTALREIMBCOUNT,0)) TOTALCLAIMS, CASHLESSAMOUNT,IPAMOUNT,OPAMOUNT,SPAMOUNT,TOTALREIMBAMOUNT,(ISNULL(CASHLESSAMOUNT,0)+ISNULL(TOTALREIMBAMOUNT,0)) claimamount, STATUS,POLICY_CLOSEDATE,dateorder1,NEXTPREMDATE,MEMB_DISTRICT,MEMB_VILLAGE,'' agegroup,familytype,cardtype,groupid,groupname,entitycode FROM (SELECT ab.*,IPCOUNT,OPCOUNT,SPCOUNT,(IPCOUNT+OPCOUNT+SPCOUNT) TOTALREIMBCOUNT,IPAMOUNT,OPAMOUNT,SPAMOUNT,(IPAMOUNT+OPAMOUNT+SPAMOUNT) TOTALREIMBAMOUNT FROM (SELECT a.MEMBERID,a.MEMBERNAME,GENDER,AGE,b.MEMBTYPE,b.POLICYNO,a.MEMB_MOB,a.BRANCHZONE,a.BRANCHNAME,a.AGENTNAME,c.policyname POLICYTYPE,b.POLICYPREMIUM,a.STATUS,a.entitycode,TO_CHAR(b.POLICY_CLOSEDATE,'dd/MM/yyyy') POLICY_CLOSEDATE,b.POLICY_CLOSEDATE dateorder1,DECODE(b.PREM_FREQUENCY,'Monthly',TO_CHAR(FIRST_PREMDATE+30,'dd/MM/yyyy'),'Quarterly',TO_CHAR(FIRST_PREMDATE+90,'dd/MM/yyyy'),'Half Yearly',TO_CHAR(FIRST_PREMDATE+180,'dd/MM/yyyy'),'Yearly',TO_CHAR(FIRST_PREMDATE+365,'dd/MM/yyyy'),'') NEXTPREMDATE,MEMB_DISTRICT,MEMB_VILLAGE,y.familytype,y.cardtype,y.groupid,y.groupname FROM PAYER_MEMBDEMOGRAPHIC a,PAYER_MEMBPOLICY b LEFT OUTER JOIN PAYER_MEMEBRPOLICY_INFO y ON(B.POLICYNO=y.POLICYNO AND Y.ENTITYCODE=? ), PAYER_POLICY c WHERE a.MEMBERID=b.MEMBERID AND b.POLICYTYPE=c.POLICYID AND a.ENTITYCODE=? " + condition + " " + dateQuery + "  " + condition1 + ")ab LEFT OUTER JOIN (SELECT PR_TPAID,SUM(IPCOUNT) IPCOUNT,SUM(OPCOUNT) OPCOUNT,SUM(SPCOUNT) SPCOUNT,SUM(IPAMOUNT) IPAMOUNT,SUM(OPAMOUNT) OPAMOUNT,SUM(SPAMOUNT) SPAMOUNT, MAX(tpacode) tpacode FROM (SELECT pr_tpacode tpacode,PR_TPAID,DECODE(CLAIMTYPE,'IP',1,0) IPCOUNT,DECODE(CLAIMTYPE,'OP',1,0) OPCOUNT,DECODE(CLAIMTYPE,'SP',1,0) SPCOUNT,DECODE(CLAIMTYPE,'IP',totalappamount,0) IPAMOUNT,DECODE(CLAIMTYPE,'OP',totalappamount,0) OPAMOUNT,DECODE(CLAIMTYPE,'SP',totalappamount,0) SPAMOUNT FROM CLAIM_REIMBURSE WHERE pr_tpacode=?) GROUP BY PR_TPAID) bc ON(ab.entitycode=bc.tpacode AND ab.MEMBERID=bc.PR_TPAID)) xyz LEFT OUTER JOIN (SELECT MAX(tpacode) tpacode,COUNT(a.refno) CASHLESSCOUNT,PR_TPAID,SUM(claimappamount) CASHLESSAMOUNT FROM PATIENTINFODETAILS a,TPADETAILS b,HOSPDETAILS c WHERE a.refno=b.refno AND a.refno=c.refno AND TPACODE=? GROUP BY PR_TPAID) uvw ON(xyz.entitycode=uvw.tpacode AND xyz.MEMBERID=uvw.PR_TPAID) WHERE ROWNUM < " + totalcnt + "  ORDER BY MEMBERNAME ASC ";
                break;
            case "I":
                commonquery = @"SELECT top 15 MEMBERNAME,MEMBERID,GENDER,AGE,MEMBTYPE,POLICYNO,MEMB_MOB,BRANCHZONE,BRANCHNAME,AGENTNAME,POLICYTYPE,POLICYPREMIUM,CASHLESSCOUNT,IPCOUNT,OPCOUNT,SPCOUNT,TOTALREIMBCOUNT,(ISNULL(CASHLESSCOUNT,0)+ISNULL(TOTALREIMBCOUNT,0)) TOTALCLAIMS, CASHLESSAMOUNT,IPAMOUNT,OPAMOUNT,SPAMOUNT,TOTALREIMBAMOUNT,(ISNULL(CASHLESSAMOUNT,0)+ISNULL(TOTALREIMBAMOUNT,0)) claimamount, STATUS,POLICY_CLOSEDATE,dateorder1,NEXTPREMDATE,MEMB_DISTRICT,MEMB_VILLAGE,'' agegroup,familytype,cardtype,groupid,groupname,entitycode,INSCOMPCODE FROM(SELECT ab.*,IPCOUNT,OPCOUNT,SPCOUNT,(IPCOUNT+OPCOUNT+SPCOUNT) TOTALREIMBCOUNT,IPAMOUNT,OPAMOUNT,SPAMOUNT,(IPAMOUNT+OPAMOUNT+SPAMOUNT) TOTALREIMBAMOUNT FROM ( SELECT a.MEMBERID,a.MEMBERNAME,GENDER,AGE,b.MEMBTYPE,b.POLICYNO,a.MEMB_MOB,a.BRANCHZONE,a.BRANCHNAME,a.AGENTNAME,c.policyname POLICYTYPE,b.POLICYPREMIUM,a.STATUS,a.entitycode,INSCOMPCODE,Convert(varchar,b.POLICY_CLOSEDATE,103) POLICY_CLOSEDATE,b.POLICY_CLOSEDATE dateorder1,(case b.PREM_FREQUENCY when 'Monthly' then Convert(varchar,dateadd(day,30, Convert(datetime,FIRST_PREMDATE,103)),103) when 'Quarterly' then Convert(varchar,dateadd(day ,90 ,Convert(datetime,FIRST_PREMDATE,103)),103) when'Half Yearly' then Convert(varchar,dateadd(day ,180,Convert(datetime,FIRST_PREMDATE,103)),103) when 'Yearly' then Convert(varchar,dateadd(day,365,Convert(datetime,FIRST_PREMDATE,103)),103) else '' end)NEXTPREMDATE,MEMB_DISTRICT,MEMB_VILLAGE,y.familytype,y.cardtype,y.groupid,y.groupname FROM PAYER_MEMBDEMOGRAPHIC a,PAYER_MEMBPOLICY b LEFT OUTER JOIN PAYER_MEMEBRPOLICY_INFO y ON(B.POLICYNO=y.POLICYNO AND Y.INSURANCE=? ), PAYER_POLICY c WHERE a.MEMBERID=b.MEMBERID AND b.POLICYTYPE=c.POLICYID AND INSCOMPCODE=? " + condition + " " + dateQuery + " " + condition1 + " )ab LEFT OUTER JOIN (SELECT PR_TPAID,SUM(cast( IPCOUNT as int)) IPCOUNT,SUM(cast(OPCOUNT as int)) OPCOUNT,SUM(cast(SPCOUNT as int)) SPCOUNT,SUM(cast(IPAMOUNT as int)) IPAMOUNT,SUM(cast(OPAMOUNT as int)) OPAMOUNT,SUM(cast(SPAMOUNT as int)) SPAMOUNT, MAX(tpacode) tpacode FROM (SELECT pr_tpacode tpacode,PR_TPAID,(case CLAIMTYPE when 'IP' then '1' else '0' end)IPCOUNT, (case CLAIMTYPE when 'OP' then '1' else '0' end)OPCOUNT, (case CLAIMTYPE when 'SP' then '1' else '0' end) SPCOUNT, (case CLAIMTYPE when 'IP' then totalappamount else 0 end) IPAMOUNT, (case CLAIMTYPE when 'OP' then totalappamount else '0' end)OPAMOUNT, (case CLAIMTYPE when 'SP' then totalappamount else 0 end)SPAMOUNT FROM CLAIM_REIMBURSE WHERE PR_INSCOMP=?)cr GROUP BY PR_TPAID) bc ON(ab.entitycode=bc.tpacode AND ab.MEMBERID=bc.PR_TPAID)) xyz LEFT OUTER JOIN (SELECT MAX(tpacode) tpacode,COUNT(a.refno) CASHLESSCOUNT,PR_TPAID,SUM(claimappamount) CASHLESSAMOUNT FROM PATIENTINFODETAILS a,TPADETAILS b,HOSPDETAILS c WHERE a.refno=b.refno AND a.refno=c.refno AND PR_INSCOMP=? GROUP BY PR_TPAID) uvw ON(xyz.entitycode=uvw.tpacode AND xyz.MEMBERID=uvw.PR_TPAID)   ORDER BY MEMBERNAME ASC ";
                //commonquery = @"SELECT MEMBERID,MEMBERNAME,GENDER,AGE,MEMBTYPE,POLICYNO,MEMB_MOB,BRANCHZONE,BRANCHNAME,AGENTNAME,POLICYTYPE,POLICYPREMIUM,CASHLESSCOUNT,IPCOUNT,OPCOUNT,SPCOUNT,TOTALREIMBCOUNT,(ISNULL(CASHLESSCOUNT,0)+ISNULL(TOTALREIMBCOUNT,0)) TOTALCLAIMS, CASHLESSAMOUNT,IPAMOUNT,OPAMOUNT,SPAMOUNT,TOTALREIMBAMOUNT,(ISNULL(CASHLESSAMOUNT,0)+ISNULL(TOTALREIMBAMOUNT,0)) claimamount, STATUS,POLICY_CLOSEDATE,dateorder1,NEXTPREMDATE,MEMB_DISTRICT,MEMB_VILLAGE,'' agegroup,familytype,cardtype,groupid,groupname,entitycode,INSCOMPCODE FROM (SELECT ab.*,IPCOUNT,OPCOUNT,SPCOUNT,(IPCOUNT+OPCOUNT+SPCOUNT) TOTALREIMBCOUNT,IPAMOUNT,OPAMOUNT,SPAMOUNT,(IPAMOUNT+OPAMOUNT+SPAMOUNT) TOTALREIMBAMOUNT FROM (SELECT a.MEMBERID,a.MEMBERNAME,GENDER,AGE,b.MEMBTYPE,b.POLICYNO,a.MEMB_MOB,a.BRANCHZONE,a.BRANCHNAME,a.AGENTNAME,c.policyname POLICYTYPE,b.POLICYPREMIUM,a.STATUS,a.entitycode,INSCOMPCODE,Convert(varchar,b.POLICY_CLOSEDATE,103) POLICY_CLOSEDATE,b.POLICY_CLOSEDATE dateorder1,DECODE(b.PREM_FREQUENCY,'Monthly',TO_CHAR(FIRST_PREMDATE+30,'dd/MM/yyyy'),'Quarterly',TO_CHAR(FIRST_PREMDATE+90,'dd/MM/yyyy'),'Half Yearly',TO_CHAR(FIRST_PREMDATE+180,'dd/MM/yyyy'),'Yearly',TO_CHAR(FIRST_PREMDATE+365,'dd/MM/yyyy'),'') NEXTPREMDATE,MEMB_DISTRICT,MEMB_VILLAGE,y.familytype,y.cardtype,y.groupid,y.groupname FROM PAYER_MEMBDEMOGRAPHIC a,PAYER_MEMBPOLICY b LEFT OUTER JOIN PAYER_MEMEBRPOLICY_INFO y ON(B.POLICYNO=y.POLICYNO AND Y.INSURANCE=? ), PAYER_POLICY c WHERE a.MEMBERID=b.MEMBERID AND b.POLICYTYPE=c.POLICYID AND INSCOMPCODE=? " + condition + " " + dateQuery + " " + condition1 + " )ab LEFT OUTER JOIN (SELECT PR_TPAID,SUM(IPCOUNT) IPCOUNT,SUM(OPCOUNT) OPCOUNT,SUM(SPCOUNT) SPCOUNT,SUM(IPAMOUNT) IPAMOUNT,SUM(OPAMOUNT) OPAMOUNT,SUM(SPAMOUNT) SPAMOUNT, MAX(tpacode) tpacode FROM (SELECT pr_tpacode tpacode,PR_TPAID,DECODE(CLAIMTYPE,'IP',1,0) IPCOUNT,DECODE(CLAIMTYPE,'OP',1,0) OPCOUNT,DECODE(CLAIMTYPE,'SP',1,0) SPCOUNT,DECODE(CLAIMTYPE,'IP',totalappamount,0) IPAMOUNT,DECODE(CLAIMTYPE,'OP',totalappamount,0) OPAMOUNT,DECODE(CLAIMTYPE,'SP',totalappamount,0) SPAMOUNT FROM CLAIM_REIMBURSE WHERE PR_INSCOMP=?) GROUP BY PR_TPAID) bc ON(ab.entitycode=bc.tpacode AND ab.MEMBERID=bc.PR_TPAID)) xyz LEFT OUTER JOIN (SELECT MAX(tpacode) tpacode,COUNT(a.refno) CASHLESSCOUNT,PR_TPAID,SUM(claimappamount) CASHLESSAMOUNT FROM PATIENTINFODETAILS a,TPADETAILS b,HOSPDETAILS c WHERE a.refno=b.refno AND a.refno=c.refno AND PR_INSCOMP=? GROUP BY PR_TPAID) uvw ON(xyz.entitycode=uvw.tpacode AND xyz.MEMBERID=uvw.PR_TPAID) WHERE ROWNUM < " + totalcnt + "  ORDER BY MEMBERNAME ASC ";
                break;
        }

        globalDataTable = new DataTable();
        cmd = new OleDbCommand(commonquery, conn);
        cmd.Parameters.AddWithValue("@ventitycode1", entitycode);
        cmd.Parameters.AddWithValue("@ventitycode2", entitycode);
        if (BranchZone.Length> 0)
        {
            cmd.Parameters.AddWithValue("@BRANCHZONE",BranchZone);
        }
        if (BranchCode.Length > 0)
        {
            cmd.Parameters.AddWithValue("@vBRANCHCODE",BranchCode) ;
        }
        if (PolicyType.Length> 0)
        {
            cmd.Parameters.AddWithValue("@POLICYTYPE",PolicyType);
        }
        if (Corporate.Length > 0)
        {
            cmd.Parameters.AddWithValue("@vCORPORATE",Corporate);
        }
        if (MembType.Length > 0)
        {
            cmd.Parameters.AddWithValue("@MEMBTYPE",MembType);
        }
        if (status.Length> 0)
        {
            cmd.Parameters.AddWithValue("@STATUS", status);
        }
        if (Village.Length > 0)
        {
            cmd.Parameters.AddWithValue("@VILLAGE",Village);
        }
        if (District.Length > 0)
        {
            cmd.Parameters.AddWithValue("@DISTRICT",District);
        }
        if (Gender.Length > 0)
        {
            cmd.Parameters.AddWithValue("@vGENDER", Gender);
        }
        if (entitycode.Length > 0)
        {
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
        }
        if (TpaCode.Length > 0)
        {
            cmd.Parameters.AddWithValue("@vtpacode", TpaCode);
        }
        if (InsCode.Length > 0)
        {
            cmd.Parameters.AddWithValue("@vinscode", InsCode);
        }
        if (AgentCode.Length > 0)
        {
            cmd.Parameters.AddWithValue("@vAGENTCODE",AgentCode);
        }

        if ((FromDate.ToString().Length == 10) && (ToDate.ToString().Length == 10))
        {
            cmd.Parameters.AddWithValue("@fromparam", FromDate);
            cmd.Parameters.AddWithValue("@tillparam", ToDate);
        }
        if (Age1.Length >0 && Age2.Length > 0)
        {
            cmd.Parameters.AddWithValue("@vage1", Age1);
            cmd.Parameters.AddWithValue("@vage2", Age2);
        }
        if (FamilyType.Length > 0)
        {
            cmd.Parameters.AddWithValue("@FAMILYTYPE", FamilyType);
        }
        if (CardType.Length > 0)
        {
            cmd.Parameters.AddWithValue("@CARDTYPE",CardType);
        }
        if (GroupID.Length> 0)
        {
            cmd.Parameters.AddWithValue("@vGROUPID", GroupID);
        }
       
        cmd.Parameters.AddWithValue("@entitycode3", entitycode);
        cmd.Parameters.AddWithValue("@entitycode4", entitycode);

        adpt = new OleDbDataAdapter(cmd);
        globalDataTable = new DataTable();
        adpt.Fill(globalDataTable);
        cmd.CommandTimeout = 600;
        }
        catch(Exception ex)
        {
         throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return globalDataTable;
    }

    public DataTable FillMemberClaimsRatio(string entitycode)
    {
        DataTable dt = new DataTable();
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        string strQry = string.Empty;
        try
        {
            cmd = new SqlCommand("USP_CLAIMS_RATIO", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            da = new SqlDataAdapter(cmd);
            da.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (da != null) da.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }
    #endregion
}
