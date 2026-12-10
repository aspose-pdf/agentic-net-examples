// Create PDF Portfolio and Extract Embedded PDFs
//
// Demonstrates how to build a PDF portfolio by embedding multiple files with Aspose.Pdf and then
// extract only the embedded PDF files from the portfolio.
//
// Aspose.PDF for .NET 26.11.0 example (Portfolios), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class PortfolioExample
{
    static void Main()
    {
        // Files to embed in the portfolio
        string[] filesToAdd = {
            "Report1.pdf",
            "Report2.pdf",
            "Image1.png",
            "Document.txt"
        };

        const string portfolioPath = "MyPortfolio.pdf";

        // ---------- Create portfolio ----------
        using (Document doc = new Document())
        {
            // Initialise the collection that holds portfolio attachments
            if (doc.Collection == null)
                doc.Collection = new Collection();

            foreach (string filePath in filesToAdd)
            {
                if (!File.Exists(filePath))
                    continue;

                // Create a FileSpecification for the file and add it to the collection
                var fileSpec = new FileSpecification(filePath, Path.GetFileName(filePath))
                {
                    Contents = new MemoryStream(File.ReadAllBytes(filePath))
                };
                doc.Collection.Add(fileSpec);
            }

            // Save the PDF that now acts as a portfolio
            doc.Save(portfolioPath);
        }

        // ---------- Extract only embedded PDFs ----------
        const string extractDir = "ExtractedPdfs";
        Directory.CreateDirectory(extractDir);

        using (Document doc = new Document(portfolioPath))
        {
            var collection = doc.Collection;
            if (collection == null)
                return; // No attachments, nothing to extract

            foreach (FileSpecification fileSpec in collection)
            {
                // Use the Name property to get the original file name of the attachment
                string fileName = fileSpec.Name;
                if (string.IsNullOrEmpty(fileName))
                    continue;

                if (fileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
                {
                    string outputPath = Path.Combine(extractDir, fileName);
                    using (FileStream outStream = File.Create(outputPath))
                    {
                        // Write the embedded content to disk
                        fileSpec.Contents.CopyTo(outStream);
                    }
                }
            }
        }

        Console.WriteLine("Portfolio created and PDF files extracted successfully.");
    }
}
