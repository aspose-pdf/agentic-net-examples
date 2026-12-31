// Export Form Field Font Names to Text File
//
// Loads a PDF, iterates through its form fields, retrieves the font name defined in each field's
// DefaultAppearance, and writes the field‑name‑font pairs to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms;
using Aspose.Pdf.Annotations; // needed for DefaultAppearance

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputPath = "field_fonts.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Load the PDF document
        Document doc = new Document(pdfPath);

        // Ensure the document actually contains a form
        if (doc.Form == null || doc.Form.Fields == null)
        {
            Console.WriteLine("No form fields found in the PDF.");
            return;
        }

        using (StreamWriter writer = new StreamWriter(outputPath, false))
        {
            foreach (Field field in doc.Form.Fields)
            {
                // Field name – use FullName if available, otherwise Name
                string fieldName = field.FullName ?? field.Name ?? "<unnamed>";
                string fontName = "Unknown";

                // All form fields inherit from WidgetAnnotation which exposes DefaultAppearance.
                // DefaultAppearance contains FontName (string) and Font (Aspose.Pdf.Text.Font).
                if (field is WidgetAnnotation widget && widget.DefaultAppearance != null)
                {
                    // Prefer the explicit FontName; if not set, fall back to the Font object's name.
                    fontName = !string.IsNullOrEmpty(widget.DefaultAppearance.FontName)
                        ? widget.DefaultAppearance.FontName
                        : widget.DefaultAppearance.Font?.FontName ?? "Unknown";
                }

                writer.WriteLine($"{fieldName}: {fontName}");
            }
        }

        Console.WriteLine($"Field fonts exported to '{outputPath}'.");
    }
}
