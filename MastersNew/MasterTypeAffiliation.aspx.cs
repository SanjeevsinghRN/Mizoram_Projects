/*'**************************************************************************************************
'   File Name			: MasterTypeAffiliation.aspx.cs
'   Author Name		    :   
'   Date of creation	: 
'   Summary				: MasterTypeAffiliation Page
'   Revision History
'   Date                Changed By              Summary
'--------------------------------------------------------------------------
'   [date changed]      [name]           		[summary of change made. You can place the 
'												 Issue number if change is made against any
'												 Issue else place a summary of change made.]
 * 07/09/2012           Rahul Shukla             Initial webform and Logic Design for Master Type Affiliation to create Category & Sub Category Concept
 * 17/09/2012           Rekha Singh              Affiliation of Mater type
 * 21/09/2012           Rekha Singh              added message for already used dataset while updation.
 * 28/09/2012           Santhosh                 Migrated from oracle to sql version.    
' **************************************************************************************************/

using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

public partial class MastersNew_MasterTypeAffiliation : System.Web.UI.Page
{
    # region PRIVATE FIELDS
    MasterTypeBAL objMasterTypeBAL = null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    # endregion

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
                Lblmsg.Text = "";
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "MasterTypeAff";
                GVDocType.DataSourceID = "ObjectDataSource1";
                if (!IsPostBack)
                {
                    BtnSaveUpdate.Attributes.Add("OnClick", "javascript:return FormFieldValidate();");
                    loadmastertype();
                    fillmastertypeAff();
                }
            }
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be network problem. " + ex.ToString();
        }
    }

    protected void GVDocType_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            BtnSaveUpdate.Text = "Update";
            DdlMasterType.ClearSelection();
            DdlMasterType1.ClearSelection();
            string category = GVDocType.SelectedRow.Cells[1].Text.Trim();
            string subcategory = GVDocType.SelectedRow.Cells[2].Text.Trim();

            if (DdlMasterType.Items.FindByText(category) != null)
            {
                DdlMasterType.Items.FindByText(category).Selected = true;
            }
            if (DdlMasterType1.Items.FindByText(subcategory) != null)
            {
                DdlMasterType1.Items.FindByText(subcategory).Selected = true;
            }
            ViewState["OLDSUBMID"] = DdlMasterType1.SelectedValue.ToString().Trim();
            DdlMasterType.Enabled = false;
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be network problem. " + ex.ToString();
        }

    }

    protected void BtnSaveUpdate_Click(object sender, EventArgs e)
    {
        try
        {
            if (DdlMasterType.SelectedIndex == 0)
            {
                Lblmsg.Text = "Please Enter Master Type.";
                return;
            }
            else if (DdlMasterType1.SelectedIndex == 0)
            {
                Lblmsg.Text = "Please Enter Sub Master Type.";
                return;
            }
            else if (DdlMasterType.SelectedItem.Text.Equals(DdlMasterType1.SelectedItem.Text))
            {
                Lblmsg.Text = "Master Type Should be Affiliated with different SubMaster Type.";
                return;
            }

            string userid = Convert.ToString(Session["userid"]);
            string MID = DdlMasterType.SelectedItem.Value.Trim();
            String SUBMID = DdlMasterType1.SelectedItem.Value.Trim();
            objMasterTypeBAL = new MasterTypeBAL();
            string oldSubMid = Convert.ToString(ViewState["OLDSUBMID"]);
            bool IsTrue = objMasterTypeBAL.ExistsMasterTypeAff(MID, SUBMID, oldSubMid);

            if (!IsTrue)
            {
                objMasterTypeBAL.SaveUpdateMasterTypeAff(MID, SUBMID, oldSubMid, userid, BtnSaveUpdate.Text.Trim());
                Lblmsg.Text = "Master type " + DdlMasterType.SelectedItem.Text + " is Affiliated with SubMaster Type " + DdlMasterType1.SelectedItem.Text + ".";
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Master type Affiliation is already exist or in use.');", true);
                Lblmsg.Text = "Master type Affiliation is already exist or in use.";
            }
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be network problem. " + ex.ToString();
        }
        finally
        {
            clearmastertypedata();
            fillmastertypeAff();
        }
    }

    protected void BtnClear_Click(object sender, EventArgs e)
    {
        try
        {
            clearmastertypedata();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be network problem. " + ex.ToString();
        }

    }
    # endregion

    #region PRIVATE METHOD
    private void loadmastertype()
    {
        objMasterTypeBAL = new MasterTypeBAL();
        string cachekey = "MastertypeDDL";

        DataTable dt = new DataTable();
        if (Cache[cachekey] == null)
        {
            dt = objMasterTypeBAL.loadmastertype();
            Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
        }
        dt = (DataTable)Cache[cachekey];
        DdlMasterType.DataSource = dt;
        DdlMasterType.DataTextField = Convert.ToString(dt.Columns["MASTER_TYPE_DESC"]);
        DdlMasterType.DataValueField = Convert.ToString(dt.Columns["MASTER_TYPE_CODE"]);
        DdlMasterType.DataBind();
        DdlMasterType.Items.Insert(0, "Select");
        DdlMasterType.Items[0].Value = "Select";
        if (dt == null && dt.Rows.Count < 1)
        {
            Lblmsg.Text = "There is no item to show";
        }

        DdlMasterType1.DataSource = dt;
        DdlMasterType1.DataTextField = Convert.ToString(dt.Columns["MASTER_TYPE_DESC"]);
        DdlMasterType1.DataValueField = Convert.ToString(dt.Columns["MASTER_TYPE_CODE"]);
        DdlMasterType1.DataBind();
        DdlMasterType1.Items.Insert(0, "Select");
        DdlMasterType1.Items[0].Value = "Select";
    }

    private void fillmastertypeAff()
    {
        DataTable dt = null;
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            objMasterTypeBAL = new MasterTypeBAL();
            string cachekey = "MasterTypeAff_" + entitycode;
            dt = objMasterTypeBAL.fillmastertypeAff();
            Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
            dt = (DataTable)Cache[cachekey];
            if (dt == null || dt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is Data to Show";
            }
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    private void clearmastertypedata()
    {
        BtnSaveUpdate.Text = "Save";
        DdlMasterType.SelectedIndex = 0;
        DdlMasterType1.SelectedIndex = 0;
        DdlMasterType.Enabled = true;
    }

    #endregion

}
