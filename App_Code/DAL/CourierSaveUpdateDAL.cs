using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;
using System.Collections;
using System.Globalization;

/// <summary>
/// Summary description for CouriersaveupdateDAl
/// </summary>
public class CourierSaveUpdateDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
    //OleDbCommand cmd = null;
    //OleDbDataAdapter oda = null;
    //DataTable dt = null;
    #endregion

    #region CONSTRUCTOR
    public CourierSaveUpdateDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHOD
    public void Save_CourierData(courier_sentitems couriersent, courier_stausmanage courierstatus, string type)
    {
        OleDbCommand cmd = null;

        try
        {
            cmd = conn.CreateCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "COURIER_SAVEUPDATE";
            if (type == "SAVE")
            {
                cmd.Parameters.AddWithValue("@vflag", "INSERT");
            }
            else
            {
                cmd.Parameters.AddWithValue("@vflag", "UPDATE");
            }
            OleDbParameter conid = new OleDbParameter("@v_CONSIGNMENTID", OleDbType.VarChar);
            conid.Direction = ParameterDirection.InputOutput;
            conid.Size = 100;
            cmd.Parameters.Add(conid);
            conid.Value = couriersent.CONSIGNMENTID;

            cmd.Parameters.AddWithValue("@v_COURIERID ", couriersent.COURIERID);
            cmd.Parameters.AddWithValue("@v_CONSIGNMENTNO ", couriersent.CONSIGNMENTNO);
            cmd.Parameters.AddWithValue("@v_RECIPIENT", couriersent.RECIPIENT);
            cmd.Parameters.AddWithValue("@v_MOBILE", couriersent.MOBILE);
            cmd.Parameters.AddWithValue("@v_EMAIL", couriersent.EMAIL);
            cmd.Parameters.AddWithValue("@v_ADDRESS", couriersent.ADDRESS);
            cmd.Parameters.AddWithValue("@v_CITY", couriersent.CITY);
            cmd.Parameters.AddWithValue("@v_PINCODE", couriersent.PINCODE);
            cmd.Parameters.AddWithValue("@v_DISPATCHDATE", couriersent.DISPATCHDATE);
            cmd.Parameters.AddWithValue("@v_COURIERCOST", couriersent.COURIERCOST);
            cmd.Parameters.AddWithValue("@v_REMARKS", couriersent.REMARKS);
            cmd.Parameters.AddWithValue("@v_COURIERCONTENT", couriersent.COURIERCONTENT);
            cmd.Parameters.AddWithValue("@v_UPLOADFILE", couriersent.UPLOADFILE);
            cmd.Parameters.AddWithValue("@v_STATUS", couriersent.STATUS);
            cmd.Parameters.AddWithValue("@v_ENTRYBY", couriersent.ENTRYBY);
            cmd.Parameters.AddWithValue("@v_ENTITYCODE", couriersent.ENTITYCODE);
            cmd.Parameters.AddWithValue("@V_SERV_STATION", courierstatus.SERV_STATION);
            cmd.Parameters.AddWithValue("@v_consignmentno1", couriersent.CONSIGNMENTNO1);
            conn.Open();
            cmd.ExecuteNonQuery();
            couriersent.CONID = conid.Value.ToString();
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
    }

    public void Save_CourierReceiveData(CourierReceive courierbo, string type)
    {
        OleDbCommand cmd = null;
        try
        {
            cmd = conn.CreateCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "COURIER_RECIEVESAVEUPDATE";

            if (type == "SAVE")
            {
                cmd.Parameters.AddWithValue("@vflag", "INSERT");
            }
            else
            {
                cmd.Parameters.AddWithValue("@vflag", "UPDATE");
            }
            OleDbParameter conid = new OleDbParameter("@v_CONSIGNMENTID", OleDbType.VarChar);
            conid.Direction = ParameterDirection.InputOutput;
            conid.Size = 100;
            cmd.Parameters.Add(conid);
            conid.Value = courierbo.CONSIGNMENTID;

            cmd.Parameters.AddWithValue("@v_COURIERID ", courierbo.COURIERID);
            cmd.Parameters.AddWithValue("@v_CONSIGNMENTNO ", courierbo.CONSIGNMENTNO);
            cmd.Parameters.AddWithValue("@v_SENDER ", courierbo.SENDER);
            cmd.Parameters.AddWithValue("@v_MOBILE", courierbo.MOBILE);
            cmd.Parameters.AddWithValue("@v_EMAIL", courierbo.EMAIL);
            cmd.Parameters.AddWithValue("@v_ADDRESS", courierbo.ADDRESS);
            cmd.Parameters.AddWithValue("@v_CITY", courierbo.CITY);
            cmd.Parameters.AddWithValue("@v_PINCODE", courierbo.PINCODE);
            cmd.Parameters.AddWithValue("@v_SENDDATE", courierbo.SENDDATE);
            cmd.Parameters.AddWithValue("@v_RECIEVEBY ", courierbo.RECEIVER);
            cmd.Parameters.AddWithValue("@v_RECIEVRDATE", courierbo.RECEIVEDATE);
            cmd.Parameters.AddWithValue("@v_REMARKS", courierbo.REMARKS);
            cmd.Parameters.AddWithValue("@v_COURIERCONTENT", courierbo.COURIERCONTENT);
            cmd.Parameters.AddWithValue("@v_UPLOADFILE", courierbo.UPLOADFILE);
            cmd.Parameters.AddWithValue("@v_STATUS", courierbo.STATUS);
            cmd.Parameters.AddWithValue("@v_ENTRYBY", courierbo.ENTRYBY);
            cmd.Parameters.AddWithValue("@v_ENTITYCODE", courierbo.ENTITYCODE);
            cmd.Parameters.AddWithValue("@V_SERV_STATION", courierbo.SERV_STATION);
            cmd.Parameters.AddWithValue("@v_consignmentno1", courierbo.CONSIGNMENTNO1);
            conn.Open();
            int i = cmd.ExecuteNonQuery();
            courierbo.CONID = conid.Value.ToString();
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
    }

    public int FechCourierData(courier_sentitems couriersent)
    {
        int count = 0;
        OleDbCommand cmd = null;
        DataTable dt = null;
        OleDbDataAdapter oda = null;
        string sql = "";
        try
        {
            sql = "SELECT a.*,TO_CHAR(DISPATCHDATE,'DD/MM/YYYY') DISPATCHDATE1,TO_CHAR(DISPATCHDATE,'HH') HOUR,TO_CHAR(DISPATCHDATE,'MI') MINUTE,TO_CHAR(DISPATCHDATE,'AM') AMPM,b.COURIERNAME FROM COURIER_SENTITEMS a,COURIER_COMPANY b WHERE a.COURIERID=b.COURIERID AND CONSIGNMENTID=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("CONSIGNMENTID", couriersent.CONSIGNMENTID);
            dt = new DataTable();
            oda = new OleDbDataAdapter(cmd);
            oda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                DataRow drow = dt.Rows[0];
                couriersent.COURIERID = Convert.ToString(drow["courierid"]);
                couriersent.CONSIGNMENTNO = Convert.ToString(drow["consignmentno"]);
                couriersent.RECIPIENT = Convert.ToString(drow["recipient"]);
                couriersent.MOBILE = Convert.ToString(drow["mobile"]);
                couriersent.EMAIL = Convert.ToString(drow["email"]);
                couriersent.ADDRESS = Convert.ToString(drow["address"]);
                couriersent.CITY = Convert.ToString(drow["city"]);
                couriersent.PINCODE = Convert.ToString(drow["pincode"]);
                couriersent.COURIERCOST = Convert.ToString(drow["couriercost"]);
                couriersent.DISPATCHDATE = Convert.ToString(drow["dispatchdate1"]) + "," + Convert.ToString(drow["HOUR"]) + "," + Convert.ToString(drow["MINUTE"]) + "," + Convert.ToString(drow["ampm"]);
                couriersent.COURIERCONTENT = Convert.ToString(drow["couriercontent"]);
                couriersent.REMARKS = Convert.ToString(drow["remarks"]);
                couriersent.UPLOADFILE = Convert.ToString(drow["UPLOADFILE"]);
                count = 1;
            }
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
        return count;

    }

    public int FechReceiveCourierData(CourierReceive courierbo)
    {
        int count = 0;
        OleDbCommand cmd = null;
        DataTable dt = null;
        OleDbDataAdapter oda = null;
        string sql = "";
        try
        {
            sql = "SELECT a.*,TO_CHAR(SENDDATE,'DD/MM/YYYY') SENDDATE1,TO_CHAR(SENDDATE,'HH') HOUR,TO_CHAR(SENDDATE,'MI') MINUTE,TO_CHAR(SENDDATE,'AM') AMPM,TO_CHAR(RECIEVRDATE,'DD/MM/YYYY') RECIEVRDATE1,TO_CHAR(RECIEVRDATE,'HH') HOUR1,TO_CHAR(RECIEVRDATE,'MI') MINUTE1,TO_CHAR(RECIEVRDATE,'AM') AMPM1,b.COURIERNAME FROM COURIER_RECIEVSENTITEMS a,COURIER_COMPANY b WHERE a.COURIERID=b.COURIERID AND CONSIGNMENTID=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("CONSIGNMENTID", courierbo.CONSIGNMENTID);
            dt = new DataTable();
            oda = new OleDbDataAdapter(cmd);
            oda.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                DataRow drow = dt.Rows[0];
                courierbo.COURIERID = Convert.ToString(drow["courierid"]);
                courierbo.CONSIGNMENTNO = Convert.ToString(drow["consignmentno"]);
                courierbo.SENDER = Convert.ToString(drow["SENDER"]);
                courierbo.MOBILE = Convert.ToString(drow["smobile"]);
                courierbo.EMAIL = Convert.ToString(drow["semail"]);
                courierbo.ADDRESS = Convert.ToString(drow["saddress"]);
                courierbo.CITY = Convert.ToString(drow["scity"]);
                courierbo.PINCODE = Convert.ToString(drow["spincode"]);
                courierbo.RECEIVER = Convert.ToString(drow["RECIVEBY"]);
                courierbo.RECEIVEDATE = Convert.ToString(drow["RECIEVRDATE1"]) + "," + Convert.ToString(drow["HOUR1"]) + "," + Convert.ToString(drow["MINUTE1"]) + "," + Convert.ToString(drow["ampm1"]);
                courierbo.SENDDATE = Convert.ToString(drow["SENDDATE1"]) + "," + Convert.ToString(drow["HOUR"]) + "," + Convert.ToString(drow["MINUTE"]) + "," + Convert.ToString(drow["ampm"]);
                courierbo.COURIERCONTENT = Convert.ToString(drow["couriercontent"]);
                courierbo.REMARKS = Convert.ToString(drow["remarks"]);
                courierbo.UPLOADFILE = Convert.ToString(drow["UPLOADFILE"]);
                count = 1;
            }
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
        return count;
    }

    public DataTable FillUserGridViewDAL(courier_sentitems courier, string str)
    {
        OleDbCommand cmd = null;
        DataTable dt = null;
        OleDbDataAdapter oda = null;
        string searchkey = str;
        string conditionQry = "";
        string type = "string";
        string sql = "";
        try
        {
            if (searchkey.Length > 2)
            {
                long mob;
                DateTime outdate;
                CultureInfo cul = new CultureInfo("ru-RU");
                if (DateTime.TryParse(searchkey, cul, DateTimeStyles.None, out outdate))
                {
                    conditionQry += " AND (TO_CHAR(b.DISPATCHDATE,'dd/MM/yyyy')=? OR TO_CHAR(b.STATUSDT,'dd/MM/yyyy')=?) ";
                    searchkey = outdate.ToString("dd/MM/yyyy");
                    type = "date";
                }
                else if (Int64.TryParse(searchkey, out mob))
                {
                    conditionQry += " AND ( b.MOBILE LIKE '%'||?||'%' OR (b.CONSIGNMENTNO LIKE '%'||?||'%'))";
                    type = "number";
                }
                else
                {
                    conditionQry += " AND (LOWER( b.RECIPIENT ) LIKE  '%'||?||'%' OR LOWER(b.COURIERCONTENT) LIKE  '%'||?||'%' OR LOWER(a.COURIERNAME) LIKE  '%'||?||'%' OR  LOWER(b.CONSIGNMENTNO) LIKE '%'||?||'%' OR  LOWER(b.STATUS) LIKE '%'||?||'%')";
                }
            }
            if (courier.COURIERID != null)
            {
                sql = "SELECT b.*,TO_CHAR(b.STATUSDT,'dd/MM/yyyy HH:MI:SS AM')STATUSDT1,TO_CHAR(b.DISPATCHDATE,'dd/MM/yyyy HH:MI AM')DISPATCHDATE1,a.couriername FROM COURIER_COMPANY a,COURIER_SENTITEMS b WHERE b.courierid=a.courierid and a.entitycode=? and a.courierid=?";
            }
            else
            {
                sql = "SELECT b.*,TO_CHAR(b.STATUSDT,'dd/MM/yyyy HH:MI:SS AM')STATUSDT1,TO_CHAR(b.DISPATCHDATE,'dd/MM/yyyy HH:MI AM')DISPATCHDATE1,a.couriername FROM COURIER_COMPANY a,COURIER_SENTITEMS b WHERE b.courierid=a.courierid and a.entitycode=?";
            }
            sql += conditionQry;
            sql += " ORDER BY b.STATUSDT desc";
            cmd = new OleDbCommand(sql, conn);
            oda = new OleDbDataAdapter(cmd);
            cmd.Parameters.AddWithValue("entitycode", courier.ENTITYCODE);
            if (courier.COURIERID != null)
            {
                cmd.Parameters.AddWithValue("courierid", courier.COURIERID);
            }
            if (searchkey.Length > 2)
            {
                if (type.Equals("date"))
                {
                    cmd.Parameters.AddWithValue("searchkey", searchkey);
                    cmd.Parameters.AddWithValue("searchkey", searchkey);
                }
                else if (type.Equals("number"))
                {
                    cmd.Parameters.AddWithValue("searchkey", searchkey);
                    cmd.Parameters.AddWithValue("searchkey", searchkey);
                }
                else
                {
                    cmd.Parameters.AddWithValue("searchkey", searchkey);
                    cmd.Parameters.AddWithValue("searchkey", searchkey);
                    cmd.Parameters.AddWithValue("searchkey", searchkey);
                    cmd.Parameters.AddWithValue("searchkey", searchkey);
                    cmd.Parameters.AddWithValue("searchkey", searchkey);
                }
            }
            dt = new DataTable();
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

    public DataTable FillRecieveuserGridViewDAL(CourierReceive courier, string str)
    {
        OleDbCommand cmd = null;
        DataTable dt = null;
        OleDbDataAdapter oda = null;
        string searchkey = str;
        string conditionQry = "";
        string type = "string";
        string sql = "";
        try
        {
            if (searchkey.Length > 2)
            {
                long mob;
                DateTime outdate;
                CultureInfo cul = new CultureInfo("ru-RU");
                if (DateTime.TryParse(searchkey, cul, DateTimeStyles.None, out outdate))
                {
                    conditionQry += " AND (TO_CHAR(b.SENDDATE,'dd/MM/yyyy')=? OR TO_CHAR(b.STATUSDT,'dd/MM/yyyy')=?) ";
                    searchkey = outdate.ToString("dd/MM/yyyy");
                    type = "date";
                }
                else if (Int64.TryParse(searchkey, out mob))
                {
                    conditionQry += " AND ( b.SMOBILE LIKE '%'||?||'%' OR (b.CONSIGNMENTNO LIKE '%'||?||'%'))";
                    type = "number";
                }
                else
                {
                    conditionQry += " AND (LOWER( b.SENDER ) LIKE  '%'||?||'%' OR LOWER(b.COURIERCONTENT) LIKE  '%'||?||'%' OR LOWER(a.COURIERNAME) LIKE  '%'||?||'%' OR  LOWER(b.CONSIGNMENTNO) LIKE '%'||?||'%' OR  LOWER(b.STATUS) LIKE '%'||?||'%')";
                }
            }
            if (courier.COURIERID != null)
            {
                sql = "SELECT b.*,TO_CHAR(b.RECIEVRDATE,'dd/MM/yyyy HH:MI:SS AM')RECIVEDT1,TO_CHAR(b.SENDDATE,'dd/MM/yyyy HH:MI AM')SENDDATE1,a.couriername FROM COURIER_COMPANY a,COURIER_RECIEVSENTITEMS b WHERE b.courierid=a.courierid and a.entitycode=? and a.courierid=?";
            }
            else
            {
                sql = "SELECT b.*,TO_CHAR(b.RECIEVRDATE,'dd/MM/yyyy HH:MI:SS AM')RECIVEDT1,TO_CHAR(b.SENDDATE,'dd/MM/yyyy HH:MI AM')SENDDATE1,a.couriername FROM COURIER_COMPANY a,COURIER_RECIEVSENTITEMS b WHERE b.courierid=a.courierid and a.entitycode=?";
            }
            sql += conditionQry;
            sql += " ORDER BY b.RECIEVRDATE desc";
            cmd = new OleDbCommand(sql, conn);
            oda = new OleDbDataAdapter(cmd);
            cmd.Parameters.AddWithValue("entitycode", courier.ENTITYCODE);
            if (courier.COURIERID != null)
            {
                cmd.Parameters.AddWithValue("courierid", courier.COURIERID);
            }
            if (searchkey.Length > 2)
            {
                if (type.Equals("date"))
                {
                    cmd.Parameters.AddWithValue("searchkey", searchkey);
                    cmd.Parameters.AddWithValue("searchkey", searchkey);
                }
                else if (type.Equals("number"))
                {
                    cmd.Parameters.AddWithValue("searchkey", searchkey);
                    cmd.Parameters.AddWithValue("searchkey", searchkey);
                }
                else
                {
                    cmd.Parameters.AddWithValue("searchkey", searchkey);
                    cmd.Parameters.AddWithValue("searchkey", searchkey);
                    cmd.Parameters.AddWithValue("searchkey", searchkey);
                    cmd.Parameters.AddWithValue("searchkey", searchkey);
                    cmd.Parameters.AddWithValue("searchkey", searchkey);
                }
            }
            dt = new DataTable();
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

    public DataTable ConsigmentFillGridViewDAL(courier_stausmanage courier)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter oda = null;
        DataTable dt = null;
        try
        {
            string sql = "select a.*,TO_CHAR(a.entryon,'dd/MM/yyyy HH:MI:SS AM')entryon1,TO_CHAR(a.courierdate,'dd/MM/yyyy HH:MI:SS AM')courierdate2 from  courier_statusmanage a  where consignmentno=? and courierid=? and entitycode=? order by a.courierdate desc ";
            cmd = new OleDbCommand(sql, conn);
            oda = new OleDbDataAdapter(cmd);
            cmd.Parameters.AddWithValue("consignmentno", courier.CONSIGNMENTNO);
            cmd.Parameters.AddWithValue("courierid", courier.COURIERID);
            cmd.Parameters.AddWithValue("entitycode", courier.ENTITYCODE);
            dt = new DataTable();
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

    //public DataTable RecieveConsigmentFillGridViewDAL(CourierReceive courier)
    //{
    //    OleDbCommand cmd = null;
    //    OleDbDataAdapter oda = null;
    //    DataTable dt = null;
    //    try
    //    {
    //        string sql = "select a.*,TO_CHAR(a.entryon,'dd/MM/yyyy HH:MI:SS AM')entryon1,TO_CHAR(a.RECEIVEDATE,'dd/MM/yyyy HH:MI:SS AM')recievedate2 from  COURIER_RECEIVSTATUSMANAGE a  where consignmentno=? and courierid=? and entitycode=? ORDER BY a.RECEIVEDATE DESC ";
    //        cmd = new OleDbCommand(sql, conn);
    //        oda = new OleDbDataAdapter(cmd);
    //        cmd.Parameters.AddWithValue("consignmentno", courier.CONSIGNMENTNO);
    //        cmd.Parameters.AddWithValue("courierid", courier.COURIERID);
    //        cmd.Parameters.AddWithValue("entitycode", courier.ENTITYCODE);
    //        dt = new DataTable();
    //        oda.Fill(dt);
    //        cmd.Dispose();
    //   }
    //    catch (Exception ex)
    //    {
    //        throw ex;
    //    }
    //    finally
    //    {
    //        if (conn.State != ConnectionState.Closed)
    //        {
    //            conn.Close();
    //        }
    //        if (oda != null)
    //        {
    //            oda.Dispose();
    //        }
    //    }
    //    return dt;

    //}
    #endregion
}
