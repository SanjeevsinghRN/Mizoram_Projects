using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;

/// <summary>
/// Summary description for PayerBankAccountHCDAL
/// </summary>
/// 
public class PayerBankAccountHCDAL
{
    #region private fields
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion
    
    #region Constructor
    public PayerBankAccountHCDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PublicMethods
    public void InsertPayerAccDetails(PayerBankAccountBO BankBO, string status)
    {
        OleDbCommand Cmd = null;
        string sql = "";
        try
        {
            if (status.ToLower() == "insert")
            {
                sql = "INSERT INTO HC_PAYER_BANK(BANKCODE,IFSCCODE,ACCTYPE,ACCNO,BENEFICIARY,BANKMGR,MGRPHONE,MGREMAIL,FMPHONE,FMEMAIL,FMEMAIL1,FMEMAIL2,FMEMAIL3,FMEMAIL4,PAYERCODE) VALUES(?,?,?,?,?,?,?,?,?,?,?,?,?,?,?)";
            }
            else if (status.ToLower() == "update")
            {
                sql = "UPDATE HC_PAYER_BANK SET BANKCODE=?,IFSCCODE=?,ACCTYPE=?,ACCNO=?,BENEFICIARY=?,BANKMGR=?,MGRPHONE=?,MGREMAIL=?,FMPHONE=?,FMEMAIL=?,FMEMAIL1=?,FMEMAIL2=?,FMEMAIL3=?,FMEMAIL4=? WHERE PAYERCODE=?";
            }
            Cmd = new OleDbCommand(sql, conn);
            Cmd.Parameters.AddWithValue("@vBANKCODE", BankBO.Bankcode);
            Cmd.Parameters.AddWithValue("@vIFSCCODE", BankBO.Ifsccode);
            Cmd.Parameters.AddWithValue("@vACCTYPE", BankBO.Acctype);
            Cmd.Parameters.AddWithValue("@vACCNO", BankBO.Accno);
            Cmd.Parameters.AddWithValue("@vBENEFICIARY", BankBO.Beneficiary);
            Cmd.Parameters.AddWithValue("@vBANKMGR", BankBO.Bankmgr);
            Cmd.Parameters.AddWithValue("@vMGRPHONE", BankBO.Mgrphone);
            Cmd.Parameters.AddWithValue("@vMGREMAIL", BankBO.Mgremail);
            Cmd.Parameters.AddWithValue("@vFMPHONE", BankBO.Fmphone);
            Cmd.Parameters.AddWithValue("@vFMEMAIL", BankBO.Fmemail);
            Cmd.Parameters.AddWithValue("@vFMEMAIL1", BankBO.Fmemail1);
            Cmd.Parameters.AddWithValue("@vFMEMAIL2", BankBO.Fmemail2);
            Cmd.Parameters.AddWithValue("@vFMEMAIL3", BankBO.Fmemail3);
            Cmd.Parameters.AddWithValue("@vFMEMAIL4", BankBO.Fmemail4);
            Cmd.Parameters.AddWithValue("@vPAYERCODE", BankBO.Payercode);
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

    public void InsertPayerAccDetails2(PayerBankAccountBO BankBO, string status)
    {
        OleDbCommand Cmd = null;
        string sql = "";
        try
        {
            if (status.ToLower() == "insert")
            {
                sql = "INSERT INTO HC_PAYER_BANK(BANKCODE2,IFSCCODE2,ACCTYPE2,ACCNO2,BENEFICIARY2,BANKMGR2,MGRPHONE2,MGREMAIL2,FM2PHONE2,FM2EMAIL2) VALUES(?,?,?,?,?,?,?,?,?,?)";
            }
            else if (status.ToLower() == "update")
            {
                sql = "UPDATE HC_PAYER_BANK SET BANKCODE2=?,IFSCCODE2=?,ACCTYPE2=?,ACCNO2=?,BENEFICIARY2=?,BANKMGR2=?,MGRPHONE2=?,MGREMAIL2=?,FM2PHONE2=?,FM2EMAIL2=? WHERE PAYERCODE=?";
            }
            Cmd = new OleDbCommand(sql, conn);
            Cmd.Parameters.AddWithValue("@vBANKCODE", BankBO.Bankcode2);
            Cmd.Parameters.AddWithValue("@vIFSCCODE", BankBO.Ifsccode2);
            Cmd.Parameters.AddWithValue("@vACCTYPE", BankBO.Acctype2);
            Cmd.Parameters.AddWithValue("@vACCNO", BankBO.Accno2);
            Cmd.Parameters.AddWithValue("@vBENEFICIARY", BankBO.Beneficiary2);
            Cmd.Parameters.AddWithValue("@vBANKMGR", BankBO.Bankmgr2);
            Cmd.Parameters.AddWithValue("@vMGRPHONE", BankBO.Mgrphone);
            Cmd.Parameters.AddWithValue("@vMGREMAIL", BankBO.Mgremail2);
            Cmd.Parameters.AddWithValue("@vFMPHONE", BankBO.Fm2phone2);
            Cmd.Parameters.AddWithValue("@vFM2EMAIL2", BankBO.Fm2email2);
            Cmd.Parameters.AddWithValue("@vPAYERCODE", BankBO.Payercode);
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

    public void InsertPayerAccDetails3(PayerBankAccountBO BankBO, string status)
    {
        OleDbCommand Cmd = null;
        string sql = "";
        try
        {
            if (status.ToLower() == "insert")
            {
                sql = "INSERT INTO HC_PAYER_BANK(BANKCODE3,IFSCCODE3,ACCTYPE3,ACCNO3,BENEFICIARY3,BANKMGR3,MGRPHONE3,MGREMAIL3, FM3PHONE3,FM3EMAIL3) VALUES(?,?,?,?,?,?,?,?,?,?)";
            }
            else if (status.ToLower() == "update")
            {
                sql = "UPDATE HC_PAYER_BANK SET BANKCODE3=?,IFSCCODE3=?,ACCTYPE3=?,ACCNO3=?,BENEFICIARY3=?,BANKMGR3=?,MGRPHONE3=?,MGREMAIL3=?,FM3PHONE3=?,FM3EMAIL3=? WHERE PAYERCODE=?";
            }
            Cmd = new OleDbCommand(sql, conn);
            Cmd.Parameters.AddWithValue("@vBANKCODE", BankBO.Bankcode3);
            Cmd.Parameters.AddWithValue("@vIFSCCODE", BankBO.Ifsccode3);
            Cmd.Parameters.AddWithValue("@vACCTYPE", BankBO.Acctype3);
            Cmd.Parameters.AddWithValue("@vACCNO", BankBO.Accno3);
            Cmd.Parameters.AddWithValue("@vBENEFICIARY", BankBO.Beneficiary3);
            Cmd.Parameters.AddWithValue("@vBANKMGR", BankBO.Bankmgr3);
            Cmd.Parameters.AddWithValue("@vMGRPHONE", BankBO.Mgrphone);
            Cmd.Parameters.AddWithValue("@vMGREMAIL", BankBO.Mgremail3);
            Cmd.Parameters.AddWithValue("@vFMPHONE", BankBO.Fm3phone3);
            Cmd.Parameters.AddWithValue("@vFMEMAIL", BankBO.Fm3email3);
            Cmd.Parameters.AddWithValue("@vPAYERCODE", BankBO.Payercode);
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

    public void InsertPayerAccDetails4(PayerBankAccountBO BankBO, string status)
    {
        OleDbCommand Cmd = null;
        string sql = "";
        try
        {
            if (status.ToLower() == "insert")
            {
                sql = "INSERT INTO HC_PAYER_BANK(BANKCODE4,IFSCCODE4,ACCTYPE4,ACCNO4,BENEFICIARY4,BANKMGR4,MGRPHONE4,MGREMAIL4,FM4PHONE4,FM4EMAIL4) VALUES(?,?,?,?,?,?,?,?,?,?)";
            }
            else if (status.ToLower() == "update")
            {
                sql = "UPDATE HC_PAYER_BANK SET BANKCODE4=?,IFSCCODE4=?,ACCTYPE4=?,ACCNO4=?,BENEFICIARY4=?,BANKMGR4=?,MGRPHONE4=?,MGREMAIL4=?,FM4PHONE4=?,FM4EMAIL4=? WHERE PAYERCODE=?";
            }
            Cmd = new OleDbCommand(sql, conn);
            Cmd.Parameters.AddWithValue("@vBANKCODE", BankBO.Bankcode4);
            Cmd.Parameters.AddWithValue("@vIFSCCODE", BankBO.Ifsccode4);
            Cmd.Parameters.AddWithValue("@vACCTYPE", BankBO.Acctype4);
            Cmd.Parameters.AddWithValue("@vACCNO", BankBO.Accno4);
            Cmd.Parameters.AddWithValue("@vBENEFICIARY", BankBO.Beneficiary4);
            Cmd.Parameters.AddWithValue("@vBANKMGR", BankBO.Bankmgr4);
            Cmd.Parameters.AddWithValue("@vMGRPHONE", BankBO.Mgrphone);
            Cmd.Parameters.AddWithValue("@vMGREMAIL", BankBO.Mgremail4);
            Cmd.Parameters.AddWithValue("@vFMPHONE", BankBO.Fm4phone4);
            Cmd.Parameters.AddWithValue("@vFMEMAIL", BankBO.Fm4email4);
            Cmd.Parameters.AddWithValue("@vPAYERCODE", BankBO.Payercode);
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

    public void InsertPayerAccDetails5(PayerBankAccountBO BankBO, string status)
    {
        OleDbCommand Cmd = null;
        string sql = "";
        try
        {
            if (status.ToLower() == "insert")
            {
                sql = "INSERT INTO HC_PAYER_BANK(BANKCODE5,IFSCCODE5,ACCTYPE5,ACCNO5,BENEFICIARY5,BANKMGR5,MGRPHONE5,MGREMAIL5,FM5PHONE5,FM5EMAIL5) VALUES(?,?,?,?,?,?,?,?,?,?)";
            }
            else if (status.ToLower() == "update")
            {
                sql = "UPDATE HC_PAYER_BANK SET BANKCODE5=?,IFSCCODE5=?,ACCTYPE5=?,ACCNO5=?,BENEFICIARY5=?,BANKMGR5=?,MGRPHONE5=?,MGREMAIL5=?,FM5PHONE5=?,FM5EMAIL5=? WHERE PAYERCODE=?";
            }
            Cmd = new OleDbCommand(sql, conn);
            Cmd.Parameters.AddWithValue("@vBANKCODE", BankBO.Bankcode5);
            Cmd.Parameters.AddWithValue("@vIFSCCODE", BankBO.Ifsccode5);
            Cmd.Parameters.AddWithValue("@vACCTYPE", BankBO.Acctype5);
            Cmd.Parameters.AddWithValue("@vACCNO", BankBO.Accno5);
            Cmd.Parameters.AddWithValue("@vBENEFICIARY", BankBO.Beneficiary5);
            Cmd.Parameters.AddWithValue("@vBANKMGR", BankBO.Bankmgr5);
            Cmd.Parameters.AddWithValue("@vMGRPHONE", BankBO.Mgrphone);
            Cmd.Parameters.AddWithValue("@vMGREMAIL", BankBO.Mgremail5);
            Cmd.Parameters.AddWithValue("@vFMPHONE", BankBO.Fm5phone5);
            Cmd.Parameters.AddWithValue("@vFMEMAIL", BankBO.Fm5email5);
            Cmd.Parameters.AddWithValue("@vPAYERCODE", BankBO.Payercode);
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

    public DataTable GetBankAccountDetails(string payerCode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Da = null;
        DataTable Dt = null;
        string sql = "";
        try
        {
            Dt = new DataTable();
            sql = "select * from HC_PAYER_BANK where PAYERCODE=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vPAYERCODE", payerCode);
            Da = new OleDbDataAdapter(cmd);
            Da.Fill(Dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }

        finally
        {
            if (Da != null) Da.Dispose();
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return Dt;
    }

    public DataTable SelectMemberBankInformation(string entitycode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        try
        {
            string query_main = "select sysdb.ssma_oracle.db_get_next_sequence_value(N'HSPRINT', N'dbo', N'SEQREF_No'),ACCNO,MGREMAIL,FMEMAIL,ENTITYNAME,FMEMAIL1,FMEMAIL2,FMEMAIL3,FMEMAIL4 from HC_PAYER_BANK a,MASTERBANK b where a.BANKCODE=b.ENTITYCODE AND PAYERCODE=?";
            cmd = new OleDbCommand(query_main, conn);
            cmd.Parameters.AddWithValue("vPAYERCODE", entitycode);
            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (adpt != null) adpt.Dispose();
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    #endregion
}
