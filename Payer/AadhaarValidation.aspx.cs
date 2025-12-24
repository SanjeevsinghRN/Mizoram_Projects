using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using bcrypto = Org.BouncyCastle.X509;
public partial class Payer_AadhaarValidation : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    protected void BtnAadhaar_ServerClick(object sender, EventArgs e)
    {
        try
        {
            if (hidAadhaar.Value.Length == 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Please Enter Valid Aadhaar ID.');", true);
            }
            else
            {
                string uid = hidAadhaar.Value;
                string rc = "Y";
                string tid = "registered";
                string ac = "AUANHA0002";
                string sa = "AUANHA0002";
                string ver = "2.5";
                string txn = DateTime.Now.ToString("yyyyMMddHHmmssfff");
                string lk = "NHA--HG3W1U03U71RHD6";
                //string pip = "10.249.34.250";

                string pi = "n";
                string pa = "n";
                string pfa = "n";
                string bio = "y";
                string bt = "FMR";
                string pin = "n";
                string otp = "n";

                string udc = hidUDC.Value;
                string rdsId = hidrdsIdAVDM.Value;
                string rdsVer = hidrdsVerAVDM.Value;
                string dpId = hiddpAVDM.Value;
                string dc = hiddcAVDM.Value;
                string mi = hidmiAVDM.Value;
                string mc = hidmcAVDM.Value;

                string ci = hidCI.Value;
                string SessionKey = hidSessionKey.Value;
                string Hmac = hidHMAC.Value;
                string dType = hidDtype.Value == "0" ? "X" : "P";
                string pid = hidPIDdata.Value;

                StringBuilder strXml = new StringBuilder();
                strXml.AppendFormat("<Auth uid=\"{0}\" rc=\"{1}\" tid=\"{2}\" ac=\"{3}\" sa=\"{4}\" ver=\"{5}\" txn=\"{6}\" lk=\"{7}\" >", uid, rc, tid, ac, sa, ver, txn, lk);
                strXml.AppendFormat("<Uses pi=\"{0}\" pa=\"{1}\" pfa=\"{2}\" bio=\"{3}\" bt=\"{4}\" pin=\"{5}\" otp=\"{6}\"/>", pi, pa, pfa, bio, bt, pin, otp);
                strXml.AppendFormat("<Meta rdsId=\"{0}\" rdsVer=\"{1}\" dpId=\"{2}\" dc=\"{3}\" mi=\"{4}\" mc=\"{5}\" />", rdsId, rdsVer, dpId, dc, mi, mc);
                strXml.AppendFormat("<Skey ci=\"{0}\">", ci);
                strXml.Append(SessionKey);
                strXml.Append("</Skey>");
                strXml.AppendFormat("<Hmac>{0}</Hmac>", Hmac);
                strXml.AppendFormat(" <Data type=\"" + dType +"\">{0}</Data>", pid);
                strXml.Append("</Auth>");

                XmlDocument doc = new XmlDocument();
                doc.LoadXml(strXml.ToString());

                X509Certificate2 cert = new X509Certificate2(File.ReadAllBytes("C:\\Live_debug\\SSL_CTR_FILE\\pmjay.pfx"), "abnhpm@123");
                SignedXmlWithCertification(doc, cert);

                string SignedXML = doc.InnerXml.ToString();
                txtAadhaarData.InnerText = SignedXML;

                string AuthURL = "https://apis-prd.pmjay.gov.in/preprod/NicASAServer/ASAMain/1.6/";
                //AuthURL += ac + "/";
                //AuthURL += "0/";
                //AuthURL += "0/";
                //AuthURL += lk;

                bool isCallSuccess = false;
                string res = "";
                res = CallAuthService(AuthURL, SignedXML, ref isCallSuccess);
                if (!isCallSuccess)
                {
                    return;
                }
                else
                {
                    Response.Write(HttpUtility.HtmlEncode(res));

                    XmlReader xReader = XmlReader.Create(new StringReader(res));
                    while (xReader.Read())
                    {
                        if (xReader.Name == "AuthRes")
                        {
                            string Value = xReader.GetAttribute("ret");
                            if (Value.ToUpper().Equals("N"))
                            {
                                string error = xReader.GetAttribute("err");
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Authentication failed Error : " + error + "');", true);
                            }
                            else if (Value.ToUpper().Equals("Y"))
                            {
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "myscript", "alert('Authentication Success');", true);
                            }
                            break;
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Response.Write(ex.ToString());
        }
    }


    private string CallAuthService(string url, string xml, ref bool isCallSuccess)
    {
        isCallSuccess = false;
        try
        {
            WebClient WC = new WebClient();
            WC.Headers["Content-type"] = "text/xml";
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
            ServicePointManager.ServerCertificateValidationCallback = new RemoteCertificateValidationCallback
           (
              delegate { return true; }
           );
            byte[] resbytes = WC.UploadData(url, "POST", Encoding.Default.GetBytes(xml));
            isCallSuccess = true;
            return Encoding.Default.GetString(resbytes);
        }
        catch (Exception ex)
        {
            lblMsg.Text = ex.ToString();
            isCallSuccess = false;
            return null;
        }
    }

    private static void SignedXmlWithCertification(XmlDocument doc,X509Certificate2 cert)
    {
        try
        {
            SignedXml singedXml = new SignedXml(doc);
            singedXml.SigningKey = cert.PrivateKey;

            Reference reference = new Reference();
            reference.Uri = "";

            reference.AddTransform(new XmlDsigEnvelopedSignatureTransform());
            singedXml.AddReference(reference);

            KeyInfo keyinfo = new KeyInfo();
            keyinfo.AddClause(new KeyInfoX509Data(cert));

            singedXml.KeyInfo = keyinfo;
            singedXml.ComputeSignature();

            XmlElement xmlSign = singedXml.GetXml();
            doc.DocumentElement.AppendChild(doc.ImportNode(xmlSign, true));
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
}
