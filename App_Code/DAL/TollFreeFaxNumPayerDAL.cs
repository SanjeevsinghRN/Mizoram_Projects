using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Data.OleDb;

/// <summary>
/// Summary description for TollFreeFaxNumPayerDAL
/// </summary>
public class TollFreeFaxNumPayerDAL
{
    OleDbCommand cmd = null;
    OleDbDataAdapter da = null;
    OleDbDataReader Odr = null;
    DataTable dt = null;
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
	public TollFreeFaxNumPayerDAL()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    public void InsertUpdatePayerFaxInfo(TollFreeFaxNumPayerBO objBO, bool IsInsert)
    {
        //objBO = new TollFreeFaxNumPayerBO();
        string sql = string.Empty;
        
        try
        {
            if (IsInsert)
            {
                sql = "INSERT INTO PAYER_TOLLFREEFAX_INFO(TOLLFREEFAXNO,TELNO,PREAUTHEMAILID,UPDATEDBY,UPDATEDON,PAYERCODE,ZONE1) VALUES(?,?,?,?,SYSDATE,?,?)";
            }
            else
            {
                sql = "UPDATE PAYER_TOLLFREEFAX_INFO SET TOLLFREEFAXNO=?,TELNO=?,PREAUTHEMAILID=?,UPDATEDBY=?,UPDATEDON=SYSDATE  WHERE PAYERCODE=? AND ZONE1=? ";
            }

            cmd = new OleDbCommand(sql, conn);
         
            cmd.Parameters.AddWithValue("@vTOLLFREEFAXNO", objBO.TOLLFREEFAXNO);
            cmd.Parameters.AddWithValue("@vTELNO", objBO.TELNO);
            cmd.Parameters.AddWithValue("@vPREAUTHEMAILID", objBO.PREAUTHEMAILID);
            cmd.Parameters.AddWithValue("@vUPDATEDBY", objBO.UPDATEDBY);
            cmd.Parameters.AddWithValue("@vPAYERCODE", objBO.PAYERCODE);
            cmd.Parameters.AddWithValue("@vZONE1", objBO.ZONE1);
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
    #region check method
    public bool CheckPayerZone(string PAYERCODE, string ZONE1)
    {
        bool IsExist = false;
        try
        {
            String query = "SELECT PAYERCODE,ZONE1 FROM PAYER_TOLLFREEFAX_INFO WHERE PAYERCODE = ? AND ZONE1 = ?";
            cmd = new OleDbCommand(query, conn);
            cmd.Parameters.AddWithValue("@vPAYERCODE", PAYERCODE);
            cmd.Parameters.AddWithValue("@vZONE1", ZONE1);
            conn.Open();
            Odr = cmd.ExecuteReader();

            if (Odr.Read())
            {
                IsExist = true;
                
            }
            return IsExist;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (Odr != null) Odr.Dispose();

            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return IsExist;
    }
    #endregion
    public DataTable GetPayerZoneTable()
    {
        DataTable dt=null;
        OleDbDataAdapter da = null;
        OleDbCommand cmd = null;

        try
        {
            dt = new DataTable();
            string sql = "SELECT M.TPANAME,P.ZONE1,P.PAYERCODE,P.TOLLFREEFAXNO,P.TELNO,P.PREAUTHEMAILID,P.UPDATEDBY,P.UPDATEDON FROM PAYER_TOLLFREEFAX_INFO P,MASTERTPA M WHERE M.TPACODE=P.PAYERCODE ORDER BY P.UPDATEDON DESC";
            cmd = new OleDbCommand(sql, conn);
            da = new OleDbDataAdapter(cmd);
            da.Fill(dt);
            //return dt;
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (da != null) da.Dispose();
            if (dt != null) dt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }

        return dt;
    }
   

}
