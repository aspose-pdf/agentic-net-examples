// Check PDF for Digital Signature
//
// Shows how to bind a PDF with PdfFileSignature, use ContainsSignature to detect any digital
// signatures, and write the result to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputTxt = "presence.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        try
        {
            // PdfFileSignature is a Facade class; it does not implement IDisposable.
            PdfFileSignature signatureHandler = new PdfFileSignature();

            // Bind the PDF file to the signature handler.
            signatureHandler.BindPdf(pdfPath);

            // Check whether the PDF contains any digital signatures.
            bool hasSignature = signatureHandler.ContainsSignature();

            // Write the result to a text file.
            string result = hasSignature ? "Signature present" : "No signature";
            File.WriteAllText(outputTxt, result);

            Console.WriteLine($"Signature check completed. Result written to '{outputTxt}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}