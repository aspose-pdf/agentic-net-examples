// Extract Choice Field Options from PDF and Save to Text File
//
// Loads a PDF, locates the "ColorChoice" choice field, retrieves all its option display texts, and
// writes them line‑by‑line to a text file.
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
        const string pdfPath = "OptionsForm.pdf";
        const string outputPath = "ColorChoices.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        try
        {
            // Load the PDF document (Document implements IDisposable)
            using (var document = new Document(pdfPath))
            {
                // Locate the choice field named "ColorChoice"
                var choiceField = document.Form?.Fields?
                    .FirstOrDefault(f => string.Equals(f.FullName, "ColorChoice", StringComparison.OrdinalIgnoreCase))
                    as ChoiceField;

                if (choiceField == null)
                {
                    Console.Error.WriteLine("Choice field 'ColorChoice' not found.");
                    return;
                }

                // Retrieve the list of option display texts from the field.
                // choiceField.Options returns an Option[]; we need the Name (display text) of each Option.
                var options = choiceField.Options != null
                    ? choiceField.Options.Select(o => o.Name).ToArray()
                    : Array.Empty<string>();

                // Write each option on a separate line
                File.WriteAllLines(outputPath, options);
            }

            Console.WriteLine($"Color choices have been written to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
