// Count Checkbox Fields in PDF and Save to Text File
//
// Shows how to load a PDF with Aspose.Pdf, iterate over its form fields to count checkbox fields,
// and write the resulting count to a text file.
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
        const string pdfPath = "input.pdf";
        const string outputTxt = "checkbox_count.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Load the PDF document
        Document pdfDocument = new Document(pdfPath);

        // Count checkbox fields using the Form.Fields collection
        int checkboxCount = 0;
        var fields = pdfDocument.Form?.Fields ?? Enumerable.Empty<Field>();
        foreach (var field in fields)
        {
            if (field is CheckboxField) // correct type name (lower‑case 'b')
                checkboxCount++;
        }

        // Save the count to a text file
        File.WriteAllText(outputTxt, checkboxCount.ToString());

        Console.WriteLine($"Checkbox fields: {checkboxCount}");
        Console.WriteLine($"Count saved to {outputTxt}");
    }
}
