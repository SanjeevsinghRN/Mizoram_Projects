using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using Oracle.ManagedDataAccess.Client;
public partial class LabSync_ManageEntity : System.Web.UI.Page
{
    OracleConnection conn = new OracleConnection(ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString);
    int cachexp = 5;
    protected void Page_Load(object sender, EventArgs e)
    {
        
            Lblmsg.Text = "";
            ObjectDataSource1.SelectMethod = "Select";
            ObjectDataSource1.TypeName = "PowerEntityInbox";
            GridEntity.DataSourceID = "ObjectDataSource1";
            if (!IsPostBack)
            {
                if (Convert.ToString(Session["msg"]).Length>3)
                {
                    Lblmsg.Text = Session["msg"].ToString();
                    Session["msg"] = "";
                }   

                
            }

        
    }

    private void FillEntitydetails()
    {
        string conquery = "";
        string entitycode = Convert.ToString(Session["entitycode"]);
        string userRole = Session["userrole"].ToString().Trim();
        string serachkey = Textsearch.Text.Trim().ToLower();
        
        if (serachkey.Contains("'"))
        {
            serachkey = serachkey.Replace("'", "''");
        }

        string query_main = "";

        if (userRole.Contains("Power User"))
        {
            if (!userRole.Contains("HS"))
            {
                conquery = " and CREATEDBY=:vCREATEDBY ";     
                //conquery = " and (CREATEDBY=:vCREATEDBY OR ENTITYCODE=:vCREATEDBY1)";                
            }
        }

        if (serachkey.Length > 2)
        {
            conquery = conquery + " and ( LOWER(ENTITYNAME) like '%'||:param1||'%' or LOWER(ENTITYCODE) like '%'||:param2||'%' OR LOWER(LOC) like '%'||:param3||'%' OR LOWER(ENTITYTYPE_DISPLAY) like '%'||:param4||'%'  OR LOWER(PHONE1) like '%'||:param5||'%'  OR LOWER(EMAIL) like '%'||:param6||'%') ";
        }
        if (userRole.Contains("LabSync Power User"))
        {
            query_main = "SELECT ENTITYCODE,ENTITYNAME,ENTITYTYPE,(case(substr(ENTITYCODE,0,2)) when 'L_' Then 'Lab' when 'V_' THEN 'Vendor' END) ENTITYTYPE_DISPLAY,LOC,PHONE1,EMAIL FROM power_entityview WHERE (substr(ENTITYCODE,0,2) ='L_'  OR substr(ENTITYCODE,0,2) ='V_') and entitycode IS NOT NULL";
        }
        else
        {
            query_main = "SELECT ENTITYCODE,ENTITYNAME,ENTITYTYPE,ENTITYTYPE_DISPLAY,LOC,PHONE1,EMAIL FROM power_entityview WHERE entitycode IS NOT NULL";
        }
        
        query_main = query_main + conquery + " order by ENTITYNAME asc";
        OracleCommand cmd = new OracleCommand(query_main, conn);
        if (userRole.Contains("Power User"))
        {
            if (!userRole.Contains("HS"))
            {
                cmd.Parameters.Add("@vCREATEDBY", entitycode);
                //cmd.Parameters.AddWithValue("@vCREATEDBY1", entitycode);           
            }
        }
        if (serachkey.Length > 2)
        {
            cmd.Parameters.Add("@param1", serachkey);
            cmd.Parameters.Add("@param2", serachkey);
            cmd.Parameters.Add("@param3", serachkey);
            cmd.Parameters.Add("@param4", serachkey);
            cmd.Parameters.Add("@param5", serachkey);
            cmd.Parameters.Add("@param6", serachkey);
        }
        OracleDataAdapter adpt = new OracleDataAdapter(cmd);
        DataTable globalDataTable = new DataTable();
        adpt.Fill(globalDataTable);      
       
      string cachkey = Session.SessionID + "_PowerEntityIbx";//Super User Inbox
      Cache.Insert(cachkey, globalDataTable, null, DateTime.MaxValue, TimeSpan.FromMinutes(cachexp));

      if (globalDataTable.Rows.Count < 1)
      {
          Lblmsg.Text = "No Item to Show !!";
      }
      //GridEntity.DataSource = globalDataTable;
      //GridEntity.DataBind();
      //GridEntity.AllowSorting = true;
    }
    protected void Btnsearch_Click(object sender, EventArgs e)
    {
        string serachkey = Textsearch.Text.Trim();
        if (serachkey.Length > 2)
        {            
            FillEntitydetails();
        }
        else
        {
            Lblmsg.Text = "Please Enter Search input of atleast 3 Character !!";
        }
    }
}
