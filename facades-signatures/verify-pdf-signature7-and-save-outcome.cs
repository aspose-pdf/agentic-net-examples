// Verify a Specific PDF Signature and Save Result
//
// Loads a PDF, binds it to the PdfFileSignature facade, verifies the signature named "Signature7",
// and writes the verification result to a text file.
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
        const string outcomePath = "outcome7.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        try
        {
            // Load the PDF into the signature facade
            PdfFileSignature signature = new PdfFileSignature();
            signature.BindPdf(pdfPath);

            // Verify the signature named "Signature7"
            bool isValid = signature.VerifySignature("Signature7");

            // Store the verification outcome
            File.WriteAllText(outcomePath, isValid.ToString());

            Console.WriteLine($"Verification result written to {outcomePath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}