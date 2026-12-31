// Fill PDF Form from DataTable While Keeping Selected Fields Editable
//
// Demonstrates how to bind a PDF with an AcroForm, import values from a synthetic DataTable using
// AutoFiller, and preserve specific fields (e.g., Name, Date) as editable after saving.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.Data;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf  = "template.pdf";   // PDF containing an AcroForm
        const string outputPdf = "filled.pdf";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }

        // ------------------------------------------------------------
        // Create a synthetic DataTable whose column names match form fields
        // ------------------------------------------------------------
        DataTable formData = new DataTable();
        formData.Columns.Add("Name",   typeof(string));
        formData.Columns.Add("Date",   typeof(string));
        formData.Columns.Add("Amount", typeof(string));

        DataRow row = formData.NewRow();
        row["Name"]   = "John Doe";
        row["Date"]   = DateTime.Today.ToShortDateString();
        row["Amount"] = "123.45";
        formData.Rows.Add(row);

        // ------------------------------------------------------------
        // Fill the PDF form using Aspose.Pdf.Facades.AutoFiller
        // ------------------------------------------------------------
        using (AutoFiller filler = new AutoFiller())
        {
            // Load the source PDF
            filler.BindPdf(inputPdf);

            // Keep selected fields editable after filling
            filler.UnFlattenFields = new[] { "Name", "Date" };

            // Populate the form with the DataTable (ImportDataTable, not FillForm)
            filler.ImportDataTable(formData);

            // Save the filled PDF; fields in UnFlattenFields remain editable
            filler.Save(outputPdf);
        }

        Console.WriteLine($"Form filled and saved to '{outputPdf}'.");
    }
}
