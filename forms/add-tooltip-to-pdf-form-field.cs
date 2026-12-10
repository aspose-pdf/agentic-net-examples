// Add Tooltip to PDF Form Field
//
// Shows how to load a PDF, locate the 'PhoneNumber' form field, set its tooltip using the
// AlternateName property, and save the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPath = "ApplicationForm.pdf";
        const string outputPath = "TooltipAdded.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document with deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Access the form field named "PhoneNumber"
            if (doc.Form != null && doc.Form["PhoneNumber"] != null)
            {
                // The indexer returns a generic Field (actually a WidgetAnnotation).
                // Cast it to a concrete field type (e.g., TextBoxField) to access the
                // AlternateName property, which maps to the PDF tooltip (/TU).
                if (doc.Form["PhoneNumber"] is TextBoxField txtField)
                {
                    txtField.AlternateName = "Enter your phone number here";
                }
                else if (doc.Form["PhoneNumber"] is Field genericField)
                {
                    // Fallback: some field types expose AlternateName directly via the base Field class.
                    genericField.AlternateName = "Enter your phone number here";
                }
                else
                {
                    Console.Error.WriteLine("Field 'PhoneNumber' is not a supported text field type.");
                }
            }
            else
            {
                Console.Error.WriteLine("Field 'PhoneNumber' not found in the PDF form.");
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Tooltip added and saved to '{outputPath}'.");
    }
}
