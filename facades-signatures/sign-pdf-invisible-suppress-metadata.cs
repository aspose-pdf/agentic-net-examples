// Sign PDF Invisibly and Suppress Metadata
//
// Loads a PDF, binds it to PdfFileSignature, creates a PKCS#7 certificate, adds an invisible
// digital signature while suppressing Reason, Location, and ContactInfo fields, and saves the
// signed document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputPdf = "signed_output.pdf";
        const string certPath = "certificate.pfx"; // PKCS#12 certificate file
        const string certPassword = ""; // empty password if none; adjust as needed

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

        // Load the PDF document
        using (Document pdfDoc = new Document(inputPdf))
        {
            // Create the signature handler (does not implement IDisposable)
            PdfFileSignature signature = new PdfFileSignature();
            signature.BindPdf(pdfDoc);

            // Prepare the PKCS7 certificate object
            PKCS7 pkcs = new PKCS7(certPath, certPassword);

            // An invisible signature does not need a visible rectangle; however the overload
            // requires a System.Drawing.Rectangle, so we pass an empty one (zero‑size).
            System.Drawing.Rectangle emptyRect = new System.Drawing.Rectangle(0, 0, 0, 0);

            // Sign the document using positional arguments (named arguments are not
            // recognised by the overload in the version of Aspose.Pdf being used).
            // Empty strings for reason, contactInfo and location suppress those fields.
            signature.Sign(
                1,          // page number (1‑based)
                "",        // reason (empty to suppress)
                "",        // contact info (empty to suppress)
                "",        // location (empty to suppress)
                false,      // visible flag – false for invisible signature
                emptyRect,  // rectangle – required even for invisible signatures
                pkcs);      // PKCS7 certificate

            // Save the signed PDF
            pdfDoc.Save(outputPdf);
        }

        Console.WriteLine($"Signed PDF saved to '{outputPdf}'.");
    }
}
