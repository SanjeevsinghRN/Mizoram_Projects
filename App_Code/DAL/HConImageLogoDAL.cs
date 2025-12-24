using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;

/// <summary>
/// Summary description for hConImageLogoDAL
/// </summary>
public class HConImageLogoDAL
{
    #region private fields
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region Constructor
    public HConImageLogoDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PublicMethods
    public DataTable EntityLogoLocation()
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Da = null;
        DataTable Dt = null;
        string sql = "";
        bool flag = true;

        try
        {
            Dt = new DataTable();
            sql = " SELECT a.entityname,a.entitycode,b.LOGO,a.entitytype,b.STYLESHEET,b.INNERBAN FROM HSENTITY_VIEW a LEFT OUTER JOIN ENTITY_LOGO b ON a.ENTITYCODE=b.ENTITYCODE ";
            cmd = new OleDbCommand(sql, conn);
            Da = new OleDbDataAdapter(cmd);
            Da.Fill(Dt);     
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
            if(Da != null) Da.Dispose();
            if (cmd != null) cmd.Dispose();
        }
        return Dt;
    }

    public void InsertImageLogoDetails(HconImageBO HIBO, string status)
    {
        OleDbCommand Cmd = null;
        string sql = "";
        try
        {
            if (status == "Update")
            {
                sql = "UPDATE ENTITY_LOGO SET LOGO=?,STYLESHEET=?,INNERBAN=? WHERE ENTITYCODE=? AND ENTITYTYPE=?";
            }
            else if (status == "Insert")
            {
                sql = "INSERT INTO ENTITY_LOGO(LOGO,STYLESHEET,INNERBAN,ENTITYCODE,ENTITYTYPE) VALUES(?,?,?,?,?)";
            }
            Cmd = new OleDbCommand(sql, conn);
            Cmd.Parameters.AddWithValue("@vLOGO", HIBO.LOGO);
            Cmd.Parameters.AddWithValue("@vSTYLESHEET", HIBO.STYLESHEET);
            Cmd.Parameters.AddWithValue("@vINNERBAN", HIBO.INNERBAN);
            Cmd.Parameters.AddWithValue("@vENTITYCODE", HIBO.ENTITYCODE);
            Cmd.Parameters.AddWithValue("@vENTITYTYPE", HIBO.ENTITYTYPE);
            conn.Open();
            Cmd.ExecuteNonQuery();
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
            if (Cmd != null)
            {
                Cmd.Dispose();
            }
        }
    }

    public DataTable SelectEntityLogo(string entitycode)
    {
        OleDbCommand Cmd = null;
        OleDbDataAdapter Da = null;
        DataTable Dt = null;
        try
        {
            string sql = "SELECT LOGO FROM ENTITY_LOGO where ENTITYCODE=?";
            Cmd = new OleDbCommand(sql, conn);
            Cmd.Parameters.AddWithValue("@vENTITYCODE", entitycode);
            Da = new OleDbDataAdapter(Cmd);
            Da.Fill(Dt);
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
            if (Cmd != null)
            {
                Cmd.Dispose();
            }
            if (Da != null)
            {
                Da.Dispose();
            }
        }
        return Dt;
    }
    #endregion

}
