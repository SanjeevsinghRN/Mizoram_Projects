using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Data.OleDb;
using System.Globalization;

/// <summary>
/// Summary description for PayerNewAgentDAL
/// </summary>
public class PayerNewAgentDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public PayerNewAgentDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    public DataTable LoadAgentDetails(string agentid)
    {
        DataTable agentdt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            agentdt = new DataTable();
            string sql = "select vPA.*,AT.AGENTTYPE,CONVERT(varchar(10),STARTDATE,103) STARTDATE1,CONVERT(varchar(10),CLOSEDATE,103) CLOSEDATE1 from PAYER_AGENT vPA LEFT OUTER JOIN AGENTTYPEMASTER AT ON vPA.AGENTTYPEID = AT.AGENTTYPEID  where agentid=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vagentid", agentid);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(agentdt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return agentdt;
    }

    public string InsertUpdateAgentDetails(PayerAgentBO vPA, string VFlag, string vAGENTID, string UserId)
    {
        string vAgentCode = string.Empty;
        OleDbCommand Cmd = null;
        OleDbParameter agentcode = null;

        try
        {
            Cmd = new OleDbCommand("PAYER_AGENTMANAGE", conn);
            Cmd.CommandType = CommandType.StoredProcedure;
            Cmd.Parameters.AddWithValue("@vflag", VFlag);
            Cmd.Parameters.AddWithValue("@vAGENTID", vAGENTID);
            Cmd.Parameters.AddWithValue("@vAGENT_NAME", vPA._AGENT_NAME);
            Cmd.Parameters.AddWithValue("@vAGENT_MOB", vPA._AGENT_MOB);
            Cmd.Parameters.AddWithValue("@vBRANCH_ZONE", vPA._BRANCH_ZONE);
            Cmd.Parameters.AddWithValue("@vBRANCH_CODE", vPA._BRANCH_CODE);
            Cmd.Parameters.AddWithValue("@vAGENT_MGR", vPA._AGENT_MGR);
            Cmd.Parameters.AddWithValue("@vMGR_MOB", vPA._MGR_MOB);
            Cmd.Parameters.AddWithValue("@vADDRESS", vPA._ADDRESS);
            Cmd.Parameters.AddWithValue("@vCITY", vPA._CITY.Trim());
            Cmd.Parameters.AddWithValue("@vPINCODE", vPA._PINCODE);
            Cmd.Parameters.AddWithValue("@vSTATE", vPA._STATE.Trim());
            Cmd.Parameters.AddWithValue("@vCOUNTRY", vPA._COUNTRY.Trim());
            Cmd.Parameters.AddWithValue("@vPHONE", vPA._PHONE.Trim());
            Cmd.Parameters.AddWithValue("@vFAX", vPA._FAX.Trim());
            Cmd.Parameters.AddWithValue("@vEMAIL", vPA._EMAIL.Trim());
            Cmd.Parameters.AddWithValue("@vWEBSITE", vPA._WEBSITE.Trim());
            if (vPA._STARTDATE != "")
            {
                Cmd.Parameters.AddWithValue("@vSTARTDATE", vPA._STARTDATE.Trim());
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vSTARTDATE", DBNull.Value);
            }
            if (vPA._CLOSEDATE != "")
            {
                Cmd.Parameters.AddWithValue("@vCLOSEDATE", vPA._CLOSEDATE);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vCLOSEDATE", DBNull.Value);
            }

            Cmd.Parameters.AddWithValue("@vAGENT_BANK", vPA._AGENT_BANK);
            Cmd.Parameters.AddWithValue("@vBANK_CITY", vPA._BANK_CITY);
            Cmd.Parameters.AddWithValue("@vBANK_MICR", vPA._BANK_MICR);
            Cmd.Parameters.AddWithValue("@vAGENT_ACCNO", vPA._AGENT_ACCNO);
            Cmd.Parameters.AddWithValue("@vREMARKS", vPA._REMARKS);
            Cmd.Parameters.AddWithValue("@vSTATUS", vPA._STATUS);
            Cmd.Parameters.AddWithValue("@vCREATEBY", UserId);
            Cmd.Parameters.AddWithValue("@vENTITYCODE", vPA._ENTITYCODE);
            Cmd.Parameters.AddWithValue("@vGENDER", vPA._GENDER);
            Cmd.Parameters.AddWithValue("@vIDCARD_TYPE", vPA._IDCARD_TYPE);
            Cmd.Parameters.AddWithValue("@vIDCARD_NO", vPA._IDCARD_NO);
            Cmd.Parameters.AddWithValue("@vMARITALSTATAUS", vPA._MARITALSTATAUS);
            Cmd.Parameters.AddWithValue("@vFATHER", vPA._FATHER);
            Cmd.Parameters.AddWithValue("@vMOTHER", vPA._MOTHER);
            Cmd.Parameters.AddWithValue("@vHUSBAND", vPA._HUSBAND);
            Cmd.Parameters.AddWithValue("@vAgentTypeID", vPA._AGENTTYPEID);
            Cmd.Parameters.AddWithValue("@vAgentIDNo", vPA._AGENTIDNO);
         
            agentcode = new OleDbParameter("@vagent_code", OleDbType.VarChar);
            agentcode.Direction = ParameterDirection.Output;
            agentcode.Size = 30;
            Cmd.Parameters.Add(agentcode);
            conn.Open();
            Cmd.ExecuteNonQuery();
            vAgentCode = agentcode.Value.ToString();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (Cmd != null)
            {
                Cmd.Dispose();
            }
            agentcode = null;
        }
        return vAgentCode;
    }

    public void UpdateAgentDisableDetails(string status, PayerAgentBO ObjPayerAgentBO, string agentid)
    {
        OleDbCommand cmd = null;
        try
        {
            string sql = "UPDATE PAYER_AGENT SET STATUS=?,EN_DIS_REM=?,EN_DIS_DATE=sysdatetime(),EN_DIS_BY=? WHERE AGENTID=? ";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vSTATUS", status);
            cmd.Parameters.AddWithValue("@vEN_DIS_REM", ObjPayerAgentBO._EN_DIS_REM);
            cmd.Parameters.AddWithValue("@vEN_DIS_BY", ObjPayerAgentBO._EN_DIS_BY);
            cmd.Parameters.AddWithValue("@vagentid", agentid);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }
        }
    }

    public DataTable FillAgentDetailDal(string searchstr, string entitycode)
    {
        OleDbDataAdapter adpt = null;
        DataTable Agentdt = null;
        OleDbCommand cmd = null;
        string type = "string";
        string condquery = "";
        try
        {
            if (searchstr.Length > 2)
            {
                long mob;
                CultureInfo cul = new CultureInfo("ru-RU");

                if (Int64.TryParse(searchstr, out mob))
                {
                    condquery += " AND ( a.AGENT_MOB LIKE '%'+?+'%' OR a.AGENTIDNO LIKE '%'+?+'%')";
                    type = "number";
                }
                else
                {
                    condquery += " AND (UPPER(a.AGENT_NAME) LIKE  '%'+?+'%' OR UPPER(b.BRANCHNAME) LIKE  '%'+ ? +'%' OR UPPER(a.BRANCH_ZONE)  LIKE '%'+ ? +'%' OR  a.AGENTID LIKE '%'+?+'%' OR UPPER(a.AGENTIDNO) LIKE '%'+?+'%')";
                }
            }
            string sql = "SELECT A.AGENT_NAME,A.AGENTID,A.AGENTIDNO,A.BRANCH_ZONE,B.BRANCHNAME,A.AGENT_MOB,A.PHONE,a.CITY,(convert(varchar(10), a.STARTDATE,103)+' '+RIGHT(convert(varchar, a.STARTDATE,100),7)) STARTDATE,A.EMAIL,A.AGENT_MGR,(CASE WHEN A.MGR_MOB =0 THEN NULL  ELSE A.MGR_MOB END)MGR_MOB,A.Status,(CASE WHEN DATALENGTH(a.REMARKS)>20 THEN  SUBSTRING(a.REMARKS,0,20)+'...' else a.REMARKS END) REMARKS,C.USERID userexist,C.ACTIVE ISUSERACTIVE,B.ENTITYCODE FROM PAYER_AGENT A LEFT OUTER JOIN LOGINDETAILS C ON A.AGENTID=C.USERID LEFT OUTER JOIN PAYER_BRANCH B ON A.BRANCH_CODE=B.BRANCHCODE WHERE A.ENTITYCODE=? " + condquery + " order by AGENT_NAME asc";

            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            if (searchstr.Length > 2)
            {
                if (type.Equals("number"))
                {
                    cmd.Parameters.AddWithValue("searchkey", searchstr);
                    cmd.Parameters.AddWithValue("searchkey", searchstr);
                }
                else
                {
                    cmd.Parameters.AddWithValue("searchkey", searchstr);
                    cmd.Parameters.AddWithValue("searchkey", searchstr);
                    cmd.Parameters.AddWithValue("searchkey", searchstr);
                    cmd.Parameters.AddWithValue("searchkey", searchstr);
                    cmd.Parameters.AddWithValue("searchkey", searchstr);
                }
            }
            Agentdt = new DataTable();
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(Agentdt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return Agentdt;
    }

    public void AgentActiveDal(string userid, string Astatus, char status)
    {
        OleDbCommand cmd = null;
        OleDbCommand cmd1 = null;
        try
        {
            string sql = "UPDATE LOGINDETAILS SET ACTIVE=? WHERE userid=? ";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("vSTATUS", status);
            cmd.Parameters.AddWithValue("vUSERID", userid);
            string sql1 = " UPDATE PAYER_AGENT SET STATUS=? WHERE AGENTID=? ";
            cmd1 = new OleDbCommand(sql1, conn);
            cmd1.Parameters.AddWithValue("vAGENTSTATUS", Astatus);
            cmd1.Parameters.AddWithValue("vAgentID", userid);
            conn.Open();
            cmd.ExecuteNonQuery();
            cmd1.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (cmd1 != null)
            {
                cmd1.Dispose();
            }
        }
    }

    public void UploadPhoto(string Photo_URL, string agentid)
    {
        OleDbCommand CmdProfile = null;
        try
        {
            string UpdateLoginProfile = "UPDATE PAYER_AGENT SET AGENT_PHOTO=? WHERE AGENTID=? ";
            CmdProfile = new OleDbCommand(UpdateLoginProfile, conn);
            CmdProfile.Parameters.AddWithValue("@IMAGE_VAR", Photo_URL);
            CmdProfile.Parameters.AddWithValue("@vAGENTID", agentid);
            conn.Open();
            CmdProfile.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (CmdProfile != null)
            {
                CmdProfile.Dispose();
            }
        }
    }

    public DataTable GetPayerPolicyAgents(string entitycode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable EntityDT = null;
        try
        {
            string query = "SELECT AGENTID,AGENT_NAME,BRANCH_ZONE,BRANCH_CODE  FROM PAYER_AGENT WHERE ENTITYCODE=? and STATUS=?";
            cmd = new OleDbCommand(query, conn);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            cmd.Parameters.AddWithValue("vSTATUS", "Active");
            EntityDT = new DataTable();
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(EntityDT);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return EntityDT;
    }

    public DataTable CreateAgentTypeMasterCache(string entityCode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        try
        {
            string selectQry = "SELECT AGENTTYPE,AGENTTYPEID,UPDATEDBY,(convert(varchar(10), UPDATETIME,103)+' '+RIGHT(convert(varchar, UPDATETIME,100),7))UPDATETIME1 FROM AGENTTYPEMASTER where ENTITYCODE=? ORDER BY AGENTTYPE";
            cmd = new OleDbCommand(selectQry, conn);
            cmd.Parameters.AddWithValue("@vENTITYCODE", entityCode);
            da = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (da != null)
            {
                da.Dispose();
            }
        }
        return dt;
    }

    public void SaveAgentType(string entitycode, string rType,string UserId)
    {
        OleDbCommand cmd = null;
        try
        {
            string sql = "INSERT INTO AGENTTYPEMASTER(ENTITYCODE,AGENTTYPE,AGENTTYPEID,UPDATEDBY,UPDATETIME) VALUES(?,?,sysdb.ssma_oracle.db_get_next_sequence_value(N'HSPRINT', N'dbo', N'SEQ_PAYERAGENT'),?,SYSDATETIME())";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vEntityCode", entitycode);
            cmd.Parameters.AddWithValue("@vAgentType", rType);
            cmd.Parameters.AddWithValue("@vEntryBy", UserId);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }
        }
    }

    public void DeleteAgentType(string entitycode, string rType)
    {
        OleDbCommand cmd = null;
        try
        {
            cmd = new OleDbCommand("DELETE FROM AGENTTYPEMASTER WHERE AGENTTYPE=? and ENTITYCODE=?", conn);
            cmd.Parameters.AddWithValue("@vAgentType", rType);
            cmd.Parameters.AddWithValue("@vEntityCode", entitycode);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }
        }
    }

    public DataTable FillAgent(string branchcode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        try
        {
            string query = "SELECT AGENTID +'|'+ CAST( AGENT_MOB as varchar) AGENTID,AGENT_NAME FROM PAYER_AGENT WHERE UPPER(BRANCH_CODE)=?";
            cmd = new OleDbCommand(query, conn);
            cmd.Parameters.AddWithValue("BRANCH_CODE", branchcode.ToUpper());
            da = new OleDbDataAdapter(cmd);
            dt = new DataTable();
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

    public DataTable selectPayerAgent(string BranchCode, string Status)
    {
        DataTable dtTable = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            dtTable = new DataTable();
            string strQry = "SELECT AGENTID +'|'+ CAST( AGENT_MOB as varchar) AGENTID,AGENT_NAME FROM PAYER_AGENT WHERE BRANCH_CODE=? and STATUS=? ";
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("@vBranchCode", BranchCode);
            cmd.Parameters.AddWithValue("@vStatus", Status);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dtTable);
        }
        catch (Exception Ex)
        {
            throw Ex;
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
        return dtTable;
    }

    public DataTable GenerateAgentMIS(string entitycode, string entitytype, string BranchZone, string BranchCode, string PolicyType, string MembType, string Status, string TpaCode, string InsCode)
    {
        DataTable globalDataTable = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            string condition = "";
            string commonquery = "";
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

            if (MembType.Length > 0)
            {
                condition += " AND MEMBTYPE=?";
            }
            if (Status.Length > 0)
            {
                condition += " AND a.STATUS=?";
            }

            if (TpaCode.Length > 0)
            {
                condition += " AND a.ENTITYCODE =? ";
            }
            if (InsCode.Length > 0)
            {
                condition += " AND INSCOMPCODE =? ";
            }


            switch (entitytype)
            {
                case "T":

                    commonquery = @"SELECT AGENTNAME,xy.AGENTCODE,(Active+Inactive)COUNT,Active,Inactive,POLICYPREMIUM, (CASE WHEN claimamount IS NULL THEN 0 ELSE claimamount END)claimamt,agentStatus FROM(SELECT MAX(AGENTNAME)AGENTNAME,AGENTCODE,COUNT(a.MEMBERID)COUNT,SUM(POLICYPREMIUM)POLICYPREMIUM,COUNT(a.status)Active,0 Inactive,MAX(a.entitycode)entitycode,'Active' agentStatus FROM PAYER_MEMBDEMOGRAPHIC a, PAYER_MEMBPOLICY b WHERE a.MEMBERID=b.MEMBERID AND agentname='DIRECT' AND a.status='Active' AND a.ENTITYCODE=? " + condition + "   AND  AGENTCODE IS NOT NULL GROUP BY AGENTCODE UNION SELECT ab.AGENTNAME,ab.AGENTCODE,ab.COUNT,ab.POLICYPREMIUM,ab.Active,CASE WHEN bc.Inactive IS NULL THEN 0 ELSE bc.Inactive END Inactive,ab.entitycode,ab.agentStatus FROM (SELECT MAX(AGENTNAME)AGENTNAME,AGENTCODE,COUNT(a.MEMBERID)COUNT,SUM(POLICYPREMIUM)POLICYPREMIUM,COUNT(a.MEMBERID)Active,MAX(a.entitycode)entitycode,MAX(c.STATUS)agentStatus FROM PAYER_MEMBDEMOGRAPHIC a, PAYER_MEMBPOLICY b,PAYER_AGENT c WHERE a.MEMBERID=b.MEMBERID AND a.AGENTCODE=c.AGENTID AND a.status='Active' AND a.ENTITYCODE=? " + condition + "   AND  AGENTCODE IS NOT NULL GROUP BY AGENTCODE )ab LEFT OUTER JOIN (SELECT MAX(AGENTNAME)AGENTNAME,AGENTCODE,COUNT(COUNT)COUNT,SUM(POLICYPREMIUM)POLICYPREMIUM,COUNT(Inactive)Inactive,MAX(entitycode)entitycode,MAX(agentStatus)agentStatus FROM(SELECT (AGENTNAME)AGENTNAME,AGENTCODE,(a.MEMBERID)COUNT,(POLICYPREMIUM)POLICYPREMIUM,(a.status)Inactive,(a.entitycode)entitycode,(c.STATUS)agentStatus FROM PAYER_MEMBDEMOGRAPHIC a, PAYER_MEMBPOLICY b,PAYER_AGENT c WHERE a.MEMBERID=b.MEMBERID AND a.AGENTCODE=c.AGENTID AND a.status='Inactive' AND a.ENTITYCODE=? " + condition + "   AND  AGENTCODE IS NOT NULL UNION SELECT (AGENTNAME)AGENTNAME,AGENTCODE,(a.MEMBERID)COUNT,(POLICYPREMIUM)POLICYPREMIUM,(a.status)Inactive,(a.entitycode)entitycode,'Active' agentStatus FROM PAYER_MEMBDEMOGRAPHIC a, PAYER_MEMBPOLICY b WHERE a.MEMBERID=b.MEMBERID AND agentname='DIRECT' AND a.status='Inactive' AND a.ENTITYCODE=? " + condition + "    AND  AGENTCODE IS NOT NULL )r4 GROUP BY AGENTCODE )bc ON(ab.AGENTCODE=bc.AGENTCODE)) xy LEFT OUTER JOIN (SELECT SUM(claimamount)claimamount,MAX(tpacode) tpacode,agentcode FROM ( SELECT DISTINCT agentcode ,a.MEMBERID,ENTITYCODE  FROM  PAYER_MEMBDEMOGRAPHIC a,PAYER_MEMBPOLICY b WHERE a.MEMBERID=b.MEMBERID AND status='Active' AND ENTITYCODE=? " + condition + "   ) mv LEFT OUTER JOIN (( SELECT mn.* FROM (SELECT PR_TPAID,SUM(claimamount)claimamount,MAX(tpacode) tpacode FROM (SELECT MAX(pr_tpacode) tpacode ,PR_TPAID,SUM(totalappamount) claimamount FROM CLAIM_REIMBURSE WHERE pr_tpacode=? GROUP BY PR_TPAID UNION SELECT MAX(tpacode) tpacode,PR_TPAID,SUM(claimappamount) claimamount FROM PATIENTINFODETAILS a,TPADETAILS b,HOSPDETAILS c WHERE a.refno=b.refno AND a.refno=c.refno GROUP BY PR_TPAID)r1 GROUP BY PR_TPAID )mn))sv ON(sv.PR_TPAID=mv.MEMBERID) WHERE PR_TPAID IS NOT NULL GROUP BY agentcode ) sd ON(xy.AGENTCODE=sd.AGENTCODE) order by  AGENTNAME ";

                    break;
                case "I":
                    commonquery = @" SELECT AGENTNAME,xy.AGENTCODE,(Active+Inactive)COUNT,Active,Inactive,POLICYPREMIUM, (CASE WHEN claimamount IS NULL THEN 0 ELSE claimamount END)claimamt,agentStatus FROM(SELECT MAX(AGENTNAME)AGENTNAME,AGENTCODE,COUNT(a.MEMBERID)COUNT,SUM(POLICYPREMIUM)POLICYPREMIUM,COUNT(a.status)Active,0 Inactive,MAX(a.entitycode)entitycode,'Active' agentStatus FROM PAYER_MEMBDEMOGRAPHIC a, PAYER_MEMBPOLICY b WHERE a.MEMBERID=b.MEMBERID AND agentname='DIRECT' AND a.status='Active' AND INSCOMPCODE=?" + condition + "   AND  AGENTCODE IS NOT NULL GROUP BY AGENTCODE UNION SELECT ab.AGENTNAME,ab.AGENTCODE,ab.COUNT,ab.POLICYPREMIUM,ab.Active,CASE WHEN bc.Inactive IS NULL THEN 0 ELSE bc.Inactive END Inactive,ab.entitycode,ab.agentStatus FROM (SELECT MAX(AGENTNAME)AGENTNAME,AGENTCODE,COUNT(a.MEMBERID)COUNT,SUM(POLICYPREMIUM)POLICYPREMIUM,COUNT(a.MEMBERID)Active,MAX(a.entitycode)entitycode,MAX(c.STATUS)agentStatus FROM PAYER_MEMBDEMOGRAPHIC a, PAYER_MEMBPOLICY b,PAYER_AGENT c WHERE a.MEMBERID=b.MEMBERID AND a.AGENTCODE=c.AGENTID AND a.status='Active' AND INSCOMPCODE=? " + condition + "   AND  AGENTCODE IS NOT NULL GROUP BY AGENTCODE )ab LEFT OUTER JOIN (SELECT MAX(AGENTNAME)AGENTNAME,AGENTCODE,COUNT(COUNT)COUNT,SUM(POLICYPREMIUM)POLICYPREMIUM,COUNT(Inactive)Inactive,MAX(entitycode)entitycode,MAX(agentStatus)agentStatus FROM(SELECT (AGENTNAME)AGENTNAME,AGENTCODE,(a.MEMBERID)COUNT,(POLICYPREMIUM)POLICYPREMIUM,(a.status)Inactive,(a.entitycode)entitycode,(c.STATUS)agentStatus FROM PAYER_MEMBDEMOGRAPHIC a, PAYER_MEMBPOLICY b,PAYER_AGENT c WHERE a.MEMBERID=b.MEMBERID AND a.AGENTCODE=c.AGENTID AND a.status='Inactive' AND INSCOMPCODE=? " + condition + "   AND  AGENTCODE IS NOT NULL UNION SELECT (AGENTNAME)AGENTNAME,AGENTCODE,(a.MEMBERID)COUNT,(POLICYPREMIUM)POLICYPREMIUM,(a.status)Inactive,(a.entitycode)entitycode,'Active' agentStatus FROM PAYER_MEMBDEMOGRAPHIC a, PAYER_MEMBPOLICY b WHERE a.MEMBERID=b.MEMBERID AND agentname='DIRECT' AND a.status='Inactive' AND INSCOMPCODE=?" + condition + "    AND  AGENTCODE IS NOT NULL )r4 GROUP BY AGENTCODE )bc ON(ab.AGENTCODE=bc.AGENTCODE)) xy LEFT OUTER JOIN (SELECT SUM(claimamount)claimamount,MAX(tpacode) tpacode,agentcode  FROM ( SELECT DISTINCT agentcode ,a.MEMBERID,ENTITYCODE  FROM  PAYER_MEMBDEMOGRAPHIC a,PAYER_MEMBPOLICY b WHERE a.MEMBERID=b.MEMBERID AND status='Active' AND INSCOMPCODE=? " + condition + "   ) mv LEFT OUTER JOIN ((SELECT mn.* FROM (SELECT PR_TPAID,SUM(claimamount)claimamount,MAX(tpacode) tpacode FROM (SELECT MAX(pr_tpacode) tpacode ,PR_TPAID,SUM(totalappamount) claimamount FROM CLAIM_REIMBURSE WHERE PR_INSCOMP=? GROUP BY PR_TPAID UNION SELECT MAX(tpacode) tpacode,PR_TPAID,SUM(claimappamount) claimamount FROM PATIENTINFODETAILS a,TPADETAILS b,HOSPDETAILS c WHERE a.refno=b.refno AND a.refno=c.refno GROUP BY PR_TPAID)r1  GROUP BY PR_TPAID )mn))sv ON(sv.PR_TPAID=mv.MEMBERID) WHERE PR_TPAID IS NOT NULL GROUP BY agentcode ) sd ON(xy.AGENTCODE=sd.AGENTCODE) order by  AGENTNAME ";

                    break;
            }


            cmd = new OleDbCommand(commonquery, conn);
            cmd.Parameters.AddWithValue("@entitycode1", entitycode);
            if (BranchZone.Length > 0)
            {
                cmd.Parameters.AddWithValue("@BRANCHZONE1", BranchZone);
            }
            if (BranchCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vBRANCHCODE1", BranchCode);
            }
            if (PolicyType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@POLICYTYPE1", PolicyType);
            }

            if (MembType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@MEMBTYPE1", MembType);
            }

            if (Status.Length > 0)
            {
                cmd.Parameters.AddWithValue("@STATUS1", Status);
            }
            if (TpaCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vtpacode1", TpaCode);
            }
            if (InsCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vinscode1", InsCode);
            }
            cmd.Parameters.AddWithValue("@ventitycode2", entitycode);
            if (BranchZone.Length > 0)
            {
                cmd.Parameters.AddWithValue("@BRANCHZONE2", BranchZone);
            }
            if (BranchCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vBRANCHCODE2", BranchCode);
            }
            if (PolicyType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@POLICYTYPE2", PolicyType);
            }
            if (MembType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@MEMBTYPE2", MembType);
            }

            if (Status.Length > 0)
            {
                cmd.Parameters.AddWithValue("@STATUS2", Status);
            }
            if (TpaCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vtpacode2", TpaCode);
            }
            if (InsCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vinscode2", InsCode);
            }
            cmd.Parameters.AddWithValue("@ventitycode3", entitycode);
            if (BranchZone.Length > 0)
            {
                cmd.Parameters.AddWithValue("@BRANCHZONE3", BranchZone);
            }
            if (BranchCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vBRANCHCODE3", BranchCode);
            }
            if (PolicyType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@POLICYTYPE3", PolicyType);
            }
            if (MembType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@MEMBTYPE3", MembType);
            }

            if (Status.Length > 0)
            {
                cmd.Parameters.AddWithValue("@STATUS3", Status);
            }
            if (TpaCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vtpacode3", TpaCode);
            }
            if (InsCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vinscode3", InsCode);
            }
            cmd.Parameters.AddWithValue("@ventitycode4", entitycode);

            if (BranchZone.Length > 0)
            {
                cmd.Parameters.AddWithValue("@BRANCHZONE4", BranchZone);
            }
            if (BranchCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vBRANCHCODE4", BranchCode);
            }
            if (PolicyType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@POLICYTYPE4", PolicyType);
            }
            if (MembType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@MEMBTYPE4", MembType);
            }

            if (Status.Length > 0)
            {
                cmd.Parameters.AddWithValue("@STATUS4", Status);
            }
            if (TpaCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vtpacode4", TpaCode);
            }
            if (InsCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vinscode4", InsCode);
            }
            cmd.Parameters.AddWithValue("@ventitycode5", entitycode);

            if (BranchZone.Length > 0)
            {
                cmd.Parameters.AddWithValue("@BRANCHZONE5", BranchZone);
            }
            if (BranchCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vBRANCHCODE5", BranchCode);
            }
            if (PolicyType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@POLICYTYPE5", PolicyType);
            }
            if (MembType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@MEMBTYPE5", MembType);
            }
            if (Status.Length > 0)
            {
                cmd.Parameters.AddWithValue("@STATUS5", Status);
            }
            if (TpaCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vtpacode5", TpaCode);
            }
            if (InsCode.Length > 0)
            {
                cmd.Parameters.AddWithValue("@vinscode5", InsCode);
            }
            cmd.Parameters.AddWithValue("@ventitycode6", entitycode);
            globalDataTable = new DataTable();
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(globalDataTable);

        }
        catch (Exception ex)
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

    #endregion

}
