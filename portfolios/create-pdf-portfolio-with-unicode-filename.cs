// Create PDF Portfolio with Unicode File Name and Extract Files
//
// Demonstrates how to embed a file whose name contains Unicode characters (emoji) into a PDF
// portfolio, save it, and then extract the embedded files back to the file system.
//
// Aspose.PDF for .NET 26.11.0 example (Portfolios), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class PortfolioExample
{
    static void Main()
    {
        // Paths for the working directory
        string workDir = Path.Combine(Directory.GetCurrentDirectory(), "PortfolioDemo");
        Directory.CreateDirectory(workDir);

        // Create a temporary file with a Unicode (emoji) name
        string unicodeFileName = "😀_sample.txt";
        string unicodeFilePath = Path.Combine(workDir, unicodeFileName);
        File.WriteAllText(unicodeFilePath, "This is a sample file with an emoji in its name.");

        // Path for the output PDF portfolio
        string portfolioPdfPath = Path.Combine(workDir, "portfolio.pdf");

        // Create a new PDF document and add the Unicode‑named file to the portfolio
        using (Document doc = new Document())
        {
            // A portfolio requires at least one page
            doc.Pages.Add();

            // Initialise the collection (portfolio) if it is null
            if (doc.Collection == null)
                doc.Collection = new Collection();

            // Create a FileSpecification for the file to be embedded
            var fileSpec = new FileSpecification(unicodeFilePath, "Sample file with emoji")
            {
                // Use the Name property (not FileName) to set the display name
                Name = unicodeFileName,
                // Load the file contents into a stream
                Contents = new MemoryStream(File.ReadAllBytes(unicodeFilePath))
            };

            // Add the file specification to the portfolio collection
            doc.Collection.Add(fileSpec);

            // Save the PDF portfolio
            doc.Save(portfolioPdfPath);
        }

        // Extract files from the created portfolio to verify they were stored correctly
        string extractDir = Path.Combine(workDir, "ExtractedFiles");
        Directory.CreateDirectory(extractDir);

        using (Document loadedDoc = new Document(portfolioPdfPath))
        {
            // The EmbeddedFiles collection holds the attached files.
            foreach (FileSpecification spec in loadedDoc.EmbeddedFiles)
            {
                string outPath = Path.Combine(extractDir, spec.Name);
                using (FileStream fs = new FileStream(outPath, FileMode.Create, FileAccess.Write))
                {
                    spec.Contents.CopyTo(fs);
                }
            }
        }

        // List extracted files
        Console.WriteLine("Extracted files:");
        foreach (string file in Directory.GetFiles(extractDir))
        {
            Console.WriteLine($"- {Path.GetFileName(file)}");
        }
    }
}
