using System;
using System.Data;
using System.Configuration;
using System.Data.OleDb;

/// <summary>
/// Summary description for PhMasterProductInbox
/// </summary>
public class PhMasterProductInboxDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    MasterPharmaProductBO PhMBO = null;
    #endregion

    #region CONSTRUCTOR
    public PhMasterProductInboxDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public MasterPharmaProductBO FillProductDetails(string ArticleId)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable branchdt = null;

        try
        {
            branchdt = new DataTable();
            string sql = "SELECT aid,ANAME,GNAME,DRUGSTRENGTH,MANUFACTURER,DESCRIPTION,PACKAGING,CAVE,CATEGORY,PICSPERORDER,ACOST,PRICEPERSTRIP,LICNO,INDUSTRYID,STATUS,ENTRYBY,ENTRYDATE  FROM MASTERPHARMAPRODUCT  WHERE aid=?";
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@vaid", ArticleId);           
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(branchdt);
            PhMBO = new MasterPharmaProductBO();
            PhMBO.AID = branchdt.Rows[0]["aid"].ToString();
            PhMBO.ANAME = branchdt.Rows[0]["ANAME"].ToString();
            PhMBO.GNAME = branchdt.Rows[0]["GNAME"].ToString();
            PhMBO.DRUGSTRENGTH = branchdt.Rows[0]["DRUGSTRENGTH"].ToString();
            PhMBO.MANUFACTURER = branchdt.Rows[0]["MANUFACTURER"].ToString();
            PhMBO.DESCRIPTION = branchdt.Rows[0]["DESCRIPTION"].ToString();
            PhMBO.PACKAGING = branchdt.Rows[0]["PACKAGING"].ToString();
            PhMBO.CAVE = branchdt.Rows[0]["CAVE"].ToString();
            PhMBO.CATEGORY = branchdt.Rows[0]["CATEGORY"].ToString();
            if (branchdt.Rows[0]["PICSPERORDER"].ToString() == "")
            {
                PhMBO.PICSPERORDER = 0;
            }
            else
            {
                PhMBO.PICSPERORDER = Convert.ToDouble(branchdt.Rows[0]["PICSPERORDER"].ToString());
            }

            if (branchdt.Rows[0]["ACOST"].ToString() == "")
            {
                 PhMBO.ACOST = 0;
            }
            else
            {
                PhMBO.ACOST=Convert.ToDouble(branchdt.Rows[0]["ACOST"].ToString());
            }
            if (branchdt.Rows[0]["PRICEPERSTRIP"].ToString() == "")
            {
                PhMBO.PRICEPERSTRIP = 0;
            }
            else
            {
                PhMBO.PRICEPERSTRIP =Convert.ToDouble( branchdt.Rows[0]["PRICEPERSTRIP"].ToString());
            }
           // PhMBO.PRICEPERSTRIP = branchdt.Rows[0]["PRICEPERSTRIP"].ToString();
            PhMBO.LICNO = branchdt.Rows[0]["LICNO"].ToString();
            PhMBO.INDUSTRYID = branchdt.Rows[0]["INDUSTRYID"].ToString();
            PhMBO.STATUS = branchdt.Rows[0]["STATUS"].ToString();

        }
        catch (Exception Ex)
        {
            throw Ex;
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
        return PhMBO;
    }

    public void SaveProductDetails(MasterPharmaProductBO PharmaBO, string Flag)
    {
        OleDbCommand Cmd = null;
        try
        {
            Cmd = new OleDbCommand("Pharmacy_Masterproduct", conn);
            Cmd.CommandType = CommandType.StoredProcedure;
            Cmd.Parameters.AddWithValue("@vFlag", Flag);
            Cmd.Parameters.AddWithValue("@vaid", PharmaBO.AID);
            Cmd.Parameters.AddWithValue("@vANAME", PharmaBO.ANAME);
            Cmd.Parameters.AddWithValue("@vGNAME", PharmaBO.GNAME);
            Cmd.Parameters.AddWithValue("@vDRUGSTRENGTH", PharmaBO.DRUGSTRENGTH);
            Cmd.Parameters.AddWithValue("@vMANUFACTURER", PharmaBO.MANUFACTURER);
            Cmd.Parameters.AddWithValue("@vDESCRIPTION", PharmaBO.DESCRIPTION);
            Cmd.Parameters.AddWithValue("@vPACKAGING", PharmaBO.PACKAGING);
            Cmd.Parameters.AddWithValue("@vCAVE", PharmaBO.CAVE);
            Cmd.Parameters.AddWithValue("@vCATEGORY", PharmaBO.CATEGORY);
            Cmd.Parameters.AddWithValue("@vPICSPERORDER", PharmaBO.PICSPERORDER);
            Cmd.Parameters.AddWithValue("@vACOST", PharmaBO.ACOST);
            Cmd.Parameters.AddWithValue("@vPRICEPERSTRIP", PharmaBO.PRICEPERSTRIP);
            Cmd.Parameters.AddWithValue("@vLICNO", PharmaBO.LICNO);
            Cmd.Parameters.AddWithValue("@vINDUSTRYID", PharmaBO.INDUSTRYID);
            Cmd.Parameters.AddWithValue("@vSTATUS", PharmaBO.STATUS);
            Cmd.Parameters.AddWithValue("@vENTRYBY", PharmaBO.ENTRYBY);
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
            if (Cmd != null) { Cmd.Dispose(); }
        }

    }

    public void UpdateProductDetailsStatus(string status,string userid,string Remarks,string aid)
    {
        OleDbCommand Cmd = null;
         string sql="";
        try
        {
            sql = "UPDATE MASTERPHARMAPRODUCT SET STATUS=?,EN_DIS_DATE=SYSDATETIME(),EN_DIS_BY=?,EN_DIS_REM=? WHERE aid=?";
            Cmd = new OleDbCommand(sql, conn);
            Cmd.Parameters.AddWithValue("@vSTATUS", status);
            Cmd.Parameters.AddWithValue("@vuserid", userid);
            Cmd.Parameters.AddWithValue("@vRemarks", Remarks);
            Cmd.Parameters.AddWithValue("@vaid", aid);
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
            if (Cmd != null) { Cmd.Dispose(); }
        }
     }

    public DataTable SearchProductDetails(string SrchStr)
    {
        DataTable branchdt = null;
        OleDbDataAdapter adpt = null;
        OleDbCommand cmd = null;
        string condquery = "";       
        try
        {
            if (SrchStr.Length > 2)
            {
                condquery += " where (UPPER(aid) like '%'+ ? +'%' or UPPER(ANAME) like '%'+ ? +'%' or UPPER(GNAME) like '%'+ ? +'%' )";
            }   

            string sql = "SELECT aid,ANAME,GNAME,CASE WHEN DATALENGTH(DESCRIPTION)>50 THEN SUBSTRING(DESCRIPTION,0,50) ELSE DESCRIPTION END DESCRIPTION,LICNO,STATUS FROM MASTERPHARMAPRODUCT " + condquery + " ORDER BY ANAME";

            cmd = new OleDbCommand(sql, conn);
            if (SrchStr.Length > 2)
            {
                cmd.Parameters.AddWithValue("@param1", SrchStr);
                cmd.Parameters.AddWithValue("@param1", SrchStr);
                cmd.Parameters.AddWithValue("@param1", SrchStr);              
            }
            branchdt = new DataTable();
            adpt = new OleDbDataAdapter(cmd);
            adpt.Fill(branchdt);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (adpt != null) { adpt.Dispose(); }
            if (cmd != null) { cmd.Dispose(); }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return branchdt;
    }
    #endregion
}
