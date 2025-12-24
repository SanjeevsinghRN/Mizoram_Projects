using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Configuration;

public partial class Payer_FM_ClaimNetPayable : System.Web.UI.Page
{
    #region PRIVATE FIELSD
    int cachexp = 5;
    string Err_Text = ConfigurationManager.AppSettings["ERRORMSG"].ToString();
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();

    UserBAL objUserBAL = new UserBAL();
    HelperBAL ObjHelperBAL = null;
    MasterTypeBAL objMasterTypeBAL = null;
    EPaymentBAL objEPaymentBAL = null;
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
                Lblmsg.Text = "";

                //ObjectDataSource1.SelectMethod = "Select";
                //ObjectDataSource1.TypeName = "BufferPolicyProduct";
                //GVPackageBuffer.DataSourceID = "ObjectDataSource1";
  
                if (!IsPostBack)
                {
                    ddlRefNoPrefix.Items.AddRange(new ReportBAL().getRefNoPrefix());
                    objMasterTypeBAL = new MasterTypeBAL();
                    string refnoprefix = objMasterTypeBAL.GetMasterTypeDataSet("POLYN", Session["entitycode"].ToString());
                    if (ddlRefNoPrefix.Items.FindByText(refnoprefix) != null)
                    {
                        ddlRefNoPrefix.ClearSelection();
                        ddlRefNoPrefix.Items.FindByText(refnoprefix).Selected = true;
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


    protected void GVPackageBuffer_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]).Trim();
            string userrole = Convert.ToString(Session["userRole"]).Trim();        

            string module = ddlModule.SelectedItem.Value;
            string refnoPrefix = ddlRefNoPrefix.SelectedIndex > 0 ? ddlRefNoPrefix.SelectedItem.Value : string.Empty;
            
            string refno = string.Empty;
            string userid = string.Empty;

            if (e.CommandName == "IsEnable")
            {               
                int rowIndex = Convert.ToInt32(e.CommandArgument.ToString());
                refno = GVPackageBuffer.Rows[rowIndex].Cells[0].Text.Trim();
                userid = GVPackageBuffer.Rows[rowIndex].Cells[1].Text.Trim();
              
                CheckSTTDSCalc(refno, userid, module);

                Lblmsg.Text = refno + " updated sucessfully";
                btnSearch_Click(null, null);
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
        finally
        {
            objEPaymentBAL = null;
        }
    }

    private void CheckSTTDSCalc(string refno,string userid,string module)
    {
        EnablePayerClaimsHeadPaymentBAL  objEnablePayerClaimsHeadPaymentBAL = new EnablePayerClaimsHeadPaymentBAL();
        objEPaymentBAL = new EPaymentBAL();
        string entitycode = Session["entitycode"].ToString();
        string cachkey1 = "PaymentClaimFeesType_" + entitycode;
        string cachkey2 = "PaymentClaimFeeValue_" + entitycode;
        string cachkey3 = "PaymentSTEnable_" + entitycode;
        //string userid = Convert.ToString(Session["userid"]);
        Lblmsg.Text = "";
        bool flag = false;
        if (Cache[cachkey1] == null || Cache[cachkey2] == null || Cache[cachkey3] == null)
        {
            ClaimProcessFeesMaster(entitycode);
        }
        string feetype = (string)Cache[cachkey1];
        string feevalue = (string)Cache[cachkey2];
        double feevalue1 = Convert.ToDouble(feevalue);
        string STEnable = (string)Cache[cachkey3];
        string claimcachekey = "CLAIMSHEADEnable_" + entitycode;

        if (Cache[claimcachekey] == null)
        {
            objEnablePayerClaimsHeadPaymentBAL.ClaimsheadroleEnable_Entity(entitycode);
        }
        bool isClaimsHeadEnable = (bool)Cache[claimcachekey];
        if (isClaimsHeadEnable)
        {
            if (module.ToLower().Equals("ip"))
            {
                flag = objEPaymentBAL.CheckSTTDSCalcClaimsHeadEnableRefno(entitycode, feetype, feevalue, feevalue1, STEnable, refno, userid); //userid by Nithya on 14/1/2015
            }
            else if (module.ToLower().Equals("op"))
            {
                OPEPaymentBAL ObjOPEPaymentBAL = new OPEPaymentBAL();
                flag = ObjOPEPaymentBAL.CheckSTTDSCalcClaimsHeadEnableRefNo(entitycode, feetype, feevalue, feevalue1, STEnable, refno, userid);
            }

        }
        else
        {
            //flag = ObjEPaymentBAL.CheckSTTDSCalc(entitycode, feetype, feevalue, feevalue1, STEnable); //commented by Nithya on 29/01/2014
        }
        // return flag;
    }
    public void ClaimProcessFeesMaster(string entitycode)
    {
        DataTable dt = null;
        string feetype = "N";
        string feevalue = "0";
        string STEnable = "N";
        string cachkey1 = "PaymentClaimFeesType_" + entitycode;
        string cachkey2 = "PaymentClaimFeeValue_" + entitycode;
        string cachkey3 = "PaymentSTEnable_" + entitycode;
        try
        {
            ClaimProcessFeesBAL objClaimProcess = new ClaimProcessFeesBAL();
            dt = objClaimProcess.display(entitycode);
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                feetype = Convert.ToString(dr["FEETYPE"]);
                feevalue = Convert.ToString(dr["FEEVALUE"]);
                STEnable = Convert.ToString(dr["SERVICETAXENABLE"]);
            }
            Cache.Insert(cachkey1, feetype, null, DateTime.MaxValue, TimeSpan.FromDays(1));
            Cache.Insert(cachkey2, feevalue, null, DateTime.MaxValue, TimeSpan.FromDays(1));
            Cache.Insert(cachkey3, STEnable, null, DateTime.MaxValue, TimeSpan.FromDays(1));
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }
    #endregion


    private bool FinalValidation()
    {
        if (ddlRefNoPrefix.SelectedIndex == 0)
        {
            Lblmsg.Text = "Please select Refno Prefix";
            return false;
        }

        return true;
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]).Trim();
            string userrole = Convert.ToString(Session["userRole"]).Trim();
            string userid = Convert.ToString(Session["userid"]).Trim();

            string module = ddlModule.SelectedItem.Value;          
            string refnoPrefix = ddlRefNoPrefix.SelectedIndex > 0 ? ddlRefNoPrefix.SelectedItem.Value : string.Empty;
            string refno = txtRefNo.Text.Length > 0 ? txtRefNo.Text.Trim() : string.Empty;

            if (FinalValidation())
            {

                objEPaymentBAL = new EPaymentBAL();
                DataTable dt = new DataTable();
                dt = objEPaymentBAL.get_NetPayableBlank(module, entitycode, refnoPrefix, refno, userrole, userid);

                GVPackageBuffer.DataSource = dt;
                GVPackageBuffer.DataBind();

                if (dt.Rows.Count == 0)
                {
                    Lblmsg.Text = "There is no item to show";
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
        finally
        {
            objEPaymentBAL = null;
        }
    }

    protected void btnUpdateAll_Click(object sender, EventArgs e)
    {
        try
        {
            string entitycode = Convert.ToString(Session["entitycode"]).Trim();
            string userrole = Convert.ToString(Session["userRole"]).Trim();
            string userid = Convert.ToString(Session["userid"]).Trim();

            string module = ddlModule.SelectedItem.Value;
            string refnoPrefix = ddlRefNoPrefix.SelectedIndex > 0 ? ddlRefNoPrefix.SelectedItem.Value : string.Empty;
            string refno = txtRefNo.Text.Length > 0 ? txtRefNo.Text.Trim() : string.Empty;

            objEPaymentBAL = new EPaymentBAL();
            bool flag = objEPaymentBAL.save_NetPayableBlank(module, entitycode, refnoPrefix);

            Lblmsg.Text = flag == true ? " updated sucessfully" : " not udpated. Please contact IT Team";
            btnSearch_Click(null, null);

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
            objEPaymentBAL = null;
        }
    }

}
