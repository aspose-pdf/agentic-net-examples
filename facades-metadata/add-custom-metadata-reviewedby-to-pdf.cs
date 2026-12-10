// Add Custom 'ReviewedBy' Metadata to PDF
//
// Shows how to add a custom metadata field named "ReviewedBy" to a PDF using Aspose.Pdf.Facades
// PdfFileInfo and persist the changes to a new file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const string reviewer = "John Doe";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load PDF metadata via Facades API
        PdfFileInfo pdfInfo = new PdfFileInfo(inputPath);

        // Add custom metadata field "ReviewedBy"
        pdfInfo.SetMetaInfo("ReviewedBy", reviewer);

        // Persist changes to a new file
        pdfInfo.Save(outputPath);

        Console.WriteLine($"Custom metadata 'ReviewedBy' added and saved to '{outputPath}'.");
    }
}