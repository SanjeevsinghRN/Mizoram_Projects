/*'**************************************************************************************************
'   File Name			: PenaltyMaster.aspx.cs
'   Author Name		    : Rex  
'   Date of creation	: 18/02/2011
'   Summary				: Penalty Master
'   Revision History
'   Date                Changed By              Summary
'--------------------------------------------------------------------------
'   [date changed]      [name]           		[summary of change made. You can place the 
'															Issue number if change is made against any
'															Issue else place a summary of change made.]
 *                      Amit Dixit              Convert To odledb and create velidation
' **************************************************************************************************/

using System;
using System.Data;
using System.Collections;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Payer_PenaltyMaster : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    PenaltyMasterBAL objpenBal = new PenaltyMasterBAL();
    MasterPenalityBO objpenBo = new MasterPenalityBO();
    PayerPolicyBAL PolicyBAL = new PayerPolicyBAL();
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
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('../hConnect/LoginPPN.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
            }
            else
            {
                if (!IsPostBack)
                {
                    FillPenaltyMaster();
                    TxtDelayStart.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                    TxtDelayEnd.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");
                    TxtPenalty.Attributes.Add("OnKeyPress", "javascript:return FloatValidate(event);");
                }
            }
        }
        catch (HttpException ex)
        {
            LblMessage.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }

        catch (Exception ex)
        {
            LblMessage.Text = ex.ToString() + "There seems to be an Exception. !!";
        }
    }

    protected void BtnSaveUpdate_Click(object sender, EventArgs e)
    {
        int nid = 0;
        bool emailSend = false;
        string itemId = "";
        string itemtypecurrent = "";
        string sql = null;
        try
        {

            if (fieldvelidation())
            {
                if (checkdata())
                {
                    string opType = BtnSaveUpdate.Text.Trim();
                    string itemtype = DdlPolicy.SelectedItem.Text;
                    objpenBo.POLICYID = DdlPolicy.SelectedValue.Trim().ToString();
                    objpenBo.ENTITYCODE = Convert.ToString(Session["entitycode"]);
                    objpenBo.DELAYSTARTRANGE = TxtDelayStart.Text.Trim();
                    objpenBo.DELAYENDRANGE = TxtDelayEnd.Text.Trim();
                    objpenBo.PENALTY = TxtPenalty.Text.Trim();
                    objpenBo.UPDATEDBY = Convert.ToString(Session["userid"]);
                    nid = objpenBal.SaveUpdatePenaltyDal(objpenBo, opType);
                    objpenBal.GetPenaltyMaster(objpenBo.ENTITYCODE);
                    FillPenaltyMaster();
                    ClearInput("BtnClear");

                    if (nid != 0)
                    {
                        if (BtnSaveUpdate.Text.Equals("Save"))
                        {
                            LblMessage.Text = "The Policy Product  Named " + itemtype + "  Has Been Saved !!";
                        }
                        else
                        {
                            LblMessage.Text = "The Policy Product  Named " + itemtype + "  Has Been Updated !!";
                        }
                    }
                    else
                    {
                        LblMessage.Text = "The Policy Product  Named " + itemtype + "  Not Saved !!";
                    }
                }
                else
                {
                    LblMessage.Text = "The Policy Product Alredy Defiend With Given Start Time !!";
                }
            }
        }
        catch (HttpException ex)
        {
            LblMessage.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }

        catch (Exception ex)
        {
            LblMessage.Text = ex.ToString() + "There seems to be an exception. Please Inform IT Team !!";
        }
    }

    protected void GridPenalty_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            BtnSaveUpdate.Text = "Update";
            DdlPolicy.Enabled = false;
            TxtDelayStart.Enabled = false;
            DdlPolicy.Text = GridPenalty.SelectedDataKey.Values[0].ToString().Replace("&lt;", "<").Replace("&gt;", ">").Replace("&amp;", "&");
            TxtDelayStart.Text = GridPenalty.SelectedRow.Cells[2].Text.Replace("&lt;", "<").Replace("&gt;", ">").Replace("&amp;", "&");
            TxtDelayEnd.Text = GridPenalty.SelectedRow.Cells[3].Text.Replace("&lt;", "<").Replace("&gt;", ">").Replace("&amp;", "&");
            TxtPenalty.Text = GridPenalty.SelectedRow.Cells[4].Text.Replace("&lt;", "<").Replace("&gt;", ">").Replace("&amp;", "&");
        }
        catch (HttpException ex)
        {
            LblMessage.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }

        catch (Exception ex)
        {
            LblMessage.Text = "There seems to be an exception. Please Inform IT Team !!" + ex.ToString();
        }
    }

    protected void GridPenalty_OnPageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        DataTable dt = null;
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            string cachkey = entitycode + "_PenaltyMaster";

            if (Cache[cachkey] == null)
            {
                FillPenaltyMaster();
            }
            dt = (DataTable)Cache[cachkey];
            GridPenalty.PageIndex = e.NewPageIndex;
            GridPenalty.DataSource = dt;
            GridPenalty.DataBind();
        }
        catch (HttpException ex)
        {
            LblMessage.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }

        catch (Exception ex)
        {
            LblMessage.Text = ex.ToString() + "There seems to be an exception. Please Inform IT Team !!";
        }
        finally
        {
            if (dt != null)
                dt.Dispose();
        }
    }

    protected void GridPenalty_Sorting(object sender, GridViewSortEventArgs e)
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
            LblMessage.Text = ex.ToString() + "\n There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            LblMessage.Text = ex.ToString() + "\n There seems to be an Exception. Please inform the IT Team!!";
        }
    }

    protected void GridPenalty_OnRowCommand(object sender, GridViewCommandEventArgs e)
    {
        bool emailsend = false;
        string sql = "";
        string policyname = "";
        try
        {
            if (e.CommandName.Equals("Remove"))
            {
                int index = Convert.ToInt32(e.CommandArgument);
                objpenBo.ENTITYCODE = Convert.ToString(Session["entitycode"]);
                objpenBo.POLICYID = Convert.ToString(GridPenalty.DataKeys[index].Values[0]);
                policyname = GridPenalty.Rows[index].Cells[1].Text.Trim();
                objpenBo.DELAYSTARTRANGE = GridPenalty.Rows[index].Cells[2].Text.Trim();
                if (e.CommandName.ToString().Equals("Remove"))
                {
                    objpenBal.DeletePenaltyRecort(objpenBo);
                    emailsend = true;
                }
            }
        }
        catch (HttpException ex)
        {
            LblMessage.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            LblMessage.Text = ex.ToString();
        }
        finally
        {
            if (emailsend)
            {
                LblMessage.Text = "The Policy Product  Named " + policyname + "  Has Been Deleted !!";
                objpenBal.GetPenaltyMaster(objpenBo.ENTITYCODE);
                FillPenaltyMaster();
                ClearInput("BtnClear");
            }
        }
    }

    protected void GridPenalty_OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                LinkButton db = (LinkButton)e.Row.Cells[8].Controls[0];
                db.OnClientClick = string.Format("return confirm('Are You Sure To Delete The Record ?')");
            }
        }
        catch (HttpException ex)
        {
            LblMessage.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            LblMessage.Text = ex.ToString() + "There seems to be an exception. Please Inform IT Team !!";
        }
    }

    protected void BtnClear_Click(object sender, EventArgs e)
    {
        try
        {
            ClearInput("BtnClear");
            ScriptManager.RegisterStartupScript(this, this.GetType(), "mykey", "setTimeout('onUpdated()',500)", true);
        }
        catch (HttpException ex)
        {
            LblMessage.Text = ex.ToString() + "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            LblMessage.Text = "There seems to be an exception. Please Inform IT Team !!";
        }
    }
    #endregion

    #region PRIVATE METHODS
    private void FillPenaltyMaster()
    {
        DataTable dt = null;
        DataTable policytype = null;
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            string cachkey = entitycode + "_PenaltyMaster";
            if (Cache[cachkey] == null)
            {
                objpenBal.GetPenaltyMaster(entitycode);
            }
            if (Cache[cachkey] != null)
            {
                dt = (DataTable)Cache[cachkey];
                if (dt.Rows.Count > 0)
                {

                    GridPenalty.DataSource = dt;
                    GridPenalty.DataBind();
                }
                else
                {
                    GridPenalty.DataSource = null;
                    GridPenalty.DataBind();
                    LblMessage.Text = "No Item To Show !!";
                }
            }

            string cachekey = entitycode + "_PayerPolicy";
            if (Cache[cachekey] == null)
            {
                PolicyBAL.GetPayerPolicy();
            }
            policytype = new DataTable();
            policytype = (DataTable)Cache[cachekey];
            if (policytype!=null && policytype.Rows.Count > 0)
            {
            DdlPolicy.DataSource = policytype;
            DdlPolicy.DataTextField = policytype.Columns[1].ToString();
            DdlPolicy.DataValueField = policytype.Columns[0].ToString();
            DdlPolicy.DataBind();
            DdlPolicy.Items.Insert(0, new ListItem("All ", "0"));
            }
            else
            {
                DdlPolicy.Items.Insert(0, new ListItem("All ", "0"));
            }
        }
        finally
        {
            if (dt != null)
                dt.Dispose();
            if (policytype != null)
                policytype.Dispose();
        }
    }

    private void ClearInput(string btnId)
    {
        switch (btnId)
        {
            case "BtnClear":

                DdlPolicy.SelectedValue = "0";
                TxtDelayStart.Text = "";
                TxtDelayEnd.Text = "";
                TxtPenalty.Text = "";
                BtnSaveUpdate.Text = "Save";
                DdlPolicy.Enabled = true;
                TxtDelayStart.Enabled = true;
                break;
        }
    }

    private bool fieldvelidation()
    {
        double penalty;
        bool isNum = double.TryParse(TxtPenalty.Text.Trim(), out penalty);

        if (TxtDelayStart.Text.Trim().Length < 1)
        {
            LblMessage.Text = "Please Enter Delay Start Range !!";
            return false;
        }
        else if (!double.TryParse(TxtDelayStart.Text.Trim(), out penalty))
        {
            LblMessage.Text = "Please Enter Delay Start Range In Numbers !!";
            return false;
        }
        else if (TxtDelayEnd.Text.Trim().Length < 1)
        {
            LblMessage.Text = "Please Enter Delay End Range !!";
            return false;
        }
        else if (!double.TryParse(TxtDelayEnd.Text.Trim(), out penalty))
        {
            LblMessage.Text = "Please Enter Delay End Range In Numbers !!";
            return false;
        }
        else if (TxtPenalty.Text.Trim().Length < 1)
        {
            LblMessage.Text = "Please Enter Penalty !!";
            return false;
        }
        else if (isNum == false)
        {
            LblMessage.Text = "Penalty Percentage is Not a Number Format !!";
            return false;
        }
        else if (Convert.ToDouble(TxtPenalty.Text.Trim()) > 100)
        {
            LblMessage.Text = "Please Enter Penalty Percentage Less Than 100 !!";
            return false;
        }
        else
        {
            return true;
        }

    }

    private bool checkdata()
    {
        bool isenable = true;
        string opType = BtnSaveUpdate.Text.Trim();

        if (opType.Equals("Save"))
        {
            objpenBo.POLICYID = DdlPolicy.SelectedValue.Trim().ToString();
            objpenBo.ENTITYCODE = Convert.ToString(Session["entitycode"]);
            objpenBo.DELAYSTARTRANGE = TxtDelayStart.Text.Trim();
            isenable = objpenBal.Existrow(objpenBo);
        }

        return isenable;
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
            string cachkey = entitycode + "_PenaltyMaster";

            if (Cache[cachkey] == null)
            {
                FillPenaltyMaster();
            }
            dt = (DataTable)Cache[cachkey];
            dv = new DataView(dt);
            dv.Sort = sortExpression + direction;
            GridPenalty.DataSource = dv;
            GridPenalty.DataBind();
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
