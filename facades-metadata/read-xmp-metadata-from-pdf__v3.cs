// Read XMP Metadata from PDF and Write to Text File
//
// Demonstrates how to bind a PDF to the Aspose.Pdf.Facades.PdfXmpMetadata handler, retrieve XMP
// properties such as title and creator, and save the values to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "SummaryB.pdf";
        const string outputTxt = "SummaryB_Meta.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        try
        {
            // Bind the PDF file to the XMP metadata handler
            var xmp = new PdfXmpMetadata();
            xmp.BindPdf(inputPdf);

            // Retrieve two XMP properties (example: title and creator)
            string title = string.Empty;
            if (xmp.TryGetValue("dc:title", out XmpValue titleVal))
                title = titleVal.ToStringValue();

            string creator = string.Empty;
            if (xmp.TryGetValue("dc:creator", out XmpValue creatorVal))
                creator = creatorVal.ToStringValue();

            // Write the retrieved values to a text file
            string[] lines = {
                $"Title: {title}",
                $"Creator: {creator}"
            };
            File.WriteAllLines(outputTxt, lines);

            Console.WriteLine($"Metadata written to '{outputTxt}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
