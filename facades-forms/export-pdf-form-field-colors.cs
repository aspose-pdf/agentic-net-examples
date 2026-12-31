// Export PDF Form Field Colors to Text File
//
// Demonstrates how to bind a PDF with Aspose.Pdf.Facades.Form, enumerate its form fields, retrieve
// each field's text color, and write the color information to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using System.Drawing;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Forms;
using Aspose.Pdf.Annotations; // needed for DefaultAppearance

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputPath = "colors.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Use the Facade Form class (fully qualified to avoid ambiguity with Aspose.Pdf.Forms.Form)
        using var formFacade = new Aspose.Pdf.Facades.Form();
        formFacade.BindPdf(pdfPath);
        string[] fieldNames = formFacade.FieldNames; // correct property

        // Load the PDF as a Document to access form fields
        using var doc = new Document(pdfPath);
        using var writer = new StreamWriter(outputPath);

        foreach (var fieldName in fieldNames)
        {
            // Find the concrete Field that matches the name
            Field field = doc.Form?.Fields?.FirstOrDefault(f =>
                string.Equals(f.PartialName, fieldName, StringComparison.Ordinal) ||
                string.Equals(f.Name, fieldName, StringComparison.Ordinal));

            // Default colour – black
            System.Drawing.Color sysColor = System.Drawing.Color.Black;

            if (field is TextBoxField txtField)
            {
                // Font colour is stored in DefaultAppearance.TextColor (System.Drawing.Color)
                sysColor = txtField.DefaultAppearance?.TextColor ?? System.Drawing.Color.Black;
            }
            else if (field is ComboBoxField comboField)
            {
                sysColor = comboField.DefaultAppearance?.TextColor ?? System.Drawing.Color.Black;
            }
            // Add more field‑type checks here if other types need colour extraction

            string colorInfo = $"A={sysColor.A}, R={sysColor.R}, G={sysColor.G}, B={sysColor.B}";
            writer.WriteLine($"{fieldName}: {colorInfo}");
        }

        Console.WriteLine($"Field colors have been exported to '{outputPath}'.");
    }
}
