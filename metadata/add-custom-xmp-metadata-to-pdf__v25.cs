// Add Custom XMP Metadata to PDF
//
// Demonstrates registering a custom namespace, adding an XMP property (hr:policy="Leave") to a PDF,
// and saving the document using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Metadata), compile-tested before publishing.

using System;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string outputPath = "HRPolicy.pdf";

        // Create a new PDF document and ensure proper disposal
        using (Document doc = new Document())
        {
            // Add a blank page (optional, just to have content)
            doc.Pages.Add();

            // Register the custom namespace prefix "hr"
            doc.Metadata.RegisterNamespaceUri("hr", "http://example.com/hr");

            // Add the custom XMP property hr:policy="Leave"
            doc.Metadata["hr:policy"] = "Leave";

            // Save the PDF (no SaveOptions needed for PDF format)
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with custom XMP entry to '{outputPath}'.");
    }
}