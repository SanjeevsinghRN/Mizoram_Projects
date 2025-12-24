using System;
using System.Collections.Generic;
//using System.Linq;
using System.Web;
using System.Security.Cryptography;
using System.Text;
using System.IO;
using System.Net;

/// <summary>
/// Summary description for AadhaarIntegration
/// </summary>
public class AadhaarIntegration
{
    private const string AesIV = "RandomInitVector";
    private const string AesKey = "Bar12345Bar12345";
    public AadhaarIntegration()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public StringBuilder GetXML(AadhaarIntegrationBO objAadhaarIntegrationBO)
    {
        StringBuilder xmlString = new StringBuilder();

        try
        {
            xmlString.Append(@"<root>");
            xmlString.Append(@"<request>");
            xmlString.Append(@"<AADHAAR_ID>" + Encrypt(objAadhaarIntegrationBO.AadhaarId) + "</AADHAAR_ID>");
            xmlString.Append(@"<NAME>" + Encrypt(objAadhaarIntegrationBO.Name) + "</NAME>");
            xmlString.Append(@"<DOB>" + "</DOB>");
            xmlString.Append(@"<MOBILENO>" + Encrypt("") + "</MOBILENO>");
            xmlString.Append(@"<EMAILID>" + "</EMAILID>");
            xmlString.Append(@"<BIOMETRICMCH>" + Encrypt(objAadhaarIntegrationBO.BiomaticName) + "</BIOMETRICMCH>");
            xmlString.Append(@"<SERIAL>" + Encrypt(objAadhaarIntegrationBO.Serial) + "</SERIAL>");
            xmlString.Append(@"<MODEL>" + Encrypt(objAadhaarIntegrationBO.Model) + "</MODEL>");
            xmlString.Append(@"<FINGERDETAIL>" + Encrypt(objAadhaarIntegrationBO.FingureDetail) + "</FINGERDETAIL>");
            xmlString.Append(@"<FINGERCODE>" + objAadhaarIntegrationBO.FingureCode + "</FINGERCODE>");
            xmlString.Append(@"<FLAG>" + Encrypt(objAadhaarIntegrationBO.Flag) + "</FLAG>");
            xmlString.Append(@"<OTP>" + "</OTP>");
            xmlString.Append(@"<PIN>" + "</PIN>");
            xmlString.Append(@"<DEPT>" + Encrypt("TNSRDH") + "</DEPT>");
            xmlString.Append(@"<RESPONSE_CODE>" + "</RESPONSE_CODE>");
            xmlString.Append(@"<ERROR_CODE>" + "</ERROR_CODE>");
            xmlString.Append(@"<VENDORID>" + Encrypt("100") + "</VENDORID>");
            xmlString.Append(@"</request>");
            xmlString.Append(@"</root>");

            //xmlString.Append(@"<root>");
            //xmlString.Append(@"<request>");
            //xmlString.Append(@"<AADHAAR_ID>" + Encrypt("738445342198") + "</AADHAAR_ID>");
            //xmlString.Append(@"<NAME>" + Encrypt("SHYJITH KV") + "</NAME>");
            //xmlString.Append(@"<AADHAAR_ID>" + Encrypt("218102785218") + "</AADHAAR_ID>");
            //xmlString.Append(@"<NAME>" + Encrypt("RAJESH KUMAR") + "</NAME>");
            //xmlString.Append(@"<DOB>" + "</DOB>");
            //xmlString.Append(@"<MOBILENO>" + Encrypt("") + "</MOBILENO>");
            //xmlString.Append(@"<EMAILID>" + "</EMAILID>");
            //xmlString.Append(@"<BIOMETRICMCH>" + Encrypt("Mantra") + "</BIOMETRICMCH>");
            //xmlString.Append(@"<SERIAL>" + Encrypt("Mantra") + "</SERIAL>");
            //xmlString.Append(@"<MODEL>" + Encrypt("MFS100") + "</MODEL>");
            //xmlString.Append(@"<FINGERDETAIL>" + Encrypt("RIGHT_THUMB") + "</FINGERDETAIL>");
            //xmlString.Append(@"<FINGERCODE>" + template + "</FINGERCODE>");
            //xmlString.Append(@"<FLAG>" + Encrypt("AUTH") + "</FLAG>");
            //xmlString.Append(@"<OTP>" + "</OTP>");
            //xmlString.Append(@"<PIN>" + "</PIN>");
            //xmlString.Append(@"<DEPT>" + Encrypt("TNSRDH") + "</DEPT>");
            //xmlString.Append(@"<RESPONSE_CODE>" + "</RESPONSE_CODE>");
            //xmlString.Append(@"<ERROR_CODE>" + "</ERROR_CODE>");
            //xmlString.Append(@"<VENDORID>" + Encrypt("100") + "</VENDORID>");
            //xmlString.Append(@"</request>");
            //xmlString.Append(@"</root>");


            return xmlString;
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    public StringBuilder GetXML_EKYC(AadhaarIntegrationBO objAadhaarIntegrationBO)
    {
        StringBuilder xmlString = new StringBuilder();

        try
        {
            xmlString.Append(@"<root>");
            xmlString.Append(@"<eKYC>");
            xmlString.Append(@"<AADHAARID>" + Encrypt(objAadhaarIntegrationBO.AadhaarId) + "</AADHAARID>");
            xmlString.Append(@"<BiometricMch>" + Encrypt(objAadhaarIntegrationBO.BiomaticName) + "</BiometricMch>");
            xmlString.Append(@"<Serial>" + Encrypt(objAadhaarIntegrationBO.Serial) + "</Serial>");
            xmlString.Append(@"<Model>" + Encrypt(objAadhaarIntegrationBO.Model) + "</Model>");
            xmlString.Append(@"<FingerDetail>" + Encrypt(objAadhaarIntegrationBO.FingureDetail) + "</FingerDetail>");
            xmlString.Append(@"<FingerCode>" + objAadhaarIntegrationBO.FingureCode + "</FingerCode>");
            xmlString.Append(@"<Dept>" + Encrypt(objAadhaarIntegrationBO.DEPT) + "</Dept>");
            xmlString.Append(@"<VendorID>" + Encrypt("100") + "</VendorID>");
            xmlString.Append(@"</eKYC>");
            xmlString.Append(@"</root>");

            return xmlString;
        }
        catch (Exception Ex)
        {
            throw Ex;
        }
    }

    private string Encrypt(string text)
    {
        // AesManaged aes = new AesManaged();
        RijndaelManaged aes = new RijndaelManaged();
        aes.KeySize = 128;
        aes.BlockSize = 128;
        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;
        aes.Key = Encoding.UTF8.GetBytes(AesKey);
        aes.IV = Encoding.UTF8.GetBytes(AesIV);

        // Convert string to byte array
        byte[] src = Encoding.UTF8.GetBytes(text);

        // encryption
        using (ICryptoTransform encrypt = aes.CreateEncryptor())
        {
            byte[] dest = encrypt.TransformFinalBlock(src, 0, src.Length);

            // Convert byte array to Base64 strings
            return Convert.ToBase64String(dest);
        }
    }

    /// <summary>
    /// AES decryption
    /// </summary>
    private string Decrypt(string text)
    {
        // AesCryptoServiceProvider
        RijndaelManaged aes = new RijndaelManaged();

        aes.KeySize = 128;
        aes.BlockSize = 128;
        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;
        aes.Key = Encoding.UTF8.GetBytes(AesKey);
        aes.IV = Encoding.UTF8.GetBytes(AesIV);

        // Convert Base64 strings to byte array
        byte[] src = System.Convert.FromBase64String(text);

        // decryption
        using (ICryptoTransform decrypt = aes.CreateDecryptor())
        {
            byte[] dest = decrypt.TransformFinalBlock(src, 0, src.Length);
            return Encoding.UTF8.GetString(dest);
        }
    }

    //private string Encrypt(string text)
    //{
    //    // AesCryptoServiceProvider
    //    RijndaelManaged aes = new RijndaelManaged();
    //    //aes.BlockSize = 128;
    //    aes.KeySize = 128;
    //    aes.IV = Encoding.UTF8.GetBytes(AesIV);
    //    aes.Key = Encoding.UTF8.GetBytes(AesKey);
    //    aes.Mode = CipherMode.CBC;
    //    aes.Padding = PaddingMode.PKCS7;

    //    // Convert string to byte array
    //    byte[] src = Encoding.Unicode.GetBytes(text);

    //    // encryption
    //    using (ICryptoTransform encrypt = aes.CreateEncryptor())
    //    {
    //        byte[] dest = encrypt.TransformFinalBlock(src, 0, src.Length);

    //        // Convert byte array to Base64 strings
    //        return Convert.ToBase64String(dest);
    //    }
    //}

    //private string Decrypt(string text)
    //{
    //    // AesCryptoServiceProvider
    //    RijndaelManaged aes = new RijndaelManaged();
    //    aes.BlockSize = 128;
    //    aes.KeySize = 128;
    //    aes.IV = Encoding.UTF8.GetBytes(AesIV);
    //    aes.Key = Encoding.UTF8.GetBytes(AesKey);
    //    aes.Mode = CipherMode.CBC;
    //    aes.Padding = PaddingMode.PKCS7;

    //    // Convert Base64 strings to byte array
    //    byte[] src = System.Convert.FromBase64String(text);

    //    // decryption
    //    using (ICryptoTransform decrypt = aes.CreateDecryptor())
    //    {
    //        byte[] dest = decrypt.TransformFinalBlock(src, 0, src.Length);
    //        return Encoding.Unicode.GetString(dest);
    //    }
    //}
}
