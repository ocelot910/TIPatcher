using JWT;
using JWT.Algorithms;
using JWT.Serializers;
using System.Buffers.Text;
using System.Security.Cryptography;
using System.Text;
using static TIPatcher.Utils.EncodeUtils;

namespace TIPatcher.Utils
{
    public static class KeygenUtils
    {
        private const string _kid = "abc";
        private const int _issuedAt = 1700000000;
        private const int _expiry = int.MaxValue;
        private const string _accessToken = "aaaaaaaaaaaaaaaaaaaaaaaaaa";
        private const string _refreshToken = "aaaaaaaaaaaaaaaaaaaaaaaaaa";
        private static readonly Guid _guid = Guid.Empty;

        public static string GenerateToken(string machineName, string userName, string claimName)
        {
            string hwUuid = EncodeUuidV3(machineName + userName).ToString();

            Dictionary<string, object> payloadDict =
                new()
                {
                    ["sub"] = _guid,
                    [claimName] = true,
                    ["lic"] = _guid,
                    ["iss"] = "https://edtech.ti.com",
                    ["ibb"] = _issuedAt,
                    ["exp"] = _expiry,
                    ["iat"] = _issuedAt,
                    ["ibe"] = _expiry,
                    ["jti"] = _guid,
                    ["hw"] = hwUuid,
                    ["rfr"] = _expiry
                };

            Dictionary<string, object> additionalHeadersDict = new()
            {
                ["kid"] = _kid
            };

            RSA key = RSA.Create();

            // use key variable twice, as it contains both public and private keys
            IJwtAlgorithm algorithm = new RS256Algorithm(key, key);
            IJsonSerializer jsonSerializer = new SystemTextSerializer();

            IBase64UrlEncoder base64UrlEncoder = new JwtBase64UrlEncoder();
            JwtEncoder encoder = new(algorithm, jsonSerializer, base64UrlEncoder);

            string jwt = encoder.Encode(additionalHeadersDict, payloadDict, null); // key not needed, as encoder already has both the public and private key

            byte[] modulusBytes = key.ExportParameters(true).Modulus ?? throw new Exception("Modulus doesn't exist!");

            string n = Base64Url.EncodeToString(modulusBytes);

            string response =
                $"kty=RSA\ne=AQAB\nkid={_kid}\nn={n}\n" +
                $"license_token={jwt}\n" +
                $"access_token={_accessToken}\n" +
                $"refresh_token={_refreshToken}\n" +
                $"expires_in=25200\nissued_at={_issuedAt}\n" +
                "email=visit ocelot910 on GitHub";

            return Base64Url.EncodeToString(Encoding.UTF8.GetBytes(response));
        }
    }
}
