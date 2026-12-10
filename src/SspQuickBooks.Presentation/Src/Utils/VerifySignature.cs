using System.Security.Cryptography;
using System.Text;

namespace SspQuickBooks.Presentation.Src.Utils;

internal sealed class VerifySignature
{
    // Signs the raw body with the secret and checks it matches the header signature.
    public static bool VerifyXSSPSignature(byte[]? rawBody, string? signatureHeader, string? secret)
    {
        if (string.IsNullOrEmpty(secret) || rawBody is null || rawBody.Length == 0)
            return false;

        byte[] received = Encoding.UTF8.GetBytes(signatureHeader ?? "");
        byte[] hmac = HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), rawBody);
        byte[] expected = Encoding.UTF8.GetBytes(Convert.ToHexStringLower(hmac));

        // CryptographicOperations.FixedTimeEquals compares every pair of bytes
        // and only decides at the end whether they match, so it takes the same
        // time whether the signature is wrong at the first byte or the last.
        // This prevents timing attacks.
        return received.Length == expected.Length
            && CryptographicOperations.FixedTimeEquals(received, expected);
    }
}