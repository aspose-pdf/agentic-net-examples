using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "signed.pdf";
        const string outputPath = "unsigned.pdf";
        const string signatureName = "Signature1";

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Initialize the PdfFileSignature facade
            PdfFileSignature pdfSignature = new PdfFileSignature();

            // Bind the PDF file to the facade for manipulation
            pdfSignature.BindPdf(inputPath);

            // Remove the signature with the specified name
            pdfSignature.RemoveSignature(signatureName);

            // Save the modified PDF to a new file
            pdfSignature.Save(outputPath);

            Console.WriteLine($"Signature '{signatureName}' removed. Saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}