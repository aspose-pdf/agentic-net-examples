// Calculate Total Size of PDF Attachments
//
// Loads a PDF, iterates through all embedded file attachments, sums their sizes, and writes the
// total byte count to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Attachments), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputTxtPath = "attachment_total_size.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            long totalSize = 0;

            // Enumerate all embedded files (attachments) in the PDF using FileSpecification
            foreach (FileSpecification fileSpec in doc.EmbeddedFiles)
            {
                long specSize = 0;

                // Prefer the size reported in the file specification parameters, if available
                if (fileSpec.Params != null && fileSpec.Params.Size > 0)
                {
                    specSize = fileSpec.Params.Size;
                }
                else if (fileSpec.Contents != null)
                {
                    // If the stream supports seeking we can use Length, otherwise copy to a MemoryStream
                    if (fileSpec.Contents.CanSeek)
                    {
                        // Ensure we start from the beginning of the stream
                        fileSpec.Contents.Position = 0;
                        specSize = fileSpec.Contents.Length;
                    }
                    else
                    {
                        using (var ms = new MemoryStream())
                        {
                            fileSpec.Contents.CopyTo(ms);
                            specSize = ms.Length;
                        }
                    }
                }

                totalSize += specSize;
            }

            // Write the total size to a text file
            using (StreamWriter writer = new StreamWriter(outputTxtPath, false))
            {
                writer.WriteLine(totalSize);
            }

            Console.WriteLine($"Total attachment size: {totalSize} bytes");
            Console.WriteLine($"Written to: {outputTxtPath}");
        }
    }
}
