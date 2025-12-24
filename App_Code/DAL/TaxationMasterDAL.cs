using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;

/// <summary>
/// Summary description for TaxationMasterDAL
/// </summary>
public class TaxationMasterDAL
{
    #region private fields
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region Constructor
	public TaxationMasterDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PublicMethods
    public void SaveTax(TaxationMasterBO TAXBO, string[] TxtTax)
    {
        OleDbCommand Cmd = null;
        try
        {
            Cmd = new OleDbCommand("Manage_Taxmaster", conn);
            Cmd.CommandType = CommandType.StoredProcedure;
            Cmd.Parameters.AddWithValue("@vCOUNTRY", TAXBO.COUNTRY);
            Cmd.Parameters.AddWithValue("@vFIN_YEAR", TAXBO.FIN_YEAR);
            
            if (IsDouble(TAXBO.SENIORAGE.ToString()))
            {
                Cmd.Parameters.AddWithValue("@vSENIORAGE", TAXBO.SENIORAGE);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vSENIORAGE", 0);
            }
            if (IsDouble(TAXBO.HIGH_SLAB.ToString()))
            {
                Cmd.Parameters.AddWithValue("@vHIGH_SLAB", TAXBO.HIGH_SLAB);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vHIGH_SLAB", 0);
            }
           
            Cmd.Parameters.AddWithValue("@vMALE_SLAB1", TAXBO.MALE_SLAB1);
            Cmd.Parameters.AddWithValue("@vMALE_SLAB2", TAXBO.MALE_SLAB2);
            Cmd.Parameters.AddWithValue("@vMALE_SLAB3", TAXBO.MALE_SLAB3);
            Cmd.Parameters.AddWithValue("@vMALE_SLAB4", TAXBO.MALE_SLAB4);
            Cmd.Parameters.AddWithValue("@vMALE_SLAB5", TAXBO.MALE_SLAB5);
            Cmd.Parameters.AddWithValue("@vMALE_SLAB6", TAXBO.MALE_SLAB6);
            Cmd.Parameters.AddWithValue("@vFEMALE_SLAB1", TAXBO.FEMALE_SLAB1);
            Cmd.Parameters.AddWithValue("@vFEMALE_SLAB2", TAXBO.FEMALE_SLAB2);
            Cmd.Parameters.AddWithValue("@vFEMALE_SLAB3", TAXBO.FEMALE_SLAB3);
            Cmd.Parameters.AddWithValue("@vFEMALE_SLAB4", TAXBO.FEMALE_SLAB4);
            Cmd.Parameters.AddWithValue("@vFEMALE_SLAB5", TAXBO.FEMALE_SLAB5);
            Cmd.Parameters.AddWithValue("@vFEMALE_SLAB6", TAXBO.FEMALE_SLAB6);
            Cmd.Parameters.AddWithValue("@vSENIOR_SLAB1", TAXBO.SENIOR_SLAB1);
            Cmd.Parameters.AddWithValue("@vSENIOR_SLAB2", TAXBO.SENIOR_SLAB2);
            Cmd.Parameters.AddWithValue("@vSENIOR_SLAB3", TAXBO.SENIOR_SLAB3);
            Cmd.Parameters.AddWithValue("@vSENIOR_SLAB4", TAXBO.SENIOR_SLAB4);
            Cmd.Parameters.AddWithValue("@vSENIOR_SLAB5", TAXBO.SENIOR_SLAB5);
            Cmd.Parameters.AddWithValue("@vSENIOR_SLAB6", TAXBO.SENIOR_SLAB6);
            for (int i = 0; i < TxtTax.Length; i++)
            {
                if (IsDouble(TxtTax[i].ToString()))
                {
                    Cmd.Parameters.AddWithValue("@vtax", TxtTax[i].ToString());
                }
                else
                {
                    Cmd.Parameters.AddWithValue("@vtax",0);
                }
            }
            Cmd.Parameters.AddWithValue("@vTAXDED_SEC1", TAXBO.TAXDED_SEC1);
            Cmd.Parameters.AddWithValue("@vTAXDED_SEC2", TAXBO.TAXDED_SEC2);
            Cmd.Parameters.AddWithValue("@vTAXDED_SEC3", TAXBO.TAXDED_SEC3);
            Cmd.Parameters.AddWithValue("@vTAXDED_SEC4", TAXBO.TAXDED_SEC4);
            Cmd.Parameters.AddWithValue("@vTAXDED_SEC5", TAXBO.TAXDED_SEC5);

            if (IsDouble(TAXBO.DEDLIMIT1.ToString()))
            {
                Cmd.Parameters.AddWithValue("@vTAXDED_SEC1", TAXBO.DEDLIMIT1);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vTAXDED_SEC1",0);            
            }

            if (IsDouble(TAXBO.DEDLIMIT2.ToString()))
            {
                Cmd.Parameters.AddWithValue("@vTAXDED_SEC2", TAXBO.DEDLIMIT2);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vTAXDED_SEC2",0);              
            }

            if (IsDouble(TAXBO.DEDLIMIT3.ToString()))
            {
                Cmd.Parameters.AddWithValue("@vTAXDED_SEC3", TAXBO.DEDLIMIT3);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vTAXDED_SEC3",0);
            }


            if (IsDouble(TAXBO.DEDLIMIT4.ToString()))
            {
                Cmd.Parameters.AddWithValue("@vTAXDED_SEC4", TAXBO.DEDLIMIT4);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vTAXDED_SEC4",0);
            }

            if (IsDouble(TAXBO.DEDLIMIT5.ToString()))
            {
                Cmd.Parameters.AddWithValue("@vTAXDED_SEC5", TAXBO.DEDLIMIT5);
            }
            else
            {
                Cmd.Parameters.AddWithValue("@vTAXDED_SEC5",0);
            }
           
          
            //Cmd.Parameters.AddWithValue("@vTAXDED_SEC3", TAXBO.DEDLIMIT3);
            //Cmd.Parameters.AddWithValue("@vTAXDED_SEC4", TAXBO.DEDLIMIT4);
            //Cmd.Parameters.AddWithValue("@vTAXDED_SEC5", TAXBO.DEDLIMIT5);

            Cmd.Parameters.AddWithValue("@vDESC1", TAXBO.DESC1);
            Cmd.Parameters.AddWithValue("@vDESC2", TAXBO.DESC2);
            Cmd.Parameters.AddWithValue("@vDESC3", TAXBO.DESC3);
            Cmd.Parameters.AddWithValue("@vDESC4", TAXBO.DESC4);
            Cmd.Parameters.AddWithValue("@vDESC5", TAXBO.DESC5);
            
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

    public bool IsDouble(String text)
    {
        double result;
        return (Double.TryParse(text, out result));
    }

    public DataTable FillTaxDate()
    {
       
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        try
        {
            string Qry = "select COUNTRY,FIN_YEAR,(MALE_SLAB1 + ':' + CAST(MALE_TAX1 as varchar)+ '%<br>' +(case when DATALENGTH(MALE_SLAB2)<3 OR MALE_SLAB2 IS NULL then '' else MALE_SLAB2 + ': '+ CAST(MALE_TAX2 as varchar) + '%<br>' end) +(case when DATALENGTH(MALE_SLAB3)<3 OR MALE_SLAB3 IS NULL then '' else MALE_SLAB3 + ': '+ CAST(MALE_TAX3  as varchar) + '%<br>' end) + (case when DATALENGTH(MALE_SLAB4)<3 OR MALE_SLAB4 IS NULL then '' else MALE_SLAB4+': '+  CAST(MALE_TAX4  as varchar)+'%<br>' end)+ (case when DATALENGTH(MALE_SLAB5)<3 OR MALE_SLAB5 IS NULL then '' else MALE_SLAB5+': '+  CAST(MALE_TAX5  as varchar)+'%<br>' end)+(case when DATALENGTH(MALE_SLAB6)<3 OR MALE_SLAB6 IS NULL then '' else MALE_SLAB6+': '+  CAST(MALE_TAX6  as varchar)+'%<br>' end))TAXMALE,(FEMALE_SLAB1+': '+ CAST(FEMALE_TAX1 as varchar)+'%<br>'+(case when DATALENGTH(FEMALE_SLAB2)<3 OR FEMALE_SLAB2 IS NULL then '' else FEMALE_SLAB2+': '+ CAST(FEMALE_TAX2 as varchar)+'%<br>' end)+(case when DATALENGTH(FEMALE_SLAB3)<3  OR FEMALE_SLAB3 IS NULL then '' else FEMALE_SLAB3+': '+ CAST(FEMALE_TAX3 as varchar)+'%<br>' end)+(case when DATALENGTH(FEMALE_SLAB4)<3 OR FEMALE_SLAB4 IS NULL then '' else FEMALE_SLAB4+': '+ CAST(FEMALE_TAX4 as varchar)+'%<br>' end)+(case when DATALENGTH(FEMALE_SLAB5)<3 OR FEMALE_SLAB5 IS NULL then '' else FEMALE_SLAB5+': '+ CAST(FEMALE_TAX5 as varchar)+'%<br>' end)+(case when DATALENGTH(FEMALE_SLAB6)<3 OR FEMALE_SLAB6 IS NULL then '' else FEMALE_SLAB6+': '+ CAST(FEMALE_TAX6 as varchar)+'%<br>' end)) TAXFEMALE,(SENIOR_SLAB1+': '+CAST(SENIOR_TAX1 as varchar)+'%<br>'+(case when DATALENGTH(SENIOR_SLAB2)<3 OR SENIOR_SLAB2 IS NULL then '' else SENIOR_SLAB2+': '+ CAST(SENIOR_TAX2 as varchar)+'%<br>' end)+(case when DATALENGTH(SENIOR_SLAB3)<3 OR SENIOR_SLAB3 IS NULL then '' else SENIOR_SLAB3+': '+CAST(SENIOR_TAX3 as varchar)+'%<br>' end)+(case when DATALENGTH(SENIOR_SLAB4)<3 OR SENIOR_SLAB4 IS NULL then '' else SENIOR_SLAB4+': '+CAST(SENIOR_TAX4 as varchar)+'%<br>' end)+(case when DATALENGTH(SENIOR_SLAB5)<3 OR SENIOR_SLAB5 IS NULL then '' else SENIOR_SLAB5+': '+CAST(SENIOR_TAX5 as varchar)+'%<br>' end)+(case when DATALENGTH(SENIOR_SLAB6)<3 OR SENIOR_SLAB6 IS NULL then '' else SENIOR_SLAB6+': '+CAST(SENIOR_TAX6 as varchar)+'%<br>' end)) TAXSENIOR ,CAST(EDU_CESS as varchar)AS EDU_CESS,CAST(SURCHARGE as varchar) AS SURCHARGE,CAST(DEDLIMIT1 as varchar) AS DEDLIMIT1 from taxation_master  order by country asc,CONVERT(varchar(10),(substring(FIN_YEAR,0,10)),103) desc";
            dt = new DataTable();
            cmd = new OleDbCommand(Qry, conn);
            da = new OleDbDataAdapter(cmd);
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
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
        return dt;
    }

    public DataTable GVTaxation(string Country, string FIN_YEAR)
    {
      
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        try
        {
              string Qry = "select * from taxation_master where COUNTRY=? and FIN_YEAR=?";
            dt = new DataTable();
            cmd = new OleDbCommand(Qry, conn);
            cmd.Parameters.AddWithValue("@COUNTRY", Country);
            cmd.Parameters.AddWithValue("@FIN_YEAR", FIN_YEAR);
            da = new OleDbDataAdapter(cmd);
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            throw ex;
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
        return dt;
    }
    #endregion
}
