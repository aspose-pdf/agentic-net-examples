// Create PDF Portfolio with File Attachments
//
// Demonstrates how to build a PDF portfolio using Aspose.Pdf, attach multiple files with
// descriptions, and save the result as a single PDF document.
//
// Aspose.PDF for .NET 26.11.0 example (Portfolios), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Files to be added to the PDF portfolio.
        string[] files = {
            "file1.txt",
            "file2.jpg",
            "file3.docx"
        };

        // Corresponding descriptions for each file.
        string[] descriptions = {
            "Text document containing sample data.",
            "Sample image for the portfolio.",
            "Word document with example content."
        };

        if (files.Length != descriptions.Length)
        {
            Console.Error.WriteLine("The number of files and descriptions must match.");
            return;
        }

        // Create a new PDF document that will act as a portfolio.
        using (Document portfolioDoc = new Document())
        {
            // Initialise the Collection (portfolio) if it hasn't been created yet.
            if (portfolioDoc.Collection == null)
                portfolioDoc.Collection = new Collection();

            for (int i = 0; i < files.Length; i++)
            {
                string filePath = files[i];
                string description = descriptions[i];

                if (!File.Exists(filePath))
                {
                    Console.Error.WriteLine($"File not found: {filePath}");
                    continue; // Skip missing files but continue with others.
                }

                // Create a FileSpecification for the attachment.
                var fileSpec = new FileSpecification(filePath, description)
                {
                    // Load the file contents into a memory stream.
                    Contents = new MemoryStream(File.ReadAllBytes(filePath))
                };

                // Add the file specification to the portfolio collection.
                portfolioDoc.Collection.Add(fileSpec);
            }

            // Save the resulting PDF portfolio.
            portfolioDoc.Save("output.pdf");
        }

        Console.WriteLine("PDF portfolio created and saved as 'output.pdf'.");
    }
}
