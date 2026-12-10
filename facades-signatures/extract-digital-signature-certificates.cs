// Extract Digital Signature Certificates from PDF
//
// Loads a signed PDF, iterates over all digital signature fields, extracts each embedded X.509
// certificate and saves it as a PFX file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography.X509Certificates;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "signed_document.pdf";
        const string outputDir = "ExtractedCertificates";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        Directory.CreateDirectory(outputDir);

        // PdfFileSignature implements IDisposable, so wrap it in a using block.
        using (PdfFileSignature pdfSignature = new PdfFileSignature())
        {
            // Bind the PDF file to the signature handler.
            pdfSignature.BindPdf(inputPdf);

            // Retrieve all signature field names present in the document.
            IList<SignatureName> signatureNames = pdfSignature.GetSignatureNames();

            if (signatureNames == null || signatureNames.Count == 0)
            {
                Console.WriteLine("No digital signatures found in the PDF.");
                return;
            }

            foreach (SignatureName sigName in signatureNames)
            {
                try
                {
                    // Extract the certificate associated with the current signature.
                    // The overload returns a Stream containing the raw certificate bytes.
                    using (Stream certStream = pdfSignature.ExtractCertificate(sigName))
                    {
                        if (certStream == null)
                        {
                            Console.WriteLine($"Signature '{sigName}' does not contain a certificate.");
                            continue;
                        }

                        // Read the stream into a byte array.
                        using (MemoryStream ms = new MemoryStream())
                        {
                            certStream.CopyTo(ms);
                            byte[] certBytes = ms.ToArray();

                            // Create an X509Certificate2 instance from the raw bytes.
                            X509Certificate2 cert = new X509Certificate2(certBytes);

                            // Export the certificate as a PFX (PKCS#12) blob.
                            // An empty password is used; modify as needed for security.
                            byte[] pfxData = cert.Export(X509ContentType.Pfx, string.Empty);

                            // Build a safe file name for the output PFX.
                            string rawName = sigName.ToString();
                            string safeName = string.Concat(rawName.Split(Path.GetInvalidFileNameChars()));
                            string pfxPath = Path.Combine(outputDir, $"{safeName}.pfx");

                            File.WriteAllBytes(pfxPath, pfxData);
                            Console.WriteLine($"Extracted certificate from signature '{sigName}' to '{pfxPath}'.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"Error processing signature '{sigName}': {ex.Message}");
                }
            }
        }
    }
}
