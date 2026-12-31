// Add ListBox Item to PDF Form using FormEditor
//
// Shows how to load a PDF, bind it to Aspose.Pdf.Facades.FormEditor, add an option to a ListBox
// form field, and save the modified document.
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
        const string templatePath = "template.pdf";
        const string outputPath   = "modified.pdf";
        const string listBoxName  = "ListBoxField";   // replace with the actual field name in the PDF

        // Verify that the template file exists
        if (!File.Exists(templatePath))
        {
            Console.Error.WriteLine($"Template file not found: {templatePath}");
            return;
        }

        // FormEditor does not implement IDisposable, so it is created without a using block
        FormEditor formEditor = new FormEditor();

        // Bind the PDF document to the FormEditor
        formEditor.BindPdf(templatePath);

        // Add a new item to the specified ListBox field
        formEditor.AddListItem(listBoxName, "Option A");

        // Save the modified PDF
        formEditor.Save(outputPath);

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}