using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;
using System.Data.SqlClient;
/// <summary>
/// Summary description for MasterVillageDAL
/// </summary>
public class MasterVillageDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConn2"].ConnectionString);
    OleDbCommand cmd = null;
    OleDbDataAdapter da = null;
    #endregion

    #region CONSTRUCTOR
    public MasterVillageDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public DataTable CreateVillageTypeCache(string entitycode)
    {
        DataTable dt = null;       
        try
        {
            string selectQry = "SELECT  VILLAGEID,VILLAGENAME,VILLAGEDESC,ENTRYBY,CONVERT(varchar(10),ENTRYDATE,103)ENTRYDATE  FROM MASTERVILLAGETYPE  WHERE ENTITYCODE=? ORDER BY UPPER(VILLAGENAME)";
            dt = new DataTable();
            cmd = new OleDbCommand(selectQry, conn);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            da = new OleDbDataAdapter(cmd);
            da.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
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
        return dt;
    }

    public void SaveVillage(MasterVillageType village)
    {
        string sql = null;
        try
        {
            if (village.BtnType.Equals("Save"))
            {
                sql = "INSERT INTO MASTERVILLAGETYPE(VILLAGEID,VILLAGENAME,VILLAGEDESC,ENTRYBY,ENTRYDATE,ENTITYCODE) VALUES(sysdb.ssma_oracle.db_get_next_sequence_value(N'HSPRINT', N'dbo', N'SEQ_HCOMM_OTID'),?,?,?,sysdatetime(),?)";
            }
            else
            {
                sql = "UPDATE MASTERVILLAGETYPE SET VILLAGENAME=?,VILLAGEDESC=?,ENTRYBY=?,ENTRYDATE=sysdatetime(),ENTITYCODE=?  WHERE VILLAGEID=? ";
            }
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vITEMTYPE", village.VillageName);
            cmd.Parameters.AddWithValue("@vITEMDESC", village.VillageDesc);
            cmd.Parameters.AddWithValue("@vENTRYBY", village.EntryBy);
            cmd.Parameters.AddWithValue("@ventitycode", village.EntityCode);
            if (village.BtnType.Equals("Update"))
            {
                cmd.Parameters.AddWithValue("@vITEMID", village.VillageId);
            }

            conn.Open();
            cmd.ExecuteNonQuery();
            
        }
        catch (Exception Ex)
        {
            throw Ex;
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

    public DataTable  GetPayerVillage(string entitycode)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt =null;
      
        try
        {
            dt = new DataTable();
            string selectQry = "SELECT  VILLAGEID,UPPER(VILLAGENAME) VILLAGENAME, VILLAGE_CODE FROM MASTERVILLAGETYPE  WHERE ENTITYCODE=@entitycode ORDER BY VILLAGENAME";
            cmd = new SqlCommand(selectQry, conn1);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            da = new SqlDataAdapter(cmd);
            da.Fill(dt);
           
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
           if(cmd!=null)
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

    public DataTable GetPayerVillageByTaluk(string entitycode , string DistrictCode, string talukCode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;

        try
        {
            dt = new DataTable();
            string selectQry = "SELECT  UPPER(VILLAGENAME) VILLAGENAME, VILLAGE_CODE FROM MASTERVILLAGETYPE  WHERE ENTITYCODE=? and DISTRICT_CODE=? and TALUK_CODE=? ORDER BY VILLAGENAME";
            cmd = new OleDbCommand(selectQry, conn);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            cmd.Parameters.AddWithValue("@vDistrictCode", DistrictCode);
            cmd.Parameters.AddWithValue("@vTalukCode", talukCode);
            da = new OleDbDataAdapter(cmd);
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

    public DataTable GetPayerLGDVillageByTaluk(string entitycode, string DistrictCode, string talukCode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;

        try
        {
            dt = new DataTable();
            string selectQry = "SELECT [Village_Name(In_English)] VILLAGENAME, [Village_Code] VILLAGE_CODE FROM LGD_VILLAGE_MASTER  WHERE District_Code=? and [Sub_District_Code]=? ORDER BY VILLAGENAME";
            cmd = new OleDbCommand(selectQry, conn);
            cmd.Parameters.AddWithValue("@vDistrictCode", DistrictCode);
            cmd.Parameters.AddWithValue("@vTalukCode", talukCode);
            da = new OleDbDataAdapter(cmd);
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
    #endregion

}
