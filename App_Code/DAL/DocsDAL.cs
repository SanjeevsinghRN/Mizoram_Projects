using System;
using System.Data;
using System.Data.OleDb;
using System.Configuration;


/// <summary>
/// Summary description for DocsDAL
/// </summary>
public class DocsDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

	public DocsDAL()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    public void uploadMedicalDocs(string filename, string fremarks, string memberid)
    {
        OleDbCommand UpdateCmd = null;
        try
        {
            string strQry = "Update PAYER_MEMBMEDICAL SET REPORTFILE=?,FILEREM=? WHERE MEMBERID=? ";
            UpdateCmd = new OleDbCommand(strQry, conn);
            UpdateCmd.Parameters.AddWithValue("@vREPORTFILE", filename);
            UpdateCmd.Parameters.AddWithValue("@vFILEREM", fremarks);
            UpdateCmd.Parameters.AddWithValue("@vmember", memberid);
            conn.Open();
            UpdateCmd.ExecuteNonQuery();

            strQry = "UPDATE PAYER_MEMBMEDICAL_HIST SET REPORTFILE=?,FILEREM=? WHERE MEMBERID=? AND HID=(SELECT MAX(HID) FROM PAYER_MEMBMEDICAL_HIST WHERE MEMBERID=? )";
            UpdateCmd = new OleDbCommand(strQry, conn);
            UpdateCmd.Parameters.AddWithValue("@vREPORTFILE", filename);
            UpdateCmd.Parameters.AddWithValue("@vFILEREM", fremarks);
            UpdateCmd.Parameters.AddWithValue("@vempid", memberid);
            UpdateCmd.Parameters.AddWithValue("@vempid1", memberid);
            UpdateCmd.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if(UpdateCmd != null) UpdateCmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }
}
