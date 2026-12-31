// Fill PDF Form with DataTable Using AutoFiller
//
// Demonstrates selecting records, loading them into a DataTable, and using
// Aspose.Pdf.Facades.AutoFiller to bind a PDF template, import the table rows as filled pages, and
// save the combined PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    // Simple data model representing a synthetic record
    class Record
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string City { get; set; }
    }

    static void Main()
    {
        // Paths to the PDF template and the output PDF
        const string templatePath = "template.pdf";
        const string outputPath   = "filled_output.pdf";

        // Verify that the template exists
        if (!File.Exists(templatePath))
        {
            Console.Error.WriteLine($"Template not found: {templatePath}");
            return;
        }

        // -----------------------------------------------------------------
        // 1. Prepare synthetic data
        // -----------------------------------------------------------------
        List<Record> allRecords = new List<Record>
        {
            new Record { Name = "Alice",   Age = 28, City = "New York" },
            new Record { Name = "Bob",     Age = 35, City = "London"   },
            new Record { Name = "Charlie", Age = 42, City = "Paris"    },
            new Record { Name = "Diana",   Age = 31, City = "Tokyo"    }
        };

        // 2. Select matching records (e.g., Age >= 30)
        List<Record> matchingRecords = allRecords.FindAll(r => r.Age >= 30);

        // 3. Create a DataTable whose column names match the PDF form fields
        DataTable table = new DataTable();
        table.Columns.Add("Name", typeof(string));
        table.Columns.Add("Age",  typeof(int));
        table.Columns.Add("City", typeof(string));

        // Populate the DataTable with the selected records
        foreach (Record rec in matchingRecords)
        {
            DataRow row = table.NewRow();
            row["Name"] = rec.Name;
            row["Age"]  = rec.Age;
            row["City"] = rec.City;
            table.Rows.Add(row);
        }

        // -----------------------------------------------------------------
        // 4. Fill the PDF template using AutoFiller
        // -----------------------------------------------------------------
        // AutoFiller implements IDisposable, so wrap it in a using block
        using (AutoFiller filler = new AutoFiller())
        {
            // Bind the PDF template file
            filler.BindPdf(templatePath);

            // Import the DataTable; each row will generate a filled page
            filler.ImportDataTable(table);

            // Save the combined PDF containing all filled pages
            filler.Save(outputPath);
        }

        Console.WriteLine($"PDF generated successfully: {outputPath}");
    }
}