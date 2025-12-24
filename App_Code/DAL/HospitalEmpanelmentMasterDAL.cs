using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Data.OleDb;


/// <summary>
/// Summary description for HospitalEmpanelmentMasterDAL
/// </summary>
public class HospitalEmpanelmentMasterDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public HospitalEmpanelmentMasterDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region Public Methods
    public string MasterText(string MasterType)
    {
        string MasterText = "";
        OleDbCommand cmd = null;
        OleDbDataReader odr = null;
        try
        {
            string selectquery = "SELECT MASTER_TYPE_DETAIL  FROM MASTER_TYPE_TABLE  WHERE MASTER_TYPE_ID=? ";
            cmd = new OleDbCommand(selectquery, conn);
            cmd.Parameters.AddWithValue("@MasterType", MasterType);
            conn.Open();
            odr = cmd.ExecuteReader();
            if (odr.Read())
            {
                MasterText = odr["MASTER_TYPE_DETAIL"].ToString();
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (odr != null)
            {
                odr.Close();
                odr.Dispose();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return MasterText;
    }

    public bool IsMasterTypeExiest(MasterTypeDataBaseBO ObjMasterTypeDataBaseBO, string BtmText)
    {
        OleDbCommand cmd = null;
        OleDbDataReader odr = null;
        bool falg = true;
        string selectquery="";  
        try
        {
            if (BtmText.Equals("Save"))
            {
                selectquery = "SELECT * FROM MASTER_TYPE_DATABASE WHERE ENTITY_CODE =? AND MASTER_TYPE_ID =? AND ENTITY_TYPE =? AND MASTER_TYPE_DATA =?";
            }
            else
            {
                selectquery = "SELECT * FROM MASTER_TYPE_DATABASE WHERE ENTITY_CODE =? AND MASTER_TYPE_ID =? AND ENTITY_TYPE =? AND MASTER_TYPE_DATA =? and MASTER_TYPE_DATA_ID !=? ";
            }
                cmd = new OleDbCommand(selectquery, conn);
                cmd.Parameters.AddWithValue("@Entitycode", ObjMasterTypeDataBaseBO.EntityCode);
                cmd.Parameters.AddWithValue("@MastertypeID", ObjMasterTypeDataBaseBO.MasterTypeID);
                cmd.Parameters.AddWithValue("@Entitytype", ObjMasterTypeDataBaseBO.EntityType);
                cmd.Parameters.AddWithValue("@Mastertypedata", ObjMasterTypeDataBaseBO.MasterTypeData);
            if(BtmText.Equals("Update"))
            {
                cmd.Parameters.AddWithValue("@MasterTypeDataID", ObjMasterTypeDataBaseBO.MasterTypeDataID);
            }
                conn.Open();
                odr = cmd.ExecuteReader();
                if (odr.Read())
                {
                    falg = false;
                }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (odr != null)
            {
                odr.Close();
                odr.Dispose();
            }
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return falg;
    }

    public void SaveUpdateMasterTypeData(MasterTypeDataBaseBO ObjMasterTypeDataBaseBO, string Btntext)
    {
        OleDbCommand cmd = null;
        string selectquery = "";
        try
        {
            if (Btntext.Equals("Save"))
            {
                selectquery = "INSERT INTO MASTER_TYPE_DATABASE(MASTER_TYPE_DATA_ID ,ENTITY_CODE ,MASTER_TYPE_ID ,ENTITY_TYPE ,MASTER_TYPE_DATA  ,UPDATED_BY ,UPDATE_TIME ) VALUES(sysdb.ssma_oracle.db_get_next_sequence_value(N'HSPRINT', N'dbo', N'SEQ_PAYERAGENT'),?,?,?,?,?,SYSDATETIME())";
            }
            else
            {
                selectquery = "UPDATE MASTER_TYPE_DATABASE SET MASTER_TYPE_ID=?,ENTITY_TYPE=?,MASTER_TYPE_DATA=?,UPDATED_BY=? ,UPDATE_TIME=SYSDATETIME() WHERE MASTER_TYPE_DATA_ID=?";
            }
            cmd = new OleDbCommand(selectquery, conn);
            if (Btntext.Equals("Save"))
            {
                cmd.Parameters.AddWithValue("@Entitycode", ObjMasterTypeDataBaseBO.EntityCode);
            }
            cmd.Parameters.AddWithValue("@MastertypeID", ObjMasterTypeDataBaseBO.MasterTypeID);
            cmd.Parameters.AddWithValue("@Entitytype", ObjMasterTypeDataBaseBO.EntityType);
            cmd.Parameters.AddWithValue("@Mastertypedata", ObjMasterTypeDataBaseBO.MasterTypeData);
            cmd.Parameters.AddWithValue("@Updatedby", ObjMasterTypeDataBaseBO.Updatedby);
            if (Btntext == "Update")
            {
                cmd.Parameters.AddWithValue("@MASTERTYPEDATAID", ObjMasterTypeDataBaseBO.MasterTypeDataID);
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
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }

    public DataTable FillMasterTypeData(string Entitycode, string Mastertype, string userRole)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        DataTable dt = null;
        string selectquery = "";
        try
        {
            //Changes done  by Nithya on 28-10-2013
            //if (userRole.Contains("Power User") || userRole.Contains("Super") || userRole.Contains("Admin") || userRole.Contains("Finance"))
            if (userRole.Contains("Power User") || userRole.Contains("Super") || userRole.Contains("Admin"))
            {
                selectquery = "SELECT *,(CONVERT(VARCHAR(10),A.UPDATE_TIME ,103)+' '+RIGHT(CONVERT(VARCHAR,A.UPDATE_TIME ,100),7))UpdateTime1,B.ENTITYTYPE_DISPLAY FROM  MASTER_TYPE_DATABASE A INNER JOIN ENTITYTYPEINFORMATION B ON A.ENTITY_TYPE=B.ENTITYTYPE WHERE MASTER_TYPE_ID =? ";
            }
            else
            {
                selectquery = "SELECT *,(CONVERT(VARCHAR(10),A.UPDATE_TIME ,103)+' '+RIGHT(CONVERT(VARCHAR,A.UPDATE_TIME ,100),7))UpdateTime1,B.ENTITYTYPE_DISPLAY FROM  MASTER_TYPE_DATABASE A INNER JOIN ENTITYTYPEINFORMATION B ON A.ENTITY_TYPE=B.ENTITYTYPE WHERE ENTITY_CODE =? AND MASTER_TYPE_ID =? ";
            }
            cmd = new OleDbCommand(selectquery, conn);
            //if (!userRole.Contains("Power User") && !userRole.Contains("Super") && !userRole.Contains("Admin") && !userRole.Contains("Finance"))
            if (!userRole.Contains("Power User") && !userRole.Contains("Super") && !userRole.Contains("Admin"))
            {
                cmd.Parameters.AddWithValue("@Entitycode", Entitycode);
            }
            cmd.Parameters.AddWithValue("@MastertypeID", Mastertype);
            Adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            Adpt.Fill(dt);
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
            if (Adpt != null)
            {
                Adpt.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable GetHCType(string Entitycode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Adt = null;
        DataTable dt = null;
        try
        {
            string sql = "SELECT MASTER_TYPE_DATA_ID,MASTER_TYPE_DATA FROM MASTER_TYPE_DATABASE WHERE MASTER_TYPE_ID='CT' AND ENTITY_CODE=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ENTITY_CODE", Entitycode);
            Adt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            Adt.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (Adt != null) Adt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable GetSpeciality(string entitycode, string hospcode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        DataTable dt = null;
        try
        {
            string sql = @"SELECT HE.REFNO,HE.HID,SD.SPECIALITY_ID,MS.SPECIALITYNAME 
                        FROM HOSP_EMPANEL_MASTER_DATA_REF HE INNER JOIN HOSP_EMPANEL_SPEC_WISE_INF_DETAILS 
                        SD ON HE.REFNO=SD.REFNO INNER JOIN  MEDICALSPECIALITY MS ON SD.SPECIALITY_ID=MS.SPECIALITYID 
                        WHERE HE.PAYER_CODE=? AND HE.PROVIDER_CODE=? GROUP BY HE.REFNO,HE.HID,SD.SPECIALITY_ID,MS.SPECIALITYNAME";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@payercode", entitycode);
            cmd.Parameters.AddWithValue("@providercode", hospcode);
            Adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            Adpt.Fill(dt);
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
            if (Adpt != null)
            {
                Adpt.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable GetSpecialist(string entitycode, string hospcode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        DataTable dt = null;
        try
        {
            string sql = @" select a.SPECIALIST_ID,a.SPECIALIST_NAME from HOSP_EMPANEL_SPECIALISTS_DETAIL a
                            inner join HOSP_EMPANEL_MASTER_DATA_REF b on
                            a.REFNO=b.REFNO and a.HID=b.HID where b.PAYER_CODE=? AND b.PROVIDER_CODE=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@payercode", entitycode);
            cmd.Parameters.AddWithValue("@providercode", hospcode);
            Adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            Adpt.Fill(dt);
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
            if (Adpt != null)
            {
                Adpt.Dispose();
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
