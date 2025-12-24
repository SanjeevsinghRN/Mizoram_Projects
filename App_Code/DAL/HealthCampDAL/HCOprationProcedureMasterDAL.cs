using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;

public class HCOprationProcedureMasterDAL
{
	
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public HCOprationProcedureMasterDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    
    #region PUBLIC METHODS
    public void InsertUpdateOpProcedure(string btnType, string entitycode, string OpProcedure, string UserId, string OpProcedureID)
    {
        OleDbCommand cmd = null;
        string sql = "";
        try
        {
            if (btnType.Equals("Save"))
            {
                sql = "INSERT INTO HC_OP_PROCEDURE_MASTER(ENTITY_CODE ,OP_PROCEDURE ,UPDATED_BY ,UPDATE_TIME ) VALUES(?,?,?,GETDATE())";
            }
            else
            {
                sql = "UPDATE HC_OP_PROCEDURE_MASTER SET ENTITY_CODE=?,OP_PROCEDURE =?,UPDATED_BY=?,UPDATE_TIME=GETDATE() WHERE OP_PROCEDURE_ID  =? ";
            }
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ENTITY_CODE", entitycode);
            cmd.Parameters.AddWithValue("@OP_PROCEDURE", OpProcedure);
            cmd.Parameters.AddWithValue("@UPDATED_BY", UserId);
            if (btnType.Equals("Update"))
            {
                cmd.Parameters.AddWithValue("@OP_PROCEDURE_ID", Convert.ToDouble(OpProcedureID));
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

    public DataTable GetOpProcedure(String entitycode)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        string strQry = "";
        try
        {
            dt = new DataTable();
            strQry = "select OP_PROCEDURE_ID,ENTITY_CODE ,OP_PROCEDURE,UPDATED_BY ,(CONVERT(VARCHAR(10),UPDATE_TIME ,103)+' '+RIGHT(CONVERT(VARCHAR,UPDATE_TIME ,100),7))UPDATE_TIME  from  HC_OP_PROCEDURE_MASTER WHERE ENTITY_CODE  = ?";
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("@ENTITYCODE", entitycode);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dt);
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
        return dt;
    }

    public bool CheckOpProcedure(string entitycode, string OpProcedure)
    {
        OleDbDataReader dr = null;
        OleDbCommand cmd = null;
        bool flag = false;
        try
        {
            string strQry = "select *  from  HC_OP_PROCEDURE_MASTER WHERE ENTITY_CODE  = ? and OP_PROCEDURE=?";
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("@ENTITYCODE", entitycode);
            cmd.Parameters.AddWithValue("@OpProcedure", OpProcedure);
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
    #endregion

}
