// Create PDF Portfolio with Long Description and Extract Files
//
// Demonstrates how to build a PDF portfolio, embed a file with a multi‑line description, and then
// extract all embedded files using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Portfolios), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class PortfolioExample
{
    static void Main()
    {
        // Paths
        const string portfolioPath = "portfolio.pdf";
        const string fileToAddPath = "sample.txt";
        const string extractFolder = "ExtractedFiles";

        // Ensure the file to embed exists
        if (!File.Exists(fileToAddPath))
        {
            // Create a sample file with some content
            File.WriteAllText(fileToAddPath, "This is a sample file to be added to the PDF portfolio.");
        }

        // Long description for the embedded file
        string longDescription = @"This is a very long description for the embedded file.
It spans multiple lines and provides detailed information about the purpose,
origin, and usage of the file within the PDF portfolio. 
The description can be as extensive as needed to convey all relevant metadata.";

        // ------------------------------------------------------------
        // Create a PDF portfolio and add the file using Document.Collection
        // ------------------------------------------------------------
        using (Document doc = new Document())
        {
            // Initialise the collection if it is null
            if (doc.Collection == null)
                doc.Collection = new Collection();

            // Build a FileSpecification for the file to embed
            var fileSpec = new FileSpecification(fileToAddPath, longDescription)
            {
                // The file content must be supplied as a stream
                Contents = new MemoryStream(File.ReadAllBytes(fileToAddPath))
            };

            // Add the specification to the portfolio collection
            doc.Collection.Add(fileSpec);

            // Optional: store a title/metadata for the PDF itself
            doc.Info.Title = "PDF Portfolio with a long description";

            // Save the PDF containing the portfolio
            doc.Save(portfolioPath);
        }

        // ------------------------------------------------------------
        // Extract all embedded files from the portfolio
        // ------------------------------------------------------------
        Directory.CreateDirectory(extractFolder);
        using (Document doc = new Document(portfolioPath))
        {
            if (doc.Collection != null)
            {
                foreach (FileSpecification spec in doc.Collection)
                {
                    // Use the Name property (FileName does not exist)
                    string outFileName = string.IsNullOrEmpty(spec.Name) ? "extracted.bin" : spec.Name;
                    string outPath = Path.Combine(extractFolder, outFileName);

                    // Write the embedded stream to disk
                    using (FileStream fs = new FileStream(outPath, FileMode.Create, FileAccess.Write))
                    {
                        spec.Contents.Position = 0; // ensure we start at the beginning
                        spec.Contents.CopyTo(fs);
                    }
                }
            }
        }

        Console.WriteLine($"Portfolio created at '{portfolioPath}'.");
        Console.WriteLine($"Files extracted to folder '{extractFolder}'.");
    }
}
