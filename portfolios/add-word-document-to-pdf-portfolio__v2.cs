// Add Word Document to PDF Portfolio with Description
//
// Shows how to create a new PDF Portfolio, attach a Word file as a portfolio entry, set its
// description, and save the portfolio.
//
// Aspose.PDF for .NET 26.11.0 example (Portfolios), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string wordPath = "plan.docx";      // source Word document
        const string outputPath = "portfolio.pdf"; // resulting PDF Portfolio

        // Verify the Word file exists
        if (!File.Exists(wordPath))
        {
            Console.Error.WriteLine($"Word file not found: {wordPath}");
            return;
        }

        // Create a new (empty) PDF document
        using (Document pdfDoc = new Document())
        {
            // Initialise the collection that holds portfolio attachments
            if (pdfDoc.Collection == null)
                pdfDoc.Collection = new Collection();

            // Build a FileSpecification for the Word file and set its description
            var fileSpec = new FileSpecification(wordPath, "Project Plan")
            {
                // The file content must be supplied as a stream
                Contents = new MemoryStream(File.ReadAllBytes(wordPath))
            };

            // Add the specification to the portfolio collection
            pdfDoc.Collection.Add(fileSpec);

            // Save the PDF Portfolio
            pdfDoc.Save(outputPath);
        }

        Console.WriteLine($"PDF Portfolio created at '{outputPath}'.");
    }
}
