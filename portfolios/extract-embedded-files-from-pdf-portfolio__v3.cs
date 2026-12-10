// Extract Embedded Files from PDF Portfolio
//
// Shows how to load a PDF portfolio using Aspose.Pdf, iterate its EmbeddedFiles collection, and
// save each embedded file into a folder named after the portfolio title or file name.
//
// Aspose.PDF for .NET 26.11.0 example (Portfolios), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Path to the PDF portfolio file
        const string portfolioPath = "portfolio.pdf";

        if (!File.Exists(portfolioPath))
        {
            Console.Error.WriteLine($"File not found: {portfolioPath}");
            return;
        }

        // Load the PDF document (portfolio) inside a using block for deterministic disposal
        using (Document doc = new Document(portfolioPath))
        {
            // Determine a folder name for extracted files.
            // Use the PDF title if available; otherwise fall back to the file name without extension.
            string folderName = !string.IsNullOrEmpty(doc.Info.Title)
                ? doc.Info.Title
                : Path.GetFileNameWithoutExtension(portfolioPath);

            // Ensure the output directory exists
            string outputDir = Path.Combine(Path.GetDirectoryName(portfolioPath) ?? string.Empty, folderName);
            Directory.CreateDirectory(outputDir);

            // The EmbeddedFiles collection holds the files that were added to the portfolio.
            // Iterate over each FileSpecification and write its contents to disk.
            if (doc.EmbeddedFiles != null && doc.EmbeddedFiles.Count > 0)
            {
                foreach (FileSpecification fileSpec in doc.EmbeddedFiles)
                {
                    // Resolve a safe file name – prefer the original file name, fall back to description.
                    string fileName = !string.IsNullOrEmpty(fileSpec.Name)
                        ? fileSpec.Name
                        : (!string.IsNullOrEmpty(fileSpec.Description) ? fileSpec.Description : "embedded.bin");

                    string outputPath = Path.Combine(outputDir, fileName);

                    // Write the embedded stream to the target file.
                    using (Stream contentStream = fileSpec.Contents)
                    using (FileStream outStream = File.Create(outputPath))
                    {
                        contentStream.CopyTo(outStream);
                    }

                    Console.WriteLine($"Extracted: {fileName} → {outputPath}");
                }
            }
            else
            {
                Console.WriteLine("No embedded files found in the portfolio.");
            }
        }

        Console.WriteLine("Extraction complete.");
    }
}
