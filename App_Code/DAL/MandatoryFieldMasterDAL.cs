/*'**************************************************************************************************
'   File Name			: MandatoryFieldMasterDAL.cs
'   Author Name		    :   
'   Date of creation	: 
'   Summary				: 
'   Revision History
'   Date                Changed By              Summary
'-----------------------------------------------------------------------------------------------------
'   [date changed]      [name]           		[summary of change made. You can place the 
'												Issue number if change is made against any
'												Issue else place a summary of change made.]OleDbCommand


 *  21-12-15           Raja                      Modifed for  oracle12c and string null check

' *****************************************************************************************************/
using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;
using System.Data.SqlClient;


/// <summary>
/// Summary description for MandatoryFieldMasterDAL
/// </summary>
public class MandatoryFieldMasterDAL
{
    #region Event Field
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConn2"].ConnectionString);

    #endregion

    public MandatoryFieldMasterDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    //public DataTable FillGrid(string webformid,string entitycode)
    //{
    //    DataTable dt = null;
    //    OleDbCommand cmd = null;
    //    OleDbDataAdapter adpt = null;
    //    string qry = "";
    //    try
    //    {
    //        qry = @"SELECT A.CONTROLID,A.WEBCONTROLID,A.CONTROLTYPE,A.FORMID,B.ISMANDATORY,B.MESSAGE FROM MASTER_WEBCONTROL A LEFT OUTER JOIN 
    //                MANDATORYFIELDMASTER B ON A.CONTROLID=B.CONTROLID 
    //                AND B.ENTITYCODE=:ENTITYCODE WHERE A.FORMID =:FORMID AND A.CONTROLTYPE IN ('Input-HTML','Input-NET','Dropdown-HTML','Dropdown-NET','TextArea-HTML')
    //                ";//oracle 12c
    //        cmd = new OleDbCommand(qry, conn);
    //        cmd.Parameters.Add("@ENTITYCODE", entitycode);
    //        cmd.Parameters.Add("@FORMID", webformid);
    //        adpt = new OleDbDataAdapter(cmd);
    //        dt = new DataTable();
    //        adpt.Fill(dt);
    //    }
    //    catch (Exception ex)
    //    {
    //        throw ex;
    //    }
    //    finally
    //    {
    //        if (adpt != null) {adpt.Dispose();}
    //        if (cmd != null) {cmd.Dispose();}
    //        if (conn.State == ConnectionState.Open) { conn.Close(); }
    //    }
    //    return dt;
    //}

    public DataTable FillGrid(string webformid, string entitycode)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        string qry = "";
        try
        {
            qry = @"SELECT A.CONTROLID, A.WEBCONTROLID, A.CONTROLTYPE, A.FORMID, 
                       B.ISMANDATORY, B.MESSAGE 
                FROM MASTER_WEBCONTROL A 
                LEFT OUTER JOIN MANDATORYFIELDMASTER B 
                ON A.CONTROLID = B.CONTROLID 
                AND B.ENTITYCODE = ? 
                WHERE A.FORMID = ? 
                AND A.CONTROLTYPE IN ('Input-HTML', 'Input-NET', 'Dropdown-HTML', 'Dropdown-NET', 'TextArea-HTML')";

            cmd = new OleDbCommand(qry, conn);

            // Add parameters in the order they appear in the query
            cmd.Parameters.AddWithValue("ENTITYCODE", entitycode);
            cmd.Parameters.AddWithValue("FORMID", webformid);

            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex; // Consider using a more specific exception handling
        }
        finally
        {
            if (adpt != null) { adpt.Dispose(); }
            if (cmd != null) { cmd.Dispose(); }
            if (conn.State == ConnectionState.Open) { conn.Close(); }
        }
        return dt;
    }


    public bool isStatPresent(string controlid, string entitycode)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataReader odr = null;
        string qry = "";
        bool flag = false;
        try
        {
            qry = @"SELECT * FROM MANDATORYFIELDMASTER WHERE CONTROLID=? AND ENTITYCODE=?";//oracle 12c
            cmd = new OleDbCommand(qry, conn);
            cmd.Parameters.AddWithValue("@CONTROLID", controlid);
            cmd.Parameters.AddWithValue("@ENTITYCODE", entitycode);
            conn.Open();
            odr = cmd.ExecuteReader();
            if (odr.Read())
            {
                flag = true;
            }
            odr.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {         
            if (cmd != null) { cmd.Dispose(); }
            if (conn.State == ConnectionState.Open) { conn.Close(); }
        }
        return flag;
    }

    public void InsertUpdateMandatoryField(string controlid, string entitycode, string stat, string errormsg, string userid, string flag)
    {
        OleDbCommand cmd = null;
        string qry = "";
        try
        {
            if (flag.Equals("update", StringComparison.OrdinalIgnoreCase))
            {
                qry = @"UPDATE MANDATORYFIELDMASTER 
                    SET ISMANDATORY=?, MESSAGE=?, UPDATEDBY=?, UPDATETIME=SYSDATE 
                    WHERE CONTROLID=? AND ENTITYCODE=?";
            }
            else
            {
                qry = @"INSERT INTO MANDATORYFIELDMASTER(CONTROLID, ENTITYCODE, ISMANDATORY, MESSAGE, UPDATEDBY, UPDATETIME) 
                    VALUES(?, ?, ?, ?, ?, SYSDATE)";
            }

            cmd = new OleDbCommand(qry, conn);

            if (flag.Equals("update", StringComparison.OrdinalIgnoreCase))
            {
                cmd.Parameters.AddWithValue("ISMANDATORY", stat);
                cmd.Parameters.AddWithValue("MESSAGE", errormsg);
                cmd.Parameters.AddWithValue("UPDATEDBY", userid);
                cmd.Parameters.AddWithValue("CONTROLID", controlid);
                cmd.Parameters.AddWithValue("ENTITYCODE", entitycode);
            }
            else
            {
                cmd.Parameters.AddWithValue("CONTROLID", controlid);
                cmd.Parameters.AddWithValue("ENTITYCODE", entitycode);
                cmd.Parameters.AddWithValue("ISMANDATORY", stat);
                cmd.Parameters.AddWithValue("MESSAGE", errormsg);
                cmd.Parameters.AddWithValue("UPDATEDBY", userid);
            }

            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex; // Consider using more specific exception handling
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (conn.State == ConnectionState.Open) { conn.Close(); }
        }
    }

}
