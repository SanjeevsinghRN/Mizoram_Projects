using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;

/// <summary>
/// Summary description for BankACDataPayerDAL
/// </summary>
/// 
public class PayerBankAccountDAL
{
    #region private fields
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region Constructor
    public PayerBankAccountDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PublicMethods
    public void InsertPayerAccDetails(PayerBankAccountBO BankBO, int h2hm, string status)
    {
        OleDbCommand Cmd = null;
        OleDbCommand Cmd1 = null;
        string sql = "";
        string Sql2 = "";
        DataTable dt = new DataTable();
        try
        {
            if (status == "insert" || status == "Insert")
            {
                sql = "INSERT INTO PAYER_BANK(BANKCODE,IFSCCODE,ACCTYPE,ACCNO,BENEFICIARY,BANKMGR,MGRPHONE,MGREMAIL,FMPHONE,FMEMAIL,FMEMAIL1,FMEMAIL2,FMEMAIL3,FMEMAIL4,IndPymtConf,h2hmapping,PAYERCODE) VALUES(?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?)";
                Sql2 = "INSERT INTO PAYER_BANK_EXTA_INFO(RECORDTYPE,DEBITACCOUNTRYCODE,DEBITACCITYCODE,PAYMENTCURRENCY,BANKACCOUNTNUMBER,ZONEGROUPID,BANKCODE,ENTITYCODE,ENTITYBANK_TABNO) VALUES(?,?,?,?,?,?,?,?,1)";
            }
            else if (status == "Update")
            {
                sql = "UPDATE PAYER_BANK SET BANKCODE=?,IFSCCODE=?,ACCTYPE=?,ACCNO=?,BENEFICIARY=?,BANKMGR=?,MGRPHONE=?,MGREMAIL=?,FMPHONE=?,FMEMAIL=?,FMEMAIL1=?,FMEMAIL2=?,FMEMAIL3=?,FMEMAIL4=?,IndPymtConf=?,h2hmapping=? WHERE PAYERCODE=?";
                if (Getzonvelidation(BankBO.Payercode, 1))
                {
                    dt = getbankandaccountcode(BankBO.Payercode, 1);
                    string strbank = "";
                    string StrAcc = "";
                    if (dt.Rows.Count > 0)
                    {
                        strbank = dt.Rows[0]["BANKCODE"].ToString();
                        StrAcc = dt.Rows[0]["BANKACCOUNTNUMBER"].ToString();
                    }
                    Sql2 = "UPDATE PAYER_BANK_EXTA_INFO SET RECORDTYPE=?,DEBITACCOUNTRYCODE=?,DEBITACCITYCODE=?,PAYMENTCURRENCY=? ,ZONEGROUPID=?,BANKACCOUNTNUMBER=?,BANKCODE=? WHERE BANKACCOUNTNUMBER= '" + StrAcc + "' AND BANKCODE= '" + strbank + "'  AND ENTITYCODE=?";
                }
                else
                {
                    Sql2 = "INSERT INTO PAYER_BANK_EXTA_INFO(RECORDTYPE,DEBITACCOUNTRYCODE,DEBITACCITYCODE,PAYMENTCURRENCY,ZONEGROUPID,BANKACCOUNTNUMBER,BANKCODE,ENTITYCODE,ENTITYBANK_TABNO) VALUES(?,?,?,?,?,?,?,?,1)";
                }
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
            Cmd.Parameters.AddWithValue("@vIndPymtConf", BankBO.IndPymtConf);
            Cmd.Parameters.AddWithValue("@vh2hm", h2hm);
            Cmd.Parameters.AddWithValue("@vPAYERCODE", BankBO.Payercode);

            Cmd1 = new OleDbCommand(Sql2, conn);
            Cmd1.Parameters.AddWithValue("@vRecordType", BankBO.RecordType);
            Cmd1.Parameters.AddWithValue("@vCountryCode", BankBO.CountryCode);
            Cmd1.Parameters.AddWithValue("@vCityCode", BankBO.CityCode);
            Cmd1.Parameters.AddWithValue("@vCurrency", BankBO.Currency);
            if (BankBO.FmZoneZroup.ToString().Length > 1)
            {
                Cmd1.Parameters.AddWithValue("@VZONEGROUPID", BankBO.FmZoneZroup);
            }
            else
            {
                Cmd1.Parameters.AddWithValue("@VZONEGROUPID", DBNull.Value);
            }
            Cmd1.Parameters.AddWithValue("@vaccountnumber", BankBO.Accno);
            Cmd1.Parameters.AddWithValue("@vbankcode", BankBO.Bankcode);
            Cmd1.Parameters.AddWithValue("@ventitycode", BankBO.Payercode);

            conn.Open();
            Cmd.ExecuteNonQuery();
            Cmd1.ExecuteNonQuery();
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
            if (Cmd1 != null)
            {
                Cmd1.Dispose();
            }
        }
    }

    public void InsertPayerAccDetails2(PayerBankAccountBO BankBO, int h2hm1, string status)
    {
        OleDbCommand Cmd = null;
        OleDbCommand Cmd1 = null;
        string sql = "";
        string Sql2 = "";
        DataTable dt = new DataTable();
        try
        {
            //if (status == "Insert")
            //{
            //    sql = "INSERT INTO PAYER_BANK(BANKCODE2,IFSCCODE2,ACCTYPE2,ACCNO2,BENEFICIARY2,BANKMGR2,MGRPHONE2,MGREMAIL2,FM2PHONE2,FM2EMAIL2) VALUES(?,?,?,?,?,?,?,?,?,?)";
            //}
            //else if (status == "Update")
            //{
            //    sql = "UPDATE PAYER_BANK SET BANKCODE2=?,IFSCCODE2=?,ACCTYPE2=?,ACCNO2=?,BENEFICIARY2=?,BANKMGR2=?,MGRPHONE2=?,MGREMAIL2=?,FM2PHONE2=?,FM2EMAIL2=? WHERE PAYERCODE=?";
            //}
            if (status == "insert" || status == "Insert")
            {
                sql = "INSERT INTO PAYER_BANK(BANKCODE2,IFSCCODE2,ACCTYPE2,ACCNO2,BENEFICIARY2,BANKMGR2,MGRPHONE2,MGREMAIL2,FM2PHONE2,FM2EMAIL2,FM2EMAIL22,FM2EMAIL23,FM2EMAIL24,FM2EMAIL25,h2hmapping1,PAYERCODE) VALUES(?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?)";
                Sql2 = "INSERT INTO PAYER_BANK_EXTA_INFO(RECORDTYPE,DEBITACCOUNTRYCODE,DEBITACCITYCODE,PAYMENTCURRENCY,BANKACCOUNTNUMBER,ZONEGROUPID,BANKCODE,ENTITYCODE,ENTITYBANK_TABNO) VALUES(?,?,?,?,?,?,?,?,2)";
            }
            else if (status == "Update")
            {
                sql = "UPDATE PAYER_BANK SET BANKCODE2=?,IFSCCODE2=?,ACCTYPE2=?,ACCNO2=?,BENEFICIARY2=?,BANKMGR2=?,MGRPHONE2=?,MGREMAIL2=?,FM2PHONE2=?,FM2EMAIL2=?,FM2EMAIL22=?,FM2EMAIL23=?,FM2EMAIL24=?,FM2EMAIL25=?,h2hmapping1=? WHERE PAYERCODE=?";
                if (Getzonvelidation(BankBO.Payercode, 2))
                {
                    dt = getbankandaccountcode(BankBO.Payercode, 2);
                    string strbank = "";
                    string StrAcc = "";
                    if (dt.Rows.Count > 0)
                    {
                        strbank = dt.Rows[0]["BANKCODE"].ToString();
                        StrAcc = dt.Rows[0]["BANKACCOUNTNUMBER"].ToString();
                    }
                    Sql2 = "UPDATE PAYER_BANK_EXTA_INFO SET RECORDTYPE=?,DEBITACCOUNTRYCODE=?,DEBITACCITYCODE=?,PAYMENTCURRENCY=? ,ZONEGROUPID=?,BANKACCOUNTNUMBER=?,BANKCODE=? WHERE BANKACCOUNTNUMBER= '" + StrAcc + "' AND BANKCODE= '" + strbank + "'  AND ENTITYCODE=?";
                }
                else
                {
                    Sql2 = "INSERT INTO PAYER_BANK_EXTA_INFO(RECORDTYPE,DEBITACCOUNTRYCODE,DEBITACCITYCODE,PAYMENTCURRENCY,ZONEGROUPID,BANKACCOUNTNUMBER,BANKCODE,ENTITYCODE,ENTITYBANK_TABNO) VALUES(?,?,?,?,?,?,?,?,2)";
                }
            }
            //Cmd = new OleDbCommand(sql, conn);
            //Cmd.Parameters.AddWithValue("@vBANKCODE", BankBO.Bankcode2);
            //Cmd.Parameters.AddWithValue("@vIFSCCODE", BankBO.Ifsccode2);
            //Cmd.Parameters.AddWithValue("@vACCTYPE", BankBO.Acctype2);
            //Cmd.Parameters.AddWithValue("@vACCNO", BankBO.Accno2);
            //Cmd.Parameters.AddWithValue("@vBENEFICIARY", BankBO.Beneficiary2);
            //Cmd.Parameters.AddWithValue("@vBANKMGR", BankBO.Bankmgr2);
            //Cmd.Parameters.AddWithValue("@vMGRPHONE", BankBO.Mgrphone);
            //Cmd.Parameters.AddWithValue("@vMGREMAIL", BankBO.Mgremail2);
            //Cmd.Parameters.AddWithValue("@vFMPHONE", BankBO.Fm2phone2);
            //Cmd.Parameters.AddWithValue("@vFM2EMAIL2", BankBO.Fm2email2);
            //Cmd.Parameters.AddWithValue("@vPAYERCODE", BankBO.Payercode);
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
            Cmd.Parameters.AddWithValue("@vFMEMAIL", BankBO.Fm2email2);
            Cmd.Parameters.AddWithValue("@vFMEMAIL1", BankBO.Fmemail21);
            Cmd.Parameters.AddWithValue("@vFMEMAIL2", BankBO.Fmemail22);
            Cmd.Parameters.AddWithValue("@vFMEMAIL3", BankBO.Fmemail23);
            Cmd.Parameters.AddWithValue("@vFMEMAIL4", BankBO.Fmemail24);
            Cmd.Parameters.AddWithValue("@vh2hm1", h2hm1);
            Cmd.Parameters.AddWithValue("@vPAYERCODE", BankBO.Payercode);

            Cmd1 = new OleDbCommand(Sql2, conn);
            Cmd1.Parameters.AddWithValue("@vRecordType", BankBO.RecordType);
            Cmd1.Parameters.AddWithValue("@vCountryCode", BankBO.CountryCode);
            Cmd1.Parameters.AddWithValue("@vCityCode", BankBO.CityCode);
            Cmd1.Parameters.AddWithValue("@vCurrency", BankBO.Currency);
            if (BankBO.FmZoneZroup.ToString().Length > 1)
            {
                Cmd1.Parameters.AddWithValue("@VZONEGROUPID", BankBO.FmZoneZroup);
            }
            else
            {
                Cmd1.Parameters.AddWithValue("@VZONEGROUPID", DBNull.Value);
            }
            Cmd1.Parameters.AddWithValue("@vaccountnumber", BankBO.Accno2);
            Cmd1.Parameters.AddWithValue("@vbankcode", BankBO.Bankcode2);
            Cmd1.Parameters.AddWithValue("@ventitycode", BankBO.Payercode);

            conn.Open();
            Cmd.ExecuteNonQuery();
            Cmd1.ExecuteNonQuery();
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
            } if (Cmd1 != null)
            {
                Cmd1.Dispose();
            }
        }
    }

    public void InsertPayerAccDetails3(PayerBankAccountBO BankBO, int h2hm2, string status)
    {
        OleDbCommand Cmd = null;
        OleDbCommand Cmd1 = null;
        string sql = "";
        string Sql2 = "";
        DataTable dt = new DataTable();
        try
        {
            //if (status == "Insert")
            //{
            //    sql = "INSERT INTO PAYER_BANK(BANKCODE3,IFSCCODE3,ACCTYPE3,ACCNO3,BENEFICIARY3,BANKMGR3,MGRPHONE3,MGREMAIL3, FM3PHONE3,FM3EMAIL3) VALUES(?,?,?,?,?,?,?,?,?,?)";
            //}
            //else if (status == "Update")
            //{
            //    sql = "UPDATE PAYER_BANK SET BANKCODE3=?,IFSCCODE3=?,ACCTYPE3=?,ACCNO3=?,BENEFICIARY3=?,BANKMGR3=?,MGRPHONE3=?,MGREMAIL3=?,FM3PHONE3=?,FM3EMAIL3=? WHERE PAYERCODE=?";
            //}
            if (status == "insert" || status == "Insert")
            {
                sql = "INSERT INTO PAYER_BANK(BANKCODE3,IFSCCODE3,ACCTYPE3,ACCNO3,BENEFICIARY3,BANKMGR3,MGRPHONE3,MGREMAIL3,FM3PHONE3,FM3EMAIL3,FM3EMAIL32,FM3EMAIL33,FM3EMAIL34,FM3EMAIL35,h2hmapping2,PAYERCODE) VALUES(?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?)";
                Sql2 = "INSERT INTO PAYER_BANK_EXTA_INFO(RECORDTYPE,DEBITACCOUNTRYCODE,DEBITACCITYCODE,PAYMENTCURRENCY,BANKACCOUNTNUMBER,ZONEGROUPID,BANKCODE,ENTITYCODE,ENTITYBANK_TABNO) VALUES(?,?,?,?,?,?,?,?,3)";
            }
            else if (status == "Update")
            {
                sql = "UPDATE PAYER_BANK SET BANKCODE3=?,IFSCCODE3=?,ACCTYPE3=?,ACCNO3=?,BENEFICIARY3=?,BANKMGR3=?,MGRPHONE3=?,MGREMAIL3=?,FM3PHONE3=?,FM3EMAIL3=?,FM3EMAIL32=?,FM3EMAIL33=?,FM3EMAIL34=?,FM3EMAIL35=?,h2hmapping2=? WHERE PAYERCODE=?";
                if (Getzonvelidation(BankBO.Payercode, 3))
                {
                    dt = getbankandaccountcode(BankBO.Payercode, 3);
                    string strbank = "";
                    string StrAcc = "";
                    if (dt.Rows.Count > 0)
                    {
                        strbank = dt.Rows[0]["BANKCODE"].ToString();
                        StrAcc = dt.Rows[0]["BANKACCOUNTNUMBER"].ToString();
                    }
                    Sql2 = "UPDATE PAYER_BANK_EXTA_INFO SET RECORDTYPE=?,DEBITACCOUNTRYCODE=?,DEBITACCITYCODE=?,PAYMENTCURRENCY=? ,ZONEGROUPID=?,BANKACCOUNTNUMBER=?,BANKCODE=? WHERE BANKACCOUNTNUMBER= '" + StrAcc + "' AND BANKCODE= '" + strbank + "'  AND ENTITYCODE=?";
                }
                else
                {
                    Sql2 = "INSERT INTO PAYER_BANK_EXTA_INFO(RECORDTYPE,DEBITACCOUNTRYCODE,DEBITACCITYCODE,PAYMENTCURRENCY,ZONEGROUPID,BANKACCOUNTNUMBER,BANKCODE,ENTITYCODE,ENTITYBANK_TABNO) VALUES(?,?,?,?,?,?,?,?,3)";
                }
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
            Cmd.Parameters.AddWithValue("@vFMEMAIL1", BankBO.Fmemail31);
            Cmd.Parameters.AddWithValue("@vFMEMAIL2", BankBO.Fmemail32);
            Cmd.Parameters.AddWithValue("@vFMEMAIL3", BankBO.Fmemail33);
            Cmd.Parameters.AddWithValue("@vFMEMAIL4", BankBO.Fmemail34);
            Cmd.Parameters.AddWithValue("@vh2hm2", h2hm2);
            Cmd.Parameters.AddWithValue("@vPAYERCODE", BankBO.Payercode);


            Cmd1 = new OleDbCommand(Sql2, conn);
            Cmd1.Parameters.AddWithValue("@vRecordType", BankBO.RecordType);
            Cmd1.Parameters.AddWithValue("@vCountryCode", BankBO.CountryCode);
            Cmd1.Parameters.AddWithValue("@vCityCode", BankBO.CityCode);
            Cmd1.Parameters.AddWithValue("@vCurrency", BankBO.Currency);
            if (BankBO.FmZoneZroup.ToString().Length > 1)
            {
                Cmd1.Parameters.AddWithValue("@VZONEGROUPID", BankBO.FmZoneZroup);
            }
            else
            {
                Cmd1.Parameters.AddWithValue("@VZONEGROUPID", DBNull.Value);
            }
            Cmd1.Parameters.AddWithValue("@vaccountnumber", BankBO.Accno3);
            Cmd1.Parameters.AddWithValue("@vbankcode", BankBO.Bankcode3);
            Cmd1.Parameters.AddWithValue("@ventitycode", BankBO.Payercode);

            conn.Open();
            Cmd.ExecuteNonQuery();
            Cmd1.ExecuteNonQuery();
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
            if (Cmd1 != null)
            {
                Cmd1.Dispose();
            }
        }
    }

    public void InsertPayerAccDetails4(PayerBankAccountBO BankBO, int h2hm3, string status)
    {
        OleDbCommand Cmd = null;
        OleDbCommand Cmd1 = null;
        string sql = "";
        string Sql2 = "";
        DataTable dt = new DataTable();
        try
        {
            if (status == "insert" || status == "Insert")
            {
                sql = "INSERT INTO PAYER_BANK(BANKCODE4,IFSCCODE4,ACCTYPE4,ACCNO4,BENEFICIARY4,BANKMGR4,MGRPHONE4,MGREMAIL4,FM4PHONE4,FM4EMAIL4,FM4EMAIL42,FM4EMAIL43,FM4EMAIL44,FM4EMAIL45,h2hmapping3,PAYERCODE) VALUES(?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?)";
                Sql2 = "INSERT INTO PAYER_BANK_EXTA_INFO(RECORDTYPE,DEBITACCOUNTRYCODE,DEBITACCITYCODE,PAYMENTCURRENCY,BANKACCOUNTNUMBER,ZONEGROUPID,BANKCODE,ENTITYCODE,ENTITYBANK_TABNO) VALUES(?,?,?,?,?,?,?,?,4)";
            }
            else if (status == "Update")
            {
                sql = "UPDATE PAYER_BANK SET BANKCODE4=?,IFSCCODE4=?,ACCTYPE4=?,ACCNO4=?,BENEFICIARY4=?,BANKMGR4=?,MGRPHONE4=?,MGREMAIL4=?,FM4PHONE4=?,FM4EMAIL4=? ,FM4EMAIL42=?,FM4EMAIL43=?,FM4EMAIL44=?,FM4EMAIL45=?,h2hmapping3=? WHERE PAYERCODE=?";
                if (Getzonvelidation(BankBO.Payercode, 4))
                {
                    dt = getbankandaccountcode(BankBO.Payercode, 4);
                    string strbank = "";
                    string StrAcc = "";
                    if (dt.Rows.Count > 0)
                    {
                        strbank = dt.Rows[0]["BANKCODE"].ToString();
                        StrAcc = dt.Rows[0]["BANKACCOUNTNUMBER"].ToString();
                    }
                    Sql2 = "UPDATE PAYER_BANK_EXTA_INFO SET RECORDTYPE=?,DEBITACCOUNTRYCODE=?,DEBITACCITYCODE=?,PAYMENTCURRENCY=? ,ZONEGROUPID=?,BANKACCOUNTNUMBER=?,BANKCODE=? WHERE BANKACCOUNTNUMBER= '" + StrAcc + "' AND BANKCODE= '" + strbank + "'  AND ENTITYCODE=?";
                }
                else
                {
                    Sql2 = "INSERT INTO PAYER_BANK_EXTA_INFO(RECORDTYPE,DEBITACCOUNTRYCODE,DEBITACCITYCODE,PAYMENTCURRENCY,ZONEGROUPID,BANKACCOUNTNUMBER,BANKCODE,ENTITYCODE,ENTITYBANK_TABNO) VALUES(?,?,?,?,?,?,?,?,4)";
                }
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
            Cmd.Parameters.AddWithValue("@vFMEMAIL41", BankBO.Fmemail41);
            Cmd.Parameters.AddWithValue("@vFMEMAIL42", BankBO.Fmemail42);
            Cmd.Parameters.AddWithValue("@vFMEMAIL43", BankBO.Fmemail43);
            Cmd.Parameters.AddWithValue("@vFMEMAIL44", BankBO.Fmemail44);
            Cmd.Parameters.AddWithValue("@vh2hm3", h2hm3);
            Cmd.Parameters.AddWithValue("@vPAYERCODE", BankBO.Payercode);

            Cmd1 = new OleDbCommand(Sql2, conn);
            Cmd1.Parameters.AddWithValue("@vRecordType", BankBO.RecordType);
            Cmd1.Parameters.AddWithValue("@vCountryCode", BankBO.CountryCode);
            Cmd1.Parameters.AddWithValue("@vCityCode", BankBO.CityCode);
            Cmd1.Parameters.AddWithValue("@vCurrency", BankBO.Currency);
            if (BankBO.FmZoneZroup.ToString().Length > 1)
            {
                Cmd1.Parameters.AddWithValue("@VZONEGROUPID", BankBO.FmZoneZroup);
            }
            else
            {
                Cmd1.Parameters.AddWithValue("@VZONEGROUPID", DBNull.Value);
            }
            Cmd1.Parameters.AddWithValue("@vaccountnumber", BankBO.Accno4);
            Cmd1.Parameters.AddWithValue("@vbankcode", BankBO.Bankcode4);
            Cmd1.Parameters.AddWithValue("@ventitycode", BankBO.Payercode);

            conn.Open();
            Cmd.ExecuteNonQuery();
            Cmd1.ExecuteNonQuery();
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

    public void InsertPayerAccDetails5(PayerBankAccountBO BankBO, int h2hm4, string status)
    {
        OleDbCommand Cmd = null;
        OleDbCommand Cmd1 = null;
        string sql = "";
        string Sql2 = "";
        DataTable dt = new DataTable();
        try
        {
            if (status == "insert" || status == "Insert")
            {
                sql = "INSERT INTO PAYER_BANK(BANKCODE5,IFSCCODE5,ACCTYPE5,ACCNO5,BENEFICIARY5,BANKMGR5,MGRPHONE5,MGREMAIL5,FM5PHONE5,FM5EMAIL5,FM5EMAIL52,FM5EMAIL53,FM5EMAIL54,FM5EMAIL55,h2hmapping4,PAYERCODE) VALUES(?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?)";
                Sql2 = "INSERT INTO PAYER_BANK_EXTA_INFO(RECORDTYPE,DEBITACCOUNTRYCODE,DEBITACCITYCODE,PAYMENTCURRENCY,BANKACCOUNTNUMBER,ZONEGROUPID,BANKCODE,ENTITYCODE,ENTITYBANK_TABNO) VALUES(?,?,?,?,?,?,?,?,5)";
            }
            else if (status == "Update")
            {
                sql = "UPDATE PAYER_BANK SET BANKCODE5=?,IFSCCODE5=?,ACCTYPE5=?,ACCNO5=?,BENEFICIARY5=?,BANKMGR5=?,MGRPHONE5=?,MGREMAIL5=?,FM5PHONE5=?,FM5EMAIL5=? ,FM5EMAIL52=?,FM5EMAIL53=?,FM5EMAIL54=?,FM5EMAIL55=?,h2hmapping4=? WHERE PAYERCODE=?";
                if (Getzonvelidation(BankBO.Payercode, 5))
                {
                    dt = getbankandaccountcode(BankBO.Payercode, 5);
                    string strbank = "";
                    string StrAcc = "";
                    if (dt.Rows.Count > 0)
                    {
                        strbank = dt.Rows[0]["BANKCODE"].ToString();
                        StrAcc = dt.Rows[0]["BANKACCOUNTNUMBER"].ToString();
                    }
                    Sql2 = "UPDATE PAYER_BANK_EXTA_INFO SET RECORDTYPE=?,DEBITACCOUNTRYCODE=?,DEBITACCITYCODE=?,PAYMENTCURRENCY=? ,ZONEGROUPID=?,BANKACCOUNTNUMBER=?,BANKCODE=? WHERE BANKACCOUNTNUMBER= '" + StrAcc + "' AND BANKCODE= '" + strbank + "'  AND ENTITYCODE=?";
                }
                else
                {
                    Sql2 = "INSERT INTO PAYER_BANK_EXTA_INFO(RECORDTYPE,DEBITACCOUNTRYCODE,DEBITACCITYCODE,PAYMENTCURRENCY,ZONEGROUPID,BANKACCOUNTNUMBER,BANKCODE,ENTITYCODE,ENTITYBANK_TABNO) VALUES(?,?,?,?,?,?,?,?,5)";
                }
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
            Cmd.Parameters.AddWithValue("@vFMEMAIL51", BankBO.Fmemail51);
            Cmd.Parameters.AddWithValue("@vFMEMAIL52", BankBO.Fmemail52);
            Cmd.Parameters.AddWithValue("@vFMEMAIL53", BankBO.Fmemail53);
            Cmd.Parameters.AddWithValue("@vFMEMAIL54", BankBO.Fmemail54);
            Cmd.Parameters.AddWithValue("@vh2hm4", h2hm4);
            Cmd.Parameters.AddWithValue("@vPAYERCODE", BankBO.Payercode);

            Cmd1 = new OleDbCommand(Sql2, conn);
            Cmd1.Parameters.AddWithValue("@vRecordType", BankBO.RecordType);
            Cmd1.Parameters.AddWithValue("@vCountryCode", BankBO.CountryCode);
            Cmd1.Parameters.AddWithValue("@vCityCode", BankBO.CityCode);
            Cmd1.Parameters.AddWithValue("@vCurrency", BankBO.Currency);
            if (BankBO.FmZoneZroup.ToString().Length > 1)
            {
                Cmd1.Parameters.AddWithValue("@VZONEGROUPID", BankBO.FmZoneZroup);
            }
            else
            {
                Cmd1.Parameters.AddWithValue("@VZONEGROUPID", DBNull.Value);
            }
            Cmd1.Parameters.AddWithValue("@vaccountnumber", BankBO.Accno5);
            Cmd1.Parameters.AddWithValue("@vbankcode", BankBO.Bankcode5);
            Cmd1.Parameters.AddWithValue("@ventitycode", BankBO.Payercode);

            conn.Open();
            Cmd.ExecuteNonQuery();
            Cmd1.ExecuteNonQuery();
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
            sql = "select * from PAYER_BANK where PAYERCODE=?";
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

    public DataTable SelectMemberBankInformation(string entitycode, string UserId, string UserZoneGroupAffEnable)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        try
        {
            //string query_main = "select sysdb.ssma_oracle.db_get_next_sequence_value(N'HSPRINT', N'dbo', N'SEQREF_No') sequence,ACCNO,MGREMAIL,FMEMAIL,ENTITYNAME,FMEMAIL1,FMEMAIL2,FMEMAIL3,FMEMAIL4,Bankcode,IFSCCODE,c.EMAIL from PAYER_BANK a,MASTERBANK b,MASTERTPA c where a.BANKCODE=b.ENTITYCODE and a.PAYERCODE=c.TPACODE AND PAYERCODE=?";
            string query_main = "USP_USERGROUPENTITY_BANKACCOUNT";
            cmd = new OleDbCommand(query_main, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@P_USERID", UserId);
            cmd.Parameters.AddWithValue("vPAYERCODE", entitycode);
            cmd.Parameters.AddWithValue("vUserZoneGroupAffEnable", UserZoneGroupAffEnable);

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

    public DataTable GetPayerBankExtraInfo(string EntityCode, string bankCode, string accountno)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Da = null;
        DataTable Dt = null;
        string sql = "";
        try
        {
            Dt = new DataTable();
            sql = "select * from PAYER_BANK_EXTA_INFO where bankaccountnumber=? and bankcode=? and entitycode=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vAccountNo", accountno);
            cmd.Parameters.AddWithValue("@vBankCode", bankCode);
            cmd.Parameters.AddWithValue("@vEntityCode", EntityCode);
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

    public bool EftInformationExits(string accountno, string bankCode, string EntityCode, int tabno)
    {
        bool isenable = false;
        OleDbCommand cmd = null;
        OleDbDataReader odr = null;
        try
        {
            string sql = "SELECT ENTITYCODE FROM PAYER_BANK_EXTA_INFO WHERE BANKACCOUNTNUMBER=? AND BANKCODE=? AND ENTITYCODE=? AND ENTITYBANK_TABNO !=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ventitycode", accountno);
            cmd.Parameters.AddWithValue("@ventitycode", bankCode);
            cmd.Parameters.AddWithValue("@ventitycode", EntityCode);
            cmd.Parameters.AddWithValue("@vtabno", tabno);
            conn.Open();
            odr = cmd.ExecuteReader();
            if (odr.Read())
                isenable = true;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (odr != null)
            {
                odr.Close();
                odr.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return isenable;
    }

    public bool Getzonvelidation(string EntityCode, int tabno)
    {
        bool isenable = false;
        OleDbCommand cmd = null;
        OleDbDataReader odr = null;
        try
        {
            string sql = "SELECT ENTITYCODE FROM PAYER_BANK_EXTA_INFO WHERE ENTITYCODE=? AND ENTITYBANK_TABNO =?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ventitycode", EntityCode);
            cmd.Parameters.AddWithValue("@vtabno", tabno);
            conn.Open();
            odr = cmd.ExecuteReader();
            if (odr.Read())
                isenable = true;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (odr != null)
            {
                odr.Close();
                odr.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return isenable;
    }

    public bool CheckzonGroupDubli(string EntityCode, Int64 zonegroupid, int tabno)
    {
        bool isenable = false;
        OleDbCommand cmd = null;
        OleDbDataReader odr = null;
        try
        {
            string sql = "SELECT ENTITYCODE FROM PAYER_BANK_EXTA_INFO WHERE ENTITYCODE=? AND ZONEGROUPID =? AND ENTITYBANK_TABNO !=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ventitycode", EntityCode);
            cmd.Parameters.AddWithValue("@vzonegroupid", zonegroupid);
            cmd.Parameters.AddWithValue("@vtabno", tabno);
            conn.Open();
            odr = cmd.ExecuteReader();
            if (odr.Read())
                isenable = true;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (odr != null)
            {
                odr.Close();
                odr.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return isenable;
    }

    public DataTable getbankandaccountcode(string EntityCode, int tabno)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Da = null;
        DataTable Dt = null;
        string sql = "";
        try
        {
            Dt = new DataTable();
            sql = "select bankcode,bankaccountnumber from PAYER_BANK_EXTA_INFO where ENTITYCODE=? AND ENTITYBANK_TABNO =?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vEntityCode", EntityCode);
            cmd.Parameters.AddWithValue("@vtabno", tabno);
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

    #region EFT Template
    public DataTable GetEFTBankCodeDescription()
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Da = null;
        DataTable Dt = null;
        string sql = "";
        try
        {
            sql = "SELECT * FROM EFTBANKCODEDESCRIPTION";
            cmd = new OleDbCommand(sql, conn);
            Da = new OleDbDataAdapter(cmd);
            Dt = new DataTable();
            Da.Fill(Dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();

            if (Da != null)
            {
                Da.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return Dt;
    }

    public void SaveEFTTemplateData(string BankCode, string EFTBankCode, string Entitycode, string Userid)
    {
        string Sql = "";
        OleDbCommand Cmd = null;
        try
        {
            Sql = "INSERT INTO EFTBANKCODE_BANKCODE_AFF(ENTITYCODE,BANKCODE,EFTBANKCODE,UPDATEDBY) VALUES(?,?,?,?)";
            Cmd = new OleDbCommand(Sql, conn);
            Cmd.Parameters.AddWithValue("VENTITYCODE", Entitycode);
            Cmd.Parameters.AddWithValue("VBANKCODE", BankCode);
            Cmd.Parameters.AddWithValue("VEFTBANKCODE", EFTBankCode);
            Cmd.Parameters.AddWithValue("VUSERID", Userid);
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

    public DataTable FillEFtTemplateGride(string entitycode)
    {
        DataTable dt = null;
        OleDbCommand Cmd = null;
        OleDbDataAdapter DAdp = null;
        try
        {
            string sql = "select eb.*,(convert(varchar(10),UPDATEDTIME,103) +' '+   RIGHT(convert(varchar,UPDATEDTIME,100),7))UPDATEDTIME1 ,mb.ENTITYNAME,ebd.EFTCODEDESCRIPTION from EFTBANKCODE_BANKCODE_AFF EB left outer join MASTERBANK  MB on(eb.BANKCODE=mb.ENTITYCODE) left outer join EFTBANKCODEDESCRIPTION EBD on(eb.EFTBANKCODE=ebd.EFTBANKCODE) where EB.entitycode=?";
            Cmd = new OleDbCommand(sql, conn);
            Cmd.Parameters.AddWithValue("@vPAYERCODE", entitycode);
            DAdp = new OleDbDataAdapter(Cmd);
            dt = new DataTable();
            DAdp.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (DAdp != null) DAdp.Dispose();
            if (Cmd != null)
            {
                Cmd.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public void DeleteEFtTemplateAff(string bankcode, string Eftbankcode, string entitycode)
    {
        OleDbCommand cmd = null;
        string sql = "";
        try
        {
            sql = "DELETE FROM EFTBANKCODE_BANKCODE_AFF WHERE ENTITYCODE=? AND BANKCODE=? and EFTBANKCODE=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("vENTITYCODE", entitycode);
            cmd.Parameters.AddWithValue("vBANKCODE", bankcode);
            cmd.Parameters.AddWithValue("vEftbankcode", Eftbankcode);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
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

    public bool EFTBankExistingData(string entitycode, string bankCode, string EFTbankcode)
    {
        OleDbCommand cmd = null;
        OleDbDataReader odr = null;
        bool bankexist = false;
        try
        {
            string strSql = "SELECT ENTITYCODE FROM EFTBANKCODE_BANKCODE_AFF WHERE ENTITYCODE=? AND BANKCODE=? AND EFTBANKCODE=?";
            cmd = new OleDbCommand(strSql, conn);
            cmd.Parameters.AddWithValue("@vENTITYNAME", entitycode);
            cmd.Parameters.AddWithValue("@vBANKCODE", bankCode);
            cmd.Parameters.AddWithValue("@vEFTBANKCODE", EFTbankcode);
            conn.Open();
            odr = cmd.ExecuteReader();
            if (odr.Read())
            {
                bankexist = true;
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (odr != null)
            {
                odr.Close();
                odr.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return bankexist;
    }

    public DataTable GetEFTBankcode1(string entitycode, string bankcode)
    {
        DataTable dt = null;
        OleDbCommand Cmd = null;
        OleDbDataAdapter DAdp = null;
        try
        {
            string sql = "SELECT EFTBANKCODE FROM EFTBANKCODE_BANKCODE_AFF WHERE ENTITYCODE=? AND BANKCODE=?";
            Cmd = new OleDbCommand(sql, conn);
            Cmd.Parameters.AddWithValue("@vPAYERCODE", entitycode);
            DAdp = new OleDbDataAdapter(Cmd);
            dt = new DataTable();
            DAdp.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (DAdp != null) DAdp.Dispose();
            if (Cmd != null)
            {
                Cmd.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public bool IndividualByEpayment(string EntityCode)
    {
        bool flag = false;
        OleDbCommand cmd = null;
        string Strsql = "";
        OleDbDataReader odr = null;
        try
        {
            Strsql = "SELECT PAYERCODE FROM PAYER_BANK WHERE PAYERCODE=? AND INDPYMTCONF =1";
            cmd = new OleDbCommand(Strsql, conn);
            cmd.Parameters.AddWithValue("@vEntityCode", EntityCode);
            conn.Open();
            odr = cmd.ExecuteReader();
            if (odr.Read())
            {
                flag = true;
            }
        }
        catch (Exception ex)
        {

            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (odr != null)
            {
                odr.Close();
                odr.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return flag;
    }
    #endregion

    #region Ftpserversetting
    public DataTable getbankcode_accountinfo(string entitycode)
    {
        OleDbCommand Cmd = null;
        OleDbDataAdapter Adpt = null;
        DataTable dt = null;
        try
        {
            string strqur = "select bankcode,accno,bank,BANKCODE2,ACCNO2,bank2,BANKCODE3,ACCNO3,bank3,BANKCODE4,ACCNO4, bank4, BANKCODE5,ACCNO5,mb4.ENTITYNAME bank5 from (select bankcode,accno,bank,BANKCODE2,ACCNO2,bank2,BANKCODE3,ACCNO3,bank3,BANKCODE4,ACCNO4,mb3.ENTITYNAME bank4, BANKCODE5,ACCNO5  from(select bankcode,accno,bank,BANKCODE2,ACCNO2,bank2,BANKCODE3,ACCNO3,mb2.ENTITYNAME bank3,BANKCODE4,ACCNO4,BANKCODE5,ACCNO5  from(select bankcode,accno,bank,BANKCODE2,ACCNO2,mb1.ENTITYNAME bank2,BANKCODE3,ACCNO3,BANKCODE4,ACCNO4,BANKCODE5,ACCNO5 from (select bankcode,accno,mb.ENTITYNAME bank,BANKCODE2,ACCNO2,BANKCODE3,ACCNO3,BANKCODE4,ACCNO4,BANKCODE5,ACCNO5 from payer_bank PB LEFT OUTER JOIN MASTERBANK MB ON(pb.BANKCODE=mb.ENTITYCODE) where PAYERCODE=?)a left outer join MASTERBANK mb1 on (a.BANKCODE2=mb1.ENTITYCODE))b left outer join MASTERBANK mb2 on (b.BANKCODE3=mb2.ENTITYCODE))c left outer join MASTERBANK mb3 on (c.BANKCODE4=mb3.ENTITYCODE))d left outer join MASTERBANK mb4 on (d.BANKCODE5=mb4.ENTITYCODE)";
            Cmd = new OleDbCommand(strqur, conn);
            Cmd.Parameters.AddWithValue("@vEntityCode", entitycode);
            Adpt = new OleDbDataAdapter(Cmd);
            dt = new DataTable();
            Adpt.Fill(dt);
        }
        finally
        {
            if (Adpt != null) Adpt.Dispose();
            if (Cmd != null)
            {
                Cmd.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public void Fill_Ftpserverdetail(FtpServersettingBO objFtpServersettingBO, string userid, string Btntext, string Hid)
    {
        OleDbCommand Cmd = null;
        DataTable dt = new DataTable();
        string sql = "";
        try
        {
            if (Btntext.Equals("Save"))
            {
                sql = "Insert into ftpserverdetail(EntityCode,bankcode,bankaccount,FTPServer,ftpfolder,FtploginID,Ftppassword,Updatedby,Updatedtime) values(?,?,?,?,?,?,?,?,SYSDATETIME())";
            }
            else
            {
                sql = "update ftpserverdetail set  EntityCode=?,bankcode=?,bankaccount=?,FTPServer=?,ftpfolder=?,FtploginID=?,Ftppassword=?,Updatedby=?,Updatedtime=SYSDATETIME() where id=" + Hid;
            }
                Cmd = new OleDbCommand(sql, conn);
                Cmd.Parameters.AddWithValue("@entitycode", objFtpServersettingBO._ENTITYCODE);
                Cmd.Parameters.AddWithValue("@bankcode", objFtpServersettingBO._BANKCODE);
                Cmd.Parameters.AddWithValue("@bankaccount", objFtpServersettingBO._BANKACCOUNT);
                Cmd.Parameters.AddWithValue("@FTPServer", objFtpServersettingBO._FTPSERVER);
                Cmd.Parameters.AddWithValue("@FTPfoldername", objFtpServersettingBO._FTPFOLDERNAME);
                Cmd.Parameters.AddWithValue("@FtploginID", objFtpServersettingBO._FTPLOGINID);
                Cmd.Parameters.AddWithValue("@Ftppassword", objFtpServersettingBO._FTPPASSWORD);
                Cmd.Parameters.AddWithValue("@Updatedby", userid);
                conn.Open();
                Cmd.ExecuteNonQuery();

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

    public bool Existingdetail(string entitycode,string bankcode,string Bankaccount)
    {
        OleDbCommand Cmd = null;
        OleDbDataReader odr = null;
        bool flag = false;
        try
        {
            string Strsql = "select entitycode from ftpserverdetail where EntityCode=? and bankcode=? and bankaccount=?";
            Cmd = new OleDbCommand(Strsql, conn);
            Cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            Cmd.Parameters.AddWithValue("@vbankcode", bankcode);
            Cmd.Parameters.AddWithValue("@vBankaccount", Bankaccount);
            conn.Open();
            odr = Cmd.ExecuteReader();
            if (odr.Read())
                flag = true;

        }
        finally
        {
            if (Cmd != null) Cmd.Dispose();
            if (odr != null)
            {
                odr.Close();
                odr.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return flag;
    }


    public DataTable Getdetailforcopyfile(string entitycode, string bankcode, string Bankaccount)
    {
        OleDbCommand Cmd = null;
        OleDbDataAdapter Adpt = null;
        DataTable Dt=new DataTable();
        try
        {
            string Strsql = "select * from ftpserverdetail where EntityCode=? and bankcode=? and bankaccount=?";
            Cmd = new OleDbCommand(Strsql, conn);
            Cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            Cmd.Parameters.AddWithValue("@vbankcode", bankcode);
            Cmd.Parameters.AddWithValue("@vBankaccount", Bankaccount);
            Adpt = new OleDbDataAdapter(Cmd);
            Adpt.Fill(Dt);
        }
        finally
        {
            if (Cmd != null) Cmd.Dispose();
            if (Adpt != null)
            {

                Adpt.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return Dt;
    }
    public DataTable GetFtpdeatail()
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Da = null;
        DataTable Dt = null;
        string sql = "";
        try
        {
            Dt = new DataTable();
            sql = "select ft.*,convert(varchar(10),Updatedtime,103)Updatedtime1,mb.ENTITYNAME bankname,pe.ENTITYNAME from ftpserverdetail ft left outer join MASTERBANK mb on (ft.bankcode=mb.ENTITYCODE) left outer join power_entityview PE on(ft.EntityCode=pe.ENTITYCODE)";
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
    #endregion

    public DataTable CheckBankkUserZineGruop(string userid,string entitycode,string zonegroupName)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Da = null;
        DataTable Dt = null;
        string sql = "";
        try
        {
            Dt = new DataTable();
            sql = "SELECT ZU.USERID,ZG.ZONEGROUPNAME FROM ZONEGROUPUSERIDAFFILIATION ZU INNER JOIN ZONEGROUPMASTER ZG ON ZU.ZONEGROUPID=ZG.ZONEGROUPID WHERE USERID=? AND ZONEGROUPNAME=? and zu.ENTITYCODE=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@USERID", userid);
            cmd.Parameters.AddWithValue("@ZONEGROUPNAME", zonegroupName);
            cmd.Parameters.AddWithValue("@vPAYERCODE", entitycode);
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

    #endregion
}
