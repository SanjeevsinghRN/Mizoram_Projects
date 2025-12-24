using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Data.OleDb;

public class HMSLabPackageDAL
{
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);

    public HMSLabPackageDAL()
    {

    }

    public HMSLabPackage InsertPackage(HMSLabPackage package)
    {
        string cachekey = "hCommLabPkg_" + HttpContext.Current.Session.SessionID;
        DataTable dt = (DataTable)HttpRuntime.Cache[cachekey];
        OleDbCommand cmd = new OleDbCommand("HCOMM_LABTESTPACKAGE", conn);
        cmd.CommandType = CommandType.StoredProcedure;
        try
        {
            cmd.Parameters.AddWithValue("@vPACKAGENAME", package.PackageName);
            cmd.Parameters.AddWithValue("@vPACKAGEDESC", package.PackageDesc);
            cmd.Parameters.AddWithValue("@vACTIVE", package.Status);
            cmd.Parameters.AddWithValue("@vENTRYBY", package.UserId);
            cmd.Parameters.AddWithValue("@ENTITYCODE", package.EntityCode);
            cmd.Parameters.AddWithValue("vOPTYPE", package.OpStatus);
            cmd.Parameters.AddWithValue("vRATE1", package.PackageRate1);
            cmd.Parameters.AddWithValue("vRATE2", package.PackageRate2);
            cmd.Parameters.AddWithValue("vRATE3", package.PackageRate3);
            cmd.Parameters.AddWithValue("vRATE4", package.PackageRate4);
            cmd.Parameters.AddWithValue("vRATE5", package.PackageRate5);

            OleDbParameter PackID = new OleDbParameter("vPACKAGEID", OleDbType.VarChar, 500);
            PackID.Direction = ParameterDirection.InputOutput;
            PackID.Value = package.PackageId;
            cmd.Parameters.Add(PackID);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();

            package.PackageId = Convert.ToString(PackID.Value);
            package.OpStatus = "Success";
        }
        catch (Exception ex)
        {
            package.OpStatus = "Error";
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return package;
    }

    public bool UpdateEnable(HMSLabPackage package)
    {
        string sql = "UPDATE H_LABTESTPACKAGE SET ACTIVE=?,EN_DIS_REM=?,EN_DIS_BY=?,EN_DIS_DATE=SYSDATE WHERE PACKAGEID=? AND ENTITYCODE=?";

        OleDbCommand cmd = new OleDbCommand(sql, conn);
        cmd.Parameters.AddWithValue("@ACTIVE", package.Status);
        cmd.Parameters.AddWithValue("@EN_DIS_REM", package.Remarks);
        cmd.Parameters.AddWithValue("@EN_DIS_BY", package.UserId);
        cmd.Parameters.AddWithValue("@PACKAGEID", package.PackageId);
        cmd.Parameters.AddWithValue("@ENTITYCODE", package.EntityCode);

        try
        {
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
        }
        catch (Exception ex)
        {
            return false;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return true;
    }

    public int Load(HMSLabPackage package)
    {
        DataTable dt = new DataTable();
        int count = 0;

        string sql = "SELECT a.PACKAGEID,CASE WHEN LENGTH(a.PACKAGENAME)>50 THEN SUBSTR(a.PACKAGENAME,1,50) ||'...' ELSE a.PACKAGENAME END PACKAGENAME,d.LABTEST,a.PACKAGEDESC,a.ACTIVE FROM H_LABTESTPACKAGE a LEFT OUTER JOIN (SELECT PACKAGEID,SUBSTR(MAX(LIST) KEEP (DENSE_RANK FIRST ORDER BY (lev) DESC),2) AS LABTEST FROM (SELECT PACKAGEID , SYS_CONNECT_BY_PATH(REPLACE(LABTEST,'|',' '), '|') LIST, LEVEL lev FROM (SELECT r.PACKAGEID, i.LABTEST, ROWNUM prow,LAG(ROWNUM, (SELECT TOTALCOUNT FROM (SELECT PACKAGEID,COUNT(PACKAGEID)AS TOTALCOUNT FROM H_LABTESTPACKAGEITEM WHERE r.PACKAGEID=PACKAGEID GROUP BY PACKAGEID))) OVER (PARTITION BY i.PACKAGEID ORDER BY LABTEST) AS connect_id FROM  H_LABTESTPACKAGEITEM r,(SELECT b.PACKAGEID,c.LABTEST  FROM H_LABTESTPACKAGEITEM b,(SELECT CHKID,PARAMETER AS LABTEST FROM BIOMASTER WHERE HOSPCODE=? UNION ALL SELECT CHKID,TESTNAME AS LABTEST FROM BACTLABMASTER WHERE HOSPCODE=?)c WHERE b.TESTID=c.CHKID) i WHERE r.PACKAGEID = i.PACKAGEID AND r.ENTITYCODE=? ) r  CONNECT BY PRIOR prow=connect_id) GROUP BY PACKAGEID ORDER BY PACKAGEID) d ON a.PACKAGEID=d.PACKAGEID WHERE a.ENTITYCODE=?";
        if (package.SearchStr.Length > 2)
        {

            sql += " AND ( LOWER(a.PACKAGENAME) LIKE '%'||:vSEARCHSTR||'%' OR LOWER(a.PACKAGEDESC) LIKE '%'||:vSEARCHSTR||'%' OR LOWER(d.LABTEST) LIKE '%'||:vSEARCHSTR||'%' )";
        }

        OleDbCommand cmd = new OleDbCommand(sql, conn);
        cmd.Parameters.AddWithValue("vENTITYCODE", package.EntityCode);
        cmd.Parameters.AddWithValue("vENTITYCODE", package.EntityCode);
        cmd.Parameters.AddWithValue("vENTITYCODE", package.EntityCode);
        cmd.Parameters.AddWithValue("vENTITYCODE", package.EntityCode);

        if (package.SearchStr.Length > 2)
        {

            cmd.Parameters.AddWithValue("vSEARCHSTR", package.SearchStr);
            cmd.Parameters.AddWithValue("vSEARCHSTR", package.SearchStr);
            cmd.Parameters.AddWithValue("vSEARCHSTR", package.SearchStr);
        }

        OleDbDataAdapter da = new OleDbDataAdapter(cmd);
        try
        {
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                count = 1;
            }
            string cacheKey = "hCommLabPkg_" + HttpContext.Current.Session.SessionID;
            HttpRuntime.Cache.Insert(cacheKey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(30));
        }
        catch (Exception ex)
        {
            count = -1;
        }
        finally
        {
            if (da != null) da.Dispose();
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return count;
    }

    public int DeleteItem(HMSLabPackage package)
    {
        int result = 0;
        string sql = "DELETE FROM H_LABTESTPACKAGEITEM WHERE PACKAGEID=? AND TESTID=? AND ENTITYCODE=?";
        OleDbCommand cmd = new OleDbCommand(sql, conn);
        cmd.Parameters.AddWithValue("vPACKAGEID", package.PackageId);
        cmd.Parameters.AddWithValue("vTESTID", package.ItemId);
        cmd.Parameters.AddWithValue("vENTITYCODE", package.EntityCode);
        try
        {
            conn.Open();
            result = cmd.ExecuteNonQuery();
            conn.Close();
        }
        catch (Exception ex)
        {
            result = -1;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return result;
    }
    public int LoadPackageData(HMSLabPackage package)
    {
        int count = 0;
        if (package.PackageId.Length > 2)
        {
            string sql = "SELECT PACKAGENAME,PACKAGEDESC,ACTIVE,TOTALCHARGE1,TOTALCHARGE2,TOTALCHARGE3,TOTALCHARGE4,TOTALCHARGE5 FROM H_LABTESTPACKAGE WHERE PACKAGEID=? AND ENTITYCODE=?";

            OleDbCommand cmd = new OleDbCommand(sql, conn);
            OleDbDataAdapter da = new OleDbDataAdapter(cmd);
            DataTable dt = new DataTable();
            try
            {
                cmd.Parameters.AddWithValue("vPACKAGEID", package.PackageId);
                cmd.Parameters.AddWithValue("vENTITYCODE", package.EntityCode);

                da.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    DataRow pkgDr = dt.Rows[0];
                    package.PackageName = Convert.ToString(pkgDr["PACKAGENAME"]);
                    package.PackageDesc = Convert.ToString(pkgDr["PACKAGEDESC"]);
                    package.PackageRate1 = Convert.ToString(pkgDr["TOTALCHARGE1"]);
                    package.PackageRate2 = Convert.ToString(pkgDr["TOTALCHARGE2"]);
                    package.PackageRate3 = Convert.ToString(pkgDr["TOTALCHARGE3"]);
                    package.PackageRate4 = Convert.ToString(pkgDr["TOTALCHARGE4"]);
                    package.PackageRate5 = Convert.ToString(pkgDr["TOTALCHARGE5"]);
                    package.Status = Convert.ToString(pkgDr["ACTIVE"]);

                    count = 1;
                }
            }
            catch (Exception ex)
            {
                count = -1;
            }
            finally
            {
                if (da != null) da.Dispose();
                if (cmd != null) cmd.Dispose();
                if (conn.State != ConnectionState.Closed)
                {
                    conn.Close();
                }
            }
        }
        return count;

    }
    public DataTable LoadItemsData(HMSLabPackage package)
    {
        OleDbCommand cmd = null;
        OleDbDataAdapter da = null;
        DataTable dt = new DataTable();
        string sql = " SELECT a.PACKAGE,b.PACKAGEID,b.TESTID,b.TESTDESC,b.REMARKS,b.ENTITYCODE,b.LABTYPE,NVL(b.ITEMORDER,0) ITEMORDER,RATE1,RATE2,RATE3,RATE4,RATE5 FROM (SELECT chkid,parameter AS PACKAGE,COST RATE1,COST2 RATE2,COST3 RATE3,COST4 RATE4,COST5 RATE5 FROM BIOMASTER WHERE HOSPCODE=? UNION ALL SELECT chkid,testname AS PACKAGE,COST RATE1,COST2 RATE2,COST3 RATE3,COST4 RATE4,COST5 RATE5 FROM BACTLABMASTER WHERE HOSPCODE=?) a,H_LABTESTPACKAGEITEM b WHERE a.chkid=b.testid and b.ENTITYCODE=? and PACKAGEID=? UNION ALL SELECT 'TOTAL PACKAGE CHARGE' PACKAGE,'' PACKAGEID,'' TESTID,'' TESTDESC,'' REMARKS,'' ENTITYCODE,'' LABTYPE,(MAX (NVL(ITEMORDER,0))+1) ITEMORDER, SUM(RATE1) RATE1,SUM(RATE2) RATE2,SUM(RATE3) RATE3,SUM(RATE4) RATE4,SUM(RATE5) RATE5 FROM (SELECT chkid,parameter AS PACKAGE,COST RATE1,COST2 RATE2,COST3 RATE3,COST4 RATE4,COST5 RATE5 FROM BIOMASTER WHERE HOSPCODE=? UNION ALL SELECT chkid,testname AS PACKAGE,COST RATE1,COST2 RATE2,COST3 RATE3,COST4 RATE4,COST5 RATE5 FROM BACTLABMASTER WHERE HOSPCODE=?) a,H_LABTESTPACKAGEITEM b WHERE a.chkid=b.testid AND b.ENTITYCODE=? AND PACKAGEID=? ORDER BY ITEMORDER ASC";
        try
        {
            cmd = new OleDbCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ENTITYCODE", package.EntityCode);
            cmd.Parameters.AddWithValue("@ENTITYCODE", package.EntityCode);
            cmd.Parameters.AddWithValue("@ENTITYCODE", package.EntityCode);
            cmd.Parameters.AddWithValue("@PACKAGEID", package.PackageId);
            cmd.Parameters.AddWithValue("@ENTITYCODE", package.EntityCode);
            cmd.Parameters.AddWithValue("@ENTITYCODE", package.EntityCode);
            cmd.Parameters.AddWithValue("@ENTITYCODE", package.EntityCode);
            cmd.Parameters.AddWithValue("@PACKAGEID", package.PackageId);
            da = new OleDbDataAdapter(cmd);
            da.Fill(dt);

            cmd.Dispose();
            da.Dispose();
        }
        catch (Exception ex)
        {
            dt = null;
        }
        finally
        {
            if (da != null) da.Dispose();
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }
    public bool InsertPackageItem(HMSLabPackage package)
    {
        string sql = "";
        if (package.Status.Equals("Save"))
        {
            sql = "INSERT INTO H_LABTESTPACKAGEITEM(LABTYPE,TESTDESC,REMARKS,TESTID,ITEMORDER,PACKAGEID,ENTRYBY,ENTRYON,ENTITYCODE) VALUES(?,?,?,?,?,?,?,SYSDATE,?)";
        }
        if (package.Status.Equals("Update"))
        {
            sql = "Update H_LABTESTPACKAGEITEM SET LABTYPE=?,TESTDESC=?,REMARKS=?,ENTRYON=SYSDATE,TESTID=?,ITEMORDER=? WHERE PACKAGEID=? AND TESTID=?";
        }
        OleDbCommand cmd = new OleDbCommand(sql, conn);
        try
        {
            cmd.Parameters.AddWithValue("@LABTYPE", package.LabType);
            cmd.Parameters.AddWithValue("@TESTDESC", package.PackageDesc);
            cmd.Parameters.AddWithValue("@REMARKS", package.Remarks);
            cmd.Parameters.AddWithValue("@TESTID", package.ItemId);
            cmd.Parameters.AddWithValue("@ITEMORDER", package.Order);
            cmd.Parameters.AddWithValue("@vPACKAGEID", package.PackageId);
            if (package.Status.Equals("Update"))
            {
                cmd.Parameters.AddWithValue("@TESTID", package.ItemId);
            }
            else
            {
                cmd.Parameters.AddWithValue("@ENTRYBY", package.UserId);
                cmd.Parameters.AddWithValue("@ENTITYCODE", package.EntityCode);
            }
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
        }
        catch (Exception ex)
        {
            return false;
        }
        finally
        {
            if (cmd != null) cmd.Dispose();
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return true;
    }

}