// Set PDF Title and Custom XMP Property
//
// Shows how to assign a title to a PDF document and add a custom XMP metadata property (proj:phase)
// using Aspose.Pdf, then save the file.
//
// Aspose.PDF for .NET 26.11.0 example (Metadata), compile-tested before publishing.

using System;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Create a new PDF document
        using (Document doc = new Document())
        {
            // Add at least one page (required for a valid PDF)
            doc.Pages.Add();

            // Set the PDF document title (DocumentInfo)
            doc.Info.Title = "Draft Version";

            // Register a custom XMP namespace and add the custom property
            // The URI can be any identifier you choose for the namespace.
            doc.Metadata.RegisterNamespaceUri("proj", "http://example.com/proj");
            doc.Metadata["proj:phase"] = "Draft";

            // Save the PDF
            doc.Save("TitlePhaseDraft.pdf");
        }

        Console.WriteLine("PDF saved as 'TitlePhaseDraft.pdf' with title and XMP phase set to Draft.");
    }
}
