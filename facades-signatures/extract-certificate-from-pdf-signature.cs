// Extract Embedded Certificate from PDF Signature and Save as PFX
//
// Demonstrates how to bind a PDF, locate its digital signatures, extract the embedded PKCS#12
// certificate from the first signature, and write it to a .pfx file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Forms; // required for SignatureName type

class Program
{
    static void Main()
    {
        const string pdfPath = "signed.pdf";
        const string outputPfx = "signature.pfx";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        try
        {
            // Bind the PDF to the signature handler
            using var signature = new PdfFileSignature();
            signature.BindPdf(pdfPath);

            // Verify that the PDF contains at least one signature
            if (!signature.ContainsSignature())
            {
                Console.WriteLine("No signatures found in the PDF.");
                return;
            }

            // Get the list of signature names (SignatureName objects)
            var names = signature.GetSignatureNames(true);
            if (names == null || names.Count == 0)
            {
                Console.WriteLine("No signatures found in the PDF.");
                return;
            }

            // Extract the certificate (PKCS#12 / .pfx) from the first signature using the non‑obsolete overload
            using Stream certStream = signature.ExtractCertificate(names[0]);
            if (certStream == null || certStream.Length == 0)
            {
                Console.WriteLine("The signature does not contain an embedded certificate.");
                return;
            }

            // Save the certificate stream to a .pfx file
            using (FileStream fileStream = File.Create(outputPfx))
            {
                certStream.CopyTo(fileStream);
            }

            Console.WriteLine($"Certificate saved to '{outputPfx}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
