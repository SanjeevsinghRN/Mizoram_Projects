using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class hConnect_hConImageLogo : System.Web.UI.Page
{
    #region private fields
    HConImageLogoBAL ImgBAL = null;
    HconImageBO HIBO =null;
    #endregion

    #region Event methods
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["entitytype"] == null)
            {
                Response.Redirect("~/hConnect/LoginPPN.aspx");
            }
            else
            {
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "hconimageLogoDt";
                GridAdWords.DataSourceID = "ObjectDataSource1";

                string entityType = Session["entitytype"].ToString();

                if (entityType != "HS")
                {
                    Response.Redirect("~/hConnect/LoginPPN.aspx");
                }
                else
                {
                    string userRole = Session["userrole"].ToString().Trim();
                    if (userRole.Contains("Power User") || userRole.Contains("Super"))
                    {
                        Lblmsg.Text = "";
                        if (!IsPostBack)
                        {
                            ViewState["entitycode"] = "";
                            ViewState["LogoLoc"] = "";
                            FillEntityLogoLocation();
                        }
                    }
                    else
                    {
                        Response.Redirect("~/hConnect/LoginPPN.aspx");
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be a Network Problem !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
    }

    protected void BTNUpdate_Click(object sender, EventArgs e)
    {
        HIBO = new HconImageBO();
        ImgBAL = new HConImageLogoBAL();

        if (LblEntityname.Text.Trim().Length > 3)
        {
           string logoloc = ViewState["LogoLoc"].ToString().Trim();
           string newlogoloc = TxtLogoLoc.Text.Trim();
            HIBO.LOGO = TxtLogoLoc.Text.Trim(); 
            HIBO.STYLESHEET = TxtStyleSheet.Text.Trim();
            HIBO.INNERBAN = TxtInnerBan.Text.Trim();
            HIBO.ENTITYCODE = ViewState["entitycode"].ToString().Trim();
            HIBO.ENTITYTYPE = ViewState["entitytype"].ToString().Trim();

            if (newlogoloc.Length > 3)
            {
                try
                {
                   if (logoloc.Length > 3)
                    {
                       ImgBAL.GetInsertImageLogoDetails(HIBO,"Update");                 
                    }
                    else
                    {
                         ImgBAL.GetInsertImageLogoDetails(HIBO,"Insert");                   
                    }
                     Lblmsg.Text = "Entity Logo, style sheet and Banner are Updated !!";
                    ViewState["LogoLoc"] = newlogoloc;

                    TxtLogoLoc.Text = "";
                    TxtInnerBan.Text = "";
                    TxtStyleSheet.Text = "";
                    FillEntityLogoLocation();
                }
                catch (HttpException ex)
                {
                    Lblmsg.Text = "There seems to be a Network Problem !!";
                }
                catch (Exception ex)
                {
                    Lblmsg.Text = ex.ToString();
                }
                 finally
                {
                    HIBO=null;
                    ImgBAL=null;
                }
            }
            else
            {
                Lblmsg.Text = "Please Enter Logo Location !!";
            }
        }
        else
        {
            Lblmsg.Text = "Please Select One Entity !!";
        }
    }

    protected void GridAdWords_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string entitycode = GridAdWords.SelectedDataKey[0].ToString();
            string entitytype = GridAdWords.SelectedDataKey[1].ToString();
            LblEntityname.Text = GridAdWords.SelectedRow.Cells[0].Text;
            ViewState["entitycode"] = entitycode;
            ViewState["entitytype"] = entitytype;
            ViewState["LogoLoc"] = GridAdWords.SelectedRow.Cells[1].Text.Trim();
            if (ViewState["LogoLoc"].Equals("&nbsp;"))
            {
                ViewState["LogoLoc"] = "";
            }
            TxtLogoLoc.Text = ViewState["LogoLoc"].ToString();
            TxtStyleSheet.Text = GridAdWords.SelectedRow.Cells[2].Text.Trim().Replace("&nbsp;", "");
            TxtInnerBan.Text = GridAdWords.SelectedRow.Cells[3].Text.Trim().Replace("&nbsp;", "");
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be a Network Problem !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
    }

    #endregion

    #region private methods
    private void FillEntityLogoLocation()
    {
        DataTable Dt = null;
        ImgBAL = new HConImageLogoBAL();
        try
        {
            string cachkey = "adword_logo";
            Dt = new DataTable();

            if (Cache[cachkey] == null)
            {
                Dt = ImgBAL.GetEntityLogoLocation();
                Cache.Insert(cachkey, Dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
            }
            else
            {
                Dt = (DataTable) Cache[cachkey];
            }
           
            if (Dt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no Item to Show";
            }
        }
        finally
        {
            if(Dt!=null){Dt.Dispose();}
        }

    }
    #endregion

}
