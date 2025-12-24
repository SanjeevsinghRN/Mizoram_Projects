using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Data.OleDb;

/// <summary>
/// Summary description for entityMemberTalukDAL
/// </summary>
public class entityMemberTalukDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public entityMemberTalukDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    public void SaveTaluk(ENTITY_TALUK TalukBo)
    {
        OleDbCommand cmd = null;

        try
        {
            string sql = "INSERT INTO ENTITY_TALUK(TALUKID,TALUKNAME,ENTRYBY,ENTRYDATE,ENTITYCODE) VALUES(sysdb.ssma_oracle.db_get_next_sequence_value(N'HSPRINT', N'dbo', N'SEQ_HCOMM_OTID'),?,?,sysdatetime(),?)";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("talukname", TalukBo.TalukName);
            cmd.Parameters.AddWithValue("entryby", TalukBo.EntryBy);
            cmd.Parameters.AddWithValue("entitycode", TalukBo.EntityCode);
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
            if (cmd != null) { cmd.Dispose(); }
        }
    }

    public void DeleteTaluk(ENTITY_TALUK TalukBo)
    {
        OleDbCommand cmd = null;

        try
        {
            string sql = "DELETE FROM ENTITY_TALUK WHERE ENTITYCODE=? and talukname=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("vEntitycode", TalukBo.EntityCode);
            cmd.Parameters.AddWithValue("vtalukname", TalukBo.TalukName);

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
            if (cmd != null) { cmd.Dispose(); }
        }
    }

    public DataTable FillTaluk(ENTITY_TALUK TalukBo)
    {
        string sql = "";
        OleDbCommand cmd = null;
        OleDbDataAdapter oda = null;
        DataTable TalukDt = null;
        try
        {
            if (TalukBo.EntryBy.Contains("HS Power User") || TalukBo.EntryBy.Contains("Super"))
            {
                sql = " SELECT a.ENTITYCODE,b.entityname,a.talukname FROM ENTITY_TALUK a,HSENTITY_VIEW b WHERE a.entitycode=b.entitycode  ORDER BY b.entityname";
            }
            else
            {
                sql = " SELECT a.ENTITYCODE,b.entityname,a.TALUKNAME FROM ENTITY_TALUK a,HSENTITY_VIEW b WHERE a.entitycode=b.entitycode and a.entitycode=? ORDER BY b.entityname ";
            }
            //sql = " SELECT a.ENTITYCODE,b.entityname,a.talukname FROM ENTITY_TALUK a,HSENTITY_VIEW b WHERE a.entitycode=b.entitycode  ORDER BY b.entityname";
            cmd = new OleDbCommand(sql, conn);
            if (TalukBo.EntityCode.Length > 2)
            {
                cmd.Parameters.AddWithValue("vENTITYCODE", TalukBo.EntityCode);
            }
            oda = new OleDbDataAdapter(cmd);
            TalukDt = new DataTable();
            oda.Fill(TalukDt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (oda != null) { oda.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return TalukDt;
    }

    public void GetEntityTaluk(string EntityCode)
    {
        OleDbCommand cmd = null;
        DataTable dt = null;
        OleDbDataAdapter da = null;
        try
        {
            string selectQry = "SELECT Talukname, TALUK_CODE FROM ENTITY_TALUK WHERE entitycode=? order by Talukname";
            cmd = new OleDbCommand(selectQry, conn);
            cmd.Parameters.AddWithValue("@entitycode", EntityCode);
            da = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);

            string cachekey = EntityCode + "EnablePayerTaluk";
            if (dt.Rows.Count > 0)
            {
                HttpRuntime.Cache.Insert(cachekey, "Y", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
                string cachekey1 = EntityCode + "_PayerTaluk";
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
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (dt != null)
            { dt.Dispose(); }
            if (da != null)
            { da.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }

    }

    public void GetEntityTalukByDistrict(string EntityCode, string DistrictCode)
    {
        OleDbCommand cmd = null;
        DataTable dt = null;
        OleDbDataAdapter da = null;
        try
        {
            string selectQry = "SELECT TALUKNAME TALUK_TNMAE, TALUK_CODE FROM ENTITY_TALUK WHERE entitycode=? and DISTRICT_CODE=? order by Talukname";
            cmd = new OleDbCommand(selectQry, conn);
            cmd.Parameters.AddWithValue("@entitycode", EntityCode);
            cmd.Parameters.AddWithValue("@DISTRICT_CODE", DistrictCode);
            da = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);

            string cachekey = EntityCode + "EnablePayerTaluk_" + DistrictCode;
            if (dt.Rows.Count > 0)
            {
                HttpRuntime.Cache.Insert(cachekey, "Y", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
                string cachekey1 = EntityCode + "_PayerTaluk_" + DistrictCode;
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
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (dt != null)
            { dt.Dispose(); }
            if (da != null)
            { da.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }

    }

    public void GetEntityLGDTalukByDistrict(string EntityCode, string DistrictCode)
    {
        OleDbCommand cmd = null;
        DataTable dt = null;
        OleDbDataAdapter da = null;
        try
        {
            string selectQry = "SELECT [Sub_District_Name_(In_English)] TALUK_TNMAE, [Sub_District_Code] TALUK_CODE FROM LGD_TALUK_MASTER WHERE [District_code]=? order by [Sub_District_Name_(In_English)]";
            cmd = new OleDbCommand(selectQry, conn);
            cmd.Parameters.AddWithValue("@DISTRICT_CODE", DistrictCode);
            da = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);

            string cachekey = EntityCode + "EnablePayerLGDTaluk_" + DistrictCode;
            if (dt.Rows.Count > 0)
            {
                HttpRuntime.Cache.Insert(cachekey, "Y", null, DateTime.Now.AddDays(1), TimeSpan.Zero);
                string cachekey1 = EntityCode + "_PayerLGDTaluk_" + DistrictCode;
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
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (dt != null)
            { dt.Dispose(); }
            if (da != null)
            { da.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }

    }
    #endregion
}
