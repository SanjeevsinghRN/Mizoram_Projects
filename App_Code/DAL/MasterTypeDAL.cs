using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Data.OleDb;
using System.Data.SqlClient;

/// <summary>
/// Summary description for MasterTypeDAL
/// </summary>
public class MasterTypeDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["SQLconn2"].ConnectionString);
    //string mastertypecode = "";
    //string mastertypedesc = "";
    //string userid = "";
    //string btntype = "";
    #endregion

    #region CONSTRUCTORS
    public MasterTypeDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion


    public void SaveUpdateMasterType(string mastertypecode, string mastertypedesc, string userid, string btntype)
    {
        OleDbCommand cmd = null;
        string sql = "";

        try
        {
            if (btntype == "save")
            {
                sql = @"INSERT INTO MASTERTYPE(MASTER_TYPE_CODE,MASTER_TYPE_DESC,UPDATE_BY,UPDATE_TIME) VALUES (?,?,?,SYSDATETIME())";
                cmd = new OleDbCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MASTER_TYPE_CODE", mastertypecode);
                cmd.Parameters.AddWithValue("@MASTER_TYPE_DESC", mastertypedesc);
                cmd.Parameters.AddWithValue("@UPDATE_BY", userid);
            }
            else
            {
                sql = @"UPDATE MASTERTYPE SET MASTER_TYPE_DESC=?,UPDATE_BY=?,UPDATE_TIME=SYSDATETIME() WHERE MASTER_TYPE_CODE=?";
                cmd = new OleDbCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MASTER_TYPE_DESC", mastertypedesc);
                cmd.Parameters.AddWithValue("@UPDATE_BY", userid);
                cmd.Parameters.AddWithValue("@MASTER_TYPE_CODE", mastertypecode);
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

    public DataTable fillmastertype()
    {

        string sql1 = "";
        OleDbCommand cmd1 = null;
        DataTable dt = null;
        OleDbDataAdapter adpt = null;
        try
        {
            sql1 = @"SELECT MASTER_TYPE_CODE,MASTER_TYPE_DESC,UPDATE_BY,
                    convert(varchar(10), UPDATE_TIME,103)+' '+RIGHT(convert(varchar, UPDATE_TIME,100),7)UPDATE_TIME FROM MASTERTYPE";
            cmd1 = new OleDbCommand(sql1, conn);
            adpt = new OleDbDataAdapter(cmd1);
            dt = new DataTable();
            adpt.Fill(dt);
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
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable loadmastertype()
    {

        string sql = "";
        OleDbCommand cmd = null;
        DataTable dt = null;
        OleDbDataAdapter adpt = null;

        try
        {

            sql = " SELECT MASTER_TYPE_CODE,MASTER_TYPE_DESC FROM MASTERTYPE ";
            cmd = new OleDbCommand(sql, conn);

            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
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
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
        }
        return dt;

    }

    public bool alreadyExists(string mastertypecode)
    {
        OleDbCommand cmd = null;
        OleDbDataReader dr = null;
        bool exists = false;
        try
        {
            string sql = "SELECT MASTER_TYPE_CODE FROM MASTERTYPE WHERE MASTER_TYPE_CODE = ? ";

            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("MASTER_TYPE_CODE", mastertypecode);
            conn.Open();
            dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                exists = true;
            }
            dr.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (dr != null)
            {
                dr.Close();
                dr.Dispose();
            }
            if (conn.State == ConnectionState.Open) conn.Close();
        }
        return exists;
    }

    public bool alreadyExistsdesc(string mastertypedesc)
    {
        OleDbCommand cmd = null;
        OleDbDataReader dr = null;
        bool exists = false;
        try
        {
            string sql = "SELECT MASTER_TYPE_DESC FROM MASTERTYPE WHERE MASTER_TYPE_DESC = ? ";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("MASTER_TYPE_DESC", mastertypedesc);
            conn.Open();
            dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                exists = true;
            }
            dr.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (dr != null)
            {
                dr.Close();
                dr.Dispose();
            }
            if (conn.State == ConnectionState.Open) conn.Close();
        }
        return exists;
    }

    public bool alreadyExistsdescmaster(string mastertypecode, string masterdata, string entitycode)
    {
        OleDbCommand cmd = null;
        OleDbDataReader dr = null;
        bool exists = false;
        try
        {
            string sql = "SELECT MASTER_TYPE_DATA_ID FROM MASTERTYPEDATA with (nolock) WHERE MASTER_TYPE_CODE =? AND MASTER_DATA = ? AND ENTITYCODE = ?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("MASTER_TYPE_CODE", mastertypecode);
            cmd.Parameters.AddWithValue("MASTER_DATA", masterdata);
            cmd.Parameters.AddWithValue("ENTITYCODE", entitycode);
            conn.Open();
            dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                exists = true;
            }
            dr.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (conn.State == ConnectionState.Open) conn.Close();
            if (dr != null)
            {
                dr.Close();
                dr.Dispose();
            }
        }
        return exists;
    }

    public void SaveUpdateMasterTypeData(string mastertypedataid, string mastertypecode, string mastertypedata, string entitycode1, string userid, string btntype)
    {
        OleDbCommand cmd = null;
        string sql = "";
        string id = "";
        OleDbDataReader dr = null;
        try
        {
            if (btntype == "save")
            {
                sql = @"SELECT  CAST(sysdb.ssma_oracle.db_get_next_sequence_value(N'HSPRINT', N'dbo', N'SEQ_HC_REFNO') AS NUMERIC)";
                cmd = new OleDbCommand(sql, conn);
                conn.Open();
                dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    id = Convert.ToString(dr[0]);
                }
                dr.Close();
                sql = @"INSERT INTO MASTERTYPEDATA (MASTER_TYPE_DATA_ID,MASTER_TYPE_CODE,MASTER_DATA,ENTITYCODE,UPDATE_BY,UPDATE_TIME) VALUES(?,?,?,?,?,SYSDATETIME())";
                cmd = new OleDbCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MASTER_TYPE_DATA_ID", id);
                cmd.Parameters.AddWithValue("@MASTER_TYPE_CODE", mastertypecode);
                cmd.Parameters.AddWithValue("@MASTER_DATA", mastertypedata);
                cmd.Parameters.AddWithValue("@ENTITYCODE", entitycode1);
                cmd.Parameters.AddWithValue("@UPDATE_BY", userid);
            }
            else
            {
                sql = @"UPDATE MASTERTYPEDATA SET MASTER_DATA=?,UPDATE_BY=?,UPDATE_TIME=SYSDATETIME() WHERE ENTITYCODE=? AND MASTER_TYPE_DATA_ID=?";
                cmd = new OleDbCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MASTER_DATA", mastertypedata);
                cmd.Parameters.AddWithValue("@UPDATE_BY", userid);
                cmd.Parameters.AddWithValue("@ENTITYCODE", entitycode1);
                cmd.Parameters.AddWithValue("@MASTER_TYPE_DATA_ID", mastertypedataid);
                //conn.Open();
            }
            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (conn.State == ConnectionState.Open) conn.Close();
            if (dr != null)
            {
                dr.Close();
                dr.Dispose();
            }
        }
    }

    public DataTable fillmastertypedata(string entitycode)
    {
        string sql = "";
        OleDbCommand cmd = null;
        DataTable dt = new DataTable();
        OleDbDataAdapter adpt = null;
        try
        {
            sql = @"SELECT a.MASTER_TYPE_DATA_ID,a.MASTER_TYPE_CODE,b.MASTER_TYPE_DESC,a.MASTER_DATA,a.UPDATE_BY
                    ,convert(varchar(10), a.UPDATE_TIME,103)+' '+RIGHT(convert(varchar, a.UPDATE_TIME,100),7)UPDATE_TIME1,ENTITYCODE FROM MASTERTYPEDATA a  with (nolock) 
                   INNER JOIN MASTERTYPE B  with (nolock) ON A.MASTER_TYPE_CODE=B.MASTER_TYPE_CODE WHERE a.ENTITYCODE=?";

            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("ENTITYCODE", entitycode);
            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (adpt != null) adpt.Dispose();
            if (cmd != null) cmd.Dispose();
            if (conn.State == ConnectionState.Open) conn.Close();
        }
        return dt;
    }

    public DataTable FillDiagnosticCenterGrade(string entitycode)
    {
        string sql = "";
        OleDbCommand cmd = null;
        DataTable dt = new DataTable();
        OleDbDataAdapter adpt = null;
        try
        {
            sql = "select MASTER_DATA from MASTERTYPEDATA  with (nolock) where MASTER_TYPE_CODE='PG'";

            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("ENTITYCODE", entitycode);
            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (adpt != null) adpt.Dispose();
            if (cmd != null) cmd.Dispose();
            if (conn.State == ConnectionState.Open) conn.Close();
        }
        return dt;
    }

    public DataTable fillmastertypeAff()
    {

        string sql = "";
        OleDbCommand cmd = null;
        DataTable dt = new DataTable();
        OleDbDataAdapter adpt = null;
        try
        {
            sql = @"SELECT MID,SUBMID,A.UPDATEDBY,convert(varchar(10), A.UPDATEDON,103)+' '+RIGHT(convert(varchar, A.UPDATEDON,100),7)UPDATEDON, A.UPDATEDON UPDATEDON1,
                    b.MASTER_TYPE_DESC MIDDESC ,c.MASTER_TYPE_DESC SUBMIDDESC FROM MASTERTYPE_AFF a LEFT OUTER JOIN MASTERTYPE b ON( a.MID=b.MASTER_TYPE_CODE) LEFT OUTER JOIN MASTERTYPE c ON(a.SUBMID=c.MASTER_TYPE_CODE) ORDER BY UPDATEDON1 DESC";
            cmd = new OleDbCommand(sql, conn);
            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (adpt != null) adpt.Dispose();
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public bool ExistsMasterTypeAff(string MID, string SUBMID, String oldSUBMID)
    {
        OleDbCommand cmd = null;
        OleDbDataReader dr = null;
        bool exists = false;
        try
        {
            string sql = "SELECT MID,SUBMID FROM MASTERTYPE_AFF WHERE (MID =? AND SUBMID=?) OR(MID = ? AND SUBMID=?)";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MID", MID);
            cmd.Parameters.AddWithValue("@SUBMID", SUBMID);
            cmd.Parameters.AddWithValue("@MID1", SUBMID);
            cmd.Parameters.AddWithValue("@SUBMID1", MID);
            conn.Open();
            dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                exists = true;
            }
            else
            {
                sql = "SELECT MID,SUBMID FROM MASTERDATA_AFF WHERE  MID =? AND SUBMID=?";
                cmd = new OleDbCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MID", MID);
                cmd.Parameters.AddWithValue("@SUBMID", oldSUBMID);
                dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    exists = true;
                }
            }
            dr.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (dr != null)
            {
                dr.Close();
                dr.Dispose();
            }
            if (cmd != null) cmd.Dispose();
            if (conn.State == ConnectionState.Open) conn.Close();
        }
        return exists;
    }

    public void SaveUpdateMasterTypeAff(string MID, string SUBMID, string OLDSUBMID, string userid, string btntype)
    {
        OleDbCommand cmd = null;
        string sql = "";
        try
        {
            if (btntype.Contains("Save"))
            {
                sql = @"INSERT INTO MASTERTYPE_AFF (MID,SUBMID,UPDATEDBY,UPDATEDON) VALUES(?,?,?,SYSDATETIME())";
                cmd = new OleDbCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MID", MID);
                cmd.Parameters.AddWithValue("@SUBMID", SUBMID);
                cmd.Parameters.AddWithValue("@UPDATEDBY", userid);
            }
            else
            {
                sql = @"UPDATE MASTERTYPE_AFF SET SUBMID=?,UPDATEDBY=?,UPDATEDON=SYSDATETIME() WHERE MID=? AND SUBMID=?";
                cmd = new OleDbCommand(sql, conn);
                cmd.Parameters.AddWithValue("@SUBMID", SUBMID);
                cmd.Parameters.AddWithValue("@UPDATEDBY", userid);
                cmd.Parameters.AddWithValue("@MID", MID);
                cmd.Parameters.AddWithValue("@SUBMID", OLDSUBMID);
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
            if (conn.State == ConnectionState.Open) conn.Close();
        }
    }

    public DataTable fillmasterDataAffGrid(string ENTITYCODE)
    {

        string sql = "";
        OleDbCommand cmd = null;
        DataTable dt = null;
        OleDbDataAdapter adpt = null;
        try
        {
            sql = @"SELECT MDATAFFID,MID,SUBMID,A.UPDATEDON UPDATEDON1,A.UPDATEDBY,convert(varchar(10), A.UPDATEDON,103)+' '+RIGHT(convert(varchar, A.UPDATEDON,100),7)UPDATEDON,
                    b.MASTER_TYPE_DESC MIDDESC ,c.MASTER_TYPE_DESC SUBMIDDESC,A.ENTITYCODE,d.MASTER_DATA MDATADESC,e.MASTER_DATA SUBMDATADESC FROM MASTERDATA_AFF a
                    LEFT OUTER JOIN MASTERTYPE b with (nolock) ON( a.MID=b.MASTER_TYPE_CODE) LEFT OUTER JOIN MASTERTYPE c ON(a.SUBMID=c.MASTER_TYPE_CODE) LEFT OUTER JOIN MASTERTYPEDATA d  with (nolock) ON(a.MDATAID=d.MASTER_TYPE_DATA_ID AND  a.ENTITYCODE= d.ENTITYCODE)
                    LEFT OUTER JOIN MASTERTYPEDATA e  with (nolock) ON(a.SUBMDATAID=e.MASTER_TYPE_DATA_ID AND  a.ENTITYCODE= e.ENTITYCODE) WHERE  a.ENTITYCODE=? ORDER BY UPDATEDON1 DESC";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ENTITYCODE", ENTITYCODE);
            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (adpt != null) adpt.Dispose();
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable fillmasterDataAff(string MID, string SUBMID, string ENTITYCODE)
    {

        string sql1 = "";
        OleDbCommand cmd1 = null;
        DataTable dt = null;
        OleDbDataAdapter adpt = null;
        string condqry = "";
        if (MID == "")
        {
            condqry = " AND  MASTER_TYPE_CODE = SUBMID AND SUBMID=? ";
        }
        else
        {
            condqry = " AND  MASTER_TYPE_CODE = MID AND MID=? ";
        }
        try
        {
            sql1 = @"SELECT DISTINCT a.MASTER_TYPE_DATA_ID,a.MASTER_TYPE_CODE,a.MASTER_DATA,
                    ENTITYCODE FROM MASTERTYPEDATA a  with (nolock),MASTERTYPE_AFF b  with (nolock) WHERE  ENTITYCODE=? " + condqry;
            cmd1 = new OleDbCommand(sql1, conn);
            cmd1.Parameters.AddWithValue("@ENTITYCODE", ENTITYCODE);
            if (MID == "")
            {
                cmd1.Parameters.AddWithValue("@SUBMID", SUBMID);
            }
            else
            {
                cmd1.Parameters.AddWithValue("@MID", MID);
            }
            adpt = new OleDbDataAdapter(cmd1);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (adpt != null) adpt.Dispose();
            if (cmd1 != null)
            {
                cmd1.Dispose();
            }
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public bool ExistsMasterDataAff(string MDATAID, string SUBMDATAID, string entitycode)
    {
        OleDbCommand cmd = null;
        OleDbDataReader dr = null;
        bool exists = false;
        try
        {
            string sql = "SELECT MID,SUBMID FROM MASTERDATA_AFF WHERE  ENTITYCODE=? AND (MDATAID =? AND SUBMDATAID=?  ) OR(MDATAID = ? AND SUBMDATAID=?)";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            cmd.Parameters.AddWithValue("@MID", MDATAID);
            cmd.Parameters.AddWithValue("@SUBMID", SUBMDATAID);
            cmd.Parameters.AddWithValue("@MID1", SUBMDATAID);
            cmd.Parameters.AddWithValue("@SUBMID1", MDATAID);
            conn.Open();
            dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                exists = true;
            }
            dr.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (conn.State == ConnectionState.Open) conn.Close();
            if (dr != null)
            {
                dr.Close();
                dr.Dispose();
            }
        }
        return exists;
    }

    public void SaveUpdateMasterDataAff(string MID, string SUBMID, string userid, string btntype, string Entitycode, string MDATAID, string SUBMDATAID, string Affid)
    {
        OleDbCommand cmd = null;

        string sql = "";
        try
        {
            if (btntype.Contains("Save"))
            {

                sql = @"INSERT INTO MASTERDATA_AFF (MDATAFFID,MID,SUBMID,MDATAID,SUBMDATAID,ENTITYCODE,UPDATEDBY,UPDATEDON) VALUES (CAST(sysdb.ssma_oracle.db_get_next_sequence_value(N'HSPRINT', N'dbo', N'SEQ_PAYERPOLICY') AS NUMERIC),?,?,?,?,?,?,SYSDATETIME())";
                cmd = new OleDbCommand(sql, conn);

                cmd.Parameters.AddWithValue("@MID", MID);
                cmd.Parameters.AddWithValue("@SUBMID", SUBMID);
                cmd.Parameters.AddWithValue("@MDATAID", Convert.ToInt64(MDATAID));
                cmd.Parameters.AddWithValue("@SUBMDATAID", Convert.ToInt64(SUBMDATAID));
                cmd.Parameters.AddWithValue("@Entitycode", Entitycode);
                cmd.Parameters.AddWithValue("@UPDATEDBY", userid);
            }
            else
            {
                sql = @"UPDATE MASTERDATA_AFF SET MDATAID=?,SUBMDATAID=?,UPDATEDBY=?,UPDATEDON=SYSDATETIME() WHERE MDATAFFID=? AND ENTITYCODE=?";
                cmd = new OleDbCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MDATAID", Convert.ToInt64(MDATAID));
                cmd.Parameters.AddWithValue("@SUBMDATAID", Convert.ToInt64(SUBMDATAID));
                cmd.Parameters.AddWithValue("@UPDATEDBY", userid);
                cmd.Parameters.AddWithValue("@MDATAFFID", Convert.ToInt64(Affid));
                cmd.Parameters.AddWithValue("@entitycode", Entitycode);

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
            if (conn.State == ConnectionState.Open) conn.Close();
        }
    }

    public DataTable GetMasterTypeData(string MasterTypeCode, string entitycode)
    {
        string sql = "";
        SqlCommand cmd = null;
        DataTable dt = null;
        SqlDataAdapter adpt = null;
        try
        {
            sql = @"Select * From MASTERTYPEDATA  with (nolock) Where MASTER_TYPE_CODE=@MasterTypeCode and (ENTITYCODE=@PUentitycode Or ENTITYCODE=@entitycode)";
            cmd = new SqlCommand(sql, conn1);
            cmd.Parameters.AddWithValue("@MasterTypeCode", MasterTypeCode);
            cmd.Parameters.AddWithValue("@PUentitycode", "HSPRINT");
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (adpt != null) adpt.Dispose();
            if (cmd != null) cmd.Dispose();
            if (conn1.State == ConnectionState.Open)
            {
                conn1.Close();
            }
        }
        return dt;

    }

    public string GetMasterTypeDataSet(string MasterTypeCode, string entitycode)
    {
        string sql = "";
        SqlCommand cmd = null;
        DataTable dt = null;
        SqlDataAdapter adpt = null;
        //MasterTypeCode = "POLYN";
        string MASTERTYPEDATA = "";
        try
        {
            sql = @"select MASTER_DATA from MASTERTYPEDATA  with (nolock) where MASTER_TYPE_CODE=@MasterTypeCode and ENTITYCODE=@entitycode order by UPDATE_TIME desc";
            cmd = new SqlCommand(sql, conn1);
            cmd.Parameters.AddWithValue("@MasterTypeCode", MasterTypeCode);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                MASTERTYPEDATA = dt.Rows[0]["MASTER_DATA"].ToString();
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (adpt != null) adpt.Dispose();
            if (cmd != null) cmd.Dispose();
            if (conn1.State == ConnectionState.Open)
            {
                conn1.Close();
            }
        }
        return MASTERTYPEDATA;
    }
    public DataTable GetTriggerPackages(string packageType, string entitycode)
    {
        string sql = "";
        SqlCommand cmd = null;
        DataTable dt = null;
        SqlDataAdapter adpt = null;
        try
        {
            sql = @"select * from TRIGGER_PACKAGE where PACKAGETYPE=@PACKAGETYPE and ENTITYCODE=@ENTITYCODE";
            cmd = new SqlCommand(sql, conn1);
            cmd.Parameters.AddWithValue("@PACKAGETYPE", packageType);
            cmd.Parameters.AddWithValue("@ENTITYCODE", entitycode);
            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);            
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (adpt != null) adpt.Dispose();
            if (cmd != null) cmd.Dispose();
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable GetAdditionalPercentage(string entitycode, string ownerType, string preauthFirstSubmitDate)
    {
        string sql = "";
        SqlCommand cmd = null;
        DataTable dt = null;
        SqlDataAdapter adpt = null;
        try
        {
            sql = @"select * from ADDITIONAL_PERCENTAGE where ENTITYCODE=@ENTITYCODE and OWNERTYPE=@OWNERTYPE and CONVERT(datetime,@SUBMIT_DATE,103) BETWEEN FROMDATE AND TODATE";
            cmd = new SqlCommand(sql, conn1);
            cmd.Parameters.AddWithValue("@ENTITYCODE", entitycode);
            cmd.Parameters.AddWithValue("@OWNERTYPE", ownerType);
            cmd.Parameters.AddWithValue("@SUBMIT_DATE", preauthFirstSubmitDate);

            adpt = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (adpt != null) adpt.Dispose();
            if (cmd != null) cmd.Dispose();
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
        }
        return dt;
    }
}
