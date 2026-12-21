// Convert PDF to PPTX with Custom Progress Handler
//
// Demonstrates converting a PDF file to PPTX format while reporting conversion progress using a
// custom progress handler.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "presentation.pdf";
        const string outputPath = "presentation_progress.pptx";

        // Ensure the source PDF exists – create a minimal placeholder if it does not.
        if (!File.Exists(inputPath))
        {
            using (var placeholder = new Document())
            {
                var page = placeholder.Pages.Add();
                page.Paragraphs.Add(new TextFragment("Placeholder PDF generated because 'presentation.pdf' was missing."));
                placeholder.Save(inputPath);
                Console.WriteLine($"Placeholder PDF created at '{inputPath}'.");
            }
        }

        // Load the source PDF inside a using block for deterministic disposal.
        using (Document pdfDoc = new Document(inputPath))
        {
            // Configure PPTX save options and attach the custom progress handler.
            var pptxOptions = new PptxSaveOptions();
            pptxOptions.CustomProgressHandler = info =>
            {
                switch (info.EventType)
                {
                    case ProgressEventType.TotalProgress:
                        Console.WriteLine($"Total progress: {info.Value}%");
                        break;
                    case ProgressEventType.ResultPageSaved:
                        Console.WriteLine($"Saved page {info.Value} of {info.MaxValue}");
                        break;
                }
            };

            // Save the PDF as PPTX while reporting progress.
            pdfDoc.Save(outputPath, pptxOptions);
        }

        Console.WriteLine($"Conversion completed. Output saved to '{outputPath}'.");
    }
}
