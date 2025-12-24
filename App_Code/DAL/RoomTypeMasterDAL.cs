using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Data.OleDb;

/// <summary>
/// Summary description for RoomTypeMasterDAL
/// </summary>
public class RoomTypeMasterDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public RoomTypeMasterDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    public void SaveRoomType(RoomTypeMaster room)
    {
        string sql = "INSERT INTO ROOMTYPEMASTER(ENTITYCODE,ROOMTYPE,ENTRYBY,ENTRYDT) VALUES(?,?,?,sysdatetime())";
        OleDbCommand cmd = new OleDbCommand(sql, conn);
        cmd.Parameters.AddWithValue("@vEntityCode", room.EntityCode);
        cmd.Parameters.AddWithValue("@vRoomType", room.RoomType);
        cmd.Parameters.AddWithValue("@vEntryBy", room.EntryBy);
        try
        {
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
            if (cmd != null) { cmd.Dispose(); }
        }
    }

    public void DeleteRoom(RoomTypeMaster room)
    {
        string sql = "DELETE FROM ROOMTYPEMASTER WHERE ROOMTYPE=? and ENTITYCODE=?";
        OleDbCommand cmd = new OleDbCommand(sql, conn);
        cmd.Parameters.AddWithValue("@vRoomType", room.RoomType);
        cmd.Parameters.AddWithValue("@vEntityCode", room.EntityCode);
        try
        {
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
            if (cmd != null) { cmd.Dispose(); }
        }
    }

    public DataTable CreateRoomTypeMasterCache(string EntityCode)
    {
        OleDbDataAdapter da = null;
        OleDbCommand cmd = null;
        DataTable dt = null;
        try
        {
            string selectQry = "SELECT a.ROOMTYPE,b.ENTITYNAME FROM ROOMTYPEMASTER a,HSENTITY_VIEW b WHERE a.ENTITYCODE=b.ENTITYCODE and a.ENTITYCODE=? ORDER BY ROOMTYPE";
            cmd = new OleDbCommand(selectQry, conn);
            cmd.Parameters.AddWithValue("@vENTITYCODE", EntityCode);
            da = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);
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
        return dt;
    }
    #endregion
}
