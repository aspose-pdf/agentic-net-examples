// Sign PDF with PKCS7 and Empty Reason/Location
//
// Demonstrates loading a PDF, binding it to PdfFileSignature, creating a PKCS7 signature with empty
// Reason and Location fields, and saving the signed document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Forms; // PKCS7 lives here

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputPdf = "signed_output.pdf";
        const string certPath = "certificate.pfx";
        const string certPassword = "password";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }
        if (!File.Exists(certPath))
        {
            Console.Error.WriteLine($"Certificate file not found: {certPath}");
            return;
        }

        // Create the Facade signer.
        using (PdfFileSignature signer = new PdfFileSignature())
        {
            // Bind the PDF to be signed.
            signer.BindPdf(inputPdf);

            // Create a PKCS7 signature object – the certificate and password are supplied via the constructor.
            PKCS7 pkcs = new PKCS7(certPath, certPassword)
            {
                // Empty strings suppress the appearance text for Reason and Location.
                Reason = string.Empty,
                Location = string.Empty,
                ContactInfo = string.Empty // optional, also empty
            };

            // Sign the document. The overload that takes (outputPath, PKCS7) is the simplest when no visible appearance is required.
            signer.Sign(outputPdf, pkcs);

            // Close releases any internal resources (optional when using "using").
            signer.Close();
        }

        Console.WriteLine($"Signed PDF saved to '{outputPdf}'.");
    }
}
