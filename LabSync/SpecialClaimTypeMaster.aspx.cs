/*'*****************************************************************************************************
'   File Name			: VillageCardFamilyMaster.aspx.cs
'   Author Name		    :   
'   Date of creation	: 
'   Summary				: VillageCardFamilyMaster form
'   Revision History
'   Date                Changed By              Summary
'-------------------------------------------------------------------------------------------------------
'   [date changed]      [name]           		[summary of change made. You can place the 
'															Issue number if change is made against any
'															Issue else place a summary of change made.]
 * 21/04/2011           Shilpa.V                Code managebility to 3-tier architecture.
 * 21/06/2011           Amit Dixit              Convert Oracal To Oledb 
' *****************************************************************************************************/

using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class LabSync_SpecialClaimTypeMaster : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    int cachexp = 5;
    SpecialClaimTypeMasterBAL ClaimBal = new SpecialClaimTypeMasterBAL();
    PAYER_SPECIALCLAIMTYPE ClaimBo = new PAYER_SPECIALCLAIMTYPE();
    private const string ASCENDING = " ASC";
    private const string DESCENDING = " DESC";
    int CacheExp = 5;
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
                Lblmsg.Text = "";
                
                if (!IsPostBack)
                {
                    TextBox[] BillAmnt = new TextBox[] { TxtNumPolicy, TxtValuePolicy, TxtNumMember, TxtValueMember };
                    for (int i = 0; i < BillAmnt.Length; i++)
                    {
                        BillAmnt[i].Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                        BillAmnt[i].Attributes.Add("onpaste", "JavaScript:return false;");
                    }
                    FillClaimData();
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be network problem !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
    }

    protected void BtnItemUpdate_OnClick(object sender, EventArgs e)
    {
        if (FinalValidation())
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            string query = "";
            string msg = "";
            try
            {
                ClaimBo.BtnType = BtnItemUpdate.Text;
                ClaimBo.ClaimTId = Convert.ToString(ViewState["claimid"]);
                ClaimBo.ClaimType = TxtItemType.Text.Trim().ToUpper();
                ClaimBo.EntityCode = entitycode;
                ClaimBo.NoPerPolicy = TxtNumPolicy.Text.Trim();
                ClaimBo.ValuePerPolicy = TxtValuePolicy.Text.Trim();
                ClaimBo.NoPerMember = TxtNumMember.Text.Trim();
                ClaimBo.ValuerPerMember = TxtValueMember.Text.Trim();
                ClaimBo.UpdatedBy = Convert.ToString(Session["userid"]);
                ClaimBal.ItemUpdate(ClaimBo);
                if (BtnItemUpdate.Text == "Save")
                {
                    msg = "Special Claim Type information has been Created !! ";
                }
                else
                {
                    msg = "Special Claim Type information has been Updated !! ";
                }
                Lblmsg.Text = msg;
                ResetFields();
                FillClaimData();
                ClaimBal.GetPayerSpecialClaimType(entitycode);
            }
            catch (HttpException ex)
            {
                Lblmsg.Text = "There seems to be network problem !!";
            }
            catch (Exception ex)
            {
                Lblmsg.Text = ex.ToString();
            }
            finally
            {
                 string Cachekey = "Entity_ClaimData" + Session.SessionID;
                 if (Cache[Cachekey] == null)
                 {
                     Cache.Remove(Cachekey);
                 }

            }
        }
    }

    protected void BtnCancel_Click(object sender, EventArgs e)
    {
        try
        {
            ResetFields();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be network problem !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
    }

    protected void GVItem_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        DataTable dt = null;
        try
        {
            string Cachekey = "Entity_ClaimData" + Session.SessionID;
            if (Cache[Cachekey] == null)
            {
                FillClaimData();
            }
            dt = (DataTable)Cache[Cachekey];
            GVItem.PageIndex = e.NewPageIndex;
            GVItem.DataSource = dt;
            GVItem.DataBind();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = ex.ToString() + "\n There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "\n There seems to be an Exception. Please inform the IT Team!!";
        }
        finally
        {
            if (dt != null) { dt.Dispose(); }
        }
    }

    protected void GVItem_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            BtnItemUpdate.Text = "Update";
            ViewState["claimid"] = GVItem.SelectedDataKey.Values["CLAIMTYPEID"].ToString();
            TxtItemType.Text = GVItem.SelectedRow.Cells[0].Text.Trim();
            TxtNumPolicy.Text = GVItem.SelectedRow.Cells[1].Text.Trim();
            TxtValuePolicy.Text = GVItem.SelectedRow.Cells[2].Text.Trim();
            TxtNumMember.Text = GVItem.SelectedRow.Cells[3].Text.Trim();
            TxtValueMember.Text = GVItem.SelectedRow.Cells[4].Text.Trim();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be network problem !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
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
            Lblmsg.Text = ex.ToString() + "\n There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString() + "\n There seems to be an Exception. Please inform the IT Team!!";
        }
    }

    #endregion

    #region PRIVATE METHODS
    private void FillClaimData()
    {
        string EntityCode = Convert.ToString(Session["entitycode"]);
        DataTable dt = null;
        ClaimBo.EntityCode = EntityCode;
        string Cachekey = "Entity_ClaimData" + Session.SessionID;
        try
        {
            dt = new DataTable();
            dt = ClaimBal.FillClaimData(ClaimBo);
            Cache.Insert(Cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
            GVItem.DataSource = dt;
            GVItem.DataBind();
            if (dt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no data to show !!";
            }
        }
        finally
        {
            if(dt !=null)
            dt.Dispose();
        }
    }

    private bool FinalValidation()
    {
        if (TxtItemType.Text.Trim().Length < 2)
        {
            Lblmsg.Text = " Please Enter a Special Claim Type !! ";
            return false;
        }
        else if (TxtNumPolicy.Text.Trim().Length < 1)
        {
            Lblmsg.Text = " Please Enter a #/Policy(Family) !! ";
            return false;
        }
        else if (TxtValuePolicy.Text.Trim().Length < 1)
        {
            Lblmsg.Text = " Please Enter a Value/Policy(Family) !! ";
            return false;
        }
        else if (TxtNumMember.Text.Trim().Length < 1)
        {
            Lblmsg.Text = " Please Enter a  #/Member !! ";
            return false;
        }
        else if (TxtValueMember.Text.Trim().Length < 1)
        {
            Lblmsg.Text = " Please Enter a Value/Member !! ";
            return false;
        }
        TextBox[] BillAmnt = new TextBox[] { TxtNumPolicy, TxtValuePolicy, TxtNumMember, TxtValueMember };
        long result1;
        for (int i = 0; i < BillAmnt.Length; i++)
        {
            if (BillAmnt[i].Text.Trim().Length > 0)
            {
                if (!Int64.TryParse(BillAmnt[i].Text.Trim(), out result1))
                {
                    Lblmsg.Text = "Please Enter special Calim type value in Number !! ";
                    return false;
                }
            }
        }
        return true;
    }

    private void ResetFields()
    {
        BtnItemUpdate.Text = "Save";
        TxtItemType.Text = "";
        TxtNumMember.Text = "";
        TxtNumPolicy.Text = "";
        TxtValueMember.Text = "";
        TxtValuePolicy.Text = "";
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
            string Cachekey = "Entity_ClaimData" + Session.SessionID;
            if (Cache[Cachekey] == null)
            {
                FillClaimData();
            }
            dt = (DataTable)Cache[Cachekey];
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
