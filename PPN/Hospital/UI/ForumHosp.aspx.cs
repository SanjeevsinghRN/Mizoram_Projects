using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ForumHosp : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    ForumBAL objForumBAL = null;
    public string refno;   
    public String message= "";
    int CacheExp = 10;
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
                string userid = Session["userid"].ToString();
                
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "HospForum";
                gvMyThreads.DataSourceID = "ObjectDataSource1";
                string Cachekey = "HospForum_" + Session.SessionID;
                Cache.Remove(Cachekey); 
                if (!IsPostBack)
                {
                    objForumBAL = new ForumBAL();

                    try
                    {                        
                        FillMyGrids();
                       
                    }
                    catch (System.Exception ex)
                    {
                        Response.Write("ERROR" + ex.Message);
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            lblmsg.Text = ex.ToString() + " There seems to be network problem. Please try again !!";
        }
        catch (Exception ex)
        {
            lblmsg.Text = ex.ToString();
        }
        finally
        {
            objForumBAL = null;
        }
    
    }

    protected void gvMyThreads_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string Cachekey = "HospForum_" + Session.SessionID;
            if (Cache[Cachekey] == null)
            {
                FillMyGrids();
            }
            gvMyThreads.PageIndex = e.NewPageIndex;
        }
        catch (HttpException ex)
        {
           
        }
        catch (Exception ex)
        {

        }
    }
       

    
    #endregion

    #region PRIVATE METHODS    

    private void FillMyGrids()
    {
        DataTable dt = null;
        objForumBAL = new ForumBAL();
        string userId = Session["userid"].ToString();
        string hospCode = Session["entitycode"].ToString();

        try
        {
            dt = new DataTable();
            dt = objForumBAL.FillMyThreads(hospCode, userId);

            string Cachekey = "HospForum_" + Session.SessionID;
            Cache.Insert(Cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
        }
        catch (Exception ex)
        {
            lblmsg.Text = ex.ToString();
        }
        finally
        {
            objForumBAL = null;
        }   
    }
    #endregion
}
