// Verify PDF Signature Using PdfFileSignature
//
// Loads a PDF, binds it to a PdfFileSignature object, verifies a signature named "Signature1", and
// writes the verification result to a text file.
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
        const string resultPath = "verify1.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        try
        {
            // Load the PDF for signature operations
            PdfFileSignature pdfSignature = new PdfFileSignature();
            pdfSignature.BindPdf(pdfPath);

            // Verify the signature named "Signature1"
            bool isValid = pdfSignature.VerifySignature("Signature1");

            // Record verification result
            string status = isValid
                ? "Signature1 is valid."
                : "Signature1 is invalid or not found.";
            File.WriteAllText(resultPath, status);
            Console.WriteLine(status);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}