using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Pkcs;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.X509;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.Remoting.Contexts;
using System.Security.Cryptography.X509Certificates;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace InvoiceCancellation
{
    internal class Program
    {
        static void Main(string[] args)
        {
			try
			{
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                BasicHttpBinding binding = new BasicHttpBinding();
                binding.Security.Mode = BasicHttpSecurityMode.Transport;
                EndpointAddress address = new EndpointAddress("https://app.foliosdigitalespac.com/WSTimbrado33Test/WSCFDI33.svc?WSDL");
                FoliosDigitales.WSCFDI33Client stampedService = new FoliosDigitales.WSCFDI33Client(binding, address);
                FoliosDigitales.RespuestaCancelacion serviceResponse = new FoliosDigitales.RespuestaCancelacion();

                string pwdCancellation = "12345678a";

                X509Certificate2 cert = new X509Certificate2("\\\\Rcimex-tsttasks\\ebapdf\\Invoices\\Config\\22\\CertificadoFirmadoPM.cer");
                byte[] pfxBytes = cert.Export(X509ContentType.Pfx, pwdCancellation);
                // Convertir a Base64
                string base64Pfx = System.Convert.ToBase64String(pfxBytes);

                // Leer certificado (.cer DER)
                X509CertificateParser parser = new X509CertificateParser();
                Org.BouncyCastle.X509.X509Certificate certificado;

                using (FileStream fs = File.OpenRead("\\\\Rcimex-tsttasks\\ebapdf\\Invoices\\Config\\22\\CertificadoFirmadoPM.cer"))
                {
                    certificado = parser.ReadCertificate(fs);
                }

                // Leer llave privada (.key DER PKCS8)
                AsymmetricKeyParameter privateKey;
                string passwordKey = "12345678a";
                using (FileStream fs = File.OpenRead("\\\\Rcimex-tsttasks\\ebapdf\\Invoices\\Config\\22\\LlavePkcs8PM.key"))
                {
                    privateKey = PrivateKeyFactory.DecryptKey(passwordKey.ToCharArray(), fs);
                }

                // Crear almacén PKCS12 (PFX)
                Pkcs12Store store = new Pkcs12Store();

                X509CertificateEntry certEntry = new X509CertificateEntry(certificado);

                store.SetCertificateEntry("Certificado", certEntry);
                store.SetKeyEntry("Llave", new AsymmetricKeyEntry(privateKey), new[] { certEntry });

                string passwordPfx = "12345678a";
                byte[] datos = null;
                using (MemoryStream ms = new MemoryStream())
                {
                    store.Save(ms, passwordPfx.ToCharArray(), new SecureRandom());
                    datos = ms.ToArray();
                }
                string base64 = Convert.ToBase64String(datos);

                List<FoliosDigitales.DetalleCFDICancelacion> cfdis = new List<FoliosDigitales.DetalleCFDICancelacion>();
                FoliosDigitales.DetalleCFDICancelacion uuidToCancel = new FoliosDigitales.DetalleCFDICancelacion();
                uuidToCancel.UUID = "C8793E99-7E57-7E57-7E57-C9872BC3B0F1";
                uuidToCancel.Motivo = "02";
                uuidToCancel.RFCReceptor = "XEXX010101000";
                uuidToCancel.Total = 10550.00M;
                
                //if (_request.CancellationRequest.Reason == "01")
                //    uuidToCancel.FolioSustitucion = _request.CancellationRequest.PreviuosDocument;

                cfdis.Add(uuidToCancel);

                //serviceResponse = stampedService.CancelarCFDI("VCS050111D33", "contRa$3na", "TES030201001", cfdis.ToArray(), base64Pfx, pwdCancellation);
                serviceResponse = stampedService.CancelarCFDI("VCS050111D33", "contRa$3na", "TES030201001", cfdis.ToArray(), base64, pwdCancellation);
                if (serviceResponse.OperacionExitosa == false)
                {
                    if (serviceResponse.DetallesCancelacion == null)
                    {
                        Console.WriteLine(serviceResponse.MensajeError);
                    }
                    else
                    {
                        foreach (FoliosDigitales.DetalleCancelacion cancellationDetail in serviceResponse.DetallesCancelacion)
                        {
                            Console.WriteLine($"Code: {cancellationDetail.CodigoResultado} {cancellationDetail.MensajeResultado}");
                        }
                    }
                }
                else
                {
                    string directory = "\\\\rcimex-tsttasks\\ebapdf\\Invoices\\22\\TEST\\";
                    XmlDocument cancellationAccuse = new XmlDocument();
                    cancellationAccuse.LoadXml(serviceResponse.XMLAcuse);
                    cancellationAccuse.Save($"{directory}\\{uuidToCancel.UUID}_CANCELLATION_ACCUSE.xml");
                }
            }
            catch (Exception exception)
			{
                Console.WriteLine(exception.ToString());
			}

            Console.ReadKey();

        }
    }
}
