// Extract Options from a Choice Field in a PDF Form
//
// Demonstrates how to load a PDF, locate a choice field named "SurveyQ", retrieve its option texts,
// and write them to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string pdfPath = "FormD.pdf";
        const string outputPath = "SurveyQOptions.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {pdfPath}");
            return;
        }

        // Load the PDF document
        using (var doc = new Document(pdfPath))
        {
            // Locate the choice field named "SurveyQ"
            var choiceField = doc.Form?.Fields?
                .FirstOrDefault(f => f.FullName.Equals("SurveyQ", StringComparison.OrdinalIgnoreCase)) as ChoiceField;

            // Extract the option names (display text) from the field
            var options = choiceField?.Options?
                .Select(o => o.Name)
                .ToArray() ?? Array.Empty<string>();

            // Write the options to a text file, one per line
            File.WriteAllLines(outputPath, options);
        }

        Console.WriteLine($"Options for 'SurveyQ' have been written to '{outputPath}'.");
    }
}
