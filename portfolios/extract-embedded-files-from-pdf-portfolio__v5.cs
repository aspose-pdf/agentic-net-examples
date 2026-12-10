// Extract Embedded Files from PDF Portfolio Using Unicode Names
//
// Loads a PDF portfolio, iterates through its embedded FileSpecification objects, and saves each
// attached file to a directory, preferring the UnicodeName when it is available.
//
// Aspose.PDF for .NET 26.11.0 example (Portfolios), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class PortfolioExtractor
{
    static void Main()
    {
        // Path to the PDF portfolio file
        const string portfolioPath = "portfolio.pdf";

        // Directory where extracted files will be saved
        const string outputDirectory = "ExtractedFiles";

        // Verify the portfolio file exists
        if (!File.Exists(portfolioPath))
        {
            Console.Error.WriteLine($"Portfolio file not found: {portfolioPath}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputDirectory);

        // Load the PDF portfolio inside a using block for deterministic disposal
        using (Document doc = new Document(portfolioPath))
        {
            // The EmbeddedFiles collection holds all attached files as FileSpecification objects
            foreach (FileSpecification fileSpec in doc.EmbeddedFiles)
            {
                // Prefer UnicodeName if it is provided; otherwise fall back to the regular Name
                string fileName = !string.IsNullOrEmpty(fileSpec.UnicodeName)
                    ? fileSpec.UnicodeName
                    : fileSpec.Name;

                // Build the full output path
                string outputPath = Path.Combine(outputDirectory, fileName);

                // Save the embedded file to disk using its Contents stream
                using (FileStream outStream = File.Create(outputPath))
                using (Stream content = fileSpec.Contents)
                {
                    content.CopyTo(outStream);
                }

                Console.WriteLine($"Extracted: {fileName} -> {outputPath}");
            }
        }

        Console.WriteLine("Extraction completed.");
    }
}
