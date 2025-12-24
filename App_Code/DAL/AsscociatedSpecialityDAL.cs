using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;


/// <summary>
/// Summary description for AsscociatedSpecialityDAL
/// </summary>
public class AsscociatedSpecialityDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public AsscociatedSpecialityDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    public string UpdateSpeciality(string NewAff, string IsData, string[] EntityCode)
    {
        OleDbCommand affcmd = null;
        string query = "";
        string state = "";
        try
        {
            if (NewAff.Length > 3)
            {
                switch (IsData)
                {
                    case "Y":
                        query = "UPDATE AFF_PROV_SPECIALITY set SPECIALITY=? where ENTITYTYPE=? AND ENTITYCODE=? ";
                        break;
                    case "N":
                        query = "INSERT INTO AFF_PROV_SPECIALITY(SPECIALITY,ENTITYTYPE,ENTITYCODE) VALUES(?,?,?)";
                        break;
                }
            }
            else
            {
                query = "DELETE FROM AFF_PROV_SPECIALITY WHERE ENTITYTYPE=? AND ENTITYCODE=? ";
            }
            affcmd = new OleDbCommand(query, conn);
            if (NewAff.Length > 3)
            {
                affcmd.Parameters.AddWithValue("@vSPECIALITY", NewAff);
            }
            affcmd.Parameters.AddWithValue("@vENTITYTYPE", EntityCode[0]);
            affcmd.Parameters.AddWithValue("@vENTITYCODE", EntityCode[1]);
            conn.Open();
            affcmd.ExecuteNonQuery();
            if (NewAff.Length > 3)
            {
                state = "Y";
            }
            else
            {
                state = "N";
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
            if (affcmd != null)
            {
                affcmd.Dispose();
            }
        }
        return state;
    }

    public DataTable GetAllAffSpeciality()
    {
        DataTable spDt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter Adt = null;
        try
        {
            string query = "SELECT * FROM AFF_PROV_SPECIALITY";
            cmd = new OleDbCommand(query, conn);
            Adt = new OleDbDataAdapter(cmd);
            spDt = new DataTable();
            Adt.Fill(spDt);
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
            if (Adt != null)
            {
                Adt.Dispose();
            }
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
        }
        return spDt;
    }

    public DataTable FillProvSpeciality(string speciality)
    {
        DataTable globalDataTable = null;
        OleDbDataAdapter Adpt = null;
        string Affquery = "";
        try
        {
            Affquery = "SELECT * FROM MEDICALSPECIALITY WHERE SPECIALITYNAME IN('" + speciality + "')";
            Adpt = new OleDbDataAdapter(Affquery, conn);
            globalDataTable = new DataTable();
            Adpt.Fill(globalDataTable);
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
            if(Adpt !=null)
            {
                Adpt.Dispose();
            }
        }
        return globalDataTable;
    }

    public DataTable FIllRemSpeciality(string speciality)
    {
        DataTable dt = new DataTable();
        string Affquery = "";
        OleDbDataAdapter Adpt = null;
        try
        {
            Affquery = "SELECT * FROM MEDICALSPECIALITY EXCEPT SELECT * FROM MEDICALSPECIALITY WHERE SPECIALITYNAME IN('" + speciality + "')";

            Adpt = new OleDbDataAdapter(Affquery, conn);
            dt = new DataTable();
            Adpt.Fill(dt);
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
            if (Adpt != null)
            {
                Adpt.Dispose();
            }
        }
        return dt;
    }

    public string GetSpeciality(string[] EntityCode)
    {
        string speciality = "";
        OleDbCommand cmd = null;
        DataTable dt = null;
        string Affquery = "";

        try
        {
            Affquery = "SELECT * FROM  AFF_PROV_SPECIALITY WHERE ENTITYCODE='" + EntityCode[1].Trim() + "' AND ENTITYTYPE='" + EntityCode[0].Trim() + "'";
            cmd = new OleDbCommand(Affquery, conn);
            conn.Open();
            OleDbDataReader odr = cmd.ExecuteReader();
            if (odr.Read())
            {
                speciality = odr["speciality"].ToString().Trim();
            }
            conn.Close();
            if (speciality.Contains("|"))
            {
                speciality = speciality.Replace("|", "','");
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
            if (cmd != null)
            {
                cmd.Dispose();
            }
        }
        return speciality;
    }

    public DataTable GetAssocSpeciality(string entitycode, string Spec)
    {
        DataTable spDt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter Adt = null;
        try
        {
            string assocSpec = Spec.Replace("|", "','");
            string query = "SELECT * FROM MEDICALSPECIALITY WHERE specialityname IN('" + assocSpec.Trim() + "') order by specialityname";
            cmd = new OleDbCommand(query, conn);
            Adt = new OleDbDataAdapter(cmd);
            spDt = new DataTable();
            Adt.Fill(spDt);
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
            if (Adt != null)
            {
                Adt.Dispose();
            }
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
        }
        return spDt;
    }
    #endregion

}
