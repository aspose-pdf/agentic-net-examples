using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const string signatureName = "Signature10";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Create the PdfFileSignature facade
        PdfFileSignature pdfSignature = new PdfFileSignature();

        // Bind the PDF document to the signature object
        pdfSignature.BindPdf(inputPath);

        // Remove the signature named "Signature10" but keep its field (deleteSignatureField = false)
        pdfSignature.RemoveSignature(signatureName, false);

        // Save the modified PDF
        pdfSignature.Save(outputPath);

        Console.WriteLine($"Signature '{signatureName}' removed (field retained). Saved to '{outputPath}'.");
    }
}