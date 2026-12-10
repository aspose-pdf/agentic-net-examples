// Add Text File to PDF Portfolio with Description
//
// Demonstrates how to create a PDF portfolio, embed a text file into it, set a custom description
// for the embedded file, and save the resulting PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Portfolios), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Paths for the output PDF portfolio and the source text file
        const string outputPdfPath = "portfolio.pdf";
        const string textFilePath  = "notes.txt";

        // Ensure the text file exists; create a simple one if missing
        if (!File.Exists(textFilePath))
        {
            File.WriteAllText(textFilePath, "Sample notes content.");
        }

        // Create a new (empty) PDF document
        using (Document pdfDoc = new Document())
        {
            // Initialise the collection that holds embedded files (portfolio)
            if (pdfDoc.Collection == null)
                pdfDoc.Collection = new Collection();

            // Create a FileSpecification for the text file and set its description to "Notes"
            var fileSpec = new FileSpecification(textFilePath, "Notes")
            {
                // The file content must be supplied as a stream
                Contents = new MemoryStream(File.ReadAllBytes(textFilePath))
            };

            // Add the file specification to the document's collection (portfolio)
            pdfDoc.Collection.Add(fileSpec);

            // Save the PDF portfolio
            pdfDoc.Save(outputPdfPath);
        }

        Console.WriteLine($"Portfolio created: {outputPdfPath}");
    }
}