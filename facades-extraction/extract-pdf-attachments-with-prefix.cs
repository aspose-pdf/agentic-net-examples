// Extract Embedded Attachments from PDF and Save with Prefix
//
// Shows how to load a PDF using Aspose.Pdf, enumerate its embedded files, and write each attachment
// to an output folder with an "Att_" filename prefix.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputDir = "Output";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputDir);

        try
        {
            // Load the PDF document. Document implements IDisposable, so wrap it in a using block.
            using (var document = new Document(inputPdf))
            {
                // Embedded files are accessed via the EmbeddedFiles collection, not Attachments.
                if (document.EmbeddedFiles == null || document.EmbeddedFiles.Count == 0)
                {
                    Console.WriteLine("No embedded files found in the PDF.");
                    return;
                }

                foreach (FileSpecification fileSpec in document.EmbeddedFiles)
                {
                    // Original embedded file name
                    string originalName = fileSpec.Name;

                    // Build the output path with the required "Att_" prefix
                    string outputPath = Path.Combine(outputDir, "Att_" + originalName);

                    // Write the file specification's content stream to disk
                    if (fileSpec.Contents != null)
                    {
                        // Ensure the stream is positioned at the beginning
                        if (fileSpec.Contents.CanSeek)
                            fileSpec.Contents.Position = 0;

                        using (var outStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                        {
                            fileSpec.Contents.CopyTo(outStream);
                        }
                        Console.WriteLine($"Saved attachment: {outputPath}");
                    }
                    else
                    {
                        Console.WriteLine($"Embedded file '{originalName}' has no content stream.");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
