using System;
using System.Web;
using System.Data;
using System.Web.Services;
using System.Configuration;
using System.Web.Services.Protocols;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.Caching;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Web.Script.Services;


[System.Web.Script.Services.ScriptService]
public class GetMemberData  
{
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["SQLConn"].ConnectionString);
    public GetMemberData () {


    }

    [WebMethod]
    [ScriptMethod(UseHttpGet = true)]
    public string[] GetMemberDetail(string param1, string param2)
    {
        OleDbCommand cmd = null;
        OleDbCommand cmd1 = null;
        OleDbDataReader read = null;
        OleDbDataReader read1 = null;
        string[] items = new string[39];

        try
        {
            string query = "SELECT a.*,b.*,c.*,d.POLICYNAME,e.FAMILYTYPE,e.CARDTYPE,e.INSURANCE,CONVERT(VARCHAR(10),b.POLICY_CLOSEDATE,103) POLICY_CLOSEDATE1,f.ENTITYNAME CROPNAME FROM PAYER_MEMBDEMOGRAPHIC a,PAYER_MEMBMEDICAL c,PAYER_POLICY d,PAYER_MEMBPOLICY b LEFT OUTER JOIN PAYER_MEMEBRPOLICY_INFO e ON(e.POLICYNO=b.POLICYNO AND e.ENTITYCODE=?) LEFT OUTER JOIN HSENTITY_VIEW f ON( b.CORPORATE=f.ENTITYCODE AND f.ENTITYTYPE='C' ) WHERE b.POLICYTYPE=d.POLICYID AND a.MEMBERID= b.MEMBERID AND a.MEMBERID=c.MEMBERID  AND a.ENTITYCODE=? AND a.MEMBERID=?";
            cmd = new OleDbCommand(query, conn);
            cmd.Parameters.AddWithValue("@entitytype1", param2);
            cmd.Parameters.AddWithValue("@entitytype2", param2);
            cmd.Parameters.AddWithValue("@memid", param1);
            conn.Open();
            read = cmd.ExecuteReader();
            if (read.Read())
            {
                items[0] = read["MEMBERNAME"].ToString();
                if (read["ISPRIMARY"].ToString() == "Y")
                    items[1] = read["MEMBERNAME"].ToString();
                else
                {
                    string query1 = "SELECT  MEMBERNAME FROM PAYER_MEMBDEMOGRAPHIC D, PAYER_MEMBPOLICY P WHERE  D.MEMBERID = P.MEMBERID AND ISPRIMARY = 'Y' AND P.POLICYNO = ?";
                    cmd1 = new OleDbCommand(query1, conn);
                    cmd1.Parameters.AddWithValue("@vPOLICYNO", read["POLICYNO"].ToString());
                    read1 = cmd1.ExecuteReader();

                    if (read1.Read())
                    {
                        items[1] = (read1["MEMBERNAME"] == DBNull.Value ? "" : read1["MEMBERNAME"].ToString());
                    }
                    else
                    {
                        items[1] = "";
                    }
                }
                items[2] = read["POLICYNO"].ToString();
                items[3] = read["AGE"].ToString();
                items[4] = read["GENDER"].ToString();
                items[5] = read["MEMB_VILLAGE"].ToString();
                items[6] = read["MEMB_DISTRICT"].ToString();
                items[7] = read["BRANCHZONE"].ToString();
                items[8] = read["RELATIONID_EMP"].ToString();
                items[9] = read["CARDTYPE"].ToString();
                items[10] = read["FAMILYTYPE"].ToString();
                items[11] = read["INSCOMPCODE"].ToString();
                items[12] = read["MEMB_MOB"].ToString();
                items[13] = read["POLICYNAME"].ToString();
                items[14] = read["POLICYNO"].ToString();
                items[15] = read["ADDRESS"].ToString();
                items[16] = read["EMAIL"].ToString();
                items[17] = read["CITY"].ToString();
                items[18] = read["COUNTRY"].ToString();
                items[19] = read["PINCODE"].ToString();
                items[20] = read["POLICY_CLOSEDATE1"].ToString();
                items[21] = read["EMP_NO"].ToString();
                items[22] = read["STATE"].ToString();
                items[23] = read["HT"].ToString();
                items[24] = read["DIABETIC"].ToString();
                items[25] = read["HEART"].ToString();
                items[26] = read["COPD"].ToString();
                items[27] = read["STD"].ToString();
                items[28] = read["ASTHMA"].ToString();
                items[29] = read["OTHERDIS"].ToString();
                items[30] = read["ALCOHOLDRUG"].ToString();
                items[31] = read["EPILEPSY"].ToString();
                items[32] = read["CANCER"].ToString();
                items[33] = read["ARTHRITIS"].ToString();
                items[34] = read["CONGDISEASE"].ToString();
                items[35] = read["CONSANGMARRIAGE"].ToString();
                items[36] = read["SMOKING"].ToString();
                items[37] = read["CROPNAME"].ToString();
                items[38] = read["MEMBERID"].ToString();
            }
            else
            {
                items[38] = "0";
            }

        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (read != null)
            {
                read.Close();
                read.Dispose();
            }
            if (read1 != null)
            {
                read1.Close();
                read1.Dispose();
            }
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
            if (cmd != null)
                cmd.Dispose();
            
            
        }

        return items;
    }
    
}

