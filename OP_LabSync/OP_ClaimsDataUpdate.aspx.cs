using System;
using System.Data;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Configuration;

public partial class LabSync_OP_ClaimsDataUpdate : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    OPClaimsBAL objClaimsBAL = null;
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
            a1.Visible = false;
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
            }

        }

    }
    
    protected void BtnApprover_Click(object sender, EventArgs e)
    {
        if (validateRefNo())
        {
            if (Convert.ToString(ViewState["apvrstatus"]).Length > 3)
            {
                if ((Convert.ToString(ViewState["cmostatus"]).Length > 3) || (Convert.ToString(ViewState["headstataus"]).Length > 3))
                {
                    Lblmsg.Text = "You Cannot remove Approver Details as CMO/Claims Head already Processed this Case !!";
                }
                else
                {


                    //string sql1 = "UPDATE EXTENDED_CLAIMS SET APVR_AMT=NULL,APVR_AMTWORDS=NULL, APVR_STATUS=NULL, APVR_REMARKS=NULL, APVR_BY=NULL, APVR_TIME=NULL WHERE refno=:vrefno1 AND HID=(SELECT MAX(HID) FROM EXTENDED_CLAIMS WHERE refno=:vrefno2)";
                    //string sql2 = "UPDATE TPADETAILS SET(CLAIMAPPAMOUNT,CLAIMAPPAMTINWORDS,CLAIMRESPSTATUS,CLAIM_REMARKS,CLAIMAPPROVER,CLAIMPROTIME,CLAIMSTATUS)=(SELECT NULL,NULL,NULL,NULL,NULL,NULL,(CASE WHEN b.VTIME IS NULL THEN A.HOSPCLAIMREQ ELSE 'VALIDATED' END) CLAIMSTATUS FROM CLAIMSHISTORYTABLE a LEFT OUTER JOIN CGHS_CLAIM_VALID b ON(a.REFNO=b.REFNO AND a.HISTORYID=b.HID)  WHERE a.refno=:vrefno1 AND a.HISTORYID=(SELECT MAX(HISTORYID) FROM CLAIMSHISTORYTABLE WHERE REFNO=:vrefno2)) WHERE refno=:vrefno3";
                    //string sql3 = "UPDATE CLAIMSHISTORYTABLE SET(CLAIMAPPAMOUNT,CLAIMAPPAMTINWORDS,CLAIMRESPSTATUS,CLAIM_REMARKS,CLAIMAPPROVER,CLAIMPROTIME,CLAIMSTATUS)=(SELECT NULL,NULL,NULL,NULL,NULL,NULL,(CASE WHEN b.VTIME IS NULL THEN A.HOSPCLAIMREQ ELSE 'VALIDATED' END) CLAIMSTATUS FROM CLAIMSHISTORYTABLE a LEFT OUTER JOIN CGHS_CLAIM_VALID b ON(a.REFNO=b.REFNO AND a.HISTORYID=b.HID)  WHERE a.refno=:vrefno1 AND a.HISTORYID=(SELECT MAX(HISTORYID) FROM CLAIMSHISTORYTABLE WHERE REFNO=:vrefno2)) WHERE refno=:vrefno3 AND HISTORYID=(SELECT MAX(HISTORYID) FROM CLAIMSHISTORYTABLE WHERE REFNO=:vrefno4)";
                    //string sql4 = "INSERT INTO PPN_CLAIMRESETTRAIL(REFNO,ENTITYCODE,ENTITYNAME,USERID,USERNAME,USERROLE,RESETDATE,RESETTYPE) VALUES(:vREFNO,:vENTITYCODE,:vENTITYNAME,:vUSERID,:vUSERNAME,:vUSERROLE,sysdate,:vRESETTYPE)";

                    //OracleCommand cmd = new OracleCommand(sql1, conn);
                    //OracleCommand cmd1 = new OracleCommand(sql2, conn);
                    //OracleCommand cmd2 = new OracleCommand(sql3, conn);
                    //OracleCommand cmd3 = new OracleCommand(sql4, conn);
                    //cmd.Parameters.AddWithValue("@vrefno1", refno);
                    //cmd.Parameters.AddWithValue("@vrefno2", refno);

                    //cmd1.Parameters.AddWithValue("@vrefno1", refno);
                    //cmd1.Parameters.AddWithValue("@vrefno2", refno);
                    //cmd1.Parameters.AddWithValue("@vrefno3", refno);

                    //cmd2.Parameters.AddWithValue("@vrefno1", refno);
                    //cmd2.Parameters.AddWithValue("@vrefno2", refno);
                    //cmd2.Parameters.AddWithValue("@vrefno3", refno);
                    //cmd2.Parameters.AddWithValue("@vrefno4", refno);


                    //cmd3.Parameters.AddWithValue("@vREFNO", refno);
                    //cmd3.Parameters.AddWithValue("@vENTITYCODE", Convert.ToString(Session["entitycode"]));
                    //cmd3.Parameters.AddWithValue("@vENTITYNAME", Convert.ToString(Session["entityname"]));
                    //cmd3.Parameters.AddWithValue("@vUSERID", Convert.ToString(Session["userid"]));
                    //cmd3.Parameters.AddWithValue("@vUSERNAME", Convert.ToString(Session["username"]));
                    //cmd3.Parameters.AddWithValue("@vUSERROLE", Convert.ToString(Session["userrole"]));
                    //cmd3.Parameters.AddWithValue("@vRESETTYPE", "APPROVER");

                    try
                    {
                        //conn.Open();
                        //cmd.ExecuteNonQuery();
                        //cmd1.ExecuteNonQuery();
                        //cmd2.ExecuteNonQuery();
                        //cmd3.ExecuteNonQuery();
                        //conn.Close();
                        objClaimsBAL = new OPClaimsBAL();
                        string refno = Convert.ToString(ViewState["refno"]);
                        string entitycode = Convert.ToString(Session["entitycode"]);
                        string entityname = Convert.ToString(Session["entityname"]);
                        string userid = Convert.ToString(Session["userid"]);
                        string username = Convert.ToString(Session["username"]);
                        string userrole = Convert.ToString(Session["userrole"]);
                        objClaimsBAL.updateProcessApprover(refno, entitycode, entityname, userid, username, userrole);
                        Lblmsg.Text = "Approver Details for Patient: " + Convert.ToString(ViewState["pname"]) + "; Ref No: " + Convert.ToString(ViewState["refno"]) + " has been Removed !!";
                    }
                    catch (Exception ex)
                    {
                        Lblmsg.Text = "Seems to be an Exception !!";
                    }
                }
            }
            else
            {
                Lblmsg.Text = "Approver is not Processed this Case yet...There is no data to Remove !!";
            }
        }
        else
        {
            Lblmsg.Text = "Please Enter a Valid Ref No.";
        }
    }

    protected void BtnCMO_Click(object sender, EventArgs e)
    {
        if (validateRefNo())
        {
            if (Convert.ToString(ViewState["cmostatus"]).Length > 3)
            {
                if (Convert.ToString(ViewState["headstataus"]).Length > 3)
                {
                    Lblmsg.Text = "You Cannot remove CMO Details as Claims Head already Processed this Case !!";
                }
                else
                {

                    ////string sql1 = "UPDATE EXTENDED_CLAIMS SET CMO_AMT=NULL,CMO_AMTWORDS=NULL, CMO_STATUS=NULL, CMO_REMARKS=NULL, CMO_BY=NULL, CMO_TIME=NULL WHERE refno=:vrefno1 AND HID=(SELECT MAX(HID) FROM EXTENDED_CLAIMS WHERE refno=:vrefno2)";
                    ////string sql2 = "UPDATE TPADETAILS SET(CLAIMAPPAMOUNT,CLAIMAPPAMTINWORDS,CLAIMSTATUS,CLAIM_REMARKS,CLAIMAPPROVER,CLAIMPROTIME,CLAIMRESPSTATUS)=(SELECT APVR_AMT,APVR_AMTWORDS,APVR_STATUS,APVR_REMARKS,APVR_BY,APVR_TIME,APVR_STATUS CLAIMRESPSTATUS FROM EXTENDED_CLAIMS WHERE REFNO=:vREFNO1 AND HID=(SELECT MAX(HID) FROM EXTENDED_CLAIMS WHERE REFNO=:vREFNO2)) WHERE refno=:vREFNO3";
                    ////string sql3 = "UPDATE CLAIMSHISTORYTABLE SET(CLAIMAPPAMOUNT,CLAIMAPPAMTINWORDS,CLAIMSTATUS,CLAIM_REMARKS,CLAIMAPPROVER,CLAIMPROTIME,CLAIMRESPSTATUS)=(SELECT APVR_AMT,APVR_AMTWORDS,APVR_STATUS,APVR_REMARKS,APVR_BY,APVR_TIME,APVR_STATUS CLAIMRESPSTATUS FROM EXTENDED_CLAIMS WHERE REFNO=:vREFNO1 AND HID=(SELECT MAX(HID) FROM EXTENDED_CLAIMS WHERE REFNO=:vREFNO2)) WHERE refno=:vREFNO3";
                    ////string sql4 = "INSERT INTO PPN_CLAIMRESETTRAIL(REFNO,ENTITYCODE,ENTITYNAME,USERID,USERNAME,USERROLE,RESETDATE,RESETTYPE) VALUES(:vREFNO,:vENTITYCODE,:vENTITYNAME,:vUSERID,:vUSERNAME,:vUSERROLE,sysdate,:vRESETTYPE)";

                    //OracleCommand cmd = new OracleCommand(sql1, conn);
                    //OracleCommand cmd1 = new OracleCommand(sql2, conn);
                    //OracleCommand cmd2 = new OracleCommand(sql3, conn);
                    //OracleCommand cmd3 = new OracleCommand(sql4, conn);
                    //cmd.Parameters.AddWithValue("@vrefno1", refno);
                    //cmd.Parameters.AddWithValue("@vrefno2", refno);

                    //cmd1.Parameters.AddWithValue("@vrefno1", refno);
                    //cmd1.Parameters.AddWithValue("@vrefno2", refno);
                    //cmd1.Parameters.AddWithValue("@vrefno3", refno);

                    //cmd2.Parameters.AddWithValue("@vrefno1", refno);
                    //cmd2.Parameters.AddWithValue("@vrefno2", refno);
                    //cmd2.Parameters.AddWithValue("@vrefno3", refno);

                    //cmd3.Parameters.AddWithValue("@vREFNO", refno);
                    //cmd3.Parameters.AddWithValue("@vENTITYCODE", Convert.ToString(Session["entitycode"]));
                    //cmd3.Parameters.AddWithValue("@vENTITYNAME", Convert.ToString(Session["entityname"]));
                    //cmd3.Parameters.AddWithValue("@vUSERID", Convert.ToString(Session["userid"]));
                    //cmd3.Parameters.AddWithValue("@vUSERNAME", Convert.ToString(Session["username"]));
                    //cmd3.Parameters.AddWithValue("@vUSERROLE", Convert.ToString(Session["userrole"]));
                    //cmd3.Parameters.AddWithValue("@vRESETTYPE", "CMO");

                    try
                    {
                        //conn.Open();
                        //cmd.ExecuteNonQuery();
                        //cmd1.ExecuteNonQuery();
                        //cmd2.ExecuteNonQuery();
                        //cmd3.ExecuteNonQuery();
                        //conn.Close();
                        string refno = Convert.ToString(ViewState["refno"]);
                        objClaimsBAL = new OPClaimsBAL();
                        string entitycode = Convert.ToString(Session["entitycode"]);
                        string entityname = Convert.ToString(Session["entityname"]);
                        string userid = Convert.ToString(Session["userid"]);
                        string username = Convert.ToString(Session["username"]);
                        string userrole = Convert.ToString(Session["userrole"]);
                        objClaimsBAL.updateCMOProcess(refno, entitycode, entityname, userid, username, userrole);
                        Lblmsg.Text = "CMO Details for Patient: " + Convert.ToString(ViewState["pname"]) + "; Ref No: " + Convert.ToString(ViewState["refno"]) + " has been Removed !!";
                    }
                    catch (Exception ex)
                    {
                        Lblmsg.Text = "Seems to be an Exception !!";
                    }
                }
            }
            else
            {
                Lblmsg.Text = "CMO is not Processed this Case yet...There is no data to Remove !!";
            }
        }
        else
        {
            Lblmsg.Text = "Please Enter a Valid Ref No.";
        }
    }
    
    protected void BtnHead_Click(object sender, EventArgs e)
    {
        if (validateRefNo())
        {
            if (Convert.ToString(ViewState["headstataus"]).Length > 3)
            {
                //string refno = Convert.ToString(ViewState["refno"]);
                //string sql1 = "UPDATE EXTENDED_CLAIMS SET CLAIMHEAD_AMT=NULL,CLAIMHEAD_AMTWORDS=NULL, CLAIMHEAD_STATUS=NULL, CLAIMHEAD_REMARKS=NULL, CLAIMHEAD_BY=NULL, CLAIMHEAD_TIME=NULL WHERE refno=:vrefno1 AND HID=(SELECT MAX(HID) FROM EXTENDED_CLAIMS WHERE refno=:vrefno2)";
                //string sql2 = "UPDATE TPADETAILS SET(CLAIMAPPAMOUNT,CLAIMAPPAMTINWORDS,CLAIMSTATUS,CLAIM_REMARKS,CLAIMAPPROVER,CLAIMPROTIME,CLAIMRESPSTATUS)=(SELECT APPAMT,AMTWORDS,CLAIMSTATUS,CLAIMREMARKS,APPROVEDBY,CLAIMPROTIME,NVL(SUBSTR(CLAIMSTATUS,1,INSTR(CLAIMSTATUS,'-')-1),CLAIMSTATUS) CLAIMRESPSTATUS FROM(SELECT (CASE WHEN CMO_STATUS IS NULL THEN APVR_AMT ELSE CMO_AMT END) APPAMT,(CASE WHEN CMO_STATUS IS NULL THEN APVR_AMTWORDS ELSE CMO_AMTWORDS END) AMTWORDS,(CASE WHEN CMO_STATUS IS NULL THEN APVR_STATUS ELSE CMO_STATUS END) CLAIMSTATUS,(CASE WHEN CMO_STATUS IS NULL THEN APVR_REMARKS ELSE CMO_REMARKS END) CLAIMREMARKS,(CASE WHEN CMO_STATUS IS NULL THEN APVR_BY ELSE CMO_BY END) APPROVEDBY,(CASE WHEN CMO_STATUS IS NULL THEN APVR_TIME ELSE CMO_TIME END) CLAIMPROTIME FROM EXTENDED_CLAIMS WHERE REFNO=:vREFNO1 AND HID=(SELECT MAX(HID) FROM EXTENDED_CLAIMS WHERE REFNO=:vREFNO2))) WHERE refno=:vREFNO3";
                //string sql3 = "UPDATE CLAIMSHISTORYTABLE SET(CLAIMAPPAMOUNT,CLAIMAPPAMTINWORDS,CLAIMSTATUS,CLAIM_REMARKS,CLAIMAPPROVER,CLAIMPROTIME,CLAIMRESPSTATUS)=(SELECT APPAMT,AMTWORDS,CLAIMSTATUS,CLAIMREMARKS,APPROVEDBY,CLAIMPROTIME,NVL(SUBSTR(CLAIMSTATUS,1,INSTR(CLAIMSTATUS,'-')-1),CLAIMSTATUS) CLAIMRESPSTATUS FROM(SELECT (CASE WHEN CMO_STATUS IS NULL THEN APVR_AMT ELSE CMO_AMT END) APPAMT,(CASE WHEN CMO_STATUS IS NULL THEN APVR_AMTWORDS ELSE CMO_AMTWORDS END) AMTWORDS,(CASE WHEN CMO_STATUS IS NULL THEN APVR_STATUS ELSE CMO_STATUS END) CLAIMSTATUS,(CASE WHEN CMO_STATUS IS NULL THEN APVR_REMARKS ELSE CMO_REMARKS END) CLAIMREMARKS,(CASE WHEN CMO_STATUS IS NULL THEN APVR_BY ELSE CMO_BY END) APPROVEDBY,(CASE WHEN CMO_STATUS IS NULL THEN APVR_TIME ELSE CMO_TIME END) CLAIMPROTIME FROM EXTENDED_CLAIMS WHERE REFNO=:vREFNO1 AND HID=(SELECT MAX(HID) FROM EXTENDED_CLAIMS WHERE REFNO=:vREFNO2))) WHERE refno=:vREFNO3";
                //string sql4 = "INSERT INTO PPN_CLAIMRESETTRAIL(REFNO,ENTITYCODE,ENTITYNAME,USERID,USERNAME,USERROLE,RESETDATE,RESETTYPE) VALUES(:vREFNO,:vENTITYCODE,:vENTITYNAME,:vUSERID,:vUSERNAME,:vUSERROLE,sysdate,:vRESETTYPE)";

                //OracleCommand cmd = new OracleCommand(sql1, conn);
                //OracleCommand cmd1 = new OracleCommand(sql2, conn);
                //OracleCommand cmd2 = new OracleCommand(sql3, conn);
                //OracleCommand cmd3 = new OracleCommand(sql4, conn);
                //cmd.Parameters.AddWithValue("@vrefno1", refno);
                //cmd.Parameters.AddWithValue("@vrefno2", refno);

                //cmd1.Parameters.AddWithValue("@vrefno1", refno);
                //cmd1.Parameters.AddWithValue("@vrefno2", refno);
                //cmd1.Parameters.AddWithValue("@vrefno3", refno);

                //cmd2.Parameters.AddWithValue("@vrefno1", refno);
                //cmd2.Parameters.AddWithValue("@vrefno2", refno);
                //cmd2.Parameters.AddWithValue("@vrefno3", refno);

                //cmd3.Parameters.AddWithValue("@vREFNO", refno);
                //cmd3.Parameters.AddWithValue("@vENTITYCODE", Convert.ToString(Session["entitycode"]));
                //cmd3.Parameters.AddWithValue("@vENTITYNAME", Convert.ToString(Session["entityname"]));
                //cmd3.Parameters.AddWithValue("@vUSERID", Convert.ToString(Session["userid"]));
                //cmd3.Parameters.AddWithValue("@vUSERNAME", Convert.ToString(Session["username"]));
                //cmd3.Parameters.AddWithValue("@vUSERROLE", Convert.ToString(Session["userrole"]));
                //cmd3.Parameters.AddWithValue("@vRESETTYPE", "CLAIMS HEAD");

                try
                {
                    //conn.Open();
                    //cmd.ExecuteNonQuery();
                    //cmd1.ExecuteNonQuery();
                    //cmd2.ExecuteNonQuery();
                    //cmd3.ExecuteNonQuery();
                    //conn.Close();
                    string refno = Convert.ToString(ViewState["refno"]);
                    objClaimsBAL = new OPClaimsBAL();
                    string entitycode = Convert.ToString(Session["entitycode"]);
                    string entityname = Convert.ToString(Session["entityname"]);
                    string userid = Convert.ToString(Session["userid"]);
                    string username = Convert.ToString(Session["username"]);
                    string userrole = Convert.ToString(Session["userrole"]);
                    objClaimsBAL.updateClaimHeadProcess(refno, entitycode, entityname, userid, username, userrole);

                    Lblmsg.Text = "Claims Head Details for Patient: " + Convert.ToString(ViewState["pname"]) + "; Ref No: " + Convert.ToString(ViewState["refno"]) + " has been Removed !!";
                }
                catch (Exception ex)
                {
                    Lblmsg.Text = "Seems to be an Exception !!";
                }

            }
            else
            {
                Lblmsg.Text = "Claims Head is not Processed this Case yet...There is no data to Remove !!";
            }
        }
        else
        {
            Lblmsg.Text = "Please Enter a Valid Ref No.";
        }
    }
    
    protected void BtnValidator_Click(object sender, EventArgs e)
    {
        if (validateRefNo())
        {
            if (Convert.ToString(ViewState["apvrstatus"]).Length > 3)
            {
                Lblmsg.Text = "You Cannot remove Validator Details as Approver already Processed this Case !!";
            }
            else
            {
                //string refno = Convert.ToString(ViewState["refno"]);
                //string sql1 = "UPDATE CGHS_CLAIM_VALID SET VID=null,VTIME=null,VREMARKS=null,FILE1=null,FILE2=null,FILEREMARKS1=null,FILEREMARKS2=null WHERE refno=:vrefno1 AND HID=(SELECT MAX(HID) FROM CGHS_CLAIM_VALID WHERE refno=:vrefno2)";
                //string sql2 = "UPDATE TPADETAILS SET CLAIMSTATUS=(SELECT HOSPCLAIMREQ FROM CLAIMSHISTORYTABLE WHERE refno=:vrefno1 AND HISTORYID=(SELECT MAX(HISTORYID) FROM CLAIMSHISTORYTABLE WHERE REFNO=:vrefno2))  WHERE REFNO=:vrefno3";
                //string sql3 = "UPDATE CLAIMSHISTORYTABLE SET CLAIMSTATUS=(SELECT HOSPCLAIMREQ FROM CLAIMSHISTORYTABLE WHERE refno=:vrefno1 AND HISTORYID=(SELECT MAX(HISTORYID) FROM CLAIMSHISTORYTABLE WHERE REFNO=:vrefno2)) WHERE refno=:vrefno3 AND HISTORYID=(SELECT MAX(HISTORYID) FROM CLAIMSHISTORYTABLE WHERE REFNO=:vrefno4)";
                //string sql4 = "INSERT INTO PPN_CLAIMRESETTRAIL(REFNO,ENTITYCODE,ENTITYNAME,USERID,USERNAME,USERROLE,RESETDATE,RESETTYPE) VALUES(:vREFNO,:vENTITYCODE,:vENTITYNAME,:vUSERID,:vUSERNAME,:vUSERROLE,sysdate,:vRESETTYPE)";

                //OracleCommand cmd = new OracleCommand(sql1, conn);
                //OracleCommand cmd1 = new OracleCommand(sql2, conn);
                //OracleCommand cmd2 = new OracleCommand(sql3, conn);
                //OracleCommand cmd3 = new OracleCommand(sql4, conn);
                //cmd.Parameters.AddWithValue("@vrefno1", refno);
                //cmd.Parameters.AddWithValue("@vrefno2", refno);

                //cmd1.Parameters.AddWithValue("@vrefno1", refno);
                //cmd1.Parameters.AddWithValue("@vrefno2", refno);
                //cmd1.Parameters.AddWithValue("@vrefno3", refno);

                //cmd2.Parameters.AddWithValue("@vrefno1", refno);
                //cmd2.Parameters.AddWithValue("@vrefno2", refno);
                //cmd2.Parameters.AddWithValue("@vrefno3", refno);
                //cmd2.Parameters.AddWithValue("@vrefno4", refno);


                //cmd3.Parameters.AddWithValue("@vREFNO", refno);
                //cmd3.Parameters.AddWithValue("@vENTITYCODE", Convert.ToString(Session["entitycode"]));
                //cmd3.Parameters.AddWithValue("@vENTITYNAME", Convert.ToString(Session["entityname"]));
                //cmd3.Parameters.AddWithValue("@vUSERID", Convert.ToString(Session["userid"]));
                //cmd3.Parameters.AddWithValue("@vUSERNAME", Convert.ToString(Session["username"]));
                //cmd3.Parameters.AddWithValue("@vUSERROLE", Convert.ToString(Session["userrole"]));
                //cmd3.Parameters.AddWithValue("@vRESETTYPE", "VALIDATOR");

                try
                {
                    //conn.Open();
                    //cmd.ExecuteNonQuery();
                    //cmd1.ExecuteNonQuery();
                    //cmd2.ExecuteNonQuery();
                    //cmd3.ExecuteNonQuery();
                    //conn.Close();
                    string refno = Convert.ToString(ViewState["refno"]);
                    objClaimsBAL = new OPClaimsBAL();
                    string entitycode = Convert.ToString(Session["entitycode"]);
                    string entityname = Convert.ToString(Session["entityname"]);
                    string userid = Convert.ToString(Session["userid"]);
                    string username = Convert.ToString(Session["username"]);
                    string userrole = Convert.ToString(Session["userrole"]);
                    objClaimsBAL.updateValidatorProcess(refno, entitycode, entityname, userid, username, userrole);

                    Lblmsg.Text = "Validator Details for Patient: " + Convert.ToString(ViewState["pname"]) + "; Ref No: " + Convert.ToString(ViewState["refno"]) + " has been Removed !!";
                }
                catch (Exception ex)
                {
                    Lblmsg.Text = "Seems to be an Exception !!";
                }
            }
        }
        else
        {
            Lblmsg.Text = "Please Enter a Valid Ref No.";
        }
    }
    #endregion

    #region PUBLIC METHODS
    private bool validateRefNo()
    {
        objHelperBAL = new HelperBAL();
        string specialCharError = objHelperBAL.SpecialCharacterErrorMsg();
        bool retvalue = false;
        string refno = Textsearch.Text.Trim();
        if (refno.Length < 3)
        {
            Lblmsg.Text = "Please Enter a Valid Ref No..";
            return false;
        }
        else if (refno.Length > 0 && !objHelperBAL.checkRefNo(refno))
        {
            Lblmsg.Text = specialCharError +" in RefNo.";
            return false;
        }
        else
        {
            //string sql = "SELECT a.REFNO,PR_NAME,APVR_STATUS,CMO_STATUS,CLAIMHEAD_STATUS FROM PATIENTINFODETAILS a,EXTENDED_CLAIMS b WHERE a.refno=b.refno AND a.refno=? AND b.HID=(SELECT MAX(HID) FROM EXTENDED_CLAIMS WHERE refno=?) ";
            
            //if (entitytype != "HS")
            //{
            //    sql += " AND a.TPACODE=?";
            //}
            //OracleCommand cmd = new OracleCommand(sql, conn);
            //cmd.Parameters.AddWithValue("@vrefno1", refno);
            //cmd.Parameters.AddWithValue("@vrefno2", refno);
            //if (entitytype != "HS")
            //{
            //    string payercode = Convert.ToString(Session["entitycode"]);
            //    cmd.Parameters.AddWithValue("@vTPACODE", payercode);
            //}
            //OracleDataAdapter adpt = new OracleDataAdapter(cmd);
            objClaimsBAL = new OPClaimsBAL();
            string entitytype = Convert.ToString(Session["entitytype"]);
            string payercode = Convert.ToString(Session["entitycode"]);
            DataTable dt = new DataTable();
            dt = objClaimsBAL.validateRefNo(refno, payercode, entitytype);
            try
            {
                //adpt.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    retvalue = true;
                    ViewState["refno"] = dt.Rows[0].ItemArray.GetValue(0).ToString();
                    ViewState["pname"] = dt.Rows[0].ItemArray.GetValue(1).ToString();
                    ViewState["apvrstatus"] = dt.Rows[0].ItemArray.GetValue(2).ToString();
                    ViewState["cmostatus"] = dt.Rows[0].ItemArray.GetValue(3).ToString();
                    ViewState["headstataus"] = dt.Rows[0].ItemArray.GetValue(4).ToString();
                }
            }
            catch (Exception ex)
            {
                Lblmsg.Text = "Seems to be an Exception !!";
            }
        }
        return retvalue;

    }
    #endregion
}
