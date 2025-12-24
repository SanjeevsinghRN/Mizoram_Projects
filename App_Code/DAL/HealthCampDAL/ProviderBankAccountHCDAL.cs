using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;

/// <summary>
/// Summary description for ProviderBankAccountHCDAL
/// </summary>
public class ProviderBankAccountHCDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public ProviderBankAccountHCDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }

    #endregion

    #region PUBLIC METHODS
    public DataTable FillProviderBankAcc(string entitycode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt=null;
        DataTable Gdt =null;
        try
        {
            string query_main = "SELECT * FROM(SELECT a.HOSPCODE,a.HOSPNAME  FROM MASTERHOSPITAL a,AFFILIATION b WHERE a.HOSPCODE=b.HOSPCODE AND b.TPACODE=? ) a LEFT OUTER JOIN (SELECT a.*,b.ENTITYNAME BANKNAME FROM HC_PROVIDER_BANK a,MASTERBANK b WHERE a.BANKCODE=b.ENTITYCODE AND a.PAYERCODE=? ) b ON (a.HOSPCODE=b.PROVIDERCODE) ORDER BY HOSPNAME ASC";
            cmd = new OleDbCommand(query_main, conn);
            cmd.Parameters.AddWithValue("vPayercode", entitycode);
            cmd.Parameters.AddWithValue("vPayercode1", entitycode);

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

    public string[] FillBankDetail(string entitycode, string provider)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable gdt = null;
        string[] StrArray = null;
        string Flag = "";
        try
        {
            gdt = new DataTable();
            string sql = "select * from HC_PROVIDER_BANK where PROVIDERCODE= ? ";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("vPROVIDERCODE", provider);
            adpt = new OleDbDataAdapter(cmd);
            StrArray = new string[6] {"","","","","",""};
            adpt.Fill(gdt);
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

    public void SaveUpdateBankDetail(ProviderBankBO ObjProBankBO, string insert_update)
    {
        OleDbCommand cmd = null;
        try
        {
            string sql = "";
            //string message = "";
            if (insert_update.Equals("insert"))
            {
                sql = "INSERT INTO HC_PROVIDER_BANK(BANKCODE,IFSCCODE,ACCTYPE,ACCNO,BENEFICIARY,PRIMARYBANK,PLATFORM,ACCTYPEID,PAYERCODE,PROVIDERCODE) VALUES(?,?,?,?,?,?,?,?,?,?)";
               // message = "Provider Bank Account Details has been Saved !!";
            }
            else
            {
                sql = "UPDATE HC_PROVIDER_BANK SET BANKCODE=?,IFSCCODE=?,ACCTYPE=?,ACCNO=?,BENEFICIARY=?,PRIMARYBANK=?,PLATFORM=?,ACCTYPEID=? WHERE PAYERCODE=? and PROVIDERCODE=?";
              //  message = "Provider Bank Account Details has been Updated !!";
            }
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("vBANKCODE", ObjProBankBO.BankCode);
            cmd.Parameters.AddWithValue("vIFSCCODE", ObjProBankBO.IfscCode);
            cmd.Parameters.AddWithValue("vACCTYPE", ObjProBankBO.AccType);
            cmd.Parameters.AddWithValue("vACCNO", ObjProBankBO.AccoNo);
            cmd.Parameters.AddWithValue("vBENEFICIARY", ObjProBankBO.Beneficiary);
            cmd.Parameters.AddWithValue("vPRIMARYBANK", ObjProBankBO.PrimaryBank);
            cmd.Parameters.AddWithValue("vPLATFORM", ObjProBankBO.PlatForm);
            cmd.Parameters.AddWithValue("vACCTYPEID", ObjProBankBO.AccTypeId);
            cmd.Parameters.AddWithValue("vPAYERCODE", ObjProBankBO.PayerCode);
            cmd.Parameters.AddWithValue("vprovider", ObjProBankBO.ProviderCode);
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
    #endregion
}
