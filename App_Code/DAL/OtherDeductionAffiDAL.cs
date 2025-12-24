using System;
using System.Data;
using System.Data.OleDb;
using System.Configuration;

public class OtherDeductionAffiDAL
{
    #region PRIVATE FIELDS
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    #endregion

    public OtherDeductionAffiDAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }

    #region PUBLIC METHODS
    
    public DataTable getZoneGroup(string entitycode)
    {
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        OleDbCommand cmd = null;
        try
        {
            string str = "SELECT Z.ZONEGROUPNAME,ZA.ZONEGROUPID FROM ZONEGROUPZONEAFFILIATION ZA "
            +" INNER JOIN ZONEGROUPMASTER Z ON Z.ZONEGROUPID= ZA.ZONEGROUPID  AND ZA.ENTITYCODE=? GROUP BY "
            +" Z.ZONEGROUPNAME,ZA.ZONEGROUPID ";

            cmd = new OleDbCommand(str, conn);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);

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
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public void SaveOtherDeductionAffi(OtherdeductionAffiBO ObjOtherdeductionAffiBO)
    {
        OleDbCommand cmd = null;
        try
        {
            string sql = string.Empty;

            sql = "INSERT INTO ZONEGROUPPAYEEACCAFF (ENTITYCODE,BANKCODE,PAYEEACCOUNTNO,DEDUCTIONTYPE,"
                + " ZONEGROUP,UPDATEDBY,UPDATEDON) VALUES (?,?,?,?,?,?,SYSDATETIME())";
            cmd = new OleDbCommand(sql, conn);

            cmd.Parameters.AddWithValue("vENTITYCODE", ObjOtherdeductionAffiBO.Entitycode);
            cmd.Parameters.AddWithValue("vBANKCODE", ObjOtherdeductionAffiBO.BankCode);
            cmd.Parameters.AddWithValue("vPAYEEACCOUNTNO", ObjOtherdeductionAffiBO.AccoNo);
            cmd.Parameters.AddWithValue("vDEDUCTIONTYPE", ObjOtherdeductionAffiBO.Deductiontype);
            cmd.Parameters.AddWithValue("vZONEGROUP", ObjOtherdeductionAffiBO.Zonegroup);
            cmd.Parameters.AddWithValue("vUPDATEDBY", ObjOtherdeductionAffiBO.UpdatedBy);
            //cmd.Parameters.AddWithValue("vRefNoPrefix", ObjOtherdeductionAffiBO.RefNoPrefix);
            
            conn.Open();
            cmd.ExecuteNonQuery();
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
      
    }

    public DataTable FillOtherDeductionAffi(string entitycode)
    {
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        OleDbCommand cmd = null;
        try
        {
            string str = "Select distinct PAYEE, zg.DeductionType ,STUFF(( SELECT ', ' + ZGM.ZONEGROUPNAME"
            + " AS [text()] FROM ZoneGroupPayeeAccAff SUB inner join PAYEETAXACCOUNT  P on "
            +" P.entitycode=sub.entitycode and p.BANKCODE=sub.BANKCODE and p.ACCNO= SUB.PayeeAccountNo "
            +" LEFT OUTER JOIN ZONEGROUPMASTER ZGM ON SUB.ZoneGroup = ZGM.ZONEGROUPID AND SUB.entityCode = "
            +" ZGM.entityCode WHERE SUB.DeductionType = zg.DeductionType AND SUB.BANKCODE = zg.BANKCODE AND "
            +" SUB.PayeeAccountNo = zg. PayeeAccountNo FOR XML PATH('')), 1, 1, '' ) Zones , "
            +" zg.UpdatedBy, ((SELECT MAX(UpdatedOn) FROM ZoneGroupPayeeAccAff MAXD WHERE MAXD.DeductionType "
            +" = zg.DeductionType AND MAXD.BANKCODE = zg.BANKCODE AND MAXD.PayeeAccountNo = zg. PayeeAccountNo)) "
            +" as UPDATEDTIME from ZoneGroupPayeeAccAff zg inner Join PAYEETAXACCOUNT p on p.entitycode= "
            +" zg.entitycode  and p.BANKCODE = zg.BANKCODE and zg.PayeeAccountNo= p.ACCNO left join "
            +" ProviderDeductionTypeAff c on c.entitycode= zg.entitycode and c.DeductionType= zg.DeductionType "
            +" where zg.entitycode =? order by UPDATEDTIME";

            cmd = new OleDbCommand(str, conn);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);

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
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable getAffiliatedDeduction(string entitycode,  string deductionType)
    {
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        OleDbCommand cmd = null;
        try
        {
            string str = " SELECT BANKCODE,PayeeAccountNo, ZONEGROUP,DEDUCTIONTYPE FROM  ZONEGROUPPAYEEACCAFF "
            + " WHERE ENTITYCODE=?  and DeductionType=?";

            cmd = new OleDbCommand(str, conn);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            //cmd.Parameters.AddWithValue("@bankcode", Bankcode);
            //cmd.Parameters.AddWithValue("@accno", accno);
            cmd.Parameters.AddWithValue("@deductionType", deductionType);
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
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public DataTable getAllAffiliatedDeduction(string entitycode)
    {
        OleDbDataAdapter adpt = null;
        DataTable dt = null;
        OleDbCommand cmd = null;
        try
        {
            string str = " SELECT BANKCODE,PayeeAccountNo, ZONEGROUP,DEDUCTIONTYPE FROM  ZONEGROUPPAYEEACCAFF "
            + " WHERE ENTITYCODE=?";// and BANKCODE =? and PayeeAccountNo=? and DeductionType =?";

            cmd = new OleDbCommand(str, conn);
            cmd.Parameters.AddWithValue("@entitycode", entitycode);
            //cmd.Parameters.AddWithValue("@bankcode", bankcode);
            //cmd.Parameters.AddWithValue("@accno", accno);
            //cmd.Parameters.AddWithValue("@deductionType", deductionType);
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
            if (cmd != null)
            {
                cmd.Dispose();
            }
            if (adpt != null)
            {
                adpt.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
        return dt;
    }

    public void DeleteAffiliatedDeduction(OtherdeductionAffiBO ObjOtherdeductionAffiBO)
    {
        OleDbCommand cmd = null;
        try
        {
            string sql = string.Empty;

            sql = "DELETE FROM ZONEGROUPPAYEEACCAFF WHERE ENTITYCODE=? AND BANKCODE=? AND PAYEEACCOUNTNO=? and DEDUCTIONTYPE =? ";
            cmd = new OleDbCommand(sql, conn);

            cmd.Parameters.AddWithValue("vENTITYCODE", ObjOtherdeductionAffiBO.Entitycode);
            cmd.Parameters.AddWithValue("vBANKCODE", ObjOtherdeductionAffiBO.BankCode);
            cmd.Parameters.AddWithValue("vPAYEEACCOUNTNO", ObjOtherdeductionAffiBO.AccoNo);
            cmd.Parameters.AddWithValue("vDEDUCTIONTYPE", ObjOtherdeductionAffiBO.Deductiontype);

            conn.Open();
            cmd.ExecuteNonQuery();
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
      
    }

    #endregion
}
