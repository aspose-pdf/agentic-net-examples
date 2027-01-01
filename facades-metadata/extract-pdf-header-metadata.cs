// Extract PDF Header Metadata to Text File
//
// Loads a PDF using Aspose.Pdf.Facades.PdfFileInfo, reads the Header hashtable, and writes each
// key‑value pair to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputTxt = "MetadataList.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        try
        {
            // Load PDF metadata using PdfFileInfo (Facades API)
            PdfFileInfo info = new PdfFileInfo();
            info.BindPdf(inputPdf);

            // Write each header entry to the text file
            using (StreamWriter writer = new StreamWriter(outputTxt, false))
            {
                // Header is an IDictionary<string,string>
                foreach (KeyValuePair<string, string> kvp in info.Header)
                {
                    writer.WriteLine($"{kvp.Key}: {kvp.Value}");
                }
            }

            Console.WriteLine($"Metadata written to '{outputTxt}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
