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
