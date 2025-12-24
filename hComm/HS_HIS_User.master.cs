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

public partial class HS_Hosp_User : System.Web.UI.MasterPage
{
    string HSlogo = "../images/logo.png";
    string HSstyle = "../StyleHIS.css";
    string HSinnerban = "../images/innerban.jpg";
    int w0 = 110;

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
                a_Employee.Visible = false;

                string entityType = Session["entitytype"].ToString();
                if (entityType != "H")
                {
                    Response.Redirect("~/hConnect/LoginPPN.aspx");
                }
                else
                {
                    string userrole = Session["userRole"].ToString();
                    if (userrole.Contains("Consultant"))
                    {
                        TR_BioLab.Visible = false;
                        //TR_Micro.Visible = false;
                        TR_Path.Visible = false;
                        TR_Blood.Visible = false;
                        TR_Pharma.Visible = false;
                        TR_Bill.Visible = false;
                        TR_FrontDesk.Visible = false;
                        TR_CustFeed.Visible = false;
                    }
                    else if (userrole.Contains("Nurse"))
                    {
                        TR_BioLab.Visible = false;
                        //TR_Micro.Visible = false;
                        TR_Path.Visible = false;
                        TR_Blood.Visible = false;
                        TR_Pharma.Visible = false;
                        TR_Bill.Visible = false;

                    }
                    else if (userrole.Contains("FrontDesk") || userrole.Contains("Scheduler"))
                    {
                        TR_OT.Visible = false;
                        TR_BioLab.Visible = false;
                        //TR_Micro.Visible = false;
                        TR_Path.Visible = false;
                        TR_Blood.Visible = false;
                        TR_Pharma.Visible = false;
                        TR_Bill.Visible = false;

                    }
                    else if (userrole.Contains("Finance"))
                    {
                        TR_OT.Visible = false;
                        TR_BioLab.Visible = false;
                        //TR_Micro.Visible = false;
                        TR_Path.Visible = false;
                        TR_Blood.Visible = false;
                        TR_Pharma.Visible = false;
                        TR_FrontDesk.Visible = false;
                        TR_Ward.Visible = false;
                        TR_DocBench.Visible = false;
                    }
                    else if (userrole.Contains("Pharma"))
                    {
                        TR_OT.Visible = false;
                        TR_BioLab.Visible = false;
                        //TR_Micro.Visible = false;
                        TR_Path.Visible = false;
                        TR_Blood.Visible = false;
                        //TR_Pharma.Visible = false;
                        TR_Bill.Visible = false;
                        TR_FrontDesk.Visible = false;
                        TR_Ward.Visible = false;
                        TR_DocBench.Visible = false;
                        TR_CustFeed.Visible = false;

                    }
                    else if (userrole.Contains("Lab"))
                    {
                        TR_OT.Visible = false;
                        TR_Pharma.Visible = false;
                        TR_Bill.Visible = false;
                        TR_FrontDesk.Visible = false;
                        TR_Ward.Visible = false;
                        TR_DocBench.Visible = false;
                        TR_CustFeed.Visible = false;
                    }

                    GetUserDetails();
                }

                if (Session["logo"] != null)
                {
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
                            hConStyle.Href = "../" + Session["style"].ToString();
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
                            hConInnerban.Src = "../images/" + Session["innerban"].ToString();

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

}