// Remove a PDF Signature While Preserving Its Field
//
// Demonstrates how to load a PDF with PdfFileSignature, delete a specific signature while keeping
// the empty signature field, list the remaining signature fields, and save the updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const string signatureToRemove = "Signature15";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfFileSignature implements IDisposable, so wrap it in a using block.
        using (PdfFileSignature pdfSignature = new PdfFileSignature())
        {
            // Load the PDF document.
            pdfSignature.BindPdf(inputPath);

            // Remove the specified signature while preserving the empty signature field.
            // Use the overload that accepts a string name directly.
            pdfSignature.RemoveSignature(signatureToRemove, true);

            // Retrieve the names of the remaining signature fields.
            var remainingSignatures = pdfSignature.GetSignatureNames(); // IList<SignatureName>

            Console.WriteLine("Remaining signature fields:");
            foreach (var name in remainingSignatures)
            {
                // SignatureName.ToString() returns the field name.
                Console.WriteLine($"- {name}");
            }

            // Save the modified PDF.
            pdfSignature.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
