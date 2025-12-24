using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;
using System.Collections;

/// <summary>
/// Summary description for courierNewDal
/// </summary>
public class CourierCompanyDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
    //OleDbCommand cmd = null;
    //DataTable dt = null;
    //OleDbDataAdapter oda=null;
    #endregion

    #region CONSTRUCTOR
    public CourierCompanyDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    public int FillCompanydataDal(courier_company courier)
    {
        OleDbCommand cmd = null;
        DataTable dt = null;
        OleDbDataAdapter oda = null;
        int countDAL = 0;
        try
        {
            string sql = "select * from courier_company where courierid = :cid";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("cid", courier.COURIERID);
            dt = new DataTable();
            oda = new OleDbDataAdapter(cmd);
            oda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                courier.COURIERNAME = Convert.ToString(dt.Rows[0].ItemArray.GetValue(1));
                courier.MANAGER = Convert.ToString(dt.Rows[0].ItemArray.GetValue(2));
                courier.MANAGER_MOB = Convert.ToString(dt.Rows[0].ItemArray.GetValue(3));
                courier.COURIERTYPE = Convert.ToString(dt.Rows[0].ItemArray.GetValue(4));
                courier.ADDRESS = Convert.ToString(dt.Rows[0].ItemArray.GetValue(5));
                courier.REGNO = Convert.ToString(dt.Rows[0].ItemArray.GetValue(6));
                courier.CITY = Convert.ToString(dt.Rows[0].ItemArray.GetValue(7));
                courier.PINCODE = Convert.ToString(dt.Rows[0].ItemArray.GetValue(8));
                courier.STATE = Convert.ToString(dt.Rows[0].ItemArray.GetValue(9));
                courier.COUNTRY = Convert.ToString(dt.Rows[0].ItemArray.GetValue(10));
                courier.EMAIL = Convert.ToString(dt.Rows[0].ItemArray.GetValue(11));
                courier.PHONE = Convert.ToString(dt.Rows[0].ItemArray.GetValue(12));
                courier.MOBILE = Convert.ToString(dt.Rows[0].ItemArray.GetValue(13));
                courier.ALT_EMAIL = Convert.ToString(dt.Rows[0].ItemArray.GetValue(14));
                courier.ALT_PHONE = Convert.ToString(dt.Rows[0].ItemArray.GetValue(15));
                courier.ALT_MOBILE = Convert.ToString(dt.Rows[0].ItemArray.GetValue(16));
                courier.PANNO = Convert.ToString(dt.Rows[0].ItemArray.GetValue(17));
                courier.TANNO = Convert.ToString(dt.Rows[0].ItemArray.GetValue(18));
                courier.TAXREGNO = Convert.ToString(dt.Rows[0].ItemArray.GetValue(19));
                courier.COURIERPROFILE = Convert.ToString(dt.Rows[0].ItemArray.GetValue(20));
                courier.STATUS = Convert.ToString(dt.Rows[0].ItemArray.GetValue(21));
                countDAL = 1;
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
            if (oda != null) oda.Dispose();
        }
        return countDAL;
    }

    public string SaveCompanyDataDAL(courier_company courier, string btype)
    {
        string str = "";
        string sql = "";
        OleDbCommand cmd = null;
        cmd = conn.CreateCommand();
        cmd.CommandType = CommandType.Text;
        try
        {
            if (btype.Equals("Save"))
            {
                sql = "INSERT INTO COURIER_COMPANY(COURIERID,COURIERNAME,MANAGER,MANAGER_MOB,COURIERTYPE,ADDRESS,REGNO,CITY,PINCODE,STATE,COUNTRY,EMAIL,PHONE,MOBILE,ALT_EMAIL,ALT_PHONE,ALT_MOBILE,PANNO,TANNO,TAXREGNO,COURIERPROFILE,ENTRYBY,ENTRYON,STATUS,ENTITYCODE) VALUES(SEQ_PHVENDOR.NEXTVAL,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,SYSDATE,?,?)";
                cmd = new OleDbCommand(sql, conn);
            }
            else
            {
                sql = "UPDATE COURIER_COMPANY SET COURIERNAME=?,MANAGER=?,MANAGER_MOB=?,COURIERTYPE=?,ADDRESS=?,REGNO=?,CITY=?,PINCODE=?,STATE=?,COUNTRY=?,EMAIL=?,PHONE=?,MOBILE=?,ALT_EMAIL=?,ALT_PHONE=?,ALT_MOBILE=?,PANNO=?,TANNO=?,TAXREGNO=?,COURIERPROFILE=?,ENTRYBY=?,ENTRYON=SYSDATE WHERE COURIERID=?";
                cmd = new OleDbCommand(sql, conn);
            }
            cmd.Parameters.AddWithValue("COURIERNAME", courier.COURIERNAME.Trim());
            cmd.Parameters.AddWithValue("MANAGER", courier.MANAGER.Trim());
            cmd.Parameters.AddWithValue("MANAGER_MOB", courier.MANAGER_MOB.Trim());
            cmd.Parameters.AddWithValue("COURIERTYPE", courier.COURIERTYPE.Trim());
            cmd.Parameters.AddWithValue("ADDRESS", courier.ADDRESS.Trim());
            cmd.Parameters.AddWithValue("REGNO", courier.REGNO.Trim());
            cmd.Parameters.AddWithValue("CITY", courier.CITY.Trim());
            cmd.Parameters.AddWithValue("PINCODE", courier.PINCODE.Trim());
            cmd.Parameters.AddWithValue("STATE", courier.STATE.Trim());
            cmd.Parameters.AddWithValue("COUNTRY", courier.COUNTRY.Trim());
            cmd.Parameters.AddWithValue("EMAIL", courier.EMAIL.Trim());
            cmd.Parameters.AddWithValue("PHONE", courier.PHONE.Trim());
            cmd.Parameters.AddWithValue("MOBILE", courier.MOBILE.Trim());
            cmd.Parameters.AddWithValue("ALT_EMAIL", courier.ALT_EMAIL.Trim());
            cmd.Parameters.AddWithValue("ALT_PHONE", courier.ALT_PHONE.Trim());
            cmd.Parameters.AddWithValue("ALT_MOBILE", courier.ALT_MOBILE.Trim());
            cmd.Parameters.AddWithValue("PANNO", courier.PANNO.Trim());
            cmd.Parameters.AddWithValue("TANNO", courier.TANNO.Trim());
            cmd.Parameters.AddWithValue("TAXREGNO", courier.TAXREGNO.Trim());
            cmd.Parameters.AddWithValue("COURIERPROFILE", courier.COURIERPROFILE.Trim());
            cmd.Parameters.AddWithValue("userid", courier.ENTRYBY);
            if (btype.Equals("Save"))
            {
                cmd.Parameters.AddWithValue("STATUS", "Active");
                cmd.Parameters.AddWithValue("ENTITYCODE", courier.ENTITYCODE);
                str = "Courier Company " + courier.COURIERNAME + " has been Created ";
            }
            else
            {
                cmd.Parameters.AddWithValue("COURIERID", courier.COURIERID);
                str = "Courier Company " + courier.COURIERNAME + " has been Updated ";
            }
            conn.Open();
            cmd.ExecuteNonQuery();
            cmd.Dispose();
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
            if (cmd != null) cmd.Dispose();
        }
        return str;
    }

    public DataTable FillCompanyDetailDAL(courier_company courier, string str)
    {
        OleDbCommand cmd = null;
        DataTable dt = null;
        OleDbDataAdapter oda = null;
        string searchkey = str;
        string conditionQry = "";
        string type = "string";
        try
        {
            if (searchkey.Length > 2)
            {
                long mob;
                if (Int64.TryParse(searchkey, out mob))
                {
                    conditionQry += " AND (MANAGER_MOB LIKE '%'||?||'%' OR courierid LIKE '%'||?||'%')";
                    type = "number";
                }
                else if (searchkey == "international" || searchkey == "national" || searchkey == "regional")
                {
                    conditionQry += " AND (LOWER(COURIERTYPE) = ?)";
                    type = "couriertype";
                }
                else if (searchkey == "active" || searchkey == "inactive")
                {
                    conditionQry += " AND (LOWER(status) = ?)";
                    type = "status";
                }
                else
                {
                    conditionQry += " AND (LOWER(COURIERNAME) LIKE  '%'||?||'%' OR LOWER(MANAGER) LIKE  '%'||?||'%'  OR LOWER(city) LIKE  '%'||?||'%')";
                }
            }
            string sql = "SELECT * FROM COURIER_COMPANY WHERE ENTITYCODE=?";
            sql += conditionQry;
            string CourierCntQry = "SELECT COURIERID,COUNT(COURIERID) COURIERCNT FROM COURIER_SENTITEMS WHERE ENTITYCODE=? GROUP BY COURIERID";
            string CourierInQry = "SELECT COURIERID,COUNT(COURIERID) COURIERIN FROM COURIER_RECIEVSENTITEMS WHERE ENTITYCODE=? GROUP BY COURIERID";
            sql = "SELECT a.*,CASE WHEN b.COURIERCNT IS NULL THEN 0 ELSE b.COURIERCNT END COURIERCNT ,CASE WHEN c.COURIERIN IS NULL THEN 0 ELSE c.COURIERIN END COURIERIN FROM (" + sql + ") a LEFT OUTER JOIN (" + CourierCntQry + ") b ON (a.COURIERID=b.COURIERID)";
            sql += "LEFT OUTER JOIN (" + CourierInQry + ") c ON (a.COURIERID=c.COURIERID)";
            sql += " ORDER BY LOWER(a.COURIERNAME)";
            cmd = new OleDbCommand(sql, conn);
            oda = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            cmd.Parameters.AddWithValue("ENTITYCODE", courier.ENTITYCODE);
            if (searchkey.Length > 2)
            {
                if (type.Equals("number"))
                {
                    cmd.Parameters.AddWithValue("searchkey", searchkey);
                    cmd.Parameters.AddWithValue("searchkey", searchkey);
                }
                else if (type.Equals("couriertype"))
                {
                    cmd.Parameters.AddWithValue("searchkey", searchkey);
                }
                else if (type.Equals("status"))
                {
                    cmd.Parameters.AddWithValue("searchkey", searchkey);
                }
                else
                {
                    cmd.Parameters.AddWithValue("searchkey", searchkey);
                    cmd.Parameters.AddWithValue("searchkey", searchkey);
                    cmd.Parameters.AddWithValue("searchkey", searchkey);
                }
            }
            cmd.Parameters.AddWithValue("ENTITYCODE", courier.ENTITYCODE);
            cmd.Parameters.AddWithValue("ENTITYCODE", courier.ENTITYCODE);
            oda.Fill(dt);
            cmd.Dispose();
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
            if (cmd != null) cmd.Dispose();
            if (oda != null) oda.Dispose();
        }
        return dt;
    }

    public int ActiveCourierCompanyDAL(courier_company courier)
    {
        OleDbCommand cmd = null;
        int i = 0;
        try
        {
            string sql = "UPDATE COURIER_COMPANY SET STATUS=?,EN_DIS_REM=?,EN_DIS_BY=?,EN_DIS_DATE=SYSDATE WHERE COURIERID=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("STATUS", courier.STATUS);
            cmd.Parameters.AddWithValue("EN_DIS_REM", courier.EN_DIS_REM);
            cmd.Parameters.AddWithValue("EN_DIS_BY", courier.EN_DIS_BY);
            cmd.Parameters.AddWithValue("COURIERID", courier.COURIERID);
            conn.Open();
            i = cmd.ExecuteNonQuery();
            cmd.Dispose();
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
            if (cmd != null) cmd.Dispose();
        }
        return i;
    }
    #endregion

}
