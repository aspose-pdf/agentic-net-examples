// Create PDF Portfolio, Embed File with Empty Description, and Extract Files
//
// Demonstrates how to create a PDF portfolio, add an embedded file with an empty description, save
// the document, and then extract all embedded files from the portfolio.
//
// Aspose.PDF for .NET 26.11.0 example (Portfolios), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Paths
        const string fileToEmbed = "sample.txt";
        const string portfolioPath = "portfolio.pdf";
        const string extractFolder = "extracted";

        // Ensure a file exists to embed
        if (!File.Exists(fileToEmbed))
        {
            File.WriteAllText(fileToEmbed, "Sample content");
        }

        // Create a PDF and add the file to its portfolio with an empty description
        using (Document doc = new Document())
        {
            // Add a blank page (optional, portfolio works without pages)
            doc.Pages.Add();

            // Initialise the collection if it is null
            if (doc.Collection == null)
                doc.Collection = new Collection();

            // Create a FileSpecification for the file to embed (empty description)
            var fileSpec = new FileSpecification(fileToEmbed, string.Empty)
            {
                // Load the file bytes into a stream for the specification
                Contents = new MemoryStream(File.ReadAllBytes(fileToEmbed))
            };

            // Add the specification to the document's collection (portfolio)
            doc.Collection.Add(fileSpec);

            // Save the PDF containing the portfolio
            doc.Save(portfolioPath);
        }

        // Open the saved PDF and extract all embedded files (portfolio files)
        using (Document doc = new Document(portfolioPath))
        {
            Directory.CreateDirectory(extractFolder);

            // EmbeddedFileCollection uses 1‑based indexing. Iterate and copy each file's stream.
            for (int i = 1; i <= doc.EmbeddedFiles.Count; i++)
            {
                FileSpecification spec = doc.EmbeddedFiles[i];
                string outputPath = Path.Combine(extractFolder, spec.Name);

                using (FileStream outStream = File.Create(outputPath))
                using (Stream content = spec.Contents)
                {
                    content.CopyTo(outStream);
                }
            }
        }

        Console.WriteLine("Portfolio created and files extracted.");
    }
}
