// Create PDF Portfolio with Embedded File and Unicode Name
//
// Demonstrates how to create a PDF portfolio, embed a file with a description and a Unicode display
// name, and save the resulting PDF using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Portfolios), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string outputPdf = "portfolio.pdf";
        const string fileToEmbed = "example.txt";

        // Ensure the file to embed exists; create a simple placeholder if needed.
        if (!File.Exists(fileToEmbed))
        {
            File.WriteAllText(fileToEmbed, "This is a sample file embedded in the PDF portfolio.");
        }

        // Create a new PDF document and add the file to its portfolio.
        using (Document doc = new Document())
        {
            // Build a FileSpecification for the attachment.
            var fileSpec = new FileSpecification(fileToEmbed, "Sample file description")
            {
                // Unicode display name for the embedded file.
                UnicodeName = "例子.txt",
                // Provide the file contents as a stream.
                Contents = new MemoryStream(File.ReadAllBytes(fileToEmbed))
            };

            // Add the specification to the document's embedded files collection.
            doc.EmbeddedFiles.Add(fileSpec);

            // Save the resulting PDF.
            doc.Save(outputPdf);
        }

        Console.WriteLine($"Portfolio PDF created at '{outputPdf}'.");
    }
}
