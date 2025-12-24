using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;
using System.Data.SqlClient;


/// <summary>
/// Summary description for PayerTPAInsurerAffiliationDAL
/// </summary>
public class PayerTPAInsurerAffiliationDAL
{
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["SQLconn2"].ConnectionString);

    public PayerTPAInsurerAffiliationDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public DataTable FillAffiliationGrid(PayerAffentityTpaBO TpaAffBO)
    {
        long affCnt;
        string selectQry = "SELECT a.* FROM (SELECT TPACODE,TPANAME  FROM MASTERTPA EXCEPT SELECT a.TPACODE,a.TPANAME  FROM MASTERTPA a,ENTITY_TPA_AFFILIATION b WHERE a.TPACODE=b.TPACODE AND b.ENTITYCODE=?)a ORDER BY UPPER(a.TPANAME)";
        string affQry = "SELECT a.TPACODE,a.TPANAME  FROM MASTERTPA a,ENTITY_TPA_AFFILIATION b WHERE a.TPACODE=b.TPACODE AND b.ENTITYCODE=?  ORDER BY UPPER(a.TPANAME)";
        DataTable dt = new DataTable();
        DataTable dt1 = new DataTable();
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        try
        {
            cmd = new OleDbCommand(selectQry, conn);
            cmd.Parameters.AddWithValue("@vENTITYCODE", TpaAffBO.EntityCode);
            da = new OleDbDataAdapter(cmd);
            da.Fill(dt);

            cmd = new OleDbCommand(affQry, conn);
            cmd.Parameters.AddWithValue("@vENTITYCODE", TpaAffBO.EntityCode);
            da = new OleDbDataAdapter(cmd);
            da.Fill(dt1);

            affCnt = dt1.Rows.Count;
            TpaAffBO.AffCnt = affCnt;
            dt1.Merge(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (da != null) { da.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt1;
    }

    public DataTable FillInsuranceAffiliationGrid(PayerAffentityTpaBO TpaAffBO)
    {
        long affCnt;
        string selectQry = "SELECT a.* FROM (SELECT  ENTITYCODE AS INSCOMPCODE,ENTITYNAME AS INSCOMPNAME FROM HSENTITY_VIEW WHERE ENTITYTYPE=? EXCEPT SELECT  a.ENTITYCODE,a.ENTITYNAME FROM HSENTITY_VIEW a ,ENTITY_INSURANCE_AFFILIATION b WHERE a.ENTITYCODE=b.INSCOMPCODE AND  a.ENTITYTYPE=? AND b.ENTITYCODE=?)a ORDER BY UPPER(a.INSCOMPNAME)";
        string affQry = "SELECT a.ENTITYCODE INSCOMPCODE,a.ENTITYNAME INSCOMPNAME FROM HSENTITY_VIEW a ,ENTITY_INSURANCE_AFFILIATION b WHERE a.ENTITYCODE=b.INSCOMPCODE AND a.ENTITYTYPE=? AND b.ENTITYCODE=? ORDER BY UPPER(a.ENTITYNAME)";
        DataTable dt = new DataTable();
        DataTable dt1 = new DataTable();
        OleDbCommand cmd = null;
        OleDbCommand cmd1 = null;
        OleDbDataAdapter da = null;
        try
        {
            cmd = new OleDbCommand(selectQry, conn);
            cmd.Parameters.AddWithValue("@vENTITYTYPE", "I");
            cmd.Parameters.AddWithValue("@vENTITYTYPE1", "I");
            cmd.Parameters.AddWithValue("@vENTITYCODE", TpaAffBO.EntityCode);
            da = new OleDbDataAdapter(cmd);
            da.Fill(dt);

            cmd1 = new OleDbCommand(affQry, conn);
            cmd1.Parameters.AddWithValue("@vENTITYTYPE", "I");
            cmd1.Parameters.AddWithValue("@vENTITYCODE", TpaAffBO.EntityCode);

            da = new OleDbDataAdapter(cmd1);
            da.Fill(dt1);

            affCnt = dt1.Rows.Count;
            TpaAffBO.AffCnt = affCnt;
            dt1.Merge(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (da != null) { da.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            TpaAffBO = null;
        }
        return dt1;
    }

    public DataTable FillUpdateTPA(PayerAffentityTpaBO TpaAffBO)
    {
        string affQry = "SELECT a.TPACODE,a.TPANAME  FROM MASTERTPA a,ENTITY_TPA_AFFILIATION b WHERE a.TPACODE=b.TPACODE AND b.ENTITYCODE=?  ORDER BY UPPER(a.TPANAME)";
        DataTable dt1 = new DataTable();
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        try
        {
            cmd = new OleDbCommand(affQry, conn);
            cmd.Parameters.AddWithValue("@vENTITYCODE", TpaAffBO.EntityCode);
            da = new OleDbDataAdapter(cmd);
            da.Fill(dt1);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (da != null) { da.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            TpaAffBO = null;
        }
        return dt1;
    }

    public void UpdateTPAAff(string EntityCode, DataTable Dt, string status)
    {
        
        SqlCommand affcmd = null;
        SqlCommand delcmd = null;
        try
        {
            conn1.Open();
            if (status == "Update")
            {
                affcmd = new SqlCommand("PAYER_AFFENTITY_TPA$AFFILIATE_ENTITY_TPA",conn1);
                affcmd.CommandType = CommandType.StoredProcedure;
                affcmd.Parameters.AddWithValue("@ENTITYCODE", EntityCode);
                SqlParameter param = affcmd.Parameters.AddWithValue("@TPA", SqlDbType.Structured);
                param.Value = Dt;
                affcmd.ExecuteNonQuery();
            }

            else if (status == "Del")
            {
                conn1.Close();
                conn1.Open();
                delcmd = new SqlCommand();
                delcmd.Connection = conn1;
                delcmd.CommandText = "PAYER_AFFENTITY_TPA$UNAFFILIATE_ENTITY_TPA";
                delcmd.CommandType = CommandType.StoredProcedure;
                delcmd.Parameters.AddWithValue("@ENTITYCODE", EntityCode);
                SqlParameter param = delcmd.Parameters.AddWithValue("@TPA", SqlDbType.Structured);
                param.Value = Dt;
                delcmd.ExecuteNonQuery();
            }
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
            if (affcmd != null) { affcmd.Dispose(); }
            if (delcmd != null) { delcmd.Dispose(); }
          
        }
    }

    public void UpdateINSAff(string EntityCode, DataTable Dt, string status)
    {

        SqlCommand affcmd = null;
        SqlCommand delcmd = null;
        try
        {
            conn1.Open();
            if (status=="Update")
            {
                affcmd = new SqlCommand();
                affcmd.Connection = conn1;
                affcmd.CommandText = "Payer_Affentity_Tpa$AFFILIATE_ENTITY_INSURANCE";
                affcmd.CommandType = CommandType.StoredProcedure;
                affcmd.Parameters.AddWithValue("@ENTITYCODE", EntityCode);
                SqlParameter param = affcmd.Parameters.AddWithValue("@INSCOMPCODE", SqlDbType.Structured);
                param.Value = Dt;
                affcmd.ExecuteNonQuery();
            }

           else if (status=="Del")
            {
                //conn1.Close();
                //conn1.Open();
                delcmd = new SqlCommand();
                delcmd.Connection = conn1;
                delcmd.CommandText = "Payer_Affentity_Tpa$UNAFFILIATE_ENTITY_INSURANCE";
                delcmd.CommandType = CommandType.StoredProcedure;
                delcmd.Parameters.AddWithValue("@ENTITYCODE", EntityCode);
                SqlParameter param = delcmd.Parameters.AddWithValue("@INSCOMPCODE", SqlDbType.Structured);
                param.Value = Dt;
                delcmd.ExecuteNonQuery();
            }
         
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
            if (affcmd != null) { affcmd.Dispose(); }
            if (delcmd != null) { delcmd.Dispose(); }
       
        }
    }

    public DataTable PayerInsuranceAff(string entitycode)
    {
        string affQry = "SELECT INSCOMPCODE,INSCOMPNAME FROM MASTERINSURANCECOMPANY WHERE INSCOMPCODE IN(SELECT INSCOMPCODE FROM ENTITY_INSURANCE_AFFILIATION WHERE ENTITYCODE=?)";
        DataTable dt1 = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        try
        {
            dt1 = new DataTable();
            cmd = new OleDbCommand(affQry, conn);
            cmd.Parameters.AddWithValue("@vENTITYCODE", entitycode);
            da = new OleDbDataAdapter(cmd);
            da.Fill(dt1);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (da != null) { da.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }

        }
        return dt1;
    }

    public DataTable PayerTPAAff(string entitycode)
    {
        string affQry = "SELECT TPACODE,TPANAME FROM MASTERTPA WHERE TPACODE IN(SELECT TPACODE FROM ENTITY_TPA_AFFILIATION WHERE ENTITYCODE=?)";
        DataTable dt1 = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        try
        {
            dt1 = new DataTable();
            cmd = new OleDbCommand(affQry, conn);
            cmd.Parameters.AddWithValue("@vENTITYCODE", entitycode);
            da = new OleDbDataAdapter(cmd);
            da.Fill(dt1);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (da != null) { da.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }

        }
        return dt1;
    }

    public DataTable FillUpdateINS(PayerAffentityTpaBO TpaAffBO)
    {
        DataTable dt1 = new DataTable();
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        string affQry = "SELECT  a.ENTITYCODE INSCOMPCODE,a.ENTITYNAME INSCOMPNAME FROM HSENTITY_VIEW a ,ENTITY_INSURANCE_AFFILIATION b WHERE a.ENTITYCODE=b.INSCOMPCODE AND a.ENTITYTYPE=? AND b.ENTITYCODE=? ORDER BY UPPER(a.ENTITYNAME)";
        try
        {
            cmd = new OleDbCommand(affQry, conn);
            cmd.Parameters.AddWithValue("@vENTITYTYPE", "I");
            cmd.Parameters.AddWithValue("@vENTITYCODE", TpaAffBO.EntityCode);
            da = new OleDbDataAdapter(cmd);
            da.Fill(dt1);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (da != null) { da.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            TpaAffBO = null;
        }
        return dt1;
    }


}
