// Remove PDF Signature While Preserving Its Field
//
// Demonstrates how to bind an existing PDF, remove a specific digital signature while keeping the
// empty signature field, and save the updated document using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";
        const string signatureName = "Signature2";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfFileSignature does NOT implement IDisposable, so no using block is needed.
        PdfFileSignature pdfSignature = new PdfFileSignature();

        // Bind the existing PDF document.
        pdfSignature.BindPdf(inputPath);

        // Remove the specified signature but keep its signature field.
        // The second argument (true) tells Aspose.Pdf to preserve the empty field.
        pdfSignature.RemoveSignature(signatureName, true);

        // Save the modified PDF.
        pdfSignature.Save(outputPath);

        Console.WriteLine($"Signature '{signatureName}' removed (field preserved). Saved to '{outputPath}'.");
    }
}