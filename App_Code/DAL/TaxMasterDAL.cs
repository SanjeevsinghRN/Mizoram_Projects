using System;
using System.Data;
using System.Data.OleDb;
using System.Configuration;
using System.Web.UI.WebControls;

/// <summary>
/// Summary description for TaxMasterDAL
/// </summary>
public class TaxMasterDAL
{
    #region PRIVATE FIELDS
    HelperBAL ObjHelpBAL = new HelperBAL();
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region CONSTRUCTOR
    public TaxMasterDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public DataTable FillTaxRates()
    {
        DataTable taxDt = new DataTable();
        OleDbDataAdapter da = null;
        string selectQry = "";

        try
        {
            selectQry = "SELECT a.ENTITYCODE,a.TAXTYPE,a.TAXDESC,a.RATE1,a.RATE2,a.RATE3,a.RATE4,b.ENTITYNAME FROM MASTERTAX a,HSENTITY_VIEW b WHERE a.ENTITYCODE=b.ENTITYCODE ORDER BY LOWER(b.ENTITYNAME),a.TAXDESC";
            da = new OleDbDataAdapter(selectQry, conn);
            da.Fill(taxDt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (da != null)
            {
                da.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return taxDt;
    }

    public void BtnTaxUpdate(MASTERTAXBO ObjTaxBO)
    {
        OleDbCommand cmd = null;
        try
        {
            string updateQry = "UPDATE MASTERTAX SET RATE1=?,RATE2=?,RATE3=?,RATE4=? WHERE TAXTYPE=? AND ENTITYCODE=?";

            cmd = new OleDbCommand(updateQry, conn);
            cmd.Parameters.AddWithValue("@vRATE1", ObjTaxBO.Rate1);
            cmd.Parameters.AddWithValue("@vRATE2", ObjTaxBO.Rate2);
            cmd.Parameters.AddWithValue("@vRATE3", ObjTaxBO.Rate3);
            cmd.Parameters.AddWithValue("@vRATE4", ObjTaxBO.Rate4);
            cmd.Parameters.AddWithValue("@vTAXTYPE", ObjTaxBO.TaxType);
            cmd.Parameters.AddWithValue("@vENTITYCODE", ObjTaxBO.EntityCode);

            conn.Open();
            cmd.ExecuteNonQuery();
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
            if (cmd != null)
            {
                cmd.Dispose();
            }
        }
    }

    public void BtnTDSUpdate(MASTERTDSBO ObjTdsBO)
    {
        OleDbCommand cmd = null;
        try
        {
            string updateQry = "UPDATE MASTERTDS SET RATE1=?,RATE2=?,RATE3=?,RATE4=? WHERE TDSTYPE=? AND ENTITYCODE=?";
            cmd = new OleDbCommand(updateQry, conn);
            cmd.Parameters.AddWithValue("@vRATE1", ObjTdsBO.Rate1);
            cmd.Parameters.AddWithValue("@vRATE2", ObjTdsBO.Rate2);
            cmd.Parameters.AddWithValue("@vRATE3", ObjTdsBO.Rate3);
            cmd.Parameters.AddWithValue("@vRATE4", ObjTdsBO.Rate4);
            cmd.Parameters.AddWithValue("@vTAXTYPE", ObjTdsBO.TdsType);
            cmd.Parameters.AddWithValue("@vENTITYCODE", ObjTdsBO.EntityCode);

            conn.Open();
            cmd.ExecuteNonQuery();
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
            if (cmd != null)
            {
                cmd.Dispose();
            }
        }
    }

    public void BtnCardUpdate(string entityCode, double txtDebit, double txtCredit)
    {
        OleDbCommand cmd = null;
        try
        {
            string updateQry = "UPDATE MASTERCARDCHARGES SET CREDITCARD=?,DEBITCARD=? WHERE ENTITYCODE=?";

            cmd = new OleDbCommand(updateQry, conn);
            cmd.Parameters.AddWithValue("@vCREDITCARD", txtCredit);
            cmd.Parameters.AddWithValue("@vDEBITCARD", txtDebit);
            cmd.Parameters.AddWithValue("@vENTITYCODE", entityCode);

            conn.Open();
            cmd.ExecuteNonQuery();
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
            if (cmd != null)
            {
                cmd.Dispose();
            }
        }
    }

    public DataTable FillTaxRates1(string entityCode)
    {
        string selectQry = "";
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable newDt =new DataTable(); 
        DataTable taxDt = new DataTable();

        try
        {
            selectQry = "SELECT ENTITYCODE,TAXTYPE,TAXDESC,RATE1,RATE2,RATE3,RATE4,'' ENTITYNAME FROM MASTERTAX WHERE ENTITYCODE=? ORDER BY TAXDESC";

            cmd = new OleDbCommand(selectQry, conn);
            cmd.Parameters.AddWithValue("@vENTITYCODE", entityCode);
            da = new OleDbDataAdapter(cmd);
            da.Fill(taxDt);
            if (taxDt.Rows.Count < 3)
            {
                newDt = taxDt.Clone();

                ListItem[] Tax = new ListItem[11];
                Tax = ObjHelpBAL.GetTaxType();
                DataRow taxRow;

                for (int i = 1; i < Tax.Length; i++)
                {
                    taxRow = newDt.NewRow();
                    taxRow["ENTITYCODE"] = entityCode;
                    taxRow["TAXTYPE"] = Tax[i].Value.Trim();
                    taxRow["TAXDESC"] = Tax[i].Text.Trim();
                    taxRow["RATE1"] = "0";
                    newDt.Rows.Add(taxRow);
                }
                da.Update(newDt);
            }
            else
            {
                newDt = taxDt.Copy();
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
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (da != null)
            {
                da.Dispose();
            }
            if (taxDt != null)
            {
                taxDt.Dispose();
            }
        }
        return newDt;
    }

    public DataTable FillTDSRatesPowerUser()
    {
        DataTable tdsDt = new DataTable();
        OleDbDataAdapter da = null;
        string selectQry = "";
        try
        {
            selectQry = "SELECT a.ENTITYCODE,a.TDSTYPE,a.TDSDESC,a.RATE1,a.RATE2,a.RATE3,a.RATE4,b.ENTITYNAME FROM MASTERTDS a,HSENTITY_VIEW b WHERE a.ENTITYCODE=b.ENTITYCODE ORDER BY LOWER(b.ENTITYNAME),a.TDSDESC";
            da = new OleDbDataAdapter(selectQry, conn);
            da.Fill(tdsDt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (da != null)
            {
                da.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return tdsDt;
    }

    public DataTable FillTDSRatesOther(string entityCode)
    {
        string selectQry = "";
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable newDt = new DataTable();
        DataTable tdsDt = new DataTable();
        try
        {
            selectQry = "SELECT ENTITYCODE,TAXTYPE,TAXDESC,RATE1,RATE2,RATE3,RATE4,'' ENTITYNAME FROM MASTERTAX WHERE ENTITYCODE=? ORDER BY TAXDESC";

            cmd = new OleDbCommand(selectQry, conn);
            cmd.Parameters.AddWithValue("@vENTITYCODE", entityCode);
            da = new OleDbDataAdapter(cmd);
            da.Fill(tdsDt);
            if (tdsDt.Rows.Count < 3)
            {
                newDt = tdsDt.Clone();

                ListItem[] Tax = new ListItem[11];
                Tax = ObjHelpBAL.GetTDSType();
                DataRow taxRow;

                for (int i = 1; i < Tax.Length; i++)
                {
                    taxRow = newDt.NewRow();
                    taxRow["ENTITYCODE"] = entityCode;
                    taxRow["TDSTYPE"] = Tax[i].Value.Trim();
                    taxRow["TDSDESC"] = Tax[i].Text.Trim();
                    taxRow["RATE1"] = "0";
                    newDt.Rows.Add(taxRow);
                }
                da.Update(newDt);
            }
            else
            {
                newDt = tdsDt.Copy();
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
            if (da != null)
            {
                da.Dispose();
            }
            if (tdsDt != null)
            {
                tdsDt.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return newDt;
    }

    public DataTable FillCardChargesPorwe()
    {
        DataTable cardDt = new DataTable();
        OleDbDataAdapter da = null;
        string selectQry = "";
        try
        {
            selectQry = "SELECT a.ENTITYCODE,a.CREDITCARD,a.DEBITCARD,b.ENTITYNAME FROM MASTERCARDCHARGES a,HSENTITY_VIEW b WHERE a.ENTITYCODE=b.ENTITYCODE ORDER BY LOWER(b.ENTITYNAME)";
            da = new OleDbDataAdapter(selectQry, conn);
            da.Fill(cardDt);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (da != null)
            {
                da.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return cardDt;
    }

    public DataTable FillCardChargesOther(string entityCode, string entityName)
    {
        string selectQry = "";
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable newDt = new DataTable();
        DataTable cardDt = new DataTable();
        try
        {
            selectQry = "SELECT ENTITYCODE,CREDITCARD,DEBITCARD,'" + entityName + "' ENTITYNAME FROM MASTERCARDCHARGES WHERE ENTITYCODE=?";

            cmd = new OleDbCommand(selectQry, conn);
            cmd.Parameters.AddWithValue("@vENTITYCODE", entityCode);
            da = new OleDbDataAdapter(cmd);
            da.Fill(cardDt);
            if (cardDt.Rows.Count < 1)
            {
                newDt = cardDt.Clone();

                DataRow taxRow = newDt.NewRow();
                taxRow["ENTITYCODE"] = entityCode;
                taxRow["CREDITCARD"] = 0;
                //taxRow["DEBITCARD"] = 0;
                taxRow["ENTITYNAME"] = entityName;
                newDt.Rows.Add(taxRow);

                da.Update(newDt);
            }
            else
            {
                newDt = cardDt.Copy();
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
            if (da != null)
            {
                da.Dispose();
            }
            if (cardDt != null)
            {
                cardDt.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return newDt;
    }
    #endregion

}
