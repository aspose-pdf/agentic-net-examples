// Rename ListBox Field in PDF Using FormEditor
//
// Shows how to load a PDF, bind it to Aspose.Pdf.Facades.FormEditor, rename a ListBox form field,
// and save the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output23.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Create FormEditor and bind the document
            FormEditor formEditor = new FormEditor();
            formEditor.BindPdf(doc);

            // Rename the ListBox field
            formEditor.RenameField("DepartmentList", "DivisionList");

            // Save the updated PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Renamed PDF saved to '{outputPath}'.");
    }
}