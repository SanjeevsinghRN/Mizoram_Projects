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
public class IdCardRemoveImage : System.Web.Services.WebService 
{
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
    public IdCardRemoveImage () 
    {
    }

    [WebMethod]
    [ScriptMethod(UseHttpGet = true)]

    public string removeImage(string TemplateId, string BtnName)
    {
        string execStatus = "Failed";
        string query = string.Empty;
        if (BtnName == "Front")
        {
            query = "UPDATE IDCARD_TEMPLATE_FORMAT SET FRONTIMAGE_NAME =? WHERE IDCTEMPLATEID=?";
        }
        else if (BtnName == "Back")
        {
            query = "UPDATE IDCARD_TEMPLATE_FORMAT SET BACKIMAGE_NAME =? WHERE IDCTEMPLATEID=?";
        }
        else if (BtnName == "Logo1")
        {
            query = "UPDATE IDCARD_TEMPLATE_FORMAT SET LOGO1_NAME =? WHERE IDCTEMPLATEID=?";
        }
        else if (BtnName == "Logo2")
        {
            query = "UPDATE IDCARD_TEMPLATE_FORMAT SET  LOGO2_NAME=? WHERE IDCTEMPLATEID=?";
        }
        else if (BtnName == "Logo3")
        {
            query = "UPDATE IDCARD_TEMPLATE_FORMAT SET LOGO3_NAME =? WHERE IDCTEMPLATEID=?";
        }
        OleDbCommand cmd = new OleDbCommand(query, conn);
        cmd.Parameters.AddWithValue("@p_ImageName", "");
        cmd.Parameters.AddWithValue("@p_TemplateId", TemplateId);
        conn.Open();
        cmd.ExecuteNonQuery();
        conn.Close();
        execStatus = "Success";
        return execStatus;
    }




    
}

