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

public partial class CGHS_IndentLetter : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        #region LOGO
        UploadLogoStyleBAL objUploadLogo = new UploadLogoStyleBAL();
        int w0 = 150;
        string defaultlogo = "../images/logo.png";
        string defaultStyle = "../Stylehcon.css";
        string entitycode = Convert.ToString(Session["entitycode"]);
        if (Session["logo"] == null)
        {
            objUploadLogo.GetEntityLogoAndStyle(entitycode);
        }

        if (Session["logo"].ToString().Length > 3)
        {
          
            string imageloc = Server.MapPath("~/images_hcon") + "/" + Session["logo"].ToString();
            if (File.Exists(imageloc))
            {
                logo.Src = "../images_hcon/" + Session["logo"].ToString();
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

                logo.Width = Convert.ToInt32(w1);
                logo.Height = Convert.ToInt32(h1);
            }
            else
            {
                logo.Src = defaultlogo;
            }

        }
        else
        {
            logo.Src = defaultlogo;
        }

        if (Session["style"].ToString().Length > 3)
        {
            if (File.Exists(Server.MapPath("~/") + Session["style"].ToString()))
            {
                hConStyle.Href = "../" + Session["style"].ToString();
            }
            else
            {
                hConStyle.Href = defaultStyle;
            }
        }
        else
        {
            hConStyle.Href = defaultStyle;
        }
        #endregion
    }
}
