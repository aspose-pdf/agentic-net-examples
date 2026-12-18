// Extract PDF Attachments and Generate Summary
//
// Demonstrates how to extract embedded files (attachments) from a PDF using Aspose.Pdf, save them
// to a folder, and create a summary text file that lists each original file name with its
// extraction path.
//
// Aspose.PDF for .NET 26.12.0 example (Attachments), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf; // Core Aspose.Pdf namespace

class Program
{
    static void Main()
    {
        const string inputPdf   = "input.pdf";          // PDF containing attachments
        const string outputDir  = "Attachments";       // Folder to store extracted files
        const string summaryPath = "attachment_summary.txt"; // Summary file

        // Verify input PDF exists
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputDir);

        try
        {
            // Load PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPdf))
            {
                // If there are no embedded files, exit early
                if (doc.EmbeddedFiles == null || doc.EmbeddedFiles.Count == 0)
                {
                    Console.WriteLine("No attachments (embedded files) found in the PDF.");
                    return;
                }

                // Open the summary file for writing (overwrites if it exists)
                using (StreamWriter summaryWriter = new StreamWriter(summaryPath, false))
                {
                    // Iterate over each embedded file in the PDF
                    foreach (FileSpecification fileSpec in doc.EmbeddedFiles)
                    {
                        // Original file name of the attachment
                        string originalName = fileSpec.Name;

                        // Full path where the attachment will be saved
                        string extractionPath = Path.Combine(outputDir, originalName);

                        // Save the embedded file to disk
                        using (FileStream outStream = new FileStream(extractionPath, FileMode.Create, FileAccess.Write))
                        {
                            // Reset stream position if possible
                            if (fileSpec.Contents.CanSeek)
                                fileSpec.Contents.Position = 0;
                            fileSpec.Contents.CopyTo(outStream);
                        }

                        // Write a line to the summary: "<original name>\t<extraction path>"
                        summaryWriter.WriteLine($"{originalName}\t{extractionPath}");
                    }
                }

                Console.WriteLine($"All attachments extracted to '{outputDir}'.");
                Console.WriteLine($"Summary file created at '{summaryPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during processing: {ex.Message}");
        }
    }
}
