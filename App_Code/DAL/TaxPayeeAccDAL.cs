using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;

public class TaxPayeeAccDAL
{

    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public TaxPayeeAccDAL()
    {

    }
    #endregion

    #region PUBLIC METHODS
    public DataTable FillPayeeAcc(string entitycode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable Gdt = null;
        try
        {
            //string query_main = "SELECT * FROM(SELECT a.HOSPCODE,a.HOSPNAME  FROM MASTERHOSPITAL a,AFFILIATION b WHERE a.HOSPCODE=b.HOSPCODE AND b.TPACODE=? ) a LEFT OUTER JOIN (SELECT a.*,(CONVERT(VARCHAR(10),a.updatedtime,103)+' '+ RIGHT(CONVERT(VARCHAR,a.updatedtime,100),7))updatedtime1,b.ENTITYNAME BANKNAME FROM PROVIDER_BANK a,MASTERBANK b WHERE a.BANKCODE=b.ENTITYCODE AND a.PAYERCODE=? ) b ON (a.HOSPCODE=b.PROVIDERCODE) ORDER BY HOSPNAME ASC";
            string query_main = "SELECT p.ENTITYCODE,PAYEE,ENTITYNAME,IFSCCODE,ACCTYPE,ACCNO,BENEFICIARY,Updatedby,updatedtime,BANKCODE,p.ACCTYPEID FROM "
                                + " PAYEETAXACCOUNT p inner JOIN MASTERBANK b on p.BANKCODE =b.ENTITYCODE"
                                + " WHERE p.ENTITYCODE= ? ORDER BY BENEFICIARY ASC";
            cmd = new OleDbCommand(query_main, conn);
            cmd.Parameters.AddWithValue("vPayercode", entitycode);

            adpt = new OleDbDataAdapter(cmd);
            Gdt = new DataTable();
            adpt.Fill(Gdt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return Gdt;
    }

    public string[] FillPayeeDetail(string entitycode, string payee, string bankcode, string account)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable gdt = null;
        string[] StrArray = null;
        string Flag = "";
        try
        {
            gdt = new DataTable();
            string sql = "select * from PayeeTaxAccount where entitycode=? and PAYEE=? and BANKCODE=? and ACCNO =? ";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("ventitycode", entitycode);
            cmd.Parameters.AddWithValue("vPAYEE", payee);
            cmd.Parameters.AddWithValue("vBankcode", bankcode);
            cmd.Parameters.AddWithValue("vAccnt", account);
            adpt = new OleDbDataAdapter(cmd);
            StrArray = new string[6] { "", "", "", "", "", "" };
            adpt.Fill(gdt);
            if (gdt != null)
            {
                if (gdt.Rows.Count > 0)
                {
                    DataRow grow = gdt.Rows[0];
                    Flag = "Exist";
                    StrArray[0] = Flag;
                    StrArray[1] = grow["BANKCODE"].ToString();
                    StrArray[2] = grow["ACCNO"].ToString();
                    StrArray[3] = grow["BENEFICIARY"].ToString();
                    StrArray[4] = grow["IFSCCODE"].ToString();
                    StrArray[5] = grow["ACCTYPEID"].ToString();
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return StrArray;
    }

    public bool IsExistPayee(string entitycode, string bankcode, string account, string existingBankcode,string existingAccNo)
    {
        OleDbCommand cmd = null;
        bool isPayee = false;
        string  acc = string.Empty;
        try
        {

            //string sql = "select count(*) from PayeeTaxAccount where entitycode=? and BANKCODE=? and ACCNO =? ";
            string sql = "select ACCNO  from PayeeTaxAccount  where entitycode=? and BANKCODE=? and ACCNO =? "
                + " except (select ACCNO  from PayeeTaxAccount  where entitycode=? and BANKCODE=? and ACCNO=?)";
            conn.Open();
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("ventitycode", entitycode);
            // cmd.Parameters.AddWithValue("vPAYEE", payee);
            cmd.Parameters.AddWithValue("vBankcode", bankcode);
            cmd.Parameters.AddWithValue("vAccnt", account);
            cmd.Parameters.AddWithValue("vexistingentitycode", entitycode);
            // cmd.Parameters.AddWithValue("vPAYEE", payee);
            cmd.Parameters.AddWithValue("vexistingBankcode", existingBankcode);
            cmd.Parameters.AddWithValue("vexistingAccnt", existingAccNo);

            acc = Convert.ToString(cmd.ExecuteScalar());

            if (acc.Length > 0)
            {
                isPayee = true;
            }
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
            if (cmd != null)
                cmd.Dispose();
        }
        return isPayee;
    }

    public void SaveUpdatePayeeDetail(TaxPayeeAccBO ObjTaxPayeeAccBO, string payee, string bankid, string accno, string insert_update)
    {
        OleDbCommand cmd = null;
        try
        {
            string sql = string.Empty;
            if (insert_update.Equals("insert"))
            {
                sql = "INSERT INTO PAYEETAXACCOUNT(IFSCCODE,ACCTYPE,BENEFICIARY,PRIMARYBANK,PLATFORM,ACCTYPEID,Updatedby,entitycode,PAYEE,BANKCODE,ACCNO,updatedtime) VALUES(?,?,?,?,?,?,?,?,?,?,?,sysdatetime())";

            }
            else
            {
                //sql = "UPDATE PAYEETAXACCOUNT SET IFSCCODE=?,ACCTYPE=?,BENEFICIARY=?,PRIMARYBANK=?,PLATFORM=?,ACCTYPEID=?,Updatedby=?,entitycode=?,PAYEE=?,BANKCODE=?,ACCNO=?,updatedtime=sysdatetime() WHERE entitycode=? and PAYEE=? and BANKCODE=? and ACCNO =?";
                sql = "UPDATE PAYEETAXACCOUNT SET IFSCCODE=?,ACCTYPE=?,BENEFICIARY=?,PRIMARYBANK=?,"
                + " PLATFORM=?,ACCTYPEID=?,Updatedby=?,entitycode=?,PAYEE=?,BANKCODE=?,ACCNO=?, "
                +" updatedtime=sysdatetime() WHERE entitycode=? and BANKCODE=? and ACCNO =?";

            }
            cmd = new OleDbCommand(sql, conn);

            cmd.Parameters.AddWithValue("vIFSCCODE", ObjTaxPayeeAccBO.IfscCode);
            cmd.Parameters.AddWithValue("vACCTYPE", ObjTaxPayeeAccBO.AccType);
            cmd.Parameters.AddWithValue("vBENEFICIARY", ObjTaxPayeeAccBO.Beneficiary);
            cmd.Parameters.AddWithValue("vPRIMARYBANK", ObjTaxPayeeAccBO.PrimaryBank);
            cmd.Parameters.AddWithValue("vPLATFORM", ObjTaxPayeeAccBO.PlatForm);
            cmd.Parameters.AddWithValue("vACCTYPEID", ObjTaxPayeeAccBO.AccTypeId);
            cmd.Parameters.AddWithValue("vupdatedby", ObjTaxPayeeAccBO.UpdatedBy);
           
            cmd.Parameters.AddWithValue("vPAYERCODE", ObjTaxPayeeAccBO.PayerCode);
            
            cmd.Parameters.AddWithValue("vpayee", ObjTaxPayeeAccBO.Payee);
           
            cmd.Parameters.AddWithValue("vBANKCODE", ObjTaxPayeeAccBO.BankCode);
            cmd.Parameters.AddWithValue("vACCNO", ObjTaxPayeeAccBO.AccoNo);
            
           
            if (insert_update.Equals("update"))
            {
                cmd.Parameters.AddWithValue("vPAYERCODE1", ObjTaxPayeeAccBO.PayerCode);
                //cmd.Parameters.AddWithValue("vpayee1", payee);
                cmd.Parameters.AddWithValue("vBANKCODE1", bankid);
                cmd.Parameters.AddWithValue("vACCNO1", accno);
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
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }
        }
    }

    public DataTable getPayeeBankAccountInfo(string entitycode)
    {
        try
        {
            OleDbCommand cmd = null;
            OleDbDataAdapter adpt = null;
            DataTable Gdt = null;
            try
            {
                string query_main = @"Select sysdb.ssma_oracle.db_get_next_sequence_value(N'HSPRINT', N'dbo', N'SEQREF_No') Sequence,
                                      p.ENTITYCODE,PAYEE,ENTITYNAME BankName,IFSCCODE,ACCTYPE,ACCNO,BENEFICIARY,BANKCODE,p.ACCTYPEID From 
                                      PAYEETAXACCOUNT p Inner Join MASTERBANK b on p.BANKCODE =b.ENTITYCODE Where p.ENTITYCODE= ? Order By BENEFICIARY Asc"; ;
                cmd = new OleDbCommand(query_main, conn);
                cmd.Parameters.AddWithValue("vPayercode", entitycode);

                adpt = new OleDbDataAdapter(cmd);
                Gdt = new DataTable();
                adpt.Fill(Gdt);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (cmd != null) cmd.Dispose();
                if (adpt != null) adpt.Dispose();
                if (conn.State != ConnectionState.Closed)
                {
                    conn.Close();
                }
            }
            return Gdt;
        }
        catch (Exception Ex)
        {
            throw Ex;
        }        
    }

    public DataTable getTaxPayee(string entitycode)
    {
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        OleDbCommand cmd = null;
        try
        {
            string str = "SELECT PAYEE,BANKCODE+'|'+ACCNO BANKCODEACCNO FROM PAYEETAXACCOUNT WHERE ENTITYCODE =?";

            cmd = new OleDbCommand(str, conn);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);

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
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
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
