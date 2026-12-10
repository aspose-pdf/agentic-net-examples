// Sign PDF with Custom DateTime Format
//
// Demonstrates how to bind a PDF, configure a custom date/time format for the signature appearance,
// apply a visible digital signature, and save the signed document using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputPdf = "signed_output.pdf";
        const string certPath = "certificate.pfx";
        const string certPassword = "certPassword";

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

        try
        {
            // Bind the PDF that will be signed
            using (PdfFileSignature pdfSignature = new PdfFileSignature())
            {
                pdfSignature.BindPdf(inputPdf);

                // Create a PKCS7 signature object (the actual signature implementation)
                PKCS7 pkcs7 = new PKCS7(certPath, certPassword)
                {
                    // Suppress default text – you can leave these empty or set your own values
                    Reason = string.Empty,
                    Location = string.Empty,
                    ContactInfo = string.Empty,
                    // Custom appearance – only the DateTime format is required for this task
                    CustomAppearance = new SignatureCustomAppearance
                    {
                        DateTimeFormat = "yyyy-MM-dd HH:mm:ss"
                    }
                };

                // Define where the visible signature will be placed (page 1, arbitrary rectangle)
                // Adjust the rectangle values as needed for your document layout.
                Rectangle rect = new Rectangle(100, 100, 200, 50); // x, y, width, height

                // Sign the document. The overload signs the bound PDF and keeps the result in memory.
                // The last parameter (true) makes the signature visible using the rectangle defined above.
                pdfSignature.Sign(1, pkcs7.Reason, pkcs7.ContactInfo, pkcs7.Location, true, rect, pkcs7);

                // Save the signed PDF to the desired output path
                pdfSignature.Save(outputPdf);
            }

            Console.WriteLine($"PDF signed successfully: {outputPdf}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error signing PDF: {ex.Message}");
        }
    }
}
