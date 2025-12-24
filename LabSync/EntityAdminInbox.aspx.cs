using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.IO;
using System.Configuration;
public partial class LabSync_AdminInbox : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    string defaultlogo = "../images/logo.png";
    int w0 = 125;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["userid"] == null || Session["AuthToken"] == null || Request.Cookies["AuthToken"] == null)
            {
                Response.Redirect(logoutUrlSession);
            }
            else if (Session["AuthToken"] != null && Request.Cookies["AuthToken"] != null && !Session["AuthToken"].ToString().Equals(Request.Cookies["AuthToken"].Value))
            {
                Response.Redirect(logoutUrlSession);
            }            
            else
            {
                if (!IsPostBack)
                {
                    LblUserName.Text = Session["userid"].ToString();
                    string userRole = Session["userrole"].ToString().Trim();
                    if (userRole.Contains("Admin"))
                    {
                        //  defaultlogo = "../images_hcon/labsync1.png";
                        // defaultlogo = "../images_hcon/labsyncblue2.png";
                        defaultlogo = "../images_hcon/labsyncblue5.png";
                        //  defaultlogo = "../images_hcon/labsyncblue3.png";
                        //  defaultlogo = "../images_hcon/labsyncgreen1.png";
                        //  defaultlogo = "../images_hcon/labsyncgreen3.png";
                        if (userRole.Contains("Lab"))
                        {
                        }
                        else if (userRole.Contains("Vendor"))
                        {
                        }
                        else
                        {
                            defaultlogo = "../images/logo.png";
                            a1.Visible = false;
                        }


                        string entitytype = Session["entitytype"].ToString();
                        string entitycode = Session["entitycode"].ToString();
                        if (entitytype.Equals("T"))
                        {
                            a_expenditure.Visible = true;
                        }
                        if (entitytype != "HS")
                        {
                            if (Session["logo"] == null)
                            {
                                new UploadLogoStyleBAL().GetEntityLogoAndStyle(entitycode); 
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
                    else
                    {
                        Response.Redirect(logoutUrl);
                       
                    }

                }

            }
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('There seems to be problem in Network Connectivity. Please Try Again!!')", true);
           
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('There seems to be an Exception!!')", true);
        }
    }
    #endregion

}
