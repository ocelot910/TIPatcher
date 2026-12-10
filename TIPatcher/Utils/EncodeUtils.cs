using System.Security.Cryptography;
using System.Text;

namespace TIPatcher.Utils
{
    public static class EncodeUtils
    {
        public static Guid EncodeUuidV3(string input)
        {
            byte[] hash = MD5.HashData(Encoding.UTF8.GetBytes(input));

            hash[6] = (byte)((hash[6] & 0x0F) | 0x30);
            hash[8] = (byte)((hash[8] & 0x3F) | 0x80);

            return new Guid(
            [

                hash[3], hash[2], hash[1], hash[0],
            hash[5], hash[4],
            hash[7], hash[6],
            hash[8], hash[9], hash[10], hash[11],
            hash[12], hash[13], hash[14], hash[15]
            ]);
        }
    }
}
