using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;
using System.Data.SqlClient;

/// <summary>
/// Summary description for PAN_TAN_ServiceTaxHospitalDAL
/// </summary>
public class ProviderPanEPaymentDAL 
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConn2"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public ProviderPanEPaymentDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS

    public DataTable FillProviderPanTanNo(string entitycode, string userid, string userRole, string reqtype, string hospName)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        string subqry = "";
        string sql = "";
        try
        {
//            string sql = @"SELECT a.hospcode,a.HOSPNAME,b.panno,b.tanno,REGNO_FROM,REGNO_TO,(case when REGNO_FROM is null then null else(REGNO_FROM + ' - ' + REGNO_TO) end)regsdate,b.taxregno,a.TAXEXEMPT,ROUND(TDSPERCENT,2) TDSPERCENT,a.TAXEXEMPTREASON,a.FLAGEXEMPT,(case when a.hospcode=b.entitycode then 1 else 0 end)compare,(case when fromdate is null then null else (FROMDATE + ' - ' +  TODATE)end) as exmptduration,FROMDATE as FROMDATE,TODATE as TODATE,Updatedby,updatedtime1, ExemptLimit,ZoneGroupID FROM
//                          (SELECT b.HOSPCODE,b.HOSPNAME,b.tpacode,(CASE WHEN b.HOSPCODE=c.PROVIDERCODE then 1 else 0 end)FLAGEXEMPT,c.TDSPERCENT,c.TAXEXEMPT,c.TAXEXEMPTREASON,convert(varchar,c.FROMDATE,103) as FROMDATE,convert(varchar,c.TODATE,103) as TODATE ,c.Updatedby,(CONVERT(VARCHAR(10),c.updatedtime,103)+' '+ RIGHT(CONVERT(VARCHAR,c.updatedtime,100),7))updatedtime1 , c.ExemptLimit ExemptLimit,c.ZoneGroupID ZoneGroupID FROM (SELECT a.HOSPCODE,a.HOSPNAME,b.tpacode FROM MASTERHOSPITAL a,AFFILIATION b 
//                           WHERE a.HOSPCODE=b.HOSPCODE AND b.TPACODE=?)b LEFT OUTER JOIN  PAYER_TAXEXEMPT c ON(b.HOSPCODE=c.PROVIDERCODE AND b.TPACODE=c.PAYERCODE))a LEFT OUTER JOIN (SELECT entitycode,panno,tanno,taxregno,convert(varchar,REGNO_FROM,103)REGNO_FROM ,convert(varchar,REGNO_TO,103)REGNO_TO FROM LABSYNC_ENTITIES )b ON(a.hospcode=b.entitycode) ORDER BY hospname ";

            string hospQry = string.Empty;

            if (hospName.Length > 0)
            {
                hospQry = " and a.HOSPNAME LIKE '%'+ ? +'%'";
            }

            if (userRole.Equals("FinanceManager Claims"))                           // added newly on 04/12/2012  
            {
                subqry = "and c.ZoneGroupID in (select ZONEGROUPID from ZONEGROUPUSERIDAFFILIATION where USERID=?)";
            }
            if (reqtype.Equals("op"))
            {
                sql = @"SELECT a.hospcode,a.HOSPNAME,b.panno,b.tanno,REGNO_FROM,REGNO_TO,(case when REGNO_FROM is null then null else(REGNO_FROM + ' - ' + REGNO_TO) end)regsdate,b.taxregno,a.TAXEXEMPT,ROUND(TDSPERCENT,2) TDSPERCENT,a.TAXEXEMPTREASON,a.FLAGEXEMPT,(case when a.hospcode=b.entitycode then 1 else 0 end)compare,(case when fromdate is null then null else (FROMDATE + ' - ' +  TODATE)end) as exmptduration,FROMDATE as FROMDATE,TODATE as TODATE,Updatedby,updatedtime1, ExemptLimit,ZoneGroupID,tdsexemptbalamt,ZONEGROUPNAME FROM 
                       (SELECT b.HOSPCODE,b.HOSPNAME,b.tpacode,(CASE WHEN b.HOSPCODE=c.PROVIDERCODE then 1 else 0 end)FLAGEXEMPT,c.TDSPERCENT,c.TAXEXEMPT,c.TAXEXEMPTREASON,convert(varchar,c.FROMDATE,103) as FROMDATE,convert(varchar,c.TODATE,103) as TODATE ,c.Updatedby,(CONVERT(VARCHAR(10),c.updatedtime,103)+' '+ RIGHT(CONVERT(VARCHAR,c.updatedtime,100),7))updatedtime1 , c.ExemptLimit ExemptLimit,c.ZoneGroupID ZoneGroupID, (c.ExemptLimit-c.ExemptedAmount)tdsexemptbalamt,e.ZONEGROUPNAME
                       FROM (SELECT a.HOSPCODE,a.HOSPNAME,b.PAYERCODE tpacode FROM MASTERHOSPITAL a,CST_AFFILIATION b WHERE a.HOSPCODE=b.PROVIDERCODE " + hospQry + " AND b.PAYERCODE=? and b.SERVICETYPE='OP')b LEFT OUTER JOIN  OP_PAYER_TAXEXEMPT c ON(b.HOSPCODE=c.PROVIDERCODE AND b.TPACODE=c.PAYERCODE " + subqry + " ) left outer join ZONEGROUPMASTER e on(c.ZoneGroupID=e.ZONEGROUPID))a LEFT OUTER JOIN (SELECT entitycode,panno,tanno,taxregno,convert(varchar,REGNO_FROM,103)REGNO_FROM ,convert(varchar,REGNO_TO,103)REGNO_TO FROM LABSYNC_ENTITIES )b ON(a.hospcode=b.entitycode) ORDER BY hospname ";
            }
            else
            {
                sql = @"SELECT a.hospcode,a.HOSPNAME,b.panno,b.tanno,REGNO_FROM,REGNO_TO,(case when REGNO_FROM is null then null else(REGNO_FROM + ' - ' + REGNO_TO) end)regsdate,b.taxregno,a.TAXEXEMPT,ROUND(TDSPERCENT,2) TDSPERCENT,a.TAXEXEMPTREASON,a.FLAGEXEMPT,(case when a.hospcode=b.entitycode then 1 else 0 end)compare,(case when fromdate is null then null else (FROMDATE + ' - ' +  TODATE)end) as exmptduration,FROMDATE as FROMDATE,TODATE as TODATE,Updatedby,updatedtime1, ExemptLimit,ZoneGroupID,tdsexemptbalamt,ZONEGROUPNAME FROM 
                       (SELECT b.HOSPCODE,b.HOSPNAME,b.tpacode,(CASE WHEN b.HOSPCODE=c.PROVIDERCODE then 1 else 0 end)FLAGEXEMPT,c.TDSPERCENT,c.TAXEXEMPT,c.TAXEXEMPTREASON,convert(varchar,c.FROMDATE,103) as FROMDATE,convert(varchar,c.TODATE,103) as TODATE ,c.Updatedby,(CONVERT(VARCHAR(10),c.updatedtime,103)+' '+ RIGHT(CONVERT(VARCHAR,c.updatedtime,100),7))updatedtime1 , c.ExemptLimit ExemptLimit,c.ZoneGroupID ZoneGroupID, (c.ExemptLimit-c.ExemptedAmount)tdsexemptbalamt,e.ZONEGROUPNAME
                        FROM (SELECT a.HOSPCODE,a.HOSPNAME,b.tpacode FROM MASTERHOSPITAL a,AFFILIATION b WHERE a.HOSPCODE=b.HOSPCODE " + hospQry + " AND b.TPACODE=?)b LEFT OUTER JOIN  PAYER_TAXEXEMPT c ON(b.HOSPCODE=c.PROVIDERCODE AND b.TPACODE=c.PAYERCODE " + subqry + " ) left outer join ZONEGROUPMASTER e on(c.ZoneGroupID=e.ZONEGROUPID))a LEFT OUTER JOIN (SELECT entitycode,panno,tanno,taxregno,convert(varchar,REGNO_FROM,103)REGNO_FROM ,convert(varchar,REGNO_TO,103)REGNO_TO FROM LABSYNC_ENTITIES )b ON(a.hospcode=b.entitycode) ORDER BY hospname ";
            }
            

            cmd = new OleDbCommand(sql, conn);
            
            if (hospName.Length > 0)
            {
                cmd.Parameters.AddWithValue("vHospCode", hospName);
            }

            cmd.Parameters.AddWithValue("ventitycode", entitycode);
            if (userRole.Equals("FinanceManager Claims"))                          // added newly on 04/12/2012
            {
                cmd.Parameters.AddWithValue("vUSERID", userid);                       
            }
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
            if (da != null)
            {
                da.Dispose();
            }

            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public void BtnUpdateTanPan(string sql, string sqlexempt, LABSYNC_ENTITIESBO ObjLabEntitBO, PayerTaxExemptBO ObjPayertaxBO, bool isZoneGroupExists)
    {
        OleDbCommand cmd = null;
        OleDbCommand cmd1 = null;

        try
        {
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vpanno", ObjLabEntitBO.PanNo);
            cmd.Parameters.AddWithValue("@vtanno", ObjLabEntitBO.Tanno);
            cmd.Parameters.AddWithValue("@vtaxregno", ObjLabEntitBO.TaxRegNo);
            if (ObjLabEntitBO.RegNoFrom != "")
            {
                cmd.Parameters.AddWithValue("@vREGNO_FROM", ObjLabEntitBO.RegNoFrom);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vREGNO_FROM", DBNull.Value);
            }
            if (ObjLabEntitBO.RegNoTo != "")
            {
                cmd.Parameters.AddWithValue("@vREGNO_TO", ObjLabEntitBO.RegNoTo);
            }
            else
            {
                cmd.Parameters.AddWithValue("@vREGNO_TO", DBNull.Value);
            }
            cmd.Parameters.AddWithValue("@ventitycode", ObjLabEntitBO.EntityCode);

            cmd1 = new OleDbCommand(sqlexempt, conn);
            cmd1.Parameters.AddWithValue("@vtaxexempt", ObjPayertaxBO.TatExempt);
            cmd1.Parameters.AddWithValue("@vtaxexemptreason", ObjPayertaxBO.TaxExemptreason);
            if (ObjPayertaxBO.FromDate != "")
            {
                cmd1.Parameters.AddWithValue("@vfromdate", ObjPayertaxBO.FromDate);
            }
            else
            {
                cmd1.Parameters.AddWithValue("@vfromdate", DBNull.Value);
            }
            if (ObjPayertaxBO.Todate != "")
            {
                cmd1.Parameters.AddWithValue("@vtodate", ObjPayertaxBO.Todate);
            }
            else
            {
                cmd1.Parameters.AddWithValue("@vtodate", DBNull.Value);
            }


            cmd1.Parameters.AddWithValue("@vTDSPERCENT", ObjPayertaxBO.TdsPersent);
            cmd1.Parameters.AddWithValue("@vupdatedby", ObjPayertaxBO.UpdatedBy);
            cmd1.Parameters.AddWithValue("@vexemptlimit", ObjPayertaxBO.ExemptLimit);
            cmd1.Parameters.AddWithValue("@vexemptedamount", ObjPayertaxBO.ExemptedAmount);
            cmd1.Parameters.AddWithValue("@vzonegroupid", ObjPayertaxBO.ZoneGroupID);
            cmd1.Parameters.AddWithValue("@vpayercode", ObjPayertaxBO.PayerCode);
            cmd1.Parameters.AddWithValue("@vprovidercode", ObjPayertaxBO.ProviderCode);
            if (isZoneGroupExists.Equals(true))
            {
                cmd1.Parameters.AddWithValue("@vzonegroupid", ObjPayertaxBO.ZoneGroupID);
            }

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
            if (cmd1 != null)
            {
                cmd1.Dispose();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }
            
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
            
        }
    }

    public DataTable FillLowerDeductionExemptDetails(string payercode, string providercode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        try
        {
            string sql = "select (select ZONEGROUPNAME from ZONEGROUPMASTER where ENTITYCODE=? and  ZONEGROUPID=a.ZoneGroupID)ZoneGroup,a.TAXEXEMPT ,a.TDSPERCENT ,a.ExemptLimit,a.ExemptedAmount from PAYER_TAXEXEMPT a where PROVIDERCODE=? and PAYERCODE=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("ventitycode", payercode);
            cmd.Parameters.AddWithValue("vprovidercode", providercode);
            cmd.Parameters.AddWithValue("vpayercode", payercode);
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
            if (da != null)
            {
                da.Dispose();
            }

            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable FillTdsGrid(string payercode, string providercode, string requesttype)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        string sql = "";
        try
        {
            if (requesttype.Equals("op"))
            {
                sql = "select (select ZONEGROUPNAME from ZONEGROUPMASTER where ENTITYCODE=@ventitycode and  ZONEGROUPID=a.ZoneGroupID)ZONEGROUP, a.TAXEXEMPT IS_TDSEXEMPTED,a.TDSPERCENT TDSEXEMP_PERC,a.ExemptedAmount TDSEXEMP_AMT,(a.ExemptLimit-a.ExemptedAmount)TDSEXEMP_BALANCEAMT from OP_PAYER_TAXEXEMPT a where a.PROVIDERCODE=@vprovidercode and a.PAYERCODE=@vpayercode";
            }
            else
            {
                sql = "select (select ZONEGROUPNAME from ZONEGROUPMASTER where ENTITYCODE=@ventitycode and  ZONEGROUPID=a.ZoneGroupID)ZONEGROUP, a.TAXEXEMPT IS_TDSEXEMPTED,a.TDSPERCENT TDSEXEMP_PERC,a.ExemptedAmount TDSEXEMP_AMT,(a.ExemptLimit-a.ExemptedAmount)TDSEXEMP_BALANCEAMT from PAYER_TAXEXEMPT a where a.PROVIDERCODE=@vprovidercode and a.PAYERCODE=@vpayercode";
            }
            
            cmd = new SqlCommand(sql, conn1);
            cmd.Parameters.AddWithValue("@ventitycode", payercode);
            cmd.Parameters.AddWithValue("@vprovidercode", providercode);
            cmd.Parameters.AddWithValue("@vpayercode", payercode);
            da = new SqlDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (da != null)
            {
                da.Dispose();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    public DataTable FillProviderPANAuditTrailGrid(string providercode, string payercode, string requesttype)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        string sql = "";
        try
        {
            if (requesttype.Equals("op"))
            {
                sql = @"SELECT td.Pan,td.Tan,td.TaxRegno,z.ZONEGROUPNAME, case td.isTaxExempt when 'Y' then 'Yes' when 'N' then 'No' end [TAXEXEMPT] ,td.TdsPerc,td.TdsExemptLimit,td.ExemptedAmt,td.TdsExmptDuration,td.StDuration
                       ,td.TaxExemptReason,td.UpdatedBy,td.UpdatedOn From OP_TDSEXEMPTIONAUDITTRAIL td 	Left outer Join ZONEGROUPMASTER z On (td.ZoneGroup= z.ZONEGROUPID And td.Payer=z.ENTITYCODE) Where  td.Provider=? And td.Payer=? Order By UpdatedOn desc";
            }
            else
            {
                sql = @"SELECT td.Pan,td.Tan,td.TaxRegno,z.ZONEGROUPNAME,
                    case td.isTaxExempt when 'Y' then 'Yes' when 'N' then 'No' end [TAXEXEMPT] 
                    ,td.TdsPerc,td.TdsExemptLimit,td.ExemptedAmt,td.TdsExmptDuration,td.StDuration
                    ,td.TaxExemptReason,td.UpdatedBy,td.UpdatedOn
                    From TDSEXEMPTIONAUDITTRAIL td 	Left outer Join ZONEGROUPMASTER z
                    On (td.ZoneGroup= z.ZONEGROUPID And td.Payer=z.ENTITYCODE) 
                    Where  td.Provider=? And td.Payer=? Order By UpdatedOn desc";
            }
            
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vprovidercode", providercode);
            cmd.Parameters.AddWithValue("@vpayercode", payercode);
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
            if (da != null)
            {
                da.Dispose();
            }

            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public void InsertProviderPanAudit(LABSYNC_ENTITIESBO ObjLabEntitBO, PayerTaxExemptBO ObjPayertaxBO, string requesttype)
    {
        string sqlAudit = "";
        if (requesttype.Equals("op"))
        {
            sqlAudit = @"INSERT INTO OP_TdsExemptionAuditTrail(Payer,Provider,Pan,isTaxExempt,ZoneGroup,
                         TdsExemptLimit,TdsExmptDuration,StDuration,TaxExemptReason,UpdatedBy,UpdatedOn,
                         Tan,ExemptedAmt,TaxRegno,TdsPerc) values (?,?,?,?,?,?,?,?,?,?,sysdatetime(),?,?,?,?)";
        }
        else
        {
            sqlAudit = @"INSERT INTO TDSEXEMPTIONAUDITTRAIL(Payer,Provider,Pan,isTaxExempt,ZoneGroup,
                         TdsExemptLimit,TdsExmptDuration,StDuration,TaxExemptReason,UpdatedBy,UpdatedOn,
                         Tan,ExemptedAmt,TaxRegno,TdsPerc) values (?,?,?,?,?,?,?,?,?,?,sysdatetime(),?,?,?,?)";
        }
        
        OleDbCommand cmdAudit = null;
        try
        {
            cmdAudit = new OleDbCommand(sqlAudit, conn);
            cmdAudit.Parameters.AddWithValue("@vPayercode", ObjPayertaxBO.PayerCode);
            cmdAudit.Parameters.AddWithValue("@vprovidercode", ObjPayertaxBO.ProviderCode);
            cmdAudit.Parameters.AddWithValue("@vpanno", ObjLabEntitBO.PanNo);
            cmdAudit.Parameters.AddWithValue("@visTaxExempt", ObjPayertaxBO.TatExempt);
            if (ObjPayertaxBO.ZoneGroupID != "0" || ObjPayertaxBO.ZoneGroupID.Length >3)
            {
                cmdAudit.Parameters.AddWithValue("@vzonegroupid", ObjPayertaxBO.ZoneGroupID);
            }
            else
            {
                cmdAudit.Parameters.AddWithValue("@vzonegroupid", DBNull.Value);
            }
            cmdAudit.Parameters.AddWithValue("@vtdsexemptlimit", ObjPayertaxBO.ExemptLimit);

            if (ObjPayertaxBO.FromDate != "" && ObjPayertaxBO.Todate != "")
            {
                cmdAudit.Parameters.AddWithValue("@vTdsExmptDuration", ObjPayertaxBO.FromDate + "-" + ObjPayertaxBO.Todate);
            }
            else
            {
                cmdAudit.Parameters.AddWithValue("@vTdsExmptDuration", DBNull.Value);
            }

            if (ObjLabEntitBO.RegNoFrom != "" && ObjLabEntitBO.RegNoTo != "")
            {
                cmdAudit.Parameters.AddWithValue("@vStDuration", ObjLabEntitBO.RegNoFrom + "-" + ObjLabEntitBO.RegNoTo);
            }
            else
            {
                cmdAudit.Parameters.AddWithValue("@vStDuration", DBNull.Value);
            }
            cmdAudit.Parameters.AddWithValue("@vtaxexemptreason", ObjPayertaxBO.TaxExemptreason);
            cmdAudit.Parameters.AddWithValue("@vupdatedby", ObjPayertaxBO.UpdatedBy);
            cmdAudit.Parameters.AddWithValue("@vtanno", ObjLabEntitBO.Tanno);
            cmdAudit.Parameters.AddWithValue("@vexemptedamount", ObjPayertaxBO.ExemptedAmount);
            cmdAudit.Parameters.AddWithValue("@vtaxregno", ObjLabEntitBO.TaxRegNo);
            cmdAudit.Parameters.AddWithValue("@vTDSPERCENT", ObjPayertaxBO.TdsPersent);

            conn.Open();
            cmdAudit.ExecuteNonQuery();
            
        }
        catch (Exception ex)
        {
            throw ex;
        }
        
        finally
        {
            if (cmdAudit != null)
            {
                cmdAudit.Dispose();
            }

            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }

        }

    }

    public double getExemptedAmount(string entitycode, string providercode, string zonegroupid, string fromDate, string toDate)
    {
        OleDbCommand cmd = null;
        double exemptedamount =0;
        try
        {
            string sql = @"SELECT EXEMPTEDAMOUNT FROM PAYER_TAXEXEMPT WHERE PAYERCODE =? AND PROVIDERCODE =? 
                           AND ZONEGROUPID=? And CONVERT(datetime, FromDate,103)=CONVERT(datetime,?,103)
                           And CONVERT(datetime, ToDate,103)=CONVERT(datetime,?,103)";
            conn.Open();
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            cmd.Parameters.AddWithValue("@vprovidercode", providercode);
            cmd.Parameters.AddWithValue("@vzonegroupid", zonegroupid);
            cmd.Parameters.AddWithValue("@vfromdate",fromDate);
            cmd.Parameters.AddWithValue("@vtodate", toDate);
            exemptedamount = Convert.ToDouble(cmd.ExecuteScalar());
            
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

            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
        }
        return exemptedamount;
    }

    public bool IsZoneGroupExists(string payercode, string providercode, string zonegroupid, string requesttype)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        string Qry = "";
        Boolean isexists = false;
        try
        {
            if (requesttype.Equals("op"))
            {
                Qry = " select ZoneGroupID from OP_PAYER_TAXEXEMPT where PAYERCODE=? and PROVIDERCODE=?  and ZoneGroupID=?";
            }
            else
            {
                Qry = " select ZoneGroupID from PAYER_TAXEXEMPT where PAYERCODE=? and PROVIDERCODE=?  and ZoneGroupID=?";
            }
            cmd = new OleDbCommand(Qry, conn);
            cmd.Parameters.AddWithValue("@PAYERCODE", payercode);
            cmd.Parameters.AddWithValue("@PROVIDERCODE", providercode);
            cmd.Parameters.AddWithValue("@ZoneGroupID", zonegroupid);
            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                isexists = true;
            }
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
            if (cmd != null) { cmd.Dispose(); }
            if (dt != null) { dt.Dispose(); }
        }
        return isexists;
    }

    public DataTable FillZoneGroupDetails(string payercode, string providercode, string zonegroupid, string requesttype)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;
        string sql = "";
        try
        {
            if (requesttype.Equals("op"))
            {
                sql = "select  ExemptLimit,TDSPERCENT,(CONVERT(VARCHAR,cast(FROMDATE as datetime),103)) FROMDATE,(CONVERT(VARCHAR,cast(todate as datetime),103)) todate,taxexemptreason from OP_PAYER_TAXEXEMPT where PAYERCODE=? and PROVIDERCODE=? and ZoneGroupID=?";
            }
            else
            {
                sql = "select  ExemptLimit,TDSPERCENT,(CONVERT(VARCHAR,cast(FROMDATE as datetime),103)) FROMDATE,(CONVERT(VARCHAR,cast(todate as datetime),103)) todate,taxexemptreason from PAYER_TAXEXEMPT where PAYERCODE=? and PROVIDERCODE=? and ZoneGroupID=?";
            }
            
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vpayercode", payercode);
            cmd.Parameters.AddWithValue("@vprovidercode", providercode);
            cmd.Parameters.AddWithValue("@vZoneGroupID", zonegroupid);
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
            if (da != null)
            {
                da.Dispose();
            }

            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable FillProviderPan_Affilated(string reqtype, string entitycode, string userRole, string userid,  string ownertype, string zoneGroupId)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;

        try
        {
            cmd = new SqlCommand("USP_PROVIDERPAN_AFFILIATED_GET", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@REQUESTTYPE", reqtype);
            cmd.Parameters.AddWithValue("@ENTITYCODE", entitycode); 
            cmd.Parameters.AddWithValue("@USERROLE", userRole);
            cmd.Parameters.AddWithValue("@USERID", userid);
            cmd.Parameters.AddWithValue("@OWNERTYPE", ownertype);
            cmd.Parameters.AddWithValue("@ZONEGROUPID", zoneGroupId);


            cmd.CommandTimeout = 1000;
            da = new SqlDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (da != null) da.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }

    public string SaveProviderPan_Affilated(string reqtype, string userRole, DataTable dtHosp, LABSYNC_ENTITIESBO ObjLabEntitBO, PayerTaxExemptBO ObjPayertaxBO)
    {
        SqlCommand cmd = null;
        string result = string.Empty;
        try
        {
            cmd = new SqlCommand("USP_PROVIDERPAN_AFFILIATED_SAVE", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@REQUESTTYPE", reqtype);
            cmd.Parameters.AddWithValue("@USERROLE", userRole);

            cmd.Parameters.AddWithValue("@TPACODE", ObjPayertaxBO.PayerCode);
            cmd.Parameters.AddWithValue("@ZONEGROUPID", ObjPayertaxBO.ZoneGroupID);
            cmd.Parameters.AddWithValue("@TAXEXEMPT", ObjPayertaxBO.TatExempt);
            cmd.Parameters.AddWithValue("@TDSPERCENT", ObjPayertaxBO.TdsPersent);
            cmd.Parameters.AddWithValue("@EXEMPTLIMIT", ObjPayertaxBO.ExemptLimit);
            cmd.Parameters.AddWithValue("@EXEMPTEDAMOUNT", ObjPayertaxBO.ExemptedAmount);
            cmd.Parameters.AddWithValue("@TAXEXEMPTREASON", ObjPayertaxBO.TaxExemptreason);

            if(ObjPayertaxBO.FromDate.Length ==10)
                cmd.Parameters.AddWithValue("@FROMDATE", ObjPayertaxBO.FromDate);
            else
                cmd.Parameters.AddWithValue("@FROMDATE", DBNull.Value);

            if(ObjPayertaxBO.Todate.Length == 10)
                cmd.Parameters.AddWithValue("@TODATE", ObjPayertaxBO.Todate);
            else
                cmd.Parameters.AddWithValue("@TODATE", DBNull.Value);

            cmd.Parameters.AddWithValue("@UPDATEDBY", ObjPayertaxBO.UpdatedBy); 

            cmd.Parameters.AddWithValue("@ARR_HOSPLIST", dtHosp);

            SqlParameter Reffno = null;
            Reffno = new SqlParameter("@RESULT", SqlDbType.VarChar);
            Reffno.Direction = ParameterDirection.Output;
            Reffno.Size = 500;
            cmd.Parameters.Add(Reffno);

            conn1.Open();
            cmd.CommandTimeout = 1000;
            cmd.ExecuteNonQuery();
            result = Reffno.Value.ToString();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {            
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return result;
    }
    #endregion

}
