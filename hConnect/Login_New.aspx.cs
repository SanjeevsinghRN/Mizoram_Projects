using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class hConnect_Login_New : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        FillCapctha();
    }

    protected void Ddl_AuthMode_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

    protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
    {

    }

    protected void Submit1_Click(object sender, EventArgs e)
    {

    }

    protected void Rbl_LoginAs_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

    protected void btn_Generate_Click(object sender, EventArgs e)
    {

    }

    protected void btnRefreshCaptcha_Click(object sender, EventArgs e)
    {

    }
    void FillCapctha()
    {
        try
        {
            Random random = new Random();
            //string combination = "23456789ABCDEFGHJKLMNPQRSTUVWXYZabcdefghjkmnpqrstuvwxyz";
            string combination = "23456789ABCDEFGHJKLMNPQRSTUVWXYZ";
            StringBuilder captcha = new StringBuilder();
            for (int i = 0; i < 4; i++)
                captcha.Append(combination[random.Next(combination.Length)]);
            Session["captcha"] = captcha.ToString();
           // txtValidateCaptcha.Value = captcha.ToString();
            imgCaptcha.ImageUrl = "../Payer/GenerateCaptcha.aspx?" + DateTime.Now.Ticks.ToString();
        }
        catch
        {

            throw;
        }
    }
}