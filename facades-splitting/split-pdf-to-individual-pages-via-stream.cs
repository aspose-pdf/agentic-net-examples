// Split PDF into Individual Pages Using Stream
//
// Demonstrates how to split a PDF into separate page files using Aspose.Pdf.Facades.PdfFileEditor
// with a FileStream input, then read each generated page into a MemoryStream and save it as an
// individual PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Facades splitting), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputDir    = "SplitPages";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputDir);

        // Create a temporary folder for the intermediate page files
        string tempFolder = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(tempFolder);

        // Initialize the PdfFileEditor (does NOT implement IDisposable)
        PdfFileEditor editor = new PdfFileEditor();

        // Open the source PDF as a FileStream
        using (FileStream inputStream = File.OpenRead(inputPdfPath))
        {
            // Split the PDF into individual pages, writing each page to the temporary folder
            // Overload: SplitToPages(Stream inputStream, string outputFolder)
            editor.SplitToPages(inputStream, tempFolder);
        }

        // Process each generated page file
        string[] pageFiles = Directory.GetFiles(tempFolder, "*.pdf");
        Array.Sort(pageFiles); // Ensure consistent ordering

        for (int i = 0; i < pageFiles.Length; i++)
        {
            string pageFilePath = pageFiles[i];
            string outputPagePath = Path.Combine(outputDir, $"Page_{i + 1}.pdf");

            // Read the page file into a MemoryStream
            using (FileStream pageFileStream = File.OpenRead(pageFilePath))
            using (MemoryStream pageMemory = new MemoryStream())
            {
                pageFileStream.CopyTo(pageMemory);
                pageMemory.Position = 0; // Reset for reading

                // Write the MemoryStream contents to the final output file
                using (FileStream outStream = File.Create(outputPagePath))
                {
                    pageMemory.CopyTo(outStream);
                }
            }

            Console.WriteLine($"Saved page {i + 1} to '{outputPagePath}'");
        }

        // Clean up the temporary folder
        Directory.Delete(tempFolder, true);
    }
}