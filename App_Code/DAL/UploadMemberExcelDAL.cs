using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Data.SqlClient;
using System.Data.OleDb;
using System.Collections;
using System.Web.UI.WebControls;


/// <summary>
/// Summary description for UploadMemberExcelDAL
/// </summary>
public class UploadMemberExcelDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["SQLconn2"].ConnectionString);
    OleDbCommand cmd = null;
    DataTable dt = null;
    #endregion
    
    #region CONSTRUCTOR
    public UploadMemberExcelDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public DataTable FillUploadedFiles(string entitycode)
    {
        DataTable EntityDT = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter EntityAdpt = null;
        try
        {
            string selectQuery = "select * from PAYER_UPLOADEXCEL  where entitycode=? AND (FILETYPE='M' or FILETYPE is null) order by uploadtime desc";
            cmd = new OleDbCommand(selectQuery, conn);
            cmd.Parameters.AddWithValue("ventitycode", entitycode);
            EntityAdpt = new OleDbDataAdapter(cmd);
            EntityDT = new DataTable();
            EntityAdpt.Fill(EntityDT);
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
            if (EntityAdpt != null)
            {
                EntityAdpt.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return EntityDT;

    }

    public DataTable UploadMemberExcel(string entitycode)
    {
        DataTable EntityDT = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter EntityAdpt = null;
        try
        {
            string selectQuery = "SELECT ENTITYCODE,EXCELCOL,MAPPINGFIELD,MANDATORY,LTRIM(substring(EXCELCOL,7,datalength(EXCELCOL))) FIELDID,EXCELCOL_HEADER FROM PAYER_EXCELTEMPLATE WHERE ENTITYCODE=? order by CAST(LTRIM(substring(EXCELCOL,7,datalength(EXCELCOL)))as int) asc";
            cmd = new OleDbCommand(selectQuery, conn);
            cmd.Parameters.AddWithValue("ventitycode", entitycode);
            EntityAdpt = new OleDbDataAdapter(cmd);
            EntityDT = new DataTable();
            EntityAdpt.Fill(EntityDT);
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
            if (EntityAdpt != null)
            {
                EntityAdpt.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return EntityDT;

    }

    public DataTable ExcelDt(string qry)
    {
        DataTable EntityDT = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter EntityAdpt = null;
        try
        {          
            cmd = new OleDbCommand(qry, conn);            
            EntityAdpt = new OleDbDataAdapter(cmd);
            EntityDT = new DataTable();
            EntityAdpt.Fill(EntityDT);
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
            if (EntityAdpt != null)
            {
                EntityAdpt.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return EntityDT;

    }

   
    public DataTable Membpolicy()
    {
        DataTable EntityDT = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter EntityAdpt = null;
        try
        {
            string selectQuery = "SELECT * FROM PAYER_MEMBPOLICY WHERE 1=2";
            cmd = new OleDbCommand(selectQuery, conn);
            EntityAdpt = new OleDbDataAdapter(cmd);
            OleDbCommandBuilder cmdBuilder = new OleDbCommandBuilder(EntityAdpt);
            EntityDT = new DataTable();
            EntityAdpt.Fill(EntityDT);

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
            if (EntityAdpt != null)
            {
                EntityAdpt.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return EntityDT;
    }

    public DataTable Memberpolicy()
    {
        DataTable EntityDT = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter EntityAdpt = null;
        try
        {
            string selectQuery = "SELECT * FROM PAYER_MEMEBRPOLICY_INFO WHERE 1=2";
            cmd = new OleDbCommand(selectQuery, conn);
            EntityAdpt = new OleDbDataAdapter(cmd);
            OleDbCommandBuilder cmdBuilder = new OleDbCommandBuilder(EntityAdpt);
            EntityAdpt.UpdateCommand = new OleDbCommand("UPDATE PAYER_MEMEBRPOLICY_INFO SET SUMASSURED=?, TOTALCLAIMAMT=?, REMAMT=?, CLAIMEDAMT=?, PREAUTH=?, PREAUTHOPEN=?, TOTALPREAUTH=?, TOTALPREAUTHOPEN=?, CLAIM=?, CLAIMOPEN=?, TOTALCLAIM=?, TOTALCLAIMOPEN=?, REIMBURSE=?, REIMBURSEOPEN=?, TOTALREIMBURSE=?, TOTALREIMBURSEOPEN=?, UPDATETIME=?, TOTALASKAMT=?, ASKAMT=?, FAMILYTYPE=?, CARDTYPE=?, INSURANCE=?, TPA=?, CARDNO=?, GROUPID=?, GROUPNAME=?, FORMID=?, PREMIUM_AMT=?, ZONENAME=?, BRANCHOFFICE=?, MEMBADDRESS=?, MEMBCONTACT=?, POLAGENT=?, POLNOMINEE=?, NOMINEERELATION=?, VILLAGE=?, POLICYPRODUCT=?, POLICY_SDATE=?, POLICY_CLOSEDATE=?, CASHLESS_AMT=?, REIMBURSE_AMT=?, SPCLAIMS_AMT=?, MEMBERIDS=?, NPS_NO=?, GRADE=? WHERE ENTITYCODE=? AND POLICYNO=?");
            EntityDT = new DataTable();
            EntityAdpt.Fill(EntityDT);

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
            if (EntityAdpt != null)
            {
                EntityAdpt.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return EntityDT;
    }

    public DataTable Membpremium()
    {
        DataTable EntityDT = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter EntityAdpt = null;
        try
        {
            string selectQuery = "SELECT * FROM PAYER_MEMBPREMIUM WHERE 1=2";
            cmd = new OleDbCommand(selectQuery, conn);
            EntityAdpt = new OleDbDataAdapter(cmd);
            OleDbCommandBuilder cmdBuilder = new OleDbCommandBuilder(EntityAdpt);
            EntityDT = new DataTable();
            EntityAdpt.Fill(EntityDT);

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
            if (EntityAdpt != null)
            {
                EntityAdpt.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return EntityDT;
    }

    public DataTable Membmedical()
    {
        DataTable EntityDT = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter EntityAdpt = null;
        try
        {
            string selectQuery = "SELECT MEMBERID FROM PAYER_MEMBMEDICAL WHERE 1=2";
            cmd = new OleDbCommand(selectQuery, conn);
            EntityAdpt = new OleDbDataAdapter(cmd);
            OleDbCommandBuilder cmdBuilder = new OleDbCommandBuilder(EntityAdpt);
            EntityDT = new DataTable();
            EntityAdpt.Fill(EntityDT);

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
            if (EntityAdpt != null)
            {
                EntityAdpt.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return EntityDT;
    }

    public DataTable Membnominee()
    {
        DataTable EntityDT = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter EntityAdpt = null;
        try
        {
            string selectQuery = "SELECT MEMBERID FROM PAYER_MEMBNOMINEE WHERE 1=2";
            cmd = new OleDbCommand(selectQuery, conn);
            EntityAdpt = new OleDbDataAdapter(cmd);
            OleDbCommandBuilder cmdBuilder = new OleDbCommandBuilder(EntityAdpt);
            EntityDT = new DataTable();
            EntityAdpt.Fill(EntityDT);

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
            if (EntityAdpt != null)
            {
                EntityAdpt.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return EntityDT;
    }

    public DataTable Membdependant()
    {
        DataTable EntityDT = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter EntityAdpt = null;
        try
        {
            string selectQuery = "SELECT MEMBERID FROM PAYER_MEMBDEPENDANT WHERE 1=2";
            cmd = new OleDbCommand(selectQuery, conn);
            EntityAdpt = new OleDbDataAdapter(cmd);
            OleDbCommandBuilder cmdBuilder = new OleDbCommandBuilder(EntityAdpt);
            EntityDT = new DataTable();
            EntityAdpt.Fill(EntityDT);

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
            if (EntityAdpt != null)
            {
                EntityAdpt.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return EntityDT;
    }

    public DataTable Membdemographichist()
    {
        DataTable EntityDT = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter EntityAdpt = null;
        try
        {
            string selectQuery = "SELECT * FROM PAYER_MEMBDEMOGRAPHIC_HIST WHERE 1=2";
            cmd = new OleDbCommand(selectQuery, conn);
            EntityAdpt = new OleDbDataAdapter(cmd);
            OleDbCommandBuilder cmdBuilder = new OleDbCommandBuilder(EntityAdpt);
            EntityDT = new DataTable();
            EntityAdpt.Fill(EntityDT);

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
            if (EntityAdpt != null)
            {
                EntityAdpt.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return EntityDT;
    }

    public DataTable MembPolicyhist()
    {
        DataTable EntityDT = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter EntityAdpt = null;
        try
        {
            string selectQuery = "SELECT * FROM PAYER_MEMBPOLICY_HIST WHERE 1=2";
            cmd = new OleDbCommand(selectQuery, conn);
            EntityAdpt = new OleDbDataAdapter(cmd);
            OleDbCommandBuilder cmdBuilder = new OleDbCommandBuilder(EntityAdpt);
            EntityDT = new DataTable();
            EntityAdpt.Fill(EntityDT);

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
            if (EntityAdpt != null)
            {
                EntityAdpt.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return EntityDT;
    }

    public DataTable MembPremiumhist()
    {
        DataTable EntityDT = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter EntityAdpt = null;
        try
        {
            string selectQuery = "SELECT * FROM PAYER_MEMBPREMIUM_HIST WHERE 1=2";
            cmd = new OleDbCommand(selectQuery, conn);
            EntityAdpt = new OleDbDataAdapter(cmd);
            OleDbCommandBuilder cmdBuilder = new OleDbCommandBuilder(EntityAdpt);
            EntityDT = new DataTable();
            EntityAdpt.Fill(EntityDT);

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
            if (EntityAdpt != null)
            {
                EntityAdpt.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return EntityDT;
    }

    public DataTable MemberMedicalhist()
    {
        DataTable EntityDT = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter EntityAdpt = null;
        try
        {
            string selectQuery = "SELECT * FROM PAYER_MEMBMEDICAL_HIST WHERE 1=2";
            cmd = new OleDbCommand(selectQuery, conn);
            EntityAdpt = new OleDbDataAdapter(cmd);
            OleDbCommandBuilder cmdBuilder = new OleDbCommandBuilder(EntityAdpt);
            EntityDT = new DataTable();
            EntityAdpt.Fill(EntityDT);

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
            if (EntityAdpt != null)
            {
                EntityAdpt.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return EntityDT;
    }

    public DataTable Membnomineehist()
    {
        DataTable EntityDT = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter EntityAdpt = null;
        try
        {
            string selectQuery = "SELECT MEMBERID,hid FROM PAYER_MEMBNOMINEE_HIST WHERE 1=2";
            cmd = new OleDbCommand(selectQuery, conn);
            EntityAdpt = new OleDbDataAdapter(cmd);
            OleDbCommandBuilder cmdBuilder = new OleDbCommandBuilder(EntityAdpt);
            EntityDT = new DataTable();
            EntityAdpt.Fill(EntityDT);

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
            if (EntityAdpt != null)
            {
                EntityAdpt.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return EntityDT;
    }

    public DataTable Membdependanthist()
    {
        DataTable EntityDT = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter EntityAdpt = null;
        try
        {
            string selectQuery = "SELECT MEMBERID,hid FROM PAYER_MEMBDEPENDANT_HIST WHERE 1=2";
            cmd = new OleDbCommand(selectQuery, conn);
            EntityAdpt = new OleDbDataAdapter(cmd);
            OleDbCommandBuilder cmdBuilder = new OleDbCommandBuilder(EntityAdpt);
            EntityDT = new DataTable();
            EntityAdpt.Fill(EntityDT);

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
            if (EntityAdpt != null)
            {
                EntityAdpt.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return EntityDT;
    }
    
    public DataTable MemInvalidData(string qry)
    {
        DataTable EntityDT = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter EntityAdpt = null;
        try
        {
            cmd = new OleDbCommand(qry, conn);
            EntityAdpt = new OleDbDataAdapter(cmd);
            OleDbCommandBuilder cmdBuilder = new OleDbCommandBuilder(EntityAdpt);
            EntityDT = new DataTable();
            EntityAdpt.Fill(EntityDT);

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
            if (EntityAdpt != null)
            {
                EntityAdpt.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return EntityDT;
    }

    public DataTable GetMemberid(string qry)
    {
        DataTable EntityDT = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter EntityAdpt = null;
        try
        {
            cmd = new OleDbCommand(qry, conn);
            EntityAdpt = new OleDbDataAdapter(cmd);
            OleDbCommandBuilder cmdBuilder = new OleDbCommandBuilder(EntityAdpt);
            EntityDT = new DataTable();
            EntityAdpt.Fill(EntityDT);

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
            if (EntityAdpt != null)
            {
                EntityAdpt.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return EntityDT;
    }

    public void BulkUpload(DataTable Dt)
    {
        SqlCommand affcmd = null;
        try
        {
            conn1.Open();
            affcmd = new SqlCommand();
            affcmd.Connection = conn1;
            affcmd.CommandText = "PPN_BULKMEMPOL_INSUPDATE";
            affcmd.CommandType = CommandType.StoredProcedure;
            SqlParameter param = affcmd.Parameters.AddWithValue("@CURSOR", SqlDbType.Structured);
            param.Value = Dt;          
            affcmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
            if (affcmd != null) { affcmd.Dispose(); }     
        }
    }

    public void UploadExcel(string entitycode, string filename, string uploadedby, int membersize)
    {
        OleDbCommand cmd = null;
        string sql = "";
        try
        {
            sql = "insert into PAYER_UPLOADEXCEL(ENTITYCODE,FILENAME,UPLOADTIME,uploadedby,MEMBERSIZE,FILETYPE) values(?,?,sysdatetime(),?,?,'M')";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vENTITY_CODE", entitycode);
            cmd.Parameters.AddWithValue("@FILENAME", filename);
            cmd.Parameters.AddWithValue("@vuploadedby", uploadedby);
            cmd.Parameters.AddWithValue("@vmembersize", membersize);
            conn.Open();
            cmd.ExecuteNonQuery();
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

    public ArrayList  CreateDBStructure()
    {
        string selectQuery = "";
        ArrayList objArrayList = new ArrayList();
        OleDbCommand cmd = null;
        OleDbCommand cmd1 = null;
        OleDbCommand cmd2 = null;
        OleDbCommand cmd3 = null;
        OleDbCommand cmd4 = null;
        OleDbCommand cmd5 = null;
        OleDbCommand cmd6 = null;
        OleDbCommand cmd7 = null;
        OleDbCommand cmd8 = null;
        OleDbCommand cmd9 = null;
        OleDbCommand cmd10 = null;
        OleDbCommand cmd11 = null;
        OleDbCommand cmd12 = null;
        OleDbDataAdapter ValidAdpt = null;
        OleDbDataAdapter ValidAdpt1 = null;
        OleDbDataAdapter ValidAdpt2 = null;
        OleDbDataAdapter ValidAdpt3 = null;
        OleDbDataAdapter ValidAdpt4 = null;
        OleDbDataAdapter ValidAdpt5 = null;
        OleDbDataAdapter ValidAdptH = null;
        OleDbDataAdapter ValidAdptH1 = null;
        OleDbDataAdapter ValidAdptH2 = null;
        OleDbDataAdapter ValidAdptH3 = null;
        OleDbDataAdapter ValidAdptH4 = null;
        OleDbDataAdapter ValidAdptH5 = null;
        OleDbDataAdapter ValidAdpt11 = null;
        OleDbDataAdapter ValidAdpt12 = null;
        try
        {
           // conn.Open();
            selectQuery = "SELECT * FROM PAYER_MEMBDEMOGRAPHIC WHERE 1=2";
            cmd = new OleDbCommand(selectQuery, conn);
            ValidAdpt = new OleDbDataAdapter(cmd);
            OleDbCommandBuilder cmdBuilder = new OleDbCommandBuilder(ValidAdpt);
            DataTable ValidDt = new DataTable();
            ValidAdpt.Fill(ValidDt);
            objArrayList.Add(ValidDt);
            //conn.Close();

           // conn.Open();
            selectQuery = "SELECT * FROM PAYER_MEMBPOLICY WHERE 1=2";
            cmd1 = new OleDbCommand(selectQuery, conn);
            ValidAdpt1 = new OleDbDataAdapter(cmd1);
            OleDbCommandBuilder cmdBuilder1 = new OleDbCommandBuilder(ValidAdpt1);
            DataTable ValidDt1 = new DataTable();
            ValidAdpt1.Fill(ValidDt1);
            objArrayList.Add(ValidDt1);
           // conn.Close();

            selectQuery = "SELECT * FROM PAYER_MEMEBRPOLICY_INFO WHERE 1=2";
            cmd12 = new OleDbCommand(selectQuery, conn);
            ValidAdpt12 = new OleDbDataAdapter(cmd12);
            OleDbCommandBuilder cmdBuilder11 = new OleDbCommandBuilder(ValidAdpt12);
            ValidAdpt12.UpdateCommand = new OleDbCommand("UPDATE PAYER_MEMEBRPOLICY_INFO SET SUMASSURED=?, TOTALCLAIMAMT=?, REMAMT=?, CLAIMEDAMT=?, PREAUTH=?, PREAUTHOPEN=?, TOTALPREAUTH=?, TOTALPREAUTHOPEN=?, CLAIM=?, CLAIMOPEN=?, TOTALCLAIM=?, TOTALCLAIMOPEN=?, REIMBURSE=?, REIMBURSEOPEN=?, TOTALREIMBURSE=?, TOTALREIMBURSEOPEN=?, UPDATETIME=?, TOTALASKAMT=?, ASKAMT=?, FAMILYTYPE=?, CARDTYPE=?, INSURANCE=?, TPA=:current_TPA_param24, CARDNO=?, GROUPID=?, GROUPNAME=?, FORMID=?, PREMIUM_AMT=?, ZONENAME=?, BRANCHOFFICE=?, MEMBADDRESS=?, MEMBCONTACT=?, POLAGENT=?, POLNOMINEE=?, NOMINEERELATION=?, VILLAGE=?, POLICYPRODUCT=?, POLICY_SDATE=?, POLICY_CLOSEDATE=?, CASHLESS_AMT=?, REIMBURSE_AMT=?, SPCLAIMS_AMT=?, MEMBERIDS=?, NPS_NO=?, GRADE=? WHERE ENTITYCODE=? AND POLICYNO=?");
            DataTable ValidDt11 = new DataTable();
            ValidAdpt12.Fill(ValidDt11);
            objArrayList.Add(ValidDt11);

            //conn.Open();
            selectQuery = "SELECT * FROM PAYER_MEMBPREMIUM WHERE 1=2";
            cmd2 = new OleDbCommand(selectQuery, conn);
            ValidAdpt2 = new OleDbDataAdapter(cmd2);
            OleDbCommandBuilder cmdBuilder2 = new OleDbCommandBuilder(ValidAdpt2);
            DataTable ValidDt2 = new DataTable();
            ValidAdpt2.Fill(ValidDt2);
            objArrayList.Add(ValidDt2);
            //conn.Close();

            //conn.Open();
            selectQuery = "SELECT MEMBERID FROM PAYER_MEMBMEDICAL WHERE 1=2";
            cmd3 = new OleDbCommand(selectQuery, conn);
            ValidAdpt3 = new OleDbDataAdapter(cmd3);
            OleDbCommandBuilder cmdBuilder3 = new OleDbCommandBuilder(ValidAdpt3);
            DataTable ValidDt3 = new DataTable();
            ValidAdpt2.Fill(ValidDt3);
            objArrayList.Add(ValidDt3);
           // conn.Close();

            //conn.Open();
            selectQuery = "SELECT MEMBERID FROM PAYER_MEMBNOMINEE WHERE 1=2";
            cmd4 = new OleDbCommand(selectQuery, conn);
            ValidAdpt4 = new OleDbDataAdapter(cmd4);
            OleDbCommandBuilder cmdBuilder4 = new OleDbCommandBuilder(ValidAdpt4);
            DataTable ValidDt4 = new DataTable();
            ValidAdpt2.Fill(ValidDt4);
            objArrayList.Add(ValidDt4);
           // conn.Close();

           // conn.Open();
             selectQuery = "SELECT MEMBERID FROM PAYER_MEMBDEPENDANT WHERE 1=2";
            cmd5 = new OleDbCommand(selectQuery, conn);
            ValidAdpt5 = new OleDbDataAdapter(cmd5);
            OleDbCommandBuilder cmdBuilder5 = new OleDbCommandBuilder(ValidAdpt5);
            DataTable ValidDt5 = new DataTable();
            ValidAdpt2.Fill(ValidDt5);
            objArrayList.Add(ValidDt5);
           // conn.Close();

           // conn.Open();
             selectQuery = "SELECT * FROM PAYER_MEMBDEMOGRAPHIC_HIST WHERE 1=2";
            cmd6 = new OleDbCommand(selectQuery, conn);
            ValidAdptH = new OleDbDataAdapter(cmd6);
            OleDbCommandBuilder cmdBuilderH = new OleDbCommandBuilder(ValidAdptH);
            DataTable ValidDtH = new DataTable();
            ValidAdptH.Fill(ValidDtH);
            objArrayList.Add(ValidDtH);
            //conn.Close();

            //conn.Open();
            selectQuery = "SELECT * FROM PAYER_MEMBPOLICY_HIST WHERE 1=2";
            cmd7 = new OleDbCommand(selectQuery, conn);
            ValidAdptH1 = new OleDbDataAdapter(cmd7);
            OleDbCommandBuilder cmdBuilderH1 = new OleDbCommandBuilder(ValidAdptH1);
            DataTable ValidDtH1 = new DataTable();
            ValidAdptH1.Fill(ValidDtH1);
            objArrayList.Add(ValidDtH1);
           // conn.Close();

            //conn.Open();
            selectQuery = "SELECT * FROM PAYER_MEMBPREMIUM_HIST WHERE 1=2";
            cmd8 = new OleDbCommand(selectQuery, conn);
            ValidAdptH2 = new OleDbDataAdapter(cmd8);
            OleDbCommandBuilder cmdBuilderH2 = new OleDbCommandBuilder(ValidAdptH2);
            DataTable ValidDtH2 = new DataTable();
            ValidAdptH2.Fill(ValidDtH2);
            objArrayList.Add(ValidDtH2);
            //conn.Close();

            //conn.Open();
            selectQuery = "SELECT MEMBERID,hid FROM PAYER_MEMBMEDICAL_HIST WHERE 1=2";
            cmd9 = new OleDbCommand(selectQuery, conn);
            ValidAdptH3 = new OleDbDataAdapter(cmd9);
            OleDbCommandBuilder cmdBuilderH3 = new OleDbCommandBuilder(ValidAdptH3);
            DataTable ValidDtH3 = new DataTable();
            ValidAdptH3.Fill(ValidDtH3);
            objArrayList.Add(ValidDtH3);
           // conn.Close();

           // conn.Open();
            selectQuery = "SELECT MEMBERID,hid FROM PAYER_MEMBNOMINEE_HIST WHERE 1=2";
            cmd10 = new OleDbCommand(selectQuery, conn);
            ValidAdptH4 = new OleDbDataAdapter(cmd10);
            OleDbCommandBuilder cmdBuilderH4 = new OleDbCommandBuilder(ValidAdptH4);
            DataTable ValidDtH4 = new DataTable();
            ValidAdptH4.Fill(ValidDtH4);
            objArrayList.Add(ValidDtH4);
            //conn.Close();

            //conn.Open();
            selectQuery = "SELECT MEMBERID,hid FROM PAYER_MEMBDEPENDANT_HIST WHERE 1=2";
            cmd11 = new OleDbCommand(selectQuery, conn);
            ValidAdptH5 = new OleDbDataAdapter(cmd11);
            OleDbCommandBuilder cmdBuilderH5 = new OleDbCommandBuilder(ValidAdptH5);
            DataTable ValidDtH5 = new DataTable();
            ValidAdptH5.Fill(ValidDtH5);
            objArrayList.Add(ValidDtH5);
            //conn.Close();

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (cmd1 != null) { cmd1.Dispose(); }
            if (cmd2 != null) { cmd2.Dispose(); }
            if (cmd3 != null) { cmd3.Dispose(); }
            if (cmd4 != null) { cmd4.Dispose(); }
            if (cmd5 != null) { cmd5.Dispose(); }
            if (cmd6 != null) { cmd6.Dispose(); }
            if (cmd7 != null) { cmd7.Dispose(); }
            if (cmd8 != null) { cmd8.Dispose(); }
            if (cmd9 != null) { cmd9.Dispose(); }
            if (cmd10 != null) { cmd10.Dispose(); }
            if (cmd11 != null) { cmd11.Dispose(); }

            if (ValidAdpt != null) { ValidAdpt.Dispose(); }
            if (ValidAdpt1 != null) { ValidAdpt1.Dispose(); }
            if (ValidAdpt2 != null) { ValidAdpt2.Dispose(); }
            if (ValidAdpt3 != null) { ValidAdpt3.Dispose(); }
            if (ValidAdpt4 != null) { ValidAdpt4.Dispose(); }
            if (ValidAdpt5 != null) { ValidAdpt5.Dispose(); }
            if (ValidAdptH != null) { ValidAdptH.Dispose(); }
            if (ValidAdptH1 != null) { ValidAdptH1.Dispose(); }
            if (ValidAdptH2 != null) { ValidAdptH2.Dispose(); }
            if (ValidAdptH3 != null) { ValidAdptH3.Dispose(); }
            if (ValidAdptH4 != null) { ValidAdptH4.Dispose(); }
            if (ValidAdptH5 != null) { ValidAdptH5.Dispose(); }

            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }

        }
        return objArrayList;
    }

    public void SaveExcelData(DataTable ValidDt,DataTable ValidDt1,DataTable ValidDt2,DataTable ValidDt3,DataTable ValidDt4,DataTable ValidDt5,DataTable ValidDtH,DataTable ValidDtH1,
       DataTable  ValidDtH2, DataTable ValidDtH3,DataTable ValidDtH4,DataTable ValidDtH5)
    {
        try
        {
            String sql = string.Empty;

            sql = "SELECT * FROM PAYER_MEMBDEMOGRAPHIC WHERE 1=2";
            OleDbDataAdapter ValidAdpt = new OleDbDataAdapter(sql, conn);
            OleDbCommandBuilder cmdBuilder = new OleDbCommandBuilder(ValidAdpt);

            sql = "SELECT * FROM PAYER_MEMBPOLICY WHERE 1=2";
            OleDbDataAdapter ValidAdpt1 = new OleDbDataAdapter(sql, conn);
            OleDbCommandBuilder cmdBuilder1 = new OleDbCommandBuilder(ValidAdpt1);

            sql = "SELECT * FROM PAYER_MEMBPREMIUM WHERE 1=2";
            OleDbDataAdapter ValidAdpt2 = new OleDbDataAdapter(sql, conn);
            OleDbCommandBuilder cmdBuilder2 = new OleDbCommandBuilder(ValidAdpt2);

            sql = "SELECT MEMBERID FROM PAYER_MEMBMEDICAL WHERE 1=2";
            OleDbDataAdapter ValidAdpt3 = new OleDbDataAdapter(sql, conn);
            OleDbCommandBuilder cmdBuilder3 = new OleDbCommandBuilder(ValidAdpt3);

            sql = "SELECT MEMBERID FROM PAYER_MEMBNOMINEE WHERE 1=2";
            OleDbDataAdapter ValidAdpt4 = new OleDbDataAdapter(sql, conn);
            OleDbCommandBuilder cmdBuilder4 = new OleDbCommandBuilder(ValidAdpt4);

            sql = "SELECT MEMBERID FROM PAYER_MEMBDEPENDANT WHERE 1=2";
            OleDbDataAdapter ValidAdpt5 = new OleDbDataAdapter(sql, conn);
            OleDbCommandBuilder cmdBuilder5 = new OleDbCommandBuilder(ValidAdpt5);

            sql = "SELECT * FROM PAYER_MEMBDEMOGRAPHIC_HIST WHERE 1=2";
            OleDbDataAdapter ValidAdptH = new OleDbDataAdapter(sql, conn);
            OleDbCommandBuilder cmdBuilderH = new OleDbCommandBuilder(ValidAdptH);

            sql = "SELECT * FROM PAYER_MEMBPOLICY_HIST WHERE 1=2";
            OleDbDataAdapter ValidAdptH1 = new OleDbDataAdapter(sql, conn);
            OleDbCommandBuilder cmdBuilderH1 = new OleDbCommandBuilder(ValidAdptH1);

            sql = "SELECT * FROM PAYER_MEMBPREMIUM_HIST WHERE 1=2";
            OleDbDataAdapter ValidAdptH2 = new OleDbDataAdapter(sql, conn);
            OleDbCommandBuilder cmdBuilderH2 = new OleDbCommandBuilder(ValidAdptH2);

            sql = "SELECT MEMBERID,hid FROM PAYER_MEMBMEDICAL_HIST WHERE 1=2";
            OleDbDataAdapter ValidAdptH3 = new OleDbDataAdapter(sql, conn);
            OleDbCommandBuilder cmdBuilderH3 = new OleDbCommandBuilder(ValidAdptH3);

            sql = "SELECT MEMBERID,hid FROM PAYER_MEMBNOMINEE_HIST WHERE 1=2";
            OleDbDataAdapter ValidAdptH4 = new OleDbDataAdapter(sql, conn);
            OleDbCommandBuilder cmdBuilderH4 = new OleDbCommandBuilder(ValidAdptH4);

            sql = "SELECT MEMBERID,hid FROM PAYER_MEMBDEPENDANT_HIST WHERE 1=2";
            OleDbDataAdapter ValidAdptH5 = new OleDbDataAdapter(sql, conn);
            OleDbCommandBuilder cmdBuilderH5 = new OleDbCommandBuilder(ValidAdptH5);

            ValidAdpt.Update(ValidDt);
            ValidAdpt1.Update(ValidDt1);
            ValidAdpt2.Update(ValidDt2);
            ValidAdpt3.Update(ValidDt3);
            ValidAdpt4.Update(ValidDt4);
            ValidAdpt5.Update(ValidDt5);

            ValidAdptH.Update(ValidDtH);
            ValidAdptH1.Update(ValidDtH1);
            ValidAdptH2.Update(ValidDtH2);
            ValidAdptH3.Update(ValidDtH3);
            ValidAdptH4.Update(ValidDtH4);
            ValidAdptH5.Update(ValidDtH5);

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
        }
    }
       #endregion
}
