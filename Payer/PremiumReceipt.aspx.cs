/*'**************************************************************************************************
'   File Name			: PremiumReceipt.aspx.cs
'   Author Name		    :   
'   Date of creation	: 
'   Summary				: PremiumReceipt Inbox
'   Revision History
'   Date                Changed By              Summary
'--------------------------------------------------------------------------
'   [date changed]      [name]           		[summary of change made. You can place the 
'															Issue number if change is made against any
'															Issue else place a summary of change made.]
 * 20/05/2011           Shilpa.V                The receipt is generated on basis of the transaction id.
 * 20/05/2011           SHYJITH.KV              Migrated to SqlServer
' ******************************************************************************************************/

using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Globalization;

public partial class Payer_PremiumReceipt : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    HelperBAL objHelpBAL = new HelperBAL();
    PolicyBAL objPolicyBAL = new PolicyBAL();
    #endregion
    
    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if ((Request.QueryString["memberid"] != null) && (Request.QueryString["TRANSACTIONID"] != null))
            {
                string memberid = Convert.ToString(Request.QueryString["memberid"]);
                string transId = Convert.ToString(Request.QueryString["TRANSACTIONID"]);

                if ((memberid.Length > 5) && (memberid.Length <= 50) && (transId.Length > 0) && (transId.Length <= 50))
                {
                    if (objHelpBAL.CheckBlackList(memberid))
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('Invalid Memeber id !!');", true);
                    }
                    if (objHelpBAL.CheckBlackList(transId))
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('Invalid Transaction id !!');", true);
                    }
                    else
                    {
                        DataTable reciptDT = null;

                        try
                        {
                            reciptDT = new DataTable();
                            reciptDT = objPolicyBAL.GetMemberPremiumReceipt(memberid, transId);
                            if (reciptDT.Rows.Count > 0)
                            {
                                DataRow membrow = reciptDT.Rows[0];

                                LblPayer.Text = Convert.ToString(Session["entityname"]);
                                LblMember.Text = membrow["MEMBERNAME"].ToString();
                                LblMember1.Text = membrow["MEMBERNAME"].ToString();
                                LblPolno.Text = membrow["POLICYNO"].ToString();

                                LblPolType.Text = membrow["POLICYNAME"].ToString();
                                Lblterm.Text = membrow["POLICY_SDATE"].ToString() + " To " + membrow["POLICY_CLOSEDATE"].ToString();
                                LblPremAmt.Text = membrow["POLICYPREMIUM"].ToString();
                                LblFrequency.Text = membrow["PREM_FREQUENCY"].ToString();

                                Lblpolicytype.Text = membrow["POLICYNAME"].ToString();
                                LblPaidAmt.Text = membrow["PREM_AMT"].ToString();
                                LblPremAmt1.Text = membrow["PREM_AMT"].ToString();
                                LblPaiddate.Text = membrow["PREM_DATE"].ToString();

                                LblPayMethod.Text = membrow["PAY_METHOD"].ToString();
                                LblChqno.Text = membrow["CHEQUENO"].ToString();
                                LblMicrno.Text = membrow["MICR"].ToString();
                                Lblbank.Text = membrow["ENTITYNAME"].ToString();

                                LblDuedate.Text = membrow["PREM_DUEDATE"].ToString();
                                int cnt = 0;
                                string frequency = membrow["PREM_FREQUENCY"].ToString();
                                if (frequency.Equals("One Time"))
                                {
                                    cnt = 0;
                                }
                                else if (frequency.Equals("Yearly"))
                                {
                                    cnt = 12;
                                }
                                else if (frequency.Equals("Half Yearly"))
                                {
                                    cnt = 6;
                                }
                                else if (frequency.Equals("Quarterly"))
                                {
                                    cnt = 3;
                                }
                                else if (frequency.Equals("Monthly"))
                                {
                                    cnt = 1;
                                }

                                CultureInfo culture = new CultureInfo("ru-RU");
                                DateTime edate = Convert.ToDateTime(membrow["PREM_DUEDATE"].ToString(), culture);
                                DateTime duedate;
                                duedate = edate.AddMonths(cnt);

                                LblPayTerm.Text = membrow["PREM_DUEDATE"].ToString() + " To " + duedate.ToString("dd/MM/yyyy");
                                string fromyaer = "";
                                string toyear = "";
                                int monthval = edate.Month;

                                if (monthval.Equals(1) || monthval.Equals(2) || monthval.Equals(3))
                                {
                                    fromyaer = Convert.ToDateTime(LblDuedate.Text.Trim(), culture).AddYears(-1).Year.ToString();
                                    toyear = Convert.ToDateTime(LblDuedate.Text.Trim(), culture).Year.ToString();
                                }
                                else
                                {
                                    fromyaer = Convert.ToDateTime(LblDuedate.Text.Trim(), culture).Year.ToString();
                                    toyear = Convert.ToDateTime(LblDuedate.Text.Trim(), culture).AddYears(1).Year.ToString();
                                }
                                Lblfinanceyear.Text = fromyaer + " To " + toyear;
                                string payerlogo = membrow["LOGO"].ToString();
                                if (payerlogo.Length > 3)
                                {
                                    string imageloc = "~/images_hcon\\" + payerlogo;
                                    if (File.Exists(Server.MapPath(imageloc)))
                                    {
                                        ImgPayer.Src = "~/images_hcon/" + payerlogo + "";
                                    }
                                    else
                                    {
                                        ImgPayer.Visible = false;
                                    }
                                }
                                else
                                {

                                    ImgPayer.Visible = false;
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('Reciept Cannot be loaded !!');", true);
                        }
                        finally
                        {
                            if (reciptDT != null) reciptDT.Dispose();
                        }

                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('Invalid Memeber id !!');", true);
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('Invalid Memeber id !!');", true);
            }
        }
        catch (HttpException ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "window.alert('There seems to be network problem !!');", true);
        }
        catch (Exception ex)
        {
            Lblfinanceyear.Text = ex.ToString();   
        }
    }
    #endregion
}
