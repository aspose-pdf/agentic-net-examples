// Export PDF Form Field Border Styles to CSV
//
// Loads a PDF, iterates through its form fields, extracts each field's border width, color and
// style, and writes the data to a CSV file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms;
using Aspose.Pdf.Annotations; // required for Border, BorderStyle

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string csvPath = "borders.csv";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Load the PDF document
        Document doc = new Document(inputPdf);

        // Get the collection of form fields (may be null if the PDF has no form)
        var fields = doc.Form?.Fields; // Fields is an array (Field[])
        if (fields == null || fields.Length == 0)
        {
            Console.WriteLine("No form fields found in the document.");
            return;
        }

        using (StreamWriter writer = new StreamWriter(csvPath))
        {
            // Write CSV header
            writer.WriteLine("FieldName,BorderWidth,BorderColor,BorderStyle");

            foreach (Field field in fields)
            {
                // Field name – use FullName if available, otherwise Name
                string fieldName = field?.FullName ?? field?.Name ?? string.Empty;
                string escapedName = fieldName.Contains(",") ? $"\"{fieldName}\"" : fieldName;

                // Border information – the Border property can be null
                Border border = field?.Border;
                int width = border?.Width ?? 0; // Width is an int in Aspose.Pdf.Annotations.Border

                // Border color is stored on the annotation (field) itself, not on Border
                string colorStr = "None";
                if (field?.Color != null)
                {
                    // Color.ToString() returns something like "RGB(255,0,0)"
                    colorStr = field.Color.ToString();
                }

                // Border style – may be null, Border.Style is an enum (non‑nullable)
                string styleStr = border != null ? border.Style.ToString() : "None";

                // Write the CSV line
                writer.WriteLine($"{escapedName},{width},{colorStr},{styleStr}");
            }
        }

        Console.WriteLine($"Border styles exported to '{csvPath}'.");
    }
}
