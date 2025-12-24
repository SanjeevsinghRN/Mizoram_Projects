using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for AccessToken
/// </summary>
public class AccessToken
{
    public AccessToken()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    public string access_token { get; set; }
    public int expires_in { get; set; }
}

public class DemAccessToken
{
    public string accessToken { get; set; }
    public int expiresIn { get; set; }
}

public class Aadhar
{
    public string aadhaar { get; set; }


}
public class ValidationResponse
{
    public string requestId { get; set; }
    public string token { get; set; }
    public string message { get; set; }

}
public class ABHA_ID
{
    public string abhaAddress { get; set; }

}

public class Create_ABHA_Address
{
 
 public string requestId { get; set; }
 public string abhaAddress { get; set; }

}

public class VerifyOTP
{
    public string requestId { get; set; }
    public string otp { get; set; }
}
public class MobileCheck
{
    public string requestId { get; set; }
    public string mobile { get; set; }

}
public class MobileCheckResponse
{
    public string requestId { get; set; }
    public string message { get; set; }
    public string healthIdNumber { get; set; }
}
public class Error
{
    public int code { get; set; }
    public string message { get; set; }
}

public class ErrorABDM
{
    public string code { get; set; }
    public string message { get; set; }
}

public class ErrorABDMDemo
{
    public string code { get; set; }
    public string message { get; set; }
    public string address { get; set; }
    public string Aadhaar { get; set; }
}

public class ErrorABDMDemoTimeOut
{
    public string code { get; set; }
    public string message { get; set; }
    public string type { get; set; }
    public string description { get; set; }
}

public class Suggestion 
{

    public string Transaction_id { get; set; }

}
public class APIResponse
{
    public string requestId { get; set; }
    public string message { get; set; }    
    public Profile profile { get; set; }
    public Error error { get; set; }
}

public class Error_Direct
{
    public string code { get; set; }
    public string message { get; set; }
}

public class JwtResponse
{
    public string Token { get; set; }
    public int ExpiresIn { get; set; }
    public string RefreshToken { get; set; }
    public int RefreshExpiresIn { get; set; }
}

public class APIResponseDemo
{
    public string HealthIdNumber { get; set; }
    public string HealthId { get; set; }
    public string Mobile { get; set; }
    public string FirstName { get; set; }
    public string MiddleName { get; set; }
    public string LastName { get; set; }
    public string Name { get; set; }
    public string YearOfBirth { get; set; }
    public string DayOfBirth { get; set; }
    public string MonthOfBirth { get; set; }
    public string Gender { get; set; }
    public string StateCode { get; set; }
    public string DistrictCode { get; set; }
    public string StateName { get; set; }
    public string DistrictName { get; set; }
    public bool KycVerified { get; set; }
    public string Token { get; set; }
    public JwtResponse JwtResponse { get; set; }
    public string Status { get; set; }
    public bool New { get; set; }
    public ErrorABDMDemo error { get; set; }
    public ErrorABDMDemoTimeOut ErrTime { get; set; }
}



public class Profile
{
    public string photo { get; set; }
    public string name { get; set; }
    public string gender { get; set; }
    public string email { get; set; }
    public string phone { get; set; }
    public string pincode { get; set; }
    public string birthdate { get; set; }
    public string house { get; set; }
    public string street { get; set; }
    public string landmark { get; set; }
    public string locality { get; set; }
    public string villageTownCity { get; set; }
    public string subDist { get; set; }
    public string district { get; set; }
    public string state { get; set; }
    public string postOffice { get; set; }
    public string healthIdNumber { get; set; }
    public string healthId { get; set; }
    public string address { get; set; }
    public string mobile { get; set; }

}
public partial class LoginAccess
{
    public string clientId { get; set; }
    public string clientSecret { get; set; }
}

public class ABHAVerifyResponse
{
    public string abhaAddress { get; set; }
    public string healthIdNumber { get; set; }
    public IList<string> authMethods { get; set; }
    public string name { get; set; }
    public string status { get; set; }

    public string message { get; set; }
    public string errorcode { get; set; }
    public string address { get; set; }
    public string mobile { get; set; }

}
//validation 

public class MobileValidate
{
   
    public string mobile { get; set; }

}
public class DemographicCreate
{
    public string aadhaar { get; set; }
    public string name { get; set; }
    public string dateOfBirth { get; set; }
    public string stateCode { get; set; }
    public string districtCode { get; set; }
    public string gender { get; set; }
    public string benefitId { get; set; }
    public string benefitName { get; set; }

    //public string pincode { get; set; }  
    public string mobile { get; set; }
    //public string address { get; set; }
   // public string validity { get; set; }
}
public class DemographicValidate
{
    public string abhaAddress { get; set; }
    public string name { get; set; }
    public string gender { get; set; }
    public string yearOfBirth { get; set; }

}

public class HealthIds
{
    public string healthId { get; set; }
    public string healthIdNumber { get; set; }
    public string name { get; set; }

}
public class MobileResponse
{
    public string requestId { get; set; }
    public IList<HealthIds> healthIds { get; set; }
    
    public string message { get; set; }

}



#region AadharOTP


public class AadhaarResponseAPI
{
    public string txnId { get; set; }
    public string message { get; set; }
    public Profile profile { get; set; }
    public Error_Direct error { get; set; }
    public string loginId { get; set; }
    public string timestamp { get; set; }
}


public class ResponseAPI
{
    public string txnId { get; set; }
    public string message { get; set; }
    public Profile profile { get; set; }
    public Error_Direct error { get; set; }
}

public class ResponseOTP
{    
    public string message { get; set; }
    public string txnId { get; set; }
    public Tokens tokens { get; set; }
    public ABHAProfile ABHAProfile { get; set; }
    public bool isNew { get; set; }
    public Error_Direct error { get; set; }
    public string otpValue { get; set; }
    public string mobile { get; set; }
}


public class Tokens
{
    public string token { get; set; }
    public int expiresIn { get; set; }
    public string refreshToken { get; set; }
    public int refreshExpiresIn { get; set; }
}


public class ABHAProfile
{
    public string firstName { get; set; }
    public string middleName { get; set; }
    public string lastName { get; set; }
    public string dob { get; set; }
    public string gender { get; set; }
    public string photo { get; set; }
    public string mobile { get; set; }
    public string email { get; set; }
    public List<string> phrAddress { get; set; }
    public string address { get; set; }
    public string districtCode { get; set; }
    public string stateCode { get; set; }
    public string pinCode { get; set; }
    public string abhaType { get; set; }
    public string stateName { get; set; }
    public string districtName { get; set; }
    public string ABHANumber { get; set; }
    public string abhaStatus { get; set; }
}

public class APIResponseGetProfile
{
    public string ABHANumber { get; set; }
    public string PreferredAbhaAddress { get; set; }
    public string Mobile { get; set; }
    public string FirstName { get; set; }
    public string MiddleName { get; set; }
    public string LastName { get; set; }
    public string Name { get; set; }
    public string YearOfBirth { get; set; }
    public string DayOfBirth { get; set; }
    public string MonthOfBirth { get; set; }
    public string Gender { get; set; }
    public string ProfilePhoto { get; set; }
    public string Status { get; set; }
    public string StateCode { get; set; }
    public string DistrictCode { get; set; }
    public string Pincode { get; set; }
    public string Address { get; set; }
    public string KycPhoto { get; set; }
    public string StateName { get; set; }
    public string DistrictName { get; set; }
    public string SubdistrictName { get; set; }
    public string TownName { get; set; }
    public List<string> AuthMethods = new List<string> { "MOBILE_OTP", "AADHAAR_OTP", "AADHAAR_BIO", "DEMOGRAPHICS" };
   // public  string Tags { get; set; } 
    public bool KycVerified { get; set; }
    public string VerificationStatus { get; set; }
    public string VerificationType { get; set; }
    public LocalizedDetails LocalizedDetails { get; set; }
    public string CreatedDate { get; set; }
    public Error_Direct error { get; set; }
}

public class LocalizedDetails
{
    public string Name { get; set; }
    public string StateName { get; set; }
    public string DistrictName { get; set; }
    public string VillageName { get; set; }
    public string WardName { get; set; }
    public string Gender { get; set; }
    public LocalizedLabels LocalizedLabels { get; set; }
}

public class LocalizedLabels
{
    public string Name { get; set; }
    public string AbhaNumber { get; set; }
    public string AbhaAddress { get; set; }
    public string Gender { get; set; }
    public string Dob { get; set; }
    public string Mobile { get; set; }
}

public class MobileOTPResponse
{
    public string txnId { get; set; }
    public string authResult { get; set; }
    public string message { get; set; }
    public Error_Direct error { get; set; }
    public string otpValue { get; set; }
}


public class CommunicationMobileReposne
{
    public string txnId { get; set; }
    public string message { get; set; }
    public Error_Direct error { get; set; }
    public string loginId { get; set; }    
}

public class AbhaAdressResponse
{
    public string txnId { get; set; }
    public string healthIdNumber { get; set; }
    public string preferredAbhaAddress { get; set; }
    public Error_Direct error { get; set; }
    public string abhaAddress { get; set; }
}

public class SuggestionResponse
{
    public string TxnId { get; set; }
    public List<string> AbhaAddressList { get; set; }
}


public class AadhaarBasedVerification
{
    public List<string> Scope { get; set; }
    public AuthDataVerification AuthData { get; set; }

    public AadhaarBasedVerification()
    {
        Scope = new List<string>();
        AuthData = new AuthDataVerification();
    }
}

public class AuthDataVerification
{
    public List<string> AuthMethods { get; set; }
    public Otp Otp { get; set; }

    public AuthDataVerification()
    {
        AuthMethods = new List<string>();
        Otp = new Otp();
    }
}

public class Otp
{
    public string TxnId { get; set; }
    public string OtpValue { get; set; }
}

public class accounts
{
    public string ABHANumber { get; set; }
    public string PreferredAbhaAddress { get; set; }
    public string Name { get; set; }
    public string Status { get; set; }
    public string ProfilePhoto { get; set; }
}

public class MobileGetToken
{
    public string ABHANumber { get; set; }
    public string txnId { get; set; }
}

public class MobileTokenResponse
{
    public string token { get; set; }
    public string expiresIn { get; set; }
    public string refreshToken { get; set; }
    public string refreshExpiresIn { get; set; }
    public Error_Direct error { get; set; }
}

public class AccountOTPVerification
{
    public string TxnId { get; set; }
    public string AuthResult { get; set; }
    public string Message { get; set; }
    public string token { get; set; }
    public int ExpiresIn { get; set; }
    public string RefreshToken { get; set; }
    public int RefreshExpiresIn { get; set; }
    public List<accounts> accounts { get; set; }
    public Error_Direct error { get; set; }
    public string OtpValue { get; set; }


    //public AccountOTPVerification()
    //{
    //    // Initialize the Accounts list to avoid null reference issues
    //    Accounts = new List<Account>();
    //}

   

}



//public class User
//{
//    public string AbhaAddress { get; set; }
//    public string FullName { get; set; }
//    public string ProfilePhoto { get; set; }
//    public string AbhaNumber { get; set; }
//    public string Status { get; set; }
//    public string KycStatus { get; set; }  // Assuming "VERIFIED" is a string status
//}

//public class Tokens
//{
//    public string Token { get; set; }
//    public int ExpiresIn { get; set; }
//    public string RefreshToken { get; set; }
//    public int? RefreshExpiresIn { get; set; }  // Nullable int since it's missing in the JSON
//}

//public class AbhaAdressAadharOTPVerification
//{
//    public string Message { get; set; }
//    public string AuthResult { get; set; }
//    public List<User> Users { get; set; }
//    public Tokens Tokens { get; set; }
//}


public class ABHAAdressOTPVerification
{
    public string TxnId { get; set; }
    public string Message { get; set; }
    public string AuthResult { get; set; }
    public List<User> Users { get; set; }
    public Tokens Tokens { get; set; }
    public Error_Direct error { get; set; }

    public ABHAAdressOTPVerification()
    {
        Users = new List<User>();
        //Tokens = new Tokens();
    }
}

public class User
{
    public string AbhaAddress { get; set; }
    public string FullName { get; set; }
    public string ProfilePhoto { get; set; }
    public string AbhaNumber { get; set; }
    public string Status { get; set; }
    public string KycStatus { get; set; }
}

//public class Tokens
//{
//    public string Token { get; set; }
//    public int ExpiresIn { get; set; }
//    public string RefreshToken { get; set; }
//    public int RefreshExpiresIn { get; set; }
//}

#endregion

#region Mobile OTP
public class MobileResponseAPI
{
    public string txnId { get; set; }
    public string message { get; set; }
    public string LoginId { get; set; }
    public Profile profile { get; set; }
    public Error_Direct error { get; set; }
}

#endregion