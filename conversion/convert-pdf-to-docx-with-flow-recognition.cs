// Convert PDF to DOCX with Flow Recognition and Bullet Detection
//
// Demonstrates how to convert a local PDF file to a DOCX document using Aspose.Pdf's DocSaveOptions
// with flow recognition mode, bullet detection, and custom horizontal proximity.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputDocxPath = "output.docx";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        using (Document pdfDoc = new Document(inputPdfPath))
        {
            var saveOptions = new DocSaveOptions
            {
                Format = DocSaveOptions.DocFormat.DocX,
                RecognizeBullets = true,
                RelativeHorizontalProximity = 0.8F // float literal
            };
            // Set recognition mode via the correct property.
            saveOptions.Mode = DocSaveOptions.RecognitionMode.Flow;

            pdfDoc.Save(outputDocxPath, saveOptions);
        }

        Console.WriteLine($"Conversion completed: '{outputDocxPath}'");
    }
}