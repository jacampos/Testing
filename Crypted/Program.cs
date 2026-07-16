using Org.BouncyCastle.Bcpg.OpenPgp;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Security;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crypted
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //string publicKeyFile = "public.asc";
            //string privateKeyFile = "private.asc";
            //string passphrase = "MiClaveSegura123";

            //// 1. Generar par de llaves PGP (RSA 4096)
            //GenerateKeyPair(publicKeyFile, privateKeyFile, passphrase);

            //// 2. Cifrar archivo con clave pública
            //EncryptFile("archivo.txt", "archivo_cifrado.pgp", publicKeyFile);

            //// 3. Descifrar archivo con clave privada
            //DecryptFile("archivo_cifrado.pgp", "archivo_descifrado.txt", privateKeyFile, passphrase);

            //Console.WriteLine("Proceso PGP completado.");
        }

        //static void GenerateKeyPair(string publicKeyFile, string privateKeyFile, string passphrase)
        //{
        //    var rsa = GeneratorUtilities.GetKeyPairGenerator("RSA");
        //    rsa.Init(new KeyGenerationParameters(new SecureRandom(), 4096));
        //    var keyPair = rsa.GenerateKeyPair();

        //    using (Stream pubOut = File.Create(publicKeyFile))
        //    using (Stream privOut = File.Create(privateKeyFile))
        //    {
        //        PgpKeyRingGenerator krGen = new PgpKeyRingGenerator(
        //            PgpSignature.DefaultCertification,
        //            keyPair,
        //            "Antonio <antonio@example.com>",
        //            SymmetricKeyAlgorithmTag.Aes256,
        //            passphrase.ToCharArray(),
        //            true,
        //            null,
        //            null,
        //            new SecureRandom()
        //        );

        //        krGen.GeneratePublicKeyRing().Encode(pubOut);
        //        krGen.GenerateSecretKeyRing().Encode(privOut);
        //    }
        //}

        //static void EncryptFile(string inputFile, string outputFile, string publicKeyFile)
        //{
        //    using (Stream publicKeyStream = File.OpenRead(publicKeyFile))
        //    using (Stream outputStream = File.Create(outputFile))
        //    {
        //        PgpEncryptionKeys encryptionKeys = new PgpEncryptionKeys(publicKeyStream);
        //        PgpEncrypt encryptor = new PgpEncrypt(encryptionKeys);
        //        encryptor.EncryptFile(outputStream, inputFile);
        //    }
        //}

        //static void DecryptFile(string inputFile, string outputFile, string privateKeyFile, string passphrase)
        //{
        //    using (Stream inputStream = File.OpenRead(inputFile))
        //    using (Stream privateKeyStream = File.OpenRead(privateKeyFile))
        //    using (Stream outputStream = File.Create(outputFile))
        //    {
        //        PgpDecrypt decryptor = new PgpDecrypt(privateKeyStream, passphrase);
        //        decryptor.DecryptFile(inputStream, outputStream);
        //    }
        //}
    }
}
