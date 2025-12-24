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

public partial class HS_Hosp_Admin : System.Web.UI.MasterPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
           if (Session["userid"] == null)
            {
                Response.Redirect("../home.aspx");
            }

           string entityType = Session["entitytype"].ToString();

           // if (entityType != "HS")
           //{
           //     Response.Redirect("../home.aspx");
           //}

           if (!IsPostBack)
           {
               GetUserDetails();
           }
        }

        private void GetUserDetails()
        {
            usernamelbl.Text = Session["userName"].ToString();
            rolenamelbl.Text = Session["userRole"].ToString();
            lastloggedinlbl.Text = Session["LastLoginTime"].ToString();
            currenttimelbl.Text = Session["currentlogintime"].ToString();
            tpanamelbl.Text = Session["Entityname"].ToString();
        }
   




        protected void Menu3_MenuItemClick(object sender, MenuEventArgs e)
        {

        }
   
}
