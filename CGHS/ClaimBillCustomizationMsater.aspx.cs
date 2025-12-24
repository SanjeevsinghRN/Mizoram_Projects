using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;
using System.Configuration;

public partial class CGHS_ClaimBillCustomisationMsater : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    ClaimBillCustomizationMsaterBAL objClaimBillCustomizationMsaterBAL = null;
    NewEntityBAL objNewEntityBAL = null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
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
                objNewEntityBAL = new NewEntityBAL();
                if (!IsPostBack)
                {

                    TrvClaimCust.Attributes.Add("onclick", "OnTreeClick(event)");
                    fillentityname();
                    //TrvClaimCust.CollapseAll();
                }
            }
        }
        catch (HttpException ex)
        {
            lblMessage.Text = "There seems to be Network Exception. Please inform the IT Team." + ex.Message;
        }
        catch (Exception ex)
        {
            lblMessage.Text = "There seems to be an Exception." + ex.Message;
        }
    }

    protected void ddlEntity_SelectedIndexChanged(object sender, EventArgs e)
    {
        string entitycode = "";
        try
        {
            lblMessage.Text = null;
            entitycode = ddlEntity.SelectedValue.ToString();
            string cachekey = "ClaimsRowVisible " + "_" + entitycode;
            if (Cache[cachekey] != null)
            {
                Cache.Remove(cachekey);
            }
            FillClaimsGrid(entitycode);
            TrvClaimCust.ExpandDepth = 1;
            foreach (TreeNode parent in TrvClaimCust.Nodes)
            {
                parent.Checked = false;
                foreach (TreeNode child in parent.ChildNodes)
                {
                    child.Checked = false;
                    foreach (TreeNode leaf in child.ChildNodes)
                    {
                        leaf.Checked = false;
                    }
                }
            }
            BindCheckTreeView();
        }
        catch (HttpException ex)
        {
            lblMessage.Text = "There seems to be Network Exception. Please inform the IT Team." + ex.Message;
        }
        catch (Exception ex)
        {
            lblMessage.Text = "There seems to be an Exception." + ex.Message;
        }
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        if (finalvalidation())
        {
            string userid = "";
            string entitycode = "";
            string createdon = "";
            try
            {
                userid = Convert.ToString(Session["userid"]);
                entitycode = ddlEntity.SelectedValue.ToString();
                objClaimBillCustomizationMsaterBAL = new ClaimBillCustomizationMsaterBAL();
                DateTime CreatedDate = Convert.ToDateTime(System.DateTime.Now.ToString());
                createdon = Convert.ToString(CreatedDate);
                SubmitClaimsCust(TrvClaimCust, userid, createdon, entitycode);
                TrvClaimCust.CollapseAll();
                string cachekey = "ClaimsRowVisible " + "_" + entitycode;
                if (Cache[cachekey] != null)
                {
                    Cache.Remove(cachekey);
                }
                FillClaimsGrid(entitycode);
                lblMessage.Text = "Service Description saved successfully.";
                Lblmsg.Text = "";
            }
            catch (HttpException ex)
            {
                lblMessage.Text = "There seems to be an HttpException. Please inform the IT Team.";
            }
            catch (Exception ex)
            {
                lblMessage.Text = "There seems to be an Exception. Please inform the IT Team." + ex.ToString();
            }
            finally
            {
                objClaimBillCustomizationMsaterBAL = null;
            }
        }
    }

    #endregion

    #region PRIVATE METHODS

    private void fillentityname()
    {
        try
        {
            objNewEntityBAL = new NewEntityBAL();
            DataTable EntitynameDT = new DataTable();
            EntitynameDT = objNewEntityBAL.GetALLTPA();
            if (EntitynameDT != null)
            {
                if (EntitynameDT.Rows.Count > 0)
                {
                    ddlEntity.DataSource = EntitynameDT;
                    ddlEntity.DataTextField = Convert.ToString(EntitynameDT.Columns[1]);
                    ddlEntity.DataValueField = Convert.ToString(EntitynameDT.Columns[0]);
                    ddlEntity.DataBind();
                    ddlEntity.Items.Insert(0, "Select");
                    ddlEntity.Items[0].Value = "0"; 
                }
            }
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

    private void FillClaimsGrid(string entitycode)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            objClaimBillCustomizationMsaterBAL = new ClaimBillCustomizationMsaterBAL();
            string cachekey = "ClaimsRowVisible " + "_" + entitycode;
            if (Cache[cachekey] == null)
            {
                dt = objClaimBillCustomizationMsaterBAL.FillClaimsCustMasterGrid(entitycode);
                Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(300));
            }
            dt = (DataTable)Cache[cachekey];
            GvPackageGrade.DataSource = dt;
            GvPackageGrade.DataBind();
        }
        catch (Exception ex)
        {
            throw (ex);
        }
        finally
        {
            objClaimBillCustomizationMsaterBAL = null;
        }
    }

    private void SubmitClaimsCust(TreeView TrvClaimCust,string userid,string createdon, string entitycode)
    {
        try
        {
            DataTable dtClaimsHeading = new DataTable();
            dtClaimsHeading.Columns.Add("Heading");
            dtClaimsHeading.Columns.Add("SubHeading");
            dtClaimsHeading.Columns.Add("RowId");
            if (TrvClaimCust.CheckedNodes.Count > 0)
            {
                foreach (TreeNode parent in TrvClaimCust.Nodes)
                {
                    if (parent.Checked.Equals(true))
                    {
                        string a = parent.Text;
                    }
                    foreach (TreeNode child in parent.ChildNodes)
                    {
                        if (child.Checked.Equals(true))
                        {
                            DataRow dr = dtClaimsHeading.NewRow();
                            dr["Heading"] = child.Text;
                            dr["SubHeading"] = child.Text;
                            dr["RowId"] = child.Value;
                            dtClaimsHeading.Rows.Add(dr);
                            foreach (TreeNode leaf in child.ChildNodes)
                            {
                                dr = dtClaimsHeading.NewRow();
                                dr["Heading"] = child.Text;
                                if (leaf.Checked.Equals(true))
                                {
                                    dr["SubHeading"] = leaf.Text;
                                    dr["RowId"] = leaf.Value;
                                    dtClaimsHeading.Rows.Add(dr);
                                }
                            }
                        }
                        else if (child.Checked.Equals(false))
                        {
                            foreach (TreeNode leaf in child.ChildNodes)
                            {
                                DataRow dr = dtClaimsHeading.NewRow();
                                dr["Heading"] = child.Text;
                                if (leaf.Checked.Equals(true))
                                {
                                    dr["SubHeading"] = leaf.Text;
                                    dr["RowId"] = leaf.Value;
                                    dtClaimsHeading.Rows.Add(dr);
                                }
                            }
                        }
                    }
                }
            }
            objClaimBillCustomizationMsaterBAL.SaveClaimsBillHeadings(dtClaimsHeading, userid, createdon, entitycode);
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    private bool finalvalidation()
    {
        if (ddlEntity.SelectedIndex == 0)
        {
            Lblmsg.Text = "Please Select Entity Name.";
            return false;
        }
        if (TrvClaimCust.CheckedNodes.Count == 0)
        {
            Lblmsg.Text = "Please check atleast one checkbox.";
            return false;
        }
        return true;
    }

    private void BindCheckTreeView()
    {
        DataTable dt = new DataTable();
        try
        {
            string entitycode = ddlEntity.SelectedValue.ToString();
            string cachekey = "ClaimsRowVisible " + "_" + entitycode;
            if (Cache[cachekey] != null)
            {
                dt = (DataTable)Cache[cachekey];
            }
            else
            {
                dt = objClaimBillCustomizationMsaterBAL.FillClaimsCustMasterGrid(entitycode);
            }
            foreach (TreeNode parent in TrvClaimCust.Nodes)
            {
                string a = parent.Text;
                foreach (TreeNode child in parent.ChildNodes)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        string d = dt.Rows[i][1].ToString();
                        string b = child.Text;
                        if ((b).Equals(d))
                        {
                            
                            child.Checked = true;
                        }
                        foreach (TreeNode leaf in child.ChildNodes)
                        {
                            string c = leaf.Text;
                            if ((c).Equals(d))
                            {
                                leaf.Checked = true;
                                break;
                            }
                        }
                    }
                }
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    #endregion 
}
