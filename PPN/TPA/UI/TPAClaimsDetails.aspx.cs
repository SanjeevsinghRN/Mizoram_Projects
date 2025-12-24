# region Using Directives

using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Threading;

//using com.healthsprint.hsint;
using System.EnterpriseServices;
using System.Runtime.InteropServices;
using System.Xml.Serialization;
using System.IO;
using System.Text;
//using System.ComponentModel;

using PdfSharp;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using PdfSharp.Drawing;
using ICSharpCode.SharpZipLib;
using ICSharpCode.SharpZipLib.Zip;

using System.Net;
# endregion

public partial class PPN_TPA_UI_TPAclaimsDetails : System.Web.UI.Page
{


    #region PRIVATE FIELDS

    string refno;
    string userid;
    ClaimsBAL objClaimsBAL = null;
    HelperBAL objHelperBAL = null;
    DownloadBAL fBAL = new DownloadBAL(); //added by Karthick on 15-12-2014 - file upload download
    UnZipFile objUnZipFile = new UnZipFile();
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {

        if (Session["userid"] == null)
        {
            Response.Redirect("~/hConnect/LoginPPN.aspx");
        }

        if (!IsPostBack)
        {
            if (Request.QueryString["refno"] != null)
            {
                string refno = Request.QueryString["refno"].ToString();

                if ((refno.Length > 3) && (refno.Length < 25))
                {
                    if ((refno.Contains("'")) || (refno.Contains("--")) || (refno.Contains(";")))
                    {
                        Session["msg"] = "Invalid Ref No.";
                        Server.Transfer("TPAClaimInbox.aspx", false);
                    }
                    else
                    {

                        BtnPrintClaims.Visible = false;
                        string entitycode = Convert.ToString(Session["entitycode"]);
                        string userrole = Convert.ToString(Session["userRole"]);
                        if (userrole.ToLower().Contains("validator"))
                        {
                            if (userrole.ToLower().Contains("senior"))
                            {
                            }
                            else
                            {
                                ImageButton1.Visible = false;
                                txtaremarks.Disabled = true;
                                ddlstatus.Enabled = false;
                            }
                            BtnClaimRem.Visible = true;
                            //TxtValidation.Enabled = true;
                            TxtValidation.ReadOnly = false;

                        }
                        else if (userrole.ToLower().Equals("viewer"))
                        {
                            ImageButton1.Visible = false;
                        }

                        if ((entitycode.Contains("CGHS")) || (entitycode.Contains("ECHS")))
                        {
                            TR_CGHS_ECHS.Visible = true; // New Row for Claims Validation 
                            HyperLinkRefId.Text = "Referral/Intimation Information";
                            if (entitycode.Contains("CGHS"))
                            {
                                LblPayerDispensary.Text = "CGHS Dispensary";
                            }
                            else if (entitycode.Contains("ECHS"))
                            {
                                LblPayerDispensary.Text = "ECHS Polyclinics";
                            }
                            lblemployer.Text = "Office in which Employed";
                            lblcardholder.Text = "Card Holder";
                            lblcardno.Text = "Card No.";
                            lblcardtype.Text = "Card Type";
                        }
                        else
                        {
                            lblemployer.Text = "Employer";
                            lblcardholder.Text = "Employee Name";
                            lblcardno.Text = "Policy No.";
                            lblcardtype.Text = "Policy Type";
                        }

                        display();
                        FillServiceGridView();
                    }
                }
                else
                {
                    Session["msg"] = "Invalid Ref No.";
                    Server.Transfer("TPAClaimInbox.aspx", false);
                }
            }
            else
            {
                Session["msg"] = "Invalid Ref No.";
                Server.Transfer("TPAClaimInbox.aspx", false);
            }
        }
    }

    protected void GridViewShowUploadedFiles_SelectedIndexChanged(object sender, EventArgs e)
    {
        Download1_Click();
    }

    protected void GridViewShowUploadedFiles2_SelectedIndexChanged(object sender, EventArgs e)
    {
        Download2_Click();
    }

    protected void GridViewShowUploadedFiles3_SelectedIndexChanged(object sender, EventArgs e)
    {
        Download3_Click();
    }

    protected void ImageButton1_Click(object sender, ImageClickEventArgs e)
    {
        objClaimsBAL = new ClaimsBAL();
        TPADetailsBO objTPADetailsBO = null;

        DataTable getDT = null;
        bool flag = true;
        bool emailSend = true;
        string refno = Request.QueryString["refno"];
        string status = ddlstatus.SelectedItem.ToString();
        string userid = Session["userid"].ToString();
        string TPACode = Session["entityCode"].ToString();
        DateTime dt = Convert.ToDateTime(DateTime.Now);
        bool isProcessed = false;
        try
        {
            getDT = new DataTable();
            getDT = objClaimsBAL.GetTPADetails(refno);
            //string tparesponseQuery = "select CLAIMRESPSTATUS from TPADETAILS where refno='" + refno + "' ";
            //OracleCommand cmd = new OracleCommand(tparesponseQuery, con);
            //con.Open();
            //OracleDataReader odrtpa = cmd.ExecuteReader();
            //odrtpa.Read();
            if (getDT.Rows.Count > 0)
            {
                DataRow odrtpa = getDT.Rows[0];
                if (odrtpa["CLAIMRESPSTATUS"].ToString() != "")
                {
                    isProcessed = true;
                }
                else
                {
                    isProcessed = false;
                }
            }
            if (isProcessed)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Request has already been processed !!');", true);
            }
            else
            {
                if (ddlstatus.SelectedIndex == 0)
                {
                    Response.Write("<script>alert('Please select a Claim Status')</script>");
                }
                else
                {
                    if ((ddlstatus.SelectedItem.Text.Trim() == "NEED MORE INFO") || (ddlstatus.SelectedItem.Text.Trim() == "DENIED") || (ddlstatus.SelectedItem.Text.Trim() == "WAIT FOR PAYER APPROVAL"))
                    {
                        txtappamount.Text = "0";
                        txtappinwords.Value = "Zero Only";
                    }
                    if ((ddlstatus.SelectedItem.Text.Trim() == "APPROVED") || (ddlstatus.SelectedItem.Text.Trim() == "VALIDATED"))
                    {
                        decimal appamt = 0;

                        if (txtappamount.Text == "")
                        {
                            Response.Write("<script>window.alert('Please Enter Approved/Enhanced Amount')</script>");
                            flag = false;
                        }
                        else
                        {
                            long result;
                            if (Int64.TryParse(txtappamount.Text.Trim(), out result))
                            {
                                appamt = Convert.ToDecimal(txtappamount.Text);
                                if (appamt <= 0)
                                {
                                    Response.Write("<script>window.alert('Approved/Enhanced Amount should be greater than 0')</script>");
                                    flag = false;
                                }
                            }
                            else
                            {
                                Response.Write("<script>window.alert('Please Enter Approved/Enhanced Amount In Numbers')</script>");
                                flag = false;
                            }
                        }
                    }
                    if (flag)
                    {
                        objTPADetailsBO = new TPADetailsBO();
                        //string updatetpadetails = "update tpadetails set CLAIMPROTIME=:CLAIMPROTIME, CLAIMAPPAMOUNT=:CLAIMAPPAMOUNT, CLAIMRESPSTATUS=:CLAIMRESPSTATUS, CLAIMSTATUS=:CLAIMSTATUS, CLAIMNUM =:CLAIMNUM,CLAIMAPPAMTINWORDS=:CLAIMAPPAMTINWORDS,CLAIM_ROOMRENT =:CLAIM_ROOMRENT,CLAIM_CAPDOCFEE=:CLAIM_CAPDOCFEE,CLAIMAPPROVER=:CLAIMAPPROVER,CLAIM_OTHERS=:CLAIM_OTHERS, CLAIM_REMARKS =:CLAIM_REMARKS where REFNO=:REFNO";
                        //OracleCommand updateCommand = new OracleCommand(updatetpadetails, con);
                        //updateCommand.Parameters.Add("CLAIMPROTIME", dt);
                        objTPADetailsBO.CLAIMPROTIME = dt.ToString();
                        //updateCommand.Parameters.Add("CLAIMAPPAMOUNT", Convert.ToDecimal(txtappamount.Text));
                        //objTPADetailsBO.CLAIMAPPAMOUNT = Convert.ToDecimal(txtappamount.Text.ToString());
                        objTPADetailsBO.CLAIMAPPAMOUNT = txtappamount.Text;

                        if (status.Equals("WAIT FOR PAYER APPROVAL"))
                        {
                            //updateCommand.Parameters.Add("CLAIMRESPSTATUS", null);
                            objTPADetailsBO.CLAIMRESPSTATUS = null;
                        }
                        else
                        {
                            //updateCommand.Parameters.Add("CLAIMRESPSTATUS", status);
                            objTPADetailsBO.CLAIMRESPSTATUS = status;
                        }

                        //updateCommand.Parameters.Add("CLAIMSTATUS", status);
                        objTPADetailsBO.CLAIMSTATUS = status;
                        //updateCommand.Parameters.Add("CLAIMNUM", LBLauthNo.Text);
                        objTPADetailsBO.CLAIMNUM = LBLauthNo.Text;
                        //updateCommand.Parameters.Add("CLAIMAPPAMTINWORDS", txtappinwords.Value);
                        objTPADetailsBO.CLAIMAPPAMTINWORDS = txtappinwords.Value;
                        //updateCommand.Parameters.Add("CLAIM_ROOMRENT", txtrrent.Value);
                        objTPADetailsBO.CLAIM_ROOMRENT = txtrrent.Value;
                        //updateCommand.Parameters.Add("CLAIM_CAPDOCFEE", txtdfee.Value);
                        objTPADetailsBO.CLAIM_CAPDOCFEE = txtdfee.Value;
                        //updateCommand.Parameters.Add("CLAIMAPPROVER", userid);
                        objTPADetailsBO.CLAIMAPPROVER = userid;
                        //updateCommand.Parameters.Add("CLAIM_OTHERS", txtothers.Value);
                        objTPADetailsBO.CLAIM_OTHERS = txtothers.Value;
                        //updateCommand.Parameters.Add("CLAIM_REMARKS", txtaremarks.Value);
                        objTPADetailsBO.CLAIM_REMARKS = txtaremarks.Value;
                        //updateCommand.Parameters.Add("REFNO", refno);
                        objTPADetailsBO.REFNO = refno;

                        //OracleCommand histCmd = new OracleCommand("CLAIMHISTORYATTPA", con);
                        //histCmd.CommandType = CommandType.StoredProcedure;
                        //histCmd.Parameters.AddWithValue("@getrefno ", refno);

                        try
                        {

                            objClaimsBAL.UpdateTPADetailsClaimHistory(objTPADetailsBO, refno);

                        }
                        catch (Exception ex)
                        {
                            emailSend = false;
                            Response.Write("<script>window.alert('Response cannot be submitted. Please check the  Data & Re-submit !!')</script>");
                        }
                        finally
                        {

                            if (emailSend)
                            {
                                Session["msg"] = "Response for  " + lblpname.Text + " is Submitted to " + ConfirmPronameLB.Text + "";
                                Server.Transfer("TPAClaimInbox.aspx");
                            }
                        }
                    }
                }
            }

        }
        catch (Exception ex)
        {

            throw ex;
        }
        finally
        {
            objClaimsBAL = null;
            if (getDT != null)
            {
                getDT.Dispose();
            }
        }

    }

    protected void GridViewShowUploadedFiles4_SelectedIndexChanged(object sender, EventArgs e)
    {
        Download4_Click();
    }

    protected void BtnClaimRem_Click(object sender, EventArgs e)
    {
        objClaimsBAL = new ClaimsBAL();
        DataTable dt = null;

        bool isupdate = false;
        try
        {
            dt = new DataTable();
            string valRemarks = TxtValidation.Text.Trim();
            if (valRemarks.Length > 5)
            {
                string hid = Convert.ToString(ViewState["hid"]).Trim();
                string refno = LBLRefId.Text.Trim();
                //string updatequery = "select REFNO,VID from CGHS_CLAIM_VALID where REFNO='" + refno + "' and HID='" + hid + "'";
                //OracleDataAdapter adpt = new OracleDataAdapter(updatequery, con);
                //DataTable dt = new DataTable();
                //adpt.Fill(dt);
                dt = objClaimsBAL.GetClaimTPACGHSCLAIMVALID(refno, hid);
                string validatorid = "";
                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    validatorid = row["VID"].ToString();
                }
                if (validatorid.Length > 2)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Validation Remarks has already been Updated !!');", true);
                }
                else
                {
                    if (valRemarks.Length > 1000)
                    {
                        valRemarks = valRemarks.Substring(0, 1000);
                    }

                    try
                    {
                        //string isexist = Convert.ToString(ViewState["isvalidexist"]);
                        //if (isexist.Trim().Equals("yes"))
                        //{
                        //    updatequery = "UPDATE CGHS_CLAIM_VALID SET VID=:v_VID,VTIME=sysdate,VREMARKS=:v_VREMARKS WHERE REFNO=:v_REFNO AND HID=:v_HID";
                        //}
                        //else
                        //{
                        //    updatequery = "INSERT INTO CGHS_CLAIM_VALID(VID,VTIME,VREMARKS,REFNO,HID) VALUES(:v_VID,sysdate,:v_VREMARKS,:v_REFNO,:v_HID)";
                        //}
                        //string userid = Session["userid"].ToString();

                        //OracleCommand Cmd = new OracleCommand(updatequery, con);
                        //Cmd.Parameters.Add("v_VID", userid);
                        //Cmd.Parameters.Add("v_VREMARKS", valRemarks);
                        //Cmd.Parameters.Add("v_REFNO", refno);
                        //Cmd.Parameters.Add("v_HID", hid);
                        //con.Open();
                        //Cmd.ExecuteNonQuery();
                        //string claimstatus = "PRE-VALIDATED";
                        //updatequery = "UPDATE TPADETAILS SET CLAIMSTATUS=:v_Claim_Status  WHERE REFNO=:v_refno";
                        //Cmd = new OracleCommand(updatequery, con);
                        //Cmd.Parameters.Add("v_Claim_Status", claimstatus);
                        //Cmd.Parameters.Add("v_refno", refno);
                        //Cmd.ExecuteNonQuery();
                        //updatequery = "UPDATE CLAIMSHISTORYTABLE SET CLAIMSTATUS=:v_Claim_Status  WHERE REFNO=:v_refno AND HISTORYID=:v_hid";
                        //Cmd = new OracleCommand(updatequery, con);
                        //Cmd.Parameters.Add("v_Claim_Status", claimstatus);
                        //Cmd.Parameters.Add("v_refno", refno);
                        //Cmd.Parameters.Add("v_hid", hid);
                        //Cmd.ExecuteNonQuery();

                        //con.Close();
                        //Cmd.Dispose();
                        //isupdate = true;


                        string isexist = Convert.ToString(ViewState["isvalidexist"]);
                        string userid = Session["userid"].ToString();
                        string claimstatus = "PRE-VALIDATED";
                        objClaimsBAL.ClaimUpdateInsertCGHSCLAIMVALID(isexist, userid, valRemarks, refno, hid, claimstatus);
                        isupdate = true;
                    }
                    finally
                    {

                        objClaimsBAL = null;
                        if (dt != null)
                        {
                            dt.Dispose();
                        }
                        if (isupdate)
                        {
                            ViewState["isvalidexist"] = "yes";
                            Session["msg"] = "Validation Remarks for " + lblpname.Text + " is Updated !!";
                            Server.Transfer("TPAClaimInbox.aspx");
                        }
                        else
                        {
                            // MessageLBL.Text = "Validation Remarks cannot be Updated...Please Check the data and try again !!";
                        }
                    }
                }
            }
            else
            {
                // MessageLBL.Text = "Please Enter Claims Validation Remarks !!";
            }
        }
        catch (HttpException ex)
        {
            lbladdr.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            lbladdr.Text = ex.ToString() + "There seems to be an Exception. Please inform the IT Team!!";
        }
        finally
        {

            if (isupdate)
            {
                ViewState["isvalidexist"] = "yes";
                Session["msg"] = "Validation Remarks for " + lblpname.Text + " is Updated !!";
                Server.Transfer("TPAClaimInbox.aspx");
            }
            else
            {
                // MessageLBL.Text = "Validation Remarks cannot be Updated...Please Check the data and try again !!";
            }
        }

    }

    protected void LbDownloadAll_OnClick(object sender, EventArgs e)
    {
        objClaimsBAL = new ClaimsBAL();
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            string[] fPath = new string[20];
            FileInfo filetotal, tempfile;
            string fext = "";
            bool flagcreate = false;
            bool isopen = true;
            string fixedpath = fBAL.getUploadPath("CLAIMS"); //added by Karthick on 15-12-2014 - file upload download
            refno = Convert.ToString(Request.QueryString["refno"]);

            string pdfFilePath = fixedpath + refno + "_" + lblpname.Text.Trim() + "_" + ConfirmPronameLB.Text.Trim() + ".pdf";
            string zipFilePath = fixedpath + refno + "_" + lblpname.Text.Trim() + "_" + ConfirmPronameLB.Text.Trim() + ".zip";

            //string sql = "SELECT FILE1,FILE2,FILE3,FILE4,FILE5,FILE6,FILE7,FILE8,FILE9,FILE10,FILE11,FILE12,FILE13,FILE14,FILE15,FILE16,FILE17,FILE18,FILE19,FILE20 FROM CLAIMSBROWSER WHERE REFNO='" + refno + "'";

            //OracleDataAdapter oda = new OracleDataAdapter(sql, con);
            //DataTable dt = new DataTable();
            //oda.Fill(dt);

            dt = objClaimsBAL.GetAllClaimsBrowserFile(refno);
            for (int i = 0; i < 20; i++)
            {
                if (dt.Rows[0].ItemArray.GetValue(i) != DBNull.Value)
                {
                    if (Convert.ToString(dt.Rows[0].ItemArray.GetValue(i)).Length > 4)
                    {
                        fPath[i] = fixedpath + Convert.ToString(dt.Rows[0].ItemArray.GetValue(i));

                        //If file doesn't exists... Check filename contains '&' then replace with '_'
                        if (!File.Exists(fPath[i]))
                        {
                            fPath[i] = objUnZipFile.ReplaceSpecialCharacters(fPath[i]);
                        }
                    }
                }
            }

            //Check for the newly uploaded files
            filetotal = new FileInfo(zipFilePath);
            if (filetotal.Exists)
            {
                for (int i = 0; i < 20; i++)
                {
                    if (fPath[i] != null)
                    {
                        tempfile = new FileInfo(fPath[i]);
                        if (tempfile.Exists)
                        {
                            if (tempfile.LastWriteTime > filetotal.LastWriteTime)
                            {
                                flagcreate = true;
                                break;
                            }
                        }
                    }
                }
            }
            else
            {
                flagcreate = true;
            }

            if (flagcreate)
            {
                try
                {
                    //Create consolidated pdf file
                    PdfDocument outputdoc = new PdfDocument();
                    XFont font = new XFont("Verdana", 24);
                    XRect rect = new XRect(100, 100, 400, 400);
                    PdfDocument inputdoc;
                    PdfOutline outline;
                    PdfPage docpage;
                    XGraphics gfx;
                    XImage image;

                    double ratio;
                    double w0;
                    double h0;
                    double w1;
                    double h1;

                    string fname;
                    bool flag = true;
                    bool fileexists = false;
                    int count = 0;

                    for (int i = 0; i < 5; i++)
                    {
                        if (fPath[i] != null)
                        {
                            if (File.Exists(fPath[i]))
                            {
                                fileexists = true;
                                break;
                            }
                        }
                    }

                    if (fileexists)
                    {
                        docpage = outputdoc.AddPage();
                        gfx = XGraphics.FromPdfPage(docpage);
                        gfx.DrawString("Discharge Summary and Reports", font, XBrushes.Blue, rect, XStringFormats.Center);
                        outline = outputdoc.Outlines.Add("Discharge Summary and Reports", docpage, true, PdfOutlineStyle.Bold, XColors.Blue);

                        w0 = docpage.Width - 10;
                        h0 = docpage.Height - 10;

                        for (int i = 0; i < 5; i++)
                        {
                            if (fPath[i] != null)
                            {
                                if (File.Exists(fPath[i]))
                                {
                                    filetotal = new FileInfo(fPath[i]);
                                    fname = (filetotal.FullName.Remove(0, fixedpath.Length + refno.Length));
                                    fext = filetotal.Extension.ToLower();
                                    if (fext == ".pdf")
                                    {
                                        inputdoc = PdfReader.Open(fPath[i], PdfDocumentOpenMode.Import);

                                        count = inputdoc.PageCount;
                                        for (int idx = 0; idx < count; idx++)
                                        {
                                            docpage = inputdoc.Pages[idx];

                                            if (flag)
                                            {
                                                docpage = outputdoc.AddPage(docpage);
                                                outline.Outlines.Add(fname, docpage, true);

                                                flag = false;
                                            }
                                            else
                                            {
                                                outputdoc.AddPage(docpage);
                                            }
                                        }
                                        flag = true;
                                        inputdoc.Close();
                                    }
                                    else if (fext == ".jpg" || fext == ".jpeg" || fext == ".gif" || fext == ".png" || fext == ".tif" || fext == ".tiff" || fext == ".bmp")
                                    {
                                        docpage = outputdoc.AddPage();
                                        outline.Outlines.Add(fname, docpage, true);

                                        gfx = XGraphics.FromPdfPage(docpage);
                                        image = XImage.FromFile(fPath[i]);

                                        h1 = image.Height;
                                        w1 = image.Width;
                                        ratio = h1 / w1;

                                        if (w1 > w0)
                                        {
                                            w1 = w0;
                                            h1 = ratio * w0;
                                        }
                                        if (h1 > h0)
                                        {
                                            h1 = h0;
                                            w1 = 1 / ratio * h0;
                                        }

                                        gfx.DrawImage(image, 5, 5, w1, h1);

                                        image.Dispose();
                                    }
                                }
                            }
                        }
                    }


                    fileexists = false;
                    for (int i = 5; i < 10; i++)
                    {
                        if (fPath[i] != null)
                        {
                            if (File.Exists(fPath[i]))
                            {
                                fileexists = true;
                                break;
                            }
                        }
                    }

                    if (fileexists)
                    {
                        docpage = outputdoc.AddPage();
                        gfx = XGraphics.FromPdfPage(docpage);
                        gfx.DrawString("Investigation Reports", font, XBrushes.Blue, rect, XStringFormats.Center);
                        outline = outputdoc.Outlines.Add("Investigation Reports", docpage, true, PdfOutlineStyle.Bold, XColors.Blue);

                        w0 = docpage.Width - 10;
                        h0 = docpage.Height - 10;

                        for (int i = 5; i < 10; i++)
                        {
                            if (fPath[i] != null)
                            {
                                if (File.Exists(fPath[i]))
                                {
                                    filetotal = new FileInfo(fPath[i]);
                                    fname = (filetotal.FullName.Remove(0, fixedpath.Length + refno.Length));
                                    fext = filetotal.Extension.ToLower();
                                    if (fext == ".pdf")
                                    {
                                        inputdoc = PdfReader.Open(fPath[i], PdfDocumentOpenMode.Import);

                                        count = inputdoc.PageCount;
                                        for (int idx = 0; idx < count; idx++)
                                        {
                                            docpage = inputdoc.Pages[idx];

                                            if (flag)
                                            {
                                                docpage = outputdoc.AddPage(docpage);
                                                outline.Outlines.Add(fname, docpage, true);

                                                flag = false;
                                            }
                                            else
                                            {
                                                outputdoc.AddPage(docpage);
                                            }
                                        }
                                        flag = true;
                                        inputdoc.Close();
                                    }
                                    else if (fext == ".jpg" || fext == ".jpeg" || fext == ".gif" || fext == ".png" || fext == ".tif" || fext == ".tiff" || fext == ".bmp")
                                    {
                                        docpage = outputdoc.AddPage();
                                        outline.Outlines.Add(fname, docpage, true);

                                        gfx = XGraphics.FromPdfPage(docpage);
                                        image = XImage.FromFile(fPath[i]);

                                        h1 = image.Height;
                                        w1 = image.Width;
                                        ratio = h1 / w1;

                                        if (w1 > w0)
                                        {
                                            w1 = w0;
                                            h1 = ratio * w0;
                                        }
                                        if (h1 > h0)
                                        {
                                            h1 = h0;
                                            w1 = 1 / ratio * h0;
                                        }

                                        gfx.DrawImage(image, 5, 5, w1, h1);
                                        image.Dispose();
                                    }
                                }
                            }
                        }
                    }

                    fileexists = false;
                    for (int i = 10; i < 15; i++)
                    {
                        if (fPath[i] != null)
                        {
                            if (File.Exists(fPath[i]))
                            {
                                fileexists = true;
                                break;
                            }
                        }
                    }

                    if (fileexists)
                    {
                        docpage = outputdoc.AddPage();
                        gfx = XGraphics.FromPdfPage(docpage);
                        gfx.DrawString("Billing Information", font, XBrushes.Blue, rect, XStringFormats.Center);
                        outline = outputdoc.Outlines.Add("Billing Information", docpage, true, PdfOutlineStyle.Bold, XColors.Blue);

                        w0 = docpage.Width - 10;
                        h0 = docpage.Height - 10;

                        for (int i = 10; i < 15; i++)
                        {
                            if (fPath[i] != null)
                            {
                                if (File.Exists(fPath[i]))
                                {
                                    filetotal = new FileInfo(fPath[i]);
                                    fname = (filetotal.FullName.Remove(0, fixedpath.Length + refno.Length));
                                    fext = filetotal.Extension.ToLower();
                                    if (fext == ".pdf")
                                    {
                                        inputdoc = PdfReader.Open(fPath[i], PdfDocumentOpenMode.Import);

                                        count = inputdoc.PageCount;
                                        for (int idx = 0; idx < count; idx++)
                                        {
                                            docpage = inputdoc.Pages[idx];

                                            if (flag)
                                            {
                                                docpage = outputdoc.AddPage(docpage);
                                                outline.Outlines.Add(fname, docpage, true);

                                                flag = false;
                                            }
                                            else
                                            {
                                                outputdoc.AddPage(docpage);
                                            }
                                        }
                                        flag = true;
                                        inputdoc.Close();
                                    }
                                    else if (fext == ".jpg" || fext == ".jpeg" || fext == ".gif" || fext == ".png" || fext == ".tif" || fext == ".tiff" || fext == ".bmp")
                                    {
                                        docpage = outputdoc.AddPage();
                                        outline.Outlines.Add(fname, docpage, true);

                                        gfx = XGraphics.FromPdfPage(docpage);
                                        image = XImage.FromFile(fPath[i]);

                                        h1 = image.Height;
                                        w1 = image.Width;
                                        ratio = h1 / w1;

                                        if (w1 > w0)
                                        {
                                            w1 = w0;
                                            h1 = ratio * w0;
                                        }
                                        if (h1 > h0)
                                        {
                                            h1 = h0;
                                            w1 = 1 / ratio * h0;
                                        }

                                        gfx.DrawImage(image, 5, 5, w1, h1);
                                        image.Dispose();
                                    }
                                }
                            }
                        }
                    }

                    fileexists = false;
                    for (int i = 15; i < 20; i++)
                    {
                        if (fPath[i] != null)
                        {
                            if (File.Exists(fPath[i]))
                            {
                                fileexists = true;
                                break;
                            }
                        }
                    }

                    if (fileexists)
                    {
                        docpage = outputdoc.AddPage();
                        gfx = XGraphics.FromPdfPage(docpage);
                        gfx.DrawString("More Information", font, XBrushes.Blue, rect, XStringFormats.Center);
                        outline = outputdoc.Outlines.Add("More Information", docpage, true, PdfOutlineStyle.Bold, XColors.Blue);

                        w0 = docpage.Width - 10;
                        h0 = docpage.Height - 10;

                        for (int i = 15; i < 20; i++)
                        {
                            if (fPath[i] != null)
                            {
                                //if (File.Exists(fPath[i]))

                                if (File.Exists(fPath[i]))
                                {
                                    filetotal = new FileInfo(fPath[i]);
                                    fname = (filetotal.FullName.Remove(0, fixedpath.Length + refno.Length));
                                    fext = filetotal.Extension.ToLower();
                                    if (fext == ".pdf")
                                    {
                                        inputdoc = PdfReader.Open(fPath[i], PdfDocumentOpenMode.Import);

                                        count = inputdoc.PageCount;
                                        for (int idx = 0; idx < count; idx++)
                                        {
                                            docpage = inputdoc.Pages[idx];

                                            if (flag)
                                            {
                                                docpage = outputdoc.AddPage(docpage);
                                                outline.Outlines.Add(fname, docpage, true);

                                                flag = false;
                                            }
                                            else
                                            {
                                                outputdoc.AddPage(docpage);
                                            }
                                        }
                                        flag = true;
                                        inputdoc.Close();
                                    }
                                    else if (fext == ".jpg" || fext == ".jpeg" || fext == ".gif" || fext == ".png" || fext == ".tif" || fext == ".tiff" || fext == ".bmp")
                                    {
                                        docpage = outputdoc.AddPage();
                                        outline.Outlines.Add(fname, docpage, true);

                                        gfx = XGraphics.FromPdfPage(docpage);
                                        image = XImage.FromFile(fPath[i]);

                                        h1 = image.Height;
                                        w1 = image.Width;
                                        ratio = h1 / w1;

                                        if (w1 > w0)
                                        {
                                            w1 = w0;
                                            h1 = ratio * w0;
                                        }
                                        if (h1 > h0)
                                        {
                                            h1 = h0;
                                            w1 = 1 / ratio * h0;
                                        }

                                        gfx.DrawImage(image, 5, 5, w1, h1);
                                        image.Dispose();
                                    }
                                }
                            }
                        }
                    }

                    if (outputdoc.PageCount > 0)
                    {
                        outputdoc.Save(pdfFilePath);
                    }

                    outputdoc.Dispose();
                    //oda.Dispose();

                    if (File.Exists(pdfFilePath))
                    {
                        //Zipping consolidated pdf file
                        ZipOutputStream zipOut = new ZipOutputStream(File.Create(zipFilePath));
                        ZipEntry entry;
                        FileStream sReader;
                        byte[] buff;

                        filetotal = new FileInfo(pdfFilePath);

                        entry = new ZipEntry(filetotal.Name);
                        sReader = File.OpenRead(pdfFilePath);
                        buff = new byte[Convert.ToInt32(sReader.Length)];
                        sReader.Read(buff, 0, (int)sReader.Length);
                        entry.DateTime = filetotal.LastWriteTime;
                        entry.Size = sReader.Length;
                        sReader.Close();
                        zipOut.PutNextEntry(entry);
                        zipOut.Write(buff, 0, buff.Length);

                        zipOut.Finish();
                        zipOut.Close();

                        //Remove consolidated pdf file
                        // filetotal.Delete();
                    }
                }
                catch (Exception ex)
                {
                    isopen = false;
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Consolidated PDF file cannot be generated... Please download individual files !!');", true);
                }
            }

            if (isopen)
            {
                //Transmit consolidated zip file
                filetotal = new FileInfo(zipFilePath);
                if (filetotal.Exists)
                {
                    Response.Clear();
                    Response.AddHeader("Content-Disposition", "attachment; filename=" + filetotal.Name);
                    Response.AddHeader("Content-Length", filetotal.Length.ToString());
                    Response.ContentType = "application/octet-stream";
                    //  Response.ContentType = "application/pdf";
                    Response.TransmitFile(filetotal.FullName);
                    Response.End();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Uploaded file(s) doesn\\'t exist !!');", true);
                }
            }
        }
        catch (HttpException ex)
        {
            lbladdr.Text = ex.ToString() + "There seems to be an HttpException. Please inform the IT Team!!";
        }
        catch (Exception ex)
        {
            lbladdr.Text = ex.ToString() + "There seems to be an exception. Please Inform the IT Team !!";
        }
        finally
        {
            objClaimsBAL = null;
            if (dt != null)
            {
                dt.Dispose();
            }
        }

    }

    protected void BtnPrintClaims_OnClick(object sender, EventArgs e)
    {

    }

    #endregion

    #region PRIVATE METHOS

    public void display()
    {
        objClaimsBAL = new ClaimsBAL();
        objHelperBAL = new HelperBAL();
        TpaClaimInfoBO objTpaClaimInfoBO = null;

        DataTable dt = null;
        DataTable TPAhistoryDataTable = null;
        refno = Convert.ToString(Request.QueryString["refno"]);
        if (refno.Length < 5)
        {
            Session["msg"] = "In-Valid Ref id !!";
            Server.Transfer("TPAClaimInbox.aspx");
        }
        else
        {
            if ((refno.Contains("'")) || (refno.Contains("--")) || (refno.Contains(";")))
            {
                Session["msg"] = "In-Valid Ref id !!";
                Server.Transfer("TPAClaimInbox.aspx");
            }
            else
            {
                try
                {
                    dt = new DataTable();
                    TPAhistoryDataTable = new DataTable();
                    LBLrefid2.Text = refno.ToString();
                    HyperLinkRefId.NavigateUrl = "TPADetails.aspx?refno=" + refno + "";
                    LBLRefId.Text = refno.ToString();

                    string entitycode = Convert.ToString(Session["entitycode"]);
                    userid = Session["userid"].ToString();
                    string userrole = Convert.ToString(Session["userRole"]);
                    // string view = Helper.GetView(userid);

                    //con.Open();

                    //string hospQuery = "select * from commonview where tpacode='" + entitycode + "' and refno='" + refno + "'";

                    //OracleCommand cmd = new OracleCommand(hospQuery, con);
                    //OracleDataReader drpatientinfo = cmd.ExecuteReader();

                    dt = objClaimsBAL.GetCommonView(entitycode, refno);
                    if (dt.Rows.Count>0)
                    {
                        //Fill sattus
                        DataRow drpatientinfo = dt.Rows[0];
                        bool isProcessed = false;
                        //ListItem[] Tpastatus = Helper.GetTpastatus();
                        ListItem[] Tpastatus = objHelperBAL.GetTpastatus();
                        string statusString = drpatientinfo["CLAIMSTATUS"].ToString();
                        if ((statusString == "SUBMITTED") || (statusString == "INFO SUBMITTED") || (statusString == "PRE-VALIDATED") || (statusString == "WAIT FOR PAYER APPROVAL"))
                        {
                            if (userrole.ToLower().Contains("senior"))
                            {
                                foreach (ListItem item in Tpastatus)
                                {
                                    if ((item.Value.Equals("1")) || (item.Value.Equals("12")))
                                    {
                                        ddlstatus.Items.Add(item);
                                    }
                                }
                            }
                            else
                            {
                                foreach (ListItem item in Tpastatus)
                                {
                                    if ((item.Value.Equals("1")) || (item.Value.Equals("2")) || (item.Value.Equals("3")) || (item.Value.Equals("13")))
                                    {
                                        ddlstatus.Items.Add(item);
                                    }
                                    //else if (item.Value.Equals("13"))
                                    //{
                                    //    if ((entitycode.Contains("CGHS")) || (entitycode.Contains("CGHS")) || (entitycode.Contains("DEMOTPA")))
                                    //    {
                                    //        ddlstatus.Items.Add(item);
                                    //    }
                                    //}
                                }
                            }
                        }
                        else
                        {
                            isProcessed = true;
                        }
                        if (isProcessed)
                        {
                            ImageButton1.Visible = false;
                            ddlstatus.Visible = false;
                            LblStatus.Visible = true;
                            LblStatus.Text = statusString;
                        }
                        else
                        {
                            ddlstatus.Items.Insert(0, "Select Status");
                            if (statusString == "WAIT FOR PAYER APPROVAL")
                            {
                                txtaremarks.Value = "Validator Response: WAIT FOR PAYER APPROVAL and Remarks: " + drpatientinfo["CLAIM_REMARKS"].ToString();
                                llblappname.Text = drpatientinfo["CLAIMAPPROVER"].ToString();
                            }
                        }

                        //status Filled            

                        string hospcode = drpatientinfo["HOSPCODE"].ToString();
                        LBLIPNo.Text = drpatientinfo["IP_OPNO"].ToString();
                        lblpname.Text = drpatientinfo["pr_name"].ToString();
                        lblage.Text = drpatientinfo["pr_age"].ToString();
                        lblsex.Text = drpatientinfo["pr_sex"].ToString();
                        lblcorporate.Text = drpatientinfo["pr_corp"].ToString();
                        lblcid.Text = drpatientinfo["pr_corpid"].ToString();
                        lbltpa.Text = drpatientinfo["pr_tpa"].ToString();
                        lbltpaid.Text = drpatientinfo["pr_tpaid"].ToString();
                        lblpolno.Text = drpatientinfo["pr_polno"].ToString();
                        lblpoltype.Text = drpatientinfo["pr_poltype"].ToString();
                        lbladdr.Text = drpatientinfo["pr_add"].ToString();
                        lblmobile.Text = drpatientinfo["pr_mobile"].ToString();
                        lblmail.Text = drpatientinfo["pr_mailid"].ToString();
                        lblempname.Text = drpatientinfo["EMPLOYEENAME"].ToString();
                       // lblrelation.Text = drpatientinfo["RELATION"].ToString();
                        string[] Relation = drpatientinfo["RELATION"].ToString().Split('|');
                        if (Relation.Length == 2)
                        {
                            lblrelation.Text = Relation[1];
                        }
                        else
                        {
                            lblrelation.Text = drpatientinfo["RELATION"].ToString(); ;
                        }
                        lblpreqno.Text = drpatientinfo["REFNO"].ToString();


                        lblauthtime.Text = drpatientinfo["CLAIMPROTIME"].ToString();
                        LblPreAuth.Text = drpatientinfo["AUTHRIZATIONNO"].ToString();
                        string cghsdisp = drpatientinfo["DISP_CLINICS"].ToString();
                        lblSubtime.Text = drpatientinfo["CLAIMSUBTIME"].ToString();

                        if (drpatientinfo["CLAIMRESPSTATUS"].ToString() == "")
                        {
                        }
                        else
                        {
                            txtappinwords.Value = drpatientinfo["CLAIMAPPAMTINWORDS"].ToString();
                            txtappamount.Text = drpatientinfo["CLAIMAPPAMOUNT"].ToString();
                            llblappname.Text = drpatientinfo["CLAIMAPPROVER"].ToString();
                            LBLauthNo.Text = drpatientinfo["CLAIMNUM"].ToString();
                            txtothers.Value = drpatientinfo["CLAIM_OTHERS"].ToString();
                            txtaremarks.Value = drpatientinfo["CLAIM_REMARKS"].ToString();
                            txtrrent.Value = drpatientinfo["CLAIM_ROOMRENT"].ToString();
                            txtdfee.Value = drpatientinfo["CLAIM_CAPDOCFEE"].ToString();
                        }

                        //string tpaHistoryQuery = "select historyid,refno,HOSPCLAIMREQ,CLAIMRESPSTATUS  ,CLAIMSTATUS,CLAIMSUBTIME,CLAIMAPPAMOUNT from claimshistorytable  where refno='" + refno + "' ORDER BY historyid ASC ";
                        //DataSet TPAhistoryDataTable = new DataSet();
                        //OracleDataAdapter histAdaptor = new OracleDataAdapter(tpaHistoryQuery, con);
                        //histAdaptor.Fill(TPAhistoryDataTable);
                        TPAhistoryDataTable = objClaimsBAL.GetClaimHistoryData(refno);
                        HistoryGridView.DataSource = TPAhistoryDataTable;
                        HistoryGridView.DataBind();


                        //string claimsInfo = "select * from tpaclaimsinfo where refno='" + refno + "'";
                        //OracleCommand serviceCmd = new OracleCommand(claimsInfo, con);
                        //OracleDataReader serviceOdr = serviceCmd.ExecuteReader();
                        //serviceOdr.Read();

                        objTpaClaimInfoBO = new TpaClaimInfoBO();
                        objTpaClaimInfoBO = objClaimsBAL.GetTpaClaimDetails(refno);

                        ConfirmAddmDateLB.Text = objTpaClaimInfoBO.PH_DATE;
                        ConfirmCityLB.Text = objTpaClaimInfoBO.PH_CITY;
                        ConfirmDischargeDate.Text = objTpaClaimInfoBO.DISCHARGEDATE;
                        ConfirmEmailLB.Text = objTpaClaimInfoBO.PH_EMAIL;
                        ConfirmFODLB.Text = objTpaClaimInfoBO.FO_DATE;
                        ConfirmNotesLB.Text = objTpaClaimInfoBO.NOTES;
                        ConfirmOthDiagnoLB.Text = objTpaClaimInfoBO.OTHER_DIAGNOSIS;
                        ConfirmPrincipleDiagnoLB.Text = objTpaClaimInfoBO.PR_DIAGNOSIS;
                        ConfirmUHIDLB.Text = objTpaClaimInfoBO.UHID;
                        ConfirmPaidAmtLB.Text = Convert.ToString(objTpaClaimInfoBO.PR_PAIDAMOUNT);
                        ConfirmPH_AddLB.Text = objTpaClaimInfoBO.PH_ADD;
                        ConfirmPhNameLB.Text = objTpaClaimInfoBO.PH_NAME;
                        ConfirmPhoneLB.Text = objTpaClaimInfoBO.PH_PHONE;
                        ConfirmPatientStatusLB.Text = objTpaClaimInfoBO.PATIENTSTATUS;
                        ConfirmProcedureCodeLB.Text = objTpaClaimInfoBO.PROCEDURECODE;
                        ConfirmProcDescLB.Text = objTpaClaimInfoBO.PROCEDUREDESC;
                        ConfirmProviderNameLB.Text = objTpaClaimInfoBO.PROVIDER_REP;
                        ConfirmPhOrPtNameLB.Text = objTpaClaimInfoBO.POLICY_REP;
                        ConfirmProviderSignLB.Text =Convert.ToString(objTpaClaimInfoBO.PROVIDER_SIGN_DATE);
                        ConfirmHolderSignLB.Text =Convert.ToString(objTpaClaimInfoBO.PH_SIGN_DATE);

                        //string queryHosp = "select * from masterhospital where hospcode='" + hospcode + "'";
                        //OracleCommand HospCmd = new OracleCommand(queryHosp, con);
                        //OracleDataReader Hospdr = HospCmd.ExecuteReader();
                        //Hospdr.Read();

                        dt = objClaimsBAL.getmasterhospdetails(hospcode);
                        if (dt.Rows.Count>0)
                        {
                            DataRow Hospdr = dt.Rows[0];
                            ConfirmPronameLB.Text = Hospdr["HOSPNAME"].ToString();
                            ConfirmProPhoneLB.Text = Hospdr["PHONE1"].ToString();
                            ConfirmProPinLB.Text = Hospdr["AREACODE"].ToString();
                            ConfirmProUhidLB.Text = Hospdr["HOSPID"].ToString();
                            ConfirmProCityLB.Text = Hospdr["LOC"].ToString();
                            ConfirmProEmailLB.Text = Hospdr["EMAIL"].ToString();

                        }
                        if ((entitycode.Contains("CGHS")) || (entitycode.Contains("ECHS")))
                        {
                            //cghs disp/echs polyclinics display
                            if (Cache["AllCGHSData"] == null)
                            {
                                objHelperBAL.GetCGHSECHSData();
                            }
                            DataTable cghsdt = (DataTable)Cache["AllCGHSData"];
                            foreach (DataRow row in cghsdt.Rows)
                            {
                                if (row["CGHSCODE"].ToString().Equals(cghsdisp))
                                {
                                    Lblcghsdisp1.Text = row["ZONE"].ToString();
                                    break;
                                }
                            }

                            TDempId.Visible = false;
                            lblcid.Visible = false;
                            TDuhid.Visible = false;
                            PatientUHID.Visible = false;
                            TDuhid1.Visible = false;
                            ConfirmUHIDLB.Visible = false;

                            ViewState["isvalidexist"] = "no";
                            string hid = drpatientinfo["CLAIM_HIST_TABLE_SZ"].ToString();
                            ViewState["hid"] = hid;
                            aValidation.HRef = "~/CGHS/ClaimAudit.aspx?refno=" + refno + "&hid=" + hid;
                            
                            //string selectQuery = "select VID,TO_CHAR(VTIME,'dd-MON-yyyy HH:MI AM') VTIME,VREMARKS from CGHS_CLAIM_VALID where REFNO='" + refno + "' AND HID='" + hid + "'";
                            //cmd = new OracleCommand(selectQuery, con);
                            //drpatientinfo = cmd.ExecuteReader();

                            dt = objClaimsBAL.GetClaimTPACGHSCLAIMVALID(refno, hid);
                            if (dt.Rows.Count>0)
                            {
                                DataRow drpatientinfo1 = dt.Rows[0];
                                ViewState["isvalidexist"] = "yes";
                                if (drpatientinfo1["VTIME"].ToString().Length > 5)
                                {
                                    LblValidatorTime.Text = "Validated By " + drpatientinfo1["VID"].ToString() + " On Time: " + drpatientinfo1["VTIME"].ToString();
                                }
                                else
                                {
                                    ImageButton1.Visible = false;
                                    txtaremarks.Disabled = true;
                                    ddlstatus.Enabled = false;
                                }
                                if (drpatientinfo1["VREMARKS"].ToString().Length > 5)
                                {
                                    TxtValidation.Text = drpatientinfo1["VREMARKS"].ToString();
                                    BtnClaimRem.Visible = false;
                                    TxtValidation.ReadOnly = true;
                                }
                            }
                            else
                            {
                                ImageButton1.Visible = false;
                                txtaremarks.Disabled = true;
                                ddlstatus.Enabled = false;
                            }
                        }

                        //con.Close();

                        //cmd.Dispose();
                        //Hospdr.Dispose();
                        //HospCmd.Dispose();
                        //serviceCmd.Dispose();
                        //serviceOdr.Dispose();
                        //drpatientinfo.Dispose();
                        //histAdaptor.Dispose();

                        FillClaimsUploadGridView();
                    }
                    else
                    {
                        Session["msg"] = "In-Valid Ref id !!";
                        Server.Transfer("TPAClaimInbox.aspx");
                    }
                }
                catch (System.Exception ex)
                {
                    Response.Write(ex.Message);
                }
                finally
                {
                    //if (con.State != ConnectionState.Closed)
                    //{
                    //    con.Close();
                    //}
                    objClaimsBAL = null;
                    objTpaClaimInfoBO = null;
                    objHelperBAL = null;
                    if (dt!=null)
                    {
                        dt.Dispose();
                    }
                    if (TPAhistoryDataTable!=null)
                    {
                        TPAhistoryDataTable.Dispose();
                    }
                }
            }
        }
    }

    public void FillServiceGridView()
    {
        objHelperBAL = new HelperBAL();
        DataTable dt = null;
        try
        {
            refno = Convert.ToString(Request.QueryString["refno"]);
            string query_main = "SELECT * FROM SERVICELINEDESC where refno='" + refno + "'";
            //DataTable dt = Helper.GetDataTableGiveSql(query_main);
            dt = new DataTable();
            dt = objHelperBAL.GetDataTableGiveSql(query_main);
            ServiceLineInfoGridView.DataSource = dt;
            ServiceLineInfoGridView.DataBind();
        }
        catch (Exception ex)
        {

            throw ex;
        }
        finally
        {
            objHelperBAL = null;
            if (dt!=null)
            {
                dt.Dispose();
            }
        }
    }

    protected void FillClaimsUploadGridView()
    {
        objClaimsBAL = new ClaimsBAL();

        DataTable gridDt = null;
        DataTable getDT = null;
        try
        {
            gridDt = new DataTable();
            gridDt.Columns.Add("uploadedfiles");
            gridDt.Columns.Add("remarks");

            //string tpaQuery = "select * from claimsbrowser where refno='" + refno + "'";

            //con.Open();
           // OracleCommand Cmd = new OracleCommand(tpaQuery, con);
            //OracleDataReader Odr = Cmd.ExecuteReader();
            //Odr.Read();

            getDT = new DataTable();
            getDT = objClaimsBAL.GetClaimUplodedFile(refno);
            DataRow Odr = getDT.Rows[0];

            string[] FileUpload = new string[20];
            string[] remarksArr = new string[20];
            for (int i = 1; i <= 15; i++)
            {
                string buff = Odr[i].ToString();
                int last = buff.LastIndexOf(@"\");
                int length = buff.Length;
                FileUpload[i - 1] = buff.Substring(last + 1, (length - last) - 1);
            }
            for (int i = 36; i <= 40; i++)
            {
                string buff = Odr[i].ToString();
                int last = buff.LastIndexOf(@"\");
                int length = buff.Length;
                FileUpload[i - 21] = buff.Substring(last + 1, (length - last) - 1);
            }
            for (int i = 16; i <= 35; i++)
            {
                remarksArr[i - 16] = Odr[i].ToString();
            }

            LbDownloadAll.Visible = false;
            for (int i = 0; i < 5; i++)
            {
                if (!((FileUpload[i] == null) || (FileUpload[i] == "")))
                {
                    string[] tempArr =  { FileUpload[i], remarksArr[i] };
                    gridDt.LoadDataRow(tempArr, true);
                    LbDownloadAll.Visible = true;
                }
            }
            GridViewShowUploadedFiles1.DataSource = gridDt;
            GridViewShowUploadedFiles1.DataBind();
            gridDt.Clear();

            for (int i = 5; i < 10; i++)
            {
                if (!((FileUpload[i] == null) || (FileUpload[i] == "")))
                {
                    string[] tempArr =  { FileUpload[i], remarksArr[i] };
                    gridDt.LoadDataRow(tempArr, true);
                    LbDownloadAll.Visible = true;
                }
            }
            GridViewShowUploadedFiles2.DataSource = gridDt;
            GridViewShowUploadedFiles2.DataBind();
            gridDt.Clear();

            for (int i = 10; i < 15; i++)
            {
                if (!((FileUpload[i] == null) || (FileUpload[i] == "")))
                {
                    string[] tempArr =  { FileUpload[i], remarksArr[i] };
                    gridDt.LoadDataRow(tempArr, true);
                    LbDownloadAll.Visible = true;
                }
            }
            GridViewShowUploadedFiles3.DataSource = gridDt;
            GridViewShowUploadedFiles3.DataBind();
            gridDt.Clear();

            for (int i = 15; i < 20; i++)
            {
                if (!((FileUpload[i] == null) || (FileUpload[i] == "")))
                {
                    string[] tempArr =  { FileUpload[i], remarksArr[i] };
                    gridDt.LoadDataRow(tempArr, true);

                }
            }

            GridViewShowUploadedFiles4.DataSource = gridDt;
            GridViewShowUploadedFiles4.DataBind();

            //con.Close();
            //Cmd.Dispose();
            //Odr.Dispose();
        }
        catch (Exception ex)
        {

            throw ex;
        }
        finally
        {
            objClaimsBAL = null;
            if (gridDt!=null)
            {
                gridDt.Dispose();
            }
            if (getDT!=null)
            {
                getDT.Dispose();
            }
        }
        
    }

    protected void Download1_Click()
    {
        try
        {
            byte[] returnFile = fBAL.downloadFiles("CLAIMS", GridViewShowUploadedFiles1.SelectedRow.Cells[0].Text);   //added by Karthick on 15-12-2014 - file upload download
            if (returnFile != null)
            {
                string result = System.Text.Encoding.ASCII.GetString(returnFile);
                if (result.Equals("FileServerDown"))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The server is busy. Please download the file after sometime.');", true);
                }
                else
                {
                    Response.Clear();
                    Response.AddHeader("Content-Disposition", "attachment; filename=" + GridViewShowUploadedFiles1.SelectedRow.Cells[0].Text);
                    Response.AddHeader("Content-Length", returnFile.Length.ToString());
                    Response.ContentType = "application/octet-stream";
                    Response.BinaryWrite(returnFile);
                    Response.End();
                }
            }
            else
            {
                Response.Write("This file does not exist.");
            }
        }
        catch (Exception ex)
        {

            throw ex;
        }        
    }

    protected void Download2_Click()
    {
        try
        {
            byte[] returnFile = fBAL.downloadFiles("CLAIMS", GridViewShowUploadedFiles2.SelectedRow.Cells[0].Text);   //added by Karthick on 15-12-2014 - file upload download
            if (returnFile != null)
            {
                string result = System.Text.Encoding.ASCII.GetString(returnFile);
                if (result.Equals("FileServerDown"))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The server is busy. Please download the file after sometime.');", true);
                }
                else
                {
                    Response.Clear();
                    Response.AddHeader("Content-Disposition", "attachment; filename=" + GridViewShowUploadedFiles2.SelectedRow.Cells[0].Text);
                    Response.AddHeader("Content-Length", returnFile.Length.ToString());
                    Response.ContentType = "application/octet-stream";
                    Response.BinaryWrite(returnFile);
                    Response.End();
                }
            }
            else
            {
                Response.Write("This file does not exist.");
            }
        }
        catch (Exception ex)
        {

            throw ex;
        }
        
    }

    protected void Download3_Click()
    {
        try
        {
            byte[] returnFile = fBAL.downloadFiles("CLAIMS", GridViewShowUploadedFiles3.SelectedRow.Cells[0].Text);   //added by Karthick on 15-12-2014 - file upload download
            if (returnFile != null)
            {
                string result = System.Text.Encoding.ASCII.GetString(returnFile);
                if (result.Equals("FileServerDown"))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The server is busy. Please download the file after sometime.');", true);
                }
                else
                {
                    Response.Clear();
                    Response.AddHeader("Content-Disposition", "attachment; filename=" + GridViewShowUploadedFiles3.SelectedRow.Cells[0].Text);
                    Response.AddHeader("Content-Length", returnFile.Length.ToString());
                    Response.ContentType = "application/octet-stream";
                    Response.BinaryWrite(returnFile);
                    Response.End();
                }
            }
            else
            {
                Response.Write("This file does not exist.");
            }
        }
        catch (Exception ex)
        {

            throw ex;
        }
        
    }

    protected void Download4_Click()
    {
        try
        {
            byte[] returnFile = fBAL.downloadFiles("CLAIMS", GridViewShowUploadedFiles4.SelectedRow.Cells[0].Text);   //added by Karthick on 15-12-2014 - file upload download


            if (returnFile != null)
            {
                string result = System.Text.Encoding.ASCII.GetString(returnFile);
                if (result.Equals("FileServerDown"))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('The server is busy. Please download the file after sometime.');", true);
                }
                else
                {
                    Response.Clear();
                    Response.AddHeader("Content-Disposition", "attachment; filename=" + GridViewShowUploadedFiles4.SelectedRow.Cells[0].Text);
                    Response.AddHeader("Content-Length", returnFile.Length.ToString());
                    Response.ContentType = "application/octet-stream";
                    Response.BinaryWrite(returnFile);
                    Response.End();
                }
            }
            else
            {
                Response.Write("This file does not exist.");
            }
        }
        catch (Exception ex)
        {

            throw ex;
        }
    }

    protected void UpdateHistory()
    {
        objClaimsBAL = new ClaimsBAL();
        DataTable dt = null;
        ClaimHistoryTableBO objClaimHistoryTableBO = null;
        try
        {
            dt = new DataTable();
            refno = Request.QueryString["refno"];
            string userID = Session["userid"].ToString();
            int histsize = 0;
            //string hospdetailsQuery = "select CLAIM_HIST_TABLE_SZ from hospdetails where refno='" + refno + "'";
            //con.Open();
            //OracleCommand hospdetailsCmd = new OracleCommand(hospdetailsQuery, con);
            //OracleDataReader hospReader = hospdetailsCmd.ExecuteReader();
            //hospReader.Read();

            dt = objClaimsBAL.gethospdetails(refno);
            if (dt.Rows.Count>0)
            {
                DataRow hospReader = dt.Rows[0];
                histsize = Convert.ToInt32(hospReader["CLAIM_HIST_TABLE_SZ"]);
            }
            
           // string tpaSelectQry = "select * from tpadetails where  refno='" + refno + "'";
           // OracleCommand tpaCmd = new OracleCommand(tpaSelectQry, con);
           // OracleDataReader tpaOdr = tpaCmd.ExecuteReader();
           // tpaOdr.Read();

            dt = objClaimsBAL.GetTPADetails(refno);
            if (dt.Rows.Count>0)
            {
                DataRow tpaOdr = dt.Rows[0];
                //string claimHistoryupdate = "UPDATE claimshistorytable SET REFNO=?, CLAIMPROTIME=?, CLAIMAPPAMOUNT=?, CLAIMRESPSTATUS=?, CLAIMSTATUS=?, CLAIMNUM=?, CLAIMAPPAMTINWORDS=?, CLAIM_ROOMRENT=?, CLAIM_CAPDOCFEE=?, CLAIMAPPROVER=?, CLAIM_OTHERS=?, CLAIM_REMARKS=? WHERE HISTORYID=? and REFNO=?";
                //OracleCommand histCmd = new OracleCommand(claimHistoryupdate, con);

                objClaimHistoryTableBO = new ClaimHistoryTableBO();
                //histCmd.Parameters.Add("REFNO", refno);
                objClaimHistoryTableBO.REFNO = refno;
                //histCmd.Parameters.Add("HOSPCLAIMREQ", hospOdr["HOSPCLAIMREQ"].ToString());
                // histCmd.Parameters.Add("CLAIMSUBTIME", Convert.ToDateTime(hospOdr["CLAIMSUBTIME"]));
                //histCmd.Parameters.Add("CLAIMPROTIME", tpaOdr["CLAIMPROTIME"]);
                objClaimHistoryTableBO.CLAIMPROTIME = Convert.ToString(tpaOdr["CLAIMPROTIME"]);
                //histCmd.Parameters.Add("CLAIMAPPAMOUNT", Convert.ToDecimal(tpaOdr["CLAIMAPPAMOUNT"]));
                objClaimHistoryTableBO.CLAIMAPPAMOUNT = Convert.ToDouble(tpaOdr["CLAIMAPPAMOUNT"]);
                //histCmd.Parameters.Add("CLAIMRESPSTATUS", tpaOdr["CLAIMRESPSTATUS"].ToString());
                objClaimHistoryTableBO.CLAIMRESPSTATUS = tpaOdr["CLAIMRESPSTATUS"].ToString();
                //histCmd.Parameters.Add("CLAIMSTATUS", tpaOdr["CLAIMSTATUS"].ToString());
                objClaimHistoryTableBO.CLAIMSTATUS = tpaOdr["CLAIMSTATUS"].ToString();
                //histCmd.Parameters.Add("CLAIMNUM", tpaOdr["CLAIMNUM"].ToString());
                objClaimHistoryTableBO.CLAIMNUM = tpaOdr["CLAIMNUM"].ToString();
                //histCmd.Parameters.Add("CLAIMAPPAMTINWORDS", tpaOdr["CLAIMAPPAMTINWORDS"].ToString());
                objClaimHistoryTableBO.CLAIMAPPAMTINWORDS = tpaOdr["CLAIMAPPAMTINWORDS"].ToString();
                //histCmd.Parameters.Add("CLAIM_ROOMRENT", tpaOdr["CLAIM_ROOMRENT"].ToString());
                objClaimHistoryTableBO.CLAIM_ROOMRENT = tpaOdr["CLAIM_ROOMRENT"].ToString();
                //histCmd.Parameters.Add("CLAIM_CAPDOCFEE", tpaOdr["CLAIM_CAPDOCFEE"].ToString());
                objClaimHistoryTableBO.CLAIM_CAPDOCFEE = tpaOdr["CLAIM_CAPDOCFEE"].ToString();
                //histCmd.Parameters.Add("CLAIMAPPROVER", tpaOdr["CLAIMAPPROVER"].ToString());
                objClaimHistoryTableBO.CLAIMAPPROVER = tpaOdr["CLAIMAPPROVER"].ToString();
                //histCmd.Parameters.Add("CLAIM_OTHERS", tpaOdr["CLAIM_OTHERS"].ToString());
                objClaimHistoryTableBO.CLAIM_OTHERS = tpaOdr["CLAIM_OTHERS"].ToString();
                //histCmd.Parameters.Add("CLAIM_REMARKS", tpaOdr["CLAIM_REMARKS"].ToString());
                objClaimHistoryTableBO.CLAIM_REMARKS = tpaOdr["CLAIM_REMARKS"].ToString();
                //histCmd.Parameters.Add("HISTORYID", histsize);
                objClaimHistoryTableBO.HISTORYID = histsize.ToString();
                //histCmd.ExecuteNonQuery();

                //con.Close();
                //tpaCmd.Dispose();
                //tpaOdr.Dispose();
                //hospdetailsCmd.Dispose();
                //hospReader.Dispose();
                objClaimsBAL.UpdateTPAClaimHistory(objClaimHistoryTableBO, refno);
            }
       
        }
        
        finally
        {
            objClaimHistoryTableBO = null;
            objClaimsBAL = null;
            if (dt!=null)
            {
                dt.Dispose();
            }
        }
    }

    #endregion

}

   