using Newtonsoft.Json.Linq;
using RN.CLAIM_COMMON;
using RN.CLAIM_MODEL;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


public partial class CallCenter_ComplaintTraking : System.Web.UI.Page
{
    Grievance_ComplaintDeatils_Model objModel_ComplaintDeatils = new Grievance_ComplaintDeatils_Model();
    readonly Grievance_ComplaintDeatils_Model objModel_BISLogin = new Grievance_ComplaintDeatils_Model();
    Common_Model objModel_Common = new Common_Model();
    Err_Log appErr = new Err_Log();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            divRegistration.Visible = false;
            divStatus.Visible = false;
            divDetailHeader.Visible = false;
            divDetails.Visible = false;
            divEnquiry.Visible = false;
            divDetails2.Visible = false;
        }
    }
    protected void btnUnprocessed_Click(object sender, EventArgs e)
    {
        string ugn = txtUGN.Text;
        try
        {
            if (!string.IsNullOrEmpty(ugn))
            {

                GetTrakingData(ugn, sender);
                ScriptManager.RegisterStartupScript(this, GetType(), "ShowModal", "setTimeout(function() { $find('MPE20').show(); }, 100);", true);
            }
            else
            {
                LblMsg.Text = "Please Enter Valid UGN Number !!";
            }
        }
        catch (Exception ex)
        {

        }
    }
    private void GetTrakingData(string ugn, object sender)
    {
        DataTable getTraking_dt = new DataTable();
        DataTable CallCenterDt = null;
        DataTable HistoryView_Dt = null;
        string caseType = string.Empty;
        string hid = Request.QueryString["historyid"] != null ? Request.QueryString["historyid"].ToString() : "0";
        try
        {
            string Cachekey = "CallCenterInbox_" + Session.SessionID;
            if (Cache[Cachekey] != null)
            {
                Cache.Remove(Cachekey);
            }
            if (Cache[Cachekey] == null)
            {
                if (!string.IsNullOrEmpty(txtUGN.Text))
                {
                    string GetHisData = objModel_ComplaintDeatils.GetTrakingData(txtUGN.Text, out CallCenterDt);
                    getTraking_dt = CallCenterDt;
                    if (getTraking_dt.Rows.Count > 0)
                    {
                        DataRow CallCenterinfo = getTraking_dt.Rows[0];
                        Button btn = sender as Button;
                        if (btn.Text == "Search")
                        {
                            string mobileno = CallCenterinfo["MOBILENO"].ToString();
                            if (!string.IsNullOrEmpty(mobileno))
                            {
                                txtMob.Text = mobileno;
                                divmob.Visible = true;
                            }
                            else
                            {
                                LblMsg.Text = "invalid Mobile number. !!";
                            }
                        }
                        if (btn.Text == "Verify")
                        {
                            divmob.Visible = true;
                            divRegistration.Visible = true;
                            divStatus.Visible = true;
                            divDetailHeader.Visible = true;
                            divDetails.Visible = true;
                            divEnquiry.Visible = true;
                            divDetails2.Visible = true;
                            divotp.Visible = false;
                            divHistory.Visible = true;
                            divTraking.Visible = false;
                            string GetHisDetails = objModel_ComplaintDeatils.GetHistoryData(txtUGN.Text, hid, out HistoryView_Dt);
                            dgrdsearch.DataSource = HistoryView_Dt;
                            dgrdsearch.DataBind();
                            txtRegistration.Text = CallCenterinfo["COMPLAINT_DATE"].ToString();
                            txtStatus.Text = CallCenterinfo["COMPLAIN_STATUS"].ToString();
                            txtComplainant.Text = CallCenterinfo["COMPLAINANT_NAME"].ToString();
                            txtBeneficiary.Text = CallCenterinfo["BENEFICIARY_NAME"].ToString();
                            txtState.Text = CallCenterinfo["STATE"].ToString();
                            txtDistrict.Text = CallCenterinfo["DISTRICT"].ToString();
                            txtGrievanceAgainst.Text = CallCenterinfo["GRIEVANCE_AGAINST"].ToString();
                            txtNatur.Text = CallCenterinfo["NATUE_OF_COMP"].ToString();
                            txtState1.Text = CallCenterinfo["STATE"].ToString();
                            txtDistrict1.Text = CallCenterinfo["DISTRICT"].ToString();
                            if (!string.IsNullOrEmpty(CallCenterinfo["SgnoActionTaken"].ToString()))
                            {
                                txtsgnoaction.Text = CallCenterinfo["SgnoActionTaken"].ToString();
                            }
                            if (!string.IsNullOrEmpty(CallCenterinfo["ACTION_TAKEN"].ToString()))
                            {
                                txtdgnoaction.Text = CallCenterinfo["ACTION_TAKEN"].ToString();
                            }
                            if (!string.IsNullOrEmpty(CallCenterinfo["SaaActionTaken"].ToString()))
                            {
                                txtsaaaction.Text = CallCenterinfo["SaaActionTaken"].ToString();
                            }
                            if (!string.IsNullOrEmpty(CallCenterinfo["UPLOAD_FILE1"].ToString()))
                            {
                                lblfile.InnerText = CallCenterinfo["UPLOAD_FILE1"].ToString();
                            }
                            if (!string.IsNullOrEmpty(CallCenterinfo["UPLOAD_FILE2"].ToString()))
                            {
                                lblfile.InnerText = CallCenterinfo["UPLOAD_FILE2"].ToString();
                            }
                            if (!string.IsNullOrEmpty(CallCenterinfo["UPLOAD_FILE3"].ToString()))
                            {
                                lblfile.InnerText = CallCenterinfo["UPLOAD_FILE3"].ToString();
                            }
                           
                        }
                    }
                }
                else
                {
                    LblMsg.Text = "invalid UGN number. !!";
                }

            }
        }
        catch (Exception ex)
        {

        }
        finally
        {
            // if (getTraking_dt != null) getTraking_dt.Dispose();
        }
    }
    protected void btn_Generate_Click(object sender, EventArgs e)
    {
        Grievance_Request_OTP objLoginOTP = new Grievance_Request_OTP();
        try
        {
            objLoginOTP.MobileNumber = txtMob.Text.Trim();
            if (!string.IsNullOrEmpty(objLoginOTP.MobileNumber))
            {
                int maxAttempts = int.Parse(ConfigurationManager.AppSettings["MaxAttempts"]);
                string strResponse = string.Empty;
                strResponse = objModel_ComplaintDeatils.Grievance_InsertUpdate_OTP(objLoginOTP);
                JObject objResponse = JObject.Parse(strResponse);
                string responseCode = objResponse["ResponseCode"].ToString();
                if (responseCode == "OK")
                {
                    txtotp.Enabled = true;
                    txtMob.Enabled = true;
                    LblMsg.ForeColor = System.Drawing.Color.Green;
                    LblMsg.Text = "OTP has been sent to the register mobile number.";
                    Hdn_OTP.Value = "Resend OTP";
                    btn_Generate.Style.Add("display", "none");
                    string script = "updateTimer();";
                    //ScriptManager.RegisterStartupScript(this, this.GetType(), "ViewPopupScript", script, true);
                    ScriptManager.RegisterStartupScript(this, GetType(), "startTimer", "startTimer();", true);
                    divotp.Visible = true;
                }
                else
                {
                    LblMsg.Text = "Can not send OTP, contact administrator";

                }
            }
            else
            {
                LblMsg.Text = "Please Enter Mobile no.";

            }

        }
        catch (Exception ex)
        {
            Page.ClientScript.RegisterStartupScript(this.GetType(), "close", "<script language=javascript>alert('" + LblMsg.Text + "');  </script>");
            appErr.Err_Log_Write(ex.ToString() + " There seems to be an HttpException. Please inform the IT Team. ");
        }
        finally
        {
            Page.ClientScript.RegisterStartupScript(this.GetType(), "close", "<script language=javascript>alert('" + LblMsg.Text + "'); </script>");
        }
    }
    protected void btnotpVerify_Click(object sender, EventArgs e)
    {
        try
        {
            int maxAttempts = int.Parse(ConfigurationManager.AppSettings["MaxAttempts"]);
            string strResponse = string.Empty;
            HttpRequest currentRequest = HttpContext.Current.Request;
            string ipAddress = currentRequest.ServerVariables["HTTP_X_FORWARDED_FOR"];
            Grievance_OtpMatch_Request objLogin = new Grievance_OtpMatch_Request();
            objLogin.MobileNumber = txtMob.Text;
            objLogin.OTP = txtotp.Text;
            objLogin.IpAddress = "192.168.1.1";
            objLogin.SystemInfo = "PC";
            strResponse = objModel_BISLogin.Grievance_OtpDetails(objLogin);
            JObject objResponse = JObject.Parse(strResponse);
            string responseCode = objResponse["ResponseCode"].ToString();
            string responseMessage = objResponse["ResponseMessage"].ToString();
            string IsExist = objResponse["IsExist"].ToString();
            Int32? BeneficiaryType = null;
            int tempBeneficiaryType;
            if (Int32.TryParse(objResponse["BeneficiaryType"].ToString(), out tempBeneficiaryType))
            {
                LblMsg.Text = " Successfully otp veryfied !!";
                BeneficiaryType = tempBeneficiaryType;
                GetTrakingData(txtUGN.Text, sender);
            }
            else
            {
                LblMsg.Text = responseMessage;
                BeneficiaryType = null;
            }
        }
        catch (Exception ex)
        {
            LblMsg.Text = " InValid Otp!!";
            appErr.Err_Log_Write(ex.ToString() + " There seems to be an HttpException. Please inform the IT Team. ");
        }
        finally
        {
            Page.ClientScript.RegisterStartupScript(this.GetType(), "close", "<script language=javascript>alert('" + LblMsg.Text + "'); </script>");
            hidmsg.Value = LblMsg.Text;
        }
    }
    private void BindData(string ugn)
    {
    }
}