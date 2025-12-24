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
using System.Drawing;
using System.Data.OleDb;

public partial class hConnect_HconMisHospBarHistogram : System.Web.UI.Page
{    

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {

        }
        //<add name="OracleConn" connectionString="Data Source=(DESCRIPTION=(ADDRESS_LIST=(ADDRESS=(PROTOCOL=TCP)(HOST=192.168.1.24)(PORT=1521)))(CONNECT_DATA=(SERVER=DEDICATED)(SERVICE_NAME=orcl2)));User Id=hsprint;Password=hsprint; Min Pool Size=10; Max Pool Size=200; Connection Lifetime=120;Connection Timeout=60;Incr Pool Size=5; Decr Pool Size=2"
      //  Driver={mysql};Server=<host>.<domain>;PORT=3306;UI D=myDBUser;PWD=myDBPwd;OPTION=16386;  

        //"Provider=MySQLProv;Data Source=myDBname;User Id=myDBUser;Password=myDBPwd"

        string connstr = "Provider=MySQLProv;Data Source=hsprint;User Id=hsprint;Password=health";

        string sql = "select * from testtab";

        OleDbConnection conn = new OleDbConnection(connstr);
        OleDbDataAdapter adpt = new OleDbDataAdapter(sql, conn);
        DataTable dt = new DataTable();
        adpt.Fill(dt);

        if (dt.Rows.Count > 0)
        {
            DataRow drow = dt.Rows[0];
            Response.Write(drow["name"].ToString());
        }

    }
    
}