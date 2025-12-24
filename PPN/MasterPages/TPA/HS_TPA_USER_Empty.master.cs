using System;
using System.Data;
using System.IO;
using System.Web;
using System.Web.UI.HtmlControls;

public partial class PPN_MasterPages_TPA_HS_TPA_USER_Empty : System.Web.UI.MasterPage
{
    #region PRIVATE FIELDS
    string HSlogo = "../../../images/logo.png";
    string HSstyle = "../../../Style_glow.css";
    string HSinnerban = "../../../images/innerban.jpg";
    int w0 = 125;
    PreAuthBAL objPreAuth = new PreAuthBAL();
    UserNewsPublishBAL objUserNewsPublishBAL = new UserNewsPublishBAL();
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["userid"] == null)
            {
                Response.Redirect("~/hConnect/LoginPPN.aspx");
            }
            else
            {
                if (!IsPostBack)
                {
                    ////a_statescheme.Visible = false;
                    ////a_TnEagle.Visible = false;   TV Member New Only CMCHISTN application
                    //string entityType = Session["entitytype"].ToString();
                    //if (entityType != "T")
                    //{
                    //    Response.Redirect("~/hConnect/LoginPPN.aspx");

                    //}
                    //string userRole = Session["userRole"].ToString();
                    ////GetUserDetails();

                    //if (Session["logo"] != null)
                    //{
                    //    if (Session["logo"].ToString().Length > 3)
                    //    {
                    //        string imageloc = Server.MapPath("~/images_hcon") + "/" + Session["logo"].ToString();
                    //        if (File.Exists(imageloc))
                    //        {
                    //            hconlogo.Src = "../../../images_hcon/" + Session["logo"].ToString();
                    //            System.Drawing.Image Image1 = System.Drawing.Image.FromFile(imageloc);
                    //            double h1 = Image1.PhysicalDimension.Height;
                    //            double w1 = Image1.PhysicalDimension.Width;
                    //            double ratio = h1 / w1;

                    //            if (w1 > w0)
                    //            {
                    //                w1 = w0;
                    //                h1 = ratio * w0;
                    //            }
                    //            if (h1 > w0)
                    //            {
                    //                h1 = w0;
                    //                w1 = 1 / ratio * w0;
                    //            }

                    //            hconlogo.Width = Convert.ToInt32(w1);
                    //            hconlogo.Height = Convert.ToInt32(h1);
                    //        }
                    //        else
                    //        {
                    //            hconlogo.Src = HSlogo;
                    //        }
                    //    }
                    //    else
                    //    {
                    //        hconlogo.Src = HSlogo;
                    //    }
                    //}
                    //else
                    //{
                    //    hconlogo.Src = HSlogo;
                    //}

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
                    //if (Session["innerban"] != null)
                    //{
                    //    if (Session["innerban"].ToString().Length > 3)
                    //    {
                    //        if (File.Exists(Server.MapPath("~/images/") + Session["innerban"].ToString()))
                    //        {
                    //            hConInnerban.Src = "../../../images/" + Session["innerban"].ToString();

                    //        }
                    //        else
                    //        {
                    //            hConInnerban.Src = HSinnerban;
                    //        }
                    //    }
                    //    else
                    //    {
                    //        hConInnerban.Src = HSinnerban;
                    //    }
                    //}
                    //else
                    //{
                    //    hConInnerban.Src = HSinnerban;
                    //}
                }
            }
        }
        catch (HttpException ex)
        {
            //usernamelbl.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            //usernamelbl.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
    }
    #endregion

    #region PUBLIC METHODS
    private void GetUserDetails()
    {
        //usernamelbl.Text = Convert.ToString(Session["userName"]);
        //rolenamelbl.Text = Convert.ToString(Session["userRole"]);
        //lastloggedinlbl.Text = Convert.ToString(Session["LastLoginTime"]);
        //currenttimelbl.Text = Convert.ToString(Session["currentlogintime"]);
        //tpanamelbl.Text = Convert.ToString(Session["entityName"]);
    }
    #endregion

}

