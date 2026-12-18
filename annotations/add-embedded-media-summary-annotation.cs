// Add Media Summary FreeTextAnnotation to PDF
//
// Loads a PDF, extracts information about embedded media files, creates a textual summary, and adds
// it as a FreeTextAnnotation on the first page before saving the document.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using Aspose.Pdf.Text;
using System.Drawing; // for System.Drawing.Color used in DefaultAppearance

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output_with_media_summary.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Build a summary of all embedded media (files) in the PDF
            string summary;
            if (doc.EmbeddedFiles != null && doc.EmbeddedFiles.Count > 0)
            {
                StringBuilder lines = new StringBuilder();
                lines.AppendLine("Embedded Media Resources:");
                foreach (FileSpecification fileSpec in doc.EmbeddedFiles)
                {
                    string name = fileSpec.Name ?? "(unnamed)";
                    string desc = fileSpec.Description ?? "";
                    lines.AppendLine($"- {name}{(string.IsNullOrWhiteSpace(desc) ? "" : $" : {desc}")}");
                }
                summary = lines.ToString();
            }
            else
            {
                summary = "No embedded media resources found in this document.";
            }

            // Ensure at least one page exists
            if (doc.Pages.Count == 0)
                doc.Pages.Add();

            Page firstPage = doc.Pages[1];

            // Rectangle for the annotation (lower‑left x,y and upper‑right x,y)
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(50, 750, 550, 800);

            // Default appearance (font, size, color) required by FreeTextAnnotation
            DefaultAppearance appearance = new DefaultAppearance("Helvetica", 10, System.Drawing.Color.Black);

            // Create the FreeTextAnnotation
            FreeTextAnnotation freeText = new FreeTextAnnotation(firstPage, rect, appearance)
            {
                Contents = summary,
                Color = Aspose.Pdf.Color.LightGray // background colour
            };

            // Border – no visible border (width 0) and solid style
            freeText.Border = new Border(freeText)
            {
                Width = 0,
                Style = BorderStyle.Solid
            };

            // Add the annotation to the page
            firstPage.Annotations.Add(freeText);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with media summary annotation to '{outputPath}'.");
    }
}
