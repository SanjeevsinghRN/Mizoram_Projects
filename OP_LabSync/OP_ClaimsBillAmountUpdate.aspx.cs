using System;
using System.Data;
using System.Collections;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Configuration;


public partial class LabSync_OP_ClaimsDataUpdate : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    OPClaimsBAL objClaimsBAL = null;
    OPEPaymentBAL objEPaymentBAL = null;
    HelperBAL objHelperBAL = null;
    string logoutUrlSession = ConfigurationManager.AppSettings["logoutURLSession"].ToString();
    string logoutUrl = ConfigurationManager.AppSettings["logoutURL"].ToString();
    UserBAL objUserBAL = new UserBAL();
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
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
            if (!IsPostBack)
            {
                Textsearch.Attributes.Add("OnKeyPress", "javascript:return RefNoValidate(event);");
                string userRole = Session["userrole"].ToString().Trim();
                if (userRole.Contains("HS Power User") || userRole.Contains("Super"))
                {

                }
                else if (userRole.Contains("Manager") || userRole.Contains("CMO") || userRole.Contains("Head") || userRole.Contains("Admin"))
                {
                }
                else
                {
                    Response.Redirect(logoutUrl);
                }
                TxtNewBillamt.Attributes.Add("OnKeyPress", "javascript:return DigitValidate(event);");
                TxtNewBillamt.Attributes.Add("onpaste", "JavaScript:return false;");
            }

        }

    }

    protected void Btnsearch_Click(object sender, EventArgs e)
    {
         objHelperBAL = new HelperBAL();
        string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
        string refno = Textsearch.Text.Trim();
        if (refno.Length < 3)
        {
            Lblmsg.Text = "Please Enter a Valid Ref No.";
            return;
        }
        else if (refno.Length > 0 && !objHelperBAL.checkRefNo(refno))
        {
            Lblmsg.Text = specialCharError +" in RefNo.";
            return;
        }
        else
        {
            // string sql = "SELECT a.REFNO,PR_NAME,HOSPNAME,b.BILLTOT,a.CLAIMSTATUS FROM commonview a LEFT OUTER JOIN EXTENDED_CLAIMS b ON(a.refno=b.refno AND a.CLAIM_HIST_TABLE_SZ=b.HID) WHERE a.refno=? ";
            // string entitytype = Convert.ToString(Session["entitytype"]);
            //if (entitytype != "HS")
            //{
            //    sql += " AND TPACODE=?";
            //}
            //OracleCommand cmd = new OracleCommand(sql, conn);
            //cmd.Parameters.AddWithValue("@vrefno", refno);
            //if (entitytype != "HS")
            //{
            //    string payercode = Convert.ToString(Session["entitycode"]);
            //    cmd.Parameters.AddWithValue("@vTPACODE", payercode);
            //}
            //OracleDataAdapter adpt = new OracleDataAdapter(cmd);

            string entitytype = Convert.ToString(Session["entitytype"]);
            string payercode = Convert.ToString(Session["entitycode"]);

            DataTable dt = new DataTable();
            objEPaymentBAL = new OPEPaymentBAL();
            try
            {
                //adpt.Fill(dt);
                objClaimsBAL = new OPClaimsBAL();
                dt = objClaimsBAL.ClaimBillAmountSearch(refno, entitytype, payercode);
                if (dt.Rows.Count > 0)
                {
                    if (dt.Rows[0].ItemArray.GetValue(4).ToString().Equals("UNSUBMITTED"))
                    {
                        Lblmsg.Text = "Claim is Not submitted for this Ref No !!";
                    }
                    else
                    {
                        Tab_MemData.Visible = true;
                        
                        lblrefno.Text = dt.Rows[0].ItemArray.GetValue(0).ToString();
                        lblpname.Text = dt.Rows[0].ItemArray.GetValue(1).ToString();
                        LblHosp.Text = dt.Rows[0].ItemArray.GetValue(2).ToString();
                        lblbillamt.Text = dt.Rows[0].ItemArray.GetValue(3).ToString();
                        bool isEFTIdExist = objEPaymentBAL.isEFTIdGenerated(refno);
                        if (!isEFTIdExist)
                        {
                            BtnUpdate.Visible = true;
                        }
                        else
                        {
                            BtnUpdate.Visible = false;
                            Lblmsg.Text = "EFT Id is Generated for "+ refno+". You cannot Update the Claim Bill Amount...";
                        }
                    }
                }
                else
                {
                    Lblmsg.Text = "Invalid Ref No !!";
                    Tab_MemData.Visible = false;
                    BtnUpdate.Visible = false;
                }
            }
            catch (Exception ex)
            {
                Lblmsg.Text = "There seems to be an exception !!";
            }
        }       
    }
    
    protected void BtnUpdate_Click(object sender, EventArgs e)
    {
        string newbillamt = TxtNewBillamt.Text.Trim();
        if (newbillamt.Length > 0)
        {
            double result = 0;
            if (double.TryParse(newbillamt, out result))
            {
                if (result < 10)
                {
                    Lblmsg.Text = "Bill Amount Should be >10 !!";
                }
                else
                {
                    try
                    {
                        ////string sql = "UPDATE EXTENDED_CLAIMS SET BILLTOT=? where REFNO=? and HID=(select MAX(HID) from EXTENDED_CLAIMS where REFNO=?)";
                        ////string sql1 = "INSERT INTO PPN_CLAIMRESETTRAIL(REFNO,ENTITYCODE,ENTITYNAME,USERID,USERNAME,USERROLE,RESETDATE,RESETTYPE) VALUES(?,?,?,?,?,?,getdate(),?)";

                        //OracleCommand cmd = new OracleCommand(sql, conn);
                        //OracleCommand cmd1 = new OracleCommand(sql1, conn);
                        //cmd.Parameters.Add("vBILLTOT", result);
                        //cmd.Parameters.Add("vrefno1", lblrefno.Text.Trim());
                        //cmd.Parameters.Add("vrefno2", lblrefno.Text.Trim());

                        //cmd1.Parameters.AddWithValue("@vREFNO", lblrefno.Text.Trim());
                        //cmd1.Parameters.AddWithValue("@vENTITYCODE", Convert.ToString(Session["entitycode"]));
                        //cmd1.Parameters.AddWithValue("@vENTITYNAME", Convert.ToString(Session["entityname"]));
                        //cmd1.Parameters.AddWithValue("@vUSERID", Convert.ToString(Session["userid"]));
                        //cmd1.Parameters.AddWithValue("@vUSERNAME", Convert.ToString(Session["username"]));
                        //cmd1.Parameters.AddWithValue("@vUSERROLE", Convert.ToString(Session["userrole"]));
                        //cmd1.Parameters.AddWithValue("@vRESETTYPE", "CLAIM BILL AMOUNT");

                        //conn.Open();
                        //cmd.ExecuteNonQuery();
                        //cmd1.ExecuteNonQuery();
                        //conn.Close();
                        objClaimsBAL = new OPClaimsBAL();
                        string refno = lblrefno.Text.Trim();
                        string entitycode = Convert.ToString(Session["entitycode"]);
                        string entityname = Convert.ToString(Session["entityname"]);
                        string userid = Convert.ToString(Session["userid"]);
                        string username = Convert.ToString(Session["username"]);
                        string userrole = Convert.ToString(Session["userrole"]);

                        objClaimsBAL.UpdateClaimsBillAmount(refno, entitycode, entityname, userid, username, userrole, result);
                        Lblmsg.Text = "Total Bill Amount for Patient " + lblpname.Text + " with Ref No " + lblrefno.Text + " has been Updated !!";
                        Tab_MemData.Visible = false;
                        BtnUpdate.Visible = false;
                        TxtNewBillamt.Text = "";
                    }
                    catch (Exception ex)
                    {
                        Lblmsg.Text = "There seems to be an exception !!";
                    }
                }
            }
            else
            {
                Lblmsg.Text = "Please Enter New Bill Amount in Numbers !!";
            }
        }
        else
        {
            Lblmsg.Text = "Please Enter New Bill Amount. !!";
        }

    }
    #endregion
}
