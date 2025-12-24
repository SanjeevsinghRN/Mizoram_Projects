using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;
using System.Globalization;
using System.Collections;


/// <summary>
/// Summary description for Banks
/// </summary>
public class BanksDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    MASTERBANKBO ObjMBankBO = new MASTERBANKBO();
    LABSYNC_ENTITIESBO ObjLabBO = new LABSYNC_ENTITIESBO();
    #endregion

    #region CONSTRUCTOR
    public BanksDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS

    public DataTable Fillbankdetails(string serachkey)
    {

        string conquery = "";
        string query_main = "";
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable globalDataTable = new DataTable();
        try
        {
            if (serachkey.Length > 2)
            {
                conquery = conquery + " and ( UPPER(ENTITYNAME) like '%'+?+'%' or UPPER(a.ENTITYCODE) like '%'+?+'%' OR UPPER(LOC) like '%'+?+'%' OR UPPER(EMAIL) like '%'+?+'%') ";
            }
                query_main = " SELECT ENTITYNAME,a.ENTITYCODE,ENTITYTYPE,LOC,PHONE1,EMAIL FROM MASTERBANK a,LABSYNC_ENTITIES b where a.ENTITYCODE=b.ENTITYCODE ";
                query_main = query_main + conquery + " order by ENTITYNAME asc";
                cmd = new OleDbCommand(query_main, conn);

                cmd.Parameters.AddWithValue("@param1", serachkey);
                cmd.Parameters.AddWithValue("@param2", serachkey);
                cmd.Parameters.AddWithValue("@param3", serachkey);
                cmd.Parameters.AddWithValue("@param4", serachkey);

                adpt = new OleDbDataAdapter(cmd);
                adpt.Fill(globalDataTable);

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
            if (adpt != null)
            {
                adpt.Dispose();
            }
        }
        return globalDataTable;
    }

    public ArrayList FillEntityDetails(string EntityCode, string EntityType)
    {
        string query_main = "";
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable dt = new DataTable();
        ArrayList BoArray = new ArrayList();
        try
        {
            query_main = " SELECT a.*,b.COUNTRY,b.INDUSTRY,b.SUBINDUSTRY,PANNO,TANNO,TAXREGNO,ALTCONTACTNO,ALTEMAILID,ALTADDRESS  FROM MASTERBANK a LEFT OUTER JOIN LABSYNC_ENTITIES b ON(a.ENTITYCODE=b.ENTITYCODE) WHERE a.entitycode=? AND b.entitytype=? ";

            cmd = new OleDbCommand(query_main, conn);
            cmd.Parameters.AddWithValue("@ventitycode", EntityCode);
            cmd.Parameters.AddWithValue("@ventitytype", EntityType);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dt);
            if (dt.Rows.Count > 0)
            {

                ObjMBankBO.EntityName = dt.Rows[0]["entityname"].ToString();
                ObjMBankBO.Hno = dt.Rows[0]["HNO"].ToString();
                ObjMBankBO.Loc = dt.Rows[0]["LOC"].ToString();
                ObjMBankBO.AreaCode =Convert.ToInt64(dt.Rows[0]["AREACODE"]);
                ObjMBankBO.Street = dt.Rows[0]["STREET"].ToString();
                ObjMBankBO.Phon1 = dt.Rows[0]["PHONE1"].ToString();
                ObjMBankBO.Phon2 = dt.Rows[0]["PHONE2"].ToString();
                ObjMBankBO.Fax = dt.Rows[0]["FAX"].ToString();
                ObjMBankBO.Email = dt.Rows[0]["EMAIL"].ToString();
                ObjMBankBO.WebAddress = dt.Rows[0]["WEBADDRESS"].ToString();

                ObjLabBO.Country = dt.Rows[0]["COUNTRY"].ToString();
                ObjLabBO.Industry = dt.Rows[0]["INDUSTRY"].ToString();
                ObjLabBO.SubIndustry = dt.Rows[0]["SUBINDUSTRY"].ToString();
                ObjLabBO.PanNo = dt.Rows[0]["PANNO"].ToString();
                ObjLabBO.Tanno = dt.Rows[0]["TANNO"].ToString();
                ObjLabBO.TaxRegNo = dt.Rows[0]["TAXREGNO"].ToString();
                ObjLabBO.AltContactno = dt.Rows[0]["ALTCONTACTNO"].ToString();
                ObjLabBO.AltEmailId = dt.Rows[0]["ALTEMAILID"].ToString();
                ObjLabBO.AltAddress = dt.Rows[0]["ALTADDRESS"].ToString();
                BoArray.Add(ObjLabBO);
                BoArray.Add(ObjMBankBO);
            }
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
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }
            //if (dt != null)
            //{
            //    dt.Dispose();
            //}
        }
        return BoArray;
    }

    //public void BtnSaveEdit(MASTERBANKBO ObjMBankBO, LABSYNC_ENTITIESBO ObjLabBO, string Falg)
    //{
    //    OleDbCommand cmd2 = null;
    //    OleDbDataReader odr = null;
    //    OleDbCommand cmd = null;
    //    string code = "";
    //    try
    //    {
    //        cmd = new OleDbCommand("BANKSAVEEDIT", conn);
    //        cmd.CommandType = CommandType.StoredProcedure;

    //        if (Falg.Equals("Save"))
    //        {
    //            cmd.Parameters.AddWithValue("@vflag", "INSERT");
    //            cmd.Parameters.AddWithValue("@ENTITYCODE", "");
    //        }
    //        else
    //        {
    //            cmd.Parameters.AddWithValue("@vflag", "UPDATE");
    //            cmd.Parameters.AddWithValue("@ENTITYCODE", ObjMBankBO.EntityCode);
    //        }
    //        cmd.Parameters.AddWithValue("@vENTITYNAME", ObjMBankBO.EntityName);
    //        cmd.Parameters.AddWithValue("@vADDRESS", ObjMBankBO.Hno);
    //        cmd.Parameters.AddWithValue("@vSTREET", ObjMBankBO.Street);
    //        cmd.Parameters.AddWithValue("@vLOC", ObjMBankBO.Loc);
    //        cmd.Parameters.AddWithValue("@vPINCODE", ObjMBankBO.AreaCode);
    //        cmd.Parameters.AddWithValue("@vPHONE", ObjMBankBO.Phon1);
    //        cmd.Parameters.AddWithValue("@vMOBILE", ObjMBankBO.Phon2);
    //        cmd.Parameters.AddWithValue("@vFAX", ObjMBankBO.Fax);
    //        cmd.Parameters.AddWithValue("@vEMAIL", ObjMBankBO.Email);
    //        cmd.Parameters.AddWithValue("@vWEBADDRESS", ObjMBankBO.WebAddress);
    //        cmd.Parameters.AddWithValue("@vBANKID", "");
    //        cmd.Parameters.AddWithValue("@vISSMS", "N");

    //        cmd.Parameters.AddWithValue("@vENTITYTYPE", ObjLabBO.EntityType);
    //        cmd.Parameters.AddWithValue("@vCOUNTRY", ObjLabBO.Country);
    //        cmd.Parameters.AddWithValue("@vIndustry", ObjLabBO.Industry);
    //        cmd.Parameters.AddWithValue("@vSubIndustry", ObjLabBO.SubIndustry);
    //        cmd.Parameters.AddWithValue("@vPANNO", ObjLabBO.PanNo);
    //        cmd.Parameters.AddWithValue("@vTANNO", ObjLabBO.Tanno);
    //        cmd.Parameters.AddWithValue("@vTAXREGNO", ObjLabBO.TaxRegNo);
    //        cmd.Parameters.AddWithValue("@vALTCONTACTNO", ObjLabBO.AltContactno);
    //        cmd.Parameters.AddWithValue("@vALTEMAILID", ObjLabBO.AltEmailId);
    //        cmd.Parameters.AddWithValue("@vALTADDRESS", ObjLabBO.AltAddress);
    //        cmd.Parameters.AddWithValue("@vSTATUS", "Y");


    //        conn.Open();
    //        cmd.ExecuteNonQuery();
    //        conn.Close();
    //        isupdate = true;
    //        string msg = LblEntityType.Text + " " + entityname + " Has Been Updated !!";
    //        Session["msg"] = msg;
    //        Application["AllBank"] = Helper.GetALLBank();

    //    }

    //    catch (Exception ex)
    //    {
    //    }
    //}

    public void BtnSaveEdit(MASTERBANKBO ObjMBankBO, LABSYNC_ENTITIESBO ObjLabBO, string Flag)
    {
        OleDbCommand cmd2 = null;
        OleDbDataReader odr = null;
        OleDbCommand cmd = null;
        OleDbCommand cmd1 = null;
        string insertQuery = "";
        string insertQuery1 = "";
        CultureInfo culture = new CultureInfo("ru-RU");
        string code = "";
        try
        {
            string sql = " select 'F_' + ISNULL(CAST(sysdb.ssma_oracle.db_get_next_sequence_value(N'HSPRINT', N'dbo', N'LABSYNC_ENTITYSEQ') AS nvarchar(max)), '') as v_entitycode ";
            cmd2 = new OleDbCommand(sql, conn);
            conn.Open();
            odr = cmd2.ExecuteReader();
            if (odr.Read())
            {
                if (odr["v_entitycode"].ToString().Trim().Length > 0)
                {
                    code = odr["v_entitycode"].ToString();
                }
            }

            if (Flag.Equals("Save"))
            {
                insertQuery = " INSERT INTO MASTERBANK (ENTITYNAME,HNO,STREET,LOC,AREACODE,PHONE1,PHONE2,FAX,EMAIL,WEBADDRESS,ENTRYDT,BANKID,ISSMS,ENTITYCODE) VALUES(?,?,?,?,?,?,?,?,?,?,?,?,?,?)";
                insertQuery1 = " INSERT INTO LABSYNC_ENTITIES (ENTITYTYPE,COUNTRY,INDUSTRY,SUBINDUSTRY,PANNO,TANNO,TAXREGNO,ALTCONTACTNO,ALTEMAILID,ALTADDRESS,STATUS,ENTITYCODE) VALUES(?,?,?,?,?,?,?,?,?,?,?,?)";
            }
            else
            {
                insertQuery = " UPDATE MASTERBANK SET ENTITYNAME=?,HNO=?,STREET=?,LOC=?,AREACODE=?,PHONE1=?,PHONE2=?,FAX=?,EMAIL=?,WEBADDRESS=?,ENTRYDT=?,BANKID=?,ISSMS=? WHERE ENTITYCODE=? ";
                insertQuery1 = " UPDATE LABSYNC_ENTITIES SET ENTITYTYPE=?,COUNTRY=?,INDUSTRY=?,SUBINDUSTRY=?,PANNO=?,TANNO=?,TAXREGNO=?,ALTCONTACTNO=?,ALTEMAILID=?,ALTADDRESS=?,STATUS=? WHERE ENTITYCODE=? ";
            }
             cmd = new OleDbCommand(insertQuery, conn);
             cmd1 = new OleDbCommand(insertQuery1, conn);
            if (Flag.Equals("Save"))
            {
                //insert MASTERBANK table
                cmd.Parameters.AddWithValue("@vENTITYNAME", ObjMBankBO.EntityName);
                cmd.Parameters.AddWithValue("@vADDRESS", ObjMBankBO.Hno);
                cmd.Parameters.AddWithValue("@vSTREET", ObjMBankBO.Street);
                cmd.Parameters.AddWithValue("@vLOC", ObjMBankBO.Loc);
                cmd.Parameters.AddWithValue("@vPINCODE", ObjMBankBO.AreaCode);
                cmd.Parameters.AddWithValue("@vPHONE", ObjMBankBO.Phon1);
                cmd.Parameters.AddWithValue("@vMOBILE", ObjMBankBO.Phon2);
                cmd.Parameters.AddWithValue("@vFAX", ObjMBankBO.Fax);
                cmd.Parameters.AddWithValue("@vEMAIL", ObjMBankBO.Email);
                cmd.Parameters.AddWithValue("@vWEBADDRESS", ObjMBankBO.WebAddress);
                cmd.Parameters.AddWithValue("@ENTRYDT", DateTime.Now.ToString("MM/dd/yyyy hh:m:sstt"));
                cmd.Parameters.AddWithValue("@vBANKID", "");
                cmd.Parameters.AddWithValue("@vISSMS", "N");
                cmd.Parameters.AddWithValue("@ENTITYCODE", code);

                //insert LABSYNC_ENTITIES table
                cmd1.Parameters.AddWithValue("@vENTITYTYPE", ObjLabBO.EntityType);
                cmd1.Parameters.AddWithValue("@vCOUNTRY", ObjLabBO.Country);
                cmd1.Parameters.AddWithValue("@vIndustry", ObjLabBO.Industry);
                cmd1.Parameters.AddWithValue("@vSubIndustry", ObjLabBO.SubIndustry);
                cmd1.Parameters.AddWithValue("@vPANNO", ObjLabBO.PanNo);
                cmd1.Parameters.AddWithValue("@vTANNO", ObjLabBO.Tanno);
                cmd1.Parameters.AddWithValue("@vTAXREGNO", ObjLabBO.TaxRegNo);
                cmd1.Parameters.AddWithValue("@vALTCONTACTNO", ObjLabBO.AltContactno);
                cmd1.Parameters.AddWithValue("@vALTEMAILID", ObjLabBO.AltEmailId);
                cmd1.Parameters.AddWithValue("@vALTADDRESS", ObjLabBO.AltAddress);
                cmd1.Parameters.AddWithValue("@vSTATUS", "Y");
                cmd1.Parameters.AddWithValue("@ENTITYCODE", code);
            }
            else
            {
                //Update MASTERBANK table
                cmd.Parameters.AddWithValue("@vENTITYNAME", ObjMBankBO.EntityName);
                cmd.Parameters.AddWithValue("@vADDRESS", ObjMBankBO.Hno);
                cmd.Parameters.AddWithValue("@vSTREET", ObjMBankBO.Street);
                cmd.Parameters.AddWithValue("@vLOC", ObjMBankBO.Loc);
                cmd.Parameters.AddWithValue("@vPINCODE", ObjMBankBO.AreaCode);
                cmd.Parameters.AddWithValue("@vPHONE", ObjMBankBO.Phon1);
                cmd.Parameters.AddWithValue("@vMOBILE", ObjMBankBO.Phon2);
                cmd.Parameters.AddWithValue("@vFAX", ObjMBankBO.Fax);
                cmd.Parameters.AddWithValue("@vEMAIL", ObjMBankBO.Email);
                cmd.Parameters.AddWithValue("@vWEBADDRESS", ObjMBankBO.WebAddress);
                cmd.Parameters.AddWithValue("@ENTRYDT", DateTime.Now.ToString("MM/dd/yyyy hh:m:sstt"));
                cmd.Parameters.AddWithValue("@vBANKID", "");
                cmd.Parameters.AddWithValue("@vISSMS", "N");
                cmd.Parameters.AddWithValue("@ENTITYCODE", ObjMBankBO.EntityCode);

                //Update LABSYNC_ENTITIES table
                cmd1.Parameters.AddWithValue("@vENTITYTYPE", ObjLabBO.EntityType);
                cmd1.Parameters.AddWithValue("@vCOUNTRY", ObjLabBO.Country);
                cmd1.Parameters.AddWithValue("@vIndustry", ObjLabBO.Industry);
                cmd1.Parameters.AddWithValue("@vSubIndustry", ObjLabBO.SubIndustry);
                cmd1.Parameters.AddWithValue("@vPANNO", ObjLabBO.PanNo);
                cmd1.Parameters.AddWithValue("@vTANNO", ObjLabBO.Tanno);
                cmd1.Parameters.AddWithValue("@vTAXREGNO", ObjLabBO.TaxRegNo);
                cmd1.Parameters.AddWithValue("@vALTCONTACTNO", ObjLabBO.AltContactno);
                cmd1.Parameters.AddWithValue("@vALTEMAILID", ObjLabBO.AltEmailId);
                cmd1.Parameters.AddWithValue("@vALTADDRESS", ObjLabBO.AltAddress);
                cmd1.Parameters.AddWithValue("@vSTATUS", "Y");
                cmd1.Parameters.AddWithValue("@ENTITYCODE", ObjLabBO.EntityCode);
            }
            cmd.ExecuteNonQuery();
            cmd1.ExecuteNonQuery();
            conn.Close();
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
            if (odr != null)
            {
                odr.Dispose();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (cmd1 != null)
            {
                cmd1.Dispose();
            }
            if (cmd2 != null)
            {
                cmd2.Dispose();
            }
        }
    }

    public DataTable GetALLBank()
    {
        DataTable EntityDT = new DataTable();
        OleDbDataAdapter adpt = null;
        try
        {
            string selectQuery = "SELECT  ENTITYCODE,ENTITYNAME,ISSMS,HNO,LOC,STREET FROM MASTERBANK ORDER BY ENTITYNAME asc";
            adpt = new OleDbDataAdapter(selectQuery, conn);
            adpt.Fill(EntityDT);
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

        return EntityDT;
    }

    public bool ValidateBankName(string bankName)
    {
        OleDbCommand cmd = null;
        OleDbDataReader odr = null;
        bool bankexist = false;
        try
        {
            string strSql = "SELECT ENTITYCODE FROM MASTERBANK WHERE ENTITYNAME=?";
            cmd = new OleDbCommand(strSql, conn);
            cmd.Parameters.AddWithValue("@vENTITYNAME", bankName);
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

    #endregion
}
