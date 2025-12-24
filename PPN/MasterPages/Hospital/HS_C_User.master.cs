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
using System.IO;
public partial class HS_Hosp_User : System.Web.UI.MasterPage
{
    string HSlogo = "../../../images/logo.png";
    string HSstyle = "../../../StyleC.css";
    string HSinnerban = "../../../images/innerban.jpg";
    int w0 = 125;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] == null)
        {
            Response.Redirect("../../../UserManagement/HS_Gen_Login.aspx");
        }        
        
        if (!IsPostBack)
        {
            string entityType = Session["entitytype"].ToString();
            if ((entityType == "C") || ((entityType == "T")))
            { }
            else
            { Response.Redirect("../../../UserManagement/HS_Gen_Login.aspx"); }
            //if (entityType != "C")

            //{ Response.Redirect("../../../home.aspx"); }
            
            if (Session["logo"] != null)
            {
                if (Session["logo"].ToString().Length > 3)
                {
                    string imageloc = Server.MapPath("~/images_hcon") + "/" + Session["logo"].ToString();
                    if (File.Exists(imageloc))
                    {                       
                        hconlogo.Src = "../../../images_hcon/" + Session["logo"].ToString();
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
                        hconlogo.Src = HSlogo;
                    }
                }
                else
                {
                    hconlogo.Src = HSlogo;
                }
            }
            else
            {
                hconlogo.Src = HSlogo;
            }

            if (Session["style"] != null)
            {
                if (Session["style"].ToString().Length > 3)
                {
                    if (File.Exists(Server.MapPath("~/") + Session["style"].ToString()))
                    {
                        hConStyle.Href = "../../../" + Session["style"].ToString();
                    }
                    else
                    {
                        hConStyle.Href = HSstyle;
                    }
                }
                else
                {
                    hConStyle.Href = HSstyle;
                }
            }
            else
            {
                hConStyle.Href = HSstyle;
            }
            if (Session["innerban"] != null)
            {
                if (Session["innerban"].ToString().Length > 3)
                {
                    if (File.Exists(Server.MapPath("~/images/") + Session["innerban"].ToString()))
                    {
                        hConInnerban.Src = "../../../images/" + Session["innerban"].ToString();
                        
                    }
                    else
                    {
                        hConInnerban.Src = HSinnerban;
                    }                    
                }
                else
                {
                    hConInnerban.Src = HSinnerban;
                }
            }
            else
            {
                hConInnerban.Src = HSinnerban;
            }
            

            GetUserDetails();
            GetNewsFromDB();
            if (entityType == "T")
            {
                A_HMOReq.Visible = false;
            }
            string userRole = Session["userRole"].ToString();
            if (userRole != "FinanceManager")
            {
                TR_ePayment.Visible = false;
                TR_PackageRate.Visible = false;
            }
        }
        
    }
    private void GetUserDetails()
    {
        usernamelbl.Text = Session["userName"].ToString();
        rolenamelbl.Text = Session["userRole"].ToString();
        lastloggedinlbl.Text = Session["LastLoginTime"].ToString();
        currenttimelbl.Text = Session["currentlogintime"].ToString();
        hospitalnamelbl.Text = Session["entityName"].ToString();
    }
   
    
    protected void LogoutLink_Click(object sender, EventArgs e)
    {

    }

    private void GetNewsFromDB()
    {
        DataTable TPANewsDT = (DataTable)Application["NewsCORP"];
        string strScrolling = "";
        HtmlTableCell cellScrolling = new HtmlTableCell();
        strScrolling = "<Marquee OnMouseOver='this.stop();' OnMouseOut='this.start();' direction='up'  align='center' scrollamount='1'  width='150px' height='150px'>";
        foreach (DataRow dr in TPANewsDT.Rows)
        {
           strScrolling = strScrolling + "<a href='#' OnClick=" + "javascript:window.open('../../../newsDetail.aspx?NewsId=" + dr[0].ToString() + "','NewsDetail','width=700,height=400;toolbar=no;');" + "><font  face='tahoma' size='2' color='#ffffff'>" + dr[1].ToString() + "</a>&nbsp;&nbsp;</font><br><br>";

        }
        strScrolling = strScrolling + "</Marquee>";
        cellScrolling.InnerHtml = strScrolling;
        rowScrolling.Cells.Add(cellScrolling);

    }
}
