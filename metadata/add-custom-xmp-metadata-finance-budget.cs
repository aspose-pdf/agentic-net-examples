// Add Custom XMP Metadata (finance:budget) to PDF
//
// Demonstrates how to register a custom XMP namespace, set a custom XMP property (finance:budget),
// and save the PDF using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Metadata), compile-tested before publishing.

using System;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string outputPath = "FinanceBudget.pdf";

        // Create a new PDF document
        using (Document doc = new Document())
        {
            // Add a blank page (required for a valid PDF file)
            doc.Pages.Add();

            // Register a custom XMP namespace with the prefix "finance"
            doc.Metadata.RegisterNamespaceUri("finance", "http://example.com/finance");

            // Set the custom XMP property finance:budget to "75000"
            doc.Metadata["finance:budget"] = "75000";

            // Save the PDF with the custom XMP entry
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with custom XMP entry to '{outputPath}'.");
    }
}
