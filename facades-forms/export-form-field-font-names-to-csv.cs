// Extract Form Field Font Names and Export to CSV
//
// Loads a PDF, iterates through its form fields, collects the unique font names used in text‑based
// fields, and writes the list to a CSV file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations; // needed for DefaultAppearance
using Aspose.Pdf.Forms;
using Aspose.Pdf.Text; // Font, FontRepository, etc.

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string csvPath = "fonts.csv";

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
            Console.Error.WriteLine("No form fields found in the PDF.");
            return;
        }

        // Use a HashSet to store unique font names (case‑insensitive)
        HashSet<string> fontNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        // Iterate over all form fields and collect font names where applicable
        foreach (Field field in doc.Form.Fields)
        {
            switch (field)
            {
                case TextBoxField txt when txt.DefaultAppearance?.Font != null:
                    AddFont(txt.DefaultAppearance.Font, fontNames);
                    break;
                case ComboBoxField combo when combo.DefaultAppearance?.Font != null:
                    AddFont(combo.DefaultAppearance.Font, fontNames);
                    break;
                case ListBoxField list when list.DefaultAppearance?.Font != null:
                    AddFont(list.DefaultAppearance.Font, fontNames);
                    break;
                // If other field types expose a DefaultAppearance, they can be added here.
            }
        }

        // Write the collected font names to a CSV file (one name per line)
        try
        {
            using (StreamWriter writer = new StreamWriter(csvPath, false))
            {
                foreach (string name in fontNames)
                {
                    writer.WriteLine(name);
                }
            }
            Console.WriteLine($"Font names exported to '{csvPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error writing CSV: {ex.Message}");
        }
    }

    private static void AddFont(Aspose.Pdf.Text.Font font, HashSet<string> set)
    {
        if (font != null && !string.IsNullOrEmpty(font.FontName))
        {
            set.Add(font.FontName);
        }
    }
}
