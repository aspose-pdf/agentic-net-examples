// Check PDF for Digital Signature and Output Result to JSON
//
// Loads a PDF, binds it to Aspose.Pdf's signature handler, determines if any digital signatures are
// present, and writes the boolean result to a JSON file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using System.Text.Json;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputJsonPath = "signatureInfo.json";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Bind the PDF file to the signature handler
        PdfFileSignature pdfSignature = new PdfFileSignature();
        pdfSignature.BindPdf(inputPdfPath);

        // Determine whether the PDF contains any digital signatures
        bool containsSignature = pdfSignature.ContainsSignature();

        // Serialize the result to JSON
        var result = new { ContainsSignature = containsSignature };
        string json = JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });

        // Write the JSON output to a file
        File.WriteAllText(outputJsonPath, json);
        Console.WriteLine($"Signature check completed. Result saved to '{outputJsonPath}'.");
    }
}