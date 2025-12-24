using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web;
using System.Data.OleDb;


public class HospitalEmpanelmentDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    SqlConnection conn1 = new SqlConnection(ConfigurationManager.ConnectionStrings["sqlConn2"].ConnectionString);
	int DateInterval = 30;
    #endregion

    #region CONSTRUCTOR
    public HospitalEmpanelmentDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region Public Methods

    public bool validHospilatEmpData(string Reffno, string Hid)
    {
        OleDbCommand cmd = null;
        OleDbDataReader odr = null;
        bool rowexist = false;
        try
        {
            string Strqur = "SELECT * FROM HOSPITAL_EMPANELMENT_DATA WHERE REFNO =? AND HID =? AND PROVIDER_STATUS='DRAFT'";
            cmd = new OleDbCommand(Strqur, conn);
            cmd.Parameters.AddWithValue("@Reffno", Reffno);
            cmd.Parameters.AddWithValue("@Hid", Hid);
            conn.Open();
            odr = cmd.ExecuteReader();
            if (odr.Read())
            {
                rowexist = true;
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
        return rowexist;
    }

    #region Hospital Empanelment Request
    public DataTable FillEmpanelmentGrid(string city, string District, string Speciality, string HospType, string SerachQuries, string entitycode, string condition1, string userRole, string btntype)
    {
        DataTable dt = null;
        string StrCondition = "";
        string Strdraftcondition = "";
        string searchstr = SerachQuries.ToUpper();
        string QuriesStr = "";
        string condquery = "";
        string type = "string";
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        try
        {
            if (searchstr.Length > 2)
            {
                long mob;
                if (Int64.TryParse(searchstr, out mob))
                {
                    condquery += " AND ( A.MD_MOBILE  LIKE '%'+?+'%') AND A.PROVIDER_STATUS !='DRAFT' ";
                    type = "number";
                }
                else
                {
                    condquery += " AND (UPPER(A.REFNO) LIKE  '%'+?+'%' OR UPPER(A.PROVIDER_ENTITY_NAME) LIKE  '%'+?+'%' OR UPPER(A.APPLICANT_NAME) LIKE  '%'+?+'%' OR UPPER(A.PROVIDER_OWNERSHIP) LIKE  '%'+?+'%' ) ";
                }
            }
            if (city.Length > 0)
            {
                StrCondition += " AND A.CITY=? ";
            }
            if (District.Length > 0)
            {
                StrCondition += " AND A.DISTRICT=? ";
            }
            if (HospType.Length > 0)
            {
                StrCondition += " AND A.PROVIDER_TYPE =? ";
            }
            //if (Speciality.Length > 0)
            //{
            //    StrCondition += " AND SPECIALITY=? ";
            //}

            if (searchstr.Length <= 2)
            {
                if (btntype != "draft")
                {
                    if (userRole.Equals("Empanel-Validator") || userRole.Equals("Empanel-Viewer")) //Added by Nithya on 24-10-2013
                    {
                        if (StrCondition.Length < 3)
                        {
                            StrCondition += " AND A.PROVIDER_SUBMIT_TIME >GETDATE() -" + DateInterval;
                        }
                    }
                    if (userRole.Equals("Empanel-Approver"))
                    {
                        if (StrCondition.Length < 3)
                        {
                            StrCondition += " AND A.VALIDATOR_TIME >GETDATE() -" + DateInterval;
                        }
                    }
                    else
                    {
                        if (StrCondition.Length < 3)
                        {
                            StrCondition += " AND A.VALIDATOR_TIME >GETDATE() -" + DateInterval;
                        }
                    }

                    Strdraftcondition += "where A.PROVIDER_SUBMIT_TIME !=''";
                }
            }

            if (Speciality.Length > 0)
            {
                //Changes Done by Nithya on 29-10-2013
               /* QuriesStr = "select A.* ,B.* from ((select A.* from (SELECT A.REFNO,A.HID ,A.PAYER_CODE ,A.PROVIDER_ENTITY_NAME ,A.PROVIDER_TYPE,A.PROVIDER_OWNERSHIP,A.CITY,A.DISTRICT,A.APPLICANT_NAME,A.APPLICANT_MOBILE_NO,A.APPLICANT_EMAIL_ID,A.MD_NAME ,A.MD_MOBILE,A.VALIDATOR_STATUS,A.APPROVE_STATUS,A.PROVIDER_STATUS,A.CURRENT_STATUS,A.PROVIDER_SUBMIT_TIME,A.LASTMODIFIEDDATE,A.VALIDATOR_TIME,A.APPROVE_TIME,V.IS_ACTIVE FROM HOSPITAL_EMPANELMENT_DATA A LEFT OUTER JOIN HOSP_EMPANEL_VIRTUAL_ENTITY_CODE V ON A.REFNO =V.REFNO)A inner join (SELECT A.REFNO, max(A.HID)HID FROM HOSPITAL_EMPANELMENT_DATA A " + Strdraftcondition + " group by A.REFNO)b on A.REFNO=b.REFNO and a.HID=b.HID where PAYER_CODE=? " + condquery + " " + StrCondition + " " + condition1 + ")A " +
                             " inner join (select  REFNO,HID,SPECIALITYNAME from HOSP_EMPANEL_SPEC_WISE_INF_DETAILS r1,MEDICALSPECIALITY r2 where r1.SPECIALITY_ID=r2.SPECIALITYID AND SPECIALITYNAME=?)B on A.REFNO=b.REFNO and a.HID=b.HID )order by a.REFNO desc";
                */
                QuriesStr = "select A.* ,B.SPECIALITYNAME from ((" +
                             " select CONVERT(VARCHAR(10), LASTMODIFIEDDATE, 103)    + ' '  + convert(VARCHAR(8), LASTMODIFIEDDATE, 14)   LASTMODIFIEDDATE1,A.* from (SELECT A.REFNO,A.HID,A.MD_NAME,A.MD_MOBILE,a.MD_EMAIL,a.MD_FAX,a.REGISTRATION_NO,CONVERT(VARCHAR,a.REGISTRATION_DATE,103)REGISTRATION_DATE,CONVERT(VARCHAR,a.EXPIRY_DATE,103)EXPIRY_DATE,a.PAN_NO,a.PROVIDER_BED_STRENGTH,a.GENERAL_WARD_BEDS,a.NO_OF_BEDS_FEMALE,a.NO_OF_BEDS_MALE,a.GENERAL_WARD_THEATRES_NO,a.ICU_FACILITY_NO_BEDS,a.POST_OP_FACILITY_NO_BEDS,a.STEP_DOWN_FACILITY_NO_BEDS, A.PAYER_CODE ,A.PROVIDER_ENTITY_NAME ,A.PROVIDER_TYPE,A.PROVIDER_OWNERSHIP,A.CITY,A.DISTRICT,A.APPLICANT_NAME,A.APPLICANT_MOBILE_NO,A.APPLICANT_EMAIL_ID,A.VALIDATOR_STATUS,A.APPROVE_STATUS,A.PROVIDER_STATUS,A.CURRENT_STATUS,A.PROVIDER_SUBMIT_TIME,A.LASTMODIFIEDDATE,A.VALIDATOR_TIME,A.APPROVE_TIME,V.IS_ACTIVE,A.ISDELETED FROM HOSPITAL_EMPANELMENT_DATA A LEFT OUTER JOIN HOSP_EMPANEL_VIRTUAL_ENTITY_CODE V ON A.REFNO =V.REFNO and (CASE when A.PROVIDER_TYPE='HOSPITAL' then 'H' else 'D' end) = V.ENTITY_TYPE)A inner join (SELECT A.REFNO, max(A.HID)HID FROM HOSPITAL_EMPANELMENT_DATA A " + Strdraftcondition + " group by A.REFNO)b on A.REFNO=b.REFNO and a.HID=b.HID where ISDELETED='N' and PAYER_CODE=? " + condquery + " " + StrCondition + " " + condition1 + 
                             ")A " +
                             " inner join (select  REFNO,HID,SPECIALITYNAME from HOSP_EMPANEL_SPEC_WISE_INF_DETAILS r1,MEDICALSPECIALITY r2 where r1.SPECIALITY_ID=r2.SPECIALITYID AND SPECIALITYNAME=?)B on A.REFNO=b.REFNO and a.HID=b.HID ) " + 
                             " order by a.REFNO desc";
            }
            else
            {
                //QuriesStr = "SELECT A.REFNO,A.HID,A.PAYER_CODE ,A.PROVIDER_ENTITY_NAME ,A.PROVIDER_TYPE,A.PROVIDER_OWNERSHIP,A.CITY,A.DISTRICT,A.APPLICANT_NAME,A.APPLICANT_MOBILE_NO,A.APPLICANT_EMAIL_ID,A.MD_NAME ,A.MD_MOBILE,A.VALIDATOR_STATUS ,A.APPROVE_STATUS,A.PROVIDER_STATUS,A.CURRENT_STATUS  FROM HOSPITAL_EMPANELMENT_DATA A where PAYER_CODE=? " + condquery + " " + StrCondition + " " + condition1 + "  order by A.REFNO ASC  ";
                QuriesStr = "select CONVERT(VARCHAR(10), LASTMODIFIEDDATE, 103)    + ' '  + convert(VARCHAR(8), LASTMODIFIEDDATE, 14)   LASTMODIFIEDDATE1,A.* from (SELECT A.REFNO,A.HID,A.MD_NAME,A.MD_MOBILE,a.MD_EMAIL,a.MD_FAX,a.REGISTRATION_NO,CONVERT(VARCHAR,a.REGISTRATION_DATE,103)REGISTRATION_DATE,CONVERT(VARCHAR,a.EXPIRY_DATE,103)EXPIRY_DATE,a.PAN_NO,a.PROVIDER_BED_STRENGTH,a.GENERAL_WARD_BEDS,a.NO_OF_BEDS_FEMALE,a.NO_OF_BEDS_MALE,a.GENERAL_WARD_THEATRES_NO,a.ICU_FACILITY_NO_BEDS,a.POST_OP_FACILITY_NO_BEDS,a.STEP_DOWN_FACILITY_NO_BEDS, A.PAYER_CODE ,A.PROVIDER_ENTITY_NAME ,A.PROVIDER_TYPE,A.PROVIDER_OWNERSHIP,A.CITY,A.DISTRICT,A.APPLICANT_NAME,A.APPLICANT_MOBILE_NO,A.APPLICANT_EMAIL_ID,A.VALIDATOR_STATUS,A.APPROVE_STATUS,A.PROVIDER_STATUS,A.CURRENT_STATUS,A.PROVIDER_SUBMIT_TIME,A.LASTMODIFIEDDATE,A.VALIDATOR_TIME,A.APPROVE_TIME,V.IS_ACTIVE,A.ISDELETED FROM HOSPITAL_EMPANELMENT_DATA A LEFT OUTER JOIN HOSP_EMPANEL_VIRTUAL_ENTITY_CODE V ON A.REFNO =V.REFNO and (CASE when A.PROVIDER_TYPE='HOSPITAL' then 'H' else 'D' end) = V.ENTITY_TYPE)A inner join (SELECT A.REFNO, max(A.HID)HID FROM HOSPITAL_EMPANELMENT_DATA A " + Strdraftcondition + " group by A.REFNO)b on A.REFNO=b.REFNO and a.HID=b.HID  where ISDELETED='N' and PAYER_CODE=?" + condquery + " " + StrCondition + " " + condition1 +
                            " order by A.REFNO desc ";
            }
            cmd = new OleDbCommand(QuriesStr, conn);
            cmd.Parameters.AddWithValue("@PAYERCODE", entitycode);

            if (searchstr.Length > 2)
            {
                cmd.Parameters.AddWithValue("@searchkey", searchstr);
                if (type == "string")
                {
                    cmd.Parameters.AddWithValue("@searchkey", searchstr);
                    cmd.Parameters.AddWithValue("@searchkey", searchstr);
                    cmd.Parameters.AddWithValue("@searchkey", searchstr);
                }
            }
            if (city.Length > 0)
            {
                cmd.Parameters.AddWithValue("@city", city);
            }
            if (District.Length > 0)
            {
                cmd.Parameters.AddWithValue("@District", District);
            }
            if (HospType.Length > 0)
            {
                cmd.Parameters.AddWithValue("@HospType", HospType);
            }
            if (Speciality.Length > 0)
            {
                cmd.Parameters.AddWithValue("@Speciality", Speciality);
            }

            dt = new DataTable();
            Adpt = new OleDbDataAdapter(cmd);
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

    public string[] InsertHospitalEmpanelmentDemographic(HospitalEmpanelmentDataBO objHospitalEmpanelmentDataBO)
    {
        string Refno = string.Empty;
        string[] strValue = new string[2];
        OleDbCommand cmd = null;
        try
        {
            cmd = conn.CreateCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "USP_INSERT_HOSPEMPNEL_DEMOGRAPHIC1";

            cmd.Parameters.AddWithValue("@PAYER_CODE", objHospitalEmpanelmentDataBO.PAYER_CODE);
            cmd.Parameters.AddWithValue("@PAYER_SCHEME", objHospitalEmpanelmentDataBO.PAYER_SCHEME);
            cmd.Parameters.AddWithValue("@PROVIDER_ENTITY_NAME", objHospitalEmpanelmentDataBO.PROVIDER_ENTITY_NAME);
            cmd.Parameters.AddWithValue("@PROVIDER_OWNERSHIP", objHospitalEmpanelmentDataBO.PROVIDER_OWNERSHIP);

            if (objHospitalEmpanelmentDataBO.IS_PROVIDER_NEW == true)
            {
                cmd.Parameters.AddWithValue("@IS_PROVIDER_NEW", 1);
            }
            else
            {
                cmd.Parameters.AddWithValue("@IS_PROVIDER_NEW", 0);
            }
            cmd.Parameters.AddWithValue("@PROVIDER_TYPE", objHospitalEmpanelmentDataBO.PROVIDER_TYPE);
            cmd.Parameters.AddWithValue("@ADDRESS", objHospitalEmpanelmentDataBO.ADDRESS);
            cmd.Parameters.AddWithValue("@CITY", objHospitalEmpanelmentDataBO.CITY);

            cmd.Parameters.AddWithValue("@PINCODE", objHospitalEmpanelmentDataBO.PINCODE);
            cmd.Parameters.AddWithValue("@DISTRICT", objHospitalEmpanelmentDataBO.DISTRICT);
            cmd.Parameters.AddWithValue("@LANDMARK", objHospitalEmpanelmentDataBO.LANDMARK);
            cmd.Parameters.AddWithValue("@STATE", objHospitalEmpanelmentDataBO.STATE);

            cmd.Parameters.AddWithValue("@COUNTRY", objHospitalEmpanelmentDataBO.COUNTRY);
            cmd.Parameters.AddWithValue("@TELEPHONE", objHospitalEmpanelmentDataBO.TELEPHONE);
            cmd.Parameters.AddWithValue("@MOBILE", objHospitalEmpanelmentDataBO.MOBILE);
            cmd.Parameters.AddWithValue("@FAX", objHospitalEmpanelmentDataBO.FAX);

            cmd.Parameters.AddWithValue("@EMAIL", objHospitalEmpanelmentDataBO.EMAIL);
            cmd.Parameters.AddWithValue("@ALTERNATE_CONTACT_NO", objHospitalEmpanelmentDataBO.ALTERNATE_CONTACT_NO);
            cmd.Parameters.AddWithValue("@ALTERNATE_EMAIL", objHospitalEmpanelmentDataBO.ALTERNATE_EMAIL);
            cmd.Parameters.AddWithValue("@ALTERNATE_COM_ADDRESS", objHospitalEmpanelmentDataBO.ALTERNATE_COM_ADDRESS);

            cmd.Parameters.AddWithValue("@WEB_ADDRESS", objHospitalEmpanelmentDataBO.WEB_ADDRESS);
            cmd.Parameters.AddWithValue("@MD_NAME", objHospitalEmpanelmentDataBO.MD_NAME);
            cmd.Parameters.AddWithValue("@MD_MOBILE", objHospitalEmpanelmentDataBO.MD_MOBILE);
            cmd.Parameters.AddWithValue("@MD_EMAIL", objHospitalEmpanelmentDataBO.MD_EMAIL);

            cmd.Parameters.AddWithValue("@MD_FAX", objHospitalEmpanelmentDataBO.MD_FAX);

            cmd.Parameters.AddWithValue("@MD_DEPARTMENT", objHospitalEmpanelmentDataBO.MD_DEPARTMENT);
            cmd.Parameters.AddWithValue("@MD_CEO", objHospitalEmpanelmentDataBO.MD_CEO);
            cmd.Parameters.AddWithValue("@HOSP_SPECIALITY", objHospitalEmpanelmentDataBO.HOSP_SPECIALITY);
            cmd.Parameters.AddWithValue("@HOSP_TYPE", objHospitalEmpanelmentDataBO.HOSP_TYPE);

            cmd.Parameters.AddWithValue("@REFNO_INPUT", objHospitalEmpanelmentDataBO.REFNO);

            if (objHospitalEmpanelmentDataBO.HID == 0)
            {
                cmd.Parameters.AddWithValue("@HID_INPUT", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@HID_INPUT", objHospitalEmpanelmentDataBO.HID);
            }
            cmd.Parameters.AddWithValue("@NABH_GOI_STANDARD", objHospitalEmpanelmentDataBO.NABH_GOI_STANDARD);
            OleDbParameter parmRefno = new OleDbParameter("@REFNO", OleDbType.VarChar);
            parmRefno.Direction = ParameterDirection.Output;
            parmRefno.Size = 50;
            cmd.Parameters.Add(parmRefno);

            OleDbParameter parmHid = new OleDbParameter("@HID", OleDbType.Integer);
            parmHid.Direction = ParameterDirection.Output;
            parmHid.Size = 10;
            cmd.Parameters.Add(parmHid);

            conn.Open();
            cmd.ExecuteNonQuery();

            strValue[0] = parmRefno.Value.ToString();
            strValue[1] = parmHid.Value.ToString();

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
            if (cmd != null) cmd.Dispose();
        }
        return strValue;
    }
    #endregion

    #region Medical Care Establishment Registration Details
    public DataTable SelectAccreditationsCertifications(string strRefno, string strHid,string entitytype,string entitycode)
    {
        DataTable dtTable = null;
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        try
        {
            // string strQry = " SELECT  * FROM MASTER_TYPE_DATABASE A LEFT JOIN HOSP_EMPANEL_ACC_CERTIFÌCATIONS B ON A.MASTER_TYPE_DATA_ID =B.ACC_CERT_TYPE_ID  WHERE MASTER_TYPE_ID = 'AC' AND B.REFNO=? AND B.HID=? ";
            string strQry = " select mt.MASTER_TYPE_DATA_ID,mt.MASTER_TYPE_DATA,ha.UPLOAD_FILE,CONVERT(VARCHAR(10), ha.EFFECTIVE_DATE ,103) EFFECTIVE_DATE  from MASTER_TYPE_DATABASE mt  left outer  join  (select * from HOSP_EMPANEL_ACC_CERTIFÌCATIONS ha where ha.REFNO=? and ha.HID=? )ha on mt.MASTER_TYPE_DATA_ID =ha.ACC_CERT_TYPE_ID where mt.MASTER_TYPE_ID='AC' and mt.ENTITY_TYPE=? and mt.ENTITY_CODE=?";
            dtTable = new DataTable();
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("vRefNo", strRefno);
            cmd.Parameters.AddWithValue("vHid", strHid);
            cmd.Parameters.AddWithValue("ventitityType", entitytype);
            cmd.Parameters.AddWithValue("ventitityType", entitycode);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dtTable);

            // string strQry = "SELECT  * FROM MASTER_TYPE_DATABASE  WHERE MASTER_TYPE_ID = 'AC'";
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
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }

        return dtTable;
    }

    public void InsertMedicalCareEstablishmentRegistrationDetails(HospitalEmpanelmentDataBO objHospitalEmpanelmentDataBO, DataTable dtTable)
    {
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_INSERT_HOSP_EMPANEL_ACC_CERTIFÌCATIONS", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlParameter param = cmd.Parameters.AddWithValue("@ARR_ACC_CERTIFÌCATIONS", SqlDbType.Structured);
            param.Value = dtTable;

            cmd.Parameters.AddWithValue("@REFNO", objHospitalEmpanelmentDataBO.REFNO);
            cmd.Parameters.AddWithValue("@HID", objHospitalEmpanelmentDataBO.HID);
            cmd.Parameters.AddWithValue("@REGISTRATION_NO", objHospitalEmpanelmentDataBO.REGISTRATION_NO);
            if (objHospitalEmpanelmentDataBO.REGISTRATION_DATE.Length == 0)
            {
                cmd.Parameters.AddWithValue("@REGISTRATION_DATE", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@REGISTRATION_DATE", objHospitalEmpanelmentDataBO.REGISTRATION_DATE);
            }

            if (objHospitalEmpanelmentDataBO.EXPIRY_DATE.Length == 0)
            {
                cmd.Parameters.AddWithValue("@EXPIRY_DATE", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@EXPIRY_DATE", objHospitalEmpanelmentDataBO.EXPIRY_DATE);
            }
            cmd.Parameters.AddWithValue("@REGISTRATION_DOC", objHospitalEmpanelmentDataBO.REGISTRATION_DOC);
            cmd.Parameters.AddWithValue("@DECLERATION_FORM", objHospitalEmpanelmentDataBO.DECLERATION_FORM);
            cmd.Parameters.AddWithValue("@HOSPITAL_PHOTO", objHospitalEmpanelmentDataBO.HOSPITAL_PHOTO);

            conn1.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
    }
    #endregion

    #region Provider Functionaries/Users Details
   public DataTable SelectProviderFunctionaries(String strRefno, String strHid,string entitytype,string entitycode)
    {
        DataTable dtTable = null;
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        try
        {
            dtTable = new DataTable();

            string strQry = "SELECT  A.MASTER_TYPE_DATA_ID,A.MASTER_TYPE_DATA ,b.FUNCTIONARY,b.MOBILE,b.FAX,b.EMAIL,b.REFNO,b.HID  " +
                            " FROM MASTER_TYPE_DATABASE A LEFT JOIN ( select * from HOSP_EMPANEL_PROVIDER_FUNCTIONARIES where REFNO= ? and HID= ? ) b  " +
                            " ON A.MASTER_TYPE_DATA_ID=B.FUNCTIONARY_TYPE_ID WHERE A.MASTER_TYPE_ID = 'FT' and A.ENTITY_TYPE=? and A.ENTITY_CODE=?";
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("vRefNo", strRefno);
            cmd.Parameters.AddWithValue("vHid", strHid);
            cmd.Parameters.AddWithValue("ventitytype", entitytype);
            cmd.Parameters.AddWithValue("ventitytype", entitycode);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dtTable);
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
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dtTable;
    }


    public void InsertProviderFunctionaries(DataTable dtTable, string REFNO, string HID)
    {
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_INSERT_HOSP_EMPANEL_PROVIDER_FUNCTIONARIES", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlParameter param = cmd.Parameters.AddWithValue("@ARR_PROVIDER_FUNCTIONARIES", SqlDbType.Structured);
            param.Value = dtTable;

            cmd.Parameters.AddWithValue("@REFNO", REFNO);
            cmd.Parameters.AddWithValue("@HID", HID);

            conn1.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
            if (cmd != null) cmd.Dispose();
        }
    }

    #endregion

    #region General Infrastructure
   public DataTable SelectCriticalFacilities(String strRefno, String strHid,string entitytype,string entitycode)
    {
        DataTable dtTable = null;
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        try
        {
            dtTable = new DataTable();
            string strQry = "SELECT  A.MASTER_TYPE_DATA_ID,A.MASTER_TYPE_DATA,B.AVAILABLE,B.TWENTY4BY7,CONVERT(varchar, B.WORKING_HOURS_FROM,100)WORKING_HOURS_FROM,CONVERT(varchar,B.WORKING_HOURS_TO,100)WORKING_HOURS_TO, " +
                            " B.IS_INHOUSE,B.UPLOAD_AFFIDAVIT_FILE,B.REFNO,B.HID FROM MASTER_TYPE_DATABASE A LEFT JOIN ( SELECT * FROM HOSP_EMPANEL_CRITICAL_FACILITIES_DETAILS  " +
                            " WHERE REFNO= ? and HID= ?)B ON A.MASTER_TYPE_DATA_ID=B.CRITICAL_FACILITIESID WHERE A.MASTER_TYPE_ID = 'CF' AND A.ENTITY_TYPE=? and A.ENTITY_CODE=?";
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("vRefNo", strRefno);
            cmd.Parameters.AddWithValue("vHid", strHid);
            cmd.Parameters.AddWithValue("ventitytype", entitytype);
            cmd.Parameters.AddWithValue("ventitytype", entitycode);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dtTable);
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
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dtTable;
    }

    public DataTable SelectEquipmentDetails(String strRefno, String strHid, string entitytype, string entitycode)
    {
        DataTable dtTable = null;
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        try
        {
            dtTable = new DataTable();
            string strQry = "select  A.MASTER_TYPE_DATA_ID,A.MASTER_TYPE_DATA,B.REFNO,B.HID,B.EQUIPMENT_TYPEID,B.EQUIPMENT_MODELS, " +
                            " B.NO_EQUIPMENTS,B.UPLOAD_FILE from MASTER_TYPE_DATABASE A left outer join (select * from  " +
                            " HOSP_EMPANEL_EQUIPMENT_DETAILS where REFNO=? AND HID=?)B ON A.MASTER_TYPE_DATA_ID=B.EQUIPMENT_TYPEID  where A.MASTER_TYPE_ID = 'EQ' AND A.ENTITY_TYPE=? AND A.ENTITY_CODE=?";
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("vRefNo", strRefno);
            cmd.Parameters.AddWithValue("vHid", strHid);
            cmd.Parameters.AddWithValue("ventitytype", entitytype);
            cmd.Parameters.AddWithValue("ventitytype", entitycode);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dtTable);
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
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dtTable;
    }       

    public DataTable SelectCategoriesWiseBedInfrastructure(string REFNO, string HID,string entitytype,string entitycode)
    {
        DataTable dtTable = null;
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        try
        {
            dtTable = new DataTable();
            string strQry = "SELECT  A.MASTER_TYPE_DATA_ID,A.MASTER_TYPE_DATA, B.AVAILABLE,B.TOTAL_BEDS,B.NO_BEDS_FEMALE, " +
                            " B.NO_BEDS_MALE,B.EQUIPMENTS,B.EQUPMENT_PHOTO_FILE,B.REFNO,B.HID FROM MASTER_TYPE_DATABASE A  " +
                            " LEFT JOIN ( SELECT * FROM  HOSP_EMPANEL_CATEG_WISE_BED_INFRAST WHERE REFNO= ? and HID= ? ) B " +
                            " ON A.MASTER_TYPE_DATA_ID=B.CATEGORYID WHERE A.MASTER_TYPE_ID = 'FC' AND A.ENTITY_TYPE=? AND A.ENTITY_CODE=?";

            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("vRefNo", REFNO);
            cmd.Parameters.AddWithValue("vHid", HID);
            cmd.Parameters.AddWithValue("ventitytype", entitytype);
            cmd.Parameters.AddWithValue("ventitytype", entitycode);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dtTable);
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
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dtTable;
    }


    public void InsertGeneralInfrastructure(DataTable dtCategories, DataTable dtCritical, DataTable dtEquipment, DataTable dtDesign, HospitalEmpanelmentDataBO objHospitalEmpanelmentDataBO)
    {
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_INSERT_GENERAL_INFRASTRUCTURE", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlParameter param1 = cmd.Parameters.AddWithValue("@ARR_CATEGORIES", SqlDbType.Structured);
            param1.Value = dtCategories;

            cmd.CommandType = CommandType.StoredProcedure;
            SqlParameter param2 = cmd.Parameters.AddWithValue("@ARR_CRITICAL", SqlDbType.Structured);
            param2.Value = dtCritical;

            cmd.CommandType = CommandType.StoredProcedure;
            SqlParameter param3 = cmd.Parameters.AddWithValue("@ARR_EQUIPMENT", SqlDbType.Structured);
            param3.Value = dtEquipment;

            cmd.CommandType = CommandType.StoredProcedure;
            SqlParameter param4 = cmd.Parameters.AddWithValue("@ARR_DESIGN", SqlDbType.Structured);
            param4.Value = dtDesign;

            cmd.Parameters.AddWithValue("@REFNO", objHospitalEmpanelmentDataBO.REFNO);
            cmd.Parameters.AddWithValue("@HID", objHospitalEmpanelmentDataBO.HID);
            if (objHospitalEmpanelmentDataBO.PROVIDER_BED_STRENGTH==0)
                cmd.Parameters.AddWithValue("@PROVIDER_BED_STRENGTH", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@PROVIDER_BED_STRENGTH", objHospitalEmpanelmentDataBO.PROVIDER_BED_STRENGTH);
            if (objHospitalEmpanelmentDataBO.GENERAL_WARD_BEDS==0)
                cmd.Parameters.AddWithValue("@GENERAL_WARD_BEDS", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@GENERAL_WARD_BEDS", objHospitalEmpanelmentDataBO.GENERAL_WARD_BEDS);

            if (objHospitalEmpanelmentDataBO.NO_OF_BEDS_MALE==0)
                cmd.Parameters.AddWithValue("@NO_OF_BEDS_MALE", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@NO_OF_BEDS_MALE", objHospitalEmpanelmentDataBO.NO_OF_BEDS_MALE);
            if (objHospitalEmpanelmentDataBO.NO_OF_BEDS_FEMALE==0)
                cmd.Parameters.AddWithValue("@NO_OF_BEDS_FEMALE", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@NO_OF_BEDS_FEMALE", objHospitalEmpanelmentDataBO.NO_OF_BEDS_FEMALE);
            if (objHospitalEmpanelmentDataBO.GENERAL_WARD_THEATRES_NO==0)
                cmd.Parameters.AddWithValue("@GENERAL_WARD_THEATRES_NO", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@GENERAL_WARD_THEATRES_NO", objHospitalEmpanelmentDataBO.GENERAL_WARD_THEATRES_NO);
            if (objHospitalEmpanelmentDataBO.ICU_FACILITY_NO_BEDS==0)
                cmd.Parameters.AddWithValue("@ICU_FACILITY_NO_BEDS", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@ICU_FACILITY_NO_BEDS", objHospitalEmpanelmentDataBO.ICU_FACILITY_NO_BEDS);

            if (objHospitalEmpanelmentDataBO.POST_OP_FACILITY_NO_BEDS==0)
                cmd.Parameters.AddWithValue("@POST_OP_FACILITY_NO_BEDS", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@POST_OP_FACILITY_NO_BEDS", objHospitalEmpanelmentDataBO.ICU_FACILITY_NO_BEDS);
            if (objHospitalEmpanelmentDataBO.STEP_DOWN_FACILITY_NO_BEDS==0)
                cmd.Parameters.AddWithValue("@STEP_DOWN_FACILITY_NO_BEDS", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@STEP_DOWN_FACILITY_NO_BEDS", objHospitalEmpanelmentDataBO.STEP_DOWN_FACILITY_NO_BEDS);
            cmd.Parameters.AddWithValue("@BASIC_DIAGNOSTIC_DETAILS", objHospitalEmpanelmentDataBO.BASIC_DIAGNOSTIC_DETAILS);
            cmd.Parameters.AddWithValue("@PATHOLOGY_BIOCHEMISTRY", objHospitalEmpanelmentDataBO.PATHOLOGY_BIOCHEMISTRY);

            cmd.Parameters.AddWithValue("@ECG", objHospitalEmpanelmentDataBO.ECG);
            cmd.Parameters.AddWithValue("@XRAY", objHospitalEmpanelmentDataBO.XRAY);
            cmd.Parameters.AddWithValue("@ADVANCED_DIAG_FACILITY_AVAIL", objHospitalEmpanelmentDataBO.ADVANCED_DIAG_FACILITY_AVAIL);

            cmd.Parameters.AddWithValue("@ADVANCED_DIAG_FACILITY_DETAIL", objHospitalEmpanelmentDataBO.ADVANCED_DIAG_FACILITY_DETAIL);
            cmd.Parameters.AddWithValue("@ADVANCED_DIAG_FACILITY_DOC", objHospitalEmpanelmentDataBO.ADVANCED_DIAG_FACILITY_DOC);
            cmd.Parameters.AddWithValue("@TIEDUP_FACILITY", objHospitalEmpanelmentDataBO.TIEDUP_FACILITY);
            if (objHospitalEmpanelmentDataBO.DIST_OF_TIEDUP_FACILITY==0)
                cmd.Parameters.AddWithValue("@DIST_OF_TIEDUP_FACILITY", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@DIST_OF_TIEDUP_FACILITY", objHospitalEmpanelmentDataBO.DIST_OF_TIEDUP_FACILITY);

            cmd.Parameters.AddWithValue("@MOU_DOCUMENT", objHospitalEmpanelmentDataBO.MOU_DOCUMENT);
            cmd.Parameters.AddWithValue("@ROUND_CLOCK_ANES_FAC_AVAIL", objHospitalEmpanelmentDataBO.ROUND_CLOCK_ANES_FAC_AVAIL);
            cmd.Parameters.AddWithValue("@ANESTHETIST", objHospitalEmpanelmentDataBO.ANESTHETIST);
            cmd.Parameters.AddWithValue("@ANESTH_MOBILE", objHospitalEmpanelmentDataBO.ANESTH_MOBILE);

            cmd.Parameters.AddWithValue("@ANESTH_EMAIL", objHospitalEmpanelmentDataBO.ANESTH_EMAIL);
            cmd.Parameters.AddWithValue("@ANESTH_REGISTRATION_NO", objHospitalEmpanelmentDataBO.ANESTH_REGISTRATION_NO);
            cmd.Parameters.AddWithValue("@ANESTH_QUALIFICATION", objHospitalEmpanelmentDataBO.ANESTH_QUALIFICATION);
            cmd.Parameters.AddWithValue("@ANESTH_COLLEGE_UNIVERSITY", objHospitalEmpanelmentDataBO.ANESTH_COLLEGE_UNIVERSITY);

            if (objHospitalEmpanelmentDataBO.ANESTH_YEARS_OF_EXP==0)
                cmd.Parameters.AddWithValue("@ANESTH_YEARS_OF_EXP", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@ANESTH_YEARS_OF_EXP", objHospitalEmpanelmentDataBO.ANESTH_YEARS_OF_EXP);

            conn1.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
            if (cmd != null) cmd.Dispose();
        }

    }
    #endregion

    #region StaffInfo.
    public void InsertUpdateHospitalStaffInfo(HospEmpanelOtherStaffDetailsBO objEmpStaffDetailBO, string HidFlag)
    {
        OleDbCommand cmd = null;
        try
        {
            cmd = conn.CreateCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "UpdateEmpHospitalStaffInfo";
            cmd.Parameters.AddWithValue("@vflag", HidFlag);
            cmd.Parameters.AddWithValue("@REFFNO", objEmpStaffDetailBO.REFNO);
            cmd.Parameters.AddWithValue("@HID", objEmpStaffDetailBO.HID);
            cmd.Parameters.AddWithValue("@STAFFID", objEmpStaffDetailBO.STAFFID);
            cmd.Parameters.AddWithValue("@Departmentname", objEmpStaffDetailBO.DEPARTMENTID);
            cmd.Parameters.AddWithValue("@Staffname", objEmpStaffDetailBO.STAFF_NAME);
            cmd.Parameters.AddWithValue("@jobrole", objEmpStaffDetailBO.JOB_ROLE);
            cmd.Parameters.AddWithValue("@Qualification", objEmpStaffDetailBO.QUALIFICATION);
            if(objEmpStaffDetailBO.EXPERIENCE==0)
            cmd.Parameters.AddWithValue("@Expyears", DBNull.Value);
            else
            cmd.Parameters.AddWithValue("@Expyears", objEmpStaffDetailBO.EXPERIENCE);
            cmd.Parameters.AddWithValue("@Contracttype", objEmpStaffDetailBO.CONTRACT_TYPE);
            if(objEmpStaffDetailBO.MOBILE_NO.Length>7)
            cmd.Parameters.AddWithValue("@Mobilenumber", objEmpStaffDetailBO.MOBILE_NO);
            else
            cmd.Parameters.AddWithValue("@Mobilenumber", DBNull.Value);
            cmd.Parameters.AddWithValue("@Remark", objEmpStaffDetailBO.REMARKS);
            cmd.Parameters.AddWithValue("@CREATEDBY", "");

            conn.Open();
            cmd.ExecuteNonQuery();
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
        }
    }

    public DataTable FillEmpStaffInfoGrid(string Reffno, string Hid)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        try
        {
            string Strsql = "SELECT * FROM HOSP_EMPANEL_OTHER_STAFF_DETAILS WHERE REFNO =? AND HID=?";
            cmd = new OleDbCommand(Strsql, conn);
            cmd.Parameters.AddWithValue("@Reffno", Reffno);
            cmd.Parameters.AddWithValue("@Hid", Hid);
            Adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            Adpt.Fill(dt);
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

    public void DeleteStaffInfo(long STAFFID)
    {
        OleDbCommand cmd = null;
        try
        {
            string QuriesStr = "DELETE FROM HOSP_EMPANEL_OTHER_STAFF_DETAILS WHERE STAFFID=?";
            cmd = new OleDbCommand(QuriesStr, conn);
            cmd.Parameters.AddWithValue("@STAFFID", STAFFID);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
        }
    }
    #endregion

    #region SpecialistInfo
    public void InsertUpdateHospitalSpecialistInfo(DataTable dtCriteria, DataTable dtProc, DataTable dtUnit, DataTable dtICU, HospEmpanelSpecialistsDetailBO objEmpanelSpecialistsDetailBO, string HidFlag)
    {
        SqlCommand cmd = null;
        try
        {
            cmd = conn1.CreateCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "UpdateEmpHospitalSpecialityInfo";

            SqlParameter param1 = cmd.Parameters.AddWithValue("@ARR_CATEGORIES", SqlDbType.Structured);
            param1.Value = dtCriteria;

            SqlParameter param2 = cmd.Parameters.AddWithValue("@ARR_PROC", SqlDbType.Structured);
            param2.Value = dtProc;

            SqlParameter param3 = cmd.Parameters.AddWithValue("@ARR_UNIT", SqlDbType.Structured);
            param3.Value = dtUnit;

            SqlParameter param4 = cmd.Parameters.AddWithValue("@ARR_ICU", SqlDbType.Structured);
            param4.Value = dtICU;

            cmd.Parameters.AddWithValue("@Flage", HidFlag);
            cmd.Parameters.AddWithValue("@REFFNO", objEmpanelSpecialistsDetailBO.REFNO);
            cmd.Parameters.AddWithValue("@HID", objEmpanelSpecialistsDetailBO.HID);
            cmd.Parameters.AddWithValue("@SPECIALIST_ID", objEmpanelSpecialistsDetailBO.SPECIALIST_ID);
            cmd.Parameters.AddWithValue("@SPECIALITY_ID", objEmpanelSpecialistsDetailBO.SPECIALITY);
            cmd.Parameters.AddWithValue("@SPECIALIST_NAME", objEmpanelSpecialistsDetailBO.SPECIALIST_NAME);
            if (objEmpanelSpecialistsDetailBO.MOBILE_NO.Length > 7)
                cmd.Parameters.AddWithValue("@MOBILE_NO", objEmpanelSpecialistsDetailBO.MOBILE_NO);
            else
                cmd.Parameters.AddWithValue("@MOBILE_NO", DBNull.Value);
            if (objEmpanelSpecialistsDetailBO.NO_CASES_HANDLED == 0)
                cmd.Parameters.AddWithValue("@NO_CASES_HANDLED", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@NO_CASES_HANDLED", objEmpanelSpecialistsDetailBO.NO_CASES_HANDLED);
            cmd.Parameters.AddWithValue("@QUALIFICATION", objEmpanelSpecialistsDetailBO.QUALIFICATION);
            if(objEmpanelSpecialistsDetailBO.REGISTRATION_NO!="")
            cmd.Parameters.AddWithValue("@REGISTRATION_NO", objEmpanelSpecialistsDetailBO.REGISTRATION_NO);
            else
                cmd.Parameters.AddWithValue("@REGISTRATION_NO",DBNull.Value);
            if (objEmpanelSpecialistsDetailBO.EXPERIENCE == 0)
                cmd.Parameters.AddWithValue("@EXPERIENCE", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@EXPERIENCE", objEmpanelSpecialistsDetailBO.EXPERIENCE);
            cmd.Parameters.AddWithValue("@CONTRACT_TYPE", objEmpanelSpecialistsDetailBO.CONTRACT_TYPE);
            cmd.Parameters.AddWithValue("@CREATED_BY", "");

            cmd.Parameters.AddWithValue("@SPECIALIST_CERTIFICATE", objEmpanelSpecialistsDetailBO.SPECIALIST_CERTIFICATE);
            cmd.Parameters.AddWithValue("@SPECIALIST_REMARKS", objEmpanelSpecialistsDetailBO.SPECIALIST_REMARKS);
            cmd.Parameters.AddWithValue("@OTHER_PRACTICING_HOSPITALS", objEmpanelSpecialistsDetailBO.SPECIALIST_OTHER_PRACTICING_HOSPITALS);
            cmd.Parameters.AddWithValue("@ICU", objEmpanelSpecialistsDetailBO.ICU);

            cmd.Parameters.AddWithValue("@DOCUEMNT1", objEmpanelSpecialistsDetailBO.DOCUEMNT1);
            cmd.Parameters.AddWithValue("@DOCUEMNT1_REMARKS", objEmpanelSpecialistsDetailBO.DOCUEMNT1_REMARKS);
            cmd.Parameters.AddWithValue("@DOCUEMNT2", objEmpanelSpecialistsDetailBO.DOCUEMNT2);
            cmd.Parameters.AddWithValue("@DOCUEMNT2_REMARKS", objEmpanelSpecialistsDetailBO.DOCUEMNT2_REMARKS);
            cmd.Parameters.AddWithValue("@DOCUEMNT3", objEmpanelSpecialistsDetailBO.DOCUEMNT3);
            cmd.Parameters.AddWithValue("@DOCUEMNT3_REMARKS", objEmpanelSpecialistsDetailBO.DOCUEMNT3_REMARKS);
            cmd.Parameters.AddWithValue("@DOCUEMNT4", objEmpanelSpecialistsDetailBO.DOCUEMNT4);
            cmd.Parameters.AddWithValue("@DOCUEMNT4_REMARKS", objEmpanelSpecialistsDetailBO.DOCUEMNT4_REMARKS);
            cmd.Parameters.AddWithValue("@DOCUEMNT5", objEmpanelSpecialistsDetailBO.DOCUEMNT5);
            cmd.Parameters.AddWithValue("@DOCUEMNT5_REMARKS", objEmpanelSpecialistsDetailBO.DOCUEMNT5_REMARKS);

            conn1.Open();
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
            if (conn1.State == ConnectionState.Open)
            {
                conn1.Close();
            }
        }
    }

    public DataTable FillEmpSpecialistInfoGrid(string Reffno,string Hid)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        try
        {
            string Strsql = "SELECT * FROM HOSP_EMPANEL_SPECIALISTS_DETAIL A LEFT OUTER JOIN MEDICALSPECIALITY B ON A.SPECIALITY_ID=B.SPECIALITYID WHERE REFNO =? AND HID=?";
            cmd = new OleDbCommand(Strsql, conn);
            cmd.Parameters.AddWithValue("@Reffno", Reffno);
            cmd.Parameters.AddWithValue("@Hid", Hid);
            Adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            Adpt.Fill(dt);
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

    public void DeleteSpecialistInfo(int SpecialistID)
    {
        OleDbCommand cmd = null;
        try
        {
            string QuriesStr = "DELETE FROM HOSP_EMPANEL_SPECIALISTS_DETAIL WHERE SPECIALIST_ID=? ";
            cmd = new OleDbCommand(QuriesStr, conn);
            cmd.Parameters.AddWithValue("@SpecialistID", SpecialistID);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
        }
    }

    public void DeleteSpecialistCriteria(string refno, string hid, string specialityId)
    {
        OleDbCommand cmd = null;
        try
        {
            string QuriesStr = "DELETE FROM HOSP_EMPANEL_SPECIALITY_CRITERIA WHERE REFNO=? and HID=? and SPECIALITYID=? ";
            cmd = new OleDbCommand(QuriesStr, conn);
            cmd.Parameters.AddWithValue("@refno", refno);
            cmd.Parameters.AddWithValue("@hid", hid);
            cmd.Parameters.AddWithValue("@specialityId", specialityId);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
        }
    }

    public void DeleteSpecialistProcedure(string refno, string hid, string specialityId)
    {
        OleDbCommand cmd = null;
        try
        {
            string QuriesStr = "DELETE FROM HOSP_EMPANEL_SPECIALITY_PROC WHERE REFNO=? and HID=? and SPECIALITYID=? ";
            cmd = new OleDbCommand(QuriesStr, conn);
            cmd.Parameters.AddWithValue("@refno", refno);
            cmd.Parameters.AddWithValue("@hid", hid);
            cmd.Parameters.AddWithValue("@specialityId", specialityId);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
        }
    }

    public void DeleteSpecialistUnit(string refno, string hid, string specialityId)
    {
        OleDbCommand cmd = null;
        try
        {
            string QuriesStr = "DELETE FROM HOSP_EMPANEL_SPECIALITY_UNIT WHERE REFNO=? and HID=? and SPECIALITYID=? ";
            cmd = new OleDbCommand(QuriesStr, conn);
            cmd.Parameters.AddWithValue("@refno", refno);
            cmd.Parameters.AddWithValue("@hid", hid);
            cmd.Parameters.AddWithValue("@specialityId", specialityId);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
        }
    }

    public void DeleteSpecialistICU(string refno, string hid, string specialityId)
    {
        OleDbCommand cmd = null;
        try
        {
            string QuriesStr = "DELETE FROM HOSP_EMPANEL_SPECIALITY_ICU WHERE REFNO=? and HID=? and SPECIALITYID=? ";
            cmd = new OleDbCommand(QuriesStr, conn);
            cmd.Parameters.AddWithValue("@refno", refno);
            cmd.Parameters.AddWithValue("@hid", hid);
            cmd.Parameters.AddWithValue("@specialityId", specialityId);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        finally
        {
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
        }
    }
    #endregion

    #region PanTanDetail
    public void InsertUpdatePanTanDetail(HospitalEmpanelmentDataBO objHospitalEmpanelmentDataBO)
    {
        OleDbCommand cmd = null;
        bool flag = false;
        try
        {
            cmd = new OleDbCommand("UpdateEmpHospitalPanTanDetailInfo", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@REFFNO", objHospitalEmpanelmentDataBO.REFNO);
            cmd.Parameters.AddWithValue("@HID", objHospitalEmpanelmentDataBO.HID);
            cmd.Parameters.AddWithValue("@PANTYPE", objHospitalEmpanelmentDataBO.PAN_TYPE);
            cmd.Parameters.AddWithValue("@PANNO", objHospitalEmpanelmentDataBO.PAN_NO);
            cmd.Parameters.AddWithValue("@TANNO", objHospitalEmpanelmentDataBO.TAN_NO);
            cmd.Parameters.AddWithValue("@SERVICETAXREGNO", objHospitalEmpanelmentDataBO.SERVICE_TAX_REG_NO);
            cmd.Parameters.AddWithValue("@NAMEONPANCARD", objHospitalEmpanelmentDataBO.NAME_ON_PAN_CARD);
            cmd.Parameters.AddWithValue("@FATHERPROMOTERNAME", objHospitalEmpanelmentDataBO.FATHER_PROMOTER_NAME);
            if (objHospitalEmpanelmentDataBO.DATE_OF_INCORPORATION != "")
            {
                cmd.Parameters.AddWithValue("@DATEOFINCORPORATION", Convert.ToDateTime(objHospitalEmpanelmentDataBO.DATE_OF_INCORPORATION));
            }
            else
            {
                cmd.Parameters.AddWithValue("@DATEOFINCORPORATION", DBNull.Value);
            }
            cmd.Parameters.AddWithValue("@SCANNEDFILE", objHospitalEmpanelmentDataBO.SCANNED_FILE);
            if (objHospitalEmpanelmentDataBO.TAX_EXEMPT.Equals("Y"))
            {
                flag = true;
                cmd.Parameters.AddWithValue("@TAXEXEMPT", flag);
            }
            else
            {
                cmd.Parameters.AddWithValue("@TAXEXEMPT", flag);
            }
            if (objHospitalEmpanelmentDataBO.TDS_PERCENT == 0)
            {
                cmd.Parameters.AddWithValue("@TDSPERCENT", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@TDSPERCENT", objHospitalEmpanelmentDataBO.TDS_PERCENT);
            }
            if (objHospitalEmpanelmentDataBO.EXEMPT_FROM_DATE != "")
            {
                cmd.Parameters.AddWithValue("@EXEMPTFROMDATE", Convert.ToDateTime(objHospitalEmpanelmentDataBO.EXEMPT_FROM_DATE));
            }
            else
            {
                cmd.Parameters.AddWithValue("@EXEMPTFROMDATE", DBNull.Value);
            }
            if (objHospitalEmpanelmentDataBO.EXEMPT_TO_DATE != "")
            {
                cmd.Parameters.AddWithValue("@EXEMPTTODATE", Convert.ToDateTime(objHospitalEmpanelmentDataBO.EXEMPT_TO_DATE));
            }
            else
            {
                cmd.Parameters.AddWithValue("@EXEMPTTODATE", DBNull.Value);
            }
            cmd.Parameters.AddWithValue("@TAXEXEMPTREASON", objHospitalEmpanelmentDataBO.TAX_EXEMPT_REASON);
            if (objHospitalEmpanelmentDataBO.SERVICE_TAX_REG_FROM != "")
            {
                cmd.Parameters.AddWithValue("@SERVICETAXREGFROM", Convert.ToDateTime(objHospitalEmpanelmentDataBO.SERVICE_TAX_REG_FROM));
            }
            else
            {
                cmd.Parameters.AddWithValue("@SERVICETAXREGFROM", DBNull.Value);
            }
            if (objHospitalEmpanelmentDataBO.SERVICE_TAX_REG_TO != "")
            {
                cmd.Parameters.AddWithValue("@SERVICETAXREGTO", Convert.ToDateTime(objHospitalEmpanelmentDataBO.SERVICE_TAX_REG_TO));
            }
            else
            {
                cmd.Parameters.AddWithValue("@SERVICETAXREGTO", DBNull.Value);
            }
            cmd.Parameters.AddWithValue("@TAXEXEMPTCERT", objHospitalEmpanelmentDataBO.TAX_EXEMPT_CERT);
            cmd.Parameters.AddWithValue("@TANCERTIFICATE", objHospitalEmpanelmentDataBO.TAN_CERTIFICATE);
            cmd.Parameters.AddWithValue("@SERVICETAXCERT", objHospitalEmpanelmentDataBO.SERVICE_TAX_CERT);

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
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
        }
    }

    public DataTable FillPanTaxDetailInfo(string Reffno, string Hid)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        try
        {
            string Strsql = "SELECT PAN_TYPE,PAN_NO,TAN_NO,SERVICE_TAX_REG_NO,NAME_ON_PAN_CARD,FATHER_PROMOTER_NAME,CONVERT(VARCHAR(10),DATE_OF_INCORPORATION,103),SCANNED_FILE,TAX_EXEMPT,TDS_PERCENT,CONVERT(VARCHAR(10),EXEMPT_FROM_DATE,103),CONVERT(VARCHAR(10),EXEMPT_TO_DATE,103),TAX_EXEMPT_REASON,CONVERT(VARCHAR(10),SERVICE_TAX_REG_FROM,103),CONVERT(VARCHAR(10),SERVICE_TAX_REG_TO,103),TAX_EXEMPT_CERT,TAN_CERTIFICATE,SERVICE_TAX_CERT  FROM HOSPITAL_EMPANELMENT_DATA WHERE REFNO =? AND HID=?";
            cmd = new OleDbCommand(Strsql, conn);
            cmd.Parameters.AddWithValue("@Reffno", Reffno);
            cmd.Parameters.AddWithValue("@Reffno", Hid);
            Adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            Adpt.Fill(dt);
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

    #region BankDetail
    public void InsertUpdateBankDetail(HospitalEmpanelmentDataBO objHospitalEmpanelmentDataBO)
    {
        OleDbCommand cmd = null;
        try
        {
            string StrSql = " UPDATE HOSPITAL_EMPANELMENT_DATA SET PROVIDER_BANK=?,PROVIDER_BANK_BRANCH=?,PROVIDER_IFSC_CODE=?,PROVIDER_ACCOUNT_TYPE=?,PROVIDER_ACCOUNT_NO=?,PROVIDER_BEN_NAME=? WHERE REFNO=? AND HID=?";
            cmd = new OleDbCommand(StrSql, conn);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@PROVIDERBANK", objHospitalEmpanelmentDataBO.PROVIDER_BANK);
            cmd.Parameters.AddWithValue("@PROVIDERBANKBRANCH", objHospitalEmpanelmentDataBO.PROVIDER_BANK_BRANCH);
            cmd.Parameters.AddWithValue("@PROVIDERIFSCCODE", objHospitalEmpanelmentDataBO.PROVIDER_IFSC_CODE);
            cmd.Parameters.AddWithValue("@PROVIDERACCOUNTTYPE", objHospitalEmpanelmentDataBO.PROVIDER_ACCOUNT_TYPE);
            cmd.Parameters.AddWithValue("@PROVIDERACCOUNTNO", objHospitalEmpanelmentDataBO.PROVIDER_ACCOUNT_NO);
            cmd.Parameters.AddWithValue("@PROVIDERBENNAME", objHospitalEmpanelmentDataBO.PROVIDER_BEN_NAME);
            cmd.Parameters.AddWithValue("@REFFNO", objHospitalEmpanelmentDataBO.REFNO);
            cmd.Parameters.AddWithValue("@HID", objHospitalEmpanelmentDataBO.HID);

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
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
        }
    }

    #endregion

    #region Provider Speciality wise Infrastructure Details
    public void ProviderSpecialityDetails(DataTable dtTable, string ReffNo, string strHid)
    {
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_EMPANEL_SPECIALITY_DETAILS", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlParameter param = cmd.Parameters.AddWithValue("@SPECIALITY_DETAILS", SqlDbType.Structured);
            param.Value = dtTable;
            cmd.Parameters.AddWithValue("@REFNO", ReffNo);
            cmd.Parameters.AddWithValue("@HID", strHid);
            cmd.Parameters.AddWithValue("@CREATED_BY", ReffNo);

            conn1.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }

    }
    public DataTable SelectSpeciality(string refno,string hid)
    {
        DataTable dtTable = null;
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        try
        {
            dtTable = new DataTable();
            
            /*
             string strQry = "SELECT  A.*,B.REFNO,B.HID,B.AVAILABLE,B.AVAILABE_CAMP,B.ANESTHETIST_24BY7,B.OT,B.STERILLITY,B.TOTAL_BEDS,B.ICU_BEDS, " +
                            " B.NO_BEDS_POST_OP_FACILITY,B.NO_BEDS_STEP_DOWN_FACILITY,B.EQUIPMENT_IN_THEATRES,B.SPECIALITY_ID FROM MEDICALSPECIALITY A LEFT JOIN " +
                            " ( SELECT * FROM  HOSP_EMPANEL_SPEC_WISE_INF_DETAILS WHERE REFNO= ? and HID= ?) B ON A.SPECIALITYID=B.SPECIALITY_ID order by A.SPECIALITYNAME asc";
             */
            //Added by Nithya on 24-10-2013
            string strQry = "SELECT  A.*,B.REFNO,B.HID,B.AVAILABLE,B.AVAILABE_CAMP,B.ANESTHETIST_24BY7,B.OT,B.STERILLITY,B.TOTAL_BEDS,B.ICU_BEDS, " +
               " B.NO_BEDS_POST_OP_FACILITY,B.NO_BEDS_STEP_DOWN_FACILITY,B.EQUIPMENT_IN_THEATRES,B.SPECIALITY_ID FROM MEDICALSPECIALITY A LEFT JOIN " +
               " ( SELECT * FROM  HOSP_EMPANEL_SPEC_WISE_INF_DETAILS WHERE REFNO= ? and HID= ?) B ON A.SPECIALITYID=B.SPECIALITY_ID where A.ACTIVE='Y' ";

            strQry += " UNION SELECT  A.*,B.REFNO,B.HID,B.AVAILABLE,B.AVAILABE_CAMP,B.ANESTHETIST_24BY7,B.OT,B.STERILLITY,B.TOTAL_BEDS,B.ICU_BEDS, " +
                          " B.NO_BEDS_POST_OP_FACILITY,B.NO_BEDS_STEP_DOWN_FACILITY,B.EQUIPMENT_IN_THEATRES,B.SPECIALITY_ID FROM MEDICALSPECIALITY A INNER JOIN " +
                          " ( SELECT * FROM  HOSP_EMPANEL_SPEC_WISE_INF_DETAILS WHERE REFNO= ? and HID= ?) B ON A.SPECIALITYID=B.SPECIALITY_ID where A.ACTIVE='N' ";
           
            strQry += " order by A.SPECIALITYNAME asc";

            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("@refno", refno);
            cmd.Parameters.AddWithValue("@hid", hid);
           
            //Added by Nithya on 24-10-2013
            cmd.Parameters.AddWithValue("@Srefno", refno);
            cmd.Parameters.AddWithValue("@Shid", hid);
            
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dtTable);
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
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }

        return dtTable;
    }

    public DataTable SelectMedicalSpeciality()
    {
        DataTable dtTable = null;
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        try
        {
            dtTable = new DataTable();
            //string strQry = "select * from MEDICALSPECIALITY order by SPECIALITYNAME asc";
            //Added by Nithya on 24-10-2013
            string strQry = "select * from MEDICALSPECIALITY where ACTIVE='Y' order by SPECIALITYNAME asc";
            cmd = new OleDbCommand(strQry, conn);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dtTable);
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
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dtTable;
    }
    public DataTable SelectMedicalSpeciality(string entityType)
    {
        DataTable dtTable = null;
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        try
        {
            dtTable = new DataTable();
            //string strQry = "select * from MEDICALSPECIALITY order by SPECIALITYNAME asc";
            //Added by Nithya on 24-10-2013
            string strQry = "select * from MEDICALSPECIALITY where ACTIVE='Y' and ENTITYTYPE=? order by SPECIALITYNAME asc";
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("@ventityType", entityType);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dtTable);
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
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dtTable;
    }
    #endregion

    #region Provider Past Performance
  public void InsertProviderPastPerformance(DataTable dtTable, HospitalEmpanelmentDataBO objHospitalEmpanelmentDataBO)
    { 
     SqlCommand cmd = null;
     try
     {
         cmd = new SqlCommand("USP_INSERT_PROVIDER_PASTPERFORMANCE", conn1);
         cmd.CommandType = CommandType.StoredProcedure;
         SqlParameter param1 = cmd.Parameters.AddWithValue("@ARR_PROVIDER_PASTPERFORMANCE", SqlDbType.Structured);
         param1.Value = dtTable;

         cmd.Parameters.AddWithValue("@REFNO", objHospitalEmpanelmentDataBO.REFNO);
         cmd.Parameters.AddWithValue("@HID", objHospitalEmpanelmentDataBO.HID);
         //if(objHospitalEmpanelmentDataBO.OUT_PATIENTS_CASES_CURR_YEAR==0)
         //    cmd.Parameters.AddWithValue("@OUT_PATIENTS_CASES_CURR_YEAR", DBNull.Value);
         //else
        cmd.Parameters.AddWithValue("@OUT_PATIENTS_CASES_CURR_YEAR", objHospitalEmpanelmentDataBO.OUT_PATIENTS_CASES_CURR_YEAR);
        if (objHospitalEmpanelmentDataBO.OUT_PATIENTS_CASES_PREV_YEAR == 0)
            cmd.Parameters.AddWithValue("@OUT_PATIENTS_CASES_PREV_YEAR", DBNull.Value);
        else
            cmd.Parameters.AddWithValue("@OUT_PATIENTS_CASES_PREV_YEAR", objHospitalEmpanelmentDataBO.OUT_PATIENTS_CASES_PREV_YEAR);

        if (objHospitalEmpanelmentDataBO.OUT_PATIENTS_CASES_TWO_YEARS_PAST == 0)
            cmd.Parameters.AddWithValue("@OUT_PATIENTS_CASES_TWO_YEARS_PAST", DBNull.Value);
        else
            cmd.Parameters.AddWithValue("@OUT_PATIENTS_CASES_TWO_YEARS_PAST", objHospitalEmpanelmentDataBO.OUT_PATIENTS_CASES_TWO_YEARS_PAST);
        if (objHospitalEmpanelmentDataBO.IN_PATIENTS_CASES_CURR_YEAR == 0)
            cmd.Parameters.AddWithValue("@IN_PATIENTS_CASES_CURR_YEAR", DBNull.Value);
        else
            cmd.Parameters.AddWithValue("@IN_PATIENTS_CASES_CURR_YEAR", objHospitalEmpanelmentDataBO.IN_PATIENTS_CASES_CURR_YEAR);
        if (objHospitalEmpanelmentDataBO.IN_PATIENTS_CASES_PREV_YEAR == 0)
            cmd.Parameters.AddWithValue("@IN_PATIENTS_CASES_PREV_YEAR", DBNull.Value);
        else
            cmd.Parameters.AddWithValue("@IN_PATIENTS_CASES_PREV_YEAR", objHospitalEmpanelmentDataBO.IN_PATIENTS_CASES_PREV_YEAR);
        if (objHospitalEmpanelmentDataBO.IN_PATIENTS_CASES_TWO_YEARS_PAST == 0)
            cmd.Parameters.AddWithValue("@IN_PATIENTS_CASES_TWO_YEARS_PAST", DBNull.Value);
        else
            cmd.Parameters.AddWithValue("@IN_PATIENTS_CASES_TWO_YEARS_PAST", objHospitalEmpanelmentDataBO.IN_PATIENTS_CASES_TWO_YEARS_PAST);

         cmd.Parameters.AddWithValue("@CREATED_BY", objHospitalEmpanelmentDataBO.CREATED_BY);


         conn1.Open();
         cmd.ExecuteNonQuery();
     }
     catch (Exception Ex)
     {
         throw Ex;
     }
     finally
     {
         if (conn1.State != ConnectionState.Closed)
         {
             conn1.Close();
         }
         if (cmd != null) cmd.Dispose();
     }

        
    
    }
    #endregion

    #region Authorized Applicant Information

    public void InsertAuthorizedApplicantInfo(HospitalEmpanelmentDataBO objHospitalEmpanelmentDataBO)
    {
        OleDbCommand cmd = null;
        try
        {
            string strQry = "UPDATE HOSPITAL_EMPANELMENT_DATA SET DETAILS_FACULTY_FULL_TIME=?,FUTURE_EXPANSION_PLANS=?,APPLICANT_DEPARTMENT=?,APPLICANT_NAME=?,APPLICANT_JOB_ROLE=?,APPLICANT_EMAIL_ID=?,APPLICANT_TELEPHONE_NO=?,APPLICANT_FAX_NO=?,APPLICANT_MOBILE_NO=?,LASTMODIFIEDDATE=SYSDATETIME() WHERE REFNO=? AND HID=?";
            cmd = new OleDbCommand(strQry, conn);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@DETAILS_FACULTY_FULL_TIME", objHospitalEmpanelmentDataBO.DETAILS_FACULTY_FULL_TIME);
            cmd.Parameters.AddWithValue("@FUTURE_EXPANSION_PLANS", objHospitalEmpanelmentDataBO.FUTURE_EXPANSION_PLANS);
            cmd.Parameters.AddWithValue("@APPLICANT_DEPARTMENT", objHospitalEmpanelmentDataBO.APPLICANT_DEPARTMENT);
            cmd.Parameters.AddWithValue("@APPLICANT_NAME", objHospitalEmpanelmentDataBO.APPLICANT_NAME);
            cmd.Parameters.AddWithValue("@APPLICANT_JOB_ROLE", objHospitalEmpanelmentDataBO.APPLICANT_JOB_ROLE);
            cmd.Parameters.AddWithValue("@APPLICANT_EMAIL_ID", objHospitalEmpanelmentDataBO.APPLICANT_EMAIL_ID);
            cmd.Parameters.AddWithValue("@APPLICANT_TELEPHONE_NO", objHospitalEmpanelmentDataBO.APPLICANT_TELEPHONE_NO);
            cmd.Parameters.AddWithValue("@APPLICANT_FAX_NO", objHospitalEmpanelmentDataBO.APPLICANT_FAX_NO);
            cmd.Parameters.AddWithValue("@APPLICANT_MOBILE_NO", objHospitalEmpanelmentDataBO.APPLICANT_MOBILE_NO);
            cmd.Parameters.AddWithValue("@REFFNO", objHospitalEmpanelmentDataBO.REFNO);
            cmd.Parameters.AddWithValue("@HID", objHospitalEmpanelmentDataBO.HID);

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
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
        }
    }
    #endregion

    #region History
    public DataTable displayhistoryGV(string Reffno)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        try
        {
            string Strsql = "SELECT REFNO,HID,PROVIDER_STATUS,(CONVERT(VARCHAR,PROVIDER_SUBMIT_TIME,103)+' '+Right(CONVERT(VARCHAR,PROVIDER_SUBMIT_TIME,100),7))PROVIDER_SUBMIT_TIME1,VALIDATOR_STATUS ,(CONVERT(VARCHAR,APPROVE_TIME,103)+' '+right(CONVERT(VARCHAR,APPROVE_TIME,100),7))APPROVE_TIME1,APPROVE_STATUS ,(CONVERT(VARCHAR,VALIDATOR_TIME,103)+' '+right(CONVERT(VARCHAR,VALIDATOR_TIME,100),7))VALIDATOR_TIME1,CURRENT_STATUS,VALIDATOR_BY,APPROVE_BY," +
                            " (CONVERT(varchar, datepart(day, VALIDATOR_TIME-PROVIDER_SUBMIT_TIME)-1) +' '+ CONVERT(varchar,datepart(hour, VALIDATOR_TIME-PROVIDER_SUBMIT_TIME) )+ ':'+ CONVERT(varchar,datepart(minute, VALIDATOR_TIME-PROVIDER_SUBMIT_TIME))+ ':'+ CONVERT(varchar,datepart(second, VALIDATOR_TIME-PROVIDER_SUBMIT_TIME))) as TATV,(CONVERT(varchar, datepart(day, APPROVE_TIME-VALIDATOR_TIME)-1) +' '+ CONVERT(varchar,datepart(hour, APPROVE_TIME-VALIDATOR_TIME) )+ ':'+ CONVERT(varchar,datepart(minute, APPROVE_TIME-VALIDATOR_TIME))+ ':'+ CONVERT(varchar,datepart(second, APPROVE_TIME-VALIDATOR_TIME)))  as TATA FROM HOSPITAL_EMPANELMENT_DATA " +
                            " WHERE REFNO=? and PROVIDER_STATUS !='DRAFT' ";

            cmd = new OleDbCommand(Strsql, conn);
            cmd.Parameters.AddWithValue("@Reffno", Reffno);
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

    public DataTable displayAccreditationhistoryGV(string Reffno, string Hid,string entitytype,string entitycode)
        {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        try
        {
            string Strsql = "SELECT HA.REFNO,HA.HID,HA.ACC_CERT_TYPE_ID,CONVERT(VARCHAR(10),HA.EFFECTIVE_DATE,103)EFFECTIVE_DATE,HA.UPLOAD_FILE,MT.MASTER_TYPE_DATA FROM HOSP_EMPANEL_ACC_CERTIFÌCATIONS HA LEFT OUTER JOIN  MASTER_TYPE_DATABASE MT ON HA.ACC_CERT_TYPE_ID=MT.MASTER_TYPE_DATA_ID WHERE REFNO =? AND HID=? AND ENTITY_TYPE=? and ENTITY_CODE=? ";
            cmd = new OleDbCommand(Strsql, conn);
            cmd.Parameters.AddWithValue("@Reffno", Reffno);
            cmd.Parameters.AddWithValue("@Hid", Hid);
            cmd.Parameters.AddWithValue("@entitytype", entitytype);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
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

    public string GetMaxHid(string reffno)
    {
        string MaxHid = "";
        DataTable dt = new DataTable();
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        try
        {
            string Strsql = "SELECT MAX(HID) HID FROM HOSPITAL_EMPANELMENT_DATA WHERE REFNO =? and PROVIDER_STATUS !='DRAFT'";
            cmd = new OleDbCommand(Strsql, conn);
            cmd.Parameters.AddWithValue("@Reffno", reffno);
            Adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            Adpt.Fill(dt);
            MaxHid = Convert.ToString(dt.Rows[0]["HID"]);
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
            if (dt != null)
            {
                dt.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return MaxHid;
    }

    public DataTable DisplayRequestTextFields(string Reffno, string Hid)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        try
        {
            string Strsql = "SELECT A.* , P.ENTITYNAME PAYER_ENTITYNAME,B.HEALTHSCHEME,C.ENTITYNAME,(CASE WHEN A.IS_PROVIDER_NEW='1' THEN 'No' ELSE 'Yes'END)IS_PROVIDER_NEW1, CONVERT(VARCHAR,A.REGISTRATION_DATE,103)REGISTRATION_DATE1,CONVERT(VARCHAR,A.EXPIRY_DATE,103)EXPIRY_DATE1,CONVERT(VARCHAR,A.EXEMPT_FROM_DATE,103)EXEMPT_FROM_DATE1,CONVERT(VARCHAR,A.EXEMPT_TO_DATE,103)EXEMPT_TO_DATE1,CONVERT(VARCHAR,A.SERVICE_TAX_REG_FROM,103)SERVICE_TAX_REG_FROM1,CONVERT(VARCHAR,A.SERVICE_TAX_REG_TO,103)SERVICE_TAX_REG_TO1,(CONVERT(VARCHAR,A.PROVIDER_SUBMIT_TIME,103)+' '+CONVERT(VARCHAR,A.PROVIDER_SUBMIT_TIME,108))PROVIDER_SUBMIT_TIME1,(CONVERT(VARCHAR,A.APPROVE_TIME,103)+' '+CONVERT(VARCHAR,A.APPROVE_TIME,108))APPROVE_TIME1,(CONVERT(VARCHAR,A.VALIDATOR_TIME,103)+' '+CONVERT(VARCHAR,A.VALIDATOR_TIME,108))VALIDATOR_TIME1, " +
                              " CONVERT(VARCHAR,A.DATE_OF_INCORPORATION,103)DATE_OF_INCORPORATION1,a.FAX FROM HOSPITAL_EMPANELMENT_DATA A LEFT OUTER JOIN PAYER_HEALTHSCHEME B ON A.PAYER_CODE=B.ENTITYCODE AND A.PAYER_SCHEME=B.SCHEMEID LEFT OUTER JOIN MASTERBANK C ON A.PROVIDER_BANK=C.ENTITYCODE  LEFT OUTER JOIN POWER_ENTITYVIEW P on A.PAYER_CODE=P.ENTITYCODE WHERE REFNO=? AND HID=?";

            cmd = new OleDbCommand(Strsql, conn);
            cmd.Parameters.AddWithValue("@Reffno", Reffno);
            cmd.Parameters.AddWithValue("@Hid", Hid);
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

    public DataTable DisplayFunctionaryGV(string Reffno, string Hid, string entitytype, string entitycode)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        try
        {
            string Strsql = "SELECT MF.REFNO ,MF.HID,MF.FUNCTIONARY_TYPE_ID,MF.FUNCTIONARY,MF.MOBILE,MF.FAX,MF.EMAIL,MT.MASTER_TYPE_DATA  FROM HOSP_EMPANEL_PROVIDER_FUNCTIONARIES MF LEFT OUTER JOIN MASTER_TYPE_DATABASE MT ON MF.FUNCTIONARY_TYPE_ID=MT.MASTER_TYPE_DATA_ID WHERE MF.REFNO=? AND MF.HID=? AND ENTITY_TYPE=? and entity_code=?";
            cmd = new OleDbCommand(Strsql, conn);
            cmd.Parameters.AddWithValue("@Reffno", Reffno);
            cmd.Parameters.AddWithValue("@Hid", Hid);
            cmd.Parameters.AddWithValue("@entitytype", entitytype);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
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

    public DataTable GetSpecialityList(string Reffno, string Hid)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
		string Strsql = "";
        try
        {
            //if (Approverspl.Equals("APPROVED"))
            //{
            //    Strsql = "select SPECIALITY from HOSP_EMPANEL_SPEC_WISE_INF_DETAILS WHERE REFNO=? AND HID=? and APPROVER_APPROVE= 1";
            //}
            //else
            //{
            Strsql = "select b.SPECIALITYNAME SPECIALITY from HOSP_EMPANEL_SPECIALISTS_DETAIL A INNER JOIN MEDICALSPECIALITY b on a.SPECIALITY_ID=b.SPECIALITYID WHERE REFNO=? AND HID=?";
           // }
            cmd = new OleDbCommand(Strsql, conn);
            cmd.Parameters.AddWithValue("@Reffno", Reffno);
            cmd.Parameters.AddWithValue("@Hid", Hid);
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
    public DataTable DisplaySpecialityInfraDetailsGV(string Reffno, string Hid)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        try
        {
            string Strsql = "SELECT HS.REFNO,HS.HID,B.SPECIALITYNAME,B.SPECIALITYID ,(CASE WHEN HS.AVAILABLE='1' THEN 'Y' ELSE 'N' END)AVAILABLE, " +
                            " (CASE WHEN HS.ANESTHETIST_24BY7='1' THEN 'Y' ELSE 'N' END)ANESTHETIST_24BY7, " +
                            " (CASE WHEN HS.AVAILABE_CAMP='1' THEN 'Y' ELSE 'N' END)AVAILABE_CAMP,HS.NO_BEDS_POST_OP_FACILITY, " +
                            " HS.NO_BEDS_STEP_DOWN_FACILITY,(CASE WHEN HS.OT='1' THEN 'Y' ELSE 'N' END)OT,HS.EQUIPMENT_IN_THEATRES, " +
                            " HS.ICU_BEDS,(CASE WHEN HS.STERILLITY='1' THEN 'Y' ELSE 'N' END)STERILLITY,HS.TOTAL_BEDS, " +
                            " HS.APPROVER_APPROVE,VALIDATER_APPROVE  FROM HOSP_EMPANEL_SPEC_WISE_INF_DETAILS HS   " +
                            " LEFT OUTER JOIN MEDICALSPECIALITY B ON HS.SPECIALITY_ID=B.SPECIALITYID  " +
                            " WHERE HS.REFNO=? AND HS.HID=? ORDER BY B.SPECIALITYNAME ";
            cmd = new OleDbCommand(Strsql, conn);
            cmd.Parameters.AddWithValue("@Reffno", Reffno);
            cmd.Parameters.AddWithValue("@Hid", Hid);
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

    public DataTable DisplaycategoryBedInfraDetailsGV(string Reffno, string Hid, string entitytype, string entitycode)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        try
        {
            string Strsql = "SELECT HB.REFNO,HB.HID,HB.CATEGORYID,(CASE WHEN HB.AVAILABLE='1' THEN 'Yes' ELSE 'No' END)AVAILABLE ,HB.TOTAL_BEDS,HB.NO_BEDS_FEMALE ,HB.NO_BEDS_MALE ,HB.EQUIPMENTS,HB.EQUPMENT_PHOTO_FILE,MT.MASTER_TYPE_DATA_ID,MT.MASTER_TYPE_DATA ,HB.APPROVER_APPROVE,HB.VALIDATER_APPROVE FROM HOSP_EMPANEL_CATEG_WISE_BED_INFRAST HB LEFT OUTER JOIN MASTER_TYPE_DATABASE MT ON HB.CATEGORYID=MT.MASTER_TYPE_DATA_ID WHERE HB.REFNO=? AND HB.HID=? AND MT.ENTITY_TYPE= ? and entity_code=?";
            cmd = new OleDbCommand(Strsql, conn);
            cmd.Parameters.AddWithValue("@Reffno", Reffno);
            cmd.Parameters.AddWithValue("@Hid", Hid);
            cmd.Parameters.AddWithValue("@Entitytype", entitytype);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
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

    public DataTable DisplayCriticalFacilitiesDetailsGV(string Reffno, string Hid, string entitytype, string entitycode)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        try
        {
            //string Strsql = "SELECT (CASE WHEN HC.AVAILABLE='1' THEN 'Y' ELSE 'N' END)AVAILABLE,HC.CRITICAL_FACILITIESID,HC.HID,HC.REFNO,(CASE WHEN HC.TWENTY4BY7='1' THEN 'Y' ELSE 'N' END)TWENTY4BY7,(CASE WHEN HC.IS_INHOUSE='1' THEN 'InHouse' ELSE 'OutSource'END)IS_INHOUSE ,(CAST(HC.WORKING_HOURS_FROM AS VARCHAR) +'-'+CAST(HC.WORKING_HOURS_TO AS VARCHAR)) WORKING_TIME,HC.UPLOAD_AFFIDAVIT_FILE,MT.MASTER_TYPE_DATA_ID,MT.MASTER_TYPE_DATA FROM HOSP_EMPANEL_CRITICAL_FACILITIES_DETAILS HC LEFT OUTER JOIN MASTER_TYPE_DATABASE MT ON HC.CRITICAL_FACILITIESID=MT.MASTER_TYPE_DATA_ID WHERE HC.REFNO=? AND HC.HID=?";
            string Strsql = "SELECT (CASE WHEN HC.AVAILABLE='1' THEN 'Yes' ELSE 'No' END)AVAILABLE,HC.CRITICAL_FACILITIESID,HC.HID,HC.REFNO,(CASE WHEN HC.TWENTY4BY7='1' THEN 'Yes' ELSE 'No' END)TWENTY4BY7,(CASE WHEN HC.IS_INHOUSE='1' THEN 'InHouse' ELSE 'OutSource'END)IS_INHOUSE ,CONVERT(VARCHAR,WORKING_HOURS_FROM,100)+'-'+ CONVERT(VARCHAR,WORKING_HOURS_TO,100) WORKING_TIME,HC.UPLOAD_AFFIDAVIT_FILE,MT.MASTER_TYPE_DATA_ID,MT.MASTER_TYPE_DATA FROM HOSP_EMPANEL_CRITICAL_FACILITIES_DETAILS HC LEFT OUTER JOIN MASTER_TYPE_DATABASE MT ON HC.CRITICAL_FACILITIESID=MT.MASTER_TYPE_DATA_ID WHERE HC.REFNO=? AND HC.HID=? AND MT.ENTITY_TYPE=? and mt.entity_code=?";
            cmd = new OleDbCommand(Strsql, conn);
            cmd.Parameters.AddWithValue("@Reffno", Reffno);
            cmd.Parameters.AddWithValue("@Hid", Hid);
            cmd.Parameters.AddWithValue("@Entitytype", entitytype);
            cmd.Parameters.AddWithValue("@Entitytype", entitycode);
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

    public DataTable DisplayEquipmentDetailsGV(string Reffno, string Hid, string entitytype,string entitycode)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        try
        {
            string Strsql = "SELECT HE.EQUIPMENT_TYPEID,HE.EQUIPMENT_MODELS,HE.HID,HE.REFNO,HE.NO_EQUIPMENTS,HE.UPLOAD_FILE,MT.MASTER_TYPE_DATA_ID,MT.MASTER_TYPE_DATA FROM HOSP_EMPANEL_EQUIPMENT_DETAILS HE LEFT OUTER JOIN MASTER_TYPE_DATABASE MT ON HE.EQUIPMENT_TYPEID=MT.MASTER_TYPE_DATA_ID WHERE HE.REFNO=? AND HE.HID=? AND MT.ENTITY_TYPE=? and entity_code=?";
            cmd = new OleDbCommand(Strsql, conn);
            cmd.Parameters.AddWithValue("@Reffno", Reffno);
            cmd.Parameters.AddWithValue("@Hid", Hid);
            cmd.Parameters.AddWithValue("@Entitytype", entitytype);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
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

    public DataTable DisplaySpecialityPerformanceGV(string Reffno, string Hid)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        try
        {
            string Strsql = "SELECT HE.EQUIPMENT_TYPEID,HE.EQUIPMENT_MODELS,HE.HID,HE.REFNO,HE.NO_EQUIPMENTS,HE.UPLOAD_FILE,MT.MASTER_TYPE_DATA_ID,MT.MASTER_TYPE_DATA FROM HOSP_EMPANEL_EQUIPMENT_DETAILS HE LEFT OUTER JOIN MASTER_TYPE_DATABASE MT ON HE.EQUIPMENT_TYPEID=MT.MASTER_TYPE_DATA_ID WHERE HE.REFNO=? AND HE.HID=?";
            cmd = new OleDbCommand(Strsql, conn);
            cmd.Parameters.AddWithValue("@Reffno", Reffno);
            cmd.Parameters.AddWithValue("@Hid", Hid);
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

    public DataTable DisplaySpecialistsDetailsGVs(string Reffno, string Hid)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        try
        {
            string Strsql = "SELECT A.*,B.* FROM HOSP_EMPANEL_SPECIALISTS_DETAIL A LEFT OUTER JOIN MEDICALSPECIALITY B " +
                            " ON A.SPECIALITY_ID =B.SPECIALITYID WHERE REFNO=? AND HID=? ";
            cmd = new OleDbCommand(Strsql, conn);
            cmd.Parameters.AddWithValue("@Reffno", Reffno);
            cmd.Parameters.AddWithValue("@Hid", Hid);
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

    public DataTable DisplayOtherStaffDetailsGV(string Reffno, string Hid)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        try
        {
            string Strsql = "select * from HOSP_EMPANEL_OTHER_STAFF_DETAILS WHERE REFNO=? AND HID=?";
            cmd = new OleDbCommand(Strsql, conn);
            cmd.Parameters.AddWithValue("@Reffno", Reffno);
            cmd.Parameters.AddWithValue("@Hid", Hid);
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

    public void UpdateSplInfDetailsPayerApprove(string StrChk, string ReffNo, string strHid)
    {
        OleDbCommand cmd = null;
        OleDbCommand cmd1 = null;
        try
        {
            string Strquries = "UPDATE HOSP_EMPANEL_SPEC_WISE_INF_DETAILS SET APPROVER_APPROVE='1',APRAPPROVETIME=SYSDATETIME() WHERE SPECIALITY_ID IN(" + StrChk + ") and REFNO=? AND HID=?";
            string Strquries1 = "UPDATE HOSP_EMPANEL_SPEC_WISE_INF_DETAILS SET APPROVER_APPROVE='0',APRAPPROVETIME=SYSDATETIME() WHERE SPECIALITY_ID NOT IN(" + StrChk + ") and REFNO=? AND HID=?";

            cmd = new OleDbCommand(Strquries, conn);
            // cmd.Parameters.AddWithValue("@StrChk", StrChk);
            cmd.Parameters.AddWithValue("@REFNO", ReffNo);
            cmd.Parameters.AddWithValue("@HID", strHid);

            cmd1 = new OleDbCommand(Strquries1, conn);
            // cmd1.Parameters.AddWithValue("@StrChk", StrChk);
            cmd1.Parameters.AddWithValue("@REFNO", ReffNo);
            cmd1.Parameters.AddWithValue("@HID", strHid);
            conn.Open();
            cmd.ExecuteNonQuery();
            cmd1.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (cmd1 != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }

    public void UpdateSplInfDetailsValidatorValidated(string StrChk, string ReffNo, string strHid)
    {
        OleDbCommand cmd = null;
        OleDbCommand cmd1 = null;
        try
        {
            string Strquries = "UPDATE HOSP_EMPANEL_SPEC_WISE_INF_DETAILS SET VALIDATER_APPROVE='1',VALAPPROVETIME=SYSDATETIME() WHERE SPECIALITY_ID IN(" + StrChk + ") and REFNO=? AND HID=?";
            string Strquries1 = "UPDATE HOSP_EMPANEL_SPEC_WISE_INF_DETAILS SET VALIDATER_APPROVE='0',VALAPPROVETIME=SYSDATETIME() WHERE SPECIALITY_ID NOT IN(" + StrChk + ") and REFNO=? AND HID=?";

            cmd = new OleDbCommand(Strquries, conn);
            // cmd.Parameters.AddWithValue("@StrChk", StrChk);
            cmd.Parameters.AddWithValue("@REFNO", ReffNo);
            cmd.Parameters.AddWithValue("@HID", strHid);

            cmd1 = new OleDbCommand(Strquries1, conn);
            // cmd1.Parameters.AddWithValue("@StrChk", StrChk);
            cmd1.Parameters.AddWithValue("@REFNO", ReffNo);
            cmd1.Parameters.AddWithValue("@HID", strHid);
            conn.Open();
            cmd.ExecuteNonQuery();
            cmd1.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (cmd1 != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }

    public void UpdateCatagVBedDetailsPayerApprove(string StrChk, string ReffNo, string strHid)
    {
        OleDbCommand cmd = null;
        OleDbCommand cmd1 = null;
        try
        {
            string Strquries = "UPDATE HOSP_EMPANEL_CATEG_WISE_BED_INFRAST SET APPROVER_APPROVE='1',APRAPPROVETIME=SYSDATETIME() WHERE CATEGORYID IN(" + StrChk + ") and REFNO=? AND HID=?";
            string Strquries1 = "UPDATE HOSP_EMPANEL_CATEG_WISE_BED_INFRAST SET APPROVER_APPROVE='0',APRAPPROVETIME=SYSDATETIME() WHERE CATEGORYID NOT IN(" + StrChk + ") and REFNO=? AND HID=?";

            cmd = new OleDbCommand(Strquries, conn);
            // cmd.Parameters.AddWithValue("@StrChk", StrChk);
            cmd.Parameters.AddWithValue("@REFNO", ReffNo);
            cmd.Parameters.AddWithValue("@HID", strHid);

            cmd1 = new OleDbCommand(Strquries1, conn);
            // cmd1.Parameters.AddWithValue("@StrChk", StrChk);
            cmd1.Parameters.AddWithValue("@REFNO", ReffNo);
            cmd1.Parameters.AddWithValue("@HID", strHid);
            conn.Open();
            cmd.ExecuteNonQuery();
            cmd1.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (cmd1 != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }

    public void UpdateCatagVBedDetailsValidatorValidated(string StrChk, string ReffNo, string strHid)
    {
        OleDbCommand cmd = null;
        OleDbCommand cmd1 = null;
        try
        {
            string Strquries = "UPDATE HOSP_EMPANEL_CATEG_WISE_BED_INFRAST SET VALIDATER_APPROVE='1',VALAPPROVETIME=SYSDATETIME() WHERE CATEGORYID IN(" + StrChk + ") and REFNO=? AND HID=?";
            string Strquries1 = "UPDATE HOSP_EMPANEL_CATEG_WISE_BED_INFRAST SET VALIDATER_APPROVE='0',VALAPPROVETIME=SYSDATETIME() WHERE CATEGORYID NOT IN(" + StrChk + ") and REFNO=? AND HID=?";

            cmd = new OleDbCommand(Strquries, conn);
            cmd.Parameters.AddWithValue("@REFNO", ReffNo);
            cmd.Parameters.AddWithValue("@HID", strHid);

            cmd1 = new OleDbCommand(Strquries1, conn);
            cmd1.Parameters.AddWithValue("@REFNO", ReffNo);
            cmd1.Parameters.AddWithValue("@HID", strHid);

            conn.Open();
            cmd.ExecuteNonQuery();
            cmd1.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (cmd1 != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }

    public DataTable GetValidationType(string Reffno, string Hid,string entitytype,string entitycode)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        try
        {
            string Strsql = "select mt.MASTER_TYPE_DATA_ID,mt.MASTER_TYPE_DATA,HV.Val_Remark_provider,HV.Val_Remark_Payer from MASTER_TYPE_DATABASE mt left outer join" +
                            "(select * from HOSP_EMPANEL_VALIDATOR_TYPE_DETAILS HV where HV.REFNO=? and HV.HID=? )HV on mt.MASTER_TYPE_DATA_ID =HV.VAL_Code  where mt.MASTER_TYPE_ID='VT' and mt.ENTITY_TYPE=? and mt.ENTITY_CODE=?";

            cmd = new OleDbCommand(Strsql, conn);
            cmd.Parameters.AddWithValue("@Reffno", Reffno);
            cmd.Parameters.AddWithValue("@Hid", Hid);
            cmd.Parameters.AddWithValue("@Entitytype", entitytype);
            cmd.Parameters.AddWithValue("@Entitytype", entitycode);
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

    public DataTable GetAuthorizationType(string Reffno, string Hid,string entitytype,string entitycode)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        try
        {
            string Strsql = "select mt.MASTER_TYPE_DATA_ID,mt.MASTER_TYPE_DATA,HA.Auth_Remark_provider,HA.Auth_Remark_Payer from MASTER_TYPE_DATABASE mt  left outer  join " +
                            "(select * from HOSP_EMPANEL_Authorization_Type_DETAILS HA where HA.REFNO=? and HA.HID=? )HA on mt.MASTER_TYPE_DATA_ID =HA.Auth_Code where mt.MASTER_TYPE_ID='AT' and mt.ENTITY_TYPE=? and mt.ENTITY_CODE=?";

            cmd = new OleDbCommand(Strsql, conn);
            cmd.Parameters.AddWithValue("@Reffno", Reffno);
            cmd.Parameters.AddWithValue("@Hid", Hid);
            cmd.Parameters.AddWithValue("@Entitytype", entitytype);
            cmd.Parameters.AddWithValue("@Entitytype", entitycode);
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

    public void ValidateHospitalEmpRequest(DataTable dtTable, string ReffNo, string strHid, string Status, string Remark, string UpdatedBy)
    {
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_EMPANEL_REQUEST_VALIDATION", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlParameter param = cmd.Parameters.AddWithValue("@VALIDATION_DETAIL", SqlDbType.Structured);
            param.Value = dtTable;
            cmd.Parameters.AddWithValue("@VALIDATERSTATUS", Status);
            cmd.Parameters.AddWithValue("@VALIDATERREMARK", Remark);
            cmd.Parameters.AddWithValue("@VREFNO", ReffNo);
            cmd.Parameters.AddWithValue("@VHID", Convert.ToInt64(strHid));
            cmd.Parameters.AddWithValue("@VALIDATEDBY", UpdatedBy);

            conn1.Open();
            cmd.ExecuteNonQuery();

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
    }

    public void ApproverHospitalEmpRequest(DataTable dtTable, string ReffNo, string strHid, string Status, string Remark, string UpdatedBy, string FileName)
    {
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_EMPANEL_REQUEST_APPROVER", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlParameter param = cmd.Parameters.AddWithValue("@APPROVE_DETAIL", SqlDbType.Structured);
            param.Value = dtTable;
            cmd.Parameters.AddWithValue("@APPROVERSTATUS", Status);
            cmd.Parameters.AddWithValue("@APPROVERREMARK", Remark);
            cmd.Parameters.AddWithValue("@AREFNO", ReffNo);
            cmd.Parameters.AddWithValue("@AHID", Convert.ToInt64(strHid));
            cmd.Parameters.AddWithValue("@APPROVEDBY", UpdatedBy);
            cmd.Parameters.AddWithValue("@FileName", FileName);


            conn1.Open();
            cmd.ExecuteNonQuery();

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
    }
    #endregion

    public DataTable ProviderPastPerformanceSpeciality(string refno, string hid)
    {


        DataTable dtTable = null;
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        try
        {
            dtTable = new DataTable();
            //string strQry = "SELECT A.SPECIALITYNAME,A.SPECIALITYID,CASE B.NO_CASES_CURRENT_YEAR WHEN 0 THEN NULL " +
            //                " ELSE B.NO_CASES_CURRENT_YEAR END NO_CASES_CURRENT_YEAR,CASE B.NO_CASES_PREVIOUS_YEAR WHEN 0 THEN NULL " +
            //                " ELSE B.NO_CASES_PREVIOUS_YEAR END NO_CASES_PREVIOUS_YEAR,CASE B.NO_CASES2YEAR_IN_PAST WHEN 0 THEN NULL " +
            //                " ELSE B.NO_CASES2YEAR_IN_PAST END NO_CASES2YEAR_IN_PAST, CASE B.OVERALL_PERC_BED_OCCUP_SPEC_WISE WHEN 0 THEN NULL " +
            //                " ELSE B.OVERALL_PERC_BED_OCCUP_SPEC_WISE END OVERALL_PERC_BED_OCCUP_SPEC_WISE,B.REFNO,B.HID FROM  MEDICALSPECIALITY A " +
            //                "  LEFT OUTER JOIN (SELECT * FROM HOSP_EMPANEL_PROVIDER_PAST_PERFORMANCE WHERE REFNO=? AND HID =?) B " +
            //                " ON A.SPECIALITYID=CAST( B.SPECIALITY_ID as integer)";
            string strQry = "SELECT * FROM (SELECT A.SPECIALITYNAME,A.SPECIALITYID,CASE B.NO_CASES_CURRENT_YEAR WHEN 0 THEN NULL ELSE B.NO_CASES_CURRENT_YEAR END NO_CASES_CURRENT_YEAR,CASE B.NO_CASES_PREVIOUS_YEAR WHEN 0 THEN NULL ELSE B.NO_CASES_PREVIOUS_YEAR END NO_CASES_PREVIOUS_YEAR,CASE B.NO_CASES2YEAR_IN_PAST WHEN 0 THEN NULL ELSE B.NO_CASES2YEAR_IN_PAST END NO_CASES2YEAR_IN_PAST, CASE B.OVERALL_PERC_BED_OCCUP_SPEC_WISE WHEN 0 THEN NULL ELSE B.OVERALL_PERC_BED_OCCUP_SPEC_WISE END OVERALL_PERC_BED_OCCUP_SPEC_WISE,B.REFNO,B.HID FROM  MEDICALSPECIALITY A LEFT OUTER JOIN (SELECT * FROM HOSP_EMPANEL_PROVIDER_PAST_PERFORMANCE WHERE REFNO=? AND HID =?) B ON A.SPECIALITYID=CAST( B.SPECIALITY_ID as integer))C ,(SELECT SPECIALITY_ID FROM HOSP_EMPANEL_SPEC_WISE_INF_DETAILS WHERE REFNO=? AND HID =?)D WHERE C.SPECIALITYID=D.SPECIALITY_ID";
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("vRefNo", refno);
            cmd.Parameters.AddWithValue("vHid", hid);
            cmd.Parameters.AddWithValue("vRefNo1", refno);
            cmd.Parameters.AddWithValue("vHid1", hid);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dtTable);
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
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dtTable;
    }

    public void InsertEmpanalmentRequest(HospitalEmpanelmentDataBO objHospitalEmpanelmentDataBO)
    {
        OleDbCommand cmd = null;
        try
        {
            cmd = conn.CreateCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "USP_INSERT_EMPANALREQUEST";
            cmd.Parameters.AddWithValue("@REFFNO", objHospitalEmpanelmentDataBO.REFNO);
            cmd.Parameters.AddWithValue("@HID", objHospitalEmpanelmentDataBO.HID);
            cmd.Parameters.AddWithValue("@SIGNED_SEALED_APP_FORM", objHospitalEmpanelmentDataBO.SIGNED_SEALED_APP_FORM);
            cmd.Parameters.AddWithValue("@SIGNED_SELALED_PACK_RATE_LIST", objHospitalEmpanelmentDataBO.SIGNED_SELALED_PACK_RATE_LIST);
            cmd.Parameters.AddWithValue("@SIGNED_SEALED_APP_FORM_REMARKS", objHospitalEmpanelmentDataBO.SIGNED_SEALED_APP_FORM_REMARKS);
            cmd.Parameters.AddWithValue("@SIGNED_SELALED_PACK_RATE_LIST_REMARKS", objHospitalEmpanelmentDataBO.SIGNED_SELALED_PACK_RATE_LIST_REMARKS);
            cmd.Parameters.AddWithValue("@CREATED_BY", objHospitalEmpanelmentDataBO.CREATED_BY);
            cmd.Parameters.AddWithValue("@PROVIDER_STATUS", objHospitalEmpanelmentDataBO.PROVIDER_STATUS);
            //cmd.Parameters.AddWithValue("@PROVIDER_SubmitTime", objHospitalEmpanelmentDataBO.PROVIDER_SUBMIT_TIME);
            cmd.Parameters.AddWithValue("@NABH_GOI_STANDARD_FILE", objHospitalEmpanelmentDataBO.NABH_GOI_STANDARD_FILE);
            cmd.Parameters.AddWithValue("@NABH_GOI_STANDARD_REMARKS", objHospitalEmpanelmentDataBO.NABH_GOI_STANDARD_REMARKS);

            cmd.Parameters.AddWithValue("@DOCUEMNT1", objHospitalEmpanelmentDataBO.DOCUEMNT1);
            cmd.Parameters.AddWithValue("@DOCUEMNT1_REMARKS", objHospitalEmpanelmentDataBO.DOCUEMNT1_REMARKS);
            cmd.Parameters.AddWithValue("@DOCUEMNT2", objHospitalEmpanelmentDataBO.DOCUEMNT2);
            cmd.Parameters.AddWithValue("@DOCUEMNT2_REMARKS", objHospitalEmpanelmentDataBO.DOCUEMNT2_REMARKS);
            cmd.Parameters.AddWithValue("@DOCUEMNT3", objHospitalEmpanelmentDataBO.DOCUEMNT3);
            cmd.Parameters.AddWithValue("@DOCUEMNT3_REMARKS", objHospitalEmpanelmentDataBO.DOCUEMNT3_REMARKS);
            cmd.Parameters.AddWithValue("@DOCUEMNT4", objHospitalEmpanelmentDataBO.DOCUEMNT4);
            cmd.Parameters.AddWithValue("@DOCUEMNT4_REMARKS", objHospitalEmpanelmentDataBO.DOCUEMNT4_REMARKS);
            cmd.Parameters.AddWithValue("@DOCUEMNT5", objHospitalEmpanelmentDataBO.DOCUEMNT5);
            cmd.Parameters.AddWithValue("@DOCUEMNT5_REMARKS", objHospitalEmpanelmentDataBO.DOCUEMNT5_REMARKS);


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
            if (cmd != null) cmd.Dispose();
        }

    }

    public string GetHidwithdraft(string reffno)
    {
        string MaxHid = "";
        DataTable dt = new DataTable();
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        try
        {
            string Strsql = "SELECT MAX(HID) HID FROM HOSPITAL_EMPANELMENT_DATA WHERE REFNO =? ";
            cmd = new OleDbCommand(Strsql, conn);
            cmd.Parameters.AddWithValue("@Reffno", reffno);
            Adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            Adpt.Fill(dt);
            MaxHid = Convert.ToString(dt.Rows[0]["HID"]);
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
            if (dt != null)
            {
                dt.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return MaxHid;
    }

    public void InsertRehabdetails(DataTable dtHospEmp, string refno, string hid, string PDF1, string PDF2, string PDF3, string PDF4, string PDF5, string PDF6, string PDF7, string PDF8)
    {
        SqlCommand cmd = null;
        try
        {
            cmd = conn1.CreateCommand();
            cmd.CommandText = "USP_CREATE_REHAB";
            cmd.CommandType = CommandType.StoredProcedure;
            SqlParameter param = cmd.Parameters.AddWithValue("@ARR_HOSP_ARRAY", SqlDbType.Structured);
            param.Value = dtHospEmp;
            cmd.Parameters.AddWithValue("@vREFNO", refno);
            cmd.Parameters.AddWithValue("@vHID", hid);
            cmd.Parameters.AddWithValue("@vPDF1", PDF1);
            cmd.Parameters.AddWithValue("@vPDF2", PDF2);
            cmd.Parameters.AddWithValue("@vPDF3", PDF3);
            cmd.Parameters.AddWithValue("@vPDF4", PDF4);
            cmd.Parameters.AddWithValue("@vPDF5", PDF5);
            cmd.Parameters.AddWithValue("@vPDF6", PDF6);
            cmd.Parameters.AddWithValue("@vPDF7", PDF7);
            cmd.Parameters.AddWithValue("@vPDF8", PDF8);
            conn1.Open();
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
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
    }

    public void InsertRehabdetails1(DataTable dt1HospEmp, string refno, string hid)
    {
        SqlCommand cmd = null;
        try
        {
            cmd = conn1.CreateCommand();
            cmd.CommandText = "USP_CREATE_REHAB1";
            cmd.CommandType = CommandType.StoredProcedure;
            SqlParameter param1 = cmd.Parameters.AddWithValue("@ARR_HOSP1_ARRAY", SqlDbType.Structured);
            param1.Value = dt1HospEmp;
            cmd.Parameters.AddWithValue("@vREFNO", refno);
            cmd.Parameters.AddWithValue("@vHID", hid);

            conn1.Open();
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
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
    }

    public void InsertRehabdetails2(DataTable dt2HospEmp, string refno, string hid)
    {
        SqlCommand cmd = null;
        try
        {
            cmd = conn1.CreateCommand();
            cmd.CommandText = "USP_CREATE_REHAB2";
            cmd.CommandType = CommandType.StoredProcedure;
            SqlParameter param = cmd.Parameters.AddWithValue("@ARR_HOSP2_ARRAY", SqlDbType.Structured);
            param.Value = dt2HospEmp;

            cmd.Parameters.AddWithValue("@vREFNO", refno);
            cmd.Parameters.AddWithValue("@vHID", hid);

            conn1.Open();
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
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
    }

    public void InsertRehabdetails3(DataTable dt3HospEmp, string refno, string hid)
    {
        SqlCommand cmd = null;
        try
        {
            cmd = conn1.CreateCommand();

            cmd.CommandText = "USP_CREATE_REHAB3";
            cmd.CommandType = CommandType.StoredProcedure;
            SqlParameter param = cmd.Parameters.AddWithValue("@ARR_HOSP3_ARRAY", SqlDbType.Structured);
            param.Value = dt3HospEmp;

            cmd.Parameters.AddWithValue("@vREFNO", refno);
            cmd.Parameters.AddWithValue("@vHID", hid);

            conn1.Open();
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
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
    }

    #region Search Provider

    public DataTable SearchEmpanelmentdata(string refno, string CEOMobile, string CEOEmail, string EntityPANNo, string EntityREGNo)
    {
        DataTable dtTable = null;
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        string condition = "";
        try
        {
            if (CEOMobile.Length > 0)
            {
                condition += " and MD_MOBILE = ?";
            }
            if (CEOEmail.Length > 0)
            {
                condition += " and UPPER(MD_EMAIL)  = ?";
            }
            if (EntityPANNo.Length > 0)
            {
                condition += " and UPPER(PAN_NO)  = ?";

            }
            if (EntityREGNo.Length > 0)
            {
                condition += " and UPPER(REGISTRATION_NO)  = ?";
            }
            dtTable = new DataTable();
            string strQry = "select refno,HID,provider_status,convert(varchar,PROVIDER_SUBMIT_TIME,103)+' '+RIGHT(convert(varchar, PROVIDER_SUBMIT_TIME,100),7)PROVIDER_SUBMIT_TIME,convert(varchar,APPROVE_TIME,103)+' '+RIGHT(convert(varchar, APPROVE_TIME,100),7)APPROVE_TIME,APPLICANT_NAME,APPLICANT_MOBILE_NO,CURRENT_STATUS,(CASE WHEN APPROVE_STATUS IS NULL THEN VALIDATOR_STATUS ELSE APPROVE_STATUS END)STATUS1,CONVERT(VARCHAR,(CASE WHEN APPROVE_TIME IS NULL THEN VALIDATOR_TIME ELSE APPROVE_TIME END),103)+' '+RIGHT(convert(varchar, (CASE WHEN APPROVE_TIME IS NULL THEN VALIDATOR_TIME ELSE APPROVE_TIME END),100),7)STATUSTIME from HOSPITAL_EMPANELMENT_DATA where ISDELETED ='N' and refno=? " + condition;
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("@refno", refno);
            if (CEOMobile.Length > 0)
            {
                cmd.Parameters.AddWithValue("@CEOMobile", CEOMobile);
            }
            if (CEOEmail.Length > 0)
            {
                cmd.Parameters.AddWithValue("@CEOEmail", CEOEmail);
            }
            if (EntityPANNo.Length > 0)
            {
                cmd.Parameters.AddWithValue("@EntityPANNo", EntityPANNo);
            }
            if (EntityREGNo.Length > 0)
            {
                cmd.Parameters.AddWithValue("@EntityREGNo", EntityREGNo);
            }
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dtTable);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (adpt != null) adpt.Dispose();
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dtTable;
    }
    #endregion

    public DataTable GetEmpanelmentData(String strRefId, string strHid)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            string strQry = "select * from (select A.*,B.SCHEMEID,B.HEALTHSCHEME  from HOSPITAL_EMPANELMENT_DATA A LEFT JOIN  PAYER_HEALTHSCHEME B ON A.PAYER_SCHEME=B.SCHEMEID)C left outer join POWER_ENTITYVIEW p on c.PAYER_CODE=p.ENTITYCODE WHERE REFNO =? AND HID=?";
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("@REFNO", strRefId);
            cmd.Parameters.AddWithValue("@HID", strHid);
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
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    #region Create New History Id
    public void CreateNewHistoryId(HospitalEmpanelmentDataBO objHospitalEmpanelmentDataBO, DataTable dtMedical, DataTable dtProvider, DataTable dtInfrastructure, DataTable dtCategories, DataTable dtCritical, DataTable dtEquipment, DataTable dtPastPerfo, DataTable dtSpecialists, DataTable dtOtStaff)
    {
        SqlCommand cmd = null;
        bool flag = false;
        try
        {

            cmd = new SqlCommand("USP_INSERT_NEW_HISTORY_HOSPITALEMPANELMENT", conn1);
            cmd.CommandType = CommandType.StoredProcedure;

            #region 1.Hospital Empanelment Request

            cmd.Parameters.AddWithValue("@PAYER_CODE", objHospitalEmpanelmentDataBO.PAYER_CODE);
            cmd.Parameters.AddWithValue("@PAYER_SCHEME", objHospitalEmpanelmentDataBO.PAYER_SCHEME);
            cmd.Parameters.AddWithValue("@PROVIDER_ENTITY_NAME", objHospitalEmpanelmentDataBO.PROVIDER_ENTITY_NAME);
            cmd.Parameters.AddWithValue("@PROVIDER_OWNERSHIP", objHospitalEmpanelmentDataBO.PROVIDER_OWNERSHIP);

            if (objHospitalEmpanelmentDataBO.IS_PROVIDER_NEW == true)
            {
                cmd.Parameters.AddWithValue("@IS_PROVIDER_NEW", 1);
            }
            else
            {
                cmd.Parameters.AddWithValue("@IS_PROVIDER_NEW", 0);
            }
            cmd.Parameters.AddWithValue("@PROVIDER_TYPE", objHospitalEmpanelmentDataBO.PROVIDER_TYPE);
            cmd.Parameters.AddWithValue("@ADDRESS", objHospitalEmpanelmentDataBO.ADDRESS);
            cmd.Parameters.AddWithValue("@CITY", objHospitalEmpanelmentDataBO.CITY);

            cmd.Parameters.AddWithValue("@PINCODE", objHospitalEmpanelmentDataBO.PINCODE);
            cmd.Parameters.AddWithValue("@DISTRICT", objHospitalEmpanelmentDataBO.DISTRICT);
            cmd.Parameters.AddWithValue("@LANDMARK", objHospitalEmpanelmentDataBO.LANDMARK);
            cmd.Parameters.AddWithValue("@STATE", objHospitalEmpanelmentDataBO.STATE);

            cmd.Parameters.AddWithValue("@COUNTRY", objHospitalEmpanelmentDataBO.COUNTRY);
            cmd.Parameters.AddWithValue("@TELEPHONE", objHospitalEmpanelmentDataBO.TELEPHONE);
            cmd.Parameters.AddWithValue("@MOBILE", objHospitalEmpanelmentDataBO.MOBILE);
            cmd.Parameters.AddWithValue("@FAX", objHospitalEmpanelmentDataBO.FAX);

            cmd.Parameters.AddWithValue("@EMAIL", objHospitalEmpanelmentDataBO.EMAIL);
            cmd.Parameters.AddWithValue("@ALTERNATE_CONTACT_NO", objHospitalEmpanelmentDataBO.ALTERNATE_CONTACT_NO);
            cmd.Parameters.AddWithValue("@ALTERNATE_EMAIL", objHospitalEmpanelmentDataBO.ALTERNATE_EMAIL);
            cmd.Parameters.AddWithValue("@ALTERNATE_COM_ADDRESS", objHospitalEmpanelmentDataBO.ALTERNATE_COM_ADDRESS);

            cmd.Parameters.AddWithValue("@WEB_ADDRESS", objHospitalEmpanelmentDataBO.WEB_ADDRESS);
            cmd.Parameters.AddWithValue("@MD_NAME", objHospitalEmpanelmentDataBO.MD_NAME);
            cmd.Parameters.AddWithValue("@MD_MOBILE", objHospitalEmpanelmentDataBO.MD_MOBILE);
            cmd.Parameters.AddWithValue("@MD_EMAIL", objHospitalEmpanelmentDataBO.MD_EMAIL);

            cmd.Parameters.AddWithValue("@MD_FAX", objHospitalEmpanelmentDataBO.MD_FAX);
            cmd.Parameters.AddWithValue("@REFNO_INPUT", objHospitalEmpanelmentDataBO.REFNO);

            if (objHospitalEmpanelmentDataBO.HID == 0)
            {
                cmd.Parameters.AddWithValue("@HID_INPUT", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@HID_INPUT", objHospitalEmpanelmentDataBO.HID);
            }
            SqlParameter parmHid = new SqlParameter("@HID_OUT", SqlDbType.Int);
            parmHid.Direction = ParameterDirection.Output;
            parmHid.Size = 10;
            cmd.Parameters.Add(parmHid);

            SqlParameter parmStatus = new SqlParameter("@STATUS", SqlDbType.VarChar,50);
            parmStatus.Direction = ParameterDirection.Output;
            parmStatus.Size = 10;
            cmd.Parameters.Add(parmStatus);

            #endregion

            #region 2.Medical Care Establishment Registration Details

            SqlParameter param = cmd.Parameters.AddWithValue("@ARR_ACC_CERTIFÌCATIONS", SqlDbType.Structured);
            param.Value = dtMedical;

            cmd.Parameters.AddWithValue("@REGISTRATION_NO", objHospitalEmpanelmentDataBO.REGISTRATION_NO);
            if (objHospitalEmpanelmentDataBO.REGISTRATION_DATE.Length == 0)
            {
                cmd.Parameters.AddWithValue("@REGISTRATION_DATE", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@REGISTRATION_DATE", objHospitalEmpanelmentDataBO.REGISTRATION_DATE);
            }

            if (objHospitalEmpanelmentDataBO.EXPIRY_DATE.Length == 0)
            {
                cmd.Parameters.AddWithValue("@EXPIRY_DATE", DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@EXPIRY_DATE", objHospitalEmpanelmentDataBO.EXPIRY_DATE);
            }
            cmd.Parameters.AddWithValue("@REGISTRATION_DOC", objHospitalEmpanelmentDataBO.REGISTRATION_DOC);
            cmd.Parameters.AddWithValue("@DECLERATION_FORM", objHospitalEmpanelmentDataBO.DECLERATION_FORM);
            cmd.Parameters.AddWithValue("@HOSPITAL_PHOTO", objHospitalEmpanelmentDataBO.HOSPITAL_PHOTO);

            #endregion

            #region 3.TAX & PAN Card Details

            cmd.Parameters.AddWithValue("@PANTYPE", objHospitalEmpanelmentDataBO.PAN_TYPE);
            cmd.Parameters.AddWithValue("@PANNO", objHospitalEmpanelmentDataBO.PAN_NO);
            cmd.Parameters.AddWithValue("@TANNO", objHospitalEmpanelmentDataBO.TAN_NO);
            cmd.Parameters.AddWithValue("@SERVICETAXREGNO", objHospitalEmpanelmentDataBO.SERVICE_TAX_REG_NO);
            cmd.Parameters.AddWithValue("@NAMEONPANCARD", objHospitalEmpanelmentDataBO.NAME_ON_PAN_CARD);
            cmd.Parameters.AddWithValue("@FATHERPROMOTERNAME", objHospitalEmpanelmentDataBO.FATHER_PROMOTER_NAME);
            if (objHospitalEmpanelmentDataBO.DATE_OF_INCORPORATION != "")
            {
                cmd.Parameters.AddWithValue("@DATEOFINCORPORATION", Convert.ToDateTime(objHospitalEmpanelmentDataBO.DATE_OF_INCORPORATION));
            }
            else
            {
                cmd.Parameters.AddWithValue("@DATEOFINCORPORATION", DBNull.Value);
            }
            cmd.Parameters.AddWithValue("@SCANNEDFILE", objHospitalEmpanelmentDataBO.SCANNED_FILE);
            if (objHospitalEmpanelmentDataBO.TAX_EXEMPT.Equals("Y"))
            {
                flag = true;
                cmd.Parameters.AddWithValue("@TAXEXEMPT", flag);
            }
            else
            {
                cmd.Parameters.AddWithValue("@TAXEXEMPT", flag);
            }
            cmd.Parameters.AddWithValue("@TDSPERCENT", objHospitalEmpanelmentDataBO.TDS_PERCENT);
            if (objHospitalEmpanelmentDataBO.EXEMPT_FROM_DATE != "")
            {
                cmd.Parameters.AddWithValue("@EXEMPTFROMDATE", Convert.ToDateTime(objHospitalEmpanelmentDataBO.EXEMPT_FROM_DATE));
            }
            else
            {
                cmd.Parameters.AddWithValue("@EXEMPTFROMDATE", DBNull.Value);
            }
            if (objHospitalEmpanelmentDataBO.EXEMPT_TO_DATE != "")
            {
                cmd.Parameters.AddWithValue("@EXEMPTTODATE", Convert.ToDateTime(objHospitalEmpanelmentDataBO.EXEMPT_TO_DATE));
            }
            else
            {
                cmd.Parameters.AddWithValue("@EXEMPTTODATE", DBNull.Value);
            }
            cmd.Parameters.AddWithValue("@TAXEXEMPTREASON", objHospitalEmpanelmentDataBO.TAX_EXEMPT_REASON);
            if (objHospitalEmpanelmentDataBO.SERVICE_TAX_REG_FROM != "")
            {
                cmd.Parameters.AddWithValue("@SERVICETAXREGFROM", Convert.ToDateTime(objHospitalEmpanelmentDataBO.SERVICE_TAX_REG_FROM));
            }
            else
            {
                cmd.Parameters.AddWithValue("@SERVICETAXREGFROM", DBNull.Value);
            }
            if (objHospitalEmpanelmentDataBO.SERVICE_TAX_REG_TO != "")
            {
                cmd.Parameters.AddWithValue("@SERVICETAXREGTO", Convert.ToDateTime(objHospitalEmpanelmentDataBO.SERVICE_TAX_REG_TO));
            }
            else
            {
                cmd.Parameters.AddWithValue("@SERVICETAXREGTO", DBNull.Value);
            }
            cmd.Parameters.AddWithValue("@TAXEXEMPTCERT", objHospitalEmpanelmentDataBO.TAX_EXEMPT_CERT);
            cmd.Parameters.AddWithValue("@TANCERTIFICATE", objHospitalEmpanelmentDataBO.TAN_CERTIFICATE);
            cmd.Parameters.AddWithValue("@SERVICETAXCERT", objHospitalEmpanelmentDataBO.SERVICE_TAX_CERT);
            #endregion

            #region 4.Provider Bank A/C Details

            cmd.Parameters.AddWithValue("@PROVIDERBANK", objHospitalEmpanelmentDataBO.PROVIDER_BANK);
            cmd.Parameters.AddWithValue("@PROVIDERBANKBRANCH", objHospitalEmpanelmentDataBO.PROVIDER_BANK_BRANCH);
            cmd.Parameters.AddWithValue("@PROVIDERIFSCCODE", objHospitalEmpanelmentDataBO.PROVIDER_IFSC_CODE);
            cmd.Parameters.AddWithValue("@PROVIDERACCOUNTTYPE", objHospitalEmpanelmentDataBO.PROVIDER_ACCOUNT_TYPE);
            cmd.Parameters.AddWithValue("@PROVIDERACCOUNTNO", objHospitalEmpanelmentDataBO.PROVIDER_ACCOUNT_NO);
            cmd.Parameters.AddWithValue("@PROVIDERBENNAME", objHospitalEmpanelmentDataBO.PROVIDER_BEN_NAME);

            #endregion

            #region 5.Provider Functionaries/Users Details

            SqlParameter param1 = cmd.Parameters.AddWithValue("@ARR_PROVIDER_FUNCTIONARIES", SqlDbType.Structured);
            param1.Value = dtProvider;

            #endregion

            #region 6.Provider Speciality wise Infrastructure Details

            SqlParameter param2 = cmd.Parameters.AddWithValue("@SPECIALITY_DETAILS", SqlDbType.Structured);
            param2.Value = dtInfrastructure;

            #endregion

            #region 7.General Infrastructure
            cmd.CommandType = CommandType.StoredProcedure;
            SqlParameter param3 = cmd.Parameters.AddWithValue("@ARR_CATEGORIES", SqlDbType.Structured);
            param3.Value = dtCategories;

            cmd.CommandType = CommandType.StoredProcedure;
            SqlParameter param4 = cmd.Parameters.AddWithValue("@ARR_CRITICAL", SqlDbType.Structured);
            param4.Value = dtCritical;

            cmd.CommandType = CommandType.StoredProcedure;
            SqlParameter param5 = cmd.Parameters.AddWithValue("@ARR_EQUIPMENT", SqlDbType.Structured);
            param5.Value = dtEquipment;

            if (objHospitalEmpanelmentDataBO.PROVIDER_BED_STRENGTH == 0)
                cmd.Parameters.AddWithValue("@PROVIDER_BED_STRENGTH", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@PROVIDER_BED_STRENGTH", objHospitalEmpanelmentDataBO.PROVIDER_BED_STRENGTH);
            if (objHospitalEmpanelmentDataBO.GENERAL_WARD_BEDS == 0)
                cmd.Parameters.AddWithValue("@GENERAL_WARD_BEDS", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@GENERAL_WARD_BEDS", objHospitalEmpanelmentDataBO.GENERAL_WARD_BEDS);

            if (objHospitalEmpanelmentDataBO.NO_OF_BEDS_MALE == 0)
                cmd.Parameters.AddWithValue("@NO_OF_BEDS_MALE", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@NO_OF_BEDS_MALE", objHospitalEmpanelmentDataBO.NO_OF_BEDS_MALE);
            if (objHospitalEmpanelmentDataBO.NO_OF_BEDS_FEMALE == 0)
                cmd.Parameters.AddWithValue("@NO_OF_BEDS_FEMALE", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@NO_OF_BEDS_FEMALE", objHospitalEmpanelmentDataBO.NO_OF_BEDS_FEMALE);
            if (objHospitalEmpanelmentDataBO.GENERAL_WARD_THEATRES_NO == 0)
                cmd.Parameters.AddWithValue("@GENERAL_WARD_THEATRES_NO", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@GENERAL_WARD_THEATRES_NO", objHospitalEmpanelmentDataBO.GENERAL_WARD_THEATRES_NO);
            if (objHospitalEmpanelmentDataBO.ICU_FACILITY_NO_BEDS == 0)
                cmd.Parameters.AddWithValue("@ICU_FACILITY_NO_BEDS", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@ICU_FACILITY_NO_BEDS", objHospitalEmpanelmentDataBO.ICU_FACILITY_NO_BEDS);

            if (objHospitalEmpanelmentDataBO.POST_OP_FACILITY_NO_BEDS == 0)
                cmd.Parameters.AddWithValue("@POST_OP_FACILITY_NO_BEDS", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@POST_OP_FACILITY_NO_BEDS", objHospitalEmpanelmentDataBO.ICU_FACILITY_NO_BEDS);
            if (objHospitalEmpanelmentDataBO.STEP_DOWN_FACILITY_NO_BEDS == 0)
                cmd.Parameters.AddWithValue("@STEP_DOWN_FACILITY_NO_BEDS", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@STEP_DOWN_FACILITY_NO_BEDS", objHospitalEmpanelmentDataBO.STEP_DOWN_FACILITY_NO_BEDS);
            cmd.Parameters.AddWithValue("@BASIC_DIAGNOSTIC_DETAILS", objHospitalEmpanelmentDataBO.BASIC_DIAGNOSTIC_DETAILS);
            cmd.Parameters.AddWithValue("@PATHOLOGY_BIOCHEMISTRY", objHospitalEmpanelmentDataBO.PATHOLOGY_BIOCHEMISTRY);

            cmd.Parameters.AddWithValue("@ECG", objHospitalEmpanelmentDataBO.ECG);
            cmd.Parameters.AddWithValue("@XRAY", objHospitalEmpanelmentDataBO.XRAY);
            cmd.Parameters.AddWithValue("@ADVANCED_DIAG_FACILITY_AVAIL", objHospitalEmpanelmentDataBO.ADVANCED_DIAG_FACILITY_AVAIL);

            cmd.Parameters.AddWithValue("@ADVANCED_DIAG_FACILITY_DETAIL", objHospitalEmpanelmentDataBO.ADVANCED_DIAG_FACILITY_DETAIL);
            cmd.Parameters.AddWithValue("@ADVANCED_DIAG_FACILITY_DOC", objHospitalEmpanelmentDataBO.ADVANCED_DIAG_FACILITY_DOC);
            cmd.Parameters.AddWithValue("@TIEDUP_FACILITY", objHospitalEmpanelmentDataBO.TIEDUP_FACILITY);
            if (objHospitalEmpanelmentDataBO.DIST_OF_TIEDUP_FACILITY == 0)
                cmd.Parameters.AddWithValue("@DIST_OF_TIEDUP_FACILITY", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@DIST_OF_TIEDUP_FACILITY", objHospitalEmpanelmentDataBO.DIST_OF_TIEDUP_FACILITY);

            cmd.Parameters.AddWithValue("@MOU_DOCUMENT", objHospitalEmpanelmentDataBO.MOU_DOCUMENT);
            cmd.Parameters.AddWithValue("@ROUND_CLOCK_ANES_FAC_AVAIL", objHospitalEmpanelmentDataBO.ROUND_CLOCK_ANES_FAC_AVAIL);
            cmd.Parameters.AddWithValue("@ANESTHETIST", objHospitalEmpanelmentDataBO.ANESTHETIST);
            cmd.Parameters.AddWithValue("@ANESTH_MOBILE", objHospitalEmpanelmentDataBO.ANESTH_MOBILE);

            cmd.Parameters.AddWithValue("@ANESTH_EMAIL", objHospitalEmpanelmentDataBO.ANESTH_EMAIL);
            cmd.Parameters.AddWithValue("@ANESTH_REGISTRATION_NO", objHospitalEmpanelmentDataBO.ANESTH_REGISTRATION_NO);
            cmd.Parameters.AddWithValue("@ANESTH_QUALIFICATION", objHospitalEmpanelmentDataBO.ANESTH_QUALIFICATION);
            cmd.Parameters.AddWithValue("@ANESTH_COLLEGE_UNIVERSITY", objHospitalEmpanelmentDataBO.ANESTH_COLLEGE_UNIVERSITY);

            if (objHospitalEmpanelmentDataBO.ANESTH_YEARS_OF_EXP == 0)
                cmd.Parameters.AddWithValue("@ANESTH_YEARS_OF_EXP", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@ANESTH_YEARS_OF_EXP", objHospitalEmpanelmentDataBO.ANESTH_YEARS_OF_EXP);

            #endregion

            #region 8.Provider Past Performance

            SqlParameter param6 = cmd.Parameters.AddWithValue("@ARR_PROVIDER_PASTPERFORMANCE", SqlDbType.Structured);
            param6.Value = dtPastPerfo;

            //if (objHospitalEmpanelmentDataBO.OUT_PATIENTS_CASES_CURR_YEAR == 0)
            //    cmd.Parameters.AddWithValue("@OUT_PATIENTS_CASES_CURR_YEAR", DBNull.Value);
            //else
            cmd.Parameters.AddWithValue("@OUT_PATIENTS_CASES_CURR_YEAR", objHospitalEmpanelmentDataBO.OUT_PATIENTS_CASES_CURR_YEAR);
            if (objHospitalEmpanelmentDataBO.OUT_PATIENTS_CASES_PREV_YEAR == 0)
                cmd.Parameters.AddWithValue("@OUT_PATIENTS_CASES_PREV_YEAR", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@OUT_PATIENTS_CASES_PREV_YEAR", objHospitalEmpanelmentDataBO.OUT_PATIENTS_CASES_PREV_YEAR);

            if (objHospitalEmpanelmentDataBO.OUT_PATIENTS_CASES_TWO_YEARS_PAST == 0)
                cmd.Parameters.AddWithValue("@OUT_PATIENTS_CASES_TWO_YEARS_PAST", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@OUT_PATIENTS_CASES_TWO_YEARS_PAST", objHospitalEmpanelmentDataBO.OUT_PATIENTS_CASES_TWO_YEARS_PAST);
            if (objHospitalEmpanelmentDataBO.IN_PATIENTS_CASES_CURR_YEAR == 0)
                cmd.Parameters.AddWithValue("@IN_PATIENTS_CASES_CURR_YEAR", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@IN_PATIENTS_CASES_CURR_YEAR", objHospitalEmpanelmentDataBO.IN_PATIENTS_CASES_CURR_YEAR);
            if (objHospitalEmpanelmentDataBO.IN_PATIENTS_CASES_PREV_YEAR == 0)
                cmd.Parameters.AddWithValue("@IN_PATIENTS_CASES_PREV_YEAR", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@IN_PATIENTS_CASES_PREV_YEAR", objHospitalEmpanelmentDataBO.IN_PATIENTS_CASES_PREV_YEAR);
            if (objHospitalEmpanelmentDataBO.IN_PATIENTS_CASES_TWO_YEARS_PAST == 0)
                cmd.Parameters.AddWithValue("@IN_PATIENTS_CASES_TWO_YEARS_PAST", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@IN_PATIENTS_CASES_TWO_YEARS_PAST", objHospitalEmpanelmentDataBO.IN_PATIENTS_CASES_TWO_YEARS_PAST);

            #endregion

            #region 9.Specialists Details
            // TABLE TYPE NEED TO CREATE
            //cmd.Parameters.AddWithValue("@Flage", "");
            SqlParameter param7 = cmd.Parameters.AddWithValue("@ARR_SPECIALISTS", SqlDbType.Structured);
            param7.Value = dtSpecialists;

            #endregion

            #region 10.Other Staff Details
            // TABLE TYPE NEED TO CREATE
            //cmd.Parameters.AddWithValue("@OTSTAFF_Flage", "");
            SqlParameter param8 = cmd.Parameters.AddWithValue("@ARR_OTHERSTAFF", SqlDbType.Structured);
            param8.Value = dtOtStaff;
            #endregion

            #region 11.Authorized Applicant Information
            cmd.Parameters.AddWithValue("@APPLICANT_DEPARTMENT", objHospitalEmpanelmentDataBO.APPLICANT_DEPARTMENT);
            cmd.Parameters.AddWithValue("@APPLICANT_NAME", objHospitalEmpanelmentDataBO.APPLICANT_NAME);

            cmd.Parameters.AddWithValue("@APPLICANT_JOB_ROLE", objHospitalEmpanelmentDataBO.APPLICANT_JOB_ROLE);
            cmd.Parameters.AddWithValue("@APPLICANT_EMAIL_ID", objHospitalEmpanelmentDataBO.APPLICANT_EMAIL_ID);
            cmd.Parameters.AddWithValue("@APPLICANT_TELEPHONE_NO", objHospitalEmpanelmentDataBO.APPLICANT_TELEPHONE_NO);
            cmd.Parameters.AddWithValue("@APPLICANT_FAX_NO", objHospitalEmpanelmentDataBO.APPLICANT_FAX_NO);

            cmd.Parameters.AddWithValue("@APPLICANT_MOBILE_NO", objHospitalEmpanelmentDataBO.APPLICANT_MOBILE_NO);
            cmd.Parameters.AddWithValue("@DETAILS_FACULTY_FULL_TIME", objHospitalEmpanelmentDataBO.DETAILS_FACULTY_FULL_TIME);
            cmd.Parameters.AddWithValue("@SIGNED_SEALED_APP_FORM", objHospitalEmpanelmentDataBO.SIGNED_SEALED_APP_FORM);
            cmd.Parameters.AddWithValue("@SIGNED_SELALED_PACK_RATE_LIST", objHospitalEmpanelmentDataBO.SIGNED_SELALED_PACK_RATE_LIST);

            cmd.Parameters.AddWithValue("@FUTURE_EXPANSION_PLANS", objHospitalEmpanelmentDataBO.FUTURE_EXPANSION_PLANS);
            cmd.Parameters.AddWithValue("@SIGNED_SEALED_APP_FORM_REMARKS", objHospitalEmpanelmentDataBO.SIGNED_SEALED_APP_FORM_REMARKS);
            cmd.Parameters.AddWithValue("@SIGNED_SELALED_PACK_RATE_LIST_REMARKS", objHospitalEmpanelmentDataBO.SIGNED_SELALED_PACK_RATE_LIST_REMARKS);
            cmd.Parameters.AddWithValue("@CREATED_BY", objHospitalEmpanelmentDataBO.CREATED_BY);

            cmd.Parameters.AddWithValue("@PROVIDER_STATUS", objHospitalEmpanelmentDataBO.PROVIDER_STATUS);
            cmd.Parameters.AddWithValue("@CURRENT_STATUS", objHospitalEmpanelmentDataBO.CURRENT_STATUS);
            if( objHospitalEmpanelmentDataBO.PROVIDER_SUBMIT_TIME!="")
                cmd.Parameters.AddWithValue("@PROVIDER_SUBMIT_TIME", objHospitalEmpanelmentDataBO.PROVIDER_SUBMIT_TIME);    
            else
                cmd.Parameters.AddWithValue("@PROVIDER_SUBMIT_TIME", DBNull.Value);   
            
            #endregion

            conn1.Open();
            cmd.ExecuteNonQuery();

            objHospitalEmpanelmentDataBO.CURRENT_STATUS = Convert.ToString(cmd.Parameters["@STATUS"].Value);
            objHospitalEmpanelmentDataBO.HID= Convert.ToInt64(cmd.Parameters["@HID_OUT"].Value);

        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
    }
    #endregion

    public string GetCurrentStatus(String strRefId, string strHid)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        string strCurStatus = string.Empty;
        try
        {
            string strQry = "SELECT CURRENT_STATUS FROM HOSPITAL_EMPANELMENT_DATA WHERE REFNO=? AND HID=?";
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("@REFNO", strRefId);
            cmd.Parameters.AddWithValue("@HID", strHid);
            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                strCurStatus = dt.Rows[0]["CURRENT_STATUS"].ToString();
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
            if (dt != null) dt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return strCurStatus;
    
    }

    #region Provider Letters
    public DataTable getEmpanelmentProviderInfo(string refno, string historyid)
    {

        OleDbDataAdapter da = null;
        OleDbCommand cmd = null;
        DataTable dt = null;

        try
        {
            string sql = " select *,convert(varchar(10),VALIDATOR_TIME,103)VALIDATOR_TIME1,convert(varchar(10),APPROVE_TIME,103)APPROVE_TIME1,convert(varchar(10),REGISTRATION_DATE,103)REGISTRATIONDATE,convert(varchar(10),EXPIRY_DATE,103) EXPIRYDATE from HOSPITAL_EMPANELMENT_DATA H,(select SCHEMEID,HEALTHSCHEME from PAYER_HEALTHSCHEME) P where refno=?  and HID=? and H.PAYER_SCHEME=P.SCHEMEID";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@refno", refno);
            cmd.Parameters.AddWithValue("@historyid", historyid);
            da = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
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

    public DataTable ApprovedSpeciality(string refno, string hid)
    {
        DataTable dtTable = null;
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        try
        {
            dtTable = new DataTable();
            string strQry = " SELECT SPECIALITYNAME FROM  HOSP_EMPANEL_SPEC_WISE_INF_DETAILS a,MEDICALSPECIALITY b WHERE  a.SPECIALITY_ID=b.SPECIALITYID AND  REFNO= ? and HID= ? and AVAILABLE=1";
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("@refno", refno);
            cmd.Parameters.AddWithValue("@hid", hid);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dtTable);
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
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }

        return dtTable;
    }

    public DataTable GetTpaLogo(string refno, string hid)
    {
        DataTable dtTable = null;
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        try
        {
            dtTable = new DataTable();
            string strQry = " SELECT SPECIALITY FROM  HOSP_EMPANEL_SPEC_WISE_INF_DETAILS WHERE  REFNO= ? and HID= ? and AVAILABLE=1";
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("@refno", refno);
            cmd.Parameters.AddWithValue("@hid", hid);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dtTable);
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
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }

        return dtTable;
    }
    public string GetPayerResponse(string refno, string historyId)
    {
        OleDbCommand cmd = null;
        OleDbDataReader rdr = null;
        string tparesponse = "";
        try
        {
            string getTPAresponse = "SELECT APPROVE_STATUS FROM HOSPITAL_EMPANELMENT_DATA  WHERE REFNO = ? and hid=?";
            cmd = new OleDbCommand(getTPAresponse, conn);
            cmd.Parameters.AddWithValue("@refno", refno);
            cmd.Parameters.AddWithValue("@historyId", historyId);
            conn.Open();
            rdr = cmd.ExecuteReader();
            if (rdr.Read())
            {
                tparesponse = rdr["APPROVE_STATUS"].ToString();
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (rdr != null) rdr.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return tparesponse;
    }

    public DataTable GetUserInfo(string userid)
    {
        DataTable dtTable = null;
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        try
        {
            dtTable = new DataTable();
            string strQry = "SELECT USERID,USERNAME,ENTITYTYPE,ENTITYCODE,USERROLE FROM LOGINDETAILS where USERID=?";
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("@userid", userid);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dtTable);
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
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }

        return dtTable;
    }

    public string getEntityName(string EntityCode)
    {
        OleDbCommand cmd = null;
        OleDbDataReader rdr = null;
        string EntityName = "";
        try
        {
            string getTPAresponse = "SELECT TPANAME FROM MASTERTPA where TPACODE=?";
            cmd = new OleDbCommand(getTPAresponse, conn);
            cmd.Parameters.AddWithValue("@EntityCode", EntityCode);

            conn.Open();
            rdr = cmd.ExecuteReader();
            if (rdr.Read())
            {
                EntityName = rdr["TPANAME"].ToString();
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (rdr != null) rdr.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return EntityName;
    }

    #endregion

    public void NewVirtualEntityCreationEmpanalment(string refno,string entity_type,string createdby)
    {
        OleDbCommand cmd = null;
        try
        {
            cmd = conn.CreateCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "USP_CREATE_NEW_VIRTUAL_ENTITYCODE";

            cmd.Parameters.AddWithValue("@REFFNO", refno);
            cmd.Parameters.AddWithValue("@ENTITYTYPE", entity_type);
            cmd.Parameters.AddWithValue("@CREATEDBY", createdby);
            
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
            if (cmd != null) cmd.Dispose();
        }
    }

    public DataTable GetAllPayerEmpanalmentStatus(String strRefId)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        string strCurStatus = string.Empty;
        try
        {
            string strQry = "SELECT HID, CURRENT_STATUS PAYER_STATUS FROM HOSPITAL_EMPANELMENT_DATA WHERE REFNO=?";
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("@REFNO", strRefId);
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
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public void CreateNewEntityEmpanalment(string Refno, string hid, string createdBy)
    {
        OleDbCommand cmd = null;
        try
        {
            cmd = conn.CreateCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "USP_INSERT_NEWENTITY";

            cmd.Parameters.AddWithValue("@REFNO", Refno);
            cmd.Parameters.AddWithValue("@HID", hid);
            cmd.Parameters.AddWithValue("@APPROVEDBY", createdBy);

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
            if (cmd != null) cmd.Dispose();
        }
    
    }

    public bool GetAutoAffiliation(string entitycode)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        Boolean IsAutoAffliation = false;
        try
        {
            string Strsql = "SELECT IS_AUTO_AFFILIATION FROM HOSP_EMPANEL_AFFILIATION_CONTROL WHERE ENTITY_CODE=? ";
            cmd = new OleDbCommand(Strsql, conn);
            cmd.Parameters.AddWithValue("@ENTITYCODE", entitycode);
            Adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            Adpt.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                IsAutoAffliation = Convert.ToBoolean(dt.Rows[0]["IS_AUTO_AFFILIATION"]);
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null)    cmd.Dispose();
            if (Adpt != null)   Adpt.Dispose();
            if (dt != null)     dt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return IsAutoAffliation;
    }

    public void InsertAutoEntityMaster(string entitycode,int isauto, string createdby)
    {
        OleDbCommand cmd = null;
        try
        {
            cmd = conn.CreateCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "USP_INSERT_ISAUTO_ENTITYMASTER";

            cmd.Parameters.AddWithValue("@ENTITYCODE", entitycode);
            cmd.Parameters.AddWithValue("@IS_AUTO", isauto);
            cmd.Parameters.AddWithValue("@CREATED_BY", createdby);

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
            if (cmd != null) cmd.Dispose();
        }
    }

    public void InsertEmpanelmentEntityAffiliation(string hospcode,string tpacode,string entitytype,string refno)
    {
        OleDbCommand cmd = null;
        try
        {
            cmd = conn.CreateCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "USP_INSERT_EMPANELMENT_ENTITY_AFFILIATION";
            cmd.Parameters.AddWithValue("HOSPCODE", hospcode);
            cmd.Parameters.AddWithValue("TPACODE", tpacode);
            cmd.Parameters.AddWithValue("@entitytype", entitytype);
            cmd.Parameters.AddWithValue("@REFNO", refno);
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
            if (cmd != null) cmd.Dispose();
        }
    }

    public DataTable SelectPayerProviderCode(string refno)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            string strQry = "SELECT * FROM HOSP_EMPANEL_MASTER_DATA_REF WHERE REFNO=?";
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("@REFNO", refno);
            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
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
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
        }
        return dt;
    }

    public void Create_NewEntityWithLogin(string refno, PowerEntityViewBO BO)
    {
        
        OleDbCommand cmd = conn.CreateCommand();
        try
        {
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "POWER_MANAGEENTITY_EMPANEL";
            cmd.Parameters.AddWithValue("@vflag", "INSERT");
            cmd.Parameters.AddWithValue("@vENTITYCODE", "");
            cmd.Parameters.AddWithValue("@vENTITYTYPE", BO.ENTITYTYPE);
            cmd.Parameters.AddWithValue("@vSUBENTITYTYPE", BO.SUBENTITYTYPE);
            cmd.Parameters.AddWithValue("@vENTITYNAME", BO.ENTITYNAME);
            cmd.Parameters.AddWithValue("@vADDRESS", BO.ADDRESS);
            cmd.Parameters.AddWithValue("@vLOC", BO.LOC);
            cmd.Parameters.AddWithValue("@vPINCODE", BO.PINCODE);
            cmd.Parameters.AddWithValue("@vSTATE", BO.STATE);
            cmd.Parameters.AddWithValue("@vCOUNTRY", BO.COUNTRY);
            cmd.Parameters.AddWithValue("@vPHONE", BO.PHONE1);
            cmd.Parameters.AddWithValue("@vMOBILE", BO.MOBILE);
            cmd.Parameters.AddWithValue("@vFAX", BO.FAX);
            cmd.Parameters.AddWithValue("@vEMAIL", BO.EMAIL);
            cmd.Parameters.AddWithValue("@vWEBADDRESS", BO.WEBADDRESS);

            cmd.Parameters.AddWithValue("@vENTITYCREATEDBY", BO.ENTITYCREATEDBY);
            cmd.Parameters.AddWithValue("@vISSMS", "N");
            cmd.Parameters.AddWithValue("@vIndustry", BO.Industry);
            cmd.Parameters.AddWithValue("@vSubIndustry", BO.SubIndustry);
            cmd.Parameters.AddWithValue("@vUserid", BO.Userid);
            cmd.Parameters.AddWithValue("@vusername", BO.username);
            cmd.Parameters.AddWithValue("@vPassword", BO.Password);
            cmd.Parameters.AddWithValue("@vuserrole", BO.userrole);
            cmd.Parameters.AddWithValue("@vCreatedby", Convert.ToString(BO.Createdby));
            cmd.Parameters.AddWithValue("@vCreatorrole", Convert.ToString(BO.Creatorrole));
            cmd.Parameters.AddWithValue("@vSecQuestion", BO.SecQuestion);
            cmd.Parameters.AddWithValue("@vSecAnswer", BO.SecAnswer);
            cmd.Parameters.AddWithValue("@vuserPhone", BO.userPhone);
            cmd.Parameters.AddWithValue("@vusermobile", BO.usermobile);
            cmd.Parameters.AddWithValue("@vuserFax", BO.userFax);
            cmd.Parameters.AddWithValue("@vuserEmail", BO.userEmail);
            cmd.Parameters.AddWithValue("@vPANNO", BO.PANNO);
            cmd.Parameters.AddWithValue("@vTANNO", BO.TANNO);
            cmd.Parameters.AddWithValue("@vTAXREGNO", BO.TAXREGNO);
            cmd.Parameters.AddWithValue("@vALTCONTACTNO", BO.ALTCONTACTNO);
            cmd.Parameters.AddWithValue("@vALTEMAILID", BO.ALTEMAILID);
            cmd.Parameters.AddWithValue("@vALTADDRESS", BO.ALTADDRESS);
            cmd.Parameters.AddWithValue("@REFNO",refno);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }

        }
    }

    public void UnAffiliateEntity(string hospcode, string tpacode,string REFNO,string entitytype)
    {
        OleDbCommand cmd = null;
        OleDbCommand cmd2 = null;
        try
        {
            string qry = "DELETE FROM AFFILIATION WHERE HOSPCODE=? AND TPACODE=? ";
            string qry2 = "UPDATE HOSP_EMPANEL_VIRTUAL_ENTITY_CODE set IS_ACTIVE='False' where REFNO=?";
            cmd = new OleDbCommand(qry, conn);
            if (entitytype.Equals("T") || entitytype.Equals("I") || entitytype.Equals("C"))
            {
                cmd.Parameters.AddWithValue("HOSPCODE", hospcode);
                cmd.Parameters.AddWithValue("TPACODE", tpacode);
            }
            else
            {
                cmd.Parameters.AddWithValue("HOSPCODE", tpacode);
                cmd.Parameters.AddWithValue("TPACODE", hospcode);
            }
            cmd2 = new OleDbCommand(qry2, conn);
            cmd2.Parameters.AddWithValue("@REFNO", REFNO);
            conn.Open();
            cmd.ExecuteNonQuery();
            cmd2.ExecuteNonQuery();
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
            if (cmd != null) cmd.Dispose();
            if (cmd2 != null) cmd.Dispose();
        }
    }

    public Boolean EntityAffiliationAvailability(string hospcode, string tpacode)
    {
        Boolean availability = false;
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            string qry = "SELECT * FROM AFFILIATION WHERE HOSPCODE=? and TPACODE=?";
            cmd = new OleDbCommand(qry, conn);
            cmd.Parameters.AddWithValue("@HOSPCODE", hospcode);
            cmd.Parameters.AddWithValue("@TPACODE", tpacode);
            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                availability = true;
            }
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
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
        }
        return availability;
    }

    #region HealthCamp
    public DataTable GetPayerHealthScheme(string entitycode)
    {
        OleDbCommand cmd = null;
        DataTable EntityDT = null;
        OleDbDataAdapter EntityAdpt = null;
        try
        {
            string selectQuery = "SELECT * FROM PAYER_HEALTHSCHEME WHERE  entitycode=? ";
            cmd = new OleDbCommand(selectQuery, conn);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            EntityAdpt = new OleDbDataAdapter(cmd);
            EntityDT = new DataTable();
            EntityAdpt.Fill(EntityDT);
            //return EntityDT;
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (EntityAdpt != null) EntityAdpt.Dispose();
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return EntityDT;
    }
    #endregion

    public bool CheckAvailabePayerCode(string entitycode)
    {
        OleDbCommand cmd = null;
        OleDbDataReader dr = null;
        bool flag = false;
        try
        {
            string qry = "SELECT * FROM MASTERTPA where TPACODE=?";
            cmd = new OleDbCommand(qry, conn);
            cmd.Parameters.AddWithValue("@tpacode", entitycode);
            conn.Open();
            dr = cmd.ExecuteReader();
            if (dr.Read())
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
            if (dr != null)
            {
                dr.Close();
                dr.Dispose();
            }
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
            if (cmd != null) cmd.Dispose();
        }
        return flag;

    }


    public bool CheckAvailabeEmpanelment(HospitalEmpanelmentDataBO objHospitalEmpanelmentDataBO, string qry1)
    {
        OleDbCommand cmd = null;
        OleDbDataReader dr = null;
        bool flag = false;
        try
        {
            string qryReg = "SELECT COUNT(*)count1 FROM HOSPITAL_EMPANELMENT_DATA where REGISTRATION_NO=? and PAYER_CODE=? and REGISTRATION_NO in (SELECT REGISTRATION_NO FROM HOSPITAL_EMPANELMENT_DATA  WHERE  REFNO <> ?)  GROUP BY REGISTRATION_NO,payer_code ";
            string qryPan = "SELECT COUNT(*)count1 FROM HOSPITAL_EMPANELMENT_DATA where PAN_NO=? and PAYER_CODE=? and PAN_NO in (SELECT PAN_NO FROM HOSPITAL_EMPANELMENT_DATA  WHERE  REFNO <> ?)  GROUP BY PAN_NO,payer_code ";
            string qry = "SELECT REFNO FROM HOSPITAL_EMPANELMENT_DATA H,PAYER_HEALTHSCHEME P WHERE  PAYER_CODE=? AND P.HEALTHSCHEME=? AND P.SCHEMEID=H.PAYER_SCHEME AND PROVIDER_ENTITY_NAME=? AND PROVIDER_TYPE =? AND PINCODE=? AND MD_MOBILE=?";
            
            if (qry1.Contains("REGISTRATION_NO"))
            {
                cmd = new OleDbCommand(qryReg, conn);
                cmd.Parameters.AddWithValue("@REGISTRATION_NO", objHospitalEmpanelmentDataBO.REGISTRATION_NO);
                cmd.Parameters.AddWithValue("@Payercode", objHospitalEmpanelmentDataBO.PAYER_CODE);
                cmd.Parameters.AddWithValue("@Refno", objHospitalEmpanelmentDataBO.REFNO);
            }
            else if (qry1.Contains("PAN_NO"))
            {
                cmd = new OleDbCommand(qryPan, conn);
                cmd.Parameters.AddWithValue("@PAN_NO", objHospitalEmpanelmentDataBO.PAN_NO);
                cmd.Parameters.AddWithValue("@Payercode", objHospitalEmpanelmentDataBO.PAYER_CODE);
                cmd.Parameters.AddWithValue("@Refno", objHospitalEmpanelmentDataBO.REFNO);
            }
            else
            {
                cmd = new OleDbCommand(qry, conn);
                cmd.Parameters.AddWithValue("@Payercode", objHospitalEmpanelmentDataBO.PAYER_CODE);
                cmd.Parameters.AddWithValue("@PAYERSCHEME", objHospitalEmpanelmentDataBO.PAYER_SCHEME);
                cmd.Parameters.AddWithValue("@PROVIDERENTITYNAME", objHospitalEmpanelmentDataBO.PROVIDER_ENTITY_NAME);
                cmd.Parameters.AddWithValue("@PROVIDERTYPE", objHospitalEmpanelmentDataBO.PROVIDER_TYPE);
                cmd.Parameters.AddWithValue("@PINCODE", objHospitalEmpanelmentDataBO.PINCODE);
                cmd.Parameters.AddWithValue("@MOBILE", objHospitalEmpanelmentDataBO.MOBILE);

            }
            // cmd.Parameters.AddWithValue("@Refno", objHospitalEmpanelmentDataBO.REFNO);
           
            conn.Open();
            dr = cmd.ExecuteReader();
            if (dr.Read())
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
            if (dr != null)
            {
                dr.Close();
                dr.Dispose();
            }
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
            if (cmd != null) cmd.Dispose();
        }
        return flag;

    }

    public DataTable SelectPayerProviderCode1(string refno)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            string strQry = "SELECT * FROM HOSPITAL_EMPANELMENT_DATA WHERE REFNO=?";
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("@REFNO", refno);
            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
        }
        return dt;
    }

    public DataTable SelectProviderInfo(string refno, string Hid)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            string strQry = "SELECT * FROM HOSPITAL_EMPANELMENT_DATA WHERE REFNO=? AND HID=?";
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("@REFNO", refno);
            cmd.Parameters.AddWithValue("@hid", Hid);
            adpt = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            adpt.Fill(dt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
        }
        return dt;
    }

    #region EMPANELMENTMIS
    public DataSet FillEmpanelmentMISExcel(string entitycode)
    {
        DataSet ds = null;
        //string StrCondition = "";
        //string Strdraftcondition = "";
        //string searchstr = SerachQuries.ToUpper();
        //string QuriesStr = "";
        //string condquery = "";
        //string type = "string";
        OleDbCommand cmd = null;
        OleDbDataAdapter Adpt = null;
        try
        {
            //if (searchstr.Length > 2)
            //{
            //    long mob;
            //    if (Int64.TryParse(searchstr, out mob))
            //    {
            //        condquery += " AND ( R1.MD_MOBILE  LIKE '%'+?+'%') AND R1.PROVIDER_STATUS !='DRAFT' ";
            //        type = "number";
            //    }
            //    else
            //    {
            //        condquery += " AND (UPPER(R1.REFNO) LIKE  '%'+?+'%' OR UPPER(R1.PROVIDER_ENTITY_NAME) LIKE  '%'+?+'%' OR UPPER(R1.APPLICANT_NAME) LIKE  '%'+?+'%' OR UPPER(R1.PROVIDER_OWNERSHIP) LIKE  '%'+?+'%' ) AND R1.PROVIDER_STATUS !='DRAFT' ";
            //    }
            //}
            //if (city.Length > 0)
            //{
            //    StrCondition += " AND R1.CITY=? ";
            //}
            //if (District.Length > 0)
            //{
            //    StrCondition += " AND R1.DISTRICT=? ";
            //}
            //if (HospType.Length > 0)
            //{
            //    StrCondition += " AND R1.PROVIDER_TYPE =? ";
            //}
            ////if (Speciality.Length > 0)
            ////{
            ////    StrCondition += " AND SPECIALITY=? ";
            ////}
            //if (btntype != "draft")
            //{
            //    if (userRole.Equals("Empanel-Validator"))
            //    {
            //        if (StrCondition.Length < 3)
            //        {
            //            StrCondition += " AND R1.PROVIDER_SUBMIT_TIME >GETDATE() -" + DateInterval;
            //        }
            //    }
            //    if (userRole.Equals("Empanel-Approver"))
            //    {
            //        if (StrCondition.Length < 3)
            //        {
            //            StrCondition += " AND R1.VALIDATOR_TIME >GETDATE() -" + DateInterval;
            //        }
            //    }
            //    else
            //    {
            //        if (StrCondition.Length < 3)
            //        {
            //            StrCondition += " AND R1.VALIDATOR_TIME >GETDATE() -" + DateInterval;
            //        }
            //    }

            //    Strdraftcondition += " AND R1.PROVIDER_SUBMIT_TIME !=''";
            //}

            //QuriesStr = "select R1.* from(SELECT  a.*,b.ACC_CERT_TYPE_ID,b.EFFECTIVE_DATE,c.FUNCTIONARY_TYPE_ID,c.FUNCTIONARY,c.MOBILE FUNCTIONMOBILE,c.FAX FUNCTIONFAX,c.EMAIL FUNCTIONEMAIL,d.SPECIALITY_ID SPCWISESPECIALITYID,d.AVAILABLE SPCWISEAVAILABLE,d.AVAILABE_CAMP,d.ANESTHETIST_24BY7,d.OT,d.STERILLITY,d.TOTAL_BEDS SPCWISETOTALBEDS,d.ICU_BEDS SPCWISEICUBEDS,d.NO_BEDS_POST_OP_FACILITY,d.NO_BEDS_STEP_DOWN_FACILITY,d.EQUIPMENT_IN_THEATRES,d.VALIDATER_APPROVE,d.APPROVER_APPROVE,D1.CATEGORYID,D1.AVAILABLE CATWISEAVALABLE,D1.TOTAL_BEDS CATWISETOTALBEDS,D1.NO_BEDS_FEMALE,D1.NO_BEDS_MALE,D1.EQUIPMENTS,e.CRITICAL_FACILITIESID,e.AVAILABLE FACILITYWISEAVAILABLE,e.TWENTY4BY7,e.IS_INHOUSE,e.WORKING_HOURS_FROM,e.WORKING_HOURS_TO,e.UPLOAD_AFFIDAVIT_FILE,f.EQUIPMENT_TYPEID,f.NO_EQUIPMENTS,f.EQUIPMENT_MODELS,h.SPECIALIST_NAME,h.SPECIALITY_ID SPECIALISTSPECIALITY,h.QUALIFICATION SPECIALISTQLY,h.REGISTRATION_NO SPECIALISTREGNO,h.EXPERIENCE SPECIALISTEXPERIENCE,h.CONTRACT_TYPE SPECIALISTCONTRACT,h.NO_CASES_HANDLED,h.MOBILE_NO SPECIALISTMOBILE,g.STAFF_NAME,g.DEPARTMENTID,g.JOB_ROLE,g.QUALIFICATION STAFFQLY,g.EXPERIENCE STAFFEXPERIENCE,g.CONTRACT_TYPE STAFFCONTRACT,g.MOBILE_NO STAFFMOBILE,g.REMARKS FROM dbo.HOSPITAL_EMPANELMENT_DATA AS a inner JOIN dbo.HOSP_EMPANEL_ACC_CERTIFÌCATIONS  AS b ON (a.REFNO = b.REFNO AND a.HID=b.HID) LEFT OUTER JOIN dbo.HOSP_EMPANEL_PROVIDER_FUNCTIONARIES AS c ON (a.REFNO = c.REFNO and a.HID=c.HID) LEFT OUTER JOIN dbo.HOSP_EMPANEL_SPEC_WISE_INF_DETAILS AS d ON (a.REFNO = d.REFNO And a.HID= d.hid)LEFT OUTER JOIN dbo.HOSP_EMPANEL_CATEG_WISE_BED_INFRAST AS D1 ON (a.REFNO = D1.REFNO  AND a.hid=D1.HID)LEFT OUTER JOIN dbo.HOSP_EMPANEL_CRITICAL_FACILITIES_DETAILS AS e ON (a.REFNO = e.REFNO AND a.hid=e.HID)LEFT OUTER JOIN dbo.HOSP_EMPANEL_EQUIPMENT_DETAILS AS f ON  (a.REFNO = f.REFNO AND a.hid=f.HID)LEFT OUTER JOIN dbo.HOSP_EMPANEL_OTHER_STAFF_DETAILS AS g ON (a.REFNO = g.REFNO AND a.hid=g.HID)LEFT OUTER JOIN dbo.HOSP_EMPANEL_SPECIALISTS_DETAIL AS h ON (a.REFNO = h.REFNO AND a.hid=h.HID))R1 where   r1.HID=(SELECT MAX(HID)FROM HOSPITAL_EMPANELMENT_DATA WHERE REFNO=R1.REFNO) AND R1.PAYER_CODE=? "+ condition1 + condquery + StrCondition + Strdraftcondition + " order by R1.REFNO desc";
            
            cmd = new OleDbCommand("USP_EMPANEL_MIS", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            //cmd = new OleDbCommand(QuriesStr, conn);
            //cmd.Parameters.AddWithValue("@status", "draft");
            cmd.Parameters.AddWithValue("@PAYERCODE", entitycode);
           
            //cmd.Parameters.AddWithValue("@status", btntype);

            //if (searchstr.Length > 2)
            //{
            //    cmd.Parameters.AddWithValue("@searchkey", searchstr);
            //    if (type == "string")
            //    {
            //        cmd.Parameters.AddWithValue("@searchkey", searchstr);
            //        cmd.Parameters.AddWithValue("@searchkey", searchstr);
            //        cmd.Parameters.AddWithValue("@searchkey", searchstr);
            //    }
            //}
            //if (city.Length > 0)
            //{
            //    cmd.Parameters.AddWithValue("@city", city);
            //}
            //if (District.Length > 0)
            //{
            //    cmd.Parameters.AddWithValue("@District", District);
            //}
            //if (HospType.Length > 0)
            //{
            //    cmd.Parameters.AddWithValue("@HospType", HospType);
            //}
            //if (Speciality.Length > 0)
            //{
            //    cmd.Parameters.AddWithValue("@Speciality", Speciality);
            //}
            conn.Open();
            cmd.ExecuteNonQuery();
            ds = new DataSet();
            Adpt = new OleDbDataAdapter(cmd);
            Adpt.Fill(ds);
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
        return ds;
    }
    #endregion


    public DataTable getSpecialityDetail(string refNo, string hid, string SPECIALITYID)
    {


        DataTable dtTable = null;
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        try
        {
            dtTable = new DataTable();
            string strQry = "SELECT * from HOSP_EMPANEL_SPECIALISTS_DETAIL WHERE REFNO= ? and HID=? and SPECIALITY_ID=?";

            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("vrefNo", refNo);
            cmd.Parameters.AddWithValue("vhid", hid);
            cmd.Parameters.AddWithValue("vSPECIALITYID", SPECIALITYID);

            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dtTable);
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
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dtTable;
    }

    public DataTable getSpecialityCriteria(string refNo, string hid, string SPECIALITYID)
    {


        DataTable dtTable = null;
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        try
        {
            dtTable = new DataTable();
            //string strQry = "select * from SpecialityCriteria where SPECIALITYID=?";

            string strQry = "SELECT  A.CRITERIAID,A.SPECIALITYID, A.CRITERIA, B.AVAILABLE,B.REMARKS,B.REFNO,B.HID FROM SpecialityCriteria A  " +
                        " LEFT JOIN (SELECT * FROM  HOSP_EMPANEL_SPECIALITY_CRITERIA WHERE REFNO= ? and HID= ?) B " +
                        " ON  a.SPECIALITYID=b.SPECIALITYID AND A.CRITERIAID=B.CRITERIAID  where a.SPECIALITYID=?";

            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("vrefNo", refNo);
            cmd.Parameters.AddWithValue("vhid", hid);
            cmd.Parameters.AddWithValue("vSPECIALITYID", SPECIALITYID);

            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dtTable);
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
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dtTable;
    }

    public DataTable getSpecialityProcedure(string refNo, string hid, string SPECIALITYID)
    {
        DataTable dtTable = null;
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        try
        {
            dtTable = new DataTable();
            //string strQry = "select * from SpecialityProcedure where SPECIALITYID=?";

            string strQry = "SELECT A.PROCEDUREID,A.SPECIALITYID, A.PROCEDURENAME, B.AVAILABLE,B.REMARKS,B.REFNO,B.HID FROM SpecialityProcedure A  " +
                            " LEFT JOIN (SELECT * FROM  HOSP_EMPANEL_SPECIALITY_PROC WHERE REFNO=?  and HID= ?) B " +
                            " ON  a.SPECIALITYID=b.SPECIALITYID AND A.PROCEDUREID=B.SPECIALITY_PROC_ID  where a.SPECIALITYID=?";

            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("vrefNo", refNo);
            cmd.Parameters.AddWithValue("vhid", hid);
            cmd.Parameters.AddWithValue("vSPECIALITYID", SPECIALITYID);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dtTable);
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
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dtTable;
    }

    public DataTable getInfraDesignation(string refNo, string hid, string Unit, string Designation)
    {
        DataTable dtTable = null;
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        try
        {
            dtTable = new DataTable();

            string strQry = "SELECT '0' RowNumber, NAME Column1,REGNO Column2,QUALIFICATION Column3,OTHER_PRACTICING_HOSPITALS Column4,DOCUMENT Column5 FROM HOSP_EMPANEL_INFRA_DESIGNATION WHERE REFNO=? and HID= ? and UNIT=? and Designation=?";

            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("vrefNo", refNo);
            cmd.Parameters.AddWithValue("vhid", hid);
            cmd.Parameters.AddWithValue("vUnit", Unit);
            cmd.Parameters.AddWithValue("vDesignation", Designation);

            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dtTable);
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
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dtTable;
    }

    public DataTable getSpecialityUnit(string refNo, string hid, string SPECIALITYID, string Unit)
    {
        DataTable dtTable = null;
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        try
        {
            dtTable = new DataTable();

            string strQry = "SELECT '0' RowNumber, isnull(M.MASTER_TYPE_DATA,'') DESIGNATION_NAME, A.DESIGNATION Column1,A.NAME Column2,A.REGNO Column3,A.QUALIFICATION Column4,A.OTHER_PRACTICING_HOSPITALS Column5,A.DOCUMENT Column6 FROM HOSP_EMPANEL_SPECIALITY_UNIT A left outer join MASTER_TYPE_DATABASE M on M.MASTER_TYPE_DATA_ID=A.DESIGNATION WHERE A.REFNO=? and A.HID= ? and A.SPECIALITYID=? and A.UNIT=?";

            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("vrefNo", refNo);
            cmd.Parameters.AddWithValue("vhid", hid);
            cmd.Parameters.AddWithValue("vSPECIALITYID", SPECIALITYID);
            cmd.Parameters.AddWithValue("vUnit", Unit);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dtTable);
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
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dtTable;
    }

    public DataTable getSpecialityICU(string refNo, string hid, string SPECIALITYID, string Unit, string Designation)
    {
        DataTable dtTable = null;
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        try
        {
            dtTable = new DataTable();

            string strQry = "SELECT '0' RowNumber, NAME Column1,REGNO Column2,QUALIFICATION Column3,OTHER_PRACTICING_HOSPITALS Column4,DOCUMENT Column5 FROM HOSP_EMPANEL_SPECIALITY_ICU WHERE REFNO=? and HID= ? and SPECIALITYID=? and UNIT=? and Designation=?";

            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("vrefNo", refNo);
            cmd.Parameters.AddWithValue("vhid", hid);
            cmd.Parameters.AddWithValue("vSPECIALITYID", SPECIALITYID);
            cmd.Parameters.AddWithValue("vUnit", Unit);
            cmd.Parameters.AddWithValue("vDesignation", Designation);

            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dtTable);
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
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dtTable;
    }

    public DataTable getCriterion(string REFNO, string HID, string entitytype, string entitycode, string MasterType)
    {
        DataTable dtTable = null;
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        try
        {
            dtTable = new DataTable();
            string strQry = "SELECT  A.MASTER_TYPE_DATA_ID,A.MASTER_TYPE_DATA, B.AVAILABLE,B.REMARKS,B.DOCUMENT1,B.REFNO,B.HID FROM MASTER_TYPE_DATABASE A  " +
                            " LEFT JOIN ( SELECT * FROM  HOSP_EMPANEL_CRITERION WHERE REFNO= ? and HID= ? ) B " +
                            " ON A.MASTER_TYPE_DATA_ID=B.CRITERION_TYPE_ID WHERE A.MASTER_TYPE_ID = ? AND A.ENTITY_TYPE=? AND A.ENTITY_CODE=?";

            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("vRefNo", REFNO);
            cmd.Parameters.AddWithValue("vHid", HID);
            cmd.Parameters.AddWithValue("vMasterType", MasterType);
            cmd.Parameters.AddWithValue("ventitytype", entitytype);
            cmd.Parameters.AddWithValue("ventitytype", entitycode);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dtTable);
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
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dtTable;
    }


    public void InsertHospitalEmpanelEmployee(DataTable dtEmp, string refno, string hid)
    {
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_INSERT_HOSP_EMPANEL_EMPLOYEE", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlParameter param1 = cmd.Parameters.AddWithValue("@ARR_EMP", SqlDbType.Structured);
            param1.Value = dtEmp;

            cmd.Parameters.AddWithValue("@REFNO", refno);
            cmd.Parameters.AddWithValue("@HID", hid);

            conn1.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
            if (cmd != null) cmd.Dispose();
        }

    }

    public void InsertEmpanelCriterion(DataTable dtCategories, HospitalEmpanelmentDataBO objHospitalEmpanelmentDataBO)
    {
        SqlCommand cmd = null;
        try
        {
            cmd = new SqlCommand("USP_INSERT_EMPANEL_CRITERION", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlParameter param1 = cmd.Parameters.AddWithValue("@ARR_CRITERION", SqlDbType.Structured);
            param1.Value = dtCategories;          

            cmd.Parameters.AddWithValue("@REFNO", objHospitalEmpanelmentDataBO.REFNO);
            cmd.Parameters.AddWithValue("@HID", objHospitalEmpanelmentDataBO.HID);

            conn1.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
            if (cmd != null) cmd.Dispose();
        }

    }

    public DataTable GetEmpanelmentData_Employee(String strRefId, string strHid)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            string strQry = "select '0' RowNumber,DESIGNATION Column1, DEPARTMENT Column2, NAME Column3,MOBILE Column4,EMAIL Column5,FAX Column6,REFNO,HID from HOSPITAL_EMPANELMENT_DATA_EMPLOYEE WHERE REFNO =? AND HID=?";
            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("@REFNO", strRefId);
            cmd.Parameters.AddWithValue("@HID", strHid);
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
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }


    public DataTable isEmpanelmentExists(string PAYERCODE, string PROVIDER_TYPE, string PINCODE, string MD_MOBILE, string MD_EMAIL, string REFNO)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            string strQry = "select REFNO from HOSPITAL_EMPANELMENT_DATA where ISDELETED ='N' and REFNO!=? and PAYER_CODE=? and PROVIDER_TYPE=? and PINCODE=? and MD_MOBILE=? and MD_EMAIL=? order by CREATED_ON";

            cmd = new OleDbCommand(strQry, conn);
            cmd.Parameters.AddWithValue("@REFNO", REFNO);
            cmd.Parameters.AddWithValue("@PAYERCODE", PAYERCODE);
            cmd.Parameters.AddWithValue("@PROVIDER_TYPE", PROVIDER_TYPE);
            cmd.Parameters.AddWithValue("@PINCODE", PINCODE);
            cmd.Parameters.AddWithValue("@MD_MOBILE", MD_MOBILE);
            cmd.Parameters.AddWithValue("@MD_EMAIL", MD_EMAIL);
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
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable FillEmpanelmentMIS(string entitycode, string refno, string hospName, string providerType, string ownership, string hospType, string speciality, string state, string district, string city, string pincode, string mdMobile, string mdEmail, string datetype, string fromDate, string ToDate)
    {
        SqlCommand cmd = null;
        SqlDataAdapter da = null;
        DataTable dt = null;
        try
        {
            int noOfDays = 100;
            cmd = new SqlCommand("USP_EmpanelmentMIS", conn1);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@NoOfDays", noOfDays);
            cmd.Parameters.AddWithValue("@EntityCode", entitycode);
          
            if (refno.Length > 3)
            {
                cmd.Parameters.AddWithValue("@refno", refno);
            }
            else
            {
                cmd.Parameters.AddWithValue("@refno", DBNull.Value);
            }

            if (providerType.Length > 3)
            {
                cmd.Parameters.AddWithValue("@providerType", providerType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@providerType", DBNull.Value);
            }
            
            if (ownership.Length > 3)
            {
                cmd.Parameters.AddWithValue("@ownership", ownership);
            }
            else
            {
                cmd.Parameters.AddWithValue("@ownership", DBNull.Value);
            }

            if (hospType.Length > 3)
            {
                cmd.Parameters.AddWithValue("@hospType", hospType);
            }
            else
            {
                cmd.Parameters.AddWithValue("@hospType", DBNull.Value);
            }

            if (speciality.Length > 3)
            {
                cmd.Parameters.AddWithValue("@speciality", speciality);
            }
            else
            {
                cmd.Parameters.AddWithValue("@speciality", DBNull.Value);
            }

            if (state.Length > 3)
            {
                cmd.Parameters.AddWithValue("@state", state);
            }
            else
            {
                cmd.Parameters.AddWithValue("@state", DBNull.Value);
            }

            if (district.Length > 3)
            {
                cmd.Parameters.AddWithValue("@district", district);
            }
            else
            {
                cmd.Parameters.AddWithValue("@district", DBNull.Value);
            }

            if (city.Length > 3)
            {
                cmd.Parameters.AddWithValue("@city", city);
            }
            else
            {
                cmd.Parameters.AddWithValue("@city", DBNull.Value);
            }

            if (pincode.Length > 3)
            {
                cmd.Parameters.AddWithValue("@pincode", pincode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@pincode", DBNull.Value);
            }

            if (mdMobile.Length > 3)
            {
                cmd.Parameters.AddWithValue("@mdMobile", mdMobile);
            }
            else
            {
                cmd.Parameters.AddWithValue("@mdMobile", DBNull.Value);
            }

            if (mdEmail.Length > 3)
            {
                cmd.Parameters.AddWithValue("@mdEmail", mdEmail);
            }
            else
            {
                cmd.Parameters.AddWithValue("@mdEmail", DBNull.Value);
            }

            if (datetype.Length > 3)
            {
                cmd.Parameters.AddWithValue("@datetype", datetype);
            }
            else
            {
                cmd.Parameters.AddWithValue("@datetype", DBNull.Value);
            }

            if (fromDate.Length > 3)
            {
                cmd.Parameters.AddWithValue("@fromDate", fromDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@fromDate", DBNull.Value);
            }

            if (ToDate.Length > 3)
            {
                cmd.Parameters.AddWithValue("@toDate", ToDate);
            }
            else
            {
                cmd.Parameters.AddWithValue("@toDate", DBNull.Value);
            }

            cmd.CommandTimeout = 1000;
            da = new SqlDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (da != null) da.Dispose();
            if (conn1.State != ConnectionState.Closed)
            {
                conn1.Close();
            }
        }
        return dt;
    }
    #endregion

}
