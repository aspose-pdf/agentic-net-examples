// Add File to PDF Portfolio and Extract Its Description
//
// Demonstrates how to embed a file into a PDF portfolio using Aspose.Pdf, assign a description, and
// then read that description back and write it to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Portfolios), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath = "portfolio.pdf";
        const string fileToAdd = "sample.txt";
        const string descriptionOutput = "description.txt";

        // Verify the file to be added exists
        if (!File.Exists(fileToAdd))
        {
            Console.Error.WriteLine($"File not found: {fileToAdd}");
            return;
        }

        // ---------- Create a PDF portfolio and add the file ----------
        using (Document doc = new Document())
        {
            // Initialise the collection that holds embedded files (portfolio)
            doc.Collection = new Collection();

            // Create a FileSpecification for the external file with a description
            var fileSpec = new FileSpecification(fileToAdd, "Sample description for the embedded file")
            {
                // Load the file contents into a stream
                Contents = new MemoryStream(File.ReadAllBytes(fileToAdd))
            };

            // Add the specification to the portfolio collection
            doc.Collection.Add(fileSpec);

            // Save the PDF containing the portfolio
            doc.Save(pdfPath);
        }

        // ---------- Open the PDF, read the Description, write it out ----------
        using (Document doc = new Document(pdfPath))
        {
            // Ensure the portfolio actually contains files
            if (doc.Collection != null && doc.Collection.Count > 0)
            {
                // Read the Description of the first embedded file
                FileSpecification firstFile = doc.Collection[0];
                string description = firstFile.Description ?? string.Empty;

                // Write the description to a text file
                File.WriteAllText(descriptionOutput, description);
                Console.WriteLine($"Description written to '{descriptionOutput}'.");
            }
            else
            {
                Console.Error.WriteLine("The PDF portfolio does not contain any files.");
            }
        }
    }
}
