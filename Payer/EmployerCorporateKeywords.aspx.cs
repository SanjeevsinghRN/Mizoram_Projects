/*'**************************************************************************************************
'   File Name			: EmployerCorporateKeywords.aspx.cs
'   Author Name		    :   
'   Date of creation	: 
'   Summary				: Employer Corporate Keywords  Details Page
'   Revision History
'   Date                Changed By              Summary
'--------------------------------------------------------------------------
'   [date changed]      [name]           		[summary of change made. You can place the 
'															Issue number if change is made against any
'															Issue else place a summary of change made.]
 * 12/5/2011          RekhaSingh           Created
' **************************************************************************************************/

using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;

public partial class Payer_EmployerCorporateKeywords : System.Web.UI.Page
{
    #region PRIVATE FIELDS 
    private const string ASCENDING = " ASC";
    private const string DESCENDING = " DESC";
    #endregion

    #region PRIVATE PROPERTY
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

    private String CurrentSortField
    {
        get
        {
            if (ViewState["CurrentSortField"] == null)
                ViewState["CurrentSortField"] = "CORP";
            return ViewState["CurrentSortField"].ToString();
        }
        set { ViewState["CurrentSortField"] = value; }
    }

    private String CurrentSortDirection
    {
        get
        {
            if (ViewState["CurrentSortDirection"] == null)
                ViewState["CurrentSortDirection"] = " ASC";
            return ViewState["CurrentSortDirection"].ToString();
        }
        set { ViewState["CurrentSortDirection"] = value; }
    }
    #endregion

    #region PRIVATE METHODS
    private void FillKeyword(DataTable dt)
    {
        string cachekey = "Payer_EmployerKeyword";
        Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));

        if (dt.Rows.Count > 0)
        {
            GVItem.DataSource = dt;
            GVItem.DataBind();
        }
        else
        {
            GVItem.DataSource = null;
            GVItem.DataBind();
            Lblmsg.Text = "No Item To Show !!";
        }
    }

    private void ClearInput()
    {
        txtcorporate.Text = "";
        TxtKeyword.Text = "";
        BtnSave.Text = "Add New Employer Keyword";
    }

    public DataTable GetKeyword()
    {
        DataTable dt = null;
        EmployerCorporateKeywordsBAL objBAL = null;

        try
        {
            dt = new DataTable();
            objBAL = new EmployerCorporateKeywordsBAL();
            dt = objBAL.GetEmployerKeyword();
        }
        finally
        {
            objBAL = null;
        }
       
        return dt;
    }

    private void SortGridView(string sortExpression, string direction)
    {
        DataTable dt = null; ;
        DataView dv = null; ;

        try
        {
            string cachekey = "Payer_EmployerKeyword";
            dt = new DataTable();

            if (Cache[cachekey] != null)
            {
                dt = (DataTable)Cache[cachekey];
            }
            else
            {
                dt = GetKeyword();
            }

            dv = new DataView(dt);
            dv.Sort = sortExpression + direction;
            GVItem.DataSource = dv;
            GVItem.DataBind();
        }
        finally
        {
            if (dt != null){dt.Dispose();}
            if (dv != null){dv.Dispose();}
        }
    }
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        DataTable dt = null;

        try
        {
            if (Session["userid"] == null)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('../hConnect/LoginPPN.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
            }
            else
            {
                Lblmsg.Text = "";

                if (!IsPostBack)
                {
                    txtcorporate.Attributes.Add("onfocus", "javascript:SetMasterContextKey();");
                    txtcorporate.Attributes.Add("OnKeyPress", "javascript:return KeyValidate(event);");
                    txtcorporate.Attributes.Add("OnPaste", "javascript:return false;");
                    TxtKeyword.Attributes.Add("OnKeyPress", "javascript:return KeyValidate(event);");
                    TxtKeyword.Attributes.Add("OnPaste", "javascript:return false;");

                    string cachekey = "Payer_EmployerKeyword";
                    dt = new DataTable();

                    if (Cache[cachekey] != null)
                    {
                        dt = (DataTable)Cache[cachekey];
                    }
                    else
                    {
                        dt = GetKeyword();
                    }
                    FillKeyword(dt);
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Exception. Please inform the IT Team!!"+ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.Message;
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    protected void BtnSave_Click(object sender, EventArgs e)
    {
        EmployerCorporateKeywordsBAL objBAL = null;
        EmployerCorporateKeywordsBO objBO = null;

        try
        {
            if (txtcorporate.Text.Trim().Length < 3)
            {
                Lblmsg.Text = "Please Enter Corporate !!";
            }
            else if (TxtKeyword.Text.Trim().Length < 1)
            {
                Lblmsg.Text = "Please Enter Keyword !!";
            }
            else
            {
                objBAL = new EmployerCorporateKeywordsBAL();
                objBO = new EmployerCorporateKeywordsBO();

                string opType = BtnSave.Text.Trim();
                string corp = hidCorporate.Value.Trim();

                if (!objBAL.ValidateCorpName(txtcorporate.Text.Trim()) ||  corp.Length < 2)
                {
                    Lblmsg.Text = "Invalid Corporate !!";
                    return ;
                }
                
                string Keyword = TxtKeyword.Text.Trim().ToUpper();

                string itemId = "";
                string itemtypecurrent = "";
                

                if (opType.Equals("Update"))
                {
                    itemId = Convert.ToString(GVItem.SelectedDataKey.Values[0]); //KeywordID
                    itemtypecurrent = Convert.ToString(GVItem.SelectedDataKey.Values[1]);
                    
                }
                objBO.KeywordID = itemId;
                objBO.Corp = corp;
                objBO.Keyword = Keyword;
                objBO.UpdatedBy = Convert.ToString(Session["userid"]);

                #region check for existing keyword
                if (objBAL.CheckAffKeywordName(Keyword,corp) == true)
                {
                    Lblmsg.Text = "Corporate Keyword: " + Keyword + " Already Exists !!";
                }
                else if (opType.Equals("Add New Employer Keyword"))
                {
                    objBAL.InsertUpdateEmployerKeyword(objBO, true);
                    Lblmsg.Text = "The Keyword: " + Keyword + " is Inserted !!";
                }
                else
                {
                    objBAL.InsertUpdateEmployerKeyword(objBO, false);
                    Lblmsg.Text = "The Keyword: " + Keyword + " is Updated !!";
                }
                #endregion

                ClearInput();
                FillKeyword(GetKeyword());
                hidCorporate.Value = "";
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Exception. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "Please check the data & try again." +ex.ToString();
        }
        finally
        {
            objBAL = null;
            objBO = null;
        }
    }

    protected void GVItem_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        BtnSave.Text = "Update";
        txtcorporate.Text = GVItem.SelectedRow.Cells[0].Text.Replace("&lt;", "<").Replace("&gt;", ">").Replace("&amp;", "&");
        TxtKeyword.Text = GVItem.SelectedRow.Cells[1].Text.Replace("&lt;", "<").Replace("&gt;", ">").Replace("&amp;", "&");

        hidCorporate.Value = Convert.ToString(GVItem.DataKeys[GVItem.SelectedRow.RowIndex].Values[1]);
    }

    protected void GVItem_OnPageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        DataTable dt = null;
        DataView dv = null; 

        try
        {
            string cachekey = "Payer_EmployerKeyword";
            dt = new DataTable();

            if (Cache[cachekey] != null)
            {
                dt = (DataTable)Cache[cachekey];
            }
            else
            {
                dt = GetKeyword();
            }

            dv = new DataView(dt);
            dv.Sort = CurrentSortField + CurrentSortDirection;
            GVItem.PageIndex = e.NewPageIndex;
            GVItem.DataSource = dv;
            GVItem.DataBind();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Exception. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.Message;
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    protected void GVItem_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                LinkButton btn = (LinkButton)e.Row.Cells[5].Controls[0];
                btn.CommandArgument = e.Row.RowIndex.ToString();
                string Keyword = e.Row.Cells[1].Text.Trim();
                btn.Attributes.Add("onclick", "javascript:return confirm('Are you sure to delete the Keyword " + Keyword + " ?');");
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Exception. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. Please inform the IT Team!!" + ex.Message;
        }
    }

    protected void GVItem_OnRowCommand(object sender, GridViewCommandEventArgs e)
    {
        EmployerCorporateKeywordsBAL objBAL = null;

        try
        {
            int index = Convert.ToInt32(e.CommandArgument);
            string KeywordID = Convert.ToString(GVItem.DataKeys[index].Values[0]);

            if (e.CommandName.ToString().Equals("Remove"))
            {
                objBAL = new EmployerCorporateKeywordsBAL();
                objBAL.DeleteEmployerKeyword(KeywordID);

                Lblmsg.Text = "The Keyword is deleted!!";
                FillKeyword(GetKeyword());
                ClearInput();
                hidCorporate.Value = "";
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Exception. Please inform the IT Team!!";
        }
        catch {}
        finally
        {
            objBAL = null;
        }
    }

    protected void GVItem_Sorting(object sender, GridViewSortEventArgs e)
    {
        try
        {
            string sortExpression = e.SortExpression;
            if (GridViewSortDirection == SortDirection.Ascending)
            {
                GridViewSortDirection = SortDirection.Descending;
                CurrentSortDirection = " DESC";
                CurrentSortField = sortExpression;
                SortGridView(sortExpression, DESCENDING);
            }
            else
            {
                GridViewSortDirection = SortDirection.Ascending;
                CurrentSortDirection = " ASC";
                CurrentSortField = sortExpression;
                SortGridView(sortExpression, ASCENDING);
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "\n There seems to be Network Exception. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "\n There seems to be an Exception. Please inform the IT Team!!";
        }
    }
    #endregion 
}
