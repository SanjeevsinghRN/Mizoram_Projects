/*'**************************************************************************************************
'   File Name			: MasterTypeAffiliationDataSet.aspx.cs
'   Author Name		    :   
'   Date of creation	: 
'   Summary				: MasterTypeAffiliationDataSet Page
'   Revision History
'   Date                Changed By              Summary
'--------------------------------------------------------------------------
'   [date changed]      [name]           		[summary of change made. You can place the 
'												 Issue number if change is made against any
'												 Issue else place a summary of change made.]
 * 07/09/2012           Rahul Shukla             Initial webform and Logic Design for Master Type Affiliation DataSet Creation to create Category & Sub Category Concept
 * 17/09/2012           Rekha Singh              Affiliation of master type data
 * 21/09/2012           Rekha Singh              Message Corrected.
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

public partial class MastersNew_MasterTypeAffiliationDataSet : System.Web.UI.Page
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
                ObjectDataSource1.TypeName = "MasterDataAff";
                GVDocType.DataSourceID = "ObjectDataSource1";

                if (!IsPostBack)
                {
                    BtnSaveUpdate.Attributes.Add("OnClick", "javascript:return FormFieldValidate();");
                    fillDDLMastertype();
                    fillmasterDataAffGrid();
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
            string category = GVDocType.SelectedRow.Cells[1].Text.Trim();
            string subcategory = GVDocType.SelectedRow.Cells[2].Text.Trim();
            string MDATA = GVDocType.SelectedRow.Cells[3].Text.Trim();
            string SUBMDATA = GVDocType.SelectedRow.Cells[4].Text.Trim();
            if (DdlMasterType.Items.FindByText(category) != null)
            {
                DdlMasterType.Items.FindByText(category).Selected = true;
            }
            fillDDL();
            DdlMasterType1.ClearSelection();
            DdlMasterTypeData.ClearSelection();
            DdlMasterType1Data.ClearSelection();

            if (DdlMasterType1.Items.FindByText(subcategory) != null)
            {
                DdlMasterType1.Items.FindByText(subcategory).Selected = true;
            }
            if (DdlMasterTypeData.Items.FindByText(MDATA) != null)
            {
                DdlMasterTypeData.Items.FindByText(MDATA).Selected = true;
            }
            if (DdlMasterType1Data.Items.FindByText(SUBMDATA) != null)
            {
                DdlMasterType1Data.Items.FindByText(SUBMDATA).Selected = true;
            }
            DdlMasterType.Enabled = false;
            DdlMasterType1.Enabled = false;
            ViewState["Affid"] = GVDocType.SelectedDataKey.Value.ToString();
            //TxtDocType.Text = GVDocType.SelectedRow.Cells[2].Text.Replace("&nbsp;", "").Trim();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be network problem. " + ex.ToString();
        }
    }

    protected void BtnSaveUpdate_Click(object sender, EventArgs e)
    {
        string entitycode = Convert.ToString(Session["entitycode"]);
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
            if (DdlMasterTypeData.SelectedIndex == 0)
            {
                Lblmsg.Text = "Please Select Master Type Data.";
                return;
            }
            else if (DdlMasterType1Data.SelectedIndex == 0)
            {
                Lblmsg.Text = "Please Select Sub Master Type Data.";
                return;
            }
            else if (DdlMasterType1Data.SelectedItem.Text.Equals(DdlMasterType1.SelectedItem.Text))
            {
                Lblmsg.Text = "Master Type Data Should not be Affiliated with same Master Type Data.";
                return;
            }

            string userid = Convert.ToString(Session["userid"]);
            string MDATAID = DdlMasterTypeData.SelectedItem.Value.Trim();
            string SUBMDATAID = DdlMasterType1Data.SelectedItem.Value.Trim();
            objMasterTypeBAL = new MasterTypeBAL();
            bool IsTrue = objMasterTypeBAL.ExistsMasterDataAff(MDATAID, SUBMDATAID, entitycode);
            string SUBMID = DdlMasterType1.SelectedItem.Value.Trim();
            string MID = DdlMasterType.SelectedItem.Value.Trim();
            if (!IsTrue)
            {
                objMasterTypeBAL.SaveUpdateMasterDataAff(MID, SUBMID, userid, BtnSaveUpdate.Text.Trim(), entitycode, MDATAID, SUBMDATAID, Convert.ToString(ViewState["Affid"]).Trim());
                Lblmsg.Text = "Master Type Data " + DdlMasterTypeData.SelectedItem.Text + " is Affiliated with SubMaster Type Data " + DdlMasterType1Data.SelectedItem.Text + ".";
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Master Type Data Affiliation is already exist.');", true);
                Lblmsg.Text = "Master Type Data Affiliation is already exist.";
            }
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be network problem. " + ex.ToString();
        }
        finally
        {
            clearmastertypedata();
            fillmasterDataAffGrid();
        }
    }

    protected void BtnClear_Click(object sender, EventArgs e)
    {
        clearmastertypedata();
    }

    protected void DdlMasterType_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            fillDDL();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be network problem. " + ex.ToString();
        }
    }

    protected void DdlMasterType1_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        DataTable dt = null;
        DataTable newdt2 = null;

        try
        {
            objMasterTypeBAL = new MasterTypeBAL();
            string entitycode = Convert.ToString(Session["entitycode"]);
            String SUBMID = "";
            string cachekey = "MasterTypeAff_" + entitycode;
            dt = (DataTable)Cache[cachekey];
            if (dt.Rows.Count > 0)
            {
                SUBMID = DdlMasterType1.SelectedValue.ToString().Trim();
                newdt2 = objMasterTypeBAL.fillmasterDataAff("", SUBMID, entitycode);
                DdlMasterType1Data.Items.Clear();
                DdlMasterType1Data.DataSource = newdt2;
                DdlMasterType1Data.DataTextField = Convert.ToString(newdt2.Columns["MASTER_DATA"]);
                DdlMasterType1Data.DataValueField = Convert.ToString(newdt2.Columns["MASTER_TYPE_DATA_ID"]);
                DdlMasterType1Data.DataBind();
            }
            else
            {
                DdlMasterType1.DataSource = null;
                DdlMasterType1.DataBind();
            }
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be network problem. " + ex.ToString();
        }
    }
    # endregion

    #region PRIVATE METHODS
    private void fillDDLMastertype()
    {
        DataTable dt = null;
        DataTable newdt = null;
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            objMasterTypeBAL = new MasterTypeBAL();
            string cachekey = "MasterTypeAff_" + entitycode;
            if (Cache[cachekey] == null)
            {
                dt = objMasterTypeBAL.fillmastertypeAff();
                Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
            }

            dt = (DataTable)Cache[cachekey];
            if (dt == null || dt.Rows.Count < 1)
            {
                DdlMasterType.DataSource = null;
                DdlMasterType.DataBind();
            }
            else
            {
                ArrayList arrlist = new ArrayList();
                newdt = new DataTable();
                newdt = dt.Clone();
                foreach (DataRow drow in dt.Rows)
                {
                    if (!arrlist.Contains(drow["MID"]))
                    {
                        newdt.ImportRow(drow);
                        arrlist.Add(drow["MID"]);
                    }
                }
                DdlMasterType.DataSource = newdt;
                DdlMasterType.DataTextField = Convert.ToString(newdt.Columns["MIDDESC"]);
                DdlMasterType.DataValueField = Convert.ToString(newdt.Columns["MID"]);
                DdlMasterType.DataBind();
                DdlMasterType.Items.Insert(0, "Select");
                DdlMasterType.Items[0].Value = "Select";
            }
        }
        finally
        {
            if (dt != null) dt.Dispose();
            if (newdt != null) newdt.Dispose();
        }
    }

    private void clearmastertypedata()
    {
        BtnSaveUpdate.Text = "Save";
        DdlMasterType.SelectedIndex = 0;
        DdlMasterType1.Items.Clear();
        DdlMasterTypeData.Items.Clear();
        DdlMasterType1Data.Items.Clear();
        DdlMasterType.Enabled = true;
        DdlMasterType1.Enabled = true;
    }

    private void fillmasterDataAffGrid()
    {
        DataTable dt = null;
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            objMasterTypeBAL = new MasterTypeBAL();
            string cachekey = "MasterDataAff_" + entitycode;

            dt = objMasterTypeBAL.fillmasterDataAffGrid(entitycode);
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

    private void fillDDL()
    {
        DataTable dt = null;
        DataTable newdt = null;
        DataTable newdt1 = null;
        DataTable newdt2 = null;

        try
        {
            objMasterTypeBAL = new MasterTypeBAL();
            string entitycode = Convert.ToString(Session["entitycode"]);
            string MID = DdlMasterType.SelectedValue.ToString().Trim();
            String SUBMID = "";
            string cachekey = "MasterTypeAff_" + entitycode;
            dt = (DataTable)Cache[cachekey];
            if (dt.Rows.Count > 0)
            {
                newdt = dt.Clone();
                DataRow[] dr = dt.Select("MID='" + MID + "'");

                foreach (DataRow row in dr)
                {
                    newdt.ImportRow(row);
                }
                DdlMasterType1.Items.Clear();
                DdlMasterType1.DataSource = newdt;
                DdlMasterType1.DataTextField = Convert.ToString(newdt.Columns["SUBMIDDESC"]);
                DdlMasterType1.DataValueField = Convert.ToString(newdt.Columns["SUBMID"]);
                DdlMasterType1.DataBind();

                newdt1 = objMasterTypeBAL.fillmasterDataAff(MID, "", entitycode);
                DdlMasterTypeData.Items.Clear();
                DdlMasterTypeData.DataSource = newdt1;
                DdlMasterTypeData.DataTextField = Convert.ToString(newdt1.Columns["MASTER_DATA"]);
                DdlMasterTypeData.DataValueField = Convert.ToString(newdt1.Columns["MASTER_TYPE_DATA_ID"]);
                DdlMasterTypeData.DataBind();

                SUBMID = DdlMasterType1.SelectedValue.ToString().Trim();
                newdt2 = objMasterTypeBAL.fillmasterDataAff("", SUBMID, entitycode);
                DdlMasterType1Data.Items.Clear();
                DdlMasterType1Data.DataSource = newdt2;
                DdlMasterType1Data.DataTextField = Convert.ToString(newdt2.Columns["MASTER_DATA"]);
                DdlMasterType1Data.DataValueField = Convert.ToString(newdt2.Columns["MASTER_TYPE_DATA_ID"]);
                DdlMasterType1Data.DataBind();
            }
            else
            {
                DdlMasterType1.DataSource = null;
                DdlMasterType1.DataBind();
            }
        }
        finally
        {
            if (dt != null) dt.Dispose();
            if (newdt != null) newdt.Dispose();
            if (newdt1 != null) newdt1.Dispose();
            if (newdt2 != null) newdt2.Dispose();
        }
    }
    #endregion

}
