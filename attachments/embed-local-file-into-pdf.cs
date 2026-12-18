// Embed a Local File into a PDF with Aspose.Pdf
//
// Demonstrates how to create a PDF, embed a local file using FileSpecification, add it to the
// document's EmbeddedFiles collection, and save the result.
//
// Aspose.PDF for .NET 26.12.0 example (Attachments), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath = "output.pdf";      // PDF to create
        const string fileToEmbed = "sample.txt";  // Local file to embed
        const string embeddedName = "sample.txt"; // Name as it will appear in the PDF

        if (!File.Exists(fileToEmbed))
        {
            Console.Error.WriteLine($"File not found: {fileToEmbed}");
            return;
        }

        // Create a new PDF document (add a blank page so the file is not empty)
        using (Document doc = new Document())
        {
            doc.Pages.Add();

            // Create a FileSpecification using the constructor that takes the file path
            // and a description. Then set the display name and optional parameters.
            var fileSpec = new FileSpecification(fileToEmbed, "Embedded file")
            {
                Name = embeddedName
            };
            // Optional: set the modification date of the attachment
            fileSpec.Params.ModDate = DateTime.UtcNow;

            // Add the specification to the document's EmbeddedFiles collection
            doc.EmbeddedFiles.Add(fileSpec);

            // Save the resulting PDF
            doc.Save(pdfPath);
        }

        Console.WriteLine($"PDF with embedded file saved to '{pdfPath}'.");
    }
}
