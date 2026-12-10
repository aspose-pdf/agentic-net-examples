// Extract and Save PDF Signature Certificates
//
// Demonstrates how to bind a PDF with Aspose.Pdf.Facades.PdfFileSignature, enumerate all digital
// signatures, extract each signature's X509 certificate, and save the certificates to files.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using System.Security.Cryptography.X509Certificates;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Forms;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        const string inputPdf = "signed.pdf";
        const string outputDir = "Certificates";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        // Ensure the output folder exists
        Directory.CreateDirectory(outputDir);

        // Bind the PDF document to the signature handler
        var pdfSignature = new PdfFileSignature();
        pdfSignature.BindPdf(inputPdf);

        // Retrieve all signature names present in the document
        IList<SignatureName> signatureNames = pdfSignature.GetSignatureNames();

        if (signatureNames == null || signatureNames.Count == 0)
        {
            Console.WriteLine("No signatures found in the PDF.");
            pdfSignature.Close();
            return;
        }

        // Iterate over each signature, extract its certificate, and save it
        foreach (SignatureName sigName in signatureNames)
        {
            // Extract the certificate as a stream (new API)
            using Stream certStream = pdfSignature.ExtractCertificate(sigName);
            if (certStream != null && certStream.Length > 0)
            {
                // Load X509Certificate2 from the stream
                using var ms = new MemoryStream();
                certStream.CopyTo(ms);
                var cert = new X509Certificate2(ms.ToArray());

                // Export the certificate in DER format and write to a .cer file
                byte[] certBytes = cert.Export(X509ContentType.Cert);
                string certPath = Path.Combine(outputDir, $"{sigName.Name}.cer");
                File.WriteAllBytes(certPath, certBytes);
                Console.WriteLine($"Certificate for signature '{sigName.Name}' saved to '{certPath}'.");
            }
            else
            {
                Console.WriteLine($"No certificate found for signature '{sigName.Name}'.");
            }
        }

        pdfSignature.Close();
    }
}
