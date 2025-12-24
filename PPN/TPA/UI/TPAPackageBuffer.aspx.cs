/*'*****************************************************************************************************
'   File Name			: TPAPackageBuffer.aspx.cs
'   Author Name		    :   
'   Date of creation	: 
'   Summary				: TPA Package Buffer form
'   Revision History
'   Date                Changed By              Summary
'-------------------------------------------------------------------------------------------------------
'   [date changed]      [name]           		[summary of change made. You can place the 
'															Issue number if change is made against any
'															Issue else place a summary of change made.]
 * 26/10/2012           Shyjith. KV             Page design and Technical design
 * 26/10/2012           Lakshmikanth.DV         Done coding for this page
 * 07/12/2012           Shyjith. KV             Enable/Disable functionality,New validation
 * 25/01/2013           Raj Sharma              "Is Commitee approval required" functionality,New validation
' *****************************************************************************************************/

using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
public partial class PPN_TPA_UI_PackageBuffer : System.Web.UI.Page
{
    #region PRIVATE FIELSD

    HelperBAL ObjHelperBAL = null;
    TPAPackageBufferBAL ObjTPAPackageBufferBAL = null;
    int cachexp = 5;
    private const string ASCENDING = " ASC";
    private const string DESCENDING = " DESC";
    PolicyBAL objPolicyBAL = null;
    MasterTypeBAL objMasterTypeBAL = null;
    #endregion

    #region EVENT METHODS

    protected void Page_Load(object sender, EventArgs e)
    {

        try
        {
            
            if (Session["userid"] == null)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('../../../hConnect/LoginPPN.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
            }
            else
            {
                Lblmsg.Text = "";

                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "BufferPolicyProduct";
                GVPackageBuffer.DataSourceID = "ObjectDataSource1";

                txtPackage.Attributes.Add("onfocus", "javascript:SetContextKey('onload');");
                txtPackage.Attributes.Add("onkeyup", "javascript:ValidatePackageAval();");
                txtPackage.Attributes.Add("onBlur", "javascript:ValidatePackagename();");
                txtBufferAmt.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                txtBufferAmt.Attributes.Add("OnPaste", "javascript:return false;");
                


                if (!IsPostBack)
                {
                    objMasterTypeBAL = new MasterTypeBAL();
                    DataTable dtBSIC = objMasterTypeBAL.GetMasterTypeData("BSIC", "HSPRINT");
                    if (dtBSIC.Rows.Count > 0)
                    {
                        txtBsi_Calc.Text = dtBSIC.Rows[0]["MASTER_DATA"].ToString();
                        hidBsi_Calc.Value = dtBSIC.Rows[0]["MASTER_TYPE_DATA_ID"].ToString();
                    }

                    DataTable dtBSI_BUFFER = objMasterTypeBAL.GetMasterTypeData("BSI_BUFFER", "HSPRINT");
                    if (dtBSI_BUFFER.Rows.Count > 0)
                    {
                        string BSI_BUFFER = dtBSI_BUFFER.Rows[0]["MASTER_DATA"].ToString();
                        hidBsi_Buffer.Value = dtBSI_BUFFER.Rows[0]["MASTER_TYPE_DATA_ID"].ToString();
                        ddlBsi_Buffer.ClearSelection();
                        if (ddlBsi_Buffer.Items.FindByText(BSI_BUFFER.Trim()) != null)
                        {
                            ddlBsi_Buffer.Items.FindByText(BSI_BUFFER.Trim()).Selected = true; ;
                        }
                    }

                    BtnBack.Visible = false;
                    Hidentitycode.Value = Convert.ToString(Session["entitycode"]);
                    GetProdutDetails();
                    if (Session["PolicyProduct"] != null)
                    {
                        if (ddlPolicyName.Items.FindByText(Session["PolicyProduct"].ToString()) != null)
                        {
                            ddlPolicyName.ClearSelection();
                            //ddlPolicyName.Items.FindByText(Session["PolicyProduct"].ToString()).Selected = true; ;
                        }
                    }
                    //GVPackageBuffer.DataSource = null;
                    //GVPackageBuffer.DataBind();
                    ddlPolicyName_SelectedIndexChanged(this, e);
                    Lblmsg.Text = "";
                    rblCommApp.Items[0].Selected = true;
                    rblCmoApp.Items[0].Selected = true;

                    if(Session["userrole"].ToString().ToLower().Equals("payer financemanager") || Session["userrole"].ToString().ToLower().Equals("cmo"))
                        tr_download.Visible = true;
                    else
                        tr_download.Visible = false;
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There Seems to be an Exception" + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There Seems to be an Exception" + ex.ToString();
        }
       
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            CheckBufferAmt();
          
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There Seems to be an Exception" + ex.ToString();
        }
        catch (Exception ex)
        {
            
            Lblmsg.Text = "There Seems to be an Exception" + ex.ToString();
        }
    }


    protected void ddlPolicyName_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            //DataTable dt = new DataTable();
            //ObjTPAPackageBufferBAL = new TPAPackageBufferBAL();
            string entitycode = Convert.ToString(Session["entitycode"]);
            string PolicyProduct = Convert.ToString(ddlPolicyName.SelectedItem.Text);
            GetPayerHealthScheme();
            txtBufferAmt.Text = "";
            txtPackage.Text = "";
            rblCommApp.Items[0].Selected = true;
            rblCmoApp.Items[0].Selected = true;
            rblCHApp.Items[0].Selected = true;
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There Seems to be an Network Exception" + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There Seems to be an Exception" + ex.ToString();
        }
        finally
        {
            //if (ObjTPAPackageBufferBAL != null) ObjTPAPackageBufferBAL = null;
        }
    }

    protected void ddlPolicyPeriod_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            string PolicyProduct = Convert.ToString(ddlPolicyName.SelectedItem.Text);
            string healthSchemeId = Convert.ToString(ddlPolicyPeriod.SelectedItem.Value);
            FillPayPkgBufferdetails(entitycode, PolicyProduct, healthSchemeId);
            txtBufferAmt.Text = "";
            txtPackage.Text = "";
            rblCommApp.Items[0].Selected = true;
            rblCmoApp.Items[0].Selected = true;
            rblCHApp.Items[0].Selected = true;
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There Seems to be an Network Exception" + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There Seems to be an Exception" + ex.ToString();
        }
        finally
        {
            //if (ObjTPAPackageBufferBAL != null) ObjTPAPackageBufferBAL = null;
        }
    }

    protected void GVPackageBuffer_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            GVPackageBuffer.PageIndex = e.NewPageIndex;
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be a Network Problem. Please try again !!";
        }
        catch (Exception ex)
        {
            Lblmsg.Text = ex.ToString();
        }
    }

    protected void GV_PkgBufferTrail_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            GV_PkgBufferTrail.PageIndex = e.NewPageIndex;
            string entitycode = Convert.ToString(Session["entitycode"]);
            string ProcedureName = Convert.ToString(Session["ProcedureName"]);
            string PolicyProduct = Convert.ToString(Session["PolicyProduct"]);
            string healthSchemeId = Convert.ToString(Session["healthSchemeId"]);
            FillGridTPAPackageTrail(entitycode, ProcedureName, PolicyProduct, healthSchemeId);
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('There Seems to be an Network Exception');", true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('There Seems to be an Exception');", true);
        }
    }


    protected void GVPackageBuffer_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            ObjTPAPackageBufferBAL = new TPAPackageBufferBAL();

            string entitycode = Convert.ToString(Session["entitycode"]);
            string ProcedureName = "";
            string PolicyProduct = "";
            string IsEnabled = "1";
            string IsEnabledMsg = "Enabled";
            string ProcedureCode = "";
            string policyid = "";
            String BuffAmt = "";
            int IsCommAppReq = 0;
            int isCmoApp = 0;
            int isCHApp = 0;
            string healthSchemeId = "";

            string userid = Convert.ToString(Session["userid"]);
            if (e.CommandName == "IsEnable")
            {
                //if (rblCommApp.Items[1].Selected)
                //    IsCommAppReq = 1;
               
                int rowIndex = Convert.ToInt32(e.CommandArgument.ToString());
                PolicyProduct = ddlPolicyName.SelectedItem.Text.ToString();
                ProcedureName = GVPackageBuffer.Rows[rowIndex].Cells[0].Text.ToString();
                ProcedureName = ProcedureName.Replace("&amp;", "&");
                ProcedureName = HttpUtility.HtmlDecode(ProcedureName);
                LinkButton link1 = (LinkButton)GVPackageBuffer.Rows[rowIndex].FindControl("lnkIsEnable");
                if (link1.Text.Trim().Equals("Disable"))
                {
                    IsEnabled = "0";
                    IsEnabledMsg = "Disabled";

                    link1.Text = "Enabled";
                }
                ProcedureCode = Convert.ToString(GVPackageBuffer.DataKeys[rowIndex].Values["ProcedureCode"].ToString());
                policyid = Convert.ToString(GVPackageBuffer.DataKeys[rowIndex].Values["PolicyId"].ToString());
                IsCommAppReq = GVPackageBuffer.Rows[rowIndex].Cells[1].Text.Trim() == "Yes" ? 1 : 0;
                isCmoApp = GVPackageBuffer.Rows[rowIndex].Cells[2].Text.Trim() == "Yes" ? 1 : 0;
                isCHApp = GVPackageBuffer.Rows[rowIndex].Cells[3].Text.Trim() == "Yes" ? 1 : 0;
                BuffAmt = GVPackageBuffer.Rows[rowIndex].Cells[4].Text;
                healthSchemeId = Convert.ToString(GVPackageBuffer.DataKeys[rowIndex].Values["HEALTHSCHEMEID"].ToString());
                ObjTPAPackageBufferBAL.UpdatePackageBufferEnableDisable(entitycode, IsEnabled, PolicyProduct, ProcedureName, policyid, ProcedureCode, userid, BuffAmt, IsCommAppReq, isCmoApp, isCHApp, healthSchemeId);
                Lblmsg.Text = "Package Buffer has been " + IsEnabledMsg + " for " + ProcedureName;
                string cachekey = "BufferPolicyProduct_" + entitycode;
                Cache.Remove(cachekey);
                FillPayPkgBufferdetails(entitycode, PolicyProduct, healthSchemeId);
            }
            else if (e.CommandName == "AuditTrail")
            {
                int rowIndex = Convert.ToInt32(e.CommandArgument.ToString());
                ProcedureName = Convert.ToString(GVPackageBuffer.DataKeys[rowIndex].Values["ProcedureName"].ToString());
                Session["ProcedureName"] = ProcedureName;
                PolicyProduct = Convert.ToString(GVPackageBuffer.DataKeys[rowIndex].Values["PolicyProduct"].ToString());
                Session["PolicyProduct"] = PolicyProduct;
                healthSchemeId = Convert.ToString(GVPackageBuffer.DataKeys[rowIndex].Values["HEALTHSCHEMEID"].ToString());
                Session["healthSchemeId"] = healthSchemeId;
                FillGridTPAPackageTrail(entitycode, ProcedureName, PolicyProduct, healthSchemeId);
                BtnBack.Visible = true;
            }
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('There Seems to be an Network Exception');", true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('There Seems to be an Exception');", true);
        }
    }

    protected void GVPackageBuffer_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                LinkButton link1 = (LinkButton)e.Row.FindControl("lnkIsEnable");
                LinkButton link2 = (LinkButton)e.Row.FindControl("lnkAuditTrail");
                link1.CommandArgument = e.Row.RowIndex.ToString();
                link2.CommandArgument = e.Row.RowIndex.ToString();
            }
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('There Seems to be an Network Exception');", true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('There Seems to be an Exception');", true);
        }

    }

    protected void BtnBack_Click(object sender, EventArgs e)
    {
        BtnBack.Visible = false;
        GV_PkgBufferTrail.Visible = false;
        GVPackageBuffer.Visible = true;
        Tr_Buffer.Visible = true;
    }

    #endregion

    #region PRIVATE METHODS

    private void GetProdutDetails()
    {
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            objPolicyBAL = new PolicyBAL();
            DataTable dt = null;

            string cachekey = entitycode + "_" + "PolicyName";
            if (Cache["cachekey"] == null)
            {
                dt = objPolicyBAL.GetProdutDetails(entitycode);
                Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
            }
            dt = (DataTable)Cache[cachekey];
            ddlPolicyName.DataSource = dt;
            ddlPolicyName.DataTextField = Convert.ToString(dt.Columns[1]);
            ddlPolicyName.DataValueField = Convert.ToString(dt.Columns[0]);
            ddlPolicyName.DataBind();

            ddlPolicyName.Items.Insert(0, "Select Policy Name");
            ddlPolicyName.Items[0].Value = "0";
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objPolicyBAL = null;
        }

    }


    private void GetPayerHealthScheme()
    {
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            objPolicyBAL = new PolicyBAL();
            DataTable dt = null;
            string PolicyId = Convert.ToString(ddlPolicyName.SelectedItem.Value);
            string cachekey = entitycode + "_" + "PolicyPeriod";
            if (Cache["cachekey"] == null)
            {
                dt = objPolicyBAL.GetPayerHealthScheme(entitycode, PolicyId);
                Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
            }
            dt = (DataTable)Cache[cachekey];
            ddlPolicyPeriod.DataSource = dt;
            ddlPolicyPeriod.DataTextField = Convert.ToString(dt.Columns["POLICYPERIOD"]);
            ddlPolicyPeriod.DataValueField = Convert.ToString(dt.Columns["UID"]);
            ddlPolicyPeriod.DataBind();

            ddlPolicyPeriod.Items.Insert(0, "Select Policy Period");
            ddlPolicyPeriod.Items[0].Value = "0";
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objPolicyBAL = null;
        }

    }

    private void CheckBufferAmt()
    {
        try
        {
            ObjTPAPackageBufferBAL = new TPAPackageBufferBAL();
            DataTable dt = null;

            if (ddlPolicyName.SelectedIndex == 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('Please Select Policy Name !!');", true);
                return;
            }
            if (ddlPolicyPeriod.SelectedIndex == 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('Please Select Policy Period !!');", true);
                return;
            }

            string entitycode = Convert.ToString(Session["entitycode"]);
            string PolicyName = Convert.ToString(ddlPolicyName.SelectedItem.Text);
            string PolicyId = Convert.ToString(ddlPolicyName.SelectedItem.Value);
            string healthSchemeId = Convert.ToString(ddlPolicyPeriod.SelectedItem.Value);
            double EnteredBufferAmt = 0;//Convert.ToDouble(txtBufferAmt.Text.Trim());

            if (double.TryParse(txtBufferAmt.Text.Trim(), out EnteredBufferAmt))
            {
            }
            /*if (EnteredBufferAmt == 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('Please Enter Buffer Amount !!');", true);
                return;
            }*/

            string PkgName = Convert.ToString(txtPackage.Text.Trim());
            int indexcount = PkgName.IndexOf("-");
            string ProcedureName = "";
            string ProcedureCode = "";
            if (PkgName != "")
            {
                ProcedureName = PkgName.Substring(indexcount + 1).Trim();
                ProcedureCode = HidPackageCode.Value.Trim();
            }

            if (ProcedureCode.Length == 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('Please Enter Valid PackageName !!');", true);
                return;
            }
            if (ProcedureName.Length == 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('Please Enter Valid PackageName !!');", true);
                return;
            }

            //string cachekey = "BufferAmt_" + PolicyName + entitycode;
            //if (Cache["cachekey"] == null)
            //{
                //dt = ObjTPAPackageBufferBAL.CheckBufferAmt(entitycode, PolicyName);
                //Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));

                //double MinBufferAmt = Convert.ToDouble(dt.Rows[0]["BUFFER_COVERAGE_FAMILY1"]);
                double MinBufferAmt = 0;
                //double BufferAmt = Convert.ToDouble(dt.Rows[0]["BUFFER_COVERAGE_FAMILY2"]);
                double BufferAmt = ObjTPAPackageBufferBAL.getBufferAmount(entitycode, PolicyId, healthSchemeId);
                //if (ckbIsCommAppReq.Checked)
                if(rblCommApp.Items[1].Selected)
                {
                    FillPayerPackageBufferdetails();
                    txtBufferAmt.Text = "";
                    txtPackage.Text = "";
                    HidPackageCode.Value = "";
                    //ckbIsCommAppReq.Checked = false;
                    
                }
                else
                {
                    if (EnteredBufferAmt <= BufferAmt && EnteredBufferAmt >= MinBufferAmt)
                    {
                        FillPayerPackageBufferdetails();
                        txtBufferAmt.Text = "";
                        txtPackage.Text = "";
                        HidPackageCode.Value = "";
                        //ckbIsCommAppReq.Checked = false;
                        
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('Entered Buffer Amount between Policy Product Family Buffer Coverage(" + MinBufferAmt + " & " + BufferAmt + ")');", true);
                    }
                }
                rblCommApp.Items[0].Selected = true;
            //}
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjTPAPackageBufferBAL = null;
        }
    }

    private void FillPayerPackageBufferdetails()
    {
        try
        {
            DataTable dt = new DataTable();
            ObjTPAPackageBufferBAL = new TPAPackageBufferBAL();
            string userRole = Convert.ToString(Session["userrole"]).Trim();
            string entitycode = Convert.ToString(Session["entitycode"]);
            string PolicyProduct = Convert.ToString(ddlPolicyName.SelectedItem.Text);
            string PolicyId = Convert.ToString(ddlPolicyName.SelectedItem.Value);
            int IsCommAppReq = 0;
            int isCmoApp = 0;
            int isCHApp = 0;
            string PkgName = "";
            string ProcedureName = "";
            string ProcedureCode = "";
            string healthSchemeId = Convert.ToString(ddlPolicyPeriod.SelectedItem.Value);

            PkgName = Convert.ToString(txtPackage.Text.Trim());
            int indexcount = PkgName.IndexOf("-");
            if (PkgName != "")
            {
                ProcedureName = PkgName.Substring(indexcount + 1).Trim();
                ProcedureCode = HidPackageCode.Value.Trim();
            }
            double BufferAmount = Convert.ToDouble(txtBufferAmt.Text.Trim());
            string user = Convert.ToString(Session["userid"]).Trim();
            DateTime UpdatedOn = DateTime.Now;
            int Hid = 1;

            //if (ckbIsCommAppReq.Checked)
            //    IsCommAppReq = 1;
            if(rblCommApp.Items[1].Selected)
                IsCommAppReq = 1;
            if (rblCmoApp.Items[1].Selected)
                isCmoApp = 1;

            if (rblCHApp.Items[1].Selected)
                isCHApp = 1;

            string cachekey = "PolicyProduct_" + PkgName + entitycode;
            if (Cache["cachekey"] == null)
            {
                dt = ObjTPAPackageBufferBAL.FillPayerPackageBufferdetails(entitycode, ProcedureName, PolicyProduct, healthSchemeId);
                Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
            }
            dt = (DataTable)Cache[cachekey];
            if (dt.Rows.Count <= 0)
            {
                ObjTPAPackageBufferBAL.SaveTPAPackageBuffer(entitycode, Hid, PolicyProduct, ProcedureCode, ProcedureName, BufferAmount, user, UpdatedOn, PolicyId, "1", IsCommAppReq, isCmoApp, isCHApp, healthSchemeId);
                FillPayPkgBufferdetails(entitycode, PolicyProduct, healthSchemeId);
                Lblmsg.Text = ProcedureName + " inserted successfully.";
            }
            else
            {
                Hid = Convert.ToInt32(dt.Rows.Count) + 1;
                ObjTPAPackageBufferBAL.UpdateTPAPackageBuffer(entitycode, Hid, PolicyProduct, ProcedureCode, ProcedureName, BufferAmount, user, UpdatedOn, PolicyId, "1", IsCommAppReq, isCmoApp, isCHApp, healthSchemeId);
                FillPayPkgBufferdetails(entitycode, PolicyProduct, healthSchemeId);
                Lblmsg.Text = ProcedureName + " updated successfully.";
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            ObjTPAPackageBufferBAL = null;
        }
    }

    private void FillPayPkgBufferdetails(string entitycode, string PolicyProduct, string healthSchemeId)
    {
        DataTable dt = new DataTable();
        try
        {
            ObjTPAPackageBufferBAL = new TPAPackageBufferBAL();
            string cachekey = "BufferPolicyProduct_" + entitycode;

            if (Cache["cachekey"] == null)
            {
                dt = ObjTPAPackageBufferBAL.FillPayPkgBufferdetails(entitycode, PolicyProduct, healthSchemeId);
                Cache.Insert(cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
            }
            dt = (DataTable)Cache[cachekey];
            if (dt.Rows.Count > 0)
            {
                GVPackageBuffer.Visible = true;
            }
            else
            {
                GVPackageBuffer.Visible = false;
                GV_PkgBufferTrail.Visible = false;
                //Lblmsg.Text = "There is no Item to Show !!";
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    private void FillGridTPAPackageTrail(string entitycode, string ProcedureName, string PolicyProduct, string healthSchemeId)
    {
        DataTable dt = new DataTable();
        try
        {
            ObjTPAPackageBufferBAL = new TPAPackageBufferBAL();
            dt = ObjTPAPackageBufferBAL.FillGridTPAPackageTrail(entitycode, ProcedureName, PolicyProduct, healthSchemeId);

            if (dt.Rows.Count > 0)
            {
                GV_PkgBufferTrail.DataSource = dt;
                GV_PkgBufferTrail.DataBind();
                GV_PkgBufferTrail.Visible = true;
                GVPackageBuffer.Visible = false;
                Tr_Buffer.Visible = false;
            }
            else
            {
                Lblmsg.Text = "There is no Item to Show !!";
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    private void SortGV_PkgBufferTrail(string sortExpression, string direction)
    {
        DataTable dt = new DataTable();
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            string ProcedureName = Convert.ToString(Session["ProcedureName"]);
            string PolicyProduct = Convert.ToString(Session["PolicyProduct"]);
            string healthSchemeId = Convert.ToString(Session["healthSchemeId"]);
            FillGridTPAPackageTrail(entitycode, ProcedureName, PolicyProduct, healthSchemeId);

            dt = GV_PkgBufferTrail.DataSource as DataTable;
            DataView dv = new DataView(dt);
            dv.Sort = sortExpression + direction;
            GV_PkgBufferTrail.DataSource = dv;
            GV_PkgBufferTrail.DataBind();
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }

    }

    #endregion

    private bool FinalValidation()
    {
        string mastertypedataid = hidBsi_Calc.Value;
        string mastertypedata = txtBsi_Calc.Text.Trim();

        if (mastertypedata.Length < 3)
        {
            Lblmsg.Text = "Please Enter BSI CALCULATED BY CARDNO Details";
            return false;
        }

        return true;
    }

    private bool alreadyExistdescmaster(string entitycode, string mastertypecode, string mastertypedata)
    {
        bool exists = false;
        try
        {
            objMasterTypeBAL = new MasterTypeBAL();
            exists = objMasterTypeBAL.alreadyExistsdescmaster(mastertypecode, mastertypedata, entitycode);
        }
        finally
        {

        }
        return exists;
    }


    protected void btnBsi_Calc_Click(object sender, EventArgs e)
    {
        try
        {
            if (FinalValidation())
            {
                string userid = Convert.ToString(Session["userid"]).Trim();
                string mastertypedataid = hidBsi_Calc.Value;
                string mastertypedata = txtBsi_Calc.Text.Trim();

                string mastertypecode = "BSIC";
                string entitycode = "HSPRINT";

                objMasterTypeBAL = new MasterTypeBAL();
                if (mastertypedataid.Length > 0)
                {
                    objMasterTypeBAL.SaveUpdateMasterTypeData(mastertypedataid, mastertypecode, mastertypedata, entitycode, userid, "update");
                    Lblmsg.Text = "BSI CALCULATED BY CARDNO Updated Successfully"; 
                }
                else
                {
                    if (alreadyExistdescmaster(entitycode, mastertypecode, mastertypedata))
                    {
                        Lblmsg.Text = "BSI CALCULATED BY CARDNO Master Type description already exists.";
                        return;
                    }
                    else
                    {
                        objMasterTypeBAL.SaveUpdateMasterTypeData(mastertypedataid, mastertypecode, mastertypedata, entitycode, userid, "save");
                        Lblmsg.Text = "BSI CALCULATED BY CARDNO Inserted Successfully"; 
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There Seems to be an Exception" + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There Seems to be an Exception" + ex.ToString();
        }
    }

    protected void btnBsi_Buffer_Click(object sender, EventArgs e)
    {
        try
        {
            string userid = Convert.ToString(Session["userid"]).Trim();
            string mastertypedataid = hidBsi_Buffer.Value;
            string mastertypedata = ddlBsi_Buffer.SelectedItem.Value;

            string mastertypecode = "BSI_BUFFER";
            string entitycode = "HSPRINT";

            objMasterTypeBAL = new MasterTypeBAL();
            if (mastertypedataid.Length > 0)
            {
                objMasterTypeBAL.SaveUpdateMasterTypeData(mastertypedataid, mastertypecode, mastertypedata, entitycode, userid, "update");
                Lblmsg.Text = "BSI BUFFER PACKAGE Updated Successfully"; 
            }
            else
            {
                if (alreadyExistdescmaster(entitycode, mastertypecode, mastertypedata))
                {
                    Lblmsg.Text = "BSI BUFFER PACKAGE Master Type description already exists.";
                    return;
                }
                else
                {
                    objMasterTypeBAL.SaveUpdateMasterTypeData(mastertypedataid, mastertypecode, mastertypedata, entitycode, userid, "save");
                    Lblmsg.Text = "BSI BUFFER PACKAGE Inserted Successfully";
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There Seems to be an Exception" + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There Seems to be an Exception" + ex.ToString();
        }
    }
    protected void ExcelImageBtn_Click(object sender, EventArgs e)
    {
        DataTable oDt = null;
        DataTable soDt = null;
        string entitytype = "";
        string Cachekey = "";
        string strBody = "";
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]);
            Cachekey = "BufferPolicyProduct_" + entitycode;
            entitytype = Session["entitytype"].ToString();

            if (Cache[Cachekey] == null)
            {
                if (ddlPolicyName.SelectedIndex > 0 && ddlPolicyPeriod.SelectedIndex > 0)
                {
                    string PolicyProduct = Convert.ToString(ddlPolicyName.SelectedItem.Text);
                    string healthSchemeId = Convert.ToString(ddlPolicyPeriod.SelectedItem.Value);
                    FillPayPkgBufferdetails(entitycode, PolicyProduct, healthSchemeId);
                }
                else
                {
                    Lblmsg.Text = "Please Select Policy Name and Policy Period.";
                    return;
                }
            }
            soDt = (DataTable)Cache[Cachekey];
            oDt = soDt.Copy();

            if (oDt.Columns.Contains("EntityCode"))
                oDt.Columns.Remove("EntityCode");
            if (oDt.Columns.Contains("ProcedureCode"))
                oDt.Columns.Remove("ProcedureCode");
            if (oDt.Columns.Contains("UpdatedOn"))
                oDt.Columns.Remove("UpdatedOn");
            if (oDt.Columns.Contains("PolicyId"))
                oDt.Columns.Remove("PolicyId");
            if (oDt.Columns.Contains("IsCommtAppReq"))
                oDt.Columns.Remove("IsCommtAppReq");
            if (oDt.Columns.Contains("isCmoApp"))
                oDt.Columns.Remove("isCmoApp");
            if (oDt.Columns.Contains("isCHApp"))
                oDt.Columns.Remove("isCHApp");
            if (oDt.Columns.Contains("HEALTHSCHEMEID"))
                oDt.Columns.Remove("HEALTHSCHEMEID");
            if (oDt.Columns.Contains("updatedtime"))
                oDt.Columns.Remove("updatedtime");

            if (oDt.Columns.Contains("PolicyProduct"))
                oDt.Columns["PolicyProduct"].ColumnName = "Policy Name";
            if (oDt.Columns.Contains("ProcedureName"))
                oDt.Columns["ProcedureName"].ColumnName = "Package Name";
            if (oDt.Columns.Contains("BufferAmount"))
                oDt.Columns["BufferAmount"].ColumnName = "Buffer Amount";
            if (oDt.Columns.Contains("EnabledVal"))
                oDt.Columns["EnabledVal"].ColumnName = "Status";
            if (oDt.Columns.Contains("IsCmtAppReq"))
                oDt.Columns["IsCmtAppReq"].ColumnName = "Commitee approval";
            if (oDt.Columns.Contains("IsCmoAppReq"))
                oDt.Columns["IsCmoAppReq"].ColumnName = "Cmo approval";
            if (oDt.Columns.Contains("IsCHAppReq"))
                oDt.Columns["IsCHAppReq"].ColumnName = "Claims Head approval";
            if (oDt.Columns.Contains("UpdatedBy"))
                oDt.Columns["UpdatedBy"].ColumnName = "Updated By";
            if (oDt.Columns.Contains("UpdatedOn1"))
                oDt.Columns["UpdatedOn1"].ColumnName = "Updated Time";

            ObjHelperBAL = new HelperBAL();
            strBody = ObjHelperBAL.DataTable2ExcelString(oDt);
            Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            Response.AppendHeader("Content-disposition", "attachment; filename=PackageBuffer.xls");
            Response.Write(strBody);
            Response.End();

        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There Seems to be an Exception" + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There Seems to be an Exception" + ex.ToString();
        }
        finally
        {
            if (oDt != null) oDt.Dispose();
            if (soDt != null) soDt.Dispose();
        }
    }
}
