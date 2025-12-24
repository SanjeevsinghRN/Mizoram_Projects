using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class LabSync_PhMasterNewProduct : System.Web.UI.Page
{
    #region Private Fields   
    MasterPharmaProductBO PhMBO=null;
    PhMasterProductInboxBAL PhMBAL =null;
    HelperBAL HelpBAL = new HelperBAL();
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region Event Methods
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
                LblMsg.Text = "";

                if (!IsPostBack)
                {
                    TxtPcsperorder.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                    TxtCost.Attributes.Add("OnKeyPress", "javascript:return FloatValidate(event);");
                    TxtMRPStrip.Attributes.Add("OnKeyPress", "javascript:return FloatValidate(event);");

                    TxtPcsperorder.Attributes.Add("OnPaste", "javascript:return false;");
                    TxtCost.Attributes.Add("OnPaste", "javascript:return false;");
                    TxtMRPStrip.Attributes.Add("OnPaste", "javascript:return false;");

                    BtnSave.Attributes.Add("OnClick", "javascript:return FormFieldValidate();");

                    if (Request.QueryString["aid"] != null)
                    {

                        ViewState["DP_refno"]  = QueryStringModule.DecryptParam("aid", Request.QueryString["aid"].ToString()); //Convert.ToString(Request.QueryString["aid"]);
                        string aid = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
                        if (aid.Length > 3 && aid.Length <= 30)
                        {
                            if (HelpBAL.CheckBlackList(aid))
                            {
                                LblMsg.Text = "Invalid Article ID.";
                                BtnSave.Visible = false;
                                BtnReset.Visible = false;
                            }
                            else
                            {
                              FillProductDetails(aid);
                            }
                        }
                        else
                        {
                            LblMsg.Text = "Invalid Article ID .";
                            BtnSave.Visible = false;
                            BtnReset.Visible = false;
                        }
                    }
                }
            }
        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be a Network Problem.";
        }
        catch (Exception ex)
        {
            LblMsg.Text = ex.ToString();
        }
    }  

    protected void BtnSave_OnClick(object sender, EventArgs e)
    {
        PhMBO = new MasterPharmaProductBO();
        PhMBAL = new PhMasterProductInboxBAL();
      
        string msg = "";
        string userid = Convert.ToString(Session["userid"]);
        try
        {
            if (FinalValidation())       
            {
                PhMBO.ANAME = TxtAname.Text.Trim();
                PhMBO.GNAME = TxtGname.Text.Trim();
                PhMBO.DRUGSTRENGTH = TxtDrugstrength.Text.Trim();
                PhMBO.MANUFACTURER = TxtManufacturer.Text.Trim();
                PhMBO.DESCRIPTION= TxtDesc.Text.Trim();
                 PhMBO.PACKAGING= TxtPkg.Text.Trim();
                 PhMBO.CAVE= TxtCave.Text.Trim();
                 PhMBO.CATEGORY= TxtCategory.Text.Trim();
                 if (TxtPcsperorder.Text.Trim() != "")
                 {
                     PhMBO.PICSPERORDER = Convert.ToDouble(TxtPcsperorder.Text.Trim());
                 }
                 else
                 {
                     PhMBO.PICSPERORDER = 0;
                 }

                 if (TxtCost.Text.Trim() != "")
                 {
                     PhMBO.ACOST = Convert.ToDouble(TxtCost.Text.Trim());
                 }
                 else
                 {
                     PhMBO.ACOST = 0;
                 }
                 if (TxtMRPStrip.Text.Trim() != "")
                 {
                     PhMBO.PRICEPERSTRIP = Convert.ToDouble(TxtMRPStrip.Text.Trim());
                 }
                 else
                 {
                     PhMBO.PRICEPERSTRIP = 0;
                 }
                 PhMBO.LICNO= TxtLicno.Text.Trim();
                 PhMBO.INDUSTRYID= TxtIndusid.Text.Trim();
                 PhMBO.STATUS= "Active";
                 PhMBO.ENTRYBY= userid;
                if (BtnSave.Text.Trim().Equals("Save"))
                {
                    PhMBO.AID = "";
                    PhMBAL.SaveProductDetails(PhMBO, "INSERT");
                }
                else
                {

                    PhMBO.AID = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
                   PhMBAL.SaveProductDetails(PhMBO, "UPDATE");
                }

                msg = "Article " + TxtAname.Text + " details has been  " + BtnSave.Text+ "d.";
            }

            string cachekey = "PHMasterProduct_" + Session.SessionID;
            if (Cache[cachekey] != null)
            {
                Cache.Remove(cachekey);
            }

            Session["msg"] = msg;
            Response.Redirect("PhMasterProductInbox.aspx");
        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be a Network Problem.";
        }
        catch (Exception ex)
        {
            LblMsg.Text = ex.ToString();
        }
        finally
        {
            PhMBAL = null;
            PhMBO = null;
        }
    }

    protected void BtnEnable_OnClick(object sender, EventArgs e)
    {
        try
        {
            string status = BtnEnable.Text.Trim();
            LblDisMsg.Text = "Are You Sure to " + status + " the Article ?";
            LblDisRemark.Text = "Please Enter Article " + status + " Remarks:";
            MPEDisable.Show();
        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be a Network Problem.";
        }
        catch (Exception ex)
        {
            LblMsg.Text = ex.ToString();
        }
    }

    protected void BtnOK_OnClick(object sender, EventArgs e)
    {
        string aid = ViewState["DP_refno"] != null ? ViewState["DP_refno"].ToString() : string.Empty;
        string userid = Convert.ToString(Session["userid"]);
        string Remarks= TxtDisRemarks.Text.Trim();
        bool emailsend = false;
        string msg = "";
        string status = "";
        PhMBAL = new PhMasterProductInboxBAL();

        try
        {
            if (BtnEnable.Text.Trim().Equals("Enable"))
            {
                status = "Active";
                msg = "Article " + TxtAname.Text + " has been Enabled.";
            
            }
            else
            {
                status = "Inactive";
                msg = "Article " + TxtAname.Text + " has been Disabled.";
            }

            PhMBAL.UpdateProductDetailsStatus(status, userid, Remarks, aid);
                Session["msg"] = msg;
                Response.Redirect("PhMasterProductInbox.aspx");
         }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be a Network Problem.";
        }
        catch (Exception ex)
        {
            LblMsg.Text = ex.ToString();
        }
    }
    #endregion

    #region Private Methods
    private void FillProductDetails(string articleid)
    {
        PhMBAL = new PhMasterProductInboxBAL();
        PhMBO = new MasterPharmaProductBO();
   
        try
        {           
                PhMBO = PhMBAL.FillProductDetails(articleid);
                TxtAname.Text = PhMBO.ANAME.ToString();
                TxtGname.Text = PhMBO.GNAME.ToString();
                TxtDrugstrength.Text = PhMBO.DRUGSTRENGTH.ToString();
                TxtManufacturer.Text = PhMBO.MANUFACTURER.ToString();  
                TxtDesc.Text = PhMBO.DESCRIPTION.ToString();
                TxtPkg.Text =PhMBO.PACKAGING.ToString();
                TxtCave.Text =PhMBO.CAVE.ToString();
                TxtCategory.Text = PhMBO.CATEGORY.ToString();
                if (PhMBO.PICSPERORDER.ToString() != "0")
                {
                    TxtPcsperorder.Text = Convert.ToString(PhMBO.PICSPERORDER);
                }
                else
                {
                    TxtPcsperorder.Text = "";
                }
                if (PhMBO.ACOST.ToString() != "0")
                {
                    TxtCost.Text = Convert.ToString(PhMBO.ACOST);
                }
                else
                {
                    TxtCost.Text = "";
                }

                if (PhMBO.PRICEPERSTRIP.ToString() != "0")
                {
                    TxtMRPStrip.Text = Convert.ToString(PhMBO.PRICEPERSTRIP);
                }
                else
                {
                    TxtMRPStrip.Text = "";
                }

               
               
                TxtLicno.Text = Convert.ToString(PhMBO.LICNO);
                TxtIndusid.Text = Convert.ToString(PhMBO.INDUSTRYID);
                string status = Convert.ToString(PhMBO.STATUS);

                string userRole = Session["userrole"].ToString().Trim();
                if (userRole.Contains("Power User") || userRole.Contains("Super User") || userRole.Contains("Admin"))
                {
                    BtnEnable.Visible = true;
                    if (status.Equals("Active"))
                    {
                        BtnEnable.Text = "Disable";
                    }
                    else
                    {
                        BtnEnable.Text = "Enable";
                    }

                    BtnSave.Text = "Update";
                    BtnReset.Visible = false;
                }
                else
                {
                    BtnReset.Visible = false;
                    BtnSave.Visible = false;
                }
            //}
        }
        finally
        {
            PhMBAL = null;
            PhMBO = null;
       
        }
    }

    private bool FinalValidation()
    {
        HelperBAL objHelperBAL = new HelperBAL();
        string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();

        long result;
        double PRICEPERSTRIP;

        if (TxtAname.Text.Trim().Length < 3)
        {
            LblMsg.Text = "Please Enter Article Name.";
            return false;
        }
        if (TxtAname.Text.Trim().Length > 0)
        {
            if (!objHelperBAL.checkSpecialChar(TxtAname.Text.Trim()))
            {
                LblMsg.Text = specialCharError + " in Article Name.";
                return false;
            }
        }

        if (TxtGname.Text.Trim().Length < 3)
        {
            LblMsg.Text = "Please Enter Generic Name.";
            return false;
        }
        if (TxtGname.Text.Trim().Length > 0)
        {
            if (!objHelperBAL.checkSpecialChar(TxtGname.Text.Trim()))
            {
                LblMsg.Text = specialCharError + " in Generic Name.";
                return false;
            }
        }

        TextBox[] spRemarks = new TextBox[] { TxtDrugstrength, TxtManufacturer, TxtDesc, TxtPkg, TxtCave,TxtCategory };
        string[] spRemarksText = new string[] { "Drug Strength", "Manufacturer", "Description", "Packaging", "Cave", "Category" };
        for (int i = 0; i < spRemarks.Length; i++)
        {
            if (spRemarks[i].Text.Trim().Length > 0)
            {
                if (!objHelperBAL.checkSpecialChar(spRemarks[i].Text.Trim()))
                {
                    LblMsg.Text = specialCharError + " in " + spRemarksText[i] + ".";
                    return false;
                }
            }
        }

        if (TxtPcsperorder.Text.Trim().Length < 1)
        {
            LblMsg.Text = "Please Enter No. of pcs. per Order.";
            return false;
        }
        if (TxtIndusid.Text.Trim().Length < 1)
        {
            LblMsg.Text = "Please Enter Industrial ID.";
            return false;
        }
        if (TxtPcsperorder.Text.Trim().Length > 0)
        {
            if (Int64.TryParse(TxtPcsperorder.Text.Trim(), out result))
            {
                if (result < 1)
                {
                    LblMsg.Text = "No. Of Pcs. Per Order Should Be Greater Than 0.";
                    return false;
                }
            }
            else
            {
                LblMsg.Text = "Please Enter Valid No. OfPcs. Per Order [ In Numbers ].";
                return false;
            }
        }
        if (TxtCost.Text.Trim().Length > 0)
        {
            if (!Double.TryParse(TxtCost.Text.Trim(), out PRICEPERSTRIP))
            {
                LblMsg.Text = "Please Enter Valid Cost [ In INR ].";
                return false;
            }
        }     
        if (TxtMRPStrip.Text.Trim().Length > 0)
        {
            if (!Double.TryParse(TxtMRPStrip.Text.Trim(), out PRICEPERSTRIP))
            {
                LblMsg.Text = "Please Enter Valid MRP (per strip) [ In INR ].";
                return false;
            }
        }

        if (TxtLicno.Text.Trim().Length > 0)
        {
            if (!objHelperBAL.checkSpecialChar(TxtLicno.Text.Trim()))
            {
                LblMsg.Text = specialCharError + " in License Number.";
                return false;
            }
        }
        if (TxtIndusid.Text.Trim().Length > 0)
        {
            if (!objHelperBAL.checkSpecialChar(TxtIndusid.Text.Trim()))
            {
                LblMsg.Text = specialCharError + " in Article-Industrial ID.";
                return false;
            }
        }


        return true;
    }
      #endregion
}

