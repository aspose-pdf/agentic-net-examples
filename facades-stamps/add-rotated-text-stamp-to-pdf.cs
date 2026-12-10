// Add Rotated Text Stamp to PDF
//
// Demonstrates loading a PDF, creating a TextStamp with a 30° rotation, positioning it at (50,50)
// on the first page, and saving the stamped document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "invoice.pdf";
        const string outputPath = "invoice_stamped.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document.
        using (Document doc = new Document(inputPath))
        {
            // Create a TextStamp.
            TextStamp textStamp = new TextStamp("Paid")
            {
                // Position the lower‑left corner at (50, 50).
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment   = VerticalAlignment.Bottom,
                XIndent = 50,
                YIndent = 50,
                // Place the stamp in front of the page content.
                Background = false,
                // Rotation – the correct property name is RotateAngle.
                RotateAngle = 30
            };

            // TextState is read‑only; modify the existing instance.
            textStamp.TextState.Font = FontRepository.FindFont("Arial");
            textStamp.TextState.FontSize = 24;
            textStamp.TextState.FontStyle = FontStyles.Bold;
            textStamp.TextState.ForegroundColor = Color.Green;

            // Add the stamp to the first page.
            doc.Pages[1].AddStamp(textStamp);

            // Save the stamped PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}
