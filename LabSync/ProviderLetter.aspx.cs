using System;
using System.Data;
using System.Collections;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;

public partial class LabSync_ProviderLetter : System.Web.UI.Page
{
    #region PRIVATE FIELD
    string defaultlogo = "../images/logo.png";
    string defaultStyle = "../Stylehcon.css";
    int w0 = 150;
    HospitalEmpanelmentBAL objHospitalEmpanelment = new HospitalEmpanelmentBAL();
    UploadLogoStyleBAL objUploadLogo = new UploadLogoStyleBAL();
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {

        DataTable dt = null;
        DataTable dt1 = null;
        string entitycode = "";
        string entityname = "";
        string userId = "";
        try
        {
            Page.EnableViewState = false;
            if (!IsPostBack)
            {
                if ((Request.QueryString["refno"] != null) && (Request.QueryString["HID"] != null))
                {
                    string refno = Request.QueryString["refno"].ToString();
                    string historyid = Request.QueryString["HID"].ToString();

                    if ((refno.Length > 3) && (refno.Length < 25) && (historyid.Length < 3))
                    {
                        if ((refno.Contains("'")) || (refno.Contains("--")) || (refno.Contains(";")) || (historyid.Contains("'")) || (historyid.Contains("--")) || (historyid.Contains(";")))
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Invalid Ref No. or History Id !!');window.close();", true);
                        }
                        else
                        {
                             dt = objHospitalEmpanelment.getEmpanelmentProviderInfo(refno, historyid);

                            if (dt.Rows.Count > 0)
                            {
                                string statusFlag = string.Empty;
                                if (Request.QueryString["status"] != null)
                                {
                                    statusFlag = Request.QueryString["status"].ToString();

                                }
                                else
                                {
                                    statusFlag = null;
                                }
                                DataRow authorizationInfo = dt.Rows[0];
                                entitycode = authorizationInfo["PAYER_CODE"].ToString();
                                entityname = objHospitalEmpanelment.getEntityName(entitycode);

                                #region LOGO
                                try
                                {
                                    string cachekey = entitycode + "LogoStyle";
                                    if (Cache[cachekey] == null)
                                    {
                                        objUploadLogo.GetEntityLogoAndStyle(entitycode);
                                    }

                                    ArrayList arylist = (ArrayList)Cache[cachekey];

                                    string logostr = "";

                                    if (arylist.Count!=0)
                                    {
                                        logostr = arylist[0].ToString();
                                        if (logostr.Length > 3)
                                        {
                                            string imageloc = Server.MapPath("~/images_hcon") + "/" + logostr;
                                            if (File.Exists(imageloc))
                                            {
                                                logo.Src = "../images_hcon/" + logostr;
                                                System.Drawing.Image Image1 = System.Drawing.Image.FromFile(imageloc);
                                                double h1 = Image1.PhysicalDimension.Height;
                                                double w1 = Image1.PhysicalDimension.Width;

                                                double ratio = h1 / w1;

                                                if (w1 > w0)
                                                {
                                                    w1 = w0;
                                                    h1 = ratio * w0;
                                                }
                                                if (h1 > w0)
                                                {
                                                    h1 = w0;
                                                    w1 = 1 / ratio * w0;
                                                }

                                                logo.Width = Convert.ToInt32(w1);
                                                logo.Height = Convert.ToInt32(h1);
                                            }
                                            else
                                            {
                                                logo.Visible = false;
                                            }

                                        }

                                    }
                                }
                                finally
                                {
                                    if (dt != null) { dt.Dispose(); }
                                }
                                #endregion

                                

                                if (statusFlag != null)
                                {
                                    if (statusFlag.Contains("APP"))
                                    {  
                                        LblAuthHeader.Text = "PROVIDER EMPANELMENT APPROVAL LETTER";
                                        lblEmpanelStatus.Text = "Empanelment Approval Status";
                                        LblStatus.Text = authorizationInfo["APPROVE_STATUS"].ToString();
                                        lblRemark.Text = authorizationInfo["APPROVE_REMARKS"].ToString();
                                        userId = authorizationInfo["APPROVE_BY"].ToString();
                                        lblProcessDate.Text = authorizationInfo["APPROVE_TIME1"].ToString();
                                    }
                                    if (statusFlag.Contains("VAL"))
                                    {
                                        LblAuthHeader.Text = "PROVIDER EMPANELMENT VALIDATION LETTER";
                                        lblEmpanelStatus.Text = "Empanelment Validation Status";
                                        LblStatus.Text = authorizationInfo["VALIDATOR_STATUS"].ToString();
                                        lblRemark.Text = authorizationInfo["VALIDATOR_REMARKS"].ToString();
                                        userId = authorizationInfo["VALIDATOR_BY"].ToString();
                                        lblProcessDate.Text = authorizationInfo["VALIDATOR_TIME1"].ToString();
                                    }
                                }
                                else
                                {
                                    if (authorizationInfo["APPROVE_STATUS"].ToString() != "")
                                    {
                                        LblAuthHeader.Text = "PROVIDER EMPANELMENT APPROVAL LETTER";
                                        lblEmpanelStatus.Text = "Empanelment Approval Status";
                                        LblStatus.Text = authorizationInfo["APPROVE_STATUS"].ToString();
                                        lblRemark.Text = authorizationInfo["APPROVE_REMARKS"].ToString();
                                        userId = authorizationInfo["APPROVE_BY"].ToString();
                                        lblProcessDate.Text = authorizationInfo["APPROVE_TIME1"].ToString();
                                    }
                                    else
                                    {
                                        LblAuthHeader.Text = "PROVIDER EMPANELMENT VALIDATION LETTER";
                                        lblEmpanelStatus.Text = "Empanelment Validation Status";
                                        LblStatus.Text = authorizationInfo["VALIDATOR_STATUS"].ToString();
                                        lblRemark.Text = authorizationInfo["VALIDATOR_REMARKS"].ToString();
                                        userId = authorizationInfo["VALIDATOR_BY"].ToString();
                                        lblProcessDate.Text = authorizationInfo["VALIDATOR_TIME1"].ToString();
                                    }
                                }
                                lblEntityName.Text = entityname;
                                LblRefNo1.Text = refno;
                                lblProvider.Text = authorizationInfo["PROVIDER_ENTITY_NAME"].ToString() + ',' + authorizationInfo["CITY"].ToString();
                                LBLAddress.Text = authorizationInfo["ADDRESS"].ToString();
                                LBLCity.Text = authorizationInfo["CITY"].ToString();
                                LBLRegistrationNo.Text = authorizationInfo["REGISTRATION_NO"].ToString();
                                LBLPAN.Text = authorizationInfo["PAN_NO"].ToString();

                                lblScheme.Text = authorizationInfo["HEALTHSCHEME"].ToString();
                                if (LblStatus.Text == "APPROVED")
                                {
                                    Lblfrom.Text = lblProcessDate.Text;
                                    LBLto.Text = authorizationInfo["EXPIRYDATE"].ToString();
                                    trDeniedMsg.Visible = false;
                                    trMoreInfoMsg.Visible = false;
                                    trMoreInfo.Visible = false;
                                    TrRemark.Visible = false;
                                    dt1 = objHospitalEmpanelment.ApprovedSpeciality(refno, historyid);
                                    if (dt1.Rows.Count > 0)
                                    {
                                        for (int i = 0; i < dt1.Rows.Count; i++)
                                        {
                                            Lblspecialities.Text +=dt1.Rows[i][0].ToString() + "<br/>";
                                        }
                                    }
                                    //userId=authorizationInfo["APPROVE_BY"].ToString();

                                }
                                else if (LblStatus.Text == "DENIED")
                                {
                                    trSpecialities.Visible = false;
                                    trApprovedMsg.Visible = false;
                                    trApprovedMsg1.Visible = false;
                                    trMoreInfoMsg.Visible = false;
                                    trfrom.Visible = false;
                                    trTo.Visible = false;
                                }
                                else if (LblStatus.Text == "NEED MORE INFO")
                                {
                                    trSpecialities.Visible = false;
                                    trApprovedMsg.Visible = false;
                                    trApprovedMsg.Visible = false;
                                    trApprovedMsg1.Visible = false;
                                    trfrom.Visible = false;
                                    trTo.Visible = false;
                                    trDeniedMsg.Visible = false;
                                }
                                else if (LblStatus.Text == "VALIDATED")
                                {
                                    trSpecialities.Visible = false;
                                    trApprovedMsg.Visible = false;
                                    trApprovedMsg.Visible = false;
                                    trApprovedMsg1.Visible = false;
                                    trfrom.Visible = false;
                                    trTo.Visible = false;
                                    trDeniedMsg.Visible = false;
                                }
                                else if (LblStatus.Text == "CANCELLED")
                                {
                                    trSpecialities.Visible = false;
                                    trApprovedMsg.Visible = false;
                                    trApprovedMsg.Visible = false;
                                    trApprovedMsg1.Visible = false;
                                    trfrom.Visible = false;
                                    trTo.Visible = false;
                                    trDeniedMsg.Visible = false;
                                }
                                else
                                {
                                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('TPA has not responded yet !!')", true);
                                }

                                dt1 = objHospitalEmpanelment.GetUserInfo(userId);
                                LblUser.Text = dt1.Rows[0]["USERNAME"].ToString();
                                LblUserRole.Text = dt1.Rows[0]["USERROLE"].ToString();

                            }
                        }
                    }

                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Invalid Ref No. or History Id !!');window.close();", true);
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Invalid Ref No. or History Id !!');window.close();", true);
                }
            }
        }
        catch (Exception ex)
        {
            //ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('There seems to be an Exception.  !!');window.close();", true);
        }
        finally
        {
            if (dt != null) dt.Dispose();
            if (dt1 != null) dt1.Dispose();
        }
    }
    #endregion
}
