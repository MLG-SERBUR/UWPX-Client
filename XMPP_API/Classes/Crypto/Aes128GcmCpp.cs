using Windows.Security.Cryptography;
using Windows.Security.Cryptography.Core;
using Windows.Storage.Streams;

namespace XMPP_API.Classes.Crypto
{
    public class Aes128GcmCpp
    {
        //--------------------------------------------------------Attributes:-----------------------------------------------------------------\\
        #region --Attributes--
        private const int KEY_SIZE_BYTES = 16;

        public byte[] key;
        public byte[] iv;
        public byte[] authTag;

        #endregion
        //--------------------------------------------------------Constructor:----------------------------------------------------------------\\
        #region --Constructors--
        public Aes128GcmCpp()
        {
            key = null;
            iv = null;
            authTag = null;
        }

        #endregion
        //--------------------------------------------------------Misc Methods:---------------------------------------------------------------\\
        #region --Misc Methods (Public)--
        public byte[] encrypt(in byte[] data)
        {
            EncryptedAndAuthenticatedData result = CryptographicEngine.EncryptAndAuthenticate(
                CreateKey(), CryptographicBuffer.CreateFromByteArray(data),
                CryptographicBuffer.CreateFromByteArray(iv), null);
            CryptographicBuffer.CopyToByteArray(result.AuthenticationTag, out authTag);
            CryptographicBuffer.CopyToByteArray(result.EncryptedData, out byte[] ciphertext);
            return ciphertext;
        }

        public byte[] decrypt(in byte[] ciphertext)
        {
            IBuffer data = CryptographicEngine.DecryptAndAuthenticate(
                CreateKey(), CryptographicBuffer.CreateFromByteArray(ciphertext),
                CryptographicBuffer.CreateFromByteArray(iv),
                CryptographicBuffer.CreateFromByteArray(authTag), null);
            CryptographicBuffer.CopyToByteArray(data, out byte[] result);
            return result;
        }

        /// <summary>
        /// Generates a 16 byte symmetric AES key.
        /// </summary>
        public void generateKey()
        {
            CryptoUtils.nextBytesSecureRandom(out key, KEY_SIZE_BYTES);
        }

        /// <summary>
        /// Generates a 12 byte iv.
        /// </summary>
        public void generateIv()
        {
            CryptoUtils.nextBytesSecureRandom(out iv, 12);
        }

        #endregion

        #region --Misc Methods (Private)--
        private CryptographicKey CreateKey()
        {
            SymmetricKeyAlgorithmProvider provider = SymmetricKeyAlgorithmProvider.OpenAlgorithm(SymmetricAlgorithmNames.AesGcm);
            return provider.CreateSymmetricKey(CryptographicBuffer.CreateFromByteArray(key));
        }

        #endregion
    }
}
