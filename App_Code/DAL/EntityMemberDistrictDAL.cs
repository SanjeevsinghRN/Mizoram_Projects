using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;
using System.Web;

public class EntityMemberDistrictDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public EntityMemberDistrictDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public DataTable GetPayerDistrict(string entitycode)
    {
        DataTable dt =null;
        OleDbDataAdapter da =null;
        OleDbCommand cmd = null;
        try
        {
            string selectQry = "SELECT DISTRICT FROM ENTITY_DISTRICT WHERE entitycode=?";
            cmd = new OleDbCommand(selectQry, conn);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            da= new OleDbDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);
            
        }
        catch (Exception ex)
        {
            throw (ex);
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

    public DataTable  GetEntityDistrict(string entitycode)
    {
        DataTable Gdt = null;
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        DataTable DistDt=null;
        try
        {
            //Gdt = new DataTable();
            //string query_main = " SELECT DISTRICT, DISTRICT_CODE FROM ENTITY_DISTRICT WHERE entitycode=?";
            //cmd = new OleDbCommand(query_main, conn);
            //cmd.Parameters.AddWithValue("@entitycode", entitycode);
            //adpt = new OleDbDataAdapter(cmd);
            //adpt.Fill(Gdt);
            //DistDt = Gdt.Clone();
            //string[] Districts = null;
            //string[] District_Code = null;
            //if (Gdt.Rows.Count > 0)
            //{
            //    DataRow Grow = Gdt.Rows[0];
            //    Districts = Grow["DISTRICT"].ToString().Split('|');
            //    District_Code = Grow["DISTRICT_CODE"].ToString().Split('|');
            //    //Array.Sort((Array)Districts);

            //    for (int i = 0; i < Districts.Length; i++)
            //    {
            //        Grow = DistDt.NewRow();
            //        Grow["DISTRICT"] = Districts[i];
            //        Grow["DISTRICT_CODE"] = District_Code[i];
            //        DistDt.Rows.Add(Grow);
            //    }
            //}

            DistDt = new DataTable();
            string query_main = " SELECT DIST_NAME DISTRICT, DISTRICT_CODE FROM DISTRICT order by DIST_NAME";
            cmd = new OleDbCommand(query_main, conn);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(DistDt);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (Gdt != null) Gdt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return DistDt;
    }

    public DataTable FillDistrict(string userRole)
    {
        DataTable globalDataTable = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable DistDt=null;
        try
        {
            string query_main = "";
            string entitycode = "";
            if (userRole.Contains("HS Power User") || userRole.Contains("Super"))
            {
                query_main = " SELECT a.ENTITYCODE,b.entityname,a.DISTRICT FROM ENTITY_DISTRICT a,HSENTITY_VIEW b WHERE a.entitycode=b.entitycode ORDER BY b.entityname ";
            }
            else if (userRole.Contains("Hospital Power User") || userRole.Contains("Admin") || userRole.Equals("Master Viewer"))
            {
                entitycode = HttpContext.Current.Session["entitycode"].ToString();
                query_main = " SELECT a.ENTITYCODE,b.entityname,a.DISTRICT FROM ENTITY_DISTRICT a,HSENTITY_VIEW b WHERE a.entitycode=b.entitycode and a.entitycode=? ORDER BY b.entityname ";
            }

            cmd = new OleDbCommand(query_main, conn);
            adpt = new OleDbDataAdapter(cmd);
            if (entitycode.Length > 2)
            {
                cmd.Parameters.AddWithValue("@ENTITYCODE", entitycode);
            }
            globalDataTable = new DataTable();
            adpt.Fill(globalDataTable);
            DistDt = globalDataTable.Clone();
            string[] Districts = null;
            DataRow grow = null;
            foreach (DataRow Grow in globalDataTable.Rows)
            {
                Districts = Grow[2].ToString().Split('|');
                Array.Sort((Array)Districts);
                for (int i = 0; i < Districts.Length; i++)
                {
                    grow = DistDt.NewRow();
                    grow["ENTITYCODE"] = Grow[0].ToString();
                    grow["entityname"] = Grow[1].ToString();
                    grow["DISTRICT"] = Districts[i];
                    DistDt.Rows.Add(grow);
                }
            }
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if(adpt!=null)adpt.Dispose();
            if (globalDataTable != null) globalDataTable.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return DistDt;
    }

    public void UpdateInsertEntityMemberDistrict(string district , string entitycode, bool flag)
    {
        OleDbCommand cmd = null;
        try
        {
            string Query = "";
            string message = "";
            string sql = "";
            if (flag)
            {
                sql = "UPDATE ENTITY_DISTRICT SET DISTRICT=DISTRICT +'|'+ ? WHERE ENTITYCODE=?";
            }
            else
            {
                sql = "INSERT INTO ENTITY_DISTRICT(DISTRICT,ENTITYCODE) VALUES(?,?)";
            }
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@district", district);
            cmd.Parameters.AddWithValue("@Entitycode", entitycode);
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

    public void DeleteEntityMemberDistrict(string district, string entitycode,string flag)
    {
        OleDbCommand cmd = null;
        try
        {
            string sql = "";
            if (flag == "Delete")
            {
                sql = "DELETE FROM ENTITY_DISTRICT WHERE ENTITYCODE=?";
            }
            else
            {
                sql = "UPDATE ENTITY_DISTRICT SET DISTRICT=? WHERE ENTITYCODE=?";
            }
            cmd = new OleDbCommand(sql, conn);
            if (flag == "Delete")
            {
                cmd.Parameters.AddWithValue("@entitycode", entitycode);
            }
            else
            {
                cmd.Parameters.AddWithValue("@district", district);
                cmd.Parameters.AddWithValue("@entitycode", entitycode);
               
            }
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

    public string GetCountryAffEntityCode(string entitycode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter ada = null;
        DataTable dt = null;
        string country = "";
        try
        {
            string sql = "select COUNTRY from LABSYNC_ENTITIES where ENTITYCODE=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            ada = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            ada.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                country = dt.Rows[0][0].ToString();
            }
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (dt != null) dt.Dispose();
            if (ada != null) ada.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return country;
    }

    public DataTable GetCountry(string entitycode)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter Da = null;
        DataTable Dt = null;
        string sql = "";
        try
        {
            Dt = new DataTable();
            sql = " select COUNTRY from LABSYNC_ENTITIES where ENTITYCODE=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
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


    public DataTable GetPayerLGDDistrict(string entitycode)
    {
        DataTable dt = null;
        OleDbDataAdapter da = null;
        OleDbCommand cmd = null;
        try
        {
            string selectQry = "SELECT [District_Name(In_English)] DISTRICT FROM LGD_DISTRICT_MASTER";
            cmd = new OleDbCommand(selectQry, conn);
            da = new OleDbDataAdapter(cmd);
            dt = new DataTable();
            da.Fill(dt);

        }
        catch (Exception ex)
        {
            throw (ex);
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

    public DataTable GetEntityLGDDistrict(string entitycode)
    {
        DataTable Gdt = null;
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        DataTable DistDt = null;
        try
        {
            DistDt = new DataTable();
            string query_main = " SELECT [District_Name(In_English)] DISTRICT, District_Code DISTRICT_CODE FROM LGD_DISTRICT_MASTER order by [District_Name(In_English)]";
            cmd = new OleDbCommand(query_main, conn);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(DistDt);
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (adpt != null) adpt.Dispose();
            if (Gdt != null) Gdt.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return DistDt;
    }
    #endregion
}
