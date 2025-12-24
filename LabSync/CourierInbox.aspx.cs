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
using System.IO;
using System.Data.OleDb;

public partial class LabSync_CourierInbox : System.Web.UI.Page
{
    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
    string defaultlogo = "../images/logo.png";
    int w0 = 125;

    protected void Page_Load(object sender, EventArgs e)
    {

        if (Session["userid"] == null)
        {
            Server.Transfer("LoginSync.aspx");
            //   Response.Redirect("LoginSync.aspx");
        }
        else
        {
            if (!IsPostBack)
            {
                LblUserName.Text = Session["userid"].ToString();
                //string userRole = Session["userrole"].ToString().Trim();

                string entitytype = Session["entitytype"].ToString();
                string entitycode = Session["entitycode"].ToString();
                if (entitytype != "HS")
                {
                    if (Session["logo"] == null)
                    {
                        GetEntityLogoAndStyle(entitycode);
                    }
                    if (Session["logo"].ToString().Length > 3)
                    {
                        string imageloc = Server.MapPath("~/images_hcon") + "/" + Session["logo"].ToString();
                        if (File.Exists(imageloc))
                        {
                            hconlogo.Src = "../images_hcon/" + Session["logo"].ToString();
                            System.Drawing.Image Image1 = System.Drawing.Image.FromFile(imageloc);

                            double h1 = Image1.PhysicalDimension.Height;
                            double w1 = Image1.PhysicalDimension.Width;

                            double ratio = h1 / w1;

                            if (w1 > w0)
                            {
                                w1 = w0;
                                h1 = ratio * w0;
                            }
                            if (h1 > w0)
                            {
                                h1 = w0;
                                w1 = 1 / ratio * w0;
                            }

                            hconlogo.Width = Convert.ToInt32(w1);
                            hconlogo.Height = Convert.ToInt32(h1);
                        }
                        else
                        {
                            hconlogo.Src = defaultlogo;
                        }

                    }
                    else
                    {
                        hconlogo.Src = defaultlogo;
                    }

                }
                else
                {
                    hconlogo.Src = defaultlogo;
                }
            }
        }
    }

    private void GetEntityLogoAndStyle(string entitycode)
    {
        try
        {
            string cachekey = entitycode + "LogoStyle";
            DataTable dt = new DataTable();
            if (Cache[cachekey] == null)
            {
                string sql = "SELECT * FROM ENTITY_LOGO where entitycode=:ventitycode";
                OleDbCommand cmd = new OleDbCommand(sql, conn);
                cmd.Parameters.AddWithValue("@ventitycode", entitycode);
                OleDbDataAdapter adpt = new OleDbDataAdapter(cmd);
                adpt.Fill(dt);
                Cache.Insert(cachekey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
            }
            else
            {
                dt = (DataTable)Cache[cachekey];
            }

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                Session["logo"] = dr["LOGO"].ToString();
                Session["style"] = dr["STYLESHEET"].ToString();
                Session["innerban"] = dr["INNERBAN"].ToString();
            }
            else
            {
                Session["logo"] = "";
                Session["style"] = "";
                Session["innerban"] = "";
            }
        }
        catch (Exception ex)
        {
            Session["logo"] = "";
            Session["style"] = "";
            Session["innerban"] = "";
        }

    }
}
