// Verify PDF Signature14 Using PdfFileSignature
//
// Loads a PDF document, binds it to a PdfFileSignature object, verifies the signature named
// "Signature14", and writes the verification result to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputTxt = "verify14.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdf))
        {
            // Create a PdfFileSignature object (does not implement IDisposable)
            PdfFileSignature pdfSignature = new PdfFileSignature();

            // Bind the loaded document to the signature handler
            pdfSignature.BindPdf(doc);

            // Verify the signature named "Signature14"
            bool isValid = pdfSignature.VerifySignature("Signature14");

            // Write verification result to a text file
            string resultText = $"Signature14 verification result: {isValid}";
            File.WriteAllText(outputTxt, resultText);
        }

        Console.WriteLine($"Verification result written to '{outputTxt}'.");
    }
}