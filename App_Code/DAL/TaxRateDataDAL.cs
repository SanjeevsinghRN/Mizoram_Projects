using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;

/// <summary>
/// Summary description for TaxRateDataDAL
/// </summary>
public class TaxRateDataDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public TaxRateDataDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public void TaxRate(double tax, double vat, double CstTax)
    {
   
        OleDbCommand cmd = null;
        string query = "";
       
        try
        {
            string sql = "SELECT * FROM MASTERTAXRATE";
            cmd = new OleDbCommand(sql, conn);          
            conn.Open();
            OleDbDataReader odr = cmd.ExecuteReader();
            if (odr.Read())
            {
                query = "UPDATE MASTERTAXRATE SET ST=?,VAT=?,CST=?";
            }
            else
            {
                query = "insert into MASTERTAXRATE(ST,VAT,CST) values(?,?,?)";
            }
            cmd = new OleDbCommand(query, conn);
            cmd.Parameters.AddWithValue("vST", tax);
            cmd.Parameters.AddWithValue("vVAT", vat);
            cmd.Parameters.AddWithValue("vCST", CstTax);
            cmd.ExecuteNonQuery();            
            odr.Close();
           
        }
        catch(Exception ex)
        {
            throw(ex);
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

    public string[] CreateTaxRate()
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = null;       
        string[] TaxRate= new string[3] ;
        try
        {
            dt = new DataTable();
            string selectQry = "select * from MASTERTAXRATE";
            cmd = new OleDbCommand(selectQry, conn);
            da = new OleDbDataAdapter(cmd);
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                TaxRate[0] = dt.Rows[0]["ST"].ToString();
                TaxRate[1] = dt.Rows[0]["VAT"].ToString();
                TaxRate[2] = dt.Rows[0]["CST"].ToString();
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (da != null) { da.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return TaxRate;
    }
    #endregion

}
