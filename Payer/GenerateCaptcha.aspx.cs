using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

public partial class Payer_GenerateCaptcha : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            Response.Clear();
            int width = 220, height = 70;
            Bitmap bmp = new Bitmap(width, height);
            Graphics g = Graphics.FromImage(bmp);

            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White); // clean white background

            Random rand = new Random();

            // Simulate dot noise like your uploaded image
            for (int i = 0; i < 400; i++)
            {
                int x = rand.Next(width);
                int y = rand.Next(height);
                bmp.SetPixel(x, y, Color.FromArgb(rand.Next(120, 200), 100, 130, 255));
            }

            // Add blue curved wave line
            using (Pen wavePen = new Pen(Color.FromArgb(100, 100, 180), 2))
            {
                Point[] wavePoints = new Point[width];
                for (int i = 0; i < width; i++)
                {
                    int y = (int)(20 * Math.Sin((i + rand.Next(3)) * Math.PI / 40)) + height / 2;
                    wavePoints[i] = new Point(i, y);
                }
                g.DrawCurve(wavePen, wavePoints, 1.8f);
            }

            // Generate or fallback CAPTCHA
            string captcha = Session["captcha"] != null ? Session["captcha"].ToString() : "YR890";
            string[] fonts = { "Arial", "Verdana", "Georgia", "Tahoma", "Courier New" };
            Color textColor = Color.FromArgb(50, 70, 200);

            int charX = 20;
            for (int i = 0; i < captcha.Length; i++)
            {
                using (Font font = new Font(fonts[rand.Next(fonts.Length)], 32 + rand.Next(2, 6), FontStyle.Bold))
                using (SolidBrush brush = new SolidBrush(textColor))
                {
                    g.TranslateTransform(charX, 20 + rand.Next(5));
                    g.RotateTransform(rand.Next(-25, 25));
                    g.DrawString(captcha[i].ToString(), font, brush, 0, 0);
                    g.ResetTransform();
                }
                charX += 35;
            }

            // Output as PNG
            Response.ContentType = "image/png";
            bmp.Save(Response.OutputStream, ImageFormat.Png);

            g.Dispose();
            bmp.Dispose();
        }
        catch (Exception ex)
        {
            Response.Write("Error generating CAPTCHA: " + ex.Message);
        }
    }


}