using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;

public partial class PPN_TPA_UI_SMS_MIS : System.Web.UI.Page
{
    #region PRIVATE VARIABLES
    int CacheExp = 5;
    NewEntityBAL objNewEntity = null;
    HelperBAL objHelperBAL = null;
    SMSEmailFooterMsgBAL objSMSEmailFooterMsgBAL = null;
    ZoneBAL objZoneBAL = null;
    HelperUI objHelperUI = null;
    #endregion

    #region EVENT FUNCTIONS

    protected void Page_Load(object sender, EventArgs e)
    {
        DataTable dt = null;

        try
        {
            if (Session["userid"] == null)
            {
                Response.Redirect("~/hConnect/LoginPPN.aspx");
            }
            else
            {
                
                string entitycode = Convert.ToString(Session["entitycode"]);
                if (!IsPostBack)
                {
                                               
                    string cachkey = "SMS_MIS" + Session.SessionID;
                    if (Cache[cachkey] != null)
                    {
                        Cache.Remove(cachkey);
                    }

                    ExcelImageBtn.Attributes.Add("OnClick", "javascript:return ValidateAppTypeSelORNot('btnexcel');");
                    getTPAZOne();
                    GenerateMIS();
                    
                }
                
            }
            
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
        
    }

    protected void BTNMIS_Click(object sender, EventArgs e)
    {
        try
        {
            GenerateMIS();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
    }
  
    protected void MisGridView_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        DataTable dt = null;
        string cachkey = "";
        try
        {
            cachkey = "SMS_MIS" + Session.SessionID;
            if (Cache[cachkey] == null)
            {
                GenerateMIS();
            }
            dt = (DataTable)Cache[cachkey];
            MisGridView.PageIndex = e.NewPageIndex;
            
            if (dt.Rows.Count > 0)
            {
                MisGridView.DataSource = dt;
                MisGridView.DataBind();
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    protected void ExcelImageBtn_Click(object sender, EventArgs e)
    {
        DataTable oDt = null;
        DataTable soDt = null;
        string entitytype = "";
        string cachkey = "";
        string strBody = "";
        try
        {
            cachkey = "SMS_MIS" + Session.SessionID;
            
            objHelperBAL = new HelperBAL();
            if (Cache[cachkey] == null)
            {
                GenerateMIS();
            }
            soDt = (DataTable)Cache[cachkey];
            oDt = soDt.Copy();
            oDt.Columns["REFNO"].ColumnName = "Ref Id";
            oDt.Columns["PAYER_ZONE"].ColumnName = "Payer Zone / Patient District";
            oDt.Columns["MobileNo"].ColumnName = "Mobile No";
            oDt.Columns["SMSMESSAGE"].ColumnName = "Message Content";
            oDt.Columns["createdby"].ColumnName = "SMS Sent By";
            oDt.Columns["createdOn"].ColumnName = "Date of SMS";
            oDt.Columns["SMS_Count"].ColumnName = "SMS Count";
            oDt.Columns["sms_response"].ColumnName = "SMS Response";
            oDt.Columns["LANGTYPE"].ColumnName = "Language Type";
            oDt.Columns.Remove("HOSPNAME");
            oDt.Columns.Remove("SMSStatus");
            
            strBody = objHelperBAL.DataTable2ExcelString(oDt);
            Response.AppendHeader("Content-Type", "application/vnd.ms-excel");
            Response.AppendHeader("Content-disposition", "attachment; filename=SMS_MISReport.xls");
            Response.Write(strBody);
            Response.End();
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
        finally
        {
            if (oDt != null) oDt.Dispose();
            if (soDt != null) soDt.Dispose();
        }
    }

    #endregion

    #region PRIVATE METHODS

    public void getTPAZOne()
    {
        string entitycode = string.Empty;
        
        DataTable zonedt = null;
        try
        {
            objZoneBAL = new ZoneBAL();
            entitycode = Convert.ToString(Session["entitycode"]);
            
            if (Cache["AffZone"] == null)
            {
                objZoneBAL.GetAffZone();
            }
            zonedt = (DataTable)Cache["AffZone"];
            bool flag = false;
            int i = 0;
            DDLtpaZone.Items.Insert(i, "Select Payer Zone");
            DDLtpaZone.Items[i].Value = "0";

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
                DDLtpaZone.Items.Insert(0, "Select Payer Zone");
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (zonedt != null) zonedt.Dispose();
        }
    }

    private string ValidateDates()
    {
        string msg = string.Empty;
        string calender1 = txtFromDate.Value.Trim();
        string calender2 = txtToDate.Value.Trim();
        objHelperUI = new HelperUI();
        if ((calender1.Length == 10) && (calender2.Length == 10) && (calender1.Contains("/")) && (calender2.Contains("/")))
        {
            if (objHelperUI.IsDate(calender1, calender2))
            {
                msg = "This is the report between " + calender1 + " and " + calender2 + "";
                return msg;
            }
            else
            {
                msg = " Please Select Valid Date Format !!";
            }
        }
        else
        {
            msg = " This is the default 15 days report !!";
            return msg;
        }
        return msg;
    }

    private void GenerateMIS()
    {
        
        DataTable gdt = null;
        string provider = "";
        string TPAZone = "";        
        string entitycode = "";
        string calender1 = "";
        string calender2 = "";
        string cachkey = "";
        try
        {
            objSMSEmailFooterMsgBAL = new SMSEmailFooterMsgBAL();
            gdt = new DataTable();
            entitycode = Convert.ToString(Session["entitycode"]);
           
            Lblmsg.Text = ValidateDates();
            calender1 = txtFromDate.Value.Trim();
            calender2 = txtToDate.Value.Trim();
            bool flage = false;
            
            if (DDLtpaZone.SelectedIndex > 0)
            {
                TPAZone = DDLtpaZone.Text.Trim();
            }
            

            gdt = objSMSEmailFooterMsgBAL.getSMSMIS(entitycode, provider, TPAZone, calender1, calender2);
            cachkey = "SMS_MIS" + Session.SessionID;
            Cache.Insert(cachkey, gdt, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));

            MisGridView.DataSource = gdt;
            MisGridView.DataBind();
            getRespons();
            if (gdt.Rows.Count < 1)
            {
                Lblmsg.Text = "There is no data to display !!"; ;
            }
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception.  !!" + ex.ToString();
        }
        finally
        {
            if (gdt != null) gdt.Dispose();
        }
    }

    private void getRespons()
    {
        try
        {
            DataTable dt = new DataTable();
            string entitycode = Convert.ToString(Session["entitycode"]);
            if (!string.IsNullOrEmpty(Request.QueryString["Response"]))
            {
                if (Request.QueryString["Response"].Equals("SMS"))
                {
                    dt = objSMSEmailFooterMsgBAL.getAllRefNo(entitycode);
                    if (dt.Rows.Count > 0)
                    {
                        foreach(DataRow dr in dt.Select())
                        {
                            objSMSEmailFooterMsgBAL.setSMSResponse(dr["Refno"].ToString(), entitycode);
                        }
    
                    }
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    #endregion
}
