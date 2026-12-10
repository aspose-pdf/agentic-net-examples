// Select ListBox Item in PDF Form
//
// Loads a PDF form, selects the first option of the ListBox field named "Sizes", and saves the
// updated PDF as a new file.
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
        const string inputPath = "ProductForm.pdf";
        const string outputPath = "ProductSizeSelected.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Retrieve the ListBox field named "Sizes"
            ListBoxField listBox = doc.Form["Sizes"] as ListBoxField;
            if (listBox != null)
            {
                // Select the first option (index is 1‑based)
                listBox.SelectedItems = new int[] { 1 };
            }
            else
            {
                Console.Error.WriteLine("ListBox field 'Sizes' not found.");
            }

            // Save the updated PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
