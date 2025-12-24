/*'**************************************************************************************************
'   File Name			: EmployeeGradeMasterDAL.cs
'   Author Name		    :   
'   Date of creation	: 21/04/2011
'   Summary				: Data Acess Layer For Employee Grade Master
'   Revision History
'   Date                Changed By              Summary
'--------------------------------------------------------------------------
'   [date changed]      [name]           		[summary of change made. You can place the 
'															Issue number if change is made against any
'															Issue else place a summary of change made.]
 *13/05/2011          Rekha Singh                   Created
' **************************************************************************************************/

using System;
using System.Data;
using System.Data.OleDb;
using System.Configuration;

public class EmployeeGradeMasterDAL
{
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);

    public EmployeeGradeMasterDAL()
    {

    }

    public DataTable GetEmployeeGrade()
    {
        DataTable dt = null;
        OleDbDataAdapter da = null;
        OleDbCommand cmd = null;

        try
        {
            dt = new DataTable();
            string selectQry = "SELECT  GRADEID,A.CORP, INSCOMPNAME CORPNAME,GRADE,UPDATEDBY,TO_CHAR(UPDATETIME,'dd/MM/yyyy HH12:MI:SS AM')UPDATETIME  FROM PAYER_GRADE_MST A LEFT OUTER JOIN MASTERINSURANCECOMPANY B ON A.CORP = B.INSCOMPCODE ORDER BY LOWER(CORPNAME)";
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

    public void InsertUpdateEmployeeGrade(EmployeeGradeMasterBO objBO, bool IsInsert)
    {
        string sql = string.Empty;
        OleDbCommand cmd = null;

        try
        {
            if (IsInsert)
            {
                sql = "INSERT INTO PAYER_GRADE_MST(GRADEID,CORP,GRADE,UPDATEDBY,UPDATETIME) VALUES(SEQ_PAYERPOLICY.NEXTVAL,?,?,?,SYSDATE)";
            }
            else
            {
                sql = "UPDATE PAYER_GRADE_MST SET CORP=?,GRADE=?,UPDATEDBY=?,UPDATETIME=sysdate  WHERE GRADEID=? ";
            }

            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vCORP", objBO.Corp);
            cmd.Parameters.AddWithValue("@vGRADE", objBO.Grade);
            cmd.Parameters.AddWithValue("@vUPDATEDBY", objBO.UpdatedBy);

            if (!IsInsert)
            {
                cmd.Parameters.AddWithValue("@vGRADEID", objBO.GradeID);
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

    public void DeleteEmployeeGrade(String GradeID)
    {
        OleDbCommand cmd = null;
        string sql = "";

        try
        {
            sql = "DELETE FROM PAYER_GRADE_MST WHERE GRADEID=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vGRADEID", GradeID);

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

    public DataTable GetEmployeeGradeByCorpID(String CorpID)
    {
        DataTable dt = null;
        OleDbDataAdapter da = null;
        OleDbCommand cmd = null;

        try
        {
            dt = new DataTable();
            string selectQry = "SELECT  GRADEID,GRADE FROM PAYER_GRADE_MST WHERE CORP = ? ORDER BY GRADE";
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

    public String GetGradeName(String GradeID)
    {
        String Grade = "";
        OleDbCommand Cmd = null;
        OleDbDataReader Odr = null;

        try
        {
            string query = "SELECT GRADE FROM PAYER_GRADE_MST WHERE GRADEID = ?";
            Cmd = new OleDbCommand(query, conn);
            Cmd.Parameters.AddWithValue("@vGRADEID", GradeID);
            conn.Open();
            Odr = Cmd.ExecuteReader();

            if (Odr.Read())
            {
                Grade = (Odr["GRADE"] == DBNull.Value ? "" : Odr["GRADE"].ToString());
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
        return Grade;
    }

    

    public String GetGradeID(String GradeName, String CorpID)
    {
        String GradeID = "";
        OleDbCommand Cmd = null;
        OleDbDataReader Odr = null;

        try
        {
            string query = "SELECT GRADEID FROM PAYER_GRADE_MST WHERE GRADE = ? AND CORP = ?";
            Cmd = new OleDbCommand(query, conn);
            Cmd.Parameters.AddWithValue("@vGRADE", GradeName);
            Cmd.Parameters.AddWithValue("@vCORP", CorpID);
            conn.Open();
            Odr = Cmd.ExecuteReader();

            if (Odr.Read())
            {
                GradeID = (Odr["GRADEID"] == DBNull.Value ? "" : Odr["GRADEID"].ToString());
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
        return GradeID;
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

    #region check Grade method
    public bool CheckAffGradeName(String GradeName, String Corp)
    {
        bool GradeExist = false;
        OleDbCommand Cmd = null;
        OleDbDataReader Odr = null;

        try
        {
            String query = "SELECT GRADE FROM PAYER_GRADE_MST WHERE GRADE = ? AND CORP = ?";
            Cmd = new OleDbCommand(query, conn);
            Cmd.Parameters.AddWithValue("@vGradeName", GradeName);
            Cmd.Parameters.AddWithValue("@vCorp", Corp);
            conn.Open();
            Odr = Cmd.ExecuteReader();

            if (Odr.Read())
            {
                GradeExist = true;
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
        return GradeExist;
    }
    #endregion

   
   }