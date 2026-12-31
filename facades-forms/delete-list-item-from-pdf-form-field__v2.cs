// Delete List Item from PDF Form Field
//
// Demonstrates how to load a PDF, bind a FormEditor, remove a specific list item ("HR") from a list
// field, and save the updated document.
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
        const string outputPath = "output30.pdf";
        const string fieldName = "DepartmentList";
        const string itemToDelete = "HR";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Bind the FormEditor to the loaded document
            using (FormEditor formEditor = new FormEditor())
            {
                formEditor.BindPdf(doc);

                // Delete the list item "HR" from the list field "DepartmentList"
                // The correct method name is DelListItem (not DeleteListItem)
                formEditor.DelListItem(fieldName, itemToDelete);

                // Save the modified PDF
                formEditor.Save(outputPath);
            }
        }

        Console.WriteLine($"List item \"{itemToDelete}\" removed from field \"{fieldName}\". Saved as {outputPath}");
    }
}
