// Extract PDF Keywords and XMP proj:status to Text File
//
// Demonstrates how to read the PDF document's Info Keywords and a custom XMP property (proj:status)
// using Aspose.Pdf, then write the combined values to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputTxt = "CombinedKeywordsStatus.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        using (Document doc = new Document(inputPdf))
        {
            // Retrieve the Keywords from the document's Info dictionary
            string keywords = doc.Info.Keywords ?? string.Empty;

            // Retrieve the XMP custom property proj:status using the native Metadata dictionary
            string status = string.Empty;
            try
            {
                // Register the Adobe project namespace (no‑op if already registered)
                doc.Metadata.RegisterNamespaceUri("proj", "http://ns.adobe.com/proj/1.0/");

                // Try to read the property; Metadata works with the "prefix:name" key and returns an XmpValue
                if (doc.Metadata.TryGetValue("proj:status", out Aspose.Pdf.XmpValue xmpVal))
                {
                    status = xmpVal?.ToString() ?? string.Empty;
                }
            }
            catch (Exception ex)
            {
                // If the XMP property does not exist or any error occurs, keep status empty
                Console.Error.WriteLine($"Unable to read XMP proj:status – {ex.Message}");
            }

            // Combine the two values with a separator
            string combined = $"Keywords: {keywords}{Environment.NewLine}proj:status: {status}";

            // Write the combined string to the output text file
            File.WriteAllText(outputTxt, combined);
        }

        Console.WriteLine($"Keywords and proj:status written to '{outputTxt}'.");
    }
}
