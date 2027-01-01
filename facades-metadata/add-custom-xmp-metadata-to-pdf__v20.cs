// Add and Retrieve XMP Metadata in PDF
//
// Shows how to bind a PDF to the PdfXmpMetadata facade, add custom XMP properties, save the updated
// PDF, and read the properties back for verification.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "ScheduleB.pdf";
        const string outputPath = "ScheduleB_Meta.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Copy the original PDF to a new file that will receive the XMP metadata
        File.Copy(inputPath, outputPath, true);

        // Bind the PDF to the XMP facade
        using (var xmpFacade = new PdfXmpMetadata())
        {
            xmpFacade.BindPdf(outputPath);

            // Add custom XMP metadata properties using string keys
            xmpFacade.Add("Title", "Schedule B Document");
            xmpFacade.Add("Author", "John Doe");

            // Save the PDF with the new XMP packet
            xmpFacade.Save(outputPath);
        }

        // Retrieve the metadata back from the PDF to verify
        string title = string.Empty;
        string author = string.Empty;
        using (var reader = new PdfXmpMetadata())
        {
            reader.BindPdf(outputPath);

            if (reader.TryGetValue("Title", out XmpValue titleVal))
                title = titleVal.ToStringValue();
            if (reader.TryGetValue("Author", out XmpValue authorVal))
                author = authorVal.ToStringValue();
        }

        Console.WriteLine($"Title  : {title}");
        Console.WriteLine($"Author : {author}");
        Console.WriteLine($"Metadata bound and saved to '{outputPath}'.");
    }
}
