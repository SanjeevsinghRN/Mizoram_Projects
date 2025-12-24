using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;
/// <summary>
/// Summary description for EntityInvoicesDAL
/// </summary>
public class EntityInvoicesDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    #region CONSTRUCTORS
    public EntityInvoicesDAL()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    #endregion

    #region PUBLIC METHODS
    public DataTable FillInvoiceData(string entitycode)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            string sql = @"SELECT ENTITYCODE,ENTITYTYPE,PLATFORM,SUBSTRING(BUS_MODEL,1,CHARINDEX('|',BUS_MODEL)-1) BUS_MODEL,
                           SUBSTRING(SERV_SDATE,1,CHARINDEX('|',SERV_SDATE)-1) SERV_SDATE,SUBSTRING(SERV_EDATE,1,CHARINDEX('|',SERV_EDATE)-1) 
                           SERV_EDATE,SUBSTRING(INVOICE_SDATE,1,(CASE WHEN CHARINDEX('|',INVOICE_SDATE)=0 THEN 0 ELSE CHARINDEX('|',INVOICE_SDATE)-1 END)) INVOICE_SDATE,SUBSTRING(INVOICE_FREQUENCY,1,
                           CHARINDEX('|',INVOICE_FREQUENCY)-1) INVOICE_FREQUENCY,SUBSTRING(AGENT,1,CHARINDEX('|',AGENT)-1) AGENT,
                           SUBSTRING(REMARKS,1,CHARINDEX('|',REMARKS)-1) REMARKS  FROM ENTITY_INVOICE WHERE entitycode=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vEntityCode", entitycode);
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
            if (cmd != null) { cmd.Dispose(); }
            if (adpt != null) { adpt.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable FillInvoicePaymentData(string entitycode)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            string sql = @"SELECT a.*,CONVERT(VARCHAR(10),PAY_DATE,103) PAY_DATE1,(invoiceamt*tax/100) TAXAMT FROM 
                           ENTITY_INVOICE_PAYMENT a WHERE entitycode=? order by CONVERT(datetime,CONVERT(varchar, '25/'+INV_MONTHYEAR,103),103) desc";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vEntityCode", entitycode);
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
            if (cmd != null) { cmd.Dispose(); }
            if (adpt != null) { adpt.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public void UpdateInvData(string flag, string entitycode, string entitytype, string platform, string busmodel, string servstartdate, string servenddate, string invsdate, string invfrequency, string agent, string remarks)
    {
        OleDbCommand cmd = null;
        try
        {
            cmd = new OleDbCommand("Power_MANAGEINVOICE", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@vflag", flag);
            cmd.Parameters.AddWithValue("@vENTITYCODE", entitycode);
            cmd.Parameters.AddWithValue("@vENTITYTYPE", entitytype);
            cmd.Parameters.AddWithValue("@vPLATFORM", platform);
            cmd.Parameters.AddWithValue("@vBUS_MODEL", busmodel);
            cmd.Parameters.AddWithValue("@vSERV_SDATE", servstartdate);
            cmd.Parameters.AddWithValue("@vSERV_EDATE", servenddate);
            cmd.Parameters.AddWithValue("@vINVOICE_SDATE", invsdate);
            cmd.Parameters.AddWithValue("@vINVOICE_FREQUENCY", invfrequency);
            cmd.Parameters.AddWithValue("@vAGENT", agent);
            cmd.Parameters.AddWithValue("@vREMARKS", remarks);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
        }
    }

    public void CreateInvoice(string flag, EntityInvoicePaymentBO objEntityInvoicePaymentBO)
    {
        OleDbCommand cmd = null;
        try
        {
            cmd = new OleDbCommand("Power_MANAGEINVOICEPAYMENT", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@vFlag", flag);
            cmd.Parameters.AddWithValue("@vENTITYCODE", objEntityInvoicePaymentBO.ENTITYCODE);
            cmd.Parameters.AddWithValue("@vENTITYTYPE", objEntityInvoicePaymentBO.ENTITYTYPE);
            cmd.Parameters.AddWithValue("@vPLATFORM", objEntityInvoicePaymentBO.PLATFORM);
            cmd.Parameters.AddWithValue("@vBUS_MODEL", objEntityInvoicePaymentBO.BUS_MODEL);
            cmd.Parameters.AddWithValue("@vINVOICEAMT", objEntityInvoicePaymentBO.INVOICEAMT == "" ? (object)DBNull.Value : objEntityInvoicePaymentBO.INVOICEAMT);
            cmd.Parameters.AddWithValue("@vTAX", objEntityInvoicePaymentBO.TAX);
            cmd.Parameters.AddWithValue("@vREMARKS", objEntityInvoicePaymentBO.REMARKS);
            cmd.Parameters.AddWithValue("@vINVOICE_DATE", objEntityInvoicePaymentBO.INV_MONTHYEAR);
            cmd.Parameters.AddWithValue("@vPAY_DATE", objEntityInvoicePaymentBO.PAY_DATE);
            cmd.Parameters.AddWithValue("@vPAY_AMT", objEntityInvoicePaymentBO.PAY_AMT == "" ? (object)DBNull.Value : objEntityInvoicePaymentBO.PAY_AMT);
            cmd.Parameters.AddWithValue("@vPAY_METHOD", objEntityInvoicePaymentBO.PAY_METHOD);
            cmd.Parameters.AddWithValue("@vCHEQUENO", objEntityInvoicePaymentBO.CHEQUENO);
            cmd.Parameters.AddWithValue("@vMICRCODE", objEntityInvoicePaymentBO.MICRCODE);
            cmd.Parameters.AddWithValue("@vBANKNAME", objEntityInvoicePaymentBO.BANKNAME);
            cmd.Parameters.AddWithValue("@vUPDATEBY", objEntityInvoicePaymentBO.UPDATEBY);
            cmd.Parameters.AddWithValue("@vTAXTYPE", objEntityInvoicePaymentBO.TAXTYPE);
            cmd.Parameters.AddWithValue("@vTAXRATE", objEntityInvoicePaymentBO.TAXRATE);
            cmd.Parameters.AddWithValue("@vTDSTYPE", objEntityInvoicePaymentBO.TDSTYPE);
            cmd.Parameters.AddWithValue("@vTDSRATE", objEntityInvoicePaymentBO.TDSRATE);
            cmd.Parameters.AddWithValue("@vOTHERDED", objEntityInvoicePaymentBO.OTHERDED == "" ? (object)DBNull.Value : objEntityInvoicePaymentBO.OTHERDED);
            cmd.Parameters.AddWithValue("@vINVOICEDATE", objEntityInvoicePaymentBO.INVOICEDATE);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (cmd != null) { cmd.Dispose(); }
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
        }
    }

    public DataTable FillDemoInvoiceData(string platform, string invdate, string entitycode)
    {
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        try
        {
            //string selectQuery = "SELECT * FROM (SELECT entityname,HNO,LOC,PHONE1,EMAIL,to_char(UPDATEDATE,'dd/MM/yyyy HH:MI AM') BILLDATE ,CASE(BUS_MODEL) WHEN 'Monthly Subscription' THEN '25/'||INV_MONTHYEAR ||' - '||TO_CHAR((TO_DATE('25/'||INV_MONTHYEAR,'dd/MM/yyyy')+30),'dd/MM/yyyy') WHEN 'Pay Per Transaction' THEN '25/'||INV_MONTHYEAR ||' - '||TO_CHAR((TO_DATE('25/'||INV_MONTHYEAR,'dd/MM/yyyy')+30),'dd/MM/yyyy') WHEN 'Quarterly Subscription' THEN '25/'||INV_MONTHYEAR ||' - '||TO_CHAR((TO_DATE('25/'||INV_MONTHYEAR,'dd/MM/yyyy')+90),'dd/MM/yyyy') WHEN 'Half Yearly Subscription' THEN '25/'||INV_MONTHYEAR ||' - '||TO_CHAR((TO_DATE('25/'||INV_MONTHYEAR,'dd/MM/yyyy')+180),'dd/MM/yyyy') WHEN 'Yearly Subscription' THEN '25/'||INV_MONTHYEAR ||' - '||TO_CHAR((TO_DATE('25/'||INV_MONTHYEAR,'dd/MM/yyyy')+365),'dd/MM/yyyy') WHEN 'License Model' THEN '25/'||INV_MONTHYEAR ||' - '||TO_CHAR((TO_DATE('25/'||INV_MONTHYEAR,'dd/MM/yyyy')+365),'dd/MM/yyyy') END BILLPERIOD,b.INVOICEAMT,(b.invoiceamt*b.tax/100) TAXAMT,b.TOTALAMT  FROM power_entityview a,ENTITY_INVOICE_PAYMENT b WHERE a.ENTITYCODE=b.ENTITYCODE AND b.PLATFORM=:vplatform AND b.INV_MONTHYEAR=:vmonthyear AND a.entitycode=:ventitycode ) a,(SELECT NVL(SUM(TOTALAMT)-NVL(SUM(PAY_AMT),0),0) DUE FROM  ENTITY_INVOICE_PAYMENT  WHERE PLATFORM=:vplatform AND INV_MONTHYEAR<:vmonthyear AND entitycode=:ventitycode) b";
            string selectQuery = @"SELECT * FROM (SELECT entityname,HNO,LOC,PHONE1,EMAIL,(Convert(varchar(10),UPDATEDATE,103)+' '+ RIGHT(convert(varchar,UPDATEDATE,100),7))BILLDATE ,
                                    CASE(BUS_MODEL) WHEN 'Monthly Subscription' THEN '25/'+ INV_MONTHYEAR +' - '+CONVERT(VARCHAR(10),CONVERT(DATETIME,CONVERT(VARCHAR(10),'25/'+INV_MONTHYEAR,103),103)+30,103)
                                    WHEN 'Pay Per Transaction' THEN '25/'+INV_MONTHYEAR +' - '+CONVERT(VARCHAR(10),CONVERT(DATETIME,CONVERT(VARCHAR(10),'25/'+INV_MONTHYEAR,103),103)+30,103) 
                                    WHEN 'Quarterly Subscription' THEN '25/'+INV_MONTHYEAR +' - '+CONVERT(VARCHAR(10),CONVERT(DATETIME,CONVERT(VARCHAR(10),'25/'+INV_MONTHYEAR,103),103)+90,103)
                                    WHEN 'Half Yearly Subscription' THEN '25/'+INV_MONTHYEAR +' - '+CONVERT(VARCHAR(10),CONVERT(DATETIME,CONVERT(VARCHAR(10),'25/'+INV_MONTHYEAR,103),103)+180,103)
                                    WHEN 'Yearly Subscription' THEN '25/'+INV_MONTHYEAR +' - '+CONVERT(VARCHAR(10),CONVERT(DATETIME,CONVERT(VARCHAR(10),'25/'+INV_MONTHYEAR,103),103)+365,103) WHEN 
                                    'License Model' THEN '25/'+INV_MONTHYEAR +' - '+CONVERT(VARCHAR(10),CONVERT(DATETIME,CONVERT(VARCHAR(10),'25/'+INV_MONTHYEAR,103),103)+365,103) END BILLPERIOD,
                                    b.INVOICEAMT,(b.invoiceamt*b.tax/100) TAXAMT,b.TOTALAMT  FROM power_entityview a,ENTITY_INVOICE_PAYMENT b WHERE a.ENTITYCODE=b.ENTITYCODE 
                                    AND b.PLATFORM=? AND b.INV_MONTHYEAR=? AND a.entitycode=? ) a,(SELECT ISNULL(SUM(TOTALAMT)-ISNULL(SUM(PAY_AMT),0),0) 
                                    DUE FROM  ENTITY_INVOICE_PAYMENT  WHERE PLATFORM=? AND INV_MONTHYEAR<? AND entitycode=?) b";
            cmd = new OleDbCommand(selectQuery, conn);
            cmd.Parameters.AddWithValue("@vplatform", platform);
            cmd.Parameters.AddWithValue("@vmonthyear", invdate);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
            cmd.Parameters.AddWithValue("@vplatform", platform);
            cmd.Parameters.AddWithValue("@vmonthyear", invdate);
            cmd.Parameters.AddWithValue("@ventitycode", entitycode);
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
            if (cmd != null) { cmd.Dispose(); }
            if (adpt != null) { adpt.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public bool isPayerPlatformEnable(string entitycode)
    {
        bool isenable = false;
        DataTable dt = null;
        OleDbCommand cmd = null;
        OleDbDataReader odr = null;
        try
        {
            string sql = " SELECT ENTITYCODE,PLATFORM FROM ENTITY_INVOICE WHERE  ENTITYCODE=? AND UPPER(PLATFORM)=UPPER(?) ";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vENTITYCODE", entitycode.Trim());
            cmd.Parameters.AddWithValue("@vPLATFORM", "Payer Information System");
            conn.Open();
            odr = cmd.ExecuteReader();
            if (odr.Read())
            {
                isenable = true;
            }
            conn.Close();
        }
        catch (Exception)
        {
            throw;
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
        return isenable;
    }
    #endregion
}
