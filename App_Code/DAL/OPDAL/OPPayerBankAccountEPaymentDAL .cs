using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;

/// <summary>
/// Summary description for OPPayerBankAccountEPaymentDAL_
/// </summary>
public class OPPayerBankAccountEPaymentDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    //MASTERBANKBO ObjMBankBO = new MASTERBANKBO();
    #endregion

    #region CONSTRUCTOR
    public OPPayerBankAccountEPaymentDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS  
    public DataTable FillProviderBankAcc(string entitycode,string hospName)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable Gdt = null;
        try
        {
            string hospQry = string.Empty;

            if (hospName.Length > 0)
            {
                hospQry = " and a.HOSPNAME LIKE '%'+ ? +'%'";
            }

            //string query_main = "SELECT * FROM(SELECT a.DCLABCODE,a.DCLABNAME  FROM MASTERDCLAB a,AFFILIATION b WHERE a.DCLABCODE=b.HOSPCODE AND b.TPACODE=? ) a LEFT OUTER JOIN (SELECT a.*,(CONVERT(VARCHAR(10),a.updatedtime,103)+' '+ RIGHT(CONVERT(VARCHAR,a.updatedtime,100),7))updatedtime1,b.ENTITYNAME BANKNAME FROM OP_PROVIDER_BANK a,MASTERBANK b WHERE a.BANKCODE=b.ENTITYCODE AND a.PAYERCODE=? ) b ON (a.DCLABCODE=b.PROVIDERCODE) ORDER BY DCLABNAME ASC";
            string query_main = "SELECT * FROM (SELECT a.HOSPCODE,a.HOSPNAME FROM MASTERHOSPITAL a,CST_AFFILIATION b WHERE a.HOSPCODE=b.PROVIDERCODE " + hospQry + " AND b.PAYERCODE=? And b.SERVICETYPE='OP') a LEFT OUTER JOIN (SELECT a.*,(CONVERT(VARCHAR(10),a.updatedtime,103)+' '+ RIGHT(CONVERT(VARCHAR,a.updatedtime,100),7))updatedtime1,b.ENTITYNAME BANKNAME FROM OP_PROVIDER_BANK a,MASTERBANK b WHERE a.BANKCODE=b.ENTITYCODE AND a.PAYERCODE=?) b ON (a.HOSPCODE=b.PROVIDERCODE) ORDER BY HOSPNAME ASC";
            cmd = new OleDbCommand(query_main, conn);

            if (hospName.Length > 0)
            {
                cmd.Parameters.AddWithValue("vHospCode", hospName);
            }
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
            string sql = "select * from OP_PROVIDER_BANK where PROVIDERCODE= ? and PayerCode=? ";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("vPROVIDERCODE", provider);
            cmd.Parameters.AddWithValue("vPROVIDERCODE", entitycode);
            adpt = new OleDbDataAdapter(cmd);
            StrArray = new string[6] { "", "", "", "", "", "" };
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
            string message = "";
            //if (insert_update.Equals("insert"))
            //{
            //    sql = "INSERT INTO OP_PROVIDER_BANK(BANKCODE,IFSCCODE,ACCTYPE,ACCNO,BENEFICIARY,PRIMARYBANK,PLATFORM,ACCTYPEID,Updatedby,PAYERCODE,PROVIDERCODE,updatedtime) VALUES(?,?,?,?,?,?,?,?,?,?,?,sysdatetime())";
            //    // message = "Provider Bank Account Details has been Saved !!";
            //}
            //else
            //{
            //    sql = "UPDATE OP_PROVIDER_BANK SET BANKCODE=?,IFSCCODE=?,ACCTYPE=?,ACCNO=?,BENEFICIARY=?,PRIMARYBANK=?,PLATFORM=?,ACCTYPEID=?,Updatedby=?,updatedtime=sysdatetime() WHERE PAYERCODE=? and PROVIDERCODE=?";
            //    //  message = "Provider Bank Account Details has been Updated !!";
            //}
            sql = "USP_OP_PROVIDER_BANK_SAVE";
            cmd = new OleDbCommand(sql, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("vBANKCODE", ObjProBankBO.BankCode);
            cmd.Parameters.AddWithValue("vIFSCCODE", ObjProBankBO.IfscCode);
            cmd.Parameters.AddWithValue("vACCTYPE", ObjProBankBO.AccType);
            cmd.Parameters.AddWithValue("vACCNO", ObjProBankBO.AccoNo);
            cmd.Parameters.AddWithValue("vBENEFICIARY", ObjProBankBO.Beneficiary);
            cmd.Parameters.AddWithValue("vPRIMARYBANK", ObjProBankBO.PrimaryBank);
            cmd.Parameters.AddWithValue("vPLATFORM", ObjProBankBO.PlatForm);
            cmd.Parameters.AddWithValue("vACCTYPEID", ObjProBankBO.AccTypeId);
            cmd.Parameters.AddWithValue("vupdatedby", ObjProBankBO.UpdatedBy);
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
