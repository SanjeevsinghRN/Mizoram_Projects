using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Collections;
using System.Data.OleDb;

public class UploadLogoStyleDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public UploadLogoStyleDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public DataTable FillEntityLogoLocation()
    {
        DataTable globalDataTable = new DataTable();
        int count = 0;
        OleDbDataAdapter adpt = null;
        try
        {
            string aff_query = " SELECT a.entityname,a.entitycode,b.LOGO,a.entitytype,b.STYLESHEET,b.INNERBAN FROM HSENTITY_VIEW a LEFT OUTER JOIN ENTITY_LOGO b ON a.ENTITYCODE=b.ENTITYCODE order by entityname";
            adpt = new OleDbDataAdapter(aff_query, conn);
            adpt.Fill(globalDataTable);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (adpt !=null)
            {
                adpt.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return globalDataTable;
    }

    public void BTNUpdate(Entity_LogoBO ObjLogoBO, string logoloc,Int64 StyleLan,Int64 InnerBanLan)
    {
        OleDbCommand Cmd = null;
        string sql = "";
        try
        {
            if ((logoloc.Length > 3) ||StyleLan > 3||InnerBanLan > 3)
            {
                sql = "UPDATE ENTITY_LOGO SET LOGO=?,STYLESHEET=?,INNERBAN=? WHERE ENTITYCODE=? AND ENTITYTYPE=?";
            }
            else
            {
                sql = "INSERT INTO ENTITY_LOGO(LOGO,STYLESHEET,INNERBAN,ENTITYCODE,ENTITYTYPE) VALUES(?,?,?,?,?)";
            }


                Cmd = new OleDbCommand(sql, conn);
                Cmd.Parameters.AddWithValue("@LOGO_VAR",ObjLogoBO.Logo);
                Cmd.Parameters.AddWithValue("@STYLESHEET_var",ObjLogoBO.StylesSheet);
                Cmd.Parameters.AddWithValue("@INNERBAN_var",ObjLogoBO.Innerban);
                Cmd.Parameters.AddWithValue("@ENTITYCODE_VAR",ObjLogoBO.EntityCode);
                Cmd.Parameters.AddWithValue("@ENTITYTYPE_VAR",ObjLogoBO.EntityType);
                conn.Open();
                Cmd.ExecuteNonQuery();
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
            if (Cmd != null)
            {
                Cmd.Dispose();
            }
        }
    }

    public ArrayList GetEntityLogoAndStyle(string entitycode)
    {
        DataTable dt = new DataTable();
        ArrayList alist = new ArrayList();
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        
        try
        {
            string sql = "SELECT * FROM ENTITY_LOGO where entitycode=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                alist.Add(dt.Rows[0][1].ToString());
                alist.Add(dt.Rows[0][3].ToString());
                alist.Add(dt.Rows[0][4].ToString());
            }
            else
            {
                alist.Add("");
                alist.Add("");
                alist.Add("");
               
            }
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
            if (dt != null)
            {
                dt.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return alist; 
    }
    #endregion
}
