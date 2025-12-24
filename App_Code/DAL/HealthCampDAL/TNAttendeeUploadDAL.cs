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
/// Summary description for TNAttendeeUploadDAL
/// </summary>
public class TNAttendeeUploadDAL
{
   #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
	public TNAttendeeUploadDAL()
	{
		//
		// TODO: Add constructor logic here
		//
	} 
     #endregion

    #region PUBLIC METHODS
    public void InsertAttendeeBulkInfo(int totalAttendees, int totalAttendeesRef, int totalAttendeesNonRef, string ExcelFilename,string refno,string userid)
    {
        OleDbCommand cmd = null;
        string sql = "";
        int hid=0;
        try
        {
            hid = ChkMaxHid(refno);
            sql = "UPDATE HC_SCHEDULE SET TOTOALATTENDESS=?,TOTOALATTENDESSREF=?,TOTOALATTENDESSNONREF=?,ATTENDEEUPLOADEXCEL=?,ATTENDEEUPLOADBY=?,ATTENDEEUPLOADTIME=SYSDATETIME() WHERE REFNO=? AND HID=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@TOTOALATTENDESS", totalAttendees);
            cmd.Parameters.AddWithValue("@TOTOALATTENDESSREF", totalAttendeesRef);
            cmd.Parameters.AddWithValue("@TOTOALATTENDESSNONREF", totalAttendeesNonRef);
            cmd.Parameters.AddWithValue("@ATTENDEEUPLOADEXCEL", ExcelFilename);
            cmd.Parameters.AddWithValue("@ATTENDEEUPLOADEXCEL", userid);
            cmd.Parameters.AddWithValue("@REFNO", refno);
            cmd.Parameters.AddWithValue("@HID", hid);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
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

    public int ChkMaxHid(string refno)
    {
        OleDbCommand cmd = null;
        int hid = 0;
        try
        {

            string Qry = "SELECT max(HID) HID FROM HC_SCHEDULE WHERE REFNO=?";
            cmd = new OleDbCommand(Qry, conn);
            cmd.Parameters.AddWithValue("@refno", refno);
            conn.Open();
            hid = Convert.ToInt16(cmd.ExecuteScalar());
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
        return hid;
    }

    public DataTable LoadAttendeeDetails(string refno)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        int hid = 0;
        DataTable dt=new DataTable();
        try
        {
            hid = ChkMaxHid(refno);
            string Qry = "SELECT TOTOALATTENDESS,TOTOALATTENDESSREF,TOTOALATTENDESSNONREF,ATTENDEEUPLOADEXCEL,ATTENDEEUPLOADBY,convert(varchar(10), ATTENDEEUPLOADTIME,103)+' '+RIGHT(convert(varchar,ATTENDEEUPLOADTIME,100),7) ATTENDEEUPLOADTIME FROM HC_SCHEDULE WHERE REFNO=? and HID=?";
            cmd = new OleDbCommand(Qry, conn);
            cmd.Parameters.AddWithValue("@refno", refno);
            cmd.Parameters.AddWithValue("@HID", hid);
            da = new OleDbDataAdapter(cmd);
            da.Fill(dt);
          
        }
        catch (Exception Ex)
        {
            throw Ex;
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
    #endregion
}
