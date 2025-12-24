/*'*****************************************************************************************************
'   File Name			: GroupDivisionMaster.aspx.cs
'   Author Name		    :   
'   Date of creation	: 
'   Summary				: GroupDivisionMaster form
'   Revision History
'   Date                Changed By              Summary
'-------------------------------------------------------------------------------------------------------
'   [date changed]      [name]           		[summary of change made. You can place the 
'															Issue number if change is made against any
'															Issue else place a summary of change made.]
 * 13/04/2011           Shilpa.V                Code managebility to 3-tier architecture.
 * 21/06/2011           Amit Dixit              Convert Oracal To Oledb 
' *****************************************************************************************************/

using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class LabSync_GroupDivisionMaster : System.Web.UI.Page
{
    #region PRIVATE FIELD
    int cacheExp = 1;
    GroupDivisionMasterBAL GroupBal = new GroupDivisionMasterBAL();
    GroupMaster GroupBo = new GroupMaster();
    private const string ASCENDING = " ASC";
    private const string DESCENDING = " DESC";
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["userid"] == null)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('LoginSync.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
            }
            else
            {
                LblItem.Text = "";

                if (!IsPostBack)
                {
                    TxtItemType.Attributes.Add("OnKeyPress", "javascript:return CharacterValidate(event);");
                    FillGroupMaster();
                }
            }
        }
        catch (HttpException ex)
        {
            LblItem.Text = "There seems to be a network problem.  Please try again !!";
        }
        catch (Exception ex)
        {
            LblItem.Text = ex.ToString();
        }
    }

    protected void BtnItemUpdate_OnClick(object sender, EventArgs e)
    {
        if (TxtItemType.Text.Trim().Length < 1)
        {
            LblItem.Text = "Please Enter Group/Division Name !!";
        }
        else if (TxtItemDesc.Text.Trim().Length < 3)
        {
            LblItem.Text = "Please Enter Group/Division Description !!";
        }
        else
        {
            string itemId = "";
            string itemtypecurrent = "";
            string itemtype = "";
            bool emailSend = false;
            string entitycode = Convert.ToString(Session["entitycode"]);
            try
            {
                string opType = BtnItemUpdate.Text.Trim();
                itemtype = TxtItemType.Text.Trim().ToUpper();
                if (opType.Equals("Update"))
                {
                    itemId = Convert.ToString(GVItem.SelectedDataKey.Values[0]);
                    itemtypecurrent = Convert.ToString(GVItem.SelectedDataKey.Values[1]);
                }

                if (!(opType.Equals("Update") && itemtype.Equals(itemtypecurrent)))
                {
                    int gvrow = GVItem.Rows.Count;
                    for (int i = 0; i < gvrow; i++)
                    {
                        if (itemtype.Equals(GVItem.Rows[i].Cells[0].Text.Trim()))
                        {
                            LblItem.Text = "Group/Division Name " + itemtype + " Already Exists !!";
                            return;
                        }
                    }
                }


                GroupBo.GroupId = itemId;
                GroupBo.GroupName = itemtype;
                GroupBo.GroupDesc = TxtItemDesc.Text.Trim().ToUpper();
                GroupBo.EntryBy = Convert.ToString(Session["userid"]);
                GroupBo.EntityCode = entitycode;
                GroupBo.BtnType = opType;
                GroupBal.SaveGroup(GroupBo);
                emailSend = true;
            }
            catch (HttpException ex)
            {
                LblItem.Text = "There seems to be a network problem.  Please try again !!";
            }
            catch (Exception ex)
            {
                LblItem.Text = ex.ToString();
            }
            finally
            {
                if (emailSend)
                {
                    if (BtnItemUpdate.Text.Equals("Save"))
                    {
                        LblItem.Text = "The Group/Division  Named " + itemtype + "  Has Been Saved !!";
                    }
                    else
                    {
                        LblItem.Text = "The Group/Division  Named " + itemtype + "  Has Been Updated !!";
                    }

                    ClearInput("BtnCancel");
                    GroupBal.GetGroupMaster(entitycode);
                    FillGroupMaster();
                }
            }
        }
    }

    protected void GVItem_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            BtnItemUpdate.Text = "Update";
            TxtItemType.Text = GVItem.SelectedRow.Cells[0].Text.Replace("&lt;", "<").Replace("&gt;", ">").Replace("&amp;", "&");
            TxtItemDesc.Text = GVItem.SelectedRow.Cells[1].Text.Replace("&lt;", "<").Replace("&gt;", ">").Replace("&amp;", "&");
        }
        catch (HttpException ex)
        {
            LblItem.Text = "There seems to be a network problem.  Please try again !!";
        }
        catch (Exception ex)
        {
            LblItem.Text = ex.ToString();
        }
    }

    protected void GVItem_OnPageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            string cachkey = entitycode + "_PayerGroupMaster";

            if (Cache[cachkey] == null)
            {
                FillGroupMaster();
            }
            DataTable dt = (DataTable)Cache[cachkey];
            GVItem.DataSource = dt;
            GVItem.PageIndex = e.NewPageIndex;
            GVItem.DataBind();
        }
        catch (HttpException ex)
        {
            LblItem.Text = "There seems to be a network problem.  Please try again !!";
        }
        catch (Exception ex)
        {
            LblItem.Text = ex.ToString();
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
            LblItem.Text = ex.ToString() + "\n There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LblItem.Text = ex.ToString() + "\n There seems to be an Exception. Please inform the IT Team!!";
        }
    }

    protected void BtnCancel_Click(object sender, EventArgs e)
    {
        try
        {
            HtmlInputButton btnCancel = (HtmlInputButton)sender;
            string btnId = btnCancel.ID;

            ClearInput(btnId);
            ScriptManager.RegisterStartupScript(this, this.GetType(), "mykey", "setTimeout('onUpdated()',500)", true);
        }
        catch (HttpException ex)
        {
            LblItem.Text = "There seems to be a network problem.  Please try again !!";
        }
        catch (Exception ex)
        {
            LblItem.Text = ex.ToString();
        }
    }
    #endregion

    #region PRIVATE METHODS
    private void FillGroupMaster()
    {
        string entitycode = Convert.ToString(Session["entitycode"]);
        DataTable dt = null;
        try
        {
            string cachkey = entitycode + "_PayerGroupMaster";
            if (Cache[cachkey] == null)
            {
                GroupBal.GetGroupMaster(entitycode);
            }
            if (Cache[cachkey] != null)
            {
                dt = (DataTable)Cache[cachkey];
                if (dt.Rows.Count > 0)
                {
                    GVItem.DataSource = dt;
                    GVItem.DataBind();
                }
                else
                {
                    LblItem.Text = "No Item To Show !!";
                }
            }
        }
        catch (Exception ex)
        {
            LblItem.Text = ex.ToString();
        }
        finally
        {
            if (dt != null) { dt.Dispose(); }
        }
    }

    private void ClearInput(string BtnId)
    {
        try
        {
            switch (BtnId)
            {
                case "BtnCancel":
                    TxtItemType.ReadOnly = false;
                    TxtItemType.Text = "";
                    TxtItemDesc.Text = "";
                    BtnItemUpdate.Text = "Save";
                    break;
            }
        }
        catch (HttpException ex)
        {
            LblItem.Text = "There seems to be a network problem.  Please try again !!";
        }
        catch (Exception ex)
        {
            LblItem.Text = ex.ToString();
        }
    }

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

    private void SortGridView(string sortExpression, string direction)
    {
        DataTable dt = null; ;
        DataView dv = null; ;
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            string cachkey = entitycode + "_PayerGroupMaster";

            if (Cache[cachkey] == null)
            {
                FillGroupMaster();
            }
            dt = (DataTable)Cache[cachkey];
            dv = new DataView(dt);
            dv.Sort = sortExpression + direction;
            GVItem.DataSource = dv;
            GVItem.DataBind();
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
