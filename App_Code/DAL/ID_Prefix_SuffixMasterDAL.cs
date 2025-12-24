using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;

public class ID_Prefix_SuffixMasterDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public ID_Prefix_SuffixMasterDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    public void insertIDPrefixSuffix(ID_Prefix_SuffixMasterBO objID_Prefix_SuffixMasterBO,string entitycode)
    {
        OleDbCommand cmd = null;
        string sql = "";
        OleDbDataReader dr = null;
        try
        {
            sql = "select * from ID_Prefix_Suffix where entitycode=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            conn.Open();
            dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                sql = "UPDATE ID_Prefix_Suffix SET MEMBERIDPREFIX=? ,MEMBERIDSUFFIX=?,PREAUTHAUTHNOPREFIX=?,PREAUTHAUTHNOSUFFIX=?,CLAIMAUTHNOPREFIX=?,CLAIMAUTHNOSUFFIX=?,REIMBURSEMENTAUTHNOPREFIX=?,REIMBURSEMENTAUTHNOSUFFIX=?,ENTITYCODEPREFIX=?,ENTITYCODESUFFIX =? where entitycode=?";
                cmd = new OleDbCommand(sql, conn);
            }
            else
            {
                sql = "INSERT INTO ID_Prefix_Suffix(MEMBERIDPREFIX ,MEMBERIDSUFFIX ,PREAUTHAUTHNOPREFIX ,PREAUTHAUTHNOSUFFIX ,CLAIMAUTHNOPREFIX ,CLAIMAUTHNOSUFFIX ,REIMBURSEMENTAUTHNOPREFIX ,REIMBURSEMENTAUTHNOSUFFIX, ENTITYCODEPREFIX, ENTITYCODESUFFIX,entitycode) VALUES(?,?,?,?,?,?,?,?,?,?,?)";
                cmd = new OleDbCommand(sql, conn);
            }
            cmd.Parameters.AddWithValue("vMEMBERIDPrefix", objID_Prefix_SuffixMasterBO.MEMBERIDPrefix);
            cmd.Parameters.AddWithValue("vMEMBERIDSuffix", objID_Prefix_SuffixMasterBO.MEMBERIDSuffix);
            cmd.Parameters.AddWithValue("vPreAuthAuthNOPrefix", objID_Prefix_SuffixMasterBO.PreAuthAuthNOPrefix);
            cmd.Parameters.AddWithValue("vPreAuthAuthNOSuffix", objID_Prefix_SuffixMasterBO.PreAuthAuthNOSuffix);
            cmd.Parameters.AddWithValue("vClaimAuthNOPrefix", objID_Prefix_SuffixMasterBO.ClaimAuthNOPrefix);
            cmd.Parameters.AddWithValue("vClaimAuthNOSuffix", objID_Prefix_SuffixMasterBO.ClaimAuthNOSuffix);
            cmd.Parameters.AddWithValue("vReImbursementAuthNOPrefix", objID_Prefix_SuffixMasterBO.ReImbursementAuthNOPrefix);
            cmd.Parameters.AddWithValue("vReImbursementAuthNOSuffix", objID_Prefix_SuffixMasterBO.ReImbursementAuthNOSuffix);
            cmd.Parameters.AddWithValue("vReImbursementAuthNOSuffix", objID_Prefix_SuffixMasterBO.ENTITYCODEPREFIX);
            cmd.Parameters.AddWithValue("vReImbursementAuthNOSuffix", objID_Prefix_SuffixMasterBO.ENTITYCODESUFFIX);
            cmd.Parameters.AddWithValue("ventitycode",entitycode);
            cmd.ExecuteNonQuery();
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
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }

    public DataTable display(string entitycode)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter oda = null;
        try
        {
            dt = new DataTable();
            string sql = "select *  FROM ID_Prefix_Suffix where entitycode=?";
            cmd = new OleDbCommand(sql,conn);
            cmd.Parameters.AddWithValue("vEntitycode", entitycode);
            oda = new OleDbDataAdapter(cmd);
            oda.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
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
}


