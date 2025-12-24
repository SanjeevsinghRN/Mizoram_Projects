using System;
using System.Data;
using System.Web;
using System.Net;
using Yashaswini;

/// <summary>
/// Summary description for SMSEmailFooterMsgBAL
/// </summary>
public class SMSEmailFooterMsgBAL
{
    #region PRIVATE FIELDS
    SMSEmailFooterMsgDAL ObjSmsDAL = new SMSEmailFooterMsgDAL();
    #endregion

    #region CONSTRUCTOR
    public SMSEmailFooterMsgBAL()
	{
		//
		// TODO: Add constructor logic here
		//
    }
    #endregion

    #region PUBLIC METHODS
    public void InsertFooterMessage(string HidOperation, string StrHidEntity, string StrSms, string StrEmail, string UserId)
    {
        try
        {
            ObjSmsDAL.InsertFooterMessage(HidOperation, StrHidEntity, StrSms, StrEmail, UserId);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public void CreateEntitySMSMessageCache(string entityCode)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjSmsDAL.CreateEntitySMSMessageCache(entityCode);
            if (dt.Rows.Count < 1)
            {
                DataRow dr = dt.NewRow();
                dr["SMSFOOTER"] = "NA";
                dr["EMAILFOOTER"] = "NA";
                dt.Rows.Add(dr);
            }
            string cacheKey = "EntitySMSMsg_" + entityCode;
            HttpRuntime.Cache.Insert(cacheKey, dt, null, DateTime.Now.AddDays(1), TimeSpan.Zero);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            if (dt != null) dt.Dispose();
        }
    }

    public DataTable GetFooterMessage(string user,string EntityCode)
    {
        DataTable dt = null;
        try
        {
           dt = new DataTable();
           dt= ObjSmsDAL.GetFooterMessage(user, EntityCode);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public void SMSGen(string mobileno, string smsmessage, string smssender)
    {
        int mobileno_length = mobileno.Length;
        try
        {

           
            string tomobile = "91" + mobileno.Substring(mobileno_length - 10, 10);

            UriBuilder urlBuilder = new UriBuilder();

            string entitycode = Convert.ToString(HttpContext.Current.Session["entitycode"]);
            string cacheKey = "EntitySMSMsg_" + entitycode;
            if (HttpRuntime.Cache[cacheKey] == null)
            {
                this.CreateEntitySMSMessageCache(entitycode);
            }
            DataTable dt = (DataTable)HttpRuntime.Cache[cacheKey];
            if (Convert.ToString(dt.Rows[0].ItemArray.GetValue(0)).Length > 2)
            {
                int index = smsmessage.IndexOf("\nPOWERED BY ");
                if (index > 0)
                {
                    string hspower = smsmessage.Substring(index);
                    smsmessage = smsmessage.Substring(0, index) + "\n" + Convert.ToString(dt.Rows[0].ItemArray.GetValue(0)) + hspower;
                }
            }

            urlBuilder.Host = "209.160.65.73";
            urlBuilder.Port = 80;
            string user = "hsprint";
            string password = "hsp567";
            string PhoneNumber = tomobile;
            string Text = smsmessage;
            string Sender = "";

            string cdmacode = tomobile.Substring(0, 4);

            if (smssender.Trim().Length < 3)
            {
                Sender = "HSprint";
            }
            else
            {
                Sender = smssender.Trim();
            }

            urlBuilder.Query = string.Format("user=" + user + "&password=" + password + "&PhoneNumber=" + PhoneNumber + "&Text=" + Text + "&Sender=" + Sender);

            HttpWebRequest httpReq = (HttpWebRequest)WebRequest.Create(new Uri(urlBuilder.ToString(), false));
            HttpWebResponse httpResponse = (HttpWebResponse)(httpReq.GetResponse());
            
        }
        catch (Exception ex)
        {
            throw ex;
        }

    }
    public string InsertSMSAuditTrail(string entitycode, string userid, string mobileno, string smsmessage, string refno, string tpa_status, string tran_Type, string enableStatus, string msgLang)
    {
        int mobileno_length = mobileno.Length;
        string response = string.Empty;
        string stauts = "unsend";
        string seqNo = string.Empty;
        try
        {
            seqNo = ObjSmsDAL.InsertSMSAuditTrail(entitycode, refno, mobileno, smsmessage, stauts, userid, tpa_status, tran_Type, response, enableStatus, msgLang);
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return seqNo;
    }

    public void SMSGen(string entitycode, string userid, string mobileno, string smsmessage, string refno, string tpa_status, string tran_Type, string enableStatus, out string stauts)
    {
        int mobileno_length = mobileno.Length;
        string response = string.Empty;
        try
        {
           // string tomobile = "91" + mobileno.Substring(mobileno_length - 10, 10);

            //string smsmessage1 =
                //                       "The CM Insurance Scheme wish to inform you that "+
                //                       "\namount of Rs:40000 Approved to RAVICHANDRAN with "+
                //                       "\nRef I.D. 2H_195961049512  and Smart Card no "+
                //                       "\n0133080540610030070614 at Govt Mohan Kumaramangalam "+
                //                       "\nMedical Gastro,Salem TN. For Queries & Complaints please "+
                //                       "\ncontact 24 hrs toll free no:1800-425-3993";

                //refno = "2H_195961049512";
                //Commented by Nithya on 31/7/2014 - tamil sms
                //HealthSMSService.HealthSMSService objHealthSMSService = new HealthSMSService.HealthSMSService();
                //HealthSMSResponse.HealthSMSResponseService objHealthSMSResponseService = new HealthSMSResponse.HealthSMSResponseService();
            
                //Added by Nithya on 31/7/2014 - tamil sms
                HealthRegionalSMSService.HealthRegionalSMS objHealthSMSService = new HealthRegionalSMSService.HealthRegionalSMS();

                if (mobileno_length < 10 || mobileno_length > 10)
                {
                    stauts = "Mobile length should be 10 digits.";

                }
                else if (Convert.ToString(mobileno).Trim() == "9999999999")
                {
                    stauts="Invalid mobile no.";
                    
                }
                else if (Convert.ToString(mobileno).Trim() == "0000000000")
                {
                    stauts = "Invalid mobile no.";
                    
                }                
                else
                {
                    //commented by Nithya on 31/7/2014 - tamil sms
                    //stauts = objHealthSMSService.SMSDataPopulation(refno, mobileno, smsmessage, "genweb", "bfcbfctz");
                    //response = objHealthSMSResponseService.getResponse(refno, "genweb", "bfcbfctz");

                    //Added by Nithya on 31/7/2014 - tamil sms
                    stauts = objHealthSMSService.unicodeSMSDataPopulation(refno, mobileno, smsmessage, "genweb", "bfcbfctz", "uiic");
                    response = stauts;
                }

                //if(response.Length < 1)
                //{
                //  response="Not delivered.";
                //}
                // Karthi commented on 12-04-2018
                //ObjSmsDAL.InsertSMSAuditTrail(entitycode, refno, mobileno, smsmessage, stauts, userid,tpa_status,tran_Type,response,enableStatus);
    
        }
        catch (Exception ex)
        {
            throw ex;
        }

    }

    public DataTable getSMSMIS(string entitycode, string provider, string zone, string calender1, string calender2)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjSmsDAL.getSMSMIS(entitycode, provider, zone, calender1, calender2);  
        }
        catch (Exception ex)
        {
            throw ex;
        }
        return dt;
    }

    public DataTable getSMSContent(string entitycode, string trantype, string status)
    {
        DataTable dt = null;
        try
        {
            dt = new DataTable();
            dt = ObjSmsDAL.getSMSContent(entitycode, trantype, status);
        }
        catch (Exception ex)
        {
            throw ex;
        }

        return dt;
    }

    public DataTable getAllRefNo(string entitycode)
    {
        DataTable dt = new DataTable();
        try
        {
            
            dt = ObjSmsDAL.getAllRefNo(entitycode);
        }
        catch(Exception ex)
        {
                throw ex;

        }
        return dt;
    }

    public void setSMSResponse(string refno,string entitycode)
    {
        try
        {
            string response = string.Empty;
            HealthSMSResponse.HealthSMSResponseService objHealthSMSResponseService = new HealthSMSResponse.HealthSMSResponseService();
            response = objHealthSMSResponseService.getResponse(refno, "genweb", "bfcbfctz");
            ObjSmsDAL.setSMSResponse(refno,response, entitycode);

        }
        catch (Exception ex)
        {

        }

    }

    public void UpdateSMSResponse(string smsResponse, string seqNo)
    {
        try
        {            
            ObjSmsDAL.UpdateSMSResponse(smsResponse, seqNo);
        }
        catch (Exception ex)
        {

        }

    }
    #endregion
}
