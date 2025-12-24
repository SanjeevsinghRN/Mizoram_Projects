/*'**************************************************************************************************
'   File Name			: QueueRead.aspx.cs
'   Author Name		    : Rex  
'   Date of creation	: 11/03/2011
'   Summary				: Read Queue 
'   Revision History
'   Date                Changed By              Summary
'--------------------------------------------------------------------------
'   [date changed]      [name]           		[summary of change made. You can place the 
'															Issue number if change is made against any
'															Issue else place a summary of change made.]
 * 
' **************************************************************************************************/


using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Messaging;
using System.Collections;
using System.IO;
using System.Text;
using System.Data.OleDb;


public partial class LabSync_QueueRead : System.Web.UI.Page
{
    #region PRIVATE FIELDS

    OleDbConnection conn = new OleDbConnection(ConfigurationManager.ConnectionStrings["IBMConn"].ConnectionString);
    int CacheExp = 10;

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
                ObjectDataSource1.SelectMethod = "Select";
                ObjectDataSource1.TypeName = "QueueData";
                GridQueue.DataSourceID = "ObjectDataSource1";

                if (!IsPostBack)
                {
                    DataTable tempDt = (DataTable)Application["AllTPA"];
                    ddltpa.DataSource = tempDt;
                    ddltpa.DataTextField = Convert.ToString(tempDt.Columns[1]);
                    ddltpa.DataValueField = Convert.ToString(tempDt.Columns[0]);
                    tempDt.DefaultView.Sort = Convert.ToString(tempDt.Columns[1].ColumnName);
                    ddltpa.DataBind();
                    ddltpa.Items.Insert(0, " Select TPA ");
                    TxtDays.Attributes.Add("OnKeyPress", "javascript:return NumValidate(event);");

                }
            }
        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            LblMsg.Text = "There seems to be an Exception. !!";

        }
    }

    protected void BtnShow_OnClick(object sender, EventArgs e)
    {
        try
        {
            ShowCases();
        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
        }

        catch (Exception ex)
        {
            LblMsg.Text = "There seems to be an Exception. !!";

        }
    }

    protected void GridQueue_OnSelectedIndexChanged(object sender, EventArgs e)
    {
       bool retval;
        try
        {
            string refno = Convert.ToString(GridQueue.SelectedDataKey.Values[0]);
            myLabel:
            retval = ClearQueue(refno);
            if (retval == true)
            {
                goto myLabel;
            }
            else
            {
                ShowCases();
                LblMsg.Text = refno + " Cases has been removed from Queue";
            }
        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
        }
        catch (Exception ex)
        {
            LblMsg.Text = "There seems to be an Exception. !!";
        }
      
    }

    protected void GridQueue_OnPageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        DataTable dt = null;
        try
        {
            string Cachekey = "QueueData_" + Session.SessionID;
            if (Cache[Cachekey] == null)
            {
                ShowCases();
            }
            dt = (DataTable)Cache[Cachekey];
            GridQueue.PageIndex = e.NewPageIndex;
            //GridQueue.DataSource = dt;
            //GridQueue.DataBind();
           
        }
        catch (HttpException ex)
        {
            LblMsg.Text = "There seems to be problem in Network Connectivity. Please try again.";
        }

        catch (Exception ex)
        {
            LblMsg.Text = "There seems to be an Exception. !!";

        }
        finally
        {
            if (dt != null)
                dt.Dispose();
        }
    }

    #endregion

    #region PRIVATE METHODS

    private void ShowCases()
    {
        DataSet QueueDst = null;
        ArrayList arr = null;
        StringBuilder sb = null;
        OleDbCommand cmd = null;
        OleDbDataAdapter adpt = null;
        DataTable dt = null;

        try
        {
            string tpaCode = Convert.ToString(ddltpa.SelectedValue);
            QueueDst = new DataSet();
            QueueDst = readInsuranceMappedDatasetData();
            arr = new ArrayList();
            if (QueueDst.Tables.Count > 0)
            {
                for (int j = 0; j < QueueDst.Tables[0].Rows.Count; j++)
                {
                    arr.Add(QueueDst.Tables[0].Rows[j][1].ToString());

                }
                sb = new StringBuilder();
                sb.Append("AND a.REFNO IN ('");
                for (int k = 0; k < arr.Count; k++)
                {
                    sb.Append(arr[k]);
                    if (k == arr.Count - 1)
                        sb.Append("')");
                    else
                        sb.Append("','");
                }

                string arrrefno = sb.ToString();
                string dateQuery = "";

                if (TxtDays.Text.Trim().Length > 0)
                {
                    dateQuery = " AND DATETIME_NEW < SYSDATE - " + TxtDays.Text.Trim();
                }
                else
                {
                    dateQuery = " AND DATETIME_NEW < SYSDATE - 30 ";
                }

                string commonquery = " SELECT a.refno,pr_name patientname,hospname ,TPAZONE,adate ,DDATE,TO_CHAR(DATETIME_NEW,'dd/MM/yyyy HH12:MI:SSAM') DATETIME ,TO_CHAR(TO_DATE(authorizedtime,'MM/dd/yyyy HH12:MI:SS AM'),'dd/MM/yyyy HH12:MI:SSAM') AUTHORIZEDTIME,preauthstatus status,TOTALAPPAMOUNT , DATETIME_NEW dateorder , TO_DATE(authorizedtime,'MM/dd/yyyy HH12:MI:SS AM')  dateorder1 " +
                                          "  FROM PATIENTINFODETAILS a  ,TPADETAILS b,HOSPDETAILS c  WHERE  a.refno=b.refno AND a.refno=c.refno   AND a.tpacode=? " + dateQuery + arrrefno;


                cmd = new OleDbCommand(commonquery, conn);
                cmd.Parameters.AddWithValue("ventitycode", tpaCode);
                adpt = new OleDbDataAdapter(cmd);
                dt = new DataTable();
                adpt.Fill(dt);


                LblMsg.Text = "Remaining Count: " + Convert.ToString(dt.Rows.Count);

                string Cachekey = "QueueData_" + Session.SessionID;
                Cache.Insert(Cachekey, dt, null, DateTime.MaxValue, TimeSpan.FromMinutes(CacheExp));
                if (dt.Rows.Count < 1)
                {
                    LblMsg.Text = "There is no Item to Show !!";
                }
                UpdatePanel3.Update();
            }
        }
        finally
        {
            if (QueueDst != null)
                QueueDst.Dispose();
            arr = null;
            sb = null;
            if (cmd != null)
                cmd.Dispose();
            if (adpt != null)
                adpt.Dispose();
            if (dt != null)
                dt.Dispose();
        }

    }

    private DataSet readInsuranceMappedDatasetData()
    {
        string msgBody = null;
        string resultStr = null;
        MessageQueue queue = default(MessageQueue);
        Message msg = default(Message);
        MessageEnumerator messageList = default(MessageEnumerator);
        string qConStr = null;
        DataSet QueueDst = new DataSet();

        try
        {
            string tpaCode = Convert.ToString(ddltpa.SelectedValue);

            bool IntTPA = false;
            string[] tpaArray = (string[])Helper.GetPPNInt();
            for (int i = 0; i < tpaArray.Length; i++)
            {
                if (tpaCode == tpaArray[i])
                {
                    IntTPA = true;
                    break;
                }
            }

            if (IntTPA)
            {
                qConStr = ".\\PRIVATE$\\" + tpaCode;
                qConStr = qConStr.ToLower();
                queue = new MessageQueue(qConStr);
                queue.Formatter = new XmlMessageFormatter(new Type[] { typeof(System.String) });
                messageList = queue.GetMessageEnumerator2();
                string cachekey = "XMLMAppingEnable_" + tpaCode;

                StringReader stringReader = null;
                int queuecnt = 0;
                while ((messageList.MoveNext()))
                {
                    msg = messageList.Current;
                    msg.Formatter = new XmlMessageFormatter(new Type[] { typeof(System.String) });
                    msgBody = msg.Body.ToString();
                    resultStr = msgBody;
                    stringReader = new StringReader(msgBody);
                    QueueDst.ReadXml(stringReader);

                    queuecnt++;
                }

                messageList.Close();
                queue.Close();
            }
            else
            {
                LblMsg.Text = "For This TPA Queue is not Available. !!";
                string Cachekey = "QueueData_" + Session.SessionID;
                Cache.Remove(Cachekey);
            }

        }

        catch (Exception ex)
        {
            LblMsg.Text = "There seems to be an Exception. !!";
        }
        finally
        {

            if (msg != null)
                msg.Dispose();
        }

        return QueueDst;
    }

    private bool ClearQueue(string refno)
    {
        bool retval = false;
        string msgBody = null;
        MessageQueue queue = default(MessageQueue);
        Message msg = default(Message);
        MessageEnumerator messageList = default(MessageEnumerator);
        string qConStr = null;
        MessageQueueTransaction mqTxn = null;
        try
        {
            
            string tpaCode = Convert.ToString(ddltpa.SelectedValue);
            qConStr = ".\\PRIVATE$\\" + tpaCode;
            qConStr = qConStr.ToLower();
            mqTxn = new MessageQueueTransaction();
            mqTxn.Begin();
            queue = new MessageQueue(qConStr);
            queue.Formatter = new XmlMessageFormatter(new Type[] { typeof(System.String) });
            messageList = queue.GetMessageEnumerator2();
            DataSet QueueDst = new DataSet();
            StringReader stringReader = null;

            while ((messageList.MoveNext()))
            {
                msg = messageList.Current;
                msg.Formatter = new XmlMessageFormatter(new Type[] { typeof(System.String) });
                msgBody = msg.Body.ToString();
                QueueDst = new DataSet();
                stringReader = new StringReader(msgBody);
                QueueDst.ReadXml(stringReader);
                DataRow row = null;
                if (QueueDst.Tables[0].Rows.Count > 0)
                {
                    row = QueueDst.Tables[0].Rows[0];
                    if (Convert.ToString(row["REFNO_Var"]) == refno.Trim())
                    {
                        msg = messageList.RemoveCurrent(mqTxn);
                        mqTxn.Commit();
                        retval = true;
                        break;

                    }
                }
            }

        }

        finally
        {
            messageList.Close();
            queue.Close();
            if (msg != null)
                msg.Dispose();
            if (mqTxn != null)
                mqTxn.Dispose();

        }
        return retval;

    }

    #endregion


}
