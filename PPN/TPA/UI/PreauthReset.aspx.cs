/*'**************************************************************************************************
'   File Name			: TaxPayeeAccounts.aspx.cs
'   Author Name		    : Raj Kumar Sharma  
'   Date of creation	: 19/02/2013  
'   Summary				: Tax Payee Accounts Page
'   Revision History    : 1
'   Date                Changed By              Summary
'--------------------------------------------------------------------------
' [date changed]        [name]           		[summary of change made. You can place the 
'												 Issue number if change is made against any
'												 Issue else place a summary of change made.]
 * 19/02/2013            Raj Kumar Sharma        Page design and technical design and develop  
 * ' **************************************************************************************************/


using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;

public partial class PPN_TPA_UI_PreauthReset : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    PreauthResetBAL objPreauthResetBAL = null;
    #endregion

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            Lblmsg.Text = "";
            
            
            if (Session["userid"] == null)
            {
                Response.Redirect("~/hConnect/LoginPPN.aspx");
            }
            else
            {
                if (!IsPostBack)
                {
                     BtnSubmit.Visible = false;
                     GridPreauthReset.Visible = false;
                     txtRemarks.Visible = false;
                     lblrmarks.Visible = false;
                     divAudit.Visible = false;
                    //string entitycode = Convert.ToString(Session["entitycode"]);
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again. " + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. " + ex.ToString();
        }

    }

    protected void Btnsearch_Click(object sender, EventArgs e)
    {
        DataTable dt = null;
        try
        {
            string refno = string.Empty;
            txtRemarks.Text = "";
            refno = Convert.ToString(Textsearch.Text);
            divAudit.Visible = false;
            gvAuditrail.Visible = false;
            if (refno.Length > 2)
            {
                string entitycode = Convert.ToString(Session["entitycode"]);
                objPreauthResetBAL = new PreauthResetBAL();

                dt = objPreauthResetBAL.getPreauth(refno.Trim(), entitycode);
                if (dt.Rows.Count > 0)
                {
                    GridPreauthReset.DataSource = dt;
                    GridPreauthReset.DataBind();
                    gvAuditrail.Visible = false;
                    BtnAuditTrail.Visible = true;
                    divAudit.Visible = true;
                    
                    if (Convert.ToString(dt.Rows[0]["PREAUTHSTATUS"]) == "RECONSIDER" || Convert.ToString(dt.Rows[0]["PREAUTHSTATUS"]) == "INFO SUBMITTED" || Convert.ToString(dt.Rows[0]["PREAUTHSTATUS"]) == "SUBMITTED" || Convert.ToString(dt.Rows[0]["PREAUTHSTATUS"]) == "ENHANCE" || Convert.ToString(dt.Rows[0]["PREAUTHSTATUS"]) == "EMERGENCY" || Convert.ToString(dt.Rows[0]["PREAUTHSTATUS"]) == "CANCELLED-CMO" || Convert.ToString(dt.Rows[0]["PREAUTHSTATUS"]) == "CANCELLED-CLAIMS HEAD")
                    {
                        GridPreauthReset.Visible = true;
                        BtnSubmit.Visible = false;
                        txtRemarks.Visible = false;
                        lblrmarks.Visible = false;
                    }
                    else
                    {
                        GridPreauthReset.Visible = true;
                        BtnSubmit.Visible = true;
                        txtRemarks.Visible = true;
                        lblrmarks.Visible = true;
                    }
                }
                else
                {
                    GridPreauthReset.Visible = false;
                    BtnSubmit.Visible = false;
                    txtRemarks.Visible = false;
                    lblrmarks.Visible = false;
                    Lblmsg.Text = "Record not found.";
                    gvAuditrail.Visible = false;
                    BtnAuditTrail.Visible = false;
                }
            }
            else
            {
                Lblmsg.Text = "Please enter valid Ref. No.";
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again. " + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. " + ex.ToString();
        }
    }

    protected void BtnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            if (txtRemarks.Text.Length > 3) 
            {
                if (txtRemarks.Text.Length < 201)
                {
                    int count = 0;
                    objPreauthResetBAL = new PreauthResetBAL();
                    string entitycode = Convert.ToString(Session["entitycode"]);
                    string refno = GridPreauthReset.Rows[0].Cells[0].Text.Replace("&nbsp;", "");
                    string preauthStatus = GridPreauthReset.Rows[0].Cells[5].Text.Replace("&nbsp;", "");
                    string hid = GridPreauthReset.DataKeys[0].Value.ToString().Replace("&nbsp;", "");

                    count = objPreauthResetBAL.ResetPreauthData(refno, entitycode, preauthStatus, hid, txtRemarks.Text.ToString(), Convert.ToString(Session["userid"]));
                    if (count > 0)
                    {
                        Lblmsg.Text = "Preauth has been reset for Ref. No " + refno + " .";
                        GridPreauthReset.Visible = false;
                        BtnSubmit.Visible = false;
                        txtRemarks.Visible = false;
                        lblrmarks.Visible = false;

                    }
                    else
                    {
                        GridPreauthReset.Visible = false;
                        BtnSubmit.Visible = false;
                        txtRemarks.Visible = false;
                        lblrmarks.Visible = false;

                        Lblmsg.Text = "Preauth Reset has failed for Ref. No " + refno + " .";
                    }
                    gvAuditrail.Visible = false;
                    BtnAuditTrail.Visible = false;
                    txtRemarks.Text = "";
                    MessageLBL.Text = "";
                    divAudit.Visible = false;
                    gvAuditrail.Visible = false;
                }
                else
                {
                    MessageLBL.Text = "Remark limit between 1 and 200 chars only.";

                }
            }
            else
            {
                MessageLBL.Text = "Please enter remarks.";
            }

        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be problem in Network Connectivity. Please try again. " + ex.ToString();
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be an Exception. " + ex.ToString();
        }
    }

    protected void BtnAuditTrail_Click(object sender, EventArgs e)
    {
        try
        {
            
                int count = 0;
                DataTable dt = new DataTable();
                objPreauthResetBAL = new PreauthResetBAL();
                if (GridPreauthReset.Rows.Count >0)
                {
                    string entitycode = Convert.ToString(Session["entitycode"]);
                    string refno = GridPreauthReset.Rows[0].Cells[0].Text.Replace("&nbsp;", "");
                   
                    dt = objPreauthResetBAL.getAuditrail(refno, entitycode);

                    if (dt.Rows.Count > 0)
                    {
                        gvAuditrail.Visible = true;
                        gvAuditrail.DataSource = dt;
                        gvAuditrail.DataBind();

                    }
                    else
                    {

                        Lblmsg.Text = "There is no record.";
                    }  
                }
                else
                {
                    Lblmsg.Text = "There is no record to show for audit trail.";
                }

                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "setTimeout('onUpdated()',100);", true);


        }
        catch (HttpException ex)
        {
            MessageLBL.Text = "There seems to be problem in Network Connectivity. Please try again. " + ex.ToString();
        }
        catch (Exception ex)
        {
            MessageLBL.Text = "There seems to be an Exception. " + ex.ToString();
        }
    }
 
    
    
}
