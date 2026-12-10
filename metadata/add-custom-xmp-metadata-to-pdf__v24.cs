// Add Custom XMP Metadata Entry to PDF
//
// Shows how to register a custom namespace and add a custom XMP metadata entry (proj:budget) to a
// PDF document using Aspose.Pdf, then save the file.
//
// Aspose.PDF for .NET 26.11.0 example (Metadata), compile-tested before publishing.

using System;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string outputPath = "ProjectBudgetMetadata.pdf";

        // Create a new PDF document and ensure it has at least one page
        using (Document doc = new Document())
        {
            doc.Pages.Add();

            // Register a custom namespace with prefix "proj"
            doc.Metadata.RegisterNamespaceUri("proj", "http://example.com/proj");

            // Add the custom XMP entry proj:budget = "50000"
            doc.Metadata["proj:budget"] = "50000";

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}