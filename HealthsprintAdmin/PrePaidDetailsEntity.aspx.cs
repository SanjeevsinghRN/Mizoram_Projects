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

public partial class hConnect_PrePaidDetailsEntity : System.Web.UI.Page
{

    OracleConnection conn = new OracleConnection(ConfigurationManager.ConnectionStrings["OracleConn"].ConnectionString);
    
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] == null)
        {
            Response.Redirect("~/hConnect/LoginPPN.aspx");
        }
        else
        {
            if (!IsPostBack)
            {
                string userRole = Session["userRole"].ToString();

                if (userRole.Contains("HS Power User") || userRole.Contains("Super"))
                {
                    FillGridView();
                }
                else
                {
                    Response.Redirect("~/hConnect/LoginPPN.aspx");
                }
            }
        }
    }

    private void FillGridView()
    {
        try
        {
            string entitycode = Convert.ToString(Request.QueryString["entitycode"]);
            string platform = Convert.ToString(Request.QueryString["platform"]);
            string entityname = Convert.ToString(Request.QueryString["entityname"]);

            if (platform.Length > 0 && entitycode.Length > 0)
            {
                if (Helper.CheckBlackList(platform))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Invalid Platform !!');window.close();", true);
                }
                else if (Helper.CheckBlackList(entitycode))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Invalid Entity !!');window.close();", true);
                }
                else
                {                    
                    LblEntity_Platform.Text = entityname + "_" + platform;

                    string sqlQuery = "SELECT STARTDATE,ENDDATE,CASEVOLUME,PRICE,CREATEDON FROM SERVICEMODEL WHERE ENTITYCODE=:ENTITYCODE AND PLATFORM=:PLATFORM";
                    OracleCommand cmd = new OracleCommand(sqlQuery, conn);
                    cmd.Parameters.Add(new OracleParameter("@ENTITYCODE", entitycode));
                    cmd.Parameters.Add(new OracleParameter("@PLATFORM", platform));

                    OracleDataAdapter oda = new OracleDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    oda.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        string sDate = Convert.ToString(dt.Rows[0].ItemArray.GetValue(0));
                        string eDate = Convert.ToString(dt.Rows[0].ItemArray.GetValue(1));
                        string caseVol = Convert.ToString(dt.Rows[0].ItemArray.GetValue(2));
                        string price = Convert.ToString(dt.Rows[0].ItemArray.GetValue(3));
                        string createdon = Convert.ToString(dt.Rows[0].ItemArray.GetValue(4));

                        char[] ch = new char[] { '|' };
                        string[] sDateArr = sDate.Split(ch);
                        int cnt = sDateArr.Length - 1;

                        string[] eDateArr = eDate.Split(ch);
                        string[] caseVolArr = caseVol.Split(ch);
                        string[] priceArr = price.Split(ch);
                        string[] createdonArr = createdon.Split(ch);

                        DataTable newdt = dt.Clone();
                        DataRow dr = null;

                        for (int i = 0; i < cnt; i++)
                        {
                            dr = newdt.NewRow();

                            dr["STARTDATE"] = Convert.ToString(sDateArr[i]);
                            dr["ENDDATE"] = Convert.ToString(eDateArr[i]);
                            dr["CASEVOLUME"] = Convert.ToString(caseVolArr[i]);
                            dr["PRICE"] = Convert.ToString(priceArr[i]);
                            dr["CREATEDON"] = Convert.ToString(createdonArr[i]);

                            newdt.Rows.Add(dr);
                        }

                        GVServModel.DataSource = newdt;
                        GVServModel.DataBind();
                    }

                    conn.Close();
                    oda.Dispose();
                    cmd.Dispose();
                }
            }
        }
        finally
        {
            if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }
        }
    }

}
