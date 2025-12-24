using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;
using System.Globalization;
using System.Collections;

/// <summary>
/// Summary description for BoardDAL
/// </summary>
public class BoardDAL
{
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);

	public BoardDAL()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    public DataTable GetAllBoard()
    {
        DataTable BoardDt = new DataTable();
        OleDbDataAdapter adpt = null;
        try
        {
            string selectQuery = "Select BOARDID, BOARDNAME, BOARDNAMELOCAL From TBLBOARD ";
            adpt = new OleDbDataAdapter(selectQuery, conn);
            adpt.Fill(BoardDt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }

        return BoardDt;
    }
}
