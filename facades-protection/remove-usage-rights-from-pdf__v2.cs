// Remove Usage Rights from PDF using PdfFileSignature
//
// Demonstrates how to load a PDF, check for embedded usage rights, remove them if present, and save
// the updated document using Aspose.Pdf's PdfFileSignature facade.
//
// Aspose.PDF for .NET 26.11.0 example (Facades protection), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "updated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Use a using block to ensure resources are released
            using (PdfFileSignature signature = new PdfFileSignature())
            {
                // Bind the PDF file to the signature facade
                signature.BindPdf(inputPath);

                // ContainsUsageRights is a method, not a property – invoke it
                bool hasUsageRights = signature.ContainsUsageRights();
                Console.WriteLine($"Contains usage rights: {hasUsageRights}");

                // Remove usage rights if they exist
                if (hasUsageRights)
                {
                    signature.RemoveUsageRights();
                    Console.WriteLine("Usage rights removed.");
                }
                else
                {
                    Console.WriteLine("No usage rights to remove.");
                }

                // Save the modified PDF
                signature.Save(outputPath);
                Console.WriteLine($"Updated PDF saved to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
