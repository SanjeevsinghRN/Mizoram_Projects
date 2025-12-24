/*'**************************************************************************************************
'   File Name			: EmployerCorporateKeywordsDAL.cs
'   Author Name		    : Rekha singh
'   Date of creation	: 12/5/2011
'   Summary				: Employer Corporate Keywords DAL Details Page
'   Revision History
'   Date                Changed By              Summary
'--------------------------------------------------------------------------
'   [date changed]      [name]           		[summary of change made. You can place the 
'															Issue number if change is made against any
'															Issue else place a summary of change made.]
 * 12/5/2011          RekhaSingh           Created
' **************************************************************************************************/



using System;
using System.Data;
using System.Data.OleDb;
using System.Configuration;

/// <summary>
/// Summary description for EmployerCorporateKeywordsDAL
/// </summary>
public class EmployerCorporateKeywordsDAL
{
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
	public EmployerCorporateKeywordsDAL()
	{
		//
		// TODO: Add constructor logic here
		//
	}


    public DataTable GetEmployerKeyword()
    {
        DataTable dt = null;
        OleDbDataAdapter da = null;
        OleDbCommand cmd = null;

        try
        {
            dt = new DataTable();
            string selectQry = "SELECT  KeywordID,A.CORP, INSCOMPNAME CORPNAME,Keyword,UPDATEDBY,TO_CHAR(UPDATETIME,'dd/MM/yyyy HH12:MI:SS AM')UPDATETIME  FROM PAYER_CORP_KEYWORD A LEFT OUTER JOIN MASTERINSURANCECOMPANY B ON A.CORP = B.INSCOMPCODE ORDER BY LOWER(CORPNAME)";
            cmd = new OleDbCommand(selectQry, conn);
            da = new OleDbDataAdapter(cmd);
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

            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }

        return dt;
    }

    public void InsertUpdateEmployerKeyword(EmployerCorporateKeywordsBO objBO, bool IsInsert)
    {
        string sql = string.Empty;
        OleDbCommand cmd = null;

        try
        {
            if (IsInsert)
            {
                sql = "INSERT INTO PAYER_CORP_KEYWORD(KeywordID,CORP,Keyword,UPDATEDBY,UPDATETIME) VALUES(SEQ_PAYERPOLICY.NEXTVAL,?,?,?,SYSDATE)";
            }
            else
            {
                sql = "UPDATE PAYER_CORP_KEYWORD SET CORP=?,Keyword=?,UPDATEDBY=?,UPDATETIME=sysdate  WHERE KeywordID=? ";
            }

            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vCORP", objBO.Corp);
            cmd.Parameters.AddWithValue("@vKeyword", objBO.Keyword);
            cmd.Parameters.AddWithValue("@vUPDATEDBY", objBO.UpdatedBy);

            if (!IsInsert)
            {
                cmd.Parameters.AddWithValue("@vKeywordID", objBO.KeywordID);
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

    public void DeleteEmployerKeyword(String KeywordID)
    {
        OleDbCommand cmd = null;
        string sql = "";

        try
        {
            sql = "DELETE FROM PAYER_CORP_KEYWORD WHERE KeywordID=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vKeywordID", KeywordID);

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
            if (cmd != null) cmd.Dispose();
        }
    }

    public DataTable GetEmployerKeywordByCorpID(String CorpID)
    {
        DataTable dt = null;
        OleDbDataAdapter da = null;
        OleDbCommand cmd = null;

        try
        {
            dt = new DataTable();
            string selectQry = "SELECT  KeywordID,Keyword FROM PAYER_CORP_KEYWORD WHERE CORP = ? ORDER BY Keyword";
            cmd = new OleDbCommand(selectQry, conn);
            cmd.Parameters.AddWithValue("@vCORP", CorpID);
            da = new OleDbDataAdapter(cmd);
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

            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }

        return dt;
    }

    public String GetKeywordName(String KeywordID)
    {
        String Keyword = "";
        OleDbCommand Cmd = null;
        OleDbDataReader Odr = null;

        try
        {
            string query = "SELECT Keyword FROM PAYER_CORP_KEYWORD WHERE KeywordID = ?";
            Cmd = new OleDbCommand(query, conn);
            Cmd.Parameters.AddWithValue("@vKeywordID", KeywordID);
            conn.Open();
            Odr = Cmd.ExecuteReader();

            if (Odr.Read())
            {
                Keyword = (Odr["Keyword"] == DBNull.Value ? "" : Odr["Keyword"].ToString());
            }
        }
        finally
        {
            if (Cmd != null) Cmd.Dispose();
            if (Odr != null) Odr.Dispose();

            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return Keyword;
    }

   

    public String GetKeywordID(String KeywordName, String CorpID)
    {
        String KeywordID = "";
        OleDbCommand Cmd = null;
        OleDbDataReader Odr = null;

        try
        {
            string query = "SELECT KeywordID FROM PAYER_CORP_KEYWORD WHERE Keyword = ? AND CORP = ?";
            Cmd = new OleDbCommand(query, conn);
            Cmd.Parameters.AddWithValue("@vKeyword", KeywordName);
            Cmd.Parameters.AddWithValue("@vCORP", CorpID);
            conn.Open();
            Odr = Cmd.ExecuteReader();

            if (Odr.Read())
            {
                KeywordID = (Odr["KeywordID"] == DBNull.Value ? "" : Odr["KeywordID"].ToString());
            }
        }
        finally
        {
            if (Cmd != null) Cmd.Dispose();
            if (Odr != null) Odr.Dispose();

            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return KeywordID;
    }

    public bool ValidateCorpName(String CorpName)
    {
        bool CorpNameExist = false;
        OleDbCommand Cmd = null;
        OleDbDataReader Odr = null;

        try
        {
            String query = "SELECT INSCOMPCODE FROM MASTERINSURANCECOMPANY WHERE INSCOMPNAME = ?";
            Cmd = new OleDbCommand(query, conn);
            Cmd.Parameters.AddWithValue("@vINSCOMPNAME", CorpName);
            conn.Open();
            Odr = Cmd.ExecuteReader();

            if (Odr.Read())
            {
                CorpNameExist = true;
            }
        }
        finally
        {
            if (Cmd != null) Cmd.Dispose();
            if (Odr != null) Odr.Dispose();

            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return CorpNameExist;
    }

#region check keyword method
     public bool CheckAffKeywordName(String KeywordName, String CorpID)
    {
        bool KeywordExist = false;
        OleDbCommand Cmd = null;
        OleDbDataReader Odr = null;

        try
        {
            String query = "SELECT Keyword FROM PAYER_CORP_KEYWORD WHERE Keyword = ? AND CORP = ?";
            Cmd = new OleDbCommand(query, conn);
            Cmd.Parameters.AddWithValue("@vKeywordName", KeywordName);
            Cmd.Parameters.AddWithValue("@vCorp", CorpID);
            conn.Open();
            Odr = Cmd.ExecuteReader();

            if (Odr.Read())
            {
                KeywordExist = true;
            }
        }
        finally
        {
            if (Cmd != null) Cmd.Dispose();
            if (Odr != null) Odr.Dispose();

            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return KeywordExist;
    }
    
#endregion
}
