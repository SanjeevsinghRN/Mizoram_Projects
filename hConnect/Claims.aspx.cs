using System;
using System.Data;
using System.Collections;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
public partial class hConnect_Claims : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    ZoneBAL objZoneBAL = null;
    ReImbursementClaimsBAL objReImbursementClaimsBAL = null;
    SMSEmailFooterMsgBAL objSMSEmailFooterMsgBAL = null;
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] == null)
        {
            Response.Redirect("SessionExpiredhCon.htm");
        }
        Lblmsg.Text = "";
        ObjectDataSource1.SelectMethod = "Select";
        ObjectDataSource1.TypeName = "ClaimReIbx";
        ClaimsGrid.DataSourceID = "ObjectDataSource1";

        if (!IsPostBack)
        {
            if (Session["msg"] != null)
            {
                Lblmsg.Text = Session["msg"].ToString();
                Session["msg"] = "";
            }

            string entitytype = Convert.ToString(Session["entitytype"]);
            string entitycode = Convert.ToString(Session["entitycode"]);
            if (entitytype == "HS")
            { // Retail User WorkFlow
                DDLtpaZone.Visible = false;
                BtnIP.Visible = false;
                BtnOP.Visible = false;
                BtnEditClaim.Text = "View/Edit Claim";
                ClaimsGrid.Columns[14].Visible = false;
                ViewState["Condition"] = " and DATETIME1>getdate()-100 ORDER BY DATEORDER1 DESC";
                // a_FindClaim.Visible = true;
            }
            else
            {   // Payer(TPA/Insurance/CGHS/PSU) WorkFlow
                ClaimsGrid.Columns[4].Visible = false;
                getTPAZOne();
                if (Session["tpaZone"].ToString().Length > 2)
                {
                    if (DDLtpaZone.Items.FindByText(Convert.ToString(Session["tpaZone"])) != null)
                    {
                        DDLtpaZone.Items.FindByText(Convert.ToString(Session["tpaZone"])).Selected = true;
                    }
                }
                BtnFollow.Visible = false;
                BtnNewClaimIP.Visible = false;
                BtnNewClaimOP.Visible = false;
                //   ClaimsGrid.Columns[4].Visible = false;
                BtnEditClaim.Text = "View/Process Claim";
                ViewState["Condition"] = "and TPARESPONSE is null and DATETIME1>getdate()-60 ORDER BY DATEORDER1 asc";
            }
            FillClaims();
        }
    }

    protected void DDLtpaZone_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (DDLtpaZone.SelectedIndex > 0)
        {
            string tpaZone = DDLtpaZone.SelectedItem.Text.Trim();
            Session.Add("tpaZone", tpaZone);
        }
        else
        {
            Session.Add("tpaZone", "");
        }
        FillClaims();
    }

    protected void Btnsearch_Click(object sender, EventArgs e)
    {
        DataTable dt = null;
        try
        {
            objReImbursementClaimsBAL = new ReImbursementClaimsBAL();

            string Searchkey = Textsearch.Text.Trim().ToUpper();
            string entitycode = Convert.ToString(Session["entitycode"]);
            string userid = Convert.ToString(Session["userid"]);
            string entitytype = Convert.ToString(Session["entitytype"]);

            //long result;
            string searchQry = "";
            if (Searchkey.Length > 2)
            {
                if (Searchkey.Contains("'"))
                {
                    Searchkey = Searchkey.Replace("'", "''");
                }

                if (entitytype == "HS")
                {
                    searchQry = " AND (UPPER(PR_NAME) LIKE '%'+?+'%' OR UPPER(PR_ADD) LIKE '%'+?+'%' OR UPPER(CLAIMSTATUS) LIKE '%'+?+'%' OR UPPER(USERID) LIKE '%'+?+'%' OR UPPER(PR_TPAID) LIKE '%'+?+'%' OR UPPER(HOSPNAME) LIKE '%'+?+'%' OR UPPER(REFNO) LIKE '%'+?+'%')";
                }
                else
                {
                    searchQry = " AND (UPPER(PR_NAME) LIKE '%'+?+'%' OR UPPER(PR_ADD) LIKE '%'+?+'%' OR UPPER(CLAIMSTATUS) LIKE '%'+?+'%' OR UPPER(PR_TPAID) LIKE '%'+?+'%' OR UPPER(HOSPNAME) LIKE '%'+?+'%' OR UPPER(REFNO) LIKE '%'+?+'%')";
                }
                dt = new DataTable();
                dt = objReImbursementClaimsBAL.FillClaimsReImbursement(entitytype, entitycode, userid, "", "", DDLtpaZone.Text.Trim(), searchQry, Searchkey);

                if (dt.Rows.Count < 1)
                {
                    Lblmsg.Text = "There is No Item to Show";
                }

                string cachkey = "ClaimReImb_" + Session.SessionID;
                Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));
            }
            else
            {
                Lblmsg.Text = "Please Enter Atleast 3 Characters to Start Search !!";
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    protected void CheckBox_Load(object sender, EventArgs e)
    {
        ((System.Web.UI.WebControls.CheckBox)sender).Attributes.Add("onclick", "validate_checkbox(this)");
    }

    protected void BtnNewClaimIP_Click(object sender, EventArgs e)
    {
        Server.Transfer("ClaimsReq.aspx?ctype=IP");
    }

    protected void BtnNewClaimOP_Click(object sender, EventArgs e)
    {
        Server.Transfer("ClaimsReq.aspx?ctype=OP");
    }

    protected void BtnEditClaim_Click(object sender, EventArgs e)
    {
        string refno = IfClaimsChecked();
        if (refno.Length > 3)
        {
            string entitytype = Convert.ToString(Session["entitytype"]);
            if (entitytype == "HS")
            {
                Server.Transfer("ClaimsReq.aspx?ctype=" + Convert.ToString(ViewState["claimtype"]) + "&refno=" + refno + "");
            }
            else
            {
                Server.Transfer("ClaimsReqPayer.aspx?refno=" + refno + "&ctype=" + Convert.ToString(ViewState["claimtype"]));
            }

        }
        else
        {
            Lblmsg.Text = "Please Select a Claim !!";
        }
    }

    protected void BtnCancel_Click(object sender, EventArgs e)
    {

    }

    protected void BtnProcessed_Click(object sender, EventArgs e)
    {
        ViewState["Condition"] = " AND TPARESPONSE IS NOT NULL ORDER BY DATEORDER2 DESC ";
        FillClaims();
    }

    protected void BtnUnProcessed_Click(object sender, EventArgs e)
    {
        ViewState["Condition"] = " AND TPARESPONSE IS NULL ORDER BY DATEORDER1 ASC ";
        FillClaims();
    }

    protected void BtnIP_Click(object sender, EventArgs e)
    {
        ViewState["Condition"] = " AND CLAIMTYPE='IP' ORDER BY DATEORDER1 ASC ";
        FillClaims();
    }

    protected void BtnOP_Click(object sender, EventArgs e)
    {
        ViewState["Condition"] = " AND CLAIMTYPE='OP' ORDER BY DATEORDER1 ASC ";
        FillClaims();
    }

    protected void BtnClaimCredit_Click(object sender, EventArgs e)
    {

    }

    protected void ClaimsGrid_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        string cachkey = "ClaimReImb_" + Session.SessionID;
        if (Cache[cachkey] == null)
        {
            FillClaims();
        }
        DataTable dt = (DataTable)Cache[cachkey];
        ClaimsGrid.PageIndex = e.NewPageIndex;

    }

    protected void BtnFollow_Click(object sender, EventArgs e)
    {
        string refno = IfClaimsChecked();
        string entitytype = Convert.ToString(Session["entitytype"]);
        if (entitytype == "HS")
        {
            Server.Transfer("ClaimsReq.aspx?ctype=" + Convert.ToString(ViewState["claimtype"]) + "&refno=" + refno + "&follow=y" + "");
        }
    }

    protected void BtnCancelYes_Click(object sender, EventArgs e)
    {
        objReImbursementClaimsBAL = new ReImbursementClaimsBAL();
        objSMSEmailFooterMsgBAL = new SMSEmailFooterMsgBAL();
        string refno = IfClaimsChecked();
        if (refno.Length > 1)
        {
            ModalPopupExtender2.Hide();
            bool isupdate = false;
            string canrem = TxtCancelremarks.Text.Trim();
            if (canrem.Contains("'"))
            {
                canrem = canrem.Replace("'", "");
            }
            if (canrem.Length > 500)
            {
                canrem = canrem.Substring(0, 500);
            }
            string entitytype = Convert.ToString(Session["entitytype"]);
            string userid = Convert.ToString(Session["userid"]);

            //string UpdateQuery = "";

            try
            {
                objReImbursementClaimsBAL.ClaimReimburseCancel(refno, entitytype, canrem, userid);
                isupdate = true;

                Lblmsg.Text = "Claim For " + Convert.ToString(ViewState["cutomername"]) + " has been Canceled";
                FillClaims();
                if (isupdate)
                {
                    if (entitytype != "HS")
                    {
                        string tomobile = Convert.ToString(ViewState["mobile"]);
                        string msg = "Claims For " + Convert.ToString(ViewState["cutomername"]) + " is Canceled";
                        if (tomobile.Length > 9)
                        {
                            if (canrem.Length > 5)
                            {
                                msg = msg + " due to " + canrem + ".";
                            }
                            string smssender = "eClaims";
                            objSMSEmailFooterMsgBAL.SMSGen(tomobile, msg, smssender);
                        }
                    }
                }
            }
            finally
            {
            }
        }
        else
        {
            Lblmsg.Text = "Please Select a Claim !!";
        }
    }
    #endregion

    #region PRIVATE METHODS
    public void getTPAZOne()
    {
        objZoneBAL = new ZoneBAL();
        string entitycode = Convert.ToString(Session["entitycode"]);
        if (Cache["AffZone"] == null)
        {
            objZoneBAL.GetAffZone();
        }
        DataTable zonedt = (DataTable)Cache["AffZone"];
        bool flag = false;
        int i = 0;
        if (entitycode.Contains("CGHS"))
        {
            DDLtpaZone.Items.Insert(i, "Select CGHS Dispensary");
            DDLtpaZone.Items[i].Value = "0";
        }
        else if (entitycode.Contains("ECHS"))
        {
            DDLtpaZone.Items.Insert(i, "Select ECHS Polyclinics");
            DDLtpaZone.Items[i].Value = "0";
        }
        else
        {
            DDLtpaZone.Items.Insert(i, "Select TPA Zone");
            DDLtpaZone.Items[i].Value = "0";
        }

        foreach (DataRow row in zonedt.Rows)
        {
            if (row["PAYERCODE"].ToString().Equals(entitycode))
            {
                flag = true;
                string[] Zonename = row["ZONENAME"].ToString().Split('|');
                for (i = 0; i < Zonename.Length; i++)
                {
                    DDLtpaZone.Items.Insert(i + 1, Zonename[i]);
                    DDLtpaZone.Items[i + 1].Value = Zonename[i];
                }
                break;
            }
        }

        if (!flag)
        {
            if (Application["TPAZONE"] == null)
            {
                Application["TPAZONE"] = objZoneBAL.GetTPAZone();
            }
            zonedt = (DataTable)Application["TPAZONE"];
            DDLtpaZone.DataSource = zonedt;
            DDLtpaZone.DataTextField = Convert.ToString(zonedt.Columns[0]);
            DDLtpaZone.DataBind();
            DDLtpaZone.Items.Insert(0, "Select TPA Zone");
        }
    }

    private void FillClaims()
    {
        DataTable dt = new DataTable();
        string searchQry = "";
        string searchValue = "";
        try
        {
            objReImbursementClaimsBAL = new ReImbursementClaimsBAL();

            string entitycode = Convert.ToString(Session["entitycode"]);
            string entitytype = Convert.ToString(Session["entitytype"]);
            string userid = Convert.ToString(Session["userid"]);

            string msg = "";
            string tpaZone = DDLtpaZone.Text.Trim();
            string Condition = string.Empty;
            string sess_tpaZone = Convert.ToString(Session["tpaZone"]).Trim();

            if (entitytype == "HS")
            {
                Condition = Convert.ToString(ViewState["Condition"]);
                msg = "There is No Item to Show !!";
            }
            else
            {
                if (sess_tpaZone.Equals(DDLtpaZone.SelectedItem.Text.Trim()))
                {
                    Condition = Convert.ToString(ViewState["Condition"]);
                }
                else
                {
                    Condition = Convert.ToString(ViewState["Condition"]);
                }
                msg = "There is No Item to Show !!";
            }
            
            dt = objReImbursementClaimsBAL.FillClaimsReImbursement(entitytype, entitycode, userid, Condition, sess_tpaZone, tpaZone, searchQry, searchValue);
            string cachkey = "ClaimReImb_" + Session.SessionID;
            Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(5));

            if (dt.Rows.Count < 1)
            {
                Lblmsg.Text = msg;
            }
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    private string IfClaimsChecked()
    {
        string Claimid = "";
        bool isChecked = false;
        GridViewRow row = null;
        for (int i = 0; i < ClaimsGrid.Rows.Count; i++)
        {
            row = ClaimsGrid.Rows[i];
            isChecked = ((System.Web.UI.WebControls.CheckBox)row.FindControl("chkSelect")).Checked;
            if (isChecked)
            {
                Claimid = row.Cells[1].Text;
                ViewState["cutomername"] = row.Cells[2].Text.Trim();
                ViewState["mobile"] = ClaimsGrid.DataKeys[i].Value.ToString();
                ViewState["claimtype"] = row.Cells[7].Text.Trim();
                break;
            }
        }
        return Claimid;
    }


    #endregion
}
