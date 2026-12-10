// Create and Extract PDF Portfolio (Embedded Files)
//
// Demonstrates how to embed multiple files into a PDF portfolio using Aspose.Pdf, save the
// document, then reopen it to extract each embedded file back to disk.
//
// Aspose.PDF for .NET 26.11.0 example (Portfolios), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class PortfolioExample
{
    static void Main()
    {
        // Paths of files to be added to the PDF portfolio
        string[] filesToAdd = { "doc1.txt", "image1.jpg", "report.pdf" };
        // Output PDF that will contain the portfolio
        const string portfolioPdf = "portfolio.pdf";

        // -----------------------------------------------------------------
        // Create a new PDF document and add the files as a portfolio
        // -----------------------------------------------------------------
        using (Document doc = new Document())
        {
            // Initialise the collection that holds embedded files (portfolio)
            if (doc.Collection == null)
                doc.Collection = new Collection();

            foreach (string filePath in filesToAdd)
            {
                if (!File.Exists(filePath))
                {
                    Console.Error.WriteLine($"File not found: {filePath}");
                    continue;
                }

                // Create a FileSpecification, set its contents and add it to the collection
                var fileSpec = new FileSpecification(filePath, Path.GetFileName(filePath))
                {
                    Contents = new MemoryStream(File.ReadAllBytes(filePath))
                };
                doc.Collection.Add(fileSpec);
            }

            // Save the PDF containing the portfolio
            doc.Save(portfolioPdf);
        }

        // -----------------------------------------------------------------
        // Open the saved portfolio PDF, read each embedded file and write it to disk
        // -----------------------------------------------------------------
        const string outputDir = "ExtractedFiles";
        Directory.CreateDirectory(outputDir);

        using (Document doc = new Document(portfolioPdf))
        {
            // Iterate over all files stored in the portfolio collection
            foreach (FileSpecification fileSpec in doc.Collection)
            {
                // Determine output file path (use the original file name)
                string outputPath = Path.Combine(outputDir, fileSpec.Name);

                // Read the embedded file's contents into a byte array
                using (Stream contentStream = fileSpec.Contents)
                using (MemoryStream ms = new MemoryStream())
                {
                    contentStream.CopyTo(ms);
                    byte[] fileBytes = ms.ToArray();

                    // Write the byte array to disk
                    File.WriteAllBytes(outputPath, fileBytes);
                }

                Console.WriteLine($"Extracted: {outputPath}");
            }
        }

        Console.WriteLine("Portfolio creation and extraction completed.");
    }
}
