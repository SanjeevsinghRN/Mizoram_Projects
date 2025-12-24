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
public class IdCardTemplateAvailability 
{
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
    public IdCardTemplateAvailability ()
    {

    }
    [WebMethod]
    [ScriptMethod(UseHttpGet = true)]
    public string getTemplateAvailability(string InsTpa, string PolicyProduct,string Entitycode)
    {
        string strAvailability = "0";
        string query = "SELECT COUNT(*) FROM IDCARD_TEMPLATE_FORMAT WHERE INSURANCE_ID=? AND POLICYPRODUCT_ID=? AND ENTITYCODE=?";
        OleDbCommand cmd = new OleDbCommand(query, conn);
        cmd.Parameters.AddWithValue("@p_IdTempIsurance", InsTpa);
        cmd.Parameters.AddWithValue("@p_IdTempPolicy", PolicyProduct);
        cmd.Parameters.AddWithValue("@p_Entitycode", Entitycode);
        OleDbDataReader read = null;
        conn.Open();
        read = cmd.ExecuteReader();
        if (read.Read())
        {
            strAvailability = read[0].ToString();
        }
        conn.Close();
        return strAvailability;
    }

   
    
   
}

