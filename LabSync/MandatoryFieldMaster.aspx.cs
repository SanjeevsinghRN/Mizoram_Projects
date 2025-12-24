using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;


public partial class LabSync_MandatoryFieldMaster : System.Web.UI.Page
{
    MandatoryFieldMasterBAL MandatoryFieldMasterBALobj = null;

    #region PUBLIC METHODS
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
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "MandatoryFieldMasterData";
                GridAff.DataSourceID = "ObjectDataSource1";

                Lblmsg.Text = "";
                if (!IsPostBack)
                {
                    FillWebForm();
                    FillGrid("", Convert.ToString(Session["entitycode"]));
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Problem !! " + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an exception !! " + ex.ToString();
        }
    }

    protected void DdlWebform_OnSelectedIndexChanged(object sender, EventArgs e)
    {

        try
        {
            string webformid = DdlWebform.SelectedItem.Value;
            string entitycode = Convert.ToString(Session["entitycode"]);
            FillGrid(webformid, entitycode);
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Problem !! " + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an exception !! " + ex.ToString();
        }
        finally
        {
            if (MandatoryFieldMasterBALobj != null) MandatoryFieldMasterBALobj = null;
        }
    }

    protected void GridAff_OnRowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                string status = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "ISMANDATORY"));
                LinkButton link2 = (LinkButton)e.Row.FindControl("lnkmandaotory");
                link2.CommandArgument = Convert.ToString(e.Row.RowIndex);
                if (status.Equals("Y"))
                {
                    link2.Text = "Disable";
                }
                else
                {
                    link2.Text = "Enable";
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Problem !! " + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an exception !!" + ex.ToString();
        }
    }

    protected void GridAff_OnRowCommand(object sender, GridViewCommandEventArgs e)
    {
        string message = "";
        string flag = "";
        //LinkButton lb = (LinkButton)e.CommandSource;
        //GridViewRow gvr = (GridViewRow)lb.NamingContainer;
        try
        {
            if (e.CommandName == "Mandatory_Enable")
            {
                bool emailsend = false;
                int index = Convert.ToInt32(e.CommandArgument);
                //LinkButton billstatus = (LinkButton)GridAff.Rows[gvr.RowIndex].FindControl("lnkmandaotory");
                LinkButton billstatus = (LinkButton)GridAff.Rows[index].FindControl("lnkmandaotory");
                //string controlid = Convert.ToString(GridAff.DataKeys[gvr.RowIndex].Values["CONTROLID"]);
                string controlid = Convert.ToString(GridAff.DataKeys[index].Values["CONTROLID"]);
                //string webControlID = Convert.ToString(GridAff.Rows[gvr.RowIndex].Cells[0].Text);
                string webControlID = Convert.ToString(GridAff.Rows[index].Cells[0].Text);
                //TextBox txtMsg = (TextBox)GridAff.Rows[gvr.RowIndex].FindControl("txtwarningmsg");
                //TextBox txtMsg = (TextBox)GridAff.Rows[index].FindControl("txtwarningmsg");
                TextBox txtErrMsg = (TextBox)GridAff.Rows[index].FindControl("txtwarningmsg");
                if (txtErrMsg.Text.Length < 3)
                {
                    Lblmsg.Text = "Please Enter Warning Message.";
                    return;
                }
                string entitycode = Convert.ToString(Session["entitycode"]);
                string userid = Convert.ToString(Session["userid"]);
                string stat = "N";
                string errMsg = "";

                errMsg = txtErrMsg.Text.Trim();
                if (billstatus.Text.Equals("Enable"))
                {
                    stat = "Y";
                }

                MandatoryFieldMasterBALobj = new MandatoryFieldMasterBAL();
                bool isStatPresent = MandatoryFieldMasterBALobj.isStatPresent(controlid, entitycode);
                if (isStatPresent)
                {
                    MandatoryFieldMasterBALobj.InsertUpdateMandatoryField(controlid, entitycode, stat, errMsg, userid, "update");
                    if (stat.Equals("Y"))
                    {
                        message = "Mandatory validation has been Enabled for " + webControlID;
                    }
                    else
                    {
                        message = "Mandatory validation has been Disabled for " + webControlID;
                    }
                }
                else
                {
                    MandatoryFieldMasterBALobj.InsertUpdateMandatoryField(controlid, entitycode, stat, errMsg, userid, "insert");
                    message = "Mandatory validation has been Enabled for " + webControlID;
                }
                string formid = DdlWebform.SelectedItem.Value;
                string cachekey = "MandatoryInputFields_" + formid + "_" + entitycode;
                if (Cache[cachekey] != null)
                {
                    Cache.Remove(cachekey);
                }
            }
            Lblmsg.Text = message;
            if ((DdlWebform.SelectedIndex > 0))
            {
                FillGrid(DdlWebform.SelectedItem.Value, Convert.ToString(Session["entitycode"]));
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be Network Problem !! " + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an exception !!" + ex.ToString();
        }
    }
    #endregion

    #region PRIVATE METHODS
    private void FillWebForm()
    {
        DataTable dt = null;
        try
        {
            string CacheKey = "HSPPN_WebForms";
            if (Cache[CacheKey] == null)
            {
                Pharmacy.CreateWebFormsCache();
            }
            dt = (DataTable)Cache[CacheKey];

            if (dt.Rows.Count > 0)
            {
                DdlWebform.DataSource = dt;
                DdlWebform.DataValueField = Convert.ToString(dt.Columns["FORMID"]);
                DdlWebform.DataTextField = Convert.ToString(dt.Columns["FORMNAME"]);
                DdlWebform.DataBind();
            }
            DdlWebform.Items.Insert(0, "Select WebForm");
        }
        finally
        {
            if (dt != null) { dt.Dispose(); }
        }
    }

    private void FillGrid(string webformid, string entitycode)
    {
        MandatoryFieldMasterBALobj = new MandatoryFieldMasterBAL();
        try
        {
            DataTable dt = new DataTable();
            dt = MandatoryFieldMasterBALobj.FillGrid(webformid, entitycode);
            string cachekey = "mandatoryfield_" + Convert.ToString(Session.SessionID);
            Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
            if (dt.Rows.Count < 1)
            {
                Lblmsg.Text = "No items to show !!";
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (MandatoryFieldMasterBALobj != null) MandatoryFieldMasterBALobj = null;
        }
    }
    #endregion
}
