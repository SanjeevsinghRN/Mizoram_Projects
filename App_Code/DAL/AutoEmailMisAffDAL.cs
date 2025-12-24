using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;
using System.Globalization;
using System.Collections;
/// <summary>
/// Summary description for AutoEmailMisAffDAL
/// </summary>
public class AutoEmailMisAffDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public AutoEmailMisAffDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    public bool validatetpaname(string strtpa)
    {
        OleDbCommand cmd = null;
        OleDbDataReader odr = null;
        string sql = "";
        bool tpa = false;
        try
        {
            sql = "SELECT TPACODE ENTITYCODE FROM MASTERTPA where tpaname=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@TpaName", strtpa);
            conn.Open();
            odr = cmd.ExecuteReader();
            if (odr.Read())
            {
                tpa = true;
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (odr != null)
            {
                odr.Close();
                odr.Dispose();
            }
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return tpa;
    }

    public bool validatetpanameScheme(string schemename)
    {
        OleDbCommand cmd = null;
        OleDbDataReader odr = null;
        string sql = "";
        bool scheme = false;
        try
        {
            sql = "SELECT entitycode FROM PAYER_HEALTHSCHEME where HEALTHSCHEME=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Schemename", schemename);
            conn.Open();
            odr = cmd.ExecuteReader();
            if (odr.Read())
            {
                scheme = true;
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (odr != null)
            {
                odr.Close();
                odr.Dispose();
            }
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return scheme;
    }

    public void SaveUpdateAutoEmailInfo(AutoEmailAffBO objAutoEmailAffBO, string Type, string rowid)
    {
        OleDbCommand cmd = null;
        string Sql = "";
        try
        {
            if (Type.Equals("Save"))
            {
                Sql = "Insert Into AUTO_MIS_EMAIL_AFFILIATION(PayerCode,SHEMECODE,FromEmail,ToEmail,GOVEMAILS,UIICEMAILS,AUTOEMAIL,UPDATEDBY,REPORTTYPE) values(?,?,?,?,?,?,?,?,?)";
            }
            else
            {
                Sql = "Update AUTO_MIS_EMAIL_AFFILIATION set PayerCode=?,SHEMECODE=?,FromEmail=?,ToEmail=?,GOVEMAILS=?,UIICEMAILS=?,AUTOEMAIL=?,UPDATEDBY=?,REPORTTYPE=? where AUTO_MIS_EMAIL_ID=? ";
            }
            cmd = new OleDbCommand(Sql, conn);
            cmd.Parameters.AddWithValue("@entitycode", objAutoEmailAffBO.PayerCode);
            cmd.Parameters.AddWithValue("@Schimecode", objAutoEmailAffBO.SchemeCode);
            cmd.Parameters.AddWithValue("@FromEmail", objAutoEmailAffBO.FromEmail);
            cmd.Parameters.AddWithValue("@ToEmail", objAutoEmailAffBO.ToEmail);
            cmd.Parameters.AddWithValue("@GovEmails", objAutoEmailAffBO.GovEmail);
            cmd.Parameters.AddWithValue("@UiicEmails", objAutoEmailAffBO.UiicEmail);
            cmd.Parameters.AddWithValue("@AutoEmail", objAutoEmailAffBO.AutoEmail);
            cmd.Parameters.AddWithValue("@UpdatedBy", objAutoEmailAffBO.UpdatedBy);
            cmd.Parameters.AddWithValue("@ReportType", objAutoEmailAffBO.ReportType);
            if (Type.Equals("Update"))
            {
                cmd.Parameters.AddWithValue("@rowid", Convert.ToInt64(rowid));
            }
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }

    public DataTable FillGridView()
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        DataTable dt = new DataTable();
        string Sql = "";
        try
        {
            Sql = "SELECT AUTO_MIS_EMAIL_ID,PAYERCODE,SHEMECODE,FROMEMAIL,TOEMAIL,GOVEMAILS,UIICEMAILS,UPDATEDTIME,UPDATEDBY,PH.HEALTHSCHEME,MT.TPANAME,(CASE  WHEN (AUTOEMAIL='1') THEN 'YES' ELSE 'NO' END)AUTOEMAIL,(CONVERT(VARCHAR,AMEA.UPDATEDTIME,103)+' '+ RIGHT(CONVERT(VARCHAR,AMEA.UPDATEDTIME,100),7))UPDATEDTIME1,REPORTTYPE FROM AUTO_MIS_EMAIL_AFFILIATION AMEA left outer join (select ENTITYCODE,SCHEMEID,HEALTHSCHEME FROM PAYER_HEALTHSCHEME x group by  x.SCHEMEID,HEALTHSCHEME,ENTITYCODE) PH ON(AMEA.SHEMECODE=PH.SCHEMEID) and ph.ENTITYCODE=AMEA.payercode LEFT OUTER JOIN MASTERTPA MT ON(AMEA.PAYERCODE=MT.TPACODE) ORDER BY SHEMECODE";
            cmd = new OleDbCommand(Sql, conn);
            Adpt = new OleDbDataAdapter(cmd);
            Adpt.Fill(dt);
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
            if (Adpt != null)
            {
                Adpt.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public bool AutoEmailaffDataExist(string Payercode, string Schemecode, string RowId, string Btntxt, string reportType)
    {
        OleDbCommand cmd = null;
        OleDbDataReader odr = null;
        bool exist = false;
        string sql = "";
        try
        {
            if (Btntxt.Equals("Save"))
            {
                sql = "select payercode from AUTO_MIS_EMAIL_AFFILIATION where SHEMECODE=? and payercode=? and REPORTTYPE=?";
            }
            else
            {
                sql = "select payercode from AUTO_MIS_EMAIL_AFFILIATION where SHEMECODE=? and payercode=? and REPORTTYPE=? and AUTO_MIS_EMAIL_ID !=?";
            }
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Schemecode", Schemecode);
            cmd.Parameters.AddWithValue("@Payercode", Payercode);
            cmd.Parameters.AddWithValue("@REPORTTYPE", reportType);
            if (Btntxt.Equals("Update"))
            {
                cmd.Parameters.AddWithValue("@RowId", Convert.ToInt64(RowId));
            }
            conn.Open();
            odr = cmd.ExecuteReader();
            if (odr.Read())
            {
                exist = true;
            }
        }
        catch (Exception ex)
        {

            throw ex;
        }
        finally
        {
            if (odr != null)
            {
                odr.Close();
                odr.Dispose();
            }
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return exist;
    }

    public DataTable GetAffEntityEmail()
    {
        DataTable dt = new DataTable();
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        string sql = "";
        try
        {
            sql = "select * from AUTO_MIS_EMAIL_AFFILIATION where autoemail='1'";
            cmd = new OleDbCommand(sql, conn);
            //cmd.Parameters.AddWithValue("@payercode", entitycode);
            Adpt = new OleDbDataAdapter(cmd);
            Adpt.Fill(dt);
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
            if (Adpt != null)
            {
                Adpt.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public string GetEntityName(string entitycode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        DataTable dt = new DataTable();
        string Sql = "";
        string strname = "";
        try
        {
            Sql = "select TPANAME from MASTERTPA where TPACODE=?";
            cmd = new OleDbCommand(Sql, conn);
            cmd.Parameters.AddWithValue("@payercode", entitycode);
            conn.Open();
            strname = Convert.ToString(cmd.ExecuteScalar());
            conn.Close();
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
            if (Adpt != null)
            {
                Adpt.Dispose();
            } if (dt != null)
            {
                dt.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return strname;
    }

    public string GetSchemeName(string entitycode, string SchemeCode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        DataTable dt = new DataTable();
        string Sql = "";
        string strname = "";
        try
        {
            Sql = "select pp.POLICYNAME from AUTO_MIS_EMAIL_AFFILIATION em inner join PAYER_POLICY pp on em.SHEMECODE=pp.POLICYID and pp.POLICYID=? AND em.payercode=?";
            cmd = new OleDbCommand(Sql, conn);

            cmd.Parameters.AddWithValue("@SchemeCode", SchemeCode);
            cmd.Parameters.AddWithValue("@payercode", entitycode);
            conn.Open();
            strname = Convert.ToString(cmd.ExecuteScalar());
            conn.Close();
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
            if (Adpt != null)
            {
                Adpt.Dispose();
            } if (dt != null)
            {
                dt.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return strname;
    }

    #region AuditTrailInfo

    public void InsertAuditTrailInfo(MisEmailAuditTrailBO objMisEmailAuditTrailBO)
    {
        OleDbCommand Cmd = null;
        string StrSql = "";
        try
        {
            StrSql = "INSERT INTO AUTO_SPLMISEMAIL_AUDITTRAIL(EntityCode,SCHEMECODE,STARTTIME,ENDTIME,GOVEMAILS,SchemeAdminEmails,AttachFileName,AUDITMESSAGE) VALUES(?,?,?,?,?,?,?,?)";
            Cmd = new OleDbCommand(StrSql, conn);
            Cmd.Parameters.AddWithValue("@EntityCode", objMisEmailAuditTrailBO.PayerCode);
            Cmd.Parameters.AddWithValue("@SCHEMECODE", objMisEmailAuditTrailBO.ShemeCode);
            Cmd.Parameters.AddWithValue("@STARTTIME", objMisEmailAuditTrailBO.StartTime);
            Cmd.Parameters.AddWithValue("@ENDTIME", objMisEmailAuditTrailBO.EndTime);
            Cmd.Parameters.AddWithValue("@GOVEMAILS", objMisEmailAuditTrailBO.GovEmail);
            Cmd.Parameters.AddWithValue("@SCHEMEADMINMAIL", objMisEmailAuditTrailBO.UiicEmail);
            Cmd.Parameters.AddWithValue("@AttachFineName", objMisEmailAuditTrailBO.AttachFineName);
            Cmd.Parameters.AddWithValue("@AUDITMESSAGE", objMisEmailAuditTrailBO.AuditMessage);
            conn.Open();
            Cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (Cmd != null) Cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }

    public DataTable FillAuditTrailGridView(string EntityCode, string startTime, string EndTime)
    {
        string StrSubSql = "";
        string StrSql = "";
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        DataTable dt = new DataTable();
        DateTime fromdate;
        CultureInfo cul;
        DateTime todate;
        try
        {
            fromdate = new DateTime();
            cul = new CultureInfo("ru-RU");
            if (EntityCode.Length > 1)
            {
                StrSubSql += " AND ASM.EntityCode=? ";
            }
            if (startTime.Length > 0 && EndTime.Length > 0)
            {
                StrSubSql += @" and ASM.StartTime between convert(datetime,?,103) and  convert(datetime,?,103)+1 ";
            }
            else
            {
                StrSubSql += "  and StartTime >GETDATE()-15 ";
            }
            StrSql = "select mt.TPANAME,* from auto_splMisEmail_auditTrail ASM left outer join MASTERTPA mt on(ASM.entitycode=mt.TPACODE) where entitycode is not null " + StrSubSql + " ORDER BY ASM.StartTime DESC";
            cmd = new OleDbCommand(StrSql, conn);
            Adpt = new OleDbDataAdapter(cmd);
            if (EntityCode.Length > 1)
            {
                cmd.Parameters.AddWithValue("@EntityCode", EntityCode);
            }
            if (startTime.Length > 0 && EndTime.Length > 0)
            {
                if (DateTime.TryParse(startTime, cul, DateTimeStyles.None, out todate) && DateTime.TryParse(EndTime, cul, DateTimeStyles.None, out fromdate))
                {
                    cmd.Parameters.AddWithValue("@fromparam", startTime);
                    cmd.Parameters.AddWithValue("@tillparam", EndTime);
                }
            }
            Adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }
    #endregion
    #endregion
}
