/*'**************************************************************************************************
'   File Name			: ID_Prefix_SuffixMasterL.aspx
'   Author Name		    :   
'   Date of creation	: 
'   Summary				: ClaimProcessFees Master Details Page
'   Revision History
'   Date                Changed By              Summary
'--------------------------------------------------------------------------
'   [date changed]      [name]           		[summary of change made. You can place the 
'															Issue number if change is made against any
'															Issue else place a summary of change made.]
 *18/08/2011           Digesh Patel           Created
' **************************************************************************************************/
using System;
using System.Data;
//using System.Collections;
using System.Web;
using System.Web.UI;

public partial class Payer_ID_Prefix_SuffixMaster : System.Web.UI.Page
{
    #region PRIVATE FIELDS
    ID_Prefix_SuffixMasterBAL objID_Prefix_SuffixMasterBAL = new ID_Prefix_SuffixMasterBAL();
    ID_Prefix_SuffixMasterBO objID_Prefix_SuffixMasterBO = new ID_Prefix_SuffixMasterBO();
    #endregion

    #region PRIVATE METHODS
    public void display()
    {
       
        string entitycode = Convert.ToString(Session["entitycode"]);
        DataTable dt = null;
        DataRow dr = null;
        string STEnable = "";
        try
        {
           // objID_Prefix_SuffixMasterBAL = new ID_Prefix_SuffixMasterBAL();
            //dt = new DataTable();
            dt = objID_Prefix_SuffixMasterBAL.display(entitycode);
            if (dt.Rows.Count > 0)
            {
                dr = dt.Rows[0];
                TxtMemberIDPrefix.Text = Convert.ToString(dr["MEMBERIDPREFIX"]);
                TxtMemberIDSuffix.Text = Convert.ToString(dr["MEMBERIDSUFFIX"]);
                TxtPreAuthNoPrefix.Text = Convert.ToString(dr["PREAUTHAUTHNOPREFIX"]);
                TxtPreAuthNoSuffix.Text = Convert.ToString(dr["PREAUTHAUTHNOSUFFIX"]);
                TxtClaimAuthNoPrefix.Text = Convert.ToString(dr["CLAIMAUTHNOPREFIX"]);
                TxtClaimAuthNoSuffix.Text = Convert.ToString(dr["CLAIMAUTHNOSUFFIX"]);
                TxtReImburseAuthNoPrefix.Text = Convert.ToString(dr["REIMBURSEMENTAUTHNOPREFIX"]);
                TxtReImburseAuthNoSuffix.Text = Convert.ToString(dr["REIMBURSEMENTAUTHNOSUFFIX"]);
                TxtEntityCodePrefix.Text = Convert.ToString(dr["ENTITYCODEPREFIX"]);
                TxtEntityCodeSuffix.Text = Convert.ToString(dr["ENTITYCODESUFFIX"]);
            }
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. !!" + ex.ToString();
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }
    #endregion

    #region EVENT METHODS
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["userid"] == null)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "popup_window=window.open('../hConnect/LoginPPN.aspx','_top','menubar=1,scrollbars=1,resizable=1');", true);
            }
            else
            {
                if (!IsPostBack)
                {
                    TxtMemberIDPrefix.Attributes.Add("OnKeyPress", "javascript:return KeyValidate(event);");
                    TxtMemberIDSuffix.Attributes.Add("OnKeyPress", "javascript:return KeyValidate(event);");
                    TxtPreAuthNoPrefix.Attributes.Add("OnKeyPress", "javascript:return KeyValidate(event);");
                    TxtPreAuthNoSuffix.Attributes.Add("OnKeyPress", "javascript:return KeyValidate(event);");
                    TxtClaimAuthNoPrefix.Attributes.Add("OnKeyPress", "javascript:return KeyValidate(event);");
                    TxtClaimAuthNoSuffix.Attributes.Add("OnKeyPress", "javascript:return KeyValidate(event);");
                    TxtReImburseAuthNoPrefix.Attributes.Add("OnKeyPress", "javascript:return KeyValidate(event);");
                    TxtReImburseAuthNoSuffix.Attributes.Add("OnKeyPress", "javascript:return KeyValidate(event);");
                    TxtEntityCodePrefix.Attributes.Add("OnKeyPress", "javascript:return KeyValidate(event);");
                    TxtEntityCodeSuffix.Attributes.Add("OnKeyPress", "javascript:return KeyValidate(event);");
                    display();
                }
            }
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. !!" + ex.ToString();
        }
    }

    protected void BTNUpdate_Click(object sender, EventArgs e)
    {
        
        string entitycode = Convert.ToString(Session["entitycode"]);
        DataTable dt = null;
        Lblmsg.Text = "";
        string cachkey = "ID_Prefix_SuffixMaster_"+ entitycode;
        try
        {
            string MEMBERIDPrefix = TxtMemberIDPrefix.Text.Trim().ToUpper();
            string MEMBERIDSuffix = TxtMemberIDSuffix.Text.Trim().ToUpper();
            string PreAuthAuthNOPrefix = TxtPreAuthNoPrefix.Text.Trim().ToUpper();
            string PreAuthAuthNOSuffix = TxtPreAuthNoSuffix.Text.Trim().ToUpper();
            string ClaimAuthNOPrefix = TxtClaimAuthNoPrefix.Text.Trim().ToUpper();
            string ClaimAuthNOSuffix = TxtClaimAuthNoSuffix.Text.Trim().ToUpper();
            string ReImbursementAuthNOPrefix = TxtReImburseAuthNoPrefix.Text.Trim().ToUpper();
            string ReImbursementAuthNOSuffix = TxtReImburseAuthNoSuffix.Text.Trim().ToUpper();
            string entitycodeprefix = TxtEntityCodePrefix.Text.Trim().ToUpper();
            string entitycodesuffix = TxtEntityCodeSuffix.Text.Trim().ToUpper();


            objID_Prefix_SuffixMasterBO.MEMBERIDPrefix = MEMBERIDPrefix;
            objID_Prefix_SuffixMasterBO.MEMBERIDSuffix = MEMBERIDSuffix;
            objID_Prefix_SuffixMasterBO.PreAuthAuthNOPrefix = PreAuthAuthNOPrefix;
            objID_Prefix_SuffixMasterBO.PreAuthAuthNOSuffix = PreAuthAuthNOSuffix;
            objID_Prefix_SuffixMasterBO.ClaimAuthNOPrefix = ClaimAuthNOPrefix;
            objID_Prefix_SuffixMasterBO.ClaimAuthNOSuffix = ClaimAuthNOSuffix;
            objID_Prefix_SuffixMasterBO.ReImbursementAuthNOPrefix = ReImbursementAuthNOPrefix;
            objID_Prefix_SuffixMasterBO.ReImbursementAuthNOSuffix = ReImbursementAuthNOSuffix;
            objID_Prefix_SuffixMasterBO.ENTITYCODEPREFIX = entitycodeprefix ;
            objID_Prefix_SuffixMasterBO.ENTITYCODESUFFIX = entitycodesuffix;
       
            //Function call
            objID_Prefix_SuffixMasterBAL.insertIDPrefixSuffix(objID_Prefix_SuffixMasterBO, entitycode);
            //adding row
            dt = new DataTable();
            dt.Columns.Add("ENTITYCODE");
            dt.Columns.Add("MEMBERIDPREFIX");
            dt.Columns.Add("MEMBERIDSUFFIX");
            dt.Columns.Add("PREAUTHAUTHNOPREFIX");
            dt.Columns.Add("PREAUTHAUTHNOSUFFIX");
            dt.Columns.Add("CLAIMAUTHNOPREFIX");
            dt.Columns.Add("CLAIMAUTHNOSUFFIX");
            dt.Columns.Add("REIMBURSEMENTAUTHNOPREFIX");
            dt.Columns.Add("REIMBURSEMENTAUTHNOSUFFIX");
            dt.Columns.Add("ENTITYCODEPREFIX");
            dt.Columns.Add("ENTITYCODESUFFIX");
            dt.Rows.Add(entitycode, MEMBERIDPrefix, MEMBERIDSuffix, PreAuthAuthNOPrefix, PreAuthAuthNOSuffix, ClaimAuthNOPrefix, ClaimAuthNOSuffix, ReImbursementAuthNOPrefix, ReImbursementAuthNOSuffix,entitycodeprefix,entitycodesuffix);
            Cache.Insert(cachkey, dt, null, DateTime.MaxValue, TimeSpan.FromDays(1));
            Lblmsg.Text = "ID Prefix and Suffix has been Updated !!" ;
        }
        catch (HttpException ex)
        {
            Lblmsg.Text = "There seems to be problem in Network Connectivity. Please try again." + ex.ToString();
        }
        catch (Exception ex)
        {
            Lblmsg.Text = "There seems to be an Exception. !!" + ex.ToString();
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }
    #endregion

}