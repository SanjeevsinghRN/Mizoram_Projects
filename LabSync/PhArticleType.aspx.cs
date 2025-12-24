using System;
using System.Configuration;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class PhArticleType : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    PhArticleTypeBAL ObjArticleBAL = new PhArticleTypeBAL();
    private const string ASCENDING = " ASC";
    private const string DESCENDING = " DESC";
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();	
   #endregion

    #region PRIVATE PROPERTIES
    private SortDirection GridViewSortDirection
    {
        get
        {
            if (ViewState["sortDirection"] == null)
                ViewState["sortDirection"] = SortDirection.Ascending;
            return (SortDirection)ViewState["sortDirection"];
        }
        set { ViewState["sortDirection"] = value; }
    }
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
            else if (!objUserBAL.isPageExits(Session["entitytype"].ToString(), Session["userrole"].ToString(), System.IO.Path.GetFileName(Request.Path)))
            {
                Response.Redirect(logoutUrl);
            }
            else
            {
                LblMsg.Text = "";

                if (!IsPostBack)
                {
                    TxtArticleType.Attributes.Add("OnKeyPress", "javascript:return KeyValidate(event);");
                    Gvarticle();
                }
            }
        }
        catch (HttpException ex)
        {
            LblMsg.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            LblMsg.Text = ex.ToString() + "There seems to be an Exception..";
        }
    }

    protected void BtnSave_OnClick(object sender, EventArgs e)
    {
        string EntryBy = Convert.ToString(Session["userid"]);
        string ArticleI = "";

        try
        {
            if (Validation())
            {
                 ArticleI = TxtArticleType.Text.Trim().ToUpper();
                 if (ExistsData(ArticleI))
                {
                string QuantityI = DdlQtyType.SelectedValue.Trim();
                ObjArticleBAL.SaveArtical(EntryBy, ArticleI, QuantityI);
                LblMsg.Text = "The Pharmacy Article Type " + ArticleI + " Has Been Created.";
                }
                else 
                {
                    LblMsg.Text ="The Pharmacy Article Type " + ArticleI + " Already Exist..";
                }
            }

            ObjArticleBAL.CreatePharmacyArticleTypeCache();
            Gvarticle();
            TxtArticleType.Text = "";
        }
        catch (HttpException ex)
        {
            LblMsg.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            LblMsg.Text = ex.ToString() + "There seems to be an Exception..";
        }
    }

    protected void GVArticleType_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string ArticleD = GVArticleType.SelectedRow.Cells[0].Text;
            ObjArticleBAL.DeleteArtical(ArticleD);
            ObjArticleBAL.CreatePharmacyArticleTypeCache();
            Gvarticle();
            LblMsg.Text = "The Pharmacy Article Type " + ArticleD + " Has Been Deleted.";
        }
        catch (HttpException ex)
        {
            LblMsg.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            LblMsg.Text = ex.ToString() + "There seems to be an Exception..";
        }
    }

    protected void GVArticleType_OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                LinkButton db = (LinkButton)e.Row.Cells[2].Controls[0];
                db.OnClientClick = string.Format("return confirm('Are You Sure To Delete The Pharmacy Article Type ?')");
            }
        }
        catch (HttpException ex)
        {
            LblMsg.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            LblMsg.Text = ex.ToString() + "There seems to be an Exception..";
        }
    }

    protected void GVArticleType_OnPageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string cachkey = "PharmacyArticleType";

            if (Cache[cachkey] == null)
            {
                ObjArticleBAL.CreatePharmacyArticleTypeCache();
            }
            DataTable dt = (DataTable)Cache[cachkey];
            GVArticleType.DataSource = dt;
            GVArticleType.PageIndex = e.NewPageIndex;
            GVArticleType.DataBind();
        }
        catch (HttpException ex)
        {
            LblMsg.Text = ex.ToString() + "There seems to be a network problem.  Please try again.";
        }
        catch (Exception ex)
        {
            LblMsg.Text = ex.ToString()+ "There seems to be an Exception..";;
        }
    }

    protected void GVArticleType_Sorting(object sender, GridViewSortEventArgs e)
    {
        try
        {
            string sortExpression = e.SortExpression;
            if (GridViewSortDirection == SortDirection.Ascending)
            {
                GridViewSortDirection = SortDirection.Descending;
                SortGridView(sortExpression, DESCENDING);
            }
            else
            {
                GridViewSortDirection = SortDirection.Ascending;
                SortGridView(sortExpression, ASCENDING);
            }
        }
        catch (HttpException ex)
        {
            LblMsg.Text = ex.ToString() + "\n There seems to be an HttpException. Please inform the IT Team.";
        }
        catch (Exception ex)
        {
            LblMsg.Text = ex.ToString() + "\n There seems to be an Exception. Please inform the IT Team.";
        }
    }
    #endregion

    #region PRIVATE METHODS
    private bool Validation()
    {
        HelperBAL objHelperBAL = new HelperBAL();
        string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();

        if (TxtArticleType.Text.Trim().Length < 2)
        {
            LblMsg.Text = "Please Enter Article Type with atleast 3 characters.";
            return false;
        }

        if (TxtArticleType.Text.Trim().Length > 0)
        {
            if (!objHelperBAL.checkSpecialChar(TxtArticleType.Text.Trim()))
            {
                LblMsg.Text = specialCharError + " in Article Type.";
                return false;
            }
        }


        string articletype = TxtArticleType.Text.Trim().ToUpper();
        for (int i = 0; i < GVArticleType.Rows.Count; i++)
        {
            if (articletype.Equals(GVArticleType.Rows[i].Cells[0].Text.Trim()))
            {
                LblMsg.Text = "The Pharmacy Article Type " + articletype + " Already Exists.";
                return false;
            }
        }

        return true;
    }

    private void Gvarticle()
    {
        DataTable dt = null; 
        
        try
        {
            string cachkey = "PharmacyArticleType";
            if (Cache[cachkey] == null)
            {
                ObjArticleBAL.CreatePharmacyArticleTypeCache();
            }
            dt = (DataTable)Cache[cachkey];
            GVArticleType.DataSource = dt;
            GVArticleType.DataBind();
        }
        finally
        {
            if (dt != null)
                dt.Dispose();
        }
    }

    private bool ExistsData(string ArticleI)
    {
        bool Artical = true;
        Artical= ObjArticleBAL.ExistsData(ArticleI);
        return Artical;
    }

    private void SortGridView(string sortExpression, string direction)
    {
        DataTable dt = null; ;
        DataView dv = null; ;
        try
        {
            string cachkey = "PharmacyArticleType";

            if (Cache[cachkey] == null)
            {
                ObjArticleBAL.CreatePharmacyArticleTypeCache();
            }
            dt = (DataTable)Cache[cachkey];
            dv = new DataView(dt);
            dv.Sort = sortExpression + direction;
            GVArticleType.DataSource = dv;
            GVArticleType.DataBind();
        }
        finally
        {
            if (dt != null)
            {
                dt.Dispose();
            }
            if (dv != null)
            {
                dv.Dispose();
            }
        }
    }
    #endregion

}