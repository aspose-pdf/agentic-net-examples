// Convert PDF to DOCX with Textbox Recognition
//
// Shows how to convert a local PDF file to a DOCX document using Aspose.Pdf's DocSaveOptions with
// textbox recognition, bullet detection, and a custom horizontal proximity setting.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.docx";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            using (Document pdfDoc = new Document(inputPath))
            {
                // Configure DOCX conversion options
                DocSaveOptions saveOptions = new DocSaveOptions
                {
                    Format                     = DocSaveOptions.DocFormat.DocX,
                    Mode                       = DocSaveOptions.RecognitionMode.Textbox,
                    RecognizeBullets           = true,
                    RelativeHorizontalProximity = 0.8f // float literal required
                };

                // Save as DOCX using the specified options
                pdfDoc.Save(outputPath, saveOptions);
            }

            Console.WriteLine($"PDF successfully converted to DOCX: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}
