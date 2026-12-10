// Set ListBox Selection in PDF Form
//
// Loads a PDF form, locates the ListBox field named "Rating", selects the fifth item, and saves the
// modified document.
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
        const string inputPath = "FeedbackForm.pdf";
        const string outputPath = "FeedbackRated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for proper disposal
        using (Document doc = new Document(inputPath))
        {
            // Find the ListBox field named "Rating"
            ListBoxField ratingListBox = doc.Form["Rating"] as ListBoxField;
            if (ratingListBox == null)
            {
                Console.Error.WriteLine("ListBox field 'Rating' not found.");
                return;
            }

            // Set the selected item. Aspose.Pdf uses 1‑based indices for list/combobox fields.
            // Index 4 (zero‑based) corresponds to 5 (one‑based).
            ratingListBox.SelectedItems = new int[] { 5 };

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved rated PDF to '{outputPath}'.");
    }
}
