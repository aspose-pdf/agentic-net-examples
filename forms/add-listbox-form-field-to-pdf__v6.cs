using System;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a blank page to host the form field
            Page page = doc.Pages.Add();

            // Define the rectangle (lower‑left x, lower‑left y, upper‑right x, upper‑right y)
            // Use fully qualified type to avoid ambiguity with System.Drawing.Rectangle
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 600, 200, 650);

            // Create a ListBox form field on the page
            ListBoxField listBox = new ListBoxField(page, rect);
            listBox.PartialName = "Colors"; // Field name

            // Populate the list box – Options is read‑only, use AddOption instead
            listBox.AddOption("Red");
            listBox.AddOption("Green");
            listBox.AddOption("Blue");

            // Add the ListBox to the document's form collection
            doc.Form.Add(listBox);

            // Save the PDF to the specified file
            doc.Save("ColorList.pdf");
        }
    }
}