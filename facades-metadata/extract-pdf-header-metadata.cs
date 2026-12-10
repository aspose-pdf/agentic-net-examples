// Extract PDF Header Metadata to Text File
//
// Loads a PDF using Aspose.Pdf.Facades.PdfFileInfo, reads the Header dictionary, and writes each
// metadata key‑value pair to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "MetadataList.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load PDF file information using the Facades API
            PdfFileInfo pdfInfo = new PdfFileInfo(inputPath);

            // The Header property is a Dictionary<string,string> (exposes IDictionary<string,string>)
            IDictionary<string, string> header = pdfInfo.Header;

            // Write each metadata entry to the output text file
            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                foreach (KeyValuePair<string, string> entry in header)
                {
                    writer.WriteLine($"{entry.Key}: {entry.Value}");
                }
            }

            Console.WriteLine($"Metadata successfully written to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
