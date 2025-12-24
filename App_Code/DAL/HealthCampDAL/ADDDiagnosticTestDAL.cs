using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;


public class ADDDiagnosticTestDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public ADDDiagnosticTestDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public void UpdateInsertDiagnosticsTest(string DCTESTNAME, string DESCRIPTION, int SPECIALITYID, int DCTESTID, string FLAG, string entitycode, string CREATEDBY)
    {
        OleDbCommand cmd = null;
        try
        {
            string Sql = "";
            if (FLAG == "Update")
            {
                Sql = "UPDATE HC_DIAG_TEST_MASTER set DCTESTNAME=?,DESCRIPTION=? where SPECIALITY_ID=? AND DCTESTID=?";
            }
            else
            {
                Sql = "INSERT INTO HC_DIAG_TEST_MASTER(DCTESTNAME,DESCRIPTION,SPECIALITY_ID,ENTITY_CODE,CREATED_BY,CREATED_ON) VALUES(?,?,?,?,?,GETDATE())";
            }
            cmd = new OleDbCommand(Sql, conn);
            cmd.Parameters.AddWithValue("@DCTESTNAME", DCTESTNAME);
            cmd.Parameters.AddWithValue("@DESCRIPTION", DESCRIPTION);
            cmd.Parameters.AddWithValue("@SPECIALITYID", SPECIALITYID);
            if (FLAG == "Update")
            {
                cmd.Parameters.AddWithValue("@DCTESTID", DCTESTID);
            }
            else
            {
                cmd.Parameters.AddWithValue("@ENTITY_CODE", entitycode);
                cmd.Parameters.AddWithValue("@CREATED_BY", CREATEDBY);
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
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
            if (cmd != null) cmd.Dispose();
        }

    }

    public DataTable FillDctestGrid(string  specialityId)
    {
        DataTable globalDataTable = null;
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        try
        {
            globalDataTable = new DataTable();
            //string aff_query = "select ENTITY_CODE,DCTESTID,DCTESTNAME,DESCRIPTION,CREATED_BY,(CONVERT(VARCHAR(10),CREATED_ON ,103)+' '+RIGHT(CONVERT(VARCHAR,CREATED_ON ,100),7))CREATED_ON  from HC_DIAG_TEST_MASTER where SPECIALITY_ID=?";
            string aff_query = "select ENTITY_CODE,DCTESTID,DCTESTNAME,DESCRIPTION,CREATED_BY,(CONVERT(VARCHAR(10),CREATED_ON ,103)+' '+RIGHT(CONVERT(VARCHAR,CREATED_ON ,100),7))CREATED_ON,ENTITY_CODE,SPECIALITY_ID  from HC_DIAG_TEST_MASTER where SPECIALITY_ID=?";
            cmd = new OleDbCommand(aff_query, conn);
            cmd.Parameters.AddWithValue("@specialityId",Convert.ToDouble(specialityId));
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

    public string[] DctestInfo(int Dctestid)
    {
        OleDbCommand cmd = null;
        OleDbDataReader Odr=null;
        string[] DcTest = new string[2];
        try
        {
            string SelectQuery = "SELECT DCTESTNAME,DESCRIPTION FROM  HC_DIAG_TEST_MASTER where DCTESTID=?";
            cmd = new OleDbCommand(SelectQuery, conn);
            cmd.Parameters.AddWithValue("@Dctestid", Dctestid);
            conn.Open();
            Odr = cmd.ExecuteReader();
            if(Odr.Read())
            {
                DcTest[0]= Odr["DCTESTNAME"].ToString();
                DcTest[1] = Odr["DESCRIPTION"].ToString();
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (Odr != null)
            {
                Odr.Close();
                Odr.Dispose();
            }
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }
           

        }
        return DcTest;
    }

    public bool CheckDiagnosticsTest(string entitycode, string DCTESTNAME, int SPECIALITYID)
    {
        OleDbDataReader dr = null;
        OleDbCommand cmd = null;
        bool flag = false;
        try
        {
            string strQry = "select *  from  HC_DIAG_TEST_MASTER WHERE ENTITY_CODE  = ? and DCTESTNAME=? and SPECIALITY_ID=?";
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("@ENTITYCODE", entitycode);
            cmd.Parameters.AddWithValue("@DCTESTNAME", DCTESTNAME);
            cmd.Parameters.AddWithValue("@SPECIALITYID", SPECIALITYID);
            conn.Open();
            dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                flag = true;
            }

        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (dr != null)
            {
                dr.Close();
                dr.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (cmd != null) cmd.Dispose();

        }
        return flag;
    }

    public DataTable GetTestsInvestigationsAuto(String entitycode)
    {
        DataTable dt = null;
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        try
        {
            dt = new DataTable();
            string sql = "select DCTESTID,DCTESTNAME,DESCRIPTION from HC_DIAG_TEST_MASTER where ENTITY_CODE=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ENTITYCODE", entitycode);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dt);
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
        return dt;
    }
    
    #endregion
}
