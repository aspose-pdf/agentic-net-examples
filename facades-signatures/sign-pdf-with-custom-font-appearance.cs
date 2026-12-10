// Sign PDF with Custom Font Appearance using Aspose.Pdf
//
// Demonstrates how to load a PDF, register a custom TrueType font, configure a custom signature
// appearance, and apply a PKCS7 digital signature using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Text;          // FontRepository, SimpleFontSubstitution, Font
using Aspose.Pdf.Forms;        // PKCS7, SignatureCustomAppearance

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputPdf = "signed_output.pdf";
        const string certPath = "certificate.pfx";
        const string certPassword = "password";
        const string customFontPath = "customfont.ttf";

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
        if (!File.Exists(customFontPath))
        {
            Console.Error.WriteLine($"Font file not found: {customFontPath}");
            return;
        }

        // Bind the PDF to the signature handler
        PdfFileSignature pdfSignature = new PdfFileSignature();
        pdfSignature.BindPdf(inputPdf);

        // Register custom font (new API uses Substitutions)
        string fontName = Path.GetFileNameWithoutExtension(customFontPath);
        FontRepository.Substitutions.Add(new SimpleFontSubstitution(fontName, customFontPath));
        Aspose.Pdf.Text.Font customFont = FontRepository.FindFont(fontName);

        // Create and configure custom appearance
        SignatureCustomAppearance appearance = new SignatureCustomAppearance
        {
            FontFamilyName = fontName,          // use the custom font family
            FontSize = 10,
            ShowReason = true,
            ShowLocation = true,
            ShowContactInfo = true,
            ReasonLabel = "Reason",
            LocationLabel = "Location",
            ContactInfoLabel = "Contact"
        };

        // Create PKCS7 signature object, assign appearance and basic properties
        PKCS7 pkcs7 = new PKCS7(certPath, certPassword)
        {
            Reason = "Approved",
            Location = "New York, USA",
            ContactInfo = "contact@example.com",
            CustomAppearance = appearance
        };

        // Sign the PDF and save the result
        pdfSignature.Sign(outputPdf, pkcs7);

        Console.WriteLine($"PDF signed and saved to '{outputPdf}'.");
    }
}
