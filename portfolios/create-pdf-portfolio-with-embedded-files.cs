// Create PDF Portfolio with Embedded Files and Descriptions
//
// Demonstrates how to build a PDF portfolio, embed multiple files with distinct descriptions, and
// save the result as a single PDF document.
//
// Aspose.PDF for .NET 26.11.0 example (Portfolios), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Files to be added to the portfolio and their descriptions
        string[] filePaths = { "file1.txt", "file2.jpg", "file3.docx" };
        string[] descriptions = { "Text document description", "Image description", "Word document description" };

        // Ensure all files exist before proceeding
        for (int i = 0; i < filePaths.Length; i++)
        {
            if (!File.Exists(filePaths[i]))
            {
                Console.Error.WriteLine($"File not found: {filePaths[i]}");
                return;
            }
        }

        // Create a new PDF document and add the files as a portfolio using Document.Collection
        using (Document pdf = new Document())
        {
            // Initialise the collection that holds embedded files (portfolio)
            pdf.Collection = new Collection();

            for (int i = 0; i < filePaths.Length; i++)
            {
                // Create a FileSpecification for each file with its distinct description
                var fileSpec = new FileSpecification(filePaths[i], descriptions[i])
                {
                    // Load the file content into a memory stream
                    Contents = new MemoryStream(File.ReadAllBytes(filePaths[i]))
                };

                // Add the specification to the portfolio collection
                pdf.Collection.Add(fileSpec);
            }

            // Save the resulting PDF portfolio
            pdf.Save("output.pdf");
        }

        Console.WriteLine("Portfolio PDF created successfully: output.pdf");
    }
}
