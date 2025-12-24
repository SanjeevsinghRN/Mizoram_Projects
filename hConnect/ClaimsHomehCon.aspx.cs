using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.IO;
using System.Drawing.Imaging;

public partial class hConnect_hConnectHome : System.Web.UI.Page
{
    string defaultlogo = "../images/logo.png";
    int w0 = 125;
    HConImageLogoBAL objHConImageLogoBAL = null;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] == null)
        {
            Server.Transfer("hConnectLogin.aspx");
        }
        if (!IsPostBack)
        {
            objHConImageLogoBAL = new HConImageLogoBAL();
            LblUserName.Text = Convert.ToString(Session["userid"]);

            string entitytype = Convert.ToString(Session["entitytype"]);
            string entitycode = Convert.ToString(Session["entitycode"]);

            if (entitytype != "HS")
            {
                try
                {
                    DataTable dtLogo = new DataTable();
                    dtLogo = objHConImageLogoBAL.SelectEntityLogo(entitycode);
                    if (dtLogo.Rows.Count >0)
                    {
                        DataRow odr = dtLogo.Rows[0];
                        string logo = odr["LOGO"].ToString().Trim();                        
                        string imageloc = Server.MapPath("~/images_hcon") + "/" + logo;

                        if (File.Exists(imageloc))
                        {
                            hconlogo.Src = "../images_hcon/" + logo;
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
                catch(Exception Ex)
                {
                }
            }
            else
            {
                hconlogo.Src = defaultlogo;
            }

        }
    }
}
